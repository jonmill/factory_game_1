# Settler Uplink (`settler-uplink`), stellar age, 3x3

## Concept

The colony's long-range voice home: a great steerable dish that, once the planets are ready, sends the call to
the settlers. Charge cells are banked in capacitor columns, a transmitter cabinet shapes the signal, a copper
waveguide carries it into the mount, and a plasma emitter at the dish's focus throws it into the sky.

- Big form: a monumental segmented paraboloid dish (about 2 tiles across) tilted up and toward the south on a
  heavy alt-az yoke, standing on a dark octagonal drum with raked legs.
- Protrusions: the dish itself (overhangs the drum), the emitter feed on three struts at its focus, a tall
  aerial mast with a beacon in the north-east corner.
- Attachments: three capacitor columns with copper coil windings and porcelain insulators (west, the input
  side), a transmitter cabinet with lit amber screens (south-west), a radiator fin stack (east), waveguide and
  cables from the cabinet to the drum, a service stair to the drum's platform.
- Materials: stellar dark hull, polished steel, copper coils, containment glass, violet plasma at the working
  core; the building accent (amber #ffd860) only on screens and indicator lamps.
- Motions: the dish slews a little east and west once a loop and nods twice; the plasma core pulses four times;
  capacitor charge lamps climb twice; the beacon blinks on an 8-frame beat.

## Final design

`SettlerUplinkModel`: 3x3, height 3.0, 16 frames at 8 fps, glows, not turning, vapour puff over the radiator.

### Parts by tier
- **Big forms:** the segmented paraboloid dish (radius 0.95, four rings of 8/12/16/20 tilted panels, a few
  paler replaced panels), tilted back to the north-west so it reads as a bowl from the camera; the dark
  octagonal drum on four raked legs carrying the turntable and yoke.
- **Attachments:** yoke arms with bearing housings and an elevation motor; back truss and counterweight;
  three feed struts and the emitter (copper coils round containment glass, violet plasma core, alloy cap);
  three capacitor columns with copper windings, porcelain insulator stacks, charge-lamp ladders and bus bar;
  the transmitter cabinet (three rack doors with amber screens, vents, roof clutter, whip aerial); copper
  waveguide from cabinet to drum; open-topped radiator fin stack with a coolant loop, valve and gauge; the
  lattice aerial mast with cross-arms, porcelain tips, guy wires and beacon; service ring with railings and
  a stair to the ground; spare panel on timber blocks, a charge-cell crate, a cable tray.
- **Fasteners:** rivet rows on drum seams, yoke arms, hatch, doors and radiator; bolt circles on footings,
  turntable and capacitors; rim bolts on the dish; flanges on pipes.

### Palette
Stellar dark hull (0.19 grey, worn bright edges), polished alloy (rims, rails, cap), satin grey reflector
panels, steel, copper coils and waveguide, porcelain insulators, concrete footings. Accent amber only on
screens, charge lamps and status lamps; violet plasma only at the emitter core; red beacon.

### Animation, lights, emitters
- Dish slews +/-0.2 rad about a 0.45 rad heading once a loop and nods +/-0.04 rad twice (sine, closes).
- Plasma core pulses four times a loop (glow energy and its light).
- Capacitor charge lamps climb twice a loop; screens flicker on staggered frames; dish and hatch lamps blink
  on 4- and 8-frame beats; mast beacon flashes 2 of every 8 frames.
- Lights: violet at the emitter (range 1.8), soft amber at the cabinet screens. Vapour puff over the radiator.

### Final stats
`medL 0.28  p95L 0.69  >0.7% 4.7  localC 0.067  R-B(dark) +0.036  shadowA 255`
