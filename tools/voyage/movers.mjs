// What moves by itself in a town that stands still: the corners of chosen looks shifted each frame (cloth that sways from its hung edge, birds that fly on, a whole mesh between two kept ones), written as patches reel.c lays into the mesh.
import { spawnSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const Floats = 8;

function pieces(first, count, triangles) {
  const parent = new Map(), find = (v) => {
    let r = v;
    while (parent.get(r) !== r) r = parent.get(r);
    while (parent.get(v) !== r) [v, r] = [parent.get(v), (parent.set(v, r), r)];
    return r;
  };
  for (let i = first; i < first + count; i += 3) {
    const t = [triangles[i], triangles[i + 1], triangles[i + 2]];
    for (const v of t) if (!parent.has(v)) parent.set(v, v);
    parent.set(find(t[0]), find(t[1]));
    parent.set(find(t[1]), find(t[2]));
  }
  const all = new Map();
  for (const v of parent.keys()) {
    const r = find(v);
    if (!all.has(r)) all.set(r, []);
    all.get(r).push(v);
  }
  return [...all.values()];
}

function welded(groups, vertices, near) {
  const cells = new Map(), key = (v) => [0, 1, 2].map((c) => Math.round(vertices[v * Floats + c] / near)).join(','), parent = groups.map((_, i) => i);
  const find = (i) => (parent[i] === i ? i : (parent[i] = find(parent[i])));
  groups.forEach((g, i) => g.forEach((v) => {
    const k = key(v);
    if (cells.has(k)) parent[find(i)] = find(cells.get(k));
    else cells.set(k, i);
  }));
  const out = new Map();
  groups.forEach((g, i) => out.set(find(i), [...(out.get(find(i)) ?? []), ...g]));
  return [...out.values()];
}

function runs(vertices, moved, touched) {
  const order = [...touched].sort((a, b) => a - b), parts = [];
  for (let i = 0; i < order.length;) {
    let j = i;
    while (j + 1 < order.length && order[j + 1] - order[j] < 16) j++;
    const first = order[i], count = order[j] - first + 1, head = Buffer.alloc(8);
    head.writeUInt32LE(first, 0);
    head.writeUInt32LE(count, 4);
    parts.push(head, Buffer.from(moved.buffer.slice(moved.byteOffset + first * Floats * 4, moved.byteOffset + (first + count) * Floats * 4)));
    i = j + 1;
  }
  return Buffer.concat(parts);
}

const read = (folder, file, Kind) => {
  const raw = readFileSync(join(folder, file));
  return new Kind(raw.buffer.slice(raw.byteOffset, raw.byteOffset + raw.byteLength));
};

export function flock(groups, vertices) {
  const middle = (g) => [0, 1, 2].map((c) => g.reduce((a, v) => a + vertices[v * Floats + c], 0) / g.length), wide = (g, c) => Math.max(...g.map((v) => vertices[v * Floats + c])) - Math.min(...g.map((v) => vertices[v * Floats + c]));
  const parts = groups.filter((g) => g.length < 80 && Math.max(wide(g, 0), wide(g, 1), wide(g, 2)) < 1.6).map((g) => ({ g, at: middle(g) })), cells = new Map(), cell = (p) => p.map((v) => Math.floor(v / 1.2));
  parts.forEach((p) => {
    const k = cell(p.at).join();
    cells.set(k, [...(cells.get(k) ?? []), p]);
  });
  const birds = [], taken = new Set();
  for (const p of parts) {
    if (taken.has(p)) continue;
    const [x, y, z] = cell(p.at), near = [];
    for (let i = -1; i < 2; i++) for (let j = -1; j < 2; j++) for (let k = -1; k < 2; k++) for (const q of cells.get([x + i, y + j, z + k].join()) ?? []) if (!taken.has(q) && Math.hypot(...q.at.map((v, c) => v - p.at[c])) < 1.15) near.push(q);
    near.forEach((q) => taken.add(q));
    if (near.length < 3 || near.length > 14) continue;
    birds.push({ g: near.flatMap((q) => q.g), beak: near.filter((q) => q.g.yolk).map((q) => q.at)[0] });
  }
  return birds;
}

export function morph(m, folder, vertices, triangles) {
  const near = m.near, many = triangles.length / 3, chosen = [];
  for (let i = 0; i < many; i++) {
    const v = triangles[i * 3] * Floats;
    if (Math.hypot(vertices[v] - near[0], vertices[v + 2] - near[1]) < near[2]) chosen.push(i);
  }
  const soups = m.times.map((time, k) => {
    const to = join(folder, `at${k}`);
    mkdirSync(to, { recursive: true });
    const r = spawnSync('dotnet', [process.env.VOYAGE_MESHES, to, ...m.asked, `time=${time}`], { encoding: 'utf8' });
    if (r.status) throw new Error(r.stderr);
    const v = read(to, 'vertices.bin', Float32Array), t = read(to, 'triangles.bin', Uint32Array), soup = new Float32Array(chosen.length * 3 * Floats);
    if (t.length !== triangles.length) throw new Error(`the mesh at ${time} has other triangles: ${t.length} for ${triangles.length}`);
    chosen.forEach((i, n) => {
      for (let c = 0; c < 3; c++) soup.set(v.subarray(t[i * 3 + c] * Floats, (t[i * 3 + c] + 1) * Floats), (n * 3 + c) * Floats);
    });
    rmSync(to, { recursive: true });
    return soup;
  });
  const first = vertices.length / Floats, whole = new Float32Array(vertices.length + soups[0].length);
  whole.set(vertices);
  whole.set(soups[0], vertices.length);
  chosen.forEach((i, n) => {
    for (let c = 0; c < 3; c++) triangles[i * 3 + c] = first + n * 3 + c;
  });
  writeFileSync(join(folder, 'vertices.bin'), Buffer.from(whole.buffer));
  writeFileSync(join(folder, 'triangles.bin'), Buffer.from(triangles.buffer));
  console.log(`voyage: ${chosen.length} triangles change through ${soups.length} moments`);
  return (n, share) => {
    const at = Math.min(soups.length - 1.0001, share * (soups.length - 1)), i = Math.floor(at), f = at - i, a = soups[i], b = soups[i + 1], out = new Float32Array(a.length), head = Buffer.alloc(8);
    for (let k = 0; k < a.length; k++) out[k] = a[k] + (b[k] - a[k]) * f;
    head.writeUInt32LE(first, 0);
    head.writeUInt32LE(a.length / Floats, 4);
    writeFileSync(join(folder, 'patch', `${String(n).padStart(6, '0')}.bin`), Buffer.concat([head, Buffer.from(out.buffer)]));
  };
}

export function movers(shot, kit, folder) {
  if (!shot.moves) return () => {};
  const vertices = read(folder, 'vertices.bin', Float32Array), triangles = read(folder, 'triangles.bin', Uint32Array), changed = shot.moves.find((m) => m.kind === 'morph');
  if (changed) {
    const lay = morph(changed, folder, vertices, triangles);
    return (n) => lay(n, shot.frames > 1 ? n / (shot.frames - 1) : 0);
  }
  const moved = Float32Array.from(vertices), touched = new Set(), all = kit.things.flatMap((t) => t.skins);
  const jobs = shot.moves.flatMap((m) => {
    const near = m.near ? (g) => Math.hypot(vertices[g[0] * Floats] - m.near[0], vertices[g[0] * Floats + 2] - m.near[1]) < m.near[2] : () => true;
    if (m.kind === 'fly') {
      const parts = all.filter((s) => new RegExp(m.look).test(s.look)).flatMap((s) => welded(pieces(s.first, s.count, triangles), vertices, 0.01).map((g) => Object.assign(g, { yolk: s.look.includes('yolk') })));
      const birds = flock(parts.filter((g) => (m.box ?? []).every(([lo, hi], c) => vertices[g[0] * Floats + c] > lo && vertices[g[0] * Floats + c] < hi)), vertices).filter((b) => b.beak);
      const middleOf = (g) => [0, 1, 2].map((c) => g.reduce((a, v) => a + vertices[v * Floats + c], 0) / g.length), aloft = birds.filter(({ g, beak }) => {
        const body = middleOf(g);
        return Math.abs(beak[1] - body[1]) < 0.2 && Math.hypot(beak[0] - body[0], beak[2] - body[2]) > 0.22 && g.length > 60;
      }).sort((a, b) => vertices[a.g[0] * Floats + 2] - vertices[b.g[0] * Floats + 2]);
      aloft.forEach(({ g }) => g.forEach((v) => touched.add(v)));
      console.log(`voyage: ${aloft.length} birds fly of ${birds.length} there`);
      return aloft.map(({ g, beak }, i) => {
        const body = middleOf(g), on = [beak[0] - body[0], beak[2] - body[2]], far = Math.hypot(...on) || 1;
        return { m, g, i, lo: body, hi: body, mid: body, on: on.map((v) => v / far), seed: (i * 0.61803) % 1 };
      });
    }
    const groups = welded(all.filter((s) => new RegExp(m.look).test(s.look)).flatMap((s) => pieces(s.first, s.count, triangles)), vertices, m.weld ?? 0.01).filter(near);
    groups.forEach((g) => g.forEach((v) => touched.add(v)));
    console.log(`voyage: ${groups.length} things move like ${m.kind} (${m.look})`);
    return groups.map((g, i) => {
      const of = (c) => g.map((v) => vertices[v * Floats + c]), lo = [0, 1, 2].map((c) => of(c).reduce((a, b) => Math.min(a, b))), hi = [0, 1, 2].map((c) => of(c).reduce((a, b) => Math.max(a, b)));
      return { m, g, i, lo, hi, mid: lo.map((v, c) => (v + hi[c]) / 2), seed: ((lo[0] * 12.9898 + lo[2] * 78.233 + i) * 43758.5453) % 1 };
    });
  });
  return (n, clock, eye, at) => {
    for (const { m, g, i, lo, hi, mid, on, seed } of jobs) {
      if (m.kind === 'sway')
        for (const v of g) {
          const k = v * Floats, tall = Math.max(0.05, hi[1] - lo[1]), down = (hi[1] - vertices[k + 1]) / tall, much = (m.much ?? 0.12) * Math.min(1.5, tall) * down * down, a = clock * (m.fast ?? 1.7) - 0.7 * (vertices[k] + vertices[k + 2]);
          const s = much * (0.6 * Math.sin(a) + 0.3 * Math.sin(a * 2.3 + 1.3) + 0.5);
          moved[k] = vertices[k] + (m.wind ?? [1, 0])[0] * s;
          moved[k + 2] = vertices[k + 2] + (m.wind ?? [1, 0])[1] * s;
          moved[k + 1] = vertices[k + 1] + 0.25 * Math.abs(s) * down;
        }
      if (m.kind === 'flame')
        for (const v of g) {
          const k = v * Floats, up = (vertices[k + 1] - lo[1]) / Math.max(0.05, hi[1] - lo[1]), a = clock * 7.3 + seed * 20;
          const way = Math.atan2(vertices[k + 2] - mid[2], vertices[k] - mid[0]), lick = Math.sin(a * 1.3 + way * 2 - up * 4) * 0.6 + Math.sin(a * 2.7 + way * 3 - up * 7) * 0.4, tall = hi[1] - lo[1];
          moved[k] = vertices[k] + up * up * tall * 0.16 * (Math.sin(a - up * 5) + 0.6 * Math.sin(a * 2.1 + way - up * 6));
          moved[k + 2] = vertices[k + 2] + up * up * tall * 0.16 * (Math.cos(a * 0.9 - up * 5) + 0.6 * Math.sin(a * 1.9 + 2 + way - up * 6));
          moved[k + 1] = vertices[k + 1] + up * tall * 0.24 * lick;
        }
      if (m.kind === 'fly') {
        const side = seed > 0.5 ? 1 : -1, r = 16 + 40 * ((seed * 7) % 1), v = 8 + 4 * ((seed * 13) % 1), turn = (side * v * (clock - (m.mid ?? 0))) / r, c = Math.cos(turn), s = Math.sin(turn), centre = [mid[0] + side * on[1] * r, mid[2] - side * on[0] * r];
        const beats = Math.sin(clock * (15 + 6 * seed) + seed * 40) * Math.max(0, Math.sin(clock * 1.3 + seed * 31) - 0.1), up = 0.8 * Math.sin(clock * 0.8 + seed * 17);
        if (i < (m.escort ?? 0)) {
          const near = 4 + 9 * ((i * 0.618) % 1), wide = (((i * 0.382) % 1) - 0.5) * near * 1.3, high = (((i * 0.7548) % 1) - 0.42) * near * 0.8, way = [at[0] - eye[0], at[2] - eye[2]], long = Math.hypot(...way), [fx, fz] = way.map((v) => v / long);
          const slip = (i % 2 ? 1 : -1) * (1.6 + 1.2 * seed) * (clock - (m.mid ?? 0)), to = [eye[0] + fx * near + fz * (wide + slip), eye[1] + high + 0.35 * Math.sin(clock * 2.1 + i), eye[2] + fz * near - fx * (wide + slip)];
          const head = (i % 2 ? 1 : -1), hx = fz * head * 0.8 + fx * 0.6, hz = -fx * head * 0.8 + fz * 0.6, c1 = on[1] * hz + on[0] * hx, s1 = on[1] * hx - on[0] * hz, beat = Math.sin(clock * (13 + 4 * seed) + i * 2.4) * (0.45 + 0.55 * Math.max(0, Math.sin(clock * 1.1 + i)));
          for (const k0 of g) {
            const k = k0 * Floats, dx = vertices[k] - mid[0], dz = vertices[k + 2] - mid[2], out = Math.abs(dx * on[1] - dz * on[0]);
            moved[k] = to[0] + c1 * dx + s1 * dz;
            moved[k + 2] = to[2] - s1 * dx + c1 * dz;
            moved[k + 1] = to[1] + vertices[k + 1] - mid[1] + beat * 0.42 * out;
            const [nx, nz] = [vertices[k + 3], vertices[k + 5]];
            moved[k + 3] = c1 * nx + s1 * nz;
            moved[k + 5] = -s1 * nx + c1 * nz;
          }
          continue;
        }
        for (const k0 of g) {
          const k = k0 * Floats, x = vertices[k] - centre[0], z = vertices[k + 2] - centre[1], dx = vertices[k] - mid[0], dz = vertices[k + 2] - mid[2], out = Math.abs(dx * on[1] - dz * on[0]);
          moved[k] = centre[0] + c * x + s * z;
          moved[k + 2] = centre[1] - s * x + c * z;
          moved[k + 1] = vertices[k + 1] + up + beats * 0.55 * out;
          const [nx, nz] = [vertices[k + 3], vertices[k + 5]];
          moved[k + 3] = c * nx + s * nz;
          moved[k + 5] = -s * nx + c * nz;
        }
      }
    }
    writeFileSync(join(folder, 'patch', `${String(n).padStart(6, '0')}.bin`), runs(vertices, moved, touched));
  };
}
