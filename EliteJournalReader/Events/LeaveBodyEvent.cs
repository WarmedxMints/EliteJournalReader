namespace EliteJournalReader.Events
{
    //When written: when flying away from a planet, and distance increases above the 'Orbital Cruise' altitude
    //Parameters:
    //•	StarSystem
    //•	SystemAddress
    //•	Body
    //•	BodyID
    public class LeaveBodyEvent : JournalEvent<LeaveBodyEvent.LeaveBodyEventArgs>
    {
        public LeaveBodyEvent() : base("LeaveBody") { }

        public class LeaveBodyEventArgs : JournalEventArgs
        {
            public string StarSystem { get; set; }
            public ulong SystemAddress { get; set; }
            public string Body { get; set; }
            public uint BodyID { get; set; }

            public override string GetSummary()
                => SummaryText.Join(string.IsNullOrEmpty(Body) ? StarSystem : Body);
        }
    }
}
