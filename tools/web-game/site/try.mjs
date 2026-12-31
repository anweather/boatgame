// The first milestone, played by unseen browsers that share nothing but the server: one begins on a computer and brings a friend, who opens the link on a phone of 390 by 844 with a bad line (150 to 200 ms late; it stands still for two seconds, and is cut once); they are on one beach and lash one raft together; two more come while she is at sea; the oar changes hands, one falls in and is pulled out, they come to the dock and walk ashore; one leaves and comes back; and what a phone does by itself (turned sideways, reloaded at sea, no WebGL2, the share sheet), a ninth who finds the party full, a party that is over, and the way on to the near village and up the hill. Every step is asked for and pictured from both sides. Usage: node tools/web-game/site/try.mjs <folder> [--part beach|sea|land|phone|hands|been|ends|squall|back|mast (one part alone; all run side by side when none is named, in processes of their own)] [--standin (the stand-in room, not the server)]
import { spawn } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { helm } from '../../walk-sail/see.mjs';
import { atMenu, browsed, facts, goes, moreOf, ready, shot, shutsMenu, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, standin = args.includes('--standin');
mkdirSync(folder, { recursive: true });
if (!part) {
  const all = await Promise.all(['beach', 'sea', 'land', 'phone', 'hands', 'been', 'ends', 'squall', 'back', 'mast'].map((p) => new Promise((r) => spawn(process.execPath, [fileURLToPath(import.meta.url), ...args, '--part', p], { stdio: 'inherit' }).on('exit', r))));
  process.exit(all.some(Boolean) ? 1 : 0);
}

const b = await browsed(standin ? { line: { rate: 30, lost: 0.1, least: 0.15, late: 0.05 } } : { server: { late: 75, more: 25, limits: part === 'ends' ? { empty: 2500, held: 5000 } : {} } }), wrong = [], done = [], dumps = [];
const holds = (what, fine, more = '') => {
  if (!fine) for (const c of b.browser.contexts()) for (const p of c.pages()) dumps.push(facts(p).then((f) => console.log('   ', p.name, JSON.stringify(f)), () => {}));
  done.push(`${fine ? 'yes' : 'NO '} ${part}: ${what}${more ? ` (${more})` : ''}`);
  console.log(done.at(-1));
  if (!fine) wrong.push(what);
  if (!fine && wrong.length > 1) throw new Error('enough is wrong');
};
const shots = (name, ...pages) => Promise.all(pages.map((p) => shot(p, join(folder, `${part}-${name}-${p.name}.png`)))), pathOf = (p) => p.url().slice(b.at.length), wait = (ms) => new Promise((r) => setTimeout(r, ms));
const up = (p) => p.evaluate(() => {
  const { voyage: v, state } = window.walk;
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  if (v.morning) v.morning.up = true;
});
const looks = (p, yaw, pitch = 0) => p.evaluate(([y, q]) => Object.assign(window.walk.state, { yaw: (window.walk.voyage.on === 'raft' ? window.walk.voyage.pose.yaw : 0) + y, pitch: q }), [yaw, pitch]);
const lays = (p, kind) => p.evaluate((k) => {
  const { beach } = window.walk.voyage.morning, i = beach.things.findIndex((x) => x.kind === k && !x.laid);
  return beach.raft.Lay(k) && (beach.things[i].laid = true);
}, kind);
const takesHer = async (p, off = null) => {
  await p.evaluate((h) => {
    const { voyage: v } = window.walk;
    if (v.on !== 'raft') v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    Object.assign(v, { climb: null, local: [0.3, 0.02, -1.3] });
    if (!v.works) v.uses();
    const by = new Function(`return (${h})`)();
    clearInterval(window.steering);
    window.steering = setInterval(() => by('home'), 50);
  }, helm.toString());
  if (off) await putsOff(p, off);
};
const putsOff = (p, off) => p.evaluate((off) => {
  const { voyage: v } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = off / Math.hypot(told[10] - hx, told[11] - hz);
  v.worker.postMessage({ puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
}, off);
const lets = (p) => p.evaluate(() => (clearInterval(window.steering), window.walk.voyage.keys.clear(), window.walk.voyage.works && window.walk.voyage.uses()));

async function beach() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await ready(ann);
  holds('the first screen has one button, Play', (await facts(ann)).go === 'Play');
  await shots('1-first', ann);
  holds('she wakes on the beach', await goes(ann) && (await facts(ann)).key === 'the-cay');
  holds('the address is the party\'s own', /\/p\/[A-Z0-9]{6}$/.test(ann.url()));
  await up(ann);
  await atMenu(ann);
  await shots('2-menu', ann);
  await ann.click('#bring');
  await ann.fill('#naming-name', 'Ann');
  await shots('3-bring', ann);
  await ann.click('#naming-go');
  await until(ann, () => /copied/.test(document.getElementById('news').textContent));
  const link = await ann.evaluate(() => navigator.clipboard.readText());
  holds('the link is copied', link === ann.url());
  const ben = await b.opens(link.slice(b.at.length), { name: 'ben', phone: true });
  holds('the friend reads who is where', await until(ben, () => document.getElementById('first-line').textContent === 'Ann is on the beach.', null, 8000), (await facts(ben)).line);
  await shots('4-link', ben);
  const from = Date.now();
  holds('one tap, and he is there', await goes(ben, 'Ben'), `${((Date.now() - from) / 1000).toFixed(1)} s here`);
  holds('they see each other', await until(ben, () => window.walk.together.friends.size === 1 && [...window.walk.together.friends.values()][0].at) && await until(ann, () => window.walk.together.friends.size === 1));
  await up(ben);
  await ann.evaluate(() => {
    const { body, state, voyage: v } = window.walk, { beach: at } = v.morning, i = at.things.findIndex((x) => x.kind === 1 && !x.laid);
    body.set(159.4, undefined, 187.6);
    state.high = body.at[1];
    at.held = i;
    at.things[i].held = true;
    v.morning.hand = { id: -1, at: [innerWidth / 2, innerHeight / 2], stays: true };
  });
  await ben.evaluate(() => {
    const { body, state } = window.walk;
    body.set(157.4, undefined, 184.8);
    Object.assign(state, { high: body.at[1], yaw: 0.6, pitch: -0.1 });
  });
  await looks(ann, 0.4, -0.35);
  holds('he sees the log she carries', await until(ben, () => window.walk.voyage.morning.beach.things.some((x) => x.held)));
  await wait(1200);
  await shots('5-log', ann, ben);
  await ann.evaluate(() => {
    const { morning: m } = window.walk.voyage, i = m.beach.held;
    m.drops();
    m.beach.raft.Lay(1);
    m.beach.things[i].laid = true;
  });
  holds('a log she lashes is in his raft too', await until(ben, () => window.walk.voyage.morning.beach.raft.LogsPlaced === 5, null, 6000));
  await lays(ben, 1);
  await lays(ben, 2);
  holds('the log and the mast he puts in make her raft whole', await until(ann, () => window.walk.voyage.morning.whole, null, 6000));
  await wait(1800);
  await shots('6-whole', ann, ben);
  await takesHer(ann);
  await until(ben, () => window.walk.voyage.touched, null, 8000);
  await wait(4000);
  await ben.evaluate(() => {
    const { state, voyage: v, body } = window.walk;
    Object.assign(state, { yaw: Math.atan2(v.pose.at[0] - body.at[0], v.pose.at[2] - body.at[2]), pitch: -0.1 });
  });
  await looks(ann, Math.PI * 0.8, -0.1);
  await wait(700);
  await shots('7-waits', ann, ben);
  holds('she has the oar, and the raft waits for him', await ann.evaluate(() => window.walk.voyage.works && window.walk.voyage.tied && window.walk.voyage.castsAt > 0));
  await ben.evaluate(() => window.walk.voyage.boards(window.walk.voyage.pose.out([-0.4, 0.02, 0.3]), [-0.4, 0.02, 0.3]));
  holds('both are on one raft', await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000) && await until(ben, () => window.walk.voyage.mates().length === 1));
  holds('and leaves as he steps on', await until(ann, () => !window.walk.voyage.tied && window.walk.voyage.sheeted, null, 5000));
  await looks(ann, 0.1, -0.1);
  await looks(ben, Math.PI, -0.2);
  await wait(1500);
  await shots('7-aboard', ann, ben);
  const id = await ben.evaluate(() => window.walk.voyage.me);
  if (b.road) {
    b.road.cut();
    holds('the line is cut, and both are back on her', await until(ann, (me) => [...window.walk.voyage.others.values()].some((o) => o.said.me === me && performance.now() / 1000 - o.at < 1), id, 12000));
    b.road.stop(2000);
    await wait(2600);
    holds('two seconds of silence part nobody', (await facts(ann)).mates === 1 && (await facts(ben)).mates === 1);
  }
}

async function sea() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await ann.evaluate(() => window.walk.voyage.morning.stood_());
  await up(ann);
  await takesHer(ann, 520);
  await wait(4000);
  const ben = await b.opens(pathOf(ann), { name: 'ben', phone: true });
  holds('a friend who comes half way reads that she is at sea', await until(ben, () => /is at sea\.$/.test(document.getElementById('first-line').textContent), null, 8000), (await facts(ben)).line);
  await shots('1-link', ben);
  const from = Date.now(), came = await goes(ben, 'Ben'), f = await facts(ben);
  holds('and wakes on the raft', came && f.on === 'raft' && f.mates === 1, `${((Date.now() - from) / 1000).toFixed(1)} s here`);
  await looks(ann, 0.2, -0.1);
  await wait(1500);
  await shots('2-aboard', ann, ben);
  const others = [];
  for (const name of ['cat', 'dee']) {
    const p = await b.opens(pathOf(ann), { name, size: [400, 260], share: 0.3 });
    await goes(p, name);
    others.push(p);
  }
  holds('four are aboard', await until(ann, () => window.walk.voyage.mates().length === 3), `she counts ${(await facts(ann)).mates} beside her`);
  await wait(1200);
  await shots('3-four', ann, ben);
  const eve = await b.opens(pathOf(ann), { name: 'eve', size: [400, 260], share: 0.3 });
  await goes(eve, 'Eve');
  const e = await facts(eve);
  holds('the fifth is in the water beside her, and is told why', e.on === 'sea' && /holds four/.test(e.hint), e.hint);
  await shots('4-fifth', eve, ann);
  await wait(3000);
  const near = await eve.evaluate(() => {
    const { voyage: v } = window.walk, p = v.pose.in(v.feet());
    return Math.hypot(p[0], p[2]);
  });
  holds('and is not left behind', near < 14, `${near.toFixed(1)} m`);
  await eve.close();
  for (const p of others) await p.close();
  await until(ann, () => window.walk.voyage.mates().length === 1, null, 8000);
  await lets(ann);
  await takesHer(ben);
  holds('the oar changes hands', await until(ann, () => window.walk.voyage.crew.oar && window.walk.voyage.crew.oar !== window.walk.voyage.me, null, 8000) && await until(ben, () => window.walk.voyage.mine.oar));
  await ann.evaluate(() => !window.walk.voyage.works && window.walk.voyage.uses(true));
  const signs = (p) => p.evaluate(() => ['has-left', 'has-right'].map((id) => document.getElementById(id).classList.contains('on')).join());
  await wait(1200);
  const [hers, his] = await Promise.all([signs(ann), signs(ben)]);
  holds('each sees the sign of what their own hands hold', hers === 'false,true' && his === 'true,false', `${hers} and ${his}`);
  await ann.evaluate(() => window.walk.voyage.stops());
  await looks(ann, Math.PI - 0.2, -0.2);
  await wait(1200);
  await shots('5-oar', ann, ben);
  await ann.evaluate(() => window.walk.voyage.falls(1, 0));
  holds('one falls in, and the other sees it', await until(ben, () => [...window.walk.voyage.others.values()].some((o) => o.said.on === 'sea'), null, 6000));
  await looks(ben, 1.4, -0.4);
  await wait(900);
  await shots('6-fell', ann, ben);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, [x, , z] = v.pose.out([1.5, 0, 0]);
    v.sea = v.frame.world(x, z);
    v.goes = [v.row[7], v.row[9]];
    window.kept = setInterval(() => {
      if (v.on !== 'sea') return clearInterval(window.kept);
      const [a, , c] = v.pose.out([1.5, 0, 0]);
      v.sea = v.frame.world(a, c);
    }, 30);
  });
  await lets(ben);
  await ben.evaluate(() => {
    const { voyage: v } = window.walk;
    v.ties(v.row[0], v.row[2], 1.5, false);
    v.local = [0.8, 0.02, 0];
    setTimeout(() => v.uses(true), 400);
    window.pulls = setInterval(() => v.calling() && !v.pulls && v.uses(true), 500);
    setTimeout(() => clearInterval(window.pulls), 9000);
  });
  holds('a hand pulls her out', await until(ann, () => window.walk.voyage.on === 'raft', null, 11000));
}

async function land() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  await ann.evaluate(() => window.walk.voyage.morning.stood_());
  await up(ann);
  await takesHer(ann, 150);
  const ben = await b.opens(pathOf(ann), { name: 'ben', phone: true });
  await goes(ben, 'Ben');
  holds('the squall takes the mast for both', await until(ann, () => window.walk.voyage.morning.mastless, null, 45000) && await until(ben, () => window.walk.voyage.morning.mastless, null, 8000));
  await until(ann, () => window.walk.voyage.places['home-village']?.drawn && window.walk.key === 'home-village', null, 30000);
  await until(ben, () => window.walk.key === 'home-village', null, 30000);
  await wait(1500);
  if ((await facts(ben)).on === 'sea') {
    console.log('  the squall threw him in, for he held on to nothing: he is helped back aboard');
    await ben.evaluate(() => {
      const { voyage: v } = window.walk;
      v.boards(v.pose.out([0.46, 0.02, 0.19]), [0.46, 0.02, 0.19]);
      v.climb = null;
    });
    await until(ann, () => window.walk.voyage.mates().length === 1, null, 5000);
  }
  await looks(ben, 0, -0.1);
  await shots('1-mast', ann, ben);
  await lets(ann);
  await putsOff(ann, 110);
  await wait(1500);
  holds('with the mast gone both are still aboard', (await facts(ann)).on === 'raft' && (await facts(ben)).on === 'raft', JSON.stringify(await Promise.all([ann, ben].map(facts)).then((all) => all.map((f) => [f.on, f.raft, f.key, f.at, f.her, f.hint]))));
  const was = (await facts(ann)).her;
  await ben.evaluate(() => {
    const { voyage: v, state } = window.walk, [hx, hz] = v.crossing.home.dockHead;
    clearInterval(window.steering);
    if (!v.morning.rows) v.morning.takes();
    window.steering = setInterval(() => {
      const [x, z] = v.frame.here(hx, hz), at = v.pose.at;
      state.yaw = Math.atan2(x - at[0], z - at[2]);
      v.morning.pulls = { oar: { id: 77, x0: 100, y0: 600, x: 100, y: 540, far: 60 } };
    }, 60);
  });
  await wait(7000);
  await shots('2-rowed', ann, ben);
  const is = (await facts(ann)).her;
  holds('the friend rows her, whoever has the word', Math.hypot(is[0] - was[0], is[1] - was[1]) > 3, `${Math.hypot(is[0] - was[0], is[1] - was[1]).toFixed(1)} m in 7 s`);
  await ben.evaluate(() => {
    const { voyage: v } = window.walk;
    window.fell = new Promise((r) => {
      const looks = () => {
        const [f] = v.swimmers(), p = f && v.pose.in(f.at);
        if (p) r(Math.hypot(p[0], p[2]));
        else requestAnimationFrame(looks);
      };
      looks();
    });
  });
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.falls(-1, 0);
  });
  const fell = await ben.evaluate(() => Promise.race([window.fell, new Promise((r) => setTimeout(r, 5000, 99))]));
  await ben.evaluate(() => (clearInterval(window.steering), (window.walk.voyage.morning.pulls = null)));
  await ben.touchscreen.tap(195, 380);
  await wait(300);
  await shots('2-reaches', ann, ben);
  holds('she falls in while he rows, and he sees her beside the raft from the first moment', fell < 4, `${fell.toFixed(1)} m`);
  holds('one tap on the picture gets her out and aboard', await until(ann, () => window.walk.voyage.on === 'raft', null, 9000), await ann.evaluate(() => window.walk.voyage.on ?? 'on her feet'));
  await ben.evaluate(() => window.walk.voyage.morning.lets());
  await lets(ann);
  for (const p of [ann, ben]) await p.evaluate(() => {
    const { voyage: v } = window.walk, { body, key } = v.here, [x, z] = v.frame.here(...v.crossing.home.dockHead);
    v.morning.lets();
    body.set(x - 2 - Math.random(), 1.4, z);
    v.leaves([...body.at]);
    window.walk.state.yaw = -Math.PI / 2;
    return key;
  });
  holds('both are ashore in the village', await until(ann, () => window.walk.key === 'home-village' && !window.walk.voyage.on && [...window.walk.together.friends.values()].some((f) => f.at)));
  await wait(1500);
  await shots('3-ashore', ann, ben);
  await atMenu(ben, 'party');
  await shots('4-who', ben);
  await ben.close();
  holds('he leaves, and she hears of it', await until(ann, () => ![...window.walk.together.friends.values()].some((f) => !f.mind), null, 10000));
  const again = await b.opens(pathOf(ann), { name: 'ben', phone: true });
  holds('his link still leads to her', await until(again, () => /in the home village\.$/.test(document.getElementById('first-line').textContent), null, 10000), (await facts(again)).line);
  await shots('5-link', again);
  await goes(again, 'Ben');
  const [his, hers] = await Promise.all([again, ann].map(async (p) => (await facts(p)).at)), off = Math.hypot(...his.map((v, i) => v - hers[i]));
  holds('he comes back beside her', off < 4, `${off.toFixed(1)} m`);
  await until(again, () => [...window.walk.together.friends.values()].some((f) => f.at));
  await wait(1500);
  await shots('6-back', ann, again);
  await again.evaluate(() => document.getElementById('say').click());
  await again.fill('#ask-words', 'Sail to the next smoke');
  await again.click('#faces button');
  await shots('7-asked', again);
  await again.click('#ask .main');
  holds('what he would do next is sent where somebody hears, and kept where nobody does', await until(again, () => document.getElementById('news').textContent === 'Sent. Thank you!' || JSON.parse(localStorage.getItem('told') ?? '[]')[0]?.words === 'Sail to the next smoke', null, 9000));
}

async function phone() {
  const shares = () => {
    navigator.share = async (what) => void (window.shared = what);
  }, ann = await b.opens('', { name: 'ann', phone: true, before: shares });
  await goes(ann);
  await up(ann);
  await wait(800);
  await atMenu(ann);
  await ann.click('#bring');
  await shots('1-name', ann);
  await ann.click('#naming-go');
  await until(ann, () => window.shared);
  const shared = await ann.evaluate(() => window.shared);
  holds('the phone\'s own share sheet gets the link', shared?.url === ann.url() && !(await ann.locator('#naming').isVisible()), shared?.text);
  await ann.evaluate(() => {
    dispatchEvent(new Event('scroll'));
    document.body.scrollTo(0, 400);
    scrollTo(0, 400);
  });
  await ann.touchscreen.tap(200, 500);
  holds('nothing scrolls or grows', await ann.evaluate(() => scrollY === 0 && document.body.scrollTop === 0 && visualViewport.scale === 1 && document.documentElement.scrollWidth <= innerWidth));
  await ann.setViewportSize({ width: 844, height: 390 });
  await wait(700);
  holds('turned sideways the picture fills it', await ann.evaluate(() => Math.abs(document.getElementById('view').clientWidth - innerWidth) < 1 && document.getElementById('view').width > document.getElementById('view').height));
  await shots('2-sideways', ann);
  await atMenu(ann);
  holds('the whole menu can be reached sideways', await ann.evaluate(() => { const r = document.getElementById('panel').getBoundingClientRect(); return r.top >= 0 && r.bottom <= innerHeight; }));
  await shots('3-menu-sideways', ann);
  await shutsMenu(ann);
  const line = await b.opens(pathOf(ann), { name: 'ben', phone: true, size: [844, 390] });
  await until(line, () => document.getElementById('go').textContent === 'Join');
  holds('the first screen fits sideways', await line.evaluate(() => ['go', 'name', 'first-line'].every((id) => {
    const r = document.getElementById(id).getBoundingClientRect();
    return r.top >= 0 && r.bottom <= innerHeight;
  })));
  await shots('4-link-sideways', line);
  await line.close();
  await ann.setViewportSize({ width: 390, height: 844 });
  await ann.evaluate(() => window.walk.voyage.morning.stood_());
  await takesHer(ann, 420);
  await wait(3000);
  const was = (await facts(ann)).her;
  await ann.reload();
  holds('after the page was thrown away at sea, she can carry on', await until(ann, () => document.getElementById('go').textContent === 'Continue', null, 9000));
  await shots('5-again', ann);
  await goes(ann);
  await wait(1200);
  const is = await facts(ann);
  holds('where she was', is.on === 'raft' && Math.hypot(is.her[0] - was[0], is.her[1] - was[1]) < 40, JSON.stringify([was, is.her]));
  const poor = await b.opens('', { name: 'poor', phone: true, before: () => {
    const real = HTMLCanvasElement.prototype.getContext;
    HTMLCanvasElement.prototype.getContext = function (kind, ...a) {
      return kind === 'webgl2' ? null : real.call(this, kind, ...a);
    };
  } });
  await wait(500);
  holds('with no WebGL2 there is one plain sentence', /can't run the game/.test((await facts(poor)).line) && (await facts(poor)).go === null);
  await poor.screenshot({ path: join(folder, 'phone-6-poor.png') });
}

async function hands() {
  const ann = await b.opens('', { name: 'ann', phone: true });
  await goes(ann);
  await up(ann);
  const cdp = await ann.context().newCDPSession(ann), touches = (type, x, y) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ id: 1, x, y }] }), yaw = () => ann.evaluate(() => window.walk.state.yaw);
  const swipes = async (x, y, by) => {
    const was = await yaw();
    await touches('touchStart', x, y);
    for (let i = 1; i <= 8; i++) {
      await touches('touchMove', x + (by * i) / 8, y);
      await wait(30);
    }
    await touches('touchEnd');
    await wait(120);
    return Math.abs(await yaw() - was);
  };
  holds('a swipe turns the head on the right, and on the upper left', await swipes(340, 400, -200) > 0.5 && await swipes(40, 400, 200) > 0.5);
  await ann.evaluate(() => {
    const { voyage: v, state, body } = window.walk, x = v.morning.beach.things.find((t) => t.kind === 1 && !t.laid);
    body.set(x.at.x - 4, undefined, x.at.z - 3);
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(4, 3) - 0.3, pitch: -0.35 });
  });
  await wait(500);
  const [x, y] = await ann.evaluate(() => {
    const m = window.walk.voyage.morning, i = m.beach.things.findIndex((t) => t.kind === 1 && !t.laid);
    return m.lineOf(i).map((p) => m.screen(p)).find((p) => p && p[0] > 210);
  });
  holds('also when it begins on a log', await swipes(x, y, -150) > 0.5);
  await ann.evaluate(() => {
    const { body, state } = window.walk;
    body.set(160, undefined, 186);
    Object.assign(state, { high: body.at[1], yaw: 0.5, pitch: -0.15 });
  });
  await wait(300);
  await ann.touchscreen.tap(260, 300);
  await wait(300);
  await shots('1-shown', ann);
  holds('a tap that finds nothing shows the part that is wanted', await ann.evaluate(() => document.getElementById('ring').classList.contains('on')));
  await ann.evaluate(() => {
    const { morning: m } = window.walk.voyage, i = m.beach.things.findIndex((t) => t.kind === 1 && !t.laid);
    m.beach.held = i;
    m.beach.things[i].held = true;
    m.hand = { id: -1, at: [195, 422], stays: true };
    window.walk.state.yaw = 2.6;
  });
  await wait(400);
  await shots('2-carried', ann);
  holds('who carries a part sees where it goes, also behind them', await ann.evaluate(() => window.walk.voyage.morning.carries && document.getElementById('ring').classList.contains('on')));
  await atMenu(ann);
  await ann.click('#say');
  await ann.click('#ask-words');
  await ann.keyboard.type('Find two friends');
  holds('spaces are written, and nobody waves for an F', await ann.evaluate(() => document.getElementById('ask-words').value === 'Find two friends' && window.walk.state.waves === 0));
}

async function been() {
  const again = () => localStorage.setItem('been', '1'), ann = await b.opens('', { name: 'ann', phone: true, before: again });
  await ready(ann);
  holds('who has played before finds it behind More', await moreOf(ann).then(() => ann.locator('#first-been').isVisible()));
  await shots('1-first', ann);
  await ann.click('#first-been');
  holds('and stands beside the whole raft at once', await until(ann, () => document.getElementById('first').classList.contains('gone') && window.walk.voyage.morning.whole && !window.walk.state.wakes));
  await wait(1000);
  await shots('2-whole', ann);
  await ann.touchscreen.tap(195, 420);
  await ann.evaluate(() => window.walk.state.keys.add('KeyW'));
  holds('and walks onto her', await until(ann, () => window.walk.voyage.on === 'raft', null, 9000));
  await ann.evaluate(() => window.walk.state.keys.clear());
  await takesHer(ann, 260);
  await wait(9000);
  holds('no squall comes a second time', await ann.evaluate(() => !window.walk.voyage.trip && !window.walk.voyage.morning.mastless));
  const cat = await b.opens('', { name: 'cat', size: [400, 260], share: 0.3 });
  await ready(cat);
  await moreOf(cat);
  holds('who is new does not see it', !(await cat.locator('#first-been').isVisible()));
  await goes(cat);
  await up(cat);
  await cat.evaluate(() => {
    const { body, state } = window.walk;
    body.set(159.4, undefined, 187.6);
    state.high = body.at[1];
  });
  await wait(900);
  const ben = await b.opens(pathOf(cat), { name: 'ben', phone: true, before: again });
  await until(ben, () => document.getElementById('go').textContent === 'Join');
  await shots('3-join', ben);
  await moreOf(ben);
  await ben.click('#first-been');
  await until(ben, () => document.getElementById('first').classList.contains('gone'));
  await wait(1200);
  const off = await Promise.all([ben, cat].map((p) => p.evaluate(() => [...window.walk.body.at])));
  holds('beside a friend on the beach one is on one\'s feet, and the raft is as the friend has it', Math.hypot(off[0][0] - off[1][0], off[0][2] - off[1][2]) < 3.5 && await ben.evaluate(() => !window.walk.state.wakes && !window.walk.voyage.morning.whole));
  await shots('4-beside', ben);
}

async function ends() {
  const ann = await b.opens('', { name: 'ann', size: [640, 400] });
  await goes(ann);
  const link = pathOf(ann);
  await up(ann);
  const crowd = await Promise.all(Array.from({ length: 7 }, async () => {
    const context = await b.browser.newContext(), p = await context.newPage();
    await p.route('**/main.*.js', (r) => r.abort());
    await p.goto(b.at + link);
    return p;
  }));
  await until(ann, () => window.partyLine.state === 'in');
  await wait(1200);
  const ninth = await b.opens(link, { name: 'ninth', phone: true });
  holds('the ninth reads that the party is full', await until(ninth, () => /full/.test(document.getElementById('first-line').textContent), null, 8000), (await facts(ninth)).line);
  await ninth.close();
  for (const p of crowd) await p.goto('about:blank').then(() => p.context().close());
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.morning.stood_();
  });
  await takesHer(ann, 60);
  await until(ann, () => window.walk.key === 'home-village', null, 30000);
  await lets(ann);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk, [x, z] = v.frame.here(...v.crossing.home.dockHead);
    v.here.body.set(x - 2, 1.4, z);
    v.leaves([...v.here.body.at]);
  });
  await wait(1200);
  await atMenu(ann);
  await ann.click('#places-row button');
  holds('from the village one sails on to the near village', await until(ann, () => window.walk.key === 'near-village' && window.walk.state.walking && document.getElementById('first').classList.contains('gone'), null, 30000));
  await wait(2000);
  await shots('1-near', ann);
  const ben = await b.opens(link, { name: 'ben', phone: true });
  await goes(ben, 'Ben');
  holds('a friend comes to her there', await until(ben, () => window.walk.key === 'near-village' && [...window.walk.together.friends.values()].some((f) => f.at), null, 20000));
  await wait(1200);
  await shots('2-near', ben);
  await atMenu(ben);
  await ben.click('#places-row button');
  await until(ben, () => window.walk.key === 'home-village' && window.walk.state.walking && document.getElementById('first').hidden, null, 30000);
  await wait(1200);
  await atMenu(ann, 'party');
  await until(ann, () => document.querySelector('#party-list button'), null, 8000);
  await shots('3-apart', ann);
  await ann.click('#party-list button');
  holds('who has gone ahead is followed by one press', await until(ann, () => window.walk.key === 'home-village' && [...window.walk.together.friends.values()].some((f) => f.at), null, 30000));
  await ben.evaluate(() => {
    const { body } = window.walk;
    body.set(1255.2, undefined, 908.2);
    window.walk.state.keys.add('KeyW');
    window.walk.state.yaw = Math.atan2(1253.5 - 1255.2, 909 - 908.2);
  });
  holds('the way up the hill leads there on foot', await until(ben, () => window.walk.key === 'home-hill' && window.walk.state.walking, null, 30000));
  await wait(1500);
  await shots('4-hill', ben);
  await Promise.all([ann, ben].map((p) => atMenu(p).then(() => p.click('#leave'))));
  await until(ann, () => document.getElementById('go')?.textContent === 'Play');
  holds('leaving leads to the first screen', !/\/p\//.test(ann.url()));
  await wait(8500);
  const late = await b.opens(link, { name: 'late', phone: true });
  const over = await until(late, () => /ended/.test(document.getElementById('first-line').textContent), null, 8000);
  holds('a party that is over says so, and one can begin', over && (await facts(late)).go === 'Play', (await facts(late)).line);
}

async function pair(off) {
  const ann = await b.opens('', { name: 'ann', phone: true });
  await goes(ann);
  await until(ann, () => window.walk.voyage?.pose && window.walk.voyage.morning, null, 10000);
  await ann.evaluate(() => window.walk.voyage.morning.stood_());
  await up(ann);
  if (off) await takesHer(ann, off);
  await wait(1500);
  const ben = await b.opens(pathOf(ann), { name: 'ben', phone: true });
  await goes(ben, 'Ben');
  return [ann, ben];
}

const signOf = (p) => p.evaluate(() => {
  const { signIs, signAt } = window.walk.voyage.morning;
  return { is: signIs, at: signAt };
});

async function squall() {
  const [ann, ben] = await pair(330);
  holds('something drifts by, and who has no oar hauls it in', await until(ben, () => window.walk.voyage.morning.signIs === 'drift', null, 40000));
  await looks(ben, 0.2, -0.2);
  await wait(400);
  await shots('1-drifts', ben);
  await until(ben, () => window.walk.voyage.morning.signIs === 'drift', null, 40000);
  for (let i = 0; i < 4 && !(await ben.evaluate(() => window.walk.voyage.drift.of(window.walk.voyage.me))); i++) {
    const { is, at } = await signOf(ben);
    if (is === 'drift') await ben.touchscreen.tap(...at);
    await wait(500);
  }
  holds('and holds it', await until(ben, () => window.walk.voyage.drift.of(window.walk.voyage.me)?.is === 2, null, 5000));
  holds('which the other sees', await until(ann, () => [...window.walk.voyage.drift.all.values()].some((o) => o.is === 2), null, 5000));
  await shots('2-held', ann, ben);
  await ben.touchscreen.tap(200, 200);
  holds('and throws it', await until(ben, () => !window.walk.voyage.drift.of(window.walk.voyage.me), null, 5000));
  await ben.touchscreen.tap(300, 330);
  holds('a tap on nothing points, and the other sees where', await until(ann, () => !!document.querySelector('.looks.on'), null, 4000));
  await shots('3-points', ann, ben);
  await ann.evaluate((off) => {
    const { voyage: v } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = off / Math.hypot(told[10] - hx, told[11] - hz);
    v.worker.postMessage({ puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
  }, 175);
  holds('the squall is seen by both, half a minute before', await until(ben, () => window.walk.voyage.trip?.[1] > -29 && window.walk.voyage.trip[1] < -20, null, 45000));
  await looks(ben, Math.PI, 0.02);
  await wait(4500);
  await shots('4-seen', ann, ben);
  await looks(ben, 0, 0);
  await wait(500);
  await ben.touchscreen.tap(...(await signOf(ben)).at);
  holds('the friend takes the sail down for both', await until(ann, () => window.walk.voyage.sailDown, null, 9000) && await until(ben, () => window.walk.voyage.sailDown));
  await until(ann, () => window.walk.voyage.trip?.[1] > 1, null, 40000);
  await shots('5-upon-her', ann, ben);
  await until(ann, () => window.walk.voyage.trip?.[1] > 8, null, 20000);
  const [hers, his] = await Promise.all([ann, ben].map((p) => p.evaluate(() => [window.walk.voyage.morning.mastless, window.walk.voyage.on])));
  holds('and the mast stands when it has gone over, and nobody is in the water', !hers[0] && !his[0] && hers[1] === 'raft' && his[1] === 'raft', JSON.stringify([hers, his]));
  await until(ben, () => window.walk.voyage.morning.signIs === 'mast', null, 9000);
  await ben.touchscreen.tap(...(await signOf(ben)).at);
  holds('and the sail goes up again', await until(ann, () => !window.walk.voyage.sailDown, null, 9000));
}

async function back() {
  const [ann, ben] = await pair(0);
  await up(ben);
  await ben.evaluate(() => {
    const { body, state } = window.walk;
    body.set(161.5, undefined, 186.5);
    state.high = body.at[1];
  });
  await wait(800);
  await ann.evaluate(() => {
    const { voyage: v } = window.walk;
    v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    v.climb = null;
    v.uses(true);
    v.castsAt = v.clock;
  });
  await wait(9000);
  await shots('1-left', ann, ben);
  const sign = await signOf(ann), far = () => ann.evaluate(() => {
    const { voyage: v } = window.walk, f = [...window.walk.together.friends.values()][0];
    return Math.hypot(f.at[0] - v.pose.at[0], f.at[2] - v.pose.at[2]);
  }), was = await far();
  holds('who was left ashore is marked for whoever sails', sign.is === 'back', `${was.toFixed(0)} m`);
  await ann.touchscreen.tap(...sign.at);
  holds('one tap takes the sail down and the oars in hand', await until(ann, () => window.walk.voyage.sailDown && window.walk.voyage.morning.rows, null, 5000));
  await ann.evaluate(() => (window.walk.voyage.morning.pulls = { oar: { id: 77, x0: 100, y0: 600, x: 100, y: 540, far: 60 } }));
  await wait(3000);
  await shots('2-rows', ann, ben);
  await ben.evaluate(() => {
    window.goes = setInterval(() => {
      const { state, body, voyage: v } = window.walk;
      state.yaw = Math.atan2(v.pose.at[0] - body.at[0], v.pose.at[2] - body.at[2]);
      state.pitch = -0.15;
      const l = v.pose.in(body.at);
      Math.hypot(l[0], l[2]) < 12 ? state.keys.add('KeyW') : state.keys.delete('KeyW');
    }, 60);
  });
  const from = Date.now();
  holds('she is back at the beach, and he steps on', await until(ben, () => window.walk.voyage.on === 'raft', null, 45000), `${((Date.now() - from) / 1000 + 3).toFixed(0)} s`);
  await ben.evaluate(() => (clearInterval(window.goes), window.walk.state.keys.clear()));
  await ann.evaluate(() => (window.walk.voyage.morning.pulls = null));
  await until(ann, () => window.walk.voyage.morning.signIs === 'mast', null, 6000);
  await shots('3-both', ann, ben);
  await ann.touchscreen.tap(...(await signOf(ann)).at);
  await until(ann, () => !window.walk.voyage.sailDown, null, 6000);
  holds('the sail goes up, and she comes off the sand by herself', await until(ann, () => window.walk.voyage.row[24] < 0.5 && Math.hypot(window.walk.voyage.row[7], window.walk.voyage.row[9]) > 1, null, 15000));
}

const within = async (p, test, seconds) => {
  const clock = () => p.evaluate(() => window.walk.voyage.clock), end = (await clock()) + seconds;
  for (;;) {
    const late = (await clock()) > end;
    if (await p.evaluate(test)) return true;
    if (late) return false;
    await wait(60);
  }
}, standsStill = (p) => p.evaluate(() => (window.sign_ = { same: 0 })).then(() => until(p, () => {
  const { mast: { signAt: at }, clock } = window.walk.voyage, was = window.sign_;
  if (clock === was.clock) return false;
  window.sign_ = { clock, at, same: at && was.at && Math.hypot(at[0] - was.at[0], at[1] - was.at[1]) < 2 ? was.same + 1 : 0 };
  return window.sign_.same >= 5;
}, null, 30000));

async function mast() {
  const [ann, ben] = await pair(60);
  await until(ann, () => window.walk.key === 'home-village' && window.walk.voyage.mast, null, 30000);
  await until(ben, () => window.walk.key === 'home-village' && window.walk.voyage.mast, null, 30000);
  await lets(ann);
  const sets = (p, x, z, yaw) => p.evaluate(([x, z, yaw]) => {
    const { voyage: v, state } = window.walk, { body } = v.here;
    clearInterval(window.goes);
    state.keys.clear();
    v.stops();
    body.set(x, undefined, z);
    if (v.on) v.leaves([...body.at]);
    Object.assign(state, { high: body.at[1], yaw, pitch: -0.12, climb: null });
    v.morning.done = true;
  }, [x, z, yaw]), walks = (p) => p.evaluate(() => {
    const to = [[1318.2, 865], [1318.6, 870], [1320.6, 876.8], [1317.3, 879.2]];
    window.goes = setInterval(() => {
      const { state, voyage: { mast: m } } = window.walk;
      if (m.cheer > 0) return state.keys.clear();
      const off = Math.hypot(to[0][0] - m.at[0], to[0][1] - m.at[1]);
      if (off < 0.8 && to.length > 1) to.shift();
      state.yaw = Math.atan2(to[0][0] - m.at[0], to[0][1] - m.at[1]);
      off > 0.5 ? state.keys.add('KeyW') : state.keys.delete('KeyW');
    }, 50);
  }), takes = async (p) => {
    await standsStill(p);
    await p.touchscreen.tap(...(await p.evaluate(() => window.walk.voyage.mast.signAt)));
    return within(p, () => window.walk.voyage.mast.held, 3);
  };
  await sets(ann, 1318.4, 869, 2.9);
  await sets(ben, 1330, 874.8, -1.6);
  await wait(700);
  await shots('0-far', ann);
  await ann.touchscreen.tap(...(await ann.evaluate(() => window.walk.voyage.mast.signAt)));
  holds('one tap on its mark, from afar, walks one there and takes an end', await until(ann, () => window.walk.voyage.mast.held, null, 21000));
  await wait(900);
  await ann.touchscreen.tap(...(await ann.evaluate(() => window.walk.voyage.mast.restAt)));
  await wait(2600);
  await shots('1-alone', ann);
  let from = Date.now();
  holds('alone, with a tap on the sign of its crutches, one drags it there', await until(ann, () => window.walk.voyage.mast.laid.length === 1, null, 50000), `${((Date.now() - from) / 1000 + 3.5).toFixed(0)} s for a brisk walker`);
  await sets(ann, 1321.6, 876, -0.9);
  await wait(900);
  await shots('2-lies', ann);
  await sets(ann, 1321.8, 855.4, 2.4);
  await sets(ben, 1327, 851.4, -1.8);
  holds('each takes an end of the next', await takes(ann) && await within(ben, () => window.walk.voyage.mast.mates.length === 1, 4) && (await wait(500), await sets(ben, ...(await ben.evaluate(() => window.walk.voyage.mast.ends[2 - window.walk.voyage.mast.mates[0].end])), 1.8), await takes(ben)));
  await walks(ann);
  await wait(600);
  await walks(ben);
  await wait(3500);
  await shots('3-two', ann, ben);
  from = Date.now();
  holds('and two bring it', await until(ann, () => window.walk.voyage.mast.laid.length === 2, null, 50000) && await until(ben, () => window.walk.voyage.mast.laid.length === 2, null, 4000), `${((Date.now() - from) / 1000 + 4).toFixed(0)} s`);
  const both = await ann.evaluate(() => window.walk.voyage.mast.laid[1]);
  holds('with a ribbon in the colour of each', both.every((v) => v >= 0) && both[0] !== both[1], JSON.stringify(both));
  await sets(ben, 1300, 872, 0);
  const link = pathOf(ann);
  await ann.close();
  await ben.close();
  await wait(1500);
  const eve = await b.opens(link, { name: 'eve', phone: true });
  await until(eve, () => document.getElementById('go').textContent === 'Play' && !document.getElementById('go').hidden, null, 12000);
  await goes(eve);
  await eve.evaluate(() => window.walk.voyage.morning.stood_());
  await up(eve);
  await takesHer(eve, 60);
  await until(eve, () => window.walk.key === 'home-village' && window.walk.voyage.mast, null, 30000);
  await lets(eve);
  await sets(eve, 1321.6, 876, -0.9);
  holds('who comes later by the same link, with nobody there any more, finds them', await until(eve, () => window.walk.voyage.mast.laid.length === 2, null, 5000));
  await wait(1200);
  await shots('4-found', eve);
}

try {
  await { beach, sea, land, phone, hands, been, ends, squall, back, mast }[part]();
} catch (e) {
  done.push(`NO  ${part}: played to its end (${e.message.split('\n')[0]})`);
  wrong.push('end');
  console.log(done.at(-1));
}
await Promise.all(dumps);
if (!wrong.includes('end')) holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
else console.log(b.said.slice(0, 6));
writeFileSync(join(folder, `${part}.txt`), `${done.join('\n')}\n`);
await b.close();
process.exit(wrong.length ? 1 : 0);
