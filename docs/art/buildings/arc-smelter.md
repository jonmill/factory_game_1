# Arc Smelter (`arc-smelter`) — combustion age, 2×2

## Concept
A small tilting electric arc furnace. Grid power comes up out of the ground into a grey-green furnace
transformer (north-east), climbs its three porcelain bushings, and swings over on heavy flexible cables to
three copper-clad electrode arms that ride columns in a mast on the east side. The arms hold three graphite
electrodes down through the refractory roof of a round oxide-painted shell; the arc lives under the roof and
shows as hot light round each electrode port and through the slag door. Molten metal leaves by a tapping
spout on the south-east into a ladle on a rail car; fumes leave by a duct off the roof's fourth hole that
elbows north-west into a cyclone on legs. The shell sits on two curved rockers on concrete footings (it tilts
to tap), so it stands on the ground, not a slab.

Silhouette: round shell with a domed roof, three tall electrodes and their parallel arms (the signature),
the fume duct elbow and cyclone stack (north-west), the mast block with rail and beacon (east), the ladle and
spout (south-east). Offset masses; no centred symmetry.

## Parts by tier
- **Big forms:** furnace shell + roof; mast/transformer block.
- **Attachments:** 3 electrodes, 3 arms with bus tubes and clamps, 3 columns + yellow hydraulic rams,
  6 flexible cables, transformer with radiator fins, 3 bushings, lid fan, grid cable gland, fume duct + cyclone
  + dust bin, slag door, tap spout, ladle car on rails, control desk (gauges, lamps, breaker handle), cooling
  water feed/return with handwheel, mast ladder and guard rail, beacon, lifting lugs.
- **Fasteners:** bolt rings on shell bands and roof ring, rivets on arms/mast/transformer/door/ladle,
  anchor bolts on footings and mast pedestal, roof ribs, flanges on every pipe.

## Palette
Oxide (shell), weathered steel panels with steel cooling rings, darkened refractory roof with a pale cast
centre delta, grey-green electrical gear paint (custom Weathered), graphite (custom Weathered), Copper
(arms, clamps, port collars), Concrete footings, Hazard plates, Yellow only on hydraulic rams and the breaker
handle, teal-grey paint on the water pipes. Accent `#ff9040` on the control desk lamps (plus a green "on").

## Animation (16 frames, 14 fps)
- Electrode arms/columns/electrodes regulate up and down, 2 strokes per loop, each phase-offset.
- Arc brightness at each port flickers on a 5× beat (quantised energies); slag door glow follows.
- Transformer fan: 4 blades, one turn per loop.
- Pour stream swells 4× per loop; mast beacon blinks every 4 frames; desk lamps step on a 6× beat.
- Frame 0 is the rest pose (all sines start at their offsets; nothing out of place).

## Lights / emitters
Lights at the slag door, over the ladle and a weak one above the roof ports. Emitters: Sparks at the
electrode ports, Steam at the cyclone exhaust. `Glows: true`, `Flicker: true`, `Reach: 1.5`.

## Final stats
`arc-smelter  medL 0.27  p95L 0.57  >0.7% 1.2  localC 0.063  R-B(dark) +0.042`
