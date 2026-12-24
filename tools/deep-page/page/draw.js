// The drawing of the city under the sea's page: what no rock hides and is near enough, at which fineness; a shade map laid anew in small shares as the sun goes on; the scene lit into a picture of light, the water marched over it at a share of the size, and both shown as an eye gets used to them.
import { Water } from './water.js';
import { eyeMatrix, linked, program, sunMatrix, told, within } from './gl.js';
import { Drawn } from './reef.js';
import * as S from './shaders.js';

const Far = 84, Reach = { near: 8.5, home: 5.6, mid: 15, thing: 4.2, far: 13 }, Shares = 14, Moved = [0, 0, 0], Moved4 = [0, 0, 0, 0], Forms = { brain: 1, staghorn: 2, table: 3, lettuce: 4, sponge: 5, fan: 6, anemone: 2, jar: 7, shell: 7, basket: 7, star: 2, bladder: 7, float: 7, wrap: 4 };

const Below = (t) => {
  const turn = (t + 9) / 47, k = Math.floor(turn), s = turn - k, x = 30 - 34 * Math.abs(Math.sin(k * 2.4)) + 5 * s;
  return [[x, -92 + 3 * Math.sin(k * 1.7), 40 + 6 * Math.cos(k * 3.1) + 3 * s], Math.max(0, Math.sin(Math.min(1, s * 1.35) * Math.PI)) ** 0.6 * (0.86 + 0.14 * Math.sin(t * 0.9))];
};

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
  const r = rolled(11), lattice = (m) => Array.from({ length: m * m }, r), layers = [4, 8, 16, 32, 64].map((m) => [m, lattice(m)]);
  const at = ([m, l], u, v) => {
    const x = u * m, y = v * m, i = Math.floor(x), j = Math.floor(y), s = x - i, t = y - j, a = s * s * (3 - 2 * s), b = t * t * (3 - 2 * t), g = (p, q) => l[(q % m) * m + (p % m)];
    return (g(i, j) * (1 - a) + g(i + 1, j) * a) * (1 - b) + (g(i, j + 1) * (1 - a) + g(i + 1, j + 1) * a) * b;
  };
  const cells = 15, seeds = Array.from({ length: cells * cells }, () => [r(), r()]), grain = new Float32Array(n * n), round = new Float32Array(n * n);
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
    grain[j * n + i] = Math.max(0, Math.min(1, (f - 0.18) * 1.294));
    round[j * n + i] = Math.max(0, Math.min(1, 1 - least * 1.25));
  }
  return [grain, round].map((h) => {
    const out = new Uint8Array(n * n * 4), of = (i, j) => h[((j + n) % n) * n + ((i + n) % n)], told = (v) => Math.max(0, Math.min(255, Math.round((v * n * 0.5 * 255) / 40 + 128)));
    for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) out.set([Math.round(of(i, j) * 255), 0, told(of(i + 1, j) - of(i - 1, j)), told(of(i, j + 1) - of(i, j - 1))], (j * n + i) * 4);
    return tiled(gl, n, gl.RGBA8, gl.RGBA, out);
  });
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
  constructor(canvas, deep, folk, { phone = false } = {}) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance', preserveDrawingBuffer: false }));
    if (!gl) throw new Error('this browser cannot draw it (no WebGL2)');
    if (!gl.getExtension('EXT_color_buffer_float') && !gl.getExtension('EXT_color_buffer_half_float')) throw new Error('this device cannot hold a picture of light');
    this.canvas = canvas;
    this.deep = deep;
    this.phone = phone;
    this.share = phone ? 1.5 : Math.min(window.devicePixelRatio || 1, 1.25);
    this.exposed = 0;
    this.turn = 0;
    this.counted = {};
    const names = { solid: S.solid, grown: S.grown, fish: S.fish, shadeSolid: S.shade.solid, shadeGrown: S.shade.grown, face: S.face, specks: S.specks, veil: S.veil, shown: S.shown, halo: S.halo, bubble: S.bubble }, made = {};
    for (const k in names) made[k] = program(gl, names[k]);
    this.with = {};
    for (const k in made) try { this.with[k] = linked(gl, made[k]); } catch (e) { throw new Error(`${k}: ${e.message}`); }
    this.nets = netsMade(gl);
    [this.grain, this.cells] = grainMade(gl);
    this.pieces();
    this.shapes();
    this.people = new Drawn(gl, folk, S.seenAs);
    this.laysAir();
    this.lamps();
    this.shadeWide = phone ? 2048 : 3072;
    this.shades = [0, 1].map(() => {
      const t = gl.createTexture(), into = gl.createFramebuffer();
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, this.shadeWide, this.shadeWide);
      for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
      gl.bindFramebuffer(gl.FRAMEBUFFER, into);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, t, 0);
      return { t, into };
    });
    this.samples = phone ? 0 : 2;
    this.eased = 0;
    const s = deep.facts.sight;
    this.sight = { ...s, wide: Math.ceil((s.n[0] * s.n[1] * s.n[2]) / 8), bits: deep.part('sight'), lo: deep.facts.solid.lo };
    this.clock = gl.getExtension('EXT_disjoint_timer_query_webgl2');
    this.asked = [];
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
      const all = this.deep.floats(`things-${s.name}`), levels = ['near', 'far', 'speck'].map((level) => {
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
      return { name: s.name, all, levels, cells: s.cells, kind: s.name === 'kelp' ? 1 : s.name === 'lamp' ? 2 : s.name === 'cloth' ? 3 : 0, form: Forms[s.name.replace(/\d$/, '')] ?? 0 };
    });
    gl.bindVertexArray(null);
    this.kindOf = Object.fromEntries(this.kinds.map((k) => [k.name, k]));
  }

  adds(name, corners, faces, many = 8) {
    const gl = this.gl, vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    this.buffer(corners);
    for (let i = 0; i < 3; i++) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 3, gl.FLOAT, false, 36, i * 12);
    }
    this.buffer(faces, gl.ELEMENT_ARRAY_BUFFER);
    const laid = this.buffer(many * 56, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW);
    for (const [i, n, at] of [[3, 4, 0], [4, 4, 16], [5, 4, 32], [6, 2, 48]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, n, gl.FLOAT, false, 56, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    this.kindOf[name] = { name, kind: 0, levels: [{ vao, laid, faces: faces.length, picked: new Float32Array(many * 14), many: 0 }] };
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
    this.foam = { vao: gl.createVertexArray(), data: new Float32Array(1100 * 4) };
    gl.bindVertexArray(this.foam.vao);
    this.buffer(new Float32Array([-1, -1, 1, -1, 1, 1, -1, -1, 1, 1, -1, 1]));
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    this.foam.laid = this.buffer(this.foam.data.byteLength, gl.ARRAY_BUFFER, gl.DYNAMIC_DRAW);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.FLOAT, false, 16, 0);
    gl.vertexAttribDivisor(1, 1);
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
    const gl = this.gl, w = Math.max(2, Math.round(this.canvas.clientWidth * this.share)), h = Math.max(2, Math.round(this.canvas.clientHeight * this.share)), part = this.phone || this.eased > 1 ? 3 : 2;
    if (this.wide === w && this.high === h && this.sampled === this.samples && this.parted === part) return;
    this.sampled = this.samples;
    this.parted = part;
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
    const most = gl.getInternalformatParameter(gl.RENDERBUFFER, gl.RGBA16F, gl.SAMPLES) ?? [], samples = Math.min(this.samples, Math.max(0, ...most));
    for (const b of this.held ?? []) gl.deleteRenderbuffer(b);
    this.held = [];
    this.manyInto = null;
    if (samples > 1) {
      this.manyInto = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.manyInto);
      for (const [at, inside] of [[gl.COLOR_ATTACHMENT0, gl.RGBA16F], [gl.DEPTH_ATTACHMENT, gl.DEPTH_COMPONENT24]]) {
        const b = gl.createRenderbuffer();
        this.held.push(b);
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

  eases() {
    this.eased++;
    if (this.samples) this.samples = 0;
    else if (this.share > 0.6) this.share = Math.max(0.6, this.share * 0.85);
  }

  sunAt(h) {
    const off = Math.abs(h), high = 47 - 37 * Math.min(1, off * 1.35), a = (high * Math.PI) / 180, from = 0.62 + 0.55 * h, air = [Math.cos(a) * Math.sin(from), Math.sin(a), Math.cos(a) * Math.cos(from)], bent = [air[0] / 1.333, 0, air[2] / 1.333];
    bent[1] = Math.sqrt(1 - bent[0] ** 2 - bent[2] ** 2);
    const day = Math.max(0, 1 - off) ** 1.4 * 0.985 + 0.015, warm = Math.min(1, off * 1.4) * (off < 0.86 ? 1 : (1 - off) / 0.14) * (h < 0 ? 0.7 : 1);
    const sun = [1, 0.95 - 0.3 * warm, 0.86 - 0.52 * warm].map((v) => v * 3.6 * day * (off > 0.86 ? Math.max(0, (1 - off) / 0.14) : 1)), sky = [0.5, 0.78, 1].map((v) => v * 1.05 * day);
    return { h, air, sun: bent, day, uSunLight: sun, uSkyLight: sky, high: [0.16, 0.42, 0.95].map((v) => v * 1.6 * day), low: [0.75, 0.88, 1].map((v) => v * 1.5 * day), sees: sunMatrix(bent, [8, -32, -4], 126, 110) };
  }

  hour(h, softly = false) {
    this.at = h;
    if (softly && this.light) {
      if (!this.laying && Math.abs(this.light.h - h) > 0.0035) this.laying = { light: this.sunAt(h), jobs: this.shadeJobs(), done: 0 };
      return;
    }
    this.laying = { light: this.sunAt(h), jobs: this.shadeJobs(), done: 0, whole: true };
  }

  shadeJobs() {
    if (this.jobs) return this.jobs;
    const jobs = [];
    for (const m of this.meshes) if (['rockfar', 'homefar', 'cloth', 'rods'].includes(m.kind)) jobs.push({ m, cost: m.faces / 3 });
    for (const k of this.kinds) {
      if (!k.all.length || /lamp|cage|weed|bow|fish/.test(k.name)) continue;
      const picked = [];
      for (let i = 0; i < k.all.length; i += 14) if (k.kind === 1 || (k.all[i + 3] > 0.5 && k.all[i + 1] > -34)) picked.push(...k.all.subarray(i, i + 14));
      const l = k.levels[k.kind === 1 ? 1 : 2], room = l.picked.length;
      for (let i = 0; i < picked.length; i += room) jobs.push({ k, l, some: new Float32Array(picked.slice(i, i + room)), cost: ((l.faces / 3) * Math.min(room, picked.length - i)) / 14 });
    }
    return (this.jobs = jobs);
  }

  laysShade() {
    const gl = this.gl, y = this.laying, to = this.shades[1], whole = y.jobs.reduce((n, j) => n + j.cost, 0);
    gl.bindFramebuffer(gl.FRAMEBUFFER, to.into);
    gl.viewport(0, 0, this.shadeWide, this.shadeWide);
    gl.depthMask(true);
    if (!y.done) gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(2, 3);
    gl.disable(gl.CULL_FACE);
    let on = null, spent = 0;
    while (y.done < y.jobs.length && (y.whole || spent < whole / Shares)) {
      const j = y.jobs[y.done++], name = j.m ? 'shadeSolid' : 'shadeGrown';
      if (on !== name) this.use((on = name), { uSees: y.light.sees, uTime: 0, uMoved: Moved });
      if (j.m) this.piece(this.with.shadeSolid, j.m, true);
      else {
        gl.uniform1i(this.with.shadeGrown.at.uKind.where, j.k.kind);
        gl.bindVertexArray(j.l.vao);
        gl.bindBuffer(gl.ARRAY_BUFFER, j.l.laid);
        gl.bufferSubData(gl.ARRAY_BUFFER, 0, j.some);
        gl.drawElementsInstanced(gl.TRIANGLES, j.l.faces, gl.UNSIGNED_SHORT, 0, j.some.length / 14);
      }
      spent += j.cost;
    }
    this.counted.shade = spent;
    gl.disable(gl.POLYGON_OFFSET_FILL);
    if (y.done < y.jobs.length) return;
    this.shades.reverse();
    this.light = y.light;
    this.laying = null;
  }

  sees(box) {
    return (this.row[box >> 3] >> (box & 7)) & 1;
  }

  looksFrom(eye) {
    const { n, box, lo, wide, bits } = this.sight, q = eye.map((v, i) => Math.max(0, Math.min(n[i] - 1, Math.floor((v - lo[i]) / box)))), at = (q[2] * n[1] + q[1]) * n[0] + q[0];
    if (at !== this.boxed) {
      this.boxed = at;
      this.row = bits.subarray(at * wide, (at + 1) * wide);
      if (!this.row.some((v) => v)) this.row = new Uint8Array(wide).fill(255);
    }
  }

  piece(s, m, unseen = false) {
    const gl = this.gl;
    gl.uniform3fv(s.at.uLo.where, m.lo);
    gl.uniform3fv(s.at.uSize.where, m.size);
    gl.bindVertexArray(m.vao);
    gl.drawElements(gl.TRIANGLES, m.faces, m.type, 0);
    if (unseen) return;
    this.counted.draws++;
    this.counted.triangles += m.faces / 3;
    this.counted[m.kind] = (this.counted[m.kind] ?? 0) + m.faces / 3;
  }

  frame({ eye, way, fov = 74, time, dt = 0.016, breath = 1, pale = 0, handed = {}, souls = [], fish = {}, drift = null, held = false, feed = [999, 1, 0], own = [], foam = null, clear = 1 }) {
    const gl = this.gl;
    this.sized();
    this.counted = { draws: 0, triangles: 0 };
    if (this.laying) this.laysShade();
    this.looksFrom(eye);
    this.times(true);
    const e = eyeMatrix(eye, way, fov, this.wide / this.high, 0.06, 140), l = this.light, f = this.deep.facts, diving = this.deep.solid.diving, bell = this.deep.solid.bell(eye), a = bell?.diving ? { sky: 0.42, lamp: [0.5, 0.29, 0.12] } : this.airAt(eye);
    this.common = { uSees: e.seen, uEye: eye, uTime: time, uFeed: feed, uOwn: 0, uMoved: Moved, uVeiled: Number(Water.VeilMuch), uStirred: 0, uClear: f.water.clearer * clear, _UnderClear: [1, Math.max(0, -eye[1]), 1, 0], _UnderBed: [60, 0, 0, 0], _UnderLine: Moved4, _UnderLineBend: Moved4, uSun: l.sun, uSunAir: l.air, uSunLight: l.uSunLight, uSkyLight: l.uSkyLight, uSunSees: l.sees, uNets: this.nets, uGrain: this.grain, uCells: this.cells, uShade: this.shades[0].t, uAir: this.air, uAirLo: f.air.lo, uAirSize: f.air.n.map((n) => n * f.air.cell), uLamps: 1.15, uDay: l.day, uBack: e.back, uNearFar: [0.06, 140], uAirPocket: bell ? [...bell.at, 1] : [0, 0, 0, 0], uSkyHigh: l.high, uSkyLow: l.low };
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
      if (m.kind === 'divingbell' || m.kind === 'ship' || d > Far || !within(e.seen, m.lo, m.hi) || !m.boxes.some((b) => this.sees(b))) return false;
      const by = this.phone ? 0.5 : 1;
      if (m.alone) return m.kind === 'rockfar' || (m.kind === 'homemid') === d < Reach.mid * by;
      if (m.kind === 'rock') return d < Reach.near * by;
      if (m.kind === 'rockfar') return true;
      if (m.kind === 'home') return d < Reach.home * by;
      if (m.kind === 'homemid') return d >= Reach.home * by && d < Reach.mid * by;
      if (m.kind === 'homefar') return d >= Reach.mid * by;
      return d < (m.kind === 'rods' ? 72 : 52);
    }).sort((x, y) => x[1] - y[1]);
    gl.cullFace(gl.FRONT);
    for (const [m] of picks) if (m.kind !== 'cloth') {
      if (m.kind === 'rock' || m.kind === 'rockfar') gl.enable(gl.CULL_FACE);
      else gl.disable(gl.CULL_FACE);
      this.piece(s, m);
    }
    gl.disable(gl.CULL_FACE);
    for (const [m] of picks) if (m.kind === 'cloth') this.piece(s, m);
    if (diving) {
      const far = Math.hypot(...eye.map((v, i) => v - diving.at[i])), own = (kind, at) => {
        const m = this.meshes.find((m) => m.kind === kind);
        told(gl, s, { uMoved: at, uOwn: 1 });
        this.piece(s, m);
      };
      if (far < 60) own('divingbell', diving.at);
      if (eye[1] > -34) own('ship', diving.ship);
      told(gl, s, { uMoved: Moved, uOwn: 0 });
    }
    const g = this.use('grown'), thing = Reach.thing * (this.phone ? 0.6 : 1), sees = this.phone ? 0.6 : 1;
    for (const k of this.kinds) {
      if (!k.all.length || k.name === 'parrotfish' || k.name === 'smallfish') continue;
      const big = k.kind === 1 ? 4 : k.kind === 2 ? 3 : 1, [near, far, speck] = k.levels, n = this.sight.n, box = this.sight.box, lo = this.sight.lo;
      near.many = far.many = speck.many = 0;
      for (let c = 0; c < k.cells.length; c += 2) {
        const at = k.cells[c], end = (k.cells[c + 3] ?? k.all.length / 14) * 14;
        if (!this.sees(at)) continue;
        const low = [lo[0] + (at % n[0]) * box - 1.5, lo[1] + (Math.floor(at / n[0]) % n[1]) * box - 1.5, lo[2] + Math.floor(at / n[0] / n[1]) * box - 1.5], high = low.map((v, i) => v + box + 3 + (i === 1 && k.kind === 1 ? 7 : 0));
        if (Math.hypot(...eye.map((v, i) => Math.max(low[i] - v, 0, v - high[i]))) > Math.min(Far * 0.7, 12 + 2.4 * 28 * big) * sees || !within(e.seen, low, high)) continue;
        for (let i = k.cells[c + 1] * 14; i < end; i += 14) {
          const x = k.all[i] - eye[0], y = k.all[i + 1] - eye[1], z = k.all[i + 2] - eye[2], size = k.all[i + 3], r = k.kind === 1 ? size : size * 1.1 + 0.2, d = Math.hypot(x, k.kind === 1 ? Math.max(0, Math.abs(y + size / 2) - size / 2) : y, z), one = (i / 14) % 4;
          if (d > Math.min(Far * 0.7, 9 + size * 26 * big) * sees || (big === 1 && size < 1.3 && ((one % 2 && d > 19 * sees) || (one === 2 && d > 32 * sees))) || x * e.f[0] + (k.kind === 1 ? y + size / 2 : y) * e.f[1] + z * e.f[2] < -r) continue;
          const by = thing * (0.6 + 0.4 * size) * (k.kind === 1 ? 0.6 : 1), to = d < by ? near : d < by * (size > 1.2 ? 4.5 : 2.6) || k.kind ? far : speck;
          to.picked.set(k.all.subarray(i, i + 14), to.many++ * 14);
        }
      }
      this.laid(g, k, k.levels);
    }
    for (const name in handed) {
      const k = this.kindOf[name], l = k.levels[0], all = handed[name];
      l.many = Math.min(all.length / 14, l.picked.length / 14);
      if (!l.many) continue;
      l.picked.set(all.length > l.many * 14 ? all.slice(0, l.many * 14) : all);
      this.laid(g, k, [l]);
    }
    for (const [name, data] of own) {
      const k = this.kindOf[name], l = k.levels[0];
      l.many = Math.min(data.length / 14, l.picked.length / 14);
      l.picked.set(data.subarray(0, l.many * 14));
      this.laid(g, k, [l]);
    }
    this.use('fish');
    for (const name in fish) {
      const k = this.kindOf[name], [near, far] = k.levels;
      near.many = far.many = 0;
      for (let i = 0; i < fish[name].length; i += 14) {
        const at = [fish[name][i], fish[name][i + 1], fish[name][i + 2]], d = Math.hypot(at[0] - eye[0], at[1] - eye[1], at[2] - eye[2]);
        if (d > 50 || !this.sees(this.boxOf(at))) continue;
        const to = d < 4 ? near : far;
        to.picked.set(fish[name].subarray(i, i + 14), to.many++ * 14);
      }
      this.laid(this.with.fish, k, [near, far]);
    }
    this.people.draw(souls, { ...this.common, seen: e.seen, eye, dusk: 0.35 + 0.65 * (1 - Math.exp(Math.min(0, eye[1]) / 25)) }, this.counted);
    const w = this.use('face', { uBell: 0, uDisc: [eye[0], 0, eye[2], 140], uLamp: Moved });
    gl.bindVertexArray(this.empty);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.flat);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    gl.drawArrays(gl.TRIANGLES, 0, 6);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    for (const b of diving ? [...f.bells, diving.skin] : f.bells) {
      if (Math.hypot(...b.at.map((v, i) => v - eye[i])) > 40) continue;
      const lamp = b.diving ? [0.5, 0.29, 0.12] : this.airAt([b.at[0], b.at[1] + 1.2, b.at[2]]).lamp;
      told(gl, w, { uBell: 1, uDisc: [...b.at, b.diving ? b.wide : b.wide + 0.25], uLamp: lamp.map((v) => v * 1.5), uStirred: b.stirred ?? 0, uGlows: b.diving ? 0 : 1 });
      gl.depthMask(eye[1] < b.at[1]);
      gl.drawArrays(gl.TRIANGLES, 0, 6);
    }
    gl.disable(gl.BLEND);
    gl.depthMask(true);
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
    this.use('veil', { uDepth: this.depth, uSteps: held ? 48 : this.phone || this.eased > 1 ? 12 : 20, uTurn: held ? 0 : this.turn++ % 8 });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.manyInto ?? this.seenInto);
    gl.viewport(0, 0, this.wide, this.high);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.seenInto);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(false);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    const halo = this.use('halo', { uRight: e.r, uUp: e.u, uWide: 1, uAside: Moved });
    gl.bindVertexArray(this.halos);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, f.lamps.length);
    const [below, much] = Below(time);
    if (much > 0.01) {
      gl.bindVertexArray(this.empty);
      gl.disableVertexAttribArray(1);
      gl.disableVertexAttribArray(2);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.flat);
      gl.enableVertexAttribArray(0);
      gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
      gl.vertexAttrib3f(1, ...below);
      gl.vertexAttrib3f(2, 1.5 * much, 2 * much, 1.1 * much);
      told(gl, halo, { uWide: 3.6, uFeed: [-999, 1, 0] });
      gl.drawArrays(gl.TRIANGLES, 0, 6);
      told(gl, halo, { uWide: 0.7 });
      gl.drawArrays(gl.TRIANGLES, 0, 6);
      gl.disableVertexAttribArray(0);
    }
    if (foam) {
      const n = foam(this.foam.data, eye);
      this.use('bubble', { uRight: e.r, uUp: e.u });
      gl.bindVertexArray(this.foam.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.foam.laid);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.foam.data);
      gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, n);
    }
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
    const left = f.water.falls.map((k) => Math.exp(Math.min(0, eye[1] + Math.min(0, way[1]) * 24) * k)), here = left.map((v, i) => v * (l.uSkyLight[i] * (0.12 + a.sky) + l.uSunLight[i] * 0.16) + a.lamp[i] * (bell ? 0.1 : 0.7)), bright = here[0] * 0.2 + here[1] * 0.6 + here[2] * 0.35, want = 0.62 / (bright + 0.006) ** 0.72 * (bell ? 1.25 : 1);
    this.exposed = held || !this.exposed ? want : this.exposed + (want - this.exposed) * (1 - Math.exp(-dt * 0.9));
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, this.wide, this.high);
    this.use('shown', { uSeen: this.seen, uVeil: this.veil, uDepth: this.depth, uExposed: this.exposed, uBreath: breath, uPale: pale, uHere: here, uAdapt: 0.66, uVeilDot: [1 / this.veilWide[0], 1 / this.veilWide[1]] });
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    this.times(false);
  }

  boxOf(p) {
    const { n, box, lo } = this.sight, q = p.map((v, i) => Math.max(0, Math.min(n[i] - 1, Math.floor((v - lo[i]) / box))));
    return (q[2] * n[1] + q[1]) * n[0] + q[0];
  }

  times(begins) {
    const { gl, clock } = this;
    if (!clock || !this.timed) return;
    if (!begins) {
      if (this.now) gl.endQuery(clock.TIME_ELAPSED_EXT);
      return;
    }
    while (this.asked.length && gl.getQueryParameter(this.asked[0], gl.QUERY_RESULT_AVAILABLE)) {
      const q = this.asked.shift();
      if (!gl.getParameter(clock.GPU_DISJOINT_EXT)) this.card = (this.card ?? 0) * 0.9 + gl.getQueryParameter(q, gl.QUERY_RESULT) * 1e-7;
      gl.deleteQuery(q);
    }
    this.now = this.asked.length < 4;
    if (!this.now) return;
    const q = gl.createQuery();
    this.asked.push(q);
    gl.beginQuery(clock.TIME_ELAPSED_EXT, q);
  }

  laid(s, k, levels) {
    const gl = this.gl;
    gl.uniform1i(s.at.uKind.where, k.kind);
    gl.uniform1i(s.at.uForm.where, k.form);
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
