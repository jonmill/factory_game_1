# Lattice Pylon (`lattice-pylon`), Combustion age, 1x1

## Concept
The colony's first long-distance line: a tall bolted tower of galvanised steel angle, bought with Tempered
Girders and strung with Cupral Filament. It stands on four separate concrete footings (ground shows between
them), flares wide at the base and narrows to a slim head. An asymmetric crossarm (long to the east, a short
upper arm to the west) carries three glass suspension strings; copper jumpers from their clamps meet at a bus
clamp on the south face and one copper riser climbs to the glazed peak insulator, which is the wire `Anchor`
(0.5, 2.98, 0.5). The local supply (powers machines within 1 tile) is a rubber conduit down the south-west leg
into an oxide-painted breaker cabinet standing just south of the tower, with a lamp in the pylon's colour.
A landmark across the map: a red aviation lamp blinks at the top and a cup anemometer turns beside it.

## Silhouette and protrusions
Flared four-leg lattice (concave taper, unlike the old straight tower) with a wide off-centre crossarm
(overhangs east, 0.2 tile), a lamp mast and anemometer arm at the peak, a cantilevered linesman's platform
with a yellow railing on the south-east, the cabinet in front, a spool and spare angles on the ground.

## Parts by tier
- **Big form:** four legs (r 0.024) on a curved taper from half-width 0.35 to 0.085 at the waist (y 2.3), head to 2.8.
- **Attachments:** truss crossarm (two bottom chords, raked top chords, diagonal web), short upper arm,
  three 5-disc glass suspension strings with steel clamps, copper jumpers, bus clamp and riser, 3-shed peak
  insulator, aviation lamp on a mast, 3-cup anemometer, barbed anti-climb band at y 0.7, danger plate,
  step bolts up the SE leg, rest platform with grating and railing, breaker cabinet (door, hinge bar, handle,
  hazard label, indicator lamp, rain lid), conduits, spool of conductor, spare angles.
- **Fasteners:** footing base plates and anchor bolts, gusset plates and bolts at every south-face joint,
  cabinet and plate rivets, platform rivets.

## Palette
Custom galvanised steel (`Weathered` 0.64/0.64/0.60, bright worn edges) for the lattice; pale green glass
(`Weathered` 0.58/0.72/0.66) for insulators; Concrete footings; DarkIron plates and brackets; Copper jumpers;
Oxide cabinet; Yellow only on the railing and one anemometer cup; Hazard on labels; Rubber conduit.
Accent (#c0c8d0) is the cabinet indicator glow and its small light.

## Animation, lights, emitters
16 frames at 8 fps. Aviation lamp blinks on frames 0-2 and 8-10 (two blinks per loop) with a small red
`k.Light`; the anemometer turns exactly once per loop (3-fold symmetry, closes cleanly). Cabinet indicator
steady with a `k.Light` (0.5, 0.35). No emitters.

## Final stats
`medL 0.30  p95L 0.59  >0.7% 1.4  localC 0.074  R-B(dark) +0.060  shadowA 255`
