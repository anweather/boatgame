#!/usr/bin/env node
// Has the open Editor take in changed files and compile them; with "build" it then rebuilds the scene (Boat > Build Sailing Test). Ends with "compiled", or prints each C# error and ends "NOT compiled" and exits 1 (T98: it used to end "compiled" either way, and a second run with nothing changed found the console cleared of the error: now the Editor is asked whether its last compile failed, and compiles again to read the error).
import * as editor from '../lib/editor.mjs';
import { claim } from '../lib/driver.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = 'node tools/make/compile.mjs [build]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
onExit('compile.mjs', 'build');

claim('compile.mjs');
try {
  await editor.ready();
  await editor.stopPlay();
  await editor.command('console clear');
  await editor.refresh();
  await editor.refresh();
  const cs = await editor.compileErrors();
  for (const m of cs.slice(0, 8)) console.log(m);
  if (cs.length) {
    console.log(`NOT compiled: ${cs.length} C# error${cs.length === 1 ? '' : 's'} (above)`);
    process.exit(1);
  }
  if (args[0] === 'build') {
    const r = await editor.menu('Boat/Build Sailing Test', 600);
    console.log((r.out.trim().split('\n').pop() ?? '').slice(0, 40));
    await editor.ready();
  }
  await editor.answers();
  console.log('compiled');
} catch (e) { editor.fail(e); }
