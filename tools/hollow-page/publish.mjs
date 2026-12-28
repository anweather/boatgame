// Lays the made page (out/) on to its own branch, pages/hollow, or with --chair the chair's (out-chair/) on to pages/the-chair, as one commit with nothing before it; never any other branch. Usage: node tools/hollow-page/publish.mjs [--chair] "what changed".
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const args = process.argv.slice(2), chair = args.includes('--chair'), Branch = chair ? 'pages/the-chair' : 'pages/hollow', here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, chair ? 'out-chair' : 'out'), said = args.find((a) => a !== '--chair') ?? 'The hollow, to walk in';
const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), all = files.reduce((n, f) => n + statSync(f).size, 0);
if (files.length > 250 || all > 45e6 || files.some((f) => statSync(f).size > 940000)) throw new Error('too large for a page');
const work = mkdtempSync(join(tmpdir(), 'hollow-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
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
