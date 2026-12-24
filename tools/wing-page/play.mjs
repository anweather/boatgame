// The page of the wing played one picture at a time, for somebody who has never flown it: `serve <port> <folder>` holds the page with its own clock stopped; `<port> <keys> <seconds>` holds those keys (w, a, s, d, f, space, joined by +, or none; look:<degrees right>,<degrees up> turns the head first) for so long, then says where the picture is and nothing else. `<port> told` is for the maker: where the flyer truly was, a line each two seconds.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [first, second, third] = process.argv.slice(2);

export function ownClock() {
  const real = performance.now.bind(performance), raf = window.requestAnimationFrame.bind(window), day = Date.now(), waits = [], later = window.setTimeout.bind(window), stops = window.clearTimeout.bind(window), alarms = [];
  let own = null;
  performance.now = () => own ?? real();
  Date.now = () => (own === null ? day + real() : 1766595600000 + own);
  window.setTimeout = (f, ms = 0, ...a) => (own === null ? later(f, ms, ...a) : (alarms.push([own + ms, f, a]), -alarms.length));
  window.clearTimeout = (n) => (n < 0 ? (alarms[-n - 1][1] = null) : stops(n));
  window.requestAnimationFrame = (f) => (own === null ? raf(f) : waits.push(f));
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

const mine = process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (mine && first === 'serve') {
  const folder = resolve(third), { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: 960, height: 540 } });
  mkdirSync(folder, { recursive: true });
  await page.addInitScript(ownClock);
  await page.goto(`${site.at}#peak-hanging`);
  await page.waitForFunction(() => window.walk?.state.walking && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late), null, { timeout: 90000 });
  await page.addStyleTag({ content: '#bar,#birds,#house{display:none!important}' });
  await page.evaluate(async () => {
    const w = window.walk, draw = w.drawn.frame.bind(w.drawn);
    for (let i = 0; i < 400 && w.state.left; i++) await new Promise((r) => setTimeout(r, 30));
    await window.holds();
    window.shows = true;
    window.log = [];
    w.drawn.frame = (o) => (window.shows ? draw(o) : null);
    w.wing.begins();
  });
  let n = 0;
  createServer(async (q, r) => {
    const u = new URL(q.url, 'http://x');
    if (u.pathname === '/told') return void r.end(await page.evaluate(() => window.log.join('\n')));
    const keys = (u.searchParams.get('keys') ?? 'none').split('+'), seconds = Math.max(0, Math.min(20, Number(u.searchParams.get('seconds')) || 0));
    await page.evaluate(([keys, seconds]) => {
      const w = window.walk, g = w.wing, codes = { w: 'KeyW', a: 'KeyA', s: 'KeyS', d: 'KeyD', f: 'KeyF', space: 'Space' };
      for (const k of keys) if (k.startsWith('look:')) {
        const [x, y] = k.slice(5).split(',').map(Number);
        w.state.yaw += ((x || 0) * Math.PI) / 180;
        w.state.pitch = Math.max(-1.45, Math.min(1.45, w.state.pitch + ((y || 0) * Math.PI) / 180));
      }
      const held = keys.map((k) => codes[k]).filter(Boolean), says = (type) => held.forEach((code) => dispatchEvent(new KeyboardEvent(type, { code })));
      says('keydown');
      const steps = Math.max(1, Math.round(seconds * 30));
      for (let i = 0; i < steps; i++) {
        window.shows = i === steps - 1;
        if (i === steps - 1) says('keyup');
        window.turns(1000 / 30);
        window.t = (window.t ?? 0) + 1 / 30;
        if (Math.floor(window.t / 2) !== Math.floor((window.t - 1 / 30) / 2)) window.log.push([window.t.toFixed(0), `stage ${g.w.stage}`, `end ${g.w.end}`, `at ${g.w.at.x.toFixed(0)},${(g.w.at.y + 1400).toFixed(0)},${g.w.at.z.toFixed(0)}`, `fast ${g.w.fast.toFixed(1)}`, `sinks ${g.w.sinks.toFixed(1)}`, `bank ${((g.w.bank * 180) / Math.PI).toFixed(0)}`, `white ${(g.within ?? 0).toFixed(1)}`, held.join('+')].join(' '));
      }
    }, [keys, seconds]);
    const file = join(folder, `${String(n++).padStart(3, '0')}.jpg`);
    await page.screenshot({ path: file, type: 'jpeg', quality: 86 });
    r.end(`${file}\n`);
  }).listen(Number(second), '127.0.0.1', () => writeFileSync(join(folder, 'ready'), 'yes'));
} else if (mine) {
  const r = await fetch(second === 'told' ? `http://127.0.0.1:${first}/told` : `http://127.0.0.1:${first}/?keys=${encodeURIComponent(second ?? 'none')}&seconds=${third ?? 0}`);
  console.log(await r.text());
}
