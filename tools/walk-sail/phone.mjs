// A phone held upright, played by touches alone: wades to the raft, touches the oar, sails with two thumbs, looks for the smoke, lets go. Says at every second of a stretch of sailing whether the smoke can be seen past the sail (by asking what the picture shows there), so that ways of looking past it can be held against each other. Usage: node tools/walk-sail/phone.mjs <folder> [--seconds 40 (of sailing)] [--no-lean (as it was: one sits still)]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { blind, browsed, facts, shot, steers, until } from './see.mjs';

const args = process.argv.slice(2), still = args.includes('--no-lean') && args.splice(args.indexOf('--no-lean'), 1).length > 0, seconds = args.includes('--seconds') ? Number(args.splice(args.indexOf('--seconds'), 2)[1]) : 40, [folder] = args;
mkdirSync(folder, { recursive: true });
const b = await browsed(), page = await b.opens({ phone: true, share: 0.6 }), cdp = await page.context().newCDPSession(page);
const touch = (type, points) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: points.map(([id, x, y]) => ({ id, x, y })) });
const drag = async (id, from, to, ms) => {
  await touch('touchStart', [[id, ...from]]);
  await touch('touchMove', [[id, ...to]]);
  await page.waitForTimeout(ms);
  await touch('touchEnd', []);
};
const toward = (to) => page.evaluate((p) => {
  const { voyage: v, state, body } = window.walk, a = v.on ? v.feet() : body.at, q = v.pose.out(p);
  Object.assign(state, { yaw: Math.atan2(q[0] - a[0], q[2] - a[2]), pitch: -0.1 });
}, to), tell = async (what) => console.log(what, JSON.stringify(await page.evaluate(() => {
  const { voyage: v } = window.walk;
  return { on: v.on, works: v.works, how: v.how, at: v.local.map((x) => Math.round(x * 100) / 100), oar: Math.round(v.row[16]), sheet: Math.round(v.row[17]), hint: document.getElementById('hint').textContent.slice(0, 100) };
})));
await page.evaluate(() => {
  const { body } = window.walk;
  body.set(160.6, undefined, 187.5);
});
for (let i = 0; i < 14 && !(await page.evaluate(() => window.walk.voyage.on)); i++) {
  await toward([0, 0, 0]);
  await drag(1, [90, 640], [90, 560], 900);
}
await tell('waded');
await shot(page, join(folder, '1-aboard.png'));
for (let i = 0; i < 4; i++) {
  await toward([0.3, 0, -1.4]);
  await drag(1, [90, 640], [90, 600], 350);
}
await tell('by the oar');
await page.touchscreen.tap(195, 430);
await page.waitForTimeout(900);
await tell('touched');
await touch('touchStart', [[1, 90, 640], [2, 300, 640]]);
await touch('touchMove', [[1, 130, 640], [2, 300, 590]]);
await page.waitForTimeout(1200);
await shot(page, join(folder, '2-two-thumbs.png'));
await touch('touchEnd', []);
await tell('two thumbs');
await steers(page);
if (still) await page.evaluate(() => Object.defineProperty(window.walk.voyage, 'lean', { get: () => 0, set: () => {} }));
await page.waitForTimeout(3000);
let sees = 0, all = 0;
const seen = () => page.evaluate(() => {
  const { voyage: v, drawn, state } = window.walk, { crossing } = v, [hx, hz] = v.frame.here(...crossing.home.dockHead), eye = drawn.basis.eye, mast = [0, 0, 1.4], turn = (v.row[18] * Math.PI) / 180, s = drawn.seen, clip = (p) => [0, 1, 3].map((r) => s[r] * p[0] + s[r + 4] * p[1] + s[r + 8] * p[2] + s[r + 12]);
  const [x, y, w] = clip([hx, 4, hz]), on = w > 0 && Math.abs(x / w) < 0.95 && Math.abs(y / w) < 0.95, a = v.pose.in(eye), c = v.pose.in([hx, 4, hz]), n = [Math.cos(turn), 0, -Math.sin(turn)], d = [c[0] - a[0], c[1] - a[1], c[2] - a[2]], down = d[0] * n[0] + d[2] * n[2], t = down ? ((mast[0] - a[0]) * n[0] + (mast[2] - a[2]) * n[2]) / down : -1, hit = d.map((q, k) => a[k] + q * t), along = (hit[0] - mast[0]) * Math.sin(turn) + (hit[2] - mast[2]) * Math.cos(turn);
  return { on, covered: t > 0 && t < 1 && Math.abs(along) < 1.75 && hit[1] > 0.55 && hit[1] < 3.9, lean: Math.round(v.lean * 100) / 100, smoke: Math.round(Math.atan2(c[0], c[2]) * 57.3), course: Math.round(v.course * 57.3), looks: Math.round((state.yaw - v.pose.yaw) * 57.3) % 360, yard: Math.round(v.row[18]) };
});
await blind(page);
const until_ = Date.now() + seconds * 1000;
while (Date.now() < until_) {
  const one = await seen();
  all++;
  if (args.includes('--each') && all % 6 === 0) console.log(JSON.stringify(one));
  if (one.on && !one.covered) sees++;
  await page.waitForTimeout(250);
}
await blind(page, false);
await page.waitForTimeout(800);
console.log(`the smoke in sight ${Math.round((sees / all) * 100)}% of ${all} looks`, JSON.stringify(await seen()), JSON.stringify(await facts(page)));
await shot(page, join(folder, '3-sailing.png'));
for (const _ of [0, 1]) await page.touchscreen.tap(200, 420);
await page.waitForTimeout(500);
await tell('let go');
for (const e of new Set(b.said)) console.log('trouble', e.slice(0, 300));
await b.close();
