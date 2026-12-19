using System.Collections.Generic;
using Newtonsoft.Json;

namespace EliteJournalReader.Events
{
    public class NavRouteEvent : JournalEvent<NavRouteEvent.NavRouteEventArgs>
    {
        public NavRouteEvent() : base("NavRoute") { }

        public class NavRouteEventArgs : JournalEventArgs
        {
            public string StarSystem { get; set; }

            public ulong SystemAddress { get; set; }

            [JsonConverter(typeof(SystemPositionConverter))]
            public SystemPosition StarPos { get; set; }

            public string StarClass { get; set; }
            // Only in NavRoute.json
            public IReadOnlyList<RouteElement> Route { get; set; }
        }
    }
}