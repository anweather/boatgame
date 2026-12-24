// A copy of the sky's shaders with the mountain in it (brief 312): what the game would have to change, as a list of small replacements, each failing when the shader no longer holds what it replaces. The game's own files are read and never written.
import { createHash } from 'node:crypto';
import { cpSync, existsSync, mkdirSync, readFileSync, renameSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), scripts = join(here, '../../unity/Assets/Boat/Scripts');

export const changes = {
  'SkyCommon.hlsl': [
    ['the mountain read before the heaps', '#include "HeapShapes.hlsl"', '#include "peak.hlsl"\nstatic float PeakStop = 1.0e9;\n#include "HeapShapes.hlsl"'],
    ['the march stopped by what is solid', 'float stop = min(end, RoofLeft(o, d));', 'float stop = min(min(end, RoofLeft(o, d)), PeakStop);'],
    ['finer steps before something solid', 'float scale = 1.0 / max(_CloudStepScale, 0.1);', 'float scale = 1.0 / max(PeakStop < 9.0e8 ? 4.0 * _CloudStepScale : _CloudStepScale, 0.1);'],
    ['no long first stride toward something solid', 'start + min(ds * EmptyStride, EmptyStrideMost) * jitter;', 'start + (PeakStop < 9.0e8 ? ds : min(ds * EmptyStride, EmptyStrideMost)) * jitter;'],
    ['the coarse far band begun behind the mountain', 'static const float FarBandFrom = 60000.0;', 'static const float FarBandFrom = 80000.0;'],
    ['the belt and the banner', 'heaps = max(heaps - CastClears * smoothstep(0.4, 1.0, cast), 0.0);\n    }', 'heaps = max(heaps - CastClears * smoothstep(0.4, 1.0, cast), 0.0);\n    }\n    float peak = PeakCloud(p);\n    [branch] if (peak > heaps) { heaps = peak; local = saturate((p.y - 1500.0) / 500.0); }'],
    ['how high cloud may stand there', 'return land > 0.0 ? _CloudBase + 0.6', 'if (PeakNear(p.xz)) return PeakTops(p.xz);\n    return land > 0.0 ? _CloudBase + 0.6'],
  ],
  'HeapsDensity.hlsl': [['the lid', '    float tower = smoothstep(0.0, 0.8, towers)', '    low = PeakLidded(p.xz, low);\n    float tower = smoothstep(0.0, 0.8, towers)']],
  'PlainHeaps.hlsl': [
    ['no shortcut round the mountain', 'return close > 0.0;', 'return close > 0.0 || PeakNear(xz);'],
    ['the lid on a plain heap', 'float PlainHeap(float4 field, float air, out float top', 'static float2 PeakHere;\nfloat PlainHeap(float4 field, float air, out float top'],
    ['the lid on a plain heap, laid', '    return heap * smoothstep(0.05, 0.24, heap);', '    top = PeakLidded(PeakHere, top);\n    return heap * smoothstep(0.05, 0.24, heap);'],
    ['the lid on a plain heap, where', 'float3 PlainPlace(float3 p, out float layer, out float2 lean)\n{', 'static float2 PeakHereNow;\nfloat3 PlainPlace(float3 p, out float layer, out float2 lean)\n{\n    PeakHereNow = p.xz;'],
  ],
  'ClearAir.hlsl': [['nor a long stride later', 'return !inFarBand && empty >= EmptyBeforeStriding', 'return PeakStop > 9.0e8 && !inFarBand && empty >= EmptyBeforeStriding'], ['the roof over the mountain', 'if (_CloudRoof <= 0.0) return AnyHeight;', 'if (_CloudRoof <= 0.0 || _PeakAt.z > 0.0) return AnyHeight;']],
};

export function changed(text, list) {
  return list.reduce((t, [what, from, to]) => {
    if (t.split(from).length !== 2) throw new Error(`${what}: the shader holds it ${t.split(from).length - 1} times, not once`);
    return t.replace(from, () => to);
  }, text);
}

export function patched() {
  const read = (f) => readFileSync(join(scripts, 'Sky/Shaders', f), 'utf8').replace(/\r/g, '');
  const texts = Object.fromEntries(Object.entries(changes).map(([f, list]) => [f, changed(read(f), list).replaceAll('PeakHereNow', 'PeakHere')]));
  texts['PlainHeaps.hlsl'] = texts['PlainHeaps.hlsl'].replace('static float2 PeakHere;\nfloat PlainHeap(', 'float PlainHeap(');
  texts['peak.hlsl'] = readFileSync(join(here, 'peak.hlsl'), 'utf8');
  const key = createHash('sha1').update(JSON.stringify(texts)).digest('hex').slice(0, 12), folder = join(here, 'build', `shaders-${key}`), into = join(folder, 'Sky/Shaders');
  if (!existsSync(folder)) {
    const half = `${folder}.${process.pid}`;
    for (const m of ['Sky', 'Air', 'World']) {
      mkdirSync(join(half, m), { recursive: true });
      cpSync(join(scripts, m, 'Shaders'), join(half, m, 'Shaders'), { recursive: true });
    }
    for (const cs of ['ToneCurve.cs', 'CloudsLight.cs']) cpSync(join(scripts, 'Sky', cs), join(half, 'Sky', cs));
    for (const [f, text] of Object.entries(texts)) writeFileSync(join(half, 'Sky/Shaders', f), text);
    if (!existsSync(folder)) renameSync(half, folder);
  }
  return { key, shaders: into };
}
