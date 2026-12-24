// Plays hold the rope on the made page by orders in words, with the page's time stood still between them, so that a picture is of the moment it says and a slow machine plays as a quick one does: `look a,b` turns degrees right and up, `left`, `right`, `both` close hands, `open`, `open left`, `open right` open them, `haul 3` hand over hand, `back`, `ahead`, `aside -1` hold a key till `stop`, `sit`, `goes x,z` sets one down beside the beam, `wait 2.5` seconds, `until Hangs 20` a stage at most so long, `tend Leans 90` the same while giving her slack when she asks, `tends` (`2: tends`) has one hold the rope well by oneself from then on, `shot name`. Usage: node tools/walk-page/rope.mjs play <folder> "<orders; ...>" [--out made page] [--size 960x540] [--film (a picture each tenth of a second, an mp4)] [--friend (a second page, stepped with the first; an order for it begins with `2:`)], or rope.mjs serve <port> <folder>, (--friend: whoever is asked is the second page, and the first holds the rope well by itself), then curl --data "<orders>" http://127.0.0.1:<port>/ (a picture after each).
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Step = 1000 / 30;

function stills() {
  const now = performance.now.bind(performance), day = Date.now, v = (window.stills = { by: 0, held: false, skips: false, queue: [], frames: 0 }), began = now(), today = day();
  let real = began;
  const told = () => (v.held ? began + v.by : now() + v.ahead);
  v.ahead = 0;
  performance.now = told;
  Date.now = () => today + told() - began;
  window.requestAnimationFrame = (f) => v.queue.push(f);
  v.step = (ms) => {
    if (v.held) v.by += ms;
    const all = v.queue.splice(0);
    for (const f of all) f(told());
    v.frames++;
  };
  setInterval(() => {
    if (!v.held && now() - real > 15) {
      real = now();
      v.step(0);
    }
  }, 16);
  v.holds = () => {
    v.by = now() - began;
    v.held = true;
  };
}

export async function begun({ out = join(here, 'out'), size = [960, 540], key = 'peak-hanging', friends = 0, phone = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(out), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone }), said = [], pages = [];
  await context.addInitScript(stills);
  if (friends) await context.addInitScript(`window.standin={};\n${readFileSync(join(here, 'standin/room.js'), 'utf8')}`);
  await context.route('**/places.json', async (route) => {
    const r = await route.fetch(), j = await r.json();
    for (const p of j.places) p.starts = 'rope';
    await route.fulfill({ json: j });
  });
  for (let i = 0; i <= friends; i++) {
    const page = await context.newPage();
    pages.push(page);
    page.on('console', (m) => m.type() === 'error' && said.push(`${i}: ${m.text()}`));
    page.on('pageerror', (e) => said.push(`${i}: ${e.stack ?? e.message}`));
    await page.addInitScript((who) => localStorage.setItem('who', String(who)), i + 1);
    await page.goto(`${site.at}#${key}`);
    await page.waitForFunction(() => window.walk?.state.walking && window.walk.tied && !window.walk.drawn.town.shapes.some((s) => s.late) && window.walk.drawn.paint && !window.walk.state.left, null, { timeout: 120000, polling: 250 }).catch((e) => said.push(`${i}: ${e.message}`));
    await page.evaluate(() => {
      const w = window.walk, v = window.stills;
      v.holds();
      w.state.share = 1;
      Object.defineProperty(w.state, 'share', { get: () => 1, set() {} });
      const { drawn } = w, frame = drawn.frame, kept = {};
      const draws = function (o) {
        if (v.skips) {
          const talk = window.townTalk?.now;
          talk?.words.draw({ ...o, shared: o.shared ?? o.clock }, talk.real);
          return kept.h;
        }
        return (kept.h = frame.call(drawn, o));
      };
      drawn.frame = draws;
    });
  }
  return { pages, said, close: async () => (await browser.close(), site.close()) };
}

export class Player {
  constructor(page, folder) {
    Object.assign(this, { page, folder, film: null, mates: [], felt: [] });
  }

  async steps(seconds, stage = null) {
    const n = Math.max(1, Math.round((seconds * 1000) / Step)), part = this.film ? 3 : this.mates.length ? 4 : 15;
    for (let i = 0; i < n; i += part) {
      const done = await this.page.evaluate(([many, step, stage, films]) => {
        const v = window.stills, w = window.walk, t = w.tied;
        for (let k = 0; k < many; k++) {
          v.skips = !(films && k === many - 1);
          v.step(step);
          if (stage !== null && t.round.stage === stage) return true;
        }
        v.skips = false;
        return false;
      }, [Math.min(part, n - i), Step, stage, !!this.film]);
      for (const m of this.mates) {
        await m.page.evaluate(([many, step]) => {
          window.stills.skips = true;
          for (let k = 0; k < many; k++) window.stills.step(step);
          window.stills.skips = false;
        }, [Math.min(part, n - i), Step]);
        await new Promise((r) => setTimeout(r, 12));
        if (m.tending) await m.tends();
      }
      if (this.film) await this.page.screenshot({ path: join(this.film.folder, `${String(this.film.n++).padStart(5, '0')}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
      const news = await this.hears(Math.min(part, n - i) * Step / 1000);
      if (done) return true;
      if (news && this.serves) {
        this.stopped = true;
        return false;
      }
    }
    return false;
  }

  async tends() {
    const { slack, tugs, drop, stage, near } = await this.page.evaluate(() => {
      const t = window.walk.tied, r = t.round;
      return { slack: r.Slack, tugs: r.tugs, drop: r.drop, stage: r.stage, near: t.near };
    });
    if (!near) return;
    if (stage === 3 && drop <= 0 && slack < 0.3 && (tugs > (this.tugs ?? 0) || slack < 0.05)) this.gives = true;
    if (slack > 1.1 || stage !== 3) this.gives = false;
    const answers = stage === 3 && tugs > (this.tugs ?? tugs) && !this.gives;
    this.tugs = tugs;
    if (answers) {
      await this.key('KeyQ', false);
      this.answers = true;
      return;
    }
    await this.key('KeyQ', stage < 11);
    await this.key('KeyE', stage < 11 && !this.gives);
    await this.key('KeyS', stage === 4 || stage === 5 || stage === 6);
  }

  async hears(dt) {
    const f = await this.facts(), was = this.last ?? f, tell = (what, on, each = 4) => {
      this.told ??= {};
      this.told[what] = (this.told[what] ?? 99) + dt;
      if (on && this.told[what] > each) {
        this.told[what] = 0;
        this.felt.push(what);
      }
    };
    if (f.tugs > was.tugs) this.felt.push(...Array.from({ length: Math.min(3, f.tugs - was.tugs) }, () => 'a tug on the rope'));
    if (f.creaks > was.creaks) this.felt.push('wood creaks, long and rising, out over the drop');
    tell('the rope hums, tight', f.pull > 90);
    tell('the rope runs hissing through your hands; they burn', f.runs > 0.15 && f.holding, 1.5);
    tell('your feet slide on the boards', f.slides > 0.05, 1.5);
    tell('wind, some way off, from the right', f.comes > 0.4 && f.gust < 0.1, 12);
    tell('a gust tears at you', f.gust > 0.5, 6);
    if (f.hung >= 1 && was.hung < 1) this.felt.push('wood drops into wood: a knock, then water, close by');
    if (f.stage !== was.stage && f.stage === 2) this.felt.push('she says: "One, wait. Two, more."');
    if (f.stage !== was.stage && f.stage === 18) this.felt.push('she says: "Tomorrow."');
    if (f.water > 12 && was.water <= 12) this.felt.push('children shout, running; water runs along beside them');
    this.last = f;
    return f.creaks > was.creaks;
  }

  async shot(name) {
    await this.page.evaluate((step) => {
      window.stills.skips = false;
      for (let i = 0; i < 2; i++) window.stills.step(step * 0.2);
    }, Step);
    const path = join(this.folder, `${name}.jpg`);
    await this.page.screenshot({ path, type: 'jpeg', quality: 90, timeout: 60000 });
    return path;
  }

  async key(code, down) {
    await this.page.evaluate(([code, type]) => dispatchEvent(new KeyboardEvent(type, { code })), [code, down ? 'keydown' : 'keyup']);
  }

  async does(order) {
    const other = /^\s*2:\s*(.*)$/s.exec(order);
    if (other) return this.mates[0].does(other[1]);
    const [word, ...rest] = order.trim().split(/\s+/), n = Number(rest[0]);
    if (!word) return;
    if (word === 'wait') return void (await this.steps(n));
    if (word === 'tend') {
      const stage = await this.page.evaluate(async (name) => (await import('./tied.js')).Stage[name], rest[0]);
      for (let left = Number(rest[1] ?? 60) * 5; left > 0; left--) {
        const { stage: now, slack, word: asked, tugs } = await this.page.evaluate(() => (({ stage, Slack, word, tugs }) => ({ stage, slack: Slack, word, tugs }))(window.walk.tied.round));
        if (now === stage) return;
        if (asked === 2 && tugs >= (this.tugs ?? 0) + 2 && slack < 0.3) this.gives = true;
        if (this.gives || asked === 1) this.tugs = tugs;
        if (slack > 1) this.gives = false;
        await this.key('KeyE', !this.gives);
        if (await this.steps(0.2, stage)) break;
      }
      return void (await this.key('KeyE', true));
    }
    if (word === 'tends') return void (this.tending = true);
    if (word === 'shot') return void (await this.shot(rest[0]));
    if (word === 'until') {
      const stage = await this.page.evaluate(async (name) => (await import('./tied.js')).Stage[name], rest[0]);
      return this.steps(Number(rest[1] ?? 60), stage);
    }
    if (word === 'look') {
      const [a, b] = rest.join('').split(',').map(Number), parts = this.film ? Math.max(4, Math.round((Math.abs(a) + Math.abs(b || 0)) / 6)) : 1, eased = (t) => t * t * (3 - 2 * t);
      for (let i = 0; i < parts; i++) {
        const share = eased((i + 1) / parts) - eased(i / parts);
        await this.page.evaluate(([a, b]) => {
          const s = window.walk.state;
          s.yaw += (a * Math.PI) / 180;
          s.pitch = Math.max(-1.4, Math.min(1.4, s.pitch + (b * Math.PI) / 180));
        }, [a * share, (b || 0) * share]);
        if (this.film) await this.steps(0.1);
      }
      return;
    }
    if (word === 'both') return void (await this.key('KeyQ', true), await this.key('KeyE', true));
    if (word === 'left' || word === 'right') return void (await this.key(word === 'left' ? 'KeyQ' : 'KeyE', true));
    if (word === 'open') {
      if (rest[0] !== 'right') await this.key('KeyQ', false);
      if (rest[0] !== 'left') await this.key('KeyE', false);
      return;
    }
    if (word === 'haul') {
      for (let i = 0; i < (n || 1); i++) {
        await this.key(i % 2 ? 'KeyQ' : 'KeyE', false);
        await this.steps(0.18);
        await this.key(i % 2 ? 'KeyQ' : 'KeyE', true);
        await this.steps(0.3);
      }
      return;
    }
    if (word === 'goes') return void (await this.page.evaluate((r) => {
      const w = window.walk, e = w.tied.said.edge;
      w.body.at = [e[0] + r[0], e[1], e[2] + r[1]];
      w.state.high = e[1];
    }, rest.join('').split(',').map(Number)));
    if (word === 'sit') return void (await this.key('KeyC', true), await this.key('KeyC', false), await this.steps(0.1));
    const keys = { back: 'KeyS', ahead: 'KeyW', aside: n < 0 ? 'KeyA' : 'KeyD' };
    if (keys[word]) {
      await this.key(keys[word], true);
      const long = word === 'aside' ? Math.abs(n) : n;
      if (!long) return;
      await this.steps(long);
      return void (await this.key(keys[word], false));
    }
    if (word === 'stop') for (const c of ['KeyS', 'KeyW', 'KeyA', 'KeyD']) await this.key(c, false);
    else throw new Error(`no such order: ${order}`);
  }

  async plays(orders) {
    this.stopped = false;
    for (const o of orders.split(';')) if (!this.stopped) await this.does(o);
  }

  facts() {
    return this.page.evaluate(() => {
      const t = window.walk.tied, r = t.round, n = (v) => Math.round(v * 100) / 100;
      return { stage: r.stage, since: n(r.since), now: n(r.now), out: n(r.outBy), drop: n(r.drop), slack: n(r.Slack), load: n(r.load), pull: n(t.pull ?? 0), wound: n(r.wound), tugs: r.tugs, creaks: r.creaks, runs: n(t.runs ?? 0), slides: n(t.slides ?? 0), comes: n(r.gust.At(-22)), back: n(window.walk.body.at[2] - t.said.edge[2]), aside: n(window.walk.body.at[0] - t.said.edge[0]), hung: n(r.hung), water: n(r.water), gust: n(r.gust.Here), heat: n(t.heat ?? 0), holding: !!t.holds, holders: r.holders.length, outer: r.outer, keeps: t.keeps };
    });
  }
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), film = args.includes('--film') && !!args.splice(args.indexOf('--film'), 1), friend = args.includes('--friend') && !!args.splice(args.indexOf('--friend'), 1), size = (taken('size') ?? '960x540').split('x').map(Number), out = resolve(taken('out') ?? join(here, 'out')), [what, a, b] = args;
  if (what === 'play') {
    mkdirSync(a, { recursive: true });
    const g = await begun({ out, size, friends: friend ? 1 : 0 }), p = new Player(g.pages[0], a);
    if (friend) {
      p.mates = [new Player(g.pages[1], a)];
      p.mates[0].mates = [p];
    }
    if (film) {
      p.film = { folder: join(a, 'film'), n: 0 };
      rmSync(p.film.folder, { recursive: true, force: true });
      mkdirSync(p.film.folder, { recursive: true });
    }
    await p.plays(b);
    console.log(JSON.stringify(await p.facts()));
    for (const m of p.mates) console.log(JSON.stringify(await m.facts()));
    if (film) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', join(p.film.folder, '%05d.jpg'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '27', '-movflags', '+faststart', join(a, 'film.mp4')]);
    if (g.said.length) console.log(g.said.join('\n').slice(0, 3000));
    return g.close();
  }
  mkdirSync(b, { recursive: true });
  const g = await begun({ out, size, friends: friend ? 1 : 0 }), p = Object.assign(new Player(g.pages.at(-1), b), { serves: true });
  if (friend) {
    const holds = Object.assign(new Player(g.pages[0], b), { tending: true, mates: [] });
    p.mates = [holds];
    await holds.does('goes 0.7,1.9');
    await p.does('goes -1.1,1.2');
    await p.does('look -62,-4');
  }
  let n = 0;
  createServer((q, r) => {
    let text = '';
    q.on('data', (d) => (text += d)).on('end', async () => {
      try {
        await p.plays(text);
        const path = await p.shot(String(++n).padStart(3, '0'));
        writeFileSync(join(b, 'facts.log'), `${n} ${text} ${JSON.stringify(await p.facts())}\n`, { flag: 'a' });
        r.end(`picture: ${path}\nheard and felt: ${p.felt.splice(0).join('; ') || 'nothing new'}\n`);
      } catch (e) {
        r.writeHead(400).end(`${e.message}\n`);
      }
    });
  }).listen(Number(a), '127.0.0.1', () => console.log(`rope: ${a}`));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
