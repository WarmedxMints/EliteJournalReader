using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace EliteJournalReader.Events
{
    //When written: when jumping from one star system to another
    //Parameters:
    //•	StarSystem: name of destination starsystem
    //•	StarPos: star position, as a Json array [x, y, z], in light years
    //•	Body: star’s body name
    //•	JumpDist: distance jumped
    //•	FuelUsed
    //•	FuelLevel
    //•	BoostUsed: whether FSD boost was used
    //•	SystemFaction: system controlling faction
    //    o Name
    //    o FactionState
    //•	SystemAllegiance
    //•	SystemEconomy
    //•	SystemSecondEconomy
    //•	SystemGovernment
    //•	SystemSecurity
    //•	Population
    //•	Wanted
    //•	Factions: an array of info for the local minor factions
    //    o Name
    //    o FactionState
    //    o Government
    //    o Influence
    //    o Happiness
    //    o MyReputation
    //    o PendingStates: array(if any) with State name and Trend value
    //    o RecovingStates: array(if any)with State name and Trend value
    //    o ActiveStates: array with State names (Note active states do not have a Trend value)
    //    o SquadronFaction:true (if player is in squadron aligned to this faction)
    //    o HappiestSystem:true (if player squadron faction, and this is happiest system)
    //    o HomeSystem:true(if player squadron faction, and this is home system)
    //•	Conflicts: an array of info about local conflicts(if any)
    //    o WarType
    //    o Status
    //    o Faction1: { Name, Stake, WonDays }
    //    o Faction2: { Name, Stake, WonDays }
    //If the player is pledged to a Power in Powerplay, and the star system is involved in powerplay,
    //•	Powers: a json array with the names of any powers contesting the system, or the name of the controlling power
    //•	PowerplayState: the system state – one of("InPrepareRadius", "Prepared", "Exploited", "Contested", "Controlled", "Turmoil", "HomeSystem")
    public class FSDJumpEvent : JournalEvent<FSDJumpEvent.FSDJumpEventArgs>
    {
        public FSDJumpEvent() : base("FSDJump") { }

        public class FSDJumpEventArgs : JournalEventArgs
        {
            public string StarSystem { get; set; }
            public ulong SystemAddress { get; set; }

            [JsonConverter(typeof(SystemPositionConverter))]
            public SystemPosition StarPos { get; set; }
            public bool Taxi { get; set; }
            public bool Multicrew { get; set; }
            public string Body { get; set; }
            public int BodyID { get; set; }
            public string BodyType { get; set; }
            public ThargoidWarData ThargoidWar { get; set; }
            public double JumpDist { get; set; }
            public double FuelUsed { get; set; }
            public double FuelLevel { get; set; }
            public bool BoostUsed { get; set; }
            /// <summary>The FSD boost level the game writes as BoostUsed, 0 if there was no boost</summary>
            [JsonIgnore]
            public int BoostLevel { get; set; }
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
            public long Population { get; set; }
            public bool Wanted { get; set; }
            public string ControllingPower { get; set; }
            public IReadOnlyCollection<string> Powers { get; set; }
            public double PowerplayStateControlProgress { get; set; }
            public int PowerplayStateReinforcement { get; set; }
            public int PowerplayStateUndermining { get; set; }

            [JsonConverter(typeof(ExtendedStringEnumConverter<PowerplayState>))]
            public PowerplayState PowerplayState { get; set; }
            public IReadOnlyCollection<Faction> Factions { get; set; }
            public IReadOnlyCollection<Conflict> Conflicts { get; set; }
            public IReadOnlyCollection<PowerConflict> PowerplayConflictProgress { get; set; }

            public override void PostProcess(JObject evt)
            {
                if (evt["BoostUsed"] is { Type: JTokenType.Integer } boost)
                    BoostLevel = boost.Value<int>();
            }

            public override JournalEventArgs Clone()
            {
                var clone = (FSDJumpEventArgs)base.Clone();
                clone.SystemFaction = SystemFaction?.Clone();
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
                => SummaryText.Join(StarSystem, $"{SummaryText.Number(JumpDist, 2)} ly", $"Used {SummaryText.Number(FuelUsed, 2)}t, {SummaryText.Number(FuelLevel, 2)}t left", SystemFaction?.Name);
        }
    }

    public record PowerConflict(string Power, double ConflictProgress)
    {
        public PowerConflict Copy() => new(Power, ConflictProgress);
    }
}
