using Newtonsoft.Json.Linq;
using System;

namespace EliteJournalReader
{
    public class JournalEventArgs : EventArgs
    {
        public JObject OriginalEvent { get; set; }

        public DateTime Timestamp { get; set; }

        public JournalEventArgs()
        {
        }

        public virtual void PostProcess(JObject evt) { }

        /// <summary>
        /// A single line describing the event, for showing in a list. Empty if there is nothing worth showing.
        /// Events without their own text get it from the values in their json.
        /// </summary>
        public virtual string GetSummary() => SummaryText.FromJson(OriginalEvent);

        public virtual JournalEventArgs Clone() => (JournalEventArgs)MemberwiseClone();
    }
}