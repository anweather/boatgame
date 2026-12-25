// The one good rock used a thousand times (#1759), to walk in: five places on home's island, and the family side by side on a meadow, key 1 for today's rocks and 2 for the four rocks turned, resized and sunk, L lifts every one of them out of the ground, N the next place, T the light. Nothing is on the screen but the keys.
import { eyeMatrix, linked, program, sunMatrix, texture, told, within } from './walk/gl.js';
import * as paint from './paint.js';
import { Lights, Places } from './places.js';

const canvas = document.getElementById('picture'), gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' }), wait = document.getElementById('wait');
const Shade = 2048, Near = 24, Far = 130, Tufts = 150 * 150, Blades = 5, Latitude = 15, Levels = [300, 95, 26, 4];
const state = { mode: 2, place: 0, light: 0, lift: 0, wants: 0, eye: [0, 0, 0], yaw: 0, pitch: 0, fov: 62, keys: new Set(), clock: 0, held: false };

const got = async (name) => {
  const raw = await (await fetch(`${name}.gz`)).arrayBuffer(), first = new Uint8Array(raw, 0, 2);
  return first[0] === 31 && first[1] === 139 ? new Response(new Blob([raw]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer() : raw;
};
const [saidRaw, groundRaw, standsRaw, holeRaw, cliffsRaw, cliffTris, todayRaw, formsRaw, formTris, laidRaw, offRaw] = await Promise.all(['said.json', 'ground.bin', 'stands.bin', 'hole.bin', 'cliffs.bin', 'cliffs-tris.bin', 'today.bin', 'forms.bin', 'forms-tris.bin', 'laid.bin', 'off.bin'].map(got));
const said = JSON.parse(new TextDecoder().decode(saidRaw)), g = said.ground, heights = new Float32Array(groundRaw), stands = new Float32Array(standsRaw), hole = new Uint8Array(holeRaw);

const made = Object.fromEntries(Object.entries(paint).map(([k, v]) => [k, program(gl, v)]));
for (const k in made) made[k] = linked(gl, made[k]);

const buffer = (data, kind = gl.ARRAY_BUFFER, use = gl.STATIC_DRAW) => {
  const b = gl.createBuffer();
  gl.bindVertexArray(null);
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, use);
  return b;
};
const layered = (b, rows, stride, tris, divisor = 0, vao = gl.createVertexArray()) => {
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ARRAY_BUFFER, b);
  for (const [at, size, type, norm, from] of rows) {
    gl.enableVertexAttribArray(at);
    gl.vertexAttribPointer(at, size, type, norm, stride, from);
    gl.vertexAttribDivisor(at, divisor);
  }
  if (tris) gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  return vao;
};

const own = (i, j) => {
  const x = g.x + (i + 0.5) * g.step, z = g.z + (j + 0.5) * g.step;
  return x > said.own[0] && x < said.own[2] && z > said.own[1] && z < said.own[3];
};

function landMade() {
  const n = g.wide * g.deep, corners = new ArrayBuffer(n * 16), f = new Float32Array(corners), w = new Int8Array(corners), H = (i, j) => heights[Math.min(g.deep - 1, Math.max(0, j)) * g.wide + Math.min(g.wide - 1, Math.max(0, i))];
  for (let j = 0, k = 0; j < g.deep; j++)
    for (let i = 0; i < g.wide; i++, k++) {
      f[k * 4] = g.x + i * g.step;
      f[k * 4 + 1] = H(i, j);
      f[k * 4 + 2] = g.z + j * g.step;
      const a = H(i - 1, j) - H(i + 1, j), b = H(i, j - 1) - H(i, j + 1), m = Math.hypot(a, 2 * g.step, b);
      w.set([(a / m) * 127, ((2 * g.step) / m) * 127, (b / m) * 127], k * 16 + 12);
    }
  const T = 32, tris = [], tiles = [];
  for (const mine of [0, 1])
    for (let z = 0; z < g.deep - 1; z += T)
      for (let x = 0; x < g.wide - 1; x += T) {
        const first = tris.length, lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
        for (let j = z; j < Math.min(z + T, g.deep - 1); j++)
          for (let i = x; i < Math.min(x + T, g.wide - 1); i++) {
            const k = j * g.wide + i, holed = hole[k], a = [k, k + 1, k + g.wide, k + g.wide + 1];
            if (mine !== (holed && own(i, j) ? 1 : 0) || (holed && !own(i, j)) || Math.max(...a.map((v) => heights[v])) < -3.5) continue;
            tris.push(k, k + g.wide, k + 1, k + 1, k + g.wide, k + g.wide + 1);
            for (const v of a) for (let c = 0; c < 3; c++) {
              lo[c] = Math.min(lo[c], f[v * 4 + c]);
              hi[c] = Math.max(hi[c], f[v * 4 + c]);
            }
          }
        if (tris.length > first) tiles.push({ mine, first, count: tris.length - first, lo, hi });
      }
  return { vao: layered(buffer(corners), [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12]], 16, buffer(new Uint32Array(tris), gl.ELEMENT_ARRAY_BUFFER)), tiles };
}

const land = landMade();
const cliffs = layered(buffer(cliffsRaw), [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 4, gl.UNSIGNED_BYTE, true, 16]], 20, buffer(cliffTris, gl.ELEMENT_ARRAY_BUFFER));
const today = layered(buffer(todayRaw), [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 4, gl.UNSIGNED_BYTE, true, 16]], 20);
const formAt = buffer(formsRaw), formIdx = buffer(formTris, gl.ELEMENT_ARRAY_BUFFER), many = said.rocks.many, laid = new Float32Array(laidRaw), Row = laidRaw.byteLength / 4 / many, Told = 15;
for (const f of said.rocks.forms) {
  f.stand = buffer(many * Told * 4, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW);
  f.data = new Float32Array(many * Told);
  f.vao = layered(formAt, [[0, 3, gl.FLOAT, false, f.from * 20], [1, 3, gl.BYTE, true, f.from * 20 + 12], [2, 1, gl.FLOAT, false, f.from * 20 + 16]], 20, formIdx);
  layered(f.stand, [[3, 4, gl.FLOAT, false, 0], [4, 4, gl.FLOAT, false, 16], [5, 4, gl.FLOAT, false, 32], [6, 3, gl.FLOAT, false, 48]], Told * 4, null, 1, f.vao);
}
const empty = gl.createVertexArray();
const heightMap = texture(gl, { wide: g.wide, deep: g.deep, inside: gl.R32F, format: gl.RED, type: gl.FLOAT, data: stands, filter: gl.NEAREST });

const stoodRows = Math.ceil((many * 2) / 1024), stoodRaw = new Float32Array(1024 * stoodRows * 4);
for (let k = 0; k < many; k++) {
  const o = k * Row;
  stoodRaw.set([laid[o], laid[o + 1], laid[o + 2], Math.sign(laid[o + 3]) * (Math.abs(laid[o + 3]) + 16 * (laid[o + 8] % 16)), ...laid.subarray(o + 4, o + 8)], k * 8);
}
const stood = texture(gl, { wide: 1024, deep: stoodRows, inside: gl.RGBA32F, format: gl.RGBA, type: gl.FLOAT, data: stoodRaw, filter: gl.NEAREST });
const [offWide, offHigh, offDeep] = said.rocks.off, off = texture(gl, { wide: offWide, deep: offHigh, high: offDeep * 4, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, data: new Uint8Array(offRaw), filter: gl.LINEAR });
const feet = [[1024, 72], [1024, 288]].map(([dots, across]) => {
  const picture = texture(gl, { wide: dots, deep: dots, inside: gl.RG8, format: gl.RG, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }), into = gl.createFramebuffer();
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, picture, 0);
  return { dots, across, picture, into, at: [1e9, 1e9], mode: 0 };
});

const shades = [Near, Far].map((half) => {
  const picture = texture(gl, { wide: Shade, deep: Shade, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.LINEAR, compare: true }), into = gl.createFramebuffer();
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, picture, 0);
  return { half, picture, into };
});
const none = texture(gl, { wide: 1, deep: 1, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, data: new Uint32Array([4294967295]), filter: gl.NEAREST, compare: true });
const air = texture(gl, { wide: 1, deep: 1, high: 1, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: new Uint8Array(4), filter: gl.NEAREST });

function standsOn(x, z) {
  const u = (x - g.x) / g.step, v = (z - g.z) / g.step, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, H = (p, q) => stands[Math.min(g.deep - 1, Math.max(0, q)) * g.wide + Math.min(g.wide - 1, Math.max(0, p))];
  return a + b < 1 ? H(i, j) + (H(i + 1, j) - H(i, j)) * a + (H(i, j + 1) - H(i, j)) * b : H(i + 1, j + 1) + (H(i, j + 1) - H(i + 1, j + 1)) * (1 - a) + (H(i + 1, j) - H(i + 1, j + 1)) * (1 - b);
}

const rise = (size) => size * 3.1 + 1.2;

const order = Uint32Array.from({ length: many }, (_, k) => k), far2 = new Float32Array(many), orderedAt = [1e9, 0, 0];
function nearFirst(eye) {
  if (Math.hypot(eye[0] - orderedAt[0], eye[2] - orderedAt[2]) < 3) return order;
  [orderedAt[0], orderedAt[2]] = [eye[0], eye[2]];
  for (let k = 0; k < many; k++) far2[k] = Math.hypot(laid[k * Row] - eye[0], laid[k * Row + 2] - eye[2]) - Math.abs(laid[k * Row + 3]);
  return order.sort((a, b) => far2[a] - far2[b]);
}

function sorted(eye, sees, coarser, reach, least = 0) {
  const drawn = { triangles: 0, rocks: 0 }, forms = said.rocks.forms, px = canvas.height / Math.tan((state.fov * Math.PI) / 360);
  for (const f of forms) f.count_ = 0;
  for (const k of nearFirst(eye)) {
    const o = k * Row, size = Math.abs(laid[o + 3]), x = laid[o] - eye[0], y = laid[o + 1] - eye[1], z = laid[o + 2] - eye[2], round = size * said.rocks.round, away = Math.max(0.5, Math.hypot(x, y, z) - round * 0.6);
    if (away > reach) continue;
    const seenBig = (size * px) / away;
    let level = Levels.findIndex((l) => seenBig > l);
    if (level < 0 || seenBig < least) continue;
    level = Math.min(3, level + coarser);
    const up = state.lift * rise(size);
    if (!within(sees, [laid[o] - round, laid[o + 1] - round + up, laid[o + 2] - round], [laid[o] + round, laid[o + 1] + round + up, laid[o + 2] + round])) continue;
    const f = forms[(laid[o + 8] % 16) * 4 + level], at = f.count_++ * Told;
    for (let c = 0; c < 8; c++) f.data[at + c] = laid[o + c];
    f.data[at + 8] = size;
    f.data[at + 9] = rise(size);
    f.data[at + 10] = ((k * 0.6180339) % 1) * 0.9;
    f.data[at + 11] = laid[o + 8] % 16;
    for (let c = 0; c < 3; c++) f.data[at + 12 + c] = laid[o + 10 + c];
    drawn.triangles += f.count / 3;
    drawn.rocks++;
  }
  return drawn;
}

function rocks(with_, sees, eye, coarser, reach, values, least) {
  const drawn = sorted(eye, sees, coarser, reach, least);
  gl.useProgram(with_.p);
  told(gl, with_, { ...values, seen: sees, lift: state.lift });
  for (const f of said.rocks.forms) {
    if (!f.count_) continue;
    gl.bindVertexArray(f.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, f.stand);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, f.data, 0, f.count_ * Told);
    gl.drawElementsInstanced(gl.TRIANGLES, f.count, gl.UNSIGNED_SHORT, f.first * 2, f.count_);
  }
  return drawn;
}

const footStand = buffer(many * 48, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW), footData = new Float32Array(many * 12), footVao = layered(footStand, [[3, 4, gl.FLOAT, false, 0], [4, 4, gl.FLOAT, false, 16], [5, 4, gl.FLOAT, false, 32]], 48, null, 1);
function footed(eye) {
  for (const f of feet) {
    const every = f.across / 12, at = [eye[0], eye[2]].map((v) => Math.round(v / every) * every);
    if (f.at[0] === at[0] && f.at[1] === at[1] && f.mode === state.mode) continue;
    [f.at, f.mode] = [at, state.mode];
    gl.bindFramebuffer(gl.FRAMEBUFFER, f.into);
    gl.viewport(0, 0, f.dots, f.dots);
    gl.clearColor(1, 1, 0, 1);
    gl.clear(gl.COLOR_BUFFER_BIT);
    if (state.mode === 1) continue;
    let n = 0;
    for (let k = 0; k < many; k++) {
      const o = k * Row, size = Math.abs(laid[o + 3]), reach = f.across / 2 + size * said.rocks.round + 2.2;
      if (Math.abs(laid[o] - at[0]) > reach || Math.abs(laid[o + 2] - at[1]) > reach || size < f.across / 700) continue;
      for (let c = 0; c < 8; c++) footData[n * 12 + c] = laid[o + c];
      footData[n * 12 + 8] = size;
      footData[n++ * 12 + 11] = laid[o + 8] % 16;
    }
    gl.disable(gl.DEPTH_TEST);
    gl.enable(gl.BLEND);
    gl.blendEquation(gl.MIN);
    gl.useProgram(made.footOf.p);
    told(gl, made.footOf, { frame: [...at, f.across, said.rocks.round], stands: heightMap, standsAt: [g.x, g.z, g.step, 0], off, offReach: said.rocks.reach });
    gl.bindVertexArray(footVao);
    gl.bindBuffer(gl.ARRAY_BUFFER, footStand);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, footData, 0, n * 12);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, n);
    gl.blendEquation(gl.FUNC_ADD);
    gl.disable(gl.BLEND);
    gl.enable(gl.DEPTH_TEST);
  }
}

function stills(sees, solid, turf) {
  let n = 0;
  gl.bindVertexArray(land.vao);
  return {
    land() {
      for (const t of land.tiles) if ((!t.mine || state.mode === 2) && within(sees, t.lo, t.hi)) {
        gl.drawElements(gl.TRIANGLES, t.count, gl.UNSIGNED_INT, t.first * 4);
        n += t.count / 3;
      }
      return n;
    },
    cliffs(turfed) {
      gl.bindVertexArray(cliffs);
      for (const c of said.cliffs) if (c.turf === turfed && (!c.own || state.mode === 1) && within(sees, c.lo, c.hi)) gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_INT, c.first * 4);
    },
    today() {
      if (state.mode !== 1) return { triangles: 0, rocks: 0 };
      const drawn = { triangles: 0, rocks: 0 };
      gl.bindVertexArray(today);
      for (const t of said.today) if (within(sees, t.lo, t.hi)) {
        gl.drawArrays(gl.TRIANGLES, t.first, t.count);
        drawn.triangles += t.count / 3;
        drawn.rocks += t.rocks;
      }
      return drawn;
    },
  };
}

function go(k, light = state.light) {
  const p = Places[k];
  state.place = k;
  state.light = light;
  state.eye = [p.eye[0], 0, p.eye[1]];
  const from = eyeUp(), to = [p.at[0] - p.eye[0], p.at[2] === undefined ? 0 : standsOn(p.at[0], p.at[1]) + p.at[2] - from, p.at[1] - p.eye[1]];
  state.yaw = Math.atan2(to[0], to[2]);
  state.pitch = Math.atan2(to[1], Math.hypot(to[0], to[2]));
  state.fov = p.fov ?? 62;
}

const eyeUp = () => Math.max(standsOn(state.eye[0], state.eye[2]), -0.6) + 1.65;

function light() {
  const l = Lights[state.light], p = Places[state.place], a = ((p.sun?.[state.light] ?? l.from) * Math.PI) / 180, h = (l.high * Math.PI) / 180;
  return { ...l, sunWay: [Math.sin(a) * Math.cos(h), Math.sin(h), Math.cos(a) * Math.cos(h)] };
}

function under(t, tris) {
  let below = 0;
  for (let k = 0; k < tris; k++) {
    let x = 0, y = 0, z = 0;
    for (let c = 0; c < 3; c++) {
      const v = t(k * 3 + c);
      x += v[0] / 3;
      y += v[1] / 3;
      z += v[2] / 3;
    }
    if (y < standsOn(x, z)) below++;
  }
  return below;
}

function buried() {
  let all = 0, below = 0;
  if (state.mode === 1) {
    const at = new Float32Array(todayRaw);
    for (const t of said.today) if (within(state.sees, t.lo, t.hi)) {
      all += t.count / 3;
      below += under((k) => at.subarray((t.first + k) * 5, (t.first + k) * 5 + 3), t.count / 3);
    }
  } else {
    sorted(state.eye, state.sees, 0, 2500);
    const at = new Float32Array(formsRaw), idx = new Uint16Array(formTris);
    for (const f of said.rocks.forms) for (let r = 0; r < f.count_; r++) {
      const o = r * Told, d = f.data, [qx, qy, qz, qw] = d.subarray(o + 4, o + 8), s = Math.abs(d[o + 3]), m = d[o + 3] < 0 ? -1 : 1;
      all += f.count / 3;
      below += under((k) => {
        const v = (f.from + idx[f.first + k]) * 5, x = at[v] * m, y = at[v + 1], z = at[v + 2], tx = 2 * (qy * z - qz * y), ty = 2 * (qz * x - qx * z), tz = 2 * (qx * y - qy * x);
        return [d[o] + (x + qw * tx + qy * tz - qz * ty) * s, d[o + 1] + (y + qw * ty + qz * tx - qx * tz) * s, d[o + 2] + (z + qw * tz + qx * ty - qy * tx) * s];
      }, f.count / 3);
    }
  }
  return { all, below };
}

function alone(values) {
  const px = new Uint8Array(4 * canvas.width * canvas.height), once = () => {
    gl.clearColor(1, 0, 1, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    const from = performance.now();
    if (state.mode === 2) rocks(made.one, state.sees, state.eye, 0, 2500, values);
    else {
      gl.useProgram(made.now.p);
      told(gl, made.now, { ...values, seen: state.sees });
      stills(state.sees).today();
    }
    gl.readPixels(0, 0, canvas.width, canvas.height, gl.RGBA, gl.UNSIGNED_BYTE, px);
    return performance.now() - from;
  };
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, canvas.width, canvas.height);
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.depthFunc(gl.LESS);
  once();
  const took = [1, 2, 3, 4, 5].map(once).sort((a, b) => a - b)[2];
  let covered = 0;
  for (let k = 0; k < px.length; k += 4) if (px[k] !== 255 || px[k + 1] !== 0 || px[k + 2] !== 255) covered++;
  return { took, covered };
}

function draw() {
  const wide = Math.round(canvas.clientWidth * Math.min(devicePixelRatio, 2)), high = Math.round(canvas.clientHeight * Math.min(devicePixelRatio, 2));
  if (canvas.width !== wide || canvas.height !== high) [canvas.width, canvas.height] = [wide, high];
  state.eye[1] = eyeUp();
  const eye = state.eye, way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], l = light(), sees = eyeMatrix(eye, way, state.fov, wide / high, 0.12, 6000), flat = Math.hypot(way[0], way[2]) || 1;
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.disable(gl.CULL_FACE);
  footed(eye);
  const cost = {};
  for (const s of shades) {
    const step = (s.half * 2) / Shade, ahead = s.half * 0.6, middle = [eye[0] + (way[0] / flat) * ahead, eye[1], eye[2] + (way[2] / flat) * ahead].map((v) => Math.round(v / 4) * 4);
    s.seen = sunMatrix(l.sunWay, middle, s.half, s.half * 3 + 60);
    gl.bindFramebuffer(gl.FRAMEBUFFER, s.into);
    gl.viewport(0, 0, Shade, Shade);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(s.half === Near ? 3.2 : 4.5, 8);
    gl.useProgram(made.cast.p);
    told(gl, made.cast, { seen: s.seen });
    const still = stills(s.seen);
    still.land();
    still.cliffs(false);
    still.cliffs(true);
    const t = still.today(), o = state.mode === 2 ? rocks(made.oneCast, s.seen, eye, s.half === Near ? 1 : 3, s.half * 2.4, {}, s.half === Near ? 26 : 34) : { triangles: 0 };
    cost.shade = (cost.shade ?? 0) + t.triangles + o.triangles;
    gl.disable(gl.POLYGON_OFFSET_FILL);
    s.step = step;
  }
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, wide, high);
  gl.clearColor(0.6, 0.7, 0.8, 1);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  const values = {
    eye, clock: state.clock, sunWay: l.sunWay, sunLight: l.sun, skyMean: l.mean, skyRise: l.rise, skyBend: [0, 0, 0], high: l.high_, low: l.low, glow: l.glow, haze: [l.haze, 60, 0, 0], clouds: l.clouds, ember: [0, 0, 0, 0], firstStar: [0, 1, 0, 0], discTint: l.sun, skyTurn: [0, 0], disc: 0, stars: 0, dotted: 0, rained: l.rained,
    nearShade: shades[0].picture, farShade: shades[1].picture, folkShade: none, ringShade: none, nearSun: shades[0].seen, farSun: shades[1].seen, folks: 0, ringed: 0, shadeStep: [1 / Shade, 1 / Shade], plainly: 0, lampLight: air, lampWay: air,
    stands: heightMap, standsAt: [g.x, g.z, g.step, 0], standsWide: [g.wide, g.deep],
    feetNear: feet[0].picture, feetFar: feet[1].picture, feetAt: [...feet[0].at, ...feet[1].at], off, offReach: said.rocks.reach, stood, pole: Latitude < 0 ? -1 : 1,
    ...Object.fromEntries(['Old', 'Dark', 'Fresh', 'Soft', 'Turf'].map((n, k) => [`_Rock${n}`, [...said.look[k], 1]])),
  };
  state.sees = sees.seen;
  state.values = values;
  const on = (m, more = {}) => {
    gl.useProgram(m.p);
    told(gl, m, { ...values, seen: sees.seen, ...more });
  };
  const still = stills(sees.seen);
  if (state.mode === 2) cost.rocks = rocks(made.one, sees.seen, eye, 0, 2500, values);
  else {
    on(made.now);
    cost.rocks = still.today();
  }
  on(made.cliffs, { turfed: 0 });
  still.cliffs(false);
  on(made.cliffs, { turfed: 1 });
  still.cliffs(true);
  on(made.land);
  gl.bindVertexArray(land.vao);
  still.land();
  on(made.tufts);
  gl.bindVertexArray(empty);
  gl.drawArraysInstanced(gl.TRIANGLES, 0, Blades * 3, Tufts);
  gl.depthFunc(gl.LEQUAL);
  on(made.sky, { back: sees.back });
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.depthFunc(gl.LESS);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  on(made.sea);
  gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
  window.shown.cost = cost;
}

function pressed(k) {
  if (k === '1' || k === '2') state.mode = +k;
  if (k === 'l') state.wants = state.wants ? 0 : 1;
  if (k === 'n') go((state.place + 1) % Places.length);
  if (k === 't') state.light = (state.light + 1) % Lights.length;
  for (const b of document.querySelectorAll('#keys button')) b.setAttribute('aria-pressed', b.dataset.key === String(state.mode) || (b.dataset.key === 'l' && state.wants === 1));
}
addEventListener('keydown', (e) => {
  if (e.ctrlKey || e.metaKey) return;
  const k = e.key.toLowerCase();
  state.keys.add(k);
  if (!e.repeat) pressed(k);
});
addEventListener('keyup', (e) => state.keys.delete(e.key.toLowerCase()));
addEventListener('blur', () => state.keys.clear());
for (const b of document.querySelectorAll('#keys button')) b.onclick = () => (pressed(b.dataset.key), b.blur());
canvas.onpointerdown = (e) => canvas.setPointerCapture(e.pointerId);
canvas.onpointermove = (e) => {
  if (!canvas.hasPointerCapture(e.pointerId)) return;
  state.yaw -= (e.movementX * state.fov) / 14000;
  state.pitch = Math.max(-1.4, Math.min(1.4, state.pitch + (e.movementY * state.fov) / 14000));
};

let last = performance.now();
function turn(t) {
  const dt = Math.min(0.1, (t - last) / 1000), k = state.keys, held = (...n) => n.some((x) => k.has(x)), speed = (k.has('shift') ? 9 : 3.4) * dt, f = held('w', 'arrowup') - held('s', 'arrowdown'), s = held('d', 'arrowright') - held('a', 'arrowleft');
  last = t;
  state.clock += dt;
  state.lift += Math.sign(state.wants - state.lift) * Math.min(Math.abs(state.wants - state.lift), dt / 2.5);
  state.eye[0] += (Math.sin(state.yaw) * f + Math.cos(state.yaw) * s) * speed;
  state.eye[2] += (Math.cos(state.yaw) * f - Math.sin(state.yaw) * s) * speed;
  if (!state.held) draw();
  requestAnimationFrame(turn);
}

window.shown = { state, buried, alone: () => alone(state.values), go, pressed, draw, said, laid, heights, stands, standsOn, formsRaw, formTris };
go(0);
pressed('2');
draw();
wait.remove();
window.shown.ready = true;
requestAnimationFrame(turn);
