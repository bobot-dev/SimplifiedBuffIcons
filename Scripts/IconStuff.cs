using System;
using System.Collections.Generic;
using System.IO;
using HG;
using JetBrains.Annotations;
using RoR2;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPathsBetter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Console = System.Console;
using Object = UnityEngine.Object;
using Path = System.IO.Path;

namespace SimplifiedBuffIcons
{
    public static class IconStuff
    {
        static Dictionary<string, Sprite> _iconCache = new Dictionary<string, Sprite>();
        
        public static void Init()
        {
            ContentManager.onContentPacksAssigned += SetNewIcons;
            
            if (SimplifiedBuffIconsMain.QualityInstalled)
                BuffCatalog.availability.CallWhenAvailable(SetNewQualityIcons);
        }

        static void SetNewIcons(ReadOnlyArray<ReadOnlyContentPack> obj)
        {
            try
            {
                ColorUtility.TryParseHtmlString("#666666", out var cooldownColour);
                ColorUtility.TryParseHtmlString("#81E3A5", out var soulCostColour);
                ColorUtility.TryParseHtmlString("#394142", out var accelerantColour);

                if (IconConfig.accelerant.Value)
                {
                    AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_DLC2_Chef.texChefOiledDebuffIcon_png)).Completed += x =>
                    {
                        var oilIcon = x.Result;
                        DLC3Content.Buffs.Accelerant.ReplaceIcon(oilIcon, accelerantColour, true);
                        DLC3Content.Buffs.AccelerantIgnited.ReplaceIcon(oilIcon, accelerantColour, true);
                    };
                }

                if (IconConfig.soulCost.Value)
                {
                    AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_Base_EclipseRun.texBuffPermanentCurse_tif)).Completed += x =>
                    {
                        var curseIcon = x.Result;

                        DLC2Content.Buffs.SoulCost.ReplaceIcon(curseIcon, soulCostColour, true);
                        DLC4Content.Buffs.SmallSoulCost.ReplaceIcon(curseIcon, soulCostColour, true);
                    };
                }

                if (IconConfig.bogSlow.Value)
                {
                    AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_Base_Common.texBuffSlow50Icon_tif)).Completed += x =>
                    {
                        var slowIcon = x.Result;

                        DLC4Content.Buffs.BogSlow.ReplaceIcon(slowIcon);
                    };
                }

                if (IconConfig.gilded.Value)
                {
                    AssetAsyncReferenceManager<Sprite>.LoadAsset(new AssetReferenceT<Sprite>(RoR2_DLC2_Elites_EliteAurelionite.texBuffAffixAureleonite_png)).Completed += x =>
                    {
                        DLC2Content.Buffs.EliteAurelionite.ReplaceIcon(x.Result);
                    };
                }


                if (IconConfig.stackedChefMarks.Value)
                {
                    DLC2Content.Buffs.CookingChilled.isHidden = true;
                    DLC2Content.Buffs.CookingChopped.isHidden = true;
                    DLC2Content.Buffs.CookingOiled.isHidden = true;
                    DLC2Content.Buffs.CookingRoasted.isHidden = true;
                    DLC2Content.Buffs.CookingRolled.isHidden = true;
                }

                if (IconConfig.prayerBeads.Value) DLC2Content.Buffs.ExtraStatsOnLevelUpBuff.ReplaceIcon("f4e86e");
                if (IconConfig.elusiveAntlers.Value) DLC2Content.Buffs.ElusiveAntlersBuff.ReplaceIcon("60d7e4");

                if (IconConfig.lantern.Value) DLC2Content.Buffs.AttackSpeedPerNearbyAllyOrEnemyBuff.ReplaceIcon("5ab999");
                

                if (IconConfig.healAndRevive.Value) DLC2Content.Buffs.HealAndReviveRegenBuff.ReplaceIcon("36EB3F");
                if (IconConfig.freeUnlock.Value) DLC2Content.Buffs.FreeUnlocks.ReplaceIcon("fcff86");

                if (IconConfig.hikersBoots.Value) DLC3Content.Buffs.CritChanceAndDamage.ReplaceIcon("216F87");
                
                
                DLC3Content.Buffs.SharedSufferingStockEmpty.ReplaceIcon(cooldownColour, "texSharedSufferingStockIcon");

                if (IconConfig.stimShot.Value) DLC3Content.Buffs.StimShot.ReplaceIcon("c8f34d");

                if (IconConfig.blessing.Value) DLC3Content.Buffs.SureProc.ReplaceIcon(Color.white);
                if (IconConfig.parrying.Value) DLC3Content.Buffs.Parrying.ReplaceIcon();

                if (IconConfig.faradaySpur.Value)
                {
                    var stupidSpurBuff = DLC3Content.Buffs.JumpDamageStrikeCharge as BuffDefStockThresholdIcon;

                    stupidSpurBuff.ReplaceIcon("9E9E9E", "texJumpDamageStrikeChargedIcon");
                    stupidSpurBuff.ReplaceIcon(0, "24CFFF", true, "texJumpDamageStrikeChargedIcon");
                }

                if (IconConfig.earthboundVessel.Value) DLC4Content.Buffs.RechargeableExtraJumpCounter.ReplaceIcon("adc152");

                if (IconConfig.ritualHelmet.Value)
                {
                    DLC4Content.Buffs.SprintDamageSpeed.ReplaceIcon("60D7E5");
                    DLC4Content.Buffs.SprintDamageReady.ReplaceIcon("b0c2ff", "texSprintDamageCooldownBuffIcon");
                    DLC4Content.Buffs.SprintDamageCooldown.ReplaceIcon(cooldownColour, "texSprintDamageCooldownBuffIcon");
                }

                if (IconConfig.totemOfAvarice.Value)
                {
                    DLC4Content.Buffs.MidasTouchReady.ReplaceIcon(Color.white);
                    DLC4Content.Buffs.MidasTouchCooldown.ReplaceIcon(Color.white);
                    DLC4Content.Buffs.MidasTouchFrozen.ReplaceIcon(Color.white, "texMidasTouchDebuffIcon");
                }

                if (IconConfig.clarity.Value) DLC4Content.Buffs.Clarity.ReplaceIcon("2ebb9f");
                if (IconConfig.reincarnation.Value) DLC4Content.Buffs.SacrificeRitualMarked.ReplaceIcon("08D372");

                if (IconConfig.haunted.Value) DLC4Content.Buffs.Haunted.ReplaceIcon("89e434");


                if (IconConfig.infernalMark.Value)
                {
                    DLC4Content.Buffs.MalignantAttractionActive.ReplaceIcon("910E0E", "texInfernalMarkBuff");
                    DLC4Content.Buffs.MalignantAttraction.ReplaceIcon();
                    DLC4Content.Buffs.PheromoneExhaustion.ReplaceIcon(cooldownColour);
                }

                if (IconConfig.vengeful.Value) DLC4Content.Buffs.VengefulRage.ReplaceIcon("D33219");
                //DLC4Content.Buffs.VengeanceAvatar.ReplaceIcon();


                //this fixes the icon being stretched
                DLC4Content.Buffs.LowHealthOrbSpawnerReady.ReplaceIcon();
                DLC4Content.Buffs.LowHealthOrbSpawnerCooldown.ReplaceIcon();

                if (IconConfig.hexOfLeaping.Value) DLC4Content.Buffs.WeakAssHamstringJumpReduction.ReplaceIcon("b3df3a");

                if (IconConfig.crowdControl.Value) DLC4Content.Buffs.CrowdControlBuff.ReplaceIcon();

                if (IconConfig.twisted.Value) DLC2Content.Buffs.EliteBead.ReplaceIcon();
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
            
            _iconCache = null;
        }

        static void SetNewQualityIcons()
        {
            if (IconConfig.lantern.Value)
            {
                DLC2Content.Buffs.AttackSpeedPerNearbyAllyOrEnemyBuff.ReplaceQualityIcons();
            }
        }
        
        
        static void ReplaceQualityIcons(this BuffDef buff)
        {
            for (QualityTier qualityTier = 0; qualityTier < QualityTier.Count; qualityTier++)
            {
                var index = BuffCatalog.FindBuffIndex($"{buff.name}{qualityTier}");
                var buffDef = BuffCatalog.GetBuffDef(index);

                if (buffDef)
                {
                    ReplaceIcon(buffDef, Color.white, false, $"{buff.iconSprite.name}{qualityTier}");
                }
                else
                {
                    Logger.Error($"{buff.name}{qualityTier}: BuffDef is null!");
                }
                
            }
        }
        
        public static void ReplaceIcon(this BuffDef buff, string colour, [CanBeNull] string nameOverride = null)
        {
            if (!colour.StartsWith("#"))
                colour = $"#{colour}";
            
            ColorUtility.TryParseHtmlString(colour, out var c);
            ReplaceIcon(buff, c, true, nameOverride);
        }
        
        public static void ReplaceIcon(this BuffDef buff, Color colour, [CanBeNull] string nameOverride = null)
        {
            ReplaceIcon(buff, colour, true, nameOverride);
        }
        
        public static void ReplaceIcon(this BuffDef buff)
        {
            ReplaceIcon(buff, Color.black, false);
        }

        public static void ReplaceIcon(this BuffDef buff, Color colour, bool changeColour, [CanBeNull] string nameOverride = null)
        {
            var iconName = nameOverride ?? buff.iconSprite.name;


            if (!_iconCache.TryGetValue(iconName, out var newIcon))
            {
                newIcon = Content.mainBundle.LoadAsset<Sprite>(iconName);
                _iconCache.Add(iconName, newIcon);
            }

            if (newIcon)
            {
                ReplaceIcon(buff, newIcon, colour, changeColour);
            }
            else
            {
                Logger.Warning($"Failed to load \"{iconName}\" for buff \"{buff.name}\"");
            }
        }
        
        public static void ReplaceIcon(this BuffDef buff, Sprite newIcon)
        {
            ReplaceIcon(buff, newIcon, Color.black,  false);
        }
        
        
        public static void ReplaceIcon(this BuffDef buff, Sprite newIcon, Color colour, bool changeColour)
        {
            ExportTexture(buff.iconSprite, buff.buffColor, buff.name, true);
            
            SimplifiedBuffIconsMain.buffsToGive.Add(buff);
            
            if (changeColour)
                buff.buffColor = colour;
            
            buff.iconSprite = newIcon;
            ExportTexture(newIcon, buff.buffColor, buff.name, false);
        }
        
        public static void ReplaceIcon(this BuffDefStockThresholdIcon buff, int index, string colour, bool changeColour, [CanBeNull] string nameOverride = null)
        {
            if (buff.iconOverrides.Length >= index)
            {
                var overrideIcon = buff.iconOverrides[index];
                ExportTexture(overrideIcon.iconOverride, overrideIcon.colorOverride, $"{buff.name}-Override{index}", true);

                if (changeColour)
                {
                    if (!colour.StartsWith("#"))
                        colour = $"#{colour}";
            
                    ColorUtility.TryParseHtmlString(colour, out var c);
                    overrideIcon.colorOverride = c;
                }
                    
                
                var iconName = nameOverride ?? buff.iconSprite.name;
                
                if (!_iconCache.TryGetValue(iconName, out var newIcon))
                {
                    newIcon = Content.mainBundle.LoadAsset<Sprite>(iconName);
                    _iconCache.Add(iconName, newIcon);
                }

                if (newIcon)
                {
                    overrideIcon.iconOverride = newIcon;
                    buff.iconOverrides[index] = overrideIcon;
                    ExportTexture(overrideIcon.iconOverride, overrideIcon.colorOverride, $"{buff.name}-Override{index}", false);
                }
                else
                {
                    Logger.Warning($"Failed to load \"{iconName}\" for buff \"{buff.name}\"");
                }
            }
            else
            {
                Logger.Error($"\"{buff.name}\" only has {buff.iconOverrides.Length} overrides and {index} isn't a valid index for that...");
            }
            
        }


        static void ExportTexture(this Sprite sprite, Color color, string buffName, bool baseIcon)
        {
            if (!IconConfig.debugMode.Value)
                return;
            
            if (!Directory.Exists(SimplifiedBuffIconsMain.ExportDirectory))
            {
                Directory.CreateDirectory(SimplifiedBuffIconsMain.ExportDirectory);
            }
            
            if (baseIcon)
            {
                buffName = $"{buffName}_orig";
            }
            
            var tex = sprite.texture;
            Texture2D decompressedTexture = DuplicateTexture(tex);
            
            var pixels = decompressedTexture.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] *= color;
            }
            decompressedTexture.SetPixels(pixels);

            byte[] pngBytes = decompressedTexture.EncodeToPNG();
            Object.DestroyImmediate(decompressedTexture);
            File.WriteAllBytes(Path.Combine(SimplifiedBuffIconsMain.ExportDirectory, $"{buffName}.png"), pngBytes);

            //return;
            Texture2D DuplicateTexture(Texture2D source)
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
        }
        
        public enum QualityTier
        {
            None = -1,
            Uncommon = 0,
            Rare = 1,
            Epic = 2,
            Legendary = 3,
            Count = 4,
        }
    }
}
