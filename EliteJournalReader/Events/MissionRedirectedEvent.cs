using System.Text;

namespace EliteJournalReader.Events
{
    //When written: when a mission is updated with a new destination
    //Parameters
    //�	MissionID
    //�	MissionName
    //�	NewDestinationStation
    //�	OldDestinationStation
    //�	NewDestinationSystem
    //�	OldDestinationSystem

    public class MissionRedirectedEvent : JournalEvent<MissionRedirectedEvent.MissionRedirectedEventArgs>
    {
        public MissionRedirectedEvent() : base("MissionRedirected") { }

        public class MissionRedirectedEventArgs : JournalEventArgs
        {
            public ulong MissionID { get; set; }
            public string Name { get; set; }
            public string LocalisedName { get; set; }
            public string LocalisedName_Localised { get; set; }
            public string MissionName { get; set; }
            public string NewDestinationStation { get; set; }
            public string OldDestinationStation { get; set; }
            public string NewDestinationSystem { get; set; }
            public string OldDestinationSystem { get; set; }

            public override string ToString()
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine($"Time   :{Timestamp}");
                sb.AppendLine($"Name  :{Name}");

                return sb.ToString();
            }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Name(LocalisedName, Name), SummaryText.With("Now ", SummaryText.Join(NewDestinationStation, NewDestinationSystem)));
        }
    }
}
