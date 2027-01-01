// The way to the Smoking Mountain, played by unseen browsers on the real room server with a bad line: from home's dock it stands on the horizon with its smoke, and a ship goes by at the edge of the sea; nothing of the town is asked for before somebody sails that way, and the caps are let go of when it is; two land, blow a float of glass together and hang it, one alone blows the next; a stone thrown in floats; a red lamp hangs from the raft's mast and is seen by both and by who comes after; and it is walked at dusk; a float goes aboard, is carried along home's dock and hung there, seen by both and by who comes later. A picture of each step. Usage: node tools/web-game/site/try-mountain.mjs <folder> [--part sails | fire | small | later | home] [--fine (drawn whole)] (all with none, two at once; two minutes)
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, lets, pair, quiet, stands, steers, taps, there, wait } from './asea.mjs';
import { browsed, facts, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Hill = 'cone-landing', Parts = ['sails', 'fire', 'small', 'later', 'home'];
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
  return t && { has: t.has, heat: t.heat, grown: t.grown, hung: t.hung, at: t.at, wants: t.wants?.does, sign: t.signAt, mates: t.mates?.map((m) => [m.has, m.grown, m.pumps]) };
}), looks = (p, yaw, pitch = 0.03) => p.evaluate(([yaw, pitch]) => Object.assign(window.walk.state, { yaw, pitch }), [yaw, pitch]);
if (args.includes('--fine')) b.opens = (path, how) => opens(path, { ...how, share: 1 });

async function lands(...pages) {
  const [ann] = pages;
  await steers(ann, 0.06, Hill);
  for (const p of pages) await until(p, () => window.walk.voyage.places['cone-landing']?.drawn, null, 60000);
  await steers(ann, 0.984, Hill);
  for (const p of pages) await until(p, () => window.walk.key === 'cone-landing', null, 20000);
  await lets(ann);
}

async function sails() {
  const [ann, ben] = await pair(b), asked = [];
  ann.on('request', (r) => /cone-landing[/.]|sound-cone/.test(r.url()) && asked.push(r.url()));
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await agreed(ann, ben);
  await steers(ann, 0.03);
  await there(ann, ben);
  await until(ann, () => window.walk.voyage.ways.seen, null, 10000);
  await until(ben, () => window.walk.voyage.ways.seen, null, 10000);
  const way = await ann.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.frame.here(...v.headOf('cone-landing')), at = v.feet();
    return Math.atan2(x - at[0], z - at[2]);
  });
  await wait(1500);
  await looks(ann, way + 0.12, 0.08);
  await looks(ben, way, 0.08);
  await shots('1-horizon', ann, ben);
  await steers(ann, 0.12);
  holds('she can be on her way to the caps first', await until(ann, () => window.walk.voyage.places['cap-landing']?.drawn, null, 60000));
  holds('and nothing of the mountain has been asked for', !asked.length, `${asked.length} files`);
  await steers(ann, 0.12, Hill);
  holds('it is asked for once she is on her way there', await until(ann, () => window.walk.voyage.bringing?.has('cone-landing'), null, 30000));
  holds('and the caps are let go of', await until(ann, () => !window.walk.voyage.places['cap-landing'], null, 5000));
  holds('it is there before they are', await until(ann, () => window.walk.voyage.places['cone-landing']?.drawn, null, 40000) && await until(ben, () => window.walk.voyage.places['cone-landing']?.drawn, null, 40000), `${asked.length} files`);
  await steers(ann, 0.6, Hill);
  holds('and they sail on into it', await until(ann, () => window.walk.key === 'cone-landing', null, 20000) && await until(ben, () => window.walk.key === 'cone-landing', null, 20000));
  holds('its own sound comes with it', await until(ann, () => window.townSound.ears?.town.town === 'cone-landing', null, 15000), asked.filter((u) => u.includes('sound-')).length + ' files');
  holds('on one raft', (await facts(ann)).mates === 1 && (await facts(ben)).mates === 1);
  await looks(ann, 0, 0.08);
  await looks(ben, 0, 0.08);
  await wait(2000);
  await shots('2-half', ann, ben);
  await steers(ann, 0.93, Hill);
  await wait(4000);
  await shots('3-near', ann, ben);
  holds('she comes to the mole', await until(ann, () => {
    const { voyage: v } = window.walk, [x, z] = v.frame.here(v.row[0], v.row[2]);
    return v.tied || (Math.abs(x - 450) < 8 && z > 250 && z < 300);
  }, null, 50000), JSON.stringify((await facts(ann)).at));
  await lets(ann);
  await ann.evaluate(() => {
    const { voyage: v, state } = window.walk, turns = () => {
      const [x, y, z] = v.on ? v.feet() : window.walk.body.at;
      if (v.on || y < 1.2) state.yaw = Math.atan2(450 - x, 263 - z);
      else state.keys.delete('KeyW');
    };
    window.turning = setInterval(turns, 50);
    state.keys.add('KeyW');
  });
  holds('and one walks from her on to it', await until(ann, () => !window.walk.voyage.on, null, 15000), JSON.stringify((await facts(ann)).at));
  await wait(1500);
  holds('and stands on the mole, if by the water', await until(ann, () => window.walk.body.stands && window.walk.body.at[1] > 1.2, null, 12000), JSON.stringify((await facts(ann)).at));
  await ann.evaluate(() => (clearInterval(window.turning), window.walk.state.keys.clear()));
  await looks(ann, 0, 0.08);
  await wait(500);
  await shots('4-mole', ann, ben);
  holds('who is still aboard is shown where to step off', await until(ben, () => window.walk.voyage.shoreAt || !window.walk.voyage.on, null, 12000), JSON.stringify(await ben.evaluate(() => window.walk.voyage.shoreAt)));
  const to = await ben.evaluate(() => window.walk.voyage.shoreAt);
  if (to) await ben.touchscreen.tap(...to);
  holds('and one touch puts them ashore', await until(ben, () => !window.walk.voyage.on && window.walk.body.at[1] > 1.2, null, 30000), JSON.stringify((await facts(ben)).at));
}

async function swum(p) {
  await p.evaluate(() => {
    const { voyage: v, body } = window.walk;
    v.stops();
    body.set(454.3, -1.4, 290);
  });
  return until(p, () => window.walk.body.stands && window.walk.body.at[1] > 1.2, null, 6000);
}

async function blows(p, friend) {
  for (let i = 0; i < 60 && (await thing(p)).has !== 2; i++) {
    const t = await thing(p);
    if (friend && (await thing(friend)).wants === 'pumps') await taps(friend);
    if (!friend && t.sign) await taps(p);
    await wait(friend ? 1500 : 2500);
  }
  return (await thing(p)).has === 2;
}

async function fire() {
  const [ann, ben] = await pair(b);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await agreed(ann, ben);
  await lands(ann, ben);
  await stands(ann, 456.2, 302.2, 456.4, 303.6);
  await stands(ben, 461, 302.6, 459, 307);
  await until(ann, () => window.walk.voyage.thing && window.walk.life, null, 20000);
  holds('ashore they see each other', await until(ann, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on), null, 8000) && await until(ben, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said.on), null, 8000));
  await wait(800);
  await shots('1-furnace', ann, ben);
  await taps(ann);
  holds('a tap takes a pipe', await until(ann, () => window.walk.voyage.thing.has === 1, null, 9000), JSON.stringify(await thing(ann)));
  await stands(ann, 457.4, 304.2, 459.4, 306.6);
  holds('and shows the friend the bellows', await until(ben, () => window.walk.voyage.thing.wants?.does === 'pumps', null, 5000), JSON.stringify(await thing(ben)));
  const from = Date.now();
  await taps(ben);
  holds('one press of the friend\'s heats it for both', await until(ann, () => window.walk.voyage.thing.heat > 0.6, null, 7000), JSON.stringify(await thing(ann)));
  await shots('2-blown', ann, ben);
  holds('the glass is blown', await blows(ann, ben), `${((Date.now() - from) / 1000).toFixed(0)} s`);
  await stands(ann, 443.3, 303.6, 443.3, 305.4);
  await wait(500);
  await taps(ann);
  holds('and hung', await until(ann, () => window.walk.voyage.thing.hung.length === 1, null, 4000), JSON.stringify(await thing(ann)));
  holds('he sees it, in the colour of each', await until(ben, () => window.walk.voyage.thing.hung.length === 1 && window.walk.voyage.thing.hung[0].slice(0, 2).every((v) => v >= 0), null, 5000), JSON.stringify((await thing(ben)).hung));
  await wait(2000);
  await shots('3-hung', ann, ben);
  await ann.evaluate(() => Object.assign(window.walk.state, { t: 1, want: 1, hourTurn: window.walk.state.hourTurn + 1 }));
  await stands(ann, 450, 296, 452, 330);
  await stands(ben, 449, 262, 451, 330);
  await looks(ben, 0.02, 0.1);
  await wait(2500);
  await shots('4-dusk', ann, ben);
}

async function small() {
  const ann = await b.opens('', { name: 'ann', phone: true });
  ann.phone = true;
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await steers(ann, 0.06, Hill);
  await until(ann, () => window.walk.voyage.places['cone-landing']?.drawn, null, 60000);
  await steers(ann, 0.9, Hill);
  await until(ann, () => window.walk.key === 'cone-landing', null, 20000);
  await ann.evaluate(() => {
    clearInterval(window.steering);
    window.walk.voyage.keys.clear();
    window.walk.voyage.ways.wish.sets('cone-landing');
    window.walk.voyage.offAt = -99;
  });
  holds('with no hand on the oar she keeps on to the mole, and there is a sign on it before she is there', await until(ann, () => window.walk.voyage.shoreAt && !window.walk.voyage.shore, null, 40000), JSON.stringify((await facts(ann)).at));
  await shots('0-comes', ann);
  const in_ = await ann.evaluate(() => window.walk.voyage.shoreAt);
  if (in_) await ann.touchscreen.tap(...in_);
  holds('one touch on it brings her in and oneself ashore', await until(ann, () => !window.walk.voyage.on && window.walk.body.stands && window.walk.body.at[1] > 1.2, null, 30000), JSON.stringify((await facts(ann)).at));
  await aboard(ann, 0.3);
  await until(ann, () => window.walk.voyage.on === 'raft' && !window.walk.voyage.climb, null, 5000);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    if (!v.works) v.uses(true);
    v.ways.wish.goes = null;
    v.worker.postMessage({ castOff: true, puts: [...v.frame.world(437, 270), 165] });
    v.offAt = -99;
    v.sailedIn = true;
    v.comesIn();
    v.ways.wish.goes = null;
  });
  holds('from beside the mole a line brings her in', await until(ann, () => !window.walk.voyage.on && window.walk.body.stands && window.walk.body.at[1] > 1.2, null, 40000), JSON.stringify((await facts(ann)).at));
  await until(ann, () => window.walk.voyage.thing && window.walk.life, null, 20000);
  await stands(ann, 451.6, 282.4, 452.5, 284);
  await wait(800);
  await shots('1-pumice', ann);
  await taps(ann);
  holds('a tap takes a stone', await until(ann, () => window.walk.voyage.thing.has === 4, null, 4000), JSON.stringify(await thing(ann)));
  await looks(ann, Math.PI / 2, 0.1);
  await wait(300);
  await taps(ann);
  holds('and throws it', await until(ann, () => window.walk.voyage.thing.stones.length === 1 && !window.walk.voyage.thing.has, null, 4000));
  await wait(3500);
  await looks(ann, Math.PI / 2, -0.12);
  const [floats, level] = await ann.evaluate(() => {
    const t = window.walk.voyage.thing;
    const [x, y, z] = t.stoneAt(t.stones[0]), v = window.walk.voyage;
    return [y - v.heightFor(`stone ${t.stones[0].k}`, ...v.here.frame.world(x, z)), t.wet(t.stones[0].to)];
  });
  holds('it floats', level && Math.abs(floats) < 0.4, `${floats}`);
  await shots('2-floats', ann);
  await stands(ann, 449.2, 267, 447.6, 266);
  await wait(600);
  await shots('3-lamps', ann);
  await taps(ann);
  holds('a tap takes a red lamp', await until(ann, () => window.walk.voyage.thing.has === 3, null, 4000), JSON.stringify(await thing(ann)));
  for (let i = 0; i < 4 && (await thing(ann)).has; i++) {
    await taps(ann);
    await until(ann, () => !window.walk.voyage.thing.has, null, 7000);
  }
  holds('which hangs from the mast', await ann.evaluate(() => window.walk.voyage.ways.red.has(window.walk.voyage.raft)), JSON.stringify(await thing(ann)));
  holds('and she has her mast', await ann.evaluate(() => !window.walk.voyage.bare));
  await stands(ann, 450, 268, 450, 256);
  await ann.evaluate(() => Object.assign(window.walk.state, { t: 1, want: 1, hourTurn: window.walk.state.hourTurn + 1 }));
  await wait(2500);
  await shots('4-aboard', ann);
  await stands(ann, 456.2, 302.2, 456.4, 303.6);
  await wait(500);
  const from = Date.now();
  await taps(ann);
  await until(ann, () => window.walk.voyage.thing.has === 1, null, 4000);
  holds('one alone blows a float', await blows(ann), `${((Date.now() - from) / 1000).toFixed(0)} s; ${JSON.stringify(await thing(ann))}`);
  await shots('5-alone', ann);
  holds('who falls in beside the mole climbs out on it', await swum(ann), JSON.stringify((await facts(ann)).at));
}

async function later() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await steers(ann, 0.03);
  await until(ann, () => window.walk.key === 'home-village', null, 30000);
  await until(ann, () => window.walk.voyage.ways.seen?.ship, null, 20000);
  await stands(ann, 1330, 873.6, 1345, 876);
  await wait(400);
  await looks(ann, await ann.evaluate(() => {
    const { v: { lo, hi } } = window.walk.voyage.ways.seen.ship.isle, at = window.walk.body.at;
    return Math.atan2((lo[0] + hi[0]) / 2 - at[0], (lo[2] + hi[2]) / 2 - at[2]);
  }), 0.02);
  await shots('0-ship', ann);
  await ann.evaluate(() => Object.assign(window.walk.state, { t: 1.5, want: 1.5, hourTurn: window.walk.state.hourTurn + 1 }));
  await wait(2500);
  await shots('0-ship-dusk', ann);
  await looks(ann, 2.75, 0.06);
  await wait(500);
  await shots('0-mountain-dusk', ann);
  await ann.evaluate(() => Object.assign(window.walk.state, { t: 0, want: 0, hourTurn: window.walk.state.hourTurn + 1 }));
  await aboard(ann, 0.3);
  await lands(ann);
  await stands(ann, 450, 270, 450, 300);
  await until(ann, () => window.walk.voyage.thing, null, 8000);
  await ann.evaluate(() => {
    window.partyLine.leaves([2, 5, 2]);
    window.walk.voyage.ways.red.add(window.walk.voyage.raft);
  });
  await until(ann, () => window.walk.voyage.thing.hung.length === 1, null, 5000);
  const eve = await b.opens(ann.url().slice(b.at.length), { name: 'eve', phone: true });
  holds('who comes by the link reads where they are', await until(eve, () => /at the smoking mountain/.test(document.getElementById('first-line').textContent), null, 12000), (await facts(eve)).line);
  holds('and arrives beside them', await goes(eve, 'Eve') && (await facts(eve)).key === Hill);
  holds('with their raft at the mole, and its lamp', await until(eve, () => window.walk.voyage?.touched && window.walk.voyage.ways.red.has(window.walk.voyage.raft), null, 15000), JSON.stringify(await facts(eve)).slice(0, 300));
  holds('and the glass on the line', await until(eve, () => window.walk.voyage.thing?.hung.length === 1, null, 8000));
  await stands(eve, 450, 263, 450, 256);
  await wait(1500);
  await shots('1-found', eve);
  holds('home stands on the horizon from the mole', await until(eve, () => window.walk.voyage.here.far, null, 30000));
  await looks(eve, Math.PI, 0.02);
  await wait(500);
  await shots('2-home', eve);
}

async function agreed(captain, other, long = 1500) {
  await until(captain, () => window.walk.voyage.works || (window.walk.voyage.uses(true), false), null, 8000);
  const me = await captain.evaluate(() => window.walk.voyage.me);
  for (const p of [captain, other]) await p.evaluate(([me, long]) => {
    let since = performance.now();
    window.agrees = setInterval(() => {
      const { crew, mates } = window.walk.voyage;
      if (crew.captain !== me || mates.call(window.walk.voyage).length !== 1) since = performance.now();
      window.agreedOn = performance.now() - since > long;
    }, 50);
  }, [me, long]);
  for (let i = 0; i < 200 && !(await Promise.all([captain, other].map((p) => p.evaluate(() => window.agreedOn)))).every(Boolean); i++) await wait(100);
  for (const p of [captain, other]) await p.evaluate(() => clearInterval(window.agrees));
  const all = await Promise.all([captain, other].map((p) => p.evaluate(() => window.agreedOn)));
  if (!all.every(Boolean)) holds('both know who has the oar', false, JSON.stringify(all));
}

async function home() {
  const [ann, ben] = await pair(b), line = (p) => p.evaluate(() => {
    const h = window.walk.voyage.ways.home;
    return h && { has: h.has, on: window.walk.voyage.on, raft: window.walk.voyage.pose.at.map(Math.round), cargo: [...window.walk.voyage.ways.cargo], id: window.walk.voyage.raft, feet: h.place.body.stands, hung: h.hung, sign: h.signAt, at: h.at, stands: h.stands };
  }), cargo = (p) => p.evaluate(() => window.walk.voyage.ways.cargo.get(window.walk.voyage.raft)?.all ?? []);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await agreed(ann, ben);
  await lands(ann, ben);
  await stands(ann, 450, 262, 450, 256);
  await until(ann, () => window.walk.voyage.thing?.stones && window.walk.life, null, 20000);
  await ann.evaluate(() => window.walk.voyage.thing.sets({ has: 2, made: 5 }));
  await until(ann, () => window.walk.voyage.thing.alsoAt, null, 5000);
  await wait(500);
  await shots('1-two-ways', ann);
  const at = await ann.evaluate(() => window.walk.voyage.thing.alsoAt);
  await ann.mouse.click(...at);
  holds('a tap puts the glass aboard', await until(ann, () => window.walk.voyage.ways.cargo.size && !window.walk.voyage.thing.has, null, 9000), JSON.stringify(await cargo(ann)));
  holds('and the friend sees it there', await until(ben, () => window.walk.voyage.ways.cargo.get(window.walk.voyage.raft)?.all.length === 1, null, 5000), JSON.stringify(await cargo(ben)));
  await wait(1200);
  await shots('2-aboard', ann, ben);
  await aboard(ann, 0.3);
  await until(ann, () => window.walk.voyage.on === 'raft' && !window.walk.voyage.climb, null, 5000);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  for (const p of [ann, ben]) await p.evaluate(() => window.walk.voyage.brings('home-village'));
  for (const p of [ann, ben]) await until(p, () => window.walk.voyage.places['home-village']?.drawn, null, 40000);
  for (let i = 0; i < 3; i++) {
    await agreed(ann, ben);
    await steers(ann, 0.01, Hill);
    if ((await Promise.all([ann, ben].map((p) => until(p, () => window.walk.key === 'home-village', null, 12000)))).every(Boolean)) break;
  }
  holds('they are still on one raft', await until(ben, (raft) => window.walk.voyage.raft === raft, await ann.evaluate(() => window.walk.voyage.raft), 4000));
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, { dockHead: h, seaWay: s } = v.crossing.home;
    v.worker.postMessage({ puts: [h[0] + s[0] * 3.4, h[1] + s[1] * 3.4, 81] });
  });
  await until(ben, () => window.walk.voyage.dockFar < 12, null, 8000);
  await lets(ann);
  await wait(500);
  const [x, z] = await ann.evaluate(() => window.walk.voyage.frame.here(...window.walk.voyage.crossing.home.dockHead));
  await stands(ann, x - 1, z, x - 9, z - 1);
  holds('at home it is in the hand of whoever steps off', await until(ann, () => window.walk.voyage.ways.home?.has, null, 8000), JSON.stringify(await line(ann)));
  await wait(600);
  await shots('3-in-hand', ann, ben);
  await ann.mouse.click(...(await line(ann)).sign);
  holds('one tap walks along the dock and hangs it', await until(ann, () => window.walk.voyage.ways.home.hung.length === 1 && !window.walk.voyage.ways.home.has, null, 15000), JSON.stringify(await line(ann)));
  holds('the friend sees it on the line', await until(ben, () => window.walk.voyage.ways.home?.hung.length === 1, null, 6000), JSON.stringify(await line(ben)));
  holds('and no longer at the mast', await until(ann, () => !window.walk.voyage.ways.cargo.get(window.walk.voyage.raft)?.all.length, null, 3000) && await until(ben, () => !window.walk.voyage.ways.cargo.get(window.walk.voyage.raft)?.all.length, null, 3000), JSON.stringify([await line(ann), await line(ben)]));
  await stands(ben, x - 2, z, x - 9, z + 1.6);
  await wait(1500);
  await shots('4-hung', ann, ben);
  const eve = await b.opens(ann.url().slice(b.at.length), { name: 'eve', phone: true });
  await goes(eve, 'Eve');
  holds('and whoever comes later finds it there', await until(eve, () => window.walk.voyage?.ways?.home?.hung.length === 1, null, 40000), JSON.stringify([await line(eve), await facts(eve)]));
}

try {
  await { sails, fire, small, later, home }[part]();
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
