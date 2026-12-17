# Water: "How an Ocean Wave Forms" and "How Waves Travel the Oceans" (Surf Simply, Surfing Explained 14 and 15)

- **Links:** https://youtu.be/-KQSiIYcgFM and https://youtu.be/6jqOXD1ENDk (episode 13, "Introduction to Wave
  Forecasting", https://youtu.be/7KSiiUMO7Bc, read too: four minutes on the same question)
- **Channel:** Surf Simply (65k followers), a surf coaching school in Costa Rica; the series is its head coach
  explaining the science behind what a surfer reads in a forecast, drawn as diagrams.
- **Numbers:** episode 14: 124,639 views, 1,261 likes (1.0%), 35 comments, 3:43, 2020-07-31. Episode 15: 38,099
  views, 581 likes (1.5%), 22 comments, 4:26, 2020-08-07. Episode 13: 86,755 views, 1,502 likes (1.7%), 3:58,
  2020-07-24.
- **Why these:** the curator asked for water on a new channel and a new question; the four water notes read how the
  sea is drawn (Acerola, Sea of Thieves, Atlas) and how waves bend near land (Meldahl). The question here is how a
  storm makes its sea and its swell: wind, fetch and duration, the young sea against the old, the swell running out
  ahead. Storms became moving discs yesterday (W30) and a raft in a scripted run now capsizes in one where it used to
  ride it out, so how a storm's sea grows is the live question. Searches: "breaking wave capsize small boat research",
  "drogue storm tactics breaking waves", "how storms create swell fetch duration oceanography", "broaching
  pitchpoling explained", "swell arrives before storm warning sign sailors". Yachting World's Skip Novak storm series
  (548k and 251k) was read first and has almost nothing said in it (a voyage film, and a minute of "I heave to and
  never stream warps"); Concerning Reality's "How do Ocean Waves Work?" (760k) is general. Surf Simply's three are the
  best-liked short explanations of exactly this question, by a channel no note has read.
- **Tags:** waves, swell, calm-water

## What it teaches

- **Ripples first, then gravity waves (ep. 14, 0:10 to 1:25).** Wind first raises capillary ripples a few
  millimetres high, held by surface tension; "as soon as the wind stops, the surface tension will smooth these ripples
  back to a mirror finish" (1:05). Kept blowing, they grow past what surface tension holds and gravity takes over;
  the wind then pushes on the wave's back and sucks on its front, and the bigger it is the more it catches.
- **Speed, duration, fetch (ep. 14, 1:49 to 2:17).** Three things set how big a sea gets: the wind's speed, how long
  it blows and over how far (the fetch); for each there is a most the waves can reach.
- **Height grows before length (ep. 14, 2:29 to 2:57).** "During a storm, wave height increases faster than the wave
  period", so a young storm sea is tall, narrow, unstable waves that topple into whitecaps. Once they are breaking,
  more wind goes into the period instead (the energy goes deeper), and the longer period lets the waves stand taller
  before they break. So a sea under a fresh storm is steeper than the same storm's sea a day on.
- **The swell leaves when it outruns the wind (ep. 14, 2:57 to 3:30).** Longer waves run faster; once they run faster
  than the wind (or the storm dies) they leave the fetch. Inside it the sea is "wind swell", bumpy and irregular, waves
  of many sizes running over each other every way; outside it is "ground swell", which crosses thousands of miles.
- **Spreading and sorting (ep. 15, 0:12 to 2:05).** Leaving the storm, the swell spreads round a growing ring and
  loses height (most in its first day; after that a doubling of the distance costs only 15 to 20% of its energy).
  And it sorts: longer periods outrun shorter ones, so a new swell shows first as a jump in period, the biggest waves
  first (ep. 13, 2:25 to 2:40), and a place near the storm gets a disorganised mix of long and short while a place far
  off gets them sorted and clean.
- **Sets (ep. 15, 2:06 to 3:20).** Trains of nearby periods add and cancel into sets with lulls between: the closer
  the periods, the longer the sets and the longer the lulls; the rhythm changes as the swell travels and sorts. Each
  wave in a set lives a short while, dying at the front and born at the back, so the group travels at half the
  waves' speed: in metres a second, 0.78 times the period in seconds (10 s, 28 km/h; 20 s, 56 km/h).
- **What a forecast gives (ep. 13, 0:25 to 1:20).** Swell height is the mean of the highest third, so real waves run
  both bigger and smaller; period is the gap in time between crests, from 5 s to 25 s (40 m to 900 m long).

## Against ours

Read: `unity/docs/sea-and-waves.md` (the wind sea, the storm's swell, the islands' lee), `Scripts/Sea/SeaWaves.cs`
(the wave bank, `WindSea`, the memory), `Scripts/Sea/StormSwell.cs`, `Scripts/Sea/Breakers.cs`,
`Scripts/BoatPlan/HullWater.cs`'s header, `docs/design/adr/0012-the-sea-is-a-wave-bank-that-remembers-the-wind.md`
and `unity/docs/weather-and-storms.md` on a storm's sea (B107, B141).

- **Level: the swell runs out ahead of its storm, longest first.** `StormSwell` raises each storm's swell two hours of
  the weather's clock before it is overhead, as two bands (16 s and 12 s) moving at the group speed g T / 4 pi, which
  is the video's 0.78 T exactly (12.5 and 9.4 m/s); the 16 s band reaches a place first and the 12 s band later, from
  where the storm was when it raised them; fuller ahead of its drift than beside or behind. That is the video's
  "biggest waves arrive first" and its period jump, done as a pure function of the seed and the clock.
- **Level: the sea remembers the wind.** D12's memory gives duration: each band follows the wind with a lag of three
  seconds per metre of its length (20 s to 5 minutes), so short waves come up at once and the long ones follow, and a
  sea lingers after its wind; that is the video's ripples first and gravity waves later, on the game's clock.
- **Ahead: a storm's swell bends round islands and is held out of their lee** (`SwellBend`), which the video only
  hints at for episode 16.
- **Behind: our sea is always young.** The peak length is set by the wind's strength alone (`SeaWaves.SeaLength`:
  48 m at level 3, 80 m at a gale, 140 m at level 5, 220 m at 6) against the height (`SeaHs`: 1.9, 3.6, 7.5, 13 m), a
  steepness of about 1 in 25 to 1 in 17 at every strength. A fully grown real sea of the same height
  (Pierson-Moskowitz, Hs = 0.21 U^2 / g, Tp = 2 pi U / 0.877 g) is 1.5 to 2.3 times as long: 7.5 m stands on
  about 290 m waves, 1 in 39; 3.6 m on about 140 m. So ours is the steep, toppling sea the video gives a storm's first
  hours, held for as long as the storm blows, and the long bands' 5-minute memory makes it younger still under a disc
  that crosses in minutes. The video's sea gets longer and smoother as it ages (height first, then period); ours never
  does. On screen and in play: no difference between the dangerous edge of a fresh storm and the big rolling sea of an
  old one, and nothing in the sea that rewards riding a storm out once it has built. Whether that is why the raft now
  capsizes is not known: the storm discs changed the seas under it (W30), and the hull's sums (`HullWater`, breaking
  crests from B286, `Breakers` with a great storm's crests reaching 8.5 times as high) answer to steepness, so it is
  worth measuring. Filed: #1327.
- **Behind: the storm's swell is two pure waves.** Each band is one wave of one period, so wherever a storm's swell is
  felt its sets are the beat of 12 s against 16 s, a set every 48 s, the same 5 km from the storm and 50 km; and the
  first hour of a swell, the 16 s band alone, has no sets at all, every crest alike. The video's swell tells distance
  by its sets: near the storm a ragged mix, far off long clean sets with long lulls. Since the swell is the storm's
  warning sign (D2, B115), a swell that told a crew how far off its storm is would be a sign worth reading. Filed: #1328.
  (below).
- **Behind, not filed: the confused sea inside the fetch.** The video's "wind swell", waves of every size running over
  each other every way, is what a storm's own sea should be; ours narrows its ways in a storm (`WaysNarrowing` 7 to 9,
  B157, for long ridges) and turns the swell off within 0.3 of the cloud radius (`StormSwell.Under`). That was chosen
  by eye (B157's ridges read better in pictures), so it is left; the sea-age experiment below would show whether a
  young sea there should spread wider again.
- **Level: a calm's water.** "As soon as the wind stops, surface tension smooths the ripples to a mirror" is what
  the calm discs (#1295) are to try: ripples stopping at the disc's edge. Our ripples (`SmallWaves`) follow the wind in
  seconds already. No new experiment; the video is a source for #1295's glassy look.
- **Not for us: the real distances.** Swell decaying over thousands of kilometres and crossing an ocean in days; our
  storms' swell is gone by 70 km and the map is a game's (D-decisions on scale). The video's 15 to 20% a doubling is
  for the open ocean; ours spreads as the square root of the distance on purpose.

## Experiments

- #1327: does the raft capsize in a storm disc on its young, steep sea, and would a storm sea that lengthens as it
  ages (height first, then length, toward a real grown sea's 1 in 40) leave her riding the grown sea and in danger
  at the storm's young edge?
- #1328: would a storm's swell whose sets tell its distance (a ragged mix of periods near the storm, long clean sets
  with long lulls far off) let a crew judge how far off a storm is from the swell alone?
