# Weather: "HOW LIGHTNING WORKS - Weird World of Lightning" (Pecos Hank), with "Does lightning go UP or DOWN?" (Dan Robinson)

- **Link:** https://youtu.be/JXhif3E3l2s, read with https://youtu.be/TlLheyt0WxI. Two short videos on one question
  (how a lightning flash grows and what kinds there are), as RUN.md allows.
- **Channels:** Pecos Hank (1.24M followers), a storm chaser and lightning filmmaker who films with high-speed
  cameras; Dan Robinson (331k), storm chaser and lightning photographer of stormhighway.com, whose high-speed
  footage is used by researchers. No note had read either, nor any storm chaser.
- **Numbers:** Pecos Hank: 2,302,751 views, 47,017 likes (2.0%), 2,600 comments; 10:59; 2020-03-26. Dan Robinson:
  1,740,549 views, 37,774 likes (2.2%), 1,200 comments; 3:48; 2022-05-13.
- **Why these:** weather was the first theme with the fewest notes in the table's order (and the next after the last
  run's clouds). Five weather notes had read rain, squalls, the wind, weather systems and fog; none read lightning,
  which our storms flash and which strikes our masts, and no tag named it. Searches: "rain rendering games GDC",
  "lightning thunder game rendering" (only short engine tutorials), "rain at sea sailing heavy rain squall
  visibility", "how lightning works slow motion science", "lightning explained physics lecture". These two are the
  best liked of the science videos found, by people who film lightning for a living, with high-speed footage of every
  stage on screen. Left for later: Sebastien Lagarde's "Dynamic rain and its effects" was not found by search; the
  sailors' storm films (Niklas Sandström's "Sailing into a thunderstorm", g7z89lF2z7c, 1.4M) are worth a look for
  how lightning at sea is seen from a small boat. The tag `lightning` is new, added to the weather area by this note:
  nothing named the storm's flashes and bolts (`storms` named them in passing; `lightning-cast` is the charm's bolt).
- **Tags:** lightning, storms, storm-signs, lightning-cast

## What it teaches

**A flash grows both ways from inside the cloud** (Pecos Hank 0:26 to 1:02; Robinson 0:18 to 0:57). A thunderstorm
pulls apart pools of positive and negative charge; a flash starts at one point between two of them and grows in two
directions at once as narrow, branching channels called leaders, one end positive, one negative. In-cloud leaders go
up, down and sideways. Most flashes stay in the cloud.

**A strike on the ground is a meeting** (Pecos Hank 1:02 to 2:05; Robinson 1:03 to 2:20). When one end of that leader
network comes down near the ground (usually the negative end, branching as it comes), the field below grows until
upward leaders rise from things standing up and reach for it. The first to touch completes the path, and a sudden
white-hot surge, the return stroke, races back up the channel: that is the bright flash we see. Everything before it is
too fast for the eye; the photographs show the side branches that never reached the ground still lit, dimmer, and
failed upward leaders as short stubs near the strike point.

**Thunder** (Pecos Hank 2:15 to 2:40): the channel heats so fast the air bursts as a shock that becomes sound within
metres, coming about a mile in five seconds.

**Two kinds of ground strike, told apart by eye** (Pecos Hank 3:00 to 7:30). The common negative strike comes from a
mid-level charge to the ground, is well branched, and is often followed by more return strokes down the same channel,
so it flickers (a strobe; the wind can even pull the channel sideways between strokes). The rarer positive strike
(5 to 10% of strikes) comes from the high positive charge near the storm's top, so it has farther to go: one long,
hotter, brighter stroke that rarely flickers, often a smooth channel with no branches below the cloud (they are hidden
aloft), up to ten times as strong. Pecos Hank sees them just downwind of the storm's strongest updrafts. A **bolt from
the blue** leaps miles out of the back of a storm into clear-looking air; most turn out negative and branched.

**Big storms flash sideways for over a hundred kilometres** (Pecos Hank 8:05 to 8:40; Robinson 0:57, 3:00). In large
storm complexes the charge lies in flat layers, and flashes crawl horizontally along them; one flash's sudden change
in the field can set off the next, like dominoes.

**Upward lightning** (Pecos Hank 8:44 to 9:20; Robinson 2:32 to 3:10): from tall towers, peaks and turbines a positive
leader starts at the tip and climbs into the storm, nearly always set off by a nearby flash; it flickers from recoil
leaders on its dying branches. So a strike goes up and down both, and sideways.

## Against ours

Ours: `Sky/Lightning.cs` and `Sky/Shaders/Bolt.shader` (the storms' flashes and bolts, `unity/docs/weather-and-storms.md`,
"Lightning and the storm's look"), `Boats/MastLightning.cs` (St Elmo's fire and a strike down the mast),
`Strike/LightningStrike.cs` (the charm's bolt).

- **Ahead:** the danger is readable as real lightning's is: a strike takes the tallest thing standing within reach
  (`LightningStrike`), as the upward leader from the tallest object wins the race in both films; and the mast's glow
  (St Elmo's fire) before a strike is the real corona from which those upward leaders grow, used as the sign of a chance
  moment. Neither film's games could do this, and no game read so far does.
- **Level:** thunder comes by the speed of sound (343 m/s, three seconds a kilometre), so the gap tells the distance,
  as Pecos Hank says. Each storm's flash rate follows its strength and its life (`Storms.Flash`).
- **Level:** a flash lights the cloud round it from inside, most flashes in-cloud; a strike flickers in three strokes
  over a third of a second, much as a multi-stroke negative strike strobes. (Ours strikes the sea 45% of the time,
  more than the real share, a small thing.)
- **Behind:** the bolt is one line of 18 points with a smooth sideways wander, even in width and with no branches, where
  every photograph shows a jagged main channel with dimmer side branches ending in the air (#1533).
- **Behind:** every strike is the same kind and falls within the storm's ground; there is no long, bright, unflickering
  strike from the top of a great storm, and no strike out under its anvil or from its back, so a crew out of the rain
  is never shown that the storm still reaches them (#1534).
- **Behind:** an in-cloud flash is a soft glow round one point; a great storm's or a front's line's flashes never
  crawl as branches under the base, and nothing sets one flash off the next, so at night a great storm and a middling
  one differ only in how often they flash (#1535).
- **Not for us:** red sprites over the storm (the video's last minute): too high and faint for a crew's eye at our
  scale, and nothing to play.

## Experiments

- #1533: a forked bolt, jagged at two scales with dimmer side branches, against photographs of real strikes (S).
- #1534: a great storm's rare long, bright, unbranched strike out under its anvil, miles from its rain (M).
- #1535: at night, a great storm's in-cloud flashes crawling as faint branches under its base, a front's line lit
  flash by flash (S to M).
