// Puts the made page (tools/walk-page/out) on its own branch, pages/walk: one commit with no parent, replaced by force each time, so that no history carries the towns. Only that branch is ever forced, and never over a version this clone has not fetched: somebody else may have published. It refuses a folder over 115 MB, without a page or without one of the places in places.json. Usage: node tools/walk-page/publish.mjs "<what changed>" [--dry] [--sail (the whole page with the crossing in it, tools/walk-sail/out)] [--on-top (a commit on top of what is there, pushed without force; --over <the commit of pages/walk this page was laid over>, refused when another has come since)] [--page under (a page of its own, made from lists/under.json into out-under, on to pages/under: at most 45 MB, 250 files, 940,000 bytes a file; rumours: from tools/walk-rumours/out)].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), own = process.argv.includes('--page') ? process.argv[process.argv.indexOf('--page') + 1] : null, home = own === 'rumours' ? 'tools/walk-rumours' : null, out = join(root, home ? `${home}/out` : own ? `tools/walk-page/out-${own}` : process.argv.includes('--sail') ? 'tools/walk-sail/out' : 'tools/walk-page/out'), Branch = own ? `pages/${own}` : 'pages/walk', Most = own ? 45e6 : 115e6;
const [said] = process.argv.slice(2);
if (!said || !existsSync(join(out, 'index.html'))) throw new Error('usage: publish.mjs "<what changed>", after make.mjs');
const size = (f) => (statSync(f).isDirectory() ? readdirSync(f).reduce((n, x) => n + size(join(f, x)), 0) : statSync(f).size), all = size(out);
if (all > Most) throw new Error(`the page is ${(all / 1e6).toFixed(1)} MB, over ${Most / 1e6}`);
if (own) {
  if (own === 'walk') throw new Error('pages/walk is published whole, without --page');
  const files = readdirSync(out, { recursive: true, encoding: 'utf8' }).filter((f) => !statSync(join(out, f)).isDirectory()), large = files.filter((f) => statSync(join(out, f)).size > 940000);
  if (files.length > 250 || large.length) throw new Error(`${files.length} files (250 at most), over 940,000 bytes: ${large.join(', ') || 'none'}`);
}
const wanted = JSON.parse(readFileSync(join(root, home ? `${home}/rumours.json` : own ? `tools/walk-page/lists/${own}.json` : 'tools/walk-page/places.json'), 'utf8')).places.map((p) => p.key), listed = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.map((p) => p.key), missing = wanted.filter((k) => !listed.includes(k) || !existsSync(join(out, k, '0.json')));
if (missing.length) throw new Error(`not in the made page: ${missing.join(', ')}`);
const work = mkdtempSync(join(tmpdir(), 'walk-page-')), index = join(work, 'index'), message = join(work, 'message');
const git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: index } }).trim();
git(['add', '-A', '-f', '.']);
const tree = git(['write-tree']);
writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
const onTop = process.argv.includes('--on-top'), over = process.argv[process.argv.indexOf('--over') + 1], tip = onTop ? git(['rev-parse', `origin/${Branch}`]) : null;
if (onTop && !(process.argv.includes('--over') && over.length > 6 && tip.startsWith(over))) throw new Error(`${Branch} stands at ${tip.slice(0, 9)}: lay the page over that version, or somebody's work there is undone, then say so with --over ${tip.slice(0, 9)}`);
const commit = git(['commit-tree', tree, ...(onTop ? ['-p', `origin/${Branch}`] : []), '-F', message]);
console.log(`publish: ${commit.slice(0, 8)}, ${(all / 1e6).toFixed(1)} MB`);
if (!process.argv.includes('--dry')) console.log(git(['push', ...(onTop ? [] : [`--force-with-lease=refs/heads/${Branch}`]), 'origin', `${commit}:refs/heads/${Branch}`]));
rmSync(work, { recursive: true });
