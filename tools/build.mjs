#!/usr/bin/env node
// Compiles and builds the player for this machine from the open Editor (Boat > Build Windows on the PC, Boat > Build Mac on the Mac) and prints the result.
import * as editor from './lib/editor.mjs';
import { claim, clearRunInfo } from './lib/driver.mjs';
import { here } from './lib/machine.mjs';

const usage = `node tools/build.mjs     (here: ${here.menu}, into ${here.folder})`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

claim('build.mjs');
if (clearRunInfo()) console.log('removed a stray PerformanceTestRunInfo.json');
process.on('exit', () => clearRunInfo());
try {
  await editor.ready();
  await editor.refresh();
  const counts = new Map();
  for (const m of await editor.errors()) { const k = m.slice(0, 300); counts.set(k, (counts.get(k) ?? 0) + 1); }
  for (const [m, n] of [...counts].sort().slice(0, 5)) console.log(`${String(n).padStart(7)} ${m}`);
  await editor.menu(here.menu, 900);
  await editor.ready({ seconds: 600 });
  await editor.answers();
  const done = (await editor.allLogs()).filter((m) => m.includes(`${here.name} build`)).pop();
  console.log(done ? done.slice(0, 200) : `no "${here.name} build" line in the console: the build did not finish`);
  process.exit(done && done.includes('Succeeded') ? 0 : 1);
} catch (e) { editor.fail(e); }
