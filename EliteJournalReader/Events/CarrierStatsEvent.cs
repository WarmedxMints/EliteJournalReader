using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EliteJournalReader.Events
{
    //When written: When owner opens carrier management
    //•	CarrierID: marketid
    //•	Callsign: string
    //•	Name: string
    //•	DockingAccess: all/none/friends/squadron/squadronfriends
    //•	AllowNotorious: bool
    //•	FuelLevel: int
    //•	JumpRangeCurr: float
    //•	JumpRangeMax: float
    //•	PendingDecommission: bool
    //•	SpaceUsage { TotalCapacity, Crew, Cargo, CargoSpaceReserved, ShipPacks, ModulePacks, FreeSpace
    //}
    //•	Finance { CarrierBalance, ReserveBalance, AvailableBalance, ReservePercent, TaxRate }
    //•	Crew[{ CrewRole, Activated, Enabled, CrewName },...]
    //•	ShipPacks[{ PackTheme, packTier },...]
    //•	ModulePacks[{PackTheme, packTier },...]
    public class CarrierStatsEvent : JournalEvent<CarrierStatsEvent.CarrierStatsEventArgs>
    {
        public CarrierStatsEvent() : base("CarrierStats") { }

        public class CarrierStatsEventArgs : JournalEventArgs
        {
            public ulong CarrierID { get; set; }
            public string Callsign { get; set; }
            public string CarrierType { get; set; }
            public string Name { get; set; }
            public string DockingAccess { get; set; }
            public bool AllowNotorious { get; set; }
            public int FuelLevel { get; set; }
            public double JumpRangeCurr { get; set; }
            public double JumpRangeMax { get; set; }
            public bool PendingDecommission { get; set; }
            public CarrierSpaceUsage SpaceUsage { get; set; }
            public CarrierFinance Finance { get; set; }
            public IReadOnlyList<CarrierCrew> Crew { get; set; }
            public IReadOnlyList<CarrierShipPack> ShipPacks { get; set; }
            public IReadOnlyList<CarrierModulePack> ModulePacks { get; set; }
        }

        public struct CarrierSpaceUsage
        {
            public int TotalCapacity { get; set; }
            public int Crew { get; set; }
            public int Cargo { get; set; }
            public int CargoSpaceReserved { get; set; }
            public int ShipPacks { get; set; }
            public int ModulePacks { get; set; }
            public long FreeSpace { get; set; }
        }

        public struct CarrierFinance
        {
            public long CarrierBalance { get; set; }
            public long ReserveBalance { get; set; }
            public long AvailableBalance { get; set; }
            public double ReservePercent { get; set; }
            public double TaxRate { get; set; }
            public double TaxRate_pioneersupplies { get; set; }
            public double TaxRate_shipyard { get; set; }
            public double TaxRate_rearm { get; set; }
            public double TaxRate_outfitting { get; set; }
            public double TaxRate_refuel { get; set; }
            public double TaxRate_repair { get; set; }
        }

        public struct CarrierCrew
        {
            [JsonConverter(typeof(ExtendedStringEnumConverter<CarrierCrewRole>))]
            public CarrierCrewRole CrewRole { get; set; }
            public bool Activated { get; set; }
            public bool Enabled { get; set; }
            public string CrewName { get; set; }
        }

        public struct CarrierShipPack
        {
            public string PackTheme { get; set; }
            public int PackTier { get; set; }
        }

        public struct CarrierModulePack
        {
            public string PackTheme { get; set; }
            public int PackTier { get; set; }
        }
    }
}
