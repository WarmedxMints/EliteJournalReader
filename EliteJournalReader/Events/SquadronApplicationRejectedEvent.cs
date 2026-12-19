namespace EliteJournalReader.Events
{
    public class SquadronApplicationRejectedEvent : JournalEvent<SquadronApplicationRejectedEvent.SquadronApplicationRejectedEventArgs>
    {
        public SquadronApplicationRejectedEvent() : base("SquadronApplicationRejected") { }

        public class SquadronApplicationRejectedEventArgs : JournalEventArgs
        {
            public int SquadronID { get; set; }
            public string SquadronName { get; set; }

            public override string GetSummary()
                => SquadronName ?? string.Empty;
        }
    }
}
