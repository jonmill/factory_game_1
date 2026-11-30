# Fusion Reactor (`fusion-reactor`) — Stellar age, 4×4, burner (Fusion Cells), 12 MW

## Concept

A compact magnetic-confinement reactor built by the colony once it can wind superconducting coils. A squat
sixteen-sided containment vessel stands on eight braced legs; twelve upright copper field coils girdle it like
a cage, between two horizontal ring coils. Its crown is a glass containment dome (under a polished steel rib
cage) where the violet plasma ring circles a copper-wound central solenoid. Fuel comes in from the south-west:
a rotary magazine of Fusion Cells feeds the vessel through a loading tube. A neutral-beam injector barrel,
ringed with copper focusing coils, aims into the vessel from an ion-source cabinet in the south-east. Heat
leaves by coolant lines to a tall finned radiator spire in the north-east (no water needed: it radiates), and
power leaves the generator hall on the east through porcelain bushings. A small control booth sits south.

Silhouette: round coil-caged vessel offset west, tall tapering radiator spire NE, long diagonal injector
barrel SE, bushing stacks and converter drum on the generator hall; ground shows between the parts.

## Parts by tier

- **Big forms:** containment vessel + coil cage; radiator spire.
- **Attachments:** glass crown and rib cage, central solenoid, 8 viewports, south hatch + lamp, ladder;
  generator hall with converter drum, 3 porcelain bushings, bus bar and output cable; beam injector with
  5 focusing coils, ion-source cabinet with 2 bushings, trestle; cell magazine with rotary drum of 6 cells,
  hood and loading tube; control booth with screens, aerial, dish; hot/cold coolant lines, valve, gauges,
  signal and power cables.
- **Fasteners:** bolt rows on seam bands (48), lid bolt circle, coil clamp blocks (48), lid ribs, rivet rows
  on every housing, anchor bolts on 8 footings, spire collar bolt circles.

## Palette

Darker stellar hull (`Weathered` 0.19/0.18/0.17, metallic, bright edge wear), `DarkIron`, polished `Steel`
(rims, ribs, fin edges, cage), `Copper` coils, `ClearGlass` dome, porcelain insulators, `Concrete` footings,
bone `Hull` coil straps, a muted violet hot-coolant line. Plasma violet (0.72, 0.45, 1.0) on the working
core; accent #ff70d0 only on lamps, screens, beam windows and cell cores.

## Animation (16 frames, 10 fps, loops closed)

- Plasma knots (3 trails) circle the ring once per loop.
- Radiator exhaust fan: two turns per loop (4 blades).
- Cell magazine drum: one turn per loop (6 cells).
- Beam windows pulse along the injector toward the vessel twice per loop.
- Lamps/screens on an 8-frame beat (hatch lamp, crown spike, spire beacon, generator chase lights, booth).
- Crown plasma light throbs twice per loop. Frame 0 reads fine at rest (idle glows dim).

## Lights / emitters

`k.Light` at the crown (throbbing violet), at the south viewports, at the magazine and booth screens (small).
Viewport and plasma glows add their own spill. Puffs: `Emit.Vapor` and `Emit.Steam` at the spire exhaust.

## Final stats

`medL 0.24  p95L 0.56  >0.7% 1.7  localC 0.053  R-B(dark) +0.028  shadowA 255`
