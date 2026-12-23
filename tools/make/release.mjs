#!/usr/bin/env node
// Packs the Windows build (node tools/make/build.mjs first) and publishes it as a GitHub release of this commit: the zip as before, and with Velopack (T87) the launcher beside the game, an installer, a full package, a delta against the release before it and the channel's feed. It refuses unless the build's stamp is of HEAD and the version released, the tree is clean, HEAD is on origin's copy of its branch, and for stable that branch is main (lib/release-guards.mjs); --dry-run says what it would tag and upload and touches nothing; --dry-run --feed packs a stand-in into a local feed. Releases are made on the PC.
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { builtHere, here, root } from '../lib/machine.mjs';
import { releaseGuards, stampName, versionIn } from '../lib/release-guards.mjs';
import * as updates from '../lib/updates.mjs';
import { releaseLines, readRows as owedPrototypes } from '../work/prototypes.mjs';

const usage = `node tools/make/release.mjs [alpha] [--channel stable|nightly] [--dry-run [--feed <folder>]] [--build <folder>] [--version <v>]
  alpha                    tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip, a pre-release (stable: the release a player's copy takes)
  --channel nightly        the nightly's build for players on the nightly channel: version <next>-nightly.<date>.<hhmm>,
                           its packages on the feed repository's one rolling release "nightly" (the last 5 kept)
  --dry-run                the release's checks, then what it would tag and upload; touches nothing (origin as last fetched)
  --dry-run --feed <dir>   a stand-in's rehearsal: pack into <dir> as the feed (a delta against the version before already
                           there), the launcher pointed at <dir>; no checks, publishes nothing
  --build <folder>         the game's folder (default ${builtHere ? path.relative(root, here.folder) : "this machine's, none here"}); it is copied, never changed
  --version <v>            the package's version (default WindowsBuild.Version, or the nightly's from it)
Before it publishes: the build's ${stampName} (written by build.mjs) names HEAD, or a commit with HEAD's very files, and the
version released; nothing uncommitted; HEAD on origin's copy of its branch; for stable the branch is main (D54) and the tag new.
The feed repository is ${updates.feedRepo} (tools/lib/updates.mjs, feedRepo): players' copies read its releases.`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const stop = (why) => { console.log(why); process.exit(1); };
const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
const valued = new Set(['--channel', '--feed', '--build', '--version']);
const positional = args.filter((a, i) => !a.startsWith('--') && !valued.has(args[i - 1]));
const stage = positional[0] ?? '';
const dryRun = args.includes('--dry-run');
const channel = flag('--channel') ?? 'stable';
const build = path.resolve(flag('--build') ?? here.folder);
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8' }).trim();
const gh = (...a) => execFileSync('gh', a, { cwd: root, encoding: 'utf8', maxBuffer: 1 << 26 }).trim();

if (!updates.channels.includes(channel)) stop(`no channel ${channel}: ${updates.channels.join(' or ')}`);
if (args.includes('--feed') && !dryRun) stop('--feed is for a dry run\'s rehearsal: --dry-run --feed <folder>');
const gameVersion = versionIn(root);
if (!gameVersion) stop('no version in WindowsBuild.cs');
const version = flag('--version') ?? (channel === 'nightly' ? updates.nightlyVersion(gameVersion) : gameVersion);
const name = version + (stage ? `-${stage}` : '');
const rehearsal = dryRun && args.includes('--feed');
const feedFolder = rehearsal ? path.resolve(flag('--feed') ?? stop('--dry-run --feed needs a folder')) : null;
if (!rehearsal) for (const l of releaseLines(owedPrototypes(root))) console.log(l);
if (!rehearsal) {
  const tag = channel === 'stable' ? `v${name}` : null;
  const checked = releaseGuards({ repo: root, build, channel, version, stampVersion: channel === 'nightly' ? gameVersion : version, tag, online: !dryRun });
  for (const n of checked.notes) console.log(`  note: ${n}`);
  if (checked.refusals.length) {
    console.log(`${dryRun ? 'this release would be refused' : 'not released'}: ${checked.refusals.length} thing${checked.refusals.length === 1 ? '' : 's'} to put right first`);
    for (const r of checked.refusals) console.log(`  - ${r}`);
    process.exit(1);
  }
  if (dryRun) {
    const ownFiles = channel === 'stable' ? `unity/Builds/Boat-${name}-windows.zip and ` : '';
    console.log(`dry run: the checks pass; nothing was packed, tagged or uploaded`);
    console.log(`  the build ${path.relative(root, build) || build} of ${checked.stamp.commit.slice(0, 9)}, version ${checked.stamp.version}`);
    if (channel === 'stable') console.log(`  would tag v${name} on ${checked.head.slice(0, 9)} (${checked.branch}), title "${(stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + gameVersion}"${stage ? ', a pre-release' : ''}`);
    else console.log(`  would add ${version} to the rolling release "nightly" on ${updates.feedRepo} (no tag)`);
    console.log(`  would upload ${ownFiles}the ${channel} packages of ${version} (full, a delta against the release before, Setup.exe, Portable.zip) and releases.${channel}.json to ${updates.feedRepo}`);
    process.exit(0);
  }
}
if (process.platform !== 'win32') stop('releases are of the Windows build and are made on the PC');
if (!existsSync(path.join(build, 'Boat.exe'))) stop(`no build at ${build}: node tools/make/build.mjs first`);
if (channel === 'stable') console.log(`before the user approves this release: node tools/check/golden.mjs release-sheet <the last release's tag>, every golden view then beside now on one sheet (T159)`);

const work = path.join(root, '.cache', 'update', `release-${name}-${channel}`);
rmSync(work, { recursive: true, force: true });
const staged = path.join(work, 'game');
cpSync(build, staged, { recursive: true, filter: (from) => !/DoNotShip/.test(path.basename(from)) && !['.tour-built', stampName].includes(path.basename(from)) });
updates.addLauncher(staged, dryRun ? feedFolder : `https://github.com/${updates.feedRepo}`);
const notes = path.join(work, 'release-notes.md');
writeNotes(notes);

if (dryRun) {
  const packed = updates.pack({ dir: staged, version, channel, out: feedFolder, notes, installers: path.join(feedFolder, 'installers'), quiet: false });
  console.log(`dry run: ${version} on ${channel} into ${feedFolder}`);
  console.log(`  full ${packed.full.file} ${mb(packed.full.size)} MB`);
  console.log(packed.delta ? `  delta ${packed.delta.file} ${mb(packed.delta.size)} MB` : '  no delta (no version before it in the feed)');
  console.log(`  the game folder ${mb(updates.folderBytes(staged))} MB; nothing published`);
  process.exit(0);
}

const packDir = path.join(work, 'pack');
mkdirSync(packDir, { recursive: true });
const base = channel === 'stable' ? stableBase() : nightlyBase();
const packed = updates.pack({ dir: staged, version, channel, out: packDir, notes, quiet: false });
if (base && !packed.delta) stop(`no delta was made from ${base}: nothing published`);
const own = updates.made(packDir, channel, version);
const files = [own.full, own.delta].filter(Boolean).map((f) => path.join(packDir, f.file));
for (const f of readdirSync(packDir).filter((f) => /-(Setup\.exe|Portable\.zip)$/.test(f))) files.push(path.join(packDir, f));
const feedFile = path.join(packDir, `releases.${channel}.json`);

if (channel === 'nightly') {
  publishNightly();
  process.exit(0);
}

const zip = path.join(root, 'unity', 'Builds', `Boat-${name}-windows.zip`);
rmSync(zip, { force: true });
execFileSync(here.python, ['-c', `import os, sys, zipfile
root = sys.argv[1]
with zipfile.ZipFile(sys.argv[2], 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for folder, dirs, files in os.walk(root):
        dirs[:] = [d for d in dirs if 'DoNotShip' not in d]
        for f in files:
            if f == sys.argv[3]:
                continue
            full = os.path.join(folder, f)
            z.write(full, os.path.join('Boat', os.path.relpath(full, root)))`, build, zip, stampName], { stdio: 'inherit' });
console.log(`unity/Builds/Boat-${name}-windows.zip ${Math.floor(statSync(zip).size / (1024 * 1024))} MB`);
const title = (stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + gameVersion;
const prerelease = stage ? ['--prerelease'] : [];
const codeRepo = gh('repo', 'view', '--json', 'nameWithOwner', '-q', '.nameWithOwner');
if (updates.feedRepo === codeRepo) {
  gh('release', 'create', `v${name}`, zip, ...files, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...prerelease);
} else {
  gh('release', 'create', `v${name}`, zip, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...prerelease);
  gh('release', 'create', `v${name}`, ...files, '-R', updates.feedRepo, '--title', title, '--notes-file', notes, ...prerelease);
}
gh('release', 'upload', `v${name}`, feedFile, '-R', updates.feedRepo, '--clobber');
console.log(`published v${name}: the zip, and for ${channel} ${files.map((f) => path.basename(f)).join(', ')} and releases.${channel}.json on ${updates.feedRepo}`);

function mb(bytes) { return (bytes / (1024 * 1024)).toFixed(2); }

function olderThan(a, b) {
  const pa = a.split(/[.-]/).slice(0, 3).map(Number);
  const pb = b.split(/[.-]/).slice(0, 3).map(Number);
  for (let i = 0; i < 3; i++) if (pa[i] !== pb[i]) return pa[i] < pb[i];
  return false;
}

function fetchBase(tag, entryVersion) {
  const listed = JSON.parse(gh('release', 'download', tag, '-R', updates.feedRepo, '-p', `releases.${channel}.json`, '-O', '-').replace(/^﻿/, ''));
  const full = listed.Assets.filter((a) => a.Type === 'Full' && (!entryVersion || a.Version === entryVersion)).at(-1);
  if (!full) stop(`${tag}'s releases.${channel}.json lists no full package`);
  gh('release', 'download', tag, '-R', updates.feedRepo, '-p', full.FileName, '-D', packDir);
  return listed;
}

function stableBase() {
  const tags = gh('api', `repos/${updates.feedRepo}/releases`, '--paginate', '--jq',
    `.[] | select(.draft | not) | select(any(.assets[]; .name == "releases.${channel}.json")) | .tag_name`).split('\n').filter(Boolean);
  const before = tags.map((t) => ({ t, v: /^v(\d+\.\d+\.\d+)/.exec(t)?.[1] })).filter((x) => x.v && olderThan(x.v, version))
    .sort((a, b) => (olderThan(a.v, b.v) ? 1 : -1))[0];
  if (!before) { console.log(`no published release before ${version} has releases.${channel}.json: a full package only`); return null; }
  const listed = fetchBase(before.t, before.v);
  writeFileSync(path.join(packDir, `releases.${channel}.json`), JSON.stringify({ Assets: listed.Assets.filter((a) => a.Type === 'Full' && a.Version === before.v) }));
  return before.t;
}

function nightlyBase() {
  let exists = true;
  try { gh('release', 'view', 'nightly', '-R', updates.feedRepo); } catch { exists = false; }
  if (!exists) {
    gh('release', 'create', 'nightly', '-R', updates.feedRepo, '--prerelease', '--title', 'Nightly', '--notes', 'Each night\'s build that passed its checks, for players on the nightly channel. Not a release.');
    return null;
  }
  let listed;
  try { listed = fetchBase('nightly'); } catch { return null; }
  writeFileSync(path.join(packDir, `releases.${channel}.json`), JSON.stringify(listed));
  return 'nightly';
}

function publishNightly() {
  const feed = updates.feedOf(packDir, channel);
  const versions = [...new Set(feed.Assets.map((a) => a.Version))];
  const keep = new Set(versions.slice(-5));
  feed.Assets = feed.Assets.filter((a) => keep.has(a.Version));
  writeFileSync(feedFile, JSON.stringify(feed));
  gh('release', 'upload', 'nightly', ...files, '-R', updates.feedRepo, '--clobber');
  gh('release', 'upload', 'nightly', feedFile, '-R', updates.feedRepo, '--clobber');
  const listedNames = new Set([...feed.Assets.map((a) => a.FileName), `releases.${channel}.json`, ...files.map((f) => path.basename(f))]);
  const held = gh('release', 'view', 'nightly', '-R', updates.feedRepo, '--json', 'assets', '-q', '.assets[].name').split('\n').filter(Boolean);
  for (const asset of held.filter((n) => !listedNames.has(n))) gh('release', 'delete-asset', 'nightly', asset, '-R', updates.feedRepo, '--yes');
  console.log(`published ${version} on the nightly channel: ${files.map((f) => path.basename(f)).join(', ')}; the feed keeps ${[...keep].join(', ')}`);
}

function writeNotes(notes) {
writeFileSync(notes, `You begin wrecked on a small island. Build a raft from what washed up, and sail to the smoke on the horizon: a village. Alone or with friends, with voices. Windows, 64-bit. Unzip and run \`Boat/Boat.exe\`.

**New in 0.0.13: fixes from playing 0.0.12**

*Smoother*
- The game no longer crashes as you quit it (see Known for the one exception).
- Fewer stalls and hitches: at the village, under the forest's trees, sailing over the reef, and when a storm comes in to the village. One slow moment no longer makes the next ones slow too, as the game catches up.
- The game makes about a third of the throwaway work it did each moment, so the short pauses that work caused come less often.

*The islands*
- Trees are solid: you can no longer walk, jump or fly through a trunk.
- The forest floor is dry, brown leaf litter instead of dark wet moss, and the bushes are leafy shrubs. A big forest tree's foot spreads into roots, and the tree tops rise and fall over the island as a real wood's do.
- Things you leave lying on land stay where you left them.
- A sandcastle sits on its heap as the waves wash the sand from under it.

*The boats*
- The raft's mast stands further forward, with its oars, rowing seat and anchor post moved to match.
- Every boat with oars has a rowing place: take hold of it and both hands go to the oars.
- The village canoe no longer fills with water in an ordinary crossing's wind; breaking crests pour in much less until a gale.
- The ladders on the ship's aftmost mast no longer pass through its sail, and climbing on and off a ladder, into the crow's nest and over the gangway is an eased step, not a sudden jump of the view.
- The sea anchor's line runs from the bow down into the water, where it pulls.
- Two rafts lashed together move as one boat, for everyone in the session, stay lashed when you save and load, and both hulls stop on the beach.
- A boat moved by the Debug page, or loaded, takes her sea anchor in first.
- The Debug page's ship by the dock now appears and can be boarded from a fresh start and after every one of its jumps.

*Saves*
- A save keeps every boat: where the canoe is, each raft's parts, which boats are lashed together, the water aboard and who is on which boat.
- A save this version cannot read is set aside beside the others, never deleted, and the menu says so.

*Together*
- A friend on another version cannot join by mistake: both are told which versions they have.
- A Debug page jump takes the whole crew along.
- Washed up with no shore near enough, you come to on the home beach by the dock.
- A second player sees the ship's pier, its gangway and the water in her hold, and walks aboard as the host does. A spare mast stepped by a second player stands for both. The pennants agree, and when a session ends the guest's day carries on where it was.

*The sea and the sky*
- The grey blur that sat over the horizon is gone.
- From high up the sea no longer shows a repeating pattern, nor the clouds straight lines; a storm's foam has no grid in it.
- In fog you can find home by ear: the dock's bell rings by itself, and the surf on the reef is heard from a fair way off.

*Controls*
- On a gamepad, each arm answers only its own side's trigger and bumper.
- For exploring: on a gamepad, both sticks clicked together start flying where you stand, and again stop it.

**Known**
- The first time you quit after installing this version, the game may still crash once (it is clearing a leftover from the old version). After that it should quit cleanly.
- The Debug page's "a storm in 10 minutes" freezes the game for about two seconds.
- When the weather changes, or a storm comes into view, there can still be a short hitch now and then: partly mended.
- Two lashed rafts run onto the reef have not been tried yet.
- After some of the Debug page's jumps the ship at her pier can be thrown about for a moment: being looked into.
- Streaming the sea anchor while the ship lies side-on to a great storm capsizes her.
- From high up (the crow's nest, or flying), the far sea at sunset can look smooth and streaky, with no waves.
- Generated islands are an early look behind the Debug page's switch, off by default.
- Arriving at a generated island (the gorge island, the city) can still stutter.
- The sinking sun's disc is a flat, dull circle, darker than the glare round it: being reworked.
- Swimming under the raft in a big swell, the view can dip into the logs for a moment.

**New in 0.0.12**: the ship at her own pier with a gangway, rope ladders up to the crow's nest, water in her hold, boats in the sea worked out anew with a sea anchor, smoother arrivals at generated islands, Unity's own analytics off.

**New in 0.0.11**: the ship moored off the dock as an early look (her tarred planks, three levels and her wheel), cleaner nights, generated islands as an early look behind a debug switch.

**New in 0.0.10**: huts you can walk into, everything built from one set of materials, islands shaping the swell and a storm's swell ahead of it, holding on in a gust, the pole star, the shelf of moulds and poured castles, more seen of each other together; a tied raft loads tied, islands come into view without a pause.

**New in 0.0.9**: fixes from the first playtest, the frame rate won back, the canoe's outrigger and the crossing to the forest island, two rafts moored at the dock for a second player, hands on everything you hold, calm bodies when hurried, sand that looks like sand and moves, hands in the sand, whitecaps, F9 to the stormy open sea, one storm worth watching, the plank dock and frayed thatch, plants and rocks on both islands.

**New in 0.0.8**: the forest island, timber and resin and a canoe built by the village, every island seen from far off on a smaller world, the wash up the beach, trees in the wind, storm seas in sets, sitting together to hurry a passage, a raft of your own.

**New in 0.0.7**: the sea in a calm turns to glass, fog, fewer and wandering storms, a swell to steer by, rocks, a hill path and shrine, wet sand and footprints, sandcastles, torches to carry, a raft safe at the dock.

**New in 0.0.6**: a calm lagoon behind the reef, calms when the wind dies away, rays of light at sunrise and sunset, no freeze climbing aboard far from home, land and sea breezes.

**New in 0.0.5**: days of 20 minutes with storms and their warning signs, peace near home, surf, sound, the first trip's squall, washing up when lost, flax and the woven sail.

**The beginning**
- It opens on the whole screen (Alt+Enter makes it a window). Nothing is on the screen but the aim ring on things a hand can take; **F2 opens the debug panel**, which lists every key and has the buttons for playing together.
- WASD walk, Shift runs, Space or X jumps, mouse look. The left and right mouse buttons are your left and right hands: hold one to take hold of what you look at.
- The frame of a raft lies in the shallows in front of you. Four more logs lie round the island's shore, and the mast with its sail on the far side. Carry them to the frame, one at a time, and let go there: the logs first, then the mast. That is the raft.
- Take hold of the raft to climb aboard. What you hold decides what WASD does: the rope at the mast raises the sail (W), the tiller steers (A/D), an oar rows, the post at the bow lets the anchor go (W) and hauls it in (S).
- If the deck tips far enough with no hand on anything fixed, you slide off into the sea. Hold on.
- Steer for the smoke by day, the fire's light by night. The village has a dock.
- **To skip ahead: F6 the raft already built, F7 already at the village, F8 a storm far out at sea (hold on to something), F9 the open sea where the storms come, Shift F9 a glass calm** (or the buttons under the debug panel, F2). In a session they are the host's.

**In the water**
- Space at the boat's edge steps over the side; going forward, it is a dive.
- You swim with your head above the water; look down and swim to go under (a breath lasts half a minute).
- Take hold of a boat from the water and you hang on to its side: both hands and W haul you aboard. Someone aboard who takes hold of you pulls you up at once.

**Together**
- **Esc (or Start on a gamepad) opens the menu.** Play together: **Host online** gives a join code; a friend opens the same page, types it in the box and presses **Join**. (**Host on this network** and an address is for one network.)
- The menu also saves and loads (one save; in a session it is the host's), switches between the whole screen and a window, and leaves the game.
- Voices carry as far as a voice does (online sessions only). M mutes you. The speaking horn on each boat, held in a hand, carries much further.

**The test's own keys**
- **F10 takes a playtest note**: when something looks or plays wrong, press it. It saves a picture and a line about where you were and what was happening, in \`%USERPROFILE%\\AppData\\LocalLow\\anweather\\Boat\\notes\`.
- F2 the debug panel (it lists the rest), F3 frame times, F5 the day and the weather faster, Shift F5 the whole game faster, F4 back to normal, 9 0 the time of day.

Everything here is a first pass, and most of it has not been played by a person yet. The first crossing takes about six minutes; F7 skips it.
`);
}
