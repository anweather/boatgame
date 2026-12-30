// Takes the picture that lies behind the first screen, wide and tall, from the game's own beach in its first morning: the raft half made, the sea, the smoke. Usage: node tools/web-game/site/beach.mjs [--look <folder> (there, not into pictures/)]
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { blind, browsed, goes } from './browsers.mjs';

const args = process.argv.slice(2), to = args[0] === '--look' ? args[1] : join(dirname(fileURLToPath(import.meta.url)), 'pictures'), b = await browsed({ line: null });
mkdirSync(to, { recursive: true });
await Promise.all([['wide', [1600, 900], [156.4, 3.1, 180.6], [160.4, 1.9, 192], 52], ['tall', [900, 1600], [157.8, 3.3, 179.6], [160.2, 2.5, 192], 62]].map(async ([name, size, eye, at, fov]) => {
  const page = await b.opens('', { name, size, share: 1 });
  await goes(page);
  await blind(page, false);
  await page.evaluate(([eye, at, fov]) => {
    const { walk } = window, d = at.map((v, i) => v - eye[i]), l = Math.hypot(...d), m = walk.voyage.morning;
    Object.assign(walk.state, { wakes: null, rises: null, held: { eye, way: d.map((v) => v / l), fov } });
    m.up = true;
    m.gone = 95;
  }, [eye, at, fov]);
  await page.addStyleTag({ content: 'body > *:not(#view) { display: none !important; }' });
  await page.waitForTimeout(5000);
  const file = join(to, `beach-${name}.png`);
  await page.screenshot({ path: file, timeout: 60000 });
  execFileSync('python3', ['-c', 'import sys,os\nfrom PIL import Image\nImage.open(sys.argv[1]).convert("RGB").save(sys.argv[1][:-3]+"jpg",quality=62,optimize=True,progressive=True)\nos.remove(sys.argv[1])', file]);
}));
if (b.said.length) console.log(b.said.join('\n'));
await b.close();
