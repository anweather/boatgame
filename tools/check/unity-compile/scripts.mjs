// The C# half of unity-compile: each assembly compiled by Unity's own compiler for the Editor and both players, in the order they stand on each other, what has not changed since taken from .cache.
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, readdirSync, utimesSync, writeFileSync } from 'node:fs';
import { cpus } from 'node:os';
import path from 'node:path';
import { partOf } from './editor.mjs';
import { opened } from './host.mjs';

const slashed = (f) => f.split(path.sep).join('/');
const hashOf = (...parts) => { const h = createHash('sha1'); for (const p of parts) h.update(p).update('\0'); return h.digest('hex'); };
const always = new Set(['DEBUG', 'TRACE', 'UNITY_ASSERTIONS', 'UNITY_EDITOR']);
const dllsIn = (folder) => (folder && existsSync(folder) ? readdirSync(folder).filter((f) => f.endsWith('.dll')).map((f) => path.join(folder, f)) : []);

export function askedDefines(text) {
  const words = new Set();
  for (const m of text.matchAll(/^[ \t]*#[ \t]*(?:el)?if\b(.*)$|\bConditional(?:Attribute)?\s*\(\s*"(\w+)"/gm)) {
    if (m[2]) words.add(m[2]);
    else for (const w of m[1].replace(/\/\/.*/, '').matchAll(/[A-Za-z_]\w*/g)) words.add(w[0]);
  }
  return words;
}

export function systemReferences(data) {
  const standard = partOf(data, 'NetStandard'), framework = partOf(data, path.join('UnityReferenceAssemblies', 'unity-4.8-api')), engine = partOf(data, path.join('Managed', 'UnityEngine'));
  const players = ['WindowsStandaloneSupport', 'windowsstandalonesupport', 'MacStandaloneSupport', 'LinuxStandaloneSupport'].map((p) => partOf(data, path.join('PlaybackEngines', p, 'Variations', 'mono', 'Managed')) ?? partOf(path.dirname(data), path.join('PlaybackEngines', p, 'Variations', 'mono', 'Managed')));
  const ofUnity = (f) => /^Unity(Engine|Editor)[^/\\]*\.dll$/.test(path.basename(f)), player = players.find(Boolean);
  return {
    standard: [path.join(standard, 'ref', '2.1.0'), path.join(standard, 'compat', '2.1.0', 'shims', 'netfx'), path.join(standard, 'compat', '2.1.0', 'shims', 'netstandard'), path.join(standard, 'Extensions', '2.0.0')].flatMap((f) => dllsIn(f)),
    framework: ['mscorlib', 'System', 'System.Core', 'System.Runtime.Serialization', 'System.Xml', 'System.Xml.Linq', 'System.Numerics', 'System.Numerics.Vectors', 'System.Net.Http', 'System.IO.Compression', 'Microsoft.CSharp', 'System.Data', 'System.Data.DataSetExtensions', 'System.Drawing', 'System.IO.Compression.FileSystem', 'System.ComponentModel.Composition', 'System.Transactions'].map((n) => path.join(framework, `${n}.dll`)).filter(existsSync).concat(dllsIn(path.join(framework, 'Facades'))),
    editor: dllsIn(engine).filter(ofUnity),
    player: dllsIn(player).filter((f) => ofUnity(f) && !path.basename(f).startsWith('UnityEditor')),
    playerFrom: player,
  };
}

function generatorsFor(data, sources) {
  const folder = partOf(data, path.join('Tools', 'BuildPipeline', 'Unity.SourceGenerators'), path.join('BuildPipeline', 'Unity.SourceGenerators'));
  const named = [];
  if (/\bUxml(Element|Object)\b/.test(sources)) named.push('Unity.UIToolkit.SourceGenerator.dll');
  if (/\b(GeneratePropertyBag|CreateProperty|GeneratePropertyBagsFor\w+)\b/.test(sources)) named.push('Unity.Properties.SourceGenerator.dll');
  return folder ? named.map((n) => path.join(folder, n)).filter(existsSync) : [];
}

export function errorsIn(said, root) {
  return said.flatMap((line) => {
    const m = /^(.*?)\((\d+),\d+\): error (\w+): (.*)$/.exec(line);
    if (m) return [`${path.isAbsolute(m[1]) ? slashed(path.relative(root, m[1])) : slashed(m[1])}:${m[2]}: ${m[3]}: ${m[4]}`];
    const bare = /^error (\w+): (.*)$/.exec(line);
    return [bare ? `${bare[1]}: ${bare[2]}` : line];
  });
}

export function gathered(results, targets) {
  const at = new Map();
  for (const { assembly, target, errors } of results) for (const e of errors) {
    if (!at.has(e)) at.set(e, { assembly, targets: new Set() });
    at.get(e).targets.add(target);
  }
  return [...at].map(([e, { assembly, targets: seen }]) => `${e} [${assembly}${seen.size === targets.length ? '' : `, ${targets.filter((t) => seen.has(t.id)).map((t) => t.name).join(' and ')} only`}]`);
}

export async function compileAll({ plans, targets, version, data, cache, root }) {
  const out = path.join(cache, 'assemblies'), notes = path.join(cache, 'notes.json');
  mkdirSync(out, { recursive: true });
  const system = systemReferences(data);
  if (!system.player) throw new Error(`no player's assemblies under ${data}`);
  let known = {};
  try { known = JSON.parse(readFileSync(notes, 'utf8')); } catch { known = {}; }
  const read = new Map();
  const sourcesOf = (a) => {
    if (read.has(a.name)) return read.get(a.name);
    let note = a.ours ? null : known[`${a.id} ${a.name}`];
    if (!note) {
      const texts = a.files.map((f) => readFileSync(f)), all = texts.map(String).join('\n');
      note = { hash: hashOf(...a.files.flatMap((f, i) => [a.ours ? slashed(path.relative(root, f)) : path.basename(f), texts[i]])), asks: [...askedDefines(all)], generators: generatorsFor(data, all).map((g) => path.basename(g)) };
      if (!a.ours) known[`${a.id} ${a.name}`] = note;
    }
    read.set(a.name, note);
    return note;
  };
  const stamps = new Map(), stampOf = (f) => { if (!stamps.has(f)) stamps.set(f, f.startsWith(data) ? path.relative(data, f) : hashOf(readFileSync(f))); return stamps.get(f); };
  let host = null, compiled = 0, taken = 0;

  const flying = new Map();
  function compile(a, target, refs) {
    const note = sourcesOf(a), defines = [...a.defines].filter((d) => always.has(d) || note.asks.includes(d)).sort();
    const generators = note.generators.map((n) => path.join(partOf(data, path.join('Tools', 'BuildPipeline', 'Unity.SourceGenerators'), path.join('BuildPipeline', 'Unity.SourceGenerators')), n));
    const analyzers = [...(a.ours ? a.checks : []), ...generators];
    const engine = a.engine ? (target.editor ? 'editor' : 'player') : 'none';
    const mine = a.needs.map((n) => refs.get(n));
    const key = hashOf(...(a.ours ? [root] : []), a.name, note.hash, defines.join(), a.standard ? 'standard' : 'framework', engine, String(a.unsafe), version, ...a.plugins.map(stampOf), ...analyzers.map(stampOf), ...a.needs.map((n, i) => `${n} ${mine[i].hash}`));
    if (!flying.has(key)) flying.set(key, fresh(a, key, { defines, analyzers, engine, mine }));
    return flying.get(key);
  }

  async function fresh(a, key, { defines, analyzers, engine, mine }) {
    const folder = path.join(out, key), result = path.join(folder, 'result.json'), dll = path.join(folder, `${a.name}.dll`), file = path.join(folder, 'ref', `${a.name}.dll`);
    if (existsSync(result)) {
      taken++;
      const now = new Date();
      utimesSync(folder, now, now);
      return JSON.parse(readFileSync(result, 'utf8'));
    }
    compiled++;
    mkdirSync(path.dirname(file), { recursive: true });
    const lines = ['-target:library', '-langversion:9.0', '-nostdlib', '-deterministic', '-debug-', '-optimize-', '-utf8output', '-preferreduilang:en-US', '-nologo', '-fullpaths', '-warn:0', a.unsafe ? '-unsafe+' : '-unsafe-', `-out:"${dll}"`, `-refout:"${file}"`, ...defines.map((d) => `-define:${d}`)];
    for (const r of [...(a.standard ? system.standard : system.framework), ...(engine === 'none' ? [] : system[engine]), ...a.plugins, ...mine.map((m) => m.file)]) lines.push(`-r:"${r}"`);
    for (const f of analyzers) lines.push(`-analyzer:"${f}"`);
    const call = path.join(folder, 'call.rsp');
    writeFileSync(call, [...lines, ...a.files.map((f) => `"${f}"`)].join('\n'));
    host ??= opened('Scripts', data, cache);
    const errors = errorsIn((await host.ask(call)).errors, root);
    if (errors.some((e) => e.startsWith('HOST'))) return { errors };
    const whole = errors.length ? { errors } : { errors, file, hash: hashOf(readFileSync(file)) };
    writeFileSync(result, JSON.stringify(whole));
    return whole;
  }

  const jobs = new Map();
  for (const t of targets) for (const a of plans.get(t.id).values()) jobs.set(`${t.id} ${a.name}`, { target: t, a });
  const finished = new Map(targets.map((t) => [t.id, new Map()])), results = [], untried = new Set(), running = new Map(), under = new Map();
  const most = Math.max(2, cpus().length);
  for (const [id, plan] of plans) for (const a of plan.values()) for (const n of a.needs) under.set(`${id} ${n}`, [...(under.get(`${id} ${n}`) ?? []), a.name]);
  const heights = new Map(), height = (id, name) => { const k = `${id} ${name}`; if (!heights.has(k)) { heights.set(k, 0); heights.set(k, 1 + Math.max(0, ...(under.get(k) ?? []).map((n) => height(id, n)))); } return heights.get(k); };
  const order = [...jobs].sort(([, x], [, y]) => height(y.target.id, y.a.name) - height(x.target.id, x.a.name));
  const waiting = new Map(order);
  while (waiting.size || running.size) {
    for (const [k, job] of waiting) {
      const refs = finished.get(job.target.id);
      if (job.a.needs.some((n) => refs.has(n) && !refs.get(n))) { waiting.delete(k); refs.set(job.a.name, null); if (job.a.ours) untried.add(job.a.name); continue; }
      if (running.size >= most || !job.a.needs.every((n) => refs.get(n))) continue;
      waiting.delete(k);
      running.set(k, compile(job.a, job.target, refs).then((r) => ({ k, job, r })));
    }
    if (!running.size) { if (waiting.size && ![...waiting.values()].some((j) => j.a.needs.some((n) => finished.get(j.target.id).get(n) === null))) { for (const j of waiting.values()) results.push({ assembly: j.a.name, target: j.target.id, errors: [`${j.a.file}:1: its references go round in a circle`] }); break; } continue; }
    const { k, job, r } = await Promise.race(running.values());
    running.delete(k);
    finished.get(job.target.id).set(job.a.name, r.errors.length ? null : r);
    results.push({ assembly: job.a.name, target: job.target.id, errors: r.errors, call: r.file && path.join(path.dirname(path.dirname(r.file)), 'call.rsp') });
  }
  writeFileSync(notes, JSON.stringify(known));
  await host?.close();
  for (const r of results) if (r.errors.length) untried.delete(r.assembly);
  return { results, untried: [...untried], compiled, taken };
}
