# Three cities nobody has seen: what every maker of them reads first

(The curator keeps this page. Written 2026-12-24, 01:45, UTC-7.)

## What the user asked for, in the night of 24 December

- **Most important: a city high in the mountains.** "A mountain that is so high it is above the clouds, and we could see those amazing views of the clouds that we have from above from the mountain city ... it could be built off of stilts, half off the walls of the cliffs, mountain top city, that sort of thing, something that really allows us to see all of the majesty of the clouds we created."
- **A city in a cave.** "Some of those [ideas] are gonna be the way passages work in caves, how we want to have this feeling of dread going through passages; some passages are gonna be wide and open, others super narrow and confined. I want to have the concept of up and down, climb things in my caves as well, can grab or go down, branching paths, feel like you're getting lost in this cave, and then you end up at a hidden city, or it just opens up to a giant cavern and people living there. There was a normal city that's in a cave." Perhaps "the access to it is underwater".
- **An underwater city**, "so we can have some of the underwater work that we've been doing actually be showcased, have grottos and caves underwater; to be decided how people get there; maybe there's a city where people live underwater and there's like fish people, so mythical city."
- **How:** "Use our WebGL technique to prototype." So: in the browser first, by the game's own plain C# and shaders; no Unity.

## The three, as the curator sees them (change what a better idea beats, and say so)

**The peak (id `peak`): the city above the clouds.** One mountain in a world, some 2,600 m high. The clouds' floor lies at about 1,500 m, and no other hill is half as high. From the sea one sees a foot that goes up into cloud, and on some clear dawns, far above where one would look, a top that floats. Few believe in it. At its foot lies a small harbour in shade and rain. The way up leads through a dripping wood into the cloud, a grey hour in which one sees one's own hands, and then out: gold, silence, and a sea of cloud to the edge of the world with other peaks' tips as islands in it.
The people there fish the cloud: fine nets on the ridges comb water out of it, and that water runs in split-bamboo gutters through the whole town. They weave light cloth and fly kites: to carry a line over a gap, to lift a load, for joy. They see the weather of all the islands below, and tomorrow's: storms from above, at night their lightning from over the top. That is what one climbs up for, besides the sight. What is done only there: stand over a storm. Their lift is honest: a barrel filled with cloud water at the top goes down and lifts the basket up; at the foot the barrel is emptied. Colours: grey-gold rock, silvered boards, undyed cloth, one rare deep blue. A town that hangs: ledges, stilts out over the drop, houses roped to the rock, galleries, ladders, bridges between pinnacles, floors through whose gaps one sees cloud.

**The hollow (id `hollow`): the city in the cave.** A normal town, but inside a mountain. The way in, the first time: a sea cave, a dive through a flooded passage with one pocket of air half way, then the dark. An hour of passages that squeeze, open, climb, drop and part, until one is not sure any more where one came from. Signs for whoever learns to read them: a flame leans the way the air goes, and the air goes to the great hall; soot marks at a hand's height; a cord with knots; water runs down to the lake. Then a glow on a wall, a murmur that is not water, and a ledge over a cavern three hundred metres across with a town in it, its lamps doubled in a black lake. There is a hole in the roof: for forty minutes a day the sun comes down in one shaft and wanders over the town, and everybody moves with it: the market, the washing, the old people's chairs. That shaft is their clock. They speak low, for the hall gives everything back; they talk over distance with covered lamps. They grow mushrooms, blind fish, cress in the light's path; they cut crystal and salt. From inside one finds the easy way out (a water gate that opens to a hidden cove), and from then on one comes and goes by it.
Colours: wet dark stone, white flowstone, warm lamps, one rare green.

**The deep (id `deep`): the city under the sea.** The people of the reef: as tall as we are, long hands and feet with skin between the fingers, eyes for the dusk, a skin patterned as reef fish are, each family its own; the pattern pales and lights with what they feel, and that is half of how they speak; the other half is a hum. They wear woven sea silk, shell and kelp. They are not our mermaids: they have legs, a town, work, quarrels and grandmothers. They herd parrotfish, tend gardens of anemones and kelp, grow coral over frames of whalebone and lost ships' ribs, so their houses are alive. The city lies on a reef's edge: from the sunlit top (8 m) down a wall into blue dusk (60 m), with grottos, arches, a great cathedral cave where the sun comes down in shafts, lamps that are living things below. Its streets are currents: one steps in and is carried.
How people get there is open. The curator's proposal, for the user to choose from pictures: **a diving bell** let down from the ship by those on deck at the capstan, two friends in it, a cord to pull for signs; then the reef people's own bells of air under the overhangs, one breath apart from each other, and grottos with air where both kinds can sit together.
Colours: turquoise to ink, living coral, one rare warm light.

## How this is made

1. **Read .claude/skills/make-a-place** (on this branch as make-a-place.md, make-a-place-town.md, make-a-place-brief.md: `git show FETCH_HEAD:make-a-place.md`): it made the best places this game has, each within two hours. One maker for one small whole piece; seen from a person's eyes and never judged from above; rough and whole in the first half hour; then rounds: look at every picture at full size, write down what is wrong, mend, take the whole set again, five times and more.
2. **Your base is origin/feature/walk-the-gorge** (3edcce127): the newest walking page (tools/walk-page), the kit bench (tools/kit-bench), the ashore and the sea bench, worn rock made by sums that can hollow and overhang (docs/design/studies/worn-gorge), and tools/walk-page/hlsl.mjs, which turns the game's own shaders into the browser's. The bars to beat: the town in the caps, the stilt city, the bird cliffs (origin/look/1709-bird-cliffs), the gorge.
3. **Your page is your own.** Build it with only your place in it and push it to the branch your brief names (pages/...), as pages/walk is made: one commit, plain files, none over 940,000 bytes, no more than 250 files, under 45 MB. **Never push pages/walk.** The curator looks through it and puts it online for the user.
4. **What is made once for all:** the game's clouds in the browser (brief 311, look/clouds-in-the-browser), a body that squeezes, crawls and climbs in the dark (brief 315, feature/a-body-in-a-cave), the sea from below in the browser (brief 318, look/under-water-in-the-browser). Nobody waits for them. When such a branch's log says READY, merge it.
5. **Rules of this game that hold here too:** almost no chance (what is unknown is hidden, never rolled); a danger has a sign one can learn; move, look, jump and two hands, no new button: what a hand holds decides what it does (docs/design/adr/0007*); words in at most two short sentences, nobody explains the game; no chimes, pings, tinkles or sparkles in any sound; recordings only in the public domain or CC0, and only from places that let a program read them (not freesound).
6. **Peoples of our own:** nothing taken from a living people's faith or dress (no prayer flags, no minarets, no temples one could name). Everybody decently dressed.
7. A guide for each city in docs/design/cities/<id>/ by the template: one page first, the rest when the place stands. What the user should decide goes in its open-questions.md, as questions with your answer to each.
8. No game rule is changed for these cities; what the game would need is written down, not built, unless your brief says so. A place is shown on its page first. The structure rules are relaxed as docs/work/prototype-mode.md says; no comments in code but the line at the top of a file.
9. Strangers (fresh agents told nothing) look at your pictures: what is this place, who lives here, what would you do now, what looks made by a machine?

10. **What only a real card shows** (the curator opens every page on the user's PC: Windows, Edge, Direct3D 11): `pow(x, 2.0)` of a negative x is not a number there, though every Linux renderer gives the square: write x * x, or pow(max(x, 0.0), ..); the same for sqrt, acos, log, normalize of nothing, and for values that run past their range at a triangle's edge when samples are taken. One such pixel turns into a black shape as large as a hand as soon as a glow or blur passes over it: let the first pass of a glow throw away what is not a number (`if (!(dot(c, c) < 1e9)) c = vec3(0.0);`). The usual culprit, proved twice this night: `pow(vColour.rgb, vec3(2.2))` of a colour handed over from the corners, a little under zero at an edge: `pow(max(vColour.rgb, 0.0), vec3(2.2))`. Loops inside loops take Microsoft's old compiler minutes: the clouds' march took 203 seconds.

## Who makes what

| Brief | What | Branch |
|---|---|---|
| 309 | the peak: the hanging side, where one arrives | feature/peak-hanging-side, pages/peak |
| 310 | the peak: the crown, pinnacles and bridges | feature/peak-crown, pages/peak-crown |
| 311 | the game's own clouds in the browser, from above | look/clouds-in-the-browser, pages/clouds |
| 312 | the mountain itself: from the sea, the way up through the cloud, the lift | feature/a-mountain-above-the-clouds |
| 313 | the hollow: the cavern and its town | feature/hollow-town, pages/hollow |
| 314 | the hollow: the way in | feature/hollow-way-in, pages/hollow-way-in |
| 315 | a body in a cave: squeeze, crawl, climb, rope, torch | feature/a-body-in-a-cave |
| 316 | the deep: a quarter on the reef's edge | feature/deep-quarter, pages/deep |
| 317 | the people of the reef | feature/reef-people |
| 318 | the sea from below in the browser, swimming | look/under-water-in-the-browser, pages/under |
| 319 | the diving bell, to play with | feature/the-diving-bell, pages/bell |
| 320 | the dark by ear | feature/the-dark-by-ear |

