// Takes the card away from the page in the middle of play, at each of the four places, as a phone does when one looks at something else, gives it back, and holds the picture after against the picture before, of the very same moment: everything must be there again. The smoke and the grass are laid by chance, anew each time, so they are left out of both pictures; --all keeps them. Usage: node tools/web-game/phone/lost.mjs <folder> [--only sea]
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { Places, laid, opened } from './lib.mjs';

const args = process.argv.slice(2), all = args.includes('--all') && args.splice(args.indexOf('--all'), 1), only = args.includes('--only') ? args.splice(args.indexOf('--only'), 2)[1].split(',') : Places, [folder] = args;
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened({ folder: laid(), still: true, share: 1 });
await page.addStyleTag({ content: 'body > *:not(#view){display:none!important}' });
if (!all) await page.evaluate(() => void (window.books.hidden = new Set(['smoke', 'grass'])));
for (const p of only) {
  await page.evaluate(async (p) => {
    window.share = 0.15;
    await window.goes(p);
    window.share = 1;
    await window.pump();
    const { drawn } = window.walk, real = drawn.frame.bind(drawn);
    drawn.frame = (o) => (window.last = o, real(o));
    await window.pump();
    delete drawn.frame;
    window.walk.state.walking = false;
  }, p);
  await page.screenshot({ path: join(folder, `${p}-was.png`) });
  const back = await page.evaluate(async () => {
    const { drawn } = window.walk, { gl, canvas } = drawn, card = gl.getExtension('WEBGL_lose_context'), said = (name) => new Promise((r) => canvas.addEventListener(name, r, { once: true })), before = books.held.size, passes = (ms) => new Promise((r) => {
      const at = setInterval(() => (clearInterval(at), r()), ms);
    });
    books.held.clear();
    const lost = said('webglcontextlost'), given = said('webglcontextrestored');
    card.loseContext();
    await lost;
    await passes(200);
    card.restoreContext();
    await given;
    await passes(1200);
    Object.assign(drawn, { pickedAt: null, paintedAt: -9 });
    for (let i = 0; i < 12; i++) drawn.frame(window.last);
    while (gl.getError());
    drawn.frame(window.last);
    return { error: gl.getError(), before, after: books.held.size, lost: gl.isContextLost(), paint: !!drawn.paint };
  });
  await page.screenshot({ path: join(folder, `${p}-now.png`) });
  await page.evaluate(() => (window.walk.state.walking = true));
  console.log(p, JSON.stringify(back));
}
if (said.length) console.log(`trouble: ${[...new Set(said)].slice(0, 6).join('\n')}`);
await close();
process.stdout.write(execFileSync('python3', ['-c', `
import sys, numpy as np
from PIL import Image
for p in sys.argv[2].split(','):
  a, b = [np.asarray(Image.open(f'{sys.argv[1]}/{p}-{n}.png').convert('RGB')).astype(float) for n in ('was', 'now')]
  d = np.abs(a - b)
  print(f'{p}: mean {d.mean():.2f}, over 8 {100 * (d.max(axis=2) > 8).mean():.2f}%')
  Image.fromarray(np.hstack([a, b, np.clip(d * 8, 0, 255)]).astype('uint8')).save(f'{sys.argv[1]}/{p}-lost.jpg', quality=90)
`, folder, only.join()], { encoding: 'utf8' }));
