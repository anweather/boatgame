// Pictures the eight people one can be (page/friends.js, Who) for the first page: each stood in a town in a low sun, turned a little, side by side in one strip, pictures/who.jpg. Usage: node tools/walk-page/who.mjs [folder for the pictures it is made of].
import { execFileSync } from 'node:child_process';
import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), folder = process.argv[2] ?? mkdtempSync(join(tmpdir(), 'walk-who-'));
const { page, said, close } = await opened(join(here, 'out'), 'home-village', { size: [360, 480] });
await page.addStyleTag({ content: '#bar,#hint,#debug,#marks,#birds,#found,#finds{display:none!important}' });
const files = [];
for (let i = 0; i < 8; i++) {
  await page.evaluate(async (who) => {
    const w = window.walk, { Friend } = await import('./friends.js'), f = new Friend(w.folk, who), [x, y, z] = w.body.home;
    f.figure.at = [x, y, z];
    f.figure.yaw = 0.35;
    const tall = f.figure.frame.height;
    f.figure.headYaw = -0.2;
    w.state.t = w.state.want = 0.35;
    w.state.figures = [f.figure];
    w.state.held = { eye: [x + 0.15, y + tall * 0.86, z + 1.55], way: [-0.1, -0.13, -1], fov: 34 };
    for (let k = 0; k < 30; k++) {
      await new Promise((r) => requestAnimationFrame(r));
      if (k > 3 && !w.state.left) break;
    }
  }, i);
  files.push(join(folder, `who-${i}.png`));
  await page.screenshot({ path: files.at(-1), timeout: 60000 });
}
if (said.length) console.log(said.join('\n'));
await close();
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nf=sys.argv[2:]\nc=Image.new("RGB",(240*len(f),320))\nfor i,p in enumerate(f): c.paste(Image.open(p).convert("RGB").resize((240,320),Image.LANCZOS),(240*i,0))\nc.save(sys.argv[1],quality=88)', join(here, 'pictures/who.jpg'), ...files]);
console.log(`who: ${files.length} people`);
