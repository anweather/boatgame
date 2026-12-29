// The castle island's page (#1823): the island as the game's own C# makes it, to walk on. It draws and asks; where feet stand and what stops them is the C#'s (rules.js, turned from CastleWalker.cs).
import { All } from './shaders.js';
import { lightAt } from './light.js';
import { cross, dot, flat, heights, looking, planes, program, seen, sub, unpacked, within } from './sums.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { alpha: false, antialias: true, powerPreference: 'high-performance', preserveDrawingBuffer: !!window.keepsPicture });
export const state = { eye: [-76, 3.4, -240], yaw: 0, pitch: 0, hour: 8.6, tide: 0, time: 0, people: 1, flying: false, fine: 1, wide: 62, far: null, still: false, counted: { triangles: 0, draws: 0 }, keys: new Set() };
const Half = 448, Wide = 897, Shade = 2048, progs = {};
let isle, bin, lay = {}, walker, koi, stood = 0, ready = false;

const part = (name) => (isle.parts[name] ? new Uint8Array(bin.buffer, isle.parts[name].from, isle.parts[name].bytes) : null);

function buffer(kind, data, use = gl.STATIC_DRAW) {
  const b = gl.createBuffer();
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, use);
  return b;
}

function texture(wide, high, inner, format, type, data, { smooth = false, mips = false, repeat = false } = {}) {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, inner, wide, high, 0, format, type, data);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, mips ? gl.LINEAR_MIPMAP_LINEAR : smooth ? gl.LINEAR : gl.NEAREST);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, smooth ? gl.LINEAR : gl.NEAREST);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, repeat ? gl.REPEAT : gl.CLAMP_TO_EDGE);
  if (mips) gl.generateMipmap(gl.TEXTURE_2D);
  return t;
}

function shape(name) {
  const p = isle.parts[name];
  if (!p) return null;
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, part(name));
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 20, 0);
  gl.vertexAttribPointer(1, 4, gl.BYTE, true, 20, 8);
  gl.vertexAttribPointer(2, 2, gl.SHORT, false, 20, 12);
  gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 20, 16);
  for (let k = 0; k < 4; k++) gl.enableVertexAttribArray(k);
  buffer(gl.ELEMENT_ARRAY_BUFFER, part(`${name}-tris`));
  return { name, vao, many: isle.parts[`${name}-tris`].many, middle: [...p.middle, p.scale], reach: p.reach, from: p.near || -1e9, till: p.till ?? 1e9, when: p.when ?? 0 };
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

function person(f) {
  const vao = gl.createVertexArray(), b = isle.parts[`${f.name}-bones`], turns = gl.createTexture();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, part(f.name));
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 20, 0);
  gl.vertexAttribPointer(1, 4, gl.BYTE, true, 20, 8);
  gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, false, 20, 12);
  gl.vertexAttribPointer(3, 4, gl.UNSIGNED_BYTE, true, 20, 16);
  for (let k = 0; k < 4; k++) gl.enableVertexAttribArray(k);
  buffer(gl.ELEMENT_ARRAY_BUFFER, part(`${f.name}-tris`));
  gl.bindTexture(gl.TEXTURE_2D, turns);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16F, f.wide, f.rows, 0, gl.RGBA, gl.HALF_FLOAT, new Uint16Array(part(`${f.name}-bones`).slice().buffer));
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
  return { ...f, vao, turns, many: isle.parts[`${f.name}-tris`].many, clock: f.starts, still: 0 };
}

function beast(name) {
  const p = isle.parts[name], places = gl.createBuffer(), pairs = [];
  gl.bindBuffer(gl.ARRAY_BUFFER, places);
  gl.bufferData(gl.ARRAY_BUFFER, part(name), gl.STATIC_DRAW);
  const paint = gl.createBuffer(), tris = gl.createBuffer();
  gl.bindBuffer(gl.ARRAY_BUFFER, paint);
  gl.bufferData(gl.ARRAY_BUFFER, part(`${name}-paint`), gl.STATIC_DRAW);
  for (let a = 0; a + 1 < p.frames; a++) {
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, places);
    for (const [k, f] of [[0, a], [2, a + 1]]) {
      gl.vertexAttribPointer(k, 4, gl.SHORT, false, 12, f * p.corners * 12);
      gl.vertexAttribPointer(k + 1, 4, gl.BYTE, true, 12, f * p.corners * 12 + 8);
    }
    gl.bindBuffer(gl.ARRAY_BUFFER, paint);
    gl.vertexAttribPointer(4, 4, gl.UNSIGNED_BYTE, true, 4, 0);
    for (let k = 0; k < 5; k++) gl.enableVertexAttribArray(k);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, tris);
    if (a === 0) gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, part(`${name}-tris`), gl.STATIC_DRAW);
    pairs.push(vao);
  }
  return { pairs, many: isle.parts[`${name}-tris`].many };
}

const floats = (name) => new Float32Array(part(name).slice().buffer), soft = (t) => t * t * (3 - 2 * t);

function drawFolk(prog, frame, eye, till) {
  if (state.people < 0.5 || !lay.goes) return;
  const g = lay.goes;
  lay.folk.forEach((f, k) => {
    const far = Math.hypot(g.x[k] - eye[0], g.y[k] - eye[1], g.z[k] - eye[2]);
    if (far > till || !within(frame, g.x[k], g.y[k] + 0.9, g.z[k], 1.6)) return;
    const [from, many, seconds] = f.clips[f.clips.length > 1 && f.still > 0.5 ? 1 : 0], t = (f.clock / seconds) * many, a = Math.floor(t);
    prog.set('turns', f.turns);
    prog.set('rows', [from + (a % many), from + ((a + 1) % many), t - a]);
    prog.set('stands', [g.x[k], g.y[k], g.z[k]]);
    prog.set('wayTo', g.way[k]);
    prog.set('looks', g.head[k]);
    prog.set('grain1', f.grain);
    prog.set('wideRow', f.wide);
    gl.bindVertexArray(f.vao);
    gl.drawElements(gl.TRIANGLES, f.many, gl.UNSIGNED_INT, 0);
    count(f.many, 'folk');
  });
}

function drawBeasts(prog, frame, eye, till) {
  if (state.people < 0.5 || !lay.wild) return;
  const w = lay.wild, one = (b, pair, share, x, y, z, way, tilt) => {
    if (Math.hypot(x - eye[0], y - eye[1], z - eye[2]) > till || !within(frame, x, y + 0.6, z, 1.4)) return;
    prog.set('stands', [x, y, z]);
    prog.set('wayTo', way);
    prog.set('share', share);
    prog.set('tilt', tilt);
    gl.bindVertexArray(b.pairs[pair]);
    gl.drawElements(gl.TRIANGLES, b.many, gl.UNSIGNED_INT, 0);
    count(b.many, 'beasts');
  };
  for (let k = 0; k < w.deer; k++) {
    const chew = 0.5 + 0.5 * Math.sin(state.time * 1.3 + k * 2.1), up = w.lifted[k];
    one(lay.deer, up < 0.02 ? 0 : 1, up < 0.02 ? chew : soft(up), lay.deerAt[k * 3], lay.deerAt[k * 3 + 1], lay.deerAt[k * 3 + 2], lay.deerWays[k], 0);
  }
  for (let k = 0; k < w.herons; k++) {
    const flies = w.flying[k];
    if (flies > 0) one(lay.heron, flies < 1 && flies < 0.5 ? 1 : 2, flies < 0.5 ? flies * 2 : 0.5 + 0.5 * Math.sin(w.beat[k]), w.x[k], w.y[k], w.z[k], w.way[k], 0);
    else one(lay.heron, 0, soft(Math.max(0, Math.min(1, 1.6 * Math.sin(state.time * 0.17 + k * 1.9)))), w.x[k], w.y[k], w.z[k], w.way[k], 0);
  }
}

function lives(dt) {
  if (!lay.goes) return;
  lay.goes.Step(state.eye[0], state.eye[2], dt);
  lay.wild.Step(state.eye[0], state.eye[2], dt);
  lay.folk.forEach((f, k) => {
    const goes = f.clips.length < 2 || lay.goes.going[k] > 0;
    f.still = goes ? 0 : 1;
    f.clock += dt * (f.clips.length > 1 && goes ? isle.paces[k] : 1);
  });
}

function groundPatch(n) {
  const v = [], t = [];
  const at = (x, y, deep) => v.push(x / n, y / n, deep) / 3 - 1;
  for (let y = 0; y <= n; y++) for (let x = 0; x <= n; x++) at(x, y, 0);
  for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) { const k = y * (n + 1) + x; t.push(k, k + 1, k + n + 2, k, k + n + 2, k + n + 1); }
  const skirt = (from, step) => { let was = -1, top = -1; for (let i = 0; i <= n; i++) { const k = from + step * i, low = at((k % (n + 1)), Math.floor(k / (n + 1)), 1); if (i > 0) t.push(top, k, low, top, low, was); was = low; top = k; } };
  skirt(0, 1);
  skirt(n * (n + 1), 1);
  skirt(0, n + 1);
  skirt(n, n + 1);
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, new Float32Array(v));
  gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
  gl.enableVertexAttribArray(0);
  buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(t));
  return { vao, many: t.length };
}

function seaPlane() {
  const v = [], t = [], rings = [0, 2, 4, 6.5, 9, 12, 15.5, 19.5, 24, 29, 35, 42, 51, 62, 76, 94, 118, 150, 200, 280, 420, 700, 1300, 2700, 6000, 16000], n = 72;
  for (const r of rings) for (let k = 0; k < n; k++) v.push(r * Math.cos((k * 2 * Math.PI) / n), r * Math.sin((k * 2 * Math.PI) / n));
  for (let r = 0; r + 1 < rings.length; r++) for (let k = 0; k < n; k++) { const a = r * n + k, b = r * n + ((k + 1) % n); t.push(a, b, b + n, a, b + n, a + n); }
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, new Float32Array(v));
  gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
  gl.enableVertexAttribArray(0);
  buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(t));
  return { vao, many: t.length };
}

function blades(many) {
  const v = [];
  v.push(-0.009, 0, 0, 0.009, 0, 0, 0, 1, 0);
  const roots = new Float32Array(many * 3);
  let seed = 7;
  const u = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
  for (let k = 0; k < many; k++) roots.set([u() * 24, u() * 24, u()], k * 3);
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, new Float32Array(v));
  gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
  buffer(gl.ARRAY_BUFFER, roots);
  gl.vertexAttribPointer(1, 3, gl.FLOAT, false, 0, 0);
  gl.vertexAttribDivisor(1, 1);
  gl.enableVertexAttribArray(0);
  gl.enableVertexAttribArray(1);
  buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint8Array([0, 1, 2]));
  return { vao, many };
}

function petals(many) {
  const v = new Float32Array(many * 3);
  let seed = 11;
  const u = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
  for (let k = 0; k < many; k++) v.set([u() * 26, u() * 7, u() * 26], k * 3);
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, v);
  gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
  gl.vertexAttribDivisor(0, 1);
  gl.enableVertexAttribArray(0);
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
  const fine = gl.getExtension('EXT_color_buffer_float') || gl.getExtension('EXT_color_buffer_half_float'), n = new Float32Array(Wide * Wide * 4), at = (i, j) => h[Math.max(0, Math.min(Wide - 1, j)) * Wide + Math.max(0, Math.min(Wide - 1, i))];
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
  return fine ? texture(Wide, Wide, gl.RGBA16F, gl.RGBA, gl.FLOAT, n, { smooth: true, mips: true }) : texture(Wide, Wide, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, Uint8Array.from(n, (v) => v * 255), { smooth: true, mips: true });
}

function groundOf(name) {
  const h = heights(part(name), Wide);
  return { h, high: texture(Wide, Wide, gl.R32F, gl.RED, gl.FLOAT, h), normals: normalsOf(h) };
}

function laid() {
  for (const [k, v] of Object.entries(All)) progs[k] = program(gl, v, k);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  lay.ground = groundOf('ground');
  lay.before = groundOf('before');
  const covered = (name) => texture(Wide, Wide, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, part(name) ?? new Uint8Array(Wide * Wide * 4), { smooth: true, mips: true });
  lay.cover = covered('cover');
  lay.coverBefore = part('coverbefore') ? covered('coverbefore') : lay.cover;
  lay.cover2 = covered('cover2');
  lay.patches = [56, 28, 14, 7].map(groundPatch);
  lay.sea = seaPlane();
  lay.built = isle.built.map(shape).filter(Boolean);
  lay.far = [shape('far')].filter(Boolean);
  lay.alive = (isle.alive ?? []).map(shape).filter(Boolean);
  lay.waters = (isle.waters ?? []).map(shape).filter(Boolean);
  lay.kinds = (isle.kinds ?? []).map((k) => ({ ...k, levels: k.levels.map(plant), stands: new Float32Array(part(k.stands).slice().buffer) }));
  lay.folk = (isle.folk ?? []).map(person);
  if (part('deer')) Object.assign(lay, { deer: beast('deer'), heron: beast('heron'), deerAt: floats('deerat'), deerWays: floats('deerways') });
  lay.blades = blades(22000);
  lay.petals = petals(700);
  lay.near = shadeMap();
  lay.farShade = shadeMap();
  lay.mirror = { t: texture(8, 8, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, null, { smooth: true }), f: gl.createFramebuffer(), d: gl.createRenderbuffer(), wide: 0 };
  const lamps = part('lamps');
  lay.lamps = lamps ? new Float32Array(lamps.slice().buffer) : new Float32Array(0);
}

function nearestLamps(eye) {
  const all = [];
  for (let k = 0; k < lay.lamps.length; k += 4) all.push([Math.hypot(lay.lamps[k] - eye[0], lay.lamps[k + 1] - eye[1], lay.lamps[k + 2] - eye[2]), k]);
  all.sort((a, b) => a[0] - b[0]);
  const out = new Float32Array(48);
  for (let i = 0; i < Math.min(12, all.length); i++) out.set(lay.lamps.subarray(all[i][1], all[i][1] + 4), i * 4);
  return out;
}

const made = new Map();

function picks(kind, frame, eye, look, wideness) {
  const lists = kind.levels.map(() => []), s = kind.stands, people = state.people > 0.5;
  for (let k = 0; k < s.length; k += 8) {
    const when = s[k + 7];
    if (when !== 0 && (when > 0) !== people) continue;
    const size = s[k + 5], x = s[k], y = s[k + 1], z = s[k + 2], r = kind.reach * size;
    if (!within(frame, x, y + kind.high * size * 0.5, z, r)) continue;
    const far = Math.hypot(x - eye[0], y - eye[1], z - eye[2]) * wideness;
    let l = kind.upto.findIndex((d) => far < d * size);
    if (l < 0) continue;
    if (look !== undefined) l = Math.max(l, look);
    lists[Math.min(l, lists.length - 1)].push(k);
  }
  return lists;
}

function drawPlants(prog, all, frame, eye, look) {
  const wideness = Math.tan((state.wide * Math.PI) / 360) / Math.tan((62 * Math.PI) / 360);
  gl.disable(gl.CULL_FACE);
  prog.set('sheet', lay.sheet);
  for (const kind of lay.kinds) {
    const lists = picks(kind, frame, eye, look, wideness);
    lists.forEach((list, l) => {
      if (!list.length) return;
      const mesh = kind.levels[l], data = made.get(mesh)?.length >= list.length * 8 ? made.get(mesh) : new Float32Array(Math.max(64, list.length * 2) * 8);
      made.set(mesh, data);
      list.forEach((k, i) => {
        const s = kind.stands, o = i * 8;
        data[o] = s[k];
        data[o + 1] = s[k + 1];
        data[o + 2] = s[k + 2];
        data[o + 3] = s[k + 6];
        data[o + 4] = Math.cos(s[k + 4]);
        data[o + 5] = Math.sin(s[k + 4]);
        data[o + 6] = s[k + 5];
        data[o + 7] = s[k + 5] * s[k + 3];
      });
      gl.bindVertexArray(mesh.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, mesh.stands);
      gl.bufferData(gl.ARRAY_BUFFER, data.subarray(0, list.length * 8), gl.STREAM_DRAW);
      prog.set('scale', mesh.scale);
      gl.drawElementsInstanced(gl.TRIANGLES, mesh.many, gl.UNSIGNED_INT, 0, list.length);
      count(mesh.many * list.length, `${kind.name.replace(/\d/g, "")} ${l}`);
    });
  }
}

const tallied = {};
function count(n, who = "rest") {
  if (!state.counting) return;
  state.counted.triangles += n / 3;
  tallied[who] = (tallied[who] ?? 0) + n / 3;
  state.counted.draws++;
}

function drawGround(prog, frame, eye, coarser = 0) {
  gl.disable(gl.CULL_FACE);
  const size = 56;
  for (let j = 0; j < 16; j++)
    for (let i = 0; i < 16; i++) {
      const x = i * size - Half, z = j * size - Half, mx = x + size / 2, mz = z + size / 2, off = Math.max(0, Math.hypot(mx - eye[0], mz - eye[2]) - size * 0.7), my = lay.ground.h[Math.round(mz + Half) * Wide + Math.round(mx + Half)];
      if (my < -14 || !within(frame, mx, my, mz, 58)) continue;
      const l = Math.min(3, (off < 12 ? 0 : off < 90 ? 1 : off < 300 ? 2 : 3) + coarser), m = lay.patches[l];
      prog.set('tile', [x, z, size, [1.5, 3, 6, 12][l]]);
      gl.bindVertexArray(m.vao);
      gl.drawElements(gl.TRIANGLES, m.many, gl.UNSIGNED_SHORT, 0);
      count(m.many, "ground");
    }
}

function drawBuilt(prog, list, frame, eye) {
  gl.disable(gl.CULL_FACE);
  for (const b of list) {
    if (b.when !== 0 && (b.when > 0) !== (state.people > 0.5)) continue;
    if (!within(frame, b.middle[0], b.middle[1], b.middle[2], b.reach)) continue;
    const off = Math.hypot(b.middle[0] - eye[0], b.middle[1] - eye[1], b.middle[2] - eye[2]) - b.reach * 0.6;
    if (off < b.from || off >= b.till) continue;
    prog.set('middle', b.middle);
    gl.bindVertexArray(b.vao);
    gl.drawElements(gl.TRIANGLES, b.many, gl.UNSIGNED_INT, 0);
    count(b.many, "built");
  }
}

function shadeOnce(map, sun, middle, half, eye, coarser, level) {
  const side = unitish(cross([0, 1, 0], sun)), up = cross(sun, side), look = { ahead: sun.map((v) => -v), right: side, up }, step = (half * 2) / Shade, snap = (v) => Math.round(v / step) * step, a = snap(dot(middle, side)), b = snap(dot(middle, up)), c = dot(middle, sun), at = [0, 1, 2].map((k) => side[k] * a + up[k] * b + sun[k] * c), key = `${a.toFixed(2)},${b.toFixed(2)},${sun.map((v) => v.toFixed(4))},${state.people}`;
  if (map.key === key && coarser > 1) return;
  map.key = key;
  map.view = flat(at, look, half, Math.max(260, half * 1.6));
  gl.bindFramebuffer(gl.FRAMEBUFFER, map.f);
  gl.viewport(0, 0, Shade, Shade);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.POLYGON_OFFSET_FILL);
  gl.polygonOffset(1.5, 2);
  const frame = planes(map.view), g = land();
  progs.ShadeGround.use({ view: map.view, ground: g.high, half1: Half });
  drawGround(progs.ShadeGround, frame, eye, coarser);
  progs.ShadeBuilt.use({ view: map.view });
  if (state.people > 0.5) drawBuilt(progs.ShadeBuilt, state.afar ? lay.far : lay.built, frame, eye);
  drawBuilt(progs.ShadeBuilt, lay.alive, frame, eye);
  if (coarser === 0) {
    progs.ShadeFolk.use({ view: map.view });
    drawFolk(progs.ShadeFolk, frame, eye, 60);
    progs.ShadeBeast.use({ view: map.view });
    drawBeasts(progs.ShadeBeast, frame, eye, 60);
  }
  if (lay.sheet) {
    progs.ShadePlant.use({ view: map.view, time: state.time, wind: state.wind });
    drawPlants(progs.ShadePlant, null, frame, eye, level);
  }
  gl.disable(gl.POLYGON_OFFSET_FILL);
}

const unitish = (a) => { const l = Math.hypot(...a) || 1; return a.map((v) => v / l); }, land = () => (state.people > 0.5 ? lay.ground : lay.before);

export function sized() {
  const w = Math.round(canvas.clientWidth * state.fine * Math.min(devicePixelRatio, 2)), h = Math.round(canvas.clientHeight * state.fine * Math.min(devicePixelRatio, 2));
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
}

function scene(view, frame, eye, look, common, { mirrored = false, aspect }) {
  const g = land(), covers = { cover: state.people > 0.5 ? lay.cover : lay.coverBefore, cover2: lay.cover2 }, tall = Math.tan((state.wide * Math.PI) / 360);
  progs.Ground.use({ ...common, view, ground: g.high, normals: g.normals, half1: Half, ...covers });
  drawGround(progs.Ground, frame, eye, mirrored ? 1 : 0);
  progs.Built.use({ ...common, view });
  if (state.people > 0.5) drawBuilt(progs.Built, state.afar ? lay.far : lay.built, frame, eye);
  drawBuilt(progs.Built, lay.alive, frame, eye);
  progs.Folk.use({ ...common, view });
  drawFolk(progs.Folk, frame, eye, 85);
  progs.Beast.use({ ...common, view });
  drawBeasts(progs.Beast, frame, eye, 130);
  if (lay.sheet) {
    gl.enable(gl.SAMPLE_ALPHA_TO_COVERAGE);
    progs.Plant.use({ ...common, view });
    drawPlants(progs.Plant, null, frame, eye, mirrored ? 1 : undefined);
    gl.disable(gl.SAMPLE_ALPHA_TO_COVERAGE);
  }
  if (!mirrored && Math.max(Math.abs(eye[0]), Math.abs(eye[2])) < Half && eye[1] - high(eye[0], eye[2]) < 14) {
    progs.Blade.use({ ...common, view, ground: g.high, normals: g.normals, half1: Half, ...covers });
    gl.bindVertexArray(lay.blades.vao);
    const n = Math.round(lay.blades.many * (state.grass ?? 1));
    gl.drawElementsInstanced(gl.TRIANGLES, 3, gl.UNSIGNED_BYTE, 0, n);
    count(3 * n, "blades");
  }
  const l = mirrored ? { ahead: [look.ahead[0], look.ahead[1], look.ahead[2]], right: look.right, up: look.up } : look;
  gl.depthFunc(gl.LEQUAL);
  progs.Sky.use({ ...common, ahead: l.ahead, right: l.right, upward: l.up, wide: [tall * aspect, tall] });
  gl.bindVertexArray(null);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.depthFunc(gl.LESS);
}

let lately = null;
function fieldBy(eye, look) {
  const [low, step] = isle.fields, flat = unitish([look.ahead[0], 0, look.ahead[2]]);
  if (eye[0] < -215 || eye[0] > -30 || eye[2] < -215 || eye[2] > 60) return null;
  let found = null;
  for (const far of [5, 9, 14, 20, 28, 38, 50]) {
    const x = eye[0] + flat[0] * far, z = eye[2] + flat[2] * far, h = lay.feet[Math.round(z + Half) * Wide + Math.round(x + Half)] + 0.16, k = Math.round((h - low) / step);
    if (h > eye[1] - 0.6 || Math.abs(low + k * step - h) > 0.004) continue;
    if (low + k * step === lately) return lately;
    found ??= low + k * step;
  }
  return (lately = found);
}

export function draw() {
  if (!ready) return;
  sized();
  const light = lightAt(state.hour), eye = state.eye, look = looking(state.yaw, state.pitch), aspect = canvas.width / canvas.height, high = (state.wide * Math.PI) / 180, view = seen(eye, look, high, aspect, 0.12, 14000), frame = planes(view), sea = state.tide;
  state.wind = [0.75, 0, 0.5];
  state.afar = Math.hypot(eye[0], eye[1], eye[2]) > 1150;
  Object.assign(state, { counting: false, counted: { triangles: 0, draws: 0 } });
  gl.enable(gl.DEPTH_TEST);
  gl.depthMask(true);
  gl.disable(gl.BLEND);
  const ahead = unitish([look.ahead[0], 0, look.ahead[2]]);
  shadeOnce(lay.near, light.sun, [eye[0] + ahead[0] * 24, Math.min(eye[1], 160), eye[2] + ahead[2] * 24], 38, eye, 0, 1);
  shadeOnce(lay.farShade, light.sun, [Math.round((Math.max(-240, Math.min(240, eye[0])) + ahead[0] * 90) / 40) * 40, 40, Math.round((Math.max(-240, Math.min(240, eye[2])) + ahead[2] * 90) / 40) * 40], 240, eye, 2, 2);
  const common = { eye, time: state.time, haze: light.haze, night: light.night, exposed: light.exposed, sun: light.sun, sunColour: light.sunColour, skyTop: light.skyTop, skyLow: light.skyLow, glow: light.glow, fromSky: light.fromSky, fromGround: light.fromGround, shadeNear: lay.near.t, shadeFar: lay.farShade.t, nearView: lay.near.view, farView: lay.farShade.view, lamps: nearestLamps(eye), people: state.people, sea, wind: state.wind, sheet: lay.sheet };
  const pond = isle.pond;
  let mirrorHigh = -99;
  const byPond = pond && Math.hypot(eye[0] - pond[0], eye[2] - pond[2]) < 60 && eye[1] > pond[1], field = byPond ? null : fieldBy(eye, look);
  if (state.people > 0.5 && (byPond || field !== null)) {
    const m = lay.mirror, w = canvas.width >> 1, h = canvas.height >> 1;
    if (m.wide !== w || m.high !== h) {
      Object.assign(m, { wide: w, high: h });
      gl.bindTexture(gl.TEXTURE_2D, m.t);
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, w, h, 0, gl.RGBA, gl.UNSIGNED_BYTE, null);
      gl.bindFramebuffer(gl.FRAMEBUFFER, m.f);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, m.t, 0);
      gl.bindRenderbuffer(gl.RENDERBUFFER, m.d);
      gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT24, w, h);
      gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, m.d);
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, m.f);
    gl.viewport(0, 0, w, h);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mirrorHigh = byPond ? pond[1] : field;
    const mv = seen(eye, look, high, aspect, 0.12, 14000, mirrorHigh), turned = { ahead: [look.ahead[0], -look.ahead[1], look.ahead[2]], right: [look.right[0], -look.right[1], look.right[2]], up: [look.up[0], -look.up[1], look.up[2]] }, clipped = planes(mv);
    clipped.push([0, 1, 0, -mirrorHigh + 0.3]);
    scene(mv, clipped, eye, turned, { ...common }, { mirrored: true, aspect });
  }
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, canvas.width, canvas.height);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  state.counting = true;
  for (const k of Object.keys(tallied)) delete tallied[k];
  scene(view, frame, eye, look, common, { aspect });
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  progs.Sea.use({ ...common, view, ground: land().high, half1: Half, cover2: lay.cover2 });
  gl.bindVertexArray(lay.sea.vao);
  gl.drawElements(gl.TRIANGLES, lay.sea.many, gl.UNSIGNED_SHORT, 0);
  count(lay.sea.many);
  if (state.people > 0.5) {
    progs.Still.use({ ...common, view, mirror: lay.mirror.t, dots: [canvas.width, canvas.height], mirrorHigh });
    drawBuilt(progs.Still, lay.waters, frame, eye);
    progs.Petal.use({ ...common, view, ground: land().high, half1: Half, cover2: lay.cover2, right: look.right, upward: look.up });
    gl.bindVertexArray(lay.petals.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, lay.petals.many);
  }
  gl.disable(gl.BLEND);
}

export function swim(dt) {
  lives(dt);
  if (!koi) return;
  stood = Math.hypot(state.eye[0] - swim.x, state.eye[2] - swim.z) > 0.03 ? 0 : stood + dt;
  [swim.x, swim.z] = [state.eye[0], state.eye[2]];
  koi.Step(state.eye[0], state.eye[2], stood, dt);
  for (const kind of lay.kinds.filter((k) => k.koi !== undefined))
    for (let i = 0, k = kind.koi; k < koi.x.length; k += 3, i++) {
      const s = kind.stands, o = i * 8;
      s[o] = koi.x[k];
      s[o + 1] = isle.pond[1] - 0.035;
      s[o + 2] = koi.z[k];
      s[o + 4] = koi.way[k];
    }
}

export function high(x, z) {
  const h = land().h, i = Math.max(0, Math.min(Wide - 2, Math.floor(x + Half))), j = Math.max(0, Math.min(Wide - 2, Math.floor(z + Half))), u = x + Half - i, v = z + Half - j, c = j * Wide + i;
  return (h[c] * (1 - u) + h[c + 1] * u) * (1 - v) + (h[c + Wide] * (1 - u) + h[c + Wide + 1] * u) * v;
}

export const views = {};

function moves(dt) {
  const k = state.keys, go = (a, b) => (k.has(a) ? 1 : 0) - (k.has(b) ? 1 : 0), f = go('KeyW', 'KeyS') || go('ArrowUp', 'ArrowDown'), r = go('KeyD', 'KeyA') || go('ArrowRight', 'ArrowLeft'), hurry = k.has('ShiftLeft') || k.has('ShiftRight'), look = looking(state.yaw, state.pitch);
  if (state.flying) {
    const speed = (hurry ? 60 : 16) * dt;
    for (let i = 0; i < 3; i++) state.eye[i] += (look.ahead[i] * f + look.right[i] * r) * speed;
    state.eye[1] = Math.max(state.eye[1], Math.max(high(state.eye[0], state.eye[2]), state.tide) + 0.4);
    return;
  }
  if (!walker) return;
  const speed = hurry ? 5.2 : 2.2, l = Math.hypot(f, r) || 1, s = Math.sin(state.yaw), c = Math.cos(state.yaw);
  walker.Step(((s * f + c * r) / l) * speed, ((c * f - s * r) / l) * speed, dt);
  const beat = Math.hypot(f, r) ? Math.sin(state.time * (hurry ? 11 : 7.5)) * 0.022 : 0;
  state.eye = [walker.x, Math.max(walker.y + 1.6 + beat, state.tide + 0.3), walker.z];
}

export function stand(x, z, y) {
  if (!walker) return;
  walker.Put(x, y ?? high(x, z) + 0.3, z);
  for (let i = 0; i < 40; i++) walker.Step(0, 0, 0.05);
  state.eye = [walker.x, walker.y + 1.6, walker.z];
}

function see(v) {
  Object.assign(state, { yaw: (v.yaw * Math.PI) / 180, pitch: ((v.pitch ?? 0) * Math.PI) / 180, wide: v.wide ?? 62, flying: !v.on });
  if (v.way) {
    const line = isle.ways.find((w) => w.name === v.way).line, k = Math.round(v.at * (line.length - 1)), a = line[Math.max(0, k - 1)], b = line[Math.min(line.length - 1, k + 1)];
    stand(line[k][0], line[k][1], line[k][2] + 0.2);
    Object.assign(state, { flying: false, yaw: Math.atan2(b[0] - a[0], b[1] - a[1]) + ((v.yaw ?? 0) * Math.PI) / 180 });
  } else if (v.on) stand(v.on[0], v.on[1], v.on[2]);
  else state.eye = [...v.eye];
  if (v.hour) state.hour = v.hour;
  if (v.tide !== undefined) state.tide = v.tide;
  state.people = v.before ? 0 : 1;
}

function hands() {
  const say = () => { $('hour').textContent = state.hour < 10 ? 'Morning' : state.hour < 16 ? 'Noon' : 'Lantern light'; $('tide').textContent = state.tide < -1 ? 'Low water' : 'High water'; $('people').textContent = state.people > 0.5 ? 'With people' : 'Before people'; };
  for (const v of isle.stops ?? []) {
    const b = document.createElement('button');
    b.textContent = v.name;
    b.onclick = () => { see(v); say(); canvas.focus(); };
    $('stops').append(b);
  }
  $('hour').onclick = () => { state.hour = state.hour < 10 ? 12.4 : state.hour < 16 ? 18.4 : 8.2; say(); };
  $('tide').onclick = () => { state.tide = state.tide < -1 ? 0 : isle.low; say(); };
  $('people').onclick = () => { state.people = 1 - state.people; state.flying = true; say(); };
  say();
  addEventListener('keydown', (e) => { if (e.code.startsWith('Arrow') || e.code === 'Space') e.preventDefault(); state.keys.add(e.code); if (e.code === 'KeyF') { state.flying = !state.flying; if (!state.flying) stand(state.eye[0], state.eye[2], state.eye[1]); } if (e.code === 'KeyH') document.body.classList.toggle('bare'); });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => state.keys.clear());
  let held = null;
  const turn = (x, y) => { state.yaw += x * 0.0023; state.pitch = Math.max(-1.5, Math.min(1.5, state.pitch - y * 0.0023)); };
  canvas.addEventListener('pointerdown', (e) => { held = [e.clientX, e.clientY]; canvas.setPointerCapture(e.pointerId); });
  canvas.addEventListener('pointermove', (e) => { if (!held) return; turn(-(e.clientX - held[0]) * 1.6, -(e.clientY - held[1]) * 1.6); held = [e.clientX, e.clientY]; });
  canvas.addEventListener('pointerup', () => { held = null; });
  canvas.addEventListener('wheel', (e) => { e.preventDefault(); state.wide = Math.max(12, Math.min(80, state.wide * Math.exp(e.deltaY * 0.001))); }, { passive: false });
}

export async function begin() {
  if (!gl) throw new Error('This page needs WebGL 2, which this browser does not give.');
  isle = JSON.parse($('isle').textContent);
  bin = await unpacked($('bin').textContent);
  laid();
  const rules = window.CastleRules;
  lay.feet = heights(part('feet'), Wide);
  if (rules && part('solids')) {
    walker = rules.CastleWalker$.make(lay.feet, new Float32Array(part('solids').slice().buffer));
    state.walker = walker;
    koi = rules.CastleKoi$.make();
    const told = floats('folktold'), herons = floats('heronsat');
    isle.paces = [];
    for (let k = 0, at = 0; k < lay.folk.length; k++, at += 6 + 3 * told[at]) isle.paces.push(Math.max(0.6, told[at + 1] / 1.25));
    lay.goes = rules.CastleFolkGoes$.make(told, lay.folk.length);
    lay.wild = rules.CastleWild$.make(herons, herons.length / 3, lay.deerAt, lay.deerAt.length / 3);
  }
  const picture = $('sheet');
  if (picture?.src) {
    await picture.decode();
    gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, false);
    lay.sheet = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, lay.sheet);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, await createImageBitmap(picture, { premultiplyAlpha: 'none', colorSpaceConversion: 'none' }));
    gl.generateMipmap(gl.TEXTURE_2D);
    gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
    gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAX_LEVEL, 6);
  }
  for (const v of isle.stops ?? []) views[v.key] = v;
  hands();
  ready = true;
  see((isle.stops ?? [])[0] ?? { eye: [-110, 3, -520], yaw: 5, pitch: 3 });
  $('wait').hidden = true;
  let was = performance.now(), slow = 0;
  const tick = (now) => {
    const dt = Math.min(0.1, (now - was) / 1000);
    was = now;
    if (!state.still) {
      state.time += dt;
      moves(dt);
      swim(dt);
      draw();
      slow = slow * 0.95 + dt * 0.05;
      if (slow > 0.03 && state.fine > 0.5) { state.fine *= 0.9; slow = 0.017; }
      $('count').textContent = document.body.classList.contains('counts') ? `${Math.round(1 / Math.max(slow, 0.001))} a second, ${Math.round(state.counted.triangles / 1000)} thousand triangles, ${state.counted.draws} draws` : '';
    }
    requestAnimationFrame(tick);
  };
  requestAnimationFrame(tick);
}

window.castle = { byKind: () => tallied, state, draw, see, swim, views, stand, high, walker: () => walker, koi: () => koi && [[...koi.x], [...koi.z]], kinds: () => lay.kinds, isle: () => isle, get ready() { return ready; } };
if (location.hash.includes('counts')) document.body.classList.add('counts');
begin().catch((e) => { window.castle.trouble = e.message; $('wait').textContent = e.message; $('wait').hidden = false; console.error(e); });
