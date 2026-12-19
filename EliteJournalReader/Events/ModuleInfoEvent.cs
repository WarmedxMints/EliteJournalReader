using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //When written: when docking an SRV with the ship
    //Parameters: none
    public class ModuleInfoEvent : JournalEvent<ModuleInfoEvent.ModuleInfoEventArgs>
    {
        public ModuleInfoEvent() : base("ModuleInfo") { }

        public class ModuleInfoEventArgs : JournalEventArgs
        {
            // Only in ModulesInfo.json
            public IReadOnlyList<ModuleInfoItem> Modules { get; set; }
        }
    }

    public class ModuleInfoItem
    {
        public string Slot { get; set; }
        public string Item { get; set; }
        public double Power { get; set; }
        public int Priority { get; set; }
    }
}
