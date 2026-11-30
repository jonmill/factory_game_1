# Fabricator (`assembler`)

Salvage age, 3×3, electric (75 kW), accent #5ac8ff. Model: `src/Factory.Game/scripts/Art/Buildings/Assembler.cs`.

## Concept
The colonists pulled the ship's fabricator core out of the lander and built a workshop round it: a
hand-built gantry over a riveted work bed. The core (a cabinet of re-used hull panels with a lit screen in
the accent colour) sits at the back and drives a travelling tool head. Parts drop in from a rusted hopper on
the west, the gantry bridge travels east-west, the carriage runs north-south and the tool head plunges and
welds; finished parts slide down a chute on the south-east into a timber catch crate.

Silhouette: an open gantry frame (mismatched timber posts at the west, riveted iron at the east) with the
rust-red bridge as its strongest line; protrusions are the power mast with insulators (NE), the cooling fan
on its duct rising above the north rail, the hopper funnel (W), the chute and crate (SE) and a scrap hull
panel leaning on the west posts. It stands on two timber sleepers with anchor bolts; ground shows under the bed.

## Parts by tier
- Big forms: the work bed on legs (dark iron, a hull-panel patch, timber deck boards at the west end); the gantry frame and bridge.
- Attachments: fabricator core cabinet (screen, vent, status lamps, gauge, copper pipe), cooling fan and duct,
  carriage with vent and spindle, feed reel, hopper, chute, catch crate, drive motor with copper windings,
  pulley and hull belt guard, belt, polished lead screw, power mast with fuse box and cables, caged work lamp,
  vice, jig plate with clamps, plates and cogs waiting, scrap offcuts, oil stain.
- Fasteners: rivet rows on rails, posts, bridge, bed faces, hull patches and duct; anchor bolts; post straps; bolt circle on the carriage.

## Palette
DarkIron/Iron/Rust/Timber body (salvage family), Hull for scavenged lander panels, Copper on the motor,
reel and tool, a polished-steel custom surface (`AssemblerPolished`, low metallic so it catches the sun) on
rail flanges, bed rim, bridge cap, lead screw and ram. Accent only on the screen, status lamp and weld arc.

## Animation (16 frames, 10 fps, Time)
Bridge travels east-west once per loop (sine), carriage north-south twice, tool ram plunges four times
(weld arc on when down), fan turns once, motor pulley twice, screen scan line on a 4-frame beat, work lamp
blinks on an 8-frame beat, amber status lamp on a 5-frame beat. Frame 0 is at rest (tool up, no arc).

## Lights / emitters
Weld arc light at the tool tip (accent, lightened), screen light, warm work-lamp light; Sparks puff over the bed centre.

## Final stats
`assembler  medL 0.28  p95L 0.67  >0.7% 4.5  localC 0.048  R-B(dark) +0.048  shadowA 255`
