namespace EliteJournalReader.Events
{
    public class FSSAllBodiesFoundEvent : JournalEvent<FSSAllBodiesFoundEvent.FSSAllBodiesFoundEventArgs>
    {
        public FSSAllBodiesFoundEvent() : base("FSSAllBodiesFound") { }

        public class FSSAllBodiesFoundEventArgs : JournalEventArgs
        {
            public string SystemName { get; set; }
            public ulong SystemAddress { get; set; }
            public int Count { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SystemName, SummaryText.Count(Count, "body", "bodies"));
        }
    }
}
