// Six on one raft, played by unseen browsers on the real room server in the world everybody lands in: six step aboard one after another by the same touch a player has, none stands in another, and the seventh stays ashore and reads why; two who board for the last place at the same moment, and one gets it, the same on every screen; out of the water nobody climbs onto a full raft, and the first place that is free is taken; six sail and stay aboard, and one of them goes to the oar past the rest; whoever shut the page and comes back to a full raft is ashore and is told. Usage: node tools/web-game/site/try-six.mjs <folder for pictures>
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { quiet } from './asea.mjs';
import { browsed, forgets, goes, isKept, isTold, once, passes, shot, until } from './browsers.mjs';

const folder = process.argv[2], Names = ['Mia', 'Joe', 'Ann', 'Bob', 'Cat', 'Dan', 'Eve'], Full = 'The raft is full (6 people).', small = { size: [320, 200], share: 0.3 };
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 40, more: 15, worlds: mkdtempSync(join(tmpdir(), 'try-six-')), common: 16, limits: { fromOne: 16 } } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} six: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};

const comes = async (name) => {
  const p = await b.opens('', { name, ...(name === 'Eve' ? { phone: true, scale: 2 } : small) });
  await goes(p, name);
  await until(p, () => window.walk.voyage?.pose);
  await quiet(p);
  return p;
}, stands = (p, i) => p.evaluate((i) => {
  const { voyage: v, body, state } = window.walk, [x, , z] = v.pose.out([(i % 2 ? 1 : -1) * 1.75, 0, -1 + (i % 4) * 0.6]);
  body.set(x, undefined, z);
  Object.assign(state, { yaw: Math.atan2(v.pose.at[0] - x, v.pose.at[2] - z), pitch: -0.1 });
}, i), touches = (p) => p.evaluate(() => {
  window.walk.voyage.uses(true);
}), seen = (p) => p.evaluate(() => {
  const { voyage: v } = window.walk, all = [...v.mates().map(({ said: s }) => [s.me, s.at[0], s.at[2]]), ...(v.on === 'raft' ? [[v.me, v.local[0], v.local[2]]] : [])].sort((a, c) => a[0] - c[0]);
  return { me: v.me, on: v.on, raft: v.raft, crew: all.map((a) => a[0]), at: all.map((a) => a.slice(1)), told: [...window.told_] };
}), nearest = (at) => Math.min(...at.flatMap((a, i) => at.slice(i + 1).map((c) => Math.hypot(a[0] - c[0], a[1] - c[1])))), sees = (pages, n) => Promise.all(pages.map((p) => until(p, (n) => {
  const { voyage: v } = window.walk;
  return v.mates().length + (v.on === 'raft' ? 1 : 0) === n;
}, n))), all6 = (all) => all.every((s) => s.crew.length === 6 && `${s.crew}` === `${all[0].crew}`), look = (of) => () => Promise.all(of.map(seen));

const pages = [];
for (const two of [Names.slice(0, 1), Names.slice(1, 3), Names.slice(3, 5), Names.slice(5)]) pages.push(...await Promise.all(two.map(comes)));
const [mia, , , , , dan, eve] = pages, six = pages.slice(0, 6);
for (const [i, p] of six.entries()) {
  await stands(p, i);
  await passes(p, 0.3);
  await touches(p);
  await until(p, () => window.walk.voyage.on === 'raft');
  await passes(p, 0.5);
}
await once(look(pages), (all) => all6(all) && all.every((s) => nearest(s.at) > 0.4));
await passes(mia, 1);
let all = await once(look(pages), (all) => all6(all) && all.every((s) => nearest(s.at) > 0.4));
holds('six are aboard, and all seven screens have the same six', all6(all) && all.slice(0, 6).every((s) => s.on === 'raft'), all.map((s) => s.crew.length).join(' '));
holds('nobody stands in another, on any screen', all.every((s) => nearest(s.at) > 0.4), all.map((s) => nearest(s.at).toFixed(2)).join(' '));
await stands(eve, 6);
await passes(eve, 0.5);
await forgets(eve);
await touches(eve);
await isTold(eve, `^${Full.replace(/[().]/g, '\\$&')}$`);
await passes(eve, 1.2);
const off = !(await seen(eve)).on;
all = await once(look(pages), all6);
holds('the seventh touches her, stays ashore and reads why', off && !all[6].on && all[6].told.includes(Full) && all6(all), all[6].told.at(-1));
await shot(eve, join(folder, 'the-seventh.png'));
const steps = await eve.evaluate(() => {
  const { voyage: v, body, state } = window.walk, way = [Math.sin(state.yaw), Math.cos(state.yaw)];
  return [v.steps(way[0], way[1], body, body.at[1]), v.stepsOn(), v.on];
});
holds('nor does walking onto her help', steps.every((s) => !s), JSON.stringify(steps));

const ashore = (p, i) => p.evaluate((i) => {
  const { voyage: v, body } = window.walk, [x, , z] = v.pose.out([(i % 2 ? 1 : -1) * 1.75, 0, -1 + (i % 4) * 0.6]);
  v.leaves(v.pose.out(v.local));
  body.set(x, undefined, z);
}, i);
const won = [];
for (let time = 0; time < 3; time++) {
  for (const [p, i] of [[dan, 5], [eve, 6]]) if ((await seen(p)).on) await ashore(p, i);
  await sees(pages, 5);
  await Promise.all([stands(dan, 5), stands(eve, 6)]);
  await Promise.all([dan, eve].map((p) => passes(p, 0.4)));
  await Promise.all([dan, eve].map(forgets));
  await Promise.all([touches(dan), touches(eve)]);
  const isWon = (all) => all6(all) && all.slice(5).filter((s) => s.on === 'raft').length === 1 && all.slice(5).some((s) => !s.on && s.told.includes(Full));
  await once(look(pages), isWon);
  await Promise.all([dan, eve].map((p) => passes(p, 1)));
  won.push(isWon(all = await once(look(pages), isWon)));
}
holds('two board for the last place at the same moment, three times: one gets it, the same on all seven screens, and the other is back ashore and told', won.every(Boolean), `${won} ${all.map((s) => `${s.on}:${s.crew.length}`).join(' ')}`);

const [out, last] = all[5].on === 'raft' ? [eve, dan] : [dan, eve];
await once(async () => {
  await Promise.all(pages.slice(0, 5).map((p) => p.evaluate(() => {
    const { voyage: v } = window.walk;
    if (v.crew.captain === v.me) v.worker.postMessage({ castOff: true, puts: [v.crossing.told[10] + 90, v.crossing.told[11] + 90, 40] });
  })));
  await passes(mia, 0.5);
  return mia.evaluate(() => Math.hypot(window.walk.voyage.row[0] - window.walk.voyage.crossing.told[10], window.walk.voyage.row[2] - window.walk.voyage.crossing.told[11]));
}, (far) => far > 100);
const hers = await mia.evaluate(() => window.walk.voyage.raft), swims = async (p) => {
  await until(p, (id) => {
    const { voyage: v } = window.walk, [x, z] = v.raft === id ? [v.row[0], v.row[2]] : [v.fleet.get(id)?.at[0], v.fleet.get(id)?.at[2]];
    return Math.hypot(x - v.crossing.told[10], z - v.crossing.told[11]) > 80;
  }, hers);
  await p.evaluate((id) => {
    const { voyage: v } = window.walk, o = v.fleet.get(id);
    if (o) v.goesWith(id);
    Object.assign(v, { on: 'sea', sea: o ? [o.at[0] + 1.6, o.at[2]] : [v.row[0] + 1.6, v.row[2]], goes: [0, 0], held: 0, climb: null });
  }, hers);
  await until(p, () => Math.hypot(window.walk.voyage.row[0] - window.walk.voyage.crossing.told[10], window.walk.voyage.row[2] - window.walk.voyage.crossing.told[11]) > 80);
  await forgets(p);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    Object.assign(v, { on: 'sea', sea: v.frame.world(...v.pose.out([1.5, 0, 0.2]).filter((_, i) => i !== 1)), goes: [0, 0], held: 0, climb: null, fullSaid: -1, towed: v.clock + 2 });
    clearInterval(window.climbing);
    window.climbing = setInterval(() => {
      if (v.on !== 'sea') return void clearInterval(window.climbing);
      const [a, , c] = v.feet();
      window.walk.state.yaw = Math.atan2(v.pose.at[0] - a, v.pose.at[2] - c);
      window.walk.state.keys.add('KeyW');
    }, 50);
  });
};
await swims(out);
await isTold(out, 'Hold the rope');
await passes(out, 4);
const wet = await seen(out);
holds('out of the water nobody climbs onto a full raft, and is told what to do', wet.on === 'sea' && wet.told.some((t) => /^The raft is full \(6 people\)\. Hold the rope/.test(t)), JSON.stringify([wet.on, wet.told]));
await last.evaluate(() => {
  const { voyage: v } = window.walk;
  v.falls(-1, 0);
  Object.assign(v, { sea: v.frame.world(...v.pose.out([-30, 0, -40]).filter((_, i) => i !== 1)) });
});
holds('when one goes, whoever swims beside her gets on', await until(out, () => window.walk.voyage.on === 'raft'));
await out.evaluate(() => (clearInterval(window.climbing), window.walk.state.keys.clear()));

const crew = [...pages.slice(0, 5), out];
await sees(crew, 6);
await mia.evaluate(() => {
  const { voyage: v } = window.walk;
  v.uses(true);
  v.casts();
});
await until(crew[1], () => window.walk.voyage.crew.oar);
await crew[1].evaluate(() => window.walk.voyage.uses(true));
const handsOf = () => Promise.all(crew.slice(0, 2).map((p) => p.evaluate(() => [window.walk.voyage.mine, Math.hypot(window.walk.voyage.row[7], window.walk.voyage.row[9])]))), sail = (hands) => hands[0][0].oar && hands[1][0].sheet && hands[0][1] > 0.8, hands = await once(handsOf, sail);
await passes(mia, 5);
const isWhole = (all) => all.every((s) => s.on === 'raft' && s.crew.length === 6 && nearest(s.at) > 0.4);
all = await once(look(crew), isWhole);
holds('six sail, one at the oar and one at the rope, and all stay aboard and apart', isWhole(all) && sail(hands), `${JSON.stringify(hands)} ${all.map((s) => `${s.on}:${s.crew.length}:${nearest(s.at).toFixed(2)}`).join(' ')}`);

const gone = crew[4], name = Names[4];
await gone.evaluate(() => void (window.kept_ = null));
await isKept(gone, (own) => own.on === 1);
await passes(gone, 0.5);
await gone.goto('about:blank');
await sees(crew.filter((p) => p !== gone), 5);
await swims(last);
holds('whoever swims beside her takes the place of one who has gone', await until(last, () => window.walk.voyage.on === 'raft'));
await last.evaluate(() => (clearInterval(window.climbing), window.walk.state.keys.clear()));
const again = await b.opens('', { name, ...small, as: gone });
await goes(again);
await isTold(again, 'Your raft is full');
await passes(again, 2.5);
await once(() => seen(mia), (s) => s.crew.length === 6);
const back = await seen(again), now = await seen(mia);
holds('whoever comes back to a full raft is not on her, and she still carries six', !back.on && now.crew.length === 6 && back.told.some((t) => /Your raft is full\. You're back where you last stood/.test(t)), `${back.on} ${now.crew.length} ${back.told.join(' / ')}`);
const rude = b.said.filter((s) => !/favicon|WebSocket/.test(s));
holds('no page complains', !rude.length, rude.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
