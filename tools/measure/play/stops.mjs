#!/usr/bin/env node
// Every picture over 25 ms while a scripted player walks the Valley Island's meadow and the castle town in the seed's own weather, some four minutes each, with what the game was doing in it; of one build, or of two one after the other. The walk is ../land/tries/stops.isle.txt. It takes the graphics lock.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { here, root } from '../../lib/machine.mjs';
import { places, stopsRead, stopsSaid } from '../../lib/stops.mjs';

const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : ['-land-first', '-life-first', '-gravel-streams', '-river-to-follow', '-torn-falls', '-worn-valley', '-old-land', '-castle-town', '-castle-isle', '-dark-places', '-city-clothes', '-leading-marks', '-between-two', '-find-the-way', '-asks-that-send', '-sea-lion', '-high-clouds', '-clouds-at-once', '-clear-evening', '-no-stripes', '-woods-at-dusk', '-first-evening'];
const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : undefined; };
const before = flag('--before'), after = flag('--after') ?? here.game, over = Number(flag('--over') ?? 25);
const folder = path.resolve(args[0] ?? path.join(root, 'unity', 'Builds', 'stops'));

function walk(name, build) {
  const out = path.join(folder, name), read = (f) => (existsSync(path.join(out, f)) ? readFileSync(path.join(out, f), 'utf8') : '');
  try {
    execFileSync(process.execPath, [path.join(root, 'tools/measure/land/home-try.mjs'), path.join(root, 'tools/measure/land/tries/stops.isle.txt'), out, '--minutes', '20', '--build', path.resolve(build), '--', '-frame-watch', String(over / 1000), ...own], { stdio: 'inherit' });
  } catch (e) { console.log(`the ${name} build's run ended with ${e.status}`); }
  const log = read('try.log');
  if (log && !/ real=[\d.]/.test(log) && /FRAME SLOW/.test(log)) console.log(`the ${name} build is older than this tool: its FRAME SLOW lines do not say their second, so none is counted below; read ${path.join(out, 'try.log')}`);
  return stopsRead(log, read('try.isle.said.txt'));
}

const was = before && walk('before', before), is = walk('after', after);
console.log(`\nevery picture over ${over} ms:`);
if (was) console.log(stopsSaid(was, 'before, '));
console.log(stopsSaid(is, was ? 'after, ' : ''));
process.exit(places.every((p) => is[p]) ? 0 : 1);
