#!/usr/bin/env node
// The grass by its map and as before it (brief 605, -no-grass-map), one after the other in the same build at four places: the frames a second and the card's time side by side, a picture of each beside them. About five minutes; the graphics lock is home-try's.
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const args = process.argv.slice(2), own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const folder = args.shift();
if (!folder) { console.log('node tools/measure/land/grass-both.mjs <folder> [--build <Boat.exe>] [--size 2560x1440] [-- <the game\'s own flags>]'); process.exit(1); }

const seen = {};
let failed = false;
for (const [way, flags] of [['now', []], ['before', ['-no-grass-map']]]) {
  const r = spawnSync(process.execPath, [path.join(here, 'home-try.mjs'), path.join(here, 'tries/grass.isle.txt'), path.join(folder, way), '--minutes', '6', ...args, '--', ...own, ...flags], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'inherit'] });
  failed ||= r.status !== 0;
  for (const line of r.stdout.split('\n')) {
    const m = line.match(/FPS ([\w-]+): ([\d.]+) frames a second.* the graphics card ([\d.]+)/);
    if (m) (seen[m[1]] ??= {})[way] = `${m[2]} frames, card ${m[3]} ms`;
    else if (/Exception|Error|does NOT stand|stopped after/.test(line)) console.log(`${way}: ${line.trim()}`);
  }
}
console.log('| Place | before | now |\n|---|---|---|');
for (const [place, r] of Object.entries(seen)) console.log(`| ${place} | ${r.before ?? 'none'} | ${r.now ?? 'none'} |`);
process.exit(failed || Object.keys(seen).length < 5 ? 1 : 0);
