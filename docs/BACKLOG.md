# Backlog (2026-11-15)

What is still missing, measured against the game in `README.md` and
`docs/IDEAS.md`, and put in the order that gets to a demo soonest. The
handoff (`docs/HANDOFF.md`) says where the work stands day to day; this says
what to do next and why.

## Where we are

The game is a loop: **home village, build, cross, chart, return** (IDEAS,
"The loop"). After two days, one fifth of it is built, and that fifth is
strong:

- **Built:** the crossing's world. A sea that follows the weather, weather
  from pressure systems, a sky with real clouds, a day and a night, islands
  from the seed, birds, three hulls and a raft that sail by their physics,
  two hands aboard, breaking a mast and lashing boats. It runs at 264 to 486
  frames a second at 1440p.
- **Not built:** every other step of the loop. You cannot leave the boat.
  There is nothing to find, nothing to bring home, no village, no chart, no
  second player, and no way to start, save or quit the game.
- **Not tested:** almost all of it is a first pass that has only been
  judged in still pictures. The three paper prototypes (P1 sailing, P2 the
  crossing, P3 charting) have not been played, and no one has sat down and
  played the sailing test for an hour and written it up.

## The demo to aim for

**One crossing, there and back, for two friends, in about 40 minutes.**

You start on the home island with a raft. A sign (birds, the cloud that
stands over land) says where the next island is. You cross: weather comes
through, night falls. You land, find the one thing the village is short of
and a verse of the song, carry them aboard and sail home. The village turns
what you brought into a part, and the raft becomes a better boat.

That is every step of the loop once, at its smallest. Each item in "Now"
below is one piece of it.

## Now: the loop, at its smallest

(2026-11-15: the game now begins wrecked, with a raft to build and the
village's smoke to sail to: D16. The numbered items below are what comes
after arriving.)

In order. Each is small enough to build and judge in a day or two.

1. **Play what there is, and write it down.** An hour in the build
   (`docs/playtests/`). Most of this backlog's order should bend to what
   that hour finds. The sound has never been heard by anyone.
2. **Go ashore.** Built, a first pass (2026-11-15, `Sailor`): Space at
   the boat's edge steps over the side; you swim with your head above the
   water, wade, walk the island, and climb back aboard by taking hold of a
   boat you look at. A stone anchor keeps the boat there (built, a first pass).
   Still to do: getting tired in the water; tying up to the dock. Diving and a body seen looking down
   are in too, a first pass.
3. **Something to find and carry.** One thing lying on the far island
   (flax, say) that a hand picks up, carries and stows aboard as cargo with
   weight. One verse stone to find (D8).
4. **A home worth coming back to.** (Its look is built, a first pass:
   huts, a fire at night and a dock on the home island. Nobody lives
   there and nothing happens there yet.) The smallest village (D6): a store, one
   villager, one job that turns the thing you brought into a part over
   time. Per the project's own rule, P5 (the village on paper) should
   answer "does coming home pull you back out" before much is built.
5. **A better boat from it.** The part goes onto the boat by hand (U2 step
   3) and changes how it sails: woven cloth for a bigger sail is the
   simplest, and the physics already makes that felt.
6. **Finding your way without a readout.** The pole star, the sun, birds
   and the land cloud exist. Missing: a way to hold a heading (a mark on
   the deck, a shadow), and the first chart, even if it is only a board you
   scratch a bearing on. P3 on paper comes first: is charting fun as a goal?
7. **Losing is not the end.** A swamped or holed boat washes you up on the
   nearest shore; the wreck stays where it sank. Mending a holed hull with
   your hands.
8. **Two players on one deck** (U1 step 4). **Built, a first pass
   (2026-11-15):** host or join from the debug panel, the host runs the
   boats, a joiner can steer, row, trim and bail, each sees the other's
   body. Proven with two copies on one machine (`tools/net.sh`). Still to
   do: play it with a second person on a second machine, with
   microphones (join codes and voices run between two copies on one
   machine, with a recording for a voice; no one has heard it, or tried
   the speaking horn by ear). Original note: Netcode, Relay and voice from
   the 5e game (D1). Walking on a moving deck online is the biggest
   technical risk in the whole game and has had no test. It is listed late
   only because items 2 to 5 give two players something to do; if co-op is
   what the demo is for, start it in parallel now.
9. **A game around the test.** A start screen, continue, quit, a few
   settings (resolution, sound), a save of the world's clock and what you
   carry, and the updater so friends always have the newest build.

## Alongside: looks and performance

These keep the two pillars honest while the loop is built. None blocks the
demo.

- **Signs that replaced words.** The screen has no text now, so these need
  a look or a sound of their own: mast and beam strain before they break, a
  holed hull, a stalled or luffing sail, what a handle does before you take
  it.
- **The player has no body.** Two arms and nothing else; a second player
  needs to see a person.
- **The sea's leftovers:** crests that break and tumble, surf that runs up
  a beach, swell arriving from a far storm, the sea itself as a field (D12).
- **The sky's leftovers:** fog and low stratus (IDEAS lists fog as a
  danger), a better storm anvil, cloud lighting, planets and meteors (D15).
- **Under the water** (built, a first pass: the water's colour and the
  sun's shafts, bubbles, schools of fish and the packs that hunt them):
  a living reef (coral, sea fans, sea grass, weed and boulders, and the
  small fish that keep to the coral, and tunnels under the reef: built, a
  first pass). Still: real caves (in a cliff, branching, with air in
  them), which need ground that is more than a height map; things
  that live on the bed itself (urchins, clams, a turtle), fish worth
  diving for, hunters that catch, and the reef's cost measured from a
  boat right over it.
- **Islands:** bushes, rocks and paths, palms that sway, fresh water, a
  beach you want to land on.
- **Rigging:** ropes that are ropes, shading in the sail's folds, an anchor.
- **Performance on the real target.** Every number so far is from an RTX
  4080 Super. Run the benchmark on an RTX 4070 class card and on one weak
  machine, and add quality settings. The four-boat scene has not been
  measured since the hulls moved to a job.

## Later: after the demo

- **The village in depth:** jobs and priorities, research from discovery,
  villagers arriving at fixed moments.
- **Better boats (U3):** pitch, keel timber, clinker planks, the lateen;
  taking a boat apart; the longship and a crew to row it.
- **Charting in depth:** bearings from a peak, dead reckoning and its
  error, charts as items that can be copied and can be wrong.
- **The crossing's dangers:** food and water, currents, tides over a reef,
  seasons, fog banks, the rogue wave.
- **The song:** verses that point the way, the special island, the myth
  islands (Cyclops, Sirens, Scylla and Charybdis). The whirlpool is shelved.
- **More life:** whales, weed lines as a sign, birds that fish where the
  schools are.

## Questions only you can answer

These change the order above.

1. **Who is the demo for?** Friends playing together (then multiplayer
   moves to the top) or one person seeing the idea (then it can wait).
2. **Start in the village, or washed up alone with a raft to build?**
   (IDEAS, open question.) It decides whether item 4 or item 2 comes first.
3. **Paper prototypes: play them or skip them?** `CLAUDE.md` says paper
   first, but U1 ran ahead. P3 (charting) and P5 (the village) guard the
   two biggest unbuilt parts.
4. **How long is a crossing?** A raft takes an hour and a half for 6 km, and
   a day is 48 minutes, so every crossing has a night in it. Shorter seas, a
   faster starting boat, or is that the game?
