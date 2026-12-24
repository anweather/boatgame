// A table mountain's cloth of cloud laid over the sea bench's picture (brief 407): PeakCap.shader's own pass as it stands, on the whole screen, hidden by the land's depth, where the land's folder holds a cloth.json (core/Experiments/SleepingHill `cloth`).
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { capOnScreen, passProgram } from '../sky-bench/lib.mjs';

export function clothOver({ samplers, run, t, here, scripts, seq, land, sky, skyFolder, globals, into, depth }) {
  const file = land && join(land, 'cloth.json');
  if (!file || !existsSync(file)) return;
  const { side, ...cloth } = JSON.parse(readFileSync(file, 'utf8')), pass = passProgram(readFileSync(join(scripts, 'Sky/Shaders/PeakCap.shader'), 'utf8'), 0), hlsl = join(seq.folder, 'cloth-pass.hlsl');
  writeFileSync(hlsl, capOnScreen(pass.text).replace(/^.*ShaderLibrary\/Random\.hlsl.*$/m, ''));
  for (const [stage, entry, name] of [['vs', pass.vertex, 'vert'], ['ps', pass.fragment, 'frag']])
    run(t.dxc, [...(sky.keyword ? ['-D', `${sky.keyword}=1`] : []), '-spirv', ...(stage === 'ps' ? ['-fvk-use-dx-position-w'] : []), '-HV', '2018', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-T', `${stage}_6_0`, '-E', entry, '-I', join(here, 'include'), '-I', join(scripts, 'Sky/Shaders'), hlsl, '-Fo', join(seq.folder, `cloth.${name}.spv`)], t.env);
  const reflect = JSON.parse(run(t.cross, [join(seq.folder, 'cloth.frag.spv'), '--reflect'], t.env));
  seq.texture('_PeakCapGround', { dims: 2, width: side, height: side, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', path: join(land, 'cloth-ground.f32') });
  seq.known.add('_PeakCapGround');
  for (const { name } of reflect.separate_samplers ?? []) {
    const read = sky.textures[name.replace('sampler', '')];
    samplers[name] ??= read ? `${read.wrap} ${read.filter}` : 'clamp linear';
  }
  for (const { name } of reflect.separate_images ?? []) {
    if (seq.known.has(name) || !sky.textures[name]) continue;
    seq.texture(name, { ...sky.textures[name], path: join(skyFolder, sky.textures[name].file) });
    seq.known.add(name);
  }
  seq.step('cloth.vert.spv', 'cloth', reflect, { globals: { ...globals, ...cloth }, outputs: [into], depth, mix: true });
}
