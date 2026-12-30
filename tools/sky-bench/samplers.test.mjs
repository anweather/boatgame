// Which way a picture is read (repeated or held at its edge) is the shader's sampler of that picture's own name, as Unity binds it. A picture read dot by dot has no sampler and may not touch another's: _CloudOpen once held the clouds' repeating noise at its edge, and the bench drew stripes the game never had (docs/research/looks/no-stripes/README.md).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { Sequence } from './bench.mjs';

const dot = { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, filter: 'linear', data: new Float32Array(4) };

function linesOf(images, samplers) {
  const folder = mkdtempSync(join(tmpdir(), 'samplers-'));
  try {
    const seq = new Sequence(folder);
    seq.known = new Set(['_Noise', '_Foot']);
    seq.texture('_Noise', { ...dot, wrap: 'repeat' });
    seq.texture('_Foot', { ...dot, wrap: 'repeat' });
    seq.blacks();
    seq.pass('trace', { ubos: [], types: {}, separate_images: images, separate_samplers: samplers }, { vert: 'v', globals: {}, outputs: ['out'], images: {} });
    return seq.lines.filter((l) => /^(bind|image|sampler) /.test(l));
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

test('a picture with no sampler of its own leaves the others\' as they are', () => {
  assert.deepEqual(linesOf([{ name: '_Noise', binding: 1, type: 'texture3D' }, { name: '_Open', binding: 3, type: 'texture2D' }], [{ name: 'sampler_Noise', binding: 2 }]), ['bind 1 2 _Noise', 'image 3 black']);
});

test('a sampler whose picture the shader leaves out reads as that picture would', () => {
  assert.deepEqual(linesOf([{ name: '_Fields', binding: 1, type: 'texture2D' }], [{ name: 'sampler_Foot', binding: 2 }]), ['sampler 2 repeat linear', 'image 1 black']);
});
