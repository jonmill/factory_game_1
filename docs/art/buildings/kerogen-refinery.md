# Kerogen Refinery (`kerogen-refinery`) — concept

Combustion age, 3×3, electric (150 kW). Cracks crude kerogen (oil shale) into fuel or polymer resin.

## What it physically does
Crushed shale goes into a hopper on a feed head at the west end and drops into a long **rotary retort**: a
riveted steel drum lying east-west on riding tyres and trunnion rollers, turned by a big girth gear and an
electric motor. Its middle runs through an **electric muffle**: a painted steel housing whose resistance
elements glow orange through grilles on the south face. Vapour leaves from the discharge hood at the east
end, climbs into a tall **fractionating column** (NE) and its overhead line drops into a horizontal
**condenser** (north). Condensed product runs down a trench pipe under the drum to two receiver tanks (SW,
banded in the accent colour). Non-condensable gas goes to a thin **flare stack** (NW) with a pilot flame.
Spent shale falls from the discharge hood down a chute into a skip (SE).

## Silhouette
Long horizontal drum (big form 1) crossed by the boxy muffle (big form 2); protrusions: the tall column
with a railed platform (NE), the thin guyed flare stack (NW), the hopper (W), the discharge chute and
skip (SE). Masses offset: tall at the north-east and north-west corners, low and long across the south.

## Materials
Combustion vocabulary: grey painted steel (column, condenser, feed head), oxide paint (muffle, hoods),
dark iron (hot drum), concrete footings and piers (no slab), steel girders, copper water lines, rubber
cables, yellow/hazard only on the girth gear guard, pinion and motor coupling. Rivets, bolt circles,
flanges, seams.

## Motion and light
16 frames: the drum turns once (a hatch and lifter-bolt rows show it), the pinion six times, motor fan
with it; heater elements pulse twice per loop; the control lamp blinks on an 8-frame beat; the pilot flame
flickers. Lights at the heater windows and at the flare. Emitters: smoke at the flare tip, steam at the
condenser vent, dust at the skip.

## Final design

`KerogenRefineryModel`: 3×3, Height 3.0, 16 frames at 12 fps, Glows + Flicker, Reach 1.4. Not turned.

### Parts by tier
- **Big forms:** the rotary retort drum (dark heat-stained iron, east-west at y 0.62, z 1.95) and the oxide
  muffle housing around its middle; the lagged fractionating column (NE, to 2.75) as the landmark.
- **Attachments:** feed head with an open riveted hopper of crude kerogen, west inlet chute and yellow
  ladder; discharge hood with a hot sight window, vapour off-take pipe to the column, spent-shale chute and
  rust skip; drive pinion, gearbox, motor with fan cowl, hazard guard; column platform with yellow railing,
  two ladders, manways, thermowells, gauge, bottoms draw-off; lagged condenser on concrete saddles with the
  overhead line and copper cooling water; guyed flare stack with knock-out pot and pilot flame; two lagged
  receiver tanks with accent bands, sight glasses and the accent-coloured product rundown line in a trench;
  control cabinet with lamp and conduits.
- **Fasteners:** rivet rows on drum, housings, hopper, skip, column; bolt circles; flanges; seam rings;
  anchor bolts; ~250 parts.
- **Ground:** concrete piers, footings, trench sleepers and an oil stain; no slab, ground shows between.

### Palette
Grey painted steel (0.43), bright aluminium lagging on column/condenser/receivers (0.74, panelled), chequer
plate on the muffle roof, Oxide on muffle/hoods/hopper, DarkIron, Concrete, Copper water lines, Yellow girth
gear/ladders/railing and Hazard guard only on moving or dangerous parts; accent #a07040 on product tanks and
the rundown line.

### Animation, lights, emitters
Drum (with its hatch, lifter bolts and 24-tooth girth gear) turns once per loop; pinion and motor fan six
times; heater elements pulse twice; pilot flame flickers four times; control lamp blinks on an 8-frame beat.
Lights: heater windows (warm, range 1.6), discharge sight window, flare tip, control lamp. Emitters: smoke
at the flare tip, steam at the condenser vent, dust at the skip.

### Final stats
`medL 0.26  p95L 0.57  >0.7% 0.9  localC 0.044  R-B(dark) +0.040`
