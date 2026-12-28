// Pictures of the reef page from the sea bench's own places under the water (its under-views.txt: metres inland of the still water's line, along it, depth under the surface there, way in degrees from inland or toward the sun, pitch, field of view, hour; way may be turtle, large or shoal3 to look at one), several at once, and one sheet of them. Usage: node tools/walk-page/under-see.mjs <folder> [--only name,name] [--size 960x540] [--phone] [--out made page's folder] [--clock seconds] [--add "name inland along depth way pitch fov hour"] [--turns 2 (at once)].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
export const viewsOf = (text) => text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
  const [name, inland, along, depth, way, pitch, fov, hour, clock] = l.trim().split(/\s+/);
  return { name, inland: Number(inland), along: Number(along), depth: Number(depth), way, pitch: Number(pitch), fov: Number(fov), hour: Number(hour), clock: clock ? Number(clock) : null };
});

export async function stands(v) {
  const w = window.walk, { under } = w.drawn, [sx, , sz] = under.said.shore, [ix, iz] = under.said.inland, x = sx + ix * v.inland + iz * v.along, z = sz + iz * v.inland - ix * v.along, turn = () => new Promise((r) => requestAnimationFrame(r)), clock = v.clock ?? 2400;
  Object.assign(w.state, { t: v.hour, want: v.hour, share: 0.12, held: { eye: [x, 0, z], way: [0, 0, 1], fov: 60, clock } });
  for (let i = 0; i < 3; i++) await turn();
  under.step(0, clock);
  under.bubbles = [];
  const eye = [x, under.heightAt(x, z) - v.depth, z], toward = (at) => {
    const d = at.map((c, i) => c - eye[i]), far = Math.hypot(...d);
    return d.map((c) => c / far);
  };
  for (let i = 0; i < 260; i++) under.shoals?.step(0.04, clock - 10.4 + i * 0.04, eye, true);
  if (v.way === 'large') under.slow.passes = { u: 0.5, from: under.said.large.from, to: under.said.large.to };
  const shoal = v.way.startsWith('shoal') ? under.shoals.schools[Number(v.way.slice(5))] : null, at = v.way === 'turtle' ? under.slow.turtleAt(clock).at : v.way === 'large' ? under.slow.largeAt().at : shoal ? [shoal.middle.x, shoal.middle.y, shoal.middle.z] : null;
  const from = w.drawn.basis && Math.atan2(ix, iz), sun = under.sunNow ?? [0, 1, 0], a = v.way === 'sun' ? Math.atan2(sun[0], sun[2]) : v.way === 'away' ? Math.atan2(-sun[0], -sun[2]) : from + (Number(v.way) * Math.PI) / 180, p = (v.pitch * Math.PI) / 180;
  w.state.held = { eye, way: at ? toward(at) : [Math.sin(a) * Math.cos(p), Math.sin(p), Math.cos(a) * Math.cos(p)], fov: v.fov, clock };
  for (let i = 0; i < 400; i++) {
    await turn();
    if (i > 3 && !w.state.left && !under.reef?.waits && !under.reef?.asked) break;
  }
  Object.assign(under, { bubbles: [], sinceUp: 99 });
  if (v.name === 'glow') for (let i = 0; i < 40; i++) {
    under.stirs(0.03, eye, 0.045);
    under.moves(0.03);
  }
  w.state.share = 1;
  for (let i = 0; i < 3; i++) await turn();
  return { ...w.drawn.counted, mode: under.mode, depth: under.depth, bed: under.bedAt(x, z) };
}

async function main() {
  const only = taken('only')?.split(','), size = (taken('size') ?? '960x540').split('x').map(Number), phone = flag('phone'), out = resolve(taken('out') ?? join(here, 'out-under')), clock = taken('clock'), added = taken('add'), at = Number(taken('turns') ?? 2), folder = resolve(args[0]);
  mkdirSync(folder, { recursive: true });
  const views = [...(added ? viewsOf(added.replaceAll(';', '\n')) : []), ...viewsOf(readFileSync(join(here, 'under-views.txt'), 'utf8')).filter((v) => (only ? only.includes(v.name) : !added))];
  await Promise.all(Array.from({ length: Math.min(at, views.length) }, async (_, k) => {
    const { page, said, close } = await opened(out, 'the-reef', { size: phone ? [390, 844] : size, phone });
    await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
    for (const v of views.filter((_, i) => i % at === k)) {
      const f = await page.evaluate(stands, { ...v, clock: clock ? Number(clock) : v.clock });
      await page.screenshot({ path: join(folder, `${v.name}.png`), timeout: 60000 });
      console.log(`under: ${v.name}: ${Math.round(f.triangles).toLocaleString('en')} triangles, ${f.draws} draws, side ${f.mode}, ${f.depth.toFixed(2)} m under, bed ${f.bed.toFixed(1)}`);
    }
    if (said.length) console.log([...new Set(said)].join('\n').slice(0, 3000));
    await close();
  }));
  execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image,ImageDraw\nn=3;a=[Image.open(f).convert("RGB") for f in sys.argv[2:]];w=640;a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=max(i.height for i in a)\nc=Image.new("RGB",(w*min(n,len(a)),h*((len(a)+n-1)//n)))\nd=ImageDraw.Draw(c)\nfor k,i in enumerate(a):\n  c.paste(i,(k%n*w,k//n*h)); d.text((k%n*w+6,k//n*h+4),sys.argv[2+k].split("/")[-1][:-4],fill="white")\nc.save(sys.argv[1],quality=88)', join(folder, 'sheet.jpg'), ...views.map((v) => join(folder, `${v.name}.png`))]);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
