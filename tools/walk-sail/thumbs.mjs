// Plays the first and the last minute on a phone's screen with nothing but touches, as a stranger's thumbs would: walks to the raft, on to her, back to the oar, takes hold, sails a while; then, set down off the dock, comes in, lets go and walks off. Says what happened. Usage: node tools/walk-sail/thumbs.mjs <folder>
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { opened } from './see.mjs';

const folder = process.argv[2];
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened({ phone: true, share: 0.5 }), cdp = await page.context().newCDPSession(page);
const touch = (type, points) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: points.map(([id, x, y]) => ({ id, x, y })) });
const now = () => page.evaluate(() => {
  const { me, state, here } = window.sailing, d = state.said, at = me.on === 'raft' ? me.local : here.body.at;
  return { on: me.on, holds: me.holds, at: at.map((v) => Math.round(v * 100) / 100), raft: [d[0], d[2]].map(Math.round), speed: Math.round(Math.hypot(d[7], d[9]) * 10) / 10, tied: state.tied, sheet: Math.round(d[17]), oar: Math.round(d[16]), hint: document.getElementById('hint').textContent.slice(0, 90) };
});
const drag = async (id, from, to, ms) => {
  await touch('touchStart', [[id, ...from]]);
  await touch('touchMove', [[id, ...to]]);
  await page.waitForTimeout(ms);
  await touch('touchEnd', []);
};
const shot = (name) => page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 }), tell = async (what) => console.log(what, JSON.stringify(await now()));
const toward = (to) => page.evaluate((p) => {
  const { me, state, here } = window.sailing, a = me.on === 'raft' ? state.pose.out(me.local) : here.body.at, b = state.pose.out(p);
  me.yaw = Math.atan2(b[0] - a[0], b[2] - a[2]);
}, to);

await page.tap('#go');
await tell('begun');
for (let i = 0; i < 12 && (await now()).on !== 'raft'; i++) {
  await toward([0, 0, 0]);
  await drag(1, [90, 640], [90, 560], 1100);
}
await tell('to the raft');
await shot('1-aboard');
for (let i = 0; i < 5; i++) {
  await toward([0, 0, -1.6]);
  await drag(1, [90, 640], [90, 590], 500);
}
await page.evaluate(() => Object.assign(window.sailing.me, { pitch: -0.7 }));
await page.waitForTimeout(400);
await shot('2-the-oar');
const oar = () => page.evaluate(() => [-1.3, -1.5, -1.75, -2, -2.5].map((z) => window.sailing.onScreen([0, 0.12, z])).find(([x, y]) => x > 4 && y > 4 && x < innerWidth - 4 && y < innerHeight - 4) ?? [195, 420]);
await page.touchscreen.tap(...(await oar()).map(Math.round));
await page.waitForTimeout(1200);
await tell('touched the oar');
await shot('3-holds');
await touch('touchStart', [[1, 90, 640], [2, 300, 640]]);
await touch('touchMove', [[1, 135, 640], [2, 300, 590]]);
await page.waitForTimeout(1500);
await shot('4-both-thumbs');
await touch('touchEnd', []);
await tell('both thumbs');
await page.evaluate(() => {
  const { crossing: { home }, worker } = window.sailing, [ax, az] = home.seaWay;
  worker.postMessage({ puts: [home.dockHead[0] + ax * 3.2 - az * 2, home.dockHead[1] + az * 3.2 + ax * 2, (Math.atan2(-az, ax) * 180) / Math.PI] });
});
await page.waitForTimeout(2500);
await tell('off the dock');
await page.waitForTimeout(300);
for (const _ of [0, 1]) await page.touchscreen.tap(200, 400);
await page.waitForTimeout(400);
await tell('let go');
for (let i = 0; i < 9 && (await now()).on === 'raft'; i++) {
  await page.evaluate(() => {
    const { me, state, crossing, home } = window.sailing, a = state.pose.out(me.local), b = home.frame.here(...crossing.home.dockHead);
    Object.assign(me, { yaw: Math.atan2(b[0] - a[0], b[1] - a[2]), pitch: 0 });
  });
  await drag(1, [90, 640], [90, 590], 700);
}
await page.waitForTimeout(1200);
await tell('ashore');
await shot('5-ashore');
await page.tap('#back');
await page.waitForTimeout(1500);
await tell('back to the beach');
await shot('6-the-beach-again');
if (said.length) console.log(said.join('\n').slice(0, 1500));
await close();
