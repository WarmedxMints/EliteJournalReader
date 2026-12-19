namespace EliteJournalReader.Events
{
    //When written: player was interdicted by player or npc
    //Parameters: 
    //•	Submitted: true or false
    //•	Interdictor: interdicting pilot name
    //•	IsPlayer: whether player or npc
    //•	CombatRank: if player
    //•	Faction: if npc
    //•	Power: if npc working for a power
    public class InterdictedEvent : JournalEvent<InterdictedEvent.InterdictedEventArgs>
    {
        public InterdictedEvent() : base("Interdicted") { }

        public class InterdictedEventArgs : JournalEventArgs
        {
            public bool Submitted { get; set; }
            public string Interdictor { get; set; }
            public string Interdictor_Localised { get; set; }
            public bool IsPlayer { get; set; }
            public bool IsThargoid { get; set; }
            public CombatRank CombatRank { get; set; }
            public string Faction { get; set; }
            public string Power { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.With("By ", SummaryText.Name(Interdictor_Localised, Interdictor)), SummaryText.When(IsThargoid, "Thargoid"), Faction, Power, SummaryText.When(Submitted, "Submitted"));
        }
    }
}
