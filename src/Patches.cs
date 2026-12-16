using HarmonyLib;

namespace OrbTransmit.src
{
    [HarmonyPatch(typeof(ItemManager), nameof(ItemManager.GetPurchasedItems))]
    internal static class GetPurchasedItemsPatch
    {
        /// <summary>
        /// Right before the game spawns purchased items into the truck. By now REPOLib has registered
        /// the MOBILE GRAVE in <c>itemDictionary</c> (it registers in a <c>RunStartStats</c> postfix).
        /// </summary>
        private static void Prefix()
        {
            try
            {
                StartingCart.GiveIfFirstLevel();
            }
            catch (System.Exception e)
            {
                Plugin.Log.LogError($"Adding the starting MOBILE GRAVE failed: {e}");
            }
        }
    }

    [HarmonyPatch(typeof(RunManager), nameof(RunManager.ChangeLevel))]
    internal static class ChangeLevelPatch
    {
        /// <summary>
        /// The truck is leaving (level completed). Runs as a prefix while the level objects still exist.
        /// Nothing is saved on failure (<c>_levelFailed</c>): the game goes to the arena and the run resets anyway.
        /// Priority First: other mods (e.g. LateJoinNow) destroy all scene items in their own ChangeLevel prefix.
        /// <c>PhotonNetwork.Destroy</c> deactivates the object at once, so <c>FindObjectsByType</c> would no longer find the cart.
        /// </summary>
        [HarmonyPriority(Priority.First)]
        private static void Prefix(RunManager __instance, bool _completedLevel, bool _levelFailed)
        {
            try
            {
                if (!_completedLevel || _levelFailed || __instance.restarting)
                    return;
                if (!SemiFunc.IsMasterClientOrSingleplayer() || !SemiFunc.RunIsLevel())
                    return;

                OrbStorage.SaveOnLevelEnd();
            }
            catch (System.Exception e)
            {
                Plugin.Log.LogError($"Saving the MOBILE GRAVE contents failed: {e}");
            }
        }
    }
}
