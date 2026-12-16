# OrbTransmit

A [BepInEx](https://github.com/BepInEx/BepInEx) mod for **R.E.P.O.**: the orb value stored in the MOBILE GRAVE (the orb cart
from BetterCarts) carries over to the next level.

The player-facing description is in [thunderstore/README.md](thunderstore/README.md).

## Building

Requirements: a recent .NET SDK, R.E.P.O. installed, and a Thunderstore Mod Manager profile `OrbTransmit-dev` with
BepInExPack, REPOLib and BetterCarts.

1. Check the paths at the top of `OrbTransmit.csproj`:
   - `GamePath` – the game folder (default Steam locations are tried),
   - `ProfilePath` – the Mod Manager profile that provides BepInEx. The built DLL is also copied there.
2. Build: `dotnet build OrbTransmit.csproj -c Release` (add `-p:NoDeploy=true` to skip the copy into the profile)
3. Thunderstore package: `.\build.ps1` → `dist\OrbTransmit-<version>.zip`

## Project layout

| Path | Contents |
|---|---|
| `src/Plugin.cs` | Plugin entry, config, dependency on BetterCarts |
| `src/OrbStorage.cs` | Saves the box values at the end of a level and restores them in the next one |
| `src/Patches.cs` | `RunManager.ChangeLevel` (save) and `ItemManager.GetPurchasedItems` (starting cart) patches |
| `src/StartingCart.cs` | Optional starting MOBILE GRAVE |
| `thunderstore` | Package manifest, icon, README and changelog |

Everything runs on the host. Values are kept in `StatsManager.runStats` under `orbTransmitCart*` keys, so the game saves them
with the run. The cart is found by the BetterCarts component `BetterCarts.MobileGraveBox`, looked up by name.

## License

[MIT](LICENSE)
