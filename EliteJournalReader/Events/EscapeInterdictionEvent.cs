namespace EliteJournalReader.Events
{
    //When written: Player has escaped interdiction
    //Parameters: 
    //•	Interdictor: interdicting pilot name
    //•	IsPlayer: whether player or npc
    public class EscapeInterdictionEvent : JournalEvent<EscapeInterdictionEvent.EscapeInterdictionEventArgs>
    {
        public EscapeInterdictionEvent() : base("EscapeInterdiction") { }

        public class EscapeInterdictionEventArgs : JournalEventArgs
        {
            public string Interdictor { get; set; }
            public string Interdictor_Localised { get; set; }
            public bool IsPlayer { get; set; }
            public bool IsThargoid { get; set; }

            public override string GetSummary()
                => SummaryText.With("From ", SummaryText.Name(Interdictor_Localised, Interdictor));
        }
    }
}
