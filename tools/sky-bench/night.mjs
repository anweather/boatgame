// How much light the sky's small picture holds beside the drawn sky (#1632): the six faces the game's reflection and its light in the shade are made from, 128 dots a side, and the sky one sees at the fineness of a 1080 screen, each summed over the upper half; with the stars and without. Usage: tools/sky-bench/README.md.
import { readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, compiledOnce, inputs, skyBegun, skyPasses, skyReady, tools } from './bench.mjs';
import { camera, cameraPush, looksOf } from './lib.mjs';
import { FaceSide, faces, lightToward, skyLight } from '../sea-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const Seen = 1870, Frames = 4;
export const luma = (c) => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];

export const moments = {
  'midnight, no moon': { hour: '0', month: '0.5' },
  'nine, half a moon': { hour: '21', month: '0.75' },
  'midnight, full moon': { hour: '0', month: '0.02' },
  'dusk, no moon': { hour: '18.7', month: '0.5' },
  noon: { hour: '12', month: '0.5' },
};

export function heldOver(px, side, cam) {
  let sum = 0, weight = 0;
  for (let j = 0; j < side; j++)
    for (let i = 0; i < side; i++) {
      const u = ((i + 0.5) / side) * 2 - 1, v = ((j + 0.5) / side) * 2 - 1;
      if (cam.forward[1] + u * cam.right[1] - v * cam.up[1] <= 0) continue;
      const w = (1 + u * u + v * v) ** -1.5, at = (j * side + i) * 4;
      sum += w * luma([px[at], px[at + 1], px[at + 2]]);
      weight += w;
    }
  return { sum, weight };
}

const meanOf = (parts) => parts.reduce((s, p) => s + p.sum, 0) / parts.reduce((s, p) => s + p.weight, 0);

function begun(t, { hour, month, weather = 'overcast=0,mid=0' }) {
  const folder = inputs(t, { seed: '1', world: '2400', hour, x: '455.7', z: '372.2', eye: '1.7', weather, looks: `${looksOf('all').sky},evening-light`, month });
  const given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8')), { folder: spv, reflects } = compiledOnce(t, { defines: [given.keyword].filter(Boolean) });
  const base = given.globals, night = base._Night, run = join(here, 'build', `night-${process.pid}`);
  return { base, reflects, run, kinds: { all: night, starless: [night[0], 0, night[2], night[3]] }, sequence: () => skyBegun(new Sequence(run, spv), given.textures, folder) };
}

export function smallHeld(t, starsHeld, moment) {
  const { base, reflects, run, kinds, sequence } = begun(t, moment), small = sequence(), march = starsHeld ? 'skymarch-held' : 'skymarch', out = {};
  try {
    skyReady(small, reflects, base);
    for (const [kind, _Night] of Object.entries(kinds))
      faces.forEach((face, i) => {
        small.target(`${kind}${i}`, FaceSide, FaceSide);
        small.pass(march, reflects[march], { vert: 'camera.vert.spv', globals: { ...base, _CloudStepScale: 0.35, _Night }, push: cameraPush(face), outputs: [`${kind}${i}`], images: {} });
        small.lines.push(`save ${kind}${i} ${kind}${i}.f32`);
      });
    small.run(t);
    for (const kind of Object.keys(kinds)) {
      const pictures = faces.map((_, i) => small.read(`${kind}${i}.f32`));
      out[kind] = meanOf(pictures.slice(0, 5).map((px, i) => heldOver(px, FaceSide, faces[i])));
      if (kind === 'all') out.onThings = luma(lightToward(skyLight(pictures, FaceSide, base._LandShade[3]), [0, 1, 0])) * (starsHeld ? base._BenchNightKept[0] : 1);
    }
  } finally {
    rmSync(run, { recursive: true, force: true });
  }
  return { sun: base._TrueSun[1], moon: base._MoonDir[1], small: out.all, smallStars: out.all - out.starless, onThings: out.onThings };
}

export function seenHeld(t, moment) {
  const { base, reflects, run, kinds, sequence } = begun(t, moment), seen = { all: [], starless: [] };
  try {
    faces.slice(0, 5).forEach((_, i) => {
      const cam = camera({ yaw: [0, 90, 180, 270, 0][i], pitch: i === 4 ? 90 : 0, fov: 90, width: Seen, height: Seen });
      for (const kind of Object.keys(kinds)) {
        const one = sequence();
        skyPasses(one, reflects, { base, sets: { _Night: kinds[kind] }, cam, width: Seen, height: Seen, frames: Frames, direct: false, stars: true });
        one.lines.push('save sky sky.f32');
        one.run(t);
        seen[kind].push(heldOver(one.read('sky.f32'), Seen, cam));
      }
    });
  } finally {
    rmSync(run, { recursive: true, force: true });
  }
  return { seen: meanOf(seen.all), seenStars: meanOf(seen.all) - meanOf(seen.starless) };
}

const said = (m) => Object.entries(m).map(([k, v]) => `${k} ${v.toFixed(4)}`).join(', ');

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), hours = args.indexOf('--hours'), t = tools();
  if (hours >= 0) {
    const [from, to, step, month] = args[hours + 1].split(',').map(Number);
    for (let h = from; h <= to + 1e-6; h += step) {
      const moment = { hour: ((h + 24) % 24).toFixed(2), month: String(month) }, was = smallHeld(t, false, moment), now = smallHeld(t, true, moment);
      console.log(`${moment.hour}: sun ${now.sun.toFixed(3)}, moon ${now.moon.toFixed(3)}, on things ${was.onThings.toFixed(4)} to ${now.onThings.toFixed(4)}, the small picture ${was.small.toFixed(4)} to ${now.small.toFixed(4)}`);
    }
  } else
    for (const [name, moment] of Object.entries(moments).filter(([n]) => !args.length || args.some((a) => n.includes(a))))
      console.log([`${name}, as one sees it: ${said(seenHeld(t, moment))}`, `  before: ${said(smallHeld(t, false, moment))}`, `  after: ${said(smallHeld(t, true, moment))}`].join('\n'));
}
