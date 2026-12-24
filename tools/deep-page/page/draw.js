// The drawing of the city under the sea's page: what is near enough at which fineness, one shade map laid once an hour, the scene lit into a picture of light, the water marched over it at a share of the size, and both shown as an eye gets used to them.
import { eyeMatrix, linked, program, sunMatrix, told, within } from './gl.js';
import * as S from './shaders.js';

const Far = 72, Reach = { near: 15, home: 13, thing: 8 };

function rolled(seed) {
  let s = seed;
  return () => (s = (s * 16807) % 2147483647) / 2147483647;
}

function netsMade(gl, n = 512) {
  const r = rolled(7), waves = Array.from({ length: 26 }, () => {
    const a = r() * 6.283, f = 2 + Math.floor(r() * 9), x = Math.round(Math.cos(a) * f), y = Math.round(Math.sin(a) * f);
    return { x, y, p: r() * 6.283, h: 1 / (2 + x * x + y * y) ** 0.85 };
  });
  const sum = new Float32Array(n * n), many = n * 2;
  for (let j = 0; j < many; j++) for (let i = 0; i < many; i++) {
    const u = i / many, v = j / many;
    let gx = 0, gy = 0;
    for (const w of waves) {
      const c = Math.cos(6.2832 * (w.x * u + w.y * v) + w.p) * w.h;
      gx += c * w.x;
      gy += c * w.y;
    }
    const x = (((u + gx * 0.031) % 1) + 1) % 1 * n, y = (((v + gy * 0.031) % 1) + 1) % 1 * n, a = Math.floor(x), b = Math.floor(y), s = x - a, t = y - b, a1 = (a + 1) % n, b1 = (b + 1) % n;
    sum[(b % n) * n + (a % n)] += (1 - s) * (1 - t);
    sum[(b % n) * n + a1] += s * (1 - t);
    sum[b1 * n + (a % n)] += (1 - s) * t;
    sum[b1 * n + a1] += s * t;
  }
  const out = new Uint8Array(n * n);
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) {
    let k = 0;
    for (let y = -1; y <= 1; y++) for (let x = -1; x <= 1; x++) k += sum[((j + y + n) % n) * n + ((i + x + n) % n)] * (x || y ? 0.09 : 0.28);
    out[j * n + i] = Math.min(255, (k / 4) * 62);
  }
  return tiled(gl, n, gl.R8, gl.RED, out);
}

function grainMade(gl, n = 256) {
  const r = rolled(11), lattice = (m) => Array.from({ length: m * m }, r), out = new Uint8Array(n * n * 4), layers = [4, 8, 16, 32, 64].map((m) => [m, lattice(m)]);
  const at = ([m, l], u, v) => {
    const x = u * m, y = v * m, i = Math.floor(x), j = Math.floor(y), s = x - i, t = y - j, a = s * s * (3 - 2 * s), b = t * t * (3 - 2 * t), g = (p, q) => l[(q % m) * m + (p % m)];
    return (g(i, j) * (1 - a) + g(i + 1, j) * a) * (1 - b) + (g(i, j + 1) * (1 - a) + g(i + 1, j + 1) * a) * b;
  };
  const cells = 15, seeds = Array.from({ length: cells * cells }, () => [r(), r()]);
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) {
    const u = i / n, v = j / n;
    let f = 0, w = 0.5;
    for (const l of layers) {
      f += at(l, u, v) * w;
      w *= 0.55;
    }
    let least = 9;
    const cx = Math.floor(u * cells), cy = Math.floor(v * cells);
    for (let y = -1; y <= 1; y++) for (let x = -1; x <= 1; x++) {
      const s = seeds[((cy + y + cells) % cells) * cells + ((cx + x + cells) % cells)];
      least = Math.min(least, Math.hypot(cx + x + s[0] - u * cells, cy + y + s[1] - v * cells));
    }
    const o = (j * n + i) * 4;
    out[o] = Math.max(0, Math.min(255, (f - 0.18) * 330));
    out[o + 1] = Math.max(0, Math.min(255, (1 - least * 1.25) * 255));
    out[o + 2] = out[o + 3] = 255;
  }
  return tiled(gl, n, gl.RGBA8, gl.RGBA, out);
}

function tiled(gl, n, inside, format, data) {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, inside, n, n, 0, format, gl.UNSIGNED_BYTE, data);
  gl.generateMipmap(gl.TEXTURE_2D);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  return t;
}

export class Drawing {
  constructor(canvas, deep, { phone = false } = {}) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance', preserveDrawingBuffer: false }));
    if (!gl) throw new Error('this browser cannot draw it (no WebGL2)');
    if (!gl.getExtension('EXT_color_buffer_float') && !gl.getExtension('EXT_color_buffer_half_float')) throw new Error('this device cannot hold a picture of light');
    this.canvas = canvas;
    this.deep = deep;
    this.phone = phone;
    this.share = phone ? 1.5 : Math.min(window.devicePixelRatio || 1, 1.5);
    this.exposed = 0;
    this.turn = 0;
    this.counted = {};
    const names = { solid: S.solid, grown: S.grown, folk: S.folk, fish: S.fish, shadeSolid: S.shade.solid, shadeGrown: S.shade.grown, face: S.face, specks: S.specks, veil: S.veil, shown: S.shown, halo: S.halo }, made = {};
    for (const k in names) made[k] = program(gl, names[k]);
    this.with = {};
    for (const k in made) try { this.with[k] = linked(gl, made[k]); } catch (e) { throw new Error(`${k}: ${e.message}`); }
    this.nets = netsMade(gl);
    this.grain = grainMade(gl);
    this.pieces();
    this.shapes();
    this.folk();
    this.laysAir();
    this.lamps();
    const n = (this.shadeWide = phone ? 2048 : 4096), t = (this.shade = gl.createTexture());
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, n, n);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    this.shadeInto = gl.createFramebuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.shadeInto);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, t, 0);
    this.flat = this.buffer(new Float32Array([-1, -1, 1, -1, 1, 1, -1, -1, 1, 1, -1, 1]));
    this.empty = gl.createVertexArray();
  }

  buffer(data, kind = this.gl.ARRAY_BUFFER, use = this.gl.STATIC_DRAW) {
    const b = this.gl.createBuffer();
    this.gl.bindBuffer(kind, b);
    this.gl.bufferData(kind, data, use);
    return b;
  }

  pieces() {
    const gl = this.gl;
    this.meshes = this.deep.facts.meshes.map((m) => {
      const vao = gl.createVertexArray();
      gl.bindVertexArray(vao);
      this.buffer(this.deep.part(`${m.name}-v`));
      for (const [i, n, type, norm, at] of [[0, 3, gl.UNSIGNED_SHORT, true, 0], [1, 2, gl.UNSIGNED_BYTE, false, 6], [2, 3, gl.BYTE, true, 8], [3, 4, gl.UNSIGNED_BYTE, true, 12], [4, 4, gl.UNSIGNED_BYTE, true, 16]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, n, type, norm, 20, at);
      }
      this.buffer(this.deep.part(`${m.name}-f`), gl.ELEMENT_ARRAY_BUFFER);
      return { ...m, vao, size: [m.size, m.size, m.size], type: m.wide ? gl.UNSIGNED_INT : gl.UNSIGNED_SHORT };
    });
    gl.bindVertexArray(null);
  }

  shapes() {
    const gl = this.gl;
    this.kinds = this.deep.facts.shapes.map((s) => {
      const all = this.deep.floats(`things-${s.name}`), levels = ['near', 'far'].map((level) => {
        const vao = gl.createVertexArray();
        gl.bindVertexArray(vao);
        this.buffer(this.deep.part(`shape-${s.name}-${level}-v`));
        for (let i = 0; i < 3; i++) {
          gl.enableVertexAttribArray(i);
          gl.vertexAttribPointer(i, 3, gl.FLOAT, false, 36, i * 12);
        }
        this.buffer(this.deep.part(`shape-${s.name}-${level}-f`), gl.ELEMENT_ARRAY_BUFFER);
        const many = Math.max(s.many, 700), laid = this.buffer(many * 56, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW);
        for (const [i, n, at] of [[3, 4, 0], [4, 4, 16], [5, 4, 32], [6, 2, 48]]) {
          gl.enableVertexAttribArray(i);
          gl.vertexAttribPointer(i, n, gl.FLOAT, false, 56, at);
          gl.vertexAttribDivisor(i, 1);
        }
        return { vao, laid, faces: s[level].faces, picked: new Float32Array(many * 14), many: 0 };
      });
      return { name: s.name, all, levels, kind: s.name === 'kelp' ? 1 : s.name === 'lamp' ? 2 : 0 };
    });
    gl.bindVertexArray(null);
    this.kindOf = Object.fromEntries(this.kinds.map((k) => [k.name, k]));
  }

  folk() {
    const gl = this.gl;
    this.people = this.deep.facts.folk.map((f, i) => ({
      ...f,
      levels: ['near', 'far'].map((level) => {
        const at = this.buffer(this.deep.part(`folk-${i}-${level}-v`)), faces = this.buffer(this.deep.part(`folk-${i}-${level}-f`), gl.ELEMENT_ARRAY_BUFFER), vaos = {};
        for (const fam of f.families) {
          vaos[fam] = gl.createVertexArray();
          gl.bindVertexArray(vaos[fam]);
          gl.bindBuffer(gl.ARRAY_BUFFER, at);
          for (let k = 0; k < 2; k++) {
            gl.enableVertexAttribArray(k);
            gl.vertexAttribPointer(k, 3, gl.FLOAT, false, 24, k * 12);
          }
          this.buffer(this.deep.part(`folk-${i}-${level}-c${fam}`));
          gl.enableVertexAttribArray(2);
          gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, 4, 0);
          gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, faces);
          gl.bindVertexArray(null);
        }
        return { vaos, faces: f[level].faces };
      }),
    }));
  }

  laysAir() {
    const gl = this.gl, a = this.deep.facts.air, t = (this.air = gl.createTexture());
    gl.bindTexture(gl.TEXTURE_3D, t);
    gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
    this.airBytes = this.deep.part('air');
    gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA8, a.n[0], a.n[1], a.n[2], 0, gl.RGBA, gl.UNSIGNED_BYTE, this.airBytes);
    for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(gl.TEXTURE_3D, k, gl.CLAMP_TO_EDGE);
    gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MIN_FILTER, gl.LINEAR);
    gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
  }

  airAt(p) {
    const a = this.deep.facts.air, q = p.map((v, i) => Math.max(0, Math.min(a.n[i] - 1, Math.round((v - a.lo[i]) / a.cell - 0.5)))), o = ((q[2] * a.n[1] + q[1]) * a.n[0] + q[0]) * 4, b = this.airBytes;
    return { sky: b[o + 3] / 255, lamp: [0, 1, 2].map((c) => (b[o + c] / 255) ** 2 * 4) };
  }

  lamps() {
    const gl = this.gl, l = this.deep.facts.lamps;
    this.halos = gl.createVertexArray();
    gl.bindVertexArray(this.halos);
    this.buffer(new Float32Array([-1, -1, 1, -1, 1, 1, -1, -1, 1, 1, -1, 1]));
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    this.buffer(new Float32Array(l.flatMap((x) => [...x.at, ...x.light])));
    for (let i = 0; i < 2; i++) {
      gl.enableVertexAttribArray(1 + i);
      gl.vertexAttribPointer(1 + i, 3, gl.FLOAT, false, 24, i * 12);
      gl.vertexAttribDivisor(1 + i, 1);
    }
    const n = 2600;
    this.speck = { vao: gl.createVertexArray(), data: new Float32Array(n * 2 * 4), many: n };
    gl.bindVertexArray(this.speck.vao);
    this.speck.laid = this.buffer(this.speck.data.byteLength, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 16, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 1, gl.FLOAT, false, 16, 12);
    gl.bindVertexArray(null);
  }

  sized() {
    const gl = this.gl, w = Math.max(2, Math.round(this.canvas.clientWidth * this.share)), h = Math.max(2, Math.round(this.canvas.clientHeight * this.share)), part = this.phone ? 3 : 2;
    if (this.wide === w && this.high === h) return;
    this.canvas.width = this.wide = w;
    this.canvas.height = this.high = h;
    const made = (inside, format, type, W, H, filter) => {
      const t = gl.createTexture();
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texImage2D(gl.TEXTURE_2D, 0, inside, W, H, 0, format, type, null);
      for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, filter], [gl.TEXTURE_MAG_FILTER, filter], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
      return t;
    }, into = (...on) => {
      const f = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, f);
      for (const [at, t] of on) gl.framebufferTexture2D(gl.FRAMEBUFFER, at, gl.TEXTURE_2D, t, 0);
      return f;
    };
    for (const t of [this.seen, this.depth, this.veil]) if (t) gl.deleteTexture(t);
    this.seen = made(gl.RGBA16F, gl.RGBA, gl.HALF_FLOAT, w, h, gl.LINEAR);
    this.depth = made(gl.DEPTH_COMPONENT24, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, w, h, gl.NEAREST);
    this.veilWide = [Math.ceil(w / part), Math.ceil(h / part)];
    this.veil = made(gl.RGBA16F, gl.RGBA, gl.HALF_FLOAT, ...this.veilWide, gl.NEAREST);
    this.seenInto = into([gl.COLOR_ATTACHMENT0, this.seen], [gl.DEPTH_ATTACHMENT, this.depth]);
    this.glowInto = into([gl.COLOR_ATTACHMENT0, this.seen]);
    this.veilInto = into([gl.COLOR_ATTACHMENT0, this.veil]);
    const most = gl.getInternalformatParameter(gl.RENDERBUFFER, gl.RGBA16F, gl.SAMPLES) ?? [], samples = this.phone ? 0 : Math.min(4, Math.max(0, ...most));
    this.manyInto = null;
    if (samples > 1) {
      this.manyInto = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.manyInto);
      for (const [at, inside] of [[gl.COLOR_ATTACHMENT0, gl.RGBA16F], [gl.DEPTH_ATTACHMENT, gl.DEPTH_COMPONENT24]]) {
        const b = gl.createRenderbuffer();
        gl.bindRenderbuffer(gl.RENDERBUFFER, b);
        gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, inside, w, h);
        gl.framebufferRenderbuffer(gl.FRAMEBUFFER, at, gl.RENDERBUFFER, b);
      }
    }
  }

  use(name, more = {}) {
    this.gl.useProgram(this.with[name].p);
    told(this.gl, this.with[name], { ...this.common, ...more });
    return this.with[name];
  }

  hour(h) {
    const high = 47 - 37 * Math.min(1, h * 1.35), a = (high * Math.PI) / 180, from = 0.62, air = [Math.cos(a) * Math.sin(from), Math.sin(a), Math.cos(a) * Math.cos(from)], bent = [air[0] / 1.333, 0, air[2] / 1.333];
    bent[1] = Math.sqrt(1 - bent[0] ** 2 - bent[2] ** 2);
    const day = Math.max(0, 1 - h) ** 1.4 * 0.985 + 0.015, warm = Math.min(1, h * 1.4) * (h < 0.86 ? 1 : (1 - h) / 0.14);
    const sun = [1, 0.95 - 0.3 * warm, 0.86 - 0.52 * warm].map((v) => v * 3.6 * day * (h > 0.86 ? Math.max(0, (1 - h) / 0.14) : 1)), sky = [0.5, 0.78, 1].map((v) => v * 1.05 * day);
    this.light = { air, sun: bent, day, uSunLight: sun, uSkyLight: sky, high: [0.16, 0.42, 0.95].map((v) => v * 1.6 * day), low: [0.75, 0.88, 1].map((v) => v * 1.5 * day) };
    const f = this.deep.facts.solid, middle = [8, -32, -4];
    this.sunSees = sunMatrix(bent, middle, 126, 110);
    this.at = h;
    this.stale = true;
  }

  laysShade() {
    const gl = this.gl;
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.shadeInto);
    gl.viewport(0, 0, this.shadeWide, this.shadeWide);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(2, 3);
    gl.disable(gl.CULL_FACE);
    const s = this.use('shadeSolid', { uSees: this.sunSees, uTime: 0 });
    for (const m of this.meshes) if (m.kind !== 'rockfar' && m.kind !== 'homefar') this.piece(s, m);
    this.use('shadeGrown', { uSees: this.sunSees, uTime: 0 });
    for (const k of this.kinds) {
      if (!k.all.length || /lamp|cage|weed/.test(k.name)) continue;
      const l = k.levels[1], many = k.all.length / 14;
      gl.uniform1i(this.with.shadeGrown.at.uKind.where, k.kind);
      gl.bindVertexArray(l.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, l.laid);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, k.all);
      gl.drawElementsInstanced(gl.TRIANGLES, l.faces, gl.UNSIGNED_SHORT, 0, many);
    }
    gl.disable(gl.POLYGON_OFFSET_FILL);
    this.stale = false;
  }

  piece(s, m) {
    const gl = this.gl;
    gl.uniform3fv(s.at.uLo.where, m.lo);
    gl.uniform3fv(s.at.uSize.where, m.size);
    gl.bindVertexArray(m.vao);
    gl.drawElements(gl.TRIANGLES, m.faces, m.type, 0);
    this.counted.draws++;
    this.counted.triangles += m.faces / 3;
    this.counted[m.kind] = (this.counted[m.kind] ?? 0) + m.faces / 3;
  }

  frame({ eye, way, fov = 74, time, dt = 0.016, breath = 1, souls = [], fish = {}, drift = null, held = false }) {
    const gl = this.gl;
    this.sized();
    this.counted = { draws: 0, triangles: 0 };
    const e = eyeMatrix(eye, way, fov, this.wide / this.high, 0.06, 140), l = this.light, f = this.deep.facts, bell = this.deep.solid.bell(eye), a = this.airAt(eye);
    this.common = { uSees: e.seen, uEye: eye, uTime: time, uFalls: f.water.falls, uTakes: f.water.takes, uClear: f.water.clearer, uSun: l.sun, uSunAir: l.air, uSunLight: l.uSunLight, uSkyLight: l.uSkyLight, uSunSees: this.sunSees, uNets: this.nets, uGrain: this.grain, uShade: this.shade, uAir: this.air, uAirLo: f.air.lo, uAirSize: f.air.n.map((n) => n * f.air.cell), uLamps: 1.15, uDay: l.day, uBack: e.back, uNearFar: [0.06, 140], uAirPocket: bell ? [...bell.at, 1] : [0, 0, 0, 0], uSkyHigh: l.high, uSkyLow: l.low };
    if (this.stale) this.laysShade();
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.manyInto ?? this.seenInto);
    gl.viewport(0, 0, this.wide, this.high);
    gl.clearColor(0, 0, 0, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.disable(gl.CULL_FACE);
    const off = (m) => Math.hypot(...eye.map((v, i) => Math.max(m.lo[i] - v, 0, v - m.hi[i])));
    const s = this.use('solid');
    const picks = this.meshes.map((m) => [m, off(m)]).filter(([m, d]) => {
      if (d > Far || !within(e.seen, m.lo, m.hi)) return false;
      if (m.kind === 'rock') return d < Reach.near * (this.phone ? 0.5 : 1);
      if (m.kind === 'rockfar') return true;
      if (m.kind === 'home') return d < Reach.home * (this.phone ? 0.5 : 1);
      if (m.kind === 'homefar') return d >= Reach.home * (this.phone ? 0.5 : 1);
      return d < 48;
    }).sort((x, y) => x[1] - y[1]);
    for (const [m] of picks) if (m.kind !== 'cloth') this.piece(s, m);
    for (const [m] of picks) if (m.kind === 'cloth') this.piece(s, m);
    const g = this.use('grown'), thing = Reach.thing * (this.phone ? 0.6 : 1), sees = this.phone ? 0.6 : 1;
    for (const k of this.kinds) {
      if (!k.all.length || k.name === 'parrotfish' || k.name === 'smallfish') continue;
      const big = k.kind === 1 ? 4 : k.kind === 2 ? 3 : 1, [near, far] = k.levels;
      near.many = far.many = 0;
      for (let i = 0; i < k.all.length; i += 14) {
        const x = k.all[i] - eye[0], y = k.all[i + 1] - eye[1], z = k.all[i + 2] - eye[2], size = k.all[i + 3], r = k.kind === 1 ? size : size * 1.1 + 0.2, d = Math.hypot(x, k.kind === 1 ? Math.max(0, Math.abs(y + size / 2) - size / 2) : y, z);
        if (d > Math.min(Far * 0.8, 12 + size * 28 * big) * sees || (big === 1 && (i / 14) % 2 && d > 20 * sees) || x * e.f[0] + (k.kind === 1 ? y + size / 2 : y) * e.f[1] + z * e.f[2] < -r) continue;
        const to = d < thing * (0.6 + 0.4 * size) * (k.kind === 1 ? 0.6 : 1) ? near : far;
        to.picked.set(k.all.subarray(i, i + 14), to.many++ * 14);
      }
      this.laid(g, k, [near, far]);
    }
    this.use('fish');
    for (const name in fish) {
      const k = this.kindOf[name], [near, far] = k.levels;
      near.many = far.many = 0;
      for (let i = 0; i < fish[name].length; i += 14) {
        const d = Math.hypot(fish[name][i] - eye[0], fish[name][i + 1] - eye[1], fish[name][i + 2] - eye[2]);
        if (d > 50) continue;
        const to = d < 7 ? near : far;
        to.picked.set(fish[name].subarray(i, i + 14), to.many++ * 14);
      }
      this.laid(this.with.fish, k, [near, far]);
    }
    const p = this.use('folk');
    for (const who of souls) {
      const d = Math.hypot(...who.at.map((v, i) => v - eye[i]));
      if (d > 46 || !within(e.seen, who.at.map((v) => v - 1.6), who.at.map((v) => v + 1.6))) continue;
      const kind = this.people[who.pose], level = kind.levels[d < 4.5 ? 0 : 1], fam = kind.ours ? who.family % 2 : who.family % 5;
      gl.uniform4f(p.at.uPlace.where, ...who.at, who.size);
      gl.uniform4f(p.at.uTurn.where, (who.turn * Math.PI) / 180, who.pitch ?? 0, 0, 0);
      gl.uniform1f(p.at.uBeat.where, who.beat ?? 0);
      gl.uniform1i(p.at.uSwims.where, kind.name === 'swims' ? 1 : /sits|sleeps|guest/.test(kind.name) ? 2 : 0);
      gl.uniform3fv(p.at.uLamp.where, who.lamp);
      gl.uniform3fv(p.at.uLampAt.where, who.lampAt);
      gl.uniform1f(p.at.uSkyHere.where, who.sky);
      gl.bindVertexArray(level.vaos[fam]);
      gl.drawElements(gl.TRIANGLES, level.faces, gl.UNSIGNED_INT, 0);
      this.counted.draws++;
      this.counted.triangles += level.faces / 3;
    }
    const w = this.use('face', { uBell: 0, uDisc: [eye[0], 0, eye[2], 140] });
    gl.bindVertexArray(this.empty);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.flat);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    gl.drawArrays(gl.TRIANGLES, 0, 6);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    for (const b of f.bells) {
      if (Math.hypot(...b.at.map((v, i) => v - eye[i])) > 40) continue;
      const lamp = this.airAt([b.at[0], b.at[1] + 1.2, b.at[2]]).lamp;
      told(gl, w, { uBell: 1, uDisc: [...b.at, b.wide + 0.25], uLamp: lamp.map((v) => v * 1.5) });
      gl.drawArrays(gl.TRIANGLES, 0, 6);
    }
    gl.disable(gl.BLEND);
    if (this.manyInto) {
      gl.bindFramebuffer(gl.READ_FRAMEBUFFER, this.manyInto);
      gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, this.seenInto);
      const all = [0, 0, this.wide, this.high, 0, 0, this.wide, this.high];
      gl.blitFramebuffer(...all, gl.COLOR_BUFFER_BIT, gl.NEAREST);
      gl.blitFramebuffer(...all, gl.DEPTH_BUFFER_BIT, gl.NEAREST);
    }
    gl.disable(gl.DEPTH_TEST);
    gl.bindVertexArray(this.empty);
    gl.disableVertexAttribArray(0);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.veilInto);
    gl.viewport(0, 0, ...this.veilWide);
    this.use('veil', { uDepth: this.depth, uSteps: held ? 48 : this.phone ? 12 : 22, uTurn: held ? 0 : this.turn++ % 8 });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.manyInto ?? this.seenInto);
    gl.viewport(0, 0, this.wide, this.high);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.seenInto);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(false);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    this.use('halo', { uRight: e.r, uUp: e.u });
    gl.bindVertexArray(this.halos);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, f.lamps.length);
    if (drift && !bell) {
      drift(this.speck.data, this.speck.many, eye, time);
      this.use('specks');
      gl.bindVertexArray(this.speck.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.speck.laid);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.speck.data);
      gl.drawArrays(gl.LINES, 0, this.speck.many * 2);
    }
    gl.disable(gl.BLEND);
    gl.depthMask(true);
    gl.disable(gl.DEPTH_TEST);
    const left = f.water.falls.map((k) => Math.exp(Math.min(0, eye[1]) / k)), here = left.map((v, i) => v * (l.uSkyLight[i] * (0.12 + a.sky) + l.uSunLight[i] * 0.16) + a.lamp[i] * (bell ? 0.1 : 0.7)), bright = here[0] * 0.2 + here[1] * 0.6 + here[2] * 0.35, want = 0.62 / (bright + 0.006) ** 0.72 * (bell ? 1.25 : 1);
    this.exposed = held || !this.exposed ? want : this.exposed + (want - this.exposed) * (1 - Math.exp(-dt * 0.9));
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, this.wide, this.high);
    this.use('shown', { uSeen: this.seen, uVeil: this.veil, uDepth: this.depth, uExposed: this.exposed, uBreath: breath, uHere: here, uAdapt: 0.66, uVeilDot: [1 / this.veilWide[0], 1 / this.veilWide[1]] });
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
  }

  laid(s, k, levels) {
    const gl = this.gl;
    gl.uniform1i(s.at.uKind.where, k.kind);
    gl.uniform1f(s.at.uRough.where, /\d$|anemone/.test(k.name) ? 1 : 0.12);
    for (const l of levels) {
      if (!l.many) continue;
      gl.bindVertexArray(l.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, l.laid);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, l.picked.subarray(0, l.many * 14));
      gl.drawElementsInstanced(gl.TRIANGLES, l.faces, gl.UNSIGNED_SHORT, 0, l.many);
      this.counted.draws++;
      this.counted.triangles += (l.faces / 3) * l.many;
      this.counted[k.name] = (this.counted[k.name] ?? 0) + (l.faces / 3) * l.many;
    }
  }
}
