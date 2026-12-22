#!/usr/bin/env node
// Runs the EditMode tests (tools/check/tests.cs) in the open Editor, a class at a time, and prints a line a test, then "all passed" or how many failed; exits 1 on a failure. By default only the classes the core does not build (dotnet test core runs those) and no [Category("Long")] test (T21); --all every class and test (but on macOS the long tests of the classes longLeftOutOn names, tools/lib/testset.mjs), --only A,B the classes named. Warns when the Editor has been up over 3 hours; gives up on a class quiet for 10 minutes.
import { readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { root, unityDir } from '../lib/machine.mjs';
import { coreClasses, chosen, pidOf, startedAt, hoursUp, longToo, longLeftOutOn } from '../lib/testset.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = `node tools/check/tests.mjs [--quiet] [--all] [--only Class,Class]
  default: the classes dotnet test core does not build (from core/Tests/Tests.csproj), long tests left out
  --all: every class and every long test, as the run was before T21; on macOS not the long tests of ${(longLeftOutOn.darwin ?? []).join(', ')} (the PC runs them)
  --only: the classes named (their long tests too)
  --quiet: only the failures and the counts`;
const args = process.argv.slice(2);
onExit('tests.mjs', 'check');
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const all = args.includes('--all');
const onlyAt = args.indexOf('--only');
const only = onlyAt >= 0 ? (args[onlyAt + 1] ?? '').split(',').filter(Boolean) : [];
const QuietMinutes = 10, UpHours = 3;

async function warnIfOld() {
  const r = await editor.run(['status', '--no-banner'], { timeoutSeconds: 30 });
  const pid = pidOf(r.out, unityDir);
  if (!pid) return null;
  const up = hoursUp(startedAt(pid));
  if (up !== null && up > UpHours) console.log(`warning: the Editor (pid ${pid}) has been up ${up.toFixed(1)} h; it slows over hours of driving: restart it first (node tools/make/reopen.mjs restart)`);
  return pid;
}

try {
  await editor.ready();
  await editor.answers();
  const pid = await warnIfOld();
  const code = readFileSync(path.join(root, 'tools', 'check', 'tests.cs'), 'utf8');
  const fill = (o, long, list) => code.replace('@@ONLY@@', o).replace('@@LONG@@', long).replace('@@LIST@@', list);
  const listed = editor.text(await editor.script(fill('', 'no', 'yes'), { timeoutSeconds: 120 })).split('\n').filter(Boolean).map((l) => l.split(' ')[0]);
  const core = coreClasses(readFileSync(path.join(root, 'core', 'Tests', 'Tests.csproj'), 'utf8'));
  const run = chosen(listed, core, { all, only });
  const longOf = (name) => (longToo(name, { all, only }) ? 'yes' : 'no');
  const shortHere = all && only.length === 0 ? run.filter((n) => longOf(n) === 'no') : [];
  console.log(`${run.length} of ${listed.length} classes${all || only.length ? '' : ` (the core runs ${listed.length - run.length})`}${all || only.length ? '' : ', long tests left out'}${shortHere.length ? `; long tests left out on ${process.platform} for ${shortHere.join(', ')}` : ''}`);
  const started = Date.now();
  let failed = 0;
  const counts = [];
  for (const name of run) {
    let out;
    try { out = editor.text(await editor.script(fill(name, longOf(name), 'no'), { timeoutSeconds: QuietMinutes * 60 })); }
    catch (e) {
      console.log(`FAIL ${name}: no answer in ${QuietMinutes} min (${e.message}); kill the Editor by its pid (${pid ?? 'unity status'}: taskkill //PID <pid> //F, or kill <pid>), then node tools/make/reopen.mjs open`);
      process.exit(1);
    }
    let shown = 0;
    for (const l of out.split('\n')) {
      if (l.startsWith('class ')) counts.push(l);
      else if (l.startsWith('FAIL ')) { failed++; shown++; console.log(l); }
      else if (l.startsWith('pass ') && !args.includes('--quiet')) console.log(l);
      else if (l.startsWith('  ') || (l && !/^(\d+ classes|all passed|\d+ failed)$/.test(l) && !l.startsWith('pass '))) console.log(l);
    }
    const said = Number(/^(\d+) failed$/m.exec(out)?.[1] ?? 0);
    if (said > shown || !/^(all passed|\d+ failed)$/m.test(out)) {
      console.log(`FAIL ${name}: ${said > shown ? `${said} failed but ${shown} FAIL lines came back` : 'no count came back'}; its whole answer:\n${out}`);
      failed += Math.max(1, said - shown);
    }
  }
  for (const c of counts) console.log(c);
  console.log(`${run.length} classes in ${((Date.now() - started) / 60000).toFixed(1)} min`);
  console.log(failed === 0 ? 'all passed' : `${failed} failed`);
  process.exit(failed === 0 ? 0 : 1);
} catch (e) { editor.fail(e); }
