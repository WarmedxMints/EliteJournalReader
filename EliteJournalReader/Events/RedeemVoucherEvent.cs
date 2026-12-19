using System.Linq;
using System.Collections.Generic;

namespace EliteJournalReader.Events
{
    //When Written: when claiming payment for combat bounties and bonds
    //Parameters:
    //•	Type
    //•	Amount
    public class RedeemVoucherEvent : JournalEvent<RedeemVoucherEvent.RedeemVoucherEventArgs>
    {
        public RedeemVoucherEvent() : base("RedeemVoucher") { }

        public class RedeemVoucherEventArgs : JournalEventArgs
        {
            public struct FactionAmount
            {
                public string Faction;
                public long Amount;
            }

            public string Type { get; set; }
            public long Amount { get; set; }
            public string Faction { get; set; }
            public double? BrokerPercentage { get; set; }
            public IReadOnlyList<FactionAmount> Factions { get; set; }

            public override string GetSummary()
                => SummaryText.Join(SummaryText.Words(SummaryText.Name(null, Type)), SummaryText.Credits(Amount), string.IsNullOrEmpty(Faction) && Factions != null ? SummaryText.Join(Factions.Select(x => x.Faction)) : Faction);
        }
    }
}
