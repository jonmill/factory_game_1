# Water Tower (`water-tower`) — concept

Combustion age, 1×1, beside the water and the rail line. Steam locomotives stopping within 3 tiles take on water.

**What it does.** An electric pump at its foot draws water up an intake pipe from the water's edge into a riveted
steel tank held high on a girder frame, so gravity can drop it fast through a swinging spout into a locomotive.

**Form.** One big form: a riveted, oxide-painted steel tank with a shallow conical roof, raised on four splayed
girder legs on concrete footings with X-bracing. Protrusions: the swinging water-crane spout reaching east over the
track with its drop hose; the intake pipe running down a leg to the water (west); the float-gauge board and pulley
on the south face; roof vent and finial. Offset masses: pump motor at the south-west foot, ladder on the south-east.

**Attachments.** Catwalk ring with railing at the tank base, ladder ground-to-catwalk and catwalk-to-roof hatch,
float gauge (board, cable over a roof pulley, sliding counterweight marker), intake and outlet pipes in a muted
water blue, valve wheels, pump motor with coupling and lamp, spout counterweight and chain, overflow pipe.

**Fasteners.** Rivet rows on tank bands, bolt circles on footings and the roof hatch, flanges, gusset plates.

**Motion.** Pump coupling turns (2 turns per loop), the level marker rides once up and down, the hose sways,
the pump lamp blinks on a 4-frame beat.

## Final design

`ModelDef("water-tower", 1, 1, 2.45, Frames: 16, Fps: 10, Glows: true, Reach: 0.9, Overhang: 0.25)` in
`src/Factory.Game/scripts/Art/Buildings/WaterTower.cs`. Built once (no facings).

**Parts by tier.**
- Big forms: oxide-painted riveted tank (r 0.31, 0.62 tall, centred slightly north-west) on a ring girder; a
  ribbed conical roof with a vent cap and finial; four splayed built-up girder legs (twin channels with lacing).
- Attachments: concrete footings with base plates; struts at two levels and X-bracing in every bay; catwalk ring
  (20 grating plates, brackets, posts, steel top and mid rails); lower ladder (south) and upper ladder to a roof
  hatch with a grab hoop; electric pump on a concrete plinth (finned oxide motor, turning coupling, volute);
  suction pipe west to a foot-valve strainer at the water's edge; riser to the tank with a valve; disconnect box
  and cable; outlet valve body and the swinging spout arm with stay rod and canvas hose reaching east past the
  footprint over the track; pull chain with a yellow counterweight; float gauge board with ticks, roof pulley and
  sliding marker; overflow pipe down the west side to a splash block and wet patch.
- Fasteners: rivet rows on four lap seams and a vertical seam, a replacement plate, bolt circles on footings and
  the volute, gusset plates, flanges and pipe clamps, roof ribs.

**Palette.** Oxide tank and motor; dark iron frame and grating; iron struts and ladders; steel rails, roof ribs,
top seam and eave (the highlights); weathered roof grey; water pipes and spout in a muted, weathered accent blue;
safety yellow only on the moving coupling lugs, gauge marker, counterweight and disconnect lever.

**Animation (16 frames).** Pump coupling turns twice per loop (4-fold symmetric lugs); gauge marker rides up and
down once; hose sways once round a small ellipse; pump lamp blinks on a 4-frame beat. All loops close.

**Lights.** One small accent-blue pilot lamp on the pump motor with a short, weak light. No emitters.

**Final stats.** medL 0.23 · p95L 0.57 · >0.7% 1.1 · localC 0.069 · R-B(dark) +0.058.
