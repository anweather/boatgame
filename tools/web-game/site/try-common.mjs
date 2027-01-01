// The common world, played by unseen browsers on the real room server: the plain address leads everybody into the same world with one touch and says who is there; who comes later has a morning and a raft of their own, or goes straight to the others if they like; a raft that is full or gone leaves another; the hour is nobody's; a full world opens the next; a world of one's own stands below; the next day one is where one was; three talk with Rar at once and each gets an answer; whoever leaves from the water comes back to where they last stood. Who stands beside a raft is told when somebody has her oar, and the light of the first morning goes over into the clock's without a jump. "You row!" is read on the raft alone, "help!" as far as one can still come and "look!" as far as a voice (`calls`); Rar stops for whoever walks up to him, whichever page keeps him, and is let go again (`waits`). `talks`, `water`, `beside`, `calls` and `waits` can be played against the images just built too (WEB_GAME_AT). Usage: node tools/web-game/site/try-common.mjs <folder for pictures> [--part lands|rafts|full|back|talks|water|beside|calls|waits] (with no part, all, two at a time)
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, quiet, stands, wait } from './asea.mjs';
import { atMenu, begins, blind, browsed, goes, isKept, isTold, moreOf, once, passes, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Parts = ['lands', 'rafts', 'full', 'back', 'talks', 'water', 'beside', 'calls', 'waits'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = [];
  for (const some of [Parts.slice(0, 2), Parts.slice(2, 4), Parts.slice(4, 6), Parts.slice(6)]) all.push(...await Promise.all(some.map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r)))));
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
}), both = (...pages) => Promise.all(pages.map(state));

async function lands() {
  const mia = await b.opens('', { name: 'mia', ...small });
  await until(mia, () => /No one/.test(document.getElementById('first-line').textContent));
  const plain = await first(mia);
  await moreOf(mia);
  const alone = await first(mia);
  holds('the plain address: nobody is there, one button, one name to give, and a world of my own below', !plain.fresh && alone.go === 'Play' && alone.name && !alone.beside && /Private world/.test(alone.fresh) && /No one/.test(alone.line), JSON.stringify(alone));
  holds('one touch and one is in', await goes(mia, 'Mia'));
  const joe = await b.opens('', { name: 'joe', phone: true, scale: 2 });
  joe.phone = true;
  await until(joe, () => /Mia/.test(document.getElementById('first-line').textContent));
  const seen = await first(joe);
  holds('the next is told who is there', seen.line === 'Mia is playing now.' && seen.go === 'Play', JSON.stringify(seen));
  await shot(joe, join(folder, 'lands-first.png'));
  await goes(joe, 'Joe');
  await until(joe, () => window.walk.together.friends.size > 0);
  await until(mia, () => window.walk.together.friends.size > 0);
  const [a, c] = await once(() => both(mia, joe), ([a, c]) => a.friends === 1 && c.friends === 1 && a.who !== c.who);
  holds('both are in the same world, and see each other', a.code === c.code && a.friends === 1 && c.friends === 1, JSON.stringify([a, c]));
  holds('each is a figure of their own', a.who !== c.who, `${a.who} ${c.who}`);
  holds('two on the beach make one raft: neither is whole at once', !a.whole && !c.whole);
  await mia.evaluate(() => window.walk.voyage.morning.stood_());
  holds('what one has lashed the other has too', await until(joe, () => window.walk.voyage.morning.whole));
  await quiet(mia);
  await quiet(joe);
  const isClocks = ([d, e]) => Math.abs(d.want - e.want) < 0.01 && d.turn === 1, [d, e] = await once(() => both(mia, joe), isClocks);
  holds('after the morning both have the hour of the clock', isClocks([d, e]), `${d.want} ${e.want}`);
  await mia.evaluate(() => {
    const h = document.getElementById('hour');
    h.value = 1;
    h.dispatchEvent(new Event('input'));
  });
  await Promise.all([mia, joe].map((p) => passes(p, 1.2)));
  const turned = await once(() => both(mia, joe), ([m, j]) => Math.abs(m.want - j.want) < 0.02);
  holds('nobody turns it, for others or themselves', turned.every((s) => Math.abs(s.want - e.want) < 0.05), JSON.stringify([e.want, turned.map((s) => s.want)]));
  await blind(joe, false);
  await atMenu(joe, 'party');
  holds('the list says where one is and who is here', await until(joe, () => /Mia/.test(document.getElementById('party-list').innerText)) && await until(joe, () => /Shared world/.test(document.getElementById('world-name').textContent) && document.getElementById('door').hidden));
  await joe.click('#party-list li:nth-child(2) .more');
  await joe.locator('#party-list li:nth-child(2) button:has-text("Hide player")').waitFor();
  await shot(joe, join(folder, 'lands-list.png'));
  await joe.click('#party-list li:nth-child(2) button:has-text("Hide player")');
  const isUnseen = await until(joe, () => ![...window.walk.together.friends.values()].some((f) => !f.said?.own));
  await passes(mia, 1);
  holds('one can leave somebody unseen, for oneself alone', isUnseen && (await state(mia)).friends === 1);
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
  await until(mia, () => Math.hypot(window.walk.voyage.row[0] - window.walk.voyage.crossing.told[10], window.walk.voyage.row[2] - window.walk.voyage.crossing.told[11]) > 80);
  await isKept(mia, (own) => own.on === 1);
  const joe = await b.opens('', { name: 'joe', ...small });
  await until(joe, () => !document.getElementById('beside').hidden);
  await moreOf(joe);
  holds('one may go straight to them, or begin at the beach', /Join Mia at sea/.test((await first(joe)).beside), JSON.stringify(await first(joe)));
  await goes(joe, 'Joe');
  await until(joe, () => window.walk.voyage.fleet.size > 0);
  await passes(joe, 1.5);
  const c = await state(joe);
  holds('who comes when she has sailed has a morning of their own, not a raft that is gone', c.key === 'the-cay' && !c.on && !c.whole && !c.raft, JSON.stringify(c));
  await quiet(joe);
  const berth = await once(() => joe.evaluate(() => { const { voyage: v, body } = window.walk; return Math.hypot(v.pose.at[0] - body.at[0], v.pose.at[2] - body.at[2]); }), (far) => far < 60);
  holds('and a raft to be had when it is over', berth < 60, berth.toFixed(0));
  await aboard(joe, 0.3);
  const [a, d] = await once(() => both(mia, joe), ([a, d]) => a.raft && d.raft && a.raft !== d.raft);
  holds('two rafts sail, each a number of her own', a.raft && d.raft && a.raft !== d.raft, `${a.raft} ${d.raft}`);
  const ann = await b.opens('', { name: 'ann', ...small });
  await until(ann, () => !document.getElementById('beside').hidden);
  await ann.fill('#name', 'Ann');
  await moreOf(ann);
  await ann.click('#beside');
  await blind(ann);
  await begins(ann);
  const e = await once(() => state(ann), (s) => s.on === 'raft' && s.mates === 1);
  holds('straight to them is aboard, beside one of them', e.on === 'raft' && e.mates === 1 && [a.raft, d.raft].includes(e.raft), JSON.stringify(e));
  await quiet(ann);
  for (const p of [mia, joe]) await p.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    v.worker.postMessage({ castOff: true, puts: [x + 6, z + 6, 40] });
  });
  await Promise.all([mia, joe].map((p) => until(p, () => window.walk.key === 'home-village')));
  for (const p of [mia, joe]) await stands(p, 1326, 866, 1322, 854);
  await until(mia, () => window.walk.voyage.mast);
  await passes(mia, 1.5);
  const m = await mia.evaluate(() => { const { voyage: v } = window.walk; Object.assign(v.mast ?? {}, { stamp: 3, ends: [[1320, 860], [1323.6, 857.5]] }); return !!v.mast; });
  holds('the long mast lies there', m);
  await mia.evaluate(() => (window.walk.voyage.mast.left = 299.5));
  holds('a mast left lying about is at its place again, for all', await until(joe, () => window.walk.voyage.mast && Math.hypot(window.walk.voyage.mast.ends[0][0] - 1322.4, window.walk.voyage.mast.ends[0][1] - 854.4) < 0.1));
  await joe.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    window.walk.body.set(...v.frame.here(x - v.crossing.home.seaWay[0] * 6, z - v.crossing.home.seaWay[1] * 6).toSpliced(1, 0, undefined));
  });
  for (const p of [mia, ann, joe]) await p.evaluate(() => {
    const { voyage: v } = window.walk;
    if (v.touched) v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 200, v.crossing.home.dockHead[1] + 200, 40] });
  });
  await until(joe, () => { const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead; return Math.hypot(v.row[0] - x, v.row[2] - z) > 100; });
  holds('where every raft has sailed off, another lies at the dock after a while', await until(joe, () => {
    const { voyage: v } = window.walk, [x, z] = v.crossing.home.dockHead;
    return !v.on && Math.hypot(v.row[0] - x, v.row[2] - z) < 12;
  }), JSON.stringify(await state(joe)));
}

async function full() {
  const all = [];
  for (const name of ['Mia', 'Joe']) {
    const p = await b.opens('', { name, ...small });
    await goes(p, name);
    all.push(p);
  }
  const ann = await b.opens('', { name: 'ann', phone: true, scale: 2 });
  await until(ann, () => /full/.test(document.getElementById('first-line').textContent));
  const seen = await first(ann);
  holds('a full world says so, and the next is open', /shared world is full/.test(seen.line) && seen.go === 'Play', JSON.stringify(seen));
  await shot(ann, join(folder, 'full-first.png'));
  await goes(ann, 'Ann');
  await passes(ann, 1.5);
  const [a, c] = [await state(all[0]), await state(ann)];
  holds('one lands in the second', a.code !== c.code && c.friends === 0, `${a.code} ${c.code}`);
  const link = await b.opens(`p/${a.code}`, { name: 'bob', ...small });
  holds('a link into a full common world leads into the next', await until(link, (code) => !location.pathname.endsWith(code) && window.walk?.state.walking, a.code), link.url());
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
  await until(mia, () => window.walk.key === 'home-village');
  await stands(mia, 1326, 866, 1322, 854);
  await isKept(mia, standsAt(await state(mia)));
  const was = await state(mia), joe = await b.opens('', { name: 'joe', ...small });
  await goes(joe, 'Joe');
  await isKept(joe, (own) => own.place === 'the-cay');
  await wait(500);
  await mia.close({ runBeforeUnload: false });
  await b.again();
  const again = await b.opens('', { name: 'mia', as: mia, size: [390, 844], scale: 1 });
  await again.setViewportSize({ width: 390, height: 844 });
  await until(again, () => document.getElementById('go').textContent === 'Continue');
  await until(again, () => /Joe/.test(document.getElementById('first-line').textContent));
  const seen = await first(again);
  holds('the next day the common world is first, and says where one was and who is there', seen.go === 'Continue' && /in the home village/.test(seen.picked) && /Joe is playing now/.test(seen.line), JSON.stringify(seen));
  await shot(again, join(folder, 'back-first.png'));
  await goes(again);
  await passes(again, 1.5);
  const now = await state(again);
  holds('one stands where one stood, in the same world', now.code === was.code && now.key === was.key && Math.hypot(now.body[0] - was.body[0], now.body[2] - was.body[2]) < 0.6, JSON.stringify([was, now]));
  holds('with one\u2019s own morning behind one', now.done && now.whole);
  const own = await b.opens('', { name: 'own', as: again, ...small });
  await ready(own);
  await until(own, () => !document.getElementById('fresh').hidden);
  await moreOf(own);
  await own.click('#fresh');
  await blind(own);
  await begins(own);
  await passes(own, 1);
  holds('a world of my own is another, with nobody in it', (await state(own)).code !== now.code && (await state(own)).friends === 0);
  await isKept(own, () => true);
  await wait(500);
  await own.close({ runBeforeUnload: false });
  const last = await b.opens('', { name: 'last', as: again, size: [390, 844] });
  await last.setViewportSize({ width: 390, height: 844 });
  await until(last, () => document.querySelectorAll('#worlds > li').length === 1);
  holds('it stands below afterwards, the common one first', (await first(last)).worlds === 1 && (await first(last)).go === 'Continue', JSON.stringify(await first(last)));
  await shot(last, join(folder, 'back-own.png'));
}

const standsAt = ({ body, key }) => (own) => own.place === key && !own.on && Math.hypot(own.spot[0] - body[0], own.spot[2] - body[2]) < 0.5, toTheVillage = async (p) => {
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  return until(p, () => window.walk.key === 'home-village' && window.walk.voyage.minds?.hand);
}, lines = (p) => p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[2] === 'words').map((l) => l[6])), over = (p) => p.evaluate(() => window.walk.voyage.minds.lines[0]?.text ?? ''), types = (p, words) => p.evaluate((w) => window.walk.voyage.minds.typed(w), words);

async function talks() {
  const all = [];
  for (const name of ['Mia', 'Joe', 'Ann']) {
    const p = await b.opens('', { name, size: [900, 560], scale: name === 'Mia' ? 2 : 1 });
    await goes(p, name);
    await p.evaluate(() => Object.assign(window.walk.state, { wakes: null, rises: null, low: 1.6 }));
    all.push(p);
  }
  const [mia, joe, ann] = all;
  await mia.evaluate(() => (window.walk.voyage.morning.up = true));
  await until(mia, () => window.walk.together.friends.size === 2);
  const spots = await mia.evaluate(() => {
    const { body, voyage: v } = window.walk, [x, , z] = body.at, to = Math.atan2(v.pose.at[0] - x, v.pose.at[2] - z), at = (far, side) => [x + Math.sin(to) * far + Math.cos(to) * side, z + Math.cos(to) * far - Math.sin(to) * side];
    return [[...at(0, 0), to], [...at(3.4, -0.9), to + 2.7], [...at(4.2, 0.9), to + 3.4]];
  });
  for (const [i, p] of all.entries()) await p.evaluate(([x, z, yaw]) => {
    const { body, state, voyage: v } = window.walk;
    v.morning.up = true;
    body.set(x, undefined, z);
    Object.assign(state, { high: body.at[1], yaw, pitch: -0.08, wakes: null, rises: null });
  }, spots[i]);
  for (const p of all) await until(p, () => window.walk.together.friends.size === 2 && [...window.walk.together.friends.values()].every((f) => f.at));
  await passes(mia, 1.8);
  await mia.evaluate((y) => Object.assign(window.walk.state, { yaw: y }), spots[0][2]);
  await shot(mia, join(folder, 'talks-beach.png'));
  holds('three are on one beach', (await state(mia)).friends === 2 && (await state(ann)).friends === 2);
  for (const p of all) await quiet(p);
  await passes(mia, 0.6);
  const isThere = await toTheVillage(mia);
  await stands(mia, 1323.4, 872.6, 1320.9, 871.6);
  await passes(mia, 1);
  holds('all come to the village', isThere && (await Promise.all([joe, ann].map(async (p) => {
    await atMenu(p, 'party');
    await p.click('#party-list li:has-text("Mia") button:has-text("Join")');
    return until(p, () => window.walk.key === 'home-village' && window.walk.state.walking && window.walk.voyage?.minds?.hand?.heard);
  }))).every(Boolean));
  for (const [i, [x, z]] of [[1323.4, 872.6], [1322.9, 873.9], [1323.2, 870.6]].entries()) await stands(all[i], x, z, 1320.9, 871.6);
  for (const p of all) await until(p, () => [...window.walk.together.friends.values()].filter((f) => f.at && !f.said?.own && Math.hypot(f.at[0] - 1323, f.at[2] - 872.4) < 3).length === 2);
  for (const p of all) await passes(p, 1.5);
  for (const p of all) await p.evaluate(() => window.walk.voyage.minds.begins('rar'));
  await Promise.all(all.map((p) => until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking)));
  await passes(mia, 0.8);
  const asked = [['Tell me a joke', 'Where am I?'], ['Who are you?', 'What is that smoke?'], ['Come with me', 'Good night!']];
  for (const n of [0, 1]) {
    await Promise.all(all.map((p, i) => types(p, asked[i][n])));
    await Promise.all(all.map((p) => until(p, (n) => window.walk.voyage.minds.log.filter((l) => l[2] === 'words').length > n, n)));
    if (n) continue;
    const [seen, own] = await once(async () => [await Promise.all(all.map(over)), await Promise.all(all.map(lines))], ([seen, own]) => seen.every((s, i) => s === `To you: ${own[i][0]}`));
    holds('three ask him at once: each reads the answer to their own words, and that it is for them', seen.every((s, i) => s === `To you: ${own[i][0]}`), JSON.stringify(seen));
    await shot(mia, join(folder, 'talks-you.png'));
  }
  const said = await Promise.all(all.map(lines));
  holds('nobody is left without an answer', said.every((s) => s.length === 2 && s.every(Boolean)), JSON.stringify(said));
  holds('he goes along with nobody while three talk with him', (await Promise.all(all.map((p) => p.evaluate(() => window.walk.voyage.minds.hand.comes || !!window.walk.voyage.minds.hand.with)))).every((c) => !c), said[2][0]);
  await joe.evaluate(() => window.walk.voyage.minds.ends());
  for (const p of all) await until(p, () => window.walk.voyage.minds.clock > Math.max(window.walk.voyage.minds.ownTill ?? 0, window.walk.voyage.minds.readTill ?? 0) && !window.walk.voyage.minds.asking);
  await Promise.all([joe, ann].map((p) => p.evaluate(() => {
    window.overhead = [];
    window.looking = setInterval(() => {
      const text = window.walk.voyage.minds.lines[0]?.text;
      if (text && window.overhead.at(-1) !== text) window.overhead.push(text);
    }, 50);
  })));
  await types(mia, 'Do you like fish?');
  await until(mia, () => window.walk.voyage.minds.log.filter((l) => l[2] === 'words').length > 2);
  const toMia = `To Mia: ${(await lines(mia)).at(-1)}`, hears = (p) => until(p, (t) => window.overhead.includes(t), toMia);
  const [listens, talking] = await Promise.all([joe, ann].map(hears)), turned = (o) => Math.abs(Math.atan2(Math.sin(o[0] - o[1]), Math.cos(o[0] - o[1]))) < 0.5, off = await once(() => mia.evaluate(() => { const { hand, keeping } = window.walk.voyage.minds, at = window.walk.body.at, h = keeping.hands[0], yaw = h.friend.said.yaw ?? h.friend.yaw; return [Math.atan2(at[0] - hand.spot[0], at[2] - hand.spot[2]), yaw]; }), turned);
  const mixed = await ann.evaluate((others) => window.walk.voyage.minds.meets?.talk.filter(([who, text]) => who && others.includes(text)).length, [...said[0], ...await lines(mia)]);
  holds('who only listens reads for whom it was', listens, toMia);
  holds('and so does who talks with him but has asked nothing just now', talking, toMia);
  holds('what he said to others is not taken for part of one\u2019s own talk', mixed === 0, String(mixed));
  holds('he has turned to whom he answered last', turned(off), JSON.stringify(off));
  await shot(joe, join(folder, 'talks-to-mia.png'));
}

async function comesAgain(p, more = {}) {
  await p.close({ runBeforeUnload: false });
  await wait(1200);
  const next = await b.opens('', { name: p.name, as: p, ...small, ...more });
  holds('one touch goes on', await until(next, () => document.getElementById('go').textContent === 'Continue') && await goes(next));
  await passes(next, 2.5);
  return next;
}

async function water() {
  let mia = await b.opens('', { name: 'mia', ...small });
  await goes(mia, 'Mia');
  await quiet(mia);
  await toTheVillage(mia);
  await stands(mia, 1326, 866, 1322, 854);
  await isKept(mia, standsAt(await state(mia)));
  await stands(mia, 1330, 868, 1322, 854);
  await isKept(mia, standsAt(await state(mia)));
  const dry = (await state(mia)).body, swims = await mia.evaluate(() => {
    const { voyage: v, body } = window.walk, { town } = v.here, { water } = town.facts, [hx, hz] = v.headOf('home-village'), [x, z] = v.frame.here(hx, hz);
    for (let far = 14; far < 60; far += 2) for (let a = 0; a < 6.28; a += 0.3) {
      const at = [x + Math.sin(a) * far, z + Math.cos(a) * far];
      if (town.heightAt(...at) > water - 2.5 || Math.hypot(v.pose.at[0] - at[0], v.pose.at[2] - at[1]) < 12) continue;
      body.set(at[0], water - 1, at[1]);
      return at;
    }
    return null;
  });
  await once(() => mia.evaluate(() => window.walk.body.swims || window.walk.voyage.on === 'sea'), Boolean);
  await passes(mia, 1.5);
  const wet = await mia.evaluate(() => [window.walk.body.swims, window.walk.voyage.on]);
  holds('she swims', !!swims && (wet[0] || wet[1] === 'sea'), JSON.stringify([swims, wet]));
  await shot(mia, join(folder, 'water-swims.png'));
  mia = await comesAgain(mia);
  let now = await state(mia);
  holds('whoever leaves from the water comes back to the last dry place', now.key === 'home-village' && !now.on && Math.hypot(now.body[0] - dry[0], now.body[2] - dry[2]) < 0.7, JSON.stringify([dry, now.body, now.key, now.on]));
  await aboard(mia, 0.3);
  await mia.evaluate(() => {
    const { voyage: v } = window.walk, { dockHead: h, seaWay: s } = v.crossing.home;
    v.worker.postMessage({ castOff: true, puts: [h[0] + s[0] * 160, h[1] + s[1] * 160, 40] });
  });
  await until(mia, () => Math.hypot(window.walk.voyage.row[0] - window.walk.voyage.crossing.home.dockHead[0], window.walk.voyage.row[2] - window.walk.voyage.crossing.home.dockHead[1]) > 100);
  await mia.evaluate(() => void (window.kept_ = null));
  await isKept(mia, (own) => own.on === 1);
  const { raft } = await state(mia);
  await mia.evaluate(() => {
    const { voyage: v } = window.walk;
    v.falls(1, 0);
  });
  await until(mia, () => window.walk.voyage.on === 'sea' && !window.walk.voyage.climb);
  holds('she has fallen from the raft', (await state(mia)).on === 'sea');
  const { her } = await state(mia);
  mia = await comesAgain(mia);
  now = await state(mia);
  holds('whoever leaves from beside the raft comes back aboard, where she lies', now.on === 'raft' && now.raft === raft && Math.hypot(now.her[0] - her[0], now.her[1] - her[1]) < 25, JSON.stringify([her, raft, now]));
  await shot(mia, join(folder, 'water-aboard.png'));
}

async function beside() {
  const mia = await b.opens('', { name: 'mia', ...small });
  await goes(mia, 'Mia');
  await mia.evaluate(() => {
    const { voyage: v, state } = window.walk;
    Object.assign(state, { wakes: null, rises: null, low: 1.6 });
    v.morning.up = true;
    v.morning.stood_();
  });
  await until(mia, () => performance.now() - window.walk.voyage.morning.litAt > 21000);
  await mia.evaluate(async () => {
    const { voyage: v, state } = window.walk, { hourAt } = await import(document.querySelector('script[src*="light."]')?.src ?? performance.getEntriesByType('resource').map((r) => r.name).find((n) => /\/light\.\w+\.js/.test(n))).catch(() => ({}));
    window.sun = [];
    const sees = () => {
      const h = v.places['the-cay'].town.facts.hours, at = hourAt ? hourAt(h, state.t).sun : null;
      window.sun.push(at);
    };
    sees();
    v.morning.done = true;
    window.looking = setInterval(sees, 100);
  });
  await until(mia, () => window.sun.length > 60 && window.walk.voyage.morning.turning && window.sun.some((s, i) => i && Math.hypot(...s.map((x, k) => x - window.sun[i - 1][k])) > 1e-5));
  await passes(mia, 6);
  const sun = await mia.evaluate(() => (clearInterval(window.looking), window.sun)), steps = sun.slice(1).map((s, i) => Math.hypot(...s.map((x, k) => x - sun[i][k])));
  holds('the light goes over into the clock\u2019s without a jump', sun.length > 40 && Math.max(...steps) < 0.04 && steps.some((s) => s > 1e-5) && await mia.evaluate(() => !!window.walk.voyage.morning.turning), `${sun.length} looks, ${Math.max(...steps).toFixed(4)} at the most`);
  await quiet(mia);
  await toTheVillage(mia);
  await stands(mia, 1326, 866, 1322, 854);
  await passes(mia, 2.5);
  const joe = await b.opens('', { name: 'joe', ...small });
  await goes(joe, 'Joe');
  await quiet(joe);
  await atMenu(joe, 'party');
  await joe.click('#party-list li:has-text("Mia") button:has-text("Join")');
  await until(joe, () => window.walk.key === 'home-village' && window.walk.state.walking && window.walk.voyage?.pose);
  await passes(joe, 2.5);
  await mia.evaluate(() => {
    const { voyage: v } = window.walk, { at } = v.pose, { town, body } = { town: v.here.town, body: window.walk.body };
    let best = null;
    for (let a = 0; a < 6.28; a += 0.2) for (let far = 3; far < 22; far += 1) {
      const p = [at[0] + Math.sin(a) * far, at[2] + Math.cos(a) * far];
      if (town.heightAt(...p) > town.facts.water + 0.3 && (!best || far < best[2])) best = [...p, far];
    }
    if (best) body.set(best[0], undefined, best[1]);
  });
  await aboard(joe, 0.3);
  await until(mia, () => window.walk.voyage.mates().length || [...window.walk.together.friends.values()].some((f) => f.said?.on === 'raft'));
  await joe.evaluate(() => window.walk.voyage.uses(true));
  holds('who stands beside the raft is told that somebody has her oar and waits', await isTold(mia, 'is about to sail'), await mia.evaluate(() => window.told_.at(-1)));
  const waits = await joe.evaluate(() => [!!window.walk.voyage.castsAt, window.walk.voyage.tied]);
  holds('and the raft does wait', waits[0] && waits[1], JSON.stringify(waits));
  await shot(mia, join(folder, 'beside-told.png'));
}

async function calls() {
  const all = [];
  for (const name of ['Mia', 'Joe', 'Ann']) {
    const p = await b.opens('', { name, ...small });
    await goes(p, name);
    await quiet(p);
    all.push(p);
  }
  const [mia, joe, ann] = all, reads = (p, words, ms = 6000) => until(p, (w) => [...window.walk.voyage.looks.all.values()].some((m) => !m.own && m.says?.endsWith(w)), words, ms), none = (p) => p.evaluate(() => {
    const { all } = window.walk.voyage.looks;
    for (const m of all.values()) m.e.remove();
    all.clear();
  }), marks = (p) => p.evaluate(() => [...window.walk.voyage.looks.all.values()].filter((m) => !m.own).map((m) => m.says)), far = () => ann.evaluate(() => {
    const { voyage: v, body } = window.walk, at = v.on ? v.feet() : body.at, m = [...window.walk.together.friends.values()].find((f) => f.said?.on && f.at);
    return m ? Math.round(Math.hypot(m.at[0] - at[0], m.at[2] - at[2])) : -1;
  }), puts = (out) => Promise.all([mia, joe].map((p) => p.evaluate((out) => {
    const { voyage: v } = window.walk;
    if (v.crew.captain !== v.me) return;
    const [bx, bz] = [v.row[0], v.row[2]], { dockHead: h } = v.crossing.home, l = Math.hypot(h[0] - bx, h[1] - bz), a = window.berth ??= [bx, bz];
    v.worker.postMessage({ castOff: true, puts: [a[0] + ((h[0] - bx) / l) * out, a[1] + ((h[1] - bz) / l) * out, 40] });
  }, out)));
  await aboard(mia, 0.3);
  await until(joe, () => window.walk.voyage.touched || window.walk.voyage.fleet.size, null, 8000);
  await aboard(joe, -0.4);
  holds('two are on one raft, the third is ashore', await until(mia, () => window.walk.voyage.mates().filter((m) => !m.said.own).length === 1, null, 9000) && !(await state(ann)).on);
  await wait(1500);
  await mia.evaluate(() => Object.defineProperty(window.walk.voyage.morning, 'mastless', { get: () => true }));
  const near = await far();
  await mia.evaluate(() => window.walk.voyage.asksToRow());
  holds('who sails along is asked to row', await reads(joe, 'you row!'), JSON.stringify(await marks(joe)));
  await wait(1200);
  holds('who only stands near reads "look!" and is not asked', near < 40 && (await marks(ann)).every((s) => s.endsWith('look!')) && (await marks(ann)).length === 1, `${near} m, ${JSON.stringify(await marks(ann))}`);
  await puts(62);
  await until(ann, () => [...window.walk.together.friends.values()].some((f) => f.said?.on && f.at && Math.hypot(f.at[0] - window.walk.body.at[0], f.at[2] - window.walk.body.at[2]) > 48), null, 9000);
  await wait(1500);
  for (const p of all) await none(p);
  const off = await far();
  await mia.evaluate(() => window.walk.voyage.pointsAlong(window.walk.voyage.pose.yaw, -0.2));
  holds('out at sea a "look!" stays on the raft', await reads(joe, 'look!') && !(await reads(ann, 'look!', 2500)), `${off} m, ${JSON.stringify(await marks(ann))}`);
  await mia.evaluate(() => window.walk.voyage.falls(1, 0));
  await until(mia, () => window.walk.voyage.on === 'sea' && !window.walk.voyage.climb, null, 5000);
  await mia.evaluate(() => window.walk.voyage.pointsAlong(window.walk.state.yaw, -0.2));
  const heard = await Promise.all([joe, ann].map((p) => reads(p, 'help!')));
  holds('"help!" is read by the one aboard, and by the one ashore who can still come', heard[0] && heard[1], `${await far()} m, ${JSON.stringify([heard, await marks(ann)])}`);
}

async function waits() {
  const [mia, joe] = [await b.opens('', { name: 'mia', ...small }), await b.opens('', { name: 'joe', phone: true })];
  joe.phone = true;
  for (const [p, name] of [[mia, 'Mia'], [joe, 'Joe']]) {
    await goes(p, name);
    await quiet(p);
  }
  await toTheVillage(mia);
  await stands(mia, 1326, 866, 1322, 854);
  await until(mia, () => window.walk.voyage.minds.hand.mine, null, 9000);
  await atMenu(joe, 'party');
  await joe.click('#party-list li:has-text("Mia") button.joins', { timeout: 10000 });
  await until(joe, () => window.walk.key === 'home-village' && window.walk.state.walking && window.walk.voyage?.minds?.hand?.heard, null, 40000);
  await stands(joe, 1323.4, 872.6, 1320.9, 871.6);
  await wait(1500);
  await mia.evaluate(() => {
    const m = window.walk.voyage.minds;
    m.hand.does('walk', { comes: true, near: 1, stays: 25, to: () => m.before(), then: () => {} });
  });
  await wait(300);
  const goesTo = await mia.evaluate(() => !!window.walk.voyage.minds.hand.job?.comes);
  await joe.evaluate(() => {
    const { voyage: v } = window.walk, m = v.minds;
    m.isComingTo = (id = null) => !id || id === 'rar';
    Object.defineProperty(v.gaze, 'with', { get: () => ({ id: 'rar', far: 4, way: 0, off: 0 }), set() {} });
  });
  holds('Rar, kept by one page, stops when the other player walks up to him', goesTo && await until(mia, () => !window.walk.voyage.minds.hand.job && !!window.walk.voyage.minds.comerTo('rar'), null, 4000), String(goesTo));
  await wait(1500);
  const way = await mia.evaluate(() => {
    const { hand, keeping } = window.walk.voyage.minds, to = window.walk.voyage.minds.comerTo('rar'), yaw = hand.walker.yaw;
    return to && [Math.atan2(to[0] - hand.spot[0], to[2] - hand.spot[2]) - yaw, keeping.comersTo('rar').length, hand.sits];
  });
  holds('and it is that one he waits for', !!way && way[1] === 1, JSON.stringify(way));
  await shot(joe, join(folder, 'waits.png'));
  holds('but nobody holds him for good', await until(mia, () => !window.walk.voyage.minds.comerTo('rar'), null, 15000));
}

try {
  await { lands, rafts, full, back, talks, water, beside, calls, waits }[part]();
} catch (e) {
  holds(`the story to its end: ${e.message.split('\n')[0]}`, false);
}
for (const s of b.said.slice(0, 12)) console.log('said', s.slice(0, 300));
await b.close();
process.exit(wrong.length || b.said.some((s) => /Error|is not/.test(s)) ? 1 : 0);
