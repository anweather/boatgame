#!/usr/bin/env node
// Runs the EditMode tests (tools/tests.cs) in the open Editor and prints a line a test, then "all passed" or how many failed; exits 1 on a failure.
import { readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { root } from './lib/machine.mjs';

const usage = 'node tools/tests.mjs [--quiet]   (--quiet: only the failures and the last line)';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

try {
  await editor.ready();
  await editor.answers();
  const code = readFileSync(path.join(root, 'tools', 'tests.cs'), 'utf8');
  const out = editor.text(await editor.script(code, { timeoutSeconds: 1200 }));
  const lines = out.split('\n');
  for (const l of lines) if (!args.includes('--quiet') || !l.startsWith('pass ')) console.log(l);
  process.exit(lines.at(-1) === 'all passed' ? 0 : 1);
} catch (e) { editor.fail(e); }
