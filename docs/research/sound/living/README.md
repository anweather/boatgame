# Home and the towns by ear (`-ears`, brief 225)

Nobody has heard any of this: it was made by an agent, which cannot hear. What follows was measured, or said by a trained
listener (the Audio Spectrogram Transformer over AudioSet's names, CLAP for how near a sound lies to words). The user's ears
are the judge: `docs/design/studies/towns-and-voices-by-ear/`.

## What one hears now, and with `-ears`

Today a village and every great city make no sound of living at all: the village's fire, the wind and the surf, the same
at noon and at midnight. (`TownHearing`, 62 places in the town in the caps, is on another branch, for that town only;
`HomeVillageHeard`, named in the brief, was never written.)

How loud the place's living is, over the wind, the surf and the fire together (dB, the ears' own scale; the wind 2.6 m/s):

| Town | Market, 10:00 | Market, 12:30 | Works, 9:30 | Lane, 19:30 | Quay, 5:30 | Lane, 2:00 |
|---|---|---|---|---|---|---|
| bone | -41 / -38 | -44 / -40 | -23 / -38 | -42 / -40 | -58 / -29 | -46 / -40 |
| cap | -38 / -38 | -38 / -40 | -29 / -38 | -45 / -40 | -63 / -29 | -47 / -40 |
| chalk | -38 / -38 | -42 / -40 | -38 / -38 | -44 / -40 | -60 / -29 | nothing |
| cone | -33 / -38 | -44 / -40 | -29 / -38 | -48 / -40 | -64 / -29 | nothing |
| giant | -41 / -38 | -42 / -40 | -28 / -38 | -40 / -40 | -29 / -29 | -45 / -40 |
| hulks | -38 / -38 | -40 / -40 | -26 / -38 | -44 / -40 | -35 / -29 | -45 / -40 |
| rookery | -36 / -38 | -36 / -39 | -22 / -29 | -39 / -40 | -23 / -29 | -71 / -40 |
| salt | -45 / -38 | -49 / -40 | -24 / -38 | -49 / -40 | -27 / -29 | -53 / -40 |
| stilt | -38 / -38 | -41 / -40 | -28 / -38 | -26 / -40 | -26 / -29 | -48 / -40 |

**Where one sees a town and hears little:** the markets, for hardly anybody is there. Within 60 m of the middle, by the
people's own days: the salt city nobody at any hour, the cap town two, the cone city ten in the morning and four at noon;
only the cliff city is full (sixty-nine). That is the crowd's to mend, not the sound's.

**Which towns sound alike** (the listener's own closeness, 1 the same; no town has anything of its own today, so all are one):

| Where | Mean of all pairs, first round | Last round | Still the closest |
|---|---|---|---|
| market | 0.82 | 0.74 | bone and giant 0.94, rookery and stilt 0.91 |
| evening lane | 0.93 | 0.84 | bone and cone 0.98, cap and salt 0.98 |
| works | 0.71 | 0.75 | cone and giant 0.92, cone and hulks 0.90 |

**The lane at night lies under the wind**, in every town: a sleeper, a cough or a baby now and then, 6 dB or more below the
wind in the ears. The lee of the walls (brief 224) is what would let it be heard; nothing was pushed up for it.

## The three of each town

| Town | Its own |
|---|---|
| bone | a rasp on bone, thick oil at the try-works, baleen slats |
| cap | a quern, drips off the caps into a basin, steps on a rope bridge |
| chalk | sheep on the downs, the wool hall's bell as the market opens and closes, the windmill |
| cone | stone knapped, a hammer on an anvil, steam |
| giant | the girths' rope, a breath far below, shed scales stacked |
| hulks | hulls grinding, the pump, a caulking mallet |
| rookery | the birds, the windlass, turf cut |
| salt | the crust underfoot, the well's sweep, the rake |
| stilt | hulls on the stilts, bark beaten, a pot hauled up dripping |

## The rounds

1. **All of it, rough.** The listener called today's evening at home "a computer game" (0.18 to 0.24) and rain on a
   surface; the first new one "people talking around a fire in the evening in a village" (0.30 to 0.40).
2. **The evening.** Talk was one unbroken band, as in a restaurant; now only who has the word is counted, it ebbs, and it
   is quieter late. Somebody laughed every third second: a third as often now. A song hummed 20 dB over all the rest: down.
3. **The towns.** Three towns had none of their sounds, for their plans call them caps, cliff and grid: mended. Sellers
   and people side by side at work now talk. A town's own sounds carry 5 dB more and stand at its homes too.
4. **The clips one by one.** Thrown out: a gecko the listener called a crow, clapping it called a gunshot, a pot lid that
   rang like metal, seabirds it called a ringtone, cups it called an arrow.
5. **The voices.** Below.

## The voices

How much the transformer calls it speech, and how much a speech synthesizer (0 to 1; a real man reading: 0.70 and 0.20):

| | Today's hum | 1 bettered | 2 spoken nonsense | 3 joined |
|---|---|---|---|---|
| woman | 0.53, 0.16 | 0.49, 0.26 | 0.84, under 0.10 | 0.37, under 0.07 |
| man | 0.61, 0.44 | 0.60, 0.47 | 0.85, 0.73 | 0.77, 0.87 |
| old man | 0.60, 0.64 | 0.57, 0.71 | 0.45, 0.51 | 0.45, 0.58 |
| child | 0.56, 0.04 | 0.52, 0.04 | 0.48, 0.54 | 0.53, 0.11 |

- The bettered hum is no better by any number.
- The spoken nonsense is most a person in a woman's mouth. The men are weakest; there are only two of them, one with
  fifteen runs of syllables, so he will be heard to repeat.
- CLAP calls all four, today's too, nearer "a synthesized voice" than "a real person". None passes for a real voice.
- Syllables cut from book readings (Finnish, Japanese, Tagalog) came out as whole words by a machine that writes down
  speech, so they were dropped for people who spoke gibberish. In those it finds no language that holds, but for the men,
  where it once wrote English that means nothing. An ear must say whether a word is caught.

## What it costs

The banks 3.2 MB in the build. In memory as floats at most about 41 MB near a town (its own bank, the shared one, the beds,
the syllables), nothing with the switch off. The rules ten times a second: 0.04 ms at home, 0.2 to 1.0 ms in a city, the
worst single look 7 ms, measured in .NET before the far things were left out first. At the fire at most nine strokes begin
in a second, beside four beds and two or three murmurs.

## Still false

- No dog, cock or hen is drawn where it is heard (`feature/99-the-village-has-animals` draws some). By D2 a creature heard
  should be there.
- The mallet at the canoe yard: nobody at home has the act of hammering, and it rings while they are drawn scraping a hull.
- Strokes do not fall when the drawn arm does.
- The snore below deck has its clip and no place yet: the people below are not handed over while they are not drawn.
- Towns are heard in an open 2.6 m/s wind; the lee of their walls and what a wall dulls are brief 224's.
