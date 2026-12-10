using RoR2;

namespace SimplifiedBuffIcons
{
    public static class Hooks
    {
        public static void Init()
        {
            On.RoR2.CharacterBody.SetBuffCount += CharacterBodyOnSetBuffCount;
            On.RoR2.UI.BuffIcon.UpdateIcon += (orig, self) =>
            {
                orig(self);

                if (self.buffDef == Content.StackedMarks)
                {
                    self.stackCount.enabled = false;
                }
            };
        }
        
        static void CharacterBodyOnSetBuffCount(On.RoR2.CharacterBody.orig_SetBuffCount orig, CharacterBody self, BuffIndex buffType, int newCount)
        {
            orig(self, buffType, newCount);

            if (!IconConfig.stackedChefMarks.Value || buffType == Content.StackedMarks.buffIndex)
                return;

            var chopped = self.HasBuff(DLC2Content.Buffs.CookingChopped);
            var oiled   = self.HasBuff(DLC2Content.Buffs.CookingOiled);
            var roasted = self.HasBuff(DLC2Content.Buffs.CookingRoasted);
            var rolled  = self.HasBuff(DLC2Content.Buffs.CookingRolled);

            var marks = ChefBuffDef.ChefCookingMarks.None;
            
            if (chopped)
                marks |= ChefBuffDef.ChefCookingMarks.Chopped;
            
            if (oiled)
                marks |= ChefBuffDef.ChefCookingMarks.Oiled;
            
            if (roasted)
                marks |= ChefBuffDef.ChefCookingMarks.Roasted;
            
            if (rolled)
                marks |= ChefBuffDef.ChefCookingMarks.Rolled;
            
            
            self.SetBuffCount(Content.StackedMarks.buffIndex, (int)marks);
        }
    }
}
