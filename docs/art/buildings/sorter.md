# Sorter Arm (`sorter`): concept

**What it does.** Lifts one item off the machine behind it (south) and sets it down on the machine in
front (north). Salvage age, run by a small salvaged electric motor off the grid (15 kW).

**How the form shows it.** Not a slewing arm: a **rocker boom that swings over the top** in the
north-south plane, like a well sweep. A long painted lattice boom pivots on an iron axle carried by two
riveted A-frame cheeks; a rusted counterweight block sits on its short end. A hanging claw at the long end
stays level as the boom swings (pinned, gravity-hung) and opens at each end of the stroke, closed while it
carries. A salvaged motor drum on the east cheek drives a chain to a big sprocket on the axle.

**Silhouette / protrusions.** Boom (tallest, sweeping), counterweight on its other end, motor drum and
chain on the east, junction box and status lamp on the west. Offset: motor east, cable box west.

**Stands on.** Two timber sleepers across the tile (east-west, so it never covers the neighbours flush
north and south), anchor-bolted, with a small dark iron bed plate between the A-frames.

**Big forms / attachments / fasteners.** Boom + A-frame; motor, chain drive, sprocket, counterweight,
claw, junction box, cable, lamp, re-used lander hull patch on the motor; rivets, anchor bolts, axle nuts,
cross pins.

**Motions.** Boom sweeps over the top (Progress drive, 16 frames); claw opens at both ends; sprocket turns
with the boom and the motor pulley turns 3× faster. **Light.** Accent (#ffe14a) lamp on the junction box.

## Final design

**Parts by tier.**
- *Big forms:* the rocker boom (two worn-yellow flat bars on a dark web plate punched with lightening
  holes, 0.5 tiles to the claw pin, 0.17 behind the hub) and the twin riveted A-frame cheeks carrying the
  axle at y = 0.52.
- *Attachments:* rusted counterweight with a steel strap; level-hanging claw (yoke, polished jaws);
  10-tooth axle sprocket and 6-tooth motor pulley with a chain run; salvaged motor drum (iron, copper
  winding band, lander-hull patch and cover plate) on its own iron skid; west junction box on a post
  with hull face plate, dark-hull lid, status lamp and two rubber cables (to ground, to motor); worn
  steel tread plate on the bed.
- *Fasteners:* anchor bolts on both sleepers, bed-plate rivets, cheek bolts, axle nuts, cross pins
  through the boom, counterweight rivets, motor rivets.

**Palette.** Timber sleepers; DarkIron bed, cheek heads and web; Iron legs and motor; Rust counterweight
and junction box; Copper band; Hull/HullDark scavenged panels; Steel pins and bolts; a polished light
steel (`SorterBright`) on the parts that rub (jaws, hub caps, sprocket teeth, tread). The accent
(#ffe14a, muted 6% toward brown, weathered with bright worn edges) only on the moving boom, plus the lamp.

**Animation.** 16 frames, `Drive: Progress`, `Turns: true`. The boom pitches about the east-west axle
from +2.15 rad (claw over the south edge, 0.42 tiles from centre, near belt height) through vertical to
−2.15 rad (north), with a light ease (t − 0.45·sin(2πt)/2π) so the sweep is even but not mechanical.
The claw counter-rotates to hang level and opens at both ends (|2t−1|³), closed while carrying. The
sprocket turns with the boom; the motor pulley turns 3× as fast. Frame 0 (idle) is the claw at pick-up.
Height 1.25, `Overhang: 0.15`.

**Lights.** Accent status lamp (Glow 2) on the junction box with a small 0.4-tile light. No emitters.

**Final stats (North, frame 0):** medL 0.31 · p95L 0.65 · >0.7% 0.5 · localC 0.076 · R-B(dark) +0.035 ·
shadowA 255. The bright-pixel share sits just under the 1% target: the model is mostly a thin yellow
boom whose saturated paint tops out near L 0.68; pushing it further would need large bright panels.
