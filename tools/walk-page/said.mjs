// Pictures of somebody saying something, for whoever changes how words look: each view `name:number:metres:round:hour[:line]`, the number of the person, how far the eye stands from their feet, round them in degrees (0 before their face), the hour from 0 (noon) to 1 (dusk) and which of their lines. Says for each how large a capital is, how much of a face the words cover, how many letters leave the picture and the least light of the letters against what is round them. Usage: node tools/walk-page/said.mjs <key> <folder> <view> [<view> ...] [--phone] [--draft (half the size)] [--out made page's folder] [--size 0..3] [--glow 0..2] [--under] [--at seconds].
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
const phone = flag('phone'), draft = flag('draft'), under = flag('under'), out = resolve(taken('out') ?? join(here, 'out')), size = Number(taken('size') ?? 0), glow = Number(taken('glow') ?? 0), late = Number(taken('at') ?? 1.2), [key, folder, ...views] = args;
mkdirSync(folder, { recursive: true });
const wide = draft ? [640, 360] : [1280, 720], at_once = Math.min(3, views.length);
await Promise.all(Array.from({ length: at_once }, (_, i) => told(views.filter((_, k) => k % at_once === i))));

async function told(mine) {
  const { page, said, close } = await opened(out, key, { size: phone ? [390, 844] : wide, phone });
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
  await page.waitForFunction(() => window.townTalk?.now);
  for (const view of mine) {
    const [name, n, far, round, hour, line = '0'] = view.split(':'), facts = await page.evaluate(async ([n, far, round, hour, line, size, glow, under, late]) => {
      const w = window.walk, t = window.townTalk.now, now = hour > 0.7 ? 'dusk' : 'noon', turn = () => new Promise((r) => requestAnimationFrame(r));
      t.lets(true);
      Object.assign(w.state, { t: hour, want: hour, share: 0.3, wakes: null, words: { size, glow, under } });
      Object.assign(w.life, { now, settled: now, all: [...w.life.by[now]] });
      const v = w.life.by[now].find((o) => o.n === n) ?? w.life.by[now][n], first = v.at((Date.now() / 1000) % 86400);
      w.state.held = { eye: [first[0], first[1] + 1.6, first[2] + 2], way: [0, 0, -1], fov: innerHeight > innerWidth ? 76 : 64 };
      for (let i = 0; i < 4; i++) await turn();
      let eye = null;
      t.stops(v, () => eye);
      for (let i = 0; i < 3; i++) await turn();
      const at = v.figure.at, stood = (deg) => {
        const yaw = (v.turn ?? 0) + (deg * Math.PI) / 180, x = at[0] + Math.sin(yaw) * far, z = at[2] + Math.cos(yaw) * far;
        return [x, Math.max(at[1] - 0.6, Math.min(at[1] + 0.6, w.body.floor(x, z, at[1] + 0.7))) + 1.6, z];
      };
      for (let i = 0; i < 300 && w.state.left; i++) await turn();
      for (const c of w.solid.near(at[0], at[2], far + 1)) if (!c.solid) w.drawn.near(c, w.solid);
      const clear = [0, 15, -15, 30, -30, 50, -50, 75, -75, 100, -100, 130, -130, 180].find((d) => {
        const e = stood(round + d);
        return !w.solid.between(e, v.figure.head) && !w.solid.between(e, [v.figure.head[0], at[1] + 0.9, v.figure.head[2]]) && w.body.held(e[0], e[1] - 1.6, e[2]).deep < 0.05;
      });
      eye = stood(round + (clear ?? 0));
      w.body.at = [eye[0], at[1], eye[2]];
      const to = [at[0], at[1] + (v.figure.head[1] - at[1]) * 0.92, at[2]].map((x, i) => x - eye[i]), long = Math.hypot(...to);
      w.state.held = { eye, way: to.map((x) => x / long), fov: innerHeight > innerWidth ? 76 : 64 };
      for (let i = 0; i < 400; i++) {
        await turn();
        if (i > 12 && !w.state.left && !w.drawn.opening) break;
      }
      t.mine = { v, count: 1 };
      const own = t.own(v), s = own[4][line % own[4].length], id = Array.isArray(s) ? s[0] : s;
      t.speaks(t.mine, id);
      for (const x of t.making) x.sound.run();
      for (let i = 0; i < 100 && !t.words.all.some((l) => l.over === null); i++) await turn();
      const l = t.words.all.at(-1);
      l.t = l.words.at(-1).at + late;
      l.lasts = l.t + 60;
      w.state.share = 1;
      for (let i = 0; i < 3; i++) await turn();
      if (!t.words.face) return { text: t.data.lines[id], hides: 0, before: true };
    const seen = await new Promise((done) => {
      const draw = t.words.draw;
      t.words.draw = function (...a) {
        const g = w.drawn.gl, [W, H] = [w.drawn.canvas.width, w.drawn.canvas.height], bare = new Uint8Array(W * H * 4), after = new Uint8Array(W * H * 4);
        g.readPixels(0, 0, W, H, g.RGBA, g.UNSIGNED_BYTE, bare);
        draw.apply(this, a);
        g.readPixels(0, 0, W, H, g.RGBA, g.UNSIGNED_BYTE, after);
        t.words.draw = draw;
        done({ W, H, bare, after, at: t.words.boxes[0] });
      };
    });
    const { against, lightOf } = await import('./words.js'), pen = t.words.pen.getImageData(0, 0, t.words.wide, t.words.deep), light = (from, x, y) => {
      const k = (Math.max(0, Math.min(seen.H - 1, Math.floor(y))) * seen.W + Math.max(0, Math.min(seen.W - 1, Math.floor(x)))) * 4;
      return lightOf(from[k] / 255, from[k + 1] / 255, from[k + 2] / 255);
    }, pairs = [], were = [];
    if (seen.at && !l.behind) for (const [j, row] of l.o.rows.entries()) {
      const { em } = seen.at, asp = seen.W / seen.H, left = l.side > 0 ? seen.at.x - seen.at.w : l.side < 0 ? seen.at.x + seen.at.w - row.wide * em : seen.at.x - (row.wide * em) / 2, base = seen.at.y + seen.at.h - (j * 1.24 + 0.93) * em;
      for (const { i, x } of row.words) {
        const q = l.words[i], E = t.words.em, x0 = q.uv[0] * t.words.wide, y0 = q.uv[1] * t.words.deep, x1 = q.uv[2] * t.words.wide, y1 = q.uv[3] * t.words.deep, X = (px) => (0.5 + (left + (x - 0.85) * em + ((px - x0) / E) * em) / asp) * seen.W, Y = (py) => (0.5 + base + (0.98 + 0.85) * em - ((py - y0) / E) * em) * seen.H, edge = Math.ceil((E / (em * seen.H)) * 1.1), ink = (px, py) => pen.data[(Math.round(py) * t.words.wide + Math.round(px)) * 4];
        for (let py = y0; py < y1; py += E / 24) for (let px = x0; px < x1; px += E / 24) {
          if (ink(px, py) < 250 || [[edge, 0], [-edge, 0], [0, edge], [0, -edge]].some(([a, b]) => ink(px + a, py + b) < 250)) continue;
          const own = light(seen.after, X(px), Y(py));
          for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) for (const r of [0.13, 0.17]) if ([1, 1.2, 1.4].every((k) => ink(px + a * r * E * k, py + b * r * E * k) < 2) && [[edge, 0], [-edge, 0], [0, edge], [0, -edge]].every(([c, d]) => ink(px + a * r * E + c, py + b * r * E + d) < 2)) {
            pairs.push(against(own, light(seen.after, X(px + a * r * E), Y(py + b * r * E))));
            were.push(light(seen.bare, X(px + a * r * E), Y(py + b * r * E)));
          }
        }
      }
    }
    pairs.sort((a, b) => a - b);
    const low = pairs[Math.floor(pairs.length * 0.01)], bright = Math.max(0, ...were);
    return { low, least: pairs[0], many: pairs.length, bright, walled: l.behind, text: t.data.lines[id], boxes: t.words.boxes?.map(({ x, y, w, h, em }) => ({ x, y, w, h, em, high: em * t.words.face.high })), hides: t.words.facesNow?.length };
    }, [Number(n), Number(far), Number(round), Number(hour), Number(line), size, glow, Number(under), late]);
    if (process.env.TIMED) console.log(`${(performance.now() / 1000).toFixed(1)} s`);
    await page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 });
    console.log(`said: ${name}: "${facts.text}" ${(facts.boxes ?? []).map((b) => `a capital ${(b.high * 100).toFixed(1)} in a hundred, at ${b.x.toFixed(2)}, ${b.y.toFixed(2)}, ${(b.w * 2).toFixed(2)} by ${(b.h * 2).toFixed(2)}`).join('; ')}; ${facts.hides} other faces in sight; ${facts.many ? `${facts.low.toFixed(1)} to 1 against what is behind (all but a hundredth of ${facts.many} spots; the least ${facts.least.toFixed(1)}), whose brightest was ${facts.bright.toFixed(2)}` : 'not seen: a wall between'}`);
  }
  if (said.length) console.log(said.join('\n').slice(0, 2000));
  await close();
}
