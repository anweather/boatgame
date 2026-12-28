// The blue water the people of the reef are looked at in: the light that reaches them (sun from above, broken by the waves, blue with distance), the pale sand under them, the reef's dark shapes behind, shafts, and motes that drift. A stand-in until a place of theirs brings its own (316, 318): only `light` is asked of a place.
import { linked, program, told } from './gl.js';
import { noise } from './skin.js';

export const light = `
uniform vec3 eyeAt, sunWay;
uniform float waterClock, deepness, warmth;
uniform vec3 fireAt;
vec3 waterAt(vec3 way) {
  float up = way.y;
  vec3 low = mix(vec3(0.010, 0.075, 0.125), vec3(0.003, 0.016, 0.048), deepness), mid = mix(vec3(0.010, 0.110, 0.195), vec3(0.008, 0.055, 0.130), deepness), high = mix(vec3(0.20, 0.58, 0.68), vec3(0.05, 0.22, 0.36), deepness);
  vec3 c = mix(low, mid, smoothstep(-0.55, 0.12, up));
  c = mix(c, high, pow(smoothstep(0.0, 1.0, up), 1.5));
  return c + vec3(0.55, 0.75, 0.62) * (1.0 - 0.8 * deepness) * pow(max(dot(way, sunWay), 0.0), 14.0) * 0.5;
}
float caustic(vec3 p) {
  vec2 q = p.xz + sunWay.xz / max(sunWay.y, 0.2) * -p.y;
  float a = 0.0, t = waterClock * 0.55;
  vec2 s = q * 1.9;
  for (int i = 0; i < 3; i++) {
    s += vec2(sin(s.y * 1.3 + t + float(i) * 2.1), cos(s.x * 1.2 - t * 0.9 + float(i)));
    a += 1.0 / (0.35 + 7.0 * abs(sin(s.x * 0.9 + t * 0.3) * cos(s.y * 0.85)));
  }
  return clamp(a / 3.0, 0.0, 2.2);
}
vec3 far(vec3 c, vec3 at) {
  vec3 to = at - eyeAt;
  float d = length(to);
  vec3 keeps = exp(-d * mix(vec3(0.062, 0.026, 0.022), vec3(0.11, 0.055, 0.040), deepness));
  return c * keeps + waterAt(to / max(d, 1e-3)) * (1.0 - keeps);
}
vec3 film(vec3 c) {
  c = c * 1.18;
  c = (c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14);
  return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2));
}
vec4 seenAs(vec3 own, vec3 at, vec3 n, float shine, float sheen) {
  vec3 v = normalize(eyeAt - at), sun = mix(vec3(1.55, 1.75, 1.45), vec3(0.10, 0.26, 0.34), deepness);
  float d = dot(n, sunWay), wrap = clamp((d + 0.35) / 1.35, 0.0, 1.0), rim = pow(1.0 - clamp(dot(n, v), 0.0, 1.0), 3.0);
  vec3 sky = mix(vec3(0.13, 0.25, 0.28), vec3(0.42, 0.64, 0.66), n.y * 0.5 + 0.5) * mix(1.0, 0.42, deepness);
  vec3 lit = sky + sun * wrap * (0.50 + 0.55 * caustic(at) * (1.0 - 0.7 * deepness));
  lit += vec3(0.30, 0.28, 0.20) * clamp(-n.y, 0.0, 1.0) * (1.0 - deepness);
  vec3 toEye = eyeAt + vec3(0.0, 0.5, 0.0) - at;
  lit += vec3(0.24, 0.27, 0.27) * clamp(dot(n, normalize(toEye)), 0.0, 1.0);
  if (warmth > 0.0) {
    vec3 f = fireAt - at;
    float r = dot(f, f);
    lit += vec3(2.4, 1.05, 0.34) * warmth * clamp(dot(n, normalize(f)) * 0.7 + 0.3, 0.0, 1.0) / (0.25 + r);
  }
  vec3 h = normalize(sunWay + v);
  vec3 c = own * lit + own * shine * 2.6;
  c += sheen * 0.10 * sun * pow(max(dot(n, h), 0.0), sheen > 2.0 ? 90.0 : 26.0) * (sheen > 2.0 ? 4.0 : 1.0);
  c += rim * (0.25 + 0.75 * clamp(dot(own, vec3(1.6)), 0.0, 1.0)) * vec3(0.10, 0.26, 0.28) * (0.5 + 0.3 * min(sheen, 1.0)) * mix(1.0, 0.5, deepness);
  return vec4(film(far(c, at)), 1.0);
}`;

const Behind = {
  vert: `uniform vec4 back[4]; uniform vec3 across, upward, ahead; out vec3 way;
void main() { vec2 p = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 4.0 - 1.0; way = ahead + across * p.x + upward * p.y; gl_Position = vec4(p, 0.99999, 1.0); }`,
  frag: `${noise}${light}
uniform float floorAt;
in vec3 way;
out vec4 colour;
float ridge(float a, float s) { vec3 q = vec3(sin(a), cos(a), 0.0) * s; return noise3(q + 20.0 + s) * 0.6 + noise3(q * 2.7 + 40.0) * 0.28 + noise3(q * 7.0 + 60.0) * 0.12; }
void main() {
  vec3 w = normalize(way), c = waterAt(w);
  float a = atan(w.x, w.z);
  for (int i = 2; i >= 0; i--) {
    float f = float(i), h = (ridge(a + f * 3.0, 3.0 + f * 1.4) - 0.34) * (0.50 - 0.10 * f) - 0.05;
    float on = smoothstep(h + 0.006 + 0.01 * f, h - 0.006 - 0.01 * f, w.y);
    vec3 own = mix(vec3(0.020, 0.085, 0.110), waterAt(vec3(w.x, 0.05, w.z)), 0.45 + 0.18 * f) * (0.8 + 0.4 * noise3(vec3(sin(a) * 30.0, w.y * 40.0, cos(a) * 30.0 + f + 40.0)));
    c = mix(c, own, on * 0.85);
  }
  if (w.y < -0.01) {
    float t = (floorAt - eyeAt.y) / w.y;
    vec3 p = eyeAt + w * t;
    if (t > 0.0 && t < 60.0) {
      float ripple = sin(p.x * 9.0 + 2.5 * noise3(p * 1.4) * 3.0 + p.z * 2.0), stones = noise3(p * vec3(1.1, 1.0, 1.1));
      vec3 n = normalize(vec3(0.12 * cos(p.x * 9.0 + p.z * 2.0), 1.0, 0.05 * ripple));
      vec3 own = mix(vec3(0.62, 0.56, 0.42), vec3(0.36, 0.34, 0.27), smoothstep(0.35, 0.75, stones)) * (0.86 + 0.10 * ripple + 0.16 * noise3(p * 24.0));
      vec4 s = seenAs(own * 0.42, p, n, 0.0, 0.0);
      colour = mix(vec4(film(c), 1.0), s, exp(-t * 0.085));
      return;
    }
  }
  float shaft = 0.0;
  for (int i = 0; i < 5; i++) {
    vec3 p = eyeAt + w * (2.0 + float(i) * 2.4);
    vec2 q = p.xz - sunWay.xz / sunWay.y * p.y;
    shaft += smoothstep(0.55, 0.9, noise3(vec3(q * 0.9, waterClock * 0.09))) * 0.2;
  }
  c += vec3(0.16, 0.26, 0.24) * shaft * (0.35 + 0.65 * smoothstep(-0.2, 0.6, w.y)) * (1.0 - 0.8 * deepness);
  colour = vec4(film(c), 1.0);
}`,
};

const Mote = {
  vert: `uniform mat4 seen; uniform vec3 eyeAt; uniform float waterClock, dots; layout(location=0) in vec4 one; out float is;
void main() { vec3 p = one.xyz + vec3(sin(waterClock * 0.21 + one.w * 9.0) * 0.35 + waterClock * 0.02, sin(waterClock * 0.17 + one.w * 5.0) * 0.25, cos(waterClock * 0.19 + one.w * 7.0) * 0.3);
  p = eyeAt + mod(p - eyeAt + 4.0, 8.0) - 4.0; gl_Position = seen * vec4(p, 1.0); float d = max(gl_Position.w, 0.3); gl_PointSize = clamp((2.0 + 3.0 * one.w) * dots / d, 1.0, 9.0); is = smoothstep(0.4, 1.4, d) * smoothstep(4.0, 2.5, d); }`,
  frag: `in float is; uniform float deepness; out vec4 colour; void main() { float d = length(gl_PointCoord - 0.5) * 2.0; colour = vec4(vec3(0.75, 0.95, 0.9) * mix(1.0, 0.5, deepness), 1.0) * is * 0.16 * smoothstep(1.0, 0.2, d); }`,
};

export class Water {
  constructor(gl) {
    this.gl = gl;
    this.behind = linked(gl, program(gl, Behind));
    this.mote = linked(gl, program(gl, Mote));
    this.none = gl.createVertexArray();
    this.vao = gl.createVertexArray();
    const b = gl.createBuffer(), all = new Float32Array(260 * 4).map((_, i) => ((Math.sin(i * 12.9898) * 43758.5453) % 1 + 1) % 1 * (i % 4 === 3 ? 1 : 8));
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, all, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 16, 0);
    gl.bindVertexArray(null);
  }

  lay(m, aspect, all) {
    const gl = this.gl;
    gl.useProgram(this.behind.p);
    gl.depthMask(false);
    gl.disable(gl.DEPTH_TEST);
    told(gl, this.behind, { ...all, eyeAt: all.eye, across: m.r.map((v) => (v * aspect) / m.t), upward: m.u.map((v) => v / m.t), ahead: m.f });
    gl.bindVertexArray(this.none);
    gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
  }

  motes(all) {
    const gl = this.gl;
    gl.useProgram(this.mote.p);
    told(gl, this.mote, { ...all, eyeAt: all.eye });
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    gl.bindVertexArray(this.vao);
    gl.drawArrays(gl.POINTS, 0, 260);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
  }
}
