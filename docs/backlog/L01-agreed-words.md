# L01. The project's words, agreed

Agreed by the user on 2026-11-16. The docs' own words had become hard to
follow ("insanely confusing"). This list is what the glossary and every doc
are rewritten to (L02), and what things in the code are renamed to (L03).

## Words the project made up, and what replaces them

| Was | What it is | Now |
|---|---|---|
| First breeze | The gentle wind that carries the first trip to the village | Starting wind |
| Wreck island | The small island a new game begins on | Starting island |
| Castaway | How a new game begins: shipwrecked, building a raft | The start |
| Jump | The four debug shortcuts that skip ahead | Skip point |
| Tour | The automated script that plays the game and prints numbers | Scripted run |
| Stretch | One section of that script | Test scene |
| Probe | The code that measures things during a scripted run | Measurer |
| Ring | The circle that shows what a hand is aimed at | Aim ring |
| Mark | The picture inside the ring showing what would be grabbed | Grab icon |
| Note | The picture and line a playtester saves with F10 | Playtest note |
| Keeper | The machine that owns shared things in a two-player game | Host |
| Strength | Wind on a scale of 0 to 6 | Wind level |
| Design | A boat type's numbers (size, weight, sail area) | Boat stats |
| Roller | A wave that crests and breaks coming in to shore | Breaking wave |
| Sign | The visible clue that warns of a danger | Warning sign |
| Store | Where the village keeps what is brought home | Storehouse |
| Wave bank | The fixed set of waves the sea is built from | Wave set |

## Sailing words

Use the plain version in docs and reports. The sailing word is given once
in the glossary, in brackets, and kept where the game itself would teach it
to the player.

| Sailing word | Plain version |
|---|---|
| Painter | Mooring rope |
| Bollard | Dock post |
| Halyard | The rope that raises and lowers the sail |
| Sheet | The rope that sets the sail's angle |
| Luffing | The sail flapping, not pulling |
| Leeway | Sideways drift |
| Draft | How deep the boat sits in the water |
| Polar | Boat speed table (speed at each angle to the wind) |
| Swamped, capsized | Full of water, flipped over |

## How docs and reports are written

- A task is named by what it does, with its number after: "the visible
  rudder (B36)". A decision too: "the no-chance rule (D2)".
- Say what the player sees or does first, then how it works if needed.
- Everyday phrasing: "in the intended direction", not "the way meant";
  "tied up", not "made fast"; "hidden until needed", not "put by";
  "stayed on the raft the whole time", not "aboard 100%"; "tilted as far
  as 27 degrees", not "tipped to 27 deg".
- Numbers and units stay.

## Done when (L02, the rewrite)

- `docs/GLOSSARY.md` uses the new words, in order, each in one or two plain
  sentences; a search of `docs/`, `CLAUDE.md`, `unity/CLAUDE.md`, `README.md`
  and `tools/` headers for each "Was" word (as a term) finds only this file
  and the log's history.
- `docs/backlog/LOG.md` is history and is left as it was written.
