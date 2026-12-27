// The fence round what stands under many modules (#1788, tools/work/bases.txt): every file of such a module on the list with its reason, its lines under its limit, no type in the base that only one or two modules use, and no field in the faces that keeps anything but what is handed in; the message says where such a thing goes.
import { typesDefined, namedTypes } from '../../lib/picked.mjs';
import { boat, csharpReferences, moduleOf } from './modules.mjs';
import { membersOf } from './inside.mjs';

export const BasesFile = 'tools/work/bases.txt';
const notUsers = new Set(['tests', 'editor', '']);
const lines = (text) => (text.endsWith('\n') ? text.slice(0, -1) : text).split('\n').length;
const goes = 'a thing one module uses is that module\'s; of two where one may use the other, the lower\'s; one that holds nothing and only lets two speak is a face (Scripts/Faces/); several of one family are a small module of their own (docs/work/reviews/base-2026-12-27.md)';

export function readBases(text) {
  const bases = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const words = l.split(/\s+/);
    if (words[0] === 'base') {
      const [, module, folder, ...rest] = words, most = Number(rest[rest.indexOf('lines') + 1]);
      if (!folder?.endsWith('/') || !rest.includes('lines') || !Number.isInteger(most)) throw new Error(`${BasesFile}: a base is "base <module> <folder>/ lines <most> [users <fewest>] [handed]": ${l}`);
      bases.set(module, { module, folder: `${boat}Scripts/${folder}`, most, fewest: rest.includes('users') ? Number(rest[rest.indexOf('users') + 1]) : 0, handed: rest.includes('handed'), files: new Map() });
      continue;
    }
    const base = bases.get(words[0]);
    if (!base || !words[1]?.endsWith('.cs')) throw new Error(`${BasesFile}: a row is "<module> <File.cs> [handed:<field>,... or waits:<module>] <reason>": ${l}`);
    const handed = words[2]?.startsWith('handed:') ? words[2].slice(7).split(',') : [], waits = words[2]?.startsWith('waits:');
    if (base.files.has(words[1])) throw new Error(`${BasesFile}: ${words[1]} is listed twice`);
    base.files.set(words[1], { handed, waits, why: words.slice(handed.length || waits ? 3 : 2).join(' ') });
  }
  return bases;
}

const keeps = /\b(?:List|Dictionary|HashSet|Queue|Stack|SortedList|SortedDictionary|LinkedList|ConditionalWeakTable|Concurrent\w+)\s*<[^=;]*=|=\s*new\s+[\w.<>]+\s*\[[^\]]+\]\s*;/;

export function stateIn(text) {
  const { members, code } = membersOf(text), rows = code.split('\n');
  return members.filter((m) => m.changes || (!m.method && /\bstatic\b/.test(rows[m.line - 1]) && keeps.test(rows.slice(m.line - 1, m.last).join('\n')))).map((m) => m.name);
}

function usersOf(base, inBase, refs, includes, map) {
  const where = new Map(), direct = new Map(), inside = new Map();
  for (const [p, text] of inBase) for (const t of typesDefined(text)) { if (!where.has(t)) where.set(t, new Set()); where.get(t).add(p); }
  const put = (file, module) => { if (notUsers.has(module) || module === base.module) return; if (!direct.has(file)) direct.set(file, new Set()); direct.get(file).add(module); };
  for (const r of refs) if (r.to === base.module) for (const d of where.get(r.target) ?? []) put(d, r.from);
  for (const [p, from] of includes) put(p, moduleOf(from, map));
  for (const [p, text] of inBase) for (const d of namedTypes(text, where, p)) if (d !== p) { if (!inside.has(d)) inside.set(d, new Set()); inside.get(d).add(p); }
  return (file) => {
    const seen = new Set([file]), todo = [file], out = new Set();
    while (todo.length) { const f = todo.pop(); for (const m of direct.get(f) ?? []) out.add(m); for (const g of inside.get(f) ?? []) if (!seen.has(g)) { seen.add(g); todo.push(g); } }
    return out;
  };
}

export function baseFindings(files, map, text) {
  const errors = [], counts = [];
  let refs = null;
  for (const base of readBases(text).values()) {
    const inBase = new Map([...files].filter(([p]) => p.startsWith(base.folder) && p.endsWith('.cs') && !/\/(Tests|Editor)\//.test(p)));
    const total = [...inBase.values()].reduce((n, t) => n + lines(t), 0), short = (p) => p.slice(base.folder.length);
    counts.push({ module: base.module, files: inBase.size, lines: total, most: base.most });
    for (const p of inBase.keys()) if (!base.files.has(short(p))) errors.push(`${p}: base: a new file in ${base.module}, which many modules stand on: ${goes}; only what fits none of these gets a row with its reason in ${BasesFile}`);
    for (const [f, row] of base.files) {
      if (!inBase.has(base.folder + f)) errors.push(`${BasesFile}: base: ${f} is listed for ${base.module} and not there: take its row out`);
      if (!row.why) errors.push(`${BasesFile}: base: ${f} has no reason beside it`);
    }
    if (total > base.most) errors.push(`${base.folder}: base: ${total} lines, over the ${base.most} of ${BasesFile}: ${goes}; the limit is the curator's to raise`);
    if (base.handed) for (const [p, t] of inBase) {
      const named = new Set(base.files.get(short(p))?.handed ?? []), has = stateIn(t);
      for (const n of has) if (!named.has(n)) errors.push(`${p}: base: ${n} keeps something: a face keeps only what is handed in (named on its row in ${BasesFile}, handed:${n}); what works something out or remembers for itself belongs to the module that answers`);
      for (const n of named) if (!has.includes(n)) errors.push(`${BasesFile}: base: ${short(p)} names ${n} as handed in, and it keeps no such field: take it out`);
    }
    if (!base.fewest) continue;
    refs ??= csharpReferences(new Map([...files].filter(([p]) => p.startsWith(boat))), map).refs;
    const includes = [];
    for (const [p, t] of files) if (/\.(shader|hlsl|compute)$/.test(p) && p.startsWith(boat) && !p.startsWith(base.folder)) for (const m of t.matchAll(/#include\w*\s+"([^"]+)"/g)) { const cs = `${base.folder}${m[1].split('/').pop().replace(/\.hlsl$/, '')}`; for (const f of [`${cs}.cs`, `${cs}Shown.cs`]) if (inBase.has(f)) includes.push([f, p]); }
    const users = usersOf(base, inBase, refs, includes, map);
    for (const p of inBase.keys()) {
      if (base.files.get(short(p))?.waits) continue;
      const by = [...users(p)].sort();
      if (by.length < base.fewest) errors.push(`${p}: base: ${by.length ? `only ${by.join(' and ')} use${by.length > 1 ? '' : 's'} it` : 'no module uses it'}: ${goes}`);
    }
  }
  return { errors, counts };
}
