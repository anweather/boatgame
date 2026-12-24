#!/usr/bin/env node
// The planted faults (T97, T139): plants each one-line fault of a list (tools/check/faults.txt) in turn, runs the core's test projects a change to its file picks (picked.mjs's own pick; --all the whole set), and reports which tests fail on it that did not fail before it was planted; a ratchet: it exits 1 when a fault is caught by no test, cannot be planted, or its tests do not build. Every file is put back as it was, interrupted too.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load, slnf } from './picked.mjs';
import { layout, pickProjects, restProject, short } from '../lib/testprojects.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.join(here, '..', '..');

const usage = `node tools/check/faults.mjs [--list <file>] [--only <text,...>] [--all] [--at <clone>] [--minutes <n>] [--out <file.md>]
    plants each fault of the list (tools/check/faults.txt: "<file> | <text> | <text planted in its place>") alone, runs
    the test projects a change to its file picks, and prints which tests failed on it and not before; exits 1 when one is
    caught by none (the ratchet), cannot be planted (its text is not in its file exactly once) or does not build.
  --only <text,...>  only the faults whose line holds one of these
  --all              the whole plain set for each fault, not its picked projects
  --at <clone>       plant in another clone (a worktree of origin/develop: which faults its own tests caught before)
  --minutes <n>      plants no fault that would not end within n minutes of the start, by the longest run so far: it stops
                     there itself, every file as it was, says "(stopped after <n> min)" if all so far were caught, and exits 1
  --out <file.md>    the report as markdown too`;

export function parseFaults(text) {
  const out = [];
  for (const [i, raw] of text.split('\n').entries()) {
    const line = raw.trim();
    if (!line || line.startsWith('#')) continue;
    const parts = line.split(' | ');
    if (parts.length !== 3 || parts.some((p) => !p.trim())) throw new Error(`line ${i + 1}: not "<file> | <text> | <planted>": ${line}`);
    const [file, from, to] = parts.map((p) => p.trim());
    if (from === to) throw new Error(`line ${i + 1}: the planted text is the text itself`);
    out.push({ file, from, to, name: `${path.basename(file, path.extname(file))}: ${from} -> ${to}` });
  }
  return out;
}

export function planted(text, fault) {
  const at = text.indexOf(fault.from);
  if (at < 0) throw new Error(`${fault.file}: "${fault.from}" is not there`);
  if (text.indexOf(fault.from, at + 1) >= 0) throw new Error(`${fault.file}: "${fault.from}" is there more than once`);
  return text.slice(0, at) + fault.to + text.slice(at + fault.from.length);
}

const attr = (tag, name) => (tag.match(new RegExp(`\\b${name}="([^"]*)"`)) ?? [])[1];

export function failedTests(trx) {
  const names = new Map();
  for (const m of trx.matchAll(/<UnitTest\s[^>]*?\bid="([^"]+)"[^>]*>[\s\S]*?<TestMethod\s[^>]*?\/?>/g)) {
    const method = m[0].match(/<TestMethod\s[^>]*?\/?>/)[0];
    names.set(m[1], `${(attr(method, 'className') ?? '').split(/[.,]/).filter(Boolean).pop() ?? ''}.${attr(method, 'name') ?? ''}`);
  }
  const out = new Set();
  for (const m of trx.matchAll(/<UnitTestResult\s[^>]*?>/g)) {
    const outcome = attr(m[0], 'outcome');
    if (outcome === 'Failed' || outcome === 'Error' || outcome === 'Timeout' || outcome === 'Aborted') out.add(names.get(attr(m[0], 'testId')) ?? attr(m[0], 'testName'));
  }
  return out;
}

export function caught(failed, before) {
  return [...failed].filter((t) => !before.has(t)).sort();
}

export function report(rows) {
  const lines = ['| The fault | Test projects run | Caught by |', '|---|---|---|'];
  for (const r of rows) lines.push(`| \`${r.fault.name}\` | ${r.projects} | ${r.error ? `**${r.error}**` : r.caught.length ? r.caught.join(', ') : '**none**'} |`);
  const missed = rows.filter((r) => r.error || !r.caught.length);
  lines.push('', missed.length ? `${missed.length} of ${rows.length} faults not caught: ${missed.map((r) => `\`${r.fault.name}\``).join(', ')}` : `all ${rows.length} faults caught`);
  return lines.join('\n');
}

export const fitsIn = (minutes, elapsed, longest) => elapsed + longest <= minutes;

function run(at, projects, all, dir) {
  rmSync(dir, { recursive: true, force: true });
  mkdirSync(dir, { recursive: true });
  const target = all ? 'core' : projects.length === 1 ? projects[0] : slnf(projects, 'faults.slnf', at);
  const r = spawnSync(process.env.DOTNET ?? 'dotnet', ['test', target, '--logger', 'trx', '--results-directory', dir, '-nologo'], { cwd: at, encoding: 'utf8', maxBuffer: 1 << 28 });
  const trx = existsSync(dir) ? readdirSync(dir).filter((f) => f.endsWith('.trx')) : [];
  const failed = new Set();
  for (const f of trx) for (const t of failedTests(readFileSync(path.join(dir, f), 'utf8'))) failed.add(t);
  const built = !/error CS\d+|Build FAILED/.test(r.stdout ?? '');
  return { failed, built, ran: trx.length };
}

function main() {
  const args = process.argv.slice(2);
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); return 0; }
  const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };
  const at = path.resolve(opt('--at') ?? root);
  const all = args.includes('--all');
  const only = opt('--only')?.split(',').filter(Boolean);
  let faults = parseFaults(readFileSync(opt('--list') ?? path.join(here, 'faults.txt'), 'utf8'));
  if (only) faults = faults.filter((f) => only.some((o) => `${f.file} | ${f.from} | ${f.to}`.includes(o)));
  const ctx = load(at);
  const L = layout(ctx);
  const every = [...L.projects.keys(), ...(L.restTests.length ? [restProject] : [])];
  const pickOf = (f) => { const r = pickProjects([f.file], { ...ctx, layout: L, before: () => null }); return all || r.everything ? every : [...new Set([...r.projects, ...r.smoke])]; };
  const kept = new Map();
  const restore = () => { for (const [f, t] of kept) writeFileSync(f, t); kept.clear(); };
  for (const s of ['SIGINT', 'SIGTERM']) process.on(s, () => { restore(); process.exit(130); });
  const work = path.join(at, '.cache', 'faults');
  const most = Number(opt('--minutes') ?? Infinity), began = Date.now(), minutes = (from) => (Date.now() - from) / 60000;
  if (!(most > 0)) throw new Error('--minutes takes a number of minutes');
  const union = [...new Set(faults.flatMap(pickOf))].sort();
  console.log(`before planting: ${all ? 'the whole set' : union.map(short).join(', ')}`);
  const base = run(at, union, all, path.join(work, 'before'));
  let longest = minutes(began);
  if (!base.built) { console.log('the tests do not build before planting'); return 1; }
  console.log(`  ${base.failed.size} tests failed before planting${base.failed.size ? `: ${[...base.failed].join(', ')}` : ''}`);
  const rows = [];
  for (const [i, fault] of faults.entries()) {
    if (!fitsIn(most, minutes(began), longest)) {
      console.log(`not planted for want of time: ${faults.slice(i).map((f) => f.name).join('; ')} [${i} of ${faults.length}]${rows.some((r) => r.error || !r.caught.length) ? `\n${report(rows)}` : `\n(stopped after ${most} min)`}`);
      return 1;
    }
    const file = path.join(at, fault.file);
    const projects = pickOf(fault);
    const row = { fault, projects: all ? 'the whole set' : projects.map(short).join(', '), caught: [] };
    rows.push(row);
    let text;
    try {
      text = readFileSync(file, 'utf8');
      kept.set(file, text);
      writeFileSync(file, planted(text, fault));
    } catch (e) { row.error = `not planted: ${e.message}`; console.log(`${fault.name}: ${row.error}`); restore(); continue; }
    const t0 = Date.now();
    try {
      const r = run(at, projects, all, path.join(work, `fault-${i + 1}`));
      if (!r.built) row.error = 'does not build';
      else row.caught = caught(r.failed, base.failed);
    } finally { restore(); }
    longest = Math.max(longest, minutes(t0));
    console.log(`${fault.name} (${row.projects}, ${Math.round((Date.now() - t0) / 1000)} s): ${row.error ?? (row.caught.length ? `caught by ${row.caught.join(', ')}` : 'caught by NONE')} [${i + 1} of ${faults.length}]`);
  }
  const text = report(rows);
  console.log(`\n${text}`);
  if (opt('--out')) writeFileSync(opt('--out'), text + '\n');
  return rows.some((r) => r.error || !r.caught.length) ? 1 : 0;
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) process.exitCode = main();
