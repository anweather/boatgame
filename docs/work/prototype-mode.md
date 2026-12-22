# Prototype mode: fast rounds on a look, the tidy-up never lost

**The first rule: the loop of build, measure, learn is to be as fast as it can be.** As much of the checking as
can be goes into plain code that runs with no game engine (here: the plain C# under `core/`, proved by `dotnet
test`), not into checks that need the editor or a built game. A check that needs the engine is the slow kind:
write a new check against the plain code first, and when it truly needs the engine, say why in its tool's first
line.

This page says what prototype mode is, its four parts, and how to set it up in another repository. It is written
to be followed by someone who has never seen this project.

## The idea

When you try out how something looks (a cloud, a colour, a light), you want to change it many times an hour:
change, build, look at the picture, change again. Each of those tries is a **round**. Rounds want few rules in the
way. But a codebase that took every shortcut made in a round would rot: copied code, giant files, code no test
reaches.

So the work is split in two:

- **While you try things**, the work lives on its own branch, a **prototype line**, named `look/<issue>-<name>`.
  There the checks that guard the shape of the code (no copies, no giant files, a test for each piece) only count
  and warn. The checks that guard the walls between parts of the program stay errors, so a try never reaches
  where it should not.
- **When the try is judged good**, its code may come back to the main line switched **off**, behind a command-line
  switch. What it still **owes** (the tidy-up) is written down in one file, and the tools will not let the switch be
  turned on by default, or the switch be taken away, until the tidy-up is done and its line taken out.
- **Every round is timed**, from the commits and from a log the tools write, so a try that is going off the rails
  shows: rounds getting longer, or one step eating the time.

## The four parts

### 1. A branch kind: the prototype line

A branch named `look/<issue>-<name>` is a prototype line (here: `tools/lib/branches.mjs`, `prefixes.look`). It is cut
from the main development line like any other branch. `node tools/work/backlog.mjs take pc` and `show <id>` print
the name for an experiment's task, beside its ordinary branch.

Each round is a commit whose subject begins `#<issue> round <n>`, for example `#1518 round 7: softer billows`.

### 2. Two lints, on purpose

`node tools/work/lint.mjs` finds by itself whether it runs on a prototype line (the branch's name, or
`GITHUB_HEAD_REF` on a pull request) and says so in its first line:

    lint: prototype mode (look/1518-fluffier-clouds): the structure rules count as warnings; the walls stay errors

- **In prototype mode** the structure rules (part 3 below) are counted warnings. Everything else stays an error:
  the walls between modules and assemblies, the one file that reads the command line with every switch listed and
  off by default, the game's clock read only through its one clock, no comments in code, and the rest.
- **In full mode** (any other branch, or `--full`) a structure finding is an error unless it is one of today's known
  ones, listed in a file the way the old comments were: a known one is a warning, a new or a grown one fails.
- **The merge always runs the full lint**, whatever the branch (`tools/work/merge.mjs` passes `--full`, and so does
  the check GitHub runs on a pull request, `.github/workflows/checks.yml`). So nothing a round put off reaches the main
  line unseen.
- `--prototype` forces prototype mode on any branch, to see what a look branch would get.

On a prototype line the lint also prints, for each code file the branch changed, whether it has a **plain half
with tests** (the engine-free build compiles it and a test names it), a plain half with no test, or is
**engine-only**. That is information for the tidy-up, not an error.

### 3. The structure rules

Five rules guard the shape of the code (`tools/work/rules/structure.mjs`); their numbers and the game's own names
are data in `tools/work/structure.txt`, today's offenders in `tools/work/structure-known.txt`:

| Rule | What it finds |
|---|---|
| `reader copy` | a switch's value (the number after the flag) read by its own copy of the reading code, not by the one shared reader |
| `switch test` | a class named by a switch with an experiment's issue that the engine-free build does not compile, or that no test in its module's test project names |
| `include size` | a shader include over a size limit, or grown by more than a set share on this branch |
| `shader line` | a line of shader code over a length limit |
| `look crossing` | inside one look's branch (`if (<look A> ...) { ... }`), a name of another look's |

The last is cheap on purpose: it reads the names each look is known by from the data file and looks only inside
an `if` whose condition names a look. It misses what it cannot tell cheaply.

`node tools/work/lint.mjs --structure-known` writes today's offenders afresh (the curator's, once, or when one is
fixed and its line should go).

### 4. What a prototype owes

`tools/work/prototypes.txt` holds one line a prototype that came back to the main line switched off:

    -cloud-fluff  #1518  #1541  2026-12-21

its switch, its experiment's issue, its tidy-up's issue, and the date it began. The lint reads only this file and
the switch table (`unity/Assets/Boat/Scripts/World/CommandLine.cs`), never the network:

- a switch registered with an experiment's issue must have a line (or be listed as no prototype in
  `tools/work/prototypes-known.txt`: today's measuring switches and others, a list that may only shrink);
- a listed switch must still be in the switch table, with the same experiment's issue, and off by default
  (its default's text begins `off` or `unset`);
- so the switch cannot be turned on by default, and its code cannot lose its switch, until the tidy-up is done and
  its line taken out (by the tidy-up's own task, which closes its issue).

`node tools/work/prototypes.mjs list` prints the lines as "prototypes in this release, off by default" (the
release tool prints the same, `tools/make/release.mjs`); `node tools/work/prototypes.mjs daily` prints one line a daily
report can carry: how many are owed and how old the oldest is, and how many of the merge's checks need the engine.

### And: round times

`node tools/work/rounds.mjs [branch]` reads a prototype line's commits whose subjects are `#<issue> round <n>` and
prints each round's minutes since the one before, the median, and flags:

- a round over 30 minutes;
- a median that has doubled against the branch's first five rounds.

For where the time goes, the tools that build (`tools/make/compile.mjs`, `tools/make/build.mjs`), take pictures
(`tools/views/views.mjs`, `tools/views/sky.mjs`, `tools/views/shots.mjs`, `tools/check/golden.mjs`) and the merge's
checks each add one line to an ignored log, `unity/Builds/steps.log` (`tools/lib/steps.mjs`): when, the tool, its
part (build, measure or check), seconds, branch and commit. When the log is there, `rounds.mjs` splits each round
into its three parts: **build** (compiling), **measure** (pictures, checks) and **learn** (the wait from the last
tool line to the next round's first commit or tool line, the time you spent looking and deciding), and sums each
part, so the slow part shows. `node tools/work/rounds.mjs --checks` prints the merge's checks, how many need the
engine and how many run without it, with seconds each from the log.

Baseline (2026-12-22, `look/sky-rounds`): rounds landed 6 to 15 minutes apart.

## Setting it up in another repository

You need Node 18 or later and git. None of it needs the game engine.

1. **Copy the plain pieces**, which name nothing of this game:
   - `tools/lib/prototype.mjs`: the prototype line's name, the owed file's reading and rules, the rounds' sums and
     the relaxed or full split of findings;
   - `tools/lib/steps.mjs`: the step log (one line a tool run);
   - `tools/work/rules/structure.mjs`: the five structure rules, each a function given the files and the settings;
   - `tools/work/rounds.mjs`: the round times;
   - and their tests, `tools/lib/prototype.test.mjs`, `tools/lib/steps.test.mjs`,
     `tools/work/rules/structure.test.mjs`, `tools/work/rounds.test.mjs`.
2. **Write your settings as data**: a `structure.txt` like `tools/work/structure.txt` (the limits, the shared
   reader's file and the copy's pattern, where a module's tests live, the looks' names), a `prototypes.txt` (empty to
   begin) and a known list (empty, or written by your lint's `--structure-known`).
3. **Call the rules from your lint.** Read the branch (`git rev-parse --abbrev-ref HEAD`), decide the mode with
   `modeFor(branch, argv)`, run the structure rules, and hand the findings to `split(findings, known, mode)`: it
   gives back errors and warnings. In prototype mode print the mode in the first line. Run `owedFindings` on your
   switch table and `prototypes.txt`: those are errors in both modes.
4. **Make your merge run the full lint** (`--full`), whatever the branch.
5. **Log the slow steps**: wrap each build, picture and check tool's run with `logStep({ tool, part, seconds })`
   from `tools/lib/steps.mjs`, and keep the log out of git.
6. **Name rounds in commits**: `#<issue> round <n>: what changed`. Then `node tools/work/rounds.mjs look/<branch>`.

The commands, in the order a try uses them:

    git switch -c look/1518-fluffier-clouds origin/develop
    # change, build, look; commit each round:
    git commit -am "#1518 round 1: billows at three sizes"
    node tools/work/lint.mjs                  # prototype mode: structure rules warn
    node tools/work/rounds.mjs                # how long each round took, and where the time went
    # judged good: add its line to tools/work/prototypes.txt, the switch off by default
    node tools/work/lint.mjs --full           # what the merge will say
    node tools/work/merge.mjs look/1518-fluffier-clouds "the fluffier clouds, off by default" --trailer "Key: value"
    # later, the tidy-up's task tidies the code and takes the line out; only then may the switch go on by default

## Rule of thumb for a new check

Write it against the plain, engine-free code first: it runs in seconds on any machine, in every round and on every
push. A check that needs the editor or a built game runs only where those are, slower and less often; if it truly
needs the engine (a picture, a frame time, the engine's own physics), say why in the first line of its tool.
