// Films of an arm's length, from the eye: walking straight up to somebody who stands, and standing still while somebody who walks comes. Time goes by the picture, not by the clock, so a slow machine films it as it would be seen. Usage: node tools/walk-page/armfilm.mjs <key> <film.webp> walks|stands [--who n] [--out made page's folder] [--seconds 7] [--hour 0.5].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), who = taken('who'), out = resolve(taken('out') ?? join(here, 'out')), seconds = Number(taken('seconds') ?? 7), hour = Number(taken('hour') ?? 0.5), [key, film, how] = args, frames = mkdtempSync(join(tmpdir(), 'walk-arm-')), Fps = 10;
const { page, said, close } = await opened(out, key, { size: [480, 270] });
await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
const found = await page.evaluate(async ([how, who, hour]) => {
  const w = window.walk, now = hour > 0.7 ? 'dusk' : 'noon', real = window.requestAnimationFrame.bind(window), turn = () => new Promise((r) => real(r));
  let at = performance.now();
  const start = at, day = Date.now();
  performance.now = () => at;
  Date.now = () => day + at - start;
  window.requestAnimationFrame = (f) => real(() => f(at));
  window.passes = async (s) => {
    for (let left = s; left > 1e-6; left -= 0.05) {
      at += Math.min(left, 0.05) * 1000;
      await turn();
      await turn();
    }
  };
  Object.assign(w.state, { t: hour, want: hour, share: 1, wakes: null, held: null });
  Object.assign(w.life, { now, settled: now, all: [...w.life.by[now]] });
  const clock = () => (Date.now() / 1000) % 86400, free = (x, y, z) => {
    for (const c of w.solid.near(x, z, 6)) if (!c.solid) w.drawn.near(c, w.solid);
    const f = w.body.floor(x, z, y + 0.6);
    return Math.abs(f - y) < 0.35 && w.body.held(x, f, z).deep < 0.01 && !w.solid.between([x, f + 1.3, z], [x, f + 1.6, z]) ? f : null;
  };
  for (const v of w.life.by[now].filter((o) => (who === null || o.n === who) && (how === 'walks' ? !o.way && o.kind === 'stand' : o.way && o.kind === 'walk'))) {
    const b = how === 'walks' ? v.stands : v.at(clock() + 6), ahead = how === 'walks' ? null : v.at(clock() + 5), turns = how === 'walks' ? [v.turn, v.turn + 0.5, v.turn - 0.5] : [Math.atan2(ahead[0] - b[0], ahead[2] - b[2])];
    for (const a of turns) {
      const d = how === 'walks' ? 4.2 : 0, x = b[0] + Math.sin(a) * d, z = b[2] + Math.cos(a) * d, y = free(x, b[1], z), from = how === 'walks' ? b : v.at(clock() + 2);
      if (y === null || w.solid.between([x, y + 1.5, z], [from[0], from[1] + 1.3, from[2]])) continue;
      w.body.set(x, y + 0.1, z);
      w.state.high = w.body.at[1];
      w.state.yaw = Math.atan2(from[0] - x, from[2] - z);
      w.state.pitch = -0.04;
      if (how === 'walks') setTimeout(() => {}, 0);
      window.goes = how === 'walks';
      for (let i = 0; i < 80 && (i < 4 || w.state.left); i++) await turn();
      return { n: v.n, at: w.body.at };
    }
  }
  return null;
}, [how, who === undefined ? null : Number(who), hour]);
if (!found) throw new Error('nobody there could be come up to');
let least = 9;
for (let i = 0; i < seconds * Fps; i++) {
  least = Math.min(least, await page.evaluate(async (i) => {
    const w = window.walk;
    if (window.goes && i === 8) w.state.keys.add('KeyW');
    await window.passes(0.1);
    const e = [w.body.at[0], w.state.high + w.state.low, w.body.at[2]];
    return Math.min(9, ...w.life.all.filter((v) => v.figure.head && v.figure.inView).map((v) => Math.hypot(v.figure.head[0] + Math.sin(v.figure.yaw + v.figure.headYaw) * 0.12 - e[0], v.figure.head[1] - 0.06 - e[1], v.figure.head[2] + Math.cos(v.figure.yaw + v.figure.headYaw) * 0.12 - e[2])));
  }, i));
  await page.screenshot({ path: join(frames, `${String(i).padStart(4, '0')}.png`), timeout: 60000 });
}
await close();
execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\na=[Image.open(f).convert("RGB") for f in sys.argv[3:]]\na[0].save(sys.argv[1],save_all=True,append_images=a[1:],duration=int(1000/float(sys.argv[2])),loop=0,quality=62,method=4)', resolve(film), String(Fps), ...readdirSync(frames).sort().map((f) => join(frames, f))]);
rmSync(frames, { recursive: true });
console.log(`armfilm: ${key}, ${how}, number ${found.n}: the nearest face was ${least.toFixed(2)} m from the eye${said.length ? `\n${said.join('\n').slice(0, 500)}` : ''}`);
