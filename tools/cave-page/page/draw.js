// Draws the test ground: its rock in squares of three metres, shapes where they are laid, ropes as tubes, up to four fires of which the nearest torch throws a true shadow (six small pictures of depth round it, of what is near it only), flames and water.
import { Dark, Flame, Rope, Solid, Water } from './shaders.js';
import { add, cross, dot, lens, long, seen, sub, times, unit } from './math.js';

const Around = 1024, Near = 0.035, Far = 7.5, Square = 3, Looks = { rock: [0, [0.3, 0.26, 0.21]], skin: [1, [0.4, 0.25, 0.17]], cloth: [2, [0.3, 0.24, 0.17]], wood: [3, [0.34, 0.22, 0.13]], hair: [4, [0.1, 0.06, 0.035]], ember: [5, [1, 1, 1]], wrap: [6, [0.42, 0.35, 0.25]], leather: [2, [0.16, 0.1, 0.06]], clay: [2, [0.42, 0.22, 0.12]], rope: [6, [0.5, 0.4, 0.26]], root: [3, [0.2, 0.14, 0.09]] };
const Still = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
const Faces = [[[1, 0, 0], [0, -1, 0]], [[-1, 0, 0], [0, -1, 0]], [[0, 1, 0], [0, 0, 1]], [[0, -1, 0], [0, 0, -1]], [[0, 0, 1], [0, -1, 0]], [[0, 0, -1], [0, -1, 0]]];

export class Drawing {
  constructor(canvas, hall, shapes) {
    const gl = canvas.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance' });
    if (!gl) throw new Error('This browser has no WebGL 2.');
    Object.assign(this, { canvas, gl, shapes: {}, tubes: [], drawn: 0 });
    this.solid = this.program(Solid);
    this.dark = this.program(Dark);
    this.rope = this.program(Rope);
    this.flame = this.program(Flame);
    this.water = this.program(Water);
    this.rock = this.squares(hall);
    for (const [name, s] of Object.entries(shapes)) this.shapes[name] = { ...this.laidOut(new Int16Array(s.at), new Int8Array(s.normal), new Uint8Array(s.shade), new Uint16Array(s.tri), gl.SHORT), unit: s.unit, look: s.look };
    this.none = gl.createVertexArray();
    this.cube();
    gl.enable(gl.DEPTH_TEST);
  }

  program({ v, f }) {
    const { gl } = this, made = gl.createProgram();
    for (const [kind, text] of [[gl.VERTEX_SHADER, v], [gl.FRAGMENT_SHADER, f]]) {
      const s = gl.createShader(kind);
      gl.shaderSource(s, text);
      gl.compileShader(s);
      gl.attachShader(made, s);
      if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    }
    gl.linkProgram(made);
    if (!gl.getProgramParameter(made, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(made));
    const at = {}, n = gl.getProgramParameter(made, gl.ACTIVE_UNIFORMS);
    for (let i = 0; i < n; i++) {
      const name = gl.getActiveUniform(made, i).name;
      at[name.replace('[0]', '')] = gl.getUniformLocation(made, name);
    }
    return { made, at };
  }

  laidOut(at, normal, shade, tri, kind) {
    const { gl } = this, vao = gl.createVertexArray(), put = (slot, data, type, normed) => {
      gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
      gl.enableVertexAttribArray(slot);
      gl.vertexAttribPointer(slot, 3, type, normed, 0, 0);
    };
    gl.bindVertexArray(vao);
    put(0, at, kind, false);
    put(1, normal, gl.BYTE, true);
    put(2, shade, gl.UNSIGNED_BYTE, true);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, many: tri.length, wide: tri instanceof Uint32Array ? gl.UNSIGNED_INT : gl.UNSIGNED_SHORT };
  }

  squares(hall) {
    const { at, tri } = hall, by = new Map();
    for (let t = 0; t < tri.length; t += 3) {
      const key = [0, 1, 2].map((k) => Math.floor((at[tri[t] * 3 + k] + 60) / Square)).join();
      if (!by.has(key)) by.set(key, []);
      by.get(key).push(tri[t], tri[t + 1], tri[t + 2]);
    }
    const all = new Uint32Array(tri.length), cells = [];
    let o = 0;
    for (const list of by.values()) {
      const lo = [Infinity, Infinity, Infinity], hi = [-Infinity, -Infinity, -Infinity];
      for (const i of list)
        for (let k = 0; k < 3; k++) {
          lo[k] = Math.min(lo[k], at[i * 3 + k]);
          hi[k] = Math.max(hi[k], at[i * 3 + k]);
        }
      all.set(list, o);
      const mid = lo.map((v, k) => (v + hi[k]) / 2);
      cells.push({ first: o * 4, many: list.length, mid, r: long(sub(hi, mid)) });
      o += list.length;
    }
    return { ...this.laidOut(at, hall.normal, hall.shade, all, this.gl.FLOAT), cells };
  }

  cube() {
    const { gl } = this;
    this.shade = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_CUBE_MAP, this.shade);
    gl.texStorage2D(gl.TEXTURE_CUBE_MAP, 1, gl.DEPTH_COMPONENT24, Around, Around);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_CUBE_MAP, k, v);
    this.frames = Faces.map((_, i) => {
      const f = gl.createFramebuffer();
      gl.bindFramebuffer(gl.FRAMEBUFFER, f);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_CUBE_MAP_POSITIVE_X + i, this.shade, 0);
      gl.drawBuffers([gl.NONE]);
      gl.readBuffer(gl.NONE);
      return f;
    });
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }

  tube(i, points, r) {
    const { gl } = this, Round = 7, n = points.length, at = new Float32Array(n * Round * 9), tri = [];
    let side = null, run = 0;
    points.forEach((p, k) => {
      const d = unit(sub(points[Math.min(n - 1, k + 1)], points[Math.max(0, k - 1)]));
      side = unit(sub(side ?? (Math.abs(d[1]) > 0.8 ? [1, 0, 0] : [0, 1, 0]), d.map((v) => v * dot(side ?? (Math.abs(d[1]) > 0.8 ? [1, 0, 0] : [0, 1, 0]), d))));
      const up = cross(d, side), wide = typeof r === 'function' ? r(k) : r;
      if (k) run += long(sub(p, points[k - 1]));
      for (let q = 0; q < Round; q++) {
        const a = (q / Round) * Math.PI * 2, out = add(side.map((v) => v * Math.cos(a)), up, Math.sin(a));
        at.set([...add(p, out, wide), ...out, Math.sin(a) * r_(wide), run, Math.cos(a) * r_(wide)], (k * Round + q) * 9);
        if (k + 1 < n) tri.push(k * Round + q, k * Round + ((q + 1) % Round), (k + 1) * Round + q, k * Round + ((q + 1) % Round), (k + 1) * Round + ((q + 1) % Round), (k + 1) * Round + q);
      }
    });
    let t = this.tubes[i];
    if (!t || t.many !== tri.length) {
      t = this.tubes[i] = { vao: gl.createVertexArray(), data: gl.createBuffer(), many: tri.length };
      gl.bindVertexArray(t.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, t.data);
      gl.bufferData(gl.ARRAY_BUFFER, at.byteLength, gl.DYNAMIC_DRAW);
      for (let k = 0; k < 3; k++) {
        gl.enableVertexAttribArray(k);
        gl.vertexAttribPointer(k, 3, gl.FLOAT, false, 36, k * 12);
      }
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(tri), gl.STATIC_DRAW);
      gl.bindVertexArray(null);
    }
    gl.bindBuffer(gl.ARRAY_BUFFER, t.data);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, at);
    return t;
  }

  rockFor(p, eye, far, planes) {
    const { gl, rock } = this;
    gl.uniformMatrix4fv(p.at.place, false, Still);
    gl.uniform1f(p.at.unit, 1);
    gl.uniform3f(p.at.from, 0, 0, 0);
    gl.bindVertexArray(rock.vao);
    for (const c of rock.cells) {
      if (long(sub(c.mid, eye)) - c.r > far || planes.some((n) => dot(n, sub(c.mid, eye)) < -c.r)) continue;
      gl.drawElements(gl.TRIANGLES, c.many, rock.wide, c.first);
      this.drawn += c.many / 3;
    }
  }

  things(p, items, colours) {
    const { gl } = this;
    for (const it of items) {
      const s = this.shapes[it.shape];
      if (!s) continue;
      const [kind, look] = Looks[it.look ?? s.look];
      gl.uniformMatrix4fv(p.at.place, false, it.at);
      gl.uniform1f(p.at.unit, s.unit);
      if (colours) {
        gl.uniform1i(p.at.kind, kind);
        gl.uniform3fv(p.at.look, it.tint ?? look);
      }
      gl.bindVertexArray(s.vao);
      gl.drawElements(gl.TRIANGLES, s.many, s.wide, 0);
      this.drawn += s.many / 3;
    }
  }

  shadows(fire, items) {
    const { gl } = this, p = this.dark, wide = lens(Math.PI / 2, 1, Near, Far);
    gl.useProgram(p.made);
    gl.viewport(0, 0, Around, Around);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1.5, 2);
    const near = items.filter((it) => !it.unshadowed && Math.hypot(it.at[12] - fire[0], it.at[13] - fire[1], it.at[14] - fire[2]) < 5.5);
    Faces.forEach(([d, up], i) => {
      gl.bindFramebuffer(gl.FRAMEBUFFER, this.frames[i]);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      const z = d.map((v) => -v), x = cross(up, z), y = cross(z, x), planes = [add(z, x, 1), add(z, x, -1), add(z, y, 1), add(z, y, -1)].map((n) => unit(n.map((v) => -v)));
      gl.uniformMatrix4fv(p.at.view, false, times(wide, seen(fire, x, y, z)));
      this.rockFor(p, fire, 6.2, planes);
      this.things(p, near, false);
    });
    gl.disable(gl.POLYGON_OFFSET_FILL);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }

  draw({ eye, look, roll, high, fires, items, tubes, flames, pools, rings, clock, close, dim, sharp = 1 }) {
    const { gl, canvas } = this, w = Math.round(canvas.clientWidth * Math.min(devicePixelRatio, 2) * sharp), h = Math.round(canvas.clientHeight * Math.min(devicePixelRatio, 2) * sharp);
    if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
    this.drawn = 0;
    const z = unit(look).map((v) => -v), flat = unit(cross([0, 1, 0], z)), straight = cross(z, flat), x = add(flat.map((v) => v * Math.cos(roll)), straight, Math.sin(roll)), y = cross(z, x);
    if (fires[0]) this.shadows(fires[0].at, items);
    gl.viewport(0, 0, w, h);
    gl.clearColor(0, 0, 0, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    const wide = w / h, view = times(lens(high, wide, 0.03, 40), seen(eye, x, y, z)), sy = Math.sin(high / 2), cy = Math.cos(high / 2), ax = Math.atan(Math.tan(high / 2) * wide), sx = Math.sin(ax), cx = Math.cos(ax), ahead = z.map((v) => -v);
    const planes = [add(ahead.map((v) => v * sx), x, cx), add(ahead.map((v) => v * sx), x, -cx), add(ahead.map((v) => v * sy), y, cy), add(ahead.map((v) => v * sy), y, -cy)];
    const at = new Float32Array(16), glow = new Float32Array(16);
    fires.slice(0, 4).forEach((f, i) => {
      at.set([...f.at, f.reach], i * 4);
      glow.set([...f.glow, 0], i * 4);
    });
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_CUBE_MAP, this.shade);
    const ready = (p) => {
      gl.useProgram(p.made);
      gl.uniformMatrix4fv(p.at.view, false, view);
      gl.uniform4fv(p.at.fires, at);
      gl.uniform4fv(p.at.glows, glow);
      gl.uniform1i(p.at.shade, 0);
      gl.uniform2f(p.at.depth, Near, Far);
      gl.uniform3fv(p.at.eye, eye);
      gl.uniform1f(p.at.close, close);
      gl.uniform1f(p.at.dim, dim);
      gl.uniform2f(p.at.size, w, h);
    };
    ready(this.solid);
    this.things(this.solid, items.filter((it) => !it.unseen), true);
    gl.uniform1i(this.solid.at.kind, 0);
    this.rockFor(this.solid, eye, 12, planes);
    ready(this.rope);
    for (const t of tubes) {
      const [kind, tint] = Looks[t.look];
      gl.uniform1i(this.rope.at.kind, kind);
      gl.uniform3fv(this.rope.at.look, tint);
      gl.bindVertexArray(t.tube.vao);
      gl.drawElements(gl.TRIANGLES, t.tube.many, gl.UNSIGNED_SHORT, 0);
    }
    gl.enable(gl.BLEND);
    gl.depthMask(false);
    gl.bindVertexArray(this.none);
    if (pools.length) {
      ready(this.water);
      gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
      gl.uniform1f(this.water.at.clock, clock);
      gl.uniform4fv(this.water.at.rings, rings);
      for (const p of pools) {
        gl.uniform4f(this.water.at.box, p.lo[0], p.lo[1], p.hi[0], p.hi[1]);
        gl.uniform1f(this.water.at.level, p.level);
        gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      }
    }
    gl.useProgram(this.flame.made);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.uniformMatrix4fv(this.flame.at.view, false, view);
    gl.uniform1f(this.flame.at.clock, clock);
    for (const f of flames) {
      const up = unit(add([0, 1, 0], f.lean));
      gl.uniform3fv(this.flame.at.at, f.at);
      gl.uniform3fv(this.flame.at.up, up);
      gl.uniform3fv(this.flame.at.side, unit(cross(up, sub(eye, f.at))));
      gl.uniform1f(this.flame.at.tall, f.tall);
      gl.uniform1f(this.flame.at.bright, f.bright * dim);
      gl.uniform1f(this.flame.at.seed, f.seed);
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}

const r_ = (wide) => Math.max(wide, 0.012);
