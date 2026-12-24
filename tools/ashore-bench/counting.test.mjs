// The counted shader (counting.mjs): a block's sums stand in that block alone, a vector's by its width, a read by itself, and the counts are what is written.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { counting, saidOf, weightOf } from './counting.mjs';

const shader = `               OpName %9 "out.var.SV_Target"
          %1 = OpTypeFloat 32
          %2 = OpTypeVector %1 4
          %3 = OpTypeVector %1 3
          %7 = OpFunction %5 None %6
         %10 = OpLabel
         %11 = OpFMul %3 %20 %21
               OpSelectionMerge %13 None
               OpBranchConditional %30 %12 %13
         %12 = OpLabel
         %14 = OpImageSampleExplicitLod %2 %22 %23 Lod %24
         %15 = OpExtInst %3 %31 Pow %11 %11
               OpBranch %13
         %13 = OpLabel
         %16 = OpPhi %3 %11 %10 %15 %12
               OpStore %9 %25
               OpReturn
               OpFunctionEnd`;

test('each block adds its own sums and reads, after its phis, and the last store writes them', () => {
  const lines = counting(shader).split('\n').map((l) => l.trim());
  const block = (id) => lines.slice(lines.indexOf(`${id} = OpLabel`), lines.findIndex((l, i) => i > lines.indexOf(`${id} = OpLabel`) && /^Op(Branch|Return)/.test(l)));
  const added = (id) => block(id).filter((l) => /OpFAdd/.test(l)).map((l) => lines.find((c) => c.startsWith(`${l.split(' ').at(-1)} = OpConstant`)).split(' ').at(-1));
  assert.deepEqual(added('%10'), ['3']);
  assert.deepEqual(added('%12'), ['9', '1']);
  assert.deepEqual(added('%13'), []);
  assert.match(block('%13')[1], /OpPhi/);
  assert.ok(!lines.includes('OpStore %9 %25'));
});

test('what moves numbers about costs nothing, a dot by what goes in', () => {
  const wide = new Map([['3', 3], ['of20', 3]]);
  assert.deepEqual(weightOf('%5 = OpCompositeExtract %1 %20 0', wide), { sums: 0, reads: 0 });
  assert.deepEqual(weightOf('%5 = OpDot %1 %20 %21', wide), { sums: 3, reads: 0 });
});

test('the counts are said over the pixels drawn, and by the dearest of each group', () => {
  const px = new Float32Array([100, 2, 0, 1, 300, 4, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1]);
  const one = saidOf(px, 2), group = saidOf(px, 2, 2);
  assert.deepEqual([one.share, one.sums, one.reads], [0.5, 200, 3]);
  assert.equal(group.sums, 300);
});
