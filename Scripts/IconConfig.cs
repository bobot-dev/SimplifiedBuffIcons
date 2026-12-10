using BepInEx.Configuration;

namespace SimplifiedBuffIcons
{
    public static class IconConfig
    {
        public static ConfigEntry<bool> debugMode;
        public static ConfigEntry<bool> stackedChefMarks;
        
        
        public static ConfigEntry<bool> lantern;
        public static ConfigEntry<bool> clarity;
        public static ConfigEntry<bool> hikersBoots;
        public static ConfigEntry<bool> crowdControl;
        public static ConfigEntry<bool> elusiveAntlers;
        public static ConfigEntry<bool> prayerBeads;
        public static ConfigEntry<bool> freeUnlock;
        public static ConfigEntry<bool> healAndRevive;
        public static ConfigEntry<bool> faradaySpur;
        public static ConfigEntry<bool> totemOfAvarice;
        public static ConfigEntry<bool> parrying;
        public static ConfigEntry<bool> blessing;
        public static ConfigEntry<bool> earthboundVessel;
        public static ConfigEntry<bool> ritualHelmet;
        public static ConfigEntry<bool> stimShot;
        public static ConfigEntry<bool> vengeful;
        
        
        public static ConfigEntry<bool> accelerant;
        public static ConfigEntry<bool> bogSlow;
        public static ConfigEntry<bool> haunted;
        public static ConfigEntry<bool> reincarnation;
        public static ConfigEntry<bool> soulCost;
        public static ConfigEntry<bool> hexOfLeaping;
        public static ConfigEntry<bool> infernalMark;
        
        public static ConfigEntry<bool> gilded;
        public static ConfigEntry<bool> twisted;
        
        
        public static void Init(ConfigFile configFile)
        {
            stackedChefMarks = configFile.Bind("Chef", "Combined Cooking Marks", false, 
                "Stacks all of chefs \"mark\" buffs into one icon that changes based on which ones are applied.");
            
            lantern          = configFile.Bind("Buff Icons", "Bolstering Lantern", true, "");
            clarity          = configFile.Bind("Buff Icons", "Clarity", true, "");
            hikersBoots      = configFile.Bind("Buff Icons", "Hikers Boots", true, "");
            crowdControl     = configFile.Bind("Buff Icons", "Bolstering Lantern", true, "");
            elusiveAntlers   = configFile.Bind("Buff Icons", "Elusive Antlers Speed", true, "");
            prayerBeads      = configFile.Bind("Buff Icons", "Prayer Beads", true, "");
            freeUnlock       = configFile.Bind("Buff Icons", "Free Unlock", true, "");
            healAndRevive    = configFile.Bind("Buff Icons", "Heal And Revive Regen", true, "");
            faradaySpur      = configFile.Bind("Buff Icons", "Faraday Spur", true, "");
            totemOfAvarice   = configFile.Bind("Buff Icons", "Totem Of Avarice", true, "");
            parrying         = configFile.Bind("Buff Icons", "Parry", true, "");
            blessing         = configFile.Bind("Buff Icons", "Blessing", true, "");
            earthboundVessel = configFile.Bind("Buff Icons", "Earthbound Vessel", true, "");
            ritualHelmet     = configFile.Bind("Buff Icons", "Ritual Helmet", true, "");
            stimShot         = configFile.Bind("Buff Icons", "Stim Shot", true, "");
            vengeful         = configFile.Bind("Buff Icons", "Vengeful", true, "");
            
             accelerant    = configFile.Bind("Debuff Icons", "Accelerant", true, "");
             bogSlow       = configFile.Bind("Debuff Icons", "Bog Slow", true, "");
             haunted       = configFile.Bind("Debuff Icons", "Haunted", true, "");
             reincarnation = configFile.Bind("Debuff Icons", "Reincarnation Marked", true, "");
             soulCost      = configFile.Bind("Debuff Icons", "Soul Cost", true, "");
             hexOfLeaping  = configFile.Bind("Debuff Icons", "Hex Of Leaping", true, "");
             infernalMark  = configFile.Bind("Debuff Icons", "Infernal Mark", true, "");
                
             gilded  = configFile.Bind("Elite Icons", "Gilded", true, "");
             twisted = configFile.Bind("Elite Icons", "Twisted", true, "");
            
            debugMode = configFile.Bind("Dev", "Debug Mode", false, 
                "This enables certain tools mainly meant for me such as the buff_icon_test command or modified buff icons being dumped on start up.");
        }
    }
}
