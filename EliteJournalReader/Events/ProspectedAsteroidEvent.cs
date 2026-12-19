using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    public class ProspectedAsteroidEvent : JournalEvent<ProspectedAsteroidEvent.ProspectedAsteroidEventArgs>
    {
        public ProspectedAsteroidEvent() : base("ProspectedAsteroid") { }

        public class ProspectedAsteroidEventArgs : JournalEventArgs
        {
            public IReadOnlyList<AsteroidContent> Materials { get; set; }
            public string Content { get; set; }
            public string Content_Localised { get; set; }
            public string MotherlodeMaterial { get; set; }
            public string MotherlodeMaterial_Localised { get; set; }
            public double Percentage { get; set; }
            public double Remaining { get; set; }
        }
    }
}
