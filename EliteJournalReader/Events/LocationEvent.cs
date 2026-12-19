using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //When written: at startup, or when being resurrected at a station
    //Parameters:
    //•	StarSystem: name of destination starsystem
    //•	StarPos: star position, as a Json array [x, y, z], in light years
    //•	Body: star’s body name
    //•	BodyType
    //•	DistFromStarLS: (unless close to main star)
    //•	Docked: true (if docked)
    //•	Latitude (if landed)
    //•	Longitude (if landed)
    //•	StationName: station name, (if docked)
    //•	StationType: (if docked)
    //•	MarketID
    //•	SystemFaction: star system controlling faction
    //    o Name
    //    o FactionState
    //•	Faction: star system controlling faction
    //•	FactionState
    //•	SystemAllegiance
    //•	SystemEconomy
    //•	SystemSecondEconomy
    //•	SystemGovernment
    //•	SystemSecurity
    //•	Wanted
    //•	Factions: an array with info on local minor factions (similar to FSDJump)
    //•	Conflicts: an array with info on local conflicts(similar to FSDJump)
    //If the player is pledged to a Power in Powerplay, and the star system is involved in powerplay,
    //•	Powers: a json array with the names of any powers contesting the system, or the name of the controlling power
    //•	PowerplayState: the system state – one of("InPrepareRadius", "Prepared", "Exploited", "Contested", "Controlled", "Turmoil", "HomeSystem")
    public class LocationEvent : JournalEvent<LocationEvent.LocationEventArgs>
    {
        public LocationEvent() : base("Location") { }

        public class LocationEventArgs : JournalEventArgs
        {
            public bool Taxi { get; set; }
            public bool Multicrew { get; set; }
            public bool InSRV { get; set; }
            public double DistFromStarLS { get; set; }
            public string StarSystem { get; set; }
            public ulong SystemAddress { get; set; }
            public ThargoidWarData ThargoidWar { get; set; }

            [JsonConverter(typeof(SystemPositionConverter))]
            public SystemPosition StarPos { get; set; }

            public string Body { get; set; }
            public int BodyID { get; set; }

            [JsonConverter(typeof(ExtendedStringEnumConverter<BodyType>))]
            public BodyType BodyType { get; set; }

            public bool Docked { get; set; }
            public bool OnFoot { get; set; }
            public double? Latitude { get; set; }
            public double? Longitude { get; set; }

            public string StationName { get; set; }
            public string StationName_Localised { get; set; }
            public string StationType { get; set; }
            public ulong MarketID { get; set; }
            public Faction StationFaction { get; set; }
            public string StationGovernment { get; set; }
            public string StationGovernment_Localised { get; set; }
            public string StationAllegiance { get; set; }
            public IReadOnlyList<string> StationServices { get; set; }
            public IReadOnlyList<Economy> StationEconomies { get; set; }
            public string StationEconomy { get; set; }
            public string StationEconomy_Localised { get; set; }
            public Faction SystemFaction { get; set; }
            public string SystemAllegiance { get; set; }
            public string SystemEconomy { get; set; }
            public string SystemEconomy_Localised { get; set; }
            public string SystemSecondEconomy { get; set; }
            public string SystemSecondEconomy_Localised { get; set; }
            public string SystemGovernment { get; set; }
            public string SystemGovernment_Localised { get; set; }
            public string SystemSecurity { get; set; }
            public string SystemSecurity_Localised { get; set; }


            public bool Wanted { get; set; }
            public long? Population { get; set; }

            public string ControllingPower { get; set; }
            public IReadOnlyCollection<string> Powers { get; set; }
            public double PowerplayStateControlProgress { get; set; }
            public int PowerplayStateReinforcement { get; set; }
            public int PowerplayStateUndermining { get; set; }

            [JsonConverter(typeof(ExtendedStringEnumConverter<PowerplayState>))]
            public PowerplayState PowerplayState { get; set; }

            public IReadOnlyList<Faction> Factions { get; set; }
            public IReadOnlyList<Conflict> Conflicts { get; set; }
            public IReadOnlyCollection<PowerConflict> PowerplayConflictProgress { get; set; }
            public override JournalEventArgs Clone()
            {
                var clone = (LocationEventArgs)base.Clone();
                clone.StationFaction = StationFaction?.Clone();
                clone.SystemFaction = SystemFaction?.Clone();
                clone.StationEconomies = StationEconomies?.Select(e => e.Clone()).ToArray();
                clone.Factions = Factions?.Select(f => f.Clone()).ToArray();
                clone.Conflicts = Conflicts?.Select(c => c.Clone()).ToArray();
                clone.PowerplayConflictProgress = PowerplayConflictProgress?.Select(c => c.Copy()).ToArray();
                return clone;
            }

            public string ControllingFactionState
            {
                get
                {
                    if (Factions.Count <= 0 || SystemFaction is null)
                    {
                        return "None";
                    }

                    var faction = Factions.FirstOrDefault(x => string.Equals(x.Name, SystemFaction.Name));

                    if (faction is null || faction.ActiveStates.Count == 0)
                    {
                        return "None";
                    }

                    var states = faction.ActiveStates.Select(x => x.State.SplitCamelCase());

                    return string.Join(", ", states);
                }
            }

            public override string GetSummary()
                => SummaryText.Join(StarSystem, SummaryText.When(Docked, "Docked at " + SummaryText.Name(StationName_Localised, StationName)), SummaryText.When(!Docked && Body != StarSystem, Body));
        }
    }
}
