// Films two and three bodies walking together in a town through the page's own eyes, with the friends' words late and lost as a bad line would have them: each friend is a body that walks the way tools/walk-page/route.mjs finds, says where it is `rate` times a second with a share of that lost, and what the page makes of it is drawn a picture at a time. Prints how the friends moved: the worst step beside their pace, and how far their planted feet slid. Usage: node tools/walk-page/together.mjs <key> <folder> [--rate 5] [--lost 0.25] [--friends 2] [--seconds 10] [--fps 12] [--t 0.5] [--size 960x540] [--from x,y,z] [--to x,z] [--still (numbers only)].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), said_ = (n, usual) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : usual);
const [key, folder] = args, fps = Number(said_('fps', 12)), seconds = Number(said_('seconds', 10)), size = said_('size', '960x540').split('x').map(Number), still = args.includes('--still');
const place = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.find((p) => p.key === key), frames = join(folder, 'frames');
rmSync(frames, { recursive: true, force: true });
mkdirSync(frames, { recursive: true });
const { page, said, close } = await opened(join(here, 'out'), key, { size, phone: size[0] < 600 });
await page.addStyleTag({ content: '#hint,#debug{display:none!important}' });
await page.evaluate(async ({ rate, lost, many, t, to, begin }) => {
  const w = window.walk, { Body } = await import('./body.js'), { Slides } = await import('./manners.js'), { Friend, believed, bounds } = await import('./friends.js');
  w.state.walking = false;
  const from = begin, [x, y, z] = begin ?? w.body.home, look = w.drawn.town.facts.look, a = Math.atan2((to?.[0] ?? look[0]) - x, (to?.[1] ?? look[2]) - z), S = Math.sin(a), C = Math.cos(a), all = [];
  for (let i = 0; i < many; i++) {
    const b = new Body(w.solid, w.body.water);
    b.set(x + S * (1.6 + 0.7 * i) + C * (i ? -0.5 : 0.6), y, z + C * (1.6 + 0.7 * i) - S * (i ? -0.5 : 0.6));
    all.push({ b, f: new Friend(w.folk, [2, 4, 7, 0][i]), next: 0, waves: 0, yaw: a, high: b.at[1], worst: 0, slid: 0 });
  }
  w.state.t = w.state.want = t;
  const { Life } = await import('./life.js'), life = new Life(w.folk, w.drawn.town, new Body(w.solid, w.body.water));
  if (from) {
    w.body.home = [...from];
  }
  let seed = 11, now = 0;
  const chance = () => (seed = (seed * 16807) % 2147483647) / 2147483647, within = bounds(w.drawn.town), eye = new Body(w.solid, w.body.water);
  eye.set(x - S * 1.2, y, z - C * 1.2);
  window.filmed = (dt, draw) => {
    const part = 1 / 60;
    for (let left = dt; left > 1e-6; left -= part) {
      now += part;
      all.forEach((o, i) => {
        const phase = (now + i * 1.7) % 9, pace = now < 0.6 ? 0 : phase < 5 ? 1.4 : phase < 6.6 && i === 0 ? 3.6 : phase > 8 ? 0 : 1.2, turn = a + 0.35 * Math.sin(now * 0.5 + i * 2);
        for (const c of w.solid.near(o.b.at[0], o.b.at[2], 2.5)) if (!c.solid) w.drawn.near(c, w.solid);
        o.b.step(part, Math.sin(turn) * pace * part, Math.cos(turn) * pace * part, false);
        o.yaw = turn + (pace ? 0.3 * Math.sin(now * 1.1 + i) : 1.2 * Math.sin(now * 0.9 + i));
        o.high += (o.b.at[1] - o.high) * (1 - Math.exp(-part * 13));
        if (pace === 0 && !o.greeted) o.greeted = ++o.waves;
        if (pace) o.greeted = 0;
        if (now < o.next) return;
        o.next = now + 1 / rate;
        if (chance() < lost) return;
        const s = believed({ at: [o.b.at[0], o.high, o.b.at[2]], yaw: o.yaw, pitch: 0.1 * Math.sin(now), s: now, doing: o.b.swims ? 'swim' : o.b.stands ? 'walk' : 'air', who: o.f.who, waves: o.waves }, within);
        if (s) o.f.heard(s, now + chance() * 0.03);
      });
      for (const o of all) {
        const was = o.f.at && [...o.f.at], f = o.f.figure;
        if (!o.f.step(now, part)) continue;
        const v = was ? Math.hypot(o.f.at[0] - was[0], o.f.at[2] - was[2]) / part : 0;
        if (now > 2 && o.v !== undefined) o.worst = Math.max(o.worst, Math.abs(v - o.v) / part);
        if (now > 2) o.most = Math.max(o.most ?? 0, v);
        o.v = v;
        f.lay(new Float32Array(400), 0);
        const low = f.feet[0][1] < f.feet[1][1] ? 0 : 1, planted = f.feet[low][1] - f.at[1] < f.frame.joints[4][1] + 0.012;
        if (o.low === low && o.planted && planted && v > 0.3 && now > 2) o.slid += Math.hypot(f.feet[low][0] - o.foot[0], f.feet[low][2] - o.foot[2]);
        if (now > 2) o.gone = (o.gone ?? 0) + v * part;
        o.low = low;
        o.planted = planted;
        o.foot = f.feet[low];
      }
      const mid = all.reduce((m, o) => m.map((v, k) => v + o.b.at[k] / all.length), [0, 0, 0]), dx = mid[0] - eye.at[0], dz = mid[2] - eye.at[2], far = Math.hypot(dx, dz), go = Math.max(0, Math.min(3.5, (far - 3.4) * 2));
      eye.step(part, (dx / far) * go * part, (dz / far) * go * part, false);
      life.hour(t > 0.7 ? 'dusk' : 'noon', eye.at, now + 9000);
      w.figures_ = life.step(part, now + 9000, eye.at, [{ at: eye.at, vel: [0, 0, 0] }, ...all.filter((o) => o.f.at).map((o) => ({ at: o.f.at, vel: o.f.vel }))], 90);
      for (const o of all) {
        const was = o.stoodAt ?? [...o.b.at];
        (o.slides ??= new Slides()).step(o.b, [o.b.at[0], o.b.at[1] + 1.6, o.b.at[2]], [(o.b.at[0] - was[0]) / part, (o.b.at[2] - was[2]) / part], part, life.all, was);
        o.stoodAt = [...o.b.at];
      }
      w.lens = { mid, high: (w.lens?.high ?? eye.at[1]) + (eye.at[1] - (w.lens?.high ?? eye.at[1])) * 0.12 };
    }
    if (!draw) return;
    const { mid, high } = w.lens, e = [eye.at[0], high + 1.6, eye.at[2]], to_ = [mid[0] - e[0], mid[1] + 1 - e[1], mid[2] - e[2]], l = Math.hypot(...to_);
    for (const c of w.solid.near(e[0], e[2], 2.5)) if (!c.solid) w.drawn.near(c, w.solid);
    for (let k = 0; k < 40 && w.drawn.fill(e, 60, w.solid); k++);
    w.drawn.frame({ eye: e, way: to_.map((v) => v / l), fov: innerHeight > innerWidth ? 76 : 60, t, clock: now, still: true, figures: [...all.map((o) => o.f.figure), ...w.figures_] });
  };
  window.measured = () => all.map((o) => ({ pace: o.most.toFixed(2), jerk: o.worst.toFixed(1), slid: (o.slid / o.gone).toFixed(3), gone: o.gone.toFixed(1) }));
}, { rate: Number(said_('rate', 5)), lost: Number(said_('lost', 0.25)), many: Number(said_('friends', 2)), t: Number(said_('t', 0.5)), to: said_('to', '') ? said_('to').split(',').map(Number) : place.walks?.[0], begin: said_('from', '') ? said_('from').split(',').map(Number) : null });
for (let i = 0; i < seconds * fps; i++) {
  await page.evaluate(([dt, draw]) => new Promise((r) => requestAnimationFrame(() => (window.filmed(dt, draw), r()))), [1 / fps, !still]);
  if (!still) await page.screenshot({ path: join(frames, `${String(i).padStart(4, '0')}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
}
console.log('together:', JSON.stringify(await page.evaluate(() => window.measured())));
if (said.length) console.log(said.join('\n').slice(0, 2000));
await close();
if (!still) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(fps), '-i', join(frames, '%04d.jpg'), '-pix_fmt', 'yuv420p', '-crf', '24', join(folder, `${key}.mp4`)]);
