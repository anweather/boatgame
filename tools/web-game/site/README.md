# The web game's site: send a link, be on one raft

The first screen, the party's link and the way in beside a friend, laid round the walk and the crossing (`tools/walk-page`, `tools/walk-sail`).
The server it needs is `web-game/server`, the page's client for it `web-game/room/room.js`. What was found:
`docs/work/reviews/web-game/site/README.md`.

```sh
node tools/web-game/site/make.mjs                 # into out/, 40 s; the first time, and when the game's code has changed, the seven places too (.NET 8, Python with Pillow, 4 min)
node tools/web-game/site/make.mjs --speed         # into out-speed/: the speed test alone, with no server (page/alone.js)
node tools/web-game/site/serve.mjs                # http://127.0.0.1:8170/ with a stand-in room: any two browsers here are two friends (--bad)
node tools/web-game/site/serve.mjs --server 8090  # the same with the room server that listens there
node --test tools/web-game/site/*.test.mjs        # no word of another place in any made file, unpacked too; what a party believes
node tools/web-game/site/try.mjs <folder>         # played by unseen browsers, a picture of each step from both sides (--part beach|sea|land|phone|hands|been|ends|squall|back|mast)
node tools/web-game/site/try-caps.mjs <folder>    # from home to the town in the caps and back, and the lamp line, by two, one, and who comes later (--part sails|lands|back|village)
node tools/web-game/site/try-minds.mjs <folder>   # the people with minds, by rules and by a mind behind a folder (--part loth|pilot|blower|words|both|aside|overheard|typed|talks|mast|crosses|beached|mountain|lamp|word|widow|sea|comes|gift|two|again|mind|jokes, and evening, ten minutes, by its name alone)
node tools/web-game/site/try-talk.mjs <folder> --part slow|ahead|greets|friend|knock   # how a talk feels with a mind that takes 1, 4 and 9 seconds; an answer and a greeting thought ahead; a knock-knock tapped and typed (20 to 50 s each)
node tools/web-game/site/try-regard.mjs <folder> --part rar|loth|back   # what one is to them: the same talk by five players, with what their bodies do and the moment put to the mind; and back on another browser (3 min; --player rude: one alone, 40 s)
node tools/web-game/site/try-matters.mjs <folder> --part doors|late|tries   # closed doors seen and felt, the earned choice tapped and typed, silence and walking off, the one that comes due late, and twenty-six tries to talk a door open (a minute each)
node tools/web-game/site/try-beach.mjs <folder> --part stones|comes|last   # small things near by stay, six on one beach, the world one was in last
node tools/web-game/site/try-mountain.mjs <folder> # to the Smoking Mountain: the way, the furnace by two and by one, the stone, the red lamp, who comes later, the glass hung at home (--part sails|fire|small|later|home)
node tools/web-game/site/try-salt.mjs <folder>   # to the White Salt City: the barges, the saw by two and by one, the bough, the fire, Rar (--part sails|saw|small|later|rar)
node tools/web-game/site/try-tied.mjs             # the raft stays at the dock when whoever sailed her steps off and a friend is still aboard, four times
node tools/web-game/site/try-asleep.mjs           # one of two at sea sleeps at the oar (a locked phone) while the friend sails on: awake, they are still on one raft
node tools/web-game/site/try-evening.mjs <folder> # an evening stays one for both: in every town, sitting together, coming by the link, opening the page again (--part towns|ashore)
node tools/web-game/site/try-signs.mjs <folder>  # pointing, how many things stand on the screen, seven screens with a notch and the left hand, words on white and pink (--part points|cries|counts|screens|words)
node tools/web-game/site/try-worlds.mjs <folder> # play, close, the server begun again, back "the next day": ashore, at sea, half lashed, two friends, the list and another phone (--part ashore|sea|lashed|friends|list)
node tools/web-game/site/try-common.mjs <folder> # the common world: who is told of whom, a morning and a raft each, a full one and the next, back the next day (--part lands|rafts|full|back|talks|water|beside|calls|waits)
node tools/web-game/site/try-menu.mjs <folder>   # the menu on a phone and a computer: Esc, the way back, the sound, the rows, the signs' words and the long press
node tools/web-game/site/menus.mjs <folder>      # pictures of the first screen and every page of the menu, as a phone, a phone on its side and a laptop see them
node tools/web-game/site/signsheet.mjs <picture> # every round sign with its word (--bare: without, for a stranger to guess)
node tools/web-game/site/try-six.mjs <folder>    # seven browsers and one raft: six get on, the seventh does not, the last place, the way back (a minute)
node tools/web-game/site/six-things.mjs <folder> # six phones on one raft: what each has to do, and that no button lies over a face or another (a minute)
node tools/web-game/site/six-seen.mjs <folder>   # six on deck in pictures (--phone), or what they cost a frame (--costs)
node tools/web-game/site/crowded.mjs <folder>    # a phone's page among 1 to 50 on one dock: triangles, draws, milliseconds of script
node tools/web-game/site/try-along.mjs <folder>  # whoever sails along: the bow, the mast and the sail by one touch, the reef and its gap, a gust, how much faster two are, the mast gone (--part bow|reef|gap|gust|sail|mast, and minutes, a picture every 20 s, by its name alone)
node tools/web-game/site/pulls.mjs <folder>       # ten friends in the water, each got out by one press, line 150 ms late (a minute)
node tools/web-game/site/taps.mjs stands          # ten taps as thumbs really tap, for a friend in the water (rows: the helper rows her)
node tools/web-game/site/strangers.mjs <folder>   # two phones played by a file of deeds, the clock standing still while either thinks: for a trial by somebody who knows nothing (--oar stays: with the oar that stays where it is left; --whole --sea: both aboard at once, out on the first crossing)
node tools/web-game/site/speeds.mjs <folder>      # the speed test to its end, in the site and alone, a minute and a half
node tools/web-game/site/try-told.mjs <folder>    # two browsers answer and are heard; one is put out (a minute)
node tools/web-game/site/times.mjs                # seconds until one can move, at 10 and at 3 Mbit/s
node tools/web-game/site/beach.mjs                # the picture behind the first screen, taken again
```

`try.mjs` and `times.mjs` want the server with `npm ci` run in it, in `web-game/server` or, while that is on its own branch:
`git archive origin/feature/web-game-server tools/web-game | tar x -C tools/web-game/site/build`. Run two parts at once at the most: each draws in software.

| | |
|---|---|
| `make.mjs`, `cut.mjs` | what goes into `out/` and what is left out; a made file that names another place stops it |
| `places.json` | our seven places in their own words, and three lines of the villagers that hinted at the story, said otherwise |
| `page/start.js` | the first screen, joining, sending the link, who is here, the phone's ways, the question at the end |
| `page/menu.js` | the one menu behind the three lines: its three pages, how it opens and shuts, the sound on or off; a new row is a button in `index.html` and its word in `says.js` |
| `page/nearby.js` | "wave" over a friend and "sit down", which stand in the world and not in the menu |
| `../../walk-page/page/says.js` | every sentence the page shows, and the word under each sign: change a word here, once (`says.test.mjs` holds the rules) |
| `../../walk-sail/page/signs.js` | how long a sign keeps its word: until used three times, then a long press says it |
| `page/fast.js`, `page/alone.js` | the speed test: in the site at `#speed`, and as a page of its own |
| `plainfolk.mjs` | the plain figure that stands for a friend until the people are here |
| `page/common.js` | the common world: who is there in words, its hour, which raft has room, whose morning one shares |
| `page/worldlist.js` | the worlds this browser has the keys of: the list, their names and signs, what is asked of the server |
| `page/stood.js` | where one last stood, which is where one comes back to: the raft where she lies, or the last dry place |
| `page/comeback.js` | what a page tells of its world while one plays, and how all of it is laid again |
| `page/party.js` | codes, names, who is where, beside whom one wakes |
| `page/minds.js`, `hold.js`, `overhears.js`, `keeping.js`, `hand.js`, `soul.js`, `walker.js`, `beside.js` | the people with minds: what happens and whom it concerns; which page moves them when several play; Rar and Kas as pairs of hands more; the villagers; their legs; the mark and the three things by the thumb (`?minds=0` leaves them all out) |
| `page/desk.js` | never more than three things on the screen besides the thumbs': which stay and which wait. Where they may stand, and which hand walks: `screen.js` in the walk; the mark of who points: `looks.js` in the crossing |
| `page/told.js` | `told()`: what somebody would do next, sent to the server if it hears, else kept on their own device |
| `page/went.js` | how far a visit came, and the seconds under 30 frames, for the server's sums |
| `page/without.js` | stands in for the parts only other places need |

**On a host:** serve `out/`; `/` and `/p/<six signs>` give `index.html`, never kept; every other file has its print in its name and may be kept for
ever; `.br` and `.gz` lie beside it. `/party`, `/heard` and `/room` go to the room server. Under a folder: `make.mjs --base /boat/`.
**Which version:** `make.mjs` puts the commit checked out (or `--commit`, `--date`) into `/version`, small under the closing question, and with what players say.
**In the walk:** `main.js` asks for `window.walkSite`; without it the walking page is as it was.
**The made files** go to the branch `pages/web-game` by `tools/web-game/pages/lay.mjs --commit "what is new"`.
