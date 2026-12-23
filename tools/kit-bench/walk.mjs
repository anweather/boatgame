// A filmed walk as numbers: from a take's way over the ground (Meshes/Body.cs), its pace, stays and where the eyes rest, the body's feet and the eye at each frame: started and stopped gently, slower on a stair and in a tight turn, the head turned by a person's easing and never faster than the most degrees a second, a breath of sway with the step; and the light between its hours.
export const Stride = 0.72, Stature = 1.65, MostTurn = 40, Ahead = 3.6;

const mix = (a, b, t) => a + (b - a) * t;
export const ease = (t) => t * t * (3 - 2 * t);
const clamp = (v, lo, hi) => Math.min(hi, Math.max(lo, v));
const wrap = (d) => ((((d + 180) % 360) + 360) % 360) - 180;

export function blurred(values, sigma) {
  const reach = Math.ceil(sigma * 3);
  if (reach < 1) return [...values];
  const weights = Array.from({ length: reach * 2 + 1 }, (_, i) => Math.exp(-((i - reach) ** 2) / (2 * sigma * sigma)));
  return values.map((_, i) => {
    let sum = 0, weight = 0;
    for (let k = -reach; k <= reach; k++) {
      const w = weights[k + reach];
      sum += w * values[clamp(i + k, 0, values.length - 1)];
      weight += w;
    }
    return sum / weight;
  });
}

export function evenly(way, step) {
  const far = [0];
  for (let i = 1; i < way.length; i++) far.push(far[i - 1] + Math.hypot(way[i][0] - way[i - 1][0], way[i][2] - way[i - 1][2]));
  const length = far.at(-1), n = Math.max(1, Math.round(length / step));
  let k = 0;
  const at = (d) => {
    while (k > 0 && far[k] > d) k--;
    while (k < way.length - 2 && far[k + 1] < d) k++;
    const span = far[k + 1] - far[k] || 1, t = clamp((d - far[k]) / span, 0, 1);
    return way[Math.min(k + 1, way.length - 1)].map((v, i) => mix(way[k][i], v, t));
  };
  return { far, length, points: Array.from({ length: n + 1 }, (_, i) => at((length * i) / n)), step: length / n || step };
}

function paced(take, line, marks) {
  const usual = take.pace ?? 1.4, { points, step } = line;
  const speed = points.map((p, i) => {
    const d = i * step;
    let leg = marks.findIndex((m) => m > d + 1e-6);
    if (leg < 0) leg = marks.length - 1;
    let v = take.places[leg]?.pace ?? usual;
    const back = points[Math.max(0, i - Math.round(0.3 / step))], on = points[Math.min(points.length - 1, i + Math.round(0.3 / step))];
    const run = Math.hypot(on[0] - back[0], on[2] - back[2]) || 1, slope = Math.abs(on[1] - back[1]) / run;
    if (!take.free) v *= mix(1, 0.62, clamp((slope - 0.2) / 0.5, 0, 1));
    const a = [p[0] - back[0], p[2] - back[2]], b = [on[0] - p[0], on[2] - p[2]];
    const turn = Math.abs(Math.atan2(a[0] * b[1] - a[1] * b[0], a[0] * b[0] + a[1] * b[1])) / 0.3;
    return Math.min(v, Math.max(0.55, 0.9 / Math.max(turn, 1e-3)));
  });
  const stays = take.places.map((p, i) => ({ d: marks[i], stay: p.stay ?? 0 }));
  const still = new Set(stays.filter((s) => s.stay > 0).map((s) => Math.round(s.d / step)));
  if (!take.rolling) still.add(points.length - 1);
  if (take.standing) still.add(0);
  const most = 1.1;
  for (const i of still) if (speed[i] !== undefined) speed[i] = 0;
  const floor = 0.06;
  for (let i = 1; i < speed.length; i++) speed[i] = Math.min(speed[i], Math.sqrt(speed[i - 1] ** 2 + 2 * most * step));
  for (let i = speed.length - 2; i >= 0; i--) speed[i] = Math.min(speed[i], Math.sqrt(speed[i + 1] ** 2 + 2 * most * step));
  const slow = speed.map((v) => Math.max(v, floor));
  const when = [0];
  const waits = new Map(stays.filter((s) => s.stay > 0).map((s) => [Math.round(s.d / step), s.stay]));
  const leaves = [];
  let t = waits.get(0) ?? 0;
  leaves[0] = t;
  for (let i = 1; i < points.length; i++) {
    t += (2 * step) / (slow[i] + slow[i - 1]);
    when[i] = t;
    t += waits.get(i) ?? 0;
    leaves[i] = t;
  }
  return { when, leaves, slow, seconds: t };
}

export function framed(take, route, fps, looks) {
  const rough = evenly(route.way, 0.03), soft = (take.soft ?? 0.14) / rough.step, eased = [0, 2].map((c) => blurred(rough.points.map((p) => p[c]), soft));
  const line = { ...rough, points: rough.points.map((p, i) => [eased[0][i], p[1], eased[1][i]]) }, high = blurred(line.points.map((p) => p[1]), take.free ? 1 : 0.3 / line.step);
  const marks = route.marks.map((m) => line.far[m]);
  const { when, leaves, slow, seconds } = paced(take, line, marks);
  const last = line.points.length - 1;
  let k = 0;
  const at = (t) => {
    while (k > 0 && when[k] > t) k--;
    while (k < last && when[k + 1] <= t) k++;
    if (k >= last || t <= leaves[k]) return { d: k, still: true };
    return { d: k + clamp((t - leaves[k]) / (when[k + 1] - leaves[k]), 0, 1), still: false };
  };
  const point = (d) => {
    const i = clamp(Math.floor(d), 0, last), j = Math.min(last, i + 1), f = clamp(d - i, 0, 1), a = line.points[i], b = line.points[j];
    return [mix(a[0], b[0], f), mix(high[i], high[j], f), mix(a[2], b[2], f)];
  };
  const tick = 1 / 120, count = Math.max(2, Math.round(seconds / tick) + 1), placeTime = marks.map((d) => when[clamp(Math.round(d / line.step), 0, last)]);
  const wishes = (take.looks ?? []).map((l, i) => {
    const from = Math.floor(l.from ?? 0), part = (l.from ?? 0) - from;
    return { t: mix(placeTime[from], placeTime[Math.min(from + 1, placeTime.length - 1)], part) + (l.after ?? 0), to: l.to ? looks[i] : null, down: l.down ?? 0, turn: l.turn ?? 0 };
  }).sort((a, b) => a.t - b.t);
  const eyeUp = take.stature ?? Stature, yaws = [], pitches = [], places = [];
  for (let i = 0; i < count; i++) {
    const t = i * tick, here = at(t), p = point(here.d), eye = [p[0], p[1] + eyeUp, p[2]];
    places.push({ feet: p, d: here.d * line.step, speed: here.still ? 0 : slow[Math.round(here.d)] });
    const wish = [...wishes].reverse().find((w) => w.t <= t) ?? { to: null, down: 0, turn: 0 };
    let to = wish.to;
    if (!to) {
      const reach = take.ahead ?? Ahead, d = Math.min(last, here.d + reach / line.step), q = point(d), left = (d - here.d) * line.step;
      if (left > 0.35) to = [q[0], q[1] + eyeUp - 0.12 - wish.down * left, q[2]];
    }
    if (!to) {
      yaws.push(yaws.at(-1) ?? 0);
      pitches.push(pitches.at(-1) ?? 0);
      continue;
    }
    const v = to.map((c, j) => c - eye[j]), flat = Math.max(0.05, Math.hypot(v[0], v[2]));
    const yaw = (Math.atan2(v[0], v[2]) * 180) / Math.PI + (wish.to ? 0 : wish.turn), pitch = (Math.atan2(v[1], flat) * 180) / Math.PI;
    yaws.push(yaws.length ? yaws.at(-1) + wrap(yaw - yaws.at(-1)) : yaw);
    pitches.push(clamp(pitch, -60, 62));
  }
  const turned = (wanted, most) => {
    const out = [wanted[0]];
    let speed = 0;
    for (let i = 1; i < wanted.length; i++) {
      const off = wanted[i] - out[i - 1], stop = Math.sign(off) * Math.min(most, Math.sqrt(2 * 55 * Math.abs(off)), Math.abs(off) * 3.2);
      speed += clamp(stop - speed, -90 * tick, 90 * tick);
      speed = clamp(speed, -most, most);
      out.push(out[i - 1] + speed * tick);
    }
    return blurred(out, 0.14 / tick);
  };
  const most = MostTurn - 3, yaw = turned(yaws, most), pitch = turned(pitches, most * 0.7);
  const ways = places.map((p, i) => {
    const a = places[Math.max(0, i - 60)].feet, b = places[Math.min(count - 1, i + 60)].feet;
    return (Math.atan2(b[0] - a[0], b[2] - a[2]) * 180) / Math.PI;
  });
  for (let i = 1; i < count; i++) ways[i] = ways[i - 1] + wrap(ways[i] - ways[i - 1]);
  const heading = blurred(ways, 0.4 / tick), frames = [];
  for (let n = 0; n < Math.round(seconds * fps); n++) {
    const i = Math.min(count - 1, Math.round(n / fps / tick)), { feet, d, speed } = places[i], strong = take.free ? 0 : clamp(speed / 1.4, 0, 1), step = (Math.PI * d) / Stride;
    const sway = take.free ? 0.012 * Math.sin((n / fps) * 1.3) : 0.009 * strong * Math.sin(step), bob = take.free ? 0.018 * Math.sin((n / fps) * 1.05 + 1) : 0.011 * strong * Math.cos(2 * step) + 0.003 * Math.sin((n / fps) * 1.6);
    const y = (yaw[i] * Math.PI) / 180, tilt = ((pitch[i] + (take.free ? 0.35 * Math.sin((n / fps) * 1.05) : 0)) * Math.PI) / 180;
    const eye = [feet[0] + Math.cos(y) * sway, feet[1] + eyeUp + bob, feet[2] - Math.sin(y) * sway];
    frames.push({ t: n / fps, share: n / fps / seconds, feet, eye, yaw: yaw[i], pitch: pitch[i], way: heading[i], at: [eye[0] + Math.sin(y) * Math.cos(tilt), eye[1] + Math.sin(tilt), eye[2] + Math.cos(y) * Math.cos(tilt)] });
  }
  return { frames, seconds, placeTime };
}

export function mostTurn(frames, fps) {
  let most = 0;
  for (let i = 1; i < frames.length; i++) most = Math.max(most, Math.abs(frames[i].yaw - frames[i - 1].yaw) * fps);
  return most;
}

export function lightAt(keys, lights, share) {
  let i = 0;
  while (i + 1 < keys.length && keys[i + 1][0] <= share) i++;
  const a = lights[keys[i][1]], next = keys[i + 1];
  if (!a) throw new Error(`no light ${keys[i][1]}`);
  if (!next) return a;
  const b = lights[next[1]], t = clamp((share - keys[i][0]) / (next[0] - keys[i][0]), 0, 1);
  const both = (x, y) => (Array.isArray(x) ? x.map((v, k) => mix(v, y[k], t)) : mix(x, y, t));
  return Object.fromEntries(Object.keys(a).map((k) => [k, both(a[k], b[k])]));
}

export function joined(takes, fps) {
  const film = [];
  takes.forEach((take, k) => {
    const over = k ? Math.min(Math.round((take.dissolve ?? 0) * fps), take.frames.length, takes[k - 1].frames.length) : 0, from = film.length - over;
    take.frames.forEach((_, i) => {
      const id = take.first + i;
      if (i < over) film[from + i] = { a: film[from + i].a, b: id, share: ease((i + 1) / (over + 1)) };
      else film.push({ a: id });
    });
  });
  return film;
}
