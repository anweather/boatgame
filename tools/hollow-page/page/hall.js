// The hollow as it was sent, read back and drawn: its squares of rock and town with their light laid in, the sun's beam with its own shadows, the lake with the whole hall upside down in it, people, sledges and boats lit by the air they stand in, the lamps' halos, and at the end the eye that opens slowly to the dark.
import { eyeMatrix, linked, mirrored, program, sunMatrix, told, within } from './gl.js';
import * as paints from './paints.js';

export const Stride = 28, Moments = 5;
export const Wide = 24;
const logged = (v) => (v ? 2 ** (v / 12.75 - 14) : 0);

async function joined(name, count) {
  const parts = await Promise.all(Array.from({ length: count }, async (_, i) => {
    const r = await fetch(`${name}-${i}.json`);
    if (!r.ok) throw new Error(`${name}-${i} did not come: ${r.status}`);
    return r.json();
  }));
  const bytes = parts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
  return new Uint8Array(await new Response(new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

export async function sent(on = () => {}) {
  const facts = await (await fetch('told.json')).json(), p = facts.sent;
  on(0.05);
  const [shapes, loose, air] = await Promise.all([joined('shapes', p.shapes), joined('loose', p.loose), joined('air', p.air)]);
  on(0.6);
  return { facts, ...laid(facts, shapes), loose: looseOf(facts, loose), air };
}

export function laid(facts, bytes) {
  const n = facts.corners, cells = [];
  let first = 0, o = n * Stride;
  for (const [layer, count, ends, x, y, z, unit, hx, hy, hz, kx, kz] of facts.cells) {
    const corners = new Uint8Array(count * Stride);
    for (let s = 0; s < Stride; s++) {
      const from = s * n + first;
      for (let i = 0; i < count; i++) corners[i * Stride + s] = bytes[from + i];
    }
    for (let axis = 0; axis < 3; axis++) for (let i = 0, was = 0, at = axis * 2; i < count; i++, at += Stride) {
      const z = corners[at] | (corners[at + 1] << 8);
      was = (was + ((z >>> 1) ^ -(z & 1))) & 65535;
      corners[at] = was & 255;
      corners[at + 1] = was >> 8;
    }
    const tri = new Uint16Array(ends);
    for (let i = 0, was = 0; i < ends; i++) {
      let v = 0, by = 0, b;
      do {
        b = bytes[o++];
        v |= (b & 127) << by;
        by += 7;
      } while (b & 128);
      was += (v >>> 1) ^ -(v & 1);
      tri[i] = was;
    }
    first += count;
    cells.push({ layer, count, ends, lo: [x, y, z], hi: [hx, hy, hz], square: [kx * Wide, kz * Wide], unit, corners, tri });
  }
  return { cells };
}

function looseOf(facts, bytes) {
  const out = {};
  let o = 0;
  for (const l of facts.sledges) {
    out[l.name] = { corners: bytes.slice(o, o + l.corners * 12), tri: new Uint16Array(bytes.slice(o + l.corners * 12, o + l.corners * 12 + l.tris * 2).buffer) };
    o += l.corners * 12 + l.tris * 2 + (l.tris % 2) * 2;
  }
  return out;
}

const Passed = new Set([5, 6, 9, 10, 12]);

export function solidOf(cell, looks) {
  const c = cell.corners, u = new Uint16Array(c.buffer), t = cell.tri, out = [], [x, y, z] = cell.lo, half = Stride / 2;
  for (let i = 0; i < t.length; i += 3) {
    if (Passed.has(looks[c[t[i] * Stride + 6]].kind)) continue;
    for (let k = 0; k < 3; k++) {
      const a = t[i + k] * half;
      out.push(x + u[a] * cell.unit, y + u[a + 1] * cell.unit, z + u[a + 2] * cell.unit);
    }
  }
  return new Float32Array(out);
}

export class Hall {
  constructor(gl, town, { fine = 2, phone = false } = {}) {
    Object.assign(this, { gl, town, phone, fine, counted: { triangles: 0, draws: 0 }, hands: new Float32Array(16), tints: new Float32Array(16), wakes: new Float32Array(16), moments: new Float32Array(Moments), clock: 0, dims: 1, opens: 1 });
    gl.getExtension('EXT_color_buffer_float') ?? gl.getExtension('EXT_color_buffer_half_float');
    gl.getExtension('OES_texture_float_linear');
    this.programs = {};
    const made = Object.entries(paints).filter(([, v]) => v?.vert).map(([k, v]) => [k, program(gl, v)]);
    for (const [k, p] of made) {
      try {
        this.programs[k] = linked(gl, p);
      } catch (e) {
        throw new Error(`${k}: ${e.message}`);
      }
    }
    this.looks = this.looksOf(town.facts.looks);
    for (const c of town.cells) this.put(c);
    this.loose = Object.fromEntries(Object.entries(town.loose).map(([k, l]) => [k, this.putLoose(l)]));
    this.airs(town);
    this.plane();
    this.lamps();
    this.puffs();
    this.shadow = this.depth(phone ? 1024 : 2048);
    this.measures = [0, 1].map(() => this.target(1, 1, false));
  }

  texture(inside, wide, high, format, type, data, linear) {
    const gl = this.gl, t = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texImage2D(gl.TEXTURE_2D, 0, inside, wide, high, 0, format, type, data);
    for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, linear ? gl.LINEAR : gl.NEAREST], [gl.TEXTURE_MAG_FILTER, linear ? gl.LINEAR : gl.NEAREST]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    return t;
  }

  looksOf(looks) {
    const gl = this.gl, n = looks.length, d = new Float32Array(n * 8);
    looks.forEach((l, i) => {
      d.set([...l.c, 0], i * 4);
      d.set([l.kind, l.smooth, l.glows, l.name === 'day rock' || l.name === 'leaf' ? 1 : 0], (n + i) * 4);
    });
    return this.texture(gl.RGBA32F, n, 2, gl.RGBA, gl.FLOAT, d, false);
  }

  add(name, corners, tri) {
    this.loose[name] = this.putLoose({ corners, tri });
  }

  put(c) {
    const gl = this.gl, corners = gl.createBuffer(), ends = gl.createBuffer();
    c.vao = gl.createVertexArray();
    gl.bindVertexArray(c.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, corners);
    gl.bufferData(gl.ARRAY_BUFFER, c.corners, gl.STATIC_DRAW);
    const whole = (i, n, type, at) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribIPointer(i, n, type, Stride, at);
    }, part = (i, n, type, at) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, n, type, true, Stride, at);
    };
    whole(0, 3, gl.UNSIGNED_SHORT, 0);
    whole(1, 2, gl.UNSIGNED_BYTE, 6);
    part(2, 3, gl.BYTE, 8);
    part(3, 1, gl.UNSIGNED_BYTE, 11);
    part(4, 4, gl.UNSIGNED_BYTE, 12);
    part(5, 3, gl.BYTE, 16);
    part(6, 1, gl.UNSIGNED_BYTE, 19);
    part(7, 2, gl.BYTE, 20);
    part(8, 4, gl.UNSIGNED_BYTE, 22);
    part(9, 1, gl.UNSIGNED_BYTE, 26);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, ends);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, c.tri, gl.STATIC_DRAW);
    if (c.layer >= 3) c.corners = c.tri = null;
    gl.bindVertexArray(null);
  }

  putLoose(l) {
    const gl = this.gl, vao = gl.createVertexArray(), a = gl.createBuffer(), b = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, a);
    gl.bufferData(gl.ARRAY_BUFFER, l.corners, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.SHORT, true, 12, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribIPointer(1, 2, gl.UNSIGNED_BYTE, 12, 6);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 3, gl.BYTE, true, 12, 8);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, b);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, l.tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, ends: l.tri.length };
  }

  airs({ facts, air }) {
    const gl = this.gl, [x, y, z] = facts.air.many, n = x * y * z, lamp = new Float32Array(n * 4), way = new Float32Array(n * 4), spot = new Float32Array(n * 4), at = (i, k) => air[i * 13 + k], small = (v) => (v > 127 ? v - 256 : v) / 127;
    for (let i = 0; i < n; i++) {
      const m = logged(at(i, 3)) / 255;
      lamp.set([at(i, 0) * m, at(i, 1) * m, at(i, 2) * m, logged(at(i, 7))], i * 4);
      way.set([small(at(i, 4)), small(at(i, 5)), small(at(i, 6)), logged(at(i, 12))], i * 4);
      spot.set([8, 9, 10, 11].map((k) => logged(at(i, k))), i * 4);
    }
    for (let turn = 0; turn < 2; turn++) {
      const was = lamp.slice(), waysWas = way.slice(), spotWas = spot.slice();
      for (let i = 0; i < n; i++) {
        if (was[i * 4] > 1e-4) continue;
        let many = 0;
        const a = [0, 0, 0, 0], b = [0, 0, 0, 0], c = [0, 0, 0, 0];
        for (const d of [1, -1, x, -x, x * y, -x * y]) {
          const j = i + d;
          if (j < 0 || j >= n || was[j * 4] <= 1e-4) continue;
          many++;
          for (let k = 0; k < 4; k++) {
            a[k] += was[j * 4 + k];
            b[k] += waysWas[j * 4 + k];
            c[k] += spotWas[j * 4 + k];
          }
        }
        if (many) for (let k = 0; k < 4; k++) {
          lamp[i * 4 + k] = a[k] / many;
          way[i * 4 + k] = b[k] / many;
          spot[i * 4 + k] = c[k] / many;
        }
      }
    }
    const put = (d) => {
      const t = gl.createTexture();
      gl.bindTexture(gl.TEXTURE_3D, t);
      gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA16F, x, y, z, 0, gl.RGBA, gl.FLOAT, d);
      for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(gl.TEXTURE_3D, w, gl.CLAMP_TO_EDGE);
      gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MIN_FILTER, gl.LINEAR);
      gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
      return t;
    }, s = facts.air.step;
    this.air = { airLamp: put(lamp), airWay: put(way), airSpot: put(spot), airFrom: facts.air.from.map((v) => v - s / 2), airSize: [x * s, y * s, z * s] };
  }

  plane() {
    const gl = this.gl, sheet = (list) => {
      const vao = gl.createVertexArray(), b = gl.createBuffer();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, b);
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(list), gl.STATIC_DRAW);
      gl.enableVertexAttribArray(0);
      gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
      gl.bindVertexArray(null);
      return { vao, count: list.length / 2 };
    }, cut = (x0, z0, x1, z1, n) => {
      const out = [];
      for (let i = 0; i < n; i++) for (let j = 0; j < n; j++) {
        const [a, b, c, d] = [x0 + ((x1 - x0) * i) / n, z0 + ((z1 - z0) * j) / n, x0 + ((x1 - x0) * (i + 1)) / n, z0 + ((z1 - z0) * (j + 1)) / n];
        out.push(a, b, c, b, a, d, c, b, c, d, a, d);
      }
      return out;
    };
    this.water = sheet(cut(-164, -196, 176, 64, 6));
    this.cloth = sheet(cut(0, 0, 1, 1, 14));
    this.empty = gl.createVertexArray();
  }

  lamps() {
    const gl = this.gl, all = this.town.facts.lamps, d = new Float32Array(all.length * 8);
    all.forEach(([x, y, z, much, size, r, g, b], i) => d.set([x, y, z, size, r, g, b, 0.35 + Math.min(1.6, much * 0.35)], i * 8));
    this.lampData = d;
    this.lampRest = d.slice();
    this.halos = { vao: gl.createVertexArray(), buffer: gl.createBuffer(), count: all.length, more: 0 };
    this.lampData = new Float32Array((all.length + 24) * 8);
    this.lampData.set(d);
    gl.bindVertexArray(this.halos.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.halos.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, this.lampData, gl.DYNAMIC_DRAW);
    for (const i of [0, 1]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, i * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
  }

  puffs() {
    const gl = this.gl;
    this.smokes = { vao: gl.createVertexArray(), count: 64 };
    gl.bindVertexArray(this.smokes.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, Float32Array.from({ length: 64 }, (_, i) => i / 64), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 1, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(0, 1);
    gl.bindVertexArray(null);
  }

  depth(size) {
    const gl = this.gl, t = this.texture(gl.DEPTH_COMPONENT24, size, size, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null, true), frame = gl.createFramebuffer();
    gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE);
    gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL);
    gl.bindFramebuffer(gl.FRAMEBUFFER, frame);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, t, 0);
    gl.drawBuffers([gl.NONE]);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return { t, frame, size };
  }

  target(wide, high, deep, many = 0) {
    const gl = this.gl, t = this.texture(gl.RGBA16F, wide, high, gl.RGBA, gl.HALF_FLOAT, null, true), frame = gl.createFramebuffer(), out = { t, frame, wide, high };
    gl.bindFramebuffer(gl.FRAMEBUFFER, frame);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0);
    if (deep) {
      const own = many ? (out.drawn = gl.createFramebuffer()) : frame, store = (kind, at) => {
        const r = gl.createRenderbuffer();
        gl.bindRenderbuffer(gl.RENDERBUFFER, r);
        gl.renderbufferStorageMultisample(gl.RENDERBUFFER, many, kind, wide, high);
        gl.framebufferRenderbuffer(gl.FRAMEBUFFER, at, gl.RENDERBUFFER, r);
        (out.stores ??= []).push(r);
      };
      gl.bindFramebuffer(gl.FRAMEBUFFER, own);
      if (many) store(gl.RGBA16F, gl.COLOR_ATTACHMENT0);
      store(gl.DEPTH_COMPONENT24, gl.DEPTH_ATTACHMENT);
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return out;
  }

  gone(t) {
    const gl = this.gl;
    gl.deleteTexture(t.t);
    gl.deleteFramebuffer(t.frame);
    if (t.drawn) gl.deleteFramebuffer(t.drawn);
    t.stores?.forEach((r) => gl.deleteRenderbuffer(r));
  }

  sized(wide, high) {
    if (this.wide === wide && this.high === high) return;
    if (this.main) [this.main, this.mirror, ...this.blurs].forEach((t) => this.gone(t));
    Object.assign(this, { wide, high });
    this.main = this.target(wide, high, true, this.phone ? 2 : 4);
    this.mirror = this.target(Math.max(8, wide >> 1), Math.max(8, high >> 1), true);
    this.blurs = Array.from({ length: 6 }, (_, i) => this.target(Math.max(4, wide >> (i + 1)), Math.max(4, high >> (i + 1)), false));
  }

  light(minutes, hour) {
    const f = this.town.facts, rad = Math.PI / 180, h = Math.max(-24, Math.min(24, minutes)) * 0.25 * rad, d = f.today * rad, p = f.north * rad, open = Math.max(0, Math.min(1, (f.minutes / 2 - Math.abs(minutes)) / 2.5));
    this.sunWay = [-Math.cos(d) * Math.sin(h), Math.sin(p) * Math.sin(d) + Math.cos(p) * Math.cos(d) * Math.cos(h), Math.cos(p) * Math.sin(d) - Math.sin(p) * Math.cos(d) * Math.cos(h)];
    this.open = open;
    this.closes?.(minutes);
    this.moments.fill(0);
    const m = f.moments, x = Math.max(0, Math.min(Moments - 1.001, ((minutes - m[0]) / (m[Moments - 1] - m[0])) * (Moments - 1))), i = Math.floor(x);
    this.moments[i] = (1 - (x - i)) * (this.share ?? this.open);
    this.moments[i + 1] = (x - i) * (this.share ?? this.open);
    const up = Math.sin(((hour - 6) / 12) * Math.PI), day = Math.max(0, Math.min(1, up * 1.8 + 0.18)), red = Math.max(0, 1 - Math.abs(up) * 3.2);
    this.day = day;
    this.skyTint = [0.55 + 0.5 * red, 0.75, 1.05 - 0.4 * red].map((v) => v * (0.005 + day * 1.5) * (this.skyShare ?? 1));
    this.skySeen = [0.34 + 0.5 * red, 0.55, 0.95 - 0.3 * red].map((v) => v * (0.006 + day * 2.4));
    this.coveDay = 0.01 + day * 1.8;
    this.sunTint = [8.4, 7.4, 5.8];
    this.at = [0, 1, 2].map((k) => (k === 1 ? 3 : f.mouth[k] - (this.sunWay[k] * (f.mouth[1] - 3)) / this.sunWay[1]));
  }

  common(eye, seen, under) {
    return { eye, seen, under, clock: this.clock, dims: this.dims, sunWay: this.sunWay, sunTint: this.sunTint, skyTint: this.skyTint, mouth: this.town.facts.mouth, ...(this.slit && { slit: this.slit }), beam: [this.town.facts.mouthRadius, this.open, 0.0024, 0], coveDay: this.coveDay, misty: this.misty ?? 0.0007, hand: this.hands, handTint: this.tints, momentOf: this.moments, looks: this.looks, shade: this.shadow.t, shadeAt: this.shadeAt, ...this.air };
  }

  shadows(things) {
    if (this.open <= 0) {
      this.shadeAt ??= new Float32Array(16);
      return;
    }
    const gl = this.gl, half = 13;
    this.shadeAt = sunMatrix(this.sunWay, this.at, half, 40);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.shadow.frame);
    gl.viewport(0, 0, this.shadow.size, this.shadow.size);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1.5, 3);
    const s = this.programs.cast;
    gl.useProgram(s.p);
    told(gl, s, { seen: this.shadeAt });
    for (const c of this.town.cells) {
      if (c.layer >= 3 || !within(this.shadeAt, c.lo, c.hi)) continue;
      told(gl, s, { lo: c.lo, unit: c.unit });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.ends, gl.UNSIGNED_SHORT, 0);
      this.counted.draws++;
    }
    gl.disable(gl.POLYGON_OFFSET_FILL);
    this.things(things, this.common([0, 0, 0], this.shadeAt, -99));
    things.crowd?.draw('shade', { seen: this.shadeAt }, (o) => Math.hypot(o.f.at[0] - this.at[0], o.f.at[2] - this.at[2]) < 17, this.counted, 1);
  }

  things(things, all) {
    const gl = this.gl, s = this.programs.loose;
    gl.useProgram(s.p);
    told(gl, s, all);
    for (const t of things.loose ?? []) {
      const m = this.loose[t.name];
      told(gl, s, { stands: [...t.at, t.yaw] });
      gl.bindVertexArray(m.vao);
      gl.drawElements(gl.TRIANGLES, m.ends, gl.UNSIGNED_SHORT, 0);
      this.counted.draws++;
      this.counted.triangles += m.ends / 3;
    }
    if (things.sheets?.length) {
      const h = this.programs.held;
      gl.useProgram(h.p);
      told(gl, h, all);
      gl.bindVertexArray(this.cloth.vao);
      for (const c of things.sheets) {
        gl.uniform3fv(h.at.corner.where, c.corners.flat());
        told(gl, h, { sags: c.sags });
        gl.drawArrays(gl.TRIANGLES, 0, this.cloth.count);
      }
    }
    gl.bindVertexArray(null);
  }

  scene(view, eye, under, things, reach, shape, dot_) {
    const gl = this.gl, all = this.common(eye, view, under), s = this.programs.hall;
    gl.clearColor(0, 0, 0, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.useProgram(s.p);
    told(gl, s, all);
    const list = [];
    for (const c of this.town.cells) {
      const far = Math.hypot(...[0, 1, 2].map((k) => Math.max(c.lo[k] - eye[k], 0, eye[k] - c.hi[k])));
      if (c.layer !== 3) {
        const off = Math.hypot(...[0, 1].map((k) => Math.max(c.square[k] - eye[k * 2], 0, eye[k * 2] - c.square[k] - Wide)));
        if (c.layer > 3 ? off < reach : off >= reach) continue;
      }
      if (c.layer === 2 && far > reach) continue;
      if (c.hi[1] < under || !within(view, c.lo, c.hi)) continue;
      list.push([far, c]);
    }
    list.sort((a, b) => a[0] - b[0]);
    for (const [, c] of list) {
      told(gl, s, { lo: c.lo, unit: c.unit });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.ends, gl.UNSIGNED_SHORT, 0);
      this.counted.draws++;
      this.counted.triangles += c.ends / 3;
    }
    this.things(things, all);
    things.crowd?.draw('person', all, (o) => o.f.inView !== false && o.far < 130, this.counted);
    const sk = this.programs.sky;
    gl.useProgram(sk.p);
    told(gl, sk, { ...all, back: this.back, skySeen: this.skySeen });
    gl.depthFunc(gl.LEQUAL);
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthFunc(gl.LESS);
    return { all, shape, dot_ };
  }

  after({ all, shape, dot_ }) {
    const gl = this.gl;
    gl.enable(gl.BLEND);
    gl.depthMask(false);
    const m = this.programs.smoke;
    gl.useProgram(m.p);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    told(gl, m, { ...all, foot: [27.8, 12.6, -53], shape });
    gl.bindVertexArray(this.smokes.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.smokes.count);
    const g = this.programs.glow;
    gl.useProgram(g.p);
    gl.blendFunc(gl.ONE, gl.ONE);
    told(gl, g, { ...all, shape, dot_ });
    gl.bindVertexArray(this.halos.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.halos.count + this.halos.more);
    gl.bindVertexArray(null);
    gl.disable(gl.BLEND);
    gl.depthMask(true);
    this.counted.draws += 2;
  }

  halosNow(shut, carried) {
    const gl = this.gl, d = this.lampData;
    d.set(this.lampRest);
    for (const [i, much] of shut) d[i * 8 + 7] *= much;
    this.halos.more = Math.min(24, carried.length);
    carried.slice(0, 24).forEach(([x, y, z, much], k) => d.set([x, y, z, 0.12, 1, 0.6, 0.3, much], (this.halos.count + k) * 8));
    gl.bindBuffer(gl.ARRAY_BUFFER, this.halos.buffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, d);
  }

  draw(eye, way, fov, things, share) {
    const gl = this.gl, { wide, high } = this, aspect = wide / high;
    Object.assign(this.counted, { triangles: 0, draws: 0 });
    const v = eyeMatrix(eye, way, fov, aspect, 0.07, 520), shape = [v.t / aspect, v.t], dot_ = [1 / (v.t * high * 0.5), 0];
    this.back = v.back;
    this.view = v;
    gl.disable(gl.CULL_FACE);
    if (things.crowd) things.crowd.take(things.people, eye, v.seen, this.phone ? { folkNear: 26, folkMost: 34, folkWhole: 4, wholeMost: 3 } : { folkNear: 45, folkMost: 80, folkWhole: 9, wholeMost: 8 });
    this.shadows(things);
    const wet = eye[1] < 60 && eye[0] < 150;
    if (wet) {
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.mirror.frame);
      gl.viewport(0, 0, this.mirror.wide, this.mirror.high);
      const below = [eye[0], -eye[1], eye[2]], flipped = mirrored(v.seen, 0), b = this.back;
      this.back = Float32Array.from(b, (n, i) => (i % 4 === 1 ? -n : n));
      this.after(this.scene(flipped, below, 0.01, things, this.phone ? 8 : 20, shape, [dot_[0] * 2, 0]));
      this.back = b;
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.main.drawn);
    gl.viewport(0, 0, wide, high);
    const kept = this.scene(v.seen, eye, -99, things, this.phone ? 26 : 44, shape, dot_);
    if (wet) {
      const s = this.programs.lake;
      gl.useProgram(s.p);
      told(gl, s, { ...kept.all, mirror: this.mirror.t, screen: [wide, high], wakes: this.wakes });
      gl.bindVertexArray(this.water.vao);
      gl.drawArrays(gl.TRIANGLES, 0, this.water.count);
      gl.bindVertexArray(null);
      this.counted.draws++;
    }
    things.crowd?.under(kept.all, this.counted);
    this.after(kept);
    gl.bindFramebuffer(gl.READ_FRAMEBUFFER, this.main.drawn);
    gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, this.main.frame);
    gl.blitFramebuffer(0, 0, wide, high, 0, 0, wide, high, gl.COLOR_BUFFER_BIT, gl.NEAREST);
    gl.disable(gl.DEPTH_TEST);
    gl.bindVertexArray(this.empty);
    const pass = (name, to, more) => {
      const s = this.programs[name];
      gl.bindFramebuffer(gl.FRAMEBUFFER, to?.frame ?? null);
      gl.viewport(0, 0, to?.wide ?? wide, to?.high ?? high);
      gl.useProgram(s.p);
      told(gl, s, more);
      gl.drawArrays(gl.TRIANGLES, 0, 3);
    };
    let from = this.main;
    this.blurs.forEach((b, i) => {
      pass('smaller', b, { picture: from.t, dot_: [1 / from.wide, 1 / from.high], first: i ? 0 : 1 });
      from = b;
    });
    const [now, was] = this.measures;
    pass('measured', was, { picture: this.blurs[3].t, before: now.t, share });
    this.measures = [was, now];
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    for (let i = this.blurs.length - 1; i > 0; i--) pass('larger', this.blurs[i - 1], { picture: this.blurs[i].t, dot_: [0.5 / this.blurs[i].wide, 0.5 / this.blurs[i].high], share: 0.62 });
    gl.disable(gl.BLEND);
    pass('shown', null, { picture: this.main.t, bloom: this.blurs[0].t, measure: this.measures[0].t, opens: this.opens, clock: this.clock });
    gl.bindVertexArray(null);
  }
}
