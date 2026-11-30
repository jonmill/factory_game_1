# Launch Pad (`launch-pad`) and Rocket on Pad (`rocket-on-pad`)

Combustion age, 3×3, accent #b0b4bc. Model: `src/Factory.Game/scripts/Art/Buildings/LaunchPad.cs`
(`LaunchPadModels`: `launch-pad` Height 3.3, 16 frames at 8 fps, glows, Vapor puff at the tank relief stack,
Steam puff at the trench mouth; `rocket-on-pad` Height 3.85, 1 frame, drawn by the game over the pad when a
Ferry Rocket is loaded).

## Concept

The colony's first spaceport, built by the same people who now run railways and refineries: a cast concrete
deck (the one allowed full-footprint slab) with a heavy riveted steel launch ring standing on four concrete
pedestals over a flame trench that runs south to a drain grating. A girder service gantry in the north-west
corner carries platforms, a ladder, a swing arm to the rocket's crew hatch and a small slewing crane on its
crown. Kerogen fuel sits in two painted horizontal tanks on concrete saddles in the east; a motor-pump skid
pushes it along an iron line to the tail-service mast at the ring, where a rubber umbilical waits. A low
sloped concrete control hut with a lit slit window, periscope and sandbags hunkers in the south-west.

The process reads: tanks (east) → pump → fuel line → tail mast/umbilical → ring and rocket; crew via the
gantry (north-west) → swing arm → hatch; exhaust → trench → south.

Silhouette: the tall red-oxide girder tower and its yellow jib breaking the rectangle at the north-west; the
twin tanks and relief stack on the east; the ring as a dark round eye in the middle; the trench's dark slot to
the south. With the rocket loaded, the rocket is the landmark spike.

The rocket: a reusable ferry, painted steel (pale, weathered, streaked) with riveted dark bands, a hazard band
at the interstage, four oxide fins with folded landing legs whose feet rest on the launch ring, a darker
replaced panel, a crew capsule frustum with two portholes, a hatch facing the gantry's swing arm and an accent
status strip, an RCS collar, a nose cone with an oxide band and steel tip with pitot spike. Its skirt base sits
exactly on the ring top (y = 0.42) at the ring's axis (1.5, 1.45), so the game's overlay lines up.

## Parts by tier

- **Big forms:** chamfered concrete deck; launch ring on pedestals; girder gantry; twin kerogen tanks.
  Rocket: tank section and capsule/nose stack.
- **Attachments:** flame trench with curbs, steel-capped lips, tie-beams, drain grating, hazard guard posts and
  chain; deluge pipe with copper nozzles and valve; four yellow hold-down clamps with hydraulic rams; tail-service
  mast with umbilical and lamp; gantry platforms with grating and yellow railings, ladder, swing arm with
  hose, slewing crane jib with counterweight and hook, aviation beacon, floodlight, cable tray and accent junction
  box; tank saddles, manholes, relief stack, level gauges, accent fuel-line bands; pump skid with motor, vent,
  pump casing and flywheel; control hut with window, door, periscope, antenna, roof hatch, vent and sandbags;
  kerogen drums; hose reel; tool tray; deck lamps. Rocket: engine bell, skirt, fins, legs and feet, bands,
  stringer, fill port, portholes, hatch, RCS blocks, nose band, tip.
- **Fasteners:** rivets on the kerb, ring, gantry gussets, tanks, pump skid, hut, tie-beams, mast, rocket
  bands and fins; bolt circles on the pedestals, manholes and pump; anchor bolts on the gantry footings.
  Roughly 450 primitives across both models.

## Palette

Concrete deck, curbs, pedestals and hut; DarkIron/Iron ring and fittings, Steel ring top, curb caps, tie-beams
and rods; Oxide gantry, fins and doors; Yellow only on moving or hazardous parts (clamps, jib, swing arm,
railings, flywheel mark); Hazard on the trench guard posts and the rocket interstage; pale weathered painted
steel tanks, drums and rocket body; worn bone paint for deck alignment ticks and walkway lines; Rubber
umbilical, hose and cables; scorch around the ring and an oil stain by the pump. Accent (#b0b4bc) muted on
fuel-line bands, the junction box and fill port; glowing on the mast, pump and antenna lamps and the
rocket's status strip.

## Animation (16 frames at 8 fps, loops exactly)

- Hold-down clamps tip out and back once per loop (1 − cos).
- Crane jib slews ±0.5 rad once per loop (sine).
- Pump flywheel turns twice per loop (4-fold spokes).
- Aviation beacon, mast, pump and antenna lamps blink on an 8-frame beat at different offsets; deck lamps
  chase round the four corners, 4 frames each.
- Frame 0 is the rest pose (clamps closed, jib at its centre).

## Lights and emitters

Beacon light (red, on its lit frames), floodlight on the ring from the gantry, glow spill from lamps and the
hut window. Vapor from the tank relief stack, Steam from the trench mouth.

## Final stats

```
launch-pad             0.28  0.55    1.3  0.044   +0.033
rocket-on-pad          0.35  0.63    0.6  0.045   +0.061
```
The pad's p95 sits just under 0.56 (the deck is mid-value concrete by design); the rocket's bright share is
under 1% (its pale body sits mid-value, bright only on worn edges).
