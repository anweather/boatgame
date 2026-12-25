// Eleven small trials of one's own body as a player has it: a key held, a hand that turns no faster than a hand does, sixty pictures a second, on the made towns and in the yard (yard.mjs), by the game's numbers of today and by the felt ones (Play/BodyNumbers, Play/BodyFelt). It says each trial in numbers and writes the eye's height and one's pace over time as curves (SVG), and every picture's eye for trials-film.mjs. Usage: node tools/walk-page/trials.mjs <folder> [--only stairs,jetty] [--by today|felt]
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Body, Ladder } from './page/body.js';
import { OwnWalk$, Vector2$ } from './page/rules.js';
import { at3 } from './page/words.js';
import { bodyIn, townOf, way } from './route.mjs';
import { Yard, yard } from './yard.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Dt = 1 / 60, Rad = Math.PI / 180, Turns = 220;
const turnTo = (a, b) => ((((b - a) % 360) + 540) % 360) - 180;

export function drives(body, seconds, hand, rows = [], more = {}) {
  let yaw = body.own.yaw, look = (-body.own.pitch * Math.PI) / 180, t = rows.at(-1)?.t ?? 0, ladder = null;
  for (let i = 0; i < seconds * 60; i++) {
    t += Dt;
    const h = hand(i * Dt, body, rows) ?? {};
    if (h.done) break;
    const wants = h.to ? Math.atan2(h.to[0] - body.at[0], h.to[1] - body.at[2]) / Rad : h.yaw ?? yaw, off = turnTo(yaw, wants);
    yaw += Math.max(-Turns * Dt, Math.min(Turns * Dt, off * Math.min(1, Dt * 12)));
    const forward = h.forward ?? (h.to ? (Math.abs(off) > 70 ? 0 : 1) : 0), heading = [Math.sin(yaw * Rad) * forward, Math.cos(yaw * Rad) * forward];
    body.ready?.();
    body.raft?.step(Dt);
    if (!body.own.diving && body.own.pose < 2 && !body.down) look += Math.max(-3 * Dt, Math.min(3 * Dt, (h.pitch ?? 0) - look));
    const [turned, tilted] = body.turns(yaw * Rad, look);
    yaw = turned / Rad;
    look = tilted;
    const leaps = body.rests(Dt, !!h.rests, !!forward, !!h.runs, !!h.jumps);
    ladder ??= more.ladders && forward ? Ladder.met(more.ladders, body, ...heading) : null;
    let shown = null;
    if (ladder) {
      if (ladder.step(Dt, forward, body, look)) ladder = null;
      shown = body.at[1];
    } else if (!body.down && body.own.pose < 2) {
      const wish = body.strides(Dt, heading, !!h.runs), go = more.bent ? more.bent(body, wish) : wish;
      body.step(Dt, go[0] * Dt, go[1] * Dt, leaps);
    }
    const [x, , z] = body.at, was = rows.at(-1), eye = (shown ?? body.shown) + body.eyes(Dt);
    more.after?.(body, Dt);
    rows.push({ t, x, y: eye, z, feet: body.at[1], yaw: body.own.yaw, pitch: -body.own.pitch, pace: was ? Math.hypot(x - was.x, z - was.z) / Dt : 0, forward, runs: !!h.runs, stands: body.stands, swims: body.swims, under: body.own.under, jumps: !!h.jumps, leapt: body.own.leapt, ladder: !!ladder, pose: body.own.pose });
  }
  return rows;
}

export function follows(path, { runs = false, ahead = 0.9, then = {} } = {}) {
  let k = 0;
  return (t, body) => {
    const [x, , z] = body.at, off = (i) => Math.hypot(path[i][0] - x, path[i][2] - z);
    while (k < path.length - 1 && (off(k) < ahead || (k < path.length - 1 && off(k + 1) < off(k) && Math.abs(path[k][1] - body.at[1]) < 1.2))) k++;
    if (k === path.length - 1 && off(k) < 0.4) return { done: true, ...then };
    return { to: [path[k][0], path[k][2]], runs };
  };
}

const kept = new Map();
async function town(key) {
  if (!kept.has(key)) kept.set(key, await townOf(key));
  return kept.get(key);
}

const Ways = join(here, 'build/trials-ways.json');
function wayOf(name, body, from, to, more) {
  const all = existsSync(Ways) ? JSON.parse(readFileSync(Ways, 'utf8')) : {};
  if (!all[name]) {
    const felt = Body.felt;
    Body.felt = true;
    const found = way(body, from, to, { within: 0.7, up: 1.2, greed: 1.6, most: 80000, ...more });
    Body.felt = felt;
    if (!found.path) throw new Error(`${name}: no way to ${to}; came to ${found.near}`);
    all[name] = found.path.map((p) => p.map((v) => Math.round(v * 1000) / 1000));
    mkdirSync(dirname(Ways), { recursive: true });
    writeFileSync(Ways, JSON.stringify(all));
  }
  return all[name];
}
const starts = (body, at, yaw = 0) => {
  body.back(at);
  body.ready?.();
  body.set(...at);
  Object.assign(body.own, { yaw, bodyYaw: yaw });
  return body;
};
const still = (s) => (t) => (t > s ? { done: true } : {});

export const Trials = {
  async tree() {
    const t = await town('cap-landing'), body = bodyIn(t), from = [...body.home], path = wayOf('tree', body, from, [295.2, 5.8, 169.3]);
    starts(body, from);
    const rows = drives(body, 60, follows(path));
    drives(body, 1, still(0.6), rows);
    return { key: 'cap-landing', rows: drives(body, 40, follows([...path].reverse(), { runs: true }), rows) };
  },
  async tower() {
    const t = await town('greylag'), body = bodyIn(t), l = t.facts.ladders[1], more = { ladders: t.facts.ladders };
    starts(body, l.stand);
    const up = (s, b, rows) => (rows.length > 60 && !rows.at(-1).ladder && b.at[1] > 12 ? { done: true } : { yaw: Math.atan2(l.foot[0] - l.stand[0], l.foot[2] - l.stand[2]) / Rad, forward: 1 });
    const rows = drives(body, 30, up, [], more);
    drives(body, 1, still(0.8), rows, more);
    starts(body, l.top, body.own.yaw);
    return { key: 'greylag', rows: drives(body, 30, (s, b, r) => (s > 1 && !r.at(-1).ladder ? { done: true } : { yaw: Math.atan2(l.head[0] - l.top[0], l.head[2] - l.top[2]) / Rad, forward: 1 }), rows, more) };
  },
  async jetty() {
    const body = yard({ swell: 0.12, tips: 4 }), rows = [];
    for (const late of [-0.12, 0, 0.1]) {
      starts(body, [0, 1, -11], 180);
      let off = null;
      drives(body, 2.6, (t, b) => {
        const past = -14.15 - b.at[2] + 0;
        if (off === null && past > -3.2 * Math.max(0, -late)) off = t + Math.max(0, late);
        return b.aboard ? { yaw: 180 } : { yaw: 180, forward: 1, jumps: off !== null && t >= off && t < off + 0.02 };
      }, rows);
      rows.at(-1).made = !!body.aboard;
      rows.at(-1).jumped = rows.slice(-150).some((r) => r.y > 2.9);
    }
    return { key: 'yard', rows, says: `leapt ${rows.filter((r) => r.jumped).length} of 3 times asked (before the edge, on it, late); on the raft ${rows.filter((r) => r.made).length}` };
  },
  async crowd() {
    const { peopled } = await import('./arm.mjs'), p = await peopled('cap-landing'), { Slides } = await import('./page/manners.js'), { life, town: t } = p, body = bodyIn(t), slides = new Slides();
    Object.assign(life, { now: 'noon', settled: 'noon', all: life.by.noon });
    const spots = life.all.map((v) => v.at(3000)), busy = spots.map((a) => spots.filter((b) => Math.hypot(a[0] - b[0], a[2] - b[2]) < 5 && Math.abs(a[1] - b[1]) < 1).length), middle = spots[busy.indexOf(Math.max(...busy))];
    const path = wayOf('crowd', body, [...body.home], middle, { within: 1.5, up: 1.5 }), end = path.at(-1), from = path.at(-Math.min(path.length, 30)), beyond = wayOf('crowd beyond', body, end, [2 * end[0] - from[0], end[1], 2 * end[2] - from[2]], { within: 3, up: 3 });
    path.push(...beyond);
    starts(body, path[0]);
    let clock = 3000, nearest = 9;
    const shown = [], rows = drives(body, 45, follows(path), [], {
      bent: (b, wish) => (b.stands ? slides.bent(b, 1.6, wish, Dt, life.all) : wish),
      after: (b, dt) => {
        clock += dt;
        for (const f of life.step(dt, clock, [b.at[0], b.at[1] + 1.6, b.at[2]], [{ at: [...b.at], vel: [0, 0, 0], low: 1.6 }], 30)) nearest = Math.min(nearest, Math.hypot(f.at[0] - b.at[0], f.at[2] - b.at[2]));
      },
    });
    return { key: 'cap-landing', rows, clock: 3000, shown, says: `${Math.max(...busy)} people about the middle; the nearest anybody came ${nearest.toFixed(2)} m` };
  },
  async water() {
    const t = await town('cap-landing'), body = bodyIn(t);
    starts(body, [...body.home], 90);
    const rows = drives(body, 5, (s, b) => (b.swims ? { done: true } : { yaw: 90, forward: 1 }));
    drives(body, 45, (s, b) => (b.stands && s > 1 ? { done: true } : { yaw: 0, forward: 1, pitch: s > 3 && s < 5 ? -0.7 : 0, runs: s > 8 }), rows);
    return { key: 'cap-landing', rows: drives(body, 2, () => ({ yaw: 0, forward: 1 }), rows) };
  },
  async pier() {
    const body = yard(), rows = [];
    starts(body, [1.2, 1, -10.5], 180);
    drives(body, 9, (t, b) => ({ yaw: 180, forward: t < 1.4 || t > 5 ? 1 : 0, pitch: t < 2 ? -0.5 : 0, jumps: b.at[2] < -13.5 && b.stands }), rows);
    return { key: 'yard', rows };
  },
  async stairs() {
    const t = await town('cone-landing'), body = bodyIn(t), place = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.find((p) => p.key === 'cone-landing'), [x, z] = place.walks[0], path = wayOf('stairs', body, [...body.home], [x, Math.max(t.heightAt(x, z), 0) + 0.5, z], { within: 1.5, up: 2.4 });
    starts(body, path[0]);
    const rows = drives(body, 60, follows(path));
    drives(body, 1, still(0.4), rows);
    return { key: 'cone-landing', rows: drives(body, 40, follows([...path].reverse(), { runs: true }), rows) };
  },
  async hill() {
    const t = await town('home-hill'), body = bodyIn(t), [x, , z] = body.home, grade = (a, r = 8) => t.heightAt(x + Math.sin(a) * r, z + Math.cos(a) * r) - t.heightAt(x, z);
    let down = 0;
    for (let a = 0; a < 6.28; a += 0.1) if (grade(a) < grade(down)) down = a;
    starts(body, [x, t.heightAt(x, z), z], down / Rad);
    const rows = drives(body, 5, () => ({ yaw: down / Rad, forward: 1, runs: true }));
    return { key: 'home-hill', rows: drives(body, 7, () => ({ yaw: down / Rad + 180, forward: 1, runs: false }), rows) };
  },
  async open() {
    const t = await town('home-hill'), body = bodyIn(t), { own } = body, n = body.numbers, height = (v) => t.heightAt(v.x, v.z), rows = [], [x0, , z0] = body.home;
    let down = 0;
    for (let a = 0; a < 6.28; a += 0.1) if (t.heightAt(x0 + Math.sin(a) * 25, z0 + Math.cos(a) * 25) < t.heightAt(x0 + Math.sin(down) * 25, z0 + Math.cos(down) * 25)) down = a;
    own.at = at3([x0, t.heightAt(x0, z0), z0]);
    let up = 0;
    for (let i = 0; i < 720; i++) {
      const a = i < 360 ? down : down + Math.PI, runs = i < 360, heading = [Math.sin(a), Math.cos(a)];
      own.yaw = a / Rad;
      Object.assign(body, { at: [own.at.x, own.at.y, own.at.z], stands: !own.inAir });
      const wish = body.strides(Dt, heading, runs), step = at3([wish[0] * Dt, 0, wish[1] * Dt]), next = at3([own.at.x + step.x, own.at.y, own.at.z + step.z]);
      const under = OwnWalk$.Goes(n, own, step, next, height(own.at), height(next), false, Object.assign(Vector2$.fresh(), { x: 0, y: 1 }), Dt);
      OwnWalk$.Falls(n, own, under, i % 120 === 60, 0, Dt);
      if (i % 120 === 60 && own.inAir && own.rise > 1) up++;
      Object.assign(body, { at: [own.at.x, own.at.y, own.at.z], swam: false });
      const was = rows.at(-1);
      rows.push({ t: (i + 1) * Dt, x: own.at.x, y: own.at.y + body.eyes(Dt), z: own.at.z, feet: own.at.y, yaw: own.yaw, pitch: 0, pace: was ? Math.hypot(own.at.x - was.x, own.at.z - was.z) / Dt : 0, forward: 1, runs, stands: !own.inAir, swims: false, leapt: own.leapt, pose: 0 });
    }
    return { key: 'home-hill', rows, says: `took ${up} of 6 jumps` };
  },
  async raft() {
    const body = yard({ swell: 0.2, tips: 9 });
    body.boards(body.raft);
    const rows = drives(body, 4, (t) => ({ yaw: 40 * Math.floor(t), forward: t % 1 < 0.6 ? 1 : 0 }));
    body.raft.tipped = [0.1, 0.45];
    drives(body, 1.4, () => ({}), rows);
    body.raft.tipped = null;
    return { key: 'yard', rows: drives(body, 2, () => ({ yaw: 0, forward: 1 }), rows) };
  },
  async poses() {
    const body = yard(), rows = [], once = (a) => (t) => t >= a && t < a + 0.015;
    starts(body, [-2, 1, 4], 90);
    const [sit, lie, hop, again] = [once(1.2), once(2.6), once(5.4), once(6.2)];
    drives(body, 8, (t) => ({ yaw: 90, forward: t < 0.8 || (t > 4.2 && t < 7) ? 1 : 0, runs: t > 4.6, rests: sit(t) || lie(t), jumps: hop(t) || again(t) }), rows);
    body.knock(1.6, [3, 0]);
    return { key: 'yard', rows: drives(body, 3.4, () => ({}), rows) };
  },
};

const smooth = (v, s) => {
  const n = Math.ceil(s * 3), w = Array.from({ length: 2 * n + 1 }, (_, i) => Math.exp(-((i - n) ** 2) / (2 * s * s)));
  return v.map((_, i) => {
    let a = 0, b = 0;
    for (let k = -n; k <= n; k++) if (v[i + k] !== undefined) (a += v[i + k] * w[k + n]), (b += w[k + n]);
    return a / b;
  });
};

export function measured(rows) {
  const y = rows.map((r) => r.y), flat = smooth(y, 7), cuts = new Set(rows.flatMap((r, i) => (i && Math.hypot(r.x - rows[i - 1].x, r.z - rows[i - 1].z) > 0.6 ? [i] : []))), walks = rows.map((r, i) => i > 8 && r.stands && !r.ladder && r.forward && ![...cuts].some((c) => Math.abs(c - i) < 25));
  const rough = y.map((v, i) => v - flat[i]).filter((_, i) => walks[i]), steps = y.map((v, i) => (i && walks[i] && walks[i - 1] ? Math.abs(v - y[i - 1]) : 0)), acc = y.map((v, i) => (i > 1 && walks[i] && walks[i - 1] && walks[i - 2] ? Math.abs(v - 2 * y[i - 1] + y[i - 2]) : 0));
  let flicker = 0, held = 0;
  for (let i = 0; i < rows.length; i++) {
    if (!rows[i].stands && !rows[i].swims && rows[i - 1]?.stands && !rows[i].leapt) {
      const k = rows.findIndex((r, j) => j > i && (r.stands || r.swims));
      if (k > 0 && k - i < 8) flicker++;
    }
    if (rows[i].forward && !rows[i].ladder && i > 30 && rows[i].pose < 2 && rows[i].pace < 0.3) held += Dt;
  }
  const on = rows.findIndex((r) => r.forward), top = Math.max(...rows.slice(on, on + 60).map((r) => r.pace)), full = rows.slice(on).findIndex((r) => r.pace > top * 0.9) * Dt;
  const sorted = [...steps].sort((a, b) => a - b), of = (s, q) => s[Math.floor((s.length - 1) * q)];
  return { seconds: rows.length * Dt, metres: rows.reduce((n, r) => n + (r.pace < 20 ? r.pace * Dt : 0), 0), shake: Math.sqrt(rough.reduce((n, v) => n + v * v, 0) / Math.max(1, rough.length)) * 1000, jump: of(sorted, 0.999) * 1000, jerk: of([...acc].sort((a, b) => a - b), 0.99) * 1000, flicker, held, full };
}

export function curves(name, by) {
  const W = 1200, H = 420, all = Object.values(by).flat(), end = Math.max(...all.map((r) => r.t)), lo = Math.min(...all.map((r) => r.y)), hi = Math.max(...all.map((r) => r.y)), X = (t) => 50 + (t / end) * (W - 70), Y = (v) => 250 - ((v - lo) / (hi - lo || 1)) * 220, P = (v) => 400 - (Math.min(v, 8) / 8) * 120;
  const line = (rows, f, colour, wide) => `<polyline fill="none" stroke="${colour}" stroke-width="${wide}" points="${rows.map((r) => `${X(r.t).toFixed(1)},${f(r).toFixed(1)}`).join(' ')}"/>`;
  const colours = { today: '#b0603a', felt: '#20688f' };
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" font-family="sans-serif" font-size="13"><rect width="${W}" height="${H}" fill="#fff"/><text x="50" y="18">${name}: the eye's height (m, ${lo.toFixed(2)} to ${hi.toFixed(2)}) above, one's pace below (0 to 8 m/s), over ${end.toFixed(0)} s</text>${Object.entries(by).map(([k, rows], i) => `<text x="${W - 160 + i * 70}" y="18" fill="${colours[k]}">${k}</text>${line(rows, (r) => Y(r.y), colours[k], 1.4)}${line(rows, (r) => P(r.pace), colours[k], 1)}`).join('')}</svg>`;
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), only = taken('only')?.split(',') ?? Object.keys(Trials), bys = taken('by')?.split(',') ?? ['today', 'felt'], folder = resolve(args[0] ?? 'trials');
  mkdirSync(folder, { recursive: true });
  for (const name of only) {
    const by = {};
    for (const b of bys) {
      Body.felt = b === 'felt';
      const { key, rows, says = '' } = await Trials[name]();
      by[b] = rows;
      const m = measured(rows);
      console.log(`${name.padEnd(7)} ${b.padEnd(5)} ${m.seconds.toFixed(1)} s, ${m.metres.toFixed(0)} m; the eye shakes ${m.shake.toFixed(1)} mm, at most ${m.jump.toFixed(0)} mm a picture, jerks ${m.jerk.toFixed(1)}; aloft unasked ${m.flicker}; held up ${m.held.toFixed(1)} s; full pace after ${m.full.toFixed(2)} s ${says}`);
      writeFileSync(join(folder, `${name}-${b}.json`), JSON.stringify({ key, rows: rows.map((r) => [r.t, r.x, r.y, r.z, r.yaw, r.pitch, r.feet, r.pace].map((v) => Math.round(v * 1e4) / 1e4)) }));
    }
    writeFileSync(join(folder, `${name}.svg`), curves(name, by));
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
