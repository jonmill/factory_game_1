# Landed Ferry (`ferry`)

Combustion age, 3×3, accent #e0e0e8, not player-buildable. Model: `src/Factory.Game/scripts/Art/Buildings/Ferry.cs`
(`FerryModel`: Height 3.85, 16 frames at 8 fps, glows, Reach 1.3, Overhang 0.1; Vapor puff at the return-fuel
relief vent, Dust puff under the engine).

## Concept

The same reusable ferry that stands on the launch pad (`rocket-on-pad`), shown after it has set down at its
destination on open ground. Its hull, paint, bands, hazard interstage, fins, capsule frustum, RCS collar and nose
cone copy the pad rocket's proportions exactly (radius 0.4, tank 1.3, capsule 0.58, service ring 0.18, nose 0.7,
skirt base 0.42 above ground) so players recognise the vessel. What changes is the story of a landing:

- The four landing legs that ride folded along the fins on the pad are swung down: oxide main struts with rubber
  knee boots and steel pistons out to round footpads sunk in heaped dirt, a shock strut from high on each fin,
  and the empty stowage slot left in the fin.
- The ground is scorched: ragged burn discs, a fused black crater under the engine with a pushed-up dirt lip,
  dark blast streaks fanning out and thrown clods; soot streaks climb the lower hull, re-entry scorch on the nose.
- It is open and being worked: the cargo hold door (south-east, facing the camera) swung open on its hinge
  with a lit interior of crates, folding steps with yellow rails to the ground, and a yellow hoist boom on the
  interstage that slews and lifts a crate between the hold and a pallet of unloaded cargo. The crew hatch
  (south-west) stands open with a boarding ladder clipped down the hull on stand-off brackets.
- It can fly home: return-fuel drums on the north-east are hosed to the fuel-fill port, with a hand pump cart and
  an accent valve; the relief vent beside the port breathes vapour.
- Comms: a mast raised from the service module on the north-west with a turning dish; a red tip beacon blinks.

Silhouette: the tall pale rocket spike (only shared with the rocket on the pad, intentionally), four splayed
legs breaking the square, the yellow boom and its hanging crate on the east, the dish on the north-west, and the
drum cluster and cargo pile at opposite corners. Ground shows between the legs; the body is ~30% of the footprint
in plan, the rest is legs, yard and scorched ground.

## Parts by tier

- **Big forms:** rocket stack (skirt, tank section, capsule, service ring, nose); four landing legs.
- **Attachments:** engine bell with heat-blued lip, skirt ring, fins, leg struts, knee boots, shock struts,
  footpads with dirt heaps; hold opening with frame, hazard sill, lintel, interior crates and lamp, swung door,
  folding steps with rails; hull floodlight; hold status lamp; hoist boom with pivot block, brace, sheave,
  winch drum, cable, hook and crate; capsule portholes (lit), open hatch with frame, hinged door, interior glow,
  accent status strip, boarding ladder with brackets; RCS blocks; nose band, tip and pitot; comms mast and dish;
  beacon; fuel-fill port; relief vent; return-fuel drums, hose, valve, pump cart; pallet with crates; sacks under
  a cargo net; cargo pod on skids with rubber straps and hazard stencil; tool chest; ground lamp; scorch, crater,
  blast streaks, clods.
- **Fasteners:** rivet rows on the three tank bands, fins, hold frame, door, hatch, capsule seam, oxide crate,
  cargo pod; bolt circles on footpads, fill port, boom pivot; steel rings on footpads; drum hoops.
  Roughly 400 primitives.

## Palette

Rocket body: the pad rocket's pale weathered painted steel and dark composite, DarkIron bands, Hazard
interstage, Oxide fins and nose band. Legs Oxide/Steel/DarkIron with Rubber boots. Yellow only on the moving
hoist boom and the step rails. Timber and Oxide crates, rust-red drums, sacking, Rubber hose and straps.
Ground: dark scorch, near-black crater, dirt heaps. Accent (#e0e0e8) muted on the fill port and fuel valve;
glowing on the capsule status strip, hold status lamp and the mast lamp. Warm light from the portholes,
hatch, hold interior, floodlight and ground lamp; red tip beacon.

## Animation (16 frames at 8 fps, loops exactly)

- Hoist lifts a crate from the pallet up toward the hold and back down once per loop (1 − cos), while the
  boom slews ±0.25 rad once per loop (sine). Frame 0: crate resting on the pallet, boom centred.
- Comms dish turns one full revolution per loop.
- Tip beacon blinks 4 on / 4 off (two blinks per loop); the mast lamp blinks on a 2/2 beat.

## Lights and emitters

Lights: hold interior (warm, at the door), floodlight on the hull over the yard, ground lamp at the hold steps
(small), beacon (red, small, on its blink). Emitters: Vapor at the return-fuel relief vent, Dust under the engine.

## Final stats

`ferry  medL 0.26  p95L 0.57  >0.7% 0.9  localC 0.042  R-B(dark) +0.038  shadowA 255`

The bright-pixel share (0.9%) is just under the 1% target: the pale hull is the only large light mass and the
scorched ground is deliberately dark; the pad rocket alone measures 0.6%.
