using System.Linq;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //When written: player was killed
    //Parameters: 
    //•	KillerName
    //•	KillerShip
    //•	KillerRank
    //When written: player was killed by a wing
    //Parameters:
    //•	Killers: a JSON array of objects containing player name, ship, and rank
    public class DiedEvent : JournalEvent<DiedEvent.DiedEventArgs>
    {
        public DiedEvent() : base("Died") { }

        public class DiedEventArgs : JournalEventArgs
        {
            public string KillerName { get; set; }
            public string KillerName_Localised { get; set; }
            public string KillerShip { get; set; }
            public string KillerRank { get; set; }
            public struct Killer
            {
                public string Name;
                public string Ship;
                public string Rank;
                public string KillerName;
                public string KillerName_Localised;
                public string KillerRank;
                public string KillerShip;
            }

            public override void PostProcess(JObject evt)
            {
                if (evt == null) return;
                string killerName = evt.Value<string>("KillerName");
                if (!string.IsNullOrEmpty(killerName))
                {
                    // it was an individual
                    Killers = new Killer[1]
                    {
                        new() {
                            Name = killerName,
                            Ship = evt.Value<string>("KillerShip"),
                            Rank = evt.Value<string>("KillerRank")
                        }
                    };
                }
                else if (Killers != null)
                {
                    // Kills by a wing can have the same names as a single kill
                    Killers = Killers.Select(x => x with
                    {
                        Name = x.Name ?? x.KillerName,
                        Ship = x.Ship ?? x.KillerShip,
                        Rank = x.Rank ?? x.KillerRank
                    }).ToArray();
                }
            }

            public IReadOnlyList<Killer> Killers { get; set; }

            public override string GetSummary()
                => Killers is { Count: > 0 } ? SummaryText.With("Killed by ", SummaryText.Join(Killers.Select(x => SummaryText.Join(SummaryText.Name(Killers.Count == 1 ? KillerName_Localised : null, x.Name), SummaryText.Words(SummaryText.Name(null, x.Ship)), x.Rank)))) : string.Empty;
        }
    }
}
