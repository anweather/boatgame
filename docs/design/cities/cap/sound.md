# The town in the caps: what it sounds like

Describes `unity/Assets/Resources/TownSound/cap-landing.json` (what stands where, at which hours, how loud, how far), read by the
walk page (`tools/walk-page/page/sound.js`) and by the game behind `-town-sound` (`Sound/TownHearing.cs`, `TownSound.cs`; off).
Hours follow [days.md](days.md). Loud is the share of full loudness close by; a loudness half as big is 6 dB less.

| # | What | Where | When | Heard to | What it tells a player |
|---|---|---|---|---|---|
| 1 | The market: one far bed of many voices, and single voices at 15 stalls and 8 wells, all wordless | the Spore Market | a little by day, nearly gone noon to 3, full from 6 to 11:30 at dusk | 125 m, a voice 42 m | which way the middle of the town is, and that it is open |
| 2 | Quern stones, one turn in 1.2 s | in the spore mill | 7 to noon, 3 to 6 | 60 m | flour is made here; at work or at rest |
| 3 | Bridge boards knocking under someone's feet, end to end | the 10 bridges, up to 16 m overhead | by day now and then, every bridge 6 to 7:30 in the evening | 75 m | there is a way up there, and which way they walk |
| 4 | The hollow of a great cap, and a longer echo | under every great cap | always | under the cap | you are under a roof |
| 5 | Wind in the gills | overhead, under a cap | always, half at night | under the cap | how hard it blows |
| 6 | Drops off a rim | the edge of the cap you stand under | many after rain, a few by night and morning | 45 m | it has rained; where a cap ends |
| 7 | The brook and the pool | along the brook, the milky pool | always | 60 m | the way to fresh water and the Low Roots |
| 8 | Water at the quay | along the shore | always | 130 m | the way back to the boat |
| 9 | The adze on a cap, in bouts of 13 s | the boat slip | 7 to noon, 3 to 6 | 140 m | boats are built here |
| 10 | The inn: talk, cups, and the old song on drums of cap skin | in the inn | from 6, the drum to midnight | 45 m, the drum 80 m | where people are at night |
| 11 | Children | the 5 greens | 9 to 6, most before noon and at 5 | 80 m | homes are near; it is safe |
| 12 | The lantern works, small taps | the lantern works | 7 to noon, 3 to 6 | 45 m | lanterns are made here |
| 13 | Your feet: tuff, boards, moss, sand | under you | as you walk (on the page; in the game its own steps stay) | you | what you stand on |
| 14 | Many legs clicking in the litter, coming and going | 5 places in the wood west of the Low Roots | 9 at night to 5 | 95 m | **the giant centipede hunts there: do not go** |
| 15 | A moth cloud's hush, then the town asleep | the caps; everywhere | 6 to 9; from 9, full after half past midnight | round you | the day is over |

**No doors:** the town's doorways hang cloth. A doorway lets sound through; a wall does not.

**Where it is quiet, on purpose:** the whole town from noon to 3; any home, and most of all at its back wall; the queen's
ground at every hour, with only the hollow and the wind; the market after midnight, where at dusk you could not hear your feet.

## How it is heard

- At most **twelve at once**, the loudest. Which stroke, when and how high comes from the clock and the seed, never a roll:
  two players side by side hear the same board knock. No stroke is the same twice running.
- **Behind a wall** a sound is 9 dB quieter and dull, behind two 12 dB and a mutter (the game's own numbers for under water,
  `Muffle`). Within 3.4 m of a doorway it opens again. The walls are the drawn rooms; hills and stems do not yet stop sound.
- **Under the same cap** as the one who makes it, it is a quarter louder and rings longer.

## Its files, and how to make them again

The recordings, all public domain, and how each clip is cut from them: `docs/research/sound/cap-town.json`; credits in
`unity/Assets/Resources/SoundParts/CREDITS.md`; what the measures say: [`cap-town.md`](../../../research/sound/cap-town.md).

    python3 tools/sound/town.py fetch docs/research/sound/cap-town.json <recordings>
    python3 tools/sound/town.py make docs/research/sound/cap-town.json <recordings> <clips> [clip ...]
    dotnet run -c Release --project core/Islands -- cap-spots <spots.json>
    node tools/sound/town.mjs lay docs/research/sound/cap-town.json <spots.json> <clips> cap-landing
    node tools/sound/town.mjs page cap-landing
    node tools/sound/town.mjs twin cap-landing

## The next town

1. Write its list in `docs/research/sound/<town>.json`: about fifteen, each with its hours, its reach and what it tells.
2. Take what this town has that fits (voices, water, feet, wind); find free recordings for what is only there.
3. Write what its plan calls its places, as `core/Islands/CapSpotsTool.cs` does, and `lay` the list on them.
4. `measure` the clips, `walks.mjs` a walk of it at three hours, and mend what is too loud before any ear hears it.
5. `page <key>` for the browser; in the game, whoever lays the town hands its rooms and caps to `TownHeard.Here`.
