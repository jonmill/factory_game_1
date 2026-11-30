# Plasma Drill (`plasma-drill`): Stellar age, 3x3, faces

## Concept
The colony's third drill. The burner drill is a timber tripod and boiler, the electric drill a girder mast over
an auger; the plasma drill neither stands nor bores straight down. It is a **low tracked trencher**: a crawler
chassis on two steel-shoed tracks, with a slewing plasma lance at its tail that slants down into the ground and
sweeps a glowing arc trench behind the rig. A belt scoops the cut ore out of the trench, runs it forward along a
channel between the two deck halves and drops it through the hopper and the front chute at column (W-1)/2 = 1
on the north face. Power arrives on a trailing cable reel (the rig is a crawler, so it carries its own cable);
cooling is a low A-frame radiator with louvred fins on the east deck, not a stack or tower.

Silhouette: a flat, ground-hugging rectangle of tracks, broken by the slanted lance and the trench arc at the
tail (south), the hopper and chute at the nose (north), the ridge of the radiator and the cable drum. No ring,
no stack: unlike every other Stellar building (ringed climate engine, fusion reactor, plasma smelter).

## Parts by tier
- **Big forms:** two crawler tracks (2 x 0.32 x 2 tiles) and the two-part deck between them; the arc trench.
- **Attachments:** slew gantry with hazard plates and bearing; turret head with porcelain feed; slanted lance
  wrapped in copper focusing coils with polished bands, yellow ram, steel nozzle, glass-sleeved plasma jet;
  ore belt with scoop lip, tail drum and side rails; hopper with polished grille, front chute; A-frame radiator
  (two louvred fin banks, ridge beam, end frames, coolant headers); coolant pump with pumping piston and gauge;
  copper coolant lines and valve; cable reel (rubber drum, wound cable, polished-rim flanges on A-frame
  stands), roller guide, cable trailing over the west track to the ground; converter cabinet (roof fins,
  hatch, door, vent, lamps, porcelain bushing) and beacon mast; polished handrails; lifting eyes.
- **Fasteners:** rivet rows on deck edges, bogie frames, gantry, radiator ridge, hatch; bolt circle on the
  slew bearing; flange bolts on the reel; sprocket hubs and polished road-wheel caps.

## Palette
`PlasmaDrillHull` (deep warm grey composite, bright worn edges), `PlasmaDrillFrame` (warm heavy steel),
`PlasmaDrillPolished` (rails, fins, grille, rims, every other grouser: the bright accents), `PlasmaDrillPorcelain`,
`PlasmaDrillSlag` (warm scorched spoil), rusty track shoes, warm dark belt rubber, `Copper` coils and coolant
lines, `Yellow` only on the moving ram and pump cap, `Hazard` plates on the gantry and door. Plasma violet only in
the jet and the fresh kerf; the accent colour on the blinking lamps.

## Animation (16 frames, 12 fps)
- Lance slews across the trench and back once per loop (sine, closes; frame 0 is centred).
- Kerf glows under the lance and dull just behind it, cold slag elsewhere (follows the slew).
- Ore lumps (6) ride the belt one spacing per loop.
- Coolant pump piston strokes twice per loop.
- Plasma energy flutters per frame (jet, kerf).
- Door lamp and beacon blink on a 4-frame beat, two frames apart.

## Lights and emitters
One violet light at the jet's ground point (range 0.5, energy 0.5); glow emission kept modest (1.5-2.1) so the
light layer does not flood. `Vapor` from the radiator ridge, `Sparks` from the trench.

## Final stats
`medL 0.27  p95L 0.67  >0.7% 3.7  localC 0.073  R-B(dark) +0.030`
