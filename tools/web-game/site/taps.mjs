// The tap that gives a friend in the water a hand, as thumbs really tap: quick and slow, on each part of a phone's picture, slipping a little, and with the other thumb down. Two browsers over the room server with a line 150 to 200 ms late; the helper is on a phone and stands on the raft, or rows her with the mast gone. A tap is good when the hand goes out within a second and the friend is out of the water within five more. A minute each. Usage: node tools/web-game/site/taps.mjs stands|rows
import { helm } from '../../walk-sail/see.mjs';
import { browsed, goes, until } from './browsers.mjs';

const wait = (ms) => new Promise((r) => setTimeout(r, ms)), rowing = process.argv[2] === 'rows', Cases = [['quick, upper left', 100, 300, 40], ['quick, upper right', 290, 300, 40], ['quick, lower left', 100, 560, 40], ['quick, lower right', 290, 560, 40], ['a third of a second, upper right', 290, 300, 300], ['a third of a second, lower left', 100, 560, 300], ['half a second, upper left', 100, 300, 500], ['slips 14 dots', 290, 300, 90, 14], ['left, the other thumb down', 110, 520, 60, 0, 1], ['right, the other thumb down', 290, 520, 60, 0, 1]];
const b = await browsed({ server: { late: 75, more: 25 } }), ann = await b.opens('', { name: 'ann', size: [480, 300], share: 0.3 });
await goes(ann);
await until(ann, () => window.walk.voyage?.pose);
await ann.evaluate(([h, off]) => {
  const { voyage: v, state } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = off / Math.hypot(told[10] - hx, told[11] - hz), by = new Function(`return (${h})`)();
  v.morning.stood_();
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  v.morning.up = true;
  v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
  v.climb = null;
  if (!v.works) v.uses();
  v.worker.postMessage({ castOff: true, puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
  window.steering = setInterval(() => by('home'), 50);
}, [helm.toString(), rowing ? 150 : 520]);
const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.3 });
await goes(ben, 'Ben');
await until(ann, () => window.walk.voyage.mates().length === 1);
if (rowing) await until(ben, () => window.walk.voyage.morning.mastless, null, 45000);
await ann.evaluate(() => {
  const { voyage: v } = window.walk;
  clearInterval(window.steering);
  v.keys.clear();
  if (v.works) v.stops();
});
const cdp = await ben.context().newCDPSession(ben), touch = (type, ...touchPoints) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints });
let good = 0;
for (const [what, x, y, holds, slips = 0, other = 0] of Cases) {
  await ben.evaluate((rows) => {
    const { voyage: v } = window.walk;
    if (v.on !== 'raft') v.boards(v.pose.out([0, 0.02, -0.3]), [0, 0.02, -0.3]);
    Object.assign(v, { climb: null, pulls: 0 });
    if (v.works) v.stops();
    if (rows && !v.morning.rows) v.morning.takes();
  }, rowing);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    if (v.on !== 'raft') v.boards(v.pose.out([0, 0.02, 0.3]), [0, 0.02, 0.3]);
    v.climb = null;
    v.falls(-1, 0);
  });
  const sees = await until(ben, () => window.walk.voyage.calling(), null, 5000), first = other ? [{ x: 80, y: 660, id: 1 }] : [], tap = { x, y, id: 2 };
  await wait(300);
  if (other) await touch('touchStart', { ...first[0], y: 700 }), await touch('touchMove', ...first), await wait(200);
  await touch('touchStart', ...first, tap);
  if (slips) await touch('touchMove', ...first, { ...tap, x: x + slips });
  await wait(holds);
  await touch('touchEnd', ...(other ? [tap] : []));
  const hand = await until(ben, () => window.walk.voyage.pulls, null, 1000), out = hand && await until(ann, () => window.walk.voyage.on !== 'sea', null, 5000), how = await ann.evaluate(() => window.walk.voyage.on ?? 'on her feet');
  if (other) await touch('touchEnd');
  good += out ? 1 : 0;
  console.log(`${out ? 'yes' : 'NO '} ${what}: ${sees ? '' : 'never called for, '}${hand ? 'a hand goes out' : 'no hand'}, she is ${how === 'raft' ? 'aboard' : how}`);
}
console.log(`${rowing ? 'rowing' : 'standing'}: ${good} of ${Cases.length}`, b.said.slice(0, 3));
await b.close();
process.exit(good === Cases.length ? 0 : 1);
