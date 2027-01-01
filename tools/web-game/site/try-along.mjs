// Whoever sails along, tried by two unseen phones on the real room server with a bad line. `bow`: who comes aboard second is set down at the bow looking ahead, one touch leads to the mast, to the sail and back, and the sail lets that one's own eye through and nobody else's. `reef`: the row of pale water is seen from the bow, a finger rested on its gap is a mark at the oar, and over it she scrapes and is slow. `gap`: steered for the gap she goes through. `gust`: a dark patch is seen, pointed to and sailed into, and she runs. `sail`: how much faster she goes with a second hand at the rope. `mast`: when it falls each can ask the other by one touch, and both row. `minutes`, by its name alone: one crossing, a picture of both screens every twenty seconds, on this site or an older one. The reef and the mast are played as on the first crossing, where the page is otherwise silent. Usage: node tools/web-game/site/try-along.mjs <folder> [--part bow | reef | gap | gust | sail | mast | minutes] [--site <a made site>]
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, helm, quiet, wait } from './asea.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = resolve(args[0]), after = (k) => (args.includes(k) ? args[args.indexOf(k) + 1] : null), part = after('--part'), Parts = ['bow', 'reef', 'gap', 'gust', 'sail', 'mast'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const left = [...Parts], codes = [];
  await Promise.all([0, 1].map(async () => {
    for (let p; (p = left.shift()); ) codes.push(await new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r)));
  }));
  process.exit(codes.some(Boolean) ? 1 : 0);
}

const b = await browsed({ folder: after('--site') ? resolve(after('--site')) : undefined, server: { late: 75, more: 25 } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more === '' ? '' : ` (${more})`}`);
  if (!fine) wrong.push(what);
}, shots = async (name, ...pages) => {
  for (const p of pages) await shot(p, join(folder, `${part}-${name}-${p.name}.png`));
}, says = (p) => p.evaluate(() => {
  const { voyage: v, state } = window.walk, off = state.yaw - v.pose.yaw;
  return { place: v.along?.place ?? null, how: v.how, local: v.local.map((x) => Math.round(x * 100) / 100), works: v.works, off: Math.abs(Math.atan2(Math.sin(off), Math.cos(off))), soft: v.along?.soft ?? 0, sign: v.morning.signIs, offers: v.along?.offered ?? null, at: v.along?.at ?? null, signAt: v.morning.signAt, pace: Math.hypot(v.row[7], v.row[9]), drawn: v.drawn, scrapes: v.scrapes, hint: document.getElementById('hint').textContent };
}), touches = async (p, what) => {
  const found = await until(p, (w) => (window.walk.voyage.along.offered === w && window.walk.voyage.along.at) || window.walk.voyage.morning.signIs === w, what, 6000), { offers, at, signAt } = await says(p);
  if (found) await p.touchscreen.tap(...(offers === what ? at : signAt));
  return found;
};

const steers = (p, far) => p.evaluate(([h, far]) => {
  const { voyage: v } = window.walk, home = v.crossing.home.dockHead, cay = v.crossing.told.slice(10, 12), l = Math.hypot(cay[0] - home[0], cay[1] - home[1]), at = home.map((x, i) => x + ((cay[i] - x) * far) / l), by = new Function(`return (${h})`)();
  if (!v.works) v.uses(true);
  v.casts();
  v.worker.postMessage({ leg: 0, castOff: true, puts: [...at, (Math.atan2(home[0] - at[0], home[1] - at[1]) * 180) / Math.PI] });
  window.steering = setInterval(() => by(home), 50);
}, [helm.toString(), far]);

async function two(far, first = false) {
  const ann = await b.opens('', { name: 'ann', phone: true });
  await goes(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true });
  await goes(ben, 'Ben');
  await Promise.all([ann, ben].map(quiet));
  await aboard(ann, 0.3);
  await until(ben, () => window.walk.voyage.touched || window.walk.voyage.fleet.size, null, 8000);
  await aboard(ben, -0.4);
  await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000);
  for (const p of [ann, ben]) await p.evaluate(() => (window.walk.voyage.morning.met = { v: null, t: 60 }));
  await steers(ann, far);
  await until(ben, () => Math.abs(window.walk.voyage.dockFar - 660) > 40, null, 8000);
  await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000);
  if (first) for (const p of [ann, ben]) await p.evaluate(() => Object.assign(window.walk.voyage.morning, { done: false, met: null }));
  return [ann, ben];
}

async function bow() {
  const [ann, ben] = await two(600);
  holds('the second one is set down at the bow', await until(ben, () => window.walk.voyage.along.place === 'bow', null, 8000));
  await wait(1500);
  const at = await says(ben);
  holds('sitting, before the sail, looking ahead', at.how === 2 && at.local[2] > 1.4 && at.off < 0.35, JSON.stringify(at));
  await shots('1-second', ann, ben);
  holds('one touch leads to the mast', await touches(ben, 'look') && await until(ben, () => window.walk.voyage.along.place === 'look', null, 5000));
  await wait(1200);
  const mast = await says(ben);
  holds('there the sail lets one\u2019s own eye through, and not hers at the oar', mast.soft > 0.6 && (await says(ann)).soft === 0, mast.soft.toFixed(2));
  await shots('2-mast', ann, ben);
  holds('one touch leads back to the bow', await touches(ben, 'bow') && await until(ben, () => window.walk.voyage.along.place === 'bow', null, 5000));
  await wait(600);
  holds('one touch leads to the sail', await touches(ben, 'tends') && await until(ben, () => window.walk.voyage.mine.sheet && !window.walk.voyage.mine.oar, null, 5000));
  await wait(1800);
  holds('and she at the oar has the oar alone', await ann.evaluate(() => window.walk.voyage.mine.oar && !window.walk.voyage.mine.sheet));
  await shots('3-sail', ann, ben);
  holds('one touch leads from there to the bow, and she has the rope again', await touches(ben, 'bow') && await until(ben, () => window.walk.voyage.along.place === 'bow', null, 5000) && await until(ann, () => window.walk.voyage.mine.sheet, null, 5000));
  holds('she reads how to let the oar go once her thumbs rest', await until(ann, () => window.walk.voyage.along.offered === 'letsgo', null, 1) || await ann.evaluate(() => (clearInterval(window.steering), window.walk.voyage.keys.clear())) || await until(ann, () => window.walk.voyage.along.offered === 'letsgo', null, 6000));
  await shots('4-lets-go', ann);
  await ann.touchscreen.tap(...(await says(ann)).at);
  holds('both read that nobody has it, and the wheel is there to take', await until(ben, () => /No one is steering/.test(document.getElementById('hint').textContent) || window.walk.voyage.mine.oar, null, 6000));
  await ben.evaluate(() => !window.walk.voyage.mine.oar && window.walk.voyage.uses(true));
  holds('he steers, and she is set down at the bow', await until(ann, () => window.walk.voyage.along.place === 'bow', null, 8000) && await ben.evaluate(() => window.walk.voyage.mine.oar));
  await shots('5-changed', ann, ben);
}

async function reef() {
  const [ann, ben] = await two(530, true), off = () => {
    const { voyage: v } = window.walk, r = v.reefs[0];
    return Math.hypot(r.at[0] - v.row[0], r.at[1] - v.row[2]);
  };
  await until(ben, () => window.walk.voyage.along.place === 'bow', null, 8000);
  await ben.evaluate(() => (window.walk.voyage.along.sat = 1e9));
  for (const far of [120, 70]) {
    await until(ann, `(${off})() < ${far}`, null, 60000);
    await shots(`1-at-${far}`, ann, ben);
  }
  holds('and is named to whoever sits there', await until(ben, () => window.walk.voyage.taught.has('the-cay'), null, 4000));
  await ben.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.frame.here(...v.reefs[0].gap), p = v.shownAt([x, 0, z]);
    v.pointsTo(...p);
  });
  holds('the gap pointed to from the bow is a mark at the oar', await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own && Math.hypot(m.world[0] - window.walk.voyage.reefs[0].gap[0], m.world[1] - window.walk.voyage.reefs[0].gap[1]) < 6), null, 6000));
  await shots('2-pointed', ann, ben);
  await ann.evaluate((h) => {
    const { voyage: v } = window.walk, by = new Function(`return (${h})`)();
    clearInterval(window.steering);
    window.steering = setInterval(() => by(!window.met ? v.reefs[0].at : v.crossing.home.dockHead), 50);
    setInterval(() => (window.met ||= v.scrapes), 50);
  }, helm.toString());
  const before = (await says(ann)).pace, met = await until(ann, () => window.walk.voyage.scrapes, null, 60000);
  holds('sailed at the white water she scrapes over it', met);
  await wait(2500);
  const slow = await says(ann);
  holds('and is slow, and both read why', slow.pace < before * 0.65 && /on the rocks/.test((await says(ben)).hint), `${before.toFixed(1)} to ${slow.pace.toFixed(1)} m/s, ${(await says(ben)).hint}`);
  await shots('3-over', ann, ben);
  const from = Date.now();
  holds('and comes off by herself', await until(ann, () => !window.walk.voyage.scrapes, null, 60000), `${((Date.now() - from) / 1000 + 2.5).toFixed(0)} s`);
}

const throughTheGap = (h) => {
  const { voyage: v } = window.walk, by = new Function(`return (${h})`)(), home = v.crossing.home.dockHead, [r] = v.reefs, l = Math.hypot(r.at[0] - home[0], r.at[1] - home[1]), out = r.at.map((x, i) => (x - home[i]) / l), past = r.gap.map((x, i) => x - out[i] * 25);
  clearInterval(window.steering);
  Object.assign(window, { scraped: false, nearest: 99 });
  window.steering = setInterval(() => {
    window.scraped ||= v.scrapes;
    window.nearest = Math.min(window.nearest, Math.hypot(v.row[0] - r.gap[0], v.row[2] - r.gap[1]));
    by(v.dockFar > l + 6 ? r.gap : v.dockFar > l - 16 ? past : home);
  }, 50);
};

async function gust() {
  const [ann, ben] = await two(370);
  await until(ben, () => window.walk.voyage.along.place === 'bow', null, 8000);
  await ben.evaluate(() => window.walk.voyage.taught.add('the bow'));
  await ann.evaluate((h) => {
    const { voyage: v } = window.walk, by = new Function(`return (${h})`)();
    clearInterval(window.steering);
    window.steering = setInterval(() => {
      const [near] = [...(v.puffs ?? [])].filter((p) => p[3] > 0.3).sort((p, q) => Math.hypot(p[0] - v.row[0], p[1] - v.row[2]) - Math.hypot(q[0] - v.row[0], q[1] - v.row[2]));
      by(near ?? v.crossing.home.dockHead);
    }, 50);
  }, helm.toString());
  const ahead = (p) => until(p, () => {
    const { voyage: v } = window.walk, l = Math.hypot(v.row[7], v.row[9]);
    return (window.puff = (v.puffs ?? []).find(([x, z, , much]) => much > 0.8 && Math.hypot(x - v.row[0], z - v.row[2]) < 110 && ((x - v.row[0]) * v.row[7] + (z - v.row[2]) * v.row[9]) / l / Math.hypot(x - v.row[0], z - v.row[2]) > 0.8));
  }, null, 60000);
  holds('a gust comes in sight ahead', await ahead(ben));
  await shots('1-seen', ann, ben);
  await ben.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = window.puff, [a, b] = v.frame.here(x, z);
    v.pointsTo(...v.shownAt([a, 0, b]));
  });
  holds('and is a mark at the oar', await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own), null, 6000));
  await shots('2-pointed', ann, ben);
  holds('steered for it she runs, and both read why', await until(ann, () => window.walk.voyage.puffed > 0.5, null, 60000) && await until(ben, () => /Strong wind!/.test(document.getElementById('hint').textContent), null, 5000), `${(await says(ann)).pace.toFixed(1)} m/s, ${(await says(ben)).hint}`);
  await shots('3-in-it', ann, ben);
}

async function gap() {
  const [ann] = await two(500);
  await ann.evaluate(throughTheGap, helm.toString());
  await until(ann, () => window.walk.voyage.dockFar < 380, null, 90000);
  const { scraped, nearest } = await ann.evaluate(() => ({ scraped: window.scraped, nearest: window.nearest }));
  holds('steered for the gap from ninety metres off she goes through untouched', !scraped, `${nearest.toFixed(1)} m from its middle`);
}

const stills = (pages) => Promise.all(pages.map((p) => p.evaluate(() => window.walk.voyage.worker.postMessage({ noGusts: true })))), pacesOf = (ann) => async () => {
    await wait(9000);
    const from = await ann.evaluate(() => [window.walk.voyage.row[0], window.walk.voyage.row[2], window.walk.voyage.time]);
    await wait(11000);
    const to = await ann.evaluate(() => [window.walk.voyage.row[0], window.walk.voyage.row[2], window.walk.voyage.time]);
    return Math.hypot(to[0] - from[0], to[1] - from[1]) / (to[2] - from[2]);
  };

async function sail() {
  const [ann, ben] = await two(380), paces = pacesOf(ann);
  await stills([ann, ben]);
  const alone = await paces();
  await touches(ben, 'tends');
  await until(ben, () => window.walk.voyage.mine.sheet, null, 5000);
  await ben.evaluate(() => (window.trims = setInterval(() => {
    const { voyage: v } = window.walk, off = v.row[29] - v.row[17];
    for (const [k, on] of [['KeyW', off > 3], ['KeyS', off < -3]]) on ? v.keys.add(k) : v.keys.delete(k);
  }, 50)));
  const both = await paces();
  await shots('1-together', ann, ben);
  holds('with a second hand at the rope she is drawn harder (how much is the sums\u2019 to say: along.test.mjs; the sea alone moves her pace by a third)', (await says(ann)).drawn > 0.9 && (await says(ben)).drawn > 0.9, `${alone.toFixed(2)} and ${both.toFixed(2)} m/s, ${Math.round((both / alone - 1) * 100)}% more`);
  holds('and it is seen on the rope\u2019s own sign', await ben.evaluate(() => document.getElementById('has-right').classList.contains('well')));
}

async function mast() {
  const [ann, ben] = await two(390, true);
  await stills([ann, ben]);
  await until(ben, () => window.walk.voyage.along.place === 'bow', null, 8000);
  await ann.evaluate(() => {
    clearInterval(window.steering);
    window.walk.voyage.keys.clear();
    window.walk.voyage.worker.postMessage({ breaks: true });
  });
  for (const p of [ann, ben]) holds(`${p.name} sees that the mast is gone`, await until(p, () => window.walk.voyage.morning.mastless, null, 8000));
  for (const p of [ann, ben]) holds(`${p.name} reads what to do, on the first crossing too`, await until(p, () => /mast is gone/.test(document.getElementById('hint').textContent), null, 4000));
  await wait(1500);
  await shots('1-gone', ann, ben);
  for (const p of [ann, ben]) holds(`${p.name} has the oars to take before anything else`, await p.evaluate(() => window.walk.voyage.morning.ring.mark === 'oars'));
  holds('one touch asks the other to row', await until(ben, () => window.walk.voyage.along.offered === 2, null, 6000));
  await ben.touchscreen.tap(...(await says(ben)).at);
  holds('who reads it', await until(ann, () => [...document.querySelectorAll('.looks span')].some((e) => /you row!/.test(e.textContent)), null, 6000));
  await shots('2-asked', ann, ben);
  await ann.evaluate(() => window.walk.voyage.morning.takes());
  await ann.evaluate(() => (window.walk.voyage.morning.pulls = { oar: { id: 77, x0: 90, y0: 700, x: 90, y: 640, far: 60, at: 0 } }));
  const paces = pacesOf(ann), one = await paces();
  await ben.evaluate(() => {
    window.walk.voyage.morning.takes();
    window.walk.voyage.morning.pulls = { oar: { id: 77, x0: 90, y0: 700, x: 90, y: 640, far: 60, at: 0 } };
  });
  const both = await paces();
  await shots('3-both-row', ann, ben);
  holds('and both row, side by side, and she is drawn harder', (await says(ann)).drawn > 0.9, `${one.toFixed(2)} and ${both.toFixed(2)} m/s`);
}

async function minutes() {
  const [ann, ben] = await two(560), far = () => ann.evaluate(() => window.walk.voyage.dockFar), from = Date.now(), now = await ben.evaluate(() => !!window.walk.voyage.along);
  let pointed = !now, tends = !now;
  await ben.evaluate(() => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw, pitch: 0 }));
  for (let k = 0; k < 14 && (await far()) > 30; k++) {
    const at = await far();
    if (!pointed && at < 510) {
      pointed = true;
      await ben.evaluate(() => {
        const { voyage: v } = window.walk, [x, z] = v.frame.here(...v.reefs[0].gap);
        v.pointsTo(...v.shownAt([x, 0, z]));
      });
      await ann.evaluate(throughTheGap, helm.toString());
    }
    if (!tends && at < 395) tends = await touches(ben, 'tends');
    await shots(`${String(k).padStart(2, '0')}-${Math.round((Date.now() - from) / 1000)}s-${Math.round(at)}m`, ann, ben);
    await wait(17000);
  }
  holds('they came to the dock', (await far()) < 60, `${((Date.now() - from) / 1000).toFixed(0)} s, ${Math.round(await far())} m off`);
}

await ({ bow, reef, gap, gust, sail, mast, minutes })[part]().catch((e) => holds(e.message.slice(0, 300), false));
for (const s of new Set(b.said)) holds(s.slice(0, 300), false);
await b.close();
process.exit(wrong.length ? 1 : 0);
