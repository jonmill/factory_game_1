# Atmospheric Processor (`atmo-processor`)

Clean age terraformer, 3×3, accent #9fd8ff. Model: `src/Factory.Game/scripts/Art/Buildings/AtmoProcessor.cs`
(`AtmoProcessorModel`, Height 3.3, 16 frames at 8 fps, glows, Reach 1.3, two Vapor puffs at the crown).

## Concept

The colony's first terraformer. It draws planet air in through a big ducted intake fan, warms and mixes it in a
sealed housing where atmospheric catalyst is vaporised, and blows the charged vapour high into the sky through
one tall, tapering, segmented emitter tower. Catalyst is racked in glass canisters at the front and piped into
the housing; the process heat is shed by an A-frame radiator; a weather mast reads the wind it works against.

Process reads: canisters (south-west) → manifold → housing; air → fan (east) → duct → housing → riser and
tower → injection collars → crown → sky. Power: junction cabinet (north-east) → cable loom → housing.

Silhouette: a tall slender tower standing off-centre (west) on the housing, crowned with a flared bell and six
splayed diffuser petals (a "flower" outline, unlike any stack on the sheet); the round open eye of the intake
fan on the east; the ridged A-frame radiator in the south-east; the thin weather mast with anemometer in the
north-west. Body covers ~65% of the footprint; skids, legs and footings leave ground showing.

## Parts by tier

- **Big forms:** chamfered bone (`Hull`) mixing housing on a composite plinth band with a dark composite roof
  deck; the emitter tower (four tapering segments, alternating `HullDark` / `Hull`) with its flared crown.
- **Attachments:** ducted intake fan on four legs (tangent bone shroud panels, dark throat, rotor, guard bars,
  duct into the housing); vaporiser dome on the roof; riser pipe up the tower with clamps; three guy struts;
  catalyst rack (three glass canisters with glowing fill, straps, caps, manifold, valve, rack posts); A-frame
  radiator (two finned panels, ridge cap, coolant headers, gauge); weather mast (crossarm, sensor pod, beacon,
  anemometer, stay); junction cabinet with two cables; south-face access hatch with hinges and wheel latch,
  replaced cleaner panel, louvred vent, status lamp strip; west ladder; roof railing, roof hatch, breather pipe,
  bone deck plates.
- **Fasteners:** rivet rows on skids, seam strips, roof, tower segments, radiator frames and ridge; bolt circles
  on the tower base, vaporiser, fan rim and roof hatch; anchor bolts on every footing; petal root bolts.

## Palette

`Hull` / `HullDark` bodies, `Steel` collars, pipes, fins and rails, `Concrete` footings, `ClearGlass`
canisters, `Rubber` cables, a muted blue valve handwheel. Accent #9fd8ff only on functional glows: injection
ports, crown atomiser, canister fill, status lamps, beacon.

## Animation (16 frames, loops closed)

- Intake rotor: one full turn per loop (5 blades).
- Anemometer: two turns per loop.
- Injection collars: a pulse climbs the four collars twice per loop (each lit a quarter of a half-cycle).
- Crown atomiser throbs twice per loop; the three status lamps chase west to east on an 8-frame beat.
- Beacon blinks 2 frames in 8.
- Frame 0: rotor at rest angle, lowest collar lit; reads fine idle (idle bakes dim glows).

## Lights / emitters

`k.Light` at the crown (throbbing), at each lit collar, and a small one over the canisters. Two `Emit.Vapor`
puffs at the crown mouth (y ≈ 3.0).

## Final stats

`medL 0.27  p95L 0.58  >0.7% 1.5  localC 0.053  R-B(dark) +0.029  shadowA 255`
