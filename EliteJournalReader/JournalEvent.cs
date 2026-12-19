using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;



namespace EliteJournalReader
{
    public abstract class JournalEvent
    {
        public IReadOnlyList<string> EventNames { get; }

        public string OriginalEvent { get; protected set; }

        protected JournalEvent(params string[] eventNames)
        {
            EventNames = eventNames;
        }

        internal abstract JournalEventArgs FireEvent(object sender, JObject evt, bool fireEvent = true);
        internal abstract JournalEventArgs JsonToEvent(object sender, JObject evt);
    }

    public abstract class JournalEvent<TJournalEventArgs> : JournalEvent
        where TJournalEventArgs : JournalEventArgs, new()
    {
        public event EventHandler<TJournalEventArgs> Fired;

        protected JournalEvent(params string[] eventNames) : base(eventNames)
        {
        }

        public void AddHandler(EventHandler<TJournalEventArgs> eventHandler) => Fired += eventHandler;

        public void RemoveHandler(EventHandler<TJournalEventArgs> eventHandler) => Fired -= eventHandler;

        internal override JournalEventArgs FireEvent(object sender, JObject evt, bool fireEvent = true)
        {
            var eventArgs = evt.ToObject<TJournalEventArgs>();

            eventArgs.OriginalEvent = evt;
            eventArgs.Timestamp = DateTime.Parse(evt.Value<string>("timestamp"),
                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            //eventArgs.EliteTimeString = evt.Value<string>("timestamp");

            CheckForUnknownProperties(sender as JournalWatcher, evt);
            eventArgs.PostProcess(evt);

            if (fireEvent)
            {
                Fired?.Invoke(sender, eventArgs);
            }
            return eventArgs;
        }

        // The names json can be read into, so each event only has to look up its own properties
        private static readonly HashSet<string> knownProperties = GetKnownProperties();

        private static HashSet<string> GetKnownProperties()
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "event" };

            foreach (var property in typeof(TJournalEventArgs).GetProperties())
            {
                names.Add(property.Name);

                string jsonName = property.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName;
                if (jsonName != null)
                    names.Add(jsonName);
            }

            return names;
        }

        private static void CheckForUnknownProperties(JournalWatcher watcher, JObject evt)
        {
            foreach (var property in evt.Properties())
            {
                if (knownProperties.Contains(property.Name))
                    continue;

                string eventName = evt.Value<string>("event");

                // The game sometimes leaves a name blank
                if (string.IsNullOrEmpty(property.Name))
                {
#if DEBUG
                    Trace.TraceInformation($"EventArgs for {eventName} has an empty member name.  Value : {property.Value}");
                    Console.WriteLine($"EventArgs for {eventName} has an empty member name.  Value : {property.Value}");
#endif
                    continue;
                }
#if DEBUG
                Trace.TraceInformation($"EventArgs for {eventName} does not contain property {property.Name}");
                Console.WriteLine($"EventArgs for {eventName} does not contain property {property.Name}");
#endif
                watcher?.ReportUnknownData($"{eventName} has an unknown property: {property.Name}");
            }
        }

        internal override JournalEventArgs JsonToEvent(object sender, JObject evt)
        {
            var eventArgs = evt.ToObject<TJournalEventArgs>();

            eventArgs.OriginalEvent = evt;
            eventArgs.Timestamp = DateTime.Parse(evt.Value<string>("timestamp"),
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

            eventArgs.PostProcess(evt);

            return eventArgs;
        }
    }
}
