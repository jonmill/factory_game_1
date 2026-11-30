# Burner Drill (`burner-drill`), Salvage Age, 2×2, turns

## Concept

The first drill the colonists build: a hand-built bore rig on timber skids. A little upright boiler on a brick
firebox burns biomass or carbon and drives a single-cylinder steam engine. The engine turns a flywheel, and a
long shaft carries that drive north to a gearbox standing on four legs over the hole. On the gearbox a ring
gear turns the kelly bar and the bit down into the ground, with spoil heaped around the bore. A timber
tripod over the hole holds a sheave and rope for lifting the drill string. Ore rides a sloped chute out of
the front (north, over column 0, the game's output tile). A timber fuel bin by the boiler holds the input,
with a scavenged lander hull panel laid over it as a lid.

- **Process shown:** fire, then boiler, then piston, then flywheel, then shaft, then gearbox, then bit into
  the ground, then chute out the front. Fuel comes in from the bin next to the firebox.
- **Silhouette:** an offset composition. The tall tripod (2.05 tiles) stands over the west/north bore, and the
  squat boiler and chimney sit to the south-east. The flywheel sticks out to the south-west, the chute
  overhangs the north edge, and the fuel bin is at the north-east. There is no body slab: it stands on two
  skids and iron cross-beams, and ground shows between them.
- **Protrusions:** the tripod and its sheave, the chimney, the chute, the flywheel and the open fire-door leaf.

## Parts by tier

- **Big forms:** the boiler on its brick firebox, and the gearbox with the tripod over it.
- **Attachments:** the ring gear, the kelly bar and swivel, the spoil heap, the chute with ore and its
  props, the sheave and ropes, a lantern, the chimney with its collar and cap, the fire door (open leaf,
  glowing grate, soot), a gauge, two valves, the copper steam pipe, the cylinder with its exhaust stub, the
  crosshead and connecting rod, the flywheel, the shaft and coupling, the engine bed, the fuel bin with its
  hull-panel lid, carbon and biomass lumps, and a shovel.
- **Fasteners:** skid bolts, rivet rows on the gearbox hull panel and top plate, boiler rivets and hoops,
  gear teeth and a bolt circle, coupling bolts, engine-bed rivets and lid rivets.

## Palette

Timber skids, bin and tripod. DarkIron frames, cross-beams, legs and fire door. Iron gearbox, boiler and
gear. Brick firebox. Rust chimney and chute sides. Steel teeth, hoops and rivets. Hull (salvaged lander
plate) on the gearbox top, the gearbox side patch and the bin lid. Copper steam pipe. Oxide valve wheels
and a gear marker. A custom worn-bright plate (`BurnerDrillWornPlate`) on the chute bed, the flywheel rim
and the boiler crown, where ore and hands polish the metal. Fire on the grate, and the accent colour only
on the lantern.

## Animation (16 frames, 12 fps, closes exactly)

- The flywheel, crank, connecting rod, crosshead and shaft coupling make one turn per loop.
- The ring gear and kelly bar make a quarter turn per loop (4 of 16 teeth; the square bar is 90°-symmetric).
- The drill string bobs twice per loop (percussion).
- The sheave makes two turns per loop.
- Three ore lumps slide down the chute (each advances two thirds of the chute per loop, spaced by thirds).
- The grate flames flicker at 2×, 3× and 4× the loop rate.

## Lights and emitters

- Fire light at the fire door (south face), and a small accent-coloured lantern on the tripod.
- Smoke from the chimney cap (1.55, 1.72, 1.22), dust at the chute mouth (0.5, 0.12, −0.04) and steam
  from the cylinder exhaust (0.99, 0.62, 1.8).

## Final stats (North, idle)

`medL 0.27  p95L 0.60  >0.7% 1.5  localC 0.049  R-B(dark) +0.053  shadowA 255`

## Notes

- The model is heavy in parts: the bake logs many "Too many instances using shader instance variables"
  errors, as other models also do. The project's instance-uniform buffer size may need raising, or excess
  parts lose their `panel_mode`.
- With a 2-wide footprint, the game's output tile is column 0, so the chute sits at x = 0.5. When the model
  is rotated to face south, the chute lands over column 1. Whether that matters depends on how the game maps
  a rotated model onto its output tile.
