#!/usr/bin/env node
// Compiles and builds the player for this machine from the open Editor (Boat > Build Windows on the PC, Boat > Build Mac on the Mac), prints the result, and stamps a build that worked with the commit and version it was made from (build-stamp.json, which release.mjs checks). A Windows build gets licences.txt beside Boat.exe (lib/licences.mjs) and loses the voices' library for ARM chips, which it cannot run (lib/leftout.mjs). It waits as long as Unity's log says a shader is still being compiled (lib/building.mjs).
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { claim, clearRunInfo } from '../lib/driver.mjs';
import { here, root } from '../lib/machine.mjs';
import { licenceRefusals, licencesName, licencesText } from '../lib/licences.mjs';
import { leaveOutArm } from '../lib/leftout.mjs';
import { clearStamp, stampOf, writeStamp } from '../lib/release-guards.mjs';
import { buildLooks, buildMark, buildSaid, buildWorked } from '../lib/tour.mjs';
import { onExit } from '../lib/steps.mjs';
import { builtOrQuiet, logSince, logSize } from '../lib/building.mjs';
import { alive } from '../lib/reopen.mjs';

const usage = `node tools/make/build.mjs [--single-looks] [--development]     (here: ${here.menu}, into ${here.folder})
    --single-looks: with the shaders that draw one new look of the sky or the sea without the others (-cloud-fluff alone) at its own cost; a build without them draws every mix of them too, by the shader that holds them all
    --development: a development build, the only kind that can record the shaders' forms (tools/measure/play/forms.mjs record); no release can ship it`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
const single = process.argv.includes('--single-looks'), development = process.argv.includes('--development');
onExit('build.mjs', 'build');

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
  const stamp = { ...stampOf(root), looks: single ? 'each by itself too' : 'none, all or mixed', ...(development ? { development } : {}) };
  clearStamp(here.folder);
  const mark = buildMark(Date.now());
  await editor.evaluate(`UnityEngine.Debug.Log("${mark}"); return 1;`);
  const log = editor.text(await editor.evaluate('return UnityEngine.Application.consoleLogPath;')), pid = Number(await editor.evaluate('return System.Diagnostics.Process.GetCurrentProcess().Id;')), from = logSize(log);
  await editor.evaluate(`UnityEditor.SessionState.SetBool(WindowsBuild.SingleLooksAsked, ${single}); UnityEditor.SessionState.SetBool(WindowsBuild.DevelopmentAsked, ${development}); return 1;`);
  let returned = false;
  const menu = editor.menu(here.menu, 900).then(() => { returned = true; });
  await builtOrQuiet({ ready: async () => returned && await editor.tryEvaluate('return 1;', { timeoutSeconds: 20 }) === 1, log: () => logSince(log, from), alive: () => alive(pid) });
  await menu;
  await editor.answers();
  const all = await editor.allLogs(), done = buildSaid(all, mark, here.name);
  const looks = buildLooks(all, mark, here.name);
  if (looks) console.log(looks);
  console.log(done ? done.slice(0, 200) : `no "${here.name} build" line in the console since this build began: the build did not finish`);
  if (!buildWorked(done)) process.exit(1);
  if (process.platform === 'win32') {
    console.log(leaveOutArm(here.folder));
    writeFileSync(path.join(here.folder, licencesName), licencesText(root));
    const unsaid = licenceRefusals(root, here.folder);
    console.log(unsaid.length ? `${licencesName} is NOT whole, and no release can ship this build:\n  ${unsaid.join('\n  ')}` : `${licencesName}: everything in the build is named`);
  }
  writeStamp(here.folder, stamp);
  console.log(`stamped: the build is of ${stamp.commit.slice(0, 9)}, version ${stamp.version}${stamp.dirty ? ', with uncommitted changes (no release can ship it)' : ''}, the new looks ${stamp.looks}${development ? ', a development build (no release can ship it)' : ''}`);
  process.exit(0);
} catch (e) { editor.fail(e); }
