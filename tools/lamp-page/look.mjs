// Opens the made lamp page in a headless browser and takes named pictures of a night. Usage: node tools/lamp-page/look.mjs <folder> [--only out,shut] [--size 1280x720]
import { mkdirSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = resolve(fileURLToPath(import.meta.url), '..');
export const Views = {
  out: {}, shut: { shut: true }, hand: { wink: true }, down: { look: 1.0, pitch: -0.72 }, downshut: { look: 1.0, pitch: -0.72, shut: true },
  rock: { at: [360, 180], look: 0.7, pitch: 0.12, shut: true }, sisters: { at: [330, -230], look: 2.2, pitch: 0.04, shut: true }, tree: { at: [90, -320], look: 2.75, pitch: 0.03, shut: true }, wreck: { at: [830, 330], look: 0.95, pitch: 0.08, shut: true },
  beside: { other: [8, 3], pitch: -0.08 }, near: { other: [60, 6], pitch: -0.03 }, rowing: { rows: true, pitch: -0.25 }, behind: { look: 3.6, pitch: 0.25, shut: true }, dawn: { at: [430, 290], other: [446, 268], look: 2.5, dawn: 1 },
};

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), only = taken('only')?.split(','), size = (taken('size') ?? '1280x720').split('x').map(Number), [folder] = args;
  mkdirSync(folder, { recursive: true });
  const { page, said, close } = await opened(join(here, 'out'), '', { size });
  await page.waitForTimeout(300);
  await page.screenshot({ path: join(folder, 'begin.png') });
  await page.evaluate(() => ((window.held = true), document.querySelector('[data-mode=alone]').click()));
  for (const [name, v] of Object.entries(Views).filter(([n]) => !only || only.includes(n))) {
    await page.evaluate((v) => {
      document.getElementById('again').click();
      document.querySelector('[data-mode=alone]').click();
      const { game: g, frame } = window.lamp;
      g.mate = () => {};
      if (v.at) g.at = v.at;
      if (v.other) g.other.at = v.other;
      g.other.yaw = Math.atan2(g.at[0] - g.other.at[0], g.at[1] - g.other.at[1]);
      if (v.shut) Object.assign(g.lid, { rests: false, up: false, open: 0 });
      if (v.look !== undefined) g.look = v.look;
      g.pitch = v.pitch ?? g.pitch;
      if (v.dawn) g.dawn = v.dawn;
      for (let i = 0; i < 120; i++) g.step(1 / 30);
      if (v.at) g.at = v.at;
      g.hand = !!v.wink;
      if (v.rows) g.keys = { x: 0, y: 1 };
      for (let i = 0; i < 10; i++) frame(1 / 30, i === 9 || !!v.wink);
    }, v);
    await page.screenshot({ path: join(folder, `${name}.png`) });
  }
  console.log(said.join('\n') || `look: ${folder}`);
  await close();
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
