# The chair in the Light (brief 350)

The one thing to do that belongs to the city in the cave (`docs/design/cities/hollow/`). A try on a page of its own, `pages/the-chair`; the rule is plain C# (`LandPlan/Hollow/HollowChair.cs`,
held by `core/Tests.Landplan/HollowChairTests.cs`), so that the game could have it. Never seen in Unity.

![](1-the-quay.jpg)
A little before noon an old one sits by the quay, in the dark, facing the wrong way. Nobody has time. You have two hands.

| | |
|---|---|
| ![](2-the-hand.jpg) they hold out a hand | ![](3-the-way.jpg) the chair in one's hands, the old one at one's arm |
| ![](4-the-face.jpg) the Light | ![](5-gone.jpg) it has gone on |
| ![](6-two.jpg) two carry it, with the old one in it | ![](7-the-last-seat.jpg) at the wall there is room for one |
| ![](8-from-the-seat.jpg) the hall from there | ![](9-up-the-wall.jpg) it goes up the wall |

## What one does

- **An empty hand on them** is an arm: they get up (2.4 s) and hold on to one's sleeve. **A hand on the chair** takes it in both: it is before one's body, one sees less, one walks at an old one's pace (1.05 m/s). **Again** sets it
  down. Nothing else: no new button, no mark, no meter, no count. The ring in the middle of the screen only shows what a hand could take, as the game's does.
- **They wait.** Who runs ahead loses them after 2.1 m; they stand and hold out a hand. Without their chair they go nowhere.
- **Where the Light will be** can be read: the day's line (brass, a stud for every two minutes) on a paler, trodden track; people who sit there with open hands and hold up a sheet; a child who points; the old one, who points with the free hand when one
  stands still; the hole in the roof, and the shaft.
- **Set down, they turn the chair to the sun** by themselves, up to 72 degrees. Then eyes shut, face up, hands turned up. That is the reward, and nobody says a word.
- **It goes on.** A chair at the spot's front edge has it for about seventy seconds, one in its middle for thirty-five. Then they open their eyes, look where it went, look at you and hold out a hand.
- **Too late,** the first time they laugh into their sleeve; the second time they look away.
- **A crowd makes way for a chair** and for nothing else.
- **At the end** they get up by themselves and go a few steps ahead. At the last seat they do not sit. They point at the chair, and at you: "Go on. I have had eleven thousand." It is the only thing said.
- **From the seat** all faces are turned to one place. The Light grows narrow, goes up the stone and is gone; the lids go up on the lamps. Then there is a hand on your shoulder, and one can walk them home.
- **With a friend** the old one stays seated and rides (1.35 m/s): two carry the chair and must set off together; out of step it rocks, and is set down before anybody falls. On the page whoever opens it at the same time is there too (the room
  the walking pages have), and each takes a side; alone, a friend can be asked from the list, who follows, or goes by the arrow keys.

No luck is in it. Whoever does the same gets the same.

## Five rounds, played by strangers

Agents that were told nothing but the page's first words, one picture at a time (`tools/hollow-page/play.mjs`). Each round was mended before the next. Films: rounds 1 and 2 are their pictures in a row, the others their own moves played again.

| Round | Did they find where it falls? | A second time? | At the wall | Mended after it |
|---|---|---|---|---|
| 1 (two players), [a](round-1a.mp4), [b](round-1b.mp4) | from the people and the line, but both had walked past the old one by the quay in the first five seconds and spent the whole Light trying to help another | no | "nothing I did had mattered" | the first words name the old one; nobody stands before them; one begins five metres off; the crowd's own old ones come only with the Light |
| 2, [film](round-2.mp4) | yes: "like a noon line on a church floor" | three times: "The dark was coming up behind the chair and I didn't want it to reach them" | never got there: the line led past it | the last seat stands at the line's end; who is up points where the Light will be; no black seams in the bright paving |
| 3, [film](round-3.mp4) | yes, by the hole, the line, the people with open palms | four | "The line caught me out. I had thought I was the helper. It moved me most." But they came late, and had only the last of it | the old one wants to the wall in good time, walks where one sees them, takes the arm again when it is over; the sheet keeps out of one's face |
| 4, [film](round-4.mp4) | half: first a pale patch of daylight under the hole, then the shaft | three times, "because of the look on their face" | waited beside the chair until it was over | they get up by themselves and go ahead; the pale patch is dark; at home a hand on the heart |
| 5, [film](round-5.mp4) | yes; "the old one's arm pointed me back" | three | "Being given the chair turned the whole thing round." Then a lamp filled half the view: it was their own | one's own body has no lamp or hood; the chair is given at the wall, and elsewhere only when time runs out |

What was mended after round 5 has been played by its maker alone: [the whole of it, as it is meant](the-whole.mp4), the wait before the Light cut short.

**Of the face in the Light:** "tenderness, as the old one put their hands in their lap and looked up"; "eyes closed, face up, hands open. Warm."; "Face lifted, palms up. I was moved." (Rounds 2, 4 and 5; the two of round 1 never had the right chair.)

**What a friend would be told:** "You carry an old person's chair into the one patch of sun a dark city gets each day, and then you keep carrying it, because the sun won't stay."

## Weak still

- **The wait before the Light** is long for whoever is quick: two minutes, of which some need one. Three players doubted their place in it.
- **No clear end.** The lids go up, people go to work, the old one takes the arm. Everybody in rounds 2 to 5 asked whether it was over.
- People stand in one another at times, children above all; the old one's collar is jagged from near and hides a part of the way.
- The chair fills the middle of the view. It is meant to (one sees less), and two of them named it a nuisance.
- **Two on two computers** was tried only as two pages of one browser with a stand-in for the room, a seventh of the words lost (`tools/hollow-page/two.mjs`); no two people have carried it, and the real room has not been tried.
- **How it runs on a real card is not known.** It was drawn here without one. Nobody has listened to it: the hall is meant to fall still for some four seconds as the Light comes, and again as it goes up the wall.

## What a builder with Unity does

The whole page for that: [for-unity.md](for-unity.md). In short:

1. `HollowChair` and `ChairForTwo` as they are: `Step` with where one stands and looks and the hall's minutes, `Would` for the ring, `Takes` for a hand. The ground is the caller's.
2. The spot's narrowing at the end is `HollowChair.Slit` (`paints.js`, `slitted`): a band in the plane of the hole; its end climbs the stone.
3. The body: `chair.js`, `poses`: what the old one does with hands, head and lids in each state.
4. The last seat and the day's line into `Town.cs` and the bake; on the page they are laid by `laid.js` and lit by the air alone.

**What the user decides:** questions 10 and 11 in `docs/design/cities/hollow/open-questions.md`.
