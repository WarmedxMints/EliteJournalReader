namespace EliteJournalReader.Events
{
    //When written: entering supercruise from normal space
    //Parameters:
    //•	Starsystem
    public class SupercruiseEntryEvent : JournalEvent<SupercruiseEntryEvent.SupercruiseEntryEventArgs>
    {
        public SupercruiseEntryEvent() : base("SupercruiseEntry") { }

        public class SupercruiseEntryEventArgs : JournalEventArgs
        {
            public bool Taxi { get; set; }
            public bool Multicrew { get; set; }
            public bool Wanted { get; set; }
            public ulong SystemAddress { get; set; }
            public string StarSystem { get; set; }

            public override string GetSummary()
                => SummaryText.Join(StarSystem, SummaryText.When(Wanted, "Wanted"));
        }
    }
}
