# The web game's room server

Carries who is where between the friends of one party, and keeps the world they play in (690): no accounts, and of what players type only names. With a key it also has a mind asked for the game's own people. If it is given a folder it also
hears what players say of the game and how far they come, without who they are. Two packages: `ws`, and `@anthropic-ai/sdk`, which is loaded only where there is a key.
The page's side is [`../room/room.js`](../room/room.js). How to put it up and take it away: [`PUT-IT-UP.md`](PUT-IT-UP.md).

```
cd tools/web-game/server && npm ci && cd .. && node --test       # the tests, ten seconds
PORT=8090 node server.mjs                                       # here, for pages served at the very same host and port, or:
ORIGINS=http://127.0.0.1:8160 node server.mjs                   # for pages served elsewhere
HEARD=/tmp/heard PORT=8090 node server.mjs                      # and hears (HEARS=0 turns it off)
node heard.mjs /tmp/heard                                       # what it heard, one short page
node trial.mjs [answer.json] --seconds 60                       # a crowd: 50 parties of 4, bad lines, a flood, a new start
node --import ./tools/web-game/room/over.mjs tools/walk-sail/pair.test.mjs     # from the root: the page's own tests over the real room
```

| File | What |
| --- | --- |
| `limits.mjs` | every number, and the bucket they are counted with |
| `parties.mjs` | the rules, with no socket: codes, seats, rooms, silence |
| `hears.mjs` | what is believed of what a page tells, and how it is kept |
| `heard.mjs` | reads it |
| `world.mjs`, `worlds.mjs` | what a kept world is and what is believed of a page; its file on the disk |
| `learnt.mjs`, `standing.mjs`, `ties.mjs` | what the people have learnt of a player, in that player's own entry of the world, and what of it is believed; what a deed, a tone and a talk add to it; who came with whom |
| `matterskept.mjs` | what was opened of the people's matters, in each player's own entry: which, when, by which way (`../minds/matters.js`) |
| `errands.mjs`, `errandkept.mjs` | the one errand of a world: who is sent, the plan of a mind, the clock that ends the steps, what each page is told; what of it is believed when a world is read |
| `steering.mjs` | which words the minds are given: the image's, or those of `MINDS_WORDS` |
| `commons.mjs` | the common worlds: which they are, and into which one comes |
| `nears.mjs` | how often one of a crowd hears another |
| `crowd.mjs` | how many can be in one world: bytes, lateness, processor, memory |
| `asks.mjs` | what a browser asks of the worlds it has the keys of |
| `room-server.mjs` | HTTP and WebSockets, the counting, the letting go |
| `server.mjs` | starts it from PORT, HOST, ORIGINS, BEHIND_PROXY, HEARD, HEARS, WORLDS (`HEARD/worlds` if not said, 0: none are kept), and for the minds ANTHROPIC_API_KEY, MINDS, MINDS_FOLDER, MINDS_MONTH, MINDS_DAY, MINDS_HOUR, MINDS_PARTY, MINDS_ADDRESS, MINDS_COMMON, MINDS_PERSON, MINDS_OWNER; COMMON=0: no common world |
| `minds.mjs`, `doors.mjs`, `purse.mjs`, `prices.json` | what a page of somebody seated asks about the game's own people (`think`), who answers it, and sentence by sentence as it comes (`says`), what it may cost; the rules they go by are in [`../minds`](../minds/README.md) |
| `pages.Dockerfile`, `live/` | the made site as an image; the install that keeps itself up to date |
| `badline.mjs`, `trial.mjs`, `trial-server.mjs` | a bad line, a crowd |

## What the site does with it (610)

- `POST /party` answers 201 with `{"party":"K7QM4X","keeper":"..."}`, or 429 or 503 when there are too many; `await window.partyLine.make()` is the same.
- `room.js` as an ordinary script once the code stands in the address (`/p/K7QM4X`, or `/boat/p/K7QM4X`: then `/boat/room` and
  `/boat/party` are asked, and the front takes `/boat` off). Loaded with no code it gives no room and the page is whole alone.
- `onPeers(h, ended)` and `onConnection(h, ended)`: `ended` is called once, for good, with `{ code: 'not_permitted', message }`, the
  message being `full`, `gone`, `refused`, `shut` or `out`.
- `window.partyLine.onState(h)`: `alone`, `coming`, `in`, `away` (it comes back by itself), and for good `full`, `gone`, `refused`, `shut`, `out`.
- `window.partyLine.makes` (this window made the party), `.shut`, `.putsOut(peer)`, `.shuts(true or false)`, `.onDoor(h)`.
- `window.partyLine.leaves([who, who])` says who carried the long mast to its crutches (a figure's number 0 to 7, the second -1 if one was alone); `kept`, `onKept(h)`: what the party has left there, the newest ten. It lies as long as the party stands (an hour after the last has gone), in memory alone, one in eight seconds at the most.
- `GET /version` answers `{"commit":"...","date":"..."}` (from WEB_GAME_COMMIT and WEB_GAME_DATE, which the image carries), or 404; from outside the site's own `/version` answers the same.
- `GET /heard` answers `{"hears":true}` or `false`, with `"minds":true` beside it when a company answers for the game's people (the first screen says so then and only then); `POST /heard` takes `{"t":"told",...}` (a face, words) and `{"t":"went",...}` (how far a visit came).

## How it goes

- **A party** is six signs from `34679CDFHJKMNPQRTVWXY` (86 million), made by the server. With no world kept it is gone an hour after the last has left.
  Unknown codes are refused, but for a server's first hour: it cannot know then which parties stood before it began again.
- **The same one again:** the page keeps a secret of 128 bits in its window's storage and shows it to the server alone. What
  the others see is a hash of it and the party's code, so even a server that began again knows them as the same one.
- **Beats:** every line gets one each 15 s. A line with nothing heard for 2 s is asked (a ping the browser answers by itself, also behind
  other windows); after 4.5 s without a word the others are told; after 15 s it is closed; after 60 s the seat is free.
  The page asks the server after 4 s without a word and takes the line for dead 4 s later, or 1.5 s after the phone wakes.
- **Too much is dropped, then closed:** of what comes faster than allowed only the newest is kept and sent when its turn comes, so
  the others always end with the truth; 300 dropped words close the line.
- **Words are gathered:** what one person is owed waits up to 30 ms and goes as one message (alone or as a list). The sending is most of
  what the server does.
- **Who may not stay:** the maker's right (`keeper`) is a hash of the code with the server's own secret; it stays in the window that made the
  party. Putting somebody out also shuts the link: then only who has been in the party may come, and never the one put out. The maker's
  page remembers who is out and tells it to a server that began again. If the link is opened again, the one put out is still known in the
  same browser, but not in another one.
- **What is told** is taken apart at once into sums of a day (`counts-<day>.json`): nothing says that two of them were the same person. Words are a
  line each in `told-<day>.jsonl`: `at` to the minute, `face`, `words`, `where`, `after` (the last stage reached), `minutes`, `people`, `phone`, `version`.
  A page tells only what is new since it last told, when it is put away, for a phone may never come back to say goodbye.
- **The money** is taken out before a thought is asked for, the most it can cost, and written to `purse-<day>.log` (a sum a line, in billionths of a dollar; pressed to the disk first). Afterwards the difference is given back.
  What came late or got lost stays paid in full. Whoever reads the file counts the same: a server begun again, a second one on the same folder, a clock set back. A folder that cannot be written pays nothing. The hour's, a party's and an address's parts are in memory alone and begin anew with the server.
- **A slow reader** gets the newest of each friend when it has read what waits, not everything in between.

## Kept worlds (690)

- **A file a world**, `/heard/worlds/<code>.json`, some 1 to 10 KB: written beside itself, pressed to the disk and then moved into its place, at most every 5 s while somebody plays, at once
  when the last one leaves and at SIGTERM. A minute after the last one it is out of memory; of all worlds only code, size and day are held (20,000 of them: 15 MB).
- **Born** after six seconds of play by somebody with a key. The list, the word for another phone and the rest go by `POST /party` with a body (`t`: `worlds`, `off`, `names`, `lends`, `brings`), so that no front has to be changed.
- **Who is of the crew:** a page that says `crew` (a secret of 128 bits the browser made for this world) in its hello. The disk has only a hash of it. The same secret on a second phone is the same person; in two windows at once the second is a guest.
- **What pages tell** (`keep`): each its own place, hand and figure; whoever has the raft, the raft; the first of those there, the hour, the morning, the long mast, Rar and Kas. What was hung and what was done with people the server knows already. `world.mjs` takes it all apart into numbers and known words.
- **What the people have learnt of a player** (725, format 3) lies in that player's own entry and nowhere else (`learnt.mjs`): `regard` (tone and company, with each), `stats` (counted by the game), `day` (what was seen of it), `notes` (three a person, twelve in all, 18 words each at most, made by the small model when a talk is over and looked at by `../minds/notes.js`), `marks` (what has been said to them already). It is told to that player's page alone, and the notes to no page at all. It goes with the entry.
- **What a page tells of it:** `saw` (a thing of the day from the list both know), `over` (one has turned away from a talk); it is told `regard` when a companion's deed changed how one stands.
- **Errands** (726, format 4) lie in the world itself: `errand` (the one under way: its steps with their times), `fetched` (what was taken up and where it is), `tales` (what is still to be told, under the one it is for), `outings`, `came`. All of it in the tools' own words; what was typed for it is read once for the plan and kept nowhere.
- **A page** sends `errand` with `do`: `go` (answered by `sent`), `back`, `told`; everybody is told `errand` at each new step, with the server's time in it, and nothing in between: where he is follows from the clock.
- **A damaged file** is put aside as `.sick`, and `.before` is taken (as it stood when it was last opened, or up to ten minutes ago); with neither, the link leads into a fresh world. It is counted (`worldFailed`, `lostWorlds`).
- **Formats:** `v` is the format written, `least` the oldest that may open it. Add a field: raise `v` alone; an older server carries what it does not know along untouched. Change the meaning of one: raise `least` too; the newer server
  then leaves `<code>.least<n>` for the older one, which plays that and puts the newer file aside. **With each new format add its file to `kept/`** (`world-<v>.json`); the test opens them all.
- **Gone** 90 days after it was last played (found so twice, an hour apart, for a clock may be wrong), or when the last of the crew takes it off their list.

| What | How much | At it, the player sees |
| --- | --- | --- |
| worlds in a browser | 12 | "Twelve worlds are the most here. Take one off the list first." A thirteenth by a friend's link is played and not listed |
| bytes a world | 200 KB | nothing: of who was away longest only the wishes granted are kept |
| all worlds together | 500 MB, 50,000 | "There is no room to keep this world just now. It lasts as long as somebody is in it." Those that are there go on |
| the crew of a world | 32 | whoever was in it under five minutes, longest ago, makes room; if there is nobody such, the new one plays and is not kept |
| rafts of a world | 4 | the one told longest ago is not kept |
| new worlds from one address | 24, then 24 a day | as for no room |
| asking for the list and the rest | 60, then one in 2 s | the list is a little old |
| words for another phone | 10, then 10 an hour; good once, 10 minutes | "That did not work. Try again in a minute." |
| wrong words | 5, then 1 a minute; 60 in all, then one in 2 s | "That word is not good any more." |

## The common world (698)

- **Whoever opens the plain address comes into it.** `{"t":"worlds","all":[...],"common":true}` answers `common` beside the list: its code, who is there (names and places, told to anybody), how many it takes, and whether the asker was in it. The first who asks makes it.
- **A full one** has the next beside it; `not` names one that is not wanted. One's own is given again when there is room, before another. They are never cleared away, and their order stands in `common.json`.
- **What is whose:** the first morning and its hour are each player's own (`dawn` in what a page tells of itself); what is remembered of one, wishes, birds and the place one stood too. The rafts, the ten newest masts, lanterns, floats and slabs, Rar and Kas are everybody's.
- **The hour** goes by the server's clock, an hour round (`site/page/common.js`); neither the slider nor sitting down moves it there.
- **What comes back by itself:** a mast dropped somewhere after five minutes, Rar or Kas left behind after four with nobody by them, both after ten when nobody is there at all; a raft at a dock (and at the beach) twelve seconds after the last has sailed off.
- **Putting out:** nobody is the maker. Half of the others must want it, two at the least, each two minutes there; then it is for a day. It holds a browser, not a person who empties its memory.
- **The far ones are heard less often** (698, in every world): the raft one is with and the five nearest at every word, the rest within 90 m five times a second, in the same town or within 400 m at sea 2.5 times, elsewhere once a second; whoever steps aboard, ashore or into the water is heard at once by all. 16 on one dock: 33 KB a second to each and not 59.
- **Its crew** may be 200, the longest away makes room; the first 32 stand in `crew`, the rest in `more`, which an older server carries along untouched.

## The limits, and what a player sees at each

| What | How much | At it, the player sees |
| --- | --- | --- |
| people in the common world | 16, of them 8 from one address | the next is open, and says so |
| people in a party | 8 | the ninth walks alone; the page may say the party is full |
| a seat kept for who dropped | 60 s | back in one's place; later too, unless the party filled up |
| a party that is not kept, after the last has left | 1 hour | an old link: alone; the page may say the party is over |
| parties at once | 500 | no new party can be made: "try again later" |
| lines at once | 1000 | friends do not appear; it goes on trying by itself |
| what a page says of itself | 4 KB | nothing: the page's call is refused (it says about 0.3 KB) |
| words a second, each | 30 (30 at once) | friends see them a little less smoothly |
| bytes a second, each | 40 KB (80 at once) | the same |
| other asks (rooms, beats), each | 2 (12 at once) | nothing |
| words dropped before the line is closed | 300, filled by 10 a second | friends vanish, and are back after 10 s |
| rooms at once, each | 6 | nothing: the page uses 2 |
| parties when 500 stand | one nobody ever came into, two minutes old, makes room | nothing |
| IPv6 addresses of one net (the first 48 bits) | together four times what one may | as for one |
| pings and pongs nobody asked for | as dropped words | nothing |
| lines from one address | 40 | friends do not appear; it goes on trying |
| new lines from one address | 60, then 1 a second | the same |
| new parties from one address | 20, then 20 an hour | "try again later" |
| a wrong code; a flood | costs 20 new lines | three guesses, then one in 20 s |
| no hello | 5 s | nothing |
| people put out of one party | 32 | nothing: the 33rd stays |
| answers from one address | 10, then 10 an hour | "That did not arrive. Try again in a minute." |
| answers in all | 100, then 100 an hour | the same |
| pages telling how far they came, one address; in all | 60, then 6 a minute; 600, then 10 a second | nothing: they are missing in the sums |
| one message told | 4 KB, 300 letters | the box takes no more |
| thoughts asked for, each | 8, then 0.4 a second; one at a time | the rules answer |
| thoughts asked ahead, each | 6, then 0.25 a second; one at a time, and none when the purse runs low | the tap asks itself |
| thoughts from one address; in all | 40, then 2 a second, 8 at once; 24 at once | the rules answer |
| a company that fails four times running; that refuses the key | left alone a minute; five minutes | the rules answer |
| money for the minds | 50 dollars a month, 4 a day, a quarter of the day an hour, 0.50 a party a day, 2 an address a day; in the common worlds 3.20 a day for all of them together and 0.65 a person | nothing: with a quarter left of a party's, a person's, an address's or the hour's the large model gives way to the middle one and at a twelfth that to the small one, with a quarter left of the day's or the month's people think a tier less deep, at the end all go by rules |
| wrong secrets at `/minds` | 5, then 1 a minute | nothing |
| what was done with the game's people | 48 rows a party, one each 0.4 s | nothing |
| what is kept | 256 KB of words a day, 16 MB in all, 60 days | as for answers; a full disk too |

An address is an IPv4 address or the first half of an IPv6 one. Phones on one mobile network may share an address: 40 lines are five
full parties; raise `perAddress.connections` if the log's `refusedLines` is not nought.

What it cannot do: a program that is no browser can claim any origin, so the origin keeps out other sites' pages, not programs; the
limits are for those. Such a program can also tell false sums and false words. Whoever has the link is in, until the maker shuts it. What friends say is passed on as it is, for each page to believe or not
(`believed` in `friends.js`): the server only makes sure that it is an object, small enough and from somebody of the party.
