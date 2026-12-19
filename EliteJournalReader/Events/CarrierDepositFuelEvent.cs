namespace EliteJournalReader.Events
{
    //When written: If you should ever reset your game
    //Parameters:
    //•	Name: commander name
    public class CarrierDepositFuelEvent : JournalEvent<CarrierDepositFuelEvent.CarrierDepositFuelEventArgs>
    {
        public CarrierDepositFuelEvent() : base("CarrierDepositFuel") { }

        public class CarrierDepositFuelEventArgs : JournalEventArgs
        {
            public ulong CarrierID { get; set; }
            public int Amount { get; set; }
            public int Total { get; set; }
            public string CarrierType { get; set; }
        }
    }
}
