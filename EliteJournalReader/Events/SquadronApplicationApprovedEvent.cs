namespace EliteJournalReader.Events
{
    public class SquadronApplicationApprovedEvent : JournalEvent<SquadronApplicationApprovedEvent.SquadronApplicationApprovedEventArgs>
    {
        public SquadronApplicationApprovedEvent() : base("SquadronApplicationApproved") { }

        public class SquadronApplicationApprovedEventArgs : JournalEventArgs
        {
            public int SquadronID { get; set; }
            public string SquadronName { get; set; }

            public override string GetSummary()
                => SquadronName ?? string.Empty;
        }
    }
}
