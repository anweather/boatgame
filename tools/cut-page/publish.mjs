// Lays the made page (out/) on to its own branch, pages/island-cut-in-two, as one commit with nothing before it; never any other branch. Usage: node tools/cut-page/publish.mjs "what changed".
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const Branch = 'pages/island-cut-in-two', here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), said = process.argv[2] ?? 'The island cut in two, to sail and walk in';
const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), all = files.reduce((n, f) => n + statSync(f).size, 0);
if (files.length > 250 || all > 45e6 || files.some((f) => statSync(f).size > 940000)) throw new Error('too large for a page');
const work = mkdtempSync(join(tmpdir(), 'cut-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
git(['add', '-A', '-f', '.']);
const commit = git(['commit-tree', git(['write-tree']), '-m', `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`]);
let was = '';
try {
  was = git(['ls-remote', 'origin', `refs/heads/${Branch}`]).split(/\s/)[0];
} catch {
  was = '';
}
console.log(git(['push', `--force-with-lease=refs/heads/${Branch}:${was}`, 'origin', `${commit}:refs/heads/${Branch}`]) || `${Branch}: ${commit.slice(0, 9)}, ${files.length} files, ${(all / 1e6).toFixed(1)} MB`);
rmSync(work, { recursive: true });
