# Power Pole (`power-pole`), Salvage age, 1x1

## Concept
The first thing colonists string power with: a hand-cut timber pole sunk in a cairn of rubble and
wedged straight, carrying a crossarm of ceramic insulators. The wire run arrives at the insulator on
the pole top (the `Anchor`); a rubber drop cable runs from it down to a scavenged lander-hull junction
box, then down the pole into the ground: this is the "powers machines within 2 tiles" part.
A guy wire to a ground stake keeps it standing. Built from biomass (timber, lashings) and cupral
filament (copper jumpers, binding wire).

## Silhouette and protrusions
A tall thin mast, slightly offset west of centre, with an asymmetric crossarm (longer to the east,
braced only on that side), a guy wire slanting to a stake in the south-east corner, and a hooded lamp
on a bracket toward the camera. Distinct from the lattice pylon (a tower) and every boxy machine.

## Parts by tier
- **Big form:** tapered 9-sided timber mast (r 0.076 to 0.052, 1.86 tall) at (0.42, 0.44), set in a cairn of
  nine flat, tilted stones (concrete and brick rubble) with three driven timber wedges.
- **Attachments:** asymmetric timber crossarm (long to the east) on a dark-iron saddle, an iron brace on the
  long side and a lashing brace on the short side; three 2-disc ceramic insulators on the arm and a 3-disc one
  on the rust-plate pole cap (the wire `Anchor`, y 1.98); copper jumpers from arm to cap; a rubber drop cable to
  a lander-hull junction box (rust rain lid, dark door, fuse lever with a muted-accent knob), then down a conduit
  into the ground; a hooded lamp on a bracket toward the camera; four climbing pegs; a guy wire with a
  turnbuckle to a timber stake and stone in the south-east corner; a coil of spare cable and a scrap hull plate
  on the ground.
- **Fasteners:** split-repair iron bands with rivets, saddle rivets, copper binding wraps, cable clamps,
  junction-box bolts, plate rivets.

## Palette
Timber, DarkIron, Iron, Rust, Rubber, Copper (jumpers only), Hull/HullDark (scavenged box and plate),
Concrete/Brick rubble, a custom glazed ceramic (`Weathered`, bone 0.84/0.80/0.70) for the insulators, which give
the bright accents. The accent colour is the lamp bulb (Glow) and the fuse knob (Muted).

## Animation, lights, emitters
Static (1 frame): a pole has no working cycle. `Glows: true`: the lamp bulb glows in the accent colour with a
small `k.Light` (range 1.0, energy 0.7) that warms the mast and the ground below it. No emitters.

## Final stats
`medL 0.25  p95L 0.61  >0.7% 1.6  localC 0.067  R-B(dark) +0.054  shadowA 255`
