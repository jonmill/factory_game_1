# Charge Cell Bank (`cell-bank`)

Salvage age, 2×2, battery. Stores surplus power; small, slow and leaky (75% round trip).

## Concept

The colonists strap five charge cells into a timber cradle on sleepers. The cells are mismatched: lander cells
and scrap-cased ones, one rusted and patched, one taller replacement. Copper bus bars join their terminals and
feed a switch cabinet on the east side. The cabinet is a dark iron frame skinned in lander hull. Power comes in
from a feed mast at the north-west corner. Because the bank leaks a quarter of its charge as heat, it has a
finned heat sink and a cooling fan. The bank shows its charge through a lamp on each cell cap and a needle meter
on the cabinet.

- **Silhouette:** a low, cylinder-studded cradle on the west and a tall narrow cabinet on the east. Three
  protrusions break the rectangle: the feed mast with its insulators and its sagging cable, the finned heat sink
  at the north-east, and the fan cowl on the cabinet. The masses are offset; nothing is centred.
- **Inputs and outputs:** the feed cable comes in from the mast. The bus bars carry power to the cabinet, which
  holds the knife switch and the meter.

## Parts by tier

- **Big forms:** the timber cell cradle (3 sleepers, a 4-plank deck, posts and rails) and the switch cabinet
  (HullDark bevel on 4 iron legs).
- **Attachments:** 5 cells, each with 2 hoops, a cap, terminals and a tag plate. Also 2 bus-bar runs with a
  jumper, 3 cables, the feed mast (crossarm, 2 insulators, brace, stay), the heat sink (6 fins, copper
  manifolds, coolant pipe), the fan cowl, the charge meter, the knife switch, a louvred vent and the ready lamp.
  In the empty bay sit a spare cable coil and a tool crate.
- **Fasteners:** sleeper spikes, post caps, cap bolt circles (30), rail and cabinet rivets, a hull patch on the
  cabinet roof and a riveted dent patch on the rusted cell.

## Palette

Timber, DarkIron, Iron, Rust, Hull (salvaged lander skin) and HullDark make up the body. The cell caps are a worn
bone ceramic (Weathered). The bus bars and knife-switch blades are polished copper. The insulators, tag plates
and meter face are cream. The accent `#b8ff40` appears only in the charge lamps, and the ready lamp is amber.

## Animation and lights

The animation runs 16 frames at 8 fps, driven by Time.

- The charge level is `round(3 + 2·sin)`: it sits at 3 of 5 on frame 0 (the idle frame), rises to 5, falls to
  1 and returns, so the loop closes. The cell lamps and the meter needle both follow it.
- The fan makes 2 turns per loop with 4 blades.
- The ready lamp blinks on a 4-frame beat.
- One soft accent light sits above the cell caps (range 0.7, energy 0.18).
- There are no emitters.

## Final stats

```
model                  medL  p95L  >0.7%  localC  R-B(dark)  shadowA
cell-bank              0.26  0.62    1.9  0.058   +0.058     255
```
