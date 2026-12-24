#!/usr/bin/env node
// How much of the game can be tried without Unity (browser first): module by module the lines that build without it (core/World) and those that run in the browser (tools/crossing/crosses.txt), and the components that decide the most, by how much and how often they change. `node tools/work/browser-first.mjs [--write]`. Kept in tools/work/browser-first.txt: a module's share of plain lines that run in the browser may only rise (the lint; the plain share is held by core-share.mjs); --write keeps a rise. The measurers, the network and the menu are left out of the whole.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { ProjectFile, coreFiles, counted, lineCount } from './core-share.mjs';
import { CrossesFile, namesIn } from './rules/crossing.mjs';
import { weighed } from './rules/deciding.mjs';
import { moduleOf, readMap } from './rules/modules.mjs';

export const KeptFile = 'tools/work/browser-first.txt';
const scripts = 'unity/Assets/Boat/Scripts/', glue = ['measure', 'net', 'menu', 'editor', 'tests'];
const share = (part, whole) => (whole ? Math.floor((1000 * part) / whole) / 10 : 0);

export function rowsOf(texts, plain, crossesText, mapText) {
  const map = readMap(mapText), on = namesIn(crossesText), by = new Map();
  for (const [path, text] of texts) {
    if (!counted(path)) continue;
    const module = moduleOf(path, map);
    if (!module) continue;
    if (!by.has(module)) by.set(module, { module, files: 0, plainFiles: 0, browserFiles: 0, lines: 0, plain: 0, browser: 0 });
    const row = by.get(module), n = lineCount(text), is = plain.has(path), runs = is && on.has(path.slice(scripts.length));
    row.files++;
    row.lines += n;
    if (is) { row.plainFiles++; row.plain += n; }
    if (runs) { row.browserFiles++; row.browser += n; }
  }
  for (const r of by.values()) r.share = share(r.browser, r.plain);
  return [...by.values()].sort((a, b) => a.module.localeCompare(b.module));
}

export const readKept = (text) => new Map(text.split(/\r?\n/).filter((l) => l.trim() && !l.startsWith('#')).map((l) => { const [m, n] = l.trim().split(/\s+/); return [m, Number(n)]; }));

export function fallen(rows, kept) {
  const errors = [], notes = [], now = new Map(rows.map((r) => [r.module, r]));
  for (const [module, was] of kept) {
    const is = now.get(module)?.share ?? 0;
    if (is < was) errors.push(`browser: of the ${module} module's plain lines ${is.toFixed(1)}% run in the browser, ${was.toFixed(1)}% before (${KeptFile}): make the new plain file cross (node tools/crossing/crossing.mjs <file> says the line that stops it), or the curator writes the number down with the reason`);
    else if (is > was) notes.push(`browser: of the ${module} module's plain lines ${is.toFixed(1)}% run in the browser now, ${was.toFixed(1)}% before (node tools/work/browser-first.mjs --write keeps it)`);
  }
  return { errors, notes };
}

export function whole(rows) {
  const sum = (k) => rows.filter((r) => !glue.includes(r.module)).reduce((n, r) => n + r[k], 0);
  return Object.fromEntries(['files', 'plainFiles', 'browserFiles', 'lines', 'plain', 'browser'].map((k) => [k, sum(k)]));
}

export const keptText = (rows) => [
  '# Of each module\'s plain C# lines (those core/World compiles), the per cent that run in the browser as they stand (tools/crossing/crosses.txt), rounded',
  '# down to a tenth. The lint fails a module that falls below its number; the numbers may only rise. Written by node tools/work/browser-first.mjs --write.',
  ...rows.filter((r) => r.plain > 0).map((r) => `${r.module} ${r.share.toFixed(1)}`), ''].join('\n');

export const deciders = (texts, changes, many = 20) => weighed([...texts].filter(([p]) => counted(p))).filter((d) => d.decides)
  .map((d) => ({ ...d, changes: d.paths.reduce((n, p) => n + (changes.get(p) ?? 0), 0) }))
  .sort((a, b) => b.decides * (b.changes + 1) - a.decides * (a.changes + 1)).slice(0, many);

function main() {
  const root = join(dirname(fileURLToPath(import.meta.url)), '../..'), git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 }), read = (p) => readFileSync(join(root, p), 'utf8');
  const paths = git('ls-files', '--cached', '--others', '--exclude-standard', scripts).split('\n').filter((p) => counted(p) && existsSync(join(root, p))), texts = new Map(paths.map((p) => [p, read(p)]));
  const rows = rowsOf(texts, coreFiles(read(ProjectFile), paths), read(CrossesFile), read('tools/work/modules.txt'));
  if (process.argv.includes('--write')) writeFileSync(join(root, KeptFile), keptText(rows));
  console.log(`${'module'.padEnd(14)} ${'files'.padStart(6)} ${'lines'.padStart(7)} ${'no Unity'.padStart(9)} ${'browser'.padStart(8)} ${'of plain'.padStart(9)}`);
  const say = (name, r) => console.log(`${name.padEnd(14)} ${String(r.files).padStart(6)} ${String(r.lines).padStart(7)} ${(share(r.plain, r.lines).toFixed(1) + '%').padStart(9)} ${(share(r.browser, r.lines).toFixed(1) + '%').padStart(8)} ${(share(r.browser, r.plain).toFixed(1) + '%').padStart(9)}`);
  for (const r of rows) say(r.module, r);
  const all = whole(rows);
  say('the game', all);
  console.log(`(without ${glue.slice(0, 3).join(', ')}: ${all.plainFiles} of ${all.files} files build without Unity, ${all.browserFiles} run in the browser)`);
  const edge = existsSync(join(root, '.git/shallow')) ? read('.git/shallow').trim().split('\n').map((c) => `^${c}`) : [], changes = new Map();
  for (const p of git('log', '--no-merges', '-600', '--format=', '--name-only', 'HEAD', ...edge, '--', scripts).split('\n')) if (p) changes.set(p, (changes.get(p) ?? 0) + 1);
  console.log('\nthe components that decide the most: choices by a number and sums that move something, and the changes to its files in the last 600 commits');
  for (const d of deciders(texts, changes)) console.log(`${String(d.decides).padStart(4)} choices ${String(d.changes).padStart(4)} changes ${String(d.lines).padStart(6)} lines  ${d.paths[0].slice(scripts.length)}${d.paths.length > 1 ? ` and ${d.paths.length - 1} more of it` : ''}`);
  const { errors } = fallen(rows, readKept(existsSync(join(root, KeptFile)) ? read(KeptFile) : ''));
  for (const e of errors) console.error('error: ' + e);
  if (errors.length) process.exitCode = 1;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
