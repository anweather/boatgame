// Draws the plain things of the page in WebGL2: the ground as a grid in metres, bodies as capsules with a nose, lines, rings and fans on the ground, and shapes made by C#. x is to the right, y up, z ahead and a face is seen from the side its corners run clockwise, all as in Unity.
const Vertex = `#version 300 es
layout(location=0) in vec4 at; layout(location=1) in vec4 colour;
uniform mat4 view; uniform vec4 place; uniform vec3 size; uniform vec4 paint;
out vec3 world; out vec4 tint;
void main() {
  vec3 p = at.xyz * size.x; p.y += at.w * size.y + size.z;
  float s = sin(place.w), c = cos(place.w);
  world = vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s) + place.xyz;
  tint = colour * paint;
  gl_Position = view * vec4(world, 1.0);
}`;
const Fragment = `#version 300 es
precision highp float;
in vec3 world; in vec4 tint; uniform vec3 eye; uniform int kind; out vec4 seen;
float grid(vec2 p, float every, float wide) {
  vec2 w = max(fwidth(p / every), vec2(1e-5)), d = abs(fract(p / every - 0.5) - 0.5);
  vec2 l = clamp((wide / every + w - d) / w, 0.0, 1.0) * clamp(0.35 / w, 0.0, 1.0);
  return max(l.x, l.y);
}
void main() {
  vec3 c = tint.rgb; float far = distance(world, eye), a = tint.a;
  if (kind == 0) {
    vec3 n = normalize(cross(dFdx(world), dFdy(world)));
    if (dot(n, eye - world) < 0.0) n = -n;
    float sun = max(dot(n, normalize(vec3(0.45, 0.8, -0.4))), 0.0);
    c *= mix(vec3(0.50, 0.55, 0.64), vec3(0.72, 0.73, 0.72), n.y * 0.5 + 0.5) + sun * vec3(0.42, 0.38, 0.30);
  } else if (kind == 1) {
    c = mix(c, vec3(0.42, 0.50, 0.46), 0.30 * grid(world.xz, 1.0, 0.008) + 0.45 * grid(world.xz, 10.0, 0.03));
  }
  float haze = 1.0 - exp(-far * far / 9000.0);
  seen = kind == 2 ? vec4(c, a * (1.0 - haze)) : vec4(mix(c, vec3(0.875, 0.906, 0.894), haze), 1.0);
}`;

const colours = new Map();
export function colourOf(c) {
  if (typeof c !== 'string') return [c.r, c.g, c.b, c.a];
  if (!colours.has(c)) {
    const h = c.length < 6 ? [...c.slice(1)].map((d) => d + d).join('') : c.slice(1), v = h.match(/../g).map((p) => parseInt(p, 16) / 255);
    if (!/^#([0-9a-f]{3,4}|[0-9a-f]{6}|[0-9a-f]{8})$/i.test(c)) throw new Error(`${c} is no colour: write #rrggbb, or #rrggbbaa to see through it`);
    colours.set(c, [v[0], v[1], v[2], v[3] ?? 1]);
  }
  return colours.get(c);
}

function capsule() {
  const at = [], sides = 14, rows = 8, ring = (r) => (r <= rows / 2 ? r : r - 1) * Math.PI / rows;
  const point = (r, s) => { const v = ring(r), t = s * 2 * Math.PI / sides; return [Math.sin(v) * Math.sin(t), Math.cos(v), Math.sin(v) * Math.cos(t), r <= rows / 2 ? 1 : 0]; };
  for (let r = 0; r <= rows; r++) for (let s = 0; s < sides; s++) at.push(...point(r, s), ...point(r + 1, s), ...point(r + 1, s + 1), ...point(r, s), ...point(r + 1, s + 1), ...point(r, s + 1));
  const tip = [0, 0.1, 1.75, 1], base = [[-0.36, -0.12], [0, 0.45], [0.36, -0.12]].map(([x, y]) => [x, y, 0.8, 1]);
  for (let k = 0; k < 3; k++) at.push(...tip, ...base[(k + 1) % 3], ...base[k]);
  return at;
}

export function drawer(canvas) {
  const gl = canvas.getContext('webgl2', { antialias: true });
  if (!gl) throw new Error('this browser has no WebGL2');
  const program = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, Vertex], [gl.FRAGMENT_SHADER, Fragment]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    gl.attachShader(program, s);
  }
  gl.linkProgram(program);
  gl.useProgram(program);
  const u = Object.fromEntries(['view', 'place', 'size', 'paint', 'eye', 'kind'].map((n) => [n, gl.getUniformLocation(program, n)]));

  function mesh(at, colour, index) {
    const whole = gl.createVertexArray(), buffers = [], many = index ? index.length : at.length / 4;
    const fill = (target, data) => { const b = gl.createBuffer(); buffers.push(b); gl.bindBuffer(target, b); gl.bufferData(target, data, gl.STATIC_DRAW); };
    gl.bindVertexArray(whole);
    fill(gl.ARRAY_BUFFER, new Float32Array(at));
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    if (colour) {
      fill(gl.ARRAY_BUFFER, new Float32Array(colour));
      gl.enableVertexAttribArray(1);
      gl.vertexAttribPointer(1, 4, gl.FLOAT, false, 0, 0);
    }
    if (index) fill(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(index));
    return { whole, many, index: !!index, colour: !!colour, gone() { gl.deleteVertexArray(whole); for (const b of buffers) gl.deleteBuffer(b); } };
  }

  function lay(m, kind, [x, y, z], turned, size, paint) {
    gl.bindVertexArray(m.whole);
    if (!m.colour) gl.vertexAttrib4f(1, 1, 1, 1, 1);
    gl.uniform1i(u.kind, kind);
    gl.uniform4f(u.place, x, y, z, turned * Math.PI / 180);
    gl.uniform3f(u.size, ...size);
    gl.uniform4f(u.paint, ...paint);
    if (m.index) gl.drawElements(gl.TRIANGLES, m.many, gl.UNSIGNED_INT, 0);
    else gl.drawArrays(gl.TRIANGLES, 0, m.many);
  }

  const body = mesh(capsule()), ground = mesh([-1, 0, -1, 0, -1, 0, 1, 0, 1, 0, 1, 0, -1, 0, -1, 0, 1, 0, 1, 0, 1, 0, -1, 0]), shapes = new Map();
  const flat = gl.createVertexArray(), flatAt = gl.createBuffer();
  gl.bindVertexArray(flat);
  gl.bindBuffer(gl.ARRAY_BUFFER, flatAt);
  for (const k of [0, 1]) { gl.enableVertexAttribArray(k); gl.vertexAttribPointer(k, 4, gl.FLOAT, false, 32, k * 16); }
  let over = [], eye = [0, 0, 0], under = () => 0;

  const corner = (x, y, z, c) => over.push(x, y, z, 0, c[0], c[1], c[2], c[3]);
  const Lift = 0.03;

  const see = {
    body(at, turned = 0, { tall = 1.7, wide = 0.3, colour = '#d9734e' } = {}) {
      lay(body, 0, [at.x, at.y, at.z], turned, [wide, Math.max(0, tall - 2 * wide), wide], colourOf(colour));
      const y = under(at) + 0.02, c = [0.13, 0.19, 0.18, 0.3 / (1 + Math.max(0, at.y - y) * 0.25)];
      for (let i = 0; i < 12; i++) {
        const a = i * Math.PI / 6, b = a + Math.PI / 6;
        corner(at.x, y, at.z, c), corner(at.x + Math.sin(a) * wide * 1.3, y, at.z + Math.cos(a) * wide * 1.3, c), corner(at.x + Math.sin(b) * wide * 1.3, y, at.z + Math.cos(b) * wide * 1.3, c);
      }
    },
    line(a, b, colour = '#22302f') {
      const many = Math.min(40, Math.ceil(Math.hypot(b.x - a.x, b.y - a.y, b.z - a.z) / 2)), part = (i) => ({ x: a.x + (b.x - a.x) * i / many, y: a.y + (b.y - a.y) * i / many, z: a.z + (b.z - a.z) * i / many });
      if (many > 1) { for (let i = 0; i < many; i++) see.line(part(i), part(i + 1), colour); return; }
      const c = colourOf(colour), d = [b.x - a.x, b.y - a.y, b.z - a.z], e = [eye[0] - a.x, eye[1] - a.y, eye[2] - a.z];
      const s = [d[1] * e[2] - d[2] * e[1], d[2] * e[0] - d[0] * e[2], d[0] * e[1] - d[1] * e[0]], long = Math.hypot(...s) || 1;
      const wide = (p) => Math.max(0.01, Math.hypot(eye[0] - p.x, eye[1] - p.y, eye[2] - p.z) * 0.0013) / long, p = wide(a), q = wide(b);
      const one = [a.x + s[0] * p, a.y + s[1] * p, a.z + s[2] * p], two = [a.x - s[0] * p, a.y - s[1] * p, a.z - s[2] * p], three = [b.x - s[0] * q, b.y - s[1] * q, b.z - s[2] * q], four = [b.x + s[0] * q, b.y + s[1] * q, b.z + s[2] * q];
      corner(...one, c), corner(...two, c), corner(...three, c), corner(...one, c), corner(...three, c), corner(...four, c);
    },
    ring(at, far, colour = '#22302f') {
      const point = (i) => ({ x: at.x + Math.sin(i * Math.PI / 32) * far, y: at.y + Lift, z: at.z + Math.cos(i * Math.PI / 32) * far });
      for (let i = 0; i < 64; i++) see.line(point(i), point(i + 1), colour);
    },
    fan(at, turned, half, far, colour = '#e8b83f55') {
      const c = colourOf(colour), many = Math.max(2, Math.ceil(half / 4)), y = at.y + Lift, point = (i) => { const a = (turned - half + 2 * half * i / many) * Math.PI / 180; return [at.x + Math.sin(a) * far, y, at.z + Math.cos(a) * far]; };
      for (let i = 0; i < many; i++) corner(at.x, y, at.z, c), corner(...point(i), c), corner(...point(i + 1), c);
    },
    shape(shape, at = { x: 0, y: 0, z: 0 }, turned = 0) {
      if (!shapes.has(shape)) shapes.set(shape, { mesh: mesh(shape.corners.flatMap((p) => [p.x, p.y, p.z, 0]), shape.colours.flatMap((c) => [c.r, c.g, c.b, 1]), shape.triangles) });
      const s = shapes.get(shape);
      s.used = true;
      lay(s.mesh, 0, [at.x, at.y, at.z], turned, [1, 0, 0], [1, 1, 1, 1]);
    },
  };

  function begins(from, turned, up, groundAt) {
    const sharp = Math.min(devicePixelRatio || 1, 2), w = Math.round(canvas.clientWidth * sharp), h = Math.round(canvas.clientHeight * sharp);
    if (canvas.width !== w || canvas.height !== h) { canvas.width = w; canvas.height = h; }
    eye = from;
    under = groundAt;
    over = [];
    const y = turned * Math.PI / 180, p = up * Math.PI / 180, f = [Math.sin(y) * Math.cos(p), Math.sin(p), Math.cos(y) * Math.cos(p)], r = [Math.cos(y), 0, -Math.sin(y)];
    const t = [f[1] * r[2] - f[2] * r[1], f[2] * r[0] - f[0] * r[2], f[0] * r[1] - f[1] * r[0]], near = 0.06, end = 400;
    const tall = 1 / Math.tan((w < h ? 78 : 62) * Math.PI / 360), dot = (a) => -(a[0] * eye[0] + a[1] * eye[1] + a[2] * eye[2]), sx = tall * h / w, k = (end + near) / (end - near);
    gl.viewport(0, 0, w, h);
    gl.clearColor(0.875, 0.906, 0.894, 1);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.enable(gl.CULL_FACE);
    gl.frontFace(gl.CW);
    gl.disable(gl.BLEND);
    gl.depthMask(true);
    gl.uniformMatrix4fv(u.view, false, [r[0] * sx, t[0] * tall, f[0] * k, f[0], r[1] * sx, t[1] * tall, f[1] * k, f[1], r[2] * sx, t[2] * tall, f[2] * k, f[2], dot(r) * sx, dot(t) * tall, dot(f) * k - 2 * end * near / (end - near), dot(f)]);
    gl.uniform3f(u.eye, ...eye);
    lay(ground, 1, [eye[0], 0, eye[2]], 0, [300, 0, 0], [0.79, 0.845, 0.79, 1]);
  }

  function ends() {
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(flat);
    gl.bindBuffer(gl.ARRAY_BUFFER, flatAt);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(over), gl.STREAM_DRAW);
    gl.uniform1i(u.kind, 2);
    gl.uniform4f(u.place, 0, 0, 0, 0);
    gl.uniform3f(u.size, 1, 0, 0);
    gl.uniform4f(u.paint, 1, 1, 1, 1);
    gl.drawArrays(gl.TRIANGLES, 0, over.length / 8);
    gl.depthMask(true);
    for (const [shape, s] of shapes) {
      if (!s.used) { s.mesh.gone(); shapes.delete(shape); }
      s.used = false;
    }
  }

  return { see, begins, ends };
}
