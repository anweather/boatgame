// Two phones for two people who cannot hold one: each sees its screen as a picture and does what a file of deeds says, together over the real room server, from the first screen to the question in the village. Time stands still for both while either of them thinks, and passes for both alike; the seconds in between are passed step by step and only the last is drawn. The second phone opens when the first has sent its link, by whatever way it found. Usage: node tools/web-game/site/strangers.mjs <folder> [--site <a made site kept aside, in place of out/>] [--oar stays (the oar that stays where it is left)] [--whole (both begin on their feet beside the whole raft)] [--alone (each plays a game of their own, and the other's time is their own too)] [--minds <folder> (the people with minds are asked there: ../minds/answers.mjs; time stands still for whoever waits longer than a second)] [--sea (with --whole: both aboard on the first crossing, nobody at the oar, 560 m from home, the reef and the squall before them)] [--home (both begin on home's dock beside the raft with her new mast, somebody there greeted, the long mast laid)] [--been (with it: come home from the town in the caps, so that the wind blows for the mountain)] [--twice (with --home: come home from the mountain, so that it blows out along the salt barges' lane)] [--off (with it: both aboard, half way to the Smoking Mountain)] [--ashore (with --off: both on its mole)] [--salt (with --off: the White Salt City in the mountain's place)] [--caps (with --off: to the town in the caps instead, with Rar aboard, and Zer has told whose the amber lantern is)] [--knows <who>:<what>:<thing>,... (what one has done with whom before, as rows of minds/memory.js: loth:heard:foot)] [--walks (with --home --alone: a trial of the view and the walk alone: first from the beach to Loth, 27 m off and behind one's shoulder; then, after the deed { "next": true }, from the raft at the dock's head to the dock's land end; walks.json in its own folder counts the seconds, how far the view was turned and how often it went astray)] (it stays open two hours; an empty file <folder>/stop ends it). Each hand asks by: node tools/web-game/site/strangers.mjs <folder> <1 or 2> '<deed>' and is answered when the time it asked for has passed; see.png in its own folder is its screen. A deed: { "tap": [x, y], "times": 2, "type": "words", "down": { "1": [x, y] }, "move": { "1": [x, y] }, "up": [1], "ms": 1500 }, or { "tomorrow": true }: the phone is put away, the server is ended and begun again, and a day later (for two together: when both have put theirs away) the plain address is opened on the same phone. What was done when is kept in <folder>/story.jsonl.
import { appendFileSync, existsSync, mkdirSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';

const args = process.argv.slice(2), Far = args.includes('--salt') ? { key: 'salt-quarter', leg: 6, yaw: 70, stands: [[236.8, 67], [239.4, 67.4]] } : args.includes('--caps') ? { key: 'cap-landing', leg: 1, yaw: 90, stands: [[300, 112], [302, 112]] } : { key: 'cone-landing', leg: 5, yaw: 160, stands: [[449, 272], [451, 273]] }, folder = resolve(args[0]), Step = 50, Most = 20000, Size = [390, 844], oar = args.includes('--oar') ? `?oar=${args[args.indexOf('--oar') + 1]}` : '', wait = (ms) => new Promise((r) => setTimeout(r, ms));

if (/^[12]$/.test(args[1] ?? '')) {
  const own = join(folder, args[1]), done = join(own, 'done.json'), until = Date.now() + 580e3;
  JSON.parse(args[2]);
  rmSync(done, { force: true });
  writeFileSync(join(own, 'next.json'), args[2]);
  renameSync(join(own, 'next.json'), join(own, 'do.json'));
  while (!existsSync(done) && Date.now() < until) await wait(80);
  await wait(30);
  console.log(existsSync(done) ? readFileSync(done, 'utf8') : 'still waiting: ask again with {"ms":100}');
  process.exit(0);
}

const alone = args.includes('--alone'), asked = new Map();
async function mindsIn() {
  if (!args.includes('--minds')) return null;
  const [{ Minds }, { fromFolder }, { Purse }] = await Promise.all(['minds', 'doors', 'purse'].map((f) => import(`../server/${f}.mjs`))), minds = new Minds({ door: fromFolder(resolve(args[args.indexOf('--minds') + 1])), purse: new Purse({ limits: { party: 9, address: 99, day: 99 } }), within: 6e5, patient: 6e5 }), thinks = minds.thinks.bind(minds);
  minds.thinks = async (p, who, more) => {
    asked.set(who.party, null);
    try {
      return await thinks(p, who, more);
    } finally {
      asked.delete(who.party);
    }
  };
  return minds;
}

const { served } = await import('./serve.mjs'), { RoomServer } = await import('../server/room-server.mjs'), { Hears } = await import('../server/hears.mjs'), { laid } = await import('../server/badline.mjs'), { Worlds } = await import('../server/worlds.mjs'), { remembers } = await import('../server/minds.mjs');
const { chromium } = createRequire(import.meta.url)('playwright'), heard = new Hears(join(folder, 'heard')), own = { minds: await mindsIn(), days: 0 }, time = () => Date.now() + own.days * 86400e3, begins = async (at) => {
  own.worlds = await new Worlds(join(folder, 'worlds'), { time, room: { writes: 1000 } }).begins();
  own.room = new RoomServer({ heard, minds: own.minds, worlds: own.worlds, remembers, time, secret: Buffer.alloc(32, 7) });
  return own.room.opens(at);
}, port = await begins(0), road = await laid(port, { late: 40, more: 20 });
await heard.begins();
const site = await served(args.includes('--site') ? resolve(args[args.indexOf('--site') + 1]) : undefined, 0, undefined, port, road.port), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });

const Goals = [[1315.1, 878.6], [1324.4, 872.9]], around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

class Phone {
  constructor(name) {
    Object.assign(this, { name, own: join(folder, name), owes: 0, n: 0, played: 0, fingers: new Map(), page: null, up: [], todo: [], errors: [], busy: false });
    mkdirSync(this.own, { recursive: true });
  }

  async opens(url) {
    const fresh = !this.context, context = (this.context ??= await browser.newContext({ viewport: { width: Size[0], height: Size[1] }, hasTouch: true, isMobile: true }));
    if (fresh) await context.clock.install();
    const page = await context.newPage();
    await page.addInitScript(() => {
      const g = WebGL2RenderingContext.prototype, line = new MessageChannel(), turns = [];
      for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) {
        const real = g[k];
        g[k] = function (...a) {
          return window.blind ? undefined : real.apply(this, a);
        };
      }
      line.port1.onmessage = () => turns.shift()?.();
      const turn = () => new Promise((r) => (turns.push(r), line.port2.postMessage(0)));
      let next = [];
      window.steps = () => {
        const asked = window.requestAnimationFrame.bind(window);
        window.requestAnimationFrame = (f) => (f.name === 'frame' ? next.push(f) : asked(f));
      };
      window.passes = async (seen) => {
        for (let i = 0; window.walk?.voyage?.waits && window.walk.voyage.askedOnce && i < 3000; i++) await turn();
        window.blind = !seen;
        const all = next;
        next = [];
        for (const f of all) f(performance.now());
      };
      Object.defineProperty(navigator, 'share', { value: async ({ url, text }) => void (window.sharedLink = { url, text }) });
      let its = null;
      Object.defineProperty(window, 'walkSite', { get: () => its, set: (v) => {
        const begins = v.begins.bind(v);
        v.begins = (api) => (Object.defineProperty(window.walk.state, 'share', { get: () => 0.75, set: () => {} }), begins(api));
        its = v;
      } });
    });
    page.on('pageerror', (e) => this.errors.push(e.message));
    await page.goto(url);
    this.page = page;
    this.cdp = await context.newCDPSession(page);
    await wait(3500);
    await context.clock.pauseAt(await page.evaluate(() => Date.now() + 20));
    await page.evaluate(() => window.steps());
    await this.step(true);
    await this.sees();
  }

  async putAway() {
    await this.page.evaluate(() => dispatchEvent(new Event('pagehide'))).catch(() => {});
    await wait(300);
    this.till = await this.page.evaluate(() => Date.now());
    await this.page.close();
    Object.assign(this, { page: null, away: true, stood: true });
    this.fingers.clear();
  }

  async wakes() {
    await this.context.clock.pauseAt(Math.max(Date.now() + own.days * 86400e3, this.till + 3600e3));
    await this.context.clock.resume();
    this.away = false;
    await this.opens(`${site.at}${oar}`);
    await this.answers();
  }

  touches(type, ids) {
    return this.cdp.send('Input.dispatchTouchEvent', { type, touchPoints: ids.map((id) => ({ id: Number(id), x: this.fingers.get(id)[0], y: this.fingers.get(id)[1] })) });
  }

  takes(deed) {
    const { fingers } = this, moves = Object.entries(deed.move ?? {}), puts = (id, at, type) => async () => {
      if (at) fingers.set(id, at);
      await this.touches(type, at ? [...fingers.keys()] : [id]);
      if (!at) fingers.delete(id);
    };
    this.up = (deed.up ?? []).map(String);
    this.todo = [];
    for (let k = 0; deed.tap && k < Math.min(3, deed.times ?? 1); k++) this.todo.push(puts('9', deed.tap, 'touchStart'), puts('9', null, 'touchEnd'));
    if (deed.type) this.todo.push(() => this.page.keyboard.type(String(deed.type).slice(0, 300)));
    for (const [id, p] of Object.entries(deed.down ?? {})) this.todo.push(puts(id, p, 'touchStart'));
    const from = new Map();
    for (let i = 1; i <= 4 && moves.length; i++) this.todo.push(async () => {
      for (const [id, p] of moves) if (fingers.has(id)) {
        if (!from.has(id)) from.set(id, [...fingers.get(id)]);
        fingers.set(id, [0, 1].map((k) => from.get(id)[k] + ((p[k] - from.get(id)[k]) * i) / 4));
      }
      await this.touches('touchMove', [...fingers.keys()]);
    });
    this.owes = this.todo.length * Step + Math.max(Step, Math.min(Most, Number(deed.ms) || 300));
  }

  async waits() {
    const code = /\/p\/(\w{6})/.exec(this.page.url())?.[1];
    if (!asked.has(code)) return;
    if (asked.get(code) === null) asked.set(code, this.played);
    while (asked.has(code) && this.played - asked.get(code) >= 1000) await wait(100);
    await wait(120);
  }

  async step(seen = this.owes <= 2 * Step) {
    await this.waits();
    const at = (what) => process.env.TRACE && console.log(this.name, this.played, what);
    at('todo');
    await this.todo.shift()?.();
    at('clock');
    await this.page.clock.runFor(Step);
    at('pass');
    await this.page.evaluate((s) => window.passes?.(s), seen);
    at('done');
    this.played += Step;
    this.owes -= Step;
    if (this.walk && this.played % (5 * Step) === 0) await this.walks();
  }

  async sees() {
    for (const id of this.up.filter((i) => this.fingers.has(i))) {
      await this.touches('touchEnd', [id]);
      this.fingers.delete(id);
    }
    this.up = [];
    await this.page.screenshot({ path: join(this.own, 'see.png'), timeout: 60000 });
    await this.page.screenshot({ path: join(this.own, `see-${String(this.n).padStart(3, '0')}.jpg`), type: 'jpeg', quality: 55, timeout: 60000 });
  }

  async atHome() {
    const first = this.name === '1', inside = () => {
      const w = window.walk;
      return !!w?.state.walking && !!w.voyage?.pose && document.getElementById('first').classList.contains('gone');
    };
    if (this.stood || !(await this.page.evaluate(inside))) return;
    await this.page.evaluate(() => {
      const { state, voyage: { morning: m } } = window.walk;
      Object.assign(state, { wakes: null, rises: null, low: 1.6 });
      m.up = true;
      m.stood_();
      m.done = true;
      m.met = { v: null, t: 60 };
    });
    if (!alone && (first ? !two.page || !(await two.page.evaluate(inside)) : !one.stood)) return;
    const steps = async (n) => {
      for (let i = 0; i < n; i++) await Promise.all([this.step(false), first || alone ? null : one.step(false)]);
    };
    for (let i = 0; !first && !alone && i < 40 && !(await this.page.evaluate(() => window.walk.voyage.touched || window.walk.voyage.fleet.size)); i++) await steps(4), await wait(100);
    await this.page.evaluate(([first, leg]) => {
      const { voyage: v } = window.walk, { crossing: { home: { dockHead: h, seaWay: s } } } = v;
      if (!first && !v.touched && v.fleet.size) v.goesWith([...v.fleet.keys()][0]);
      v.worker.postMessage({ noSquall: true });
      v.words.length = 0;
      v.worker.postMessage({ leg, puts: [h[0] + s[0] * 3.4, h[1] + s[1] * 3.4, 80] });
      v.boards(v.pose.out([first ? 0.4 : -0.4, 0.02, 0]), [first ? 0.4 : -0.4, 0.02, 0]);
      v.climb = null;
    }, [first, args.includes('--twice') ? 6 : args.includes('--been') ? 5 : 1]);
    for (let i = 0; i < 60 && (await this.page.evaluate(() => window.walk.key !== 'home-village' || !window.walk.life || !window.walk.voyage.posts)); i++) await steps(10), await wait(200);
    if (args.includes('--off')) {
      await this.page.evaluate(([{ key, leg }, along]) => {
        const { voyage: v } = window.walk, h = v.crossing.home.dockHead, m = v.headOf(key);
        window.walk.state.pitch = 0;
        v.mast.done = true;
        v.words.length = 0;
        v.worker.postMessage({ leg, castOff: true, puts: [...h.map((x, i) => x + (m[i] - x) * 0.55), (Math.atan2(m[0] - h[0], m[1] - h[1]) * 180) / Math.PI] });
        if (!along || !v.minds?.hand) return;
        for (const row of [['zer', 'met', ''], ['zer', 'granted', 'company'], ['zer', 'heard', 'zers'], ['rar', 'met', ''], ['rar', 'granted', 'verse']]) v.minds.adds(...row);
        v.minds.hand.keeps(3, v.me);
        v.minds.hand.boards();
      }, [Far, args.includes('--caps') && (first || alone)]);
      for (let i = 0; i < 80 && (await this.page.evaluate((key) => window.walk.key !== key || !window.walk.life, Far.key)); i++) await steps(6), await wait(250);
      if (args.includes('--ashore')) await this.page.evaluate(([first, { key, yaw, stands }]) => {
        const { voyage: v, state } = window.walk, h = v.crossing.home.dockHead, m = v.headOf(key), { body } = v.here;
        v.worker.postMessage({ puts: [...h.map((x, i) => x + (m[i] - x) * 0.985), yaw] });
        body.set(stands[first ? 0 : 1][0], undefined, stands[first ? 0 : 1][1]);
        v.leaves([...body.at]);
        v.moors();
        Object.assign(state, { high: body.at[1], yaw: 0, pitch: 0.03, climb: null });
      }, [first, Far]);
      if (args.includes('--ashore')) await steps(6), await this.page.evaluate(() => window.walk.voyage.moors());
      await this.knows();
      this.stood = true;
      return void (await this.step(true));
    }
    await this.page.evaluate(([first, alone]) => {
      if (alone) sessionStorage.setItem('asked', '1');
      const { voyage: v, state } = window.walk, [x, z] = v.frame.here(...v.crossing.home.dockHead), { body } = v.here;
      body.set(x - 3, undefined, z + (first ? 0.5 : -0.6));
      v.leaves([...body.at]);
      v.moors();
      v.mast.done = !alone;
      Object.assign(state, { high: body.at[1], yaw: alone ? -1.7 : Math.PI / 2, pitch: 0, climb: null });
    }, [first, alone]);
    await this.knows();
    this.stood = true;
    if (args.includes('--walks')) await this.sets(0);
    await steps(4);
    await this.step(true);
  }

  async sets(n) {
    this.walk = { n, from: this.played, turned: 0, astray: 0, near: false, was: null, done: false, reached: null };
    await this.page.evaluate(([n, to]) => {
      const { voyage: v, state } = window.walk, { body } = v.here, [x, z] = v.frame.here(...v.crossing.home.dockHead), m = v.minds;
      m.hold.triesAt = 1e9;
      m.ends();
      if (n === 0) {
        body.set(1296, undefined, 898);
        if (v.on) v.leaves([...body.at]);
        return void Object.assign(state, { high: body.at[1], yaw: Math.atan2(to[0] - 1296, to[1] - 898) + 2.1, pitch: 0, climb: null });
      }
      const [a, b] = v.crossing.home.dockHead, s = v.crossing.home.seaWay;
      v.worker.postMessage({ castOff: true, puts: [a + s[0] * 2.6, b + s[1] * 2.6, 80] });
      v.boards(v.pose.out([0.3, 0.02, 0]), [0.3, 0.02, 0]);
      Object.assign(v, { climb: null, arrived: true });
      state.yaw = Math.atan2(to[0] - x, to[1] - z) + 2.4;
      setTimeout(() => v.moors(), 300);
    }, [n, Goals[n]]);
  }

  async walks() {
    const { walk: w } = this;
    if (!w || w.done) return;
    const [at, yaw, on, goal] = await this.page.evaluate(([n, to]) => {
      const { voyage: v, state, body } = window.walk, l = v.minds.who('loth');
      return [v.on ? v.feet() : [...body.at], state.yaw, v.on, n === 0 ? [(l.at ?? l.spot)[0], (l.at ?? l.spot)[2]] : to];
    }, [w.n, Goals[w.n]]), off = Math.abs(around(Math.atan2(goal[0] - at[0], goal[1] - at[2]) - yaw)), far = Math.hypot(goal[0] - at[0], goal[1] - at[2]);
    if (w.was !== null) w.turned += Math.abs(around(yaw - w.was));
    w.was = yaw;
    if (off < 0.5) w.near = true;
    else if (off > 1.1 && w.near) (w.near = false), w.astray++;
    if (far < (w.n ? 2.5 : 3) && !on && (w.n || off < 0.7)) Object.assign(w, { done: true, reached: this.played });
    writeFileSync(join(this.own, `walks-${w.n}.json`), JSON.stringify({ walk: w.n, reached: w.done, seconds: Math.round((this.played - w.from) / 100) / 10, turned: Math.round(w.turned * 57), astray: w.astray, far: Math.round(far * 10) / 10, deeds: this.n }));
  }

  async knows() {
    const rows = args.includes('--knows') ? args[args.indexOf('--knows') + 1].split(',').map((r) => r.split(':')) : [];
    await this.page.evaluate((rows) => rows.forEach(([who, what, thing = '']) => window.walk.voyage.minds?.adds(who, what, thing)), rows);
  }

  async atSea() {
    const steps = async (n) => {
      for (let i = 0; i < n; i++) await Promise.all([one.step(false), this.step(false)]);
    }, boards = (p, x) => p.page.evaluate((x) => {
      const { voyage: v } = window.walk;
      if (!v.touched && v.fleet.size) v.goesWith([...v.fleet.keys()][0]);
      v.boards(v.pose.out([x, 0.02, -0.4]), [x, 0.02, -0.4]);
      v.climb = null;
    }, x);
    await steps(6);
    await boards(one, 0.4);
    for (let i = 0; i < 40 && !(await this.page.evaluate(() => window.walk.voyage.touched || window.walk.voyage.fleet.size)); i++) await steps(4), await wait(100);
    await boards(this, -0.4);
    for (let i = 0; i < 40 && !(await one.page.evaluate(() => window.walk.voyage.mates().length)); i++) await steps(4), await wait(100);
    await one.page.evaluate(() => {
      const { voyage: v, state } = window.walk, home = v.crossing.home.dockHead, cay = v.crossing.told.slice(10, 12), l = Math.hypot(cay[0] - home[0], cay[1] - home[1]), at = home.map((x, i) => x + ((cay[i] - x) * 560) / l);
      v.worker.postMessage({ castOff: true, puts: [...at, (Math.atan2(home[0] - at[0], home[1] - at[1]) * 180) / Math.PI] });
      Object.assign(state, { yaw: v.pose.yaw, pitch: 0 });
    });
    await steps(20);
    await one.page.evaluate(() => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw, pitch: 0 }));
  }

  async stands() {
    if (args.includes('--home')) return this.atHome();
    if (this.stood || !args.includes('--whole')) return;
    this.stood = await this.page.evaluate((side) => {
      const w = window.walk, m = w?.voyage?.morning;
      if (!w?.state.walking || !m || !w.voyage.pose || !document.getElementById('first').classList.contains('gone')) return false;
      Object.assign(w.state, { wakes: null, rises: null, low: 1.6 });
      m.up = true;
      m.stood_();
      w.body.set(161.6 + side, undefined, 186.6 - side);
      Object.assign(w.state, { high: w.body.at[1], yaw: Math.atan2(w.voyage.pose.at[0] - 161.6 - side, w.voyage.pose.at[2] - 186.6 + side), pitch: -0.12 });
      return true;
    }, this.name === '1' ? 0 : 1.2);
    if (this.stood && args.includes('--sea') && this.name === '2') await this.atSea();
    if (this.stood) await this.step(true), await this.step(true);
  }

  async answers(trouble = '') {
    this.n++;
    await this.stands();
    await this.sees();
    const is = await this.page.evaluate(() => {
      const w = window.walk, v = w?.voyage, on = (id) => document.getElementById(id)?.classList.contains('on');
      return { key: w?.key, on: v?.on ?? null, works: v?.works, rows: v?.morning?.rows, where: v?.morning?.where?.() ?? null, laid: v?.morning?.beach.raft.LogsPlaced, mastless: v?.morning?.mastless, down: v?.sailDown, oar: v?.row ? Math.round(v.row[16]) : null, off: v?.row && v.pose ? Math.round((((Math.atan2(v.crossing.home.dockHead[0] - v.row[0], v.crossing.home.dockHead[1] - v.row[2]) - Math.atan2(...v.frame.wayOut(Math.sin(v.pose.yaw), Math.cos(v.pose.yaw))) + 3 * Math.PI) % (2 * Math.PI)) - Math.PI) * 57.3) : null, far: v?.row ? Math.round(v.dockFar) : null, squall: v?.trip ? Math.round(v.trip[1]) : null, thing: v?.drift?.of(v.me)?.is ?? null, minds: v?.minds ? { with: v.minds.meets?.id ?? null, log: v.minds.log.splice(0), rows: v.minds.own.rows.map((r) => r.slice(1, 4).join(' ')), rar: v.minds.hand ? [v.minds.hand.on, v.minds.hand.comes, v.minds.hand.job?.does ?? null] : null } : null, points: v?.pointed?.n ?? 0, waves: w?.state?.waves, mast: v?.mast ? [v.mast.end, v.mast.laid.length] : null, lamp: v?.thing?.hung ? [v.thing.has, v.thing.hauls, v.thing.hung.length] : null, caps: v?.row && v.headOf ? Math.round(Math.hypot(...v.headOf('cap-landing').map((x, i) => x - v.row[i * 2]))) : null, mountain: v?.row && v.headOf ? Math.round(Math.hypot(...v.headOf('cone-landing').map((x, i) => x - v.row[i * 2]))) : null, fire: v?.thing?.stones ? [v.thing.has, v.thing.strokes, Math.round(v.thing.grown * 100), v.thing.hung.length, v.thing.thrown[0]] : null, red: v?.ways?.red.size ?? null, city: v?.row && v.headOf ? Math.round(Math.hypot(...v.headOf('salt-quarter').map((x, i) => x - v.row[i * 2]))) : null, saw: v?.thing?.saws ? [v.thing.has, v.thing.end, Math.round(v.thing.cut * 100), v.thing.hung.length, v.thing.thrown] : null, goes: v?.ways?.wish.goes ?? null, cargo: v?.ways?.cargo.get(v.raft)?.all.length ?? 0, home: v?.ways?.home?.hung.length ?? null, white: v?.ways?.white.size ?? null, knees: v?.ways?.knees ?? null, friends: w?.together?.friends.size, hint: on('hint') ? document.getElementById('hint').textContent : '', asked: on('ask'), at: (v?.on && v.pose ? v.feet() : w?.body?.at)?.map((x) => Math.round(x)), did: v?.morning?.watched.said().firsts ?? null };
    }).catch(() => null);
    appendFileSync(join(folder, 'story.jsonl'), `${JSON.stringify({ who: this.name, n: this.n, played: this.played / 1000, deed: this.deed, is, errors: this.errors.splice(0) })}\n`);
    this.busy = false;
    writeFileSync(join(this.own, 'done.json'), JSON.stringify({ deed: this.n, seconds: Math.round(this.played / 1000), ...(this.walk ? { there: this.walk.done } : {}), ...(trouble ? { trouble } : {}) }));
  }
}

async function tomorrow(all) {
  for (const p of all) if (p.page) await p.putAway();
  if (!alone && phones.some((p) => p.context && !p.away && !p.left)) return;
  own.days++;
  await own.room.closes();
  await own.worlds.ends();
  await begins(port);
  for (const p of alone ? all : phones.filter((o) => o.away)) await p.wakes();
}

const one = new Phone('1'), two = new Phone('2'), phones = [one, two], end = Date.now() + 120 * 60e3;
await one.opens(`${site.at}${oar}`);
if (alone) await two.opens(`${site.at}${oar}`);
console.log('open');
while (Date.now() < end && !existsSync(join(folder, 'stop'))) {
  if (!two.page && !two.context && one.page) {
    const sent = await one.page.evaluate(() => window.sharedLink?.url ?? null);
    if (sent) {
      appendFileSync(join(folder, 'story.jsonl'), `${JSON.stringify({ who: '1', sent, played: one.played / 1000 })}\n`);
      await two.opens(`${sent}${oar}`);
    }
  }
  for (const p of phones) {
    const file = join(p.own, 'do.json');
    if (p.busy || !p.page || !existsSync(file)) continue;
    try {
      p.deed = JSON.parse(readFileSync(file, 'utf8'));
      rmSync(file);
      p.busy = true;
      if (p.deed.tomorrow) {
        await tomorrow([p]);
        continue;
      }
      if (p.deed.next && p.walk && p.walk.n < 1) await p.sets(p.walk.n + 1);
      p.takes(p.deed);
    } catch (e) {
      await p.answers(e.message.slice(0, 200));
    }
  }
  const here = phones.filter((p) => p.page && !p.left);
  if (alone && phones.every((p) => p.left)) break;
  if (alone) {
    for (const p of here) if (p.busy && !p.goes) p.goes = (async () => {
      let trouble = '';
      while (p.owes > 0) await p.step().catch((e) => ((p.owes = 0), (trouble = e.message.slice(0, 200))));
      await p.answers(trouble);
      p.goes = null;
    })().catch((e) => console.log(p.name, e.message));
    await wait(40);
    continue;
  }
  if (here.length && here.every((p) => p.busy)) {
    const wrong = await Promise.all(here.map((p) => p.step().then(() => '', (e) => ((p.owes = 0), e.message.slice(0, 200)))));
    for (const [i, p] of here.entries()) if (p.owes <= 0) await p.answers(wrong[i]);
  } else await wait(40);
  for (const p of phones) if (existsSync(join(p.own, 'left'))) p.left = true;
}
if (args.includes('--minds')) writeFileSync(join(resolve(args[args.indexOf('--minds') + 1]), 'over'), '');
await browser.close();
site.close();
road.close();
await own.room.closes();
await own.worlds.ends();
await heard.ends();
process.exit(0);
