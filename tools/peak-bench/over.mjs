// The mountain's pass in the sea bench (brief 312): the clouds and the mist in front of what is solid, laid over the drawn picture by over.hlsl, compiled with the shaders the bench is given (SKY_BENCH_SHADERS, a patched copy).
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, skyReady } from '../sky-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url));

export function peakOver({ t, seq, spv, sky, skyFolder, keyword, reflects, globals, lit, deep, wide, high }) {
  const shaders = process.env.SKY_BENCH_SHADERS;
  if (!shaders) throw new Error('the mountain is drawn with the patched shaders: go through tools/peak-bench/draw.mjs');
  const out = join(spv, 'peakover.frag.spv');
  run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-T', 'ps_6_0', '-E', 'PeakOver', ...(keyword ? ['-D', `${keyword}=1`] : []), '-I', join(here, '../sky-bench/include'), '-I', shaders, join(here, 'over.hlsl'), '-Fo', out], t.env);
  const reflect = JSON.parse(run(t.cross, [out, '--reflect'], t.env));
  for (const [name, tex] of Object.entries(sky.textures)) {
    if (seq.known.has(name)) continue;
    seq.texture(name, { ...tex, path: join(skyFolder, tex.file) });
    seq.known.add(name);
  }
  skyReady(seq, reflects, globals);
  seq.target('peaked', wide, high);
  seq.pass('peakover', reflect, { vert: 'whole.vert.spv', globals: { ...globals, _CloudStepScale: 1, _CloudStepsMost: 0, _PeakSize: [wide, high, 0, 0] }, outputs: ['peaked'], images: { _PeakLit: lit, _PeakDeep: deep, _PeakBehind: 'behind' } });
  return 'peaked';
}

