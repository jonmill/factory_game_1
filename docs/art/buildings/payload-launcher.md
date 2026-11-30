# Payload Launcher (`payload-launcher`) — stellar age, 3×3

## Concept
An electromagnetic coilgun that throws terraforming payloads (catalyst, hydro cartridges, seed pods) to
another planet. A long barrel of copper coil packs between polished steel containment collars rides a
trunnion yoke on a round slewing turntable, trained to the north-east and elevated about 50°. A capacitor
bank (west) charges from the grid and dumps into the coils in sequence; the shot climbs the barrel as a
violet pulse and leaves the flared muzzle in a flash. Payloads wait in a revolving magazine drum (south-west,
three kinds, two of each) and ride a loading tray up into the breech. A finned radiator with a fan (east)
cools the coils through copper lines; a fire-control desk (south-east) shows the target planet; a tracking
mast with a sensor head and beacon stands at the north-west.

Silhouette: the long inclined barrel leaning diagonally up-right out of the footprint (signature, casts a
long shadow), the three tall capacitor cans with porcelain bushings, the thin tracking mast, the tall
radiator block. Offset masses, the turntable's round form visible under the barrel; footings everywhere,
no slab.

## Parts by tier
- **Big forms:** barrel (in a slewed + elevated group), turntable with yoke.
- **Attachments:** 9 copper coil packs with plasma gaps, 3 containment collars, 4 guide rails, top spine with
  copper bus bars, breech block with hatch, flared slotted muzzle, belly cable loom; 2 trunnion bearings,
  2 yellow elevation rams, 2 slew motors, slew gear teeth; 3 capacitor cans with copper windings and
  porcelain bushing stacks, bus/rubber cables, charge-lamp column, hazard plate, ground strap; radiator with
  15 fins, fan, header tank, valve, gauge, two copper coolant lines; magazine drum with 6 canisters, cap
  frame, loading tray on legs, intake hatch; control desk with screen, vent; grid insulator post; steps with
  handrail; mast with sensor head and beacon.
- **Fasteners:** bolt rings on footings, deck, collars (10 each), bearings, capacitor lids, magazine plinth;
  rivet rows on yoke cheeks, breech, radiator, desk, deck plates; anchor bolts on skids.

## Palette
Custom stellar dark hull `Weathered(0.2, 0.185, 0.165)` with pale wear; a custom polished steel
(`0.84, 0.83, 0.8`, low roughness) on collars, rails, muzzle lip, bearing caps, capacitor lids and the
turntable race; Copper coils/bus/coolant; porcelain bushings; Concrete footings; Yellow only on the moving
elevation rams and stair rail; Hazard on the intake and skid. Accent `#50e0d0` on indicators (spine lamps,
breech lamp, motor lamps, coolant flow rings, charge column, desk screen, mast optic); violet plasma
(`0.7, 0.42, 1`) on the coil gaps and muzzle; canister caps in muted accent / blue / green for the three
payload kinds.

## Animation (16 frames, 10 fps, Time)
- Frames 0–8: capacitor charge column fills; coil gaps warm from dim to mid violet.
- Frames 9–12: bright pulse climbs the coils breech→muzzle; at frame 12 muzzle flash + recoil (barrel slides
  back 0.07 along its axis), recovering over 13–14.
- Payload canister rides the tray into the breech over phase 0–0.42.
- Magazine drum indexes 1/3 turn (smoothstep) over phase 0.8–0.98 (pattern has period 3, so the loop closes).
- Radiator fan: 4 blades, 2 turns per loop. Mast head nods once per loop; beacon blinks twice; desk reticle
  steps round the planet 4 times.
- Frame 0 is the rest pose: coils dim, barrel home, drum aligned.

## Lights / emitters
Violet light travelling with the coil pulse; strong violet light at the muzzle on the flash frames; accent
light at the charge column and (small) at the desk screen; red beacon light. Emitter: Vapor at the muzzle
(2.18, 2.8, 0.35).

## Final stats
`medL 0.22  p95L 0.57  >0.7% 1.0  localC 0.060  R-B(dark) +0.028`
