// What the page of the city under the sea costs: at each of the study's views its triangles and draws, the script's own milliseconds, and the whole picture's by whatever draws here (software where there is no card, good only to compare two versions). Usage: node tools/deep-page/cost.mjs [--out folder of a made page] [--only 1,2] [--size 640x360].
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, or) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : or);
const only = taken('only', '1,2,3,4,6,9').split(','), [width, height] = taken('size', '640x360').split('x').map(Number), views = JSON.parse(readFileSync(join(here, '../../docs/design/studies/city-from-ground/quarters/deep/views.json'), 'utf8')).views.filter((v) => only.some((o) => v.name.startsWith(`${o}-`)));
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(taken('out', join(here, 'out'))), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width, height } });
page.on('pageerror', (e) => console.log(e.stack));
await page.goto(site.at);
await page.waitForFunction(() => window.deep?.state.frames > 0 && (window.deep.state.stopped = true), null, { timeout: 60000 });
let sum = [0, 0, 0];
for (const v of views) {
  const told = await page.evaluate((v) => {
    const { deep, drawn, lives, ride, burns } = window.deep, f = deep.facts, put = (p) => {
      if (Array.isArray(p)) return p;
      if (p.wall) return [p.wall[0], p.wall[1], p.wall[2] + f.edge[Math.round(p.wall[0] - f.solid.lo[0])]];
      const h = f.homes[p.home], a = (h.yaw * Math.PI) / 180, [x, y, z] = p.at;
      return [h.at[0] + x * Math.cos(a) + z * Math.sin(a), h.at[1] + y, h.at[2] + z * Math.cos(a) - x * Math.sin(a)];
    }, eye = put(v.eye), to = put(v.at), way = to.map((c, i) => c - eye[i]), m = Math.hypot(...way), w = way.map((c) => c / m), gl = drawn.gl, dot = new Uint8Array(4), ends = () => gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, dot);
    if (ride) {
      ride.t = 60;
      ride.goes(0);
    }
    const one = (t) => drawn.frame({ eye, way: w, fov: 74, time: t, dt: 0.033, souls: lives.people(t, 0.033, eye, 60, 0, w), fish: lives.fish(t), drift: (...a) => lives.drift(...a), ...(burns ? { feed: burns(0), foam: (d, e) => lives.foam(d, e, t, deep.solid.diving, 60) } : {}) });
    for (let i = 0; i < 2; i++) one(12 + i * 0.033);
    ends();
    let script = 0;
    const begun = performance.now(), n = 6;
    for (let i = 0; i < n; i++) {
      const s = performance.now();
      one(12.1 + i * 0.033);
      script += performance.now() - s;
      ends();
    }
    return [drawn.counted.triangles, script / n, (performance.now() - begun) / n];
  }, v);
  sum = sum.map((s, i) => s + told[i] / views.length);
  console.log(`cost: ${v.name}: ${Math.round(told[0]).toLocaleString('en')} triangles, script ${told[1].toFixed(1)} ms, picture ${told[2].toFixed(0)} ms`);
}
console.log(`cost: mean ${Math.round(sum[0]).toLocaleString('en')} triangles, script ${sum[1].toFixed(1)} ms, picture ${sum[2].toFixed(0)} ms`);
await browser.close();
site.close();
