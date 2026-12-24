# A night at sea one wants to be in (#1632, brief 345)

**Not ready: `-dark-nights` stays off the list `-all-new` turns on.** Four strangers in two rounds (agents, not people) were asked if they would go on for an hour. All four said no.
They agree on what works and on what does not, and one choice would mend most of it:

![the choice](first-crossing-with-a-lamp.jpg)

**For the user: may the first raft have a lamp?** Today the old woman lends hers the first evening ashore at home, so the first crossing, made in the dark, has none. The camp somebody left on the first island could hold one. It is not built.
Right is that crossing with a lamp. No stranger has seen the right one.

## What is there now, behind `-dark-nights`

| | |
|---|---|
| ![the deck](deck.jpg) | At the steering oar: by the lamp, and half a minute after it is out |

1. **The lamp on the pole.** It lights deck, ropes, hands, faces and the sail from below, by the square of the distance, in one cone from under its cap. It swings as she rolls, and its light goes with it. The water round the logs turns green.
   It takes the stars from whoever looks into it and few from whoever steers.
2. **Without it, the eye used to the dark:** in half a minute the deck's edges, a hand, the sail and broken water are told apart, with no colour, under a clear sky as under cloud. A flame near takes it away.
3. **Lights to steer by:** below.
4. **The sail tucked up** at its middle (`look/1709-ten-more-mends`, merged in up to `fd8dcca0e` at the curator's note): one sees home's light under it.

Rounds: [1](rounds/1.jpg), [2](rounds/2.jpg), [3](rounds/3.jpg). The twelve pictures, before beside after: [pictures/](pictures/).

## Is it true to life?

- **What is seen, yes.** A clear moonless night gives 0.0002 lux from the stars alone and about 0.002 with the sky's own glow ([illuminance](https://en.wikipedia.org/wiki/Orders_of_magnitude_(illuminance)), [the US parks' night sky pages](https://www.nps.gov/subjects/nightskies/how-light-works.htm)).
  A pale thing in that is by my sum some hundred times brighter than the least a rested eye can see.
- **No colour, yes:** only the eye's rods work there, and they see none.
- **Half a minute, no.** It takes half an hour or more ([Webvision](https://www.ncbi.nlm.nih.gov/books/NBK11525/)). Half a minute is the game's, as it was for cloud.
- **A flame takes it away, yes,** in seconds.

## Something to aim at

| | In the game before | Now, with `-dark-nights` |
|---|---|---|
| Home's fire | to 2.7 km, about one pixel; its own woods hide it from the south, the way one comes | to 5.8 km, as large as a bright star; still hidden from the south |
| **The great lamp over home's flame tree** | hung there, its light not seen from afar | the light to steer by, over the woods, to 5.8 km |
| The near village's fire | nothing from afar | as home's, from when the island is raised (3.2 km) |
| A friend's lamp | its glow under a pixel past some 300 m | a point to about 3 km; behind the swell it goes and [comes again](rounds/dips.jpg) |
| A great city | its lamps and windows are drawn from afar | not touched, not looked at here; no glow on the haze |
| A reef's white | its blue glow 150 m off; two strangers of an earlier study did not take it for surf | not touched |
| The lamp with a lid | on its own branch, to about 3 km | not joined; it and this one work out their distances each by itself (`LampSeen`, `LampLight`) |
| The star that stays | there, 15 degrees up in the north, over home when one sails back; an old one tells of it | not touched |

Missing and cheap: a glow on the haze over a great city, and a lamp for the high island, which has none ([18](pictures/18-open-sea-by-night.jpg)).

**The sea:** the moon's road, the wake's cold light and the stars in the water were there. A swell's back against the sky was looked for and not found: the far sea is drawn nearly flat. Only a light's dipping shows the swell.

## The strangers

Told nothing, the twelve pictures in order. The first two saw round 3; then came the tucked sail, the brighter dark deck and a torch in 37 (11 to them); then two others.

- **Works for all four:** steer for the orange light. The last one: "'steer for the orange light' is understood without a word". The lamplit deck: "This is how night should look." The village by the red tree.
- **Too dark for all four:** the first crossing without a lamp (10), and the wood at night (21).
- **Would you go on?** No, no, no, no: 10 to 20 minutes. "If nights looked like 06 [the lamplit deck] and the destinations like 05 [the village], probably yes."
- **Not the night's fault, said by most:** nothing happens in the pictures; the friend stares like a dummy; purple dusks with one speck of land.
- **Faults they saw:** a gap at the friend's shoulder; a straight seam in the glowing surf (8), still there after the merge; bright green squares, a flat fall and a flat stream in the wood; a green band on the horizon (20).

## What it costs

- **By count, not by time: no machine with a graphics card was here.** One light and one shadow map (one face) for the nearest lamp; a few small meshes.
- **The sea:** 70 sums a pixel more on 12,188, no texture read more, only within 60 m of a burning lamp. It is a variant of its own (`SEA_ALL_STARS_LAMP`), so there is one more to build; with no lamp the shader is the one it was.
- **Low detail:** the light without a shadow, and nothing in the water.
- **The greying** is a variant of the last screen pass, drawn only on a night with no moon. **Switch off:** none of it is compiled in or made.

## Proved, and not

- All 68 assemblies and the two shaders touched compile as Unity compiles them. The tests of the lamp, the eye, the seas between and the sea's variants pass; the lint ends "no errors". The whole core was not run.
- **Nothing was seen in Unity.** To look at first: the lamp's shadows on the deck; whether the light flickers as she rolls; a hitch the first time a lamp is lit (the new sea variant); the friend's point at 1 km; home's lamp from the south.
- **The wood's ground takes no torchlight on the bench** (21), so a torch only blinded there; the gorge's shaders do not read the fires' light. Not mended.
- The lamp and home's light in the pictures are the bench's, by the game's own numbers read from its files. Home's lamp stands where I reckoned the tree to be, within some tens of metres.
- "Before" is that study's night with fewer stars; "after" has the many stars the game has. 37 before had no torch.

## Again

`node docs/design/studies/first-three-hours/draw.mjs <folder> --only 10,18,32 --night-at-sea --hours <hours.json>` with `BENCH_MOON_START=4.5`; the hours are printed by `NightsCounted hours 4.5 1 <picture:second> ...`. After a change to plain code, delete `tools/sky-bench/build/inputs` and `skyinputs`, or the old numbers are drawn.
