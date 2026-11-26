#!/usr/bin/env node
// Packs the Windows build (node tools/make/build.mjs first) into a zip and publishes it as a GitHub release of this commit: the version is WindowsBuild.Version, the stage (alpha, beta, or nothing) the argument. Everything must be committed and pushed. Releases are made on the PC.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, root } from '../lib/machine.mjs';

const usage = 'node tools/make/release.mjs [alpha]        -> tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip';
const stage = process.argv[2] ?? '';
if (stage === '--help' || stage === '-h') { console.log(usage); process.exit(0); }
const stop = (why) => { console.log(why); process.exit(1); };
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8' }).trim();

if (here.name !== 'Windows') stop('releases are of the Windows build and are made on the PC');
const version = /Version = "([^"]*)"/.exec(readFileSync(path.join(root, 'unity', 'Assets', 'Boat', 'Editor', 'WindowsBuild.cs'), 'utf8'))?.[1];
if (!version) stop('no version in WindowsBuild.cs');
const name = version + (stage ? `-${stage}` : '');
if (git('status', '--porcelain')) stop('uncommitted changes: commit and push first');
let upstream = '';
try { upstream = git('rev-parse', '@{u}'); } catch { }
if (git('rev-parse', 'HEAD') !== upstream) stop('this commit is not pushed');
if (!existsSync(here.game)) stop('no build: node tools/make/build.mjs first');
const zip = path.join(root, 'unity', 'Builds', `Boat-${name}-windows.zip`);
rmSync(zip, { force: true });
execFileSync(here.python, ['-c', `import os, sys, zipfile
root = sys.argv[1]
with zipfile.ZipFile(sys.argv[2], 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for folder, dirs, files in os.walk(root):
        dirs[:] = [d for d in dirs if 'DoNotShip' not in d]
        for f in files:
            full = os.path.join(folder, f)
            z.write(full, os.path.join('Boat', os.path.relpath(full, root)))`, here.folder, zip], { stdio: 'inherit' });
console.log(`unity/Builds/Boat-${name}-windows.zip ${Math.floor(statSync(zip).size / (1024 * 1024))} MB`);
const notes = path.join(root, 'unity', 'Builds', 'release-notes.md');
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
const title = (stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + version;
execFileSync('gh', ['release', 'create', `v${name}`, zip, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...(stage ? ['--prerelease'] : [])], { cwd: root, stdio: 'inherit' });
