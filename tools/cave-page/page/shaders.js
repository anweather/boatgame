// What the test ground is painted by: rock and shapes under three or four small fires, the first with a true shadow; a torch's flame; water; a dark that comes down.
const Fires = 4;
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp samplerCubeShadow;
`;
const Noise = `
float hash(vec3 p) { p = fract(p * vec3(.1031, .1103, .0973)); p += dot(p, p.yxz + 33.33); return fract((p.x + p.y) * p.z); }
vec4 grain(vec3 x) {
  vec3 i = floor(x), w = x - i, u = w * w * w * (w * (w * 6. - 15.) + 10.), du = 30. * w * w * (w * (w - 2.) + 1.);
  float a = hash(i), b = hash(i + vec3(1, 0, 0)), c = hash(i + vec3(0, 1, 0)), d = hash(i + vec3(1, 1, 0)), e = hash(i + vec3(0, 0, 1)), f = hash(i + vec3(1, 0, 1)), g = hash(i + vec3(0, 1, 1)), h = hash(i + vec3(1, 1, 1));
  float k0 = a, k1 = b - a, k2 = c - a, k3 = e - a, k4 = a - b - c + d, k5 = a - c - e + g, k6 = a - b - e + f, k7 = -a + b + c - d + e - f - g + h;
  return vec4(k0 + k1 * u.x + k2 * u.y + k3 * u.z + k4 * u.x * u.y + k5 * u.y * u.z + k6 * u.z * u.x + k7 * u.x * u.y * u.z,
    du * vec3(k1 + k4 * u.y + k6 * u.z + k7 * u.y * u.z, k2 + k5 * u.z + k4 * u.x + k7 * u.z * u.x, k3 + k6 * u.x + k5 * u.y + k7 * u.x * u.y));
}
`;
const Light = `
uniform vec4 fires[${Fires}];
uniform vec4 glows[${Fires}];
uniform samplerCubeShadow shade;
uniform vec2 depth;
uniform vec3 eye;
uniform float close, dim;
uniform vec2 size;
float shadow(vec3 p, vec3 n) {
  vec3 d = p + n * (.018 + .03 * length(p - fires[0].xyz) * (1.2 - clamp(dot(n, normalize(fires[0].xyz - p)), 0., 1.))) - fires[0].xyz;
  float m = max(max(abs(d.x), abs(d.y)), abs(d.z)), z = (depth.y + depth.x) / (depth.y - depth.x) - 2. * depth.y * depth.x / ((depth.y - depth.x) * m);
  float ref = z * .5 + .5 - .0006, s = 0., wide = .012 * length(d);
  vec3 a = normalize(abs(d.y) > .9 * length(d) ? cross(d, vec3(1, 0, 0)) : cross(d, vec3(0, 1, 0))) * wide, b = normalize(cross(d, a)) * wide;
  float t = hash(vec3(gl_FragCoord.xy, 7.)) * 6.283;
  for (int i = 0; i < 5; i++) { float q = t + float(i) * 2.4, r = sqrt((float(i) + .5) / 5.); s += texture(shade, vec4(d + (a * cos(q) + b * sin(q)) * r, ref)); }
  return s / 5.;
}
vec3 tone(vec3 c) {
  vec2 q = gl_FragCoord.xy / size * 2. - 1.;
  c *= 1. - (.18 + .5 * close) * smoothstep(.35 - .15 * close, 1.7 - .35 * close, dot(q, q));
  c *= dim;
  c = c * (2.51 * c + .03) / (c * (2.43 * c + .59) + .14);
  return pow(clamp(c, 0., 1.), vec3(1. / 2.2)) + (hash(vec3(gl_FragCoord.xy, close)) - .5) / 255.;
}
vec3 lit(vec3 p, vec3 n, vec3 flat_, vec3 look, float gloss, float open, float wrap) {
  vec3 sum = look * vec3(.0075, .0082, .0095) * open, v = normalize(eye - p);
  for (int i = 0; i < ${Fires}; i++) {
    vec4 f = fires[i];
    if (f.w <= 0.) continue;
    vec3 d = f.xyz - p;
    float far = length(d), q = far / (f.w * 1.9);
    if (q >= 1.) continue;
    vec3 l = d / far;
    float falls = 1.3 * pow(1. - q * q * q * q, 2.) / (.55 * far * far + .6 * far + .55), faces = clamp((dot(n, l) + wrap) / (1. + wrap), 0., 1.);
    faces *= smoothstep(-.12 - wrap, .22, dot(flat_, l));
    if (i == 0 && faces > 0.) faces *= shadow(p, flat_);
    vec3 h = normalize(l + v);
    float shine = gloss * pow(max(dot(n, h), 0.), mix(12., 130., gloss)) * mix(.25, 2.6, gloss);
    sum += glows[i].rgb * falls * (look * (faces + .05 * open) + shine * step(.001, faces) * faces) * mix(open, 1., .35);
  }
  return sum;
}
`;
export const Solid = {
  v: `${Head}
layout(location = 0) in vec3 at;
layout(location = 1) in vec3 normal;
layout(location = 2) in vec3 shade_;
uniform mat4 view, place;
uniform float unit;
uniform vec3 from;
out vec3 p, n, own, s;
void main() {
  own = at * unit + from;
  p = (place * vec4(own, 1)).xyz;
  n = mat3(place) * normal;
  s = shade_;
  gl_Position = view * vec4(p, 1);
}`,
  f: `${Head}${Noise}${Light}
in vec3 p, n, own, s;
uniform int kind;
uniform vec3 look;
out vec4 color;
vec3 roughed(vec3 n, vec3 q, float by) { vec4 g = grain(q); return normalize(n - by * (g.yzw - n * dot(g.yzw, n))); }
void main() {
  vec3 f = normalize(n), m = f, c = look;
  float open = s.x, gloss = .06, wrap = 0.;
  if (kind == 0) {
    const mat3 R = mat3(.36, .48, -.8, -.8, .6, 0., .48, .64, .6);
    float away = length(eye - p), near = smoothstep(8., 1.2, away), close_ = smoothstep(2.4, .4, away);
    vec3 a = R * p, b = R * a;
    vec4 big = grain(p * vec3(.55, 1.5, .55)), mid = grain(a * 2.4 + big.x * 1.5), small = grain(b * 7.3), fine = grain(a * 29.), grit = grain(b * 97.);
    vec3 bent = b * 3.6 + (mid.yzw * .22 + small.x * .55), cell = floor(bent), chip = vec3(hash(cell), hash(cell + 17.), hash(cell + 31.)) - .5;
    vec3 bent2 = a * 11. + small.yzw * .12, cell2 = floor(bent2), chip2 = vec3(hash(cell2 + 5.), hash(cell2 + 23.), hash(cell2 + 41.)) - .5;
    float seam = smoothstep(.028, .004, abs(grain(p * vec3(.9, 1.7, .9) + mid.yzw * .13).x - .5)) * smoothstep(.55, .75, big.x) * near, bed = grain(vec3(p.x * .22, p.y * 2.6 + big.x * 1.5, p.z * .22)).x;
    float smooth_ = 1. - .75 * s.y;
    vec3 push = .16 * mid.yzw + .1 * small.yzw * near + .11 * fine.yzw * near + .12 * grit.yzw * close_ - (chip * .3 + chip2 * .3 * near) * smooth_;
    m = normalize(f - (push - f * dot(push, f)));
    c = mix(vec3(.17, .17, .17), vec3(.33, .31, .275), smoothstep(.25, .8, bed));
    c = mix(c, vec3(.25, .155, .10), .5 * smoothstep(.58, .82, big.x) * smoothstep(.35, .7, mid.x));
    c *= .74 + .3 * mid.x + .1 * chip2.y * near + .34 * (fine.x - .5) * near + .5 * (grit.x - .5) * close_;
    c *= 1. - .55 * seam * smooth_;
    float flat_ = smoothstep(.55, .9, f.y);
    c = mix(c, vec3(.25, .21, .165) * (.6 + .8 * grit.x), .6 * flat_);
    c = mix(c, vec3(.60, .53, .43) * (.85 + .25 * small.x), .8 * s.y);
    float wet = clamp(s.z + .25 * smoothstep(.62, .85, big.x) * (1. - flat_), 0., 1.);
    c *= mix(1., .5, wet);
    gloss = mix(.05, .62, wet) * (.6 + .6 * small.x) + .2 * s.y + .1 * step(.93, hash(cell2 + 9.)) * near;
    m = normalize(mix(m, f, .45 * wet));
    open *= .55 + .45 * smoothstep(.15, .5, mid.x);
  } else if (kind == 1) {
    vec4 g = grain(own * 260.), b = grain(own * 38.);
    m = normalize(f - .1 * (g.yzw - f * dot(g.yzw, f)));
    c *= .86 + .2 * b.x;
    c = mix(c, vec3(.32, .2, .13), .3 * smoothstep(.55, .8, grain(own * 60. + 9.).x));
    c = mix(c, s.z > .8 ? vec3(.02, .015, .01) : s.z > .45 ? vec3(.62, .58, .52) : vec3(.42, .17, .13), step(.2, s.z));
    gloss = s.z > .45 ? .8 : .22; wrap = .28;
  } else if (kind == 2) {
    vec4 w = grain(own * vec3(310., 90., 310.)); m = normalize(f - .16 * (w.yzw - f * dot(w.yzw, f)));
    c *= (.7 + .45 * grain(own * 21.).x) * (.82 + .36 * w.x); gloss = .02; wrap = .12;
  } else if (kind == 3) {
    vec4 g = grain(own * vec3(130., 9., 130.));
    m = normalize(f - .22 * (g.yzw * vec3(1, .1, 1) - f * dot(g.yzw * vec3(1, .1, 1), f))); c *= .55 + .8 * g.x; gloss = .1;
  } else if (kind == 4) {
    vec4 g = grain(own * vec3(420., 45., 420.));
    m = normalize(f - .45 * (g.yzw - f * dot(g.yzw, f)) * vec3(1, .2, 1)); c *= .5 + .9 * g.x; gloss = .28;
  } else if (kind == 5) {
    vec4 g = grain(own * 170.); float crack = 1. - abs(grain(own * 150.).x * 2. - 1.), up = smoothstep(.33, .42, own.y);
    vec3 char_ = vec3(.045, .032, .025) * (.5 + g.x) * (.4 + .6 * max(m.y, 0.)) * 2.;
    color = vec4(tone(char_ + look.x * vec3(2.6, .62, .08) * smoothstep(.9, 1., crack) * smoothstep(.35, .7, grain(own * 60.).x) * mix(.25, 1., up) + look.x * vec3(1.1, .3, .05) * up * up * .5), 1); return;
  } else {
    float twist = sin(own.y * 210. + atan(own.x, own.z) * 3.);
    c *= .62 + .38 * twist; gloss = .04; wrap = .1; m = normalize(f + vec3(0, .3 * twist, 0));
  }
  color = vec4(tone(lit(p, m, f, c, gloss, open, wrap)), 1);
}`,
};
export const Dark = {
  v: `${Head}
layout(location = 0) in vec3 at;
uniform mat4 view, place;
uniform float unit;
uniform vec3 from;
void main() { gl_Position = view * place * vec4(at * unit + from, 1); }`,
  f: `${Head}
void main() {}`,
};
export const Rope = {
  v: `${Head}
layout(location = 0) in vec3 at;
layout(location = 1) in vec3 normal;
layout(location = 2) in vec3 shade_;
uniform mat4 view, place;
uniform float unit;
uniform vec3 from;
out vec3 p, n, own, s;
void main() { p = at; n = normal; own = shade_; s = vec3(1, 0, 0); gl_Position = view * vec4(p, 1); }`,
  f: Solid.f,
};
export const Flame = {
  v: `${Head}
uniform mat4 view;
uniform vec3 at, up, side;
uniform float tall;
out vec2 q;
void main() {
  q = vec2(gl_VertexID & 1, gl_VertexID >> 1) * 2. - 1.;
  gl_Position = view * vec4(at + side * q.x * tall * .62 + up * (q.y * .5 + .36) * tall, 1);
}`,
  f: `${Head}${Noise}
in vec2 q;
uniform float clock, bright, seed;
out vec4 color;
void main() {
  float y = q.y * .5 + .5, t = clock * 2.1 + seed * 9.;
  float sway = (grain(vec3(y * 2.2 - t * 1.6, seed, t * .4)).x - .5) * .55 * y, x = q.x * 1.3 + sway;
  float lick = grain(vec3(x * 3.4, y * 2.6 - t * 1.9, t * .6)).x * .62 + grain(vec3(x * 8., y * 5.5 - t * 3.4, t)).x * .38;
  float wide = .5 * pow(max(1. - y, 0.), .55) * smoothstep(-.02, .2, y), body = smoothstep(wide, wide * .12, abs(x)) * smoothstep(y * 1.05 - .12, y * .82 + .22, lick + .34 * (1. - y));
  float core = body * smoothstep(.62, .05, y + abs(x) * 1.1);
  vec3 c = mix(vec3(1.5, .30, .03), vec3(2.6, 1.5, .52), core) * body;
  float halo = exp(-dot(vec2(q.x * 1.1, q.y + .25), vec2(q.x * 1.1, q.y + .25)) * 3.4);
  c += vec3(.30, .105, .024) * max(halo - .035, 0.);
  color = vec4(c * bright, 0);
}`,
};
export const Water = {
  v: `${Head}
uniform mat4 view;
uniform vec4 box;
uniform float level;
out vec3 p;
void main() { p = vec3(mix(box.x, box.z, float(gl_VertexID & 1)), level, mix(box.y, box.w, float(gl_VertexID >> 1))); gl_Position = view * vec4(p, 1); }`,
  f: `${Head}${Noise}${Light}
in vec3 p;
uniform float clock;
uniform vec4 rings[4];
out vec4 color;
void main() {
  vec3 g = grain(vec3(p.xz * 3., clock * .5)).yzw * .07 + grain(vec3(p.xz * 9. + 4., clock * .9)).yzw * .045, n = vec3(-g.x, 1, -g.y);
  for (int i = 0; i < 4; i++) { vec2 d = p.xz - rings[i].xy; float r = length(d), a = rings[i].z; if (a < 2.5) n.xz -= normalize(d + 1e-4) * .22 * sin((r - a * .7) * 26.) * exp(-abs(r - a * .7) * 7.) * exp(-a * 1.4) * rings[i].w; }
  n = normalize(n);
  vec3 v = normalize(eye - p), sum = vec3(0);
  float fres = .02 + .98 * pow(1. - max(dot(n, v), 0.), 5.);
  for (int i = 0; i < ${Fires}; i++) {
    if (fires[i].w <= 0.) continue;
    vec3 d = fires[i].xyz - p; float far = length(d), q = clamp(1. - pow(far / (fires[i].w * 1.6), 4.), 0., 1.); vec3 l = d / far, h = normalize(l + v);
    sum += glows[i].rgb * q * q / (far * far + .1) * (vec3(.006, .010, .009) + (.6 * pow(max(dot(n, h), 0.), 260.) * 26. + fres * .09));
  }
  color = vec4(tone(sum + fres * vec3(.004, .003, .002)), mix(.86, .97, fres));
}`,
};
