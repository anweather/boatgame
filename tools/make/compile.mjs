#!/usr/bin/env node
// Has the open Editor take in changed files and compile them and prints any C# errors; with "build" it then rebuilds the scene (Boat > Build Sailing Test). Ends with "compiled" either way: read what is above it.
import * as editor from '../lib/editor.mjs';
import { claim } from '../lib/driver.mjs';

const usage = 'node tools/make/compile.mjs [build]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

claim('compile.mjs');
try {
  await editor.ready();
  await editor.stopPlay();
  await editor.command('console clear');
  await editor.refresh();
  await editor.refresh();
  const cs = [...new Set((await editor.errors()).map((m) => m.split('\n')[0]).filter((m) => /error CS/i.test(m)))].sort();
  for (const m of cs.slice(0, 8)) console.log(m);
  if (args[0] === 'build') {
    const r = await editor.menu('Boat/Build Sailing Test', 600);
    console.log((r.out.trim().split('\n').pop() ?? '').slice(0, 40));
    await editor.ready();
  }
  await editor.answers();
  console.log('compiled');
} catch (e) { editor.fail(e); }
