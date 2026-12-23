// Where Unity's own files are for unity-compile: the Editor installed on this machine, or on one with none the few parts of Unity's Linux Editor that are read, kept under .cache; the packages of packages-lock.json likewise.
import { existsSync, readFileSync, readdirSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { homedir } from 'node:os';
import path from 'node:path';
import { fetched, parseBlocks, unpackEditor, unpackPackage } from './archive.mjs';

const blocksFile = path.join(import.meta.dirname, 'unity-blocks.txt');
const releases = 'https://services.api.unity.com/unity/editor/release/v1/releases';
const registry = 'https://packages.unity.com';
const readInPackage = /\.(cs|asmdef|asmref|asmdef\.meta|dll|dll\.meta|hlsl|cginc|shader|compute|rsp)$|(^|\/)package\.json$/;
const leftOut = /(^|\/)[^/]*~\/|(^|\/)\.[^/]+\//;

export const versionOf = (unity) => /m_EditorVersion: (\S+)/.exec(readFileSync(path.join(unity, 'ProjectSettings', 'ProjectVersion.txt'), 'utf8'))[1];

export function installedEditors(version, platform = process.platform, env = process.env, home = homedir()) {
  const named = env.UNITY_EDITOR ? [env.UNITY_EDITOR] : [];
  if (platform === 'win32') return [...named, `${env.ProgramFiles ?? 'C:\\Program Files'}\\Unity\\Hub\\Editor\\${version}\\Editor\\Data`];
  if (platform === 'darwin') return [...named, `/Applications/Unity/Hub/Editor/${version}/Unity.app/Contents`];
  return [...named, `${home}/Unity/Hub/Editor/${version}/Editor/Data`, `/opt/unity/Editor/Data`];
}

const under = (data) => ['', 'Resources/Scripting', 'Resources', 'Tools', 'Frameworks'].map((d) => path.join(data, d));

export function partOf(data, ...names) {
  for (const base of under(data)) for (const name of names) if (existsSync(path.join(base, name))) return path.join(base, name);
  return null;
}

function hubFolder() {
  const base = { win32: process.env.APPDATA, darwin: path.join(homedir(), 'Library', 'Application Support') }[process.platform];
  try { return JSON.parse(readFileSync(path.join(base, 'UnityHub', 'secondaryInstallPath.json'), 'utf8')) || null; } catch { return null; }
}

function installed(version) {
  const places = installedEditors(version), second = hubFolder();
  if (second) places.push(path.join(second, version, process.platform === 'darwin' ? 'Unity.app/Contents' : 'Editor/Data'));
  return places.find((p) => existsSync(p) && partOf(p, 'DotNetSdkRoslyn') && partOf(p, 'NetStandard')) ?? null;
}

export function wantedOfEditor(builtIn) {
  const packages = new Set(builtIn);
  return (name) => {
    const m = /^(?:\.\/)?Editor\/Data\/(.+)$/.exec(name);
    if (!m) return false;
    const inData = m[1], p = /^Resources\/PackageManager\/BuiltInPackages\/([^/]+)\/(.+)$/.exec(inData);
    if (p) return packages.has(p[1]) && readInPackage.test(p[2]) && !leftOut.test(p[2]);
    return /^(Managed\/UnityEngine\/[^/]+\.dll|NetStandard\/.+\.dll|UnityReferenceAssemblies\/unity-4\.8-api\/.+\.dll|NetCoreRuntime\/.+|DotNetSdkRoslyn\/[^/]+|Tools\/libdxcompiler\.so|Tools\/BuildPipeline\/Unity\.SourceGenerators\/[^/]+\.dll|PlaybackEngines\/LinuxStandaloneSupport\/Variations\/mono\/Managed\/[^/]+\.dll|Resources\/CGIncludes\/.+)$/.test(inData);
  };
}

const knownBlocks = (version) => { const m = new RegExp(`^${version.replaceAll('.', '\\.')} (\\S+)$`, 'm').exec(readFileSync(blocksFile, 'utf8')); return m ? parseBlocks(m[1]) : null; };

export async function editorData(version, cache, builtIn, say) {
  const here = installed(version);
  if (here) return { data: here, fetched: false };
  if (process.platform !== 'linux') throw new Error(`no Unity ${version} on this machine: install it with the Hub, or name its Data folder (on a Mac Unity.app/Contents) in UNITY_EDITOR`);
  const folder = path.join(cache, `editor-${version}`), data = path.join(folder, 'Editor', 'Data'), stamp = path.join(folder, 'whole.txt'), asked = [readInPackage.source, ...[...builtIn].sort()].join('\n');
  if (existsSync(stamp) && readFileSync(stamp, 'utf8') === asked) return { data, fetched: true };
  const release = JSON.parse(await fetched(`${releases}?version=${version}`)).results?.[0]?.downloads.find((d) => d.platform === 'LINUX' && d.type === 'TAR_XZ');
  if (!release) throw new Error(`Unity's release service names no Linux archive of ${version}`);
  const known = knownBlocks(version), wanted = wantedOfEditor(builtIn);
  say(known ? `fetching the parts of Unity ${version} that are read` : `fetching Unity ${version}, all of it: which blocks hold what is read is not known yet (some minutes)`);
  rmSync(folder, { recursive: true, force: true });
  let got = await unpackEditor(release.url, release.downloadSize.value, folder, wanted, known);
  const missing = [...builtIn].filter((p) => !existsSync(path.join(data, 'Resources', 'PackageManager', 'BuiltInPackages', p, 'package.json')));
  if (known && missing.length) {
    say(`not in the known blocks: ${missing.join(', ')}; fetching all of it`);
    got = await unpackEditor(release.url, release.downloadSize.value, folder, wanted, null);
  }
  writeFileSync(stamp, asked);
  say(`Unity ${version}: ${got.files} files out of ${got.megabytes} MB`);
  if (!known || missing.length) say(`for the next machine, in tools/check/unity-compile/unity-blocks.txt: ${version} ${got.blocks}`);
  return { data, fetched: true };
}

export const lockedPackages = (unity) => Object.entries(JSON.parse(readFileSync(path.join(unity, 'Packages', 'packages-lock.json'), 'utf8')).dependencies).map(([name, p]) => ({ name, ...p }));

const manifestOf = (folder) => { try { return JSON.parse(readFileSync(path.join(folder, 'package.json'), 'utf8')); } catch { return null; } };

function inLibrary(unity, name, version) {
  const cache = path.join(unity, 'Library', 'PackageCache');
  if (!existsSync(cache)) return null;
  return readdirSync(cache).filter((d) => d.startsWith(`${name}@`)).map((d) => path.join(cache, d)).find((d) => manifestOf(d)?.version === version) ?? null;
}

async function fromRegistry(name, version, cache) {
  const folder = path.join(cache, 'packages', `${name}@${version}`);
  if (existsSync(folder)) return folder;
  const dist = JSON.parse(await fetched(`${registry}/${name}`)).versions[version]?.dist;
  if (!dist) throw new Error(`Unity's registry has no ${name} ${version}`);
  const part = `${folder}.${process.pid}`;
  await unpackPackage(dist.tarball, dist.shasum, part, (f) => readInPackage.test(f) && !leftOut.test(f));
  renameSync(part, folder);
  return folder;
}

export async function packageFolders(unity, cache, data, say = () => {}) {
  const lacking = lockedPackages(unity).filter((p) => p.source === 'registry' && !inLibrary(unity, p.name, p.version) && !existsSync(path.join(cache, 'packages', `${p.name}@${p.version}`)));
  if (lacking.length) say(`fetching ${lacking.length} of Unity's packages`);
  const builtIn = partOf(data, path.join('Resources', 'PackageManager', 'BuiltInPackages'), path.join('PackageManager', 'BuiltInPackages'));
  return Promise.all(lockedPackages(unity).map(async ({ name, version, source }) => {
    if (source === 'local' || source === 'embedded') {
      const folder = path.resolve(unity, 'Packages', version.replace(/^file:/, ''));
      return { name, version: manifestOf(folder).version, folder, ours: true };
    }
    const folder = source === 'builtin' ? path.join(builtIn, name) : inLibrary(unity, name, version) ?? await fromRegistry(name, version, cache);
    return { name, version: manifestOf(folder)?.version ?? version, folder, ours: false };
  }));
}
