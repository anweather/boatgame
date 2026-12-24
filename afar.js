// What lies past a place's own ground and is never walked to: home on the horizon, the far side of a ring of rock (Vista, triangles with a colour each corner, or with the kind of stone it is and the game's own shader over it, their faces found from the picture itself, drawn as if nearer so that nothing is cut off by the eye's reach); a fall of water (Fall); and the white water where the sea breaks on a reef (Surf).
import { linked, program, told, within } from './gl.js';
import { begun, handed } from './gorge.js';
import { rock } from './gorgeshaders.js';
import * as shaders from './shaders.js';

const unfolded = (v) => (v >>> 1) ^ -(v & 1), Reach = 1450;

const stone = () => ({
  vert: shaders.vista.vert.replace('out vec3 at, own;', 'out vec3 at;\nflat out vec3 told_;\nout float open_;').replace('own = pow(tint, vec3(2.2));', 'told_ = tint * 63.0;\n  open_ = tint.b;'),
  frag: `${shaders.shared.air}${shaders.shared.lit}
${begun}${handed('at')}
#define StandInClip(a, b)
#define GroundShadeAt(p) 1.0
#define FireLightShadowedOn(a, b, c, d, e) embered(a, b)
#define LowSunGrazing(a, b) 0.0
#define DulledFar(c, p, x) (c)
#define _SeaUnder 0.0
#define UnderWater(a, b) vec3(0.0)
#define AirSeen(a) 1.0
#define _SeaLevel 0.0
const vec4 _RockOld = vec4(0.215, 0.18, 0.14, 1.0), _RockDark = vec4(0.07, 0.061, 0.052, 1.0), _RockFresh = vec4(0.4, 0.352, 0.285, 1.0), _RockSoft = vec4(0.235, 0.125, 0.075, 1.0), _RockTurf = vec4(0.1, 0.12, 0.037, 1.0);
uniform float under;
uniform vec3 middle;
in vec3 at;
flat in vec3 told_;
in float open_;
out vec4 colour;
${rock}
void main() {
  if (at.y < under) discard;
  vec3 n = normalize(cross(dFdx(at), dFdy(at)));
  if (dot(n, eye - at) < 0.0) n = -n;
  shadedBy = n;
  float fresh = floor(told_.r / 16.0 + 0.01);
  Varyings v;
  v.positionCS = gl_FragCoord;
  v.positionWS = at;
  v.local = at - middle;
  v.normalWS = n;
  v.kind = vec3(fresh / 3.0, told_.g / 63.0, (told_.r - fresh * 16.0) / 15.0);
  v.open = open_;
  colour = toned(Frag(v, true).rgb);
}`,
});

const quick = { ...shaders.vista, vert: shaders.vista.vert.replace('own = pow(tint, vec3(2.2));', 'own = vec3(0.17, 0.15, 0.12) * (0.5 + 0.6 * tint.b);') };

export function vistaOf(town, coarse = false) {
  const { from, step, corners: n, triangles } = coarse ? town.facts.coarse : town.facts.vista, own = coarse ? 'coarse-' : '', c = town.section(`${own}vista-corners`), f = town.section(`${own}vista-faces`), many = triangles * 3, bytes = new ArrayBuffer(n * 16), at = new Float32Array(bytes), tint = new Uint8Array(bytes), tri = new Uint32Array(many), far = [0, 0, 0];
  for (let k = 0; k < 3; k++)
    for (let i = 0, was = 0, o = k * n * 3; i < n; i++) {
      was += unfolded(c[o + i] | (c[o + n + i] << 8) | (c[o + n * 2 + i] << 16));
      at[i * 4 + k] = from[k] + was * step;
      far[k] = Math.max(far[k], at[i * 4 + k]);
    }
  for (let k = 0; k < 3; k++) for (let i = 0, was = 0, o = (9 + k) * n; i < n; i++) tint[i * 16 + 12 + k] = Math.round(((was += unfolded(c[o + i])) * 255) / 63);
  for (let i = 0, next = 0; i < many; i++) {
    const v = next - (f[i] | (f[many + i] << 8) | (f[many * 2 + i] << 16));
    tri[i] = v;
    if (v === next) next++;
  }
  return { bytes, tri, lo: from, hi: far };
}

export class Vista {
  constructor(gl, town, coarse, before) {
    const { bytes, tri, lo, hi } = vistaOf(town, coarse);
    Object.assign(this, { gl, lo, hi, middle: town.facts.vista.stone ?? [0, 0, 0], made: town.facts.vista.stone ? (before?.made ?? program(gl, stone())) : null, s: before?.s ?? linked(gl, program(gl, town.facts.vista.stone ? quick : shaders.vista)), vao: gl.createVertexArray(), count: tri.length, buffers: [gl.createBuffer(), gl.createBuffer()] });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 16, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.UNSIGNED_BYTE, true, 16, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  ready() {
    const { gl, made } = this, more = made && gl.getExtension('KHR_parallel_shader_compile');
    if (made && (!more || gl.getProgramParameter(made, more.COMPLETION_STATUS_KHR))) Object.assign(this, { s: linked(gl, made), made: null });
  }

  casts() {
    const { gl } = this;
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
  }

  draw(all, eye, counted) {
    this.ready();
    const { gl, s, lo, hi } = this, far = Math.hypot(...[0, 2].map((k) => Math.max(Math.abs(lo[k] - eye[k]), Math.abs(hi[k] - eye[k])))), nearer = Math.min(1, Reach / far);
    const drawn = [0, 1, 2].map((k) => [eye[k] + (lo[k] - eye[k]) * nearer, eye[k] + (hi[k] - eye[k]) * nearer]);
    if (!within(all.seen, drawn.map((d) => d[0]), drawn.map((d) => d[1]))) return;
    gl.useProgram(s.p);
    told(gl, s, { ...all, nearer, middle: this.middle });
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }
}

export class Fall {
  constructor(gl, town) {
    const { lip, foot, wide } = town.facts.fall, at = [], rows = 28, way = [foot[0] - lip[0], foot[2] - lip[2]], l = Math.hypot(...way) || 1, side = [-way[1] / l, way[0] / l];
    const P = (i, e) => {
      const u = i / rows, down = 0.12 * Math.min(1, u * 3) + 0.88 * u, w = wide * (0.32 + 0.45 * u) * e;
      return [lip[0] + way[0] * down + side[0] * w, lip[1] + (foot[1] - lip[1]) * u * u * 0.35 + (foot[1] - lip[1]) * u * 0.65, lip[2] + way[1] * down + side[1] * w, e, u];
    };
    for (let i = 0; i < rows; i++) for (const [a, e] of [[i, -1], [i + 1, -1], [i + 1, 1], [i, -1], [i + 1, 1], [i, 1]]) at.push(...P(a, e));
    Object.assign(this, { gl, s: linked(gl, program(gl, shaders.fall)), vao: gl.createVertexArray(), count: at.length / 5, buffers: [gl.createBuffer()], tall: lip[1] - foot[1] });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 20, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 2, gl.FLOAT, false, 20, 12);
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    const { gl, s } = this;
    gl.useProgram(s.p);
    told(gl, s, { ...all, tall: this.tall });
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.count);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += this.count / 3;
  }
}

export class Surf {
  constructor(gl, town) {
    const at = [];
    for (const { line, wide } of town.facts.surf) {
      const rows = [];
      for (let i = 0, run = 0; i < line.length / 2; i++) {
        const p = [line[i * 2], line[i * 2 + 1]], q = [line[Math.min(line.length - 2, i * 2 + 2)], line[Math.min(line.length - 1, i * 2 + 3)]], o = [line[Math.max(0, i * 2 - 2)], line[Math.max(1, i * 2 - 1)]], l = Math.hypot(q[0] - o[0], q[1] - o[1]) || 1;
        if (i) run += Math.hypot(p[0] - o[0], p[1] - o[1]);
        rows.push({ p, side: [(q[1] - o[1]) / l, -(q[0] - o[0]) / l], run, ends: Math.min(1, Math.min(i, line.length / 2 - 1 - i) / 2) });
      }
      const put = (r, e) => at.push(r.p[0] + r.side[0] * wide * 1.6 * e, r.p[1] + r.side[1] * wide * 1.6 * e, e, r.run + r.p[0], r.ends);
      for (let i = 1; i < rows.length; i++) for (const [r, e] of [[rows[i - 1], -1], [rows[i], -1], [rows[i], 1], [rows[i - 1], -1], [rows[i], 1], [rows[i - 1], 1]]) put(r, e);
    }
    Object.assign(this, { gl, s: linked(gl, program(gl, shaders.surf)), vao: gl.createVertexArray(), count: at.length / 5, buffers: [gl.createBuffer()] });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 20, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 1, gl.FLOAT, false, 20, 16);
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    const { gl, s } = this;
    gl.useProgram(s.p);
    told(gl, s, all);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.count);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += this.count / 3;
  }
}
