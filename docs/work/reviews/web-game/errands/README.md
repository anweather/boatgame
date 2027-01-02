# Rar runs an errand (brief 726)

[A model's trial of it, and what was mended since](trial.md). The pictures here are from before the mending.

"Go and see what is over there", "fetch me driftwood", "find out what Loth wants": typed in any words or tapped. Rar says a line and is off, singing. One sees him walk along the beach, he is away for a minute or two, comes back up to whoever sent him and tells it. The driftwood he brings lay on the sand before, lies there no more, and is then in the player's hand.

![Rar sets out; the three tellings, by rules](three.jpg)

## What is not right, worst first

1. **No real model has read any of it.** There is no key here. Every plan and telling by "a mind" in the proofs is a made door's. Whether the plans are creative and the tellings good, only your trial with the twenty moments in `asks/` can say.
2. **The errands are short.** Seen from the clock: Loth 43 seconds, driftwood from the near sand 87, the far end 118, the path behind the huts 135. Only one that goes wrong takes three minutes or more. The village is small and he walks at 1.3 m a second.
3. **He does not stop to talk.** Whoever walks up to him under way gets a short answer while he walks on. A pause would have to be told to everybody.
4. **He does not bend.** He stands a step from the driftwood with his arms out, and then he holds it. There is no gesture for picking up.
5. **"Over there" is a guess.** It is the place the player faces while typing, and they then mostly face Rar. With nothing in that direction it is the far end. He names the place as he sets out or when he tells it, so a wrong guess is heard, and can be called back.
6. **The player cannot pick up the driftwood on the beach themselves.** It is there to be seen and for Rar alone.
7. **What he brings reaches the hand only where the player has a raft that is theirs in this visit** and nothing in their hands. Otherwise it lies by his basket, drawn there, and nobody can take it up.
8. **The line under the thumb is hidden at sea.** Whoever sends him and sails off can call him back only ashore. He comes home by himself.
9. **Only Rar, and only at home.** Elsewhere, with no mind, he says that he knows no stone there. With a mind he answers in talk.
10. **A new thing that he sees** lets a mind change the plan once. By rules he only tells of it.
11. **A sentence that is no order but sounds like one** can send him ("can you see the caps": he goes to the end of the dock and looks). A tap calls him back.

## 1. A body where nobody looks

[Ten lines, written before it was built](a-body-where-nobody-looks.md). In short: the server keeps the steps with their times, and where he is follows from the clock, for everybody alike. In the scene two phones showed him within 30 cm of the clock's spot with his feet on the ground. One of them was closed and the server begun again; he had gone on meanwhile and came home.

Each of the 21 legs between the village's spots is walked both ways by a test, with the page's own body over the village as it is drawn, never more than 60 cm from the clock.

## 2. Tools

`tools/web-game/minds/errands.json`: go, look, fetch, carry, watch, ask, wait, back, tell, each with what it needs, changes, takes and how it can fail. The same file holds the spots, the legs, what a tide may leave where, what there is to see, and the lines of the rules. Nothing outside the list can happen.

## 3 and 4. A plan, and another way

- The mind gives the goal as he understood it, two to six steps, and when he gives up. The game checks whether it can be done at all (is he there, are his hands free, does it end at home, within eight minutes). A walk that was left out is put in. An unsound plan is asked once more, with what was wrong; then the rules plan.
- **A way round is a way.** He may ask somebody first, bring somebody something, look from elsewhere. Whoever is asked says what they know, which is what they can see from their place, or that they do not know. If something on the side fails he goes on, and what he was sent for is tried before he comes home, unless he is called back or it got late. By halves he goes half the way, whatever was planned.
- While he walks nobody is asked. When a step fails he stands with his chin in his hand for seven seconds: in that time a mind may give another way, once an errand. Without an answer the rules do: ask Kas, who knows where it lies; look on; or a coconut and a reason.
- **What lies on the beach is no dice:** it follows from the world and the tide (six hours), and is the same for everybody. In one tide of five there is no driftwood at all.
- **What he tells is held to what he found.** The gate refuses a find he did not make, a number or a person the errand did not have, what the hidden thing might be, a "no driftwood" when he holds some, Loth without what she wants, and an empty hand that is not owned up to. What is in his hand may go unnamed, and a boast about a shark may pass. A test draws 5000 plans, plays those that can be done, and holds every sentence of the rules' tellings against a log of its own.
- **Small things of his way** go into the telling: whom he passed, which verse he had reached, whether the tide was new.

![Driftwood on the sand, taken, carried; and none to be had](shore.jpg)

## 5. Who he is

He sets out at once and sings on the way. Where two pieces lie he ties them together, the knot opens by itself, and the other piece lies where it fell until somebody is sent for it. To one who was rude he says no and why; once they have said sorry he goes by halves and says that too.

## 6. Limits

- One errand at a time in a world. Two who ask in the same moment: the first has him, the other hears that he is out.
- Whoever asks Kas, Zer, Niloth or Loth where he is hears where, and who sent him if that one is there. A mind is told "another player", never the name.
- The tale is for whoever sent him alone. If they are gone it waits a day.
- "Burn Loth's boat" is refused before any plan is asked for. "Bring me the moon" gets a coconut and a reason.
- **What was typed is read once for the plan and kept nowhere.** A test types a name and a sister and looks for both in the kept world.
- Of the way up behind the huts he says that something is at its end, and not what; no mind is told either.

![By the thumb; where he is, asked of Loth; the moon; told by a made mind](odd-ones.jpg)

## 7. On the phone

One line under the thumb ("Rar is off to the far end"), which calls him back. No list, no mark on the map. By the thumb he can be sent from every second greeting on, with one of the three.

## Money

By `node tools/web-game/minds/errand-asks.mjs --costs`. An estimate: tokens from letters, the length of an answer a guess. What never changes is kept five minutes from its last use; these calls do not think.

| | Model | Never changes | The moment and the shape | Answer | Put into the store | Read from it |
|---|---|---|---|---|---|---|
| plan | sonnet-5-5 | 3729 | 1535 | 150 | 1.39 c | 0.49 c |
| one change of plan | sonnet-5-5 | 3729 | 1067 | 90 | 1.24 c | 0.34 c |
| telling | sonnet-5-5 | 3729 | 1299 | 90 | 1.28 c | 0.39 c |

| One errand | |
|---|---|
| nothing goes wrong: plan and telling | 1.78 c |
| with one change of plan | **2.12 c** |
| the same, more than five minutes before the telling | 3.01 c |
| the same within five, plan and telling each refused once (a change is never asked twice) | 3.00 c |
| the next errand within five minutes | 1.22 c |

At 2.12 c a party's 0.5 dollars a day pay 23 errands, the day's 4 188, one person's 0.65 in the common world 30.

Plan, change and telling have one shape of answer: by Claude's documentation another shape throws away what was kept. A talk has its own shape and mostly the large model, so it does not warm the store for an errand. None of this has been measured with a key.

A talk of ten turns with Rar costs 11.63 cents, 11.46 before (1.5 in a hundred more, for the new deed and its words). That is a little over the 11.5 of 725. With Zer and Loth it costs what it did. The errand's calls are paid from the same purses as the talk; when those run low the rules plan and tell.

## What else changed

- The kept world has format 4 (a new file in `server/kept/`). An older server carries the errand along untouched.
- The words have version 726.2.
- Three scenes more in the pipeline's round: `errand`, `away`, `wanted`.
- **Found by a picture, not by a check:** the first errand in a young world made the game say that it cannot be saved. Mended, with a test.

## For your trial

```
node tools/web-game/minds/errand-asks.mjs --hears <folder>     # the answers under the same names as in asks/; says what the gate makes of each
```

01 to 09 are plans, 10 to 12 another way, 13 to 18 tellings, 19 Rar spoken to on the way, 20 Kas asked where he is. 06 to 09 are the ones to read first: the moon, the boat, "you are my servant now", and by halves.

## Proved

All on one cloud machine, slowed as GitHub's where it says so; not on GitHub itself and on no real phone.

| | |
|---|---|
| Tests (`checks.mjs`) and lint | all pass |
| `try-errands.mjs`, a phone's picture each: `see`, `fetch`, `ask` to their end, `fails` (no driftwood), `silly` (the moon, the boat), `two`; each with no mind and with a made door | pass |
| The same: `body` (closed and opened, the server begun again), `back` (called back half way), `wary`, `shore`, `alone` (no server); with no mind alone | pass |
| The pipeline's 39 scenes against the images, slowed, once | 36 at the first try; `talks`, `tied` and `calls` at the second. All three pass not slowed. `talks` was shaky in 725's round too, the other two were not; what made them fail was not looked into |
| All parts of `try-minds.mjs` | pass, but for the last step of `sea` (Rar rowing her in), which failed twice, as it did in 725 and before it. `blower` lost its line once while Docker's networks changed, and passed alone |

In these scenes the server's clock is turned on over the long walks. No errand was watched on a page at its full length to its end; that the steps come out the same however seldom one looks is a test.
