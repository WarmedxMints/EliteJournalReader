using System.Linq;
using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class SellOrganicDataEvent : JournalEvent<SellOrganicDataEvent.SellOrganicDataEventArgs>
    {
        public SellOrganicDataEvent() : base("SellOrganicData") { }

        public class SellOrganicDataEventArgs : JournalEventArgs
        {
            public long MarketID { get; set; }
            public List<BioData> BioData { get; set; }

            public override string GetSummary()
                => BioData == null ? string.Empty : SummaryText.Join(SummaryText.Count(BioData.Count, "sample"), SummaryText.Credits(BioData.Sum(x => (long)x.Value + x.Bonus)));
        }
    }
}