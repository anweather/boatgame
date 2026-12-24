// Asks Windows' own way of drawing about every shader the page `a-day-above-the-clouds` makes, as walk-page/windows.mjs does for a place walked in: the page is opened, sat down in and led through its moments, and each program it has made by then is drawn with once by Direct3D 11 under Wine. READY only when all of them draw. Usage: node tools/above-page/on-windows.mjs [--out <made page's folder>]
import { createHash } from 'node:crypto';
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';
import { asked, kept, windows } from '../walk-page/windows.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), out = resolve(args[args.indexOf('--out') + 1 || args.length] ?? join(here, 'out')), folder = join(here, '../../.cache/above-windows'), there = windows(), Moments = [2, 48, 90, 104, 131, 160, 190, 224, 256, 292, 322];
if (there.missing) console.log(`not run: ${there.missing}`);
else {
  const { page, said, close } = await opened(out, null, { size: [320, 180], screen: { width: 1600, height: 900 } });
  await page.addInitScript(kept);
  await page.goto(`${page.url().split('#')[0]}#day=12`);
  await page.reload();
  await page.waitForFunction(() => window.walk?.state.day?.ready && window.walk.mountain?.heaven?.stands, null, { timeout: 120000 });
  const programs = await page.evaluate(async (moments) => {
    const { state } = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r));
    state.share = 0.3;
    state.day.waits = false;
    state.day.sit();
    for (const s of moments) {
      state.day.s = s;
      for (let i = 0; i < 4; i++) await turn();
    }
    return window.programs;
  }, Moments);
  await close();
  mkdirSync(folder, { recursive: true });
  const ids = [...new Set(programs.map(([vert, frag]) => {
    const id = createHash('sha1').update(`${vert}\0${frag}`).digest('hex').slice(0, 12);
    writeFileSync(join(folder, `${id}.vert`), vert);
    writeFileSync(join(folder, `${id}.frag`), frag);
    return id;
  }))];
  console.log(`${ids.length} programs`);
  const answers = [...(await asked(there, ids, folder))], bad = answers.filter(([, a]) => !a.drawn);
  for (const [id, a] of answers.sort((a, b) => b[1].seconds - a[1].seconds).slice(0, 8)) console.log(`${a.seconds.toFixed(1)} s  ${id}`);
  for (const [id, a] of bad) console.log(`FAILS ${id}: ${a.said}`);
  if (said.length) console.log([...new Set(said)].join('\n').slice(0, 1500));
  console.log(bad.length || said.length ? `${bad.length} of ${ids.length} do not draw on Windows` : `all ${ids.length} draw by Direct3D 11`);
  process.exitCode = bad.length || said.length ? 1 : 0;
}
