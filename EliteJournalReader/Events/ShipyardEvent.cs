using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //    When written: when accessing shipyard in a station
    //Parameters:
    //•	MarketID
    //•	StationName
    //•	StarSystem

    //The full price list is written to a separate file, in the same folder as the journal, Shipyard.json
    //•	Pricelist: array of objects
    //o   ShipType
    //o   ShipPrice
    public class ShipyardEvent : JournalEvent<ShipyardEvent.ShipyardEventArgs>
    {
        public ShipyardEvent() : base("Shipyard") { }

        public class ShipyardEventArgs : JournalEventArgs
        {
            public string StationName { get; set; }
            public long MarketID { get; set; }
            public string StarSystem { get; set; }
            public bool? AllowCobraMkIV { get; set; }
            public bool? Horizons { get; set; }
            // Only in Shipyard.json
            public IReadOnlyList<ShipyardPrice> PriceList { get; set; }
        }
    }

    public class ShipyardPrice
    {
        public long ID { get; set; }
        public string ShipType { get; set; }
        public string ShipType_Localised { get; set; }
        public long ShipPrice { get; set; }
    }
}
