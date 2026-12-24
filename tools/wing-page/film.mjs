// Films the way down out of the made page, frame by frame by a clock of its own, so that a slow machine films as a quick one: from the run to the oar without a cut, true to time where it matters (the run, coming out of the cloud, the landing) and quicker between. The pilot is page/wing.js's own (steers), who trusts the drops. Usage: node tools/wing-page/film.mjs <film.mp4> [--size 960x540] [--rate 15] [--quick 7] [--parts 3 (processes side by side, each films its share)] [--only <part>] [--strip <sheet.jpg>]
import { execFileSync, spawn } from 'node:child_process';
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { createRequire } from 'node:module';
import { served } from '../walk-page/look.mjs';
import { ownClock } from './play.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : usual);
const size = taken('size', '960x540').split('x').map(Number), rate = Number(taken('rate', 15)), quick = Number(taken('quick', 7)), parts = Number(taken('parts', 3)), only = taken('only'), strip = taken('strip'), [film] = args, folder = `${resolve(film)}.frames`;

async function filmed(part) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: size[0], height: size[1] } });
  page.on('pageerror', (e) => console.log(e.message));
  await page.addInitScript(ownClock);
  await page.goto(`${site.at}#peak-hanging`);
  await page.waitForFunction(() => window.walk?.state.walking && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late), null, { timeout: 90000 });
  await page.addStyleTag({ content: '#bar,#birds,#house{display:none!important}' });
  await page.evaluate(async () => {
    const { steers, Raft } = await import('./wing.js'), w = window.walk, g = w.wing, draw = w.drawn.frame.bind(w.drawn);
    localStorage.setItem('who', '3');
    w.state.who = 3;
    for (let i = 0; i < 400 && w.state.left; i++) await new Promise((r) => setTimeout(r, 30));
    await window.holds();
    window.shows = true;
    w.drawn.frame = (o) => (window.shows ? draw(o) : null);
    g.begins();
    const mind = {};
    g.flownBy = (o, dt) => steers(o, [Raft[0] + 14, Raft[1] - 20], g.air, dt, mind);
    window.film = { t: 0, n: 0, slow: 0 };
    window.looks = () => {
      const s = w.state, o = g.w, ease = (to, k) => k, turn = (a, b) => ((((b - a + Math.PI) % 6.28318) + 6.28318) % 6.28318) - Math.PI, t = window.film.t, high = o.at.y + 1400;
      let aside = 0, up = -0.05;
      if (o.stage === 1 && high > 1000) [aside, up] = [0.5 * Math.sin(t * 0.09) - 0.1, -0.1 + 0.07 * Math.sin(t * 0.13)];
      if (g.within > 0.4) [aside, up] = [0, 0.13];
      if (o.stage === 1 && high < 560) [aside, up] = [high > 60 ? 0.6 * Math.max(-1, Math.min(1, turn(o.heading, Math.atan2(Raft[0] - o.at.x, Raft[1] - o.at.z)))) : 0, high > 60 ? -0.2 : -0.04];
      if (g.swum) {
        const r = g.raft.at;
        s.yaw += turn(s.yaw, g.swum.aboard ? 1.7 : Math.atan2(r[0] - g.swum.at[0], r[1] - g.swum.at[1])) * 0.05;
        s.pitch += ((g.swum.aboard ? 0.16 : 0.07) - s.pitch) * 0.05;
      } else {
        s.yaw += turn(s.yaw, o.heading + aside) * 0.05;
        s.pitch += (up - s.pitch) * 0.05;
      }
      if (o.stage === 0) t > 2.4 ? s.keys.add('KeyW') : 0;
      else if (!g.swum) s.keys.delete('KeyW');
      else if (g.swum.s > 3 && !g.swum.aboard) s.keys.add('KeyW');
      else s.keys.delete('KeyW');
      const near = o.stage === 0 || t < 24 || g.swum || high < 42 || (g.clearFor ?? 99) < 9;
      if (g.within < 0.15 && high < 640) g.clearFor = (g.clearFor ?? 0) + window.film.step;
      return near;
    };
  });
  for (let n = 0; ; n++) {
    const mine = n % (parts * 40) >= part * 40 && n % (parts * 40) < (part + 1) * 40, done = await page.evaluate(([mine, rate, quick]) => {
      const f = window.film, g = window.walk.wing;
      f.pace = (f.pace ?? 1) + ((f.near === false ? quick : 1) - (f.pace ?? 1)) * 0.09;
      const steps = Math.max(1, Math.round((f.pace / rate) * 30));
      for (let i = 0; i < steps; i++) {
        window.shows = mine && i === steps - 1;
        f.step = f.pace / rate / steps;
        f.near = window.looks();
        window.turns(f.step * 1000);
        f.t += f.step;
      }
      return g.swum?.aboard === 1 ? (f.last = (f.last ?? 0) + 1) > rate * 7 : f.t > 1100 || g.w.end === 4;
    }, [mine, rate, quick]);
    if (mine) await page.screenshot({ path: join(folder, `${String(n).padStart(5, '0')}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
    if (done) break;
  }
  await browser.close();
  site.close();
}

if (only !== undefined) await filmed(Number(only));
else {
  rmSync(folder, { recursive: true, force: true });
  mkdirSync(folder, { recursive: true });
  await Promise.all(Array.from({ length: parts }, (_, i) => new Promise((done, fails) => spawn(process.execPath, [fileURLToPath(import.meta.url), film, '--only', String(i), '--parts', String(parts), '--size', size.join('x'), '--rate', String(rate), '--quick', String(quick)], { stdio: 'inherit' }).on('exit', (c) => (c ? fails(new Error(`part ${i} ended ${c}`)) : done())))));
  const all = readdirSync(folder).sort();
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-pattern_type', 'glob', '-i', join(folder, '*.jpg'), '-c:v', 'libx264', '-crf', '25', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', resolve(film)]);
  console.log(`film: ${all.length} frames, ${(all.length / rate).toFixed(0)} s`);
  if (strip) execFileSync('python3', ['-c', 'import sys,glob\nfrom PIL import Image\na=sorted(glob.glob(sys.argv[1]+"/*.jpg"));n=30;p=[Image.open(a[int(i*(len(a)-1)/(n-1))]).resize((384,216)) for i in range(n)]\nc=Image.new("RGB",(1920,216*6))\nfor i,m in enumerate(p): c.paste(m,(i%5*384,i//5*216))\nc.save(sys.argv[2],quality=82)', folder, resolve(strip)]);
}
