// What differs between the PC and the Mac: where the built game is and how to start and stop it, the build's menu, the save and settings places, and the machine's own kept files of the tour.
import { spawn, execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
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
  const tours = (mark) => ({ tour: p.join(repo, 'tools', `tour${mark}.txt`), tourQuick: p.join(repo, 'tools', `tour-quick${mark}.txt`) });
  if (platform === 'win32') {
    return {
      name: 'Windows',
      menu: 'Boat/Build Windows',
      folder: p.join(builds, 'Windows'),
      game: p.join(builds, 'Windows', 'Boat.exe'),
      processName: 'Boat.exe',
      saves: p.join(home, 'AppData', 'LocalLow', company, product),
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
      saves: p.join(home, 'Library', 'Application Support', company, product),
      settings: { kind: 'defaults', domain: bundleId(settings) },
      python: 'python3',
      ...tours('.mac'),
    };
  }
  throw new Error(`no builds for ${platform}: the game is built for Windows and the Mac`);
}

export const here = (() => { try { return machine(); } catch (e) { return new Proxy({}, { get() { throw e; } }); } })();

export function startGame(args, { game = here.game } = {}) {
  if (!existsSync(game)) throw new Error(`no build at ${game}: node tools/build.mjs first`);
  return spawn(game, args, { stdio: 'ignore' });
}

export function runGame(args, { timeoutSeconds, game = here.game } = {}) {
  const child = startGame(args, { game });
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

export function setAside(stash = path.join(root, 'unity', 'Builds', 'set-aside')) {
  rmSync(stash, { recursive: true, force: true });
  mkdirSync(stash, { recursive: true });
  const kept = { stash, saves: false, settings: false };
  if (existsSync(here.saves)) { cpSync(here.saves, path.join(stash, 'saves'), { recursive: true }); kept.saves = true; }
  const file = path.join(stash, here.settings.kind === 'registry' ? 'settings.reg' : 'settings.plist');
  try {
    if (here.settings.kind === 'registry') execFileSync('reg', ['export', here.settings.key, file, '/y'], { stdio: 'ignore' });
    else execFileSync('defaults', ['export', here.settings.domain, file], { stdio: 'ignore' });
    kept.settings = existsSync(file);
  } catch { }
  kept.file = file;
  return kept;
}

export function putBack(kept) {
  rmSync(here.saves, { recursive: true, force: true });
  if (kept.saves) cpSync(path.join(kept.stash, 'saves'), here.saves, { recursive: true });
  const quiet = (cmd, args) => { try { execFileSync(cmd, args, { stdio: 'ignore' }); } catch { } };
  if (here.settings.kind === 'registry') {
    quiet('reg', ['delete', here.settings.key, '/f']);
    if (kept.settings) execFileSync('reg', ['import', kept.file], { stdio: 'ignore' });
  } else {
    quiet('defaults', ['delete', here.settings.domain]);
    if (kept.settings) execFileSync('defaults', ['import', here.settings.domain, kept.file], { stdio: 'ignore' });
  }
}
