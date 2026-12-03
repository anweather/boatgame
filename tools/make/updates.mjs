#!/usr/bin/env node
// The game's updates in small steps, measured (T87): a stand-in game the real one's size and shape packed at two versions by release.mjs --dry-run into a local feed served on 127.0.0.1, a copy of the first installed, then the delta's size against the full package, the seconds from start to the new version running, and the start with no network; a stand-in save checked byte for byte. Windows only; publishes nothing.
import { execFileSync } from 'node:child_process';
import { createHash, randomBytes } from 'node:crypto';
import { createReadStream, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { createServer as httpServer } from 'node:http';
import { createServer as tcpServer } from 'node:net';
import os from 'node:os';
import path from 'node:path';
import * as u from '../lib/updates.mjs';

const usage = `node tools/make/updates.mjs prove [--scale 1] [--keep]
  prove      two stand-in versions (0.0.12, then 0.0.13 with a code change: Boat.Player.dll, level0 and a twentieth of
             sharedassets0.assets new) packed by release.mjs --dry-run, a copy of 0.0.12 updated from the feed over http on
             127.0.0.1, and started with no network; prints the numbers
  --scale    the stand-in's size against the real game's (tools/update/game-shape.txt, R24's build: 244 files, 152 MB)
  --keep     leave the work folder (it is printed) for a look
node tools/make/updates.mjs standin <folder> <version> [--scale 1]   a stand-in game folder, with the launcher`;
const args = process.argv.slice(2);
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
if (args.length === 0 || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
if (process.platform !== 'win32') { console.log('the launcher and vpk are Windows builds: run this on the PC'); process.exit(1); }
const scale = Number(flag('--scale', '1'));

if (args[0] === 'standin') {
  u.makeStandIn(path.resolve(args[1]), args[2], { scale });
  console.log(`${args[1]}: stand-in ${args[2]}, ${mb(u.folderBytes(args[1]))} MB`);
  process.exit(0);
}
if (args[0] !== 'prove') { console.log(usage); process.exit(1); }

const work = path.join(os.tmpdir(), `boat-t87-prove-${process.pid}-${randomBytes(3).toString('hex')}`);
const feed = path.join(work, 'feed');
const saves = path.join(work, 'saves');
mkdirSync(saves, { recursive: true });
writeFileSync(path.join(saves, 'save.json'), randomBytes(48 * 1024));
writeFileSync(path.join(saves, 'settings.txt'), 'detail 1\n');
const savedBefore = hashOf(saves);
const rows = [];

try {
  for (const version of ['0.0.12', '0.0.13']) {
    const app = path.join(work, `app-${version}`);
    u.makeStandIn(app, version, { scale });
    const began = Date.now();
    execFileSync('node', [path.join(u.root, 'tools', 'make', 'release.mjs'), 'alpha', '--dry-run', '--feed', feed, '--build', app, '--version', version], { stdio: ['ignore', 'pipe', 'inherit'] });
    rows.push([`pack ${version} (release.mjs --dry-run)`, `${((Date.now() - began) / 1000).toFixed(1)} s`]);
    if (version === '0.0.12') rows.push(['the game folder', `${mb(u.folderBytes(app))} MB, ${count(app)} files`]);
    rmSync(app, { recursive: true, force: true });
  }
  const assets = u.feedOf(feed, 'stable').Assets;
  const full = assets.find((a) => a.Version === '0.0.13' && a.Type === 'Full');
  const delta = assets.find((a) => a.Version === '0.0.13' && a.Type === 'Delta');
  rows.push(['full package 0.0.13', `${mb(full.Size)} MB`]);
  rows.push(['delta 0.0.12 to 0.0.13', `${mb(delta.Size)} MB (${(100 * delta.Size / full.Size).toFixed(1)}% of the full)`]);

  const server = httpServer((req, res) => {
    const file = path.join(feed, decodeURIComponent(new URL(req.url, 'http://x').pathname).replace(/^\/+/, ''));
    if (!file.startsWith(feed) || !existsSync(file) || statSync(file).isDirectory()) { res.writeHead(404); res.end(); return; }
    res.writeHead(200, { 'content-length': statSync(file).size });
    createReadStream(file).pipe(res);
  });
  await new Promise((r) => server.listen(0, '127.0.0.1', r));
  const url = `http://127.0.0.1:${server.address().port}/`;
  const inst = u.installFrom(path.join(feed, 'installers'), feed, 'stable', '0.0.12', path.join(work, 'install'));
  const update = await run(inst, ['--feed', url]);
  rows.push(['start to 0.0.13 running (check, delta, apply, restart)', `${(update.ms / 1000).toFixed(2)} s, started ${update.version}`]);
  for (const line of readFileSync(path.join(inst, 'updates.log'), 'utf8').trim().split('\n')) console.log(`  log: ${line}`);
  const again = await run(inst, ['--feed', url]);
  rows.push(['start when up to date', `${(again.ms / 1000).toFixed(2)} s, started ${again.version}`]);
  server.close();

  const silent = tcpServer((s) => s.on('error', () => {}));
  await new Promise((r) => silent.listen(0, '127.0.0.1', r));
  const hangs = await run(inst, ['--feed', `http://127.0.0.1:${silent.address().port}/`], true);
  rows.push(['no network: a feed that never answers', `${(hangs.ms / 1000).toFixed(2)} s, started ${hangs.version}`]);
  silent.close();
  const refused = await run(inst, ['--feed', 'http://127.0.0.1:9/']);
  rows.push(['no network: refused', `${(refused.ms / 1000).toFixed(2)} s, started ${refused.version}`]);
  const unknown = await run(inst, ['--feed', 'https://boat-t87.invalid/']);
  rows.push(['no network: a name that does not resolve', `${(unknown.ms / 1000).toFixed(2)} s, started ${unknown.version}`]);
  const back = await run(inst, ['--feed', 'http://127.0.0.1:9/', '--back']);
  rows.push(['go back, with no network (from the kept 0.0.12)', `${(back.ms / 1000).toFixed(2)} s, started ${back.version}`]);
  rows.push(['the stand-in save and settings', hashOf(saves) === savedBefore ? 'byte for byte the same' : 'CHANGED']);
} finally {
  const width = Math.max(...rows.map((r) => r[0].length));
  console.log(`\nscale ${scale} of the real game's files\n` + rows.map(([a, b]) => `${a.padEnd(width)}  ${b}`).join('\n'));
  if (args.includes('--keep')) console.log(`kept: ${work}`);
  else rmSync(work, { recursive: true, force: true });
}

async function run(inst, extra, leaveRunning = false) {
  const r = await u.launchAndWait(inst, [...extra, '-save-folder', saves], path.join(inst, 'game.log'), { leaveRunning });
  if (!leaveRunning && r.code !== 0) throw new Error(r.out);
  return r;
}

function hashOf(folder) {
  const h = createHash('sha256');
  for (const f of readdirSync(folder).sort()) h.update(f).update(readFileSync(path.join(folder, f)));
  return h.digest('hex');
}

function count(folder) {
  return readdirSync(folder, { withFileTypes: true }).reduce((n, e) => n + (e.isDirectory() ? count(path.join(folder, e.name)) : 1), 0);
}

function mb(bytes) { return (bytes / (1024 * 1024)).toFixed(2); }
