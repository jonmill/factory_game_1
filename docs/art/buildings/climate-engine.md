# Climate Engine (`climate-engine`)

Stellar age terraformer, 4×4, accent #a0ffd0. Model: `src/Factory.Game/scripts/Art/Buildings/ClimateEngine.cs`
(`ClimateEngineModel`, Height 2.75, 16 frames at 10 fps, glows, Reach 1.4, Vapor and Steam puffs over the cooling tower).

## Concept

The Atmospheric Processor (its Clean-age relative) pushes vapour up a tower. The Climate Engine works one level
up: it holds a violet plasma core in a glass containment sphere and winds a planet-scale field around it with
a turning gimbal ring and a precessing field ring, like an armillary gyroscope built in steel and copper. A
fixed containment hoop on four raked legs carries the field coils. Consumables for the chosen surge are loaded
from three sealed hoppers in the south and chuted into the pedestal; the two Climate Amplifiers stand as
glowing capsules in cradles on the east; the core's heat leaves through a waisted draught tower in the
north-east, which vents vapour and steam.

Process reads: hoppers (south) → chutes → pedestal → copper-wound column → core; amplifier bays (east) and
transformer (south-east) → cables → pedestal; pedestal → coolant lines → cooling tower (north-east) → sky.

Silhouette: a big open hoop with a vertical ring standing up through it (the gimbal top is the highest point,
2.65) around a glowing sphere, an open-throated cooling tower as the second protrusion, the ladder platform on
the west, low hoppers and bays round the south and east. Nothing on the contact sheet is open and ringed
like it; it has no tower over a housing like the Atmospheric Processor and no solid body at all.

## Parts by tier

- **Big forms:** the containment hoop (R 1.24) on four raked legs with steel stays; the gimbal ring (R 1.0,
  polished steel, open at the bottom where two arms meet a bearing collar round the column); the
  glass core sphere on a chamfered pedestal drum.
- **Attachments:** precessing copper field ring with two spokes and three mint field beads; copper-wound
  column; core bands, top cap and emitter spike with a mint ring; 12 copper coil packs and 4 clamp blocks with
  porcelain insulator stacks on the hoop; gimbal coil packs (copper at ±45°/±135°, hull clamps at the sides),
  top hub with insulator and copper ball; cooling tower (five waisted bands, steel rings, ten meridian ribs,
  eight stilts, open throat with tangent panels, bone lip, spider and draught fan, ladder, beacon); coolant
  lines and valve; three sealed hoppers on legs (porcelain hatches, level windows, lamps, chutes); two
  amplifier capsules in cradles with cables; transformer with fins, three porcelain bushings, gauge, cables;
  NW fin radiator with headers; west ladder and railed clamp platform.
- **Fasteners:** bolt circles on footings, drum, collar, core cap, tower lip and hoppers; rivet rows on the
  drum hatch, gimbal hub, tower seams, hoppers, amplifier plinths, transformer, radiator and platform.

## Palette

Stellar hull (custom `Weathered` dark grey-brown, metallic, high edge wear), `HullDark`, polished `Steel`,
`Copper` coils, `ClearGlass` containment, porcelain insulators and hatches (the bright accents), a little bone
`Hull` on the tower lip, `Concrete` footings, `Rubber` cables. Violet/white plasma glow on the core only;
the mint accent on indicators, field beads, amplifier capsules and level windows.

## Animation, lights and emitters

- Gimbal ring yaws half a turn per loop (it is symmetric under a half turn, so the loop closes).
- Field ring precesses a full turn the other way, tilted 0.5 rad.
- Draught fan in the tower throat turns a full turn.
- Core plasma throbs four times per loop; hoop, hopper, drum and tower lamps blink on 8- and 16-frame beats;
  amplifier capsules pulse alternately.
- Lights: violet at the core (pulsing), mint at the hoppers and each amplifier.
- Puffs: Vapor and Steam at the tower mouth (3.3, 1.6, 0.7).

## Final stats

`climate-engine  medL 0.24  p95L 0.60  >0.7% 3.0  localC 0.061  R-B(dark) +0.029`
