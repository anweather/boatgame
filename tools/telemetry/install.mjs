#!/usr/bin/env node
// Puts the cost trailers on every commit made in this clone and its working copies (git's prepare-commit-msg hook, which git does not keep in the repository): tools/work/lint-install.mjs runs it beside the lint's hook, once a clone.
import { execFileSync } from 'node:child_process';
import { chmodSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';

export const hookText = (name) => `#!/bin/sh
# What the agent work behind this commit cost, as trailers (tools/telemetry/install.mjs wrote this); it never stops a commit.
[ "$2" = squash ] && exit 0
top="$(git rev-parse --show-toplevel)"
[ -f "$top/tools/telemetry/commit-cost.mjs" ] || exit 0
${name ? `COMMIT_COST_NAME=${name} ` : ''}node "$top/tools/telemetry/commit-cost.mjs" "$1" || true
exit 0
`;

export function installCostHook(name, repo = root) {
  const common = execFileSync('git', ['-C', repo, 'rev-parse', '--git-common-dir'], { encoding: 'utf8' }).trim();
  const hooks = path.resolve(repo, common, 'hooks');
  const hook = path.join(hooks, 'prepare-commit-msg');
  mkdirSync(hooks, { recursive: true });
  writeFileSync(hook, hookText(name));
  chmodSync(hook, 0o755);
  return hook;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const name = process.argv[2];
  if (name === '--help' || name === '-h') { console.log('node tools/telemetry/install.mjs [a name for this machine; default boat-pc on Windows, mac on a Mac, cloud in a cloud session, else the host name]'); process.exit(0); }
  console.log(`installed: ${installCostHook(name)}`);
}
