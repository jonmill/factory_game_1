# Electric Drill (`electric-drill`) — combustion age, 2×2, turns

## Concept
The colony's first grid-powered drill: a top-drive rig. A four-post girder mast stands over the hole on
the west half; a finned electric motor rides a carriage up and down the mast's guide rails and turns a
kelly bar down into an auger boring the ground. On the east half the power arrives: a finned oil
transformer with porcelain bushings, and a switch cabinet with status lamps and a blinking beacon. A
rubber feed cable sags from the bushings to the motor's terminal box. Ore comes up into a cuttings hood
and slides down a chute out of the front (north face, column 0, x = 0.5). Four yellow outrigger jacks
splay past the corners — a hint that it reaches a tile beyond its edges. More manufactured than the
salvage burner drill (painted girders, concrete footings, rivet rows, hazard markings), still worn in.

Silhouette: tall square lattice tower (west), lower boxy power column (east) with insulators and a
beacon mast; chute (north) and outriggers break the rectangle.

## Parts by tier
- **Big forms:** girder mast with crown; transformer + switch cabinet column.
- **Attachments:** top-drive motor (fins, steel bands, fan), carriage, kelly, auger, casing collar and
  spoil, cuttings hood and chute, crown sheave, work lamp, ladder, radiator fins, 3 bushings, busbars,
  gauge, valve, cabinet door, vent, status lamps, beacon, lead-in insulators, cables, conduits, spare
  auger rack on sleepers, chain coil, outrigger jacks.
- **Fasteners:** rivet rows on sills, posts, crown, carriage, transformer and cabinet; anchor bolts on
  footings; bolt circles on collar and motor; base plates; hinges.

## Palette
Grey painted girder (custom Weathered, bright wear edges), pale galvanised lids (custom), Oxide for the
motor/carriage/door, Yellow + Hazard only on moving or dangerous parts (outriggers, kelly collar,
carriage edge, ladder, labels), Steel rails/rivets, Copper caps and busbars, porcelain bushings,
Concrete footings, Timber sleepers, Rubber cables.

## Animation (16 frames, 14 fps, Time)
- Auger and kelly: 2 turns per loop.
- Motor fan: 3 turns per loop.
- Carriage feed: bobs ±0.05 (sin, one cycle); crown sheave rotates by bob/radius so it closes; the feed
  cable end follows.
- Ore on the chute: 3 lumps advance one spacing per loop.
- Accent indicator lamp + beacon blink on a 4-frame beat (on frames 0–1 of each 4).

## Lights / emitters
Accent (#40e0ff) glows on the indicator, beacon and motor terminal lamp, plus green/amber/accent status
strip; warm work lamp under the crown lights the hole (small k.Light at the bore). Dust puffs at the
bore and at the chute mouth.

## Final stats
medL 0.32 · p95L 0.67 · >0.7% 1.7 · localC 0.067 · R-B(dark) +0.053
