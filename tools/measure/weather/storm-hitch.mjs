#!/usr/bin/env node
// A storm arriving at the village, judged in a build (B71): the build started as a player starts it with -storm-village (unity/Assets/Boat/Scripts/Play/StormArrival.cs): the raft tied at the dock, the village's first storm of a new world brought --lead seconds on (as measure/weather/pace.mjs village does in the Editor), and every frame timed until --after seconds past it; prints when each sign came, the slowest frame from the first sign to the end and each frame over 16.6 ms with the dearest of our parts in it. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, runGame, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/weather/storm-hitch.mjs <folder> [--lead 600] [--after 420] [--rounds 1] [--deed]
    the slowest frame from the first sign of the village's first storm to --after s past it, in a build; under 33 ms is the mark;
    --deed: the Debug page's "a storm in 10 minutes" pressed at the dock, its frame and the slowest in the 15 s after it (T94)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h') || !args[0]) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const lead = Number(flag('--lead', '600')), after = Number(flag('--after', '420')), rounds = Number(flag('--rounds', '1')), deed = args.includes('--deed');
if (!existsSync(here.game)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }
mkdirSync(folder, { recursive: true });
await take('storm-hitch.mjs');
let ok = true;
for (let r = 1; r <= rounds; r++) {
  const out = path.join(folder, `storm-${r}.txt`), log = path.join(folder, `storm-${r}.log`);
  rmSync(out, { force: true });
  await runGame(playing(oldGame, ['-screen-width', '2560', '-screen-height', '1440', '-screen-fullscreen', '0', '-logFile', log, '-storm-village', out, String(lead), String(after), ...(deed ? ['-storm-deed'] : [])]), { timeoutSeconds: lead + after + 900 });
  if (!existsSync(out)) { console.log(`round ${r}: no result (see ${log})`); ok = false; continue; }
  const text = readFileSync(out, 'utf8');
  console.log(`round ${r}:`);
  for (const l of text.split(/\r?\n/).filter(Boolean)) if (!l.startsWith('frames over')) console.log(`  ${l}`);
  if (deed) continue;
  const long = (text.split(/\r?\n/).find((l) => l.startsWith('frames over')) ?? '').split(' ').map((p) => p.match(/^([\d.]+):([\d.]+)(gc)?(.*)$/)).filter(Boolean).map((x) => ({ at: Number(x[1]), ms: Number(x[2]), gc: !!x[3], what: x[4] }));
  const byMinute = new Map();
  for (const f of long) byMinute.set(Math.floor(f.at / 60), (byMinute.get(Math.floor(f.at / 60)) ?? 0) + 1);
  console.log(`  frames over 16.6 ms, a minute at a time from the start: ${[...byMinute.entries()].map(([k, n]) => `${k}:${n}`).join(' ')}; over 33 ms ${long.filter((f) => f.ms > 33).length}, with the collector ${long.filter((f) => f.gc).length}`);
  for (const f of [...long].sort((a, b) => b.ms - a.ms).slice(0, 12)) console.log(`    ${f.ms.toFixed(1)} ms at ${f.at.toFixed(1)} s${f.gc ? ' (gc)' : ''} ${f.what}`);
  const m = text.match(/from the first sign to the end the slowest ([\d.]+) ms/);
  const slowest = m ? Number(m[1]) : NaN;
  if (!(slowest < 33)) ok = false;
  console.log(`  ${slowest < 33 ? 'ok  ' : 'NOT '} the slowest frame from the first sign ${Number.isFinite(slowest) ? `${slowest.toFixed(1)} ms` : 'not read'} (under 33)`);
}
if (deed) process.exit(0);
console.log(ok ? 'storm-hitch: smooth' : 'storm-hitch: NOT smooth');
process.exit(ok ? 0 : 1);
