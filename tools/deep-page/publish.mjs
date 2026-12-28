// Puts the made page (tools/deep-page/out) on its own branch, pages/deep: one commit on top of what is there. Only that branch is written, and never over a version this clone has not fetched. Usage: node tools/deep-page/publish.mjs "<what changed>" [--dry].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), Branch = 'pages/deep', [said] = process.argv.slice(2);
if (!said || !existsSync(join(out, 'deep.json'))) throw new Error('usage: publish.mjs "<what changed>", after make.mjs');
const sizes = readdirSync(out, { recursive: true }).map((f) => statSync(join(out, f))).filter((s) => s.isFile()).map((s) => s.size), all = sizes.reduce((a, b) => a + b);
if (sizes.length > 250 || Math.max(...sizes) > 940000 || all > 45e6) throw new Error(`${sizes.length} files, ${(all / 1e6).toFixed(1)} MB, the largest ${Math.max(...sizes)} bytes: too much for a page`);
const work = mkdtempSync(join(tmpdir(), 'deep-page-')), message = join(work, 'message');
const git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
git(['add', '-A', '-f', '.']);
writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
git(['fetch', 'origin', Branch]);
const commit = git(['commit-tree', git(['write-tree']), '-p', git(['rev-parse', 'FETCH_HEAD']), '-F', message]);
console.log(`publish: ${commit.slice(0, 8)}, ${sizes.length} files, ${(all / 1e6).toFixed(1)} MB`);
if (!process.argv.includes('--dry')) git(['push', 'origin', `${commit}:refs/heads/${Branch}`]);
rmSync(work, { recursive: true });
