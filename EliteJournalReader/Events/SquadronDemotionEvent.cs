namespace EliteJournalReader.Events
{
    public class SquadronDemotionEvent : JournalEvent<SquadronDemotionEvent.SquadronDemotionEventArgs>
    {
        public SquadronDemotionEvent() : base("SquadronDemotion") { }

        public class SquadronDemotionEventArgs : JournalEventArgs
        {
            public string SquadronName { get; set; }
            public int OldRank { get; set; }
            public int NewRank { get; set; }
            public string NewRankName { get; set; }
            public string NewRankName_Localised { get; set; }
            public string OldRankName { get; set; }
            public string OldRankName_Localised { get; set; }
            public int SquadronID { get; set; }
        }
    }
}
