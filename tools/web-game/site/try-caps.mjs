// The way to the town in the caps, played by unseen browsers on the real room server with a bad line: two leave home on one raft, the caps stand on the horizon, the town comes in while they sail and not before, they land and see each other there; one hauls the lamp line down and the other hangs a lantern, one alone hangs the next; a third comes by the link while they are there, and a fourth when nobody is there any more finds the lanterns. A picture of each step from each side. Usage: node tools/web-game/site/try-caps.mjs <folder> [--part sails | lands | back | village] [--fine (drawn whole)] (all at once with none; a minute and a half)
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { browsed, facts, goes, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Caps = 'cap-landing', wait = (ms) => new Promise((r) => setTimeout(r, ms));
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = await Promise.all(['sails', 'lands', 'back', 'village'].map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r))));
  process.exit(all.some(Boolean) ? 1 : 0);
}

const b = await browsed({ server: { late: 75, more: 25 } }), opens = b.opens, wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
}, shots = (name, ...pages) => Promise.all(pages.map((p) => shot(p, join(folder, `${part}-${name}-${p.name}.png`))));

if (args.includes('--fine')) b.opens = (path, how) => opens(path, { ...how, share: 1, ...(how.phone ? {} : { size: [960, 600] }) });

function helm(to) {
  const { voyage: v } = window.walk, { row: d, keys } = v ?? {};
  if (!d || (!v.mine.oar && !v.mine.sheet)) return;
  const around = (a) => Math.atan2(Math.sin(a), Math.cos(a)), q = d.subarray(3, 7), going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1])), off = (around(Math.atan2(to[0] - d[0], to[1] - d[2]) - going) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45)), { oar, sheet } = v.mine;
  for (const [k, on] of [['KeyD', oar && wants - d[16] > 3], ['KeyA', oar && wants - d[16] < -3], ['KeyW', sheet && d[29] - d[17] > 4], ['KeyS', sheet && d[29] - d[17] < -4]]) on ? keys.add(k) : keys.delete(k);
}

const quiet = (p) => p.evaluate(() => {
  const { voyage: v, state } = window.walk;
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  if (v.morning) {
    v.morning.up = true;
    v.morning.stood_();
    v.morning.done = true;
  }
  v.worker.postMessage({ noSquall: true });
}), aboard = (p, x) => p.evaluate((x) => {
  const { voyage: v } = window.walk;
  v.boards(v.pose.out([x, 0.02, -0.9]), [x, 0.02, -0.9]);
  v.climb = null;
}, x), steers = (p, share) => p.evaluate(([h, share]) => {
  const { voyage: v } = window.walk, from = v.crossing.home.dockHead, to = v.headOf('cap-landing'), at = from.map((f, i) => f + (to[i] - f) * share);
  if (!v.works) v.uses(true);
  v.casts();
  v.worker.postMessage({ leg: 1, castOff: true, puts: [...at, (Math.atan2(to[0] - from[0], to[1] - from[1]) * 180) / Math.PI] });
  const by = new Function(`return (${h})`)();
  clearInterval(window.steering);
  window.steering = setInterval(() => by(to), 50);
}, [helm.toString(), share]), lets = (p) => p.evaluate(() => (clearInterval(window.steering), window.walk.voyage.keys.clear(), window.walk.voyage.stops())), stands = (p, x, z, tx, tz) => p.evaluate(([x, z, tx, tz]) => {
  const { voyage: v, state, body } = window.walk;
  v.stops();
  body.set(x, undefined, z);
  if (v.on) {
    v.leaves([...body.at]);
    v.moors();
  }
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch: 0.02, climb: null, wakes: null, rises: null });
}, [x, z, tx, tz]), taps = async (p) => {
  await until(p, () => window.walk.voyage.thing?.signAt, null, 6000);
  await wait(300);
  const at = await p.evaluate(() => window.walk.voyage.thing?.signAt ?? [10, 10]);
  await (p.phone ? p.touchscreen.tap(...at) : p.mouse.click(...at));
}, line = (p) => p.evaluate(() => {
  const t = window.walk.voyage.thing;
  return t && { has: t.has, hauls: t.hauls, down: t.down, hung: t.hung, mates: t.mates.map((m) => [m.has, m.hauls]), at: t.at, sign: t.signAt };
});

async function pair() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true });
  ben.phone = true;
  await goes(ben, 'Ben');
  await Promise.all([ann, ben].map(quiet));
  await aboard(ann, 0.3);
  await until(ben, () => window.walk.voyage.touched || window.walk.voyage.fleet.size, null, 8000);
  await aboard(ben, -0.4);
  await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000);
  return [ann, ben];
}

async function there(ann, ben) {
  await until(ann, () => window.walk.key === 'home-village', null, 30000);
  await until(ben, () => window.walk.key === 'home-village', null, 30000);
}

async function sails() {
  const [ann, ben] = await pair(), asked = [];
  ann.on('request', (r) => r.url().includes('cap-landing/') && asked.push(r.url()));
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.03);
  await there(ann, ben);
  await until(ann, () => window.walk.voyage.ways.seen, null, 10000);
  holds('at home the town itself has not been asked for', !asked.length, `${asked.length} files`);
  await ann.evaluate(() => (window.walk.state.yaw = window.walk.voyage.pose.yaw - 0.5));
  await ben.evaluate(() => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw, pitch: 0.03 }));
  await wait(600);
  await shots('1-horizon', ann, ben);
  holds('it is asked for once she is on her way there', await until(ann, () => window.walk.voyage.bringing?.has('cap-landing'), null, 30000));
  await steers(ann, 0.42);
  holds('it is there before they are', await until(ann, () => window.walk.voyage.places['cap-landing']?.drawn, null, 40000) && await until(ben, () => window.walk.voyage.places['cap-landing']?.drawn, null, 40000), `${asked.length} files`);
  await steers(ann, 0.62);
  holds('and they sail on into it', await until(ann, () => window.walk.key === 'cap-landing', null, 20000) && await until(ben, () => window.walk.key === 'cap-landing', null, 20000));
  holds('on one raft', (await facts(ann)).mates === 1 && (await facts(ben)).mates === 1);
  await wait(2500);
  await shots('2-half', ann, ben);
  await steers(ann, 0.9);
  await wait(4000);
  await shots('3-near', ann, ben);
  holds('she comes to the pier or the beach beside it', await until(ann, () => window.walk.voyage.tied || window.walk.voyage.row[24] > 0.5 || Math.hypot(...window.walk.voyage.headOf('cap-landing').map((v, i) => v - window.walk.voyage.row[i * 2])) < 6, null, 60000), JSON.stringify((await facts(ann)).at));
  await lets(ann);
  await ann.evaluate(() => Object.assign(window.walk.state, { yaw: 0 }) && window.walk.state.keys.add('KeyW'));
  holds('and one walks from her on to it', await until(ann, () => !window.walk.voyage.on, null, 15000), JSON.stringify((await facts(ann)).at));
  await ann.evaluate(() => window.walk.state.keys.clear());
  await wait(1500);
  await shots('4-pier', ann, ben);
}

async function lands() {
  const [ann, ben] = await pair();
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.06);
  await there(ann, ben);
  await until(ann, () => window.walk.voyage.places['cap-landing']?.drawn, null, 60000);
  await until(ben, () => window.walk.voyage.places['cap-landing']?.drawn, null, 60000);
  await steers(ann, 0.96);
  await until(ann, () => window.walk.key === 'cap-landing', null, 20000);
  await until(ben, () => window.walk.key === 'cap-landing', null, 20000);
  await lets(ann);
  await stands(ann, 303, 164, ...[303.6, 166]);
  await stands(ben, 296, 134.6, 300, 137);
  await until(ann, () => window.walk.voyage.thing && window.walk.life, null, 20000);
  holds('ashore they see each other', await until(ann, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on), null, 8000) && await until(ben, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on), null, 8000));
  await wait(800);
  await shots('1-heap', ann, ben);
  await taps(ann);
  holds('a tap takes a lantern', await until(ann, () => window.walk.voyage.thing.has, null, 4000), JSON.stringify(await line(ann)));
  await stands(ann, 301.5, 139.6, 300.3, 137);
  await until(ben, () => window.walk.voyage.thing.mates.some((m) => m.has), null, 4000);
  await taps(ben);
  holds('his tap hauls the line down for both', await until(ben, () => window.walk.voyage.thing.hauls, null, 4000) && await until(ann, () => window.walk.voyage.thing.down > 0.8, null, 6000), JSON.stringify(await line(ben)));
  await stands(ann, 300.6, 135.4, 300.3, 137);
  await wait(500);
  await shots('2-down', ann, ben);
  await taps(ann);
  holds('hers hangs the lantern', await until(ann, () => window.walk.voyage.thing.hung.length === 1, null, 4000), JSON.stringify(await line(ann)));
  holds('he sees it, in the colour of each', await until(ben, () => window.walk.voyage.thing.hung.length === 1 && window.walk.voyage.thing.hung[0].every((v, i) => i > 1 || v >= 0), null, 5000), JSON.stringify((await line(ben)).hung));
  await wait(2600);
  await shots('2-seen', ann, ben);
  await stands(ann, 300, 128, 300.2, 137);
  await ben.evaluate(() => window.walk.voyage.thing.hauls && window.walk.voyage.thing.lets());
  await wait(8000);
  for (const p of [ann, ben]) await p.evaluate(() => Object.assign(window.walk.state, { pitch: 0.28 }));
  await shots('3-lit', ann, ben);
  await stands(ann, 303, 164, 303.6, 166);
  await stands(ben, 312, 132, 300, 137);
  await taps(ann);
  await until(ann, () => window.walk.voyage.thing.has, null, 4000);
  const from = Date.now();
  await stands(ann, 299, 143, 295.6, 137);
  for (let i = 0; i < 4 && !(await line(ann)).hauls; i++) {
    await taps(ann);
    await until(ann, () => window.walk.voyage.thing.hauls || Math.hypot(window.walk.voyage.thing.at[0] - 295.6, window.walk.voyage.thing.at[1] - 137) < 1.5, null, 9000);
  }
  await until(ann, () => window.walk.voyage.thing.down > 0.95, null, 6000);
  for (let i = 0; i < 5 && (await line(ann)).hung.length < 2; i++) {
    await taps(ann);
    await wait(1200);
  }
  holds('one alone hauls, runs under it and hangs the next', (await line(ann)).hung.length === 2, `${((Date.now() - from) / 1000).toFixed(0)} s; ${JSON.stringify(await line(ann))}`);
  const link = ann.url().slice(b.at.length), eve = await b.opens(link, { name: 'eve', phone: true });
  holds('who comes by the link reads where they are', await until(eve, () => /in the town in the caps/.test(document.getElementById('first-line').textContent), null, 12000), (await facts(eve)).line);
  const loads = Date.now();
  holds('and arrives beside them', await goes(eve, 'Eve') && (await facts(eve)).key === Caps, `${((Date.now() - loads) / 1000).toFixed(1)} s here`);
  holds('with their raft at the pier', await until(eve, () => window.walk.voyage?.touched && window.walk.voyage.pose, null, 12000), JSON.stringify(await facts(eve)));
  holds('and their hour', await until(eve, (want) => Math.abs(window.walk.state.want - want) < 0.03, await ann.evaluate(() => window.walk.state.want), 8000), JSON.stringify(await eve.evaluate(() => window.walk.state.want)));
  await stands(eve, 300, 116, 300, 137);
  await wait(3000);
  await shots('4-eve', eve);
  await ann.evaluate(() => Object.assign(window.walk.state, { t: 1, want: 1, hourTurn: window.walk.state.hourTurn + 1 }));
  holds('they have one hour, and one sun', await until(eve, () => window.walk.state.want === 1, null, 5000) && (await wait(600), (await Promise.all([ann, eve].map((p) => p.evaluate(() => window.walk.drawn.town.facts.hours.dusk.sunHigh)))).every((v, i, all) => v === all[0])));
  await stands(ann, 300, 122, 300.2, 137);
  await ann.evaluate(() => (window.walk.state.pitch = 0.12));
  await wait(2500);
  await shots('5-dusk', ann, eve);
}

async function village() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await steers(ann, 0.02);
  await until(ann, () => window.walk.key === 'home-village', null, 30000);
  await stands(ann, 1332, 875, 1339, 875);
  await until(ann, () => window.walk.voyage.posts, null, 8000);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true });
  await until(ben, () => /in the village/.test(document.getElementById('first-line').textContent), null, 12000);
  await goes(ben, 'Ben');
  holds('who comes while a friend is in the village sees it, and the caps from there', await until(ben, () => !!window.walk.drawn.seen && window.walk.voyage.ways.seen, null, 12000), JSON.stringify(await facts(ben)).slice(0, 200));
  holds('under the same sun', await until(ben, (want) => Math.abs(window.walk.state.want - want) < 0.03, await ann.evaluate(() => window.walk.state.want), 8000) && (await Promise.all([ann, ben].map((p) => p.evaluate(() => window.walk.drawn.town.facts.hours.low.sunFrom)))).every((v, i, all) => Math.abs(v - all[0]) < 0.01), JSON.stringify(await Promise.all([ann, ben].map((p) => p.evaluate(() => window.walk.state.want)))));
  await ben.evaluate(() => Object.assign(window.walk.state, { yaw: 1.8, pitch: 0 }));
  await wait(800);
  await shots('1', ben);
}

async function back() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await steers(ann, 0.06);
  await until(ann, () => window.walk.voyage.places['cap-landing']?.drawn, null, 60000);
  await steers(ann, 0.96);
  await until(ann, () => window.walk.key === 'cap-landing', null, 20000);
  await lets(ann);
  await stands(ann, 300, 118, 300, 137);
  await until(ann, () => window.walk.voyage.thing, null, 8000);
  await ann.evaluate(() => (window.partyLine.leaves([2, 5, 1])));
  await until(ann, () => window.walk.voyage.thing.hung.length === 1, null, 5000);
  const link = ann.url().slice(b.at.length);
  await ann.evaluate(() => {
    const { body, voyage: v, state } = window.walk, [x, z] = v.frame.here(...v.headOf('cap-landing'));
    body.set(x, undefined, z + 3);
    state.high = body.at[1];
    state.yaw = Math.PI;
  });
  await wait(500);
  holds('home stands on the horizon from the pier', await until(ann, () => window.walk.voyage.here.far, null, 20000));
  await shots('1-home', ann);
  holds('the wind turns for home while she lies there', await until(ann, () => {
    const { voyage: v } = window.walk;
    return v.fair('home-village') && v.row[31] > 0.9;
  }, null, 60000), JSON.stringify(await ann.evaluate(() => [...window.walk.voyage.row.slice(0, 13)].map((x) => Math.round(x * 10) / 10))));
  await aboard(ann, 0.3);
  await ann.evaluate((h) => {
    const { voyage: v } = window.walk, to = v.crossing.home.dockHead, by = new Function(`return (${h})`)();
    if (!v.works) v.uses(true);
    v.casts();
    window.from = [v.row[0], v.row[2]];
    window.steering = setInterval(() => by(to), 50);
  }, helm.toString());
  holds('and she gets away from the pier for home', await until(ann, () => Math.hypot(window.walk.voyage.row[0] - window.from[0], window.walk.voyage.row[2] - window.from[1]) > 40, null, 60000), JSON.stringify((await facts(ann)).at));
  await wait(500);
  await shots('2-away', ann);
  await ann.reload();
  await ready(ann);
  holds('a page loaded again at sea carries on there', await goes(ann) && await until(ann, () => window.walk.key === 'cap-landing' && window.walk.voyage.on === 'raft', null, 60000), JSON.stringify(await facts(ann)));
  await ann.close();
  await wait(1200);
  const eve = await b.opens(link, { name: 'eve', phone: true });
  await goes(eve);
  await quiet(eve);
  await aboard(eve, 0.3);
  await steers(eve, 0.06);
  await until(eve, () => window.walk.voyage.places['cap-landing']?.drawn, null, 60000);
  await steers(eve, 0.96);
  await until(eve, () => window.walk.key === 'cap-landing', null, 20000);
  await stands(eve, 300, 124, 300, 137);
  holds('who comes later by the same link finds the lantern', await until(eve, () => window.walk.voyage.thing?.hung.length === 1, null, 8000));
  await wait(1500);
  await shots('3-found', eve);
}

try {
  await { sails, lands, back, village }[part]();
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
