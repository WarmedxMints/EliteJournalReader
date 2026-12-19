using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //When written: when using SAA scanner on a planet or rings
    //Parameters:
    //�	SystemAddress
    //�	BodyName
    //�	BodyID
    //�	Signals: (array)
    //  o   Type
    //  o   Count
    public partial class SAASignalsFoundEvent : JournalEvent<SAASignalsFoundEvent.SAASignalsFoundEventArgs>
    {
        public SAASignalsFoundEvent() : base("SAASignalsFound") { }

        public class SAASignalsFoundEventArgs : JournalEventArgs
        {
            public ulong SystemAddress { get; set; }
            public string BodyName { get; set; }
            public int BodyID { get; set; }
            public IReadOnlyList<SAASignal> Signals { get; set; }
            public IReadOnlyList<SAAGenus> Genuses { get; set; }

            public bool HasBodySignals() => Signals != null
                    || Signals.Count > 0
                    || Signals.Any(x => x.Type == "$PlanetaryMiningLocation_Name;")
                    || Signals.Any(x => x.Type == "$SAA_SignalType_Geological;")
                    || Signals.Any(x => x.Type == "$SAA_SignalType_Biological;");

            public override string GetSummary()
                => SummaryText.Join(BodyName, Signals == null ? "" : SummaryText.Signals(Signals.Select(x => (x.Type_Localised, x.Type, x.Count))), Genuses == null ? "" : SummaryText.Join(Genuses.Select(x => SummaryText.Name(x.Genus_Localised, x.Genus))));
        }
    }
}
