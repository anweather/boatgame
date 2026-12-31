# The crossing in the walking page (#1692)

From the cay to home and back on the core's raft and sea, alone or with friends aboard, inside the walking page. What was found:
`docs/research/experiments/1692-sail-on-the-page/together/README.md`.

```sh
git fetch origin pages/walk:refs/remotes/origin/pages/walk   # the towns come from there
node tools/walk-sail/make.mjs                    # the whole page into out/ (needs .NET 8); --rules or --files for a part
node tools/walk-sail/make.mjs --towns            # the same with the towns made here (tools/walk-page/out); then node tools/walk-page/publish.mjs "<what>" --sail
node tools/walk-sail/serve.mjs --two             # http://127.0.0.1:8160/ ; two windows are two friends (--bad: a bad line)
node tools/walk-sail/cross.mjs <folder>          # there and back by script, with pictures (--phone)
node tools/walk-sail/pair.mjs <folder>           # two browsers, one raft, a bad line: pictures from both sides, curves (--numbers, --fine)
node tools/walk-sail/two.mjs [curves.svg]        # the same in .NET alone, 8 s (--late, --lost, --stops, --swaps, --gone)
node tools/walk-sail/phone.mjs <folder>          # an upright phone by touches; how often the smoke is in sight
node tools/walk-sail/same.mjs 600                # .NET's raft and the page's, how far apart (--ashore: among shoals)
node tools/walk-sail/asked.mjs                   # how far she ends when the sea is asked less often
node tools/walk-sail/cost.mjs                    # milliseconds a frame, slowed four times too
node tools/walk-sail/strangers.mjs <folder> [--phone] [--was] [--last | --sails]   # (--last: the mast just gone; --sails: 300 m off) the first ten minutes for somebody who cannot hold a mouse or a phone; deed.mjs hands it a deed
node tools/walk-sail/loads.mjs                   # seconds until one can move, against the page that is online
node --test tools/walk-sail/*.test.mjs
```

The first ten minutes (waking, the raft made whole by hand, the squall, the oars, the dock) begin at The Cay by themselves; what was found:
`docs/research/experiments/1692-sail-on-the-page/the-morning/README.md`. After `#the-cay`: `,crossing` leaves them out (the scripts of the
crossing do), `,was` plays them as the game is without the mends, `,watched` shows at the end when each thing was first done (L at any time).

Before the squall: 240 m from the dock a small gust passes over her and is seen running on ahead, and in the last eight seconds
the light goes, the sail hangs and the ribbon on the mast lifts back (the game's `Sky/SquallSigns`, watched by `Rules/FirstSquall.cs`). On a phone one rows with one
thumb that says where to, as one walks, and the other looks (`Play/OarsInHand`); what was tried: `docs/research/experiments/1692-sail-on-the-page/second-morning/README.md`. Whoever has had the raft whole once gets a line under the palm, and everybody one under the first place in the list,
that begins beside the whole raft with no morning. `publish.mjs "<what>" --sail --on-top --over <commit>` lays the page on what is there, without force. A piece of a
place's data is at most 960,000 bytes, and its text a multiple of four long, as each piece is unpacked by itself (`cuts` in `make.mjs`).

| | |
|---|---|
| `Rules/` | C# run by .NET and the page alike: `Afloat` (boat, wind, ground, posts, painter), `Alike` (keeping two pages the same), `HerWord` (what is told of her), `Crew` (who has oar and rope), `Which` (which raft is one's own), `Deck` (feet, hands, water, looking past the sail), `OarInHand`, `LongMast`, `Lull` (the wind that turns), `SailSeen`, `Aboard`; `Trial`, `TwoTrial` |
| `Rules/FirstSquall.cs`, `Begins/` | the squall that takes the first mast; the beach's parts in one's hands and the first hand raised, turned into `begins.js` |
| `Told/`, `kept/` | .NET tells the crossing, the raft's faces and the beach's parts; what it told, kept, with the cay without the raft's parts (`kept/the-cay`: `caytold <build>/cay-told 1 bare`, `walk-page/make.mjs --only the-cay --again`, its two files copied here; again when home or the cay has changed) |
| `page/` | `voyage.js` joins it to the walk (`walk-page/page/main.js` asks for it at the cay, or when a raft is heard of at home); `mates.js` the others aboard; `worker.js` sails her; `water.js`, `veil.js`, `raft.js`, `arms.js` (one's own arms, and loose things), `farisle.js` draw; `morning.js` is the first ten minutes, with `ring.js` (the marks), `day.js` (the light), `beachseen.js` (the parts, the ghosts), `watched.js` (the strip) |

**The oar, the squall, and what else hands can do (brief 632):** on a phone the oar is where the thumb is and trails back amidships when it is let
go (`Rules/OarInHand.cs`); `?oar=stays` gives the other way, the game's own. The squall is seen half a minute before it strikes (`Rules/FirstSquall.cs`,
`page/veil.js`), and a sail taken down at the mast in time keeps the mast (`Afloat.furled`, told in `HerWord`'s `Furled`); under a sail that is down one
can take the oars, which is also how one goes back for a friend left ashore. Things drift by to haul in, hold, throw and catch (`page/drift.js`), a tern
comes along and knows of the squall first (`page/guest.js`), and a tap on nothing points there and calls. In the village the long mast is
carried to its crutches (`Rules/LongMast.cs`, `page/longmast.js`), and the party's server keeps who carried it.

**Whoever sails along (brief 695):** `page/along.js` has the three places one touch apart (the bow, where one is set down; the mast; the sail's rope), how far the sail lets one's own
eye through, letting the oar go, and asking the other to row. `page/reefs.js` lays a reef with one gap across every way out from home, drawn by the sea's `REEF` form and `page/breakers.js`; `page/puffs.js` lays the
gusts, by the sea's clock alone (`PUFFS`). Both forms are used only while such a thing is near. What they do to her is `Rules/Afloat.cs`: `Tends` (two at the sail or the oars, or a gust: a push of `Lends`), `OverReefs`.
A line that must be read on the first crossing too, where `says` is silent, goes by `tells_`.

**On from home (briefs 639, 659 and 675, the web game alone):** the town in the caps and the Smoking Mountain lie 640 m from home's dock, 60 degrees apart (`Ports` in
`page/ports.js`: a row a town). One wind out of home serves for them and for the cay, and draws round to the one she is nearest the bearing of (`Rules/Afloat.cs`, `Further`, `DrawsRound`). Their shapes on the horizon come
when home is reached (`kept/caps-far.json`, `kept/cone-far.json`, made by `node tools/walk-sail/far.mjs`; `page/horizon.js`, with the ship that is never reached), a town itself once she is on her way there, and the other
is then let go of. At the landings are the lamp line (`Rules/LampLine.cs`, `page/caps.js`) and the small furnace, the stones that float and the red lamps (`Rules/SmallFurnace.cs`, `page/cone.js`, `page/redlamp.js`).
Whoever has looked or pointed at a place is pushed off towards it, and the oar holds the course (`page/wish.js`, `Afloat.Chooses`); the ground of all places is asked, the highest counts (`page/bed.js`). The glass goes home with the raft and
hangs at the dock (`page/homeline.js`), the two shops have lamps (`page/vaultlamps.js`), and the mountain's sound is `tools/walk-page/heard/cone-landing.json` with the clips of `tools/walk-page/Heard`.
`node --test tools/walk-sail/caps.test.mjs tools/walk-sail/mole.test.mjs`; `node tools/web-game/site/try-caps.mjs <folder>` and `try-mountain.mjs <folder>` play them.
**The White Salt City (675)** lies 640 m straight out between the caps and the cay, too low to be seen: a lane of barges goes there and back (`page/saltlane.js`, where each is follows from the sea's clock), a white
glare lies over it, and its shape rises as one comes near (`low` in its row of `Ports`, `sinksBy` in `page/horizon.js`). Its own light is laid over the crossing's from 430 m on (`page/saltlight.js`). On its quay: the long saw
(`Rules/SaltSaw.cs`, `page/salt.js`), the tub that whitens a frond (`page/whitebough.js`), salt for the fire. `page/shapes.js` lays boxes, heaps and rods into one drawing.
`node --test tools/walk-sail/caps.test.mjs`; `node tools/web-game/site/try-caps.mjs <folder>` , `try-mountain.mjs <folder>` and `try-salt.mjs <folder>` play them.

Keys: click (or E) takes hold and lets go; A D the oar, W S the sheet; C sits, F points.
