# People with minds in the web game (brief 651)

**Whoever plays alone now has somebody to play with: Rar takes the other end of the mast, comes aboard, steers, and hangs his lantern where his brother's hangs.** Three more in the village want one small thing each, show it before they say it, and remember what you did.
All of it goes by written rules, costs nothing and asks nobody. A mind of Claude's can stand behind it once there is a key; **no key was used here and nothing was spent.** Ten strangers in five rounds tried it. They were programs with a phone's picture and touches, no sound and time to think; the mind they met was a small model
that saw only the prompts. **No person and no real phone has tried it. Nothing is put up.**

![Rar by the water with three things to say or do; the mast carried between two; Sukir come down to it; Rar at the oar](evening.jpg)

## What one does

- **Come near somebody** and a round mark stands by them. Tap it: they turn, and three short things stand by the thumb. One is always something to do, one always the way out. A pencil opens one's own words.
- **Rar** sits where home's beach meets the dock and looks at the red caps. Drag the long mast alone and he takes the other end. Take him to the caps and he rows out, steers, takes the sail down and lands her, or rows while you steer. Fall in and he reaches for you.
  At the caps he hauls while you hang, or hangs while you haul. He then wears a band in your colour.
- **Sukir** (says no to most things) comes down when the mast lies on its crutches, puts his hand on it and works. **Niloth** and **Ratasen** want something from the sea and company.
- **They remember deeds, twelve at most,** never what was typed. The first screen says that a computer plays some of the people; asked, they say so themselves.
- **With a second player** Rar steps back and sits down: the thing for two belongs to the two.

![Rar is waited for: he thinks, he does not freeze; a lantern hung while he hauls; one he hung; a mallet from the sea given to its owner](people.jpg)

How it is thought through is in [first-thoughts.md](first-thoughts.md); what is where, in `tools/web-game/minds/README.md`.

## What strangers said

All rounds, with what was changed after each, are in [strangers.md](strangers.md). From the last, word for word:

- "I tapped 'Point at the red caps' and he said 'Yes. That one. Keep her steady.' That felt like two people in a boat."
- "'It is not finished. I hum the rest.' This was the best writing I saw."
- "That is a brush-off to the biggest question."
- "He didn't do too much; if anything he did too little." "Boring: the crossing ... and silence."
- Would you go back? "Yes, but for the brother, not for his company."

## One trial's whole talk

Round five, the first stranger, seven minutes from home's beach to the caps. What the stranger chose or typed is in *italics*; what is done stands in brackets. All of Rar's answers are the small model's but the one marked.

| When | |
|---|---|
| 0:14 | (Rar looks up) Sit, if you like. The fish can wait. |
| 0:21 | *Sit down here* (points at the red caps) My brother went over there. He hung a lantern. |
| 0:34 | *I am sorry. What is your brother like? Did he ever come back?* He went over there and stayed. I do not know more. |
| 0:43 | *And you, what is your name? What do you like to do when you are not waiting here?* Rar. I carve baskets. I never finish them. |
| 0:52 | *Unfinished baskets are fine, Rar. Will you come out on the raft with me, over to where your brother hung the lantern?* (gets up) Yes. Let us go before the wind turns. |
| 0:56 | *Take an end* (takes the other) Other end. Lift on three. |
| 1:26 | (the mast lies on its crutches) Level. That will do. |
| 1:26 | (walks to the raft) Ready when you are. |
| 1:36 | *To the raft* Good. Push off, then. |
| 2:53 | (aboard, points at the caps) That way. The wind is with us. |
| 2:57 | Give me the oar. I pull my weight. |
| 3:02 | *You steer. I will row.* (takes the oar) Then I steer. Mind the wind. |
| 3:08 | *Point at the red caps* Yes. That one. Keep her steady. |
| 4:50 | (the caps are near) There it hangs. My brother hung that. |
| 6:22 | (ashore, he has what he wanted) Good. One more on the line. |
| 6:38 | Sit, then. The lantern is up. |
| 6:56 | *Rar, we made it to the red caps. Is this where your brother is? Shall we look for him together?* Ask Ratasen. She has an answer for that. **(the rules; the model's own answer had been refused)** |
| 7:03 | *What verse?* Somebody sat down and did not get up. Unfinished. |
| 7:11 | *Sing me the rest of it.* It is not finished. I hum the rest. |
| 7:21 | *Hum it, then.* (says nothing) |

It shows the faults too: no word from 3:08 to 4:50, "the lantern is up" when none was hung, "together" passed over.

## What it would cost

Counted from 154 questions asked in 52 minutes of the trials. **The tokens are an estimate by letters (3.3 a token), not a count by the company's own counter.** A question is about 1342 tokens that never change, 632 of the moment, and 57 of answer. Prices as in `server/prices.json`.

| Tier | Who | Model | The first thought | Each after it | An hour of play |
|---|---|---|---|---|---|
| scripted | all, today | none | 0 | 0 | 0 |
| simple | Sukir, Niloth, Ratasen | claude-haiku-5-5 | 0.03 cents | 0.01 cents | 0.017 dollars |
| crew | Rar aboard | claude-haiku-5-5 | 0.03 cents | 0.01 cents | 0.036 dollars |
| main | nobody yet | claude-sonnet-5-5 | 0.52 cents | 0.20 cents | 0.449 dollars |
| storyteller | once a day; from a file here | claude-opus-5-5 | 4.2 cents | | |

So ten dollars are some 280 hours with Rar aboard. The purse stops at 50 dollars a month unless told otherwise, and has limits for a day, a party and an address. As it empties people think more simply, and at its end they go by the rules. Nobody thinks while no player is there.

## What a key would have to show first

1. **That it is quick enough on a real phone:** most answers within 2.5 seconds. Whatever is later is dropped and the rules speak.
2. **How often its answers are refused** by the game's list of deeds, and why. More than one in ten is too many: each one is a brush-off like the one above.
3. **What a question really costs.** `/minds` shows it; the table above is an estimate, and it only holds if the unchanging part is really read from what was kept.
4. **That it is better than the rules.** One evening with it and one without; if one cannot tell, leave it off.

## How to turn it on

In the server's folder; also in `tools/web-game/server/PUT-IT-UP.md`:

```
echo "ANTHROPIC_API_KEY=<the key, of a workspace of its own with a spending limit>" >> .env && chmod 600 .env
echo "WEB_GAME_MINDS_MONTH=10" >> .env
echo "WEB_GAME_MINDS_OWNER=$(openssl rand -hex 24)" >> .env
docker compose up -d --wait && docker compose logs room | grep '"minds":true'
. ./.env; curl -s -H "Authorization: Bearer $WEB_GAME_MINDS_OWNER" http://127.0.0.1:8092/minds
```

Off again: `WEB_GAME_MINDS=0`. While it is on, what players type to these people goes to Anthropic; the game itself writes it down nowhere.

## What the next place needs

`tools/web-game/minds/places.json` lists seven. Four are real (home, the cay, the caps, the near village); three are hearsay and can be spoken of but never wished for (the castle island, the river, the city over the clouds). No new place was built. To turn a hearsay one into a real one:

1. **A town that can be sailed to:** its key in `town`, and a way to it in `tools/walk-sail/page/ports.js`.
2. **Its entry changed** from `told` to `sails`: its shape from afar, how one gets there, who lives there. Somebody can then want to go, point at it and speak of it.
3. **One thing to do there** that leaves a mark, as the lantern line does: a word in `does`, the deed in `hand.js`, its spot in `minds.js`.
4. **Two or three people** with a want each, one of them for somewhere else.

A test puts a made-up place in the list and has it wished for with no other change. The nearest candidate is **the near village**: it stands, but its way is a day and a night, so nobody wishes for it yet.

## What was run

| | |
|---|---|
| Unit tests | 284 pass, none fail (minds, server, room, site, the walk and the sail) |
| The minds' eight scenes, played in a browser | 53 checks, all yes, on this very version. The crossing with Rar was then the unsteady one, so it was played six times more: six of six |
| Older scenes played again | all yes but **the landing for two**, which is unsteady: whole in four runs of seven; twice the tap that gets a swimmer out failed, once the friend's rowing hardly moved her. 639 noted trouble with this scene as well; whether the minds make it worse I did not find out |
| Script a frame | 0.06 ms standing, 0.11 with one walking, on this machine |
| Lint | no errors |

632's round was joined first, by itself, and its made site lies on `pages/web-game-next`; this one's on `pages/web-game-minds`.
No shader was changed, so the check of all 28 on Direct3D 11 was not run again.

## What is not right

- **Nobody real has tried it,** and no model has answered through a key.
- **What was changed after round five no stranger has tried:** that he speaks at sea by himself, sits where one sees him, and leads the way to the line.
- **If Rar falls beside a dock** he is set back on its planks after a second; one can see that he does not climb.
- **A mind passes over what is offered** ("together"), and now and then says what is not so.
- **Rar is in one's own page alone.** A friend who comes by the link does not see him, and two players each see their own Sukir come down.
- **Rar is home again after the page is loaded anew,** wherever one left him. What is remembered lies on the device.
- **The arrival has little to it.** His brother's lantern hangs there; nothing else of the brother does.
- **The first crossing, from the cay to home, has no Rar.** He is met at home.
- **Two of the small things in passing were not mended:** the gate by the dock, and the string of lanterns that ends in mid-air. I looked at them from about 12 metres, saw nothing wrong, and left them.

## What comes next

1. A key with a limit, and one evening of the user's with Rar.
2. 652's people in place of the four stand-ins (`standins.json` has the shape).
3. Something of the brother's in the caps: one person there who knew him.
4. Rar seen by both when a friend comes aboard.
