# Playing together and the voices

Code in `Assets/Boat/Scripts/Net/`. Ported from the 5e game (D1,
`docs/design/adr/0001-unity-infrastructure-from-the-5e-game.md`): Netcode for
GameObjects, one player hosting.

## As a module (R25)

- **Is:** `Boat.Net` (R23): the session, the networked world, sailor and boat, the voices and their meter
  (`VoiceMeter`, which makes a crew mate's voice louder as it plays: the game's, not a measurer). Sealed: only the
  two-player runs (`Runs/`, `Boat.NetRuns`), the measurers, the Editor and its tests may name it
  (`tools/work/rules/assemblies.mjs`); the game never does. Not the tests it runs (`Runs/`) nor the measurers.
- **Faces:** it fills the game's: the session (`Faces/Peers.cs`: `Peers.Net` by `NetPeers`, `Peers.Session` by
  `NetSession`), the shared world (`Shared`, `NetWorld`), another machine's player (`IMate`, worn by `NetSailor`,
  in `Crews.Shared`) and a boat's (`ISharedBoat`, `NetBoat`). The map is turned here (R23): the network uses the
  menu (`PauseMenu` for the save test), never the other way. A two-player run registers itself by its flag
  (`NetSession.RunWhenAsked`). **May reference:** every game assembly up to `Boat.Menu`; Netcode, Transport, the
  Services (Core, Authentication, Multiplayer), Vivox, Collections and the Input System (push to talk): no other
  assembly lists Netcode but the runs.
- **Shaders:** none. **Tests:** its Unity tests in `Tests/`, `Boat.Net.Tests`: `VoiceTests`; its core tests in
  `core/Tests.Net/` (`NetVersionTests`, `HostClockFollowTests`, `NetWordsTests`: the Play together page's words, `NetWords`; `JoinWaitTests`). **Scene parts:** `Editor/NetPart.cs` and `Editor/NetBoatsPart.cs`, the
  Editor's (they name Netcode, which `Boat.Parts` does not list).
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`, `node tools/make/build.mjs`,
  then two players (`make/net.mjs <folder> 60 local breeze`, `ashore`, `ship`) and the modes the change touches.
- **Gotchas:** the analyzers check it: real time only through `GameClock` (`RealSeconds`, `RealFrameTime`). The
  two-player film (`-net-film`) is the frame meter's now (`Measure/FrameMeter`).

## What is where

- **The network's port** (B171, `../Faces/Shared.cs`, the faces' module): `Shared.Keeper` (alone, or the host: the
  one who decides), `Shared.Me` (this player's number, 0 alone), `Shared.Joined`, `Shared.Together`, `Shared.Crew`
  (in a session and not the host; together and crew only once joined, `SharedRoles`, #1385: a machine still "Joining...",
  its client listening for up to a minute before the shared world is spawned here, plays as alone and sends nothing), and `Shared.Send`, the sends the land makes (take, drop, lay, hang, stand, fit,
  pull, gather, haul, tow, scoop, shelve, stamp, washed up, the mast's take, drop and step, the bell, the switches,
  the deeds, a charm's cast (`Charm(kind, ...)`: a meteor and where it landed, a rogue wave): `../Meteor/CLAUDE.md`). Two adapters of `ISharedWorld`: `Alone` (the keeper, sends nothing) and `NetWorld`, which sets itself
  as the port in `Awake`. A boat's own port is `ISharedBoat` (`BoatSharing.Shared`: spawned, its id, asking a mooring and
  the peg, a jump), which `NetBoat` is; a sail or boat named over the network is named by that id
  (`ISharedBoat.Id`, Netcode's object id). The networked sailors are `Crews.Shared` (`IShared`: whose, eyes, look,
  feet, in the water, the deck they stand on). So the land and the boats name no type of this folder.
- **Every boat** (`Every<Boat>.All`, `../World/Every.cs`): each boat joins in `OnEnable` and leaves in `OnDisable`;
  ordered by instance id, and a change makes a new list, so a list held is a snapshot and a loop over it never
  breaks. It replaces the scene searches for boats (`FindObjectsByType<Boat>`) everywhere but `NetReport` (kept
  clear of R03).
- `NetSession`: host or join, by address or by a Relay join code; the debug
  panel's buttons, and command-line flags for tests.
- `NetReport`: the line a second each machine writes of what it sees (`-net-report`, written by `NetReportWhenDrawn` after every other `LateUpdate`), a method a part of it, which
  `tools/lib/reports.mjs` reads: change the two together.
- **A slow joiner is waited for** (B505, `JoinWait.cs`, plain, `core/Tests.Net/JoinWaitTests.cs`): `NetSession.Prepare`
  sets the approval's wait (`ClientConnectionBufferTimeout`, 90 s; the scene's 10 s dropped a joiner growing the home
  island near a great city for 27 s, "ClosedByRemote") and the transport's silence (`DisconnectTimeoutMS`, 60 s; 30 s left 3 to spare).
- **A crew member's clock follows the host's** (`HostClockFollow`, plain, `core/Tests.Net/HostClockFollowTests.cs`; B386):
  from the host's last anchor (`hostClock`), run on by the network's time no more than `MostAhead` (0.2 s) past the last
  network moment the host was heard at (`hostHeard`, sent every tick), and never stepped back by a small amount. The
  host's clock is Unity's game time, which drops what a frame takes past 0.1 s (the Maximum Allowed Timestep), so a
  host's hitch of half a second left its clock half a second behind the network's; before B386 the crew member ran on
  meanwhile with the raft held at its last place, up to 1.5 m (2.11 m in one X28 run) off the host's at the same shared
  moment, and was then set back by the next anchor.
- **One world for two friends** (`NetVersion`, `../World/SameWorld.cs`): a joiner sends its version and, when it has any, the switches that make its world;
  the host refuses another version first, then another world, with one sentence saying what differs, how to start the same, and (after a mark the menu cuts off)
  the switches themselves. The Play together page then has "Start again like your friend's" (`IPlayTogether.StartsLike`, `PauseMenu.StartLike`): the game saves, starts again with the
  host's world and its own picture (`-nothing-new` and the host's parts by name, D66), and joins by the same code. **Why a running game cannot take the host's:** the home island is begun before the scene is there
  and the switches are read once, as each class wakes. Only the names in `SameWorld.Same` are ever taken from a host. The refusal must stay under Netcode's 1,296 bytes, two a letter
  (`SameWorld.MostSaid`). The host's made islands and pace need no refusal: they are followed. A reason Netcode writes itself (`[Disconnect Event]...`) is never shown.
- `NetWorld`: the host's clock, hurried time and hand-set wind, for everyone;
  also the starting wind, the gust's moment and place and the new mast
  (`../Land/CLAUDE.md`), loose things (`LooseShared`, the pulls list and their RPCs)
  and the loom (`loomSince`, `loomWoven`, `FitRpc`; `../Land/CLAUDE.md`); the chafed sheets (B512: `LineChafedRpc`, the
  keeper's record of a worn sheet to the others, `KnotLineRpc`, a crew member's knot to the keeper; `../Play/ChafedSheets.cs`).
- **A wave master for each domain** (D19 as amended 2026-12-16, B228, B491; `Domains.cs`, plain,
  `core/Tests.Net/DomainsTests.cs`; `NetDomains.cs` on the host, every second): players within `ShareWithin` (2 km)
  of each other share a domain, and part only past `PartBeyond` (2.5 km), so two at the edge don't flicker; a domain's
  master is the host if the host is in it, else its lowest player number. Each boat is run by her crew's master
  (lashed boats by their root's); a crewless boat by the nearest player's master within reach, and one far from
  everyone sleeps where she lies (kinematic, `NetBoat.Sleep`). `NET DOMAINS` and `NET BOAT ... is run here now` say
  each change. The handover is eased (B229, `HandoverEase.cs`, plain,
  `core/Tests.Net/HandoverEaseTests.cs`): the new runner takes her from where its copy showed her in the last frame, moved on by
  the going her old runner last kept (`BoatKeepings.going`), her smoothing (the rigidbody's interpolation) off until her
  first physics step (`NetBoat.TakeOver`; before, the smoothing drew her a frame at the copy's stale place, then jumped her
  0.08 to 0.15 m); the machine that gave her up shows her going on as she went while its copy's stream, which
  comes in from behind her, catches up, the gap taken up into an offset that dies away over `Settle` (0.6 s), so no frame
  moves her more than a few centimetres past her going (`NetBoat.GiveUp`, `LateUpdate`). Before, that machine saw her
  stall and step back by 0.08 to 0.14 m a frame for about 0.75 s. The sea is one sum of the seed and the shared clock on
  every machine, so two masters' seas differ only by what each takes for the sea's strength near its own eye (about 8 cm
  under her as they met in the `meet` run); nothing of it is eased. A load takes every boat back to the host
  (`IPeers.TakeBoatsBack`) and keeps them its own until it is done (`LetBoatsGo`; `DomainSteps`, #1573).
- `NetBoat`: the machine that runs a boat (her owner) feels the water for her; the others get a moved copy and its
  sail, rudder, oars and water; also its spare and its cloth. Asks go to the owner (`SendTo.Owner`): a mooring, a
  jump, the spare, a broken mast, a meteor's blow. What the land keeps (a raft's booking, her post, the canoe's save)
  stays the keeper's, `Shared.Keeper`, whoever runs her.
- `NetSailor`: each machine runs its own player and tells the others where it
  is **on its boat's deck**, not in the world, and each footprint it lays (B94); elsewhere it is a body to see
  and, on the host, one of the boat's crew, joined or left the moment its boat, place or hold arrives from the
  network (`NetSailor.Muster`, B180: in the Update after, a boat's FixedUpdate could weigh a crew mate who had
  stepped ashore at its world place taken as on the deck, and the raft went NaN). `NetSailor.PullAboard`: a crew
  mate pulls one aboard.
- `NetVoice`: voices, ported from crew-build. One Vivox channel a session,
  each voice played from its speaker's head by Unity's own 3D sound; a speaker
  holding the horn carries several times as far; online sessions only.
- **A voice carries by distance alone** (B64): nothing turns the weather
  down. `NetVoice.Near` (1 m, full: arm's length) and `Far` (26 m, gone),
  3 dB fainter each time the distance doubles (`Steep` 0.5) and fading out over its last 40% (`Voices.Fall`'s
  shape, `Voices.Curve`); every voice is made `LoudDb` (12 dB) louder as it
  arrives (`VoiceMeter`, on the tap), so at arm's length it is over a great
  storm and by 8 m under it. The horn (`HornNear` 12 m, `HornFar` 260 m,
  its curve as before) carries it several times as far. With `-deck-voice` (#1668, off) a voice between two in the open
  on one boat fades out at 40 m (`DeckVoice.Between`, from the two `NetSailor`s' boat and place). The settings for
  the curve are those numbers, `Steep` and `LoudDb`; `tools/measure/sound/sound.mjs voice`
  prints what they give (`../Sound/CLAUDE.md`).
- **The microphone:** `NetSession.Mic` and `ToggleMute` (`IPlayTogether`), muted before the session too; `../Menu/MicShell` is its sign.
- **What a player wears** (colour, face) is `IShared.Look`, given by the host by who they are (`../BoatPlan/CrewLooks`, kept with the host's settings), never the client number.
- **`Shared.TellPlace`:** what a place is like, to a host who is not there: `../City/Game/CLAUDE.md`, "Whoever is there looks".
- `VoiceMeter` (its own file): on each voice's tap: who, speaking, the
  horn, the level arriving (before `LoudDb`), for `make/net.mjs online`.
- The project is linked to Unity Cloud, with Relay and Vivox on.
- Netcode's rigidbody holds a body kinematic until spawned (`BoatAfloat.SetUpBody`).

- **What a build was made from** is said after the number (`NetVersion.KeptIn`, a file `Editor/BuiltFromKept` writes into the build from git's names for the scripts and kept files): another copy of the same version has other land and is refused in words. The Editor says nothing and is let in.
- **The network's own number** (`NetNumber.Speaks`): sent and compared beside the version, since two builds of one version can say different things. A changed RPC,
  `NetworkVariable` or `NetworkList` fails `NetVersionTests` until the number is raised. Leave Netcode's `ProtocolVersion` alone: it refuses before a word can be said.
- **When the line breaks one is player 0, which was the host:** whoever keeps things by a player's number calls its `Becomes(was, now)` as `Shared.Me` changes (`WingKeeping`, `RopeKeeping`, `ChairKeeping`).

## Two players, checked: `tools/make/net.mjs`

`node tools/make/net.mjs <folder> [seconds] [local | online] [mode]` runs two
copies of the build on this machine (build first, `node tools/make/build.mjs`), one
hosting and one joining (the joiner takes the tiller), and prints whether they
agree: at each moment of the joiner's report against the host's at the same clock, every boat both name within 2 m of
the way the host had it within 0.25 s either side, its heading within 10 degrees of the host's in that span (not judged
while the host's copy turns over, its roll changing by more than 45 degrees between two reports), and its rudder within
10 of the host's (the host's between its two reports); since B502 a boat's copy, moved by a NetworkTransform, is shown
0.1 to 0.28 s late as a player's is, which in a great storm's sea stood 4.2 m and 21.5 degrees off at the same moment
and within centimetres at its lag (`reports.boatBeside`); every
player within 2 m of the way the host had it between those two reports (a boarding or a deed's put is a step, not a
slide), the hour within 0.05 h of the host's span (the gong moves the day on at one shared moment, B276) (`reports.agree`, T55; a moment across a skip or a raft's jump left out, a player within 2 s (`JumpSettles`) of a jump either copy shows, and the joiner's reports while its shared clock is held and for 2 s after it runs on, counted in the line (T161), and
since B502 those within 1 s after the joiner's own game stopped over 1.5 s (its copies not yet caught up) and those across a
leap of either copy's world clock (a run's `MoveWorldTo`, the joiner reporting once before it hears of it), each counted; a report the joiner wrote twice is read once (B423));
one over fails the run (exit 1), as does any printed line saying FAIL (`reports.failing`, B386: a pennant's FAIL
once exited 0), as does an exception of ours in either copy's log (`reports.events`, by the errors guard's `exceptions`; #1370). A mode it does not know stops it before any game starts, naming the modes (#1371: a mistyped one once ran the tiller test and passed). Each mode's own step is judged too ("Each mode's verdict", below). Before T55 it passed whenever both wrote a report. Each copy writes its report every real second and, while the game is hurried, at every half second of the shared clock (B350; unhurried, a joiner's first frame after taking the host's clock would report its players not yet placed); since T160 a report names another machine's player only once it is placed (`NetSailor.Placed`: before its first `LateUpdate` its eyes stood at the world's middle, and the joiner's first report had the host 14 to 25 m from where the host was, failing `net.mjs` in its first seconds): hurried at 6 to 7 times, a report a real second left the host's rows 6 to 7 game seconds apart, and the raft rolling and yawing in a swell between two of them, taken as a straight line, stood 2.25 m and 11.4 degrees off the joiner's, though the two copies at the same moment were within 1.23 m. It passes `-aboard` for the modes that begin aboard, gives each copy a save folder and settings of its
own (T73, never the player's), and takes the graphics lock. `stopGames`
stops only this clone's build, by its path, never another clone's.

- `--raft-log` (B386, #1772): each copy also writes the raft's place in every frame with a network tick, as drawn and as she
  stood before that frame moved her, with the frame, how long it took, the shared clock and
  how long since the host was heard (`Runs/NetRaftLog`, `-net-raft-log <file>`, off unless asked), into `host-raft.txt`
  and `client-raft.txt`; `reports.raftDrawn` prints the most the two were apart by each.
- **A place is read once its frame is drawn** (#1772): a boat run elsewhere is moved after `Update` (Netcode's
  `PreLateUpdate`), a player in `NetSailor.LateUpdate`. Read in `Update` beside `GameClock.Now` it is the last frame's place with this
  frame's clock: after a stop of 1 s the raft under sail read 4 m off, though drawn within 0.1 m. A new row that sets a place
  beside the clock is written in a late `LateUpdate`; the report is (`NetReportWhenDrawn`), and says how long its frame took (`took=`).
- `make/net.mjs <folder> 60`: the everyday check: two players and a rudder at 35
  degrees.
- `build` (90): the two build the raft together by script
  (`Net/Runs/NetBuildTest`: each carries a part to the frame, one is dropped and
  taken again, both reach for one part at the same moment, the host lays the
  rest). Prints whether they agreed on every part, how far apart they had a
  part lying still, how near a carried part was to its carrier, that both made
  the raft in one place, and who won the race on each machine; the loser saves
  a picture of the winner carrying (`watching-the-other-carry.png` in its film
  folder).
- `breeze` (170), `gust` (120), `washup` (220), `glass` (130): `../Land/CLAUDE.md`.
- `save` (50): `../Play/CLAUDE.md`.
- `flax` (90), `sail` (100): `../Land/CLAUDE.md`.
- `warp` (60, `online`): both begin wrecked on the starting island, as a
  played game does, and the host skips ahead to the village and hurries time
  on (the joiner should come with it and keep its hour).
- `online` alone (60): two players meeting through Relay by a join code, and the voices
  tried (a recording played into the host's, the joiner's level heard).
- `jump` (70): the host lays the raft alongside the dock's head and ties it;
  the joiner jumps onto the dock and back (`Net/Runs/NetJumpTest`). Prints where the
  joiner came down each time and how often, at the same moments of the shared
  clock, the host had it where it was (raft, ashore, water), and how far apart.
- `torch` (120): the host moves the hour on to the night; the joiner takes the
  dock's lit torch, carries it aboard, lets it go over the side, takes a spare,
  lights it at the fire and stands it in the ground; the host saves, puts it
  out and moves it, and loads (`Net/Runs/NetTorchTest`). Prints what each did, the
  torches lit and put out, and how often at the same moments of the shared
  clock both machines had every torch in the same state, place and flame.
- `rest` (90): both aboard the raft at sea; the joiner, then the host, sits on its side's edge, lies back,
  sits up and walks in (`Net/Runs/NetRestTest`). Prints, by the shared clock, how often both machines had each
  player in the same pose and edge and how far apart its eyes' height was; each saves a picture of the other
  sitting and lying in its film folder (`host-sees-the-joiner-*.png`, `joiner-sees-the-host-*.png`).
- `hurry` (90): both aboard the raft, laid `NetHurryTest.Out` (9 km, C72: the open sea, eight times; 600 m before) off the village's dock facing away; both sit and the game
  hurries (B131, `Net/Runs/NetHurryTest`) for `SitFor` (600 s of game time, C72: long enough for dawn or dusk and a change of wind to be told on both), then the host stands. Run it 200 s. Prints the host's `HURRY` lines and, by the shared
  clock, how often both machines had the same multiplier and how far apart they had the raft, and what each machine told (C72).
- `sleep` (100, L16): the host moves the hour to 20:00; each player takes a hut's bed by look and hand
  (`Net/Runs/NetSleepTest`, which adds itself on `-net-test-sleep`), the joiner first; once both lie the night passes, and
  150 s of the world on the host stands. Prints the host's `PASSING` lines, how fast the world ran with one lying and
  with both, where each machine's hour was as it stopped, and how far apart the hours ever were (`reports.sleep`).
- `games` (120, G2, G3): at fixed moments of the shared clock both tie ribbons on the game post, hold it (three
  knocks, the round in play), let go and hold again (three falling knocks, called off) and untie; then both tie on at
  the race stake, hold, and on the third knock the joiner runs for the dock's bell and the host walks after it,
  filming (`hostfilm/race-*.png`, then `stake-notch.png`). Prints each player's steps, the host's `POST` and `BELL`
  lines and both machines' posts at the end (`reports.games`).
- `chart` (80, H11): each player is set before the village's lectern and takes the chart up by hand
  (`Net/Runs/NetChartTest`); each machine logs each second its chart's text (a hash), its islands, whether it holds it and
  whether it sees the other hold it (`reports.chart`).
- `chartleave` (80, B441): `chart`, and the joiner leaves the session 3 s after taking the chart up, with it still up; 2 s
  after, the host counts the sheets in its scene held by another player ("Chart held by ..."), which must be none (a
  player's shown chart goes with them, `NetSailor.OnNetworkDespawn`). The agreement is not judged (the session ends).
- `city` (90, C40): both copies started with `-city` meet in the city's own scene (`../City/CLAUDE.md`).
- `citywalk` (260, C40): both copies started with `-city -city-walk-street` walk the same 300 m of the city's route from
  the quay to a street and say where each stands and sees the other (`CITY STREET`); the tool says whether both reached
  the same street and how far each is from where the other sees it.
- `citydoors` (100, C64): both copies started with `-city -city-doors-test` (`Runs/CityDoorsFilm`): at a shared moment
  each picks the home door nearest the market that is shut and unlocked, the host stands 3.5 m before it and the guest
  0.8 m, and the guest opens it by hand (asked of the host, `NetWorld.DoorRpc`, told to the others, `DoorSwungRpc`,
  through `CityDoorsTold.Held`); each says every 2 s what it sees of that door (`CITY DOOR TEST`) and every 10 s of world time
  every doorway's state and a hash (`CITY DOORS`); `reports.cityDoors` says whether the host saw it open and whether the
  hashes agree at every moment ten game minutes and more after the push.
- `fire` (170, X17): the host lays the ship and both board her; the guest lights a fire on her deck (its deed goes to
  the host); each machine logs the patches' hash every second and at every 40th patch step, how many burn and the bytes;
  90 s in the guest drops its patches and asks for the whole set; at 100 s both picture her deck from beside its middle
  (`Net/Runs/NetFireTest`, `reports.fire`).
- `villagefire` (180, X18): both stand in the village; the host lights the first hut at its doorway; each machine logs
  that hut's patches' hash every second, how many burn and are burnt and whether its roof is gone; 90 s into the fire the
  guest drops its copy and asks for the whole set (`VillagePatches.AskAgain`) (`Net/Runs/NetVillageFireTest`,
  `reports.villageFire`).
- `spar` (140, B334): the host breaks the raft's mast and gives it its spare spar; the joiner steps the spar
  (`Net/Runs/NetSparTest`): since B334 a joiner's spar is asked of the host (`ISharedBoat.AskStep`, `NetBoat.StepRpc`)
  and the mast stands on both 5 s later (before, it stood on the joiner's for a moment and came back broken). Then ten
  times both reach for one bundle on the deck in the same moment and the joiner lets go 0.6 s later: the host keeps
  it 10 of 10 (8 before: the joiner's let-go tore it from the host's hand). The host acts on a drop, lay, put aboard,
  hang, stand, fit, shelve or stamp only for the player who holds the thing (`NetWorld.HeldBySender`, a `NET refused`
  line otherwise). Lashing is shared since B340: `lash` below.
- `lash` (230, B340, B518): the host lays the first own raft alongside the raft and gives the raft its spare spar; the
  joiner takes the spar and lets it go looking at the own raft (`Net/Runs/NetLashTest`), which asks the host to lash them
  (`NetBoat.LashRpc`); each machine logs `NET LASH` every 10 s for a minute (lashed, the beams, the own raft's metres
  from where it was lashed in the raft's frame). Then the host swims 3 km off, so the joiner's machine runs the craft,
  and boards her again, so the host's does; after each, each machine logs who runs her and whether the own raft rides
  on the craft's body (`BoatLashing.RunLashed` on the runner, `ShowOnly` elsewhere, switched by `NetBoat` whenever the
  root's runner changes; the bodies' kinematic switch is `NetBoat`'s, Netcode's `AutoUpdateKinematicState` off).
  Then the host saves, snaps the beams, loads, and each logs again.
- `land` (150, L17): things left on land stay there (`Net/Runs/NetLandTest`, `../Land/CLAUDE.md`); prints its NET LAND
  lines: each beach thing's place laid, 6 km off, back and loaded, and where each machine has the far bundle and sail.
- `leave` (70, B333): both aboard; the host launches the village's canoe, hurries the world 30 times for 20 s (ten
  minutes) and leaves the session; the joiner, begun with a save of its own (`net.mjs` writes it into the joiner's
  save folder), logs how far its world's clock jumped as the session ended and the canoe's step before and after, then
  quits by the menu's Quit (`Net/Runs/NetLeaveTest`). Prints the jump (0 since B333: `NetWorld.OnNetworkDespawn` keeps the
  world's time across the switch to this machine's own clock; -6.3 s before) and whether the joiner's own save is the
  same text after (it is since B333: a world that came from a host is never saved over the player's own, `../Play/CLAUDE.md`). The
  agreement of the two copies is printed but not judged (the session is hurried and ends).
- `prints` (80): both begin wrecked; the joiner walks along the starting
  island's beach above the waves for 14 s, then along the wash for 8 s
  (`Net/Runs/NetPrintsTest`). Prints, by the shared clock, how many of the
  joiner's footprints each machine had, how far apart the host's were from
  the joiner's own (the same foot, within 0.5 m), and how many the sea took
  on each.
- `trunks` (60, L15): both begin wrecked; once the islands are raised each machine finds the same two palms nearest the
  raft's site, the joiner walks at the nearest and the host at the next from 3.5 m off, looking at its trunk, for 8 s
  (`Net/Runs/NetTrunksTest`, which adds itself). Prints how near each machine had each player come to its palm's middle.
- `castles` (70): both begin wrecked; the joiner holds a hand on the sand
  above the waves for 4 s, takes the wreck's mould, lets it go on the mound
  and walks into the castle (`Net/Runs/NetCastleTest`). Prints how high each
  machine had the mound, whether each saw the castle stamped and knocked
  down, at how many moments of the shared clock both had the same heaps, and
  where each had the mould.
- `menuhost` (100): the host opens the menu alone before it hosts (its world held),
  hosts from it and keeps it open about 80 s while the joiner arrives (B450); fails if
  the host's world is held, or its clock stands, with the joiner in the session.
- `shelf` (60): both aboard off the village; each is set by the shelf of moulds
  and takes one by hand, then the joiner lets its own go at the shelf
  (`Net/Runs/NetShelfTest`, B231). Prints which mould each took and which the other
  saw in its hand, and how many lay on the shelf on each machine.
- `own` (1000): each player asks for a raft of their own (B182, `Net/Runs/NetOwnRaftTest`), the joiner's ask going
  to the host; the host sets a fresh wind by hand, runs the game twice over and sails both on opposite beam
  reaches (`Autopilot`) until they are 1 km apart, each player aboard their own, then back until they meet.
  Prints, by the shared clock, how far apart the two machines had each raft, how far the rafts got from each
  other, and who ended on what; each saves a picture of the other's raft 70 m off
  (`host-sees-the-joiners-raft.png`, `joiner-sees-the-hosts-raft.png`).
- `moored` (1000, B215): the same with the host aboard the raft and the joiner walking onto the village dock,
  striking the dock's bell, boarding the raft it brings to the berth (B255) and casting it off, so it becomes theirs; the host tows it 30 m off the dock's head (the autopilot cannot get it out from beside the dock) before both sail 400 m apart and back (the autopilot does not bring them back: past 800 m the host lays the joiner's raft 40 m beside the raft); after they meet
  again the host saves and loads with both aboard (the NET OWN lines say who is aboard what after the load, and how far
  each player is from where they stood on their deck at the save: B227, within 0.3 m).
- `dock` with `--three` (75, B246, B255; `make/net.mjs <folder> 75 local dock --three`): three players, the second
  joiner's files `client2.txt`, `client2.log`, `client2film` (`--three` works with any mode: a second joiner with
  the joiner's flags, compared with the host as the first is). The first joiner strikes the dock's bell (a raft comes
  to the berth); the second strikes it while the berth is taken (flat), then boards that raft and casts it off; the
  host sails it off; the first strikes again and boards the second raft (`Net/Runs/NetDockTest`). Each step waits for what its player sees, not for an hour of
  its copy's clock (a copy that started late once struck last and the host towed nothing); the run stays until the story is
  over, and one not played whole fails (`reports.dockStory`). Each machine logs every
  own raft twice a second: where, tied, resting, kinematic, owner, and over the half second its path frame to frame,
  its largest step and how often it turned back (`reports.dock`: a flicker is 4 or more turns with a step over 5
  cm), how often it heard the bell rung and flat, and films the dock (40 pictures 0.1 s apart from when a raft lies at the berth). A raft of
  one's own asked for is laid clear of the dock and of every other boat (`OwnRaftPlan.ClearOfDock`,
  `ClearOfBoats`): before B246 one asked for on the dock was laid on a moored raft.
- `ship` (400, B247, B329): the host lays the ship alongside her pier and boards her; each machine logs its posts (how
  many, the ship's post's number and place, the sum of their places); the joiner takes a picture of her from the dock's
  head (`clientfilm/joiner-sees-the-pier.png`) and walks from there along the pier, up the gangway and up the stair to
  her wheel five times (`NetShipTest.Walks`); once the host has seen it aboard for 15 s (or after 420 s) the host casts
  her off, sets its sails and holds it 100 degrees off the wind, the joiner its own mast's (`Net/Runs/NetShipTest`). Prints
  whether the two machines' posts are the same, what the joiner saw alongside, its walks to the wheel dry, at how many
  moments of the shared clock both had it laid, how far apart, both players aboard it on both machines, and its speed
  under sail.
- `shiprow` (130, B349): the host lays the ship alongside her pier, casts her off, takes the oars at her rowing station and
  rows ahead 50 s, then backs every oar 20 s (`Net/Runs/NetShipRowTest`, which adds itself on `-net-test-ship-row`); the joiner
  flies off her starboard side looking at her and films her (`clientfilm/rowed/`). Prints, by the shared clock, how far
  apart the two machines had the oars' efforts, her speed and the first oar's sweep, and her speed ahead on each.
- `shipwheel` (150, B359): the host lays the ship alongside her pier, furls her and boards her; the joiner boards her,
  takes her wheel and nothing else, presses forward twice (her painter cast off and her sails made on the host), steers
  her 100 degrees off the wind by A and D for 70 s, presses back twice and lets go (`Net/Runs/NetShipWheelTest`, which adds
  itself on `-net-test-ship-wheel`). Prints, by the shared clock, how far apart the two machines had her place, heading
  and sails' set, at how many moments their order differed, and the host's orders in turn.
- `boats` (90, B335): the host lays the canoe 500 m off the village's dock and boards her, the joiner boards her; the
  ship at her pier and the first own raft with the woven sail, her mast broken and her anchor down; a loose thing aboard
  the canoe and one aboard the ship; save, move the canoe 200 m, put the own raft back as she began, jump to the open
  sea, load (`Net/Runs/NetSaveBoatsTest`, which adds itself on `-net-test-save-boats`). Prints each before and after and
  the canoe's metres from where she was saved. The two copies' boats are compared too: it found that every load lashed the
  canoe's outrigger 4 m off on her other side, since a load lets every lashing go and the float's place is in no save.
- `skips` (130, B336): the host takes each of the Debug page's places in turn, 12 s apart, and says how far the joiner
  is from it after each and the boat each is aboard (`Net/Runs/NetSkipsTest`, which adds itself on `-net-test-skips`); the
  forest island and the crossing take the crew aboard the canoe with the host: a crew member's machine follows a jump onto the boat the host is aboard (`Castaway.Follow`, `FollowTheHost`: it waits up to `FollowWaits`, 1.5 s, for the host's deck to come over), not always onto the raft.
- `world` (60): the host has `-people -island-plants` and the joiner nothing: refused, told what differs and how to start the same, never together (`reports.world`).
- `version` (60, B336): the joiner says it is another version (`-net-version 0.0.0-older`); the host refuses it with a
  line naming both versions (`NetVersion`, the version sent in the connection's data: `NetSession.GameVersion`,
  `Application.version` unless `-net-version` names another), and both log it as a NET STATUS line. The two never play
  together, so the raft compare is not judged; the run fails unless the host said it refused the older friend, the joiner's
  status names both versions, and no report on either copy shows two players (`reports.version`, #1367: judged by the
  compare, it could pass only when the refusal was broken).
- `switches` (120, T49; the `switches` guard): the host lays the raft 600 m off the village's dock and both board it; the
  joiner lashes the autopilot peg, strikes the gong, makes an offering at the storm shrine, touches the calm stone and
  lets the peg go, six seconds apart (`Net/Runs/NetSwitchesTest`, by `WorldSwitch.Work` and `BoatHelm.AskPeg`, as a hand does).
  Prints whether the host had the peg lashed and how near it held its heading, how often each machine heard each
  switch, that the host's day moved on and its storm was called and sent on, and how near the joiner's hour kept.
  In a session the gong (and the Debug page's time) moves the day at the next whole second of the shared clock at
  least 0.5 s on, on every machine at once (`SwitchPlan.DayMovesAt`, `Sky.ShiftHourAt`, `NetWorld`'s `hourNext`,
  B276); before, the host moved at once and the joiner a network tick later, and the check failed 7 runs in 10.
- `far` (230, B145, B455): the host moves the shared clock to a great storm of seed 1 21 km north of home (world time
  111500 s, its sea growing to 8 m, about 3 m in the run's two minutes, a seeded rogue due 925 m off at 111610 s; the old storm 25 km south was gone once
  the weather changed) and lays the raft there as the game lays a raft (`BoatAfloat.LayAt`: riding the wave under her, her sail down;
  B514: laid flat at the sea's mean level she was over in 5 s and lay upside down the whole run); both machines log the same `ROGUE storm raised` line, whoever is in
  it; the joiner holds on aboard in it, the host stands on the village's dock (`farswap`: the other way round).
  `Net/Runs/NetFarTest` adds itself from its own file. Each machine logs `NET FAR` every 5 s for 2 minutes;
  `node tools/make/far-storm.mjs <folder>` sets them side by side: the raft's height, tilt and place as each has it, the
  wave height each machine's sea has at it, and how far apart. Since B228 the joiner's machine runs the far raft;
  `NET FAR CPU` lines (every 5 s, each machine) give the frame time and the process's CPU, together and apart.
  The run fails if the storm is not there when it arrives (B503, `reports.farStorm`): the machine sent to it must have settled there,
  its sea at least 2.5 m and the storm over the raft at least 0.5, so a change of weather can't leave it testing calm.
- `strain` (120, B493): the host lays the raft 400 m off the village's dock on a beam reach under her autopilot,
  her sail set, the wind set by hand to level 4, 6 at 25 s and 8 at 50 s, no gusts (`Net/Runs/NetStrainTest`). Each
  machine logs `NET STRAIN` twice a second: the mast's strain as its copy has it and its creak. The check
  (`reports.strain`) fails unless the joiner's strain is within 0.05 of the host's at 90% of the moments both log and
  the joiner hears the creak: before B493 a friend's copy never ran the strain and stayed at 0.
- `mastlightning` (240, B511): the host moves the shared clock to `far`'s great storm and lays the ship at her mooring,
  both board her and her sails are set there, out of any storm, for 20 s; then at a spell's start (`MastLightning.Spell`)
  the host lays her 600 m off the heart of the storm flashing most near `NetFarTest.StormPlace`, her sheets eased, the sea's
  wind set by hand to 2 (so no freak wave's moment takes the one chance book first). The book's own bags
  (`ChanceBook.Bags`, the `-chance-bag` experiment's hook) give lightning 12 times its odds on both machines, so a strike
  follows the glow's first draw, 5 s on (`Net/Runs/NetMastLightningTest`, `-net-test-mast-lightning`; `NET MASTGLOW`
  lines: the glow on and gone and each mast strike by the shared clock, and every 2 s the flash near her and what glows).
  `reports.mastLightning` fails it unless both glow on the same boat and mast within 2 s, a strike splits the same mast on
  both within 2 s (the host's `LIGHTNING from the storm down`, the joiner's `heard from the keeper`), and nothing glows
  where no flash is near her (the moments at her mooring, and every `LIGHTNING glow on` line's flash near her). The
  existing `lightning` mode is the charm's bolt (X24).
- `chafe` (150, B512): the host lays the raft 400 m off the dock on a beam reach under her autopilot, both aboard, her
  sail set and its sheet hauled hard (no trim), the wind set by hand to 2.25 (a fresh breeze, no gusts), and her sheet
  worn to 0.97 as a save brings it (`ChafedSheets.Load`), so it frays in seconds; the book's own bags give the chafed line
  3 times its odds on both machines, so it parts within a minute. 6 s after the joiner sees it parted it stands by the
  sheet's end made fast (`BoatRig.SheetMadeFast`), looks at it and closes an empty hand, which knots it on the host
  (`KnotLineRpc`); still parted 8 s on, it says the hand did NOT knot it and knots it by `ChafedSheets.Knot`, so the
  network's half is still tried (`Net/Runs/NetChafeTest`, `-net-test-chafe`; `NET CHAFE` lines: frayed, parted and whole
  as each sees them, and every second the wear, parted and the sail's `SheetParted`). `reports.chafe` fails it unless both
  see it fray, part with the sail flogging and come whole with the sail set again, and the joiner's hand knotted it and
  the host logged the knot. `chafefar` (200, #1579, `-net-test-chafe-far` as well): the raft 3.2 km off with the joiner alone
  aboard, the host on the dock, so the joiner's machine runs her and the host wears her sheet by the pull it is told.
- `aground` (260, B491, B228): the host on the village's dock; the raft, with the joiner aboard, laid 15 m short of
  land that breaks the surface on an island 3.5 to 7 km from home, then 20 m short of a floe of the drifting ice
  55 km north. Once the joiner's machine runs her and has the reef or the ice solid, it pushes her at 3.5 m/s; each
  must strike (or run aground) on that machine, holed if she has a hold (the log raft has none: stopped, not holed, as alone).
  `Net/Runs/NetAgroundTest`; `NET AGROUND` lines.
- `reef` (240, #1575, #1577): the ship laid 45 m short of a hard reef 3.5 to 9 km off, the joiner aboard, the host on the
  dock; the joiner's machine drives her on at 6.5 m/s, fills for 20 s, lays her in deep water, then the host comes to 300 m
  and takes her over (`Net/Runs/NetReefTest`, `-net-test-reef`; `NET REEF` rows). `reports.reef` fails it unless both have
  the same broken patches, the water rose and is the same on both, and nobody hears a strike again at the handover.
- `farleave` (120, #1384): the host on the village's dock; the raft, with the joiner aboard, laid `NetFarLeaveTest.Out`
  (3.2 km) off it in open water, so the joiner's machine runs her; 10 s after it does, the joiner leaves the session. 3 s
  later the host counts its spawned boats and the raft's place, saves, and 3 s after reads the save back
  (`Net/Runs/NetFarLeaveTest`, `-net-test-far-leave`; `NET FARLEAVE` lines). `reports.farLeave` fails it if the joiner's
  machine was not running her, if a boat is gone or the raft is over `FarLeaveKeptWithin` (30 m) from where the host
  last saw her, or if the save has no raft there. A boat's NetworkObject is `DontDestroyWithOwner` (`NetBoat.Awake`):
  before, Netcode despawned every boat a leaving player's machine ran, out of everyone's world and the host's next save;
  now it hands her back to the host (`RemoveOwnership`, then `NetBoat.OnOwnershipChanged` takes her over and
  `NetDomains` lets her sleep where she lies).
- `handback` (200, B520): one standing run for whatever a handover forgets. The host casts the ship off at sea heading
  200, holes her, lashes the raft alongside, burns a sail, lashes her tiller, loads twelve flax bundles, lights a fire
  at her waterline and harpoons the first own raft; she is handed to the joiner, back, to the joiner again, and to the
  host after the joiner quits (it swims back and wakes her). Each machine logs her fingerprint from her live parts every
  second (`NET HANDBACK` rows); `reports.handback` compares each runner's last row with the next runner's 2 s in: the
  leaks, the tiller, the sails, the lashed raft and the gun must be kept; things aboard (#1404) are a note; the raft rides
  roped alongside (B522) and fails the run if she is loose at setup. `net.mjs <folder> 200 local handback --forget <peg|leaks|sails|gun>`
  has the machine that takes her drop that piece of her record (`NetBoat.ForgetOnTakeOver`, `BoatKeepings.Without`):
  the run must then fail. A new piece of the record gets a row field here and a `--forget` name.
- `meet` (180, B229): the joiner's machine runs the raft `NetMeetTest.Out` off the village's dock, her sail set and
  her tiller lashed; an hour of the shared clock passes (a leap everywhere); the host flies in from `MeetFrom` (2.3 km)
  to `TogetherAt` (1.6 km) off her, so the two domains meet and the host's machine takes her, holds 15 s, and flies out
  to `PartTo` (2.9 km), so they part and the joiner's takes her back (`Net/Runs/NetMeetTest`, `-net-test-meet`; `NET MEET`
  lines every quarter second of the shared clock: her place, the sea under her, who runs her, the largest move of a frame
  past her going and turn of a frame, the joiner aboard). `reports.meet` gives the drift as they met (her place on each
  machine and the sea under her) and fails a handover with a frame past her going by over `MeetStepAtMost` (0.05 m) or, where the copy shakes more than that anyway, by over 1.5 times the most it shakes in the rest of the run (`MeetOverQuiet`), the
  joiner off her deck, or the sea under her jumping as they part.
- `handover` (120, B517): the joiner's machine runs the raft `NetHandoverTest.Out` off the village's dock, holes her
  and lashes her tiller at `Course`; the host swims `Near` off her and takes her, goes back and the joiner takes her
  again, the joiner quits and the host swims back and wakes her. Each machine that takes her must find the leak and the
  peg as the joiner left them (`BoatKeepings`, restored by `NetBoat` at a handover and a wake), her heading within 25
  degrees; without the restore the host finds holed 0, the peg at 0, and she swings north.
- `harpoonhand` (200, B519): the host casts the ship off and lays her `NetHarpoonHandoverTest.Out` off the village's dock
  with the raft `Ahead` of her gun, both players aboard, and fires into the raft; then hands her over by going to the
  dock and boarding her again: the joiner's machine must take her with the line holding the raft, the host's again;
  with the raft stowed by the joiner, the host's machine must find the line cut; and the gun wound `WindsFor` seconds
  by the host must load on the joiner's machine only the rest later (`BoatHarpoon.Into` and `Keep`, in `BoatKeepings`;
  `HarpoonGun.Keep`). `NET HARPOONHAND` lines; `reports.harpoonHand`.
- `icenear` (260, #1380): `aground`'s ice with both in one domain, so the host runs the joiner's raft: the joiner aboard,
  the raft laid 20 m short of a floe with the host hanging 800 m east of her in the air, then 30 m short of the ice wall's
  face with the host 1.8 km along it; 8 s after each the host pushes her at it at 3.5 m/s (`Net/Runs/NetIceNearTest`,
  `NET ICENEAR` lines: struck or not, the host's eye off and along, the solid ice within 80 m of her). `reports.iceNear`
  fails unless the host ran her with its eye at least 400 m off (the floe) and 1.6 km along (the wall) and she struck
  both. Before #1380 a machine made the ice solid round its camera alone (320 m of drifting ice, 1.5 km of face either
  side), so she sailed through; now round each boat it runs too (`IceFaces.HullsRunHere`, `Ice/IceSolidNear`).
- `citytwo` (330, C77): the host alone started with `-made-islands -sail-in bone:13`, the joiner with neither: the joiner
  takes the host's generated islands and seed, both lay Mawas (its plan's hash on each), and at the city each pushes ten
  home doors by hand, one a round (`Measure/CityDoorsTwo`); `reports.cityTwo` says whether every push was seen open on both.
  Since C80 its agreement leaves out the joiner's reports before it has the host's clock (`clock=0.00`, its raft where
  its own start left it: the one failing line of every citytwo run, 1,009 m apart at 0.0 s).
  Its rounds begin at an hour of the city's own sky, not the home's (#1291; since #1400 the city keeps the hours over
  it, and -start-hour 15 put its rounds at 4:42, every home locked): `-city-hour 19` (net.mjs's `CityHour`, the same in
  every city door mode, `net.test.mjs`) has both machines find the first world time from 200 s at which the city's hour
  is 19, the host leaps the shared clock there (`Shared.LeapTogether`, `NetWorld.LeapPlannedEverywhere`) and the rounds
  begin 10 s after. 19:00 is after the 18:30 homecoming, whose people open and shut the very doors pushed (a door chosen
  shut and opened by its owner before the push), and early enough that cityaway's pushes away end before the 23:00
  lock-up (at 19:30 its last ones met locked doors). Each round logs every pushed door on each machine (`each door:`,
  open or shut, the code its swing was kept under and the people's code now), and a push waits up to 4 s for a clear
  line from the eye to the leaf, logging what stood in it (`CITY WALK door`; #1424's rib house wall was found so).
- `cityaway` (620, C80): citytwo, then the host carried 6 km off until its city is let go while the joiner pushes ten
  more home doors, which the host keeps by the city and takes as its doors are made again (`../City/CLAUDE.md`, "Two
  machines"); `reports.cityAway` says whether all ten are open on both.
- `ice` (120, W07): the joiner casts a meteor at the ice wall's face, the host one at the nearest berg before it
  (`Net/Runs/NetIceTest`); each logs the broken ice it holds (`IceBreaks.Text`), which must be the same text on both, a bite
  and a shattered berg.
- The pennant check (`reports.pennant`) leaves out moments when the two players are over `PennantSameWindWithin` (250 m, `BoatRig.PennantOwnWindPast`) apart (T160): each machine feels the wind at its own place, and since W21 two players 30 km apart read the raft's pennant 81 degrees apart.
  It also leaves out each machine's moments within `PennantWindSettles` (5 s) of its wind turning more than 5 degrees
  (B498): a pennant swings round to a new wind over about 4 s, so a joiner joining into the host's wind set by hand read
  it 12 degrees off the host's at its first moments. A change of the wind's strength is not left out (B91's calm).
  Where the host's own pennant turns more than `PennantSwings` (10 degrees) between two of its rows, a second apart, the joiner's is held to
  what lies between the two and not to a straight line through them (a canoe that slides off the beach turns hers 20 degrees in an instant, on
  both machines at the same spot); the report counts those moments, and more than one in ten of them is a FAIL (one launch makes some 18 of 412; the curator, 2026-12-24).
- `iceberg` and `iceberglate` set the wind by hand the moment the host listens, before the joiner joins, with the sky
  told to let go of the sea (`driveSea` off), so the host shares it (B498; before, the host alone had it). `icelate`'s
  joiner counts its 60 s from when its clock follows the host's.
- `hours` (70, W21): the host moves home's hour to 17:00 at one shared moment; the joiner flies 30 km east and hangs
  30 m over the sea (`Net/Runs/NetHoursTest`). Each logs `NET HOURS` every 5 s of the shared clock (home's hour, the hour
  where its eye is, its place, latitude and the sun's height) and pictures its sky at 45 s (`host-hour.png`,
  `joiner-hour.png`); `reports.hours` says whether home's hour stayed the same on both and each saw its own, three
  hours apart. The report's `hour=` is home's hour (the shared one the agreement compares), `here=` the eye's.
- `knock` (110, B296) and `knockashore` (110, #1356): the joiner is knocked down on the raft 70 m off the village (`knock`)
  or on the home island's ground a few metres up the beach from the village's dock (`knockashore`, `-net-test-knock-ashore`),
  the host closes a hand on it, then it is knocked down again and left (`Net/Runs/NetKnockTest`); `reports.knock` fails
  the run unless both stood where meant (ashore: every line of the joiner's while down says ashore), the host's hand
  closed, the first fall was helped up within `KnockHelpedWithin` (8 s) and the second came to alone in 25 to 35 s.
  Before #1356 a helper on its feet ashore sent no help (only the deck's frame called `HelpDowned`), so `knockashore`
  failed with the first fall up only by coming to after 30 s.
- `hatchlate` (90, B417): the host battens the ship's hatch alone; the joiner joins 40 s later and says whether her
  hatch is battened on its copy and where its cover lies (`Net/Runs/NetHatchTest`).
- `joining` (90, #1385): `net.mjs` starts the joiner first and the host 45 s later (`hostAfter`); while still joining the
  joiner strikes its gong every 2 s, at most five times (`Net/Runs/NetJoiningTest`, `-net-test-joining`), and says who it
  plays as and whether the strike worked or threw. `reports.joining` fails unless every strike worked on its own machine
  as alone (not together, not crew, the keeper) and it then joined as crew. Before #1385 `Shared.Crew` read true from
  the client's start (`NetWorld.Together` is `IsListening`), so the strike went to an RPC of a shared world not yet
  spawned and threw Netcode's `RpcException`. The agreement is not judged (the joiner's first 45 s are its own world).
- Other modes: `pull`, `edge`, `tie`; `knock`, `hands`, `fly` (`../Play/CLAUDE.md`); `ashore`, `sandhands`, `haul`,
  `canoe`, `washupfar` (`../Land/CLAUDE.md`); `meteor`, `rogue`, `lightning`, `iceberg` (`../Meteor/CLAUDE.md`);
  `icelate` (W27); `standins` (`../Boats/CLAUDE.md`); `valley` (`../ValleyChem/CLAUDE.md`); `citysail`
  (`../City/CLAUDE.md`). `tools/make/net.mjs` run with no folder names every mode.
- **Each mode's verdict (#1368, #1369):** every mode fails when its step did not happen or the two copies disagree past
  a stated limit: a row in `net.mjs`'s `verdicts` (a function of `reports.mjs`: `KnockHelpedWithin`, `SparRounds`, `LashMost`,
  `RestMost`, `BreezeMost`, `TieGive`, `LandMost`, `GamesSteps`, `handsRun`), or a block of its own in `net.mjs` and its
  name in `judgedInline` (the plain tiller run is judged by the raft compare alone, `leave` by the joiner's own save and
  its clock's jump). A mode in neither is refused before any game starts, and `make/net-verdicts.test.mjs` fails on it.
- In a session started by hand: the debug panel's buttons (Esc frees the
  mouse).
- `tools/measure/weather/pace.mjs net`: two players at the host's pace
  (`weather-and-storms.md`).

## What each networked value holds

- `NetBoat`: `rig` the sheet, set, boom and rudder; `hull` the oars port and starboard, the water in it and the
  throttle; `stowed` not in the world yet (a raft not yet built); `anchor` the stone's place and the line out
  (negative: it hangs, not on the bed); `moor` the post its painter is on (-1 none) and the line's length. Only the
  copy on the machine that runs her feels the water; a copy is shown as that machine has it, but the sheet and halyard in this machine's own
  hands are this machine's to work, sent to the host. With no session (alone, or after leaving one) the boat is this
  machine's own to run. `AskMoor(post, length)` (-1 casts off) is a crew member's ask of the host; `Jump` moves the
  copies at once, not by a slide.
- `NetSailor`: `place` on its boat's deck, or in the world; `look` the yaw from the boat's heading, the pitch, how far
  under water, and `w` 1 swimming, 2 hanging on to a boat's side (its place then a place on that boat, carried with
  it), 3 on a dive; `work` steer, throttle, oar port, oar starboard; `hands` what each hand holds (the boat's handle,
  +1), the tiller, bailing; the carried thing 0 nothing, 1 a log, 2 a mast (`Land/Castaway`); `signIn` its Unity
  sign-in id, its Vivox id too: how a voice finds its body. Another machine's player is smoothed in its boat's own
  space aboard, so the boat's motion needs no smoothing. One who joins comes aboard the raft a step along the
  deck from the tiller (each after the first a step further); wrecked together, beside the others on the beach. A friend whose own game
  had them ashore elsewhere, or aboard a ship the host has not launched, is put beside the host two seconds later (`CrewToCome.ComesToTheHost`,
  `PauseMenu.ComesToMe`), held in place until the land there stands on their machine; one who only lost the line stays where they were.
- `NetWorld`: `wind` its strength and the way it blows (x, z); `raftParts` the raft being built: logs laid, 256 its
  mast, 512 that it is this game's start, and from 1024 up how many times the host has jumped ahead; `seaByHand` with
  the wind by hand, its gusts, the swell's height and length, and 1 for the storm forced overhead; `breezeUntil` the
  first breeze (`Castaway.BreezeUntil`, B35). A crew member's machine follows the host's time and weather and never
  hurries time itself.
- `NetSession` signs in to Unity's services without an account, a new profile each run, so two copies on one machine
  are two players. A voice whose speaker has no sailor here (yet, or any more) plays plainly in the channel's mix.
- `NetBuildTest`: the race for part 2 starts, once both have laid theirs, at the next whole ten seconds of the shared
  clock five or more away, the same moment on both machines.

## The wings of sailcloth (brief 412)

`WingAskedRpc` (a deed asked of the keeper: take, put back, leap, come down, lay down), `WingsTextRpc` (`WingKeeping.Text` to the others, at each change and every 5 s), and `NetSailor.wing` (bank, nose, heading, bar) while under one.
Played by plain machines with a slow wire between them in `core/Tests.Wing/WingKeepingTests`; not yet by two copies of the game.
