// What the clouds before land cost, counted (brief 346): node tools/peak-bench/count.mjs [views] prints for each view how much of the picture's traced looks hold something solid with cloud before it to march, and for those the steps, the looks at the clouds and the texture reads, as the sky bench counts the sky's own (bench.mjs draw --count). It counts work, not time.
import { drawnView } from './draw.mjs';

const [only = 'sea-25.noon,sea-8.noon,sea-2.noon,quay.grey,grey.noon,out.late,top.morning', size = '1600x900'] = process.argv.slice(2);

export function told(px) {
  const rays = [];
  let solid = 0;
  for (let i = 0; i < px.length; i += 4) {
    if (px[i] < 0) continue;
    solid++;
    if (px[i] > 0) rays.push([px[i], px[i + 1], px[i + 2]]);
  }
  const of = (k) => { const v = rays.map((r) => r[k]).sort((a, b) => a - b); return `${(v.reduce((a, b) => a + b, 0) / Math.max(v.length, 1)).toFixed(0)} (99th ${(v[Math.floor(v.length * 0.99)] ?? 0).toFixed(0)})`; };
  const all = px.length / 4, reads = rays.reduce((a, r) => a + r[2], 0) / all;
  return `${(100 * solid / all).toFixed(0)}% of the looks hold something solid, ${(100 * rays.length / all).toFixed(0)}% march; a marching look: steps ${of(0)}, looks at cloud ${of(1)}, reads ${of(2)}; over the whole picture ${reads.toFixed(0)} reads a traced look`;
}

if (process.argv[1]?.endsWith('count.mjs')) for (const view of only.split(',')) drawnView(view, { size, frames: 4, counting: true, after: (seq) => console.log(`${view}: ${told(seq.read('counted.f32'))}`) });
