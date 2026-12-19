namespace EliteJournalReader.Events
{
    //When written: when a text message is sent to another player
    //Parameters:
    //•	To
    //•	Message
    public class SendTextEvent : JournalEvent<SendTextEvent.SendTextEventArgs>
    {
        public SendTextEvent() : base("SendText") { }

        public class SendTextEventArgs : JournalEventArgs
        {
            public string To { get; set; }
            public string To_Localised { get; set; }
            public string Message { get; set; }
            public string Channel { get; set; }
            public string Sent { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.With("To ", SummaryText.Name(null, To)), Message);
        }
    }
}
