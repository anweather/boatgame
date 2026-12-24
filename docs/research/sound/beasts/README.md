# The animals' voices, from places that let a program read them (#99)

Nobody has heard these: they were chosen from pictures of the sound and by number. `before/` and `after/` have a short file a sound, its
takes one after the other (the seven of weather and water: 12 s of the bank). `before/` is the refused site's; delete it once it has been compared.

## Whether each place allows it (looked at 2026-12-24)

| Place | robots.txt | Terms | Used |
|---|---|---|---|
| archive.org | all robots allowed, but `/control/` and `/report/` | "Access to the Archive's Collections is ... granted for scholarship and research purposes only"; and: where "a Creative Commons or other license has been declared ... to the extent you trust the declaration and declarer ... you may use the content according to the terms and conditions of the applicable license" | yes: everything new here |
| nps.gov (the national parks) | allowed, but `/ns/`, `/search/`, `loader.cfm` | the sound gallery: "The files are in the public domain and may be downloaded" | read; its hens, rain, surf and brook run too short (the hens 5 s, with a hum) |
| commons.wikimedia.org | file and category pages allowed; `/w/`, `/api/` and `Special:` closed, and not used | each file its own licence | read; no file taken: the pig is CC BY, the cat CC BY-SA; the wind that was there stays (CC0) |
| bigsoundbank.com | the sounds' folder closed to all robots | not read | left alone |
| opengameart.org | names Claude among the refused | not read | left alone |
| xeno-canto.org | its robots file only | not read | not used (wild birds) |
| freesound.org | refuses | | not opened |

One thing is the curator's to weigh: archive.org's first sentence is narrower than a game; the second, about a declared licence, is what
this rests on. The field recordings are Radio Aporee's sound map, marked public domain by who recorded them; the film sounds are the USC
Cinema and Sunset Editorial collections, declared CC0 on archive.org. Neither declaration can be checked from here.

## What each is now

| Sound | Before | Now |
|---|---|---|
| Dog: bark | 2 takes of two dogs | 3 of one dog |
| Dog: shake | 2 | 2, a wet dog's |
| Dog: claws, tail, scratch | recorded | made of wood and noise |
| Dog: sigh | recorded | made: a breath let go |
| Dog: groan | 2 | gone: nothing as good was found (only growls, and a growl is a threat). He sighs as he lies down |
| Dog: snore | recorded | made, as a sleeping breath with a flutter in it |
| Hen: talk, squawk | 5, 2 | 5 (three places), 2 |
| Cock: crow | 3 of three birds | 3 of one bird, in a garden in Berlin |
| Goat: bleat | 2 | 3 of one goat |
| Pig: grunt | none | 5, while he waits at his bowl and eats |
| Pig: asleep | none | made: a lower, longer breath; no recording of a sleeping pig was found |
| Cat: mew | none | 2, of a cat in a street in Corniglia; once, when she comes to a fish, and never else |
| Sea, surf, light rain, heavy rain, stream, waterfall, fire (`-sound-3`) | 9 recordings, one site | 7 recordings; the sea from a sailing boat off Paimpol |

In a day (20 minutes), by the rules, on a fair day with nobody there: 8 crows, 31 of the hens' talk, 6 squawks, 11 bleats, 22 grunts, 7 sighs, 7 shakes.

## By number

- The seven banks beside the old seven, by T181's seven measures (its real sets are not on this machine, so this is not its score): six are nearest their own sound; the heavy
  rain is nearest the old waterfall (1.0, its own 1.3), a smooth steady downpour with fewer near drops. Light rain lies between the two rains.
- What it costs: the animals' takes 0.26 MB in the build (0.17) and 1.8 MB in memory once read (1.3); the made ones about 0.4 MB more. They are read when somebody first comes within
  220 m, not as the island is laid. The banks 6.3 MB in the build (4.8); the loops made from them are as long as before, so memory in play is the same.
- Nothing is asked for beyond its own reach (a breath 7 to 9 m, a crow 260 m).

## The other cock

With `-ears`, `LivingHeard` has a cock at dawn, one that answers from farther off, hens and a dog of its own. That code is on `feature/all-by-ear`, not here, so
`one-cock.patch` is the change for when the two are joined: at home with `-village-animals` those four go. Its test passed on that branch; the line that asks
`VillageAnimals.On` needs both branches and has not been compiled. All of that branch's `LivingSound` came from freesound too, and is not touched here.

## Made again by

```
python3 tools/sound/beasts.py fetch <folder>
python3 tools/sound/beasts.py make <folder>
```

The banks: `docs/research/sound/T181.json` has each recording's `download`; put them under `sound-refs/raw` by their `file` and run `node tools/sound/sound.mjs parts`.
