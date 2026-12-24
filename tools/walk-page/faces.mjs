// The faces of home's twenty-four and the landfall's twelve (cast/who.json), side by side with their names, to see that nobody has another's. Usage: node tools/walk-page/faces.mjs <picture.jpg> [home|near].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [picture, of = 'home'] = process.argv.slice(2), who = JSON.parse(readFileSync(join(here, 'cast/who.json'), 'utf8'))[of], folder = mkdtempSync(join(tmpdir(), 'walk-faces-')), files = [];
const { page, said, close } = await opened(join(here, 'out'), 'home-village', { size: [1280, 300] });
await page.addStyleTag({ content: '#bar,#hint,#debug,#marks,#birds,#house{display:none!important}' });
for (let row = 0; row * 6 < Object.keys(who).length; row++) {
  await page.evaluate(async ([who, row]) => {
    const w = window.walk, { Villager } = await import('./life.js'), [x, y, z] = [w.body.home[0], w.body.home[1] + 30, w.body.home[2]];
    w.drawn.crowd.only = 0;
    w.state.figures = Object.values(who).slice(row * 6, row * 6 + 6).map((p, i) => {
      const f = new Villager(w.folk, { n: 1, k: 0, l: 0, at: [0, 0, 0], t: 0, z: p.z }, i, p).figure;
      f.does('standing easy', 0.3);
      Object.assign(f, { share: 1, at: [x + (i - 2.5) * 0.52, y + 1.5 - f.frame.eye * f.size, z], yaw: 0.3 });
      return f;
    });
    Object.assign(w.state, { t: 0.3, want: 0.3, held: { eye: [x, y + 1.52, z + 3.4], way: [0, -0.01, -1], fov: 12.5 } });
    for (let k = 0; k < 12; k++) await new Promise((r) => requestAnimationFrame(r));
  }, [who, row]);
  files.push(join(folder, `${row}.png`));
  await page.screenshot({ path: files.at(-1), timeout: 60000 });
}
if (said.length) console.log(said.join('\n').slice(0, 1500));
await close();
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image,ImageDraw\nn=sys.argv[2].split(",")\nf=[Image.open(p).convert("RGB") for p in sys.argv[3:]]\nc=Image.new("RGB",(f[0].width,sum(i.height for i in f)))\ny=0\nd=ImageDraw.Draw(c)\nfor k,i in enumerate(f):\n c.paste(i,(0,y))\n for j,m in enumerate(n[k*6:k*6+6][::-1]): d.text((30+j*212,y+i.height-16),m,fill=(20,10,10))\n y+=i.height\nc.save(sys.argv[1],quality=90)', picture, Object.values(who).map((p) => p.name).join(','), ...files]);
