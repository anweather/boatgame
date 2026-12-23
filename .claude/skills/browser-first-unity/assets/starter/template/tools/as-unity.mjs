// Compiles the C# under unity/Assets as Unity would, without opening it: C# 9 against Unity's own assemblies, one .asmdef after another, for the Editor and for a build. It uses the Unity that is installed; on Linux with none it fetches the few files it reads, once, into .cache. It does not run Unity, and knows no package but Unity's own modules, unless this project was opened once (then it takes them from Library). Usage: node tools/as-unity.mjs
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { homedir } from 'node:os';
import { basename, dirname, join } from 'node:path';
import { at, dotnet, filesIn, root, shown, stops } from './lib.mjs';
import { fetched, unpackEditor } from './unity-archive.mjs';

const version = /m_EditorVersion: (\S+)/.exec(readFileSync(at('unity/ProjectSettings/ProjectVersion.txt'), 'utf8'))[1];
const Holding = { '6000.3.27f1': '92-94,99-100' };
const inside = (data, ...parts) => ['', 'Resources/Scripting', 'Resources', 'Tools'].map((d) => join(data, d, ...parts)).find((p) => existsSync(p));

async function editor() {
  const hub = { win32: `C:/Program Files/Unity/Hub/Editor/${version}/Editor/Data`, darwin: `/Applications/Unity/Hub/Editor/${version}/Unity.app/Contents`, linux: join(homedir(), `Unity/Hub/Editor/${version}/Editor/Data`) }[process.platform];
  const here = [process.env.UNITY_EDITOR, hub].find((p) => p && inside(p, 'Managed/UnityEngine'));
  if (here) return here;
  if (process.platform !== 'linux') stops(`no Unity ${version} here: install it with the Hub, or name its Data folder (on a Mac Unity.app/Contents) in the variable UNITY_EDITOR`);
  const folder = at('.cache', `unity-${version}`), data = join(folder, 'Editor/Data'), whole = join(folder, 'whole.txt');
  if (existsSync(whole)) return data;
  const found = JSON.parse(await fetched(`https://services.api.unity.com/unity/editor/release/v1/releases?version=${version}`)).results?.[0]?.downloads.find((d) => d.platform === 'LINUX' && d.type === 'TAR_XZ');
  if (!found) stops(`Unity's release service names no Linux archive of ${version}`);
  console.log(Holding[version] ? `fetching what is read of Unity ${version}, once ...` : `fetching Unity ${version}, once; where in it the files lie is not known for this version, so all of it goes by: some minutes ...`);
  const got = await unpackEditor(found.url, found.downloadSize.value, folder, (f) => /^(?:\.\/)?Editor\/Data\/(?:Managed\/UnityEngine\/[^/]+\.dll|NetStandard\/.+\.dll)$/.test(f), Holding[version] ?? null);
  writeFileSync(whole, got.blocks);
  return data;
}

const data = await editor(), out = at('.cache/as-unity');
const dlls = (folder) => (folder && existsSync(folder) ? readdirSync(folder).filter((f) => f.endsWith('.dll')).map((f) => join(folder, f)) : []);
const standard = inside(data, 'NetStandard'), engine = dlls(inside(data, 'Managed/UnityEngine')).filter((f) => /^Unity(?:Engine|Editor)/.test(basename(f)));
const system = ['ref/2.1.0', 'compat/2.1.0/shims/netfx', 'compat/2.1.0/shims/netstandard'].flatMap((f) => dlls(join(standard, f)));
const defs = filesIn(at('unity/Assets'), '.asmdef').map((f) => ({ file: f, folder: dirname(f), references: [], includePlatforms: [], excludePlatforms: [], ...JSON.parse(readFileSync(f, 'utf8')) }));
const holder = (f) => defs.filter((d) => f.startsWith(`${d.folder}/`) || f.startsWith(`${d.folder}\\`)).sort((a, b) => b.folder.length - a.folder.length)[0];
const sources = Map.groupBy(filesIn(at('unity/Assets'), '.cs'), holder), packages = dlls(at('unity/Library/ScriptAssemblies')).filter((f) => !defs.some((d) => basename(f) === `${d.name}.dll`));
const csc = join(spawnSync(dotnet(), ['--list-sdks'], { encoding: 'utf8' }).stdout.trim().split(/\r?\n/).at(-1).replace(/^(\S+) \[(.+)\]$/, '$2/$1'), 'Roslyn/bincore/csc.dll');
const [major, minor] = version.split('.').map(Number), always = [`UNITY_${major}`, `UNITY_${major}_${minor}`, ...Array.from({ length: minor + 1 }, (_, m) => `UNITY_${major}_${m}_OR_NEWER`), ...[2020, 2021, 2022, 2023].flatMap((y) => [1, 2, 3].map((m) => `UNITY_${y}_${m}_OR_NEWER`)), 'ENABLE_LEGACY_INPUT_MANAGER', 'NET_STANDARD_2_1', 'UNITY_STANDALONE'];
const told = new Set();
let wrong = 0;

for (const f of sources.get(undefined) ?? []) { wrong++; console.log(`${shown(f)}:1 is in no assembly: no .asmdef in its folder or above it`); }
for (const target of ['the Editor', 'a build']) {
  const inEditor = target === 'the Editor', folder = join(out, inEditor ? 'editor' : 'build'), done = new Map();
  rmSync(folder, { recursive: true, force: true });
  mkdirSync(folder, { recursive: true });
  const compiles = (d) => {
    if (done.has(d.name)) return done.get(d.name);
    done.set(d.name, null);
    const fits = inEditor ? !d.includePlatforms.length || d.includePlatforms.includes('Editor') : !d.includePlatforms.length;
    if (!fits || !sources.has(d)) return null;
    const below = d.references.map((r) => defs.find((o) => o.name === r)).filter((o) => o && sources.has(o)), uses = below.map(compiles).filter(Boolean), lacking = below.filter((o) => !done.get(o.name));
    if (lacking.length) { told.add(`${d.name} was not tried: it stands on ${lacking.map((o) => o.name).join(', ')}`); return null; }
    const dll = join(folder, `${d.name}.dll`), call = join(folder, `${d.name}.rsp`);
    const refs = [...system, ...engine.filter((f) => inEditor || !basename(f).startsWith('UnityEditor')), ...packages, ...uses];
    writeFileSync(call, ['-nologo', '-nostdlib', '-target:library', '-langversion:9.0', '-warn:0', `-out:"${dll}"`, `-define:${[...always, ...(inEditor ? ['UNITY_EDITOR', 'DEBUG'] : [])].join(';')}`, ...refs.map((f) => `-r:"${f}"`), ...sources.get(d).map((f) => `"${f}"`)].join('\n'));
    const said = spawnSync(dotnet(), ['exec', csc, '-noconfig', `@${call}`], { encoding: 'utf8', cwd: root });
    if (said.status) for (const l of said.stdout.replaceAll(`${root}/`, '').replace(/\((\d+),\d+\): error/g, ':$1 error').trim().split(/\r?\n/)) told.add(l);
    else done.set(d.name, dll);
    return done.get(d.name);
  };
  defs.forEach(compiles);
}
wrong += told.size;
for (const l of told) console.log(l);
console.log(wrong ? `${wrong} wrong` : `all ${sources.size} assemblies compile as Unity ${version} would, for the Editor and for a build; no Unity has opened them`);
process.exitCode = wrong ? 1 : 0;
