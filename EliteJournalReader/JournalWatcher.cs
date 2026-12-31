using EliteJournalReader.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
#if DEBUG
using System.Diagnostics;
#endif
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace EliteJournalReader
{

    /// <summary>
    /// File watcher and parser for the new journal feed to be introduced in Elite:Dangerous 2.2.
    /// It reads the file as it comes in and parses it on a line by line basis.
    /// All events are fired as .NET events to be consumed by other classes.
    /// </summary>
    public class JournalWatcher : FileSystemWatcher
    {
        public const int UPDATE_INTERVAL_MILLISECONDS = 500;

        public event EventHandler<MessageReceivedEventArgs> MessageReceived;

        /// <summary>
        ///     The default filter
        /// </summary>
        private const string DefaultFilter = @"Journal*.*.log";

        /// <summary>
        ///     The latest log file
        /// </summary>
        public string LatestJournalFile { get; private set; }

        /// <summary>
        /// Monitor the journal in a separate thread
        /// </summary>
        private Thread journalThread = null;
        private volatile int journalThreadId = 0;

        /// <summary>
        /// Token to signal that we are no longer watching
        /// </summary>
        private CancellationTokenSource cancellationTokenSource;

        /// <summary>
        /// Token that triggers the end of the current journal watcher
        /// </summary>
        private CancellationTokenSource journalCancellationTokenSource;

        /// <summary>
        /// Because the journal is kept open, we might not get notified through the FileWatcher, and on a network share it can
        /// stop without saying so. So the directory is checked for a new file for as long as we are watching.
        /// </summary>
        private bool isPollingForNewFile = false;
        private readonly Lock latestLock = new();

        private bool IsPollingForNewFile
        {
            get => isPollingForNewFile;
            set
            {
                isPollingForNewFile = value;
#if DEBUG
                Trace.WriteLine($"Polling for new file : {value}");
#endif
            }
        }

        /// <summary>
        /// Keep a map of event names to event objects
        /// </summary>
        private static readonly Dictionary<string, JournalEvent> journalEventsByName = [];

        /// <summary>
        /// Also map the event objects by their type
        /// </summary>
        private static readonly Dictionary<Type, JournalEvent> journalEvents = [];

        /// <summary>
        /// Fire one single event
        /// </summary>
        private readonly bool fireSingleEvent = false;
        private HashSet<string> _ignoredHistoryEvents;

        // File names (no folder) skipped during history because they were already read in full (they end with Shutdown).
        // If one of these turns out to be the newest journal, live reading starts at its end, not at offset 0.
        // Reading it from 0 would replay every line as a live event, including the event types never stored
        // in the database (ShipTargeted, FuelScoop, ReceiveText), which nothing downstream can filter out.
        private HashSet<string> _alreadyReadFiles;

        public event EventHandler<bool> LiveStatusChange;

        private bool isLive;
        public bool IsLive
        {
            get
            {
                if (ReadingHistory)
                {
                    return false;
                }
                return isLive;
            }
            protected set
            {
                isLive = value;
                LiveStatusChange?.Invoke(this, isLive);
            }
        }

        /// <summary>
        /// Use reflection to generate a list of event handlers. This allows for a dynamic list of handler classes, one for each type
        /// of event.
        /// </summary>
        static JournalWatcher()
        {
            try
            {

                var allHandlerTypes = AppDomain
                    .CurrentDomain
                    .GetAssemblies()
                    .SelectMany(assembly => assembly.GetTypes())
                    .Where(type => typeof(JournalEvent).IsAssignableFrom(type));

                var handlers = from type in allHandlerTypes
                               where !(type.IsAbstract || type.IsGenericTypeDefinition || type.IsInterface)
                               select (JournalEvent)Activator.CreateInstance(type);

                foreach (var handler in handlers)
                {
#pragma warning disable CA1031 // Do not catch general exception types
                    try
                    {
                        journalEvents[handler.GetType()] = handler;
                        foreach (string eventName in handler.EventNames)
                        {
                            journalEventsByName[eventName] = handler;
                        }
                    }
                    catch (Exception e)
                    {
                        System.Diagnostics.Trace.TraceError("Error initializing JournalWatcher: " + handler.GetType().FullName);
                        var exception = e;
                        while (exception != null)
                        {
                            System.Diagnostics.Trace.TraceError(exception.ToString());
                            System.Diagnostics.Trace.TraceError(exception.StackTrace);
                            exception = exception.InnerException;
                        }

                    }
                }
            }
            catch (System.Reflection.ReflectionTypeLoadException ex)
            {
                var sb = new StringBuilder();
                foreach (var exSub in ex.LoaderExceptions)
                {
                    sb.AppendLine(exSub.ToString());
                    if (exSub is FileNotFoundException exFileNotFound)
                    {
                        if (!string.IsNullOrEmpty(exFileNotFound.FusionLog))
                        {
                            sb.AppendLine("Fusion Log:");
                            sb.AppendLine(exFileNotFound.FusionLog);
                        }
                    }
                    sb.AppendLine();
                }

                string errorMessage = sb.ToString();
                System.Diagnostics.Trace.TraceError("Error initializing JournalWatcher, loading " + ex.Message + " - " + ex.Source);
                System.Diagnostics.Trace.TraceError(ex.ToString());
                System.Diagnostics.Trace.TraceError(errorMessage);
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.TraceError("Error initializing JournalWatcher");
                var exception = e;
                while (exception != null)
                {
                    System.Diagnostics.Trace.TraceError(exception.ToString());
                    System.Diagnostics.Trace.TraceError(exception.StackTrace);
                    exception = exception.InnerException;
                }
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="T:System.Object" /> class.
        /// </summary>
        public JournalWatcher(string path, bool fireSingleEvent = false)
        {
            this.fireSingleEvent = fireSingleEvent;
            Filter = DefaultFilter;
            // Samba only reports a new file to those asking for names, and ignores size and creation time
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime | NotifyFilters.Size;
#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                Path = System.IO.Path.GetFullPath(path);
            }
            catch (Exception ex)
            {
#if DEBUG
                Trace.TraceError("Exception in setting path: " + ex.Message);
#endif
                // Nothing can be listening to ReadFailed yet
                PathError = ex.Message;
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

        protected JournalWatcher()
        {
            // to be used for unit tests when we're not actually checking file systems
        }

        private readonly Regex journalFileRegex = new(@"^(?<path>.*)\\Journal(Beta)?\.(?<timestamp>\d+)\.(?<part>\d+)\.log$", RegexOptions.Compiled);

        /// <summary>
        /// This will look into the journal folder and check the latest journal.
        /// It will then fire events from all previous events in the current play session to facilitate
        /// rebuilding a status object before going "live".
        /// </summary>
        /// <returns></returns>
        private long ProcessPreviousJournals()
        {
            long offset = -1;
            try
            {
                var journals = Directory.GetFiles(Path, DefaultFilter).OrderByDescending(GetFileCreationDate);
                if (!journals.Any())
                {
                    return 0; // there's nothing
                }

                // return the list until we find one with a Part number 01.
                int partNr = 1;
                var match = journalFileRegex.Match(journals.First());
                if (match.Success && match.Groups["Commander"] != null)
                {
                    int.TryParse(match.Groups["part"].Value, out partNr);
                }

                var previousFiles = journals.Take(partNr).Reverse();

                // now process each journal
                foreach (string filename in previousFiles)
                {
                    string journalFile = System.IO.Path.Combine(Path, filename);
                    using var fs = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize: 65536, FileOptions.SequentialScan);
                    using var reader = new StreamReader(fs);
                    //using var reader = new StreamReader(new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

                    LatestJournalFile = filename;
#if DEBUG
                    Trace.TraceInformation($"Journal: now reading previous entries from {LatestJournalFile}.");
#endif
                    offset = ParseData(reader, 0, filename);
                }
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while parsing previous data from {LatestJournalFile}: " + e.Message);
#endif
                ReportReadFailure("history", $"Reading the journals stopped, the last one opened was {ShortName(LatestJournalFile)}", e);
                return -1;
            }

            return offset;
        }

        public bool ReadingHistory { get; private set; }
        public void ParseHistory(IProgress<string> progress)
        {
            ArgumentNullException.ThrowIfNull(progress);

            ReadingHistory = true;
            try
            {
                var journals = Directory.GetFiles(Path, DefaultFilter).OrderBy(x => GetFileCreationDate(x));
                if (!journals.Any())
                {
                    return; // there's nothing
                }

                // now process each journal
                foreach (string filename in journals)
                {
                    string journalFile = System.IO.Path.Combine(Path, filename);

                    using var reader = new StreamReader(new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

                    string[] fName = filename.Split('\\');
#if DEBUG
                    Trace.TraceInformation($"Journal: now reading previous entries from {filename}.");
#endif
                    progress.Report($"{fName[^1]}");

                    _ = ParseData(reader, 0, filename);
                }
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while parsing previous data from {LatestJournalFile}: " + e.Message);
#endif
                ReportReadFailure("history", $"Reading the journals stopped, the last one opened was {ShortName(LatestJournalFile)}", e);
                return;
            }

            ReadingHistory = false;
        }

        public void ParseHistory()
        {
            ReadingHistory = true;
            try
            {
                var journals = Directory.GetFiles(Path, DefaultFilter).OrderBy(x => GetFileCreationDate(x));
                if (!journals.Any())
                {
                    return; // there's nothing
                }

                // now process each journal
                foreach (string filename in journals)
                {
#if DEBUG
                    Trace.TraceInformation($"Journal: now reading previous entries from {filename}.");
#endif
                    string journalFile = System.IO.Path.Combine(Path, filename);

                    using var reader = new StreamReader(new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

                    string[] fName = filename.Split('\\');
#if DEBUG
                    Trace.TraceInformation($"Journal: now reading previous entries from {filename}.");
#endif
                    _ = ParseData(reader, 0, filename);
                }
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while parsing previous data from {LatestJournalFile}: " + e.Message);
#endif
                ReportReadFailure("history", $"Reading the journals stopped, the last one opened was {ShortName(LatestJournalFile)}", e);
                return;
            }

            ReadingHistory = false;
        }

        private static DateTime GetFileCreationDate(FileInfo file)
            => file.CreationTimeUtc < file.LastWriteTimeUtc ? file.CreationTimeUtc : file.LastWriteTimeUtc;

        private static DateTime GetFileCreationDate(string path)
        {
            try
            {
                var creationTime = File.GetCreationTimeUtc(path);
                var lastWriteTime = File.GetLastWriteTimeUtc(path);
                return creationTime < lastWriteTime ? creationTime : lastWriteTime;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        ///     Starts the watching.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        ///     Throws an exception if the <see cref="Path" /> does not contain netLogs
        ///     files.
        /// </exception>
        /// <exception cref="FileNotFoundException">
        ///     The directory specified in <see cref="P:System.IO.FileSystemWatcher.Path" />
        ///     could not be found.
        /// </exception>
        public virtual async Task StartWatching()
        {
            if (EnableRaisingEvents)
            {
                // Already watching
                return;
            }

            if (!Directory.Exists(Path))
            {
#if DEBUG
                Trace.TraceError($"Cannot watch non-existing folder {Path}.");
#endif
                return;
            }

            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel(false); // should not happen, but let's be safe, okay?
            }

            cancellationTokenSource = new CancellationTokenSource();

            long offset = 0;

            // before we start watching, rerun all events up until now (including any previous parts of this game session)

            await Task.Run(() => {
                offset = ProcessPreviousJournals();

                // because we might just have read an old log file, make sure we don't miss the new one when it arrives
                StartPollingForNewJournal();
                Created += JournalWatcher_Changed;
                Changed += JournalWatcher_Changed;
                Error += JournalWatcher_Error;

                if (offset >= 0)
                {
                    // finally send an event that we've gone live
                    IsLive = true;
                    FireEvent("MagicMau.IsLiveEvent", new JObject(new JProperty("timestamp", DateTime.UtcNow)));

                    if (!string.IsNullOrEmpty(LatestJournalFile))
                    {
                        CheckForJournalUpdateAsync(LatestJournalFile, offset);
                    }
                }

                EnableRaisingEvents = true;
            }).ConfigureAwait(true);
        }

        public virtual async Task StartWatching(HashSet<string> ignoredFilenames, IProgress<(string filename, int percent)> progress, HashSet<string> ignoredEvents = null)
        {
            if (EnableRaisingEvents)
            {
                return;
            }

            if (!Directory.Exists(Path))
            {
#if DEBUG
                Trace.TraceError($"Cannot watch non-existing folder {Path}.");
#endif
                return;
            }

            cancellationTokenSource?.Cancel(false);
            cancellationTokenSource?.Dispose();
            cancellationTokenSource = new CancellationTokenSource();
            var token = cancellationTokenSource.Token;

            _ignoredHistoryEvents = ignoredEvents is { Count: > 0 }
                ? new HashSet<string>(ignoredEvents, StringComparer.Ordinal)
                : null;

            _alreadyReadFiles = ignoredFilenames is { Count: > 0 }
                ? new HashSet<string>(ignoredFilenames, StringComparer.OrdinalIgnoreCase)
                : null;

            long offset = 0;

            try
            {
                await Task.Run(() => {
                    // Pass the token into the heavy lifting method
                    offset = ProcessPreviousJournals(ignoredFilenames, offset, progress, token);

                    // Clear history filter before going live so live HUD/audio events are never skipped
                    _ignoredHistoryEvents = null;

                    // Stop here if cancelled right after processing finishes
                    token.ThrowIfCancellationRequested();

                    StartPollingForNewJournal();
                    Created += JournalWatcher_Changed;
                    Changed += JournalWatcher_Changed;
                    Error += JournalWatcher_Error;

                    if (offset >= 0)
                    {
                        IsLive = true;

                        if (!string.IsNullOrEmpty(LatestJournalFile))
                        {
                            CheckForJournalUpdateAsync(LatestJournalFile, offset);
                        }
                    }

                    EnableRaisingEvents = true;
                }, token).ConfigureAwait(true);
            }
            catch (OperationCanceledException)
            {
                _ignoredHistoryEvents = null;
#if DEBUG
                Trace.TraceInformation("Journal watching startup was cancelled.");
#endif
            }
        }

        //        public virtual async Task StartWatching(HashSet<string> ignoredFilenames, IProgress<(string filename, int percent)> progress)
        //        {
        //            if (EnableRaisingEvents)
        //            {
        //                return;
        //            }

        //            if (!Directory.Exists(Path))
        //            {
        //#if DEBUG
        //                Trace.TraceError($"Cannot watch non-existing folder {Path}.");
        //#endif
        //                return;
        //            }

        //            cancellationTokenSource?.Cancel(false);
        //            cancellationTokenSource?.Dispose(); 
        //            cancellationTokenSource = new CancellationTokenSource();
        //            var token = cancellationTokenSource.Token;

        //            long offset = 0;

        //            try
        //            {
        //                await Task.Run(() =>
        //                {
        //                    // Pass the token into the heavy lifting method
        //                    offset = ProcessPreviousJournals(ignoredFilenames, offset, progress, token);

        //                    // Stop here if cancelled right after processing finishes
        //                    token.ThrowIfCancellationRequested();

        //                    StartPollingForNewJournal();
        //                    Created += async (sender, args) => await UpdateLatestJournalFile().ConfigureAwait(false);
        //                    Changed += JournalWatcher_Changed;

        //                    if (offset >= 0)
        //                    {
        //                        IsLive = true;

        //                        if (!string.IsNullOrEmpty(LatestJournalFile))
        //                        {
        //                            CheckForJournalUpdateAsync(LatestJournalFile, offset);
        //                        }
        //                    }

        //                    EnableRaisingEvents = true;
        //                }, token).ConfigureAwait(true); // Passing token to Task.Run prevents it from starting if already cancelled
        //            }
        //            catch (OperationCanceledException)
        //            {
        //                // Window was closed / startup aborted. Clean up if necessary and exit quietly.
        //#if DEBUG
        //                Trace.TraceInformation("Journal watching startup was cancelled.");
        //#endif
        //            }
        //        }

        /// <summary>Every journal in the folder that isn't one of these, oldest first.</summary>
        public List<string> GetUnreadJournals(HashSet<string> readFilenames)
            => [.. Directory.GetFiles(Path, DefaultFilter)
                            .Where(x => !readFilenames.Contains(System.IO.Path.GetFileName(x)))
                            .OrderBy(GetFileCreationDate)];

        private long ProcessPreviousJournals(HashSet<string> ignoredFilenames,
                                             long fileOffset,
                                             IProgress<(string filename, int percent)> progress,
                                             CancellationToken cancellationToken)
        {
            long offset = -1;
            try
            {
                var journals = GetUnreadJournals(ignoredFilenames);
                if (journals.Count == 0)
                {
                    return 0; // there's nothing
                }
                int total = journals.Count;
                int lastReportedPercent = -1;
                // now process each journal
                for (int i = 0; i < journals.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    string filename = journals[i];
                    fileOffset = 0;

                    int currentPercent = (int)(((double)(i + 1) / total) * 100);
                    if (currentPercent > lastReportedPercent)
                    {
                        lastReportedPercent = currentPercent;

                        // Find the last file index that falls into this percentage bucket
                        int batchEndIndex = Math.Min(
                            total - 1,
                            (int)Math.Ceiling(((currentPercent + 1) / 100.0) * total) - 1);

                        // Ensure batchEndIndex is at least i
                        if (batchEndIndex < i)
                            batchEndIndex = i;

                        string firstShort = System.IO.Path.GetFileName(filename);
                        string lastShort = System.IO.Path.GetFileName(journals[batchEndIndex]);

                        string label = batchEndIndex > i
                            ? $"{firstShort} through to {lastShort}"
                            : firstShort;

                        progress?.Report((label, currentPercent));
                    }

                    using var fs = new FileStream(
                        filename,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite,
                        bufferSize: 65536,
                        FileOptions.SequentialScan);
                    using var reader = new StreamReader(fs);
                    LatestJournalFile = filename;

                    offset = ParseData(reader, fileOffset, filename);
                }
            }
            catch (OperationCanceledException)
            {
                return -1;
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while parsing previous data from {LatestJournalFile}: " + e.Message);
#endif
                ReportReadFailure("history", $"Reading the journals stopped, the last one opened was {ShortName(LatestJournalFile)}", e);
                return -1;
            }

            return offset;
        }

        public virtual async Task StartWatchingFromFileOffset(string filename, long offset, DateTime? maxJournalAge = null)
        {
            if (EnableRaisingEvents)
            {
                // Already watching
                return;
            }

            if (!Directory.Exists(Path))
            {
#if DEBUG
                Trace.TraceError($"Cannot watch non-existing folder {Path}.");
#endif
                return;
            }

            cancellationTokenSource?.Cancel(false); // should not happen, but let's be safe, okay?

            cancellationTokenSource = new CancellationTokenSource();

            // before we start watching, rerun all events up until now (including any previous parts of this game session)
            await Task.Run(() => {
                offset = ProcessPreviousJournals(filename, offset, maxJournalAge);

                // because we might just have read an old log file, make sure we don't miss the new one when it arrives
                StartPollingForNewJournal();
                Created += JournalWatcher_Changed;
                Changed += JournalWatcher_Changed;
                Error += JournalWatcher_Error;

                if (offset >= 0)
                {
                    // finally send an event that we've gone live
                    IsLive = true;
                    //FireEvent("MagicMau.IsLiveEvent", new JObject(new JProperty("timestamp", DateTime.UtcNow)));

                    if (!string.IsNullOrEmpty(LatestJournalFile))
                    {
                        CheckForJournalUpdateAsync(LatestJournalFile, offset);
                    }
                }

                EnableRaisingEvents = true;
            });
        }

        private long ProcessPreviousJournals(string lastFilename, long fileOffset, DateTime? maxJournalAge = null)
        {
            long offset = -1;
            try
            {
                var journals = Directory.GetFiles(Path, DefaultFilter).OrderBy(f => GetFileCreationDate(f)).ToList();
                if (!journals.Any())
                {
                    return 0; // there's nothing
                }

                if (maxJournalAge.HasValue)
                {
                    string youngestJournal = journals.LastOrDefault(x => GetFileCreationDate(x) < maxJournalAge);

                    int index = journals.IndexOf(youngestJournal);

                    if (index > 0)
                    {
                        journals.RemoveRange(0, index);
                    }
                }

                if (string.IsNullOrEmpty(lastFilename) == false)
                {
                    string position = journals.FirstOrDefault(x => x.Contains(lastFilename));

                    int index = journals.IndexOf(position);

                    if (index > 0)
                    {
                        journals.RemoveRange(0, index);
                    }
                }

                // now process each journal
                for (int i = 0; i < journals.Count; i++)
                {
                    string filename = journals[i];
                    if (i > 0)
                    {
                        fileOffset = 0;
                    }
                    string journalFile = System.IO.Path.Combine(Path, filename);

                    using var fs = new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize: 65536, FileOptions.SequentialScan);
                    using var reader = new StreamReader(fs);

                    //using var reader = new StreamReader(new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                    LatestJournalFile = filename;
#if DEBUG
                    Trace.TraceInformation($"Journal: now reading previous entries from {LatestJournalFile}.");
#endif
                    offset = ParseData(reader, fileOffset, filename);
                }
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while parsing previous data from {LatestJournalFile}: " + e.Message);
#endif
                ReportReadFailure("history", $"Reading the journals stopped, the last one opened was {ShortName(LatestJournalFile)}", e);
                return -1;
            }

            return offset;
        }

        public MarketInfo ReadMarketInfo(string filename = "Market.json")
                => ReadJsonFile<MarketInfo>(filename);
        public CargoEvent.CargoEventArgs ReadCargoJson()
    => ReadJsonFile<CargoEvent.CargoEventArgs>("Cargo.json");

        private T ReadJsonFile<T>(string filename) where T : class
        {
            string filePath = System.IO.Path.Combine(Path, filename);
            if (!File.Exists(filePath))
            {
                return null;
            }

#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                if (fileStream.Length == 0)
                {
                    return null;
                }

                using var streamReader = new StreamReader(fileStream, Encoding.UTF8);
                string json = streamReader.ReadToEnd();
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error reading from {filePath}: {e.Message}");
#endif
                ReportReadFailure(filename, $"Couldn't read {filename}", e);
                return null;
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

        public NavRouteEvent.NavRouteEventArgs ReadNavRouteJson()
            => ReadJsonFile<NavRouteEvent.NavRouteEventArgs>("NavRoute.json");


        private async void JournalWatcher_Changed(object sender, FileSystemEventArgs e)
        {
            try
            {
                if (e.FullPath == LatestJournalFile || cancellationTokenSource is not { IsCancellationRequested: false } source)
                    return;

                // The list of files on a network share can be an old one, so the file is asked for by name.
                // That can also say it isn't there for a few seconds
                var token = source.Token;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    if (File.Exists(e.FullPath))
                    {
                        SwitchTo(e.FullPath, GetFileCreationDate(e.FullPath));
                        return;
                    }
                    await Task.Delay(1000, token).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                // It is looked for again by the polling
                ReportReadFailure("polling", "Couldn't check for a new journal", ex);
            }
        }

        private void JournalWatcher_Error(object sender, ErrorEventArgs e)
        {
            // Also raised for a line that can't be read, which says nothing about the watcher
            if (e.GetException() is not System.ComponentModel.Win32Exception || cancellationTokenSource is not { IsCancellationRequested: false } source)
                return;

            ReportReadFailure("watcher", "Windows stopped reporting changes to the journals, starting again", e.GetException());
            var token = source.Token;
            _ = Task.Run(() => RestartAsync(token));
        }

        /// <summary>
        /// Windows stops raising events after most watcher errors. New journals are still found by polling, only a little later.
        /// </summary>
        private async Task RestartAsync(CancellationToken token)
        {
            try
            {
                // The watcher turns itself off just after raising the error
                await Task.Delay(1000, token).ConfigureAwait(false);
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        EnableRaisingEvents = false;
                        EnableRaisingEvents = true;
                        // Stopped in the meantime
                        if (token.IsCancellationRequested)
                            EnableRaisingEvents = false;
                        return;
                    }
                    catch (ObjectDisposedException)
                    {
                        return;
                    }
                    catch (Exception)
                    {
                        // The folder can't be reached yet
                    }
                    await Task.Delay(5000, token).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) { }
        }

        internal void StartPollingForNewJournal()
        {
            if (IsPollingForNewFile || cancellationTokenSource == null || cancellationTokenSource.IsCancellationRequested)
            {
                return; // we're already polling or no longer needed
            }

            IsPollingForNewFile = true;
            var token = cancellationTokenSource.Token;
            Task.Run(async () => {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(5000, token).ConfigureAwait(false); // check every five seconds
                        await UpdateLatestJournalFile().ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                    catch (Exception e)
                    {
#if DEBUG
                        Trace.TraceError($"Error while polling for new journal: {e.Message}.");
#endif
                        ReportReadFailure("polling", "Couldn't check for a new journal", e);
                    }
                }
            });
        }

        public virtual void StopWatching()
        {
            try
            {
                EnableRaisingEvents = false;
                IsLive = false;
                isPollingForNewFile = false;
                Created -= JournalWatcher_Changed;
                Changed -= JournalWatcher_Changed;
                Error -= JournalWatcher_Error;
                journalCancellationTokenSource?.Cancel(false);
                cancellationTokenSource?.Cancel(false);

                journalThread?.Join();
                //cancellationTokenSource = null;
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Error while stopping Journal watcher: {e.Message}");
#endif
                ReportReadFailure("stopping", "Couldn't stop watching the journals cleanly", e);
            }
        }

        public long CurrentOffset { get; private set; }

        private void CheckForJournalUpdateAsync(string filename, long startOffset)
        {
            journalThreadId++;

            journalCancellationTokenSource?.Cancel();

            if (journalThread != null && journalThread.IsAlive)
            {
                try
                {
                    if (!journalThread.Join(30000))
                    {
#if DEBUG
                        Trace.TraceError($"Something went wrong shutting down the previous journal reader thread");
#endif
                    }
                }
                catch (Exception e)
                {
#if DEBUG
                    Trace.TraceError($"Something went wrong shutting down the previous journal reader thread: {e.Message}");
#endif
                    ReportReadFailure("thread", "Couldn't stop reading the previous journal", e);
                }
                finally
                {
                    journalThread = null;
                }
            }

            journalCancellationTokenSource = new CancellationTokenSource();
            journalThread = new Thread(state => {
                // keep a current ID for this thread. If the ID changes, we are watching a different file, and this thread can exit.
                var tuple = (Tuple<int, long, string, CancellationToken>)state;
                int id = tuple.Item1;
                long offset = tuple.Item2;
                string journalFile = System.IO.Path.Combine(Path, tuple.Item3);
                var cancellationToken = tuple.Item4;

#if DEBUG
                Trace.TraceInformation($"Journal: now starting journal thread {id} for {journalFile} from offset {offset}.");
#endif

                while (id == journalThreadId && !cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        using var reader = new StreamReader(new FileStream(journalFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        while (id == journalThreadId && !cancellationToken.IsCancellationRequested)
                        {
                            // check for updates every 0.5 seconds
                            // if we are no longer watching (this thread), stop.
                            if (!Pause() || id != journalThreadId)
                            {
                                return;
                            }

                            // if the file size has not changed, idle
                            if (reader.BaseStream.Length <= offset)
                            {
                                continue;
                            }

                            // parse the data we just read
                            offset = ParseData(reader, offset, tuple.Item3);
#if DEBUG
                            Trace.TraceInformation($"Journal: now reading from offset {offset}.");
#endif
                        }
                    }
                    catch (Exception e)
                    {
#if DEBUG
                        Trace.TraceError($"Something went wrong in the journal reader thread {id}: {e.Message}");
                        Trace.TraceInformation(e.StackTrace);
#endif
                        ReportReadFailure("live|" + tuple.Item3, $"Stopped reading {ShortName(tuple.Item3)}, trying again", e);
                        // Such as the network share going away. Opened again from the same place, or nothing would be read
                        // or all of it a second time. If there is a newer one by then, the polling moves on to that
                        if (!Pause())
                            return;
                    }
                }

#if DEBUG
                Trace.TraceInformation($"Journal: end of journal thread for {journalFile}.");
#endif

            })
            {
                Name = "Journal Watcher",
                IsBackground = true
            };

            journalThread.Start(Tuple.Create(journalThreadId, startOffset, filename, journalCancellationTokenSource.Token));

        }

        // Where reading got to, in bytes and in characters. Lines are numbered by characters, so reading a journal as it is
        // written has to give the same numbers as reading all of it later. They differ after any letter that isn't plain English
        private string _positionFile;
        private long _positionBytes;
        private long _positionCharacters;

        /// <summary>
        /// Parses every whole line after the offset. The game can be part way through writing the last one, which is left for the next time.
        /// </summary>
        /// <returns>Where to carry on from</returns>
        private long ParseData(StreamReader reader, long offset, string filename)
        {
            var stream = reader.BaseStream;
            byte[] buffer = null;
            try
            {
                long characters = GetCharacterPosition(stream, offset, filename);
                int length = (int)Math.Max(0, stream.Length - offset);
                buffer = ArrayPool<byte>.Shared.Rent(length);
                stream.Seek(offset, SeekOrigin.Begin);
                var data = buffer.AsSpan(0, stream.ReadAtLeast(buffer.AsSpan(0, length), length, false));

                int whole = data.LastIndexOf((byte)'\n') + 1;
                // Nothing more is coming when the game crashed, so the last line is used if it is complete
                if (whole < data.Length && !IsLive && IsWholeLine(data[whole..]))
                    whole = data.Length;

                string newData = DecodeText(data[..whole], offset);
                offset += whole;
                (_positionFile, _positionBytes, _positionCharacters) = (filename, offset, characters + newData.Length);

                ParseText(newData, filename, characters);
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Exception while parsing journal data: {e.Message}");
#endif
                ReportReadFailure("data|" + filename, $"Couldn't read from {ShortName(filename)}", e);
            }
            finally
            {
                if (buffer != null)
                    ArrayPool<byte>.Shared.Return(buffer);
                CurrentOffset = offset;
            }
            return offset;
        }

        private long GetCharacterPosition(Stream stream, long offset, string filename)
        {
            if (offset == 0)
                return 0;
            if (_positionFile == filename && _positionBytes == offset)
                return _positionCharacters;

            // Starting part way through a file that wasn't read before
            var before = new byte[offset];
            stream.Seek(0, SeekOrigin.Begin);
            return DecodeText(before.AsSpan(0, stream.ReadAtLeast(before, before.Length, false)), 0).Length;
        }

        private static string DecodeText(ReadOnlySpan<byte> data, long offset)
        {
            var mark = Encoding.UTF8.Preamble;
            return Encoding.UTF8.GetString(offset == 0 && data.StartsWith(mark) ? data[mark.Length..] : data);
        }

        private static bool IsWholeLine(ReadOnlySpan<byte> line)
        {
            try
            {
                JObject.Parse(Encoding.UTF8.GetString(line));
                return true;
            }
            catch (JsonReaderException)
            {
                return false;
            }
        }

        // Parses multiple lines of journal data
        //public void ParseText(string text, string filename, long offset)
        //{
        //    // split the new data into lines
        //    string[] lines = text.Split('\r', '\n');
        //    long lineDifference = offset;
        //    // parse each line
        //    foreach (string line in lines)
        //    {
        //        Parse(line, filename, lineDifference);
        //        lineDifference += line.Length + 1;
        //    }
        //}

        public void ParseText(string text, string filename, long offset)
        {
            var span = text.AsSpan();
            long lineDifference = offset;

            var ignoredEvents = _ignoredHistoryEvents;
            bool filterIgnored = !IsLive && ignoredEvents is { Count: > 0 };
            var ignoredLookup = filterIgnored
                ? ignoredEvents!.GetAlternateLookup<ReadOnlySpan<char>>()
                : default;

            int start = 0;
            for (int i = 0; i <= span.Length; i++)
            {
                if (i == span.Length || span[i] == '\r' || span[i] == '\n')
                {
                    var lineSpan = span[start..i];

                    if (!lineSpan.IsEmpty && (!filterIgnored || !IsIgnoredHistoryEvent(lineSpan, ignoredLookup)))
                    {
                        Parse(lineSpan.ToString(), filename, lineDifference);
                    }

                    lineDifference += lineSpan.Length + 1;
                    start = i + 1;
                }
            }
        }

        private static bool IsIgnoredHistoryEvent(ReadOnlySpan<char> line, HashSet<string>.AlternateLookup<ReadOnlySpan<char>> ignoredLookup)
        {
            int keyIdx = line.IndexOf("\"event\":", StringComparison.Ordinal);
            if (keyIdx < 0)
                return false;

            var afterKey = line[(keyIdx + 8)..];
            int firstQuote = afterKey.IndexOf('"');
            if (firstQuote < 0)
                return false;

            var afterFirstQuote = afterKey[(firstQuote + 1)..];
            int secondQuote = afterFirstQuote.IndexOf('"');
            if (secondQuote < 0)
                return false;

            return ignoredLookup.Contains(afterFirstQuote[..secondQuote]);
        }


        private bool Pause()
        {
            try
            {
                Task.Delay(UPDATE_INTERVAL_MILLISECONDS, cancellationTokenSource.Token).Wait(cancellationTokenSource.Token);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///     Updates the <see cref="LatestJournalFile" /> property.
        /// </summary>
        private async Task<string> UpdateLatestJournalFile()
        {
            // filenames have format: Journal.160922194205.01.log
            string[] journals = Directory.GetFiles(Path, DefaultFilter);

            // keep waiting until there is a journal, or we're being cancelled.
            while (journals.Length == 0)
            {
                try
                {
                    await Task.Delay(UPDATE_INTERVAL_MILLISECONDS, cancellationTokenSource.Token).ConfigureAwait(false);
                    journals = Directory.GetFiles(Path, DefaultFilter);
                }
                catch (TaskCanceledException)
                {
                    return null;
                }
            }

            // because the timestamp is in the filename, we can just sort by filename descending.
            // The dates come with the list, as asking for those of each file is slow with a lot of them or on a network share
            var latestJournal = new DirectoryInfo(Path).EnumerateFiles(DefaultFilter).MaxBy(GetFileCreationDate);
            if (latestJournal != null)
                SwitchTo(latestJournal.FullName, GetFileCreationDate(latestJournal));

            return latestJournal?.FullName;
        }

        /// <summary>
        /// Starts reading a journal if it is newer than the one being read.
        /// </summary>
        private void SwitchTo(string journal, DateTime created)
        {
            lock (latestLock)
            {
                // An old list of files doesn't have the newest, which would go back to the one before
                if (LatestJournalFile == journal || (LatestJournalFile != null && created <= GetFileCreationDate(LatestJournalFile)))
                    return;
                LatestJournalFile = journal;
            }

            long startOffset = 0;
            if (_alreadyReadFiles?.Contains(System.IO.Path.GetFileName(journal)) == true)
            {
                try { startOffset = new FileInfo(journal).Length; }
                catch (IOException) { startOffset = 0; }
            }
#if DEBUG
            Trace.TraceInformation($"Journal: now reading from {journal} at offset {startOffset}.");
#endif
            CheckForJournalUpdateAsync(journal, startOffset);
        }

        /// <summary>
        /// Parses a line of JSON from the journal and fire a .NET event handler.
        /// </summary>
        /// <param name="line"></param>
        protected void Parse(string line, string filename, long offset)
        {
            if (string.IsNullOrEmpty(line))
            {
                return;
            }

            try
            {
                var evt = JObject.Parse(line);
                string eventType = evt.Value<string>("event");
                if (string.IsNullOrEmpty(eventType))
                {
                    return; // no event, nothing to do
                }

#if DEBUG
                if (IsLive)
                {
                    //Trace.TraceInformation($"Journal - firing event {eventType} @ {evt["timestamp"]?.Value<string>()}\r\n\t{line}");
                }
#endif
                var journalEventArgs = FireEvent(eventType, evt, fireSingleEvent);

                if (journalEventArgs is null)
                {
#if DEBUG
                    Trace.WriteLine($"arg null | Event : {eventType}");
#endif
                    return;
                }
                if (fireSingleEvent)
                {
                    //MessageReceived?.Invoke(this, new MessageReceivedEventArgs(journalEventArgs, eventType, filename, offset));
                    MessageReceived?.Invoke(this, new MessageReceivedEventArgs(journalEventArgs, eventType, filename, offset, line, cloneJObject: IsLive));

                    return;
                }
            }
            catch (JsonReaderException jsonEx)
            {
#if DEBUG
                Trace.TraceError($"Exception handling journal event:\r\n\t{line}\r\n\t{jsonEx.GetType().FullName}: {jsonEx.Message}");
#endif
                ReportReadFailure("line|" + filename, $"Couldn't read a line in {ShortName(filename)} at {offset}", jsonEx);
                OnError(new ErrorEventArgs(jsonEx));
            }
            catch (IOException ex)
            {
#if DEBUG
                Trace.TraceError($"Exception handling journal event:\r\n\t{line}\r\n\t{ex.GetType().FullName}: {ex.Message}");
#endif
                ReportReadFailure("line|" + filename, $"Couldn't read a line in {ShortName(filename)} at {offset}", ex);
                OnError(new ErrorEventArgs(ex));
            }
            catch (Exception e)
            {
#if DEBUG
                Trace.TraceError($"Exception handling journal event:\r\n\t{line}\r\n\t{e.GetType().FullName}: {e.Message}");
#endif
                ReportReadFailure("line|" + filename, $"Couldn't read a line in {ShortName(filename)} at {offset}", e);
                OnError(new ErrorEventArgs(e));
            }
        }

        /// <summary>
        /// Find the event handler for the given type. If found, invoke it.
        /// </summary>
        /// <param name="eventType"></param>
        /// <param name="evt"></param>
        private JournalEventArgs FireEvent(string eventType, JObject evt, bool singleEvent = false)
        {
            if (journalEventsByName.TryGetValue(eventType, out var handler))
            {
                return handler.FireEvent(this, evt, !singleEvent);
            }
#if DEBUG
            Trace.TraceWarning("No event handler registered for journal event of type: " + eventType);
            Console.WriteLine("No event handler registered for journal event of type: " + eventType);
#endif
            ReportUnknownData($"Unknown event: {eventType}");
            return null;
        }

        // Static so changing commander, which makes a new watcher, does not report everything again
        private static readonly ConcurrentDictionary<string, byte> reportedUnknownData = new();

        /// <summary>
        /// Raised the first time an event or property we have no class or property for is read.
        /// The message only has the names, never the values.
        /// </summary>
        public event EventHandler<string> UnknownDataFound;

        internal void ReportUnknownData(string message)
        {
            var handler = UnknownDataFound;

            if (handler != null && reportedUnknownData.TryAdd(message, 0))
                handler.Invoke(this, message);
        }

        // Some of these are tried again every few seconds, or can go wrong for every line in a file
        private readonly ConcurrentDictionary<string, byte> reportedFailures = new();

        /// <summary>
        /// Raised when the journals can't be read. The same problem with the same file is only reported once.
        /// The message never has the line that was read, as those can have private messages.
        /// </summary>
        public event EventHandler<string> ReadFailed;

        /// <summary>
        /// Why the folder can't be watched, or null if it can.
        /// </summary>
        public string PathError { get; private set; }

        private void ReportReadFailure(string key, string message, Exception ex)
        {
            var handler = ReadFailed;

            if (handler != null && reportedFailures.TryAdd($"{key}|{ex.GetType().Name}", 0))
                handler.Invoke(this, $"{message}: {ex.GetType().Name} - {ex.Message}");
        }

        private static string ShortName(string filename) => System.IO.Path.GetFileName(filename) ?? "none";

        public static JournalEventArgs GetEventData(string eventdata)
        {
            var evnt = JObject.Parse(new string(eventdata));

            string eventType = evnt["event"].ToString();

            if (string.IsNullOrEmpty(eventType))
            {
                return null;
            }
            if (journalEventsByName.TryGetValue(eventType, out var handler))
            {
                return handler.JsonToEvent(null, evnt);
            }

            return null;
        }

        public static TJournalEvent GetEvent<TJournalEvent>() where TJournalEvent : JournalEvent
        {
            var type = typeof(TJournalEvent);
            return journalEvents.TryGetValue(type, out JournalEvent value) ? value as TJournalEvent : null;
        }

        public TJournalEvent GetEventLocal<TJournalEvent>() where TJournalEvent : JournalEvent
        {
            var type = typeof(TJournalEvent);
            return journalEvents.TryGetValue(type, out JournalEvent value) ? value as TJournalEvent : null;
        }

        public bool HasFiles()
        {
            if (string.IsNullOrEmpty(Path) || Directory.Exists(Path) == false)
                return false;

            try
            {
                bool journals = Directory.GetFiles(Path, DefaultFilter).Length > 0;
                return journals;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
