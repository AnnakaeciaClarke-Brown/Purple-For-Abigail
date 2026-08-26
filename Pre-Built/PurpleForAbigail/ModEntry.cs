using StardewModdingAPI;
using StardewValley;
using HarmonyLib;
using System;
using System.Collections.Generic;

namespace PurpleForAbigail
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig modConfig;
        private static int friendshipBonusAmount;

        private static Dictionary<string, string> includedNPCs = new();

        /*********
        ** Public methods
        *********/
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            modConfig = Helper.ReadConfig<ModConfig>();
            friendshipBonusAmount = (modConfig.BonusHeartAmount * 250) - 80;

            // max: 2420 (+ 80) points -> 10 hearts (2500 points total)
            // min: 80 points -> normal loved gift amount
            if (friendshipBonusAmount > 2420)
            {
                friendshipBonusAmount = 2420;
            }
            else if (friendshipBonusAmount < 80)
            {
                friendshipBonusAmount = 80;
            }

            // whether to include certain changed NPCs or not
            // (change this later in the content.json file so players have the choice to completely exclude it 
            // from the mod or not)
            if (modConfig.UseAbigail)
            {
                includedNPCs.Add("Abigail", "color_purple");
            }

            if (modConfig.UseCaroline)
            {
                includedNPCs.Add("Caroline", "color_green");
            }

            if (modConfig.UseEmily)
            {
                includedNPCs.Add("Emily", "color_blue");
            }

            if (modConfig.UseWizard)
            {
                includedNPCs.Add("Wizard", "color_purple");
            }

            // harmony help: https://stardewmodding.wiki.gg/wiki/Tutorial:_Harmony_Patching
            Harmony harmony = new(ModManifest.UniqueID);

            harmony.Patch(
                original: AccessTools.Method(typeof(NPC), nameof(NPC.tryToReceiveActiveObject)),
                    prefix: new HarmonyMethod(typeof(ModEntry), nameof(TryToReceiveActiveObject_Prefix)),
                    postfix: new HarmonyMethod(typeof(ModEntry), nameof(TryToReceiveActiveObject_Postfix))
                );
        }

        private static void TryToReceiveActiveObject_Prefix(Farmer who, bool probe, out Item __state)
        {
            __state = null;

            if (probe)
            {
                return;
            }

            __state = who.ActiveObject;
        }

        private static void TryToReceiveActiveObject_Postfix(NPC __instance, Farmer who, bool __result, Item __state)
        {
            if (includedNPCs.ContainsKey(__instance.Name))
            {
                if (__result && __state != null)
                {
                    if (includedNPCs.TryGetValue(__instance.Name, out string colorTag))
                    {
                        if (__state.GetContextTags().Contains(colorTag))
                        {
                            if (who.friendshipData.TryGetValue(__instance.Name, out Friendship friendship))
                            {
                                // gives player 420 friendship points with Abigail by default (since a loved gift 
                                // already gives 80 points) should amount to 2 hearts total gained. Amount can be
                                // changed by player in config)
                                friendship.Points += friendshipBonusAmount;
                            }
                        }
                    }
                }
            }
        }
    }

    public sealed class ModConfig
    {
        public int BonusHeartAmount { get; set; } = 2;

        public bool UseAbigail { get; set; } = true;

        public bool UseCaroline { get; set; } = true;

        public bool UseEmily { get; set; } = true;

        public bool UseWizard { get; set; } = true;
    }
}