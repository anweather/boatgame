// Plays the whole voyage by script in one browser: from the beach on to the raft, over to the smoke, off at the dock and into the village's middle, back when the wind has turned, and ashore on the cay, taking pictures and saying what each frame cost and whether anything stood still. In between the sums run faster than the clock, so that it takes about a minute. Usage: node tools/walk-sail/cross.mjs <folder> [--phone] [--quick 12] [--there (not back)]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { aboard, blind, browsed, facts, lets, shot, steers, until } from './see.mjs';

const args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n, d) => (args.includes(`--${n}`) ? Number(args.splice(args.indexOf(`--${n}`), 2)[1]) : d);
const phone = flag('phone'), there = flag('there'), quick = taken('quick', 12), [folder] = args;
mkdirSync(folder, { recursive: true });
const b = await browsed(), page = await b.opens({ phone, share: phone ? 0.6 : 0.5 });
const says = async (what) => {
  await shot(page, join(folder, `${what}.png`));
  console.log(what, JSON.stringify(await facts(page)), JSON.stringify(await page.evaluate(() => ({ hitch: Math.round(window.worst?.ms ?? 0), hint: document.getElementById('hint').classList.contains('on') ? document.getElementById('hint').textContent : '' }))));
};
const hurries = (q) => page.evaluate((q) => {
  const w = window.walk.voyage.worker;
  window.posts ??= w.postMessage.bind(w);
  w.postMessage = (m, t) => window.posts(m.seconds === undefined ? m : { ...m, seconds: Math.min(0.55, m.seconds * q) }, t);
}, q), looks = (yaw, pitch = 0) => page.evaluate(([y, p]) => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw + y, pitch: p }), [yaw, pitch]);
await page.evaluate(() => {
  let last = performance.now();
  window.worst = { ms: 0 };
  new PerformanceObserver((l) => l.getEntries().forEach((e) => e.duration > window.worst.ms && (window.worst = { ms: e.duration }))).observe({ entryTypes: ['longtask'] });
});
const sails = async (to) => {
  await steers(page, to);
  await hurries(quick);
  await blind(page);
}, slows = async () => {
  await hurries(1);
  await blind(page, false);
  await page.waitForTimeout(700);
};
const far = ([m, more]) => {
  const { voyage: v } = window.walk, h = v.crossing.home.dockHead, d = Math.hypot(v.row[0] - h[0], v.row[2] - h[1]);
  return more ? d > m : d < m;
};
const comes = (m, more = false) => until(page, far, [m, more], 25000);
await page.evaluate(() => {
  const { voyage: v, body, state } = window.walk, a = v.pose.at;
  body.set(a[0] + 0.4, undefined, a[2] - 3.4);
  state.yaw = Math.atan2(a[0] - body.at[0], a[2] - body.at[2]);
});
await page.waitForTimeout(600);
await says('1-the-raft');
await page.evaluate(() => window.walk.state.keys.add('KeyW'));
console.log('waded aboard:', await until(page, () => window.walk.voyage.on === 'raft', null, 8000));
await page.evaluate(() => window.walk.state.keys.clear());
await page.waitForTimeout(900);
await aboard(page);
await sails('home');
await comes(560);
await slows();
await says('2-off-the-cay');
await sails('home');
await comes(300);
await slows();
await says('3-half-way');
await sails('home');
await comes(90);
await slows();
await says('4-the-village');
await sails('home');
await comes(16);
await slows();
await page.waitForTimeout(3000);
await lets(page);
await page.evaluate(() => {
  const { voyage: v } = window.walk;
  if (v.works) v.uses();
});
await says('5-alongside');
const ashore = async (key) => {
  for (let i = 0; i < 40; i++) {
    const on = await page.evaluate((key) => {
      const { voyage: v, state } = window.walk;
      if (!v.on) return true;
      const p = v.places[key], to = key === 'home-village' ? p.frame.here(...v.crossing.home.dockHead) : [161, 186], at = v.feet();
      state.yaw = Math.atan2(to[0] - at[0], to[1] - at[2]);
      state.keys.add('KeyW');
      return false;
    }, key);
    if (on) break;
    await page.waitForTimeout(250);
  }
  await page.evaluate(() => window.walk.state.keys.clear());
  await page.waitForTimeout(900);
  return page.evaluate(() => window.walk.voyage.on);
};
console.log('ashore at home:', (await ashore('home-village')) === null, JSON.stringify(await page.evaluate(() => ({ key: window.walk.key, at: window.walk.body.at.map((v) => Math.round(v)), people: window.walk.life?.all.length ?? 0, room: window.walk.together.wants?.slice(0, 1) }))));
await page.evaluate(() => {
  const { state, body, drawn } = window.walk, l = drawn.town.facts.look;
  state.yaw = Math.atan2(l[0] - body.at[0], l[2] - body.at[2]);
  state.pitch = 0;
});
await page.waitForTimeout(500);
await says('6-on-the-dock');
if (!there) {
  await hurries(6);
  console.log('the wind turned:', await until(page, () => window.walk.voyage.row[31] < 0.3, null, 40000), await until(page, () => window.walk.voyage.row[31] > 0.99, null, 40000));
  await slows();
  await says('7-the-wind-has-turned');
  await aboard(page);
  await sails('cay');
  console.log('left the dock:', await comes(60, true));
  await comes(340, true);
  await slows();
  await says('8-back-half-way');
  await sails('cay');
  await until(page, () => {
    const { voyage: v } = window.walk, c = v.crossing.told;
    return Math.hypot(v.row[0] - c[10], v.row[2] - c[11]) < 14;
  });
  await slows();
  await page.waitForTimeout(2500);
  await lets(page);
  await page.evaluate(() => window.walk.voyage.works && window.walk.voyage.uses());
  await says('9-the-cay-again');
  console.log('ashore on the cay:', (await ashore('the-cay')) === null, await page.evaluate(() => window.walk.key));
}
for (const e of new Set(b.said)) console.log('trouble', e.slice(0, 400));
await b.close();
