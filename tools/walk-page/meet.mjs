// Looks at the people of a made town as one who meets them: six of them, each in other clothes, from three metres at the height of one's eyes, by noon and by dusk, side by side in one sheet a town. Usage: node tools/walk-page/meet.mjs <key> <folder> [--phone (as a phone draws them)] [--many 6] [--near 3 (metres)] [--in (page's folder)].
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : usual), phone = args.includes('--phone'), many = Number(taken('many', 6)), near = Number(taken('near', 3)), [key, folder] = args;
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened(resolve(taken('in', join(here, 'out'))), key, { size: phone ? [390, 560] : [640, 896], phone });
await page.addStyleTag({ content: '#bar,#hint,#debug,#marks,#birds,#found,#finds{display:none!important}' });
const files = [];
for (const hour of ['noon', 'dusk']) {
  for (let i = 0; i < many; i++) {
    const met = await page.evaluate(async ([hour, i, near]) => {
      const w = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r)), t = hour === 'dusk' ? 1 : 0;
      w.state.t = w.state.want = t;
      w.state.share = 1;
      if (i === 0) {
        w.life.settled = null;
        w.life.now = undefined;
        window.met = new Set();
      }
      w.state.held ??= { eye: [...w.body.at], way: [0, 0, 1], fov: 40 };
      await turn();
      await turn();
      const free = (a, b) => {
        for (let u = 0.12; u < 0.95; u += 0.06) {
          const p = a.map((x, c) => x + (b[c] - x) * u);
          if (w.body.held(p[0], p[1] - 1.1, p[2]).deep > 0.02) return false;
        }
        return true;
      };
      for (const strict of [true, false]) {
        for (const v of w.life.all) {
          const b = v.figure.build;
          if (window.met.has(v) || (strict && window.met.has(`b${b}`)) || v.kind === 'swim') continue;
          const at = v.at(performance.now() / 1000), yaw = v.way ? 0 : v.turn;
          for (const c of w.solid.near(at[0], at[2], 5)) w.drawn.near(c, w.solid);
          for (const off of [0.3, -0.5, 1, -1.2, 2.2]) {
            const eye = [at[0] + Math.sin(yaw + off) * near, at[1] + 1.55, at[2] + Math.cos(yaw + off) * near], to = [at[0], at[1] + 1.0, at[2]];
            if (!free(eye, to)) continue;
            window.met.add(v).add(`b${b}`);
            for (let k = 0; k < 40; k++) {
              const a = v.last ?? at, y = v.way ? v.figure.yaw : yaw, tall = v.figure.frame.height * v.figure.size, e = [a[0] + Math.sin(y + off) * near, a[1] + Math.min(1.55, tall * 0.95 + 0.1), a[2] + Math.cos(y + off) * near], d = [a[0] - e[0], a[1] + tall * 0.55 - e[1], a[2] - e[2]], l = Math.hypot(...d);
              w.state.held = { eye: e, way: d.map((x) => x / l), fov: 40 };
              await turn();
              if (k > 3 && !w.state.left && !w.drawn.opening) break;
            }
            return { name: v.figure.frame.name, kind: v.kind, now: w.folk.acts[v.figure.now].name };
          }
        }
      }
      return null;
    }, [hour, i, near]);
    if (!met) break;
    files.push(join(folder, `${key}-${hour}-${i}.png`));
    await page.screenshot({ path: files.at(-1), timeout: 60000 });
    console.log(`meet: ${key} ${hour}: ${met.name}, ${met.kind}: ${met.now}`);
  }
}
if (said.length) console.log(said.join('\n').slice(0, 2000));
await close();
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nn=int(sys.argv[2]);f=sys.argv[3:]\nc=Image.new("RGB",(330*n,2*462))\nfor p in f:\n k=p[:-4].split("-");i=int(k[-1]);c.paste(Image.open(p).convert("RGB").resize((330,462),Image.LANCZOS),(330*i,462*(k[-2]=="dusk")))\nc.save(sys.argv[1],quality=90)', join(folder, `${key}.jpg`), String(many), ...files]);
