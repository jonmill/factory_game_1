# Research Station (`lab`)

Salvage age, 2×2, electric (60 kW), consumes research cores. Model: `src/Factory.Game/scripts/Art/Buildings/Lab.cs`
(`LabModel`, 16 frames at 10 fps, height 1.75, glows).

## Concept

The colonists' first lab is the lander's own instrument pod, cut out of the hull and set on timber
sleepers. Research cores are dropped into a riveted hopper, slide down a rusted chute into the pod, and a
sample carousel under a scavenged glass viewport turns them past a violet analyser lamp. A crooked lattice
mast carries a small salvaged dish that sweeps to relay results; a hand-built timber bench with a console
sits beside the pod, wired into it, with a crate of spent cores. Power comes in on a timber post with an
insulator.

**Silhouette.** One big form: an octagonal hull drum offset to the north-west, with a bolted glass dome
on its bone roof. Protrusions: the lattice mast and dish (north-east, tallest, long thin shadow), the
square feed hopper on timber legs (south-east), the bench and console (south-west), the power post and
cable (north-west). Nothing is centred; ground shows between all of them.

## Parts by tier

- **Big forms:** octagonal `Hull` drum (R 0.6) on a `DarkIron` skirt; bone `Hull` roof.
- **Attachments:** glass viewport dome with steel cage straps and a bolted collar; turning sample
  carousel (6 vials, alternating violet glow and copper); analyser lamp on a post; roof cooling fan in a
  steel-rimmed housing; polished steel coolant line; roof junction box and hatch; rusted roof patch;
  rusted wall patch and a cleaner replacement panel; two portholes; west ladder with a grab rail;
  hopper (four leaning iron plates, one rusted, steel lip) with two cores in its mouth; rusted chute
  with a violet feed indicator; three-legged lattice mast with braces, copper coil and dish; beacon on a
  stalk; bench with console (tilted violet screen), gauge, rust box, green status lamp; spent-core crate;
  power post, insulator, two rubber cables.
- **Fasteners:** riveted vertical seams on all eight drum corners, porthole bolt rings, patch bolts,
  roof rim bolt circle (20), roof seam rivets, collar bolt circle (12), hopper rivets, sleeper anchor
  bolts, console rivets.
- **Ground:** two `Timber` sleepers with iron feet and struts under the drum; concrete pads under the
  mast legs and power post; timber legs for the hopper and bench.

## Palette

`Hull`, `DarkIron`, `Iron`, `Rust`, `Timber`, `Steel`, `Copper`, `Concrete`, `Rubber`, `ClearGlass`,
`Glass`. Accent (#b080ff) only on the analyser lamp, carousel vials, portholes, feed indicator, console
screen and mast beacon.

## Animation (16 frames, all loops close)

- Carousel turns once per loop (6-fold symmetric).
- Roof fan turns 3 times per loop.
- Dish sweeps back and forth once per loop (sine).
- Portholes and analyser lamp pulse twice per loop; feed indicator and screen flicker 4 times.
- Mast beacon on for one frame in four; bench status lamp on a 5-frame beat.
- Frame 0 (idle) shows everything at rest with dim glows.

## Lights

Small violet lights at the analyser lamp (range 0.6) and in front of the portholes (range 0.7), and at the
beacon when it flashes; kept low so the bone roof does not wash pink.

## Final stats

`medL 0.32  p95L 0.59  >0.7% 1.0  localC 0.062  R-B(dark) +0.052  shadowA 255`
