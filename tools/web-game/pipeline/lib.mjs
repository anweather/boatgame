// What the steps of the web game's pipeline share: where things lie, how a command is run, and the web game's images standing in containers of their own on this machine behind the very front that PUT-IT-UP.md gives (its certificate left out), on ports nobody chose.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { networkInterfaces, tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const here = dirname(fileURLToPath(import.meta.url)), web = resolve(here, '..'), root = resolve(web, '../..'), Images = ['web-game-room', 'web-game-pages'], live = join(web, 'server/live');
export const runs = (what, args, more = {}) => execFileSync(what, args, { cwd: root, stdio: 'inherit', ...more });
export const asks = (what, args, more = {}) => runs(what, args, { stdio: ['ignore', 'pipe', 'pipe'], encoding: 'utf8', maxBuffer: 1e8, ...more }).trim();
export const wait = (ms) => new Promise((r) => setTimeout(r, ms));
export const said = (name, other = null) => (process.argv.includes(name) ? process.argv[process.argv.indexOf(name) + 1] : other);
export const isMain = (url) => process.argv[1] && resolve(process.argv[1]) === fileURLToPath(url);

export async function networkIsStill(quiet = 3000, most = 20000) {
  const looks = () => JSON.stringify(networkInterfaces()), end = Date.now() + most;
  for (let was = looks(), since = Date.now(); Date.now() - since < quiet && Date.now() < end; await wait(100)) {
    const is = looks();
    if (is !== was) [was, since] = [is, Date.now()];
  }
}

export function hasWires() {
  if (!existsSync(join(web, 'server/node_modules/ws'))) runs('npm', ['ci', '--ignore-scripts', '--no-audit', '--no-fund'], { cwd: join(web, 'server') });
}

export function commitOf(name = 'HEAD') {
  const commit = asks('git', ['rev-parse', '--verify', `${name}^{commit}`]);
  return { commit, date: new Date(asks('git', ['show', '-s', '--format=%cI', commit])).toISOString() };
}

export function frontOf(example) {
  const plain = example.replace(/^\s*ssl_[^\n]*\n/gm, '').replace(/^\s*listen \[::\][^\n]*\n/gm, '').replace('listen 443 ssl;', 'listen 8080;').replace('<host>', '_').replaceAll('127.0.0.1:8092', 'room:8090').replaceAll('127.0.0.1:8091', 'pages:8080');
  if (/[<>]|ssl|127\.0\.0\.1/.test(plain)) throw new Error('the example of the front has changed: frontOf no longer turns the whole of it');
  return plain;
}

export async function stands(name, { room, pages }, common = false) {
  const folder = mkdtempSync(join(tmpdir(), 'web-game-')), project = `web-game-try-${name}`;
  writeFileSync(join(folder, 'front.conf'), frontOf(readFileSync(join(web, 'server/nginx-front.conf.example'), 'utf8')));
  writeFileSync(join(folder, 'front.yaml'), JSON.stringify({ services: { front: { image: 'nginxinc/nginx-unprivileged:1.29-alpine', ports: ['127.0.0.1:0:8080'], volumes: [`${folder}/front.conf:/etc/nginx/conf.d/default.conf:ro`], depends_on: ['room', 'pages'] }, ...(common ? {} : { room: { environment: { COMMON: '0' } } }) } }));
  const compose = (...args) => asks('docker', ['compose', '--project-directory', folder, '-p', project, '-f', join(live, 'compose.yaml'), '-f', join(folder, 'front.yaml'), ...args], { env: { ...process.env, WEB_GAME_ROOM_IMAGE: room, WEB_GAME_PAGES_IMAGE: pages, WEB_GAME_PORT: '0', WEB_GAME_ROOM_PORT: '0' } });
  const away = () => {
    compose('down', '-v', '--timeout', '2');
    rmSync(folder, { recursive: true, force: true });
  };
  try {
    runs('chmod', ['755', folder]);
    compose('up', '-d', '--quiet-pull');
    const port = Number(compose('port', 'front', '8080').split(':').at(-1)), at = `http://127.0.0.1:${port}`;
    await healthy(at);
    return { at, port, compose, away };
  } catch (e) {
    console.error(e.stderr || e.message);
    try {
      console.error(compose('logs', '--no-color', '--tail', '40'));
    } finally {
      away();
    }
    throw e;
  }
}

export async function healthy(at, long = 60000) {
  const until = Date.now() + long;
  for (;;) {
    const all = await Promise.all(['/', '/version'].map((p) => fetch(at + p, { signal: AbortSignal.timeout(3000) }).then((r) => r.ok, () => false))), heard = await fetch(`${at}/heard`, { signal: AbortSignal.timeout(3000) }).then((r) => r.ok, () => false);
    if (heard && all.every(Boolean)) return;
    if (Date.now() > until) throw new Error(`not healthy within ${long / 1000} s`);
    await wait(250);
  }
}
