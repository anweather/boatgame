#!/usr/bin/env node
// Packs the Windows build (node tools/build.mjs first) into a zip and publishes it as a GitHub release of this commit: the version is WindowsBuild.Version, the stage (alpha, beta, or nothing) the argument. Everything must be committed and pushed. Releases are made on the PC.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, root } from './lib/machine.mjs';

const usage = 'node tools/release.mjs [alpha]        -> tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip';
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
if (!existsSync(here.game)) stop('no build: node tools/build.mjs first');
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

**New in 0.0.7**
- **The sea in a calm turns to glass.** The small waves and the foam die away through oily patches until only the long swell is left, and the sky, the clouds and the islands stand in the water. At night it is close to a mirror, with the stars in it as bright as above. In a dead calm the sail, the pennant, the smoke and a torch's flame hang still. **Shift+F9** takes you straight to a glass sea; press it again for dusk, then night.
- **Fog.** Now and then a fog bank drifts through the home waters, mostly round dawn and after rain: the sea closes in to 40 m at its thickest, the sun is a pale disc, and the village's fire glows through it.
- **Storms.** From home a storm is in sight about a third of the time, not all the time. Storms drift with the wind and turn aside or die before they reach home. A weak storm has no lightning and a great one flashes every few seconds, and a flash lights only its own cloud, so the rest of the sky no longer flickers.
- **A swell to steer by.** Out at sea a long swell runs from one quarter and turns only slowly, steep enough to feel under the raft, and the raft keeps its way through it.
- **The island.** Rocks, boulders and stones on the hills and beaches. A path winds up the hill from the village to a shrine at the top, and it is the quick way up: you walk faster on it than straight up the slope. Palms are drawn right and sit in the ground, darker at the foot with shade under their crowns. The sand is wet and shining where the waves reach, and takes your footprints until the sea washes them out.
- **Sandcastles.** Hold an empty hand on the sand to scoop a mound; let a mould (a small wooden tub by the dock and by the wreck) go on it to stamp a castle; walk through it to knock it down. The sea wears them away.
- **A torch to carry.** The dock's torches and the spares on the rack by the fire can be carried. They go out in water, die in the rain, and light again at the fire.
- **A raft tied at the dock rides out any storm.**
- **From the first playtest:** it is plain where the logs and the mast go on the raft's frame; you can run while carrying; Space jumps between the dock, the shore and a boat; aboard, the sail turns see-through near your eyes so you can see past it; wading sounds like wading, and waist-deep water no longer flips between wading and swimming; looking down, your own body looks right.

**New in 0.0.6**: a calm lagoon behind the reef, calms when the wind dies away, rays of light at sunrise and sunset, no freeze climbing aboard far from home, land and sea breezes.

**New in 0.0.5**: days of 20 minutes with storms and their warning signs, peace near home, surf, sound, the first trip's squall, washing up when lost, flax and the woven sail.

**The beginning**
- It opens on the whole screen (Alt+Enter makes it a window). Nothing is on the screen but the aim ring on things a hand can take; **F2 opens the debug panel**, which lists every key and has the buttons for playing together.
- WASD walk, Shift runs, Space or X jumps, mouse look. The left and right mouse buttons are your left and right hands: hold one to take hold of what you look at.
- The frame of a raft lies in the shallows in front of you. Four more logs lie round the island's shore, and the mast with its sail on the far side. Carry them to the frame, one at a time, and let go there: the logs first, then the mast. That is the raft.
- Take hold of the raft to climb aboard. What you hold decides what WASD does: the rope at the mast raises the sail (W), the tiller steers (A/D), an oar rows, the post at the bow lets the anchor go (W) and hauls it in (S).
- If the deck tips far enough with no hand on anything fixed, you slide off into the sea. Hold on.
- Steer for the smoke by day, the fire's light by night. The village has a dock.
- **To skip ahead: F6 the raft already built, F7 already at the village, F8 a storm far out at sea (hold on to something), F9 the open sea in fair weather, Shift F9 a glass calm** (or the buttons under the debug panel, F2). In a session they are the host's.

**In the water**
- Space at the boat's edge steps over the side; going forward, it is a dive.
- You swim with your head above the water; look down and swim to go under (a breath lasts half a minute).
- Take hold of a boat from the water and you hang on to its side: both hands and W haul you aboard. Someone aboard who takes hold of you pulls you up at once.

**Together**
- **Esc (or Start on a gamepad) opens the menu.** Play together: **Host online** gives a join code; a friend opens the same page, types it in the box and presses **Join**. (**Host on this network** and an address is for one network.)
- The menu also saves and loads (one save; in a session it is the host's), switches between the whole screen and a window, and leaves the game.
- Voices carry as far as a voice does (online sessions only). M mutes you. The speaking horn on each boat, held in a hand, carries much further.

**The test's own keys**
- **F10 takes a playtest note**: when something looks or plays wrong, press it. It saves a picture and a line about where you were and what was happening, in \`%USERPROFILE%\\AppData\\LocalLow\\DefaultCompany\\Boat\\notes\`.
- F2 the debug panel (it lists the rest), F3 frame times, F5 the day and the weather faster, Shift F5 the whole game faster, F4 back to normal, 9 0 the time of day.

Everything here is a first pass, and most of it has not been played by a person yet. The first crossing takes about six minutes; F7 skips it.
`);
const title = (stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + version;
execFileSync('gh', ['release', 'create', `v${name}`, zip, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...(stage ? ['--prerelease'] : [])], { cwd: root, stdio: 'inherit' });
