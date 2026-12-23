# The giant landing (the city on the giant's back, one quarter from the ground)

Made fresh beside the old city code, which is untouched. `plan.md`: the quarter in plain words, its five, its rounds and what is
weak. `kinds.md`: the six kinds of building against the guide. The pictures stand here, the kinds' sheets in `kinds/`.

**Look first at `from-the-sea-noon.jpg` and `the-fold-low.jpg`.**

- **Code** (all in `unity/Assets/Boat/Scripts/`): the plan `IslandMaker/City/Villages/GiantLanding.cs`, the ground
  `IslandMaker/City/Grounds/GiantLandingGround.cs`, the kinds `IslandMaker/City/GiantLandingKit.cs`, what lies between them
  `GiantLandingWorks.cs` and `GiantLandingYards.cs`, the stuff they are made of `GiantGrowth.cs`. Ground key `giant-landing`.
- **The plan sheets:** `dotnet run --project core/Islands -c Release -- giant-landing <plan.png> [whole-giant.png]`.
- **A picture:** e.g. the arrival at noon:
  `node tools/kit-bench/bench.mjs scene giant-landing sea out/ --eye 92,2.6,-70 --at 214,17,262 --fov 39 --sun 52,205 --sun-strength 1.75 --sun-colour 1,0.96,0.88 --high 0.36,0.53,0.74 --low 0.74,0.82,0.86 --glow 0.25,0.22,0.16 --haze 2600,80 --whole 110 --reach 800 --size 1600x900`.
- **The kit bench** now paints a scene's ground at 2 cm a dot near the eye, not one colour a face: the hide's cracks show.

## What a builder with Unity does next

1. Compile (nothing here has been compiled by Unity), then picture ground key `giant-landing` with `tools/measure/city/ground.mjs`.
2. **The hide:** its cracks and plates are in the ground's own heights and looks, finer than play's ground mesh; they want the ground's
   shader. Without them the giant is a grey hill.
3. **The breath:** the whole ground and all on it rising and falling a hand's breadth, slowly, together. Nothing here moves yet.
4. Walk it: the rungs, the boards over the ropes, the ladders, the gangway and the climb have no colliders of their own; a great rope is
   0.6 m thick and must stop a walker or be stepped over.
5. Lamps (`KitRecipe.glows`, look `kit.pearllit`): the bench lights them, the game does not yet.
6. Distance levels: instance the lamps, stalls, barnacles and yard things; a middle shape for the shell roofs; count against D53.

## For the user to decide (the guide is not changed)

- **The head is the highest ground,** 37 m at the brow, where the guide has the brow at 21 m on seed 1. It is what makes the face read
  from a boat. Should every giant have a face?
- **The brow house has an eye:** the guide's "window of scales over the eye" is made as a great open eye above the giant's shut one.
- **A girth is two great ropes with the street a ladder between them,** 22 m apart; the guide has one rope every 20 m.
- **A rare colour, dulse red** (dyed from red weed), for knots, banners and lashings. The guide gives the city no bright colour.
- **Walls are dried weed,** paler than the guide's green; at the guide's own colour they are nearly black in shade.
- **The five** in the guide's `plan.md` say "not yet": this quarter's could be its first.
- The boats are each made of **one great shed scale**; the guide says only "small boats".
