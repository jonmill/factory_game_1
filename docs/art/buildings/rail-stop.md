# Rail Stop (`rail-stop`)

Combustion age, 1x1, `Turns: true`. Built facing north: the front (north) tile is the rail where trains halt.
Model: `src/Factory.Game/scripts/Art/Buildings/RailStop.cs` (`RailStopModel`).

## Concept

A small trackside depot where trains load, unload and refuel. A raised timber loading platform runs along the
track (north) edge on concrete footings and girder legs, its edge striped hazard yellow with rubber buffer pads
facing the rail; cargo (crates, a drum) waits on it. A painted-steel tally hut with a lit window and a
corrugated roof sits on the south-east of the deck. Refuelling comes from a low fuel tank on the south, piped to
a standpipe at the west whose crane arm reaches out over the rail with a hanging hose and nozzle. At the
north-east corner a tall signal mast with a semaphore arm and the accent-coloured stop lamp is the landmark
that reads at small size, worked by a relay cabinet at its foot cabled to the hut.

Silhouette: low deck + hut mass offset west/south, with three protrusions: the signal mast (tallest, NE), the
refuel crane arm (over the rail, W) and the hut stovepipe. Ground shows round the mast, cabinet, tank and sign.

## Parts by tier

- **Big forms:** loading platform (deck, stringers, footings); tally hut.
- **Attachments:** signal mast with semaphore and lamp, refuel standpipe + crane arm + hose, fuel tank on
  saddles with gauge and copper feed pipe, relay cabinet with vent, steps, handrail, buffer pads, cargo, name
  board, stovepipe, rotating beacon, cables.
- **Fasteners:** rivet rows on stringers, nosing, cargo, roof eave and cabinet; bolt circles at footings and
  standpipe; bands on drum and tank; mast rungs.

## Palette

Oxide stringers and hut sill, weathered grey painted steel (hut walls), dark painted steel (tank, cabinet,
cargo box), timber deck and crates, concrete footings, iron/dark iron structure, a polished bright steel
(`RailStopBright`) on rails, nosing, steps, rivets and the tank band, hazard stripes only on the platform edge
and mast foot, yellow valve wheel and nozzle. Accent (#ff5aa8) only on the semaphore blade and the lamp.

## Animation (12 frames, 8 fps, Time drive)

- Semaphore arm dips to "proceed" and returns once per loop (cosine, closes without a jump).
- Signal lamp blinks on a 4-frame beat (3 blinks per loop), with a light when lit.
- Amber beacon on the hut roof turns once per loop.
Frame 0: arm level, lamp lit, beacon at rest - reads correctly idle.

## Lights / emitters

Warm window glow + light on the hut's south face; accent lamp + light on the mast; amber beacon glow. No
emitters (no process exhaust).

## Final stats

`medL 0.31  p95L 0.60  >0.7% 1.7  localC 0.068  R-B(dark) +0.045`
