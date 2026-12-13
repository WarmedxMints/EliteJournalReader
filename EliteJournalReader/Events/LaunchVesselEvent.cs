namespace EliteJournalReader.Events
{
    public sealed class LaunchVesselEvent : JournalEvent<LaunchVesselEvent.LaunchVesselEventArgs>
    {
        public LaunchVesselEvent() : base("LaunchVessel") { }
        public sealed class LaunchVesselEventArgs : JournalEventArgs
        {
            public string VesselType { get; set; }
            public string VesselType_Localised { get; set; }
            public string Loadout { get; set; }
            public int ID { get; set; }
            public bool PlayerControlled { get; set; }
        }
    }
}
