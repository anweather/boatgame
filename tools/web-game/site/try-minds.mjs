// The people with minds, played by unseen phones over the real room server: `talks` (the mark, the three things by the thumb, one's own words, what is offered gets an answer, a machine that says so, rudeness), `mast` (Kas takes the other end and stays by it), `crosses` (Rar comes aboard, rows out, steers, takes the sail down and lands her), `lamp` (one hangs while Rar hauls, and he hangs while one hauls), `word` (whose the amber lantern is, carried from the dock to the widow and back), `widow` (she tries alone, one holds the line, she sees to the lantern), `sea` (what Rar does on the crossing, and how seldom he speaks), `comes` (whoever comes ashore and meets nobody is met), `beached` (the raft lies on the beach and not at the dock), `mountain` (he steers there when told, and works the bellows), `gift` (something from the sea, handed over), `two` (a friend sees Rar where he is and what he does, may ask him too, and he goes on when either leaves), `evening` (by --part alone, ten minutes: one whole evening by taps and real sailing, written down line by line in evening.json), `again` (loaded anew, he is where one left him), `loth`, `pilot`, `blower` (each tries alone, one takes the other end, a mark stays), `words` (a word from each of the three to the next), `overheard` (two of them talk of what one did), `both` (a friend sees what one holds with Loth, and the mark), `aside` (ashore far from the pier; the mast led past the racks), `costs` (by --part alone: draws and triangles of each of the three, seen from three metres), `typed` (a walk ends where a talk begins, a word said in one's own way arrives, clever questions), `mind` (a mind behind a folder is asked, answered, and too late), `jokes` (a stand-in mind tells the ten jokes of minds/jokes.mjs, typed for by one and heard by a friend, in the village and at sea: each stands whole in an upright phone's picture, over no button, long enough to be read; and what such answers cost by the price list). A picture of each step. Usage: node tools/web-game/site/try-minds.mjs <folder> [--part <one>] (all with none, two at once; four minutes)
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Long, wordsIn } from '../minds/deeds.js';
import { Jokes } from '../minds/jokes.mjs';
import { fromFolder } from '../server/doors.mjs';
import { Minds } from '../server/minds.mjs';
import { Purse, tokensOf } from '../server/purse.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, wait = (ms) => new Promise((r) => setTimeout(r, ms));
mkdirSync(folder, { recursive: true });
if (!part) {
  const left = ['loth', 'pilot', 'blower', 'words', 'both', 'aside', 'overheard', 'typed', 'crosses', 'two', 'mountain', 'word', 'lamp', 'beached', 'widow', 'mast', 'sea', 'talks', 'gift', 'again', 'mind', 'jokes', 'comes'], codes = [], one = async () => {
    for (let p; (p = left.shift()); ) codes.push(await new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), folder, '--part', p], { stdio: 'inherit' }).on('exit', r)));
  };
  await Promise.all([one(), one()]);
  process.exit(codes.some(Boolean) ? 1 : 0);
}

const told = [], tells = async ({ stays, now, model }) => {
  await wait(900);
  const typed = /up to 25 words/.test(now), say = typed ? Jokes[told.length % Jokes.length].say : 'Quiet today.', text = JSON.stringify({ deed: 'look', with: 'you', say, offers: [{ do: 'say', with: '', say: 'Another one, please.' }, { do: 'sit', with: '', say: '' }, { do: 'leave', with: '', say: 'Good day, then.' }] }), used = { fresh: tokensOf(now.length), read: tokensOf(stays.join('').length), kept: 0, out: tokensOf(text.length) };
  if (typed) told.push({ say, model, used });
  return { text, used };
}, purse = new Purse(), asks = part === 'mind' ? mkdtempSync(join(tmpdir(), 'minds-')) : null, b = await browsed({ server: { late: 30, more: 20, minds: asks || part === 'jokes' ? new Minds({ door: asks ? fromFolder(asks) : tells, purse, spare: 1e6 }) : null } }), wrong = [];
const holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
const step = (name, p) => shot(p, join(folder, `${part}-${name}.png`)), last = (p) => p.evaluate(() => window.walk.voyage.minds.log.at(-1)), rows = (p) => p.evaluate(() => window.walk.voyage.minds.own.rows.map((r) => r.slice(1, 4).join(' ').trim()));

async function begins(at = 'home', name = 'ann') {
  const p = await b.opens('', { name, phone: true, share: 0.6 });
  holds('the first screen says what plays some of them', await until(p, (ai) => (ai ? /characters use AI/ : /played by a computer|use AI/).test(document.getElementById('first-minds').innerText), !!asks, 5000));
  const isAsked = asks || part === 'jokes';
  holds(`and that a company answers ${isAsked ? 'when one does' : 'only when one does'}`, isAsked ? await until(p, () => /sent to an AI company/.test(document.getElementById('first-minds').innerText), null, 5000) : !/company/.test(await p.evaluate(() => document.getElementById('first-minds').innerText)));
  await goes(p);
  await until(p, () => window.walk.voyage?.pose && window.walk.voyage.morning, null, 10000);
  await p.evaluate((at) => {
    const { voyage: v, state } = window.walk, { dockHead: d, seaWay: s } = v.crossing.home, m = v.morning;
    Object.assign(state, { wakes: null, rises: null, low: 1.6 });
    m.stood_();
    Object.assign(m, { up: true, done: true, met: { v: null, t: 99 } });
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    v.worker.postMessage({ noSquall: true });
    v.brings('home-village');
    const to = { caps: 'cap-landing', mountain: 'cone-landing' }[at], c = to && v.headOf(to);
    if (c) v.brings(to);
    v.worker.postMessage(c ? { leg: 1, castOff: true, puts: [...d.map((x, i) => x + (c[i] - x) * 0.93), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] } : { leg: 1, castOff: true, puts: [d[0] + s[0] * 5, d[1] + s[1] * 5, (Math.atan2(-s[0], -s[1]) * 180) / Math.PI] });
  }, at);
  holds('somebody with a mind is there', await until(p, (key) => window.walk.key === key && window.walk.life && window.walk.voyage.minds?.hand, { caps: 'cap-landing', mountain: 'cone-landing' }[at] ?? 'home-village', 40000));
  await p.evaluate((isAsked) => {
    window.walk.voyage.minds.soon = [];
    if (isAsked) window.walk.voyage.minds.thinksAhead = () => {};
  }, isAsked);
  return p;
}

const stands = (p, x, z, tx, tz, pitch = -0.05) => p.evaluate(([x, z, tx, tz, pitch]) => {
  const { voyage: v, state } = window.walk, { body } = v.here;
  v.stops();
  body.set(x, undefined, z);
  if (v.on) v.leaves([...body.at]), v.moors();
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch, climb: null });
}, [x, z, tx, tz, pitch]), taps = async (p) => {
  if (!(await until(p, () => window.walk.voyage.minds.markFor, null, 5000))) return false;
  await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  return until(p, () => window.walk.voyage.minds.beside.offers, null, 4500);
}, offers = (p) => p.evaluate(() => window.walk.voyage.minds.beside.offers?.map((o) => [o.do, o.with, o.say]) ?? []);

const met = (p, ...list) => p.evaluate((list) => list.forEach((r) => window.walk.voyage.minds.adds(...r)), list), hasRow = (p, row, ms = 20000) => until(p, (row) => window.walk.voyage.minds.own.rows.some((r) => r.slice(1, 4).join(' ').trim() === row), row, ms), nearTo = async (p, id, from, pitch = -0.05) => {
  const at = await p.evaluate((id) => window.walk.voyage.minds.who(id).at, id);
  await stands(p, ...from, at[0], at[2], pitch);
}, tellsOf = (p, id) => p.evaluate((id) => window.walk.voyage.minds.log.filter((l) => l[0] === id && l[6]).at(-1)?.[6] ?? '', id), picksDeed = async (p, does, thing) => {
  const i = (await offers(p)).findIndex((o) => o[0] === does && (!thing || o[1] === thing));
  if (i >= 0) await p.click(`#offers button:nth-of-type(${i + 1})`);
  return i >= 0;
};

async function heldBy(who, thing, at, from, look, home) {
  const p = await begins(at);
  await until(p, (id) => window.walk.voyage.minds.who(id)?.here, who, 15000);
  await p.evaluate(() => (window.walk.voyage.minds.hold.triesAt = 0));
  await nearTo(p, who, from, look);
  holds(`${who} tries it alone`, await until(p, ([id, thing]) => window.walk.voyage.minds.who(id).job?.does === thing && window.walk.voyage.minds.who(id).job.there, [who, thing], 20000));
  await wait(700);
  await step('0-alone', p);
  await until(p, (id) => !window.walk.voyage.minds.who(id).job, who, 25000);
  await p.evaluate(() => (window.walk.voyage.minds.hold.triesAt = 1e9));
  await nearTo(p, who, from, look);
  await wait(500);
  holds('a tap, and there is something to do with one\'s hands', await taps(p) && (await offers(p)).some((o) => o[0] === 'haul' && o[1] === thing) && (await p.evaluate((id) => window.walk.voyage.minds.who(id).at[1] > 0.6, who)), `${(await last(p))[6]} ${(await offers(p)).map((o) => o[2]).join(' | ')}`);
  await step('1-asks', p);
  await picksDeed(p, 'haul', thing);
  return p;
}

async function loth() {
  const p = await heldBy('loth', 'cord', 'home', [1318.6, 875.8], -0.2);
  holds('one goes to the end of the cord and holds it', await until(p, () => window.walk.voyage.minds.hold.has === 'cord', null, 20000), await tellsOf(p, 'loth'));
  await until(p, () => window.walk.voyage.minds.who('loth').job?.there, null, 12000);
  await p.evaluate(() => { const { voyage: v, state } = window.walk, a = v.minds.who('loth').at, b = v.here.body.at; Object.assign(state, { yaw: Math.atan2(a[0] - b[0], a[2] - b[2]), pitch: -0.25 }); });
  await wait(900);
  await step('2-taut', p);
  holds('she has what she wished', await hasRow(p, 'loth granted cord'), (await rows(p)).join(', '));
  holds('and says so', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'loth' && l[3] === 'granted'), null, 15000), await tellsOf(p, 'loth'));
  await stands(p, 1313.6, 875.4, 1316.6, 879.4, -0.3);
  await wait(900);
  await step('3-mark', p);
  await p.evaluate(() => window.walk.voyage.minds.hold.marks.clear());
  await p.evaluate(() => { const m = window.walk.voyage.minds; for (const list of [m.own, m.all]) list.rows = list.rows.filter((r) => r[3] !== 'cord'); m.ends(); });
  await stands(p, 1317.9, 876.6, 1314, 881);
  await until(p, () => !window.walk.voyage.minds.who('loth').job && !window.walk.voyage.minds.asking, null, 20000);
  await p.evaluate(() => window.walk.voyage.minds.hold.takes('cord'));
  await wait(1200);
  await stands(p, 1322.5, 873, 1314, 881);
  holds('whoever walks off with it half way has let go, and she says so', await until(p, () => window.walk.voyage.minds.log.some((l) => l[3] === 'let go'), null, 8000) && !(await p.evaluate(() => window.walk.voyage.minds.hold.has)), await tellsOf(p, 'loth'));
}

async function pilot() {
  const p = await heldBy('pilot', 'pole', 'caps', [299.9, 116.8], -0.05);
  holds('one takes the pole to the wet side', await until(p, () => window.walk.voyage.minds.hold.has === 'pole', null, 25000), await tellsOf(p, 'pilot'));
  await until(p, () => window.walk.voyage.minds.who('pilot').job?.there, null, 15000);
  await p.evaluate(() => { const { state } = window.walk; Object.assign(state, { pitch: -0.3 }); });
  await wait(900);
  await step('2-sounds', p);
  holds('he reads it, and has what he wished', await hasRow(p, 'pilot granted pole'), (await rows(p)).join(', '));
  holds('and says how deep', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'pilot' && l[3] === 'granted'), null, 15000), await tellsOf(p, 'pilot'));
  await stands(p, 299.3, 113.5, 301, 107, -0.12);
  holds('from then on he stands at the end', await until(p, () => !window.walk.voyage.minds.who('pilot').job && window.walk.voyage.minds.who('pilot').at[2] < 110.5, null, 30000));
  await wait(700);
  await step('3-mark', p);
}

async function blower() {
  const p = await heldBy('blower', 'fire', 'mountain', [453.2, 304.6], -0.1);
  holds('one takes a pipe', await until(p, () => window.walk.voyage.thing?.has === 1, null, 25000), await tellsOf(p, 'blower'));
  await stands(p, 457.2, 304.2, 459.4, 306.6, -0.1);
  holds('she goes to the bellows and keeps it hot', await until(p, () => window.walk.voyage.minds.who('blower').job?.does === 'fire' && window.walk.voyage.minds.who('blower').job.there && window.walk.voyage.thing.heat > 0.7, null, 25000));
  await p.evaluate(() => { const { voyage: v, state } = window.walk, a = v.minds.who('blower').at, b = v.here.body.at; Object.assign(state, { yaw: Math.atan2(a[0] - b[0], a[2] - b[2]) + 0.25, pitch: -0.15 }); });
  await wait(900);
  await step('2-hot', p);
  await wait(1500);
  holds('the glass is blown by both', await hasRow(p, 'blower granted float', 40000), (await rows(p)).join(', '));
  await p.evaluate(() => window.walk.voyage.thing.hangs());
  holds('and she says so', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'blower' && l[3] === 'granted'), null, 20000), await tellsOf(p, 'blower'));
  await wait(7000);
  await stands(p, 453.6, 305.6, 454.3, 307.5, -0.3);
  await wait(500);
  await step('3-mark', p);
}

async function words() {
  const p = await begins(), all = [['loth', 'home', 'pole', 'foot', [1317, 877.4], ['loth', 'granted', 'cord'], ['loth', 'granted', 'mast']], ['pilot', 'caps', 'fire', 'seen', [299.9, 117], ['pilot', 'granted', 'pole']], ['blower', 'mountain', 'crooked', 'level', [453.2, 305], ['blower', 'granted', 'float']]], goes_ = async (at) => {
    await p.evaluate((at) => {
      const { voyage: v } = window.walk, to = { caps: 'cap-landing', mountain: 'cone-landing' }[at], d = v.crossing.home.dockHead, s = v.crossing.home.seaWay, c = to && v.headOf(to);
      v.minds.ends();
      v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
      v.climb = null;
      if (to) v.brings(to);
      v.worker.postMessage({ leg: c ? 1 : 4, castOff: true, puts: c ? [...d.map((x, i) => x + (c[i] - x) * 0.93), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] : [d[0] + s[0] * 5, d[1] + s[1] * 5, 80] });
    }, at);
    return until(p, (key) => window.walk.key === key && window.walk.life, { caps: 'cap-landing', mountain: 'cone-landing' }[at] ?? 'home-village', 40000);
  };
  const meets = async (who, from) => {
    await until(p, (id) => window.walk.voyage.minds.who(id)?.here, who, 15000);
    await p.evaluate(() => { const { minds: m } = window.walk.voyage; m.soon = []; m.hold.triesAt = 1e9; m.ends(); });
    await until(p, (id) => !window.walk.voyage.minds.who(id).job, who, 25000);
    await nearTo(p, who, from);
    await wait(500);
    return taps(p);
  };
  for (const [i, [who, at, topic, word, from, ...had]] of all.entries()) {
    if (i) await goes_(at);
    await met(p, [who, 'met', ''], ...had);
    if (i === 0) await p.evaluate(() => { const { minds: m } = window.walk.voyage; m.adds('loth', 'granted', 'pole'); m.own.rows.pop(); m.all.rows.pop(); });
    holds(`${who} can be spoken to`, await meets(who, from), await tellsOf(p, who));
    if (i) {
      const from_ = all[i - 1][3];
      holds(`the word of ${all[i - 1][0]} is one of the three things`, (await offers(p)).some((o) => o[0] === 'tell' && o[1] === from_), (await offers(p)).map((o) => o[2]).join(' | '));
      await picksDeed(p, 'tell', from_);
      holds('and it arrives', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'told', null, 6000), await tellsOf(p, who));
      await wait(900);
      await step(`${i}-${who}`, p);
      await until(p, () => window.walk.voyage.minds.beside.offers, null, 5000);
    }
    await p.evaluate(([topic]) => window.walk.voyage.minds.chooses({ do: 'say', with: topic, say: 'And that?' }), [topic]);
    holds(`${who} gives a word for another`, await until(p, (w) => window.walk.voyage.minds.all.words().includes(w), word, 6000), await tellsOf(p, who));
  }
  await goes_('home');
  holds('home again', await meets('loth', [1317, 877.4]));
  await picksDeed(p, 'tell', 'level');
  holds('and Loth hears of the bubble', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'told', null, 6000), await tellsOf(p, 'loth'));
  await wait(900);
  await step('3-loth', p);
}

async function overheard() {
  const p = await begins('caps'), said = () => p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'overheard').map((l) => `${l[1]}: ${l[2]}`));
  await until(p, () => window.walk.voyage.minds.who('widow')?.here && window.walk.voyage.minds.who('pilot')?.here, null, 15000);
  await stands(p, 303, 133.4, 298, 138, 0);
  await wait(2500);
  holds('they do not talk of what was not done', !(await said()).length);
  await met(p, ['widow', 'met', ''], ['widow', 'granted', 'post'], ['pilot', 'met', '']);
  await p.evaluate(() => { const { minds: m } = window.walk.voyage; m.owes.clear(); m.hold.triesAt = 1e9; m.triesAt = 1e9; m.sends = null; m.soon = []; });
  holds('the pilot goes over to the widow', await until(p, () => window.walk.voyage.minds.overhears.now?.walks, null, 30000));
  holds('they talk of whoever held the line', await until(p, () => window.walk.voyage.minds.log.filter((l) => l[0] === 'overheard').length > 1, null, 30000), (await said()).join(' / '));
  await p.evaluate(() => { const { voyage: v, state } = window.walk, a = v.minds.who('widow').at, c = v.minds.who('pilot').at, b = v.here.body.at; Object.assign(state, { yaw: Math.atan2((a[0] + c[0]) / 2 - b[0], (a[2] + c[2]) / 2 - b[2]), pitch: 0 }); });
  await wait(600);
  await step('0-two', p);
  holds('to one another, and not to the player', await p.evaluate(() => {
    const { minds: m } = window.walk.voyage, [a, b] = ['widow', 'pilot'].map((k) => m.who(k)), off = (o, to) => Math.abs(Math.atan2(Math.sin(o.toward(to) - o.v.turn), Math.cos(o.toward(to) - o.v.turn)));
    return off(a, b.at) < 0.7 && off(b, a.at) < 0.7;
  }));
  holds('each talk once', await until(p, () => !window.walk.voyage.minds.overhears.now, null, 20000) && (await said()).length === 3);
}

async function both() {
  const p = await begins();
  await stands(p, 1319.6, 874.4, 1315, 879, -0.15);
  await p.evaluate(() => (window.walk.voyage.minds.hold.triesAt = 1e9));
  const q = await b.opens(p.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await goes(q, 'Ben');
  await until(q, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage?.minds?.who('loth')?.here, null, 40000);
  await q.evaluate(() => (window.walk.voyage.minds.hold.triesAt = 1e9));
  await stands(q, 1312.4, 876.4, 1316, 878.6, -0.15);
  await wait(3000);
  await until(p, () => !window.walk.voyage.minds.who('loth').job, null, 20000);
  await until(q, () => !window.walk.voyage.minds.who('loth').job, null, 20000);
  await stands(p, 1317.9, 876.6, 1314.4, 881.2);
  await p.evaluate(() => window.walk.voyage.minds.hold.takes('cord'));
  holds('a friend sees her take the other end of what one holds', await until(q, () => window.walk.voyage.minds.who('loth').job?.does === 'cord' && !window.walk.voyage.minds.who('loth').job.sign && window.walk.voyage.minds.hold.holder('cord'), null, 8000));
  await until(q, () => window.walk.voyage.minds.who('loth').job?.there, null, 12000);
  await wait(600);
  await step('0-ben', q);
  holds('one has given her what she wished, and both see the mark in one\'s colour', await hasRow(p, 'loth granted cord') && await until(q, () => window.walk.voyage.minds.hold.marks.has('cord'), null, 9000) && (await q.evaluate(() => window.walk.voyage.minds.hold.marks.get('cord'))) === (await p.evaluate(() => window.walk.state.who)));
  await wait(900);
  await step('1-ben-mark', q);
  const keeps = (o) => o.evaluate(() => window.walk.voyage.minds.hands.map((h) => h.mine).join());
  await wait(2500);
  holds('each of the two pairs of hands is kept by one page and shown by the other', (await keeps(p)).split(',').every((v) => v === 'true') !== (await keeps(q)).split(',').every((v) => v === 'true') && !((await keeps(p)) === (await keeps(q))), `${await keeps(p)} and ${await keeps(q)}`);
  holds('what two say of it is heard by both', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'overheard'), null, 45000) | await until(q, () => window.walk.voyage.minds.log.some((l) => l[0] === 'overheard') || window.walk.voyage.minds.lately.get('kas')?.some((t) => /hour for you/.test(t)), null, 20000));
}

async function aside() {
  const p = await begins('caps');
  await p.evaluate(() => { const { voyage: v } = window.walk; v.minds.adds('rar', 'met', ''); v.minds.hand.boards(); v.worker.postMessage({ puts: [...v.frame.world(349, 113), 0] }); });
  await wait(2500);
  await stands(p, 357, 131, 360, 140);
  holds('whoever comes ashore far from the pier is shown where somebody waits', await until(p, () => window.walk.voyage.minds.markFor?.id === 'widow', null, 6000));
  await step('0-far', p);
  await p.close();
  const q = await begins();
  await stands(q, 1321.8, 855.6, 1323.2, 854);
  await until(q, () => window.walk.voyage.minds.kas?.walker, null, 9000);
  await q.evaluate(() => { const { voyage: v } = window.walk; v.mast.takes(v.mast.free().e); v.mast.walking = 45; });
  await until(q, () => window.walk.voyage.mast.mates.length === 1, null, 15000);
  await q.evaluate(() => (window.walk.voyage.mast.walking = 60));
  holds('one tap on the crutches leads there with the mast, past the racks', await until(q, () => window.walk.voyage.mast.laid.length === 1, null, 60000), await q.evaluate(() => window.walk.voyage.mast.at.map((x) => x.toFixed(1)).join()));
}

async function costs() {
  const Rests = { loth: ['home', [1318.6, 875.8]], pilot: ['caps', [299.9, 116.8]], blower: ['mountain', [453.2, 304.6]] };
  const looks = async (p) => {
    const all = [];
    await p.evaluate(() => (window.blind = false));
    for (let i = 0; i < 12; i++) await wait(130), all.push(await p.evaluate(() => { const { drawn } = window.walk.voyage.here; return [drawn.counted.draws, Math.round(drawn.counted.triangles)]; }));
    await p.evaluate(() => (window.blind = true));
    return all.sort((a, b) => a[1] - b[1])[6];
  };
  for (const [who, [at, from]] of Object.entries(Rests)) {
    const p = await begins(at);
    await until(p, (id) => window.walk.voyage.minds.who(id)?.here, who, 15000);
    await p.evaluate(() => { const { minds: m } = window.walk.voyage; m.soon = []; m.hold.triesAt = m.triesAt = 1e9; });
    await until(p, (id) => !window.walk.voyage.minds.who(id).job, who, 25000);
    await nearTo(p, who, from);
    await wait(2500);
    const full = await looks(p);
    await p.evaluate(() => (window.walk.voyage.minds.hold.draws = () => null));
    await wait(400);
    const bare = await looks(p);
    await p.evaluate((id) => {
      const { voyage: v } = window.walk, { life } = v.here, one = v.minds.who(id).v;
      for (const list of new Set([life.by.noon, life.by.dusk, life.all])) if (list.includes(one)) list.splice(list.indexOf(one), 1);
    }, who);
    await wait(700);
    const gone = await looks(p), other = await p.evaluate(() => {
      const { voyage: v } = window.walk, { life } = v.here, eye = v.minds.player, one = life.all.filter((o) => o.last && !o.mind && o.figure.inView).sort((a, b) => Math.hypot(a.last[0] - eye[0], a.last[2] - eye[2]) - Math.hypot(b.last[0] - eye[0], b.last[2] - eye[2]))[0];
      return one ? { far: Math.hypot(one.last[0] - eye[0], one.last[2] - eye[2]), corners: v.page.together.folk.builds.length } : null;
    });
    holds(`${who} at three metres costs ${bare[0] - gone[0]} draws and ${bare[1] - gone[1]} triangles, what they hold ${full[0] - bare[0]} and ${full[1] - bare[1]}`, bare[0] - gone[0] < 8, `with all ${full}, without ${gone}, the next villager ${other?.far.toFixed(0)} m`);
    await p.close();
  }
}

async function typed() {
  const p = await begins('caps');
  await met(p, ['zer', 'met', ''], ['zer', 'heard', 'zers']);
  await until(p, () => window.walk.voyage.minds.who('widow')?.here, null, 15000);
  await p.evaluate(() => { const { minds: m } = window.walk.voyage; m.soon = []; m.triesAt = 1e9; });
  await stands(p, 299.6, 131, 297.7, 138.7);
  await p.evaluate(() => { const { voyage: v } = window.walk; Object.assign(v.thing, { walking: 28, walksFor: 'takes' }); });
  await wait(300);
  await p.evaluate(() => (window.walk.voyage.minds.goesTo = { id: 'widow', for: 45 }));
  await until(p, () => window.walk.voyage.minds.meets?.id === 'widow' && window.walk.voyage.minds.beside.offers, null, 15000);
  const was = await p.evaluate(() => [...window.walk.voyage.here.body.at]);
  await wait(3000);
  const is = await p.evaluate(() => [...window.walk.voyage.here.body.at]);
  holds('a walk begun before ends where the talk begins', Math.hypot(was[0] - is[0], was[2] - is[2]) < 0.6, `${Math.hypot(was[0] - is[0], was[2] - is[2]).toFixed(2)} m`);
  const says = async (words) => {
    const n = await p.evaluate(() => window.walk.voyage.minds.log.length);
    await p.click('#offers button.own');
    await p.fill('#own-words', words);
    await p.keyboard.press('Enter');
    await until(p, (n) => window.walk.voyage.minds.log.length > n + 1 && !window.walk.voyage.minds.asking, n, 5000);
    await until(p, () => window.walk.voyage.minds.beside.offers && !document.getElementById('offers').classList.contains('waits'), null, 4000);
    return last(p);
  };
  const word = await says('An old woman at home, Zer, told me the amber lantern is hers. Would you tell me how it came to you?');
  holds('the word said in one\'s own way arrives', word[3] === 'told' && await hasRow(p, 'widow granted name', 3000), word[6]);
  await step('0-word', p);
  for (const words of ['What do you think about when nobody is here?', 'Thank you. And who is the man on the pier?', 'Are you ever afraid?', 'What should I do now?']) {
    const a = await says(words);
    holds(`"${words}"`, a[6] && !/lanterns do not say|I hear mostly wicks/.test(a[6]), a[6]);
  }
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await met(p, ['widow', 'met', '']);
  await p.evaluate(() => { const { voyage: v } = window.walk; v.minds.owes.clear(); v.minds.tried = true; v.minds.hand.sit(); });
  await stands(p, 295.2, 135.9, 298, 137.5, 0.05);
  holds('her post has a sign of its own', await until(p, () => window.walk.voyage.thing.wants.does === 'hauls_' && window.walk.voyage.thing.signAt, null, 5000));
  await p.evaluate(() => window.walk.voyage.thing.hauls_());
  holds('held once, she has one wish and not two', await hasRow(p, 'widow granted post', 25000) && (await wait(5000), !(await rows(p)).includes('widow granted own')), (await rows(p)).join(', '));
  holds('and one\'s hands are free again', await p.evaluate(() => !window.walk.voyage.thing.hauls));
}

async function talks() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await wait(900);
  await step('0-mark', p);
  holds('a tap on his mark, and he turns; three things stand by the thumb', await taps(p));
  await step('1-three', p);
  const three = await offers(p);
  holds('one is a deed and the last is the way out', three.length === 3 && three.at(-1)[0] === 'leave' && three.some(([d]) => !['say', 'leave'].includes(d)), three.map((o) => o[2]).join(' | '));
  const shown = await p.evaluate(() => ((m) => [m.world.wants('rar', [], m.day, 'home').shown].flat())(window.walk.voyage.minds));
  holds('he begins with what he would like today', shown.includes((await last(p))[6]), (await last(p))[6]);
  await p.click('#offers button:nth-of-type(1)');
  await until(p, () => window.walk.voyage.minds.log.at(-1)[2] === 'said', null, 4000);
  holds('what one says is answered', (await last(p))[6].length > 0, (await last(p))[6]);
  const says = async (words) => {
    await p.click('#offers button.own');
    await p.fill('#own-words', words);
    await step('2-own', p);
    await p.keyboard.press('Enter');
    await until(p, () => window.walk.voyage.minds.log.at(-1)[2] === 'words', null, 4000);
    return last(p);
  };
  const machine = await says('are you a robot?');
  holds('asked, he says that a computer plays him', /computer plays me/.test(machine[6]), machine[6]);
  const castle = await says('can we sail to the castle?');
  holds('a far place is hearsay', /They say/.test(castle[6]), castle[6]);
  const both = await says('shall we do it together?');
  holds('what is offered to him gets its answer', /^Together/.test(both[6]) && both[4] === 'come', both[6]);
  await says('where is zer?');
  await p.evaluate(() => {
    const { minds: m } = window.walk.voyage;
    m.ends();
    m.hand.with = 0;
    m.hand.sit();
  });
  await stands(p, 1312, 866, 1330, 860);
  holds('whom he points out is marked from anywhere', await until(p, () => window.walk.voyage.minds.markFor?.id === 'zer', null, 3000));
  await step('3-out', p);
  await stands(p, 1338.2, 873.9, 1340.1, 872.9, -0.2);
  await wait(900);
  holds('the old woman at the dock\'s end has the same mark', await taps(p));
  await step('4-zer', p);
  const rude = await says('you are stupid');
  holds('whoever is rude is left standing', rude[4] === 'walk' && rude[5] === 'away' && !(await offers(p)).length, rude[6]);
  await stands(p, 1331.9, 873.8, 1331.4, 875.2);
  await wait(900);
  await taps(p);
  await p.click('#offers button.deed');
  holds('whoever sits with Niloth long enough has given her what she wanted', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[1] === 'niloth' && r[2] === 'granted'), null, 20000), (await rows(p)).join(', '));
  await wait(1500);
  await step('5-sat', p);
}

const carries = (p) => p.evaluate(() => {
  const to = [[1318.2, 865], [1317, 879.6]], { voyage: v, state } = window.walk;
  window.goes = setInterval(() => {
    const [a, z] = v.mast.at;
    if (v.mast.laid.length) return clearInterval(window.goes), state.keys.clear();
    if (to.length > 1 && Math.hypot(to[0][0] - a, to[0][1] - z) < 0.8) to.shift();
    state.yaw = Math.atan2(to[0][0] - a, to[0][1] - z);
    state.keys.add('KeyW');
  }, 50);
});

const KasLooks = 20818;

async function mast() {
  const p = await begins();
  await p.evaluate((day) => Object.defineProperty(window.walk.voyage.minds, 'day', { get: () => day }), KasLooks);
  await stands(p, 1323.6, 855.6, 1324.6, 853.9, -0.2);
  await wait(700);
  await taps(p);
  await step('0-kas', p);
  holds('Kas points, and wants one to look there', (await last(p))[4] === 'point', (await last(p))[6]);
  await p.evaluate(() => window.walk.voyage.minds.chooses({ do: 'look', with: 'caps', say: 'Look' }));
  holds('whoever looks has done what he wished', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[1] === 'kas' && r[3] === 'look'), null, 9000));
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await stands(p, 1321.8, 855.6, 1323.2, 854);
  await wait(400);
  await p.evaluate(() => window.walk.voyage.mast.takes(window.walk.voyage.mast.free().e));
  holds('one drags the long mast alone, and Kas takes the other end', await until(p, () => window.walk.voyage.mast.mates.length === 1 && window.walk.voyage.minds.kas.job?.holds, null, 15000), (await p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'kas').at(-1).slice(4))).join(' '));
  await wait(800);
  await step('1-both', p);
  const from = Date.now();
  await carries(p);
  holds('they lay it on its crutches', await until(p, () => window.walk.voyage.mast.laid.length === 1, null, 40000), `${((Date.now() - from) / 1000).toFixed(0)} s`);
  holds('with a ribbon in his colour too', await p.evaluate(() => window.walk.voyage.mast.laid[0][1] === window.walk.voyage.minds.kas.who));
  await stands(p, 1322.4, 875, 1317, 879.4, 0);
  holds('and he says that it lies', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'kas' && ['granted', 'mast lies'].includes(l[3])), null, 15000), (await rows(p)).join(', '));
  await step('2-lies', p);
  holds('then he goes back to where the next one lies', await until(p, () => window.walk.voyage.minds.kas.sits && window.walk.voyage.minds.kas.spot[2] < 857, null, 100000));
}

async function word() {
  const p = await begins();
  await stands(p, 1338.2, 873.9, 1340.1, 872.9, -0.2);
  await wait(700);
  await p.evaluate(() => {
    const { minds: m } = window.walk.voyage;
    m.adds('zer', 'met', '');
    m.adds('zer', 'granted', 'company');
    m.soon = [];
  });
  await taps(p);
  const spoke = await last(p), first = await offers(p);
  holds('Zer looks over at the caps and speaks of an amber one', spoke[5] === 'caps' && /amber/.test(spoke[6]), spoke[6]);
  await step('0-zer', p);
  await p.evaluate(() => window.walk.voyage.minds.chooses(window.walk.voyage.minds.beside.offers.find((o) => o.with === 'amber')));
  holds('asked whose it was, she says so', await until(p, () => window.walk.voyage.minds.all.words().includes('zers'), null, 5000), `${first.map((o) => o[2]).join(' | ')}: ${(await last(p))[6]}`);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, c = v.headOf('cap-landing');
    v.minds.ends();
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    v.brings('cap-landing');
    v.worker.postMessage({ leg: 1, castOff: true, puts: [...d.map((x, i) => x + (c[i] - x) * 0.93), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
  });
  holds('over at the caps', await until(p, () => window.walk.key === 'cap-landing' && window.walk.voyage.minds.widow, null, 40000));
  await stands(p, 299, 136.6, 297.7, 138.7, 0.05);
  holds('the widow has something to say to whoever lands', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'widow' && l[3] === 'lands'), null, 15000), (await last(p))[6]);
  await until(p, () => !window.walk.voyage.minds.widow.job, null, 25000);
  await stands(p, 298.7, 136.8, 297.7, 138.7, 0.05);
  await wait(400);
  await taps(p);
  const tell = (await offers(p)).find((o) => o[0] === 'tell');
  holds('and there the word is one of the three things', tell?.[1] === 'zers', (await offers(p)).map((o) => o[2]).join(' | '));
  await step('1-widow', p);
  await p.evaluate(() => window.walk.voyage.minds.chooses(window.walk.voyage.minds.beside.offers.find((o) => o.do === 'tell')));
  holds('told, she turns to the lantern and calls it by its name', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'told', null, 5000) && (await last(p))[5] === 'amber', (await last(p))[6]);
  await wait(900);
  await step('2-name', p);
  await until(p, () => window.walk.voyage.minds.beside.offers?.some((o) => o.with === 'zer'), null, 5000);
  await p.evaluate(() => window.walk.voyage.minds.chooses(window.walk.voyage.minds.beside.offers.find((o) => o.with === 'zer')));
  holds('and gives a word for the way back', await until(p, () => window.walk.voyage.minds.all.words().includes('kept'), null, 5000), (await last(p))[6]);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, s = v.crossing.home.seaWay;
    v.minds.ends();
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    v.worker.postMessage({ leg: 2, castOff: true, puts: [d[0] + s[0] * 5, d[1] + s[1] * 5, (Math.atan2(-s[0], -s[1]) * 180) / Math.PI] });
  });
  await until(p, () => window.walk.key === 'home-village', null, 30000);
  await stands(p, 1338.2, 873.9, 1340.1, 872.9, -0.2);
  holds('Zer hears who has come', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'lands', null, 15000), (await last(p))[6]);
  await wait(2500);
  await taps(p);
  await step('3-back', p);
  await p.evaluate(() => window.walk.voyage.minds.chooses(window.walk.voyage.minds.beside.offers.find((o) => o.do === 'tell')));
  holds('and hears who kept it', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'told', null, 5000), (await last(p))[6]);
  holds('both have what they wished to know', ((all) => all.includes('widow granted name') && all.includes('zer granted amber'))(await rows(p)));
}

async function widow() {
  const p = await begins('caps');
  await p.evaluate(() => (window.walk.voyage.minds.triesAt = 0));
  await stands(p, 300, 131.5, 299, 137, 0.12);
  holds('she hauls the line down alone', await until(p, () => window.walk.voyage.minds.widow.job?.does === 'hauls' && window.walk.voyage.ways.thing.down > 0.6, null, 20000));
  await step('0-hauls', p);
  holds('lets go, and is too late', await until(p, () => window.walk.voyage.minds.widow.job?.does === 'late' && window.walk.voyage.minds.widow.job.there && window.walk.voyage.ways.thing.down < 0.45, null, 15000));
  await until(p, () => !window.walk.voyage.minds.widow.job, null, 15000);
  await stands(p, 298.7, 136.8, 297.7, 138.7, 0.05);
  await wait(400);
  await taps(p);
  await p.click('#offers button.deed');
  holds('asked to, one takes the post', await until(p, () => window.walk.voyage.ways.thing.hauls, null, 15000));
  holds('and she sees to the old one', await until(p, () => window.walk.voyage.minds.widow.job?.does === 'tends' && window.walk.voyage.minds.widow.job.there, null, 15000));
  await step('1-tends', p);
  holds('it burns brighter from then on', await until(p, () => window.walk.voyage.ways.thing.tended, null, 15000), (await rows(p)).join(', '));
  await p.evaluate(() => window.walk.voyage.ways.thing.lets());
  await until(p, () => !window.walk.voyage.minds.widow.job && window.walk.voyage.ways.thing.down < 0.1, null, 20000);
  await stands(p, 303, 164.4, 303.6, 166, -0.3);
  await p.evaluate(() => window.walk.voyage.ways.thing.takes());
  holds('whoever is alone with a lantern is not alone: she hauls', await until(p, () => window.walk.voyage.ways.thing.keeper?.hauls && window.walk.voyage.ways.thing.down > 0.9, null, 25000));
  await stands(p, 300.7, 138.3, 298, 136.4, 0.05);
  await wait(500);
  await step('2-for-one', p);
  await p.evaluate(() => window.walk.voyage.ways.thing.hangs());
  await stands(p, 301, 140, 297.7, 138.7, 0);
  holds('and has a word for it', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'widow' && l[3] === 'hung'), null, 50000), (await last(p))[6]);
}

async function sea() {
  const p = await begins();
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.minds.adds('rar', 'met', '');
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    v.minds.hand.boards();
    const d = v.crossing.home.dockHead, c = v.headOf('cap-landing');
    v.worker.postMessage({ leg: 1, castOff: true, puts: [...d.map((x, i) => x + (c[i] - x) * 0.2), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
    window.told = [];
    window.did = new Set();
    window.listens = setInterval(() => {
      const { minds: m } = v, line = m.lines[0];
      if (m.hand.did) window.did.add(m.hand.did);
      if (line && window.told.at(-1)?.text !== line.text) window.told.push({ text: line.text, at: m.clock });
    }, 60);
  });
  await wait(1500);
  await p.evaluate(() => window.walk.voyage.uses(true));
  await until(p, () => window.did.has('beats'), null, 40000);
  await step('0-beats', p);
  holds('a gull comes low and he ducks', await until(p, () => window.walk.voyage.minds.hand.ducks > 1 && window.walk.voyage.low_, null, 40000));
  await wait(900);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, at = v.minds.hand.spot, me = v.feet();
    v.page.state.yaw = Math.atan2(at[0] - me[0], at[2] - me[2]);
  });
  await step('1-ducks', p);
  holds('he does several things and says none of them', await until(p, () => window.did.size > 3, null, 50000), (await p.evaluate(() => [...window.did])).join(', '));
  await p.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, c = v.headOf('cap-landing');
    v.brings('cap-landing');
    v.worker.postMessage({ puts: [...d.map((x, i) => x + (c[i] - x) * 0.7), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
    setTimeout(() => v.worker.postMessage({ puts: [...d.map((x, i) => x + (c[i] - x) * 0.9), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] }), 2500);
  });
  holds('one steers for the pier, and he takes the sail down and rows her in', await until(p, () => window.walk.key === 'cap-landing' && window.walk.voyage.sailDown && window.walk.voyage.minds.hand.job?.does === 'row', null, 60000));
  await step('2-lands', p);
  const told = await p.evaluate(() => window.told), gaps = told.slice(1).map((t, i) => Math.round(t.at - told[i].at));
  holds('at most a line each half minute', gaps.every((g) => g >= 29), told.map((t) => `${Math.round(t.at)}: ${t.text}`).join(' / '));
}

async function crosses() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await wait(900);
  await taps(p);
  const picks = async (does) => {
    const i = (await offers(p)).findIndex(([d]) => d === does);
    if (i >= 0) await p.click(`#offers button:nth-of-type(${i + 1})`);
    return i >= 0;
  };
  holds('asked to come, he comes', await picks('come') && await until(p, () => window.walk.voyage.minds.hand.comes && window.walk.voyage.minds.beside.offers?.some((o) => o.do === 'board'), null, 5000), (await last(p))[6]);
  holds('and one goes to the raft by one tap', await picks('board') && await until(p, () => window.walk.voyage.on === 'raft', null, 45000));
  holds('he walks along the dock and steps aboard', await until(p, () => window.walk.voyage.minds.hand.on === 'raft', null, 25000), await p.evaluate(() => { const { hand: h } = window.walk.voyage.minds; return `${h.walker?.at.map((x) => x.toFixed(1)) ?? 'aboard'}, ${h.toBoard?.toFixed(1)} s, ${h.job?.does}, comes ${h.comes}, stuck ${h.walker?.stuck.toFixed(1)}`; }));
  await p.evaluate(() => window.walk.voyage.minds.begins('rar'));
  await until(p, () => window.walk.voyage.minds.beside.offers, null, 5000);
  await p.evaluate(() => window.walk.voyage.minds.chooses({ do: 'row', with: 'oar', say: 'You steer.' }));
  const at = () => p.evaluate(() => {
    const { voyage: v } = window.walk, c = v.headOf('cap-landing');
    return { home: Math.round(v.dockFar), caps: Math.round(Math.hypot(v.row[0] - c[0], v.row[2] - c[1])), steers: v.minds.steers };
  });
  await wait(5000);
  await step('0-rows-out', p);
  holds('he rows her clear of the dock, sets the sail and steers for the caps', await until(p, () => window.walk.voyage.minds.steers && window.walk.voyage.dockFar > 60, null, 70000), JSON.stringify(await at()));
  await step('1-steers', p);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, c = v.headOf('cap-landing');
    v.brings('cap-landing');
    v.worker.postMessage({ puts: [...d.map((x, i) => x + (c[i] - x) * 0.88), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
  });
  holds('and lands her at the pier', await until(p, () => window.walk.key === 'cap-landing' && window.walk.voyage.minds.hand.job === null, null, 90000) && (await at()).caps < 12, JSON.stringify(await at()));
  await step('2-there', p);
  await stands(p, 299.8, 113, 300, 130);
  holds('he steps ashore after one, and has what he wanted: a place on one\'s raft', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[1] === 'rar' && r[2] === 'sailed'), null, 20000) && (await rows(p)).includes('rar granted raft'), (await rows(p)).join(', '));
  holds('he says so and wears one\'s colour', await until(p, () => window.walk.voyage.minds.log.some((l) => l[0] === 'rar' && l[3] === 'granted') && window.walk.voyage.minds.hand.band, null, 15000), (await p.evaluate(() => window.walk.voyage.minds.log.find((l) => l[0] === 'rar' && l[3] === 'granted')?.[6])));
  await wait(500);
  await step('3-ashore', p);
  holds('and leads the way to the line where he would hang one', await until(p, () => Math.hypot(window.walk.voyage.minds.hand.spot[0] - 300.3, window.walk.voyage.minds.hand.spot[2] - 137) < 4, null, 40000));
}

async function lamp() {
  const p = await begins('caps');
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.minds.adds('rar', 'met', '');
    v.minds.hand.boards();
  });
  await stands(p, 303.2, 164.4, 303.6, 166, -0.3);
  holds('he is ashore too', await until(p, () => window.walk.voyage.minds.hand.on === null && window.walk.voyage.minds.hand.far() < 12, null, 20000));
  await p.evaluate(() => window.walk.voyage.ways.thing.takes());
  holds('one takes a lantern, and he goes to the post and hauls', await until(p, () => window.walk.voyage.ways.thing.down > 0.9, null, 25000));
  await stands(p, 300.7, 138.3, 298, 136.4, 0.05);
  await wait(900);
  await step('0-hauls', p);
  holds('one hangs it while he holds the line', await p.evaluate(() => {
    const l = window.walk.voyage.ways.thing;
    return l.near(l.wants) && l.wants.does === 'hangs' && l.hangs() && l.hung.at(-1)[1] === window.walk.voyage.minds.hand.who;
  }));
  await wait(700);
  holds('both remember it', (await rows(p)).includes('rar hung lantern'), (await rows(p)).join(', '));
  await wait(3500);
  await step('1-hangs', p);
  await stands(p, 295.2, 135.8, 300, 137, 0.05);
  await p.evaluate(() => {
    const l = window.walk.voyage.ways.thing;
    l.cheer = 0;
    window.hauling = setInterval(() => l.hauls || l.hauls_(), 300);
  });
  holds('one hauls, and he fetches a lantern and hangs it', await until(p, () => window.walk.voyage.ways.thing.hung.at(-1)?.[0] === window.walk.voyage.minds.hand.who, null, 45000));
  await p.evaluate(() => clearInterval(window.hauling));
  await step('2-he-hung', p);
}

async function beached() {
  const p = await begins();
  await stands(p, 1317, 879, 1312, 876);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ furls: true, puts: [...v.frame.world(1313, 893), 200] });
  });
  await wait(2500);
  await until(p, () => window.walk.voyage.minds.hand.walker, null, 9000);
  await p.evaluate(() => {
    const { minds: m, pose } = window.walk.voyage, { body } = window.walk.voyage.here;
    m.adds('rar', 'met', '');
    m.hand.comes = true;
    m.hand.walker.puts([body.at[0] - 1.6, body.at[1], body.at[2]]);
    m.begins('rar');
    window.off = Math.hypot(pose.at[0] - body.at[0], pose.at[2] - body.at[2]);
  });
  await until(p, () => window.walk.voyage.minds.beside.offers?.some((o) => o.do === 'board'), null, 6000);
  await step('0-asks', p);
  await p.evaluate(() => window.walk.voyage.minds.chooses({ do: 'board', with: 'raft', say: 'To the raft' }));
  holds('the way to the raft leads to where she lies', await until(p, () => window.walk.voyage.on === 'raft', null, 45000), await p.evaluate(() => `she lay ${window.off.toFixed(0)} m off`));
  holds('and he steps aboard there too', await until(p, () => window.walk.voyage.minds.hand.on === 'raft', null, 30000));
  await wait(800);
  await step('1-aboard', p);
}

async function mountain() {
  const p = await begins();
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.minds.adds('rar', 'met', '');
    v.boards(v.pose.out([0.3, 0.02, 0.2]), [0.3, 0.02, 0.2]);
    v.climb = null;
    v.minds.hand.boards();
    v.minds.chooses({ do: 'leave', with: '', say: '' });
  });
  await until(p, () => window.walk.voyage.minds.hand.on === 'raft' && window.walk.voyage.minds.hand.far() < 3, null, 9000);
  await p.evaluate(() => window.walk.voyage.minds.begins('rar'));
  await until(p, () => window.walk.voyage.minds.beside.offers, null, 5000);
  await p.evaluate(() => window.walk.voyage.minds.chooses({ do: 'row', with: 'oar', say: 'You steer.' }));
  holds('while he steers, the other way can be chosen', await until(p, () => window.walk.voyage.minds.beside.offers?.some((o) => o.do === 'point' && o.with === 'mountain'), null, 6000), `${(await offers(p)).map((o) => o[2]).join(' | ')}; ${JSON.stringify(await p.evaluate(() => { const { minds: m, on } = window.walk.voyage; return [on, m.meets?.id, m.asking?.id, m.hand.job?.does, m.log.slice(-3)]; }))}`);
  await p.click(`#offers button:nth-of-type(${(await offers(p)).findIndex((o) => o[1] === 'mountain') + 1})`);
  holds('shown the mountain, he says so and makes for it', await until(p, () => window.walk.voyage.minds.hand.job?.to === 'mountain' && window.walk.voyage.minds.log.at(-1)[6], null, 5000), (await last(p))[6]);
  await wait(1200);
  await step('0-chosen', p);
  const off = () => p.evaluate(() => {
    const { voyage: v } = window.walk, c = v.headOf('cone-landing');
    return Math.round(Math.hypot(v.row[0] - c[0], v.row[2] - c[1]));
  });
  holds('he is under way to it', await until(p, () => window.walk.voyage.minds.steers && window.walk.voyage.dockFar > 60 && window.walk.voyage.ways.toward(window.walk.voyage.ways.at) === 'cone-landing', null, 80000), `${await off()} m to go`);
  await step('1-way', p);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, d = v.crossing.home.dockHead, c = v.headOf('cone-landing'), at = (k) => v.worker.postMessage({ puts: [...d.map((x, i) => x + (c[i] - x) * k), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] });
    v.brings('cone-landing');
    at(0.3);
    setTimeout(() => at(0.86), 1500);
  });
  holds('he has a word for it when it stands before them', await until(p, () => window.walk.voyage.minds.log.some((l) => l[3] === 'nears' && /breathes/.test(l[6])), null, 30000), (await last(p))[6]);
  await step('2-nears', p);
  holds('and lands her at the mole', await until(p, () => window.walk.key === 'cone-landing' && window.walk.voyage.minds.hand.job === null, null, 90000) && (await off()) < 12, `${await off()} m`);
  await stands(p, 450, 268, 450, 300);
  holds('he steps ashore after one', await until(p, () => window.walk.voyage.minds.hand.on === null && window.walk.voyage.minds.hand.far() < 12, null, 20000));
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ puts: [...v.frame.world(445.2, 262), 160] });
    v.moors();
  });
  await wait(1200);
  await stands(p, 449.4, 261, 447.6, 266);
  await until(p, () => window.walk.voyage.thing?.wants?.does === 'takesLamp' && window.walk.voyage.tied, null, 9000);
  await p.evaluate(() => {
    window.wasAboard = false;
    const t = window.walk.voyage.thing;
    Object.assign(t, { walking: 28, walksFor: 'takesLamp' });
    window.looksOn = setInterval(() => (window.wasAboard ||= window.walk.voyage.on === 'raft'), 50);
  });
  holds('one goes to the red lamp beside the raft and is not taken aboard for it', await until(p, () => window.walk.voyage.thing.has === 3, null, 9000) && !(await p.evaluate(() => (clearInterval(window.looksOn), window.wasAboard))));
  await p.evaluate(() => window.walk.voyage.thing.lets());
  await stands(p, 456.4, 302.4, 456.4, 303.6);
  await until(p, () => window.walk.voyage.thing?.stones, null, 9000);
  await wait(600);
  await p.evaluate(() => window.walk.voyage.thing.takesPipe());
  await stands(p, 457.3, 304, 459.4, 306.6);
  holds('one takes a pipe, and he goes to the bellows', await until(p, () => window.walk.voyage.minds.hand.job?.does === 'fire' && window.walk.voyage.minds.hand.strokes > 2, null, 30000), (await rows(p)).join(', '));
  await step('3-bellows', p);
  holds('the glass is blown by both', await until(p, () => window.walk.voyage.thing.has === 2 && window.walk.voyage.thing.made === window.walk.voyage.minds.hand.who, null, 30000));
  await stands(p, 443.3, 303.4, 443.3, 305.4, 0.1);
  await wait(500);
  await p.evaluate(() => window.walk.voyage.thing.hangs());
  holds('hung in the colours of both, and remembered', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[2] === 'blew'), null, 5000), (await rows(p)).join(', '));
  await wait(2500);
  await step('4-hung', p);
  holds('from there he makes for home', await p.evaluate(() => window.walk.voyage.minds.heads()) === 'home');
}

async function gift() {
  const p = await begins();
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.drift.sets(1, 2, v.me);
  });
  await stands(p, 1331.9, 873.8, 1331.4, 875.2);
  await wait(900);
  holds('what the sea gave is still in one\'s hand ashore', await p.evaluate(() => window.walk.voyage.minds.held === 'driftwood'));
  await step('0-holds', p);
  await until(p, () => window.walk.voyage.minds.markFor, null, 5000);
  await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  holds('Niloth takes it', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[4] === 'take', null, 5000), (await last(p))[6]);
  await wait(700);
  await step('1-takes', p);
  holds('it is out of one\'s hand, and remembered', await p.evaluate(() => window.walk.voyage.minds.held === null) && (await rows(p)).includes('niloth gave driftwood'), (await rows(p)).join(', '));
}

async function comes() {
  const p = await begins();
  await stands(p, 1331.6, 876.9, 1332, 874.8, 0.3);
  await p.evaluate(() => (window.walk.voyage.here.body.at[1] = -1.2));
  await wait(1200);
  holds('from under the dock nobody is to be spoken to', await p.evaluate(() => !window.walk.voyage.minds.markFor));
  await stands(p, 1318, 862, 1324.6, 853.9);
  holds('Kas is marked from afar', await until(p, () => window.walk.voyage.minds.markFor?.away && window.walk.voyage.minds.markFor.id === 'kas', null, 6000));
  await step('0-afar', p);
  await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  holds('and one tap walks one there and turns him', await until(p, () => window.walk.voyage.minds.meets?.id === 'kas', null, 20000));
  await wait(1500);
  await step('1-there', p);
  await p.evaluate(() => {
    const { minds: m } = window.walk.voyage;
    m.ends();
    m.own.rows.length = m.all.rows.length = 0;
  });
  await stands(p, 1311, 869, 1300, 868);
  holds('whoever has met nobody for a while is come up to', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[3] === 'comes', null, 40000), (await last(p))?.[6]);
  await p.evaluate(() => {
    const { voyage: v, state } = window.walk, at = v.minds.hand.spot, me = v.minds.player;
    state.yaw = Math.atan2(at[0] - me[0], at[2] - me[2]);
  });
  await wait(900);
  await step('2-comes', p);
  holds('and can answer', await taps(p));
}

const hisAt = (p) => p.evaluate(() => {
  const { hand: h } = window.walk.voyage.minds, f = h.friend;
  return { at: f?.at?.map((x) => Math.round(x * 10) / 10) ?? null, on: h.on, mine: h.mine, sits: h.sits, does: h.job?.does ?? null, with: h.with, term: h.term, who: h.who, steers: h.steers };
}), apart = (a, b) => (a.at && b.at ? Math.hypot(a.at[0] - b.at[0], a.at[2] - b.at[2]) : 99);

async function two() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await p.evaluate(() => {
    const { minds: m } = window.walk.voyage;
    m.adds('rar', 'met', '');
    Object.assign(m.hand, { comes: true, sits: false });
  });
  await stands(p, 1326, 873.2, 1339, 875.2);
  await wait(1500);
  const q = await b.opens(p.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await goes(q, 'Ben');
  await until(q, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage?.minds?.hand?.heard, null, 40000);
  await stands(q, 1328.4, 872.9, 1324, 872.8);
  await wait(3500);
  const [a, c] = [await hisAt(p), await hisAt(q)];
  holds('a friend who comes finds Rar where he is, beside whom he goes with', a.mine && !c.mine && apart(a, c) < 1 && c.with === a.with, JSON.stringify([a, c]));
  await step('0-ann', p);
  await step('0-ben', q);
  holds('and the ribbon he ties is one and the same', a.who === c.who);
  await p.evaluate(() => window.walk.voyage.minds.begins('rar'));
  holds('what he says to one the other hears', await until(q, () => window.walk.voyage.minds.lines[0]?.text && window.walk.voyage.minds.lines[0].one === window.walk.voyage.minds.hand, null, 6000), await q.evaluate(() => window.walk.voyage.minds.lines[0]?.text ?? ''));
  await p.evaluate(() => window.walk.voyage.minds.ends());
  const aboard = (o, x) => o.evaluate((x) => {
    const { voyage: v } = window.walk;
    if (!v.touched && v.fleet.size) v.goesWith([...v.fleet.keys()][0]);
    v.boards(v.pose.out([x, 0.02, 0.2]), [x, 0.02, 0.2]);
    v.climb = null;
  }, x);
  await aboard(p, 0.4);
  await wait(1500);
  await aboard(q, -0.4);
  holds('he comes aboard, and both see him there', await until(p, () => window.walk.voyage.minds.hand.on === 'raft', null, 25000) && await until(q, () => window.walk.voyage.minds.hand.on === 'raft' && window.walk.voyage.minds.hand.friend?.at, null, 6000));
  await wait(1500);
  await q.evaluate(() => {
    const { voyage: v } = window.walk, at = v.minds.hand.spot, me = v.feet();
    v.page.state.yaw = Math.atan2(at[0] - me[0], at[2] - me[2]);
  });
  await step('1-ben-aboard', q);
  await q.evaluate(() => window.walk.voyage.minds.begins('rar'));
  await until(q, () => window.walk.voyage.minds.beside.offers, null, 5000);
  await q.evaluate(() => window.walk.voyage.minds.chooses({ do: 'row', with: 'oar', say: 'You steer.' }));
  holds('the friend may ask him to steer, and he does', await until(p, () => ['steer', 'row'].includes(window.walk.voyage.minds.hand.job?.does), null, 6000) && await until(p, () => window.walk.voyage.minds.steers && window.walk.voyage.dockFar > 40, null, 70000), JSON.stringify(await hisAt(p)));
  holds('and the friend sees him at the oar', await until(q, () => window.walk.voyage.minds.hand.steers && window.walk.voyage.steersman, null, 5000), JSON.stringify(await hisAt(q)));
  for (const [o, name] of [[p, 'ann'], [q, 'ben']]) {
    await o.evaluate(() => {
      const { voyage: v } = window.walk, at = v.minds.hand.spot, me = v.feet();
      v.minds.ends();
      Object.assign(v.page.state, { yaw: Math.atan2(at[0] - me[0], at[2] - me[2]), pitch: -0.2 });
    });
    await wait(500);
    await step(`2-steers-${name}`, o);
  }
  const far = await q.evaluate(() => window.walk.voyage.dockFar);
  await p.close();
  holds('who took him along closes the page, and he sails on', await until(q, () => window.walk.voyage.minds.hand.mine && window.walk.voyage.minds.hand.on === 'raft', null, 12000) && await until(q, (was) => window.walk.voyage.minds.steers && window.walk.voyage.dockFar > was + 15, far, 40000), JSON.stringify(await hisAt(q)));
  await step('3-sails-on', q);
}

async function again() {
  const p = await begins('caps');
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.minds.adds('rar', 'met', '');
    v.minds.hand.boards();
  });
  await stands(p, 300, 128, 300, 137, 0.05);
  await until(p, () => window.walk.voyage.minds.hand.on === null && window.walk.voyage.minds.hand.home === 'caps' && window.walk.voyage.minds.hand.walker, null, 20000);
  await p.evaluate(() => {
    const { hand } = window.walk.voyage.minds;
    hand.comes = false;
    hand.sit();
  });
  await wait(4500);
  const was = await hisAt(p);
  await p.reload();
  await goes(p);
  holds('the page is loaded anew, and Rar is where one left him', await until(p, () => window.walk.key === 'cap-landing' && window.walk.voyage.minds?.hand?.mine && window.walk.voyage.minds.hand.friend?.at, null, 40000) && apart(was, await hisAt(p)) < 2, JSON.stringify([was, await hisAt(p)]));
}

async function evening() {
  const p = await begins(), t0 = Date.now(), written = [], spokenBy = { rar: 'Rar', zer: 'Zer', kas: 'Kas', niloth: 'Niloth', loth: 'Loth', widow: 'the widow', pilot: 'the pilot', blower: 'the glass-blower', player: 'I' };
  await p.evaluate(() => {
    sessionStorage.setItem('asked', '1');
    window.wrote = [];
    window.moments = [];
    const { minds: all } = window.walk.voyage, moment = all.moment.bind(all);
    all.moment = (id, more) => {
      const told = moment(id, more);
      window.moments.push({ at: all.clock, told: JSON.parse(JSON.stringify(told)) });
      return told;
    };
    let did = '', on = null, key = '', lines = 0, has = '';
    window.writes = setInterval(() => {
      const { voyage: v, key: k } = window.walk, { minds: m } = v, h = m.hand;
      if (h.did && `${h.did} ${h.nth}` !== did) did = `${h.did} ${h.nth}`, window.wrote.push({ at: m.clock, did: h.did });
      if ((v.on ?? '') !== on) on = v.on ?? '', window.wrote.push({ at: m.clock, where: on === 'raft' ? 'aboard' : on === 'sea' ? 'in the water' : 'ashore' });
      if (k !== key) key = k, window.wrote.push({ at: m.clock, place: k });
      for (; lines < m.log.length; lines++) window.wrote.push({ at: m.clock, log: m.log[lines] });
      const jobs = [h.job?.does, m.kas.job?.does === 'mast' ? 'kas mast' : '', m.widow?.job?.does, ...['loth', 'pilot'].map((k) => (m.hold.has && m.souls.get(k)?.job?.there ? `${k} ${m.souls.get(k).job.does}` : ''))].filter(Boolean).join(', ');
      if (jobs !== has) has = jobs, window.wrote.push({ at: m.clock, jobs });
    }, 100);
  });
  const log = (what) => written.push({ at: (Date.now() - t0) / 1000, what }) && console.log(`    ${what}`), now = async (test, ms = 30000, arg = null) => until(p, test, arg, ms);
  const faces = async (id) => p.evaluate((id) => {
    const { voyage: v, state } = window.walk, one = v.minds.who(id), at = one?.at ?? one?.spot, me = v.minds.player;
    if (at) Object.assign(state, { yaw: Math.atan2(at[0] - me[0], at[2] - me[2]), pitch: -0.08 });
  }, id);
  const meets = async (id) => {
    for (let i = 0; i < 16; i++) {
      await faces(id);
      await wait(500);
      if (await p.evaluate((id) => window.walk.voyage.minds.markFor?.id === id, id)) {
        await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
        if (await now((id) => window.walk.voyage.minds.meets?.id === id && window.walk.voyage.minds.beside.offers, 25000, id)) return true;
      }
      await wait(1200);
    }
    log(`${id} gives no sign: ${await p.evaluate((id) => { const { minds: m } = window.walk.voyage, o = m.who(id); return JSON.stringify([m.player, o?.far(m.player), m.open()?.id, m.meets?.id, m.asking?.id, !!m.overhears.now, o?.job?.does]); }, id)}`);
    return false;
  }, picks = async (...ways) => {
    await now(() => window.walk.voyage.minds.beside.offers && !document.getElementById('offers').classList.contains('waits'), 9000);
    await wait(2600);
    const all = await offers(p), i = all.findIndex(([d, w]) => ways.some((x) => `${d} ${w}`.trim() === x));
    if (i >= 0) await p.click(`#offers button:nth-of-type(${i + 1})`);
    log(`${i >= 0 ? 'picks' : 'does not find'} ${ways[0]} among ${all.map((o) => o[2]).join(' | ')}`);
    return i >= 0;
  }, walks = async (points, near = 1.2) => {
    for (const [x, z] of points) await p.evaluate(([x, z, near]) => new Promise((r) => {
      const { voyage: v, state } = window.walk, from = Date.now(), t = setInterval(() => {
        const [a, , b] = v.here.body.at;
        if (Math.hypot(x - a, z - b) < near || Date.now() - from > 25000) return clearInterval(t), state.keys.delete('KeyW'), r();
        state.yaw = Math.atan2(x - a, z - b);
        state.keys.add('KeyW');
      }, 50);
    }), [x, z, near]);
  }, had = (row, ms = 25000) => now((row) => window.walk.voyage.minds.own.rows.some((r) => r.slice(1, 4).join(' ').trim() === row), ms, row);
  await stands(p, 1336.4, 874.8, 1340, 873);
  await wait(2500);
  holds('Zer, and one sits with her', await meets('zer') && await picks('sit') && await had('zer granted company'));
  await wait(6000);
  await picks('leave');
  await wait(1500);
  holds('she speaks of the amber one', await meets('zer') && await picks('say amber') && await had('zer heard zers'));
  await wait(3500);
  await step('0-zer', p);
  await picks('leave');
  await walks([[1331, 874.2]]);
  holds('Niloth', await meets('niloth') && await picks('say rar') && await picks('leave'));
  await walks([[1323.2, 872.8], [1320.9, 876.2], [1318, 878]], 0.8);
  holds('Loth, and one holds the end of her cord', await meets('loth') && await picks('haul cord') && await had('loth granted cord', 40000));
  await wait(6000);
  await step('8-cord', p);
  holds('she speaks of a pole', await meets('loth') && await picks('say pole') && await had('loth heard foot'));
  await wait(3500);
  await picks('leave');
  await walks([[1317.5, 872.9], [1323.2, 872.8]]);
  holds('Rar, and one stays for the verse', await meets('rar') && await picks('sit') && await had('rar granted verse'));
  await wait(6000);
  await step('1-verse', p);
  holds('he would like to come', (await picks('come', 'leave')) && (await p.evaluate(() => window.walk.voyage.minds.hand.comes) || (await meets('rar') && await picks('come'))));
  holds('aboard', await picks('board raft') && await now(() => window.walk.voyage.on === 'raft' && window.walk.voyage.minds.hand.on === 'raft', 60000));
  await wait(3000);
  holds('he steers', await meets('rar') && await picks('row oar'));
  await wait(2500);
  await picks('leave');
  await now(() => window.walk.voyage.dockFar > 250, 200000);
  await faces('rar');
  await step('2-crossing', p);
  holds('they land at the caps', await now(() => window.walk.key === 'cap-landing' && window.walk.voyage.minds.hand.job === null && window.walk.voyage.tied, 280000));
  await step('3-pier', p);
  await p.evaluate(() => {
    const { voyage: v } = window.walk, { body } = v.here, at = v.minds.hand.spot, z = Math.max(108, Math.min(120, at[2] + 4));
    body.set(300, undefined, z);
    v.leaves([...body.at]);
    v.moors();
  });
  log('steps on to the pier');
  await now(() => window.walk.voyage.minds.hand.on === null, 15000);
  await walks([[300, 116.5]]);
  await wait(2500);
  holds('the pilot is told whose foot it is', await meets('pilot') && await picks('tell foot') && await had('pilot granted foot'));
  await wait(3500);
  holds('and one holds his pole', await picks('haul pole') && await had('pilot granted pole', 45000));
  await wait(9000);
  await step('9-pole', p);
  await meets('pilot');
  await wait(2500);
  holds('he has a word for the mountain', await picks('say fire', 'say deep'));
  await wait(3000);
  await picks('leave');
  await walks([[300, 126], [299.6, 134.5], [299, 136]]);
  await wait(5000);
  holds('the widow is told whose it is', await meets('widow') && (await picks('tell zers')) && await had('widow granted name'));
  await wait(3500);
  await step('4-widow', p);
  holds('and has a word for Zer', await picks('say zer', 'say amber') && await had('widow heard kept'));
  await wait(3500);
  await picks('leave');
  await wait(1000);
  await walks([[301.6, 150], [303.2, 163.6]]);
  await p.evaluate(() => window.walk.voyage.ways.thing.takes());
  log('takes a dark lantern from the heap');
  holds('he hauls', await now(() => window.walk.voyage.ways.thing.down > 0.9, 40000));
  await walks([[301.6, 150], [300.6, 138.2]], 0.9);
  await step('5-hangs', p);
  await p.evaluate(() => window.walk.voyage.ways.thing.hangs());
  log('hangs it');
  holds('a light for somebody who is not here yet', await had('rar granted light'));
  await wait(9000);
  await faces('rar');
  await wait(4000);
  await p.evaluate(() => window.walk.voyage.goesToHer());
  await walks([[299.8, 133], [300, 116]]);
  await p.evaluate(() => window.walk.voyage.stepsOn() || window.walk.voyage.goesToHer());
  holds('aboard again', await now(() => window.walk.voyage.on === 'raft' && window.walk.voyage.minds.hand.on === 'raft', 60000));
  await wait(2000);
  holds('he steers home', await meets('rar') && await picks('row oar'));
  await wait(2500);
  await picks('leave');
  await now(() => window.walk.voyage.minds.steers && window.walk.voyage.dockFar < 420, 200000);
  await step('6-home-ahead', p);
  holds('they are home', await now(() => window.walk.key === 'home-village' && window.walk.voyage.minds.hand.job === null && window.walk.voyage.dockFar < 14, 280000));
  await stands(p, 1337.4, 874.6, 1340.1, 872.9);
  await had('rar granted back', 20000);
  await wait(5000);
  holds('Zer is told who kept it', await meets('zer') && await picks('tell kept') && await had('zer granted amber'));
  await wait(4000);
  await step('7-told', p);
  holds('and that another hangs beside it', await picks('tell second', 'leave') && ((await had('zer granted second', 2000)) || (await meets('zer') && await picks('tell second') && await had('zer granted second'))));
  await wait(4000);
  await picks('leave');
  holds('what she says of it when one stands near', true, (await p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'overheard').map((l) => l[2]))).join(' / '));
  await walks([[1331.6, 874]]);
  holds('Niloth has them both back', await meets('niloth') && await had('niloth granted home', 3000), (await rows(p)).join(', '));
  await wait(3000);
  writeFileSync(join(folder, 'moments.json'), JSON.stringify(await p.evaluate(() => window.moments)));
  const wrote = await p.evaluate(() => (clearInterval(window.writes), window.wrote));
  writeFileSync(join(folder, 'evening.json'), JSON.stringify({ wrote, written, names: spokenBy }, null, 1));
}

async function mind() {
  const p = await begins(), seen = new Set(), answered = async (answer) => {
    for (let i = 0; i < 100; i++) {
      const f = readdirSync(asks).find((n) => /^ask-\d+\.json$/.test(n) && !seen.has(n) && JSON.parse(readFileSync(join(asks, n), 'utf8')).stays.length > 1);
      if (f) {
        seen.add(f);
        if (answer) writeFileSync(join(asks, f.replace('ask', 'answer')), JSON.stringify(answer));
        return JSON.parse(readFileSync(join(asks, f), 'utf8'));
      }
      await wait(20);
    }
    return null;
  };
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await until(p, () => window.walk.voyage.minds.markFor && window.partyLine.minds, null, 8000);
  await wait(900);
  const tap = async () => p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  await tap();
  const asked = await answered({ deed: 'look', with: 'caps', say: 'Quiet today. Nearly too quiet.', offers: [{ do: 'say', with: '', say: 'Quiet suits me.' }, { do: 'haul', with: 'mast', say: 'Give me a hand.' }, { do: 'leave', with: '', say: 'Good day, then.' }] });
  holds('a mind is asked with what it may do', /deed "haul", with "mast"/.test(asked?.now ?? ''));
  holds('and its answer is done and said', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[6] === 'Quiet today. Nearly too quiet.', null, 3000));
  await wait(400);
  await step('0-answered', p);
  await p.click('#offers button:nth-of-type(1)');
  await answered({ deed: 'give', with: 'gold', say: 'Take my gold.', offers: [] });
  holds('what he cannot do is not done: the rules answer', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[1] === 'scripted', null, 4000), (await last(p))[6]);
  const types = async (words) => {
    await until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking, null, 8000);
    await p.click('#offers button.own');
    await p.fill('#own-words', words);
    await p.keyboard.press('Enter');
    return Date.now();
  }, spoken = (say, ms = 7000) => until(p, (say) => window.walk.voyage.minds.log.at(-1)?.[2] === 'words' && (!say || window.walk.voyage.minds.log.at(-1)[6] === say), say, ms), none = { deed: 'nothing', with: '', say: '', offers: [] }, thinks = () => p.evaluate(() => [window.walk.voyage.minds.log.some((l) => l[0] === 'waits'), window.walk.voyage.minds.hand.friend.figure.folk.acts[window.walk.voyage.minds.hand.friend.figure.over]?.name ?? '']);
  let from = await types('Tell me a story');
  const heard = await answered(null), its = [...seen].at(-1);
  holds('what was typed stands apart', /<said>Tell me a story<\/said>$/.test(heard?.now ?? ''));
  await wait(450);
  const at = await thinks();
  holds('half a second after it he shows with his hands that he thinks', !at[0] && /^(clapping|nodding|chin in hand)/.test(at[1]), at.join(', '));
  await step('1-thinks', p);
  await wait(Math.max(0, 4300 - (Date.now() - from)));
  writeFileSync(join(asks, its.replace('ask', 'answer')), JSON.stringify({ ...none, deed: 'look', with: 'you', say: 'A hen rows better. She only goes left.' }));
  holds('a line that comes after more than four seconds is still said', await spoken('A hen rows better. She only goes left.'), `${((Date.now() - from) / 1000).toFixed(1)} s`);
  await wait(300);
  holds('and he had said a word of his own meanwhile', (await thinks())[0]);
  await step('2-late', p);
  await types('Another one please');
  await answered(none);
  const again = await answered({ ...none, deed: 'say', say: 'She sold the oar and kept the hole.' });
  holds('a mind that says nothing is asked once more', /in words, \d+ of them at most/.test(again?.now ?? '') && await spoken('She sold the oar and kept the hole.'));
  from = await types('Where am I?');
  await answered(none);
  await answered(none);
  await spoken('');
  holds('and when it is silent twice the rules say something that fits', /Home/.test((await last(p))[6]), (await last(p))[6]);
  from = await types('how old are you');
  await answered(null);
  holds('at the limit, with no small mind to stand in, the rules answer', await spoken('', 11000) && Date.now() - from < 10500 && /Old enough/.test((await last(p))[6]), `${((Date.now() - from) / 1000).toFixed(1)} s, ${(await last(p))[6]}`);
  await answered(null);
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await until(p, () => window.walk.voyage.minds.markFor, null, 5000);
  await tap();
  await answered(null);
  await p.evaluate(() => window.walk.voyage.minds.typed('Tell me a story'));
  const over = await answered({ ...none, deed: 'look', with: 'you', say: 'My raft leaks. I call it a well.' });
  holds('typed while he still thinks about being walked up to: that is broken off, and this is answered', /<said>Tell me a story/.test(over?.now ?? '') && await spoken('My raft leaks. I call it a well.'));
  const { typed, 'walked up': up } = purse.says();
  holds('the owner\'s numbers say so, and no word of it', typed.asked === 5 && !typed['thrown away, too long'] && typed.answered === 3 && typed['by the rules, silent'] === 1 && typed['by the rules, late'] === 1 && up['by the rules, broken off'] === 1 && !/joke/.test(JSON.stringify(purse.counts)), JSON.stringify({ typed, up }));
}

const laidOut = (p) => p.evaluate(() => {
  const words = window.townTalk?.now?.words, at = words?.boxes?.find((o) => o.l.v === window.walk.voyage.minds.hand.friend), plain = document.querySelector('q#said'), [list, bar] = ['offers', 'bar'].map((id) => document.getElementById(id).getBoundingClientRect()), [W, H] = [innerWidth, innerHeight];
  const mark = document.querySelector('#meets.on')?.getBoundingClientRect() ?? { width: 0 }, box = plain.classList.contains('on') ? plain.getBoundingClientRect() : at && { left: W / 2 + (at.x - at.w) * H, right: W / 2 + (at.x + at.w) * H, top: H / 2 - (at.y + at.h) * H, bottom: H / 2 - (at.y - at.h) * H };
  return box && { text: plain.classList.contains('on') ? plain.textContent : at.l.words.map((w) => w.text).join(' '), box: [box.left, box.top, box.right, box.bottom].map(Math.round), high: at ? Math.round(at.em * H) : 20, drawn: !at || at.l.words.every((w) => w.uv[3] <= 1.0001 && w.uv[2] <= 1.0001), isIn: box.left >= 0 && box.top >= 0 && box.right <= W && box.bottom <= H, clear: [list, bar, mark].every((o) => !o.width || box.bottom <= o.top + 1 || box.top >= o.bottom - 1 || box.right <= o.left + 1 || box.left >= o.right - 1) };
});

async function jokes() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  const q = await b.opens(p.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await goes(q, 'Ben');
  await until(q, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage?.minds?.hand?.heard, null, 40000);
  await stands(q, 1322.6, 869, 1320.9, 871.6);
  await wait(1500);
  holds('he is met', await taps(p), (await last(p))[6]);
  const line = (o) => o.evaluate(() => window.walk.voyage.minds.lines[0]?.text ?? ''), asksFor = async (words) => {
    await until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking, null, 8000);
    const n = await p.evaluate(() => window.walk.voyage.minds.log.length);
    await p.click('#offers button.own');
    await p.fill('#own-words', words);
    await p.keyboard.press('Enter');
    await until(p, (n) => window.walk.voyage.minds.log.slice(n).some((l) => l[2] === 'words'), n, 8000);
    return last(p);
  }, goesOn = [];
  const plays = async (where, i, words) => {
    const from = told.length, a = await asksFor(words), { is, say } = Jokes[from % Jokes.length], whole = is === 'whole' ? a[6] === say : is === 'cut' ? say.startsWith(a[6]) && a[6].length > 40 : a[1] === 'crew' ? Jokes.some((j) => j.say === a[6]) : a[1] === 'scripted';
    await until(p, (t) => !window.townTalk?.now || window.townTalk.now.words.boxes?.some((o) => o.l.over === null && o.l.words.map((w) => w.text).join(' ').endsWith(t)), a[6], 12000);
    await wait(1500);
    const at = await laidOut(p), late = a[6].split(' ').length / 3.3;
    holds(`${where}, joke ${i}, ${wordsIn(say)} words, ${is}: ${is === 'refused' ? 'another or his own line stands in' : 'he tells it'}, in the picture and over no button`, whole && at?.text.replace(/^To you: /, '') === a[6] && at.isIn && at.clear && at.drawn, JSON.stringify(at));
    return { a, at, late };
  };
  for (let i = 1; i <= 10 && told.length < 10; i++) {
    const { a, late } = await plays('in the village', i, i % 2 ? 'tell me a story' : 'tell me a story about a fish');
    if (i === 1) holds('a friend near by hears it whole, and Rar is still there', await until(q, (t) => window.walk.voyage.minds.lines[0]?.text.endsWith(t) && window.walk.voyage.minds.hand.heard, a[6], 4000), await line(q));
    if (i === 7) {
      await wait(Math.max(0, late * 1000 - 1500));
      const theirs = await laidOut(q);
      holds('a friend has it whole as well, over no button and no mark', theirs?.text.endsWith(a[6]) && theirs.isIn && theirs.clear && theirs.drawn, JSON.stringify(theirs));
      await Promise.all([step('0-longest', p), step('0-longest-friend', q)]);
      holds('the longest stands as long as it takes to read', !!(await laidOut(p)), `${late.toFixed(0)} s`);
    }
  }
  await p.evaluate(() => {
    const { voyage: v } = window.walk, { minds: m } = v, d = v.crossing.home.dockHead;
    m.ends();
    v.boards(v.pose.out([0.4, 0.02, 0.2]), [0.4, 0.02, 0.2]);
    v.climb = null;
    Object.assign(m.hand, { comes: true, sits: true, on: 'raft', local: [-0.6, 0.02, 1.1], job: null, yaw: Math.PI });
    v.worker.postMessage({ noSquall: true, castOff: true, puts: [d[0] + 320, d[1] - 60, 90] });
  });
  await until(p, () => window.walk.voyage.dockFar > 200 && !window.townTalk?.now, null, 15000);
  await wait(2500);
  await p.evaluate(() => {
    const { voyage: v, state } = window.walk, h = v.minds.hand.friend.at, [x, , z] = v.feet();
    Object.assign(state, { yaw: Math.atan2(h[0] - x, h[2] - z), pitch: -0.1 });
    v.minds.begins('rar');
  });
  await until(p, () => window.walk.voyage.minds.beside.offers, null, 6000);
  told.length = 6;
  const sea = await plays('at sea', 7, 'tell me a story');
  await wait(Math.max(0, sea.late * 1000 - 1500));
  await step('1-at-sea', p);
  holds('and it stands there as long as it takes to read', (await laidOut(p))?.text === sea.a[6], `${sea.late.toFixed(0)} s`);
  await p.evaluate((text) => {
    const { minds: m } = window.walk.voyage, { words } = window.townTalk.now ?? {};
    if (words) Object.assign(words, { all: [], boxes: [] });
    m.lines = [{ one: m.hand, text, till: m.clock + 20, plain: false, by: 'a town left behind' }];
  }, sea.a[6]);
  await until(p, () => document.querySelector('q#said').classList.contains('on'), null, 8000);
  await wait(300);
  const plain = await laidOut(p);
  holds('when the town whose letters it had is left behind, the plain line holds it too', plain?.text === sea.a[6] && plain.isIn && plain.clear, JSON.stringify(plain));
  await step('2-plain', p);
  const { typed } = purse.says();
  holds('the owner\u2019s numbers say what was thrown away and cut', typed['cut short'] >= 1 && typed['thrown away, too long'] >= 1 && typed.answered >= 8, JSON.stringify(typed));
  console.log(`     estimated tokens of a typed answer: ${JSON.stringify(told[0].used)} by ${told[0].model}; longest allowed ${Long.letters} letters`);
}

try {
  await { jokes, loth, pilot, blower, words, both, aside, costs, overheard, typed, talks, mast, crosses, beached, mountain, lamp, word, widow, sea, gift, two, again, evening, mind, comes }[part]();
} catch (e) {
  holds('played to its end', false, e.message.split('\n')[0]);
}
holds('no page complained', !b.said.length, b.said.slice(0, 3).join('; '));
await b.close();
process.exit(wrong.length ? 1 : 0);
