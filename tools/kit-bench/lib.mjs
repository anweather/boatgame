// The kit bench's plain parts: the materials the game's scene lays for each kit look, read from its own files; a painting as linear light with its mips and its mean; the colour a look is given over it (StandInLooks.Under's sum); the workbench's sun and sky as numbers; the camera's and the sun's matrices; where the eye stands for each view; the pad and the figure as meshes; a PNG read.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { inflateSync } from 'node:zlib';

export const linear = (c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4);
export const gamma = (c) => (c <= 0.0031308 ? c * 12.92 : 1.055 * c ** (1 / 2.4) - 0.055);

export function readPng(bytes) {
  const width = bytes.readUInt32BE(16), height = bytes.readUInt32BE(20), kind = bytes[25];
  if (bytes[24] !== 8 || (kind !== 2 && kind !== 6) || bytes[28] !== 0) throw new Error('only an 8-bit RGB or RGBA PNG, not interlaced, is read');
  const each = kind === 2 ? 3 : 4;
  const parts = [];
  for (let at = 8; at < bytes.length;) {
    const size = bytes.readUInt32BE(at), type = bytes.toString('ascii', at + 4, at + 8);
    if (type === 'IDAT') parts.push(bytes.subarray(at + 8, at + 8 + size));
    at += 12 + size;
  }
  const raw = inflateSync(Buffer.concat(parts)), row = width * each, out = Buffer.alloc(row * height);
  for (let y = 0; y < height; y++) {
    const filter = raw[y * (row + 1)];
    for (let x = 0; x < row; x++) {
      const left = x >= each ? out[y * row + x - each] : 0, up = y ? out[(y - 1) * row + x] : 0, both = y && x >= each ? out[(y - 1) * row + x - each] : 0;
      const p = left + up - both, a = Math.abs(p - left), b = Math.abs(p - up), c = Math.abs(p - both);
      const guess = [0, left, up, (left + up) >> 1, a <= b && a <= c ? left : b <= c ? up : both][filter];
      out[y * row + x] = raw[y * (row + 1) + 1 + x] + guess;
    }
  }
  const rgb = Buffer.alloc(width * height * 3);
  for (let i = 0; i < width * height; i++) for (let c = 0; c < 3; c++) rgb[i * 3 + c] = out[i * each + c];
  return { width, height, rgb };
}

const decoded = Float32Array.from({ length: 256 }, (_, i) => linear(i / 255));

export function painting({ width, height, rgb }, { firstRowOnTop, mips = true }) {
  let level = new Float32Array(width * height * 4);
  const mean = [0, 0, 0];
  for (let y = 0; y < height; y++)
    for (let x = 0; x < width; x++) {
      const from = ((firstRowOnTop ? height - 1 - y : y) * width + x) * 3, to = (y * width + x) * 4;
      for (let c = 0; c < 3; c++) {
        level[to + c] = decoded[rgb[from + c]];
        mean[c] += level[to + c] / (width * height);
      }
      level[to + 3] = 1;
    }
  const levels = [level];
  for (let w = width, h = height; mips && (w > 1 || h > 1);) {
    const nw = Math.max(1, w >> 1), nh = Math.max(1, h >> 1), next = new Float32Array(nw * nh * 4);
    for (let y = 0; y < nh; y++)
      for (let x = 0; x < nw; x++)
        for (let c = 0; c < 4; c++) {
          const x1 = Math.min(w - 1, x * 2 + 1), y1 = Math.min(h - 1, y * 2 + 1);
          next[(y * nw + x) * 4 + c] = (level[(y * 2 * w + x * 2) * 4 + c] + level[(y * 2 * w + x1) * 4 + c] + level[(y1 * w + x * 2) * 4 + c] + level[(y1 * w + x1) * 4 + c]) / 4;
        }
    levels.push(next);
    [level, w, h] = [next, nw, nh];
  }
  const data = new Float32Array(levels.reduce((n, l) => n + l.length, 0));
  let at = 0;
  for (const l of levels) {
    data.set(l, at);
    at += l.length;
  }
  return { width, height, mips: levels.length, data, mean };
}

export function under(colour, mean) {
  return colour.map((c, i) => Math.max(linear(c) / Math.max(mean[i], 0.02), 0));
}

export function materialNames(partCs) {
  const names = {};
  for (const m of partCs.matchAll(/looks\[\(int\)KitLook\.(\w+)\]\s*=\s*Look\(KitLook\.\w+,\s*"([^"]+)"/g)) names[m[1]] = m[2];
  return names;
}

export function readMaterial(text) {
  const map = /- _BaseMap:\s*\n\s*m_Texture: \{fileID: \d+(?:, guid: (\w+))?/.exec(text);
  const number = (name) => Number(new RegExp(`- ${name}: ([-\\d.e]+)`).exec(text)[1]);
  return { guid: map?.[1] ?? null, smoothness: number('_Smoothness'), cull: number('_Cull') !== 0 };
}

export function materials(boat) {
  const names = materialNames(readFileSync(join(boat, 'Scripts/Materials/Editor/MaterialLibraryPart.cs'), 'utf8'));
  const textures = join(boat, 'Textures'), byGuid = {};
  for (const f of readdirSync(textures).filter((n) => n.endsWith('.png.meta')))
    byGuid[/guid: (\w+)/.exec(readFileSync(join(textures, f), 'utf8'))[1]] = join(textures, f.slice(0, -5));
  const out = {};
  for (const [look, name] of Object.entries(names)) {
    const file = join(boat, 'Materials', `${name}.mat`);
    if (!existsSync(file)) throw new Error(`the look ${look}'s material ${name}.mat is not in the repository`);
    const m = readMaterial(readFileSync(file, 'utf8'));
    if (m.guid && !byGuid[m.guid]) throw new Error(`${name}.mat's painting is not among Textures`);
    out[look] = { name, ...m, picture: m.guid ? byGuid[m.guid] : null };
  }
  return out;
}

const add = (a, b, k = 1) => a.map((x, i) => x + b[i] * k);
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const unit = (a) => a.map((x) => x / Math.hypot(...a));
const rad = (d) => (d * Math.PI) / 180;

export function workbench(partCs) {
  const colour = (name) => new RegExp(`${name} = new Color\\(([^)]*)\\)`).exec(partCs)[1].split(',').map((v) => parseFloat(v));
  const [pitch, yaw] = /sun\.transform\.rotation = Quaternion\.Euler\(([^)]*)\)/.exec(partCs)[1].split(',').map((v) => parseFloat(v));
  const number = (name) => parseFloat(new RegExp(`${name} = ([-\\d.]+)f`).exec(partCs)[1]);
  return {
    sunHigh: pitch, sunFrom: yaw + 180, sunColour: colour('sun\\.color'), sunStrength: number('sun\\.intensity'),
    sky: colour('ambientSkyColor'), side: colour('ambientEquatorColor'), ground: colour('ambientGroundColor'),
    behind: colour('cam\\.backgroundColor'), fov: number('cam\\.fieldOfView'),
    pad: /"Workbench pad", SceneKit\.Kit\(\), new Color\(([^)]*)\)/.exec(partCs)[1].split(',').map((v) => parseFloat(v)),
    figure: /"Workbench figure", SceneKit\.Kit\(\), new Color\(([^)]*)\)/.exec(partCs)[1].split(',').map((v) => parseFloat(v)),
  };
}

export function toSun({ sunHigh, sunFrom }) {
  const flat = Math.cos(rad(sunHigh));
  return [Math.sin(rad(sunFrom)) * flat, Math.sin(rad(sunHigh)), Math.cos(rad(sunFrom)) * flat];
}

export function skyLight({ sky, side, ground }) {
  const s = sky.map(linear), e = side.map(linear), g = ground.map(linear);
  return {
    mean: e.map((v, i) => v + (s[i] - v + g[i] - v) / 4),
    rise: s.map((v, i) => (v - g[i]) / 2),
    bend: e.map((v, i) => (5 / 16) * (s[i] - v + g[i] - v)),
  };
}

export function basis(eye, at) {
  const forward = unit(add(at, eye, -1));
  const right = Math.abs(forward[1]) > 0.9999 ? [1, 0, 0] : unit(cross([0, 1, 0], forward));
  return { forward, right, up: cross(forward, right) };
}

export const columns = (rows) => [0, 1, 2, 3].flatMap((c) => rows.map((r) => r[c]));

export function seenFrom({ eye, at, fov, width, height, near = 0.1 }) {
  const { forward, right, up } = basis(eye, at);
  const ty = Math.tan(rad(fov) / 2), tx = (ty * width) / height;
  const row = (axis, k) => [axis[0] * k, axis[1] * k, axis[2] * k, -dot(axis, eye) * k];
  const clip = columns([row(right, 1 / tx), row(up, -1 / ty), [0, 0, 0, near], row(forward, 1)]);
  const back = columns([0, 1, 2].map((i) => [right[i] * tx, -up[i] * ty, eye[i] / near, forward[i]]).concat([[0, 0, 1 / near, 0]]));
  return { forward, clip, back };
}

export function seenInWater({ eye, at, fov, width, height }, water) {
  const { forward, right, up } = basis(eye, at);
  const ty = Math.tan(rad(fov) / 2), tx = (ty * width) / height;
  const row = (axis, k) => [axis[0] * k, -axis[1] * k, axis[2] * k, (2 * water * axis[1] - dot(axis, eye)) * k];
  const downMost = Math.max(...[-1, 1].flatMap((a) => [-1, 1].map((b) => -(forward[1] + right[1] * tx * a + up[1] * ty * b))), 0.05);
  const far = row(forward, 1), away = 1 / downMost;
  return columns([row(right, 1 / tx), row(up, -1 / ty), [far[0], far[1] - away, far[2], far[3] + away * water], far]);
}

export function seenFromSun(way, lo, hi, size) {
  const { forward, right, up } = basis(way, [0, 0, 0]);
  const middle = lo.map((v, i) => (v + hi[i]) / 2), reach = Math.hypot(...hi.map((v, i) => v - lo[i])) / 2;
  const row = (axis, k, more) => [axis[0] * k, axis[1] * k, axis[2] * k, -dot(axis, middle) * k + more];
  const across = row(right, 1 / reach, 0), down = row(up, -1 / reach, 0), deep = row(forward, -0.5 / reach, 0.5);
  const half = (r) => r.map((v, i) => v * 0.5 + (i === 3 ? 0.5 : 0));
  return { clip: columns([across, down, deep, [0, 0, 0, 1]]), map: columns([half(across), half(down), deep, [0, 0, 0, 1]]), texel: (2 * reach) / size };
}

export function sidesOf(at, near) {
  const wide = Math.tan(rad(45.5));
  return [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]].map((ahead) => {
    const right = Math.abs(ahead[1]) > 0.5 ? [1, 0, 0] : [0, 1, 0], up = [ahead[1] * right[2] - ahead[2] * right[1], ahead[2] * right[0] - ahead[0] * right[2], ahead[0] * right[1] - ahead[1] * right[0]];
    const row = (axis, k = 1) => [...axis.map((v) => v * k), -dot(axis, at) * k], across = row(right, 1 / wide), down = row(up, -1 / wide), w = row(ahead), half = (r) => r.map((v, i) => 0.5 * v + 0.5 * w[i]);
    return { clip: columns([across, down, [0, 0, 0, near], w]), map: columns([half(across), half(down), [0, 0, 0, near], w]) };
  });
}

function corners(lo, hi) {
  return [0, 1, 2, 3, 4, 5, 6, 7].map((i) => [i & 1 ? hi[0] : lo[0], i & 2 ? hi[1] : lo[1], i & 4 ? hi[2] : lo[2]]);
}

export function fits(view, lo, hi, fill) {
  const { forward, right, up } = basis(view.eye, view.at), ty = Math.tan(rad(view.fov) / 2) * fill, tx = (ty * view.width) / view.height;
  return corners(lo, hi).every((c) => {
    const to = add(c, view.eye, -1), along = dot(to, forward);
    return along > 0.2 && Math.abs(dot(to, right)) <= along * tx && Math.abs(dot(to, up)) <= along * ty;
  });
}

export const personsEye = 1.7;

const ways = { street: [0, -1], left: [-1, 0], back: [0, 1], right: [1, 0], corner: [-0.62, -0.78] };
export const sides = ['street', 'right', 'back', 'left'];

export function stand(name, lo, hi, { fov, width, height, fill = 0.86 }) {
  const way = ways[name];
  if (!way) throw new Error(`no view ${name}: one of ${Object.keys(ways).join(', ')}`);
  const middle = [(lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2];
  const at = name === 'corner' ? [middle[0], hi[1] * 0.45, middle[2]] : middle;
  const from = (d) => ({ eye: [middle[0] + way[0] * d, name === 'corner' ? personsEye : middle[1], middle[2] + way[1] * d], at, fov, width, height });
  let near = 0.5, far = 1000;
  for (let i = 0; i < 40; i++) {
    const d = (near + far) / 2;
    if (fits(from(d), lo, hi, fill)) far = d;
    else near = d;
  }
  return { ...from(far), away: far };
}

export function box(lo, hi) {
  const vertices = [], triangles = [];
  for (let axis = 0; axis < 3; axis++)
    for (const out of [-1, 1]) {
      const n = [0, 0, 0], u = [0, 0, 0], v = [0, 0, 0], start = vertices.length / 8;
      n[axis] = out;
      u[(axis + 1) % 3] = 1;
      v[(axis + 2) % 3] = 1;
      for (const [a, b] of [[0, 0], [1, 0], [1, 1], [0, 1]]) {
        const p = [0, 1, 2].map((i) => (n[i] ? (out > 0 ? hi[i] : lo[i]) : lo[i] + (hi[i] - lo[i]) * (a * u[i] + b * v[i])));
        vertices.push(...p, ...n, 0, 0);
      }
      triangles.push(...(out > 0 ? [0, 1, 2, 0, 2, 3] : [0, 2, 1, 0, 3, 2]).map((i) => i + start));
    }
  return { vertices, triangles };
}

export function capsule(foot, high, thick, around = 20, rings = 6) {
  const r = thick / 2, vertices = [], triangles = [], rows = [];
  for (let i = 0; i <= rings; i++) rows.push([(-Math.PI / 2) * (1 - i / rings), high / 4]);
  for (let i = 0; i <= rings; i++) rows.push([(Math.PI / 2) * (i / rings), (high * 3) / 4]);
  for (const [tilt, y] of rows)
    for (let j = 0; j <= around; j++) {
      const turn = (2 * Math.PI * j) / around, n = [Math.cos(tilt) * Math.cos(turn), Math.sin(tilt), Math.cos(tilt) * Math.sin(turn)];
      vertices.push(foot[0] + n[0] * r, foot[1] + y + (n[1] * high) / 4, foot[2] + n[2] * r, ...unit([n[0] / r, n[1] / (high / 4), n[2] / r]), 0, 0);
    }
  for (let i = 0; i + 1 < rows.length; i++)
    for (let j = 0; j < around; j++) {
      const a = i * (around + 1) + j, b = a + around + 1;
      triangles.push(a, b, a + 1, a + 1, b, b + 1);
    }
  return { vertices, triangles };
}

export function turned(foot, profile, around = 18) {
  const vertices = [], triangles = [];
  for (let i = 0; i < profile.length; i++) {
    const [y, r] = profile[i], [y0, r0] = profile[Math.max(0, i - 1)], [y1, r1] = profile[Math.min(profile.length - 1, i + 1)], lean = [y1 - y0, r0 - r1];
    for (let j = 0; j <= around; j++) {
      const a = (2 * Math.PI * j) / around;
      vertices.push(foot[0] + Math.cos(a) * r, foot[1] + y, foot[2] + Math.sin(a) * r, ...unit([Math.cos(a) * lean[0], lean[1] || 1e-4, Math.sin(a) * lean[0]]), 0, 0);
    }
  }
  for (let i = 0; i + 1 < profile.length; i++)
    for (let j = 0; j < around; j++) {
      const a = i * (around + 1) + j, b = a + around + 1;
      triangles.push(a, b, a + 1, a + 1, b, b + 1);
    }
  return { vertices, triangles };
}

export function person(foot, n) {
  const robes = [[0.62, 0.55, 0.42], [0.42, 0.2, 0.14], [0.3, 0.34, 0.3]];
  return [
    [turned(foot, [[0, 0.17], [0.05, 0.2], [0.7, 0.15], [1.0, 0.145], [1.32, 0.2], [1.42, 0.17], [1.48, 0.07]]), robes[n % 3]],
    [turned(foot, [[1.46, 0.055], [1.52, 0.06], [1.57, 0.1], [1.66, 0.115], [1.74, 0.09], [1.78, 0.02]]), [0.42, 0.27, 0.19]],
    [turned(foot, [[1.68, 0.3], [1.7, 0.31], [1.86, 0.03], [1.87, 0.0]]), [0.66, 0.57, 0.36]],
  ];
}

const digits = ['111101101101111', '010110010010111', '111001111100111', '111001111001111', '101101111001001', '111100111001111', '111100111101111', '111001001001001', '111101111101111', '111101111001111'];

export function number(rgb, width, x, y, n, scale) {
  [...String(n)].forEach((d, k) => {
    for (let i = 0; i < 15; i++)
      if (digits[d][i] === '1')
        for (let sy = 0; sy < scale; sy++)
          for (let sx = 0; sx < scale; sx++) {
            const at = ((y + Math.floor(i / 3) * scale + sy) * width + x + (k * 4 + (i % 3)) * scale + sx) * 3;
            rgb.fill(255, at, at + 3);
          }
  });
}
