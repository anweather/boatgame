// The fresh city page's shaders: the land as it is worn and levelled, the streets laid on it, the city's own shapes in their stuffs, the streams, the sea and the sky, by noon and in the evening.
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp sampler2D;
precision highp sampler2DShadow;
`;
const Air = `
uniform vec3 eye, sun;
uniform float late;
uniform sampler2DShadow shade;
uniform mat4 shadeView;
float grain(vec2 p) {
  uvec2 q = uvec2(ivec2(floor(p)) + 40000);
  uint h = q.x * 374761393u + q.y * 668265263u;
  h = (h ^ (h >> 13u)) * 1274126177u;
  return float((h ^ (h >> 16u)) & 65535u) / 65535.0;
}
float noise(vec2 p) {
  vec2 i = floor(p), f = p - i;
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(grain(i), grain(i + vec2(1.0, 0.0)), f.x), mix(grain(i + vec2(0.0, 1.0)), grain(i + vec2(1.0, 1.0)), f.x), f.y);
}
float cloudy(vec2 p) { return noise(p) * 0.55 + noise(p * 2.13 + 7.0) * 0.29 + noise(p * 4.41 + 19.0) * 0.16; }
vec3 skyAt(vec3 d) {
  float up = clamp(d.y, 0.0, 1.0), near = max(dot(d, sun), 0.0), low = (1.0 - up) * (1.0 - up);
  vec3 fair = mix(vec3(0.13, 0.30, 0.56), vec3(0.56, 0.68, 0.76), low) + vec3(1.0, 0.78, 0.5) * near * near * near * near * 0.14;
  float glow = pow(max(0.5 + 0.5 * dot(normalize(vec2(d.x, d.z) + 1e-4), normalize(sun.xz)), 0.0), 3.0);
  vec3 dusk = mix(vec3(0.11, 0.12, 0.25), mix(vec3(0.33, 0.22, 0.34), vec3(0.95, 0.42, 0.18), glow), low * low);
  return mix(fair, dusk, late);
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 way = at - eye;
  float far = length(way), much = 1.0 - exp(-far * 0.00016);
  return mix(c, skyAt(vec3(way.x, 0.05 * far, way.z) / max(far, 0.001)), much);
}
vec3 toned(vec3 c) {
  c = max(c, vec3(0.0)) * mix(0.86, 1.15, late);
  c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14);
  return sqrt(clamp(c, 0.0, 1.0));
}
float sunlit(vec3 p, vec3 n) {
  vec4 s = shadeView * vec4(p + n * 0.35, 1.0);
  vec3 q = s.xyz * 0.5 + 0.5;
  float inside = step(0.0, q.x) * step(q.x, 1.0) * step(0.0, q.y) * step(q.y, 1.0);
  float lit = 0.0;
  for (int k = 0; k < 4; k++) lit += textureLod(shade, vec3(q.xy + vec2(float(k & 1) - 0.5, float(k >> 1) - 0.5) / 2048.0, q.z - 0.0012), 0.0) * 0.25;
  return mix(1.0, lit, inside);
}
vec3 light(vec3 n, float lit) {
  float d = max(dot(n, sun), 0.0) * lit;
  vec3 day = vec3(1.9, 1.68, 1.32) * d + mix(vec3(0.20, 0.21, 0.17), vec3(0.36, 0.46, 0.56), n.y * 0.5 + 0.5);
  vec3 eve = vec3(0.85, 0.42, 0.22) * d + mix(vec3(0.13, 0.11, 0.14), vec3(0.24, 0.23, 0.36), n.y * 0.5 + 0.5);
  return mix(day, eve, late);
}
`;
const Heights = `
uniform sampler2D before, after;
uniform float mixes, metre;
uniform int wide;
uniform vec2 corner;
float high(ivec2 c) {
  c = clamp(c, ivec2(0), ivec2(wide - 1));
  return mix(texelFetch(before, c, 0).r, texelFetch(after, c, 0).r, mixes);
}
float highAt(vec2 p) {
  vec2 g = (p - corner) / metre, f = fract(g);
  ivec2 c = ivec2(floor(g));
  return mix(mix(high(c), high(c + ivec2(1, 0)), f.x), mix(high(c + ivec2(0, 1)), high(c + ivec2(1, 1)), f.x), f.y);
}
`;
const Flags = `
vec3 flags(vec2 uv, float far) {
  float row = floor(uv.y / 0.62), along = uv.x / 0.95 + grain(vec2(row, 3.0)) * 0.9;
  vec2 cell = vec2(floor(along), row), in1 = vec2(fract(along), fract(uv.y / 0.62));
  float gap = min(min(in1.x, 1.0 - in1.x) * 0.95, min(in1.y, 1.0 - in1.y) * 0.62), fine = clamp(1.0 - far / 70.0, 0.0, 1.0);
  vec3 c = mix(vec3(0.44, 0.40, 0.32), vec3(0.60, 0.56, 0.46), mix(0.5, grain(cell), 0.35 + 0.65 * fine)) * (0.88 + 0.22 * noise(uv * 5.0));
  return c * mix(1.0, smoothstep(0.0, 0.035, gap) * 0.5 + 0.5, fine);
}
`;

export const Land = {
  vert: `${Head}${Heights}
uniform mat4 view;
out vec3 at;
out vec3 up;
void main() {
  ivec2 c = ivec2(gl_VertexID % wide, gl_VertexID / wide);
  vec2 p = corner + vec2(c) * metre;
  at = vec3(p.x, high(c), -p.y);
  up = normalize(vec3(high(c - ivec2(1, 0)) - high(c + ivec2(1, 0)), 2.0 * metre, high(c + ivec2(0, 1)) - high(c - ivec2(0, 1))));
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
uniform sampler2D told;
uniform vec4 toldAt, hole;
uniform int map, chosen;
uniform vec3 paints[10];
in vec3 at;
in vec3 up;
out vec4 colour;
void main() {
  vec2 q = vec2(at.x, -at.z);
  bool gone = q.x > hole.x && q.y > hole.y && q.x < hole.z && q.y < hole.w;
  if (gone) discard;
  float far = length(at - eye), close = clamp(1.0 - far / 60.0, 0.0, 1.0);
  vec3 n = normalize(up);
  float big = cloudy(q / 38.0), mid = cloudy(q / 5.0), fine = mix(0.5, cloudy(q * 2.3), clamp(1.0 - far / 220.0, 0.0, 1.0)), tiny = mix(0.5, noise(q * 19.0), close);
  vec3 grass = mix(vec3(0.115, 0.19, 0.055), vec3(0.24, 0.29, 0.10), clamp(big * 1.3 - 0.2 + (mid - 0.5) * 0.5, 0.0, 1.0));
  float blades = clamp(1.0 - far / 24.0, 0.0, 1.0) * (noise(q * vec2(46.0, 31.0)) * 0.6 + noise(q * vec2(83.0, 97.0)) * 0.4 - 0.5);
  grass *= 0.72 + 0.36 * fine + 0.42 * (tiny - 0.5) + 1.1 * blades;
  vec3 chalk = mix(vec3(0.58, 0.56, 0.48), vec3(0.74, 0.73, 0.66), fine) * (0.8 + 0.35 * tiny);
  vec3 sand = mix(vec3(0.50, 0.44, 0.30), vec3(0.62, 0.55, 0.40), fine) * (0.92 + 0.16 * tiny);
  float steep = 1.0 - n.y + (mid - 0.5) * 0.08;
  vec3 c = mix(grass, chalk, smoothstep(0.26, 0.36, steep));
  c = mix(c, sand, smoothstep(1.35, 0.85, at.y + (noise(q / 4.0) - 0.5) * 0.5));
  if (map > 0) {
    vec2 g = (q - toldAt.xy) / toldAt.z;
    ivec2 cell = ivec2(floor(g + 0.5));
    vec4 t = texelFetch(told, clamp(cell, ivec2(0), ivec2(int(toldAt.w) - 1)), 0);
    float s = t.r * 0.6375;
    int bits = int(t.g * 255.0 + 0.5), whose = int(t.b * 255.0 + 0.5);
    vec3 m = c;
    float much = 0.0;
    if (map == 1) {
      m = s < 0.1 ? vec3(0.22, 0.52, 0.16) : s < 0.2 ? vec3(0.78, 0.66, 0.18) : s < 0.32 ? vec3(0.80, 0.36, 0.10) : vec3(0.52, 0.09, 0.07);
      much = 0.72;
    }
    if (map == 2 && bits > 0) {
      m = (bits & 1) == 1 ? vec3(0.07, 0.24, 0.62) : (bits & 2) == 2 ? vec3(0.40, 0.21, 0.09) : (bits & 4) == 4 ? vec3(0.16, 0.50, 0.24) : c;
      much = 0.7;
    }
    if (map == 3 && whose > 0) {
      vec3 p = paints[whose - 1];
      m = p * p;
      much = 0.78;
    }
    c = mix(c, m, much * step(0.3, at.y));
  }
  colour = vec4(toned(hazed(c * light(n, sunlit(at, n)), at)), 1.0);
}`,
};

export const Street = {
  vert: `${Head}${Heights}
layout(location = 0) in vec4 place;
layout(location = 1) in vec2 laid;
uniform mat4 view;
uniform float lift;
out vec3 at;
out vec2 uv;
void main() {
  at = vec3(place.x, highAt(place.xy) + lift, -place.y);
  uv = laid;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Flags}
uniform float shown;
in vec3 at;
in vec2 uv;
out vec4 colour;
void main() {
  bool gone = grain(floor(at.xz * 2.0)) > shown;
  if (gone) discard;
  vec3 n = vec3(0.0, 1.0, 0.0), c = flags(uv, length(at - eye));
  colour = vec4(toned(hazed(c * light(n, sunlit(at, n)), at)), 1.0);
}`,
};

export const Shapes = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 paint;
uniform mat4 view;
uniform float sunk;
out vec3 at;
out vec3 up;
out vec3 own;
flat out int stuff;
void main() {
  at = vec3(place.x, place.y, -place.z) / 100.0;
  at.y -= sunk;
  up = vec3(facing.x, facing.y, -facing.z) / 127.0;
  own = paint.rgb * paint.rgb;
  stuff = int(facing.w + 0.5);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
uniform float sunk;
in vec3 at;
in vec3 up;
in vec3 own;
flat in int stuff;
out vec4 colour;
void main() {
  vec3 n = normalize(up);
  float far = length(at - eye), near = clamp(1.0 - far / 45.0, 0.0, 1.0);
  vec2 flat1 = normalize(vec2(-n.z, n.x) + vec2(1e-4, 0.0));
  vec2 uv = abs(n.y) > 0.85 ? at.xz : vec2(dot(at.xz, flat1), at.y + sunk);
  vec3 c = own;
  if (stuff == 1) {
    vec2 g = uv * 4.2, i = floor(g), f = g - i;
    float one = 9.0, two = 9.0, which = 0.0;
    for (int y = -1; y <= 1; y++)
      for (int x = -1; x <= 1; x++) {
        vec2 o = vec2(float(x), float(y)), q = o + 0.15 + 0.7 * vec2(grain(i + o), grain(i + o + 71.0)) - f;
        float d = dot(q, q);
        if (d < one) { two = one; one = d; which = grain(i + o + 13.0); }
        else if (d < two) two = d;
      }
    float gap = smoothstep(0.02, 0.10, sqrt(two) - sqrt(one));
    c *= mix(1.0, mix(1.7, 0.55 + 0.9 * which, gap), clamp(1.0 - far / 110.0, 0.0, 1.0));
  }
  if (stuff == 2) c *= 0.80 + 0.28 * noise(vec2(uv.x * 14.0, uv.y * 1.6)) + 0.30 * near * (noise(vec2(uv.x * 60.0, uv.y * 4.0)) - 0.5) - 0.12 * step(0.86, fract(uv.y / 0.55));
  if (stuff == 3) {
    float row = floor(uv.y / 0.36), a = uv.x / 0.62 + 0.5 * mod(row, 2.0);
    vec2 in1 = vec2(fract(a) * 0.62, fract(uv.y / 0.36) * 0.36);
    float gap = min(min(in1.x, 0.62 - in1.x), min(in1.y, 0.36 - in1.y));
    c *= (0.84 + 0.26 * grain(vec2(floor(a), row))) * mix(1.0, 0.7 + 0.3 * smoothstep(0.0, 0.03, gap), clamp(1.0 - far / 60.0, 0.0, 1.0));
  }
  if (stuff == 4) c *= 0.82 + 0.26 * grain(vec2(floor(uv.x / 0.2), 5.0)) + 0.24 * near * (noise(vec2(uv.x * 40.0, uv.y * 2.0)) - 0.5);
  vec3 lit = c * light(n, sunlit(at, n));
  float lamp = stuff == 5 ? late * step(0.35, grain(floor(at.xz / 3.0))) : 0.0;
  colour = vec4(toned(hazed(lit + vec3(1.5, 0.78, 0.26) * lamp, at)), 1.0);
}`,
};

export const Water = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec2 laid;
uniform mat4 view;
out vec3 at;
out vec2 uv;
void main() {
  at = vec3(place.x, place.z, -place.y);
  uv = laid;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Heights}
uniform float time, sea;
in vec3 at;
in vec2 uv;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye);
  float far = length(at - eye), calm = clamp(1.0 - far / 500.0, 0.06, 1.0);
  vec2 q = sea > 0.5 ? at.xz * 0.28 + vec2(time * 0.22, time * 0.1) : vec2(uv.x * 1.6, uv.y * 0.8 - time * 1.1);
  vec2 tilt = vec2(noise(q) - noise(q + vec2(0.35, 0.0)), noise(q) - noise(q + vec2(0.0, 0.35))) + 0.5 * vec2(noise(q * 3.1) - noise(q * 3.1 + vec2(0.35, 0.0)), noise(q * 3.1) - noise(q * 3.1 + vec2(0.0, 0.35)));
  vec3 n = normalize(vec3(tilt.x * calm * 0.55, 1.0, tilt.y * calm * 0.55));
  float away = 1.0 - max(dot(-way, n), 0.0), mirror = 0.03 + 0.97 * away * away * away * away * away, deep = sea > 0.5 ? max(at.y - highAt(vec2(at.x, -at.z)), 0.0) : 0.5;
  vec3 back = way - 2.0 * dot(way, n) * n;
  back.y = abs(back.y);
  vec3 body = mix(vec3(0.10, 0.30, 0.31), vec3(0.015, 0.07, 0.13), clamp(deep / 9.0, 0.0, 1.0)) * mix(1.0, 0.35, late);
  float bright = pow(max(dot(back, sun), 0.0), 220.0);
  vec3 c = mix(body, skyAt(back), mirror) + mix(vec3(3.0, 2.6, 2.0), vec3(2.2, 0.9, 0.3), late) * bright * calm;
  float foam = sea > 0.5 ? smoothstep(0.35, 0.0, deep) * (0.4 + 0.6 * noise(at.xz * 1.7 + time * 0.3)) : 0.0;
  c = mix(c, vec3(0.8) * mix(1.0, 0.4, late), foam * 0.6);
  colour = vec4(toned(hazed(c, at)), sea > 0.5 ? clamp(0.35 + deep * 0.35 + mirror, 0.0, 1.0) : 0.86);
}`,
};

export const Sky = {
  vert: `${Head}
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float(gl_VertexID & 1) * 4.0 - 1.0, float(gl_VertexID >> 1) * 4.0 - 1.0);
  vec4 a = back * vec4(p, 1.0, 1.0), b = back * vec4(p, -1.0, 1.0);
  way = a.xyz / a.w - b.xyz / b.w;
  gl_Position = vec4(p, 0.99999, 1.0);
}`,
  frag: `${Head}${Air}
in vec3 way;
out vec4 colour;
void main() {
  vec3 d = normalize(way), c = skyAt(d);
  float up = max(d.y, 0.0), puff = up > 0.02 ? smoothstep(0.55, 0.80, cloudy(d.xz / (d.y + 0.12) * 1.7)) * smoothstep(0.02, 0.16, up) : 0.0;
  c = mix(c, mix(vec3(0.95), vec3(0.40, 0.26, 0.32), late), puff * 0.7);
  c += vec3(6.0, 4.5, 3.0) * smoothstep(0.99975, 0.9999, dot(d, sun)) * mix(1.0, 0.5, late);
  colour = vec4(toned(c), 1.0);
}`,
};

export const ShadeLand = { vert: Land.vert, frag: `${Head}in vec3 at;\nin vec3 up;\nout vec4 colour;\nvoid main() { colour = vec4(at.y + up.y); }` };
export const ShadeShapes = { vert: Shapes.vert, frag: `${Head}in vec3 at;\nin vec3 up;\nin vec3 own;\nflat in int stuff;\nout vec4 colour;\nvoid main() { colour = vec4(at.y + up.y + own.x + float(stuff)); }` };
export const All = { Land, Street, Shapes, Water, Sky, ShadeLand, ShadeShapes };
