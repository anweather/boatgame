// The assemblies Unity would make of the game and its packages, read from the .asmdef, .asmref and .dll.meta files: each one's sources, defines and references for the Editor, a Windows player and a Mac player.
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';

const slashed = (f) => f.split(path.sep).join('/');
const json = (file) => JSON.parse(readFileSync(file, 'utf8').replace(/^﻿/, ''));
const skipped = (name) => name.startsWith('.') || name.endsWith('~') || name === 'cvs' || name.endsWith('.tmp');

const renamed = { 'Unity.ugui': 'UnityEngine.UI', 'Unity.ugui.Editor': 'UnityEditor.UI' };
const givenToAll = ['UnityEngine.UI', 'UnityEditor.UI'];

export const targets = [
  { id: 'editor', name: 'the Editor', platform: 'Editor', editor: true },
  { id: 'windows', name: 'the Windows player', platform: 'WindowsStandalone64', plugin: 'Win64', editor: false },
  { id: 'mac', name: 'the Mac player', platform: 'macOSStandalone', plugin: 'OSXUniversal', editor: false },
];

export function walk(folder, at = '') {
  return readdirSync(path.join(folder, at), { withFileTypes: true }).flatMap((e) => {
    if (skipped(e.name)) return [];
    const f = at ? `${at}/${e.name}` : e.name;
    return e.isDirectory() ? walk(folder, f) : [f];
  });
}

export function versionDefinesOfUnity(version) {
  const [major, minor, patch] = version.split(/[.a-z]/).map(Number);
  const years = [[5, [3, 4, 5, 6]], [2017, [1, 2, 3, 4]], [2018, [1, 2, 3, 4]], [2019, [1, 2, 3, 4]], [2020, [1, 2, 3]], [2021, [1, 2, 3]], [2022, [1, 2, 3]], [2023, [1, 2, 3]]];
  const older = years.flatMap(([year, minors]) => minors.map((m) => `UNITY_${year}_${m}_OR_NEWER`));
  const same = Array.from({ length: minor + 1 }, (_, m) => `UNITY_${major}_${m}_OR_NEWER`);
  return [...older, ...same, `UNITY_${major}`, `UNITY_${major}_${minor}`, `UNITY_${major}_${minor}_${patch}`];
}

export function settingsOf(unity) {
  const text = readFileSync(path.join(unity, 'ProjectSettings', 'ProjectSettings.asset'), 'utf8');
  const number = (key, otherwise) => Number(new RegExp(`^  ${key}: (\\d+)`, 'm').exec(text)?.[1] ?? otherwise);
  const own = /^ {2}scriptingDefineSymbols:\n((?: {4}.*\n)*)/m.exec(text)?.[1] ?? '';
  return {
    netStandard: number('apiCompatibilityLevel', 6) === 6,
    editorNetStandard: number('editorAssembliesCompatibilityLevel', 1) === 3,
    input: number('activeInputHandler', 0),
    il2cpp: /^ {2}scriptingBackend:\n(?: {4}.*\n)*? {4}Standalone: 1/m.test(text),
    defines: (/^ {4}Standalone: (.*)$/m.exec(own)?.[1] ?? '').split(';').map((d) => d.trim()).filter(Boolean),
  };
}

export function definesFor(target, version, settings) {
  const all = [...versionDefinesOfUnity(version), ...settings.defines, 'UNITY_64', 'PLATFORM_ARCH_64', 'CSHARP_7_OR_LATER', 'CSHARP_7_3_OR_NEWER', 'TRACE', 'ENABLE_AUDIO', 'ENABLE_CACHING', 'ENABLE_CLOTH', 'ENABLE_MICROPHONE', 'ENABLE_MULTIPLE_DISPLAYS', 'ENABLE_PHYSICS', 'ENABLE_TEXTURE_STREAMING', 'ENABLE_VIRTUALTEXTURING', 'ENABLE_UNITYWEBREQUEST', 'ENABLE_VIDEO', 'ENABLE_VR', 'ENABLE_WEBCAM', 'ENABLE_WWW', 'ENABLE_BURST_AOT', 'ENABLE_MANAGED_JOBS', 'ENABLE_AR', 'ENABLE_DIRECTOR', 'ENABLE_TERRAIN', 'ENABLE_TILEMAP', 'ENABLE_TIMELINE', 'ENABLE_MONO_BDWGC', 'UNITY_STANDALONE'];
  if (settings.input !== 0) all.push('ENABLE_INPUT_SYSTEM');
  if (settings.input !== 1) all.push('ENABLE_LEGACY_INPUT_MANAGER');
  all.push((settings.il2cpp || target.id === 'mac') && !target.editor ? 'ENABLE_IL2CPP' : 'ENABLE_MONO');
  if (target.id === 'mac') all.push('UNITY_STANDALONE_OSX', 'PLATFORM_STANDALONE_OSX', 'PLATFORM_STANDALONE');
  else all.push('UNITY_STANDALONE_WIN', 'PLATFORM_STANDALONE_WIN', 'PLATFORM_STANDALONE', 'ENABLE_NVIDIA', 'ENABLE_AMD');
  if (target.editor) all.push('UNITY_EDITOR', 'UNITY_EDITOR_64', 'UNITY_EDITOR_WIN', 'UNITY_INCLUDE_TESTS', 'UNITY_ASSERTIONS', 'DEBUG', 'ENABLE_PROFILER', 'ENABLE_UNITY_COLLECTIONS_CHECKS', 'ENABLE_CLOUD_SERVICES', 'ENABLE_EDITOR_HUB_LICENSE');
  return new Set(all);
}

const profileDefines = (standard) => (standard ? ['NET_STANDARD', 'NET_STANDARD_2_0', 'NET_STANDARD_2_1', 'NETSTANDARD', 'NETSTANDARD2_1'] : ['NET_4_6', 'NET_UNITY_4_8']);

function parts(version) {
  const m = /^(\d+)(?:\.(\d+))?(?:\.(\d+))?(.*)$/.exec(version.trim());
  if (!m) return null;
  return { numbers: [m[1], m[2] ?? 0, m[3] ?? 0].map(Number), rest: m[4] };
}

export function compareVersions(a, b) {
  const x = parts(a), y = parts(b);
  for (let i = 0; i < 3; i++) if (x.numbers[i] !== y.numbers[i]) return x.numbers[i] - y.numbers[i];
  const stage = (rest) => (rest === '' ? 'z' : rest.replace(/^[-.]/, ''));
  return stage(x.rest).localeCompare(stage(y.rest), 'en', { numeric: true });
}

export function inRange(version, expression) {
  const range = expression.trim();
  if (!range) return true;
  const m = /^([[(])\s*([^,\])]*)\s*(?:(,)\s*([^\])]*))?\s*([\])])$/.exec(range);
  if (!m) return !parts(range) || compareVersions(version, range) >= 0;
  const [, open, low, comma, high, close] = m;
  if (!comma) return compareVersions(version, low) === 0;
  if (low && compareVersions(version, low) < (open === '[' ? 0 : 1)) return false;
  return !high || compareVersions(version, high) <= (close === ']' ? 0 : -1);
}

export const constraintsHold = (constraints, defines) => constraints.every((c) => c.split('||').some((one) => { const d = one.trim(); return d.startsWith('!') ? !defines.has(d.slice(1).trim()) : defines.has(d); }));

export function pluginOf(meta) {
  const list = (key) => (new RegExp(`^ {2}${key}:\\n((?: {2}- .*\\n)*)`, 'm').exec(meta)?.[1] ?? '').split('\n').map((l) => l.replace(/^ {2}- /, '').replace(/^['"]|['"]$/g, '')).filter(Boolean);
  const platforms = new Map(), leftOut = new Set([...meta.matchAll(/^\s+Exclude (\w+): 1$/gm)].map((m) => m[1]));
  for (const m of meta.matchAll(/- first:\n\s+(.*?):(.*)\n\s+second:\n\s+enabled: (\d)/g)) platforms.set(m[1].replace(/'/g, '') ? `${m[2].trim() || m[1].trim()}` : `${m[2].trim()}*`, m[3] === '1');
  for (const m of meta.matchAll(/^ {4}(\w+):\n {6}enabled: (\d)/gm)) platforms.set(m[1], m[2] === '1');
  return {
    analyzer: /^labels:\n(?:- .*\n)*- RoslynAnalyzer$/m.test(meta),
    explicit: /^\s+isExplicitlyReferenced: 1$/m.test(meta),
    constraints: list('defineConstraints'),
    enabled: (platform) => (platforms.get('Any') ? !leftOut.has(platform) : platforms.get(platform) ?? false),
  };
}

export function isManaged(bytes) {
  if (bytes.length < 0x40 || bytes.readUInt16LE(0) !== 0x5a4d) return false;
  const pe = bytes.readUInt32LE(0x3c), optional = pe + 24, wide = bytes.readUInt16LE(optional) === 0x20b;
  return bytes.readUInt32LE(optional + (wide ? 112 : 96) + 14 * 8) !== 0;
}

export function readFolder(folder, { ours, id, version, shown }) {
  const files = walk(folder), byFolder = new Map(), assemblies = [], plugins = [], loose = [];
  const full = (f) => path.join(folder, f), dirOf = (f) => path.posix.dirname(f);
  for (const f of files) {
    if (f.endsWith('.asmdef')) {
      const d = json(full(f)), guid = existsSync(full(`${f}.meta`)) ? /^guid: (\w+)/m.exec(readFileSync(full(`${f}.meta`), 'utf8'))?.[1] : null;
      const a = { name: d.name, file: shown(f), folder: dirOf(f), root: folder, guid, ours, id, version, sources: [], analyzers: [], includePlatforms: d.includePlatforms ?? [], excludePlatforms: d.excludePlatforms ?? [], references: d.references ?? [], unsafe: d.allowUnsafeCode ?? false, override: d.overrideReferences ?? false, precompiled: d.precompiledReferences ?? [], constraints: d.defineConstraints ?? [], versionDefines: d.versionDefines ?? [], engine: !d.noEngineReferences };
      assemblies.push(a);
      byFolder.set(a.folder, a);
    } else if (f.endsWith('.asmref')) byFolder.set(dirOf(f), { joins: json(full(f)).reference, file: shown(f) });
    else if (f.endsWith('.dll')) {
      const meta = existsSync(full(`${f}.meta`)) ? readFileSync(full(`${f}.meta`), 'utf8') : '';
      if (isManaged(readFileSync(full(f)))) plugins.push({ file: full(f), name: path.posix.basename(f), folder: dirOf(f), ours, ...pluginOf(meta) });
    }
  }
  const holder = (at) => { for (let d = at; ; d = path.posix.dirname(d)) { if (byFolder.has(d)) return byFolder.get(d); if (d === '.') return null; } };
  for (const f of files.filter((f) => f.endsWith('.cs'))) {
    const a = holder(dirOf(f));
    if (!a) loose.push(shown(f));
    else if (a.joins) (a.adds ??= []).push(f);
    else a.sources.push(f);
  }
  for (const p of plugins.filter((p) => p.analyzer)) holder(p.folder)?.analyzers?.push(p.file);
  return { assemblies, loose, plugins: plugins.filter((p) => !p.analyzer), joins: [...byFolder.values()].filter((a) => a.joins).map((a) => ({ to: a.joins, adds: a.adds ?? [], file: a.file, root: folder })) };
}

export function wholeOf(folders) {
  const read = folders.map(({ folder, ...rest }) => readFolder(folder, rest));
  const assemblies = new Map(read.flatMap((r) => r.assemblies).map((a) => [a.name, a])), byGuid = new Map([...assemblies.values()].map((a) => [a.guid, a]));
  const named = (r) => (r.startsWith('GUID:') ? byGuid.get(r.slice(5)) : assemblies.get(r) ?? assemblies.get(renamed[r]));
  const faults = read.flatMap((r) => r.loose.map((f) => `${f}:1: in no assembly: no .asmdef in its folder or above it`));
  for (const a of assemblies.values()) a.files = a.sources.map((f) => path.join(a.root, f));
  for (const j of read.flatMap((r) => r.joins)) {
    if (named(j.to)) named(j.to).files.push(...j.adds.map((f) => path.join(j.root, f)));
    else faults.push(`${j.file}:1: joins ${j.to}, which is no assembly here`);
  }
  for (const a of assemblies.values()) {
    a.files = a.files.map(slashed).sort();
    if (a.ours) for (const r of a.references) if (!named(r)) faults.push(`${a.file}:${1 + (readFileSync(path.join(a.root, a.folder, path.basename(a.file)), 'utf8').split('\n').findIndex((l) => l.includes(r)))}: references ${r}, which is no assembly here`);
  }
  return { assemblies, named, faults, plugins: read.flatMap((r) => r.plugins) };
}

export function planFor(target, whole, { version, settings, packages }) {
  const defines = definesFor(target, version, settings), versions = new Map(packages.map((p) => [p.name, p.version]));
  const own = new Map();
  for (const a of whole.assemblies.values()) {
    const platformHolds = a.includePlatforms.length ? a.includePlatforms.includes(target.platform) : !a.excludePlatforms.includes(target.platform);
    const mine = new Set(defines);
    for (const v of a.versionDefines) {
      const has = v.name === 'Unity' ? version : versions.get(v.name);
      if (has && v.define && inRange(has, v.expression ?? '')) mine.add(v.define);
    }
    const editorOnly = a.includePlatforms.join() === 'Editor';
    for (const d of profileDefines(editorOnly ? settings.editorNetStandard : settings.netStandard)) mine.add(d);
    if (platformHolds && constraintsHold(a.constraints, mine) && a.files.length) own.set(a.name, { ...a, defines: mine, standard: editorOnly ? settings.editorNetStandard : settings.netStandard });
  }
  const plugins = whole.plugins.filter((p) => (target.editor ? p.enabled('Editor') : p.enabled(target.plugin)) && constraintsHold(p.constraints, defines));
  const needs = (a) => a.references.map((r) => whole.named(r)?.name).filter((n) => n && n !== a.name && own.has(n));
  const below = new Set(), sink = (name) => { if (!own.has(name) || below.has(name)) return; below.add(name); needs(own.get(name)).forEach(sink); };
  givenToAll.forEach(sink);
  const plan = new Map();
  const add = (name) => {
    if (plan.has(name)) return;
    const a = own.get(name);
    a.needs = [...new Set([...needs(a), ...(a.engine && !below.has(name) ? givenToAll.filter((n) => own.has(n)) : [])])];
    a.plugins = plugins.filter((p) => (a.override ? a.precompiled.includes(p.name) : !p.explicit)).map((p) => p.file);
    a.checks = [...new Set([a, ...a.needs.map((n) => own.get(n))].flatMap((x) => x.analyzers))];
    plan.set(name, a);
    a.needs.forEach(add);
  };
  for (const a of own.values()) if (a.ours) add(a.name);
  return plan;
}
