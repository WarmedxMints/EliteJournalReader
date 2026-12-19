namespace EliteJournalReader.Events
{
    //When Written: when a mission has been abandoned
    //Parameters:
    //•	Name: name of mission
    public class MissionAbandonedEvent : JournalEvent<MissionAbandonedEvent.MissionAbandonedEventArgs>
    {
        public MissionAbandonedEvent() : base("MissionAbandoned") { }

        public class MissionAbandonedEventArgs : JournalEventArgs
        {
            public string Name { get; set; }
            public string LocalisedName { get; set; }
            public ulong MissionID { get; set; }
            public int Fine { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(LocalisedName, Name), SummaryText.CreditsIfAny("Fine ", Fine));
        }
    }
}
