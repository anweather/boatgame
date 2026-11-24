// The look bench: the game's storm sea (spectrum.js over the core's bank) as a Gerstner surface in three.js, lit for a
// storm (light through thin crests, lightning, foam where the surface folds, spray off breaking crests, a colour grade),
// with every knob live, a raft for scale, camera views and reference pictures beside it.
import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { build, matchesCore, phases, surfaceAt, heightAt, MaxDrawn } from './spectrum.js';

const core = window.SEA_CORE;
if (!core) {
  document.getElementById('missing').style.display = 'flex';
  throw new Error('no data.js');
}

const sea = { ...core.knobs };
const look = {
  speed: 1, sunHeight: 8, sunTurn: 200, sun: 0.6, sky: 0.35, sss: 1.2, foamAt: 0.46, foam: 1, fog: 0.00035,
  detail: 1, exposure: 1, contrast: 1.15, saturation: 0.8, tint: 0.35, vignette: 0.45, grain: 0.04, spray: 1, sprayLife: 2.5,
};
const knobs = [
  ['Sea (the core\'s knobs)', sea, [
    ['wind', 'wind', 0, 6, 0.05], ['spread', 'spread x', 0.5, 6, 0.1], ['width', 'peak width', 0.01, 0.2, 0.005],
    ['hsScale', 'height x', 0.25, 3, 0.05], ['lengthScale', 'length x', 0.5, 2, 0.05], ['qScale', 'sharpness x', 0, 3, 0.05],
    ['qMax', 'most Q', 1, 8, 0.1], ['swellHeight', 'swell m', 0, 6, 0.1], ['swellLength', 'swell length', 40, 400, 5],
    ['swellTurn', 'swell turn', -180, 180, 5], ['sets', 'sets x', 0, 1, 0.05],
  ]],
  ['Light', look, [
    ['sunHeight', 'sun height', -10, 60, 1], ['sunTurn', 'sun turn', 0, 360, 5], ['sun', 'sun', 0, 3, 0.05],
    ['sky', 'sky light', 0.02, 1.5, 0.01], ['sss', 'crest glow', 0, 5, 0.05], ['foamAt', 'foam under', 0, 1.2, 0.01],
    ['foam', 'foam', 0, 2, 0.05], ['fog', 'murk', 0, 0.003, 0.00005], ['detail', 'ripples', 0, 2, 0.05],
    ['speed', 'time x', 0, 3, 0.05],
  ]],
  ['Spray', look, [['spray', 'spray', 0, 3, 0.05], ['sprayLife', 'hangs s', 0.5, 6, 0.1]]],
  ['Grade', look, [
    ['exposure', 'exposure', 0.2, 4, 0.05], ['contrast', 'contrast', 0.5, 2, 0.01], ['saturation', 'saturation', 0, 1.5, 0.01],
    ['tint', 'teal tint', 0, 1, 0.01], ['vignette', 'vignette', 0, 1.5, 0.01], ['grain', 'grain', 0, 0.2, 0.005],
  ]],
];
const presets = {
  'Game: great storm': { sea: { ...core.knobs }, look: {} },
  'Phase 1 try': { sea: { ...core.knobs, spread: 3, width: 0.03, qScale: 1.6 }, look: { sss: 1.6 } },
  'Night lightning': { sea: { ...core.knobs, spread: 3, qScale: 1.6 }, look: { sunHeight: -5, sun: 0, sky: 0.06, sss: 2.5, exposure: 1.6, contrast: 1.3, saturation: 0.7, tint: 0.5, vignette: 0.8, fog: 0.0006 } },
  'Grey gale': { sea: { ...core.knobs, wind: 4.3, spread: 2 }, look: { sunHeight: 20, sun: 0.3, sky: 0.7, sss: 0.8, saturation: 0.5, fog: 0.0009, contrast: 1.05 } },
};

const qualities = { low: { mesh: 280, pixels: 0.75 }, medium: { mesh: 480, pixels: 1 }, high: { mesh: 720, pixels: 1.5 } };
const askedQuality = new URLSearchParams(location.search).get('quality');
let quality = qualities[askedQuality] ? askedQuality : window.matchMedia('(max-width: 760px)').matches ? 'low' : 'high';
const view = document.getElementById('view');
const renderer = new THREE.WebGLRenderer({ antialias: false, preserveDrawingBuffer: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, qualities[quality].pixels));
renderer.outputColorSpace = THREE.LinearSRGBColorSpace;
view.appendChild(renderer.domElement);
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(55, 1, 0.3, 30000);
const controls = new OrbitControls(camera, renderer.domElement);
controls.enableDamping = true;
const target = new THREE.WebGLRenderTarget(4, 4, { type: THREE.HalfFloatType });

const waveA = Array.from({ length: MaxDrawn }, () => new THREE.Vector4());
const waveB = Array.from({ length: MaxDrawn }, () => new THREE.Vector4());
const smallCount = 24;
const smallA = Array.from({ length: smallCount }, () => new THREE.Vector4());
const smallPhase = new Float32Array(smallCount);
const shared = {
  uA: { value: waveA }, uB: { value: waveB }, uCount: { value: 0 }, uOffset: { value: new THREE.Vector2() },
  uCam: { value: new THREE.Vector3() }, uSunDir: { value: new THREE.Vector3() }, uSun: { value: 1 }, uSky: { value: 1 },
  uSss: { value: 1 }, uFoamAt: { value: 0.46 }, uFoam: { value: 1 }, uFog: { value: 0 }, uHs: { value: 1 }, uTime: { value: 0 },
  uDetail: { value: 1 }, uFlash: { value: 0 }, uFlashPos: { value: new THREE.Vector3(800, 900, 300) },
  uSmall: { value: smallA }, uSmallPhase: { value: smallPhase },
};

const skyGlsl = `
uniform vec3 uSunDir; uniform float uSun, uSky, uFlash; uniform vec3 uFlashPos;
vec3 skyColor(vec3 d) {
  float up = clamp(d.y, -0.2, 1.0);
  vec3 horizon = vec3(0.55, 0.62, 0.68) * uSky;
  vec3 top = vec3(0.10, 0.13, 0.17) * uSky;
  vec3 c = mix(horizon, top, pow(clamp(up, 0.0, 1.0), 0.35));
  c *= 1.0 + 0.8 * exp(-abs(up) * 40.0);
  float s = max(dot(d, uSunDir), 0.0);
  c += vec3(1.0, 0.9, 0.75) * uSun * (pow(s, 600.0) * 30.0 + pow(s, 8.0) * 0.25);
  vec3 toFlash = normalize(uFlashPos);
  c += vec3(0.75, 0.8, 1.0) * uFlash * (pow(max(dot(d, toFlash), 0.0), 6.0) * 2.0 + 0.08);
  return c;
}
`;
const wavesGlsl = `
#define N ${MaxDrawn}
uniform vec4 uA[N]; uniform vec4 uB[N]; uniform int uCount;
`;

const skyMaterial = new THREE.ShaderMaterial({
  uniforms: shared, side: THREE.BackSide, depthWrite: false,
  vertexShader: `varying vec3 vDir; void main(){ vDir = position; vec4 p = projectionMatrix * modelViewMatrix * vec4(position,1.0); gl_Position = p.xyww; }`,
  fragmentShader: `${skyGlsl}
uniform float uTime;
varying vec3 vDir;
float hash(vec2 p){ p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
  return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
float fbm(vec2 p){ float v = 0.0, a = 0.5; for (int i = 0; i < 6; i++){ v += a * noise(p); p = p * 2.03 + 17.1; a *= 0.5; } return v; }
void main(){
  vec3 d = normalize(vDir);
  vec3 c = skyColor(d);
  if (d.y > 0.0) {
    vec2 p = d.xz / (d.y + 0.12) * 1.6 + vec2(uTime * 0.004, 0.0);
    float cl = smoothstep(0.35, 0.8, fbm(p));
    float dark = fbm(p * 0.7 + 3.0);
    vec3 cloud = mix(vec3(0.16, 0.18, 0.21), vec3(0.42, 0.46, 0.5), dark) * uSky;
    float lit = uFlash * pow(max(dot(d, normalize(uFlashPos)), 0.0), 3.0) * 2.5;
    cloud += vec3(0.8, 0.85, 1.0) * lit * (0.4 + dark);
    c = mix(c, cloud, cl * smoothstep(0.0, 0.15, d.y));
  }
  gl_FragColor = vec4(c, 1.0);
}`,
});
scene.add(new THREE.Mesh(new THREE.SphereGeometry(20000, 64, 32), skyMaterial));

function seaGeometry(n) {
  const positions = new Float32Array((n + 1) * (n + 1) * 3);
  const near = 0.4 * n / 2, far = 7000;
  const map = (u) => Math.sign(u) * (near * Math.abs(u) + (far - near) * Math.pow(Math.abs(u), 4));
  let p = 0;
  for (let j = 0; j <= n; j++)
    for (let i = 0; i <= n; i++) {
      positions[p++] = map((i / n) * 2 - 1);
      positions[p++] = 0;
      positions[p++] = map((j / n) * 2 - 1);
    }
  const index = new Uint32Array(n * n * 6);
  let q = 0;
  for (let j = 0; j < n; j++)
    for (let i = 0; i < n; i++) {
      const a = j * (n + 1) + i, b = a + 1, c = a + n + 1, d = c + 1;
      index.set([a, c, b, b, c, d], q);
      q += 6;
    }
  const g = new THREE.BufferGeometry();
  g.setAttribute('position', new THREE.BufferAttribute(positions, 3));
  g.setIndex(new THREE.BufferAttribute(index, 1));
  return g;
}

const seaMaterial = new THREE.ShaderMaterial({
  uniforms: shared,
  vertexShader: `${wavesGlsl}
uniform vec2 uOffset;
varying vec2 vX0; varying vec3 vWorld; varying float vH;
void main(){
  vec2 x0 = position.xz + uOffset;
  vec3 d = vec3(0.0);
  for (int i = 0; i < N; i++) {
    if (i >= uCount) break;
    vec4 A = uA[i]; vec4 B = uB[i];
    float f = A.z * dot(A.xy, x0) - B.y;
    float c = cos(f), s = sin(f);
    d.x += B.x * A.w * A.x * c; d.z += B.x * A.w * A.y * c; d.y += A.w * s;
  }
  vX0 = x0; vH = d.y;
  vWorld = vec3(x0.x + d.x, d.y, x0.y + d.z);
  gl_Position = projectionMatrix * viewMatrix * vec4(vWorld, 1.0);
}`,
  fragmentShader: `${wavesGlsl}${skyGlsl}
#define S ${smallCount}
uniform vec3 uCam; uniform float uSss, uFoamAt, uFoam, uFog, uHs, uTime, uDetail;
uniform vec4 uSmall[S]; uniform float uSmallPhase[S];
varying vec2 vX0; varying vec3 vWorld; varying float vH;
float hash(vec2 p){ p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
  return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
void main(){
  vec2 x0 = vX0;
  float hx = 0.0, hz = 0.0, jxx = 1.0, jxz = 0.0, jzz = 1.0;
  for (int i = 0; i < N; i++) {
    if (i >= uCount) break;
    vec4 A = uA[i]; vec4 B = uB[i];
    float f = A.z * dot(A.xy, x0) - B.y;
    float c = cos(f), s = sin(f), ak = A.w * A.z;
    hx += ak * A.x * c; hz += ak * A.y * c;
    float fold = B.x * ak * s;
    jxx -= fold * A.x * A.x; jxz -= fold * A.x * A.y; jzz -= fold * A.y * A.y;
  }
  float det = jxx * jzz - jxz * jxz;
  float dist = length(vWorld - uCam);
  float fade = uDetail * exp(-dist / 120.0);
  for (int i = 0; i < S; i++) {
    vec4 W = uSmall[i];
    float f = W.z * dot(W.xy, x0) - uSmallPhase[i];
    float g = W.w * W.z * cos(f) * fade;
    hx += g * W.x; hz += g * W.y;
  }
  vec3 tx = vec3(jxx, hx, jxz), tz = vec3(jxz, hz, jzz);
  vec3 n = normalize(cross(tz, tx));
  if (n.y < 0.0) n = -n;
  vec3 V = normalize(uCam - vWorld);
  vec3 R = reflect(-V, n); R.y = abs(R.y);
  float nv = max(dot(n, V), 0.0);
  float fres = 0.02 + 0.98 * pow(1.0 - nv, 5.0);
  vec3 refl = skyColor(R);
  vec3 ambient = vec3(0.32, 0.38, 0.44) * uSky;
  vec3 deep = vec3(0.01, 0.035, 0.05);
  vec3 L = uSunDir;
  vec3 body = deep * (ambient * 2.0 + vec3(1.0, 0.95, 0.85) * uSun * max(L.y, 0.0));
  float crest = smoothstep(0.05, 0.9, vH / (0.5 * uHs + 0.01));
  vec3 Lb = normalize(vec3(L.x, 0.2, L.z));
  float back = pow(clamp(dot(V, -Lb) * 0.5 + 0.5, 0.0, 1.0), 4.0);
  float thin = pow(1.0 - nv, 2.0) * smoothstep(0.0, 0.5, 1.0 - n.y + 0.1);
  vec3 glow = vec3(0.06, 0.32, 0.30);
  vec3 sss = glow * uSss * crest * thin * (back * uSun + 0.25 * uSky);
  vec3 toF = uFlashPos - vWorld; float fd = length(toF); vec3 Lf = toF / fd;
  float flash = uFlash * 1.2 * exp(-fd * fd / (2500.0 * 2500.0));
  sss += glow * uSss * crest * thin * flash * (0.5 + 2.0 * pow(clamp(dot(V, -normalize(vec3(Lf.x, 0.15, Lf.z))) * 0.5 + 0.5, 0.0, 1.0), 3.0));
  body += deep * vec3(0.8, 0.85, 1.0) * flash * max(dot(n, Lf), 0.0) * 1.5;
  vec3 col = mix(body + sss, refl, fres);
  col += vec3(1.0, 0.9, 0.75) * uSun * pow(max(dot(R, L), 0.0), 500.0) * 6.0;
  col += vec3(0.8, 0.85, 1.0) * flash * pow(max(dot(R, Lf), 0.0), 200.0) * 4.0;
  float lace = noise(x0 * 0.35 + vec2(uTime * 0.05, 0.0)) * 0.6 + noise(x0 * 1.7) * 0.4;
  float foam = smoothstep(uFoamAt, uFoamAt - 0.35, det) * smoothstep(0.15, 0.6, lace + 0.25 * smoothstep(uFoamAt, uFoamAt - 0.6, det));
  foam = clamp(foam * uFoam, 0.0, 1.0);
  vec3 foamLit = vec3(0.85, 0.9, 0.92) * (ambient * 1.6 + uSun * max(L.y, 0.0) * 0.8 + vec3(0.8, 0.85, 1.0) * flash * max(dot(n, Lf), 0.2));
  col = mix(col, foamLit, foam);
  float murk = 1.0 - exp(-dist * uFog);
  col = mix(col, skyColor(normalize(vec3(V.x * -1.0, 0.02, V.z * -1.0))) * 0.9, murk);
  gl_FragColor = vec4(col, 1.0);
}`,
});
const seaMesh = new THREE.Mesh(seaGeometry(qualities[quality].mesh), seaMaterial);
seaMesh.frustumCulled = false;
scene.add(seaMesh);

const raft = new THREE.Group();
const logs = new THREE.MeshStandardMaterial({ color: 0x5a3d26, roughness: 0.9 });
for (let i = 0; i < 6; i++) {
  const log = new THREE.Mesh(new THREE.CylinderGeometry(0.17, 0.17, 3.2, 10), logs);
  log.rotation.z = Math.PI / 2;
  log.position.set(0, 0.05, (i - 2.5) * 0.36);
  raft.add(log);
}
const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.07, 4, 8), logs);
mast.position.set(0.4, 2, 0);
raft.add(mast);
const sail = new THREE.Mesh(new THREE.PlaneGeometry(2.4, 2.8), new THREE.MeshStandardMaterial({ color: 0xcfc4a8, side: THREE.DoubleSide, roughness: 1 }));
sail.position.set(0.5, 2.3, 0);
sail.rotation.y = Math.PI / 2 - 0.5;
raft.add(sail);
scene.add(raft);
const hemi = new THREE.HemisphereLight(0x8899aa, 0x101418, 1);
const sunLight = new THREE.DirectionalLight(0xffeedd, 1);
const flashLight = new THREE.PointLight(0xccd8ff, 0, 0, 0);
scene.add(hemi, sunLight, flashLight);

const bolt = new THREE.Line(new THREE.BufferGeometry(), new THREE.LineBasicMaterial({ color: 0xeef2ff, transparent: true }));
bolt.frustumCulled = false;
scene.add(bolt);

const sprayMax = 6000;
const spray = {
  pos: new Float32Array(sprayMax * 3), vel: new Float32Array(sprayMax * 3), life: new Float32Array(sprayMax),
  size: new Float32Array(sprayMax), next: 0, scan: 0,
};
const sprayGeometry = new THREE.BufferGeometry();
sprayGeometry.setAttribute('position', new THREE.BufferAttribute(spray.pos, 3));
sprayGeometry.setAttribute('life', new THREE.BufferAttribute(spray.life, 1));
sprayGeometry.setAttribute('size', new THREE.BufferAttribute(spray.size, 1));
const sprayMaterial = new THREE.ShaderMaterial({
  uniforms: { ...shared, uHang: { value: 2.5 }, uScale: { value: 1 } }, transparent: true, depthWrite: false,
  vertexShader: `attribute float life; attribute float size; uniform float uHang, uScale; varying float vLife;
void main(){ vLife = life / uHang; vec4 mv = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * mv;
  gl_PointSize = life > 0.0 ? min(size * (1.0 + 2.5 * (1.0 - vLife)) * uScale / -mv.z, 160.0) : 0.0; }`,
  fragmentShader: `${skyGlsl} varying float vLife;
void main(){ vec2 p = gl_PointCoord * 2.0 - 1.0; float r = dot(p, p); if (r > 1.0) discard;
  float a = (1.0 - r) * (1.0 - r) * clamp(vLife, 0.0, 1.0) * 0.35;
  vec3 c = vec3(0.8, 0.85, 0.88) * (0.45 * uSky + 0.5 * uSun * max(uSunDir.y, 0.0) + uFlash * 1.5);
  gl_FragColor = vec4(c, a); }`,
});
const sprayPoints = new THREE.Points(sprayGeometry, sprayMaterial);
sprayPoints.frustumCulled = false;
scene.add(sprayPoints);

const post = new THREE.ShaderMaterial({
  uniforms: {
    tScene: { value: target.texture }, uExposure: { value: 1 }, uContrast: { value: 1 }, uSaturation: { value: 1 },
    uTint: { value: 0 }, uVignette: { value: 0 }, uGrain: { value: 0 }, uTime: { value: 0 }, uAspect: { value: 1 },
  },
  vertexShader: 'varying vec2 vUv; void main(){ vUv = uv; gl_Position = vec4(position.xy, 0.0, 1.0); }',
  fragmentShader: `uniform sampler2D tScene; uniform float uExposure, uContrast, uSaturation, uTint, uVignette, uGrain, uTime, uAspect;
varying vec2 vUv;
vec3 aces(vec3 x){ return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float hash(vec2 p){ return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
void main(){
  vec3 c = aces(texture2D(tScene, vUv).rgb * uExposure);
  c = pow(c, vec3(1.0 / 2.2));
  c = (c - 0.5) * uContrast + 0.5;
  float l = dot(c, vec3(0.299, 0.587, 0.114));
  c = mix(vec3(l), c, uSaturation);
  c = mix(c, c * vec3(0.78, 1.02, 1.05) + vec3(0.0, 0.015, 0.025), uTint * (1.0 - l));
  vec2 v = (vUv - 0.5) * vec2(uAspect, 1.0);
  c *= 1.0 - uVignette * smoothstep(0.35, 1.1, length(v));
  c += (hash(vUv * 1000.0 + fract(uTime) * 91.0) - 0.5) * uGrain;
  gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}`,
  depthTest: false, depthWrite: false,
});
const postScene = new THREE.Scene();
const postCamera = new THREE.OrthographicCamera(-1, 1, 1, -1, 0, 1);
postScene.add(new THREE.Mesh(new THREE.PlaneGeometry(2, 2), post));

let current = build(core, sea);
const smallWaves = [];
for (let i = 0; i < smallCount; i++) {
  const length = 0.35 * Math.pow(1.22, i);
  const angle = ((i * 137.5) % 120) - 60;
  const k = (2 * Math.PI) / length, r = (angle * Math.PI) / 180;
  smallWaves.push({ dx: Math.cos(r), dz: Math.sin(r), k, omega: Math.sqrt(9.81 * k), phase0: (i * 2.3999) % (2 * Math.PI), steep: 0.07 });
}

function rebuild() {
  current = build(core, sea);
  shared.uCount.value = current.waves.length;
  current.waves.forEach((w, i) => waveA[i].set(w.dx, w.dz, w.k, w.a));
  shared.uHs.value = current.significant;
  updateStatus();
  updateCli();
}

let time = 1000, flashT = -1, autoFlash = false, nextAuto = 0, viewName = 'aerial';
const flicker = [1, 0.15, 0.9, 0.05, 0.7, 0.3, 0.5, 0.12, 0.25, 0];
let seedStep = 1;
const rnd = () => ((seedStep = (seedStep * 16807) % 2147483647) / 2147483647);

function flashNow() {
  flashT = 0;
  const turn = rnd() * Math.PI * 2, far = 300 + rnd() * 1500;
  const fx = camera.position.x + Math.cos(turn) * far, fz = camera.position.z + Math.sin(turn) * far;
  shared.uFlashPos.value.set(fx, 900, fz);
  const points = [];
  let x = fx, y = 900, z = fz;
  while (y > 0) {
    points.push(new THREE.Vector3(x, y, z));
    x += (rnd() - 0.5) * 70;
    z += (rnd() - 0.5) * 70;
    y -= 30 + rnd() * 50;
  }
  points.push(new THREE.Vector3(x, 0, z));
  bolt.geometry.setFromPoints(points);
}

function updateSpray(dt, phase) {
  const s = spray;
  const wind = 8 + 4 * sea.wind;
  for (let i = 0; i < sprayMax; i++) {
    if (s.life[i] <= 0) continue;
    s.life[i] -= dt;
    const v = i * 3;
    s.vel[v] += (wind - s.vel[v]) * Math.min(1, dt * 0.9);
    s.vel[v + 1] -= 9.81 * dt * 0.35;
    s.vel[v + 2] += (0 - s.vel[v + 2]) * Math.min(1, dt * 0.9);
    s.pos[v] += s.vel[v] * dt;
    s.pos[v + 1] += s.vel[v + 1] * dt;
    s.pos[v + 2] += s.vel[v + 2] * dt;
  }
  if (look.spray <= 0 || sea.wind < 2.4) return;
  const cx = camera.position.x, cz = camera.position.z, reach = 160, grid = 56;
  const tries = Math.round(260 * Math.min(1, (sea.wind - 2.4) / 2));
  for (let t = 0; t < tries; t++) {
    s.scan = (s.scan + 7919) % (grid * grid);
    const gx = (s.scan % grid) / grid - 0.5, gz = Math.floor(s.scan / grid) / grid - 0.5;
    const x = cx + gx * 2 * reach + Math.sin(time * 3.1 + t) * 2, z = cz + gz * 2 * reach + Math.cos(time * 2.7 + t) * 2;
    const p = surfaceAt(current.waves, phase, x, z);
    if (p.det > look.foamAt - 0.15 || p.h < 0.2 * current.significant) continue;
    const count = Math.ceil(look.spray * 3 * Math.min(2, (look.foamAt - p.det) * 4));
    for (let c = 0; c < count; c++) {
      const i = s.next;
      s.next = (s.next + 1) % sprayMax;
      const v = i * 3;
      s.pos[v] = x + p.ox + (rnd() - 0.5) * 3;
      s.pos[v + 1] = p.h + rnd();
      s.pos[v + 2] = z + p.oz + (rnd() - 0.5) * 3;
      s.vel[v] = wind * 0.3 + rnd() * 3;
      s.vel[v + 1] = 2 + rnd() * 5 * Math.min(1.5, sea.wind / 4);
      s.vel[v + 2] = (rnd() - 0.5) * 3;
      s.life[i] = look.sprayLife * (0.6 + rnd() * 0.6);
      s.size[i] = 900 + rnd() * 1600;
    }
  }
}

const views = {
  deck: { label: 'From the raft' },
  low: { label: 'Low, beside', pos: [-28, 5, 18], at: [0, 2, 0] },
  aerial: { label: 'Aerial', pos: [-120, 45, 90], at: [0, 0, 0] },
  down: { label: 'Looking down', pos: [-60, 110, 20], at: [10, 0, 0] },
  across: { label: 'Across the waves', pos: [0, 4, -60], at: [0, 3, 40] },
};
function setView(name) {
  viewName = name;
  const v = views[name];
  controls.enabled = name !== 'deck';
  if (v.pos) {
    camera.position.set(...v.pos);
    controls.target.set(...v.at);
  }
}

const panel = document.getElementById('knobs');
const inputs = [];
for (const [title, obj, rows] of knobs) {
  const h = document.createElement('h2');
  h.textContent = title;
  panel.appendChild(h);
  for (const [key, label, min, max, step] of rows) {
    const row = document.createElement('div');
    row.className = 'row';
    row.innerHTML = `<label>${label}</label><input type="range" min="${min}" max="${max}" step="${step}"><output></output>`;
    const input = row.querySelector('input'), out = row.querySelector('output');
    const show = () => { out.textContent = String(Number((+obj[key]).toPrecision(3))); };
    input.value = obj[key];
    show();
    input.addEventListener('input', () => {
      obj[key] = +input.value;
      show();
      if (obj === sea) rebuild();
      else updateCli();
    });
    inputs.push({ input, obj, key, show });
    panel.appendChild(row);
  }
}
const refreshInputs = () => inputs.forEach(({ input, obj, key, show }) => { input.value = obj[key]; show(); });

const lookDefaults = { ...look };
const presetBox = document.getElementById('presets');
for (const [name, p] of Object.entries(presets)) {
  const b = document.createElement('button');
  b.textContent = name;
  b.onclick = () => {
    Object.assign(sea, core.knobs, p.sea);
    Object.assign(look, lookDefaults, p.look);
    refreshInputs();
    rebuild();
  };
  presetBox.appendChild(b);
}
const viewBox = document.getElementById('views');
for (const [name, v] of Object.entries(views)) {
  const b = document.createElement('button');
  b.textContent = v.label;
  b.onclick = () => setView(name);
  viewBox.appendChild(b);
}
document.getElementById('flash').onclick = flashNow;
document.getElementById('auto').onclick = (e) => {
  autoFlash = !autoFlash;
  e.target.textContent = `Auto: ${autoFlash ? 'on' : 'off'}`;
};
document.getElementById('copy').onclick = async (e) => {
  const cli = document.getElementById('cli');
  try {
    await navigator.clipboard.writeText(cli.value);
    e.target.textContent = 'Copied';
  } catch {
    cli.select();
    e.target.textContent = 'Selected: copy it';
  }
  setTimeout(() => { e.target.textContent = 'Copy'; }, 1800);
};
const snap = document.getElementById('snap');
document.getElementById('shot').onclick = () => {
  snap.querySelector('img').src = renderer.domElement.toDataURL('image/png');
  snap.hidden = false;
};
snap.onclick = () => { snap.hidden = true; };
const qualityBox = document.getElementById('quality');
qualityBox.value = quality;
qualityBox.onchange = () => {
  quality = qualityBox.value;
  seaMesh.geometry.dispose();
  seaMesh.geometry = seaGeometry(qualities[quality].mesh);
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, qualities[quality].pixels));
  resize();
};

const stage = document.getElementById('stage'), refBox = document.getElementById('ref'), thumbs = document.getElementById('thumbs');
const refs = window.SEA_REFS || [];
if (refs.length) document.getElementById('norefs').style.display = 'none';
for (const name of refs) {
  const img = document.createElement('img');
  img.src = `refs/${encodeURIComponent(name)}`;
  img.title = name;
  img.onclick = () => {
    const on = img.classList.contains('on');
    thumbs.querySelectorAll('img').forEach((t) => t.classList.remove('on'));
    if (on) stage.classList.remove('split');
    else {
      img.classList.add('on');
      refBox.style.backgroundImage = `url("${img.src}")`;
      stage.classList.add('split');
    }
    resize();
  };
  thumbs.appendChild(img);
}

const check = matchesCore(core);
function updateStatus() {
  const s = document.getElementById('status');
  const match = check.ok
    ? `<span class="ok">matches the core's sea (worst ${check.worst.toExponential(1)})</span>`
    : `<span class="bad">does not match the core: ${check.why || check.worst}</span>`;
  s.innerHTML = `${match}\n${current.waves.length} waves, height ${current.significant.toFixed(2)} m, peak ${current.peakLength.toFixed(0)} m, Q ${current.q.toFixed(2)}`;
}
function updateCli() {
  const d = core.knobs;
  const flags = [['wind', 'wind'], ['spread', 'spread'], ['width', 'width'], ['hsScale', 'hs'], ['lengthScale', 'length'], ['qScale', 'q'], ['qMax', 'q-max'], ['swellHeight', 'swell'], ['swellLength', 'swell-length'], ['swellTurn', 'swell-turn'], ['sets', 'sets']]
    .filter(([k]) => sea[k] !== d[k] || k === 'wind').map(([k, f]) => `--${f} ${+(+sea[k]).toFixed(4)}`);
  document.getElementById('cli').value = `node tools/sealook/sealook.mjs stats ${flags.join(' ')}`;
}

function resize() {
  const w = view.clientWidth, h = view.clientHeight;
  renderer.setSize(w, h, false);
  const pr = renderer.getPixelRatio();
  target.setSize(Math.floor(w * pr), Math.floor(h * pr));
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
  post.uniforms.uAspect.value = w / h;
}
window.addEventListener('resize', resize);
new ResizeObserver(resize).observe(view);

const asked = new URLSearchParams(location.search);
const preset = presets[asked.get('preset')];
if (preset) {
  Object.assign(sea, core.knobs, preset.sea);
  Object.assign(look, lookDefaults, preset.look);
}
for (const [key, value] of asked) {
  if (key in sea) sea[key] = +value;
  else if (key in look) look[key] = +value;
}
refreshInputs();
rebuild();
setView(views[asked.get('view')] ? asked.get('view') : 'aerial');
if (asked.has('time')) time = +asked.get('time');
if (asked.has('flash')) setTimeout(flashNow, +asked.get('flash') * 1000);
const held = asked.has('lit') ? +asked.get('lit') : null;
if (held !== null) flashNow();
if (asked.has('bare')) {
  document.body.classList.add('bare');
}
resize();

let last = performance.now(), frames = 0, fpsAt = last;
function frame(now) {
  const dt = Math.min(0.05, (now - last) / 1000);
  last = now;
  time += dt * look.speed;
  const phase = phases(current.waves, time);
  phase.forEach((p, i) => waveB[i].set(current.waves[i].q, p, 0, 0));
  smallWaves.forEach((w, i) => {
    const p = w.omega * time + w.phase0;
    smallPhase[i] = p - Math.floor(p / (2 * Math.PI)) * 2 * Math.PI;
    smallA[i].set(w.dx, w.dz, w.k, w.steep / w.k * Math.min(1, 0.3 + sea.wind / 4));
  });

  const h0 = heightAt(current.waves, phase, 0, 0);
  const hx = heightAt(current.waves, phase, 1.5, 0), hz = heightAt(current.waves, phase, 0, 1);
  raft.position.set(0, h0, 0);
  raft.rotation.z = Math.atan2(hx - h0, 1.5);
  raft.rotation.x = -Math.atan2(hz - h0, 1);
  if (viewName === 'deck') {
    camera.position.set(1.7, h0 + 1.9, 0.6);
    camera.lookAt(60, h0 + 1.2 + (hx - h0) * 10, 0);
  } else controls.update();

  const sunUp = (look.sunHeight * Math.PI) / 180, sunTurn = (look.sunTurn * Math.PI) / 180;
  shared.uSunDir.value.set(Math.cos(sunUp) * Math.cos(sunTurn), Math.sin(sunUp), Math.cos(sunUp) * Math.sin(sunTurn));
  shared.uSun.value = look.sun * Math.max(0, Math.min(1, (look.sunHeight + 4) / 8));
  shared.uSky.value = look.sky;
  shared.uSss.value = look.sss;
  shared.uFoamAt.value = look.foamAt;
  shared.uFoam.value = look.foam;
  shared.uFog.value = look.fog;
  shared.uDetail.value = look.detail;
  shared.uTime.value = time;
  shared.uCam.value.copy(camera.position);
  const snap = 0.8;
  shared.uOffset.value.set(Math.round(camera.position.x / snap) * snap, Math.round(camera.position.z / snap) * snap);
  sunLight.position.copy(shared.uSunDir.value).multiplyScalar(100);
  sunLight.intensity = shared.uSun.value * 2;
  hemi.intensity = look.sky * 2.5;

  if (autoFlash && time > nextAuto) {
    flashNow();
    nextAuto = time + 2 + rnd() * 6;
  }
  let flash = 0;
  if (flashT >= 0) {
    flashT += dt;
    const k = Math.floor(flashT / 0.06);
    flash = k < flicker.length ? flicker[k] : 0;
    if (k >= flicker.length) flashT = -1;
  }
  if (held !== null) flash = held;
  shared.uFlash.value = flash;
  bolt.visible = flash > 0.4;
  flashLight.position.copy(shared.uFlashPos.value);
  flashLight.intensity = flash * 6;

  updateSpray(dt * look.speed, phase);
  sprayGeometry.attributes.position.needsUpdate = true;
  sprayGeometry.attributes.life.needsUpdate = true;
  sprayGeometry.attributes.size.needsUpdate = true;
  sprayMaterial.uniforms.uHang.value = look.sprayLife;
  sprayMaterial.uniforms.uScale.value = renderer.getPixelRatio() * (view.clientHeight / 900);

  const p = post.uniforms;
  p.uExposure.value = look.exposure;
  p.uContrast.value = look.contrast;
  p.uSaturation.value = look.saturation;
  p.uTint.value = look.tint;
  p.uVignette.value = look.vignette;
  p.uGrain.value = look.grain;
  p.uTime.value = now / 1000;

  renderer.setRenderTarget(target);
  renderer.render(scene, camera);
  renderer.setRenderTarget(null);
  renderer.render(postScene, postCamera);

  frames++;
  if (now - fpsAt > 500) {
    document.getElementById('fps').textContent = `${Math.round((frames * 1000) / (now - fpsAt))} fps`;
    frames = 0;
    fpsAt = now;
  }
  requestAnimationFrame(frame);
}
requestAnimationFrame(frame);
