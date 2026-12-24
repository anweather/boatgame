// A place over the clouds, all that no other place has: the sea of cloud, the cloud that pours over the saddle of an evening, the bowl that mirrors the sky, whatever sways, bellies or flies in the wind (the place's own stirs), the ferry chair one rides, and a fall, which ends in cloud and begins again where one came up. A place says it wants this by `aloft`; the rest is asked for only then.
import { linked, program, texture, told, within } from './gl.js';
import * as own from './crownshaders.js';
import { Stride, Unit } from './town.js';

const Kinds = { bridge: 0, span: 0, net: 1, cloth: 1, kite: 2, chair: 3 }, Waits = 16, Pace = 1.25, Board = 1.6, DropsBy = 34;
const soft = (a, b, v) => {
  const u = Math.max(0, Math.min(1, (v - a) / (b - a)));
  return u * u * (3 - 2 * u);
};
const mixed = (a, b, u) => a.map((v, i) => v + (b[i] - v) * u);
const lucky = (n) => {
  const s = Math.sin(n * 127.1 + 311.7) * 43758.5453;
  return s - Math.floor(s);
};

export function risen(t) {
  return 0.42 * soft(0.2, 0.55, t) + 0.58 * soft(0.55, 0.78, t);
}

export function swayed(m, u, clock, windy = 1) {
  const w = 4 * u * (1 - u), p = m.side[0] * 7, side = (0.15 * Math.sin(clock * 0.83 + p) + 0.06 * Math.sin(clock * 1.9 + p * 2 + u * 5)) * w * m.much * windy, up = 0.05 * Math.sin(clock * 1.37 + u * 7 + p) * w * m.much * windy;
  return [m.side[0] * side, up, m.side[1] * side];
}

export function chairAt(m, seconds) {
  const long = Math.hypot(m.to[0] - m.from[0], m.to[2] - m.from[2]) - 2 * Board, cross = long / Pace, round = 2 * (cross + Waits), s = ((seconds % round) + round) % round, back = s >= cross + Waits, q = back ? s - cross - Waits : s, moves = q > Waits, v = moves ? (q - Waits) / cross : 0, eased = v * v * (3 - 2 * v) * 0.35 + v * 0.65, u = back ? 1 - eased : eased;
  const way = [(m.to[0] - m.from[0]) / (long + 2 * Board), (m.to[2] - m.from[2]) / (long + 2 * Board)], far = Board + long * u;
  return { u, moves, end: moves ? -1 : back ? 1 : 0, at: [m.from[0] + way[0] * far, m.from[1] + (m.to[1] - m.from[1]) * u - 4 * m.high * u * (1 - u), m.from[2] + way[1] * far], way };
}

function cells(n, many, salt) {
  const at = new Float32Array(many * many * 2);
  for (let i = 0; i < at.length; i++) at[i] = lucky(i * 1.37 + salt * 91.7);
  return (x, y) => {
    const gx = (x / n) * many, gy = (y / n) * many, cx = Math.floor(gx), cy = Math.floor(gy);
    let best = 9;
    for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) {
      const a = (cx + i + many) % many, b = (cy + j + many) % many, k = (b * many + a) * 2, dx = cx + i + at[k] - gx, dy = cy + j + at[k + 1] - gy, d = dx * dx + dy * dy;
      if (d < best) best = d;
    }
    return 1 - Math.min(1, Math.sqrt(best));
  };
}

function waves(n, many, salt) {
  const at = new Float32Array(many * many);
  for (let i = 0; i < at.length; i++) at[i] = lucky(i * 2.11 + salt * 57.3);
  return (x, y) => {
    const gx = (x / n) * many, gy = (y / n) * many, i = Math.floor(gx), j = Math.floor(gy), u = soft(0, 1, gx - i), v = soft(0, 1, gy - j), g = (a, b) => at[((b + many) % many) * many + ((a + many) % many)];
    return (g(i, j) * (1 - u) + g(i + 1, j) * u) * (1 - v) + (g(i, j + 1) * (1 - u) + g(i + 1, j + 1) * u) * v;
  };
}

export function puffs(n) {
  const out = new Uint8Array(n * n * 4), w = [4, 8, 16, 32, 64].map((m, i) => cells(n, m, i + 1)), v = [3, 6, 12, 24].map((m, i) => waves(n, m, i + 11));
  for (let y = 0, k = 0; y < n; y++)
    for (let x = 0; x < n; x++, k += 4) {
      const f = v[0](x, y) * 0.5 + v[1](x, y) * 0.27 + v[2](x, y) * 0.15 + v[3](x, y) * 0.08, a = w[0](x, y), b = w[1](x, y), c = w[2](x, y), d = w[3](x, y), e = w[4](x, y);
      out[k] = 255 * Math.min(1, Math.max(0, f * 0.55 + (a * 0.6 + b * 0.4) * 0.6 - 0.05));
      out[k + 1] = 255 * Math.min(1, b * 0.5 + c * 0.32 + d * 0.18);
      out[k + 2] = 255 * Math.min(1, d * 0.6 + e * 0.4);
      out[k + 3] = 255 * Math.min(1, Math.max(0, (f - 0.22) * 1.8));
    }
  return out;
}

export function mists(n) {
  const out = new Uint8Array(n * n * n * 2), made = [[4, 1], [8, 2], [8, 3], [16, 4]].map(([m, salt]) => {
    const at = new Float32Array(m * m * m);
    for (let i = 0; i < at.length; i++) at[i] = lucky(i * 1.71 + salt * 33.1);
    return (x, y, z) => {
      const g = [x, y, z].map((q) => (q / n) * m), i = g.map(Math.floor), f = g.map((q, k) => soft(0, 1, q - i[k])), h = (a, b, c) => at[(((i[2] + c) % m) * m + ((i[1] + b) % m)) * m + ((i[0] + a) % m)];
      const row = (b, c) => h(0, b, c) * (1 - f[0]) + h(1, b, c) * f[0], sheet = (c) => row(0, c) * (1 - f[1]) + row(1, c) * f[1];
      return sheet(0) * (1 - f[2]) + sheet(1) * f[2];
    };
  });
  for (let z = 0, k = 0; z < n; z++) for (let y = 0; y < n; y++) for (let x = 0; x < n; x++, k += 2) {
    const a = made[0](x, y, z), b = made[1](x, y, z);
    out[k] = 255 * Math.min(1, Math.max(0, (a * 0.66 + b * 0.34 - 0.5) * 1.5 + 0.5));
    out[k + 1] = 255 * Math.min(1, Math.max(0, (made[2](x, y, z) * 0.6 + made[3](x, y, z) * 0.4 - 0.5) * 1.5 + 0.5));
  }
  return out;
}

export class Crown {
  constructor(gl, town, small) {
    Object.assign(this, { gl, town, small, f: town.facts });
    const made = Object.entries(own).map(([n, s]) => [n, program(gl, s)]);
    this.programs = Object.fromEntries(made.map(([n, p]) => [n, linked(gl, p)]));
    const n = small ? 256 : 512, t = (this.puffs = gl.createTexture());
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, n, n, 0, gl.RGBA, gl.UNSIGNED_BYTE, puffs(n));
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.REPEAT], [gl.TEXTURE_WRAP_T, gl.REPEAT], [gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    const m = 40, d = (this.mist = gl.createTexture());
    gl.bindTexture(gl.TEXTURE_3D, d);
    gl.texImage3D(gl.TEXTURE_3D, 0, gl.RG8, m, m, m, 0, gl.RG, gl.UNSIGNED_BYTE, mists(m));
    for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(gl.TEXTURE_3D, k, gl.REPEAT);
    for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_3D, k, gl.LINEAR);
    this.empty = gl.createVertexArray();
    this.hung = town.facts.stirs.map((s) => {
      const way = [s.to[0] - s.from[0], s.to[2] - s.from[2]], l = Math.hypot(...way) || 1;
      return { ...s, long: l, side: [-way[1] / l, way[0] / l], made: null };
    });
    this.chair = this.hung.find((h) => h.kind === 'chair');
    this.feet = [0, -999, 0];
    this.ride = null;
  }

  gone() {
    const { gl } = this;
    for (const h of this.hung) this.drops(h);
    this.glass?.gone();
    gl.deleteTexture(this.puffs);
    gl.deleteTexture(this.mist);
  }

  drops(h) {
    if (!h.made) return;
    this.gl.deleteVertexArray(h.made.vao);
    for (const b of h.made.buffers) this.gl.deleteBuffer(b);
    h.made = null;
  }

  forgets() {
    for (const h of this.hung) this.drops(h);
  }

  lays(h) {
    const { gl, town } = this, p = town.facts.parts[h.part], from = [p[1] - 65.5, p[2] - 65.5, p[3] - 65.5], laid = town.laidWhole(h.part, from), n = laid.corners, u = new Uint16Array(laid.bytes.buffer, laid.bytes.byteOffset, (n * Stride) / 2), stir = new Float32Array(n * 4);
    if (!n) return;
    const lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9], d = [h.to[0] - h.from[0], h.to[1] - h.from[1], h.to[2] - h.from[2]], d2 = d.reduce((s, v) => s + v * v, 0) || 1, flat2 = d[0] * d[0] + d[2] * d[2] || 1;
    for (let i = 0; i < n; i++) {
      const at = [0, 1, 2].map((c) => from[c] + u[(i * Stride) / 2 + c] * Unit);
      for (let c = 0; c < 3; c++) {
        lo[c] = Math.min(lo[c], at[c]);
        hi[c] = Math.max(hi[c], at[c]);
      }
      const off = at.map((v, c) => v - h.from[c]);
      if (h.kind === 'bridge' || h.kind === 'span') {
        const v = Math.max(0, Math.min(1, (off[0] * d[0] + off[2] * d[2]) / flat2));
        stir.set([h.side[0], h.side[1], 4 * v * (1 - v), v], i * 4);
      } else if (h.kind === 'net' || h.kind === 'cloth') {
        const v = Math.max(0, Math.min(1, (off[0] * d[0] + off[2] * d[2]) / flat2)), line = h.from[1] + d[1] * v, down = h.kind === 'net' ? Math.max(0, Math.min(1, (h.from[1] + h.high - at[1]) / (h.high - 0.6))) : Math.max(0, (line - at[1]) / h.high);
        stir.set([0, 0, h.kind === 'net' ? Math.sin(Math.PI * v) * Math.sin(Math.PI * Math.min(1, down * 0.9 + 0.05)) : Math.min(1.1, down) ** 1.3, v * h.long], i * 4);
      } else if (h.kind === 'kite') stir.set([0, 0, Math.max(0, Math.min(1, off.reduce((s, v, c) => s + v * d[c], 0) / d2)) ** 1.4, 0], i * 4);
      else stir.set([0, 0, 1, 0], i * 4);
    }
    const vao = gl.createVertexArray(), buffers = [gl.createBuffer(), gl.createBuffer(), gl.createBuffer()];
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, laid.bytes, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 4, gl.UNSIGNED_SHORT, Stride, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.BYTE, true, Stride, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 2, gl.SHORT, false, Stride, 12);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffers[1]);
    gl.bufferData(gl.ARRAY_BUFFER, stir, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(3);
    gl.vertexAttribPointer(3, 4, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, buffers[2]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, laid.tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    const grown = h.kind === 'kite' ? 6 : h.kind === 'chair' ? h.long + 6 : 1.5;
    h.made = { vao, buffers, count: laid.tri.length, from, lo: lo.map((v) => v - grown), hi: hi.map((v) => v + grown) };
  }

  drift(h, clock, shared) {
    if (h.kind === 'chair') {
      const c = chairAt(h, shared);
      return c.at.map((v, i) => v - h.from[i]);
    }
    const p = h.from[0] * 0.37 + h.from[2] * 0.11 + h.high, q = h.much;
    return [q * 0.5 * Math.sin(clock * 0.33 + p), q * (0.8 * Math.sin(clock * 0.52 + p * 1.3) + 0.2 * Math.sin(clock * 1.7 + p)), q * (Math.sin(clock * 0.41 + p * 0.7) + 0.25 * Math.sin(clock * 1.3 + p))];
  }

  hangs(all, seen, eye, clock, shared, counted, least = 0) {
    const { gl } = this, s = this.programs.hangs;
    gl.useProgram(s.p);
    told(gl, s, { ...all, seen, windy: 1, wind: [0.93, 0, -0.36], feet: this.feet });
    for (const h of this.hung) {
      if (!h.made) this.lays(h);
      if (!h.made || !within(seen, h.made.lo, h.made.hi)) continue;
      const far = Math.hypot(...[0, 1, 2].map((c) => Math.max(h.made.lo[c] - eye[c], 0, eye[c] - h.made.hi[c])));
      if ((h.kind === 'net' && far > (this.small ? 60 : 170)) || (least && far > 60)) continue;
      told(gl, s, { from: h.made.from, kind: Kinds[h.kind], much: h.much, drift: this.drift(h, clock, shared) });
      gl.bindVertexArray(h.made.vao);
      gl.drawElements(gl.TRIANGLES, h.made.count, gl.UNSIGNED_INT, 0);
      counted.triangles += h.made.count / 3;
      counted.draws++;
    }
    gl.bindVertexArray(null);
  }

  casts(seen, clock, shared) {
    const { gl } = this, s = this.programs.hangsShade;
    gl.useProgram(s.p);
    told(gl, s, { seen });
    for (const h of this.hung) {
      if (!h.made || h.kind === 'kite' || !within(seen, h.made.lo, h.made.hi)) continue;
      told(gl, s, { from: h.made.from, kind: Kinds[h.kind], drift: this.drift(h, clock, shared) });
      gl.bindVertexArray(h.made.vao);
      gl.drawElements(gl.TRIANGLES, h.made.count, gl.UNSIGNED_INT, 0);
    }
    gl.bindVertexArray(null);
  }

  ropes(shared) {
    const { chair } = this;
    if (!chair) return [];
    const c = chairAt(chair, shared), pulley = [c.at[0], c.at[1] + 3.2, c.at[2]], end = (p, s) => [p[0] + s * c.way[0] * 0.2, p[1] + 3.75, p[2] + s * c.way[1] * 0.2];
    return [{ from: end(chair.from, 1), to: pulley, wide: 0.03, sag: 0.3 * c.u }, { from: pulley, to: end(chair.to, -1), wide: 0.03, sag: 0.3 * (1 - c.u) }];
  }

  told(all, t, shared) {
    const beat = Math.floor(shared / 2.6), on = lucky(beat * 0.731) < 0.62, s = (shared / 2.6 - beat) * 2.6, start = lucky(beat * 1.93) * 1.4, q = s - start, night = soft(0.4, 0.9, all.stars);
    const flash = on && q > 0 ? (Math.exp(-q * 9) + 0.8 * Math.exp(-Math.abs(q - 0.19) * 22) + 0.35 * Math.exp(-Math.abs(q - 0.42) * 14)) * night * 1.5 : 0;
    return { ...all, puffs: this.puffs, mist: this.mist, rise: risen(t), bank: this.f.bank ?? [150, 268, 118, 150], flash, tower: [-250, -2700, 1150], storm: [-900 + 1300 * lucky(beat * 0.37), -3300 + 1200 * lucky(beat * 0.53), 520 + 480 * lucky(beat * 0.91)] };
  }

  sea(all, cam, height, counted) {
    const { gl } = this, s = this.programs.sea, l = this.programs.seaLaid, wide_ = gl.canvas.width, share = this.small ? 0.34 : 0.42, wide = Math.max(2, Math.round(wide_ * share)), deep = Math.max(2, Math.round(height * share)), glass = this.apart(wide, deep);
    gl.bindFramebuffer(gl.FRAMEBUFFER, glass.into);
    gl.viewport(0, 0, wide, deep);
    gl.clearColor(0, 0, 0, 0);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.useProgram(s.p);
    gl.bindVertexArray(this.empty);
    told(gl, s, { ...all, seen: cam.seen, back: cam.back, most: this.small ? 40 : 72, pixel: 2 / (cam.t * deep) });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, wide_, height);
    gl.useProgram(l.p);
    told(gl, l, { back: cam.back, seaColour: glass.colour, seaDepth: glass.depth, screen: [wide_, height] });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    counted.draws += 2;
  }

  apart(wide, deep) {
    if (this.glass?.wide === wide && this.glass.deep === deep) return this.glass;
    this.glass?.gone();
    const { gl } = this, colour = texture(gl, { wide, deep, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }), depth = texture(gl, { wide, deep, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.NEAREST }), into = gl.createFramebuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, into);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, colour, 0);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depth, 0);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    const gone = () => {
      gl.deleteTexture(colour);
      gl.deleteTexture(depth);
      gl.deleteFramebuffer(into);
    };
    return (this.glass = { wide, deep, colour, depth, into, gone });
  }

  water(all, glass, size, counted) {
    const { gl } = this, s = this.programs.bowl;
    if (!this.f.bowl) return;
    gl.useProgram(s.p);
    gl.bindVertexArray(this.empty);
    told(gl, s, { ...all, bowlAt: this.f.bowl, mirror: glass?.picture ?? all.looks, mirrors: glass ? 1 : 0, screen: size });
    gl.drawArrays(gl.TRIANGLES, 0, 96 * 3);
    counted.draws++;
  }

  near(eye) {
    const b = this.f.bowl;
    return !!b && eye[1] > b[1] + 0.2 && Math.hypot(eye[0] - b[0], eye[2] - b[2]) < b[3] + (this.small ? 25 : 90);
  }

  pours(all, eye, grid, counted) {
    if (all.rise < 0.46 || !this.f.pour) return;
    const { gl } = this, s = this.programs.pour, l = this.programs.pourLaid, glass = this.glass, [x, y, z] = this.f.pour, boxLo = [x - 60, y - 78, z - 58], boxHi = [x + 98, y + 7, z + 58], inside = eye.every((v, i) => v > boxLo[i] - 0.3 && v < boxHi[i] + 0.3);
    gl.bindFramebuffer(gl.FRAMEBUFFER, glass.into);
    gl.viewport(0, 0, glass.wide, glass.deep);
    gl.clearColor(0, 0, 0, 0);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.useProgram(s.p);
    gl.enable(gl.CULL_FACE);
    gl.cullFace(gl.BACK);
    gl.bindVertexArray(this.empty);
    told(gl, s, { ...all, saddle: [x, y, z], boxLo, boxHi, most: this.small ? 26 : inside ? 64 : 56, heights: grid.heights, grid: grid.grid, gridSize: grid.gridSize });
    gl.drawArrays(gl.TRIANGLES, 0, 36);
    gl.disable(gl.CULL_FACE);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, gl.canvas.width, gl.canvas.height);
    gl.useProgram(l.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    told(gl, l, { back: all.back, seaColour: glass.colour, seaDepth: glass.depth, screen: [gl.canvas.width, gl.canvas.height] });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws += 2;
  }

  carries(at, clock) {
    if (this.ride) return [0, 0, 0];
    for (const h of this.hung) {
      if (h.kind !== 'bridge') continue;
      const dx = h.to[0] - h.from[0], dz = h.to[2] - h.from[2], u = ((at[0] - h.from[0]) * dx + (at[2] - h.from[2]) * dz) / (h.long * h.long);
      if (u < 0 || u > 1) continue;
      const off = Math.abs((at[0] - h.from[0]) * h.side[0] + (at[2] - h.from[2]) * h.side[1]), y = h.from[1] + (h.to[1] - h.from[1]) * u - 4 * h.high * u * (1 - u);
      if (off > 1.3 || Math.abs(y - at[1]) > 0.7) continue;
      const o = swayed(h, u, clock);
      o[1] -= 0.075 * 4 * u * (1 - u);
      return o;
    }
    return [0, 0, 0];
  }

  rides(dt, vx, vz, body, shared, falls) {
    this.feet = body.at;
    if (this.falling) {
      this.falling += dt;
      if (this.falling > 1.5) {
        body.back(body.home);
        this.falling = 0;
        falls(false);
      } else body.at[1] -= dt * 26;
      return true;
    }
    if (!body.stands && body.at[1] < Math.min(body.kept?.[1] ?? 0, 100) - DropsBy) {
      this.falling = 0.01;
      falls(true);
      return true;
    }
    const { chair } = this;
    if (!chair) return false;
    const c = chairAt(chair, shared), wish = Math.hypot(vx, vz), along = wish > 0.1 ? (vx * c.way[0] + vz * c.way[1]) / wish : 0;
    if (this.ride) {
      if (c.end >= 0 && this.ride.settled && Math.abs(along) > 0.5 && (along > 0) === (c.end === 1)) {
        const m = c.end ? chair.to : chair.from, s = c.end ? 1 : -1;
        body.set(m[0] + s * c.way[0] * 0.1, m[1] + 0.3, m[2] + s * c.way[1] * 0.1);
        this.ride = null;
        return true;
      }
      if (wish < 0.1 || c.moves) this.ride.settled = true;
      body.at = [c.at[0], c.at[1], c.at[2]];
      Object.assign(body, { up: 0, stands: true, swims: false, kept: [...body.at] });
      return true;
    }
    if (c.end < 0 || !body.stands) return false;
    const to = c.end ? -1 : 1, dx = c.at[0] - body.at[0], dz = c.at[2] - body.at[2];
    if (Math.hypot(dx, dz) < 1.35 && Math.abs(body.at[1] - c.at[1]) < 0.6 && along * to > 0.4) {
      this.ride = { settled: false };
      body.at = [...c.at];
      return true;
    }
    return false;
  }
}

export class Wind {
  constructor() {
    const button = document.createElement('button'), says = () => {
      button.textContent = this.quiet ? '\u{1F507}' : '\u{1F50A}';
      button.setAttribute('aria-label', this.quiet ? 'Hear the wind' : 'Be quiet');
    };
    button.style.cssText = 'width:42px;height:42px;border-radius:50%;background:#1c1a2699;font-size:17px;line-height:42px;padding:0;margin-right:8px';
    button.addEventListener('click', () => says((this.quiet = !this.quiet)));
    says();
    document.getElementById('bar').prepend(button);
    const context = (this.context = new AudioContext()), n = context.sampleRate * 6, buffer = context.createBuffer(2, n, context.sampleRate);
    for (let c = 0; c < 2; c++) {
      const d = buffer.getChannelData(c);
      let low = 0;
      for (let i = 0; i < n; i++) {
        low += (lucky(i * 0.37 + c * 911) * 2 - 1 - low) * 0.16;
        d[i] = low * Math.min(1, i / 9000, (n - i) / 9000);
      }
    }
    this.voices = [[260, 0.7, 1, 0], [720, 1.6, 0.93, 2.1]].map(([high, narrow, pace, from]) => {
      const source = context.createBufferSource(), filter = context.createBiquadFilter(), gain = context.createGain();
      Object.assign(source, { buffer, loop: true });
      source.playbackRate.value = pace;
      filter.type = 'bandpass';
      filter.frequency.value = high;
      filter.Q.value = narrow;
      gain.gain.value = 0;
      source.connect(filter).connect(gain).connect(context.destination);
      source.start(0, from);
      return { filter, gain, high };
    });
  }

  blows(clock, open) {
    const { quiet } = this;
    const gust = 0.55 + 0.3 * Math.sin(clock * 0.31) * Math.sin(clock * 0.17 + 1) + 0.15 * Math.sin(clock * 0.9);
    this.voices.forEach(({ filter, gain, high }, i) => {
      gain.gain.setTargetAtTime(quiet ? 0 : (i ? 0.05 * gust * gust * open : 0.1 * (0.35 + 0.65 * gust) * (0.3 + 0.7 * open)), this.context.currentTime, 0.5);
      filter.frequency.setTargetAtTime(high * (0.75 + 0.5 * gust), this.context.currentTime, 0.7);
    });
  }
}
