using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //Not a real even.  Used to merge multiple FSSSignalDiscoveredEvents
    public class FSSSignalsDiscoveredEvent : JournalEvent<FSSSignalsDiscoveredEvent.FSSSignalsDiscoveredEventArgs>
    {
        public FSSSignalsDiscoveredEvent() : base("FSSSignalsDiscovered") { }

        public class FSSSignalsDiscoveredEventArgs : JournalEventArgs
        {
            public ulong SystemAddress { get; set; }
            public List<FSSSignalDiscoveredEvent.FSSSignalDiscoveredEventArgs> Signals { get; set; } = [];

            public bool AddSignal(FSSSignalDiscoveredEvent.FSSSignalDiscoveredEventArgs args)
            {
                if (args.SystemAddress != SystemAddress)
                    return false;

                Signals.Add(args);
                return true;
            }

            public static FSSSignalsDiscoveredEventArgs CreateFromFSSSignalDiscoveredEventArgs(FSSSignalDiscoveredEvent.FSSSignalDiscoveredEventArgs args)
            {
                if (args == null)
                    throw new ArgumentNullException(nameof(args), "FSSSignalDiscoveredEventArgs is null");

                var ret = new FSSSignalsDiscoveredEventArgs
                {
                    Timestamp = args.Timestamp,
                    SystemAddress = args.SystemAddress,
                    Signals = [args]
                };
                return ret;
            }
            public JObject ToJObject()
            {
                var array = new JArray();
                foreach (var item in Signals)
                {
                    if (item.OriginalEvent != null)
                    {
                        array.Add(item.OriginalEvent.DeepClone());
                    }
                    else
                    {
                        var obj = JObject.FromObject(item);
                        obj.Remove(nameof(OriginalEvent));
                        // Most of a signal's values are empty, and there can be hundreds of signals in a system
                        foreach (var property in obj.Properties().Where(x => IsEmpty(x.Value)).ToList())
                            property.Remove();
                        array.Add(obj);
                    }
                }

                var firstTsToken = Signals.FirstOrDefault()?.OriginalEvent?["timestamp"];
                string timestampStr = firstTsToken?.Type == JTokenType.Date
                    ? firstTsToken.Value<DateTime>().ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ")
                    : firstTsToken?.Value<string>() ?? Timestamp.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");

                return new JObject
                {
                    ["timestamp"] = timestampStr,
                    ["event"] = "FSSSignalsDiscovered",
                    [nameof(SystemAddress)] = SystemAddress,
                    [nameof(Signals)] = array
                };
            }

            private static bool IsEmpty(JToken value) => value.Type switch
            {
                JTokenType.Null => true,
                JTokenType.Boolean => !value.Value<bool>(),
                JTokenType.Integer or JTokenType.Float => value.Value<double>() == 0,
                _ => false
            };

            //public JObject ToJObject()
            //{
            //    var original = new JObject
            //    {
            //        ["timestamp"] = Timestamp,
            //        ["event"] = "FSSSignalsDiscovered",
            //        [nameof(SystemAddress)] = SystemAddress
            //    };
            //    var array = new JArray();
            //    foreach (var item in Signals)
            //    {
            //        var obj = JObject.FromObject(item);
            //        obj.Remove("OriginalEvent");
            //        array.Add(obj);
            //    }       
            //    original[nameof(Signals)] = array;
            //    return original;

            //}

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Count(Signals.Count, "signal"), SummaryText.Join(Signals.Take(3).Select(x => SummaryText.Name(x.SignalName_Localised, x.SignalName))), SummaryText.When(Signals.Count > 3, "..."));
        }
    }
}
