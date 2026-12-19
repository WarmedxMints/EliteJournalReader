namespace EliteJournalReader.Events
{
    //    When written: after using the �Surface Area Analysis� scanner
    //    Parameters:
    //�	Bodyname
    //�	BodyID
    //�	ProbesUsed: (int)
    //�	EfficiencyTarget: (int)

    public class SAAScanCompleteEvent : JournalEvent<SAAScanCompleteEvent.SAAScanCompleteEventArgs>
    {
        public SAAScanCompleteEvent() : base("SAAScanComplete") { }

        public class SAAScanCompleteEventArgs : JournalEventArgs
        {
            public ulong SystemAddress { get; set; }
            public string BodyName { get; set; }
            public int BodyID { get; set; }
            public int ProbesUsed { get; set; }
            public int EfficiencyTarget { get; set; }

            public override string GetSummary()
                => SummaryText.Join(BodyName, SummaryText.Count(ProbesUsed, "probe") + " used", $"Target {EfficiencyTarget}");
        }
    }
}
