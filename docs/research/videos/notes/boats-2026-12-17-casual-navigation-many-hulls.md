# Boats: "What's the Advantage of Two Hulls?" (Casual Navigation), with "What's the Advantage of Three Hulls?"

- **Link:** https://youtu.be/Mosf9ncd7dg
- **Channel:** Casual Navigation (634k followers), an animated explainer channel on ships and seamanship, each episode
  researched and scripted by a small team with naval architecture's own terms (the righting lever GZ, the metacentric
  height GM, the waterplane) drawn on screen.
- **Numbers:** 422,444 views, 11,057 likes (2.6%), 309 comments; 10:30; 2026-01-23.
- **Read with it (short, the same question):** "What's the Advantage of Three Hulls?" (https://youtu.be/eDBbQhUuMjU),
  the same channel: 1,539,719 views, 15,167 likes (1.0%), 588 comments; 6:39; 2026-03-13: the small-waterplane twin hull
  (SWATH) and the trimaran's outriggers (amas).
- **Why this one:** the four boats notes before read buoyancy (Acerola), cloth and ropes (DepthBuffer), how a sail drives
  a boat (KQED) and a jury rig (Yachting Monthly); none reads why a wide boat stays upright and what that costs, and the
  log raft now ends up upside down in a scripted storm where it used to ride it out. Our three boats are all "many-hull"
  answers to the same problem: a raft (all waterplane), an outrigger canoe (a slender hull and one ama) and the ship (a
  monohull). Searches: "heavy weather tactics sea anchor drogue heaving to explained", "why rafts don't capsize kon-tiki
  storm", "outrigger canoe capsize righting huli recovery", "small boat survival storm sea anchor running off", "catamaran
  capsize storm why multihull stability", "Hokulea 1978 capsize", "raft ocean crossing storm waves how raft rides",
  "breaking wave capsize small boat physics research". Read and passed over: Yachting World's "Tips for catamaran
  sailing in storms" (nMVPm9FH8ug, 254k, 0.6% likes; a designer's chat about reefing and motoring, little on why a cat
  stays up or goes over; and Yachting World is read already in a weather note). Left for later: Yachting World's Skip
  Novak on heaving to (uQTOfns6OjU, 516k, 0.7%) and on drogues (UsRxwg0yTS4, 251k); Rigging Doctor's "What to do in a
  STORM at Sea" (M-Z5kE87GwA, 28k, 5.4%, 14 min); the outrigger huli tutorials (YIxyCwuARGY, 91k) for righting a canoe.
  Raft voyages (Kon-Tiki, Hokule'a's 1978 capsize) gave only retellings and podcasts. It is an explainer about ferries and
  warships, not small craft, but the stability it draws is the same for a raft and a canoe, and it names each sum.
- **Tags:** floating, stability, water-aboard

## What it teaches

- **Slender hulls are fast, wide ones stable (two hulls, 1:14 to 2:30).** A long, thin hull makes small waves and goes
  fast; past the hull speed, tied to the waterline's length, it climbs its own bow wave and the drag soars. Too thin and it
  is tippy and has no room. Two slender hulls held apart get the speed of the thin ones and the steadiness of a wide one.
- **The righting lever (two hulls, 2:59 to 3:50).** When a wave tips her, the middle of the water she pushes aside (the
  centre of buoyancy) slides toward her low side. The sideways gap between it and her weight's middle is the righting
  lever (GZ); the lever times her weight turns her upright. Hulls far apart move that middle far, so the lever is long
  from the first degrees: a catamaran is stiff and does not lean far.
- **Stiff in roll, lively in pitch (two hulls, 3:54 to 4:13).** The long, fine hulls have little buoyancy to spare forward,
  so she pitches more in a head sea.
- **Shallow for her weight (two hulls, 4:13 to 4:55).** Spread over two hulls, the same weight sits higher in the water.
- **Wet-deck slamming (two hulls, 5:03 to 5:28).** Waves bang into the deck between the hulls: loud, jarring, felt by
  everyone; designers raise that deck and shape the hulls, but cannot end it.
- **The twist between the hulls (two hulls, 5:28 to 6:30).** Waves don't meet both hulls the same way: one can be on a
  crest while the other is in a trough, and the whole craft twists. The twisting load is the wave's push times the
  distance between the hulls, so the wide stance that makes her stiff is a long lever against her joining structure, which
  must be the strongest part of her ("a huge torsion box"), 15 to 20% more structure than a monohull.
- **Light and wide is skittish (two hulls, 6:36 to 7:03).** With less hull in the water and less weight she is pushed
  about more by wind and waves when turning; a deep, heavy monohull is steadier offshore.
- **The waterplane is what waves grip (three hulls, 0:14 to 1:50).** Waves push on whatever sits at the surface; a wide
  waterplane means more wave action. The small-waterplane twin hull puts its buoyancy in two submarine-like hulls deep
  down and joins them to the deck by thin struts: in rough seas it barely moves, but a few tonnes more sink it visibly
  (no reserve buoyancy), and it is slow.
- **The ama's work (three hulls, 2:42 to 4:30).** The middle hull carries 90 to 95% of her weight; the outriggers (amas)
  barely touch the water upright. As she heels the lee ama is pressed under and pushes up far out, a long lever; the
  weather ama lifts, its weight off that side. The middle hull is near the roll's axis and does little for it. So the amas
  sit far out and needn't be big. The short gap between hulls makes the cross deck lighter than a catamaran's.

## Against ours

Read: `unity/Assets/Boat/Scripts/Boats/CLAUDE.md`, `BoatPlan/HullWater.cs`, `BoatPlan/BoatDesign.cs` (the raft),
`Boats/BoatAfloat.cs` (her weight's middle), `Boats/Bilge.cs`, `Boats/BoatLashing.cs` and `Beam.cs`, the core's
`core/World/CoreBoat.cs` (its `Strain`), `core/Tests.Boats/RaftTests.cs` and `OutriggerTests.cs`, and #1327.

- **Level: the righting lever comes out of the shape.** `HullWater` (Kerner's per-triangle model) pushes on every wet
  piece of the hull by the sea's height over it, at the piece's centre of pressure (B274), so the water's middle slides to
  the low side as she heels and the lever is her shape's own, as the video draws it. The village canoe with her outrigger
  comes back from 60 degrees either way, where the bare dugout goes over at 70 (`OutriggerTests`).
- **Level: the ama pressed under or lifted clear.** The outrigger's float is a second `HullWater` pushing the one body 2 m
  out (`LashPlan.OutriggerAt`, `CoreBoat.Outrigger()`); pressed under it pushes up far out, lifted it hangs its weight
  there, the trimaran's two effects with one float.
- **Level: the wide waterplane follows the waves.** The raft, 4 m by 2.4 m and 0.4 m deep, is nearly all waterplane; read
  at each corner by the sea's height, she lies on each wave's slope as the three-hull video says a wide waterplane must.
  The pressure is the still-water kind at the sea's local height (no fading of a wave's pressure with depth), which for a
  hull 0.4 m deep is no loss.
- **Level: hull speed and slamming.** `HullWater.WaveDrag` climbs steeply near a Froude number of 0.4, and a face going
  under fast is slammed (`slamAt`, `slamPower`).
- **Ahead of the video: what overwhelms a wide boat.** The video stops at "stiff"; ours carries on to breaking crests that
  surge against the weather side and pour aboard (B286, `Breakers`, the ship tuned beam-on in a great storm, B338). And
  the raft, being awash, holds no water at all (`Bilge`: `Hold` 0 for an `awash` design): seas wash through her as through
  a real log raft's gaps.
- **Behind: the raft's righting lever is never measured, and nothing says where she stops coming back.** The raft's tests
  check only that she floats level (`RaftTests`); her weight's middle sits at half her depth (`BoatAfloat`:
  `-depth + centreOfMassHeight`, 0.2 of 0.4 m), so her box is as stable upside down as upright: once past where her lever
  vanishes she stays over, as a real raft or catamaran does. Whether her 2.4 m beam is simply too narrow for the storm's
  crests (the boat's side of the scripted capsize, beside #1327's sea side) is unmeasured. Filed #1329.
- **Behind: the twist between hull and float loads nothing.** `BoatLashing.Strain` (and the core's `CoreBoat.Strain`)
  takes the float's held force along the craft's up, times its span, and shares it equally among its booms; the float's
  own pitching moment is never counted, so a float lifted at its bow and dropped at its stern, the video's crest-and-trough
  twist, loads neither boom. The booms creak and flex before they snap (`Beam`), so where their strain comes from decides
  which headings a crew learns to fear. Filed #1330.
- **Behind, not filed: a raft's logs working against each other.** The raft is one rigid body; her cross beams' lashings
  (`RaftCrossBeams`, drawn) take no load. A real raft's logs twist against each other in a cross sea and chafe their
  lashings; worth a thought only if #1330 shows the twist matters.
- **Not for us:** the small-waterplane twin hull, locks and canals, building cost, twin engines turning on the spot, and the
  catamaran's pitching against the monohull's (our raft and canoe are too short for it to read).

## Experiments

- #1329: where does the log raft stop coming back (her righting lever from upright to upside down), is she as steady upside
  down once over, and how high a breaking crest beam-on puts her over, so would a wider raft or the crew's weight on the
  high side ride out the scripted storm? (outside, M)
- #1330: would the outrigger's two booms each taking their share of the float's twist make a quartering sea the heading
  that strains them most, where now a twist loads neither boom? (outside, S)
