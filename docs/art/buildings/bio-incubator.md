# Bio Incubator (`bio-incubator`)

Clean age terraformer, 3×3, accent #60d070. Model: `src/Factory.Game/scripts/Art/Buildings/BioIncubator.cs`
(`BioIncubatorModel`, Height 2.1, 16 frames at 8 fps, glows, Reach 1.2, Overhang 0.3, a Vapor puff at the
mortar muzzle and a Steam puff at the drum's breather stack).

## Concept

The colony's living terraformer. Biosphere seed pods arrive in a hopper, are woken in a culture drum of
glowing microbe broth and a glass growing vault of seedlings, then an electric pod mortar on a slewing turret
lobs them out over the land. Process reads: hopper (south-east, input) → glass feed tube with pods sliding
up → turret pedestal; culture drum (north-west) → nutrient lines → growing vault (south-west) → pod line →
turret; power cabinet (north edge) → cable looms to the drum and turret.

Silhouette: a long, low ribbed glass barrel-vault greenhouse across the south-west (unique on the sheet),
the tall round culture drum with a domed lid and breather stack in the north-west, the slanted copper-coiled
mortar barrel standing up from a round turret in the north-east, and the open octagonal hopper on legs in the
south-east. All four masses stand on legs, kerbs and footings with ground showing between them.

## Parts by tier

- **Big forms:** glass barrel vault (8 tangent courses, the lowest course each side a composite knee wall) on
  a composite kerb with bone cap rails and stepped composite gables; the culture drum (bone lower shell, glass
  sight band, composite upper shell, bone domed lid).
- **Attachments:** inside the vault two seedling trays on dark loam with a faint glowing culture mat and 24
  seedlings, a pulsing grow-lamp bar under the ridge; canvas shade cloth and roller over the north-east slope;
  propped roof vent flap; west door with step and loam heaps; kerb status-lamp strip and louvred vent; drum
  legs, sight-band mullions, stirrer paddles, rising bubbles, drain pipe and valve, gauge, stirrer motor,
  breather stack, lid hatch, ladder; turret pedestal on legs, slewing carriage with trunnion cheeks, vent,
  elevation ram, barrel with four copper launch coils, muzzle collar, muzzle glow, sensor stalk with beacon;
  hopper with frame ring, pod heap, hazard feed gate, glass feed tube with collars and a stay; nutrient lines
  (steel and a green-painted one) and the pod line; power cabinet with doors, lamp and three cables.
- **Fasteners:** anchor bolts on every footing, rivet rows on the kerb, knee walls, ridge, gables, drum shells,
  carriage and hopper; bolt circles on the drum lid and turret ring; rib feet.

## Palette

`Hull` / `HullDark` bodies, `Steel` ribs, purlins, rims and pipes, `Copper` launch coils, `ClearGlass` vault,
sight band and feed tube, `Concrete` footings, `Rubber` cables, `Hazard` only on the hopper's feed gate,
custom weathered loam, seedling green, pale pod husk and canvas. Accent #60d070 only on functional glows:
culture broth, culture mats, status lamps, muzzle, beacon, cabinet lamp.

## Animation (16 frames, loops closed)

- Turret slews ±0.35 rad about a north-east bearing once per loop (sine, closes).
- Mortar fires at mid-loop: muzzle flash 2 frames, barrel recoils and eases back over 4 frames, a pod arcs
  out of the muzzle; frame 0 is at rest.
- Pods slide exactly one spacing up the feed tube per loop.
- Stirrer turns once per loop (3 paddles); five bubbles rise through the broth, each once per loop.
- Grow lamps pulse twice per loop; kerb lamps chase on an 8-frame beat; beacon blinks 2 in 8.

## Lights / emitters

`k.Light` in the vault (two, pulsing, small range), at the drum's sight band, and at the muzzle when it
fires. `Emit.Vapor` at the muzzle, `Emit.Steam` at the breather stack.

## Final stats

`medL 0.27  p95L 0.58  >0.7% 1.2  localC 0.049  R-B(dark) +0.006  shadowA 255`

R-B(dark) sits just under the +0.02 target: the blue-tinted glass over a dark interior cools the darks. The
knee walls, loam, canvas shade and copper coils were added to warm it.

## Tuning pass (2026-11-30)

Removed the wide green-yellow halo. The grow-lamp bar is now 11 short lamp modules, so it no longer spills its own wide
light. The culture-mat glow went from 0.35 to 0.2 and the drum's broth from 0.7 to 0.2. The vault and the drum's
sight band use a yellowed greenhouse glass (ClearGlass with a warm tint) in place of the blue-tinted ClearGlass,
which warmed the darks. Light layer (North, mean of 16 frames): area > 0.08 went from 11.3% to 2.1%, and the summed light from 1708 to 638.
Stats: medL 0.28, p95L 0.58, >0.7% 1.2, localC 0.049, R-B(dark) +0.047 (was +0.006).
