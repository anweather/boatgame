// The yard to be walked by hand (node tools/walk-code/serve.mjs yard): the made stairs, table, quay, beach and raft of tools/walk-page/yard.mjs drawn plainly, one's own body in it by the game's rules, and the drawer Numbers beside it. trials-film.mjs draws its strips here too, by window.yard.hold.
import { Body } from './body.js';
import { heightAt, yard } from './yard.js';

const canvas = document.getElementById('view'), gl = canvas.getContext('webgl2', { antialias: true, preserveDrawingBuffer: true }), keys = new Set(), body = yard({ swell: 0.15, tips: 5 });
let yaw = 180, pitch = 0, jumps = false, rests = false, held = null, last = 0;

const shader = (kind, text) => {
  const s = gl.createShader(kind);
  gl.shaderSource(s, text);
  gl.compileShader(s);
  return s;
};
const program = gl.createProgram();
gl.attachShader(program, shader(gl.VERTEX_SHADER, '#version 300 es\nin vec3 at,tint;uniform mat4 to;out vec3 place,colour;void main(){place=at;colour=tint;gl_Position=to*vec4(at,1.);}'));
gl.attachShader(program, shader(gl.FRAGMENT_SHADER, '#version 300 es\nprecision highp float;in vec3 place,colour;uniform vec3 eye;uniform float deep;out vec4 seen;void main(){vec3 n=normalize(cross(dFdx(place),dFdy(place)));float light=.55+.45*abs(dot(n,normalize(vec3(.4,.8,.3))));vec2 g=abs(fract(place.xz)-.5);float line=n.y*n.y>.6?smoothstep(.485,.5,max(g.x,g.y)):smoothstep(.47,.5,abs(fract(place.y*5.)-.5));vec3 c=colour*light*(1.-.28*line);float far=length(place-eye);seen=vec4(mix(mix(vec3(.73,.8,.84),vec3(.1,.33,.38),deep),c,exp(-far*mix(.012,.16,deep))),colour.b>.9?.72:1.);}'));
gl.linkProgram(program);
gl.useProgram(program);
const [atOf, tintOf] = ['at', 'tint'].map((n) => gl.getAttribLocation(program, n)), [toOf, eyeOf, deepOf] = ['to', 'eye', 'deep'].map((n) => gl.getUniformLocation(program, n));
const buffers = [gl.createBuffer(), gl.createBuffer()];

const ground = [], tint = [], put = (into, colours, corners, colour) => {
  into.push(...corners);
  for (let i = 0; i < corners.length; i += 3) colours.push(...colour);
};
for (let x = -30; x < 30; x++) for (let z = -50; z < 24; z++) {
  const p = [[x, z], [x + 1, z], [x + 1, z + 1], [x, z + 1]].map(([a, b]) => [a, heightAt(a, b), b]), sand = p[0][1] < 0.95;
  put(ground, tint, [p[0], p[2], p[1], p[0], p[3], p[2]].flat(), sand ? [0.84, 0.76, 0.56] : [0.5, 0.64, 0.4]);
}
for (const b of body.boxes) put(ground, tint, b, [0.74, 0.6, 0.45]);
const Sea = [-60, 0, -80, 60, 0, -9, 60, 0, -80, -60, 0, -80, -60, 0, -9, 60, 0, -9];

function matrix([ex, ey, ez], a, up, fov) {
  const s = Math.sin(a), c = Math.cos(a), sp = Math.sin(up), cp = Math.cos(up), f = [s * cp, sp, c * cp], r = [c, 0, -s], u = [-s * sp, cp, -c * sp], n = 0.05, far = 200, t = 1 / Math.tan((fov * Math.PI) / 360), w = (t * canvas.height) / canvas.width, d = (v) => -(v[0] * ex + v[1] * ey + v[2] * ez), k = (far + n) / (far - n), m = (2 * far * n) / (far - n);
  return new Float32Array([r[0] * w, u[0] * t, f[0] * k, f[0], r[1] * w, u[1] * t, f[1] * k, f[1], r[2] * w, u[2] * t, f[2] * k, f[2], d(r) * w, d(u) * t, d(f) * k - m, d(f)]);
}

function draws(eye, a, up) {
  if (canvas.width !== innerWidth * devicePixelRatio || canvas.height !== innerHeight * devicePixelRatio) Object.assign(canvas, { width: innerWidth * devicePixelRatio, height: innerHeight * devicePixelRatio });
  gl.viewport(0, 0, canvas.width, canvas.height);
  const deep = eye[1] < 0 ? 1 : 0, r = body.raft, at = [...ground], colours = [...tint], { half: h, long } = r, l = long / 2, q = (y) => [[-h, y, -l], [h, y, -l], [h, y, l], [-h, y, l]].map((p) => r.world(p)), t = q(0), b = q(-0.35);
  for (const f of [[t[0], t[2], t[1]], [t[0], t[3], t[2]], ...[0, 1, 2, 3].flatMap((i) => [[t[i], t[(i + 1) % 4], b[i]], [b[i], t[(i + 1) % 4], b[(i + 1) % 4]]])]) put(at, colours, f.flat(), [0.62, 0.42, 0.26]);
  const solid = at.length / 3;
  put(at, colours, Sea, [0.25, 0.55, 0.95]);
  gl.clearColor(...(deep ? [0.1, 0.33, 0.38] : [0.73, 0.8, 0.84]), 1);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.DEPTH_TEST);
  [[atOf, at], [tintOf, colours]].forEach(([where, all], i) => {
    gl.bindBuffer(gl.ARRAY_BUFFER, buffers[i]);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(all), gl.DYNAMIC_DRAW);
    gl.enableVertexAttribArray(where);
    gl.vertexAttribPointer(where, 3, gl.FLOAT, false, 0, 0);
  });
  gl.uniformMatrix4fv(toOf, false, matrix(eye, a, up, 68));
  gl.uniform3fv(eyeOf, eye);
  gl.uniform1f(deepOf, deep);
  gl.disable(gl.BLEND);
  gl.drawArrays(gl.TRIANGLES, 0, solid);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  gl.drawArrays(gl.TRIANGLES, solid, Sea.length / 3);
}

function frame(now) {
  requestAnimationFrame(frame);
  const dt = Math.min(0.05, (now - last) / 1000 || 0.016);
  last = now;
  if (held) return draws(...held);
  const f = (keys.has('KeyW') ? 1 : 0) - (keys.has('KeyS') ? 1 : 0), s = (keys.has('KeyD') ? 1 : 0) - (keys.has('KeyA') ? 1 : 0), m = Math.hypot(f, s) || 1, runs = keys.has('ShiftLeft');
  body.raft.step(dt);
  [yaw, pitch] = body.turns((yaw * Math.PI) / 180, pitch).map((v, i) => (i ? v : (v * 180) / Math.PI));
  const a = (yaw * Math.PI) / 180, way = [(Math.sin(a) * f + Math.cos(a) * s) / m, (Math.cos(a) * f - Math.sin(a) * s) / m], leaps = body.rests(dt, rests, !!(f || s), runs && !!(f || s), jumps);
  jumps = rests = false;
  if (!body.down && body.own.pose < 2) {
    const [vx, vz] = body.strides(dt, way, runs);
    body.step(dt, vx * dt, vz * dt, leaps);
  }
  const back = body.own.backBy, turned = (body.own.bodyYaw * Math.PI) / 180, high = body.shown + body.eyes(dt);
  draws([body.at[0] - Math.sin(turned) * back, high, body.at[2] - Math.cos(turned) * back], (yaw * Math.PI) / 180, pitch);
}

addEventListener('keydown', (e) => {
  if (e.target.tagName === 'INPUT') return;
  keys.add(e.code);
  if (e.code === 'Space' && !e.repeat) jumps = true;
  if (e.code === 'KeyC' && !e.repeat) rests = true;
  if (e.code === 'Space') e.preventDefault();
});
addEventListener('keyup', (e) => keys.delete(e.code));
addEventListener('blur', () => keys.clear());
canvas.addEventListener('click', () => canvas.requestPointerLock?.());
addEventListener('mousemove', (e) => {
  if (document.pointerLockElement !== canvas) return;
  yaw += e.movementX * 0.12;
  pitch = Math.max(-1.4, Math.min(1.4, pitch - e.movementY * 0.0021));
});
document.getElementById('today').addEventListener('change', (e) => {
  Body.felt = !e.target.checked;
  e.target.blur();
});
document.getElementById('tips').addEventListener('input', (e) => (body.raft.tips = Number(e.target.value)));
window.walk = { body };
window.yard = { body, hold: (eye, a, up, raft) => (Object.assign(body.raft, raft), (held = eye && [eye, a, up]), eye && draws(...held)) };
requestAnimationFrame(frame);
