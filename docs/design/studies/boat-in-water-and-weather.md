# The boat in the water and the weather: what to add

A study (2026-11-23) of how the sea and the weather should act on the boat, from
the design session's own water and boat core (`research_notes/sea-core/`, 40
tests, measured 2026-11-14) set against the game's (`Boats/HullWater`, `Bilge`,
`Sail`, `Oars` (`Rudder`), `Anchor`, `core/World/CoreBody`). The game's core is
ahead on most things: the wave bank, slamming, centre-of-pressure buoyancy
(B274), the sheet-held sail, the stone anchor, the bilge's slosh and the
oars. Five things it lacks change how a boat lives or dies in weather; each is
below with what the player would see, the rule and its numbers, its warning
sign, how to test it, and a task to build it. The world itself (islands,
weather systems, life) is another session's; this is only what they do to the
boat.

## 1. Breaking crests come aboard

**What the player sees.** In a strong sea a white crest tumbles into the canoe
from the windward side, knocks it over and fills it. The ship takes green
water through an open oar port or over the waist in a gale. Calm swell, however
big, never does: the boat rides it like a cork.

**Today.** `Bilge` takes water over a gunwale only where the gunwale is under
the sea's smooth surface, and has a door for "a wave breaking aboard"
(`Bilge.Pour`) that nothing opens. `SeaFoam` already finds the breaking crests,
but only for the look. So a small open boat lying beam-on to a gale is as safe
as in a swell, which the sea core found too: with the smooth surface only, no
boat ever took water in a gale.

**The rule.** Wherever a stretch of gunwale is near a breaking crest, on the side
the sea comes from:

| Number | Value | Meaning |
|---|---|---|
| Breaking | `(fold − J) / fold`, 0 to 1 | How hard it's breaking: J is the surface's Jacobian there, *fold* `SeaFoam.FoldAt` for the wind strength. The same number lays the foam |
| Reach | 0.4 m | A gunwale up to this far above the crest still takes its water |
| Inflow | 0.3 m³/s per metre of gunwale, times breaking, times how square that side faces the sea | The sheet of water a breaker dumps |
| Surge | 0.6 of the crest's speed, times breaking, fading as e^(−depth / 0.4 m) | The breaking water itself moves: it shoves the hull's side (through HullWater's drag, as the water's velocity) and knocks a small boat down |

The surge goes into the water's velocity that `HullWater` and `Rudder` already
use, so the knock-down comes out of the existing drag, with no new force.

**Warning sign.** The foam. Breaking is computed from the same number the foam
is drawn from, so white water you can see is exactly the water that can come
aboard (D2). In the sea core this broke about 1% of a fresh sea, 3% of a
strong one and 5% of a gale.

**Measured in the sea core** (three minutes beam-on, sail down, all but the
helm bailing):

| Boat | Fresh | Strong | Gale |
|---|---|---|---|
| Log raft | lives | lives | lives (can't fill) |
| Coracle | lives | lost at 66 s | lost at 18 s |
| Dugout canoe | lives | lost at 140 s | lost at 58 s |
| Outrigger | lives | lives, 30% full | lost at 99 s |
| Longship | lives | lives | lives |

Without the surge and the bigger inflow, nothing was lost even in a gale; with
crests made steep enough to break often (choppiness 2 to 3), boats rolled 40° in
a fresh sea from the slope alone. Steep-enough-to-float-on and
breaking-enough-to-fear came apart only once breaking had its own threshold.

**For the ship.** Her gunwale is high, so breakers matter at her **oar ports**
and her **waist** (the low middle of the main deck). An open oar port within the
reach of a breaking crest takes its water as a short stretch of gunwale does:
that is the reason to shut the lids (today automatic), and a sign to read if
they become a hand's job.

**Test.** A canoe beam-on to a strong sea fills within three minutes; head to
sea it lives; the raft never fills; the ship in a gale with her ports shut
takes under 1 m³. The table above, as a test per boat.

**Task (proposed):** "Breaking crests come aboard: the foam's water fills the
boat and knocks it down". Size M. Needs `SeaFoam.FoldAt` in the core.

## 2. The keel makes lift

**What the player sees.** The ship holds her course across the wind and slips
only a few degrees sideways; the canoe, with no real keel, crabs sideways
on a reach, and its paddler has to point it higher; the raft can't go upwind
at all. Speed matters to it: a boat moving slowly slides off sideways, so it
must keep way on to point high.

**Today.** The rudder is a foil (`Rudder`: 2π sin α, stalling past 25°). The
keel is a fin in the hull's mesh, so it only resists by pressure drag. Drag on
a fin goes as cos^f of the angle between its face and the flow: at a leeway of
5° that is almost nothing, so the hull slides until the leeway is large. A real
keel makes lift at a few degrees, growing with speed.

**The rule.** The keel (and any fin: a canoe's centreboard, a leeboard) is a foil
too, at the middle of its area, its chord along the boat:

- Lift coefficient 2π α / (1 + 2 / AR) up to the stall (15° to 20°), a flat plate
  after it (sin 2α, scaled to meet it).
- Drag 0.01 + C_L² / (π AR · 0.8) (induced drag), plus 1.2 sin² α once stalled.
- Area = `keelDepth` × `keelLength` × `length`; aspect ratio AR =
  keelDepth / (keelLength × length), with the hull's own lateral area counted
  as a low-aspect foil (the ship's whole underwater side is her keel).
- Counts only as far as it's under water.
- The rudder gets the same aspect-ratio slope and induced drag.

**In the sea core** this gave each boat's best gain to windward in a fresh
wind: the raft −0.13 m/s (it loses ground), the coracle −0.13, the dugout
+0.47 at 45°, the outrigger +1.13 at 45°, the longship +0.44 at 60° (a square
sail can't point high). The game's ship should come to "not closer than about
40°" from this rather than from a tuned limit.

**Warning sign.** The wake leaving at an angle to the hull; the helm needing a
little weather helm.

**Test.** Leeway under 8° for the ship on a close reach at 9 knots; over 20° for
the raft on any heading; the canoe in between.

**Task (proposed):** "The keel holds the boat across the wind: keels and the
rudder are foils with lift". Size S.

## 3. Rolling is damped by the water, not by a number

**What the player sees.** A boat rolls in a beam sea and settles, and a big set
of waves can roll it far, but not on and on. A heavy ship rolls slowly and
long; a canoe quickly and briefly.

**Today.** `CoreBody` (like PhysX) damps all turning by one figure,
`angularDamping` 0.05 a second, the same for a canoe and a ship and the same
for rolling and turning. HullWater's own damping comes from pressure drag,
which a round hull rolling in its own section barely feels (its faces slide
past the water).

**The rule.** Eddy damping: on each submerged face, for the part of its motion
square to the face that comes from the hull turning (v_r = (ω × r) · n), a push
of ρ A c |v_r| v_r against it, c = 0.5. It never adds drag going ahead. Then
take `angularDamping` down to near nothing so the water does the damping.

**Why it matters.** In the sea core the boats were fine until a big set came
through (the wave bank beating into sets, B158, will do the same), then rolled
from 30° to 88° in one go. With eddy damping their rolls stayed bounded until
the sea was truly too much. (The sea core's roll periods in a calm: raft 1.1 s,
coracle 0.5 s, dugout 2.4 s, longship 3.9 s.)

**Warning sign.** How far and how slowly the deck swings: a roll that doesn't
die before the next wave is the sign the boat is lying wrong to the sea.

**Test.** Heeled 15° and let go in a calm, each boat is back within 5° in 15 s;
the ship's roll period is over 6 s.

**Task (proposed):** "The water damps the roll: eddies off the hull, not a fixed
damping". Size S. Retune the kept sailing lines after (the curator's B274 way).

## 4. A sea anchor holds the bow into a storm

**What the player sees.** In a great storm with the sails down, the crew throw
a cone of sailcloth over the bow on a long line. The ship swings head to the
sea and rides it, pitching instead of rolling. Without it she falls off
beam-on and rolls her rail under.

**Today.** The stone anchor holds only where its line reaches the bed. In deep
water it holds nothing, which is when a storm comes.

**The rule.** A sea anchor (drogue) is the anchor of deep water: the same line
and hands as the stone anchor (D7: a line a hand pays out and hauls in), but a
cone that hangs 2 m down where the waves' orbits are small, and pulls
0.5 ρ C_d A |v| v against the boat's motion through that water, at the bow.

| Boat | Cone (m²) | Pull at a 1 m/s drift |
|---|---|---|
| Canoe | 0.5 | 0.3 kN |
| Longship (sea core) | 1.5 | 1.0 kN |
| Ship (143 t) | 7 (a 3 m cone) | 4.7 kN, 19 kN at 2 m/s |

C_d 1.3. The ship's gale windage on bare poles is about 0.5 × 1.225 × 17² ×
120 m² ≈ 21 kN, so a 7 m² cone holds her at a drift of about 2 m/s: right for a
storm.

**In the sea core,** oars alone could not hold a longship's bow up to a gale (it
fell off to 100° in 20 s); with the cone out it held within 25° and lived.

**Warning sign.** The roll: a crew that feels her rolling her rail down knows
to stream it. The line standing taut ahead is the sign it's holding.

**Test.** The ship in a great storm, sails down: beam-on she ships green water;
with the sea anchor out she lies within 30° of head to sea and ships under
1 m³ in three minutes.

**Task (proposed):** "A sea anchor for deep water: a cone on the anchor's line
holds the bow to the sea". Size M. It's built from sailcloth and spars, so it is
a thing to make (D18).

## 5. One table of which boat lives in which sea

**What it is.** A test that puts every boat in every sea (fresh, strong, gale,
great storm) lying beam-on, and head to sea, sails down, with what the crew can
do (bailing, the sea anchor, the ports shut), and writes the table above. It is
the boats' promise to the player: the canoe is for fair weather, the ship
lives through a storm handled well and dies in one handled badly. A change
to the water that moves a cell of the table shows at once.

**Test.** The table, with each cell held: the game's own `QuickRun` with the
sea core's `Weather` scenario.

**Task (proposed):** "Which boat lives in which sea: one table, held by a test".
Size S. Needs 1 to 4 for the cells to mean what they say.

## The table, as the game's core has it (B288, 2026-11-23)

Built in the core (B284 to B287: the eddies off the hull, the keel and rudder as foils, the breaking crests, the wind
on the hull and the sea anchor); `node tools/check/sailing.mjs table`, held cell by cell by `core/Tests/WhichSeaTests.cs`;
the kept table with its conditions in https://github.com/anweather/boatgame/tree/549c35ee/docs/backlog/pictures/B288/table.md. Three minutes lying, the sails down, the
crew bailing, the ship's ports shut; held beam-on, and head to sea by the sea anchor where the boat has one (the raft
held there). Each cell: lived, or over and when (s from laid), the largest roll, the most water in her.

| Boat, lying | a fresh sea | a strong sea | a gale's sea | a great storm's sea | 
|---|---|---|---|---|
| the raft, held beam-on | lived, rolled 20, 0 % water | lived, rolled 23, 0 % water | lived, rolled 55, 0 % water | lived, rolled 41, 0 % water | 
| the raft, held head to sea | lived, rolled 6, 0 % water | lived, rolled 15, 0 % water | lived, rolled 24, 0 % water | lived, rolled 25, 0 % water | 
| the dugout, held beam-on | lived, rolled 38, 21 % water | over at 63 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water | over at 4 s, rolled 180, 10 % water | 
| the dugout, the sea anchor out | lived, rolled 19, 3 % water | lived, rolled 29, 3 % water | lived, rolled 46, 12 % water | over at 5 s, rolled 180, 100 % water | 
| the village canoe, held beam-on | lived, rolled 24, 16 % water | lived, rolled 27, 20 % water | over at 58 s, rolled 180, 100 % water | over at 9 s, rolled 180, 100 % water | 
| the village canoe, the sea anchor out | lived, rolled 10, 4 % water | lived, rolled 21, 14 % water | lived, rolled 15, 8 % water | over at 7 s, rolled 180, 100 % water | 
| the ship, held beam-on | lived, rolled 14, 0 % water | lived, rolled 23, 0 % water | lived, rolled 35, 0 % water | lived, rolled 64, 12 % water | 
| the ship, the sea anchor out | lived, rolled 8, 0 % water | lived, rolled 14, 0 % water | lived, rolled 21, 0 % water | lived, rolled 16, 0 % water |

Beside the sea core's: the raft lives everything (it cannot fill); the bare dugout lives a fresh sea beam-on and is
lost in a strong one (there at 140 s, here over at 63 s); the village canoe with its outrigger lives a strong sea
beam-on (a fifth full; there 30%) and is lost in a gale (there at 99 s, here at 58 s); on its sea anchor the canoe
lives a gale and no boat but the ship lives a great storm. The ship lives every sea; beam-on in a great storm she rolls
to 64 degrees and takes in an eighth of what she holds, on her sea anchor she lies about 16 degrees off head to sea,
rolls to 16 and ships nothing. Where the game's numbers differ from section 1's: the sea breaks at 1.7% of a fresh
sea, 1.4% of a strong one, 1.8% of a gale and 4.9% of a great storm (the foam's own folds, `Breakers`; the sea core's
1, 3 and 5%), and how hard a crest breaks is (fold - J) / fold as section 1 has it, not the foam's own width.

## Gentler crests in a crossing's wind (B323, the user, 2026-11-25)

"Let's not make the breaking waves too hard. Let's save the harshness for the big storms." How much a breaking crest
pours in (`Breakers.InflowAt`) is now `Breakers.CrossingInflow` (0.15) of a gale's at a crossing's wind (2.5) and under,
rising to all of it at a gale; where and how often the sea breaks, and a gale and a great storm, as before. The table
again (`sailing.mjs table`, after B314's sea anchor): every outcome as it was; the water in the fresh and strong columns
eased (the dugout beam-on in a fresh sea 21% to 11%, on its sea anchor 4% to 1%; the village canoe beam-on 16% to 4% and
20% to 8%, on its sea anchor 5% to 1% and 18% to 8%); the gale and great storm columns unchanged to the last figure.

| Boat, lying | a fresh sea | a strong sea | a gale's sea | a great storm's sea |
|---|---|---|---|---|
| the raft, held beam-on | lived, rolled 20, 0 % water | lived, rolled 23, 0 % water | lived, rolled 55, 0 % water | lived, rolled 41, 0 % water |
| the raft, held head to sea | lived, rolled 6, 0 % water | lived, rolled 15, 0 % water | lived, rolled 24, 0 % water | lived, rolled 25, 0 % water |
| the dugout, held beam-on | lived, rolled 43, 11 % water | over at 63 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water | over at 4 s, rolled 180, 100 % water |
| the dugout, the sea anchor out | lived, rolled 18, 1 % water | lived, rolled 29, 3 % water | lived, rolled 48, 14 % water | over at 6 s, rolled 180, 100 % water |
| the village canoe, held beam-on | lived, rolled 23, 4 % water | lived, rolled 27, 8 % water | over at 58 s, rolled 180, 100 % water | over at 7 s, rolled 180, 100 % water |
| the village canoe, the sea anchor out | lived, rolled 11, 1 % water | lived, rolled 22, 8 % water | lived, rolled 15, 9 % water | over at 7 s, rolled 180, 100 % water |
| the ship, held beam-on | lived, rolled 16, 0 % water | lived, rolled 27, 0 % water | lived, rolled 40, 0 % water | lived, rolled 64, 17 % water |
| the ship, the sea anchor out | lived, rolled 11, 0 % water | lived, rolled 18, 0 % water | lived, rolled 20, 0 % water | lived, rolled 23, 1 % water |

## The wind on the hull always (B307, the user's answers, 2026-11-23)

The wind now pushes every boat's hull and rigging whether her sails are set or down (B287 counted it only as far as her
sails were down). Each answer is a named number, to change later:

- **The wind on her hull:** `BoatDesign.windage`, what the wind finds of her from abeam (the ship's 120 m2 as section 4
  has it, `ShipPlan.Windage`), and `BoatDesign.windageAhead`, what it finds from ahead or astern: the ship's is her beam
  over her length of it, 30 m2 (`ShipPlan.WindageAhead`); every other boat's is the same as abeam, so the raft's and the
  canoes' cells of the table above are as they were.
- **Her speeds:** by the plan's measure across 9.4 knots (the plan 9.4), broad 9.2 (8.8, +4%), running 7.8 (7.6, +2%):
  within a twentieth, the ship's sails as they were. The raft's sail was tuned again (12 to 10 m2, `BoatDesign.Raft`)
  so its first crossing (6 min 01 s, Unity's 6 min 03) and its way before the wind in the swell hold.
- **One rower:** straight into a fresh wind one player rows her at 0.5 knots (2 at 1.7, 3 at 2.6), 40 degrees off it
  0.5 (0.8, 1.8): the hull's area from ahead gave, the oars are as they were (one player rows her at 3.0 knots in a
  calm).
- **Her turn:** hard over at 6.1 knots 127 m (140 or less), by her rudder, 4 m2 (`ShipPlan.RudderArea`, 2.4 before),
  and the turn's test set at 0.5 of sail (`QuickRun.TurnSet`, 0.4 before) to start at about 6 knots with the wind on
  her hull.
- **A great storm:** its breaking crests are `Breakers.StormBreaks` (6.4) times a gale's, in how high their water reaches
  over a gunwale and how fast it comes aboard (a gale's and smaller seas as B286 left them). Left beam-on with her sails
  down and nobody bailing the ship fills and goes over at 575 s (9.6 minutes); bailed by two, turned head to sea, or on
  her sea anchor, she lives the 12 minutes. One hand bailing her moves 0.12 m3 a stroke (`ShipPlan.BailScoop`; a bucket
  0.008), what two need to keep up with what comes aboard. How fine the edge is: at 6.0 she lives the 12 minutes
  left beam-on, at 6.8 she goes over at 7.5 minutes. That was one place and moment (B326); since B338 the rule is judged
  over 24 (below).
- **Her roll period:** 5.1 s, unchanged.

`node tools/check/sailing.mjs hull`; `HullWindTests`; the table's ship rows now lie 12 minutes, the heading held exactly
(`CoreBody.holdHeading`). The kept lines that moved: https://github.com/anweather/boatgame/tree/549c35ee/docs/backlog/pictures/B307/kept-lines.txt.

## The ship in a great storm over many starts (B338, with B327's gusts, 2026-11-25)

The user's ruling (2026-11-23) is now judged over 24 places and moments fixed by the seed, not one
(`QuickRun.ShipOverStarts`, `ShipInAStormTests`, `node tools/check/sailing.mjs storm`). She is laid along the sea's
surface moving with its water, in the great storm's sea with a storm's gusts (capped at 1.4 times the wind, B327), and
left 12 minutes. Lying beam-on is held beam-on, as the table holds her: left free she falls off stern to the sea in one
to three minutes and lives (6 of 8 starts, measured on the way to the tuning, not on its numbers).

| Way, 24 starts | Before: no gusts | Before: capped gusts | After |
|---|---|---|---|
| Lying beam-on, nobody pumping | lost 9 (1.0, middle lived, 9.1 min) | lost 19 (0.2, 6.0, 11.3 min) | lost 21 (5.9, 9.4, 12.0 min) |
| Lying beam-on, two at the pumps | | lost 18 (0.2, 5.6, 10.4 min) | lost 0 |
| Held head to sea, nobody pumping | | lost 0 | lost 0 |
| Her sea anchor streamed from beam-on | | lost 2 (0.2 and 0.9 min) | lost 0 |

Before, she went over dry: a gust held at 1.4 times the wind for ten seconds on a 12 m crest rolled her past 70 degrees,
at any minute, pumps or none. The numbers that changed: a great storm's crests reach 8.5 times a gale's height over a
gunwale (6.4), pour in 8 times as fast (6.4), push with a quarter of a gale's surge (all of it), and come aboard as the
cube of how square her side faces them (as it faces them); her ballast 0.6 m lower (0); her water's weight follows all of
its run on the lower deck (0.3 of it); her sea anchor 14 m2 (7). Dry she now rides the gusts; lying beam-on she takes in
about 5 m3 a minute and goes over at 40 to 60 m3; two at the pumps keep her under 30. What her crew sees in the minutes
before (`RollWatch`, the lost starts' average): 5 minutes before, a roll of 27 degrees rms (22 the minute before) and
29 m3 in her; 2 minutes before, 32 degrees and 45 m3; 1 minute before, 33 degrees, water coming aboard 16% of the
minute and 50 m3. Head to sea she rolls 5 degrees rms with 8 m3 in her. The stiffer ship has its costs, the owner's to
weigh: one player no longer rows her into a fresh wind (-0.3 knots, 0.5 before), she runs 7% over the plan's speed
(8.2 knots against 7.6), and 100 m3 aboard puts her over in still water.

## The stiffer ship rows and runs (B339, 2026-11-26)

The owner's ruling: keep her stiffer (B338), then mend what it cost. Measured in the core.

- **Her water's run, 0.8 (`Bilge.Sloshes`, 1 on B338):** her frames and stores baffle a fifth of it. In still water 20 m3
  lists her 6.9 degrees (10.2 at 1; the kept limit 8), 60 m3 7.9 (25), 100 m3 0.6, afloat (over at 1). At 0.85 20 m3 is
  7.7 and 60 m3 18; at 0.9 8.6 and 21. The storm table at 0.8, 24 starts: left beam-on with nobody pumping she is lost in
  19 (at 1: 21), the first at 6.8 minutes (5.9), the middle start 10.1 (9.4), the last 11.7 (12.0); pumped, head to sea
  and on her sea anchor she lives all 24 (as at 1). Lower shares were not tried on the storm (2.6 hours a table here).
- **Her sails cut to 0.96 of her yards' box (`ShipPlan.SailCut`; 424 m2 to 407):** across 9.6 knots (+2%; 9.4, +0%
  before), broad 9.1 (+4%; 9.2, +4%), running 7.6 (+1%; 8.2, +8%). At 0.92: 9.4, 8.8, 7.5 (+0, +0, -2%). Her turn hard
  over is measured at a 0.342 set (0.339 made 5.1 knots): 6.1 knots, 138 m.
- **One rower into a fresh wind, not mended (-0.3 knots; 0.52 before B338):** the blades are not the cause. Deeper
  blades (0.1 to 0.3 m) bring 62 to 69% of them into the water at mid-stroke and leave her at -0.3; every blade held wet
  (98%) the same. What changed is her motion: her roll period fell from 5.1 s to 3.8 s, by the fresh sea's 4.1 s waves,
  and she pitches less (5.7 degrees at most, 7.3 before); the sea turns her off the wind, her helm hard over at 0.5
  knots with no grip (beam-on within two minutes, where she rolls 24 degrees and her ports shut 18% of the time). Damped
  in pitch the old ship falls off too; damped in roll alone the stiffer one still does. In flat water with the same wind
  both make 1.8 knots. Tried and no help: blades deeper and wider (0.3 to 0.4 m2), oars 1 m longer, ports 0.4 m higher,
  her weight 0.6 m forward or aft, a rudder of 3.2 or 4 m2, her roll damped twice or four times, her ballast lowered
  further (0.9 and 1.2 m), the rower steering by easing one side. Two rowers make -0.2 knots, three 2.5 (they hold her
  head). Rowed 5 and 10 degrees either side of the wind the old ship made 0.1 to 0.9 knots, the stiffer one -0.5 to -0.2.

## The wheel steers the oars (B343, the user's game rule, 2026-11-26)

The owner chose a game rule for the one rower into a fresh wind: "The wheel steers the oars". Measured in the core
(`node tools/check/sailing.mjs wheel`), on the stiffer ship as B339 left her.

- **The rule:** while any oar is rowed and she makes under 1.56 knots (0.8 m/s, `Oars.RudderGrips`: where her rudder hard
  over turns her as hard as one rower pulling one side and backing the other, 21,494 against 21,425 N m; at 1 knot the
  rudder gives 8,888, at 2 knots 35,553), the wheel's turn eases the oars on the side her bow turns toward: half over
  they are held, hard over backed, the other side pulls. It fades as the square of her speed over the grip speed, as the
  rudder's grip grows. It reads only the rudder's angle, so a second player at the wheel, a wheel a lone rower set before
  taking the oars and a helm all work it. An oar nobody holds is never worked: rowed on one side alone the wheel can only
  hold or back that side.
- **A rower's strength goes into the oars he works** (found needed on the way): before, each side took half a player's
  strength whatever the other side did, so a held side threw half away. Now a held side's share goes to the side that
  pulls. Without it one rower made -0.3 knots and two 1.1 under the rule; with it -0.4 to 0.3 and 1.9.
- **Straight into a fresh wind** (before, after): one rower -0.3, -0.4 by the kept line's measure (240 s, then 120 s);
  two -0.2, 1.9; three 2.5, 2.4. Held 5 minutes after the first: one rower with the helm on the wheel -0.2 knots, 80.5
  degrees rms off the wind (92 at most), after -0.2 knots, 44.5 rms (69); with a second player at the wheel -0.3, 81.2
  rms (93), after 0.3, 18.9 rms (43); two rowers -0.2, 74 rms, after 1.7, 6.7 rms (16 at most); three 2.1 to 2.3, 4.6 to
  6.6 rms, after 2.2, 4.2 to 4.4 rms. One rower steering by his own oars (the wheel amidships) -0.3, 71.5 rms before,
  -0.2, 68.1 rms after; nobody steering -0.3, 82 rms both. 40 degrees off, one rower: 0.2 before, -0.1 after.
- **Why one rower still falls off:** traced second by second, she comes head to wind and settles (from 240 s she makes
  0.7 to 1.3 knots within 5 degrees, the wheel 0 to 5 degrees over), but a run of large waves knocks her bow 40 degrees
  off at 2.3 degrees a second, where one rower's whole strength turns her 1.3 a second in a calm; the sea pushes her bow
  off the same side throughout, and hard over she spends it all turning and makes no way. Sharper helms hold her within
  14 to 16 degrees rms and make -0.1 to 0.2 knots; a steadier wheel (held only, never backed) 77 degrees rms; easing
  harder (backed from a third of the wheel's turn) 15 to 17 rms and 0 knots. No helm tried made 0.5.
- **In a calm:** one, two, three rowers 3.0, 3.8, 4.3 knots (unchanged); turned by the oars alone in 270 s within 29 m
  (unchanged); the wheel set hard over and one rower pulling every oar, before round in 501 s within 307 m (the rudder
  alone, 1.8 knots at most), after round in 270 s within 38 m (0.1 knots at most); stopped from 3 knots in 46 s and 30 m
  (unchanged).
- **Not reached:** under sail nobody rows, or she makes over the grip speed, so nothing changes; the storm table has no
  rower (`Oars.pullers` 0) and was not run again.

### For the Unity machine

- Compile, the EditMode tests and the quick scripted run (the raft and canoes have no blades and no wheel: unchanged).
- The ship's two drawn oars at her rail sweep by `Oars.port` and `Oars.starboard` (`Boat.ShowHandles`), which the rule
  sets, so the eased side is seen held still (under 0.01: no sweep) or swept backward; look at it from the deck with a
  second player turning the wheel hard over at rest, and from the joiner's view. Her 24 oars at the ports are not drawn.
- The wheel's state is already shared: the host steps the ship, its `Rudder.angle` goes to every machine in `NetBoat`'s rig
  and the sides' efforts in its hull vector, and a guest's hand on the wheel reaches the host as its `Steer`
  (`NetSailor`'s work). Nothing new to send; check with `make/net.mjs <folder> 120 local ship` that the joiner's drawn
  oars ease with the host's wheel.
- In play from the rowing place, one player: set the wheel, take the oars and row at rest; she turns toward the wheel
  within about two lengths, and the rule fades by about 1.5 knots.

## One rower into a fresh wind, traced to her ballast (B353, 2026-11-29)

The kept line `ShipOarsTests.SheTurnsAndStopsByOarsAndMakesWayIntoTheWind` (one rower straight into a fresh wind, over
0.5 knots) has failed since B338, not since f0e47020: measured by `QuickRun.ShipRowedIntoTheWind(Ship, 0)` at each
commit, unrounded, B338's parent 7b2b3d1f makes 0.505 knots and B338 (493775a0) -0.311; the tip of
`integrate/core-waiting-2026-11-29` (3e4d1109) -0.351, as the long test prints. At a fresh wind (level 2) B338's breaker
changes are clamped off (they begin past a gale) and her bilge is dry, so what changes her row is her ballast lowered
0.6 m (`ShipPlan.BallastLower`). On the tip with only that changed, and the row started at four moments of the same sea
(0, 37, 91 and 173 s after the kept start; a scratch copy, not kept):

| Ballast lowered | Knots made good | Over 0.5 |
|---|---|---|
| 0 (before B338) | 0.75, 1.04, 0.80, 0.84 | 4 of 4 |
| 0.3 m | 0.55, 0.92, 0.62, 0.79 | 4 of 4 |
| 0.4 m | 0.85 (the kept start only) | |
| 0.45 m | 0.57 (the kept start only) | |
| 0.5 m | 0.51 (the kept start only) | |
| 0.55 m | 0.82, 0.30, 0.48, 0.40 | 1 of 4 |
| 0.6 m (kept) | -0.35, 0.21, 0.20, 0.32 | 0 of 4 |

So with the wheel steering the oars (B343) one rower makes 0.2 to 0.3 knots into a fresh wind on the stiffer ship, and
the kept start is her worst of the four. The line comes back only by giving back stiffness (0.3 m keeps it at every start
tried), which the owner ruled against (B343's rule was chosen over it); the owner's to rule again. Not changed here: her
ballast, the line's limit. Not measured at 0.3 m: the storm table, the flood test and her speeds, which B338 and B339
tuned on 0.6.

## Smaller things the sea core did

- **Holes in solid parts let no water in.** A hole in an outrigger's float or a
  raft's log doesn't fill the hold.
- **One strike is one hole.** A new hole within 0.75 m of an old one enlarges it,
  so running along a reef doesn't make dozens.
- **The water in a choppy crest still moves in real orbits.** Choppiness shapes
  the surface; the water's speed stays as big as the wave's height (the game's
  `SeaWaves.Velocity` already does this).
- **A sail hand.** For a test, or a boat left to itself: eases the sheet past 15°
  of heel and moves the crew's weight to windward. Without it every boat in the
  sea core was knocked flat by a full sail from a standstill.

## What the weather does to the boat, in one place

| Weather | What it does to the boat | Its sign | Where |
|---|---|---|---|
| Wind | Drives the sail and heels it; on the hull and rigging, pushes the boat downwind | Wind lines on the water, the sail's lean | Built (`Sail`, windage) |
| Gusts | Heel suddenly | Dark ruffled patches coming over the water | Built (`Sea.WindAt`); the ruffle is the world's |
| Wind sea | Rolls and pitches it; slams the bow | The waves' size | Built |
| Breaking crests | Fill it and knock it down | Foam | 1 |
| Swell | Lifts it slowly; little harm | Long low waves, often before the wind | Built |
| Great storm | All of the above at once; sails must come down | The storm's look (the world's) | 4, 5 |
| Lightning | Strikes the tallest mast (chance, D23) | St Elmo's fire on the mastheads | D23 |

## Order (the user's choice, 2026-11-23)

3 (rolling) first: it changes every boat's numbers and the others are tuned on
it. Then 2 (the keel), then 1 (breakers), 4 (the sea anchor), and 5 (the table)
last, to hold them.
