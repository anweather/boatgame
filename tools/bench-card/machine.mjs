// The one place that chooses what the three benches draw on and starts it: the software driver unless --card asks for the machine's own graphics card (Windows and Linux by their own Vulkan, a Mac by the pinned MoltenVK, fetched once); it finds dxc, spirv-cross, .NET and a C compiler, builds the host, and on a card takes the graphics lock, never while desktop-lock.txt says somebody has the PC.
import { execFileSync, spawn, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { homedir } from 'node:os';
import { delimiter, dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { desktopHolder, desktopLockFile } from '../lib/nightly.mjs';
import { take } from '../lib/lock.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const build = join(here, 'build');
const windows = process.platform === 'win32', mac = process.platform === 'darwin';
const exe = windows ? '.exe' : '';

export const onCard = () => process.env.BENCH_CARD === '1';

export function lentTo(file = process.env.BOAT_DESKTOP_LOCK ?? desktopLockFile) {
  return existsSync(file) ? desktopHolder(readFileSync(file, 'utf8')) : null;
}

function refuseWhileLent() {
  const who = lentTo();
  if (who) throw new Error(`somebody else has this PC (desktop-lock.txt: ${who}): nothing is drawn on its card until that file is empty`);
}

export async function cardTaken(args, tool, { lock = take } = {}) {
  const rest = args.filter((a) => a !== '--card');
  if (rest.length === args.length && !onCard()) return rest;
  process.env.BENCH_CARD = '1';
  refuseWhileLent();
  await lock(tool, { say: (line) => console.error(line) });
  refuseWhileLent();
  return rest;
}

export function run(cmd, args, env) {
  const r = spawnSync(cmd, args, { env, encoding: 'utf8', maxBuffer: 64 << 20 });
  if (r.status !== 0) throw new Error(`${cmd} ${args.join(' ')} failed:\n${r.stdout ?? ''}${r.stderr ?? ''}${r.error?.message ?? ''}`);
  return r.stdout + r.stderr;
}

export function runAll(jobs, env) {
  const r = spawnSync(process.execPath, [join(here, 'many.mjs')], { env, input: JSON.stringify(jobs), encoding: 'utf8', maxBuffer: 256 << 20 });
  if (r.status !== 0) throw new Error(r.stderr || `the compilers did not start: ${r.error?.message ?? r.status}`);
  return JSON.parse(r.stdout);
}

function onPath(name) {
  for (const d of (process.env.PATH ?? '').split(delimiter).filter(Boolean)) {
    const p = join(d, name + exe);
    if (existsSync(p) && statSync(p).isFile()) return p;
  }
  return null;
}

const kits = () => [process.env.VULKAN_SDK, ...[['/opt/vksdk', 'x86_64'], ['C:\\VulkanSDK', ''], [join(homedir(), 'VulkanSDK'), 'macOS']]
  .flatMap(([dir, inside]) => (existsSync(dir) ? readdirSync(dir).sort((a, b) => b.localeCompare(a, 'en', { numeric: true })).map((d) => join(dir, d, inside)) : []))].filter(Boolean);

function found(name, more = []) {
  const said = name.toUpperCase().replace('-', '_'), env = process.env[`BENCH_${said}`] ?? process.env[`SKY_BENCH_${said}`];
  if (env && existsSync(env)) return env;
  return onPath(name) ?? [...kits().flatMap((k) => [join(k, 'bin', name + exe), join(k, 'Bin', name + exe)]), ...more.map((d) => join(d, name + exe))].find(existsSync) ?? null;
}

const headers = () => [...kits().flatMap((k) => [join(k, 'include'), join(k, 'Include')]), '/usr/include', '/usr/local/include', '/opt/homebrew/include'].find((d) => existsSync(join(d, 'vulkan', 'vulkan.h')));

export function tools() {
  const dxc = found('dxc'), cross = found('spirv-cross');
  const dotnet = found('dotnet', ['/opt/dotnet', join(homedir(), '.dotnet'), '/usr/local/share/dotnet', 'C:\\Program Files\\dotnet']);
  const missing = [];
  if (!dxc) missing.push("dxc (the Vulkan SDK's, or BENCH_DXC)");
  if (!cross) missing.push("spirv-cross (the Vulkan SDK's, or BENCH_SPIRV_CROSS)");
  if (!dotnet) missing.push('dotnet 8');
  if (!headers()) missing.push("the Vulkan headers (the Vulkan SDK's, or libvulkan-dev)");
  if (missing.length) throw new Error(`missing: ${missing.join(', ')}; tools/bench-card/README.md says how to get them`);
  const lib = join(dirname(dxc), '../lib');
  return { dxc, cross, dotnet, env: windows || mac ? { ...process.env } : { ...process.env, LD_LIBRARY_PATH: [lib, process.env.LD_LIBRARY_PATH].filter(Boolean).join(':') } };
}

const works = (cmd, args) => spawnSync(cmd, args, { stdio: 'ignore' }).status === 0;

function visualStudio() {
  const where = 'C:\\Program Files (x86)\\Microsoft Visual Studio\\Installer\\vswhere.exe';
  if (!windows || !existsSync(where)) return null;
  const at = spawnSync(where, ['-latest', '-products', '*', '-requires', 'Microsoft.VisualStudio.Component.VC.Tools.x86.x64', '-property', 'installationPath'], { encoding: 'utf8' }).stdout?.trim();
  const vars = at && join(at, 'VC\\Auxiliary\\Build\\vcvars64.bat');
  return vars && existsSync(vars) ? vars : null;
}

export function hostCommand(source, out, include) {
  const plain = ['-O2', '-I', include, '-o', out, source, ...(windows ? [] : ['-lm'])];
  if (process.env.BENCH_CC) return [process.env.BENCH_CC, plain];
  if (!windows) return ['cc', plain];
  const own = ['clang', 'gcc'].map(onPath).find(Boolean);
  if (own) return [own, plain];
  if (onPath('zig')) return [onPath('zig'), ['cc', ...plain]];
  const python = ['python', 'py'].find((p) => works(p, ['-m', 'ziglang', 'version']));
  if (python) return [python, ['-m', 'ziglang', 'cc', ...plain]];
  const vars = visualStudio();
  if (!vars) throw new Error('no C compiler here to build the host: python -m pip install ziglang==0.17.1 brings a small one (about 100 MB), or name one by BENCH_CC');
  const batch = `${out}.bat`;
  writeFileSync(batch, `@call "${vars}" >nul\r\n@cl /nologo /O2 /std:c11 /D_CRT_SECURE_NO_WARNINGS /I"${include}" "${source}" /Fe"${out}" /Fo"${out}.obj"\r\n`);
  return ['cmd', ['/c', batch]];
}

export function hostBuilt(t) {
  mkdirSync(build, { recursive: true });
  const source = join(here, 'host.c'), host = join(build, `host${exe}`);
  if (existsSync(host) && statSync(host).mtimeMs >= statSync(source).mtimeMs) return host;
  const making = join(build, `host-${process.pid}${exe}`);
  run(...hostCommand(source, making, headers()), t.env);
  renameSync(making, host);
  return host;
}

export const moltenVk = {
  version: '1.2.11',
  arm64: { url: 'https://repo1.maven.org/maven2/org/lwjgl/lwjgl-vulkan/3.3.6/lwjgl-vulkan-3.3.6-natives-macos-arm64.jar', bytes: 1902191, sha256: '2aac6c9dd3cc49916aa213b61ddf6e14aae6c1fc01a6b0965becb6d923f7b39f', inside: 'macos/arm64/org/lwjgl/vulkan/libMoltenVK.dylib' },
  x64: { url: 'https://repo1.maven.org/maven2/org/lwjgl/lwjgl-vulkan/3.3.6/lwjgl-vulkan-3.3.6-natives-macos.jar', bytes: 2113275, sha256: 'e31fd1b169b263b303ca561332141af08c001d32774c1ca891c9c7b776160496', inside: 'macos/x64/org/lwjgl/vulkan/libMoltenVK.dylib' },
};

export function moltenVkHere({ arch = process.arch, into = join(build, `moltenvk-${moltenVk.version}`) } = {}) {
  const pin = moltenVk[arch], file = join(into, 'libMoltenVK.dylib');
  if (!pin) return null;
  if (existsSync(file)) return file;
  const making = `${into}-${process.pid}`, jar = join(making, 'moltenvk.jar');
  mkdirSync(making, { recursive: true });
  try {
    execFileSync('curl', ['-sSfL', '-m', '120', '-o', jar, pin.url], { stdio: ['ignore', 'ignore', 'pipe'] });
    const hash = createHash('sha256').update(readFileSync(jar)).digest('hex');
    if (hash !== pin.sha256) throw new Error(`what came is not the pinned file (sha256 ${hash})`);
    execFileSync('unzip', ['-q', '-j', jar, pin.inside, '-d', making]);
    rmSync(jar);
    if (!existsSync(file)) renameSync(making, into);
    return file;
  } finally {
    rmSync(making, { recursive: true, force: true });
  }
}

function macVulkan() {
  try {
    const file = moltenVkHere();
    if (file) return file;
  } catch (e) {
    console.error(`bench: MoltenVK ${moltenVk.version} did not come from Maven Central (${String(e.stderr ?? e.message).trim()}); trying the Vulkan SDK's own`);
  }
  return kits().map((k) => join(k, 'lib', 'libMoltenVK.dylib')).find(existsSync);
}

export function hostCall(t, folder) {
  const card = onCard(), env = { ...t.env };
  if (card) {
    env.BENCH_PIPELINES = join(build, 'pipelines.cache');
    if (mac && !env.BENCH_VULKAN) env.BENCH_VULKAN = macVulkan() ?? '';
  }
  return { cmd: hostBuilt(t), args: [folder, ...(card ? ['card'] : [])], env };
}

export const cardsSeen = [];

export function hostRun(t, folder) {
  const { cmd, args, env } = hostCall(t, folder), r = spawnSync(cmd, args, { env, encoding: 'utf8', maxBuffer: 64 << 20 });
  if (r.status !== 0) throw new Error(`the host failed (${r.signal ?? r.status ?? r.error?.message}):\n${r.stdout ?? ''}${r.stderr ?? ''}`);
  const fell = r.stderr.split('\n').find((l) => /no graphics card here/.test(l));
  if (fell && !hostRun.said) console.error(fell.replace('bench host', 'bench'));
  hostRun.said ||= Boolean(fell);
  cardsSeen.push(cardOf(folder));
  return r.stdout + r.stderr;
}

export function hostStarted(t, folder) {
  const { cmd, args, env } = hostCall(t, folder);
  return spawn(cmd, args, { env, stdio: ['pipe', 'pipe', 'pipe'] });
}

export const cardOf = (folder) => JSON.parse(readFileSync(join(folder, 'card.json'), 'utf8'));
export const cardSaid = (c) => `${c.name}, driver ${[c.driver, c.driverVersion].filter(Boolean).join(' ') || 'unnamed'}, Vulkan ${c.vulkan}`;
export const lacksOf = (c) => c.needs.filter((n) => n.has < n.need);
