using System.Collections.Generic;
using BepInEx;
using BepInEx.Bootstrap;
using R2API.ContentManagement;
using RoR2;
using Path = System.IO.Path;
// ReSharper disable InconsistentNaming

[assembly: HG.Reflection.SearchableAttribute.OptIn]

namespace SimplifiedBuffIcons
{
    #region Dependencies
    [BepInDependency("___riskofthunder.RoR2BepInExPack")]
    [BepInDependency(R2APIContentManager.PluginGUID)]

    [BepInDependency("com.Gorakh.ItemQualities", BepInDependency.DependencyFlags.SoftDependency)]
    #endregion
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class SimplifiedBuffIconsMain : BaseUnityPlugin
    {
        public const string GUID = "com.bobot.simplifiedbufficons";
        public const string MODNAME = "Simplified Buff Icons";
        public const string VERSION = "1.0.0";

        public static PluginInfo pluginInfo { get; private set; }
        
        
        public static readonly bool QualityInstalled = Chainloader.PluginInfos.ContainsKey("com.Gorakh.ItemQualities");
        public static string AssetBundlePath => Path.Combine(Path.GetDirectoryName(pluginInfo.Location), "SimplifiedBuffIconsAssets");
        public static string ExportDirectory => Path.Combine(Path.GetDirectoryName(pluginInfo.Location), "Icons");

        public static List<BuffDef> buffsToGive = new List<BuffDef>();

        
        void Awake()
        {
            SimplifiedBuffIcons.Logger.Init(Logger);
            
            pluginInfo = Info;

            Content.Init();
            IconConfig.Init(Config);
            Hooks.Init();
            IconStuff.Init();
        }

        [ConCommand(commandName = "buff_icon_test", flags = ConVarFlags.None, helpText = "SimplifiedBuffIcons Test")]
        static void CCBuffIconTest(ConCommandArgs args)
        {
            if (!IconConfig.debugMode.Value)
                return;
            
            var body = PlayerCharacterMasterController.instances[0].body;

            foreach (var buffDef in buffsToGive)
            {
                body.AddUnmanagedBuff(buffDef);
            }
        }
    }
}
