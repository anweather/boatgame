// The first dawn: the mountain fifty-three kilometres off at its true size (its ground is the game's own, CloudPeakGround, told by Peak/), sunk behind the sea's edge by the world's own curve, lit by the first sun, its foot lost in the air; the tall breadfruit with somebody's picking stage in it; and a scrap of blue cloth on a string in the wash.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { Shape, Thing, add, rough, scatter, unit } from './shapes.js';

export const Round = 2e6, Off = 53500, Bearing = 206, SeenAt = 1000;
export const hiddenAt = (away, eye) => Math.max(0, away - Math.sqrt(2 * Round * Math.max(0.1, eye))) ** 2 / (2 * Round);
export const overLine = (high, eye, away = Off) => (Math.atan2(high - hiddenAt(away, eye), away) * 180) / Math.PI;

const vert = `
uniform mat4 seen;
uniform vec3 eye;
uniform vec4 lies;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
out vec3 way, n;
out float high_;
void main() {
  vec2 off = lies.xy + place.xz;
  float away = length(off), hidden = max(0.0, away - sqrt(2.0 * ${Round.toFixed(1)} * max(0.1, eye.y)));
  hidden = hidden * hidden / (2.0 * ${Round.toFixed(1)});
  way = vec3(off.x, place.y - hidden, off.y) / away;
  n = facing;
  high_ = place.y;
  gl_Position = seen * vec4(eye + way * ${SeenAt.toFixed(1)}, 1.0);
  gl_Position.z = gl_Position.w * 0.999995;
}`;
const frag = `${shared.air}
in vec3 way, n;
in float high_;
uniform float shown;
uniform vec3 firstSun, ownSky;
out vec4 colour;
void main() {
  vec3 w = normalize(way), sky = skyOf(w), m = normalize(n);
  float lit_ = clamp(dot(m, normalize(vec3(sunWay.x, max(sunWay.y, 0.05), sunWay.z))), 0.0, 1.0);
  vec3 rock = mix(vec3(0.30, 0.27, 0.24), vec3(0.42, 0.39, 0.36), smoothstep(1700.0, 2500.0, high_)), c = rock * (firstSun * (0.12 + lit_) * 3.4 + ownSky);
  float stands = shown * smoothstep(900.0, 1850.0, high_);
  colour = toned(mix(sky, c, stands * 0.7)) + (hash(gl_FragCoord.xy) - 0.5) / 255.0;
}`;

export class FarPeak {
  constructor(gl, { step, wide, heights }) {
    const high = Int16Array.from(atob(heights).match(/[\s\S]{2}/g), (c) => c.charCodeAt(0) | (c.charCodeAt(1) << 8)), at = (i, j) => high[Math.min(wide - 1, Math.max(0, j)) * wide + Math.min(wide - 1, Math.max(0, i))], data = new Float32Array(wide * wide * 6), tri = [], half = ((wide - 1) * step) / 2;
    for (let j = 0; j < wide; j++) for (let i = 0; i < wide; i++) {
      data.set([i * step - half, at(i, j), j * step - half, ...unit([at(i - 1, j) - at(i + 1, j), 2 * step, at(i, j - 1) - at(i, j + 1)])], (j * wide + i) * 6);
      if (i < wide - 1 && j < wide - 1 && Math.max(at(i, j), at(i + 1, j), at(i, j + 1), at(i + 1, j + 1)) > 500) tri.push(j * wide + i, (j + 1) * wide + i, j * wide + i + 1, j * wide + i + 1, (j + 1) * wide + i, (j + 1) * wide + i + 1);
    }
    const a = (Bearing * Math.PI) / 180;
    Object.assign(this, { gl, s: linked(gl, program(gl, { vert, frag })), vao: gl.createVertexArray(), count: tri.length, shown: 1, lies: [Math.sin(a) * Off, Math.cos(a) * Off, 0, 0], top: high.reduce((n, v) => Math.max(n, v), 0) });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const i of [0, 1]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 3, gl.FLOAT, false, 24, i * 12);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    if (this.shown <= 0.002) return;
    const { gl, s } = this;
    gl.useProgram(s.p);
    told(gl, s, { ...all, lies: this.lies, shown: this.shown, firstSun: [1.0, 0.5, 0.33], ownSky: all.skyMean.map((v) => v * 0.8) });
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.count / 3;
  }
}

const Bark = [0.17, 0.125, 0.085], Leaves = [[0.055, 0.12, 0.022], [0.075, 0.15, 0.03], [0.04, 0.09, 0.02], [0.12, 0.17, 0.035]], Wood = [0.3, 0.2, 0.11], Cord = [0.4, 0.31, 0.18];

export function breadfruit([x, y, z], { high = 26, stage = 14, toward = 0, small = false } = {}) {
  const r = scatter(77), wood = new Shape(), leaves = new Shape(), solid = new Shape(), lean = (h) => [x + 0.35 * Math.sin(h * 0.13) + 0.12 * Math.sin(h * 0.5), y + h, z + 0.3 * Math.sin(h * 0.1 + 1) - 0.25], trunk = Array.from({ length: 16 }, (_, i) => lean((i / 15) * high * 0.86 - 0.3)), round = (u, a) => (0.46 * (1 - 0.72 * u) + 0.34 * Math.exp(-u * 26) * (1 + 0.4 * Math.sin(a * 5))) * (1 + 0.05 * Math.sin(a * 3 + u * 9));
  wood.tube(trunk, round, (u, a) => Bark.map((c) => c * (0.8 + 0.35 * Math.abs(Math.sin(a * 2.5 + u * 40)))), 12);
  solid.tube(trunk.slice(0, 11), 0.42, Bark, 7);
  const tuft = (at, way, many, open) => {
    for (let i = 0; i < many; i++) {
      const a = r() * 6.283, out = unit([way[0] * 0.5 + Math.cos(a), 0.45 - r() * 0.75, way[2] * 0.5 + Math.sin(a)]), long = 0.36 + 0.3 * r();
      leaves.leaf(add(at, [r() - 0.5, r() - 0.5, r() - 0.5], 0.7), out, [0, 1, 0], long, long * 0.62, Leaves[Math.floor(r() * 4)].map((c) => c * (0.8 + 0.5 * r())), open);
    }
  };
  for (let k = 0; k < 27; k++) {
    const u = 0.36 + 0.64 * (k / 26), h = u * high * 0.86, a = k * 2.399 + 0.5, far = (4.6 * Math.sin(Math.PI * Math.min(1, (u - 0.24) * 1.12)) + 1.3) * (0.85 + 0.3 * r()), from = lean(h), way = [Math.cos(a), 0.34 + 0.4 * u, Math.sin(a)];
    if (h > stage - 2.4 && h < stage + 3.6 && Math.cos(a + toward - Math.PI / 2) > -0.1) continue;
    if (h > stage - 4 && h < stage + 2.6 && Math.cos(a - toward) > 0.3) continue;
    const limb = Array.from({ length: 7 }, (_, i) => add(add(from, way, (i / 6) * far), [0, 1, 0], 0.5 * (i / 6) ** 2 * far * 0.3));
    wood.tube(limb, (v) => 0.13 * (1 - 0.75 * v) * (1.25 - 0.5 * u), Bark, 6);
    for (let i = 2; i < 7; i++) tuft(limb[i], way, small ? 11 : 30, 0.5 + 0.5 * (i / 6));
    for (let q = 0; q < 3; q++) {
      const b = a + (r() - 0.5) * 2, twig = Array.from({ length: 4 }, (_, i) => add(limb[3 + q], [Math.cos(b), 0.35, Math.sin(b)], i * 0.5));
      wood.tube(twig, (v) => 0.035 * (1.2 - v), Bark, 4);
      tuft(twig[3], [Math.cos(b), 0, Math.sin(b)], small ? 9 : 26, 0.95);
    }
  }
  for (let k = 0; k < 9; k++) {
    const at = add(lean(high * (0.66 + 0.03 * k)), [Math.cos(k * 1.9), -0.15, Math.sin(k * 1.9)], 1.9);
    leaves.turned(add(at, [0, -0.17, 0]), [[0.01, 0], [0.09, 0.03], [0.125, 0.12], [0.1, 0.22], [0.02, 0.27]], [0.2, 0.26, 0.05], 8);
  }
  const s = Math.sin(toward), c = Math.cos(toward), mid = lean(stage), on = (a, b, up = 0) => [mid[0] + c * a - s * b, y + stage + up, mid[2] + s * a + c * b], log = (a, b, thick, colour = Wood) => wood.tube([a, a.map((v, k) => (v + b[k]) / 2), b], thick, colour, 6);
  for (let i = 0; i < 11; i++) log(on(0.32 + i * 0.17, -1.05 - 0.1 * r(), -0.06), on(0.32 + i * 0.17, 1.05 + 0.1 * r(), -0.06), 0.068, Wood.map((v) => v * (0.75 + 0.4 * r())));
  for (const b of [-0.75, 0.75]) {
    log(on(-0.5, b, -0.18), on(2.3, b, -0.18), 0.07);
    log(on(0.1, b * 0.35, -2.0), on(1.9, b, -0.22), 0.06);
  }
  for (const [a, b] of [[2.2, -1], [2.2, 1]]) log(on(a, b, -0.2), on(a, b, 0.95), 0.045);
  log(on(2.2, -1.1, 0.86), on(2.2, 1.1, 0.86), 0.035, Cord);
  const top = [on(0.24, -1.1, 0.01), on(0.24, 1.1, 0.01), on(2.25, 1.1, 0.01), on(2.25, -1.1, 0.01)].map((p) => solid.point(p, Wood));
  solid.tri.push(top[0], top[1], top[2], top[0], top[2], top[3]);
  for (let h = 0.45, k = 0; h < stage - 0.1; h += 0.36, k++) {
    const o = lean(h), w = round(h / (high * 0.86), 0) + 0.24, q = k % 2 ? 0.34 : -0.34;
    log([o[0] - s * -q * 0.2, o[1], o[2] + c * q * 0.2], [o[0] - c * w * 0.55 - s * q, o[1] + 0.05, o[2] - s * w * 0.55 + c * q], 0.03);
  }
  const foot = lean(0.1), head = lean(stage - 0.1), out = (p, far, up) => [p[0] - c * far, up, p[2] - s * far];
  return { wood, leaves, solid, mid, on, ladder: { foot: out(foot, 0.72, y), head: out(head, 0.55, y + stage - 0.2), stand: out(foot, 1.0, y), top: on(0.72, 0.55, 0) } };
}

export function scrap() {
  const cloth = new Shape(), blue = [0.008, 0.028, 0.21];
  cloth.sheet(14, 5, (i, j) => {
    const u = j / 14, v = i / 5 - 0.5, torn = i === 0 || i === 5 ? 0.02 * rough(j * 1.7, i, 3) : 0;
    return { p: [v * (0.2 - 0.05 * u) + torn + 0.09 * Math.sin(u * 5), 0.012 + 0.022 * Math.sin(u * 11 + v * 5) + 0.012 * Math.sin(v * 13), u * 0.56 + (j === 14 ? 0.05 * rough(i * 2.3, 5, 1) : 0)], colour: blue.map((c) => c * (0.75 + 0.6 * Math.abs(Math.sin(u * 11 + v * 6)))) };
  });
  const cord = new Shape();
  cord.tube(Array.from({ length: 22 }, (_, i) => [0.16 * Math.sin(i * 0.52) - 0.01 * i, 0.014, -i * 0.052 + 0.07 * Math.sin(i * 0.9)]), 0.006, [0.5, 0.44, 0.33], 5);
  return { cloth, cord };
}

export const thingsOf = (gl, tree) => ({ wood: new Thing(gl, tree.wood), leaves: new Thing(gl, tree.leaves, 'TWOSIDED') });
