// Draws the diving bell's page in WebGL2 by hand: the air above with its sun and its swell, the water below with its light going blue and dim by depth, two lamps, and the water's skin seen from over and from under. Everything solid is one program; the sky, the sea's skin, the bell's own water and the bubbles have one each.
import { eyeMatrix, linked, program, times, told } from './gl.js';
import * as made from './shapes.js';

const Light = `
uniform vec3 eye; uniform float now, swell, told, lift; uniform vec4 lampA, lampB; uniform vec3 colA, colB; uniform float bellIn;
const vec3 Sun = normalize(vec3(-.45, .72, -.35));
const vec3 Drinks = vec3(.17, .052, .04);
float h3(vec3 p){ p = fract(p * .3183099 + .1); p *= 17.; return fract(p.x * p.y * p.z * (p.x + p.y + p.z)); }
float vn(vec3 x){ vec3 i = floor(x), f = fract(x); f = f*f*(3.-2.*f); return mix(mix(mix(h3(i),h3(i+vec3(1,0,0)),f.x),mix(h3(i+vec3(0,1,0)),h3(i+vec3(1,1,0)),f.x),f.y),mix(mix(h3(i+vec3(0,0,1)),h3(i+vec3(1,0,1)),f.x),mix(h3(i+vec3(0,1,1)),h3(i+vec3(1,1,1)),f.x),f.y),f.z); }
vec3 day(float depth){ return exp(-Drinks * max(depth, 0.) * 1.05) * mix(1., .72, told); }
vec3 water(vec3 way, float depth){ float up = .5 + .5 * way.y; vec3 deep = vec3(.01, .06, .115), lit = vec3(.07, .33, .44); return mix(deep, lit, up * up) * (.12 + 1.15 * exp(-max(depth, 0.) * .052)) * mix(1., .75, told); }
vec3 sky(vec3 w){ float u = max(w.y, 0.); vec3 c = mix(vec3(.78, .82, .8), vec3(.22, .42, .62), pow(u, .45)); float cl = vn(vec3(w.xz / (u + .12) * 1.6 + now * .006, 1.)) * .6 + vn(vec3(w.xz / (u + .12) * 4.1, 4.)) * .4; c = mix(c, mix(vec3(.93,.91,.87), vec3(.36,.4,.45), told), smoothstep(.52, .8, cl + told * .25) * smoothstep(0., .15, u) * .8); float band = smoothstep(.2, .0, u) * told; c = mix(c, vec3(.2, .25, .3), band * .85); float s = max(dot(w, Sun), 0.); return c + vec3(1., .85, .6) * (pow(s, 900.) * 6. * (1. - told) + pow(s, 14.) * .22 * (1. - .7 * told)); }
vec3 through(vec3 c, vec3 p){
  vec3 w = p - eye; float far = length(w); w /= far;
  if (eye.y < lift && bellIn < .5) { float d = far; if (p.y > lift) d *= clamp((lift - eye.y) / max(p.y - eye.y, .001), 0., 1.); return mix(water(w, -eye.y), c, exp(-(Drinks * .62 + .028) * d)); }
  if (p.y < lift) { float d = eye.y > lift ? far * clamp((lift - p.y) / max(eye.y - p.y, .001), 0., 1.) : max(far - 1., 0.); return mix(water(w, -p.y * .5), c, exp(-(Drinks * .62 + .028) * d)); }
  return mix(sky(vec3(w.x, .02, w.z)), c, exp(-far * .0035));
}
vec3 toned(vec3 c){ c = max(c, 0.) * 1.25; c = c * (2.4 * c + .1) / (c * (2.2 * c + .6) + .12); return pow(clamp(c, 0., 1.), vec3(.4545)); }
`;
const Solid = {
  vert: `layout(location=0) in vec3 at; layout(location=1) in vec3 way; layout(location=2) in vec3 tint; layout(location=3) in float of; uniform mat4 seen, model; uniform vec3 paint; out vec3 p, n, c, own; flat out float m; void main(){ vec4 q = model * vec4(at, 1.); p = q.xyz; own = at; n = mat3(model) * way; c = tint * paint; m = of; gl_Position = seen * q; }`,
  frag: `${Light} in vec3 p, n, c, own; flat in float m; uniform float bright, wet; out vec4 o;
void main(){
  vec3 N = normalize(n), V = normalize(eye - p); if (dot(N, V) < 0.) N = -N; vec3 a = c; float shine = .08, gl = 24.;
  if (m == 6.) { o = vec4(toned(through(c * bright, p)), 1.); return; }
  if (m == 1.) { float g = vn(own * vec3(9., 34., 34.)) * .5 + vn(own * vec3(2.5, 60., 60.)) * .5; a *= .72 + .5 * g; }
  if (m == 2. || m == 8. || m == 9.) { float g = vn(p * 2.3), f = vn(p * 9.), e = vn(p * 27.); a *= .5 + .55 * f + .35 * e; if (m == 2.) { a = mix(a, vec3(.5, .2, .28), smoothstep(.62, .8, g) * .5); a = mix(a, vec3(.5, .42, .2), smoothstep(.7, .85, f) * .5); a *= .45 + .75 * smoothstep(.2, .55, vn(p * 1.1 + 4.)); } vec3 b = vec3(vn(p * 9. + vec3(.3,0,0)) - f, vn(p * 9. + vec3(0,.3,0)) - f, vn(p * 9. + vec3(0,0,.3)) - f); N = normalize(N - b * 1.1); shine = .02; }
  if (m == 10.) { float t = atan(own.z, own.x) * 3.18309886 , e = abs(fract(t) - .5) * 2.; float g = vn(vec3(t * 9., own.y * 3., 1.)) * .55 + vn(vec3(t * 26., own.y * 7., 5.)) * .45; a *= (.62 + .7 * g) * (1. - .75 * smoothstep(.93, .985, e)) * mix(.55, 1., smoothstep(0., .9, own.y)); }
  if (m == 3.) { a *= .8 + .4 * vn(own * 14.); shine = .5; gl = 40.; }
  if (m == 4.) a *= .85 + .25 * vn(own * 40.);
  if (m == 7.) a *= .65 + .6 * step(.5, fract((own.y + own.x + own.z) * 16.));
  float depth = lift - p.y; vec3 lit; vec3 r = reflect(-V, N);
  if (depth < 0.) { float up = .5 + .5 * N.y; lit = mix(vec3(.17,.16,.15), vec3(.3,.37,.45), up) * .8 + vec3(1.02, .84, .6) * max(dot(N, Sun), 0.) * mix(1., .35, told); a += shine * pow(max(dot(r, Sun), 0.), gl); }
  else { vec3 d = day(depth); float wave = vn(vec3(p.xz * 1.9 + p.y * .4, now * .7)), net = pow(1. - abs(wave * 2. - 1.), 7.) * exp(-depth * .13) * 1.6; lit = d * (vec3(.36, .44, .46) * (.42 + .58 * N.y * .5 + .29) + vec3(.8, .9, .86) * max(dot(N, normalize(vec3(-.2, .9, .4))), 0.) * (.75 + net)) * 1.25; }
  for (int k = 0; k < 2; k++) { vec4 L = k == 0 ? lampA : lampB; vec3 w = L.xyz - p; float q = dot(w, w), l = sqrt(q); vec3 e = (k == 0 ? colA : colB) * L.w / (.12 + q) * (.35 + .65 * max(dot(N, w / l), 0.)) * exp(-Drinks * l * .8); lit += e; a += shine * .25 * e * pow(max(dot(r, w / l), 0.), gl); }
  o = vec4(toned(through(a * lit, p)), 1.);
}`,
};
const Sky = { vert: `layout(location=0) in vec2 at; uniform mat4 back; out vec3 w; void main(){ gl_Position = vec4(at, .99999, 1.); w = (back * vec4(at, 0., 1.)).xyz; }`, frag: `${Light} in vec3 w; out vec4 o; void main(){ vec3 v = normalize(w); if (eye.y < lift) { o = vec4(toned(water(v, -eye.y)), 1.); return; } o = vec4(toned(sky(v)), 1.); }` };
const Waves = `float wave(vec2 q){ return .055 * sin(q.x * 1.3 + now * 1.6) + .045 * sin(q.y * 1.9 - now * 1.9 + q.x * .6) + .03 * sin(q.x * 3.1 - q.y * 2.3 + now * 2.7) + swell * .55 * sin(q.x * .19 + q.y * .27 - now * .82) + swell * .2 * sin(q.x * .41 - now * 1.31); }`;
const Skin = {
  vert: `layout(location=0) in vec2 at; uniform mat4 seen; uniform vec3 eye; uniform float now, swell, lift; out vec3 p; ${Waves} void main(){ vec2 g = at * at * at * 260. * sign(at) * sign(at) + eye.xz; p = vec3(g.x, wave(g) + lift * .4, g.y); gl_Position = seen * vec4(p, 1.); }`,
  frag: `${Light} in vec3 p; uniform vec3 hole; out vec4 o; ${Waves}
void main(){
  if (length(p.xz - hole.xy) < hole.z) discard;
  float bow = max(0., abs(p.x) - 5.) / 7.; if (bow < 1. && abs(p.z - 9.) < 2.55 * (1. - bow * bow)) discard;
  float e = .08; vec2 q = p.xz; float far = length(eye - p), soft = 1. / (1. + far * .05); vec3 N = normalize(vec3(-(wave(q + vec2(e, 0)) - wave(q)) / e - (vn(vec3(q * 3., now)) - .5) * .5 * soft, 1., -(wave(q + vec2(0, e)) - wave(q)) / e - (vn(vec3(q * 3. + 9., now)) - .5) * .5 * soft)), V = normalize(eye - p);
  if (eye.y > p.y) { float f = .03 + .97 * pow(1. - max(dot(N, V), 0.), 5.); vec3 r = reflect(-V, N); r.y = abs(r.y); vec3 c = sky(normalize(r)); float shoal = smoothstep(1.5, -1., p.z); vec3 b = mix(vec3(.02, .13, .17), vec3(.12, .38, .36), shoal); float foam = smoothstep(.72, .9, vn(vec3(q * .5, now * .2)) * .6 + vn(vec3(q * 3., now * .5)) * .4 + swell * .25); vec3 z = mix(b, c, f) + vec3(1.,.9,.7) * pow(max(dot(normalize(r), Sun), 0.), 220.) * 2. * (1. - told); z = mix(z, vec3(.8), foam * .5); o = vec4(toned(mix(z, sky(vec3(-V.x, .02, -V.z)), 1. - exp(-far * .004))), mix(clamp(.4 + f + foam + far * .02, 0., 1.), 1., told)); }
  else { float c = max(dot(-N, V) , 0.); vec3 w = refract(-V, -N, 1.333); vec3 z = w == vec3(0.) ? water(vec3(V.x, -abs(V.y), V.z), 6.) * 1.3 : sky(normalize(w + vec3(0, .001, 0))) * vec3(.75, .95, .95) * 1.15; o = vec4(toned(through(z, p)), 1.); }
}`,
};
const Pool = { vert: `layout(location=0) in vec2 at; uniform mat4 seen; uniform vec3 mid; uniform float wide; out vec3 p; void main(){ p = mid + vec3(at.x, 0., at.y) * wide; gl_Position = seen * vec4(p, 1.); }`, frag: `${Light} in vec3 p; uniform vec3 mid; uniform float wide; out vec4 o; void main(){ vec2 q = p.xz - mid.xz; if (length(q) > wide) discard; vec3 N = normalize(vec3((vn(vec3(q * 7., now * 1.1)) - .5) * .5, 1., (vn(vec3(q * 7. + 5., now * 1.1)) - .5) * .5)), V = normalize(eye - p); float f = .04 + .9 * pow(1. - abs(dot(N, V)), 4.); vec3 w = lampA.xyz - p; vec3 r = reflect(-V, N); vec3 g = colA * lampA.w * (pow(max(dot(r, normalize(w)), 0.), 60.) * 1.4 + .02 / (.2 + dot(w, w))); vec3 b = water(vec3(0, -.6, 0), -p.y); o = vec4(toned(b * .5 + g + vec3(.04, .035, .025) * f), .2 + .55 * f); }` };
const Dots = { vert: `layout(location=0) in vec4 at; uniform mat4 seen; uniform vec3 eye; uniform float tall; out float d; out vec3 p; void main(){ p = at.xyz; d = length(p - eye); gl_Position = seen * vec4(p, 1.); gl_PointSize = clamp(at.w * tall / max(d, .1), 1., 90.); }`, frag: `${Light} in vec3 p; in float d; out vec4 o; void main(){ vec2 q = gl_PointCoord * 2. - 1.; float r = dot(q, q); if (r > 1.) discard; vec3 c = day(-p.y) * vec3(.65, .85, .85) + colA * lampA.w * .25 / (.2 + dot(lampA.xyz - p, lampA.xyz - p)); float rim = smoothstep(.25, 1., r); o = vec4(toned(through(c * (.35 + .9 * rim + step(length(q - vec2(-.35, -.4)), .22)), p)), .18 + .6 * rim); }` };

export const Still = (x = 0, y = 0, z = 0, s = 1) => new Float32Array([s, 0, 0, 0, 0, s, 0, 0, 0, 0, s, 0, x, y, z, 1]);
export const turnY = (a) => new Float32Array([Math.cos(a), 0, -Math.sin(a), 0, 0, 1, 0, 0, Math.sin(a), 0, Math.cos(a), 0, 0, 0, 0, 1]);
export const turnX = (a) => new Float32Array([1, 0, 0, 0, 0, Math.cos(a), Math.sin(a), 0, 0, -Math.sin(a), Math.cos(a), 0, 0, 0, 0, 1]);
export const put = (m, p) => [0, 1, 2].map((k) => m[k] * p[0] + m[4 + k] * p[1] + m[8 + k] * p[2] + m[12 + k]);
export const many = (...all) => all.reduce(times);
export function along(a, b, r) {
  const w = b.map((x, k) => x - a[k]), l = Math.hypot(...w) || 0.001, f = w.map((x) => x / l), o = Math.abs(f[1]) > 0.95 ? [1, 0, 0] : [0, 1, 0], cr = (p, q) => [p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0]], n = cr(f, o), k = Math.hypot(...n), u = n.map((x) => x / k), v = cr(u, f);
  return new Float32Array([u[0] * r, u[1] * r, u[2] * r, 0, ...w, 0, v[0] * r, v[1] * r, v[2] * r, 0, ...a, 1]);
}

export class Drawn {
  constructor(canvas) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' }));
    if (!gl) throw new Error('no WebGL2');
    this.canvas = canvas;
    const all = { solid: Solid, sky: Sky, skin: Skin, pool: Pool, dots: Dots }, p = Object.fromEntries(Object.entries(all).map(([k, v]) => [k, program(gl, v)]));
    this.by = Object.fromEntries(Object.entries(p).map(([k, v]) => [k, linked(gl, v)]));
    this.shapes = {};
    for (const k of ['reef', 'ship', 'bell', 'capstan', 'airBarrel', 'lamp', 'flame', 'glow', 'unit', 'sphere', 'kettle', 'chest', 'figure', 'fish', 'coil', 'glass']) this.shapes[k] = this.kept(made[k]());
    const flat = (data) => {
      const a = gl.createVertexArray(), b = gl.createBuffer();
      gl.bindVertexArray(a);
      gl.bindBuffer(gl.ARRAY_BUFFER, b);
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(data), gl.STATIC_DRAW);
      gl.enableVertexAttribArray(0);
      gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
      return { a, n: data.length / 2 };
    };
    this.full = flat([-1, -1, 3, -1, -1, 3]);
    this.square = flat([-1, -1, 1, -1, 1, 1, -1, -1, 1, 1, -1, 1]);
    const g = [], N = 130;
    for (let i = 0; i < N; i++) for (let j = 0; j < N; j++) for (const [a, b] of [[0, 0], [1, 0], [1, 1], [0, 0], [1, 1], [0, 1]]) g.push(((i + a) / N) * 2 - 1, ((j + b) / N) * 2 - 1);
    this.sea = flat(g);
    this.dotsAt = gl.createVertexArray();
    this.dotsBuffer = gl.createBuffer();
    gl.bindVertexArray(this.dotsAt);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.dotsBuffer);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    this.queue = [];
  }

  kept({ v, i }) {
    const gl = this.gl, a = gl.createVertexArray();
    gl.bindVertexArray(a);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, v, gl.STATIC_DRAW);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, i, gl.STATIC_DRAW);
    [[3, 0], [3, 12], [3, 24], [1, 36]].forEach(([n, at], k) => (gl.enableVertexAttribArray(k), gl.vertexAttribPointer(k, n, gl.FLOAT, false, 40, at)));
    return { a, n: i.length };
  }

  add(shape, model, paint = [1, 1, 1], bright = 1) {
    this.queue.push([shape, model, paint, bright]);
  }

  bar(a, b, r, paint) {
    this.add('unit', along(a, b, r), paint);
  }

  frame({ eye, way, fov, near = 0.04, light, pool, bubbles, roll, hole }) {
    const gl = this.gl, share = Math.min(devicePixelRatio || 1, 1.75), w = Math.round(this.canvas.clientWidth * share), h = Math.round(this.canvas.clientHeight * share);
    if (this.canvas.width !== w || this.canvas.height !== h) Object.assign(this.canvas, { width: w, height: h });
    const m = eyeMatrix(eye, way, fov, w / h, near, 400, [Math.sin(roll ?? 0), 1, 0]), shared = { ...light, eye, seen: m.seen, back: m.back };
    this.seen = m.seen;
    gl.viewport(0, 0, w, h);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    const use = (k, more = {}) => (gl.useProgram(this.by[k].p), told(gl, this.by[k], { ...shared, ...more }));
    use('solid');
    for (const [shape, model, paint, bright] of this.queue) {
      const s = this.shapes[shape];
      told(gl, this.by.solid, { model, paint, bright });
      gl.bindVertexArray(s.a);
      gl.drawElements(gl.TRIANGLES, s.n, gl.UNSIGNED_INT, 0);
    }
    this.queue.length = 0;
    gl.depthFunc(gl.LEQUAL);
    use('sky');
    gl.bindVertexArray(this.full.a);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    if (!pool?.sealed) {
      use('skin', { hole });
      gl.bindVertexArray(this.sea.a);
      gl.drawArrays(gl.TRIANGLES, 0, this.sea.n);
    }
    gl.depthMask(false);
    if (pool) {
      use('pool', { mid: pool.mid, wide: pool.wide });
      gl.bindVertexArray(this.square.a);
      gl.drawArrays(gl.TRIANGLES, 0, 6);
    }
    if (bubbles.length) {
      use('dots', { tall: h });
      gl.bindVertexArray(this.dotsAt);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.dotsBuffer);
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(bubbles), gl.DYNAMIC_DRAW);
      gl.drawArrays(gl.POINTS, 0, bubbles.length / 4);
    }
    gl.depthMask(true);
    gl.depthFunc(gl.LESS);
  }
}
