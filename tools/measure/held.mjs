#!/usr/bin/env node
// What the built game holds in memory at home, at the near village, in the castle town, on the vastest worn island and at home again, of one build or of two side by side, in one table: a scripted player goes there and weighs each (land/tries/held.isle.txt, Measure/BenchMemory.cs; brief 649).
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { grew, heldRead, heldTable, notWeighed } from '../lib/held.mjs';
import { here, root } from '../lib/machine.mjs';

const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : ['-land-first', '-life-first', '-gravel-streams', '-river-to-follow', '-torn-falls', '-worn-valley', '-old-land', '-castle-town', '-castle-isle', '-dark-places', '-city-clothes', '-leading-marks', '-between-two', '-find-the-way', '-three-hours', '-sea-lion', '-high-clouds', '-clouds-at-once', '-clear-evening', '-no-stripes', '-woods-at-dusk', '-first-evening', '-last-boat', '-somebody-comes', '-our-shelf', '-first-hour'];
const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : undefined; };
const before = flag('--before'), after = flag('--after') ?? here.game;
const folder = path.resolve(args[0] ?? path.join(root, 'unity', 'Builds', 'held'));

function weighed(name, build) {
  const out = path.join(folder, name), said = path.join(out, 'try.isle.memory.txt');
  rmSync(said, { force: true });
  try {
    execFileSync(process.execPath, [path.join(root, 'tools/measure/land/home-try.mjs'), path.join(root, 'tools/measure/land/tries/held.isle.txt'), out, '--minutes', '20', '--build', build, '--', ...own], { stdio: 'inherit' });
  } catch (e) { console.log(`the ${name} build's run ended with ${e.status}`); }
  const run = heldRead(existsSync(said) ? readFileSync(said, 'utf8') : '');
  if (notWeighed(run).length) console.log(`NOT weighed in the ${name} build: ${notWeighed(run).join(', ')} (${said})`);
  return run;
}

const was = before && weighed('before', path.resolve(before)), is = weighed('after', path.resolve(after));
console.log(`\nHELD${was ? ', before > after' : ''}\n${heldTable(is, was)}`);
if (grew(is) !== undefined) console.log(`home the second time: ${grew(is) >= 0 ? '+' : ''}${grew(is).toFixed(0)} MB of C# (the islands between let go again)`);
process.exit(notWeighed(is).length || (was && notWeighed(was).length) ? 1 : 0);
