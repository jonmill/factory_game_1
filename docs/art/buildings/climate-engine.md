# Climate Engine (`climate-engine`)

Stellar age terraformer, 4×4, accent #a0ffd0. Model: `src/Factory.Game/scripts/Art/Buildings/ClimateEngine.cs`
(`ClimateEngineModel`, Height 3.3, 16 frames at 10 fps, glows, Reach 1.4, Vapor puffs from the sky lance tip and
two skirt nozzles).

## Concept

The Atmospheric Processor (its Clean-age relative) pushes vapour up a tower. The Climate Engine works one level
up: it holds a violet plasma core in a glass containment sphere and winds a planet-scale field around it with
a turning gimbal ring and a precessing field ring, like an armillary gyroscope built in steel and copper. A
fixed containment hoop on four raked legs carries the field coils. Consumables for the chosen surge are loaded
from three sealed hoppers in the south and chuted into the pedestal; the two Climate Amplifiers stand as
glowing capsules in cradles on the east.

In the north-east the engine throws its work into the sky through the **sky lance**: a slender needle mast on a
wide finned heat-sink skirt, carrying a stack of four dark field lenses in porcelain rims that shrink toward a
mint emitter bead at the tip. A pulse of mint light climbs the lenses once a loop and a ring of six atmospheric
nozzles round the skirt breathes vapour, so the building reads as reaching up into the atmosphere. (Revision:
the lance replaces the earlier black cross-capped cooling tower, which the plasma drill and fusion reactor
shared.)

Process reads: hoppers (south) → chutes → pedestal → copper-wound column → core; amplifier bays (east) and
transformer (south-east) → cables → pedestal; pedestal → field feeds → lance skirt → lenses → tip → sky.

Silhouette: a big open hoop with a vertical ring standing up through it around a glowing sphere, and beside it
the sky lance, the highest point (3.25): a needle with a tapering column of disc lenses, unlike any lattice
mast, chimney or stack on the contact sheet (the Space Elevator is a lattice tower, the Settler Uplink a dish).
The rings carry a pale polished steel (the gimbal ring and a crown rim on the hoop) so the open outline reads
against the ground at game zoom; the NW radiator bank was removed to keep the hoop's outline clear of clutter.

## Parts by tier

- **Big forms:** the containment hoop (R 1.24) on four raked legs with steel stays; the gimbal ring (R 1.0,
  pale polished steel, open at the bottom where two arms meet a bearing collar round the column); the glass
  core sphere on a chamfered pedestal drum; the sky lance (needle to 3.0 on a heat-sink skirt, lenses R 0.34
  to 0.16).
- **Attachments:** pale crown rim on the hoop; precessing copper field ring with two spokes and three mint
  field beads; copper-wound column; core bands, top cap and emitter spike with a mint ring; 12 copper coil
  packs and 4 clamp blocks with porcelain insulator stacks on the hoop; gimbal coil packs and top hub; sky
  lance: concrete pad, fluted skirt with 20 radial steel fins, six angled vapour nozzles with steel mouths and
  mint beads, four-segment tapering needle with collars, three guy stays, four lenses on spokes with porcelain
  rims and mint centres, porcelain insulator stack and emitter bead at the tip, ladder to the first lens; field
  feed lines and valve; three sealed hoppers on legs (porcelain hatches, level windows, lamps, chutes); two
  amplifier capsules in cradles with cables; transformer with fins, three porcelain bushings, gauge, cables;
  west ladder and railed clamp platform.
- **Fasteners:** bolt circles on footings, drum, collar, core cap, lance skirt, lance collar and hoppers; rivet
  rows on the drum hatch, gimbal hub, hoppers, amplifier plinths, transformer and platform; stay anchor blocks.

## Palette

Stellar hull (custom `Weathered` dark grey-brown, metallic, high edge wear), `HullDark`, polished `Steel`, a
paler less mirror-like polished steel on the rings, `Copper` coils, `ClearGlass` containment, dark `Glass`
lenses, porcelain insulators, hatches and lens rims (the bright accents), `Concrete` footings and pad, `Rubber`
cables. Violet/white plasma glow on the core only; the mint accent on indicators, field beads, amplifier
capsules, level windows, lens centres, nozzles and the lance tip.

## Animation, lights and emitters

- Gimbal ring yaws half a turn per loop (it is symmetric under a half turn, so the loop closes).
- Field ring precesses a full turn the other way, tilted 0.5 rad.
- A mint pulse climbs the four lenses (four frames each, bottom to top) once per loop; the tip bead throbs
  twice per loop; the skirt nozzles blink in a chase on an 8-frame beat.
- Core plasma throbs four times per loop; hoop, hopper and drum lamps blink on 8- and 16-frame beats;
  amplifier capsules pulse alternately.
- Lights: violet at the core (pulsing), mint at the hoppers, each amplifier, the lit lens and the lance tip.
- Puffs: Vapor at the lance tip (3.4, 3.25, 0.6) and at two skirt nozzles (3.02 / 3.78, 0.44, 0.82).

## Final stats

`climate-engine  medL 0.28  p95L 0.70  >0.7% 5.1  localC 0.065  R-B(dark) +0.034`
