namespace EliteJournalReader
{
    /// <summary>
    /// A faction or power a crime counts against. Which values are written depends on the event
    /// </summary>
    public class CrimeJurisdiction
    {
        /// <summary>Faction or Power</summary>
        public string Type { get; set; }
        public string Name { get; set; }
        public string Name_Localised { get; set; }
        public long? FactionID { get; set; }
        public long? PowerID { get; set; }
        public long? Fine { get; set; }
        public long? Bounty { get; set; }
        public bool? Confirmed { get; set; }
        public bool? Hostile { get; set; }
        public long? ConfirmedFine { get; set; }
        public long? ConfirmedBounty { get; set; }
        public int? CrimeTier { get; set; }
    }
}
