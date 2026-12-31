// Somebody whose page is still an older version of the game meets somebody on this one, by the same link and on the real room server, as on the evening of a new version: neither hangs or complains, they are on one raft and come home on it with either of them at the oar, the raft stays at the dock, and the new page says plainly how to come together; opened again, the old one is the new one, where it was. Usage: node tools/web-game/site/try-pages.mjs <folder> --old <a made site of the older version>
import { mkdirSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { aboard, quiet, lets, stands, steers, there, wait } from './asea.mjs';
import { browsed, facts, goes, shot, until } from './browsers.mjs';
import { served } from './serve.mjs';

const args = process.argv.slice(2), [folder] = args, b = await browsed({ server: { late: 75, more: 25 } }), old = await served(resolve(args[args.indexOf('--old') + 1]), 0, undefined, b.port, b.road.port), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} older: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const alive = async (p) => {
  const now = () => p.evaluate(() => window.walk.voyage.clock), was = await now();
  await wait(1200);
  return (await now()) - was > 0.4;
}, sees = (p) => until(p, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said?.own), null, 9000);

async function sails(by, other, from) {
  await by.evaluate(() => window.walk.voyage.works || window.walk.voyage.uses(true));
  await until(other, () => window.walk.voyage.crew.captain && window.walk.voyage.crew.captain !== window.walk.voyage.me, null, 9000);
  await steers(by, from);
}

try {
  const ann = await b.opens('about:blank', { name: 'old', size: [640, 400] });
  await ann.goto(old.at);
  await goes(ann);
  const code = new URL(ann.url()).pathname.slice(1), ben = await b.opens(code, { name: 'new', phone: true });
  ben.phone = true;
  await goes(ben, 'Ben');
  holds('the new page says how to come together', await until(ben, () => document.getElementById('news').classList.contains('on') && /older version/.test(document.getElementById('news').textContent), null, 15000), await ben.evaluate(() => document.getElementById('news').textContent));
  await shot(ben, join(folder, 'older-says.png'));
  await Promise.all([ann, ben].map(quiet));
  await aboard(ann, 0.3);
  await until(ben, () => window.walk.voyage.touched || window.walk.voyage.fleet.size, null, 8000);
  await aboard(ben, -0.4);
  holds('they are on one raft', await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000) && await until(ben, () => window.walk.voyage.mates().length === 1, null, 8000));
  await sails(ann, ben, 0.02);
  await there(ann, ben);
  holds('the old page sails, both come home', (await facts(ann)).key === 'home-village' && (await facts(ben)).key === 'home-village', JSON.stringify([await facts(ann), await facts(ben)].map((f) => [f.key, f.raft, f.mates])));
  await lets(ann);
  await sails(ben, ann, 0.01);
  await wait(2500);
  holds('the new page sails, and both are still on one raft', await until(ann, () => window.walk.voyage.mates().length === 1 && window.walk.voyage.crew.captain !== window.walk.voyage.me, null, 6000));
  await lets(ben);
  await ben.evaluate(() => {
    const { voyage: v } = window.walk, { dockHead: h, seaWay: s } = v.crossing.home;
    v.worker.postMessage({ castOff: true, puts: [h[0] + s[0] * 3.4, h[1] + s[1] * 3.4, 81] });
  });
  await wait(1500);
  const [x, z] = await ann.evaluate(() => window.walk.voyage.frame.here(...window.walk.voyage.crossing.home.dockHead));
  await stands(ann, x - 1, z, x - 9, z - 1);
  await wait(6000);
  holds('the one with the old page steps off, and the raft stays', await ben.evaluate(() => window.walk.voyage.tied && window.walk.voyage.dockFar < 9), JSON.stringify(await ben.evaluate(() => [window.walk.voyage.tied, Math.round(window.walk.voyage.dockFar)])));
  await stands(ben, x - 3, z, x - 9, z - 1);
  holds('ashore they see each other', (await Promise.all([ann, ben].map(sees))).every(Boolean));
  await shot(ben, join(folder, 'older-ashore.png'));
  await ann.evaluate(() => window.walk.voyage.minds?.hand && window.walk.voyage.minds.begins('niloth'));
  await wait(1500);
  holds('neither page hangs', (await Promise.all([ann, ben].map(alive))).every(Boolean));
  await ann.goto(b.at + code);
  await goes(ann);
  holds('opened again it is the new page, beside the friend', await until(ann, () => window.walk.key === 'home-village', null, 20000) && await sees(ann), JSON.stringify((await facts(ann)).at));
  holds('and nothing more is said of pages', await until(ben, () => document.getElementById('page-line').textContent === '', null, 12000), await ben.evaluate(() => document.getElementById('page-line').textContent));
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
await b.close();
old.close();
process.exit(wrong.length ? 1 : 0);
