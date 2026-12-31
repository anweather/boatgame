#!/usr/bin/env node
// The litter a second, the sweeps a minute and the longest frame at home by day, in the great city nearest home, in the castle town and on the open sea, of one build or of two side by side, on one line: a scripted player stands forty seconds in each (land/tries/litter.isle.txt, Measure/LitterTold.cs).
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { litterLine, litterRead, notCounted } from '../lib/litter.mjs';
import { here, root } from '../lib/machine.mjs';

const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : ['-land-first', '-life-first', '-gravel-streams', '-river-to-follow', '-worn-valley', '-old-land', '-castle-town', '-castle-isle', '-dark-places', '-city-clothes', '-leading-marks', '-between-two', '-find-the-way', '-asks-that-send', '-sea-lion', '-high-clouds', '-clear-evening', '-no-stripes'];
const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : undefined; };
const before = flag('--before'), after = flag('--after') ?? here.game;
const folder = path.resolve(args[0] ?? path.join(root, 'unity', 'Builds', 'litter'));

function counted(name, build) {
  const out = path.join(folder, name), said = path.join(out, 'try.isle.said.txt');
  try {
    execFileSync(process.execPath, [path.join(root, 'tools/measure/land/home-try.mjs'), path.join(root, 'tools/measure/land/tries/litter.isle.txt'), out, '--minutes', '15', '--build', build, '--', ...own], { stdio: 'inherit' });
  } catch (e) { console.log(`the ${name} build's run ended with ${e.status}`); }
  const run = litterRead(existsSync(said) ? readFileSync(said, 'utf8') : '');
  if (notCounted(run).length) console.log(`NOT counted in the ${name} build: ${notCounted(run).join(', ')} (${said})`);
  return run;
}

const was = before && counted('before', path.resolve(before)), is = counted('after', path.resolve(after));
console.log(`\nLITTER ${was ? 'before > after: ' : ''}${litterLine(is, was)}`);
process.exit(notCounted(is).length || (was && notCounted(was).length) ? 1 : 0);
