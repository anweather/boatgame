#!/usr/bin/env node
// Has git refuse a commit that breaks the code's rules (tools/work/lint.mjs --staged) and put what the agent work behind each commit cost on it (tools/telemetry/install.mjs), in this clone and its working copies; git does not keep hooks in the repository, so each clone runs this once.
import { execFileSync } from 'node:child_process';
import { chmodSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { installCostHook } from '../telemetry/install.mjs';

if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log('node tools/work/lint-install.mjs [a name for this machine in the cost trailers]'); process.exit(0); }
const common = execFileSync('git', ['-C', root, 'rev-parse', '--git-common-dir'], { encoding: 'utf8' }).trim();
const hooks = path.resolve(root, common, 'hooks');
const hook = path.join(hooks, 'pre-commit');
mkdirSync(hooks, { recursive: true });
writeFileSync(hook, `#!/bin/sh
# The code's rules and the modules' health on every commit, the fast mode (tools/work/lint-install.mjs wrote this).
top="$(git rev-parse --show-toplevel)"
for lint in "$top/tools/work/lint.mjs" "$top/tools/lint.mjs"; do
  [ -f "$lint" ] && exec node "$lint" --staged >/dev/null
done
exit 0
`);
chmodSync(hook, 0o755);
console.log(`installed: ${hook}`);
const name = process.argv[2] && !process.argv[2].startsWith('-') ? process.argv[2] : undefined;
console.log(`installed: ${installCostHook(name)}`);
