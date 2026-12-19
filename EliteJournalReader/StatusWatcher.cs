using EliteJournalReader.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace EliteJournalReader
{

    /// <summary>
    /// File watcher and parser for the status.json to be introduced in Elite:Dangerous 3.0.
    /// This file is regenerated approximately every second.
    /// The file contains a single json statement that is fired off as a .NET event
    /// </summary>
    public class StatusWatcher : FileSystemWatcher
    {
        public event EventHandler<StatusFileEvent> StatusUpdated;

        /// <summary>
        ///     The default filter
        /// </summary>
        private const string DefaultFilter = @"Status*.json";

        /// <summary>
        /// Token to signal that we are no longer watching
        /// </summary>
        private CancellationTokenSource cancellationTokenSource;

        /// <summary>
        ///     Initializes a new instance of the <see cref="T:System.Object" /> class.
        /// </summary>
        public StatusWatcher(string path)
        {
            Initialize(path);
        }

        protected void Initialize(string path)
        {
            Filter = DefaultFilter;
            NotifyFilter = NotifyFilters.CreationTime | NotifyFilters.LastWrite;

#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                Path = System.IO.Path.GetFullPath(path);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Exception in setting path: " + ex.Message);
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

        /// <summary>
        /// For unit tests only
        /// </summary>
        protected StatusWatcher()
        {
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
        public virtual void StartWatching()
        {
            if (EnableRaisingEvents)
            {
                // Already watching
                return;
            }

            if (!Directory.Exists(Path))
            {
                Trace.TraceError($"Cannot watch non-existing folder {Path}.");
                return;
            }

            cancellationTokenSource?.Cancel(); // should not happen, but let's be safe, okay?

            cancellationTokenSource = new CancellationTokenSource();

            Changed -= UpdateStatus;
            Changed += UpdateStatus;
            Error -= OnWatcherError;
            Error += OnWatcherError;

            // start with reading any existing status
            string statusJsonPath = System.IO.Path.Combine(Path, "Status.json");
            if (File.Exists(statusJsonPath))
                UpdateStatus(statusJsonPath, 0);

            EnableRaisingEvents = true;
        }

        public virtual void StopWatching()
        {
#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                // Always cancel, a restart may be in progress after an error
                cancellationTokenSource?.Cancel();
                Changed -= UpdateStatus;
                Error -= OnWatcherError;

                if (EnableRaisingEvents)
                    EnableRaisingEvents = false;
            }
            catch (Exception e)
            {
                Trace.TraceError($"Error while stopping Status watcher: {e.Message}");
                Trace.TraceInformation(e.StackTrace);
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

        private void OnWatcherError(object sender, ErrorEventArgs e)
        {
            Trace.TraceWarning($"Status watcher error, restarting: {e.GetException()?.Message}");
            var token = cancellationTokenSource?.Token ?? CancellationToken.None;
            _ = Task.Run(() => RestartAsync(token));
        }

        /// <summary>
        /// Windows stops raising events after most watcher errors, so without this the last status would be used forever.
        /// </summary>
        private async Task RestartAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    EnableRaisingEvents = false;
                    EnableRaisingEvents = true;

                    // Catch up on anything missed
                    string statusJsonPath = System.IO.Path.Combine(Path, "Status.json");
                    if (File.Exists(statusJsonPath))
                        UpdateStatus(statusJsonPath, 0);
                    return;
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Trace.TraceWarning($"Status watcher restart failed: {ex.Message}");
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), token).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }

        /// <summary>
        /// Reads Status.json directly, without relying on change notifications.
        /// </summary>
        /// <returns>Null if the file is missing or can't be read.</returns>
        public static StatusFileEvent ReadCurrentStatus(string journalPath)
        {
            string statusJsonPath = System.IO.Path.Combine(journalPath, "Status.json");

            for (int attempt = 0; attempt < 5; attempt++)
            {
                if (attempt > 0)
                    Thread.Sleep(50); // the game is probably writing the file

                try
                {
                    if (!File.Exists(statusJsonPath))
                        return null;

                    using var fileStream = new FileStream(statusJsonPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var streamReader = new StreamReader(fileStream);
                    var status = JsonConvert.DeserializeObject<StatusFileEvent>(streamReader.ReadToEnd());
                    if (status != null)
                        return status;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                catch (JsonException) { }
            }

            return null;
        }

        protected void UpdateStatus(object sender, FileSystemEventArgs e)
        {
            if (e is null)
                return;
            UpdateStatus(e.FullPath, 0);
        }

        private DateTime lastTimestamp = DateTime.MinValue;
        protected void UpdateStatus(string fullPath, int attempt)
        {
            try
            {
                Thread.Sleep(50); // give it a wee bit
                using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                if (fileStream.Length == 0)
                {
                    return;
                }

                using var streamReader = new StreamReader(fileStream);
                var json = streamReader.ReadToEnd();
                if (string.IsNullOrWhiteSpace(json))
                {
                    return;
                }

                var evt = JsonConvert.DeserializeObject<StatusFileEvent>(json);
                if (evt == null)
                {
                    return;
                }

                // only fire the event if it's new data
                if (evt.Timestamp > lastTimestamp)
                {
                    lastTimestamp = evt.Timestamp;
                    FireStatusUpdatedEvent(evt);
                }
            }
            catch (IOException ioe) { HandleUpdateStatusException(ioe, fullPath, attempt); }
            catch (JsonException je) { HandleUpdateStatusException(je, fullPath, attempt); }
#if DEBUG
            catch (Exception ex)
            {
                Trace.TraceInformation($"Error while reading from status.json: {ex.Message}\n{ex.StackTrace}");
#else
    catch (Exception)
    {
#endif
            }
        }

        private void HandleUpdateStatusException(Exception ex, string fullPath, int attempt)
        {
            // it could be that we are trying to read at the exact same time the 
            // game is writing a new status.json. To handle this case, we simply give it another shot.
            if (attempt < 5)
                UpdateStatus(fullPath, attempt + 1);
            else
            {
                Trace.TraceWarning($"{ex.GetType().Name} while reading from status.json: {ex.Message}");
                Trace.TraceInformation(ex.StackTrace);
            }
        }


        protected void FireStatusUpdatedEvent(StatusFileEvent evt) => StatusUpdated?.Invoke(this, evt);
    }

}
