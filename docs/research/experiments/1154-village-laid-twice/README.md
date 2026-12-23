# 1154: one hand-made village laid again on a second island

Issue #1154, from the note on "Procedurally Crafting Manhattan for Marvel's Spider-Man" (GDC, David Santiago).

## The question

A hand-made village is laid on a second island, turned and mirrored (the user: "Yes, reuse them"). If each building is
re-dressed from that island's seed, with every place, size and way kept, would a player who has seen the first take it
for a different village? If not, what is the cheapest change of shape that would do it?

## What was built

`core/Experiments/E1154/`, a console program on the core. It changes no game type.

- **`SecondLaying.cs`** lays the coastal village's settlement plan again:
  - **mirrored,** with its ground, and turned (the sun comes from another side);
  - **re-dressed, one mix:** each home's walls drawn from limewash, rubble and cob, its roof from thatch and slate, and
    each shed's or store's from rubble and boards, slate, boards and thatch. The openings follow the new seed;
  - **re-dressed, the island's own:** the same, but four homes in five take one wall and one roof that the island's seed
    picks, so a village has a look of its own;
  - in both, each household's trade is drawn again and the game's own `YardPlan` is run on the new households.
- **The shape changes:** the biggest building dropped; the cellar row dropped; the three works at the cove dropped (the
  boat house and the two fish cellars); and the houses slid along their lanes by a fifth to two fifths. The last is a
  simple form of the parallel morph in the issue's comment: the lanes stay, only the spacing changes.
- It is looked at from the landing and from a raft 200 m off, through #1247's eye. The mirrored picture is flipped back
  before it is set against the first, so what is counted is what a mirror does not explain.

Run it with `dotnet run --project core/Experiments/E1154 -c Release -- <folder>` (about 15 s, the same every time).

## What it shows

From the top in each: the first village; turned and mirrored; re-dressed, one mix; re-dressed, the island's own; and the
island's own with the houses slid and the cove's works dropped. The smoke is the drawing's own and is no part of the test.

From the landing:

![From the landing](from-the-landing.png)

From 200 m off the water:

![From 200 m](from-200m.png)

Twelve second islands, set against the first village:

| | outline of the buildings kept, landing / 200 m | building pixels another colour, landing / 200 m |
|---|---|---|
| turned and mirrored only | 96% / 96% | 1% / 3% |
| re-dressed, one mix | 96% / 95% | 62% / 58% |
| re-dressed, the island's own | 96% / 95% | 63% / 61% |
| and the biggest building dropped | 68% / 91% | |
| and the cove's three works dropped | 55% / 74% | |
| and the cellar row dropped | 95% / 95% | |
| and the houses slid along their lanes | 89% / 83% | |

- **Mirrored only, it is the same village.** Nothing but its hand has changed.
- **Re-dressing changes much of the colour and none of the shape.** About two thirds of the walls and over half the roofs
  change, but the big boat house still stands alone at the landing with the tall cellars beside it, and those are what
  the eye takes first.
- **Neither way of dressing moves the village's colour as a whole.** The mean colour of all its houses shifts by 0.05 of 1
  either way (at most 0.11 with one mix, 0.13 with the island's own). To the eye the island's own is more of a piece: a
  slate village where the first was thatched.
- **The land gives it away from the water.** At 200 m the outline against the sky is the land's on 96% of the picture's
  width and a building's on 4%. The headland with a house on it comes with the plan, because the plan is made for that
  ground.
- **The yards change, but not where a crew lands.** 264 of about 321 things are not where the first village has one of the
  kind. Turning and mirroring alone moves 223 of 328, because the yard plan follows the sun.
- **The cheapest shape change that works on the outline is the cove's three works.** From the landing they are nearly
  half of what is seen. Sliding the houses changes more of the middle of the village but less at first sight, and it left
  one pair of houses standing in one another.

## The verdict: **needs Unity to tell**, and not with re-dressing alone

The issue's test is whether a player who has walked the first takes the second for a new one. By eye, on these drawings,
re-dressing alone does not do it: the re-dressed village is plainly the first one repainted. With the cove's works dropped
and the houses slid, the landing looks like another place, and the headland still says otherwise from the sea.

So the pair to put before a player is **the island's own dressing with the cove's works changed**, against mirrored only.
If a player still knows it, more dressing will not help, and the answer is a plan grown new (#1495) or a second one made by
hand.

### If it reads: the real task (S to M)

- A re-dressing over `SettlementPlan`, as in `SecondLaying.Dressed`, with the walls and roofs each biome allows kept as data.
- A mark on a few buildings that says they may be dropped or swapped (here the works at the landing), chosen by the
  island's seed.
- **Mirroring does not exist yet.** `SiteGround` can turn a ground but not mirror it, and `SettlementBuilding` has no hand. A
  house draws its door from its own seed, so in a mirrored village the doors land 1.6 m on average (7.3 at most) from
  where they should be, on 35 of 52 buildings. A mark for the hand is needed on both.
- **`chimney` cannot be drawn freely,** as the issue asks. In the plan it also means "lived in": without it a house loses
  its windows and gets a shed's door. The same holds for `lean`, which is the roof's shape. Both were kept here.

## What a builder with Unity must still do

- Lay the coastal village mirrored, as re-dressed and with the cove's works changed, in the game's own light and
  materials, and take the landing and the 200 m views of each.
- Walk a player round the first for five minutes, then land them on one of the others, and ask only: "have you been here?"
- Ask it of the fjord village too, since that is the first village the game will have.

## Not done, or unsure

- **No player was asked,** and the one who looked here knew the answer.
- **The drawings are plain shapes.** The kit's stones, thatch and shutters may make a re-dressed house look more unlike the
  first than a change of colour does.
- **Cob is not used on the coast today.** It is taken from the field village; whether the coast allows it is the curator's.
- **The re-dressed villages were laid on the first one's ground, mirrored,** not on a second island's own.
- **Gardens and walls did not move with the slid houses,** and no yard was laid for them.
- **Only the coastal village was tried.**
