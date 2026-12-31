# The web game's server before a key is on it (brief 672)

**With this version a key may go on. With the one before, one odd message from any stranger would have stopped the server for everybody, and a server killed at a bad moment would have forgotten money.** Both are mended, with some twenty smaller holes. The swimmer's tap was a real fault that players meet; it is mended too.
Everything was tried against copies made here, with a made-up API and a made-up key. No real key, no real server, no real person.

![The first screen: on the left with no key, on the right with one](first-screen.jpg)

## The holes that were found

Each has a test that failed on the version before (`server/night.test.mjs`, 28 tests; 26 of them failed there) and passes now.

**The money**

| Hole | Now |
|---|---|
| A server killed in the middle of thoughts forgot what they cost; the sum was written only afterwards | The most a thought can cost is written down, and pressed to the disk, before it is asked for. A killed server finds it paid in full |
| Two servers on one folder each had a purse of their own | They share one sum. Three real processes at once stayed under the end |
| The clock jumping ahead and back began the day and the month anew | Each day has its own file and is found again |
| An answer without a proper count of its tokens could turn the sum into something that is no number, and then nothing was ever refused again | Such an answer is paid in full |
| What came late, or got lost, was paid by a guess | It is paid in full, for the company may have charged it. Only what the company surely refused is free |
| The package tried again by itself, unseen by the purse | One try; a second only when the company said it was busy |
| `10,50` in the settings was read as nonsense and became 50 dollars | What is no number is nothing at all |
| A full or broken disk went on paying | It pays nothing, and everybody goes on by rules |
| One script could take the whole day's 4 dollars in some minutes | An hour takes a quarter of the day at the most; one address has 8 thoughts at once, all together 24 |
| A refused key, or a company that is down, was asked by every player again | It is left alone for five minutes, or for one |
| The updater tried each new version with the key and an empty purse | A trial has no key |

The month (50), the day (4), a party (0.50) and an address (1) are as they were. When a part is gone nobody is told; people go on by rules. Rar's usual thought costs about a hundredth of a cent, so 4 dollars are some 39,000 of them. That is a sum from the price list, not a bill.

**The room**

| Hole | Now |
|---|---|
| **One message with a thing where words belong stopped the server, for everybody.** Only with a key on | The rules answer it. Whatever else breaks costs only the one who sent it |
| Whoever was refused and did not hang up kept a place; 1,100 of those shut the house. The nginx before it hides this | They are hung up on |
| Pings without end cost nothing | They count as a flood |
| 25 addresses could hold all 500 parties with nobody in them | A party nobody ever came into makes room after two minutes |
| Somebody with a whole IPv6 net counted as thousands of neighbours | One net has four times what one address has, and one address's money |
| A friend in the party could be rude to Rar in your name, or send words of their own as a deed | A figure belongs to who goes by it, and only deeds of the game pass |
| Addresses stood in memory for a day beside what they had spent | Only prints of them, with a salt of the day |
| A crash wrote its message to the log, which may hold what somebody typed | The kind of fault and its place, nothing else |

**The words**

- What comes back was held to its length and to a few words nobody here says. Swearing, slurs, other alphabets and names of websites went through. Now they do not, also spelt `F u c k`, `sh1t` or with foreign letters that look alike.
- What is foul goes to no company: the rules answer it.
- What a player types could close the quotation marks it stands in. It cannot now. It never could choose a deed the game had not offered, and it never reaches another player: only the asker's own talk is sent.

**The key** is read once, taken out of the server's surroundings and handed to the package, which is told to log nothing. The tests look for it in the log and in every file. `live/compose.yaml` hands it on from `.env`; none means rules. A key with no folder to keep the purse in means rules too.

**The first screen** says that typed words may go to a company only when the server says that a key is on.

## The owner's six lines

They stand in [`server/live/README.md`](../../../../../tools/web-game/server/live/README.md), *People with minds: the key*, with the one line that takes it away. **The first is the most important: a spending limit at the company itself.** It holds where this purse cannot.

## The swimmer's tap

A player meets it. Two causes:

1. **The tap had to be the right one.** To somebody standing on the raft, a tap on the lower left of the phone meant walking, and one of more than a quarter of a second, or one that slipped a little, meant looking round. Of nine such taps 3 gave a hand while standing and 6 while rowing. (The ninth, with the other thumb down, was tapped wrongly by my own tool, so of 8 it is 3 and 6.) Now any short touch does, wherever it lands, also with the other thumb down.
2. **A quick tap came too early.** For about a third of a second after a fall the friend's figure stands some 30 m off on the other's phone, so nobody seemed to be in reach. That is what failed in the scene: 2 of 12 with the first cause mended. Now a tap is remembered for a second and a half.

**Since then:** the scene for two played 12 times on a busy machine, and the tap worked in all 12 (10 of 12 with the first cause alone mended). The ten taps: 10 of 10 standing, 10 of 10 rowing. The ten pulls of `pulls.mjs`: 10 of 10, three times. A missed tap is rare, so twelve is a good sign and not a proof.

New: `site/taps.mjs`, ten taps as thumbs really tap.

## What stays open, worst first

1. **Somebody patient can still spend the money**: 4 dollars a day, so the month's 50 in 13 days, or make everybody go by rules each day. They need four addresses and four hours a day. The purse caps it; it cannot tell a script from a player. A smaller day (`WEB_GAME_MINDS_DAY=1.6`) makes the month last.
2. **A mind can still say something unkind in clean words.** The gate knows words, not meaning, and English above all.
3. **Lines and parties can still be used up** by some 25 addresses at once; then newcomers play alone. Nothing here helps against a real flood of the machine; that is the front's or the provider's work.
4. **What friends say of themselves is passed on as it is,** names too. Each page believes only what it knows; since this round a foul name is read as *Somebody* by the others, by the same list of words.
5. **The parts of an hour, a party and an address begin anew when the server does.** The day and the month do not.
6. **The sum is by our price list.** If the company changes its prices, `prices.json` must follow. And whoever deletes the volume deletes what was spent.
7. **Who may use Docker on that machine can read the key.** They are as good as root there anyway.
8. The figure that stands 30 m off for a moment after a fall is still there; only the tap no longer minds. "The friend rows her" in the scene for two still fails now and then, when the raft has come ashore before he rows; that is the scene's timing.
9. No real answer of a real mind was asked for here, so what the company really charges was never compared with our sum. Do that on the first evening.

## What was run

| | |
|---|---|
| Tests | server 86, site, people, room and pipeline 73, crossing 45: all pass |
| Lint | no errors |
| The check of tool paths (`tools/work/tool-paths.test.mjs`) | **fails, and did before this work**: two old lines name files that are not there (`phone/returns.json`, `site/README.md`). Left alone |
| Scenes in browsers | `sea`, `beach` and `hands`, the people's `talks` and `mind`: every step yes. `land` 12 times: every step yes but once "the friend rows her" |
| The server as the image lays it, with a made-up key | starts, says that minds are on, writes its log without the key |
| `docker compose config` on the live file | no key: empty; a key in `.env`: handed on; a trial: empty, minds off |
| **Not run** | the images and the updater with real containers (no Docker here; the updater's tests pretend one), the caps' and the mountain's scenes, today's Windows and Mac browsers |

## Next

1. The curator brings this into `release/web-game`; only then the key.
2. On the first evening: compare `/minds` with the company's own page.
3. The friend's figure that stands far off for a moment after a fall.
