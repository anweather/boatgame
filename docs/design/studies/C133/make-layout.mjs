// Bone's proposed layout (C133), made again by `node docs/design/studies/C133/make-layout.mjs [out]` into world/cities/bone/plan/layout.json: its squares, landmarks, districts, edges and gates placed by hand, and each street routed between them on the island before the city (heights.png) by the cheapest way that keeps its kind's grade (a little under it), then thinned to the fewest points whose every stretch still passes the planner's own checks (tools/city/planner.html, through planner-core.mjs); the vertebra stair laid straight down the west flank's fall line, its steep stretches marked stairs. The user adjusts the result in the planner, not here.
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import { loadExport, plannerCore } from '../../../../tools/city/planner-core.mjs';
import { root } from '../../../../tools/lib/machine.mjs';

const out = process.argv[2] ?? path.join(root, 'world', 'cities', 'bone', 'plan', 'layout.json');
const C = plannerCore();
const E = await loadExport(path.join(root, 'world', 'cities', 'bone', 'plan'), C);


const g = E.bare, G = E.island.grid, R = E.rules;
const W = G.width, H = G.height;
const cellOf = (p) => [Math.round((p[0] - G.x0) / G.cell), Math.round((G.z0 - p[1]) / G.cell)];
const posOf = (i, j) => [G.x0 + i * G.cell, G.z0 - j * G.cell];
const DIRS = [];
for (let a = -2; a <= 2; a++) for (let b = -2; b <= 2; b++) if ((Math.abs(a) === 2 || Math.abs(b) === 2) && !(Math.abs(a) === 2 && Math.abs(b) === 2 && false)) DIRS.push([a, b]);
class Heap { constructor() { this.a = []; } push(x) { const a = this.a; a.push(x); let i = a.length - 1; while (i) { const p = (i - 1) >> 1; if (a[p][0] <= a[i][0]) break; [a[p], a[i]] = [a[i], a[p]]; i = p; } } pop() { const a = this.a, t = a[0], l = a.pop(); if (a.length) { a[0] = l; let i = 0; for (;;) { const L = 2 * i + 1, Rr = L + 1; let m = i; if (L < a.length && a[L][0] < a[m][0]) m = L; if (Rr < a.length && a[Rr][0] < a[m][0]) m = Rr; if (m === i) break; [a[m], a[i]] = [a[i], a[m]]; i = m; } } return t; } get size() { return this.a.length; } }
function route(from, to, kind, opts = {}) {
  const grade = R.kinds[kind].grade * (opts.slack ?? 0.92), lowest = opts.lowest ?? 0.6, margin = opts.margin ?? 150;
  const [si, sj] = cellOf(from), [ti, tj] = cellOf(to);
  const i0 = Math.max(1, Math.min(si, ti) - margin / G.cell), i1 = Math.min(W - 2, Math.max(si, ti) + margin / G.cell);
  const j0 = Math.max(1, Math.min(sj, tj) - margin / G.cell), j1 = Math.min(H - 2, Math.max(sj, tj) + margin / G.cell);
  const N = W * H, best = new Float64Array(N).fill(Infinity), prev = new Int32Array(N).fill(-1), done = new Uint8Array(N);
  const h = g.heights, avoid = opts.avoid ?? [];
  const s0 = sj * W + si, t0 = tj * W + ti;
  best[s0] = 0;
  const heap = new Heap(); heap.push([0, s0]);
  const hd = (i, j) => Math.hypot(i - ti, j - tj) * G.cell;
  while (heap.size) {
    const [, k] = heap.pop();
    if (done[k]) continue;
    done[k] = 1;
    if (k === t0) break;
    const i = k % W, j = (k - i) / W, c = best[k];
    for (const [a, b] of DIRS) {
      const ni = i + a, nj = j + b;
      if (ni < i0 || nj < j0 || ni > i1 || nj > j1) continue;
      const nk = nj * W + ni;
      if (done[nk]) continue;
      const len = Math.hypot(a, b) * G.cell, hn = h[nk];
      if (nk !== t0 && (hn < lowest || Math.abs(hn - h[k]) / len > grade)) continue;
      const p = posOf(ni, nj);
      let pen = 0;
      for (const av of avoid) if (Math.hypot(p[0] - av[0], p[1] - av[1]) < av[2]) pen += 50;
      const nc = c + len + pen;
      if (nc < best[nk]) { best[nk] = nc; prev[nk] = k; heap.push([nc + hd(ni, nj), nk]); }
    }
  }
  if (prev[t0] < 0) throw new Error(`no ${kind} route from ${from} to ${to}`);
  const path = [];
  for (let k = t0; k >= 0; k = prev[k]) path.push(posOf(k % W, (k - (k % W)) / W));
  path.reverse();
  path[0] = from.slice(); path[path.length - 1] = to.slice();
  return thin(path, kind, opts.most ?? 70);
}
function thin(path, kind, most = 70) {
  const out = [path[0]];
  let i = 0;
  while (i < path.length - 1) {
    let j = i + 1;
    for (let k = i + 2; k < path.length; k++) {
      const st = C.stretch(path[i], path[k], g);
      if (st.length > most) break;
      if (C.stretchClass(st, kind, false, R) === 'ok') j = k;
    }
    out.push(path[j]);
    i = j;
  }
  return out.map((p) => [Math.round(p[0] * 10) / 10, Math.round(p[1] * 10) / 10]);
}
const hAt = (p) => g.heightAt(p[0], p[1]);
const { island, rules } = E;
const L = C.emptyLayout(island);
L.notes = '';
const sq = {};
function square(key, name, kind, at, radius) { const id = C.nextId(L, 'squares'); L.squares.push({ id, name, kind, at, radius }); sq[key] = at; return at; }
const named = {};
function dry(p) {
  let q = p.slice();
  for (let n = 0; n < 200 && hAt(q) < 1; n++) {
    const e = 1, gx = hAt([q[0] + e, q[1]]) - hAt([q[0] - e, q[1]]), gz = hAt([q[0], q[1] + e]) - hAt([q[0], q[1] - e]), m = Math.hypot(gx, gz) || 1;
    q = [q[0] + gx / m, q[1] + gz / m];
  }
  return C.pt(q);
}
function street(name, kind, way, opts = {}) {
  way = way.map((p, k) => (k === 0 || k === way.length - 1 ? p : dry(p)));
  let pts = [];
  for (let k = 1; k < way.length; k++) {
    const leg = opts.straight ? [way[k - 1], way[k]] : route(way[k - 1], way[k], kind === 'stairs' ? 'lane' : kind, opts);
    pts = pts.length ? pts.concat(leg.slice(1)) : leg;
  }
  const real = kind === 'stairs' ? 'lane' : kind;
  if (opts.straight) pts = pts.map(C.pt);
  const s = { id: C.nextId(L, 'streets'), name, kind: real, points: pts, stairs: [], ends: opts.ends ?? ['', ''] };
  for (let k = 1; k < pts.length; k++) {
    const st = C.stretch(pts[k - 1], pts[k], E.bare);
    if (st.grade > rules.kinds[real].grade + 1e-3) s.stairs.push(k - 1);
  }
  L.streets.push(s);
  named[name] = s;
  return s;
}
function along(name, f) {
  const p = named[name].points, total = C.lengthOf(p);
  let t = 0;
  for (let k = 1; k < p.length; k++) {
    const l = Math.hypot(p[k][0] - p[k - 1][0], p[k][1] - p[k - 1][1]);
    if (t + l >= f * total) { const u = (f * total - t) / l; return C.pt([p[k - 1][0] + (p[k][0] - p[k - 1][0]) * u, p[k - 1][1] + (p[k][1] - p[k - 1][1]) * u]); }
    t += l;
  }
  return p[p.length - 1];
}
function atHeight(name, h) {
  const p = named[name].points;
  for (let f = 0; f <= 1; f += 0.002) { const q = along(name, f); if (Math.abs(hAt(q) - h) < 0.3) return q; }
  throw new Error(`${name} never at ${h}`);
}
function nearestOn(name, p) { const n = C.toLine(p, named[name].points); return C.pt(n.at); }
const AV = [[0, 0, 45]];
const o = { avoid: AV };
const quay = square('quay', 'Samuta Quay', 'quay', [-440, 226], 12);
const market = square('market', 'Tava Bay', 'market', [-322, 160], 26);
const neck = square('neck', 'Virith Well', 'well', [-400, -10], 14);
const skull = square('skull', 'Perith Skull', 'square', [-140, -140], 20);
const gateYard = square('gate', 'Tanes Gate', 'gate yard', [-140, -232], 12);
const shrine = square('shrine', 'Har Shrine', 'shrine', [20, -150], 14);
const wrack = square('wrack', 'Fane Landing', 'square', [-175, 30], 12);
const yard = square('yard', 'Salok Yard', 'square', [-596, -48], 14);

street('Kevak Spine', 'main', [quay, neck, [-300, -120], skull]);
street('Samuta Street', 'main', [quay, market]);
street('Tava Road', 'main', [market, [-230, 20], skull]);
street('Jaw Road', 'main', [skull, gateYard, [-140, -300]], { ends: ['', 'the road out, south over the island'] });
street('Har Road', 'main', [skull, shrine, [140, -160], [195, -172]], { ...o, ends: ['', 'the road out, east over the skull'] });
street('Fane Street', 'street', [market, [-250, 80], wrack], o);
street('Newa Street', 'street', [quay, [-462, 120], [-538, 40], yard]);
street('Salok Street', 'street', [neck, yard]);
street('Pos Rib', 'street', [along('Kevak Spine', 0.22), nearestOn('Tava Road', [-300, 80])]);
street('Kedur Rib', 'street', [along('Kevak Spine', 0.36), nearestOn('Tava Road', [-260, 20])]);
street('Moth Rib', 'street', [neck, nearestOn('Tava Road', [-215, -40])]);
street('Hamer Rib', 'street', [along('Kevak Spine', 0.2), nearestOn('Newa Street', [-500, 80])]);
street('Rarath Street', 'street', [along('Kevak Spine', 0.82), gateYard]);
street('San Street', 'street', [gateYard, [-40, -230], shrine]);
street('Pon Street', 'street', [wrack, [-80, -60], shrine], o);

street('Riserus Street', 'street', [along('Pon Street', 0.62), [60, -95], along('Har Road', 0.9)], o);
street('Logo Lane', 'lane', [along('Pos Rib', 0.55), along('Kedur Rib', 0.5)]);
street('Mos Lane', 'lane', [along('Kedur Rib', 0.45), along('Moth Rib', 0.45)]);
street('Nel Lane', 'lane', [along('Hamer Rib', 0.5), along('Salok Street', 0.45)]);
street('Keri Lane', 'lane', [along('Kevak Spine', 0.7), along('Moth Rib', 0.85)]);
street('Pera Lane', 'lane', [along('San Street', 0.5), along('Har Road', 0.3)]);
street('Mori Lane', 'lane', [along('Pon Street', 0.45), along('Tava Road', 0.7)]);
street('Tomu Lane', 'lane', [along('Fane Street', 0.5), along('Tava Road', 0.45)]);
const sTop = nearestOn('Kevak Spine', [-414, 40]), sFoot = nearestOn('Newa Street', [-505, 95]);
const stair = [];
for (let k = 0; k <= 8; k++) stair.push([sTop[0] + (sFoot[0] - sTop[0]) * k / 8, sTop[1] + (sFoot[1] - sTop[1]) * k / 8]);
street('Wodun Stair', 'stairs', stair, { straight: true });

function coast(x0, x1, step, zFrom, zTo, h) {
  const out = [];
  for (let x = x0; x <= x1; x += step) for (let z = zFrom; z >= zTo; z -= 1) if (hAt([x, z]) >= h) { out.push(C.pt([x, z])); break; }
  return out;
}
const bay = [];
for (let a = 200; a <= 292; a += 6) {
  const r = a * Math.PI / 180;
  for (let d = 20; d < 400; d += 1) { const p = [-60 + Math.cos(r) * d, 190 + Math.sin(r) * d]; if (hAt(p) >= 0.4) { bay.push(C.pt(p)); break; } }
}
L.edges.push({ id: 'e1', name: 'the bay shore', kind: 'shore', points: bay });
L.edges.push({ id: 'e2', name: "the skull's brow", kind: 'ridge', points: coast(-300, 160, 20, 0, -250, 17) });
const wall = [[-618, -108], [-480, -172], [-330, -236], [-140, -262], [40, -262], [150, -205], [175, -170], [190, -100]];
for (let z = -100; z < 200; z += 2) { if (hAt([195, z]) < 0.5) { wall.push([195, z]); break; } }
L.edges.push({ id: 'e3', name: 'the rib wall', kind: 'wall', points: wall.map(C.pt) });
L.gates.push({ id: 'g1', name: 'the Jaw Gate', at: nearestOn('Jaw Road', [-140, -262]) });
L.gates.push({ id: 'g2', name: 'the Har Gate', at: nearestOn('Har Road', [175, -170]) });
L.landmarks.push({ id: 'l1', name: 'the rib hall', kind: 'great', at: [-105, -125] });
L.landmarks.push({ id: 'l2', name: 'the spine slip', kind: 'shipyard', at: [-430, 245] });
L.landmarks.push({ id: 'l3', name: "the try-works' chimney", kind: 'other', at: [-610, -62] });
L.landmarks.push({ id: 'l4', name: 'the west tower', kind: 'tower', at: [-618, -108] });
const D = (id, name, use, colour, points) => L.districts.push({ id, name, use, colour, points });
D('d1', 'Samuta Quay', 'the harbour: the quay, the fishers, the spine slip', '#2f7f9a', [[-470, 250], [-400, 250], [-385, 200], [-420, 168], [-470, 180]]);
D('d2', 'Tava Bay', 'the market: the shops, the inn, the bone carver', '#c99a2e', [[-385, 200], [-335, 215], [-280, 150], [-300, 112], [-365, 122], [-405, 150]]);
D('d3', 'Pos Ribs', 'the middle: rib houses on the ribs down the bay flank', '#5f8f3e', [[-410, 135], [-300, 110], [-240, 40], [-212, -40], [-300, -62], [-385, -5], [-410, 60]]);
D('d4', 'Newa Tail', 'the poor: kelp huts on the west flank, downwind', '#9a5f7f', [[-450, 160], [-418, 132], [-410, 30], [-408, -28], [-500, -12], [-575, -8], [-560, 60], [-500, 112]]);
D('d5', 'Salok Try-works', 'the works: the try-works, the oil and bone stores, downwind on the west shore', '#c8553d', [[-575, -8], [-500, -12], [-515, -85], [-600, -100], [-628, -50]]);
D('d6', 'Fane Wrack', 'the kelp: drying racks and the fish landing on the low bay shore', '#3e8f7f', [[-288, 108], [-230, 96], [-150, 46], [-118, 18], [-150, -10], [-212, 26], [-245, 62]]);
D('d7', 'Perith Skull', 'the high: the rib hall and the best rib houses, upwind on the skull', '#8a6fb0', [[-300, -92], [-215, -62], [-120, -96], [20, -112], [160, -128], [170, -200], [20, -250], [-140, -258], [-260, -205], [-320, -125]]);
const r = C.check(L, E.bare, E.rules, E.island);
console.log(r.counts, r.flags.map((f) => f.text), r.five.map((f) => `${f.ok} ${f.key} ${f.text}`));
writeFileSync(out, C.serialize(L));
console.log(`wrote ${out}`);
