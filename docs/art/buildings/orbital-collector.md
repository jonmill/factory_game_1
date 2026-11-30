# Orbital Collector (`orbital-collector`)

Clean age, 3×3, electric (800 kW), accent #e0b070. Model: `src/Factory.Game/scripts/Art/Buildings/OrbitalCollector.cs`
(`OrbitalCollectorModel`, height 3.5, 16 frames at 8 fps, glows, Vapor puff at the dewar relief stack).

## Concept

The ground anchor of a skyhook. A dark composite tether ribbon rises off the top of the sprite toward the
gas giant Vesper (helium-3) or the Shards (osmiridium). A heavy winch drum in the west reels it: the ribbon
leaves the drum through a level-wind guide, runs up over a turning sheave on top of a tapered composite
tether tower in the north-east and out through a glowing guide ring into the sky. Payload rides down into
the tower's receiving base; from there an insulated transfer line (accent-lit collars) runs to a frosted bone
cryo dewar (helium-3, south-east) and a chute drops ore into a hopper bin (osmiridium, south): the two output
slots. A control cabinet with a tilted screen and a power post sit south of the winch; a tracking dish on a
mast in the south-west follows the orbital end.

**Silhouette.** Two big forms on opposite corners: the long horizontal drum on its housing (west) and the
tall tapered tower with its sky ribbon (north-east), joined by the diagonal ribbon span. Protrusions: the
ribbon into the sky, the radiator wing east of the tower, the dish mast (south-west), the dewar's relief stack.
No other building has a horizontal spool or a line going off the top of the frame. Everything stands on
skids, splayed legs or small concrete footings; ground shows between the units.

## Parts by tier

- **Big forms:** chamfered `HullDark` winch housing on two skids with bone edge trims; exposed drum wound
  with ribbon (7 wrap rings); octagonal tapered `HullDark` tower with a bone upper sleeve.
- **Attachments:** drum flanges, A-frame end bearings, motor with cooling rings and accent lamp, level-wind
  screw and carriage, service hatch, vent, roof clutter, ground cable duct to the tower; tower legs and
  braces, receiving base with lit hatch, bone bands, climb rungs, radiator wing (south-facing fin panel,
  copper coolant pipe), sheave fork and sheave, guide ring, beacon; cryo dewar on three legs (frost band,
  bone dome, steel hoops, fill-level indicator, relief stack, valve, gauge), transfer line; ore bin on four
  legs with heaped ore, stencil plate and lamp, chute from the tower; control cabinet (screen, vent, clutter),
  power post with insulator and cables; dish mast.
- **Fasteners:** skid and footing bolts, housing rivet rows, flange bolt ring (12), motor bolt circle,
  tower band bolt circles, leg base bolts, radiator rivets, bin rivets, cabinet rivets, mast base bolts.

## Palette

`HullDark` bodies (dark warm composite), `Hull` bone trims, sleeve, dewar dome and bin; custom dark ribbon
composite; custom frosted bone for the cryo band; custom blue-sheened ore; `Steel` fasteners and hoops;
`Concrete` footings; `Copper` coolant and valve; `Rubber` cables; `Hazard` index mark on the drum flange.
Accent #e0b070 only on indicators: guide ring, motor lamp, level-wind carriage, transfer-line collars, dewar
fill level, bin lamp, base hatch, screen, dish tip, sky-line markers.

## Animation (16 frames, 8 fps, all loops close)

- Drum turns one full revolution per loop (hazard index mark on the flange shows it).
- Sheave turns half a revolution (4 spokes).
- Marker collars climb the sky line by one spacing per loop; beads run down the drum span by one spacing.
- Level-wind carriage traverses the drum once (sine).
- Dish sweeps ±0.6 rad (sine).
- Red beacon blinks 2 frames in every 8; dewar fill indicator steps up 4 levels; screen pulses on a 4-frame beat.

## Lights and emitters

Lights at the tether guide ring, dewar indicator, control screen and (when lit) the beacon. Vapor puff at the
dewar relief stack (2.42, 1.12, 2.02).

## Final stats

medL 0.25, p95L 0.59, >0.7% 1.4, localC 0.056, R-B(dark) +0.024, shadowA 255.
