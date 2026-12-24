# Somebody lives in the fjord town's houses (#1709)

**Look first at** `before-after.jpg` (the merchant's room: an empty black shell, then now), then `by-the-hour.jpg` (one lodging house in the morning, at noon, in the evening)
and `households.jpg` (all eight). Each room is also here on its own at full size. No Unity was here: the kit bench drew them.

All 53 homes have a household, 111 buildings can be walked into. Who lives where is the plan's own trade (`FjordHousehold`).

| Household | What tells it apart | Picture |
|---|---|---|
| A fisher (13 homes) | split fish drying under the rafters, a net half mended, oars; a string of glass floats, a whale's backbone to sit on, a boat in full sail or a halibut's tail | `fisher.jpg` |
| A widow with lodgers (8) | a long table, sea bags on marked hooks, a washtub, beds in rows under the roof; seven spoons and an empty hook, boots nobody may move, the board of marks, a fiddle left for the rent | `lodgers.jpg`, `loft.jpg` |
| The smith (1; the only one) | an anvil on its stump, tongs and hammers, a candle tree with twelve arms | `smith.jpg` |
| A boat builder (6) | a joiner's bench, planks overhead; a bed that is a boat, half hulls of every boat built, a child's boat on the stocks | `boatbuilder.jpg` |
| A shopkeeper (11) | a counter with scales, stocked shelves, bales; a wall of little drawers, a clock taller than a man, a globe, a jar of foreign shells | `shopkeeper.jpg` |
| The priest, and the schoolmaster (2) | a desk with a quill; a wall of books, a spyglass on three legs | `priest.jpg` |
| A sheep farmer (10) | an open hearth, a loom with a rug half woven, wool, cheese on the table; a lamb by the fire, a ram's horns with a hat on each, forty fleeces in a quilt, seven sheep bells | `sheepfarmer.jpg` |
| Somebody nobody visits (2) | one chair used and one never, a floor of shavings; a second place laid for years, a hundred carved birds | `alone.jpg` |

No two of five neighbours share a paint, a dye or an own thing, nor are laid alike (`FjordHomesTests`).

## What strangers said

Four times an agent told nothing named what it saw.

1. (before) An empty black shell.
2. "Reads" for loom, drawers, bookcase, stove, table; worst: people with black rings at their hips, cooks with arms up, beads like a plastic molecule model, a loaf on a mug, a rug hung over the stove.
   Mended: how people sit, cook and sleep, glass floats in nets, bread on a board, nothing hung away from its wall.
3. Each trade was named but the fisher's and the lone one's. Worst: an old one's lap like a balloon, people black at night, herbs like tin, boards through the boat, stool tops like torn paper.
   Mended, all of them.
4. "Reads very well": loom, wheel, hearth, drawers, books, the boat ("the best object here"). Worst: sleepers as black lumps, torn knees, a hole in an apron, floor hides like spilt milk. Mended after, and judged by the maker alone; a small tear is left in a cook's apron.

## Left, worst first

1. Smith and lodgers can be mistaken for each other: the same long table, stove and paint; the anvil is small and at the back.
2. Split fish read as hide or paper: they have no head or tail one knows. Coats on pegs read as dummies. Stockings read as pipes.
3. Trees through a window look like static, and a red house has black blotches: the bench's thinned leaves and shadows, not the rooms.
4. The priest's room says a reader, not a priest.
5. The customs house and the top cotter's house are lived in by one, but the plan counts three in each.
6. The merchant's great room is a store with bales in it and still half bare floor.
7. Behind the doors of stores, barns, byres and boathouses it is as it was.

## Cost

A home holds 8,000 to 40,000 triangles inside (the caps' rooms 15,000 to 54,000), all 53 of them 1.26 million, drawn only near a door; outside, one lamp in a window is all that was added.
Sound: 4 clips, 0.5 MB, played only with `-town-sound`.

## On the walking page

The page makes the town with these rooms from this branch as it is: `node tools/walk-page/make.mjs --build --only fjord-town --again`, about two minutes, 9 MB, 3.5 before one can walk;
`walking-page.jpg`. It opens within a phone's budget (`opens.test.mjs`). Rooms there are thinned less than they were (`rooms` 0.3 in `places.json`), or their floors came out in dark patches; boards have no grain there, and the people are the page's own.
Its maker did not build on the base branch for one file missing from its list (`PurseScene.cs`); that is mended. It is not put on `pages/walk`: whoever publishes next does that.

## Taking them again

`node tools/kit-bench/scenes.mjs docs/design/studies/what-gives-it-away/towns/fjord-rooms/rooms.json <folder> --fine 1`
