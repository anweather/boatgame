#!/usr/bin/env node
// Sailing's quick run without Unity (T16): the .NET build of the game's own boat and sea code (core/Sailing, QuickRun) sails the first trip from the wreck to the village in the starting wind with the first trip's gust, steered as the scripted run steers; a raft coasting in a dead calm (B87); the swell's roll and pitch against heading and the raft's way in it (H02, B112); then each number beside the Unity run's (the scripted run's kept first crossing, tools/check/tour-quick.txt, and the Editor tools' last measured numbers) and how far apart. No Unity, no Editor: seconds to a minute or two.
import { readFileSync, existsSync } from 'node:fs';
import { availableParallelism } from 'node:os';
import path from 'node:path';
import * as core from '../lib/core.mjs';
import { root, here } from '../lib/machine.mjs';
import * as sailing from '../lib/sailing.mjs';

const usage = `node tools/check/sailing.mjs [trip] [calm] [swell] [way] [cross] [roll] [ship] [course] [oars] [weather] [limit] [lean] [today] [warns] [seas] [old] [reach] [cone] [table] [hull] [crests] [storm] [wheel] [--unity <kept file>] [--raw] [--one-process]
  the scenes (all four with none named): trip, the first crossing (the scripted run's scene 9); calm, coasting in a dead calm (B87); swell, roll and pitch by heading (H02); way, before the wind in the swell (B112); cross (only when named), the crossing to the forest island and back on seeds 1 to 3 in the village canoe paddled and sailed, paddled, and on the raft under the woven sail (B155: each home leg sets off when its out leg ends, as in play; the nine pairs side by side, a process each up to the machine's cores, about 20 minutes on 12, T32); roll (only when named), the village canoe seated and held at each heading to the swell, the wind's waves stilled and at level 2.5, beside canoe-roll.mjs in play (B202); ship (only when named), the ship laid in still water and let go from 40 degrees, then the ship and B247's sailed across, broad and running in a fresh wind for 10 minutes each (B260, about 4 minutes); course (only when named), the ship at 40, 90, 135 and 180 degrees off a fresh wind with each set of her sails, the wheel held where it balances her (found by a plain search), her heading's drift a minute over 5 minutes (averaged over 20 s to take out the waves' swing) and in the worst minute; lying still in a 1 m swell from five headings, the wheel centred; and her turn hard over at about 6 knots (B269, B270, about 10 minutes on 16 cores); ship also sails her with the wheel held (B270); oars (only when named), the ship rowed: one, two and three players in a calm, a turn and a stop by oars alone, rowed into a fresh wind and 40 degrees off it, rowed under sail, and the blades in the water in a 1 m swell (B273, about 2 minutes); weather (only when named), the ship in heavy weather: her roll in still water, roll and pitch lying, rowed and sailing in a 1 m swell, the fresh sea, a gale and a great storm, her heel under each sail set, when she ships water, puts her rail under or goes over, and what a walker feels (B277, about 8 minutes); limit (only when named), the ship's greatest speed in a strong wind, a gale and a storm under one sail and all three, her fresh-wind and rowing speeds, and her waterline (B278, about 2 minutes); lean (only when named), the ship's heel under one, two and three sails, across a fresh wind and a gale, the rail's first wetting, the water in through open ports and the lids' time shut (B280, about 3 minutes); today with weather: the ship as B278 left her; hull (only when named), the wind on her hull as far as her sails are down (B307): the ship's three speeds by the plan's measure, her turn hard over, one, two and three rowers into a fresh wind and 40 degrees off it, and the ship in a great storm for 12 minutes left beam-on with nobody pumping, beam-on and pumped, held head to sea and on her sea anchor with nobody pumping (about 25 minutes); crests (only when named), the dugout and the village canoe held at each heading to the swell for three minutes from six fresh starts a minute apart, the sail down: the wind's waves at level 2.5 with nobody bailing, and at level 3 with one bailing (B323); storm (only when named), the ship laid at 24 places and moments fixed by the seed in a great storm with its gusts and left 12 minutes beam-on with nobody pumping, beam-on with two at the pumps, held head to sea and streamed on her sea anchor from beam-on: the share lost, the first, middle and last time, and her roll and the water coming aboard in the minutes before she goes (B338, about 30 minutes on 8 cores); wheel (only when named), the wheel steering the oars (B343): one, two and three rowers straight into a fresh wind by the kept line's measure and held 5 minutes after a minute by the helm and by a second player at the wheel (the knots, her heading's wander off the wind, the rudder's mean), one rower steering by his own oars and one with nobody steering, 40 degrees off, her speeds in a calm, her turns by oars alone and by oars and wheel, and her stop (about 8 minutes on 4 cores)
  --one-process: cross's pairs in the one process, one after another, as before T32 (about 78 minutes)
  --unity: the scripted run's kept lines to set beside (default this machine's tools/tour-quick*.txt); --raw: the core's lines only`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const at = args.indexOf('--unity');
const keptArg = at >= 0 ? args[at + 1] : null;
const scenes = args.filter((a, i) => !a.startsWith('--') && (at < 0 || i !== at + 1));
const kept = keptArg ? path.resolve(keptArg) : (() => { try { return here.tourQuick; } catch { return path.join(root, 'tools', 'check', 'tour-quick.txt'); } })();

try {
  const began = performance.now();
  core.build(core.sailingProject);
  const built = performance.now();
  const rest = scenes.filter((x) => x !== 'cross' || args.includes('--one-process'));
  const text = (rest.length || !scenes.length ? core.sail(rest) : '') + (scenes.includes('cross') && !args.includes('--one-process') ? await core.sailSideBySide(core.crossPairs()) : '');
  const took = (performance.now() - built) / 1000;
  console.log(text.trimEnd());
  console.log(`(the quick run without Unity took ${took.toFixed(1)} s on ${availableParallelism()} cores, and ${((built - began) / 1000).toFixed(1)} s to build)`);
  if (args.includes('--raw') || (scenes.length && scenes.every((x) => x === 'cross' || x === 'roll' || x === 'ship' || x === 'course' || x === 'oars' || x === 'weather' || x === 'limit' || x === 'lean' || x === 'today' || x === 'warns' || x === 'seas' || x === 'old' || x === 'reach' || x === 'cone' || x === 'table' || x === 'hull' || x === 'crests' || x === 'storm' || x === 'wheel'))) process.exit(0);
  const ours = sailing.core(text);
  const unityLine = existsSync(kept) ? readFileSync(kept, 'utf8').split('\n').find((l) => l.startsWith('9 the first crossing')) : null;
  console.log('');
  console.log(`Beside the Unity run (the first crossing from ${path.relative(root, kept)}; the calm from ${sailing.unityKept.calm.source}; the swell from ${sailing.unityKept.feel.source}; the way from ${sailing.unityKept.way.source}):`);
  if (unityLine) console.log(`Unity: ${unityLine}`);
  const list = sailing.rows(sailing.trip(unityLine), ours);
  console.log(sailing.table(list));
  const judged = list.filter((r) => r.judged && Number.isFinite(r.off));
  const over = judged.filter((r) => Math.abs(r.off) > sailing.within && !sailing.named[r.scene]);
  const known = judged.filter((r) => Math.abs(r.off) > sailing.within && sailing.named[r.scene]);
  const s = sailing.shape(ours.feel);
  if (s) console.log(`the swell's shape: roll abeam ${s.rollAbeamOverAhead.toFixed(2)} times roll ahead (Unity ${(sailing.unityKept.feel.abeam[0] / sailing.unityKept.feel.ahead[0]).toFixed(2)}), pitch ahead ${s.pitchAheadOverAbeam.toFixed(2)} and astern ${s.pitchAsternOverAbeam.toFixed(2)} times pitch abeam (Unity ${(sailing.unityKept.feel.ahead[2] / sailing.unityKept.feel.abeam[2]).toFixed(2)}, ${(sailing.unityKept.feel.astern[2] / sailing.unityKept.feel.abeam[2]).toFixed(2)})`);
  console.log(`times and speeds: ${judged.length - over.length - known.length} of ${judged.length} within 15% of the Unity run's${known.length ? `; ${known.length} over in the scenes named in docs/work/how-we-work.md (T20)` : ''}${over.length ? `; over: ${over.map((r) => `${r.scene}, ${r.what}`).join('; ')}` : ''}`);
} catch (e) {
  console.error(e instanceof core.CoreError ? e.message : e.stack);
  process.exit(1);
}
