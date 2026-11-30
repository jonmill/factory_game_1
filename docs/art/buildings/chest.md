# Storage Chest (`chest`)

Salvage age, 1x1, static (1 frame, no turns, no glow). Model: `src/Factory.Game/scripts/Art/Buildings/Chest.cs`.

## Concept

A heavy hand-built strongbox the first colonists nail together from biomass timber, strap with scrap iron
and cap with a planked lid partly re-skinned with a cut-down lander hull panel. Helper bots drop goods in
through the lid, which is hinged at the back (north) with a steel grab lip and a padlocked hasp at the
front. A chalk tally on the lid counts what is inside: the at-a-glance "storage" read. Every copy is
identical, but the details are offset (hasp right of centre, hull panel on the north-west quarter, tally
on the east half, pry bar on the east side) so rows and grids look hand-made rather than mirrored.

## Silhouette

Squat box (body 0.66 x 0.60, top at ~0.58) on two timber drag skids whose angled ends poke out north and
south; rope lift handles out to east and west; a lifting eye on the lid; a pry bar leaning on the east
side. Everything stays inside the tile, so neighbouring chests keep a ground gap.

## Parts by tier

- Big forms: planked timber body; overhanging timber lid in a dark iron rim.
- Attachments: two skids, four iron corner angles, two iron straps, salvaged hull panel on the lid, two
  dark-iron battens, steel grab lip, four steel lid corner caps, hinges, hasp + staple + padlock, accent
  tally tag on a cord, rope handles on iron cleats, lifting eye, repair plank on the west side, pry bar,
  chalk tally (4 strokes + a cross stroke).
- Fasteners: ~45 rivets and bolts (corner angles, straps, battens, hull panel, skids, repair plank).

## Palette

Timber (body, lid, skids), DarkIron (rim, corners, battens, hinges), Iron (straps), Steel (lip, caps,
hasp, eye, rivets), Hull (salvaged panel), Rust (padlock, pry bar), rope (paint 0.45/0.38/0.27), chalk
(paint 0.78/0.75/0.66). The accent (#c09050) is only the small tally tag hanging from the hasp.

## Animation, lights, emitters

None: storage does not work. Frame 0 is the only frame.

## Final stats

`chest  medL 0.35  p95L 0.61  >0.7% 2.3  localC 0.056  R-B(dark) +0.077  shadowA 255`

The south face is ambient-lit (sun from the north-west) and reads as a dark band under the lit lid; the
lid carries the identity.

## Tuning pass (2026-11-30)

The chest is the most numerous building, and its pale lid was the brightest flat area on screen. The lid boards are
now sun-darkened timber with dark grooves between them, and the salvaged hull panel is dulled with grime but keeps
bright worn edges. The lid also gained an iron strap running front to back on the east boards, strap-hinge leaves
from the back hinges, and a steel hasp plate on the front edge. The chalk tally, steel corner caps, grab lip and
lifting eye stay as the bright accents.
Stats: medL 0.30 (was 0.35), p95L 0.56 (was 0.61), >0.7% 2.5, localC 0.060, R-B(dark) +0.080.
