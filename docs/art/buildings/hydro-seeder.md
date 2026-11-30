# Hydrosphere Seeder (`hydro-seeder`)

Clean age terraformer, 3×3, accent #4a90ff. Model: `src/Factory.Game/scripts/Art/Buildings/HydroSeeder.cs`
(`HydroSeederModel`, Height 2.3, 16 frames at 8 fps, glows, Reach 1.3; Vapor + Steam puffs at the cannon
muzzle, Steam where the spillway falls into the basin).

## Concept

Hydro cartridges (frozen, packed water cores) arrive on a pallet and are racked in a turning carousel
magazine in the south-west. A slewing loading derrick on the west swings a cartridge from the carousel over to
the feed hatch on the dome of a squat, banded melt vessel in the middle, where induction heater bands melt it
(a glass sight tube shows the level rise and fall). The melt leaves two ways: as liquid out of a gated spout
down an open spillway chute into a concrete seeding basin in the south-east (the "lake"), and as vapour up a
line to a tilted cloud cannon in the north-east that sprays it into the sky (the "clouds").

Process reads: pallet → carousel → derrick → feed hatch → vessel → spout → chute → basin; vessel → off-take →
valve → cannon → muzzle → sky. Power: transformer cabinet (north-west) → cable loom → vessel.

Silhouette: a fat round vessel offset north-west of centre; the cloud cannon's barrel leaning out east with a
four-vane spray head (protrusion 1); the derrick mast and jib in the west, moving (protrusion 2); the cage
carousel and the low, square pool in the south. Body ~65% of the footprint; legs, trestles and footings leave
ground showing. Unlike the Atmospheric Processor (tall vertical tower on a box housing) it is round, low and
reads as tank + pool + cannon.

## Parts by tier

- **Big forms:** melt vessel (composite lower course, bone upper course, shallow composite dome with bone
  segment plates) on six skirt legs and a bottom cone; the seeding basin.
- **Attachments:** three steel heater bands with copper windings and accent lamps; sight tube in a cage;
  bolted manway with handwheel; west ladder; replaced panel; gauge; feed hatch collar with hinged lid and lamp
  ring; relief valve; vapour off-take pipe with valve to the cannon; dome railing; instrument box with lamp;
  spillway spout with gate valve, U-channel chute on two trestles, running water, the fall sheet and foam;
  basin kerbs with polished cap strips, two underwater lamps, inlet pipe, depth post with level lamps,
  overflow weir and drain; cloud cannon (four splayed legs, turret drum with vent, slewing ring, trunnion
  yoke, tapered barrel with three spray-ring port bands, flared muzzle, atomiser glow, spinning spray head,
  elevation ram); carousel (base drum, turntable with 8 frosted cartridges in shoes, centre column, cage and
  spider); derrick (mast, brace, winch with crank, truss jib with polished top rail, counterweight, stays,
  beacon, hook block and cartridge); transformer cabinet with vent, lamp, insulators, two cables; cartridge
  pallet on timber bearers with strap, label, and a spare lying on the ground; warm wet stains.
- **Fasteners:** anchor bolts on every footing; bolt circles on the dome flange, feed hatch, manway,
  turret and derrick base; rivet rows on seams, the chute, the barrel, the jib and the basin kerb.

## Palette

`Hull` / `HullDark` bodies, `Steel` bands, pipes and rails, polished steel (`HydroSeederPolished`) on spray
vanes, jib rail, kerb caps, ram and handwheel; `Copper` heater windings; `Concrete` footings and kerbs;
`Timber` pallet bearers; `Yellow` only on moving parts (crank, hook block, pallet strap); frosted pale
cartridges (`HydroSeederFrost`) and foam/streaks as the bright accents; glossy mid-blue water; muted blue
valve wheels. Accent #4a90ff only on functional glows: heater lamps, sight-tube melt, feed hatch ring,
cartridge bands, barrel ports, atomiser, underwater lamps, depth lamps, beacons.

## Animation (16 frames, loops closed)

- Derrick jib swings once per loop (cos), from over the carousel (frame 0, idle) to over the feed hatch
  (frame 8), lifting the cartridge highest mid-swing; the hatch ring lights frames 6–10 while it drops in.
- Winch crank: one turn per loop. Carousel: 1/8 turn per loop (8 cartridges).
- Sight-tube level rises and falls once; heater bands alternate twice per loop.
- Barrel port bands: a pulse climbs to the muzzle twice per loop; atomiser throbs 4×; spray head turns 2×.
- Spillway streaks slide down a quarter chute per beat (4 streaks, closes); two ripple rings expand twice.
- Lamps: depth post, instrument box, cabinet and jib beacon on 4/8-frame beats.

## Lights / emitters

`k.Light` at the vessel's heater side, the feed hatch (when lit), the spill point, the basin (underwater
lamps) and the muzzle (throbbing). Puffs: Vapor and Steam at the muzzle, Steam at the fall into the basin.

## Final stats

`medL 0.30  p95L 0.61  >0.7% 2.9  localC 0.055  R-B(dark) +0.024  shadowA 255`
