# Planetary Logistics Station (`logistics-station`)

Clean age, 3×3, height 2.5, 16 frames at 8 fps, accent #40d0a0. Code: `src/Factory.Game/scripts/Art/Buildings/LogisticsStation.cs`.

## Concept
A drone port. A sealed cargo store (the 30 slots / 500 items) stands on steel I-beam skids; a round landing
deck is raised on a column and struts over its north-east corner, where a cargo drone lifts off and settles.
An open cargo lift carries crates from the store's roof hatch up to a bridge onto the deck; parked drones charge
in cradles on the roof; a lattice sensor mast with a turning scanner and a red beacon tracks the fleet.
Items come and go through two belt-stub loading ports on the south face. Power enters by a junction box on the east.

## Silhouette
Low chamfered store (south-west) + raised round deck (north-east) + tall sensor mast (north-west) + lift
shaft between them; radiator fins on the west, belt stubs on the south, approach-light pole on the deck rim.

## Parts by tier
- Big forms: cargo store (HullDark core, bone Hull wall band, dark roof cap); landing deck on its column.
- Attachments: two loading ports (shutters, belt stubs, crate), control panel, slot-status lamp strip, radiator fin
  bank, east vent and replaced panel, roof bone plates, cargo hatch, three charging cradles (two with parked drones),
  roof vent and clutter, cable looms, lift shaft with head motor and bridge, deck struts, railing, hazard chevrons,
  approach-light pole, lattice mast with equipment box, scanner array, whip antenna and beacon, power junction box.
- Fasteners: rivet rows on skids, ribs, roof cap and plates, bolt circles on deck, cradles and footings.

## Palette
HullDark / Hull / DarkIron / Steel / Concrete footings; Copper charger studs and coolant pipe; Rubber belts and
cables; Hazard only on deck chevrons and the junction box; Yellow railing; accent glow on lamps only; red beacon.

## Animation (16 frames, loops closed)
- Drone on the deck lifts 0.78 tiles and settles (sin² ease, once per loop), yawing slightly; rotors 6 turns.
- Cargo lift platform rises from roof hatch to deck and back once per loop (cosine ease); head lamp lit while up.
- Scanner array turns once per loop.
- Pad chase lights: two lit, two laps per loop; approach lamp pulses with it.
- Beacon blinks every 4th frame; charging lamps 2-on/2-off; empty-port lamp blinks every 8; status strip twinkles.

## Lights / emitters
`k.Light` over the pad (accent, range 1.1) and at the beacon when lit. Dust puff under the drone's downwash.

## Final stats
`logistics-station  medL 0.27  p95L 0.58  >0.7% 1.4  localC 0.053  R-B(dark) +0.042  shadowA 255`
