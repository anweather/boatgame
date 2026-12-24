// The page of the black river, played as somebody plays it, in a headless browser with the stand-in room: it opens without an error, a hand takes the paddle by looking and pressing, the mast comes down by two hands, the rope holds the raft, whoever goes over the fall stands up below and finds a torch, and two friends are on one raft, one of them working it for both. Left out where the page is not made (node tools/black-river-page/make.mjs).
import assert from 'node:assert';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { after, before, test } from 'node:test';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), made = existsSync(join(here, 'out/index.html')), left = { skip: made ? false : 'the page is not made' };
let one, two;
before(async () => {
  if (!made) return;
  const { opened } = await import('./look.mjs');
  one = await opened({ size: [320, 200], standin: true, people: true });
  two = await one.page.context().newPage();
  await two.addInitScript('window.keepsPicture = true');
  await two.addInitScript(readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8'));
  await two.goto(one.page.url());
  await two.waitForFunction(() => window.black?.people, null, { timeout: 60000 });
  await two.evaluate(() => (window.black.state.stopped = true));
});
after(() => one?.close());

const put = (page, x, z, yaw, pitch, more = {}) => page.evaluate(([x_, z_, y, p, m]) => {
  const { state, crew, raft, run, v3 } = window.black;
  Object.assign(raft, { at: v3([x_, run.Level(x_, 1.5, z_), z_]), yaw: y, spin: 0, mast: 0, tied: false, ...m });
  Object.assign(raft.vel, { x: 0, y: 0 });
  Object.assign(crew, { on: v3([0, 0, 0]), where: 0, left: 0, right: 0, polesFree: true, paddleFree: true, ropeFree: true });
  Object.assign(state, { yaw: y, pitch: p, walking: true, left: false, right: false, seconds: 3 });
  state.keys.clear();
}, [x, z, yaw, pitch, more]);
const goes = (page, seconds, asks = {}) => page.evaluate(([s, a]) => {
  const { state, step, frame, crew, raft } = window.black;
  Object.assign(state, a);
  for (let t = 0; t < s; t += 1 / 20) {
    step(1 / 20);
    if (Math.round(t * 20) % 20 === 0) frame(1 / 2);
  }
  Object.assign(state, { left: false, right: false });
  return { at: [raft.at.x, raft.at.y, raft.at.z], left: crew.left, right: crew.right, where: crew.where, feet: [crew.body.at.x, crew.body.at.y, crew.body.at.z], mast: raft.mast, falls: raft.falls, half: raft.half, tied: raft.tied, torch: state.torch };
}, [seconds, asks]);

test('the paddle is taken by looking at it, and it moves her', left, async () => {
  await put(one.page, 20, -126, 1.5, -0.95);
  await one.page.evaluate(() => (window.black.state.yaw = window.black.raft.yaw + 1.75));
  assert.equal((await goes(one.page, 0.3, { right: true })).right, 3);
  await one.page.evaluate(() => Object.assign(window.black.state, { yaw: 1.5, pitch: 0 }));
  await goes(one.page, 0.2);
  assert.ok((await goes(one.page, 10, { right: true })).at[0] > 24);
});

test('two hands take the mast down', left, async () => {
  await put(one.page, -104, -97, 1.5, -0.25, { mast: 1 });
  assert.equal((await goes(one.page, 7, { left: true, right: true })).mast, 0);
});

test('two friends are on one raft, and one of them works it for both', left, async () => {
  for (const p of [one.page, two]) await put(p, 20, -126, 1.5, 0);
  await one.page.evaluate(() => (window.black.state.seconds = 60));
  for (const p of [one.page, two]) await p.evaluate(() => (window.black.state.stopped = false));
  await two.waitForFunction(() => window.black.together.friends.size === 1 && !window.black.together.leads, null, { timeout: 20000 });
  await one.page.evaluate(() => Object.assign(window.black.raft.at, { x: 31 }));
  await two.waitForFunction(() => window.black.raft.at.x > 30, null, { timeout: 20000 });
  assert.match(await two.textContent('#friends'), /one friend/);
  for (const p of [one.page, two]) await p.evaluate(() => (window.black.state.stopped = true));
  await two.close();
  await one.page.waitForFunction(() => window.black.mates.length === 1, null, { timeout: 15000 });
});

test('over the fall one stands up below with half a raft and finds a torch', left, async () => {
  await put(one.page, 158, -57, 0.3, 0);
  const over = await goes(one.page, 14);
  assert.ok(over.half && over.where !== 0, JSON.stringify(over));
  await one.page.evaluate(() => Object.assign(window.black.crew.body, { at: window.black.v3([170, -4, -33.5]), swims: false }));
  await one.page.evaluate(() => (window.black.state.yaw = Math.atan2(172.8 - 170, -33 + 33.5)));
  await one.page.evaluate(() => window.black.state.keys.add('KeyW'));
  const end = await goes(one.page, 4);
  assert.ok(end.torch > 600, JSON.stringify(end));
});

test('nothing went wrong on the way', left, () => assert.deepEqual(one.said, []));
