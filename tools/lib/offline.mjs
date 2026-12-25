// Unity's C# compiled without the Editor (tools/make/compile-offline.mjs): which file belongs to which assembly, and the compiler's call for each, made from the calls Unity left in a clone's Library.
import path from 'node:path';

const p = path.posix;
const json = (text) => JSON.parse(text.replace(/^﻿/, ''));

export function assembliesOf(files, read) {
  const all = new Map(), byFolder = new Map();
  for (const f of files.filter((f) => f.endsWith('.asmdef'))) {
    const d = json(read(f));
    all.set(d.name, { name: d.name, folder: p.dirname(f), references: d.references ?? [], editorOnly: (d.includePlatforms ?? []).join() === 'Editor', sources: [] });
    byFolder.set(p.dirname(f), d.name);
  }
  for (const f of files.filter((f) => f.endsWith('.asmref'))) byFolder.set(p.dirname(f), json(read(f)).reference);
  for (const f of files.filter((f) => f.endsWith('.cs'))) {
    if (p.dirname(f).split('/').some((part) => part.endsWith('~') || part.startsWith('.'))) continue;
    let folder = p.dirname(f);
    while (!byFolder.has(folder) && folder !== p.dirname(folder)) folder = p.dirname(folder);
    all.get(byFolder.get(folder))?.sources.push(f);
  }
  for (const a of all.values()) a.sources.sort();
  return all;
}

export function likestOf(a, all, known) {
  const packages = (x) => (x?.references ?? []).filter((r) => !all.has(r)), wants = packages(a);
  const missing = (n) => { const has = new Set(packages(all.get(n))); return wants.filter((r) => !has.has(r)).length; };
  return [...known].filter((n) => all.has(n) && all.get(n).editorOnly === a.editorOnly).sort((x, y) => missing(x) - missing(y) || packages(all.get(x)).length - packages(all.get(y)).length)[0];
}

export const needsOf = (a, all) => a.references.filter((r) => all.get(r)?.sources.length);

export function wantedOf(all, { tests = false, only = null, built = false } = {}) {
  const keep = new Set();
  const add = (name) => {
    const a = all.get(name);
    if (!a?.sources.length || keep.has(name) || (built && a.editorOnly)) return;
    keep.add(name);
    needsOf(a, all).forEach(add);
  };
  (only ?? [...all.keys()].filter((n) => tests || !n.endsWith('.Tests'))).forEach(add);
  return [...keep];
}

const ownReference = (line, all) => { const m = /^[-/]r(?:eference)?:.*[\\/]([^\\/"]+?)(?:\.ref)?\.dll"?$/.exec(line); return Boolean(m && all.has(m[1])); };

export function callFor(a, unitysCall, all, { out, sources }) {
  const options = unitysCall.filter((l) => /^[-/]/.test(l) && !/^[-/](out|refout|pdb|doc):/.test(l) && !ownReference(l, all));
  const mine = needsOf(a, all).filter((n) => n !== 'Boat.Analyzers').map((n) => `-r:"${p.join(out, `${n}.ref.dll`)}"`);
  return [...options, `-out:"${p.join(out, `${a.name}.dll`)}"`, `-refout:"${p.join(out, `${a.name}.ref.dll`)}"`, ...mine, ...a.sources.map((s) => `"${p.join(sources, s)}"`)];
}

export function scriptingOf(unitysCall) {
  for (const l of unitysCall) {
    const m = /^[-/]r(?:eference)?:"?(.+?)[\\/]NetStandard[\\/]/.exec(l);
    if (m) return m[1];
  }
  return null;
}
