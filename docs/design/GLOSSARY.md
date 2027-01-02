# Glossary

The words we use in code, docs and talk, agreed with the user on 2026-11-16
(L01's issue, https://github.com/anweather/boatgame/issues/521). Add a word here before naming a new
idea. Where a sailing word has a plain version, the plain one is the entry
and the sailing word follows once in brackets.

**Aim ring**
: The soft circle drawn on what a hand can take hold of now; it fills while
  an effort is under way. With its grab icon (and the small faint rings on a
  raft frame's empty log places), it is the only thing the game draws on the
  screen during play.

**Air** (the air)
: Everything between the eye and what it sees, as one thing (B166, `Air`, `AirInPlay`): the clear haze, the weather's
  thicker haze in dark and rain, a fog bank, a storm's murk, the far air's reach, and under the water the water itself.
  Made once a frame where the camera is, and the one source every haze is drawn from.

**Anchor**
: A stone on a rope tied to the boat's bow; a hand on the rope drops it and
  hauls it in. It holds best with three times the water's depth of rope out,
  and drags when the pull is more than it can hold. A dragging stone is told by its grumble up the rope, the post's
  groan, the rope's shiver and the marks ashore coming out of line (#1697); one that holds is silent.

**Anchorage**, **deep landing** and **quay**
: Where the ship can lie off an island (D34): an anchorage is water 4.5 m deep with room to swing; a deep landing
  brings that depth within 40 m of a beach; a quay is a deep landing in a great city's dredged harbour, where she
  lies alongside. Not the same as the dock's **berth**, where a raft is held.

**Apparent wind**
: The wind a moving boat feels: the true wind minus the boat's own motion.
  The sail works in it, and the flag at the top of the mast shows it.

**Ask**, **step** and **board**
: What someone wants done (D25): its **steps** each count one kind of **deed** (this many, of this thing, at this
  place), in order or not, by a time or not; doing them all earns its **reward**. Each place's **board** offers three
  asks a day, fixed by the seed, the place and the day, and three more **asks nearby** (K29). An ask's **kind**
  (archetype) is fetch, carry, ferry, find, chart, catch, raise, hunt, race, supply, sound, weather or gather. The
  crew's taken asks are its **journal**.

**Asks nearby** and **gather**
: The asks a board offers beside its three (K29, `AskPace.nearAsks`), each lying within a raft's reach of it (8 km): a
  **gather** on its own shore ("gather us six coconut from our own shore", paid the goods' worth and the minutes it
  takes), a feast's catch, a fetch or a carry near by. So the raft and the canoe have a paid job about every half hour.

**Belt**, **banner** and **lid** (of a mountain in the clouds)
: The **belt** is the cloud that hangs on a high mountain's slopes, thick to the weather side and poured over to the lee; the **banner** streams from its top in a wind; the **lid** is the dry air
  over its waters that holds the fair clouds down under its top (`MountainCloud`, `CloudLid`). Not the village's **lid** on a jar. None is in the game until such a mountain is raised.

**Berth**
: A hull's place in the city of lashed hulks (C30): each plot afloat, riding the sea's own height and working against its
  neighbours; its `berth` names the boat whose lines its hull is (the ship's, the longship's or the motor canoe's, C36).

**City region** and **distance share**
: The great city an island's people look to (C30, `CityRegions`): the nearest across the sea and the wrap, or the nearer
  end of a sea lane within 8 km of it, an archipelago whole; the share is the distance to the city over how far, on that
  bearing, the next city's region begins. A town takes its city's plan, house, roof, colour and mark as the share falls.

**City theme**
: How one people builds a great city (C30, `CityThemes`): its layout rule, building types, roof, house, colour, mark, the
  biomes and landforms it fits and the thing done only there. Nine in all, five drawn a world; the giant's always on the
  giant, the hulks' wherever the ground fits it.

**City kind**
: The whole recipe of one kind of great city (C102, `CityKind`, the catalog `CityKinds`; the study
  `docs/design/studies/city-kind/`): one short record naming its seven parts by their ids, its plan, kit, ground,
  hinterland, people, night and voice, each part's data in its own module. Two kinds may share a plan or a ground, nothing
  else. A kind's id is its city theme's.

**Kept bank**
: A stretch of a stream's bank that people hold with stones, stakes and planted willows (`BankKept`, #1770), from kept to
  **forsaken**; the weakest piece goes first, and a storm takes its bite there.

**Land signs**
: What an island gives of itself past where it can be seen (`LandSigns`, only the smoke drawn, behind `-far-sights`, off): the
  **standing cloud** over a high island while the others drift, the **lagoon's green** on a cloud's belly, and a lived-in or
  burning island's smoke by day and **glow** by night. Only ever over land; none proves nothing.

**Long ages** (the)
: The thousands of years of water that shape an island once, as it is made (`LongAges`, #1770): valleys, spurs, stream beds. On the made islands, great ones too, behind `-old-land` (**old land**, `OldLand`), each kind of land in its own way, with lakes behind bars of rock and slides, and **tors**: low crags where the rock breaks through the tops (`OldTors`).
  A storm works by the same rule, in minutes and in the soil only (`StormGround`).

**What the water left**
: The **boulders**, **gravel**, **mud** and **sand** that the long ages carried off and laid down again (`DirtLaid`, #1819, behind `-dirt-stays`, off):
  boulders below steep ground, gravel in **fans** where a valley opens and before a stream's mouth, mud on flats and where land shuts the water in,
  sand (what the streams ground small, brought back by the waves) on the rest of the shore. The part the sea takes for good is gone to **deep water**.
  Mud is drained by **runnels**, thin where they begin, joining and widening to the water (`MudRunnels`).

**Night look**
: The colours a great city's night is lit in (C111, `NightLook`, its data in `CityNights`): its windows' light, its lamps'
  flames and their light, its lamps and fires seen from the sea, the lit wisp over a smoke hole; named by the city kind's
  night. Its hours are not its own but its people's day's (`CityDay.lit`, `lightsOut`), and the two together are the
  city's **night** as drawn (`CityNight`). Every city's is `warm-windows` until its own is made.
  A **town's own night** (#1671, `CityNights.Own`, off but for `-town-nights`) has **rows** of lights besides (`NightRow`: the
  lamps along one kind of way, the fire on the great building), and one light no other town has.

**Kit's face**
: What a great city's kit says to the plan, the look and the people (C103, `IKit` in `Scripts/CityKinds/Faces/`): its
  buildings' footprints and roles, the roles a plan must lay for it, its furniture by the plan's kinds of thing, what it
  stands at a city's places, what is under foot, its play things, its wall, its rooms' solid pieces, its door lamp, its
  people's looks and its walls' night glow, as plain numbers and names. Nothing outside the kit asks which city it is.
  Since C104 its needs are the one list of a city's buildings: each with the numbers the plan reads (zone, floors, a
  shop's sign and word, trade, smoke, noise, water, berth) and whether the plan lays it.

**Settlement role**
: What a country settlement asks a city's kit for (C110, `SettlementRole`, `IKit.SettlementPiece`): a farmstead's yard
  wall, crop and greens, a village's fence, midden and rack, a fishing hamlet's landing, rack, drying line, tool rack,
  chest and boat, and the field walls between the fields. The kit names its own piece for each; a role it has none for is
  the missing look's block of the part's size, never another kit's piece. A settlement's homes are the kit's house and
  poor house by their building roles, and its play things are the kit's own.

**Plan rules**
: A great city's plan's own data, by its shape (C104, `CityPlanRules`, one a `CityLayout`): its streets' widths by rank
  (8, 6 and 3 m), its places (a well made a shrine, a yard inside each gate, a fire by the inn), its wall, the terrace it
  cuts its ground in and the roles it lays from its kit. Two kinds sharing a plan share its rules; a town after a city
  takes its widths and terrace only.

**Paper map** (a city's) and its **layout**
: A great city's island seen from above in a browser, where its streets, squares, quarters, edges, landmarks and gates
  are drawn and moved by hand before the game lays them (C131 to C134; the ruling "Bone's layout on a paper map"). Its
  **export** (`world/cities/<city>/plan/`, `tools/city/plan-export.mjs`) is the island's heights and ground before the
  city is laid, today's plan and the rules a layout is checked by; its **layout** is the file the user settles
  (`layout.json`), which the game then lays the city from.

**City compendium**
: The one place a great city is described (C34, `docs/design/cities/`): a folder a city theme with its region,
  materials, architecture, furniture, plan, people, goods, voice and open questions. Written first; the code follows it.

**Look** (a face's), **move** (a body's)
: A look is one thing a face can show (a smile, worry, cold: `FaceShape`), any two mixed. A move is one thing a body does, a few seconds long
  (greeting, hauling, dozing: `PersonMove`), with the look that goes with it. What a body **says by itself** is the look, the move and the
  gaze the game gives it for what happens to it, with no button (`BodySays`, #149).

**Spray** (of leaves)
: A twig's worth of leaves and flowers drawn as one picture and cut out along its edge, laid on one bent piece; a crown
  is many of them (`-cut-leaves`, #1709). Not the sea's spray.

**Leaf sheet**
: the eight pictures a kind of island's plants are cut from, bark among them; two are held at a time (`Leaves/IslandLeaves.cs`, #1709).

**Voice** (a people's)
: How the people of one city speak (C34, a city's `voice.md` and `voice.json`): the rhythm of their sentences, their
  greetings, yes and no, oaths, sayings, own words, tics and the landmarks they give directions by. Words that belong to
  the world, for dialogue; never interface text.

**Talk**, **line** and **talk kind**
: A person of a settlement speaking (D50, `Scripts/Talk/`): a **line** is one turn, at most two short sentences and
  perhaps a gesture, of one **talk kind** (greeting, nod, leave-taking, yes, no, thanks, where I live, the way, the way
  over the sea, the weather's sign, an ask said aloud, taken, refused, done, what I heard, a reason said in passing),
  made from its city's voice. Never interface text. Opened and closed by a **wave** (below), or closed by walking off;
  a look alone gets at most a nod; no button. Only the player spoken to reads the **lettering** (the words in the air
  by the speaker); everyone else within hearing hears the **murmur**.

**Wave**
: An open, empty hand raised at a person within reach (K32, the owner's answer of 2026-11-26): the one way to open talk
  with them, and to close it again (in play, #1567: kept up while they talk, lowered to close). Not a button: a pose of the hand, as an empty hand held out toward a place asks the
  way.

**Murmur**
: The wordless voice people speak in (K32, `Murmur`): a beat a syllable of the line, timed by the city's rhythm (its
  `voice.json`'s `murmur` block: how long a syllable, the gaps, the pause before speaking, the pitch and its fall or
  rise, how loud, the stress) and the speaker's own pitch; hummed by the speaker's own **mouth** (`HumMouth`: how long the
  throat, how much breath, how rough, how far through the nose; theirs for life). Heard by everyone within hearing; the words are read only by
  the player spoken to.

**Run-off**
: The rain that comes down an island's ground (`RunOff`, `-after-the-rain`). A **gully fall** is a thin white fall that hangs in a cliff's
  gully while it lasts; the **brown fan** is the stain before a stream's mouth.

**The kinds of high cloud**
: The thin ice cloud far over the weather, in five kinds by what is coming or has gone (`HighClouds`): **threads** (something a day off), the **torn sheet** (it is large and nearer), the
  **smooth veil** (rain within hours), **ripples** (a small storm or a shower) and the **plume** (what a storm that has passed leaves streaming behind it).

**Shower**
: Rain from one heaped cloud on a fair afternoon (`Showers`): the heap grows tall, then a grey veil hangs under it for two
  to five minutes over a patch 1.8 to 3 km wide that drifts downwind, seen coming over the water and sailed round. Not a
  **storm**: no gale, no lightning. Fixed by the seed.

**Slow sun**
: The sun lingering near the horizon (`SlowSun`, `-slow-sun`): a third of its pace within 7.5 degrees of the line, at dawn
  and dusk, noon and night a little quicker, the day still 20 minutes. Everything that lives by the hour lives by it.

**Short nights** (`-short-nights`, off, the user's to choose)
: The deep night going 1.6 times as fast as the deep day (`SlowSun`), so that of a day's twenty minutes six are dark and not nearly eight; dusk and
  dawn as long as with the slow sun, noon and midnight where they were, the sun up earlier by the clock and down later.

**Spire**
: One of the tall needles of rock on the mountain of the city above the clouds (`PeakMountain.Spires`, brief 393): what is left between the upright joints of its granite, so they stand in rows, each with one or two lower horns at its side; the last ones stand in the sea. Not a **sea stack**, which the waves cut.

**Stroll**
: The pace a settlement's people walk at (K32): two thirds of the player's, 2.13 m/s, 107 m a game hour. A person's
  day is kept under about three game hours of it; one too far from their work does it at their own **door** (the net
  mended, the loom set up at home).

**Giver** (of an ask)
: The person whose need an ask is (K32, `AskGivers`): every ask on the board is one person's, the board where their
  tokens hang; they offer it face to face too, and thank and pay when it is done. An ask with no one obvious behind it
  has one all the same: the bell off a wreck is asked for by the household whose old one lost that boat, a beast driven
  off by the fishers or gatherers whose ground it troubles.

**Ask token**
: The small thing an asker holds out while saying their ask aloud (D50; a chalk tally, a knotted cord, each city its
  own in its `voice.json`): a hand that takes it takes the ask, walking off with it not taken refuses it, and given back
  with the ask done it is paid. On home's board (#1554, `AskToken`) it is a wooden slat that shows the thing wanted, a
  **token's notch** down its edge for each one asked, filled for each given, the pay as gold, silver and bronze discs, and
  for an ask with a deadline a cord beside it, burning up from its foot, as long as the time left. One that sends a crew to an island (#1568) shows the island's
  shore as the crew's chart has it, with a notch for each quarter to be drawn; one to an island nobody has seen, a bird flying from home.

**Sent out to see**, **by the way home** and the **question**
: What home's board asks a crew to look at and not to bring (#1568, `SendsOut`): a shore to draw, an island to find, done by holding the chart up at the board. An island **by the way
  home** is a second one to sail past, so that a voyage goes out by one and home by another. The **question** (`WhyThere`) is why somebody wants to know of that island and no other,
  put by the sign it shows over the sea or the kind of land it is (`Wonder`), another one for a kind of land the crew has stood on before; only going there answers it. While the ask is in hand its **mark** is on the chart in red.

**Giving mat**
: The woven mat before the ask board (#1560): what a taken ask wants, let go on it, is given: a notch fills on its token, and it is the
  village's from then on, lying there till the day turns. Anything else just lies there.

**Trading mat** and the **stall's answer**
: The mat before a stall (#1564): a thing let go on it is answered within a second by coins laid beside it, for all of that kind lying there.
  A hand closed on the coins sells it; the thing taken back takes the coins away.

**Parcel**
: What one village sends the other (#1728, `Parcels`): a token on the board that puts a wrapped thing in the hand that takes it, given by laying it on the other
  village's giving mat, where it is paid (pay on delivery). It goes between two of one family. Wet, it is paid all the same; lost, it is owned up to by closing on its token, and nobody scolds.

**The gull's tax**
: The one fish a day a gull takes at home's stall (#1564), circling in plain sight first; a fish somebody stands by is left alone.

**Sign** (the weather's, as said)
: The weather a person sees and says (D50, `TalkSign`): fair, wind rising, storm, fog, calm, rain. Wind rising, storm
  and fog are dangers, and a person calls them out unasked: a warning sign in words.

**A person's day**: its **parts**, each a **stay** or a **walk**
: Where one of a settlement's people is from midnight to midnight of a game day (K31, `PersonDay`): stays (asleep, at
  home, at work, at the market, at the well, at the great building, out at dusk, keeping watch, sheltering, holding
  still, calling on someone) joined by walks along the town's streets. Fixed by the world's seed, the day and that
  day's sky, never stepped or rolled: where anyone is at an hour is read from it.

**The crowd**, a **figure**, its **pose** and **stand**
: The city's people as a scene shows them at one moment (K33, `CityCrowd`): each a figure with a place on the ground,
  a heading, a pace and a pose (walking, carrying, standing, at work, sitting, at play, buying, keeping a stall; indoors
  or asleep, and then not shown), read from their days and never stepped. A stay's **stand** is the spot of ground it
  is kept on, no two people's on one spot at once; a walk goes from stand to stand by the streets, to the street's side,
  out of doors and through the wall's gates, never through a building, the wall or the water.

**Town's ground**
: What a town's people stand and walk on (K33, `TownGround`): its buildings' footprints with their doors, the play
  greens and open plots, the wall and its gates, the benches, stalls and well-heads, and where the land is dry.

**Household**, **kin** and **friends**
: The people who share a home (K31): its members are each other's kin; each person has one or two friends from the
  homes nearest. The working grown of a household share a job; the jobs go to the households living nearest their work
  (K32), the town's shares kept. In a city one to three a household by the seed, about one and a half (K34, the owner's
  choice), a grown one in every household; a village one or two a hut the same way (K35).

**Many-household home**
: A home of several households, each one to three people, where a city's ground holds too few houses for a city (fewer
  than 120, K35, the owner's answer: "more people per home, but larger houses like apartments"): the bigger homes
  first, a storey for every two households; what it looks like is each city's own (its guide's architecture, proposed).

**Big works** and **crew**
: The works by the water (K35): the quay and its landings, the yard (the slip), and the works by the water (the fish
  landing, the try-works and each city's like): each takes a crew of 15 to 20 by the seed; any other workplace eight at
  most. A crew comes from the homes within a walk of it: a longer walk than to other work since K37 (the owner: "let
  them walk farther"), the works with fewest homes near drawing first. A works still short after that walk hires from
  up to about 600 m, nearest first (K40, the owner), and that crew's day may walk as far as its way to work needs.

**Home craft**
: The work a person does before their own door when no workplace within a walk has room for them (K35, the owner's
  answer: "a mix of home crafts and bigger crews"): by their job, a thing in hand and a pose the crowd shows (a net
  mended, a basket woven, cord twisted, treenails whittled, a band loom, a quern, a carving); at most about a fifth of a
  city's working people.

**Lingering**
: A person's last while out of doors at the end of a day out (K36): at their own door, on a bench near home, or on the
  quay before they leave their work by the water, an hour and a quarter at most in the evening and a quarter hour at
  noon, spread by the seed so a city's lanes empty slowly; never in rain or a storm's sign, never a child after dusk.

**Walking farther** (a day's)
: A day's walk is kept to about three game hours, twice that for one the owner let walk farther (K37): a crew at the
  big works by the water (more again for a crew hired from far, K40), one whose evening is at the inn or the great
  building, a child who plays on a green.

**The inn's regulars** and **lodgers**
: Where a city's evening is kept at its great building (the bone city), the inn still has its evening (K40, the owner:
  "regulars and travellers fill the inns"): a regular is one of a household (about a quarter of them, by the seed) that
  lives within the inn's evening walk but beyond the great building's; a lodger is a traveller staying at the inn (two
  to four an inn, by the seed), who sleeps there and has no work in the city. Both spend the evening at the inn.

**Terraces** (a wall's)
: Low cliffs stepping down from a wall's end to a beach, each a few metres with the next terrace at its foot (K37, the
  owner: "carry it down to the water"): the wall steps down them to a coastal tower at the water; a cliff over 8 m is a
  sea cliff, which it does not climb or descend.

**The inn's tables**
: The tables and benches the plan lays out of doors before an inn's door, and its lamp or fire (K36, the owner's
  answer: "Yes, tables outside"): of an evening part of the inn's company sits at them or stands with a cup by the
  light; in rain they go in.

**Trade** and **workplace**
: A person's own work in their city's words (K31; the compendium's `days.trades`: a salter, a rib-hall keeper, a
  girth-keeper, a pump hand) under the goals module's job, and the place they do it: a building or a place of the plan
  in a zone that fits the job, the nearest to home. In a city every workplace has someone, and at most eight work at
  one but the big works' crews; the rest work at their own door at a home craft (K34, K35).

**Reason** (a person's)
: Why a person is doing what they are doing, in a short line in their city's voice (K31, `Reasons`, the compendium's
  `days.reasons` and `days.work`): "The pans want raking before the sun's high." Words in the world, never interface
  text. Said now and then as they pass a player (K32): a murmur unless they pass close, and never the same words to one
  player twice within ten minutes; where they live they say only when talked to.

**The giant's hour**
: One fixed hour of each game day on the giant's back, the same every day of a world and set by its seed (K31,
  `CityDay.StillFrom`): the stalls fold half an hour before, and through it nobody walks.

**House form** and its **hand**
: One of the shapes a city's house is built in (C47, the owner's choice for the bone city's rib house: low end-on,
  loft, side-on, double), with the plot it needs, width along the street by depth back from it; the **hand** is whether
  it is laid mirrored. A city's plan lays each house plot for a form and a hand, as wide as its form, mixed along a
  street by the seed (`HouseForms`, `CityPlot.form`, `mirrored`).

**Open building** and **front**
: In a city's plan (C30), a plot whose building has an inside to walk into (the great building, the market's shops, the
  inn; `BuildingType.open`, `CityPlot.Open`) and one that is a front only (an ordinary house). C30 called the first an
  open plot; since C50 an open plot is a plot left unbuilt (below). Since C59 a front has rooms too (**room**, below):
  "open" now says only that the plan lets the street's people walk in.

**Open plot**
: A house plot of a city's plan left unbuilt (C50, the owner: "we shouldn't try to fill every single plot of land"),
  by a rule from the seed: more toward the city's edge, fewer on the major roads and fewest on the main street, never a
  whole street front; and wherever a house would take a shallow form only because no deeper one fitted. Each has a use
  from the city's own life, kept on the plot as plain data (the bone city's yard, kelp drying ground, boat hauled up,
  bone midden or garden patch; `CityPlot.use`, `CityPlan.open`, `CityOpen`).

**Play green**
: The open ground in each residential quarter of a city where its children play (C50, the owner's answer: "about the
  size of three or four house plots", several to a city, not one large park): a run of three or four house plots side by
  side left unbuilt, with the city's own play things stood in it (the bone city's sand ring, rib swing, vertebra
  stepping stones and jaw-bone climbing arch, `BonePlay`); a city whose guide names none has a bare green
  (`CityArea` of kind `play green`, its `things`).

**Barter village**, **swap** and **trade run**
: A settlement more than 40 km from every city keeps no coins (K24, the user 2026-11-24): a **barter village**. Its asks
  pay in its goods, and coins buy nothing there; a **swap** is goods for goods, judged on its own by what the village
  thinks each is worth at its own prices, so it always gets what it valued more. Each makes one good no other place has
  and the coin markets want. Home's elders tell of them, and the way, once the crew has the ship. A **trade run** is
  buying goods at a coin port to swap there and selling what they fetched at a coin port.

**Pay on delivery**
: A carry or a ferry is paid where the parcel or the passenger is delivered (K29, D25), from the asker's chest, so a
  voyage out ends with coins in hand at the far end and a new ask from its board; both the asker and the place
  delivered to give standing. Carries and ferries go only where people live.

**Atoll**
: A ring of reef round a deep lagoon, with low sandy islets on parts of the
  ring and no land in the middle. One of the four kinds of island (D13).

**Autopilot peg**
: A peg by the tiller (B253): take it and it lashes the tiller, and the boat holds the heading it had, trimming its
  sail; take it again, or the tiller, and it lets go. It lets go by itself within about 100 m of land.

**Helm**, **sail place** and **oar place**
: Every boat is driven from two places, the stick the same at both (D52 as amended by B371): left and right steer,
  forward and back set the power. The **sail place** is her helm (the ship's wheel, the canoe's and the raft's tiller):
  it steers and sets how much sail, from furled (all the way back) to full (all the way forward), held where it is let
  go; the trim is the crew's. The **oar place** is her rowing place (the raft's oars, the canoe's paddles, the ship's
  stroke on her lower deck): it sets the stroke, from backing water to a hard stroke, left and right pulling one side
  harder; her crew row it where she has one, else the player rows. No mode button: a player walks to the other place.

**Role** (aboard) and **navigator**
: A job a player takes by standing at its place aboard, one job each (D52), in place of the old stations (a sheet, a
  halyard, an oar). The helm sails her; the **navigator**, at the ship's chart table, reads the chart and calls the way.
  A gunner comes with weapons.

**Band**
: One of the four reaches of the view, measured from the eye in 3D (D20): the near (hands, deck, one's own body), the
  middle (islands and boats about), the far (the horizon, far islands, storms) and the sky. Each thing drawn says
  what it draws in each.

**Biome**
: What an island is made of and what lives there (D26): its warmth, wetness and **strangeness**, its grounds' names
  and colours, the landforms it takes, its plants, beasts, fish, goods, wrecks and warning signs. From the ordinary
  (Palm isle, Pine fells) to the bizarre (Glass dunes, Sleeping giant). Replaces the four kinds of D13 and the
  peoples' themes as what an island is.

**Bay** and **point** (a made island's shore's), and its **stand**
: Read off a made island's outline (I40, `IslandShore`): a place's stand is how far it stands out of the chord across
  its neighbours on the shore; a point stands out, a bay is as far in, the rest is straight. With the recipe's
  beaches in bays the beaches lie in the bays, the biggest first, and the cliffs on the points.

**Mark** (an island's)
: The one thing on a made island's skyline to know it by from the sea (#1274, `IslandMark`; off, an experiment): a tooth
  of rock, three fingers, two horns, a table top, a hill broken off to a cliff, a stack, a row of stacks, an arch, a
  stand of tall trees or one great tree. Not a **site mark**, nor a **landmark** a city's people give directions by.

**Beach fire** (proposed)
: A fire a washed-up sailor makes on a beach (#1662, `BeachFire`; plain rules only, off): three pieces of driftwood laid
  together, two of them rubbed, a piece in each hand, until they catch. Its glow is seen about 1.6 km by night, its smoke
  1.4 km by day, 2.2 km with weed thrown on, white where a village's is grey, so smoke still means a village (D16).

**The pot** (the fire's), a **breath**, **grey**, **waking** a fire, **two sticks** (proposed)
: The village's fire carried over the sea as embers in a clay pot (#1744, `-fire-in-a-pot`, off; `EmberPot`, `PotAboard`). A **breath** is the pot
  held up close in both hands by somebody standing or sitting still, three seconds of it. Embers go **grey** when they want one, and somebody near says
  so. **Waking** a fire is the minute and a half from a glow to the logs (`FirstFire`). **Two sticks** make a fire where there is none (`TwoSticks`):
  rubbed fast enough they leave a coal in the dust, and a heap that smokes on by itself has one in it. Not the **ember pot** of the cap landing's rooms.

**Beam**
: A pole lashed across two hulls to hold them together (D9). Two canoes and
  two beams make a catamaran.

**Bilge**
: The bottom of a hull, and the water that collects there. **Bailing**
  scoops it out.

**Building kit**
: The one set of looks and parts every built thing is put together from (B223, D18, `BuildingKit`): worn and fresh
  plank, a log with its bark, a pole without, coir rope, thatch, a woven mat, stone, cloth; a post, a beam, a
  lashing, a plank, a decking of planks with gaps, a thatched pitch, a wall panel, a stone footing. Each island's
  people have a **theme**, a tint over the same looks (the home village's pale weathered wood and coral stone; the
  forest island's dark wood and basalt). A new structure is a recipe of parts, not new art. In code a built thing's parts as
  plain data are `BuiltParts` and drawn by `PartsMesh` and `PartsDrawn` (R41).

**Substance**, its **kinds**, **swatch**, **states** and the **material library** (T146; the user, 2026-12-03)
: What a thing is made of (wood, stone, bone, cloth, rope, straw), defined once in the material library
  (`docs/design/studies/materials/`). A substance is a family with **kinds** (wood: oak, pine, palm), alike in their
  properties (each floats, an oar can be made of it) and each with its own look; a kind may have bark, a layer over
  its wood. Its **swatch** is its colour, gloss and texture, with **variants** (fresh, worn, tarred) and a city's or
  island's customising as a layer over the default. Wood comes in **forms** (a plank, a pole, a log in its bark); a kind, a
  form, a variant and a theme are each a **layer** over the swatch, its colour changed only by a ratio (`Scripts/Materials/`,
  M01). Its **states** (wet, burnt, zapped, oily) are drawn over any
  substance by the library's one state shader. Not a Unity material, and not a patch's burn numbers
  (`PatchMaterial`) or the chemistry's material kind.

**Paving**, its **laying**, **age** and **upkeep** (#1769; the user, 2026-12-26)
: Stones laid close for feet: a street, a yard, a quay, a floor. A substance of the material library, made of one of its kinds
  of stone in one **laying** (sunk stones, rounded cobbles, flat flags). Its **age** runs from newly laid through worn to old and
  only wears it; its **upkeep** from kept through let go to **forsaken**, where stones are gone and weeds stand in the **hollows**
  they left. Two dials: an old road may be well kept. Not the upkeep of the works, which is a cost.

**Building type**
: One kind of building a great city builds (C31, `KitType`): its house, its great building, its market, its shops,
  its workplaces and its street things (a gate, a stair, a bridge, a tower), each a **kit recipe** sized to the plot
  the layout hands it, near as every part, at the middle distance as a **block** (its roof's shape in its wall's and
  roof's colours), and, for an open one, with an inside. A city's **furniture** is recipes too: what one sits, lies,
  eats, stores, lights and cooks by, and trades from, with where one sits or lies and which way one faces.

**Building line** (a city's)
: How far a home's front may stand back from the edge of the street or square it fronts, in a city whose plan rules
  give one (C114, `CityPlanRules.buildingLine`; chalk's 2 m, the user: "narrow corridors between tall buildings"): a
  home beyond it is taken off and housed again on a plot that fronts its street, and its floor stands within a **door
  step** (`doorStep`, chalk's 0.5 m) of the street at its door, its ground set down to the street or its floor raised to
  it, so no grass bank stands between the house and its lane.

**Town core** (a city's)
: The ground within the plan rules' `rowCore` of the market's edge, in a city whose rules name one (C118,
  `CityRows`, `TownCore`; chalk's 80 m, the user: "in the core, houses join wall to wall along the lane ... detached only
  on the outskirts"; before the user's "Lay blocks first", 10 m of the market's or a square's edge). It is laid in
  **blocks** before its houses: lanes along the cross street `blockEvery` apart (chalk's 35 m: a **row**, its yards, the
  next row's yards and its row), **cross lanes** at the blocks' ends `blockLong` apart (110 m), and no later street or
  lane inside; a **row** is the city's houses side wall to side wall along a lane, their fronts at the building line. Its
  **core lanes** are the city's own minor streets and lanes with a point in it, each measured as a corridor: the share
  of its two sides a building stands at the building line of, and its widest gap against a lane's mouth. The rest of the
  city is its **outskirts**. Not the **core** (the .NET build).

**Borrowed recipe**
: A city building type raised from another type's kit recipe of its own city (C32, `BuildingType.kit`). Ended by C36:
  every type of every theme is raised from a recipe of its own name, different in shape from its city's others
  (`KitLikeness.TypeBound`), but a **merged type**: two types that are truly one building, raised from one recipe and
  said with `==` in the theme's kit line (`BuildingType.merged`, `CityThemes.SameAs`). A sacred ground keeps its gate
  or marker at its street side and has its own recipe.

**Room**, **threshold** and **shell** (of a building)
: Since C59 (the user: "let's do that now before we get too far on chalk buildings") every kind of a city's building is
  made to be entered or says why not (a store kept shut, racks or a yard in the open). Its **rooms** are the floor a
  person stands on inside (`KitRoom`: a rectangle at the floor's height, a 1.9 m figure's head clear over it and a body's
  width in from every drawn thing), walled or open; a **threshold** is the way from a door into a room; the **shell** is
  the walls the game holds a walker by, hidden boxes round the walled rooms 0.4 m through (`KitShell`). A room's floor
  and what hangs in its doorway are drawn only near.

**Furnished room**, its **layout**, a **form** of a piece, a **place at a piece** and the door's **keep**
: Since C63 (the owner: "interior furniture ... variety in interior layout and choice furniture") a walled room is
  furnished by who lives or works there (`KitRoomPlan`, `BoneRooms`): its **layout** is where the hearth, the beds, the
  table and a trade's things go, by part of the room (back, sides, middle, by the door, by the hearth), laid either hand;
  each piece indoors comes in three **forms** of its city's own stuff, plain to fine, chosen by how well off the
  household is; a **place at a piece** (`KitUse`) is where a person stands, sits, kneels or lies to use it and the floor
  point they walk to it from, kept reached from the door; the door's **keep** is the threshold and 1.1 m in from the
  doorway's face, the door's width, where nothing stands so a door's leaf can swing.

**The chair in the Light**, **the day's line**, **the last seat**
: The one thing to do that belongs to the city in the cave (brief 350, `HollowChair`, tried on its page): an old one is walked to where the
  sun's spot, **the Light**, will be, their chair carried in two hands and set down there, and again when it has gone on. The **day's line** is the brass line in the market's
  floor along the spot's way, a stud for every two minutes; it goes up the **last seat**, a hollowed white stone at its end, where there is room for one.

**Hollow cottage**
: Since furniture-brief.md part 4 a lived-in cottage of the fishing quarter and the villages is drawn open
  (`ThingPieces`, `KitOpening.Opened`): its doorway an open hole with a step, its windows open with a cross of tarred
  bars, an earth floor inside, its things where the interior plan puts them, embers in its hearth and a hearth light.
  A cottage no household lives in keeps its dark door and glass.

**Interior plan**, a cottage's **hearth room**, **chamber** and **outer room**, the **warm corner** and a thing's **use-offset**
: Since C147 (furniture-brief.md) a village cottage's inside is laid out by its household (`InteriorPlan`, `CottageHousehold`):
  the **hearth room** holds the hearth on the chimney's gable; a long cottage is parted by a board partition into it and a
  **chamber** beyond (more beds, the chest, stores, the loom), or, where the door stands far down a long house, an **outer
  room** the door opens into (the work end: wash tub, barrel, sacks, ladder). The **warm corner** is the corner beside the
  hearth where the box bed stands. A thing's **use-offset** is how far it stands from its neat place as someone left it:
  pushed back, turned off square, tipped against a wall, its lid left open, sunk into the earth floor.

**Yard plan**, a household's **trade**, the **sunny wall**, the **lee wall**, **chocked** and **strayed**
: Since C148 (`furniture-brief.md`, `City/Things/YardPlan.cs`) the things outside a village home are laid by who lives
  there: its household (how many grown, old and children, fixed by the house's number) and its **trade** (fisher, farmer,
  smith, miller, woodman, quarryman, baker, cottager, gentry: what the plan says the house is for). The **sunny wall** is
  the house's wall that faces the sun most (from the south-south-west), where a bench stands; the **lee wall** the one
  turned most from the prevailing wind (from the west-south-west), where the woodpile is stacked. A thing on ground
  steeper than 1 in 8 is **chocked** (a wedge or a stone under its low side); steeper than 1 in 3 it is not laid. A toy
  has **strayed** when it lies where it was left, toward the lane or into a corner.

**Ship's room**
: The box a yard's recipe keeps clear for the ship's hull on her cradle (C36, `KitRecipe.ShipOn`, `HoldsShip`): her
  beam by her hull's height with its keel and rail by her length (`ShipBerth.Needs`, 7 x 6.1 x 28 m), nothing of
  the yard inside it, the keel blocks below it and the shores outside it. Every theme's yard has one, and the giant's
  floating pontoon has one alongside it.

**Cross lane**
: A lane laid across from one street to the next beside it (C35, `CityLayouts.Rungs`) where the walk round by the
  streets would be over 1.6 times the line across, so a city's streets are one network a person can cut through: on
  open ground before the houses, or through a house row after them, the house or two in its way laid again along it.

**Works spur**
: A major road laid from a city's major roads to a works, yard or store that lies off them (C32), so every trade gets
  its building and the major roads stay a shape one holds in the head: the theme's own shape and its spurs.

**Quay landing**
: A place along a great city's waterfront where a boat comes alongside and the catch and cargo are landed (C37,
  `CityPlan.quayLandings`): a point of a street by the water, 70 m or more from the quay and from each other, within
  420 m of the quay, at most eight, each with two bollards. With the quay they make the city's **long quay**; the
  waterfront's people work at the nearest. People call one "the landing". Not a **landing** (a beach an island can be
  come in to).

**Slip**, its **head**, **bed**, **ways** and **foot**, and the **way out**
: A great city's yard as ground (C42, `CityYard`, `CityPlan.slip`): a slip runs from its **head** at the street, at the
  quay's height or over it, down its **bed** (the yard's plot, where the ship lies on her keel blocks and is built, at 1
  in 24, or steeper to 1 in 9 where the head stands high) and on down the **ways** she is launched along (1 in 8) to its
  **foot** in water of her draught (2.9 m) and a little more, with a pocket of that depth beyond. The **way out** is water
  of her draught all the way from the foot to the city's anchorage and the open sea; where there is none the yard's way
  is **dredged**. The giant's floating pontoon and the hulks' breaking yard hold her afloat. Not a **berth** (a hulk's
  place in the city of hulks).

**Square lived in**
: A great city's square laid by what it is used for (#1790, `-squares-lived-in`, `SquareLaying`; old Madrid the teacher, for layout and not for size). Its **use** is one of market, crossing, forecourt, gate,
  quiet or quay. Its **streams** are the ways feet take between its ways in, found first and kept free; a **still place** is one off every stream, and only there does a thing stand. A **call**
  (`TownCall`) is what a square asks of the city's people: a keeper behind a counter, a buyer before it, somebody at the water or on a seat, answered by whoever lives nearest.

**Row house**, **covered walk** and **kiosk**
: What closes and serves a square lived in: **row houses** stand shoulder to shoulder on its edge, a market's over a **covered walk** behind posts; a **kiosk** is a small roofed booth with one window and a counter, open at the
  back. Not a **stall** (a board under a cloth, packed away) nor a **market house** or **market hall** (the open roof on posts).
  Where the ground behind a row house is level it has a **back yard**; an edge where no house can stand has a **garden wall** (`SquareGrounds`). One kiosk a square is open **late**, its lamp lit after dark.

**Square** (a city's)
: An open place in a great city where people gather, laid by its plan and paved in play as one (C42, a `CityArea`
  of kind `market`): each city's design says how many it promises (its `plan.md`, "Squares promised"); today every
  city's one is its market.

**Small square** (where a city's streets meet)
: A disc of the streets' own surface laid where two or more streets meet and their ends cannot be laid to meet as one
  surface, or where two major roads cross (C84, `CityJoins`, a `CityArea` of kind `joint`, or `lane joint` where two
  lanes meet). Not a **square** (where people gather).

**Place** (where a city's main roads meet)
: Where three or more arms of a great city's main roads meet off the market: a named open place with its use from the
  city's guide (a well, stalls, a yard, a shrine), sized to its roads so no wedge of road is left (C97, `CityPlaces`, a
  `CityArea` of kind `place`; paved in play as a small square is); and a gate's yard, inside a gate where a road leaves
  the wall. Main roads meet only at a place or the market, never forking under about 60 degrees. Not a **small square**
  (a disc where streets of any rank meet, with no use).

**Harbour square** (a chalk city's, at its landing)
: The sarsen square laid first within 60 m of the quay (C119, `CitySquares`, the user: "the landing keeps its harbour
  square: the quay opens straight into it"): its disc holds the quay on its edge, so the quay opens into it with no
  ground between, and a square that would overlap it is merged into it only where the merged square still holds the quay
  clear of every building's room, else laid beside it.

**Sarsen square** (where a chalk city's streets meet)
: Where three or more arms of a city's streets meet off the market, in a city whose plan rules ask for squares (C112,
  `CitySquares`, `CityPlanRules.squareArms`; chalk's, the user: "as European city maps do"): a named open place, a
  `CityArea` of kind `place` with the use `sarsen` ("Towa Stone"), sized by its arms (3 m of radius an arm, at least as
  wide as its roads ask, never as great as the market), a tall rough standing **sarsen** at its middle, read from afar.
  Every street that runs into it, or into the market, ends on its edge and never through it (since C115 the main street
  from the landing too); its frontage is shops and
  works where the city has them to give, and since C114 every home left on its edge is made a workshop. Since C114 it
  is no wider than keeps its ground within 2 m (`squareRise`, down to what its roads ask), and its ground is one level
  surface at its **top**, the hill banked at its edge and every street brought to it (since brief 489 whole, and so in
  every kind of city, its market and its places too: `LevelPlaces`). Not a **place** (where only main roads meet, with a well, stalls, a yard or a
  shrine), nor a **small square** (a disc of street surface with no use).

**Street bed** (a city street's)
: The ground under a great city's street cut level across its width at its line's height, with a bank up into the
  hill on its high side (C85, `StreetBeds`, the user: "the road should run on flat ground when they're running
  horizontally"): a street along a hill is a terrace cut into it, one up a hill climbs and stays level side to side. On
  its low side the ground as drawn is raised under the street and falls away past its edge, which play carries down to
  the ground as a low **side** in the kerb's stuff. Not an **embankment** (a street raised by the water).

**Shelf** (a square's)
: The level ground a great city's square stands on, wider than the square by room for its houses and a way round, following the
  hill's line (brief 491, `SquareShelf`). Below it a **retaining wall**, above it a **cut face**. Not a **terrace** (each lower step under a high wall).

**Retaining wall** (a great city's)
: The wall of the city's own stone that holds a shelf or a street's side up: it leans in, with a coping and, at the top, a parapet; from about 3 m
  it is several walls with terraces between.

**Cut face** (a great city's)
: Where a shelf or a street is dug into the hill: the hill's own rock with its layers, tool marks, broken stone at its foot and a lip of turf; one over 3 m steps back once, in a **bench**.

**Earth run** (a great city's)
: One line of **retaining wall** or **cut face** the plan lays, 6 m or longer, only where a bank of turf has no room (`EarthRuns`). Not an **earthwork** (the digging itself).

**Street steps** (a great city's)
: Steps across a street where it climbs more than one in four (`StreetSteps`), drawn and stood on alike. Not a **terrace stair** (a switchback down a terrace's face).

**Plot bed** (a city plot's)
: The ground under a great city's building cut level at the height of the street before its door, with a bank up into
  the hill beyond (C89, `StreetBeds.SetDown`): where a street's bed is cut deep into a hill and leaves the house beside
  it on a face over the street, the house is set down to the street. Not a **street bed**.

**Second level** (a great city's)
: What the mushroom city has over its streets: a deck round each great stem, rope bridges between them, stairs round
  the stems, and rooms hung under the caps (`CityAbove`, #1794). The ground stays one height at a place; this lies over it.

**Terrace stair** (a great city's)
: Where a street on a terrace runs to the terrace's edge over the quay, the street ends at the edge and a stair goes
  down to the quay (C88, `CityStair`, `CityPlan.stairs`; the bone city's vertebra stair): the plan says where its top and
  foot are; play does not lay it yet.

**Settlement**, its **settlement plan**, the **ground it is handed**, its **site marks**, a **site ground** and the **kept ground**
: A **settlement** is any place people live that is built the test grounds' way: a farmstead, a hamlet, a village, a
  quarter, a town (D56, proposed). Its **settlement plan** is the one plain plan every maker gives: pads, buildings with
  their households, bounds and the ways through them, ways, yards and things, works and the ground map (`SettlementPlan`,
  C163; a building is a `SettlementBuilding`, its **household** a `SettlementHousehold`: the building's use and name,
  whether people live in it, their trade and standing). A **maker** is the code that lays one settlement's plan
  (`FjordVillage`, `FishingQuarter`, ...); what it lays on the way (its own plan types) is its **working data**. The **ground it
  is handed** is the small face a maker reads instead of a ground by name (the height at a place, the water, the
  wetness, the look, a seed, the bounds; `ISettlementGround`, C162), filled by a test ground, the home island or a made
  island. Its **site marks** are the site's own landmarks in the ground's frame that a maker lays against (the field's
  lane and brook, its green, the cove's stream, the valley's river and its reach), named lines, points, numbers and
  fields (`SiteMarks`), so a maker reads them from the ground it is handed, never from a ground by name. A **site ground** is a
  hand-shaped ground (the fjord's delta, the cove) carried into an island's shape with its settlement: exact inside
  its **kept ground** and blended into the island outside it. The grown home island's kept ground is the village's
  ground, the dock, the reef's gap, the wreck cay and the first crossing (the user, 2026-12-10).

**Test ground** (a city's), its **crags**, **col** and **summits**
: Ground shaped by hand, not from a seed, where a quarter is made right before a whole city (C143, the user,
  2026-12-08: "cities from the ground up"; `TestGround`): 400 m square, a gently rolling flat stretch, a hillside rising
  from it cut by gullies the rain carved (cut where the water gathers, deeper and wider the more ground drains to them, so
  they differ in size and spacing, branch, and the small ones soak away before the hill's foot) and a river bend along the
  hill's foot, stones and tussocks lying where the ground puts them, uneven by a fixed hash and never a seed, in its own scene (`CityTestGround`) with its sky held at noon or at golden hour
  (`TestGroundLight`: the sun low behind what the eye looks at, the shadows long toward it). A **crag** (`TestGround.Crags`)
  is a band of hard rock outcropping on the hillside as a face 5 to 11 m high, facing down the hill, its top bare rock
  running back in slabs over a bench and its foot an apron of talus and fallen blocks; no gully starts on it. The crest
  holds two **summits** with a **col** between them, the dip where the ridge joining them is lowest, the ground falling
  from it both ways (to the hill and past the north edge).

**Village plan** (a test ground's), its **pads**, a pad's **scar** and **retaining wall**
: A village laid on a test ground as plain data (C145, `City/Villages/`): its lanes as centre lines with widths, its
  plots with their bounds, its buildings, yards, works and clutter. Every building and level work stands on a **pad**:
  its footprint and the level its earth is brought to, chosen from the ground under it (balanced, cut in or raised),
  its floor a sill over that. Where the pad cuts into the hill the bank left uphill is its **scar**; where it is filled
  above the ground below, a **batter** (a sloped bank, under 0.6 m) or a **retaining wall** holds it. Earthwork (C144)
  cuts and fills the ground to the pads.
**Toft**, **ride**, **sawpit**, **charcoal clamp** and **stump field** (a forest village's)
: The forest hamlet's words (C145, `ForestVillage`). A **toft** is a cottage's own plot with its yard and garden behind
  it. A **ride** is a track cut through a wood to drag felled timber out on a sledge, zig-zagging up a slope. A
  **sawpit** is a trench under a log where one sawyer stands below and one above to saw it into planks. A **charcoal
  clamp** is a dome of stacked wood covered in turf and earth, burnt slowly for days into charcoal, leaving a black
  hearth on the ground where it stood. A **stump field** is ground just cleared of its trees, their stumps still in it.
**Biome test ground**, and the mountain's: **cirque**, **tarn**, **arete**, **horn**, **talus**, **moraine**, **riegel**, **treeline**, **krummholz**
: A test ground made for one biome, its quarter's site chosen on it (C143, the user, 2026-12-08: "Grounds overnight";
  `City/Grounds/`). The mountain's (`MountainGround`, 640 m square) is an alpine valley as ice left it: a **cirque**, the
  armchair hollow a glacier's head carved, holds a **tarn**, the small lake in its overdeepened floor; the cirque's rim
  is an **arete**, a knife-edged crest where two cirques' walls meet, rising to a **horn**, a peak three or more cirques
  cut. **Talus** (or scree) is the rock that falls from the walls and lies at its angle of rest (about 35 degrees) in
  cones and aprons at their feet. A **moraine** is a ridge of rubble the ice dropped: lateral along the valley's sides,
  terminal across it where the ice ended. A **riegel** is the rock step across a valley below a cirque, its knobs
  smoothed by the ice up-valley and plucked steep down-valley. The **treeline** is the height above which no tree
  stands; at it the trees grow as **krummholz**, low and pressed by the wind.
**Pad** (a village plan's), and the mountain hamlet's **bank barn**, **hay terrace**, **leat**, **mule track**, **spoil heap** and **splitting floor**
: A **pad** is a building's, a terrace's or a quarry floor's level ground in a village plan (C145): its footprint and its
  wanted floor height, chosen from the ground under it; earthwork (C144) cuts the hill to it behind (the scar) and fills
  under it in front, held by a retaining wall. The mountain hamlet (`City/Villages/MountainVillage`) on the mountain
  ground's meadow bench: a **bank barn** is dug into the slope so its byre is entered from the downhill side and its hay
  loft from the uphill one; a **hay terrace** a narrow strip of mown slope levelled behind a dry-stone wall, stacked one
  over the next; a **leat** the channel that takes water off the stream at a weir and leads it along the slope to the
  mill's wheel; a **mule track** a narrow path for laden animals that zig-zags up a slope in legs and hairpins; a **spoil
  heap** the waste rock a quarry tips down the slope below it; a **splitting floor** the yard where slate is split into
  roofing slates.
**Tundra village** (the tundra ground's village plan), its **sunk floor**, **turf dyke**, **corral** with its **wing walls**, **peat bank**, **skin frame**, **meat cache** and **blubber hearth**
: The village of reindeer herders and sealers on the tundra ground (C145, `City/Villages/TundraVillage`), dug into the
  south-facing scarp where the moss stands over the stream's gravel terrace. A **sunk floor** is a dwelling's floor dug
  half a metre under the ground in front of its door (`TundraPad.sunk`), a step down at the door, so with the scarp
  cut behind it the turf house stands half in the ground; a pad on **posts** (`TundraPadKind.Posts`, the fish-drying
  shed) has no earthwork. A **turf dyke** is a low bank of stacked turf marking a plot. The **corral** is the stone-walled
  ring the herd is driven into, through a funnel of two **wing walls** spreading out onto the open tundra, with a small
  sorting pen beside it. A **peat bank** is the face where peat is cut from the wet moss for the fire, the cut blocks
  stacked to dry and then against each house's windward gable. A **skin frame** is a pole frame a hide is laced into to
  dry; a **meat cache** a heap of stones over meat or blubber kept from dogs and foxes; a **blubber hearth** the open
  fire by the shore where seal fat is rendered in a pot.
**Fjord ground**, **trough**, **hanging valley**, **notch**, **couloir**, **scree cone**, **fan** and **delta plain** (a biome test ground's)
: The fjord's test ground (C143's biome grounds, `FjordGround`): 800 m square, no seed. The **trough** is the U a glacier
  carved, drowned by the sea: walls rising 330 to 450 m from the water, steepest high up, rounding onto the shoulders.
  A **hanging valley** is a side valley whose floor stops some 200 m over the trough, its stream cut a **notch** in its
  lip and falls from it down the wall. A **couloir** is a gully worn down the wall's fall line; under each one a **scree
  cone** of fallen blocks lies at the angle of repose, largest at its toe. A **fan** is the gentler cone a stream builds
  where it leaves the wall (the fall's). The **delta plain** is the flat the river laid at the trough's head, a metre or
  two over the water, ending in a low bank onto tidal flats; the quarter's site is on it.
**Village plan**, its **pads**, **scar**, **retaining wall**, **worn paths** and **clutter points**
: A test ground's village laid as plain data before Unity draws it (C145, the user, 2026-12-09: "shape the earth and
  create a village"): its lanes as centre lines with widths, plots with the bound on each side (a dry-stone wall, a
  retaining wall, a wattle or paling fence, a hedge or none), buildings, yards, works and clutter. A **pad** is a building's
  (or a terrace's) footprint with the floor height wanted on it, chosen from the ground under it: on the flat its highest
  point and a footing, on a slope the middle of its ground, so the cut and the fill balance. Where a pad stands on a slope
  the earthwork (C144) cuts it level into the hill, leaving a raw **scar** face uphill, and holds the fill downhill with a
  **retaining wall**; terraces stack, a garden's above a house's. A **worn path** is the trodden line from a door to the
  nearest way or yard. A **clutter point** is where a thing is left out (a woodpile, creels, a net heap, a boat drawn up),
  each home's own few by a fixed hash of its place. The fjord's (`FjordVillage`): **boat sheds** with their doors to the
  river, a **slipway** into its channel, a **fish store**, **net racks** and **fish racks** (open frames of poles the nets
  and split fish dry on), **cottages** with **lean-tos** (a store under a one-sided roof against a wall) and **privies**,
  walled **hay meadows** with **hay racks** (fences the cut hay is hung on to dry), and better houses on terraces up a
  **zig-zag path** (legs across the slope joined by hairpin turns).
**Country cousins**, a people's **hand**, an **odd thing** and a settlement's **reason** (the ordinary islands' homes)
: The farmsteads, hamlets and small villages of the ordinary islands (`IslandMaker/City/IslandHomes/`, `-island-homes`;
  `docs/design/studies/island-homes/`). They are **country cousins** of the nearest great city: its shapes, smaller, older and mended, in
  their own island's stuff. A people's **hand** (`HomesHand`) is what its houses, beds, wares and odd things are; the rules that
  lay them are one for all. The **odd thing** is the one a place is remembered by (a tally rib, a promise stone, a crow's nest). Its
  **reason** (`HomesReason`) is why to stop: what it sells, lacks and knows, and one thing to find.
**A town in the rain** (#1110), its **stuffs**, **rain's roof**, **wet ground** and **wet mirror**
: What rain does to a town, behind `-towns-in-the-rain` (`docs/design/studies/towns-in-the-rain/`). A **stuff** is what a look is to the rain (thatch, raw wood, stone, mushroom skin): how
  porous, how smooth when wet (`WetStuff`). The **rain's roof** is the town's depth seen from the rain's side: what lies open to it. The **wet ground** is where water stands and
  runs (`WetGround`). The **wet mirror** is the step that lays the picture upside down in puddles and wet ways.
**Storm ready** (#1153), its **deeds**, the **storm sail**, **fronds and trunks** and **high and dry**
: The home village's state by the seconds to the next storm (`HomeStorm`). It is made of deeds (`HomeStormDeeds`), each one person's, at a place, for so
  many seconds before the first gust, and undone after. The storm sail is the great sail in broad bands of black and white let down over the flame tree: up, come home; down, it is too late.
  Fronds and trunks are the palm fronds and banana trunks laid on the roofs to hold them. A boat is high and dry where the storm's sea does not come.
**An ordinary storm at home** (#1706, `-storms-at-home`) and its **company**
: One of the storms that come over the home waters every few evenings, each with a front the weather sends (`StormsAtHome`), as against the
  great storm of the story. Its company is the three who sit it out in the sail house, with room for the crew (`HomeStormFolk.SailHouse`).
**The village's weather** (`-village-weather`), its **sky**, a **shower**'s **first drops**, the **fog watch**, the **lid** and a **lent hand**
: A village's people living their own day's weather (`VillageDay`). Its sky (`VillageSky`) is the day's showers and fogs read ahead from the
  seed, the same on every machine. At the first drops people look up; by the time it rains in earnest they go under a roof (`VillageRain`). The
  fog watch (`VillageFog`) is whoever stands at the landing's end with a lamp, by day, while the fog is thick. The lid keeps the rain off the
  fire. A lent hand (`HomeStormGrips`) is a player's hand on a rope or a canoe's side while the village hauls its boats before a storm.

**The home village as made** (2026-12-23), its **flame tree**, **home light**, **canoe gate**, **sail walk**, **sail house**, **Net Lane**, **children's green** and **look-out**
: The starting village drawn anew on its own plan (`IslandMaker/City/HomeVillage/`, ground key `home-village`; `docs/design/studies/home-village-made/`).
  The **flame tree** is the great scarlet-flowered tree over the fire, hung with gourd lamps, one for every crew at sea; the **home light** is the large lamp at
  its top; the **look-out** a floor in its limbs. The **canoe gate** at the dock's foot is the village's first canoe laid across two carved posts; the **sail
  walk** the way up from it, under worn-out sails. The **sail house** is the open house over the loom. **Net Lane** is the narrow way between the net-mender's hut
  and the fishers' long house. The **children's green** is the open ground under the tree.

**The near village as made** (2026-12-23), its **tern**, **red fish**, **web**, **rope walk**, **dip**, **far flax**, **hammock house**, **stakes at the gap**, and the isle's **first raft**, **wind's shells**, **sweet clam** and **lone hammock**
: The near isle's village drawn as a place on D61's own plan (`IslandMaker/City/NearVillage/`, ground key `near-village`, behind `-near-village-made`;
  `docs/design/studies/near-village-made/`). The **tern** is the white bird 36 m high on the isle's top, the **red fish** the one on crossed spars over the beach: seen one under the other they
  show a raft the way through the reef. The **web** is the shade net knotted over the fire. The **rope walk** is the level run under palms where rope is twisted, one end at a wheel. The **dip** is the
  long lever that lifts the sea into the pans. The **far flax** is the field past the plot. The **hammock house** is where a crew sleeps. The **stakes at the gap** are the two lamp posts on the reef. The
  **first raft**, the **wind's shells** (conches on a rope), the **sweet clam** (a shell that fresh water drips into) and the **lone hammock** are found by walking round the isle.

**The cone's landing quarter** (2026-12-23), its **stair house**, **bubble hut**, **furnace vault**, **kiln house**, **drying loft**, **spring domes**, **plume tower**, **stair gate**, **Look-up**, **Needle Steps** and **lip**
: The smoking cone's quarter laid fresh on its own mountain (`IslandMaker/City/Cone/`, ground key `cone-landing`; `docs/design/studies/city-from-ground/quarters/cone/`).
  A **stair house** is a black storey under a pale one, its back the rock, its roof the street of the terrace above. A **bubble hut** is a one-room dome of
  clinker. A **furnace vault** is a vault open at one end round a furnace (the glasshouse, the forge); the **kiln house** a potters' shed between two kilns; a
  **drying loft** an open floor under a fern roof over a store; the **spring domes** the bath over the hot spring. The **plume tower** is where the fire-keepers read the
  smoke. The **stair gate** is the arch at the Stair's foot; the **Look-up** the floor under the great vane where everyone looks at the plume; **Needle Steps** the narrow
  stair west of the Stair, with rooms built over it; the **lip** the balcony over the crater's lake of fire.

**The starting village's new plan** (C149), its **stone platform**, **stilts**, **steps** and **canoe shed**, and the island people's things: **sleeping mat**, **carved bowl**, **gourd**, **fish trap**, **net-mending frame**, **paddle** (a household's), **coconut grater**, **mortar** and **fish-drying rack**
: The starting village laid again fresh in plain data (the user, 2026-12-09: "start over"), on the starting island's
  own ground, keeping the island people's look (`IslandMaker/City/HomeVillage/`, `HomeVillage.Lay`): round reed huts and
  woven long houses, each with a household and its trade. A hut stands on **stone footings** on level ground, on a
  **stone platform** where the slope asks for a pad (cut into the hill above, filled below, its stone face holding the
  fill), or on **stilts** on the low slope to the bay, each post as long as its ground asks, with **steps** (a notched
  log) down from its door. The **canoe shed** is the boatwright's open roof on posts over a finished canoe. What a
  household owns, at the furniture kit's end (`ThingKind`): a **sleeping mat** of plaited pandanus (rolled by day for
  some), a **carved bowl** of one piece of wood, a **gourd** for water, a **fish trap** of split cane (a long funnel trap
  or a squat pot), a **net-mending frame** (a pole on two forked posts with a net hung on it), a **paddle** carved from one
  piece (a steering paddle has a crutch grip), a **coconut grater** (a low seat with a shell grater on its neck), a
  **mortar** with its pestle (or a pounding board), and a **fish-drying rack** (split fish hung on cords between forked
  posts). No box beds, tables, chairs or barrels: they are not these people's.
**Stilt quarter** (the stilt city's landing quarter laid fresh), its **stilt flats**, **fairway**, **canoe stage**, **market pool**, **temple pool**, **lookout**, **gangplank**, **ferry post**, **pickers' things**, **tide well**, **flood post**, **water door**
: One quarter of the stilt city on its own hand-shaped ground, beside the old city's plan (`City/Villages/StiltQuarter`, ground
  keys `stilt-quarter` and `stilt-quarter-low`; `docs/design/studies/city-from-ground/quarters/stilt/`). The **stilt flats** are
  its ground of grey mud, drawn at **high water** (the game's sea level) and **low water** (1.1 m under it). The **fairway** is the
  dredged way in from the sea; the **canoe stage** the low sloping jetty a canoe lands at. The **market pool** and **temple pool**
  are the wider water the market and the temple stand in. The **lookout** is the mark keepers' floor between the temple's two
  roofs. A **gangplank** joins a raft to its lane whatever the tide. A **ferry post** is a mooring post with a shell bell where a
  way ends at the water. The **pickers' things** are the mud sledges, rakes and baskets out at low water. Inside (`inside/`): the **tide
  well** is the round hole in the temple's deck with the water under it, and the **flood post** the black post that stands in it with
  every great flood's mark; a home's **loft** is its floor under the ridge, its **water door** the back one to the ladder.

**Salt quarter** (the white salt city's landing quarter laid fresh), its **pans**, **threads**, **Sky Walk**, **White Way**, **wind tower**, **sweet cistern**, **salt hill**, **great salt store**, **tide gate**, **water tile**
: One quarter of the white salt city on its own hand-shaped ground, beside the old city's plan (`City/Villages/SaltQuarter`, ground
  key `salt-quarter`; `docs/design/studies/city-from-ground/quarters/salt/`). The **pans** are its square pools of pink brine, level
  with the sea, which a **tide gate** in the outer dike lets in. A **thread** is a low walk a hand above the brine; the **Sky Walk** is the
  one from the market to the store. The **White Way** is the main street in from the sea gate. A **wind tower** is the guide's
  windcatcher. The **sweet cistern** is the blue-domed house over the market's pool of drinking water. The **salt hill** is the harvest
  heaped 27 m high, with ladders and shoots; the **great salt store** the stepped white building it is carried to. A **water tile** is
  the blue jug by a door: that home's share of sweet water. Blue means sweet water and nothing else here.

**Cap landing** (the town in the caps' landing quarter), its **great caps**, **Stem Street**, the **Ring**, the **Crawl**, **stem's yard**, **landing** and **gallery**
: The 43-building quarter on a ground of its own (`City/Villages/CapLanding`, ground key `cap-landing`;
  `docs/design/studies/city-from-ground/quarters/cap/`). A **great cap** is a giant mushroom named in the plan, houses round its
  stem. **Stem Street** climbs from the quay to the **Ring**, the road round the queen cap; the **Crawl** is the narrow lane
  through the root huts. A **stem's yard** is the ground and lane round one stem that its houses face. A stem's **landing** is the
  shelf the bridges come to; the **gallery** is the high one under the queen cap's gills.
**Ember pot**, the **own thing**, the **count** (the cap landing's rooms)
: An **ember pot** is a closed tuff pot of coals a home with no flue cooks on. The **own thing** is the one thing in a home that no other
  home has. The **count** is the ring of small stones round the pool in the queen cap's hall, a stone for each ring of caps ever found.

**Drip well**, **water pipe**, **spawn bed**, **boat slip**, **hill gate**, **lookout** (the cap landing as a town, 58 buildings)
: A **drip well** is a tuff bowl under a rope of moss hung from a giant cap, which fills it. The **water pipe** is split stems on
  stalks from the spring to two wells. A **spawn bed** is a garden row where small caps are grown. At the **boat slip** a great cap is
  carved into a hull. The **hill gate** is the one gap in the row of standing stones. The **lookout** is the shelf on the east gate cap.

**Hulk landing** (the city of lashed hulks' landing quarter), its **Hawser Street**, **Ring**, **Squeeze**, **Pump Lane**, **High Planks**, **brow**, **Forefoot**, **fire float**, **mark sail** and **lookout**
: The 44-hull quarter on a water of its own (`City/Villages/HulkLanding`, ground key `hulk-landing`;
  `docs/design/studies/city-from-ground/quarters/hulks/`). **Hawser Street** runs from the quay between the ships' sides to the **Forefoot**,
  the raft under the flagship's bow, and the **Ring** round her. The **Squeeze** is the narrow lane between two hulls, **Pump Lane** the low
  one along the half-sunk hulls. The **High Planks** go from deck to deck over the streets. A **brow** is the short plank from a street
  to a hull's door. The **fire float** carries the tar boiler and the smokehouse and can be cut loose. The **mark sail** is the flagship's patched
  topsail with the city's mark; her **lookout** is the maintop, up the stair round the mast.

**Scuttlebutt**, **grass ship**, **captains' green**, **net green**, **Windward Walk**, **lifting plank**
: What the hulk landing has as a town (`City/HulkLandingTown`): a tun of rain under a funnel of sail with its dipper and bench, where water and talk are
  had; the children's three greens (a hulk filled with earth; a boat full of water for toy boats; nets slung over the water); the walk joining the
  rows' west ends; the plank to the island that can be raised.

**Giant landing** (the city on the giant's back's landing quarter), its **Pontoon**, **Palm**, **Arm**, **girths**, **ledges**, **Fold**, **Lap**, **Brow Climb** and **Watch**
: The 39-building quarter on a ground of its own (`City/Villages/GiantLanding`, ground key `giant-landing`;
  `docs/design/studies/city-from-ground/quarters/giant/`). The **Arm** is the street up the giant's arm from the **Palm**, the open place on its
  hand; a **girth** here is two great ropes with the street a ladder of poles between; a **ledge** runs along the flank from girth to girth; the
  **Fold** is the lane down in a wrinkle of the neck; the **Lap** is the families' green; the **Watch** is the walk along the brow over the eye.

**Skin line**, **rain scale**, **rope walk**, **stile**, **Last Knot**, **Shoulder**, **Drum**, **breath stone** (the giant landing as a town)
: The **skin line** is an endless rope on tall poles down which full water skins slide from the blowhole to the Fold, the Arm and the Palm. A
  **rain scale** is a shed scale hung hollow side up to catch rain. The **rope walk** is where the great ropes are laid. A **stile** here is two
  posts a body's width apart, at each end of the Fold. The **Last Knot** is the gate where the Spine Walk ends and the bare back begins. The
  **Shoulder** and the **Drum** are two squares. The **breath stone** hangs in the hall over a ring of pearls and shows each breath.

**Breath**, **spout** and **stir** (the giant's)
: A **breath** lifts the back and lets it down, 26 s. The **spout** is water thrown from the blowhole every 14th breath, its sign a breath drawn deeper and
  held. A **stir** is a jolt, which rings the shell bell in every home; a breath does not.

**Dulse red**
: The red the riders dye from red weed for their knots, banners and lashings (proposed).

**Rookery landing** (the cliff city's landing quarter), its **shelf**, **Landing Street**, the **Gut**, **Low** and **High Gallery**, the **rib**, **Nest Stair**, **Hath Ledge**, **Count Stair** and **lookout**, **weighing ground**, **rain basin** and **rope green**
: The 38-building quarter on a cliff of its own (`City/Villages/RookeryLanding`, ground key `rookery-landing`;
  `docs/design/studies/city-from-ground/quarters/rookery/`). The **shelf** is the flat ground at the cliff's foot; **Landing Street** crosses it from the
  quay to the egg market; the **Gut** is the narrow lane between the foot houses and the huts. The **rib** is the bare spur the zigzag stair climbs, past the
  two galleries, to **Hath Ledge** and the hall; the **Nest Stair** is the western way up; the **Count Stair** goes on to the **lookout**, where the dusk flight is
  counted. A **drawn face** is a cliff's rock drawn over its height map from the same shape.

**Thinned** and **far block** (a town's)
: A thing made of the building kit's parts drawn with fewer triangles by one rule for all (`KitThin`), as far as a player at that distance would
  not see it; a town's far block is the whole of it thinned to one mesh for the open sea (`TownLight`).

**Painted look** and **footing** (the building kit's)
: A look whose skin says where on a painting each of its corners lies, so one closed skin shows a ship's planks, a cask's staves or a
  rope's strands (`KitPaintings`); past its own distance it is laid in the painting's mean colour. A town's paintings lie on one sheet
  (`KitSheet`), one picture for the whole town. A town's footing is what feet and hands meet of it: its shapes thinned as one stuff, its
  hand rails an upright face that stops a body (`TownFooting`).

**Grown skin** and **canopy** (a building kit recipe's)
: A soft shape no box or post can say (a cap, its gills, a stem, a carved round wall), laid as sheets with smooth normals
  (`KitGrown`). A **canopy** is how far a broad cap reaches, for the shade under it.

**Stilt town** (the stilt quarter made to work as a town), its **rain house** and **rain cups**, **wash stage**, **Shell Green**, **Duck Pool**, **minders' seat**, **Rain Cross** and **Kettle Cross**, **the watch**, **marks** and **sea marks**, **long house**, **key map**, **flow**
: The same quarter with what a town needs (`docs/design/studies/city-from-ground/quarters/stilt/town/`). A **rain cup** is a nipa roof
  turned over to run the rain into a cask; the **rain house** is the great one. The **Shell Green** is a heap of shell above the tide, the
  **Duck Pool** a staked pen to swim in, both the children's; a **minders' seat** is the roofed bench facing them. The two **crosses** are
  widened crossings with a name. **The watch** is the hut on tall legs with the bell and the beacon. The **marks** are striped posts where the town
  ends, the **sea marks** the two at the way in. A **long house** is three households under three gables. A town's **key map** is its plan in flat
  colours, its **flow** the same with each way as wide as it is walked (`StiltTown`, `tools/measure/city/town_sheets.py`).
**Landing quarter** (the bone city's), its **Old One**, **Throat**, **sea gate**, **skull**, **ear seat**, **leaning house**, **burrow**, **round hut**, **vault**, **Needle**
: The first quarter of the bone city a sailor meets, made on its own ground (`City/Quarters/BoneLanding`, key `bone-landing`,
  its ground `bone-bay`; `docs/design/studies/city-from-ground/quarters/bone/`). The **Old One** is a whale who died on his back:
  his backbone is the main street and the stair up the hill, his ribs stand along both, and his **skull** at the top is walked through, a
  fire in it and a lamp in each eye. The **Throat** is his backbone's stretch from the market past the well. The **sea gate** is two
  jawbones standing in the water, sailed between. The **ear seat** is a whale's ear bone at the rib hall's far end, where one person at a
  time listens for the ghost whale. A **leaning house** has two floors, the upper leaning over the lane; a **burrow** is a low one half dug
  in under turf; a **round hut** is ribs leaning together under heaped kelp; a **vault** is walled in whole vertebrae. The **Needle** is
  the narrowest of the lanes.

**Fjord town** (the fjord ground's town plan), its **holm**, **wharf**, **store rows** and **passages**, **fire house**, **loft**, **back street**, **potato terraces**, **cotter**, **farm yard**, **picket** and **round-pole fences**, **stile** and **steps through a wall**
: The town of about 480 people on the fjord ground's delta beside the fishing village (C152, `City/Villages/FjordTown`,
  drawn with the village as ground key `fjord-town`; `docs/design/studies/city-from-ground/towns/fjord/`). The **holm**
  is the strip of higher ground between the river and its silted old channel (the **swale**); the **wharf** is the timber
  quay along the river's bank on it; a **store row** (Bergen's *gård*) is a pair of tall stores standing gable to the
  quay with a **passage** between them running inland, the row's merchant's house and its hands' lodging behind; a
  **fire house** is the row's kitchen kept apart from the stores. A **loft** is a household's store on posts behind its
  house. The **back street** runs behind the street's west lots with the poorer cottages. **Potato terraces** are
  narrow treads stepped up the scree on dry-stone retaining walls; a **cotter** is a smallholder living on another's
  land, here up the scree on a cut ledge. A **farm yard** (*tun*) holds a farmhouse, loft, barn, byre and cotter's
  cottage. A **picket fence** is of upright pales; a **round-pole fence** (*skigard*) of split poles laid slanting
  between pairs of uprights; a **stile** is a way over a field wall for a person, not a beast; **steps through a wall**
  are flags built into a retaining wall. A way crosses a wall or fence only at a gap, gate, stile or steps
  (RULINGS 2026-12-10).
**Grain** and **stuff** (the building kit's)
: A **stuff** is what a plain look is made of as an eye sees it close to (timber, flint, plaster, straw); its **grain** is that stuff's painting, laid on the
  finished shapes by the metre, along a board, down a roof, from a flame's foot to its tip (`KitGrain`, `GrainPaint`).

**Sheet joints**, **water streaks**, the **water's mark** and a **wind-cut mat** (a biome test ground's)
: How a bare rock face is drawn on a test ground (C143's overnight rounds, `TestGroundSurface.hlsl`, `TestGrounds.FaceShade`).
  Granite (the fjord's and the mountain's walls, `ITestGround.Granite`) splits in **sheet joints**, cracks curving along
  the face a few metres apart, with a few cross joints down it; sediment lies in level beds. **Water streaks** are the dark
  stripes running down a face where water seeps. A face is darker toward its foot, and the **water's mark** is the dark
  band of a sea wall's first metres over the water. A **wind-cut mat** is a low shrub the wind keeps flat (the
  krummholz, the juniper), rising toward its lee end, all turned the one way.

**Cliff relief**, **bed**, **joint**, **cleft**, **ledge**, **flow top** and **fallen block** (C171)
: A cliff's **relief** is how far its face lies in and out of the height map's face, a few metres either way, cut into
  the rock rather than painted on it. Sediment lies in level **beds** a metre or two thick; upright
  **joints** (cracks) break a run of beds into blocks, and granite's sheet joints curve across its face. A **cleft** is
  a deep upright slot cut a few metres back into the face, in shade; a **ledge** is a hard bed standing out of it, its
  top lit. Basalt stands in columns, each flow of them ending at a **flow top**, a set-back band of broken rock. A
  **fallen block** lies at the cliff's foot, as large as the joints it came away from.

**Lava flow**, its **red soil**, **columns**, **mass** and **rubble**; a **step**, a **grass bank** and a **thread** (the Evening Door, #1660)
: The Evening Door is **lava flows** laid one on the other, 15 to 40 m thick, all dipping gently one way (`LavaFlows`). From below, a flow is a thin **red
  soil** it baked, straight **columns**, a **mass** of small crooked ones and a rubbly top, its **rubble**. The soil weathers back, so the next flow stands
  behind a ledge: the wall climbs in **steps**, one a flow, each with a **grass bank** against the foot of the next. A **thread** is a thin fall of water
  that comes out at a red soil and falls from step to step; it is not the great fall. In a wind it is a **blown fall** (`BlownFalls`): torn to spray before it
  reaches the sea.

**White birds** (of a cliff), **great block**, **spray haze** and **wind-clipped** (what tells how high the Evening Door is, #1660)
: The **white birds** (`CliffBirds`) are the hundreds that sit on its ledges and turn before its face, at a bird's true size, fewer the higher; they are no
  colony of the game's fishing birds and nobody hunts them. A **great block** is one of the few old fallen stones, as large as a house, that stand in the
  shallows at its foot with the sea breaking round them (`RockShoals`). The **spray haze** is the pale air that lies on the lowest thirty metres of the rock seen
  from far. **Wind-clipped** trees (`WindClipped`) are the small ones of a high crest, a quarter of their height by 130 m.

**Cliff in layers**, its **layer**, **soft foot**, **joint**, and a rock's **page** (every other high island, #1660)
: A cliff built as its rock was laid (`StoneLayers`): **layers** one on the other, all dipping gently one way, each standing on a **soft foot** that has weathered
  back under it, the stone over it parted by **joints** into columns, blocks, plates or **buttresses** (joints that run down through every layer; a joint the sea has opened is a **cleft**, a wide one a **geo**). A rock's **page** (`LayerPage`) is its few numbers: how thick, how they dip,
  how each breaks, how far it stands back, what grows on a step, where water runs. There are three: *basalt flows*, *chalk with flint lines*, *sandstone ledges*.

**Old scar**, **fresh scar**, **bare heap**, **stretch** and **facet** (of the broken cliffs, #1661)
: Where rock once broke from a cliff is a scar. An **old scar** is centuries old: dark as the face round it, lichen on it, grass and small bushes on its
  steps, green over the heap below. A **fresh scar** (`FreshScar`), one in thirty **stretches** of cliff some 40 m long (one in fourteen at the Evening
  Door), is pale and sharp, dust on its ledges, its **bare heap** grey below it and blocks flung out over the beach. It is the sign of a danger (D2): more
  comes down from it, so do not stand or anchor under it. A **facet** is the flat face one block left in it.

**The deep**, its **currents** (the **Fall**, the **Lamps**, the **Breath**), **bell of air**, **ember lamp** and **deep street** (brief 316, proposed)
: The city under the sea on a reef's edge. A **current** is a street one is carried along; the Fall goes over the edge and down, the Lamps along the **deep street** at 45 m, the
  Breath up through the grotto's roof. A **bell of air** is a hollow under an overhang filled with air, with a bench for guests. An **ember lamp** is a slow animal that glows orange, the
  only warm light there.

**Broken cliffs**, **wall**, **fan** and **kept round** (#1660)
: Steep ground drawn as rock that has fallen for centuries (`BrokenCliffs`, off by default). A **wall** is a piece of such a
  face, 64 m square, made beforehand by the falling itself, twelve a rock. A **fan** is the talus as laid by rule at a
  broken cliff's foot. A **kept round** is a circle of ground that must stay as it is: under a tree, a way, a site. A **drum** is
  one length of a basalt column, whole or gone; a **shell** is one sheet of granite, peeling parallel to the face.
  A stone's **hold** is the faces it truly shares with rock that stands; past what its hold can carry it breaks and falls.

**Notch**, **talus**, **wave-cut platform**, **dyke**, **colonnade**, **entablature** and **the recess behind the fall** (C184)
: A **notch** is the hollow the sea cuts along a cliff's foot a little above the still water, the rock over it hanging
  until it falls. **Talus** is the heap of broken rock at a cliff's foot, at its angle of rest; the bigger pieces are
  fallen blocks. The **wave-cut platform** is the flat rock the sea leaves at about low water as the face goes back. A
  **dyke** is an upright wall of harder rock through the beds, left standing as an arch or a stack. A **colonnade** is a
  lava flow's lower part of thick upright columns, an **entablature** its upper part of thin crooked ones. **The recess
  behind the fall** is the hollow worn into soft beds under a fall's hard cap, deep enough to walk behind the water
  (`ForestCliffs`, `docs/design/studies/cliffs.md`).

**The sea's reach**, **embankment**, **boardwalk** and **mooring**
: How high the sea runs up a great city's shore (C41, `CityShore`): the game has no tide, so it is the surf's highest
  run-up, 1.2 m (0.4 of a 4 m sea), less only inside a reef away from the channel the city dredged through it. No street,
  market or door of a city lies under it and 0.3 m (its **line**). A street the plan lays by the water under the line is
  raised to the quay's height (1.5 m over the sea), ramped at its street's grade: an **embankment** of heaped earth with
  a sloping bank to the sea, a stretch of **quay** where a boat floats alongside (walled, with a **mooring** every 12 m
  where the water is 1.2 m deep or more), or, where nothing may be heaped (the giant's back) and over the stilt city's
  mud, a **boardwalk** on posts. `CityPlan.waterfront`, each a `CityEdge`. Not a hull's **berth**.

**Landward edge**, **city wall**, **bank and ditch**, **city gate**, **coastal tower**, **cliff-top tower**, **turret**, **outlying houses**, **suburb** and **land gate**
: The line round a great city's built ground on its land side, from shore to shore (C52, the owner: "walls that can go
  around the land part of the city ... we don't want walls at the waterfront"): laid after the plan's houses, greens and
  streets, a few metres clear of them inside and out, moved out to a ridge's crest or a cliff within 20 m, never within
  10 m of the sea's reach, a lake or a stream, and only where the land goes on beyond it. What stands on it is its kind's:
  the bone city's **city wall** (its rib wall), the chalk city's **bank and ditch**; the other kinds open until the owner
  rules. A **city gate** stands where a road leaves through it (the bone city's great jaw gate); a short street that ends
  just outside is taken inside instead. A town, a city of under 60 homes and one whose built ground meets the water all
  round has none. Since C55 each end toward the sea is carried down to the high-water line and ends in a **coastal
  tower** standing at the water (the owner: "run to the water and end in a coastal tower"): the bone city's a drum of
  great vertebrae with a look-out's platform under a crown of jaws, the chalk city's a round flint tower (proposed); an
  end at an inland cliff, a high sea cliff or a stream has none. Since C56 the line keeps to the **main built ground**
  (what stays of it when every part under 60 m across is taken off, its gaps of up to 10 m closed): houses more than 20
  m beyond it that the wall would wrap, half of them or more within its reach, are **outlying houses** and stand outside,
  the wall crossing their road at a gate; a city with no gate on its land side gets a **land gate** with a lane from a
  street inside out to the island's paths; with several runs only the two outermost ends toward the sea have a coastal
  tower. Since C58 (the owner: "carry it to the water", "small turrets") an end stopped by outlying houses is carried on
  beside them to the water, crossing their road at a gate, so a walled city has a coastal tower at both flanks where
  there is shore to reach; and an inner end at the water (between the two towers) ends in a **turret**, a short plain
  tower about half the coastal tower's height with no look-out (the bone city's a drum of great vertebrae capped with a
  shoulder blade and a broken coping; the chalk city's a flint drum, proposed). Since C60 (the owner: "a tower on the
  cliff top") an end left at the foot of a cliff whose top runs out to a sea cliff over 8 m has a **cliff-top tower**:
  the full coastal tower standing on that top a few metres back from the edge, over the sea, the cliff standing for the
  wall between it and the end (`CityWallTower.cliffTop`). Since C99 (the user: Mawas's west row "STAYS OUTSIDE the wall
  as a suburb and keeps its play green") a **suburb** is a group of four homes or more the wall leaves outside, apart from
  its line: it counts as outlying, its homes stay where they were laid and its green is kept (`CityWalls.Suburbs`). `CityPlan.wall` (`CityWall`: its
  `runs`, `bounds`, `gates`, `piers`, `towers`, `turrets`, `outside`, `seaEnds`, `landGate`, `backIn`), `CityWalls`. Not the waterfront's **embankment** (above), nor a building's wall.

**Workshop** and **workshop row**
: A building where a trade is worked, open to the street under a deep awning, a bench at its front (C37, the building
  type `workshop` in every theme, `BuildingType.workshop`, its city's own recipe in `KitWorkshop`): laid in rows of two
  on free frontage among the houses where the nearest workplace is farthest (`CityLayouts.Workshops`), one for every
  eight houses wanted, so few work at their own door. People call them "the workshops".

**Name sign** (a street's)
: A street's name written on a sign at both its ends (C30, C37): only on a main or side street (a major or minor
  road, `CityLayouts.Signed`); a lane keeps its name, said in directions, but carries no sign.

**Kit recipe**
: A built thing as a list of the building kit's parts with their places, sizes and looks in its plot's frame (C31,
  `KitRecipe`), plain numbers Unity's kit draws. The new shared parts beside the old: a wall of coursed blocks, a flat
  roof with a parapet, a pitched roof of shingles, an arch, a stair, a bridge's span, a tower with slats or a cap, a
  screen of panes.

**Boat hook**
: A pole with an iron hook at its tip, a loose thing for one hand (B294, D24); a spare oar is held the same way. One of
  each lies on the village's dock head. Held, it reaches out along the look from the hip: its tip pressed on a boat
  pushes her off (at most 300 N, and as much back on whoever holds it), with no button; swung or flicked hard at a body
  it strikes, and a blow of 40 J or more knocks a sailor down, a slow touch harming nothing (`Land/Poles`,
  `Boats/PolesHeld`, the core's `HeldPole`).

**Boat speed table** (polar)
: How fast a boat goes at each angle to the wind, with how far it tilts and
  drifts sideways. `tools/measure/boats/polar.mjs` measures it.

**Boat stats**
: What a boat is made as: hull shape, weight, keel, oars, rudder and sail
  (`BoatDesign`, D4). It handles the way its stats make it, not by tuned
  numbers.

**Boat's parts** (in code)
: What a boat in play is put together from (R28), each a class of its own the code names: the hull **afloat**
  (its body, rest, mooring and the ground), the **lashing**, the **rig** (mast, sails, pennant), the **rowing** (the
  oars), the **helm** (the crew's orders), the **sharing** (between machines), the **look** and the **gear** (what
  hands take hold of). The map: `unity/Assets/Boat/Scripts/Boats/CLAUDE.md`, "The parts".

**Breaking wave**
: A wave that rises and crashes as the sea comes in over a shore; the bigger
  the sea, the further out they break and the bigger they are. Along every
  shore, smaller on the side of an island facing away from the waves and
  behind a reef; a boat or a swimmer in them rides them, and the broken
  water runs in and up the sand (B06). In a lagoon they are a fifth as high
  as outside, as the reef breaks the open sea's waves (B53).

**Breaking crest** (white water)
: A wave's top tumbling over out at sea, where the foam is laid (B286, `Breakers`): the harder it blows the more of
  the sea breaks. Near a boat's gunwale or an open port on the side the sea comes from it pours in, and its water
  surges along with it and can knock a small boat down. The foam you see is exactly the water that can come aboard.
  Not the **breaking wave** on a shore.

**Cabin**
: The room under the ship's fore deck (D21): beds and portholes.

**Calm** (glassy calm)
: Now and then the wind dies away over a region about 6 to 9 km across and
  the sea goes still: the sail hangs, with no wind on it at all, and the
  pennant droops; a crew rows or waits (B59, B87, `Calm`).
  About once every two days at a place (`calmDays`), for 4 to 8 minutes
  (from half of `calmMost` to all of it), as often in the home waters as anywhere; never
  with a storm overhead or a storm's signs showing, nor where the fronts'
  own wind is fresh (over wind level 2). Its signs, from 4 minutes before
  (`calmSignMinutes`): the wind easing step by step (three steps a minute
  or so apart); after it the wind comes back
  as a gust, half as strong again for a moment. Not the **home waters'**
  calm (no storms there), nor wind level 0. The starting wind still wins on
  the first trip. On the water (B65): the small waves and the foam die away,
  smooth in oily patches first, until the sea is glass with only the swell
  moving under it, the sky, the clouds and an island standing in it; the
  calm spreads from upwind, and the wind comes back as a band of dark
  ruffled water from upwind that reaches you as the wind does.

**Cay**
: A low bank of sand on a wide, shallow reef: a few palms and shallow water
  a long way out. One of the four kinds of island (D13).

**Carved tallies** (a tally)
: The game's cards (D40): 52 slats of bone and wood, four suits by a carved sign and its dye (fish, shell, bird,
  star) and thirteen ranks, 1 to 13, by notches cut along the edge in fives, as a tally is kept; read without
  words. Played at a game board: Casino and Goofspiel (`Scripts/Games/Cards.cs`). Not the chart, nor a sea chart.

**Cave**: **door**, **way in**, **chamber**
: A hollow in a hill, planned as **chambers** joined by ways (#211, `CavePlan`): its **door** is where it opens on the
  hillside, the **way in** the passage behind the door, bent so that past the bend only a flame shows the walls. Two metres
  of rock or more lie over all of it but the door. The home island's is by the pool under the falls (`HomeCave`).

**Passage net**: **passage**, **hall**, **hold**, **draught**
: A cave as many ways joined (`PassageNet`, brief 314): each **passage** of a kind water makes (tube, canyon, keyhole, crawl, squeeze, rift, shaft),
  **halls** where they meet, a **hold** a line the hands can climb by, the **draught** the air that leans a flame on the way that goes through.

**Black river**: **arm**, **landing**, **horn**, **ember**
: The way into the mountain on the raft (`BlackRiver`, brief 333): an **arm** a stretch of it with one water in it, a **landing** a shore one can step on to, a **horn** the rock there that takes a rope, the **ember** the pot on
  deck the lamp is lit from again.

**Cave mouth**: **cut**, **collar**, **throat**
: Where a cave meets the ground with no gap (D29): the **cut** is the whole cells of the ground's grid taken out,
  the **collar** the one loop of the grid's own corners round the cut, at the ground's heights, and the **throat**
  the ring inside the hill each collar corner is joined to. The cave's rooms hang from the throat.

**Counted** (a chance, in the chemistry rules)
: How the chemistry rules answer "might it happen" with no roll (D41, the 5e game's D23): each chance adds up, place by
  place, until it happens, so dry grass beside a fire catches after a set number of ticks, the same every time, its
  place alone making the front ragged. A choice between places is dealt round by the world's seed. Not a **chance
  moment**.

**Chafed line** (a sheet **frayed**, **parted**, **knotted**)
: A sheet worn where it rubs, hauled hard (D23, B291, B512): worn through it shows **frayed** strands (the sign); frayed
  and loaded hard a strand springs loose while its **chance moment** waits, and it may **part**, its sail flogging and
  driving nothing until a hand **knots** it (a little shorter); a new line at the village is whole. Eased, it never
  parts.

**Chance moment**
: One of the few things left to chance (D23): it shows that it may happen while
  it is undecided (St Elmo's fire on the mastheads before lightning, a fraying
  line before it parts), then shows what happened. Rare: about one in ten
  minutes of play.

**Channel** (of updates)
: Which builds a player's copy takes (T87, D39): **stable**, the releases, or **nightly**, each night's build that
  passed its checks. Chosen in `updates.txt` beside the game.

**Charm shelf** (a board with pegs)
: A board on two legs with a peg for each charm there is and the charm's **symbol** above its peg, painted shapes
  that read from a few metres (X22; the user, 2026-11-30: "You pull something off it and you get a copy of the charm"):
  looked at within reach, a free hand closing on a peg takes its own copy and the peg keeps its own, so every player
  can hold one. Four pegs: the meteor's, the big wave's, the lightning strike's and the iceberg's, each giving its
  charm. One stands at home by the village's dock's foot and one in the ship's cabin; none on the raft or
  the canoe. A charm let go fades after a while, or sinks in the sea: the shelf has more.

**Chemistry rules** (the spell chemistry's), **chemistry cell** and **material kind**
: The game's one set of rules for what fire, water, heat and the rest do to things (D41): the 5e game's spell
  chemistry, taken as a **piece** (`packages/com.anweather.chemistry-core`) with its rules in
  `unity/Assets/StreamingAssets/Chemistry`. They run on **chemistry cells**, squares of ground 1.5 m across in chunks
  of 64 by 64, stepped six **ticks** a second; a chemistry cell is neither a weather cell nor a patch. A **material
  kind** is one row of the rules' materials (raw land wood, a boat's seasoned plank, tarred plank, hut thatch beside the
  5e thatch roof): where two things burn differently, they are two kinds, not one rule bent. Every chance in them is **counted**.
  Only the chunks near a player are stepped: a chunk **wakes** within a reach of a player and is **kept** awake out to a
  wider one, then sleeps, and a fire in it freezes until someone comes back (on the valley isle, 4 and 6 chunks, I26a).

**Chart**
: A map the players make. It is a thing to carry: it can be copied, given
  away, and be wrong. The **true chart** is the world as it really is.
  The crew's chart (H10, `Chart`) draws itself as the crew finds things: one a crew, the same for every player. How
  well a side of an island is charted: **glimpsed** (from the deck, far off), **seen aloft** (from the crow's nest or
  a hilltop, or close by), **landed**, **walked**; the sea is known where it was **sailed over**. It is drawn in ink on
  **bark cloth**, a wide sheet 4 by 3, the unknown left bare with a soft **fog** at the edge of what is known. A place's
  **name is learned** (H12) when heard from a person, read on a sign, or its settlement visited; an island seen from
  afar, or landed on with nobody to name it, is drawn nameless.

**Track** (on the chart)
: The red line of the way a boat has sailed with someone aboard (#1665, `ChartTrack`): one a boat, told apart by her
  stroke and her small picture at its end; one who is aboard no boat leaves footprints of their own. A **leg** is a
  stretch of it drawn without lifting the pen. The arrow at an end is the way of whoever holds the chart. Not a storm track.

**Last sure place**, and a **company** (on the chart)
: With `-no-arrow-at-sea` (#1670, `ChartCrew`): the players near each other are a company, and it is **sure** of its place
  while one of them sees land the chart knows, or stands ashore. Else the chart keeps its last sure place, small and
  pale, with the hour and the heading, and what they sail and see is **held back** until they are sure again. The loop
  drawn round the island that told them is the **known-again loop**. Not a goods-carrying company.

**Chart's span** and its **redrawing**
: How much of the world the chart's cloth shows (H10, H12, `ChartSpan`): a whole number of **steps** across, each twice
  the last, the first a few of the home island's lengths. When what is known outgrows the cloth it is **redrawn**: each
  redraw doubles the distance the sheet covers, everything known drawn half as large, never larger again; a rare
  event. Once the crew has **sailed round** the world, the span is the world's width and the cloth's edges **join**.

**Chart holder**
: In a paper prototype, the player who keeps the true chart and the forecast behind a screen, moves the true boat token,
  and says what the crew sees when the rules say it is seen (P2). Everything the chart holder knows is written down
  before play and never changed during it (D2).

**Knotted cord** (on the chart)
: The chart's scale (H12): a cord drawn along the sheet's southern edge, a knot each **day's sail** (the distance the
  crew's slowest boat makes in one of the world's own 20-minute days at its fair-weather pace, as the economy reckons
  it: a raft's day is about 2 km), every fifth knot larger; tied again at each redraw. Not the asker's token, also a
  knotted cord (**Ask token**).

**City look**
: A building kit look named for one entry of a great city's own biome (C31, `CityLook`): a stone, a plant, a ground
  or a good (flint, chalk, oak, straw; ropy lava, pumice, ohia; bone, baleen, kelp), painted as one of the kit's
  looks and coloured with that entry's own colour. A city builds from its own city looks and the kit's few shared
  ones; the city of lashed **hulks** from the kit's own planks, tar, rope and sail.

**Hulk**
: A wrecked hull cut down, patched and roofed as a house, a shop or a market in the city of lashed hulks (C31): a real
  hull's shape (the ship's, the longship's, the motor canoe's), riding as one body at its waterline; the planks between
  hulks are hinged at one end and rest free on the other.

**Closed economy**
: Every coin in the world is counted and only ever moved, never made or destroyed (K22, the user 2026-11-24): it is in
  a settlement's chest, a trader's strongbox, a crew's purse or strongbox, or lying where it fell (a wreck, a beach).
  Asks are paid from the giver's chest, so a broke settlement pays what it can.

**Clouds**
: Each cloud appears where the weather puts it and warns of what comes next
  (D11). Heaped clouds (**cumulus**) are small in fair weather and grow into
  **towers** kilometres tall as the weather builds; a tower that becomes a
  storm is a **cumulonimbus**, with a flat **anvil** on top. A **deck** is a
  sheet of small cells with blue between; **stratus** is a plain low grey
  sheet (**fog** when it touches the sea) and **nimbostratus** a thick dark
  one that rains. High up: **altocumulus** (small puffs), a **veil** that
  dims the sun (grey **altostratus**, or milky **cirrostratus** with a halo),
  **cirrus** (thin streaks) and **cirrocumulus** (fine ripples).
  At a low sun the clouds' shadows in the air show as **rays** (crepuscular
  rays), fanning from the sun and meeting again at the point opposite it.

**Cloud belt**
: The flat sheet of cloud that lies against the flanks of a mountain higher than the clouds' floor (1,500 m; `MountainCloud`), many times wider than it is thick and torn away behind it, so the top stands over it. Not a **cloud cap**, which lies on a top.

**Cloud cap**
: The cloud that lies over the forest island's peak and streams off downwind (B148, `ForestCap`, drawn by `ForestBeacon`): damp air carried over its ridge rises and heaps there while other clouds drift by, so it marks the island when the island itself is lost in haze or under the horizon. None in dry air, none under a storm's own cloud; when it is thick, rain hangs on the island's weather side under it.

**Clue** (proposed, P9, #1125)
: A thing found at an island's site that points to something real on another island (a carving's twin, where a
  hermit's boat came from), so a crew has a reason of its own to choose its next crossing. Every clue leads to
  something that is there (D2). Not the pole star's **pointers**, and not a **verse** of the song.

**Coastal ground** (a biome test ground), **wave-cut platform**, **tide pool**, **geo**, **sea stack**, **strandline**, **foredune**, **dune slack**, **marram**
: The island coast's test ground (C143's biome grounds, `CoastalGround`): a cove 400 m square between two rocky
  headlands, made by hand and a fixed hash, never a seed. A headland's **sea cliffs** stand where the sea reaches their
  foot; where sand or land lies there they are old cliffs, grassed and scree-covered. At their foot the sea has cut a
  **wave-cut platform**: a shelf of bare rock about the water level, wet and weedy low down, cut by surge channels along
  its joints, holding **tide pools** (water held in hollows of the rock above the sea's level). A **geo** is a narrow
  inlet the sea has cut into a cliff along a joint; a **sea stack** a pillar of the headland left standing on the
  platform. The beach's **berm** is the top of the swash, its **strandline** the broken line of wrack and driftwood the
  last high water left there; behind it the **foredune**, the first ridge of blown sand, held by **marram** (a tall,
  stiff grass that grows up through the sand), then older dunes under **dune grass** (the sand fixed, a thin sward),
  with a damp **dune slack** between them where rushes grow. A stretch of **shingle** (rounded pebbles) lies at the
  stream's mouth and against the east headland. Its quarter's site is the flat behind the dunes, by the stream.

**Colony**
: The birds of one kind that spend the night on one island. They leave after
  dawn, fish by day and are home by dusk (D14).

**Command-line switch**
: A word given to the game when it starts (`-fish-flick`, `-bench <file>`, `-no-cities`) that turns something on or off
  or hands it a value: for a tool, a measurer, a run of two players or an experiment, never for a player (R43,
  `World/CommandLine.cs`). Each is named once in that file's table with the module that owns it, what holds when it is not
  given, and the issue of the experiment it came from, so one whose experiment has concluded shows; the game reads the
  command line nowhere else (the lint's `switch` rule). Not the world's own **switches**, the gong, the storm shrine and the
  calm stone.

**Cost trailers** (a commit's cost)
: The lines under a commit's message that say what the agent work behind it cost (T103, `tools/telemetry/commit-cost.mjs`):
  `Host-Time`, `Host-Tokens`, `Host-Checks`, `Host-Merging` and the rest, or `Host-Cost: not had (why)`. Cost is counted
  in **input-token equivalents** (ite): new input + 1.25 x cache write + 0.1 x cache read + 5 x output.

**Core** (the .NET build)
: The game's code that needs no engine (the weather, the storms, the sea's
  waves, the pace, the islands' plan), built and tested with .NET alone from
  the same files in `core/` (T08), so a machine with no Unity can work on it.
  The open Editor still checks it before a merge.

**Coin**: **bronze**, **silver**, **gold**
: The money (D25): metal coins minted by the great cities, ten bronze to a silver and ten silver to a gold; every
  sum is counted in bronze. Kept in a **purse**, the **strongbox** or the **crew's chest** (see **Hoard**).

**Crew** and **jobs**
: The players on one boat. Each one's job is what their hands are holding:
  steering, bailing, watching, reefing the sail, patching, checking the
  lashings (D7). A villager's job is what they do while the crew is away
  (weaving, tapping resin, smoking fish); players set jobs and priorities,
  not step-by-step tasks (D6).

**Crossing**
: A voyage from one island to another, usually several days of game time. In a great city, a **street crossing** is where
  one street crosses another (C84): the plan cuts the lesser street in two there, each half ending on the other's edge.

**Cross-fade** (a stand-in's)
: How one **stand-in** level gives way to the next within a shown island with no **pop** (D53): both drawn for about
  half a second, the new one dithered in as the old is dithered out (Unity's `LODGroup` cross-fade). Across an
  island's **hand-over** the far shape fades by its alpha instead (F40).

**Crossing sea**
: Two seas running across each other, from a wind that has turned or from
  two distant storms: lumpy, pointed waves. It is the warning sign of a
  rogue wave (D12).

**Current** (a sea current; in play since #783)
: Water moving through the sea, carrying a boat whatever the wind (W15). A **stream** runs down the middle of each
  **wind belt** with its wind, so the streams of two belts side by side run opposite ways; a **channel current** runs
  through the gap between two islands whose shores lie close, the way the nearer stream runs, faster the narrower the
  gap. Fixed by the seed and the islands' places. Read at its edge by a line of foam, a change of the water's colour,
  and kelp and birds gathered along it. Not the **tide**.

**Crow's nest**
: The small platform high on the ship's middle mast, over her topsail, reached by the rope ladders (D21, #1711). The highest eye on a boat: it looks over
  every sail, so whoever is **aloft** sees a reef sooner than the one at the wheel, and calls it down.

**Development line** (`develop`), **release line** (`main`) and a **work branch**
: The repository's branches by git flow (D54, T137, `tools/lib/branches.mjs`). The **development line**, `develop`, is
  where every task's work comes back by a merge; the **release line**, `main`, holds only releases, each tagged
  `vX.Y.Z-alpha`, moved only by the user. A **work branch** is cut for one piece of work: a **feature branch**
  (`feature/<id>-<name>`, from `develop`), a **bugfix branch** (`bugfix/<id>-<name>`, from `develop`, for a fault someone
  found: the task's name ends "(found by ...)"), a **chore branch** (`chore/<id>-<name>`, from `develop`, for work that
  adds no capability: the task's issue is labelled `kind:chore`, T142), a **hotfix branch** (`hotfix/<name>`, from `main`, back to both) or a
  **release branch** (`release/<version>`, optional, a release's last fixes). The development lines before 2026-12-03
  are **retired**: named only in the history.

**Dock**
: The village's walkway of boards on posts out into the lagoon, where a boat
  is brought in. Two torches burn at its end by night.

**Deal** and **hand**
: The deal: the tallies given out by the dealer's hand from the top of the shuffled deck, one at a time round the
  board. A hand: the tallies a player holds, their faces seen only by that player (the host tells each player
  only their own); the others see backs.

**Dear thing** and **worn** (on paper, P16)
: In the paper play of the village carried to a new home (#1624): a dear thing is what one household would not leave
  behind (the loom, the old canoe), marked with a heart; a worn household has been through the great storm, on the hill
  above the ruined village or on the ship's open deck. Nobody dies of it: it slows the raising of the new homes.

**Deed**
: One plain fact the game reports for the goals module (D25): got, gave, reached, sighted, charted, caught, raised,
  hunted, escaped, weathered or sounded; with who, what, where, how many and when. Asks count deeds; nothing else
  in the game knows about asks. The crew's chart tells sighted and charted (#228, `ChartDeeds`): charted in hundredths
  of an island's shore, each of its sixteen sides seen from aloft or better a sixteenth of it.

**Domain** (of the sea)
: The sea round a player or a crew together, and the boats on it (D19). Players far apart each have their own;
  players near each other share one. Its **wave master** works it out.

**Dock post** (bollard)
: A post on the dock that a boat's mooring rope is tied to: one at each
  outer corner of the dock's end and two along the walkway (B03).

**Door leaf**, **latch cord** and **bar** (of a building's door)
: Since C62 (the owner: "We need doors on the houses that opens if you interact and it's unlocked") every entered
  building's doorway has a **door leaf**: its own kit recipe in its city's stuff (`KitLeaf`; the bone city's baleen
  plates, rye mat or driftwood planks, `BoneDoors`), hung at one jamb, swinging inward (a kelp hut's out under its
  porch), sometimes a **pair** of leaves meeting in the middle. A door is **open**, **shut** or **locked**, from its
  people's days (`CityDoors`): a home unlocked while one of its people is in and awake, a shop while one works in it, a
  store never. Its signs from outside: the **latch cord**, a rope hung out on the leaf's street face while it is
  unlocked and drawn in when its people sleep; the **bar**, a rib laid across the doorway outside when it is locked
  with nobody in.

**The first day waits**
: `-first-day-waits`, on (D66). In a new game the sun eases toward an hour past noon and hardly moves there until the raft
  is under way (or an hour has been played); then the day goes on as ever, and the dock is reached at sunset. A save made while it
  waits goes on waiting; an older game's save does not begin to.

**Fair start**
: A new world's first half hour (`FairStart`, the pace's `fairMinutes`): blue sky with heaped clouds, a steady wind from
  the starting island to the village, no fog, calm or front, and one storm going by far off on the horizon. Then the
  seed's own weather takes over in a quarter of an hour. Not the **quiet start**, which only keeps storms away.

**Far air**
: The haze between the eye and anything far off (B148, B164, B167, `Air.hlsl`): clear dry air keeps an island in sight for tens of kilometres, damp air less, rain and a fog bank hide it. The islands' ground, their far shapes and the sea all take it, so land and water at the same distance look equally hazed.

**Far field**
: Everything beyond the middle band, in every direction: the far sea, the haze, far islands, storms and the sky's
  foot (D20). Owned by the air; drawn from the world, never from the picture already on the screen.

**Low haze**
: Haze that lies over the sea and thins with height (#1746, `LowHaze`, `-low-haze`): even up to 100 m, then half as much
  for every 830 m, so a mountain's head stands clear over a foot lost in the air.

**Far haze**
: The colour of the air at the horizon on a bearing (F02, `FarHaze`, `Air.hlsl`'s `FarHaze`): the sky's own colour just
  over the horizon that way, without its clouds or sun, gold toward a low sun and violet away from it, grey under a
  cloud deck. Everything far off is hazed toward it, and its mean is the scene's fog colour.

**Far shape**
: An island as it is drawn from far off (B148, B164, B168, `FarShapes`): one coarse shape of its ground with its palms' or trees' tops on it, in the far air, sunk by the curve of the world. Every island has one, seen until its top goes under the horizon or the air hides it; nearer than its **hand-over** the island itself is drawn.

**Fire bake**, its **recipe** and its **flipbook**
: Our own fire drawn from a small simulation of hot gas (X37, `FireFlow`, `FireRecipe`, `FireFrames`, `FireSheet`):
  a recipe (the torch, the bonfire, the meadow's wall, the ship's fire) is fed at its bed, burnt, lifted, swirled and
  cooled by the seed, and baked into a flipbook, a looping sheet of 64 frames (8 by 8) of heat and soot with a second
  sheet of each frame's motion, which a flame's few big particles play (`tools/make/fire-bake.mjs`).

**First hand** (raised)
: The open hand the first grown villager raises to a crew that has never talked, before any of the crew has raised one (`TalkRound.MeetsFirst`), with the one line that says what the crew lacks for a canoe (with `-first-hour`: where the new mast stands), once in a save; and, for each newcomer who has not raised theirs yet, the hand that same villager, or the nearest who is free within 5 m, then holds up until one is raised back (`-hand-first`, `Talk/HandFirst.cs`).

**First trip's gust**
: The one scripted event in the game (B39). The first time the raft comes
  within 120 m of the village's dock with the starting wind still blowing, a
  squall comes up from behind: for 8 s a dark band of ruffled water runs at
  the raft, the wind gets louder and the mast creaks, then a gale blows for
  4 s and breaks the mast if its sail is up. After it the starting wind
  blows at half strength and the crew rows in to the new mast; it is the
  same every game, and the same warning a real squall gives.
  Behind `-first-squall-warns` (`Sky/SquallSigns.cs`) more tells of it: a **small gust** passes first, 240 m from the
  dock, black water with white crests that shoves the sail and is seen running on ahead; before the squall itself the
  light goes, the wind drops so that the sail hangs, and it is heard coming over the water. The **ribbon** on the
  raft's mast, at the height of a seated eye, says that it is wind: it streams, falls limp and lifts back toward one.

**Field ground** (a biome test ground), its **headland**, **tramlines**, **ridge and furrow** and **sunken lane**
: The worked farmland's test ground (C143's biome test grounds, `FieldGround`, `FieldGroundScatter`): old enclosed
  fields on a slope falling south to a brook, made by hand and a fixed hash, never a seed. Each field (the land nearest
  one of a jittered grid of seeds about 80 m apart, its edges warped) is worked one way: ploughed in furrows, young corn
  in drill rows, stubble, pasture, hay meadow, or old **ridge and furrow** (pasture over the long low ridges an old
  plough left, 7.5 m apart, a third of a metre high). Most of its edges carry a **hedgerow** on a low bank with a gap
  now and then, an oak standing out of it; inside the hedge the **headland**, the uncut strip the plough turns on. A
  cropped field has **tramlines**, the bare paired wheel tracks the tractor keeps to. A **sunken lane** winds between
  the fields, worn below them between its hedge banks, gravel in its ruts and grass up its middle; the quarter's site is
  a green by its bend.

**Field patch**, **plot** and **hedgerow**
: Farmland on an island (D30): a ragged patch of plots, each its own crop, a hedgerow along every edge.

**Field village** (the field ground's village plan), its **pads**, **frontages**, **clearings**, **wade** and **croft**
: The farming village on the field ground (C145, `FieldVillage`), a plan of fixed data the PC draws: lanes as centre lines
  with widths, plots with each side's bound (picket, hedge, dry wall, hurdle, rails, wall), buildings, yards, works,
  trees and clutter points. A **pad** is a building's or yard's footprint with the floor wanted on it, chosen from its
  ground (a little under the middle of its lowest and highest), and how deep it cuts (a **scar** uphill past 0.45 m) and
  fills (a **retaining wall** past 0.45 m) for the earthwork (C144) to make. A **frontage** is a stretch of the sunken
  lane whose bank and hedge are cut back so the plots open on it behind their picket fence; a **clearing** is ground
  (every plot) where the ground's own hedges and field trees go. A **wade** is the sloped way into the green's pond where
  beasts drink. A **croft** is a farm's small paddock by the lane, apart from its farmstead.

**The five** (a city's): **path**, **edge**, **district**, **node**, **landmark**
: How a player reads, remembers and finds the way round a city or town (the user, 2026-12-05, C120; after Kevin Lynch,
  `docs/design/research_notes/town-design-five-ingredients.md`): its **paths**, every way people move, in order from
  the main street to the lanes and stairs (here not the **way**'s path, a kind of way cut into an island); its
  **edges**, lines that end one area and start another (a bank, the shore, a change of level); its **districts**, the
  quarters, each known at a glance; its **nodes**, where paths meet and the player chooses (the market, the squares, the
  gates' yards); its **landmarks**, what stands out and orients (the great building first). Each city's `plan.md` names
  its five; a city missing one is not done.

**Second landmark**
: The building a great city lays for the side of town from which its great building can't be seen (C122): of the city's own
  kit (the cone's plume watchtower, the salt city's **cistern tower**, the stilt city's **spoke bell**, the caps' cap tower,
  the cliff's rope lift house; chalk's two windmills, C129). A street is **blind** where neither it, the great building nor
  any other landmark shows at eye height.

**Quarter's look**, its **gap** and its **dressing**
: What sets a city's quarter apart at eye height (C125, from C121's eye-height read), held in its plan rules as data
  (`CityQuarterLook`): its houses' **floors**, how far **apart** its homes stand and the **gap** use that fills the room
  between (Tonos's hill: an apple garth), its lanes' width, and its **dressing**, the things that stand along its streets
  by its own work (the quay's fish racks, net racks and boats drawn up; the works' sheds, woodpiles and handcarts; the
  poor quarter's water butts and washing lines). Not the quarter's **edge** (C126).

**Quarter's edge**
: The line a player crosses from one quarter of a city into the next (C126, from C121's eye-height read; one of the
  five's **edges**), held in its plan rules as each quarter's edge piece and its rank (`CityQuarterLook.edge`,
  `edgeRank`): where two quarters meet, the higher's piece stands among the houses, off the streets (chalk's: the
  quay's and the works' flint yard wall, the market's chalk step, the poor quarter's and the hill's quickset hedge),
  a chalk step where the ground steps across it, nothing where a terrace's bank already does. Not the city's bank
  round its land side (C52), nor the hinterland's field walls.

**Fishing line**, its **float** and a **twitch**
: A line trailed from the stern, held or made fast, with a float on it in the wake (not the canoe's float).
  Where fish are under it the float **twitches** and bobs (more where birds are fishing): a chance moment
  (B293), about one twitch in three a fish on the hook, else the bait taken. Hauled in, a fish or a bare
  hook; a bare hook twitches no more until it is baited.

**Fishing ground** (a shoal on a line)
: Where fish that take a line keep (G03, `LineShoal`, `FishingGrounds`): one in a 50 m square at most, of a kind
  the waters there list (the island's biome's fish, and the open sea's), where the bed's depth suits it; reef fish
  only on a **drop-off**. Fixed by the seed and only hidden; it **feeds** at its kind's hours (each family's: dawn
  and dusk for hunters, by day for reef fish, night for squid), a little earlier or later each day, and swims at
  its kind's depth for the hour. Not the **school** of small fish drawn swimming (`Shoal`).

**Gathering place** (of the open sea's fish)
: Where the currents gather fish, the fishing grounds and the schools alike (#1619, `FishGathering`): along a stream's
  **foam line**, the line of foam at its edge, most of all; in the **slack patch**, the still water past an island's
  waters on its down-current side; and past a channel current's outflow. The rest of the open sea is thinner, the total the
  same. Not the **gather** of a charm.

**Birds working** and **boiling**
: The signs of a fishing ground that is feeding (G03, `FishSigns`): by day birds dive over small fish fed up to
  the surface, and over hunters driving them, seen 1.2 km off; at dawn and dusk the water boils where hunters
  feed, seen 250 m off.

**Drop-off** and the **water's shade**
: The water's colour tells its depth (G03, `WaterShade`): pale over sand (under 4 m), green over a bank (to 12 m),
  blue past the edge, deep blue far out; read by day, about 150 m round. The drop-off is where the bed falls away
  more than 4 m in 20 m, from 2 to 18 m deep: the reef's edge, where reef fish feed.

**Hand line**, its **lead**, a **knock** and the **strike**
: A baited line let down from a still boat (G03, `HandLine`), the other way to fish from the trailed fishing line,
  and with no chance: its lead stops at the depth let out or on the bed, which the hand feels. Inside a feeding
  ground at the depth it swims, a fish takes it after a wait fixed by the seed, the ground and the moment: a knock
  on the line. Hauled within a second and a half, the **strike**, the hook is set; else the bait is stolen.

**Playing a fish**: **haul**, **hold**, **ease**; a **run** and its **turn**
: A fish on a line (G03, `FishFight`) rests and **runs** by a plan fixed when it took the hook, and **turns** first,
  the line sawing, a moment before each run. The hand on the line **hauls** (line in), **holds** or **eases** (line
  out; to hold is the line held still, not the ship's hold). Its **tension** is the fish's pull and the hand against it: hauled in a run the line snatches, and past its
  strength it **parts** (the line lost); held in a big fresh fish's run it may; eased while the fish rests the
  line goes slack, and a fresh fish given slack too long **throws the hook**. Each run tires it; hauled to the side
  it is **landed**. No bar, no roll: the line sings as it nears its strength.

**Going off**, **spoiled** and **salted fish**
: A landed fish (G03, `CaughtFish`) is fresh for 45 minutes of play, then goes off (it smells, the flies find it),
  and is spoiled 90 minutes of play (about four and a half game days) after it came aboard; salted before then, with a quarter of its weight in salt, it keeps,
  and is salted fish to a stall.

**Flax**
: A plant of long tough leaves the village has none of, the first thing worth
  a second crossing (B09; the village weaves it into a sail, B10). It grows in **stands**, clumps
  of tall leaves in the damp ground behind the beaches of every high island
  but the home one, placed by each island's seed. A hand closed on a stand
  pulls a **bundle** (a loose thing, 8 kg, one to a hand) and the stand is
  shorter for it; a stand gives four, and each grows back a day after it was
  pulled. The first island it grows on is the high island 5.9 km west of the
  village.

**Flax rack**
: A frame of poles by the village's dock's foot: a bundle of flax let go at it
  hangs over one of its two bars, up to 24. What it holds is seen by the
  bundles on it.

**Flax rope** (proposed, P12, #1167)
: Flax twisted into rope instead of woven: three bundles bind one **beam** of a **lashed** pair, which then holds in
  a bigger sea before it snaps. The flax's second use, against the **woven sail**.

**Flora kind**, the **flora palette**, the **plant kit**, a **flora zone** and the **flora section**
: The warm islands' plants (F60, `docs/design/studies/island-flora/`): a **flora kind** is one plant the islands grow
  (`FloraKind`: the home island's eight of today and the study's first 27 new ones); the **flora palette** gives each its
  three leaf greens (sunlit, mid, shade), underside, new and dead leaf, flowers, fruit, bark, other leaf forms and the
  range a plant's own tint moves in (`FloraPalette`, in the material library); the **plant kit** gives each one recipe
  (`PlantKit`: crown, trunk, branching, leaf, habit, height range, zone and band) made in three or four **variations**
  (young, old, flowering, wind-combed). A **flora zone** is the band of the island a place lies in, from the reef flat
  over the beach, the strand, the salt scrub, the village gardens, the lowland, the stream bank and the dry slope to the
  hilltop (`FloraZones`); the **flora section** is the walk from beyond the reef to the summit the picture of it is
  painted along (`FloraSection`).

**Fog**
: Cloud lying on the sea (B60, `Fog`): you see a few dozen metres (`fogSee`,
  40 m at its thickest). About every third day at a place, half as often in the home waters
  (`fogDays`), for 3 to 10 minutes (`fogLeast`, `fogMost`), mostly in the hour
  round dawn and after rain; only in a light wind, never with a storm or in
  rain; fewer in stormy waters. It comes in **banks** a few kilometres
  across that drift with the light wind. Its signs, from 4 minutes before
  (`fogSignMinutes`): the wind falls light, a haze grows (the horizon
  softens, far islands fade), then a grey wall comes over the water (or the
  fog forms round you). Not on the first trip (none in the quiet start).
  How it looks (B66): the haze closes in until a dark shape is lost at the
  distance the fog gives, all in a flat grey; the sun a pale disc; the
  village's fire and torches glow through it further than shapes are seen;
  and before it comes the **grey wall**, the bank standing on the water.

**White pan**, the **covers**, the **dip**, the **red strand**
: The near village's own words (`docs/design/cities/near/voice.md`): a pan that is **white** is ready to be raked; its plaited **covers** go on every night and before rain; the dip is the pole that
  lifts the sea into the pans; the red strand is the one red thread in every rope made there.

**Near isle**, the **near village** and its **salt pans**, **flax plot** and **stall**
: The **near isle** is a small palm isle 7.4 km from home at 335 degrees, the same in every world (D61, #1571;
  `NearIsle`, `IslandPlan.NearIsleCentre`), with a reef round it and one gap in the reef off the beach that faces home. The
  **near village** stands on that beach (`NearVillage`): five homes and twelve of the island people, the first other
  village a raft reaches. Its **salt pans** are shallow clay beds above the beach where sea water dries to salt; its
  **flax plot** is a fenced patch of flax with a gate; its **stall** is where the village buys and sells, beside its ask
  board on the way up from the landing. Its trades: a **salter** makes salt, a **gleaner** gathers crabs and shellfish on
  the reef at low water, a **rope-maker** twists flax into cord. A **village's layout** (`HomeVillageLayout`) is its huts,
  shore and pieces as one, which the starting village's maker lays on a ground.

**Fjord island**, its **strandflat**, **skerries**, the rock's **grain** and the **blend**
: The island of the fjord test ground (C168, `FjordIsland`; the island sizes study's fjord island, D56's step 8): fixed
  from home in the cold band as the valley isle is (D55: 50.5 km at 10 degrees from home's middle), a mountain block of
  about 2.0 by 2.6 km whose main inlet is the test ground's trough carried out to the open sea, the test ground kept
  exact inside its **kept ground** with the fjord village and town on it. Its **strandflat** is the low rocky shelf a
  few metres over the sea along its outer coast, up to 330 m wide in some reaches and gone in others, where the fells
  come down to the sea as cliffs; its **skerries** are the small bare rocks standing out of the shallow sea off it, none
  near a lane in. The rock's **grain** is the line its bedding and joints run along (30 degrees on seed 1), which the
  skerries, the knobs of the strandflat and the scoured fells follow. The **blend** is the band outside a kept ground
  (120 m here) over which the site ground's heights give way smoothly to the island's own (`SiteGround`).
  Round 3 (C168) adds the shapes of a real fjord coast: a **sill** is the shallow threshold where an inlet's trough meets
  the sea, deeper basins behind it; a **narrows** is where an inlet pinches, a second, shallower threshold in it; a
  **col** is the low pass between two summits; a **through valley** is a glacier's valley cut right across a massif
  from sea to sea, its floor rising to a col; a **sound** is a channel of the sea cutting the strandflat into low
  islands, joined at low water; the **outer reef** is the broken line of rocks and shoals well off the skerries where
  the swell breaks; a cirque's **lip** is the rock rim it holds its tarn behind, its **outlet** the notch the stream
  leaves by.

**Footing**
: How quick the going is on foot (B100): a share of the walking pace from what is underfoot and the climb
  (`Footing`). Flat open ground walks at the walking pace; the **hill path**'s worn earth is a little quicker
  (1.08), rock slower (0.75), plants by how dense they stand; a gentle grade costs nothing and a steep one a lot,
  steep ground down less, so on the hill the path's switchbacks beat the straight line up.

**Evening Door**, its **arch**, its **fairway** and its **quiet water**
: The **Evening Door** (D64, #1625; `EveningDoorPlace`, `EveningDoorIsle`) is the island the old song leads to and the story
  ends on: a ring of cliffs round a hidden bay, 42 km due east of home in every world. Nobody in the game says its name.
  Its **arch** (`DoorArch`) is the stone 95 m over the way in, which the ship sails under; its **fairway** the clear sea to
  the west from which the sun is seen to rise in the arch; its **quiet water** the 18 km round it with no city, no lane
  and nobody living. Its **columns** (#1660, `RockColumns`) are the basalt pillars that stand all round the ring's foot and make its arch, in **bays** that each lean their
  own way; the **mass** is the tangled stone over them, which breaks in **lumps** (`Lump`: blunt, many-faced, no two faces square); its **steps** the ones broken
  off low at the water, its **great gully** the cleft in the north west with a fan of stone at its foot.

**Form** (of a shader)
: One shader, one pass and the keywords that are on (Unity: a shader variant): what the graphics driver compiles the first
  time it is drawn (`ShaderForm`, `unity/docs/first-met.md`).

**Fore deck** (forecastle)
: The ship's raised deck at the front, over the cabin, running out to the pole over the bow (the bowsprit) (D21).

**Forest island**
: The second island (D04, B147; `IslandPlan.Forest`, of its own kind `IslandKind.Tall`): 6 km from the village, big and tall (a 150 m peak), dark with tall forest, sheer cliffs on its weather side and one cove of black sand on the lee; nobody lives there. Its timber and resin build the canoe (B153), and the old shrine by its waterfall carries the song's first verse (B154). Seen from afar by its **cloud cap**, the cloud that stands over its peak.

**Forecast strip**
: In the paper prototypes, the fixed weather written one row per turn, of
  which only the next few turns can be seen. In the sun board's play (P2) it is the **cloud cards**, a card an hour.

**Frame** (the raft's)
: The raft's two outer logs and its cross beams, lying in the shallows of
  the starting island and pointing at the smoke. The other logs and the
  mast are laid on it to make the raft (D16). Each gap a log goes in is a
  **log place**; carrying a log or the mast near the frame, each empty one
  shows a small faint ring, and holding a log the aim ring sits on the next
  one (B75). The **mast's socket** is where the mast is stepped, on the
  middle logs, so it is there only once every log is laid; holding the mast
  then, the aim ring sits on it (B75).

**Front**
: The edge where one mass of air meets another. A **warm front** comes
  slowly: high streaks, a veil, then steady rain. A **cold front** comes
  fast: a wall of towers and storms, a squall, a sudden turn of the wind,
  then clear air (D11). At each the wind goes round and stays round: from a
  little before the warm front to 30 km behind the cold one the steady wind
  belts give way to it, and behind the cold front it is gusty (`FrontWind`).

**Front squall**
: The hard wind at a cold front's line, a kind of weather of its own
  (`FrontSqualls`). Its sign needs no eyes, so it holds in the dark and in
  fog: five to eight minutes before it the wind gets up in two steps and turns
  gusty, never past what a raft's mast stands; then it backs round too (turns
  against the clock). Never a lull, which is a
  calm's sign and a fog's. The pace's `frontGetsUp`. Not the **first trip's
  gust** nor a storm's **gust front**.

**Full of water** and **flipped over** (swamped, capsized)
: A boat full of water cannot sail; a flipped-over boat is upside down.

**Furniture's kind**, **common piece** and **a city's own piece**
: What a piece of a great city's furniture is for (C33, `KitType.Kind`): the **common** kinds every city has its own
  shape of (a seat, a bed, a table, a store, a lamp, a hearth, a stall, a sign, and where it has them its water and
  the post a thing is tied to); a city's **own piece** (a signature piece) is one whose kind no other city has, made
  for a need only that people have (the giant's lashing frame, the salt city's brine clock), and says where it stands
  and what a visitor's hands can do at it. A town at its city's region's edge takes one of them as a **borrowed
  curiosity**.

**Furniture kit**, a **thing** (a household's), its **kind** and **variation**
: What a poor household owns, in its cottage and out in its yard (C146, `ThingKit`): a **thing** is one piece (a stool, a
  spade, a woodpile, a doll), its **kind** one name of the catalog (`ThingKind`: furniture, stores, tools, toys and yard
  life), and each kind is made in three or four **variations**: sound, **worn**, **mended** (fresh wood, rope or twine
  where it broke) and made another way or missing a piece. Every thing is made by hand from what is near and sized by
  the body (`ThingBody`: seat 0.45, table 0.75, door 1.8 m); only a toy is painted.

**Game day** and **minutes of play**
: The world's clock counts seconds of play; a game day is 20 minutes of it (`GameDay`, the owner's ruling of
  2026-11-25): a new world's day, a board's day of asks, a village's day of jobs, the economy's step, a day of wages
  and of provisions. Deadlines and spoiling are counted in minutes of play: a fresh fish keeps 90.

**Game clock**
: The one clock the whole game tells the time by (`GameClock`, D17): the
  time the sea, the weather and the day run on. Its **multiplier** runs the
  whole game faster for a test; it runs on real time, on the host's clock
  for a second player, or on a fixed step a frame in a scripted run, so the
  run gives the same numbers every time.

**Gangway** and **the ship's pier**
: The plank from the pier to the ship's main deck (B306), through a gap in her rail; it gives as she rides the swell
  and is gone when she has sailed. The ship's pier runs out from the village dock's head to water deep enough for her
  to lie alongside it.

**Game post**, **ribbon**, **notch**, **round** and **count-in**
: How friends agree to play a game and see who won, with no words on the screen (G1, `Games/GameRound`). Each game
  has its **game post**, a post from the building kit with a crossbar and a hanging wooden knocker (for the race, a
  stake you carry). An empty hand struck on it ties a **ribbon** in your colour round it, "I'm in"; struck again it
  unties it, and anyone may untie the ribbon of a player more than 30 m off. A **round** is one game played: when
  everyone with a ribbon holds the post at once, it knocks three times a second apart, the **count-in**, and the
  round starts on the third; anyone letting go stops the count, so it cannot start by someone walking past. The game
  ends it in its own way; everyone in holding the post again knocks three falling knocks and calls it off. A **notch**
  is cut under each winner's ribbon, ties each getting one: the session's tally, read from 20 m off. Two players at
  least; not saved.

**Gong**, **storm shrine** and **calm stone**
: The world's own switches (B254), each worked with a hand: the gong in the village moves the day on to the next of
  dawn, noon, dusk and night; an offering at the storm shrine on the hill brings the next storm in about ten minutes,
  its signs first; the calm stone beside it sends the storm on.

**Game board**
: A carved slab (by the fire, on the ship's deck) that two players sit at to play a board or tally game: Congkak,
  Mū tōrere, Kōnane, nine men's morris, Casino, Goofspiel. Its stones are not loose things: the board is a small
  array the host keeps, a move one or two small numbers the host checks by the game's rules and refuses when
  illegal (`IGameBoard`, `Scripts/Games/GameBoard.cs`). Sitting at it is being in; the first move starts the round.

**Grab icon**
: The small picture inside the aim ring showing what a hand would take hold
  of: a lever for the tiller, arrows for the sail ropes, an anchor, an open
  hand for a crew mate in the water (B08). No words.

**Ground's colours**
: The colours an island's ground is drawn in (B149, `GroundPalette`): the home island's pale sand, green grass and
  brown rock, and the forest island's own: black volcanic sand, deep moss and fern, dark earth and dark wet basalt,
  its cliffs jointed into columns; wet under its trees (darker, glossy rock, puddles in the hollows), its grass short
  and sparse.

**Ground's layers**
: What an island's grass is like from place to place (B93): lush and deep
  green in hollows and under the palms, dry and gold-green on ridges, the
  heights and the slopes facing the weather, bare earth where it is steep or
  worn, rock where steeper, in large soft patches from the island's seed.
  The grass that grows on it takes its colour from them.

**Grass in the wind**
: How the grass moves (B98): soft bands of lighter and darker green, where
  the blades bend over to show their pale side, running down the wind over
  all the grass at the wind's own speed, stronger where a gust is; and near
  you, knee-high grass (**shell grass**: a few thin copies of the ground
  stacked just above it, cut into scattered blades) leaning and swaying with the
  same wind. From the game's clock, so every player sees the same.

**Grass's water**
: How wet the valley isle's fine dead grass is, in percent (#1621, `GrassWater`): dew at dawn, fog and rain wet it, a dry
  afternoon dries it, each about an hour behind the air. Above the clear day's mean the whole isle's grass catches less
  readily, below it more; so the hour and the weather decide how fast a grass fire runs. Never a chance.

**Likeness** (of shape)
: How alike two kit recipes are with their looks taken away (C33, `KitLikeness`), 1 the same shape and 0 nothing
  alike: where their solids stand in their own bounds, their proportions and size, the kit parts and plain shapes
  they are made of and how many. No two cities' pieces of the same kind are to reach its **bound** (0.65); one that
  does is a **reskin**: the same shape in another material.

**Layer**
: Which band a piece of drawing code belongs to (near, middle, far, sky, or shared), listed in `tools/work/layers.txt`
  (D20, T56). A task names the layer it touches before it starts.

**Lid** (an oar port's)
: The shutter on each of the ship's oar ports (B280). Shut, the sea cannot come in through the port and the oars
  cannot be worked; for now the lids shut themselves when the sea reaches a sill.

**Lateral plane**
: A hull's underwater side seen from abeam: her body below the waterline and her keel. Water meeting it at a slant
  pushes it sideways, as a low wing, in proportion to the slant (`Fin`, B269): it resists her turning and her sliding.

**Lying beam-on** (lying ahull)
: A boat with her sails down left side-on to the sea: she rolls her most and ships the most water. **Head to sea**:
  her bow held into the waves (by oars, a sea anchor), pitching instead of rolling.

**Lower deck**
: The ship's inside level under the main deck (D21): the oars out through its sides and the rowing place.

**Main deck**
: The ship's open middle level (D21): the masts, the sails' ropes, the hatch down and the stairs up at each end.

**Module**
: One system of the game that can be changed and checked alone (D22): its folder, its face to the others, its plan in the core, its own small scene and checks. `tools/work/modules.txt` is the map.
  The **base** (`Scripts/World/`) is the one all the others stand on, and holds only what everything needs; the **faces** (`Scripts/Faces/`) are
  the files that let two modules speak which may not name each other, and keep only what is handed in. Both are fenced (`tools/work/bases.txt`).

**Handed** (the sea, the sky) and a **made sea**
: How a thing that uses the sea or the sky gets it (R27): it holds the sea's face (`ISea`) or the sky's (`ISky`) in a
  field set at start, `SeaInScene.Handed` or `SkyInScene.Handed` in play, the one place each looks up the scene's sea or
  sky. A made sea is any other `ISea` handed in its place, a flat or single-wave sea a test makes, so a boat is sailed with
  no sea in the scene (`Boats/Tests/MadeSeaTests`).

**Reach across the map**
: A place where a file of one module uses what the module map does not let it use (R01, D22): a type, a shader global
  or an include of a module above it. `node tools/work/modules.mjs` lists them; the lint fails a new one, and the old ones
  (`tools/work/modules-known.txt`) may only fall. Not the drawing distances of `Reach.cs`.

**Cargo rack**
: A frame lashed to the raft, sold once by home's stall (#1656, `RaftThings.Rack`): with it she carries 420 kg, not 150, so
  seven logs and not two.

**Piece of the ship**
: One of the five the ship is paid for and built in (#1655, `ShipPieces`): her **keel**, her **ribs**, her **planks**, her **deck
  and masts**, her **sails and name**. Each is paid for in order, wants a little more standing than the last, and stands on the
  **slip** when the crew comes back. What a crew brings for a later one lies **by the slip**.

**Raft shelter**
: A low roof with a water cask, lashed to the raft, sold once by home's stall for coins and six flax (#1656,
  `RaftThings.Shelter`): its crew can be out longer, so she crosses 14 km between landings, not 8. The rain does not reach who
  sits in it.

**Road rank**: **major road**, **minor street**, **lane**
: A city's ways by their part (C30): the major roads (12 m, 1 in 12) join the quay, the market and the great building in a
  shape held in the head; the minor streets (8 m, 1 in 8) serve the plots; the lanes (4 m, 1 in 5) are the alleys, stairs
  and footpaths. Laid in that order.

**Street order**: **main street**, **street**, **lane** (a city's)
: How a player reads a city's ways at eye height (C123, the user's town design by the five): its one **main street**, the
  walk from the quay through the harbour square to the market and on to the great building (`CityStreet.main`), wider
  than any other street, flint set in chalk and fronted by shops and works in the chalk city; its **streets** (the other
  major roads and the minor streets, by their rank's width, packed chalk); its **lanes** (a chalk track). Each order's
  width, floor and what fronts it is the plan rules' data (`CityStreetOrder`); a kind with none keeps its **road ranks**
  alone. Not the island's **way** kind of the same name.

**The islands' plan** (the `landplan` module)
: Where the islands, their paths, rocks, trees and plants are, as plain sums of the seed (`IslandPlan`, `HillPath`,
  `IslandRocks`, `ForestTrees`, `BeachPlants`, `InlandPlants`): the land's face, which the sea, the sky, the far
  field and the shapes may read without leaning on the islands as raised.

**The islands' world** (`IslandWorld`, R30)
: What owns the islands of a game while it runs: the source of islands (the island maker's, or none), where the eye is
  and on which seed (the focus), the counts of changes and of islands being made, the generation options (rocks and
  plants hidden), the inland plants' stands raised in play, and the kept home, wreck and forest islands of the last 16
  seeds. One is current (`IslandWorld.Current`), and `IslandPlan`'s statics read it; a test or a tool may hold its own.

**Roll's damping** (eddies off the hull)
: What stops a boat rolling on and on (B284): the water swirling off each face of the hull as it turns
  (`HullWater.eddy`), not one fixed number for every boat. A roll that has not died before the next wave is the
  sign she is lying wrong to the sea.

**Rope ladder** (ratlines)
: The ladders of rope from the ship's rails up each mast (D21), climbed hand over hand.

**Rowing place**
: A boat's **oar place** (B371). Where a player takes the ship's two oar handles (D21); the ship's **rowing station**. Since B349 it commands every oar
  she has, manned whether or not a player sits at each: one player there rows her with her whole complement, and a
  second adds nothing. Since B354 the canoe's paddles are manned by her crew the same way (`BoatDesign.crewedOars`):
  one player paddles her with her whole crew and a second takes a crew member's place, adding nothing. On the raft
  her one or two players pull their own oars, and each one's hands add.

**Take**, **build**, **trail** and **sweep** (Casino)
: A turn's three plays with one tally: to take mat tallies of its value, sets that add up to it and builds of its
  value; to build, laying it on mat tallies to make a pile of a value the player still holds (taken whole later);
  to trail, laying it on the mat. A sweep is a take that clears the mat. The **mat** is the cloth the tallies are
  laid on face up between the players.

**Trees in the wind**
: How the palms and the forest's trees move (B165, B177, `SwayPlan`): still in a
  calm; in a light breeze the leaves move a little and the trunks barely sway;
  each level of wind more; in a gale the trunks bend well over and swing, and
  every frond is blown round to the lee side of its tree, streaming and
  thrashing there; in a great storm more again. Stronger in a gust where the tree stands, from the
  game's clock and the shared wind, so every player sees the same.

**Great city**
: One of the five cities of the world (D29): a great site only they have, a port with its quarters, spread one to
  each fifth of the world and joined by **sea lanes**.

**Hinterland**, a city's **built extent** and **trade city**
: The land of a great city's island outside the city (C95, the user: "The rest of the island exists to support the
  city"): its gardens, fields, pasture, woods, quarry or mine and its kind's own ground (salt pans, kelp wrack, bird
  cliffs, cap fields), with its villages, farmsteads and fishing hamlets and the roads from the city's gates to them
  (`Hinterland`). The city's **built extent** is the land its plots, greens and streets cover with the closes between
  them (`CityExtent`); a city's island is grown until that is about a tenth of its land (`CityIslands`), but a **trade
  city**, one that lives by trade alone (the hulks, the user's answer), may fill its island.

**Farmstead** (a hinterland's)
: A holding on a great city's hinterland, one to every 15 ha of its gardens, fields and pasture (`Hinterland`). The bone
  city's is made of the city's own pieces (C96, the user: "Yes, city pieces"): a loft rib house, a kelp hut for its
  store, a yard wall of whole vertebrae round a yard with its gate to the road, and a garden patch of beach rye and sea
  kale in rows, in four layouts each laid either hand (`BoneFarmstead`, `CityFarmsteads`). Not a village (several houses
  round a green) nor a fishing hamlet (kelp huts above a beach).

**Fishing hamlet** (a hinterland's)
: A few households on a beach of a great city's hinterland, one to every 60 ha of it, 400 m or more from the city
  (`Hinterland`). The bone city's is made of the city's own pieces (C96, the user: "Yes, with a dugout"): three to five
  kelp huts above its beach facing the sea, the fish landing walked out over the sand, kelp racks and a drying line, a
  harpoon rack and a baleen chest by the landing's head, and the village's dugout canoe hauled up on vertebra rollers,
  in four layouts each laid either hand (`BoneHamlet`, `CityHamlets`).

**Grown land**
: The land added round a great city's island so the city is about a tenth of it (C95, the user: "the island grows
  outward around the city" as one island): a broad rolling island of the same biome (on the giant, a bigger giant)
  whose shore runs just inside the city's own and round both its flanks, centred inland of the city's harbour, held down
  seaward of the harbour and under the city's own ground, so the city is laid as before, its harbour still opens on the
  sea, and only its hinterland grows (`IslandRecipe.grown*`, `CityKeep`). Before it, a city's island grew a second lobe
  on its far side, which read as another island on a thin neck.

**Neck** (of an island)
: Where an island's land is narrowest across it, between two parts each holding a fifth of its land or more, against
  its mean width that way (`IslandNeck`): about 1 for a round island, about a half where two lobes meet.

**Layer**: **canopy**, **understory**, **ground cover**
: How an island's plants stand (D37): the canopy is its tall trees, the understory the shrubs and small trees under
  them, ground cover what grows on the ground; the shore and the water's edge are layers too.

**Stone**
: What an island is made of underfoot (D37): its sand, shingle, boulders, slabs, columns, crust or crystals, by
  where it lies and how it breaks; some stone is sharp.

**Hunter**, **prey** and **myth**
: An island's animals by what they do (D37, D27): a hunter eats prey and always has a sign that warns of it. A creature
  of myth (of legend) is met in three ways only, each of them rare (the user, 2026-12-22): a giant bird's shadow
  passing over, the one island of dinosaurs in a world, a unicorn's glowing tracks by night; and the sleeping giant
  carries a city. The others (a griffin, a phoenix) stay stories people tell, never met.

**Sight**, **vantage**, **approach** and **tell**
: A sight is a thing worth seeing; a vantage, the place it is seen from; the approach, how it is reached (a trail, a
  track, or wild); the tell, the sign that gives it away from further than it is seen (D36).

**On the way**, **gate** and **row** (`-sea-on-the-way`; `docs/work/reviews/sea-on-the-way/`)
: On the way is what stands along the ways a raft takes, fixed by the seed and never taken (`SeaOnTheWay`); half way is the one thing met once. A gate is two rocks to go between or round, a row three that shut one side.
  A sea's **stone** is the one kind every rock of those waters is of (`SeaStones`). A **named rock** is a tall one home's people have a name for, said when they tell the way (`SeaRockOf`). A **fisher at anchor** is out by night with a lamp and answers a hail, a raised hand or a voice (`FisherAtNight`). A **breaking shelf** is the low rock that hardly shows: its sign is water that heaps up and breaks white, a pale patch, and birds that stand on what looks like water.

**Tale**, **sign** and **half way** (`-somebody-knows`; `docs/research/second-evenings/`)
: A tale is the one shore not walked yet that anybody you land among can tell you of: its way by the sun, in hands, and the sign it gives (`Tales`).
  A shore's sign is what is seen of it from the sea at that hour: a smoke, a still cloud, birds going home (`ShoreSigns`).
  Half way is the one of six small things a crew meets in the middle of the crossing there, each once (`HalfWay`).

**Second shore**, a shore's **question** and **given back** (`-three-hours`; `docs/work/reviews/three-hours/`)
: The second shore is the other one home tells of, by every second person (`ShoresHeard`). A shore's question is what somebody wonders about it when they tell of it (`WhyThere`); it is put again once the crew is home and answered a while later (`HomeAgain`).
  Given back is a found thing in the hands of the one it was for, seen on a board by their door from then on (`NearKept`).

**Somebody along**, **whoever waits** and a **sight** (`-somebody-comes`; `docs/work/reviews/somebody-comes-along/`)
: Somebody along is the one of the two villages who sails on the crew's raft: Keo of the near village, the old net-mender of home, home's weaver, and home's boatwright (`PassengerVoyage`; in the code a passenger). Whoever waits is the one they wanted to see, Keo's uncle or the old one's brother, and they stay by them until a crew takes them home.
  A **want** is what the weaver goes to a shore told of for: to fetch something, to see whether it is so, or to stand where their father once landed; or to choose the flax or the resin they asked the board for (`PassengerWants`). To **pass the time** is what they do when they have no more to say (`PassengerPasses`).
  A sight here is a thing at sea they can point at, truly there (`SeaSight`); not a **sight** worth climbing to (D36).

**First sign**, **mark** (of a far city) and **low star** (`-hear-of-the-cities`; `docs/design/studies/how-one-hears-of-the-cities/`)
: A first sign is the odd thing in home's waters that comes from a city nobody at home has seen: the **low star** (the fire on the mountain above the clouds, over the sea's edge until midnight),
  a fish with no eyes, a net mended with a knot nobody ties. The mark stands on the islands half way: a seat before a stone with a hole in it, and whoever looks through it looks at the city. On the way out a thing **goes by itself** to the city: a kite, a raft with nobody on it, a line of fish
  (`CitiesHeard`).
  Not a shore's **sign** (`ShoreSigns`), which somebody promises, nor an island's **mark** on its skyline (`IslandMark`): nobody tells a crew what these are.

**Village's gift** and **on their word** (`-trade` with `-somebody-knows`; `docs/design/studies/1655-the-village-gives/`)
: The gift is a cloth with small coins in it, five from everybody, hung on home's ask board of an evening when a crew has gone long without paying
  for a piece of the ship; once in a game, twice at most (`VillageGift`). A crew the village has given to is vouched for: when it cannot pay, the
  wright begins the next piece **on their word** and says what she wants for it, one piece at a time (`Shipyard.BeginOnTheirWord`).

**Gorge**, **falls**, **rope bridge** and **rim walk**
: A gorge is a river cut deep below its falls (D35); a rope bridge spans it rim to rim, and from its middle the
  falls' lip is above you and the river twice as far below; the rim walk is the trail along the gorge's edge to the
  bridge.

**Heart of a flash**
: Where in a storm a flash of lightning glows, seen from over the clouds: three to
  a flash, low, middle and high, one stroke after another (`StormAloft.Strike`).

**Gust front**
: A storm's cold wind running out ahead of its rain (`GustFront`, experiment
  #1142): its edge stands 600 m ahead on the side the storm drifts to, so the
  wind turns to blow out from the storm and is at its full strength a minute
  and a half to two and a half before the rain. A storm that grows right
  overhead sends it out while its towers still build. Kept off the village's
  waters. The pace's `gustFront`.

**Gust** and **lull**
: The wind blowing harder or lighter than usual for a few seconds, in
  patches a hundred metres across that drift with the clouds. A gust shows
  as dark ruffled water before it is felt, and they are strongest under a
  storm (D12).

**Hand-over** (an island's)
: How near an island's middle the island itself is drawn instead of its far shape (B168, `Reach.NearWithin`): 1.2 km for the forest island, 2 km for every other.

**High island**
: An island with hills along a ridge, beaches, and usually a reef round a
  lagoon. The **home island** is the one with the village. One of the four
  kinds of island (D13).

**Grown home**, its **kept ground** and its **zones**
: The home island grown west into a ridge of about 300 m (C151, `GrownHome`; the island sizes study, section 3), behind a
  switch (`IslandOptions.homeGrown`) until it is swapped in. Its **kept ground** is today's to the centimetre and no more
  (round 3, the curator's reading of the ruling): the **kept pieces** (`KeptPiece`) are the village's ground (55 m round
  its middle, the new village plan's footprint inside it), the landing beach, the dock and the water off it, the line out
  from the dock, the lanes to the reef's gap and out through it, the reef 120 m either side of the gap, the first
  crossing, the wreck cay, the sail out to the forest island, the start at sea at the world's middle with the bench's
  views there, and the bench's arrival lane; the new ground eases in over 60 m past them, and no new land or reef comes
  into their water. Everything else of today's island is the grown island's: its hills stand as the ridge's foothills.
  The ridge has two tops, the **summit** (about 310 m) and the **west peak** (about 270 m, a rounded summit of its own
  since round 4), with a saddle between. The **hill path** is found again on its ground from today's foot to today's
  top, now a foothill, so the **shrine** stands where it stands today (C170).
  Its **zones** are the island flora study's, where each plant belongs (`GrownZone`): reef, lagoon, strand, salt scrub,
  gardens, lowland, stream banks, the dry lee, montane forest, the cloud forest under the cap (from 220 m) and the open
  top.

**An island's extent**
: The size an island tells what reads "this island" (C154, `IslandPlan.Extent`, `IslandExtent`): its middle, its shore as
  an ellipse (half its width, how many times longer than wide, which way its length lies, how ragged), its reef's reach
  and its peak. Every island tells its own plan's numbers; the **grown home** tells its true ones (about 1,115 by 1,590 m,
  the reef out to about 890 m and a peak of about 314 m), not today's home's 118 m, 190 m and 27 m its plan keeps for the
  kept ground. The swell's lee, the land and sea breeze, the whirlpools' edge, the birds' colony, the far reach, the
  chart, the plant zones, the sea cliffs' rays and the bench's view under the reef read it. Not a city's **built
  extent**. The grown home is **one shape for every seed** (D55's hand-shaped way): its ridge lies the same way in the
  world, laid from seed 1's numbers, and a seed moves only its kept ground (today's village, dock and hills) and its
  reef's breaks.

**Dressing's anchor** (an island's)
: The place an island's grids and rays that lay what stands on it are counted from (C155, `IslandPlan.Anchor`,
  `AnchorHalf`, `Laying`): its palms, the groves' floor, rocks, beach, shore, garden and inland plants, the reef's patches
  and the wash-up and strewn places. It is the island's own middle on every island but the grown home, whose anchor is
  today's home's middle and half, so a thing on the kept ground is the same thing in the same place on both shapes; the
  grown island's other cells are counted on from today's square, the kept ground's cells laid first, and each table's
  cap grows with the land (`GrownHome.LandShare`).

**Hireling**
: Crew for hire (D25), not a player: rows, bails, fishes, dives, keeps lookout or mends, for a day's wage in coins
  paid from the strongbox. Owed more than two days, a hireling leaves at the next dock.

**Earthwork**
: How a great site shapes its island's ground (D29): a city's terraces in a bowl of hills and its dredged harbour, a
  castle's crag, a tower's knoll, a temple's platform, a city street's **embankment** (C41).

**Pad** (earthwork's), its **cut**, **scar**, **fill** and **retaining wall**; a **cope**
: On a test ground (C144, the user 2026-12-08: "the world looks shaped by the people who live in it"), a **pad** is a
  footprint levelled to a wanted floor (`EarthPad`, `GroundWorks`). Uphill of its floor the ground is **cut** and the
  cut's face, the **scar**, rises from its edge as steep as bare earth or rock stands; downhill it is **filled**, the
  fill held by a **retaining wall** of dry stone where it is deeper than a bank holds (0.35 m), else banked. Pads
  stacked up a slope are **terraces**: each one's wall stands on the one below. A wall's **cope** is its top course of
  stones set on edge, in runs: upright stones tall and short in turn (**cock and hen**), runs leaned one way then
  the other, now and then a flat cap. A pad a house covers is **held** by the house: cut but never filled, the house's
  own walls going on down to the ground where it falls away as its **underbuild**. A free-standing **dry-stone wall** (`FieldWalls`) is two faces of small flat stones in rough
  courses, battered in from a wide foot, tied by **through stones** across it and capped by a cope; a house of bare
  rubble has long and short **quoins** at its corners, a **lintel** stone over each opening and a **sill** under each
  window (`CottageDress`); a **limewashed** house is rendered and washed pale, a **cob** house earth-coloured.
  A built thing's **footing** is its bottom course, sunk under the ground and standing proud of the wall; its **contact
  band** is the ground within about a metre of its foot (lusher grass, damp earth, plants tucked at the foot, fallen
  stones), read from the plan's footings, not from the screen (C145, the user: "built into the ground, not plopped").
  A **spoil heap** is the earth and stone a fresh cut threw out, heaped at its end. The hillside a village **works**
  (within some 20 to 55 m of its pads) is grass and soil where it is not steep, its loose stones cleared; rock is left
  only where it is too steep to work.

**Hatch cover** and **battened**
: The ship's hatch down to her lower deck has a cover of tarred planks lying beside it (B415). A hand takes it to
  batten the hatch down, and takes it again to open it (no new button, as the peg). Battened, the sea that comes over her
  side in a storm runs off her deck and little goes below (3% where a quarter goes with it open), so bow to the sea she
  rides out a freak wave that founders her with the hatch open (`Bilge.Battened`, `BoatGear.Batten`).

**Hedge bank**
: A garden or field bound of earth faced with stone and grown over with turf and scrub, as on a windy coast
  (`CoastalBound.HedgeBank`, drawn as `VillageBound.HedgeBank`: stone faces battered hard to 0.7 m, a turf hump with
  grass and ferns on top). Not a cut hedge, nor a dry-stone wall.

**Ope**
: A narrow passage between two cottages from a lane down to the water (the coastal hamlet's Pilchard and Withy Opes,
  C145), ending at a **dipping place**: stone steps down to a stream where water is drawn.

**Fish cellar**, **net loft** and **barking house**
: A fishing hamlet's works by its landing (C145). A fish cellar is a stone store round a court where the catch is
  salted and pressed in barrels, often with a loft above. A net loft is where nets are mended and kept. A barking house
  holds the copper where nets are boiled in bark to tan them.

**Capstan**, **slipway** and **the hard**
: How a hamlet's boats come out of the sea (C145). The slipway is a paved ramp from the shingle's crest into the water.
  The capstan at its head is a winch turned by hand with bars, to haul a boat up. The hard is the firm way down to them
  from the lane.

**Drying green** and **door path**
: A drying green is a walled patch of grass among cottages where nets and washing are spread (C145). A door path is
  the worn track from a dwelling's step to its way, wherever the step stands more than a metre off it.

**Hill lake**, its **lip**, **outlet** and **banks**, the **flood** and a **stream head**
: The small lake a wet, high island of the island maker's holds up on its hill (#1593, `HillLake`): a hollow of its own
  ground filled to its lip, the lowest place in the banks round it, its water flat there and its bed kept beside it. Its
  stream leaves over the lip to the sea; its outlet is the first dry ground down that stream. The flood (`Flood`) is how the
  maker finds it: water let in from the sea over the ground, so every place knows which way it drains and how much ground
  drains through it. A stream head is where 1% of the island's land has first drained together. A made island's **spring**
  rises at its highest lake's outlet, or at its highest stream head, never on a crest.

**Flight (of steps)**, a **landing**
: A stretch of a path that climbs by steps of what lies there (`-steps-of-what-lies`, 704), 13 m long at most; the bare path between two is a
  landing, and so is a hairpin.

**Hill path**
: The worn earth path from the home village up the island's hill to the **shrine** at its top (B81): it
  winds, across the slope in long legs with hairpin bends, never straight up, with rocks beside it.

**Hoard**: **purse**, **strongbox**, **crew's chest**, **village's chest**
: Where coins and goods are kept (D25). A **purse** is on a player, and half of it falls out where they wash up and lies
  there in at most three **piles**; the ship's **strongbox** goes down with the ship and lies in its wreck; the **crew's
  chest** stands at home and is safe. The **village's chest** is not the crew's: it holds the village's own coins and
  stock, pays its asks and is paid at its **stall**. "Chest" alone is the crew's.

**Open palm**
: A purse brought out and lying open in its owner's hand (#1563): an empty hand held on the purse at the hip. While it is held a friend's hand closed on it takes a
  handful; let go over a chest, a price or a villager's hand the coins go there; let go anywhere else it is away.

**The day's shore**
: The one shore over the water that all of home's jobs lie on that day, on the board and from people's hands (`NextShore`, `docs/design/studies/first-evenings-jobs/`), so that two
  jobs are one way there and back. It is never the shore the crew was on last; but a village has had its turn only when a job there was taken, not when the crew
  called to sell.

**Ask from the hand**, **their mat**
: What somebody of home asks from their own hand (#1567), not on the ask board: they say what they lack when a hand is raised to them, hold out its token, and
  pay from their own purse when it is laid in their hand or on **their mat**, the small one that lies by their door while they wait.

**Handful** (of coins)
: What an empty hand closed on an open purse, the crew's chest or the strongbox takes (#1561): a gold's worth, or all
  there is when there is less.

**Hold**
: How much water a boat can take in before it is full of water.

**Holed**
: Damaged below the waterline: the boat leaks until it is **patched**.

**Home lane**
: The calmer lane of sea along the line from the home island to the nearest great city (K17, D11, `HomeLane`,
  `Storms.HomeLaneWaters`): from the home waters' edge to the city, no storm comes overhead within about 4 km of the
  line, and a storm drifting toward it turns along it and weakens. Storms still stand beside it. The way the ship is
  first reached (D34). Not a **sea lane**, which joins two great cities.

**Home's place**
: The fixed point the game is centred on (C153, `World.HomeCentre`, 0 by 300): the home waters, the storms' and
  the fog's home, the weather cells' home, the home lane's start, the chart's crew and the scripted runs read it. Not
  the home island's middle (its plan's `centre`), which is the island's own and may move when the island grows; today
  the two are the same point.

**Home waters**
: The sea round home's place, out to about 6 km from it (so the
  starting island and the whole first trip are inside), where no storm comes
  overhead and the wind never blows a gale (B55, `Storms.Home`): its weather
  is the fronts' only, their strongest wind eased. Storms still stand on its
  horizon, beyond it, now and then (within 30 km about a third of the time,
  the storms around home coming together, B101: `homeSightKm`), to watch and
  learn from; past its edge the calm fades out over about 4 km into the world's own weather. The
  first trip's gust is not a storm and still comes. The pace's `homeKm`,
  `homeFadeKm` and `homeShare` (how stormy, as a share of anywhere else: 0
  by default, 1 makes the home waters like anywhere else). The other way
  from the stormy seas.

**Horn** (speaking horn)
: A horn on each boat that a hand can pick up. Held to your mouth, your voice
  carries several times as far, to a hundred metres and more.

**Host**
: The machine in a two-player game that owns the shared things: the clock,
  the world's pace, the weather and the boats. Everyone else follows it.

**How deep the boat sits** (draft)
: How far the hull reaches below the water. A boat cannot cross water
  shallower than that.

**Hurrying** (a passage)
: When every player in the session is aboard the one boat and sitting (B131, `Hurry`, `Hurrying`), the whole
  game eases up over about 4 s to 4 times as fast (the sea, the weather, the sky and the boat's physics together,
  the host's clock that every machine follows); the crew is agreeing to let time pass. Anyone standing or leaving
  the boat drops it back to once over a second, and so does a reason the crew must act: the gust's band or a
  weather's first signs coming, land, a reef or surf ahead within the safe distance at the boat's speed, the hull
  touching, tipping past 20 degrees, water coming aboard (dawn and dusk pass without a stop since C67, the owner's
  answer). A reason holds it at once until the crew
  stands and sits again. Since C70 (the owner's "Only real dangers", "8x on open sea"; the core's rules, played since C72) only a **real danger** stops it: a storm coming on, land or shoals close ahead, another boat close,
  something breaking aboard, the hull touching, tipping, water aboard, drifting ice, the ice wall, a whirlpool, a cast
  iceberg or a rogue wave ahead (B496, R46: the **sea's dangers**); an ordinary weather's sign, a change of wind,
  dawn and dusk are **told** (a line in the log and a sound at the boat, each once as it begins; no words on the screen, B501: the thing itself comes into view) and the hurry runs on. On **open sea** (no land within about 2 km
  and ten minutes' sailing, no boat within 1 km) its top is 8 times; it eases to 4 as land or a boat closes.
  Proposed (#1662, `HurryAshore`; plain rules only, off): a mate who sits **waiting ashore** counts as one who sits aboard, and
  the passage to them keeps the open sea's 8 times until land is 1 km off.

**Hull speed**
: The speed at which a hull starts climbing its own bow wave and the drag
  soars. A longer hull has a higher one.

**Iceberg**, its **spur** and **growlers** (X25, `spells/iceberg.md`)
: A berg of ice raised by the **iceberg charm**: 84 m long and 40 m across at its waterline (three times the ship's
  length), 24 m over the sea and 40 m under it, rising in 8 s where its white outline lay, drifting down the wind at a
  fiftieth of its speed, struck as rock (a hull holed by the speed it strikes at), cracking at 15 minutes and calving
  and sinking at 20. Its **spur** is a shelf of ice 1.5 m under the surface on one side, which the ship strikes and
  small boats float over; its **growlers** are lumps of ice 1 to 3 m round it, downwind, which harm nothing.

**Ice run** and the **ice hauler** (D57)
: Ice gathered at the ice wall or cut at a calving face, stowed and packed, and sailed south to sell where it is hot,
  racing its melt. The ice hauler is the crew who makes the run.

**Island of dinosaurs**
: The one island in a world where dinosaurs live (K44): a cloud jungle far out, chosen by the seed, with nobody living on
  it. The long-necks go between its **stands** of trees and their water, a stream's bank or a **wallow** in the low
  ground; the pack goes round from its **lair** at dusk and at dawn, and its **rush** comes only after clicks and a silence.

**Local hour** (D57)
: The hour where you are: home's hour plus an hour for every 10 km east. Night sweeps round the wrapping world.

**Meltwater** (D57)
: The water ice gives as it melts: a puddle on deck, water in the bilge below.

**Packing** (D57)
: What ice is wrapped in to slow its melt: a cover, below deck, straw, sawdust.

**Stowage** (D57)
: A boat's room for cargo. Not the **hold**, which is how much water she takes before she is full. A **bay** is one place
  in it (the ship's lower deck, a canoe's bottom); the blocks laid in a bay make one **stack**, which melts as one body.

**Warmth** (the world's, D57)
: The air's temperature at a place and hour: by latitude, the local hour, sun or cloud and height; the sea's lags it.

**Island cache**
: Made islands kept on disk (T124, `IslandsKept`): an island shaped and settled, with its city's plan, is fixed by its
  recipe, its grant, the city's order and the island maker's code, so it is kept in a file under that code's
  **fingerprint** and read back instead of made again. The core's tests and tools keep theirs in the repository's ignored
  `.cache/islands`, the game in its own folder beside its data (never the save folder). Deleting it loses nothing.

**Island maker** and **island recipe**
: The island maker (D26, the `islandmaker` module) shapes an island from its **recipe**: biome, **landform** (dome,
  ridge, caldera, mesa, spires, twins, crescent, shelf, rolling, valleys), size, stretch, peak, beaches, cliffs and reef. It checks
  every island has a **landing** and shapes again until it does. `core/Islands` draws them.

**Island on a stem**, **stem** and **brim**
: A kind of island (brief 420, `StemIsle`, `-stem-isles`, off): a wooded land in the air, up to some 200 m high, on one pillar of old rock,
  the **stem**, with sea under its edge, the **brim**. One sails in under it. In the stem are a crack a raft goes into and
  a shaft with a ledge winding up it; near its mouth a hole goes through the land, straight over the raft.

**Island of spires** and **spire**
: A kind of island (brief 406, `SpireIsle`, `-spire-isles`, off): a broad mountain and out of it needles of rock in rows, the **spires**, each five to
  ten times as high as it is thick, on the crests, in the wood at the foot and in the sea before the shore. Three sizes; the great one, one a world,
  is the mountain the city above the clouds stands on.

**Brow** (of an island of spires)
: The place on the way up from which one looks down on one's own raft (brief 427, `SpireWay.Brow`).

**Pointing stone**
: A flat stone on an island of spires' saddle with an arrow and three strokes cut in it by somebody; it points the way the next island lies (`SpireFinds`, brief 427).

**Rope over**
: A rope across an open gap, gone hand over hand hanging under it by both hands, from either end (`ClimbLine.Over`, brief 427).

**Gap** (in the wind)
: The street of air between two needles (`WindRound.Gap`, brief 427): the wind runs along it, harder the narrower (`StreetWind`, a chasm's rule too), and it has a low note of its own, heard only when it blows.

**Island cut in two**, **the cut** and **wedged stone**
: A kind of island (brief 421, `CutIsle`, `-cut-isles`, off): a table of red rock whose layers dip to the east, split from top to sea by **the cut**, a bent
  street of water a ship can sail when the wind blows along it (`CutWind`). High up a stone as big as a house, the **wedged stone**, hangs between its walls; a
  ravine leads to it from the beach half way. Two a world. Not the **gorge**, which a stream wore and one walks through.

**Island of pools**, **basin**, **rim** and **cleft**
: A kind of island (brief 419, `PoolIsle`, `-pool-isles`, off): a wooded limestone hill with a **cleft** in it out of which warm water comes, and below it
  a pale slope the water has built, in hundreds of **basins** (`PoolBasin`), each a half moon with a thin **rim**, no two at one height. A crew goes from
  the beach to the cleft by wading through the basins and climbing over their rims. What hangs under the **drip** there (`PoolDrip`, a pole with pegs)
  **turns to stone** in ten of the game's days (`TurnsToStone`).

**Island scale**: **islet**, **small**, **medium**, **large**, **huge**, **broad**, **vast**
: How big an island is (D30, D63), drawn apart from its biome: an islet is 25 to 60 m across its radius, a huge island
  560 to 900 m, a broad one 950 to 1,350 m (2 to 6 km2 of land), a vast one 1,450 to 1,850 m (5 to 11 km2, an evening on
  foot). Broad and vast islands are the **big islands**: of the **valleys** landform, many hills and streams that join.
  **Big lands** are the seascape where each square holds one large, huge, broad or vast island. Not to be confused with **Islet**, D13's old kind of steep rock.

**Islet**
: A steep rock standing out of deep water, with no beach or reef and rocks
  around it. A landmark, not a landing. One of the four kinds of island
  (D13).

**Kind of weather**
: One sort of weather the world has, made to one pattern (W01, `WeatherKind`):
  storms, the stormy seas, the home waters, the land and sea breezes. Each
  declares its settings once (from them they are in `pace.json`, on the
  command line, on the debug panel, sent by the host and kept in a save),
  says how much of it is at a place at a moment and so when it comes and
  goes, and lists its **warning signs** in order with their lead times.
  `tools/measure/weather/weather.mjs kinds` lists them; `measure/weather/weather.mjs kind <name>` counts one.

**Land breeze** and **sea breeze**
: Each island's own wind, following the day (B61, `LandAndSeaBreeze`). From
  late morning to dusk the land is warmer than the sea and a sea breeze
  blows onto the island, toward its middle, strongest in mid-afternoon; from
  late evening to 11 h the land is cooler and a land breeze blows off it,
  strongest just before dawn, giving way straight to the sea breeze; a
  still spell in the evening. Out of
  the village on the dawn breeze, home on the afternoon one. Whole for a
  high island, half for an atoll or a cay, none for a rocky islet; it fades
  out over 6 km from the shore (3 before W16); it does not raise the waves; where it blows
  fully it takes half the weather's own wind's place; it gives way as the weather's own wind rises
  from wind level 2 to 4, and in a storm there is none. Its signs: heaped
  clouds building over the island in the late morning before the sea
  breeze, the village's smoke leaning out to sea in the land breeze, and in
  both a line of darker, ruffled water moving out from the shore. The
  pace's `seaBreeze` (wind level 2), `landBreeze` (3), `breezeKm` (6) and
  the hours each begins, is strongest and ends. Not the **starting wind**
  (the first breeze), which still wins until the crew has landed.

**Landing**
: A stretch of beach a boat can come in to from the open sea (D26): nothing shoaler than 0.8 m until the last 40 m,
  and sand you can walk up. Every island has at least one.

**Lash**
: Join with rope. A pole across two boats lashes them into one **craft**
  (D9).

**Lead line**
: A weighted, marked rope dropped over the side to find the depth. The
  **leadsman** calls it out.

**Leaf litter**
: The forest island's floor under its canopy (L14): fallen leaves, brown and dry, lighter than the
  dark wet moss of the open slopes, so a trunk's foot and one's own feet show at noon.

**Lightning** and **thunder**
: Every storm flashes, in the cloud or down to the sea. The thunder comes
  three seconds later for every kilometre, so the gap says how far off the
  storm is (D11).
  A **lightning charm** (X24) calls one bolt: a small black cloud gathers over
  the aim for 3 s while what it will take glows, then the bolt takes the
  tallest thing standing within 30 m of the aim, or the water. A sailor in
  the water near it is **knocked down** (within 7.5 m) or **jolted** (to
  25 m: a white flash, both hands open).

**Launcher**, **update**, **staying on a version** and **going back**
: The launcher (`BoatLauncher.exe`, T87, D39) is what a player starts: it takes an **update** at start, in small steps
  (a **delta**: only what changed since the version the copy is on), then starts the game. **Staying on a version** (held)
  takes no update until the player lets go; **going back** starts the version before, kept on the computer, and stays on
  it. None of it touches the saves or the settings. A player chooses either by holding Shift as Boat starts (or in
  `updates.txt`); the launcher's line at the top of the menu says so, and never says "let go" or "feed" to a player.

**Loom**
: An open frame of poles under the village's shelter (B10). It takes the
  flax hung on the rack, one bundle an hour of the day, whether or not
  anyone is there, and the cloth on it grows down from its top bar; twelve
  bundles make a **woven sail**. While it has flax a small fire smokes beside
  the shelter.

**Leading marks**, **in line**
: Two marks one behind the other (#1782, behind `-leading-marks`): a low **white stone** near the water and a tall **red-topped pole**
  behind it. Seen from the sea they are in line when the red top stands over the stone, and that line is the way in through the
  reef. A crew carries and plants its own; a pair that stands goes on the **chart**. The near isle's tern and red fish are a pair nobody moves.

**Loose thing**
: Something lying about that a hand takes, carries and lets go: the raft's
  logs and mast while it is being built (both hands), a bundle of flax, a
  rolled sail, a torch, a mould or a lump of resin (one hand), a timber log (both hands, one or two players). Let go, it falls where it is, or is laid at the
  raft's frame, or lies on the deck it is let go over and rides with that
  boat, or hangs on the flax rack (a bundle), or is fitted to the mast it is
  let go at (a sail) (`Land/LooseThings`).

**Lost**
: A player swimming with no boat within 60 m and no shallows (ground under
  1.5 m of water) within 150 m for 90 seconds. From 45 seconds the view
  darkens at its edges and the strokes slow: the warning sign. Then they
  **wash up** (B11).

**Measurer**
: The code that measures things during a scripted run (speed, tilt, water
  aboard, frame time) and prints them as numbers.

**Mending** and the **shipwright's hours**
: Putting right harm a boat shows (K27, D24): a holed hull, a parted line, a burnt sail, a broken mast. A port with
  boatwrights mends it for goods (timber and resin, flax, sailcloth: the crew's own spares, or bought from the port's
  stock) and the shipwright's hours, paid into the port's chest; the ship's harm takes three times the raft's or the
  canoe's. Home's shipwright's shed halves the hours (`Shipyard`).

**Shipbuilding city**, **refit**, and the **breaking yard**'s **salvaged parts**
: What a great city's yard offers (C37, the user's answers of 2026-11-26, `YardOffers`): a new ship is ordered only in
  the seven shipbuilding cities (the chalk city, the cone, the bone city, the giant's, the stilt city, the caps and the
  cliff city), the giant's at its floating pontoon; every yard mends. A **refit** renews a boat's sails and running lines
  whole and clears her wear (2 sailcloth, 3 flax and 4 shipwright's hours a size), at the seven and the white grid,
  which mends and refits but builds no ship. The hulks' **breaking yard** mends, buys the crew's old boat to break (a
  quarter of her building coins, less a tenth of that for each harm she carries, never under an eighth) and sells the
  **salvaged parts** from her and from the wrecks warped into the pack (timber, sailcloth, flax, old anchors) at half
  their worth: "Hulks break ships for parts".

**Menu**
: Esc or Start: go on, play together, save, load, settings, keys, quit. The
  one place the game puts words on the screen, and few of them.

**Mill**
: In nine men's morris, three of one player's stones in a row along a line; making one takes a stone of the
  other's.
**Meteor charm**
: A small glowing orange stone a hand holds to cast a meteor (D41, D7; the user, 2026-11-29): looked at and taken
  with a closed hand, it stays in that palm until it is dropped or thrown (X28), shows where the look meets the sea or
  the ground as a ring the burst's size, and the other, empty hand closed **gathers** it and let go once full casts the
  meteor there. Taken off a **charm shelf**, a copy for each hand that takes one. The wave, lightning and iceberg
  charms are held and cast the same way.

**Gather** (a charm's), and **dropping** or **throwing** a charm
: The wind-up of a charm's cast (X28; the user, 2026-12-06: "Should have using a charm be more obvious"): the other,
  empty hand closed starts it, and over 1.2 s a glow grows in that hand with a light, a swell and a chime at half
  and at full, the pad rumbling at each, the aim ring widening and the hand's icon (the charm's symbol, low on the
  screen) filling; let go once full it casts, let go before it cancels. Every peer sees it at the caster's hand. The
  hand holding the charm drops it with a tap of its own button and throws it along the look by holding the button
  and letting go, farther the longer the hold (the user: "Throw and drop are same button. Just press or hold and
  release"); no new button (D7).

**Meteor strike** (a strike), its **burst** and **blow**
: Where a cast meteor lands and what it does there, past the chemistry cells (D41, the module `strike`): the rock falls
  from the sky onto a point fixed in the world, and what lies there when it lands decides, a boat (the caster's own if
  she sailed under it; a smaller ring goes out from her), the chemistry cells (the core's own meteor) or the sea (a splash, steam and a **ring wave**).
  An aim past the reach **falls short**, at the reach. The **burst** is the circle it fills with heat, 6.75 m across
  its middle for a meteor; every patch inside it takes heat, the most at the middle. The **blow** is the burst's push
  on a boat, an impulse at the patch nearest the middle: down through her at the middle, outward at the edge.

**Moon** and **small moon**
: The moon goes round in a month of 8 days and shows its phase. It has a
  small moon of its own that goes round it in 2.6 days (D15). A new game begins with a moon near full over its first evening (`MoonStart`), and
  each save keeps its own.

**Covered night**
: A night under a closed sky (`NightClouds`): never black. The cloud glows a little, evenly, twice as much with the moon behind it; with no moon it
  is the darkest there is, and after half a minute without a light near the eye is **used to the dark** and finds the lines of land, sea and sky.
  With `-dark-nights` the eye gets used to a clear night too (`NightEye`): things near are told apart, without colour.

**Moonless night**
: A night, or the part of one, with no moon up (D60): as dark as its sky. The beach is nearly black, the deck and the
  sail are outlines against the stars, and ashore a hand needs a **torch**. Which nights are moonless is fixed by the
  moon's month, so a crew can plan round them.

**Mooring rope** (painter)
: The rope coiled at a boat's bow. Carried to a dock post and let go while
  looking at it, it ties the boat up there; picked up again, it unties it
  (B03).

**Motor canoe**
: The sailing test's own fast boat: a dugout with a motor on the back, for
  feeling the sea at speed. Not one of the game's boats, which have only oars
  and sails.

**Need**
: What a living thing must have: food, rest, safety, young to feed, others of
  its kind. What it is doing shows what it needs most right now, so its
  behaviour can be read as a warning sign (D14).
  A person's needs (K31, `Needs`): **hungry** (the town's food short), **short** (a good their work uses under half a
  week's need), **owed** (coins a neighbour owes them), **worried** (their city's creature's sign). A need changes their
  day, and one the town cannot meet becomes an ask on the board, given by the person who has it.

**New home**, the **ruining storm** and the **carrying**
: Where the old **song** leads, and how the village comes to live there (D8; the user, 2026-12-22: "A new home for
  everyone"). The **new home** is the island the verses point to, one in a world, fixed by the seed. The **ruining
  storm** is the great storm that ruins the home village: it comes once, shows its signs long before, and is the only
  storm let into the **home waters**. The **carrying** is taking the village's people, and what they save, to the new
  home in the ship.

**The morning after**, **what lies** and **the lee**
: Of the **ruining storm** (S10). **The morning after** is home from first light, when its people come down. **What lies** is
  every torn thing about the village: each came from a house one knew, and lies where the wind or the sea left it. **The
  lee** is the place behind the hill where all twenty-four sit out the wind.

**New mast**
: A pole with a sail rolled round it, standing in the sand at the land end of
  the village's dock in every game (B39). Carried to a raft with a broken
  mast and let go on the mast's socket, it becomes the raft's mast, and then
  it is gone. The raft starts with no spare, so the mast broken on the first
  trip can only be mended there.

**Oars' floor**
: The way a boat's oars always make (B354, the user's rule "oars always make way"): rowed ahead into any wind from
  fresh to a gale, her crew dig in and pull her up to it, never past it; it fades out across a gale to nothing in a
  storm, and a calm or a light wind leaves her rowing as before. The raft's is 1.5 knots, the canoe's 2.5, the ship's
  2 (`BoatDesign.oarsFloor`, `Oars.HoldFloor`).

**Outrigger**
: A small log hull (**float**) lashed out to one side of a canoe on two poles
  (**booms**). Pushed under, it holds the canoe up; lifted, its weight holds
  it down, so the canoe cannot roll over (D9). The village canoe has one, to
  port (B200).

**Own raft** (a raft of one's own)
: A raft for a second player (B182, B215, `OwnRafts`). Two lie moored at the village dock, built and rigged, tied
  one behind the other along its far side from the canoe's yard: a player walks aboard one, unties its mooring rope and sails it as any raft, and cast off
  by a player who has none it becomes theirs, kept in a save with them. The dock's bell brings the raft of whoever rings it,
  from wherever it was left, and never another player's; for one who has none it brings one that is nobody's. The debug panel's "a raft of my own" still
  lays one beside the player who presses it (the third spare first) and brings the same one back when pressed again.
  Three spares in the scene, one a player. A moored raft nobody is aboard rests on the water (riding the waves
  without working its hull) until someone boards it, unties it or strikes it.

**Paddle**
: The village canoe's oar (B155): held in a hand over the side, it drives the canoe as an oar does a raft (W/S;
  one in each hand, A/D turn). No new button (D7): the hand that holds it paddles. Paddled, the canoe makes the
  crossing to the forest island against the wind; since 2026-12-23 the raft may make it too (D34).

**Paper table**
: A paper prototype laid out on one browser page (`tools/paper-table/`): its sheets, pieces and hidden strips as printed,
  moved by one mouse in a screen that friends share in a call. It keeps no rule but that two pieces can't lie on one
  square; the players keep the rest, as round a real table.

**Passing** (the giant bird's), and the **hush**
: The giant bird's shadow coming in from the sea, over an island's top and out again (K43). The hush is its sign: the
  island's birds fall silent, then lie flat where they are until it has gone.

**Sitting together** (`-sit-together`, #1667)
: Everybody in the crew sits, wherever each one is, and time runs by for all of them. Sitting still (or lying back) is **asking**
  for it; one who looks about has not asked. With a boat of theirs under way it is hurrying a passage, with none it is passing
  time. Whoever is on their feet is asked once, at the foot of the picture. A **landfall** is land that comes within a
  kilometre: it ends the hurry once, and sitting down again goes on, slower.

**The game keeps itself**, a **kept save** and a **quiet moment** (`-keeps-itself`, #1730)
: Every five minutes of play or so the game writes a save by itself, a kept save, beside the player's **own save** (the one
  Save makes and leaving writes) and never over it; the two before it are held. It waits for a quiet moment: nobody falling,
  down, adrift or under a wave, no squall's hit, no island being raised. The start goes on from the newest of them all.

**Passing time** (while resting)
: When every player in the game is resting (sitting or lying, ashore or aboard a boat made fast; L16,
  `PassingTime`), the world's time (the day, the weather, the village's work, the living things) eases up over
  3 s to 4 times as fast, or to the **fastest pace** (a setting, 30 times unless set, at most 60) when every
  player lies on a bed; the boats and the waves keep the common pace. The moment one player is not resting it is
  at the common pace again, and at once for a reason: a storm's first signs coming, a hail from another player,
  dawn or dusk (it stops on the very moment), a boat coming adrift; a reason holds it until someone gets up and
  everyone rests again. Nothing is skipped: the world is worked out from its time, so a night slept through ends
  on the same dawn, with the same world, as a night watched. The host decides for everyone. Aboard a boat under
  way, sitting is **hurrying** a passage instead.

**Pace** (the world's)
: The numbers that set how fast the world goes (B43, `Pace`): how long a day
  is (20 minutes unless set, B50), the hour the world begins at, how fast the
  fronts and the pressure systems run against the game clock (the **weather's
  pace**: at 2 a front comes twice as soon and passes twice as fast), how far
  into the seed's weather the world begins (the **weather's start**), and the
  storms' own four (B50): how many days apart they come over a place (1.5),
  how long one is overhead (4 minutes), how long its signs come before it (6
  minutes), and the quiet start in days (1), and two for their sizes: the
  share of great storms (0.2) and the storm dial (1), and four for the stormy
  seas (how far, how wide, how stormy, how many great). The storms keep their timing
  whatever the weather's pace. The waves keep the game clock's time; the
  host's pace is everyone's, a save keeps it, and `pace.json` beside the save
  sets it.

**Worn ways**, a **stretch** and a **mouth**
: The net of worn paths feet wear in a settlement (#1616, `WornNet`): from every door by the easiest slope to where the
  ways lead (a road, a landing), the farthest door first, a later way joining an earlier one it meets, so a few busy ways
  have paths off them. A **stretch** is the piece between two joinings; the doors it carries set its width and how bare it
  is. A **mouth** is where a way comes out on the road. The walker who lays them minds a slope by one number, the grade
  that doubles a step's cost (`WayWalker.easy`: 1 in 8 in the fishing quarter).

**Laid village**, its **landing**, **heart** and **cover**
: A village laid by rules on ground no hand placed it on (#1595, `VillageMaker`, `LaidVillage`), against a **hand-made**
  one (`FjordVillage`). Its **landing** is where its boats come in, by the river's mouth where it can be. Its **heart** is
  the place near the landing with the most ground to build on; the homes stand close round it, none farther than about
  30 m from the rest. Its **cover** is what stands on the ground near it that nobody can reach: cliff, bare scree, bog,
  trees, so a player reads that there is no way there. The **prevailing weather** is part of the ground its maker is
  handed (`ISettlementGround.Weather`, the way it comes from).

**Trail to a view** (`-trails-to-views`), its **seat**, its **stop** and its **goal**
: A footpath that ends at a bench facing one thing, the goal, that the island hides from the landing and the way in: a raft on a reef, a canoe on a shore no path goes to, an island behind, homes on
  another shore (D35, D36). The stop is what is worth a look half way. A **giveaway** is what shows a far place from there: its smoke, its lamps, its skyline.

**Find**
: A thing somebody left where a view pointed, taken once by any hand: to use, to give to the one it was for, or to know (it marks the crew's chart). Fixed by the world's seed (`Finds`, `TrailFinds`).

**Trodden ground**, a **work**, a **bit**
: A place's ground as what is done there leaves it (`-trodden-ground`): each well, fire, door, rack or landing is a **work** that marks the
  ground about it through one small map; a **bit** is a loose thing lying there (a chip, a float, a black end, a tuft at a wall).

**Path kit**, a **worn path** and a **trodden area**
: The one module every worn path in the game is made with (C172, `Boat.Paths`; the user, 2026-12-10: "a path kit we can
  use on any path"). A **worn path** is handed to it as its middle line, its width along it, how worn it is, the ground
  it crosses and a seed; a **trodden area** (a doorstep, a fire's ground, a yard) as one point and its reach. From that
  alone it gives the near map, the **verge** (the grass brought to the earth's ragged edge), the earth by its ground,
  the stones, and the path's far look as one worn line. The hill path is the first made by it.

**Kit of steps**, and the **pass through the ledges** (brief 699, proposed)
: Where a worn path climbs, people take what lies there: logs held by pegs, squared timbers, slabs prised from the ledge, footholds hewn in the rock, driftwood held by stones (`StepsLaid`, `StepsShapes`; `StepStuff` names the five). It
  has two dials, how old and how used. The **pass** (`LedgesPass`) is a cleft between two masses of tilted beds that climbs by such steps, turns once and comes out high over the sea; its **mouth** is the lower end, its **high place** the
  upper, where a **seat** stands and a carved boat was left (`docs/design/places/ledges-pass/`).

**Dry things** (a raft's)
: What burns on a raft (#1592, `RaftFire`, `DryCargo`): her sail, her halyard and sheets, a mat, and dry cargo. Her logs and mast are wet: they
  blacken and never burn, and the black on the logs wears off. The **bailer** is the jar she carries to throw water with.

**Patch** and **skin** (a boat's, a building's)
: A small square of one material on a thing's surface (D38): about 25 cm on wood, 50 cm on a sail. Each is dry,
  damp or soaked, and may be warm, smoking, scorched, burning or burnt through; fire passes from patch to patch by
  heat that builds, never a roll. A **skin** is a part's patches together (a deck, one side of the hull, a mast, a
  sail, a roof), linked to the skins it touches. Not a weather cell, and not a field patch (farmland). "Skin", not
  "sheet": a sheet is a sail's line. Their numbers are in a file read again when it changes (X19), and a thing's or a
  skin's **dials** (how readily it catches, how fast it spreads, how fast it dries) multiply them: a cursed boat
  twice as flammable, a tarred hull. A patch burnt through harms its boat no sooner than a set time after it first smoked
  (X16): a hole in her hull under the sea, a sail's pull gone, a mast burnt through falls; a deck burnt through opens
  onto the deck below or her hold, never the sea (X20).

**People's figure** (D59)
: The one free ready-made person, with a face and real hands, that the players and the villagers of every age are made
  from: sized for their age and dressed as islanders, a player in the player's own colour. It takes the place of the
  robot the players wear today. Not the **crowd**'s figures, which are plain shapes made from numbers.

**Piece**
: A part of the game another game can take, or one this game took from another, standing on no boat-game code (the
  user, 2026-11-29): its own tests, read only when taken, synced from its home by a tag. The spell chemistry's core is
  the first (D41); the sea, the sky and the far view are to become pieces.

**Broken patch** (X24, `spells/README.md`; the iceberg's stove-in hull, X25, to come)
: A patch broken open without burning: wet wood burst by a lightning bolt, a hull stove in on an iceberg. It harms as
  a burnt-through patch does, at once, with no smoke first; the spell's own sign is its warning. It takes no heat and
  never burns, and is drawn as a charred split; a mast's row broken all round is cut away (a masthead blown off). A
  broken hull patch is drawn as a torn hole (B375): jagged along the planks, splinters round it, her dark wet hold
  painted behind it, the sea pouring in while it is under; the inside is painted on her outside, not seen through.

**Picked set** (of the core's tests)
: The core's test projects a change runs, and only those (T97, T105, `tools/check/picked.mjs`): every **test
  project** that compiles a module the change touches, read from the projects themselves. A **stop** (`stop <module>
  <project>` in `tools/work/test-modules.txt`, the curator's) sends a project past it to its **smoke**: its
  `[Category("Smoke")]` tests, one or two quick ones a project. A task's own proof; the **whole set** (`dotnet test
  core`) is the batch's, the after-batch run's and the release's.

**Pass record** (of the long tests)
: What the long tests last proved on this machine (T128, `tools/lib/longpass.mjs`, `.cache/long-passed.json`, never
  committed): for each long test class a hash of everything it reads (its files and the files they name, the modules
  those reach, its project and how the tests are built, the .NET version) beside its last pass. `picked.mjs --long` and
  the after-batch run skip a class whose hash passed and say so; a failed class is taken out; `--fresh` runs them all.
  `check/slow.mjs` (#625) keeps beside it the files each class **ran**, and runs a class again only when one of those changed.

**Pirate** (a bird)
: A bird that lives by robbing other birds of their catch: the frigatebird.
  It goes where others are fishing and no further (D14).

**Pop**
: A patch of the picture that changes in one frame and holds the change (T130's survey, `measure/land/survey.py`: a
  patch of a 64 x 36 grid whose colour jumps by over 14 delta E and holds six frames either side), counted in patches.
  What a hand-over or a **stand-in**'s change must never make.

**Playtest note**
: In a build, F10 saves a picture of the view and a line saying where it was
  and what was going on, so a player can say what they found wrong. Both are
  kept in the notes folder beside the saves; the menu's Keys page says so.

**Point of sail**
: A boat's heading against the wind: with the wind behind (a **run**), at an
  angle (a **broad reach** or **close reach**), or into the wind, where it
  cannot sail (**in irons**). **Tacking** is turning the bow through the
  wind.

**Pit** and **store**
: Congkak's hollows: seven pits on each player's side, where the shells are sown one a pit, and a store at the
  side's end, the bigger hollow that keeps what the player has won.

**Pole star**
: The one star that stands still, over the north, as high as the latitude.
  The rest of the night sky turns round it (D15). A little brighter than the stars near it, and found by its
  three **pointers**: three bright stars in a line that runs on to it (H03).

**Pressure system**
: A **low** or a **high**: a mass of air far bigger than a weather cell that
  drifts over the map with the wind blowing round it. Lows bring fronts and
  rain; highs bring fair weather (D11).

**Provisions** and **going short**
: The food in a boat's stores (K27, `Provisions`), bought at a port, caught or gathered, a unit a mouth a day (the
  players and the hired hands); fresh fish and what else spoils go first, and a store of them loses each game day the share a day is of its
  keeping (a fresh fish keeps 90 minutes of play, so two ninths a day). The warning is
  the stores seen low, under two days left. Going short is never a death: a hungry sailor's pull at the oar and the
  rope is a fifth weaker each day, to half, and comes back as they eat; hired hands kept hungry over two days walk
  off at the next dock.

**Quiet start**
: The first day of a world's weather (the pace's `quietDays`, 1 unless set;
  B48, B50), when no storm comes overhead anywhere, so a new crew gets calm
  water while they find their feet. The **fair start**'s one storm, 22 km off, still storms, as
  something to watch.

**Prize row**
: In Goofspiel, the thirteen prize tallies of the star suit laid face up in a row, smallest first or in the order
  the last loser chose; each turn's highest laid tally takes the next.

**Ram** (ramming)
: Striking another boat or a creature with your own hull (D24). The hull's
  strike decides what it does: struck hard enough, a hull is holed.

**Reef the sail**
: Make the sail smaller in strong wind: slower, steadier.

**Re-dressed village** (proposed, P11, #1154)
: A hand-made village laid again on another island, turned and mirrored, with every building's dressing (its walls,
  roof, lean-to, chimney, its household's trade and so its yard) drawn again from the new island's seed; the plan's
  places, sizes and ways are kept.

**Resting place**
: A place the village lays that a player can sit or lie on (L16, `RestingPlaces`): the four logs round the
  fire (two sitters on each), the bench by the shelter (three), the three sleeping mats in each hut (a bed: one
  lying), the dock's edges and its head's end (one each, legs over the edge), the flat stones by the fire and on the
  beach (one each), and a boat's thwarts (one each).
  Each says where it is, which way one faces on it, sitting or lying, and how many it takes; the same for the
  same seed. An empty hand on one in reach settles you on its nearest free spot (no new button, D7); moving the
  feet stands you up, as any **rest** does.

**Resin tree**
: On the forest island (B150, `ForestTrees`): fewer and thicker than the timber trees, gnarled, 14 to 22 m, their bark scored with amber resin; they stand by the stream and at the forest's edge. The resin seals the canoe (B152, B153).

**Resin** (a lump of)
: A loose thing for one hand (B152, `Land/Haul`, `Land/ResinTree`): an empty hand at a resin tree's scored bark gathers a lump; a tree has three, each growing back in a day of the pace (counted on the flax's list of pulls). Five seal the canoe (B153).

**Rest** (crouch, sit, lie back)
: The rest key (C, the pad's east button; B120, D7's amendment). Moving, you
  **crouch**: lower and at half the pace. Still, you **sit**: cross-legged on
  the ground or a deck, or **on an edge** (a dock's end, a raft's side, a
  ledge's lip 0.4 m or more over what is below) with the legs over it, facing
  out. Again, you **lie back**, and again you sit up. Walking, running, a
  jump, the water or the air stand you up. Seen by every player; a crew
  sitting or lying low steadies a raft a little. Crouched or sitting on sand and
  looking down at it, you are **down at the sand** (B216).

**Ring wave**
: The wave a meteor sends through the sea from where it lands (D41): a ring one wave long moving out at the speed deep
  water carries that wave's energy (half its crests' speed), lower the farther it has gone and fading, until it is
  under 2 cm. Not a wave of the **wave set**: it is added to the sea where it runs and is gone after it.

**Rogue wave** (a charm's), its **focus**
: A wave raised by the **wave charm** (X23): a **wave group** 9 m from trough to crest at its focus, where it was aimed
  (up to 300 m off), rising on an arc 174 m beyond the focus and running in to stand up there about 40 s after the
  cast as a wall (its face a tenth of its length, a cliff of water), its top breaking, then running out past it toward the caster, lower and fading. It dies in the shallows.

**Brook**
: A small stream on an island (#1819): half a metre to two wide in a notch it has cut, by the ground that drains
  into it, with small falls, pools and stones, half hidden by what grows at its edge. A **river** is wider and followed.

**River**
: Water from an island's high ground to the sea, its bed cut a little into the ground (D35); where it falls, a
  gorge.

**Rocks** (on the land)
: The boulders and outcrops on an island's land (B82): outcrops on the high
  ground, boulders on the slopes, scree at the foot of steep ground, stones
  on the beaches; solid, to walk round or climb over. Not the **rocks off
  the shore**, which lie just under the water as a danger to a hull.

**Roost**
: Where a bird spends the night on its island, in trees or on open ground by
  its kind. Flying to it at dusk, a bird shows the way to land (D14).

**Rail mark** (in the game behind `-find-the-way`, brief 536)
: A peg set in a cut in the raft's rail, from the helm's own place, under whatever is steady while the bow is right: the low sun, the
  **pole star**, home astern. Kept under it, the bow stays right; it says nothing once that thing is gone. Not the **notch** of the
  **sun board**, which keeps for days.

**Swell cord** (in the game behind `-find-the-way`, brief 536)
: A shell on a short cord at the raft's port rail. It hangs plumb while the deck tips under it, so the swell's long slow swing is seen on board.

**Rudder** and **steering oar**
: What steers a moving boat: a blade in the water at the back, turned by the
  tiller. Blade and tiller turn on one post, so the blade's back edge swings
  to the side the bow will turn toward and the tiller the other way. A raft
  and a dugout trail a steering oar over the back; a planked boat hangs its
  blade on the sternpost (B36).

**Sail flapping** (luffing)
: A sail let out so far that it lines up with the wind and flaps, pulling
  nothing.

**Sail ropes** (halyard, sheet)
: The rope that raises and lowers the sail (the halyard: lower it to reef or
  take the sail down), and the rope that sets the sail's angle (the sheet:
  pull it in to sail closer to the wind, let it out until just before the
  sail flaps). **Trim** is setting the sail's angle.

**School** and **pack**
: Small fish swim in a school that keeps to its home water; hunting fish swim
  in a pack that waits off a school and strikes through it at fixed times
  (D14). A school **streams**, swimming along and turning as one body
  (`Schooling`, #1603), but for damselfish, which hover over their coral; a
  hunter near raises its **alarm**, and it closes up and rises.

**Scripted run**
: `tools/check/tour.mjs`: the same test scenes played by script every time, with a
  line of numbers for each, to see whether the game has become harder to
  play or worse without looking at pictures. Its closing line gives the run's
  hash.

**Sea anchor** (drogue)
: A cone of sailcloth streamed from the bow on the anchor's line in deep
  water. It hangs where the waves barely move the water, so it holds the bow
  into the sea in a storm (`docs/design/studies/boat-in-water-and-weather.md`, 4). Its line is the boat's own: 36 m on
  a small boat, 70 m on the ship (B415).

**Shrine**
: The small built place at the top of the home island where the **hill path** ends (B81): a low platform of
  dry stone with a standing stone, two carved posts under a beam, shells and carved figures at its foot,
  facing the sunrise and the open sea. A place to stand and watch the weather come; nothing to do there.

**Sea's dangers** (that come and go)
: The one list the sea keeps of dangers lying on the water for a while that are not the seed's own (R46, `SeaDangers`):
  a cast iceberg while afloat, a rogue wave while it runs, each with where it is, how far it reaches and until when.
  What made one puts it (the meteor), anything may read it; a hurried passage eases off before one ahead.

**Sea lane** and **trader**
: A lane joins two great cities (D29); traders sail it on a timetable fixed by the seed, so where each
  one is is known from the time. Its **way** (`SeaLane.way`, #1558) is the line they sail, round every island between;
  one leaves each city every two game days. In the **closed economy** a trader buys where a good is cheap and sells where it is
  dear, and spends its profit in port (K22).

**Settlement** and **stock**
: Any place people live: a hermit's hut, a farmstead, a village, a great site's town or a great city (K22). Its people
  each have a job (fisher, grower, weaver, boatwright, gatherer, cook, elder, child) by fixed shares; the fishers,
  growers, gatherers and weavers make its goods each day, and everyone eats and uses some. Its **stock** is the goods
  in its chest, and a good's price there follows its stock against a week's need.

**Shared** (the network's port)
: What the land and the boats ask of playing together (B171, `Shared`): whether this machine is the keeper (alone,
  or the host), which player it is, and the sends a crew member's deed goes to the host by. Playing alone it is
  `Alone`; in a session `NetWorld`.

**Ship**
: The boat most of the game is played from (D21; B247, `BoatDesign.Ship`, its plan `ShipPlan` since B260): a dark
  planked hull 28 m long and 7 m wide in a pirate ship's style, of three levels (the **lower deck**, the **main deck**,
  and the **wheel deck** and **fore deck** at the ends over the **stern room** and the **cabin**), three masts in a
  line with the middle tallest, a square sail on each. It is what makes the far islands reachable; the raft stays
  the first boat. For now it is laid off the village dock's head from the menu's Debug page.

**Ship made as a home** (`ShipMade`, `-ship-made`), her **dress**, **keepsake**
: The ship drawn as the place her crew lives in (#1655, `docs/design/studies/ship-made/`), on the same plan. Her **dress** (`ShipDress`)
  is which ship she is: new, lived in or on the night before the last voyage; how far built on the slip; her name; whose berth is whose.
  A **keepsake** is the one thing a great city gives a ship that has called there (`CityKind.keepsake`), hung at its own place aboard.
  Her **story** (`ShipStory`) is what has become of her in this crew's game: name, keepsakes, the last night; what is paid for of her is in the crew's asks (`CrewBook`). Her
  **ways** in are the door, the hatch and the ports one sees a room through (`ShipRooms`); her **ground tackle** is what she lies at anchor
  by, worked at the **windlass** on the fore deck, the stone hanging from the **cathead**, a beam out over the bow (`ShipGround`).

**Second ship**
: A second ship commissioned at a great city's yard as the first was (K27, D34), so a crew can sail two boats at
  once; she needs her own hired hands and their wages.

**Shipped** (oars)
: Oars drawn in and stowed rather than out through their ports (T116): the ship's, moored at her pier with nobody at
  her rowing station, lie in a rack along each side of her lower deck.

**Shunt** (a canoe's)
: How the outrigger canoe goes the other way (B374, the user: "Sail both ways"): she never turns her bow through the
  wind; she stops beam-on, her sail's foot is carried to her other end and her steering paddle shifted, and she sails
  off with her old stern as her bow, her float kept on the same side of the wind, as a Pacific proa. The design:
  `docs/design/canoe-shunt.md`.

**Shuffle** and **cut**
: The shuffle: the shuffler's hands riffling the tallies in full view at the board (D40), the order a pure sum
  of the world's seed, the shared clock's moment the hands let go and the cut. The cut: how deep into the deck
  the shuffler's hand divides it, a number only that hand gives. The same on every machine, foreseen by no one.
**Sideways drift** (leeway)
: How much a boat slides sideways in the wind. A keel keeps it small: it is a foil, lifting against the slide at a
  few degrees, the more the faster she goes (B285, `Fin`), so a boat that has lost her way slides off.

**Skip point**
: A debug shortcut past the beginning, for playing it again: F6 the raft
  built, F7 at the village, F8 a storm at sea, F9 the open sea, F11 the
  flax (aboard the raft off a stand of it on the first island it grows on),
  Shift F9 the glass sea (the raft on open sea in a calm; pressed again, the
  same at dusk, at night, by day).
  In a two-player game the host skips and everyone goes along.

**Skyline** (a great city's)
: A great city as drawn from far off (D53, F46): a roof on each building's height and its landmarks (the great
  building, towers) as blocks, with its night lights, drawn beside its island's **far shape** and faded with it. The
  city's far **stand-in**.

**Sky openness**
: How much of the sky a place on the ground sees, 0 to 1 (experiment #1536, `SkyOpenness`): 1 on open ground, about
  0.6 at the foot of a cliff or a wall on one side, less in a gully. Worked out once for an island from its heights, and
  the share of the sky's light its ground and grass take there (behind `-sky-openness`). Not the screen's ambient
  occlusion (the **ground's shade**, a crease a metre wide).

**Slam**
: A hull coming down hard on the water off a wave's top, measured in the
  boat's own weights (`BoatAfloat.Slam`). From 1 up it is felt.

**Site**: **great**, **major**, **minor**
: A place on an island worth going to (D28), in three tiers worth points: a **minor** site is a thing to find (a
  shrine, a spring, a carved rock: 1), a **major** site a place of a few rooms or people (a small village, a cave of
  two or three rooms, ruins: 4), a **great** site a set piece (a city with a port, a great tower, a cave network: 12).
  At most one great site an island. Not the same as a **storm site**.

**Home's places**: the **lookout cairn**, the **notched stone**, the **spring**, the **great old tree** and the **old camp**
: The home island's first five minor sites (#1555, `HomePlaces`), on the same ground on every seed: a man-high heap on the
  summit with a flat stone laid toward each island in sight; a standing stone on the west peak with the pole star in its slot;
  a stone basin where the falls' stream rises; a banyan with a room among its roots by that stream; and a fallen frame, a
  cold hearth and a post of days above the far western beach. Not the hill path's shrine or its calm stone.

**New village**, its **camp**, its **sails**, and what **rises**
: The **new village** (S09, D8; `NewVillage`) is the one the island people raise on their new home: the same eight households,
  a hearth, a landing, the board, the stall and the loom's shelter. The **camp** is their first days by the landing: one fire
  and round it the camp's **sails**, each a sail over two spars with mats under it, and what was saved stacked beside. A thing
  of the village **rises** (`VillageRising`) one at a time through its stages (timber, ground, posts, frame, roof, whole), a
  plain sum of the clock, the hands ashore and the timber brought. Not the **old camp**, a place on the home island.

**Site built** (`SitePlace`)
: A major site made as a building to walk into (#1557): its recipe whole, plain and block, the solid boxes a body
  meets, its rooms, stairs and turning parts, and the ground it wants under it. The first five are the valley isle's:
  the windmill, the old mine, the temple ruins, the stargazer's tower and the ruined keep.

**Sighting stone**
: The slate stone on the stargazer's roof with a tall slot through it (#1557): from the pale foot stone before it the
  pole star stands in the slot, so a crew learns which way is north.

**Site profile**: **barren**, **outpost**, **destination**
: How much an island holds (D28): a barren island only a handful of minor sites, an outpost a major site or more,
  a destination one great site. Every island has a **draw**, the site that is its reason to go there.

**Song** and **verse**
: A song tells the way to a place no one has seen in generations. Each
  **verse** is found on an island and describes warning signs and landmarks,
  and several verses together point the way (D8). What waits there is the **new home**.

**Song in pieces**, its **line**, its **singer** and the **silence**
: The old **song** as five cities keep it (`SongPieces`; behind a switch, off; `docs/design/studies/ship-to-the-door.md`): all know the
  tune, and each has the words of one **line**, the first line being kept by the two farthest. A far city's line lives in its
  **singer**, who asks to come home with the crew. At the village's fire they sing what is known; where a line is lacking they stop for
  as long as it would have lasted, the **silence**, and that is how a crew knows. One line, about the sail, the village has always had:
  until somebody comes home they sing it and stop at the next.
  A singer who comes sits by the boat on their **guest's bundle**: a hand that lays it aboard brings them, and one that takes it off
  again leaves them.

**Everybody aboard**, the **fire's pot**, the **heap**
: The village's twenty-four carried over the sea to the new home in the crew's ship (`PeopleCarried`, `CarryPlan`, `AboardAlive`; behind a
  switch, off; `docs/design/studies/everybody-aboard/README.md`). A raised hand brings a **household**. The **fire's pot** is the
  village's fire, carried, always in somebody's hands and first ashore. The **heap** is how they sleep on deck on a fair night, the
  children on a sail in the middle.

**Handed over** (the village's people), and **bare yards**
: The one step in which the people who came over in the ship become the new home's (`PeopleCarried.HandsOver`, `NewHomeKept.Land`): when
  the last of them is on the sand inside the Evening Door. From there `Landfall` has them up to the camp. **Bare yards**: the ship's
  three yards with no sail on them, for her sails are the camp's roofs until the homes under them are thatched (`VillageRising.YardBare`).

**Sheer**
: The line of the top of a hull's side seen from the side (B268, `ShipParts.Sheer`): the ship's sweeps up from her
  waist toward the bow and the stern, and her planks follow it.

**Ship's parts**
: Every plank, rail, stair and spar the ship is drawn from, each a building-kit part with its look, place, size and
  turn, and the floors, walls and openings a walker meets (B268, `ShipParts`), worked out from her plan.

**Spar**
: A pole on a boat: a mast or a beam. A boat carries a spare to mend a broken
  mast or to lash on another boat.

**Stability**
: The strongest wind a boat can take without water coming in over the side.
  It comes from the hull's shape and its load.

**Stall** and **glut**
: Where a place buys and sells goods for coins (D25). It pays little for what its island has plenty of and much
  for what it lacks; every unit sold to it makes the next pay less (a **glut**), wearing off over days.
  Home's (#1562, `HomeStall`) sells only what home makes itself and holds beyond a week of its need, and one woven sail.

**Trading mat** and the **stall's answer**
: How a trade is made with no button and no word (#1562): lay a thing on the trading mat and the stall lays its answer
  beside it, the coins it would give for all of that kind lying there. Close a hand on the answer and the trade is made;
  take the thing back and the answer goes. Where home cannot pay or does not want the thing there is no answer.

**Stand-in** and its levels: **whole**, **plain**, **block**, **far**
: A thing's cheaper shape for drawing it at distance, made by the same recipe as its whole shape, never by hand (D53,
  the user, 2026-11-30: "Everything needs cheap LoD models for distance"). **Whole** is the full shape; **plain** leaves
  out its small parts and squares its round ones; **block** is its recipe's block (a box and a roof a building, a hull,
  mast and sail a boat); **far** is its part of the island's **far shape**, a city's **skyline**. "LoD" (level of
  detail) is the engine's word for the same.

**Standing**
: How well a place thinks of the crew (D25): the sum of the asks paid there. Opens better asks and what its
  people will sell.

**Strangeness**
: How far from ordinary an island's biome is (D26): low round home, growing with distance, so the sea gets stranger
  the farther you sail.

**Star compass** and **star group**
: The sixteen **star groups** of a world's night sky, laid so that each always rises or sets at its own place on the
  horizon (#1598, `StarCompass`): one low in the east tells which way the boat faces, and about every two hours of the
  dark another rises there and another sets in the west; two skim the south, and the north is the **pole star**'s. A
  group is told by its shape (a star alone, a pair, three in a row, a tight cluster) and its colour (white, amber or
  red); no two in a world are alike. The seed says which group has which place. Not the **pointers**, which are the pole
  star's own.

**Evening star**
: The one light of the night sky that wanders (#1715, `EveningStar`, with `-many-stars`): brighter than any star, never flickering,
  always near the sun. In a world's first weeks it stands in the west after sunset; then it is lost for some days and stands in the east
  before dawn, once round in 30 days. The home village calls it **the Lamplighter**: it is lit before the lamps are.

**Starting island**
: The low cay every new game begins on, 650 m north-east of the village's
  dock, up the starting wind: about six minutes under sail.

**Starting wind**
: The steady wind of the beginning, blowing from the starting island straight
  to the village's dock from the moment you are shipwrecked until you have
  landed (the raft tied to a dock post, or one of the crew standing on the
  home island or the dock: B39), whatever the weather is doing. Then it gives
  way to the weather, so no weather can stop the first trip (the user,
  2026-11-16).

**Stern room**
: The ship's room under the wheel deck, at the main deck's level (B260): the windows in her flat stern.

**Storehouse**
: Where the village keeps its materials and goods. Villagers take from it and
  add to it.

**Afternoon storm**
: A thunderstorm a hot high island builds over itself (W25, D57, `AfternoonStorms`): its heaped cloud grows from late
  morning and darkens at its base, it storms with showers and lightning from 14 to 17 h of the island's own hour and is
  gone by dusk; it stands over its island and does not drift. Only where the island's afternoon is hot, south of home;
  on the days the seed picks, about half of the hottest islands' afternoons (the pace's `afternoonShare`). Never at
  home or in its sight, nor in the first hour of play.

**Stormy seas**
: One region of the sea, placed by the seed about 25 km from the home island
  and about 12 km across, where a storm is overhead most of the time (B50,
  `Storms.Seas`): its storms come one after another, stay a quarter of an
  hour, and are mostly great. Its towers and lightning stand on the horizon
  from the home island, a place to dread, to skirt and to steer by. Its edge
  is not a wall: the storms thin out over a few kilometres. The pace's
  `seasKm`, `seasWideKm`, `seasShare` (0 takes it away) and `seasGreat`.

**Storm site**
: A place in the world a storm stands over (B50, `Storms`): they lie about
  8 km apart, and each has a storm about every day and a half (the pace's
  `stormDays`), at a moment fixed by the seed. Every place belongs to its
  nearest site and has that site's storms overhead; its neighbours' storms
  are seen near. Each storm comes with its signs in order: cirrus thickening,
  the high veil, the grey veil, its towers building, then the storm. Since
  W30 a site only starts its storms: each storm is a **storm disc** that
  begins somewhere in the site's cell and drifts away downwind.

**Storm disc**
: A storm's rain as a disc that drifts downwind over the sea (W30, experiment
  #1143, `Storms.Radius`): a sharp-edged circle of rain under a cloud base as
  wide, bigger the stronger the storm (a shower about 3.5 km across, a
  middling storm about 5.5, a great one up to 12), drifting at 6, 5 or 4 m/s.
  A place on its track is under it for as long as the disc takes to cross (10
  to 50 minutes); a place beside its track sees it pass. A crew that reads
  its drift can steer round it. The same on every machine from the seed and
  the clock.

**Storm size**
: How big a storm is, from 0 to 1, fixed by the seed for each storm (B50):
  **light** (under a third: rain, wind level about 3, waves under 2 m, no
  lightning), **middling** (to 0.75: wind level about 4, waves to 4 m, some
  lightning) or **great** (0.75 and up: wind level over 5, waves of 7 to 8 m,
  the sky black, lightning throughout). About one storm in five is great
  (`greatShare`), never on a beat; the **storm dial** (`stormDial`) scales
  every storm's size (0.5 makes the great ones middling, 0 leaves only rain).
  A great storm's signs say so: they begin earlier, its towers stand taller,
  and it flashes from its towers before it comes.
  A storm under 0.3 is a **shower** (B132): a grey patch of rain under a
  modest cloud, no tower. Round home one storm a window raises a tower, the
  **watched storm**; the rest are showers.

**Storm track**
: The line a low follows across the map. Each time a low forms again its
  track lies somewhere else (`Pace.TrackSpread`, B48), so every place is
  under its fronts now and then. Since B50 the storms are the storm sites';
  a cold front's towers shower and do not storm.

**Storm swell**
: A storm's own swell, longer than the steady one (16 and 12 s, 400 and 225 m),
  that runs out ahead of the storm faster than it drifts: the long waves come
  first, from the storm's quarter, half an hour to an hour and more before it is
  nearest and before its clouds are in sight, growing as it nears; one that
  passes far off or beside sends less (B115, `StormSwell`). The swell dial scales
  it too. Not the **swell** that runs from one quarter all the time.

**Turn** (of the old song)
: The one place in its tune nobody forgets (#1628): after "up", a short silence, then "inside" on the one note heard
  nowhere else (`OldSong.Turn`). A **line** of the song here is one of its four sung lines, not a line of talk.

**Storm's wall**, **push**, **eye** and **tail** (of the great storm that ruins the village)
: The storm's shape (#1648, `StormShape`). Its **wall** is its front edge: rain and wind from the cloud to the sea, seen
  coming. A **push** is a minute of its full wind, with a **lull** between each two; not a **gust**, which lasts seconds.
  Its **eye** is the still middle, with open sky and a ring of cloud; after it the wind comes back from the other side.
  Its **tail** is the end, where the wind dies before the rain. The **late one** is the old person still at home when the wall strikes.

**Strake** and **wale**
: A strake is one line of planks along a hull from end to end (B268); a wale is a thicker strake that stands out
  from the others, a dark band along her side.

**Strain**
: How hard a part is working: its load over what it can take. At 100% it
  breaks (D9), and a creaking mast or beam is the warning.

**Strewn**
: What a player held when lost at sea, lying on the beach where they come
  to (B57): on dry sand above the high water, 5 to 40 m from them and 3 m
  apart, to be picked up again. Which are lost and where the rest lie come
  from the seed, the place and the things (no chance); a part of the raft or
  the village's new mast is never lost.

**Sun board** (proposed, H01, H04), its **day's line** and **notches**
: A wooden disc with a pin standing in its middle, made by the village and held level in one hand (step 3 of D16).
  Through the day the end of the pin's shadow runs along one line carved in it, the **day's line** (straight, while the
  game has no seasons); turned until the shadow ends on the line, the disc lies the same way round every time. A
  **notch** is cut in its rim ashore, toward an island in sight, and points the same way again out of sight of land. It
  says which way, never where you are, and nothing at noon, under cloud or at night (the **pole star**'s time). On paper
  (P2) it turns in a **deck** of 60 **marks**, counted like a clock's minutes from the bow. Not the notch the sea cuts
  in a cliff (C184).

**Supper** (a village's; proposed, #595)
: The meal a village has together out of doors at dusk, and its middle: a fire with a pot over it, a household's cloth on the
  ground, or a long table. In code `Supper`, its fire `SupperFire`; the bread and the dish are its people's own.

**Swell**
: Long, low waves from weather far away. They can arrive before the wind
  does, as a storm's warning sign. On open water it runs from one quarter, turning
  only slowly, about 1.2 m high and 100 m long, so a crew can hold a heading by it:
  the raft pitches with it ahead and rolls with it abeam (H02). The **swell dial**
  (`swellStrength`, B119) scales its height, its length kept: 1 as made, 0 none
  (the sea only as the wind makes it).

**Swell's lee** and **bent swell**
: Downswell of an island the swell is much lower (its lee, a few kilometres long,
  longer the wider the island); to either side the swell bends round the island
  and crosses the open swell, a lumpy pattern fading with distance (B114,
  `SwellBend`). Felt before the island is seen. Not the **lee** of the wind.

**Test project** (of the core) and **the rest**
: One project of the core's tests a module (T104, `core/Tests.<Module>/`): the test files `core/Tests.props` lists for
  that module and the game's files of the modules it names, so a test that reaches past them fails to build. **The
  rest** (`core/Tests/Tests.csproj`) runs every test file the core builds that no row names, so a file added on
  another branch still runs once. `docs/work/test-projects.md`.

**Test scene**
: One section of the scripted run: a boat, a place, a wind and what is done,
  with its own line of numbers.

**Tell-tale** (proposed, P13, #1175)
: A short wool yarn tied on each face of the sail near its front edge (its luff). Both stream aft when the sail is
  set right; the lee one lifts and curls when it is hauled in too hard, the windward one when it is eased too far.
  Read by eye, never worked (D7).

**The start**
: How every new game begins (D16): the crew shipwrecked on the starting
  island, with a raft to build from what washed up and the village's smoke to
  steer for.

**Third person** and **first person**
: How one's own view is drawn, a setting in the menu (B244, `Settings.ThirdPerson`). First person: from one's
  own eyes. Third person: from about 3 m behind and a little above one's own body, looking the way the eyes look,
  pulled in when a wall, a sail or the ground is in the way, and never under the sea. Only the picture moves: what
  is looked at, taken hold of and aimed at is the eyes' in both.

**Canoe yard**
: Two trestles on the sand beside the village's dock where the village builds the canoe (B153, `Land/CanoeYard`) from two timber logs and five lumps of resin brought to its shore: hollowed, shaped, sealed and launched over game hours. The **village canoe** it launches is the crew's to sail.

**Timber log**
: A loose thing for both hands (B152, `Land/Haul`): a 6 m length of trunk, 0.6 m across and 240 kg, lying beside each windfall on the forest island's logs' slope. One player alone drags it, one end in the hands and the other trailing on the ground, at 0.3 of walking; two lift it, one at each end, at 0.75; in the water it floats, and a swimmer swims with it. Let go looking at it from aboard, it is **towed** astern on a 5 m line (slowing the boat and tugging at her stern in a sea); taken from the water or the land, it is cast off. Two logs build the canoe (B153).

**Timber tree**
: The forest island's tall straight trees (B150, `ForestTrees`): grey trunks 25 to 35 m with buttress roots and a high dark canopy, close on the slopes and closest in the valley; a hull's trunk for the canoe. A fallen one is a **windfall**.

**Tug rope**
: A 14 m rope of coir lying on the village's beach with a red rag at its middle, a log across the sand at the middle
  line and a stake 2 m to each side (G8, `Games/TugOfWar`). Two sides take it and haul hand over hand; a stroke in
  time with a teammate's counts half as much again, and hauling fast tires you. The rag past a stake wins it for
  that side; a side letting go all at once tumbles the other back; after 90 s the side the rag is nearer wins.

**Camp's lamp**
: A lamp left hanging on a stick at the camp on the island one wakes on (`-first-lamp`, `LandPlan/FirstLamp`), a loose thing for one hand: cold while it hangs there, burning by night once somebody has taken it. Let go at the bare
  pole at the raft's stern, it is the raft's lamp. A crew that comes home without it is lent one, as before.

**Handhold**, **palm** and **lowering over** (a body in a cave)
: A handhold is a line a place lists as something a hand can close on: a ledge's lip, a rung, a root; a friend's held-out
  hand is a palm. Lowering over is taking an edge at one's feet and letting oneself down to hang from it (`Play/Cave/CaveGrip`, `CaveHands`).

**Torch**
: A stick with a burning head, a loose thing for one hand (B83). Two stand
  on the village's dock head, lit from dusk to dawn while they stand there,
  and four spares on a rack by the village's fire. A lit one lights the
  ground and water round it at night and its flame leans with the wind; it
  goes out at once in water and dies down in rain, and is lit again held to
  the village's fire or to another burning torch (`Land/Torches`).

**Lidded lamp** (`-a-lamp-with-a-lid`)
: A clay lamp with a pane of horn and a lid, held in one hand while the other is on the lid (`Land/LidLamp`). It burns by itself, in rain too; water
  puts it out. A **wink** is its lid turned over and back. Nobody gives a code for it: crews make their own.

**The shy** (the coconut shy)
: Five coconuts sitting in cups on posts 1.2 m high on the village's beach, 8 m from a throw log (G11,
  `Games/CoconutShy`). In a round each player throws three, in turn in the order their ribbons were tied; most
  knocked off wins. One knocked off by a wave or the wind is no one's. At the end the shy stands them back up.

**Footprints**
: The prints a player's feet leave on a beach's sand, a stride apart, left and
  right in turn; every player sees everyone's. The sea takes a print the
  moment the water reaches it; one it never reaches fades after five
  minutes (B94). For looks only, not saved.

**Sandcastle**, **mound** and **mould**
: Play on a beach (B99). An empty hand held on the sand scoops a **mound**
  there, a scoop at a time, up to a low heap 0.36 m high; a **mould** (a small
  carved wooden bucket, a loose thing for one hand: one by the village's dock,
  one by the wreck) let go looking at a mound stamps a **sandcastle** on it,
  and lies beside it. Walking or jumping into a castle knocks it down to its
  mound; the sea reaching a heap knocks its castle down and wears the mound
  away. Every player sees them; they are not saved (the moulds are).

**Down at the sand**
: Crouched or sitting on sand and looking down at it within reach (B216, D7's amendment): you kneel to it
  and the sticks move your hands over it instead of your feet and eyes, as holding the tiller makes the
  stick steer: the move keys (the left stick) the left hand, the look (the mouse, the right stick) the right.
  A hand closed takes a **handful** (a fixed amount, D2) and opened pours it; open, it pushes the sand
  ahead of it; a quick tap pats the sand firm. Standing up (a jump, or the rest key to lie back) gives the
  sticks back.

**Drum** and **echo**
: Two drums by the village's fire, a log drum and a skin drum, each struck by a closed hand; the middle of the face
  sounds low and the edge a high slap, so two drums and two hands make four tones (G16). **Echo** is their game
  (G15, `Games/DrumEcho`): a leader plays a phrase of up to eight strokes, ended by a second and a half of silence,
  and each other player plays it back in turn; a wrong tone or a gap out by more than 15% (or 80 ms) puts that player
  out, the lead passes round, and the last one in wins.

**Soft sand**
: The beach's sand near a player, about 16 m round them, that takes the shape of what touches it (B209):
  a hand scooping digs where it reaches and heaps the sand it moves, feet press prints, a hull run up the
  beach ploughs its keel's line, and any slope steeper than sand stands slumps to it. Left behind, it sets
  into the beach as it was and is still there when you come back; the sea smooths what it reaches. Down at
  the sand the hands work it themselves (B216): pushed through it, closed on a **handful** and opened to
  pour it, patted firm. Sand is moved, never made or lost. For looks only, on each machine from what it
  already knows (and where each player's hands are on it); not saved.

**Weavers' week**
: Weavers weave only the flax beyond a week of what their settlement uses (K27), so a settlement keeps flax for its
  lines and for a crew to buy; before, they wove it all and the world had none by day 10.

**Reserve** and **spare** (a chest's)
: What a settlement's chest keeps back (K28, `Economy.Reserve`): three quarters of the coins its people started
  with. Only the coins above it are **spare**, and a settlement buys (from a crew or a trade ship) and pays an ask's
  coins only from its spare; a market that has spent what it can spare says so and buys no more until coins come
  back to it.

**Paid in kind**
: An ask offered within its giver's means (K28, `Economy.Offer`): its coins are at most a fifth of the giver's
  spare, and the rest of the job's worth is paid in the giver's own goods that keep (beyond a week of its need), at
  their worth; what even those cannot cover is not offered. The board shows the pay as offered, so a poor village's
  ask reads "45 bronze and 30 salt".

**Market run** (home's)
: An ask on home's board for a crew in the ship only (K23, `MarketRun`; the user, 2026-11-24: "home's export is
  sailcloth"): take up to ten of each of home's **spare goods** (those that keep, beyond a week of its need: its
  sailcloth, flax, salted fish) to the settlement within 40 km that can spare most coins for them, and sell them there.
  Home keeps three quarters of what they fetch; the crew is paid the quarter. What the market cannot pay for goes back
  to home's chest.

**Uphill share**
: What a cell of grass or brush above a burning one is owed each tick, more the steeper it rises and the more readily it
  catches (#1621, `UphillFire`); when it adds up to a whole, the cell is lit. It makes the valley isle's fire race up a
  hill, so below a fire is the safer place to stand. Counted, never a chance.

**Upkeep** (of the works) and **standing idle**
: Each built village work owes its keepers a hundredth of what it cost each day (K28), paid into the village's
  chest; owed more than five days of it, it **stands idle** (no smoke, the loom still, the shed shut) until paid up,
  and is never lost. Since K29 a crew's day-by-day costs (upkeep, a boat's wear, wages, food) come at **a quarter of
  the rate** (`CrewCosts.Lighter`): a game day passes in about five of the player's minutes while hurried, and at the
  full rate those costs came four times as fast as the pay.

**Wear** (a boat's)
: A boat in use wears (K28, `Wear`): a shipwright's hour a day for each size of her (the ship three), paid at any
  port with boatwrights into its chest; left unkept, every sixth day of wear opens a hole in her.

**Orders** (a rich chest's)
: A settlement whose chest holds more than its people started with spends the rest (K28, `Economy.Orders`): each day
  its trade ships carry it up to a cargo of what it lacks most from the port at the lane's other end, paid at that
  port's price into that port's chest.

**Ledger**
: The economy's book of coins moved (K28): who paid whom and what for, so the flows between the crew, each
  settlement and the trade ships can be read. It only counts.

**Played crew** (a crew played by the core)
: A computer crew that plays the gameplay loop in the core with real minutes (K09, `PlayedCrew`): it sails at its
  boat's speed, meets the weather's storms, lands, loads, fishes and waits, takes asks and carries cargo, pays its
  way and saves for the canoe, the ship and the village's works, so the hours to each and the coins earned a minute
  can be read. Its hours are counted two ways: the **player's hours** (a passage hurried or a wait rested through
  takes a quarter of the time the world's clock shows) and the world's clock's own. It is a measuring tool, not a
  player in the game.

**Weapon**
: A thing a hand holds to fight with (D24): a boat hook, an oar, a harpoon, a
  club. Holding it decides what the hand does, as with any held thing (D7).

**Heave**, **pulled up** and **half in the water**
: A raft on the sand (#1705, behind `-pulled-up`). Two hands on her and a walk heave her: she comes in tugs, the sand
  hissing, a groove behind her, quicker with two and slower with wet logs. Pulled up is when her lower end lies clear
  of the wash: she drops into place with a thud, the hands come off, and only hands move her again. Half in the water,
  each wave that lifts her knocks her logs and slips her a hand's breadth, a minute at least before the sea has her;
  then she goes **round** the island's shore to sand one can walk to, her sail loose.

**Harpoon gun**
: The ship's mounted weapon (D24, B297): a big crossbow on a swivel at her bow, taken by a hand as the wheel is
  and turned by where its holder looks. The other hand closed fires its harpoon (5 kg at 40 m/s, falling as a
  thrown thing does) on a 60 m line; struck into something, the line is a stiff damped spring between the bow and
  the harpoon, pulling both, so a big thing tows the ship and she heels toward it. The other hand closed again
  cuts the line; held while empty, the gun is wound and loaded again in about 10 s.

**A thing between two** (`-between-two`, off), its **keeper**, **handing over**, **catching**
: A thing two players may both have their hands on (#1782, `Between/`): taken out of a friend's hand at arm's length by a hand that closes on it, thrown
  by the hand that holds it (held longer than a tap, farther the longer, as a charm is) and caught by an open hand that closes as it comes; a long one
  is carried by an end each. The keeper is the machine that answers who has it. The first two are the **hot coal** (from a fire to the cold **beacon**, a
  cone of poles that burns once it is there) and the **long mast** (through a grove to its two **crutches**; a palm knocked drops a nut).
  With the same switch every loose thing goes by it. The **hoop** on home's beach is a mark to throw at; the **bucket**, the **basket** and the **egg** lie by it.
  A fish **slips** out of the hand until it has been caught three times.

**Throw**
: A thing in one hand thrown along the look (G10, `BoatPlan/Throwing`, shared with the harpoon of D24 and the
  harpoon gun's flight): the other, empty hand closed winds it up while the aim ring fills over a second, and
  opening the holding hand throws it as hard as the ring filled, at most 14 m/s for a 1.5 kg thing. The same wind-up and look give the same throw; letting
  go with no wind-up is the plain drop.

**Wash lines** and **berm**
: The marks the sea leaves on a beach (B207): faint ridges lying along the shore where each wash stopped
  and dropped its sand, close and sharp low down and wider up the dry sand; the **berm**, a soft step at
  the top of the highest wash; and small ripple marks in the wet sand below.

**Tide**
: The sea's level rising and falling on a fixed schedule. A gap in a reef may
  be passable only near high water; **slack water** is the still time
  between.

**Twilight**: **civil**, **nautical**, **astronomical**
: The light after sunset and before sunrise, by how far the sun is under the horizon: to 6 degrees (civil: no
  shadows, light enough to read), to 12 (nautical: the steering stars are out while the sea's line still shows,
  the time for a star sight), to 18 (astronomical: the line is gone). Today it passes in about 20 seconds of play
  from sunset to 6 degrees down (P14, #1178).

**Tundra ground** (a biome test ground), and its **ice-wedge polygons**, **thaw ponds**, **pingo**, **beaded stream**,
**braid plain**, **bars** and **frost boils**
: The tundra's test ground (C143's biome test grounds, `TundraGround`, `TundraGroundScatter`): a low arctic plain 400 m
  square, no seed. **Ice-wedge polygons**: the plain cracked by frost into cells 10 to 30 m across, each bounded by a
  trough over an ice wedge, a younger crack across some meeting the older at a T; **low-centred** where wet (rims either side of the trough, a wet or pooled middle),
  **high-centred** where the wedges have thawed (deep troughs, a dry domed middle). **Thaw ponds**: water in hollows
  where ground ice melted, long across the wind, each at its own level, their shores **scalloped** (bay after round bay,
  a point of land between each, where the shore thaws back a polygon at a time). A **pingo**: a steep cone of ground
  pushed up by ice in a drained thaw pond's basin, its summit a **crater** where the ice core has thawed, cracked as the
  ground stretched over the rising ice; an old one collapses to a ring round a pond. A **beaded stream**:
  a small stream running along the troughs, its pools (beads) where they meet. A **braid plain**: a meltwater stream's
  gravel floor, its channels splitting and joining round **bars**: banks of gravel standing out of the water, each long
  along the flow, blunt at its head upstream and tapering downstream. **Frost boils**: bare round patches of earth the frost churns up,
  stones pushed to their rims. Its covers: moss, **lichen** (pale, on dry ground and gravel), **sedge** (grassy, wet
  ground), shingle, sand, earth, mud, snow and water.

**Tag** and **home free**
: Hide and seek's two ends for a hider (G4, `Games/HideAndSeek`). A **tag** is a seeker's empty hand closed on a hider
  within reach; the tagged hider wears a sandy handprint on the back and sits by the post. A hider who strikes the
  post before being tagged is **home free**. Out of bounds (off the home island, aboard, or 30 m out to sea) is as good
  as tagged. Those home free win; if none got home, the last one tagged does.

**Valley isle** and **the isle's file**
: The 5e game's spell valley on its island (3 x 3 of its world squares, about 2.6 km across), brought into the boat's
  sea (I18 to I27). **The isle's file** is the island file the 5e game makes of it (`island.json`, `island.bin`: a
  height and a ground look a 1.5 m cell), copied into the boat checked by its hash (I20,
  `unity/Assets/StreamingAssets/ValleyIsle/`). The **valley** is the middle square, which plays as the file has it. The isle
  stands 12.25 km north-west of home in every world (D55), its landing the valley's south-east beach.

**Village**
: Home: the players and the villagers, who work while the crew is at sea
  (D6).

**The village's people** (#1556)
: The 24 people of the starting village's plan, home by home with their trades, and the day they keep
  (`TalkTowns.Home`, `CityDays.Villages`, `docs/design/cities/home/`). **The round** is everyone at the fire of an evening,
  on mats laid between its log seats, which are left for the players; **the shade** is the roof over the loom, where the
  old sit at noon.

**The village alive**: an **act**, a **beat**, a **post**, a **circle**, the **near**, **baked** and **plain** (#149)
: What a village's people do at each moment (`VillageLife`), by the clock and the seed alone. An **act** is one thing a body
  does (drinking on a seat, mending a net). A **beat** is six seconds, shared by a place: in each, no two there do the same act.
  A **post** is where one of them is for a part of the day, which way they face and the few acts that belong there. A **circle**
  is those who talk together: one speaks, the others look at them. They are drawn three ways by distance: **near** a whole
  body, **baked** one cheap body with its act read from numbers, **plain** the **crowd**'s old shapes.

**Everybody in one mesh**: a **slot**, a **row**, a **set** (#607)
: How a crowd is drawn in a few draws (`CrowdTogether`). A **slot** is the room one figure takes in the crowd's one mesh; a **row** is the numbers that say
  who stands in it, where, and at what; a **set** is the slots that go into one draw: the picture, those who fade, the shades.

**A city's wardrobe**, an **outfit**, its **rare colour**, **blown** (#149)
: What the people of one great city wear: a **wardrobe** is its seven or eight **outfits** (one for a trade or an age: cut,
  colours, hat, feet, what hangs at the belt and what is carried), in `wardrobes.json` of #149's figures. The **rare colour** is the
  one few there wear. **Blown** is the shape of a skirt, a cape or a plume in a wind from the front, as **seated** is its shape on a seat.
**Making way**: **aside**, **behind**, a **sign**, the **way's ground** (#149)
: What a town's people do for a player who comes near (`PeopleMakeWay`), worked out by each machine for its own eye and laid over the
  clock's place for them. **Aside** is how far they have stepped off their way; **behind** is how many seconds they are late on it, having
  waited, and they walk a little faster until they are not. A **sign** is what they show of having seen you (a glance, a nod, a look back,
  a hand on a child's head, a lamp lifted, a call), a few at a time in a whole place (`WaySigns`). The **way's ground** is where they can
  stand to do it: the town's ground in small squares, each knowing how far the nearest wall or edge is (`WayGround`).

**Village works**
: The ladder of six things home builds when a crew pays coins and goods into them, each after the one below (K27,
  D6, `VillageWorks`): the **smokehouse** (smoke by the dock; fresh fish smoked into salted fish), the **loom house**
  (sailcloth drying on lines; each weaver weaves twice), the **signal fire** (a fire on the headland at night; a light
  to steer home by), the **longhouse** (a long hall and more people on the beach; room for twelve more, who come),
  the **shipwright's shed** (a slipway with a hull on it; mending at home in half the time) and the **dredged quay**
  (a stone quay; the ship lies alongside, and a trade ship calls on a lane to the nearest city). The coins go into
  the village's chest and the goods into the building.

**Wake**
: The ripples and foam a boat, an oar or anything dropped leaves on the water
  near you. Only for looks: it does not move boats (D12).

**Warning sign**
: What the world shows before a danger: white water before a reef, high cloud
  before a storm, birds before land (D2). Every danger has one.

**Wash up**
: What happens to a crew whose boat is lost: they reach the nearest shore
  with nothing. The **wreck** stays where it went down, to be found again.
  As built (B11): a player who is **lost** goes under as the screen goes
  dark, and comes to on the nearest point of any island's beach, a metre
  above the sea, facing inland, three hours later, holding nothing; the boat
  stays where it was. Since B57, half of the things they held (rounded down)
  are lost to the sea, and the rest lie **strewn** along that beach.

**Wet sand**
: Sand the waves have reached: darker and a little shiny where the water has
  just drawn back, drying back to pale over a minute or so behind the
  water's edge (B94). For looks only.

**Water contract** (the hull's water)
: What a hull asks of the water it floats in, and all it asks (R29, `Scripts/Faces/WaterFaces.cs`): the surface's
  height and the water's velocity under each of its corners, and where the water knows its **breaking crests**, how
  hard it breaks at a place, how fast its crests run, how high they reach over a gunwale, how fast they pour in, how
  hard they surge and how square a side must face them. The sea answers it; a test can hand a hull a made water.
  The hull's own tuning in the water is one value beside it, checked as it is set (`HullWaterParameters`).

**Wave charm**
: A small glowing blue stone a hand holds to raise a **rogue wave** (X23), held and cast as the **meteor charm** is:
  its ring, 24 m across, shows the focus where the wave will stand up (grey over land, where none rises). Off the
  wave's peg of a **charm shelf**.

**Wave master**
: The machine whose sums count for a domain's sea and its boats (D19): far apart, each player's own; together,
  one picked by a fixed rule (the host if among them, else the lowest player number). It runs the boats in its domain,
  their physics and their strikes on the ground and ice it raises round its own player (D19, amended 2026-12-16); a
  crewless boat in no domain sleeps where she lies. When two domains meet, the other side is eased onto the master's
  over a few seconds.

**Wave group**
: A few big waves travelling together. A rogue wave is one placed where seas
  cross (D12; not built). Built in X23 (`spells/rogue-wave.md`, `WaveGroup`): the meteor's ring wave and a charm's
  **rogue wave** are both a wave group on a ring, the meteor's running out from its middle, the rogue's running in to its
  **focus**, standing up there and running out past it; where two meet their heights add.

**Wave set**
: The sea's fixed set of waves for a seed. The weather changes how high each
  one is, never which waves there are, so the sea grows and turns smoothly;
  it remembers the wind of the last few minutes (D12).

**Wave bank**
: The waves a seed's sea will ever have (D12, R32, `WaveBank`): 13 open bands of 16 ways and 11 set bands of 32, each wave
  with its way, length and phase, made once for the seed and never changed, so any number of seas read one. The sea's
  waves now (`SeaWaves`, the **wave field**: which of the bank's waves are drawn, how high, their phases at the origin) are
  each sea's own and change every frame. Not the **swell**, which is a few waves of its own beside the bank.

**Way**: **main street**, **street**, **ramp**, **path**, **steps**
: A way cut into an island (D30): found where the climb is gentlest, winding and switching back, kept to its grade,
  cut into the ground or banked up; where it can't keep its grade it climbs as **steps**.

**Weather ahead**
: What the weather will do at a place from now on, at the world's pace,
  worked out the way the sky works it out (B43, `WeatherAhead`,
  `tools/measure/weather/weather.mjs`): when the wind passes each wind level, when a storm
  arrives and leaves, when the sun sets and rises. Nothing is rolled (D2), so
  every machine gets the same answer.

**Weather here and now**
: Everything the weather is where the eye is at one moment, as one plain value made once a frame (R09, D22,
  `WeatherHereNow`, beside the sky, `Sky.Now`): the wind felt and its gusts, the sea it raises, the first breeze and the first
  trip's gust, the cloud's parts, rain, fog and how far you see, the storm overhead and the nearest, the light and the
  air. The sea, life and the gust's shader globals read it (R04: `Sky.Felt`, `Sky.Framed`) instead of the sky pushing
  each its share. Not the **weather ahead** (from now on), nor `WeatherHere` (the sums it is made with).

**Weather cell**
: A patch of weather tens of kilometres across that drifts with the wind,
  builds into towers, and then becomes a **storm** or fades (D10).

**Wheel**
: What steers the ship (D21), on the wheel deck: a hand on its spokes turns the rudder, and it holds where it is left.
  Rowed slower than her rudder grips (B343), the wheel steers the oars too: turned, the oars on the side her bow turns
  toward ease, held at half over and backed hard over, and the rudder takes over as she gathers way.
  Since D51 (B359) the wheel sails her too: forward and back give her crew a **sail order** (furled, half sail, full
  sail), which they carry out on her halyards and sheets where it is seen, rowing her in a calm or a foul wind; let go,
  her crew hold her course.

**Whales' road**, **round** and **turning aside**
: Where the great whales swim (#1502, `-whales`): roads fixed by the seed through the deep water between the islands, each place on them
  passed at the same hours every day. A round is 190 s of a whale's breathing: four breaths and a deep dive with the tail lifted. She turns
  aside when a boat will be near her road: comes beside it, looks, goes under it and back to her road.

**Wheel deck** (quarterdeck)
: The ship's raised deck at the back, up the stairs from the main deck, with the wheel (D21).

**Wind belt**
: A band of steady wind lying east to west across the whole world, home too (W14's study, in the weather since W16),
  each a seeded width (the pace's `beltKm`) with a seeded wave in its
  edges: in turn a **trade belt** (from the east-north-east) and a **return belt** (from the west-south-west), with a
  narrow **slack** of light, wandering air at each edge. The belt's wind takes a share of the weather's own wind's
  place (the pace's `beltShare`; none in a storm). Read by the sky (W17): the belt's clouds in lines along its wind, a still bank of heaped cloud
  over the slack. At the world's edges the great winds take the belts' place (W26): the **trade wind** and the **ice wind**.

**Trade wind** and **ice wind** (the great winds at the edges)
: Winds laid by the world's heat at its edges (W26, D57), in place of the belts there, home's middle keeping its belts.
  The **trade wind** blows steady from the north-east toward the hot south, a little stronger than a trade belt, with no
  slack: whole from about 94 km south of the ice wall, coming in from about 74 km. The **ice wind** slides cold off the
  wall from the north, strongest just before dawn (a strong wind) and easing to a light one in the afternoon, whole
  within 3 km of the wall and gone by 18 km. Both take the belt's share of the weather's own wind (`beltShare`); none in a
  storm; a fog or a calm stills them as it does the belts.

**Prevailing wind**
: The wind that blows most at a place (#1745, `PrevailingWind`), the same in a world for ever: its wind belt's, or the trade wind's or the ice wind's at the
  world's edges, weaker in a slack. Not the weather's steering, which says which way the storms drift.

**Wind-pruned**
: What the prevailing wind has made of a tree (#1745, `WindPruned`, `-true-size`): on a rim high over the sea 3 to 9 m, its crown a flat, thick table that
  rises to leeward, its trunk leaning away from the wind; bushes and grass there lie in **cushions**. Behind a crest or in a hollow nothing is changed. So
  the trees of a cape say where the wind comes from, on a still day too.

**Wind cushion**
: A wood the prevailing wind has closed into one low, thick roof (#1745, `WindCushion`, `-true-size`): crowns that touch, broad for what they lost in height,
  no trunk to be seen, lying along the slope. A few old trees stand out of it bent, and more on rock, on a crest and on a cape's last metres.
  It belongs to the forest island and the made islands; home keeps its wood.

**Wind's sign**
: The few trees at the edge of home's windward cape that the prevailing wind has bent (#1745, `WindSign`, `-true-size`), the only ones on home: a crew passing
  reads from them where the wind comes from.

**Wind level**
: The wind's force on a scale of 0 to 6: 0 calm, 1 light, 2 fresh, 3 strong,
  4 gale, 5 storm, 6 hurricane. A storm's sea stands as high as a house
  (7.5 m), a hurricane's as high as a mast (13 m).

**Wind shadow** (experiment #1183, `-wind-shadow`, off by default)
: The **lee** of the wind behind a tall island (`WindShadow`): downwind of its high ground the wind falls away (to about
  a third within 5 to 10 island-heights, back by 26), gusty and turning at the shadow's edges, and the water in it
  smooth and pale, dark **cat's paws** (a gust's ruffled patch) along its edges. Beside the hill and through a gap
  between two the wind is squeezed and stronger. Not the **swell's lee**, which is the swell's.

**Falling gust**
: A single gust that drops down a steep lee side in a strong wind (#1183): its dark fan on the water runs out from under
  the cliff at 11 m/s, so it is seen before it is felt. One at a time from each hill, about one in 50 s.

**Windfall**
: A timber tree lying fallen on the forest island's logs' slope above the cove (B150, `ForestTrees`; 3 to 5 from the seed): the logs carried home for the canoe (B152).

**World's radius**
: How round the world is drawn (B175, `WorldShapes`, the pace's `worldRadiusKm`): the one dial that says how fast the sea falls away from the eye and so how far off an island sinks under the horizon. 2,000 km for a new game (since F01, kept by the user on 2026-11-24; the earth's is 6,371 km, which a save from before keeps); smaller hides low islands sooner; 0 draws the world flat. Only the drawing bends: the sea the boats sail on stays flat.

**Woven sail**
: The sail the village's loom makes from twelve bundles of flax (B10): half
  again the raft's own sail (18 m2 to 12), as tall and wider, on a longer
  yard. It lies rolled on the dock's head; carried aboard and let go at the
  mast it is fitted, and the sail the raft had is left rolled on the deck,
  to be put back the same way. It is stepped on a stouter mast, which holds
  it to wind level 5 and creaks before it breaks (B183).

**World's wrap** and **the seam**
: The world is 240 km around (40 of the islands' squares), east to west: sail
  east past the seam and you come back from the west, the same sea, islands,
  weather and storms, with nothing to see or feel there (W02, `World`). The
  seam runs north and south along a squares' edge, 117 km east of the home
  island and 123 km west of it. North to south the world is 120 km (20
  squares), an ice wall at its northern edge (W03: a towering ice cliff about 56 km north of
  home, the sea colder and a mist toward it; `IceWall`) and a sand coast at its southern (W04, not built yet).
**Yard's quote**
: What a great city's yard asks for the ship (#1654, `YardQuote`): the coins for the building, and a line for each good she
  needs, saying how many the crew brings and how many the yard sells from its **store** (timber, resin and sailcloth kept
  for ships, never out). What the crew brings comes off the sum, and the yard says how much.

**Zone**
: What a city plot is for and so where it goes (C30): waterfront, market, craft (by its trade), dwelling (by standing:
  high, middle, low), civic or sacred, store, garden or field.


**Fire's heat** and **the glow**
: A flame's colour and brightness come from one heat, as a hot body glows (X36): a dim red at its edge, orange, and past
  white at its core. **The glow** is the light that spills into the air round anything past white (a fire's core, the
  sun, lightning), so a fire at night is haloed; a white cloud or sail does not glow.

**Real set**, **fingerprint**, **bank** and **piece** (of a sound)
: A sound's **real set** is five or more free recordings of the real thing (CC0 or public domain), its ground truth
  (T181, D58); its **fingerprint** the few measures proved to hold a real set together and keep the known bad (a loop,
  a sound with no life, bubbles laid on) apart; a clip's distance from a set is how far its fingerprint lies from the
  set's middle, inside when no farther than the set's own farthest member. A **bank** is one clip of **pieces** cut
  from real recordings, which the mixer lays end to end, seeded, into the loop the game plays (`-sound-3`).

**Prototype line**, a **round**, what a prototype **owes**, and the **loop** (build, measure, learn)
: A **prototype line** is a branch for trying a look, named `look/<issue>-<name>` (#1542, `docs/work/prototype-mode.md`):
  there the lint's structure rules only count and warn (**prototype mode**); everywhere else, and always at the merge, the
  **full lint** holds them. A **round** is one try on it: a change, built and looked at, committed as `#<issue> round <n>:
  ...`. What a prototype **owes** is its tidy-up: a prototype whose code came to `develop` behind its switch, off by
  default, has a line in `tools/work/prototypes.txt` (its switch, its experiment, its tidy-up's issue, the day it began)
  until the tidy-up is done; till then its switch may not go on by default nor its code lose its switch. The **loop** is a
  round seen as three parts: **build** (compiling), **measure** (pictures and checks) and **learn** (the wait until the next
  round begins, the looking and deciding); `tools/work/rounds.mjs` times each.

**The raft made**, a **step**, a **keepsake**, the **rack**, the **shelter**, **loose** and **lashed**
: The raft as her crew has made her into a home (#1656, `Scripts/Boats/RaftMade.cs`, behind `-raft-made`). A **step** is one of the eight
  things she can gain (`RaftSteps`): the mat and first box, the cargo **rack** on her starboard quarter, the **shelter** on her port
  quarter, the lamp, the fish line, the painted sail, the carved post and the small things. A **keepsake** is one of those small things
  (`RaftGift`), given by a city or a friend. A thing on her deck is **lashed**, and no sea takes it, or **loose**, and it slides once
  before a later sea takes it (`RaftSea`).

**Kept town**, its **isle**, and its eight **eyes**
: A **kept town** is a place of the list written whole in one file before the game runs (`town-keep`, `-town <place>`): its ground, its shapes, its
  lamps, its people by the hour, what feet meet, and where a player begins. Its **isle** is the island made for it, the ground it was drawn on let down to
  the sea at its rim (`TownSpots` says where it lies). Its **eyes** are the eight places in it where what it costs to draw is measured.

**A town's hands**, a leaf that **falls to**, a **keepsake** that sounds, and what is **owed** (`-town-hands`)
: A **town's hands** (`TownHands`) are what a hand or a foot can do in it, as data: its ladders, door leaves, seats and beds, what sounds and what
  can be taken. A leaf **falls to** when it shuts by itself with nobody by (a home's, the inn's); the others stay as they are put. What sounds and
  means nothing to the town is a **keepsake** (a child's drum, a dead ship's bell); the watch's bell, a square's drum and the storm's gong are not.
  A thing taken off a table and walked away with is **owed**: the town remembers, and asks for it first the next time one takes something there.

**The Bourne**, **mould loft**, **sheer legs**, **scourer** and **the white horse** (of the chalk city)
: In the chalk city's harbour quarter (`docs/design/studies/city-from-ground/quarters/chalk/`): **the Bourne** is the spring's stream in its
  stone channel beside the main street; the **mould loft** the shipyard's long upper room, on whose white floor a ship's ribs are
  drawn at full size; the **sheer legs** the two great spars lashed at the head that lift her timbers; **the white horse** the
  figure cut through the turf to the chalk on the hill, which sailors steer by, and a **scourer** one of those who keep it white.
**First walk**
: A stranger's first quarter of an hour in a town: from the quay to its great building, its best room and its highest place, and back another way
  (`tools/kit-bench/walks/<town>.json`, `docs/design/studies/walked/`). Every leg of it is proved by a body that walks the town as drawn.
- **Planted island:** an ordinary island of the island maker's raised with plants, ground and a footpath of its own kind
  (#202, `-island-plants`, off by default), where today it wears home's shore plants on painted ground. Each kind has
  something **unseen**, a plant from no other place, that means something once learnt: the **vane** (green downs), one tall
  leaf that stands with its edge to the weather, so a field of them points the way the wind blows; the **jar tree** (thorn
  scrub), a ribbed pot of a trunk with a tuft on top, standing where water is near; the **cradle** (bird mountain), stiff
  ribs grown into a bowl, with eggs in it; the **lampbell** (pine fells), an arch of pale bells in the deepest shade; the
  **raincup** (palm isle), a leaf like a dish with rain in it; the **cloud harp** (cloud jungle), a bow strung with wet
  threads on the side the clouds come from; and the **tide lily** (mangrove maze), whose cups all open at one height, just
  over the highest water. On the strange kinds the unseen thing keeps a rule too: the **crusted thorn** (salt pans), white
  flags of salt pointing to where the weather comes from; the **frost fern** (ice), growing only round a breathing hole; the
  **lightning tree** (glass dunes), only on rises, where lightning comes down; the **ring flower** (ash garden), red where the
  ground is hottest and violet where it is cold; the **iron beard** (lodestone red), sand in spikes that lean to the stone at
  the top; **air kelp** (whalefall), standing only where a whale lies; the **breathing hole** (sleeping giant), with bare
  skin round it; the **sea fan** (risen reef), standing flat to the weather; the **bitten cap** (mushroom wood), safe because
  snails eat it, and the **whole cap**, which is not; the glowing moss that keeps to the footpath (lantern moss); the
  **silver culm** (singing bamboo), only on the weather side; and crystals that deepen toward the island's heart (geode).
- **Hearth:** an old ring of stones, a seat and a **wind wall** on a planted island, always in the lee near a landing: a place
  for a night ashore.
- **Great thing:** the one thing of its kind at a strange island's view, set so a climber comes up facing it.
- **The island of dinosaurs in play** (K44, #1634, `-dinosaurs`, off by default): a **herd's street** is the worn way as wide
  as a street a herd of long-necks keeps to between its water and its **stands** (the places it browses and sleeps); a
  **stripped tree** is bare as high as a long-neck reaches; a **snag** is one eaten to a pole; the **hunt** is the pack's
  clicks, silence and rush, run by one machine and **told** to the others; the **camp** is the old crew's fire at a landing,
  inside the round the pack keeps off.
- **Animals ashore:** the twelve that move on a planted island (#246, `-animals-ashore`, off by default): crab, gull, goat, goose,
  rabbit, puffin, fruit bat, frog, firefly, lark, deer and seal. Each tells a crew something (its **sign**), has one way to
  safety it flees by, and lives in a **company** (a herd, a warren, a tree of bats) at one place by the hour.
- **Sea lion:** a bull and his company lie at the water's edge of about half the islands with a shore (#1782, `-sea-lion`, off by default); on its
  **days**, told by a head in the water off the landing, one comes to a raft left on the sand and lies on her two oars. It **minds** noise and
  nearness and follows the loudest; it **blows** when it is out of breath.
- **Hush:** all at once nothing sings: a hunter is moving near. Built, and made by nothing until the hunters come.
- **Village animals:** the ones people keep (#99, `-village-animals`, off by default): at home the old yellow dog, hens and a cock, two
  goats on ropes, the growers' pig and nobody's cat; on the farms of the nine peoples one kind each.
- **Errand:** what calls one of them from its day a while (a fish laid down, a hand letting it go) and brings it back to it.
- **The dog's visits:** how often somebody of the crew has come near the old dog after being right away; from the fourth he gets up for them.
- **Hens out in the dark:** the three hens of the boatwrights, once, on the first evening a crew is about at home (`-first-evening`, off): their pole slips and they run into the night. A hen **stares** at a lamp
  that is held still, takes **fright** at everything else that comes near, and **minds** a lamp close by while somebody has her in their arms (`HensOut`).
- **Last boat, the:** the canoe of old Neth, late on an evening at home after the first (`-last-boat`, off): he lies outside the reef and **has the line** when two lamps stand one behind and above the other for him, comes in along it,
  and **refuses** one that leads onto the reef (`LastBoat`).
- **Night waits, the:** the deep hours of a night going by at a third of their pace while a crew is at the hens or the last boat, at most six minutes a night; the nights after give it back, a little faster (`NightWaits`).
- **Roped goat:** the one goat of a herd with a rope's end round its neck, which a hand can take and lead.
- **Home planted:** the home island's hill and woods as **six places** (#202, `-home-planted`, off by default): the shore, the
  **grove** (breadfruit behind the huts), the **gardens** (two beds, forty-two rows of taro), the **old wood** (where the stream
  comes down), the hill's **weather side** and **lee**, and the top. The **tall breadfruit** is the one Kas climbs, the tallest tree
  on the island; the **uncut tree** is the one in the old wood nobody has felled; the **seat** is the stone at the top worn smooth;
  a **sight** is a line nothing may grow into, from the top or a bend of the hill path to the one thing it shows.
- **Path marks:** what people have left along a planted island's footpath: a **cairn** beside it now and then and a tall one
  at the view it leads to, a **step log** let in across it where it climbs hard, **laid branches** over a wet place.
- **Wood voices:** how what grows near you sounds in the wind: leaves hiss, needles sigh, fronds clatter, dry grass whispers.
- **Light through the leaves**, **sun's spots**: a leaf between you and the sun glows yellower than its face (`-leaf-light`, #1122); under a tree the sun lies in small
  spots that sway with it.
- **The cay made**, the **rag**, the **clover knot**, the **lying palm**: the starting island made as a place (`CayPlan`,
  behind `-cay-made`, off). The **rag** is what is left of the wreck's sail, half an orange sun on it, seen from all over the
  cay and half way home. The **lying palm** fell and grew up again; the days somebody spent here are cut in it. The **clover knot**
  is a knot of three loops with one saffron tail, left there by whoever it was; the first landfall's stall is to show it again.
**Small place** and the **mark on the brow** (of the ordinary islands' homes)
: A **small place** (`SmallPlace`) is a farmstead, a hamlet or a small village on an island as the game draws it, stands a body on it and
  lights it, whoever's it is. The **mark on the brow** (`HomesBrow`) is the one tall thing a farmstead that lies behind its hill raises where
  the sea sees it: the bone people's two ribs with a red hide, the chalk people's white pillar with a black head, the lashed ships' mast
  and old sail.
- **One's own body, its felt numbers** (`-one-body`, off by default): how the player's own body walks, jumps, climbs, swims, dives, rests and hangs
  on, by one rule in the game and on the walking page (`Play/OwnWalk` and its kin). `BodyNumbers` are the game's as they are, `BodyFelt` those felt out
  by walking with them. A **late jump** is one asked for a moment past the edge, an **early** one a moment before landing.
- **The ship on the slip** (`-ship-on-the-slip`, #1655): the crew's ship seen growing in the city's yard. A **day's work** is an
  eighth of the way from one piece to the next, shown only when nobody has been looking. The **props** are the poles under the turn of her
  sides, her **cradle** the timbers she goes down on, the **legs** the yard's crane of two spars, the **loft's floor** the black boards with her
  frames chalked on them in their true size.
- **Tally:** one of the five split sticks on the wright's bench, a notch for a gold and a nick for a silver; paid, it is cut through.
- **The launch:** her going down the slip, once. The **last wedge** is what held her; the wright gives it to the crew.

**The Tied**, the **tell**, a **first line** (of the city above the clouds, proposed)
: The people of the peak call themselves **the Tied**: everybody wears a harness and is tied to somebody. The **tell** is the strip of cloth at the crown of every cap, which shows
  the wind. A **first line** is the blue one a child is tied by, kept for life; blue there is only for what must be found again. The dead were **let go**.

**The Lip**, the **wing of sailcloth** (or **wing**), its **rack**, **bar** and **ribbon**, **the nets**, **the white** (of the city above the clouds, proposed)
: **The Lip** is the ledge of boards off which one flies. A **wing of sailcloth** is cloth on two bent poles that one person hangs under and steers by their own weight; two lie folded on their **rack** behind the Lip,
  lent to whoever comes. The **bar** is what the two hands hold, the **ribbon** the blue strip before one's eyes that streams to the high side of a turn. **The nets** catch whoever flies back into the rock over the cloud.
  **The white** is the inside of the cloud, where one no longer knows level from leaning.

**The shell**, **lids up** and **lids down**, a **wink** (of the town in the hollow, proposed)
: The **shell** is the stiff white collar behind the head that throws the shoulder lamp's light on its wearer's face and brings a whisper to the ears. **Lids up** is evening, when the lamps
  are uncovered, **lids down** the time to sleep. A **wink** is a word said with a lamp's lid.

**The peak**, **the hollow** and **the deep** (proposed, D67; `studies/three-cities-in-the-voyage.md`)
: Three cities in every world beside the five great cities, and none of the song's: above the clouds, inside a mountain, under the sea.
  Each has a **first proof**: the one small thing a hand can hold that turns what somebody said into a place. A **drowned bank** is a reef whose top never
  comes near the air; the deep stands on one.
  Where the peak stands has two settings: **near**, some 53 km from home, and **far**, some 112 km (`studies/three-cities-have-a-place/`).
- **Tomorrow's kite:** the small kite the peak gives. Held in a hand it stands in the wind that will blow there one day later (`Sky/TomorrowsKite`;
  `studies/tomorrows-kite/`). Its maker calls it **the blue one**, or says that she is **early**; the pale one beside it stands in the wind there is.
- **Water gate:** the hollow's easy way in, a channel with a bend that shows only from inside.
- **Brought by hand** (`studies/why-one-goes-back/`): what a crew lays down in one of the three, and what stands there from then on. There is no list of it: a place stands empty, and
  somebody holds both hands out beside it. **The crew's book** (`CityBook`) keeps it, and the **marks** (`CityMarks`) are what one sees of it.
- **The glass:** a small bell of glass over a flame, by which the people under the sea take it from the diving bell and keep it burning.
- **Given back:** what the sea has taken from this crew, tied to the anchor's line in the morning with a bow. Nobody is seen doing it.

  To **hum back** (brief 351, proposed) is a hand closed on nothing over one's own breastbone; two tones that nearly agree **beat**, and stand still when the note is in (`ThirdNote`).

**People of the reef**, their **pattern**, **reef hum** (of the city under the sea, `deep`; brief 317)
: The **people of the reef** live in the city under the sea: our height, two legs, long hands and feet with skin between, a crest. Their
  **pattern** is their family's, on the skin, made from its seed; what they feel runs over it. The **reef hum** (`ReefHum`) is the other half of how they speak:
  low beats on steps, near and wide. A **bell of air** is what they fill for us to breathe in; the diving bell is ours.
  The **free note** (brief 336, proposed) is the third of a family's chord, which one leaves out and whoever answers puts in (`ReefSpeaks`).

**Basket**, **barrel**, **pitch**, **landing** and **brake** (of the lift to the city above the clouds)
: A **basket** goes up when water is let into the **barrel** at the other end of its rope, and down when it is let out. A **pitch** is one basket's rope, from its foot to its head; three lead from the harbour to the town. A **landing**
  here is the shelf in the wall where one pitch ends and the next begins (not a quay landing). The **brake** is the lever in the basket: no hand lets it run, one slows it, both stop it (`BasketRide`).

**Held fast**, **set free**, **firm place** (brief 446)
: Somebody on foot is held fast when for ten seconds of their own trying they have pushed four clearly different ways, jumped twice and not come half a metre. They are set free: the grey closes for a breath, as over the
  edge of the city above the clouds, and they stand on the last firm place, where they last walked freely, with what their hands held. A rope, a net or a cave's squeeze that holds one on purpose is not being held fast.

**Old arm**, **apron**, **river's trees** (of the Valley Island, #1770)
: An **old arm** is a bed the river has left: a damp winding hollow in the meadow where rushes and willows stand (`ValleyFloor.Arms`). An **apron** is the slope of what came down
  a mountain, laid at its foot in lobes that run out onto the level (`ValleyFloor`). The **river's trees** are the alder and the willow, whose feet stand in the wet.

**Sleeping hill**, its **back**, **tarn**, **holes**, a **blind valley**, the **bar** (brief 407, proposed)
: A kind of island: a table of old limestone laid flat in thick beds, two to five kilometres wide and up to a thousand metres high, with great pale walls all round, a top that steps down toward a prow, and a lone tower before it. Rain takes the
  lime away in the cracks, so it is hollow: a **hole** is a round pit where the rock has fallen in, a **blind valley** one that runs down into a hole and no farther, and what sinks there comes out
  at the foot as a spring. The **back** is its flat top, the **tarn** the brown lake on it. The **bar** is the bank of shingle that keeps the river's cove four metres over the sea. The greatest
  one holds the city in the cave; the others hold a cave and nobody.

**The crew's wall** (`-our-shelf`, off; brief 600)
: The crew's own place at home, by the way from the dock to the fire: a low roof on posts, three boards and a row of pegs, bare on the first day. What a hand puts there **rests** as it was put (`WallRests`), and nobody counts it.
  Somebody of home who stops there may take a thing down and **put it back a little wrong**. **Taken up** is where, on which day and by whom a thing was first held (`TakenUpAt`); it goes with the thing, and what is asked of it by the fire comes from it.
  A **shore stone**, the **straw hat** and the **broken-off mast** (`HomeFinds`) are good for nothing but to be kept.
  Its **wreck** is what the great storm leaves of it (`ShelfStorm`); the **mat** is where home's people keep the two or three things they took out of the wreck until there is a wall again (`ShelfKeeps`). A **far find** is a small thing that
  lies on one far shore and no other (`FarFinds`: the holed flint, the glass tear, the scratched tooth, the long feather, the block, the horse's shoe, the roof tile's end, the tusk).

**Plank walk**, its **footholds**, its **niche** and the **fog bell** (brief 700, proposed)
: A **plank walk** is a way of boards on beams let into holes in a sheer sea cliff, with a chain at hand's height (`PlankWalk`). It looks as if it would break and never does. Its **footholds** are the few steps hewn where the rock stands out,
  its **niche** the hollow halfway with a bench for two. The **fog bell** hangs at its end, for ships that cannot see the headland; no boat and no other path reaches it.

**The dam**, its **crest**, **dry face**, **overflow**, **sluice**, **gatehouse** and **drowned street** (`DamIsle`, brief 701, proposed)
: A wall of fitted stone across the one gap in a ring of hills, bowed against the lake it holds. The **crest** is the walk along its top, the **dry face** the side away from the lake, the **overflow** the stair of eleven great steps the lake's
  spare water goes down. The **sluice** is the gate low in the wall with its two **mouths**; the wheel in the **gatehouse** lifts it, and the lake goes down by what runs out (`DamWater`). The **drowned street** is what lies under the lake and comes up then.
