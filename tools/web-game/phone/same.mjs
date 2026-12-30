// Is the picture still the same? Draws the four places in two pages at the very same moment, that of a commit and this branch's, and says how far each dot is from its fellow (of 255): the mean, the share over 8, the largest patch of 8 by 8 dots; and lays the two pictures and their difference, eight times as strong, side by side. Usage: node tools/web-game/phone/same.mjs <folder> [--was origin/develop] [--only cay] [--itself (this branch twice: what the tool itself cannot tell)]
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { Places, here, laid, opened } from './lib.mjs';

const args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d), itself = args.includes('--itself') && args.splice(args.indexOf('--itself'), 1), was = taken('was', 'origin/develop'), only = taken('only', Places.join()).split(','), folder = args[0];
mkdirSync(folder, { recursive: true });
const now = laid(), old = itself ? now : laid({ from: was, to: join(here, 'out-was') });

async function taken_(from, name) {
  const { page, said, close } = await opened({ folder: from, still: true, share: 1 });
  await page.addStyleTag({ content: 'body > *:not(#view){display:none!important}' });
  for (const p of only) {
    await page.evaluate(async (p) => {
      window.share = 0.15;
      await window.goes(p);
      window.share = 1;
      await window.pump();
      await window.pump();
    }, p);
    await page.screenshot({ path: join(folder, `${p}-${name}.png`) });
  }
  if (said.length) console.log(`${name}: ${said.slice(0, 5).join('\n')}`);
  await close();
}
await Promise.all([taken_(old, 'was'), taken_(now, 'now')]);
process.stdout.write(execFileSync('python3', ['-c', `
import sys, numpy as np
from PIL import Image
for p in sys.argv[2].split(','):
  a, b = [np.asarray(Image.open(f'{sys.argv[1]}/{p}-{n}.png').convert('RGB')).astype(float) for n in ('was', 'now')]
  d = np.abs(a - b); m = d.max(axis=2); h, w = [x // 8 * 8 for x in m.shape]
  patch = np.abs((a - b)[:h, :w].reshape(h // 8, 8, w // 8, 8, 3).mean(axis=(1, 3))).max()
  print(f'{p}: mean {d.mean():.2f}, over 8 {100 * (m > 8).mean():.2f}%, largest patch {patch:.1f}')
  Image.fromarray(np.hstack([a, b, np.clip(d * 8, 0, 255)]).astype('uint8')).save(f'{sys.argv[1]}/{p}-same.jpg', quality=92)
`, folder, only.join()], { encoding: 'utf8' }));
