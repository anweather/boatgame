// The web game heard, played by two unseen browsers over the real server with a folder to keep things in. Part `told`: one on a computer makes the party and sails, a friend joins on a phone, the squall comes, they land, somebody greets them, the question is asked, both answer, and both leave; the folder is then read as the one who makes the game reads it, and looked through for names, codes and addresses. Part `out`: the maker puts the friend out, who reads one plain line and cannot come back by the link, in the same browser or as somebody new, until it is opened. Usage: node tools/web-game/site/try-told.mjs <folder for pictures and what was so> [--part told|out (one alone; both side by side when none is named)]
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Hears } from '../server/hears.mjs';
import { pageOf, readIn } from '../server/heard.mjs';
import { browsed, facts, goes, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null;
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = await Promise.all(['told', 'out'].map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), folder, '--part', p], { stdio: 'inherit' }).on('exit', r))));
  process.exit(all.some(Boolean) ? 1 : 0);
}

const keeps = mkdtempSync(join(tmpdir(), 'heard-')), heard = new Hears(keeps), done = [], wait = (ms) => new Promise((r) => setTimeout(r, ms));
await heard.begins();
const b = await browsed({ server: { late: 40, more: 20, heard } }), holds = (what, fine, more = '') => {
  done.push(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  console.log(done.at(-1));
};
const shots = (name, ...pages) => Promise.all(pages.map((p) => shot(p, join(folder, `${part}-${name}-${p.name}.png`)))), line = (p) => p.evaluate(() => document.getElementById('first-line').textContent), news = (p, what) => until(p, (w) => document.getElementById('news').textContent.includes(w), what, 8000), pathOf = (p) => p.url().slice(b.at.length);
const reads = async (p, what) => until(p, (w) => document.getElementById('first-line').textContent === w, what, 12000);
const sums = async () => (await heard.queues(() => heard.writes()), readIn(keeps).sums), sum = (all, start) => [...all].filter(([k]) => k.startsWith(start)).reduce((n, [, v]) => n + v, 0);
const hides = (p, hidden) => p.evaluate((h) => {
  Object.defineProperty(document, 'hidden', { configurable: true, get: () => h });
  document.dispatchEvent(new Event('visibilitychange'));
}, hidden);
const up = (p) => p.evaluate(() => {
  const { voyage: v, state } = window.walk;
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  if (v.morning) v.morning.up = true;
});

async function toldPart() {
  const ann = await b.opens('?minds=0', { name: 'ann', size: [640, 400], scale: 2 });
  await goes(ann);
  await up(ann);
  await wait(1800);
  await ann.evaluate(() => {
    const { beach } = window.walk.voyage.morning;
    for (const x of beach.things) if (beach.raft.Lay(x.kind)) x.laid = true;
  });
  await until(ann, () => window.walk.voyage.morning.whole, null, 8000);
  await wait(800);
  await hides(ann, true);
  await wait(500);
  await hides(ann, false);
  const beach = await sums();
  holds('put away on the beach, she is one person who made the raft and stopped there', sum(beach, 'reached/woke') === 1 && sum(beach, 'reached/raft') === 1 && sum(beach, 'stopped/') === 1 && sum(beach, 'stopped/raft') === 1);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = 150 / Math.hypot(told[10] - hx, told[11] - hz);
    v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    Object.assign(v, { climb: null, local: [0.3, 0.02, -1.3] });
    v.uses();
    v.worker.postMessage({ puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
  });
  const path = pathOf(ann), ben = await b.opens(`${path}?minds=0`, { name: 'ben', phone: true, scale: 2 });
  holds('a friend comes aboard on a phone', await goes(ben, 'Benedict') && (await facts(ben)).on === 'raft');
  holds('the squall takes the mast', await until(ann, () => window.walk.voyage.morning.mastless, null, 45000) && await until(ben, () => window.walk.voyage.morning.mastless, null, 8000));
  await ben.waitForTimeout(1500);
  for (const p of [ann, ben]) await until(p, () => window.walk.key === 'home-village' && window.walk.voyage.places['home-village']?.drawn, null, 30000);
  await wait(1200);
  for (const p of [ann, ben]) await p.evaluate(() => {
    const { voyage: v } = window.walk, { body } = v.here, [x, z] = v.frame.here(...v.crossing.home.dockHead);
    v.stops();
    v.morning.lets();
    body.set(x - 2 - Math.random(), 1.4, z);
    v.leaves([...body.at]);
    window.walk.state.yaw = -Math.PI / 2;
  });
  await until(ben, () => window.walk.life?.all.some((v) => v.last), null, 15000);
  await wait(1500);
  for (const p of [ann, ben]) await p.evaluate(() => {
    const { life, body, state, voyage: v } = window.walk, near = (o) => Math.hypot(o.last[0] - body.at[0], o.last[2] - body.at[2]), one = life.all.filter((o) => !o.way && o.last && (o.kind === 'stand' || o.kind === 'keep')).sort((a, b) => near(a) - near(b))[0];
    body.set(one.last[0] + 2 * Math.sin(one.figure.yaw), one.last[1] + 0.3, one.last[2] + 2 * Math.cos(one.figure.yaw));
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(one.last[0] - body.at[0], one.last[2] - body.at[2]), pitch: 0 });
    const waves = setInterval(() => (v.morning.met ? clearInterval(waves) : v.morning.greets >= 0 && state.waves++), 900);
  });
  holds('they come ashore, wave, and somebody greets them', await until(ann, () => !!window.walk.voyage.morning.met, null, 15000) && await until(ben, () => !!window.walk.voyage.morning.met, null, 15000));
  for (const p of [ann, ben]) await p.evaluate(() => (window.walk.voyage.mast.done = true));
  const asked = await Promise.all([ann, ben].map((p) => until(p, () => document.getElementById('ask').classList.contains('on'), null, 60000)));
  holds('the question is asked of both', asked.every(Boolean));
  holds('and says where the answer goes before it is sent', (await ben.evaluate(() => document.getElementById('ask-note').textContent)) === 'This goes to the person who makes the game. The game also counts how far people come, without a name.');
  await ann.click('#faces button:nth-child(1)');
  await ann.fill('#ask-words', 'Fish from the raft, and find out who made the smoke.');
  await ben.click('#faces button:nth-child(2)');
  await ben.fill('#ask-words', `<img src=x onerror=alert(1)> go back for my friends ${b.at}${path}`);
  await shots('1-asked', ann, ben);
  await Promise.all([ann, ben].map((p) => p.click('#ask-send')));
  holds('both read that it is sent', (await Promise.all([ann, ben].map((p) => news(p, 'It is sent')))).every(Boolean));
  await ben.click('#people');
  await ben.click('#leave');
  await ready(ben);
  await ann.goto('about:blank');
  await wait(800);
  const all = await sums(), { told } = readIn(keeps), text = readdirSync(keeps).map((f) => readFileSync(join(keeps, f), 'utf8')).join('');
  holds('two people, each stopped once, the friend further on', sum(all, 'reached/woke') === 2 && sum(all, 'stopped/') === 2 && sum(all, 'came/cast off') === 1 && sum(all, 'long/') === 2);
  holds('one party, with a friend in it', all.get('parties') === 1 && all.get('parties of friends') === 1);
  for (const s of ['squall', 'ashore', 'met', 'asked']) holds(`both were counted: ${s}`, sum(all, `reached/${s}/`) === 2, `${sum(all, `reached/${s}/`)}`);
  holds('both answers are kept', told.length === 2 && told.some((t) => t.face === 'good' && !t.phone && t.people === 2) && told.some((t) => t.face === 'so so' && t.phone));
  holds('no name, no party and no address is in any file', !['Benedict', path.slice(2), '127.0.0.1 ', 'peer'].some((w) => text.includes(w)));
  writeFileSync(join(folder, 'heard.txt'), pageOf(readIn(keeps)));
}

async function outPart() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400], scale: 2 });
  await goes(ann);
  await up(ann);
  const path = pathOf(ann), ben = await b.opens(path, { name: 'ben', phone: true, scale: 2 }), cat = await b.opens(path, { name: 'cat', size: [640, 400] });
  await Promise.all([goes(ben, 'Ben'), goes(cat, 'Cat')]);
  await Promise.all([ben, cat].map(up));
  await until(ann, () => document.querySelector('#people b').textContent === '3', null, 9000);
  await ann.click('#people');
  await cat.click('#people');
  await until(ann, () => document.querySelectorAll('#party-list li').length === 3);
  holds('only who made the party sees the two buttons', (await cat.locator('#party-list button', { hasText: 'Put out' }).count()) === 0 && (await ann.locator('#party-list button', { hasText: 'Put out' }).count()) === 2 && !(await cat.locator('#door').isVisible()));
  await shots('1-list', ann);
  const his = ann.locator('#party-list li', { hasText: 'Ben' }).locator('button', { hasText: 'ut out' });
  await his.click();
  await shots('2-sure', ann);
  holds('one touch puts nobody out', (await facts(ben)).walking === true);
  await his.click();
  holds('the one put out reads one plain line', await reads(ben, 'You were put out of this world. You can begin one of your own.'), await line(ben));
  holds('and the link is gone from the address', !/\/p\//.test(ben.url()));
  await ready(ben);
  await shots('3-out', ben);
  holds('for the two left, he is gone', await until(ann, () => window.walk.together.friends.size === 1, null, 8000) && await until(cat, () => window.walk.together.friends.size === 1, null, 8000));
  await wait(1000);
  await shots('4-after', ann, cat);
  await ben.goto(b.at + path);
  holds('the same link gives the same line', await reads(ben, 'You were put out of this world. You can begin one of your own.'));
  await ben.evaluate(() => {
    localStorage.clear();
    sessionStorage.clear();
  });
  await ben.goto(b.at + path);
  holds('as somebody new he finds it shut', await reads(ben, 'This link is shut. You can begin a world of your own.'), await line(ben));
  await cat.reload();
  await ready(cat);
  holds('who was there reads the page anew and may come back', /Join|Carry/.test((await facts(cat)).go), await line(cat));
  await ann.click('#door');
  await until(ann, () => !window.partyLine.shut);
  const dee = await b.opens(path, { name: 'dee', size: [400, 260] });
  holds('opened again, a new friend finds them', await until(dee, () => /on the beach\.$/.test(document.getElementById('first-line').textContent), null, 9000), await line(dee));
}

try {
  await (part === 'told' ? toldPart : outPart)();
} catch (e) {
  holds(`played to its end: ${e.message.split('\n')[0]}`, false);
  for (const c of b.browser.contexts()) for (const p of c.pages()) await facts(p).then((f) => console.log('   ', p.name, JSON.stringify(f)), () => {});
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
writeFileSync(join(folder, `${part}.txt`), `${done.join('\n')}\n`);
await b.close();
await heard.ends();
rmSync(keeps, { recursive: true, force: true });
process.exit(done.some((d) => d.startsWith('NO')) ? 1 : 0);
