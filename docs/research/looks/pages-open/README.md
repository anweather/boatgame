# Every page made from develop opens (#1786)

27 December 2026, from develop dfb23a0da. **The gorge opens again: rock, stream, falls and mist** ([before beside now](gorge.jpg); before is the page online).
[Home](home.jpg), [the bone city](bone-city.jpg) and [the first sight from the cay](cay.jpg), the same way. Nothing was put online.

## What was wrong, and is mended

| What one saw | Why | Now |
|---|---|---|
| the gorge stopped at its rock; water, falls and mist would have been next | the tool put in one file the rock includes and dropped the rest; a cast before a call was not read | `hlsl.mjs` follows every include by name and stops with the name of one it cannot read; casts, empty structs and one number for three are read as Unity reads them |
| the salt town could not be made | it borrowed a painting the kit no longer has | the cliff's painting of today, in its place; `paintings.test.mjs` says when one goes |
| the ship in home's bay could not be made | a mast's rope runs over 41 repeats of its painting, more than was sent | the same places, counted from the middle |
| home's hill could not be made | its teller read the rocks as they once were | reads them as they are |
| from the cay, home had no peak | the crossing's page keeps a cay of its own, told before the peak | told again |
| the page to listen on (`tools/sound/hear.mjs`) did not build | one sum had been given a second question | asked |
| carved birds hung in the air in four towns; the words of two towns did not fit their people | houses, ship and people have changed | hidden again, words laid again (four lines of the fjord town have a comma for a full stop) |

## The pages

Opened in headless Chromium. "Windows": drawn once by Direct3D 11 and Microsoft's compiler under Wine (`windows.mjs`, from `feature/walk-page-third`, not on this branch).

| Page | On develop | Now |
|---|---|---|
| the walking page, 20 places, with the crossing ([picture](walking-page.jpg)) | 16 made and opened; the gorge: `'MiddleCut' : no matching overloaded function found`; salt: `no painting bedsbare`; the ship: `a corner lies too far from the last`; home's hill: its teller does not build | all 20 open with no error; Windows: all 47 programs draw |
| the lamp's page | opens | opens |
| the walking page on the C# files, its yard (`walk-code`) | open | open |
| the listening page (`sound/hear.mjs`) | does not build: `CS7036 ... SurfHeard.RunLoud(float, bool)` | opens |
| the sea chart, the field guide, chart and purse, the city's paper map, the storm sea bench | open | open |
| the two paper tables, the two prints, the two experiments' pages, the three to listen to, the book of words | open | open |

[The other pages](other-pages.jpg). **Not looked at:** the sea's page of `walk-code/sea.mjs` (it wants a kept run of the sea bench). A rule's page has no rule on develop to show. `tools/sky-page/`, the
picture page and the story's play are not on develop. The kit, sea, sky and ashore benches make pictures, not pages.

## The test

`tools/walk-page/shaders.test.mjs`, one second, in the ordinary tools' tests: 100-odd shader halves of the walking page, the crossing and the lamp's page. With no browser each word and call is looked up
(`tools/lib/glsl-names.mjs`); with one, it compiles them. On develop's text of today the look-up names `MiddleCut`, `RockMiddle`, `RockMiddleAt`, `_GorgeOld`, `_GorgeDark` in the rock and `PeakClouded` in the water, the falls
and the mist. With no browser the compiling says so and is skipped.

## What the walking page still lacks, a walker's first sight first

By eye at the cay, home, the first landfall, the gorge and the Evening Door, beside the game's kept pictures (no Unity here).

1. **The sky.** The game's is full of white clouds with depth and a dark bank; the page's is nearly bare, with a few soft smears.
2. **The peak's cloud** from the cay and home: not drawn at all.
3. **Leaves.** Near the gorge's stream ferns and pine boughs are large flat plates, plainer than on the page online: the game's plants changed and the page thins them hard. The branch `feature/walk-page-third` has cut leaves for this, not merged.
4. **Home's forest.** In the game trees climb the peak; on the page it is bare green and brown, with a row of dark lumps at its foot.
5. **The sea** has no whitecaps from the shore.
6. **The Evening Door's rock** is broad and smooth where the online page's was finely broken: today's lava flows seem thinned too far (not followed up).
7. **The Ash Garden and the Mushroom Wood** have grown in the game, and where one begins is now high on a hillside. A new beginning, way and views have to be chosen by eye, so the finished page keeps these two as they are online.
8. **Home's dock:** the script that sails over steps off into the water beside it and cannot sail back. The page online does the same.
9. A thin dark line or two hangs in the air behind home's fishing houses, seen from the dock.

**To know before it goes online:** it is 114.3 MB and `publish.mjs` refuses over 115. The salt town drew 104 things on a phone's walk in one run and passed (92 at most) in another; the one online does the same (110). `arm.test.mjs`
fails by a hair at its 700 tries (2 of 653 step in water, 3 in 1,000 allowed) and passes at 2,000.

## The finished files

`tools/walk-sail/out/` on the cloud machine that made them; it is not kept, and they are too big for git. About ten minutes with .NET 8, from this branch:

```sh
B=tools/walk-page/build; T=$(mktemp -d); git fetch origin pages/walk:refs/remotes/origin/pages/walk
for t in Isle Hill; do dotnet build tools/walk-page/$t -c Release -p:Isles=$PWD -o $T/$t; done
dotnet build tools/walk-page/Cay -c Release -p:Cay=$PWD -o $T/Cay; dotnet build tools/walk-page/Door -c Release -p:Door=$PWD -o $T/Door
node tools/walk-page/isle.mjs $T/Isle/isletold.dll the-gorge,whale-bones,ash-garden,cap-wood
dotnet $T/Hill/hilltold.dll $B/home-hill-told 872,650,1310,990
dotnet $T/Cay/caytold.dll $B/cay-told
dotnet $T/Door/doortold.dll . unity/Assets/StreamingAssets/EveningDoor $B/door-told 24
node tools/walk-page/make.mjs --build --again
rm -r tools/walk-page/out/ash-garden tools/walk-page/out/cap-wood
git archive origin/pages/walk ash-garden cap-wood | tar x -C tools/walk-page/out
node tools/walk-page/make.mjs --only none
node tools/walk-sail/make.mjs --towns
PAGE=tools/walk-sail/out node --test tools/walk-page/opens.test.mjs
```
