# Three more people for the web game (brief 682)

**Loth stands at the crutches with a cord that slips, the pilot on the caps' pier with a pole he will not carry to the edge, and a glass-blower on the mountain four steps from his own fire. Each lacks a second pair of hands, and each knows something one of the others would like to hear.**
The widow's part works: one stranger of three got through it before, and the first one who met her on the new version did all of it. All of it goes by written rules; no key was used, nobody was asked anything, nothing was spent.
Nine strangers tried it. **They were programs, not people. No person and no real phone has tried it, and nothing is put up.**

![The cord held with Loth, the pole for the pilot, the glass-blower at the bellows; and what stays: two pegs, the pole with a band, a small float](hands.jpg)

What the strangers said: [strangers.md](strangers.md). One whole evening, line by line: [evening.md](evening.md).

## 1. The three

| | What one sees before it is said | What two do | What stays | Then they want |
|---|---|---|---|---|
| **Loth**, home | She stretches a cord along the crutches alone, and its other end drags | One holds the end and is "a post"; she walks out and reads it | Two pegs and a cord in one's colour | The long mast brought down; how her pole does at the caps; how one sees what is level |
| **The pilot**, caps | He starts for the pier's end, stops half way, and studies a cloud | One holds the pole on the wet side; he reads it from the middle | The pole stands there with a band in one's colour, and from then on so does he | Whose feet the notches are; somebody to sit with in the middle |
| **The glass-blower**, mountain | He pumps, runs to the furnace's mouth, and it is dark | One blows, he keeps it hot | A small float in both colours beside his fire, besides the one on the line | Whether anybody ever looks for his fire; company while it cools |

Whoever lets go half way hears "It slipped. Cords do that." With a friend, both see the work and the mark.
**A phone:** each is one body like any townsman's (1 or 2 draws, 3,300 to 10,000 triangles at three metres), and what they hold is one or two draws and some 200 triangles more. Beyond 40 m the sticks are not drawn at all. The pilot and the glass-blower are one figure more in their towns; Loth was there already.

## 2. They know of each other

![Loth's word reaches the pilot, his the glass-blower, whose bubble helps Loth; the pilot and the widow talk of whoever held the line; the view turns up to the amber lantern](words.jpg)

- **Loth** cut the pole the pilot sounds with. **The pilot** steers at night by the glass-blower's fire, and never sent word. **The glass-blower** has a failed glass whose bubble always climbs to the high end, and Loth lies on her belly to see what is level. One tap learns it, one tap over the sea brings it.
  For both strangers on the mountain this was the best moment: "'Every night? Then it will not go out. Not once.' ... telling him something changed him."
- **Overheard:** thirteen short talks. One walks over to the other, they face each other and say "somebody" or "that one", once each: the pilot and the widow of who held the line, Kas and Loth of who was a post (or who let go), Niloth and Zer, the glass-blower and whoever stands by. "Proud that someone was talking about me."

## 3. Why no stranger got through the widow's part

Three played the old version. There were four reasons, the last found in round two:

1. **A walk begun by an earlier tap went on under the talk** and carried them out of earshot, and what they had typed was dropped without a word. It was Zer's word, in their own way.
2. **Rar stopped rowing beside the pier,** with no way ashore.
3. **One hold gave her two wishes at once,** and nothing said that it was done.
4. **Whoever landed away from the pier was shown nobody.**

All four are mended. Her post has a sign too, once she has tried alone, and when the amber lantern is named the view turns up to it.

## 4. What is typed

- **Two thoughts:** the sentence is taken apart and the weightier one answered: an offer of help before a question, a question before praise, thanks or a name. "Do you know it?" is answered for what "it" was.
- **A word said in one's own way counts:** "An old woman at home, Zer, told me the amber lantern is hers" delivers it.
- **A clever question** gets an answer of its kind in that person's voice, not a shrug (who, when, how, why, which, what one fears, thinks, loves, remembers). "What should I do?" gets what they want; "can I help?" sends one to whoever needs hands.
- The sentences the strangers were answered badly on are in the tests, each with what it should be heard as.

**It is still rules.** Such an answer fits the question's kind, not its matter.

## 5. What it would cost with a key

The evening of `evening.md` was really played (70 moments in 11 minutes), each moment put into the words a mind would get, and paid by `server/prices.json`. **Tokens are estimated by letters (3.3 a token), an answer taken as 57 tokens as in 651's trials; the prices are the list's, not looked up again.** For two, the second player's talks are added 25 seconds later; Rar's idle thoughts are not doubled.

| Who thinks how deep | Thoughts | An evening alone | An evening for two | Evenings alone for 10 dollars |
|---|---|---|---|---|
| the rules alone, as today | 0 | 0 | 0 | any number |
| everybody a simple mind | 32 | 0.5 cents | 0.9 cents | 2,050 |
| Rar as crew, the others simple | 62 | 0.8 cents | 1.3 cents | 1,210 |
| **as written: Zer and Loth main, Rar crew** | 65 | **5.5 cents** | **9.5 cents** | 180 |
| everybody main | 55 | 14 cents | 25 cents | 70 |

The storyteller is 4.2 cents a day for all. The unchanging words are 1,870 to 2,140 tokens now; 651's were 1,342. **Zer alone is 3.5 of the 5.5 cents, Loth 1.4.** I would begin with Rar as crew and the others simple, and try Zer on the dearer model once.
Again: `node tools/web-game/minds/evening-costs.mjs <folder>/moments.json`.

## 6. What was run

| | |
|---|---|
| The pipeline's own checks | all six yes: the walk 144 (206 skipped, as before), the crossing 55, the site and the phone 64, the room, the server and the people 137, over the real room 2, the lint |
| The people's scenes, eight of them new | all 22 yes on the last version, three at once; and the evening, just before the mending for two players |
| 668's and the older scenes | the caps' four and three of the first milestone's (hands, back, mast): yes. The mountain's: four of five yes |
| **The mountain's `home`** (the glass hung at home) | **fails now and then when several scenes play at once:** mine 2 of 5, both in company; alone 2 of 2 yes. The version before my work failed 3 of 6 the same way (the raft has drifted off the dock). I left it |
| Not run | the two images (`played.mjs`), and Windows: no shader was changed |

Mended on the way, and older: **with two players ashore, both pages kept Kas and Rar at once,** and they froze between them.

## 7. What is not right, worst first

1. **No person has tried it.** Those who carried a word had been told it before they began; nobody has carried one over the whole sea unaided.
2. **No stranger has met the pilot.** In round one he stood under his own pier (my fault); in round two they landed 50 m away.
3. **What was mended after round two** (the mark for whoever lands anywhere, "are we going the right way?", the mast led past the racks) only scenes have tried.
4. **One of the two who began at home never met Loth,** and turned round and round three steps from her.
5. Rar at the oar looks back at home too often.
6. Older, and named by nearly all: signs without words, a clumsy view, words that lie over faces, an evening that turns to noon.

## 8. What comes next

1. An evening of the user's own: Loth's cord first, then the caps with her word.
2. The key for one evening, Rar and Zer alone on it, beside one without.
3. The view and the walk on a phone before any more people. It is what stands between a stranger and all of them.
4. The crab woman has words and no body yet.
