// Makes the page of the third note (brief 351) in out/: the deep's own page as it was made (tools/deep-page/out; make that first), begun before the child. With --publish "<what changed>" puts out/ on its own branch, pages/the-third-note: one commit, no parent, never over a version this clone has not fetched. Usage: node tools/third-note/make.mjs [--publish "<what changed>"]
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), deep = join(here, '../deep-page'), out = join(here, 'out'), Branch = 'pages/the-third-note', at = process.argv.indexOf('--publish');
if (!existsSync(join(deep, 'out/deep.json'))) throw new Error('first: node tools/deep-page/make.mjs');
execFileSync(process.execPath, [join(deep, 'make.mjs'), '--page'], { stdio: 'inherit' });
rmSync(out, { recursive: true, force: true });
cpSync(join(deep, 'out'), out, { recursive: true });
cpSync(join(here, 'page/index.html'), join(out, 'index.html'));
const sizes = readdirSync(out, { recursive: true }).map((f) => statSync(join(out, f))).filter((s) => s.isFile()).map((s) => s.size), all = sizes.reduce((a, b) => a + b);
if (sizes.length > 250 || Math.max(...sizes) > 940000 || all > 45e6) throw new Error(`${sizes.length} files, ${(all / 1e6).toFixed(1)} MB: too much for a page`);
console.log(`the third note: ${sizes.length} files, ${(all / 1e6).toFixed(1)} MB`);
if (at > 0) {
  const work = mkdtempSync(join(tmpdir(), 'third-note-')), message = join(work, 'message'), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(message, `${process.argv[at + 1]}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', message]);
  git(['push', `--force-with-lease=refs/heads/${Branch}`, 'origin', `${commit}:refs/heads/${Branch}`]);
  rmSync(work, { recursive: true });
  console.log(`${Branch}: ${commit.slice(0, 8)}`);
}
