# The lashed ships made light, and still themselves

The city of lashed ships laid light for a small machine used to lose its planks: slits near by, pale smooth hulls from 25 m, streets one bare slab
and lamps gone wherever the budget ran short. Now a hull is one closed skin with her planks painted on it. No Unity was here: all pictures are the
kit bench's.

**Look first at `figurehead-row.jpg`, then `hawser-street.jpg`, then `from-the-sea.jpg`.** In every sheet the left column is the whole city as it was,
the middle one what a player would have been drawn until now, the right one what they are drawn now; noon, a low sun, dusk, and last a look at what
stands 24 m off. `hall.jpg` is the hall of the twelve figureheads. `views.json` takes them all again.

## What was done

1. **A hull is one skin** (`HulkSkin`): her sides from stern to stem, her transom, bulwark linings and decks, each a sheet whose faces share all
   corners. A gunport's edges are lines of the whole sheet, so nothing can crack. Her strakes, butts, seams, the shadow under each strake, iron and
   its rust, worn tar and the weed at the waterline are painted (`HullPaint`), in tar, old tar, brown and bleached. Real edges are left where they
   show: wales, rail, ports, lids, patches, the stern's gallery and carving, a broken hull's torn end.
2. **The masts.** What keeps them from afar is little: a mast and each yard as one straight stick of three or four sides, a furled sail as one more,
   the stays and shrouds as they were, the mark sail whole. 6 to 8 triangles each. They were lost not by being few but by being thinned to nothing.
   At 25 m they are whole but for the rope ladders' rungs; at 100 and 300 m every mast, yard, mark of the whole city is there, and the lamps as the lights they are (their lanterns are too small past 55 m).
3. **What else fell apart:** street rafts, brows and gangways are painted boards; casks, coils, fenders and rope wrappings are painted shapes of few
   faces; the cabin windows are a painted row past 55 m, not one gold band. Awnings, nets and the hall stood it well once there was budget for them.
4. **For feet** (`TownFooting`): the same skins thinned as one stuff.

## What it costs (triangles)

| | Before | Now |
|---|---|---|
| Whole, all of it | 2,470,000 | 1,654,000 |
| Near, plain, middle | 1,381,000, 1,198,000, 752,000 | 713,000, 659,000, 382,000 |
| Skyline, sea, far block | 44,000, 19,500, 4,600 | 41,600, 18,900, 4,950 |
| Worst sight on foot (budget 150,000) | 146,000 in 131 draws | 138,000 in 270 draws |
| Places where nothing is drawn nearer than it should be | 11% | 30% |
| Places where the lines come in to half or less | 59% | 25% |
| For feet: all, most within 60 m | 1,710,000, 1,043,000 | 129,000, 111,000 |

The "before" for feet is `feature/every-town-kept`'s own count. The five ship paintings are 2048 by 1024 (the deck half that): about 6 MB together once compressed.

## What still gives it away

- **Twice the draws at the worst place** (270 for 131): each painting is a draw of its own in every cell of 10 m. If a small machine feels it, lay the
  four tones of a hull on one taller picture.
- Hulls beyond about 55 m have straight sides and square bows, and no rail on the poop.
- A plank is painted: with an eye against a hull no plank stands proud, and the same planks come round again every 14 m along her.
- Past 24 m where the lines are drawn in, port frames, ladder rungs, name letters and small lanterns go one by one.
- Deck houses are still loose boards thinned by the general step: one flat wall past 55 m, without its windows.
- Hand rails stop nobody in the shapes for feet; a rail is thinner than what is kept.
- The street boards are paler and more even than they were, most of all in the poor lane (`pump-lane.jpg`), which had greyer planks.
- A black band runs along the hall's side walls under the gallery, whole and light alike, before this and now: no room's light reaches it on the bench.

## Found on the way

- The kit bench drew the light of a window as a solid yellow cube before it. Mended (`Scene.cs`): only a lamp of the flame's own look is a box.
- A gunport's lit pane stood skew to the hull and showed through her side near the bow; a slanted look went past it right through the ship. Mended.
- The sail loft's door was jammed by a post in its doorway (`EveryBuildingIsEnteredByARealDoorIntoAClearRoom` failed before this). The post is moved.

## The page where one walks in a browser (`feature/walk-in-a-browser`, `tools/walk-page`)

- **Its shining plank gaps go by taking this branch, nothing more.** They were real gaps: the page thins each loose plank by itself. A hull is now
  one closed sheet, and its maker welds corners by place, so it stays closed.
- **But its ships would then be one flat colour each.** `SoupOf` in `Maker/Program.cs` reads a skin's corners, normals and look, and not `k.uvs`.
  To show the planks the maker must (1) keep a corner's place on the painting and not weld two corners whose places differ, as `KitThin` does;
  (2) pack two more numbers a corner for painted looks; (3) send each `KitPaintings.Of(look)` the town uses as a picture (half size is enough), and
  have the shader read it, repeating, in place of the look's colour.
- **Or, shorter:** take `TownLight`'s levels, which carry it already, in place of its own thinner.
- Its body walks on the triangles drawn; `TownFooting` is lighter and has the same decks.

## What other towns could take

- **A painted look** for whatever is many flat parts in one surface: the stilts' board walks and shingles (their report's worst fault), the fjord
  town's log and board walls, the giant's scales, the caps' bridges. `unity/docs/building-kit.md`, "Painted".
- **Casks, coils, fenders and wrappings** as they are now (`RigShapes`): the crew's own ship still draws its own coil as a chequered ring.
- **`TownFooting`** as it stands, for any town.

## To take it again

- Pictures: `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/hulks/light/views.json <folder> --thin`.
- Counts: `dotnet run --project core/Islands -c Release -- towns-light hulk-landing [sight | levels | feet]`. Tests: `HulkSkinTests`, `TownLightTests`.

Proof (2026-12-23, no Unity): the island maker's plain set 1,399 passed, 2 skipped; every town's budget 64 of 64; Kit 59, Boats 416, Ship 17, Citykind 17; the
bench's 12; lint --full "no errors". Not run: the long sets, and nothing has been compiled or drawn by Unity.
