# The city of old ships by its own planner (#1794, brief 509, part B)

**It stands: 202 homes in 100 old ships and more families in boats, planned from the water it lies in, by one short file and one command.** Seen on the bench only. No Unity was here: nothing below was built, walked or timed in the game, and nothing in the game asks for it yet.

![the sheet: its plan with the reasons, what it promises, eight places by day and four at dusk](sheet.jpg)

## Look at these eight pairs first

Left, today's city of hulks at its own island in world 1. Right, this one. The same eight places.

![eight pairs](pairs.jpg)

Then what has no fellow today: the gate and the street through a dead ship; a hulk grown over with grass; gardens in old boats; the children's deck; the city from its walk ashore.

![six more places](more.jpg)

## How it is planned

1. **The water first.** For every place off the island: how deep, how much of the open sea's swell gets round to it, and from where. The oldest and greatest ship lies in the deepest quiet water.
2. **Rows of ships before and behind her, bows to the swell,** each row bent as the swell's crests are there. The outermost row is gutted hulls that take the sea for all the rest; the poor live in them and in the half hulls behind. The fine cabins are in the high sterns round the great ship.
3. **The landing in the lee,** where a ship comes alongside in 20 m of water. A basin beside it is the square of the small boats, with families living in them. Tar, smoke and nets are on a float of their own downwind.
4. **The ways:** the main street comes in through the stern of a dead ship and out at her bow, stalls between her ribs. Doors are cut in the ships' sides. Lanes 1.8 m wide run between two hulls. Planks go from deck to deck, and two gangways up to the market on the great ship. A walk on casks, 46 m long, goes ashore to the beach. No ladder anywhere.
5. **Five berths are kept for everybody:** two greens, two gardens, a deck for play.

## What was good in today's and stays

1. In the hand-laid landing quarter (`HulkLanding`, not in the game either) a street is a crack between ships' sides, 1.8 to 5 m wide. That is the city.
2. Doors cut in the ships' sides and sterns, each with a plank to it.
3. The great ship: the market lies on her deck, her mark sail is seen from the sea.
4. High sterns with fine cabins; half hulls, low and wet; hulls that burn, on a float to be cut loose.
5. A ship rides as one stiff body at her own height, and planks are laid from one riding ship to the next.
6. The ways over the decks, from rail to rail.
7. Lanterns, washing and sails over the street; red posts only on the way to her.
8. Who lives in which ship, with her rooms, her trade and her one dear thing.
9. In the game's own city: it floats off its island, bows to one side, with its breaking yard and its drowned bell.
10. Its reason for being: wrecks, moored side by side.

**What does not stay:** in the game the city is 200 longships of 14 m far apart along 7.9 km of walkway over open water. It has no street.

## Things move: how today's does it, and what this plan asks

- **Today nothing of the hulk city moves in the game.** Ships, walkways and decks are laid still. The hand-laid quarter has the sums for riding, and shows two still moments of them.
- **What carries people in the game is the ship they are aboard.** The player, and the village carried over the sea (`City/Game/AboardAlive`, `DeckWays`, `DeckSway`), live in the ship's own frame, worked out from the shared clock, so every machine has them in the same place and nothing is sent.
- **This plan keeps to both.** Each ship is one stiff body (`HulkLanding.Stand`); a street's deck is laid in sections that each lie on the sea; a plank is laid afresh between its two ends.
- **Nothing tears.** Asked at sixteen moments of the swell the place gets (0.7 m, of 2.4 m outside): 102 planks to doors and 11 from deck to deck hold up to 1.3 m; the ship over the street stays within 14 cm of it. The same three places on a crest and in a trough:

![left on a crest, right in a trough](crest-and-trough.jpg)

## What it took, honestly

| | |
|---|---|
| from nothing to the first sheet I would show | **about an hour** (08:57 to 09:55), and nearly all of it was the planner: 1,900 lines beside the hand-laid quarter's makers, which drew every ship |
| of that, the first pictures | after 16 minutes; the plan in grey after 44 |
| the recipe itself | 21 lines. **Nobody has made a second city of ships by it,** so how long that takes is not known |
| the command | 1 min 30 s with today's beside it; 6 s for the plan and its promises alone |
| five rounds | to 11:20. What each mended is below |

1. Rows and doors stood; streets were bare and the market hid behind its ropes.
2. The street through the ship, the basin with people in it, the ragged ends, lamps no longer white.
3. Today's city compared at its own island, not at one it was never laid for; its view "300 m out" really 300 m out; the sterns with lit galleries; the ship over the street riding with it.
4. Fewer and lower masts, so the great ship stands over the rest; greens, gardens and the play deck; the market seen whole.
5. No ship in the walk round the outside; a walk ashore, which today's city has and mine had not; the berths for everybody on the plan; all of it again with the other six kinds joined.

## Measured

- **What the game would draw:** 847 thousand triangles at the worst of 331 places on its streets, 172 of them the island's plants; 900 are allowed. Today's city: 1,382 thousand at its worst, counted the same way. The sun's shadows are in neither.
- To the middle door 192 m from the landing, to the farthest 320 m. 311 people out by day and 292 at dusk, none in the water or in a hull.

## What is weak

- **It does not suit every island.** Of six tried, three hold every promise, one has a single plank too steep, and two lie where the swell comes from two sides at once: there ships lie across it. The recipe names one that is right; the game would have to pass over the others.
- No smoke is drawn over the fires. From 300 m out the city is a low line with one tall ship in it.
- The walk along the weather side is bare. Of the ways over the decks each side has one end to come down by.
- It has one form: a great ship, rows and a landing behind. A recipe changes how many rows, who lives in them, how long and how round they are, what is kept open; not the form.

## What the game's world would need to take it

In this order; each is a task of its own.

1. **A switch, off, and its island.** The land-first cities' own door (`IslandMaker/LandFirst`, `ILandFirst`) hands over a `CityPlan`: streets on ground, plots, terraces. This is another plan (`HulkLandingPlan`: ways with heights, ships, planks). Either the door takes a second sort of plan, or a small one beside it does. The island wants the check that is here (`HulkPromises`), in the game's own wind: the bench's differs, as `docs/work/make-a-city.md`, step 9, says.
2. **It lies on the sea, not on the land:** the chart, the names, the lanes of the ships, the surf and the depth must know that this water is taken. No ground is changed.
3. **Drawn:** 100 ships at 60 m to 150 m whole and else in large parts, their lamps, and the rafts by the section; the drawn-many-at-once stuffs are the kit's own files, no new shader.
4. **Moved, each frame, near the player only:** the pose of some 20 ships, the sections of deck round them and the planks between, from the shared clock. Further off they may stand still. What it costs a frame has not been timed.
5. **Stood on:** a ship's and a section's solid moved with it, and a person carried by what is under their feet, as aboard. Stepping from one to the next is new: today one is aboard one ship or none.
6. **The people:** the crowd and the talk ask a `CityPlan` for doors, work and streets. Here the ways, the doors, the trades and who lives where are known (`HulkNet`, `HulkHousehold`), and need handing over in that form.
7. **What every great city must have:** where a ship is ordered and built (the breaking yard would be hers), the quay the lanes lead to, signs, the market's goods, a door that opens with rooms behind it. The rooms exist, as plans of the hand-laid quarter's ships.
8. **A storm.** Over 1.3 m of swell the planks to the doors would tear. The people would take them in and stay aboard: a warning one can learn to read. That is a decision about play, and nobody has made it.
9. **Saved:** nothing of the city itself, for it comes from the world's seed. A boat made fast at its landing must find it again.

## Checked

- `core/Tests.Hulkcity`: 18 tests pass, among them that a way taken out, a ship in a street and a heavy swell are each found. With `feature/more-city-kinds` (4dc73a14a) joined: its own 106 tests pass, every assembly compiles for the Editor, Windows and the Mac, the lint has no errors, the browser runs the planner.
- **Red, and not from this work:** `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` and `ALooksColourIsItsPaintingsMean` failed before it began. `EveryCitysEveryRecipeIsDrawnInItsOwnLooksWithinItsBounds` came in with `feature/more-city-kinds` and fails there alone too: the salt city's wind pump reaches 9 cm outside its bounds. Left to its maker.
- The bone kit is still lighter with its city's new recipe: 858 thousand at the worst with 189 of plants. The other five land kinds: 355 to 736.

## Do it again

`node tools/cities/make-city.mjs hulks --today`, then `python3 tools/cities/pairs.py tools/cities/build/hulks <picture.jpg>`. The recipe: `unity/Assets/Resources/HulkRecipes/hulks.json`. How to change it: `docs/work/make-a-city.md`, "A city that floats". The code: `unity/Assets/Boat/Scripts/HulkCity/CLAUDE.md`.
