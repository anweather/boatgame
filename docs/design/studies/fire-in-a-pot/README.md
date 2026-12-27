# The village's fire crosses the sea in a pot (#1744, with #1742 and #1743)

Behind `-fire-in-a-pot` (with `-everybody-aboard` and `-new-home`), off. The rules are plain C# with tests; the part in Unity compiles as Unity compiles it and **has not been seen in Unity**.
The film and the pictures are the kit bench's, from the game's own rules, bodies, ship and island.

**See first:** [the film, 35 seconds](fire-in-a-pot.mp4): the pot handed on by night on her deck, a breath, handed on again; then the new shore, a glow, a flame as long as a finger, the small wood, the logs, and who sits round it.

| | |
|---|---|
| ![](in-two-hands.jpg) | ![](a-breath.jpg) |
| In two hands | A breath |
| ![](handed-on.jpg) | ![](breathed-on.jpg) |
| Handed on | The glow, breathed on |
| ![](as-long-as-a-finger.jpg) | ![](the-small-wood.jpg) |
| As long as a finger | The small wood |
| ![](the-logs.jpg) | ![](round-it.jpg) |
| The logs | Round it |

## How it goes

- **Taking it.** Hold both arms out over the pot and it is in your hands. Nel (or whoever's watch it is) also holds it out to you at a change of watch: *"Hold it a while? It wants a breath, now and then."* No new button.
- **Keeping it.** Embers live ten minutes alone. Hold the pot up close and be still for three seconds and it is breathed on: it flares, and is dull again a second later. One breath every three or four minutes is plenty. If it goes grey, somebody near says so, once.
- **What hurts it.** Steady rain puts it out in little over a minute in the open, in two and a half if you bend over it. Spray is slower. A sea over the deck takes nearly half. In the sea it is out. Below deck and in the cabin nothing wets it.
- **Passing it on.** Open your hands over a friend's two hands and they have it. Over nobody's, it goes to whoever sits beside you, or stands on the deck until Nel comes for it.
- **Alone.** The villagers keep it as they always did, and never let it die. You can take a turn when you like.
- **If it goes out, it is out.** Old Ratasen says *"Then we ask the wood for another."* Nobody says more. Nel makes the first fire with two sticks, twenty-five seconds later than it would have been.
- **The first fire** takes a minute and a half from the glow to the logs. A player who still has the pot carries it up the beach and holds it close at the hearth. The village waits for that four minutes, then rubs two sticks. No roof waits for it.
- **The others.** A child comes over, squats and looks into the pot (*"Can I look in?"*). Once a night the old one asks *"Does it still glow?"* and is told *"It glows."* People step farther aside for whoever carries it, and look up when it flares.

## Does it arrive?

Played by a program with 1, 2 and 4 friends, 32 crossings each way of doing it (`docs/research/experiments/1744-fire-in-a-pot/README.md`). Nearly always, if somebody looks at it now and then and puts it down in a squall.
Two friends are the ones who must choose: every squall wants all their hands.

## What strangers saw

Two agents told nothing were shown the film, one picture a second.

| | The first | The second |
|---|---|---|
| What do they carry? | "Live embers, I think their home fire." | "What they carry is their fire." |
| And if it went out? | "They'd lose the fire, and perhaps a link to home." | "They'd lose more than warmth: the thing that makes any beach home, perhaps a flame older than any of them." |
| What mattered most? | "The handover between the two on deck. I felt tenderness there, then warmth when the circle filled." | "The handover between the two children: keeping it alive is everybody's job, and now it's this child's turn." |

Both add that the film never shows the danger: they felt it from the care. Neither saw the coals go from the pot into the fire. They are agents and not people, so this says the film can be read, not that a player would mind.

## What looks wrong, and what is not proved

- **Not proved:** anything in Unity. No frame time, no second player, no save, no sound, and nobody has felt whether two arms held out is a good way to hold a thing for minutes.
- **On the deck the friends are stand-ins:** two villagers' bodies in other places, for the bench has no player's body.
- The pot in a villager's hands looks alight even in the pictures where it is dull; its light goes up and down, its painted coals do not. A player's own pot has coals that change.
- In the bench a fire's flames stand still for half a second at a time. In the game the bonfire's own flames grow, which only Unity can show.
- **Smoke is worked out and not drawn:** the thread before the flame (`FirstFire`, `EmberPot.Smoke`) has no picture yet.
- **Nobody is seen carrying the pot ashore or tipping the coals out of it,** in this film or in the game: it stands by the hearth, and the hearth glows. Both strangers missed it. It is the next thing to make.
- The hearth is a flat black hole with the small fire on its far edge, and the big logs are there all at once. The two in front on the deck are in the way, and the last shot is mostly backs.
- **Two sticks in a player's own hands are a rule with tests (`TwoSticks`) and nothing in play.** When the pot is out it is Nel who rubs.
- She rubs, breathes and feeds with the moves the villagers had; only the breath is new.

## Found on the way

- The kit bench drew no people on the ship or at the landing: a merge had left out the line that asks where they are. It draws them again.
- The kit bench did not compile the building shader any more, for want of one small function in its stand-ins. Added.

## Questions for the user

1. **Should the villagers be able to lose it too?** Now a crew that never touches the pot always brings the fire over, so it is only ever lost by a player's hands. *My answer: leave it so.* Whoever takes it takes it on, and one alone is never punished for sailing.
2. **Is somebody saying "It is going grey. Breathe on it." too much help?** Before it (and before a breath was made to give more) four friends who looked now and then lost it more than half the time. *My answer: keep it.* It is said once, by a person, in good time.
3. **Holding it means holding both arms out, for minutes. Is that a pleasure or a cramp?** *My answer: try it for five minutes in Unity before anything else.* If it is a cramp, let the hands stay closed round it by themselves once they have it, as with a lamp.
4. **The village waits four minutes for a player with the pot, then rubs two sticks. Too hard?** *My answer: right.* Walking up takes under one. The fire is never missing, and whoever dawdled sees why.
5. **Next, before more is built: the table game?** One more evening of the paper story, one player with a token in a closed fist from the loading to the landing. *My answer: yes.* It costs nothing, and "would they mind?" is a question only people can answer.

`BENCH_PEOPLE=unity/Assets/Boat/People/Whole node docs/design/studies/fire-in-a-pot/film.mjs <folder> [stills]` draws it all again.
