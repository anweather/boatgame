// Pictures of the third note's page (make.mjs) with a player worked by a script: where one floats, what one looks at, how long one hums and how high, then the picture of that moment, 1280x720. Usage: node tools/third-note/see.mjs <folder> [--only child,net]
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), at = args.indexOf('--only'), only = at >= 0 ? args.splice(at, 2)[1].split(',') : null, [folder] = args;
const child = { eye: [-15.4, -16.9, 9.6], at: [-16.55, -17.05, 8.52] }, net = { eye: [-25.2, -18.6, 10.6], at: [-27.0, -19.6, 8.6] }, alone = { eye: [-15.0, -24.0, 10.2], at: [-13.0, -24.7, 8.3] };
const Views = [
  { name: '1-the-child', ...child, does: [[2, null]] }, { name: '2-far-from-it', ...child, does: [[1, null], [1.2, 1.7]] }, { name: '3-nearly', ...child, does: [[1, null], [1.1, 1.535]] }, { name: '4-it-laughs', ...child, does: [[1, null], [3.1, 1.5]] },
  { name: '5-the-net', ...net, does: [[1.6, null]] }, { name: '6-the-net-is-light', ...net, net: 2.3, does: [[1.0, null], [0.9, 2.5]] },
  { name: '7-before-the-door', ...alone, does: [[3, null]] }, { name: '8-it-is-in', ...alone, does: [[1, null], [7, 2.5]] }, { name: '9-only-there', ...alone, eye: [-14.7, -24.3, 9.9], at: [-13.0, -24.7, 8.5], does: [[17, null]] },
  { name: '10-the-hour-of-the-lamps', eye: [-0.5, -29.6, -34], at: [9, -30.6, -39], hour: 0.56, town: 36, does: [[0.5, null], [3, 2.5]] }, { name: '11-ones-own-hand', eye: child.eye, at: [-15.9, -18.4, 9.1], does: [[0.5, null], [1, 1]] }, { name: '12-a-friend', ...child, friend: [-16.4, -16.9, 10.9], at: [-16.5, -17.1, 10.4], does: [[1.5, null]] },
].filter((v) => !only || only.some((o) => v.name.includes(o)));
mkdirSync(folder, { recursive: true });
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
async function works() {
  const page = await browser.newPage({ viewport: { width: 1280, height: 720 } });
  page.on('console', (m) => m.type() === 'error' && console.log(m.text().slice(0, 1500)));
  page.on('pageerror', (e) => console.log(e.stack));
  await page.goto(site.at);
  await page.waitForFunction(() => window.deep?.state.frames > 0 && (window.deep.state.stopped = true), null, { timeout: 100000 });
  for (let v; (v = Views.shift());) {
    const said = await page.evaluate(async (v) => {
      const { deep, drawn, lives, state, ride, burns } = window.deep, { Third } = await import('./third/third.js'), { Seen } = await import('./third/seen.js');
      const third = new Third(), seen = new Seen(deep, lives.souls[0].folk, lives, third), way = v.at.map((c, i) => c - v.eye[i]), m = Math.hypot(...way), look = way.map((c) => c / m), yaw = Math.atan2(way[0], way[2]), h = v.hour ?? -0.05;
      if (v.net) third.net.net = third.net.shown = v.net;
      if (v.friend) third.hears('a', { at: v.friend, yaw: 2.4, ratio: 1, loud: 1 });
      const { Rule } = await import('./third/third.js');
      let t = 0, souls = [];
      for (const [long, ratio] of v.does) for (let s = 0; s < long; s += 1 / 30, t += 1 / 30) {
        third.step(1 / 30, { eye: v.eye, pitch: ratio ? (Rule.LookFor(ratio) * Math.PI) / 180 : 0, pace: 0, hand: Boolean(ratio), town: v.town ? v.town + t : null });
        souls = seen.people(1 / 30, v.eye, yaw, look);
      }
      ride.t = 60;
      if (drawn.at !== h) drawn.hour(h);
      drawn.share = 1;
      lives.people(12, 3, v.eye, 46, h, look, true);
      const near = [...lives.people(12, 0, v.eye, 46, h, look, true), ...souls];
      seen.town(near);
      drawn.frame({ eye: v.eye, way: look, fov: 74, time: 12, souls: near, own: seen.things(), fish: lives.fish(12), feed: burns(h), tied: lives.ties(h, v.eye), foam: (d, eye) => seen.bubbles(d, lives.foam(d, eye, 12, deep.solid.diving, 60), eye, look, 12), drift: (...a) => lives.drift(...a), held: true });
      const c = [third.child, third.net, third.alone].map((a) => `${a.name} ${a.state} gives ${a.left.gives.toFixed(2)} beat ${a.left.beat.toFixed(1)} lit ${a.lit.toFixed(2)} clear ${deep.solid.off(a.at).toFixed(1)}`);
      return { picture: drawn.canvas.toDataURL('image/png'), c: `eye clear ${deep.solid.off(v.eye).toFixed(1)}; ${c.join('; ')}` };
    }, v);
    writeFileSync(join(folder, `${v.name}.png`), Buffer.from(said.picture.split(',')[1], 'base64'));
    console.log(`${v.name}: ${said.c}`);
  }
}
await Promise.all([works(), works(), works()]);
await browser.close();
site.close();
