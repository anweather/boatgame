// What differs between the PC and the Mac: where the built game is and how to start and stop it, the build's menu, the player's own save folder (named only to refuse it: every game a tool starts is given a folder of its own, T73; and to list its names, sizes and times, never its contents, T74), and the machine's own kept files of the tour.
import { spawn, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { homedir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
export const unityDir = path.join(root, 'unity');

const product = 'Boat';

export function companyOf(settings) {
  const m = /\n\s*companyName: (.+)\n/.exec(settings ?? '');
  return m ? m[1].trim() : 'anweather';
}

export function bundleId(settings) {
  const m = /applicationIdentifier:[\s\S]*?\n\s+Standalone: (\S+)/.exec(settings ?? '');
  return m ? m[1] : `unity.${companyOf(settings)}.${product}`;
}

const projectSettings = (repo) => { try { return readFileSync(path.join(repo, 'unity', 'ProjectSettings', 'ProjectSettings.asset'), 'utf8'); } catch { return ''; } };

export function machine(platform = process.platform, home = homedir(), repo = root, settings = projectSettings(repo)) {
  const p = platform === 'win32' ? path.win32 : path.posix;
  const company = companyOf(settings);
  const builds = p.join(repo, 'unity', 'Builds');
  const tours = (mark) => ({ tour: p.join(repo, 'tools', 'check', `tour${mark}.txt`), tourQuick: p.join(repo, 'tools', 'check', `tour-quick${mark}.txt`) });
  if (platform === 'win32') {
    return {
      name: 'Windows',
      menu: 'Boat/Build Windows',
      folder: p.join(builds, 'Windows'),
      game: p.join(builds, 'Windows', 'Boat.exe'),
      processName: 'Boat.exe',
      userSaves: p.join(home, 'AppData', 'LocalLow', company, product),
      gameTemp: p.join(home, 'AppData', 'Local', 'Temp', company, product),
      settings: { kind: 'registry', key: `HKCU\\Software\\${company}\\${product}` },
      python: 'python',
      ...tours(''),
    };
  }
  if (platform === 'darwin') {
    return {
      name: 'Mac',
      menu: 'Boat/Build Mac',
      folder: p.join(builds, 'Mac'),
      game: p.join(builds, 'Mac', 'Boat.app', 'Contents', 'MacOS', product),
      processName: product,
      userSaves: p.join(home, 'Library', 'Application Support', company, product),
      settings: { kind: 'defaults', domain: bundleId(settings) },
      python: 'python3',
      ...tours('.mac'),
    };
  }
  throw new Error(`no builds for ${platform}: the game is built for Windows and the Mac`);
}

export const here = (() => { try { return machine(); } catch (e) { return new Proxy({}, { get() { throw e; } }); } })();

export const python = process.platform === 'win32' ? 'python' : 'python3';

export const builtHere = (() => { try { machine(); return true; } catch { return false; } })();

export const noBuildHere = builtHere ? false : 'skipped: no build for this machine';

export const toolSaves = path.join(root, 'unity', 'Builds', 'saves');
export const editorSaves = path.join(root, 'unity', 'Builds', 'editor-saves');

const inside = (dir, folder) => {
  const rel = path.relative(path.resolve(folder), path.resolve(dir));
  return rel === '' || (!rel.startsWith('..') && !path.isAbsolute(rel));
};

export function refuseUserSaves(dir, user = here.userSaves) {
  if (inside(dir, user)) throw new Error(`${dir} is the player's own save folder: a tool's game is given a folder of its own (T73)`);
  return dir;
}

export function playersFolderListing(folder = here.userSaves) {
  const lines = [];
  const walk = (dir) => {
    let names;
    try { names = readdirSync(dir, { withFileTypes: true }); } catch { return; }
    for (const e of names.sort((a, b) => a.name.localeCompare(b.name))) {
      const full = path.join(dir, e.name);
      const rel = path.relative(folder, full).split(path.sep).join('/');
      if (e.isDirectory()) { lines.push(`${rel}/`); walk(full); continue; }
      let st;
      try { st = statSync(full); } catch { continue; }
      lines.push(`${rel}\t${st.size}\t${st.mtime.toISOString()}`);
    }
  };
  walk(folder);
  return lines;
}

export function listingChanges(before, after) {
  const a = new Set(before), b = new Set(after);
  return [...before.filter((l) => !b.has(l)).map((l) => `- ${l}`), ...after.filter((l) => !a.has(l)).map((l) => `+ ${l}`)];
}

export function freshFolder(dir) {
  refuseUserSaves(dir);
  rmSync(dir, { recursive: true, force: true });
  mkdirSync(dir, { recursive: true });
  return dir;
}

export const clearEditorSaves = () => freshFolder(editorSaves);

let started = 0;
const toolName = () => path.basename(process.argv[1] ?? 'tool').replace(/\.m?js$/, '');

export function withOwnSaves(args, name = `${toolName()}-${++started}`) {
  const i = args.indexOf('-save-folder');
  if (i >= 0) { refuseUserSaves(args[i + 1]); return args; }
  return [...args, '-save-folder', freshFolder(path.join(toolSaves, name))];
}

export const psoLargest = 16 * 1024 * 1024;

export function stalePsoLibrary({ exists, size, marker, build }) {
  return exists && (size > psoLargest || !build || (marker ?? '').trim() !== build);
}

export function buildGuid(game = here.game) {
  try { return /build-guid=(\w+)/.exec(readFileSync(path.join(path.dirname(game), `${path.basename(game, '.exe')}_Data`, 'boot.config'), 'utf8'))?.[1] ?? null; } catch { return null; }
}

export function clearStalePsoLibrary(game = here.game, temp = here.gameTemp) {
  if (process.platform !== 'win32' || !temp) return false;
  const file = path.join(temp, 'dx12_pso_cache_lib.bin');
  if (!existsSync(file)) return false;
  let marker = null;
  try { marker = readFileSync(path.join(temp, 'dx12_pso_cache_lib.build'), 'utf8'); } catch { }
  if (!stalePsoLibrary({ exists: true, size: statSync(file).size, marker, build: buildGuid(game) })) return false;
  try { rmSync(file, { force: true }); return true; } catch { return false; }
}

export const oldGame = '-nothing-new', normalGame = '-all-new';

const gameArgs = () => (process.env.BOAT_GAME_ARGS ?? '').split(/\s+/).filter(Boolean);

export const saysWhichGame = (args) => args.includes(oldGame) || args.includes(normalGame);

export const gamePlayed = (args, more = gameArgs()) => {
  const all = [...args, ...more], rest = all.filter((a) => a !== normalGame && a !== oldGame);
  return [all.includes(normalGame) ? 'everything new' : 'the game of before', ...rest.length ? ['with', ...rest] : []].join(' ');
};

export const playing = (which, args, more = gameArgs()) => (saysWhichGame([...args, ...more]) ? args : [which, ...args]);

export function startGame(args, { game = here.game, saves } = {}) {
  if (!saysWhichGame([...args, ...gameArgs()])) throw new Error(`the build is started without a word on which game: ${normalGame}, as everybody plays it, or ${oldGame}, the one of before (playing in tools/lib/machine.mjs says it, D66)`);
  if (!existsSync(game)) throw new Error(`no build at ${game}: node tools/make/build.mjs first`);
  clearStalePsoLibrary(game);
  const more = gameArgs();
  const fresh = args.includes('-continue') ? args.filter((a) => a !== '-continue') : [...args, '-new-game'];
  return spawn(game, withOwnSaves([...fresh, ...more], saves), { stdio: 'ignore' });
}

export function runGame(args, { timeoutSeconds, game = here.game, saves } = {}) {
  const child = startGame(args, { game, saves });
  return new Promise((resolve) => {
    const timer = timeoutSeconds ? setTimeout(() => child.kill('SIGKILL'), timeoutSeconds * 1000) : null;
    child.on('exit', (code) => { if (timer) clearTimeout(timer); resolve(code); });
  });
}

export function stopGames(children = []) {
  for (const c of children) if (c.exitCode === null) c.kill('SIGKILL');
  try {
    if (process.platform === 'win32') {
      const game = here.game.replace(/'/g, "''");
      execFileSync('powershell', ['-NoProfile', '-Command', `Get-CimInstance Win32_Process -Filter "Name='${here.processName}'" | Where-Object { $_.ExecutablePath -eq '${game}' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }`], { stdio: 'ignore' });
    } else execFileSync('pkill', ['-9', '-f', here.game], { stdio: 'ignore' });
  } catch { }
}
