namespace EliteJournalReader.Events
{
    //When written: when performing a full system scan(“Honk”)
    //Parameters:
    //•	Progress: (a value in range 0-1 showing how completely the system has been scanned)
    //•	BodyCount: number of stellar bodies in system
    //•	NonBodyCount: Number of non-body signals found
    public class FSSSignalDiscoveredEvent : JournalEvent<FSSSignalDiscoveredEvent.FSSSignalDiscoveredEventArgs>
    {
        public FSSSignalDiscoveredEvent() : base("FSSSignalDiscovered") { }

        public class FSSSignalDiscoveredEventArgs : JournalEventArgs
        {
            public string SignalName { get; set; }
            public string SignalName_Localised { get; set; }
            public string SpawningState { get; set; }
            public string SpawningState_Localised { get; set; }
            public string SignalType { get; set; }
            public string SpawningFaction { get; set; }
            public string SpawningFaction_Localised { get; set; }
            public double TimeRemaining { get; set; }
            public bool IsStation { get; set; } = false;
            public int ThreatLevel { get; set; } = 0;
            public ulong SystemAddress { get; set; }
            public string USSType { get; set; }
            public string USSType_Localised { get; set; }
            public string SpawningPower { get; set; }
            public string OpposingPower { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(SignalName_Localised, SignalName), SummaryText.Name(USSType_Localised, USSType), SummaryText.With("", SummaryText.Words(SignalType)), SummaryText.When(ThreatLevel > 0, $"Threat {ThreatLevel}"));
        }
    }
}
