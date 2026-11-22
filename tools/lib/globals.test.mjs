import { test } from 'node:test';
import assert from 'node:assert/strict';
import { writes, writers, findings } from './globals.mjs';

const a = `public class Sky : MonoBehaviour { static readonly int FlashId = Shader.PropertyToID("_FlashColor"), AirId = Shader.PropertyToID("_Air");
void Update() { Shader.SetGlobalColor(FlashId, c); Shader.SetGlobalVector("_Air", v); } }`;
const b = `public class Lightning : MonoBehaviour { static readonly int Id = Shader.PropertyToID("_FlashColor");
void Update() { Shader.SetGlobalColor(Id, c); } }`;
const c = `public class Clouds : ScriptableRendererFeature { void Pass(CommandBuffer cmd) { cmd.SetGlobalFloat("_Air", 1f); } }`;

test('each shader global with the class that writes it, by name or by id', () => {
  assert.deepEqual(writes('Sky.cs', a).map((w) => [w.name, w.writer]), [['_FlashColor', 'Sky'], ['_Air', 'Sky']]);
  assert.deepEqual(writes('Clouds.cs', c).map((w) => [w.name, w.writer]), [['_Air', 'Clouds']]);
});

test('a global with two writers is an error, but for those known, which warn', () => {
  const by = writers([['Sky.cs', a], ['Lightning.cs', b], ['Clouds.cs', c]]);
  const f = findings(by);
  assert.equal(f.errors.length, 1);
  assert.match(f.errors[0], /^_Air: written by Clouds and Sky/);
  assert.equal(f.warnings.length, 1);
  assert.match(f.warnings[0], /^_FlashColor: written by Lightning and Sky/);
  assert.equal(findings(writers([['Sky.cs', a]])).errors.length, 0);
});
