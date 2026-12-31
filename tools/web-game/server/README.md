# The web game's room server

Carries who is where between the friends of one party, and keeps nothing of it: no accounts, no names. With a key it also has a mind asked for the game's own people. If it is given a folder it also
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
| `room-server.mjs` | HTTP and WebSockets, the counting, the letting go |
| `server.mjs` | starts it from PORT, HOST, ORIGINS, BEHIND_PROXY, HEARD, HEARS, and for the minds ANTHROPIC_API_KEY, MINDS, MINDS_FOLDER, MINDS_MONTH, MINDS_DAY, MINDS_HOUR, MINDS_PARTY, MINDS_ADDRESS, MINDS_OWNER |
| `minds.mjs`, `doors.mjs`, `purse.mjs`, `prices.json` | what a page of somebody seated asks about the game's own people (`think`), who answers it, what it may cost; the rules they go by are in [`../minds`](../minds/README.md) |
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

- **A party** is six signs from `34679CDFHJKMNPQRTVWXY` (86 million), made by the server. It is gone an hour after the last has left.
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

## The limits, and what a player sees at each

| What | How much | At it, the player sees |
| --- | --- | --- |
| people in a party | 8 | the ninth walks alone; the page may say the party is full |
| a seat kept for who dropped | 60 s | back in one's place; later too, unless the party filled up |
| a party after the last has left | 1 hour | an old link: alone; the page may say the party is over |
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
| thoughts from one address; in all | 40, then 2 a second, 8 at once; 24 at once | the rules answer |
| a company that fails four times running; that refuses the key | left alone a minute; five minutes | the rules answer |
| money for the minds | 50 dollars a month, 4 a day, a quarter of the day an hour, 0.50 a party a day, 1 an address a day | nothing: people think a tier less deep, at the end all go by rules |
| wrong secrets at `/minds` | 5, then 1 a minute | nothing |
| what was done with the game's people | 48 rows a party, one each 0.4 s | nothing |
| what is kept | 256 KB of words a day, 16 MB in all, 60 days | as for answers; a full disk too |

An address is an IPv4 address or the first half of an IPv6 one. Phones on one mobile network may share an address: 40 lines are five
full parties; raise `perAddress.connections` if the log's `refusedLines` is not nought.

What it cannot do: a program that is no browser can claim any origin, so the origin keeps out other sites' pages, not programs; the
limits are for those. Such a program can also tell false sums and false words. Whoever has the link is in, until the maker shuts it. What friends say is passed on as it is, for each page to believe or not
(`believed` in `friends.js`): the server only makes sure that it is an object, small enough and from somebody of the party.
