// The game's updates in small steps (T87): vpk and the launcher built into .cache, a stand-in game the shape of the real one, packing a version into a feed, and a copy installed from it the way Setup.exe lays one out.
import { execFileSync, spawn } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
export const vpkVersion = '1.2.161';
export const appId = 'Boat';
export const title = 'Boat';
export const launcherExe = 'BoatLauncher.exe';
export const channels = ['stable', 'nightly'];
export const feedRepo = process.env.BOAT_FEED_REPO ?? 'anweather/boat-releases';
const updateDir = path.join(root, 'tools', 'update');
export const iconFile = path.join(updateDir, 'Launcher', 'boat.ico');
const cache = path.join(root, '.cache');
const vsInstaller = 'C:\\Program Files (x86)\\Microsoft Visual Studio\\Installer';

export function vpk() {
  const exe = path.join(cache, 'tools', `vpk-${vpkVersion}`, process.platform === 'win32' ? 'vpk.exe' : 'vpk');
  if (!existsSync(exe)) {
    execFileSync('dotnet', ['tool', 'install', 'vpk', '--version', vpkVersion, '--tool-path', path.dirname(exe)], { stdio: 'inherit' });
  }
  return exe;
}

function newest(folder) {
  let t = 0;
  for (const e of readdirSync(folder, { withFileTypes: true })) {
    if (e.name === 'bin' || e.name === 'obj') continue;
    const p = path.join(folder, e.name);
    t = Math.max(t, e.isDirectory() ? newest(p) : statSync(p).mtimeMs);
  }
  return t;
}

function published(project, exe) {
  const out = path.join(cache, 'update', project);
  const made = path.join(out, exe);
  const sources = Math.max(newest(path.join(updateDir, project)), statSync(path.join(updateDir, 'NuGet.config')).mtimeMs);
  if (existsSync(made) && statSync(made).mtimeMs > sources) return made;
  rmSync(out, { recursive: true, force: true });
  const env = { ...process.env, DOTNET_CLI_TELEMETRY_OPTOUT: '1', DOTNET_NOLOGO: '1', PATH: `${process.env.PATH}${path.delimiter}${vsInstaller}` };
  execFileSync('dotnet', ['publish', path.join(updateDir, project), '-c', 'Release', '-o', out, '--nologo', '-v', 'q'], { cwd: updateDir, env, stdio: ['ignore', 'pipe', 'inherit'] });
  return made;
}

export const launcher = () => published('Launcher', launcherExe);
export const standInExe = () => published('StandIn', 'Boat.exe');

export function gameShape() {
  return readFileSync(path.join(updateDir, 'game-shape.txt'), 'utf8').trim().split('\n').map((row) => {
    const [size, packed, file] = row.split('\t');
    return { size: Number(size), packed: Number(packed), file };
  });
}

export const changedByACodeChange = { 'Boat_Data/Managed/Boat.Player.dll': 1, 'Boat_Data/level0': 1, 'Boat_Data/sharedassets0.assets': 0.05 };

function hash(text) {
  let h = 2166136261;
  for (let i = 0; i < text.length; i++) { h ^= text.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; }
  return h || 1;
}

const block = 4096;

function bytesOf(file, size, packed, version, changed) {
  const out = Buffer.alloc(size);
  const randomShare = size > 0 ? Math.min(1, packed / size) : 0;
  let picker = hash(`${file}#pick`);
  let s = hash(file);
  let v = hash(`${file}@${version}`);
  for (let at = 0; at < size; at += block) {
    picker ^= picker << 13; picker >>>= 0; picker ^= picker >>> 17; picker ^= picker << 5; picker >>>= 0;
    const fresh = changed > 0 && (picker % 1000) / 1000 < changed;
    const random = ((picker >>> 10) % 1000) / 1000 < randomShare;
    const end = Math.min(size, at + block);
    if (!random) {
      if (fresh) out.fill(v & 0xff, at, end);
      continue;
    }
    let x = fresh ? v : s;
    for (let i = at; i < end; i++) {
      if ((i - at) % 4 === 0) { x ^= x << 13; x >>>= 0; x ^= x >>> 17; x ^= x << 5; x >>>= 0; }
      out[i] = (x >>> (8 * ((i - at) % 4))) & 0xff;
    }
    if (fresh) v = x; else s = x;
  }
  return out;
}

export function makeStandIn(folder, version, { scale = 1, feed, gameVersion } = {}) {
  rmSync(folder, { recursive: true, force: true });
  for (const { size, packed, file } of gameShape()) {
    if (file === 'Boat.exe') continue;
    const at = path.join(folder, file);
    mkdirSync(path.dirname(at), { recursive: true });
    const n = Math.round(size * scale);
    writeFileSync(at, bytesOf(file, n, Math.round(packed * scale), version, changedByACodeChange[file] ?? 0));
  }
  copyFileSync(standInExe(), path.join(folder, 'Boat.exe'));
  writeFileSync(path.join(folder, 'Boat_Data', 'version.txt'), `${gameVersion ?? version}\n`);
  addLauncher(folder, feed);
  return folder;
}

export function addLauncher(folder, feed) {
  copyFileSync(launcher(), path.join(folder, launcherExe));
  if (feed) writeFileSync(path.join(folder, 'feed.txt'), `${feed}\n`);
  else rmSync(path.join(folder, 'feed.txt'), { force: true });
}

export function folderBytes(folder) {
  let n = 0;
  for (const e of readdirSync(folder, { withFileTypes: true })) {
    const p = path.join(folder, e.name);
    n += e.isDirectory() ? folderBytes(p) : statSync(p).size;
  }
  return n;
}

export function packArgs({ dir, version, channel, out, id = appId, notes }) {
  const args = ['pack', '-u', id, '-v', version, '-p', dir, '-e', launcherExe, '-c', channel, '-o', out,
    '--packTitle', title, '--packAuthors', 'anweather', '--icon', iconFile, '--shortcuts', 'StartMenuRoot,Desktop', '--yes'];
  if (notes) args.push('--releaseNotes', notes);
  return args;
}

export function pack({ dir, version, channel, out, id = appId, notes, quiet = true, installers }) {
  if (!channels.includes(channel)) throw new Error(`no channel ${channel}: ${channels.join(' or ')}`);
  mkdirSync(out, { recursive: true });
  execFileSync(vpk(), packArgs({ dir, version, channel, out, id, notes }), { stdio: quiet ? ['ignore', 'pipe', 'pipe'] : 'inherit', env: { ...process.env, DOTNET_CLI_TELEMETRY_OPTOUT: '1' } });
  if (installers) {
    mkdirSync(installers, { recursive: true });
    for (const f of readdirSync(out).filter((f) => f.startsWith(`${id}-${channel}-`) && /-(Portable\.zip|Setup\.exe)$/.test(f))) {
      copyFileSync(path.join(out, f), path.join(installers, f.replace(`${id}-${channel}-`, `${id}-${version}-${channel}-`)));
    }
  }
  return made(out, channel, version);
}

export function feedOf(out, channel) {
  const file = path.join(out, `releases.${channel}.json`);
  if (!existsSync(file)) return { Assets: [] };
  return JSON.parse(readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
}

export function made(out, channel, version) {
  const assets = feedOf(out, channel).Assets.filter((a) => a.Version === version);
  const size = (type) => assets.filter((a) => a.Type === type).map((a) => ({ file: a.FileName, size: a.Size }))[0] ?? null;
  return { version, channel, full: size('Full'), delta: size('Delta'), files: readdirSync(out) };
}

export function installFrom(installers, out, channel, version, into, id = appId) {
  const portable = path.join(installers, `${id}-${version}-${channel}-Portable.zip`);
  if (!existsSync(portable)) throw new Error(`no ${portable}`);
  rmSync(into, { recursive: true, force: true });
  mkdirSync(into, { recursive: true });
  execFileSync(process.platform === 'win32' ? path.join(process.env.SystemRoot ?? 'C:\\Windows', 'System32', 'tar.exe') : 'tar', ['-xf', portable, '-C', into]);
  const full = feedOf(out, channel).Assets.find((a) => a.Version === version && a.Type === 'Full');
  if (!full) throw new Error(`${version} has no full package in ${out}`);
  mkdirSync(path.join(into, 'packages'), { recursive: true });
  copyFileSync(path.join(out, full.FileName), path.join(into, 'packages', full.FileName));
  return into;
}

export function startLauncher(install, args, { timeoutMs = 180000 } = {}) {
  const began = Date.now();
  const child = spawn(path.join(install, 'current', launcherExe), args, { cwd: path.join(install, 'current'), windowsHide: true });
  let out = '';
  child.stdout.on('data', (d) => { out += d; });
  child.stderr.on('data', (d) => { out += d; });
  const done = new Promise((resolve, reject) => {
    const timer = setTimeout(() => { child.kill(); reject(new Error(`the launcher did not end in ${timeoutMs} ms:\n${out}`)); }, timeoutMs);
    child.on('exit', (code) => { clearTimeout(timer); resolve({ code, out, ms: Date.now() - began }); });
  });
  return { child, done, output: () => out };
}

export async function launchAndWait(install, args, log, { timeoutMs = 120000, leaveRunning = false } = {}) {
  const had = existsSync(log) ? readFileSync(log, 'utf8').trim().split('\n').filter(Boolean).length : 0;
  const began = Date.now();
  const launched = startLauncher(install, [...args, '-standin-log', log], { timeoutMs });
  let lines;
  try {
    ({ lines } = await waitForLine(log, had + 1, timeoutMs));
  } catch (e) {
    launched.child.kill();
    throw new Error(`${e.message}\n${launched.output()}`);
  }
  const ms = Date.now() - began;
  const line = lines.at(-1);
  let code = null;
  if (leaveRunning) launched.child.kill();
  else ({ code } = await launched.done);
  return { version: / started (\S+) /.exec(line)[1], said: line.split(' | ')[1], ms, code, out: launched.output(), log: readFileSync(path.join(install, 'updates.log'), 'utf8') };
}

export async function waitForLine(file, count, timeoutMs = 60000) {
  const began = Date.now();
  for (;;) {
    const lines = existsSync(file) ? readFileSync(file, 'utf8').trim().split('\n').filter(Boolean) : [];
    if (lines.length >= count) return { lines, ms: Date.now() - began };
    if (Date.now() - began > timeoutMs) throw new Error(`${file}: ${lines.length} lines after ${timeoutMs} ms, not ${count}`);
    await new Promise((r) => setTimeout(r, 50));
  }
}

export function choices(install) {
  const file = path.join(install, 'updates.txt');
  const text = existsSync(file) ? readFileSync(file, 'utf8') : '';
  const value = (key) => new RegExp(`^${key}: (\\S+)`, 'm').exec(text)?.[1];
  return { channel: value('channel'), stayOn: value('stay on'), goBack: value('go back'), text };
}

export function setChoices(install, { channel = 'stable', stayOn = 'no', goBack = 'no' }) {
  writeFileSync(path.join(install, 'updates.txt'), `channel: ${channel}\nstay on: ${stayOn}\ngo back: ${goBack}\n`);
}

export function installedVersion(install) {
  return readFileSync(path.join(install, 'current', 'Boat_Data', 'version.txt'), 'utf8').trim();
}

export function nextPatch(version) {
  const [a, b, c] = version.split('.').map(Number);
  return `${a}.${b}.${c + 1}`;
}

export function nightlyVersion(version, when = new Date()) {
  const p = (n) => String(n).padStart(2, '0');
  const stamp = `${when.getUTCFullYear()}${p(when.getUTCMonth() + 1)}${p(when.getUTCDate())}.${when.getUTCHours() * 100 + when.getUTCMinutes()}`;
  return `${nextPatch(version)}-nightly.${stamp}`;
}
