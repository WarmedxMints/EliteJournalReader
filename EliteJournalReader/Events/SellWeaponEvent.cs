using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class SellWeaponEvent : JournalEvent<SellWeaponEvent.SellWeaponEventArgs>
    {
        public SellWeaponEvent() : base("SellWeapon") { }

        public class SellWeaponEventArgs : JournalEventArgs
        {
            public string Name { get; set; }
            public string Name_Localised { get; set; }
            public int Price { get; set; }
            public long SuitModuleID { get; set; }
            public string Class { get; set; }
            public IReadOnlyList<string> WeaponMods { get; set; }
        }
    }
}