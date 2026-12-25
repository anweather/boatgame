# How did Polynesian wayfinders navigate the Pacific Ocean? (with the Bishop Museum's star compass)

- **Link:** https://youtu.be/m8bDCaPhOek
- **Channel:** TED-Ed (23.1M followers). The lesson is by Alan Tamayose and Shantell De Silva, of Hawaii.
- **Numbers:** 2,229,700 views, 50,300 likes (2.3% of views), 2,800 comments, 5 min 32 s, uploaded 2017-10-17.
- **Read with it (short, same question):** "Wayfinders: Waves, Winds, and Stars", Bishop Museum's planetarium
  (https://youtu.be/uJAumo6QMJ8; 9,700 views, 156 likes, 8 min, 2020-05-21). It is the museum's own planetarium
  show, with clips from its film, and goes deeper on the star compass than TED-Ed has time for.
- **Why picked:** the first `world` note. Three searches (how ocean waves form, Polynesian wayfinding and the star
  compass, how volcanic islands form) turned up wave explainers (BBC Earth Science, Waterlust), hotspot animations
  and the wayfinding videos. Wayfinding is the science closest to play: D16 says finding the way is learned in
  steps, H01 settled "read the sky and the sea first", and IDEAS.md's table of warning signs is half of this
  lesson. TED-Ed's is by far the best received (2.2M views, 50k likes), from a channel no note has read; the
  museum's is from people who teach the star compass for a living. Guthlac's 31-minute history (154k) and the
  wave and island videos are kept for later `world` runs.
- **Tags:** cloud-light, island-clouds, star-compass, sun-and-pole-star, swell-reading, land-signs

## What it teaches

- **The swell as a compass by day (1:57 to 2:18).** The trade winds raise swells that run steadily from the
  northeast or southeast. A navigator knows his heading by the way the canoe rocks to them, with no land and no sun.
- **The low sun shows east and west, and shows the swell (2:11 to 2:24).** At sunrise and sunset the sun's place
  is east and west, and its low light across the sea makes the swells themselves easy to see.
- **The star compass, a map held in the head (2:24 to 2:53; the museum, 0:45 to 2:25).** The horizon is cut into
  32 "houses", four quadrants of eight, mirrored east to west: a star that rises in one house sets in its mirror
  house in the west. The navigator learns the house where each star rises and sets (today's learn over 200).
  Stars are most use **rising or setting**: higher up they no longer tell a bearing, so the navigator moves on to
  the next star coming up in the same house.
- **Why not just the pole star (the museum, 2:56 to 3:20).** The sky is seldom clear, so the pole star is often
  under cloud, and south of the equator it is under the horizon. South of it, the Southern Cross stands in: run a
  line through two of its stars, go on 4.5 times its length and drop to the horizon; that is south (3:15 to 3:29).
- **One glimpse is enough (the museum, 5:50 to 7:45).** The worked case: sailing for Tahiti under cloud, the
  canoe has drifted round and no one knows the heading. The Pleiades show for a moment through a gap, setting in
  the northwest house; counting two houses along from it gives west, so the canoe is facing north, toward Alaska,
  and turns about. "The stars aren't lost, you are." The whole compass rebuilt from one cluster.
- **Seasons in the sky (the museum, 4:20 to 4:45).** The Pleiades rising at sunset in late October marks the start
  of the Makahiki season, the change from the dry season to the wet.
- **Clouds tell of land (3:31 to 3:58).** An atoll's lagoon shows on the underside of the clouds above it, and high
  heaped cloud that stands still marks a mountainous island.
- **Near land, life and litter (3:58 to 4:16).** Birds' flight paths, floating debris and plants, and the kinds of
  fish say how near land is. A bird with a known range (the manu-o-Ku, the white tern, about 190 km out) can be
  followed home at dusk.
- **We know because it was sailed (4:19 to 4:42).** Petroglyphs, European explorers' notes and oral tradition, and
  then doing it: Hokule'a sailed round the world on these methods alone, finishing in 2017.

## Against ours

Ours is the design (D2, D11, D12, D14, D15, D16, H01's ruling, IDEAS.md's warning signs) and the sky and sea as
built (`unity/docs/sky-and-light.md`, `Scripts/Sky/NightStars.cs`, `SkyFigures.cs`, `Swells.cs`, `ForestCap.cs`,
`AfternoonStorms.cs`; the glossary's swell, colony and fishing ground words).

- **Ahead (the swell carries more than a direction):** ours does what the video says and more. The steady swell
  runs from one quarter (D12, H02) and is felt in the boat's motion; a storm's own long swell arrives from its
  quarter an hour before its clouds are seen (B115, **storm swell**); and an island casts a **swell's lee** with
  **bent swell** crossing either side of it (B114), felt before the island is seen. That last is the Marshall
  Islanders' stick-chart knowledge, which the lesson does not reach.
- **Ahead (a sky that is the same every night):** our world spins without going round its sun (W21), so a star
  rises at the same hour on the same bearing every night. A crew learns a star's house once and it holds, where a
  real navigator must also learn the season's shift. Easier to learn, and fixed by the seed (D2).
- **Level (sun and pole star):** `Sky.SunRiseAndSet` gives sunrise at 90 degrees and sunset at 270, the low sun is
  a clear disc to steer on (H03, B235), and the pole star stands at home's latitude with three **pointers** in a
  line to it (H03): our own version of the Southern Cross trick. Both are what H01 chose as the first ground.
- **Level (cloud over high land):** the forest island's **cloud cap** stands over its peak and streams downwind
  (B148), and hot high islands build their own afternoon storms (W25). The lesson's "high masses of clouds".
- **Level (birds):** colonies leave at dawn and come home at dusk within their kind's range (D14), and birds work
  over feeding fish (G03). The white tern's 190 km is the same sign, at the real ocean's scale.
- **Behind (a star compass: many stars to steer by, not one):** past the pole star and its pointers, our stars are
  a scatter from the seed (`NightStars.Scatter`); D15's "not yet" names "constellations a crew can name". The
  museum's whole point is that the pole star is often clouded, and ours stands only 15 degrees up, where cloud and
  haze sit thickest. Nobody has checked whether the scatter gives a few bright, recognisable stars rising and
  setting round the whole horizon, so that one glimpsed through a gap tells the heading. On screen: a crew under
  broken cloud at night sees one bright pair low in the west and knows which way they face.
- **Behind (an atoll's lagoon on the clouds):** our cloud bases do not take the colour of what is under them. Already
  an open experiment (#1109, from the `clouds` note); this video's line about it is added there as a comment.
- **Behind (land's litter on the sea):** IDEAS.md names "floating weed" as a sign of land ahead, and W19 (#784)
  draws kelp and flotsam in a current, but nothing floats off an island to say it is near. On screen: a palm frond,
  a coconut, a broken branch on the swell downwind of an island beyond the haze, more of them the nearer you sail.
- **Not for us (yet):** the season read from the stars (the Pleiades at sunset). W21 took the year out of the sky;
  it comes back with seasons.
- **Not for us:** the 32 houses as words on the screen or a compass card. D7 and the "no words" rule: the houses are
  the crew's to learn and name aloud, as the museum's audience did.

## Experiments

- #1126: does the seed's star scatter give a few bright, recognisable stars rising and setting all round the
  horizon, so one seen through a cloud gap tells the heading, or does the sky need a few seeded figures placed for
  it?
- #1127: does land's litter drifting downwind of an island, thinning with distance, tell a crew land lies
  beyond the haze, and from how far?
- Comment added to #1109 (an atoll's lagoon on the cloud base), naming this video.
