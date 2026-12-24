// Pictures of a made place from eyes given on the line, in one sheet, for whoever makes it: each `name:x,y,z:x,y,z:hour`, an eye, what it looks at and the hour from 0 (noon) to 1 (dusk), or e600, the evening's second where a place has one; a y that begins with + is above the ground or water there, n8,x,y,z is that far from the feet of the person whose number is 8, and @ is where one begins there, or looks. Usage: node tools/walk-page/see.mjs <key> <sheet.jpg> <view> [<view> ...] [--phone] [--across 3] [--out made page's folder] [--shared seconds (that moment of the shared clock)] [--each (each picture beside the sheet too)] [--draft (half the size)] [--size 1600x900].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
const phone = flag('phone'), draft = flag('draft'), each = flag('each'), across = Number(taken('across') ?? (phone ? 5 : 3)), shared = taken('shared'), size = taken('size')?.split('x').map(Number), out = resolve(taken('out') ?? join(here, 'out')), [key, sheet, ...views] = args, folder = each ? dirname(resolve(sheet)) : mkdtempSync(join(tmpdir(), 'walk-see-'));
const files = views.map((v) => join(folder, `${v.split(':')[0]}.png`));

async function seen(mine) {
  const { page, said, close } = await opened(out, key, { size: phone ? [390, 844] : size ? size : draft ? [640, 360] : [1280, 720], phone });
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
  for (const view of mine) {
    const [name, eye, at, hour = '0.5'] = view.split(':'), facts = await page.evaluate(looked, [eye, at, hour, shared]);
    await page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 });
    console.log(`see: ${name}: ${Math.round(facts.triangles).toLocaleString('en')} triangles, ${facts.draws} draws`);
  }
  if (said.length) console.log(said.join('\n').slice(0, 2000));
  await close();
}

async function looked([eye, at, hour, shared]) {
  const { hourIn } = await import('./evening.js'), late = hour.startsWith('e') ? Number(hour.slice(1)) : undefined, t = late === undefined ? Number(hour) : hourIn(window.walk.drawn.town.facts.sets, late);
  window.walk.state.heldAt = late;
  const w = window.walk, town = w.drawn.town, point = (s) => {
    if (s === '@') return town.facts.look.map((v) => v ?? 3);
    if (s.startsWith('n')) {
      const [n, ...off] = s.slice(1).split(',').map(Number);
      const v = w.life.by[t > 0.7 ? 'dusk' : 'noon'].find((o) => o.n === n), at = v.at((Date.now() / 1000) % 86400);
      return at.map((c, i) => c + (off[i] ?? 0));
    }
    const [x, y, z] = s.split(',');
    return [Number(x), y.startsWith('+') ? Math.max(town.heightAt(Number(x), Number(z)), town.facts.water) + Number(y) : Number(y), Number(z)];
  };
  if (shared) Date.now = () => Number(shared) * 1000;
  const e = eye === '@' ? [w.body.at[0], w.body.at[1] + 1.6, w.body.at[2]] : point(eye), to = point(at).map((v, i) => v - e[i]), far = Math.hypot(...to), turn = () => new Promise((r) => requestAnimationFrame(r));
  Object.assign(w.state, { held: { eye: e, way: to.map((v) => v / far), fov: innerHeight > innerWidth ? 76 : 64 }, t, want: t, share: 0.15 });
  const grown = w.drawn.flora?.leaves;
  for (let i = 0; i < 400 && (town.shapes.some((s) => s.late) || (grown && Object.keys(grown.sheets).length < grown.kept.sheets.size)); i++) await turn();
  if (w.life) {
    const now = t > 0.7 ? 'dusk' : 'noon';
    Object.assign(w.life, { now, settled: now, all: [...w.life.by[now]] });
  }
  for (let i = 0; i < 300; i++) {
    await turn();
    if (i > 3 && !w.state.left && !w.drawn.opening) break;
  }
  w.state.share = 1;
  for (let i = 0; i < 3; i++) await turn();
  return w.drawn.counted;
}

const at_once = Math.min(3, views.length);
await Promise.all(Array.from({ length: at_once }, (_, i) => seen(views.filter((_, k) => k % at_once === i))));
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nn=int(sys.argv[2]);a=[Image.open(f).convert("RGB") for f in sys.argv[3:]];w=min(1980//min(n,len(a)),a[0].width);a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=a[0].height\nc=Image.new("RGB",(w*min(n,len(a)),h*((len(a)+n-1)//n)))\nfor k,i in enumerate(a): c.paste(i,(k%n*w,k//n*h))\nc.save(sys.argv[1],quality=86)', resolve(sheet), String(across), ...files]);
if (!each) rmSync(folder, { recursive: true });
