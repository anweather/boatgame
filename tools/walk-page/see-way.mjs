// Pictures of the way up at a person's eyes (page/wayup.js) for whoever makes it: each `name:how high the feet are on the way:turn from the way ahead in degrees:tilt:hour:day`, or `name:x,y,z:x,y,z:hour:day` for an eye and what it looks at; the clouds are given time to gather. Usage: node tools/walk-page/see-way.mjs <sheet.jpg> <view> ... [--out folder] [--across 3] [--size 1280x720] [--each] [--settle 24].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
const each = flag('each'), across = Number(taken('across') ?? 3), size = (taken('size') ?? '960x540').split('x').map(Number), settle = Number(taken('settle') ?? 24), out = resolve(taken('out') ?? join(here, 'out')), [sheet, ...views] = args, folder = each ? dirname(resolve(sheet)) : mkdtempSync(join(tmpdir(), 'see-way-'));
mkdirSync(folder, { recursive: true });

async function seen(mine) {
  const { page, said, close } = await opened(out, 'the-way-up', { size });
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
  for (const view of mine) {
    const began = Date.now(), facts = await page.evaluate(looked, [view.split(':'), settle]);
    await page.screenshot({ path: join(folder, `${view.split(':')[0]}.png`), timeout: 60000 });
    console.log(`see-way: ${view.split(':')[0]}: ${Math.round(facts.triangles).toLocaleString('en')} triangles, ${facts.draws} draws, cloud at ${facts.top.toFixed(0)}, ${((Date.now() - began) / 1000).toFixed(1)} s`);
  }
  if (said.length) console.log(said.join('\n').slice(0, 3000));
  await close();
}

async function looked([[, a, b, c, d, e], settle]) {
  const w = window.walk, { drawn } = w, town = drawn.town, way = town.facts.peak.way, turn = () => new Promise((r) => requestAnimationFrame(r)), eyed = a.includes(','), t = Number(eyed ? c : d), day = eyed ? d : e;
  let eye, to;
  if (eyed) {
    eye = a.split(',').map(Number);
    to = b.split(',').map((v, i) => Number(v) - eye[i]);
  } else {
    let k = 0;
    while (k < way.length - 6 && way[k + 1] < Number(a)) k += 3;
    const p = way.slice(k, k + 3), q = way.slice(k + 3, k + 6), yaw = Math.atan2(q[0] - p[0], q[2] - p[2]) + (Number(b) * Math.PI) / 180, tilt = (Number(c) * Math.PI) / 180;
    eye = [p[0], p[1] + 1.62, p[2]];
    to = [Math.sin(yaw) * Math.cos(tilt), Math.sin(tilt), Math.cos(yaw) * Math.cos(tilt)];
  }
  const far = Math.hypot(...to);
  if (day !== undefined) drawn.peak.day = Number(day);
  if (drawn.heaven) await Promise.race([drawn.heaven.begun, new Promise((r) => setTimeout(r, 60000))]);
  Object.assign(w.state, { held: { eye, way: to.map((v) => v / far), fov: 64 }, t, want: t, share: 0.3 });
  for (let i = 0; i < 300; i++) {
    await turn();
    if (i > 3 && !w.state.left && !drawn.opening) break;
  }
  w.state.share = 1;
  for (let i = 0; i < (drawn.heaven?.shows ? settle : 3); i++) await turn();
  return { ...drawn.counted, top: drawn.peak.top };
}

const at_once = Math.min(3, views.length);
await Promise.all(Array.from({ length: at_once }, (_, i) => seen(views.filter((_, k) => k % at_once === i))));
const files = views.map((v) => join(folder, `${v.split(':')[0]}.png`));
execFileSync('python3', ['-I', '-c', 'import sys\nfrom PIL import Image\nn=int(sys.argv[2]);a=[Image.open(f).convert("RGB") for f in sys.argv[3:]];w=min(1980//min(n,len(a)),a[0].width);a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=a[0].height\nc=Image.new("RGB",(w*min(n,len(a)),h*((len(a)+n-1)//n)))\nfor k,i in enumerate(a): c.paste(i,(k%n*w,k//n*h))\nc.save(sys.argv[1],quality=88)', resolve(sheet), String(across), ...files]);
