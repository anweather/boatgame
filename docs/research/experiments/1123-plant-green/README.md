# 1123: should a plant's green come from where it stands?

**Note on the issue:** the body of issue #1123 was pasted wrong. It describes the Outer Wilds pointer-card paper test, not
this experiment. This answer follows the issue's **title** and the "Behind: colour from the ground" item in the video note
(`life-2026-12-15-horizon-zero-dawn-vegetation`, the GDC talk on Horizon Zero Dawn's plants).

## The question

Today each plant's leaves get a hue and brightness turn from a hash of where it stands, within its kind's range
(`FloraPalette.ShaderTint` into `_Tint`; `ForestTree.shader` turns the hue round the grey axis and scales the brightness).
So a bush is the same green, on average, on the wet weather slope and on the dry lee. Should the turn come from the ground
instead (bluer and darker where it is wet, olive where it is dry, greyer and paler by the salt edge), so that the colour of a
slope tells the crew where the rain falls?

## What was built

`core/Experiments/E1123/` is a console program that reads the game's core and changes nothing:

- **The island:** the grown home (`IslandPlan.MakeGrownHome(1)`, world seed 1), 314 m high, with its own weather side
  (`GrownHome.weatherFrom`, from the east-south-east here). It is sampled on a 4 m grid: height, flora zone
  (`GrownHome.Zone`), and **the plan's own wetness** (`GrownHome.Wetness`). That wetness already uses the weather side, the
  rain shadow across the spine, height, streams and hollows. It is the same wetness the grown home's ground colour already
  uses (`GrownGroundLook`).
- **Distance to the shore:** a distance transform over the grid.
- **Who is windward and who is in the lee:** my own simple orographic measure, kept separate from the plan's wetness so
  the comparison is fair. It takes the highest ground within 900 m upwind. A place is **windward** if nothing more than
  10 m higher stands upwind, and **lee** if more than 60 m higher ground stands upwind (both at least 60 m inland). The
  **salt edge** is everything within 40 m of the shore. The plan agrees with this split: its mean wetness is 0.63 windward,
  0.24 lee and 0.40 at the salt edge.
- **`FloraTintTrial.cs`:** a copy of today's tint, including the shader's `HueTurned`, plus the trial rule. Both work in
  the kind's own `FloraTint` range (hue from and to, brightness from and to).
  - Today: hue share = hash, tone share = hash.
  - Trial: wet side d = clamp((wetness − 0.5) / 0.25, −1, 1).
    - Hue share = 0.5 + 0.38·d + 0.12·grain, so a wet place turns toward blue and a dry one toward yellow, within the
      range.
    - Tone share = 0.5 − 0.3·d + 0.12·grain + 0.25·salt, so a wet place is darker, a dry one lighter, and the salt edge
      paler.
    - Salt (1 at the shore, 0 by 60 m inland) greys the colour by up to 30%. Dry ground greys it by up to 15%.
  - The grain is a small place hash from `Seeded` (seed 1123). Every varying number comes from `Seeded`, so nothing is
    chance (D2).
  - One thing goes outside today's range: the greying is a new term, because `_Tint` has hue and brightness but no
    saturation.
- **Plants:** one per 4 m cell of land, 83,993 in all. They are measured two ways:
  - **A bush everywhere.** One kind, which isolates the rule.
  - **Each zone's kind.** I chose the mapping from the flora study:
    - strand and salt scrub: naupaka;
    - gardens: ti;
    - lowland: bush;
    - stream bank: ginger;
    - dry lee: ʻaʻaliʻi;
    - montane and cloud forest: uluhe;
    - top: dwarf ʻōhiʻa.

    The game does not yet place plants on the grown home by `GrownZone`, so this is a stand-in for what a player would
    see.
- The leaf colour is each kind's mid green, without light, apart from a light hillshade in the plant pictures.

Re-run it with `dotnet run --project core/Experiments/E1123 -- <folder>` (about 10 s). It prints the tables below and writes
the three pictures.

## What it shows

### From above

![](above-kinds.png)

*Each zone's kind; left today, right the trial. 4 m a pixel, north up; the weather comes from the right (east-south-east).*

![](above-bush.png)

*Top: a bush everywhere, today left and the trial right. Bottom: the same averaged over 28 m, about what a slope looks
like from the sea.*

Today, a bush everywhere is one even speckle, and averaged from afar it is one flat green. Under the trial the island
splits into a bluer, deeper weather half (the south-east slopes and the valleys), olive lee slopes on the west and
north-west, paler grey-green rims at the shore, and greener gullies inside the olive. You can read where the rain falls,
from the colour alone. With each zone's kinds the change is quieter, because the kinds already make most of the
patchwork. The olive lee and the grey rim still show.

### Across one ridge

![](ridge-strip.png)

*A cut 1.5 km long through the summit, along the wind, with the weather side on the left. 2 m a pixel, 180 m wide. Rows: the
profile; each zone's kind today and in the trial; a bush everywhere today and in the trial.*

In the last row, the green deepens and turns bluer up the weather slope. It changes to olive just past the crest, and it
pales and greys at both shores. Today's bush row is the same speckle the whole way across.

### Numbers (mean colour of the leaf's mid green, sRGB HSV and CIE L\*a\*b\*)

A bush everywhere:

| | hue° windward / lee / salt | sat windward / lee / salt | ΔE windward vs lee | a plant's hash spread (ΔE) | signal / noise | 32 m squares: hue d′, L\* d′ |
|---|---|---|---|---|---|---|
| today | 91.7 / 91.7 / 91.8 | 0.64 / 0.64 / 0.64 | 0.03 | 4.38 | 0.01 | 0.03, 0.07 |
| trial | 96.0 / 86.6 / 92.6 | 0.59 / 0.56 / 0.41 | **5.26** | 2.93 | **1.79** | **1.94, 2.02** |

The trial separates the salt edge even more:

| Pair | ΔE | Signal / noise |
|---|---|---|
| Windward vs salt edge | 13.0 | 3.4 |
| Lee vs salt edge | 10.1 | 2.9 |

Here d′ is the gap between the two means over their pooled spread. Over 32 m squares, which is how a slope reads from a
distance, the two sides stand about two spreads apart under the trial, where today they are indistinguishable.

Each zone's kind:

| Rule | ΔE windward vs lee | Signal / noise | Salt edge vs windward / vs lee |
|---|---|---|---|
| Today | 3.1 | 0.35 | 13.9 / 15.7 |
| Trial | 8.0 | 0.91 | 17.7 / 14.1 |

Today's windward and lee already differ a little, from the kinds alone. The trial more than doubles that difference, but
against the kinds' own mix it is still about one spread, not two.

**Is a kind still its kind?** The test is the share of plants whose tinted colour lies nearer another kind's mid green (of
the kinds in use) than its own:

| Rule | All plants | Notes |
|---|---|---|
| Today | 5.8% | Naupaka and uluhe are near each other already. |
| Trial | 10.1% | Most kinds get better or stay put: bush 2.1%, uluhe 0.6%. |

**Naupaka gets worse: 52% of it reads nearer ʻaʻaliʻi.** Naupaka is the salt-edge shrub, so the salt and dry greying hits
it hardest, and greying a light yellow-green drags it toward the olive scrub. In the real rule, a salt-lover should keep its
own green, for example a per-kind weight on the salt term. 1.7% of the shares are clamped at the ends of a kind's range.
The greying reaches 0.45 at most.

**The sun.** The mean Lambert light on the windward slopes against the lee (no shadows, no sky):

| Sun | Lee / windward |
|---|---|
| Morning, sun in the east, 30° up | 0.46 |
| Noon, 75° up | 1.05 |
| Evening, sun in the west, 30° up | 2.14 |

The trial's brightness part, about ±10% of a kind's range, is lost under this. A low sun makes one side two times brighter
than the other, either way round. What could survive the light is the **hue and the greying**. Light scales all three
channels, so it keeps the hue; the sky's blue fill, the air and cloud shadows do not keep it, and only Unity can say by how
much.

## Verdict: **needs Unity to tell**

Outside Unity the answer is yes: with the same kind, a slope's colour from the ground tells where the rain falls.

- Windward and lee stand about two spreads apart over 32 m (today: zero), with ΔE 5 to 8 between the sides.
- The salt edge stands out by ΔE 10 to 18.
- The ground's colour from the same wetness (`GrownGroundLook`) would agree with the plants on it.

Three things keep it from a plain "take it":

1. **Light.** The sun's angle swings a slope's brightness by a factor of two, more than the rule's brightness term. Whether
   the hue and greying (ΔE about 5) still read from a boat, under the shader's sky light, cloud shadows and air, needs the
   real scene at several hours.
2. **The salt term hurts the salt-edge kind** (naupaka). It needs a per-kind weight before it ships.
3. With each kind placed by zone, **the kinds already tell much of the story**. The trial's extra is about one spread. It
   matters most for kinds that grow on both sides (bush, thicket, fern, palms), which is most of what stands on the home
   island today.

If Unity says it reads, the real task would be:

- Give `ForestTree.shader` the ground's wetness and salt at each plant's root. The cheapest way is to sample the same
  ground-layers map `Land.shader` reads (`GroundLayers.hlsl`), as HZD picks colour from world data. The other way is two
  numbers in each place's buffer row.
- Then replace the hue and tone hash with `FloraTintTrial`'s shares, keeping a small grain, and add a per-kind salt weight
  (and the saturation term) to `FloraTint`.
- The forest island and the tall made islands should get the same wetness. On them, the flora study's item 35 (the weather
  side is the wet side) is still to do in `GroundLayers`.

## What a Unity builder would still have to do

- Put the trial's tint into `ForestTree.shader` behind a switch, on the grown home. A plant's wetness and salt can come from
  the ground map, or from per-place numbers computed as here.
- Look at the island from the sea and from a hill:
  - on the weather side and in the lee;
  - at morning, noon and evening sun;
  - under cloud and in haze.

  Say whether you can tell the wet side from the dry one by the plants alone (the ground's own colour turned off), and
  whether a naupaka still looks like a naupaka at the shore.
- Check that the grass and the plants on it agree in colour, and that the grain still hides the repeats.

## The game half

**Verdict: pending the Mac's pictures.** Built behind `-plant-green`, off by default, on the grown home only.

### What was built

Of the README's two ways, the numbers ride in each plant's row of the places' buffer, not in a map the shader samples. A
place's matrix had two numbers in its bottom row that nothing read (the other two are the dither band, `StandIn.hlsl`), so
there is no new buffer, texture or byte uploaded.

- **The rule:** `unity/Assets/Boat/Scripts/Look/PlantGreen.cs`, plain C# in the core, tests in
  `core/Tests.Look/PlantGreenTests.cs`. The shares are this trial's (`FloraTintTrial.Trial`), number for number. The
  wetness is `GrownHome.Wetness` on a 16 m grid, as the ground's own colour reads it. The salt is 1 at the water and 0
  from 60 m inland, from the drawn heights. The grain is `Seeded`, from the place.
- **The salt weight:** `FloraTint.salt` in `Materials/FloraPalette.cs`, 1 unless a kind says otherwise. It is 0 for the 14
  kinds that live by the salt or in the water: coconut palm, beach vine, sea grass (tuft and meadow), screwpine, naupaka,
  morning glory, tree heliotrope, tropical almond, beach mahogany, beach hibiscus, ironwood, sea purslane, red mangrove.
- **The shader:** `Look/Shaders/ForestTree.shader` reads the hue, the brightness and the greying from the place when
  `_GreenFromGround` is over 0, and otherwise takes its old hashes.
- **The stands:** `ForestStand`, `FloraStand` and `PlantStand` write the shares as they lay their places; `ForestStep`
  makes the map on the island's worker and `PlantsStep` hands it on. Driftwood and fallen palms keep today's tint.
- **The trees needed a hue range.** The forest's own trees, bushes and ferns turn no hue today, only brightness, so the
  rule would not have shown on them. With the switch on they take the bush's range (12 degrees either way), a fern the
  fern's (8).
- **Off,** no ground is measured, the places are as they were and the shader takes its old path.

### Numbers

From the core, on the grown home, seed 1:

| | the trial | the game half |
|---|---|---|
| naupaka that reads nearer another kind | 52% (53.0% here with no salt weight) | **0.0%** |
| all plants that read nearer another kind | 10.1% (10.2%) | **2.2%** |

**On the trees a boat sees, the change is much smaller than this trial's.** Past 110 m only the forest's tall trees are
drawn, not the bushes and ferns under them, and their drawn leaf is a dark, dull green (`#33432C`), far from the bush's
`#557F2E` that the trial measured everywhere. Tall trees over 100 m to the weather of the summit against those over 100 m
to the lee of it:

| | today | `-plant-green` |
|---|---|---|
| ΔE between the two sides' mean leaf | 0.04 | **2.0** |
| the same without the brightness | 0.02 | 1.3 |
| a tree's own spread | 1.55 | 1.32 |
| the mean hue share, weather / lee | the same | 0.64 / 0.31 |

The trial's bush had a ΔE of 5.3 and stood 1.8 spreads apart; these trees stand 1.5. So expect a faint change from the
sea. If the pictures show none, the trees' own dark green is the first thing to suspect, before the light.

**The cost,** only with the switch on: about 0.24 s of the island's worker as the home is raised (4 cores of a cloud
machine) and about 1 ms to place 15,852 trees and bushes. In a frame, the vertex shader reads two numbers more; the frame
rate was not measured.

### How to see it

`tools/views/far/e1123-plant-green-views.txt`, eight views, its two commands at the top. **`both-noon` should show it
best:** the wet weather side is on the left and the dry lee on the right of one picture. Compare it with `both-morning` and
`both-evening` for the light, and `both-cloud` for the cloud's shadows. `naupaka` should hardly change.

### Not done, not checked

- Nothing was compiled or pictured in Unity. The shader's changed pass compiles in `glslangValidator`, and the three
  stands compile in .NET, both with stand-ins for what Unity gives. The two raising steps were only read through.
- The bearings come from a sight line worked out over the plan's heights, not from a picture.
- The palms (`PalmStand.shader`) keep today's colour. The forest island and the made islands have no wetness of their own
  yet, so they are as they were.
- The ground's colour was not turned off, so the question "by the plants alone" is not asked by these views.
- `-plant-green` has no tidy-up issue of its own: its line in `tools/work/prototypes.txt` names #1550 until one is filed.
