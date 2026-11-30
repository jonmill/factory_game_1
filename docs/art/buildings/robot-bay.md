# Robot Assembly Bay (`robot-bay`)

Salvage age, 3×3, electric (200 kW), accent #ff60ff. Model: `src/Factory.Game/scripts/Art/Buildings/RobotBay.cs`.

## Concept
The colonists cut the manipulator arm off the lander and bolted it to a riveted pedestal beside an indexing
turntable. A half-built helper bot (track pods, hull chassis with its top panel off showing logic boards, a
domed sensor head with a lit eye, one arm fitted and an empty socket with a loose cable) is clamped on the
cradle. The table swings the bot back and forth to face the arm, which reaches over and welds. Parts come
from a timber rack on the west (siderite plate, drive cogs, a crate of logic boards, copper wire) and are
lifted in by a hand-cranked jib davit; charge cells wait on a rack on the back bulkhead (a cut section of
lander hull) beside the programming console. Finished bots drive off down the hazard-edged timber ramp on
the south. Power comes in at the north-east junction box.

Silhouette: a round cradle with a hazard rim as the main form, the bulkhead behind it, and three protrusions:
the manipulator arm rising from its pedestal (E) with a high elbow, the tall davit with its rust boom and
hanging panel (SW→N), and the junction box with insulators (NE); the ramp breaks the south edge. Stands on
short timber sleepers, cradle stub legs, skid feet and a concrete davit footing; ground shows all round.

## Parts by tier
- Big forms: turntable cradle with the bot; hull bulkhead.
- Attachments: manipulator arm (turret, shoulder motor, box-beam upper arm, hydraulic ram, elbow, forearm,
  copper torch, cable looms), parts rack and its contents, davit (post, crank winch, boom, brace, hook, sling,
  hull panel), console screen and keypad, charge-cell rack, rotating amber beacon, roof grille and clutter,
  junction box (vent, gauge, insulators, grid cables), roll-out ramp, four table clamps, rusted patch plate.
- Fasteners: bolt circles on cradle ring, table, pedestal and davit; rivet rows on ribs, roof edge, rack
  shelves, ramp rails, arm beams, boom and bot; anchor bolts on sleepers and skids.

## Palette
Iron/DarkIron/Rust/Timber (salvage family), Hull/HullDark for lander panels (bulkhead, bot, arm), Copper on the
torch and wire, Cells on the charge cells, Yellow on moving clamps, turret collar and crank, Hazard on the
table rim and ramp edges, polished steel (`RobotBayPolished`) on the table's inner rim, bot top panel, ram and
ramp threshold. Accent only on the console text, the bot's eye/antenna tip and the weld arc.

## Animation (16 frames, 8 fps, Time)
Turntable (with the bot) swings ±0.45 rad once per loop; arm turret swings ±0.22 rad once, and the arm
dips to weld twice (arc on when down); beacon turns twice; winch crank turns once and the hook bobs once;
console lines scroll on a 5-frame beat; charge-bar lamps step every 2 frames. All sine/whole-turn, so the
loop closes. Frame 0: arm up, no arc.

## Lights / emitters
Weld-arc light at the torch (accent, lightened), dim console light, amber beacon light that sweeps with the
lamp. Sparks puff at the weld point.

## Final stats
`robot-bay  medL 0.25  p95L 0.57  >0.7% 1.0  localC 0.048  R-B(dark) +0.032  shadowA 255`
