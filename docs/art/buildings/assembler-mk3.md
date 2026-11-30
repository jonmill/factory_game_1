# Plasma Fabricator (`assembler-mk3`)

Stellar age, 3×3, electric (600 kW), accent #c080ff. Model: `src/Factory.Game/scripts/Art/Buildings/AssemblerMk3.cs`
(`AssemblerMk3Model`, 16 frames at 12 fps, height 2.3, glows, Reach 1.4, Vapor puff over the cooling tower,
Sparks puff at the emitter port).

## Concept
The third fabricator keeps the family's job (input, work bed, tool, output) but seals it in plasma. The salvage
Fabricator dragged a tool over an open bench under a gantry; the Precision Fabricator indexed jigs on a round
table past a jointed arm; the Plasma Fabricator lays its work bed inside a long horizontal glass containment
capsule, lying east-west on two braced saddles and wound with two copper coil packs. Blanks drop from a roof
hopper into the west airlock; inside, a white-violet plasma core and a precessing sheath of two tilted rings
form round the work cradle; an emitter head, hung from a crosshead on twin polished cantilever girders off a
braced column at the north, drops into a bolted port on the capsule top and fires a beam into the core twice a
loop; finished parts leave through the east airlock and slide down a polished chute into a tote at the south-east.
A waisted cooling tower (north-east, fan, coolant lines to the coil pack) and a porcelain insulator capacitor
bank (north-west, bussed to the column) feed it; a sloped console at the south-west shows the plasma readout.

Silhouette: a lying tube (neither the Mk1 rectangle gantry nor the Mk2 round table and bent arm), the tall
column-and-girders "7" over it, the cooling tower and the insulator stacks as protrusions. It stands on two
long I-beam skids on concrete footings; ground shows round the saddles, the tote and the east edge.

## Parts by tier
- Big forms: containment capsule with coil packs; emitter column and twin girders; cooling tower.
- Attachments: two saddles with braces; end flanges; emitter port; emitter head (coil rings, glow ring, nozzle,
  hanger, cable); crosshead and tie plates; west airlock with sliding hatch and roof hopper of blanks; east
  airlock with roof vent, chute and tote with parts; tower legs, bands and fan; coolant pipes and valve;
  capacitor cabinet with vent, gauge, three insulator stacks, copper caps, jumpers and bus bar; console with
  screen bars, amber lamp and key switch; hazard lip.
- Fasteners: rivet rows on skids, saddles, column, girders, airlocks, cabinet and tote; anchor bolts; upright
  bolt rings on both end flanges and every coil clamp band; bolt circles on the port and tower base.

## Palette
Stellar hull (`AssemblerMk3Hull`, darker warm composite), mid steel cooling-tower shell (`AssemblerMk3Shell`),
polished steel (`AssemblerMk3Polished`) on girders, flanges, chute and rings, porcelain insulators
(`AssemblerMk3Porcelain`), copper coils, bus bars and coolant line, `ClearGlass` capsule, `DarkIron`/`Steel`
skids and fittings. Accent violet only on the plasma, the head's glow ring, lamps, insulator charge lamps,
screen. Hazard only on the south lip.

## Animation (16 frames, 12 fps, Time)
Emitter drops into the port twice per loop (eased drop, dwell, lift) and fires a white/violet beam at the bottom.
Plasma core pulses four times per loop; the sheath rings precess one full turn per loop; tower fan turns once
(4 blades). A finished part slides down the chute after each shot. Airlock lamp on an 8-frame beat, insulator
lamps staggered on 8, screen bars on 8, amber lamp on 5, tote ready lamp twice a loop. Frame 0: head up, no beam.

## Lights / emitters
Core light (violet, pulsing) in the capsule; beam light at the head while firing; console light. Vapor over the
tower; sparks at the port.

## Final stats
`assembler-mk3  medL 0.23  p95L 0.67  >0.7% 2.5  localC 0.047  R-B(dark) +0.019  shadowA 255`
(R-B just under +0.02: the darks are mostly glass and violet-lit surfaces.)
