// The lines a shader's work lies on (lines.mjs): each block's sums under the line they came from, a block in a loop counted by how often it ran, and the marks read back from a picture.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { blocksOf, byLine, hitsIn, marked, roundsOf } from './lines.mjs';

const shader = `         %40 = OpString "a/folder/Sea.hlsl"
               OpName %9 "out.var.SV_Target"
          %1 = OpTypeFloat 32
          %2 = OpTypeVector %1 4
          %3 = OpTypeVector %1 3
          %7 = OpFunction %5 None %6
         %10 = OpLabel
               OpLine %40 12 1
         %11 = OpFMul %3 %20 %21
               OpBranch %12
         %12 = OpLabel
               OpLoopMerge %14 %13 None
               OpBranch %13
         %13 = OpLabel
               OpLine %40 30 1
         %15 = OpImageSampleExplicitLod %2 %22 %23 Lod %24
         %16 = OpFAdd %1 %25 %26
               OpBranch %12
         %14 = OpLabel
         %17 = OpFAdd %1 %25 %26
               OpStore %9 %27
               OpReturn
               OpFunctionEnd`;

test('each sum lies on its line, and a block knows whether it loops', () => {
  const { text, blocks } = blocksOf(shader);
  assert.ok(!text.includes('OpLine'));
  assert.deepEqual(blocks.map((b) => [b.id, b.loops]), [['10', false], ['12', true], ['13', true], ['14', false]]);
  assert.deepEqual(blocks[0].costs.get('Sea.hlsl:12'), { sums: 3, reads: 0 });
  assert.deepEqual(blocks[2].costs.get('Sea.hlsl:30'), { sums: 1, reads: 1 });
});

test('what the marked shader writes is read back as how often each block ran', () => {
  const { text, blocks } = blocksOf(shader), rounds = roundsOf(blocks);
  assert.equal(rounds.length, 1);
  assert.match(marked(text, rounds[0]), /OpCompositeConstruct/);
  const [once, looped] = rounds[0], px = new Float32Array([once[0].by + once[1].by, 7 * looped[0].by, 0, 1, 0, 0, 0, 1]);
  const { hits, dots } = hitsIn(px, rounds[0], (i) => i === 0);
  const lines = Object.fromEntries(byLine(blocks, hits, dots).map((l) => [l.at, [l.sums, l.reads]]));
  assert.deepEqual(lines['Sea.hlsl:12'], [3, 0]);
  assert.deepEqual(lines['Sea.hlsl:30'], [8, 7]);
});
