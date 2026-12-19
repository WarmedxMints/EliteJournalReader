using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //When written: when paying off a bounty
    public class CrimeBountyPayoffEvent : JournalEvent<CrimeBountyPayoffEvent.CrimeBountyPayoffEventArgs>
    {
        public CrimeBountyPayoffEvent() : base("CrimeBountyPayoff") { }

        public class CrimeBountyPayoffEventArgs : JournalEventArgs
        {
            public int WasGlobalPayoff { get; set; }
            public int MaxTierPaidOff { get; set; }
            public IReadOnlyList<CrimeJurisdiction> Jurisdictions { get; set; }

            public override string GetSummary()
                => Jurisdictions == null ? string.Empty : SummaryText.Join(Jurisdictions.Select(x => SummaryText.Join(SummaryText.Name(x.Name_Localised, x.Name), SummaryText.CreditsIfAny("Fine ", x.Fine), SummaryText.CreditsIfAny("Bounty ", x.Bounty))));
        }
    }
}
