# OrbTransmit

Monster orbs no longer have to be sold in the level where you found them. Orbs stored in the **MOBILE GRAVE**
(the orb cart from [BetterCarts](https://thunderstore.io/c/repo/p/MrBrody/BetterCarts/)) carry over to the next level.

## How it works

1. Buy a MOBILE GRAVE in the shop and collect monster orbs in it.
2. Have the cart in the truck when you leave the level. In your inventory counts too, as long as you are in the truck.
3. The stored value is back in the cart in the next level. Sell it at an extraction point.

- **80 % of the value** carries over by default. Orbs you still don't sell are reduced again on every transfer.
- A MOBILE GRAVE left **outside the truck loses its contents**. You still get the cart back, but empty.
- Between levels the cart in the ship shows the value that is waiting for you.
- The stored value is saved with the run, so you can quit and continue later.
- Carried orbs do not raise the extraction goal.
- Only the orbs in the hatch carry over, not loose loot lying on the cart.

## Config

| Setting | Default | What it does |
|---|---|---|
| `TransferPercent` | 80 | Percentage of the value that carries over (0 = nothing, 100 = everything) |
| `StartWithMobileGrave` | false | The team gets one MOBILE GRAVE at the start of a new run |
| `LogEvents` | true | Writes what was saved and restored to the log |

Only the host's settings count.

## Multiplayer

OrbTransmit does its work on the host. BetterCarts is needed by **every player**.
Tested in singleplayer so far; multiplayer has not been tested yet.

## Good to know

The game puts at most two pocket carts of one kind into the truck. The contents of any further MOBILE GRAVE stay stored
until there is a cart for them.
