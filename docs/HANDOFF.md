# Handoff

Dated 2026-11-15 (rewritten whole: the history of how each thing came about
is in git, `git log -- docs/HANDOFF.md`). Branch `u1-sailing-test`, pushed.
Version 0.0.5 is built and **not released**; 0.0.4 is the last release.

## Read first

1. `CLAUDE.md` (the rules) and `unity/CLAUDE.md` (where things are; driving the Editor; the checks).
2. `docs/ROADMAP.md` (where it is going, and the eight questions that are the user's).
3. `docs/BACKLOG.md` (every task and its state) and, to take one up, `docs/backlog/README.md`.
4. `docs/adr/0016-...` (how the game begins) and `docs/IDEAS.md` (the game).

## The project

A co-op game of boats, the sea and finding your way, in Unity 6 (URP), with
no chance (D2), no combat (D5), few actions (D7) and no words on the screen.
You begin wrecked on an island, build a raft with your hands, and sail to a
village's smoke. Everything about the world comes from a seed and a shared
clock, so every machine computes the same sea.

## What is built

All of it a first pass. "By script" means a tool drove it and read numbers
or the agent looked at stills; almost nothing has been played by a person
for more than a few minutes.

| Area | What there is | Proved |
|---|---|---|
| The sea | A wave bank that follows the wind's last minutes (D12), small waves by FFT, foam, wakes, spray, rollers on shores (drawn only), a storm's sea to 13 m | By script and stills; the tour |
| Weather and sky | Pressure systems, fronts, storm cells (D11), clouds traced, lightning, day and night with stars and a moon (D15), time that can be hurried (F5) | Stills at fixed clocks (`tools/sky.sh`) |
| Islands | From the seed, 6 km apart (D13): high islands with reefs and lagoons, atolls, cays, islets; palms; the home island with a village site; the wreck island | Tests; stills |
| Life | Birds, fish in schools and the packs that hunt them, a reef, tunnels under it (D14) | Tests; stills |
| Boats | A raft, canoes, a longship on one physics (D4); sail, oars, rudder, bilge, anchor; a mast that breaks; hulls lashed (D9); the crew weighed where they stand, so two at one side heel a canoe, and players keep 0.45 m apart on a deck (B27) | The polar probe for the raft and the dugout canoe (B22, B27); **the longship and the outrigger not rerun since every boat's inertia changed** (B20) |
| The player | First person, two hands (D7); aboard, ashore, wading, swimming, diving; running and a jump; falls off a tipped deck unless holding on; hangs on, hauls aboard, is pulled aboard; walks or dives off | By script |
| The beginning (D16) | Wrecked on a cay; a raft's frame in the shallows; four logs and a mast to find, carry (each its own body) and lay; the raft; the village's smoke to steer for | By script; the user played an early version and reported faults, since fixed and not replayed |
| The village | Six huts, a shelter, a fire lit at night with smoke by day seen from 2.5 km, a dock with torches | Stills. Nobody lives there; nothing happens there |
| Together | Host and join by a Relay code or an address; the host runs boats; voices by Vivox placed at heads; a speaking horn; the raft's parts, jumps, the storm and the clock all shared | Two copies on one machine (`tools/net.sh`), online too. Two building the raft together by script, local and online (B02: they agree on every part; a race for one part leaves one holder). **Never two machines; no voice heard by a person** |
| Around it | A menu (Esc): play together, save, load, settings (B14: sound, voices, mouse, pad, invert, full screen, size, detail, view; kept between runs), keys, quit. Saves you can trust (B16): a version, a backup, a save on quitting, the anchor and the crew's places. A join code is put in on a wheel of its twenty letters (stick and south button; mouse; or typed). Four jumps past the beginning (F6 raft, F7 village, F8 storm, F9 open sea). F10 playtest notes. A debug panel (F2) and frame times (F3), shut by default | By script |
| Checks | Tests (`tools/tests.cs`), the tour (`tools/tour.sh`: ten stretches, one of them one's own body in one's own view, another the whole first crossing steered by a test helmsman at eight times speed, a line of numbers each, diffed against the last run), two-copy tests (`tools/net.sh` with `pull`, `warp`), a benchmark (`tools/bench.sh`), a release script | They pass at this commit |

Numbers worth knowing (since B22): the raft makes about 1.5 m/s under sail
in a 6 m/s wind with the sheet left at 45 degrees and 1.8 m/s with it
squared, 1.4 m/s by oar; it runs within some 20 degrees of dead downwind and
no closer to the wind; the first crossing is 650 m, dead downwind in the
opening weather (about six minutes); under sail the raft cannot leave the
village (the wind pins it: row). Frame rate
(B17, sixteen views, everything in): 251 to 485 fps at 2560x1440 on an RTX
4080 Super; our own code 0.8 to 1.5 ms a frame on the main thread.

## Decisions from the user to keep

- **First person only.** No third person.
- **No words on the screen; minimal.** A soft ring on what a hand can take,
  nothing else. The menu is the one place for words, and few of them
  ("let's minimize the text where we can"). The debug panel is a debugger:
  shut by default.
- **The game begins wrecked, and you sail to smoke** (D16). Finding your way
  is learned in steps; a compass comes late.
- **It must be obvious where to build the raft**: its frame lies ready,
  facing the smoke.
- **Parts are real things**: picked up, carried, dropped where you let go
  (as crew-build's lumber yard does it).
- **The storm is the Perfect Storm**: fifteen-metre seas, a tiny raft, and
  you can be thrown off it. Holding on saves you.
- **Voice is core**: proximity, and a way to carry further (the horn).
- **The robot is a stand-in**, dressed as an islander; do not spend on it.
- **The first crossing is about six minutes** (B22).
- **Smoke means a village, nothing else smokes**; the crew lights no
  beacons. Perhaps a volcano with a great plume.
- **Flax first, to make the boat faster** (B09, B10).
- **The village is empty for now; in time it is alive**: adults and
  children, men and women, pets (B32).
- **Leaving the village by oar only is left for now** (Q3).
- **Cheap checks over pictures**: the tour's numbers first; F10 notes from
  play. Do not burn effort on screenshots.
- **Commit and push at each working step.** Releases only when asked.
- The infrastructure comes from `anweather/5e-compatible-game` (D1), and
  voice and carrying from `crew-build`, both on this machine beside this
  repository: look there first.

## Next steps, in order

`docs/BACKLOG.md` is the list; `docs/ROADMAP.md` gives the order. In short:
M1's first batch (B01, B22, B02, B19, B27, B04, B16, B14, B15, B08, B17,
B20), then B03, B06, B07, B05, then M2 (B11, B09, B10). To start an agent on
it: `docs/backlog/KICKOFF.md`.

## How to work here

- **The Editor must be open on `unity/`.** Everything goes through the
  `unity` CLI: `unity/CLAUDE.md` has the commands.
- **After changing code:** `tools/compile.sh` (prints C# errors, then
  "compiled"); `tools/compile.sh build` when a component was added to the
  scene or a serialized default changed.
- **Before a commit:** the tests (`unity command eval --result-only
  --timeout 300 -- "$(cat ../tools/tests.cs)"` from `unity/`, ending "all
  passed"), `tools/tour.sh` (under ten minutes; commit `tools/tour.txt`),
  `tools/build.sh`, `tools/net.sh <folder> 30`.
- **To try something in the Editor:** start Play mode
  (`unity command editor.playmode start --run-in-background true`, with
  `editor set_auto_tick --enabled true` first; turn it off after),
  `Castaway.Instance.Begin()` for the wrecked start, then evals. The test
  hooks are on `Sailor` (`TestTake`, `TestLook`, `TestClose`, `TestLeap`,
  `TestHang`, `Strand`) and `Castaway` (`SkipTo...`, `Lay`, `DropAt`).
- **The gotchas** are listed in `docs/backlog/README.md` ("Things that cost
  time before") and at the foot of `unity/CLAUDE.md`. The three that bit
  hardest: a second MonoBehaviour in a file breaks the build's scene; shell
  heredocs mangle C#; a shader that fails to compile draws magenta and says
  nothing.
- The sky's own rules (when changing clouds or weather): values the cloud
  pass reads must be set as globals (`Sky.SetF/SetV/SetT`); noise scales
  must divide 120 km; `tools/sky.sh` is the only way to judge clouds, and it
  reimports the shaders.
- Commits: one sentence saying what the game now does; the session's
  trailers. LF line endings.
- **Cost on every commit** (from the 5e game): `sh tools/telemetry/install.sh`
  once per clone puts a `prepare-commit-msg` hook in that appends `Host-Time`,
  `Host-Tokens`, `Host-Context` and `Host-Tools` (the agent work since the last
  commit, read from Claude Code's own logs, so it costs nothing to measure).
  `node tools/telemetry/feature-costs.mjs` reports what each commit cost. A
  session that keeps no transcript on this machine (one driven from claude.ai,
  as on 2026-11-16) gets no trailers rather than zeros.

## Loose ends

- **0.0.5 is not released.** `sh tools/release.sh alpha` when the user says.
- The robot's figure (Unity's Starter Assets) is copied into
  `unity/Assets/Starter Assets` on this machine and is **not in git**: a
  fresh clone draws plain limbs.
- Rollers are drawn only: a hull in the surf sits up to a metre off its
  water (B06).
- A raft tips to 22 degrees at moments under sail in fair weather; empty
  hands slide from 20 (Q8).
- The physics of every boat changed when its inertia was put right, and the
  raft was made quicker: only the raft has been looked at since (B20).
- The sea under a far storm is higher but its bank is the one for the wind
  at the view: two crews far apart want the bank as a field (D12).
- Foam streaks down the wind are switched off (`_Streaks` 0): they looked
  like scratches.
- A stray `tools/shots.sh` (process 205192) from 2026-11-14 may still be
  polling the Editor; `kill 205192`.
- Playtest notes (F10) land in
  `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat/notes`; none has been
  read yet.
