# Land: the start; flax and the loom; timber and resin

## As a module (R25)

- **Is:** `Boat.Land` (R20): the islands raised, the village, the start, loose things, flax, the loom, timber, the canoe's yard, sandcastles, soft sand. Not the islands' plan (`../LandPlan/`) or the boats (they meet it through `LandFaces`).
- **Faces:** `LandFaces` (every boat, each wearing `ILandBoat`, and the dock's bell; filled in `Boats/LandFacesFilled.cs`), `LandCrew`; and `LandPlan/GroundHere`, worn by `Islands`: which world, how high, whose island, is it raised. Another module names `Islands` only for the raised islands themselves. **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the boats throw, naming the filler: a land that saw no boats would lose the raft at the start and the bell's raft, not be empty. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.Leaves`, `Boat.Light`, `Boat.Fire`, `Boat.Climate`, `Materials`, `LandPlan`, `Paths`, `Air`, `Far`, `Sky`, `Sea`, `Look`, `Patches`, `Save`, `Games`, `BoatPlan`, `Kit` and `KitDrawn` (it draws the wreck's pieces and the carried things itself from the kit's parts, `WreckParts`, `CarriedParts`, `PartsDrawn`: R41; before, it asked the boats through 8 members of `ILandBoats`); Input System, Collections, Mathematics (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Home's waterfall made again** (#1709, `-home-fall`): `LandPlan/HomeFallShape` (the water's way, its sheets, rock, pool, streams, stepping stones, spray), drawn by `Raising/WaterfallStepHome` with looks from `Resources/HomeFall`; `GorgeFalls`, `GorgeWater` and `FallsMist` under `_HOME_FALL`, `FallRock`. Tests: `core/Tests.Landplan/HomeFallShapeTests`.
- **The crew's wall at home** (`-our-shelf`): `OurShelf`, `WallRests`, `ShelfBook`, `ShelfKept`, `ShelfReach`, `HomeFinds`, `LooseThingsOnTheWall`, `Raising/WornMore`; how it goes together: `../City/Game/CLAUDE.md`, "The crew's wall".
- **Shaders:** `Shaders/`: `Land.shader`, `CliffRock.shader`, `BrokenRock.hlsl` (#1660: broken rock painted, the islands' and the Evening Door's), `RockMiddle.hlsl` (#1661: its joints and steps from 10 cm to 1 m; left out at low detail by `_ROCK_PLAIN`), `PatchCells.compute`, `SandPatch.compute` and `.hlsl`, `Footprint`, `Flame`, `FireOptions.hlsl`, `Coals`, `Smoke` (the boats, the city and the meteor use them), `FallsWater`, `FallsMist`, `BlownFalls` and `CliffBirds` (#1660). **Tests:** `core/Tests.Land/` (`CanoeBuildTests`, `HaulTests` and `LooseGripsTests` among them, the Editor's too until #1548), its Unity tests in `Tests/`, its own test assembly `Boat.Land.Tests` (R26): `FootprintTests`, `GlassSkipTests`, `IslandEyesTests`, `KitPostTests`, `PathTests`, `PlantShapeTests`, `RockTests`, `SandcastleTests`, `TorchTests`, `WashUpTests`, `FlaxTests`, `SaveTests`, `HomeAheadTests`, `IslandsAfterPlayTests`, `PalmShadowTests`, `QuayPostByPlaceTests`. **Scene part:** `Editor/`: `IslandsPart`, `SandPart`, `BuildingKitPart` (the kit; its looks are the material library's, `MaterialLibraryPart`, M02), `VillagePart`, `CastawayPart`, in `Boat.Parts` by `Editor/Boat.Parts.asmref`.
- **An island that runs with water after rain** (#1748, `-after-the-rain`, on in `-all-new`): `Raising/RunOffStep` draws it, near and far alike; the rule `LandPlan/RunOff*.cs`, the gullies `MadeIslands/Gullies`, the past rain `Sky/WeatherThen`, the sea's stain `Sea/SeaRunOff` (keyword `SEA_MET`, `LooksCompiled.RunOff`), the ear `Sound/StreamsHigh`. A river is seen in its whole bed; a stream with no bed of its own only as a rill on the sand (`GullyStream.bedless`, `seenFrom`), never among the trees. A forced weather makes none. `docs/design/studies/after-the-rain/`.
- **Files by job (R45):** `Village` is one class in four files: `Village.cs` (its fields, `Start`, the levels, `Update`), `VillageDock.cs`
  (the dock and what stands by it), `VillageHuts.cs` (the huts, the smokehouse, their rooms and light) and `VillageFires.cs` (the fire,
  sparks, smoke, the torches' glow); `LooseThings` in five: `LooseThings.cs` (keeping: each thing's state, resting, `Tick`, `Burn`),
  `LooseThingsMade.cs` (making each kind), `LooseThingsTimber.cs` (hauling and towing timber), `LooseThingsHands.cs` (carrying, looking,
  taking and letting go) and `LooseThingsShared.cs` (`LooseShared`, following the host, the save). A change goes in the file of its job;
  a new job gets a file of its own, each under 600 lines.
- **What a body stands on and what is over its head** (`Play/GroundUnder`, `SolidsFelt`; 24 December, a jump under the sail house put the user on its roof): the look down
  begins 3 m over the feet, and whatever is as high as the lowest underside over them is overhead and no ground: one walks under it where `Head` (1.6 m) fits, and a jump ends at it.
  A kerb or a stone up to `stepUp` (0.36 m) is stepped onto (`OwnWalk.LowThing`). A roof or a sail that is one sheet needs a face on both sides to be felt from below
  (`HomeVillageSolids.Stopping`). The home village's walls, floors, decks and steps are plain boxes (`City/Game/HomeVillageSolids`), its ladder a `ClimbLine` (`Faces/LaddersLaid`), and
  `core/Islands/HomeFeet` walks them all with the game's own feet and no game (`HomeFeetTests`): run it after moving anything one walks on at home.
- **A floor over a head (`HighFloors`):** the player's look for its ground begins 3 m over its feet, so an upper floor's collider is listed
  here and counts only from its stair. A new room upstairs lists its floor (`SmallPlaceShown` does); a stair is a slope, for a body climbs no step.
- **The village behind the eye is not handed over (#1647):** `VillageInPicture` leaves out each merged mesh none of whose 6 m squares (`LandPlan/SquaresBoxed`, plain, `core/Tests.Landplan/SquaresBoxedTests.cs`) is in the picture, once `VillageShade` throws its shadow. A village merged again (the great storm at home) lets its old shade go first, laid or half laid (#1803, `VillageMergedAgainTests`). Of a mesh that is in it only the stretch of its list with something in the picture is handed over (brief 602): its triangles lie in the order of 6 m squares round the village's middle, the ring twice in a row. Whoever reads such a mesh's triangles gets that order; `VillageShade` reads before.
- **Solid things are laid as depth first (brief 582):** from within 40 m `VillageInPicture` hangs the village's solid faces, joined by place in squares of 24 m (`LandPlan/SolidSquares`), drawn by `DepthFirst` (`Shaders/DepthFirst.shader`, before anything is painted), so a dot behind a wall is never worked out. Only faces that hide are in it: nothing cut, bent by wind or see-through, and it is off while a painted mesh is hidden. The castle town does the same. Not on Metal; `-no-depth-first` leaves it out, to compare.
- **By day the village throws only what the sun meets first (brief 602):** `LandPlan/SunMeets` finds it, `LandPlan/SunStretches` keeps it as a bit a triangle for each hour of the sun's path, `VillageShade` hands it over (`JoinedPieces.Keep`). The moon's next hour is found from where it stands (`SunStretches.Ahead`, brief 614); whole until then, and in the squares a lamp that moves reaches (`Sky/FireShadow.Reaches`): **whoever lets a light throw a shade names it with `FireShadow.Name`**, or its shade has holes by day. `-shade-all-day` is as before. Checked by `ashorelaid.dll where 1 -all-new --sun-meets 9,12,17` (dots of the shadow that differ, in a million).
- **The village's own fire throws a list of its own (brief 614):** `LandPlan/FireMeets` finds once what a light that stands still meets first, `FireShade` throws it, only the sides a picture can read (`LandPlan/SidesInPicture`). `FireShadow`'s shadow layers keep it from the sun's: `Everything` is thrown by all, `SunsOwn` by all but such a fire, `FiresOwn` by it alone. A light that never moves says so (`FireShadow.Cast(light, stands: true)`). Checked by `ashorelaid.dll where 1 --at village-night --fire-meets -all-new -land-first`; pictures by `BENCH_SHADE_FIRE=whole|first` with the kit bench's `--shade-light`.
- **Joined meshes keep no second copy (brief 582):** `Raising/TrisOnTheCard` writes a joined mesh's list of triangles straight into the card's, tried once on four corners; the log says `JOINED meshes keep no copy in main memory`, or that they stay readable. `JoinedDrawn` asks it.
- **An island is seen whole or not at all (brief 586):** its handing over has frames between its slices, so `Raising/LandComing` shows it only when all is handed over and solid and the leaf sheet its plants wear is painted (else its woods stood in plain shapes and changed before the eye); till then its far shape stands in, or nothing. The sheet is asked for as the making begins (`RaisingStep.LeavesPainting`), waited for 10 s at most once the rest is there, never where two nearer islands hold the card's two sheets; the log says `ISLAND LEAVES`. What a step draws by itself asks `RaisedIsland.Stands`,
  not whether `raising` is over, or it shows on an island that is not there yet.
- **An island is let go without waiting (brief 582):** a step whose worker may still have a mesh in hand says so by `InHand`; such an island is put out of sight and goes when the work is done (`Frame/LeavesWhenDone`). A new step that bakes on a worker answers it too, or its `Drop` holds the frame.
- **The sun's farthest ring of shadow only where something is that far (#1647):** `Menu/ShadeRings` asks `LandShownStep.Within` (`LandPlan/PictureEnds`, plain, `core/Tests.Landplan/PictureEndsTests.cs`: does every look meet the ground before a distance) right before a camera is drawn and lets the pipeline draw three of its four rings, the three at their own places.
- **A wood's shade is thrown apart from what is seen of it (#1647):** `ForestStand` draws only the trees in the picture, with no shadow, and hands `LandPlan/ShadeSquares` (plain, `core/Tests.Landplan/ShadeSquaresTests.cs`) over for the shade alone, a draw a kind and 24 m square with a box of its own, as `PalmStand` does; one list with the whole island for its box goes whole into each of the sun's four squares of shadow.
- **Said once (#1789):** `StoodPlaces` (what a stand of plants has on the card, for all four stands), `GatheringFire` (a fire that burns as the village's does, elsewhere; `FireHeld` says whose, the nearest one's, has the
  village fire's place on the ground's light), `VillageSaved` (the mast, the loom and the canoe's yard in a save), `Castaway.HasBegun` and `MaySkip`, `Village.FireLit` and `FlameLook` (answered when there is none).
- **Plain parts in the core (R47, part A):** a scene class hands its sums to plain classes `core/World/World.csproj` compiles,
  so a sum is changed and tested there (`core/Tests.Land/`): `ShrineShape` and `ShrineShapes` (the shrine's stones, timber, carving and
  shells, from `Shrine`), `CastawayPlaces` (the castaway start's crossing, storm, valley and glass places; asked there, not of `Castaway`),
  `VillagePatchesPlan` (burnt thatch, scorches and charred wall panels, from `VillagePatches`), `GamePostHand` and `GamePostState`
  (a hand's strike, hold and let go, the round's state written and read, from `GamePost`), `WashUpPlan` (adrift, lost and the shores,
  from `WashUp`), `KitRoofs` (the kit's roofs, banded, taken off and put back, from `BuildingKit`), `HeapShared` (from `Sandcastles.cs`),
  `VillageLights` (the glow, daylight, the fire's logs and sticks, the rooms' light, from `Village`), `HutInside` (a hut's rafters, net
  and flax, from `VillageHuts`), `DockPlan` (where the dock's things stand, from `VillageDock`), `VillageStandInsPlan` (from
  `VillageStandIns`), `Pointing` (a look on a point or a rod, from `GamePost`, `DockBell`, `WorldSwitch` and `VillageMast`),
  `SandcastleAim` (which mound a mould would stamp, from `Sandcastles`) and `TowLine` (from `Tow`).
- **The home island's places (#1555):** `HomePlaceRecipes.Of(plan, kind, drawn)` builds one on the drawn ground
  (`HomePlaceBuilt`): `whole` and `plain` kit recipes and the block in `whole.block`, laid at `Corner(plan)` turned by `Turn`;
  the great old tree instead as `GreatTreeShape`'s three shapes at `level`, its `stems` for colliders; the spring's
  `waterAt` and `waterRound` for its water. Not raised in play yet (#1565).
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`; the quick scripted run's hash; the golden views (the dock, the hill, a hut). The rest of this file is its detail and its gotchas.

## How fire looks (X31)

The game's fire is B, the baked flipbook (X38 and after, below; `Fire/FireOption`), and since X39 the only one: the
village's hearths and its burning buildings (`VillagePatches`, a few big masses on the ship's sheet, as the ship's fire; how their particle systems begin is `FireParticles`, the raft's and the ship's too)
moved onto it, and X31's noise-torn tongues (`_FireMode` 0, `FlameLocal`) taken out of `Shaders/Flame.shader`; what this
section says of the tongues is their history. Every fire's flames are particles drawn by `Shaders/Flame.shader`, soft
where they meet the ground or a deck (the scene's depth, over 0.35 m), with a faint shimmer of the air over them within
70 m (a pass of its own before its light, `_Shimmer`). `_Round 1` keeps the old soft round glow (the village fire's glow
from afar and through fog, a torch's in fog, every meteor speck). Smoke (`Shaders/Smoke.shader`) is a billowing puff with its own slowly turning billows (from its
middle, found the same way), darker underneath and soft on the ground; the valley's and the ship's start thick and dark
at the root and grow paler and thinner as they rise, and the valley's drift with `WindOverLand`. The valley's burnt ground
(`Faces/Shaders/ValleyCells.hlsl`, read by `Land.shader` and the grass) is read at a place warped at 7, 2.2 and 0.7 m and
softened over four taps, so no cell's square or the fire's diamond shows: char with drifts of grey ash, singed tufts left
near the edge and a singed band beyond it; the grass's edge is torn by the same noise.

Round two (X32). The village's fire is a bonfire: a cone of sticks over its logs, tall tongues (`Bonfire`: 70 a
second, up to 2.1 m/s), sparks rising and drifting (`Sparks`, the round glow stretched), and its flames and sparks
simulated even while off screen (`AlwaysSimulate`: an emitting system started out of view kept zero particles before,
which is why the fire was a hand-high smear). A fire lights what has no Unity light of its own, the ground, its grass
and the smoke, through `Light/FireLights` (eight slots: the village's fire, its three nearest torches, the valley isle's
front in three places, the ship) read by `Light/Shaders/FireLight.hlsl`, each flickering by its own beat; the kit's
things, the sails and the players keep Unity's point lights. The one great fire away from the village (the ship's, the
valley's) lights the sea through `FireLooks.Far`, the sea's last `_FireAt`. The valley's front is a wall of low wide
flames sized to how many burning cells each emitted flame stands for, with a taller
tongue at about one cell in five, its smoke a pale sheet (`Smoke.shader` `_Sheet`: soft billows, a wide edge, big
puffs leaning with the wind, faded within a few metres of the eye) lit warm from below, and over it a few tall soft columns rising and leaning downwind from where the front's lights are (`ValleyChemShown.RaiseColumns`, `Smoke.shader` `_Column`: one stretched particle a column, billowing by noise in the shader, faded from 40 m to 14 m from the eye so none walls off the view; at most 90); a valley flame fills at most 4% of the screen (`FlameScreenMost`), so near ones stay tongues; smoke is lit from below in a redder orange than the flames (a yellow light on grey smoke against a blue night reads olive); its burnt ground black where it still burns or smokes, grey ash in
soft drifts farther back, singed tufts in clumps and embers glowing in the smoking char. The ship's fire grows with how
much of her burns (`PatchesShown.Grown`, from 600 burning patches to three times at 5400): bigger, longer flames, more
smoke, a brighter, wider light. Her flames rise from her deck and rails (`PatchesShown.OnTop`, the patches of no hull
side, mast or sail), gathered into big sheets leaning downwind; down her sides and up her masts only small tongues where a
plank burns through; her smoke dark, lit orange from below. Her burning planks are dark char glowing in
cracks only in slow-drifting hot zones where a patch burns fiercely (X33) (`KitPatches.hlsl`), plain char between, not lit whole. Films: `tools/views/near/x32-fire-films.txt`.

Round three (X33). A flame's top is soft and ragged, breaking into wisps as it rises and fades (`Flame.shader`: a finer
octave of its noise and a looser edge, more so as its particle's alpha falls), white-yellow at its core to orange and red
at its edge; with `_Cover` (`Village.FlameCover`, the valley's own) it darkens a little of what is behind it, so a flame
by day reads orange, not washed out (premultiplied: `Blend One OneMinusSrcAlpha`, the round glow covers nothing), and fire
flames draw after the smoke (`FlamesQueue` 3010). The ship's flames shrink and fade sooner late in life, so no detached
petals float over her; her smoke is soft sheets (`_Sheet`, smaller and fewer (they cost the frame), faded from `SmokeFadesTo` 8 m to 3 m of the eye, `_SheetFrom`/`_SheetTo`),
not round balls. By day a flame keeps almost none of its halo, its edge crisper, deeper orange. The valley's flames, lights and smoke stand where the ground draws its fire, not at the cell
itself (`CellWarp.GroundWarp`/`DrawnAt`, the C# copy of `ValleyCells.hlsl`'s warp, inverted), so the flames sit on the
glowing strip; a fire light has a width (`FireLights.Hold(..., wide)`, `_FireLightSoft`), the valley front's 6 m, so a
front lights the ground round it evenly; smoke takes the fire's light mostly at night (`Smoke.shader` `Night()`), a column
most at its foot; the valley's sheet smoke starts above the flames, rises slowly, leans far downwind and swells less, so
it lies as a ragged bank low over the front and the near ground stays clear (letting it nearer the eye by night stood a
lit column in front of the eye as an orange wall, round 4, undone); the columns fade from 40 m to 14 m from the eye. A torch's flame is one narrow tongue about twice its head's height, rising from the top of the head (`Torch.FlameAbove`), leaning with the wind and flickering in size, with a
few sparks and a thin smoke (`Torch`). The burnt ground farther back is mottled grey and black with bare earth and streaks
the fire spared along the wind (`GroundCells.Wind`, `_ValleyCellsWind`), its embers more and brighter. Views:
`tools/views/near/x33-fire-views.txt` (X32's and the meadow by night turned toward its front); films
`tools/views/near/x33-fire-films.txt`.

Round four (X34, the user on the bonfire at 3 m by night: "the fire tongue on the top left"). No flame floats off whole:
every fire's flame particle is born whole and rooted and only shrinks and fades as it rises (`Fire/FlameLife`: its
size over life from whole to nothing, its alpha gone by four fifths of its life; the village's fire and hearths, the
torches, the ship's patches and the valley's meadow all take it), and a flame fading with age is eaten from its root
up (`Flame.shader`: the root's fade rises with `fading`), so an old one is its torn tip alone, never a closed teardrop.
The bonfire's tongues are taller and slower (`Bonfire`) and stand with their roots at the bed (the
renderer's pivot). Views and the 10 s film at 3 m: `tools/views/near/x34-fire-views.txt`.

The village's smoke (B128, found filming: "from the hilltop a very tall, thick grey column, almost like a waterspout").
Each puff is carried, not thrown: it leaves the fire with no speed of its own and `Village.Carry` gives it a rise that
fades as it cools (`SmokeRise` 3 m/s at the fire to a tenth of it, `SmokeRising`) and the wind's drift that grows as it
leaves the fire's shelter (`SmokeCarried`, 0.8 of the wind, at most `SmokeCarriedMost` 7 m/s, `SmokeDrifting`), so the
plume rises a few metres, bends downwind and streams with it; the particles' noise (`SmokeStir`) wavers it. It is thick
at the fire and thins and spreads as it goes (`SmokeSpreads`), gone by three quarters of its 30 s, so it is seen for
about 20 m of height in a calm and lies along the wind in a breeze. Its puffs are drawn youngest in front, not by
distance: sorting big overlapping puffs by distance swapped them from frame to frame and the column jumped in
brightness. The smokehouse's smoke is the same, fewer puffs. Views and films: `tools/views/near/b128-smoke-views.txt`.

Brightness first (X36, the study `docs/design/studies/fire-rendering.md`, step 1). A flame's colour is its heat as a
hot body glows (`Fire/FireHeat`: a heat of 0 to 1 is 1000 to 4000 K, climbing slowly, coloured by the blackbody's
colour; recoloured in X41 so its brightness opens fast from a dim edge to 1.25 at the core, giving a deep red where the
flame first shows, a bright orange body and a cream core a little past white in red and green, never lemon yellow), read by
`Flame.shader` from a ramp texture every shader sees (`_FireRamp`, `FireLooks.Ramp`, handed in before the first scene);
its halo takes the ramp's dull red; by day it is lifted 2.2 times (`DayLift`), as the eye takes in a flame against daylight, so a torch by day still reads orange. Everything past white glows into the air round it: Unity's bloom on the game's
camera (`Sky/GlowShown`, its numbers `Sky/GlowLook`: threshold 1.2, held where our tone curve puts it, `ToneCurve.GlowFrom`, so a white cloud or sail does not glow; quarter-size
start), with the camera's post-processing on for it (the game had none). `-no-glow` leaves both off, to measure them.

The fire's experiments (X40, the user: "do a few different options here and experiment"); B is the game's fire since
X38, and R39 took the others (A, C, D, E and `-fire`) out of the code; what follows says what they were. A is X31's
tongues. The others gave the bonfire, the torch, the ship and the meadow a
copy of the flame material with `_FireMode` and the fire's own baked sheet (`Resources/Fire`, X37), billboard particles
with a stable random and age in `TEXCOORD0.zw` (`FireOption.Streams`), the bonfire few big long-lived particles
(`FireOption.BonfireFlames`: B and C 3, D 6, E 8) and the torch a few that follow its head (`FireOption.Torch`); the hearths, the
huts and the meteor stay A. In `Shaders/FireOptions.hlsl`: B the flipbook, two frames slid along their motion and
blended; C a rising volume marched 20 steps through an ellipsoid inside each particle, carved by rising noise and cut
by the scene's depth; D domain-warped noise cards (two noises at scales 2 and 4 multiplied, a squashed upward scroll, a
hard edge and a thin band at a lower level for the sheets, a noise-bent height cut, heat by how far past the edge);
E the flipbook carved by D's sheets. Views `tools/views/near/x40-fire-views.txt`; sheet `unity/Builds/pictures/X40/`.

B dressed after Red Dead Redemption 2 and Ghost of Tsushima (X38): **the ramp is linear light** (`FireHeat.Light`, the
seen colour to the power 2.2, `FireHeat.LightRamp`): the ramp had held screen colours used as light, so every colour
was lifted once more on its way out and orange read yellow. The flame (`FireFlipbook`) has a floor on its heat
(`EdgeHeat`, a red-orange edge), a steeper heat curve, cooling up the card (`_FireCools`), soot that holds back the
flame's light and covers it (grey-brown by day, `_Soot` more on the ship), tops torn away up the card (`_Torn`), and a
second lick layer (`_FireLayer`, `FireOption.Licks`: a few added flames, lighter, faster). Each sheet's hot, cools and
soot come from `FireOption.Colours`; the dressed material keeps its source's draw order. The bonfire is low and wide,
its logs and sticks charred with cracks glowing near a coal bed (`Shaders/Coals.shader`, `Village.Burns`; `_Burning`
by the fire's flicker), fine white-hot sparks and sooty smoke from the flame tips. The torch is wider and taller,
drawn a little toward the eye (`_TowardEye`) so the head's cut end does not cover its root. The ship's flames are
ragged heights (`PatchesShown.Masses`), with dark smoke off the tall ones' tops. The meadow's front, under B, is
X43's below; it does not take
`FireOption.Masses` (its fade hid them all). Views `tools/views/near/x38-fire-views.txt`; rounds and sheet
`unity/Builds/pictures/X38/`.

The field's fire (X43, after the study `docs/research/fire/field-fire.md` on the research branch: "a thin, bright,
ragged line of tall flames on black ground"). The light is in the flames, not the ground: a burning cell's ground glows
only on the leading edge (`ValleyCells.hlsl`: burning and not yet scorched) at about a fifth of before, and past about
60 m (`LineFrom`/`LineBy`, by the pixel's size on the ground) as a thin orange-red line on the edge's unburnt side
(`RimBright`) with no wide glow; behind it a few small red embers die out with the smoke. The meadow's flames stand only
on edge cells (`ValleyCellLook.PickEdge`: burning beside unburnt ground; every cell in its turn, `Stride`): each a
tongue of the bonfire's sheet (`FireOption` "blaze", 1 to 1.5 m, up to twice that at the head where the edge runs
downwind, leaning with the wind, set back into the burning band by up to `TongueDepth`, of varied brightness) and now
and then a low wide card of the meadow's sheet (`ValleyChemShown.Tongue`). Within `WallNear` of the eye every edge cell has its tongues each emit, so the near front is one wall.
Grass in a burning cell stands as black stubble in silhouette, and grass within a few metres of one is lit orange
(`Grass.shader` `NearFireLights`, `ValleyCellsFireNear`); the three front lights are dimmer and narrower. The smoke rises from the line
in a few big sheets leaning downwind, pale, lit deep orange only within a few metres over the flames
(`Smoke.shader` `_LitLow`, `FireLight.hlsl` `FireLightUnder`). By day a flipbook flame is cooler and more torn
(`FireOptions.hlsl` `_DayCools`, `DayTorn`), and the sky no longer dims for a fire once the sun is up (`Sky.FireDims`).
The big fires' heat haze bends the scene behind their upper half out to 70 m (`Flame.shader` `HazeReach`, `HazeBends`).
Views `tools/views/near/x43-fire-views.txt` (the meadow's eye stood before its front, `front=`); rounds
`unity/Builds/pictures/X43/`.

The fire's leftovers (X44). Within `WallNear` every edge cell's tongues spread along the edge (`WallSpread` 3.2 m, the
cells are 1.5 m), so the near front is one wall with no dark gaps where a burning cell has gone out beside grass that
has not caught. Far off the edge is an iso-line of the leading edge a fixed `RimPixels` wide on the screen
(`ValleyCellsLead`'s `fwidth`, handed in by `Land.shader`), deep orange-red and kept under white (`RimBright` 1.25: past
white the tone curve turns it cream), so from 150 m the front is a thin bright thread with its flames on it. Burnt
ground ages: an ash cell's scorch byte rises from `FreshAsh` (200) to `Ash` (255) over `AshAfter` (60 s) in six steps
(`ValleyCellLook.Age`, its chunk looked at again each step, the run-ahead too), and the ground draws fresh ash as black
char and aged ash as grey drifts. A cell smokes about a second after its fire, so its embers die within a cell or two
of the front. The trees and plants (`ForestTree.shader`) take the fires' light. The beach's driftwood and the fallen
palms were wound inside out, so the plants' shader lit them as their undersides, black on the sand by night; they face
out now (`PlantShapeFacesTests`), and beach plants under the open sky take its full light (`PlantStand.OpenSkyFoot`).
The flora was left out of that until #1700: `FloraStand` now sets `_LitAlike` and `_FootLight` (`FloraStand.FootLight`), as a stand that draws
with `ForestTree.shader` must; without them its trunks are black and its leaves foil.
The torch cools more by day (`_DayCools`, `FireOption.TorchDayCools`). Views `tools/views/near/x44-fire-views.txt`
(with the burn from above after 120 s, and the beach's sticks); rounds `unity/Builds/pictures/X44/`.

The torch by day (X45, after X31's dusk photo `X31/refs/torch-1.jpg`). It read as smooth orange blobs. By day only
(`_DayTear`, `FireOption.TorchDayTear`, times the sun's light), its flipbook is bitten by rising noise at its edges, never
added to (`FireOptions.hlsl` `TornByDay`: an added noise grew loose flecks in the air, round 1), so the licks tear; its
core at the head keeps its full heat (no `_DayCools` there), so it goes pale cream; its cover falls with its heat, so
the outer tongues are see-through; and its soot no longer covers (it showed as a brown glassy lobe). Its smoke by day is
dark (`Torch.DaySmoke`, `Torches.Daylight`: 1 from 8 h to 17 h, 0 from 19 h to 6 h) and 2.4 times as much
(`DaySmokes`), and starts `SmokeAbove` up the stick from the head (it started beside it: the shape's offset was
along the stick's local up, which is sideways on an upright torch). Night and the bonfire are unchanged. Views
`tools/views/near/x45-torch-views.txt`; rounds and sheet `unity/Builds/pictures/X45/`.

A volumetric fire (a box marched through, 32 steps of rising noise) was tried on the village's fire at 6 m at night
(`unity/Builds/pictures/X31/volume-trial/`): smoother, but one lump with no separate licks and a flat top where its box
ends, a box a fire to place and a march over every pixel it covers; not clearly better than the tongues, so not kept.
Pictures: `node tools/views/views.mjs tools/views/near/x31-fire-views.txt <folder> --game -views-saved --game 1920x1080`
and `node tools/measure/boats/boat-fire-look.mjs <folder> [--film 8]`.

The forest island's cliffs (C185): `Raising/CliffsStep` (the model, `-no-cliffs`) and `Raising/CliffRockStep` (the rock
drawn and solid, streamed near the eye; `Shaders/CliffRock.shader`), checked by `node tools/measure/land/cliffs.mjs`
(`../../../../docs/islands-and-land.md`, "The forest island's cliffs").

The land asks for this machine's player through its own face, `ILandCrew` (`LandCrew.cs`, R16, D22): an `IHere` (who stands
where, their deck, hands and load, and how to put them somewhere: every module asks that by `Crews.Here`) with what only
the land's own things ask: whether it can board, what it looks at, weariness, sinking, a haul, a shock; `LandCrew.Mine` is `Crews.Here`. `Sailor` is one; no land file names `Sailor`.

The land is an assembly of its own, `Boat.Land` (R20), below the boats. It asks for the boats through its face,
`LandFaces` (`LandFaces.cs`): `BoatsHere`, every boat as an `ILandBoat` (which `Boat` wears: its design, stowing, laying
on the sea, the mast and the sail, its cargo, its tie), and `Boats.BellBrings(player)`, the dock's bell bringing the striker's raft;
the game fills it once its assemblies load, before any scene (`Boats/LandFacesFilled.cs`, R31). A boat held across frames is checked with
`LandFaces.Gone`, not `== null`, so a destroyed boat reads as gone as it did. The boats' plain plans it uses
(`BoatDesign`, `HullPlan`, `OwnRaftPlan`, `SailCloth`, `Grips`) are `Boat.BoatPlan`'s, below it. Its scene parts are in
`Editor/`.

## The start: wrecked, the starting wind, the gust, washing up

Code in `Assets/Boat/Scripts/Land/` (`Castaway`, `WashUp`) and `Sky`. The
decision: D16, `docs/design/adr/0016-the-game-begins-wrecked-and-finding-the-way-is-learned-in-steps.md`.
Glossary: the start, starting island, starting wind, first trip's gust, new
mast, skip point, wash up, lost.

### How a game begins (`Castaway`, D16)

- With `-cay-made` (off) the starting island is the made cay: `../../../../docs/islands-and-land.md`, "The starting cay made".
  `Castaway` then lays its parts by `CayPlan` and wakes the player lying down.

- Wrecked on the starting island (`IslandPlan.Wreck`), with logs and a mast
  on the beach to carry to the shallows and lay into a raft. The raft itself
  waits there hidden until needed (`Boat.Stow`) until it is built. The logs
  and the mast are loose things (`CLAUDE.md`).
- **A played build begins this way. Play mode in the Editor and every tool
  begin aboard the raft off the village** (a build too, with `-aboard`;
  `tools/make/net.mjs` passes it).
- To try the beginning in the Editor: in Play mode,
  `unity command eval "Castaway.Instance.Begin(); return 1;"`.
  `Begin` lets a forced storm go first (`Storm(false)`, B63), as the other skip
  points do, so a game begun after F8 has no storm overhead (`tools/measure/land/skip.mjs`'s
  last line).
- **Gone on from a save the start opens where one was** (brief 661): `SavedStart` reads the save before the scene is there (`HomeAhead`), `WhereOneWas` (Save, plain) says where one was or why it cannot be told, and `OpensAtTheSave` (plain, `core/Tests.Land/OpensAtTheSaveTests.cs`) when one is let in: as soon as the ground there is solid and its houses stand (20 s at most), at sea at once. The islands are looked at round that place (`StartPlace.Eye`), the wake-up island is made ahead only where one was on it, home only within `Reach.BuildWithin`. A save that cannot tell goes the old way and the log says why (`SAVE not opened where one was`). Lines: `SAVE opens where one was`, `START at the save`, `SAVE one is where one was`.
- The player is held, the picture dark, until the island's ground is there under them, however long that takes (`StartHold`, plain, `core/Tests.Land/StartHoldTests.cs`); then until what is seen from there is
  raised (`Islands.SeenFrom`) or its far shape stands in for it, which for home is bare land made in a second or two, its woods put on once home stands; after 30 s nothing more is waited for (#1708), but for home's shaders while they are in hand, 5 s at most (`FormsInHand`, #1816). Home comes up unseen behind it (`RaisedIsland.comesUnseen`) and takes its place whole; nobody can be there before (`core/Tests.Integration.Islands/HomeIsFarTests`). Meanwhile the cay is made and raised before home (`CayAhead`,
  `LowWork.First`), a frame does 60 ms of raising and not 2 (`FrameShare.InTheDark`), and what lies out of sight (the ordinary islands' plans and homes, the near isle's village, who knows which shore, how low home's eaves hang) waits
  until home stands (`LowWork.OutOfSight`, `LowWork.InTheDark`): put new work for a far place there. One line at the foot says *The islands are being made.* (another past two minutes, another when the ground cannot be made) over a thin line that grows with
  the work done (`Islands.Work`: the steps made, raised and made solid), never with the clock. A game that opens elsewhere (`StartPlace.Eye`) keeps the 30 s: its ground is not the wreck's.
- A crew member's machine follows the host's raft (`Castaway.Follow`): a host who loads a save from before the raft
  was built, or with fewer logs laid, takes the crew back to that (`Unbuild`, B16), not only onward; a host's jump
  takes the crew along aboard the raft; one who joins a crew whose raft is long built and gone is put aboard it,
  not on an empty beach.

### The skip points

F6, F7, F8, F9 (or `SkipToRaft`, `SkipToVillage`, `SkipToStorm`,
`SkipToOpenSea`): the raft built, the village, a storm at sea (a forced storm sky
and by hand (`ForcedStorm`, B515) a great storm's wind over the sea the weather's own greatest storm raises at its heart, about 10 m at 1 in 15, 4 km from land), and the open sea in the
weather as it is. F9's open sea (B206, `OpenSeaAt`) is out past the home waters, where storms come: 2 km
(`OpenSeaPastHomeWaters`) past `homeKm` plus `homeFadeKm` from the home island's middle (12 km by default),
on `StormAt`'s bearing from it, or the first place ring by ring and bearing by bearing from there with no land
within 4 km (`GlassFromLand`); fixed by the seed. `SkipToSea` (the tools, the scripted run, `NetSession`) is
still `StormAt`, 3.7 km from home inside the home waters, where no storm comes overhead and the weather is
the same in every run. F11 is the flax (`CLAUDE.md`). The skip points
skip the gust (`SkipTheGust`: the mast whole, the spare back) and leave no
starting wind. Each puts the raft where it floats on the sea there, still and
level with the water under it (`PutOnSea`: `BoatAfloat.Floating` and `BoatAfloat.Level`, then laid again at its next physics step
by `BoatAfloat.LayOnSea`, B37), never at a fixed height that a high sea's crest or
trough would throw it out of; F6 lays the raft it has just built. A load and
the tools' `Place` still put it where they say. `node tools/measure/land/skip.mjs` (Play
mode) checks it in a 4 m swell and the storm's sea: F6, then F9 and F8 three
times each, the raft within 0.2 m of its floating height at the skip, under
0.5 m off it and under 30 deg of tilt over the next 5 s.

Shift F7 (`SkipToForest`, debug panel "forest island (Shift F7)", B155): aboard the village canoe (launched by
the skip if the village has not built it yet, `CanoeYard.LaunchNow`; the raft if there is no canoe) in the forest
island's cove, off its landing (`CastawayPlaces.ForestLanding`), facing it. Shift F8 (`SkipToCrossing`, "crossing
(Shift F8)"): the same, halfway from 60 m off the village's dock (`CastawayPlaces.CrossingFrom`) to there, facing the
forest island. Both as the other skip points: the storm and the starting wind gone, the boat laid on the sea.
The raft may cross (D34, amended 2026-12-23): nothing holds her back since the canoe was shelved and a world begins fair.
`node tools/measure/boats/crossing.mjs [--film <folder>] [--boat canoe|raft]` (Play mode) sails the crossing both ways in the
village canoe, paddled and sailed (the player sitting aboard, the crew's stroke as `Boat.row`; out from 160 m off
the dock, home from 60 m off the landing out along the cove, `CastawayPlaces.ForestOff`), or the raft under the woven sail,
steered by the way round (`CastawayPlaces.CrossingWay`, `TallLand.Approach`, B155: the straight line to the cove crosses
the island on every seed, so the way rounds it 200 m off its widest shore, turning at each mark within 80 m,
`Probe.SteerBy`, and comes in from the cove's mouth, `TallLand.Mouth`, 250 m out along the cove), each leg from
a whole mast (T22); its film moves the world's clock on to the first clear hour of the next two days
(by day, no storm or fog, the air clear to 1.5 times the island's distance, `WeatherAhead.At`) and looks from
the bow, past the mast;
`node tools/check/sailing.mjs cross` sails it in the core on seeds 1 to 3 (`QuickRun.Cross`, by the same way round,
`QuickRun.CrossingWay`, in play's wind and sea, `CrossingSea`, T28): the canoe paddled and sailed, paddled, and the
raft under the woven sail.

Shift F9 (`SkipToGlass`, debug panel "glass sea, <day|dusk|night> (Shift F9)",
B73): the glass sea for playtests. The raft on the open sea in the middle of a
calm, `GlassInto` (30 s) into its dead wind, by day (13 h); pressed again
straight after, the same place at dusk (17.9 h: the sun setting), at night
(0 h), by day again (`GlassNext`, `GlassHours`). The place (`GlassPlace`,
`GlassAt`) is the first, ring by ring and bearing by bearing from `StormAt`'s,
with no land within `GlassFromLand` (4 km) and a calm coming within
`GlassLooks` (6 h of the clock): some calm sites never calm (`StormAt`'s
among them, seed 1). The calm is brought as `-calm-in` brings one
(`WeatherAhead.CalmIn`, moving the weather's start: nothing random), the hour
moved on with `Sky.ShiftHour`; both are the host's and shared, and a crew
aboard comes along. It holds for the rest of the dead wind (3.5 to 7.5 min),
then the wind comes back as it would. `GLASS` lines in the log.

- `node tools/measure/sea/glass.mjs [folder]` (Play mode): presses it four times; after
  each, the hour, the sun's height, the weather's wind, the wind the sails
  feel (under 0.2 m/s, B87) and `tools/measure/sea/calm.cs`'s small waves, and a picture
  from the raft; then the raft under full sail set going at 2 m/s, its speed,
  the wind on its sail and its pennant's droop every 10 s for a minute
  (`--no-sail` leaves it out); then the end of the dead wind and the wind back (the game 8 times as fast).
  `--reflect` measures the glass's reflection instead (`../../../../docs/sea-and-waves.md`, B74 and B90),
  `--moments <n>` the night's glass at n moments.
- `node tools/make/net.mjs <folder> 130 local glass`: begun wrecked, the raft made
  with both aboard, the host presses four times 20 s apart; each machine's
  hour, sun, calm and raft 8 s after each press, and where the joiner is.

### The starting wind (B35)

- Blows from the moment you are wrecked, 1.6 straight for the village's dock
  (`IslandPlan.BreezeStrength`, the starting island's `villageWay`), whatever
  the weather, until you have landed. The world's own wind blows the same way as hard for its
  first half hour (`Sky/FairStart`), so the first crossing takes the same six minutes whenever it is made.
- Landed (B39): the raft tied to a dock post, or one of the crew on the home
  island's ground or the dock (`Castaway.Landed`; `BREEZE let go ... : <how>`
  in the log).
- `Castaway.BreezeUntil`, `Blow()`, the host's. In `Sky`:
  `Sky.breezeToward`, `breezeStrength`, `breezeUntil`, `Breeze()`, for the
  wind now and the wind the sea remembers, giving way over `Sky.BreezeFades`
  (90 s). `BREEZE` lines in the log, a minute apart while it blows and at 0 to
  100 s after it is let go.
- Shared by `NetWorld`, saved as `SaveGame.Beginning.breeze`; none after a skip point.
- **The fair wind (C71, testing only; the user: "teleport sets a fair wind"):** the same breeze, set by the sail-in
  jump alone (`Castaway.FairWind`, from `City/Game/CitiesInWorld`): toward `FairToward` at `IslandPlan.BreezeStrength`
  (6.4 m/s) for `FairWindFor` (600 s of the world's clock), then the weather's own over `Sky.BreezeFades`; never let go
  by landing; `FAIR WIND` in the log. Its way goes to every crew machine with its end (`NetWorld`'s `fairToward`,
  `Castaway.FairWindFollow`); any other jump ends it. Not saved.
- **A jump with the crew's own boat (C71, the user: "It shouldn't hard code the raft"):** the sail-in
  (`City/Game/CitiesInWorld.Jump`, after `Castaway.ReadyToJump`, through `Castaway.Place`) jumps the boat the host
  stands aboard (`CitiesInWorld.Aboard`: the canoe, an own raft, the ship)
  with what lies on its deck (its cargo rides in its frame), stirred from rest and off its mooring, its sails set if
  asked; aboard none, the raft as before. Every crew machine follows the host's boat (`FollowTheHost`), so two players
  on different boats both end aboard the host's.

### The first trip's gust (B39)

- Its numbers and the wind's strength through it are plain C# (`Sky/StartingWind.cs`, T16):
  `Castaway`'s and `Sky`'s constants are its, `Sky` blows `StartingWind.Strength`, and the core's
  quick run (`node tools/check/sailing.mjs trip`, `../../../../../tools/CLAUDE.md`) blows the same.
- The first time the raft comes within `Castaway.GustAt` (120 m) of the dock's
  head with the starting wind blowing, the warning sign comes for
  `Sky.GustWarns` (8 s): a dark ruffled band coming down the wind from astern
  (`Sea.shader`'s `Squall`, from `_SeaSquall`, set by `Sky.Gust`), the wind's
  sound rising and the mast creaking (`SeaSound`'s creak, which also creaks at
  a mast strained past 55%).
- Then the starting wind at `Castaway.GustStrength` (5; B398: the mast feels 1.5 of the sail's drive) for `Sky.GustHolds`
  (4 s), breaking a mast with its sail up through the mast's own load; then the
  starting wind at half (`GustLeaves`).
- The sea's memory does not take the gust in (`Sky.Breeze(..., felt: false)`).
- **Hold on (B103):** a gust of strength `Sailor.GustThrowsFrom` (4) or more throws a player aboard holding nothing
  (no tiller, oar, line, bucket or spar in either hand) off the boat as it strikes, downwind (`Sailor.GustThrows`,
  judged once a gust in its first `GustThrowsWithin`, 0.5 s; a `GUST threw` line); holding anything on the boat
  keeps you aboard. The dark band is the warning that gives time to take hold: it starts some 110 m upwind, is
  full 6 s before the gust and runs down at `Sky.GustRuns` (14 m/s). `node tools/measure/land/gust.mjs [--pictures <folder>]`.
- **More warning, `-first-squall-warns` (on by D66; compiled, not seen in Unity):** the rule is `Sky/SquallSigns`, asked by
  the walking page too (`tools/walk-sail/Rules/FirstSquall.cs`): `Castaway` begins the small gust (`SmallGust`, `SmallGustPlace`, 240 m
  from the dock) and `NetWorld` shares it, `WeatherHere.BreezeNow` shoves and drops the wind, `Sky` dims the sun and lays the small
  gust in the squall's own band (`_SeaSquall`) with the word `SEA_MET` (`LooksCompiled`) and `_SeaSquallCrests` while one shows, `BoatRig` hangs the ribbon,
  `SeaSound` brings the rush. Every part is less for a weaker squall (`Size`). The storms' own squalls have no such moment told ahead,
  so nothing else asks it yet. `core/Tests.Sky/SquallSignsTests`. Every copy of the game in a crew starts with the same switch.
- `Castaway.GustSparesLowered` (on; `-gust-spares-lowered 0` turns it off):
  off, the gust breaks the mast even with the sail down.
- The raft starts with no spare spar (`BoatGear.Spare`, `HasSpare`). The
  village's new mast (`Land/VillageMast`, by the dock's landward end, no
  physics body until it is let go somewhere) is carried and let go looking at
  the broken mast's step.
- `GUST` and `MAST` lines in the log.
- Shared (`NetWorld`: the gust's moment and place, the new mast; `NetBoat`:
  the spare), saved (version 5: the mast broken, the spare, the gust, the new
  mast).
- Two hands on the new mast at once (B454): the host acts on a mast's put-down or
  step only from the player its state says holds it (`NetWorld.MastHeldBySender`,
  `NET refused: ...`), and a host whose own state no longer has it lets go there.
  `make/net.mjs <folder> 260 local mastrace` (`Net/Runs/NetMastTest`): ten races at
  one shared moment, the joiner letting go 0.6 s after; 2.5 s on, both machines must
  agree who holds it, only the holder's copy carrying it.

### The first landing, checked

- The scripted run's first crossing is the first trip: it sails at the dock,
  the gust breaks the mast at about 103 m, it rows the rest (to within 10 m of
  the dock's head), then `9 tied up at the village after the first trip` (the
  mooring rope on a post: the starting wind let go then) and
  `14 the new mast from the village` (fetched from the dock by script,
  stepped, sailed). `TOUR_ARGS="-tour-lower-sail 3"` lowers the sail 3 s into
  the warning sign.
- `node tools/measure/land/landing.mjs save [--from 150]` (Play mode): a save between the
  mast breaking and landing, then the open sea's skip point, then the save
  loaded: whether the mast is broken, the gust due again, the starting wind
  blowing (the save folder is put back after).
- `node tools/measure/land/landing.mjs sign <folder> [--from 135] [--every 1]`: pictures of
  the sign from the raft, looking astern.
- `node tools/make/net.mjs <folder> 120 local gust`: two players; the mast breaks
  on both, the joiner fetches and steps the new mast.
- `node tools/make/net.mjs <folder> 170 local breeze`: both begin wrecked, make the
  raft with both aboard and then lay it off the dock's head, and print how far
  apart the two have the wind while the starting wind blows and after it is
  let go (each report line has the wind and the starting wind).

### A mate in the water calls (#1693)

`WaterCalls` (plain, `core/Tests.Land/WaterCallsTests`): in open water, from 20 m off a boat that is neither tied nor at
anchor and has somebody aboard, a swimmer calls every 4 s, slower as they tire: "Here! Come round!" while she runs off,
"Row! Row!" while she lies with nobody at the oars, "Here! On your left!" (her crew's left) while she is rowed, "Easy!
Easy!" to a ship coming on too fast; an arm goes up on the crests (`NetSailor`). Each machine works it out itself,
nothing is sent (`City/Game/WaterCallsShown`: the murmur, carrying 150 m by `HumLine.carries`, the words over it within
60 m). No switch.

### Washing up (B11)

`WashUp` (on the Castaway object) watches this machine's player:

- Lost: swimming, not hanging on, with no boat within `WashUp.BoatWithin`
  (60 m) and no ground under `ShallowDepth` (1.5 m) of water within
  `ShallowWithin` (150 m, by the plans, `ShallowsNear`, looked at once a
  second) for `LostAfter` (90 s).
- From `SignFrom` (45 s) the view darkens at its edges and the strokes slow
  (`Sailor.Weary`, to half speed).
- Then the screen goes dark over 2 s as the player goes under
  (`Sailor.Sinking`, so a crew mate sees them go down), and they come to on
  the nearest point of any island's beach (`WashUp.Shores`: 360 bearings an
  island, the first ground a metre above the sea, found on a worker thread
  while the screen darkens; the next nearest if the place is inside
  something), facing inland, the screen lightening over 2 s. With no island
  within `WashUp.Reach` (`ShoreReach`, 12 km), on the home island's beach
  nearest its dock's head (B336, `WashUp.OrHome`; before it one was left where
  they were, to be lost again every 90 s; no sea of seed 1 is 12 km from land,
  so `net.mjs <folder> 220 local washupfar` sets the joiner's reach to 1 m);
  what a guest held, if it comes to no island's plan, is dropped where it came
  to on the host, not left held by no one.
- The hour moves on 3 (`Sky.ShiftHour`) only on the host's machine (alone, or
  the host) and only when no other player is aboard a boat; a joiner washing up
  never moves it.
- The boat is left where it was, with its load (a bundle on its deck stays
  there).
- **What they held (B57, `Strewn`, `LooseThings.WashAshore`):** half of it,
  rounded down (`Strewn.LostOf`: two held, one lost; three, one), is lost to
  the sea: gone from the world (`LooseThings.Remove`). The rest lie strewn
  along the beach where they come to, still (no physics until taken, so they
  lie the same on a host far off whose island is not built), on dry sand: 5
  to 40 m from the player (`Nearest`, `Furthest`), `Apart` (3 m) from each
  other and from what already lies there, above the high water by
  `AboveHighWater` (0.4 m), off the rocks, on ground upright to `Upright`
  (0.85), not by the village or its dock (`Strewn.DrySand`, by the island's
  plan, not its colliders). A beach with no such room within 40 m lays the
  rest beside the player. They come to with empty hands.
- Which are lost and where the rest lie come from the world's seed, the place
  come to (to the metre) and the things' ids (D2): the same loss gives the
  same beach. A part of the raft (it takes both hands, so it is always held
  alone) and the village's new mast are never lost: without them there is no
  going on.
- In a session the host decides: a joiner coming to lets go of its things and
  tells the host where (`NetWorld.WashedUpRpc`); the host strews them, and the
  joiner follows its list as for any loose thing. Saved as loose things are
  (a strewn thing is saved unmoved, and loads lying still).
- `WASHUP` lines in the log: what was held, what lost, and each strewn thing's
  place, its distance from where come to and its height above the sea.

- **A beach fire (#1662, `BeachFire`, `-beach-fire`, off; plain rules only, nothing in play reads it yet):** three pieces of
  driftwood laid within a metre, two rubbed until they catch, what they burn and how far the glow and the smoke are seen
  (`core/Tests.Land/BeachFireTests`; `docs/research/experiments/1662-finding-each-other/`).

Checks:

- `node tools/measure/land/washup.mjs` (Play mode, the whole game 8 times as fast): a
  swimmer 20 m from the raft for five minutes, one hanging on, one in the
  village's shallows and one in its lagoon (none lost), and one 300 m off
  (lost at 90 s, and where it came to).
- `node tools/measure/land/washup.mjs things [--pictures <folder>]` (B57, Play mode, 8
  times as fast): lost off the starting island holding a log, then the mast,
  then 300 m off the open sea's raft holding nothing, one and two bundles (one
  more on the raft's deck), torches, moulds, rolled sails, a bundle and a
  torch, the new mast, and three (two bundles and the new mast), that last
  twice: how many were lost, and for each kept thing its distance from where
  the player came to, its height above the sea, the collider under it
  (ground, not rock), the sand there, anything it is inside; then saved,
  moved and loaded. `StrewnTests` (core and Editor) holds the rules on every
  island of seed 1.
- `node tools/make/net.mjs <folder> 220 local washup`: the joiner 900 m off the
  raft, holding two bundles the host laid on its deck (`Net/Runs/NetWashUpTest`,
  a third stays aboard); prints its place going from the sea to the beach on
  both machines, the host's hour, and each machine's bundles at the end, held
  against each other.
- The scripted run's `15 washed up`.

## Loose things, flax, the loom and the woven sail

Code in `Assets/Boat/Scripts/Land/`. Glossary: loose thing, flax, flax rack,
loom, woven sail.

### Loose things (B09)

**With `-between-two` who has a thing is one rule's (`../Between/Shown/CLAUDE.md`, `LooseThingsByRule`):** handed over, thrown, caught. This then keeps only the
places, and the asks and the shared list below are not used; a save is written and read as below either way.

`LooseThings` (on the Castaway object, ticked by `Castaway.Update`) keeps
every `Loose`. Each is drawn to a line set by its size (F51: `SmallLevels.LineOf`, 150 m a metre of its longest
side, 30 to 600 m: a mould 40 to 50 m, a torch 120 m, a rolled sail 240 m, a log or timber 600 m) and dither
cross-faded to nothing past it (one `LODGroup` a thing, `SmallStandIns`), aboard a boat too, where the boat's own
stand-ins leave it out; `-no-small-standins` draws them at every distance as before. The things:

- the raft's logs and mast while it is built: ids 0 to 4, both hands
  (`Castaway.LayPart`, `LaysAt`; `Castaway.PartPlace` and the rest read them).
  Where each goes (B75): holding a log, the aim ring sits on the next empty
  log place (`LogPlace(LogsPlaced)`) when looked at within `LooksWithin`
  (30 degrees) and reach plus 2.5 m, or anywhere within `LogsLaidWithin`
  (3.6 m) of the frame, and letting go there lays it; holding the mast with
  every log laid, the same on the mast's socket (`Socket`, on the middle
  logs at the raft's `mastForward`), or within `MastSteppedWithin` (1.8 m) of
  it, and letting go steps it. Carrying either within `PlacesShownWithin`
  (25 m) of the frame with a log missing, each empty log place shows a row of
  five small faint rings (`ShowsEmptyPlaces`, drawn by `AimRing`), and the socket shows
  nothing. `node tools/measure/land/mast.mjs [--pictures <folder>]` checks it in play.
  Carrying any loose thing, Shift runs at 0.8 of running empty-handed (B76,
  `Sailor.carriedRuns`); `node tools/measure/land/carry.mjs` measures walking and running
  with each and checks it is still in hand and laid or let go as before;
- bundles of flax: ids from 100, one a hand (`Sailor.Laden`, `Down`,
  `Closed`). A handle looked at more squarely than a bundle wins the hand;
- torches: ids 50 to 55 as the village makes them (from 100 after a load),
  one a hand (below).
- sandcastle moulds: ids 60 (by the village's dock) and 61 (by the wreck),
  from 100 after a load, one a hand (below).
- poles (B294, `Poles`): ids 1010 (a boat hook) and 1011 (a spare oar), lying on the village's dock head (`Poles.SetPlace`
  in `Village.Dock`), one a hand, held out along the look from the hip (`Poles.Along`, pitched 35° up to 70° down,
  `Poles.Grip`, `Poles.Middle`); `Loose.Back` is how far the pole slides back in the hand when its tip presses on
  something (at most `Poles.MostBack`, 0.4 of its length) and `Loose.BackDrawn` the slide it was last drawn with.
  What it does held is `Boats/PolesHeld`.

A thing is one of:

- free (the host's physics, `Flotsam`); **every kind lies still again (L17)** once it has rested ashore for 2 s
  (`LooseThings.Rests`, timber's rule for them all), so it stays where it lies while its island is not built; a free
  thing over land whose island has no ground on the host (sailed past 4.6 km, a load, or a joiner far from the host
  letting it go) is held still on its plan's ground (`HeldOffGround`: `Islands.SolidAt`, `Strewn.On`; a `LOOSE ...
  held` line) and laid on the ground's collider once it is built (`LayOnGround`, `LOOSE ... laid`). The village's new
  mast the same (`VillageMast.Rests`: `LieAt`). A joiner's pull of flax is found by the stand's island and number
  from the seed's flax plan when the host has not raised that island (`LooseThings.StandAt`). Checked by
  `make/net.mjs <folder> 150 local land` (`Net/Runs/NetLandTest`: a woven sail, resin and the new mast on the village's
  beach, the host 6 km off and back, saved and loaded; the joiner pulls flax and lets a sail go 4 km from the host)
  and `-loose-many` in a build (`Measure/LooseManyTest`: 200 bundles let go on the beach, then the frame times);
- used (laid);
- held (by a client, in a hand or both);
- aboard a boat (a child of it, its collider off, weighed where it lies:
  `Boat.Cargo`, 8 kg a bundle; a free bundle that lands on a deck goes aboard
  too);
- hung on the rack (a slot);
- stood (a torch: in a holder on the dock's head or the rack by the fire,
  a slot, or in the ground or upright on a deck).

**To its own carrier a thing is higher and farther forward (453, `CarriedInSight`, `OwnHandsTests`):** its near end and the hand on it are in a level picture; everybody else sees it where it was. A log stays low for both (the user likes it). A thing taken comes from where it lay in 0.35 s. In third person the others' place is used.
The hands on what they carry (B217): every loose thing is carried within the arms' reach (`LooseThings.Carry`:
`PartCarried`, a log or the mast across in front at the chest; `OneCarried`, a one-handed thing at the side,
`TorchCarried` a torch's head up ahead; the village's new mast as a part), and each holding hand goes on it at the
point of its surface nearest to where the hand reaches from, low in front of its shoulder (`LooseGrips`, plain C# in
the core: every `LooseKind` has an axis, a new kind with none fails `LooseGripsTests`; `Loose.HandOn` gives each kind's
length and thickness, `LooseThings.HandOn` finds what a player holds, a hauled timber log by its end). One's own body
(`Sailor`, ashore and aboard) and another's (`NetSailor`) re-place what they carry after their eyes are set each frame
(`CarryMine`, `CarryFor`), so the hands are never a frame behind it. `node tools/measure/land/hands-ashore.mjs [--film <folder>]`
measures each wrist against the drawn thing; `make/net.mjs <folder> 100 local ashore` the same seen by a second player.

Let go: on the rack if looked at within reach, else on the deck looked at or
under the hand, else it falls from where the look goes (at most `TossedTo`,
1.2 m).

Shared as `NetWorld`'s `LooseShared` list and the pulls list (RPCs `TakeRpc`,
`DropRpc`, `LayRpc`, `PutAboardRpc`, `HangRpc`, `PullRpc`). Saved (version 6:
`SaveGame.loose`, `SaveGame.pulls`; held things as lying where they are).

### Leading marks (#1782, `-leading-marks`, off; compiled, not seen in Unity)

- Two loose things: `LooseKind.MarkPole`, 3.6 m with a red top, and `LooseKind.MarkStone`, white (`LooseThingsMarks`, numbers in
  `LeadingMarks`). One a hand; the pole is carried upright so that who calls from the sea sees its top. Let go looking at dry ground
  no steeper than a torch takes, each stands (`LooseState.Stood`, slot -1, `StandRpc`); taken up again as a torch is. Saved and
  shared as every loose thing; a save with no mark in it leaves home's as they are made.
- A lidded lamp or a torch let go looking at a standing pole's hook (1.9 m up) hangs there; taking the pole up drops it.
- Home's old pair (ids 1020, 1021) and one that lies 7 m from its stone (1022, 1023): `LeadingPlace.Behind` the gap in the reef,
  clear of the village's houses (`LeadingMarks.AtHome`, `Houses`). No line fits, none stands (world 17 of the first 20).
- The rule for in line is `LandPlan/LeadingLine` (`Apart`, `InLine`, `Steer`, `Carry`, `Pairs`, `Known`); on the chart: `../Chart/CLAUDE.md`.
- `SmallStandIns` draws them to 1,300 and 900 m, past where the eye makes them out (`LeadingMarks.MadeOut`).
- Tools: `dotnet run --project core/Islands -c Release -- reef-gaps`, `reef-runs [worlds]`, `home-marks`, `marks-picture <folder> [seed]`;
  the write-up: `docs/research/marks-to-plant/README.md`.

### Flax (`Flax`)

- Stands from each high island's seed but the home island's (`Flax.Stands`:
  at most 12, 14 m apart, 0.8 to 4 m up and 6 to 45 m behind the shore).
  `Islands` raises them as `FlaxStand`s with the ground.
- Four bundles a stand; each pull grows back after a day of the pace
  (`Flax.Pulls`, `Left`).
- The first island it grows on: `Flax.FirstIsland` (seed 1: the high island
  5.9 km west); the water off its handiest stand: `Flax.Landing`.
- `-no-flax` hides the stands.
- The rack (`FlaxRack`): built by `Village` by the dock's foot, 24 slots on
  two bars.
- The skip point F11 (`SkipToFlax`, debug panel "flax F11"): aboard the raft
  in that water, `FlaxStandAt` the stand.

### The loom and the woven sail (B10)

- `Loom` (made by `Village` under the shelter, no colliders) weaves the flax
  hung on the rack, one bundle an hour of the world's clock
  (`Loom.SecondsABundle`, `HoursABundle`: 50 s at a day of 20 minutes).
- By arithmetic from the clock on the host's machine (`Loom.Step`, `WovenBy`,
  `Progress`): the moment it began (`Since`) and the bundles in the cloth
  (`Woven`). Idle hours with an empty rack do not count. A bundle leaves the
  rack, the highest slot first, when it is woven. `LOOM` lines in the log.
- The cloth on the frame shows `ClothShare`; a small fire beside the shelter
  smokes while the rack has flax.
- Twelve (`BundlesASail`) make a woven sail: a rolled sail
  (`LooseKind.WovenSail`, 15 kg, one hand; the raft's own rolled is `OldSail`,
  10 kg) lying still on the dock's head until taken.
- Carried aboard and let go looking at a mast's foot within reach (the aim ring
  there; `LooseThings.Fit`, `Fits`, `FitWithin`), it is fitted:
  `BoatRig.Fit(SailCloth)` (`BoatRig.Cloth`, `ClothArea`). The woven sail is
  `WovenSailShare`, half again: 18 m2 on the raft, as tall and wider, the yard
  longer; the rig is rebuilt (`BoatRig.Build`). The village steps it on a mast sized
  for it (B183, `BoatDesign.MastStrengthUnder`, `WovenMastHoldsWind`): it holds
  the woven sail stalled square across a wind of 36 m/s, so to wind level 5 in
  its gusts, where the raft's own mast broke under it short of level 4 (and at
  2.7 in play, B155); it creaks from 0.55 of that (`SeaSound`), the warning
  sign. The old sail keeps its mast as it was. `core/Tests.Boats/MastTests.cs` has the
  table by wind level. The sail it had is left rolled on the deck. `SAIL` lines
  in the log.
- Shared (`NetWorld`: `loomSince`, `loomWoven`, `FitRpc`; `NetBoat`: the
  cloth), saved (version 7: `raftCloth`, `loomSince`, `loomWoven`, a rolled
  sail's `moved`; an older save's rack begins weaving when loaded).

### Torches (B83, `Torch`, `Torches`)

- Made by `Village`: two in holders beside the dock head's outer posts (their
  heads where the dock's two fires were, 2.1 m over the boards) and four on a
  low rack 4.2 m landward of the fire (`Torches.SetPlace`, slots 0 to 5;
  `LooseThings.MakeTorches`, ids 50 to 55 on every machine).
- A torch on a dock post burns from dusk to dawn and is out by day, as the
  dock's torches did. Anywhere else it keeps its own flame (`Torch.Flame`, 1
  burning well, 0 out), decided by the keeper of the loose things each frame
  (`LooseThings.Burn`):
  - out at once when its head is under the sea (`Torches.Drowned`: dropped
    over the side, or carried under);
  - in rain (`Sky.WeatherAt` at the torch, looked at once a second) it shrinks
    by `rain / SteadyRain` (at most 1) of its flame every `RainOutSeconds`
    (60 s by default; `-torch-rain-out <s>`): out in 60 s of steady rain, a
    drizzle under `Drizzle` does nothing; out of the rain it never grows back;
  - lit again (to 1) with its head within `FireWithin` (1.6 m) of the
    village's fire while it is lit, or within `TorchWithin` (1 m) of another
    torch burning at least half when either of the two is in a hand.
- Its flame (specks, a fixed seed, always simulated) shrinks with it and leans
  with the wind; its light (`Lamp`, `PostLamp` on a post) is on at night only.
  The village feeds the water's light (`_FireAt`) its fire and the three
  burning torches nearest the view; each burning torch crackles
  (`WorldSound`).
- The village's fire seen from 80 m to `seenFrom` at night (B196): in clear air a small light where its flames
  are (1 m up, 1.2 m or a quarter of a degree across), a halo 4 m up only as much as the air holds a glow
  (`Air.HoldsGlow`: damp haze, the air thickened by dark cloud or rain, a fog's look; 0 in dry clear air).
- In fog (B66) the fire and every burning torch glow through it as blurs,
  seen further than shapes (`Village.TorchGlows`, `Sky.GlowThrough`;
  `../../../../docs/sky-and-light.md`, "Fog as it looks").
- Carried low at the side of the hand that holds it. Let go looking at an
  empty holder within reach it stands in it; looking at a deck, it stands
  upright on it and rides with the boat; looking at the ground within reach,
  it stands in it; otherwise it falls, and floats.
- Shared (`LooseShared.flame`, `StandRpc`), saved (version 9: `flame`, the
  state and slot; a save older than 9 leaves the village's torches as they
  are). `TORCH` lines in the log.
- `node tools/measure/land/torch.mjs [--pictures <folder>] [--rain-out 12]` (Play mode, at
  night): the dock's lit, the spares out; a lit torch from the dock carried
  aboard (its light on the deck), stood on the deck, let go over the side (out
  within a second), a spare lit at the fire and another from it, in steady
  rain (shrinking, out within the set time, not back after), relit at the
  fire, stood in the ground, saved and loaded.
- `node tools/make/net.mjs <folder> 120 local torch` (`Net/Runs/NetTorchTest`).
- `node tools/measure/bench.mjs 2560 1440 "" -bench-views torch-night`: the
  village at night with a lit torch stood in the view.

### Lidded lamps (brief 331, `-a-lamp-with-a-lid`, off)

- Plain, in the core and in the browser: `LampLid` (the hand on the lid), `LampSeen` (how far, how bright, how many pixels), `WinkLine` (another
  machine's winks, their lengths kept), `WinkAnswer`, `LampForTheLate`, `LidLampShape`; tests `core/Tests.Land/LidLampTests.cs`, the page `tools/lamp-page/`.
- `LidLamp` is one lamp drawn, `LidLamps` its keeper (hands, water, fire, ids 70 and 71 on the dock head's low piles), `LidLampsFar` the points from
  afar, `City/Game/WindowLamps` the two of the people. A turn of the lid goes by `Shared.Send.Wink`, at once and to everybody; the list of loose
  things carries only where it rests, in `flame` (0 out, 0.5 shut, 1 open), once the winks have been over for `WinkLine.Quiet`.
- Never seen in a running game yet: `docs/design/studies/lamp-with-a-lid/`, "For the builder with Unity".

### Timber and resin (B152, `Haul`, `Tow`, `ResinTree`)

- **Timber logs** (`LooseKind.Timber`, ids 70 to 74 on every machine, from 100 after a load): one beside
  each windfall on the forest island's logs' slope (`Haul.Timber`, from `ForestTrees.Windfalls`: on the side
  and at the place along it where it rests best on the drawn ground), lying still (no physics) until first
  taken; made by `LooseThings.MakeTimbers` when the village is built. 6 m, 0.6 m across, 240 kg; they float.
  A log let go ashore lies still again once it has come to rest for 2 s (`LooseThings.Rests`), so it stays
  where it lies while its island is not built; in the water it keeps floating.
- **Taking:** on foot or swimming, both hands empty, an empty hand closed looking at the log within reach
  plus 1.6 m (the aim ring on it) takes the end nearer you (`Loose.Hand`: 0 the back end, 1 the front).
  Alone you drag it: that end at your side, the other trailing on the ground or the water
  (`Haul.Trail`, `LooseThings.Surface`), at `Haul.Dragged` (0.3) of your pace. A second player taking a
  log someone holds lifts the other end (`Loose.Slot`: the helper's client id, -1 none) and both go at
  `Haul.Lifted` (0.75), the one ahead slowing to let the other keep up (`Haul.Waits`); swimming,
  `Haul.SwumWith` (0.6) (`Sailor.Hauls`). Over 9 m apart
  (`Haul.TooFar`) the helper loses it. Letting go (the hand opened, boarding, hanging on, diving): the
  helper lets go, or the holder hands it to the helper, or it falls where it is. While held it has no
  collider; holding it you cannot board, sit or take anything else (`Sailor.Carrying` 8).
- **Towing:** aboard, both hands empty, a hand closed looking at a floating log within reach plus 3 m ties
  its nearer end astern (`LooseState.Towed`, `Tow`): a 5 m line (`Haul.TowLine`) that pulls the log and
  the stern toward each other when taut (`Haul.LinePull`: 3000 N a metre and 900 N a metre a second),
  slowing the boat and tugging her stern; a boat jumped over 30 m (a skip point, `Place`) takes the log
  along astern (`Tow.LayAstern`). Taken from the water or the land, it is cast off.
- **Brought home:** a free log lying still ashore within `Haul.VillageShore` (90 m) of the village's fire
  is landed (`LooseThings.Landed`, a `TIMBER ... landed at the village` line); the village takes it (B153).
- **Resin** (`LooseKind.Resin`, one hand): an empty hand looking at a resin tree's bark within reach plus
  1.5 m (`ResinTree.Look`: the trunk at 1.4 m, on your side) gathers a lump (`LooseThings.Gather`, a
  `RESIN` line); three a tree (`Haul.ResinLumps`), each back in a day, kept on the flax's list of pulls at
  `Haul.ResinStand` (1000 plus the tree's place in `ForestTrees.Place`'s list). `ResinTree`s are on the
  resin trees' trunks (`ForestStand.Trunks`).
- Shared: the loose list (a towed log's `on` is its boat), `HaulRpc`, `TowRpc`, `ResinRpc`. Saved
  (version 11: the logs where they lie, a log in tow of the raft towed again; an older save leaves the logs
  where they are). `TIMBER` and `RESIN` lines in the log.
- `node tools/measure/land/haul.mjs` (Play mode, one player): dragged down the slope (how fast against walking), let
  go in the cove's water (floats), tied from the raft, towed 500 m on the autopilot, the raft jumped off
  the village with it, cast off and dragged ashore there (landed), a resin tree gathered bare, saved and
  loaded. `node tools/measure/boats/polar.mjs Raft --tow`: the raft's speed table towing a log (against
  `node tools/measure/boats/polar.mjs Raft`). `node tools/make/net.mjs <folder> 300 local haul` (`Net/Runs/NetHaulTest`): two lift
  a log into the water, the host tows it 500 m, the joiner drags it ashore at the village. `HaulTests`
  (core and Editor).

### The village's canoe (B153, `CanoeBuild`, `CanoeYard`)

- **The yard:** two trestles on the dry sand 14 m to the side of the dock's landward end (`CanoeBuild.Yard`:
  the last ground 0.8 m up before water 1.2 m deep along the village's way to the sea; the yard 3 m back from
  it), made by `Village`. On the keeper it takes a timber log the moment it is landed (B152) and a lump of resin
  let go still on the village's shore, two and five (more are left lying), and marks when the second log and
  the fifth lump came in (`LogsAt`, `LumpsAt`). `CANOE` lines in the log.
- **The steps, from the world's clock** (`CanoeBuild.At`, core; an hour is the pace's day over 24): waiting (the
  logs that are in on the trestles), hollowing for 6 hours from the second log (a log, its hollow growing), shaping
  for 4 (the canoe's hull, widening), waiting shaped and empty for the resin if it is not in, sealing for 2 from
  the later of the two (the hull dark), then launched: gone from the trestles and the **village canoe** (a
  `BoatDesign.Canoe` in the scene, `CanoeYard.CanoeName`, stowed until then, with its outrigger's float lashed to
  port, B200; the wrecked start leaves both alone)
  laid afloat 4 m out past the yard's water, facing the sea, her sail down and lying to her stone on 5 m of line (#1698: she had stayed there only because the wind did not find an empty boat with her sail up), the crew's to sail. The village works while you
  sail (D6): nothing needs anyone there.
- Shared (`NetWorld`: what is in and when; the canoe's stowing and place as any boat's), saved (version 12:
  `canoeLogs`, `canoeLumps`, `canoeLogsAt`, `canoeLumpsAt`, -1 for not yet).
- `node tools/measure/land/canoe.mjs [--pictures <folder>]` (Play mode): the yard empty, a log taken, both and the hollowing,
  the clock moved on through it, the shaped hull waiting for resin, saved and loaded, five lumps taken, sealing,
  launched afloat, then the player aboard sitting and the canoe sailed a minute on its autopilot.
  `node tools/make/net.mjs <folder> 110 local canoe` (`Net/Runs/NetCanoeTest`): the host brings it all and moves the clock;
  both machines' step held against each other. `CanoeBuildTests` (core and Editor).

### Sandcastles (B99, `Sandcastles`, `SandcastleBook`, `Moulds`)

- **Scooping:** on foot on a beach, an empty hand held down looking at the
  sand within reach (and at nothing a hand could take: a handle, a loose
  thing, a stand of flax, a boat to board) scoops a mound where the look meets
  the sand, a scoop (`ScoopAdds`, 6 cm) every `scoopEvery` (0.45 s), to
  `Tallest` (0.36 m); a scoop within `Joins` (0.6 m) of a mound heaps that one.
  Not on grass or rock (`LandLook.SandAt`), not under the water, not at your
  own feet (0.6 m off). No aim ring: the mound is the sign.
- **Stamping:** a mould (`LooseKind.Mould`, a carved wooden tub, one hand) let
  go looking at a mound at least `StampsFrom` (0.18 m) high within reach plus
  1.2 m and 22 degrees of the look (the aim ring on its top) stamps a castle on
  it (a tower with four merlons, turned the way you look), and lies beside it.
  The moulds lie still until first taken (`Moulds`: placed by `Village` and
  `Castaway.BuildParts`, made by `LooseThings.MakeMoulds`).
- **The shelf of moulds (B231):** a low shelf from the building kit (four posts,
  two bearers, a plank; `Village.Shelf`) at the top of the village's beach by
  the path from the dock (1.2 m over the still water), with three moulds on it
  (ids 60, 62, 63; the wreck's, 61, stays by the wreck). A mould let go looking
  at a free place on it (`ShelfPlaces`, 25 degrees and within reach plus 1.5 m;
  the aim ring on it) goes back there, lying still (`LooseThings.Shelve`, a
  joiner's by `ShelveRpc`); saved as any still loose thing. A save from before
  B231 keeps its two moulds. `node tools/measure/land/mould-shelf.mjs [--pictures <folder>]`;
  `node tools/make/net.mjs <folder> 60 local shelf` (`NetShelfTest`: each player
  takes one, the joiner puts its back).
- **Knocking down:** any player's feet within the tower's radius plus 0.25 m
  of a castle (walking or coming down from a jump) knock it down to its
  mound (`SandcastleBook.Inside`).
- **The sea:** every `seaEvery` (0.2 s) the heaps are held against the sea's
  height at their middle; water there knocks a castle down at once and wears
  the mound away at `WashesBy` (0.12 m a second under water: about 3 s for a
  full one), until it is gone.
- **On the sand under it (L19):** a castle's foot follows the highest soft sand under its tower (`SandPatch.SandUnder`,
  read back from the GPU for up to `LooksAtOnce` (4) castles every `seaEvery`), down and never up: the run-up of the
  waves smooths the soft sand where the sea's own height at the heap's middle never reaches (`Wash` above), and the
  castle was left floating (27.5 cm, `castle-wash.mjs` at 0.3 m over the still water, before). The host lowers the
  heap in the book (`SandcastleBook.Settle`, shared with how far it has sunk, `sunk`); every machine also draws the
  tower on its own sand there and blends its base down to the lowest sand round its foot (a skirt out to 1.6 times
  the tower's foot). Sunk past half the tower (`SlumpsPast`, 0.12 m) it slumps: to the mound left (a scooped one) or
  gone (a poured one). The first reading after a stamp sets the foot without counting. After: 0.0 cm at every
  reading; at 0.3 m it followed the sand down 8 cm and slumped 13.8 s into the swell, at 0.37 m 19 s in, at 0.45 m
  the wash does not reach it. `SANDCASTLE castle n slumped` in the log.
- At most `most` (40) heaps; the oldest go first. Drawn as one mesh of damp
  sand (`Heaped sand.mat`, rebuilt only when a heap changes).
- **Shared:** the host keeps the heaps (`NetWorld`'s `heaps` list,
  `HeapShared`); a joiner's scoop and stamp go to it (`ScoopRpc`, `StampRpc`),
  and the host judges knocking down by every player's feet and the sea.
  **Not saved** (a load clears them); the moulds are loose things, saved as
  the rest (save version 10; an older save leaves the moulds where they are).
  `SANDCASTLE` lines in the log.
- `node tools/measure/land/sandcastle.mjs [--pictures <folder>]` (Play mode, begun
  wrecked): with the sea calmed, a mound just above the still water and a
  castle on it, another higher up, the low one walked into, then the swell
  back: the sea takes the low mound, the high castle stands.
- `node tools/measure/land/castle-wash.mjs [--above 0.3] [--seconds 100] [--pictures <folder>]` (L19): a castle on
  the wash's edge through about ten waves, the gap from its lowest point down to the sand under it each half second.
- `node tools/make/net.mjs <folder> 70 local castles` (`Net/Runs/NetCastleTest`): the
  joiner scoops, stamps with the wreck's mould and walks into it; the two
  machines' heaps held against each other once a second.
- `node tools/measure/bench.mjs 2560 1440 "" -bench-views wreck-beach,castles`: the
  wreck's beach with and without six heaps (four castles) in the view.

### Soft sand (B209, `SandPatch`, `SandPatchPlan`, `SandPatch.compute`; GLOSSARY: soft sand)

- **The live square:** 32 m of sand at 3 cm (1024 texels, `SandPatchPlan.Texels`, `Texel`) round this machine's
  player on foot (round the camera aboard), on the GPU: each texel the sand's height over the beach's ground (r)
  and the ground (g, from the island's bed, `_SeaBed`). Live whenever the player is over an island's ground; it
  moves when the player is 4 m from its middle (`MovesPast`), and its ground is worked out again when the bed
  changes (another island).
- **What touches it** (`Gather`, each frame, from what every machine already has; nothing on the wire): every
  footprint (`Footprints`' list, everyone's) presses a print 1.8 cm deep with a low rim; a mound that grows
  (`Sandcastles`' heaps, the host's and shared) heaps up a scoop's sand near its middle and digs as much from a
  moat round it, deepest where the hands reach from (the nearest player), each scoop reaching a little round
  (`SandPatchPlan.Heaped`: the moat's volume is the heap's); a heap first seen whole is laid whole; a boat's keel
  below the ground ploughs its line (`Furrows`). Slopes steeper than sand stands (`Talus`, 0.67) slump, two
  passes a frame over what was touched in the last 4 s (`Settle`). Where the sea stands now (`WetSand`'s square)
  the sand smooths back to the beach in about 5 s (`SeaSmooths`).
- **Lasting:** moving on, the square writes itself into lasting squares of 32 m at 10 cm (`Keep`, one texture each,
  64 at most, the longest left go first), and a square moving over them takes its sand back (`Shift`); sand the
  sea reaches (under 1 m over it) wears away there over half an hour (`LastingWears`). Not saved.
- **Drawn:** a 24 m mesh at 6 cm (`drawn`, `spacing`) round the player with the ground's own material and its
  property block (`_SAND_OVERLAY`: it stands on the square's heights and is left out where the sand is the
  ground's), and the island's ground leaves out where the sand is dug lower than it (`_SAND_PATCH`, a global
  keyword on only while the square is live). There the old drawing gives way: prints become hollows and the
  mounds the sand's own (`Footprints` and `Sandcastles` skip what `SandPatch.Shows`); the castles, the moulds and
  the sea taking them are as before. `shown` off: kept but not drawn, the old drawing back.
- `node tools/measure/land/sand.mjs [--film <folder>]` (Play mode, begun wrecked, the sea calmed): six scoops (the mound's middle
  and its moat near and far read back from the square), walked through, 40 m away and back (kept), a mound low on
  the beach under the swell (smoothed away). `SandPatchPlanTests` (core).

### Hands in the sand (B216, `SandHands`, `Play/SailorSand`; GLOSSARY: down at the sand)

- **Down at the sand:** crouched or sitting, not holding or carrying anything, looking down (`Sailor.SandLooksDown`,
  35 degrees) at sand in front of the knees (`LandLook.SandAt` there, as the soft sand finds sand), the player is
  `Digging`: the move keys (left stick) move the left hand and the look (mouse, right stick; `SandAimBy`, 1 cm a
  degree) the right, each within `SandReach` (0.25 m) of where it rests in front of the knees (`SandHome`), the view
  held; the triggers close and open the hands. A jump stands up (the rest key to lie back also ends it). The empty
  hand's mound scooping (B99) does not run while digging. The body's hands go to the sand (`RobotBody`'s hands, or
  `Arms`).
- **What a hand does** (`SandHands.Step`, plain C# in the core): closing takes a `Handful` (0.5 litre, D2) as a
  hollow 9 cm round under it; held closed it carries it; opened it pours over `PourSeconds` (0.4 s) where it is (a
  line if moving); a tap shorter than `TapSeconds` (0.25 s) pats it straight back flatter and `PatSpread` wider; open
  and moved it scrapes as much from behind it as it heaps `PushAhead` in front. Every touch is a `Hollow` stamp (a
  pour a negative one) whose depth is set from its volume on the soft sand's own texels (`SandHands.Depth`, from the
  live square's corner), so the sand's total is unchanged to the float (`SandHandsTests`: digging, carrying, pouring,
  pushing, patting, a double handful). Stamps go in through `SandPatch.Touch`.
- **Shared:** each player's hand places (in its body's frame) and closed hands (`NetSailor`'s `sandHands`,
  `sandShut`); every machine steps its own `SandHands` for the other players from them and stamps its own soft sand,
  as B209 stamps prints and heaps.
- **A castle on a poured heap (B224):** a mould held over soft sand has the soft sand round where the look meets
  the beach read back from the GPU every `SandPatch.SeenEvery` (0.2 s, `SandPatch.Watch`, a 2 m window); let go
  looking at a peak at least `PouredFrom` (0.09 m, B236: about 6 handfuls, where a mound's `StampsFrom` 0.18 m took
  about 40 poured) high within `Sandcastles.PouredWithin` (0.6 m) of there (and in
  reach and 22 degrees, as a mound), it stamps a castle on it (`SandcastleBook.Pour`, a heap marked `poured`: the
  sand is the soft sand's own, so the soft sand stamps none for it). Knocked down or reached by the sea, a poured
  heap leaves the book at once and the soft sand is left as it is. A joiner's stamp sends the heap's top
  (`StampRpc`'s `top`).
- **Prints keep the sand (B224):** a print's rim is raised by as much as its hollow presses, summed over the
  square's own texels (`SandPatchPlan.PrintRimFor`, `_StampC`), so walking neither makes nor loses sand (before,
  a rim at 0.35 lost about 130 cm3 a print).
- `node tools/measure/land/poured-castle.mjs [--film <folder>]`: pour a heap by hand, stamp it, walk into it and over the patch,
  the sand's total read back after each.
- `node tools/measure/land/sand-hands.mjs [--film <folder>]`; `node tools/make/net.mjs <folder> 90 local sandhands`.

### The game post and the race stake (G2, G3, `GamePost`, `VillageLayout.PostAt`; GLOSSARY: game post, ribbon, notch, round)

- **Laid by `Village`:** the game post 6 m from the fire 60 degrees left of the way to the sea, and the race stake as
  far 60 degrees right (`PostOut`, `PostTurn`, `StakeTurn`): a pole 1.7 m high with a crossbar and a lashing, the post
  with a hanging knocker. The race stake is laid, not yet carried (G3's write-up: a one-hand `LooseKind` stood like a
  torch).
- **The hand** (as the bell: look at it within reach, empty hands, the aim ring on its top): an empty hand closed and
  opened within `StrikeWithin` (0.35 s) is a strike (ties the ribbon, or unties it); held longer it holds the post,
  stamped from the moment it closed; opened it lets go. A crew member's deed goes to the host (`Shared.Send.PostDeed`).
- **The host** keeps each post's `GameRound` (`Games/`) on the shared clock and sends its whole state when it changes
  and every 2 s (`Shared.Send.PostState`); every machine shows it alike: a ribbon in each player's colour
  (`KitPalette.Dye`, the body's dye) on the crossbar in the order tied, a notch under it for each round won, the
  count-in's knocks and the falling knocks (`Game: knock`, `Game: falling knock`, heard 150 m). A round in play holds
  passing time (`PassingTime.Why.Playing`).
- **The race (G3):** the stake's round starting is a `BellRace`; the dock's bell then hands it each strike with the
  striker and the shared clock's stamp (`DockBell.StruckHere(player, stamp)`, `NetWorld.StrikeRpc`): a racer's strike
  brings no raft and is one toll, the winner is tolled home three times (`DockBell.Tolls`, `BellTollsRpc`), and a racer
  reaching the bell up to `LaterFor` (60 s) after is tolled once. `POST` and `BELL` lines in the log.
- `node tools/measure/land/game-post.mjs [--pictures <folder>]` (alone: strike, hold, let go, untie each);
  `node tools/make/net.mjs <folder> 120 local games` (`Net/Runs/NetGamesTest`: a round counted in and called off at the post,
  then a race from the stake to the bell, filmed from the host's eyes).

### Resting places (L16, `VillageLayout`, `Play/RestingPlaces`; GLOSSARY: resting place, passing time)

- **The plan, built in the core** (`RestingPlacesTests`): `RestingPlaces.Of(seed)` lists, from the village's own recipe,
  the four logs round the fire (two sitters each, facing the fire: the logs lie across the way to it, `LogAngle`, `LogLies`,
  `LogOut` 2.6 m), the bench by the shelter (three, facing the fire), three beds in every hut (the sleeping mats,
  `BedAngle`, `BedMiddle`: lying, the head toward the wall, one each), the dock's edges every metre where the
  water or the beach is 0.4 m or more below (one each, clear of the tie posts) and the head's three edges (clear of
  the bell); `RestingPlaces.Thwarts(design)` a boat's seats along its middle (one each, by its rowers, in the boat's
  frame on the deck). Each place: where (`at`, its spots `Spot(k)` 0.7 m apart along it), which way one faces
  (`facing`), sitting or lying (`pose`), on an edge (`Edge`, the legs over it), how many it takes (`takes`).
  `Village` lays the logs, the bench, the mats and the bell by `VillageLayout`'s numbers (land), and `RestingPlaces`
  (player: it knows the rest poses and the boats) reads its places from the same, so the two never part.
- **The flat stones to sit on (#638):** `HomeVillageStones.Of(plan)` (the island maker's, plain) lays three `SeatStone`s outside
  the trodden ring round the fire, facing it, and three on the beach by the dock, facing the sea, last of all and on whichever
  village is laid (`-home-village-made` or not): dry, their flat tops 0.4 m up, clear of every way, house, thing, boat and,
  in the made village, all that stands. `IVillageHomes.Stones` hands them to `RestingPlaces` (`Kind.Stone`, one each);
  `HomeVillageDrawn` draws them solid with the footings. `core/Tests.Integration.Islands/SeatStonesTests.cs`.
- **How far the village's fire lights** is its homes' to say (`IVillageHomes.Bonfire`): `BonfireLight.TightPool`, 8 m, as it was; `WholeGathering`, 18 m
  and five times as bright, where the made village stands (`-home-village-made`), whose sail house also stands over the loom in place of the old
  shelter (`CoversTheLoom`).
- **The long houses' beds (C149):** where the starting village's homes are laid (`VillageHomes.Laid`, filled by the
  city's `HomeVillageDrawn`), each long house is a `VillageRoom` (`IVillageHomes.Rooms`: its floor, turn, walls' half
  sizes, its hearth or lamp corner and its beds); a bed is a sleeping mat its household sleeps on (`HomeVillagePlan.Beds`:
  facing the door's half of the house, the hips `BedHips` toward it, so the head lies toward the wall), at the floor's
  height (the feet's ground: a bed lifted to the mat's top left the sleeper in the air and stood them up). `RestingPlaces.Of`
  adds them after the round huts' (`hut` numbered on from the round huts), and `Sailor.VillagePlaces` is made again once
  the homes are laid. `Village.HomeFires` lights a hearth in every round hut and each long house's hearth or lamp after
  dark, seen through the doorways; `Village.Indoors` counts the rooms. Seen (PC Editor,
  2026-12-10, `resting.mjs --only places`): 21 beds, the long houses' 6 lain on with the eyes 0.42 to 0.43 m up.
- **The homes' insides lit as rooms (C149, the user: insides "flat and one dimensional"):** once the village is merged
  (`VillageStandIns`), `Village.Roomed` gives every renderer under the village `IndoorLight.Roomed` and hands the kit's
  shader (`KitIndoors.hlsl`) a room for each round hut (round, its radius the wall's) and each long house (a box, its
  `VillageRoom.door` and `wall`) while the eye is within `RoomsLitWithin` of the fire: a face inside a room is lit as
  the city's rooms are (dark away from the door, the door's sky on what faces it, the hearth's embers glowing warm,
  `HearthEmbers`), so from outside a doorway shows a pool of light falling to dark. The long houses' daylight fill
  lights only the room the eye stands in. Rafters, purlins and ridge over a hearth are sooted; embers lie in the hearth;
  door jambs and a head board line each long house's doorway. Pictures: `tools/views/near/home-village-light-views.txt`.
- **Walked into by their doors (C149, the review of 2026-12-10):** the long houses', the stilt houses' and the canoe
  shed's frames, rails, rafters, posts and thatch are drawn, not solid (`HomeVillageDrawn`'s "Homes"); what is stood on
  or stopped by is: each long house's floor a box to its door (`FloorUnder` under it), its walls' boxes (no lintel box
  over the doorway), the round huts' footings and the old folk's retaining wall ("Footings and walls"), a doorstep ramp
  where a floor stands over the ground before its door (`Threshold`, `RampFrom` 2 cm, at most `RampSlope`; the feet climb
  slopes, never a ledge over about 8 cm), the stilt houses' notched logs' ramps, the pad's own floor (`PadFloor`, a solid box
  at the floor, under the ground's fine skin; the floor drawn as the village's trodden yard, `HomeVillageGround.OnPad`), and a flight of stone steps up the retaining wall wherever a way crosses it (`Flights`, the test
  grounds' `WorkedGround.FlightStones`, a ramp under them), the wall's stones left out there. The bottom rail stops at
  the doorway. The plan is laid only once the home island's plan is finished (`IslandPlan.Finished`, a property so the islands' kept fingerprints hold, after its hill path
  is found; `HomeVillageLaid`, plain, `core/Tests.Integration.Islands/HomeVillageLaidTests`: seed 2 was laid against a
  path still being tried). `node tools/measure/land/home-doors.mjs` stands the player by the fire and walks it along the
  plan's ways into every home and out again: before, the long houses, the stilt houses and the shed stopped at their
  doors and the old folk's hut at its wall; after, all nine in and out.
- **Meeting one** (`Meets`): the free spot within `Reach` (2 m, the hand's) nearest the look within 35 degrees;
  a spot within 0.45 m of another player is taken (`Taken`, `FreeSpot`). In play (`Sailor.TakesRestingPlace`,
  `../Play/CLAUDE.md`): an empty hand closing on a spot puts the body there in the place's pose, facing its way; moving
  the feet stands you up as any rest does (`Rest.Next`). On the Mac (L16): the four logs and the bench sat with the
  eyes 0.79 to 0.83 m over their tops, all 18 beds lain on with the eyes 0.42 to 0.44 m over the mat
  (`tools/measure/play/resting.mjs`). Passing time while everyone rests: `PassingTime` (`../Play/CLAUDE.md`).

### Checks

- `node tools/measure/land/flax.mjs [--times 2] [--sail 200] [--verbose]` (Play mode, the
  whole game twice as fast): pulls seven bundles by hand and lays them on the
  deck, skips to the open sea and sails 200 m (each where it was?), lets one go
  over the side (floats, falls astern?), skips to the village, hangs six on the
  rack, saves, takes three off and loads (six on the rack?).
- `node tools/make/net.mjs <folder> 90 local flax` (`NetFlaxTest`): the joiner pulls
  a bundle and lays it on the deck; the host sees it there.
- `node tools/measure/land/loom.mjs [--pictures <folder>]` (Play mode, twice as fast):
  twelve hung and the clock moved on six and twelve hours at the village and
  4 km off, the sail carried from the dock and fitted by hand, the old one put
  back, a save between the steps.
- `node tools/make/net.mjs <folder> 100 local sail` (`NetSailTest`): the host hangs
  twelve, moves the clock on twelve hours and puts the sail aboard; the joiner
  fits it.
- `node tools/measure/boats/polar.mjs Raft --woven`: the raft's boat speed table under the
  woven sail.
- The scripted run's `16` lines: the open sea before the wind held by hand,
  under each sail in turn (the whole run only).

## In the core (R47)

An island's making and the stands' plain rules build in the plain-C# core (`core/World/World.csproj`, tested in
`core/Tests.Land/RaisingMadeTests.cs`); each is the plain half of a partial class whose other half, in the file
of the class's own name, does the Unity work:

- `Raising/RaisedIslandMade.cs` (`RaisedIsland`: the grid, layers, fine ground, shade, what stands, each step's
  made state), `Raising/RaisingStepMade.cs` (`RaisingStep`: the orders, `Make`, every step found), and each step's
  making: `GroundStepMade` (the grid, its holes, tiles, layers and far grid; packing for the mesh is
  `GroundStep.PackForTheMesh` in Unity), `CliffRockStepMade` (which level a chunk shows, `JointRows`),
  `RocksStepMade`, `PathStonesStepMade`, `WaterfallStepMade`, `OldShrineStepMade`, `FlaxStepMade`, `PalmsStepMade`,
  `GroundLookStepMade`, `PlantsStepMade`; `CliffsStep` whole.
- **A big island** (`GroundStep.Big`, #1727) keeps no corners: `GroundPoints` works out each square and solid tile again from its heights as it is
  raised; its low plants (`IslandPlantsStep.lowNear`), solid trunks (`trunksNear`) and paths' stones (`PathStonesStep.near`) are held only round
  the eye. A tool or a test that wants all of it calls `MadeWhole.Fill`, `IslandPlantsStep.Whole` or `WholeLaid`. `Laid`'s places are the
  world's when the game lays them, the island's own from `WholeLaid`.
- The stands: `PlantStandShapes` (the plants' kinds and shapes), `FloraStandShapes` (the flora's kinds, slots and
  shapes), `ForestStandShapes` (the trees' shade and shapes), `PalmStandLevels` (the palms' lines and sides).
- `Flax.cs` (where flax grows; what is left by the clock, the pulls and the mesh are `FlaxInPlay.cs`), `Torches.cs`,
  `Moulds.cs`.

A making step's new code that needs Unity (a mesh, `Bounds`, a texture, `GameClock`) goes in its Unity half.

**A far tree is a picture of the near one** (#1766): `TreePictures`, `Sheeted`; how, and how to prove a change: `unity/docs/islands-and-land.md`.

**An ordinary island's plants** (#202, `-island-plants`): `Raising/IslandPlantsStep` lays, raises and draws them, `IslandPlantStand`
by squares of 32 m, three levels and a cross-fade; its trunks are `SolidTrunks` under their own number (4), so every copy of
the game in a crew starts with the same switch. `Land.shader`'s `_WaysWorn` (0 but on these) ruts the roads and blows sand over them.
- **Its planting and its palms are a worker's until `making` is whole, and the planting is let go once raised (#1800):** what plays in the frame asks `IslandPlantsStep.HeardOnceMade`, or looks for `owner` first, and reads `wood`, never `planting.pieces`.
- **What feet go round, asked after the planting is let go (#1802):** `IslandPlantsStep.Made.walkedRound` (`LandPlan/WalkedRound`) gives the trunks, stones and logs; on a big island the stones and logs are worked out again when asked, so ask on a worker. `LetGo` is the letting go itself, for a test to do as the game does.
- **A planted hedge stops a walker:** `LandPlan/HedgeRuns` joins thorns up to 2.3 m apart, `IslandPlantsStep.PastHedges` keeps the player out of them (never pushed out, only kept from going deeper), and `LandPlan/HedgeGates` gives a field its hedges shut in one gate. Its thorns are no `SolidTrunks`.
- **Light through the leaves (#1122):** each stand hands its kind's crown and share to `Boat/Forest Tree` by `LeafGrowthShown.Put` (nothing without `-leaf-light`); a new stand must too, or its plants stay dark against the sun.
- **Dry sand that runs in the wind (#1731, `-running-sand`, on in `-all-new`):** the rule `RunningSand`, what shelters the sand `SandShelter` (a small map round the eye, laid from
  `RunningSandStepMade.StandsOn`: rocks, driftwood, the cay's logs, huts), the look `Shaders/RunningSand.hlsl` in `Land.shader`'s pass under its own word `SAND_RUNS`, turned on by
  `LooksCompiled.Sand` only while a gust passes 7 m/s and the detail is not low. Its numbers `SandFrom`, `SandWhole` and `SandWraps` are the rule's (`RunningSandTests`). Blown sand smooths
  footprints over (`FootprintBook.blown`, `SandPatch`'s Wash) and is heard (`Sound/SandHeard`). Films: `tools/sea-bench/README.md`, `--sand`.
- **Soft flames** (#1709, `-soft-flames`, on in `-all-new`): the huts' hearths, not the gathering fire, drawn by `VillageSoftFires.cs` from `Fire/HearthFlames.cs`, one sum of the second for the cards and their light; the particles' renderers are then off. A fire's look of one's own is `FireOption.CopyOf`: `new Material(...)` loses the baked pictures, which are no property of `Flame.shader`, and the fire is an orange rectangle. Its smoke is lit by the hearth alone (`_Glow`), not by the sky over the hut.
- **The ground near the eye** (#1709, `-ground-underfoot`, on in `-all-new`): `Look/Shaders/Underfoot.hlsl` (one set of sums: a height, and from it the stuff, the normal, the shade, the edges; nothing past 42 m) under the word `GROUND_UNDERFOOT` in `Land.shader`, `Grass.shader` and the towns' `TestGround.shader`; what each kind's floor is made of is `Look/UnderfootFloor.cs`, eight numbers and four colours, no map. The loose things (`Look/UnderfootBits.cs`, laid by the seed round the eye) are raised by `Raising/UnderfootStep`. Low detail has none of it. A new kind of island needs a line in `UnderfootFloor.Of`.
  The land takes it a cell at a time from a material (`LAND_UNDERFOOT`, `UnderfootStep`, `Look/UnderfootCells.cs`), but for the bed and the low bare sand (`Look/UnderfootBare.cs`); a new mesh of ground says so by `UnderfootStep.Ground`, a copy of the land's material by `UnderfootStep.Lie`.
- **Gravel by the streams** (#1819, `-gravel-streams`, off): only on an island made land first, with which its lines are kept (`IslandMaker/LandFirst/StreamRuns`); every other island has **brooks** (`BrookMade`, `BrookBed`, `Raising/BrookStep`, the rules in `../LandPlan/Brooks/`). Told by `MadeIslands/MadeGroundStreams`, read by the metre in `LandPlan/GravelFine`, handed over by `UnderfootStep` and `Look/StreamsShown`, drawn by `Look/Shaders/StreamBanks.hlsl` and `Shaders/StreamWater.hlsl` in the cells a stream runs through alone (`GRAVEL_STREAMS`). It moves no height; the sea is told to end where such a bed dips below it (`GravelFine.OverTheSea`, `SurfStep`). One island's map is held at a time, the nearest's. `docs/research/looks/dirt-in-the-game/README.md`.
  The land takes it a cell at a time from a material (`LAND_UNDERFOOT`, `UnderfootStep`, `Look/UnderfootCells.cs`), but for the bed and the low bare sand (`Look/UnderfootBare.cs`); a new mesh of ground says so by `UnderfootStep.Ground`, a copy of the land's material by `UnderfootStep.Lie`. An island whose dirt stays (`-dirt-stays`, #1819) wears `LAND_LEFT` there instead: the same, and `Shaders/WaterLeft.hlsl`, gravel and mud by the shares in `over.xy` where no way lies.
- **What stands in the ground** (676): `UnderfootStepFeet` lays `LandPlan/FootMap` round the eye on a worker and hands it over (`Look/FeetShown`, `Look/Shaders/StoneFeet.hlsl`), one island's at a time; the grass lays its own map again after it. Low detail has none. The game's own corner shade (`GroundShade.hlsl`) is faint at a seam; `StoneFootOn` darkens the soil a little more.
- **Worn edges of rock** (697): `Raising/RocksStepWorn` gives a square of rocks within 41 m the land's material with the word `ROCK_WORN` (`Shaders/WornEdge.hlsl`); its near shape alone carries the edges (`NearRockCorner`). The shadow and the solid are the uncut rock's. `docs/research/looks/worn-edges-of-rock/README.md`.
- **Worn edges of the broken cliffs** (711): the finest skin of rock in masses carries its edges' planes (`CliffWornCorner`) and wears `_ROCK_MASSES_WORN` or `_ROCK_GMASSES_WORN` (`Raising/BrokenCliffsStepWorn`, `Shaders/WornRock.hlsl`). Only a stone closed all round is cut in outline; the skin is worn in light alone, for a cut there shows slits. `CliffPacked.corners` is null for such a chunk: read `Places`. `docs/research/looks/worn-edges-of-rock/cliffs/README.md`.
- **A river** (#1756, `-river-to-follow`, off): the island stands without it; then `RiverNear` has the workers make it by squares of 48 m, the nearest first (`RiverMade`, `RiverPieces`, `RiverStoneShape`), and lets go what is far behind; `Raising/RiverStep` takes a square up, bakes the middle fineness to stand on, and draws it: the water by
  `Shaders/RiverWater.shader` (`_RIVER_FALL` for a fall's sheet), stones, wood and rock by `Shaders/RiverThings.shader` at three finenesses. The rules are `../LandPlan/Rivers/`. Not yet seen in Unity.
- **Gravel by the streams** (#1819, `-gravel-streams`, off): the lines are kept with the island (`IslandMaker/LandFirst/StreamRuns`), told by `MadeIslands/MadeGroundStreams`, read by the metre in `LandPlan/GravelFine`, handed over by `UnderfootStep` and `Look/StreamsShown`, drawn by `Look/Shaders/StreamBanks.hlsl` and `Shaders/StreamWater.hlsl` in the cells a stream runs through alone (`GRAVEL_STREAMS`). It moves no height. Each ground has its own stones (`MadeGround.StreamStone`: black on a volcano, pale by the bones). With `-life-first`, with this switch or without, nothing takes root in a bed (`MadeGround.InABed`, `LandPlan/LivingByStreams`). `docs/research/looks/dirt-in-the-game/README.md`, `docs/work/reviews/life-and-gravel/README.md`.
- **An island's making shared out** (brief 561): `RaisingStep.MakeAll` (`Raising/StepsSharedOut`) runs every step's made half; a step no later one reads (`MadeBeside`, the broken cliffs) is made beside those after it. An island let go is made no
  further. What a step's `Make` tells anybody outside the island (`RiverHeard.Tell`, `GorgeHeard.Tell`) it must take back in `TakeBack`, asked also for an island dropped before it was raised: told and not taken back it holds the
  whole island for good. The meshes one stands on are cooked as each step is raised, not after the last.
- **A kind of plant first comes in a picture of its own (638):** `KindsComing` in `PlantStand` and `FloraStand`; a kind once drawn never waits. A shape for the card is made ready by whoever makes it (`ShapeReady`). Marks: `PlantStand.Gather`, `.Send`, `FloraStand.Gather`, `.Send`, `UnderfootStep.Taken`, `.Look`.
