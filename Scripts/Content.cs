using R2API;
using UnityEngine;

namespace SimplifiedBuffIcons
{
    public static class Content
    {
        // ReSharper disable once InconsistentNaming
        public static ChefBuffDef StackedMarks;
        public static AssetBundle mainBundle;
        
        
        public static void Init()
        {
            mainBundle = AssetBundle.LoadFromFile(SimplifiedBuffIconsMain.AssetBundlePath);
            
            StackedMarks = mainBundle.LoadAsset<ChefBuffDef>("bdStackedCookingMarks");

            ContentAddition.AddBuffDef(StackedMarks);
        }
    }
}
