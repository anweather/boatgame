// The people with minds, played by an unseen phone over the real room server: `talks` (the mark, the three things by the thumb, one's own words, a machine that says so, rudeness), `mast` (Rar takes the other end, Sukir comes and works at it, both remember), `crosses` (he comes aboard, rows out, steers, takes the sail down and lands her), `lamp` (one hangs while he hauls, and he hangs while one hauls), `comes` (whoever comes ashore and meets nobody is met; nobody is spoken to through the planks), `beached` (the raft lies on the beach and not at the dock: the way to her leads there, and he comes too), `mountain` (asked for the mountain he steers there instead of to the caps, lands her, and works the bellows while one blows a float of glass), `gift` (something hauled from the sea, handed over in the village), `two` (a second player comes and he steps back), `mind` (a mind behind a folder is asked, answered, and too late). A picture of each step. Usage: node tools/web-game/site/try-minds.mjs <folder> [--part <one>] (all with none, two at once; two minutes)
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { fromFolder } from '../server/doors.mjs';
import { Minds } from '../server/minds.mjs';
import { Purse } from '../server/purse.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, wait = (ms) => new Promise((r) => setTimeout(r, ms));
mkdirSync(folder, { recursive: true });
if (!part) {
  const left = ['crosses', 'beached', 'mountain', 'lamp', 'mast', 'talks', 'gift', 'two', 'mind', 'comes'], codes = [], one = async () => {
    for (let p; (p = left.shift()); ) codes.push(await new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), folder, '--part', p], { stdio: 'inherit' }).on('exit', r)));
  };
  await Promise.all([one(), one()]);
  process.exit(codes.some(Boolean) ? 1 : 0);
}

const asks = part === 'mind' ? mkdtempSync(join(tmpdir(), 'minds-')) : null, b = await browsed({ server: { late: 30, more: 20, minds: asks ? new Minds({ door: fromFolder(asks), purse: new Purse() }) : null } }), wrong = [];
const holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
const step = (name, p) => shot(p, join(folder, `${part}-${name}.png`)), last = (p) => p.evaluate(() => window.walk.voyage.minds.log.at(-1)), rows = (p) => p.evaluate(() => window.walk.voyage.minds.own.rows.map((r) => r.slice(1, 4).join(' ').trim()));

async function begins(at = 'home', name = 'ann') {
  const p = await b.opens('', { name, phone: true, share: 0.6 });
  holds('the first screen says that a computer plays some of them', /played by a computer/.test(await p.evaluate(() => document.getElementById('first-minds').innerText)));
  holds(`and that a company answers ${asks ? 'when one does' : 'only when one does'}`, asks ? await until(p, () => /sent to a company/.test(document.getElementById('first-minds').innerText), null, 5000) : !/company/.test(await p.evaluate(() => document.getElementById('first-minds').innerText)));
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
    const c = at === 'caps' && v.headOf('cap-landing');
    if (c) v.brings('cap-landing');
    v.worker.postMessage(c ? { leg: 1, castOff: true, puts: [...d.map((x, i) => x + (c[i] - x) * 0.93), (Math.atan2(c[0] - d[0], c[1] - d[1]) * 180) / Math.PI] } : { leg: 1, castOff: true, puts: [d[0] + s[0] * 5, d[1] + s[1] * 5, (Math.atan2(-s[0], -s[1]) * 180) / Math.PI] });
  }, at);
  holds('somebody with a mind is there', await until(p, (key) => window.walk.key === key && window.walk.life && window.walk.voyage.minds?.hand, at === 'caps' ? 'cap-landing' : 'home-village', 40000));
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

async function talks() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await wait(900);
  await step('0-mark', p);
  holds('a tap on his mark, and he turns; three things stand by the thumb', await taps(p));
  await step('1-three', p);
  const three = await offers(p);
  holds('one is a deed and the last is the way out', three.length === 3 && three.at(-1)[0] === 'leave' && three.some(([d]) => !['say', 'leave'].includes(d)), three.map((o) => o[2]).join(' | '));
  holds('he shows where he wants to go before he asks', (await last(p)).slice(4, 6).join(' ') === 'point caps', (await last(p))[6]);
  await p.click('#offers button:nth-child(1)');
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
  await says('where is ratasen?');
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await stands(p, 1312, 866, 1330, 860);
  holds('whom he points out is marked from anywhere', await until(p, () => window.walk.voyage.minds.markFor?.id === 'ratasen', null, 3000));
  await step('3-out', p);
  await wait(300);
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await wait(700);
  await taps(p);
  const rude = await says('you are stupid');
  holds('whoever is rude is left standing', rude[4] === 'walk' && rude[5] === 'away' && !(await offers(p)).length, rude[6]);
  await wait(2500);
  await step('3-away', p);
  await stands(p, 1289.1, 877.2, 1287.8, 878.8);
  await wait(900);
  holds('the old cook has the same mark', await taps(p));
  await step('4-cook', p);
  await p.click('#offers button.deed');
  holds('whoever sits with her long enough has given her what she wanted', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[1] === 'ratasen' && r[2] === 'granted'), null, 20000), (await rows(p)).join(', '));
  await wait(1500);
  await step('5-sat', p);
}

async function mast() {
  const p = await begins();
  await stands(p, 1321.8, 855.6, 1323.2, 854);
  await wait(600);
  await p.evaluate(() => window.walk.voyage.mast.takes(window.walk.voyage.mast.free().e));
  holds('one drags the long mast alone, and Rar comes and takes the other end', await until(p, () => window.walk.voyage.mast.mates.length === 1, null, 15000), (await last(p)).slice(4).join(' '));
  await wait(800);
  await step('0-both', p);
  const from = Date.now();
  await p.evaluate(() => {
    const to = [[1318.2, 865], [1317, 879.6]], { voyage: v, state } = window.walk;
    window.goes = setInterval(() => {
      const [a, z] = v.mast.at;
      if (v.mast.laid.length) return clearInterval(window.goes), state.keys.clear();
      if (to.length > 1 && Math.hypot(to[0][0] - a, to[0][1] - z) < 0.8) to.shift();
      state.yaw = Math.atan2(to[0][0] - a, to[0][1] - z);
      state.keys.add('KeyW');
    }, 50);
  });
  holds('they lay it on its crutches', await until(p, () => window.walk.voyage.mast.laid.length === 1, null, 40000), `${((Date.now() - from) / 1000).toFixed(0)} s`);
  holds('with a ribbon in his colour too', await p.evaluate(() => window.walk.voyage.mast.laid[0][1] === window.walk.voyage.minds.hand.who));
  await stands(p, 1322.4, 875, 1317, 879.4, 0);
  holds('Sukir comes down to it and works', await until(p, () => window.walk.voyage.minds.souls.get('sukir').job?.there, null, 45000), (await last(p))[6]);
  await wait(900);
  await step('1-sukir', p);
  holds('Rar stays with one from then on', await until(p, () => window.walk.voyage.minds.hand.comes && window.walk.voyage.minds.hand.far() < 5, null, 15000), (await rows(p)).join(', '));
  await p.evaluate(() => {
    const { voyage: v, state } = window.walk, at = v.minds.hand.spot, me = v.minds.player;
    state.yaw = Math.atan2(at[0] - me[0], at[2] - me[2]);
  });
  await wait(500);
  await step('2-rar-stays', p);
}

async function crosses() {
  const p = await begins();
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await wait(900);
  await taps(p);
  const picks = async (does) => {
    const i = (await offers(p)).findIndex(([d]) => d === does);
    if (i >= 0) await p.click(`#offers button:nth-child(${i + 1})`);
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
  holds('he steps ashore after one, and has what he wanted', await until(p, () => window.walk.voyage.minds.own.rows.some((r) => r[2] === 'granted' && r[3] === 'caps'), null, 20000), (await rows(p)).join(', '));
  holds('he says so and wears one\'s colour', await until(p, () => window.walk.voyage.minds.log.at(-1)[3] === 'granted' && window.walk.voyage.minds.hand.band, null, 15000), (await last(p))[6]);
  await wait(500);
  await step('3-ashore', p);
  holds('and leads the way to the line where his brother\'s lantern hangs', await until(p, () => Math.hypot(window.walk.voyage.minds.hand.spot[0] - 300.3, window.walk.voyage.minds.hand.spot[2] - 137) < 4, null, 40000));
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
  await p.click(`#offers button:nth-child(${(await offers(p)).findIndex((o) => o[1] === 'mountain') + 1})`);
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
  await stands(p, 1324.4, 848, 1323, 849.6);
  await wait(900);
  holds('what the sea gave is still in one\'s hand ashore', await p.evaluate(() => window.walk.voyage.minds.held === 'driftwood'));
  await step('0-holds', p);
  await until(p, () => window.walk.voyage.minds.markFor, null, 5000);
  await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  holds('Sukir takes it: it is his mallet', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[4] === 'take', null, 5000), (await last(p))[6]);
  await wait(700);
  await step('1-takes', p);
  holds('it is out of one\'s hand, and remembered', await p.evaluate(() => window.walk.voyage.minds.held === null) && (await rows(p)).includes('sukir gave driftwood'), (await rows(p)).join(', '));
}

async function comes() {
  const p = await begins();
  await stands(p, 1331.6, 876.9, 1332, 874.8, 0.3);
  await p.evaluate(() => (window.walk.voyage.here.body.at[1] = -1.2));
  await wait(1200);
  holds('from under the dock nobody is to be spoken to', await p.evaluate(() => !window.walk.voyage.minds.markFor), await p.evaluate(() => `${window.walk.voyage.minds.markFor?.id ?? 'nobody'}, one is at ${window.walk.voyage.here.body.at.map((x) => x.toFixed(1))}`));
  await stands(p, 1319, 862, 1323, 849.6);
  holds('Sukir is marked from afar', await until(p, () => window.walk.voyage.minds.markFor?.away && window.walk.voyage.minds.markFor.id === 'sukir', null, 6000));
  await step('2-afar', p);
  await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.minds.markFor.at)));
  holds('and one tap walks one there and turns him', await until(p, () => window.walk.voyage.minds.meets?.id === 'sukir', null, 20000));
  await wait(1500);
  await step('3-there', p);
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await stands(p, 1311, 869, 1300, 868);
  holds('whoever has met nobody for a while is come up to', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[3] === 'comes', null, 40000), (await last(p))?.[6]);
  await p.evaluate(() => {
    const { voyage: v, state } = window.walk, at = v.minds.hand.spot, me = v.minds.player;
    state.yaw = Math.atan2(at[0] - me[0], at[2] - me[2]);
  });
  await wait(900);
  await step('0-comes', p);
  holds('and can answer', await taps(p));
  await wait(700);
  await step('1-answers', p);
}

async function two() {
  const p = await begins(), q = await b.opens(p.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await stands(p, 1323.4, 872.6, 1320.9, 871.6);
  await p.evaluate(() => (window.walk.voyage.minds.hand.comes = true));
  await goes(q, 'Ben');
  holds('a friend comes to the same village', await until(p, () => [...window.walk.together.friends].filter(([k]) => k !== 'of the game').length === 1, null, 20000));
  holds('and he steps back', await until(p, () => !window.walk.voyage.minds.hand.comes && !window.walk.voyage.minds.alone, null, 5000), (await last(p))[6]);
  await wait(1500);
  await step('0-steps-back', p);
  await p.evaluate(() => window.walk.voyage.minds.adds('niloth', 'met', ''));
  holds('what one did is told to the other', await until(q, () => window.walk.voyage.minds?.all.rows.some((r) => r[1] === 'niloth'), null, 8000));
  await q.close();
  holds('when the friend has gone he is there again', await until(p, () => window.walk.voyage.minds.alone && !window.walk.voyage.minds.hand.away, null, 15000));
}

async function mind() {
  const p = await begins(), seen = new Set(), answered = async (answer) => {
    for (let i = 0; i < 100; i++) {
      const f = readdirSync(asks).find((n) => /^ask-\d+\.json$/.test(n) && !seen.has(n));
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
  await p.click('#offers button:nth-child(1)');
  await answered({ deed: 'give', with: 'gold', say: 'Take my gold.', offers: [] });
  holds('what he cannot do is not done: the rules answer', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[1] === 'scripted', null, 4000), (await last(p))[6]);
  const from = Date.now();
  await p.click('#offers button.own');
  await p.fill('#own-words', 'what is that over there?');
  await p.keyboard.press('Enter');
  const heard = await answered(null);
  holds('what was typed stands apart', /<said>what is that over there\?<\/said>$/.test(heard?.now ?? ''));
  await wait(1300);
  await step('1-thinks', p);
  holds('too late, and the rules answer', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[2] === 'words', null, 5000), `${((Date.now() - from) / 1000).toFixed(1)} s`);
}

try {
  await { talks, mast, crosses, beached, mountain, lamp, gift, two, mind, comes }[part]();
} catch (e) {
  holds('played to its end', false, e.message.split('\n')[0]);
}
holds('no page complained', !b.said.length, b.said.slice(0, 3).join('; '));
await b.close();
process.exit(wrong.length ? 1 : 0);
