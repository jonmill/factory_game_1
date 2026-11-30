# Conveyor Belt (`conveyor-belt`): concept

**What it does.** Carries items north, four to a tile, from one machine's sorter to the next. Combustion
age: a manufactured, repeatable module of the colony's first real industry, laid end to end in long lines.

**How the form shows it.** A low troughed belt: a dark rubber carrying belt with steel cleats across it at a
quarter-tile pitch, running between two riveted steel side channels. The channels' top flanges carry a bright
worn steel rub strip (where items scrape), and the roller axle nuts show through the channel webs. Nothing
crosses the ends: the channels, belt and strip run z 0 → 1 so neighbours join into one continuous line.

**Silhouette / protrusions.** Deliberately simple (it is shown in huge numbers): a dark band with bright
edges. Protrusions that break the rectangle sideways: a concrete footing with a bolted foot plate under each
channel at mid-tile, and the axle bosses on the outer webs.

**Stands on.** Two small concrete footings (one each side) with anchor bolts; the frame sits on stub legs,
ground shows down both sides and under the frame between footings.

**Tiers.** Big form: belt + channels. Attachments: footings, foot plates, roller axles/nuts, splice plates
at tile ends, tier mark. Fasteners: flange rivets, anchor bolts, axle nuts, splice bolts.

**Palette.** Warm dark rubber belt, DarkIron channels, Steel rub strips and cleat caps, Concrete footings,
accent (#e0c040) as one short painted tier mark on each channel flange.

**Motion.** Travel drive, 16 frames: cleats move 1/16 tile north per frame (pitch 1/4, so they repeat
exactly over one tile). The axle nuts turn twice per loop (hex, closes cleanly). No lights or emitters.

## Final design

**Parts by tier.**
- *Big forms:* the carrying belt (warm near-black rubber, 0.6 tiles wide, top at y 0.09) and two riveted
  DarkIron side channels (outer web plus top flange, flange top y 0.13). Belt, webs, flanges, rub strips and
  skirts run 1.016 tiles long so their chamfers tuck under the neighbour and a run reads as one unbroken line.
- *Attachments:* four cleat ribs per tile (DarkIron, 0.05 deep) each carrying a row of five bright steel
  lacing clips; rubber skirt boards sloping from the flanges onto the belt edges; a worn bright steel rub
  strip on each flange; roller axle bosses with hex nuts on the outer webs at z 0.25 and 0.75; splice plates
  with bolts at both tile ends; a concrete footing with an anchor-bolted foot plate and stub leg under each
  channel at mid-tile (the only parts breaking the outline, east and west).
- *Fasteners:* 8 flange rivets, 4 axle nuts, 4 splice plates and bolts, 4 anchor bolts, 20 lacing clips.

**Palette.** Custom belt rubber (0.10, 0.09, 0.08), DarkIron, Iron, Steel, Concrete, Rubber skirts, a bright
custom steel for rub strips and clips, and the accent (#e0c040) as one 0.14-tile painted tier dash per flange.

**Animation.** Travel drive, 16 frames: the ribs and clips move 1/16 tile north (toward z = 0) per frame;
at a 1/4 pitch they repeat exactly over the tile, and parts crossing a tile end are clipped and wrapped so a
line of belts shows continuous motion. Hex axle nuts turn two full turns per loop (closes cleanly). No lights,
glows or emitters. Frame 0 at rest is the same clean belt.

**Final stats.** medL 0.26, p95L 0.67, >0.7% 1.0, localC 0.042, R-B(dark) +0.076. A three-tile composite
(`out/conveyor-belt/tiled.png`) shows the joints seamless across all frames.
