// The rules of the island cut in two as its page needs them (brief 421): where the walls stand at the water, the wind between them (the game's CutWind, held to its own answers by cut.test.mjs), how high a body stands, how the raft goes and how one walks. No drawing here.
const clamp = (x, a, b) => Math.min(b, Math.max(a, x)), mix = (a, b, t) => a + (b - a) * t;
export const edge = (a, b, x) => {
  const t = clamp((x - a) / (b - a), 0, 1);
  return t * t * (3 - 2 * t);
};
export const Wind = { AlongFrom: 0.2, AlongWhole: 0.62, StillLeft: 0.1, LeastSqueezed: 1.12, MostSqueezed: 1.55, WideMouth: 34, Soft: 7, TongueLong: 300, DrawnInLong: 70, Spreads: 0.17, FallsEvery: 46, FallsRuns: 15, WarnsFor: 4, FallHalf: 24, FallStrength: 0.75, FallsAt: 1.6, FallsWhole: 3, SwellLeft: 0.06 };
export const Raft = { sails: 1.35, against: -0.5, drifts: 0.55, rows: 0.95, turns: 0.42, half: 2.5, long: 4.4, gathers: 0.35 };
export const Body = { eye: 1.65, walks: 2.4, runs: 5.2, swims: 1.1, scramble: 0.45, grade: 1.5, jumps: 4.4, falls: 9.8, floats: 1.25 };

export function isleOf(facts, bin) {
  const blob = (name, Kind) => new Kind(bin, facts[name][0], facts[name][1]), high = blob('high', Uint16Array), stands = blob('stands', Uint16Array), cut = blob('cut', Float32Array);
  const { half, along, across, longHalf, deepest, highest } = facts, real = (k) => (k / 65535) * (highest + deepest) - deepest;
  const inCut = (x, z) => [x * across[0] + z * across[1], x * along[0] + z * along[1]], at = (u, v) => [across[0] * u + along[0] * v, across[1] * u + along[1] * v];
  const line = (v, which) => {
    const k = clamp((v - facts.line.from) / facts.line.step, 0, facts.line.n - 1.001), i = Math.floor(k);
    return mix(cut[4 * i + which], cut[4 * i + 4 + which], k - i);
  };
  const mid = (v) => line(v, 0), grid = (map, g, x, z) => {
    const u = clamp((x + half) / g.step, 0, g.n - 1.001), v = clamp((z + half) / g.step, 0, g.n - 1.001), i = Math.floor(u), j = Math.floor(v), k = j * g.n + i;
    return { q: [real(map[k]), real(map[k + 1]), real(map[k + g.n]), real(map[k + g.n + 1])], a: u - i, b: v - j };
  };
  const ground = (x, z) => {
    if (Math.max(Math.abs(x), Math.abs(z)) > half - 2) return -deepest;
    const { q, a, b } = grid(high, facts.ground, x, z);
    return mix(mix(q[0], q[1], a), mix(q[2], q[3], a), b);
  };
  const stood = (x, z) => {
    if (Math.max(Math.abs(x), Math.abs(z)) > half - 2) return -deepest;
    const { q, a, b } = grid(stands, facts.stand, x, z), near = q[(b > 0.5 ? 2 : 0) + (a > 0.5 ? 1 : 0)];
    let sum = 0, all = 0;
    [(1 - a) * (1 - b), a * (1 - b), (1 - a) * b, a * b].forEach((w, k) => {
      if (Math.abs(q[k] - near) > 2.2) return;
      sum += w * q[k];
      all += w;
    });
    return all > 0 ? sum / all : near;
  };
  return { facts, high, stands, cut, blob, inCut, at, mid, line, ground, stood, half, longHalf };
}

export function windOf(isle) {
  const W = Wind, { along, falls } = isle.facts, L = isle.longHalf, size = (w) => Math.hypot(w[0], w[1]);
  const wide = (v) => isle.line(clamp(v, -L, L), 3), squeezed = (v) => clamp(Math.sqrt(W.WideMouth / wide(v)), W.LeastSqueezed, W.MostSqueezed);
  const leans = (w) => w[0] * along[0] + w[1] * along[1], share = (w) => (size(w) < 1e-4 ? 0 : edge(W.AlongFrom, W.AlongWhole, Math.abs(leans(w)) / size(w)));
  const wayAt = (v) => {
    const a = isle.at(isle.mid(v + 4), v + 4), b = isle.at(isle.mid(v - 4), v - 4), x = a[0] - b[0], z = a[1] - b[1], l = Math.hypot(x, z);
    return [x / l, z / l];
  };
  const inside = (u, v, w) => {
    const past = Math.abs(v) - L, broad = wide(v) + W.Soft + W.Spreads * Math.max(0, past), s = 1 - edge(broad - W.Soft, broad + W.Soft, Math.abs(u - isle.mid(v)));
    return past <= 0 ? s : s * share(w) * (1 - edge(0, leans(w) * v > 0 ? W.TongueLong : W.DrawnInLong, past));
  };
  const fallNow = (w, now) => {
    const strong = edge(W.FallsAt, W.FallsWhole, size(w)), slot = Math.floor(now / W.FallsEvery), own = falls[((slot % falls.length) + falls.length) % falls.length], t = now - slot * W.FallsEvery - own[0] * (W.FallsEvery - W.FallsRuns);
    if (strong <= 0 || t <= 0 || t >= W.FallsRuns) return { v: 0, gust: 0, dark: 0 };
    return { v: (2 * own[1] - 1) * 0.85 * L, gust: strong * edge(W.WarnsFor, W.WarnsFor + 1.5, t) * (1 - edge(W.FallsRuns - 4, W.FallsRuns, t)), dark: strong * edge(0, 1, t) };
  };
  const fallen = (v, w, now) => {
    const f = fallNow(w, now), near = Math.abs(v) > L ? 0 : 1 - edge(0.5 * W.FallHalf, W.FallHalf, Math.abs(v - f.v));
    return { gust: f.gust * near, dark: f.dark * near };
  };
  const at = (x, z, w, now) => {
    const [u, v] = isle.inCut(x, z), s = inside(u, v, w);
    if (s <= 0) return [...w];
    const a = share(w), way = wayAt(clamp(v, -L, L)), runs = Math.sign(leans(w)) * size(w) * squeezed(v) * a, still = W.StillLeft * (1 - a) + ((1 - a) * fallen(v, w, now).gust * W.FallStrength);
    return [0, 1].map((k) => mix(w[k], w[k] * still + way[k] * runs, s));
  };
  const swell = (x, z, w) => {
    const [u, v] = isle.inCut(x, z);
    if (Math.abs(u - isle.mid(v)) > wide(v) + 20 || Math.abs(v) > L || size(w) < 1e-4) return 1;
    const goes = leans(w) / size(w);
    return Math.max(W.SwellLeft, edge(W.AlongFrom, W.AlongWhole, Math.abs(goes)) * (1 - edge(0, L, Math.abs(v + Math.sign(goes) * L))));
  };
  return { at, share, fallen, fallNow, swell, squeezed, inside, leans, wide };
}

export function floats(isle, x, z) {
  const [u, v] = isle.inCut(x, z), off = u - isle.mid(v);
  if (Math.abs(v) < isle.longHalf && Math.abs(off) < 90 && (off > isle.line(v, 1) - 0.4 || -off > isle.line(v, 2) - 0.4)) return isle.ground(x, z) < -0.55 && isle.stood(x, z) < 0.2;
  return isle.ground(x, z) < -0.55 && (Math.abs(v) < isle.longHalf && Math.abs(off) < 40 ? true : isle.stood(x, z) < 0.2);
}

const corners = (raft) => {
  const s = Math.sin(raft.yaw), c = Math.cos(raft.yaw);
  return [[0, 1], [0, -1], [1, 0.6], [-1, 0.6], [1, -0.6], [-1, -0.6]].map(([a, b]) => [raft.x + a * Raft.half * c + b * Raft.long * s, raft.z - a * Raft.half * s + b * Raft.long * c]);
};

export const raftFits = (isle, raft) => corners(raft).every(([x, z]) => floats(isle, x, z));

export function sailed(isle, wind, raft, hands, open, now, dt) {
  const here = wind.at(raft.x, raft.z, open, now), way = [Math.sin(raft.yaw), Math.cos(raft.yaw)], strong = Math.hypot(...here), with_ = strong > 1e-3 ? (here[0] * way[0] + here[1] * way[1]) / strong : 0;
  const push = raft.sail ? strong * (with_ > -0.2 ? Raft.sails * (0.25 + 0.75 * Math.max(with_, 0)) * edge(-0.2, 0.25, with_) : Raft.against * -with_) : 0;
  const goes = [0, 1].map((k) => way[k] * (push + Raft.rows * hands.row) + here[k] * Raft.drifts * (raft.sail ? 0.3 : 1));
  const takes = 1 - Math.exp(-Raft.gathers * dt), next = { ...raft, vx: mix(raft.vx, goes[0], takes), vz: mix(raft.vz, goes[1], takes), wind: here, strong };
  const speed = Math.hypot(next.vx, next.vz);
  next.yaw += hands.turn * Raft.turns * (0.45 + 0.55 * Math.min(speed, 1)) * dt;
  if (!raftFits(isle, next) && raftFits(isle, raft)) next.yaw = raft.yaw;
  const tried = [[next.vx, next.vz], [next.vx, 0], [0, next.vz], [way[0] * (next.vx * way[0] + next.vz * way[1]), way[1] * (next.vx * way[0] + next.vz * way[1])]];
  for (const [vx, vz] of tried) {
    const moved = { ...next, x: raft.x + vx * dt, z: raft.z + vz * dt };
    if (raftFits(isle, moved) || !raftFits(isle, raft)) return { ...moved, touched: vx !== next.vx || vz !== next.vz };
  }
  const [u, v] = isle.inCut(raft.x, raft.z), back = Math.abs(v) < isle.longHalf + 60 ? isle.at(isle.mid(v) - u, 0) : [raft.x, raft.z], l = Math.hypot(...back) || 1, off = { ...next, x: raft.x + (back[0] / l) * dt * 0.5, z: raft.z + (back[1] / l) * dt * 0.5, vx: next.vx * 0.3, vz: next.vz * 0.3, touched: true };
  return raftFits(isle, off) ? off : { ...next, x: raft.x, z: raft.z, vx: 0, vz: 0, touched: true };
}

export function walked(isle, body, hands, dt) {
  const s = Math.sin(body.yaw), c = Math.cos(body.yaw), l = Math.max(1, Math.hypot(hands.x, hands.z)), wet = body.swims, pace = wet ? Body.swims : hands.runs ? Body.runs : Body.walks;
  const dx = ((hands.x * c + hands.z * s) / l) * pace * dt, dz = ((hands.z * c - hands.x * s) / l) * pace * dt, next = { ...body };
  const from = Math.max(body.y, -Body.floats), steps = (x, z) => {
    const to = Math.max(isle.stood(x, z), -Body.floats), run = Math.hypot(x - body.x, z - body.z);
    return to - from <= Math.max(Body.scramble, Body.grade * run) + (body.up > 0 || !body.down ? Math.max(0, body.y - from) : 0);
  };
  for (const [x, z] of [[dx, dz], [dx, 0], [0, dz], [dx * 0.7 + dz * 0.5, dz * 0.7 - dx * 0.5], [dx * 0.7 - dz * 0.5, dz * 0.7 + dx * 0.5]]) {
    if (x * x + z * z < 1e-12 || !steps(body.x + x, body.z + z)) continue;
    next.x += x;
    next.z += z;
    break;
  }
  const floor = isle.stood(next.x, next.z), stands = Math.max(floor, -Body.floats);
  next.up = body.up - Body.falls * dt;
  if (hands.jumps && body.down) next.up = Body.jumps;
  next.y = body.y + next.up * dt;
  next.down = false;
  if (next.y <= stands || (body.down && next.up <= 0 && body.y - stands < 0.6)) {
    next.y = mix(body.y, stands, stands > body.y ? 1 - Math.exp(-14 * dt) : 1);
    if (stands - next.y > 0.5) next.y = stands - 0.5;
    next.up = 0;
    next.down = true;
  }
  next.swims = floor < -Body.floats + 0.05 && next.y < -0.5;
  return next;
}
