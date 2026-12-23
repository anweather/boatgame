// Pictures a town's outfits alone, stood in a row in the home village in a low sun: every one of its builds whole, near and plain, as people.js draws them, and its face from close by. Usage: node tools/walk-page/dress.mjs <city, or none for the ten builds of every town> <picture.jpg> [--act "walking"] [--hour 0.35] [--face].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : usual), [city, picture] = args, folder = mkdtempSync(join(tmpdir(), 'walk-dress-')), face = args.includes('--face');
const { page, said, close } = await opened(join(here, 'out'), 'home-village', { size: [1280, 640] });
await page.addStyleTag({ content: '#bar,#hint,#debug,#marks,#birds,#found,#finds{display:none!important}' });
const parts = city === 'none' ? 0 : readdirSync(join(here, 'people', city)).length, files = [];
for (const level of face ? [0] : [0, 1, 2]) {
  await page.evaluate(async ([city, parts, level, act, hour, face]) => {
    const w = window.walk, { Figure } = await import('./people.js'), folk = (window.dressed ??= parts ? await w.folk.joined(city, parts) : w.folk), first = parts ? w.folk.builds.length : 0, [x, y, z] = [w.body.home[0], w.body.home[1] + 30, w.body.home[2]], wide = face ? 0.62 : 0.95;
    w.drawn.peopled(folk);
    const list = folk.builds.slice(first).map((b, i) => {
      const row = folk.looks.find((l) => l.build === first + i), f = new Figure(folk, first + i, (row ?? b).wears, { hat: true });
      f.does(act, 0.3);
      f.share = 1;
      f.at = [x + (i - 3.5) * wide, y + (face ? 1.62 - b.height : 0), z];
      f.yaw = 0.35;
      return f;
    });
    w.state.t = w.state.want = hour;
    w.state.figures = list;
    w.drawn.crowd.only = level;
    w.state.held = { eye: [x, y + (face ? 1.5 : 1.15), z + (face ? 3.4 : 6.2)], way: [0, face ? 0 : -0.03, -1], fov: face ? 16 : 22 };
    for (let k = 0; k < 30; k++) {
      await new Promise((r) => requestAnimationFrame(r));
      if (k > 4 && !w.state.left) break;
    }
  }, [city, parts, level, taken('act', 'standing easy'), Number(taken('hour', 0.35)), face]);
  files.push(join(folder, `${level}.png`));
  await page.screenshot({ path: files.at(-1), timeout: 60000 });
}
if (said.length) console.log(said.join('\n').slice(0, 2000));
await close();
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nf=[Image.open(p).convert("RGB") for p in sys.argv[2:]]\nc=Image.new("RGB",(f[0].width,sum(i.height for i in f)))\ny=0\nfor i in f: c.paste(i,(0,y));y+=i.height\nc.save(sys.argv[1],quality=90)', picture, ...files]);
