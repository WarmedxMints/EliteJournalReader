using Newtonsoft.Json;

namespace EliteJournalReader.Events
{
    public class FileheaderEvent : JournalEvent<FileheaderEvent.FileheaderEventArgs>
    {
        public FileheaderEvent() : base("Fileheader") { }

        public class FileheaderEventArgs : JournalEventArgs
        {
            [JsonProperty("part")]
            public int Part { get; set; }
            [JsonProperty("language")]
            public string Language { get; set; }
            public bool Odyssey { get; set; }
            [JsonProperty("gameversion")]
            public string Gameversion { get; set; }
            [JsonProperty("build")]
            public string Build { get; set; }
        }
    }
}
