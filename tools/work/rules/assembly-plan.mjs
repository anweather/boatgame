// A plan of the game's assemblies over the module map (T118, R07; docs/design/studies/T118/): which modules each assembly holds, bottom up, and from the code what each must reference, the C# types it names in an assembly it may not reference (an upward crossing, which the compiler would refuse), the files that must move into its folder or out of it, the packages its files use, and what recompiles when it changes.
import { moduleOf, csharpReferences, cycles, boat } from './modules.mjs';

export const packages = [
  ['Netcode', /\busing Unity\.Netcode\b|\bUnity\.Netcode\.|\bNetworkBehaviour\b|\bINetworkSerializ\w*\b|\bNetworkManager\b/],
  ['Transport', /Unity\.Networking\.Transport|\bUnityTransport\b/],
  ['Services', /\bUnity\.Services\.(?!Vivox)/],
  ['Vivox', /\bVivox\w*/],
  ['InputSystem', /\bUnityEngine\.InputSystem\b/],
  ['URP', /\bUnityEngine\.Rendering\.Universal\b|\bScriptableRendererFeature\b|\bRenderGraph\b/],
  ['RenderCore', /\busing UnityEngine\.Rendering;|\bUnityEngine\.Rendering\.(?!Universal)\w/],
  ['Mathematics', /\bUnity\.Mathematics\b/],
  ['Collections', /\bUnity\.Collections\b/],
  ['Burst', /\bUnity\.Burst\b|\[BurstCompile/],
  ['Jobs', /\bUnity\.Jobs\b/],
  ['Profiling', /\bUnity\.Profiling\b/],
  ['UnityEditor', /\bUnityEditor\b/],
  ['NUnit', /\busing NUnit\b/],
];

export const isPackage = (name) => /^Unity(Engine|Editor)?\./.test(name);

export function readPlan(text, map) {
  const assemblies = [], placed = [], of = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const words = l.split(/\s+/);
    if (words[0] === 'assembly') {
      const [, name, home, ...rest] = words;
      const modules = rest.filter((w) => !/^[+-]/.test(w));
      const plus = rest.filter((w) => w.startsWith('+')).map((w) => w.slice(1));
      const minus = rest.filter((w) => w.startsWith('-')).map((w) => w.slice(1));
      if (!name || !home) throw new Error(`plan: an assembly row is a name, its folder (or -) and its modules: ${l}`);
      if (assemblies.some((a) => a.name === name)) throw new Error(`plan: assembly ${name} named twice`);
      for (const m of modules) {
        if (!map.uses.has(m)) throw new Error(`plan: no such module ${m} (${name})`);
        if (of.has(m)) throw new Error(`plan: module ${m} in ${of.get(m)} and ${name}`);
        of.set(m, name);
      }
      assemblies.push({ name, home: home === '-' ? null : home, modules, plus, minus });
      continue;
    }
    if (words[0] === 'place' && words.length === 3) { placed.push({ at: words[1], assembly: words[2] }); continue; }
    if (words[0] === 'module' || words.length === 2) continue;
    throw new Error(`plan: a row is "assembly <name> <folder> <modules...>" or "place <path> <assembly>": ${l}`);
  }
  for (const a of assemblies) for (const u of [...a.plus, ...a.minus]) if (u !== '*' && !isPackage(u) && !assemblies.some((b) => b.name === u)) throw new Error(`plan: ${a.name} references no such assembly ${u}`);
  for (const p of placed) if (!assemblies.some((a) => a.name === p.assembly)) throw new Error(`plan: place ${p.at} in no such assembly ${p.assembly}`);
  const missing = map.order.filter((m) => !of.has(m));
  if (missing.length) throw new Error(`plan: modules in no assembly: ${missing.join(', ')}`);
  const refs = new Map();
  assemblies.forEach((a, i) => {
    const set = new Set();
    for (const m of a.modules) for (const u of map.uses.get(m)) {
      if (u === '*') for (const b of assemblies.slice(0, i)) set.add(b.name);
      else set.add(of.get(u));
    }
    for (const u of a.plus) {
      if (u === '*') for (const b of assemblies.slice(0, i)) set.add(b.name);
      else set.add(u);
    }
    for (const u of a.minus) set.delete(u);
    set.delete(a.name);
    refs.set(a.name, set);
  });
  return { assemblies, placed, of, refs };
}

export function assemblyMap(map, plan) {
  const rows = [
    ...plan.placed.map((p) => ({ at: p.at, module: p.assembly })),
    ...map.rows.map((r) => ({ at: r.at, module: plan.of.get(r.module) })),
  ];
  const uses = new Map(plan.assemblies.map((a) => [a.name, plan.refs.get(a.name)]));
  return { rows, uses, order: plan.assemblies.map((a) => a.name) };
}

export function assemblyOf(path, map, plan) {
  const m = moduleOf(path, assemblyMap(map, plan));
  return m || null;
}

const reverse = (refs) => {
  const by = new Map([...refs.keys()].map((k) => [k, new Set()]));
  for (const [a, set] of refs) for (const b of set) by.get(b)?.add(a);
  return by;
};

const reach = (start, edges) => {
  const seen = new Set(), todo = [start];
  while (todo.length) for (const n of edges.get(todo.pop()) ?? []) if (!seen.has(n)) { seen.add(n); todo.push(n); }
  return seen;
};

const homeOf = (inner, rows, placed = []) => {
  let best = null, at = '';
  for (const r of rows.values()) if (r.home && inner.startsWith(r.home) && r.home.length > at.length) { best = r; at = r.home; }
  for (const p of placed) if (p.at.endsWith('/') && inner.startsWith(p.at) && p.at.length > at.length) { best = rows.get(p.assembly); at = p.at; }
  return best;
};

export function planReport(files, map, plan, crossings = true) {
  const amap = assemblyMap(map, plan);
  const cs = new Map([...files].filter(([p]) => p.endsWith('.cs') && p.startsWith(boat)));
  const refs = crossings ? csharpReferences(cs, amap).refs : [];
  const rows = new Map(plan.assemblies.map((a) => [a.name, { ...a, files: [], lines: 0, crossings: new Map(), usedTypes: new Map(), moveIn: [], swallowed: [], packages: new Map() }]));
  for (const [path, text] of cs) {
    const a = moduleOf(path, amap);
    if (!a) continue;
    const row = rows.get(a);
    row.files.push(path);
    row.lines += text.split('\n').length;
    const inner = path.slice(boat.length);
    const holder = homeOf(inner, rows, plan.placed);
    if (row.home && holder !== row) row.moveIn.push(inner);
    if (holder && holder !== row) holder.swallowed.push(`${inner} (${a})`);
    for (const [name, re] of packages) if (re.test(text)) row.packages.set(name, (row.packages.get(name) ?? 0) + 1);
  }
  for (const r of refs) {
    if (!r.from || !r.to || r.from === r.to) continue;
    const row = rows.get(r.from);
    const k = `${r.path.slice(boat.length)} ${r.target}`;
    const into = plan.refs.get(r.from).has(r.to) ? row.usedTypes : row.crossings;
    if (!into.has(k)) into.set(k, { path: r.path.slice(boat.length), target: r.target, to: r.to, lines: [] });
    into.get(k).lines.push(r.line);
  }
  for (const row of rows.values()) {
    row.refs = plan.refs.get(row.name);
    row.needed = new Set([...row.usedTypes.values()].map((u) => u.to));
  }
  const back = reverse(new Map([...rows].map(([k, r]) => [k, r.needed])));
  for (const row of rows.values()) row.recompiles = [...reach(row.name, back)];
  const loops = cycles(plan.refs, plan.assemblies.map((a) => a.name));
  return { rows, loops };
}

export function planText(report, { crossingsOf, into } = {}) {
  const out = [];
  if (into) {
    if (!report.rows.has(into)) throw new Error(`no assembly ${into} in the plan`);
    for (const row of report.rows.values()) for (const [kind, m] of [['uses', row.usedTypes], ['crosses', row.crossings]]) for (const c of m.values()) if (c.to === into) out.push(`${row.name} ${kind} ${into}  ${String(c.lines.length).padStart(3)}  ${c.path}:${c.lines.slice(0, 8).join(',')}  ${c.target}`);
    return out.join('\n');
  }
  const sum = (m) => [...m.values()].reduce((n, c) => n + c.lines.length, 0);
  if (crossingsOf === 'moves') {
    for (const row of report.rows.values()) {
      for (const f of row.moveIn) out.push(`${row.name} takes in  ${f}`);
      for (const f of row.swallowed) out.push(`${row.name} swallows  ${f}`);
    }
    return out.join('\n');
  }
  if (crossingsOf) {
    const row = report.rows.get(crossingsOf);
    if (!row) throw new Error(`no assembly ${crossingsOf} in the plan`);
    for (const c of [...row.crossings.values()].sort((a, b) => a.to.localeCompare(b.to) || b.lines.length - a.lines.length)) out.push(`${row.name} > ${c.to}  ${String(c.lines.length).padStart(3)}  ${c.path}:${c.lines.slice(0, 8).join(',')}  ${c.target}`);
    return out.join('\n');
  }
  out.push('assembly | folder | files | lines | may reference (the map) | references it needs (types named) | upward crossings (file and type pairs, uses) | into | files to move in | files its folder swallows | packages | assemblies recompiled with it (over the references it needs)');
  for (const row of report.rows.values()) {
    const into = new Map();
    for (const c of row.crossings.values()) into.set(c.to, (into.get(c.to) ?? 0) + 1);
    const pk = [...row.packages].map(([k, n]) => `${k} ${n}`).join(', ') || '-';
    out.push([row.name, row.home ?? '-', row.files.length, row.lines, row.refs.size, [...row.needed].join(' ') || '-', `${row.crossings.size} (${sum(row.crossings)})`, [...into].map(([k, n]) => `${k} ${n}`).join(', ') || '-', row.moveIn.length, row.swallowed.length, pk, row.recompiles.length].join(' | '));
  }
  out.push(report.loops.length ? `loops in the plan's references: ${report.loops.map((l) => l.join(' ')).join('; ')}` : 'loops in the plan\'s references: none');
  return out.join('\n');
}
