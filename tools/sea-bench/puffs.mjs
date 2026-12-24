// The see-through things over the home island laid over the sea bench's picture (--puffs smoke|cap|both, #1689): Smoke.shader's and FarCap.shader's own passes compiled as they stand and mixed in back to front, the meshes from Inputs/PuffsLaid.cs. SEA_BENCH_PUFFS names another checkout's Scripts folder, to set two versions beside each other.
import { readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { passProgram } from '../sky-bench/lib.mjs';

const kinds = { smoke: ['Land/Shaders/Smoke.shader', []], cap: ['Far/Shaders/FarCap.shader', ['-D', 'BENCH_CAP=1']] };
const still = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];

export function puffsOver({ run, t, here, scripts, spv, seq, sea, globals, into, depth }) {
  const from = process.env.SEA_BENCH_PUFFS ?? scripts, reflects = {};
  for (const kind of new Set(sea.puffs.map((p) => p.name.replace(/\d+$/, '')))) {
    const [file, defines] = kinds[kind], pass = passProgram(readFileSync(join(from, file), 'utf8'), 0), hlsl = join(seq.folder, `${kind}-pass.hlsl`);
    writeFileSync(hlsl, `${pass.text}\n${readFileSync(join(here, 'puffs.hlsl'), 'utf8')}`);
    for (const [stage, entry, name] of [['vs', 'BenchVert', 'vert'], ['ps', pass.fragment, 'frag']])
      run(t.dxc, [...defines, '-spirv', ...(stage === 'ps' ? ['-fvk-use-dx-position-w'] : []), '-HV', '2018', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-T', `${stage}_6_0`, '-E', entry, '-I', join(here, 'include'), '-I', join(from, file, '..'), hlsl, '-Fo', join(seq.folder, `puffs-${kind}.${name}.spv`)], t.env);
    reflects[kind] = JSON.parse(run(t.cross, [join(seq.folder, `puffs-${kind}.frag.spv`), '--reflect'], t.env));
  }
  for (const p of sea.puffs) {
    const kind = p.name.replace(/\d+$/, '');
    seq.lines.push(`mesh ${p.name} ${p.name}-vertices.bin ${p.name}-triangles.bin 3,4,2`);
    seq.step(`puffs-${kind}.vert.spv`, `puffs-${kind}`, reflects[kind], { globals: { ...globals, _FarCap: [...p.cap.slice(0, 3), globals._Night[0]], unity_ObjectToWorld: still }, outputs: [into], depth, mix: true });
    seq.lines.push(`draw ${p.name} 0 ${p.count} ${kind === 'cap' ? 1 : 0}`);
  }
}
