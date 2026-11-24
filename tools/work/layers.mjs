#!/usr/bin/env node
// Which layers a branch touches (T56, D20): the files changed since a base (the merge base with origin/u1-sailing-test by default) sorted into near, middle, far, sky and shared by tools/work/layers.txt, and the checks each layer needs; --all lists every file under unity/Assets/Boat/Scripts and Shaders with its layer; --commits <range> a line a commit. A file under unity/Assets/Boat/ in no row fails it (exit 1).
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readRows, sorted, checksFor, layerOf, Layers } from './rules/layers.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/work/layers.mjs [base]          the layers the branch's changes touch since base (default: the merge base with origin/u1-sailing-test) and their checks
node tools/work/layers.mjs --all            every file under unity/Assets/Boat/Scripts and Shaders with its layer, and the count of those in no row
node tools/work/layers.mjs --commits <a..b>  a line a commit: its subject and the layers it touched
node tools/work/layers.mjs --tasks <n> [rev]  the same for the last n task commits (not "docs:" or "backlog:") before rev (default origin/u1-sailing-test)`;
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 26 }).trim();
const rows = readRows(readFileSync(path.join(root, 'tools', 'work', 'layers.txt'), 'utf8'));
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

if (args[0] === '--all') {
  const files = git('ls-files', 'unity/Assets/Boat/Scripts', 'unity/Assets/Boat/Shaders').split('\n').filter((f) => /\.(cs|shader|hlsl|compute)$/.test(f));
  const s = sorted(files, rows);
  for (const f of files) console.log(`${(layerOf(f, rows).join(',') || 'NONE').padEnd(10)} ${f.slice('unity/Assets/Boat/'.length)}`);
  console.log(`${files.length} files: ${Layers.map((l) => `${s.by[l].length} ${l}`).join(', ')}; ${s.unlisted.length} in no row${s.unlisted.length ? `: ${s.unlisted.join(', ')}` : ''}`);
  process.exit(s.unlisted.length ? 1 : 0);
}

if (args[0] === '--commits' || args[0] === '--tasks') {
  let bad = 0;
  const list = args[0] === '--commits'
    ? git('log', '--reverse', '--format=%h %s', args[1]).split('\n').filter(Boolean)
    : git('log', '--first-parent', '--format=%h %s', args[2] ?? 'origin/u1-sailing-test').split('\n').filter((l) => l && !/^\w+ (docs|backlog):/.test(l)).slice(0, Number(args[1] ?? 10)).reverse();
  for (const line of list) {
    const [hash, ...subject] = line.split(' ');
    const s = sorted(git('show', '--name-only', '--format=', hash).split('\n').filter(Boolean), rows);
    bad += s.unlisted.length;
    console.log(`${hash} ${s.touched.join(', ') || '(no drawing: tools or docs only)'}${s.unlisted.length ? `; in no row: ${s.unlisted.join(', ')}` : ''} | ${subject.join(' ').slice(0, 90)}`);
  }
  process.exit(bad ? 1 : 0);
}

const base = args[0] ?? git('merge-base', 'HEAD', 'origin/u1-sailing-test');
const changed = [...new Set([...git('diff', '--name-only', base).split('\n'), ...git('ls-files', '--others', '--exclude-standard').split('\n')].filter(Boolean))];
const s = sorted(changed, rows);
console.log(`since ${base.slice(0, 10)}: ${changed.length} files changed`);
for (const l of Layers) if (s.by[l].length) console.log(`${l}: ${s.by[l].length} (${s.by[l].map((f) => path.basename(f)).slice(0, 8).join(', ')}${s.by[l].length > 8 ? ', ...' : ''})`);
if (s.outside.length) console.log(`outside the drawing (tools, docs, core): ${s.outside.length}`);
console.log(`layers touched: ${s.touched.join(', ') || 'none'}`);
for (const c of checksFor(s.touched)) console.log(`  check: ${c}`);
if (s.unlisted.length) { console.log(`in no row of tools/work/layers.txt: ${s.unlisted.join(', ')}: give each its layer`); process.exit(1); }
