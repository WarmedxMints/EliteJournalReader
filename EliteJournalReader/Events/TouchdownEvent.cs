namespace EliteJournalReader.Events
{
    //When written: landing on a planet surface
    //Parameters:
    //•	Latitude
    //•	Longitude
    //•	PlayerControlled: (bool) false if ship was recalled from SRV, true if player is landing
    public class TouchdownEvent : JournalEvent<TouchdownEvent.TouchdownEventArgs>
    {
        public TouchdownEvent() : base("Touchdown") { }

        public class TouchdownEventArgs : JournalEventArgs
        {
            public bool PlayerControlled { get; set; }
            public bool Taxi { get; set; }
            public bool Multicrew { get; set; }
            public string StarSystem { get; set; }
            public ulong SystemAddress { get; set; }
            public string Body { get; set; }
            public int BodyID { get; set; }
            public bool OnStation { get; set; }
            public bool OnPlanet { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public string NearestDestination { get; set; }
            public string NearestDestination_Localised { get; set; }

            public override string GetSummary()
                => SummaryText.Join(string.IsNullOrEmpty(Body) ? StarSystem : Body, SummaryText.PositionIfKnown(Latitude, Longitude), SummaryText.Name(NearestDestination_Localised, NearestDestination));
        }
    }
}
