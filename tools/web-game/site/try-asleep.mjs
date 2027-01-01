// Two sail on one raft and the page of the one at the oar stands still for some seconds, as when a phone is locked or a call comes; the friend sails her on by themselves, sixty metres. Awake again, the first must be on that same raft, where the friend has brought her, and at the oar as before, not on another of the same name; three times, and once the other way round. Usage: node tools/web-game/site/try-asleep.mjs [--times 4] [--site <a made site kept aside, in place of out/>]
import { pair, steers, wait } from './asea.mjs';
import { browsed, until } from './browsers.mjs';

const args = process.argv.slice(2), said = (k, or) => (args.includes(k) ? args[args.indexOf(k) + 1] : or), b = await browsed({ folder: said('--site'), server: { late: 75, more: 25 } }), both = await pair(b), rows = [], is = (p) => p.evaluate(() => {
  const { voyage: v } = window.walk;
  return { works: v.works, raft: v.raft, on: v.on, mates: v.mates().length, at: [Math.round(v.row[0]), Math.round(v.row[2])] };
});

async function once(sleeps, wakes) {
  await wakes.evaluate(() => window.walk.voyage.works && window.walk.voyage.stops());
  await until(sleeps, () => window.walk.voyage.works || (window.walk.voyage.uses(true), false), null, 8000);
  await until(wakes, () => window.walk.voyage.crew.captain && window.walk.voyage.crew.captain !== window.walk.voyage.me, null, 8000);
  await wait(1500);
  const still = sleeps.evaluate(() => {
    for (const end = performance.now() + 6500; performance.now() < end; );
  });
  await until(wakes, () => window.walk.voyage.crew.captain === window.walk.voyage.me, null, 6400);
  const from = (await is(wakes)).at;
  await wakes.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.row[0] + 45, v.row[2] + 40, 90] });
  });
  await still;
  await until(sleeps, () => !window.walk.voyage.works, null, 1500);
  await until(sleeps, () => window.walk.voyage.works, null, 14000);
  await wait(1000);
  const [a, c] = await Promise.all([is(sleeps), is(wakes)]), fine = a.raft === c.raft && a.works && a.mates === 1 && c.mates === 1 && Math.hypot(a.at[0] - c.at[0], a.at[1] - c.at[1]) < 6 && Math.hypot(a.at[0] - from[0], a.at[1] - from[1]) > 35;
  rows.push(fine);
  console.log(`${fine ? 'yes' : 'NO '} ${rows.length}: ${sleeps.name} slept at the oar; awake ${JSON.stringify(a)}, the friend ${JSON.stringify(c)}`);
}

await both[0].evaluate(() => window.walk.voyage.uses(true));
await steers(both[0], 0.35);
await both[0].evaluate(() => clearInterval(window.steering));
await wait(2500);
for (let i = 0; i < Number(said('--times', 4)) && rows.every(Boolean); i++) await once(...(i === 2 ? [both[1], both[0]] : both));
console.log(`${rows.filter(Boolean).length} of ${rows.length}${b.said.length ? `; a page complained: ${b.said.slice(0, 3).join(' | ')}` : ''}`);
await b.close();
process.exit(rows.every(Boolean) && !b.said.length ? 0 : 1);
