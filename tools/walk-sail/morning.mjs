// Plays the first ten minutes by script, a real mouse for the hands, set down at each place rather than walked there (strangers walk it), and photographs each part. Usage: node tools/walk-sail/morning.mjs <folder> [--phone] [--was (without the mends)] [--from beach|sea|dock (begins there)] [--quick 12 (times as fast at sea)] [--beach (ends when she is whole)]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { helm, opened } from './see.mjs';

const args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`), taken = (n, d) => (flag(n) ? args[args.indexOf(`--${n}`) + 1] : d), folder = args[0], from = taken('from', 'waking'), quick = Number(taken('quick', 12)), phone = flag('phone');
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened({ phone, share: phone ? 0.8 : 0.6, hash: `debug,watched${flag('was') ? ',was' : ''}` });
await page.addStyleTag({ content: '#debug{display:none!important}' });
const shot = async (name) => {
  await page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 });
  console.log(name, await page.evaluate(() => {
    const { morning: m, me, state, here } = window.sailing;
    return JSON.stringify({ t: Math.round(m.gone), on: me.on, holds: me.holds, logs: m.beach.raft.LogsPlaced, held: m.beach.held, looked: m.beach.looked, broke: m.broke, speed: Math.round(Math.hypot(state.said[7], state.said[9]) * 10) / 10, tri: Math.round(here.drawn.counted.triangles), draws: here.drawn.counted.draws, ms: Math.round(state.ms) });
  }));
}, wait = (ms) => page.waitForTimeout(ms), walkTo = (x, z, near) => page.evaluate(async ([x, z, near]) => {
  const { me, here } = window.sailing, [a, , b] = here.body.at, far = Math.hypot(x - a, z - b), u = Math.max(0, 1 - near / far);
  here.body.set(a + (x - a) * u, undefined, b + (z - b) * u);
  me.high = here.body.at[1];
  for (let i = 0; i < 3; i++) await new Promise((r) => requestAnimationFrame(r));
}, [x, z, near]), looks = (i) => page.evaluate((i) => {
  const { me, morning: m, here } = window.sailing, p = i < 0 ? [160, 0.1, 194.4] : m.lineOf(i)[2], [x, y, z] = here.body.at, d = [p[0] - x, p[1] - y - 1.6, p[2] - z];
  Object.assign(me, { yaw: Math.atan2(d[0], d[2]), pitch: Math.atan2(d[1], Math.hypot(d[0], d[2])) });
}, i);
if (said.length) console.log(said.join('\n').slice(0, 3000));
await shot('0-start');
await page.click('#go');
await wait(900);
if (from === 'waking') {
  await shot('1-waking');
  await page.keyboard.press('w', { delay: 300 });
  await wait(1200);
  await shot('2-rising');
}
await page.keyboard.press('w', { delay: 300 });
await wait(3600);
if (from === 'waking') await shot('3-up');
if (from !== 'sea' && from !== 'dock') {
  const parts = await page.evaluate(() => window.sailing.morning.beach.things.map((x) => [x.at.x, x.at.z]));
  for (const [i, [x, z]] of parts.entries()) {
    await walkTo(x, z, 1.7);
    await looks(i);
    await wait(500);
    await shot(`4-part-${i}`);
    await page.mouse.move(...(phone ? [195, 422] : [640, 360]));
    await page.mouse.down();
    await wait(300);
    await walkTo(160, 191.4, 0.1);
    await looks(-1);
    await wait(400);
    await shot(`5-to-the-frame-${i}`);
    await page.mouse.up();
    await wait(i === 2 ? 500 : 700);
    await shot(`6-let-go-${i}`);
  }
  await wait(1600);
  await shot('7-whole');
  if (flag('beach')) {
    if (said.length) console.log(said.join('\n').slice(0, 3000));
    await close();
    process.exit(0);
  }
}
await page.evaluate(() => {
  const { morning: m, me } = window.sailing;
  if (!m.whole) Object.assign(m, { whole: true });
  Object.assign(me, { on: 'raft', local: [0.3, 0.02, -1.0], raftYaw: null });
});
await wait(900);
await shot('8-aboard');
await page.evaluate(() => window.sailing.takes());
await wait(700);
await shot('9-holds');
if (from === 'dock') await page.evaluate(() => {
  const { crossing: { home }, worker } = window.sailing, [ax, az] = home.seaWay;
  worker.postMessage({ puts: [home.dockHead[0] + ax * 3.2 - az * 2, home.dockHead[1] + az * 3.2 + ax * 2, (Math.atan2(-az, ax) * 180) / Math.PI] });
});
else await page.evaluate(([f, q, sea]) => {
  const steers = new Function(`return (${f})`)(), { worker, state, crossing: { home, told } } = window.sailing, post = worker.postMessage.bind(worker);
  if (sea) post({ puts: [home.dockHead[0] + (told[10] - home.dockHead[0]) * 0.24, home.dockHead[1] + (told[11] - home.dockHead[1]) * 0.24, told[12]] });
  worker.postMessage = (m, t) => post(m.seconds === undefined ? m : { ...m, seconds: Math.min(0.29, m.seconds * (window.quick ?? q)) }, t);
  setInterval(steers, 60);
}, [helm.toString(), quick, from === 'sea']);
if (from !== 'dock') {
  if (from !== 'sea') {
    await page.waitForFunction(() => window.sailing.state.said[7] ** 2 + window.sailing.state.said[9] ** 2 > 2, null, { timeout: 60000 });
    await shot('10-sailing');
  }
  const until = (s) => page.waitForFunction((s) => window.sailing.state.trip?.[0] && window.sailing.state.trip[1] >= s, s, { timeout: 200000, polling: 20 });
  await until(-9);
  await page.evaluate(() => (window.quick = 1));
  for (const [s, aside] of [[-5, Math.PI], [-2, 2.6], [1.2, 0.3], [4, 0.4]]) {
    await until(s);
    await page.evaluate((a) => {
      const { me, state } = window.sailing;
      Object.assign(me, { yaw: state.pose.yaw + a, pitch: a < 1 ? 0.12 : 0 });
    }, aside);
    await wait(250);
    await shot(`11-squall${s}`);
  }
  await page.waitForFunction(() => window.sailing.morning.broke !== null, null, { timeout: 30000 }).catch(() => console.log('the mast held'));
  await wait(1200);
  await page.evaluate(() => Object.assign(window.sailing.me, { pitch: -0.45, yaw: window.sailing.state.pose.yaw }));
  await wait(300);
  await shot('12-no-mast');
  await page.evaluate(() => window.sailing.takes());
  await wait(500);
  await shot('13-oars');
  await page.evaluate(() => {
    window.quick = 6;
    const { me, keys, state, crossing: { home } } = window.sailing;
    setInterval(() => {
      if (!me.rows) return;
      const d = state.said, q = d.subarray(3, 7), fx = 2 * (q[0] * q[2] + q[1] * q[3]), fz = 1 - 2 * (q[0] ** 2 + q[1] ** 2), to = Math.atan2(home.dockHead[0] - d[0], home.dockHead[1] - d[2]), off = Math.atan2(Math.sin(to - Math.atan2(fx, fz)), Math.cos(to - Math.atan2(fx, fz)));
      keys.add('KeyW');
      off > 0.12 ? keys.add('KeyD') : keys.delete('KeyD');
      off < -0.12 ? keys.add('KeyA') : keys.delete('KeyA');
    }, 60);
  });
  await page.waitForFunction(() => Math.hypot(window.sailing.state.said[0] - window.sailing.crossing.home.dockHead[0], window.sailing.state.said[2] - window.sailing.crossing.home.dockHead[1]) < 6, null, { timeout: 120000 }).catch(() => console.log('never rowed there'));
  await shot('14-rowed');
}
await page.evaluate(() => {
  const { me, keys, home, crossing } = window.sailing, [x, z] = home.frame.here(...crossing.home.dockHead);
  keys.clear();
  window.sailing.takes = () => {};
  Object.assign(me, { on: 'home', holds: false, rows: false, sits: 0, climb: null });
  home.body.set(x - 0.5, 2.4, z);
  Object.assign(me, { high: home.body.at[1], yaw: -Math.PI / 2, pitch: 0, raftYaw: null });
});
await wait(1500);
await shot('15-dock');
await page.evaluate(() => {
  const { me, morning: m, home } = window.sailing, near = home.life?.all.filter((v) => v.last).sort((a, b) => Math.hypot(a.last[0] - home.body.at[0], a.last[2] - home.body.at[2]) - Math.hypot(b.last[0] - home.body.at[0], b.last[2] - home.body.at[2]))[0];
  if (near) me.yaw = Math.atan2(near.last[0] - home.body.at[0], near.last[2] - home.body.at[2]);
  window.told = JSON.stringify([m.greets, m.greeter.rule.Holds, m.greeter.rule.Met, near && [near.n, near.kind, near.child, near.last, near.p.a], home.body.at, me.on]);
});
await wait(1200);
await shot('16-somebody');
console.log(await page.evaluate(() => window.told));
const hand = await page.evaluate(() => window.sailing.morning.handAt);
console.log('the hand at', hand);
if (hand) {
  await page.mouse.move(hand[0], hand[1]);
  await page.mouse.down();
  await wait(500);
  await page.mouse.up();
  await wait(2500);
  await shot('17-met');
  await wait(10500);
  await shot('18-strip');
}
if (said.length) console.log(said.join('\n').slice(0, 3000));
await close();
