# Kerogen Generator (`kerogen-generator`)

Combustion age, 2×2, burner generator (900 kW, 80% efficient, no water). File:
`src/Factory.Game/scripts/Art/Buildings/KerogenGenerator.cs`. Height 1.95, 16 frames at 14 fps, not turned.

## Concept

An inline four-cylinder internal-combustion engine burns kerogen fuel and turns an alternator; unlike the
salvage-age steam engine there is no boiler and no water. The process reads west to east: a finned radiator
tower with a horizontal fan, the oxide-painted engine block with exposed valve gear nodding on top, a flywheel
under a hazard-striped guard, then the grey finned alternator with copper end bands and an amber terminal box.
Fuel comes in from a day tank on the south-west through an amber fuel line to the injection pump; exhaust
leaves the head on the north side into a galvanised silencer drum and up a tall guyed stack. Power leaves the
control cabinet (south-east) through a conduit to the ground on the east edge.

**Silhouette.** A long low machine on steel skid rails and concrete footings (ground visible between them),
with the tall stack and its guy wires (north-east), the radiator fan tower (west), the day tank (south-west)
and the control cabinet with its lamp mast (south-east) breaking the rectangle.

## Parts by tier

- **Big forms:** engine block + head; alternator drum; silencer drum.
- **Attachments:** radiator tower (finned cores on south/west, fan in shroud, filler, hazard plate, top and
  bottom hoses), exhaust manifold with four ports, stack with bands/rain cap/guys, flywheel and guard,
  injection pump with copper injector lines, instrument board (two gauges), crankcase doors, day tank on
  legs (fuel band, sight glass, filler, breather, valve, filter bowl), control cabinet (door, meter window,
  gauges, breaker handle, roof vent, gland, lifting eye, lamp mast), step plate with grab rail, conduit,
  jerrycan, oil drum, oil puddles.
- **Fasteners:** rail rivets, anchor bolts, door bolt rings, head bolts, shroud bolt circle, radiator corner
  rivets, silencer and tank straps with rivets, alternator coupling bolts, cabinet hinges and rivets.

## Palette

Oxide (block), DarkIron (rails, head trim, stack), Iron, Steel (rail tops, straps), a galvanised Weathered
grey (silencer, radiator deck, fan shroud, cabinet roof), a bright alloy (radiator fins, fan blades, rockers,
grab rail), machine-grey paint (alternator, cabinet), olive tank paint, Rust (manifold), Copper (injector
lines, alternator bands), Concrete footings, Rubber hoses/cables, Hazard/Yellow on the flywheel guard and
warnings only. Accent `#d09040` (muted) on the fuel line, tank band and terminal box; full accent on the lamp
and meter.

## Animation, lights, emitters

- Fan: 4 blades, 2 turns per loop. Flywheel: 8-segment painted rim, 1 turn per loop.
- Rockers: 8 rockers and pushrods nod in firing order 1-3-4-2, twice per loop.
- Exhaust ports glow dull red and flare as each cylinder fires (same order).
- Rain cap flutters 4× per loop; meter bar swings (sinusoidal, closes); amber lamp blinks on a 5-of-8 beat.
- Lights: amber lamp light on the cabinet, a small warm light at the manifold.
- Emitters: `Smoke` at the stack top (1.5, 1.9, 0.3); `Steam` puff at the radiator fan.

## Final stats

`medL 0.29  p95L 0.58  >0.7% 1.1  localC 0.056  R-B(dark) +0.045` (all within targets).
