using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //When written: when a crime is recorded against the player
    //Parameters:
    //•	CrimeType
    //•	Faction
    //Optional parameters (depending on crime)
    //•	Victim
    //•	Fine
    //•	Bounty
    public class CommitCrimeEvent : JournalEvent<CommitCrimeEvent.CommitCrimeEventArgs>
    {
        public CommitCrimeEvent() : base("CommitCrime") { }

        public class CommitCrimeEventArgs : JournalEventArgs
        {
            public string CrimeType { get; set; }
            public string Faction { get; set; }
            public string Victim { get; set; }
            public string Victim_Localised { get; set; }
            public int? Fine { get; set; }
            public int? Bounty { get; set; }
            public IReadOnlyList<CrimeJurisdiction> Jurisdictions { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Words(SummaryText.Tidy(CrimeType)), Faction, SummaryText.With("Victim: ", SummaryText.Name(Victim_Localised, Victim)), SummaryText.CreditsIfAny("Fine ", Fine), SummaryText.CreditsIfAny("Bounty ", Bounty));
        }
    }
}