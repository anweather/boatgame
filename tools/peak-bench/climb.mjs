// Into the cloud and out of it with no step (brief 346): node tools/peak-bench/climb.mjs [from] [to] [step] [part/parts] climbs the way and prints at each height how far one sees (where the cloud before the solid things leaves a fiftieth of them; - when all of it is seen), how bright the lower, middle and upper third of the picture are, of 255.
import { drawnView } from './draw.mjs';

const [from = '1350', to = '2200', step = '50', part = '0/1'] = process.argv.slice(2), wide = 320, high = 180, [mine, parts] = part.split('/').map(Number);

export function sightOf(kept, met) {
  const gone = [], left = [];
  for (let i = 0; i < kept.length; i += 4) {
    if (!(met[i] > 0 && met[i] < 500)) continue;
    const through = Math.max(kept[i + 3], 1e-3), km = met[i + 2] - met[i + 1];
    if (through < 0.6 && km > 0) gone.push((met[i + 1] + (km * 3.912) / -Math.log(through)) * 1000);
    else left.push(1);
  }
  return gone.length > left.length ? gone.sort((a, b) => a - b)[gone.length >> 1] : null;
}

const brightness = (px) => [2, 1, 0].map((third) => {
  let sum = 0, n = 0;
  for (let y = Math.floor((third * high) / 3); y < ((third + 1) * high) / 3; y++) for (let x = 0; x < wide; x++, n++) sum += 0.2126 * px[(y * wide + x) * 4] + 0.7152 * px[(y * wide + x) * 4 + 1] + 0.0722 * px[(y * wide + x) * 4 + 2];
  return Math.min(sum / n, 1) ** (1 / 2.2) * 255;
});

if (process.argv[1]?.endsWith('climb.mjs')) for (let h = Number(from) + mine * Number(step); h <= Number(to); h += parts * Number(step)) drawnView(`climb-${h}`, { size: `${wide}x${high}`, frames: 16, after: (seq) => {
  const sight = sightOf(seq.read('told.f32'), seq.read('toldMet.f32'));
  console.log(`${h} m: sees ${sight ? `${sight.toFixed(0)} m` : '-'}, bright ${brightness(seq.read('toned.f32')).map((b) => b.toFixed(0)).join(' ')} (below, ahead, above)`);
} });
