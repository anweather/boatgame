// The test ground of a body in a cave: a hall with every kind of passage. West, a roof that comes down till one lies on one's belly, and back through a crawl in water; east, a crack for one's shoulders and a shaft with rungs to a gallery; north, a wall with holds under a balcony, a rope a friend lets down, a shelf only a friend's hand brings one up on to; in the floor a pit with a knotted rope. Says too what can be gripped, where the water, the air, the ropes and the friends are. Usage: node tools/cave-page/hall.mjs (writes page/place.json and page/hall-*.json)
import { writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { clamp, cut, joined, met, noise, passage, room, shaft, skin, slope } from './rock.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const Water = -0.12, Balcony = 3.9, Shelf = 2.7, Pit = [3.6, -1.6], Step = 0.12;

const hall = room([0, 2.5, 0], [7, 3.1, 5.6]);
const low = passage([[-5.6, 0, 0.5, 2.2, 2], [-9, 0, 0.2, 1.6, 1.5], [-11.5, 0, -0.4, 1.4, 0.98], [-13.5, 0, -0.2, 1.3, 0.62], [-15.4, 0, 0.9, 1.4, 0.48], [-16.8, 0, 2.2, 1.8, 1.4], [-18.2, 0, 3.6, 3, 2.4]]);
const wet = passage([[-18, 0, 4.2, 1.8, 1.6], [-16.6, -0.2, 5.5, 1.4, 1], [-14.6, -0.36, 6.3, 1.25, 0.72], [-12, -0.36, 6.5, 1.2, 0.68], [-9.4, -0.3, 5.9, 1.3, 0.85], [-7.2, 0, 4.7, 1.4, 1.5], [-5, 0, 3.3, 1.8, 2]]);
const crack = passage([[5.6, 0, 1, 1.8, 2.6], [8.3, 0, 1.4, 0.8, 2.8], [10.2, 0, 0.7, 0.4, 2.9], [12, 0, 1.2, 0.34, 2.8], [13.8, 0, 0.7, 0.42, 2.6], [15.6, 0, 0, 2.4, 2.5], [17.4, 0, -0.9, 3, 2.6]], 3);
const chimney = shaft(18.2, -2.3, 0.65, 5.7, 0.6);
const gallery = passage([[18.2, 4.6, -2.7, 1.4, 1.9], [16.2, 4.55, -4.6, 1.4, 1.7], [12, 4.4, -5.8, 1.2, 1.32], [8, 4.1, -6.5, 1.15, 1.25], [4.6, Balcony, -6.7, 1.5, 1.8], [2, Balcony, -6.6, 2.7, 2.2], [-3.4, Balcony, -6.5, 2.7, 2.2]], 3);
const shelf = passage([[-5.9, Shelf, -3.3, 2.2, 2], [-8.8, Shelf, -4.3, 2.4, 1.9]], 3);
const pit = shaft(Pit[0], Pit[1], -3.9, 0.6, (s) => 1.05 + 0.35 * (1 - s));
const niche = passage([[Pit[0], -5, Pit[1], 2.2, 1.5], [1.2, -4.9, -2.6, 1, 0.7], [-0.8, -4.8, -3.2, 2, 1.6]]);

function bare(x, y, z) {
  let d = cut(hall(x, y, z), 0.02 - y, 0.35);
  for (const [f, k] of [[low, 0.4], [wet, 0.4], [crack, 0.35], [gallery, 0.3], [shelf, 0.3], [chimney, 0.2], [pit, 0.18]]) d = joined(d, f(x, y, z), k);
  return joined(d, niche(x, y, z), 0.3);
}

export function rock(x, y, z) {
  const d = bare(x, y, z);
  if (Math.abs(d) > 0.6) return d;
  const open = Math.min(hall(x, y, z), gallery(x, y, z), pit(x, y, z)), rough = open < 0.3 ? 1 : 0.42, bed = y * 2.3 + 0.9 * noise(x * 0.23, y * 0.2, z * 0.23) * 2;
  const beds = (Math.abs(bed - Math.floor(bed) - 0.5) * 2 - 0.5) * 0.1, lumps = noise(x * 0.8, y * 0.9, z * 0.8) * 0.2 + noise(x * 2.1, y * 2.6, z * 2.1) * 0.08;
  const e = 0.12, flat = clamp((bare(x, y - e, z) - bare(x, y + e, z)) / (2 * e) * 1.4 - 0.4);
  return d + (beds + lumps) * rough * (1 - 0.72 * flat) + 0.03 * noise(x * 5, y * 5, z * 5) * rough;
}

const holds = [];
const wall = (x, y) => {
  const p = met(rock, [x, y, -3], [0, 0, -1]);
  holds.push({ kind: 'Ledge', at: p, way: [0, 0, 1], wide: 0.24 });
};
for (const [x, y] of [[-1.6, 1.25], [-1.1, 1.5], [-1.7, 1.75], [-1.2, 2.05], [-1.75, 2.35], [-1.3, 2.7], [-0.7, 2.45], [-1.85, 3], [-1.35, 3.3], [-0.8, 3.1], [-2.4, 2.6], [-3, 2.35], [-3.1, 1.9], [-3, 1.45], [-0.3, 1.9], [0, 1.4]]) wall(x, y);

function lump(h) {
  const [x0, y0, z0] = h.at, [wx, , wz] = h.way, sx = wz, sz = -wx;
  return (x, y, z) => {
    const u = (x - x0) * sx + (z - z0) * sz, o = (x - x0) * wx + (z - z0) * wz, v = y - y0 + 0.075 + 0.25 * Math.max(0, 0.1 - o);
    return (Math.hypot(u / (h.wide + 0.09), v / 0.085, (o - 0.01) / 0.15) - 1) * 0.085;
  };
}
const lumps = holds.map((h) => Object.assign(lump(h), { at: h.at }));
export function air(x, y, z) {
  let d = rock(x, y, z);
  if (z < -3.6 && z > -6.4 && x > -4 && x < 1.2 && y > 0.9 && y < 3.7) for (const l of lumps) if (Math.abs(x - l.at[0]) < 0.6 && Math.abs(y - l.at[1]) < 0.4) d = cut(d, -l(x, y, z), 0.05);
  return d;
}

const lip = (x, y, z, wx, wz) => met((a, b, c) => -rock(a, b, c), met(rock, [x, y - 0.12, z], [-wx, 0, -wz]).map((v, i) => v - (i === 1 ? 0 : [wx, 0, wz][i]) * 0.02), [0, 1, 0], 1.2);

function edge(from, to, y, way, many, grips) {
  let last = null;
  for (let i = 0; i <= many; i++) {
    const x = from[0] + ((to[0] - from[0]) * i) / many, z = from[1] + ((to[1] - from[1]) * i) / many, p = lip(x, y, z, ...way);
    if (last) grips.push(['Ledge', ...last, ...p, way[0], 0, way[1]]);
    last = p;
  }
}

export function place() {
  const grips = [], rungs = [], roots = [];
  for (const h of holds) grips.push(['Ledge', h.at[0] - h.wide, h.at[1] + 0.01, h.at[2] + 0.1, h.at[0] + h.wide, h.at[1] + 0.01, h.at[2] + 0.1, 0, 0, 1]);
  edge([-3.4, -3], [2.2, -3], Balcony, [0, 1], 14, grips);
  for (let y = 1.2; y < 4.5; y += 0.36) {
    const z = -2.78;
    rungs.push([17.5, y + 0.03 * Math.sin(y * 9), z, 18.9, y - 0.03 * Math.sin(y * 9), z]);
    grips.push(['Rung', 17.95, y, z, 18.45, y, z, 0, 0, 1]);
  }
  for (let y = -3.7; y < -0.2; y += 0.38) {
    const x = Pit[0] - 0.93 - 0.12 * clamp((-y - 1) / 3);
    rungs.push([x, y + 0.04 * Math.sin(y * 8), Pit[1] - 1.1, x, y - 0.04 * Math.sin(y * 8), Pit[1] + 1.1]);
    grips.push(['Rung', x, y, Pit[1] - 0.24, x, y, Pit[1] + 0.24, 1, 0, 0]);
  }
  for (let i = 0; i < 10; i++) {
    const a = (i / 10) * Math.PI * 2 + 0.2, b = ((i + 1) / 10) * Math.PI * 2 + 0.2, on = (t) => lip(Pit[0], 0, Pit[1], -Math.cos(t), -Math.sin(t)), m = (a + b) / 2;
    grips.push(['Ledge', ...on(a), ...on(b), -Math.cos(m), 0, -Math.sin(m)]);
  }
  for (const [x, z, long, seed] of [[-4.1, 2.6, 2.6, 3], [3.2, 3.4, 3, 5]]) {
    const foot = met(rock, [x, 2.4, z * 0.4], [0, 0, 1]), line = [];
    for (let s = 0; s <= 1.001; s += 1 / 12) {
      const y = 0.7 + long * s, p = met(rock, [x + 0.14 * Math.sin(s * 5 + seed), y, 0.5], [0, 0, 1]);
      line.push([p[0], p[1], Math.min(p[2], foot[2] + 1) - 0.07]);
    }
    roots.push(line);
    for (let i = 0; i + 1 < line.length; i++) grips.push(['Root', ...line[i], ...line[i + 1], 0, 0, -1]);
  }
  const over = lip(1.6, Balcony, -3, 0, 1), rim = lip(Pit[0], 0, Pit[1], -1, 0), roof = met(rock, [-2.6, 2, -0.4], [0, 1, 0]), under = met(rock, [-5, 1.2, -3], [-0.95, 0, -0.1]), high = lip(-4.4, Shelf, -3, 0.96, 0.1);
  const ropes = [
    { tied: [Pit[0] + 2.1, 0.32, Pit[1]], over: [rim[0] - 0.06, rim[1] + 0.03, rim[2]], bends: true, length: 6.6, knotted: true },
    { tied: [1.6, Balcony + 0.95, -6.25], over: [over[0], over[1] + 0.04, over[2] + 0.06], bends: true, length: 2.2, most: 5.6, knotted: false, holder: 1 },
    { tied: [roof[0], roof[1] - 0.02, roof[2]], over: [0, 0, 0], bends: false, length: roof[1] - 0.55, knotted: false },
  ];
  const floor = (x, y, z) => met(rock, [x, y + 0.8, z], [0, -1, 0]);
  return {
    grips, rungs, roots, ropes,
    water: [{ lo: [-17.5, 4.6], hi: [-7.4, 7.6], level: Water }],
    air: [{ at: [12, 1.4, 1], r: 5, way: [0.9, 0.05, 0] }, { at: [18.2, 3, -2.3], r: 2.6, way: [0, 0.8, 0] }, { at: [12, 5, -5.8], r: 6, way: [-0.8, 0, -0.1] }, { at: [-13.5, 0.4, 0], r: 3.4, way: [-0.45, 0, 0] }],
    friends: [{ at: floor(high[0] - 0.5, Shelf, high[2]), look: [1, 0, 0.1], does: 'hand', palm: [high[0] + 0.22, Shelf - 0.5, high[2]], side: [0.96, 0, 0.1], under }, { at: floor(1.6, Balcony, -6.5), look: [0, 0, 1], does: 'rope', rope: 1 }],
    lamps: [[6.3, 0, 2.1], [-6.2, 0, 1.6], [-5.6, 0, 4.4], [-2.6, Balcony, -7.2], [16.4, 0, -1.6], [-18.9, 0, 3.2], [17.4, 4.6, -4.1], [5.4, 0, -2.6], [-3.6, 0, -4.4]].map(([x, y, z]) => floor(x, y, z)),
    torches: [{ at: floor(-0.8, -4.8, -3.2) }],
    start: { at: floor(0.6, 0, 3.6), look: [-0.1, 0.02, -1] },
  };
}

export function made() {
  const { at, tri } = skin(air, [-21, -5.9, -8.9], [21, 6.9, 8.5], Step), many = at.length / 3, normal = new Int8Array(many * 3), shade = new Uint8Array(many * 3), told = place();
  const near = told.grips.filter((g) => g[0] === 'Ledge').map((g) => [(g[1] + g[4]) / 2, (g[2] + g[5]) / 2, (g[3] + g[6]) / 2]);
  for (let i = 0; i < many; i++) {
    const p = [at[i * 3], at[i * 3 + 1], at[i * 3 + 2]], g = slope(air, ...p, 0.05).map((v) => -v);
    let open = 0;
    for (const s of [0.12, 0.3, 0.6, 1.1]) open += clamp(-air(p[0] + g[0] * s, p[1] + g[1] * s, p[2] + g[2] * s) / s) * 0.25;
    g.forEach((v, k) => (normal[i * 3 + k] = Math.round(v * 127)));
    shade[i * 3] = Math.round(255 * clamp(0.12 + open * 1.05));
    shade[i * 3 + 1] = Math.round(255 * clamp(1.25 - Math.min(9, ...near.map((n) => Math.hypot(n[0] - p[0], (n[1] - p[1]) * 1.6, n[2] - p[2]))) / 0.24));
    shade[i * 3 + 2] = Math.round(255 * clamp((Water + 0.16 - p[1]) / 0.12 * (p[0] < -7 ? 1 : 0) + 0.35 * clamp(noise(p[0] * 0.35, p[1] * 0.12, p[2] * 0.35) * 3 - 0.4) + (p[1] < -4 ? 0.7 : 0)));
  }
  return { at, tri, normal, shade, told };
}

export const Unit = 1 / 512;
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const { at, tri, normal, shade, told } = made(), many = at.length / 3, from = [-22, -7, -10], u = new Uint16Array(many * 3), index = new Uint32Array(tri);
  at.forEach((v, i) => (u[i] = Math.round((v - from[i % 3]) / Unit)));
  const bytes = (a) => Buffer.from(a.buffer, a.byteOffset, a.byteLength), all = gzipSync(Buffer.concat([bytes(index), bytes(u), bytes(normal), bytes(shade)]), { level: 9 }), Cut = 660000, cuts = Math.ceil(all.length / Cut);
  writeFileSync(join(here, 'page/place.json'), JSON.stringify({ many, from, unit: Unit, tris: tri.length / 3, cuts, place: told }, (k, v) => (typeof v === 'number' ? Math.round(v * 1e4) / 1e4 : v)).replace(/"unit":[\d.]+/, `"unit":${Unit}`));
  for (let i = 0; i < cuts; i++) writeFileSync(join(here, `page/hall-${i}.json`), JSON.stringify(all.subarray(i * Cut, (i + 1) * Cut).toString('base64')));
  console.log(`${many} corners, ${tri.length / 3} triangles, ${all.length} bytes in ${cuts}; ${told.grips.length} grips`);
}
