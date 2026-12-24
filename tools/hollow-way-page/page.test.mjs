// The page of the way in, played as somebody plays it, in a headless browser with the stand-in room: it opens without an error, a torch is taken by walking up to it, a stone is laid and lies in the friend's cave too, two friends see each other, a torch burns down, one is never left in the dark for good, and the pit is climbed down by keys. Left out where the page is not made (node tools/hollow-way-page/make.mjs).
import assert from 'node:assert';
import { existsSync } from 'node:fs';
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
  await two.addInitScript((await import('node:fs')).readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8'));
  await two.goto(one.page.url());
  await two.waitForFunction(() => window.hollow?.people, null, { timeout: 40000 });
  for (const p of [one.page, two]) await p.evaluate(() => Object.assign(window.hollow.state, { stopped: true, walking: true, auto: true }));
});
after(() => one?.close());

const put = (page, at, yaw, pitch = 0, torch = 0) => page.evaluate(([a, y, p, t]) => {
  const { state, body, v3 } = window.hollow;
  Object.assign(body, { at: v3(a), vel: v3([0, 0, 0]), holds: null, swims: false, high: 1.72 });
  Object.assign(state, { yaw: y, pitch: p, torch: t, eyeY: undefined });
  state.keys.clear();
}, [at, yaw, pitch, torch]);
const goes = (page, seconds, ...keys) => page.evaluate(([s, k]) => {
  const { state, step, frame, body } = window.hollow;
  k.forEach((c) => state.keys.add(c));
  for (let t = 0; t < s; t += 1 / 20) {
    step(1 / 20);
    if (Math.round(t * 20) % 10 === 0) frame(1 / 2);
  }
  k.forEach((c) => state.keys.delete(c));
  return { at: [body.at.x, body.at.y, body.at.z], torch: state.torch, holds: body.holds?.name ?? null, touch: state.touch, washed: body.washed };
}, [seconds, keys]);

test('a torch is taken by walking up to it', left, async () => {
  await put(one.page, [51, 1, 4.2], -1.4);
  assert.ok((await goes(one.page, 3, 'KeyW')).torch > 600);
});

test('the pit is climbed down by looking down and going on, and one lands on one\'s feet', left, async () => {
  await put(one.page, [135.5, 9.1, 58.3], 2.0, -0.9, 600);
  const end = await goes(one.page, 24, 'KeyW');
  assert.ok(end.at[1] < 2.6 && end.washed === 0, JSON.stringify(end));
});

test('the torch burns down, and then one still sees one\'s hands', left, async () => {
  await put(one.page, [73.5, 4.6, 27.5], 0.8, 0, 3);
  const end = await goes(one.page, 20);
  assert.equal(end.torch, 0);
  assert.ok(end.touch > 0.08, JSON.stringify(end));
});

test('two friends see each other, and a stone one lays lies there for the other', left, async () => {
  await put(one.page, [209, 1.2, 81], 1.4, -0.9, 500);
  await put(two, [213, 1.2, 82], -1.7, 0, 500);
  for (const p of [one.page, two]) await p.evaluate(() => (window.hollow.state.stopped = false));
  await one.page.waitForFunction(() => window.hollow.together.friends.size === 1, null, { timeout: 15000 });
  await one.page.evaluate(() => window.hollow.state.stones.push([209.8, 1.1, 81.2]));
  await two.waitForFunction(() => [...window.hollow.together.friends.values()].some((f) => f.said?.laid?.length === 1 && f.at && f.figure.reaches), null, { timeout: 15000 });
  assert.match(await two.textContent('#friends'), /one friend/);
});

test('nothing went wrong on the way', left, () => assert.deepEqual(one.said, []));
