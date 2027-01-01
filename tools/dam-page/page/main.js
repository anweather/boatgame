// The page of the island with a dam (701): it draws the island as the game's own C# makes it and asks that C# for the rest (rules.js: DamBody where one stands, swims and is borne, DamWater what the lake holds and what the sluice lets out, DamBelow the stream and the old barge).
import { All } from './shaders.js';
import { lightAt } from '../../castle-page/page/light.js';
import { cross, dot, flat, heights, looking, planes, program, seen, unit, unpacked, within } from '../../castle-page/page/sums.js';
import { begins, heard } from './sound.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { alpha: false, antialias: false, depth: true, powerPreference: 'high-performance', preserveDrawingBuffer: !!window.keepsPicture });
export const state = { eye: [0, 3, -300], yaw: 0, pitch: 0, hour: 12, mist: 0, time: 0, flying: false, fine: 1, wide: 62, still: false, hurry: 1, two: false, turning: 0, spun: 0, roused: 0, rowing: false, counted: { triangles: 0, draws: 0 }, keys: new Set() };
const Half = 448, Wide = 897, Shade = 2048, Near = 0.12, Far = 9000, progs = {}, Rules = window.DamRules, lay = {}, views = {};
let isle, bin, walker, water, below, ready = false;
const boat = { x: 0, z: 0, way: 0, pace: 0, y: 0 };

const part = (name) => (isle.parts[name] ? new Uint8Array(bin.buffer, isle.parts[name].from, isle.parts[name].bytes) : null), floats = (name) => new Float32Array(part(name).slice().buffer), clamp = (v, a, b) => Math.max(a, Math.min(b, v)), soft = (a, b, v) => { const t = clamp((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); };

function buffer(kind, data) {
  const b = gl.createBuffer();
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, gl.STATIC_DRAW);
  return b;
}

function texture(wide, high, inner, format, type, data, { smooth = false, mips = false } = {}) {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, inner, wide, high, 0, format, type, data);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, mips ? gl.LINEAR_MIPMAP_LINEAR : smooth ? gl.LINEAR : gl.NEAREST);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, smooth ? gl.LINEAR : gl.NEAREST);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
  if (mips) gl.generateMipmap(gl.TEXTURE_2D);
  return t;
}

function mesh(places, tris, sizes, per = []) {
  const vao = gl.createVertexArray(), step = sizes.reduce((a, b) => a + b, 0) * 4;
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, new Float32Array(places));
  sizes.reduce((off, n, k) => { gl.vertexAttribPointer(k, n, gl.FLOAT, false, step, off * 4); gl.enableVertexAttribArray(k); return off + n; }, 0);
  if (per.length) {
    buffer(gl.ARRAY_BUFFER, new Float32Array(per));
    gl.vertexAttribPointer(sizes.length, 4, gl.FLOAT, false, 16, 0);
    gl.vertexAttribDivisor(sizes.length, 1);
    gl.enableVertexAttribArray(sizes.length);
  }
  if (tris) buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(tris));
  return { vao, many: tris?.length ?? 0 };
}

function grid(across, down, at) {
  const v = [], t = [];
  for (let j = 0; j <= down; j++) for (let i = 0; i <= across; i++) v.push(...at(i / across, j / down));
  for (let j = 0; j < down; j++) for (let i = 0; i < across; i++) { const k = j * (across + 1) + i; t.push(k, k + 1, k + across + 2, k, k + across + 2, k + across + 1); }
  return { v, t };
}

function shape(name) {
  const p = isle.parts[name], vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, part(name));
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 20, 0);
  gl.vertexAttribPointer(1, 4, gl.BYTE, true, 20, 8);
  gl.vertexAttribPointer(2, 2, gl.SHORT, false, 20, 12);
  gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 20, 16);
  for (let k = 0; k < 4; k++) gl.enableVertexAttribArray(k);
  buffer(gl.ELEMENT_ARRAY_BUFFER, part(`${name}-tris`));
  return { name, vao, many: isle.parts[`${name}-tris`].many, middle: [...p.middle, p.scale], reach: p.reach };
}

function plant(name) {
  const p = isle.parts[name], vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, part(name));
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 24, 0);
  gl.vertexAttribPointer(1, 4, gl.BYTE, true, 24, 8);
  gl.vertexAttribPointer(2, 4, gl.UNSIGNED_SHORT, true, 24, 12);
  gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 24, 20);
  const stands = gl.createBuffer();
  gl.bindBuffer(gl.ARRAY_BUFFER, stands);
  gl.vertexAttribPointer(4, 4, gl.FLOAT, false, 32, 0);
  gl.vertexAttribPointer(5, 4, gl.FLOAT, false, 32, 16);
  for (let k = 0; k < 6; k++) gl.enableVertexAttribArray(k);
  for (const k of [4, 5]) gl.vertexAttribDivisor(k, 1);
  buffer(gl.ELEMENT_ARRAY_BUFFER, part(`${name}-tris`));
  return { vao, stands, many: isle.parts[`${name}-tris`].many, scale: p.scale };
}

function person(f, k) {
  const vao = gl.createVertexArray(), turns = gl.createTexture(), at = floats('folkat').subarray(k * 4, k * 4 + 4);
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, part(f.name));
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 20, 0);
  gl.vertexAttribPointer(1, 4, gl.BYTE, true, 20, 8);
  gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, false, 20, 12);
  gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 20, 16);
  for (let i = 0; i < 4; i++) gl.enableVertexAttribArray(i);
  buffer(gl.ELEMENT_ARRAY_BUFFER, part(`${f.name}-tris`));
  gl.bindTexture(gl.TEXTURE_2D, turns);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16F, f.wide, f.rows, 0, gl.RGBA, gl.HALF_FLOAT, new Uint16Array(part(`${f.name}-bones`).slice().buffer));
  for (const i of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, i, gl.NEAREST);
  return { ...f, vao, turns, at, many: isle.parts[`${f.name}-tris`].many };
}

function drawFolk(prog, frame, eye, till) {
  lay.folk.forEach((f, k) => {
    const [x, y, z, way] = f.at;
    if (k === 3 && !state.two || Math.hypot(x - eye[0], y - eye[1], z - eye[2]) > till || !within(frame, x, y + 0.9, z, 1.6)) return;
    const [from, many, seconds] = f.clips[0], t = ((state.time + f.starts) / seconds) * many, a = Math.floor(t);
    for (const [name, v] of Object.entries({ turns: f.turns, rows: [from + (a % many), from + ((a + 1) % many), t - a], stands: [x, y, z], wayTo: way, looks: 0.35 * Math.sin(state.time * 0.23 + k * 2), grain1: f.grain, wideRow: f.wide })) prog.set(name, v);
    gl.bindVertexArray(f.vao);
    gl.drawElements(gl.TRIANGLES, f.many, gl.UNSIGNED_INT, 0);
    count(f.many, 'folk');
  });
}

function groundPatch(n) {
  const v = [], t = [], at = (x, y, deep) => v.push(x / n, y / n, deep) / 3 - 1;
  for (let y = 0; y <= n; y++) for (let x = 0; x <= n; x++) at(x, y, 0);
  for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) { const k = y * (n + 1) + x; t.push(k, k + 1, k + n + 2, k, k + n + 2, k + n + 1); }
  for (const [from, step] of [[0, 1], [n * (n + 1), 1], [0, n + 1], [n, n + 1]])
    for (let i = 0, was = -1, top = -1; i <= n; i++) { const k = from + step * i, low = at(k % (n + 1), Math.floor(k / (n + 1)), 1); if (i > 0) t.push(top, k, low, top, low, was); was = low; top = k; }
  return mesh(v, t, [3]);
}

function seaPlane() {
  const v = [], t = [], rings = [0, 2, 4, 6.5, 9, 12, 15.5, 19.5, 24, 29, 35, 42, 51, 62, 76, 94, 118, 150, 200, 280, 420, 700, 1300, 2700, 6000, 16000], n = 72;
  for (const r of rings) for (let k = 0; k < n; k++) v.push(r * Math.cos((k * 2 * Math.PI) / n), r * Math.sin((k * 2 * Math.PI) / n));
  for (let r = 0; r + 1 < rings.length; r++) for (let k = 0; k < n; k++) { const a = r * n + k, b = r * n + ((k + 1) % n); t.push(a, b, b + n, a, b + n, a + n); }
  return mesh(v, t, [2]);
}

function rolls(many, of, seed = 7) {
  const u = () => (seed = (seed * 16807) % 2147483647) / 2147483647, out = [];
  for (let k = 0; k < many; k++) out.push(...of(u, k));
  return out;
}

function blades(many) {
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, new Float32Array([-0.009, 0, 0, 0.009, 0, 0, 0, 1, 0]));
  gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
  buffer(gl.ARRAY_BUFFER, new Float32Array(rolls(many, (u) => [u() * 24, u() * 24, u()])));
  gl.vertexAttribPointer(1, 3, gl.FLOAT, false, 0, 0);
  gl.vertexAttribDivisor(1, 1);
  gl.enableVertexAttribArray(0);
  gl.enableVertexAttribArray(1);
  return { vao, many };
}

function shadeMap() {
  const t = gl.createTexture(), f = gl.createFramebuffer();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.DEPTH_COMPONENT24, Shade, Shade, 0, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.LINEAR);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE);
  gl.bindFramebuffer(gl.FRAMEBUFFER, f);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, t, 0);
  gl.drawBuffers([gl.NONE]);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  return { t, f, view: new Float32Array(16), key: '' };
}

function normalsOf(h) {
  const n = new Float32Array(Wide * Wide * 4), at = (i, j) => h[clamp(j, 0, Wide - 1) * Wide + clamp(i, 0, Wide - 1)];
  for (let j = 0; j < Wide; j++)
    for (let i = 0; i < Wide; i++) {
      let x = 0, z = 0;
      for (let k = -1; k <= 1; k++) {
        x += (at(i - 1, j + k) - at(i + 1, j + k)) * (k ? 1 : 2);
        z += (at(i + k, j - 1) - at(i + k, j + 1)) * (k ? 1 : 2);
      }
      const l = Math.hypot(x, 8, z);
      n.set([0.5 + (0.5 * x) / l, 0.5 + 4 / l, 0.5 + (0.5 * z) / l, 1], (j * Wide + i) * 4);
    }
  return gl.getExtension('EXT_color_buffer_float') || gl.getExtension('EXT_color_buffer_half_float') ? texture(Wide, Wide, gl.RGBA16F, gl.RGBA, gl.FLOAT, n, { smooth: true, mips: true }) : texture(Wide, Wide, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, Uint8Array.from(n, (v) => v * 255), { smooth: true, mips: true });
}

function waters() {
  lay.lake = mesh([-110, -126, 110, -126, 110, 130, -110, 130], [0, 1, 2, 0, 2, 3], [2]);
  const line = floats('stream'), many = line.length / 4, s = grid(26, many - 1 - 14, (u, v) => {
    const k = 14 + Math.round(v * (many - 15)), a = Math.max(0, k - 2) * 4, b = Math.min(many - 1, k + 2) * 4, o = k * 4, d = k === 14 ? [0, -1] : unit([line[b] - line[a], line[b + 2] - line[a + 2]]), w = (u * 2 - 1) * (line[o + 3] + 10);
    return [line[o] + d[1] * w, line[o + 1], line[o + 2] - d[0] * w, 1, w, k];
  }), q = grid(20, 12, (u, v) => { const x = isle.pool[0] - 19 + u * 38, z = line[58] + v * (-124 - line[58]); return [x, line[1], z, 1, x - line[0], z > -143 ? -6 : (-143 - z) * 0.9 - 6]; });
  lay.stream = mesh(s.v, s.t, [4, 2]);
  lay.pool = mesh(q.v, q.t, [4, 2]);
  const v = [], t = [];
  isle.treads.forEach(([falls, a, b, c, d], k) => {
    const down = falls ? 6 : 1, g = grid(8, down, (x, y) => { const mix = (m, n, w) => m.map((e, i) => e + (n[i] - e) * w), top = mix(a, b, x), foot = mix(d, c, x), at = mix(top, foot, falls ? Math.sqrt(y) : y); if (falls) at[1] = top[1] + (foot[1] - top[1]) * y; return [...at, x * 9, k, y, falls]; }), from = v.length / 7;
    v.push(...g.v);
    t.push(...g.t.map((i) => i + from));
  });
  lay.steps = mesh(v, t, [3, 4]);
  const j = grid(14, 22, (x, y) => [x * 2 - 1, y, 0]);
  lay.jet = mesh(j.v, j.t, [3]);
  lay.spray = (() => { const vao = gl.createVertexArray(); gl.bindVertexArray(vao); buffer(gl.ARRAY_BUFFER, new Float32Array(rolls(150, (u) => [u(), u(), u(), u()]))); gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0); gl.vertexAttribDivisor(0, 1); gl.enableVertexAttribArray(0); return { vao, many: 150 }; })();
  lay.birds = mesh([0, 0, 0.22, -0.55, 0, -0.06, 0, 0, -0.10, 0, 0, 0.22, 0.55, 0, -0.06, 0, 0, -0.10, -0.05, 0, -0.1, 0.05, 0, -0.1, 0, 0, -0.30], null, [3], rolls(34, (u) => [u(), u(), u(), u()]));
  lay.mirror = { wide: 0 };
  lay.drawn = { wide: 0 };
}

function laid() {
  for (const [k, v] of Object.entries(All)) progs[k] = program(gl, v, k);
  const h = heights(part('ground'), Wide);
  lay.ground = { h, high: texture(Wide, Wide, gl.R32F, gl.RED, gl.FLOAT, h), normals: normalsOf(h) };
  for (const k of ['cover', 'cover2']) lay[k] = texture(Wide, Wide, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, part(k), { smooth: true, mips: true });
  lay.patches = [56, 28, 14, 7].map(groundPatch);
  lay.sea = seaPlane();
  lay.built = isle.built.map(shape);
  lay.moving = Object.fromEntries(['wheel', 'beam', 'boat', 'barge'].map((n) => [n, shape(n)]));
  lay.kinds = isle.kinds.map((k) => ({ ...k, levels: k.levels.map(plant), stands: floats(k.stands) }));
  lay.folk = isle.folk.map(person);
  lay.blades = blades(20000);
  lay.near = shadeMap();
  lay.farShade = shadeMap();
  waters();
}

const tallied = {};
function count(n, who) {
  if (!state.counting) return;
  state.counted.triangles += n / 3;
  tallied[who] = (tallied[who] ?? 0) + n / 3;
  state.counted.draws++;
}

function picks(kind, frame, eye, look, wideness) {
  const lists = kind.levels.map(() => []), s = kind.stands;
  for (let k = 0; k < s.length; k += 8) {
    const size = s[k + 5], x = s[k], y = s[k + 1], z = s[k + 2];
    if (!within(frame, x, y + kind.high * size * 0.5, z, kind.reach * size)) continue;
    const far = Math.hypot(x - eye[0], y - eye[1], z - eye[2]) * wideness;
    let l = kind.upto.findIndex((d) => far < d * size);
    if (l < 0) continue;
    if (look !== undefined) l = Math.max(l, look);
    lists[Math.min(l, lists.length - 1)].push(k);
  }
  return lists;
}

const made = new Map();
function drawPlants(prog, frame, eye, look) {
  const wideness = Math.tan((state.wide * Math.PI) / 360) / Math.tan((62 * Math.PI) / 360);
  prog.set('sheet', lay.sheet);
  for (const kind of lay.kinds)
    picks(kind, frame, eye, look, wideness).forEach((list, l) => {
      const m = kind.levels[l];
      if (!list.length || !m.many) return;
      const data = made.get(m)?.length >= list.length * 8 ? made.get(m) : new Float32Array(Math.max(64, list.length * 2) * 8), s = kind.stands;
      made.set(m, data);
      list.forEach((k, i) => data.set([s[k], s[k + 1], s[k + 2], s[k + 6], Math.cos(s[k + 4]), Math.sin(s[k + 4]), s[k + 5], s[k + 5] * s[k + 3]], i * 8));
      gl.bindVertexArray(m.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, m.stands);
      gl.bufferData(gl.ARRAY_BUFFER, data.subarray(0, list.length * 8), gl.STREAM_DRAW);
      prog.set('scale', m.scale);
      gl.drawElementsInstanced(gl.TRIANGLES, m.many, gl.UNSIGNED_INT, 0, list.length);
      count(m.many * list.length, `plants ${l}`);
    });
}

function drawGround(prog, frame, eye, coarser = 0) {
  const size = 56;
  for (let j = 0; j < 16; j++)
    for (let i = 0; i < 16; i++) {
      const x = i * size - Half, z = j * size - Half, mx = x + size / 2, mz = z + size / 2, off = Math.max(0, Math.hypot(mx - eye[0], mz - eye[2]) - size * 0.7), my = lay.ground.h[Math.round(mz + Half) * Wide + Math.round(mx + Half)];
      if (my < -16 || !within(frame, mx, my, mz, 62)) continue;
      const l = Math.min(3, (off < 60 ? 0 : off < 170 ? 1 : off < 420 ? 2 : 3) + coarser), m = lay.patches[l];
      prog.set('tile', [x, z, size, [1.5, 3, 6, 12][l]]);
      gl.bindVertexArray(m.vao);
      gl.drawElements(gl.TRIANGLES, m.many, gl.UNSIGNED_INT, 0);
      count(m.many, 'ground');
    }
}

const Still = { moved: [0, 0, 0], spunX: [1, 0, 0], spunY: [0, 1, 0], spunZ: [0, 0, 1] };
function one(prog, s, frame, move) {
  const at = move ? move.moved : [0, 0, 0];
  if (!within(frame, s.middle[0] + at[0], s.middle[1] + at[1], s.middle[2] + at[2], s.reach + 1)) return;
  prog.set('middle', s.middle);
  for (const [k, v] of Object.entries(move ?? Still)) prog.set(k, v);
  gl.bindVertexArray(s.vao);
  gl.drawElements(gl.TRIANGLES, s.many, gl.UNSIGNED_INT, 0);
  count(s.many, s.name);
}

function turnedBy(yaw, moved, roll = 0, pitch = 0) {
  const c = Math.cos(yaw), s = Math.sin(yaw), a = Math.cos(roll), b = Math.sin(roll), p = Math.sin(pitch);
  const X = [a, b, 0], Y = [-b, a, p], Z = [0, -p, 1];
  return { moved, spunX: [0, 1, 2].map((k) => c * [X[0], Y[0], Z[0]][k] + s * [X[2], Y[2], Z[2]][k]), spunY: [X[1], Y[1], Z[1]], spunZ: [0, 1, 2].map((k) => -s * [X[0], Y[0], Z[0]][k] + c * [X[2], Y[2], Z[2]][k]) };
}

function drawBuilt(prog, frame) {
  for (const b of lay.built) one(prog, b, frame);
  const way = (-isle.turned * Math.PI) / 180, m = lay.moving, spin = state.spun, c = Math.cos(way), s = Math.sin(way), cs = Math.cos(spin), sn = Math.sin(spin);
  one(prog, m.wheel, frame, { moved: isle.wheel, spunX: [c * cs, -c * sn, s], spunY: [sn, cs, 0], spunZ: [-s * cs, s * sn, c] });
  one(prog, m.beam, frame, turnedBy(way, [isle.beam[0], isle.beam[1] + water.opened * 2.4, isle.beam[2]]));
  const rock = Math.sin(state.time * 1.1) * 0.012;
  one(prog, m.boat, frame, turnedBy(boat.way, [boat.x, boat.y, boat.z], rock, rock * 0.6));
  below.High(below.barge, water.flood);
  const lies = below.bargeHigh > below.bed + 0.9 ? Math.sin(state.time * 0.9) * 0.02 : 0.07;
  one(prog, m.barge, frame, turnedBy(Math.atan2(below.wayX, below.wayZ), [below.x, below.bargeHigh, below.z], lies, 0));
}

function shadeOnce(map, sun, middle, half, eye, coarser, level) {
  const side = unit(cross([0, 1, 0], sun)), up = cross(sun, side), step = (half * 2) / Shade, snap = (v) => Math.round(v / step) * step, a = snap(dot(middle, side)), b = snap(dot(middle, up)), c = dot(middle, sun), at = [0, 1, 2].map((k) => side[k] * a + up[k] * b + sun[k] * c), key = `${a.toFixed(2)},${b.toFixed(2)},${sun.map((v) => v.toFixed(4))}`;
  if (map.key === key && coarser > 1) return;
  map.key = key;
  map.view = flat(at, { ahead: sun.map((v) => -v), right: side, up }, half, Math.max(260, half * 1.6));
  gl.bindFramebuffer(gl.FRAMEBUFFER, map.f);
  gl.viewport(0, 0, Shade, Shade);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.POLYGON_OFFSET_FILL);
  gl.polygonOffset(1.5, 2);
  const frame = planes(map.view);
  progs.ShadeGround.use({ view: map.view, ground: lay.ground.high, half1: Half });
  drawGround(progs.ShadeGround, frame, eye, coarser);
  progs.ShadeBuilt.use({ view: map.view });
  drawBuilt(progs.ShadeBuilt, frame);
  if (coarser === 0) {
    progs.ShadeFolk.use({ view: map.view });
    drawFolk(progs.ShadeFolk, frame, eye, 70);
  }
  progs.ShadePlant.use({ view: map.view, time: state.time, wind: state.wind });
  drawPlants(progs.ShadePlant, frame, eye, level);
  gl.disable(gl.POLYGON_OFFSET_FILL);
}

function scene(view, frame, eye, look, common, aspect, mirrored = false) {
  const covers = { cover: lay.cover, cover2: lay.cover2, ground: lay.ground.high, normals: lay.ground.normals, half1: Half }, tall = Math.tan((state.wide * Math.PI) / 360);
  gl.disable(gl.CULL_FACE);
  progs.Ground.use({ ...common, view, ...covers });
  drawGround(progs.Ground, frame, eye, mirrored ? 1 : 0);
  progs.Built.use({ ...common, view });
  drawBuilt(progs.Built, frame);
  progs.Folk.use({ ...common, view });
  drawFolk(progs.Folk, frame, eye, 260);
  if (!mirrored) gl.enable(gl.SAMPLE_ALPHA_TO_COVERAGE);
  progs.Plant.use({ ...common, view });
  drawPlants(progs.Plant, frame, eye, mirrored ? 1 : undefined);
  gl.disable(gl.SAMPLE_ALPHA_TO_COVERAGE);
  if (!mirrored && eye[1] - high(eye[0], eye[2]) < 14) {
    progs.Blade.use({ ...common, view, ...covers, people: 1, sea: eye[2] > -119 && Rules.DamBody$.InLake(eye[0], eye[2]) ? 31.6 : 0.6 });
    gl.bindVertexArray(lay.blades.vao);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 3, lay.blades.many);
    count(3 * lay.blades.many, 'blades');
  }
  gl.depthFunc(gl.LEQUAL);
  progs.Sky.use({ ...common, ahead: look.ahead, right: look.right, upward: look.up, wide: [tall * aspect, tall] });
  gl.bindVertexArray(null);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.depthFunc(gl.LESS);
}

function surface(m, w, h, samples) {
  if (m.wide === w && m.high === h) return m;
  for (const k of ['t', 'd']) if (m[k]) gl.deleteTexture(m[k]);
  for (const k of ['rc', 'rd']) if (m[k]) gl.deleteRenderbuffer(m[k]);
  Object.assign(m, { wide: w, high: h, t: texture(w, h, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, null, { smooth: true }), d: texture(w, h, gl.DEPTH_COMPONENT24, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null), f: m.f ?? gl.createFramebuffer() });
  gl.bindFramebuffer(gl.FRAMEBUFFER, m.f);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, m.t, 0);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, m.d, 0);
  if (!samples) return m;
  Object.assign(m, { many: m.many ?? gl.createFramebuffer(), rc: gl.createRenderbuffer(), rd: gl.createRenderbuffer() });
  gl.bindFramebuffer(gl.FRAMEBUFFER, m.many);
  for (const [r, kind, spot] of [[m.rc, gl.RGBA8, gl.COLOR_ATTACHMENT0], [m.rd, gl.DEPTH_COMPONENT24, gl.DEPTH_ATTACHMENT]]) {
    gl.bindRenderbuffer(gl.RENDERBUFFER, r);
    gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, kind, w, h);
    gl.framebufferRenderbuffer(gl.FRAMEBUFFER, spot, gl.RENDERBUFFER, r);
  }
  return m;
}

function hourly() {
  const light = lightAt(state.hour), m = state.mist, mix = (a, b) => a.map((v, k) => v + (b[k] - v) * m);
  if (!m) return state.hour > 16 && state.hour < 18 ? { ...light, exposed: light.exposed * 1.3 } : light;
  const grey = [0.50, 0.55, 0.58];
  return { ...light, haze: light.haze + (0.0105 - light.haze) * m, sunColour: light.sunColour.map((v) => v * (1 - 0.80 * m)), skyTop: mix(light.skyTop, grey), skyLow: mix(light.skyLow, grey.map((v) => v * 1.04)), glow: light.glow.map((v) => v * (1 - 0.7 * m)), fromSky: mix(light.fromSky, [0.46, 0.51, 0.54]), fromGround: mix(light.fromGround, [0.20, 0.21, 0.20]) };
}

export function draw() {
  if (!ready) return;
  const W = Math.round(canvas.clientWidth * state.fine * Math.min(devicePixelRatio, 2)), H = Math.round(canvas.clientHeight * state.fine * Math.min(devicePixelRatio, 2));
  if (canvas.width !== W || canvas.height !== H) Object.assign(canvas, { width: W, height: H });
  const light = hourly(), eye = state.eye, look = looking(state.yaw, state.pitch), aspect = W / H, tall = (state.wide * Math.PI) / 180, view = seen(eye, look, tall, aspect, Near, Far), frame = planes(view), level = water.level;
  state.wind = [0.75, 0, 0.5];
  Object.assign(state, { counting: false, counted: { triangles: 0, draws: 0 } });
  gl.enable(gl.DEPTH_TEST);
  gl.depthMask(true);
  gl.disable(gl.BLEND);
  const ahead = unit([look.ahead[0], 0, look.ahead[2]]), snapped = (v) => Math.round(v / 40) * 40;
  shadeOnce(lay.near, light.sun, [eye[0] + ahead[0] * 26, Math.min(eye[1], 160), eye[2] + ahead[2] * 26], 40, eye, 0, 1);
  shadeOnce(lay.farShade, light.sun, [snapped(clamp(eye[0], -120, 120) + ahead[0] * 80), 40, snapped(clamp(eye[2], -230, 160) + ahead[2] * 80)], 220, eye, 2, 2);
  const common = { eye, time: state.time, haze: light.haze, night: light.night, exposed: light.exposed, sun: light.sun, sunColour: light.sunColour, skyTop: light.skyTop, skyLow: light.skyLow, glow: light.glow, fromSky: light.fromSky, fromGround: light.fromGround, shadeNear: lay.near.t, shadeFar: lay.farShade.t, nearView: lay.near.view, farView: lay.farShade.view, lamps: lay.lamps, sea: 0, wind: state.wind, level };
  const byLake = eye[1] > level + 0.05 && eye[2] > -150 && Math.hypot(eye[0], eye[2]) < 230;
  if (byLake) {
    const m = surface(lay.mirror, W >> 1, H >> 1, 0), mv = seen(eye, look, tall, aspect, Near, Far, level), turned = { ahead: [look.ahead[0], -look.ahead[1], look.ahead[2]], right: [look.right[0], -look.right[1], look.right[2]], up: [look.up[0], -look.up[1], look.up[2]] }, clipped = planes(mv);
    clipped.push([0, 1, 0, -level + 0.3]);
    gl.bindFramebuffer(gl.FRAMEBUFFER, m.f);
    gl.viewport(0, 0, W >> 1, H >> 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    scene(mv, clipped, eye, turned, common, aspect, true);
  }
  const d = surface(lay.drawn, W, H, 4);
  gl.bindFramebuffer(gl.FRAMEBUFFER, d.many);
  gl.viewport(0, 0, W, H);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  state.counting = true;
  for (const k of Object.keys(tallied)) delete tallied[k];
  scene(view, frame, eye, look, common, aspect);
  gl.bindFramebuffer(gl.READ_FRAMEBUFFER, d.many);
  gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, d.f);
  gl.blitFramebuffer(0, 0, W, H, 0, 0, W, H, gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT, gl.NEAREST);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  gl.depthFunc(gl.ALWAYS);
  progs.Laid.use({ drawn: d.t, deeps: d.d });
  gl.bindVertexArray(null);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.depthFunc(gl.LEQUAL);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  wet(common, view, frame, look, { drawn: d.t, deeps: d.d, dots: [W, H], clips: [Near, Far], forward: look.ahead }, byLake);
  gl.disable(gl.BLEND);
  gl.depthMask(true);
  gl.depthFunc(gl.LESS);
}

const flat1 = (m, who) => { gl.bindVertexArray(m.vao); gl.drawElements(gl.TRIANGLES, m.many, gl.UNSIGNED_INT, 0); count(m.many, who); };

function flows() {
  const through = water.through, much = clamp(through / 160, 0, 1), leak = 0.035, head = Math.sqrt(2 * 9.81 * Math.max(0.2, water.level - 18.3)) * (0.10 + 0.62 * Math.min(1, much * 1.6)), pool = isle.poolHigh + 0.45 + water.flood, end = Math.sqrt(Math.max(0.1, (2 * (17.5 - pool)) / 9.81)), out = [Math.sin((-isle.turned * Math.PI) / 180) * -1, 0, -Math.cos((isle.turned * Math.PI) / 180)];
  return { much: Math.max(much, leak), shown: much, spilt: clamp(water.over / 24, 0, 1.3), head, pool, out, lands: isle.mouths.map((m) => [m[0] + out[0] * head * end, m[2] + out[2] * head * end, 2.5 + 7 * much, 0]) };
}

function wet(common, view, frame, look, screen, byLake) {
  const f = flows(), eye = state.eye;
  gl.depthMask(false);
  progs.Sea.use({ ...common, view, ground: lay.ground.high, half1: Half, cover2: lay.cover2 });
  if (eye[2] < 0 || eye[1] > 60 || Math.hypot(eye[0], eye[2]) > 200) flat1(lay.sea, 'sea');
  progs.Stream.use({ ...common, ...screen, view, mirror: lay.mirror.t ?? lay.drawn.t, mirrored: 0, flood: water.flood, much: f.shown, spilt: Math.min(1, f.spilt), lands: new Float32Array(f.lands.flat()) });
  if (within(frame, 5, 5, -190, 75)) { flat1(lay.pool, 'stream'); flat1(lay.stream, 'stream'); }
  progs.Lake.use({ ...common, ...screen, view, mirror: byLake ? lay.mirror.t : lay.drawn.t, mirrored: byLake ? 1 : 0, stirred: state.mist ? 0.25 : 1, boat: [boat.x, boat.z, state.rowing ? 1 : 0.15, 0] });
  if (within(frame, 0, water.level, 0, 150)) flat1(lay.lake, 'lake');
  gl.depthMask(true);
  progs.Steps.use({ ...common, view, spilt: f.spilt });
  if (f.spilt > 0.01) flat1(lay.steps, 'overflow');
  gl.depthMask(false);
  progs.Jet.use({ ...common, view, lands: f.pool - 0.2, much: f.much, out1: [f.out[0], 0, f.out[2], f.head] });
  for (const m of isle.mouths) for (let layer = 4; layer >= 0; layer--) { if (f.shown < 0.01 && layer) continue; progs.Jet.set('from', [m[0], m[1] + 0.05, m[2], 1.6]); progs.Jet.set('layer', layer); flat1(lay.jet, 'falls'); }
  const mids = f.lands, size = f.shown > 0.02 ? 2 + 5 * f.shown : 0;
  progs.Spray.use({ ...common, view, right: look.right, upward: look.up, from: new Float32Array([mids[0][0], f.pool, mids[0][1], size, mids[1][0], f.pool, mids[1][1], size, 16, isle.poolHigh + 1.2, -151, 2.6 * Math.min(1, f.spilt), 22, 17, -138, 1.7 * Math.min(1, f.spilt)]) });
  gl.bindVertexArray(lay.spray.vao);
  gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, lay.spray.many);
  gl.depthMask(true);
  if (state.roused > 0) {
    progs.Bird.use({ ...common, view, roused: state.roused });
    gl.bindVertexArray(lay.birds.vao);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 9, 34);
  }
}

export function high(x, z) {
  const h = lay.ground.h, i = clamp(Math.floor(x + Half), 0, Wide - 2), j = clamp(Math.floor(z + Half), 0, Wide - 2), u = x + Half - i, v = z + Half - j, c = j * Wide + i;
  return (h[c] * (1 - u) + h[c + 1] * u) * (1 - v) + (h[c + Wide] * (1 - u) + h[c + Wide + 1] * u) * v;
}

const near = (p, far) => Math.hypot(state.eye[0] - p[0], state.eye[1] - 1.6 - p[1], state.eye[2] - p[2]) < far, atWheel = () => !state.rowing && near(isle.stand, 2.8), atBoat = () => Math.hypot(state.eye[0] - boat.x, state.eye[2] - boat.z) < 3.4 && Math.abs(state.eye[1] - 1.2 - boat.y) < 2.4;

export function runs(dt) {
  const k = state.keys, was = water.opened, turn = atWheel() || state.led ? (k.has('KeyE') ? 1 : k.has('KeyQ') ? -1 : 0) + state.turning : 0;
  if (turn) water.Turn(state.two ? 2 : 1, Math.sign(turn), dt);
  state.spun -= (water.opened - was) * 60;
  state.turned = water.opened !== was;
  water.Step(dt * state.hurry);
  below.Step(water.flood, dt * state.hurry);
  state.roused = water.Horn && water.opened > 0.02 ? Math.max(0.01, state.roused + dt) : state.roused > 0 && state.roused < 60 ? state.roused + dt : water.opened < 0.02 ? 0 : state.roused;
  boat.y = Math.max(water.level, high(boat.x, boat.z) + 0.16);
}

function rows(dt, f, r) {
  boat.pace += (f * 1.9 - boat.pace) * Math.min(1, dt * 0.8);
  boat.way += r * dt * 0.7;
  const x = boat.x + Math.sin(boat.way) * boat.pace * dt, z = boat.z + Math.cos(boat.way) * boat.pace * dt;
  if (water.level - high(x, z) > 0.35 && Rules.DamBody$.InLake(x, z - 2.5)) [boat.x, boat.z] = [x, z];
  else boat.pace = 0;
  walker.Put(boat.x, boat.y, boat.z);
  state.eye = [boat.x - Math.sin(boat.way) * 0.5, boat.y + 0.98, boat.z - Math.cos(boat.way) * 0.5];
}

function moves(dt) {
  const k = state.keys, go = (a, b) => (k.has(a) ? 1 : 0) - (k.has(b) ? 1 : 0), f = go('KeyW', 'KeyS') || go('ArrowUp', 'ArrowDown'), r = go('KeyD', 'KeyA') || go('ArrowRight', 'ArrowLeft'), hurry = k.has('ShiftLeft') || k.has('ShiftRight'), look = looking(state.yaw, state.pitch);
  if (state.flying) {
    const speed = (hurry ? 60 : 16) * dt;
    for (let i = 0; i < 3; i++) state.eye[i] += (look.ahead[i] * f + look.right[i] * r) * speed;
    state.eye[1] = Math.max(state.eye[1], high(state.eye[0], state.eye[2]) + 0.4, 0.5);
    return;
  }
  if (state.rowing) return rows(dt, f, r);
  const speed = hurry ? 5.2 : 2.2, l = Math.hypot(f, r) || 1, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  walker.Step(((s * f + c * r) / l) * speed, ((c * f - s * r) / l) * speed, dt, water.level, water.flood);
  const beat = Math.hypot(f, r) && !walker.swimming ? Math.sin(state.time * (hurry ? 11 : 7.5)) * 0.022 : 0;
  state.eye = [walker.x, walker.y + 1.6 + beat, walker.z];
}

export function stand(x, z, y) {
  walker.Put(x, y ?? high(x, z) + 0.2, z);
  for (let i = 0; i < 40; i++) walker.Step(0, 0, 0.05, water.level, water.flood);
  state.eye = [walker.x, walker.y + 1.6, walker.z];
}

export function lets(level, opened) {
  water.level = level ?? water.level;
  water.held = water.Stored(water.level);
  water.opened = opened ?? water.opened;
  if (opened !== undefined) for (let k = 0; k < 900 && level !== undefined; k++) { water.One(0.1); water.level = level; water.held = water.Stored(level); }
  else water.One(0.1);
}

export function see(v) {
  Object.assign(state, { yaw: ((v.yaw ?? 0) * Math.PI) / 180, pitch: ((v.pitch ?? 0) * Math.PI) / 180, wide: v.wide ?? 62, flying: !!v.eye, rowing: false });
  if (v.on) stand(...v.on);
  else if (v.eye) state.eye = [...v.eye];
  if (v.row) Object.assign(state, { rowing: true, flying: false }), Object.assign(boat, { x: v.row[0], z: v.row[1], way: state.yaw }), rows(0, 0, 0);
  if (v.hour) state.hour = v.hour;
  if (v.mist !== undefined) state.mist = v.mist;
}

function boards() {
  if (state.rowing) {
    for (let r = 1.2; r < 5; r += 0.4)
      for (let k = 0; k < 12; k++) {
        const x = boat.x + Math.sin(k * 0.5236) * r, z = boat.z + Math.cos(k * 0.5236) * r;
        if (high(x, z) > water.level - 0.9 && walker.Under(x, z, water.level) < water.level + 0.8) { state.rowing = false; stand(x, z, Math.max(high(x, z), water.level - 0.9) + 0.1); return; }
      }
    state.rowing = false;
    stand(boat.x + 1.2, boat.z, water.level - 1.2);
  } else if (atBoat() && water.level - high(boat.x, boat.z) > 0.1) state.rowing = true;
}

function hands() {
  const hours = [['Noon', 12, 0], ['Evening', 17.1, 0], ['Mist', 8.2, 1], ['Morning', 8.2, 0]], say = () => {
    $('hour').textContent = (hours.find((h) => h[1] === state.hour && h[2] === state.mist) ?? hours[0])[0];
    $('two').textContent = state.two ? 'Two at the wheel' : 'Alone at the wheel';
    $('hurry').textContent = state.hurry > 1 ? 'Time runs six times' : 'Time as it is';
  };
  for (const v of isle.stops) {
    const b = document.createElement('button');
    b.textContent = v.name;
    b.onclick = () => { const { hour, mist } = state; see(v); Object.assign(state, { hour, mist }); canvas.focus(); };
    $('stops').append(b);
    views[v.key] = v;
  }
  $('hour').onclick = () => { const k = (hours.findIndex((h) => h[1] === state.hour && h[2] === state.mist) + 1) % hours.length; [, state.hour, state.mist] = hours[k]; say(); };
  $('two').onclick = () => { state.two = !state.two; say(); };
  $('hurry').onclick = () => { state.hurry = state.hurry > 1 ? 1 : 6; say(); };
  for (const [id, way] of [['open', 1], ['close', -1]]) {
    $(id).onpointerdown = (e) => { state.turning = way; begins(); $(id).setPointerCapture(e.pointerId); };
    for (const up of ['onpointerup', 'onpointercancel']) $(id)[up] = () => { state.turning = 0; };
  }
  say();
  addEventListener('keydown', (e) => {
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    state.keys.add(e.code);
    begins();
    if (e.repeat) return;
    if (e.code === 'KeyE' && !atWheel()) boards();
    if (e.code === 'KeyF') { state.flying = !state.flying; state.rowing = false; if (!state.flying) stand(state.eye[0], state.eye[2], state.eye[1] - 1.6); }
    if (e.code === 'KeyH') document.body.classList.toggle('bare');
    if (/Arrow|Space/.test(e.code)) e.preventDefault();
  });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => state.keys.clear());
  let held = null;
  canvas.onpointerdown = (e) => { held = [e.clientX, e.clientY]; canvas.setPointerCapture(e.pointerId); canvas.focus(); begins(); };
  canvas.onpointermove = (e) => {
    if (!held) return;
    state.yaw -= (e.clientX - held[0]) * 0.0042 * (state.wide / 62);
    state.pitch = clamp(state.pitch + (e.clientY - held[1]) * 0.0042 * (state.wide / 62), -1.45, 1.45);
    held = [e.clientX, e.clientY];
  };
  canvas.onpointerup = canvas.onpointercancel = () => { held = null; };
  canvas.addEventListener('wheel', (e) => { state.wide = clamp(state.wide * (1 + e.deltaY * 0.0008), 14, 75); e.preventDefault(); }, { passive: false });
}

function tells() {
  const w = atWheel(), out = water.over + water.through;
  $('wheels').hidden = !w;
  $('hint').textContent = w ? `Hold E to raise the gate, Q to lower it. ${water.opened < 0.01 ? 'It is shut.' : `It is ${Math.round(water.opened * 100)} hundredths up.`}` : state.rowing ? 'W and S to row, A and D to turn, E to step out.' : atBoat() ? 'E to sit in the boat.' : walker.borne > 0 ? 'The stream carries you to the beach.' : '';
  $('lake').textContent = `The lake stands ${water.level.toFixed(1)} m over the sea; ${Math.round(out)} cubic metres a second go out, 24 come in.`;
}

async function begin() {
  if (!gl) throw new Error('This page needs WebGL 2.');
  isle = JSON.parse($('isle').textContent);
  bin = await unpacked($('bin').textContent.trim());
  lay.lamps = new Float32Array(48);
  const h = heights(part('ground'), Wide);
  below = Rules.DamBelow$.make(floats('stream'), isle.bargeLies);
  water = Rules.DamWater$.make(floats('stored'));
  walker = Rules.DamBody$.make(h, floats('solids'), below);
  isle.pool = [5, -141];
  isle.poolHigh = floats('stream')[1];
  [boat.x, boat.z, boat.way] = [isle.landing[0] - 9, isle.landing[1] + 1, 4.4];
  laid();
  const image = $('sheet');
  await image.decode();
  gl.bindTexture(gl.TEXTURE_2D, (lay.sheet = gl.createTexture()));
  gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, false);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, image);
  gl.generateMipmap(gl.TEXTURE_2D);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAX_LEVEL, 6);
  hands();
  below.Step(0, 0.1);
  runs(0.1);
  ready = true;
  see(isle.stops[0]);
  $('wait').hidden = true;
  let was = performance.now(), slow = 0.016;
  const tick = (now) => {
    const dt = Math.min(0.1, (now - was) / 1000);
    was = now;
    if (!state.still) {
      state.time += dt;
      runs(dt);
      moves(dt);
      draw();
      heard(state, water, flows(), isle, dt);
      tells();
      slow = slow * 0.95 + dt * 0.05;
      if (slow > 0.032 && state.fine > 0.5) { state.fine *= 0.9; slow = 0.017; }
      if (document.body.classList.contains('counts')) $('count').textContent = `${Math.round(1 / Math.max(slow, 0.001))} a second, ${Math.round(state.counted.triangles / 1000)} thousand triangles, ${state.counted.draws} draws`;
    }
    requestAnimationFrame(tick);
  };
  requestAnimationFrame(tick);
}

window.dam = { state, draw, see, stand, runs, lets, views, high, boat, flows, tallied, walker: () => walker, water: () => water, below: () => below, isle: () => isle, get ready() { return ready; } };
if (location.hash.includes('counts')) document.body.classList.add('counts');
begin().catch((e) => { window.dam.trouble = e.message; $('wait').textContent = e.message; $('wait').hidden = false; console.error(e); });
