// The page of the island cut in two (brief 421): fetches an island, lets one sail a raft past it and through it and walk from its beach to the wedged stone and the top, by the rules of sums.js, drawn by paints.js. The sun's shadow is laid again when the hour turns; the walls stand in the water's mirror.
import { eyeMatrix, linked, mirrored, program, sunMatrix, texture, told } from './gl.js';
import { Bird, Cast, Ground, Rock, Sea, Sky, Thing, Tree } from './paints.js';
import { cairn, pennant, raft as raftShape, tree } from './shapes.js';
import { Heard } from './sound.js';
import { Body, isleOf, raftFits, sailed, walked, windOf } from './sums.js';
import { Voyage, voyageOf } from './voyage.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' }), phone = matchMedia('(hover: none)').matches;
const Names = { red: 'The red island', honey: 'The honey island' }, Shade = phone ? 2048 : 4096, NearTrees = phone ? 90 : 170, FarTrees = phone ? 1500 : 4500, Strong = 2.5;
const Places = { by: ['Sail by, and watch it open', 'From a mile off, on the one course where daylight shows through'], mouth: ['At its mouth, the wind behind you', 'Straight in, under sail'], beach: ['The beach half way', 'On foot. A ravine climbs behind it'], stone: ['The wedged stone', 'On foot, high over the water'], landing: ['The landing outside', 'By raft, before the wooded valley'] };
const state = { walking: false, share: 1, t: 0.4, want: 0.4, yaw: 0, pitch: 0, mode: 'raft', open: [0, 0], fast: false, now: 1000, shout: [0, 0, 0, 0], isle: null }, hands = { keys: new Set(), stick: null, look: null, jump: false };
let journey = null, voyage = null, through = false, isle, wind, body, raft, drawn = null, heard = null, frame = 0, shadedAt = null, ways = null, notice = '', noticeTill = 0;

const made = {}, attributes = ['pos', 'way', 'look', 'stands', 'own', 'sits'];
function programs() {
  for (const [name, text] of Object.entries({ rock: Rock, cast: Cast, ground: Ground, sea: Sea, sky: Sky, tree: Tree, bird: Bird, thing: Thing })) {
    const p = program(gl, text);
    attributes.forEach((a, i) => gl.bindAttribLocation(p, i, a));
    gl.linkProgram(p);
    made[name] = p;
  }
}
const ready = (name) => (made[name].at ? made[name] : (made[name] = linked(gl, made[name])));

const buffer = (kind, data, use = gl.STATIC_DRAW) => {
  const b = gl.createBuffer();
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, use);
  return b;
};
const pointed = (i, size, type, norm, stride, off, each = 0) => {
  gl.enableVertexAttribArray(i);
  gl.vertexAttribPointer(i, size, type, norm, stride, off);
  gl.vertexAttribDivisor(i, each);
};
const shaped = ({ corners, tris }, more) => {
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(gl.ARRAY_BUFFER, corners);
  pointed(0, 3, gl.FLOAT, false, 44, 0);
  pointed(1, 4, gl.FLOAT, false, 44, 12);
  pointed(2, 4, gl.FLOAT, false, 44, 28);
  more?.();
  buffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  gl.bindVertexArray(null);
  return { vao, n: tris.length };
};

async function fetched(name, bar) {
  const facts = await (await fetch(`${name}.json`)).json();
  let done = 0;
  const parts = await Promise.all(Array.from({ length: facts.parts }, async (_, k) => {
    const text = atob(await (await fetch(`${name}-${k}.json`)).json()), bytes = Uint8Array.from(text, (c) => c.charCodeAt(0));
    bar(++done / facts.parts);
    return bytes;
  }));
  return isleOf(facts, await new Response(new Blob(parts).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

function wornOf(i) {
  const { n, step } = i.facts.ground, out = new Uint8Array(n * n * 4), put = (x, z, r, which, most) => {
    const a = (x + i.half) / step, b = (z + i.half) / step, k = r / step;
    for (let q = Math.max(0, Math.floor(b - k)); q <= Math.min(n - 1, b + k); q++)
      for (let p = Math.max(0, Math.floor(a - k)); p <= Math.min(n - 1, a + k); p++) {
        const at = (q * n + p) * 4 + which, s = Math.max(0, 1 - Math.hypot(p - a, q - b) / k);
        out[at] = Math.max(out[at], Math.min(255, 255 * most * Math.min(1, s * 1.8)));
      }
  }, way = i.facts.ravine;
  for (let k = 0; k + 1 < way.length; k++) for (let t = 0; t < 1; t += 0.12) {
    const x = way[k][0] + (way[k + 1][0] - way[k][0]) * t, z = way[k][1] + (way[k + 1][1] - way[k][1]) * t;
    put(x, z, 4.6, 0, 0.9);
    put(x, z, 15, 2, 0.62 * (1 - k / way.length));
  }
  put(...i.facts.beach, 40, 2, 0.4);
  for (let v = -i.longHalf; v < i.longHalf; v += 6) put(...i.at(i.mid(v), v), 18, 2, 0.4);
  const t = i.blob('trees', Float32Array);
  for (let k = 0; k < t.length; k += 6) put(t[k], t[k + 2], t[k + 3] * 0.5, 1, 1);
  return out;
}

function laid(i) {
  const { facts } = i, corners = buffer(gl.ARRAY_BUFFER, i.blob('corners', Uint8Array)), tris = i.blob('tris', Uint16Array), order = buffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  const pieces = facts.pieces.map(([x, y, z, a, b, c, first, , from, n]) => {
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, corners);
    pointed(0, 3, gl.UNSIGNED_SHORT, true, 16, first * 16);
    pointed(1, 4, gl.UNSIGNED_BYTE, true, 16, first * 16 + 8);
    pointed(2, 4, gl.UNSIGNED_BYTE, true, 16, first * 16 + 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, order);
    return { vao, lo: [x, y, z], size: [a, b, c], from: from * 2, n };
  });
  gl.bindVertexArray(null);
  const { n, step } = facts.ground, high = new Float32Array(n * n);
  for (let k = 0; k < n * n; k++) high[k] = (i.high[k] / 65535) * (facts.highest + facts.deepest) - facts.deepest;
  const plain = { filter: gl.NEAREST, format: gl.RED, inside: gl.R32F, type: gl.FLOAT }, tiles = [];
  for (let q = 0; q < n - 1; q += 64) for (let p = 0; p < n - 1; p += 64) {
    let most = -99, least = 999;
    for (let b = q; b <= Math.min(n - 1, q + 64); b += 2) for (let a = p; a <= Math.min(n - 1, p + 64); a += 2) (most = Math.max(most, high[b * n + a]), least = Math.min(least, high[b * n + a]));
    if (most > -11) tiles.push({ p, q, lo: [p * step - i.half, least, q * step - i.half], size: [64 * step, Math.max(1, most - least), 64 * step] });
  }
  const patch = new Uint16Array(32 * 32 * 6);
  for (let b = 0, k = 0; b < 32; b++) for (let a = 0; a < 32; a++) for (const t of [0, 33, 1, 1, 33, 34]) patch[k++] = b * 33 + a + t;
  const wave = new Uint16Array(160 * 160 * 6);
  for (let b = 0, k = 0; b < 160; b++) for (let a = 0; a < 160; a++) for (const t of [0, 161, 1, 1, 161, 162]) wave[k++] = b * 161 + a + t;
  const bare = (data) => {
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    buffer(gl.ELEMENT_ARRAY_BUFFER, data);
    gl.bindVertexArray(null);
    return { vao, n: data.length };
  };
  const all = i.blob('trees', Float32Array), kinds = [0, 1, 2].map((kind) => {
    const own = [];
    for (let k = 0; k < all.length; k += 6) if (all[k + 4] === kind) own.push([all[k], all[k + 1] - 0.35, all[k + 2], all[k + 3], (all[k] * 7.3) % 1, all[k + 5], (Math.abs(all[k + 2]) * 3.7) % 1, 0]);
    return { own, at: [true, false].map((near) => {
      const b = gl.createBuffer(), s = shaped(tree(kind, near), () => {
        gl.bindBuffer(gl.ARRAY_BUFFER, b);
        gl.bufferData(gl.ARRAY_BUFFER, own.length * 32, gl.DYNAMIC_DRAW);
        pointed(3, 4, gl.FLOAT, false, 32, 0, 1);
        pointed(4, 4, gl.FLOAT, false, 32, 16, 1);
      });
      return { ...s, b, count: 0 };
    }) };
  });
  const ledges = i.blob('ledges', Float32Array), sits = new Float32Array((ledges.length / 3) * 4), birds = gl.createVertexArray();
  for (let k = 0; k < ledges.length / 3; k++) sits.set([ledges[3 * k], ledges[3 * k + 1], ledges[3 * k + 2], (k * 0.61803) % 1], 4 * k);
  gl.bindVertexArray(birds);
  buffer(gl.ARRAY_BUFFER, sits);
  pointed(5, 4, gl.FLOAT, false, 16, 0, 1);
  gl.bindVertexArray(null);
  const wide = texture(gl, { wide: n, deep: n, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: wornOf(i), filter: gl.LINEAR });
  return { pieces, tiles, kinds, birds: { vao: birds, n: sits.length / 4 }, patch: bare(patch), wave: bare(wave), heights: texture(gl, { wide: n, deep: n, data: high, ...plain }), worn: wide, line: texture(gl, { wide: facts.line.n, deep: 1, inside: gl.RGBA32F, format: gl.RGBA, type: gl.FLOAT, data: i.cut, filter: gl.NEAREST }), laid: [i.half, n, step, 0] };
}

let shadeMap = null, shadeInto = null, mirror = null, things = null;
function targets(w, h) {
  if (!shadeMap) {
    shadeMap = texture(gl, { wide: Shade, deep: Shade, inside: gl.DEPTH_COMPONENT32F, format: gl.DEPTH_COMPONENT, type: gl.FLOAT, filter: gl.NEAREST });
    shadeInto = gl.createFramebuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, shadeInto);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, shadeMap, 0);
    gl.drawBuffers([gl.NONE]);
    gl.readBuffer(gl.NONE);
    things = { raft: shaped(raftShape()), pennant: shaped(pennant()), cairn: shaped(cairn()) };
  }
  if (mirror?.w === w && mirror.h === h) return;
  if (mirror) (gl.deleteTexture(mirror.t), gl.deleteRenderbuffer(mirror.d), gl.deleteFramebuffer(mirror.f));
  mirror = { w, h, t: texture(gl, { wide: w, deep: h, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }), d: gl.createRenderbuffer(), f: gl.createFramebuffer() };
  gl.bindRenderbuffer(gl.RENDERBUFFER, mirror.d);
  gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT24, w, h);
  gl.bindFramebuffer(gl.FRAMEBUFFER, mirror.f);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, mirror.t, 0);
  gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, mirror.d);
}

const hourOf = () => 6 + 12.4 * state.t;
function daylight() {
  const turn = ((hourOf() - 12) / 12) * Math.PI, tilt = 0.36, x = -Math.sin(turn), y = Math.cos(turn) * Math.cos(tilt), z = -Math.cos(turn) * Math.sin(tilt), l = Math.hypot(x, y, z), sun = [x / l, Math.max(y / l, 0.015), z / l];
  const up = Math.max(0, Math.min(1, sun[1] / 0.42)), low = 1 - up, mix = (a, b) => a.map((v, k) => v + (b[k] - v) * low * low);
  const strong = 0.25 + 0.75 * Math.min(1, sun[1] / 0.12);
  return { sun, sunLight: mix([3.1, 2.85, 2.45], [3.0, 1.42, 0.52]).map((v) => v * strong), skyHigh: mix([0.13, 0.27, 0.56], [0.13, 0.19, 0.36]), skyLow: mix([0.52, 0.65, 0.78], [0.72, 0.5, 0.36]) };
}

const inView = (m, lo, size) => {
  const out = [0, 0, 0, 0, 0];
  for (let k = 0; k < 8; k++) {
    const x = lo[0] + (k & 1 ? size[0] : 0), y = lo[1] + (k & 2 ? size[1] : 0), z = lo[2] + (k & 4 ? size[2] : 0);
    const a = m[0] * x + m[4] * y + m[8] * z + m[12], b = m[1] * x + m[5] * y + m[9] * z + m[13], w = m[3] * x + m[7] * y + m[11] * z + m[15];
    if (a < -w) out[0]++;
    if (a > w) out[1]++;
    if (b < -w) out[2]++;
    if (b > w) out[3]++;
    if (w < 0) out[4]++;
  }
  return !out.includes(8);
};

function shadeAgain(sun) {
  const moved = shadedAt ? Math.hypot(...sun.map((v, k) => v - shadedAt.sun[k])) : 9;
  if (moved < 0.0025) return;
  const ends = [0, 1, 2].map((k) => [0, isle.facts.high_ * 0.35, 0][k]), m = sunMatrix(sun, ends, isle.longHalf * 1.28, 1900);
  shadedAt = { sun: [...sun], m };
  gl.bindFramebuffer(gl.FRAMEBUFFER, shadeInto);
  gl.viewport(0, 0, Shade, Shade);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.POLYGON_OFFSET_FILL);
  gl.polygonOffset(1.5, 3);
  const p = ready('cast');
  gl.useProgram(p.p);
  told(gl, p, { shade: m });
  for (const c of drawn.pieces) {
    told(gl, p, { lo: c.lo, size: c.size });
    gl.bindVertexArray(c.vao);
    gl.drawElements(gl.TRIANGLES, c.n, gl.UNSIGNED_SHORT, c.from);
  }
  gl.disable(gl.POLYGON_OFFSET_FILL);
}

function treesSorted(eye) {
  if (drawn.sorted && Math.hypot(...eye.map((v, k) => v - drawn.sorted[k])) < 14) return;
  drawn.sorted = [...eye];
  for (const { own, at } of drawn.kinds) {
    const lists = [[], []];
    for (const t of own) {
      const off = Math.hypot(t[0] - eye[0], t[1] - eye[1], t[2] - eye[2]);
      if (off < FarTrees) lists[off < NearTrees ? 0 : 1].push(...t);
    }
    lists.forEach((l, k) => {
      gl.bindBuffer(gl.ARRAY_BUFFER, at[k].b);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, new Float32Array(l));
      at[k].count = l.length / 8;
    });
  }
}

const matrix = (x, y, z, yaw, pitch = 0, roll = 0) => {
  const [a, b, c, d, e, f] = [Math.cos(yaw), Math.sin(yaw), Math.cos(pitch), Math.sin(pitch), Math.cos(roll), Math.sin(roll)];
  return new Float32Array([a * e + b * d * f, c * f, -b * e + a * d * f, 0, -a * f + b * d * e, c * e, b * f + a * d * e, 0, b * c, -d, a * c, 0, x, y, z, 1]);
};
const waveAt = (x, z) => {
  const s = swells(), calm = wind.swell(x, z, state.open), h = s[0] * Math.sin((x * s[1] + z * s[2]) * 0.07 - state.now * 0.83) + 0.45 * s[0] * Math.sin((x * (s[1] + 0.5 * s[2]) + z * (s[2] - 0.5 * s[1])) * 0.135 - state.now * 1.15 + 1);
  return h * calm;
};
const swells = () => {
  const l = Math.hypot(...state.open) || 1;
  return [0.16 + 0.17 * l, state.open[0] / l, state.open[1] / l];
};

function eyeNow() {
  if (state.mode === 'foot') return [body.x, Math.max(body.y, -Body.floats) + Body.eye + (body.swims ? -0.05 : 0), body.z];
  const s = Math.sin(raft.yaw), c = Math.cos(raft.yaw), back = -2.7, y = waveAt(raft.x, raft.z);
  return [raft.x + back * s + 1.25 * c, 2.1 + y, raft.z + back * c - 1.25 * s];
}

function draw() {
  const big = Math.min(devicePixelRatio || 1, phone ? 1.4 : 1.6) * state.share, w = Math.max(2, Math.round(innerWidth * big)), h = Math.max(2, Math.round(innerHeight * big));
  if (canvas.width !== w || canvas.height !== h) (canvas.width = w, canvas.height = h);
  targets(Math.max(2, w >> 1), Math.max(2, h >> 1));
  const day = daylight(), eye = eyeNow(), way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], fov = innerWidth < innerHeight ? 78 : 64, m = eyeMatrix(eye, way, fov, w / h, state.mode === 'foot' ? 0.2 : 0.35, 26000);
  shadeAgain(day.sun);
  treesSorted(eye);
  const { along, across, dip, tint } = isle.facts, fall = wind.fallNow(state.open, state.now), gusts = journey || state.blows === 'along' ? voyage.gust(state.now, 0) : null, share = wind.share(state.open);
  const same = { ...day, eye, now: state.now, tint, shade: shadedAt.m, shaded: shadeMap, shadeTexel: 1 / Shade, dip, heights: drawn.heights, worn: drawn.worn, line: drawn.line, laid: drawn.laid, lined: [isle.facts.line.from, isle.facts.line.step, isle.facts.line.n, isle.longHalf], ways: [...across, ...along], blows: state.open, fall: gusts ? [gusts.v, 0, gusts.dark * share] : [fall.v, fall.gust, fall.dark * (1 - share)], shout: state.shout };
  const pass = (seen, back, clip) => {
    const use = (name, more) => {
      const p = ready(name);
      gl.useProgram(p.p);
      told(gl, p, { ...same, seen, clip, ...more });
      return p;
    };
    let p = use('rock');
    for (const c of drawn.pieces) {
      if (!inView(seen, c.lo, c.size)) continue;
      told(gl, p, { lo: c.lo, size: c.size });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.n, gl.UNSIGNED_SHORT, c.from);
    }
    p = use('ground');
    gl.bindVertexArray(drawn.patch.vao);
    for (const t of drawn.tiles) {
      if (!inView(seen, t.lo, t.size)) continue;
      const off = Math.hypot(Math.max(t.lo[0] - eye[0], 0, eye[0] - t.lo[0] - t.size[0]), Math.max(t.lo[2] - eye[2], 0, eye[2] - t.lo[2] - t.size[2])), near = off < 420;
      for (const [a, b] of near ? [[0, 0], [32, 0], [0, 32], [32, 32]] : [[0, 0]]) {
        gl.uniform3i(p.at.patchAt.where, t.p + a, t.q + b, near ? 1 : 2);
        gl.drawElements(gl.TRIANGLES, drawn.patch.n, gl.UNSIGNED_SHORT, 0);
      }
    }
    use('tree');
    for (const { at } of drawn.kinds) at.forEach((s) => {
      if (!s.count) return;
      gl.bindVertexArray(s.vao);
      gl.drawElementsInstanced(gl.TRIANGLES, s.n, gl.UNSIGNED_SHORT, 0, s.count);
    });
    const y = waveAt(raft.x, raft.z), s = Math.sin(raft.yaw), c = Math.cos(raft.yaw), tip = Math.atan2(waveAt(raft.x + 4 * s, raft.z + 4 * c) - waveAt(raft.x - 4 * s, raft.z - 4 * c), 8), lean = Math.atan2(waveAt(raft.x + 2 * c, raft.z - 2 * s) - waveAt(raft.x - 2 * c, raft.z + 2 * s), 4), here = raft.wind ?? [0, 0], strong = Math.hypot(...here), belly = raft.sail ? Math.max(-1, Math.min(1.25, (here[0] * s + here[1] * c) * 0.55)) + 0.05 * Math.sin(state.now * 2.3) : -9;
    p = use('thing', { stood: matrix(raft.x, y + 0.12, raft.z, raft.yaw, -tip * 0.8, lean * 0.6), belly });
    gl.bindVertexArray(things.raft.vao);
    gl.drawElements(gl.TRIANGLES, things.raft.n, gl.UNSIGNED_SHORT, 0);
    told(gl, p, { stood: matrix(raft.x + 0.9 * s, y + 8.5, raft.z + 0.9 * c, Math.atan2(here[0], here[1]) + 0.12 * Math.sin(state.now * 5), Math.min(1, 0.9 / (0.3 + strong)) * 0.9), belly: 0 });
    gl.bindVertexArray(things.pennant.vao);
    gl.drawElements(gl.TRIANGLES, things.pennant.n, gl.UNSIGNED_SHORT, 0);
    const { stone, side } = isle.facts, turned = Math.sign(isle.facts.stoneAt - isle.facts.beachAt), cx = stone[0] + across[0] * side * 5.4 - along[0] * turned * 5, cz = stone[2] + across[1] * side * 5.4 - along[1] * turned * 5;
    told(gl, p, { stood: matrix(cx, isle.stood(cx, cz) - 0.04, cz, 0.4), belly: 0 });
    gl.bindVertexArray(things.cairn.vao);
    gl.drawElements(gl.TRIANGLES, things.cairn.n, gl.UNSIGNED_SHORT, 0);
    if (Math.hypot(eye[0], eye[2]) < 1800) {
      use('bird');
      gl.bindVertexArray(drawn.birds.vao);
      gl.drawArraysInstanced(gl.TRIANGLES, 0, 9, drawn.birds.n);
    }
    use('sky', { back, solid: 1 });
    gl.depthFunc(gl.LEQUAL);
    gl.bindVertexArray(drawn.patch.vao);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthFunc(gl.LESS);
    return use;
  };
  gl.enable(gl.DEPTH_TEST);
  gl.bindFramebuffer(gl.FRAMEBUFFER, mirror.f);
  gl.viewport(0, 0, mirror.w, mirror.h);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  gl.activeTexture(gl.TEXTURE0 + 5);
  gl.bindTexture(gl.TEXTURE_2D, null);
  const flipped = new Float32Array(m.back);
  for (const k of [1, 5, 9, 13]) flipped[k] *= -1;
  pass(mirrored(m.seen, 0), flipped, -0.05);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, w, h);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  const use = pass(m.seen, m.back, -999);
  use('sea', { middle: [Math.round(eye[0] / 4) * 4, Math.round(eye[2] / 4) * 4], swells: swells(), mirror: mirror.t, screen: [w, h], raft: [raft.x, raft.z, Math.min(1, Math.hypot(raft.vx, raft.vz) / 2)] });
  gl.bindVertexArray(drawn.wave.vao);
  gl.drawElements(gl.TRIANGLES, drawn.wave.n, gl.UNSIGNED_SHORT, 0);
  gl.bindVertexArray(null);
}

const says = (text, lasts = 5) => {
  notice = text;
  noticeTill = performance.now() + lasts * 1000;
};
const blowing = {
  along: ['Along the cut', () => isle.facts.along.map((x) => x * Strong * state.enters)],
  against: ['Against you in the cut', () => isle.facts.along.map((x) => -x * Strong * state.enters)],
  across: ['Across the cut', () => isle.facts.across.map((x) => x * Strong * 1.05)],
  light: ['Hardly any', () => isle.facts.along.map((x) => x * 0.35)],
};
function blow(which) {
  journey = null;
  state.blows = which;
  state.open = blowing[which][1]();
  for (const b of $('winds').children) b.setAttribute('aria-pressed', b.dataset.wind === which);
}

function ashore() {
  let best = null;
  for (let r = 2; r < 11 && !best; r += 0.75) for (let a = 0; a < 6.28; a += 0.2) {
    const x = raft.x + r * Math.sin(a), z = raft.z + r * Math.cos(a), y = isle.stood(x, z);
    if (y > -0.9 && y < 2.4 && (!best || Math.abs(y - 0.4) < Math.abs(best.y - 0.4))) best = { x, z, y };
  }
  return best;
}
function steps() {
  if (state.mode === 'raft') {
    const at = ashore();
    if (!at) return says('Nothing here to step onto. Come closer to a beach or a ledge.');
    body = { ...at, up: 0, down: true, yaw: state.yaw, swims: false };
    state.mode = 'foot';
    raft.sail = false;
    return;
  }
  if (Math.hypot(raft.x - body.x, raft.z - body.z) < 14 && body.y < 4) {
    state.mode = 'raft';
    return;
  }
  const { beach, landing, inland, side } = isle.facts, inCut = Math.hypot(body.x - beach[0], body.z - beach[1]) < Math.hypot(body.x - landing[0], body.z - landing[1]);
  if (inCut) moor(...isle.at(isle.mid(isle.facts.beachAt) + side * 5, isle.facts.beachAt), Math.atan2(isle.facts.along[0], isle.facts.along[1]));
  else moor(landing[0] - inland[0] * 24, landing[1] - inland[1] * 24, Math.atan2(inland[0], inland[1]));
  says(inCut ? 'Your friend brings the raft to the beach in the cut.' : 'Your friend brings the raft to the landing.');
}
function moor(x, z, yaw, sail = false) {
  raft = { x, z, yaw, vx: 0, vz: 0, sail, wind: [0, 0], strong: 0 };
  for (let k = 0; k < 40 && !raftFits(isle, raft); k++) {
    const [u, v] = isle.inCut(raft.x, raft.z), [cx, cz] = Math.abs(v) < isle.longHalf ? isle.at(isle.mid(v), v) : [raft.x * 1.1, raft.z * 1.1], l = Math.hypot(cx - raft.x, cz - raft.z) || 1;
    raft.x += (cx - raft.x) / l;
    raft.z += (cz - raft.z) / l;
  }
}
function shouts() {
  const [x, y, z] = eyeNow();
  state.shout = [x, y, z, state.now];
  heard?.shout();
}

function setsSail() {
  journey = voyage.begun();
  state.enters = voyage.enters;
  state.mode = 'raft';
  state.fast = false;
  state.blows = '';
  state.t = state.want = Voyage.Morning;
  state.open = voyage.wind(journey, state.now);
  moor(...voyage.begins, Math.atan2(...voyage.sets), true);
  const to = Math.atan2(-raft.x, -raft.z), off = Math.atan2(Math.sin(to - raft.yaw), Math.cos(to - raft.yaw));
  state.yaw = raft.yaw + off * 0.55;
  state.pitch = 0.05;
  told_ = '';
}
let told_ = '';
const lines = {
  along: () => `Sail along it. It looks whole from here.${phone ? '' : ' A and D steer, Shift hurries.'}`,
  daylight: () => 'There. Daylight, right through it.',
  in: () => `Turn in. The wind is coming round behind you.`,
  between: () => 'The dark patches on the water are gusts. You see them before you feel them.',
  beach: () => `A beach. ${phone ? 'Go ashore' : 'E steps ashore'}, if you like: the ravine behind it leads up.`,
  stone: () => `Look up. ${phone ? 'Shout' : 'Q shouts'}, and hear it come back.${phone ? '' : ' F lowers the sail.'}`,
  out: () => 'You are through. Look back. Every place is open to you now, under Wind and hour.',
};
function journeys() {
  if (!journey) return;
  if (state.mode === 'raft') journey = voyage.goes(journey, raft.x, raft.z, state.now);
  state.open = voyage.wind(journey, state.now);
  state.want = voyage.hour(journey);
  $('hour').value = hourOf();
  const v = isle.inCut(raft.x, raft.z)[1] * voyage.enters, near = (at) => Math.abs(v - at * voyage.enters) < 45;
  const say = journey.stage === 'along' && voyage.opened(raft.x, raft.z) ? 'daylight' : journey.stage === 'between' ? (near(isle.facts.beachAt) ? 'beach' : near(isle.facts.stoneAt) || v > isle.facts.stoneAt * voyage.enters - 90 && v < isle.facts.stoneAt * voyage.enters ? 'stone' : v < -0.35 * isle.longHalf ? 'between' : told_) : journey.stage;
  if (say !== told_ && lines[say] && !(say === 'along' && told_ === 'daylight')) says(lines[(told_ = say)](), say === 'out' ? 14 : 9);
  if (journey.stage === 'out' && !through) {
    through = true;
    try {
      localStorage.setItem('cut-through', '1');
    } catch {}
    offered();
  }
}

function placed(which) {
  journey = null;
  const f = isle.facts, L = isle.longHalf, toward = (a, b) => Math.atan2(b[0] - a[0], b[1] - a[1]);
  state.enters = Math.sign(f.stoneAt - f.beachAt);
  state.mode = 'raft';
  state.pitch = 0;
  state.fast = false;
  state.t = state.want = { by: 0.36, mouth: 0.4, beach: 0.45, stone: 0.72, landing: 0.33 }[which];
  if (which === 'mouth') {
    const v = -state.enters * (L + 120), at = isle.at(isle.mid(v), v);
    moor(...at, Math.atan2(f.along[0] * state.enters, f.along[1] * state.enters), true);
    state.yaw = raft.yaw;
    state.pitch = 0.1;
    blow('along');
  } else if (which === 'by') {
    state.blows = '';
    const a = ((f.opens[0] - 4.4) * Math.PI) / 180 + (state.enters > 0 ? Math.PI : 0), off = 1450, at = [Math.sin(a) * off, Math.cos(a) * off], goes = [Math.cos(a), -Math.sin(a)];
    moor(...at, Math.atan2(...goes), true);
    state.open = goes.map((x) => x * Strong);
    state.yaw = toward(at, [0, 0]);
    state.pitch = 0.05;
    for (const b of $('winds').children) b.setAttribute('aria-pressed', false);
  } else if (which === 'landing') {
    const at = [0, 1].map((k) => f.landing[k] - f.inland[k] * 95);
    moor(...at, Math.atan2(...f.inland));
    state.yaw = raft.yaw;
    state.pitch = 0.14;
    blow('light');
  } else {
    const v = f.beachAt, way = Math.atan2(f.along[0], f.along[1]);
    moor(...isle.at(isle.mid(v) + f.side * 5, v), way);
    blow('along');
    state.mode = 'foot';
    if (which === 'beach') {
      body = { x: f.beach[0], z: f.beach[1], y: isle.stood(...f.beach), up: 0, down: true, yaw: 0, swims: false };
      const ahead = f.beachAt + state.enters * 62, on = isle.at(isle.mid(ahead), ahead);
      state.yaw = toward(f.beach, on);
      state.pitch = 0.3;
    } else {
      const x = f.stone[0] + f.across[0] * f.side * 2 - f.along[0] * state.enters * 6.1, z = f.stone[2] + f.across[1] * f.side * 2 - f.along[1] * state.enters * 6.1;
      body = { x, z, y: isle.stood(x, z), up: 0, down: true, yaw: 0, swims: false };
      state.yaw = toward([x, z], isle.at(isle.mid(f.beachAt), f.beachAt));
      state.pitch = -0.56;
    }
  }
  $('hour').value = hourOf();
}

function hears() {
  const k = hands.keys, x = (k.has('KeyD') || k.has('ArrowRight') ? 1 : 0) - (k.has('KeyA') || k.has('ArrowLeft') ? 1 : 0), z = (k.has('KeyW') || k.has('ArrowUp') ? 1 : 0) - (k.has('KeyS') || k.has('ArrowDown') ? 1 : 0), s = hands.stick;
  return { x: Math.max(-1, Math.min(1, x + (s?.x ?? 0))), z: Math.max(-1, Math.min(1, z + (s?.z ?? 0))), runs: k.has('ShiftLeft') || k.has('ShiftRight') || Math.hypot(s?.x ?? 0, s?.z ?? 0) > 0.93 };
}

const gusty = () => (journey || state.blows === 'along' ? { ...wind, at: (x, z, w, now) => {
  const [u, v] = isle.inCut(x, z), more = 1 + Voyage.GustMore * voyage.gust(now, v).felt * wind.inside(u, v, w) * wind.share(w);
  return wind.at(x, z, w, now).map((k) => k * more);
} } : wind);
function looksAhead(dt) {
  if (!journey || state.mode !== 'raft' || performance.now() - (state.looked ?? 0) < 5000) return;
  const to = Math.atan2(-raft.x, -raft.z) - raft.yaw, want = journey.stage === 'along' ? Math.max(-0.95, Math.min(0.95, Math.atan2(Math.sin(to), Math.cos(to)) * 0.78)) : 0, off = Math.atan2(Math.sin(state.yaw - raft.yaw), Math.cos(state.yaw - raft.yaw));
  state.yaw += Math.atan2(Math.sin(want - off), Math.cos(want - off)) * (1 - Math.exp(-0.5 * dt));
  state.pitch += ((journey.stage === 'between' ? 0.17 : 0.06) - state.pitch) * (1 - Math.exp(-0.35 * dt));
}
function moves(dt) {
  const h = hears(), fast = state.mode === 'raft' && (state.fast || h.runs && !hands.stick) ? 4 : 1;
  state.t += Math.max(-dt * 0.4, Math.min(dt * 0.4, state.want - state.t));
  for (let n = 0; n < fast; n++) {
    state.now += dt;
    journeys();
    const was = raft.yaw, felt = gusty();
    raft = sailed(isle, felt, raft, state.mode === 'raft' ? { row: h.z > 0 ? h.z : h.z * 0.6, turn: h.x } : { row: 0, turn: 0 }, state.mode === 'raft' ? state.open : [0, 0], state.now, dt);
    if (state.mode === 'raft') state.yaw += raft.yaw - was;
  }
  looksAhead(dt * fast);
  if (state.mode === 'foot') {
    body = walked(isle, { ...body, yaw: state.yaw }, { ...h, jumps: hands.jump }, dt);
    hands.jump = false;
  }
  const at = state.mode === 'raft' ? raft : body, [u, v] = isle.inCut(at.x, at.z), inside = Math.abs(v) < isle.longHalf && Math.abs(u - isle.mid(v)) < 60 ? 1 : 0;
  heard?.tells({ strong: Math.hypot(...gusty().at(at.x, at.z, state.open, state.now)), speed: state.mode === 'raft' ? Math.hypot(raft.vx, raft.vz) : 0.3, inside, middle: Math.sqrt(Math.max(0, 1 - Math.abs(v) / isle.longHalf)), rows: state.mode === 'raft' && Math.abs(h.z) > 0.2 }, dt);
}

function telling() {
  const near = state.mode === 'foot' && Math.hypot(raft.x - body.x, raft.z - body.z) < 14 && body.y < 4, touch = phone ? '' : 'E: ';
  let text = '';
  if (performance.now() < noticeTill) text = notice;
  else if (near) text = `${touch}back to the raft`;
  else if (state.mode === 'foot') text = body.swims ? `You are in the water. ${touch}call the raft` : '';
  else if (raft.touched) text = 'She rubs along the rock.';
  else if (Math.hypot(raft.vx, raft.vz) < 1.2 && ashore()) text = `${touch}step ashore`;
  if ($('tells').textContent !== text) $('tells').textContent = text;
  $('tells').hidden = !text;
  const step = state.mode === 'raft' ? 'Ashore' : near ? 'Aboard' : 'Call raft';
  if ($('step').textContent !== step) $('step').textContent = step;
  $('sail').hidden = $('fast').hidden = state.mode !== 'raft';
  $('sail').setAttribute('aria-pressed', raft.sail);
  $('fast').setAttribute('aria-pressed', state.fast);
}

let last = 0, slow = 0;
function turn(t) {
  requestAnimationFrame(turn);
  const dt = Math.min(0.05, (t - last) / 1000 || 0.016);
  slow = slow * 0.94 + ((t - last) || 16) * 0.06;
  last = t;
  if (!drawn || document.hidden) return;
  if (state.walking) moves(dt);
  else {
    state.now += dt;
    state.yaw += dt * 0.004;
  }
  if (++frame % 45 === 0 && !location.hash.includes('debug')) state.share = slow > 27 ? Math.max(0.45, state.share * 0.88) : slow < 17.5 ? Math.min(1, state.share * 1.04) : state.share;
  draw();
  if (state.walking) telling();
}

async function goes(name, place) {
  if (state.busy) return;
  state.busy = true;
  for (const b of $('ways').querySelectorAll('button')) b.disabled = true;
  if (state.isle !== name) {
    try {
      const i = await fetched(name, (s) => ($('bar').style.width = `${100 * s}%`));
      isle = i;
      wind = windOf(i);
      voyage = voyageOf(i);
      shadedAt = null;
      drawn = laid(i);
      state.isle = name;
    } catch (e) {
      $('says').textContent = `The island did not come through (${e.message}). Choose a place to try again.`;
      state.busy = false;
      $('bar').style.width = '0';
      for (const b of $('ways').querySelectorAll('button')) b.disabled = false;
      return;
    }
  }
  canvas.classList.add('drawn');
  $('bar').style.width = '0';
  if (place === 'voyage') setsSail();
  else placed(place);
  for (const b of $('ways').querySelectorAll('button')) b.disabled = false;
  state.busy = false;
  state.walking = true;
  window.walk.drawn.town.facts.eyes = eyes();
  $('first').hidden = true;
  $('more').hidden = false;
  $('hands').hidden = false;
  if (place !== 'voyage') says({ by: 'Keep her on this course and watch the cliff.', mouth: 'Steer with A and D. The dark patches on the water are the wind.', beach: 'Look up. The way there begins behind the beach.', stone: 'Look down.', landing: 'Row in. The valley leads up to the top.' }[place], 7);
}
const eyes = () => {
  const f = isle.facts, a = isle.at(isle.mid(0), 0);
  return [{ name: 'beach', eye: [f.beach[0], 5, f.beach[1]] }, { name: 'stone', eye: [f.stone[0], f.stoneHigh, f.stone[2]] }, { name: 'landing', eye: [f.landing[0], 3, f.landing[1]] }, { name: 'water', eye: [a[0], 0, a[1]] }, { name: 'top', eye: [f.top[0], 0, f.top[1]] }];
};
function opens() {
  if (document.pointerLockElement) document.exitPointerLock();
  state.walking = false;
  $('first').hidden = false;
  for (const id of ['more', 'hands', 'tells']) $(id).hidden = true;
}

function choice(what, how, name, place) {
  const b = document.createElement('button'), s = document.createElement('small');
  b.textContent = what;
  s.textContent = how;
  b.append(s);
  b.addEventListener('click', () => {
    try {
      heard ??= new Heard();
      heard.c.resume();
    } catch {
      heard = null;
    }
    goes(name, place);
  });
  $('ways').append(b);
}
function offered() {
  $('ways').replaceChildren();
  $('winds').hidden = $('hours').hidden = !through;
  $('again').textContent = through ? 'Other places' : 'Begin again';
  if (!through) return choice('Set sail', 'Along the island, and in where it opens', 'red', 'voyage');
  for (const [name, title] of Object.entries(Names)) {
    const h = document.createElement('h2');
    h.textContent = title;
    $('ways').append(h);
    choice('The whole voyage', 'Along it, in where it opens, and out into the evening', name, 'voyage');
    for (const [place, [what, how]] of Object.entries(Places)) if (name === 'red' || ['mouth', 'stone'].includes(place)) choice(what, how, name, place);
  }
}

function begins() {
  try {
    through = Boolean(localStorage.getItem('cut-through'));
  } catch {}
  if (location.hash.includes('debug')) through = true;
  offered();
  for (const [which, [title]] of Object.entries(blowing)) {
    const b = document.createElement('button');
    b.textContent = title;
    b.dataset.wind = which;
    b.addEventListener('click', () => blow(which));
    $('winds').append(b);
  }
  $('hour').addEventListener('input', () => ((journey = null), (state.want = ($('hour').value - 6) / 12.4)));
  $('again').addEventListener('click', opens);
  $('sail').addEventListener('click', () => (raft.sail = !raft.sail));
  $('step').addEventListener('click', steps);
  $('shout').addEventListener('click', shouts);
  $('fast').addEventListener('click', () => (state.fast = !state.fast));
  addEventListener('keydown', (e) => {
    if (!state.walking || e.target.matches?.('input')) return;
    if (e.code === 'Space') e.preventDefault();
    if (e.repeat) return;
    hands.keys.add(e.code);
    if (e.code === 'KeyE') steps();
    if (e.code === 'KeyF' && state.mode === 'raft') raft.sail = !raft.sail;
    if (e.code === 'KeyQ') shouts();
    if (e.code === 'Space') hands.jump = true;
    if (e.code === 'Escape' && !document.pointerLockElement) opens();
  });
  addEventListener('keyup', (e) => hands.keys.delete(e.code));
  addEventListener('blur', () => hands.keys.clear());
  const looks = (dx, dy, k) => {
    state.looked = performance.now();
    state.yaw += dx * k;
    state.pitch = Math.max(-1.5, Math.min(1.5, state.pitch - dy * k));
  };
  canvas.addEventListener('click', () => !phone && state.walking && canvas.requestPointerLock?.()?.catch?.(() => {}));
  addEventListener('mousemove', (e) => state.walking && (document.pointerLockElement ? looks(e.movementX, e.movementY, 0.0021) : e.buttons && e.target === canvas && looks(-e.movementX, -e.movementY, 0.003)));
  const touches = new Map();
  canvas.addEventListener('touchstart', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) touches.set(t.identifier, { left: t.clientX < innerWidth * 0.45, x: t.clientX, y: t.clientY, from: [t.clientX, t.clientY], at: performance.now(), far: 0 });
  }, { passive: false });
  canvas.addEventListener('touchmove', (e) => {
    e.preventDefault();
    for (const t of e.changedTouches) {
      const was = touches.get(t.identifier);
      if (!was) continue;
      was.far += Math.hypot(t.clientX - was.x, t.clientY - was.y);
      if (was.left) hands.stick = { x: Math.max(-1, Math.min(1, (t.clientX - was.from[0]) / 58)), z: Math.max(-1, Math.min(1, (was.from[1] - t.clientY) / 58)) };
      else looks(-(t.clientX - was.x), -(t.clientY - was.y), 0.0048);
      (was.x = t.clientX, was.y = t.clientY);
    }
  }, { passive: false });
  const ends = (e) => {
    for (const t of e.changedTouches) {
      const was = touches.get(t.identifier);
      if (was?.left) hands.stick = null;
      else if (was && was.far < 12 && performance.now() - was.at < 260) hands.jump = true;
      touches.delete(t.identifier);
    }
  };
  canvas.addEventListener('touchend', ends);
  canvas.addEventListener('touchcancel', ends);
}

window.walk = {
  journey: () => journey, jump: () => (state.t = state.want),
  state, folk: true, drawn: { town: { facts: { eyes: [] }, shapes: [] } }, sums: () => ({ isle, wind, raft, body }), draw, placed, blow, steps, shouts,
  body: { set: (x, y, z) => ((state.mode = 'foot'), (body = { x, z, y: isle.stood(x, z), up: 0, down: true, yaw: state.yaw, swims: false })) },
  setsSail,
  sails: (seconds) => {
    for (let t = 0; t < seconds; t += 0.05) {
      looksAhead(0.05);
      if (journey) {
        journeys();
        const aim = journey.stage === 'along' ? voyage.turnsIn.map((x, k) => x + 90 * voyage.sets[k]) : voyage.inward[0] * (raft.x - voyage.mouth[0]) + voyage.inward[1] * (raft.z - voyage.mouth[1]) < -30 ? voyage.mouth : null;
        if (aim) {
          const off_ = Math.atan2(aim[0] - raft.x, aim[1] - raft.z) - raft.yaw, was_ = raft.yaw;
          state.now += 0.05;
          raft = sailed(isle, wind, raft, { row: 0, turn: Math.max(-1, Math.min(1, 3 * Math.atan2(Math.sin(off_), Math.cos(off_)))) }, state.open, state.now, 0.05);
          state.yaw += raft.yaw - was_;
          continue;
        }
      }
      const [, v] = isle.inCut(raft.x, raft.z), ahead = v + state.enters * 26, [x, z] = isle.at(isle.mid(ahead), ahead), off = Math.atan2(x - raft.x, z - raft.z) - raft.yaw, was = raft.yaw;
      state.now += 0.05;
      raft = sailed(isle, wind, raft, { row: 0, turn: journey || Math.abs(v) < isle.longHalf + 200 && state.blows ? Math.max(-1, Math.min(1, 3 * Math.atan2(Math.sin(off), Math.cos(off)))) : 0 }, state.open, state.now, 0.05);
      state.yaw += raft.yaw - was;
    }
  },
  raft: (x, z, yaw, sail) => ((state.mode = 'raft'), moor(x, z, yaw, sail)),
};
begins();
if (!gl) $('says').textContent = 'This browser cannot draw the island (it has no WebGL 2).';
else {
  programs();
  requestAnimationFrame(turn);
  const [, key, place] = /^#(\w+?)(?:-(\w+))?(?:#|$)/.exec(location.hash) ?? [];
  if (Names[key]) goes(key, Places[place] ? place : 'voyage');
}
