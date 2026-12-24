// The looks of the way in: wet limestone lit by torches, by the last of the day and by the city's lamps, its marks of soot and hands; what lies in it; water; flames; and the picture's last step, for eyes that get used to the dark.
const light = `
uniform vec3 eye, dayTint, glowTint, fogTint;
uniform vec4 torches[4];
uniform vec4 fog;
uniform float exposure, touch, clock;
uniform highp samplerCubeShadow shadow;
uniform vec3 shadowAt;
uniform float shadowed;
const vec3 Fire = vec3(1.0, 0.59, 0.27);
float grainOf(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float shade(vec3 p, vec3 n) {
  if (shadowed < 0.5) return 1.0;
  vec3 way = p + n * 0.055 - shadowAt;
  vec3 a = abs(way);
  float most = max(a.x, max(a.y, a.z)), near = 0.05, far = 16.0;
  if (most > far) return 0.0;
  float deep = ((far + near) / (far - near) - 2.0 * far * near / (far - near) / (most * 0.985 - 0.012)) * 0.5 + 0.5, sum = 0.0, wide = 0.006 * most + 0.004;
  float turn = grainOf(gl_FragCoord.xy) * 6.28;
  vec3 side = normalize(cross(way, abs(way.y) < 0.9 * most ? vec3(0, 1, 0) : vec3(1, 0, 0))), up = normalize(cross(side, way));
  for (int k = 0; k < 4; k++) {
    float t = turn + float(k) * 1.5708;
    sum += texture(shadow, vec4(way + (side * cos(t) + up * sin(t)) * wide * (0.6 + 0.5 * float(k % 2)), deep));
  }
  return sum * 0.25;
}
vec3 torchlight(vec3 p, vec3 n, vec3 look, vec3 own, float open, float rough, float shine) {
  vec3 sum = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float strong = torches[i].w;
    if (strong <= 0.0) continue;
    vec3 to = torches[i].xyz - p;
    float d2 = dot(to, to), d = sqrt(d2);
    if (d > 17.0) continue;
    to /= d;
    float falls = strong * exp(-d / 6.2) / (d2 + 1.1), lit = max(dot(n, to), 0.0), s = i == 0 ? shade(p, n) : 1.0;
    vec3 half_ = normalize(to - look);
    float gloss = shine * pow(max(dot(n, half_), 0.0), rough) * (rough + 8.0) / 42.0;
    sum += Fire * falls * s * (own * lit + gloss * smoothstep(0.0, 0.2, lit) * (0.04 + 0.5 * pow(1.0 - max(dot(-look, n), 0.0), 4.0)));
    sum += Fire * vec3(1.0, 0.86, 0.72) * own * strong * 0.05 * open * open * exp(-d / 3.6) / (0.8 + d2 * 0.32);
  }
  return sum;
}
vec3 fogged(vec3 c, float d) { return mix(fogTint, c, exp(-d * fog.x)); }
vec3 seenBy(vec3 c) {
  c *= exposure;
  c = c * (1.0 + c * 0.12) / (1.0 + c);
  c = pow(max(c, 0.0), vec3(1.0 / 2.2));
  return c + (grainOf(gl_FragCoord.xy + fract(clock) * 61.0) - 0.5) * 0.014;
}`;

export const rock = {
  vert: `
uniform mat4 seen;
uniform vec3 lo;
uniform float grain, back;
layout(location=0) in uvec3 corner;
layout(location=1) in vec4 facing;
layout(location=2) in vec4 looks;
out vec3 at, normal;
out vec4 look;
out float open;
void main() {
  at = lo - back + vec3(corner) * grain;
  normal = facing.xyz;
  open = facing.w < 0.0 ? 2.0 + facing.w : facing.w;
  look = looks;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform vec4 soot[10];
uniform vec4 handsAt;
uniform float under;
in vec3 at, normal;
in vec4 look;
in float open;
out vec4 colour;
float hand(vec2 p, float turn) {
  float c = cos(turn), s = sin(turn);
  p = mat2(c, s, -s, c) * p;
  float d = length(p * vec2(1.0, 0.86)) - 0.042;
  for (int k = 0; k < 5; k++) {
    float a = k == 0 ? -1.05 : (float(k) - 2.5) * 0.24, long_ = k == 0 ? 0.075 : 0.112 - 0.008 * abs(float(k) - 2.4);
    vec2 way = vec2(sin(a), cos(a)), from = way * 0.03;
    float t = clamp(dot(p - from, way), 0.0, long_ - 0.03);
    d = min(d, length(p - from - way * t) - 0.0095);
  }
  return d;
}
void main() {
  if (under > -90.0 && at.y < under) discard;
  vec3 toEye = at - eye;
  float far = length(toEye);
  vec3 way = toEye / far, n = normalize(normal);
  vec4 big = texture(noises, at * 0.045), mid = texture(noises, at * vec3(0.17, 0.23, 0.17)), small = texture(noises, at * 0.62), fine = texture(noises, at * 2.3);
  float close = exp(-far * 0.13), white = smoothstep(0.25, 0.75, look.x + (mid.a - 0.5) * 0.7), wet = clamp(look.y + (mid.a - 0.5) * 0.5, 0.0, 1.0), flat_ = smoothstep(0.55, 0.85, n.y);
  vec4 grit = texture(noises, at * 7.1), dust = texture(noises, at * 19.0);
  vec3 bent = (small.rgb - 0.5) * (1.05 - 0.75 * white) + (fine.rgb - 0.5) * 0.55 * close * (1.0 - 0.7 * white) + ((grit.rgb - 0.5) * 0.6 + (dust.rgb - 0.5) * 0.5 * close) * close * close * (1.0 - 0.7 * white) + (mid.rgb - 0.5) * 0.7;
  float ripples = sin(at.y * 34.0 + mid.a * 9.0 + small.a * 4.0);
  bent.y += white * (1.0 - flat_) * ripples * 0.2 * close;
  n = normalize(n + bent - n * dot(bent, n));
  float bed = smoothstep(0.34, 0.5, abs(fract(at.y * 0.62 + big.a * 1.7 + mid.a * 0.2) - 0.5));
  vec3 own = mix(vec3(0.1, 0.095, 0.092), vec3(0.27, 0.245, 0.215), smoothstep(0.15, 0.95, mid.a * 0.65 + big.a * 0.75 - 0.2));
  own *= mix(1.0, 0.55, bed * (1.0 - white)) * (0.6 + 0.8 * small.a) * (0.72 + 0.56 * fine.a) * (0.8 + 0.4 * grit.a) * (1.0 + (dust.a - 0.5) * 0.7 * close * close);
  own = mix(own, vec3(0.19, 0.125, 0.08) * (0.65 + 0.7 * small.a), flat_ * (1.0 - white) * 0.75 * smoothstep(0.35, 0.65, big.a + small.a * 0.25));
  own = mix(own, vec3(0.56, 0.51, 0.42) * (0.72 + 0.4 * mid.a), white);
  if (at.x < 24.0) own = mix(own, vec3(0.07, 0.085, 0.05), smoothstep(1.2, 0.2, at.y) * (1.0 - flat_) * 0.8);
  own *= mix(1.0, 0.55, wet * (1.0 - 0.5 * white));
  for (int k = 0; k < 10; k++) {
    if (soot[k].w <= 0.0) continue;
    vec3 off = at - soot[k].xyz;
    off.y = off.y > 0.0 ? off.y * 0.42 : off.y * 1.4;
    own *= 1.0 - 0.93 * smoothstep(0.24, 0.05, length(off) + (small.a - 0.5) * 0.13);
  }
  if (handsAt.w > 0.0 && distance(at, handsAt.xyz) < 2.4) {
    vec2 p = vec2(at.z, at.y) - handsAt.zy;
    vec2 cell = floor(p / vec2(0.42, 0.36)), place = (cell + 0.5) * vec2(0.42, 0.36);
    float luck = grainOf(cell + 3.0), size = 0.72 + 0.4 * grainOf(cell + 9.0);
    vec2 q = p - place - (vec2(grainOf(cell + 5.0), luck) - 0.5) * 0.12;
    if (luck > 0.3 && length(place * vec2(0.62, 1.0)) < 0.95) {
      float d = hand(q / size * vec2(grainOf(cell + 1.0) > 0.5 ? 1.0 : -1.0, 1.0), (luck - 0.6) * 1.4) * size, puff = smoothstep(0.12, 0.0, d + (fine.a - 0.5) * 0.06);
      own = mix(own, luck > 0.62 ? vec3(0.34, 0.07, 0.035) : vec3(0.05, 0.04, 0.035), puff * smoothstep(-0.004, 0.004, d) * 0.92);
    }
  }
  float day = look.z * look.z, glow = look.w * look.w;
  vec3 c = torchlight(at, n, way, own, open, mix(18.0, 90.0, wet), wet * (0.75 + 0.5 * grit.a));
  float faces = 0.75 + 0.5 * dot(n, normalize(normal));
  c += own * faces * (dayTint * day * 3.0 + glowTint * glow * 3.2) * (0.35 + 0.65 * open);
  c += wet * 0.06 * pow(1.0 - max(dot(-way, n), 0.0), 3.0) * (dayTint * day + glowTint * glow) * 2.0;
  c += own * touch * exp(-far * 1.5) * vec3(0.5, 0.62, 0.8) * open;
  colour = vec4(seenBy(fogged(c, far)), 1.0);
}` };

export const deep = {
  vert: `
uniform mat4 seen;
uniform vec3 lo;
uniform float grain, back;
layout(location=0) in uvec3 corner;
void main() { gl_Position = seen * vec4(lo - back + vec3(corner) * grain, 1.0); }`,
  frag: `void main() {}` };

export const thing = {
  vert: `
uniform mat4 seen;
uniform vec3 at0;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
out vec3 at, normal;
out vec4 own;
void main() {
  at = place + at0;
  normal = facing;
  own = tint;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
${light}
uniform vec4 lit;
uniform float under, held;
in vec3 at, normal;
in vec4 own;
out vec4 colour;
void main() {
  if (under > -90.0 && at.y < under) discard;
  vec3 toEye = at - eye;
  float far = length(toEye);
  vec3 n = normalize(normal), way = toEye / far;
  if (dot(n, way) > 0.0) n = -n;
  vec3 paint = own.rgb * (0.86 + 0.28 * grainOf(floor(at.xy * 90.0) + floor(at.z * 70.0)));
  vec3 c = torchlight(at, n, way, paint, 0.8, 24.0, own.a) * mix(1.0, 0.34, held);
  c += paint * (dayTint * lit.x + glowTint * lit.y) * (0.6 + 0.4 * n.y);
  c += paint * touch * exp(-far * 1.5) * vec3(0.5, 0.62, 0.8);
  colour = vec4(seenBy(fogged(c, far)), 1.0);
}` };

export const person = (vert) => ({
  vert,
  frag: `
${light}
uniform vec4 lit;
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 toEye = at - eye;
  float far = length(toEye);
  vec3 c = torchlight(at, normalize(normal), toEye / far, own, 0.8, 12.0, 0.1) + own * (dayTint * lit.x + glowTint * lit.y) * 0.8 + own * touch * exp(-far) * 0.6;
  colour = vec4(seenBy(fogged(c, far)), 1.0);
}` });

export const water = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec4 place;
out vec3 at;
out float runs;
void main() {
  at = place.xyz;
  runs = place.w;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform sampler2D mirror;
uniform vec4 lit;
uniform vec2 screen;
uniform float mirrored, still;
in vec3 at;
in float runs;
out vec4 colour;
void main() {
  vec3 toEye = at - eye;
  float far = length(toEye);
  vec3 way = toEye / far;
  float t = clock * (runs > 0.5 ? 0.42 : 0.05);
  vec4 a = texture(noises, vec3(at.x * 0.55 - t, at.z * 0.55, clock * 0.035)), b = texture(noises, vec3(at.x * 1.7 - t * 2.0, at.z * 1.7 + 0.3, clock * 0.07));
  float rough = runs > 0.5 ? 0.6 : 0.045 * (1.0 - still);
  vec3 n = normalize(vec3((a.r - 0.5) * rough + (b.r - 0.5) * rough * 0.8, 1.0, (a.b - 0.5) * rough + (b.b - 0.5) * rough * 0.8));
  bool below = eye.y < at.y;
  float fresnel = 0.02 + 0.98 * pow(1.0 - abs(dot(way, n)), 5.0);
  vec3 c = vec3(0.0);
  if (mirrored > 0.5 && !below) {
    vec2 uv = gl_FragCoord.xy / screen + n.xz * 0.35;
    vec3 m = pow(max(texture(mirror, uv).rgb, 0.0), vec3(2.2));
    c += m / max(1.0 - m * 0.9, 0.1) / exposure * mix(fresnel, 1.0, 0.1 + 0.32 * still);
  } else c += (dayTint * lit.x + glowTint * lit.y) * 0.25 * fresnel;
  for (int i = 0; i < 4; i++) {
    if (torches[i].w <= 0.0) continue;
    vec3 to = torches[i].xyz - at;
    float d2 = dot(to, to);
    to /= sqrt(d2);
    c += Fire * torches[i].w * pow(max(dot(n, normalize(to - way)), 0.0), runs > 0.5 ? 90.0 : 900.0) * (runs > 0.5 ? 2.6 : 1.6) / (d2 + 0.4);
  }
  if (below) c += (dayTint * lit.x) * 0.5 * (0.6 + 0.8 * a.a);
  colour = vec4(seenBy(fogged(c, far)), below ? 0.55 : clamp(fresnel + (runs > 0.5 ? 0.1 + 0.16 * a.a : 0.46), 0.0, 1.0));
}` };

export const flame = {
  vert: `
uniform mat4 seen;
uniform vec3 foot, right, lean;
uniform vec2 size;
out vec2 uv;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1);
  vec3 p = foot + right * (uv.x - 0.5) * size.x + vec3(0, 1, 0) * (uv.y - 0.12) * size.y + lean * uv.y * uv.y * size.y;
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: `
precision highp sampler3D;
uniform sampler3D noises;
uniform float clock, strong, halo, salt;
in vec2 uv;
out vec4 colour;
void main() {
  if (halo > 0.5) {
    float d = length((uv - vec2(0.5, 0.42)) * 2.0);
    colour = vec4(vec3(1.0, 0.5, 0.18) * strong * 0.2 * pow(max(1.0 - d, 0.0), 2.6), 0.0);
    return;
  }
  vec2 p = vec2((uv.x - 0.5) * 2.0, uv.y);
  float a = texture(noises, vec3(p.x * 0.24, p.y * 0.34 - clock * 0.62, clock * 0.16 + salt)).a - 0.5, b = texture(noises, vec3(p.x * 0.6, p.y * 0.8 - clock * 1.25, salt)).a - 0.5;
  p.x += (a * 1.5 + b * 0.7) * p.y;
  float wide = 0.62 * pow(max(p.y, 0.0), 0.38) * pow(max(1.0 - p.y * (1.05 + a * 0.7), 0.0), 0.85), in_ = 1.0 - abs(p.x) / max(wide, 0.001), body = smoothstep(0.0, 0.5, in_), core = smoothstep(0.35, 1.0, in_) * smoothstep(0.95, 0.1, p.y);
  vec3 c = mix(vec3(0.95, 0.24, 0.03), vec3(1.0, 0.68, 0.2), body) * body * (1.1 - p.y * 0.6) + vec3(1.0, 0.85, 0.5) * core * 0.9;
  c = mix(c, vec3(0.1, 0.16, 0.5) * body, smoothstep(0.12, 0.0, p.y) * 0.7);
  colour = vec4(c * min(strong * 0.5, 1.0), body * 0.5);
}` };

export const outside = {
  vert: `
out vec2 uv;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1) * 2.0 - 1.0;
  gl_Position = vec4(uv, 0.99999, 1.0);
}`,
  frag: `
${light}
uniform mat4 back;
uniform float inHall;
in vec2 uv;
out vec4 colour;
void main() {
  vec3 way = normalize((back * vec4(uv, 1.0, 1.0)).xyz - eye * 0.0), c = vec3(0.0);
  if (inHall < 0.5) {
    float up = way.y;
    c = up > 0.0 ? mix(vec3(0.95, 0.97, 0.95), vec3(0.42, 0.58, 0.72), pow(clamp(up, 0.0, 1.0), 0.6)) * 2.2 : mix(vec3(0.6, 0.72, 0.74), vec3(0.09, 0.2, 0.23), clamp(-up * 5.0, 0.0, 1.0)) * 1.5;
  }
  colour = vec4(seenBy(fogged(c, 60.0)), 1.0);
}` };

export const hall = {
  vert: `
uniform mat4 seen;
uniform float flip;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
out vec3 at, normal;
out vec4 own;
void main() {
  at = place;
  if (flip > 0.5) at.y = -at.y;
  normal = facing;
  own = tint;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform float flip;
uniform vec4 shaft;
in vec3 at, normal;
in vec4 own;
out vec4 colour;
void main() {
  if (at.x < 352.0 || (flip > 0.5 ? at.y > 0.0 : at.y < -0.05)) discard;
  float n = texture(noises, at * 0.03).a, m = texture(noises, at * 0.22).a, high = abs(at.y);
  vec3 c = own.rgb * own.a * (0.7 + 0.6 * m);
  vec3 stone = own.a > 1.5 ? vec3(0.0) : own.rgb * (0.4 + 0.9 * n) * (0.5 + 0.7 * m);
  float town = exp(-pow(distance(vec2(at.x, at.z), vec2(438.0, 52.0)) / 62.0, 2.0)) * exp(-high / 26.0);
  c += stone * vec3(1.0, 0.6, 0.3) * (0.1 * town * town + 0.0012) * (0.25 + 0.5 * max(dot(normal, normalize(vec3(430.0, 8.0, 52.0) - at)), 0.0) + 0.4 * abs(normal.y));
  if (shaft.w > 0.0) c += stone * vec3(1.0, 0.93, 0.76) * shaft.w * (1.8 * smoothstep(12.0, 7.0, distance(at.xz, shaft.xz)) + 0.05 * exp(-distance(at, shaft.xyz) / 24.0));
  if (flip > 0.5) c *= 0.6;
  colour = vec4(seenBy(c), 1.0);
}` };

export const lamps = {
  vert: `
uniform mat4 seen;
uniform float flip, tall;
uniform vec3 eye;
layout(location=0) in vec4 lamp;
layout(location=1) in float salt;
out vec2 uv;
out float bright;
uniform float clock;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1) * 2.0 - 1.0;
  vec3 p = lamp.xyz;
  if (flip > 0.5) p.y = -p.y;
  vec4 at = seen * vec4(p, 1.0);
  float size = 1.3 + 2.1 * lamp.w;
  vec2 stretch = flip > 0.5 ? vec2(0.8, 4.5) : vec2(1.0);
  gl_Position = at + vec4(uv * stretch * vec2(1.0, tall) * size * 1.5, 0.0, 0.0);
  bright = lamp.w * (0.88 + 0.12 * sin(clock * (1.0 + salt * 3.0) + salt * 40.0));
}`,
  frag: `
uniform float flip, exposure;
in vec2 uv;
in float bright;
out vec4 colour;
void main() {
  float d = length(uv), core = smoothstep(0.17, 0.05, d), soft = pow(max(1.0 - d, 0.0), 3.5);
  colour = vec4((vec3(1.0, 0.78, 0.45) * core * 1.1 + vec3(1.0, 0.5, 0.18) * soft * 0.34) * bright * (flip > 0.5 ? 0.35 : 1.0) * min(exposure * 0.5, 1.0), 0.0);
}` };

export const beam = {
  vert: `
uniform mat4 seen;
uniform vec3 top, foot, eye;
out vec2 uv;
out vec3 at;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1);
  vec3 on = mix(foot, top, uv.y), side = normalize(cross(top - foot, eye - (top + foot) * 0.5));
  at = on + side * (uv.x - 0.5) * 21.0;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
uniform sampler3D noises;
uniform float strong, clock, exposure;
in vec2 uv;
in vec3 at;
out vec4 colour;
void main() {
  float x = uv.x * 2.0 - 1.0, body = pow(max(1.0 - x * x, 0.0), 0.8), dust = 0.55 + 0.9 * texture(noises, at * 0.022 + vec3(0.0, clock * 0.003, 0.0)).a;
  colour = vec4(vec3(1.0, 0.94, 0.8) * body * dust * strong * 0.13 * mix(1.0, 0.55, 1.0 - uv.y) * smoothstep(1.0, 0.45, uv.y) * min(exposure * 0.4, 1.0), 0.0);
}` };
