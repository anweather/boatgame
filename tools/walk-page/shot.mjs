// Pictures of the page's own face: the first page, the panel open, and friends near and far with their marks, on a computer and on a phone. Usage: node tools/walk-page/shot.mjs <folder> [key].
import { mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [folder, key = 'home-village'] = process.argv.slice(2);
mkdirSync(folder, { recursive: true });
await Promise.all([[1280, 720, 'wide'], [390, 844, 'phone']].map(async ([w, h, name]) => {
  const first = await opened(join(here, 'out'), '', { size: [w, h], phone: w < 600, standin: {} });
  await first.page.waitForTimeout(1200);
  await first.page.screenshot({ path: join(folder, `first-${name}.png`), timeout: 60000 });
  await first.close();
  const { page, said, close } = await opened(join(here, 'out'), key, { size: [w, h], phone: w < 600, standin: {} });
  await page.evaluate(async () => {
    const w = window.walk, { Friend } = await import('./friends.js'), [x, y, z] = w.body.at, s = Math.sin(w.state.yaw), c = Math.cos(w.state.yaw);
    [[4.2, 0.9, 'sit'], [3.4, -0.9, 'walk'], [40, 3, 'walk'], [-6, 2, 'walk'], [2, 9, 'walk']].forEach(([on, side, doing], i) => {
      const f = new Friend(w.folk, i + 1), px = x + s * on + c * side, pz = z + c * on - s * side;
      const at = [px, Math.max(w.solid.over(px, pz, y - 3, y + 1), w.drawn.town.heightAt(px, pz)), pz], state = { at, yaw: w.state.yaw + Math.PI, pitch: 0, doing, who: i + 1, waves: 0, high: 0.42, hour: null };
      for (let k = 0; k < 30; k++) f.motion.push({ ...state, s: k / 30 }, w.together.clock() - 1 + k / 30);
      f.waves = 0;
      w.together.friends.set(`shot ${i}`, f);
    });
    w.together.heard = () => {};
    w.together.friends.get('shot 1').greets();
    w.together.onChange();
    document.getElementById('hint').classList.remove('on');
  });
  await page.waitForTimeout(3500);
  await page.screenshot({ path: join(folder, `friends-${name}.png`), timeout: 60000 });
  await page.click('#button');
  await page.waitForTimeout(500);
  await page.screenshot({ path: join(folder, `panel-${name}.png`), timeout: 60000 });
  if (said.length) console.log(said.join('\n'));
  await close();
}));
