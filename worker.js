// The rule at work, off the page's own thread: the game's C# (rules.js) asked for an island's long ages, then for a storm along its longest stream.
import { AgesAsked$, LongAges$, StormGround$, StreamBeds$ } from './rules.js';

const One = 65536, islands = new Map();
let now = null;

export async function told(name) {
  if (islands.has(name)) return islands.get(name);
  const it = await (await fetch(`${name}.json`)).json(), bytes = Uint8Array.from(atob(it.packed), (c) => c.charCodeAt(0));
  const flat = new Uint8Array(await new Response(new Blob([bytes]).stream().pipeThrough(new DecompressionStream('deflate-raw'))).arrayBuffer()), n = it.wide * it.wide;
  it.ground = new Int32Array(n);
  it.holds = new Int32Array(n);
  for (let c = 0; c < n; c++) {
    it.ground[c] = (((flat[c] | (flat[n + c] << 8)) << 16) >> 16) * 655;
    it.holds[c] = flat[2 * n + c];
  }
  islands.set(name, it);
  return it;
}

export function aged(it, { years, soft, east, north }) {
  const a = AgesAsked$.fresh();
  Object.assign(a, { seed: it.seed, wide: it.wide, cell: it.cell, years, soft, ground: it.ground, holds: it.holds });
  a.RainFrom(east, north);
  const ages = LongAges$.make(a), beds = StreamBeds$.make(ages, 12000), island = years > 0 ? beds.Whole() : it.ground.slice();
  let longest = -1;
  beds.all.forEach((b, i) => {
    if (b.into < 0 && (longest < 0 || b.water[b.many - 1] > beds.all[longest].water[beds.all[longest].many - 1])) longest = i;
  });
  return { ages, beds, island, longest };
}

export function digest(it) {
  const { beds, island, longest } = aged(it, { years: 25000, soft: 60000, east: 87, north: 50 }), storm = StormGround$.make(beds, island, longest, 170, StormGround$.Town(beds.all[longest], 130, 1770));
  for (let s = 0; s < 40; s++) storm.Step(StormGround$.Flood(s, 40));
  let sum = 2166136261;
  for (const g of [island, storm.ground]) for (let c = 0; c < g.length; c++) sum = Math.imul(sum ^ g[c], 16777619);
  return sum >>> 0;
}

const metres = (g) => Float32Array.from(g, (v) => v / One);

function seaside(g, wide, step) {
  const off = new Uint16Array(g.length).fill(999), open = [];
  for (let c = 0; c < g.length; c++) {
    const x = c % wide, y = Math.floor(c / wide);
    if (g[c] <= 0 && (x === 0 || y === 0 || x === wide - 1 || y === wide - 1)) {
      off[c] = 0;
      open.push(c);
    }
  }
  for (let k = 0; k < open.length; k++) {
    const c = open[k], x = c % wide;
    for (const o of [x > 0 ? c - 1 : -1, x < wide - 1 ? c + 1 : -1, c - wide, c + wide]) {
      if (o < 0 || o >= g.length || off[o] < 999 || off[c] * step > 70) continue;
      off[o] = g[o] <= 0 && off[c] === 0 ? 0 : off[c] + 1;
      open.push(o);
    }
  }
  return Uint8Array.from(off, (v) => Math.round(255 * Math.max(0, Math.min(1, (64 - v * step) / 20))));
}

function lit(g, wide, step) {
  const n = g.length, light = new Uint8Array(n), way = [-0.62, 0.5], rise = 0.62;
  for (let c = 0; c < n; c++) {
    if (g[c] < -3) {
      light[c] = 255;
      continue;
    }
    const x = c % wide, y = Math.floor(c / wide);
    let most = 0;
    for (let s = 1; s < 70; s += s < 10 ? 1 : 3) {
      const i = Math.round(x + way[0] * s), j = Math.round(y + way[1] * s);
      if (i < 0 || j < 0 || i >= wide || j >= wide) break;
      const over = g[j * wide + i] - g[c] - s * step * 0.796 * rise;
      most = Math.max(most, over / (1.2 + s * step * 0.04));
    }
    light[c] = Math.round(255 * Math.max(0, 1 - most));
  }
  const near = seaside(g, wide, step), both = new Uint8Array(n * 2);
  for (let c = 0; c < n; c++) {
    both[c * 2] = light[c];
    both[c * 2 + 1] = near[c];
  }
  return both;
}

function stormFor(kept) {
  const { beds, island, longest, it } = now, bed = beds.all[longest];
  if (!bed || bed.many < 90) return null;
  const town = StormGround$.Town(bed, kept, it.seed), s = StormGround$.make(beds, island, longest, 170, town), frames = [];
  const level = () => {
    const v = new Float32Array(s.many);
    for (let i = 0; i < s.many; i++) v[i] = s.station[i] <= s.mouth + 7 && Math.abs(s.off[i]) < s.half[s.station[i]] + 1300 ? s.Level(i) / One : -99;
    return v;
  };
  const take = (what) => frames.push({ ...what, ground: metres(s.ground), level: level() });
  take({ minute: 0, high: 0, day: 0 });
  for (let k = 0; k < 40; k++) {
    const high = StormGround$.Flood(k, 40);
    s.Step(high);
    if (k % 2) take({ minute: k + 1, high: high / 256, day: 0 });
  }
  s.Runs(0);
  const cut = s.cutAll / One / 4, bar = s.seaAll / One / 4;
  take({ minute: 41, high: 0.1, day: 0 });
  for (let d = 1; d <= 6; d++) {
    s.Day();
    take({ minute: 41, high: 0, day: d });
  }
  const works = [];
  for (let k = town.from; k <= town.to; k++)
    for (const left of [true, false])
      for (const h of [0, 1]) {
        const a = k - s.first, b = Math.min(a + 1, s.stations - 1), t = h / 2, x = s.stationX[a] + (s.stationX[b] - s.stationX[a]) * t, y = s.stationY[a] + (s.stationY[b] - s.stationY[a]) * t, dx = s.stationX[b] - s.stationX[a], dy = s.stationY[b] - s.stationY[a], l = Math.hypot(dx, dy) || 1, out = (s.half[a] + 60) * (left ? 1 : -1);
        works.push({ station: a, kind: town.KindOf(k, left), stands: town.Stands(k, left, h), x: (x - (dy / l) * out) / 256, y: (y + (dx / l) * out) / 256, ax: dx / l, ay: dy / l, side: left ? 1 : -1 });
      }
  const flowX = new Float32Array(s.many), flowY = new Float32Array(s.many), aside = new Float32Array(s.many), past = new Float32Array(s.many);
  for (let i = 0; i < s.many; i++) {
    const k = s.station[i], a = Math.max(0, k - 1), b = Math.min(s.stations - 1, k + 1), dx = s.stationX[b] - s.stationX[a], dy = s.stationY[b] - s.stationY[a], l = Math.hypot(dx, dy) || 1;
    flowX[i] = dx / l;
    flowY[i] = dy / l;
    past[i] = s.station[i] - s.mouth + s.along[i] / 512;
    aside[i] = Math.max(-30, Math.min(30, s.off[i] / s.half[k]));
  }
  const line = [];
  for (let k = 0; k < s.stations; k++) line.push([s.stationX[k] / 256, s.stationY[k] / 256, s.half[k] / 256, s.bend[k] / 256]);
  return { kept, cut, flowX, flowY, aside, past, bar, frames, works, line, first: s.first, mouth: s.mouth, from: town.from - s.first, to: town.to - s.first, wide: s.wide, tall: s.tall, left: s.left / 256, low: s.low / 256, where: Int32Array.from(s.where), cellX: Int32Array.from(s.cellX), cellY: Int32Array.from(s.cellY) };
}

if (typeof self !== 'undefined' && typeof WorkerGlobalScope !== 'undefined') {
  self.onmessage = async ({ data }) => {
    try {
      if (data.ask === 'ages') {
        const it = await told(data.island), from = performance.now(), got = aged(it, data);
        now = { ...got, it };
        const step = it.cell / 256, before = metres(it.ground), after = metres(got.island), took = performance.now() - from;
        const streams = got.beds.all.map((b) => ({ x: Float32Array.from(b.x, (v) => v / 256), y: Float32Array.from(b.y, (v) => v / 256), bed: metres(b.bed), bank: metres(b.bank), half: Float32Array.from(b.half, (v) => v / 256) }));
        self.postMessage({ told: 'ages', turn: data.turn, title: it.title, wide: it.wide, step, before, after, litBefore: lit(before, it.wide, step), litAfter: lit(after, it.wide, step), streams, longest: got.longest, took });
      } else self.postMessage({ told: 'storm', turn: data.turn, storm: stormFor(data.kept) });
    } catch (e) {
      self.postMessage({ told: 'wrong', words: String(e?.stack ?? e) });
    }
  };
}
