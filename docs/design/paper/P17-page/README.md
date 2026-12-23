# P17 as a page: the host nobody needs

[P17](../P17-the-silence-in-the-song.md)'s play with no host, scissors or printer, for a crew of one to three round one screen, or on a call with one of them sharing it. About half an hour.

**Do not tell a crew anything on this page.** Send them one address and no more. One crew gets one ending, another crew the other:

| | Open |
|---|---|
| A line comes with somebody | `index.html#a` |
| The same line is cut in a stone | `index.html#b` |

It opens from the folder by a double click, or from any plain web host. It asks nothing of any other host, and it keeps and sends nothing: at the end the crew presses **Copy it all** and sends you its log. The small letter after the crew's names there says which play it was. An address with no ending plays the first.

## What to do with a log

Mark each reason **S, P, L, C** or **?** as P17 says: the page does not, for the crew would see it. The questions of P17's "Take it, or don't" can then be answered, but for three things a page cannot hear, so ask the crew afterwards:

- the first time anybody asked about the silence, and in what words;
- whether anybody hummed;
- what they said to each other that they did not type.

## Where the page had to choose

- **The start counts as a landing at home:** the crew has one coin when it leaves the first fire.
- **East can be sailed from anywhere,** and takes no steps of the evening.
- **"Stay here tonight"** ends an evening early, as a crew at a table would.
- **After the first evening the fire can be left** before the song is over, unless somebody is about to sing for the first time. The log then still lists every line that would have been sung.
- **Two people hold the first line.** If both come, the second sings it alone on their first night, and both together after.
- **The small "?"** answers with the host's one sentence, and the log counts it.
- **A singer draws breath before a silence.** Nobody hums. After that breath there is only the fire.

## What is in it

`words.js` the cards, `rules.js` the rules, `fire.js` the song at the fire, `page.js` the evening's course, `chart.js`, `pictures.js` and `sound.js` what their names say. `sounds/` holds the clips as scripts, since a page opened from a folder may not read other files.

`making/` makes and checks it again:

| | |
|---|---|
| `Voices/` | the voices, by the game's own singing program, built against a checkout of `feature/1628-song-and-storm-heard`: `dotnet run --project making/Voices -c Release -p:Song=<checkout> -- <wavs>` |
| `sounds.py` | makes every line equally loud and writes `sounds/`: `python3 making/sounds.py <wavs> sounds` (numpy, scipy, ffmpeg) |
| `people.py` | the people, by the figure makers of `feature/149-nine-peoples`: `PEOPLE=<its making folder> python3 making/people.py <renders> 32 <shot> ...` (bpy) |
| `pictures.py` | lays them over their dusk, and readies the benches' pictures listed in it |
| `rules.test.mjs` | P17's rules held to the paper: `node --test making/rules.test.mjs` |
| `play.mjs` | five whole crews on two screens, every screen pictured and checked: `node making/play.mjs <folder>` |
| `listen.mjs` | records what the page plays at a fire and measures it: `node making/listen.mjs` |

The benches' pictures came from `feature/home-village-made`, `feature/149-villages-alive`, `feature/ship-made`, `stack/1223-places`, `feature/quarter-cone`, `-rookery` and `-chalk` (the empty slip), `feature/1625-evening-door`, `feature/1028-fjord-town-b` (the farm) and `develop`'s `docs/golden` (the hermit's hut, the wood).
The letters are Alegreya, Amatic SC and Caveat, all under the SIL Open Font License, kept in `fonts/`.
