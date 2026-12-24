// Makes the page to hear the peak by (into out/ beside this file): its own files, the walking page's sound.js, wind.js and rules.js as they are, the peak's sounds and its rough shape. `--publish "<what changed>"` puts it on pages/peak-by-ear, one commit with no parent, replaced each time; no other branch is ever touched, and never over a version this clone has not fetched. Usage: node tools/peak-by-ear/make.mjs [--publish "<what changed>"].
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), walk = join(root, 'tools/walk-page/page'), out = join(here, 'out'), Branch = 'pages/peak-by-ear', FileMost = 940000, Most = 45e6;
rmSync(out, { recursive: true, force: true });
mkdirSync(out);
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
for (const f of ['sound.js', 'wind.js', 'rules.js', ...readdirSync(walk).filter((f) => /^sound-peak(-\d+)?\.json$/.test(f))]) copyFileSync(join(walk, f), join(out, f));
copyFileSync(join(here, 'shape.json'), join(out, 'shape.json'));
writeFileSync(join(out, '.nojekyll'), '');
const sizes = readdirSync(out).map((f) => [f, statSync(join(out, f)).size]), all = sizes.reduce((n, [, s]) => n + s, 0), over = sizes.filter(([, s]) => s > FileMost);
if (over.length || all > Most) throw new Error(`too big: ${over.map(([f, s]) => `${f} ${s}`).join(', ')} (${(all / 1e6).toFixed(1)} MB in all)`);
console.log(`make: ${sizes.length} files, ${(all / 1e6).toFixed(2)} MB`);
const said = process.argv[process.argv.indexOf('--publish') + 1];
if (process.argv.includes('--publish')) {
  if (!said) throw new Error('say what changed');
  const work = mkdtempSync(join(tmpdir(), 'peak-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(git(['push', `--force-with-lease=refs/heads/${Branch}`, 'origin', `${commit}:refs/heads/${Branch}`]), `publish: ${commit.slice(0, 9)}`);
  rmSync(work, { recursive: true });
}
