using System.Collections.Generic;

namespace OrbTransmit.src
{
    /// <summary>
    /// Optionally ([General] StartWithMobileGrave, off by default) gives the team one MOBILE GRAVE at the start of the run's
    /// first level, the same way the game gives the big C.A.R.T.
    /// (<c>StatsManager.RunStartStats</c> sets <c>itemsPurchased["Item Cart Medium"] = 1</c>).
    /// </summary>
    internal static class StartingCart
    {
        /// <summary>Item name from BetterCarts (<c>CartNames.MobileGrave</c>), also used in saves.</summary>
        private const string MobileGraveItemName = "Item Cart Mobile Grave";

        internal static void GiveIfFirstLevel()
        {
            if (!Plugin.StartWithMobileGrave.Value)
                return;
            if (!SemiFunc.IsMasterClientOrSingleplayer() || !SemiFunc.RunIsLevel())
                return;
            if (RunManager.instance.levelsCompleted != 0)
                return;

            var stats = StatsManager.instance;
            if (stats == null)
                return;

            // Total purchased > 0: the team already has the cart (bought or given). Don't give it again, not even after loading a save.
            if (stats.itemsPurchasedTotal.GetValueOrDefault(MobileGraveItemName, 0) > 0)
                return;

            if (!stats.itemDictionary.ContainsKey(MobileGraveItemName))
            {
                Plugin.Log.LogWarning($"Item '{MobileGraveItemName}' is not in itemDictionary (disabled in BetterCarts.cfg?). No starting cart added.");
                return;
            }

            stats.itemsPurchased[MobileGraveItemName] = stats.itemsPurchased.GetValueOrDefault(MobileGraveItemName, 0) + 1;
            stats.itemsPurchasedTotal[MobileGraveItemName] = 1;
            Plugin.Event("Starting MOBILE GRAVE added to the truck.");
        }
    }
}
