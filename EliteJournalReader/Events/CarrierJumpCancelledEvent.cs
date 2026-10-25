namespace EliteJournalReader.Events
{
    public class CarrierJumpCancelledEvent : JournalEvent<CarrierJumpCancelledEvent.CarrierJumpCancelledEventArgs>
    {
        public CarrierJumpCancelledEvent() : base("CarrierJumpCancelled") { }

        public class CarrierJumpCancelledEventArgs : JournalEventArgs
        {
            public ulong CarrierID { get; set; }
            public string CarrierType { get; set; }
        }
    }
}