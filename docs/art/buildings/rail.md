# Rail track (`rail.0` … `rail.15`)

Combustion age. Track tiles, not a building: 16 one-tile models, one per neighbour mask (N 1, E 2, S 4, W 8),
1 frame, not turning. Built in `src/Factory.Game/scripts/Art/Buildings/Rail.cs` (`RailModels`).

## Concept

The colony's first manufactured infrastructure: rolled steel rails spiked through iron tie plates to
creosoted timber sleepers, laid on a dressed gravel bed. It is regular and machine-made (the step up from
salvage), but worked-in: oiled sleepers, the odd replacement concrete sleeper, an oil drip where engines stand,
loose stones kicked onto the shoulders. Low (rail heads at 0.138 tiles) so trains read over it.

## Pieces

- Every joined side's track runs to the middle of that tile edge, centre line at x or z = 0.5, gauge 0.36, so
  pieces join seamlessly; sleepers are spaced 0.125 so straights repeat exactly across tiles.
- Straights (5, 10): one through line. Curves (3, 6, 12, 9): quarter circle of radius 0.5 about the shared
  tile corner, radial sleepers. Crossing (15): a diamond, the east-west sleepers stopping short of the
  north-south bed. Three-way (7, 11, 13, 14): a wye, the through line plus a turnout curving from the odd
  side onto each end of it. Dead ends (1, 2, 4, 8): half track ending at a buffer stop. Lone (0): a short
  north-south piece with a buffer stop at each end.

## Parts by tier

- Big forms: two-layer gravel bed (0.70 lower, 0.58 upper, 0.05 tall); curves are laid in radial bands
  whose pieces close up on their outer edge (no wedge gaps).
- Attachments: sleepers (0.5 × 0.065, slight random skew, ~7% cast concrete replacements); flat-bottom
  rails (dark-iron foot, iron web, polished head); half fishplates with bolts at every tile edge (the
  neighbour supplies the other half); end caps on free rail ends; buffer stops (raked dark-iron struts,
  oxide beam with hazard face, steel plungers with rubber pads, red stop lamp).
- Fasteners: two spike heads per tie plate per rail, fishplate bolts, beam rivets; loose dark and light
  stones on shoulders and in the cribs (all ≥ 0.022 tiles).

## Palette

Gravel `Weathered(0.26 grey)`, creosoted sleepers `Weathered(0.13, 0.095, 0.07)`, rail head polished
`Weathered(0.78 grey, metallic 0.6)`, `DarkIron`/`Iron` rail foot and web and plates, `Oxide` + `Hazard` only on
the buffer stop, `Rubber` oil drip.

## Lights / animation

No animation (track is static). Dead-end and lone pieces glow: a small red stop lamp on the buffer beam with
a short, weak `k.Light` (range 0.3, energy 0.25).

## Final stats

MEAN medL 0.33, p95L 0.66, >0.7% 0.1, localC 0.054, R-B(dark) +0.048. The bright share is below the
1–8% building target on purpose: the only highlights are thin rail heads (at ~0.65 luminance), and making them
brighter than 0.7 turned every rail into a 10% white stripe across the map.
