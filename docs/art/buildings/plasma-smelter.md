# Plasma Smelter (`plasma-smelter`)

Stellar-age furnace, 2×2, electric (500 kW). Successor to the Burner Smelter (brick tower, firebox) and the
Arc Smelter (big round pot with electrodes through its lid); same job (ore in, molten metal, ingots out).

Revision (2026-11-30): the first version was a horizontal coil-wrapped glass tube with a tower, which read as
the Assembler Mk3. It is now built around an open, tilting crucible, so it reads as a smelter and has no
horizontal coil drum.

## Concept
A foundry cell. An open ceramic crucible hangs on north-south trunnions between two A-frame stands and tips
west to pour. A plasma torch, carried on a cantilever boom from a braced mast on the east, points straight
down into the melt. Where the violet jet strikes, the melt shows a violet hot spot inside a ring of orange metal.
Ore comes in from the west: a funnel hopper at the south-west feeds an inclined screw feeder that lifts the ore
over the crucible's rim. Molten metal runs from the spout into a ceramic-lined launder that slopes north to a
casting chain of open ingot moulds along the north face. The moulds step west under the pour, fill, and cool
from orange to red to polished steel. The finished ingots leave at the west end of the chain, on column 0 of the
north face (the output side). A finned torch transformer at the south-east is cabled into the mast. The operator
cabinet stands at the south, in front of the crucible.

Silhouette: an inverted L made by the mast and boom (to y≈1.8), the round crucible visibly tipped toward the west,
the hopper's disc, and the low mould chain behind them. Protrusions: the boom and torch, the hopper, the launder
and the screw feeder. Ground shows under the hopper, between the stands and around the transformer.

## Parts by tier
- Big forms: tilting crucible (ceramic shell, steel cage, two bands, 8 staves, lip ring, spout); torch mast and boom.
- Attachments: two A-frame trunnion stands with bearing blocks; trunnion shaft and caps; sector gear and spokes on
  the south trunnion; tilt motor with a turning pinion; torch carriage, polished barrel, three copper field rings
  with pulse lamps, nozzle; power cable and coolant hoses along the boom; ladder, vent and hazard plate on the
  mast; launder on two props; mould chain (rails, legs, sprocket drums, 8 moulds); hopper on four legs with a
  heap of ore; screw feeder with flange collars, a drive box and a drop spout; transformer with fins, three
  copper bushings and load lamps; grid feed; cabinet with screen, lamps and gauge.
- Fasteners: rivet rows on the mast corners (18), boom, rails, launder, bearing blocks, transformer and cabinet;
  bolt circle on the mast head; anchor bolts on the stands; concrete footings under every leg.

## Palette
Stellar dark hull (warm deep grey composite, pale worn edges) for the mast, boom, stands, cabinet and transformer.
Scorched dark ceramic for the crucible and the launder lining. Polished steel for the boom rails, trunnion caps,
torch barrel, hopper rim and cold ingots. Copper for the torch field rings and bushings. DarkIron, Iron and Rust
for the cage, moulds, hopper and ore. Concrete footings. Slate coolant hose. Hazard plates on the mast, motor,
hopper and transformer.
Glow colours: deep blue-violet plasma (0.42, 0.18, 1) with a pale violet core (0.6, 0.42, 1), kept blue of magenta
so the core reads violet over the orange melt instead of pinkish-white. Molten metal is red-orange, with only the
stream and the newest ingot at full heat. The accent #c080ff is used only on the torch pulse lamps, the
transformer load lamps and the cabinet screen and lamps.

## Animation (16 frames, 12 fps)
- Crucible rocks on its trunnions once a loop (tilt 0.36–0.52 rad west). The pour stream swells as it tips and
  the sector gear turns with it.
- The tilt motor's pinion turns twice a loop.
- The mould chain steps one mould pitch (0.2) west per loop, so the loop closes. Each ingot's heat is set by
  where it is along the chain, and the sprocket drums turn once.
- Ore rides up the screw feeder two pitches per loop.
- Plasma jet length and hot-spot size pulse three times a loop (quantised). The torch field-ring lamps chase.
- Transformer load lamps step every 4 frames. Cabinet bars follow the pulse, and its lamps run on 3- and 8-frame beats.

## Lights and emitters
- A violet light over the melt (range 1.0, energy 0.35), and a fire light over the pour into the moulds (range
  1.0, energy 0.9).
- Puffs: Sparks at the jet's strike point, Steam where the metal meets the mould.

## Final stats
medL 0.22 · p95L 0.61 · >0.7% 2.3% · localC 0.068 · R-B(dark) +0.028
