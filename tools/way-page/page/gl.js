// The few things the page asks of WebGL2: programs with their uniforms by name, meshes, and an eye's matrix in the game's own axes (x east, y up, z north).
export function program(gl, vert, frag) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, `#version 300 es\nprecision highp float;\nprecision highp int;\n${text}`);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(p));
  const at = {}, n = gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS);
  for (let i = 0; i < n; i++) {
    const u = gl.getActiveUniform(p, i);
    at[u.name.replace('[0]', '')] = { where: gl.getUniformLocation(p, u.name), type: u.type };
  }
  return { p, at };
}

export function told(gl, made, values) {
  for (const name in made.at) {
    const { where, type } = made.at[name], v = values[name];
    if (v === undefined) throw new Error(`nobody says ${name}`);
    if (type === gl.FLOAT) gl.uniform1f(where, v);
    else if (type === gl.FLOAT_VEC2) gl.uniform2fv(where, v);
    else if (type === gl.FLOAT_VEC3) gl.uniform3fv(where, v);
    else if (type === gl.FLOAT_VEC4) gl.uniform4fv(where, v);
    else gl.uniformMatrix4fv(where, false, v);
  }
}

export function mesh(gl, parts, corners, indices, dynamic = false) {
  const vao = gl.createVertexArray(), buffer = gl.createBuffer(), stride = parts.reduce((a, b) => a + b, 0) * 4;
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
  gl.bufferData(gl.ARRAY_BUFFER, corners, dynamic ? gl.DYNAMIC_DRAW : gl.STATIC_DRAW);
  let off = 0;
  parts.forEach((size, i) => { gl.enableVertexAttribArray(i); gl.vertexAttribPointer(i, size, gl.FLOAT, false, stride, off); off += size * 4; });
  if (indices) {
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, indices, gl.STATIC_DRAW);
  }
  gl.bindVertexArray(null);
  return { vao, buffer, count: indices ? indices.length : (corners.length * 4) / stride, indexed: !!indices, stride };
}

export function refilled(gl, m, corners) {
  gl.bindBuffer(gl.ARRAY_BUFFER, m.buffer);
  gl.bufferData(gl.ARRAY_BUFFER, corners, gl.DYNAMIC_DRAW);
  m.count = (corners.length * 4) / m.stride;
}

export function drawn(gl, m, kind = gl.TRIANGLES) {
  if (!m.count) return;
  gl.bindVertexArray(m.vao);
  if (m.indexed) gl.drawElements(kind, m.count, gl.UNSIGNED_INT, 0);
  else gl.drawArrays(kind, 0, m.count);
  gl.bindVertexArray(null);
}

export const dot3 = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
export const cross3 = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const unit3 = (a) => { const l = Math.hypot(...a) || 1; return [a[0] / l, a[1] / l, a[2] / l]; };

export function eyeMatrix(right, up, ahead, eye, tall, aspect, near, far) {
  const f = 1 / Math.tan(tall / 2), a = (far + near) / (near - far), b = (2 * far * near) / (near - far), r = [], fx = f / aspect;
  const x = [...right, -dot3(right, eye)], y = [...up, -dot3(up, eye)], z = [-ahead[0], -ahead[1], -ahead[2], dot3(ahead, eye)];
  for (let c = 0; c < 4; c++) r.push(fx * x[c], f * y[c], a * z[c] + (c === 3 ? b : 0), -z[c]);
  return new Float32Array(r);
}
