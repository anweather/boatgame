// The common world, played by unseen browsers on the real room server: the plain address leads everybody into the same world with one touch and says who is there; who comes later has a morning and a raft of their own, or goes straight to the others if they like; a raft that is full or gone leaves another; the hour is nobody's; a full world opens the next; a world of one's own stands below; the next day one is where one was. Usage: node tools/web-game/site/try-common.mjs <folder for pictures> [--part lands|rafts|full|back] (with no part, all, two at a time)
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, quiet, stands, wait } from './asea.mjs';
import { blind, browsed, goes, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Parts = ['lands', 'rafts', 'full', 'back'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = [];
  for (const some of [Parts.slice(0, 2), Parts.slice(2)]) all.push(...await Promise.all(some.map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r)))));
  process.exit(all.some(Boolean) ? 1 : 0);
}

const b = await browsed({ server: { late: 40, more: 15, worlds: mkdtempSync(join(tmpdir(), 'try-common-')), common: part === 'full' ? 2 : 8, limits: { wants: { least: 2, been: 1000, out: 86400e3 } } } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
}, small = { size: [480, 300], share: 0.3 };

const first = (p) => p.evaluate(() => {
  const seen = (id) => (document.getElementById(id).hidden || !document.getElementById(id).offsetHeight ? null : document.getElementById(id).innerText);
  return { line: seen('first-line'), go: seen('go'), beside: seen('beside'), fresh: seen('fresh'), picked: seen('picked'), name: !!document.getElementById('name').offsetHeight, worlds: document.querySelectorAll('#worlds > li').length };
}), state = (p) => p.evaluate(() => {
  const { walk } = window, { voyage: v, state: s, key, body } = walk;
  return { code: location.pathname.split('/').at(-1), key, on: v?.on ?? null, raft: v?.touched ? v.raft : 0, whole: v?.morning?.whole, done: v?.morning?.done, who: s.who, want: s.want, turn: s.hourTurn, friends: [...walk.together.friends.values()].filter((f) => !f.said?.own).length, mates: v?.mates().filter((o) => !o.said.own).length, body: body.at.map((n) => Math.round(n * 10) / 10), her: v ? [v.row[0], v.row[2]].map(Math.round) : null };
}), names = (p) => p.evaluate(() => document.getElementById('party-list').innerText);

async function lands() {
  const mia = await b.opens('', { name: 'mia', ...small });
  await until(mia, () => document.getElementById('go').textContent === 'Come in');
  const alone = await first(mia);
  holds('the plain address: nobody is there, one button, one name to give, and a world of my own below', alone.go === 'Come in' && alone.name && !alone.beside && /world of my own/.test(alone.fresh) && /Nobody/.test(alone.line), JSON.stringify(alone));
  holds('one touch and one is in', await goes(mia, 'Mia'));
  await wait(3000);
  const joe = await b.opens('', { name: 'joe', phone: true, scale: 2 });
  joe.phone = true;
  await until(joe, () => /Mia/.test(document.getElementById('first-line').textContent), null, 20000);
  const seen = await first(joe);
  holds('the next is told who is there', seen.line === 'Mia is there now.' && seen.go === 'Come in', JSON.stringify(seen));
  await shot(joe, join(folder, 'lands-first.png'));
  await goes(joe, 'Joe');
  await until(joe, () => window.walk.together.friends.size > 0, null, 15000);
  await wait(1000);
  const [a, c] = [await state(mia), await state(joe)];
  holds('both are in the same world, and see each other', a.code === c.code && a.friends === 1 && c.friends === 1, JSON.stringify([a, c]));
  holds('each is a figure of their own', a.who !== c.who, `${a.who} ${c.who}`);
  holds('two on the beach make one raft: neither is whole at once', !a.whole && !c.whole);
  await mia.evaluate(() => window.walk.voyage.morning.stood_());
  holds('what one has lashed the other has too', await until(joe, () => window.walk.voyage.morning.whole, null, 6000));
  await quiet(mia);
  await quiet(joe);
  await wait(1500);
  const [d, e] = [await state(mia), await state(joe)];
  holds('after the morning both have the hour of the clock', Math.abs(d.want - e.want) < 0.01 && d.turn === 1, `${d.want} ${e.want}`);
  await mia.evaluate(() => {
    const h = document.getElementById('hour');
    h.value = 1;
    h.dispatchEvent(new Event('input'));
  });
  await wait(1200);
  holds('nobody turns it, for others or themselves', Math.abs((await state(joe)).want - e.want) < 0.02 && Math.abs((await state(mia)).want - e.want) < 0.02);
  await blind(joe, false);
  await joe.click('#people');
  await wait(500);
  holds('the list says where one is and who is here', /Mia/.test(await names(joe)) && await joe.evaluate(() => /everybody/.test(document.getElementById('world-name').textContent) && document.getElementById('door').hidden));
  await joe.click('#party-list li:nth-child(2) .more');
  await wait(300);
  await shot(joe, join(folder, 'lands-list.png'));
  await joe.click('#party-list li:nth-child(2) button:has-text("Do not show")');
  await wait(800);
  holds('one can leave somebody unseen, for oneself alone', (await state(joe)).friends === 0 && (await state(mia)).friends === 1);
}

async function rafts() {
  const mia = await b.opens('', { name: 'mia', ...small });
  await goes(mia, 'Mia');
  await quiet(mia);
  await aboard(mia, 0.3);
  await mia.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.told[10] + 90, v.crossing.told[11] + 90, 40] });
  });
  await wait(4500);
  const joe = await b.opens('', { name: 'joe', ...small });
  await until(joe, () => !document.getElementById('beside').hidden, null, 20000);
  holds('one may go straight to them, or begin at the beach', /Straight to Mia, at sea/.test((await first(joe)).beside), JSON.stringify(await first(joe)));
  await goes(joe, 'Joe');
  await until(joe, () => window.walk.voyage.fleet.size > 0, null, 10000);
  await wait(1500);
  const c = await state(joe);
  holds('who comes when she has sailed has a morning of their own, not a raft that is gone', c.key === 'the-cay' && !c.on && !c.whole && !c.raft, JSON.stringify(c));
  await quiet(joe);
  await wait(800);
  const berth = await joe.evaluate(() => { const { voyage: v, body } = window.walk; return Math.hypot(v.pose.at[0] - body.at[0], v.pose.at[2] - body.at[2]); });
  holds('and a raft to be had when it is over', berth < 60, berth.toFixed(0));
  await aboard(joe, 0.3);
  await wait(1200);
  const [a, d] = [await state(mia), await state(joe)];
  holds('two rafts sail, each a number of her own', a.raft && d.raft && a.raft !== d.raft, `${a.raft} ${d.raft}`);
  const ann = await b.opens('', { name: 'ann', ...small });
  await until(ann, () => !document.getElementById('beside').hidden, null, 20000);
  await ann.fill('#name', 'Ann');
  await ann.click('#beside');
  await blind(ann);
  await until(ann, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null, 60000);
  const e = await state(ann);
  holds('straight to them is aboard, beside one of them', e.on === 'raft' && e.mates === 1 && [a.raft, d.raft].includes(e.raft), JSON.stringify(e));
  await quiet(ann);
  for (const p of [mia, joe]) await p.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    v.worker.postMessage({ castOff: true, puts: [x + 6, z + 6, 40] });
  });
  await Promise.all([mia, joe].map((p) => until(p, () => window.walk.key === 'home-village', null, 40000)));
  for (const p of [mia, joe]) await stands(p, 1326, 866, 1322, 854);
  await wait(1500);
  await mia.evaluate(() => window.walk.voyage.ways.home || 0);
  const m = await mia.evaluate(() => { const { voyage: v } = window.walk; Object.assign(v.mast ?? {}, { stamp: 3, ends: [[1320, 860], [1323.6, 857.5]] }); return !!v.mast; });
  holds('the long mast lies there', m);
  await mia.evaluate(() => (window.walk.voyage.mast.left = 299.5));
  holds('a mast left lying about is at its place again, for all', await until(joe, () => window.walk.voyage.mast && Math.hypot(window.walk.voyage.mast.ends[0][0] - 1322.4, window.walk.voyage.mast.ends[0][1] - 854.4) < 0.1, null, 8000));
  await joe.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    window.walk.body.set(...v.frame.here(x - v.crossing.home.seaWay[0] * 6, z - v.crossing.home.seaWay[1] * 6).toSpliced(1, 0, undefined));
  });
  for (const p of [mia, ann, joe]) await p.evaluate(() => {
    const { voyage: v } = window.walk;
    if (v.touched) v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 200, v.crossing.home.dockHead[1] + 200, 40] });
  });
  holds('where every raft has sailed off, another lies at the dock after a while', await until(joe, () => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    return !v.on && !v.touched && Math.hypot(v.row[0] - x, v.row[2] - z) < 12;
  }, null, 30000), JSON.stringify(await state(joe)));
}

async function full() {
  const all = [];
  for (const name of ['Mia', 'Joe']) {
    const p = await b.opens('', { name, ...small });
    await goes(p, name);
    all.push(p);
  }
  await wait(3500);
  const ann = await b.opens('', { name: 'ann', phone: true, scale: 2 });
  await until(ann, () => /full/.test(document.getElementById('first-line').textContent), null, 20000);
  const seen = await first(ann);
  holds('a full world says so, and the next is open', /first world is full/.test(seen.line) && seen.go === 'Come in', JSON.stringify(seen));
  await shot(ann, join(folder, 'full-first.png'));
  await goes(ann, 'Ann');
  await wait(1500);
  const [a, c] = [await state(all[0]), await state(ann)];
  holds('one lands in the second', a.code !== c.code && c.friends === 0, `${a.code} ${c.code}`);
  const link = await b.opens(`p/${a.code}`, { name: 'bob', ...small });
  holds('a link into a full common world leads into the next', await until(link, (code) => !location.pathname.endsWith(code) && window.walk?.state.walking, a.code, 40000), link.url());
}

async function back() {
  const mia = await b.opens('', { name: 'mia', ...small });
  await goes(mia, 'Mia');
  await quiet(mia);
  await aboard(mia, 0.3);
  await mia.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(mia, () => window.walk.key === 'home-village', null, 40000);
  await stands(mia, 1326, 866, 1322, 854);
  await wait(6500);
  const was = await state(mia), joe = await b.opens('', { name: 'joe', ...small });
  await goes(joe, 'Joe');
  await wait(6000);
  await mia.close({ runBeforeUnload: false });
  await b.again();
  const again = await b.opens('', { name: 'mia', as: mia, size: [390, 844], scale: 1 });
  await again.setViewportSize({ width: 390, height: 844 });
  await until(again, () => document.getElementById('go').textContent === 'Go on', null, 20000);
  await until(again, () => /Joe/.test(document.getElementById('first-line').textContent), null, 20000);
  const seen = await first(again);
  holds('the next day the common world is first, and says where one was and who is there', seen.go === 'Go on' && /in the village/.test(seen.picked) && /Joe is there now/.test(seen.line), JSON.stringify(seen));
  await shot(again, join(folder, 'back-first.png'));
  await goes(again);
  await wait(1500);
  const now = await state(again);
  holds('one stands where one stood, in the same world', now.code === was.code && now.key === was.key && Math.hypot(now.body[0] - was.body[0], now.body[2] - was.body[2]) < 0.6, JSON.stringify([was, now]));
  holds('with one\u2019s own morning behind one', now.done && now.whole);
  const own = await b.opens('', { name: 'own', as: again, ...small });
  await ready(own);
  await until(own, () => !document.getElementById('fresh').hidden);
  await own.click('#fresh');
  await blind(own);
  await until(own, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null, 60000);
  await wait(1000);
  holds('a world of my own is another, with nobody in it', (await state(own)).code !== now.code && (await state(own)).friends === 0);
  await wait(6000);
  await own.close({ runBeforeUnload: false });
  const last = await b.opens('', { name: 'last', as: again, size: [390, 844] });
  await last.setViewportSize({ width: 390, height: 844 });
  await until(last, () => document.querySelectorAll('#worlds > li').length === 1, null, 20000);
  holds('it stands below afterwards, the common one first', (await first(last)).worlds === 1 && (await first(last)).go === 'Go on', JSON.stringify(await first(last)));
  await shot(last, join(folder, 'back-own.png'));
}

try {
  await { lands, rafts, full, back }[part]();
} catch (e) {
  holds(`the story to its end: ${e.message.split('\n')[0]}`, false);
}
for (const s of b.said.slice(0, 12)) console.log('said', s.slice(0, 300));
await b.close();
process.exit(wrong.length || b.said.some((s) => /Error|is not/.test(s)) ? 1 : 0);
