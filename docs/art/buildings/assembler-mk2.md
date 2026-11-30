# Precision Fabricator (`assembler-mk2`)

Clean age, 3×3, electric (200 kW), accent #50e0c0. Model: `src/Factory.Game/scripts/Art/Buildings/AssemblerMk2.cs`
(`AssemblerMk2Model`, 16 frames at 10 fps, height 2.3, glows, Sparks puff over the table).

## Concept
The salvage Fabricator was an open gantry dragging one tool over a bench. The grown industry rebuilds the
same job (input, work bed, tool, output) as a sealed work cell: a rotary index table carries four jigs past
an articulated robot arm, so one part is loaded, one worked and one unloaded at once. Blanks come from a
glass feed magazine on the west down a polished tray onto the table; the arm, on a bone pedestal at the
north-east, dips its tool into the jig in front of it each time the table indexes; finished parts slide down
a chute off the south-east rim into a lidded tote with a ready lamp. A composite control cabinet at the
north-west (screen, fan, sensor mast with beacon) runs the cell; radiator fins on the east shed the heat,
light-curtain posts guard the open south side.

Silhouette: a low round table and the tall bent arm (strongest line, casting a long shadow), the cabinet
block and mast at the north-west, the magazine tube at the west, the radiator bank and chute/tote at the
east and south-east. It stands on two steel I-beam skids on concrete footings; the deck stops short at the
east so ground shows between the pedestal and the tote. Nothing like the salvage gantry's rectangle.

## Parts by tier
- Big forms: rotary table (bone drum, polished turntable), arm on its pedestal, control cabinet.
- Attachments: four jigs with clamps holding a cog, a logic board, a copper cell and a blank; feed magazine
  (glass tube with cage straps and stacked blanks) and feed tray; chute and output tote with parts; cabinet
  door, hinges, latch, vent, screen, status lamps, key switch, gauge, roof fan and hatch; sensor mast with
  dish and beacon; cable tray and loom to the pedestal; radiator bank with copper and steel coolant lines
  and a valve; arm turret, shoulder and elbow joints, cable loom along the arm, tool spindle and nozzle;
  two light-curtain posts; spare-blank tote on the ground; power conduit and junction box; hazard edge.
- Fasteners: rivet rows on skids, deck, cabinet, radiator, arm and tote; anchor bolts on footings and
  pedestal; bolt circles on the drum base, turntable, hub, cabinet hatch and turret.

## Palette
Clean-age family: `Hull` bone on the drum, pedestal, arm casings, door, tote and caps; `HullDark` composite
on the cabinet, deck, turret and frames; `DarkIron`/`Steel` skids and fittings; `ClearGlass` magazine;
a polished-steel surface (`AssemblerMk2Polished`) on the turntable rim, tray, chute and mast. Copper on
coolant line, tool and parts. Accent only on the screen bars, status/ready lamps, beacon, elbow lamp,
light-curtain cells and the tool arc. Hazard stripe only on the walk-up south lip.

## Animation (16 frames, 10 fps, Time)
The table indexes a quarter turn four times per loop (eased turn, then dwell; 4 × 90° closes the loop).
The arm lifts while the table turns and dips into the jig during each dwell (four dips), and sweeps its yaw
a little either side once per loop. Tool arc on at the bottom of each dip. Roof fan turns once per loop.
Screen bars on an 8-frame cycle, amber lamp on a 5-frame beat, beacon on an 8-frame beat, ready lamp once
per index, light-curtain cells flicker on a 6-frame beat. Frame 0: table at rest, arm up, no arc.

## Lights / emitters
Tool-arc light (accent, lightened) at the jig, screen light, beacon light. Sparks puff over the table.

## Final stats
`assembler-mk2  medL 0.26  p95L 0.66  >0.7% 2.9  localC 0.048  R-B(dark) +0.026  shadowA 255`
