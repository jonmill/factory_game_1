# Space Elevator (`space-elevator`)

Stellar age, 5×5, electric (2000 kW), accent #f0e0ff. Model: `src/Factory.Game/scripts/Art/Buildings/SpaceElevator.cs`
(`SpaceElevatorModel`, height 6.0, 16 frames at 8 fps, glows, reach 1.6, Vapor puff at the radiator relief stack).

## Concept

The colony's landmark: the ground end of a cable to orbit. The tether rises straight out of an anchor socket
in the middle of the site, a faceted foundation drum wound with copper tensioner coils, with violet plasma
glowing between the turns. Four heavy lattice legs lean in from concrete piers at the corners to a collar
3.7 tiles up, where a copper containment ring with turning plasma segments steadies the line. Climbers ride
up the tether: bone-and-dark passenger capsules with lit windows, carrying settlers, alternating with open
cargo frames stacked with crates. They rise out of the socket's iris, pass through the collar, and leave
off the top of the sprite. Around the base: the settlers' terminal in the south-west, a long hall with lit
windows, skylights, waiting settlers and an enclosed boarding bridge up to the socket. In the east, the power
substation: two glass plasma columns crowned with copper coils, with a copper busbar to the socket. In the
west, the coolant radiator bank with copper lines. In the south-east, cargo staging: crates on a skid beside
a hazard-marked loading rail.

**Not a bigger Orbital Collector.** The collector is an off-centre solid tapered tower with a winch drum
and a ribbon running over a sheave. The elevator has no drum and no tower. Its form is an open, radial
four-legged lattice "A" over a central socket, and a vertical line of climbers. The radial cage is
symmetric because it is the radial core. The annexes (terminal, substation, radiators, cargo) are offset
so the overall mass is not.

**Silhouette.** The big forms are the four-legged cage and the socket drum. Protrusions: the tether and its
climbers rising off the top of the frame, the collar beacons, the substation's coil columns, the radiator
fins, and the terminal's boarding bridge. Everything stands on piers, skids, footings or a ring foundation,
and ground shows inside the cage and between the annexes.

## Parts by tier

- **Big forms:** the four lattice legs (two girder-steel chords, steel zig-zag lacing, bone lower sheaths on
  steel-capped shoes); the octagonal socket drum on a concrete ring with a coil-wound core and an iris cap.
- **Attachments:** two rings of bracing struts and a south cross-brace; a service ladder; the collar (hull
  ring, steel ring, twin copper rings, posts, eight turning plasma and steel segments); beacon stalks; socket
  hatch with lit lintel and vent; coil posts; iris clamps; tether marker lamps; climbers; terminal hall
  (window band, skylights, roof clutter and vent, door and canopy, four settlers and a bag); boarding bridge
  with lit windows and a pillar; substation skid, glass plasma columns, coil crowns, busbar, cable duct and a
  control post with a screen; radiator bank with steel and dark fins, relief stack, copper coolant lines,
  valve and gauge; cargo skid with crates, a status lamp and a hazard strap; loading rail.
- **Fasteners:** pier anchor bolts (16), lacing nodes, leg sheath rivets, strut clamps, collar bolt circle
  (14), socket bolt circles (16 + 12), facet rivet rows, column bolt circles, radiator, terminal, skid and
  substation rivet rows.

## Palette

A custom darker stellar hull (`SpaceElevatorHull`, 0.19 warm grey) for the bodies, and a custom blued-grey
girder steel for the leg chords. The tether is a pale polished composite. `Steel` is used for lacing,
fasteners and rings, `Copper` for the coils and busbars, and `ClearGlass` for the plasma columns. `Hull`
bone is used for leg sheaths, the socket ring, the passenger capsule tops and the terminal roof deck (broken
up by skylights and clutter). `Concrete` piers, `Hazard` on the loading rail. Violet plasma glows
(0.72, 0.45, 1.0) are only on the working core: the socket coils, the collar ring and the substation columns.
The accent #f0e0ff is on indicators only: climber windows, terminal windows and skylights, tether markers,
bridge windows, the hatch lintel, crate lamps and the control screen. Red beacons sit on the collar.

## Animation (16 frames, 8 fps, all loops close)

- Climbers rise two spacings (2 × 2.0 tiles) per loop. Passenger and cargo climbers alternate, so the loop
  closes on the same pattern. They emerge from inside the socket core.
- The collar's plasma segments turn a quarter turn per loop (they have 4-fold symmetry).
- The socket coils and substation columns pulse on a 4-frame beat.
- Terminal windows go dark and light in a pattern that steps every 4 frames and repeats over 16 frames.
- The red collar beacons blink 2 frames in every 8.

## Lights and emitters

Lights at the collar ring, the socket coils, each substation column, the terminal window band, each
passenger climber and (when lit) the beacons. A Vapor puff comes from the radiator relief stack at (0.42, 1.5, 1.95).

## Final stats

medL 0.27, p95L 0.59, >0.7% 1.4, localC 0.046, R-B(dark) +0.041, shadowA 255.

## Tuning pass (2026-11-30)

Removed the violet haze round the core and substation and the white pool under the terminal. The core's plasma
bands are now rings of 18 short segments, and each substation column is a stack of 9 beads. Each piece is under the
0.16-tile size at which a glow part spills its own wide light, so the glow stays at full strength without lighting
the ground around it. The hand-placed lights are now range 0.5, energy 0.4–0.45 (were 1.4/0.9, 1.0/0.6, 0.8/0.6),
and the terminal windows are slightly smaller (0.10 × 0.11) so they stop spilling light. Light layer
(North, mean of 16 frames): area > 0.08 went from 8.3% to 1.8%, and the summed light from 4023 to 1239. Colour stats are unchanged:
medL 0.27, p95L 0.59, >0.7% 1.4, localC 0.046, R-B(dark) +0.041.
