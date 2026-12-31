// What stands on a phone's screen, tried by unseen browsers on the real room server with a bad line. `points`: a finger rested on something far off, and the friend has a mark on the very same spot, a call, and is seen to have looked; on the raft, at the oar and ashore; a resting walking thumb points at nothing. `counts`: how many things stand there at once in ten moments of an evening, before (--site <a site made earlier>) or now. `screens`: seven screens, a notch, the phone on its side and the left hand among them, and nothing is cut or lies over anything else, with every word where no thumb is. `words`: at the White Salt City at noon, at dusk and at the latest hour there is they are read. Usage: node tools/web-game/site/try-signs.mjs <folder> [--part points | counts | screens | words] [--site <folder>]
import { spawn } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, lets, quiet, stands, steers, wait } from './asea.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = resolve(args[0]), after = (k) => (args.includes(k) ? args[args.indexOf(k) + 1] : null), part = after('--part'), Parts = ['points', 'cries', 'counts', 'screens', 'words'];
mkdirSync(folder, { recursive: true });
if (!part) {
  const left = [...Parts], codes = [];
  await Promise.all([0, 1].map(async () => {
    for (let p; (p = left.shift()); ) codes.push(await new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r)));
  }));
  process.exit(codes.some(Boolean) ? 1 : 0);
}

const b = await browsed({ folder: after('--site') ? resolve(after('--site')) : undefined, server: { late: 75, more: 25 } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
}, shots = (name, ...pages) => Promise.all(pages.map((p) => shot(p, join(folder, `${part}-${name}-${p.name}.png`))));

async function two(size = [390, 844], how = {}) {
  const ann = await b.opens('', { name: 'ann', phone: true, size, ...how });
  await goes(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true });
  await goes(ben, 'Ben');
  await Promise.all([ann, ben].map(quiet));
  await aboard(ann, 0.3);
  await until(ben, () => window.walk.voyage.touched || window.walk.voyage.fleet.size, null, 8000);
  await aboard(ben, -0.4);
  await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000);
  for (const p of [ann, ben]) await p.evaluate(() => (window.walk.voyage.morning.met = { v: null, t: 60 }));
  return [ann, ben];
}

async function rests(p, x, y, ms) {
  p.cdp ??= await p.context().newCDPSession(p);
  await p.cdp.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ id: 1, x, y }] });
  await wait(ms);
  await p.cdp.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
}

const marks = (p) => p.evaluate(() => [...window.walk.voyage.looks.all.values()].map((m) => ({ own: !!m.own, world: m.world, seen: !!m.seen, says: m.says, name: m.mate?.name ?? null, spot: m.e.getBoundingClientRect().toJSON(), aside: m.e.classList.contains('aside') }))), turned = (p, yaw, pitch = 0) => p.evaluate(([yaw, pitch]) => Object.assign(window.walk.state, { yaw, pitch }), [yaw, pitch]), gone = (p) => p.evaluate(() => window.walk.voyage.looks.all.forEach((m) => (m.till = 0)));

const facing = () => {
  const { voyage: v, state } = window.walk, m = [...v.looks.all.values()].find((o) => !o.own), [x, , z] = v.on ? v.feet() : window.walk.body.at, [a, c] = m ? v.frame.here(...m.world) : [0, 0], off = Math.atan2(a - x, c - z) - state.yaw;
  return { there: !!m, works: v.works, off: Math.abs(Math.atan2(Math.sin(off), Math.cos(off))) };
};

async function cries() {
  const [ann, ben] = await two(), reads = (to, words) => until(to, (words) => [...window.walk.voyage.looks.all.values()].some((m) => !m.own && m.says?.endsWith(words)), words, 8000);
  await ann.evaluate(() => Object.defineProperty(window.walk.voyage.morning, 'mastless', { get: () => true }));
  await ann.evaluate(() => window.walk.voyage.pointsAlong(window.walk.voyage.pose.yaw, -1.1));
  holds('with the mast gone, a finger on the raft asks for the oars', await reads(ben, 'you row!'), JSON.stringify((await marks(ben)).map((m) => m.says)));
  await shots('1-you-row', ben);
  for (const p of [ann, ben]) await gone(p);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.4);
  await wait(2500);
  await ann.evaluate(() => (clearInterval(window.steering), window.walk.voyage.stops()));
  await ann.evaluate(() => window.walk.voyage.falls(1, 0));
  await until(ann, () => window.walk.voyage.on === 'sea' && !window.walk.voyage.climb, null, 4000);
  await rests(ann, 200, 380, 900);
  holds('in the water a resting finger calls for help', await reads(ben, 'help!'), JSON.stringify((await marks(ben)).map((m) => m.says)));
  await shots('2-help', ann, ben);
}

async function points() {
  const [ann, ben] = await two(), told = async (what, x, y, by = ann, to = ben) => {
    const before = await by.evaluate(() => window.walk.voyage.pointed?.n ?? 0);
    await rests(by, x, y, 900);
    const fine = await until(to, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own), null, 8000), [own] = (await marks(by)).filter((m) => m.own), [his] = (await marks(to)).filter((m) => !m.own), far = own && his ? Math.hypot(...own.world.map((v, k) => v - his.world[k])) : 1e9;
    holds(`${what}: one rest is one mark, and the friend's stands on the same spot`, fine && far < 0.1 && (await by.evaluate(() => window.walk.voyage.pointed?.n ?? 0)) === before + 1, `${far.toFixed(2)} m apart`);
    return his;
  };
  await until(ben, () => !window.walk.voyage.along || window.walk.voyage.along.place === 'bow', null, 8000);
  await wait(600);
  const yaw = await ann.evaluate(() => window.walk.voyage.pose.yaw);
  await turned(ann, yaw + 0.7, 0.02);
  await turned(ben, yaw + 2.6, 0.02);
  const his = await told('from the raft', 200, 380);
  holds('it says who and what to do', his?.name === 'Ann' || /look!$/.test(his?.says ?? ''), his?.says);
  holds('and leans at the edge while he looks elsewhere', his?.aside);
  await shots('1-elsewhere', ann, ben);
  holds('she is not told he has looked before he has', !(await marks(ann))[0].seen);
  await turned(ben, yaw + 0.7, 0.02);
  holds('he turns, and she sees that he has', await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => m.own && m.seen), null, 8000));
  await shots('2-looked', ann, ben);
  await gone(ben);
  await until(ben, () => !window.walk.voyage.looks.all.size, null, 3000);
  await turned(ben, yaw + 1.9, 0.02);
  await ann.evaluate(() => window.walk.voyage.pointsTo(200, 380));
  await until(ben, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own && m.on), null, 4000);
  await wait(400);
  await ben.touchscreen.tap(...(await ben.evaluate(() => [...window.walk.voyage.looks.all.values()].find((m) => !m.own).on)));
  await wait(1500);
  const his_ = await ben.evaluate(facing), told_ = await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => m.own && m.seen), null, 8000);
  holds('a tap on her mark turns him to it, and is an answer', his_.there && his_.off < 0.3 && told_, JSON.stringify({ ...his_, told: told_ }));
  holds('then it goes by itself', await until(ben, () => !window.walk.voyage.looks.all.size, null, 8000));
  await gone(ann);
  await rests(ann, 80, 760, 1100);
  holds('a thumb that rests where it walks points at nothing', !(await marks(ann)).length);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.05);
  for (const p of [ann, ben]) await until(p, () => window.walk.key === 'home-village' && window.walk.life, null, 30000);
  await ann.evaluate(() => clearInterval(window.steering));
  await wait(400);
  await told('at the oar', 210, 370);
  holds('and she keeps the oar', await ann.evaluate(() => window.walk.voyage.works));
  for (const p of [ann, ben]) await gone(p);
  await wait(300);
  await ben.evaluate(() => window.walk.voyage.pointsAlong(window.walk.voyage.pose.yaw + 2.2, 0.02));
  await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own && m.on), null, 4000);
  await wait(300);
  await ann.touchscreen.tap(...(await ann.evaluate(() => [...window.walk.voyage.looks.all.values()].find((m) => !m.own).on)));
  await wait(2800);
  const turn = await ann.evaluate(facing);
  holds('at the oar a tap on his mark turns her all the way, and the view stays there', turn.there && turn.works && turn.off < 0.15, JSON.stringify(turn));
  await lets(ann);
  for (const p of [ann, ben]) await gone(p);
  const [hx, hz] = await ann.evaluate(() => window.walk.voyage.frame.here(...window.walk.voyage.crossing.home.dockHead));
  await stands(ann, hx - 3, hz, hx + 40, hz + 10);
  await stands(ben, hx - 5, hz + 0.8, hx - 40, hz);
  await wait(900);
  const free = () => [[200, 350], [130, 300], [270, 300], [200, 230]].find(([x, y]) => ['ring', 'offer', 'meets'].map((id) => document.getElementById(id)).every((e) => !e?.classList.contains('on') || (({ left, right, top, bottom }) => Math.hypot((left + right) / 2 - x, (top + bottom) / 2 - y) > 60)(e.getBoundingClientRect()))), spot = await ann.evaluate(free);
  if (String(spot) !== '200,350') console.log(`  a sign stands at 200, 350: ${spot} is taken`);
  await told('ashore', ...spot);
  await wait(500);
  await turned(ben, await ben.evaluate(([x, z]) => Math.atan2(x - window.walk.body.at[0], z - window.walk.body.at[2]), await ann.evaluate(() => [window.walk.body.at[0], window.walk.body.at[2]])), 0);
  await wait(500);
  await shots('3-ashore', ann, ben);
  holds('his arm is up as he sees her', await ben.evaluate(() => [...window.walk.together.friends.values()].some((f) => f.figure.reaches?.some(Boolean))));
}

const seen = () => {
  const on = (e) => {
    const r = e.getBoundingClientRect(), s = getComputedStyle(e);
    return s.display !== 'none' && s.visibility !== 'hidden' && Number(s.opacity) > 0.2 && r.width > 0 && r.right > 0 && r.left < innerWidth && r.bottom > 0 && r.top < innerHeight && (e.textContent.trim() !== '' || e.querySelector('svg') || !!e.closest('#marks') || e.matches('#rings > *'));
  }, all = [['a sign', '#ring'], ['a second sign', '#offer'], ['a small ring', '#rings > i'], ['words', '#hint, #news, #house, #sits, #under'], ['speech', '#heard, #said'], ['somebody to talk to', '#meets'], ['a pointing mark', '#pointing, .looks'], ['a friend\u2019s mark', '#marks > i'], ['a button at the top', '#bar button'], ['the five birds', '#birds'], ['an answer to choose', '#offers button'], ['the thumbs\u2019', '#has-left, #has-right, #legs']];
  return all.flatMap(([name, of]) => [...document.querySelectorAll(of)].filter(on).map((e) => ({ name, id: e.id || e.className, box: (({ left, top, right, bottom }) => [left, top, right, bottom].map(Math.round))(e.getBoundingClientRect()) })));
};

async function most(p, ms = 2500) {
  let best = [];
  for (const end = Date.now() + ms; Date.now() < end; ) {
    const now = await p.evaluate(seen);
    if (now.filter((o) => !o.name.startsWith('the thumbs')).length > best.filter((o) => !o.name.startsWith('the thumbs')).length) best = now;
    await wait(120);
  }
  return best;
}

async function counts() {
  const rows = [], now = !args.includes('--site'), took = async (what, p, ms) => {
    await wait(500);
    const all = await most(p, ms), rest = all.filter((o) => !o.name.startsWith('the thumbs')), by = Object.entries(Object.groupBy(rest, (o) => o.name)).map(([k, v]) => (v.length > 1 ? `${v.length} times ${k}` : k)).join(', '), answers = rest.filter((o) => o.name.startsWith('an answer')).length, n = rest.length - Math.max(0, answers - 1);
    rows.push({ what, n: rest.length, by });
    holds(`${what}: ${rest.length}`, !now || n <= 3, by);
    await shots(`${rows.length}`, p);
  };
  const ann = await b.opens('', { name: 'ann', phone: true });
  await goes(ann);
  await until(ann, () => window.walk.voyage?.morning, null, 20000);
  await rests(ann, 100, 700, 200);
  await ann.evaluate(() => Object.assign(window.walk.state, { wakes: null, rises: null, low: 1.6 }));
  await took('up on the beach, the raft in parts', ann, 4000);
  await ann.context().close();
  const [amy, ben] = await two(), at = (p, key) => until(p, (k) => window.walk.key === k && window.walk.life, key, 40000);
  await took('on the raft with a friend, at the beach', amy);
  await amy.evaluate(() => window.walk.voyage.uses(true));
  await took('just taken the oar', amy);
  await steers(amy, 0.06);
  for (const p of [amy, ben]) await at(p, 'home-village');
  await took('sailing off home, a hand on the oar', amy);
  await ben.evaluate(() => (window.walk.voyage.pointsTo ? window.walk.voyage.pointsTo(200, 380) : null));
  await took('the friend points', amy);
  await lets(amy);
  const [hx, hz] = await amy.evaluate(() => window.walk.voyage.frame.here(...window.walk.voyage.crossing.home.dockHead));
  await stands(amy, hx - 3, hz, hx - 40, hz);
  await stands(ben, hx - 4, hz + 1, hx + 40, hz);
  await took('ashore on the dock with a friend', amy);
  await until(amy, () => window.walk.voyage.minds?.hand?.spot, null, 20000);
  const rar = await amy.evaluate(() => window.walk.voyage.minds.hand.spot);
  await stands(amy, rar[0] + 1.8, rar[2] - 0.4, rar[0], rar[2]);
  await took('near Rar', amy);
  await amy.evaluate(() => window.walk.voyage.minds.begins('rar'));
  await wait(1500);
  await took('talking with Rar', amy);
  await amy.evaluate(() => window.walk.voyage.minds.ends());
  await stands(ben, 1322, 872.6, 1300, 872);
  for (const [name, key, spot] of [['on the mountain\u2019s mole', 'cone-landing', [448, 302, 448, 270]], ['on the salt city\u2019s quay', 'salt-quarter', [238, 68, 238, 40]]]) {
    await amy.evaluate(() => {
      const { voyage: v } = window.walk;
      if (!v.on) v.boards(v.pose.out([0.3, 0.02, 0]), [0.3, 0.02, 0]);
      v.climb = null;
    });
    await steers(amy, 0.06, key);
    await until(amy, (k) => window.walk.voyage.places[k]?.drawn, key, 60000);
    await steers(amy, 0.984, key);
    await at(amy, key);
    await lets(amy);
    await stands(amy, ...spot);
    await took(name, amy, 4000);
  }
  writeFileSync(join(folder, 'counts.json'), JSON.stringify(rows, null, 1));
}

const Screens = [['small', [360, 640]], ['phone', [390, 844]], ['large', [430, 932]], ['tablet', [820, 1180]], ['notch', [393, 852], { top: 59, bottom: 34 }], ['side', [844, 390], { left: 47, right: 47, bottom: 21 }], ['small-side', [640, 360]]];

const over = (a, c, by = 2) => a[0] < c[2] - by && c[0] < a[2] - by && a[1] < c[3] - by && c[1] < a[3] - by;

async function screens() {
  const [ann, ben] = await two();
  const cdp = await ann.context().newCDPSession(ann), says = (html) => ann.evaluate((h) => (window.walk.voyage.morning.done = true, window.walk.voyage.says(h, 30)), html), checked = async (what, safe = {}) => {
    await wait(650);
    const all = (await ann.evaluate(seen)).filter((o) => o.id !== 'waits'), [w, h] = await ann.evaluate(() => [innerWidth, innerHeight]), { top = 0, left = 0, right = 0, bottom = 0 } = safe;
    const cut = all.filter(({ box: [a, c, d, e] }) => a < left - 1 || c < top - 1 || d > w - right + 1 || e > h - bottom + 1), met = all.flatMap((o, i) => all.slice(i + 1).filter((q) => over(o.box, q.box)).map((q) => `${o.id} and ${q.id}`));
    holds(what, all.length > 1 && !cut.length && !met.length, [...cut.map((o) => `${o.id} is cut: ${o.box}`), ...met].join('; ') || `${all.length} things`);
  };
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.06);
  for (const p of [ann, ben]) await until(p, () => window.walk.key === 'home-village' && window.walk.life, null, 30000);
  await ann.evaluate(() => clearInterval(window.steering));
  for (const [name, [width, height], safe] of Screens) for (const left of name === 'phone' || name === 'side' ? [false, true] : [false]) {
    await ann.setViewportSize({ width, height });
    await cdp.send('Emulation.setSafeAreaInsetsOverride', { insets: { top: 0, bottom: 0, left: 0, right: 0, ...(safe ?? {}) } });
    await ann.evaluate((on) => {
      const e = document.getElementById('left-hand');
      if (e.checked !== on) e.click();
    }, left);
    const own = `${width} by ${height}${safe ? ', a notch' : ''}${left ? ', left hand' : ''}`, file = `${name}${left ? '-left' : ''}`;
    await ann.evaluate(() => window.walk.voyage.works || window.walk.voyage.uses(true));
    await says('<b>Left thumb</b> pushes the oar, <b>right thumb</b> has the sail\u2019s rope.<br>Two quick taps let go.');
    await gone(ann);
    await checked(`${own}: at the oar, with words`, safe);
    await shots(`${file}-oar`, ann);
    await ben.evaluate(() => window.walk.voyage.pointsAlong(window.walk.voyage.pose.yaw + 1.6, 0.03));
    await until(ann, () => [...window.walk.voyage.looks.all.values()].some((m) => !m.own), null, 4000);
    await checked(`${own}: and a friend points aside`, safe);
    await shots(`${file}-points`, ann);
    const words = await ann.evaluate(() => [0, innerWidth].map((x) => {
      const { ring } = window.walk.voyage.morning;
      ring.on([Math.max(46, Math.min(innerWidth - 46, x)), innerHeight / 2], 'storms');
      return (({ left, right }) => [left, right])(ring.ring.querySelector('span').getBoundingClientRect());
    }));
    holds(`${own}: a sign's own words are whole at either edge`, words.every(([a, z]) => a >= 0 && z <= width), JSON.stringify(words));
    await gone(ann);
    await lets(ann);
    await ann.evaluate(() => Object.assign(window.walk.state, { pitch: -0.2, yaw: window.walk.voyage.pose.yaw + Math.PI }));
    await checked(`${own}: free on the raft`, safe);
    await ann.locator('#people').evaluate((e) => e.click());
    await wait(300);
    const box = await ann.locator('#party').boundingBox();
    holds(`${own}: who is here fits`, box.x >= (safe?.left ?? 0) && box.x + box.width <= width - (safe?.right ?? 0) && box.y + box.height <= height, JSON.stringify(box));
    await ann.locator('#people').evaluate((e) => e.click());
  }
}

async function words() {
  const [ann, ben] = await two(), light = (rgb) => rgb.map((v) => v / 255).map((v) => (v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4)).reduce((s, v, k) => s + v * [0.2126, 0.7152, 0.0722][k], 0);
  await stands(ben, 160, 175, 160, 190);
  await ann.evaluate(() => window.walk.voyage.uses(true));
  await steers(ann, 0.06, 'salt-quarter');
  await until(ann, () => window.walk.voyage.places['salt-quarter']?.drawn, null, 60000);
  await steers(ann, 0.984, 'salt-quarter');
  await until(ann, () => window.walk.key === 'salt-quarter' && window.walk.life, null, 40000);
  await lets(ann);
  await stands(ann, 237, 67.2, 237, 40);
  await ann.evaluate(() => Object.assign(window.walk.state, { same: false, want: 0.3 }));
  await wait(900);
  for (const [name, t] of [['noon', 0.02], ['dusk', 1], ['late', 1.5]]) {
    await ann.evaluate((t) => {
      const { voyage: v, state, life, body } = window.walk;
      Object.assign(state, { t, want: t, hourTurn: state.hourTurn + 1, pitch: -0.05 });
      v.says('The wind is turning. It will come from the other side.', 20);
      const near = life.all.filter((o) => o.last).sort((a, b) => Math.hypot(a.last[0] - body.at[0], a.last[2] - body.at[2]) - Math.hypot(b.last[0] - body.at[0], b.last[2] - body.at[2]))[0];
      state.yaw = Math.atan2(near.last[0] - body.at[0], near.last[2] - body.at[2]);
      window.told = near;
    }, t);
    await wait(3000);
    await ann.evaluate(() => window.townTalk?.now?.freely(window.told, 'White all day. Pink at night.', 0.1, '', true, 9));
    await wait(1600);
    await shots(name, ann);
    const at = await ann.locator('#hint').boundingBox(), png = await ann.screenshot({ clip: { x: at.x + 3, y: at.y + at.height / 2, width: 9, height: 4 } }), rgb = await ann.evaluate(async (b64) => {
      const i = await createImageBitmap(new Blob([Uint8Array.from(atob(b64), (v) => v.charCodeAt(0))])), c = new OffscreenCanvas(i.width, i.height).getContext('2d');
      c.drawImage(i, 0, 0);
      return [...c.getImageData(0, 0, 9, 4).data].reduce((s, v, k) => ((s[k % 4] += v / 36), s), [0, 0, 0, 0]).slice(0, 3);
    }, png.toString('base64')), contrast = 1.05 / (light(rgb) + 0.05);
    holds(`${name}: words are read, 7 to 1 at least`, contrast > 7, `${contrast.toFixed(1)} to 1`);
  }
}

await { points, cries, counts, screens, words }[part]();
for (const line of b.said) console.log(`  ${line}`);
await b.close();
process.exit(wrong.length ? 1 : 0);
