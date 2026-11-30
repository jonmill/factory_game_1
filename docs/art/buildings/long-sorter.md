# Long Sorter Arm (`long-sorter`): concept

**What it does.** Lifts one item from two tiles behind (south) and sets it down two tiles ahead (north),
passing over whatever belt or arm sits in between. Combustion age, electric (20 kW).

**How the form shows it.** The grown-up relative of the salvage Sorter Arm's over-the-top rocker: a
**telescoping box boom** that pitches over the top in the north-south plane. At each end of the stroke the
inner steel section is run out to full reach (about 1.3 tiles) and the claw is low; as it swings over the
top the section draws in, so the boom stays short and the arm does not tower. A cast counterweight with
hazard stripes rides the short end.

**Silhouette / protrusions.** The long boom reaching a full tile past the footprint, the counterweight on
its back end, the geared motor on the east, the conduit junction box and lamp on the west.

**Stands on.** Four concrete piers with anchor bolts; a riveted steel I-beam base frame on them; two
girder pedestal cheeks (legs plus X-bracing) carrying the axle.

**Big forms / attachments / fasteners.** Boom + pedestal; ribbed electric motor, gearbox, spur gear and
pinion, counterweight, claw, extension cable and sheave, junction box, conduit, lamp; rivets, anchor bolts,
gear bolts, axle nuts.

**Motions.** Boom sweeps (Progress, 16 frames) while the inner section extends/retracts; gear turns with
the boom, pinion 2.5x faster; claw opens at both ends. **Light.** Accent lamp on the junction box.

## Final design

**Parts by tier.**
- *Big forms:* the telescoping boom (outer box section of accent-painted webs and flanges, 0.9 long from
  counterweight to collar, dark centre seam and cross straps; inner dark machined steel section 0.85 long
  that slides out to a 1.32 reach) and the twin girder pedestal cheeks carrying the axle at y = 0.6.
- *Attachments:* cast counterweight with hazard face; collar and cable sheave at the boom mouth;
  extension cable to the inner tip; hazard-striped tip sleeve; level-hanging claw (painted yoke, bright
  jaws); claw power hose clipped along the west web; 14-tooth spur gear on the axle and 7-tooth steel
  pinion out of an oxide gearbox; ribbed electric motor on a skid with copper end cap; west junction box
  on a conduit post with hull face plate, status lamp, conduit pipe and rubber cable to the motor;
  hazard guard plate on the south edge.
- *Fasteners:* anchor bolts on four concrete piers, base-frame rivet rows, cheek bolts, axle nuts, gear
  bolt ring, gearbox rivets, flange rivets and strap bolts on the boom, counterweight rivets, claw pins.

**Palette.** Concrete piers; painted grey steel frame (base, cheeks, motor); DarkIron flanges, straps and
gear hubs; Oxide gearbox; Steel bolts and teeth; Copper motor cap; Hazard on counterweight, tip sleeve
and guard; Rubber cables; a machined bright steel on the jaws and hub. The accent (#ff9a3a, 8% toward
brown, worn edges) only on the moving boom, claw yoke and axle gear, plus the lamp.

**Animation.** 16 frames, `Drive: Progress`, `Turns: true`. The boom pitches about the east-west axle from
+1.74 rad (claw pin 1.3 tiles south of centre at y ≈ 0.38) over the top to −1.74 rad (north), eased like
the Sorter. Reach follows L = 0.62 + 0.70·(swing/1.74)²: fully run out at both ends, drawn in over the
top (so the model is only 1.35 tall). The claw hangs level and opens at both ends (|2t−1|³). The gear
turns with the boom; the motor pinion turns −2.6×. Frame 0 (idle) is the claw at the far pick-up.
`Overhang: 1.0`.

**Lights.** Accent status lamp (Glow 2) on the junction box with a 0.4-tile light. No emitters.

**Final stats (North, frame 0):** medL 0.30 · p95L 0.69 · >0.7% 3.7 · localC 0.074 · R-B(dark) +0.032 ·
shadowA 255.
