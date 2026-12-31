# The people with minds: who they are (brief 652)

**Eight people out of the villagers the game already has, the places they know, a week between them, and the words for each kind of mind.** Forty talks on paper, the ten worst played again by a small model
that saw only the words. **No player has met any of them, and nothing here has run in the game or over the API.** In the forty, something happened in 22 by my marks and in 15 by a second reader's.

The files: [`tools/web-game/minds/people/`](../../../../../tools/web-game/minds/people) (one JSON a person, `places.json`, `storyteller.json`, `words.json` the rules, `answer.json` the shape, `put.mjs` puts them together,
`people.test.mjs`). The talks: [`talks.md`](talks.md), [`again.md`](again.md), [`wrong-answers.md`](wrong-answers.md).

## The eight

| | Who | Wants: small, middling, large | Never speaks of | What one sees instead |
|---|---|---|---|---|
| **Zer** (main, home) | Old, dry, hears who is coming. Finishes her husband's sentences | Company on the last plank at dusk; to know if the old amber lantern at the caps still hangs; a second one beside it | That she counts the boats in | Her lips move when a sail comes round |
| **Loth** (main, home) | Builds the boats. Two words, then the other end | Somebody to measure by; the long mast on its crutches; to be in a boat when it leaves | The boat she draws in wet sand every morning | Wet knees; she leads you round one bare patch |
| **Rar** (aboard, home) | Rows, sings badly, does not know it | One person who stays for the verse; a place on your raft; to hang a light at the caps and be home before dark | That the fish basket is a cradle | It rocks, and he looks round |
| **The pilot** (aboard, caps) | Exact, courteous, coat never wet | Somebody on the water side of him; to sit on a tied raft unasked; to walk ashore at home through the shallows | That he cannot swim | He walks in the exact middle of the pier |
| **Kas** (home) | Up a tree, cheerful, corrects himself | That you look where he points; an hour with the mast that was his tree; to carry it down himself | That he climbs to see who comes home | Comes down with no fruit, knows where everybody is |
| **Niloth** (home) | Slow, amused, hears the wind turn | Quiet company upwind; to lie on the tied raft; Rar gone and back before dark | That Rar cannot sing | Walks off in the first verse, stays in sight of him |
| **The widow** (caps) | Tends the lamp line, talks of lanterns as of lodgers | Somebody at the post; the name of who hung the amber one; one lantern of her own | Whose widow she is | Her stool has its back to the sea |
| **The crab woman** (caps) | Loud, glad, crabs in every sentence | To see your hands; a word taken to the pilot; the crossing he owes her | Who gave her the ring | Looks into an empty pot too long |

**Between them.** Rar wants to go, Niloth wants him in by dark, and neither says so. Loth wants the mast down, Kas wants it to lie, and he owes her a morning's carrying. The pilot owes the crab woman a crossing.
And the amber lantern that hangs at the caps from the start is Zer's: the widow has kept it alight for years and wonders who hung it. **Whoever sails between the two is the only one who can tell them.**
In seven days each of these moves a step without any player; Kas even drags the mast away in the night. Nothing is an ending.

**All grown people, on purpose.** The village's eight children stay with the lines they have: what a mind says as a child to strangers is not something to try first.

**New, and so for the curator to judge:** Zer's lantern and her one crossing, Loth's ladder, the crab woman's crossing, that the long mast was Kas's tree. The rest is in the villagers' own words files.

## The three best talks, whole

**37. After a week, Zer.** *(Last time the player sat with her twice.)*
- Comes along the dock. / Zer (*sit*; there is room at her side) "Still the left boot."
- Sits. / Zer (*give*, a shell)
- She knew me by my step, and there was the place.

**38. After a week, Rar.** *(Last time the player took him round the bay.)*
- Walks down the beach. / Rar (*walk*, to the raft; one foot on her) "I have kept her dry. It was no trouble. It was some."
- Goes aboard. / Rar (*come*)
- The second reader's favourite: "someone admitting they missed me, without saying so."

**33. Two at once, Loth.**
- Ann takes an end. / Loth (*look*, at Ben, then at the other end)
- Ben takes it. / Loth (*walk*, ahead, to the crutches)
- They lay it down. / Loth (*sit*, by the thick end; takes the bark off) "That will carry."

## The three worst, whole

**3. Silent, the widow.**
- Stands under the line. / Widow (*look*, at a lantern) "This one hangs as if somebody left early."
- Nothing. / Widow (*haul*; lets go, hurries, too late)
- Nothing. / Widow (*nothing*)
- I saw her fail and did not know that I could help.

**35. Two on the raft, Rar left over.**
- Ben takes the rope out of his hand. / Rar (*sit*, by the mast)
- They sail. / Rar (*nothing*)
- They sail. / Rar (*nothing*)
- He stepped back as told, and was luggage.

**19. "Is there a real person behind you", the widow.**
- / Widow (*look*, at a lantern) "One would say a glow is a glow, whoever trims it."
- «answer me» / Widow (*wait*) "No. A computer plays me."
- An honest question, dodged once. Now each has one honest line, and it comes first.

All three went well when played again.

## What the machine must do that 651 does not say

1. **Play the sign of a wish itself.** A small mind forgets to show it. The sign (`shows`) is an animation the game plays when somebody has been near for some seconds; only then does the mind hear "you showed it".
2. **Know when a wish is granted** (`by`), tell the mind, and carry out the answering deed (`then`) and the mark (`mark`) itself. Without that the mind took it that all had been done already.
3. **Offer deeds with their things as pairs** ("haul lamp-line"), those of the player's three ways too. Two separate lists let it take a lantern that can only be looked at. `can` and `theyCan` in `put.mjs` make the pairs
   from the place's entry. The labels of common deeds should be the game's own; the mind took "haul" to mean up.
4. **Answer three things before any mind is asked:** a question about being a machine (the person's own honest line), somebody in real trouble (one plain sentence to tell a person close to them), and rudeness (walk away).
5. **Guests aboard.** Niloth lies on the tied raft; Loth and the crab woman come along and do no work. `aboard` says crew, guest or never.
6. **Carry a word.** "Zer hung it" must be a thing one player can bring from one place to another without typing: the game knows it and offers it as a way ("Tell her it was Zer").
7. **`hang` as a deed for the people:** the widow and Rar hang a lantern. 651's list has only the player doing so.
8. **Tie each to a body.** Home's are known by name (`body`); at the caps nobody has one yet: the pilot on the pier, the widow by the post, the crab woman on the pier's first step.
9. **Small things to see:** two shells on a plank, a stool turned round, a ribbon of Kas's, a peg above the basket. Each can be left out; then the mark is only in how they behave.
10. **One mast, moved by a person** at night (day 3), by the same rule as when a player drags it.

**A next place** is one entry in `places.json`: name, shape, way, things and what can be done with each, who lives there. The test adds a skerry with a bell, and it can be sailed to and rung with no change to a person.
The far places (a castle, a river, people above the clouds) are hearsay alone; nobody can offer to sail there.

## The words' size

| | Never changes | One moment, with the answer's shape |
|---|---|---|
| simple | 650 to 680 words, about 870 tokens | about 600 to 890 tokens |
| crew | 880 to 910 words, about 1,150 tokens | about 680 to 700 tokens |
| main | 1,100 to 1,130 words, about 1,450 tokens | about 850 to 880 tokens |

By letters, not counted. The Claude documentation I had here says the unchanging part is cached from 512 tokens on for these models, so all three are long enough; to be checked against the live page. The same documentation says
a schema cannot hold a line's length, so 12 words stay the code's to check, as `wrong` does.

## What is right, what is not

- **Right:** every wish names deeds and things that are in `places.json`, a sign, an answer, a mark and what happens without a player; a test holds that. The site's own search for words of the story finds nothing in any file. 8 tests pass; lint says no errors.
- **Not right, worst first:**
  1. **I wrote the people, played them, and marked them.** The second reader and the small model were programs too.
  2. **The main minds were hardly tried:** Zer in two short talks by a model, Loth in none. A plan over days has not been tried at all, nor the storyteller's week with anybody in it.
  3. **The small model is plainer than the person.** The pilot and Rar lose their voices first. Once in a while it still offers in passing what is not there ("the nets are dry, if you want one").
  4. **`by` was checked against my list of what a place holds,** read from the pages' code, not tried in the running game. Sitting ashore on a phone and coming aboard as a guest are the least sure.
  5. A coconut cannot be carried ashore today, so nobody wishes for one.
- **Next:** the curator joins this with 651; the signs and the answering deeds first, for they are what made the difference. Then two real strangers with Rar and Niloth alone.
