// The four places as a phone's screen of 390 by 844 at three dots a dot shows them at four measures side by side, the lowest to the finest, every dot of the screen kept. Usage: node tools/web-game/phone/levels.mjs <folder> [--only sea]
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { Places, laid, opened } from './lib.mjs';

const args = process.argv.slice(2), only = args.includes('--only') ? args.splice(args.indexOf('--only'), 2)[1].split(',') : Places, [folder] = args, Levels = [{ side: 0.7, load: 0, slower: 1 }, { side: 1.06, load: 2, slower: 0 }, { side: 1.42, load: 3, slower: 0 }, { side: 1.8, load: 4, slower: 0 }];
mkdirSync(folder, { recursive: true });
const from = laid();
await Promise.all([only.slice(0, 2), only.slice(2)].filter((l) => l.length).map(async (list) => {
  const { page, said, close } = await opened({ folder: from, still: true, share: 1, scale: 3 });
  await page.addStyleTag({ content: 'body > *:not(#view){display:none!important}' });
  for (const p of list) {
    await page.evaluate(async (p) => {
      window.share = 0.15;
      await window.goes(p);
      window.share = 1;
      const { drawn } = window.walk, real = drawn.frame.bind(drawn);
      drawn.frame = (o) => (window.last = o, real(o));
      await window.pump();
      delete drawn.frame;
      window.walk.state.walking = false;
    }, p);
    for (const [i, level] of Levels.entries()) {
      const drew = await page.evaluate((level) => {
        const { drawn, solid } = window.walk, { canvas, measure } = drawn;
        measure.holds(level);
        Object.assign(canvas, { width: Math.round(innerWidth * level.side), height: Math.round(innerHeight * level.side) });
        Object.assign(drawn, { pickedAt: null, nearWas: null, tight: 1 });
        for (let i = 0; i < 6; i++) {
          drawn.fill(window.last.eye, 3000, solid);
          drawn.frame(window.last);
        }
        return [canvas.width, canvas.height, Math.round(drawn.counted.triangles), drawn.counted.draws];
      }, level);
      console.log(`${p} ${level.side} dots, ${level.load} of 4: ${drew[0]} x ${drew[1]}, ${drew[2].toLocaleString('en')} triangles, ${drew[3]} draws`);
      await page.screenshot({ path: join(folder, `${p}-${i}.png`) });
    }
    await page.evaluate(() => {
      window.walk.drawn.measure.holds(true);
      window.walk.state.walking = true;
    });
  }
  if (said.length) console.log(said.slice(0, 3).join('\n'));
  await close();
}));
execFileSync('python3', ['-c', `
import sys, os
from PIL import Image
for p in sys.argv[2].split(','):
  files = [f'{sys.argv[1]}/{p}-{i}.png' for i in range(4)]
  all = [Image.open(f).convert('RGB') for f in files]
  out = Image.new('RGB', (sum(a.width for a in all) + 24 * 3, all[0].height), 'white')
  for i, a in enumerate(all): out.paste(a, (i * (a.width + 24), 0))
  out.save(f'{sys.argv[1]}/{p}.jpg', quality=80)
  for f in files: os.remove(f)
`, folder, only.join()]);
