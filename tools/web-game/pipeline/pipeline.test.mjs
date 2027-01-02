// The web game's pipeline where it needs no container: the front of PUT-IT-UP.md is turned whole, two makings of the same game have one print, an environment nobody guards is seen as such, and the workflow gives away no right it does not need.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { Again, runOf, saysHowBack } from './back.mjs';
import { isGuarded, Named } from './guarded.mjs';
import { laysRoom } from '../pages/lay.mjs';
import { printOf, wholeOf } from './images.mjs';
import { frontOf, live, root, web } from './lib.mjs';
import { asked, under } from './slow.mjs';

test('the front that is given as an example is the one the images are tried behind', () => {
  const front = frontOf(readFileSync(join(web, 'server/nginx-front.conf.example'), 'utf8'));
  for (const way of ['location = /room', 'location = /party', 'location = /heard', 'location / {']) assert.ok(front.includes(way), way);
  assert.throws(() => frontOf('server { listen 443 ssl; proxy_pass http://<other>; }'));
});

test('what goes into the room\'s image is whole: the people come up from it alone, each with their sheet', async () => {
  const at = mkdtempSync(join(tmpdir(), 'room-'));
  laysRoom(at);
  const { worldIn } = await import(pathToFileURL(join(at, 'minds.mjs')).href), world = worldIn(), { people } = JSON.parse(readFileSync(join(web, 'minds/people.json'), 'utf8'));
  assert.deepEqual([...world.people.keys()].sort(), people.map((p) => p.id).sort());
  await import(pathToFileURL(join(at, 'minds/scripted.js')).href);
});

test('the same game made twice has one print, another has another', () => {
  const made = (commit, code = 'sails()') => {
    const at = mkdtempSync(join(tmpdir(), 'print-')), [site, server] = ['site', 'server'].map((f) => join(at, f));
    for (const f of [site, server]) mkdirSync(f);
    writeFileSync(join(site, 'index.html'), `<html data-version="${commit}"><p id="ask-version">Version ${commit}</p>`);
    writeFileSync(join(site, 'version'), commit);
    writeFileSync(join(site, 'index.html.br'), commit);
    writeFileSync(join(site, 'a.0123456789.js'), code);
    writeFileSync(join(server, 'server.mjs'), 'opens()');
    writeFileSync(join(server, 'server.test.mjs'), commit);
    return printOf(site, server);
  };
  assert.equal(made('one'), made('two'));
  assert.notEqual(made('one'), made('one', 'rows()'));
});

test('whatever the room needs is laid for its image, let through and copied into it', () => {
  const laid = mkdtempSync(join(tmpdir(), 'room-'));
  laysRoom(laid);
  const read = (f) => readFileSync(join(laid, f), 'utf8'), lets = read('.dockerignore').split('\n'), copied = [...read('Dockerfile').matchAll(/^COPY (.*) \S+$/gm)].flatMap(([, all]) => all.split(' ')), needs = new Set(['server.mjs']);
  for (const f of needs) for (const [, other] of read(f).matchAll(/(?:'\.\/|new URL\(')([\w-]+\.(?:mjs|json))'/g)) needs.add(other);
  assert.ok(['minds.mjs', 'purse.mjs', 'prices.json'].every((f) => needs.has(f)));
  for (const f of [...needs, 'minds']) assert.ok(copied.includes(f) && lets.includes(`!${f}`) && existsSync(join(laid, f)), f);
  assert.ok(existsSync(join(laid, 'minds/world.js')));
});

test('only an environment with somebody to ask is guarded', () => {
  assert.ok(isGuarded({ protection_rules: [{ type: 'branch_policy' }, { type: 'required_reviewers', reviewers: [{ type: 'User' }] }] }));
  for (const none of [null, {}, { protection_rules: [] }, { protection_rules: [{ type: 'wait_timer' }] }, { protection_rules: [{ type: 'required_reviewers', reviewers: [] }] }]) assert.ok(!isGuarded(none));
});

test('a commit written by hand is a commit and nothing else', async () => {
  assert.equal(await wholeOf('a'.repeat(40)), 'a'.repeat(40));
  for (const bad of ['', 'live', 'abc', '$(id)', `${'a'.repeat(40)}0`]) await assert.rejects(wholeOf(bad));
});

test('the page of a run that goes live says the way back, with the run to press', () => {
  const [now, before] = ['a', 'b'].map((c) => c.repeat(40)), run = (id, more = {}) => ({ id, head_sha: before, event: 'push', conclusion: 'success', html_url: `https://x/runs/${id}`, ...more });
  assert.equal(runOf([run(1), run(3), run(4, { event: 'pull_request' }), run(5, { conclusion: 'failure' }), run(6, { head_sha: now })], before).id, 3);
  const says = saysHowBack({ now, before, run: run(3), all: 'https://x/all' });
  assert.ok(says.includes('(https://x/runs/3)') && says.includes(Again) && says.includes(before));
  assert.match(saysHowBack({ now, before, run: null, all: 'https://x/all' }), /Run workflow/);
  assert.match(saysHowBack({ now, before: null }), /the first/);
});

test('the server\'s files say where the images are and nothing of the server', () => {
  const compose = readFileSync(join(live, 'compose.yaml'), 'utf8');
  for (const i of ['room', 'pages']) assert.ok(compose.includes(`ghcr.io/anweather}/web-game-${i}:live`));
  assert.ok(!/^\s*ports:.*(?<!127\.0\.0\.1:\$\{WEB_GAME_(ROOM_)?PORT:-\d{4}\}:\d{4}"\])$/m.test(compose), 'reached from the machine itself alone');
});

const workflow = [join(root, '.github/workflows/web-game.yml'), join(web, 'pipeline/web-game.yml')].find((f) => existsSync(f));
test('every action of the workflow is pinned by its commit, and only two jobs may write, packages alone', { skip: workflow ? false : 'no workflow here' }, () => {
  const text = readFileSync(workflow, 'utf8'), jobs = text.slice(text.indexOf('\njobs:')).split(/\n(?= {2}[a-z]+:\n)/).slice(1);
  for (const [, used] of text.matchAll(/uses: (\S+)/g)) assert.match(used, /^actions\/[\w-]+@[0-9a-f]{40}$/);
  assert.match(text, /\npermissions: \{\}\n/);
  assert.deepEqual(jobs.filter((j) => /: write/.test(j)).map((j) => [j.trim().split(':')[0], ...j.match(/\S+: write/g)]), [['next', 'packages: write'], ['live', 'packages: write']]);
  assert.ok(jobs.find((j) => j.startsWith('  live:')).includes(`name: ${Again}\n`), 'the way back names the job as it is called');
  assert.match(jobs.find((j) => j.startsWith('  live:')), new RegExp(`environment: ${Named}\\n`));
  assert.ok(!/self-hosted|pull_request_target|secrets\./.test(text));
  for (const run of text.matchAll(/run: (?:\|\n((?: {10}.*\n)+)|(.*))/g)) assert.ok(!/\$\{\{/.test(run[1] ?? run[2]), 'nothing from outside is pasted into a shell');
});

test('a job that takes only some folders of the repository has every file its scripts read', { skip: workflow ? false : 'no workflow here' }, () => {
  const text = readFileSync(workflow, 'utf8').replaceAll('\r', ''), jobs = text.slice(text.indexOf('\njobs:')).split(/\n(?= {2}[a-z]+:\n)/).slice(1);
  const reaches = (file, seen = new Set()) => {
    if (seen.has(file)) return seen;
    seen.add(file);
    for (const [, from] of readFileSync(join(root, file), 'utf8').matchAll(/(?:from |import\()'(\.[^']+)'/g)) reaches(join(file, '..', from).replaceAll('\\', '/'), seen);
    return seen;
  };
  const some = jobs.filter((j) => j.includes('sparse-checkout:'));
  assert.equal(some.length, 3);
  for (const job of some) {
    const folders = job.match(/sparse-checkout: (?:\|\n((?: {12}\S+\n)+)|(\S+))/).slice(1).find(Boolean).trim().split(/\s+/);
    for (const [, script] of job.matchAll(/node (tools\/\S+\.mjs)/g)) for (const file of reaches(script)) assert.ok(folders.some((f) => file.startsWith(`${f}/`)), `${script} reads ${file}, which its job does not have`);
    const alone = mkdtempSync(join(tmpdir(), 'web-game-job-'));
    for (const f of folders) cpSync(join(root, f), join(alone, f), { recursive: true, filter: (from) => !/[\\/](out|out-speed|node_modules)$/.test(from) });
    for (const script of new Set([...job.matchAll(/node (tools\/\S+\.mjs)/g)].map((m) => m[1]))) execFileSync(process.execPath, ['--input-type=module', '-e', `await import(${JSON.stringify(String(pathToFileURL(join(alone, script))))})`], { cwd: alone, stdio: 'pipe', timeout: 30000 });
  }
});

test('a slow machine is asked for in words, and only what the command began is held up', () => {
  assert.deepEqual(asked(['--pages', '6', '--', 'node', 'x.mjs', '--pages', '2']), { cores: '0,1', busy: 1, pages: '6', drawing: [450, 1350], command: ['node', 'x.mjs', '--pages', '2'] });
  assert.throws(() => asked(['--pages', '6']), /which command/);
  const all = [[9, 5], [5, 2], [2, 1], [3, 1], [4, 3]].map(([pid, parent]) => ({ pid, parent }));
  assert.deepEqual(under(all, 2).map((p) => p.pid), [9, 5, 2]);
});

test('every file of the server the image takes is let through to it and lies among what is laid', () => {
  const read = (f) => readFileSync(join(web, 'server', f), 'utf8'), takes = [...read('Dockerfile').matchAll(/^COPY (.+) \S+$/gm)].flatMap((m) => m[1].split(' ')), lets = read('.dockerignore').split('\n'), laid = mkdtempSync(join(tmpdir(), 'web-game-laid-'));
  laysRoom(laid);
  for (const f of takes) assert.ok(lets.includes(`!${f}`) && existsSync(join(laid, f)), f);
  for (const f of takes.filter((n) => n.endsWith('.mjs'))) for (const [, other] of read(f).matchAll(/from '\.\/([\w-]+\.mjs)'/g)) assert.ok(takes.includes(other), `${f} asks for ${other}`);
});
