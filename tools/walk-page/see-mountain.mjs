// Pictures of the one mountain from eyes in the world's metres (page/mountain.js: Zero says where each piece stands), each `name:piece:x,y,z:x,y,z:hour[:down]`, where the piece is the one whose eye it is (way, hanging or crown; its own metres when the numbers begin with ~) and down how far the hoist hangs. Usage: node tools/walk-page/see-mountain.mjs <folder> <view> [<view> ...] [--size 960x540] [--at_once 3] [--clouds (waits for the great clouds) | --light (they never come)] [--out made page's folder].
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
const light = flag('light'), clouds = flag('clouds'), size = (taken('size') ?? '960x540').split('x').map(Number), many = Number(taken('at_once') ?? 3), out = resolve(taken('out') ?? join(here, 'out')), [folder, ...views] = args;
mkdirSync(folder, { recursive: true });

async function looked([name, piece, eye, at, hour, down, clouds]) {
  const w = window.walk, m = w.mountain, key = { way: 'the-way-up', hanging: 'peak-hanging', crown: 'peak-crown' }[piece], p = m.of(key), zero = m.at(p), turn = () => new Promise((r) => requestAnimationFrame(r)), began = Date.now();
  const point = (s) => (s.startsWith('~') ? s.slice(1).split(',').map(Number) : s.split(',').map((v, i) => Number(v) - zero[i])), e = point(eye), to = point(at).map((v, i) => v - e[i]), far = Math.hypot(...to);
  if (m.here !== p) w.goes({ way: 'quay', hanging: 'bench', crown: 'crown' }[piece]);
  Object.assign(w.state, { held: { eye: e, way: to.map((v) => v / far), fov: 64, down: Number(down ?? 0) }, t: Number(hour), want: Number(hour), share: 0.15 });
  for (let i = 0; i < 260 && Date.now() - began < 40000; i++) {
    await turn();
    if (i > 5 && !w.state.left && !w.drawn.opening) break;
  }
  w.state.share = 1;
  if (clouds) for (let i = 0; i < 26 && Date.now() - began < 70000; i++) await turn();
  for (let i = 0; i < 3; i++) await turn();
  return `${name}: ${Math.round(w.drawn.counted.triangles).toLocaleString('en')} triangles, ${w.drawn.counted.draws} draws, left ${w.state.left}, ${((Date.now() - began) / 1000).toFixed(0)} s, great clouds ${!!m.heaven?.shows}`;
}

async function seen(mine) {
  const { page, said, close } = await opened(out, 'the-way-up', { size, light, great: clouds });
  await page.waitForFunction(() => window.walk?.mountain?.whole, null, { timeout: 90000 }).catch((e) => said.push(e.message));
  if (clouds) await page.waitForFunction(() => window.walk.mountain.heaven?.ready && (window.walk.mountain.heaven.much = window.walk.mountain.heaven.clouds.come = 1), null, { timeout: 90000 }).catch((e) => said.push(e.message));
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
  for (const v of mine) {
    const [name, piece, eye, at, hour = '0.4', down] = v.split(':');
    console.log(await page.evaluate(looked, [name, piece, eye, at, hour, down, clouds]).catch((e) => `${name}: ${e.message.slice(0, 600)}`));
    await page.evaluate(() => (window.walk.state.walking = false));
    await page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 });
    await page.evaluate(() => (window.walk.state.walking = true));
  }
  if (said.length) console.log([...new Set(said)].join('\n').slice(0, 2500));
  await close();
}

await Promise.all(Array.from({ length: Math.min(many, views.length) }, (_, i) => seen(views.filter((_, k) => k % many === i))));
