# Plasma Drill (`plasma-drill`): Stellar age, 3x3, faces

## Concept
The colony's third drill. The burner drill is a timber tripod and boiler, the electric drill a girder mast over
an auger; the plasma drill doesn't bore, it **cuts**. A wide, low, radial machine: a copper-wound containment ring
held about 0.86 tiles up on three braced legs over a scorched cut. A main torch hangs from a three-spoke spider in
the ring's centre, and three cutter heads orbit on the ring's inner rail, each firing a violet arc into a glowing
kerf in the ground. Cut ore rides up an enclosed inclined trough to a hopper and drops out of the front chute at
column (W-1)/2 = 1 on the north face. Power and cooling stand round it as offset masses: a capacitor column (NW),
a small hyperbolic cooling tower (NE), the power converter cabinet (SE) and a plasma gas tank (SW).

Silhouette: a ring (circle) is unlike any other building outline; protrusions are the cooling tower (1.45 high),
the capacitor stack with corona ring (~1.95), the torch hub spike and the three splayed legs.

## Parts by tier
- **Big forms:** containment ring (dark hull torus, polished races, 9 copper coil packs x 3 windings); the cut
  (slag apron, glowing kerf ring, white-hot pool).
- **Attachments:** 3 lattice legs with footings, saddle clamps and yellow hydraulic dampers; spider and hub with
  copper coil stack and porcelain cap; glass-sleeved torch column with copper focusing coils; 3 orbiting cutter
  heads; ore trough, hopper with grille lid and front chute; cooling tower (3 courses, polished hoops, seam
  straps, fan, ladder, hatch); copper/steel coolant lines with valve; capacitor column (4 cans, porcelain sheds,
  corona ring, arc tip) on a vented plinth; converter cabinet (heat-sink fins, door, lamps, vent, porcelain
  cable entry, conduit); gas tank on saddles with gauge, valve and hose.
- **Fasteners:** anchor bolts, ring bolt row (24), rivet rows on saddles, hopper, plinth, cabinet, tower seams;
  bolt circles on hub and capacitor flanges.

## Palette
`PlasmaDrillHull` (deep warm grey composite, bright worn edges), `PlasmaDrillFrame` (heavy steel grey),
`PlasmaDrillPolished` (pale polished steel for races, hoops, flanges, grille: the bright accents),
`PlasmaDrillPorcelain`, `Copper` coils, `Concrete` footings, `Yellow` only on moving dampers/ladder, `Hazard` plate.
Plasma violet (#c77fff-ish) and violet-white only on the working core; the accent colour on blinking status lamps.

## Animation (16 frames, 12 fps)
- Cutter carousel turns 1/3 turn per loop (3-fold symmetric, closes).
- Cooling-tower fan turns twice per loop (4 blades).
- Ore lumps (4, spaced 1/4) climb the trough once per loop.
- Plasma energy flutters per frame (torch core, kerf, arcs, capacitor tip).
- Accent lamps blink on a 4-frame beat (cabinet offset by 2 frames from the plinth lamp).

## Lights and emitters
Violet light at the bore (range 0.85) and at the capacitor tip; `Vapor` puffs from the cooling tower,
`Sparks` from the cut.

## Final stats
`medL 0.25  p95L 0.70  >0.7% 4.8  localC 0.078  R-B(dark) +0.032`
