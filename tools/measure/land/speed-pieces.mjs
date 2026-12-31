#!/usr/bin/env node
// Every speed piece of the fourth play build timed by itself, all from one build (brief 613): home's village with everything on, then once more for each piece with that one put back to the way before, then all of them back, then everything on again to see how far two runs differ. A table of frames and of the card's, the render thread's and the main thread's ms; --castle asks the castle town's four places instead, --evening home at 21 h. Two to three minutes a run; the graphics lock is home-try's.
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const pieces = [
  ['the grass by its map', '-no-grass-map'],
  ['only what the sun, the moon or the fire meets throws shade', '-shade-all-day'],
  ['only the houses in the picture', '-village-whole'],
  ['what is solid laid first', '-no-depth-first'],
  ['shade in corners at half size', '-corners-whole'],
  ['people\'s shade by a third', '-people-shade-whole'],
  ['far trees cut to their outline and drawn more plainly', '-tree-cards-whole'],
  ['plants in one call a look', '-plants-apart'],
];

export const runs = () => [['everything on', []], ...pieces.map(([what, flag]) => [`without: ${what}`, [flag]]), ['without all of them', pieces.map((p) => p[1])], ['everything on, again', []]];

export function timesOf(line) {
  const m = line.match(/FPS ([\w-]+): ([\d.]+) frames a second/);
  if (!m) return null;
  const ms = (what) => line.match(new RegExp(`${what} ([\\d.]+)`))?.[1] ?? '';
  return { place: m[1], frames: m[2], card: ms('the graphics card'), render: ms('the render thread'), main: ms('the main thread') };
}

function main() {
  const args = process.argv.slice(2), own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const here = path.dirname(fileURLToPath(import.meta.url)), place = ['castle', 'evening'].find((p) => args.includes(`--${p}`)) ?? 'home';
  if (args.includes(`--${place}`)) args.splice(args.indexOf(`--${place}`), 1);
  const folder = args.shift();
  if (!folder) { console.log('node tools/measure/land/speed-pieces.mjs <folder> [--castle | --evening] [--build <Boat.exe>] [--size 2560x1440] [-- <the start file\'s switches>]'); process.exit(1); }
  const file = path.join(here, `tries/${{ home: 'four-slow-home', castle: 'four-slow-castle', evening: 'home-evening' }[place]}.isle.txt`);
  let failed = false;
  console.log('| Run | Place | Frames | Card ms | Render thread ms | Main thread ms |\n|---|---|---|---|---|---|');
  for (const [k, [what, flags]] of runs().entries()) {
    const r = spawnSync(process.execPath, [path.join(here, 'home-try.mjs'), file, path.join(folder, `${k}`), '--minutes', '6', ...args, '--', ...own, ...flags], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'inherit'] });
    failed ||= r.status !== 0;
    for (const line of r.stdout.split('\n')) {
      const t = timesOf(line);
      if (t) console.log(`| ${what} ${flags.length === 1 ? `(\`${flags[0]}\`)` : ''} | ${t.place} | ${t.frames} | ${t.card} | ${t.render} | ${t.main} |`);
      else if (/Exception|Error|does NOT stand|stopped after/.test(line)) console.log(`${what}: ${line.trim()}`);
    }
  }
  process.exit(failed ? 1 : 0);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
