using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EliteJournalReader.Events
{
    public class ScanOrganicEvent : JournalEvent<ScanOrganicEvent.ScanOrganicEventArgs>
    {
        public ScanOrganicEvent() : base("ScanOrganic") { }

        public class ScanOrganicEventArgs : JournalEventArgs
        {
            [JsonConverter(typeof(StringEnumConverter))]
            public OrganicScanStage ScanType { get; set; }
            public string Genus { get; set; }
            public string Genus_Localised { get; set; }
            public string Species { get; set; }
            public string Species_Localised { get; set; }
            public string Variant { get; set; }
            public string Variant_Localised { get; set; }
            public ulong SystemAddress { get; set; }
            public string BodyName { get; set; } = string.Empty;
            public int Body { get; set; }
            public bool WasLogged { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Text(ScanType), SummaryText.Name(Variant_Localised ?? Species_Localised ?? Genus_Localised, Variant ?? Species ?? Genus), BodyName);
        }
    }
}