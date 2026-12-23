# Clouds: "Storm Spotting Secrets" (Skip Talbot), with "Part 4: Thunderstorm Types" (NWS Northern Indiana)

- **Link:** https://youtu.be/bq0-QXXtOro, read with https://youtu.be/-qiVNsS4YeQ
- **Channels:** Skip Talbot Storm Chasing (88.9k followers), a storm chaser since 2003; the video is his talk to the
  2015 DuPage Advanced Severe Storms Seminar and the Minnesota severe storms conference. NWSNorthernIndiana (3k), a
  National Weather Service forecast office's spotter class. No note had read either.
- **Numbers:** 324,317 views, 6,818 likes (2.1%), 495 comments; 45:42; 2015-03-23. And 33,643 views, 600 likes
  (1.8%); 11:39; 2019-04-27.
- **Why these:** the curator named the theme and the question: what a storm looks like from outside, so a crew can
  see where it ends, now that our storms are moving discs of rain (a shower about 4 km across, a middling storm
  6 km, a great one 10 to 12 km) and a great storm's dark deck spreads 20 to 30 km with no edge to steer for. The
  three clouds notes read how clouds are lit (SimonDev), the cloud types and a storm's life (NWS Albuquerque) and
  weather made for planning (X-Plane); this one reads storm structure as spotters see it from outside. Searches:
  "storm spotter training thunderstorm structure visual", "squall line structure shelf cloud explained
  meteorologist", "skywarn spotter training storm structure", "how to read a thunderstorm from a distance",
  "multicell thunderstorm squall line visual spotter NWS". Talbot's talk is the most watched and best liked
  storm-structure talk found, by someone who reads storms by eye for a living, from a conference. It is about
  supercells and tornadoes, so the weather service's short class on storm types is read beside it for the lines
  and multicell storms the curator asked about (two on one question, the second short). Left for later: NWS
  Amarillo's "Basic Skywarn Spotter Class - Part 2" (HO93zIaIGiI, 24k, 56 min), Reed Timmer's "What is a shelf
  cloud" (NSwDaoDIBVQ, 65k, 2 min), Tornado Titans' "Every Part of a Supercell Thunderstorm Explained"
  (BdIFXFqpnU8, 82k).
- **What it lacks:** neither gives distances or heights; the numbers in "For the storm discs' look" are marked as
  standard meteorology where they come from outside the videos.
- **Tags:** cloud-base, storm-towers, shelf-cloud, storm-lines, storm-signs

## What they teach

- **The textbook view is rare; haze hides structure (Talbot 2:20 to 3:10).** The drawing of a whole storm, tower,
  anvil, flanking line, shelf, is almost never seen in the field; from the same distance a real one is haze and low
  cloud, "you can just barely make out an updraft base here with an anvil stretching overhead". A storm is read by
  a few strong lines, not by its whole shape.
- **The flat base is the first thing to find (Talbot 5:03 to 5:45).** The updraft base, or rain-free base: a flat,
  mostly rain-free cloud base where warm moist air rises in; the air comes back down as a cold rainy downdraft
  beside it that fans out along the ground. From inside that rain you strain to see the base. A young storm's base
  is long and skinny; a grown one's rounds out on one flank.
- **Trace the base's lip (Talbot 5:53 to 10:30).** The base's edge, bowed by the downdraft into a horseshoe, is the
  line he steers by; even in a rain-wrapped storm he can "trace out that horseshoe shape following the lip of the
  updraft base" (9:14 to 9:50). The line where dark base meets lit air is the storm's most readable edge.
- **The gust front and the shelf (Talbot 14:00 to 15:30; NWS 6:03 to 6:27).** The storm's cold outflow acts as a
  small cold front: warm air pushed up over it makes the shelf cloud, its underside turbulent ("the whale's
  mouth"), ragged lowerings hanging off its edge that are not tornadoes. Seen from ahead of a squall line it is
  "what you might see if you were out east of the squall line", and strong wind comes as it passes overhead.
- **A line's base is a line (Talbot 20:15 to 20:40).** On a line of storms the base's lip runs straight along it,
  where a lone storm's curls: the shape of the base tells a line from a single storm.
- **Which way the rain is (Talbot 24:13 to 24:35).** The pointed end of a lowering points away from the rain when
  it is outflow (a shelf) and toward the rain when it is inflow (a wall cloud): a rule a spotter uses to tell the
  storm's leading edge from its feeding side.
- **Hard tops say growing, smooth bands say stable air (Talbot 25:15 to 26:20; NWS 2:33 to 3:22).** A storm fed from
  the surface has bubbly cauliflower tops; one fed from a stable layer aloft takes smooth laminar bands and bell
  shapes. In a multicell storm the strongest updraft is the tallest, with the sharpest cloud edges ("a lot of water
  and ice"), and the newest cells at one end are smaller but equally sharp-edged.
- **The flanking line (Talbot 31:59 to 32:20).** Smaller towers in a row off one flank; on an ordinary day they
  become a line of storms or a storm complex, on a supercell day the big storm swallows them.
- **The squall line (NWS 3:52 to 6:30).** Common on cold fronts: a strong updraft at the leading edge, the rain's
  cold downdraft behind it. Its passage comes in order: the outflow's wind first, then heavy rain, moderate, light.
  Multicell storms are several updrafts at once, one dying as another builds (3:24 to 3:50).
- **Trust your eyes over the radar (Talbot 35:58 to 36:10).** The radar is coarse, scans high and comes late; the
  structure seen is the better guide, which is the game's case: a crew has only its eyes.

## Against ours

What ours is, read in this worktree: `Storms.cs` (`DeckFull` 5 km, `DeckEnds` 30 km, `RainEnds` 20 km, B135's
spread for a great storm), `SkyCommon.hlsl`'s `Density`, `Anvil`, `Rain`, `WeatherCells.cs`, and
`unity/docs/sky-and-light.md` ("A storm's tower", "A great storm spreads wide", "A great storm's heart") and
`unity/docs/weather-and-storms.md`. Today's rain discs (W30) are on their own branch; its commits say the home
storms keep clear of home, and that "a great storm shows where it ends: its dark deck and rain keep to its disc, only
a thin anvil reaches farther". This note judges the worktree's code and names W30 where it changes the call.

- **Level: the tower with rain under it.** A storm stands as one tower round where it is now (`Site.at`), summit by
  its size (`StormSummit`, 0.62 to 0.92 of the 1.5 to 11 km layer: about 7.4 km for a light storm to 10.2 km for a
  great one), carved into lumps, a rain shaft heaviest under it (`RainShaft`), far tops kept crisp
  (`HazeLessHigh`). The middling storm reads as the talk's simplest storm does.
- **Level: far rain fading into haze.** Rain thins into the air's colour from 12 to 50 km (`RainHazeFrom`,
  `RainHazeTo`), as the talk's 2:54 frame shows a real storm at distance.
- **Ahead: what a crew can do with it.** The talk's spotter needs radar and roads; ours has signs in order (cirrus,
  veils, towers, flashes before the storm comes), each storm fixed by the seed so it can be learned, and the
  squall's dodge already asked (#1143, answered).
- **Behind: a great storm has no edge to see (W30 is fixing the deck).** In the worktree a great storm's deck is
  whole to 5 km and shades out to 30 km, its rain to 20 km (B135), so from outside it is a long grey deck, from
  inside grey all round (`Sky.Murk`, B123: no blue, "rain to the horizon"). The talk's way of reading a storm is the
  lip of a flat base with light under and beyond it, which our great storm hides. W30 keeps the deck and rain to
  the disc, which answers the outside view; from inside the rain nothing says which way the edge is. Experiment
  #1292.
- **Behind: the anvil is a short sheet over the tower.** `Anvil` lays a sheet at the summit, 0.1 of the layer under
  to 0.03 over, where the blurred tops 2.5 km upwind (`AnvilDownwind`) say a tower stands; its carve noise is 8 km
  wide. So it spreads a few kilometres downwind; a real mature storm's anvil runs tens of kilometres downwind, thin
  and bright (standard meteorology). `sky-and-light.md` says it: "Not built: the anvil and the outflow cirrus wider
  still." W30's "thin anvil reaches farther" is this; the list below gives the numbers.
- **Behind: the cloud base stands high.** Our base is 1500 m everywhere (`SkyFigures.DefaultCloudBase`), the low
  dark deck about 2.5 km (`StormDeck`). A tropical storm's flat base sits 500 to 800 m up (standard meteorology),
  so ours stands its dark too high and its rain curtains too short against the tower. Already asked for fair
  clouds (#1141, the base in damp air); the storm's base is the same question.
- **Behind: no line of storms on a front.** `WeatherCells` puts two cells on each cold front, "a line of towers and
  a squall", but none storm since B50 (`Pace.StormShare`); storms come one site at a time from `Storms`. The
  weather service's commonest storm on a cold front is a line with its updrafts side by side and gaps between.
  Experiment #1293.
- **Behind, already asked: the shelf on the leading edge.** #1144 asks for it; this run added the talk's lines to it
  (a line's shelf runs straight, a lowering pointing away from the rain is outflow). The gust front's wind is #1142.
- **Behind, already asked: hard tops for growing, soft for dying.** The weather service's sharp-edged growing cells
  are #1140's question.
- **Not for us: supercell structure.** The horseshoe base, wall clouds, tail clouds and the bear's cage are a
  tornado storm's, born of wind shear over a land plain; a tropical sea's storms are mostly ordinary cells and
  lines, and D24 keeps a storm's harm physical and readable, not a funnel to chase.

## For the storm discs' look

What a builder should draw so each storm's edge can be seen from afar on the sea, from a deck a few metres up. (V)
is from the videos, (M) from standard meteorology or plain geometry.

- **A flat dark base, low, ending at the disc's edge.** Base 500 to 800 m in tropical air (M; ours 1500 m), flat
  and dark under the tower and the rain, its lip the line a spotter traces (V, Talbot 5:03, 9:14). Beyond the edge,
  lit sky and sea showing under it: the edge reads by the light under the base, not by the cloud's outline (V,
  2:54: from afar the rest is haze).
- **A rain curtain from base to sea, the disc's own width.** Grey, sharpest-sided on the leading edge, softer and
  trailing behind (M). In clear air a curtain reads at 30 to 50 km (M); from a deck the sea's curve hides its lowest
  40 m at 30 km and 200 m at 60 km (M, geometry with refraction). Our rain melts into haze from 12 to 50 km, which
  fits.
- **A tower whose height says its size.** A shower's heap tops at 3 to 6 km; a middling storm 8 to 12 km; a great
  one 12 to 16 km under a tropical tropopause near 16 km, with an overshooting dome 1 to 2 km over the anvil (M; ours
  7.4 to 10.2 km). Hard cauliflower edges on the growing side (V, NWS 2:50).
- **A flanking line on the side it feeds from.** A row of smaller towers, 3 to 8 km tall, stepping down from the
  main tower over 5 to 20 km (M; V, Talbot 32:00), so the storm's growing side reads.
- **An anvil wide, thin and bright, never dark.** At 10 to 14 km, 1 to 3 km thick (M); spreading 30 to 100 km
  downwind on a mature storm and only a few km upwind (M); thin enough at its edges to show sun through, so it reads
  bright against the dark base and the dark stays only over the disc (M; V, Talbot 2:54 "an anvil stretching
  overhead"). Sagging pouches (mammatus) under its downwind part (M).
- **A shelf cloud on the leading edge.** A dark wedge 300 to 1000 m up, 1 to 5 km ahead of the rain, lit sky under
  it; on a line it runs straight along the line (V, Talbot 14:00, 20:15; NWS 6:03; M for the numbers). #1144.
- **A line has gaps.** Along a cold front, cells 10 to 20 km apart, some gaps with lit sky under the base (M; V, NWS
  3:52). #1293.
- **How far each shows.** A great storm's top clears the horizon to well over 200 km by geometry and is seen 100 to
  200 km off in clear air (M); its base 40 to 80 km (M); the curtain 30 to 50 km (M); the shelf 10 to 20 km (M).
  Our sky draws towers to 60 km (`weather.mjs home`'s range); a great one's top farther would be a far sign worth
  its cost.

## Experiments

- #1292: would the lit sky beyond a storm's edge showing under its dark base, brighter toward the nearer edge, show
  a crew from inside the rain and out which way the storm ends, where now under a great storm's rain the sky closes
  all round? (M)
- #1293: would a cold front bring a broken line of storms (three to six rain discs 10 to 20 km apart, lit gaps under
  the base between them) that a crew can see along the horizon and steer for a gap? (M)
- #1144 (open, the shelf cloud): a comment naming this talk's lines.
