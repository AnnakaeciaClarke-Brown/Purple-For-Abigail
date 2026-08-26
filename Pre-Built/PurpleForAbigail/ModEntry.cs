using StardewModdingAPI;
using StardewValley;
using HarmonyLib;
using System;

namespace PurpleForAbigail
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig modConfig;
        private static int friendshipBonusAmount;

        /*********
        ** Public methods
        *********/
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            modConfig = Helper.ReadConfig<ModConfig>();
            friendshipBonusAmount = modConfig.FriendshipBonusAmount;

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
            if (CheckForAbigail(__instance.Name))
            {
                if (__result && __state != null)
                {
                    if (__state.GetContextTags().Contains("color_purple"))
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

        private static bool CheckForAbigail(string npcName)
        {
            if (string.Equals(npcName, "Abigail", StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }
    }

    public sealed class ModConfig
    {
        public int FriendshipBonusAmount { get; set; } = 420;
    }
}