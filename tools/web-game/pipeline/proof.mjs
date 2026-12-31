// Proves the server's updater (tools/web-game/server/live/update.sh) on this machine, with a registry in a container and no server: from today's hand-made install to the first live version, a new version tried beside the running one, one that is sick there and one that is sick only in the other's place, too little memory for two, files of the updater that are old, a line cut in the middle of the fetching, a machine that stops in the middle of the change, two tags of two versions, and the way back; with two players who must come back into their party each time, their world kept through all of it, and what players said and .env untouched. The versions are made from the images of a commit, which images.mjs has built. Not for a machine where the web game runs. Usage: node tools/web-game/pipeline/proof.mjs [--commit <commit>] [--to <registry/owner> (as it was built)] [--browsers <folder> (two hidden browsers as players over one update, with pictures)] [--quick (a sick version is given ten seconds, not a minute)]
import assert from 'node:assert/strict';
import { createHash, randomBytes } from 'node:crypto';
import { execFile, spawn } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { connect, createServer } from 'node:net';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { laysRoom } from '../pages/lay.mjs';
import { named, updaterOf } from './images.mjs';
import { asks, commitOf, healthy, live, said, wait, web } from './lib.mjs';
import { met, party } from './party.mjs';

if (asks('docker', ['image', 'ls', '-q', 'web-game-kept-room']) || asks('docker', ['ps', '-aq', '--filter', 'label=com.docker.compose.project=boatgame-web'])) throw new Error('the web game runs here, or did: this proof would throw it over');
const free = () => new Promise((r) => {
  const s = createServer().listen(0, '127.0.0.1', () => {
    const { port } = s.address();
    s.close(() => r(port));
  });
});
const from = Date.now(), folder = mkdtempSync(join(tmpdir(), 'web-game-proof-')), home = join(folder, 'live'), old = join(folder, 'by-hand'), built = named(commitOf(said('--commit') ?? 'HEAD').commit), [roomPort, pagesPort, store] = [await free(), await free(), await free()];
const says = (what) => console.log(`${((Date.now() - from) / 1000).toFixed(0).padStart(4)} s  ${what}`), docker = (...a) => asks('docker', a), commitFor = (name) => createHash('sha1').update(name).digest('hex'), room = `http://127.0.0.1:${roomPort}`, pages = `http://127.0.0.1:${pagesPort}`;
const env = [`WEB_GAME_PORT=${pagesPort}`, `WEB_GAME_ROOM_PORT=${roomPort}`];
let road = null, players = [], kept = null;

function roadTo(port) {
  const open = new Set(), road = { carried: 0, most: Infinity }, its = createServer((near) => {
    if (road.carried > road.most) return near.destroy();
    const far = connect(port, '127.0.0.1');
    far.on('data', (d) => (road.carried += d.length) > road.most && cut());
    near.pipe(far).pipe(near);
    for (const s of [near, far]) open.add(s.on('error', () => (near.destroy(), far.destroy())).on('close', () => open.delete(s)));
  }), cut = () => open.forEach((s) => s.destroy());
  return new Promise((r) => its.listen(0, '127.0.0.1', () => r(Object.assign(road, { port: its.address().port, close: () => (cut(), its.close()) }))));
}

function made(name, { roomLines = '', pagesLines = '', updater = updaterOf() } = {}) {
  const commit = commitFor(name), at = join(folder, 'made');
  mkdirSync(at, { recursive: true });
  for (const [what, lines] of [['room', `ENV WEB_GAME_COMMIT=${commit}\n${roomLines}`], ['pages', `USER root\nRUN printf '{"commit":"${commit}","date":""}' > /site/version && echo ${name} > /site/${name}.${commit.slice(0, 10)}.js\nUSER 101\n${pagesLines}`]]) {
    writeFileSync(join(at, 'Dockerfile'), `FROM ${built[what]}\nLABEL org.opencontainers.image.revision=${commit}\nLABEL web-game.updater="${updater}"\n${lines}`);
    const image = `127.0.0.1:${store}/anweather/web-game-${what}:${commit}`;
    docker('build', '-q', '--provenance=false', '-t', image, at);
    docker('push', '-q', image);
    docker('image', 'rm', image);
  }
  return commit;
}

async function heavier(commit) {
  const at = `http://127.0.0.1:${store}/v2/anweather/web-game-pages`, sum = (b) => `sha256:${createHash('sha256').update(b).digest('hex')}`, lays = async (bytes) => {
    const { headers } = await fetch(`${at}/blobs/uploads/`, { method: 'POST' }), to = new URL(headers.get('location'), at);
    to.searchParams.set('digest', sum(bytes));
    assert.equal((await fetch(to, { method: 'PUT', headers: { 'content-type': 'application/octet-stream' }, body: bytes })).status, 201);
    return { digest: sum(bytes), size: bytes.length };
  };
  writeFileSync(join(folder, 'heavy'), randomBytes(60e6));
  asks('tar', ['cf', join(folder, 'heavy.tar'), '-C', folder, 'heavy']);
  const layer = readFileSync(join(folder, 'heavy.tar')), kinds = ['application/vnd.oci.image.manifest.v1+json', 'application/vnd.docker.distribution.manifest.v2+json'], answer = await fetch(`${at}/manifests/${commit}`, { headers: { accept: kinds.join(', ') } }), manifest = await answer.json(), config = await (await fetch(`${at}/blobs/${manifest.config.digest}`)).json();
  config.rootfs.diff_ids.push(sum(layer));
  config.history.push({ created_by: 'heavy' });
  manifest.layers.push({ mediaType: manifest.layers[0].mediaType.replace(/[.+]gzip$/, ''), ...(await lays(layer)) });
  Object.assign(manifest.config, await lays(Buffer.from(JSON.stringify(config))));
  assert.equal((await fetch(`${at}/manifests/${commit}`, { method: 'PUT', headers: { 'content-type': answer.headers.get('content-type') }, body: JSON.stringify(manifest) })).status, 201);
}

const goesLive = (commit, ...which) => {
  for (const what of which.length ? which : ['room', 'pages']) docker('buildx', 'imagetools', 'create', '--prefer-index=false', '-t', `127.0.0.1:${store}/anweather/web-game-${what}:live`, `127.0.0.1:${store}/anweather/web-game-${what}:${commit}`);
};
const log = () => (existsSync(join(home, 'update.log')) ? readFileSync(join(home, 'update.log'), 'utf8').trim().split('\n') : []);

function updates({ meanwhile = null } = {}) {
  const was = log().length, began = Date.now();
  return new Promise((r) => {
    const its = spawn(join(home, 'update.sh'), [], { stdio: ['ignore', 'ignore', 'inherit'], detached: true });
    its.on('exit', (code) => r({ code, lines: log().slice(was), long: (Date.now() - began) / 1000 }));
    meanwhile?.(its);
  });
}

const versions = async () => Promise.all([room, pages].map((at) => fetch(`${at}/version`).then((r) => r.json()).then((v) => v.commit, () => null)));
const runs = async (commit) => assert.deepEqual(await versions(), [commit, commit]);
const told = () => docker('compose', '-p', 'boatgame-web', '--project-directory', home, '-f', join(home, 'compose.yaml'), 'exec', '-T', 'room', 'node', 'heard.mjs', '/heard');
const inVolume = () => JSON.parse(docker('compose', '-p', 'boatgame-web', '--project-directory', home, '-f', join(home, 'compose.yaml'), 'exec', '-T', 'room', 'node', '-e', "const fs = require('fs'); console.log(JSON.stringify(Object.fromEntries(fs.readdirSync('/heard').filter((f) => !f.startsWith('counts-') && f !== 'worlds').map((f) => [f, [fs.readFileSync('/heard/' + f, 'hex'), fs.statSync('/heard/' + f).ino, fs.statSync('/heard/' + f).mtimeMs]]))))")), volume = () => docker('volume', 'inspect', '-f', '{{.CreatedAt}} {{.Mountpoint}}', 'boatgame-web_heard'), envFile = () => [readFileSync(join(home, '.env'), 'utf8'), statSync(join(home, '.env')).ino, statSync(join(home, '.env')).mtimeMs];
const untouched = () => ({ volume: volume(), words: inVolume(), env: envFile() });
const noTrialLeft = () => assert.deepEqual([docker('ps', '-aq', '--filter', 'label=com.docker.compose.project=boatgame-web-trial'), docker('volume', 'ls', '-q', '--filter', 'name=boatgame-web-trial'), docker('network', 'ls', '-q', '--filter', 'name=boatgame-web-trial'), existsSync(join(home, 'state/trying'))], ['', '', '', false], 'nothing of the trial is left');
const world = async () => {
  const [a] = players, { all: [w] } = await (await fetch(`${room}/party`, { method: 'POST', headers: { origin: room }, body: JSON.stringify({ t: 'worlds', all: [[a.party, a.crew]] }) })).json();
  return w && [w.gone, w.mine?.place, w.crew.map((c) => c.name)];
}, holdsBack = async (what) => {
  const before = Date.now();
  assert.ok(await met(players, 20000), `${what}: the players are back in their party`);
  assert.ok(players.every((p) => !p.ended));
  assert.match(told(), /fish from the raft/);
  assert.deepEqual(await world(), [640, 'home-village', ['Ben']], `${what}: their world is as it was`);
  noTrialLeft();
  if (kept) assert.deepEqual(untouched(), kept, `${what}: what players said, its volume and .env are as they were, to the byte`);
  assert.equal(readFileSync(join(home, '.env'), 'utf8'), readFileSync(join(folder, 'env'), 'utf8'));
  return ((Date.now() - before) / 1000).toFixed(1);
};

async function apart(does) {
  let away = 0, since = 0;
  const looks = setInterval(() => {
    const is = players.every((a) => players.every((b) => a === b || a.sees.has(b.peer)));
    if (!is) since ||= Date.now();
    else if (since) (away += Date.now() - since), (since = 0);
  }, 20), answer = await does();
  await met(players, 20000);
  await wait(60);
  clearInterval(looks);
  return { ...answer, away: (away / 1000).toFixed(1) };
}

const asked = (args) => new Promise((r) => execFile('docker', args, (e, out) => r(e ? '' : out.trim())));
async function standing() {
  const names = (await asked(['ps', '--format', '{{.Names}}', '--filter', 'name=boatgame-web'])).split('\n').filter(Boolean), used = names.length ? (await asked(['stats', '--no-stream', '--format', '{{.MemUsage}}', ...names])).split('\n') : [], trial = names.filter((n) => n.startsWith('boatgame-web-trial-')).length;
  return { trial, old: names.length - trial, memory: used.reduce((sum, u) => sum + (parseFloat(u) || 0) * (/^[\d.]+GiB/.test(u) ? 1073.7 : /^[\d.]+KiB/.test(u) ? 0.001 : 1.0486), 0) };
}

async function seen() {
  const front = join(folder, 'front.conf'), port = await free();
  writeFileSync(front, readFileSync(join(web, 'server/nginx-front.conf.example'), 'utf8').replace(/^\s*ssl_[^\n]*\n/gm, '').replace(/^\s*listen \[::\][^\n]*\n/gm, '').replace('listen 443 ssl;', `listen 127.0.0.1:${port};`).replace('<host>', '_').replaceAll('127.0.0.1:8092', `127.0.0.1:${roomPort}`).replaceAll('127.0.0.1:8091', `127.0.0.1:${pagesPort}`));
  docker('run', '-d', '--name', 'web-game-proof-front', '--network', 'host', '-v', `${front}:/etc/nginx/conf.d/default.conf:ro`, 'nginxinc/nginx-unprivileged:1.29-alpine');
  await healthy(`http://127.0.0.1:${port}`);
  process.env.WEB_GAME_AT = String(port);
  const { browsed, goes, shot, until } = await import('../site/browsers.mjs'), to = said('--browsers'), b = await browsed({ server: { late: 20, more: 10 } }), ann = await b.opens('', { name: 'ann', size: [640, 400] });
  mkdirSync(to, { recursive: true });
  assert.ok(await goes(ann, 'Ann'));
  const path = ann.url().slice(b.at.length), ben = await b.opens(path, { name: 'ben', phone: true });
  assert.ok(await goes(ben, 'Ben'));
  const both = async () => (await Promise.all([ann, ben].map((p) => until(p, () => window.walk.together.friends.size === 1 && window.partyLine.state === 'in', null, 30000)))).every(Boolean);
  assert.ok(await both(), 'two browsers are in one party');
  await shot(ben, join(to, 'before.png'));
  return async (commit) => {
    assert.ok(await both(), 'the browsers are back in one party');
    assert.ok([ann, ben].every((p) => p.url().endsWith(path)));
    await shot(ben, join(to, 'after.png'));
    await ben.reload();
    assert.ok(await goes(ben), 'the page read anew is playing');
    assert.ok(await both(), 'and in the same party');
    assert.equal(await ben.evaluate(() => fetch('/version').then((r) => r.json()).then((v) => v.commit)), commit);
    console.log(b.said.filter((s) => !/ERR_|WebSocket/.test(s)));
    await b.close();
  };
}

const Quick = process.argv.includes('--quick'), steps = {
  async 'today\'s install by hand, and two players in it'() {
    docker('run', '-d', '--name', 'web-game-proof-store', '-p', `127.0.0.1:${store}:5000`, 'registry:2');
    cpSync(join(web, 'server'), old, { recursive: true, filter: (f) => !/node_modules|server\/live/.test(f) });
    laysRoom(old);
    const site = join(folder, 'site');
    docker('create', '--name', 'web-game-proof-site', built.pages);
    docker('cp', 'web-game-proof-site:/site', site);
    docker('rm', 'web-game-proof-site');
    rmSync(join(site, 'version'));
    writeFileSync(join(site, 'by-hand.0123456789.js'), 'by hand');
    writeFileSync(join(old, '.env'), [`WEB_GAME_FILES=${site}`, ...env].join('\n'));
    docker('tag', built.room, 'boatgame-web-room');
    asks('docker', ['compose', 'up', '-d', '--no-build', '--wait'], { cwd: old });
    players = await party(room);
    assert.ok(await met(players));
    assert.equal((await fetch(`${room}/heard`, { method: 'POST', headers: { origin: room }, body: JSON.stringify({ t: 'told', face: 'good', words: 'fish from the raft' }) })).status, 204);
    for (let i = 0; i < 12; i++, await wait(2000)) for (const p of players) p.keeps(640);
    await wait(6000);
    assert.match(docker('compose', '-p', 'boatgame-web', '--project-directory', old, 'exec', '-T', 'room', 'ls', '/heard/worlds'), new RegExp(`${players[0].party}\\.json`));
    return docker('volume', 'ls', '--format', '{{.Name}}', '--filter', 'name=boatgame-web');
  },
  async 'the move to the first live version'() {
    this.a = made('first');
    road = await roadTo(store);
    goesLive(this.a);
    cpSync(live, home, { recursive: true });
    writeFileSync(join(home, '.env'), [readFileSync(join(old, '.env'), 'utf8'), `WEB_GAME_FROM=127.0.0.1:${road.port}/anweather`].join('\n'));
    cpSync(join(home, '.env'), join(folder, 'env'));
    kept = untouched();
    const { code, lines, away } = await apart(updates);
    assert.equal(code, 0, lines.join());
    assert.equal(lines.length, 1);
    await runs(this.a);
    await holdsBack('the move');
    assert.equal((await fetch(`${pages}/by-hand.0123456789.js`)).status, 200);
    return `${lines[0]}; the players lost sight of each other for ${away} s`;
  },
  async 'nothing new'() {
    const was = docker('ps', '-q'), { code, lines, long } = await updates();
    assert.deepEqual([code, lines, docker('ps', '-q')], [0, [], was]);
    return `not a word, ${long.toFixed(1)} s`;
  },
  async 'a new version'() {
    this.b = made('second');
    goesLive(this.b);
    const back = said('--browsers') ? await seen() : null, stood = [], looks = setInterval(() => stood.push(standing()), 400), { code, lines, away } = await apart(updates);
    clearInterval(looks);
    assert.equal(code, 0, lines.join());
    assert.match(lines[0], /tried beside it for \d+ s$/);
    const seenBeside = (await Promise.all(stood)).filter((s) => s.trial === 2 && s.old === 2), most = Math.max(...seenBeside.map((s) => s.memory));
    assert.ok(seenBeside.length > 0, 'both versions stood at once');
    await runs(this.b);
    await holdsBack('a new version');
    for (const [name, commit] of [['first', this.a], ['second', this.b]]) assert.equal((await fetch(`${pages}/${name}.${commit.slice(0, 10)}.js`)).status, 200, name);
    await back?.(this.b);
    return `${lines[0]}; the players lost sight of each other for ${away} s; both at once held ${Math.round(most)} MB at most; a page of the version before still finds its files${back ? '; two browsers came back too' : ''}`;
  },
  async 'a sick version, tried beside the good one: its room ends at once'() {
    if (Quick) process.env.WEB_GAME_WITHIN = '10';
    goesLive(made('sick-room', { roomLines: 'CMD ["node", "-e", "process.exit(1)"]\n' }));
    const was = docker('ps', '-q', '--no-trunc', '--filter', 'label=com.docker.compose.project=boatgame-web'), { code, lines, long, away } = await apart(updates);
    assert.equal(code, 1);
    delete process.env.WEB_GAME_WITHIN;
    assert.match(lines.join(), Quick ? /not healthy within 10 s beside .* no player met it/ : /not healthy within 60 s beside .* no player met it/);
    assert.equal(away, '0.0', 'nobody lost sight of anybody');
    assert.equal(docker('ps', '-q', '--no-trunc', '--filter', 'label=com.docker.compose.project=boatgame-web'), was, 'the good one was not begun again');
    await runs(this.b);
    await holdsBack('a sick version');
    const again = await updates();
    assert.deepEqual([again.code, again.lines], [0, []]);
    return `${lines[0]}; ${long.toFixed(0)} s in all, the players apart for ${away} s; the next look leaves it alone`;
  },
  async 'a sick version: its first screen is missing'() {
    goesLive(made('sick-pages', { pagesLines: 'USER root\nRUN rm /site/index.html*\nUSER 101\n' }));
    process.env.WEB_GAME_WITHIN = '15';
    const { code, lines, away } = await apart(updates);
    delete process.env.WEB_GAME_WITHIN;
    assert.equal(code, 1);
    assert.equal(away, '0.0');
    await runs(this.b);
    await holdsBack('a page that is not there');
    return lines[0];
  },
  async 'a version that is well beside the other and sick in its place: it cannot bear what players said'() {
    goesLive(made('sick-later', { roomLines: `CMD ["node", "-e", "require('fs').readdirSync('/heard').some((f) => f.startsWith('told-')) ? process.exit(1) : import('/room/server.mjs')"]\n` }));
    process.env.WEB_GAME_WITHIN = '10';
    const { code, lines, away } = await apart(updates);
    delete process.env.WEB_GAME_WITHIN;
    assert.equal(code, 1);
    assert.match(lines.join(), /not healthy within 10 s; back to /);
    await runs(this.b);
    await holdsBack('sick in its place');
    return `${lines[0]}; the players apart for ${away} s`;
  },
  async 'too little memory for two, and files of the updater that are old'() {
    const older = made('older-files', { updater: updaterOf().replace(/update\.sh=\w+/, 'update.sh=0123456789ab') });
    goesLive(older);
    process.env.WEB_GAME_FREE = '100';
    const { code, lines } = await updates();
    delete process.env.WEB_GAME_FREE;
    assert.equal(code, 0);
    assert.match(lines[0], /not tried beside it first: 100 MB of memory were free, 250 are needed$/);
    assert.match(lines[1], /not the files that .* was made with: update\.sh; README\.md says how/);
    assert.deepEqual((await updates()).lines, [], 'said once');
    await runs(older);
    await holdsBack('too little memory');
    goesLive(this.b);
    assert.equal((await updates()).code, 0);
    return `${lines.join(' | ')}; said once`;
  },
  async 'the machine stops in the middle of a trial'() {
    const next = made('after-the-trial');
    goesLive(next);
    await updates({ meanwhile: (its) => {
      const timer = setInterval(() => {
        if (docker('ps', '-q', '--filter', 'label=com.docker.compose.project=boatgame-web-trial').split('\n').length < 2) return;
        clearInterval(timer);
        try {
          process.kill(-its.pid, 'SIGKILL');
        } catch {}
      }, 100);
    } });
    await runs(this.b);
    assert.ok(existsSync(join(home, 'state/trying')));
    const { code, lines } = await updates();
    assert.equal(code, 0);
    await runs(next);
    await holdsBack('a stop in the trial');
    goesLive(this.b);
    assert.equal((await updates()).code, 0);
    return `killed while both stood; the next look cleared it away: ${lines[0]}`;
  },
  async 'the line is cut while it fetches'() {
    this.c = made('third');
    await heavier(this.c);
    goesLive(this.c);
    Object.assign(road, { carried: 0, most: 20e6 });
    const { code, lines, long } = await updates(), { carried } = road;
    assert.equal(code, 1, lines.join());
    assert.equal(lines.length, 1);
    assert.ok(carried > 20e6, 'it was cut in the middle');
    await runs(this.b);
    const again = await updates();
    assert.deepEqual([again.code, again.lines], [1, []]);
    await holdsBack('a cut line');
    road.most = Infinity;
    const { lines: then } = await updates();
    await runs(this.c);
    return `${lines[0]} (after ${(carried / 1e6).toFixed(0)} MB, ${long.toFixed(0)} s); said once, not each time; the line back: ${then[0]}`;
  },
  async 'the machine stops in the middle of the change'() {
    this.d = made('fourth');
    goesLive(this.d);
    const good = readFileSync(join(home, 'state/good'), 'utf8');
    await updates({ meanwhile: (its) => {
      const timer = setInterval(async () => {
        if ((await versions())[0] !== this.d) return;
        clearInterval(timer);
        try {
          process.kill(-its.pid, 'SIGKILL');
        } catch {}
      }, 20);
    } });
    assert.equal(readFileSync(join(home, 'state/good'), 'utf8'), good, 'it was stopped before it was sure');
    const { code, lines } = await updates();
    assert.equal(code, 0);
    await runs(this.d);
    await holdsBack('a stop in the middle');
    assert.equal((await fetch(`${pages}/third.${this.c.slice(0, 10)}.js`)).status, 200);
    return `killed before it was sure; the next look: ${lines[0]}`;
  },
  async 'only one of the two tags has moved'() {
    goesLive(this.a, 'room');
    const { code, lines } = await updates();
    assert.equal(code, 0);
    await runs(this.d);
    return lines[0];
  },
  async 'the way back to an older version, by the tag'() {
    goesLive(this.a);
    const { code, lines, away } = await apart(updates);
    assert.equal(code, 0);
    await runs(this.a);
    await holdsBack('the way back');
    return `${lines[0]}; the players apart for ${away} s; kept here: ${docker('image', 'ls', '-q', 'web-game-kept-pages').split('\n').length} versions`;
  },
  async 'somebody took a container down'() {
    docker('rm', '-f', 'boatgame-web-room-1');
    const { lines } = await updates();
    await runs(this.a);
    await holdsBack('a container taken down');
    return lines[0];
  },
};

let fine = false;
try {
  const all = {};
  for (const [name, does] of Object.entries(steps)) says(`yes ${name}: ${await does.call(all)}`);
  fine = true;
} catch (e) {
  console.error(e.stderr || e.stack);
  console.error(log().join('\n'));
  if (existsSync(join(home, 'state'))) for (const f of readdirSync(join(home, 'state')).filter((n) => /started|refused|sick/.test(n))) console.error(`-- ${f}\n${readFileSync(join(home, 'state', f), 'utf8')}`);
} finally {
  players.forEach((p) => p.leaves());
  road?.close();
  if (docker('ps', '-aq', '--filter', 'label=com.docker.compose.project=boatgame-web-trial')) asks('docker', ['compose', '-p', 'boatgame-web-trial', 'down', '-v'], { cwd: home, env: { ...process.env, WEB_GAME_FROM: 'none' } });
  if (existsSync(home)) asks('docker', ['compose', 'down', '-v'], { cwd: home, env: { ...process.env, WEB_GAME_FROM: 'none' } });
  for (const c of ['web-game-proof-store', 'web-game-proof-front']) docker('rm', '-fv', c);
  const kept = docker('image', 'ls', '--format', '{{.Repository}}:{{.Tag}}').split('\n').filter((i) => /^(web-game-kept-|boatgame-web-room|127\.0\.0\.1:)/.test(i) && !i.endsWith(':<none>'));
  if (kept.length) docker('image', 'rm', '-f', ...kept);
  rmSync(folder, { recursive: true, force: true });
}
process.exit(fine ? 0 : 1);
