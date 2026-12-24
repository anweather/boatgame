// The few things every WebGL2 page needs: programs with their uniforms by name, buffers, textures, and the matrices of an eye and of a sun.
const written = (gl, { vert, frag }) => [vert, frag].map((text) => gl.airs?.(text) ?? text);

export async function ahead(gl, sources) {
  const more = gl.getExtension('KHR_parallel_shader_compile'), soon = (gl.soon ??= new Map());
  if (!more) return;
  const begun = sources.map((source) => {
    const p = program(gl, source), key = written(gl, source).join();
    soon.set(key, [...(soon.get(key) ?? []), p]);
    return p;
  });
  for (const p of begun) while (!gl.isContextLost() && gl.isProgram(p) && !gl.getProgramParameter(p, more.COMPLETION_STATUS_KHR)) await new Promise((r) => setTimeout(r, 60));
}

export function program(gl, source) {
  const texts = written(gl, source), soon = gl.soon?.get(texts.join())?.pop();
  if (soon) return soon;
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, texts[0]], [gl.FRAGMENT_SHADER, texts[1]]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, `#version 300 es\nprecision highp float;\nprecision highp int;\n${text}`);
    gl.compileShader(s);
    gl.attachShader(p, s);
    p.shaders = [...(p.shaders ?? []), s];
  }
  gl.linkProgram(p);
  return p;
}

export function linked(gl, p) {
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(p.shaders.map((s) => gl.getShaderInfoLog(s)).join('\n') + gl.getProgramInfoLog(p));
  const at = {}, n = gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS);
  let unit = 0;
  gl.useProgram(p);
  for (let i = 0; i < n; i++) {
    const u = gl.getActiveUniform(p, i), name = u.name.replace('[0]', ''), where = gl.getUniformLocation(p, u.name);
    const image = [gl.SAMPLER_2D, gl.SAMPLER_3D, gl.SAMPLER_2D_SHADOW].includes(u.type);
    if (image) gl.uniform1i(where, unit);
    at[name] = { where, type: u.type, unit: image ? unit++ : -1 };
  }
  return { p, at };
}

export function told(gl, made, values) {
  for (const name in values) {
    const u = made.at[name], v = values[name];
    if (!u || v === undefined || v === null) continue;
    if (u.unit >= 0) {
      gl.activeTexture(gl.TEXTURE0 + u.unit);
      gl.bindTexture(u.type === gl.SAMPLER_3D ? gl.TEXTURE_3D : gl.TEXTURE_2D, v);
    } else if (u.type === gl.FLOAT && typeof v !== 'number') gl.uniform1fv(u.where, v);
    else if (u.type === gl.FLOAT) gl.uniform1f(u.where, v);
    else if (u.type === gl.INT) gl.uniform1i(u.where, v);
    else if (u.type === gl.FLOAT_VEC2) gl.uniform2fv(u.where, v);
    else if (u.type === gl.FLOAT_VEC3) gl.uniform3fv(u.where, v);
    else if (u.type === gl.FLOAT_VEC4) gl.uniform4fv(u.where, v);
    else gl.uniformMatrix4fv(u.where, false, v);
  }
}

export function texture(gl, { wide, deep, high, inside, format, type, data, filter, compare }) {
  const t = gl.createTexture(), kind = high ? gl.TEXTURE_3D : gl.TEXTURE_2D;
  gl.bindTexture(kind, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  if (high) gl.texImage3D(kind, 0, inside, wide, deep, high, 0, format, type, data);
  else gl.texImage2D(kind, 0, inside, wide, deep, 0, format, type, data ?? null);
  for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(kind, w, gl.CLAMP_TO_EDGE);
  gl.texParameteri(kind, gl.TEXTURE_MIN_FILTER, filter);
  gl.texParameteri(kind, gl.TEXTURE_MAG_FILTER, filter);
  if (compare) {
    gl.texParameteri(kind, gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE);
    gl.texParameteri(kind, gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL);
  }
  return t;
}

export function pictured(gl, picture, slant) {
  const t = gl.createTexture(), more = gl.getExtension('EXT_texture_filter_anisotropic');
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.SRGB8_ALPHA8, gl.RGBA, gl.UNSIGNED_BYTE, picture);
  gl.generateMipmap(gl.TEXTURE_2D);
  for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_MAX_LEVEL, 3]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  if (more) gl.texParameteri(gl.TEXTURE_2D, more.TEXTURE_MAX_ANISOTROPY_EXT, slant);
  return t;
}

export function times(a, b) {
  const out = new Float32Array(16);
  for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) out[c * 4 + r] = a[r] * b[c * 4] + a[4 + r] * b[c * 4 + 1] + a[8 + r] * b[c * 4 + 2] + a[12 + r] * b[c * 4 + 3];
  return out;
}

const unit = (v) => {
  const m = Math.hypot(...v) || 1;
  return v.map((x) => x / m);
};
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

export function looking(way, up = [0, 1, 0]) {
  const f = unit(way), r = Math.abs(f[1]) > 0.999 ? [1, 0, 0] : unit(cross(up, f));
  return { f, r, u: cross(f, r) };
}

export function eyeMatrix(eye, way, fov, aspect, near, far, up) {
  const { f, r, u } = looking(way, up), t = 1 / Math.tan((fov * Math.PI) / 360), k = (far + near) / (far - near), w = (-2 * far * near) / (far - near);
  const view = new Float32Array([r[0], u[0], f[0], 0, r[1], u[1], f[1], 0, r[2], u[2], f[2], 0, -dot(r, eye), -dot(u, eye), -dot(f, eye), 1]);
  const seen = times(new Float32Array([t / aspect, 0, 0, 0, 0, t, 0, 0, 0, 0, k, 1, 0, 0, w, 0]), view);
  const back = new Float32Array([(r[0] * aspect) / t, (r[1] * aspect) / t, (r[2] * aspect) / t, 0, u[0] / t, u[1] / t, u[2] / t, 0, 0, 0, 0, 0, f[0], f[1], f[2], 1]);
  return { seen, back, f, r, u, t };
}

export function mirrored(seen, level) {
  return times(seen, new Float32Array([1, 0, 0, 0, 0, -1, 0, 0, 0, 0, 1, 0, 0, 2 * level, 0, 1]));
}

export function sunMatrix(way, middle, half, deep) {
  const { f, r, u } = looking(way.map((v) => -v)), x = dot(r, middle), y = dot(u, middle), z = dot(f, middle);
  return new Float32Array([r[0] / half, u[0] / half, f[0] / deep, 0, r[1] / half, u[1] / half, f[1] / deep, 0, r[2] / half, u[2] / half, f[2] / deep, 0, -x / half, -y / half, -z / deep, 1]);
}

export const farthest = (eye, lo, hi) => Math.hypot(...eye.map((v, c) => Math.max(Math.abs(lo[c] - v), Math.abs(hi[c] - v))));

export function within(seen, lo, hi) {
  for (let p = 0; p < 6; p++) {
    const s = p & 1 ? -1 : 1, a = p >> 1, x = seen[3] + s * seen[a], y = seen[7] + s * seen[4 + a], z = seen[11] + s * seen[8 + a], w = seen[15] + s * seen[12 + a];
    if (x * (x > 0 ? hi[0] : lo[0]) + y * (y > 0 ? hi[1] : lo[1]) + z * (z > 0 ? hi[2] : lo[2]) + w < 0) return false;
  }
  return true;
}
