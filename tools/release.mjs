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

**New in 0.0.9**
- **Fixes from the first playtest.** A boat run up on the beach can be got off: in the shallows the oars push on the bottom as poles, and on foot with empty hands you shove a hull by walking into it. The sail no longer flips from side to side: it goes over only when the wind crosses it. The rudder stays where you leave it when you let go of the tiller or the keys. The stars rise in the east and set in the west, as the sun does. A storm's rain falls and slants with its own wind. The village fire's far glow is a small light in clear air (a soft ball only in haze). Far foam sits on the waves you see; far clouds are no longer streaked; far spray reads as mist, not grey balls. No even grey band along the horizon by day or under overcast, and no black gaps in the waves seen from the deck. The woven sail's mast holds in a strong wind, and sitting no longer races with the waves. After loading a save the raft is laid on the water as it is then, so nobody aboard is thrown into the sea.
- **Smoother.** The frame rate lost in 0.0.8 is won back: the spare rafts cost nothing while nobody uses them.
- **The canoe's outrigger, and the crossing to the forest island.** The village canoe now has a float lashed out to one side and cannot roll over; seated in it you hold on until it heels a long way. It is fit to make the crossing to the forest island.
- **Two rafts moored at the dock for a second player.** Two spare rafts lie tied at the village dock from the start. Walk aboard one and untie its rope, and it is yours: everyone sees it, and the save keeps it.
- **Hands on everything you hold.** Your hands sit on the tiller, the oars, the paddle and the ropes, and go hand over hand along a rope as you haul it.
- **Calm bodies when hurried.** Sitting together to hurry a passage, bodies, oars and paddles move at an easy pace instead of racing.
- **Sand that looks like sand, and moves.** Beaches carry the lines the waves leave, a soft step at the top of the wash, ripples in the wet sand and grain up close. Near you the sand gives: footprints press in, a scooped mound rises out of the hole dug round it, a keel ploughs a line.
- **Hands in the sand.** Crouch or sit (C) on sand with empty hands and look down: WASD moves your left hand, the mouse your right, and the mouse buttons close them for a handful to carry and pour.
- **The sea warns you.** More of the sea breaks white as the wind rises, and in a strong blow streaks of foam run down the wind.
- **F9 now takes you to the open sea where the storms come**, past the home waters, in the weather as it is there.
- **One storm worth watching.** From home a small storm is only a shower; one storm at a time stands up as a tall tower to watch, and the great storms lie out beyond the horizon, to be sailed to.
- **The village.** The dock is built of separate planks with gaps you see the sea through, on wet posts lashed with rope. The huts and the shelter have layered thatch with frayed edges that stir in the wind. The canoe's trestles and a new bench by the fire are built the same way, from one set of the village's own materials.
- **Plants and rocks.** On the home island, ferns under the palms, fallen palms, bushes (some in flower), screwpines on stilt roots, vines and sea grass on the sand, driftwood, weed and shells along the tide line. On the forest island, pines on the high ground, spruces in the damp valley and pale aspens, with bushes, ferns and young trees under them. Dark rock outcrops on the forest island's steep ground, scree under its cliffs, boulders on its black sand and stones in its stream; a few boulders on the home island's headlands.
- **Better sounds aboard:** an oar's dip is a splash, hauling the sail is rope through hands, and steps on the deck are wood, now and then with a creak.

**Known**
- A raft of your own that was tied up when you saved comes back untied after a load.
- The first time new plants come into view the game may pause for one frame.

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
