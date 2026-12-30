// The few things every WebGL2 page needs: programs with their uniforms by name, buffers, textures, and the matrices of an eye and of a sun.
export function program(gl, { vert, frag }) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, `#version 300 es\nprecision highp float;\nprecision highp int;\n${text}`);
    gl.compileShader(s);
    gl.attachShader(p, s);
    p.shaders = [...(p.shaders ?? []), s];
  }
  gl.linkProgram(p);
  p.source = { vert, frag };
  return p;
}

const SpecksWide = 1021, SpecksOn = 15;

export const specks = {
  vert: `void main() { gl_Position = vec4(vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0, 0.0, 1.0); }`,
  frag: `out vec4 colour;
void main() { colour = vec4(fract(sin(dot(floor(gl_FragCoord.xy), vec2(127.1, 311.7))) * 43758.5453)); }`,
};

export function specked(gl) {
  if (gl.specks) return gl.specks;
  const p = program(gl, specks), into = gl.createFramebuffer(), vao = gl.createVertexArray(), tests = [gl.DEPTH_TEST, gl.BLEND, gl.CULL_FACE, gl.SCISSOR_TEST].filter((t) => gl.isEnabled(t)), was = gl.getParameter(gl.FRAMEBUFFER_BINDING), port = gl.getParameter(gl.VIEWPORT);
  gl.activeTexture(gl.TEXTURE0 + SpecksOn);
  gl.specks = texture(gl, { wide: SpecksWide, deep: SpecksWide, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR });
  for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, w, gl.REPEAT);
  gl.activeTexture(gl.TEXTURE0);
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, gl.specks, 0);
  gl.viewport(0, 0, SpecksWide, SpecksWide);
  tests.forEach((t) => gl.disable(t));
  gl.useProgram(p);
  gl.bindVertexArray(vao);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.bindVertexArray(null);
  tests.forEach((t) => gl.enable(t));
  gl.bindFramebuffer(gl.FRAMEBUFFER, was);
  gl.viewport(...port);
  gl.deleteFramebuffer(into);
  gl.deleteVertexArray(vao);
  gl.deleteProgram(p);
  return gl.specks;
}

export function linked(gl, p, alone = false) {
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(p.shaders.map((s) => gl.getShaderInfoLog(s)).join('\n') + gl.getProgramInfoLog(p));
  const at = {}, n = gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS);
  let unit = 0;
  if (gl.getUniformLocation(p, 'specks')) specked(gl);
  gl.useProgram(p);
  for (let i = 0; i < n; i++) {
    const u = gl.getActiveUniform(p, i), name = u.name.replace('[0]', ''), where = gl.getUniformLocation(p, u.name);
    if (name === 'specks') {
      gl.uniform1i(where, SpecksOn);
      continue;
    }
    const image = [gl.SAMPLER_2D, gl.SAMPLER_3D, gl.SAMPLER_2D_SHADOW, gl.SAMPLER_CUBE_SHADOW].includes(u.type);
    if (image) gl.uniform1i(where, unit);
    at[name] = { where, type: u.type, unit: image ? unit++ : -1 };
  }
  if (unit > SpecksOn) throw new Error(`A shader reads ${unit} pictures, and a phone gives ${SpecksOn} beside the specks.`);
  const made = { p, at, source: p.source };
  if (!alone) {
    (gl.made ??= new Map()).set(p.source, made);
    gl.diving?.(made);
  }
  return made;
}

export const again = (gl, one) => (gl.kin ??= []).push(new WeakRef(one));

export function regained(gl) {
  gl.specks = null;
  gl.made?.clear();
  for (const one of gl.kin ?? []) one.deref()?.again();
}

const ofTheCard = (v, deep = 2) => v instanceof WebGLProgram || v instanceof WebGLVertexArrayObject || v instanceof WebGLBuffer || v instanceof WebGLTexture || (deep > 0 && !!v && typeof v === 'object' && !ArrayBuffer.isView(v) && !(v instanceof WebGL2RenderingContext) && Object.values(v).some((w) => ofTheCard(w, deep - 1)));

export function renewed(old, fresh) {
  for (const [k, v] of Object.entries(fresh)) if (ofTheCard(v)) old[k] = v;
}

export function told(gl, made, values) {
  for (const name in values) {
    const u = made.at[name], v = values[name];
    if (!u || v === undefined || v === null) continue;
    if (u.unit >= 0) {
      gl.activeTexture(gl.TEXTURE0 + u.unit);
      gl.bindTexture(u.type === gl.SAMPLER_3D ? gl.TEXTURE_3D : u.type === gl.SAMPLER_CUBE_SHADOW ? gl.TEXTURE_CUBE_MAP : gl.TEXTURE_2D, v);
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

export function within(seen, lo, hi) {
  for (let p = 0; p < 6; p++) {
    const s = p & 1 ? -1 : 1, a = p >> 1, x = seen[3] + s * seen[a], y = seen[7] + s * seen[4 + a], z = seen[11] + s * seen[8 + a], w = seen[15] + s * seen[12 + a];
    if (x * (x > 0 ? hi[0] : lo[0]) + y * (y > 0 ? hi[1] : lo[1]) + z * (z > 0 ? hi[2] : lo[2]) + w < 0) return false;
  }
  return true;
}
