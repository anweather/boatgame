// Coming back, played by unseen browsers on the real room server with a folder of its own: they play, close the page, the server is ended and begun again (as with every new version), and "the next day" they open the plain address. Each part is one story: ashore, aboard at sea, the raft half lashed, two friends who come back one after the other, and the first screen with several worlds, another phone and off the list. Usage: node tools/web-game/site/try-worlds.mjs <folder> [--part ashore | sea | lashed | friends | list] (all at once with none; a minute and a half)
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readdirSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, lets, pair, quiet, stands, steers, there, wait } from './asea.mjs';
import { atMenu, blind, browsed, facts, goes, moreOf, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Parts = ['ashore', 'sea', 'lashed', 'friends', 'list'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = [];
  for (const some of [Parts.slice(0, 3), Parts.slice(3)]) all.push(...await Promise.all(some.map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r)))));
  process.exit(all.some(Boolean) ? 1 : 0);
}

const worlds = mkdtempSync(join(tmpdir(), 'try-worlds-')), b = await browsed({ server: { late: 40, more: 15, worlds } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};

const stood = (p) => p.evaluate(() => {
  const { walk } = window, { voyage: v, state, body, key } = walk, near = (n) => Math.round(n * 10) / 10;
  return { key, on: v.on, at: (v.on ? v.feet() : body.at).map(near), her: [v.row[0], v.row[2]].map(near), raft: v.touched ? v.raft : 0, tied: v.tied, want: state.want, gone: Math.round(v.morning?.gone ?? -1), whole: v.morning?.whole, done: v.morning?.done, laid: v.morning?.beach.raft.LogsPlaced, gaps: v.morning?.beach.things.map((x) => (x.laid ? 1 : 0)).join(''), squall: !!v.trip?.[0], who: state.who, held: v.drift.of(v.me)?.k ?? null, rows: v.minds?.own.rows.map((r) => r.slice(1, 4).join()) ?? null, mast: v.mast ? v.mast.ends.map((e) => e.map(near)) : null, laidMasts: v.mast?.laid.length ?? 0 };
}), far = (a, b_) => Math.hypot(a[0] - b_[0], a.at(-1) - b_.at(-1));

async function leaves(p) {
  await wait(5200);
  const was = await stood(p);
  await p.close({ runBeforeUnload: false });
  return was;
}

async function nextDay(p, more = {}) {
  await b.again();
  const back = await b.opens('', { name: p.name, as: p, ...more });
  await ready(back);
  return back;
}

const cards = (p) => p.evaluate(() => ({ picked: document.getElementById('picked').hidden ? null : document.getElementById('picked').innerText, go: document.getElementById('go').textContent, rest: [...document.querySelectorAll('#worlds > li')].map((l) => l.innerText), fresh: !document.getElementById('fresh').hidden, line: document.getElementById('first-line').textContent }));

async function ashore() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  holds('whoever comes for the first time sees no list', !(await cards(ann)).picked && (await cards(ann)).go === 'Play');
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(ann, () => window.walk.key === 'home-village', null, 40000);
  await stands(ann, 1326, 866, 1322, 854);
  await until(ann, () => window.walk.voyage.minds?.hand && window.walk.voyage.mast?.line, null, 30000);
  await ann.evaluate(() => {
    const { voyage: v, state } = window.walk;
    v.minds.adds('rar', 'met');
    v.minds.adds('rar', 'carried', 'mast');
    v.minds.adds('zer', 'granted', 'company');
    Object.assign(v.mast, { stamp: 3, ends: [[1320, 860], [1323.6, 857.5]] });
    window.partyLine.leaves([state.who, 5]);
    document.getElementById('hour').value = 0.8;
    document.getElementById('hour').dispatchEvent(new Event('input'));
  });
  await wait(3000);
  await ann.evaluate(() => Object.assign(window.walk.voyage.mast, { stamp: 3, ends: [[1320, 860], [1323.6, 857.5]] }));
  const was = await leaves(ann);
  holds('the world is on the disk', readdirSync(worlds).some((f) => /\.json$/.test(f)));
  const back = await nextDay(ann), seen = await cards(back);
  await shot(back, join(folder, 'ashore-first.png'));
  holds('the plain address offers the last world, large', seen.picked && seen.go === 'Continue' && seen.fresh, JSON.stringify(seen));
  const from = Date.now();
  holds('one touch goes on', await goes(back), `${((Date.now() - from) / 1000).toFixed(1)} s`);
  await wait(3500);
  const now = await stood(back);
  console.log(JSON.stringify({ was, now }));
  holds('one stands where one stood', now.key === was.key && !now.on && far(now.at, was.at) < 0.6, `${was.at} and ${now.at}`);
  holds('the raft lies where she lay', far(now.her, was.her) < 3 && now.raft === was.raft, `${was.her} and ${now.her}`);
  holds('it is the hour it was', Math.abs(now.want - was.want) < 0.02, `${was.want} and ${now.want}`);
  await until(back, () => window.walk.voyage.minds?.hand, null, 20000);
  const { rows } = await stood(back);
  holds('Rar and Zer remember', ['rar,met,', 'rar,carried,mast', 'zer,granted,company'].every((r) => rows?.filter((x) => x === r).length === 1), JSON.stringify(rows));
  holds('the mast that was laid lies there, and the next where it was let go', await until(back, () => window.walk.voyage.mast?.laid.length === 1 && Math.hypot(window.walk.voyage.mast.ends[0][0] - 1320, window.walk.voyage.mast.ends[0][1] - 860) < 0.1, null, 12000), JSON.stringify((await stood(back)).mast));
  holds('one is the same figure', now.who === was.who);
  holds('and has all the signs of a morning that is past', now.done && now.whole);
  await shot(back, join(folder, 'ashore-back.png'));
  await atMenu(back);
  await back.click('#places-row button:has-text("next village")');
  await until(back, () => window.walk.key === 'near-village' && window.walk.state.walking, null, 40000);
  await wait(6500);
  const at = await back.evaluate(() => window.walk.body.at);
  await back.close();
  const third = await nextDay(back, { size: [640, 400] });
  holds('from the near village too one comes back to where one stood', await goes(third) && (await wait(800), true) && await third.evaluate(([x, , z]) => window.walk.key === 'near-village' && Math.hypot(window.walk.body.at[0] - x, window.walk.body.at[2] - z) < 0.7, at), JSON.stringify(at));
}

async function sea() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await quiet(ann);
  await aboard(ann, 0.3);
  await until(ann, () => window.walk.voyage.places['home-village']?.drawn, null, 40000);
  await until(ann, () => window.walk.voyage.minds?.hand?.mine, null, 30000);
  await steers(ann, 0.45);
  await wait(2500);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.drift.sets(3, 2, v.me);
    v.minds.hand.boards();
    v.ways.red.add(v.raft);
    v.ways.cargo.set(v.raft, { n: 1, all: [[2, 5]] });
  });
  await wait(1500);
  await lets(ann);
  const was = await leaves(ann), back = await nextDay(ann, { size: [640, 400] });
  await shot(back, join(folder, 'sea-first.png'));
  holds('one goes on', await goes(back));
  await wait(1500);
  const now = await stood(back);
  console.log(JSON.stringify({ was, now }));
  holds('aboard, where she was', now.on === 'raft' && far(now.her, was.her) < 25, `${was.her} and ${now.her}`);
  holds('with the thing in the hand', now.held === 3, String(now.held));
  holds('the red lamp and the glass are aboard', await back.evaluate(() => window.walk.voyage.ways.red.has(window.walk.voyage.raft) && window.walk.voyage.ways.cargo.get(window.walk.voyage.raft)?.all.length === 1));
  holds('Rar is aboard still, and with one', await until(back, () => window.walk.voyage.minds?.hand?.on === 'raft' && window.walk.voyage.minds.hand.comes && window.walk.voyage.minds.hand.friend?.at, null, 20000));
  holds('no first squall comes a second time', !now.squall);
  const looks = await back.evaluate(() => Math.abs(Math.atan2(Math.sin(window.walk.state.yaw - window.walk.voyage.pose.yaw), Math.cos(window.walk.state.yaw - window.walk.voyage.pose.yaw))));
  holds('looking ahead over the bow, as one who had the oar', looks < 0.3, looks.toFixed(2));
  await back.evaluate(() => window.walk.voyage.uses(true));
  holds('one can take the oar and sail on', await until(back, () => window.walk.voyage.mine.oar && Math.hypot(window.walk.voyage.row[7], window.walk.voyage.row[9]) > 0.7, null, 25000));
  await shot(back, join(folder, 'sea-back.png'));
  await back.evaluate(() => document.getElementById('back').click());
  await wait(4000);
  const ashoreNow = await stood(back), dry = await back.evaluate(() => window.walk.body.stands && !window.walk.body.swims && window.walk.body.at[1] > 0);
  holds('back to the start is dry land, with the raft beside it', !ashoreNow.on && dry && await back.evaluate(() => Math.hypot(window.walk.voyage.pose.at[0] - window.walk.body.at[0], window.walk.voyage.pose.at[2] - window.walk.body.at[2]) < 45), JSON.stringify([ashoreNow.key, ashoreNow.at, ashoreNow.her]));
  await b.again();
  holds('a new version of the server in the middle of it: the line comes back, and it is kept on', await until(back, () => window.partyLine.state === 'in' && window.partyLine.world?.crew, null, 20000) && await (async () => { await wait(9000); const { played } = JSON.parse(readFileSync(join(worlds, readdirSync(worlds).find((f) => f.endsWith('.json'))), 'utf8')); return Date.now() - played < 7000; })());
}

async function lashed() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await ann.evaluate(() => {
    const { voyage: v, state, body } = window.walk, { morning: m } = v;
    Object.assign(state, { wakes: null, rises: null, low: 1.6 });
    m.up = true;
    let n = 0;
    m.beach.things.forEach((x, i) => x.kind === 1 && n < 1 && (n++, m.laysTheirs(x, i)));
    body.set(158, undefined, 181);
    state.high = body.at[1];
  });
  await wait(3500);
  const was = await leaves(ann), back = await nextDay(ann, { size: [640, 400] });
  holds('one goes on', await goes(back));
  await wait(1500);
  const now = await stood(back);
  console.log(JSON.stringify({ was, now }));
  holds('the logs that were lashed are, and no more', now.laid === was.laid && now.laid > 0 && !now.whole && now.gaps === was.gaps, `${was.gaps} and ${now.gaps}`);
  holds('one stands, where one stood', far(now.at, was.at) < 0.7 && await back.evaluate(() => !window.walk.state.wakes), `${was.at} and ${now.at}`);
  holds('the morning went on from its minute', now.gone >= was.gone - 6 && now.gone < was.gone + 12, `${was.gone} and ${now.gone}`);
  await shot(back, join(folder, 'lashed-back.png'));
}

async function friends() {
  const [ann, ben] = await pair(b), link = ann.url();
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await there(ann, ben);
  await stands(ann, 1326, 866, 1322, 854);
  await wait(9000);
  const bens = await leaves(ben), anns = await leaves(ann), benBack = await nextDay(ben, { phone: true }), seen = await cards(benBack);
  await shot(benBack, join(folder, 'friends-first.png'));
  holds('the friend finds the world in the list, by the plain address, with who else is in it', /With|playing now/.test(seen.picked ?? ''), JSON.stringify(seen));
  holds('and goes on', await goes(benBack));
  await wait(2500);
  const benNow = await stood(benBack);
  console.log(JSON.stringify({ bens, benNow, anns }));
  holds('aboard, for the raft lies where he was', benNow.on === 'raft' && far(benNow.her, bens.her) < 6, `${bens.her} and ${benNow.her}`);
  await wait(4500);
  const annBack = await b.opens('', { name: 'ann', as: ann, size: [640, 400] });
  await ready(annBack);
  await until(annBack, () => /playing now/.test(document.getElementById('picked').innerText), null, 12000);
  const annSees = await cards(annBack);
  await shot(annBack, join(folder, 'friends-there.png'));
  holds('the other sees on the first screen who is there now', /Ben is playing now/.test(annSees.picked ?? ''), JSON.stringify(annSees.picked));
  holds('and comes too', await goes(annBack));
  await wait(3500);
  const annNow = await stood(annBack), benThen = await stood(benBack);
  console.log(JSON.stringify({ annNow, benThen }));
  holds('where she stood, not where he is', !annNow.on && far(annNow.at, anns.at) < 0.8, `${anns.at} and ${annNow.at}`);
  holds('one raft for both', annNow.raft === benThen.raft && far(annNow.her, benThen.her) < 3, `${annNow.raft} ${annNow.her}, ${benThen.raft} ${benThen.her}`);
  holds('they see each other', await until(annBack, () => [...window.walk.together.friends.values()].some((f) => f.at && f.said?.me && !f.said.own), null, 8000) && await until(benBack, () => [...window.walk.together.friends.values()].some((f) => f.at && !f.said?.own), null, 8000));
  const cy = await b.opens(link.slice(b.at.length), { name: 'cy', size: [640, 400] });
  await until(cy, () => document.getElementById('go').textContent === 'Join', null, 12000);
  holds('the old link still leads there, for somebody new too', (await facts(cy)).go === 'Join', (await facts(cy)).line);
  await shot(annBack, join(folder, 'friends-back.png'));
}

async function list() {
  const ann = await b.opens('', { name: 'ann', phone: true, scale: 2 });
  await goes(ann);
  await quiet(ann);
  await wait(9000);
  await leaves(ann);
  const two = await nextDay(ann, { phone: true, scale: 2 });
  await moreOf(two);
  await two.click('#fresh');
  holds('a new world is one touch, and begins at the beginning', await until(two, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone') && !!window.walk.state.wakes, null, 60000));
  holds('and nobody there knows one', await until(two, () => window.partyLine.world && !window.partyLine.world.mine && !window.partyLine.world.rows.length, null, 8000));
  await quiet(two);
  await wait(9000);
  await leaves(two);
  const three = await nextDay(two, { phone: true, scale: 2 });
  await moreOf(three);
  const seen = await cards(three);
  await shot(three, join(folder, 'list.png'));
  holds('both worlds are in the list', seen.picked && seen.rest.length === 1, JSON.stringify(seen));
  await three.click('#picked .more');
  await three.click('#picked .does button:has-text("Rename world")');
  await three.keyboard.type('Two Gulls');
  await three.click('#called .main');
  holds('a name is typed at once and stands', await until(three, () => /^Two Gulls/.test(document.getElementById('picked').innerText), null, 12000));
  await three.click('#picked .does button:has-text("another device")');
  await until(three, () => document.getElementById('lent-word').textContent.length > 7, null, 8000);
  await shot(three, join(folder, 'another-phone.png'));
  const word = await three.evaluate(() => document.getElementById('lent-word').textContent.replace(' ', ''));
  const other = await b.opens(`#${word}`, { name: 'other phone', phone: true });
  holds('the other phone has the world by the word alone', await until(other, () => !document.getElementById('picked').hidden, null, 12000), JSON.stringify(await cards(other)));
  holds('and goes on in it', await goes(other));
  await other.close();
  const late = await b.opens(`#${word}`, { name: 'late', phone: true });
  holds('the word is good once', await until(late, () => /expired/.test(document.getElementById('first-line').textContent), null, 12000));
  await three.click('#lent-shut');
  const first = seen.rest[0].split('\n')[0];
  await moreOf(three);
  await three.click('#worlds > li .opens');
  holds('one touch on another world goes there', await until(three, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null, 60000) && await three.evaluate((n) => document.getElementById('world-name').textContent === n || document.getElementById('menu').click() || document.getElementById('world-name').textContent === n, first), first);
  await wait(500);
  await shot(three, join(folder, 'who-is-here.png'));
  await leaves(three);
  const four = await nextDay(three, { phone: true, scale: 2 });
  await four.click('#picked .more');
  await four.click('#picked .does button:has-text("Delete world")');
  await shot(four, join(folder, 'take-off.png'));
  await four.click('#picked .does button:has-text("Delete")');
  await until(four, () => document.querySelectorAll('#worlds > li').length === 0 && !document.getElementById('picked').hidden, null, 15000);
  holds('off the list, and the other world is left', !(await cards(four)).rest.length && !!(await cards(four)).picked, JSON.stringify(await cards(four)));
  await wait(500);
  holds('and off the disk, for nobody else had it', new Set(readdirSync(worlds).map((f) => f.slice(0, 6))).size === 1, readdirSync(worlds).join(' '));
}

try {
  await { ashore, sea, lashed, friends, list }[part]();
} catch (e) {
  wrong.push(e.message);
  console.error(`NO  ${part}: ${e.stack}`);
}
const said = b.said.filter((s) => !/net::ERR|WebSocket/.test(s));
if (said.length) console.log(`${part} said:\n  ${[...new Set(said)].slice(0, 12).join('\n  ')}`);
await b.close();
process.exit(wrong.length ? 1 : 0);
