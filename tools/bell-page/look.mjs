// Opens the made diving bell's page in a headless browser and takes named pictures of a round at given moments and eyes. Usage: node tools/bell-page/look.mjs <folder> [--only deck,ledge] [--size 960x600]
import { mkdirSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = resolve(fileURLToPath(import.meta.url), '..');
export const Views = {
  begin: { mode: 'below', to: 3 },
  deck: { mode: 'above', to: 11, at: [3.4, 1.5, 10.8], yaw: 3.85, pitch: -0.12 },
  capstan: { mode: 'above', to: 20, at: [-1.4, 1.5, 7.4], yaw: 4.1, pitch: -0.25 },
  over: { mode: 'above', to: 24, at: [1, 1.5, 6.6], yaw: 3.3, pitch: -0.95 },
  inside: { mode: 'below', bell: true, rim: 12, yaw: 3.5, pitch: -0.2 },
  low: { mode: 'below', bell: true, rim: 31, foul: 0.4, yaw: 3.9, pitch: -0.35 },
  ledge: { mode: 'below', water: [-2.6, -11.6, 3.4], rim: 12, yaw: 3.0, pitch: -0.3 },
  bright: { mode: 'below', bell: true, rim: 8.5, yard: 3.4, yaw: 3.4, pitch: -1.1 },
  back: { mode: 'below', water: [-4, -12, 2.4], rim: 12, yaw: 1.2, pitch: 0.05 },
  overhang: { mode: 'below', water: [2, -19.8, 3.2], rim: 20.5, yaw: 2.2, pitch: -0.2 },
  deep: { mode: 'below', water: [-1.2, -31, 3.9], rim: 31.5, yaw: 4.2, pitch: -0.2, lamp: 1 },
  glass: { mode: 'above', to: 60, glass: true, at: [-2.4, 1.5, 7.4], yaw: 3.0, pitch: -1.1 },
  bucket: { mode: 'above', to: 60, at: [-2.2, 1.5, 7.9], yaw: 3.3, pitch: -0.5 },
  caught: { mode: 'below', bell: true, rim: 12, caught: true, yaw: 3.3, pitch: -1.1 },
  up: { mode: 'below', water: [3, -7, 5], rim: 6, yaw: 4.4, pitch: 0.7 },
};

export async function start(size = [960, 600]) {
  const o = await opened(join(here, 'out'), '', { size });
  await o.page.evaluate(() => (window.held = true));
  return o;
}

export async function posed(page, v) {
  await page.evaluate((view) => {
    if (window.bell) document.getElementById('again').click();
    document.querySelector(`[data-mode=${view.mode}]`).click();
    const { game: g, frame } = window.bell, r = g.r;
    for (let t = 0; t < (view.to ?? 0); t += 1 / 30) frame(1 / 30, false);
    if (view.rim) Object.assign(r, { rim: view.rim }), (r.rope.paid = view.rim + 1.3), (g.mates.above.below = true);
    if (view.yard) r.yard = r.side = view.yard;
    if (view.foul) r.air.foul = view.foul * r.air.held;
    if (view.bell) (g.enters(), (g.place = 1));
    if (view.water) Object.assign(g, { place: 2, at: view.water, since: 0 });
    if (view.lamp) r.lamp.at.x = -3.4, r.lamp.at.y = -30.6, r.lamp.at.z = 2.6, (r.lamp.state = 3), (r.lamp.answered = true);
    if (view.glass) g.hands[0] = { down: true, hold: 8, thing: -1 };
    if (view.caught) Object.assign(r.barrel, { depth: 12.6, by: 1, state: 1 }), (g.hands[0] = { down: true, hold: 6, thing: -1 });
    if (view.at) g.at = view.at;
    Object.assign(g, { yaw: view.yaw ?? g.yaw, pitch: view.pitch ?? g.pitch });
    for (let k = 0; k < 14; k++) frame(1 / 60, k > 3);
  }, v);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [folder] = process.argv.slice(2), said_ = (n, u) => (process.argv.includes(`--${n}`) ? process.argv[process.argv.indexOf(`--${n}`) + 1] : u), only = said_('only', '')?.split(',').filter(Boolean);
  mkdirSync(folder, { recursive: true });
  const { page, said, close } = await start(said_('size', '960x600').split('x').map(Number));
  for (const [name, v] of Object.entries(Views)) {
    if (only.length && !only.includes(name)) continue;
    await posed(page, v);
    await page.screenshot({ path: join(folder, `${name}.jpg`), type: 'jpeg', quality: 85, timeout: 60000 });
  }
  if (said.length) console.log(said.join('\n').slice(0, 3000));
  await close();
}
