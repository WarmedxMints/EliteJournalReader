namespace EliteJournalReader.Events
{
    //When written: when a docking request is granted
    //Parameters:
    //•	StationName: name of station
    //•	LandingPad: pad number
    public class DockingGrantedEvent : JournalEvent<DockingGrantedEvent.DockingGrantedEventArgs>
    {
        public DockingGrantedEvent() : base("DockingGranted") { }

        public class DockingGrantedEventArgs : JournalEventArgs
        {
            public string StationName { get; set; }
            public string StationName_Localised { get; set; }
            public string StationType { get; set; }
            public long MarketID { get; set; }
            public int LandingPad { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(StationName_Localised, StationName), $"Pad {LandingPad}");
        }
    }
}
