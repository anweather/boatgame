# C46: a city's plan stands no lamp or bench inside a street's own width

The Mac, drawing the bone city's streets (seed 13, Mawas, C45), found the plan's street furniture (`CityLayouts.Furnish`, in
the core) putting 55 of its lamps and benches where play could not stand them: inside the main street's own width, so
play left them out. This study measures the plan's furniture on four seeds of each of the nine cities before and after
the fix, with the island tool:

```sh
dotnet run --project core/Islands -c Release -- furnishing [seed:which ...]
```

(`core/Islands/FurnishingTool.cs`; by default the 36 cities below, about 45 s.) `before.md` and `after.md` beside this file
are its whole output on the old plan and the new one, a row a city with its pieces by kind.

## What was wrong

- **Lamps and benches.** Each major road stood a lamp every 25 m at its own half width and 0.5 m (alternately either side)
  and a bench every 60 m at its half width and 1 m, without looking at the other streets. Where major roads lie close
  (the bone city's ribs run 6 to 10 m apart, each 12 m wide; a road meets another; a lane crosses), the piece fell inside
  the other street's width. On Mawas 74 of its 106 lamps lay within a street's width, 73 of them within another major
  road's and one within its own (at a bend).
- **Doors.** Nothing kept a piece out of a doorway; the hulks' ladders stood on each hulk's door and inside its hull.
- **Ends.** The caps' lanterns and the cliffs' rope lifts stood on the middle of the bridge's or the gallery's end.
- **The order.** The furniture was laid before the yard (`CityYard.Lay`, which takes ways out), the waterfront's
  moorings (`CityShore.Raise`) and the doors' quays, so it could not see them.

## What the plan does now

- `CityClear` (`unity/Assets/Boat/Scripts/IslandMaker/CityClear.cs`, plain, in the core) says where a piece may stand: not
  within any street's width and `StreetClear` (0.15 m, play's own) but in the market's square (open ground); not in a
  doorway's step (`DoorHalf` 0.8 m either side of a door's middle, `DoorClear` 1.6 m out from its wall, play's
  `CityFurniture` rule); not within `MooringClear` (1.5 m) of a quay's mooring; not in a walled building or within 0.3 m
  of it (a building that holds water stands on posts over open ground, as play draws it, and a market's hall is its
  stalls' floor); and not within 1.2 m of a piece already stood. `Stand` slides a piece along its line up to 8 m either
  side first (the rhythm kept), then steps it off up to 8 m round.
- `Furnish` runs last in `CityLayouts.Lay`, after the yard, the waterfront and the doors' quays (the signs stay where
  they were laid, `Sign`). A lamp or bench is tried at its place on its side, then on the other side, then each a metre
  further out from the road's middle (up to 8 m past its kerb), each slid as above; where none of these is clear it is
  left out. The quay's bollards, the landings' bollards, the bridge lanterns and the rope lifts are stood the same way
  beside their place; a hulk's ladder stands beside its door against the hull, not in it.

## The nine cities, four seeds each

Sums over each theme's four cities (giant 1 to 4; cone 1 to 4; chalk 1, 2, 4, 5; hulks 1, 2, 5, 6; cliff 1, 2, 4, 8; grid
3, 8, 9, 10; bone 3, 9, 13, 15; caps 3, 4, 6, 7; stilt 5, 7, 26, 46). "Farthest from a lamp" is the farthest any point of
a major road's middle (outside the market) lies from a lamp post, the most of the four.

| theme | pieces laid, before | after | within a street's width, before | after | in front of a door, before | after | at a mooring, before | after | in a walled building, before | after | farthest from a lamp, before (m) | after (m) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| giant | 438 | 434 | 133 | 0 | 17 | 0 | 0 | 0 | 1 | 0 | 22.5 | 25.5 |
| cone | 605 | 571 | 230 | 0 | 12 | 0 | 0 | 0 | 1 | 0 | 22.6 | 29.4 |
| chalk | 432 | 432 | 142 | 0 | 5 | 0 | 0 | 0 | 0 | 0 | 24.0 | 24.0 |
| hulks | 938 | 938 | 113 | 0 | 651 | 0 | 0 | 0 | 659 | 0 | 18.7 | 20.3 |
| cliff | 497 | 497 | 162 | 0 | 12 | 0 | 0 | 0 | 0 | 0 | 24.6 | 24.6 |
| grid | 353 | 353 | 116 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 29.3 | 29.3 |
| bone | 600 | 578 | 226 | 0 | 9 | 0 | 1 | 0 | 1 | 0 | 23.9 | 36.9 |
| caps | 789 | 777 | 558 | 0 | 6 | 0 | 0 | 0 | 1 | 0 | 22.3 | 24.3 |
| stilt | 610 | 589 | 245 | 0 | 11 | 0 | 0 | 0 | 0 | 0 | 22.9 | 22.9 |
| **the bone city, seed 13 (Mawas), by itself** | 177 | 158 | 76 | 0 | 4 | 0 | 0 | 0 | 0 | 0 | 20.8 | 36.9 |

Each city:

| city | laid, before | after | in a street's width, before | after | at a door, before | after | lamp posts, before | after | benches, before | after |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 78 | 78 | 21 | 0 | 2 | 0 | 39 | 39 | 17 | 17 |
| 2 giant Lori | 102 | 102 | 20 | 0 | 7 | 0 | 57 | 57 | 23 | 23 |
| 3 giant Marith | 123 | 123 | 48 | 0 | 5 | 0 | 69 | 69 | 28 | 28 |
| 4 giant Sunosel | 135 | 131 | 44 | 0 | 3 | 0 | 79 | 76 | 34 | 33 |
| 1 cone Niras | 163 | 157 | 65 | 0 | 2 | 0 | 100 | 95 | 41 | 40 |
| 2 cone Kekil | 167 | 154 | 33 | 0 | 8 | 0 | 102 | 93 | 43 | 39 |
| 3 cone Petath | 154 | 139 | 74 | 0 | 2 | 0 | 92 | 83 | 40 | 34 |
| 4 cone Magoth | 121 | 121 | 58 | 0 | 0 | 0 | 59 | 59 | 24 | 24 |
| 1 chalk Rik | 118 | 118 | 38 | 0 | 1 | 0 | 60 | 60 | 26 | 26 |
| 2 chalk Wolo | 83 | 83 | 24 | 0 | 3 | 0 | 43 | 43 | 18 | 18 |
| 4 chalk Ran | 95 | 95 | 35 | 0 | 0 | 0 | 40 | 40 | 17 | 17 |
| 5 chalk Sagorith | 136 | 136 | 45 | 0 | 1 | 0 | 71 | 71 | 29 | 29 |
| 1 hulks Magoth | 275 | 275 | 23 | 0 | 205 | 0 | 15 | 15 | 6 | 6 |
| 2 hulks Motar | 294 | 294 | 30 | 0 | 219 | 0 | 20 | 20 | 8 | 8 |
| 5 hulks Topath | 278 | 278 | 35 | 0 | 202 | 0 | 19 | 19 | 8 | 8 |
| 6 hulks Mahogo | 91 | 91 | 25 | 0 | 25 | 0 | 11 | 11 | 5 | 5 |
| 1 cliff Fan | 139 | 139 | 50 | 0 | 3 | 0 | 62 | 62 | 26 | 26 |
| 2 cliff Nelor | 88 | 88 | 23 | 0 | 2 | 0 | 33 | 33 | 14 | 14 |
| 4 cliff Nir | 170 | 170 | 69 | 0 | 2 | 0 | 93 | 93 | 36 | 36 |
| 8 cliff Sun | 100 | 100 | 20 | 0 | 5 | 0 | 49 | 49 | 21 | 21 |
| 3 grid Niri | 93 | 93 | 34 | 0 | 0 | 0 | 40 | 40 | 15 | 15 |
| 8 grid Magoth | 89 | 89 | 34 | 0 | 0 | 0 | 38 | 38 | 15 | 15 |
| 9 grid Nineduk | 73 | 73 | 16 | 0 | 1 | 0 | 35 | 35 | 14 | 14 |
| 10 grid Topath | 98 | 98 | 32 | 0 | 0 | 0 | 52 | 52 | 22 | 22 |
| 3 bone Perinen | 129 | 128 | 52 | 0 | 2 | 0 | 68 | 68 | 29 | 28 |
| 9 bone Woval | 135 | 135 | 34 | 0 | 2 | 0 | 71 | 71 | 30 | 30 |
| 13 bone Mawas | 177 | 158 | 76 | 0 | 4 | 0 | 106 | 93 | 43 | 37 |
| 15 bone Nelo | 159 | 157 | 64 | 0 | 1 | 0 | 91 | 89 | 38 | 38 |
| 3 caps Kath | 234 | 222 | 178 | 0 | 1 | 0 | 62 | 55 | 26 | 21 |
| 4 caps Vidukin | 177 | 177 | 111 | 0 | 2 | 0 | 46 | 46 | 19 | 19 |
| 6 caps Lolo | 195 | 195 | 144 | 0 | 1 | 0 | 34 | 34 | 13 | 13 |
| 7 caps Kath | 183 | 183 | 125 | 0 | 2 | 0 | 50 | 50 | 21 | 21 |
| 5 stilt Kes | 151 | 151 | 41 | 0 | 7 | 0 | 88 | 88 | 37 | 37 |
| 7 stilt Sagok | 152 | 136 | 87 | 0 | 0 | 0 | 84 | 73 | 38 | 33 |
| 26 stilt Taho | 159 | 158 | 52 | 0 | 2 | 0 | 90 | 89 | 37 | 37 |
| 46 stilt Niras | 148 | 144 | 65 | 0 | 2 | 0 | 90 | 87 | 36 | 35 |

## What it keeps and what it gives up

- **Kept exactly, every city:** the well-head, the 12 stalls, the 3 troughs, the quay's 6 bollards and two at each quay
  landing, every bridge's two lanterns, every gallery's rope lift, every hulk's ladder, the walkways' mooring piles.
- **Lamps and benches:** 81 to 100% of the places the design asks for (every 25 m and every 60 m along the major roads); the
  rest lie where no clear edge is within 8 m. Mawas lays 93 lamps of 106 and 37 benches of 43; 25 of the 36 cities lose none.
  The lamps' rhythm holds but for those places: the farthest a major road comes from a lamp is the same in four themes
  (chalk, cliff, grid, stilt), 2 m more or less in the hulks and the caps, and grows in the bone city (24 to 37 m), the cone (23 to 29) and the giant (23 to 26), each in a fan of major roads
  lying inside one another's width (Mawas: Wome, Nene and Sakir Streets 6 to 10 m apart, Loholon, Suparik and Mawath Streets
  wholly inside other major roads), where the paved ground has no edge to stand a lamp on. That the plan lays major roads
  inside each other is a question for the plan's roads, not this task.
- **Before** counts every piece within a street's width as the plan laid it. Play's own count (C45, 55 left out on Mawas)
  is smaller because play slid and moved what it could before leaving the rest out.

## Proof

- `CityPlanTests.StreetFurnitureStandsClearOfEveryWayDoorMooringAndWalledBuildingAndKeepsItsCounts` (long, on the test's
  nine cities): no piece within a street's width, in a doorway, at a mooring or in a walled building; every piece but the
  lamps and benches at its design's count; lamps and benches at 0.8 of their places or more. Run on the old plan it fails
  at seed 1's giant city (Per): a lamp post at (-314.93, 393.79) within a street's width.
