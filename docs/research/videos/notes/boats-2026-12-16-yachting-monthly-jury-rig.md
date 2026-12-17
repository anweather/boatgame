# Boats: "Yachting Monthly's Crash Test Boat Jury Rig" (Yachting Monthly)

- **Link:** https://youtu.be/64l29uncetY
- **Channel:** Yachting Monthly (86.8k followers), the British sailing magazine; its "Crash Test Boat" series wrecks one
  old yacht on purpose (holed, dismasted, capsized) and tests what a crew can do about each harm with what is aboard.
- **Numbers:** 107,413 views, 559 likes (0.5%), 39 comments; 15:39; 2011-07-26.
- **Why this one:** the three boats notes before read buoyancy, cloth and ropes, and how a sail drives a boat; none
  reads what happens when the boat is harmed, and the audits today found our harm thin (a lashing that snaps with no
  warning, a hole that shows nothing and can't be mended). This is the one well-watched film of a crew actually
  mending a broken rig at sea with only what was aboard, from a magazine whose testers know the trade, and a channel
  no note has read. Its like rate is low because it is old (2011). Searches: "Hokulea how to sail voyaging canoe
  steering paddle", "Polynesian voyaging canoe sailing explained navigator", "Kon-Tiki raft guara centerboards
  steering", "outrigger canoe shunting proa explained", "balsa raft guara sailing experiment", "how to row as a crew
  timing explained", "jury rig dismasted mast at sea", "damage control flooding ship how crews keep afloat". Read
  first and passed over: Huckberry's "I Trained To Sail A Traditional Hawaiian Canoe With No Tech" (Y9R7vbRuUiQ,
  49.5k, 2.0% likes, 12:43, 2026), a navigator and a paddle carver; its transcript is mostly the swim and the scenery,
  and what it says of sailing is one line (below). The proa and crab-claw clips were sailors' home films with little
  said; Kon-Tiki gave only retellings; the damage-control videos were faceless narrations with a few hundred views.
- **Tags:** masts-and-damage

## What it teaches

- **A jury rig is made from what the wreck left (0:11 to 1:30).** Nothing was added after the mast went over the side:
  they recovered the bottom section of the mast (the stump), stripped every loose line off it, and planned a rig from
  what lay about the boat: odd blocks, an old halyard and an old sheet, a short length of strong cord. The plan is the
  inventory.
- **Each piece goes where its strength is needed (1:30 to 3:00).** The least stretchy, best rope goes to the shrouds,
  because at their narrow angle they carry the most load; the strongest cord, the little there is, lashes the blocks
  down as new chain plates; a forestay and a backstay are added for running downwind.
- **Spread the stays wide (3:14 to 4:15).** The boat's own chain plates are strong but set inboard; rope stretches
  more than wire, so they move the anchoring points outboard to the toe rail, spreading each over two eyes, to give the
  stays more angle on the mast. A wider base asks less tension of a weaker stay.
- **Raise it by hand (7:52 to 9:50).** A temporary lashing at the heel, stretchy on purpose so it can settle; the crew
  heaves the stump up while one hauls on the forestay and the shrouds guide it from each side; "might work, might go
  over the side again". It goes up easily, lands just off its step, and the shrouds ground down hard hold it.
- **Cut the sail where it won't tear (10:00 to 10:45).** They cut the mainsail across a foot or so below the second
  reef point, not tight to it: a nick at a loaded edge tears like a nicked sheet of paper pulled at that edge; the same
  nick pulled from the middle holds. The cut piece is hoisted square on a yard with sheets and braces.
- **What the jury rig gives (11:15 to 15:30).** About two knots, the apparent wind no closer than about 70 degrees,
  "better than 180 degrees between tacks": slow and poor to windward, but enough to claw off a lee shore, and once
  there is sea room there is time to improve it. With a scrap of the jib set behind the mast it bit harder, went "well
  over two knots" with no leeway, and "feels much more like a sailing boat". The rule at the end: get a spar up, any
  spar (the stump, the boom, a spinnaker pole, an A-frame of two), and hang some sail off it.
- **From the canoe film (Huckberry, 9:17 to 9:50):** on the Hawaiian sailing canoe the sail "is always going to bring
  us into the wind"; the steering paddle, wedged against the hull, is the only correction, and whichever side it goes
  in, she turns to. Take it out and the sail turns her up.

## Against ours

Ours (read in `unity/Assets/Boat/Scripts/Boats/`: `BoatRig.cs`, `BoatStep.cs`, `Sail.cs`, `BoatGear.cs`,
`MastLightning.cs`, `FireHarm.cs`, `Handle.cs`):

- **Ahead:** the mast breaks for a reason a crew can learn: the sail's push times the mast's arm against its strength,
  carried over 0.4 s (`BoatStep`, `MastStrain`), so too much sail in too much wind snaps it, and the cloth fitted sets
  the strength (`MastStrengthUnder`). The video's dismasting was staged; ours follows from how she was sailed.
- **Level:** a spare spar aboard steps in its place (`Grip.Spar`, "let go ... on a broken mast's step"), a hand's own
  act with no new button, as the video's crew heave their stump up by hand.
- **Behind:** the repair is all or nothing. Broken, every sail's area goes to zero (`BoatStep.BreakMast`); the spare
  spar, up to 3 m long and the same spar a lashing takes, brings back the full cloth at once (`StepMast(ClothArea)`),
  as if a new mast. With no spare aboard she can only be rowed, and a ship whose mast lightning or fire split sails on
  her others until "mended at the village" (`MastLightning`, `Sail.SplitMast`, `MendMast`). There is no smaller, weaker
  rig from the stump, an oar or a cut-down sail, slower and poor to windward, the thing the video shows a crew can
  always make.
- **Behind:** the broken rig weighs nothing and drags nothing. It is drawn leaning 70 degrees to lee
  (`BoatRig.BreakMast`, `brokenLee`) and that is all: no wreckage hanging over the side by its lines, pulling her head
  round or knocking the hull, nothing to cut away or haul back aboard, and no stump left to raise. The video's crew
  begin by recovering the stump; for us the first minute after a dismasting holds no job.
- **Not for us:** where a stay's anchoring sits, rope against wire stretch, the nick that tears a cut sail: right, but
  too fine for a game of few actions (D7), and our masts carry no modelled stays.
- **Level (the canoe film):** a sail that turns her up and a paddle that corrects is already how our canoe steers
  (she shunts, B374); nothing to file.

## Experiments

- #1286: would a jury rig, a broken mast's stump or an oar stepped and a cut-down sail set on it (a third of the area,
  no closer than about 70 degrees to the wind), give a crew with no spare spar a slow way home, where now the sail is
  gone until a spare is stepped and then whole at once?
- #1287: would a broken mast that goes over the side and hangs by its lines (dragging her head round, knocking the
  hull) give the crew a first job, haul it aboard as the stump to raise or let it go, where now it leans to lee and
  weighs nothing?
