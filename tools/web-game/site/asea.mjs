// What the tries of the towns beyond home share (try-caps.mjs, try-mountain.mjs): a hand at the oar that keeps her on her way, two browsers put on one raft, the raft set some way along towards a town, a body stood somewhere, and a tap on whatever sign is shown.
import { goes, passes, Patience, tapsWhere, until } from './browsers.mjs';

export function helm(to) {
  const { voyage: v } = window.walk, { row: d, keys } = v ?? {};
  if (!d || (!v.mine.oar && !v.mine.sheet)) return;
  const around = (a) => Math.atan2(Math.sin(a), Math.cos(a)), q = d.subarray(3, 7), going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1])), off = (around(Math.atan2(to[0] - d[0], to[1] - d[2]) - going) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45)), { oar, sheet } = v.mine;
  for (const [k, on] of [['KeyD', oar && wants - d[16] > 3], ['KeyA', oar && wants - d[16] < -3], ['KeyW', sheet && d[29] - d[17] > 4], ['KeyS', sheet && d[29] - d[17] < -4]]) on ? keys.add(k) : keys.delete(k);
}

export const wait = (ms) => new Promise((r) => setTimeout(r, ms));

export const quiet = (p) => p.evaluate(() => {
  const { voyage: v, state } = window.walk;
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  if (v.morning) {
    v.morning.up = true;
    v.morning.stood_();
    v.morning.done = true;
  }
  v.worker.postMessage({ noSquall: true });
}), aboard = async (p, x) => await until(p, () => window.walk.voyage?.pose) && p.evaluate((x) => {
  const { voyage: v } = window.walk;
  v.boards(v.pose.out([x, 0.02, -0.9]), [x, 0.02, -0.9]);
  v.climb = null;
}, x), steers = (p, share, key = 'cap-landing') => p.evaluate(([h, share, key]) => {
  const { voyage: v } = window.walk, from = v.crossing.home.dockHead, to = v.headOf(key), at = from.map((f, i) => f + (to[i] - f) * share);
  if (!v.works) v.uses(true);
  v.casts();
  v.worker.postMessage({ leg: 1, castOff: true, puts: [...at, (Math.atan2(to[0] - from[0], to[1] - from[1]) * 180) / Math.PI] });
  const by = new Function(`return (${h})`)();
  clearInterval(window.steering);
  window.steering = setInterval(() => by(to), 50);
}, [helm.toString(), share, key]), lets = (p) => p.evaluate(() => (clearInterval(window.steering), window.walk.voyage.keys.clear(), window.walk.voyage.stops())), stands = (p, x, z, tx, tz) => p.evaluate(([x, z, tx, tz]) => {
  const { voyage: v, state, body } = window.walk;
  v.stops();
  body.set(x, undefined, z);
  if (v.on) {
    v.leaves([...body.at]);
    v.moors();
  }
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch: 0.02, climb: null, wakes: null, rises: null });
}, [x, z, tx, tz]), taps = async (p, patience = Patience) => {
  await until(p, () => window.walk.voyage.thing?.signAt, null, patience);
  await passes(p, 0.3);
  if (p.phone) return tapsWhere(p, () => window.walk.voyage.thing?.signAt);
  await p.mouse.click(...await p.evaluate(() => window.walk.voyage.thing?.signAt ?? [10, 10]));
};

export async function pair(b) {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true });
  ben.phone = true;
  await goes(ben, 'Ben');
  await Promise.all([ann, ben].map(quiet));
  await aboard(ann, 0.3);
  await until(ben, () => window.walk.voyage.touched || window.walk.voyage.fleet.size);
  await aboard(ben, -0.4);
  await until(ann, () => window.walk.voyage.mates().length === 1);
  return [ann, ben];
}

export async function there(ann, ben) {
  await until(ann, () => window.walk.key === 'home-village');
  await until(ben, () => window.walk.key === 'home-village');
}
