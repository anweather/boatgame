// The server's updater (../server/live/update.sh) with a Docker that is only pretended, so that it is asked at every change and in seconds: a new version is tried in a project of its own before the running one is touched, a sick one never reaches the players' ports, and nothing it ever says to Docker can take what players said, its volume or .env. The same with real containers: proof.mjs.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { chmodSync, cpSync, mkdirSync, mkdtempSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { updaterOf } from './images.mjs';
import { live } from './lib.mjs';

const Docker = `#!${process.execPath}
const fs = require('fs'), args = process.argv.slice(2), all = args.join(' '), at = process.env.PRETENDS, project = process.env.COMPOSE_PROJECT_NAME || 'boatgame-web', last = args.at(-1);
const s = JSON.parse(fs.readFileSync(at + '/s.json')), keeps = () => fs.writeFileSync(at + '/s.json', JSON.stringify(s)), says = (v) => (console.log(v), process.exit(0)), fails = () => process.exit(1);
fs.appendFileSync(at + '/said.jsonl', JSON.stringify({ project, all, port: process.env.WEB_GAME_PORT ?? null, key: process.env.ANTHROPIC_API_KEY ?? null, minds: process.env.WEB_GAME_MINDS ?? null, folder: process.env.DOCKER_CONFIG ?? null, host: process.env.DOCKER_HOST ?? null }) + '\\n');
const which = (image) => (image.endsWith(':live') ? s.live : s.kept[image]);
if (all === 'compose config --images') says('x/web-game-room:live\\nx/web-game-pages:live');
if (all.startsWith('context inspect')) says('unix:///run/user/7/docker.sock');
if (args[0] === 'pull') process.exit(fs.existsSync((process.env.DOCKER_CONFIG ?? process.env.HOME + '/.docker') + '/config.json') ? 1 : 0);
if (args[0] === 'tag') (s.kept[args[2]] = which(args[1])), keeps(), process.exit(0);
if (all.startsWith('image inspect')) {
  const v = which(last);
  if (!v) fails();
  says(all.includes('.Id') ? 'id-' + v + (/room/.test(last) ? '-room' : '-pages') : all.includes('web-game.updater') ? s.updater : v);
}
if (args[0] === 'inspect') says('true id-' + last);
if (all.startsWith('compose ps')) s.up[project] ? says(s.up[project] + (last === 'pages' ? '-pages' : '-room')) : process.exit(0);
if (all.startsWith('compose up')) (s.up[project] = s.kept[process.env.WEB_GAME_ROOM_IMAGE]), keeps(), process.exit(0);
if (all.startsWith('compose down')) delete s.up[project], keeps(), process.exit(0);
if (all.startsWith('compose port')) says(project + ':' + last);
if (all.startsWith('compose cp')) fs.mkdirSync(last);
`, Curl = `#!${process.execPath}
const fs = require('fs'), [, project, path] = /http:\\/\\/([^:]+):\\d+(.*)/.exec(process.argv.at(-1)), s = JSON.parse(fs.readFileSync(process.env.PRETENDS + '/s.json')), v = s.up[project];
if (!v || s.sick.includes(v) || (project === 'boatgame-web' && s.sickInItsPlace.includes(v))) process.exit(7);
console.log(path === '/version' ? v : path === '/healthz' ? '{"ok":true}' : '<html>');
`;

function machine() {
  const home = mkdtempSync(join(tmpdir(), 'live-')), at = join(home, 'pretends'), folder = join(home, 'web-game');
  mkdirSync(join(at, 'bin'), { recursive: true });
  cpSync(live, folder, { recursive: true });
  writeFileSync(join(folder, '.env'), 'WEB_GAME_PORT=8091\nWEB_GAME_HEARS=1\n');
  for (const [name, text] of [['docker', Docker], ['curl', Curl], ['sleep', '#!/bin/sh\nexec /bin/sleep 0.05\n']]) {
    writeFileSync(join(at, 'bin', name), text);
    chmodSync(join(at, 'bin', name), 0o755);
  }
  const reads = () => JSON.parse(readFileSync(join(at, 's.json'))), env = () => [readFileSync(join(folder, '.env'), 'utf8'), statSync(join(folder, '.env')).mtimeMs, statSync(join(folder, '.env')).ino], first = env(), everything = [];
  writeFileSync(join(at, 's.json'), JSON.stringify({ live: null, kept: {}, up: {}, sick: [], sickInItsPlace: [], updater: updaterOf() }));
  const runs = (change = {}, more = {}) => {
    writeFileSync(join(at, 's.json'), JSON.stringify({ ...reads(), ...change }));
    writeFileSync(join(at, 'said.jsonl'), '');
    const { status, stdout, stderr } = spawnSync(join(folder, 'update.sh'), { encoding: 'utf8', env: { PATH: `${join(at, 'bin')}:${process.env.PATH}`, HOME: home, PRETENDS: at, WEB_GAME_WITHIN: '3', WEB_GAME_FREE: '4000', ...more } }), said = readFileSync(join(at, 'said.jsonl'), 'utf8').trim().split('\n').filter(Boolean).map((l) => JSON.parse(l));
    everything.push(...said);
    assert.equal(stderr, '');
    assert.deepEqual(env(), first, '.env is as it was');
    return { status, log: stdout.trim(), said, ups: said.filter((c) => c.all.startsWith('compose up')).map((c) => c.project), up: reads().up };
  };
  return { runs, everything, home };
}

const Players = 'boatgame-web', Beside = 'boatgame-web-trial', [one, two, three, four] = ['1', '2', '3', '4'].map((c) => c.repeat(40));

test('a new version is tried beside the running one, a sick one is never met, and nothing kept is touched', () => {
  const { runs, everything } = machine();
  const first = runs({ live: one });
  assert.deepEqual([first.status, first.ups, first.up], [0, [Players], { [Players]: one }]);

  const next = runs({ live: two });
  assert.deepEqual([next.status, next.ups, next.up], [0, [Beside, Players], { [Players]: two }]);
  assert.match(next.log, /tried beside it for \d+ s$/);
  assert.equal(next.said.find((c) => c.all.startsWith('compose up')).port, '0', 'on a port nobody chose');
  assert.ok(next.said.filter((c) => c.project === Beside).every((c) => c.key === '' && c.minds === '0'), 'a trial has no key, for its purse is empty and forgotten');
  assert.ok(next.said.filter((c) => c.project === Players).every((c) => c.key === null && c.minds === null), 'the players\' one has what .env says');
  assert.ok(next.said.findIndex((c) => c.all.startsWith('compose down')) < next.said.findLastIndex((c) => c.all.startsWith('compose up')), 'the trial is gone before the change, so the two never need more than twice one');

  const sick = runs({ live: three, sick: [three] });
  assert.deepEqual([sick.status, sick.ups, sick.up], [1, [Beside], { [Players]: two }]);
  assert.match(sick.log, /no player met it$/);
  assert.deepEqual(runs().ups, [], 'and is not tried again');

  const later = runs({ live: four, sickInItsPlace: [four] });
  assert.deepEqual([later.status, later.ups, later.up], [1, [Beside, Players, Players], { [Players]: two }]);
  assert.match(later.log, /back to 2/);

  const narrow = runs({ live: one }, { WEB_GAME_FREE: '80' });
  assert.deepEqual([narrow.status, narrow.ups], [0, [Players]]);
  assert.match(narrow.log, /not tried beside it first: 80 MB/);

  for (const { all, project } of everything) {
    assert.ok(!/^(volume|system|container|rm|run|exec|cp)\b|^compose (rm|exec|run|kill)\b/.test(all), all);
    if (/\bdown\b|--volumes|(^| )-v( |$)/.test(all)) assert.equal(project, Beside, all);
    assert.ok(!/heard|\.env/.test(all), all);
  }
});

test('an old login saved on the machine is not sent along when the images are fetched, and stays as it was', () => {
  const { runs, home } = machine(), login = join(home, '.docker/config.json'), text = '{"auths":{"ghcr.io":{"auth":"b2xk"}}}';
  mkdirSync(join(home, '.docker'));
  writeFileSync(login, text);
  const { status, said, up } = runs({ live: one }), pulls = said.filter((c) => c.all.startsWith('pull'));
  assert.deepEqual([status, up], [0, { [Players]: one }]);
  assert.deepEqual(pulls.map((c) => [c.folder, c.host]), Array(2).fill([join(home, 'web-game/state/no-login'), 'unix:///run/user/7/docker.sock']));
  assert.ok(said.filter((c) => !c.all.startsWith('pull')).every((c) => c.folder === null), 'all else is asked of Docker as this machine has it, its compose too');
  assert.equal(readFileSync(login, 'utf8'), text);
});

test('files of the updater that are not those of the version are named in the log, once', () => {
  const { runs } = machine();
  assert.doesNotMatch(runs({ live: one }).log, /not the files/);
  assert.match(runs({ live: two, updater: updaterOf().replace(/update\.sh=\w+/, 'update.sh=0123456789ab') }).log, /not the files that 2+-\w+ was made with: update\.sh; README\.md says how/);
  assert.equal(runs().log, '');
});

test('the updater writes nothing into .env and names no volume', () => {
  const text = readFileSync(join(live, 'update.sh'), 'utf8').split('\n').slice(2).join('\n');
  assert.doesNotMatch(text, /\.env\b|heard/);
  assert.deepEqual([...text.matchAll(/^.*(?:down|--volumes).*$/gm)].map((m) => /^\s*in_the_trial /.test(m[0])), [true]);
});

test('the key is handed to the players\' server alone, from .env, and with none the rules answer', () => {
  const text = readFileSync(join(live, 'compose.yaml'), 'utf8'), [room, pages] = text.split(/^  pages:$/m);
  assert.match(room, /ANTHROPIC_API_KEY: "\$\{ANTHROPIC_API_KEY:-\}"/);
  assert.match(room, /MINDS_MONTH: "\$\{WEB_GAME_MINDS_MONTH:-50\}"/);
  assert.match(room, /MINDS_DAY: "\$\{WEB_GAME_MINDS_DAY:-4\}"/);
  assert.doesNotMatch(pages, /KEY|MINDS/);
  assert.doesNotMatch(readFileSync(join(live, '../Dockerfile'), 'utf8') + readFileSync(join(live, '../pages.Dockerfile'), 'utf8'), /KEY|\.env/);
});
