using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class FSSBodySignalsEvent : JournalEvent<FSSBodySignalsEvent.FSSBodySignalsEventArgs>
    {
        public FSSBodySignalsEvent() : base("FSSBodySignals") { }

        public class FSSBodySignalsEventArgs : JournalEventArgs
        {
            public string BodyName { get; set; }

            public uint BodyID { get; set; }

            public ulong SystemAddress { get; set; }

            public IReadOnlyCollection<FSSSignal> Signals { get; set; }
        }
    }
}
