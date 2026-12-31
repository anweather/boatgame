// The dam page's shaders (701): the castle page's air, sky, sea, plants and shade as they stand, and its own rock, fitted stone, still lake, stream and falling water. A stand-in for the game's own, which draws the same shapes.
import { All as Castle } from '../../castle-page/page/shaders.js';

const Head = Castle.Ground.vert.split('uniform')[0], Air = Castle.Built.frag.split('in vec3 at;')[0], GroundHead = Castle.Ground.frag.split('uniform sampler2D cover, cover2, normals;')[0], HighAt = GroundHead.slice(GroundHead.indexOf('uniform sampler2D ground;'), GroundHead.indexOf('float petals'));
const Ripple = `
vec2 ripple(vec2 q, float t) {
  vec2 a = q + vec2(t * 0.6, t * 0.35), b = q * 2.3 + vec2(-t * 0.5, t * 0.7), c = q * 5.1 + vec2(t * 0.9, -t * 0.6);
  return vec2(noise(a) - noise(a + vec2(0.3, 0.0)), noise(a) - noise(a + vec2(0.0, 0.3))) + 0.5 * vec2(noise(b) - noise(b + vec2(0.3, 0.0)), noise(b) - noise(b + vec2(0.0, 0.3))) + 0.3 * vec2(noise(c) - noise(c + vec2(0.3, 0.0)), noise(c) - noise(c + vec2(0.0, 0.3)));
}
`;
const Rock = `
vec3 rockOf(vec3 p, vec3 n, float far, out vec3 bent) {
  float close = clamp(1.0 - far / 40.0, 0.0, 1.0), nearer = clamp(1.3 - far / 260.0, 0.0, 1.0);
  vec2 side = abs(n.x) > abs(n.z) ? p.zy : p.xy, flat1 = p.xz;
  float upward = smoothstep(0.62, 0.86, n.y);
  vec2 q = mix(side, flat1, step(0.72, n.y));
  float lean = p.y + 0.21 * p.x + 0.13 * p.z + 3.4 * cloudy(p.xz / 31.0) + 1.3 * noise(q * 0.23), bed = lean / 3.7, row = floor(bed), in1 = fract(bed);
  float hard = grain(vec2(row, 8.0)), fine2 = lean / 0.62 + 0.6 * noise(q * 0.8), thin1 = fract(fine2), sheet1 = smoothstep(0.50, 0.68, noise(q * 0.13 + row * 5.1));
  vec3 c = mix(vec3(0.082, 0.078, 0.070), vec3(0.186, 0.168, 0.140), cloudy(q / 8.0 + row * 0.13)) * (0.74 + 0.48 * hard);
  c = mix(c, vec3(0.170, 0.118, 0.074), smoothstep(0.54, 0.80, cloudy(q / 5.1 + 60.0)) * 0.5);
  float broken = smoothstep(0.40, 0.58, noise(q * 0.17 + row * 3.7)), gap = smoothstep(0.0, 0.045 + far * 0.0004, in1);
  c *= mix(1.0, mix(0.70, 1.0, gap), nearer * broken * smoothstep(0.35, 0.6, noise(q * 0.9 + 12.0)));
  c *= mix(1.0, 0.72 + 0.34 * smoothstep(0.0, 0.25, thin1), nearer * sheet1);
  vec2 bentq = q + 1.5 * vec2(noise(q * 0.21), noise(q * 0.21 + 50.0)) + 0.2 * noise(q * 1.3);
  float slant = grain(vec2(row, 21.0)) * 1.1 - 0.55, crack1 = abs(fract(dot(bentq, vec2(1.0, slant)) / (3.1 + 3.4 * grain(vec2(row, 12.0))) + 5.0 * grain(vec2(row, 2.0))) - 0.5) * 2.0, crack = smoothstep(0.0, 0.030 + far * 0.0005, 1.0 - crack1), has = smoothstep(0.44, 0.56, noise(q * 0.29 + row * 9.1 + 40.0));
  c *= mix(1.0, mix(0.58, 1.0, crack), nearer * has * smoothstep(0.35, 0.6, noise(q * 0.7 + 32.0)));
  float stain = smoothstep(0.50, 0.76, cloudy(vec2(q.x * 0.33 + q.y * 0.08, q.y * 0.12) + 3.0));
  c = mix(c, vec3(0.040, 0.040, 0.037), stain * 0.6 * (1.0 - upward));
  c *= mix(1.0, 0.72 + 0.56 * (noise(q * 7.0) * 0.5 + noise(q * 31.0) * 0.5), close);
  float crust = smoothstep(0.48, 0.92, noise(q * 1.9 + 2.0 * noise(q * 0.7)) + 0.5 * (noise(q * 8.0) * 0.6 + noise(q * 21.0) * 0.4 - 0.5));
  c = mix(c, vec3(0.235, 0.240, 0.198), crust * 0.32);
  vec2 e = vec2(noise(q * 0.9) - noise(q * 0.9 + vec2(0.35, 0.0)), noise(q * 0.9) - noise(q * 0.9 + vec2(0.0, 0.35))) * 0.16 + vec2(noise(q * 4.3) - noise(q * 4.3 + vec2(0.35, 0.0)), noise(q * 4.3) - noise(q * 4.3 + vec2(0.0, 0.35))) * 0.30 * close;
  float edge = (smoothstep(0.75, 1.0, in1) - smoothstep(0.12, 0.0, in1)) * 0.5 * broken;
  bent = normalize(n + (abs(n.x) > abs(n.z) ? vec3(0.0, e.y + edge, e.x) : vec3(e.x, e.y + edge, 0.0)) * nearer * (1.0 - 0.5 * upward));
  return c;
}
`;

export const Ground = {
  vert: Castle.Ground.vert,
  frag: `${GroundHead}${Rock}
uniform sampler2D cover, cover2, normals;
uniform float level, dusty;
in vec3 at;
out vec4 colour;
void main() {
  vec2 p = at.xz, uv = (p + half1 + 0.5) / (2.0 * half1 + 1.0);
  vec3 n = normalize(texture(normals, uv).xyz * 2.0 - 1.0);
  vec4 k = texture(cover, uv), m = texture(cover2, uv);
  float far = length(at - eye), close = clamp(1.0 - far / 45.0, 0.0, 1.0), big = cloudy(p / 41.0), mid = cloudy(p / 6.0), fine = mix(0.5, cloudy(p * 1.9), clamp(1.0 - far / 260.0, 0.0, 1.0)), tiny = mix(0.5, noise(p * 17.0) * 0.6 + noise(p * 43.0) * 0.4, close);
  float steep = 1.0 - n.y, clump = cloudy(p / 1.7 + 3.0), blade = mix(0.5, noise(vec2(p.x * 9.0 + p.y * 3.0, p.y * 27.0 - p.x * 5.0)), close);
  vec3 grass = mix(vec3(0.042, 0.066, 0.021), vec3(0.115, 0.128, 0.046), clamp(big * 0.8 + (mid - 0.5) * 0.9, 0.0, 1.0)) * (0.66 + 0.36 * fine + 0.40 * (blade - 0.4));
  grass = mix(grass, vec3(0.170, 0.148, 0.078) * (0.7 + 0.5 * blade), smoothstep(0.50, 0.74, cloudy(p / 3.1 + 40.0)) * 0.6) * mix(0.62, 1.12, smoothstep(0.30, 0.60, clump));
  vec3 litter = mix(vec3(0.060, 0.044, 0.028), vec3(0.135, 0.100, 0.062), fine) * (0.6 + 0.8 * tiny);
  litter = mix(litter, vec3(0.036, 0.060, 0.018) * (0.7 + 0.8 * blade), smoothstep(0.42, 0.62, mid * 0.6 + clump * 0.4) * 0.8);
  vec3 c = mix(grass, litter, clamp(k.g * 1.25 - 0.1 + (mid - 0.5) * 0.35, 0.0, 1.0)), bent;
  vec3 rock = rockOf(at, n, far, bent);
  vec3 moss1 = mix(vec3(0.056, 0.072, 0.026), vec3(0.140, 0.138, 0.060), fine);
  rock = mix(rock, moss1 * (0.6 + 0.8 * tiny), smoothstep(0.48, 0.66, cloudy(p / 2.3 + 9.0)) * smoothstep(0.66, 0.90, n.y) * 0.8);
  float bare = smoothstep(0.22, 0.36, steep + (mid - 0.5) * 0.24 + (clump - 0.5) * 0.12);
  c = mix(c, rock, bare);
  n = normalize(mix(n, bent, bare));
  vec2 q3 = p + 0.10 * vec2(noise(p * 5.0), noise(p * 5.0 + 30.0));
  vec4 g2 = pebbled(q3 * 8.5, 0.95), g3 = pebbled(q3 * 3.3 + 30.0, 0.95);
  float big2 = step(0.70, g3.w) * smoothstep(0.02, 0.12, g3.z), edge2 = mix(g2.z, g3.z, big2), which = mix(g2.w, fract(g3.w * 9.0), big2);
  float dome2 = clamp(1.0 - 1.5 * dot(mix(g2.xy, g3.xy, big2), mix(g2.xy, g3.xy, big2)), 0.0, 1.0);
  vec3 stones = mix(vec3(0.110, 0.104, 0.092), vec3(0.285, 0.262, 0.222), which) * mix(0.52, 1.0, smoothstep(0.0, 0.30, edge2)) * (0.62 + 0.44 * dome2) * (0.8 + 0.4 * tiny);
  stones = mix(vec3(0.165, 0.152, 0.127) * (0.72 + 0.56 * fine), stones, clamp(1.3 - far / 17.0, 0.0, 1.0));
  vec3 sand = mix(vec3(0.30, 0.268, 0.205), vec3(0.42, 0.38, 0.30), fine) * (0.86 + 0.24 * tiny);
  c = mix(c, mix(sand * 0.8, stones, smoothstep(0.42, 0.62, cloudy(p / 7.0 + 14.0))), k.b * (1.0 - bare * 0.7));
  c = mix(c, stones, smoothstep(0.30, 0.85, m.g + (mid - 0.5) * 0.9 + (clump - 0.5) * 0.5) * (1.0 - bare * 0.8));
  float inLake = smoothstep(0.35, 0.65, m.a), ring = at.y + 0.35 * (noise(p * 0.21) - 0.5);
  if (inLake > 0.0) {
    float below = smoothstep(30.45, 30.15, ring), old = smoothstep(32.2, 31.7, ring) * (1.0 - below), lines = 0.5 + 0.5 * sin(ring * 9.0 + 1.2 * noise(p * 0.4)), dusk1 = smoothstep(29.6, 23.0, ring);
    vec3 pale = mix(rock * 2.0 + 0.05, vec3(0.27, 0.255, 0.215), 0.55) * (0.74 + 0.22 * lines * nearly(far) + 0.2 * (tiny - 0.5));
    vec2 dry = p * 2.3 + 0.5 * vec2(noise(p * 1.7), noise(p * 1.7 + 30.0));
    float cracked = mix(1.0, pebbled(dry, 0.95).z, smoothstep(0.42, 0.62, cloudy(p / 9.0 + 50.0)) * clamp(1.3 - far / 45.0, 0.0, 1.0));
    vec3 silt = mix(vec3(0.150, 0.136, 0.104), vec3(0.232, 0.212, 0.164), fine) * (0.9 + 0.2 * tiny) * mix(0.66, 1.0, smoothstep(0.0, 0.07, cracked)) * (0.82 + 0.36 * cloudy(p / 3.3 + 70.0)) * mix(1.0, 0.88 + 0.12 * lines, nearly(far));
    float weed = smoothstep(0.40, 0.72, cloudy(p / 5.3 + 90.0) + 0.24 * (tiny - 0.5)) * smoothstep(30.0, 26.5, ring), damp = smoothstep(0.46, 0.66, cloudy(p / 11.0 + 33.0) * 0.8 + 0.2 * smoothstep(27.0, 24.5, ring));
    silt = mix(silt, mix(vec3(0.052, 0.058, 0.026), vec3(0.120, 0.115, 0.055), tiny), weed * 0.8) * mix(1.0, 0.55, damp);
    vec3 drowned = mix(pale * 0.86, silt, clamp(dusk1 * 1.4 + 0.35, 0.0, 1.0) * (1.0 - bare * 0.7));
    c = mix(c, pale, inLake * old * 0.75);
    c = mix(c, drowned, inLake * below);
    c *= mix(1.0, 0.50, inLake * smoothstep(level + 1.3, level + 0.10, ring) * below);
  }
  vec3 way = mix(vec3(0.170, 0.138, 0.096), vec3(0.255, 0.214, 0.155), fine) * (0.80 + 0.28 * tiny);
  way = mix(way, stones * 1.1, smoothstep(0.42, 0.60, cloudy(p * 0.9 + 60.0)) * 0.75);
  way *= 0.86;
  if (inLake > 0.5 && at.y < 32.0) { vec4 g4 = pebbled(q3 * 2.7 + 11.0, 0.9); way = mix(vec3(0.120, 0.113, 0.090), vec3(0.220, 0.206, 0.166), g4.w) * mix(0.76, 1.0, smoothstep(0.02, 0.24, g4.z)) * (0.7 + 0.6 * tiny) * (0.6 + 0.8 * mid); }
  float edge = k.r + (mid - 0.5) * 0.5 + (clump - 0.5) * 0.5 + (tiny - 0.5) * 0.45 * close;
  c = mix(c, way, smoothstep(0.35, 0.80, edge) * (inLake > 0.5 && at.y < 32.0 ? 0.75 : 1.0));
  float wet = smoothstep(sea + 0.55, sea + 0.05, at.y + (noise(p * 0.35) - 0.5) * 0.25);
  c *= mix(1.0, 0.56, wet);
  vec2 q = p * 5.0;
  n = normalize(n + vec3(noise(q) - noise(q + vec2(0.4, 0.0)), 0.0, noise(q) - noise(q + vec2(0.0, 0.4))) * 0.5 * close);
  vec3 lit = c * lightOn(at, n, clamp(1.0 - k.g * 0.20, 0.4, 1.0));
  colour = vec4(toned(hazed(lit, at)), 1.0);
}`.replace('void main() {', 'float nearly(float far) { return clamp(1.0 - far / 220.0, 0.0, 1.0); }\nvoid main() {'),
};

const BuiltIn = Castle.Built.frag.slice(0, Castle.Built.frag.lastIndexOf('void main()'));
export const Built = {
  vert: Castle.Built.vert.replace('at = middle.xyz + place.xyz / middle.w;', 'vec3 own1 = place.xyz / middle.w + middle.xyz;\n  at = moved + vec3(dot(own1, spunX), dot(own1, spunY), dot(own1, spunZ));').replace('up = facing.xyz;', 'up = vec3(dot(facing.xyz, spunX), dot(facing.xyz, spunY), dot(facing.xyz, spunZ));').replace('uniform vec4 middle;', 'uniform vec4 middle;\nuniform vec3 moved, spunX, spunY, spunZ;'),
  frag: `${BuiltIn}${Rock}
uniform float level;
void main() {
  vec3 n = normalize(up), c = own, gives = vec3(0.0), way = normalize(at - eye);
  float shine = 0.0, sky = open, far = length(at - eye), close = clamp(1.0 - far / 40.0, 0.0, 1.0), nearer = clamp(1.0 - far / 170.0, 0.0, 1.0);
  bool block = stuff == 23 || stuff == 18;
  float soaked = stuff == 18 ? 1.0 : smoothstep(0.98, 1.16, own.g / max(own.r, 0.001));
  if (block) {
    vec2 q = abs(n.y) > 0.7 ? at.xz : abs(n.x) > abs(n.z) ? vec2(at.z + 7.0, at.y) : at.xy;
    float grainy = cloudy(q * 1.3 + own.r * 91.0), rough1 = noise(q * 9.0) * 0.6 + noise(q * 27.0) * 0.4;
    c *= 0.70 + 0.62 * grainy;
    c *= mix(1.0, 0.74 + 0.52 * rough1, close);
    vec2 pit = q * 13.0;
    c *= mix(1.0, 0.88 + 0.12 * smoothstep(0.10, 0.30, noise(pit)), close);
    float torn1 = noise(q * 11.0) * 0.6 + noise(q * 29.0) * 0.4, run1 = smoothstep(0.44, 0.80, cloudy(vec2(q.x * 1.35, q.y * 0.10) + 8.0) + 0.10 * (torn1 - 0.5)), crust = smoothstep(0.56, 0.86, noise(q * 2.7 + 2.0 * noise(q * 0.9)) + 0.45 * (torn1 - 0.5));
    c = mix(c, c * vec3(0.42, 0.41, 0.38), run1 * 0.62 * step(abs(n.y), 0.7));
    c = mix(c, c * 1.25 + 0.05, crust * 0.5 * (1.0 - 0.85 * soaked));
    float grown = smoothstep(0.46, 0.82, cloudy(q * 0.62 + 31.0) + 0.30 * (torn1 - 0.5) + (n.y > 0.5 ? 0.16 : 0.0) + 0.13 * soaked);
    c = mix(c, mix(vec3(0.050, 0.070, 0.022), vec3(0.115, 0.130, 0.045), rough1) * (1.0 - 0.1 * soaked), grown * (n.y > 0.5 ? 0.85 : 0.55));
    n = normalize(n + (vec3(noise(q * 3.1), noise(q * 3.1 + 17.0), noise(q * 3.1 + 41.0)) - 0.5) * 0.42 * nearer + (vec3(noise(q * 14.0), noise(q * 14.0 + 17.0), noise(q * 14.0 + 41.0)) - 0.5) * 0.5 * close);
    shine = 0.35 * soaked;
  } else if (stuff == 16) {
    vec3 bent;
    c = rockOf(at, n, far, bent) * (0.55 + own.r * 2.2);
    c = mix(c, mix(vec3(0.056, 0.072, 0.026), vec3(0.140, 0.138, 0.060), noise(at.xz * 3.0)) * (0.6 + 0.8 * noise(at.xz * 19.0)), smoothstep(0.44, 0.70, cloudy(at.xz / 2.3 + 9.0)) * smoothstep(0.55, 0.90, n.y) * 0.85);
    n = bent;
  } else if (stuff == 21) {
    float high = 0.235, v = uv.y + 0.05 * noise(uv * 1.9), row = floor(v / high), in1 = fract(v / high), wide = 0.42 + 0.45 * grain(vec2(row, 5.0)), u = uv.x / wide + grain(vec2(row, 9.0)) * 7.0 + 0.12 * noise(uv * 3.0), cell = floor(u), in2 = fract(u), which = grain(vec2(cell, row)), low1 = min(in1, 1.0 - in1) * high, side1 = min(in2, 1.0 - in2) * wide, edge1 = min(low1, side1) - 0.014 * noise(uv * 17.0), fade = clamp(1.0 - far / 70.0, 0.0, 1.0);
    c *= mix(0.80, mix(0.50, 0.98, smoothstep(0.0, 0.030, edge1)), fade) * (0.78 + 0.42 * mix(0.5, which, fade)) * (0.74 + 0.5 * cloudy(uv * 1.7)) * mix(1.0, 0.76 + 0.48 * noise(uv * 23.0), close);
    c = mix(c, vec3(0.10, 0.105, 0.05) * (0.6 + 0.8 * noise(uv * 15.0)), smoothstep(0.50, 0.85, cloudy(uv * 0.8 + 13.0) + 0.2 * noise(uv * 12.0) - 0.05) * 0.55);
    n = bumped(n, at, uv, (vec2(in2 < 0.5 ? -1.0 : 1.0, in1 < 0.5 ? -1.0 : 1.0) * vec2(smoothstep(0.05, 0.0, side1), smoothstep(0.05, 0.0, low1)) * 0.6 + (vec2(noise(uv * 8.0), noise(uv * 8.0 + 31.0)) - 0.5) * 0.7 * close) * fade);
  } else stuffed(stuff, uv, far, c, n, shine, gives, sky, at);
  bool lake = at.z > -119.0 && abs(at.x) < 110.0;
  if (lake && at.y < 30.4) {
    float below = smoothstep(30.4, 30.0, at.y), slime = noise(at.xz * 3.0 + at.y);
    c = mix(c, mix(vec3(0.21, 0.195, 0.145), vec3(0.32, 0.30, 0.235), slime) * (0.55 + 0.6 * dot(c, vec3(1.2))), below * 0.62 * (0.7 + 0.3 * max(n.y, 0.0)));
    c *= mix(1.0, 0.52, smoothstep(level + 1.0, level + 0.05, at.y));
  }
  vec3 lit = c * lightOn(at, n, sky);
  if (shine > 0.0) {
    vec3 back = reflect(way, n);
    float edge = pow(1.0 - max(dot(-way, n), 0.0), 4.0);
    lit += skyAt(vec3(back.x, abs(back.y), back.z)) * sky * (0.03 + 0.3 * edge) * min(shine, 1.0) + sunColour * pow(max(dot(back, sun), 0.0), 40.0) * shine * 0.25 * sunlit(at, n);
  }
  colour = vec4(toned(hazed(lit + gives, at)), 1.0);
}`,
};

const Screen = `${Head}
void main() { gl_Position = vec4(float(gl_VertexID & 1) * 4.0 - 1.0, float(gl_VertexID >> 1) * 4.0 - 1.0, 0.0, 1.0); }`;
export const Laid = {
  vert: Screen,
  frag: `${Head}
uniform sampler2D drawn, deeps;
out vec4 colour;
void main() {
  ivec2 p = ivec2(gl_FragCoord.xy);
  colour = vec4(texelFetch(drawn, p, 0).rgb, 1.0);
  gl_FragDepth = texelFetch(deeps, p, 0).r;
}`,
};

const Seen = `
uniform sampler2D drawn, deeps, mirror;
uniform vec2 dots, clips;
uniform vec3 forward;
uniform float level, mirrored;
float farOf(vec2 uv) { float z = texture(deeps, uv).r * 2.0 - 1.0; return 2.0 * clips.x * clips.y / (clips.y + clips.x - z * (clips.y - clips.x)); }
vec3 raw(vec3 c) { vec3 x = pow(clamp(c, 0.0, 0.995), vec3(2.2)); return max((-0.59 * x + 0.03 - sqrt(max(vec3(0.0), (0.59 * x - 0.03) * (0.59 * x - 0.03) - 4.0 * (2.43 * x - 2.51) * 0.14 * x))) / (2.0 * (2.43 * x - 2.51)), vec3(0.0)) / exposed; }
vec3 through(vec3 at, vec3 way, vec2 bend, vec3 loses, vec3 body, out float deep) {
  vec2 uv = gl_FragCoord.xy / dots;
  float along = max(dot(way, forward), 0.05), here = length(at - eye), there = farOf(uv) / along;
  deep = max(there - here, 0.0);
  vec2 to = clamp(uv + bend * min(deep, 2.0) / (1.0 + here * 0.12), vec2(0.001), vec2(0.999));
  float bentTo = farOf(to) / along - here;
  if (bentTo < 0.05) { to = uv; bentTo = deep; }
  float slant = max(-way.y, 0.02), inside = sqrt(1.0 - (1.0 - slant * slant) / 1.77), path = min(bentTo * slant / inside, 60.0);
  vec3 kept = exp(-loses * path * 1.35);
  deep = bentTo * slant;
  return raw(texture(drawn, to).rgb) * kept + body * (1.0 - kept);
}
`;

export const Lake = {
  vert: `${Head}
layout(location = 0) in vec2 place;
uniform mat4 view;
uniform float level;
out vec3 at;
void main() { at = vec3(place.x, level, place.y); gl_Position = view * vec4(at, 1.0); }`,
  frag: `${Air}${Ripple}${Seen}
uniform float stirred;
uniform vec4 boat;
in vec3 at;
out vec4 colour;
void main() {
  vec2 fromBow = at.xz - vec2(0.0, -193.0);
  bool outside = dot(fromBow, fromBow) < 76.4 * 76.4;
  if (outside) discard;
  vec3 way = normalize(at - eye);
  float far = length(at - eye), calm = smoothstep(0.42, 0.70, noise(at.xz * 0.021 + time * 0.012) * 0.65 + noise(at.xz * 0.06 - time * 0.01) * 0.35);
  vec2 r = ripple(at.xz * 1.7, time * 0.5) * (0.006 + 0.034 * calm * stirred) / (1.0 + far * 0.010);
  vec2 d = at.xz - boat.xy;
  float off = length(d);
  r += d / max(off, 0.1) * sin(off * 5.0 - time * 4.0) * 0.05 * boat.z * exp(-off * 0.35);
  vec2 k2 = at.xz - vec2(36.0, 58.0);
  r += normalize(k2 + 0.01) * sin(length(k2) * 1.6 - time * 1.5) * 0.02 * exp(-length(k2) * 0.10);
  vec3 n = normalize(vec3(r.x, 1.0, r.y)), back = reflect(way, n);
  back.y = abs(back.y);
  float edge = 0.02 + 0.98 * pow(1.0 - max(dot(-way, n), 0.0), 5.0), deep;
  float light1 = dot(sunColour, vec3(0.33)) * max(sun.y, 0.05) + dot(fromSky, vec3(0.33));
  vec3 body = vec3(0.0062, 0.0135, 0.0105) * light1, seen1 = through(at, way, r * 1.4, vec3(0.50, 0.27, 0.36), body, deep);
  vec3 there = skyAt(back);
  if (mirrored > 0.5) there = raw(texture(mirror, clamp(gl_FragCoord.xy / dots + r * vec2(1.4, 2.6), vec2(0.002), vec2(0.998))).rgb);
  else there *= mix(vec3(0.42, 0.44, 0.40), vec3(1.0), smoothstep(0.10, 0.42, back.y));
  vec3 c = mix(seen1, there, edge);
  c += sunColour * pow(max(dot(back, sun), 0.0), 700.0) * 2.5 * sunlit(at, vec3(0.0, 1.0, 0.0));
  vec2 g = at.xz * vec2(1.0, 1.0);
  float litter = smoothstep(0.35, 0.05, deep) * smoothstep(0.55, 0.75, noise(g * 3.0) * 0.6 + noise(g * 9.0) * 0.4);
  c = mix(c, vec3(0.20, 0.18, 0.13) * light1, litter * 0.5);
  vec3 haze1 = hazed(c, at);
  colour = vec4(toned(haze1), smoothstep(0.0, 0.06, deep));
}`,
};

export const Stream = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec2 lies;
uniform mat4 view;
uniform float flood;
out vec3 at;
out vec2 uv;
void main() {
  at = vec3(place.x, max(place.y + 0.45 + flood, 0.0), place.z);
  uv = lies;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Air}${Ripple}${Seen}
uniform float flood, much, spilt;
uniform vec4 lands[2];
in vec3 at;
in vec2 uv;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye);
  float far = length(at - eye), rush = clamp(flood / 1.75, 0.0, 1.0), pace = mix(1.1, 3.6, rush), inPool = smoothstep(6.0, -2.0, uv.y);
  float t0 = fract(time * 0.25), t1 = fract(time * 0.25 + 0.5), blend = abs(t0 * 2.0 - 1.0);
  vec2 runs = vec2(uv.x, uv.y), a = runs - vec2(0.0, pace * t0 * 4.0), b = runs - vec2(0.0, pace * t1 * 4.0) + 17.0;
  if (inPool > 0.5) { a = at.xz * 0.9 + 3.0; b = at.zx * 0.9; }
  vec2 r = mix(ripple(a * vec2(1.7, 0.9), time * 1.2), ripple(b * vec2(1.7, 0.9), time * 1.2), blend) * mix(0.10, 0.34, rush) * (1.0 - 0.72 * inPool * (1.0 - 0.7 * clamp(much * 2.0, 0.0, 1.0)));
  vec3 n = normalize(vec3(r.x, 1.0, r.y)), back = reflect(way, n);
  back.y = abs(back.y);
  float edge = 0.02 + 0.98 * pow(1.0 - max(dot(-way, n), 0.0), 5.0), deep, light1 = dot(sunColour, vec3(0.33)) * max(sun.y, 0.05) + dot(fromSky, vec3(0.33));
  vec3 seen1 = through(at, way, r * 0.6, mix(vec3(0.55, 0.24, 0.27), vec3(1.0, 0.62, 0.62), rush), mix(vec3(0.010, 0.032, 0.026), vec3(0.075, 0.100, 0.082), rush) * light1, deep);
  float hit = 0.0;
  for (int k = 0; k < 2; k++) { float d = length(at.xz - lands[k].xy); hit = max(hit, much * smoothstep(lands[k].z, lands[k].z * 0.2, d)); }
  float foot = spilt * smoothstep(9.0, 1.5, length(at.xz - vec2(16.0, -151.0)));
  hit = max(hit, foot);
  float lace1 = mix(noise(a * vec2(2.1, 0.8)), noise(b * vec2(2.1, 0.8)), blend) * 0.55 + mix(noise(a * vec2(6.0, 2.6)), noise(b * vec2(6.0, 2.6)), blend) * 0.45;
  float boil = noise(at.xz * 1.9 + vec2(time * 0.9, -time * 0.7)) * 0.55 + noise(at.xz * 5.3 - vec2(time * 1.3, time * 0.4)) * 0.45, fizz = noise(at.xz * 13.0 + vec2(time * 2.1, -time * 1.4)) * 0.6 + noise(at.xz * 29.0 - vec2(time * 2.0, time)) * 0.4, white = smoothstep(0.98 - 0.80 * hit, 1.36 - 0.55 * hit, boil + 0.35 * hit + 0.42 * (fizz - 0.5));
  white = max(white, smoothstep(0.76 - 0.20 * rush, 1.04 - 0.16 * rush, lace1 + 0.34 * (fizz - 0.5) + 0.10 * smoothstep(0.7, 0.1, deep)) * (1.0 - inPool) * 0.85);
  white = max(white, smoothstep(0.10, 0.01, deep) * smoothstep(0.45, 0.7, lace1) * 0.4 * (1.0 - inPool));
  vec3 c = mix(seen1, mix(vec3(0.115, 0.108, 0.094) * light1, skyAt(back), smoothstep(0.12, 0.60, back.y)) * 0.8, edge * 0.85);
  c = mix(c, vec3(0.76, 0.80, 0.79) * lightOn(at, vec3(0.0, 1.0, 0.0), 1.0) * (0.44 + 0.30 * fizz + 0.10 * boil), clamp(white, 0.0, 1.0) * 0.9);
  colour = vec4(toned(hazed(c, at)), smoothstep(0.0, 0.10, deep) * smoothstep(-250.0, -238.0, at.z));
}`,
};

const Torn = `
vec2 torn(vec2 q, float age) {
  float wide = noise(vec2(q.x * 0.9, q.y * 1.1)) * 0.5 + noise(vec2(q.x * 2.6 + 9.0, q.y * 2.4)) * 0.5, fine1 = noise(vec2(q.x * 7.0, q.y * 5.0)) * 0.5 + noise(vec2(q.x * 17.0 + 5.0, q.y * 11.0)) * 0.5;
  float body = wide * 0.62 + fine1 * 0.38;
  return vec2(body, fine1);
}
`;

export const Jet = {
  vert: `${Head}
layout(location = 0) in vec3 place;
uniform mat4 view;
uniform vec4 from, out1;
uniform float lands, much, time, layer;
out vec3 at;
out vec2 q;
out vec2 edge;
out float age;
void main() {
  float end = sqrt(max(2.0 * (from.y - lands) / 9.81, 0.01)), t = place.y * end, grow = 1.0 + 0.10 * t + 0.05 * layer * t, w = place.x * from.w * grow * mix(0.10, 1.0, smoothstep(0.0, 0.25, much));
  vec3 way = vec3(out1.x, 0.0, out1.z), side = vec3(-out1.z, 0.0, out1.x);
  float wave = 0.16 * t * sin(place.x * 5.0 + layer * 2.0 + 3.0 * sin((time - t) * 3.1 + layer)), speed = out1.w * (1.0 - 0.045 * layer) - 0.5 * abs(place.x) * out1.w * 0.12;
  at = from.xyz + way * (speed * t + wave) + side * w - vec3(0.0, 4.905 * t * t, 0.0);
  at.y += (1.0 - 0.5 * layer) * 0.42 * much * (1.0 - 0.6 * place.y);
  age = t;
  q = vec2(place.x * from.w + layer * 11.0, (time - t) * 2.6 + layer * 5.0);
  edge = vec2(place.x, place.y);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Air}${Torn}
uniform float much, layer;
in vec3 at;
in vec2 q, edge;
in float age;
out vec4 colour;
void main() {
  vec2 b = torn(q, age);
  float falls = smoothstep(0.0, 1.3, age), side = 1.0 - pow(abs(edge.x), mix(9.0, 3.0, falls)), thick = b.x * side + 0.30 * much - 0.34 * falls * (0.6 + 0.2 * layer) - 0.06 * layer;
  float a = smoothstep(0.20, 0.44, thick) * smoothstep(0.0, 0.10, 1.0 - abs(edge.x)) * mix(1.0, 0.8, falls);
  vec3 way = normalize(at - eye);
  float glow1 = pow(max(dot(way, sun), 0.0), 4.0), white = mix(0.30, 0.92, smoothstep(0.05, 0.75, age + 0.5 * b.y));
  vec3 lit = lightOn(at, normalize(vec3(-way.x, 0.6, -way.z)), 1.0) + sunColour * glow1 * 0.8;
  vec3 c = mix(vec3(0.10, 0.17, 0.15), vec3(0.84, 0.87, 0.87), white * (0.55 + 0.6 * b.y)) * lit * (0.62 + 0.42 * b.x);
  colour = vec4(toned(hazed(c, at)), clamp(a * mix(0.75, 0.94, white), 0.0, 1.0));
}`,
};

export const Steps = {
  vert: `${Head}
layout(location = 0) in vec3 place;
layout(location = 1) in vec4 lies;
uniform mat4 view;
uniform float spilt;
out vec3 at;
out vec4 on;
void main() {
  at = place + vec3(0.0, spilt * (lies.w > 0.5 ? 0.30 * (1.0 - lies.z) : 0.34), 0.0);
  on = lies;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Air}${Torn}
uniform float spilt;
in vec3 at;
in vec4 on;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye), lit = lightOn(at, vec3(0.0, 1.0, 0.0), 1.0);
  bool falls = on.w > 0.5;
  float t = falls ? sqrt(max(on.z, 0.0)) * 0.67 : on.z * 1.1, speed = falls ? 1.0 : 1.0;
  vec2 b = torn(vec2(on.x + floor(on.y) * 3.7, (time * speed - t) * (falls ? 2.4 : 1.6) + on.y), t);
  float a, white;
  if (falls) {
    float strand = noise(vec2(on.x * 1.3 + floor(on.y) * 9.0, on.y)) * 0.6 + noise(vec2(on.x * 4.1, on.y * 3.0 + time * 0.3)) * 0.4;
    a = smoothstep(0.34, 0.60, b.x * 0.75 + 0.45 * strand + 0.16 * spilt - 0.16 * on.z);
    white = mix(0.12, 0.90, smoothstep(0.05, 0.75, on.z + 0.7 * (b.y - 0.35)));
  } else {
    white = smoothstep(0.55, 0.10, on.z + 0.7 * (b.y - 0.5)) * 0.8 + 0.3 * smoothstep(0.56, 0.8, b.y);
    a = mix(0.40, 0.92, white);
  }
  a *= smoothstep(0.02, 0.14, spilt);
  vec3 c = mix(vec3(0.07, 0.12, 0.105), vec3(0.84, 0.87, 0.87), clamp(white * (0.55 + 0.6 * b.y), 0.0, 1.0)) * lit * (0.70 + 0.35 * b.x);
  if (!falls) c = mix(c, skyAt(vec3(way.x, abs(way.y), way.z)), 0.18 * (1.0 - white));
  colour = vec4(toned(hazed(c, at)), clamp(a, 0.0, 0.97));
}`,
};

export const Spray = {
  vert: `${Head}
layout(location = 0) in vec4 root;
uniform mat4 view;
uniform vec3 right, upward;
uniform vec4 from[4];
uniform float time;
out vec2 uv;
out vec3 at;
out float thin;
void main() {
  int k = int(root.w * 3.999);
  vec4 f = from[k];
  float life = fract(time * (0.16 + 0.10 * root.x) + root.y), a = root.z * 6.283, wide = f.w * (0.5 + 1.3 * root.x);
  vec2 c = vec2(float(gl_VertexID & 1) * 2.0 - 1.0, float(gl_VertexID >> 1) * 2.0 - 1.0);
  uv = c + root.xy * 7.0;
  vec3 p = f.xyz + vec3(cos(a), 0.0, sin(a)) * wide * (0.35 + 0.9 * life) + vec3(0.3, 1.0, -0.8) * life * f.w * (0.5 + 0.9 * root.z);
  float size = f.w * (0.30 + 0.85 * life);
  thin = sin(life * 3.1416) * step(0.25, f.w);
  uv = c;
  at = p + (right * c.x + upward * c.y) * size;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Air}
in vec2 uv;
in vec3 at;
in float thin;
out vec4 colour;
void main() {
  float r = 1.0 - smoothstep(0.15, 1.0, length(uv)), puff = noise(at.xy * 0.8 + at.z * 0.7) * 0.6 + noise(at.xy * 2.1 - at.z) * 0.4;
  vec3 way = normalize(at - eye), c = vec3(0.80, 0.83, 0.84) * (mix(fromGround, fromSky, 0.75) + sunColour * (0.22 + 0.6 * pow(max(dot(way, sun), 0.0), 3.0)) * sunlit(at, vec3(0.0, 1.0, 0.0)));
  colour = vec4(toned(hazed(c, at)), r * thin * puff * 0.17);
}`,
};

export const Bird = {
  vert: `${Head}
layout(location = 0) in vec3 place;
layout(location = 1) in vec4 root;
uniform mat4 view;
uniform float time, roused;
out vec3 at;
void main() {
  float t = roused * (0.8 + 0.4 * root.x), a = root.y * 6.283 + t * (0.32 + 0.2 * root.z), r = 6.0 + min(t, 24.0) * (1.1 + root.w), h = 12.0 + min(t, 20.0) * (1.6 + root.x);
  vec3 way = vec3(-sin(a), 0.0, cos(a)), side = vec3(cos(a), 0.0, sin(a));
  float beat = sin(time * (9.0 + 3.0 * root.z) + root.x * 40.0) * 0.32;
  at = vec3(0.0, h, -150.0) + side * r + way * place.z + side * place.x + vec3(0.0, abs(place.x) * beat, 0.0);
  gl_Position = roused > 0.0 && roused < 60.0 ? view * vec4(at, 1.0) : vec4(0.0, 0.0, 2.0, 1.0);
}`,
  frag: `${Air}
in vec3 at;
out vec4 colour;
void main() { colour = vec4(toned(hazed(vec3(0.06, 0.058, 0.055) * (fromSky + sunColour * 0.3), at)), 1.0); }`,
};

const { Plant, Folk, ShadeFolk, ShadePlant, ShadeGround, Sea, Sky, Blade } = Castle;
export const ShadeBuilt = { vert: Built.vert, frag: Castle.ShadeBuilt.frag };
export const All = { Folk, ShadeFolk, Ground, Built, Plant, Sea, Sky, Blade, ShadeGround, ShadeBuilt, ShadePlant, Laid, Lake, Stream, Jet, Steps, Spray, Bird };
