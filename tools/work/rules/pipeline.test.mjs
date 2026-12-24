// The rule on the renderer's settings (tools/work/rules/pipeline.mjs): the asset in the repository holds every kept number, a tool's leftover fails on its line, and no tool puts the shadows' range back to what it happened to find.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { PipelineFile, kept, pipelineFindings } from './pipeline.mjs';

const root = fileURLToPath(new URL('../../../', import.meta.url));
const asset = readFileSync(root + PipelineFile, 'utf8');

test("the renderer's settings hold every kept number", () => {
  assert.deepEqual(pipelineFindings(asset).errors, []);
});

test("a tool's leftover fails, on its line, and says how to put it back", () => {
  const left = pipelineFindings(asset.replace('m_ShadowDistance: 50', 'm_ShadowDistance: 260')).errors;
  assert.equal(left.length, 1);
  assert.match(left[0], /PC_RPAsset\.asset:\d+: .*m_ShadowDistance is 260, kept at 50/);
  assert.match(left[0], /git checkout/);
});

test('a setting that is gone fails too', () => {
  assert.match(pipelineFindings(asset.replace(/^.*m_MSAA:.*$/m, '')).errors[0], /m_MSAA is nothing, kept at 4/);
});

test("a tool that moves the shadows' range ends on the kept one", () => {
  const files = execFileSync('git', ['ls-files', 'tools'], { cwd: root, encoding: 'utf8' }).split('\n').filter((p) => p.endsWith('.mjs') && !p.startsWith('tools/work/rules/'));
  let moving = 0;
  for (const p of files) {
    const text = readFileSync(root + p, 'utf8');
    if (!/\.shadowDistance = /.test(text)) continue;
    moving++;
    assert.match(text, /kept as pipeline/, p);
    assert.match(text, /pipeline\.m_ShadowDistance/, p);
  }
  assert.ok(moving >= 2);
});
