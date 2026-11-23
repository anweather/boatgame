#!/usr/bin/env node
// Puts the cost trailers on every commit made in this clone (the prepare-commit-msg hook, which git does not keep in the repository, so each clone runs this once): Host-Time, Host-Tokens, Host-Context, Host-Tools from commit-cost.mjs.
import { execFileSync } from 'node:child_process';
import { chmodSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';

const usage = 'node tools/telemetry/install.mjs [a name for this machine, default boat-pc]';
const name = process.argv[2] ?? 'boat-pc';
if (name === '--help' || name === '-h') { console.log(usage); process.exit(0); }
const projectName = (folder) => folder.replace(/[:\\/ .]/g, '-');
const project = projectName(root);
const slashed = root.split(path.sep).join('/');
const common = execFileSync('git', ['-C', root, 'rev-parse', '--git-common-dir'], { encoding: 'utf8' }).trim();
const hooks = path.resolve(root, common, 'hooks');
const hook = path.join(hooks, 'prepare-commit-msg');
mkdirSync(hooks, { recursive: true });
writeFileSync(hook, `#!/bin/sh
# The work's cost on this commit (tools/telemetry/install.mjs wrote this). A merge or a squash keeps its own.
case "$2" in merge|squash) exit 0 ;; esac
COMMIT_COST_ROLE=Host COMMIT_COST_NAME=${name} COMMIT_COST_PROJECT=${project} \\
  node "${slashed}/tools/telemetry/commit-cost.mjs" "$1" || true
exit 0
`);
chmodSync(hook, 0o755);
console.log(`installed: ${hook} (project ${project}, name ${name})`);
