# Orbital Logistics Station (`orbital-station`), Clean age, 4×4

Electric (1000 kW), 10 drones, 5 vessels, accent #60a0ff. Model: `src/Factory.Game/scripts/Art/Buildings/OrbitalStation.cs`
(`OrbitalStationModel`, height 3.4, 16 frames at 8 fps, glows, not turned, Vapor puff at the launch well).

## Concept
A ground-to-orbit freight port. Drones bring goods from the planet's logistics network and set down on a
roost on the cargo hall roof; the goods are packed into canisters on a loading rack; a stubby freighter stands
in a coil launch collar at the middle of the site (where the game draws vessels and drones leaving), charged
from a cell bank, tracked by a dish mast. A spare vessel lies on saddles under a jib crane for servicing.
Clean age: bone ceramic hull panels (`Hull`), warm dark composite (`HullDark`), polished alloy, glass, small
accent-blue indicators only on working parts (collar coils, charge lamps, level bars).

Silhouette: an off-centre round cradle with the upright vessel (tallest body), a tall lattice mast with dish to
the north-west (protrusion), the lying spare vessel and jib on the east (protrusion), the leaning radiator
wing to the south-east; the low hall/roost fills the south-west. Ground shows between modules; every module
stands on concrete footings or skids.

## Parts by tier
- **Big forms:** the cradle (six-legged round deck, coil collar) with the freighter; the cargo hall with its
  drone roost.
- **Attachments:** tracking mast + equipment cabinet + ladder + dish + whip aerial/beacon; spare vessel on
  saddles with open service panel; jib crane and hook; loading rack of canisters with hoist trolley;
  transfer gallery tube hall→deck; charge bank (two cell cabinets with level bars); transformer with
  insulators and cooling ribs; leaning radiator wing with copper headers; cable looms; roller door, vents,
  personnel hatch, stair and railings; canisters by the door.
- **Fasteners:** bolt circles on every leg foot and the deck rim (24), rivet rows on hall posts, skids,
  saddles, radiator struts, cabinets, vessel waist; hinges; seam bands. Roughly 400 parts.

## Palette
`Hull`, `HullDark`, `DarkIron` skids, `Concrete` footings, `Steel`, a polished alloy
(`Weathered(0.8,0.79,0.75)`), `Copper` coils/headers/terminals, `Rubber` cables and clamp pads, `Glass`
sensor band, muted accent paint bands on canisters, `Yellow` only on the moving hoist trolley, `Hazard` hook.

## Animation (16 frames, loops closed)
- Dish turns one full turn per loop.
- Collar lamps chase round the 12 coils twice per loop.
- Clamp arms ease out and back in once per loop.
- A drone settles toward its cradle and climbs again once per loop, rotors spinning 4 turns.
- Hoist trolley runs along the rack beam and back once per loop.
- Charge-bank level bars fill once per loop (cabinets half a loop apart).
- Cradle charge lamps blink on a 5-frame beat, staggered; vessel nose lamp 4×, mast beacon 2× per loop.

## Lights and emitters
`k.Light` above the collar (accent); glowing parts spill their own light (collar lamps, door strip, level bars).
Vapor puff from the launch well. Reach 1.4.

## Final stats
`medL 0.28  p95L 0.63  >0.7% 1.5  localC 0.057  R-B(dark) +0.036`
