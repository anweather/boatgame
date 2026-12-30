// What a long test class reads (#1659, from experiment #1497), which both a round's picking (tools/check/picked.mjs --long) and the pass record (longpass.mjs) go by: of the files its project compiles, those its own file reaches by the types they name, and what no name shows: a set-up class run before every test of the project, a face filled as the game loads, a type found by reflection, a type's other partial files, the stand-ins for Unity, a vendored package, the data files a read file names.
import { blanked } from '../work/rules/csharp.mjs';
import { boat, moduleOf } from '../work/rules/modules.mjs';
import { isPiece, longClassesOf, namedTypes } from './picked.mjs';
import { compiledBy, layout, restProject, short } from './testprojects.mjs';

const sharedBuild = /^(?!core\/Experiments\/).*\.(csproj|props|targets|runsettings)$|^core\/(TestParallel|LongSkipped|WhatRan)\.cs$/;
const everyProjects = new Set(['core/TestParallel.cs', 'core/LongSkipped.cs', 'core/WhatRan.cs']);
const standIn = (f) => f.startsWith('core/UnityMath/');
const last = (f) => f.split('/').pop();

function kept(make) {
  const memo = new WeakMap();
  return (key, ...more) => {
    if (!memo.has(key)) memo.set(key, make(key, ...more));
    return memo.get(key);
  };
}

const add = (map, key, value) => { if (!map.has(key)) map.set(key, new Set()); map.get(key).add(value); };

export const longList = kept((s) => longClassesOf([...s.units.values()].filter((u) => u.isTest).map((u) => [u.file, u.text])));

function typesDeclared(code) {
  const out = [];
  for (const m of code.matchAll(/\b(partial\s+)?(?:class|struct|record|interface)\s+([A-Za-z_]\w*)([^{;()]*)\{/g)) {
    const open = m.index + m[0].length - 1;
    let depth = 0, end = open;
    do { if (code[end] === '{') depth++; else if (code[end] === '}') depth--; end++; } while (depth && end < code.length);
    const bases = m[3].includes(':') ? [...m[3].slice(m[3].indexOf(':')).matchAll(/[A-Za-z_]\w*/g)].map((b) => b[0]) : [];
    out.push({ name: m[2], partial: !!m[1], bases, from: m.index, end, setUp: /\[\s*SetUpFixture\s*\][^;{}]*$/.test(code.slice(0, m.index)) });
  }
  return out;
}

const unitsOf = kept((s) => new Map([...s.units, ...(s.helpers ?? [])]));

const reaches = kept((s) => {
  const units = unitsOf(s);
  const byType = new Map(), partials = new Map(), below = new Map(), declared = new Map();
  for (const u of units.values()) {
    const code = blanked(u.text);
    declared.set(u.file, { code, types: typesDeclared(code) });
    for (const n of u.defines) add(byType, n, u.file);
    for (const t of declared.get(u.file).types) {
      if (t.partial) add(partials, t.name, u.file);
      for (const b of t.bases) add(below, b, { file: u.file, type: t });
    }
  }
  const inPart = (file, t) => namedTypes(units.get(file).text.slice(t.from, t.end), byType, file);
  const whole = new Map(), parts = new Map(), setUps = new Map(), onLoad = new Map(), walks = new Set();
  const helped = new Map([...byType].map(([n, files]) => [n, new Set([...files].filter((f) => s.helpers?.has(f)))]).filter(([, files]) => files.size));
  for (const u of units.values()) if (!u.game) for (const f of namedTypes(u.text, s.helpers?.has(u.file) ? byType : helped, u.file)) add(whole, u.file, f);
  for (const [name, files] of partials) if (files.size > 1) for (const a of files) for (const b of files) if (a !== b && units.get(b).defines.has(name)) add(whole, a, b);
  for (const [file, { code, types }] of declared) {
    const u = units.get(file);
    if (everyProjects.has(file)) continue;
    for (const t of types) if (t.setUp) setUps.set(file, new Set([...(setUps.get(file) ?? []), ...inPart(file, t)]));
    if (/\[\s*(?:UnityEngine\.)?RuntimeInitializeOnLoadMethod\b/.test(code)) {
      const faces = new Set([...code.matchAll(/\b([A-Z]\w*)\.\w+\(\s*new\b/g)].flatMap((m) => [...(byType.get(m[1]) ?? [])]).filter((f) => f !== file));
      onLoad.set(file, faces);
      for (const f of faces) add(whole, f, file);
    }
    if (u.isTest && /\.Assembly\.GetTypes\(\)/.test(code)) walks.add(file);
    const todo = [...code.matchAll(/typeof\((\w+)\)\.IsAssignableFrom\(|\.IsSubclassOf\(typeof\((\w+)\)\)/g)].map((m) => m[1] ?? m[2]), sought = new Set(todo);
    while (todo.length) for (const { file: g, type } of below.get(todo.pop()) ?? []) {
      if (!sought.has(type.name)) { sought.add(type.name); todo.push(type.name); }
      if (g === file) continue;
      if (units.get(g).isTest) add(parts, file, { file: g, names: inPart(g, type) });
      else add(whole, file, g);
    }
  }
  return { whole, parts, setUps, onLoad, walks };
});

const dataNamed = kept((tracked) => {
  const byName = new Map(), folders = new Map(), withCode = new Set(), all = new Set(tracked);
  for (const f of tracked) {
    if (f.endsWith('.meta')) continue;
    const code = f.endsWith('.cs');
    if (!code && last(f).length >= 5) add(byName, last(f), f);
    for (let at = f.lastIndexOf('/'); at > 0; at = f.lastIndexOf('/', at - 1)) {
      if (code) withCode.add(f.slice(0, at));
      else add(folders, f.slice(0, at), f);
    }
  }
  for (const at of withCode) folders.delete(at);
  return { byName, folders, all };
});

const quoted = /"([^"\n]*)"/g;
const lastPart = (path) => last(path.replace(/\\/g, '/'));
const filesNamed = (text) => new Set([...text.matchAll(quoted)].filter((m) => m[1].length >= 5 && m[1].length <= 200).map((m) => lastPart(m[1])));

export function namedData(text, ctx) {
  const { byName, folders, all } = dataNamed(ctx.tracked ?? []), out = new Set();
  for (const m of text.matchAll(/("[\w.-]+"(?:\s*,\s*"[\w.-]+"){2,})([^;]*)/g)) {
    const at = m[1].split(',').map((p) => p.trim().slice(1, -1)).join('/');
    if (all.has(at)) out.add(at);
    const names = filesNamed(m[2]);
    const under = [...(folders.get(at) ?? [])], ours = under.filter((f) => names.has(last(f)));
    for (const f of ours.length ? ours : under.filter((f) => !f.endsWith('.md'))) out.add(f);
  }
  for (const n of filesNamed(text)) for (const f of byName.get(n) ?? []) out.add(f);
  return out;
}

const compiledIn = kept((L) => new Map());

function builtInto(p, { s }, L) {
  const memo = compiledIn(L);
  if (!memo.has(p)) memo.set(p, new Set(p === restProject ? [...compiledBy(p, L), ...s.units.keys()] : compiledBy(p, L)));
  return memo.get(p);
}

const alreadyRead = kept(() => new Map());

export function readsOf({ file, p }, ctx, L) {
  const memo = alreadyRead(ctx.s);
  const key = `${file} ${p}`;
  if (memo.has(key)) return memo.get(key);
  const { s } = ctx, units = unitsOf(s);
  const r = reaches(s), built = builtInto(p, ctx, L);
  const read = new Set([file]), followed = new Set([file]), todo = [file];
  const follow = (f) => { if (built.has(f) && units.has(f) && !followed.has(f)) { followed.add(f); read.add(f); todo.push(f); } };
  for (const f of built) if (standIn(f) || isPiece(f)) read.add(f);
  for (const [f, names] of r.setUps) if (built.has(f)) { read.add(f); for (const g of names) follow(g); }
  for (const [f, faces] of r.onLoad) if (built.has(f)) for (const g of [f, ...faces]) if (built.has(g)) read.add(g);
  if (r.walks.has(file)) for (const f of built) follow(f);
  while (todo.length) {
    const f = todo.pop();
    for (const g of [...(s.fileEdges.get(f) ?? []), ...(r.whole.get(f) ?? [])]) follow(g);
    for (const part of r.parts.get(f) ?? []) if (built.has(part.file)) { read.add(part.file); for (const g of part.names) follow(g); }
  }
  for (const f of followed) for (const d of namedData(units.get(f).text, ctx)) read.add(d);
  memo.set(key, read);
  return read;
}

export function pickLong(changed, r, ctx) {
  const L = ctx.layout ?? layout(ctx);
  const { s, map } = ctx;
  if (r.everything) return { everything: r.everything, whole: [], classes: [], why: [] };
  const picked = new Set(r.projects);
  const why = [], whole = new Set(), classes = [];
  for (const f of changed) if (sharedBuild.test(f)) for (const p of picked) if (!whole.has(p)) { whole.add(p); why.push(`${f}: how the tests are built, so every long test of ${short(p)}`); }
  const there = new Set(ctx.tracked);
  const gone = changed.filter((f) => !there.has(f) && !s.units.has(f));
  const goneFrom = new Map(gone.filter((f) => f.startsWith(boat) && f.endsWith('.cs')).map((f) => [f, moduleOf(f, map)]).filter(([, m]) => m));
  for (const { c, file } of longList(s)) {
    const p = L.listed.get(file) ?? restProject;
    if (!picked.has(p) || whole.has(p)) continue;
    const reads = readsOf({ file, p }, ctx, L);
    const hit = changed.find((f) => reads.has(f))
      ?? [...goneFrom].find(([, m]) => [...reads].some((f) => s.units.get(f)?.game && s.units.get(f).unit === m))?.[0]
      ?? gone.find((f) => !f.endsWith('.cs') && [...reads].some((t) => unitsOf(s).has(t) && last(f).length >= 5 && filesNamed(unitsOf(s).get(t).text).has(last(f))));
    if (!hit) continue;
    classes.push({ c, p, file });
    why.push(`${c}: reads ${goneFrom.has(hit) ? `${goneFrom.get(hit)} (${last(hit)}, gone)` : hit}`);
  }
  return { everything: null, whole: [...whole], classes, why };
}

export const longWhere = (classes) => `NUnit.Where=cat == Long && (${classes.map((c) => `class == ${c}`).join(' || ')})`;
