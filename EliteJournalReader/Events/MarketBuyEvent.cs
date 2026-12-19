namespace EliteJournalReader.Events
{
    //When Written: when purchasing goods in the market
    //Parameters:
    //•	Type: cargo type
    //•	Count: number of units
    //•	BuyPrice: cost per unit
    //•	TotalCost: total cost
    public class MarketBuyEvent : JournalEvent<MarketBuyEvent.MarketBuyEventArgs>
    {
        public MarketBuyEvent() : base("MarketBuy") { }

        public class MarketBuyEventArgs : JournalEventArgs
        {
            public ulong MarketID { get; set; }
            public string Type { get; set; }
            public string Type_Localised { get; set; }
            public long Count { get; set; }
            public int BuyPrice { get; set; }
            public long TotalCost { get; set; }

            public override string GetSummary()
                => SummaryText.Join($"{SummaryText.Name(Type_Localised, Type)} x{SummaryText.Number(Count)}", $"{SummaryText.Credits(BuyPrice)} each", $"{SummaryText.Credits(TotalCost)} total");
        }
    }
}
