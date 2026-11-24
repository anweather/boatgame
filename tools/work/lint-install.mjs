#!/usr/bin/env node
// Has git refuse a commit that breaks the code's rules (tools/lint.mjs --staged), in this clone and its working copies; git does not keep hooks in the repository, so each clone runs this once.
import { execFileSync } from 'node:child_process';
import { chmodSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { root } from './lib/machine.mjs';

if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log('node tools/lint-install.mjs'); process.exit(0); }
const common = execFileSync('git', ['-C', root, 'rev-parse', '--git-common-dir'], { encoding: 'utf8' }).trim();
const hooks = path.resolve(root, common, 'hooks');
const hook = path.join(hooks, 'pre-commit');
mkdirSync(hooks, { recursive: true });
writeFileSync(hook, `#!/bin/sh
# The code's rules on every commit (tools/lint-install.mjs wrote this).
top="$(git rev-parse --show-toplevel)"
[ -f "$top/tools/lint.mjs" ] || exit 0
exec node "$top/tools/lint.mjs" --staged >/dev/null
`);
chmodSync(hook, 0o755);
console.log(`installed: ${hook}`);
