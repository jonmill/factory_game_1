# Art design language: "Worked Frontier"

Every building is a 3D model built in C# (`src/Factory.Game/scripts/Art`) and baked to sprites at start-up
(an orthographic camera tilted 40°, a warm sun from the north-west, sky ambience, SSAO, 2× supersampling and
sharpening). This document is the shared brief for designing those models so the whole game reads as one
world. It borrows the *qualities* of the best factory games' art (depth, life, being part of the ground)
and never their look: no copying of any game's buildings, shapes, colours or assets.

## The world and its story

Colonists landed on an alien planet with nothing but a lander. Everything they build comes from what they
can scrape together, then from industry they grow, then from technology they invent, until they terraform
whole planets for settlers. Each building should look like it was **made by these people, for this job, on
this planet**, and has been **in use for a while**: bolted together, maintained, patched, dusty, worn where
hands and machines touch it.

## The four ages (material and form vocabulary)

| Age | What it is | Materials | Forms | Colour |
|---|---|---|---|---|
| **Salvage** (start) | Patched-together burners that run on biomass and carbon | Fire brick, riveted dark iron, timber, rusted plate, **re-used lander hull panels** (`Hull`) bolted on where scavenged | Squat, heavy, hand-built, asymmetric; patches and mismatched panels; chimneys; fireboxes with doors; timber skids and bracing | Warm browns, rust, soot; fire is the only bright colour |
| **Combustion** | Grid power, electric machines, railways, refining | Painted steel plate (`Oxide`, `Yellow` used only on hazards/moving parts), concrete footings, girders, copper, steel pipework, rubber | Industrial and rectilinear: riveted girder frames, cylinders and tanks, smokestacks, catwalks with railings, ladders, gauges, valves | Muted oxide and grey steel; safety yellow and hazard stripes only where something moves or is dangerous |
| **Clean** | Clean power, belts, drones, interplanetary logistics, first terraformers | Bone ceramic hull panels (`Hull`), warm dark composite (`HullDark`), glass, polished steel | Engineered and modular: rounded/chamfered housings on visible frames or skids, sealed hatches, sensor masts, radiator fins, cable looms | Bone and dark composite; the building's accent colour as small glowing indicators on functional parts |
| **Stellar** | Plasma machines, fusion, orbital industry, climate engines | Darker hull, polished steel, copper coils, glass containment, violet plasma glow | Monumental and precise: coils, containment rings, heavy braced frames, cooling towers, emitters | Deep greys and steel; violet/white plasma light on the working core |

A building's age is in its brief. Machines of the same age must look like siblings (same materials, same
fasteners, same details), but **no two buildings may share a body**: each has its own silhouette, made from
what the building *does*.

## Principles (what makes art feel alive and grounded)

1. **Form follows function.** Show the process. A smelter has a firebox, a crucible and a chimney; a drill
   has a bit going into the ground and a chute to its output; a refinery has columns and pipes between them.
   Show the inputs coming in and the outputs leaving (hoppers, chutes, pipes, cable entries, doors) on the
   sides where they happen in game.
2. **Silhouette first.** At the zoom players use, a building is read by its outline and value pattern.
   Each needs a distinct, irregular silhouette: 1–2 big forms, at least two protrusions (stack, mast, arm,
   tank, crane, antenna, chute) that break the footprint's rectangle, and offset masses (nothing centred and
   symmetric unless it is a rotating or radial machine).
3. **Stands on the ground, not on a plinth.** Feet, skids, sleepers, footings, legs, struts, anchor bolts.
   Ground shows around and under it. Never a full-footprint slab (pads like the launch pad are the exception).
   Use ~60–85% of the footprint for the body; the rest is fittings, stairs, pipes and ground.
4. **Value structure.** Dark-to-mid masses (median luminance 0.20–0.35), a little darker than the terrain,
   with small bright accents: worn edges, polished steel, glass glints, lamps, fire. Avoid large bright
   flat areas (big bone or white roofs); break them with decks, hatches, grilles, panels and fittings.
5. **Three-tier detail.** Big form (1–2), attachments (6–12: pipes, tanks, vents, hatches, ladders, valves,
   gauges, cable looms, lights), fasteners (30+: rivets, bolts, flanges, hinges, seams). A 3×3 machine has
   roughly 100–300 parts. Every detail must be **at least 0.022 tiles** across, or it vanishes at 80 px a tile.
6. **Weathering tied to form.** The shared material does seams, rain streaks, rust low down, dust on tops and
   bright worn edges automatically (choose `rust`, `grime`, `streaks`, `wear`, `panel` per material). Add
   modelled wear too: patched plates, a replaced (cleaner) panel, soot above fire doors, oil under engines.
7. **Colour discipline.** Bodies are muted. Saturated colour (the building's `accent`, paint, hazard stripes)
   is 5–10% of the visible pixels, and only on functional parts: indicators, pipes of a fluid, moving arms,
   hazards. No coloured trim bands for decoration.
8. **Light comes from things.** Glows are on parts that are actually hot or lit (fire, molten metal, lamps,
   plasma, screens), drawn with `Palette.Glow`/`Palette.Fire`. Add `k.Light(...)` where a glow should light
   the ground or the machine around it, placed at the glowing part. Never a generic floor pool.
   Note: in the light pass every glowing part larger than 0.16 tiles across also spills light of its own colour
   (reach up to 2 tiles, from `Kit.Add`). A big glowing slab or bar therefore floods the ground; to keep a
   large glow local, build it from short pieces under 0.16 tiles (lamp modules, ring segments, beads).
9. **Alive when working.** Animations of 8–16 frames (at most 16 per facing). At least two motions at
   different rates (for example a wheel that turns once and a piston that pumps twice, a lamp that blinks on
   a 5-frame beat). Every rotating part turns a whole multiple of its symmetry per loop, so the loop never
   jumps. Use `k.Phase` (0–1 across the loop) or `k.Spin` (0–2π). Add emitters (`Smoke`, `Puffs` with
   `Emit.Steam/Sparks/Dust/Vapor`) where the process gives them off. Idle machines show frame 0, so frame 0
   must look right at rest.
10. **Readable in game.** The recipe badge of crafting machines (assemblers, furnaces) draws over the centre
    of the roof (at x = W/2, z ≈ 0.42·H), about a third of the width across; keep the identity of those
    machines in their silhouette and edges, not only their roof centre.

## Measured targets (from `stats.txt` in each preview)

| Stat | Target | Meaning |
|---|---|---|
| medL | 0.20–0.35 | median luminance: dark-to-mid masses |
| p95L | ≥ 0.56 | there are real highlights |
| >0.7% | 1–8% | share of bright pixels: accents, not big bright areas |
| localC | ≥ 0.035 | micro-contrast: pixel-scale detail reads |
| R-B(dark) | +0.02 to +0.09 | warm darks |

## The technical frame

- **Coordinates.** One unit is one tile. The footprint runs from x = 0 to W (east) and z = 0 to H (south); y is
  up. The model is built facing **north** (its front is the z = 0 side, toward the top of the screen). The
  camera looks from the south, so the south face (z = H) and the top are what players see most; the north
  face is hidden. The sun comes from the north-west and shadows fall toward the south-east of the screen.
- **Facings.** `Turns: true` bakes all four facings (the model is rotated, so build it facing north). Use it
  only for buildings with a facing in game: drills (they output through their front: the tile north of column
  (W−1)/2), sorters, belts, rail stops. Everything else is baked once.
- **Height.** `Height` in the `ModelDef` must cover the tallest point (it frames the camera). Taller than
  about 3 tiles is only for landmark buildings (elevator, launch pad, pylons).
- **Budget.** Frames × facings ≤ 64, and no more than 16 frames.

### `ModelDef` (Art/Models.cs)
`new ModelDef(Id, W, H, Height, Build, Frames = 1, Fps = 10, Turns = false, Glows = false, Anchor = null,
Smoke = null, Flicker = false, Reach = 1.2f, Puffs = null, Drive = FrameSource.Time, Overhang = 0f)`

- `Build(Kit k, Color accent)` adds the parts; `accent` is the building's colour from the game data.
- `Glows: true` if any part uses `Glow`/`Fire` (bakes the additive light layer). `Flicker` for fire light.
  `Reach` is how far its light reaches past the footprint.
- `Anchor` is where power wires attach (poles and pylons only).
- `Smoke`/`Puffs` are emitter points in model coordinates, active while working.
- `Drive`: `Time` (loops while working), `Progress` (frame 0 = start of the machine's cycle, last frame = end;
  a sorter's arm from its pick-up side behind it to its drop side in front), `Travel` (belts: the frames are
  one tile of belt movement, so the pattern must repeat exactly over one tile).
- `Overhang` (tiles) if parts reach outside the footprint (a long arm), so the bake frames them.

### `Kit` (Art/Kit.cs): what to build with
- Shapes: `Box(center, size, mat, rotation?)`, `Slab(x, z, w, d, h, mat, y)`, `Bevel(x, z, w, d, h, cut, mat, y)`
  (a box with chamfered vertical corners), `Cyl(baseCenter, radius, height, mat, topRadius = -1, sides)` (also
  cones and frustums), `Rod(a, b, radius, mat, sides)`, `Ball(center, radius, mat, dome)`,
  `Ring(center, inner, outer, mat, rotation?)` (a torus).
- Fittings: `Pipe(radius, mat, points...)` (flanges and elbows), `Vent(center, w, h, facing, frame)`,
  `BoltCircle(center, radius, count, mat)`, `Rivets(from, to, count, radius, mat)`,
  `Ladder(foot, top, facing, mat)`, `Cable(a, b, sag, mat)`, `Valve(at, mat)`, `Gauge(at)`,
  `Clutter(x, z, w, d, y, seed, count, mat)` (roof fittings).
- `k.Group(pivot, basis)` returns a kit whose parts are rotated about `pivot` (for moving parts). Parts added
  to a group are placed **relative to the pivot** (the pivot is the group's origin), not in model coordinates.
- `k.Light(at, color, range, energy)` adds a light for the light layer. `k.Phase`, `k.Spin` for animation.
- Boxes and cylinders are chamfered automatically; the chamfers catch light and wear bright.
- Existing helpers in Models.cs you may call: `Foundation`, `Embers`, `Flame`, `Muted(color)`.
  Do **not** use `TechBody` or `Dress` (they are the shared body being retired).

### `Palette` (Art/Palette.cs): materials
`Iron, DarkIron, Rust, Brick, Timber, Copper, Yellow, Oxide, Steel, Rubber, Hazard, Hull, HullDark, Concrete,
Glass, ClearGlass, Cells`, `Paint(color, metallic, roughness)`, `Glow(color, energy)`, `Fire(energy)`, and
`Weathered(baseColor, metallic, roughness, rust, grime, streaks, wear, panel, wearColor, rustColor)` for any
custom surface. Never write a new shader or `StandardMaterial3D` for a surface; everything shares the
weathered material so it reads as one world.

## Working on a model

Each building's model lives in its own file, `src/Factory.Game/scripts/Art/Buildings/<Name>.cs`:

```csharp
using Godot;

namespace Factory.Game.Art;

public static partial class Models
{
    /// <summary>The ... (what it is, in one line).</summary>
    private static ModelDef ArcSmelterModel => new("arc-smelter", 2, 2, 1.9f, ArcSmelterBuild, Frames: 16, Fps: 12, Glows: true);

    private static void ArcSmelterBuild(Kit k, Color accent)
    {
        // ...
    }
}
```

Any static `ModelDef` (or `ModelDef[]`) property of `Models` is picked up automatically and replaces an older
model with the same id. Prefix every helper with the building's name (or make it a local function) so files
never clash.

Preview loop (about 10 seconds):
`/Users/jonmill/.claude/jobs/bf978ed8/tmp/arttools/preview.sh <repo root> <id> <out dir>` builds the game,
bakes just that model and writes `preview.png` (each facing lit, idle, and beside reference buildings for
scale), `frames.png` (the animation), `detail.png` (2× pixels) and `stats.txt`. Look at the images every
iteration and check the principles and targets above.
