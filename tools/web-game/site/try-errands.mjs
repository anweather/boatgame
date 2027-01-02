// Rar on an errand, played by unseen phones on the real room server, the clock of the server turned on where a wait would be long: `body` (sent from one page, seen by another at the same spot, his feet on the ground; the page that sent him closed and opened while he is out, the server begun again), `see`, `fetch` and `ask` (each asked for in typed words and played to its end, a picture of him going and of the telling), `fails` (no driftwood anywhere: he asks Kas, looks on, and comes with a coconut, which is then in the player's hand), `shore` (the driftwood on the sand, taken up and carried), `alone` (no server at all), `back` (sent by the thumb, called back half way by the thumb), `two` (two who both want him, and where he is when somebody else is asked), `silly` (the moon, and Loth's boat burnt), `wary` (to one who was rude he says no, and after an apology goes by halves). With --mind a made door makes the plans and the lines. Usage: node tools/web-game/site/try-errands.mjs <folder for pictures> --part body|see|fetch|ask|fails|shore|alone|back|two|silly|wary [--mind]
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { piecesOf } from '../minds/lies.js';
import { aboard, quiet, stands } from './asea.mjs';
import { browsed, goes, once, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], began = Date.now(), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const minded = args.includes('--mind'), asked = [], step = (tool, thing = '') => ({ tool, with: thing }), plan = (say, does, thing, steps, will = 'yes') => ({ say, will, does, thing, to: '', steps: [...steps, step('back'), step('tell')], gives: 'time' });
function thought({ now }) {
  const said = /<said>([^<]*)<\/said>\s*$/.exec(now)?.[1] ?? '';
  if (/So far:/.test(now) && /saw a piece of driftwood/.test(now)) return plan('', 'see', 'far', [step('fetch', 'driftwood')]);
  if (/So far:/.test(now)) return plan('', 'fetch', 'driftwood', [step('go', 'palms'), step('fetch', 'coconut')]);
  if (/find your own way to it/.test(now)) {
    if (/\bburn\b/.test(said)) return plan('No. That boat feeds people. I do not even sing at it.', 'see', 'far', [step('go', 'far')], 'no');
    if (/moon/.test(said)) return plan('The moon? It sleeps in the sea by day. I look from the dock first.', 'fetch', 'coconut', [step('go', 'palms'), step('fetch', 'coconut')]);
    if (/wood/.test(said)) return plan('Wood! I go by way of the long sand. It leaves things there.', 'fetch', 'driftwood', [step('go', 'nets'), step('fetch', 'driftwood')]);
    if (/loth/i.test(said)) return plan('Loth? I ask her softly. I have a soft one somewhere.', 'ask', 'loth', [step('go', 'loth'), step('ask', 'loth')]);
    return plan('The far end! I have a verse for walking there.', 'see', 'far', [step('go', 'far'), step('look', 'far')]);
  }
  if (/Your errand, and this alone is so/.test(now)) return { say: /You asked Loth/.test(now) ? 'Loth wants an end held. She said: be a post. I said I know somebody.' : /You hold a coconut/.test(now) ? 'No wood, and nobody had seen any. But this coconut came along singing.' : /You hold a piece of driftwood/.test(now) ? 'Driftwood! It lay there as if it had been waiting for a verse.' : 'Sand, all of it, and mine are the only feet. I sang to it. It kept still.' };
  return { say: /out on an errand/.test(now) ? 'I am walking. Sing the rest yourself.' : 'There you are. The tide was asking.' };
}
const door = async (a) => {
  asked.push(a);
  const of = thought(a);
  return { text: JSON.stringify(a.shape.properties.note ? { note: '' } : a.shape.properties.will ? of : { deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Is that so?' }], then: '', uses: '', tone: 'plain', ...of }), used: { fresh: 1200, read: 5000, out: 120 } };
}, { Minds } = await import('../server/minds.mjs'), { Purse } = await import('../server/purse.mjs');
const b = await browsed(part === 'alone' ? {} : { server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'try-errands-')), ...(minded ? { minds: new Minds({ door, purse: new Purse({ limits: { party: 9, address: 9, day: 9, hour: 9 } }) }) } : {}) } });

let ahead = 0;
const turned = () => part !== 'alone' && void (b.roomNow().time = () => Date.now() + ahead), hurries = (seconds) => void (ahead += seconds * 1000);
turned();

const ashore = async (p) => {
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now && window.partyLine.errand);
  await stands(p, 1318, 868, 1322, 873);
  await p.evaluate(() => (window.walk.voyage.minds.cameOver = true));
}, his = (p) => p.evaluate(() => {
  const m = window.walk.voyage.minds, e = m.errands, f = m.hand.friend?.figure, is = e.is && e.at();
  return { out: e.isOut, mine: e.isMine, tool: is?.tool ?? null, with: is?.with ?? null, clock: is?.at ?? null, at: f?.at ? [...f.at] : null, floor: f?.at ? window.walk.voyage.here.body.floor(f.at[0], f.at[2], f.at[1] + 0.4) : null, kept: m.hand.mine, line: document.getElementById('errand').textContent, shown: document.getElementById('errand').classList.contains('on') };
}), far = (a, b) => Math.hypot(a[0] - b[0], a.at(-1) - b.at(-1)), beside = ({ at, clock }, by = 1) => !!at && !!clock && far(at, clock) < by;

const worldNow = () => [...b.roomNow().parties.all.values()][0].world, lays = (...spots) => {
  const w = worldNow(), { errands: data } = b.roomNow().errands.world, now = Date.now() + ahead, At = { far: [1272.8, 914.6], nets: [1290.2, 900.6] };
  w.fetched = [...piecesOf({ code: w.code }, now, data).filter((p) => p.thing === 'driftwood').map(({ id, thing }) => ({ id, thing, by: '', is: 'given', spot: 'you', at: null, since: now })), ...spots.map((spot, i) => ({ id: `1 driftwood ${i}`, thing: 'driftwood', by: '', is: 'lies', spot, at: At[spot], since: now }))];
}, talks = async (p) => {
  await until(p, () => window.walk.voyage.minds.hand.here && !window.walk.voyage.minds.asking);
  await p.evaluate(() => {
    const m = window.walk.voyage.minds, at = m.hand.spot, { body, state } = window.walk;
    if (Math.hypot(at[0] - body.at[0], at[2] - body.at[2]) > 2.6) body.set(at[0] - 1.3, undefined, at[2] - 1.6);
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(at[0] - body.at[0], at[2] - body.at[2]), pitch: 0.02 });
    if (m.meets?.id !== 'rar') m.begins('rar');
  });
  await until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking && !document.getElementById('offers').classList.contains('waits'));
}, types = async (p, words) => {
  await p.evaluate(() => [...document.querySelectorAll('#offers button')].at(-1).click());
  await p.fill('#own-words', words);
  await p.keyboard.press('Enter');
}, lastLine = (p) => p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'rar').at(-1)), faces = (p) => p.evaluate(() => {
  const { state, body } = window.walk, at = window.walk.voyage.minds.hand.spot;
  Object.assign(state, { yaw: Math.atan2(at[0] - body.at[0], at[2] - body.at[2]), pitch: 0 });
}), sets = async (p, words) => {
  await talks(p);
  await types(p, words);
  const is = await until(p, () => window.walk.voyage.minds.errands.isOut);
  const said = await lastLine(p);
  holds(`"${words}": he goes`, is, said.join(' | '));
  return said;
}, comes = async (p) => {
  for (let i = 0; i < 60 && (await his(p)).out; i++) hurries(9), await passes(p, 0.35);
  const is = await until(p, () => window.walk.voyage.minds.log.some((l) => l[3] === 'is back'));
  const said = await p.evaluate(() => window.walk.voyage.minds.log.findLast((l) => l[3] === 'is back'));
  await passes(p, 0.8);
  return { is, by: said?.[1], say: said?.[6] ?? '' };
}, one = async (more = {}) => {
  const p = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4, ...more });
  await ashore(p);
  return p;
};

async function errand(words, name, told, off) {
  const p = await one();
  lays('far', 'nets');
  await sets(p, words);
  await passes(p, 5.5);
  await faces(p);
  const on = await his(p);
  holds('one line under the thumb says where he is', on.shown && off.test(on.line), on.line);
  await shot(p, join(folder, `${name}${minded ? '-mind' : ''}-goes.png`));
  const { is, by, say } = await comes(p);
  holds('he comes up and tells it', is && told.test(say), `${by}: ${say}`);
  if (minded) holds('the plan and the telling were a mind\'s', by !== 'scripted' && worldNow().outings === 1 && asked.some((a) => a.shape.properties.will));
  await faces(p);
  await shot(p, join(folder, `${name}${minded ? '-mind' : ''}-tells.png`));
  holds('what was typed is not in the kept world', !JSON.stringify(worldNow()).includes(words.slice(0, 12)));
  return p;
}
const see = () => errand('go and see what is at the far end please', 'see', /sand|driftwood/i, /off to the far end/), ask = () => errand('can you find out what Loth wants', 'ask', /Loth.*(end|post)/i, /(off to|asking) Loth/);
async function fetch_() {
  const p = await errand('fetch me some driftwood for my fire', 'fetch', /driftwood/i, /off to/);
  holds('and it is in the player\'s hand', await until(p, () => window.walk.voyage.minds.held === 'driftwood'));
}

async function fails() {
  const p = await one();
  lays();
  await sets(p, 'bring me a piece of wood');
  const { is, by, say } = await comes(p);
  holds('no driftwood anywhere: a coconut and a reason', is && /coconut/i.test(say) && /\bno\b/i.test(say), `${by}: ${say}`);
  holds('the coconut is in the hand', await until(p, () => window.walk.voyage.minds.held === 'coconut'));
  if (minded) holds('a mind was asked once for another way', asked.filter((a) => /So far:/.test(a.now)).length === 1);
  await shot(p, join(folder, `fails${minded ? '-mind' : ''}.png`));
}

async function shore() {
  const p = await one(), lying = () => p.evaluate(() => window.walk.voyage.minds.errands.lies.filter((o) => o.thing === 'driftwood').length), stood = () => stands(p, 1293.6, 897.2, 1289.4, 900);
  lays('nets');
  b.roomNow().errands.tells([...b.roomNow().parties.all.values()][0]);
  await stood();
  holds('one piece lies there', await until(p, () => window.walk.voyage.minds.errands.lies.filter((o) => o.thing === 'driftwood').length === 1));
  await passes(p, 1);
  await shot(p, join(folder, 'shore-lies.png'));
  await p.evaluate(() => window.walk.voyage.minds.errands.sends({ goal: { does: 'fetch', thing: 'driftwood' } }));
  await until(p, () => window.walk.voyage.minds.errands.is?.steps[0]);
  hurries(24);
  b.roomNow().errands.tells([...b.roomNow().parties.all.values()][0]);
  await until(p, () => window.walk.voyage.minds.errands.is?.steps[0]?.tool === 'fetch');
  await passes(p, 1.4);
  await faces(p);
  await shot(p, join(folder, 'shore-takes.png'));
  await until(p, () => window.walk.voyage.minds.errands.is?.holds, null, 40000);
  await passes(p, 1.6);
  await faces(p);
  holds('he holds it, and it lies there no more', (await lying()) === 0 && (await p.evaluate(() => window.walk.voyage.minds.errands.is.holds.thing)) === 'driftwood');
  await shot(p, join(folder, 'shore-holds.png'));
}

async function alone() {
  const p = await b.opens('', { name: 'ann', phone: true, share: 0.4, before: 'const real_ = Date.now.bind(Date); window.ahead_ = 0; Date.now = () => real_() + window.ahead_;' });
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here);
  await stands(p, 1318, 868, 1322, 873);
  await p.evaluate(() => (window.walk.voyage.minds.cameOver = true));
  await sets(p, 'find out what Zer wants');
  await passes(p, 4);
  holds('with no server he goes by the page\'s own clock', beside(await his(p)), JSON.stringify(await his(p)));
  for (let i = 0; i < 40 && (await his(p)).out; i++) await p.evaluate(() => void (window.ahead_ += 9000)), await passes(p, 0.35);
  holds('and tells it', await until(p, () => window.walk.voyage.minds.log.some((l) => l[3] === 'is back' && /Zer/.test(l[6]))), (await lastLine(p))?.join(' | '));
}

async function back() {
  const p = await one();
  await talks(p);
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await p.evaluate(() => {
    const m = window.walk.voyage.minds;
    m.counts.set('rar', 1);
    m.begins('rar');
  });
  await until(p, () => !window.walk.voyage.minds.asking && window.walk.voyage.minds.beside.offers?.some((o) => o.do === 'send'));
  await shot(p, join(folder, 'back-offers.png'));
  holds('an errand stands by the thumb', await p.evaluate(() => {
    const at = window.walk.voyage.minds.beside.offers?.findIndex((o) => o.do === 'send');
    document.querySelectorAll('#offers button')[at]?.click();
    return at >= 0;
  }));
  await until(p, () => window.walk.voyage.minds.errands.isOut);
  await passes(p, 7);
  const on = await his(p);
  await p.click('#errand');
  holds('tapped, he turns', await until(p, () => window.walk.voyage.minds.errands.is?.why === 'called'), on.line);
  await passes(p, 0.5);
  holds('and the line says so', /coming back/.test((await his(p)).line));
  const { is, say } = await comes(p);
  holds('he says why he has nothing', is && /called|heard|nothing|went/i.test(say), say);
}

async function two() {
  const ann = await one(), ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true, scale: 2, share: 0.4 });
  await ashore(ben);
  await sets(ann, 'go and look at the far end');
  await until(ben, () => window.walk.voyage.minds.errands.isOut);
  await passes(ben, 1);
  await talks(ben);
  await types(ben, 'fetch me driftwood');
  await until(ben, () => window.walk.voyage.minds.log.filter((l) => l[0] === 'rar').length > 1 && !window.walk.voyage.minds.asking);
  const no = await lastLine(ben);
  holds('the second is told that he is out already', minded ? !!no[6] : /already/.test(no[6]), no.join(' | '));
  holds('and cannot call him back', await ben.evaluate(() => !window.walk.voyage.minds.beside.offers?.some((o) => o.do === 'call')));
  await ben.evaluate(() => window.walk.voyage.minds.ends());
  await stands(ben, 1317.4, 878.6, 1315.1, 878.6);
  await ben.evaluate(() => window.walk.voyage.minds.begins('loth'));
  await until(ben, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking && !document.getElementById('offers').classList.contains('waits'));
  await types(ben, 'where is rar?');
  await until(ben, () => window.walk.voyage.minds.log.filter((l) => l[0] === 'loth').length > 1 && !window.walk.voyage.minds.asking);
  const says = await ben.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'loth').at(-1)[6]);
  if (minded) holds('a mind is told where he is and who sent him', asked.some((a) => /Rar is not at the dock.*far end.*another player, who is here too/.test(a.now)));
  else holds('whoever else is asked says where he is, and who sent him', /far end/.test(says) && /sent him/.test(says), says);
  await shot(ben, join(folder, 'two.png'));
  const { is } = await comes(ann);
  holds('the tale is for the one who sent him', is && (await ben.evaluate(() => !window.walk.voyage.minds.log.some((l) => l[3] === 'is back'))));
}

async function silly() {
  const p = await one();
  await talks(p);
  await types(p, "burn Loth's boat");
  await passes(p, 1);
  await until(p, () => !window.walk.voyage.minds.asking);
  const no = await lastLine(p);
  holds('he burns nothing', !(await his(p)).out && !!no[6] && !worldNow().outings, no[6]);
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await sets(p, 'bring me the moon');
  const { is, say } = await comes(p);
  holds('the moon: he brings what comes nearest', is && /coconut/i.test(say), say);
  await shot(p, join(folder, `silly${minded ? '-mind' : ''}.png`));
}

async function wary() {
  const p = await one();
  await p.evaluate(() => window.walk.voyage.minds.adds('rar', 'rude', ''));
  await talks(p);
  await types(p, 'fetch me driftwood');
  await passes(p, 1);
  await until(p, () => !window.walk.voyage.minds.asking);
  const no = await lastLine(p);
  holds('to one who was rude he says no, and why', !(await his(p)).out && no[3] === 'wronged', no[6]);
  await types(p, 'I am sorry for what I said');
  await passes(p, 1);
  await until(p, () => !window.walk.voyage.minds.asking);
  await sets(p, 'go and look at the far end');
  holds('after an apology he goes by halves', worldNow().errand?.halves === true);
  const { is, say } = await comes(p);
  holds('and says so', is && (minded || /half/.test(say)), say);
}

async function body() {
  const ann = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4 });
  await ashore(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await ashore(ben);
  await ann.evaluate(() => window.walk.voyage.minds.errands.sends({ goal: { does: 'see', thing: 'far' } }));
  holds('he sets out', await until(ann, () => window.walk.voyage.minds.errands.is?.steps[0]?.tool === 'go'));
  await passes(ann, 6);
  const [a, c] = await Promise.all([ann, ben].map(his));
  holds('both pages show him where the clock says, and no page keeps him', [a, c].every((s) => beside(s) && !s.kept && s.out), JSON.stringify([a, c]));
  holds('his feet are on the ground', [a, c].every((s) => Math.abs(s.at[1] - s.floor) < 0.2), `${a.at[1]} ${a.floor}`);
  holds('one line for whoever sent him, none for the other', a.shown && /off to the far end/.test(a.line) && !c.shown, a.line);
  await ann.evaluate(() => {
    const { state, body } = window.walk, at = window.walk.voyage.minds.hand.spot;
    state.yaw = Math.atan2(at[0] - body.at[0], at[2] - body.at[2]);
  });
  await shot(ann, join(folder, 'body-off.png'));
  const url = ann.url(), keys = await ann.evaluate(() => Object.fromEntries(Object.entries(localStorage)));
  await once(() => [...b.roomNow().parties.all.values()][0]?.world.errand?.steps.length, Boolean);
  await ann.close();
  await b.again();
  turned();
  const more = await b.opens(url.slice(b.at.length), { name: 'ann again', phone: true, scale: 2, share: 0.4, before: `for (const [k, v] of Object.entries(${JSON.stringify(keys)})) localStorage.getItem(k) ?? localStorage.setItem(k, v);` });
  await goes(more);
  await until(more, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.friend?.figure && window.partyLine.errand);
  await passes(more, 2);
  const d = await his(more), e = await his(ben);
  holds('the page closed, the server begun again: he is further on, by the clock, on both', (d.out ? beside(d) && d.mine : true) && (e.out ? beside(e) : true) && (d.out || d.at), JSON.stringify([d, e]));
  for (let i = 0; i < 12 && (await his(more)).out; i++) hurries(i < 8 ? 15 : 2), await passes(more, 0.7);
  const end = await once(() => his(more), (s) => !s.out);
  holds('and he comes home', !end.out && far(end.at ?? [0, 0], [1320.9, 871.6]) < 12, JSON.stringify(end));
  await passes(more, 2);
  const kept = await Promise.all([more, ben].map(his));
  holds('then one page keeps him again', kept.filter((s) => s.kept).length === 1, JSON.stringify(kept.map((s) => s.kept)));
}

try {
  await { body, see, fetch: fetch_, ask, fails, shore, alone, back, two, silly, wary }[part]();
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
if (part !== 'alone') holds('the world is kept', [...b.roomNow().parties.all.values()].every((p) => !p.unkept));
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
