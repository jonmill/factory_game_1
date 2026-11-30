# Wind Turbine (`wind-turbine`), Clean age, 2×2

## Concept
A horizontal-axis turbine built by the colony for a planet whose air is still thin. Thin air carries little
energy, so the rotor is oversized for the footprint and the tower is tall and light, held up by three guy
wires to cast anchor blocks. The rotor faces south toward the camera, so the disc reads face-on (x full width,
y foreshortened to about 0.77) instead of collapsing to a line. Power runs down a cable riser on the tower's
east side, through a conduit to a converter cabinet on a skid, then out by a grid cable to a junction box on
the east edge.

Silhouette: a tall, thin column with a three-bladed cross at the top, wires splaying to three corners, and a
low, blocky cabinet offset to the south-east. Protrusions: the rotor (it overhangs the footprint by 0.3 tiles),
the met mast with its anemometer and vane, the guy wires and anchors, and the cabinet's grid bushings.

## Parts by tier
- **Big forms:** a tapered three-section bone ceramic tower (`Hull`) on a dark composite base can; the
  nacelle (a rounded `Hull` shell over a `HullDark` belly); the rotor of three 1.15-tile blades.
- **Attachments:** an octagonal concrete footing with a bolted base flange and gusset fins; a service hatch
  with a three-tread stair and a yellow handrail; a guy collar with three lugs, three guy wires with
  turnbuckles and cast anchors; a cable riser with clips; a stencilled panel; nacelle cooling fins, a side
  hatch, a louvre, a cup anemometer and wind vane, and an aviation lamp; a spinner, hub and pitch bearings;
  the converter cabinet (one original and one cleaner replacement door, rating plate, indicator lamps, an east
  louvre, roof radiator fins, a cooling fan and three glazed bushings with copper caps); a steel conduit and a
  rubber loom from the tower; a grid cable out to a ground junction box.
- **Fasteners:** flange bolt circles at the footing and yaw bearing, rivet rows at every tower joint and
  nacelle seam, hub bolts, skid rivets, hinge rivets and anchor bolts (about 300 parts in all).

## Palette
`Hull` and a lighter weathered bone blade skin; `HullDark` for the base can, nacelle belly, cabinet and
hub; `Steel` for fasteners, fins and fittings; `DarkIron` flanges; `Concrete` footing and anchors; `Rubber`
cables; small saturated colour only where it's functional: oxide-red warning tips on the blades, the red
aviation lamp, the accent (#d0e8f0) indicator lamps on the cabinet, a yellow handrail.

## Animation (16 frames at 12 fps, `Drive = Time`)
- Rotor: a third of a turn per loop (its three-fold symmetry), about 15 rpm. Frame 0 rests in an inverted Y
  so the two upper blades frame the nacelle. The blades' twist makes them catch the sun as they turn.
- Cup anemometer: three full turns per loop (fast).
- Cabinet cooling fan: two turns per loop.
- Aviation lamp: on for 3 frames out of every 8 (blinks twice per loop).

## Lights and emitters
`Glows: true`. The aviation lamp is a red glow with a very small `k.Light` while it is on; the three accent
indicator balls on the cabinet glow through the light layer. No ground pool and no emitters (wind power gives
nothing off).

## Final stats
`wind-turbine  medL 0.31  p95L 0.59  >0.7% 1.1  localC 0.067  R-B(dark) +0.044  shadowA 255`
