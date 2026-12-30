// A friend in the water is got out by whoever presses for it, ten times in a row in the play-through's own sea: two browsers and the room server with the line 150 to 200 ms late there and back, one on a computer and one on a phone, the raft drifting or under sail in a swell, the friend off each side, each end and a corner, and the helper on the near side, on the far side or at the oar. The press is a real tap or click on the picture; nothing holds the friend in place, who floats, or swims for her in the last try. Usage: node tools/web-game/site/pulls.mjs <folder> [--only 3,4]
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], only = args.includes('--only') ? args[args.indexOf('--only') + 1].split(',').map(Number) : null, wait = (ms) => new Promise((r) => setTimeout(r, ms));
const Tries = [
  ['starboard, the helper beside', [1.9, 0], [0.8, 0], 'ben', false],
  ['port, the helper on the far side', [-2, 0.3], [0.8, 0.2], 'ben', false],
  ['astern, the helper at the bow', [0.2, -2.9], [0.3, 1], 'ben', false],
  ['ahead, the helper at the stern', [-0.3, 2.9], [-0.4, -1.4], 'ben', false],
  ['the port quarter, the helper forward', [-1.9, -2.4], [0.7, 0.9], 'ann', false],
  ['starboard under sail, the helper beside', [1.9, 0.6], [0.8, 0], 'ann', true],
  ['port under sail, the helper on the far side', [-1.9, 0.8], [0.8, 0], 'ben', true],
  ['astern under sail, the helper amidships', [0, -2.6], [0.5, 0.2], 'ben', true],
  ['starboard under sail, the helper has the oar', [2, 0.8], null, 'ben', true],
  ['8 m ahead and swimming, the helper at the stern', [1.5, 10], [0.4, -1.2], 'ann', false],
];
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 75, more: 25 } }), ann = await b.opens('', { name: 'ann', size: [480, 300], share: 0.3 });
await goes(ann);
await ann.evaluate(() => {
  const { voyage: v, state } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = 520 / Math.hypot(told[10] - hx, told[11] - hz);
  v.morning.stood_();
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  v.morning.up = true;
  v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
  v.climb = null;
  v.uses();
  v.worker.postMessage({ castOff: true, puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
});
const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.3 }), pages = { ann, ben }, rows = [];
await goes(ben, 'Ben');
await until(ann, () => window.walk.voyage.mates().length === 1);
const hands = (p, on) => p.evaluate((on) => {
  const { voyage: v } = window.walk;
  if (v.works !== on) v.works ? v.stops() : v.uses(true);
}, on);
for (const [n, [what, off, stands, helper, sails]] of Tries.entries()) {
  if (only && !only.includes(n + 1)) continue;
  const h = pages[helper], s = helper === 'ann' ? ben : ann;
  for (const p of [s, h]) await p.evaluate(() => {
    const { voyage: v } = window.walk;
    clearInterval(window.swimming);
    v.keys.clear();
    if (v.on !== 'raft') v.boards(v.pose.out([0, 0.02, -0.3]), [0, 0.02, -0.3]);
    Object.assign(v, { climb: null, works: false, how: 0, holdsOut: 0, pulls: 0 });
  });
  await hands(h, false);
  if (sails) await hands(h, true);
  await wait(sails ? 2600 : 900);
  if (stands) await h.evaluate(([x, z]) => {
    const { voyage: v, state } = window.walk;
    v.stops();
    v.local = [x, 0.02, z];
    state.yaw = v.pose.yaw + 0.3;
    state.pitch = -0.1;
  }, stands);
  await s.evaluate(([x, z]) => {
    const { voyage: v } = window.walk, l = Math.hypot(x, z);
    v.falls(x / l, z / l);
    const [a, , c] = v.pose.out([x, 0, z]);
    v.sea = v.frame.world(a, c);
    v.climb = null;
    if (l > 3.5) {
      v.keys.add('KeyW');
      window.swimming = setInterval(() => {
        const at = v.feet();
        window.walk.state.yaw = Math.atan2(v.pose.at[0] - at[0], v.pose.at[2] - at[2]);
      }, 60);
    }
  }, off);
  const sees = await until(h, () => window.walk.voyage.swimmers().length > 0, null, 5000), from = Date.now();
  await wait(250);
  if (n === 1 || n === 8) await shot(h, join(folder, `${n + 1}-before-${h.name}.png`));
  const { width, height } = h.viewportSize(), presses = () => (h === ben ? h.touchscreen.tap(width * 0.5, height * 0.45) : h.mouse.click(width * 0.5, height * 0.45));
  await presses();
  const told = h.evaluate(() => {
    const { voyage: v } = window.walk;
    return { gap: v.swimmers().map((f) => v.pose.in(f.at).map((q) => q.toFixed(1)).join()), at: v.local.map((x) => x.toFixed(1)).join(), pulls: v.pulls, holdsOut: v.holdsOut > v.clock, speed: Math.hypot(v.row[7], v.row[9]).toFixed(1) };
  });
  if (n === 1 || n === 8) wait(350).then(() => shot(h, join(folder, `${n + 1}-during-${h.name}.png`)));
  const out = await until(s, () => window.walk.voyage.on === 'raft', null, 5000);
  rows.push(`${out ? 'yes' : 'NO '} ${n + 1}. ${what}${out ? ` (${((Date.now() - from) / 1000).toFixed(1)} s)` : ''} ${sees ? '' : 'never seen '}${JSON.stringify(await told)}`);
  console.log(rows.at(-1));
  if (!out) console.log('    ', await s.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.frame.here(...v.sea);
    return JSON.stringify({ own: v.pose.in([x, 0, z]).map((q) => +q.toFixed(1)), others: [...v.others.values()].map(({ said: m, at }) => [m.on, m.raft, m.at, m.pulls === v.me, +(performance.now() / 1000 - at).toFixed(1)]), touched: v.touched, raft: v.raft, key: v.key, captain: v.crew.captain === v.me });
  }));
  if (!out) console.log('     helper', await h.evaluate(() => {
    const { voyage: v } = window.walk;
    return JSON.stringify({ on: v.on, raft: v.raft, captain: v.crew.captain === v.me, term: v.crew.term, others: [...v.others.values()].map(({ said: m }) => [m.on, m.raft, !!m.her, m.term]) });
  }));
  await wait(400);
}
const good = rows.filter((r) => r.startsWith('yes')).length;
console.log(`${good} of ${rows.length}`, b.said.slice(0, 4));
writeFileSync(join(folder, 'pulls.txt'), `${rows.join('\n')}\n${good} of ${rows.length}\n`);
await b.close();
process.exit(good === rows.length ? 0 : 1);
