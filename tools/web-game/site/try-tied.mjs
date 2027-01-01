// Whether a raft stays at the dock when whoever sailed her steps ashore and a friend is still aboard, played by two unseen browsers on the real room server with a late line: she is laid beside home's dock, the one with the oar steps off, and ten of the pages' own seconds after she must still lie there tied for both; again and again, each of the two leaving in turn. Usage: node tools/web-game/site/try-tied.mjs [--times 4] [--late <ms> (250)] [--site <a made site kept aside, in place of out/>]
import { aboard, lets, pair, stands } from './asea.mjs';
import { browsed, passes, until } from './browsers.mjs';

const args = process.argv.slice(2), said = (k, or) => (args.includes(k) ? args[args.indexOf(k) + 1] : or), times = Number(said('--times', 4)), b = await browsed({ folder: said('--site'), server: { late: Number(said('--late', 250)), more: 60 } }), [ann, ben] = await pair(b), rows = [];

const lies = (p) => p.evaluate(() => {
  const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
  return { tied: v.tied, far: Math.round(Math.hypot(v.row[0] - x, v.row[2] - z) * 10) / 10, captain: v.crew.captain === v.me };
});

async function once(leaves, stays) {
  await aboard(leaves, 0.3);
  await aboard(stays, -0.4);
  await until(leaves, () => window.walk.voyage.mates().length === 1);
  await leaves.evaluate(() => {
    const { voyage: v } = window.walk;
    if (!v.works) v.uses(true);
    v.casts();
  });
  await until(leaves, () => window.walk.voyage.crew.captain === window.walk.voyage.me);
  await until(stays, () => window.walk.voyage.crew.captain && window.walk.voyage.crew.captain !== window.walk.voyage.me);
  await leaves.evaluate(() => {
    const { voyage: v } = window.walk, { dockHead: h, seaWay: s } = v.crossing.home;
    v.worker.postMessage({ castOff: true, puts: [h[0] + s[0] * 3.4, h[1] + s[1] * 3.4, 81] });
  });
  await Promise.all([leaves, stays].map((p) => until(p, () => window.walk.voyage.dockFar < 8)));
  await Promise.all([leaves, stays].map((p) => passes(p, 1.2)));
  await lets(leaves);
  const [x, z] = await leaves.evaluate(() => window.walk.voyage.frame.here(...window.walk.voyage.crossing.home.dockHead));
  await stands(leaves, x - 1, z, x - 9, z - 1);
  await Promise.all([leaves, stays].map((p) => passes(p, 10)));
  const [mine, theirs] = await Promise.all([lies(leaves), lies(stays)]), fine = mine.tied && theirs.tied && mine.far < 8 && theirs.far < 8;
  rows.push(fine);
  console.log(`${fine ? 'yes' : 'NO '} ${rows.length}: ${leaves.name} stepped off; for them ${JSON.stringify(mine)}, for the friend aboard ${JSON.stringify(theirs)}`);
}

await until(ann, () => window.walk.voyage.dockFar !== undefined);
await ann.evaluate(() => {
  const { voyage: v } = window.walk, { dockHead: h, seaWay: s } = v.crossing.home;
  if (!v.works) v.uses(true);
  v.worker.postMessage({ leg: 1, castOff: true, puts: [h[0] + s[0] * 9, h[1] + s[1] * 9, 81] });
});
for (const p of [ann, ben]) await until(p, () => window.walk.key === 'home-village');
for (let i = 0; i < times; i++) await once(...(i % 2 ? [ben, ann] : [ann, ben]));
console.log(`${rows.filter(Boolean).length} of ${rows.length} times she stayed${b.said.length ? `; a page complained: ${b.said.slice(0, 3).join(' | ')}` : ''}`);
await b.close();
process.exit(rows.every(Boolean) && !b.said.length ? 0 : 1);
