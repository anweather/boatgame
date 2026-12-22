// The long tests that name a change (T180): the core's long test classes ([Category("Long")], read from core/Tests.props' rows) whose file is a changed file or whose text names a changed C# file's subject (its file name, as a whole word) or a word asked for; and the record of which of them passed on which commit (.cache/long-named.json, never committed), so a branch can be told which it has not run.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { readTests, projectPath, testsProps } from './testprojects.mjs';

export const namedRecordFile = '.cache/long-named.json';
const longMark = /Category\(\s*"Long"\s*\)/;

export function longTests(read) {
  const out = [];
  for (const t of readTests(read(testsProps) ?? '')) {
    const text = read(t.file);
    if (text == null || !longMark.test(text)) continue;
    const own = t.file.split('/').pop().replace(/\.cs$/, '');
    const classes = [...text.matchAll(/\bclass\s+(\w+)/g)].map((m) => m[1]).filter((c) => c === own || c.endsWith('Tests'));
    if (classes.length) out.push({ file: t.file, project: projectPath(t.project), classes, text });
  }
  return out;
}

export function subjectsOf(changed) {
  return [...new Set(changed.filter((f) => f.endsWith('.cs')).map((f) => f.split('/').pop().replace(/\.cs$/, '')).filter((s) => s.length >= 3))];
}

const escape = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');

export function namedBy(tests, changed, words = []) {
  const subjects = [...subjectsOf(changed), ...words];
  const own = new Set(changed);
  const out = [];
  for (const t of tests) {
    const why = own.has(t.file) ? 'changed itself' : subjects.find((s) => new RegExp(`\\b${escape(s)}\\b`).test(t.text));
    if (why) for (const c of t.classes) out.push({ c, p: t.project, why: why === 'changed itself' ? why : `names ${why}` });
  }
  return out.sort((a, b) => a.c.localeCompare(b.c));
}

export const whereOf = (classes) => `NUnit.Where=cat == Long && (${classes.map((c) => `class == ${c}`).join(' || ')})`;

export function byProject(named) {
  const m = new Map();
  for (const x of named) m.set(x.p, [...(m.get(x.p) ?? []), x.c]);
  return [...m].sort(([a], [b]) => a.localeCompare(b));
}

export function countOf(output) {
  const m = [...output.matchAll(/(Passed|Failed)!\s+-\s+Failed:\s+(\d+),\s+Passed:\s+(\d+),\s+Skipped:\s+(\d+),\s+Total:\s+(\d+)/g)].pop();
  return m ? { ok: m[1] === 'Passed', failed: +m[2], passed: +m[3], total: +m[5] } : null;
}

export function readNamed(root) {
  const f = path.join(root, namedRecordFile);
  return existsSync(f) ? JSON.parse(readFileSync(f, 'utf8')) : {};
}

export function writeNamed(root, record) {
  mkdirSync(path.join(root, '.cache'), { recursive: true });
  writeFileSync(path.join(root, namedRecordFile), JSON.stringify(record, null, 1));
}

export function notRunOn(record, commit, named) {
  const passed = record[commit] ?? {};
  return named.filter((x) => passed[x.c] !== 'passed');
}
