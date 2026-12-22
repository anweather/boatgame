# 1319: the fishing quarter's houses graded by where they stand

Issue #1319, from the note on "HISTORY OF ARCHITECTURE IN SKETCHES: Medieval Town" (Grim Dream).

## The question

In the valley's fishing quarter (`FishingQuarter`) every house now takes its walls, chimney, eaves, ridge and size from
the same hashes whatever its row: 30% boards, 70% chimneys, everywhere. Would grading those draws by where a house stands
let a player pick out the road as the main street and the landing as the quarter's heart, from the water and at eye
height?

The graded version:
- **The front row near the landing:** two storeys, stone, a chimney, and a shop sign hung over the door.
- **Up the hill rows:** one storey, boards, no chimney, smaller.

## What was built

`core/Experiments/E1319/` is a console program on the core. It changes no game type.

- **`FishingQuarterTrial.cs`** is a copy of `FishingQuarter.Lay` and its helpers. It uses the same road, rows, lanes,
  pads and waterside, from the same hashes. With grading off it lays the game's quarter house for house (the program
  checks this: 65 houses, the same seeds, pads, widths, walls and chimneys).
- **The grading.** With grading on, each house gets a *grade* from its row and its distance along the road from the
  landing (`Grade`):
  - front row: 0.4 + 0.6 × nearness to the landing, where nearness goes from 1 at the landing to 0 at 80 m;
  - second row: 0.25 × nearness;
  - hill rows: 0.

  The draws that were flat are weighted by the grade:
  - **width:** the plot is up to 35% wider on the front row, the house up to 25% wider and 15% deeper; hill-row houses
    are 0.85 times as wide and 0.9 times as deep;
  - **boards:** a 65% × (1 − grade) chance;
  - **chimney:** a 35% + 65% × grade chance;
  - **hill rows:** lower eaves (1.9 to 2.3 m) and a lower rise;
  - **a second floor:** for a front-row house with a grade of 0.64 or more (`UpperFloor` 2.5 m), with a steeper roof.

  The three front-row two-storey houses nearest the landing get a trade and a hung sign: a fish, a net-maker's float, a
  cooper's barrel (`QuarterGrade`, standing `Middle` rather than `Low`). There is no seed: every number is still a
  fixed hash of the house's number.
- **`E1319Eye.cs`** is a small z-buffered drawer: the worked ground (`GroundWorks` over the plan's pads), the water,
  and the houses as boxes with gable roofs, chimneys and the sign on its bracket. It uses flat light and haze. It stands
  in for Unity's views; it is not a picture of the game's kit.

Re-run it with `dotnet run --project core/Experiments/E1319 -c Release -- <folder>`. It takes about 9 s and gives the
same numbers and pictures every time.

## What it shows

### The plan

![The quarter today (left) and graded (right): stone grey, boards brown, two storeys ringed white, a chimney a black dot, a hung sign a coloured dot at the door, the landing the brown stroke into the river, the green the green dot](plan.png)

### From the water

Each row is today (left) and graded (right). From the top:
- from a boat 150 m off up the river, at (400, 226);
- across the river (the `across` view of `ground-views-valley-quarter.txt`);
- from the landing.

![From the water: today left, graded right](views-water.png)

### In the street

Each row is today (left) and graded (right): the road looking west, the road looking east, and up a lane.

![In the street: today left, graded right](views-street.png)

### The numbers

| where | houses | width (m) | floor area (m²) | ridge over floor (m) | boards | chimney | 2 floors | signs |
|---|---|---|---|---|---|---|---|---|
| today: front row within 40 m of the landing | 3 | 5.0 | 24.9 | 4.9 | 33% | 33% | 0 | 0 |
| today: front row further along | 10 | 5.3 | 29.0 | 4.8 | 10% | 70% | 0 | 0 |
| today: second row | 12 | 5.6 | 30.7 | 4.8 | 25% | 67% | 0 | 0 |
| today: hill rows | 40 | 5.5 | 30.2 | 4.8 | 25% | 75% | 0 | 0 |
| graded: front row within 40 m of the landing | 3 | 7.0 | 40.6 | 7.6 | 0% | 67% | 3 | 3 |
| graded: front row further along | 10 | 6.3 | 35.1 | 5.5 | 10% | 80% | 2 | 0 |
| graded: second row | 12 | 5.6 | 31.4 | 4.8 | 67% | 50% | 0 | 0 |
| graded: hill rows | 42 | 5.0 | 24.6 | 4.1 | 64% | 38% | 0 | 0 |

How big each house looks from the boat (its face divided by its distance squared):

- **Today:** of the 10 houses that look biggest, 4 are on the front row (none of them by the landing) and 4 are on the
  hill rows. A front house by the landing looks 0.68 times the size of a hill-row house.
- **Graded:** of the 10 that look biggest, 6 are on the front row and 2 on the hill rows. A front house by the landing
  looks 1.96 times the size of a hill-row house.

From across the river (the `across` view), the three two-storey stone
houses with their signs stand out as one group at the landing. Today that place is a gap among similar grey and brown
cottages.

In today's quarter a hill-row house is as big as a front-row one. Because it stands higher, it is the hill rows that
read from the water.

Graded, the front is a row of stone houses twice the height of the hill rows' cottages. The hill rows go mostly brown
and lower, with fewer chimneys, so the eye goes to the road and the landing.

The grading lays two more houses on the hill rows: their smaller pads fit more plots.

## The verdict: **needs Unity to tell** (the plain half says it is worth it)

The plain half answers the part it can:
- The grading turns the size and height order round, so the front by the landing is the biggest and tallest thing seen
  from the water and the road, where today it is the hill rows.
- It costs nothing in the plan: same pads, no seed, five lines of draws.

Whether a player reads the road as the main street and the landing as the heart needs the kit's own houses in the
game's light. That means stone against boards in Unity's materials, a sign readable at 20 m, and the haze from 150 m. It
also needs the blind test the issue asks for: the ground views shown with no word of what changed.

### If it reads: the real task

In `FishingQuarter.Houses`:
- weight `boards`, `chimney`, `eaves`, `rise` and `wide` by a grade from the row and the distance from the landing, as
  in `FishingQuarterTrial.Grade`;
- add `floors` to `QuarterHouse`, so the drawer and the kit's recipe take two floors;
- give the three front houses nearest the landing a trade, a hung sign (the city kits' signs) and `Standing.Middle` in
  `Settlement`.

The kept plan digests (`SettlementPlansKeptTests`) and meshes (`SettlementMeshesKeptTests`) change for this one village
and must be retaken. The grade rule then goes to the village maker (#1120) and the second quarter.

## What a Unity builder would still have to do

- Lay the graded plan in the valley test ground (the kit's two-storey cottage, its stone and boards, its sign).
- Take `tools/measure/city/ground-views-valley-quarter.txt` before and after, and add a boat view 150 m up the river
  at (400, 226) looking at the landing.
- Show the pictures to the curator and a player with no word of what changed: where is the middle, which is the main
  street? Set them beside a photo of Staithes or Polperro.

## Not done, or unsure

- **The drawings are boxes in flat light,** not the kit's houses: no windows, doors, thatch texture or shadows.
- **The landing has only three front-row houses within 40 m:** the green takes the stretch east of it. The grading
  gives two-storey houses on both sides of the green, and the heart reads as "the landing and the green". A real rule
  might count the green as part of the heart.
- **Boats, racks and the green's things are not drawn** in the views.
- **The second row went to 67% boards,** because its grade is near 0. Whether the second row should stay stone, as
  "the road's" houses, is a choice for the real task.
