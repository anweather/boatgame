# The raft made a home (#1656)

A crew spends its first ten hours on the raft, and nothing on her says whose she is. Here she grows by eight steps, each earned, each with its
place; the sea grows on her too. Drawn without Unity on the kit bench, in five rounds. Behind `-raft-made`, off.

**In play, with two people aboard (2026-12-23):** [in-play/](in-play/README.md): noon, a low sun, and the night by her lamp.

**See first, from the bench:** [bow-aft-noon.jpg](bow-aft-noon.jpg) (a friend at the helm, everything aboard), [night-off.jpg](night-off.jpg) (by her own lamp),
[steps.jpg](steps.jpg) (how she grows, from one place).

## Her eight steps

The words are the game's data: `RaftSteps.All`, with what each step must leave free.

| | Step | How it is got | What it is for |
|---|---|---|---|
| 1 | a woven mat and a first box | the mat for the crew's first job; the box from the wreck's beach | what is in the box needs no lashing; the mat, nothing |
| 2 | the cargo rack | the village's stall, 60 bronze | 420 kg and not 150 |
| 3 | the shelter and its water cask | the stall, 90 bronze and six flax | hops of 14 km and not 8; rain kept off |
| 4 | a lamp on a pole | lent by the old woman at home who counts who is out, the first dark evening ashore there; or from the first people reached elsewhere after dark | the deck lit; she is seen at night |
| 5 | a line of drying fish | the crew's own catch | split fish keeps a week, fresh fish 90 minutes |
| 6 | the painted sail | two pots of dye from a city | friends know her from afar |
| 7 | the carved post at her bow | from a carver, at the third visit | none, honestly |
| 8 | small things people gave | one from each of nine cities, one from a friend | none, but the feathers that show the wind |

Steps 2 and 3 take their numbers and prices from `RaftThings` on `feature/1655-raft-to-ship`. Every other way of earning, and the uses of 1, 4, 5
and 6, are **proposals**: no rule for them is built.

**Where things stand.** Rack on her starboard quarter, shelter on her port quarter, both on legs, so the sheets run under them. The middle, 1.4 m
wide, stays clear. Box and cask stand either side forward of the oars. Lamp and fish hang astern, over the helm's head. The helm loses 7% of
the sea's edge within 60 degrees of ahead, to posts.

## What the sea does to her

All in `RaftSea`, with nothing left to chance. A day is the game's, 20 minutes.

- **Weed** from day 2, up to about half a metre; **barnacles** from day 6. Two days ashore kill both. They do not slow her.
- **Fish** in her shade: one after a day, one more every three days, nine at most; none in water under 4 m or in a storm.
- **Her logs** are dark as high as the sea wets them. **Her mat** wears through in 15 days.
- **A storm takes only what is loose, and warns first.** The logs darken to their crowns; each sea wets the mat; what is loose slides a hand's
  breadth and knocks; a later sea 16 cm over its foot takes it. What is lashed is never taken. On the rack a thing stands 34 cm higher.

## The pictures

| | noon | low sun | other |
|---|---|---|---|
| from the steering oar | [noon](helm-noon.jpg) | [low](helm-low.jpg) | [a wave over her deck](wave-over.jpg) |
| in the shelter | | | [rain](shelter-rain.jpg) |
| from the bow, aft | [noon](bow-aft-noon.jpg) | [low](bow-aft-low.jpg) | [by her lamp](night.jpg) |
| swimming beside her | [noon](swim-noon.jpg) | [low](swim-low.jpg) | |
| under her | [noon](under-noon.jpg) | | |
| from 40 m | | [evening](evening-40m.jpg) | |
| whole | [noon](whole-noon.jpg) | [low](whole-low.jpg), [her bow](whole-dawn-bow.jpg), [the post](bow-post-low.jpg) | [night](night-off.jpg), [the wave from the side](wave-over-side.jpg) |

## The rounds

1. **All of it, rough.** The sail hid the whole raft from the bow; cloth was grey and dead; people's arms hung loose; mat glared; 26,000 triangles.
2. **Big shapes.** Cloth lets light through, the roof got its fringe, weed hangs in strands. The whale's tail on the sail read as a frowning face
   from 40 m, so the pictures use a sun over a wave.
3. **The deck.** Sail bellied backwards when braced to port; mended. Heavy sacks moved off the helm's elbow. Shafts of light under water.
4. **What must stay free, by test.** A rack leg stood in a sheet, the box touched the other, and the tall carved post stood in the sail.
5. **The post again.** The foot of the sail sweeps the whole bow as it fills, so nothing taller than 0.42 m can stand there. The post became a low
   bird with its neck stretched out ahead, and is better for it.

## What is held by test

`core/Tests.Boats/RaftMadeTests.cs`: the raft's design, oars, helm, beams and anchor's place to the number; nothing in a handle, an oar's stroke, the
tiller, a sheet or the sail (ten trims, three fills, and aback); room to row, to steer, to walk and for the logs' bay; the helm's sight; each step
inside the room it says it takes; the sea's rules; under 25,000 triangles (23,900 as pictured, 24,500 at most seen).

## Seen in play on the Mac, 2026-12-23

`-raft-made` (with `-people` for the crew). `node tools/measure/boats/raft-made.mjs <folder>` takes all of it again: each step from one
place, then all of her by noon, low sun and night, from the helm, the bow, the water, under her, 40 and 60 m off, and in a gale.

- **She reads at every step,** and from 40 m. From the helm the rack and the shelter's post stand at the edges of the view, not in it. The
  tiller, both oars and the sheets are taken as before.
- **Her weight:** 28,430 triangles aboard. Her logs and lashings are the lighter ones of `RaftMade.Logs`, in place of the game's own.
- **The lamp lights the deck** from dusk to dawn (`RaftLamp`), and its glow is seen from 60 m.
- **The mark is in the cloth:** `RaftMark` draws the strokes once, the sail's shader soaks them in, so the paint bends, glows against the sun and
  is seen through as the cloth is.
- **No sea comes over her deck.** In 17 and 26 m/s of wind she rode every wave; the sea came to 10 cm under her logs' tops at most. So what `RaftSea`
  says of a wet mat and things sliding would not happen in the game's sea as it is.
- **A mast that breaks** (it did, in the 17 m/s) falls forward over the starboard bow, clear of the rack, the shelter and the lamp.

## What is weak

- Under water she is the plainest: dark logs, simple fish. The fish and the weed do not move.
- Close to, posts and ropes show their few sides, and the mat is flat.
- With the sail across, a friend at the bow cannot see the helm. That is so today.
- The shelter is 0.66 m wide: room for one to sit, barely to lie.
- Every step is shown at once: nothing is earned yet, or kept in the save.

## What is left to do

1. Join steps 2 and 3 to `RaftThings` once that branch is in, and keep the rest in the save.
2. The shelter's shade from rain (inside `RaftSteps.HutIn` to `HutOut`), and the blind a hand to let it down.
3. Drive `RaftSea` from the game's sea and the days afloat. Let the fish be the game's own.
4. Decide whether rack and shelter stop feet. They are only drawn; the clear middle and both sides forward of the oars are where one climbs aboard.
5. The switch has no line in `tools/work/prototypes.txt`: #1656 is a task to build, not an experiment. The curator makes one if this is to be kept
   as a prototype.

## For the user to decide

- **Is a raft this full still a raft?** The rack and the shelter change her outline most.
- **The post lies low,** not tall. A tall one would need the sail's foot raised, which changes how she looks and sails.
- **Weed costs no speed.** It could, and scraping her on a beach would then be a job; that would change how she sails, so it was left.

## Pictures again

`node tools/kit-bench/raft.mjs docs/design/studies/raft-made/views.json out/ helm-noon [--fine 1]`: about 10 s a picture, 5 for a draft.
