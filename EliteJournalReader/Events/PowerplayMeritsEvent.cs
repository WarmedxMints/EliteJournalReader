namespace EliteJournalReader.Events
{
    public sealed class PowerplayMeritsEvent : JournalEvent<PowerplayMeritsEvent.PowerplayMeritsEventArgs>
    {
        public PowerplayMeritsEvent() : base("PowerplayMerits") { }

        public class PowerplayMeritsEventArgs : JournalEventArgs
        {
            public string Power { get; set; }
            public int MeritsGained { get; set; }
            public ulong TotalMerits { get; set; }

            public override string GetSummary()
                => SummaryText.Join(Power, $"+{SummaryText.Number(MeritsGained)} merits", $"{SummaryText.Number(TotalMerits)} total");
        }
    }
}
