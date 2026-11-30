# Colony Lander (`lander`)

Salvage age · 3×3 · height 2.65 · 16 frames at 8 fps · not turned · model in `src/Factory.Game/scripts/Art/Buildings/Lander.cs`

## Concept

The colonists' descent craft, set down on its own scorched ground and opened up as the first base. It
stores the supplies it brought and slowly fabricates parts in its cargo bay. Its form shows both lives:
a **spacecraft** (splayed shock-strut legs dug into the dirt, engine bell and propellant tanks under a dark
descent deck, a tapered crew capsule with a heat-shield collar, thruster quads and a dish mast) and a
**camp** (the cargo door dropped as a ramp, a lit fabricator inside, a davit crane lowering crates to a
supply pile, cables run out to a junction box, a ladder and hand rail added to the deck, a solar wing
propped open). Its hull is where the `Hull` material comes from: bone ceramic panels, one torn off the
deck (ribs showing), a breach patched with riveted iron, and a newer cleaner panel fitted beside it.

Silhouette: two offset masses (round capsule north-west, rectangular cargo bay east) on an octagon-cut
deck, with protrusions on three sides: mast and dish (north), solar wing (east), crane (south-west), ramp
(south, overhanging 0.1 tile). Distinct from every other building: no other has a tapered capsule beside a
box with a ramp, nor legs at the corners plus a crane.

## Parts by tier

- **Big forms:** descent deck (HullDark, Steel rim); crew capsule (Hull frustum, Steel crown); cargo bay (Hull box).
- **Attachments:** 4 legs (piston, sleeve, rubber boot, brace, pad in dirt), engine bell, 4 propellant tanks,
  ramp with treads and hazard rails, door frame with hazard lintel, fabricator bench and arm, solar wing on a
  prop, round roof hatch, spare canister strapped down, roof clutter and hatch panel, windows, 3 thruster
  quads, vent pipe, mast with turning dish and beacon, whip aerial, davit crane with work lamp and hoist,
  hand rail, ladder, crates, cargo pod, barrels, junction box with cables.
- **Fasteners:** rivet rows on three deck faces and the bay side, bolt circles on pads, capsule collar,
  crown, crane foot and roof hatch, patch rivets, thruster blocks, hinge bar.

## Palette

Hull, HullDark, Steel (rim, crown, treads, rails), DarkIron (frames), Iron patch, Rust ribs, Timber
crates, Oxide barrels, Yellow crane, Hazard rails/lintel, Cells on the wing, scorch and dirt (custom
`Weathered` darks). Accent `#7fd8ff` only on the fabricator bench, a panel lamp in the bay, a mast lamp and a
roof status lamp. Warm window light from the capsule.

## Animation (16 frames, loops cleanly)

- Dish turns one full revolution per loop.
- Crane hoist raises and lowers its crate once per loop (cosine), swaying twice.
- Fabricator arm swings twice per loop; its welding tip flashes on a 4-frame beat.
- Beacon blinks on a 4-frame beat.
- Frame 0 at rest: crate at its lowest, dish facing east, beacon on.

## Lights and emitters

Lights: fabricator (accent) at the open door, work lamp on the crane over the supply yard (warm), capsule
windows (warm, dim), beacon (red, on its blink). Emitters: sparks at the fabricator door, steam from the
capsule vent pipe.

## Final stats

`lander  medL 0.29  p95L 0.58  >0.7% 1.1  localC 0.039  R-B(dark) +0.027  shadowA 255`
