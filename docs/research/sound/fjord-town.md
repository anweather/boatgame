# The fjord town's homes, heard

Nobody has heard these yet. `fjord-town.json` is the list; `docs/design/cities/cap/sound.md` says how a town's list is made and laid.
Only the homes sound: the town's streets, quay and river are still silent.

| What | Where | When | Heard to |
|---|---|---|---|
| A wood fire | the stove or hearth of each of the 53 homes | from half past four, full at six, eleven and supper, embers after eleven | 16 m, through a wall hardly |
| A tall clock, a beat a second | the three homes that own one | always | 13 m |
| A board gives | every home's warm room, about every 19 s, more at night | always | 11 m |
| Wind at the boards | the same rooms, as hard as it blows | always, most at night | 9 m |

| Clip | From the real (they from each other) | Seam |
|---|---|---|
| fjord-stove | 3.4 (1.3) | 0.16 |
| fjord-boards | 5.9 (1.3) | - |
| fjord-wind | 7.8 (5.6): its rumble is cut on purpose | 0.4 |
| fjord-clock | made from numbers, for no public-domain clock alone was found | - |

A seam over 1 would click. The recordings are public domain, from archive.org's Radio Aporee; credits in `unity/Assets/Resources/SoundParts/CREDITS.md`.

    python3 tools/sound/town.py fetch docs/research/sound/fjord-town.json <recordings>
    python3 tools/sound/town.py make docs/research/sound/fjord-town.json <recordings> <clips>
    dotnet run -c Release --project core/Islands -- fjord-spots <spots.json>
    node tools/sound/town.mjs lay docs/research/sound/fjord-town.json <spots.json> <clips> fjord-town

**When this meets `feature/all-by-ear`:** there a thing that sounds is a row of `LivingDeeds.Things`. The rows it wants, with these clips put in a bank:
`Thing("fjord", "home", "fjord-stove", ...)`, `"fjord-clock"` and `"fjord-boards"`; the wind at the walls is that branch's own already.
Until then the town is heard through `TownHearing`, by whoever hands its rooms to `TownHeard.Here`: in play nobody does that yet, for this town or any other.
