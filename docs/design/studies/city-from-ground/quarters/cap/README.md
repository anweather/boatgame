# The cap landing (the town in the caps, one quarter from the ground)

Made fresh beside the old city code, which is untouched. `plan.md`: the quarter in plain words, its five, its rounds and what is
weak. `kinds.md`: the five kinds of building against the guide. **`inside/`: every room, who lives there and
its pictures.** The pictures stand here, the kinds' sheets in `kinds/`.

**Made to work as a town since:** `town/README.md`, with its maps and the newer pictures. The pictures here and the counts in `plan.md`
and `kinds.md` are of the quarter before that (43 buildings).

- **Code** (all in `unity/Assets/Boat/Scripts/`): the plan `IslandMaker/City/Villages/CapLanding.cs`, the ground
  `IslandMaker/City/Grounds/CapLandingGround.cs` (worn and drawn by `CapLandingDrawn.cs`), the kinds `IslandMaker/City/CapLandingKit.cs`, what stands between them
  `CapLandingWorks.cs`, the soft shapes `CapGrowth.cs`, the kit's grown skins `Kit/KitGrown.cs`. Ground key `cap-landing`.
- **The plan sheet:** `dotnet run --project core/Islands -c Release -- cap-landing <plan.png>`.
- **A picture:** e.g. the landing in a low sun:
  `node tools/kit-bench/bench.mjs scene cap-landing landing out/ --eye 299.4,3.15,111.6 --at 300,8,165 --fov 68 --sun 13,236 --sun-colour 1,0.72,0.46 --sun-strength 1.9 --high 0.32,0.42,0.62 --low 0.95,0.72,0.55 --glow 0.9,0.5,0.25 --haze 700,40 --lit 0.6 --whole 110 --size 1600x900`.

## What a builder with Unity does next

1. Compile (nothing here has been compiled by Unity), then picture ground key `cap-landing` with `tools/measure/city/ground.mjs`.
2. **Give the game what the bench stands in for:** the shade under a cap (`KitRecipe.canopies`: the bench dims the sky's light by how
   much of the sky each cap hides), and the lamps (`KitRecipe.glows`: each a light and a glowing face). Without the shade the town
   is as bright under its caps as outside, and the look is lost.
3. Walk it: doors, the stairs round the stems (steps 0.2 m) and inside the homes, the bridges and the gallery have no colliders of their own yet.
4. Distance levels: instance the undergrowth, a middle shape for the houses, count against D53.
5. Water: the milky pool and brook are plain sheets.

## For the user to decide (the guide is not changed)

- **The queen cap's size:** the guide's hall is 10.5 m high; here she is a living cap of 56 m with the hall in her foot. Keep?
- **Stem Street is 6 m wide, not the guide's 12:** at 12 m the caps cannot close over it and it is not dim.
- **The Ring goes round the queen cap** (as `caps.majors` says), not round the market (as the city's code draws it).
- **Most doors face the stem,** so each cap has a yard; the guide has them face out from it.
- **The caps' skins are red-brown** and only the walls and stems pale; the guide's materials give one pale buff for both.
- **The five** in the guide's `plan.md` say "not yet": this quarter's could be its first.
