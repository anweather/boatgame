// The looks of the black river: limestone cut by water (beds, hollows the stream left, the line of the last flood, wet black at the water), the game's own running water (the gorge's shader, gorgeshaders.js) handed one lamp and a mirror in place of sun and sky, what lies and floats on it, spray, and an eye that opens to the dark.
import { falls as falling, water as running } from './walk/gorgeshaders.js';

const light = `
uniform vec3 eye, dayTint, skyTint;
uniform vec4 torches[4];
uniform float exposure, touch, clock;
uniform highp samplerCubeShadow shadow;
uniform vec3 shadowAt;
uniform float shadowed;
const vec3 Fire = vec3(1.0, 0.68, 0.37);
float grainOf(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float shade(vec3 p, vec3 n) {
  if (shadowed < 0.5) return 1.0;
  vec3 way = p + n * 0.05 - shadowAt;
  vec3 a = abs(way);
  float most = max(a.x, max(a.y, a.z)), near = 0.05, far = 24.0;
  if (most > far) return 0.0;
  if (most < 0.1) return 1.0;
  float deep = ((far + near) / (far - near) - 2.0 * far * near / (far - near) / (most * 0.985 - 0.012)) * 0.5 + 0.5, sum = 0.0, wide = 0.007 * most + 0.004;
  float turn = grainOf(gl_FragCoord.xy) * 6.28;
  vec3 side = normalize(cross(way, abs(way.y) < 0.9 * most ? vec3(0, 1, 0) : vec3(1, 0, 0))), up = normalize(cross(side, way));
  for (int k = 0; k < 4; k++) {
    float t = turn + float(k) * 1.5708;
    sum += texture(shadow, vec4(way + (side * cos(t) + up * sin(t)) * wide * (0.6 + 0.5 * float(k % 2)), deep));
  }
  return sum * 0.25;
}
vec3 lamplight(vec3 p, vec3 n, vec3 look, vec3 own, float open, float rough, float shine) {
  vec3 sum = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float strong = torches[i].w;
    if (strong <= 0.0) continue;
    vec3 to = torches[i].xyz - p;
    float d2 = dot(to, to), d = sqrt(d2);
    if (d > 26.0) continue;
    to /= d;
    float falls = strong * exp(-d * 0.045) / (d2 + 0.35), lit = max(dot(n, to), 0.0), s = i == 0 ? shade(p, n) : 1.0;
    vec3 half_ = normalize(to - look);
    float gloss = shine * pow(max(dot(n, half_), 0.0), rough) * (rough + 8.0) / 42.0;
    sum += Fire * falls * s * (own * lit + gloss * smoothstep(0.0, 0.2, lit) * (0.04 + 0.5 * pow(1.0 - max(dot(-look, n), 0.0), 4.0)));
    sum += Fire * vec3(1.0, 0.88, 0.76) * own * strong * 0.034 * open * exp(-d / 5.0) / (1.4 + d2 * 0.3);
  }
  return sum;
}
vec3 seenBy(vec3 c) {
  c *= exposure;
  c = c * (1.0 + c * 0.1) / (1.0 + c);
  c = pow(max(c, 0.0), vec3(1.0 / 2.2));
  return c + (grainOf(gl_FragCoord.xy + fract(clock) * 61.0) - 0.5) * 0.013;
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
  look = vec4(looks.x, looks.y * 4.0 - 1.0, looks.z * looks.z, looks.w);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform vec4 soot[10];
uniform vec3 glowTint;
uniform float under;
in vec3 at, normal;
in vec4 look;
in float open;
out vec4 colour;
uniform sampler2D hollows, broken, grit;
float hashed(vec2 p) { return fract(sin(dot(p, vec2(41.3, 289.1))) * 9137.317); }
vec4 laid(sampler2D from, vec2 uv, vec2 x, vec2 y, float size) { return textureGrad(from, uv / size, x / size, y / size); }
void main() {
  if (under > -90.0 && at.y < under) discard;
  vec3 toEye = at - eye;
  float far = length(toEye), foot = max(length(dFdx(at)), length(dFdy(at)));
  vec3 way = toEye / far, plain = normalize(normal), n = plain, p = at;
  float white = look.x, over = look.y, quick = look.w, close = clamp(1.3 - far * 0.09, 0.0, 1.0), near = clamp(1.4 - far * 0.35, 0.0, 1.0);
  vec4 big = texture(noises, p * 0.043), mid = texture(noises, p * vec3(0.19, 0.27, 0.19) + 0.3), small = texture(noises, p * 0.71), fine = texture(noises, p * 2.9);
  white = smoothstep(0.3, 0.72, white + (mid.a - 0.5) * 0.8);
  float bent = p.y + 0.06 * (mid.a - 0.5) + 0.03 * p.x, row = bent / 0.58, id = floor(row), f = row - id, own_ = hashed(vec2(id, 3.0)), steep = 1.0 - abs(plain.y);
  float slit = (smoothstep(0.075 + foot, 0.0, f) + smoothstep(0.03 + foot, 0.0, 1.0 - f)) * smoothstep(0.25, 0.7, steep) * (0.35 + 0.65 * own_) * (1.0 - white) * clamp(1.0 - foot * 9.0, 0.0, 1.0) * smoothstep(0.38, 0.58, mid.a * 0.6 + big.a * 0.4) * (p.x < -58.0 ? 0.6 : 1.0);
  float lower = f < 0.5 ? 1.0 : -1.0;
  float cut = clamp(quick * 1.9, 0.0, 1.0) * smoothstep(3.0, 1.3, over + (mid.a - 0.5)) * (1.0 - white), slowly = clamp(1.0 - cut, 0.0, 1.0) * smoothstep(3.0, 1.0, over) * (1.0 - white) * 0.7, rough = clamp(1.0 - cut - slowly, 0.0, 1.0) * (1.0 - 0.8 * white), nose = clamp(1.3 - far * 0.45, 0.0, 1.0);
  vec3 weigh = abs(plain) * abs(plain) * abs(plain), slope = vec3(0.0), dx = dFdx(p) * 1.2, dy = dFdy(p) * 1.2;
  weigh *= weigh;
  weigh /= weigh.x + weigh.y + weigh.z + 1e-6;
  float cavity = 0.0, paint = 0.0, dust = 0.0, vein = 0.0;
  for (int k = 0; k < 3; k++) {
    float w = weigh[k];
    if (w < 0.06) continue;
    vec3 u = k == 0 ? vec3(0, 0, 1) : vec3(1, 0, 0), v = k == 1 ? vec3(0, 0, 1) : vec3(0, 1, 0);
    vec2 uv = vec2(dot(p, u), dot(p, v)), x = vec2(dot(dx, u), dot(dx, v)), y = vec2(dot(dy, u), dot(dy, v)), lean = vec2(0.0);
    if (cut > 0.03) { vec4 t = laid(hollows, uv, x, y, quick > 0.62 ? 0.95 : 1.6); lean += (t.rg - 0.5) * 2.7 * cut; cavity += t.b * cut * w; paint += t.a * cut * w; }
    if (slowly > 0.03) { vec4 t = laid(hollows, uv, x, y, 3.1); lean += (t.rg - 0.5) * 1.7 * slowly; cavity += t.b * slowly * w; paint += t.a * slowly * w; }
    if (rough > 0.03) { vec4 t = laid(broken, uv, x, y, 1.9); lean += (t.rg - 0.5) * 2.2 * rough; cavity += t.b * rough * w; paint += t.a * rough * w; }
    vec4 t = laid(grit, uv, x, y, 0.36), g = laid(grit, uv.yx + 0.37, x.yx, y.yx, 1.55);
    lean += (t.rg - 0.5) * 1.1 * nose + (g.rg - 0.5) * (0.9 + 0.7 * nose);
    dust += (t.b * 0.55 + g.b * 0.45) * w;
    vein += g.a * w;
    slope += (u * lean.x + v * lean.y) * w;
  }
  vec3 bump = -slope * mix(1.0, 0.35, white) + (mid.rgb - 0.5) * 0.22;
  bump.y += slit * lower * 1.1;
  n = normalize(n + bump - n * dot(bump, n));
  float runs = 0.5 * texture(noises, vec3(p.x * 0.23, p.y * 0.021, p.z * 0.23)).a + 0.3 * texture(noises, vec3(p.x * 0.61, p.y * 0.05 + 0.4, p.z * 0.61)).a + 0.2 * mid.a, tone = 0.72 + 0.34 * own_;
  vec3 own = mix(vec3(0.17, 0.17, 0.172), vec3(0.31, 0.305, 0.295), smoothstep(0.2, 0.85, big.a * 0.6 + mid.a * 0.5)) * tone * (p.x < -58.0 ? 1.5 : 1.0);
  own *= (0.76 + 0.48 * small.a) * (0.72 + 0.56 * paint) * (0.55 + 0.9 * dust) * mix(0.6, 1.12, clamp(cavity + white, 0.0, 1.0));
  own = mix(own, vec3(0.44, 0.43, 0.41), smoothstep(0.64, 0.84, vein) * 0.6 * (1.0 - white));
  if (own_ > 0.9) own = mix(own, vec3(0.075, 0.066, 0.06) * (0.7 + 0.7 * fine.a), 0.7 * smoothstep(0.6, 0.78, small.a * 0.7 + fine.a * 0.3 + 0.2 * smoothstep(0.3, 0.0, abs(f - 0.5))) * (1.0 - white));
  own *= (1.0 - 0.72 * slit);
  own = mix(own, vec3(0.62, 0.59, 0.53) * (0.78 + 0.34 * mid.a) * (0.93 + 0.12 * sin(p.y * 38.0 + mid.a * 9.0) * close), white);
  float edge = over + 0.11 * (small.a - 0.5) + 0.05 * (fine.a - 0.5), flood = 1.12 + 0.14 * (big.a - 0.5);
  float below = smoothstep(flood + 0.03, flood - 0.05, edge) * step(over, 2.95), soaked = smoothstep(0.24, 0.03, edge) * step(over, 2.95);
  own = mix(own, own * vec3(0.6, 0.55, 0.47), 0.75 * below * (1.0 - 0.5 * white));
  own = mix(own, vec3(0.13, 0.1, 0.072) * (0.7 + 0.6 * small.a), below * smoothstep(0.35, 0.75, plain.y) * 0.8);
  own *= 1.0 - 0.45 * smoothstep(0.05, 0.0, abs(edge - flood)) * step(over, 2.95);
  float wet = clamp(max(soaked, smoothstep(0.44, 0.72, runs) * 0.75) + 0.3 * below + 0.16, 0.0, 1.0);
  own *= mix(1.0, 0.36, wet * (1.0 - 0.55 * white));
  own = mix(own, vec3(0.016, 0.017, 0.014), 0.7 * soaked);
  if (p.x < -52.0) own = mix(own, own * vec3(0.62, 0.78, 0.4), smoothstep(1.7, 0.4, edge) * 0.6);
  for (int k = 0; k < 10; k++) {
    if (soot[k].w <= 0.0) continue;
    vec3 off = at - soot[k].xyz;
    off.y = off.y > 0.0 ? off.y * 0.42 : off.y * 1.4;
    own *= 1.0 - 0.93 * smoothstep(0.24, 0.05, length(off) + (small.a - 0.5) * 0.13);
  }
  vec3 c = lamplight(at, n, way, own, open, mix(16.0, 85.0, wet), wet * (0.5 + 0.9 * dust));
  float faces = 0.6 + 0.8 * max(dot(n, plain), 0.0) + 0.9 * dot(n - plain, normalize(vec3(-0.62, 0.62, -0.48)));
  vec3 tint = p.x > 200.0 ? glowTint * 0.5 : p.x < -58.0 ? mix(vec3(0.78, 0.87, 1.0), vec3(1.25, 1.1, 0.88), smoothstep(0.32, 0.62, look.z)) : dayTint;
  if (p.x < -58.0) {
    float grows = smoothstep(0.35, 0.7, plain.y + 0.5 * (small.a - 0.5) + 0.3 * (mid.a - 0.5)) * smoothstep(7.0, 12.0, p.y);
    own = mix(own * vec3(1.08, 1.0, 0.86), vec3(0.1, 0.125, 0.045) * (0.4 + 1.2 * fine.a), grows);
  }
  c += own * max(faces, 0.0) * tint * look.z * 1.9 * (0.3 + 0.7 * open);
  c += wet * 0.05 * pow(1.0 - max(dot(-way, n), 0.0), 3.0) * tint * look.z;
  c += own * touch * exp(-far * 1.3) * vec3(0.5, 0.62, 0.8) * open;
  colour = vec4(seenBy(c), 1.0);
}` };

export const deep = {
  vert: `
uniform mat4 seen;
uniform vec3 lo;
uniform float grain, back;
layout(location=0) in uvec3 corner;
void main() { gl_Position = seen * vec4(lo - back + vec3(corner) * grain, 1.0); }`,
  frag: `void main() {}` };

export const deepThing = {
  vert: `
uniform mat4 seen, body;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * (body * vec4(place, 1.0)); }`,
  frag: `void main() {}` };

export const thing = {
  vert: `
uniform mat4 seen, body;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
out vec3 at, normal, local;
out vec4 own;
void main() {
  local = place;
  at = (body * vec4(place, 1.0)).xyz;
  normal = mat3(body) * facing;
  own = tint;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform vec4 lit;
uniform float under, held, wood, old, cutAt;
in vec3 at, normal, local;
in vec4 own;
out vec4 colour;
void main() {
  if (under > -90.0 && at.y < under) discard;
  if (cutAt > -50.0 && local.z + 0.16 * (texture(noises, vec3(local.x * 1.7, 0.2, 0.4)).a - 0.5) * 2.0 < cutAt) discard;
  vec3 toEye = at - eye;
  float far = length(toEye);
  vec3 n = normalize(normal), way = toEye / far, paint = own.rgb;
  if (dot(n, way) > 0.0) n = -n;
  if (held > 0.5) n = normalize(n + 0.75 * normalize(torches[0].xyz - at));
  float gloss = own.a;
  if (wood > 0.5) {
    vec4 along = texture(noises, vec3(local.x * 2.7 + local.y * 2.1, local.z * 0.13, local.y * 2.3)), fine = texture(noises, vec3(local.x * 9.0 + local.y * 5.0, local.z * 0.5, local.y * 7.0)), knots = texture(noises, local * vec3(0.9, 0.9, 0.35));
    n = normalize(n + ((along.rgb - 0.5) * 0.5 + (fine.rgb - 0.5) * 0.4) * (old > 0.5 ? 0.35 : 1.0));
    if (old > 0.5) paint = vec3(0.2, 0.185, 0.16) * (0.7 + 0.9 * dot(paint, vec3(1.0)));
    paint *= (0.55 + 0.9 * along.a) * (0.75 + 0.5 * fine.a) * (1.0 - 0.5 * smoothstep(0.66, 0.78, knots.a));
    float wet = smoothstep(0.12, -0.04, local.y + 0.14 * (knots.a - 0.5));
    paint = mix(paint, paint * 0.34, wet);
    gloss = mix(0.1, 0.9, wet);
    if (old > 0.5) {
      gloss = 0.25;
    }
  } else paint *= 0.86 + 0.28 * grainOf(floor(local.xy * 90.0) + floor(local.z * 70.0));
  vec3 c = lamplight(at, n, way, paint, 0.8, 22.0, gloss) * mix(1.0, 0.16, held);
  if (held > 0.5) c = c / (1.0 + 0.75 * exposure * max(c.r, c.g));
  c += paint * (dayTint * lit.x * (0.55 + 0.75 * max(dot(n, normalize(vec3(-0.62, 0.62, -0.48))), 0.0) + 0.3 * n.y) + vec3(1.0, 0.62, 0.3) * lit.y);
  c += paint * touch * exp(-far * 1.3) * vec3(0.5, 0.62, 0.8);
  if (own.a > 1.5) c = paint * 0.55 * (0.75 + 0.25 * sin(clock * 1.9 + local.x * 60.0));
  colour = vec4(seenBy(c), 1.0);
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
  vec3 c = lamplight(at, normalize(normal), toEye / far, own, 0.8, 12.0, 0.1) + own * (dayTint * lit.x + vec3(1.0, 0.62, 0.3) * lit.y) * 0.8 + own * touch * exp(-far) * 0.6;
  colour = vec4(seenBy(c), 1.0);
}` });

const caved = running.replace(/float _FallsClock;\n/, '').replace(/vec4 _FallsFoot, _SunDirection;\n/, '').replace('smoothstep(0.35, 0.85, bounced.y)', '1.0').replace('(sky + 0.1)', 'sky').replace('vec3 body = mix(', 'vec3 body = clear * mix(vec3(1.5, 1.0, 0.95), vec3(1.0), min(1.0, clear)) * mix(').replace('body = mix(body, vec3(0.034', 'body = mix(body, clear * vec3(0.034');

const wave = `
float waves(vec2 p, float white) { return white * (0.15 * sin(p.x * 1.3 + p.y * 0.9 - clock * 1.1) + 0.1 * sin(p.x * 0.7 - p.y * 2.3 + clock * 2.3) + 0.06 * sin(p.x * 3.1 + p.y * 2.7 - clock * 4.1)); }`;

export const river = {
  vert: `
uniform mat4 seen;
uniform float clock;
layout(location=0) in vec3 place;
layout(location=1) in vec2 run;
layout(location=2) in vec2 flow;
layout(location=3) in vec4 said;
out vec3 at;
out vec2 uv_, flow_;
out vec4 said_;
${wave}
void main() {
  at = place + vec3(0.0, waves(place.xz, said.x), 0.0);
  uv_ = run;
  flow_ = flow;
  said_ = said;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
${light}
uniform sampler2D mirror;
uniform vec2 screen;
uniform float mirrored_;
uniform vec4 foams[6];
in vec3 at;
in vec2 uv_, flow_;
in vec4 said_;
out vec4 colour;
#define saturate(x) clamp(x, 0.0, 1.0)
#define _WorldSpaceCameraPos eye
#define _FallsClock clock
#define _FallsFoot vec4(9000.0, 9000.0, 0.0, 0.0)
#define _SunDirection vec4(lampWay, 0.0)
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredBy(c, f) (c)
struct Light { vec3 direction, color; float shadowAttenuation; };
float clear = 1.0;
vec3 lampWay = vec3(0.0, 1.0, 0.0), lampHere = vec3(0.0), ambient = vec3(0.0);
Light GetMainLight(vec4 p) { return Light(lampWay, lampHere, 1.0); }
vec3 SampleSH(vec3 n) {
  if (n.y > 0.9999) return ambient;
  vec3 still = reflect(normalize(at - eye), vec3(0.0, 1.0, 0.0));
  vec2 uv = gl_FragCoord.xy / screen + (n.xz - still.xz) * vec2(0.3, 0.3);
  vec2 soft = vec2(1.1) / screen;
  vec3 seen_ = 0.25 * (texture(mirror, clamp(uv + soft * vec2(1.0, 0.4), 0.002, 0.998)).rgb + texture(mirror, clamp(uv + soft * vec2(-0.4, 1.0), 0.002, 0.998)).rgb + texture(mirror, clamp(uv - soft * vec2(1.0, 0.4), 0.002, 0.998)).rgb + texture(mirror, clamp(uv - soft * vec2(-0.4, 1.0), 0.002, 0.998)).rgb);
  vec3 m = pow(max(seen_, 0.0), vec3(2.2));
  return mirrored_ > 0.5 ? m / max(1.0 - m * 0.92, 0.08) / exposure * 1.18 : ambient;
}
${caved}
float foamed(vec2 q, float coarse) {
  float sway = q.x + 3.4 * (Noise(vec2(q.x * 0.11, q.y * 0.08)) - 0.5) + 1.2 * (Noise(q * vec2(0.5, 0.33)) - 0.5), row = sway * 0.34 + 0.25, line = abs(fract(row) - 0.5) * 2.0, own = Noise(vec2(floor(row) * 7.3 + 2.0, q.y * 0.16));
  float lace = Noise(q * vec2(2.6, 1.9)) * 0.4 + Noise(q * vec2(6.1, 4.7) + 3.0) * 0.35 + mix(0.5, Noise(q * vec2(19.0, 16.0)), clamp(1.4 - coarse * 12.0, 0.0, 1.0)) * 0.25;
  float band = smoothstep(0.62, 0.06, line) * smoothstep(0.42, 0.62, own);
  return smoothstep(0.6, 1.08, lace + 0.42 * band) * (0.5 + 0.5 * lace) * clamp(1.7 - coarse * 2.2, 0.0, 1.0);
}
void main() {
  float day = said_.z * said_.z;
  ambient = dayTint * day * 0.75;
  clear = mix(0.07, 0.8, min(1.0, day * 2.0));
  for (int i = 0; i < 4; i++) {
    if (torches[i].w <= 0.0) continue;
    vec3 to = torches[i].xyz - at;
    float d2 = dot(to, to), d = sqrt(d2), e = torches[i].w * exp(-d * 0.045) / (d2 + 0.35), lit = max(to.y / d, 0.0) * 0.8 + 0.2;
    if (i == 0) {
      lampWay = to / d;
      lampHere = Fire * e * lit * (0.25 + 0.75 * shade(at, vec3(0.0, 1.0, 0.0)));
    } else ambient += Fire * e * lit * 0.6;
  }
  ambient += lampHere * 0.12 + vec3(0.5, 0.62, 0.8) * touch * 0.05 * exp(-length(at - eye));
  if (day > 0.4) lampWay = normalize(vec3(-0.62, 0.62, -0.48));
  float speed = length(flow_), white = said_.x, still = clamp(1.0 - (speed - 0.25) / 1.0, 0.0, 1.0);
  Varyings v;
  v.positionCS = gl_FragCoord;
  v.uv = uv_;
  v.more = vec4(white * 0.62, said_.y * 4.0 + 0.25, still * (1.0 - white), white * white * 0.45);
  v.world = at;
  vec4 c = Frag(v);
  float lines = 0.0;
  for (int k = 0; k < 6; k++) lines = max(lines, foams[k].z * smoothstep(foams[k].x - 6.0, foams[k].x + 8.0, uv_.y) * smoothstep(foams[k].y + 2.0, foams[k].y - 1.0, uv_.y));
  if (lines > 0.0) {
    float coarse = length(fwidth(uv_)), one = fract(clock / 7.0), two = fract(clock / 7.0 + 0.5);
    float foam = mix(foamed(vec2(uv_.x, uv_.y - speed * 7.0 * (one - 0.5)), coarse), foamed(vec2(uv_.x, uv_.y - speed * 7.0 * (two - 0.5) + 31.0), coarse), abs(one - 0.5) * 2.0);
    foam *= lines * (1.0 - white) * smoothstep(1.9, 1.2, abs(uv_.x) / 9.0) * clamp(1.25 - length(at - eye) * 0.035, 0.06, 0.62);
    vec3 pale = vec3(0.8, 0.83, 0.8) * (ambient * 1.0 + lampHere * 0.7);
    c.rgb = mix(c.rgb, pale, clamp(foam, 0.0, 0.9));
    c.a = max(c.a, clamp(foam, 0.0, 0.9));
  }
  float shore = smoothstep(0.16, 0.0, said_.w * 2.0) * (0.25 + 0.75 * smoothstep(0.3, 0.7, Noise(vec2(uv_.x * 3.0, uv_.y * 3.0 - clock * speed)))) * smoothstep(0.35, 1.3, speed);
  c.rgb = mix(c.rgb, vec3(0.75, 0.78, 0.76) * (ambient + lampHere * 0.6), shore * 0.55);
  if (eye.y < at.y) c = vec4(dayTint * day * 0.3 + lampHere * 0.05, 0.75);
  colour = vec4(seenBy(c.rgb), clamp(c.a, 0.0, 1.0));
}` };

const lit_ = `
#define saturate(x) clamp(x, 0.0, 1.0)
#define _WorldSpaceCameraPos eye
#define _FallsClock clock
#define _SunDirection vec4(0.0, 1.0, 0.0, 0.0)
#define _MainLightColor vec4(0.0)
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredBy(c, f) (c)
struct Light { vec3 direction, color; float shadowAttenuation; };
vec3 ambient = vec3(0.0);
Light GetMainLight(vec4 p) { return Light(vec3(0.0, 1.0, 0.0), vec3(0.0), 0.0); }
vec3 SampleSH(vec3 n) { return ambient; }`;

export const falls = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec2 across;
layout(location=2) in vec4 told_;
out vec3 at;
out vec2 uv_;
out vec4 more_;
void main() {
  at = place;
  uv_ = across;
  more_ = told_;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
${light}
in vec3 at;
in vec2 uv_;
in vec4 more_;
out vec4 colour;
${lit_}
${falling.replace(/float _FallsClock;\n/, '').replace(/vec4 _SunDirection;\n/, '')}
void main() {
  for (int i = 0; i < 4; i++) if (torches[i].w > 0.0) {
    vec3 to = torches[i].xyz - at;
    ambient += Fire * torches[i].w / (dot(to, to) + 0.35) * exp(-length(to) * 0.045) * 0.9;
  }
  ambient += vec3(0.5, 0.62, 0.8) * touch * 0.02;
  vec4 c = Frag(Varyings(gl_FragCoord, uv_, more_, at));
  colour = vec4(seenBy(c.rgb), c.a);
}` };

export const speck = {
  vert: `
uniform mat4 seen;
uniform vec3 right, upward;
layout(location=0) in vec4 place;
layout(location=1) in vec4 kind;
out vec2 uv;
out vec4 how;
out vec3 at;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1) * 2.0 - 1.0;
  how = kind;
  vec3 p = place.xyz;
  if (kind.x < 0.5) p += vec3(uv.x * place.w * cos(kind.z) - uv.y * place.w * 0.7 * sin(kind.z), 0.012, uv.x * place.w * sin(kind.z) + uv.y * place.w * 0.7 * cos(kind.z));
  else if (kind.x < 1.5) p += (right * uv.x + upward * uv.y) * place.w;
  else p += right * uv.x * 0.006 + vec3(0.0, uv.y * place.w, 0.0);
  at = p;
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: `
${light}
uniform vec4 lit;
in vec2 uv;
in vec4 how;
in vec3 at;
out vec4 colour;
void main() {
  float d = length(uv), a = 0.0, e = 0.0;
  for (int i = 0; i < 4; i++) if (torches[i].w > 0.0) {
    vec3 to = torches[i].xyz - at;
    e += torches[i].w / (dot(to, to) + 0.35) * exp(-length(to) * 0.045);
  }
  vec3 c = Fire * e + dayTint * lit.x;
  if (how.x < 0.5) {
    float cells = 0.0;
    for (int k = 0; k < 5; k++) {
      vec2 q = uv - 0.55 * vec2(cos(how.y * 40.0 + float(k) * 2.4), sin(how.y * 71.0 + float(k) * 1.9));
      cells = max(cells, smoothstep(0.42 + 0.1 * sin(float(k) * 5.0 + how.y * 9.0), 0.22, length(q)));
    }
    a = cells * (0.55 + 0.45 * grainOf(floor(uv * 14.0) + how.y)) * how.w;
    c *= vec3(0.8, 0.82, 0.76) * 0.75;
  } else if (how.x < 1.5) {
    a = pow(max(1.0 - d, 0.0), 1.6) * how.w;
    c *= vec3(0.85, 0.88, 0.88) * 0.8;
  } else {
    a = (1.0 - abs(uv.x)) * how.w;
    c *= vec3(0.9, 0.93, 0.95) * 1.3;
  }
  colour = vec4(seenBy(c), clamp(a, 0.0, 1.0));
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
in vec2 uv;
out vec4 colour;
float n1(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(grainOf(i), grainOf(i + vec2(1, 0)), f.x), mix(grainOf(i + vec2(0, 1)), grainOf(i + 1.0), f.x), f.y); }
void main() {
  vec3 way = normalize((back * vec4(uv, 1.0, 1.0)).xyz);
  float up = max(way.y, 0.0);
  vec2 q = way.xz / (up + 0.18) * 1.3;
  float cloud = smoothstep(0.45, 0.85, n1(q) * 0.5 + n1(q * 2.3 + 4.0) * 0.3 + n1(q * 5.1) * 0.2) * smoothstep(0.02, 0.2, up);
  vec3 c = mix(vec3(0.82, 0.86, 0.85), vec3(0.22, 0.38, 0.58), pow(up, 0.55));
  c = mix(c, vec3(0.95, 0.93, 0.89), cloud * 0.8);
  if (way.y < 0.0) c = mix(vec3(0.5, 0.6, 0.62), vec3(0.06, 0.13, 0.16), clamp(-way.y * 6.0, 0.0, 1.0));
  if (way.x > 0.0) c = eye.x > -66.0 || way.y < 0.03 || (dot(normalize(way.xz), normalize(vec2(-60.0, -95.0) - eye.xz)) > 0.985 && way.y < 0.24) ? vec3(0.0) : way.y < 0.2 ? vec3(0.2, 0.2, 0.18) : c;
  colour = vec4(seenBy(c * 0.95), 1.0);
}` };

export const town = {
  vert: `
uniform mat4 seen;
uniform vec3 lo;
uniform float grain;
layout(location=0) in uvec3 place;
layout(location=1) in vec4 tint;
out vec3 at, own;
out float glows;
void main() {
  at = lo + vec3(place) * grain;
  own = tint.rgb;
  glows = tint.a;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
${light}
uniform float under;
in vec3 at, own;
in float glows;
out vec4 colour;
void main() {
  if (under > -90.0 && at.y < under) discard;
  vec3 c = 0.95 * own * own * exp2(glows * 16.0 - 13.0);
  float bright = max(c.r, max(c.g, c.b)) * exposure;
  c *= bright / (bright + 0.3) * exp(-length(at - eye) * 0.0022);
  colour = vec4(seenBy(c * 0.9), 1.0);
}` };

export const lamps = {
  vert: `
uniform mat4 seen;
uniform float tall, clock, exposure;
layout(location=0) in vec4 lamp;
out vec2 uv;
out float bright;
void main() {
  uv = vec2(gl_VertexID & 1, gl_VertexID >> 1) * 2.0 - 1.0;
  vec4 at = seen * vec4(lamp.xyz, 1.0);
  float size = 0.32 + at.w * 0.0085;
  gl_Position = at + vec4(uv * vec2(1.0, tall) * size, -0.02, 0.0);
  bright = lamp.w * (0.88 + 0.12 * sin(clock * (1.0 + fract(lamp.x) * 3.0) + lamp.z * 4.0));
}`,
  frag: `
in vec2 uv;
in float bright;
out vec4 colour;
void main() {
  float d = length(uv), core = smoothstep(0.22, 0.06, d), soft = pow(max(1.0 - d, 0.0), 3.2);
  colour = vec4((vec3(1.0, 0.8, 0.48) * core + vec3(1.0, 0.52, 0.2) * soft * 0.3) * bright, 0.0);
}` };
