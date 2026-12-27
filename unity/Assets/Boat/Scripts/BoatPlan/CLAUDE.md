# The boats' plain plans (`Boat.BoatPlan`)

What a boat is, as plain C# (R20): the design, the hull's shape and sums (`HullPlan`, `HullShape`, `HullWater` and its tuning `HullWaterParameters`, `Fin`,
`BoatWeight`), the ship's plan, the lashings, the own rafts' places, the grips, the pole held in a hand (`HeldPole`), the sail's cloth (`SailCloth`), the strained parts' warnings (`StrainSign`: the mast's creak from 0.55 of its strength, a lashed beam's bend and creak from half, and the strain sent between machines as a byte, B493, B494), the boat's
network face (`ISharedBoat`), its body (`IBody`) and the boat workbench's plan (`BoatWorkbenchPlan`, C179). It is not the boats in play (`Scripts/Boats/`, `Boat.Boats`).

- **Faces:** `ISharedBoat` (what the network sends of a boat), `IBody`; the land handles boats through its own face.
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Climate`, the one its `.asmdef` names; by its row the land plan, sky, air and far view too. Not the sea (R29): `HullWater` asks the hull's water contract,
  `IWaterSurface` and `IBreakingWater` (`Scripts/Faces/WaterFaces.cs`), which the sea answers and a test makes.
- **Shaders:** none. **Tests:** in `core/Tests.Boats/` (the boats' project: `HullWaterTests`, `HullWaterContractTests`, `ShipPlanTests`, ...).
- **Prove a change:** `picked.mjs --run` (it picks the boats' and the ship's projects; `--long` for the ship's sailing), the
  lint, `compile.mjs`, the quick scripted run's hash (the boats' sailing).
- **Gotchas:** the ship's `Beam` constant is `Breadth`; the plans are sums with no Unity object: a component only calls them.
- **The hull's meshes (`HullShape`):** `Collider` is coarse, as PhysX's convex shapes take at most 255 faces; `Look` is
  the shell open at the top (its deck is only there to close the shell for the water model) with a wall as thick as the
  wood (`Wall`) and a rim, faceted for a planked hull and smooth for a carved one, and a raft keeps its deck of
  logs; `Lid`, across the gunwales, is never drawn: it keeps the sea from showing inside the boat (`HullMask.shader`).
  Planks' texture runs along the hull every 2 m and round the girth every 1.2 m.
- **The designs (`BoatDesign`):** `MotorCanoe` is the sailing test's, not one of the game's boats; `Float`, the
  outrigger's, is solid and never fills (pressed under it holds the canoe up, lifted its weight holds it down, D9);
  `Longship` draws a metre, so it cannot cross the shallows a canoe can. `MastArm` is how high over the mast's foot the
  sail pushes (m). Why the raft slips through the water: D4.
- **The stowage (`Stowage.Of(design)`, W24):** the bays ice is stowed in: the ship's on her lower deck (3.2 x 1.6 x 1.5 m between two
  rowing places) and her main deck, an open boat's bottom, the raft's logs; a float has none. `core/Tests.Boats/IceAboardTests.cs` holds them
  clear of her masts, stores and ways, and each boat afloat with them full.
- **A voice along the deck (`DeckVoice`, #1663, `-deck-voice`, off; plain):** between two in the open
  on one boat a voice fades out at 40 m, not 26; between the crow's nest and the open decks it is also full to 2.5 m, not 1 (`Cupped`, #1711), so a call from aloft is heard at the wheel in a gale and lost in a great storm. `NetVoice` asks `Between` for each voice, twice a second. `core/Tests.Boats/DeckVoiceTests.cs` holds its numbers to `NetVoice`'s.
- **The ship's plan (`ShipPlan`)** is one class in three files: `ShipPlan.cs` her places, `ShipPlanShapes.cs` what they are told in (a box, a room, a stair, a mast),
  `ShipPlanDesign.cs` her weight, her sails' areas and the design she sails by. A static list that reads another stays in `ShipPlan.cs`: C# gives no order between files.
- **Doc:** `../Boats/CLAUDE.md`.
