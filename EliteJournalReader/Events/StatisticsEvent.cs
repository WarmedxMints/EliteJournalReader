namespace EliteJournalReader.Events
{
    //When written: at startup
    //This line contains the information displayed in the statistics panel on the right side of the cockpit

    //Parameters:
    //•	Bank_Account
    //o   Current_Wealth Spent_On_Ships
    //o Spent_On_Outfitting Spent_On_Repairs
    //o   Spent_On_Fuel
    //o   Spent_On_Ammo_Consumables
    //o   Insurance_Claims
    //o   Spent_On_Insurance
    //•	Combat
    //o   Bounties_Claimed
    //o   Bounty_Hunting_Profit
    //o   Combat_Bonds
    //o   Combat_Bond_Profits
    //o   Assassinations
    //o   Assassination_Profits
    //o   Highest_Single_Reward
    //o   Skimmers_Killed 
    //•	Crime
    //o   Fines
    //o   Total_Fines
    //o   Bounties_Received
    //o   Total_Bounties
    //o   Highest_Bounty
    //•	Smuggling
    //o   Black_Markets_Traded_With
    //o   Black_Markets_Profits
    //o   Resources_Smuggled
    //o   Average_Profit
    //o   Highest_Single_Transaction 
    //•	Trading
    //o   Markets_Traded_With
    //o   Market_Profits
    //o   Resources_Traded
    //o   Average_Profit
    //o   Highest_Single_Transaction 
    //•	Mining
    //o   Mining_Profits
    //o   Quantity_Mined
    //o   Materials_Collected 
    //•	Exploration
    //o   Systems_Visited
    //o   Fuel_Scooped
    //o   Fuel_Purchased
    //o   Exploration_Profits
    //o   Planets_Scanned_To_Level_2
    //o   Planets_Scanned_To_Level_3
    //o   Highest_Payout
    //o   Total_Hyperspace_Distance
    //o   Total_Hyperspace_Jumps
    //o   Greatest_Distance_From_Start
    //o   Time_Played 
    //•	Passengers
    //o   Passengers_Missions_Bulk
    //o   Passengers_Missions_VIP
    //o   Passengers_Missions_Delivered
    //o   Passengers_Missions_Ejected 
    //•	Search_And_Rescue
    //o   SearchRescue_Traded
    //o   SearchRescue_Profit
    //o   SearchRescue_Count 
    //•	Crafting
    //o   Spent_On_Crafting
    //o   Count_Of_Used_Engineers
    //o   Recipes_Generated
    //o   Recipes_Generated_Rank_1
    //o   Recipes_Generated_Rank_2
    //o   Recipes_Generated_Rank_3
    //o   Recipes_Generated_Rank_4
    //o   Recipes_Generated_Rank_5
    //o   Recipes_Applied
    //o   Recipes_Applied_Rank_1
    //o   Recipes_Applied_Rank_2
    //o   Recipes_Applied_Rank_3
    //o   Recipes_Applied_Rank_4
    //o   Recipes_Applied_Rank_5
    //o   Recipes_Applied_On_Previously_Modified_Modules 
    //•	Crew
    //o   NpcCrew_TotalWages
    //o   NpcCrew_Hired
    //o   NpcCrew_Fired
    //o   NpcCrew_Died
    //•	Multicrew
    //o   Multicrew_Time_Total
    //o   Multicrew_Gunner_Time_Total
    //o   Multicrew_Fighter_Time_Total
    //o   Multicrew_Credits_Total
    //o   Multicrew_Fines_Total

    //Note times are in seconds
    public class StatisticsEvent : JournalEvent<StatisticsEvent.StatisticsEventArgs>
    {
        public StatisticsEvent() : base("Statistics") { }

        public class StatisticsEventArgs : JournalEventArgs
        {
            public BankAccount Bank_Account { get; set; }
            public Combat Combat { get; set; }
            public Crime Crime { get; set; }
            public Smuggling Smuggling { get; set; }
            public Trading Trading { get; set; }
            public Mining Mining { get; set; }
            public Exploration Exploration { get; set; }
            public Passengers Passengers { get; set; }
            public SearchAndRescue Search_And_Rescue { get; set; }
            public Crafting Crafting { get; set; }
            public Crew Crew { get; set; }
            public Multicrew Multicrew { get; set; }
            public ThargoidEncounters TG_Encounters { get; set; }
            public CQC CQC { get; set; }
            public MaterialsTrader Material_Trader_Stats { get; set; }
            public FLEETCARRIER FLEETCARRIER { get; set; }
            public Exobiology Exobiology { get; set; }
            public Squadron Squadron { get; set; }

        }

        public struct Squadron
        {
            public long Squadron_Bank_Credits_Deposited;
            public long Squadron_Bank_Credits_Withdrawn;
            public long Squadron_Bank_Commodities_Deposited_Num;
            public long Squadron_Bank_Commodities_Deposited_Value;
            public long Squadron_Bank_Commodities_Withdrawn_Num;
            public long Squadron_Bank_Commodities_Withdrawn_Value;
            public long Squadron_Bank_PersonalAssets_Deposited_Num;
            public long Squadron_Bank_PersonalAssets_Deposited_Value;
            public long Squadron_Bank_PersonalAssets_Withdrawn_Num;
            public long Squadron_Bank_PersonalAssets_Withdrawn_Value;
            public long Squadron_Bank_Ships_Deposited_Num;
            public long Squadron_Bank_Ships_Deposited_Value;
            public long Squadron_Leaderboard_aegis_highestcontribution;
            public long Squadron_Leaderboard_bgs_highestcontribution;
            public long Squadron_Leaderboard_bounty_highestcontribution;
            public long Squadron_Leaderboard_colonisation_contribution_highestcontribution;
            public long Squadron_Leaderboard_combat_highestcontribution;
            public long Squadron_Leaderboard_cqc_highestcontribution;
            public long Squadron_Leaderboard_exploration_highestcontribution;
            public long Squadron_Leaderboard_mining_highestcontribution;
            public long Squadron_Leaderboard_powerplay_highestcontribution;
            public long Squadron_Leaderboard_trade_highestcontribution;
            public long Squadron_Leaderboard_trade_illicit_highestcontribution;
            public long Squadron_Leaderboard_podiums;
            public long Squadron_Leaderboard_operationscore_highestcontribution;
        }
        public struct BankAccount
        {
            public long Current_Wealth { get; set; }
            public long Spent_On_Outfitting { get; set; }
            public long Spent_On_Repairs { get; set; }
            public long Spent_On_Fuel { get; set; }
            public long Spent_On_Ammo_Consumables { get; set; }
            public long Insurance_Claims { get; set; }
            public long Spent_On_Insurance { get; set; }
            public long MercCoins_Current { get; set; }
            public long MercCoins_Spent_On_Engineering { get; set; }
            public long MercCoins_Spent_On_MercGear { get; set; }
            public long MercCoins_Total_Earned { get; set; }
            public long MercCoins_Total_Spent { get; set; }
            public long Owned_Ship_Count { get; set; }
            public long Premium_Stock_Bought { get; set; }
            public long Spent_On_Premium_Stock { get; set; }
            public long Spent_On_Ships { get; set; }
            public long Spent_On_Suit_Consumables { get; set; }
            public long Spent_On_Suits { get; set; }
            public long Spent_On_Weapons { get; set; }
            public long Suits_Owned { get; set; }
            public long Weapons_Owned { get; set; }
        }

        public struct Combat
        {
            public long Bounties_Claimed { get; set; }
            public long Bounty_Hunting_Profit { get; set; }
            public long Combat_Bonds { get; set; }
            public long Combat_Bonds_Profits { get; set; }
            public long Assassinations { get; set; }
            public long Assassinations_Profits { get; set; }
            public long Highest_Single_Reward { get; set; }
            public long Skimmers_Killed { get; set; }
            public long Assassination_Profits { get; set; }
            public long Combat_Bond_Profits { get; set; }
            public long ConflictZone_High { get; set; }
            public long ConflictZone_High_Wins { get; set; }
            public long ConflictZone_Low { get; set; }
            public long ConflictZone_Low_Wins { get; set; }
            public long ConflictZone_Medium { get; set; }
            public long ConflictZone_Medium_Wins { get; set; }
            public long ConflictZone_Total { get; set; }
            public long ConflictZone_Total_Wins { get; set; }
            public long Dropships_Booked { get; set; }
            public long Dropships_Cancelled { get; set; }
            public long Dropships_Taken { get; set; }
            public long OnFoot_Combat_Bonds { get; set; }
            public long OnFoot_Combat_Bonds_Profits { get; set; }
            public long OnFoot_Scavs_Killed { get; set; }
            public long OnFoot_Ships_Destroyed { get; set; }
            public long OnFoot_Skimmers_Killed { get; set; }
            public long OnFoot_Vehicles_Destroyed { get; set; }
            public long Settlement_Conquered { get; set; }
            public long Settlement_Defended { get; set; }
        }

        public struct Crime
        {
            public long Fines { get; set; }
            public long Total_Fines { get; set; }
            public long Bounties_Received { get; set; }
            public long Total_Bounties { get; set; }
            public long Highest_Bounty { get; set; }
            public long Citizens_Murdered { get; set; }
            public long Data_Stolen { get; set; }
            public long Goods_Stolen { get; set; }
            public long Guards_Murdered { get; set; }
            public long Malware_Uploaded { get; set; }
            public long Notoriety { get; set; }
            public long Omnipol_Murdered { get; set; }
            public long Payoff_contact_Count { get; set; }
            public long Payoff_contact_Total { get; set; }
            public long Payoff_shipscan_Count { get; set; }
            public long Payoff_shipscan_Total { get; set; }
            public long Payoff_underworld_Count { get; set; }
            public long Payoff_underworld_Total { get; set; }
            public long pfb_highest { get; set; }
            public long pfb_received { get; set; }
            public long pfb_total { get; set; }
            public long Piracy_Demands_Total { get; set; }
            public long Piracy_Demands_Trustworthy { get; set; }
            public long PP2_Bounties_Received { get; set; }
            public long PP2_Fines { get; set; }
            public long PP2_Highest_Bounty { get; set; }
            public long PP2_Total_Bounties { get; set; }
            public long PP2_Total_Fines { get; set; }
            public long Production_Sabotage { get; set; }
            public long Production_Theft { get; set; }
            public long Profiles_Cloned { get; set; }
            public long Sample_Stolen { get; set; }
            public long Settlements_State_Shutdown { get; set; }
            public long Total_Cleared_Unclaimed_Bounties { get; set; }
            public long Total_Cleared_Unclaimed_Crimes { get; set; }
            public long Total_Murders { get; set; }
            public long Total_Stolen { get; set; }
            public long Turrets_Destroyed { get; set; }
            public long Turrets_Overloaded { get; set; }
            public long Turrets_Total { get; set; }
            public long Value_Stolen_StateChange { get; set; }
        }

        public struct Smuggling
        {
            public long Black_Markets_Traded_With { get; set; }
            public long Black_Markets_Profit { get; set; }
            public long Resources_Smuggled { get; set; }
            public double Average_Profit { get; set; }
            public long Highest_Single_Transaction { get; set; }
            public long Black_Markets_Profits { get; set; }
            public double illegalGoods_Average_Profit { get; set; }
            public double illegalGoods_Highest_ProfitPerItem { get; set; }
            public long illegalGoods_Highest_Single_Transaction { get; set; }
            public long illegalGoods_Profits { get; set; }
            public long illegalGoods_Qty { get; set; }
            public double stolenGoods_Average_Profit { get; set; }
            public double stolenGoods_Highest_ProfitPerItem { get; set; }
            public long stolenGoods_Highest_Single_Transaction { get; set; }
            public long stolenGoods_Profits { get; set; }
            public long stolenGoods_Qty { get; set; }
        }

        public struct Trading
        {
            public long Markets_Traded_With { get; set; }
            public long Markets_Profits { get; set; }
            public long Resources_Traded { get; set; }
            public double Average_Profit { get; set; }
            public long Highest_Single_Transaction { get; set; }
            public long Assets_Sold { get; set; }
            public long Data_Sold { get; set; }
            public long Goods_Sold { get; set; }
            public long Market_Profits { get; set; }
        }

        public struct Mining
        {
            public long Mining_Profits { get; set; }
            public long Quantity_Mined { get; set; }
            public long Materials_Collected { get; set; }
        }

        public struct Exploration
        {
            public long Systems_Visited { get; set; }
            public double Fuel_Scooped { get; set; }
            public double Fuel_Purchased { get; set; }
            public long Planets_Scanned_To_Level_2 { get; set; }
            public long Planets_Scanned_To_Level_3 { get; set; }
            public long Highest_Payout { get; set; }
            public long Total_Hyperspace_Distance { get; set; }
            public long Total_Hyperspace_Jumps { get; set; }
            public double Greatest_Distance_From_Start { get; set; }
            public long Time_Played { get; set; }
            public long Efficient_Scans { get; set; }
            public long Exploration_Profits { get; set; }
            public long First_Footfalls { get; set; }
            public long OnFoot_Distance_Travelled { get; set; }
            public long Planet_Footfalls { get; set; }
            public long Settlements_Visited { get; set; }
            public double Shuttle_Distance_Travelled { get; set; }
            public long Shuttle_Journeys { get; set; }
            public long Spent_On_Shuttles { get; set; }
        }

        public struct Passengers
        {
            public long Passengers_Missions_Bulk { get; set; }
            public long Passengers_Missions_VIP { get; set; }
            public long Passengers_Missions_Delivered { get; set; }
            public long Passengers_Missions_Ejected { get; set; }
            public long Passengers_Missions_Accepted { get; set; }
            public long Passengers_Missions_AidWorker_bulk_delivered { get; set; }
            public long Passengers_Missions_AidWorker_bulk_ejected { get; set; }
            public long Passengers_Missions_AidWorker_vip_delivered { get; set; }
            public long Passengers_Missions_AidWorker_vip_ejected { get; set; }
            public long Passengers_Missions_Businessmen_bulk_delivered { get; set; }
            public long Passengers_Missions_Businessmen_bulk_ejected { get; set; }
            public long Passengers_Missions_Businessmen_vip_delivered { get; set; }
            public long Passengers_Missions_Businessmen_vip_ejected { get; set; }
            public long Passengers_Missions_Celebrities_bulk_delivered { get; set; }
            public long Passengers_Missions_Celebrities_bulk_ejected { get; set; }
            public long Passengers_Missions_Celebrities_vip_delivered { get; set; }
            public long Passengers_Missions_Celebrities_vip_ejected { get; set; }
            public long Passengers_Missions_Criminal_bulk_delivered { get; set; }
            public long Passengers_Missions_Criminal_bulk_ejected { get; set; }
            public long Passengers_Missions_Criminal_vip_delivered { get; set; }
            public long Passengers_Missions_Criminal_vip_ejected { get; set; }
            public long Passengers_Missions_Disgruntled { get; set; }
            public long Passengers_Missions_Disgruntled_bulk_delivered { get; set; }
            public long Passengers_Missions_Disgruntled_bulk_ejected { get; set; }
            public long Passengers_Missions_Disgruntled_vip_delivered { get; set; }
            public long Passengers_Missions_Disgruntled_vip_ejected { get; set; }
            public long Passengers_Missions_Explorers_bulk_delivered { get; set; }
            public long Passengers_Missions_Explorers_bulk_ejected { get; set; }
            public long Passengers_Missions_Explorers_vip_delivered { get; set; }
            public long Passengers_Missions_Explorers_vip_ejected { get; set; }
            public long Passengers_Missions_FreedomFighters_bulk_delivered { get; set; }
            public long Passengers_Missions_FreedomFighters_bulk_ejected { get; set; }
            public long Passengers_Missions_FreedomFighters_vip_delivered { get; set; }
            public long Passengers_Missions_FreedomFighters_vip_ejected { get; set; }
            public long Passengers_Missions_HeadOfState_bulk_delivered { get; set; }
            public long Passengers_Missions_HeadOfState_bulk_ejected { get; set; }
            public long Passengers_Missions_HeadOfState_vip_delivered { get; set; }
            public long Passengers_Missions_HeadOfState_vip_ejected { get; set; }
            public long Passengers_Missions_Medical_bulk_delivered { get; set; }
            public long Passengers_Missions_Medical_bulk_ejected { get; set; }
            public long Passengers_Missions_Medical_vip_delivered { get; set; }
            public long Passengers_Missions_Medical_vip_ejected { get; set; }
            public long Passengers_Missions_PoliticalPrisoner_bulk_delivered { get; set; }
            public long Passengers_Missions_PoliticalPrisoner_bulk_ejected { get; set; }
            public long Passengers_Missions_PoliticalPrisoner_vip_delivered { get; set; }
            public long Passengers_Missions_PoliticalPrisoner_vip_ejected { get; set; }
            public long Passengers_Missions_Politicians_bulk_delivered { get; set; }
            public long Passengers_Missions_Politicians_bulk_ejected { get; set; }
            public long Passengers_Missions_Politicians_vip_delivered { get; set; }
            public long Passengers_Missions_Politicians_vip_ejected { get; set; }
            public long Passengers_Missions_POW_bulk_delivered { get; set; }
            public long Passengers_Missions_POW_bulk_ejected { get; set; }
            public long Passengers_Missions_POW_vip_delivered { get; set; }
            public long Passengers_Missions_POW_vip_ejected { get; set; }
            public long Passengers_Missions_Prisoners_bulk_delivered { get; set; }
            public long Passengers_Missions_Prisoners_bulk_ejected { get; set; }
            public long Passengers_Missions_Prisoners_vip_delivered { get; set; }
            public long Passengers_Missions_Prisoners_vip_ejected { get; set; }
            public long Passengers_Missions_Protestors_bulk_delivered { get; set; }
            public long Passengers_Missions_Protestors_bulk_ejected { get; set; }
            public long Passengers_Missions_Protestors_vip_delivered { get; set; }
            public long Passengers_Missions_Protestors_vip_ejected { get; set; }
            public long Passengers_Missions_Refugee_bulk_delivered { get; set; }
            public long Passengers_Missions_Refugee_bulk_ejected { get; set; }
            public long Passengers_Missions_Refugee_vip_delivered { get; set; }
            public long Passengers_Missions_Refugee_vip_ejected { get; set; }
            public long Passengers_Missions_ScienceTeams_bulk_delivered { get; set; }
            public long Passengers_Missions_ScienceTeams_bulk_ejected { get; set; }
            public long Passengers_Missions_ScienceTeams_vip_delivered { get; set; }
            public long Passengers_Missions_ScienceTeams_vip_ejected { get; set; }
            public long Passengers_Missions_SecurityForces_bulk_delivered { get; set; }
            public long Passengers_Missions_SecurityForces_bulk_ejected { get; set; }
            public long Passengers_Missions_SecurityForces_vip_delivered { get; set; }
            public long Passengers_Missions_SecurityForces_vip_ejected { get; set; }
            public long Passengers_Missions_Soldiers_bulk_delivered { get; set; }
            public long Passengers_Missions_Soldiers_bulk_ejected { get; set; }
            public long Passengers_Missions_Soldiers_vip_delivered { get; set; }
            public long Passengers_Missions_Soldiers_vip_ejected { get; set; }
            public long Passengers_Missions_Tourist_bulk_delivered { get; set; }
            public long Passengers_Missions_Tourist_bulk_ejected { get; set; }
            public long Passengers_Missions_Tourist_vip_delivered { get; set; }
            public long Passengers_Missions_Tourist_vip_ejected { get; set; }
        }

        public struct SearchAndRescue
        {
            public long SearchRescue_Traded { get; set; }
            public long SearchRescue_Profit { get; set; }
            public long SearchRescue_Count { get; set; }
            public long Maglocks_Opened { get; set; }
            public long Panels_Opened { get; set; }
            public long Salvage_Illegal_POI { get; set; }
            public long Salvage_Illegal_Settlements { get; set; }
            public long Salvage_Legal_POI { get; set; }
            public long Salvage_Legal_Settlements { get; set; }
            public long Settlements_State_FireOut { get; set; }
            public long Settlements_State_Reboot { get; set; }
        }

        public struct ThargoidEncounters
        {
            public long TG_Encounter_Wakes { get; set; }
            public long TG_ENCOUNTER_IMPRINT { get; set; }
            public long TG_ENCOUNTER_KILLED { get; set; }
            public long TG_ENCOUNTER_TOTAL { get; set; }
            public string TG_ENCOUNTER_TOTAL_LAST_SHIP { get; set; }
            public string TG_ENCOUNTER_TOTAL_LAST_SYSTEM { get; set; }
            public string TG_ENCOUNTER_TOTAL_LAST_TIMESTAMP { get; set; }
            public long TG_SCOUT_COUNT { get; set; }
        }

        public struct Crafting
        {
            public long Spent_On_Crafting { get; set; }
            public long Count_Of_Used_Engineers { get; set; }
            public long Recipes_Generated { get; set; }
            public long Recipes_Generated_Rank_1 { get; set; }
            public long Recipes_Generated_Rank_2 { get; set; }
            public long Recipes_Generated_Rank_3 { get; set; }
            public long Recipes_Generated_Rank_4 { get; set; }
            public long Recipes_Generated_Rank_5 { get; set; }
            public long Recipes_Applied { get; set; }
            public long Recipes_Applied_Rank_1 { get; set; }
            public long Recipes_Applied_Rank_2 { get; set; }
            public long Recipes_Applied_Rank_3 { get; set; }
            public long Recipes_Applied_Rank_4 { get; set; }
            public long Recipes_Applied_Rank_5 { get; set; }
            public long Recipes_Applied_On_Previously_Modified_Modules { get; set; }
            public long Suit_Mods_Applied { get; set; }
            public long Suit_Mods_Applied_Full { get; set; }
            public long Suits_Upgraded { get; set; }
            public long Suits_Upgraded_Full { get; set; }
            public long Weapon_Mods_Applied { get; set; }
            public long Weapon_Mods_Applied_Full { get; set; }
            public long Weapons_Upgraded { get; set; }
            public long Weapons_Upgraded_Full { get; set; }
        }

        public struct Crew
        {
            public long NpcCrew_TotalWages { get; set; }
            public long NpcCrew_Hired { get; set; }
            public long NpcCrew_Fired { get; set; }
            public long NpcCrew_Died { get; set; }
        }

        public struct Multicrew
        {
            public long Multicrew_Time_Total { get; set; }
            public long Multicrew_Gunner_Time_Total { get; set; }
            public long Multicrew_Fighter_Time_Total { get; set; }
            public long Multicrew_Credits_Total { get; set; }
            public long Multicrew_Fines_Total { get; set; }
        }

        public struct CQC
        {
            public long CQC_Credits_Earned { get; set; }
            public long CQC_Time_Played { get; set; }
            public double CQC_KD { get; set; }
            public long CQC_Kills { get; set; }
            public double CQC_WL { get; set; }
        }

        public struct MaterialsTrader
        {
            public long Trades_Completed { get; set; }
            public long Materials_Traded { get; set; }
            public long Assets_Traded_In { get; set; }
            public long Assets_Traded_Out { get; set; }
            public long Encoded_Materials_Traded { get; set; }
            public long Grade_1_Materials_Traded { get; set; }
            public long Grade_2_Materials_Traded { get; set; }
            public long Grade_3_Materials_Traded { get; set; }
            public long Grade_4_Materials_Traded { get; set; }
            public long Grade_5_Materials_Traded { get; set; }
            public long Raw_Materials_Traded { get; set; }
        }

        public struct FLEETCARRIER
        {
            public long FLEETCARRIER_EXPORT_TOTAL { get; set; }
            public long FLEETCARRIER_IMPORT_TOTAL { get; set; }
            public long FLEETCARRIER_TRADEPROFIT_TOTAL { get; set; }
            public long FLEETCARRIER_TRADESPEND_TOTAL { get; set; }
            public long FLEETCARRIER_STOLENPROFIT_TOTAL { get; set; }
            public long FLEETCARRIER_STOLENSPEND_TOTAL { get; set; }
            public string FLEETCARRIER_DISTANCE_TRAVELLED { get; set; }
            public long FLEETCARRIER_TOTAL_JUMPS { get; set; }
            public long FLEETCARRIER_SHIPYARD_SOLD { get; set; }
            public long FLEETCARRIER_SHIPYARD_PROFIT { get; set; }
            public long FLEETCARRIER_OUTFITTING_SOLD { get; set; }
            public long FLEETCARRIER_OUTFITTING_PROFIT { get; set; }
            public long FLEETCARRIER_REARM_TOTAL { get; set; }
            public long FLEETCARRIER_REFUEL_TOTAL { get; set; }
            public long FLEETCARRIER_REFUEL_PROFIT { get; set; }
            public long FLEETCARRIER_REPAIRS_TOTAL { get; set; }
            public long FLEETCARRIER_VOUCHERS_REDEEMED { get; set; }
            public long FLEETCARRIER_VOUCHERS_PROFIT { get; set; }
        }

        public struct Exobiology
        {
            public int Organic_Genus_Encountered { get; set; }
            public int Organic_Species_Encountered { get; set; }
            public int Organic_Variant_Encountered { get; set; }
            public ulong Organic_Data_Profits { get; set; }
            public int Organic_Data { get; set; }
            public ulong First_Logged_Profits { get; set; }
            public int First_Logged { get; set; }
            public int Organic_Systems { get; set; }
            public int Organic_Planets { get; set; }
            public int Organic_Genus { get; set; }
            public int Organic_Species { get; set; }
        }
    }
}
