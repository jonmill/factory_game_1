# Steam Engine (`steam-engine`)

Salvage age, 2×2, burner generator next to water. Model: `src/Factory.Game/scripts/Art/Buildings/SteamEngine.cs`
(`SteamEngineModel`, Height 2.3, 16 frames at 12 fps, glows, flickering fire light).

## Concept

The colonists' first power plant is a hand-built beam engine. Fuel is shovelled into a brick firebox; the fire
heats an upright riveted boiler sitting on it; steam goes through a copper pipe to a vertical cylinder that
pushes one end of a rocking iron beam on a timber trestle; the other end turns a crank, a flywheel and, on the
same shaft, a copper-wound dynamo whose cable climbs a timber post. Feed water is drawn over the north edge
(from the water the building must touch) into a tank cut from a lander fuel tank.

Process reads left to right on screen: fuel heap → fire door → boiler and stack → steam pipe → cylinder →
beam → crank and flywheel → dynamo → insulator post.

Silhouette: tall thin stack with copper spark-arrester cap at the north-west; domed boiler; the long beam
on its A-frame across the middle; a flywheel standing face-on to the camera at the south-east; the insulator
post with its lamp at the north-east. Heavy mass on the west, open machinery on the east (asymmetric).

## Parts by tier

- **Big forms:** brick firebox (iron sill, two iron hoops); upright boiler (Iron, three bands, domed crown).
- **Attachments:** stack with collars and guy wires; copper steam dome with safety valve/whistle; pressure
  gauge and sight glass; half-open fire door with ash-pit grate; lander-tank feed-water tank on a timber
  cradle with hand pump; suction pipe and rubber hose with strainer over the north edge; blowdown and feed
  valves; cylinder with valve chest and copper head; exhaust stub; flyball governor; timber trestle; walking
  beam; piston and connecting rods; bearing pedestals and crankshaft; crank; flywheel; dynamo with hull-panel
  rain hood; accent-coloured terminal box; cables; timber insulator post with insulators and caged lamp;
  fuel heap, leaning shovel, grease bucket.
- **Fasteners:** rivet rows on the hoops, boiler bands, beam, pedestals, dynamo frame and patches; bolt
  circles on the cylinder head and steam dome; anchor bolts on the sill, sleepers and guy anchors.
  About 300 primitives in all.

Salvage reuse: a lander hull panel patches the boiler, another caps the flue block, a third is the dynamo's
rain hood, and the feed tank is a cut-down lander tank (the bright bone accents in the value pattern).

## Palette

Brick and Iron/DarkIron masses, Timber sleepers/trestle/post, Copper steam work (dome, pipe, cylinder head,
armature, stack cap), Steel for moving and polished parts (rods, shaft, flywheel tread, beam top flange),
Hull for salvaged panels, Rubber hose and cables. Accent (#ffd060) only on the electrical end: muted on the
terminal box, glowing on the running lamp.

## Animation (16 frames, loops exactly)

- Crankshaft, flywheel (6 spokes) and dynamo armature: one turn per loop.
- Walking beam rocks once per loop, geometrically tied to the crank (crank radius 0.14, beam arm 0.3);
  piston rod and connecting rod follow it.
- Flyball governor: three turns per loop.
- Running lamp: 5-on/3-off beat. Fire flicker from `Flicker`.
- Frame 0: crank at 0, beam level (reads correctly at rest).

## Lights and emitters

- Fire door: `Fire` mouth with a hot inner bar and a glowing ash-pit grate; `k.Light` above the door
  (raised so the fuel heap doesn't throw a long ray), range 1.5.
- Running lamp on the post, accent light, range 1.
- Smoke at the stack mouth (0.4, 2.28, 0.66); steam puffs at the cylinder exhaust and the safety valve.

## Final stats

`steam-engine  medL 0.23  p95L 0.58  >0.7% 1.0  localC 0.055  R-B(dark) +0.045  shadowA 255`
