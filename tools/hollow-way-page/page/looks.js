// The looks of the way in: wet limestone lit by torches, by the last of the day and by the city's lamps, its marks of soot and hands; what lies in it; water; flames; and the picture's last step, for eyes that get used to the dark.
const light = `
uniform vec3 eye, dayTint, glowTint, fogTint;
uniform vec4 torches[4];
uniform vec4 fog;
uniform float exposure, touch, clock;
uniform highp samplerCubeShadow shadow;
uniform vec3 shadowAt;
uniform float shadowed;
const vec3 Fire = vec3(1.0, 0.66, 0.36);
float falling(float strong, float d2) { return strong * exp(-d2 / 38.0) / (d2 + 0.5); }
float grainOf(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float shade(vec3 p, vec3 n) {
  if (shadowed < 0.5) return 1.0;
  vec3 way = p + n * 0.055 - shadowAt;
  vec3 a = abs(way);
  float most = max(a.x, max(a.y, a.z)), near = 0.05, far = 16.0;
  if (most > far) return 0.0;
  float deep = ((far + near) / (far - near) - 2.0 * far * near / (far - near) / (most * 0.985 - 0.012)) * 0.5 + 0.5, sum = 0.0, wide = 0.012 * most + 0.012;
  float turn = grainOf(gl_FragCoord.xy) * 6.28;
  vec3 side = normalize(cross(way, abs(way.y) < 0.9 * most ? vec3(0, 1, 0) : vec3(1, 0, 0))), up = normalize(cross(side, way));
  for (int k = 0; k < 4; k++) {
    float t = turn + float(k) * 1.5708;
    sum += texture(shadow, vec4(way + (side * cos(t) + up * sin(t)) * wide * (0.6 + 0.5 * float(k % 2)), deep));
  }
  return sum * 0.25;
}
vec3 filmlit(vec3 p, vec3 n, vec3 film, vec3 look, vec3 own, float open, float rough, float shine) {
  vec3 sum = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float strong = torches[i].w;
    if (strong <= 0.0) continue;
    vec3 to = torches[i].xyz - p;
    float d2 = dot(to, to), d = sqrt(d2);
    if (d > 15.0) continue;
    to /= d;
    float falls = falling(strong, d2), lit = max(dot(n, to), 0.0), s = i == 0 ? shade(p, n) : 1.0;
    vec3 half_ = normalize(to - look);
    float gloss = shine * pow(max(dot(film, half_), 0.0), rough) * (rough + 8.0) / 42.0;
    sum += Fire * falls * s * (own * lit + gloss * smoothstep(0.0, 0.2, lit) * (0.04 + 0.5 * pow(clamp(1.0 - dot(-look, film), 0.0, 1.0), 4.0)));
    sum += Fire * vec3(1.0, 0.86, 0.72) * own * strong * 0.03 * open * open * exp(-d2 / 16.0) / (0.6 + d2 * 0.4);
  }
  return sum;
}
vec3 torchlight(vec3 p, vec3 n, vec3 look, vec3 own, float open, float rough, float shine) { return filmlit(p, n, n, look, own, open, rough, shine); }
vec3 fogged(vec3 c, float d) { return mix(fogTint, c, exp(-d * fog.x)); }
vec3 seenBy(vec3 c) {
  c *= exposure;
  c = min(c, 60.0);
  c = c * (1.0 + c * 0.004) / (1.0 + c * 1.12);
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
layout(location=3) in vec2 current;
layout(location=4) in vec4 worked;
out vec3 at, normal;
out vec4 look, work;
out vec2 flow;
out float open;
void main() {
  at = lo - back + vec3(corner) * grain;
  normal = facing.xyz;
  open = facing.w < 0.0 ? 2.0 + facing.w : facing.w;
  look = looks;
  work = worked;
  flow = current;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform sampler2D hollows, broken, grit, beds;
uniform vec4 soot[10];
uniform vec4 handsAt, below;
uniform float under, ends;
in vec3 at, normal;
in vec4 look, work;
in vec2 flow;
in float open;
out vec4 colour;
const float Little = 0.42, Wide = 2.9, Faces = 1.7, Grain = 0.36;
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
const float Cobbles = 0.95, Clods = 0.6;
struct Relief { vec2 slope; float high, paint, fine, vein; };
vec4 laid(sampler2D from, vec2 uv, vec2 x, vec2 y, float size) { return textureGrad(from, uv / size, x / size, y / size); }
Relief reliefOf(vec2 uv, vec2 x, vec2 y, vec3 kinds, float near, float floor_, float mud) {
  Relief r = Relief(vec2(0.0), 0.0, 0.0, 0.0, 0.0);
  if (kinds.x > 0.02) { vec4 t = laid(hollows, uv, x, y, Little); r.slope += (t.rg - 0.5) * 1.9 * kinds.x * (0.35 + 0.65 * near); r.high += t.b * 0.013 * kinds.x; r.paint += t.a * kinds.x; }
  if (kinds.y > 0.02) { vec4 t = laid(hollows, uv, x, y, Wide); r.slope += (t.rg - 0.5) * 1.9 * kinds.y; r.high += t.b * 0.085 * kinds.y; r.paint += t.a * kinds.y; }
  if (kinds.z > 0.02) { vec4 t = laid(broken, uv, x, y, Faces); r.slope += (t.rg - 0.5) * 2.3 * kinds.z; r.high += t.b * 0.09 * kinds.z; r.paint += t.a * kinds.z; }
  if (floor_ > 0.02) { vec4 t = laid(hollows, uv.yx, x.yx, y.yx, Cobbles); r.slope -= (t.gr - 0.5) * 2.2 * floor_; r.high += (1.0 - t.b) * 0.04 * floor_; r.paint += t.a * floor_; }
  if (mud > 0.02) { vec4 t = laid(broken, uv.yx, x.yx, y.yx, Clods); r.slope += (t.gr - 0.5) * 0.55 * mud; r.high += t.b * 0.02 * mud; r.paint += (0.3 + 0.4 * t.a) * mud; }
  vec4 t = laid(grit, uv, x, y, Grain), g = laid(grit, uv.yx + 0.37, x.yx, y.yx, Grain * 4.3);
  r.slope += (t.rg - 0.5) * 1.1 * near + (g.rg - 0.5) * (0.9 + 0.9 * near);
  float nose = clamp((near - 0.66) * 4.0, 0.0, 1.0);
  if (nose > 0.01) { vec4 q = laid(grit, uv + 0.19, x, y, Grain * 0.23); r.slope += (q.rg - 0.5) * 1.1 * nose; t.b = mix(t.b, q.b, 0.45 * nose); t.a = mix(t.a, q.a, 0.3 * nose); }
  r.fine = t.b * 0.6 + g.b * 0.4;
  r.vein = mix(g.a, t.a, 0.4 * near);
  return r;
}
float highAt(vec2 uv, vec2 x, vec2 y, vec3 kinds) {
  if (kinds.x > max(kinds.y, kinds.z)) return laid(hollows, uv, x, y, Little).b * 0.013;
  return kinds.y > kinds.z ? laid(hollows, uv, x, y, Wide).b * 0.085 : laid(broken, uv, x, y, Faces).b * 0.09;
}
float ownShade(vec2 uv, vec2 x, vec2 y, vec3 kinds, vec3 to, vec3 n, vec3 across, vec3 along) {
  float up = max(dot(to, n), 0.06), deep = kinds.x > max(kinds.y, kinds.z) ? 0.013 : 0.085, here = highAt(uv, x, y, kinds), hides = 0.0;
  vec2 way = vec2(dot(to, across), dot(to, along)) / up;
  float most = min(deep / max(length(way) * deep, 1e-4), 1.0);
  for (int k = 1; k <= 4; k++) {
    float rise = deep * 0.9 * float(k * k) / 16.0;
    hides = max(hides, (highAt(uv + way * rise, x, y, kinds) - here - rise) / (deep * 0.16));
  }
  return 1.0 - 0.85 * clamp(hides, 0.0, 1.0);
}
void main() {
  if (under > -90.0 && at.y < under || at.x > ends) discard;
  vec3 toEye = at - eye, dx = dFdx(at), dy = dFdy(at);
  float far = length(toEye);
  vec3 way = toEye / far, smooth_ = normalize(normal + vec3(0.0, 1e-5, 0.0)), flat_ = cross(dx, dy);
  flat_ = dot(flat_, flat_) > 1e-20 ? normalize(flat_) : smooth_;
  if (dot(flat_, smooth_) < 0.0) flat_ = -flat_;
  float agree = dot(smooth_, flat_);
  vec3 n = normalize(mix(smooth_, flat_, smoothstep(0.86, 0.66, agree) * smoothstep(0.1, 0.4, agree))), face = n;
  vec4 big = texture(noises, at * 0.045), mid = texture(noises, at * vec3(0.17, 0.23, 0.17)), small = texture(noises, at * 0.62);
  dx *= 1.25;
  dy *= 1.25;
  float near = exp(-far * 0.22), white = smoothstep(0.25, 0.75, look.x + (mid.a - 0.5) * 0.7), rag = texture(noises, at * 3.1).a - 0.5, mud = smoothstep(0.42, 0.56, work.z + (small.a - 0.5) * 0.45 + rag * 0.35), worn = clamp(work.w * 1.25 - 0.12 + (small.a - 0.5) * 0.3, 0.0, 1.0);
  float runs = texture(noises, vec3(at.x * 0.7, at.y * 0.045, at.z * 0.7)).a, seeps = texture(noises, at * vec3(0.075, 0.05, 0.075)).a, steep = 1.0 - smoothstep(0.35, 0.8, abs(normalize(normal).y)), seep = look.y * 0.3 + seeps * 0.62 + (runs - 0.5) * 0.5 * steep + (mid.a - 0.5) * 0.16 + 0.045, wet = smoothstep(0.42, 0.53, seep + rag * 0.06), damp = smoothstep(0.24, 0.47, seep);
  vec3 kinds = vec3(work.x, work.y * (1.0 - work.x), 0.0);
  kinds.z = max(1.0 - kinds.x - kinds.y, 0.0);
  kinds *= (1.0 - 0.85 * white) * (1.0 - 0.8 * mud) * (1.0 - 0.75 * worn);
  float ground = smoothstep(0.72, 0.9, face.y) * (1.0 - white) * (1.0 - mud) * smoothstep(0.35, 0.6, mid.a * 0.6 + small.a * 0.5) * step(24.0, at.x);
  kinds *= 1.0 - ground;
  kinds.y = max(kinds.y, white * smoothstep(0.6, 0.85, face.y) * 0.8);
  vec3 weigh = pow(abs(face), vec3(7.0));
  weigh /= weigh.x + weigh.y + weigh.z;
  weigh = max(weigh - 0.08, 0.0);
  weigh /= weigh.x + weigh.y + weigh.z;
  vec2 goes = vec2(flow.x < 0.0 ? -1.0 : 1.0, flow.y < 0.0 ? -1.0 : 1.0);
  bool alongX = abs(flow.x) > abs(flow.y);
  vec3 slope = vec3(0.0), across0, along0;
  vec2 uv0, x0, y0;
  float high = 0.0, paint = 0.0, fine = 0.0, vein = 0.0, most = 0.0;
  for (int k = 0; k < 3; k++) {
    float w = weigh[k];
    if (w <= 0.0) continue;
    vec3 across = k == 0 ? vec3(0, 0, goes.y) : k == 2 ? vec3(goes.x, 0, 0) : alongX ? vec3(goes.x, 0, 0) : vec3(0, 0, goes.y), along = k != 1 ? vec3(0, 1, 0) : alongX ? vec3(0, 0, 1) : vec3(1, 0, 0);
    vec2 uv = vec2(dot(at, across), dot(at, along)), x = vec2(dot(dx, across), dot(dx, along)), y = vec2(dot(dy, across), dot(dy, along));
    Relief r = reliefOf(uv, x, y, kinds, near, ground, mud);
    slope += (across * r.slope.x + along * r.slope.y) * w;
    high += r.high * w;
    paint += r.paint * w;
    fine += r.fine * w;
    vein += r.vein * w;
    if (w > most) { most = w; uv0 = uv; x0 = x; y0 = y; across0 = across; along0 = along; }
  }
  vec4 bed = texelFetch(beds, ivec2(clamp((at.y + 14.0) / 96.0 * 2048.0, 0.0, 2047.0), 0), 0);
  float wander = (small.a - 0.5) * 0.05 + (mid.a - 0.5) * 0.08, off = at.y + wander, lowGap = off - bed.x, highGap = bed.y - off, gap = min(abs(lowGap), abs(highGap)), parts = lowGap < highGap ? step(2.0, bed.z) : step(2.0, bed.w), tone = mod(bed.z, 2.0), side = 1.0 - smoothstep(0.55, 0.85, abs(face.y));
  float bare = (1.0 - white) * (1.0 - mud) * (1.0 - 0.6 * worn), slot = parts * side * bare * smoothstep(0.52, 0.7, mid.a * 0.65 + small.a * 0.5), mouth = 0.002 + 0.013 * small.a * small.a + 0.004 * mid.a, seam = slot * smoothstep(mouth + 0.006 + far * 0.0015, mouth, gap);
  slope.y += slot * (lowGap < highGap ? 1.0 : -1.0) * smoothstep(mouth * 3.0, mouth, gap) * 0.8;
  float layers = fract(off * mix(23.0, 41.0, tone) + small.a * 0.8), thin = side * bare * step(0.55, tone) * smoothstep(0.06, 0.02, abs(layers - 0.5)) * exp(-far * 0.35);
  vec2 knobCell = floor(vec2(uv0.x / 0.19, bed.x * 7.0)), knobLuck = vec2(grainOf(knobCell), grainOf(knobCell + 7.0));
  vec2 knobOff = vec2(uv0.x - (knobCell.x + 0.5 + (knobLuck.x - 0.5) * 0.5) * 0.19, (at.y - mix(bed.x, bed.y, 0.45 + 0.2 * knobLuck.y)) * 1.7) + (vec2(small.r, small.g) - 0.5) * 0.07 + rag * 0.03;
  float knobSize = 0.03 + 0.05 * knobLuck.y, knob = most > 0.7 && tone < 0.3 && knobLuck.x > 0.82 ? side * bare * smoothstep(knobSize, knobSize * 0.84, length(knobOff)) : 0.0;
  if (knob > 0.0) slope = mix(slope, -(across0 * knobOff.x + along0 * knobOff.y) / knobSize * 1.1, knob * 0.8);
  float gours = sin(at.y * 46.0 + mid.a * 6.0 + small.a * 1.6) * white * side;
  slope *= mix(1.0, mix(0.7, 0.35, side), white) * (1.0 - 0.6 * worn);
  slope.y -= gours * 0.22 * exp(-far * 0.3);
  float rimmed = white * (1.0 - side);
  slope += vec3(small.r - 0.5, 0.0, small.b - 0.5) * 0.7 * rimmed;
  vec3 worked = slope - face * dot(slope, face), film = normalize(face - worked * 0.6);
  n = normalize(n - worked);
  vec3 own = vec3(0.155, 0.16, 0.168) * mix(1.0, mix(0.72, 1.25, tone), side) * (0.72 + 0.56 * mid.a) * (0.78 + 0.44 * paint) * (0.62 + 0.76 * fine);
  own = mix(own, vec3(0.42, 0.42, 0.41), smoothstep(0.62, 0.82, vein) * 0.7 * bare);
  own *= 1.0 - 0.18 * thin * side;
  own *= 1.0 - 0.2 * knob;
  own = mix(own, vec3(0.075, 0.073, 0.074) * (0.7 + 0.8 * fine), 0.85 * knob * smoothstep(knobSize * 0.86, knobSize * 0.7, length(knobOff)));
  own = mix(own, vec3(0.3, 0.295, 0.28) * (0.8 + 0.4 * fine), worn * 0.75);
  own = mix(own, vec3(0.074, 0.062, 0.05) * (0.7 + 0.6 * paint) * (0.8 + 0.4 * fine), mud);
  own = mix(own, vec3(0.47, 0.455, 0.42) * (0.72 + 0.4 * mid.a), white);
  if (at.x < 24.0) own = mix(own, vec3(0.07, 0.085, 0.05), smoothstep(1.2, 0.2, at.y) * side * 0.8);
  float cavity = clamp(high / max(0.013 * kinds.x + 0.085 * kinds.y + 0.09 * kinds.z, 0.004), 0.0, 1.0);
  own *= (1.0 - 0.94 * seam) * mix(0.62, 1.1, mix(1.0, cavity, kinds.x + kinds.y + kinds.z)) * mix(1.0, mix(mix(0.33, 0.56, smoothstep(0.5, 0.9, face.y)), 0.75, white), wet * (1.0 - 0.5 * worn)) * mix(1.12, 0.66, damp * (1.0 - 0.6 * white));
  for (int k = 0; k < 10; k++) {
    if (soot[k].w < -50.0) continue;
    vec3 gone = at - soot[k].xyz;
    if (dot(gone, gone) > 1.2) continue;
    vec3 onward = vec3(sin(soot[k].w), 0.0, cos(soot[k].w));
    float on = dot(gone, onward), tail = clamp(on, 0.0, 0.62);
    gone -= onward * tail;
    gone.y = gone.y > 0.0 ? gone.y * 0.55 : gone.y * 1.4;
    own *= 1.0 - 0.95 * smoothstep(0.17 * (1.0 - tail * 1.45), 0.02, length(gone) + (small.a - 0.5) * 0.07);
  }
  if (handsAt.w > 0.0 && distance(at, handsAt.xyz) < 2.4) {
    vec2 p = vec2(at.z, at.y) - handsAt.zy;
    vec2 cell = floor(p / vec2(0.42, 0.36)), place = (cell + 0.5) * vec2(0.42, 0.36);
    float luck = grainOf(cell + 3.0), size = 0.72 + 0.4 * grainOf(cell + 9.0);
    vec2 q = p - place - (vec2(grainOf(cell + 5.0), luck) - 0.5) * 0.12;
    if (luck > 0.3 && length(place * vec2(0.62, 1.0)) < 0.95) {
      float d = hand(q / size * vec2(grainOf(cell + 1.0) > 0.5 ? 1.0 : -1.0, 1.0), (luck - 0.6) * 1.4) * size, puff = smoothstep(0.12, 0.0, d + (fine - 0.5) * 0.06);
      own = mix(own, luck > 0.62 ? vec3(0.34, 0.07, 0.035) : vec3(0.05, 0.04, 0.035), puff * smoothstep(-0.004, 0.004, d) * 0.92);
    }
  }
  own *= mix(1.0, 0.75 + 0.5 * paint, ground);
  float day = look.z * look.z, glow = look.w * look.w, gloss = max(wet, max(worn * 0.55, knob * 0.7)) * (1.0 - 0.45 * mud), shut = 1.0;
  if (torches[0].w > 0.0 && far < 7.0 && kinds.x + kinds.y + kinds.z > 0.15) shut = ownShade(uv0, x0, y0, kinds, normalize(torches[0].xyz - at), face, across0, along0);
  vec3 c = filmlit(at, n, film, way, own, open, mix(20.0, 70.0, wet), gloss * (1.0 + 0.9 * fine)) * mix(1.0, shut, 0.8);
  if (below.w > 0.0) {
    vec3 up = below.xyz - at;
    float d2 = dot(up, up), dance = texture(noises, vec3(at.x * 0.8 + clock * 0.11, at.y * 0.5, at.z * 0.8 - clock * 0.17)).a;
    c += own * Fire * below.w * pow(dance, 3.0) * 1.6 * max(dot(n, up / sqrt(d2)), 0.0) / (d2 + 0.6);
  }
  float faces = 0.75 + 0.5 * dot(n, smooth_);
  c += own * faces * (dayTint * day * 3.0 + glowTint * glow * 3.2) * (0.35 + 0.65 * open);
  c += gloss * 0.09 * pow(clamp(1.0 - dot(-way, n), 0.0, 1.0), 3.0) * (dayTint * day + glowTint * glow) * 2.0;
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
precision highp sampler3D;
${light}
uniform sampler3D noises;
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
  vec4 grain = texture(noises, at * 5.0), stain = texture(noises, at * 0.9);
  n = normalize(n + (grain.rgb - 0.5) * 0.5);
  vec3 paint = own.rgb * (0.62 + 0.72 * grain.a) * (0.6 + 0.75 * stain.a);
  vec3 c = torchlight(at, n, way, paint, 0.8, 24.0, own.a) * mix(1.0, 0.13, held);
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
  float rough = runs > 0.5 ? (mirrored > 0.5 ? 0.24 : 0.6) : 0.045 * (1.0 - still);
  vec3 n = normalize(vec3((a.r - 0.5) * rough + (b.r - 0.5) * rough * 0.8, 1.0, (a.b - 0.5) * rough + (b.b - 0.5) * rough * 0.8));
  bool below = eye.y < at.y;
  float fresnel = 0.02 + 0.98 * pow(clamp(1.0 - abs(dot(way, n)), 0.0, 1.0), 5.0);
  vec3 c = vec3(0.0);
  if (mirrored > 0.5 && !below) {
    vec2 uv = gl_FragCoord.xy / screen + n.xz * 0.35;
    vec3 m = pow(max(texture(mirror, uv).rgb, 0.0), vec3(2.2));
    c += m / max(1.0 - m * 0.9, 0.1) / exposure * mix(fresnel, 1.0, runs > 0.5 ? 0.22 : 0.1 + 0.32 * still);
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
    colour = vec4(vec3(1.0, 0.5, 0.18) * strong * 0.085 * pow(max(1.0 - d, 0.0), 2.6), 0.0);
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
in vec2 uv;
out vec4 colour;
void main() {
  vec3 way = normalize((back * vec4(uv, 1.0, 1.0)).xyz - eye * 0.0), c = vec3(0.0);
  if (eye.x < 34.0 || way.y > 0.75) {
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

export const limb = {
  vert: `
uniform mat4 seen, stands;
uniform float unit;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 marks;
out vec3 at, normal, own, mark;
void main() {
  own = place * unit;
  at = (stands * vec4(own, 1.0)).xyz;
  normal = mat3(stands) * facing;
  mark = marks;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
precision highp sampler3D;
${light}
uniform sampler3D noises;
uniform vec4 lit;
uniform float kind, strong;
in vec3 at, normal, own, mark;
out vec4 colour;
void main() {
  vec3 toEye = at - eye, n = normalize(normal + vec3(0.0, 1e-5, 0.0)), way = normalize(toEye), paint = vec3(0.33, 0.2, 0.135), scale = vec3(5.0);
  float gloss = 0.16, bump = 0.12, far = length(toEye);
  if (kind > 0.5) { paint = vec3(0.12, 0.13, 0.13); scale = vec3(9.0, 2.6, 9.0); gloss = 0.02; bump = 0.4; }
  if (kind > 1.5) { paint = vec3(0.2, 0.125, 0.07); scale = vec3(4.0, 0.35, 4.0); gloss = 0.05; bump = 0.35; }
  if (kind > 2.5) { paint = vec3(0.03, 0.023, 0.018); scale = vec3(5.0); gloss = 0.3; bump = 0.7; }
  vec4 grain = texture(noises, own * scale), fold = texture(noises, own * scale * 0.21);
  n = normalize(n + (grain.rgb - 0.5) * bump);
  paint *= (0.62 + 0.75 * grain.a) * (0.75 + 0.5 * fold.a) * (0.35 + 0.65 * mark.x);
  vec3 c = torchlight(at, n, way, paint, mark.x, 22.0, gloss) * (kind > 2.5 ? 0.1 : 0.42);
  if (kind > 2.5) {
    float up = smoothstep(0.33, 0.43, own.y), crack = smoothstep(0.42, 0.62, grain.a) * smoothstep(0.35, 0.6, fold.a);
    c += min(strong, 6.0) * (vec3(0.05, 0.009, 0.001) * crack * mix(0.2, 1.0, up) + vec3(0.006, 0.0013, 0.0002) * up);
  }
  c += paint * (dayTint * lit.x + glowTint * lit.y) * (0.6 + 0.4 * n.y) + paint * touch * exp(-far * 1.5) * vec3(0.5, 0.62, 0.8);
  colour = vec4(seenBy(c), 1.0);
}` };

export const limbDeep = {
  vert: `
uniform mat4 seen, stands;
uniform float unit;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * (stands * vec4(place * unit, 1.0)); }`,
  frag: `void main() {}` };
