using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //When written: when a crime is recorded against the player
    public class CrimeConfirmEvent : JournalEvent<CrimeConfirmEvent.CrimeConfirmEventArgs>
    {
        public CrimeConfirmEvent() : base("CrimeConfirm") { }

        public class CrimeConfirmEventArgs : JournalEventArgs
        {
            public IReadOnlyList<CrimeJurisdiction> Jurisdictions { get; set; }

            public override string GetSummary()
                => Jurisdictions == null ? string.Empty : SummaryText.Join(Jurisdictions.Select(x => SummaryText.Join(SummaryText.Name(x.Name_Localised, x.Name), SummaryText.CreditsIfAny("Fine ", x.ConfirmedFine), SummaryText.CreditsIfAny("Bounty ", x.ConfirmedBounty))));
        }
    }
}
