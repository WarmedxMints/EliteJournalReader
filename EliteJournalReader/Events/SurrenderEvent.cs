using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    public class SurrenderEvent : JournalEvent<SurrenderEvent.SurrenderEventArgs>
    {
        public SurrenderEvent() : base("Surrender") { }

        public class SurrenderEventArgs : JournalEventArgs
        {
            public IReadOnlyList<CrimeJurisdiction> Jurisdictions { get; set; }

            public override string GetSummary()
                => Jurisdictions == null ? string.Empty : SummaryText.Join(Jurisdictions.Select(x => SummaryText.Join(SummaryText.Name(x.Name_Localised, x.Name))));
        }
    }
}
