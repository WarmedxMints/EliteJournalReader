namespace EliteJournalReader.Events
{
    public class CancelledSquadronApplicationEvent : JournalEvent<CancelledSquadronApplicationEvent.CancelledSquadronApplicationEventArgs>
    {
        public CancelledSquadronApplicationEvent() : base("CancelledSquadronApplication") { }

        public class CancelledSquadronApplicationEventArgs : JournalEventArgs
        {
            public int SquadronID { get; set; }
            public string SquadronName { get; set; }

            public override string GetSummary()
                => SquadronName ?? string.Empty;
        }
    }
}
