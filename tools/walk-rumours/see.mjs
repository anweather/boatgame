// Pictures of the three rumours in a real browser, from eyes held at a second of a moment: a line a view in views.txt (name, place, second, eye, look at, field of view, and what else is held: rows=metres rowed, left=the second the light went), three browsers at once, and one sheet. An eye or a look on the raft is written r:x,y,z, in the raft's own frame; + before a height is above the ground there. Usage: node tools/walk-rumours/see.mjs <folder> [--only name,name] [--size 1280x720] [--phone] [--add "name place second eye look fov"]
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const viewsOf = (text) => text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
  const [name, place, second, eye, look, fov = '64', ...more] = l.trim().split(/\s+/);
  return { name, place, second: Number(second), eye, look, fov: Number(fov), ...Object.fromEntries(more.map((m) => m.split('=')).map(([k, v]) => [k, Number(v)])) };
});

export async function stands(v) {
  const w = window.walk, m = w.rumour, { town } = w.drawn, turn = () => new Promise((r) => requestAnimationFrame(r)), clock = v.clock ?? 5000 + v.second;
  m.held = { second: v.second, clock, rows: v.rows ?? (m.deck ? 0 : undefined), left: v.left ?? null };
  Object.assign(w.state, { held: { eye: [...(w.state.held?.eye ?? w.body.at)], way: [0, 0, 1], fov: v.fov, clock }, wakes: null, share: 0.15 });
  await turn();
  await turn();
  const point = (s) => {
    const raft = s.startsWith('r:'), p = (raft ? s.slice(2) : s).split(','), at = [Number(p[0]), Number(p[1]), Number(p[2])];
    if (raft) return m.deck.pose.out(at);
    return p[1].startsWith('+') ? [at[0], Math.max(town.heightAt(at[0], at[2]), town.facts.water) + at[1], at[2]] : at;
  }, aim = () => {
    const eye = point(v.eye), to = point(v.look).map((c, k) => c - eye[k]), far = Math.hypot(...to);
    w.state.held = { eye, way: to.map((c) => c / far), fov: innerHeight > innerWidth ? Math.max(76, v.fov) : v.fov, clock };
  };
  aim();
  for (let i = 0; i < 260 && town.shapes.some((s) => s.late); i++) await turn();
  for (let i = 0; i < 260; i++) {
    await turn();
    if (i > 8 && !w.state.left && !w.drawn.opening) break;
  }
  aim();
  w.state.share = 1;
  for (let i = 0; i < 4; i++) await turn();
  return w.drawn.counted;
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), phone = args.includes('--phone') && args.splice(args.indexOf('--phone'), 1).length > 0, only = taken('only')?.split(','), added = taken('add'), size = (taken('size') ?? '1280x720').split('x').map(Number), folder = resolve(args[0]);
  mkdirSync(folder, { recursive: true });
  const views = added ? viewsOf(added.replaceAll(';', '\n')) : viewsOf(readFileSync(join(here, 'views.txt'), 'utf8')).filter((v) => !only || only.some((o) => v.name.startsWith(o)));
  await Promise.all([...new Set(views.map((v) => v.place))].map(async (key) => {
    const { page, said, close } = await opened(join(here, 'out'), key, { size: phone ? [390, 844] : size, phone });
    await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
    if (await page.evaluate(() => !!window.walk?.rumour)) for (const v of views.filter((o) => o.place === key)) {
      const f = await page.evaluate(stands, v);
      await page.screenshot({ path: join(folder, `${v.name}.png`), timeout: 60000 });
      console.log(`see: ${v.name}: ${Math.round(f.triangles).toLocaleString('en')} triangles, ${f.draws} draws`);
    }
    if (said.length) console.log(`see: ${key}: ${[...new Set(said)].join('\n').slice(0, 2500)}`);
    await close();
  }));
  execFileSync('python3', ['-c', 'import sys,os\nfrom PIL import Image\na=[Image.open(f).convert("RGB") for f in sys.argv[2:] if os.path.exists(f)];n=min(3,len(a));w=640;a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=max(i.height for i in a)\nc=Image.new("RGB",(w*n,h*((len(a)+n-1)//n)))\nfor k,i in enumerate(a): c.paste(i,(k%n*w,k//n*h))\nc.save(sys.argv[1],quality=88)', join(folder, 'sheet.jpg'), ...views.map((v) => join(folder, `${v.name}.png`))]);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
