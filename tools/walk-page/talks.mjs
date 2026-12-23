// The words of many talks, as sums with nothing drawn: in every made town where somebody lives somebody is spoken to from 1 to 5 metres, all round them, standing, sitting and walking, by day and by night, on a wide screen and on a phone's, and the page's own rules (page/words.js) say where each line stands while people move. Told: how much of the letters something stands before, how much of any face within 12 m the words cover, how many letters leave the picture, the least capital, the least light of a letter against what is behind it over every light a picture can have, and how often a line changed its side. `--before` measures the page as it was until 2026-12-23. Usage: node tools/walk-page/talks.mjs [--many 400] [--only key,key] [--before] [--json].
import { spawn } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { lived, peopled } from './arm.mjs';
import { beatsOf } from './page/talk.js';
import { Contrast, Face, Faces, against, faceOf, inPicture, lastsFor, lies, lightOf, needs, placed, rowsOf, soft, viewOf } from './page/words.js';

const here = dirname(fileURLToPath(import.meta.url)), rand = (seed) => () => (((seed = Math.imul(seed ^ (seed >>> 15), 2246822519) + 0x9e3779b9) >>> 0) % 1e6) / 1e6;
const Wide = { i: 0.3, l: 0.3, "'": 0.25, '.': 0.27, ',': 0.27, t: 0.36, f: 0.34, r: 0.4, j: 0.3, m: 0.86, w: 0.78, M: 0.86, W: 0.95, ' ': 0.27 }, wideOf = (s) => [...s].reduce((n, c) => n + (Wide[c] ?? 0.55), 0);

function basisOf(eye, to) {
  const d = to.map((x, i) => x - eye[i]), l = Math.hypot(...d), f = d.map((x) => x / l), m = Math.hypot(f[0], f[2]) || 1, r = [f[2] / m, 0, -f[0] / m], u = [f[1] * r[2] - f[2] * r[1], f[2] * r[0] - f[0] * r[2], f[0] * r[1] - f[1] * r[0]];
  return { eye, f, r, u: u[1] < 0 ? u.map((x) => -x) : u };
}

function stands(eye, to, people, solid) {
  if (solid.between(eye, to)) return true;
  const d = to.map((x, i) => x - eye[i]), long = d[0] * d[0] + d[1] * d[1] + d[2] * d[2];
  const ball = (c, r) => {
    const u = c.reduce((s, x, i) => s + (x - eye[i]) * d[i], 0) / long;
    return u > 0 && u < 1 && Math.hypot(...c.map((x, i) => eye[i] + d[i] * u - x)) < r;
  };
  return people.some((f) => {
    if (!f.head || Math.hypot(f.at[0] - eye[0], f.at[2] - eye[2]) > 6) return false;
    const face = faceOf(f), hips = [f.at[0], f.head[1] - 0.75, f.at[2]];
    return ball(face, 0.13) || [0.25, 0.45, 0.65].some((k) => ball([0, 1, 2].map((i) => f.head[i] + (hips[i] - f.head[i]) * k), 0.17)) || f.hands.some((h) => ball(h, 0.06));
  });
}

export async function talked(key, many, before = false) {
  const p = await peopled(key), out = { key, talks: 0, frames: 0, letters: 0, hidden: 0, faces: 0, covered: 0, most: 0, left: 0, least: 9, light: 99, lines: 0, sides: 0, slow: 0 };
  if (!p) return out;
  const { life, town } = p, r = rand(key.length * 77 + key.charCodeAt(2)), data = JSON.parse(readFileSync(join(here, 'page', `talk-${key}.json`), 'utf8')), laid = new Float32Array(400), high = JSON.parse(readFileSync(join(here, 'page', `letters-${data.voice}.json`), 'utf8')).high, solid = p.ground.solid;
  for (let n = 0; n < many; n++) {
    const hour = n % 2 ? 'dusk' : 'noon', phone = n % 4 === 3, all = life.by[hour], kinds = [(v) => !v.way && v.kind !== 'sit' && v.kind !== 'floor', (v) => v.kind === 'sit' || v.kind === 'floor', (v) => v.way], fit = all.filter((v) => v.kind !== 'swim' && kinds[n % 3](v)), clock0 = 9000 + n * 61.7;
    const v = (fit.length ? fit : all)[Math.floor(r() * (fit.length || all.length))], base = v.at(clock0), far = 1 + 4 * r();
    Object.assign(life, { now: hour, settled: hour, all });
    for (const o of all) Object.assign(o, { off: [0, 0], gave: [0, 0], given: undefined, eyes: undefined, last: undefined, beat: undefined, behind: 0 });
    let at = null;
    for (let k = 0; k < 24 && !at; k++) {
      const a = ((n * 137.5 + k * 41) * Math.PI) / 180, x = base[0] + Math.sin(a) * far, z = base[2] + Math.cos(a) * far, y = p.floor(x, z, base[1] + 0.8);
      if (Math.abs(y - base[1]) < 1 && p.held(x, y, z).deep < 0.02 && !solid.between([x, y + 1.6, z], [base[0], base[1] + (v.kind === 'floor' ? 0.8 : v.kind === 'sit' ? 1.15 : 1.5), base[2]])) at = [x, y, z];
    }
    if (!at) continue;
    out.talks++;
    const text = data.lines[Math.floor(r() * data.lines.length)], beats = beatsOf(text, data.murmur, 0, n), words = beats.words.map((w) => ({ ...w, wide: wideOf(w.text) })), aspect = phone ? 390 / 844 : 16 / 9, tall = Math.tan(((phone ? 76 : 64) * Math.PI) / 360), l = { words, space: 0.3 }, eye = [at[0], at[1] + 1.6, at[2]], dt = 0.1, lasts = lastsFor(words, beats.seconds), aside = (r() - 0.5) * (phone ? 0.3 : 0.9);
    let side = null, near;
    for (let t = -0.5; t < Math.min(lasts, 7); t += dt) {
      const people = life.step(dt, clock0 + 8 + t, eye, [{ at, vel: [0, 0, 0], low: 1.6 }], Faces + 2);
      for (const f of people) f.lay(laid, 0);
      const f = v.figure;
      if (t < 0 || !f.head) continue;
      const to = faceOf(f), basis = basisOf(eye, [to[0] + Math.cos(f.yaw) * aside, to[1] - 0.1, to[2] - Math.sin(f.yaw) * aside]), view = viewOf(basis, tall, aspect), open = !solid.between(eye, to);
      const faces = people.filter((o) => o !== f && Math.hypot(o.head[0] - eye[0], o.head[2] - eye[2]) < Faces).map((o) => ({ ...view.box(faceOf(o), Face, o.size * 1.12), o })).filter((b) => b.ahead > 0.1 && inPicture(b, aspect));
      const said = words.filter((w) => w.at <= t);
      out.frames++;
      let box, hidden = 0, spots = [];
      if (before) {
        const own = view.of(f.head), ahead = own.ahead, deep = Math.max(0.5, ahead - 0.28), em = 0.104 * (Math.max(deep, 1) / 2.4) ** 0.58, most = phone ? 12.5 : 16.5, whole = words.reduce((s, w) => s + w.wide + 0.3, -0.3), rows = rowsOf(words, words.map((w) => w.wide), 0.3, Math.min(most, Math.max(...words.map((w) => w.wide), (whole / Math.ceil(whole / most)) * 1.09))), half = (Math.min(most, rows.wide) / 2) * em, tallest = (rows.rows.length * 1.22 + 0.2) * em, on = (a) => f.head.reduce((s, x, i) => s + (x - eye[i]) * a[i], 0), wantX = on(basis.r), wantY = on(basis.u) + 0.15 + 0.05 * soft(t / lasts), mostX = Math.max(0, tall * aspect * deep * 0.95 - half), mostY = tall * deep * 0.9 - tallest, clamp = (x, lo, hi) => Math.max(lo, Math.min(hi, x)), x = wantX + clamp(clamp(wantX, -mostX, mostX) - wantX, -0.75, 0.75), y = wantY + clamp(clamp(wantY, -tall * deep * 0.72, mostY) - wantY, -0.62, 0.62), spot = (a, b) => [0, 1, 2].map((k) => eye[k] + basis.f[k] * deep + basis.r[k] * (x + a) + basis.u[k] * (y + b));
        if (near === undefined) {
          const ends = [[0, tallest * 0.5], [-half * 0.95, tallest * 0.2], [half * 0.95, tallest * 0.2], [-half * 0.85, tallest * 0.85], [half * 0.85, tallest * 0.85], [0, tallest]].map(([a, b]) => spot(a, b));
          near = [1, 0.8, 0.62, 0.46, 0.34].find((k) => !ends.some((e) => solid.between(eye, e.map((x, i) => eye[i] + (x - eye[i]) * k)))) ?? 0.34;
        }
        rows.rows.forEach((row, j) => row.words.forEach(({ i, x: from }) => {
          if (words[i].at > t) return;
          [...words[i].text].forEach((_, k) => spots.push([(-row.wide / 2 + from + ((k + 0.5) * words[i].wide) / words[i].text.length) * em, (rows.rows.length - 1 - j) * 1.22 * em + 0.3 * em]));
        }));
        const k = 1 / (2 * tall * deep);
        box = { x: x * k, y: (y + tallest / 2) * k, w: half * k, h: (tallest / 2) * k };
        for (const [a, b] of spots) {
          const s = spot(a, b).map((q, i) => eye[i] + (q - eye[i]) * near);
          if (stands(eye, s, people, solid)) hidden++;
          if (Math.abs((x + a) * k) > aspect / 2 || Math.abs((y + b) * k) > 0.5) out.left++;
        }
        out.letters += spots.length;
        out.least = Math.min(out.least, em * 0.69 * k);
      } else {
        if (!open) continue;
        box = placed(l, { view, figure: f, faces, others: [], high, step: 0 }, dt);
        const many = said.reduce((s, w) => s + w.text.length, 0);
        out.letters += many;
        if (Math.abs(box.x) + box.w > aspect / 2 - 0.0399 || Math.abs(box.y) + box.h > 0.4601) out.left += many;
        out.least = Math.min(out.least, box.em * high);
        const now = Math.sign(l.keeps.x.s) * 2 + l.keeps.y.s;
        if (side !== null && now !== side) out.sides++;
        side = now;
      }
      out.hidden += hidden;
      const shown = said.length / words.length;
      if (!shown) continue;
      for (const b of [...faces, { ...view.box(to, Face, f.size), o: f }]) {
        if (!inPicture(b, aspect) || solid.between(eye, faceOf(b.o))) continue;
        const exact = { x: b.x, y: b.y, w: b.w / (b.o === f ? 1 : 1.12), h: b.h / (b.o === f ? 1 : 1.12) }, part = lies(box, exact) / (4 * exact.w * exact.h);
        out.faces++;
        out.covered += part;
        out.most = Math.max(out.most, part);
      }
    }
    out.lines++;
  }
  return out;
}

export function lights(letter = lightOf(0.955, 0.925 * 0.955, 0.812 * 0.955), step = 0) {
  let least = 99;
  for (let b = 0; b <= 1.0001; b += 0.01) {
    const much = Math.max(needs(b, letter, Contrast[step]), 0.12), after = (b ** (1 / 2.2) * (1 - much) + 0.03 * 0.6 * much) ** 2.2;
    least = Math.min(least, against(letter, after));
  }
  return least;
}

export function summed(all) {
  const s = (k) => all.reduce((n, o) => n + o[k], 0);
  return { talks: s('talks'), moments: s('frames'), hidden: s('hidden') / s('letters'), 'faces covered': s('covered') / s('faces'), 'the most of one face': Math.max(...all.map((o) => o.most)), 'letters out of the picture': s('left') / s('letters'), 'least capital': Math.min(...all.map((o) => o.least)), 'changes of side': s('sides') };
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined), many = Number(taken('many') ?? 400), only = taken('only')?.split(',') ?? lived, before = args.includes('--before');
  if (args.includes('--one')) return void console.log(JSON.stringify(await talked(only[0], many, before)));
  const left = [...only], all = [];
  await Promise.all([0, 1, 2, 3].map(async () => {
    while (left.length) {
      const key = left.shift();
      const said = await new Promise((done) => {
        const c = spawn(process.execPath, [fileURLToPath(import.meta.url), '--one', '--only', key, '--many', String(Math.ceil(many / only.length)), ...(before ? ['--before'] : [])], { stdio: ['ignore', 'pipe', 'inherit'] });
        let text = '';
        c.stdout.on('data', (d) => (text += d));
        c.on('close', () => done(text));
      });
      if (said) all.push(JSON.parse(said));
    }
  }));
  if (args.includes('--json')) return void console.log(JSON.stringify({ ...summed(all), light: lights() }));
  for (const o of all) console.log(`talks: ${o.key}: ${o.talks} talks, hidden ${((100 * o.hidden) / o.letters).toFixed(1)}, faces ${((100 * o.covered) / o.faces).toFixed(2)}, most ${(100 * o.most).toFixed(0)}, out ${((100 * o.left) / o.letters).toFixed(1)}, sides ${o.sides}`);
  console.log('talks: all:', JSON.stringify(summed(all)), before ? '' : `the least light ${lights().toFixed(1)} to 1`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
