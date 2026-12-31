// What the ashore bench draws of the dam's island (702) beside its ground, rock and grass: the castle island's built, ground and water shaders in the dam's own forms, the lake's bed, the plants and the falling water, all as they stand in the game, from what Laid/DamScene.cs wrote.
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

const castle = 'CastleIsle/Shown/Shaders';
export const damPasses = [
  ['dambuilt', `${castle}/CastleBuilt.shader`, 0, ['DAM_STONE']], ['dambuiltshadow', `${castle}/CastleBuilt.shader`, 1, []], ['damtrod', `${castle}/CastleGround.shader`, 0, []],
  ['dambed', 'DamIsle/Shown/Shaders/DamBed.shader', 0, []], ['damwater', `${castle}/CastleWater.shader`, 0, []],
  ['damcut', 'Look/Shaders/CutLeaf.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'CUT_GARDEN', 'LEAF_LIT']], ['damcutshadow', 'Look/Shaders/CutLeaf.shader', 1, ['CUT_GARDEN']],
  ['damfalling', 'Land/Shaders/FallingWater.shader', 0, []], ['dammist', 'Land/Shaders/FallingWater.shader', 0, ['_MIST']],
];

const Layouts = { built: '3,3,4,3', trod: '3,3,4,3', bed: '3,3,4,3', lake: '3,3,4,2', stream: '3,3,4,2', overflow: '3,3,4,2', falling: '3,3,4,4', mist: '3,3,4,4' };
const off = (m, eye) => Math.hypot(...eye.map((v, i) => Math.max(m.low[i] - v, 0, v - m.high[i])));

export class Dam {
  static in(folder) { return existsSync(join(folder, 'dam.json')) ? new Dam(folder) : null; }

  constructor(folder) { Object.assign(this, JSON.parse(readFileSync(join(folder, 'dam.json'), 'utf8')), { folder }); }

  begin(seq, w, h) {
    for (const m of this.meshes) seq.lines.push(`mesh ${m.file} ${m.file}.bin ${m.file}-tris.bin ${Layouts[m.kind]}`);
    for (const k of this.kinds) seq.lines.push(`mesh ${k.file} ${k.file}.bin ${k.file}-tris.bin 3,3,4,4,4`);
    seq.texture('_DamSheet', { dims: 2, width: this.sheet[0], height: this.sheet[1], depth: 1, mips: this.sheet[2], channels: 4, wrap: 'clamp', filter: 'linear', path: join(this.folder, 'damsheet.f32') });
    seq.target('beyond', w, h);
    seq.target('beyonddeep', w, h);
    this.placed = new Set();
  }

  plants(seq, e) {
    const mine = this.eyes[Number(e.id.slice(3))];
    if (!this.placed.has(e.id)) for (const [k] of mine.plants) seq.lines.push(`places dam${e.id}-${k} dam${e.id}-${k}.places`);
    this.placed.add(e.id);
    return mine.plants.map(([k, many]) => ({ k: this.kinds[k], places: `dam${e.id}-${k}`, draw: { mesh: this.kinds[k].file, count: this.kinds[k].count, instances: many } }));
  }

  leaves(eye, fine) { return { ...eye, _CutAloneFrom: 6, _AlphaToMaskAvailable: fine > 1 ? 1 : 0, _BenchFine: fine, _BenchSamples: fine > 1 ? 1 : 0, _GardenNight: 0, _GardenLamps: Array(512).fill(0), _StandInLine: [0, 0, 0, 0] }; }

  shadows(seq, reflects, { cast, images, e, fine }) {
    for (const m of this.meshes) if (m.kind === 'built' && off(m, e.eye) < 120) seq.step('dambuiltshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: m.file, count: m.count, cull: true } });
    for (const p of this.plants(seq, e)) if (p.k.shades) seq.step('damcutshadow', reflects, { globals: this.leaves(cast, fine), images: { ...images, _CutSheet: '_DamSheet' }, places: p.places, depth: 'shadow', draw: p.draw });
  }

  draw(seq, reflects, { eye, images, e, fine, clock, wind, sun, matrixV, w, h }) {
    const all = { ...eye, _CastleNight: 0, _EffectTime: clock, _EffectLoop: 0, _DamLevel: this.level }, onto = { images, outputs: ['lit'], depth: 'deep' };
    for (const [kind, pass] of [['built', 'dambuilt'], ['trod', 'damtrod'], ['bed', 'dambed']])
      for (const m of this.meshes) if (m.kind === kind) seq.step(pass, reflects, { ...onto, globals: all, draw: { mesh: m.file, count: m.count, cull: true } });
    for (const p of this.plants(seq, e)) seq.step('damcut', reflects, { ...onto, globals: this.leaves(eye, fine), images: { ...images, _CutSheet: '_DamSheet' }, places: p.places, draw: p.draw });
    this.taken(seq, reflects, eye);
    const near = 0.08, wet = { ...all, unity_MatrixV: matrixV, _ScaledScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _ZBufferParams: [-1, 1, 1 / near, 0], _SunDirection: [...sun, 0] };
    const seen = { ...images, _CameraOpaqueTexture: 'beyond', _CameraDepthTexture: 'beyonddeep' };
    const lies = { lake: { _CastleFades: 1e4, _CastleRuns: 0, _CastleReach: 0.6, _CastleDrinks: this.drinks.lake, _CastleThere: 1, _BenchRaised: [0, this.level, 0, 0] }, stream: { _CastleFades: 14, _CastleRuns: 1, _CastleReach: 0.3, _CastleDrinks: this.drinks.stream, _CastleThere: 1, _BenchRaised: [0, this.flood, 0, 0] }, overflow: { _CastleFades: 1e4, _CastleRuns: 1, _CastleReach: 0.15, _CastleDrinks: [0.55, 0.32, 0.42, 0.38], _CastleThere: this.over, _BenchRaised: [0, 0, 0, 0] } };
    for (const m of this.meshes) if (lies[m.kind] && (m.kind !== 'overflow' || this.over > 0.02)) seq.step('damwater', reflects, { ...onto, images: seen, globals: { ...wet, ...lies[m.kind] }, draw: { mesh: m.file, count: m.count } });
    for (const kind of ['falling', 'mist'])
      for (const m of this.meshes) if (m.kind === kind) seq.step(`dam${kind}`, reflects, { ...onto, images: seen, mix: true, globals: { ...wet, _FallsWind: [wind * 0.8, wind * 0.6, 0, clock], _FallsFacing: [...m.way, -50, 1 - m.seen] }, draw: { mesh: m.file, count: m.count } });
  }

  taken(seq, reflects, eye) {
    seq.step('taken', reflects, { globals: eye, images: { _BlitTexture: 'lit' }, outputs: ['beyond'] });
    seq.step('taken', reflects, { globals: eye, images: { _BlitTexture: 'deep' }, outputs: ['beyonddeep'] });
  }
}
