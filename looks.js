// The erosion page's shaders: the worn island, the half-metre ground of its longest stream, the water in it, the sea, the trees, the town and the sky. The heights are the C#'s own; only light and colour are made here.
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp sampler2D;
`;
const Air = `
uniform vec3 eye;
uniform float gloom;
const vec3 Sun = vec3(-0.6618, 0.5267, -0.5335);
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
  float up = clamp(d.y, 0.0, 1.0), near = max(dot(d, Sun), 0.0);
  vec3 fair = mix(vec3(0.56, 0.68, 0.76), vec3(0.13, 0.30, 0.56), 1.0 - (1.0 - up) * (1.0 - up)) + vec3(1.0, 0.78, 0.5) * near * near * near * near * 0.16;
  return mix(fair, mix(vec3(0.46, 0.51, 0.53), vec3(0.27, 0.31, 0.34), up), gloom);
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 way = at - eye;
  float far = length(way), much = 1.0 - exp(-far * mix(0.00007, 0.0008, gloom));
  return mix(c, skyAt(vec3(way.x, 0.06 * far, way.z) / max(far, 0.001)), much);
}
vec3 toned(vec3 c) {
  c = max(c, vec3(0.0)) * 0.86;
  c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14);
  return sqrt(clamp(c, 0.0, 1.0));
}
vec3 light(vec3 n, float sunlit) {
  float d = max(dot(n, Sun), 0.0) * sunlit;
  return mix(vec3(1.9, 1.68, 1.32) * d + mix(vec3(0.20, 0.21, 0.17), vec3(0.36, 0.46, 0.56), n.y * 0.5 + 0.5), vec3(0.42, 0.46, 0.49) * (0.6 + 0.4 * n.y), gloom);
}
`;
const Earth = `
vec3 earth(vec3 p, vec3 n, float cut, float laid, float bed, float shore) {
  vec2 q = p.xz;
  float far = length(p - eye), close = clamp(1.0 - far / 60.0, 0.0, 1.0), big = cloudy(q / 38.0), mid = cloudy(q / 5.0), fine = mix(0.5, cloudy(q * 2.3), clamp(1.0 - far / 220.0, 0.0, 1.0)), tiny = mix(0.5, noise(q * 19.0), close);
  vec3 grass = mix(vec3(0.115, 0.185, 0.055), vec3(0.22, 0.265, 0.09), clamp(big * 1.3 - 0.2 + (mid - 0.5) * 0.5, 0.0, 1.0));
  grass = mix(grass, vec3(0.07, 0.125, 0.045), clamp((p.y - 14.0) / 60.0, 0.0, 1.0) * 0.75);
  float blades = clamp(1.0 - far / 24.0, 0.0, 1.0) * (noise(q * vec2(46.0, 31.0)) * 0.6 + noise(q * vec2(83.0, 97.0)) * 0.4 - 0.5);
  grass *= 0.70 + 0.36 * fine + 0.42 * (tiny - 0.5) + 1.1 * blades;
  vec3 dirt = mix(vec3(0.21, 0.125, 0.07), vec3(0.31, 0.19, 0.11), fine) * (0.8 + 0.4 * tiny);
  float beds = noise(vec2(p.y * 0.42 + big * 3.0, 3.0));
  vec3 rock = mix(vec3(0.15, 0.135, 0.12), vec3(0.27, 0.235, 0.195), beds * 0.7 + fine * 0.3) * (0.8 + 0.35 * tiny);
  vec3 sand = mix(vec3(0.44, 0.355, 0.23), vec3(0.53, 0.44, 0.30), fine) * (0.92 + 0.16 * tiny);
  float stones = noise(q * 6.5) * 0.6 + noise(q * 13.0) * 0.4;
  vec3 gravel = mix(vec3(0.17, 0.155, 0.13), vec3(0.40, 0.37, 0.31), mix(0.45, smoothstep(0.3, 0.72, stones), close));
  float steep = 1.0 - n.y + (mid - 0.5) * 0.10;
  vec3 c = mix(grass, dirt, smoothstep(0.17, 0.28, steep));
  c = mix(c, rock, smoothstep(0.27, 0.42, steep));
  c = mix(c, gravel, clamp(bed, 0.0, 1.0));
  c = mix(c, dirt * 1.08, smoothstep(0.05, 0.16, cut) * (1.0 - bed * 0.55));
  c = mix(c, mix(gravel, sand, 0.6), smoothstep(0.03, 0.12, laid));
  c = mix(c, sand, shore);
  float damp = smoothstep(0.32, 0.02, p.y) * step(-3.0, p.y);
  return c * mix(1.0, 0.62, damp * shore);
}
`;
const Heights = `
uniform sampler2D before, after;
uniform float mixes, metre;
uniform int wide;
float high(ivec2 c) {
  c = clamp(c, ivec2(0), ivec2(wide - 1));
  return mix(texelFetch(before, c, 0).r, texelFetch(after, c, 0).r, mixes);
}
float highAt(vec2 p) {
  vec2 g = p / metre, f = fract(g);
  ivec2 c = ivec2(floor(g));
  return mix(mix(high(c), high(c + ivec2(1, 0)), f.x), mix(high(c + ivec2(0, 1)), high(c + ivec2(1, 1)), f.x), f.y);
}
`;
const Patch = `
uniform sampler2D first, was, comes;
uniform float between, half1;
uniform vec2 corner;
uniform ivec2 span;
vec2 patched(ivec2 c) {
  if (c.x < 0 || c.y < 0 || c.x >= span.x || c.y >= span.y) return vec2(-999.0);
  vec2 a = texelFetch(was, c, 0).rg, b = texelFetch(comes, c, 0).rg;
  return a.r < -900.0 ? vec2(-999.0) : mix(a, b, between);
}
`;

export const Land = {
  vert: `${Head}${Heights}
uniform sampler2D litBefore, litAfter;
uniform mat4 view;
out vec3 at;
out vec3 up;
out float sunny;
out float seaside;
void main() {
  ivec2 c = ivec2(gl_VertexID % wide, gl_VertexID / wide);
  float h = high(c);
  at = vec3(float(c.x) * metre, h, -float(c.y) * metre);
  up = normalize(vec3(high(c - ivec2(1, 0)) - high(c + ivec2(1, 0)), 2.0 * metre, high(c + ivec2(0, 1)) - high(c - ivec2(0, 1))));
  vec2 told = mix(texelFetch(litBefore, c, 0).rg, texelFetch(litAfter, c, 0).rg, mixes);
  sunny = told.x;
  seaside = told.y;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Earth}${Patch}
uniform float patches;
in vec3 at;
in vec3 up;
in float sunny;
in float seaside;
out vec4 colour;
void main() {
  vec2 g = (vec2(at.x, -at.z) - corner) / half1;
  float inside = 0.0;
  if (patches > 0.5) {
    ivec2 c = ivec2(floor(g + 0.5));
    inside = min(min(patched(c + ivec2(2, 0)).x, patched(c - ivec2(2, 0)).x), min(patched(c + ivec2(0, 2)).x, patched(c - ivec2(0, 2)).x)) > -900.0 ? 1.0 : 0.0;
  }
  if (inside > 0.5) discard;
  vec3 n = normalize(up);
  float bumps = clamp(1.0 - length(at - eye) / 900.0, 0.0, 1.0);
  n = normalize(n + vec3(cloudy(at.xz / 2.6) - 0.5, 0.0, cloudy(at.zx / 2.6 + 31.0) - 0.5) * 0.5 * bumps);
  float shore = smoothstep(1.7, 1.0, at.y + (noise(at.xz / 4.0) - 0.5) * 0.7) * seaside;
  vec3 c = earth(at, n, 0.0, 0.0, 0.0, shore) * light(n, sunny);
  colour = vec4(toned(hazed(c, at)), 1.0);
}`,
};

export const Bank = {
  vert: `${Head}${Heights}${Patch}
uniform sampler2D litAfter;
uniform mat4 view;
uniform float level;
layout(location = 0) in vec2 cell;
layout(location = 1) in vec4 flow;
out vec3 at;
out vec3 up;
out float sunny;
out vec4 more;
out vec3 runs;
float land(ivec2 c, float own) {
  float h = patched(c).x;
  return h < -900.0 ? own : h;
}
void main() {
  ivec2 c = ivec2(cell);
  vec2 here = patched(c);
  float h = here.x, y = level > 0.5 ? here.y : h, start = texelFetch(first, c, 0).r;
  vec2 p = corner + cell * half1;
  at = vec3(p.x, y, -p.y);
  up = normalize(vec3(land(c - ivec2(1, 0), h) - land(c + ivec2(1, 0), h), 2.0 * half1, land(c + ivec2(0, 1), h) - land(c - ivec2(0, 1), h)));
  sunny = texelFetch(litAfter, clamp(ivec2(p / metre + 0.5), ivec2(0), ivec2(wide - 1)), 0).r;
  more = vec4(start - h, flow.z, here.y - h, start);
  runs = flow.xyw;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Earth}
in vec3 at;
in vec3 up;
in float sunny;
in vec4 more;
in vec3 runs;
out vec4 colour;
void main() {
  float close = clamp(1.0 - length(at - eye) / 90.0, 0.0, 1.0);
  vec3 n = normalize(up);
  n = normalize(n + vec3(cloudy(at.xz * 1.7) - 0.5, 0.0, cloudy(at.zx * 1.7 + 31.0) - 0.5) * (0.25 + 0.45 * close));
  float shore = smoothstep(1.7, 1.0, more.w + (noise(at.xz / 4.0) - 0.5) * 0.7) * smoothstep(-22.0, -14.0, -more.y);
  float bed = smoothstep(1.12, 0.86, abs(more.y) + (noise(at.xz * 1.3) - 0.5) * 0.24) * (1.0 - shore);
  vec3 c = earth(at, n, more.x * (1.0 - shore), -more.x, bed, shore) * light(n, sunny);
  c *= mix(1.0, 0.6, smoothstep(-0.12, 0.05, more.z) * (1.0 - shore));
  colour = vec4(toned(hazed(c, at)), 1.0);
}`,
};

export const Stream = {
  vert: Bank.vert,
  frag: `${Head}${Air}
uniform float time, brown;
in vec3 at;
in vec3 up;
in float sunny;
in vec4 more;
in vec3 runs;
out vec4 colour;
float drift(vec2 p, vec2 way, float speed) {
  float t = time * 0.5, a = fract(t), b = fract(t + 0.5);
  return mix(cloudy(p - way * speed * a * 2.0), cloudy(p + 17.0 - way * speed * b * 2.0), abs(a * 2.0 - 1.0));
}
void main() {
  if (more.z < 0.004 || at.y < -50.0) discard;
  vec2 way = vec2(runs.x, -runs.y);
  float deep = more.z, speed = 0.5 + 1.6 * brown, a = drift(at.xz * 1.6, way, speed), b = drift(at.zx * 1.6 + 9.0, way.yx, speed);
  vec3 n = normalize(vec3((a - 0.5) * (0.35 + 0.5 * brown), 1.0, (b - 0.5) * (0.35 + 0.5 * brown))), to = normalize(eye - at);
  float grazing = 1.0 - max(dot(n, to), 0.0), mirrors = 0.03 + 0.82 * grazing * grazing * grazing * grazing;
  vec3 bounced = reflect(-to, n);
  bounced.y = abs(bounced.y);
  vec3 clear = vec3(0.085, 0.115, 0.075), mud = mix(vec3(0.23, 0.145, 0.075), vec3(0.33, 0.22, 0.12), a);
  vec3 body = mix(clear, mud, brown) * light(vec3(0.0, 1.0, 0.0), sunny);
  float foam = smoothstep(0.62, 0.95, drift(at.xz * 3.6, way, speed * 2.2)) * (0.10 + 0.42 * brown) * (0.4 + 1.2 * smoothstep(0.45, 0.7, noise(at.xz * 0.35 - way * time * 0.3))) + smoothstep(0.10, 0.02, deep) * 0.25;
  vec3 c = mix(body, skyAt(bounced) * 0.85, mirrors) + vec3(0.62, 0.55, 0.44) * foam * (0.4 + 0.6 * sunny) * mix(0.8, 0.5, gloom);
  float solid = clamp(mix(1.0 - exp(-deep * 2.6), 1.0 - exp(-deep * 14.0), brown) + foam * 0.4 + mirrors * 0.5, 0.0, 1.0) * smoothstep(0.0, 0.03, deep) * (1.0 - smoothstep(-1.5, 6.0, runs.z + (noise(at.xz * 0.6) - 0.5) * 4.0));
  colour = vec4(toned(hazed(c, at)), solid);
}`,
};

export const Thread = {
  vert: `${Head}
uniform mat4 view;
layout(location = 0) in vec3 place;
layout(location = 1) in vec2 cell;
out vec3 at;
out vec2 over;
void main() {
  at = place;
  over = cell;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
uniform float time, brown;
in vec3 at;
in vec2 over;
out vec4 colour;
void main() {
  vec3 to = normalize(eye - at);
  float edge = 1.0 - smoothstep(0.55, 1.0, abs(over.x)), white = smoothstep(0.55, 0.8, noise(vec2(over.x * 2.0, over.y * 0.8 - time * 2.0))) * clamp(over.y * 0.0 + 0.4 + 0.4 * brown, 0.0, 1.0), g = 1.0 - max(to.y, 0.0);
  vec3 c = mix(mix(vec3(0.09, 0.12, 0.09), vec3(0.28, 0.18, 0.10), brown) * light(vec3(0.0, 1.0, 0.0), 0.7), skyAt(vec3(-to.x, to.y, -to.z)), 0.06 + 0.5 * g * g * g) + white * 0.22;
  colour = vec4(toned(hazed(c, at)), edge * 0.9);
}`,
};

export const Sea = {
  vert: `${Head}
uniform mat4 view;
uniform vec4 lies;
layout(location = 0) in vec3 place;
out vec3 at;
void main() {
  at = vec3(lies.x + place.x * lies.z, 0.0, lies.y + place.z * lies.z);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Heights}
uniform float time, brown;
uniform vec4 mouth;
in vec3 at;
out vec4 colour;
void main() {
  vec2 p = vec2(at.x, -at.z), size = vec2(float(wide - 1) * metre);
  float deep = 60.0;
  if (p.x > 0.0 && p.y > 0.0 && p.x < size.x && p.y < size.y) {
    float rim = min(min(p.x, p.y), min(size.x - p.x, size.y - p.y));
    deep = mix(60.0, max(-highAt(p), 0.0), smoothstep(0.0, 130.0, rim));
  }
  float far = length(at - eye), calm = 1.0 / (1.0 + far * 0.012);
  vec2 q = at.xz * 0.35 + time * vec2(0.22, 0.13), r = at.xz * 0.9 - time * vec2(0.12, 0.3);
  vec3 n = normalize(vec3((cloudy(q) - 0.5) + (noise(r) - 0.5) * 0.4, 4.2 - 2.4 * calm, (cloudy(q + 40.0) - 0.5) + (noise(r + 9.0) - 0.5) * 0.4)), to = normalize(eye - at);
  float g = 1.0 - max(dot(n, to), 0.0), mirrors = 0.02 + 0.7 * g * g * g * g * g;
  vec3 back = reflect(-to, n);
  back.y = abs(back.y);
  vec3 water = mix(vec3(0.13, 0.42, 0.40), vec3(0.035, 0.20, 0.27), smoothstep(0.5, 5.0, deep));
  water = mix(water, vec3(0.012, 0.075, 0.14), smoothstep(4.0, 26.0, deep));
  vec2 from = p - mouth.xy, way = mouth.zw;
  float out1 = dot(from, way), side = abs(dot(from, vec2(-way.y, way.x)) - out1 * 0.18), ragged = cloudy(p / 9.0 + time * 0.04) * 16.0;
  float plume = brown * smoothstep(-4.0, 4.0, out1) * (1.0 - smoothstep(6.0 + out1 * 0.42, 15.0 + out1 * 0.6, side + ragged - 7.0)) * (1.0 - smoothstep(50.0, 150.0, out1 + ragged));
  water = mix(water, vec3(0.27, 0.19, 0.105), plume);
  float sparkle = pow(max(dot(back, Sun), 0.0), 220.0) * (1.0 - gloom);
  float line = smoothstep(0.34, 0.0, abs(deep - 0.16 - 0.12 * sin(time * 0.8 + noise(p / 14.0) * 9.0))) * smoothstep(0.42, 0.66, cloudy(p * 0.8 + time * 0.1));
  vec3 c = mix(water * light(vec3(0.0, 1.0, 0.0), 1.0) * 0.8, skyAt(back), mirrors) + vec3(1.0, 0.9, 0.7) * sparkle * 1.4 + line * 0.5;
  float solid = clamp(1.0 - exp(-deep * 0.55) + mirrors * 0.6 + line * 0.5 + plume * 0.75, 0.0, 1.0);
  colour = vec4(toned(hazed(c, at)), solid);
}`,
};

export const Tree = {
  vert: `${Head}${Heights}${Patch}
uniform mat4 view;
uniform float patches, reach;
layout(location = 0) in vec3 place;
layout(location = 1) in vec3 way;
layout(location = 2) in float kind;
layout(location = 3) in vec4 stand;
out vec3 at;
out vec3 up;
out vec3 tint;
void main() {
  vec2 p = stand.xy;
  float h = highAt(p), size = stand.z, turn = stand.w * 6.28;
  if (patches > 0.5) {
    float own = patched(ivec2((p - corner) / half1 + 0.5)).x;
    if (own > -900.0) h = own;
  }
  vec3 v = vec3(place.x * cos(turn) - place.z * sin(turn), place.y, place.x * sin(turn) + place.z * cos(turn));
  up = vec3(way.x * cos(turn) - way.z * sin(turn), way.y, way.x * sin(turn) + way.z * cos(turn));
  at = vec3(p.x, h - 0.15, -p.y) + v * size;
  tint = kind < 0.5 ? vec3(0.17, 0.125, 0.085) : mix(vec3(0.075, 0.145, 0.04), vec3(0.17, 0.235, 0.065), fract(stand.w * 7.3)) * (0.55 + 0.6 * clamp(place.y / 6.0, 0.0, 1.0));
  float gone = h < 1.4 ? 1.0 : 0.0;
  gl_Position = gone > 0.5 ? vec4(2.0, 2.0, 2.0, 1.0) : view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
in vec3 at;
in vec3 up;
in vec3 tint;
out vec4 colour;
void main() {
  float close = clamp(1.0 - length(at - eye) / 160.0, 0.0, 1.0);
  vec3 n = normalize(normalize(up) + (vec3(noise(at.xy * 3.1), noise(at.yz * 3.1), noise(at.zx * 3.1)) - 0.5) * 1.3 * close);
  vec3 c = tint * mix(1.0, 0.6 + 0.8 * noise(at.xy * 5.0 + at.z * 3.0), close) * light(n, 0.92);
  colour = vec4(toned(hazed(c, at)), 1.0);
}`,
};

export const Built = {
  vert: `${Head}
uniform mat4 view;
layout(location = 0) in vec3 place;
layout(location = 1) in vec3 way;
layout(location = 2) in vec3 paint;
out vec3 at;
out vec3 up;
out vec3 tint;
void main() {
  at = place;
  up = way;
  tint = paint;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
in vec3 at;
in vec3 up;
in vec3 tint;
out vec4 colour;
void main() {
  vec3 n = normalize(up);
  float grainy = noise(vec2(dot(at.xz, vec2(1.0, 0.7)) * 9.0, at.y * 14.0));
  colour = vec4(toned(hazed(tint * (0.8 + 0.4 * grainy) * light(n, 1.0), at)), 1.0);
}`,
};

export const Sky = {
  vert: `${Head}
out vec2 spot;
void main() {
  spot = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0);
  gl_Position = vec4(spot, 0.9999, 1.0);
}`,
  frag: `${Head}${Air}
uniform mat3 looks;
in vec2 spot;
out vec4 colour;
void main() {
  vec3 d = normalize(looks * vec3(spot, 1.0));
  vec3 c = skyAt(d);
  if (d.y > 0.02) {
    vec2 q = d.xz / (d.y + 0.12) * 1.5;
    float puffs = smoothstep(0.50, 0.75, cloudy(q)) * smoothstep(0.02, 0.2, d.y);
    c = mix(c, mix(vec3(0.80, 0.80, 0.79), vec3(0.33, 0.36, 0.38), gloom), puffs * 0.7);
  }
  colour = vec4(toned(c), 1.0);
}`,
};

export const Rain = {
  vert: Sky.vert,
  frag: `${Head}
uniform float time, falls, shape;
in vec2 spot;
out vec4 colour;
float grain(vec2 p) {
  uvec2 q = uvec2(ivec2(floor(p)) + 40000);
  uint h = q.x * 374761393u + q.y * 668265263u;
  h = (h ^ (h >> 13u)) * 1274126177u;
  return float((h ^ (h >> 16u)) & 65535u) / 65535.0;
}
void main() {
  float all = 0.0;
  for (int k = 0; k < 3; k++) {
    float s = 26.0 + 22.0 * float(k);
    vec2 p = vec2((spot.x * shape + spot.y * 0.10) * s, spot.y * s * 0.13);
    float lane = grain(vec2(floor(p.x), float(k) * 7.0)), y = p.y + time * (5.0 + lane * 3.0) + lane * 40.0, thin = 1.0 - smoothstep(0.0, 0.10, abs(fract(p.x) - 0.5)), f = fract(y);
    all += thin * smoothstep(0.0, 0.5, f) * (1.0 - smoothstep(0.5, 0.62, f)) * step(0.45, grain(vec2(floor(p.x), floor(y))));
  }
  colour = vec4(vec3(0.75, 0.8, 0.82), all * 0.20 * falls);
}`,
};
export const All = { Land, Bank, Stream, Thread, Sea, Tree, Built, Sky, Rain };
