// The stone's own patterns, made once when the page opens and laid on the rock in the world's metres: hollows the current left with their steep wall upstream, faces of broken rock with hard edges, and the grain with its pits, cracks and white veins. Each keeps its slope in red and green, its height in blue and its paint in the last.
import { linked, program, told } from '../walk/gl.js';

const vert = `
out vec2 uv;
void main() {
  uv = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2);
  gl_Position = vec4(uv * 2.0 - 1.0, 0.0, 1.0);
}`;

const chance = `
in vec2 uv;
out vec4 colour;
uvec2 mixed(ivec2 p, int salt) {
  uvec2 v = uvec2(p) * uvec2(1597334677u, 3812015801u) + uint(salt) * uvec2(2798796415u, 1979697957u);
  uint h = (v.x ^ v.y) * 1597334677u;
  h ^= h >> 15;
  h *= 2246822519u;
  h ^= h >> 13;
  return uvec2(h, h * 3266489917u ^ (h >> 16));
}
vec2 lucky(ivec2 p, int many, int salt) { return vec2(mixed(((p % many) + many) % many, salt) & 0xffffu) / 65535.0; }
float smooth_(vec2 p, int many, int salt) {
  ivec2 i = ivec2(floor(p));
  vec2 f = fract(p), e = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
  return mix(mix(lucky(i, many, salt).x, lucky(i + ivec2(1, 0), many, salt).x, e.x), mix(lucky(i + ivec2(0, 1), many, salt).x, lucky(i + ivec2(1), many, salt).x, e.x), e.y);
}
float layered(vec2 at, int many, int layers, int salt) {
  float sum = 0.0, much = 0.5;
  for (int k = 0; k < layers; k++) {
    sum += much * smooth_(at * float(many), many, salt + k);
    many *= 2;
    much *= 0.5;
  }
  return sum;
}`;

const ending = `
void main() { colour = vec4(high(uv), paint(uv), 0.0, 1.0); }`;

const slopes = `
uniform sampler2D from;
uniform float across, steep;
in vec2 uv;
out vec4 colour;
float at(ivec2 p) { return texelFetch(from, p & 1023, 0).r; }
void main() {
  ivec2 p = ivec2(gl_FragCoord.xy);
  vec2 slope = vec2(at(p + ivec2(1, 0)) - at(p - ivec2(1, 0)), at(p + ivec2(0, 1)) - at(p - ivec2(0, 1))) * 512.0 / across;
  vec2 here = texelFetch(from, p, 0).rg;
  colour = vec4(slope * steep * 0.5 + 0.5, here.r, here.g);
}`;

const patterns = {
  hollows: `${chance}
const float Across = 12.0;
float high(vec2 at) {
  vec2 p = at * Across + (vec2(smooth_(at * 6.0, 6, 40), smooth_(at * 6.0, 6, 41)) - 0.5) * 0.7;
  ivec2 cell = ivec2(floor(p));
  float least = 9.0;
  for (int k = 0; k < 25; k++) {
    ivec2 c = cell + ivec2(k % 5 - 2, k / 5 - 2);
    vec2 luck = lucky(c, 12, 3), size = lucky(c, 12, 9), d = p - (vec2(c) + 0.15 + 0.7 * luck);
    d.x *= d.x < 0.0 ? 1.45 : 0.8;
    least = min(least, dot(d, d) * mix(0.4, 1.9, size.x * size.x) + 0.2 * size.y);
  }
  return clamp(least, 0.0, 1.0);
}
float paint(vec2 at) { return layered(at, 16, 4, 60); }
${ending}`,
  broken: `${chance}
float faces(vec2 at, int many, int salt) {
  vec2 p = at * float(many) + (vec2(smooth_(at * 27.0, 27, salt + 5), smooth_(at * 27.0, 27, salt + 6)) - 0.5) * 0.22;
  ivec2 cell = ivec2(floor(p));
  float most = -9.0;
  for (int k = 0; k < 25; k++) {
    ivec2 c = cell + ivec2(k % 5 - 2, k / 5 - 2);
    vec2 luck = lucky(c, many, salt), lean = lucky(c, many, salt + 1) - 0.5, d = p - (vec2(c) + luck);
    most = max(most, 0.62 + lean.x * 0.35 + dot(d, lean) * 0.95 - dot(d, d) * 0.34);
  }
  return most;
}
float high(vec2 at) { return clamp(0.68 * faces(at, 9, 20) + 0.24 * faces(at, 27, 31) + 0.08 * layered(at, 40, 3, 50), 0.0, 1.0); }
float paint(vec2 at) { return layered(at, 12, 5, 70); }
${ending}`,
  grain: `${chance}
float crack(vec2 at) {
  float d = 1.0;
  for (int k = 0; k < 2; k++) d = min(d, abs(layered(at, 2 + k, 7, 80 + k * 9) - 0.48) + 0.05 * step(0.45, smooth_(at * 5.0, 5, 99 + k)));
  return d;
}
float high(vec2 at) {
  vec2 p = at * 34.0;
  ivec2 cell = ivec2(floor(p));
  float pit = 1.0;
  for (int k = 0; k < 9; k++) {
    ivec2 c = cell + ivec2(k % 3 - 1, k / 3 - 1);
    vec2 luck = lucky(c, 34, 13), size = lucky(c, 34, 14);
    if (size.x > 0.62) pit = min(pit, smoothstep(0.2, 1.0, length(p - vec2(c) - luck) / mix(0.12, 0.42, size.y)));
  }
  return clamp(0.28 + 0.55 * layered(at, 48, 4, 5) - 0.2 * (1.0 - pit) - 0.12 * smoothstep(0.012, 0.0, crack(at)), 0.0, 1.0);
}
float paint(vec2 at) {
  float vein = smoothstep(0.009, 0.004, abs(layered(at + vec2(0.31, 0.17), 1, 7, 120) - 0.5));
  return clamp(0.18 + 0.5 * layered(at, 90, 3, 25) + 0.5 * vein - 0.2 * smoothstep(0.012, 0.0, crack(at)), 0.0, 1.0);
}
${ending}`,
};

const Steps = { hollows: [12, 0.55], broken: [9, 0.8], grain: [40, 0.5] }, Size = 1024;

function sheet(gl, inside, levels) {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texStorage2D(gl.TEXTURE_2D, levels, inside, Size, Size);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, levels > 1 ? gl.LINEAR_MIPMAP_LINEAR : gl.NEAREST);
  if (levels === 1) gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.NEAREST);
  return t;
}

function drawnInto(gl, t, frag, values) {
  const made = linked(gl, program(gl, { vert, frag })), f = gl.createFramebuffer(), empty = gl.createVertexArray();
  gl.bindFramebuffer(gl.FRAMEBUFFER, f);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0);
  gl.viewport(0, 0, Size, Size);
  gl.disable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.useProgram(made.p);
  told(gl, made, values);
  gl.bindVertexArray(empty);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.bindVertexArray(null);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.deleteFramebuffer(f);
  gl.deleteProgram(made.p);
}

export function patterned(gl, name) {
  const fine = gl.getExtension('EXT_color_buffer_float') ? gl.RGBA32F : gl.RGBA8, slant = gl.getExtension('EXT_texture_filter_anisotropic'), high = sheet(gl, fine, 1), t = sheet(gl, gl.RGBA8, 11), [across, steep] = Steps[name];
  drawnInto(gl, high, patterns[name], {});
  drawnInto(gl, t, slopes, { from: high, across, steep });
  gl.deleteTexture(high);
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.generateMipmap(gl.TEXTURE_2D);
  if (slant) gl.texParameteri(gl.TEXTURE_2D, slant.TEXTURE_MAX_ANISOTROPY_EXT, 8);
  return t;
}

export function bedded(gl, { lowest, all }) {
  const n = 2048, step = 96 / n, d = new Float32Array(n * 4), t = gl.createTexture();
  for (let i = 0, k = 0; i < n; i++) {
    const y = lowest + (i + 0.5) * step;
    while (k + 2 < all.length && all[k + 1][0] <= y) k++;
    d.set([all[k][0], all[k + 1][0], all[k][1] + (all[k][2] ? 2 : 0), all[k + 1][1] + (all[k + 1][2] ? 2 : 0)], i * 4);
  }
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA32F, n, 1, 0, gl.RGBA, gl.FLOAT, d);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
  return t;
}
