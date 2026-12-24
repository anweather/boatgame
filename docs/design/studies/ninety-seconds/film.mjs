// Films the shots of shots.json out of the made pages, a picture at a time by the page's own clock, each to <frames>/<shot>/<n>.jpg; what is there already is not taken again. Usage: node film.mjs <folder with peak, wing, hollow, hollow-way-in, deep> <frames> [--only name,name] [--stills 3 (so many of each, not the film)] [--shots other.json] [--half (every second picture)] [--workers 4] [--size 1280x720].
import { createServer } from 'node:http';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n, or) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : or);
const only = taken('only')?.split(','), list = resolve(taken('shots', join(here, 'shots.json'))), stills = Number(taken('stills', 0)), half = flag('half'), workers = Number(taken('workers', 4)), [wide, high] = taken('size', '1280x720').split('x').map(Number), [pages, frames] = args.map((a) => resolve(a));
const told = JSON.parse(readFileSync(list, 'utf8')), Rate = told.rate, kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg', '.webp': 'image/webp' };

function served(folder) {
  return new Promise((done) => {
    const s = createServer((q, r) => {
      const file = join(folder, decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html'));
      if (!existsSync(file)) return void r.writeHead(404).end();
      r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }).end(readFileSync(file));
    }).listen(0, '127.0.0.1', () => done({ at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() }));
  });
}

function ownClock() {
  const real = performance.now.bind(performance), raf = window.requestAnimationFrame.bind(window), day = Date.now(), waits = [], later = window.setTimeout.bind(window), alarms = [];
  let own = null;
  performance.now = () => own ?? real();
  Date.now = () => (own === null ? day + real() : 1766595600000 + (window.begun ?? 0) * 1000 + own);
  window.setTimeout = (f, ms = 0, ...a) => (own === null ? later(f, ms, ...a) : (alarms.push([own + ms, f, a]), -alarms.length));
  window.requestAnimationFrame = (f) => (own === null ? raf(f) : waits.push(f));
  window.really = (ms) => new Promise((r) => later(r, ms));
  window.turns = (ms) => {
    own += ms;
    for (const o of alarms) if (o[1] && o[0] <= own) {
      const f = o[1];
      o[1] = null;
      f(...o[2]);
    }
    for (const f of waits.splice(0)) f(own);
  };
  window.holds = () => new Promise((r) => raf(() => ((own = 50000), r())));
}

function eyes() {
  window.keepsPicture = true;
  window.soft = (t) => (t <= 0 ? 0 : t >= 1 ? 1 : t * t * (3 - 2 * t));
  window.keyed = (keys, name, t) => {
    const with_ = keys.filter((k) => k[name] !== undefined);
    if (!with_.length) return undefined;
    const next = with_.findIndex((k) => k.s >= t);
    if (next === 0 || with_.length === 1) return with_[0][name];
    if (next < 0) return with_.at(-1)[name];
    const a = with_[next - 1], b = with_[next], k = (t - a.s) / (b.s - a.s), u = b.even ? k : 0.35 * k + 0.65 * window.soft(k), mix = (x, y) => (Array.isArray(x) ? x.map((v, i) => mix(v, y[i])) : typeof x === 'number' ? x + (y - x) * u : x);
    return mix(a[name], b[name]);
  };
  window.heads = (shot, t, puts = (p) => p) => {
    const eye = [...puts(window.keyed(shot.keys, 'eye', t))], at = puts(window.keyed(shot.keys, 'at', t)), to = at.map((v, i) => v - eye[i]), sway = shot.sway ?? 1, walks = shot.walks ?? 0;
    const yaw = Math.atan2(to[0], to[2]) + sway * 0.006 * (Math.sin(t * 0.83 + 1) + 0.6 * Math.sin(t * 1.71)), pitch = Math.atan2(to[1], Math.hypot(to[0], to[2])) + sway * 0.004 * (Math.sin(t * 0.67) + 0.5 * Math.sin(t * 1.37 + 2)) + walks * 0.0022 * Math.sin(t * 11);
    eye[1] += sway * 0.006 * Math.sin(t * 1.5) + walks * 0.02 * Math.sin(t * 11);
    return { eye, way: [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)], yaw, pitch, fov: window.keyed(shot.keys, 'fov', t) ?? shot.fov };
  };
  window.pictured = (canvas) => canvas.toDataURL('image/jpeg', 0.95);
}

const Pages = {
  peak: {
    folder: 'peak', hash: '#peak-hanging', own: true,
    ready: () => window.walk?.state.walking && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late) && (!window.walk.drawn.town.facts.paint || window.walk.drawn.paint),
    begins: async (shot) => {
      window.begun = shot.clock ?? 0;
      const { hourIn } = await import('./evening.js'), w = window.walk, town = w.drawn.town, t = shot.late === undefined ? shot.hour : hourIn(town.facts.sets, shot.late);
      window.draws ??= w.drawn.frame.bind(w.drawn);
      window.shows = false;
      w.drawn.frame = (o) => (window.shows ? window.draws(o) : null);
      window.poses = (s) => {
        const late = window.keyed(shot.keys, 'late', s) ?? shot.late;
        w.state.heldAt = late;
        const hour = late === undefined ? (window.keyed(shot.keys, 'hour', s) ?? shot.hour) : hourIn(town.facts.sets, late);
        Object.assign(w.state, { held: { ...window.heads(shot, s), down: window.keyed(shot.keys, 'down', s) ?? 0 }, t: hour, want: hour, share: 1 });
      };
      window.poses(0);
      if (!window.held) await window.holds();
      window.held = true;
      const now = t > 0.7 ? 'dusk' : 'noon';
      if (w.life) Object.assign(w.life, { now, settled: now, all: [...w.life.by[now]] });
      for (let i = 0; i < 400; i++) {
        window.turns(1000 / 24);
        await window.really(4);
        if (i > 30 && !w.state.left && !w.drawn.opening) break;
      }
      window.shows = true;
      for (let i = 0; i < 3; i++, await window.really(300)) window.turns(1);
      window.shows = false;
    },
    turns: ([shot, s, dt, shows]) => {
      window.shows = shows;
      window.poses(s);
      window.turns(dt * 1000);
      return shows ? window.pictured(document.getElementById('view') ?? document.querySelector('canvas')) : null;
    },
  },
  wing: {
    folder: 'wing', hash: '#peak-hanging', own: true,
    ready: () => window.walk?.state.walking && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late) && (!window.walk.drawn.town.facts.paint || window.walk.drawn.paint),
    begins: async (shot) => {
      const w = window.walk, g = w.wing, { ClothWing$, Vector3$ } = await import('./rules.js'), { steers, Raft } = await import('./wing.js');
      localStorage.setItem('who', String(shot.who ?? 3));
      w.state.who = shot.who ?? 3;
      window.draws ??= w.drawn.frame.bind(w.drawn);
      window.shows = false;
      w.drawn.frame = (o) => (window.shows ? window.draws(o) : null);
      for (let i = 0; i < 400 && w.state.left; i++) await window.really(30);
      if (!window.held) await window.holds();
      window.held = true;
      Object.assign(w.state, { t: shot.hour ?? 0.4, want: shot.hour ?? 0.4, points: 0 });
      g.lonely = !!shot.lonely;
      g.begins();
      const mind = {}, rad = Math.PI / 180;
      g.flownBy = shot.bars ? (o, dt) => shot.bars : (o, dt) => steers(o, [Raft[0] + 14, Raft[1] - 20], g.air, dt, mind);
      if (shot.aloft) {
        const a = shot.aloft;
        g.w = ClothWing$.make(Vector3$.make_Single_Single_Single(a.at[0], a.at[1] - 1400, a.at[2]), a.heading * rad);
        Object.assign(g.w, { stage: 1, fast: 11, climb: -0.21, bank: (a.bank ?? 0) * rad });
        Object.assign(g, { wet: a.wet ?? 0, off: g.clock - 10 });
        if (a.second) {
          const c = Math.cos(a.heading * rad), n = Math.sin(a.heading * rad), [side, over, ahead] = a.second;
          g.second = ClothWing$.make(Vector3$.make_Single_Single_Single(a.at[0] + n * ahead + c * side, a.at[1] - 1400 + over, a.at[2] + c * ahead - n * side), a.heading * rad + 0.1);
          Object.assign(g.second, { stage: 1, fast: 11, climb: -0.21, bank: -0.12 });
        }
      }
      if (shot.raft) {
        const [away, yaw] = shot.raft, at = g.raft.at;
        g.w.stage = 3;
        g.w.end = 2;
        g.swum = { at: [at[0] - Math.sin(yaw * rad) * away, at[1] - Math.cos(yaw * rad) * away], s: 20, wing: { at: [at[0] - 22, at[1] - 9], heading: 0.4 }, aboard: 0 };
      }
      window.poses = (s) => {
        const heading = g.swum ? 0 : g.w.heading, aside = (window.keyed(shot.keys, 'aside', s) ?? 0) * rad, up = (window.keyed(shot.keys, 'up', s) ?? 0) * rad;
        w.state.evening?.turned(shot.hour ?? 0.4, Date.now() / 1000);
        Object.assign(w.state, { yaw: heading + aside + 0.006 * Math.sin(s * 0.83), pitch: up + 0.005 * Math.sin(s * 0.67), share: 1 });
        const runs = window.keyed(shot.keys, 'runs', s);
        if (runs) w.state.keys.add('KeyW');
        else w.state.keys.delete('KeyW');
      };
      for (let i = 0; i < (shot.before ?? 1) * 24; i++) {
        window.poses(0);
        window.turns(1000 / 24);
        if (i % 6 === 0) await window.really(1);
      }
      const sky = g.great?.heaven;
      if (sky) {
        for (let i = 0; i < 900 && !sky.ready; i++) await window.really(100);
        sky.clouds.forced = 1;
        window.shows = true;
        for (let i = 0, more = 26; (sky.clouds.come < 1 || more-- > 0) && i < 120; i++, await window.really(1)) window.turns(0.5);
        g.great.within = g.great.met;
      }
      window.shows = true;
      for (let i = 0; i < 10; i++, await window.really(60)) window.turns(1);
      window.shows = false;
    },
    turns: ([shot, s, dt, shows]) => {
      window.shows = shows;
      window.poses(s);
      window.turns(dt * 1000);
      return shows ? window.pictured(document.getElementById('view') ?? document.querySelector('canvas')) : null;
    },
  },
  hollow: {
    folder: 'hollow', hash: '#still',
    ready: () => !!window.hollow,
    begins: async (shot) => {
      const { hall, state } = window.hollow, { frame } = await import('./main.js');
      window.draws ??= hall.draw.bind(hall);
      hall.draw = (...a) => (window.shows ? window.draws(...a) : null);
      window.films = (s, dt, first) => {
        const h = window.heads(shot, s);
        Object.assign(state, { yaw: h.yaw, held: { eye: h.eye, way: h.way, fov: h.fov ?? 66, lamp: shot.lamp }, hour: window.keyed(shot.keys, 'hour', s) ?? shot.hour, scale: 1, share: 1 });
        frame(dt, first);
      };
      state.clock = shot.clock ?? 40;
      window.shows = true;
      window.films(0, 0.0001, true);
      window.films(0, 0.0001, true);
    },
    turns: ([shot, s, dt, shows]) => {
      window.shows = shows;
      window.films(s, dt, false);
      return shows ? window.pictured(window.hollow.hall.gl.canvas) : null;
    },
  },
  way: {
    folder: 'hollow-way-in', hash: '',
    ready: () => window.hollow?.ready,
    begins: async (shot) => {
      const h = window.hollow, { state, body, v3 } = h, rad = Math.PI / 180;
      state.stopped = true;
      document.getElementById('first')?.remove();
      if (shot.town) for (let i = 0; i < 900 && !h.town; i++) await new Promise((r) => setTimeout(r, 100));
      h.sized();
      Object.assign(state, { torch: shot.torch ?? 600, pitch: 0, eyeY: undefined, exposure: shot.exposure ?? (shot.torch === 0 ? 1.2 : 3), clock: shot.clock ?? 10, shaft: shot.shaft ?? state.shaft });
      if (shot.from) {
        body.at = v3(shot.from);
        Object.assign(state, { walking: true, pose: null, yaw: shot.yaw * rad });
        const w = h.walker();
        w.yaw = state.yaw;
        for (const leg of shot.through) Array.isArray(leg) ? w.To(...leg) : w.Through(leg, false);
        state.film = w;
        state.nod = (t) => 0.07 * Math.sin(t * 0.5) * Math.sin(t * 0.21) + (shot.nod ?? -0.04);
        for (let i = 0; i < 30 * (shot.skip ?? 0); i++) h.step(1 / 30);
      }
      window.films = (s, dt, shows) => {
        if (shot.keys?.[0].eye) {
          const e = window.heads(shot, s);
          Object.assign(body, { at: v3([e.eye[0], e.eye[1] - 1.6, e.eye[2]]), high: shot.high ?? 1.72, turned: shot.turned ?? 0 });
          Object.assign(state, { pose: { eye: e.eye, yaw: e.yaw, pitch: e.pitch, torch: shot.torch !== 0 }, clock: state.clock + dt });
        } else if (shot.eased) eases(dt);
        else h.step(dt);
        if (shows) h.frame(dt);
      };
      const walked = [], Ahead = 14, at = () => {
        const [x, , z] = h.arr(body.at);
        return [x, body.Eye, z, state.yaw, state.pitch];
      };
      const eases = (dt) => {
        while (walked.length < Ahead * 2 + 1) {
          h.step(1 / 24);
          walked.push(at());
        }
        const weighs = walked.map((_, i) => Math.exp(-(((i - Ahead) / 6) ** 2))), all = weighs.reduce((x, y) => x + y), [x, y, z, yaw, pitch] = walked[0].map((_, k) => walked.reduce((sum, w, i) => sum + w[k] * weighs[i], 0) / all);
        state.pose = { eye: [x, y, z], yaw, pitch, torch: true };
        if (dt > 0.01) walked.shift();
      };
      for (let i = 0; i < 3; i++) window.films(0, 1e-4, true);
    },
    turns: ([shot, s, dt, shows]) => {
      window.films(s, dt, shows);
      return shows ? window.pictured(document.getElementById('view')) : null;
    },
  },
  deep: {
    folder: 'deep', hash: '',
    ready: () => window.deep?.state.frames > 0 && (window.deep.state.stopped = true),
    begins: async (shot) => {
      const { deep, drawn, lives, ride, burns } = window.deep, f = deep.facts;
      const put = (p) => {
        if (Array.isArray(p)) return p;
        if (p.wall) return [p.wall[0], p.wall[1], p.wall[2] + f.edge[Math.round(p.wall[0] - f.solid.lo[0])]];
        if (p.ride) return deep.solid.diving.at.map((c, i) => c + p.ride[i]);
        if (p.bell !== undefined) return f.bells[p.bell].at.map((c, i) => c + p.at[i]);
        const h = f.homes[p.home], a = (h.yaw * Math.PI) / 180, [x, y, z] = p.at;
        return [h.at[0] + x * Math.cos(a) + z * Math.sin(a), h.at[1] + y, h.at[2] + z * Math.cos(a) - x * Math.sin(a)];
      };
      const keys = shot.keys.map((k) => (k.eye?.ride || !k.eye ? k : { ...k, eye: put(k.eye), at: put(k.at) })), fixed = { ...shot, keys };
      window.films = (s, dt, shows) => {
        ride.t = (shot.ride ?? 60) + s;
        ride.goes(0);
        const now = { ...fixed, keys: keys.map((k) => (k.eye?.ride ? { ...k, eye: put(k.eye), at: put(k.at) } : k)) }, e = window.heads(now, s), h = window.keyed(keys, 'hour', s) ?? shot.hour ?? 0, t = (shot.time ?? 12) + s, people = lives.people(t, dt, e.eye, 60, h, e.way, true);
        if (!shows) return;
        if (drawn.at !== h) drawn.hour(h);
        drawn.share = 1;
        drawn.frame({ eye: e.eye, way: e.way, fov: e.fov ?? 74, time: t, dt, souls: people, fish: lives.fish(t), feed: burns(h), tied: lives.ties?.(h, e.eye) ?? null, foam: (data, eye) => lives.foam(data, eye, t, deep.solid.diving, ride.t), drift: (...a) => lives.drift(...a), held: true, clear: ride.milky });
      };
      for (let i = 0; i < 3; i++) window.films(0, i ? 0 : 3, true);
    },
    turns: ([shot, s, dt, shows]) => {
      window.films(s, dt, shows);
      return shows ? window.pictured(window.deep.drawn.canvas) : null;
    },
  },
};

Pages.crown = { ...Pages.peak, folder: 'peak-crown', hash: '#peak-crown' };
Pages.great = { ...Pages.wing, hash: '#peak-hanging&great' };

const jobs = told.shots.filter((s) => !only || only.includes(s.name)).map((shot) => {
  const count = Math.round(shot.seconds * Rate), folder = join(frames, shot.name), wants = stills ? Array.from({ length: stills }, (_, i) => Math.round((i / Math.max(1, stills - 1)) * (count - 1))) : Array.from({ length: count }, (_, i) => i).filter((i) => !half || i % 2 === 0);
  mkdirSync(folder, { recursive: true });
  return { shot, count, folder, wants: new Set(wants.filter((i) => !existsSync(join(folder, `${String(i).padStart(4, '0')}.jpg`)))) };
}).filter((j) => j.wants.size).sort((a, b) => Number(!!b.shot.town) - Number(!!a.shot.town));

async function works() {
  const { chromium } = createRequire(import.meta.url)('playwright');
  while (jobs.length) {
    const { shot, count, folder, wants } = jobs.shift(), kind = Pages[shot.page], site = await served(join(pages, kind.folder)), browser = await chromium.launch({ handleSIGTERM: false, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
    try {
      const page = await browser.newPage({ viewport: { width: wide, height: high } }), said = [];
      page.on('pageerror', (e) => said.push(e.message));
      if (kind.own) await page.addInitScript(ownClock);
      if (shot.page === 'way' && !shot.town) await page.addInitScript('window.alone = true');
      await page.addInitScript(eyes);
      const began = Date.now();
      await page.goto(`${site.at}${kind.hash}`);
      await page.waitForFunction(kind.ready, null, { timeout: 180000 });
      await page.evaluate(kind.begins, shot);
      const from = Date.now(), last = Math.max(...wants);
      for (let i = 0; i <= last; i++) {
        const shows = wants.has(i), picture = await page.evaluate(kind.turns, [shot, i / Rate, 1 / Rate, shows]);
        if (shows) writeFileSync(join(folder, `${String(i).padStart(4, '0')}.jpg`), Buffer.from(picture.split(',')[1], 'base64'));
      }
      console.log(`${shot.name}: ${wants.size} of ${count}, opened in ${((from - began) / 1000).toFixed(0)} s, ${((Date.now() - from) / wants.size / 1000).toFixed(2)} s each${said.length ? ` ${said.join(' | ').slice(0, 600)}` : ''}`);
    } catch (e) {
      console.log(`${shot.name}: FAILED ${e.message.slice(0, 900)}`);
      process.exitCode = 1;
    }
    await browser.close();
    site.close();
  }
}

await Promise.all(Array.from({ length: Math.min(workers, jobs.length) }, works));
