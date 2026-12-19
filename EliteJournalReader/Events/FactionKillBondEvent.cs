namespace EliteJournalReader.Events
{
    //When written: Player rewarded for taking Part in a combat zone
    //Parameters: 
    //•	Reward
    //•	AwardingFaction
    //•	VictimFaction
    public class FactionKillBondEvent : JournalEvent<FactionKillBondEvent.FactionKillBondEventArgs>
    {
        public FactionKillBondEvent() : base("FactionKillBond") { }

        public class FactionKillBondEventArgs : JournalEventArgs
        {
            public string AwardingFaction { get; set; }
            public string AwardingFaction_Localised { get; set; }
            public string VictimFaction { get; set; }
            public string VictimFaction_Localised { get; set; }
            public int Reward { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Credits(Reward), SummaryText.With("From ", SummaryText.Name(AwardingFaction_Localised, AwardingFaction)), SummaryText.With("Against ", SummaryText.Name(VictimFaction_Localised, VictimFaction)));
        }
    }
}
