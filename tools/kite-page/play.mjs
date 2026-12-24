// Plays the page of tomorrow's kite by hand on any machine, however slow its card: the page's clock stands still but for what is asked. A server that waits for lines on a pipe, so that somebody who sees only pictures can play: `node tools/kite-page/play.mjs <made folder> <folder for pictures> [--size 960x540]`, then one line at a time into <folder>/in (a named pipe); each answer is a line in <folder>/out.txt and a picture <n>.jpg. The lines: `walk W 1.5` (keys W A S D, seconds), `look 30 -10` (degrees right, up), `click`, `press KeyC`, `wait 4`, `sit 20` (sits down and lets so many seconds of one's own time go by, then stands up), `film <name> <seconds> <every>`, `end`.
import { execFileSync } from 'node:child_process';
import { appendFileSync, createReadStream, existsSync, mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { createInterface } from 'node:readline';
import { served } from '../walk-page/look.mjs';

export function clockwork() {
  const real = { now: performance.now.bind(performance), date: Date.now, raf: requestAnimationFrame.bind(window) }, v = (window.clockwork = { on: false, at: 0, calls: [], real });
  performance.now = () => (v.on ? v.at : real.now());
  Date.now = () => (v.on ? v.day + v.at - v.from : real.date());
  window.requestAnimationFrame = (f) => (v.on ? v.calls.push(f) : real.raf((t) => (v.on ? v.calls.push(f) : f(t))));
  v.takes = () => Object.assign(v, { at: real.now(), from: real.now(), day: real.date(), on: true });
  v.runs = async (seconds, draws) => {
    const n = Math.max(1, Math.round(seconds * 20));
    for (let i = 0; i < n; i++) {
      v.at += 1000 / 20;
      v.skips = i < n - draws;
      for (const f of v.calls.splice(0)) f(v.at);
      if (i % 20 === 0) await new Promise((r) => setTimeout(r, 0));
    }
    v.skips = false;
  };
  addEventListener('DOMContentLoaded', () => import('./draw.js').then(({ Drawn }) => {
    const { frame } = Drawn.prototype;
    Drawn.prototype.frame = function (o) {
      if (!v.skips) return frame.call(this, o);
      for (const f of o.figures ?? []) f.head = [f.at[0], f.at[1] + 1.5 * (f.size ?? 1), f.at[2]];
      kiteOnly();
    };
  }));
  const kiteOnly = () => window.kites && [window.kites.today, window.kites.blue].forEach((k, i) => window.kites.blown(k, i + 5, (performance.now() / 1000) % 7200));
}

export async function opened(folder, { size = [960, 540], hash = '#peak-hanging' } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(folder), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await (await browser.newContext({ viewport: { width: size[0], height: size[1] } })).newPage(), said = [];
  page.on('console', (m) => ['error', 'warning'].includes(m.type()) && !/GPU stall|swiftshader/i.test(m.text()) && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.stack ?? e.message));
  await page.addInitScript(clockwork);
  await page.addInitScript(() => localStorage.setItem('who', '1'));
  await page.goto(site.at + hash);
  await page.waitForFunction(() => window.kites && window.walk.state.walking && window.walk.life && (window.walk.state.share = 0.3) && window.townTalk?.now && window.walk.drawn.heaven?.stands && !window.walk.drawn.town.shapes.some((s) => s.late), null, { timeout: 170000 }).catch((e) => said.push(e.message));
  await page.evaluate(() => {
    window.walk.drawn.heaven.clouds.forced = 0;
    window.clockwork.takes();
    Object.defineProperty(window.walk.state, 'share', { get: () => 1, set() {} });
    document.getElementById('hint').style.opacity = '';
  });
  return { page, said, close: async () => (await browser.close(), site.close()) };
}

export async function does(page, line) {
  const [what, a, b, c] = line.trim().split(/\s+/), run = (s, draws = 9) => page.evaluate(([s, d]) => window.clockwork.runs(s, d), [s, draws]), key = (type, code) => page.evaluate(([t, c]) => dispatchEvent(new KeyboardEvent(t, { code: c })), [type, code]);
  if (what === 'walk') {
    for (const k of a) await key('keydown', `Key${k.toUpperCase()}`);
    await run(Number(b), 0);
    for (const k of a) await key('keyup', `Key${k.toUpperCase()}`);
    await run(0.4);
  } else if (what === 'look') {
    await page.evaluate(([r, u]) => {
      const s = window.walk.state;
      s.yaw += (r * Math.PI) / 180;
      s.pitch = Math.max(-1.45, Math.min(1.45, s.pitch + (u * Math.PI) / 180));
    }, [Number(a), Number(b ?? 0)]);
    await run(0.3);
  } else if (what === 'click') {
    await page.evaluate(() => window.kites.hand());
    await run(1);
  } else if (what === 'press') {
    await key('keydown', a);
    await key('keyup', a);
    await run(1.2);
  } else if (what === 'wait') await run(Number(a));
  else if (what === 'sit') {
    const down = () => page.evaluate(() => window.kites.page.state.sat !== null || window.walk.body.own.pose !== 0);
    if (!(await down())) await key('keydown', 'KeyC');
    await run(Number(a));
    await key('keydown', 'KeyC');
    await run(1.5);
  } else return `not known: ${line}`;
  return page.evaluate(() => (document.getElementById('ring').classList.contains('on') ? 'the ring in the middle is open: your hand could do something here' : ''));
}

async function main() {
  const [folder, to, ...more] = process.argv.slice(2), out = resolve(to), size = (more[more.indexOf('--size') + 1] ?? '').match(/^\d+x\d+$/) ? more[more.indexOf('--size') + 1].split('x').map(Number) : [960, 540];
  mkdirSync(out, { recursive: true });
  const pipe = join(out, 'in');
  if (!existsSync(pipe)) execFileSync('mkfifo', [pipe]);
  const { page, said, close } = await opened(resolve(folder), { size });
  let n = 0;
  const shows = async (words) => {
    await page.screenshot({ path: join(out, `${n}.jpg`), type: 'jpeg', quality: 82, timeout: 60000 });
    appendFileSync(join(out, 'out.txt'), `${n}.jpg ${words}${said.length ? ` | ${said.splice(0).join(' / ').slice(0, 600)}` : ''}\n`);
    n++;
  };
  await does(page, 'wait 0.5');
  await shows('begun');
  for (;;) {
    for await (const line of createInterface({ input: createReadStream(pipe) })) {
      if (line.trim() === 'end') return void (await close());
      if (line.startsWith('film')) {
        const [, name, seconds, every] = line.split(/\s+/);
        mkdirSync(join(out, name), { recursive: true });
        for (let i = 0; i < Number(seconds) / Number(every); i++) {
          await page.evaluate(([s]) => window.clockwork.runs(s, 1), [Number(every)]);
          await page.screenshot({ path: join(out, name, `${String(i).padStart(4, '0')}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
        }
        appendFileSync(join(out, 'out.txt'), `filmed ${name}\n`);
      } else if (line.startsWith('eval ')) appendFileSync(join(out, 'out.txt'), `${JSON.stringify(await page.evaluate(line.slice(5)).catch((e) => e.message))}\n`);
      else if (line.trim()) await shows(`${line.trim()}: ${await does(page, line).catch((e) => e.message)}`);
    }
  }
}

if (process.argv[1] && resolve(process.argv[1]) === new URL(import.meta.url).pathname) await main();
