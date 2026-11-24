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

test('a global written after a render pass, through a choice of two ids, an array of ids or a helper that forwards its id is found; one that cannot be named is an error (T59)', () => {
  const clouds = `public class CloudFeature : ScriptableRendererFeature { static readonly int CloudsId = Shader.PropertyToID("_CloudsTex"), RaysId = Shader.PropertyToID("_CloudRaysTex");
void Record(IRasterRenderGraphBuilder builder) { builder.SetGlobalTextureAfterPass(next, CloudsId); builder.SetGlobalTextureAfterPass(raysNext, RaysId); } }`;
  const sea = `public class Sea : MonoBehaviour { static readonly int StreakAId = Shader.PropertyToID("_SeaStreakA"), StreakBId = Shader.PropertyToID("_SeaStreakB");
void Update() { for (int i = 0; i < 2; i++) Shader.SetGlobalVector(i == 0 ? StreakAId : StreakBId, new Vector4(1f, 0f, 0f, 0f)); } }`;
  const small = `public class SmallWaves : MonoBehaviour { static readonly int[] SquareIds = { Shader.PropertyToID("_SeaSmall0"), Shader.PropertyToID("_SeaSmall1") };
void Update() { for (int i = 0; i < 2; i++) Shader.SetGlobalTexture(SquareIds[i], squares[i]); } }`;
  const sky = `public class Sky : MonoBehaviour { static readonly int SunId = Shader.PropertyToID("_SunDisc");
void SetF(int id, float v) { material.SetFloat(id, v); Shader.SetGlobalFloat(id, v); }
void Update() { SetF(SunId, 1f); SetF(Shader.PropertyToID("_Night"), 0f); } }`;
  assert.deepEqual(writes('CloudFeature.cs', clouds).map((w) => w.name), ['_CloudsTex', '_CloudRaysTex']);
  assert.deepEqual(writes('Sea.cs', sea).map((w) => w.name), ['_SeaStreakA', '_SeaStreakB']);
  assert.deepEqual(writes('SmallWaves.cs', small).map((w) => w.name), ['_SeaSmall0', '_SeaSmall1']);
  assert.deepEqual(writes('Sky.cs', sky.replace('SetF(Shader.PropertyToID("_Night"), 0f);', '')).map((w) => w.name), ['_SunDisc']);
  const lost = `public class Odd : MonoBehaviour { void Update() { Shader.SetGlobalFloat(Ids.Far, 1f); } }`;
  const f = findings(writers([['Odd.cs', lost], ['Sea.cs', sea]]));
  assert.equal(f.errors.length, 1);
  assert.match(f.errors[0], /cannot name: Odd\.cs:1 \(Odd\) writes Ids\.Far/);
  const twice = findings(writers([['Sea.cs', sea], ['Other.cs', 'public class Other : MonoBehaviour { void Update() { Shader.SetGlobalVector("_SeaStreakB", v); } }']]));
  assert.match(twice.errors[0], /^_SeaStreakB: written by Other and Sea/);
});
