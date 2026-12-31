// What a long test class ran when it last passed (#625), and whether a change since can make its answer another: the types whose methods ran (core/WhatRan.cs writes them) give the files; the class is run anew when one of those changed, a data file they name, how its project is built, or, of a file it reaches and ran nothing of, what counts without running (a constant, a field, an enum, a type's bases), or when a new file adds itself (more of a type that ran, a set-up, a filler run at the start, a type looked for by reflection).
import { createHash } from 'node:crypto';
import { blanked } from '../work/rules/csharp.mjs';
import { projectRefs, typesDefined } from './picked.mjs';
import { compiledBy, restProject } from './testprojects.mjs';
import { namedData, readsOf } from './longreads.mjs';

const buildFiles = ['core/Tests.props', 'core/GameModules.props', 'core/Directory.Build.props', 'core/Directory.Build.targets', 'core/TestParallel.cs', 'core/Tests/long.runsettings'];
const listenersOwn = 3;
const onlyTell = new Set(['core/LongSkipped.cs', 'core/WhatRan.cs']);
const rows = /<(?:BoatTest|GameModuleFile|BoatModule|Compile|None|ProjectReference)\s[^>]*?\/>/g;
const digest = (t) => createHash('sha256').update(t).digest('hex').slice(0, 16);

export function asBuilt(file, text) {
  if (!/\.(csproj|props|targets)$/.test(file)) return text;
  return text.replace(/<!--[\s\S]*?-->/g, '').replace(rows, '').replace(/\s+/g, ' ').replace(/<ItemGroup> ?<\/ItemGroup> ?/g, '');
}

export function readRan(text) {
  const [head, ...types] = (text ?? '').trim().split('\n');
  const m = head.match(/^compiled (\d+), heard (\d+)$/);
  return m && +m[1] > 0 && +m[2] + listenersOwn >= +m[1] ? types : null;
}

function bodiesOut(code) {
  let out = '', depth = 0;
  for (let i = 0; i < code.length; i++) {
    const ch = code[i];
    if (ch === '{') { if (!depth) out += '{}'; depth++; } else if (ch === '}') depth--; else if (!depth) out += ch;
  }
  return out;
}

export function countsUnrun(text) {
  const code = blanked(text);
  const out = [];
  const inside = (from, to) => {
    const at = /\b(?:(class|struct|interface|record)|(enum))\s+[A-Za-z_]\w*[^{;]*\{/g;
    at.lastIndex = from;
    const nested = [];
    for (let m; (m = at.exec(code)) && m.index < to;) {
      let depth = 1, end = at.lastIndex;
      while (depth && end < code.length) { if (code[end] === '{') depth++; else if (code[end] === '}') depth--; end++; }
      out.push(m[2] ? text.slice(m.index, end) : code.slice(m.index, at.lastIndex));
      if (!m[2]) inside(at.lastIndex, end - 1);
      nested.push([m.index, end]);
      at.lastIndex = end;
    }
    let own = '', last = from;
    for (const [a, b] of nested) { own += text.slice(last, a); last = b; }
    if (nested.length || from) own += text.slice(last, to);
    if (from) for (const s of statements(own)) out.push(s);
  };
  inside(0, code.length);
  return out.map((s) => blankedComments(s).replace(/\s+/g, ' ').trim()).filter(Boolean).sort().join('\n');
}

const blankedComments = (s) => s.replace(/\/\/[^\n]*/g, '').replace(/\/\*[\s\S]*?\*\//g, '');

function statements(text) {
  const code = blanked(text);
  const out = [];
  let depth = 0, from = 0;
  for (let i = 0; i < code.length; i++) {
    if (code[i] === '{') depth++;
    else if (code[i] === '}') { depth--; if (!depth && !/^\s*[;,)=.]/.test(code.slice(i + 1)) && !isField(code.slice(from, i))) from = i + 1; }
    else if (code[i] === ';' && !depth) { if (isField(code.slice(from, i))) out.push(text.slice(from, i)); from = i + 1; }
  }
  return out;
}

function isField(statement) {
  const plain = bodiesOut(statement).replace(/\[[^\]]*\]/g, ' ');
  const equals = plain.search(/=(?![=>])/), arrow = plain.indexOf('=>'), paren = plain.indexOf('(');
  if (/\b(?:using|delegate|namespace)\b/.test(plain)) return false;
  if (arrow >= 0 && (equals < 0 || arrow < equals)) return false;
  const tuple = /^\s*(?:(?:public|private|internal|protected|static|readonly|const|volatile|new)\s+)*\(/.test(plain);
  return paren < 0 || tuple || (equals >= 0 && equals < paren);
}

export function worldOf(ctx, L, dotnet) {
  const files = new Set([...ctx.s.units.keys(), ...(ctx.s.helpers?.keys() ?? []), ...[...L.projects.keys()].flatMap((p) => compiledBy(p, L)), ...ctx.tracked.filter((f) => /^(packages|core\/UnityMath)\/.*\.cs$/.test(f))].filter((f) => f.endsWith('.cs') && ctx.read(f) != null));
  const text = (f) => ctx.read(f)?.replace(/\r\n/g, '\n') ?? null;
  const whole = new Map(), unrun = new Map(), defines = new Map(), byType = new Map();
  const kept = (map, make) => (f) => { if (!map.has(f)) map.set(f, make(f)); return map.get(f); };
  const w = {
    ctx, L, dotnet, files, text,
    whole: kept(whole, (f) => (text(f) == null ? null : digest(asBuilt(f, text(f))))),
    unrun: kept(unrun, (f) => (text(f) == null ? null : digest(countsUnrun(text(f))))),
    defines: kept(defines, (f) => new Set([...typesDefined(text(f)), ...[...blanked(text(f)).matchAll(/\b(?:class|struct|interface|enum|record)\s+([A-Za-z_]\w*)/g)].map((m) => m[1])])),
    byType,
  };
  for (const f of files) for (const t of w.defines(f)) byType.set(t, [...(byType.get(t) ?? []), f]);
  return w;
}

function builtInto(p, w) {
  w.builtInto ??= new Map();
  if (!w.builtInto.has(p)) w.builtInto.set(p, new Set([...compiledBy(p, w.L), ...(p === restProject ? w.ctx.s.units.keys() : [])]));
  return w.builtInto.get(p);
}

export function filesRan(x, types, w) {
  const built = builtInto(x.p, w);
  return [...new Set([x.file, ...types.flatMap((t) => w.byType.get(t) ?? []).filter((f) => built.has(f) && !onlyTell.has(f))])].sort();
}

function builtAs(x, w) {
  const all = [x.p, ...projectRefs(x.p, w.ctx.read(x.p) ?? ''), ...buildFiles];
  return digest([w.dotnet, ...all.map((f) => `${f} ${w.whole(f)}`)].join('\n'));
}

function dataOf(ran, w) {
  const out = new Set();
  for (const f of ran) {
    const t = w.text(f);
    if (t == null) continue;
    for (const d of namedData(t, w.ctx)) out.add(d);
    for (const m of t.matchAll(/([\w.-]+\.(?:cs|shader|hlsl|compute))"/g)) for (const d of codeNamed(m[1], w)) out.add(d);
  }
  return Object.fromEntries([...out].sort().map((f) => [f, w.whole(f)]));
}

function codeNamed(name, w) {
  if (!w.byName) {
    w.byName = new Map();
    for (const f of w.ctx.tracked) if (/\.(cs|shader|hlsl|compute)$/.test(f)) { const n = f.split('/').pop(); w.byName.set(n, [...(w.byName.get(n) ?? []), f]); }
  }
  return w.byName.get(name) ?? [];
}

export function treeOf(w) {
  const files = Object.fromEntries([...w.files].sort().map((f) => [f, `${w.whole(f)} ${w.unrun(f)}`]));
  return { id: digest(JSON.stringify(files)), files };
}

export function keptOf(x, types, w, tree) {
  const ran = filesRan(x, types, w);
  return { ran, data: dataOf(ran, w), built: builtAs(x, w), tree: tree.id };
}

const soughtIn = (t) => [...t.matchAll(/typeof\((\w+)\)\.IsAssignableFrom\(|\.IsSubclassOf\(typeof\((\w+)\)\)/g)].map((m) => m[1] ?? m[2]);
const addsItself = /\[\s*(?:UnityEngine\.)?RuntimeInitializeOnLoadMethod\b|\[\s*SetUpFixture\b|\[\s*ModuleInitializer\b/;

export function movedSince(x, kept, tree, w) {
  if (!kept?.ran || !tree) return 'what it runs is not known yet';
  if (kept.built !== builtAs(x, w)) return 'how its tests are built';
  const ran = new Set(kept.ran);
  for (const f of ran) if (w.whole(f) !== (tree[f]?.split(' ')[0] ?? null)) return `runs ${f}`;
  const data = dataOf(kept.ran, w);
  for (const f of new Set([...Object.keys(data), ...Object.keys(kept.data)])) if (data[f] !== kept.data[f]) return `reads ${f}`;
  const walks = /\.GetTypes\(\)/.test(w.text(x.file) ?? '');
  const sought = new Set(kept.ran.flatMap((f) => soughtIn(w.text(f) ?? '')));
  const types = new Set(kept.ran.flatMap((f) => [...w.defines(f)]));
  for (const f of readsOf(x, w.ctx, w.L)) {
    if (!w.files.has(f) || ran.has(f) || onlyTell.has(f)) continue;
    const was = tree[f];
    if (was) {
      if (walks && was.split(' ')[0] !== w.whole(f)) return `looks through ${f}`;
      if (was.split(' ')[1] !== w.unrun(f)) return `a constant, a field or a base in ${f}`;
      continue;
    }
    if (walks) return `looks through ${f}, new`;
    const t = w.text(f);
    if (addsItself.test(blanked(t))) return `runs ${f} at the start, new`;
    if ([...w.defines(f)].some((n) => types.has(n))) return `more of a type it runs in ${f}, new`;
    if (sought.size && [...blanked(t).matchAll(/\b(?:class|struct|record|interface)\s+\w+[^{;:]*:([^{;]*)/g)].some((m) => m[1].split(/\W+/).some((n) => sought.has(n)))) return `looks for ${f}, new`;
  }
  return null;
}
