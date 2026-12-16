using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace OrbTransmit.src
{
    /// <summary>
    /// Carries the MOBILE GRAVE contents (the value of its <see cref="ItemValuableBox"/>) over to the next level.
    /// Runs on the host only. Values live in <c>StatsManager.runStats</c>, so the game itself saves them,
    /// sends them to clients and clears them on a new run (and on failure).
    /// </summary>
    internal static class OrbStorage
    {
        private const string KeyPrefix = "orbTransmitCart";

        /// <summary>How long to wait after the level starts (Main state) before values are restored into the carts.</summary>
        private const float RestoreDelay = 2f;

        private static Type _orbBoxType;
        private static LevelGenerator _handledLevel;
        private static float _mainSince = -1f;

        internal static bool Init()
        {
            // Marker component BetterCarts puts next to the ItemValuableBox of its MOBILE GRAVE (internal type, hence by name).
            _orbBoxType = AccessTools.TypeByName("BetterCarts.MobileGraveBox");
            return _orbBoxType != null;
        }

        internal static void SkipCurrentLevel() => _handledLevel = LevelGenerator.Instance;

        // ---------- Level end: save ----------

        /// <summary>Called from the <c>RunManager.ChangeLevel</c> prefix while the level objects still exist.</summary>
        internal static void SaveOnLevelEnd()
        {
            var stats = StatsManager.instance?.runStats;
            if (stats == null)
                return;

            // Values not restored in this level (the cart did not spawn) are kept.
            var values = ReadStored(stats);
            int carried = values.Count;
            int percent = Mathf.Clamp(Plugin.TransferPercent.Value, 0, 100);

            foreach (var box in FindOrbBoxes())
            {
                int value = Mathf.RoundToInt(box.CurrentValue);
                if (value <= 0)
                    continue;

                if (IsInTruck(box))
                {
                    // The percentage applies on every transfer: unsold contents are reduced again next level.
                    // Values that were never restored into a cart (carried) are not reduced, they did not travel.
                    int kept = Mathf.RoundToInt(value * percent / 100f);
                    if (kept > 0)
                        values.Add(kept);
                    Plugin.Event(percent == 100
                        ? $"Saved: MOBILE GRAVE with ${value:N0} is in the truck."
                        : $"Saved: MOBILE GRAVE with ${value:N0} is in the truck, carrying over {percent} % = ${kept:N0}.");
                }
                else
                {
                    Plugin.Event($"Lost: MOBILE GRAVE with ${value:N0} was left outside the truck.");
                }
            }

            WriteStored(stats, values);
            if (values.Count > 0)
                Plugin.Log.LogInfo($"Carrying over to the next level: {values.Count} cart(s), ${values.Sum():N0} in total" +
                                   (carried > 0 ? $" ({carried} of them from earlier)." : "."));
        }

        private static bool IsInTruck(ItemValuableBox box)
        {
            // Pocket cart in an inventory: what matters is where its holder stands.
            var equippable = box.GetComponentInParent<ItemEquippable>();
            if (equippable != null && equippable.IsEquipped())
            {
                var owner = equippable.GetOwnerPlayerAvatar();
                return owner != null && CheckTruck(owner.RoomVolumeCheck);
            }

            var physObject = box.GetComponentInParent<PhysGrabObject>();
            return physObject != null && CheckTruck(physObject.roomVolumeCheck);
        }

        private static bool CheckTruck(RoomVolumeCheck check)
        {
            if (check == null)
                return false;
            check.CheckSet();
            return check.inTruck;
        }

        // ---------- Level start: restore ----------

        internal static void Tick()
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer())
                return;

            // The MOBILE GRAVE is a pocket_cart, so the game also spawns it in the ship (lobby) after the shop,
            // where big carts don't spawn. Only show the contents there, they can be sold in the level.
            bool inLevel = SemiFunc.RunIsLevel();
            if (!inLevel && !SemiFunc.RunIsLobby())
                return;

            var level = LevelGenerator.Instance;
            if (level == null || !level.Generated || ReferenceEquals(_handledLevel, level))
                return;

            if (GameDirector.instance == null || GameDirector.instance.currentState != GameDirector.gameState.Main)
            {
                _mainSince = -1f;
                return;
            }

            if (_mainSince < 0f)
                _mainSince = Time.time;
            if (Time.time - _mainSince < RestoreDelay)
                return;

            _handledLevel = level;
            Restore(consume: inLevel);
        }

        /// <param name="consume">
        /// true in a level: contents are restored and removed from storage. false in the ship: only shown, storage is kept
        /// (the cart does not move from the ship into the level, the game spawns it again there).
        /// </param>
        private static void Restore(bool consume)
        {
            var stats = StatsManager.instance?.runStats;
            if (stats == null)
                return;

            var values = ReadStored(stats);
            if (values.Count == 0)
                return;

            var boxes = FindOrbBoxes().Where(b => b.CurrentValue <= 0f).ToList();
            int restored = 0;
            for (; restored < values.Count && restored < boxes.Count; restored++)
            {
                boxes[restored].UpdateValue(values[restored]);
                Plugin.Event(consume
                    ? $"Restored: ${values[restored]:N0} put back into the MOBILE GRAVE."
                    : $"In the ship: MOBILE GRAVE shows the stored ${values[restored]:N0}.");
            }

            if (!consume)
                return;

            var left = values.Skip(restored).ToList();
            WriteStored(stats, left);

            if (left.Count > 0)
                Plugin.Log.LogWarning($"No MOBILE GRAVE in this level for {left.Count} stored content(s) (${left.Sum():N0}). " +
                                      "Kept for the next level.");
        }

        // ---------- Helpers ----------

        private static List<ItemValuableBox> FindOrbBoxes()
        {
            var result = new List<ItemValuableBox>();
            foreach (var obj in Object.FindObjectsByType(_orbBoxType, FindObjectsSortMode.InstanceID))
            {
                var box = ((Component)obj).GetComponent<ItemValuableBox>();
                if (box != null)
                    result.Add(box);
            }
            return result;
        }

        private static List<int> ReadStored(Dictionary<string, int> stats)
        {
            var values = new List<int>();
            for (int i = 0; stats.TryGetValue(KeyPrefix + i, out int value); i++)
            {
                if (value > 0)
                    values.Add(value);
            }
            return values;
        }

        private static void WriteStored(Dictionary<string, int> stats, List<int> values)
        {
            foreach (var key in stats.Keys.Where(k => k.StartsWith(KeyPrefix, StringComparison.Ordinal)).ToList())
                stats.Remove(key);

            for (int i = 0; i < values.Count; i++)
                stats[KeyPrefix + i] = values[i];
        }
    }
}
