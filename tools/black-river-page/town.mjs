// The city in the cave as one sees it over its lake from the raft: its own page's shapes with the light its maker laid into them (branch pages/hollow, or a folder of its files), made coarse by how far each lies from the raft's way, turned into this page's metres, and cut open where the river comes out. Writes build/town.bin and build/town.json. Usage: node tools/black-river-page/town.mjs [--from <folder>].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), from = args.includes('--from') ? args[args.indexOf('--from') + 1] : null;
if (!from) execFileSync('git', ['fetch', '-q', 'origin', 'pages/hollow'], { cwd: root });
const read = (name) => (from ? readFileSync(join(from, name), 'utf8') : execFileSync('git', ['show', `FETCH_HEAD:${name}`], { cwd: root, encoding: 'utf8', maxBuffer: 1e8 }));
const said = JSON.parse(read('told.json')), bytes = gunzipSync(Buffer.concat(Array.from({ length: said.sent.shapes }, (_, i) => Buffer.from(JSON.parse(read(`shapes-${i}.json`)), 'base64'))));
const Stride = 28, D = Math.SQRT1_2, n = said.corners, logged = (v) => (v ? 2 ** (v / 12.75 - 14) : 0), Way = [[-31, -100], [-34, -72], [-22, -40], [-24, -10], [-40, 22]], Size = 32;
const off = (x, y, z) => Math.min(...Way.slice(1).map(([bx, bz], i) => {
  const [ax, az] = Way[i], dx = bx - ax, dz = bz - az, t = Math.max(0, Math.min(1, ((x - ax) * dx + (z - az) * dz) / (dx * dx + dz * dz)));
  return Math.hypot(x - ax - dx * t, y - 1.6, z - az - dz * t);
}));
const turned = (x, z) => [309.5 + (x + 108 + z + 58) * D, 50 + (z + 58 - x - 108) * D];
const river = [[299, -55.5], [311, -48], [320, -42], [326, -38.6], [334, -34], [340, -30]], opened = (x, y, z) => y < 6.5 && x < 342 && river.slice(1).some(([bx, bz], i) => {
  const [ax, az] = river[i], dx = bx - ax, dz = bz - az, t = Math.max(0, Math.min(1, ((x - ax) * dx + (z - az) * dz) / (dx * dx + dz * dz)));
  return Math.hypot(x - ax - dx * t, z - az - dz * t) < 4.6 + 3.4 * ((i + t) / 5) && y < 5.4 + 1.6 * ((i + t) / 5);
}) || (y > 27 && y < 41 && x < 321 && Math.abs(z - 50) < 9);
const cells = new Map(), whole = new Map();
let first = 0, o = n * Stride, kept = 0, was = 0;
const chunkOf = (x, y, z) => {
  const k = `${Math.floor(x / Size)} ${Math.floor(y / Size)} ${Math.floor(z / Size)}`;
  let c = cells.get(k);
  if (!c) cells.set(k, (c = { lo: [x, y, z].map((v) => Math.floor(v / Size) * Size - 4), corners: new Map(), sums: [], tris: [] }));
  return c;
};
for (const [layer, count, ends, x0, y0, z0, unit, , , , square] of said.cells) {
  const at = (k, i) => bytes[k * n + first + i], told_ = square !== undefined, places = [0, 2, 4].map((k) => {
    let sum = 0;
    return Uint16Array.from({ length: count }, (_, i) => {
      const v = at(k, i) | (at(k + 1, i) << 8);
      return (sum = told_ ? (sum + ((v >>> 1) ^ -(v & 1))) & 65535 : v);
    });
  }), small = (v) => (v > 127 ? v - 256 : v) / 127, tri = new Uint16Array(ends);
  for (let i = 0, w = 0; i < ends; i++) {
    let v = 0, by = 0, b;
    do {
      b = bytes[o++];
      v |= (b & 127) << by;
      by += 7;
    } while (b & 128);
    w += (v >>> 1) ^ -(v & 1);
    tri[i] = w;
  }
  const own = Array.from({ length: count }, (_, i) => {
    const x = x0 + places[0][i] * unit, y = y0 + places[1][i] * unit, z = z0 + places[2][i] * unit, look = said.looks[at(6, i)], tint = at(7, i) / 255, m = logged(at(15, i));
    const flow = said.looks[1].c, base = look.name === 'rock' ? look.c.map((v, k) => v + (flow[k] - v) * Math.min(1, tint * 2)) : look.c.map((v) => v * (0.75 + 0.5 * tint)), lit = [12, 13, 14].map((k) => (at(k, i) / 255) * m), open = at(11, i) / 255;
    const colour = look.kind === 9 ? look.c.map((v) => v * look.glows * 0.6) : base.map((v, k) => v * (lit[k] + 0.0006 * open));
    return { x, y, z, colour, skip: look.kind === 6 || look.kind === 12, size: Math.max(0.2, off(x, y, z) * (layer === 0 ? 0.0125 : 0.0078)) };
  });
  for (let t = 0; t < ends; t += 3) {
    const p = [own[tri[t]], own[tri[t + 1]], own[tri[t + 2]]];
    was++;
    if (layer === 5 || p.some((q) => q.skip)) continue;
    const mx = (p[0].x + p[1].x + p[2].x) / 3, my = (p[0].y + p[1].y + p[2].y) / 3, mz = (p[0].z + p[1].z + p[2].z) / 3, [tx, tz] = turned(mx, mz);
    if (opened(tx, my, tz) || my < -2.2 || mx > 60 && mz < -70) continue;
    const c = chunkOf(tx, my, tz), ids = p.map((q) => {
      const s = 2 ** (Math.round(Math.log2(q.size) * 2) / 2), key = `${Math.round(q.x / s)} ${Math.round(q.y / s)} ${Math.round(q.z / s)} ${s.toFixed(2)}`;
      let id = c.corners.get(key);
      if (id === undefined) {
        id = c.sums.length;
        c.corners.set(key, id);
        if (!whole.has(key)) whole.set(key, { x: 0, y: 0, z: 0, c: [0, 0, 0], n: 0 });
        c.sums.push(whole.get(key));
      }
      const m = c.sums[id], [qx, qz] = turned(q.x, q.z);
      m.x += qx;
      m.y += q.y;
      m.z += qz;
      m.n++;
      for (let k = 0; k < 3; k++) m.c[k] += q.colour[k];
      return id;
    });
    if (ids[0] === ids[1] || ids[1] === ids[2] || ids[0] === ids[2]) continue;
    c.tris.push(ids);
  }
  first += count;
}
const out = [], told = [];
for (const c of cells.values()) {
  const once = new Set(), tris = c.tris.filter((t) => {
    const k = [...t].sort((a, b) => a - b).join();
    return !once.has(k) && once.add(k);
  });
  if (!tris.length || c.sums.length > 65000) {
    if (c.sums.length > 65000) throw new Error(`too many corners in one square: ${c.sums.length}`);
    continue;
  }
  const used = [...new Set(tris.flat())], now = new Map(used.map((v, i) => [v, i])), corners = Buffer.alloc(used.length * 12), ends = Buffer.alloc(tris.length * 6), grain = (Size + 8) / 65000;
  used.forEach((v, i) => {
    const m = c.sums[v], colour = m.c.map((k) => k / m.n), most = Math.max(...colour, 1e-6);
    [m.x, m.y, m.z].forEach((k, a) => corners.writeUInt16LE(Math.max(0, Math.min(65535, Math.round((k / m.n - c.lo[a]) / grain))), i * 12 + a * 2));
    colour.forEach((k, a) => (corners[i * 12 + 6 + a] = Math.round(Math.sqrt(k / most) * 255)));
    corners[i * 12 + 9] = Math.max(0, Math.min(255, Math.round(((Math.log2(most) + 13) / 16) * 255)));
  });
  tris.flat().forEach((v, i) => ends.writeUInt16LE(now.get(v), i * 2));
  kept += tris.length;
  out.push(corners, ends, Buffer.alloc((4 - ((corners.length + ends.length) % 4)) % 4));
  told.push([...c.lo, used.length, tris.length * 3]);
}
const lamps = said.lamps.filter(([x, y, z]) => !(x > 60 && z < -70)).map(([x, y, z, , strong]) => {
  const [a, b] = turned(x, z);
  return [a, y, b, Math.min(1.5, 0.45 + 4 * (strong || 0.05))].map((v) => Math.round(v * 100) / 100);
});
mkdirSync(join(here, 'build'), { recursive: true });
writeFileSync(join(here, 'build/town.bin'), Buffer.concat(out));
writeFileSync(join(here, 'build/town.json'), JSON.stringify({ grain: (Size + 8) / 65000, size: Size, chunks: told, lamps }));
console.log(`the town: ${was} triangles, ${kept} kept, ${told.length} squares, ${(Buffer.concat(out).length / 1e6).toFixed(1)} MB, ${lamps.length} lamps`);
