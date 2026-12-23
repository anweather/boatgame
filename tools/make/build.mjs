#!/usr/bin/env node
// Compiles and builds the player for this machine from the open Editor (Boat > Build Windows on the PC, Boat > Build Mac on the Mac), prints the result, and stamps a build that worked with the commit and version it was made from (build-stamp.json, which release.mjs checks).
import * as editor from '../lib/editor.mjs';
import { claim, clearRunInfo } from '../lib/driver.mjs';
import { here, root } from '../lib/machine.mjs';
import { alive } from '../lib/reopen.mjs';
import { clearStamp, stampOf, writeStamp } from '../lib/release-guards.mjs';
import { buildMark, buildSaid, buildWorked } from '../lib/tour.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = `node tools/make/build.mjs     (here: ${here.menu}, into ${here.folder})`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
onExit('build.mjs', 'build');

const longestMinutes = 60;

async function finished(began, pid) {
  for (;;) {
    try {
      await editor.ready({ seconds: 600 });
      return await editor.answers();
    } catch (e) {
      const minutes = Math.round((Date.now() - began) / 60000);
      if (minutes >= longestMinutes || !alive(pid)) throw e;
      console.log(`still building after ${minutes} min: a changed shader is compiled whole the first time, then kept`);
    }
  }
}

claim('build.mjs');
if (clearRunInfo()) console.log('removed a stray PerformanceTestRunInfo.json');
process.on('exit', () => clearRunInfo());
try {
  await editor.ready();
  await editor.refresh();
  const cs = await editor.compileErrors();
  if (cs.length) {
    for (const m of cs.slice(0, 8)) console.log(m);
    console.log(`NOT built: ${cs.length} C# error${cs.length === 1 ? '' : 's'} (above)`);
    process.exit(1);
  }
  const counts = new Map();
  for (const m of await editor.errors()) { const k = m.slice(0, 300); counts.set(k, (counts.get(k) ?? 0) + 1); }
  for (const [m, n] of [...counts].sort().slice(0, 5)) console.log(`${String(n).padStart(7)} ${m}`);
  const stamp = stampOf(root);
  clearStamp(here.folder);
  const mark = buildMark(Date.now());
  await editor.evaluate(`UnityEngine.Debug.Log("${mark}"); return 1;`);
  const began = Date.now(), pid = Number(editor.text(await editor.evaluate('return System.Diagnostics.Process.GetCurrentProcess().Id;')));
  await editor.menu(here.menu, 900);
  await finished(began, pid);
  const done = buildSaid(await editor.allLogs(), mark, here.name);
  console.log(done ? done.slice(0, 200) : `no "${here.name} build" line in the console since this build began: the build did not finish`);
  if (!buildWorked(done)) process.exit(1);
  writeStamp(here.folder, stamp);
  console.log(`stamped: the build is of ${stamp.commit.slice(0, 9)}, version ${stamp.version}${stamp.dirty ? ', with uncommitted changes (no release can ship it)' : ''}`);
  process.exit(0);
} catch (e) { editor.fail(e); }
