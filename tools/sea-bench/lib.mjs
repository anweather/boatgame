// The sea bench's plain parts: the camera as the sea's shader reads it, the sky's light from the six pictures round the eye as SkyAmbient.compute sums it, the far haze's mean, the shadow over the eye, the way the eye looks at each face, and the small waves' steps.
import { camera } from '../sky-bench/lib.mjs';

export const Near = 0.1, Far = 525000;
export const FaceSide = 128, ProbeSide = 128, ProbeLevels = 7;
export const ShadowSpan = 9000, ShadowTexels = 256;

const columns = (rows) => [0, 1, 2, 3].flatMap((c) => rows.map((r) => r[c]));
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

export function eyeGlobals(cam, eye, width, height) {
  const row = (axis, k) => [...axis.map((v) => v * k), -dot(axis, eye) * k];
  return {
    unity_MatrixVP: columns([row(cam.right, 1 / cam.tanRight), row(cam.up, -1 / cam.tanUp), [0, 0, 0, Near], row(cam.forward, 1)]),
    unity_MatrixV: columns([row(cam.right, 1), row(cam.up, 1), row(cam.forward, -1), [0, 0, 0, 1]]),
    unity_MatrixInvV: [...cam.right, 0, ...cam.up.map((v) => -v), 0, ...cam.forward.map((v) => -v), 0, ...eye, 1],
    glstate_matrix_projection: columns([[1 / cam.tanRight, 0, 0, 0], [0, -1 / cam.tanUp, 0, 0], [0, 0, 0, Near], [0, 0, -1, 0]]),
    _ZBufferParams: [-1 + Far / Near, 1, 1 / Near, 1 / Far],
    _ScreenSize: [width, height, 1 / width, 1 / height],
    _ScreenParams: [width, height, 1 + 1 / width, 1 + 1 / height],
  };
}

export const faces = [[0, 0], [90, 0], [180, 0], [270, 0], [0, 90], [0, -90]].map(([yaw, pitch]) => camera({ yaw, pitch, fov: 90, width: 1, height: 1 }));

const basis = ([x, y, z]) => [0.282095, 0.488603 * y, 0.488603 * z, 0.488603 * x, 1.092548 * x * y, 1.092548 * y * z, 0.315392 * (3 * z * z - 1), 1.092548 * x * z, 0.546274 * (x * x - y * y)];
const bandScale = [0.2820, 0.3256, 0.3256, 0.3256, 0.2730, 0.2730, 0.0788, 0.2730, 0.1365];
const belowKept = 0.15;
const luma = (c) => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];

export const shadeKeptBy = (looks) => (looks.split(',').includes('all') ? 0 : 1);

export function skyLight(pictures, side, shadeKept = 1) {
  const sums = Array.from({ length: 9 }, () => [0, 0, 0]), below = [0, 0, 0];
  let weight = 0;
  pictures.forEach((data, f) => {
    const cam = faces[f];
    for (let j = 0; j < side; j++)
      for (let i = 0; i < side; i++) {
        const u = ((i + 0.5) / side) * 2 - 1, v = ((j + 0.5) / side) * 2 - 1;
        const d = [0, 1, 2].map((k) => cam.forward[k] + u * cam.right[k] - v * cam.up[k]);
        const long = Math.hypot(...d), w = 1 / long ** 3, way = d.map((x) => x / long), at = (j * side + i) * 4;
        const under = way[1] < 0, b = basis(way);
        weight += w;
        for (let c = 0; c < 3; c++) {
          const light = data[at + c] * w;
          if (under) below[c] += light;
          for (let k = 0; k < 9; k++) sums[k][c] += light * (under ? belowKept : 1) * b[k];
        }
      }
  });
  const whole = sums[0].map((v, c) => v + below[c] * 0.282095 * (1 - belowKept)), left = luma(sums[0]);
  const norm = ((4 * Math.PI) / weight) * (left > 1e-6 ? (luma(whole) / left) ** shadeKept : 1);
  const s = sums.map((v, k) => v.map((x) => x * norm * bandScale[k]));
  const out = { unity_SHC: [s[8][0], s[8][1], s[8][2], 1] };
  ['r', 'g', 'b'].forEach((name, c) => {
    out[`unity_SHA${name}`] = [s[3][c], s[1][c], s[2][c], s[0][c] - s[6][c]];
    out[`unity_SHB${name}`] = [s[4][c], s[5][c], 3 * s[6][c], s[7][c]];
  });
  return out;
}

export function lightToward(sh, [x, y, z]) {
  return ['r', 'g', 'b'].map((name, c) => {
    const a = sh[`unity_SHA${name}`], b = sh[`unity_SHB${name}`];
    return Math.max(0, a[0] * x + a[1] * y + a[2] * z + a[3] + b[0] * x * y + b[1] * y * z + b[2] * z * z + b[3] * z * x + sh.unity_SHC[c] * (x * x - y * y));
  });
}

export function meanColour(line) {
  const sum = [0, 0, 0], n = line.length / 4;
  for (let i = 0; i < n; i++) for (let c = 0; c < 3; c++) sum[c] += line[i * 4 + c] / n;
  return sum;
}

export function shadowRect(x, z) {
  const texel = ShadowSpan / ShadowTexels;
  return [Math.floor((x - ShadowSpan / 2) / texel) * texel, Math.floor((z - ShadowSpan / 2) / texel) * texel, 1 / ShadowSpan, ShadowTexels];
}

export function shadowOver(picture) {
  const m = ShadowTexels / 2 - 1;
  return [[0, 0], [1, 0], [0, 1], [1, 1]].reduce((sum, [i, j]) => sum + picture[((m + j) * ShadowTexels + m + i) * 4] / 4, 0);
}

export function smallWaveStages(stages = 8) {
  const out = [];
  for (let vertical = 0; vertical < 2; vertical++)
    for (let stage = 0; stage < stages; stage++) out.push({ _Stage: stage, _Vertical: vertical, _First: stage === 0 ? 1 : 0 });
  return out;
}

export function foamShares(texels, channels = 2) {
  let thick = 0, thin = 0, sum = 0;
  const n = texels.length / channels;
  for (let i = 0; i < n; i++) {
    const kept = texels[i * channels];
    sum += kept;
    if (kept > 0.6) thick++;
    if (kept > 0.15) thin++;
  }
  return { thick: thick / n, thin: thin / n, mean: sum / n };
}

export function halves(bytes) {
  return Float32Array.from({ length: bytes.length / 2 }, (_, i) => {
    const h = bytes.readUInt16LE(i * 2), power = (h >> 10) & 31, rest = h & 1023;
    return (h & 0x8000 ? -1 : 1) * (power ? 2 ** (power - 15) * (1 + rest / 1024) : 2 ** -24 * rest);
  });
}

export function laidOf(counted, channels) {
  let sums = 0, reads = 0;
  for (let at = 0; at < counted.length; at += channels) {
    sums += counted[at];
    reads += counted[at + 1];
  }
  const texels = counted.length / channels;
  return { sums: sums / texels, reads: reads / texels, all: sums };
}

export function shrunk(floats, width, height, by) {
  if (by === 1) return floats;
  const w = width / by, h = height / by, out = new Float32Array(w * h * 4);
  for (let y = 0; y < height; y++)
    for (let x = 0; x < width; x++) {
      const to = (Math.floor(y / by) * w + Math.floor(x / by)) * 4, from = (y * width + x) * 4;
      for (let c = 0; c < 4; c++) out[to + c] += floats[from + c] / (by * by);
    }
  return out;
}

export function sprayFades(sprayCs, tornCs) {
  const said = (text, name) => {
    const found = new RegExp(`\\b${name}\\s*=\\s*([\\d.]+)f`).exec(text);
    return found ? Number(found[1]) : 0;
  };
  const own = [said(sprayCs, 'sprayClear'), said(sprayCs, 'sprayFull'), 0, 0], from = said(sprayCs, 'mistFrom');
  return { spray: own, torn: own, drift: [said(sprayCs, 'spindriftClear'), said(sprayCs, 'spindriftFull'), 0, 0], mist: [from * 0.75, from * 0.5, 0, 0], veils: [from * 0.75, from * 0.5, 0, 0], puffs: [said(tornCs, 'PuffClear'), said(tornCs, 'PuffFull'), 0, 0] };
}
