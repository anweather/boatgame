// Pictures of the made page of the city under the sea (make.mjs) through a real browser: its study's views, or a film's frames along the currents, each from an eye held still, with how long and how many triangles. Usage: node tools/deep-page/see.mjs <folder> [--only 3,9] [--size 1600x900] [--hour 0..1] [--workers 3] [--time seconds].
import { mkdirSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, or) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : or);
const only = taken('only')?.split(','), hour = Number(taken('hour', 0)), many = Number(taken('workers', 3)), time = Number(taken('time', 12)), told = JSON.parse(readFileSync(join(here, '../../docs/design/studies/city-from-ground/quarters/deep/views.json'), 'utf8')), size = taken('size', told.size).split('x').map(Number), folder = args[0];
mkdirSync(folder, { recursive: true });
const views = [...told.views, ...(told.second ?? []), ...(told.third ?? []), ...(told.closer ?? [])].filter((v) => only || !told.closer.includes(v)).filter((v) => !only || only.some((o) => v.name === o || v.name.startsWith(`${o}-`))), { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out'));
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });

async function works() {
  const page = await browser.newPage({ viewport: { width: size[0], height: size[1] } });
  page.on('console', (m) => m.type() === 'error' && console.log(m.text().slice(0, 1500)));
  page.on('pageerror', (e) => console.log(e.stack));
  await page.goto(site.at);
  await page.waitForFunction(() => document.getElementById('line').textContent.startsWith('That did not work') || (window.deep?.state.frames > 0 && (window.deep.state.stopped = true)), null, { timeout: 60000 });
  if (await page.evaluate(() => !window.deep?.state.frames)) process.exit(1);
  await page.addStyleTag({ content: '#day,#said,#wait{display:none!important}' });
  while (views.length) {
    const v = views.shift(), begun = Date.now();
    const facts = await page.evaluate(([v, hour, time]) => {
      const { deep, drawn, lives, ride, burns, breath, Rescue, led, folk, helper, own } = window.deep, f = deep.facts;
      const put = (p) => {
        if (Array.isArray(p)) return p;
        if (p.wall) return [p.wall[0], p.wall[1], p.wall[2] + f.edge[Math.round(p.wall[0] - f.solid.lo[0])]];
        if (p.soul !== undefined) {
          const o = f.souls.filter((s) => s.pose === p.soul)[p.nth ?? 0], b = (o.turn * Math.PI) / 180, [x, y, z] = p.at;
          return [o.at[0] + x * Math.cos(b) + z * Math.sin(b), o.at[1] + y, o.at[2] + z * Math.cos(b) - x * Math.sin(b)];
        }
        if (p.bed !== undefined) {
          const o = lives.beds[p.bed], [x, y, z] = p.at;
          return [o.stem[0] + x * Math.cos(o.yaw) + z * Math.sin(o.yaw), o.stem[1] + y, o.stem[2] + z * Math.cos(o.yaw) - x * Math.sin(o.yaw)];
        }
        if (p.face !== undefined) return lives.beds[p.face].whose.place(22, p.at);
        if (p.ride) return deep.solid.diving.at.map((c, i) => c + p.ride[i]);
        if (p.bell !== undefined) return f.bells[p.bell].at.map((c, i) => c + p.at[i]);
        const h = f.homes[p.home], a = (h.yaw * Math.PI) / 180, [x, y, z] = p.at;
        return [h.at[0] + x * Math.cos(a) + z * Math.sin(a), h.at[1] + y, h.at[2] + z * Math.cos(a) - x * Math.sin(a)];
      };
      const h = v.hour ?? hour, t = v.time ?? time;
      ride.t = v.ride ?? 60;
      ride.goes(0);
      if (v.eye.face !== undefined) lives.beds[v.eye.face].whose.goes((lives.people(t, 3, [0, 0, 0], 0, h, null, true), 0.01));
      const eye = put(v.eye), to = put(v.at), way = to.map((c, i) => c - eye[i]), m = Math.hypot(...way);
      if (drawn.at !== h) drawn.hour(h);
      drawn.share = 1;
      const w = way.map((c) => c / m), souls = (lives.people(t, 3, eye, 60, h, w, true), lives.people(t, 0, eye, 60, h, w, true));
      breath.left = v.left ?? 1;
      breath.beat = 0.6;
      breath.helped = v.led !== undefined;
      breath.puffs = v.left ? [0.4, 2.2].map((ago) => ({ at: eye.map((c, i) => c + w[i] * (0.9 + ago * 0.2) - (i === 1 ? 0.35 : 0)), time: t - ago, many: Math.round(2 + 15 * v.left), wide: 0.006 + 0.024 * v.left })) : [];
      if (v.led !== undefined) {
        const r = new Rescue(deep.solid, eye, Math.atan2(w[0], w[2]));
        while (r.time < v.led) souls.splice(souls.length - (r.shown ? 2 : 0), 2, ...led(folk, helper, own, (r.step(0.05), (r.shown = true), r), r.eye, t, 0.05));
        r.eye.forEach((c, i) => (eye[i] = c));
        r.way.forEach((c, i) => (w[i] = c + (i === 1 ? v.down ?? 0 : 0)));
      }
      drawn.frame({ eye, way: w, fov: v.fov ?? 74, time: t, souls, breath: breath.sight, pale: breath.last, fish: lives.fish(t), feed: burns(h), handed: lives.handed(souls), foam: (data, eye) => lives.foam(data, eye, t, deep.solid.diving, ride.t, breath), drift: (...a) => lives.drift(...a), held: true, clear: ride.milky });
      return { ...drawn.counted, off: deep.solid.off(eye), exposed: drawn.exposed, picture: drawn.canvas.toDataURL('image/png') };
    }, [v, hour, time]);
    const { writeFileSync } = await import('node:fs');
    writeFileSync(join(folder, `${v.name}.png`), Buffer.from(facts.picture.split(',')[1], 'base64'));
    console.log(`see: ${v.name}: ${Math.round(facts.triangles).toLocaleString('en')} triangles, ${facts.draws} draws, ${((Date.now() - begun) / 1000).toFixed(1)} s, ${args.includes('--count') ? JSON.stringify(Object.fromEntries(Object.entries(facts).filter(([, v]) => v > 15000).map(([k, v]) => [k, Math.round(v / 1000)]))) : ''} light x${facts.exposed.toFixed(1)}, ${facts.off.toFixed(2)} m clear`);
  }
}
await Promise.all(Array.from({ length: Math.min(many, views.length) }, works));
await browser.close();
site.close();
