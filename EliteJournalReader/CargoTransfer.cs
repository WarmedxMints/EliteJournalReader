namespace EliteJournalReader
{
    public struct CargoTransferInfo
    {
        public string Type { get; set; }
        public string Type_Localised { get; set; }
        public int Count { get; set; }
        public CargoTransferDirection Direction { get; set; }
        public ulong MissionID { get; set; }
    }
}

