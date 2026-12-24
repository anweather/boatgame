// Puts the made page (tools/world-page/out) on its own branch, pages/world: one commit with no parent, replaced by force each time, so that no history carries the engine. Only that branch is ever forced. It refuses a folder over 60 MB or without a page. Usage: node tools/world-page/publish.mjs "<what changed>" [--dry].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), out = join(root, 'tools/world-page/out'), Branch = 'pages/world', Most = 60e6;
const [said] = process.argv.slice(2);
if (!said || !existsSync(join(out, 'index.html'))) throw new Error('usage: publish.mjs "<what changed>", after make.mjs');
const size = (f) => (statSync(f).isDirectory() ? readdirSync(f).reduce((n, x) => n + size(join(f, x)), 0) : statSync(f).size), all = size(out);
if (all > Most) throw new Error(`the page is ${(all / 1e6).toFixed(1)} MB, over 60`);
const work = mkdtempSync(join(tmpdir(), 'world-page-')), index = join(work, 'index'), message = join(work, 'message');
const git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: index } }).trim();
git(['add', '-A', '-f', '.']);
const tree = git(['write-tree']);
writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
const commit = git(['commit-tree', tree, '-F', message]);
console.log(`publish: ${commit.slice(0, 8)}, ${(all / 1e6).toFixed(1)} MB`);
if (!process.argv.includes('--dry')) console.log(git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]));
rmSync(work, { recursive: true });
