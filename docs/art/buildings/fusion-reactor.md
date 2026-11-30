# Fusion Reactor (`fusion-reactor`) — Stellar age, 4×4, burner (Fusion Cells), 12 MW

## Concept

A sealed magnetic-confinement tokamak, built once the colony can wind superconducting coils and pour shield
concrete. The fat, dark torus lies flat and half-sunk in a twelve-sided concrete shield pit (sloped berm,
buttresses, polished steel lip, dark well). It is clamped by sixteen segment flanges; the plasma is never seen
in the open, only through sixteen lit slots along the crown of the tube (a bright chase runs round twice a
loop), a thick inspection window on the south side and the faint glow of the well. A copper-wound central
solenoid rises through the hole, capped by porcelain terminal stacks. Four ports pierce the berm: north
(hot coolant out), east (heat to the generator), south-east (neutral beam in), south-west (fuel in). Porcelain
current leads stand on the berm at NW and NE with copper bus bars into the coils. A remote-handling gantry
spans the pit west to east; its trolley and hoist cross once a loop.

Cooling (unique to this building): no water and no stack. Heat is rejected by a **bank of five tall radiator
panels leaning back on A-frames along the north edge**, each a dense stack of horizontal fins with copper heat
pipes up both edges, fed by a violet hot header at the foot and a polished return along the top. Coolant
pumps in the NE: two upright exchanger vessels with polished domes and a circulator with a guarded fan.

Silhouette: low round pit with a dark donut, a tall finned wall across the north, a gantry bar across the
middle, domed vessels NE, generator hall E, injector SE, fuel magazine SW; ground shows between them.
Nothing like the climate engine's open gyroscope rings or the black cross-capped stacks.

## Parts by tier

- **Big forms:** shield pit + torus; radiator bank.
- **Attachments:** central solenoid with porcelain terminals; 4 port stubs with polished flange plates; 2
  porcelain current leads + bus bars; south inspection window + lamp; gantry (2 portal legs, girder, rail,
  trolley, hoist, handling head, cable); radiator headers, valve, gauge, beacon; 2 exchanger vessels,
  circulator with fan, pump piping; generator hall (vent, lamps, 3 porcelain bushings, bus bar, output cable,
  ribbed turbo-generator drum, heat feed); beam injector (source cabinet with 2 bushings, barrel, 3 focusing
  coils, beam windows, power cable); cell magazine (rotary drum of 6 cells, hood, loading tube, gauge);
  control desk with screen and porcelain keys.
- **Fasteners:** pit lip bolt circle (28), flange bolt heads (16), port bolts (16), buttress bolts, solenoid
  cap bolt circle, vessel bolt circles, gantry rivet row (14) and anchor bolts, rivet rows on every housing.

## Palette

Warm dark stellar hull (`Weathered` 0.22/0.19/0.16, metallic, bright edge wear), `DarkIron`, polished steel
(`Weathered` 0.86 grey, low roughness: flanges, lips, fin edges, domes, caps), `Copper` (solenoid windings,
heat pipes, coils, bus bars), porcelain insulators, `Concrete` pit and footings, a muted violet hot-coolant
loop, `Hazard` on the berm and gantry, one `HullDark` replaced radiator panel. Plasma violet (0.72, 0.45, 1.0)
only in the slots, window and well; accent #ff70d0 on lamps, screen, beam windows and cell cores.

## Animation (16 frames, 10 fps, loops closed)

- Plasma slots: a white-hot chase round the torus twice per loop.
- Gantry trolley: west to east and back once per loop (cosine, closes).
- Circulator fan: two turns per loop (4 blades).
- Cell magazine drum: one turn per loop (6 cells).
- Beam windows pulse toward the torus twice per loop.
- Lamps on an 8-frame beat (window lamp, trolley, beacon, generator chase, circulator, desk screen).
- Pit light throbs twice per loop. Frame 0 reads fine at rest (idle glows dim).

## Lights / emitters

`k.Light` over the torus (throbbing violet), at the south inspection window, and small accent lights at the
magazine. `Emit.Vapor` heat shimmer over the radiator bank.

## Final stats

`medL 0.25  p95L 0.62  >0.7% 1.4  localC 0.060  R-B(dark) +0.028  shadowA 255`
