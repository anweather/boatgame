// What the rule against components that decide would have said of the last commits that touched the game (tools/work/rules/deciding.mjs), before anybody is held to it: `node tools/work/rules/deciding-replay.mjs [commits, 400] [--from <commit>] [--at <clone>] [--json <file>]`. A merge brings nothing of its own and is left out, and so is where a clone's kept history begins, a commit that seems to add everything.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { decidingFindings, splitComponents, watched } from './deciding.mjs';

const args = process.argv.slice(2), root = args.includes('--at') ? args[args.indexOf('--at') + 1] : join(dirname(fileURLToPath(import.meta.url)), '../../..'), from = args.includes('--from') ? args[args.indexOf('--from') + 1] : 'HEAD', most = Number(args.find((a) => /^\d+$/.test(a)) ?? 400);
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 30 });
const edge = existsSync(join(root, '.git/shallow')) ? readFileSync(join(root, '.git/shallow'), 'utf8').trim().split('\n').map((c) => `^${c}`) : [];
const log = git('log', '--no-merges', `-${most}`, '--format=%x01%h %s', '-p', '--unified=0', '-M', '--diff-filter=AMR', from, ...edge, '--', 'unity/Assets/Boat/Scripts/*.cs').split('\x01').slice(1);
const total = git('log', '--no-merges', `-${most}`, '--format=%h', from, ...edge, '--', 'unity/').trim().split('\n').length;
const texts = new Map(), want = [];
const split = splitComponents(git('grep', '-lE', 'partial class', 'HEAD', '--', 'unity/Assets/Boat/Scripts').trim().split('\n').map((f) => git('show', f)));
const all = [], commits = [];
for (const one of log) {
  const [head] = one.split('\n', 1), id = head.split(' ')[0], added = new Map(), fresh = new Set(), old = new Map();
  let path = null, was = null, isNew = false;
  for (const row of one.split('\n')) {
    if (row.startsWith('diff --git')) { path = null; isNew = false; }
    else if (row.startsWith('new file')) isNew = true;
    else if (row.startsWith('--- ')) was = row.startsWith('--- a/') ? row.slice(6) : null;
    else if (row.startsWith('+++ b/')) { path = watched(row.slice(6)) ? row.slice(6) : null; if (path) { added.set(path, new Set()); old.set(path, was); if (isNew) fresh.add(path); } }
    const hunk = path && /^@@ -\S+ \+(\d+)(?:,(\d+))?/.exec(row);
    if (hunk) for (let l = +hunk[1], n = l + (hunk[2] === undefined ? 1 : +hunk[2]); l < n; l++) added.get(path).add(l);
  }
  commits.push({ id, head, added, fresh, old });
  for (const p of added.keys()) want.push(`${id}:${p}`, ...(old.get(p) ? [`${id}^:${old.get(p)}`] : []));
}
const held = execFileSync('git', ['-C', root, 'cat-file', '--batch'], { input: want.join('\n') + '\n', maxBuffer: 1 << 30 });
let at = 0;
for (const w of want) {
  const end = held.indexOf(10, at), size = Number(held.toString('utf8', at, end).split(' ')[2]);
  texts.set(w, held.toString('utf8', end + 1, end + 1 + size));
  at = end + size + 2;
}
for (const { id, head, added, fresh, old } of commits) {
  const files = [...added].map(([p, lines]) => ({ path: p, text: texts.get(`${id}:${p}`), added: lines, before: () => texts.get(`${id}^:${old.get(p)}`) ?? '' }));
  const found = decidingFindings(files, split);
  if (found.length) all.push({ commit: id, said: head.slice(id.length + 1), found: found.map((f) => ({ ...f, fresh: fresh.has(f.path), text: files.find((x) => x.path === f.path).text.split('\n')[f.line - 1].trim() })) });
}
const kinds = {};
for (const c of all) for (const f of c.found) kinds[f.kind] = (kinds[f.kind] ?? 0) + 1;
console.log(`${total} commits; ${all.length} would have been refused, ${all.reduce((n, c) => n + c.found.length, 0)} lines: ${Object.entries(kinds).map(([k, n]) => `${k} ${n}`).join(', ')}`);
if (args.includes('--json')) writeFileSync(args[args.indexOf('--json') + 1], JSON.stringify(all, null, 1));
