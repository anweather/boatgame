# Where the work stands, and what comes first

Written by the curator on Thursday 24 December 2026, for the next session; brought up to date the same day at 17:45. **The pace, in the user's words at 17:35: "We don't need to full stop. We just need to go back to business as usual without extreme parallelism."** So the PC's builder and the Mac's builder work on, each down its own list, without asking before each piece; a cloud worker or two when a piece that needs no Unity is ready; no fleets. The allowance that began on 24 December has to last to about the 31st.

## The direction since 24 December, 22:20

The user, after the evening of play: **"start focusing on some more performance issues and defects, and slow down on the content in the game a little bit."** So: `play-notes-2026-12-24.md` (ten notes, frames in `play-notes/`) comes first, then speed; the evening's round and what is finished still go through; no new places, islands or systems are begun. The three cities wait: only what is joined stays joined.

## Running now (24 December, 22:30)

- **PC, one builder:** the clouds: black boxes that grow, snow, stripes, hopping (`bugfix/broken-clouds`, from develop), on the user's own card. After it: the hole in a small island and its seams, then a build for the user with what is mended.
- **Mac:** the evening's round from `batch/evening-2026-12-25`: the PC's builder of that branch is done with it (three small red tools' tests mended, the last pushed 22:25); the rest of the plain gate, the kept build, times, golden pictures, `develop`. Then `stack/after-the-evening` (be3053098, READY, pictures judged yes).
- **Cloud, two workers (22:20):** brief 449, the faults plain code can mend (`bugfix/the-first-evening`, from develop); brief 450, plants at a middle distance (`look/plants-from-afar`).
- **`stack/three-cities-in-the-game` 0c8fc5464 is READY and waits** (section 4) until the user asks for cities again or the faults are through.
- **25 December, 00:50:** 450 is READY (b41e4902e): shore, home and bushes from above judged yes, thickets at 70 m no. Brief 451 mends them on the same branch and then takes the hole in a small island (`bugfix/hole-in-a-small-island`), so the PC does not. The PC's cloud mends are pushed (8f060e176) and being looked at in the real game.
- **25 December, 00:55:** 449 is READY (0c9e535b6): nine faults, not seen in Unity; joins `bugfix/broken-clouds` without a clash. The PC joins both when the clouds are done, looks at the eight places its message names, and makes the user's next build. Brief 452 goes on from it (`bugfix/the-village-by-night`).
- **25 December, 01:50:** `bugfix/broken-clouds` d6d06bd56: boxes, flares, grain and stripes judged yes. Sent back for three things: the far storm has lost its foot and shows dark streaks, the sea from above is flat grey, and the switch to the light clouds (made by itself, for good, on the user's RTX 4080 at 4K) is to cost picture size first and to last one session only. Then a fresh PC builder joins it with `bugfix/the-first-evening` (no clash) and makes the user's build. **For the Mac:** `batch/evening-2026-12-25` clashes with broken-clouds in SkyCommon.hlsl and StormsAfar.cs, with the-first-evening in TalkRound.cs. The user sleeps; work goes on at the usual pace.
- **25 December, 02:50:** 452 is READY (dd32e83ba on `bugfix/the-village-by-night`, which holds the-first-evening): people lie in their beds, asleep is seen, one ducks, gulls flap, the shadow has a neck, palms without spider's legs (yes), islands' clouds by size. No clash with broken-clouds. `look/plants-from-afar` fef610482: thickets judged **yes**; stands on `stack/after-the-evening`, so it goes to the Mac behind that. 451 is on the hole. Brief 453 (`bugfix/hands-one-can-see`): blankets, pointing, the mat, the current.
- **25 December, 03:10:** 451 is READY (5484b0516, `bugfix/hole-in-a-small-island`): the hole judged **yes**; ground was missing on 80 of 80 islands with cliffs looked at, now none. Into the user's build; with broken-clouds and the village it clashes only in `tools/crossing/cannot.txt` (keep both), with the evening's round in seven files. Brief 454 (`look/three-ways-to-speak`): a page to choose from.
- **25 December, 03:15:** `bugfix/broken-clouds` 8660a5f01 READY, judged **yes** (base and rain back, streaks gone; the sea from above was always grey, a look for later). A fresh PC builder joins it with the village and the hole on `batch/the-users-faults`, looks at everything in the real game and makes `unity/Builds/play-mended`.
- **25 December, 03:30:** 453 is READY (b35930da7, `bugfix/hands-one-can-see`), judged **yes**, goes into the user's build. The Mac's round (b320d2d8c) is held by a slower second start (23 s for 10) and the surf at whole size; the curator's word on the horizon list and the golden views is given. Brief 455 (`bugfix/the-shore-and-the-far-hills`) begun. Still untaken from the notes: sound dropouts, the near village and the islands' homes empty at night, canoes moved by waves, a meteor's mark on land, a sign that the great wave's charm is coming.
- **25 December, 03:50:** 454 is READY (40a7ed400): the page "Three ways to hear people talk" is online, private (slug 421b4e8b-a805-409e-be58-192648e788ae); **the user chooses**; its worker and the curator would take 4 (overheard), with 3 as a setting. Nothing goes into the game before that. Brief 456 (`bugfix/sound-nights-and-boats`) begun: sound dropouts, the other villages by night, canoes and the great wave, the charm's sign.
- **25 December, 05:30:** 456 is READY (e422edd4d, `bugfix/sound-nights-and-boats`), read by the curator, not seen or heard in Unity: a crate or log no longer cuts the surf off, all villages sleep at night, the great wave runs up the beach and carries the canoes, the charm answers at once. Joins the PC's batch before the user's build (clash only in cannot.txt). The Mac's second start is mended (12 s); two unexplained numbers and the surf hold the round. No new cloud brief is begun beside 455.
- **25 December, 05:50:** 455 is READY (21af179ad, `bugfix/the-shore-and-the-far-hills`): wash, Valley beach, blue sea from above judged **yes**; home's far shape is less blocky but not the same island as from near. Joins the PC's batch if the build has not begun. Brief 457 (`bugfix/home-from-afar`): the far shape agrees with the near one, and the grid of light on the shallow bed from 40 m.
- **25 December, 07:45:** 457 is READY (30ae7262c, `bugfix/home-from-afar`), judged **yes** at full size: home's far shape agrees with the near one in three lights (mean 1.5 to 3.2 apart, was 5.8 to 21.3), no grid of light on the bed from above. Not in the user's build of this morning; next round. Left: other high islands' cliffs and shore trees with the sun on them. The Mac: storm haze and the run's number accepted, surf 60 ms (was 64), now its kept build. Issue #1757 (night sea lighter than its sky). Brief 458 (`bugfix/always-red`): the tests every worker steps round.
- **25 December, 08:30:** the user's build is ready: `unity/Builds/play-mended` on the PC, from `batch/the-users-faults` (files 1, 3 and 4 started and seen; 2 loads, not seen). The user has been told. Not in it: 455 and 457. The PC now joins 457 (holds 455) to the batch, and once the nightly is through makes one build for the open looks and the frame times; its READY is named to the Mac then. In 0.0.14 time never passed for one alone: a dinosaur was always believed to hunt; mended.
- **25 December, 09:00:** the PC's builder is done with the play folder and has joined 457 (batch at 731c12054); it waits for the nightly, then: one build in a folder of its own, the open looks, frame times against 0.0.14 (**none measured yet**), READY, then the Mac is told. Six pictures judged: the village by night, the hand, the shed and the wave are good; brief 459 (`bugfix/seen-in-the-built-game`) for fire that burns white, blankets like tents, the wave blinking out, a meal on a bed, clouds wider than islands.
- **25 December, 09:40:** the PC was restarted (a driver held 8 GB; now 19 GB free); the nightly's last part ended with it. The PC's builder goes on with its build, looks and frame times. The Mac's evening round (9629c5bcf) may go into develop: the sail on near-palm-sunset is accepted as a known noisy line; then `perf/the-beach` (surf 60 for 54 ms, beach-down 45 for 37, beach walk 29.6 for 23.2). Cloud: 458 and 459 at work.
- **25 December, 10:15:** the first Windows build with 457 drew **no far island at all** (an exception nearly every frame); mended in f58f6c703 on `batch/the-users-faults`. `bugfix/home-from-afar`, `bugfix/always-red` (458) and `bugfix/seen-in-the-built-game` (459) lack that commit: never build or join them without it; they go into the batch, not the other way round. `play-mended` is older and not touched by it.
- **25 December, 10:25:** the evening's round is in `develop` (aa2fe8cd9). 458 is READY (edbad2f48), **yes**: the 467 rocks were good and the test wrong; the 15 village tests had found a real fault (a second world begun in one sitting could be built by the first one's plan), mended. Brief 460 (`batch/faults-on-develop`): joins the PC's batch, 458 and develop, so the Mac gets it without clashes; then the reef's cost. SettlementMeshesKeptTests (7) still red, 459 looks. The Mac: `perf/the-beach`.
- **Next for a free cloud worker (the user, 25 December):** issue #1759, a bench page of a dozen good rocks turned, scaled and sunk into the ground beside today's lumps; pictures and cost, no Unity. After 459 or 460 is through, not beside both.
- **25 December, 11:20:** 459 is READY (817e6ca8d, `bugfix/seen-in-the-built-game`), **yes** on the benches: faces by the fire, blankets (still a little high), one great wave, the meal off the bed, small islands' clouds no wider than the island. For Unity's eye: the wave's white is one stretched sheet, and small islands' clouds are smooth eggs with straight cut edges on the bench. Not yet in a batch. Brief 461: `bugfix/kept-shapes` (seven tests, a house with corners that are no number), then `look/one-good-rock` (#1759, the user's). 460 has joined the batch with develop (61cd63289) and tests on. The PC times frames.
- **25 December, about noon:** `batch/the-users-faults` is READY (3cf8ff28d), looked at in the real game: as fast as 0.0.14 at 3840x2160 but for the village by night (0.5 ms on the main thread). The bed without its grid of dots and the shallows **yes**; the Valley beach's wash in one piece **yes**, but its waterline and the edge of sand to grass are long straight corners (to do). **Still wrong:** a flat tan band in the sea off home's beach at 9:00 (in play-mended too), home's mountain like glass from 2 to 1.4 km (da9c1e6bf half mends it, not seen). `bugfix/kept-shapes` a56c3b0e8 READY (461's first half). **The user's word on islands' clouds:** small islands get none; with the PC builder on `bugfix/no-cloud-over-small-islands`, after it the tan band.
- **25 December, 12:00, the user asks:** a film of flying fast through our world beside the dragon-flight clip (with the PC builder, after the islands' clouds, before the tan band; `unity/Builds/film-flying/`), and ideas for sea and islands: rock spires, a sand bank with striped water, an ice cave (two issues, `asked-by-the-user`). **The next free cloud worker takes the page of the sand bank and the spires.**
- **25 December, 12:50:** 461 READY: `bugfix/kept-shapes` a56c3b0e8 and `look/one-good-rock` 3173c3978, page shown to the user: the broken rocks beat the round lumps on slope, hill and cliff's foot (**yes** as a look), the small cliff of nothing but rock **no** (great flat blocks); dearer to draw, not timed on a card: that before any Unity work, and the user's word. `bugfix/no-cloud-over-small-islands` fd01d98c1 done (the cream ovals were the shore signs' cards): islands with a cloud about 250 -> 67 a world, but the raft's longest spell with nothing to steer by over 80 km goes 10 -> 31 min; **the user's word needed on another sign**. The Mac's `perf/the-beach` 245bef64b done (looking down 44.2 -> 37.5, surf 60.8 -> 57.3); it goes into develop, then `stack/after-the-evening` with `look/plants-from-afar`, the faults batch when 460 is READY. Brief 462: the sand bank and the spires (#1760).
- **The user's next build** = `bugfix/broken-clouds` + `bugfix/the-village-by-night` (+ the hole if READY by then). Next brief after that for a cloud worker: three ways of showing speech on one web page, for the user to choose.
- `look/1745-true-to-size` is in `stack/after-the-evening`, behind `-true-size`, off.

## 0. Read first

`CLAUDE.md`; this page; `docs/work/handover-three-cities.md` (branch stack/three-cities-in-the-game) and `docs/work/three-cities-seen-on-the-pc.md` (branch pc/three-cities-walk) before anything about the cities; the Mac's own handoff `docs/work/HANDOFF-mac.md` (in develop) before anything about the evening's round; `docs/play/before-you-press-release.md` before anything about the release. The curator's memory holds the user's standing wishes and every page's address.

The game: a co-op sailing game in Unity for the user and their friends; the user decides what it is, this curator keeps the backlog, judges looks at full size and briefs Opus builders on the PC, the Mac and in the cloud.

## 1. The friends' version 0.0.14: no public release for now

**The user, 24 December, evening: "as long as I have a build I can use tonight then we are good. Don't need to public release."** So nothing is tagged or uploaded, and nobody asks for it again; the user says when. Step 7 is done all the same: `release/0.0.14` is on `main` (b8ebdf612) and the rehearsal's checks pass on `unity/Builds/Windows` (195c33c6c), which must stay as it is until then. Punchy matters again only when it goes public. What follows is as it stood before.


- Built from 195c33c6c on 24 December, checked on Windows and on the Mac; `develop` holds it whole since 13:46. The build lies in the PC's clone, `unity/Builds/release-0.0.14-build`; the user's play folder is `unity/Builds/play-0.0.14` (three start files).
- What the user does: `docs/play/before-you-press-release.md`. Open: the yes after ten minutes of play, and "Punchy" (written permission for this game, and the name in the credits).
- **"Merge it" from the user** means step 7 of `docs/play/next-release-steps.md`: the PC merges `release/0.0.14` into `main`, rehearses with `release.mjs alpha --dry-run`; then **only the user** runs `node tools/make/release.mjs alpha`. That word comes before every other work.

**From the PC's final report (15:48), for whoever does step 7:**
- **The Editor's own tests on Windows: done, 24 December, 18:02:** all 72 classes, long ones too, passed on 195c33c6c, whose code is `release/0.0.14`'s to the file. Not to be run again at "merge it".
- Green: setup, start, uninstall, update, a save from 0.0.13, a friend's saves closed in every way, the first day, two friends by code with voices, five of seven two-player runs. The two red ones (joining, leave) are red only by the pennant's measure. Three planned kinds (chart, handback, skips) and the Debug page's jumps were not tried. The 24 golden views were looked at, not compared with the approved set.
- Two tests were loosened that morning (the calf 11 m, the long neck's head 1.7 m).
- What a friend may notice: rows of light dots on rock at a low sun far from home (mended since, not in 0.0.14), clouds beside a high sun plain white with cut edges, 23 s for the first start after setup, single long frames under heavy load.
- On the PC 0.0.14 takes 3.3 to 4.3 ms a picture where 0.0.13 took 2.4 to 3.8 (2560x1440, two thirds of the size, and low detail).

## 2. In the Mac's test: the evening's round, 52 pieces, not green yet

`develop` is 24a59c3b5 since 15:03: the friends' version and the sky by the newer compiler for good. At two thirds of the picture's size (what a weak machine draws) all twelve places on the Mac are as quick as 0.0.13 or quicker, for the first time (storm near 37.7 ms for 40.0). At full size the deck, the village and the dock by night are still slower; nobody has looked for why.

The round: `batch/mac-2026-12-24-evening` (969ca40c6 or later) = `stack/1224-evening` with `stack/1224-after` in it. It compiles, the Editor's 57 classes pass, body and hands, twelve places without a crash; of nine red plain tests **two are left**. What the Mac saw and asks: `docs/research/looks/the-evening/README.md` on that branch.

**The curator's three answers (24 December, 15:52):**
1. **The 15 moved views: approved.** The high cloud in torn wisps and the nights with a moon on the water are meant and better. Take the golden pictures anew.
2. **The Evening Door's hanging shelf** (`TheEveningDoorStandsAndItsStonesLie`): not by the patch. `look/1660-every-cliff-in-flows` takes the arch's stubs down to the sea's floor and has baked the rock anew: merge that branch (3e9b5eb81 or later) into the round and the test with it; if it is still red then, the bake drops hanging pieces over 500 m3 as it drops smaller ones.
3. **Rain under the roof:** the patch (`rain-under-the-roof.patch`): a nudge may not take a sheltering person out from under the roof.
Two horizon views over their limits (hz-2000-storm, the sea by a storm at 20:00; under-3m, a flat block on the line under water): look at both at full size; the first may be the moon and then gets a limit of its own, the second is a fault to mend. `under-10m` may leave the list of known ones.

Then seven small red tests of the tools, and the timed part of the gate on a build by the older compiler (some 45 minutes on the Mac).
Owed by the newer compiler in develop: the dock by night takes 60 ms for 48 at full size on the Mac (32 for 31 at two thirds); HANDOFF-mac.md says how to look for it.
Accepted already: the scripted run's new number (a raft's fins are pushed by the sea asked once); two midnights of the horizon are known to be noisy.

## 3. Finished and judged yes, for the round after that, in this order

| Branch | Commit | What it is |
|---|---|---|
| look/1660-every-cliff-in-flows | 3e9b5eb81 or later | all high islands' cliffs in six kinds of rock (the sixth is geode: crystals in a dark crust), the high Evening Door; on for everybody, rock.bin baked. Open: three small see-through slits right of the Door's arch (#1754); pink lines on the geode's ledges, if the curator's note there is not carried out |
| bugfix/far-from-the-middle | 7ffcb8f32 | no rows of light dots on far rock at a low sun; what else breaks far from the world's middle |
| look/1745-true-to-size | 08a711783 | birds and trees true to size; the closed roof of leaves on forest islands; home keeps its wood |
| feature/after-the-rain | 66c4907a0 | a high island runs with water after a storm (off, `-after-the-rain`) |
| look/clouds-by-a-high-sun | a5c059967 | grey hearts beside a high sun; three commits together. Open: their outline still looks cut out |
| feature/fire-in-a-pot | be047e038 | the village's fire crosses the sea in a pot (off, `-fire-in-a-pot`); five questions for the user in docs/design/studies/fire-in-a-pot/README.md, the third first: is holding both arms out a pleasure or a cramp |
| chore/the-pcs-quick-run | fd154b360 | the PC's scripted run kept anew, for the reason the Mac's was (one asking of the sea) |
| feature/a-paper-table | aed78ab55 | two paper games on a table in the browser (tools and docs only) |
| feature/the-wind-round-a-shower | c3f060e83 | **not taken**: nobody could learn the sign (#1722); keep its page |
| perf/a-storm-near, the clouds that do not wait | db7d32e08, 1a44a3ede | the Mac knows them; judge anew after the newer compiler |

## 4. The three cities (200,000 lines, behind switches)

- **stack/three-cities-in-the-game**: the keeper's last READY of the day is **3b8661569** (14:57; 56ef9a3b5 adds a word), lint without errors; its page `docs/work/handover-three-cities.md` says what is in, what is not, and the order for `develop`. Judged yes and **still to be merged into it**: bugfix/a-thousand-visitors a77fc7084 (seven tests), perf/shade-of-the-people eb74f6000 (people's shade, the raft left on the black river, towns let go), feature/held-fast 81e7a4bee (whoever is wedged is set back after ten seconds of trying), what pc/three-cities-walk has beyond f6360524d, and feature/whoever-is-there-decides (twelve files clash, a merge of its own).
- **pc/three-cities-walk**: 1d8e19674, with `docs/work/three-cities-seen-on-the-pc.md` (how a round is made in 3 to 4 minutes, what is mended, what is open; read it before touching Unity). The PC's mends: the city above the clouds 42 km farther north (the sun sets before the deck), nine grains a square, lamps that light, the cloud's living grey, no dots, falls that end fairly.
- **The user can stand in it**: `unity/Builds/play-the-cities/`, "Stand in the city above the clouds". Listen to what they say first, and ask whether anything trembles up there. The film is in `unity/Builds/play-the-cities/film/`.
- **The world must move with the crew** before anybody sails 100 km: a place is a 32-bit number, at 40 km everything steps by 0.4 cm, at 120 by 0.8, and walking or a rope in the hand may tremble (docs/research/far-from-the-middle/README.md on bugfix/far-from-the-middle; `World.ShiftTo` does it for one scene already). Ask the user whether the city above the clouds, at 38 km, trembles.
- **Before it goes to develop** (issue #1735): the raised counts brought down (#1752, the table is in the handover); the rule that keeps new kinds of island 60 km apart and out of home's sight (`KindsApart`, done) learns of a city's own isle; ten minutes with two copies (docs/work/two-friends-in-the-cities.md, part 3); the golden views at home unchanged; the start at home as fast as before.
- **The cave and the deep** (#1736, #1737). The cave's ten eyes were looked at once in Unity on 24 December at 15:13, untouched: streets, homes, hung rows and the lamp tower are already the page. Five faults, worst first: from the ledge (the first sight!) all is black; some people shine green and white in facets; a white slab by the lamp house; the market's shaft of light is a third of the page's; the yards round the lamps are faint. Sheets: `unity/Builds/three-cities/eyes/small/cave-1.jpg`, `cave-2.jpg` in the PC's clone. The deep has not been seen at all. Their eyes: `node tools/make/three-cities.mjs eyes cave|sea`.
- Left by the reviews of 24 December, by name: goods and bells of a town's stalls are each player's own; the rope's three days, the threads and the chair's day are in no save (a choice: a deed for ever or a day's); nobody answers a friend in the city above the clouds while the host has not been there; small dark dashes on rock the sun grazes; the sun's disc stands before the pillar in the cloud; pits off the ways in the crown (feature/held-fast frees whoever is caught, everywhere).

## 5. New kinds of island (behind switches of their own)

Finished, with a page: an island cut in two, a land on a stem, pools. Finished: spires with a nest one climbs to, the table mountain. First round, yes: a ring of rock with one gap (feature/an-island-with-one-gap f6889fbff) and a meadow that ends in the air (feature/an-island-that-ends-in-the-air ba0c637f8); the curator's points for the next round lie on both branches. All eight shapes: docs/design/studies/islands-one-knows/README.md; the user may pick others by number.

## 6. Pages the user has (all private but one)

"Three cities" leads to everything: https://claude.ai/artifact/9uUqEnvXtqKV1sDsuKk2wd (built from places.json). **"Where we are going"** is the board the user asked for on 24 December (six goals, seven lanes, fifty cards, a replay): https://claude.ai/artifact/Ntb6LpB41vvNkkR3XyBCo8; they were asked whether to keep it up once a day. The chart "From idea to game", the burn-down, the experiments board, the paper games: slugs in the curator's memory. **The walking page is public.**

## 7. Questions for the user, one at a time, when it fits

1. Punchy (above). 2. How tonight's walk in the city felt; what is missing. 3. The three cities at some 50 km instead of 100: twice as many crews arrive (66/36/33 of 120 against 30/14/12). 4. The wing once a world, or as often as one likes? 5. The diving bell from one's own ship or at the reef? 6. The pot (section 3). 7. A name for the great mountain. Never reveal the river's end, the chair's end or what happens with the rope.

## 8. How to work this week

One builder on the PC and one on the Mac, Opus, each with a short brief that points at an issue or at this page and with the next piece already named; a cloud worker or two beside them, no more. Seeing without Unity stays the cheap way (benches, pages). The one narrow door is Unity: spend the week's capacity on getting sections 2 to 4 through it, not on new things, unless the user asks for one.

## 9. The user's words of these days that the code does not say

- 0.0.14 has everything new on for everybody; it goes out when the start is fast and weak machines are no slower than with 0.0.13; only the user releases.
- The three cities stand far out, places flexible, "we may decide that they move in later", each on an island of its own for now.
- The first day waits until the raft is under way (in 0.0.14). An old lamp lies at the abandoned camp for the raft, and with it moonless nights are as dark as their sky for everybody (in the evening's round).
- `terms.txt` lies beside the game; nobody under 13 plays online.
- Plain words, short; one question at a time; no builder time on phone controls; raft and ship only; no chimes in any sound.

## 10. Traps that cost time, and what to do instead

- **A look is wrong in Unity:** ask the running game (one kind of caster off at a time, one number at a time) before anybody guesses. Rows of dots were three wrong guesses and one right reading.
- **Far from home** a shader's place in the world is too coarse: ask with the thing's own place (`docs/research/far-from-the-middle/README.md`, "The rule for the next shader").
- **The newer compiler** builds fast and does not draw everything faster: for good only with the sky (Mac); on Windows never in a release (`build.mjs --direct3d12` puts it in and takes it out).
- **A maker in the cloud that has ended reads no note:** ask list_runs, and start a successor whose brief points at the note.
- **The PC is shared:** `desktop-lock.txt`, and no window within ten minutes of the user's last touch.
- A new page opens itself in the browser on the PC: minimise it after some six seconds. A page with outside guests is refused once: check it for private things, send it again.

## 11. Loose ends

- Tasks filed today: #1751 (the world moves with the crew), #1752 (the count limits), #1753 (a friend goes ahead into a city), #1754 (three holes in the Door), #1755 (three faults of light).
- The curator's tools and the pages' sources lie in the research clone, `.cache/curator/` (not in git): note.py writes one file onto any branch; unpack.sh, webtest.mjs and wt/line2.sh test a page on the PC's card; burn/, board/, cities/, flowpage/ build four of the pages.
- Asked and not answered: whether to refresh the board "Where we are going" once a day (until the user says no: once a day, it is cheap); the speed of 0.0.14 (asked three times on 24 December; the numbers are good now); the other islands of the eight.
- **On the PC, may go once the user says yes** (some tens of gigabytes; look first): unity\Builds\three-cities, three-cities-last-build and dawn; the clones boatgame-w-dev and boatgame-w-seen; %LOCALAPPDATA%\Temp\pcnext; the branches pick/next-release, pick/first-minutes, pick/far-runs, old/trial-story, chore/1647-numbers-on-the-pc. Two removals a safety check refused: unity\Builds\saves\prof1\*, and in "The game this morning" one .bat and two logs. Never the user's saves, play-0.0.14, play-the-cities or release-0.0.14-build.
- On the PC's screen stood a Windows Security question about files Microsoft Defender would send to Microsoft: the user's alone.
- A daily cloud task counts the backlog at 07:45 ("Backlog growth"). All jobs of the curator's own session end with it.
