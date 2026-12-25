# Ideas

The game in one line: **explore a small island, build a boat, sail a long
crossing to a new island, and chart it.** Then build a better boat and go
further.

Valheim's mood (dawn mist, a storm building, a fire on the beach, friends
together), but the main verbs are *build, sail, read the sea, chart*, not fight.

## The loop

1. **Home village.** Small and safe. The villagers work at their jobs and
   turn what you brought back into rope, pitch, cloth and food (D6). Climb
   the peak and see the next island as a smudge on the horizon.
2. **Build.** A boat from what the village has made. Its materials and its
   shape decide what it can do (see "Boats").
3. **Cross.** A long voyage, several in-game days. Stops along the way: a
   sandbar, a lone rock with fresh water, a reef you can only cross at the
   right depth. Fog banks, currents, a storm on its way.
4. **Chart.** The new island is blank until you map it. The chart you make
   is an item, and it can be wrong.
5. **Return, or push on.** Bring home what the island has, and its verse of
   the song. A good chart of the route makes the next crossing safer. The
   next island is further, and needs a better boat.

Progression is **boats, charts, the village and the song**, not levels.
**No combat** (D5): dangers are read, avoided, outwitted or escaped.

## Why we sail: the song (D8)

The elders sing of an island no one has seen in generations. The song's
**verses** are scattered, one to an island: carved on a stone, remembered by a
hermit, the prize for getting past a myth island. Each describes warning signs
and landmarks ("where the morning star sets between two sisters, the water
turns green and birds carry fish"). One verse is vague; several together point
the way. At home the elder sings what you've found, and the crew argues over
what it means at the fire.

What waits there is a new home for everyone (the user, 2026-12-22): a great
storm ruins the village, and the crew carries its people to the island in the
big ship.

The song and its verses come from the seed (D2). More songs can lead to
other goals later: a lost wreck, a whale's road, the edge of the map.

## The village (D6)

You belong to a village; you don't build a camp alone.

- **Jobs, not tasks.** Assign villagers to jobs (weaver, resin tapper,
  smoker, shipwright's hand) and set a few priorities ("sail cloth first").
  They take from the **storehouse** and work while you're at sea. No queues, no
  micromanaging.
- **Coming home is a reward.** The storehouse has changed, the loom is working,
  and the village shows what it's short of ("the loom is idle: no flax"),
  which is the next voyage's purpose.
- **Research from discovery.** A new material opens a branch of the tech
  tree, and a villager spends time working it out:
  - **Hull:** lashed logs, sewn planks, clinker planks, a keel timber.
  - **Rig:** mat sail, woven flax, square sail, then a **lateen** that points
    higher into the wind (the square sail can't trim closer than 38°, so it
    changes how a boat sails, not just a number).
  - **Navigation:** the lead line, star lore, a sunstone for cloudy days.
  - **Village:** smokehouse, rain cistern, a signal fire to steer home by at
    night.
- **New villagers arrive at fixed moments** (an island found, a verse
  brought home), never by chance.
- **Survival is for the sea:** food and water matter on a long crossing,
  not at home.

## Controls: two hands (D7)

Move, look, jump, a **left hand** and a **right hand** (triggers, or the mouse
buttons), and perhaps one button to point and call. A hand grabs what you look
at, and what it holds decides what the controls do: an oar strokes, the tiller
steers, the rope that sets the sail's angle hauls in hand over hand, a bucket
scoops and throws, the lead line runs out and comes back. Jobs on a boat are
just what you're holding. The feel is the physical, context-driven hands of
The Big Walk (the idea, nothing copied).

## No chance (D2)

Nothing is rolled. The sea, the weather and the hazards are fixed by the map
and the world's seed (the same idea as the 5e game's weather, its D10). The
player doesn't know them yet. Every danger shows a **warning sign** first:

| Danger | Warning sign |
|---|---|
| Reef | White water breaking, paler water, the swell steepening |
| Storm | High cloud thickening, a long swell arriving before the wind |
| Land ahead | Birds, a cloud standing still over it, floating weed |
| Current | Weed and foam lines, your boat drifting off its heading |
| Shallows | Water colour, the swell slowing and growing |

So a second crossing is easier because *you* got better (you read the warning
signs, you own the chart), not because you were lucky.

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
end fills the boat. You bail it out. One mechanic, and a bad boat *feels* bad.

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
how deep the boat sits (draft), stability, hold (water it can take before
it is full of water), hull strength, cargo, crew, sideways drift (leeway).

## Risk

Ways a crossing goes wrong, all from the sea meeting the boat:

- **Full of water** (swamped): more water in than you can bail.
- **Flipped over** (capsized): a gale or a breaking wave beyond the boat's
  stability.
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
- **Islands are new places to chart**, each with its own shape, warning
  signs and dangers.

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
- **Crew jobs:** steer, trim the sail, row, bail, keep lookout from the
  masthead, sound with the lead line, navigate with the chart, fish on a
  long crossing. One player can sail in calm water; a storm needs everyone,
  and a big boat needs a crew. Proximity voice makes "reef ahead!" a real
  call. Falling overboard is its own moment: swim, a thrown rope, the boat
  coming about.

## More ideas (brainstorm, 2026-11-14)

Not decided; kept so we don't lose them.

**Time, all on a fixed schedule (D2):**
- **Night:** stars to navigate by; reefs hard to see, so anchor or risk it;
  glowing plankton lights wakes and breaking water (a warning sign only at
  night); the village's signal fire to steer home by.
- **Tides:** a reef gap the longship can cross only near high water, a
  sandbar that dries at low tide, sea caves open at low water. Works with
  how deep a boat sits.
- **Seasons:** the trade wind turns, winter brings gales, so there's a
  sailing season. "Get the resin home before the winter gales."

**Hazards and their warning signs:**

| Hazard | Warning sign | Way past |
|---|---|---|
| Whirlpool | Spinning foam, a roar, birds circling | Slack water only: time it |
| Sharks | A fin; they follow blood, fish aboard and swimmers | A danger to anyone overboard; dump the catch |
| Whales | Spouts | Don't cut across them; follow them to new water |
| Waterspout | A dark, flat cloud base | Give it room |
| Kelp | Calm, dark patches | Fouls the oars: sail round |
| Surf on a beach | Lines of breaking waves | Wait for a lull, row in hard |
| Fog | Cold air, a still sea | Steer by sound: surf, birds, a horn |
| Rogue wave | Swells crossing and building | Fixed by the waves, so it can be read |

**Myth islands, as puzzles and escapes (D5):** the Odyssey is a voyage and
out of copyright.
- **Cyclops:** sneak his giant sheep's wool (the best sail cloth), escape
  his boulders (you see him wind up).
- **Sirens:** the song drags the helm toward the rocks and garbles voice
  chat, so the crew steers by gesture, or ties one player to the mast and
  ignores them.
- **Aeolus's bag of winds:** one strong wind, used once; open it early and
  you're blown back.
- **Scylla and Charybdis:** rocks (lose cargo) or the whirlpool (wait for the
  tide).
- **Lotus-eaters:** a player who eats falls asleep and must be carried
  aboard.
- From elsewhere: St Brendan's island that is a sleeping whale; Hy-Brasil,
  which shows itself once every seven years on a fixed date; Maui fishing up
  islands; Ægir's nine daughters as nine kinds of wave.
- Pick one main source for the tone (Odyssey, or Polynesian), or our own
  myths in that style, so it doesn't feel like a theme park.

- **Robbing a trade ship (#1703, the user, 2026-12-23: not now):** only with consequences worth playing: who hears of it, which quay turns you
  away, what is owed and how it is made good.

## Shipping

From day one: the 5e game's Velopack updater (installed copies update
themselves from GitHub Releases), the release steps and the build stamp
(version and commit shown in the menu). Friends always play the newest build.

## Open questions

- Does the village keep working between sessions?
- One mythology for the tone, a mix, or our own?
- A short survival opening (wash up, make a raft, find the village), or
  start in the village?

- How realistic should sailing be by default (and does the setting change
  what's possible, or only how hard it is)?
- Any magic at all? (Gust of Wind in a sail is a nod to the 5e game.)
- How long is the first crossing in real minutes? (Guess: 20 to 40.)
- Do islands come from the seed, or are they hand made?
- Does the world have one fixed set of islands for everyone, or one per save?
