// The island of pools as a page of its own (brief 419): from the made page (make.mjs --only the-pools) what that one place needs, into build/pools-page/, with its own name and opening; --publish "<what changed>" lays it on its own branch, pages/pools, as one commit with nothing before it, never any other branch. Usage: node tools/walk-page/pools-page.mjs [--publish "<what changed>"]
import { execFileSync } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), from = join(here, 'out'), out = join(here, 'build/pools-page'), Key = 'the-pools', Branch = 'pages/pools';
const Title = 'The Pools', Said = 'A raft, a white slope that warm water has built, and one way up: barefoot, from pool to pool, to the spring. Some ten minutes.';
const others = (f) => (/^(sound|letters)-/.test(f) && !f.startsWith(`sound-${Key}`)) || (f.endsWith('.jpg') && !['who.jpg', `${Key}.jpg`].includes(f));

rmSync(out, { recursive: true, force: true });
cpSync(from, out, { recursive: true, filter: (f) => f === from || dirname(f) !== from || !others(basename(f)) && (!statSync(f).isDirectory() || [Key, 'people', 'clouds'].includes(basename(f))) });
const list = JSON.parse(readFileSync(join(from, 'places.json'), 'utf8')), place = list.places.find((p) => p.key === Key);
writeFileSync(join(out, 'places.json'), JSON.stringify({ ...list, title: Title, said: Said, places: [{ ...place, leg: undefined }] }, null, 1));
const page = readFileSync(join(out, 'index.html'), 'utf8').replaceAll('From the Cay to the Evening Door', Title).replace(/(claude:search" content=")[^"]*/, `$1${Said}`);
writeFileSync(join(out, 'index.html'), page);
const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), all = files.reduce((n, f) => n + statSync(f).size, 0);
if (files.length > 250 || all > 45e6 || files.some((f) => statSync(f).size > 970000)) throw new Error(`too large for a page: ${files.length} files, ${(all / 1e6).toFixed(1)} MB`);
console.log(`pools-page: ${files.length} files, ${(all / 1e6).toFixed(1)} MB`);
if (process.argv.includes('--publish')) {
  const said = process.argv[process.argv.indexOf('--publish') + 1] ?? 'The island of pools, to sail to and climb', work = mkdtempSync(join(tmpdir(), 'pools-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  const commit = git(['commit-tree', git(['write-tree']), '-m', `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`]), was = git(['ls-remote', 'origin', `refs/heads/${Branch}`]).split(/\s/)[0];
  git(['push', `--force-with-lease=refs/heads/${Branch}:${was}`, 'origin', `${commit}:refs/heads/${Branch}`]);
  console.log(`${Branch}: ${commit.slice(0, 9)}`);
  rmSync(work, { recursive: true });
}
