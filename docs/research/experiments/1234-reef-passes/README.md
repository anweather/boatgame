# #1234: a pass in the reef off each stream's mouth

**The question:** would the gaps in a reef read as real, and could a crew learn to find a way in by them, if each
stream's mouth had a break in the reef opposite it (fresh, silty water keeps coral from growing there, so a valley on
the shore marks a pass in the reef)? Today the home island's two shallow breaks lie on seeded bearings with no regard
to its three streams, and a made island's one reef gap lies off its first beach wherever its river comes out.

**Verdict: take it, and Unity must tell how well it reads.** The rule holds in plain code with nothing given up, and today it
plainly does not hold. Today the home's shallow breaks stand a median 15 degrees round the island from the nearest stream's
reef (up to 54 degrees: 170 to 580 m of reef away), and only 6 of 40 across 20 seeds are within 3 degrees by chance. A made
island's one gap is a median 65 degrees round from its river's mouth. With the switch on, every break on the home stands
off a valley's mouth on every seed. The passes are about as wide as today's breaks (13 and 18 m deeper than 0.9 m)
and 1.15 m deep at the middle, where the reef there today is 0.23 and 0.42 m under. On made islands, 22 of 28 rivers
get a second gap in their reef off their mouth. Through those gaps a boat comes in to a landing on 12 (today 2), the
landable shore grows (the landings' arcs summed 2,325 to 2,382 degrees), and no island loses its last landing. It costs
nothing measurable to make.

Two things a curator should weigh. First, the home's reef is now the same on every seed: its streams are the shaped
home's on every seed, so the passes are too, where today each seed moves its breaks. Second, the falls' stream gets no
pass: its reef is only 46 m off its mouth, inside its own delta's reach (90 m), and the delta's sand already stands
over the reef there (0.06 to 0.48 m above the sea), today and with the switch. That is the real thing too (a delta built
out over the reef), so the home keeps two passes, as the issue guessed: the two lee streams, not the weather side's falls.

Whether a crew 1 km out can point at the pass before it sees the gap in the breakers is for Unity and players: the
valley's cleft from the deck, the colour of the water, the breakers drawn on the reef with and without the gap.

## What was built

Behind a switch, `-reef-passes`, off by default (`unity/Assets/Boat/Scripts/World/ReefPasses.cs`, a row in
`CommandLine.cs`'s table, owner `world`, issue #1234). Off, nothing changes: no number is read differently and the
home's breaks stay on the seed's bearings (`ReefPassesTests.OffTheHomesBreaksStayOnTheSeedsBearings`).

- **The grown home** (`LandPlan/GrownHome.cs`): once the streams are laid, each stream's mouth is followed out along its
  own way to the sea (`ReefOff`: `stream.outward`, 2 m a step, up to 900 m) to where it first meets the reef's crest
  (`ReefLine`, the new and the old reef joined as `Grown` joins them). A mouth that runs onto land again first, or meets
  the reef where the old island's reef has its say (within `OldFade`, 60 m, of the old reef winning), gets no pass. A pass
  within `ReefSeen` and `PassApart` (240 m) of the village's deep gap gets none, so that gap and its kept lane are untouched.
  A pass inside the stream's own delta's reach (`DeltaReach`, 90 m) gets none either. Each pass left is a shallow break at
  that point's bearing round the island's middle (`BearingRound`, the bearing `Grown` already used, now one method). The
  breaks keep their old shape (`BreakWidth`, 1.15 m deep at the middle); only where they stand changes. `Breaks`
  says where they are.
- **A made island** (`IslandMaker/IslandShape.cs`, `IslandMaker.cs`): once its river is laid and the island fits, the
  river's last stretch (`PassBack` points) is followed out to its reef ring (`ReefOffMouth`: `OwnReefAt` over 0, up to
  400 m). Where it meets the ring, at least `GapWidth` and `PassApart` (88 m) from the reef's first gap and not on the
  city's grown land, the reef gets a second gap of the first's width there (`riverPass`, a bearing; NaN off). The island is
  checked again (`IslandCheck.Fit`) and the pass is dropped if it fails; none failed. `TakeWorks` carries it to a grown
  island and `Shape` clears it with the rest. The river itself is laid before the pass and is the same with or without it.
- The silt tint on the lagoon floor is not built: it is a look for Unity's land shader, and the numbers here don't need it.
- `core/Experiments/E1234`: the numbers and the pictures (`dotnet run --project core/Experiments/E1234 -c Release --
  docs/research/experiments/1234-reef-passes 40`, about 3 minutes).
- `core/Tests.Landplan/ReefPassesTests.cs` (long): off the breaks stay the seed's; on, each break stands off a stream's
  mouth past its delta with the reef there over 1 m deep (under 0.5 m today); a made island's river gets its gap off its
  mouth, the reef open there, and the island loses no landable shore.

## What was measured

All in `run.txt`.

**The home island, seeds 1 to 20.** Its three streams are the shaped home's on every seed:

| stream | its mouth | the reef across the lagoon | from the village's gap | pass |
|---|---|---|---|---|
| 1 (weather side, the falls) | 141 degrees | 46 m out, inside its delta, which stands over the reef | 609 m | none |
| 2 (lee) | 311 degrees | 236 m out, at 298 degrees | 1,419 m | yes |
| 3 (lee) | 333 degrees | 408 m out, at 356 degrees | 1,866 m | yes |

| | breaks | angle to the nearest stream's reef point | within 3 degrees | the reef off stream 2 | off stream 3 |
|---|---|---|---|---|---|
| today | 2 a seed, on the seed's bearings | median 15 degrees, 0 to 54 | 6 of 40 | 0.23 m under, 5 to 20 m of it deeper than 0.9 m (by seed) | 0.42 m under, none deeper than 0.9 m |
| `-reef-passes` | 2, at 298 and 356 degrees on every seed | 0 | 40 of 40 | 1.15 m under, 18 m deeper than 0.9 m | 1.15 m under, 13 m deeper than 0.9 m |

Making the grown home costs about 0.8 s a seed either way. The first seed's number in `run.txt` moves with the program's
warm-up, not the switch.

**Made islands, worlds 1 to 5.** Of 822 islands with a reef, the 28 taken (up to 8 a world, in a seeded order) are those
whose recipe wants a river (wetness 0.7 or more, peak 45 m or more) and that were given one, settled with no great site:

- today the reef's one gap is a median 65 degrees round the shore from the river's mouth (289 m), within 20 degrees on 6 of 28;
- the mouth faces the reef across the lagoon on 22 of 28 (4 lie by the gap already, 1 runs onto land again past a point, 1
  looks out where the ring has no reef); all 22 get a pass and none is refused by the island's check;
- a ray from the open sea on the pass's bearing comes in to a landing (IslandCheck's own test) on 12 of 22, against 2
  today. On the others the pass opens the reef but the shore behind it is no beach (the river's mouth among cliffs or
  too steep);
- landings 220 to 218 in number but the shore a boat can land on grows (arcs summed 2,325 to 2,382 degrees): a pass can
  join two landings into one. Four islands gain a landing and four count one fewer (none drops to no landing);
- fitting and settling an island costs the same (745 and 720 ms).

## The pictures

- `home-today.png`, `home-passes.png`: the home on seed 1, 4 m to a pixel, north up. Streams blue, their mouths red,
  the shallow breaks yellow (just outside the reef), the village's gap's lane end white. Today the breaks lie at 194 and
  254 degrees, off no valley; with the switch they lie off the two lee streams.
- `home-pass-1-*.png`, `home-pass-2-*.png`: 320 m round each pass at 0.5 m, today and with the switch: the reef's crest
  (salmon) cut through where the stream's water comes out across the lagoon.
- `made-1-*.png` to `made-3-*.png`: three made islands that get a pass, today and with it, the river's mouth red: world 1
  squares (1, 0), (5, 0) and (5, 2).

## What waits for Unity and for players

- The view from the boat 600 m and 1 km off the reef, with and without, beside aerial photos of Moorea's and Rarotonga's
  passes: does the valley's cleft read from the deck, and does the gap show in the breakers (`SurfHeard`, the surf's
  foam) as a gap?
- The play: from 1 km out, can a player who knows the rule point at the pass before seeing the gap in the breakers?
- The silt fan on the lagoon floor off each mouth (lighter and browner), if the valley alone does not carry it.
- The home's passes the same on every seed: is that a loss? If so, the shaped home's streams would have to move with the seed.

## What the real task would be (take it)

Turn `-reef-passes` on by default and drop the switch. The home's kept seeds and golden views move (its reef changes), so
the golden views of the home's reef are taken again. The made islands' cache fingerprint changes on its own.

## Files a Unity builder must compile

`unity/Assets/Boat/Scripts/World/ReefPasses.cs` (new, with its `.meta`), `World/CommandLine.cs`,
`LandPlan/GrownHome.cs`, `IslandMaker/IslandShape.cs`, `IslandMaker/IslandMaker.cs`. The switch sits in `Boat.World`
because `Boat.IslandMaker` and `Boat.LandPlan` both reference that assembly and the island maker does not reference the land plan.
