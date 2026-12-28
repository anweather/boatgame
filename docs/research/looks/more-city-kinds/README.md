# More cities from recipes (#1794, brief 508)

**[All five on one sheet](all-five.jpg):** each city's grey plan, its landing, its market, and one more view. Two are new, salt and bone. The three older ones have their six faults mended and squares of their own shape. All the pictures are the bench's; nobody has seen these cities in Unity.

## How long a new city takes

| | to the first whole sheet | to a sheet worth showing | of it, new rules |
|---|---|---|---|
| salt | not noted | 9 min 10 s | the dikes, the pans |
| bone | 3 min 36 s | 6 min 10 s | the whales, the streets like ribs |

These are one worker's minutes at this machine, reading the city's guide among them. Tests, checks and this page came after and took longer than the cities.

**What ate the time, and what is done about it:**

1. **Wrong names.** Each recipe was copied from another kit's, and each wrong building or thing cost a run. `make-city.mjs <kind> --new --theme <kit> --from <nearest kind>` now writes the recipe with the kit's own names. Tried on the three kits that have none (cliff, caps, giant): each was laid at its first run, 8 to 12 seconds for six islands, 40 seconds with its pictures. Those are drafts and are not kept: their reasons and their ground are still another city's.
2. **A new kit's first pictures failed,** because noon and dusk painted the same wall into the same file at once. Mended.
3. **An island with no room for a street** stopped with words nobody could use. It says so now, and the others go on.
4. **What is left** is the writing: why each part lies where it does, and a rule when the ground is of a new sort. No command does that. The pictures take 30 to 40 seconds a sheet.

## The six faults (round 1)

[Before and now, side by side](faults.jpg). Counted over ten islands each, by `ashorelaid.dll city-stone <recipe> --seeds 10`:

| | chalk before | chalk now | cone before | cone now |
|---|---|---|---|---|
| lone flights of steps lying in a way | 19 | 1 | 27 | 1 |
| of all wall, higher than 3 m | 20% | 6% | 40% | 13% |

1. **The slabs by the well** were steps. A corner square is levelled after its lanes are laid, so the whole climb was left to the lane's last three metres: one short flight, in a colour with no stone in it. The climb is spread over the lane now, and the steps are of stone.
2. **Walls** are one painted masonry from foot to cap, courses of about 27 cm, no strip of flint. Where the drop is more than 3 m the wall parts in two or three with a planted ledge 1.9 m broad between. Where there is a house or a street on both sides there is no room, and it stays whole: the table says how much.
3. **Corner squares** end in a bank half as steep as before, and where the ground still falls away in stones set on edge.
4. **People to the waist in the deck, and arms held out:** both were the bench's. The game puts feet on the quay's deck already, and moves the arms of somebody at work up and down; the bench held one moment of it still. The bench does the first as the game does, and stands them with their arms down.
5. **The stilt market** has no great roof now, stalls under small ones, and canoes moored all round the deck with their long side to it.
6. **The cone:** the blank wall is gone with the 3 m rule. Terraces go up first where a ship sees them. Of its houses 89% are seen from 300 m out, spread over 67 m of height (before: 70%). Its island is another (seed 15).

## A square's own shape (round 2)

[The grey plans of all five side by side](grey-plans.jpg) and [each market from above and at eye height](squares.jpg). A recipe says it in `market.square`, `great.square` and `landing`; what stands in a square still follows the squares' own rules.

- **Chalk:** the market is a wedge of 60 m, broad where the ways part, narrow toward the ships, falling a little with the hill. The hall's court is a yard its buildings close.
- **Cone:** the market is a flight of broad steps straight up the slope, stalls on each level. Its court round the fire stays round.
- **Stilt:** the market is the water between decks, canoes moored on both sides of them, its walks crossing over.
- **Landings** are long, along the shore, in all three.

Laying them found a real fault: a cottage by a court could stand against a lane that runs 3 m higher. It keeps off now.

## The salt city (round 3)

[Its sheet](salt-sheet.jpg), [beside today's](salt-pairs.jpg).

Its people make the ground: on flats the tide covers they raise dikes, straight in from the ships and square across, 56 m apart, and between every four lies a pan. That is why it is a grid. A house has its back to one pan and, across the street, the next one before it, for the two rows of a pan turn from each pan to the next. The store ends its own dike. Every line of its table says ok, on six islands of six.

**The clock:** from the empty recipe to a sheet worth showing, 9 minutes, in them the two rules it needed: the grid of dikes, and the pans they shut in with their brine.

## The bone city (round 4)

[Its sheet](bone-sheet.jpg), [beside today's](bone-pairs.jpg).

The whales lie on the shore before anybody comes: a great one with its tail to the landing and its jaw inland. The main street goes in at the tail, up between the ribs and out at the jaw, to the hall at the head. The other streets leave it between two ribs and bend back toward the tail as a rib does. The market is in the widest bay, under the arches.

Of its own table one line is red: 2,055 thousand triangles stand in a view, and the limit is 900. That is the kit, not the plan. Today's bone city has the same weight in its houses: a kelp hut is 5.4 thousand, and there are about ninety; all the great bones together are under 20 thousand. The bench draws every house whole, as if one stood before each; what the game draws, with its far houses made plainer, was not measured. Of twelve islands five had nothing else wrong when it was first laid, so its seed has to be chosen (7).

**The clock, honestly:** from the empty recipe to the first whole sheet 3 min 36 s, to a sheet worth showing 6 min 10 s, in them the two rules it needed (the whales, the streets like ribs). Then, off the clock, one more round of six tries for a fuller core: houses on both sides along 58 in 100 of its streets, 41 before.

## In the game's world

`feature/land-first-in-the-world` is merged in. Behind its switch, `-land-first` (off), world 1's nearest city is chalk with [its wedge of a market](chalk-in-the-world.jpg), and the cone city has its flight of steps. Joining the two showed four things:

- **The chalk city's island could not take it under that world's wind;** the bench has another wind. The game went on to its third island, where no ship's slip fits. Chalk's own island is another now (21, before 18). It takes the city under both winds, with its slip, and is the better city: 140 homes of 140, every house seen from the sea. The pictures of rounds 1 and 2 show the old one.
- **One island in 40 or so broke the planner** where a bank reached the end of the levelled ground. The fault was older than this work. Mended, with a test.
- **The game kept every square as a circle.** It keeps their shapes now, and the salt city's ground under its dikes. All five kinds are written to disk and read back the same.
- **The islands handed out with the game** are found again. `dotnet run --project core/Experiments/E1794 -c Release -- stands <kind> 24` says which islands a new recipe can stand on in the game: ask it before you settle on a seed.

## Not right yet

- **Neither salt nor bone is in world 1,** which has chalk, cone, giant, hulks and cliff. They were laid as the game would lay them, never met in a world.
- **No ship can be ordered in the salt city:** on none of 24 islands did a slip fit.
- **Bone in the game's wind** has two things standing in a wall on its own island (7).

- **Cone:** 13% of its wall still stands higher than 3 m in one piece, where there is a house or a street on both sides.
- **Cone:** 14% of the rims of its corner squares still fall more than half a metre; stones on edge hold them.
- **Salt:** the brine is a flat colour, not water: it does not move or mirror the sky.
- **Bone:** too heavy by its kit, as told above.
