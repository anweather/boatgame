# Ideas

The game in one line: **explore a small island, build a boat, sail a long
crossing to a new island, and chart it.** Then build a better boat and go
further.

Valheim's mood (dawn mist, a storm building, a fire on the beach, friends
together), but the main verbs are *build, sail, read the sea, chart*, not fight.

## The loop

1. **Home island.** Small and safe. Gather wood, resin, fibre and food. Climb
   the peak and see the next island as a smudge on the horizon.
2. **Build.** A boat from what you have. Its materials and its shape decide
   what it can do (see "Boats").
3. **Cross.** A long voyage, several in-game days. Stops along the way: a
   sandbar, a lone rock with fresh water, a reef you can only cross at the
   right depth. Fog banks, currents, a storm on its way.
4. **Chart.** The new island is blank until you map it. The chart you make
   is an item, and it can be wrong.
5. **Return, or push on.** A good chart of the route makes the next crossing
   safer. The next island is further, and needs a better boat.

Progression is **boats and charts**, not levels.

## No chance (D2)

Nothing is rolled. The sea, the weather and the hazards are fixed by the map
and the world's seed (the same idea as the 5e game's weather, its D10). The
player doesn't know them yet. Every danger shows a **sign** first:

| Danger | Sign |
|---|---|
| Reef | White water breaking, paler water, the swell steepening |
| Storm | High cloud thickening, a long swell arriving before the wind |
| Land ahead | Birds, a cloud standing still over it, floating weed |
| Current | Weed and foam lines, your boat drifting off its heading |
| Shallows | Water colour, the swell slowing and growing |

So a second crossing is easier because *you* got better (you read signs, you
own the chart), not because you were lucky.

## The water

The water is the core, so it gets the most thought. Four layers:

1. **The open sea: one function, used twice.** The sea's height at a point
   and a time, a sum of Gerstner waves (sine-shaped waves with sharpened
   crests) sized by the wind and how much open water the wind has crossed. The
   shader draws it and the CPU samples it for buoyancy, with the same maths, so
   boats float on the water you see. The 5e game's `Ocean.cs` already does this
   (`WaveOffset` matches the shader). Later: an FFT ocean for the visuals, with
   the CPU keeping a cheap matching low-detail version.
   **It runs on a shared clock** (the network's time, not each machine's), so
   every player sees the same wave under the same boat (D3).
2. **Local disturbance.** A small ripple simulation following the camera:
   hulls, oars, splashes and things thrown in push into it, giving bow waves,
   wakes and rings. This is what makes the water feel alive up close.
3. **Flow.** Currents and wind as direction fields over the map. They move
   you, make sea lanes, and are what you learn to read. (The 5e game has
   `WaterCurrents`: rivers and surf.)
4. **Surface.** Scrolling detail normals, foam on steep crests, in wakes and
   along shores, colour by depth (turquoise over sand, black over the deep),
   light through the crests. The 5e shader already grows the swell over
   shallows and breaks it on beaches.

### Buoyancy and drag

**Per-triangle hull model** (Jacques Kerner, "Water interaction model for
boats in video games", Gamasutra 2015). Each submerged triangle of a
simplified hull mesh gets:

- hydrostatic pressure (buoyancy, which also rights or tips the boat);
- viscous drag along the surface;
- pressure drag against its face as it moves;
- slamming when it hits a wave.

Its big win: **the hull's shape does the work**, so boat styles come out of
the model instead of hand-tuned numbers. A keel resists sideways slip (so you
can sail upwind); a flat bottom is fast but skids and slams; a narrow hull is
quick but tippy.

**The sail:** lift and drag from the wind the boat feels while moving, against
the keel's sideways resistance. One setting runs from forgiving to realistic.

**Water in the boat is real mass.** Waves over the side and leaks put water
in the hull. It sloshes, moves the centre of gravity, slows you, and in the
end swamps you. You bail it out. One mechanic, and a bad boat *feels* bad.

Small floating things (crates, driftwood, a dropped oar) can use the 5e
game's simpler `PhysicsProp` buoyancy.

## Boats

| Boat | Good at | Bad at |
|---|---|---|
| Log raft | Easy to build, can't sink | Slow, awash, can't sail upwind |
| Coracle | Rivers, crossing reefs, one person | Spins, can't go to sea |
| Dugout canoe | Fast, light, paddles well | Tippy, little cargo |
| Outrigger | Stable and fast | Lashed joints work loose in storms |
| Clinker longship (overlapping planks) | Seaworthy, cargo, oars and sail | Hard to build, needs crew, deep keel |
| Catamaran | Very stable, very fast | Late, hard to build |

What a boat is made of matters: wood type, how it's lashed, how well it's
sealed with pitch from pine resin, the sail cloth. A rushed seal leaks; a
weak mast fails in a gale. **Nothing breaks at random**: a part fails when the
sea asks more than it can take, and the boat tells you first (creaks, water
seeping in, the mast working).

Boat stats (paper first, then the model): speed at each angle to the wind,
draft (how deep the hull sits), stability, hold (water it can take before
swamping), hull strength, cargo, crew, leeway (sideways drift).

## Risk

Ways a crossing goes wrong, all from the sea meeting the boat:

- **Swamped:** more water in than you can bail.
- **Capsized:** a gale or a breaking wave beyond the boat's stability.
- **Holed:** a reef deeper than the water, a rock.
- **Rig failure:** a gale beyond the mast or lashings.
- **Supplies:** food and fresh water run out on a long crossing.
- **Lost:** fog or night with no chart and no stars.

Losing a boat shouldn't end the game. Like a Valheim death, you wash up on
the nearest shore with what you wore, and the wreck (and its cargo) is
somewhere to go back for.

## Charting

Mapping is a main goal, not a menu.

- **You draw the chart.** From a peak, take compass bearings to landmarks;
  two bearings cross to fix a place. Sailing along a coast traces it in.
- **Out of sight of land** you estimate your position from heading, speed and
  time, and the error grows (dead reckoning). The current you didn't notice
  pushes you off. Stars at night, a known landmark by day, correct it.
- **Charts are items.** You can copy them, give them to a friend, and they can
  be wrong. A route charted well ("the gap in the reef is two hexes north of
  the lone rock") is real progress.
- **Islands are new places to chart**, each with its own shape, signs and
  dangers.

## Multiplayer

Co-op, 1 to about 6 friends, one of them hosting. Built on what the 5e game
already has (D1): Netcode for GameObjects 2.x, Unity Relay with a join code,
Vivox voice.

- **The host runs each boat's physics**; each player runs their own body
  (the 5e game's MULTIPLAYER §7 pattern).
- **The sea is computed, not sent.** Every machine computes the same waves
  from the shared clock; the weather is a function of the seed and the time.
  Only the boat's position and rotation travel.
- **Walking on a moving deck** is the hard part: each player moves relative
  to the boat, not the world, or the crew slides off and jitters online. It
  gets its own early test.
- **Crew jobs:** steer, trim the sail, bail, keep lookout from the bow,
  navigate with the chart. Proximity voice makes "reef ahead!" a real call.

## Shipping

From day one: the 5e game's Velopack updater (installed copies update
themselves from GitHub Releases), the release steps and the build stamp
(version and commit shown in the menu). Friends always play the newest build.

## Open questions

- How realistic should sailing be by default (and does the setting change
  what's possible, or only how hard it is)?
- Any magic at all? (Gust of Wind in a sail is a nod to the 5e game.)
- How long is the first crossing in real minutes? (Guess: 20 to 40.)
- Do islands come from the seed, or are they hand made?
- Does the world have one fixed set of islands for everyone, or one per save?
