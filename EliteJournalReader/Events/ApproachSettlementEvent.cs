using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //When written: when approaching a planetary settlement
    //Parameters:
    //•	Name
    public class ApproachSettlementEvent : JournalEvent<ApproachSettlementEvent.ApproachSettlementEventArgs>
    {
        public ApproachSettlementEvent() : base("ApproachSettlement") { }

        public class ApproachSettlementEventArgs : JournalEventArgs
        {
            public string Name { get; set; }
            public string Name_Localised { get; set; }
            public ulong MarketID { get; set; }
            public Faction StationFaction { get; set; }
            public string StationGovernment { get; set; }
            public string StationGovernment_Localised { get; set; }
            public string StationAllegiance { get; set; }
            public IReadOnlyList<string> StationServices { get; set; }
            public string StationEconomy { get; set; }
            public string StationEconomy_Localised { get; set; }
            public IReadOnlyList<Economy> StationEconomies { get; set; }
            public ulong SystemAddress { get; set; }
            public long BodyID { get; set; }
            public string BodyName { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(Name_Localised, Name), BodyName);
        }
    }
}
