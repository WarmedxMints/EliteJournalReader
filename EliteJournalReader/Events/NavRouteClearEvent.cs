using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class NavRouteClearEvent : JournalEvent<NavRouteClearEvent.NavRoutClearEventArgs>
    {
        public NavRouteClearEvent() : base("NavRouteClear") { }

        public class NavRoutClearEventArgs : JournalEventArgs
        {
            public IReadOnlyList<RouteElement> Route { get; set; }
        }
    }
}
