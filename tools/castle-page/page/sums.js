// The castle page's small sums: views, boxes seen, programs, and the parts of isle.bin unpacked.
export const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2], cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], unit = (a) => { const l = Math.hypot(...a) || 1; return a.map((v) => v / l); };

export function looking(yaw, pitch) {
  const c = Math.cos(pitch), ahead = [Math.sin(yaw) * c, Math.sin(pitch), Math.cos(yaw) * c], right = [Math.cos(yaw), 0, -Math.sin(yaw)];
  return { ahead, right, up: cross(ahead, right) };
}

export function seen(eye, { ahead, right, up }, high, aspect, near, far, mirrored = null) {
  const f = 1 / Math.tan(high / 2), a = (far + near) / (far - near), b = (-2 * far * near) / (far - near);
  let row = [right.map((v) => (v * f) / aspect), up.map((v) => v * f), ahead.map((v) => v * a), ahead];
  const off = [0, 0, b, 0], m = new Float32Array(16);
  for (let r = 0; r < 4; r++) {
    let last = off[r] - dot(row[r], eye);
    const v = [...row[r]];
    if (mirrored !== null) {
      last += v[1] * 2 * mirrored;
      v[1] = -v[1];
    }
    for (let c = 0; c < 3; c++) m[c * 4 + r] = v[c];
    m[12 + r] = last;
  }
  if (mirrored !== null) [0, 1, 0, 0.02 - mirrored].forEach((v, c) => { m[c * 4 + 2] = v - m[c * 4 + 3]; });
  return m;
}

export function flat(middle, { ahead, right, up }, half, deep) {
  const m = new Float32Array(16), rows = [right.map((v) => v / half), up.map((v) => v / half), ahead.map((v) => v / deep)];
  for (let r = 0; r < 3; r++) {
    for (let c = 0; c < 3; c++) m[c * 4 + r] = rows[r][c];
    m[12 + r] = -dot(rows[r], middle);
  }
  m[15] = 1;
  return m;
}

export function planes(m) {
  const all = [];
  for (let i = 0; i < 3; i++)
    for (const s of [1, -1]) {
      const p = [0, 1, 2, 3].map((c) => m[c * 4 + 3] + s * m[c * 4 + i]), l = Math.hypot(p[0], p[1], p[2]);
      all.push(p.map((v) => v / l));
    }
  return all;
}

export const within = (all, x, y, z, r) => all.every((p) => p[0] * x + p[1] * y + p[2] * z + p[3] > -r);

export function program(gl, { vert, frag }, name) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(`${name}: ${gl.getShaderInfoLog(s)}`);
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(`${name}: ${gl.getProgramInfoLog(p)}`);
  const at = {}, n = gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS);
  for (let i = 0; i < n; i++) {
    const u = gl.getActiveUniform(p, i), key = u.name.replace('[0]', '');
    at[key] = { where: gl.getUniformLocation(p, u.name), type: u.type };
  }
  let unit = 0;
  gl.useProgram(p);
  for (const u of Object.values(at)) if ([gl.SAMPLER_2D, gl.SAMPLER_2D_SHADOW, gl.INT_SAMPLER_2D].includes(u.type)) gl.uniform1i(u.where, (u.unit = unit++));
  return {
    use(all) {
      gl.useProgram(p);
      for (const [k, v] of Object.entries(all)) this.set(k, v);
    },
    set(k, v) {
      const u = at[k];
      if (!u) return;
      if (u.unit !== undefined) {
        gl.activeTexture(gl.TEXTURE0 + u.unit);
        gl.bindTexture(gl.TEXTURE_2D, v);
      } else if (u.type === gl.FLOAT) gl.uniform1f(u.where, v);
      else if (u.type === gl.INT) gl.uniform1i(u.where, v);
      else if (u.type === gl.FLOAT_VEC2) gl.uniform2fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC3) gl.uniform3fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC4) gl.uniform4fv(u.where, v);
      else if (u.type === gl.FLOAT_MAT4) gl.uniformMatrix4fv(u.where, false, v);
    },
  };
}

export function heights(bytes, wide) {
  const n = wide * wide, h = new Float32Array(n);
  for (let j = 0; j < wide; j++) {
    let was = 0, step = 0;
    for (let i = 0; i < wide; i++) {
      const c = j * wide + i;
      step += ((bytes[c] | (bytes[n + c] << 8)) << 16) >> 16;
      was += step;
      h[c] = was / 100;
    }
  }
  return h;
}

export async function unpacked(text) {
  const raw = Uint8Array.from(atob(text), (c) => c.charCodeAt(0));
  return new Uint8Array(await new Response(new Blob([raw]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}
