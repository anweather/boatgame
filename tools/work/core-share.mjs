#!/usr/bin/env node
// The core's share of each module (R47): of the game's C# outside tests and Editor folders, by tools/work/modules.txt's module of each
// file, the lines core/World/World.csproj compiles (the plain-C# core, built and tested with no Unity). The shares are kept in
// tools/work/core-share.txt, which may only rise: the lint fails a module whose share falls below its kept number.
import { execFileSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap, moduleOf, boat } from './rules/modules.mjs';
import { gitReader } from '../lib/git-texts.mjs';

export const KeptFile = 'tools/work/core-share.txt';
export const ProjectFile = 'core/World/World.csproj';
const scripts = boat + 'Scripts/';

const usage = `node tools/work/core-share.mjs            each module's lines of C# (outside tests and Editor folders), the lines the core
                                          compiles and the share, against the kept shares (${KeptFile})
node tools/work/core-share.mjs --write    write the kept shares afresh (the curator's, or a task that raised a share)
The lint fails a module whose share falls below its kept number.`;

export const counted = (path) => path.startsWith(scripts) && path.endsWith('.cs') && !/\/(Tests|Editor)\//.test(path.slice(boat.length - 1));

export function coreFiles(projectText, paths) {
  const included = [];
  for (const m of projectText.matchAll(/<Compile\s+Include="\$\(Game\)([^"]+)"/g)) included.push(m[1]);
  const removed = [];
  for (const m of projectText.matchAll(/<Compile\s+Remove="\$\(Game\)([^"]+)"/g)) removed.push(m[1]);
  const wide = (list) => list.filter((g) => g.includes('*')).map((g) => new RegExp('^' + scripts.replace(/[.]/g, '\\.') + g.split('').map((c) => (c === '*' ? '[^/]*' : c.replace(/[.+?^${}()|[\]\\]/g, '\\$&'))).join('') + '$'));
  const holds = (list) => { const exact = new Set(list.map((g) => scripts + g)), patterns = wide(list); return (p) => exact.has(p) || patterns.some((r) => r.test(p)); };
  const ins = holds(included), outs = holds(removed);
  return new Set(paths.filter((p) => ins(p) && !outs(p)));
}

export const lineCount = (text) => (text.endsWith('\n') ? text.slice(0, -1) : text).split('\n').length;

export function shares(files, map, core) {
  const by = new Map();
  for (const [path, text] of files) {
    if (!counted(path)) continue;
    const m = moduleOf(path, map);
    if (!m) continue;
    if (!by.has(m)) by.set(m, { module: m, lines: 0, core: 0 });
    const n = lineCount(text);
    const row = by.get(m);
    row.lines += n;
    if (core.has(path)) row.core += n;
  }
  for (const row of by.values()) row.share = row.lines ? Math.floor((1000 * row.core) / row.lines) / 10 : 0;
  return [...by.values()].sort((a, b) => a.module.localeCompare(b.module));
}

export function readKept(text) {
  const kept = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [module, share] = l.split(/\s+/);
    kept.set(module, Number(share));
  }
  return kept;
}

export function keptText(rows) {
  return [
    `# The core's share of each module (R47, ${'tools/work/core-share.mjs'}): the per cent of a module's C# lines (outside tests and Editor`,
    '# folders) that core/World/World.csproj compiles, rounded down to a tenth. The lint fails a module whose share falls below its number',
    '# here; the numbers may only rise. Written by node tools/work/core-share.mjs --write.',
    ...rows.filter((r) => r.lines > 0).map((r) => `${r.module} ${r.share.toFixed(1)}`),
    '',
  ].join('\n');
}

export function shareFindings(rows, kept) {
  const errors = [], notes = [];
  const now = new Map(rows.map((r) => [r.module, r]));
  for (const [module, share] of kept) {
    const row = now.get(module);
    const at = row ? row.share : 0;
    if (at < share) errors.push(`core share: the ${module} module's share of lines in the plain-C# core (${ProjectFile}) fell to ${at.toFixed(1)}% from the ${share.toFixed(1)}% kept in ${KeptFile} (${row ? `${row.core} of ${row.lines} lines` : 'no lines'}); move its rules back into the core, or the curator rewrites the kept file`);
    else if (at > share) notes.push(`core share: the ${module} module's share rose to ${at.toFixed(1)}% from ${share.toFixed(1)}% (node tools/work/core-share.mjs --write keeps it)`);
  }
  return { errors, notes };
}

export function measure(root, { staged = false, reader = gitReader(root) } = {}) {
  const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
  const read = (p) => (staged ? reader.text(':' + p) : readFileSync(join(root, p), 'utf8'));
  const paths = (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter(counted);
  if (staged) reader.ahead(paths.map((p) => ':' + p));
  const files = new Map();
  for (const p of paths) { try { files.set(p, read(p)); } catch { } }
  const map = readMap(readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8'));
  const core = coreFiles(read(ProjectFile), [...files.keys()]);
  return shares(files, map, core);
}

function main() {
  const args = process.argv.slice(2);
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); return; }
  const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
  const rows = measure(root);
  if (args.includes('--write')) { writeFileSync(join(root, KeptFile), keptText(rows)); console.log(`wrote ${KeptFile}`); }
  let kept = new Map();
  try { kept = readKept(readFileSync(join(root, KeptFile), 'utf8')); } catch { }
  const total = rows.reduce((a, r) => ({ lines: a.lines + r.lines, core: a.core + r.core }), { lines: 0, core: 0 });
  for (const r of rows) console.log(`${r.module.padEnd(14)} ${String(r.lines).padStart(6)} lines ${String(r.core).padStart(6)} in the core ${r.share.toFixed(1).padStart(5)}%${kept.has(r.module) ? `  kept ${kept.get(r.module).toFixed(1)}%` : ''}`);
  console.log(`${'all'.padEnd(14)} ${String(total.lines).padStart(6)} lines ${String(total.core).padStart(6)} in the core ${(Math.floor((1000 * total.core) / total.lines) / 10).toFixed(1).padStart(5)}%`);
  const { errors } = shareFindings(rows, kept);
  for (const e of errors) console.error('error: ' + e);
  if (errors.length) process.exit(1);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
