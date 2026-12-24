<!-- Read from the code and partly timed on 2026-12-24 at fb87bb846, before the mends in README.md: lines are as they were then. -->
# Audit: what each frame and physics step pays for (Play, Net, Menu, Boats, BoatPlan)

Paths are under `unity/Assets/Boat/Scripts/`. Lines were read on 2026-12-24 just before `16ffe3bd6`, `88f224883` and `260f8cfed` landed; only BoatOnSand, PulledUp, HullWater and IslandPlan moved.

**How to read the numbers**
- **Measured** = .NET 8, this 4-core cloud machine, the game's own rule code, median of 7 rounds. Runs differed by up to 2x (shared machine), so ranges are given.
- **Mono guess** = 2 to 3 times the .NET figure (the standalone build is Mono: ProjectSettings `Standalone: 0`). A guess, never timed.
- No row has been timed in Unity. Counts and call chains are read from the code. Native Unity calls are guesses throughout.
- Physics is 80 steps a second (0.0125 s): 1.33 steps a frame at 60 fps. Hurried at 8x it is up to 8 steps a frame (deltaTime is capped at 0.1 s).
- `GameClock.Time`, `Reached` and `Next` run on SCALED time (GameClock.cs:88, 104, 106). Every "once a second" look runs 8 times a real second when hurried at 8x. That turns several small costs into real ones.
- "Ship" rows cost nothing until the ship is out of her stowage (`OwnRafts.ShipUnlocked` is false; she comes by the Debug row or the slip).
- Bench: (a bench not kept) (a copy of core and Scripts; nothing was built in the repo). Run `dotnet build -c Release -o <out>`, then `dotnet <out>/audit.dll`. It holds the last round only (sail table, Covers test, bed count); the earlier rounds' code was overwritten, their figures are below.

## B) The ten worst suspects, dearest first

### 1. Every sail is shaped again every frame, furled or not, with constant sums inside
- **Chain:** Boat.LateUpdate Boats/Boat.cs:347 -> BoatRig.ShowSail Boats/BoatRig.cs:122-137 -> BoatSails.Shape Boats/BoatSails.cs:36-69 -> SailShape.Shape Boats/SailShape.cs:103-155 (25 x 19 = 475 points, about 10 Sin and up to 4 Pow each), then SailTrim.Build Boats/SailTrim.cs:28-67 (bolt rope tube, robands, reef points). Then `mesh.vertices`, RecalculateNormals, RecalculateBounds, and the trim mesh cleared and refilled.
- **Measured:** raft 83-133 us cloth + 77-98 us rope, 5.2 KB garbage a frame. One ship's sail 103-222 us + 200-304 us, 24.7 KB garbage; she has three: about 0.9-1.6 ms and 74 KB a frame. **Mono guess:** raft 0.4-0.6 ms a frame, ship 2-4 ms, plus the mesh uploads.
- **Really depends on:** set, fill, shiver, wind, time, hang. `hold`, `up`, `free`, `along` (all the Pow, three of the Sin/Cos) depend only on the grid spot and on square or not.
- **Also:** the furled rest at BoatSails.cs:50 never works for the raft: `sail.set < Min(furledDrawn, 0.01)` and `furledDrawn` is 0 for all but the ship (set only at ShipLook.cs:75). A raft with her sail down, or lying pulled up on the beach, pays in full while the cloth is visible (its shadow counts) within 300 m; past that, every 4th frame.
- **Mend, same answers:** tables per grid spot for the four constants, one set for square and one for not; skip the shiver term when shiver is 0. **Proven:** 0 of 1,900,000 points differ, to the bit; 85 -> 36 us (raft), 107-143 -> 51-59 us (ship). In SailTrim: keep the `edge` list and the 3-point lists, keep cos/sin per side, set triangles and uvs only when the counts change.
- **Mend, changes the look slightly:** give the raft a `furledDrawn` above 0 so a lowered sail rests. It would stop the small slack ripple in the rolled cloth, so it needs the user's eye.
- **In core:** SailShape, SailTrim yes (SailShapeTests). BoatSails, BoatRig no.
- **Confidence:** high.

### 2. The chart is drawn again every 3 game seconds though nobody looks at it
- **Chain:** ChartSheet.Update Play/ChartSheet.cs:71-92: the only tests are "the chart changed" and DrawsEvery = 3. No test for Held, a mate's ChartUp, or a lectern in sight. Worker: ChartSaved.Parse + ChartDrawing.Draw (1400 x 1050). Main thread: Show, ChartSheet.cs:115-126: Flipped (4.4 MB copied), LoadRawTextureData, Apply (upload).
- **Measured:** worker 405-442 ms and **42 MB of garbage a drawing**; Flipped 0.38-0.69 ms on the main thread, plus the load and upload (not measured).
- **How often:** sailing new water, new 100 m sea cells come every few seconds, so close to every 3 s; hurried, back to back.
- **Suspect, not verified:** 42 MB each 3 s on Mono's one heap should drive the incremental collector on the main thread. This may be the bigger cost. Look for GC.Collect in the frame phases.
- **Mend, same picture:** reuse the big float and byte arrays between drawings (ChartDrawing.cs:25, ChartCloth.cs:32, 57, 80, 117, `picture.rgb`). They must be cleared where a fresh array's zeros are relied on.
- **Mend, bigger:** start a drawing only while a sheet is held (me or a mate) or a lectern is near and active; leave `drawnChange` behind otherwise. The first look then shows the last picture for as long as one drawing takes (about 1 s on Mono, guess).
- **In core:** ChartDrawing, ChartSaved, ChartCloth, ChartSheetPlan yes. ChartSheet no.
- **Confidence:** high on the waste, medium on the main-thread hitch.

### 3. A crew sitting under way: every island near asked for its height at every point, islands that do not reach there included
- **Chain:** SittingTogether.Update Play/SittingTogether.cs:65 -> VoyageWatch.Step Play/VoyageWatch.cs:31, 43 -> HurryBoat.TopWhileOneWaits -> Looks Play/HurryBoat.cs:57-71 (LandEvery = 1 game second) -> Hurry.LandNear (16 rays, 50 m steps, out to 2000 m + 600 s of speed) and SitTogether.LandAhead -> HurryWatch.Highest Play/HurryWatch.cs:14-19. Highest calls `plan.Height(at)` for every plan in Near with no Covers test.
- **Measured:** 1.9-4.3 ms a look near islands (mean 4.1 ms over 161 places at sea). **Mono guess:** a 5-12 ms hitch each game second, so 4 to 8 times a real second when hurried.
- **Besides, every frame:** DangerAhead Play/HurryBoat.cs:114-127 (IslandPlan.Near, then Highest each 10 m for 150 m + 60 s of speed): 98-166 us measured near two islands, 9-10 us with none.
- **Mend, same answers:** `if (plan.Covers(at))` in Highest. **Tested:** 0 of 161 answers differ over 3 seeds, 4061 -> 185 us (22x). Make it a core test over more seeds before merging: it rests on the ground outside a plan's square being below Hurry.Shallow (-2 m).
- **In core:** HurryWatch, Hurry, SitTogether, HurryDangers yes. HurryBoat, VoyageWatch no.
- **Confidence:** high. Only while everybody asks for time to pass aboard a boat this machine runs.

### 4. The sea asked one place at a time in the physics step (keel strips, resting boats)
- **Chain a:** Boat.FixedUpdate Boats/Boat.cs:292 -> BoatStep.Step Boats/BoatStep.cs:160-161 -> Fin.Apply -> WetShare BoatPlan/Fin.cs:49-57 -> `seaHeightAt` -> SeaSampler.One Sea/SeaSampler.cs:130. Each asking packs all 64 waves and sums them 6 times, not in a Burst job. Counted: raft 3, canoe 3, ship 12 a step. Rowing adds 2 heights and 2 grounds a step (Boats/Oars.cs:256).
- **Chain b:** BoatAfloat.Ride Boats/BoatAfloat.cs:140-167: 1 + 4 heights (Level, :304) a step for each boat resting at a berth within 300 m; farther, every 4th step.
- **Chain c:** BoatHarpoon.Step Boats/BoatHarpoon.cs:147: one height a step though HarpoonGun.Step uses it only while Flying. Ship only.
- **Measured:** 14-22 us a place (SeaWaves.Sample, the same sums). 14 places in one SampleMany: 39-47 us plain C#; in the game that is Burst on workers. Raft 45-65 us a step, ship 170-265 us, a resting boat 70-110 us.
- **Mono guess a frame:** raft 0.15-0.25 ms, ship 0.6-1 ms, each resting boat 0.2-0.4 ms; 6 times that when hurried at 8x.
- **Mend:** gather the fins' bottoms and ask `seaHeightsAt` once, as the oar ports (BoatStep.cs:292) and blades (Oars.cs:166) already do. Boat.cs:229 hands `seaHeightsAt` only to summedInWater designs: hand it to all. Ride: one SampleMany of 5. Harpoon: ask only while Flying (identical).
- **Same answers?** To float rounding (Burst against Mono sines), not proven to the bit. SeaSampleManyTests holds one against many in the core. Watch one thing: SampleMany takes the surf bed and wave shares at the first place only; fine over a boat's length.
- **In core:** BoatStep, Fin, Oars, HarpoonGun yes. BoatAfloat, BoatHarpoon, SeaSampler no.
- **Confidence:** high on the count, medium on Mono time.

### 5. The whole chart written out as text once a game second to see whether it changed
- **Chain:** CrewChart.Update Play/CrewChart.cs:134-145 -> Write :173-182 -> ChartSaved.Into Chart/ChartSaved.cs:40-108. `Sea` (:78) sorts every sea cell ever seen into a new SortedDictionary of lists; then the text is compared letter by letter. With the crew parted, ChartCrewSaved.Lines writes and splits each company's charts too.
- **Measured** (simulated sailing): 1 h, 1,396 cells: 0.24-0.44 ms. 10 h, 13,042 cells: 0.6-3.4 ms, 170-190 KB garbage. 40 h: 1.8-3.5 ms, 430 KB. **Mono guess:** a 1.5-8 ms hitch each game second in a long game; it grows for ever.
- **Really depends on:** the chart having changed. Lying still, nothing has.
- **Mend, same answers:** a change number on Chart and ChartCrew, raised wherever saved state moves (the sea's `Add`, Raise, Mark, Straightened, names, seen, visited, span, crewX, slowest, companies); write only when it moved. Careful: `crewX` is saved with full digits and moves with every step (Chart.cs, Unwrapped), so at sea the text changes nearly every second. The real gain at sea is therefore keeping the sorted rows of cells and rewriting only the rows added to.
- **In core:** Chart, ChartSaved, ChartCrewSaved yes. CrewChart no.
- **Confidence:** high.

### 6. (Already mended while this audit ran) A raft afloat asked the ground at ten places each step for nothing
- I found this in PulledUp.Step and BoatOnSand.Step before `88f224883` landed; that commit and `260f8cfed` (the boxed enumerator in GroundUnder) mend it. My reading agrees with the mend: with no hands on her and not Kinematic, `aground` fed only Wet's target, which is the same either way.
- Measured before: 25-33 us a step 60 m off home, 9 beds.
- In its place in the ten, see 11.

### 7. The raft and the canoes push their body about 900 native calls a step
- **Chain:** Hull.FixedUpdate Boats/Hull.cs:177 -> HullWater.Step -> Push BoatPlan/HullWater.cs:223-267 (two AddForceAtPosition and one GetPointVelocity a piece) and Slamming :338. UnityBody sends each to PhysX.
- **Counted a step:** raft 410 GetPointVelocity + 474 AddForceAtPosition; dugout 786 + 879; village canoe's main hull 816 + 949. The ship does not pay it: `summedInWater` (ShipPlanDesign.cs:113) uses SummedBody, one push a step.
- **Guess:** 0.1-0.25 us a call: raft 0.1-0.2 ms a step, canoe twice that; times 1.33 a frame, times 8 hurried.
- **Mend:** `summedInWater = true` for the others. The same sums, but in managed floats: equal to rounding, not to the bit. Lashed hulls already fall back to the old way (`summed && ownBody`). Boat.cs:272 also sums the whole BoatStep for such designs. Needs the sailing tests and a feel check.
- **In core:** HullWater yes. UnityBody, SummedBody no.
- **Confidence:** high on the counts, medium on the time (only Unity can say).

### 8. The ship's 15,708 patches walked though nothing burns (ship out only)
- **a. Ten times a second:** PatchesShown.Emit Boats/PatchesShown.cs:175 -> DeckFireShown.EmitFlames :64 and EmitSmoke :81 (step 1 when nothing smokes) and CountSmoking :173. Measured 17 + 89-95 us. Mend: leave EmitFlames' loop when BurningCount is 0 (identical). For smoke keep a count of patches that smoke or steam, raised where `heat` changes.
- **b. Four times a second, alone too:** PatchesShown.cs:97 calls `Share.Due()` BEFORE asking whether anybody else is there -> HostPatchShare.Changed Patches/PatchShare.cs:65: the dials as text, every patch compared, changes packed, snapshot. Measured with the fire step: 0.83-1.2 ms and 137 KB against 0.24-0.45 ms and nothing without it. Mend: ask only while Shared.Together and Joined. ForJoiner already takes a fresh snapshot and sends the whole, so a joiner loses nothing; check that a late first Due after one joins only repeats changes. RaftFires.Send (Boats/RaftFires.cs:338) already does it in the right order.
- **c. Four times a second:** Leak -> SeaOverHoles.Ask over 6,186 hull patches through a delegate: 41 us with no hole. Spread it or keep a list of holes.
- **d. Every 2 s:** SoakHer 122-132 us, with a delegate a patch.
- **In core:** Patches, PatchShare, SeaOverHoles, FireHarm, BoatSoak yes. PatchesShown, DeckFireShown no.
- **Confidence:** high; b is the clearest.

### 9. A boat's far stand-ins remade up to four times a second while her sail is trimmed, however near the eye is
- **Chain:** BoatStandIns.LateUpdate Boats/BoatStandIns.cs:120-128 -> Key :163 (boom to 4 degrees, sail to 0.1, count of parts shown) -> Make :191: two meshes built and uploaded, FarShapes.Thing, `keptFov = -1`, so SetLODs with `whole.ToArray()`.
- **Measured** (sums only): ship 0.6-1.0 ms, 53 KB; raft's block 33 us, her parts not counted. **Mono guess:** 2-4 ms for the ship with the uploads, while tacking or swinging.
- **Always:** Key every 0.25 s (GetComponentsInChildren, a new list, `rig.Find("Boom")`, every renderer's enabled and active). Count every 1 s: GetComponentsInChildren<Renderer>(true), each parent's `.name` (a string each) and GetComponentInParent<Loose>. All boats count in the same frame.
- **Mend:** while the camera is well inside the whole-to distance (300 or 450 m), keep the stale mark and make when it nears that; the picture is the same because the stand-ins are not drawn. Check that nothing else reads them near (FarShapes.Thing holds the block mesh). Give each boat its own moment.
- **In core:** BoatLevels yes. BoatStandIns no.
- **Confidence:** medium (the uploads and SetLODs need Unity).

### 10. Every loose thing packed (host) or searched for (joiner) every frame, not every network tick
- **Host:** NetWorld.Update Net/NetWorld.cs:627 -> ShareLoose :560-586: ShareOf for each thing (Land/LooseThingsShared.cs:18: Shared, TowedBy, transform reads, TryGetComponent<Torch>), then compared.
- **Joiner:** FollowLoose :588-604 -> LooseThings.Follow -> Find Land/LooseThings.cs:41, a walk through All for each thing: N x N Unity null tests.
- **Counts:** about 30-60 things (suspect: by eye from the makers; logs, torches 6, moulds 4, flax 4, resin 3, poles 2, timber, taken coconuts). **Guess:** host 0.1-0.2 ms, joiner 0.1 ms a frame. Nothing when alone.
- **Mend:** host: share once a network tick (values are only sent then). Joiner: an id-to-thing dictionary beside All (same answers), and follow only when the list changed, but keep the "taken in the last 1.5 s" rules, which read the clock.
- **In core:** no.
- **Confidence:** high on the shape, low on N.

### 11. (Takes 6's place) Afoot with empty hands, all the village's seats are measured, wherever one is
- **Chain:** Sailor.Update -> Afoot Play/SailorFeet.cs:120 -> TakesRestingPlace Play/SailorResting.cs:61-76 -> RestingPlaces.Meets Play/RestingPlaces.cs:167-186: 56 places, 62 spots; each Spot turns a Quaternion.Euler (`Along`) before the 2 m reach is tested. Then ViewSeats, TownWalk and SeatsLaid are asked too.
- **Measured:** 13-25 us a frame from 3 km away. **Mono guess:** 40-80 us (Quaternion.Euler is a native call there).
- **Mend, same answers:** pass over a place whose `at` is farther than reach plus half its row (`(takes - 1) * 0.5 * Apart`) before asking for its spots; or keep each place's spots from the start.
- **In core:** RestingPlaces yes. Sailor no.
- **Confidence:** high; small.

## A) Every such method

"Rate" is after its early-outs. Garbage is a frame unless said. Times are Mono guesses.

### Boats
| Where | Calls | Rate, over how many | Asked again though unchanged | Garbage | Guess us/frame | Dearest state |
|---|---|---|---|---|---|---|
| Boat.cs:233 FixedUpdate | OnSand.Step, Weigh, Strain, BoatStep.Step, RestWhenStill, or Ride | each step, each boat not stowed and run here (usually 1; stowed return at once) | fins' sea (B4); beds mended today (B6), mass and inertia set each step though the load is the same | none left after today's mends | raft 200-350, ship 700-1200, plus the Hull row | hurried 8x; ship |
| Boat.cs:309 OnCollisionStay | HullTouched.Say, Afloat.Touch | each step while touching | nothing dear; the strike part (IslandPlan.Near, Shape) once a strike | the Collision object | 5-20 | aground |
| Boat.cs:317 Update | sand sounds, KeepPace, tiller, oars, sheets | each frame, each boat out | sheets' ends set each frame | none | 10-25 a boat | ship |
| Boat.cs:328 LateUpdate | bilge, anchor, painter, ShowSail | each frame; settled boats only painter and pennant | sail shape (B1); cone's rest pose set each frame | 5 KB raft, 74 KB ship | raft 400-600, ship 2000-4000 | under sail, seen |
| Hull.cs:162 FixedUpdate | HullsAhead.Wait, HullWater.Step | each step, each hull enabled | Tuning built and Validated each step | none seen | raft 200-400, canoe 400-700 (B7) | hurried |
| HullsAhead.cs:34 FixedUpdate | corners placed, jobs begun | each step, all live hulls (325 corners at most) | nothing | none | 10-20 | many hulls |
| BoatStandIns.cs:107 LateUpdate | Count 1 s, Key 0.25 s, Make on change | each root boat not stowed | all (B9) | lists, name strings | 5-20 mean, 2000-4000 spikes | ship tacking |
| RaftFires.cs:112 Update | Look 0.5 s; StepAll, Emit when a flame is near | 0.5 s over 1-5 rafts | FlameNear over torches and houses; Of(b) makes a closure | small | 2 idle; 200-1000 burning (guess) | a raft burning |
| PatchesShown.cs:79 Update | Step, Due, Write, cells.Show, Emit | ship only | B8; WeatherHere each frame though used 4 times a second | 137 KB 4 times a second | 100 mean, 2000-3000 spikes | ship afloat |
| ShipLook.cs:540 LateUpdate | lights, sea kept out, yards, oars, hands, ShipMade.Step | each frame, ship; oars and hands posed even while stowed (24 oars) | poses set though still | none | 40-80 | rowed |
| RaftHemSway.cs:29 LateUpdate | RaftHem.Swayed, SetVertices | each frame while visible, a few hundred corners | Strength(wind) worked out a corner, the same for all | none | 60-150 | in sight |
| RaftMadeAfar.cs:20 LateUpdate | distance to the camera | each frame | - | none | 1 | - |
| RaftLamp.cs:48 LateUpdate | hour, light flicker | each frame, each dressed raft | enabled set each frame | none | 1-2 | night |
| OwnRafts.cs:38 Update | book, LostRaft | each frame, few boats | LostRaft each frame though a slow clock; GetComponent on the ship | none | 5-15 | raft adrift |
| BoatRope.cs:91, :101 | 4 line points; pull | only a boat roped | - | none | 2-5 | roped |
| Gangway.cs:48, :54 | Lay: plank's place and scale | both each step and each frame while down | laid twice; a scaled collider moved | none | 5-10 | alongside |
| PolesHeld.cs:40 FixedUpdate | every loose thing looked at; SphereCast if a pole is in my hand | each step | GetComponentInParent<Boat> each step | small | 5; 20 with a pole | swinging |
| Mooring.cs:17 | soft hold | boat workbench only | - | none | 2 | - |
| SailSeeThrough.cs:39 (render) | one global vector | each camera | - | none | 1 | - |

### Play
| Where | Calls | Rate, over how many | Asked again though unchanged | Garbage | Guess us/frame | Dearest state |
|---|---|---|---|---|---|---|
| Sailor.cs:464 Update | intent, the way of being | each frame, me | MateHolding asked for each handle before the cheap reach test (SailorHands.cs:269 before :272) | small | aboard 20-40; afoot 60-200 | afoot in a town |
| - its afoot part | Ground rays 3 or more, sphere casts 2-4, sea.Sample, 62 resting spots | each frame | village's 62 spots measured even a kilometre away: 13-25 us measured (SailorResting.cs:71, RestingPlaces.cs:173) | none | in the above | hands empty |
| Sailor.cs:636 LateUpdate | eyes, hands, robot.Pose, drawn view | each frame, me | HandOn walks all loose things a hand | small | 30-80; third person 60-150 | third person: 2 sphere casts, sail cuts, 1 sea height |
| RobotBody.cs:378 LateUpdate | limbs, fingers, PersonLaying | each frame, each body within 60 m (own always) | poses the whole body each frame by design | none | 80-200 a body | rowing |
| - its Crest | 9 sea heights one at a time (RobotBodyLife.cs:135) | 5 a second aboard, each body | could be one SampleMany | none | 200-400 spike | hurried |
| CrewChart.cs:128 Update | Look, Write | 1 game second | B5 | 40-430 KB a second | spikes 1500-8000 | long game |
| ChartSheet.cs:59 Update | draw, flip, upload, Hands | each frame; a drawing each 3 game s | B2; Hands makes an array each frame (:196) | 40 B; 42 MB a drawing (worker) | 5; spikes 1000-3000 | sailing new water |
| TrailedLines.cs:114 Update | FloatAt, Show | each frame, 1-2 lines | SetActive and enabled set each frame | closure for Share | 5; 40-60 with a line out | trailing |
| SittingTogether.cs:54 Update | mates, VoyageWatch | each frame | B3 while all sit | small | 10; 300-500 seated near land, spikes 5000-12000 | crew seated |
| SittingTogether.cs:148 OnGUI | nothing unless a line shows | each GUI event | - | GUIContents while shown | 2-5 | asked to sit |
| ChafedSheets.cs:57 Update | Lines by (boat, mast) | each frame, every boat with a step, stowed ones too (about 10 masts) | the same keys hashed 2-4 times a frame | closure for Share | 10-20 | - |
| ChafedSheets.cs:193 LateUpdate | Frayed, Parted, strands | same | same | none | 5-10 | frayed |
| Hurrying.cs:55 Update | Tell, CrewSeated.Step | each frame | small | none | 5-15 | - |
| Hurrying.cs:49 LateUpdate | Sounds.Lifted | each frame | set though the same | none | 1 | - |
| Helm.cs:63 Update | keys | each frame; returns early aboard | - | none | 2 | - |
| BoatCamera.cs:19 LateUpdate | overview camera, 1 sea height | only off the sailor | - | none | 0 in play; 30 | - |
| Autopilot.cs:24 Update | steer, trim | probes only | - | none | 0 | - |
| AnimalsAtHand.cs:15 Update | AshoreAnimals.Touching | ashore, hands empty | not followed into Life | ? | 5-20 | by a herd |
| LongestFrameSaid.cs:27 Update | FramePhases sums | each frame in a build | - | not followed further | 2-5 | - |
| FramePhasesHooked.cs:113-117 (loop hooks) | clock marks | 10 a frame + 1 a step | - | none | 1-2 | - |
| ThirdPersonView.cs:34, :44 (render) | camera moved and put back | each camera | - | none | 2 | third person |

### Net
| Where | Calls | Rate, over how many | Asked again though unchanged | Garbage | Guess us/frame | Dearest state |
|---|---|---|---|---|---|---|
| NetWorld.cs:606 Update | shares or follows | each frame in a session | B10 | host: a list when the count changes | host 100-250, joiner 100-200 | many loose things |
| NetBoat.cs:196 Update | about 25 values compared | each frame, each boat (about 7), stowed ones too | the whole Keepings struct built and compared each frame (NetBoat.cs:117); could be once a tick | none | 5-10 a boat | ship |
| NetBoat.cs:134, :142 | ease at a handover | each step; each frame | - | none | 1 | - |
| NetSailor.cs:288 Update | own state told | each frame, a player | once a tick would do | none | 5-10 | - |
| NetSailor.cs:420 LateUpdate | a mate's pose, CarryFor, robot.Pose | each frame, each mate | loose things walked 3 or more times a mate | none | 30-60 a mate, plus RobotBody | full crew |
| NetVoice.cs:151 Update | Match | each 0.5 s with a channel | FindObjectsByType, a new Dictionary, ToList each time; NetSailor.All is there already | about 1 KB each | 1; 50-100 spike | in voice |
| NetSession.cs:303 Update | counts | each frame | - | none | 1 | - |
| VoiceMeter.cs:17 Update | level | 1 s | - | none | 1 | - |

### Menu
| Where | Calls | Rate, over how many | Asked again though unchanged | Garbage | Guess us/frame | Dearest state |
|---|---|---|---|---|---|---|
| PauseMenu.cs:98 Update | keys; KeepItself | each frame; the save each few minutes at a quiet moment | the text and file are made on a worker; gathering is on this frame and logs its own time ("KEPT gathered in") | the whole save, once | 3; the gather unknown, read the log | long game |
| PauseMenu.cs:212 OnGUI | nothing unless open or arriving | each GUI event | rows made again each event while open | while open | 3 | menu open |
| HelmHud.cs:23 Update | ring.Learn, keys | each frame | - | none | 2 | - |
| HelmHud.cs:34 OnGUI | ring, held mark; F2 panel | each GUI event | nothing dear | the F2 text while shown | 10-20 | F2 open |
| WordsUnderShown.cs:27, :33 | subtitle | only while someone speaks | CalcHeight and a GUIContent each repaint | small | 10-20 | talking |
| PictureWatched.cs:32 Update | frame timing | after 60 s, unless the player set the detail | Islands.Ready walks all raised islands and steps each frame | none | 5-15 | many islands up |

BoatPlan has no such method of its own.

## C) For Unity to time (counts from the code, a frame)
- **Meshes uploaded:** raft under sail 2 (475 points with normals and bounds recalculated; bolt rope cleared and refilled) + the hem. Ship 6 (trim 3,690 corners, 5,186 triangles each). Stand-ins 2 a remake, up to 4 a second a boat.
- **Textures:** chart 1400 x 1050 RGB (4.4 MB) up to each 3 game seconds.
- **Transforms:** a person's body up to 53 bones read and written, and up to 30 finger joints before that; ship: 24 oars x 2, 3 masts, wheel, hands. Raft about 8.
- **Line points set one by one:** sheets 2-3 a line, painter 6, anchor 8 (each a native call; SetPositions would be one).
- **Colliders moved:** the resting boats' bodies each step (MovePosition), the gangway's plank (scaled) each step and each frame, loose things a joiner follows.
- **Rigidbody a step:** raft 474 AddForceAtPosition + 410 GetPointVelocity; mass, centre and inertia set each step (Weigh), which may make PhysX work: suspect, worth a look.
- **LODGroup.SetLODs** after each stand-in remake and at each 0.5 degree of field of view: "Widened" changes it with speed, so perhaps often under way (suspect).
- **Property blocks:** ship's sails when the painted share moves a step (ShipMadeShown.Sewn); otherwise none each frame. Globals: SeaKeptOut.Lies, KitPatches.Show and Holes (ship), SailSeeThrough a camera, ChartSheet `_Light`.
- **GC:** take GC.Collect and the managed heap while sailing new water with a chart (B2), and with the ship under sail (B1).

## What is verified and what is not
- **Verified by reading and by a run:** the furled raft never resting; the sail table equal to the bit; Covers equal over 161 places; fins' askings; native call counts; the chart's garbage; Due() before the Together test.
- **Read, not run:** every rate and early-out in the tables; scaled time behind the "once a second" looks.
- **Suspect only:** every Mono figure, all native costs, the collector's share, the number of loose things, the save's gathering time.
- **Not followed to the bottom:** AshoreAnimals.Touching, the ladder and storm ways of the sailor, FarShapes.Thing, Gathered (the save), TownWalk.Rests, PersonLaying's inside.
