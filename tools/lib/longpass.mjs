// The long tests' pass record (T128): a hash a long test class of everything it reads (longreads.mjs: the files a change to which would pick it, its project and how the tests are built) and whether it passed; a class whose hash already passed on this machine is not run again. Kept in .cache/long-passed.json, never committed.
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { restProject } from './testprojects.mjs';
import { longList, readsOf } from './longreads.mjs';

export const recordFile = '.cache/long-passed.json';
export const builtBy = ['core/Tests.props', 'core/GameModules.props', 'core/Directory.Build.props', 'core/Directory.Build.targets', 'core/TestParallel.cs', 'core/LongSkipped.cs', 'core/WhatRan.cs', 'core/Tests/long.runsettings', 'core/Tests/default.runsettings'];

export function longClasses(ctx, L, projects = null) {
  const want = projects && new Set(projects);
  return longList(ctx.s).map(({ c, file }) => ({ c, p: L.listed.get(file) ?? restProject, file })).filter((x) => !want || want.has(x.p));
}

export function inputsOf(x, ctx, L) {
  return [...new Set([...readsOf(x, ctx, L), x.p, ...builtBy])].sort();
}

export function hasher(read, also = '') {
  const each = new Map();
  const ofFile = (f) => {
    if (!each.has(f)) { const t = read(f); each.set(f, t == null ? '-' : createHash('sha256').update(t.replace(/\r\n/g, '\n')).digest('hex')); }
    return each.get(f);
  };
  return (files) => {
    const h = createHash('sha256').update(also + '\n');
    for (const f of files) h.update(`${f}\0${ofFile(f)}\n`);
    return h.digest('hex').slice(0, 16);
  };
}

export function dotnetVersion(dotnet = process.env.DOTNET ?? 'dotnet') {
  try { return execFileSync(dotnet, ['--version'], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim(); } catch { return 'unknown'; }
}

export function hashed(classes, ctx, L, read, also) {
  const hash = hasher(read, also);
  const byFile = new Map();
  return classes.map((x) => {
    if (!byFile.has(x.file)) byFile.set(x.file, hash(inputsOf(x, ctx, L)));
    return { ...x, hash: byFile.get(x.file) };
  });
}

export function readRecord(at) {
  const f = path.join(at, recordFile);
  try { const r = JSON.parse(readFileSync(f, 'utf8')); return r && r.classes ? r : { classes: {} }; } catch { return { classes: {} }; }
}

export function writeRecord(at, record) {
  const f = path.join(at, recordFile);
  mkdirSync(path.dirname(f), { recursive: true });
  writeFileSync(f, JSON.stringify(record, null, 1) + '\n');
}

export function pending(classes, record, fresh = false) {
  const run = [], skipped = [];
  for (const x of classes) {
    const kept = record.classes[x.c];
    if (!fresh && kept && kept.hash === x.hash) skipped.push({ ...x, at: kept.at, tests: kept.tests });
    else run.push(x);
  }
  return { run, skipped };
}

const attr = (tag, name) => (tag.match(new RegExp(`\\b${name}="([^"]*)"`)) ?? [])[1];
const bare = (c) => c.split(/[.+]/).pop();

export function readTrx(text) {
  const classOf = new Map();
  for (const m of text.matchAll(/<UnitTest\s[^>]*?\bid="([^"]+)"[^>]*>[\s\S]*?<TestMethod\s[^>]*?\/?>/g)) {
    const method = m[0].match(/<TestMethod\s[^>]*?\/?>/)[0];
    classOf.set(m[1], bare(attr(method, 'className') ?? ''));
  }
  const out = new Map();
  for (const m of text.matchAll(/<UnitTestResult\s[^>]*?>/g)) {
    const c = classOf.get(attr(m[0], 'testId'));
    if (!c) continue;
    const r = out.get(c) ?? { passed: 0, failed: 0, skipped: 0 };
    const o = attr(m[0], 'outcome');
    if (o === 'Passed') r.passed++;
    else if (o === 'NotExecuted' || o === 'Inconclusive') r.skipped++;
    else r.failed++;
    out.set(c, r);
  }
  return out;
}

export function timesOf(text) {
  const nameOf = new Map();
  for (const m of text.matchAll(/<UnitTest\s[^>]*?\bid="([^"]+)"[^>]*>[\s\S]*?<TestMethod\s[^>]*?\/?>/g)) {
    const method = m[0].match(/<TestMethod\s[^>]*?\/?>/)[0];
    nameOf.set(m[1], `${bare(attr(method, 'className') ?? '')}.${attr(m[0], 'name') ?? attr(method, 'name') ?? '?'}`);
  }
  const out = [];
  for (const m of text.matchAll(/<UnitTestResult\s[^>]*?>/g)) {
    const d = (attr(m[0], 'duration') ?? '').match(/^(\d+):(\d+):([\d.]+)$/);
    if (!d) continue;
    out.push({ test: nameOf.get(attr(m[0], 'testId')) ?? attr(m[0], 'testName'), seconds: +d[1] * 3600 + +d[2] * 60 + +d[3], outcome: attr(m[0], 'outcome') });
  }
  return out;
}

export function slowest(lists, n) {
  return lists.flat().sort((a, b) => b.seconds - a.seconds).slice(0, n);
}

export function readTrxFolder(dir) {
  const out = new Map();
  if (!existsSync(dir)) return out;
  for (const f of readdirSync(dir).filter((x) => x.endsWith('.trx'))) {
    for (const [c, r] of readTrx(readFileSync(path.join(dir, f), 'utf8'))) {
      const was = out.get(c) ?? { passed: 0, failed: 0, skipped: 0 };
      out.set(c, { passed: was.passed + r.passed, failed: was.failed + r.failed, skipped: was.skipped + r.skipped });
    }
  }
  return out;
}

export function settle(record, ran, results, ranClean, now = new Date().toISOString()) {
  const said = { passed: [], failed: [], unknown: [], empty: [] };
  for (const x of ran) {
    const r = results.get(x.c);
    if (r?.failed) { delete record.classes[x.c]; said.failed.push(x.c); }
    else if (r) { record.classes[x.c] = { hash: x.hash, at: now, project: x.p, tests: r.passed + r.skipped }; said.passed.push(x.c); }
    else { delete record.classes[x.c]; said[ranClean ? 'empty' : 'unknown'].push(x.c); }
  }
  return said;
}

export function withTrx(line, dir) {
  const i = line.indexOf('--');
  const logger = ['--logger', 'trx', '--results-directory', dir];
  return i < 0 ? [...line, ...logger] : [...line.slice(0, i), ...logger, ...line.slice(i)];
}
