# One plain menu in the web game, and plain words (brief 713)

**There is one button now, the three lines at the top right, and behind it one menu of six rows at the most.** The first screen is a name and *Play*. Every sentence the page shows is rewritten in everyday English.
**The strangers were played by a computer, not people.** No person and no real phone has tried it.

![The first screen, the game, the menu and the settings on a phone: before above, now below](before-and-now.jpg)

## What you asked for

| | |
|---|---|
| **1. One button** | the three lines. Beside it, only while others are here, how many; it opens the same menu |
| **2. One menu** | *Keep playing*, *Invite a friend*, *Who's here*, *Settings*, *Go back to the beach* (or *dock*), *Save and leave*; small at the foot *Use another device* and *Send feedback*. Alone there are five rows, for there is nobody to list. Esc, a touch beside it and the phone's way back shut it; the game goes on behind it. On a phone it lies at the bottom, by the thumb |
| **3. Wave, Sit down** | are signs in the world: *wave* over a friend near by, *sit down* where there is a seat, or after standing still for six seconds |
| **4. The signs** | each has its word until it was used three times; then a long press says it again and does nothing else. All 38 are below: 17 drawn anew, 7 new |
| **5. The first screen** | the name, *Play*, and the rest behind *Play with friends and more*. Whoever has worlds of their own reads *Your worlds and more* |
| **6. A file of its own** | `site/page/menu.js`. A new row is one button in `index.html` and one word in `says.js` |
| **The words** | 233 sentences, 192 of them changed, all in [words.md](words.md), before and now. They stand in one file, `tools/walk-page/page/says.js`. A test fails for the old way of speaking, for long sentences, and for a sentence written anywhere else |

![On a laptop](laptop.jpg)

## The strangers

Two rounds, on pictures of a phone. In round one six saw the old menu and six the new; in round two six others saw the new one, mended. Right **at the first touch**, of six (in the new menu: the right button, then the right row):

| "How do you ...?" | Before | Round one | Round two |
|---|---|---|---|
| leave | **2** | 6 | 6 |
| turn the sound off | 6 | 6 | 6 |
| make the text larger | 6, all guessing | 6 | 6 |
| bring a friend | 6 | **0** | 6 |
| get back when lost | **0** | 6 | 6 |
| stop seeing another player | 6 | 6 | 6 |
| play with friends only (first screen) | 6 | 6, all guessing | 6, all guessing |

- **Bring a friend, round one:** all six touched the number of players, and the page behind it had no invite. It opens the menu's first page now.
- **Friends only:** nothing on the first screen said "friends", so all twelve guessed. It says *Play with friends and more* now. **That came after round two, and no stranger has seen it.**

**The messages**, each by itself: "What happened? What would you do now?" By my count, of six:

| | Before | Now |
|---|---|---|
| Their raft is full. You can use this one. | 2 | 6 |
| Couldn't reach your friends. You're back where you last stood. | 0 | 6 |
| Your worlds are saved in this browser. ... | 4 | 6 |
| This link expired. Get a new one on your other device. | 3 | 6 |
| The sail is flapping. Slide your right thumb down to pull it in. | 4 | 6 |
| This world can't be saved right now. ... | 2 | 4 |
| the other six (connection, invite off, 12 worlds, Mia sails, removed, not loaded) | 6 each | 6 each |

Three more left them asking what to do (the wind changes, the vote, the world that is not saved). I reworded those after round two, untried.

![On the raft: steer, and both hands full](in-the-world.jpg)

## The signs

![Every sign with its word](signs.jpg)

**The pictures alone, with no word:** at least four of six read about 16 of 30 before, and about 30 of 37 in round two (my count). Four pairs looked alike to them. I drew three of those apart afterwards (storm, grab, wave them over), and *give*, which they read the wrong way round; untried. The fourth pair, the two wheels, is the same thing: steer.
**Weak without their word:** the stone, the bellows and the glass over the fire.
**Most drawings are 685's**, taken over as they are, so that 706 finds the same ones when it joins.

## What I found on the way

1. **Sound off was not off.** The old loudspeaker muted only the sounds of the place one stands in, not the raft's own and the sea's round it. Now all of it is quiet, and stays so the next time.
2. **"Turn the link on again" was a riddle:** the friend with the dead link was told to ask, and the other did not know where. *Invite a friend* turns it on by itself.
3. **The rule for removing a player** says how many votes it really takes. Your sentence ("if two or more vote") is wrong when it takes three.
4. **"Some characters use AI"** stands there only when an AI answers. When it is our own rules, it says "Some characters are played by a computer."

## Checked

| | |
|---|---|
| All seventeen played scenes against the two real images | yes, each at the first try. After that came one change, the line *Your worlds and more*; the seven scenes that touch the first screen were played again with it, all yes |
| The menu, as a scene of its own | 27 things asked: Esc, the way back, the rows, sound off and staying off, the signs' three uses and the long press, wave, sit |
| The pipeline's tests and lint | all yes; after the last change the site's tests and the lint again |
| A world from the version before the shared world (9177cc470) | is found again, and one stands where one stood |
| The speed test, in the site and alone | both to the end |
| The code and style sent before one sees the first screen | 339 KB, 9 KB more than 705 |

**Two scenes failed on the way.** `land` once, while much else ran, and never again. `squall` once: a thing that should drift by was not seen within 40 seconds. 705 saw the same and did not find why; neither did I.

## Not right, worst first

1. No person and no real phone has tried it; the phone's way back was tried in a hidden browser only, and not on an iPhone.
2. The last changes (the first screen's line, four signs, three messages) came after the strangers.
3. A tap on a sign that has lost its word acts when the finger is lifted, not when it lands: a tenth of a second later.
4. On a computer with the mouse caught, the first Esc only frees the mouse, for the browser takes it. The second opens the menu.
5. The people's own lines ("Sits down", *C*) when a friend sits come from the game's code, which I left alone.
6. *Text shadow* is a setting hardly anybody needs. I kept it so as to take nothing away.

## What comes next

- 706 joins this: `voyage.js`, `morning.js`, `ring.js` and `start.js` will meet. Its new sentences belong in `says.js`; the test names every one that does not stand there.
- An evening with two real phones.
