// Makes the listening page of the city under the sea, whole, in out/: the page's own files, the score, its sounds (clips.mjs gathered them) and whose recordings they are cut from. With --publish "<what changed>" puts out/ on its own branch, pages/deep-by-ear: one commit with no parent, never over a version this clone has not fetched. Usage: node tools/deep-by-ear/make.mjs [--publish "<what changed>"]
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), Branch = 'pages/deep-by-ear', read = (f) => JSON.parse(readFileSync(f, 'utf8')), said = process.argv[process.argv.indexOf('--publish') + 1];
rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
copyFileSync(join(here, 'score.json'), join(out, 'score.json'));
const spec = read(join(root, 'docs/research/sound/deep.json')), town = read(join(root, 'docs/research/sound/cap-town.json')), names = (s, clips) => [...new Set(clips.flatMap((c) => c.from.map((f) => f[0])))].map((n) => s.recordings[n]);
const credits = [...names(spec, Object.values(spec.clips)), ...names(town, [town.clips.voices])].filter((r) => r.item).map(({ title, by, licence }) => ({ title, by, licence }));
writeFileSync(join(out, 'credits.json'), JSON.stringify(credits));
const sizes = readdirSync(out).map((f) => statSync(join(out, f)).size), all = sizes.reduce((a, b) => a + b);
if (sizes.length > 250 || Math.max(...sizes) > 940000 || all > 45e6) throw new Error('too much for a page');
console.log(`${sizes.length} files, ${(all / 1e6).toFixed(2)} MB`);
if (process.argv.includes('--publish')) {
  const work = mkdtempSync(join(tmpdir(), 'deep-by-ear-')), message = join(work, 'message'), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', message]);
  git(['push', `--force-with-lease=refs/heads/${Branch}`, 'origin', `${commit}:refs/heads/${Branch}`]);
  rmSync(work, { recursive: true });
  console.log(`${Branch}: ${commit.slice(0, 8)}`);
}
