namespace EliteJournalReader.Events
{
    //When Written: when scooping cargo from space or planet surface
    //Parameters:
    //�	Type: cargo type
    //�	Stolen: whether stolen goods
    public class CollectCargoEvent : JournalEvent<CollectCargoEvent.CollectCargoEventArgs>
    {
        public CollectCargoEvent() : base("CollectCargo") { }

        public class CollectCargoEventArgs : JournalEventArgs
        {
            public string Type { get; set; }
            public string Type_Localised { get; set; }
            public bool Stolen { get; set; }
            public ulong MissionID { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(Type_Localised, Type), SummaryText.When(Stolen, "Stolen"));
        }
    }
}
