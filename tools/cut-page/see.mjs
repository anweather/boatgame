// Pictures of the page of the island cut in two, and what goes wrong in it: node tools/cut-page/see.mjs <folder> [red-mouth,red-beach:t=0.8:wait=4,...] [--phone] [--size 1280x720]. A view is an island and a place; t the day's share, yaw and pitch, sail (seconds sailed before the picture), wind along, against, across or light, shout.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), phone = args.includes('--phone'), value = (n, o) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : o);
const out = resolve(args[0]), views = (args[1]?.startsWith('--') || !args[1] ? 'red-mouth,red-by,red-beach,red-stone,red-landing' : args[1]).split(','), [width, height] = phone ? [390, 844] : value('size', '1280x720').split('x').map(Number);
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
mkdirSync(out, { recursive: true });
let last = '', page;
for (const v of views) {
  const [where, ...more] = v.split(':'), [key, place] = where.split('-'), o = Object.fromEntries(more.map((m) => m.split('=')));
  if (key !== last) {
    page = await (await browser.newContext({ viewport: { width, height }, hasTouch: phone, isMobile: phone })).newPage();
    page.on('console', (m) => ['error', 'warning'].includes(m.type()) && console.log(`${v}: ${m.text().slice(0, 600)}`));
    page.on('pageerror', (e) => console.log(`${v}: ${e.message}`));
    await page.goto(`${site.at}#${key}-${place}#debug`);
    await page.waitForFunction(() => window.walk?.state.walking, null, { timeout: 60000 });
    last = key;
  }
  const said = await page.evaluate(async ([place_, o_]) => {
    const w = window.walk, s = w.state;
    if (place_ === 'voyage') w.setsSail();
    else w.placed(place_);
    if (o_.wind) w.blow(o_.wind);
    if (o_.t) s.t = s.want = Number(o_.t);
    if (o_.yaw) s.yaw += (Number(o_.yaw) * Math.PI) / 180;
    if (o_.pitch) s.pitch = (Number(o_.pitch) * Math.PI) / 180;
    if (o_.sail) w.sails(Number(o_.sail));
    if (w.journey()) w.jump();
    if (o_.shout) {
      w.shouts();
      s.now += Number(o_.shout);
    }
    const began = performance.now();
    w.draw();
    await new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(r)));
    const { raft, isle } = w.sums();
    return { ms: Math.round(performance.now() - began), v: Math.round(isle.inCut(raft.x, raft.z)[1]) };
  }, [place, o]);
  writeFileSync(join(out, `${v.replace(/[:=]/g, '_')}${phone ? '-phone' : ''}.png`), await page.screenshot());
  console.log(`${v}: ${said.ms} ms, the raft at ${said.v} m along the cut`);
}
await browser.close();
site.close();
