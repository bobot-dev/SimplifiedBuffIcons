using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using RoR2;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPathsBetter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Path = System.IO.Path;

[assembly: HG.Reflection.SearchableAttribute.OptIn]

namespace SimplifiedBuffIcons
{
    #region Dependencies
    [BepInDependency("___riskofthunder.RoR2BepInExPack")]
    #endregion
    [BepInPlugin(GUID, MODNAME, VERSION)]
    public class SimplifiedBuffIconsMain : BaseUnityPlugin
    {
        public const string GUID = "com.bobot.simplifiedbufficons";
        public const string MODNAME = "Simplified Buff Icons";
        public const string VERSION = "1.0.0";

        public static PluginInfo pluginInfo { get; private set; }
        public static SimplifiedBuffIconsMain instance { get; private set; }
        
        
        static AssetBundle mainBundle;
        static string AssetBundlePath => Path.Combine(Path.GetDirectoryName(pluginInfo.Location), "SimplifiedBuffIconsAssets");

        Dictionary<string, Sprite> iconCache = new Dictionary<string, Sprite>();
        static List<BuffDef> buffsToGive = new List<BuffDef>();
        
        internal static DirectoryInfo exportDirectory = new DirectoryInfo(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Icons"));

        void Awake()
        {
            instance = this;
            pluginInfo = Info;
            mainBundle = AssetBundle.LoadFromFile(AssetBundlePath);
            
            
            BuffCatalog.availability.CallWhenAvailable(SetNewIcons);
        }

        [ConCommand(commandName = "buff_icon_test", flags = ConVarFlags.None, helpText = "SimplifiedBuffIcons Test")]
        private static void CCBuffIconTest(ConCommandArgs args)
        {
            var body = PlayerCharacterMasterController.instances[0].body;

            foreach (var buffDef in buffsToGive)
            {
                body.AddUnmanagedBuff(buffDef);
            }
        }
        
        
        void SetNewIcons()
        {
            ColorUtility.TryParseHtmlString("#666666", out var cooldownColour);
            
            ColorUtility.TryParseHtmlString("#394142", out var accelerantColour);
            ColorUtility.TryParseHtmlString("#d0d8dc", out var chefColour);
            
            ColorUtility.TryParseHtmlString("#adc152", out var jumpColour);
            
            ColorUtility.TryParseHtmlString("#81E3A5", out var soulCostColour);
            
            ColorUtility.TryParseHtmlString("#24CFFF", out var spurColour);
            
            
            
            AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_DLC2_Chef.texChefOiledDebuffIcon_png)).Completed += (x) =>
            {
                var oilIcon = x.Result;

                ReplaceIcon(DLC3Content.Buffs.Accelerant, oilIcon, accelerantColour, true);
                ReplaceIcon(DLC3Content.Buffs.AccelerantIgnited, oilIcon, accelerantColour, true);
            };
            
            AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_Base_EclipseRun.texBuffPermanentCurse_tif)).Completed += (x) =>
            {
                var curseIcon = x.Result;
                
                ReplaceIcon(DLC2Content.Buffs.SoulCost, curseIcon, soulCostColour, true);
                ReplaceIcon(DLC4Content.Buffs.SmallSoulCost, curseIcon, soulCostColour, true);
            };
            
            AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_Base_Common.texBuffOnFireIcon_tif)).Completed += (x) =>
            {
                var burnIcon = x.Result;
                
                ReplaceIcon(DLC2Content.Buffs.CookingRoasted, burnIcon, chefColour, true);
            };
            
            AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_Base_Common.texBuffSlow50Icon_tif)).Completed += (x) =>
            {
                var slowIcon = x.Result;
                
                ReplaceIcon(DLC4Content.Buffs.BogSlow, slowIcon);
            };
            
            
            AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_DLC2_Elites_EliteAurelionite.texBuffAffixAureleonite_png)).Completed += (x) =>
            {
                ReplaceIcon(DLC2Content.Buffs.EliteAurelionite, x.Result);
            };
            
            ReplaceIcon(DLC2Content.Buffs.CookingChilled, chefColour);
            ReplaceIcon(DLC2Content.Buffs.CookingChopped, chefColour);
            ReplaceIcon(DLC2Content.Buffs.CookingOiled, chefColour);
            ReplaceIcon(DLC2Content.Buffs.CookingRolled, chefColour);
            
            ReplaceIcon(DLC2Content.Buffs.ExtraStatsOnLevelUpBuff, "f4e86e");
            ReplaceIcon(DLC2Content.Buffs.ElusiveAntlersBuff, "60d7e4");
            ReplaceIcon(DLC2Content.Buffs.AttackSpeedPerNearbyAllyOrEnemyBuff, "5ab999");
            ReplaceIcon(DLC2Content.Buffs.HealAndReviveRegenBuff, "36EB3F");
            ReplaceIcon(DLC2Content.Buffs.FreeUnlocks, "fcff86");
            
            ReplaceIcon(DLC3Content.Buffs.CritChanceAndDamage, "216F87");
            ReplaceIcon(DLC3Content.Buffs.SharedSufferingStockEmpty, cooldownColour, "texSharedSufferingStockIcon");
            
            ReplaceIcon(DLC3Content.Buffs.StimShot, "c8f34d");
            
            ReplaceIcon(DLC3Content.Buffs.SureProc, Color.white);
            ReplaceIcon(DLC3Content.Buffs.Parrying);

            var stupidSpurBuff = DLC3Content.Buffs.JumpDamageStrikeCharge as BuffDefStockThresholdIcon;
            
            
            
            ReplaceIcon(stupidSpurBuff, "9E9E9E", "texJumpDamageStrikeChargedIcon");
            
            

            var overrideIcons = stupidSpurBuff.iconOverrides[0];
            
            ExportTexture(overrideIcons.iconOverride, stupidSpurBuff.buffColor, $"{stupidSpurBuff.name}Override", true);
            
            
            overrideIcons.iconOverride = mainBundle.LoadAsset<Sprite>("texJumpDamageStrikeChargedIcon");
            overrideIcons.colorOverride = spurColour;
            
            ExportTexture(overrideIcons.iconOverride, spurColour, $"{stupidSpurBuff.name}Override", false);
            
            ReplaceIcon(DLC4Content.Buffs.RechargeableExtraJump, jumpColour);
            ReplaceIcon(DLC4Content.Buffs.RechargeableExtraJumpCounter, jumpColour);
            
            ReplaceIcon(DLC4Content.Buffs.SprintDamageSpeed, "8AE386");
            ReplaceIcon(DLC4Content.Buffs.SprintDamageReady, "b0c2ff", "texSprintDamageCooldownBuffIcon");
            ReplaceIcon(DLC4Content.Buffs.SprintDamageCooldown, cooldownColour, "texSprintDamageCooldownBuffIcon");
            
            ReplaceIcon(DLC4Content.Buffs.MidasTouchReady, Color.white);
            ReplaceIcon(DLC4Content.Buffs.MidasTouchCooldown, Color.white);
                
            ReplaceIcon(DLC4Content.Buffs.Clarity, "2ebb9f");
            ReplaceIcon(DLC4Content.Buffs.SacrificeRitualMarked, "08D372");
            
            ReplaceIcon(DLC4Content.Buffs.Haunted, "89e434");
            DLC4Content.Buffs.PheromoneExhaustion.buffColor = cooldownColour;

            ReplaceIcon(DLC4Content.Buffs.VengefulRage, "00FFF5");
            //ReplaceIcon(DLC4Content.Buffs.VengeanceAvatar);
            
            ReplaceIcon(DLC4Content.Buffs.LowHealthOrbSpawnerReady);
            ReplaceIcon(DLC4Content.Buffs.LowHealthOrbSpawnerCooldown);
            
            ReplaceIcon(DLC4Content.Buffs.WeakAssHamstringJumpReduction, "b3df3a");
            
            ReplaceIcon(DLC4Content.Buffs.CrowdControlBuff, "4161DE");
            
            ReplaceIcon(DLC2Content.Buffs.EliteBead);
            
            iconCache = null;
        }
        
        
        void ReplaceIcon(BuffDef buff, string colour, string nameOverride)
        {
            if (!colour.StartsWith("#"))
                colour = $"#{colour}";
            
            ColorUtility.TryParseHtmlString(colour, out var c);
            ReplaceIcon(buff, c, true, nameOverride);
        }
        
        void ReplaceIcon(BuffDef buff, Color colour, string nameOverride)
        {
            ReplaceIcon(buff, colour, true, nameOverride);
        }
        
        void ReplaceIcon(BuffDef buff, string colour)
        {
            if (!colour.StartsWith("#"))
                colour = $"#{colour}";
            
            ColorUtility.TryParseHtmlString(colour, out var c);
            ReplaceIcon(buff, c, true);
        }
        
        void ReplaceIcon(BuffDef buff, Color colour)
        {
            ReplaceIcon(buff, colour, true);
        }
        
        
        void ReplaceIcon(BuffDef buff)
        {
            ReplaceIcon(buff, Color.black, false);
        }

        void ReplaceIcon(BuffDef buff, Color colour, bool changeColour, string nameOverride = null)
        {
            ExportTexture(buff.iconSprite, buff.buffColor, buff.name, true);
            buffsToGive.Add(buff);

            var iconName = nameOverride ?? buff.iconSprite.name;


            if (!iconCache.TryGetValue(iconName, out var newIcon))
            {
                newIcon = mainBundle.LoadAsset<Sprite>(iconName);
                iconCache.Add(iconName, newIcon);
            }

            if (changeColour)
                buff.buffColor = colour;
            

            if (newIcon)
            {
                buff.iconSprite = newIcon;
                ExportTexture(newIcon, buff.buffColor, buff.name, false);
            }
            else
            {
                LogWarning($"Failed to load \"{iconName}\" for buff \"{buff.name}\"");
            }
        }
        
        void ReplaceIcon(BuffDef buff, Sprite newIcon)
        {
            ReplaceIcon(buff, newIcon, Color.black,  false);
        }
        
        
        void ReplaceIcon(BuffDef buff, Sprite newIcon, Color colour, bool changeColour)
        {
            ExportTexture(buff.iconSprite, buff.buffColor, buff.name, true);
            
            buffsToGive.Add(buff);
            
            if (changeColour)
                buff.buffColor = colour;
            
            buff.iconSprite = newIcon;
            ExportTexture(newIcon, buff.buffColor, buff.name, false);
        }


        void ExportTexture(Sprite sprite, Color color, string buffName, bool baseIcon)
        {
            return;
            Texture2D duplicateTexture(Texture2D source)
            {
                var renderTex = RenderTexture.GetTemporary(
                    source.width,
                    source.height,
                    0,
                    RenderTextureFormat.Default,
                    RenderTextureReadWrite.sRGB);

                Graphics.Blit(source, renderTex);
                var previous = RenderTexture.active;
                RenderTexture.active = renderTex;
                var readableText = new Texture2D(source.width, source.height);
                readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
                readableText.Apply();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(renderTex);
                return readableText;
            }
            
            if (!exportDirectory.Exists)
            {
                exportDirectory.Create();
            }
            
            if (baseIcon)
            {
                buffName = $"{buffName}_orig";
            }
            
            var tex = sprite.texture;
            Texture2D decompressedTexture = duplicateTexture(tex);
            
            var pixels = decompressedTexture.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] *= color;
            }
            decompressedTexture.SetPixels(pixels);
            decompressedTexture.Apply();

            byte[] pngBytes = decompressedTexture.EncodeToPNG();
            DestroyImmediate(decompressedTexture);
            File.WriteAllBytes(Path.Combine(exportDirectory.ToString(), $"{buffName}.png"), pngBytes);
        }
        
        
        
        
        internal static void LogFatal(object data)
        {
            instance.Logger.LogFatal(data);
        }
        internal static void LogError(object data)
        {
            instance.Logger.LogError(data);
        }
        internal static void LogWarning(object data)
        {
            instance.Logger.LogWarning(data);
        }
        internal static void LogMessage(object data)
        {
            instance.Logger.LogMessage(data);
        }
        internal static void LogInfo(object data)
        {
            instance.Logger.LogInfo(data);
        }
        internal static void LogDebug(object data)
        {
            instance.Logger.LogDebug(data);
        }
    }
}
