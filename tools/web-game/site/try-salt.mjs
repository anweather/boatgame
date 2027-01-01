// The way to the White Salt City and what hands find there, played by unseen browsers on the real room server with a bad line: from home's dock it cannot be seen, but salt barges go that way and a white glare lies over it; nothing of the town is asked for before somebody sails that way; two land, saw a slab of salt off the block and set it in the frame, one alone saws the next; a dry frond dipped in the brine comes out white and stands at the raft's bow, seen by both and by who comes after; salt thrown in the fire makes it leap; who wades is white to the knee; it is walked at noon and at dusk; and Rar, asked where the barges go, knows a verse, steers there and takes the other end of the saw. A picture of each step. Usage: node tools/web-game/site/try-salt.mjs <folder> [--part sails | saw | small | later | rar] [--fine (drawn whole)] (all with none, two at once; two minutes)
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, lets, pair, quiet, stands, steers, taps, there } from './asea.mjs';
import { browsed, facts, goes, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Salt = 'salt-quarter', Parts = ['sails', 'rar', 'saw', 'small', 'later'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const left = [...Parts], bad = [];
  await Promise.all([0, 1].map(async () => {
    for (let p; (p = left.shift()); ) if (await new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r))) bad.push(p);
  }));
  process.exit(bad.length ? 1 : 0);
}

const b = await browsed({ server: { late: 75, more: 25 } }), opens = b.opens, wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
}, shots = (name, ...pages) => Promise.all(pages.map((p) => shot(p, join(folder, `${part}-${name}-${p.name}.png`)))), thing = (p) => p.evaluate(() => {
  const t = window.walk.voyage.thing;
  return t && { has: t.has, end: t.end, cut: t.cut, cuts: t.cuts, hung: t.hung, at: t.at, wants: t.wants?.does, sign: t.signAt, mates: t.mates?.map((m) => [m.has, m.end]) };
}), looks = (p, yaw, pitch = 0.03) => p.evaluate(([yaw, pitch]) => Object.assign(window.walk.state, { yaw, pitch }), [yaw, pitch]), hour = (p, t) => p.evaluate((t) => Object.assign(window.walk.state, { t, want: t, hourTurn: window.walk.state.hourTurn + 1 }), t), seconds = (from) => `${((Date.now() - from) / 1000).toFixed(0)} s`;
if (args.includes('--fine')) b.opens = (path, how) => opens(path, { ...how, share: 1 });

async function lands(...pages) {
  const [ann] = pages;
  for (const p of pages) await p.evaluate(() => (window.walk.voyage.morning.met = { v: null, t: 60 }));
  await steers(ann, 0.06, Salt);
  for (const p of pages) await until(p, () => window.walk.voyage.places['salt-quarter']?.drawn);
  await steers(ann, 0.984, Salt);
  for (const p of pages) await until(p, () => window.walk.key === 'salt-quarter');
  await lets(ann);
  for (const p of pages) await until(p, () => window.walk.voyage.thing && window.walk.life);
}

async function sails() {
  const [ann, ben] = await pair(b), asked = [];
  ann.on('request', (r) => /salt-quarter\/|people\/salt/.test(r.url()) && asked.push(r.url()));
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.03);
  await there(ann, ben);
  for (const p of [ann, ben]) await until(p, () => window.walk.voyage.ways.seen);
  const lies = await ann.evaluate(() => {
    const { voyage: v } = window.walk, at = v.feet(), all = v.ways.seen.lane.lane, near = [0, 1, 2, 3, 4].map((i) => all.at((v.time ?? 0) * 1.9 + (i * all.round) / 5)).map(({ at: [x, z] }) => Math.hypot(...v.frame.here(x, z).map((n, k) => n - at[k * 2])));
    const [x, z] = v.frame.here(...v.headOf('salt-quarter'));
    return { near: Math.min(...near), way: Math.atan2(x - at[0], z - at[2]) };
  });
  holds('from home a barge is never far', lies.near < 260, `${lies.near.toFixed(0)} m`);
  await passes(ann, 1.5);
  await looks(ann, lies.way, 0.05);
  await looks(ben, lies.way, 0.05);
  await shots('1-lane', ann, ben);
  await steers(ann, 0.12);
  holds('she can be on her way to the caps first', await until(ann, () => window.walk.voyage.places['cap-landing']?.drawn));
  holds('and nothing of the salt city has been asked for', !asked.length, `${asked.length} files`);
  await steers(ann, 0.12, Salt);
  holds('it is asked for once she is on her way there', await until(ann, () => window.walk.voyage.bringing?.has('salt-quarter')));
  holds('it is there before they are', await until(ann, () => window.walk.voyage.places['salt-quarter']?.drawn) && await until(ben, () => window.walk.voyage.places['salt-quarter']?.drawn), `${asked.length} files`);
  await steers(ann, 0.38, Salt);
  await passes(ann, 1.2);
  await shots('2-rises', ann, ben);
  await steers(ann, 0.62, Salt);
  holds('and they sail on into it', await until(ann, () => window.walk.key === 'salt-quarter') && await until(ben, () => window.walk.key === 'salt-quarter'));
  holds('on one raft', (await facts(ann)).mates === 1 && (await facts(ben)).mates === 1, JSON.stringify([await facts(ann), await facts(ben)].map(({ key, on, raft, term, captain, others, her, mine }) => [key, on, raft, term, captain, others, her, mine])));
  await steers(ann, 0.93, Salt);
  await passes(ann, 3.5);
  await shots('3-near', ann, ben);
  holds('she comes to the quay', await until(ann, () => window.walk.voyage.tied || Math.hypot(...window.walk.voyage.headOf('salt-quarter').map((v, i) => v - window.walk.voyage.row[i * 2])) < 7), JSON.stringify((await facts(ann)).at));
  await lets(ann);
  await ann.evaluate(() => {
    const { voyage: v, state } = window.walk;
    window.turning = setInterval(() => {
      const [x, y, z] = v.on ? v.feet() : window.walk.body.at;
      if (v.on || y < 1.2) state.yaw = Math.atan2(238 - x, 68 - z);
      else state.keys.delete('KeyW');
    }, 50);
    state.keys.add('KeyW');
  });
  holds('and one walks from her on to it', await until(ann, () => !window.walk.voyage.on && window.walk.body.stands && window.walk.body.at[1] > 1.2), JSON.stringify((await facts(ann)).at));
  await ann.evaluate(() => (clearInterval(window.turning), window.walk.state.keys.clear()));
  await looks(ann, 0.05, 0.05);
  await passes(ann, 0.5);
  await shots('4-quay', ann, ben);
}

async function sawn(p, friend) {
  const from = Date.now();
  for (let i = 0; i < 60 && (await thing(p)).has !== 1 && (!friend || (await thing(friend)).has !== 1); i++) {
    for (const q of friend ? [p, friend] : [p]) if (await q.evaluate(() => window.walk.voyage.thing.wants?.does === 'pullsIt' && !!window.walk.voyage.thing.signAt)) await taps(q, 3000);
    await passes(p, friend ? 0.9 : 2);
  }
  return { by: (await thing(p)).has === 1 ? p : friend && (await thing(friend)).has === 1 ? friend : null, long: seconds(from) };
}

async function saw() {
  const [ann, ben] = await pair(b);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await lands(ann, ben);
  await stands(ann, 238.6, 69.6, 241, 71.6);
  await stands(ben, 243.6, 69.6, 241, 71.6);
  holds('ashore they see each other', await until(ann, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on)) && await until(ben, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on)));
  await passes(ann, 0.8);
  await shots('1-block', ann, ben);
  await taps(ann);
  holds('a tap takes one end of the saw', await until(ann, () => window.walk.voyage.thing.end > 0), JSON.stringify(await thing(ann)));
  holds('and leaves the friend the other', await until(ben, () => window.walk.voyage.thing.mates.some((m) => m.end) && window.walk.voyage.thing.wants?.mark === 'saws'), JSON.stringify(await thing(ben)));
  await looks(ben, Math.PI);
  holds('and calls him to it when he looks elsewhere', await until(ben, () => window.walk.voyage.thing.signAt));
  await stands(ben, 243.6, 69.6, 241, 71.6);
  await taps(ben);
  holds('who takes it', await until(ben, () => window.walk.voyage.thing.end > 0) && (await thing(ann)).end + (await thing(ben)).end === 3);
  await until(ann, () => window.walk.voyage.thing.cut > 0.3);
  await shots('2-sawn', ann, ben);
  const { by, long } = await sawn(ann, ben), other = by === ann ? ben : ann;
  holds('a slab comes off, once', !!by && (await until(other, () => window.walk.voyage.thing.cuts === 1 && !window.walk.voyage.thing.end && !window.walk.voyage.thing.has)), long);
  await stands(by, 247.2, 75.2, 248, 77);
  await stands(other, 249.6, 74.4, 248, 77);
  await passes(by, 0.5);
  await taps(by);
  holds('and is set in the frame', await until(by, () => window.walk.voyage.thing.hung.length === 1), JSON.stringify(await thing(by)));
  holds('the other sees it, in the colour of each', await until(other, () => window.walk.voyage.thing.hung.length === 1 && window.walk.voyage.thing.hung[0].slice(0, 2).every((v) => v >= 0)), JSON.stringify((await thing(other)).hung));
  await passes(ann, 1.5);
  await shots('3-set', ann, ben);
  await hour(ann, 1);
  await stands(ann, 246.4, 72.6, 248.4, 77);
  await stands(ben, 238.5, 64.5, 243, 80);
  await passes(ann, 2.5);
  await shots('4-dusk', ann, ben);
}

async function small() {
  const ann = await b.opens('', { name: 'ann', phone: true });
  ann.phone = true;
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await lands(ann);
  await stands(ann, 234.8, 68.6, 233.4, 67.7);
  await passes(ann, 0.8);
  await shots('1-fronds', ann);
  await taps(ann);
  holds('a tap takes a dry frond', await until(ann, () => window.walk.voyage.thing.has === 2), JSON.stringify(await thing(ann)));
  await taps(ann);
  holds('it is stood in the brine', await until(ann, () => window.walk.voyage.thing.dip > 1));
  await shots('2-brine', ann);
  holds('and comes out white', await until(ann, () => window.walk.voyage.thing.has === 3), JSON.stringify(await thing(ann)));
  await shots('3-white', ann);
  for (let i = 0; i < 4 && (await thing(ann)).has; i++) {
    await taps(ann);
    await until(ann, () => !window.walk.voyage.thing.has);
  }
  holds('it stands at the raft\'s bow', await ann.evaluate(() => window.walk.voyage.ways.white.has(window.walk.voyage.raft)), JSON.stringify(await thing(ann)));
  await stands(ann, 238.5, 63.6, 238, 58);
  await ann.evaluate(() => {
    const { voyage: v, state, body } = window.walk, [x, , z] = v.pose.out([-0.72, 1, 2]);
    Object.assign(state, { yaw: Math.atan2(x - body.at[0], z - body.at[2]), pitch: -0.45 });
  });
  await passes(ann, 0.5);
  await shots('4-aboard', ann);
  await stands(ann, 246.8, 66.8, 245.9, 65.4);
  await passes(ann, 0.4);
  await taps(ann);
  holds('a tap takes salt', await until(ann, () => window.walk.voyage.thing.has === 4), JSON.stringify(await thing(ann)));
  await stands(ann, 245.6, 68.6, 247.6, 67.4);
  await passes(ann, 0.4);
  await taps(ann);
  holds('thrown into the fire it leaps', await until(ann, () => window.walk.voyage.thing.flare > 1));
  await passes(ann, 0.25);
  await shots('5-flare', ann);
  await stands(ann, 238.6, 69.6, 241, 71.6);
  await passes(ann, 0.4);
  await taps(ann);
  await until(ann, () => window.walk.voyage.thing.end > 0);
  const { by, long } = await sawn(ann);
  holds('one alone saws a slab', !!by, `${long}; ${JSON.stringify(await thing(ann))}`);
  await shots('6-alone', ann);
  await ann.evaluate(() => {
    window.walk.voyage.stops();
    window.walk.body.set(260, -1.4, 60.8);
  });
  holds('who falls in beside the quay climbs out on it', await until(ann, () => window.walk.body.stands && window.walk.body.at[1] > 1.2), JSON.stringify((await facts(ann)).at));
  await stands(ann, 290, 240, 330, 226);
  holds('who wades in the brine is white to the knee', await until(ann, () => window.walk.voyage.ways.knees), JSON.stringify((await facts(ann)).at));
  await passes(ann, 1.5);
  await shots('7-brine', ann);
}

async function later() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await lands(ann);
  await stands(ann, 239, 66, 241, 80);
  await ann.evaluate(() => {
    window.partyLine.leaves([2, 5, 4]);
    window.walk.voyage.ways.white.add(window.walk.voyage.raft);
    window.walk.voyage.ways.knees = true;
  });
  await until(ann, () => window.walk.voyage.thing.hung.length === 1);
  const eve = await b.opens(ann.url().slice(b.at.length), { name: 'eve', phone: true });
  holds('who comes by the link reads where they are', await until(eve, () => /in the white salt city/.test(document.getElementById('first-line').textContent)), (await facts(eve)).line);
  holds('and arrives beside them', await goes(eve, 'Eve') && (await facts(eve)).key === Salt);
  holds('with their raft at the quay, and its white bough', await until(eve, () => window.walk.voyage?.touched && window.walk.voyage.ways.white.has(window.walk.voyage.raft)), JSON.stringify(await facts(eve)).slice(0, 300));
  holds('and the slab in the frame', await until(eve, () => window.walk.voyage.thing?.hung.length === 1));
  holds('and the friend white to the knee', await until(eve, () => [...window.walk.together.friends.values()].some((f) => f.figure.kneed && f.figure.wears[3][0] > 230)));
  await stands(eve, 239.4, 69.5, 239, 66);
  await passes(eve, 1.2);
  await shots('1-found', eve);
  holds('home stands on the horizon from the quay', await until(eve, () => window.walk.voyage.here.far));
  await looks(eve, Math.PI, 0.02);
  await passes(eve, 0.5);
  await shots('2-home', eve);
}

async function rar() {
  const ann = await b.opens('', { name: 'ann', phone: true });
  ann.phone = true;
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.morning.met = { v: null, t: 99 };
    v.uses(true);
  });
  await steers(ann, 0.006);
  await lets(ann);
  holds('Rar is there', await until(ann, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand));
  const spoken = () => ann.evaluate(() => window.walk.voyage.minds.log.at(-1)?.[6]);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, { minds: m } = v;
    if (v.works) v.stops();
    m.adds('rar', 'met', '');
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    m.hand.boards();
  });
  await until(ann, () => window.walk.voyage.minds.hand.on === 'raft' && window.walk.voyage.minds.hand.far() < 3 && !window.walk.voyage.minds.asking);
  await ann.evaluate(() => (window.walk.voyage.minds.begins('rar'), window.walk.voyage.minds.typed('Where do the barges go?')));
  holds('asked where the barges go he has a verse on it, and points', await until(ann, () => window.walk.voyage.minds.log.some((l) => l[4] === 'point' && l[5] === 'salt' && /old verse/.test(l[6]))), await spoken());
  await passes(ann, 0.9);
  await shots('1-verse', ann);
  await ann.evaluate(() => {
    const { minds: m } = window.walk.voyage;
    if (!m.meets) m.begins('rar');
    m.chooses({ do: 'row', with: 'oar', say: 'You steer.' });
  });
  holds('told to steer he goes there', await until(ann, () => window.walk.voyage.minds.hand.job?.to === 'salt'), JSON.stringify(await ann.evaluate(() => window.walk.voyage.minds.hand.job)));
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, c = v.headOf('salt-quarter'), at = (k) => v.worker.postMessage({ castOff: true, puts: [...d.map((x, i) => x + (c[i] - x) * k), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
    v.brings('salt-quarter');
    at(0.3);
    setTimeout(() => at(0.86), 1500);
  });
  holds('he has a word for it as it comes up', await until(ann, () => window.walk.voyage.minds.log.some((l) => l[3] === 'nears' && /gets white/.test(l[6]))), await spoken());
  holds('and lands her at the quay', await until(ann, () => window.walk.key === 'salt-quarter' && window.walk.voyage.minds.hand.job === null && Math.hypot(...window.walk.voyage.headOf('salt-quarter').map((v, i) => v - window.walk.voyage.row[i * 2])) < 14, null, 90000), JSON.stringify((await facts(ann)).her));
  await stands(ann, 239.5, 66, 241, 71.6);
  holds('he steps ashore after one', await until(ann, () => window.walk.voyage.minds.hand.on === null && window.walk.voyage.minds.hand.far() < 12));
  await until(ann, () => window.walk.voyage.thing?.saws);
  await stands(ann, 238.6, 69.6, 241, 71.6);
  await passes(ann, 0.5);
  await ann.evaluate(() => window.walk.voyage.thing.takesLeft());
  holds('one takes the saw, and he takes the other end', await until(ann, () => window.walk.voyage.thing.mates.some((m) => m.end === 2)), JSON.stringify(await thing(ann)));
  await until(ann, () => window.walk.voyage.minds.hand.sawn > 1);
  await looks(ann, 0.95, -0.12);
  await shots('2-saw', ann);
  const { by, long } = await sawn(ann);
  holds('together they saw a slab, and it is hers to carry', !!by && (await ann.evaluate(() => window.walk.voyage.thing.made === window.walk.voyage.minds.hand.who)), long);
  await stands(ann, 247.2, 75.2, 248, 77);
  await passes(ann, 0.4);
  await taps(ann);
  holds('and he remembers it', await until(ann, () => window.walk.voyage.minds.own.rows.some((r) => r[2] === 'sawed')), await ann.evaluate(() => window.walk.voyage.minds.own.rows.map((r) => r.slice(1, 4).join(' ').trim()).join(', ')));
  await passes(ann, 1.2);
  await shots('3-set', ann);
}

try {
  await { sails, saw, small, later, rar }[part]();
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
