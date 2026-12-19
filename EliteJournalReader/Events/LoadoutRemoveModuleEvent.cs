using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class LoadoutRemoveModuleEvent : JournalEvent<LoadoutRemoveModuleEvent.LoadoutRemoveModuleEventArgs>
    {
        public LoadoutRemoveModuleEvent() : base("LoadoutRemoveModule") { }

        public class LoadoutRemoveModuleEventArgs : JournalEventArgs
        {
            public long SuitID { get; set; }
            public string SuitName { get; set; }
            public string SuitName_Localised { get; set; }
            public long LoadoutID { get; set; }
            public string LoadoutName { get; set; }
            public string ModuleName { get; set; }
            public string ModuleName_Localised { get; set; }
            public string SlotName { get; set; }
            public long SuitModuleID { get; set; }
            public string Class { get; set; }
            public IReadOnlyList<string> WeaponMods { get; set; }
        }
    }
}