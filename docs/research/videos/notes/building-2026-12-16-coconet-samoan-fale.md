# Tales of Taonga: The history of the Samoan fale

- **Link:** https://youtu.be/WLPxRogUhzo
- **Channel:** TheCoconetTV (251k followers), a Pacific Islands channel from Aotearoa; the speakers are a Samoan
  architect whose grandfather was a master builder (tufuga fau fale), architecture students designing a women's
  committee house for a village struck by the 2009 tsunami, and the builders' own sayings.
- **Numbers:** 51,200 views, 1,077 likes (2.1% of views), 48 comments, 12 min, 2019-10-27.
- **Why picked:** the third `building` note. The curator asked for a channel and a question the first two (Townscaper's
  tile solver; Insomniac's Manhattan from kits) did not touch, naming vernacular island building first. Searches on
  vernacular architecture and climate, harbour towns growing from the quay, Stålberg's talks, modular village kits,
  Christopher Alexander's pattern language, fishing villages' houses and the Samoan fale turned up Stålberg's Bad North
  talk (177k; the same maker as the first note), Fallout 4's modular kit (GDC, read for building already), Alexander's
  1996 OOPSLA lecture (137k), Nomad Architecture's Bajau stilt houses (657k, little speech) and university lectures on
  climate-led building with a few hundred views. This one is the island people's own account of their house, told by a
  builder's grandson, with likes high for a documentary short, from a channel no note has read; and its question (how
  an island people build with what is at hand and set the house to the wind) is the one our starting village (palm,
  reed, canoe) answers least. The transcript is YouTube's own, rough on Samoan words; the timestamps hold.
- **Tags:** houses, houses-fit-place

## What it teaches

- **The roof is the house (0:00 to 0:12).** In a warm climate the house is a great roof on posts; "no walls are
  needed but a palm-leaf curtain" (pola blinds, rolled up under the eaves and let down against rain and wind). The
  builders' craft went into the roof's structure, not its walls.
- **Set to the wind and the sun (0:30 to 0:48).** The architect reads the site first: "where the wind is coming from,
  where the sun is going to rise and where it's going to set; all those things have an impact on how comfortable the
  building will be." Orientation is the first decision, before form.
- **A house by its role (3:12 to 3:40).** The round guest house (fale tele), for meetings and receiving guests, at the
  top; an elongated one with straight middle and round ends (fale afolau); the everyday house (fale o'o), a boat shed
  and lesser houses round them. A village reads by which house is which.
- **Posts that carry the village (4:04 to 4:30).** Tall middle posts and an outer ring of perimeter posts (poutu and
  poulalo); in a meeting each title holder sits at his own post or between posts, so the posts stand for "the support
  that holds up the village". Where people sit is the plan.
- **Made from what is at hand, tied, not nailed (4:47 to 5:40).** Trees and lava stone from the village's own land
  (the house stands on a raised stone platform); no concrete, no nails; breadfruit timber, twisted and hard to find
  straight, dressed by hand; every curved member lashed with sennit (afa) in named patterns, some named after star
  risings. The curved rafters have nothing under them: they are held by tension (2:24 to 2:32).
- **Measured by the body (2:32 to 2:58).** A house's size is counted in the builder's arm spans, so "exactness is not
  very important in Samoan architecture": two houses of the same plan are never quite the same size.
- **The knowledge kept by a guild, and the change (6:42 to 7:56).** The builders' guild kept its knowledge close; in
  the last century houses turned to Western parallel rafters, and the art is being revived, "especially in the face
  of climate change". The students' project starts from the tsunami that flattened the village (8:06 to 9:40) and
  the cyclones that now come more often.

## Against ours

Ours: the starting village (`unity/Assets/Boat/Scripts/IslandMaker/City/HomeVillage/`: `HomeVillageData` the huts as
chosen by hand, `HomeVillage` laying them, `HomeHouseholds` their things), the kit's island parts (posts, beams,
lashings, round and four-sided thatch, footings: `unity/docs/building-kit.md`, `Scripts/Land/BuildingKit.cs`), the
test grounds' villages (`IslandMaker/City/Villages/`) and the yard plan (`IslandMaker/City/Things/YardPlan.cs`,
`YardHousehold.cs`).

- **Ahead (made from what is at hand):** our island parts are the fale's: round posts in stone footings, beams and
  bearers lashed with coir where they cross (`Lashing`), thatch in courses, a hut on a cut stone platform on a slope
  (`HomeRaise.Platform`), stilts on the slope to the bay. Every hut's size and wall height is varied by a hash
  (`HomeVillage.Lay`, the round huts' radius and wall), which is the arm-span inexactness the builders accept, without
  a roll (D2).
- **Level (a house by its role):** the starting village's houses differ by household and trade (round huts for
  growers, the weaver and the old, long houses on stilts for the fishers and the boatwright, an open canoe shed), each
  with its trade's things outside; the fale's roles (guest house, everyday house, boat shed) are the same idea, if
  sorted by rank where ours is sorted by work.
- **Level (wind and sun in the test grounds):** the hand-made test villages do read a wind: the coastal hamlet's
  cottages turn their backs to the south-west wind (`CoastalVillageData`), the tundra's peat is stacked on each
  windward gable and the midden lies downwind, the forest's burners are downwind, and the yard plan puts the bench on
  the sunny side and the woodpile on the lee. But the yard plan's wind and sun are one fixed pair
  (`YardHousehold.WindFrom`, `Sun`), not the world's.
- **Behind (the starting village is not set to the wind):** every hut's door is turned to the fire
  (`HomeVillage`: `doorTo` toward the fire, give or take `DoorSwing`), the long houses' ridges follow from that, and
  the "lee" for a woodpile is away from the sea give or take 45 degrees (`HomeHouseholds`, `leeTurn`), though the world
  has a steady wind in belts (`Sky/WindBelts.cs`) that the village never reads. A village set to the steady wind would
  be a sign a crew learns (D2): the houses' lines and open sides tell which way the trade blows, as the fale's builders
  set them. On screen: a crew coming in reads the wind from the village's shape. Experiment #1247.
- **Behind (no open house, no meeting place):** every home is walled in reed or weave; the only open building is the
  canoe shed, and the village's middle is a fire ring with four log seats. The fale's great roof on posts with its
  blinds rolled up shows the people inside from outside, and the guest house marks the village's heart. On screen: from
  the landing the eye finds the village's middle and its people under one roof. Experiment #1248.
- **Not for us (the lashings' named patterns, the tension-held curved rafters):** the fale's sennit patterns and its
  curved rafters with nothing under them are the builders' finest work, but at our distance a lashing is a band of
  rope and a dome is a thatch; worth a look only if the player ever builds a house by hand.
- **Not for us now (blinds let down before a storm):** the palm-leaf blinds are let down against wind and rain; that
  belongs with the village readying for a storm (#1153), not as an experiment of its own.

## Experiments

- #1247: would the starting village's houses set to the steady wind (long side across it, doors, woodpiles and the
  canoe shed in its lee) let a crew read the steady wind from a village, where now every door is turned to the fire?
- #1248: would an open-sided house of posts under a domed thatch (the meeting house, blinds rolled up, on a stone
  platform) at the starting village's heart let a crew see the village's life from the landing, where now every home is
  walled and the middle is a fire ring?
