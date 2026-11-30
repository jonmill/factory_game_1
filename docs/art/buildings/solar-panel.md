# Solar Panel (`solar-panel`), Clean age, 2x2

## Concept
A fixed-tilt photovoltaic table: eight framed photonic modules (4 x 2) on a rack tilted 0.42 rad toward the
south (toward the camera), spanning nearly the full tile width (x 0.04-1.96) so neighbours east and west join
into one continuous row and a tiled array reads as a field. Two galvanised trestles on concrete piers hold it
up; the south edge sits at y 0.64 so the short south posts, their pier caps and a ground tie show underneath.
Power leaves the south-east rafter through a junction box and a rubber cable loom (with a copper bonding lead)
down into a bone-ceramic inverter that stands proud of the table on the south side, with heat-sink fins, a
display and a status lamp, and a ground conduit leaving west to the grid. A sensor mast at the north-west
corner (data logger, irradiance dome on a boom, cup anemometer) rises above the north edge. A small cleaning
trolley rides the top rail and sweeps its brush across the cells and back while working.

## Silhouette and protrusions
A wide sloping rectangle (deliberately regular, for tiling) offset by the inverter (south-east, below the
edge) and the sensor mast (north-west, above the edge). Unlike every other building it has no housing: it is
one big dark glass plane with a bright frame grid.

## Parts by tier
- **Big form:** the module table (half-extents 0.96 x 0.68 in its own tilted frame, centre (1, 0.92, 0.76)).
- **Attachments:** 2 rafters, 4 purlins, 4 posts with knee and diagonal braces, ground tie, 4 concrete piers;
  8 modules (wafer, 4-bar frame, 3 cross busbars and a centre busbar each; one replaced module has a steel
  frame); top and bottom edge rails; cleaning trolley (head, cap, brush spine and rubber blade, foot carriage,
  lamp); rafter junction box, rubber loom, copper lead; inverter (skids, pad, body, lid, 5 fins, display,
  status lamp, vent, hazard label, conduit, pull box); mast (pier, pole, logger box, boom, dome, anemometer).
- **Fasteners:** anchor bolts on every pier, post cap plates and bolts, 20 module clamps with bolts, inverter
  lid rivets, logger straps and bolts.

## Palette
Custom galvanised steel (`Weathered` 0.60/0.60/0.57) for the rack; warm pale anodised frames (`Weathered`
0.74/0.71/0.64, bright worn edges) give the crisp light grid; wafers are a dark slate-blue (`Weathered`
0.20/0.21/0.26, glossy, little grime) with grey busbars; Concrete piers; `Hull`/`HullDark` inverter, logger and
trolley; Rubber loom and blade; Copper lead; Hazard label. Accent (#3a8ad0) on the inverter display, the logger
lamp and the trolley lamp; the inverter status lamp is green.

## Animation, lights, emitters
16 frames at 8 fps. The trolley sweeps west-to-east and back once per loop on a cosine ease (frame 0 parked on
the west frame, so the idle sprite shows clean cells); its lamp blinks on a 4-frame beat; the anemometer turns
twice per loop (3-fold symmetry); the inverter status lamp is on 5 of every 8 frames. One small accent
`k.Light` in front of the inverter display. No emitters.

## Final stats
`medL 0.23  p95L 0.64  >0.7% 1.7  localC 0.040  R-B(dark) -0.025  shadowA 255`
R-B(dark) is slightly cool because the cells themselves are the dark mass; they were warmed as far as they can
go while still reading as photovoltaic glass.
