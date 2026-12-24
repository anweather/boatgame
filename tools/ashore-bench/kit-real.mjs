// The houses' own shader counted as the game runs it (#1647, 397): Kit.shader's forward pass with URP's own lighting, not a stand-in, from the package tools/check/unity-compile.mjs fetches. Only what a bench cannot give is changed in a copy: the constants in one block, a cube read as a flat picture, room for 32 lights and not 256, and which lights are near a dot asked of their distance and not of Unity's list by tile and depth.
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { passProgram } from '../sky-bench/lib.mjs';

const parts = ['core', 'universal', 'universal-config'].map((p) => `com.unity.render-pipelines.${p}`);
const Words = ['SHADER_API_VULKAN 1', 'SHADER_TARGET 45', 'UNITY_COMPILER_DXC 1', 'UNITY_REVERSED_Z 1', 'UNITY_UV_STARTS_AT_TOP 1', 'SHADER_STAGE_FRAGMENT 1', '_MAIN_LIGHT_SHADOWS_CASCADE 1', '_ADDITIONAL_LIGHTS 1', '_ADDITIONAL_LIGHT_SHADOWS 1',
  '_CLUSTER_LIGHT_LOOP 1', '_SHADOWS_SOFT 1', '_SCREEN_SPACE_OCCLUSION 1', 'AIR_LOOKS 1', '_LIGHT_LAYERS 1', '_REFLECTION_PROBE_BLENDING 1', '_REFLECTION_PROBE_BOX_PROJECTION 1', '_REFLECTION_PROBE_ATLAS 1'];

const Lists = `
float _BenchLights;
struct ClusterIterator { uint at; float3 p; bool lights; };
ClusterIterator ClusterInit(float2 uv, float3 positionWS, int headerIndex)
{
    ClusterIterator it;
    it.at = 0;
    it.p = positionWS;
    it.lights = headerIndex == 0;
    return it;
}
bool ClusterNext(inout ClusterIterator it, out uint found)
{
    found = 0;
    [loop] while (it.lights && it.at < (uint)_BenchLights)
    {
        float3 off = _AdditionalLightsPosition[it.at].xyz - it.p;
        found = it.at++;
        if (dot(off, off) * _AdditionalLightsAttenuation[found].x < 1.3) return true;
    }
    return false;
}
#endif
#endif
`;

const Vertex = `
struct BenchCorner { float3 at : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 under : TEXCOORD0; float4 sway : TEXCOORD1; };
Varyings BenchVert(BenchCorner i)
{
    Varyings o = (Varyings)0;
    o.positionWS = i.at;
    o.uv = i.at.xz + i.at.y;
    o.normalWS = i.n;
    o.positionCS = BentClip(i.at);
    return o;
}
`;

function changed(file, swaps) {
  let text = readFileSync(file, 'utf8');
  for (const [from, to] of swaps) {
    if (!text.match(from)) throw new Error(`${file} no longer holds ${from}`);
    text = text.replace(from, to);
  }
  writeFileSync(file, text);
}

export function unitys(root, into) {
  const cache = join(root, '.cache/unity-compile'), editor = existsSync(cache) && readdirSync(cache).find((f) => f.startsWith('editor-'));
  if (!editor) throw new Error('Unity\'s own shaders are not here: run node tools/check/unity-compile.mjs once');
  const from = join(cache, editor, 'Editor/Data/Resources/PackageManager/BuiltInPackages'), folder = join(into, 'unitys'), done = join(folder, 'done');
  if (existsSync(done)) return folder;
  rmSync(folder, { recursive: true, force: true });
  mkdirSync(join(folder, 'Packages'), { recursive: true });
  for (const p of parts) cpSync(join(from, p), join(folder, 'Packages', p), { recursive: true, filter: (f) => !/\.\w+$/.test(f.split('/').pop()) || f.endsWith('.hlsl') || /com\.[^/]*$/.test(f) });
  const at = (p) => join(folder, 'Packages', p);
  changed(at(`${parts[0]}/ShaderLibrary/API/Vulkan.hlsl`), [[/#define CBUFFER_START\(name\).*/, '#define CBUFFER_START(name)'], [/#define CBUFFER_END.*/, '#define CBUFFER_END'], [/TextureCube textureName/, 'Texture2D textureName'],
    [/(PLATFORM_SAMPLE_TEXTURECUBE\(.*)coord3\)$/m, '$1(coord3).xy)'], [/(PLATFORM_SAMPLE_TEXTURECUBE_LOD\(.*)coord3, lod\)$/m, '$1(coord3).xy, lod)'], [/(PLATFORM_SAMPLE_TEXTURECUBE_BIAS\(.*)coord3, bias\)$/m, '$1(coord3).xy, bias)']]);
  changed(at(`${parts[2]}/Runtime/ShaderConfig.cs.hlsl`), [[/LIGHT_COUNT_DESKTOP \(256\)/, 'LIGHT_COUNT_DESKTOP (32)']]);
  const clusters = at(`${parts[1]}/ShaderLibrary/Clustering.hlsl`), text = readFileSync(clusters, 'utf8');
  writeFileSync(clusters, text.slice(0, text.indexOf('// internal\nstruct ClusterIterator')) + Lists);
  writeFileSync(done, '');
  return folder;
}

export function kitSource(scripts, words = []) {
  const p = passProgram(readFileSync(join(scripts, 'Materials/Shaders/Kit.shader'), 'utf8'), 0);
  return { text: [...Words, ...words].map((w) => `#define ${w}\n`).join('') + p.text.replaceAll('#include_with_pragmas', '#include') + Vertex, vertex: 'BenchVert', fragment: p.fragment };
}

const Tiles = 4, Near = 0.2, axes = [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]];
const dot = (a, b) => a.reduce((sum, v, i) => sum + v * b[i], 0);
const byColumns = (rows) => [0, 1, 2, 3].flatMap((c) => rows.map((r) => r[c]));

export function fireFaces(fire) {
  return axes.map((ahead, f) => {
    const right = [ahead[2], ahead[0], ahead[1]], up = [ahead[1], ahead[2], ahead[0]], row = (a, more = 0) => [...a, more - dot(a, fire.at)];
    const x = -1 + (2 * (f % Tiles) + 1) / Tiles, y = -1 + (2 * Math.floor(f / Tiles) + 1) / Tiles, w = row(ahead);
    const tiled = (a, at) => row(a).map((v, i) => v / Tiles + at * w[i]), k = Near / (fire.reach - Near), deep = w.map((v, i) => (i === 3 ? k * fire.reach : 0) - k * v);
    const across = tiled(right, x), down = tiled(up, y), half = (r) => r.map((v, i) => 0.5 * v + 0.5 * w[i]);
    return { clip: byColumns([across, down, deep, w]), map: byColumns([half(across), half(down), deep, w]), tile: [x, y, 1 / Tiles, 0] };
  });
}

const bits = (n) => n * 2 ** -149;

export function kitGlobals({ eye, forward, lights, rooms, layers, shadow, faces = [] }) {
  const four = (f) => lights.flatMap(f), wide = 1 / shadow.size;
  return {
    _BaseColor: [0.5, 0.4, 0.3, 1], _BaseMap_ST: [1, 1, 0, 0], _Smoothness: 0.1, _OcclusionStrength: 1, _DetailNormalMapScale: 1, _DetailAlbedoMapScale: 1, _SpecColor: [0.2, 0.2, 0.2, 1],
    unity_RenderingLayer: [bits(layers), 0, 0, 0], _MainLightLayerMask: 1, unity_OrthoParams: [0, 0, 0, 0], unity_LightData: [0, 0, 1, 0], _AmbientOcclusionParam: [1, 0, 0, 0.5], _AlphaToMaskAvailable: 0,
    _BenchLights: lights.length, _AdditionalLightsPosition: four((l) => [...l.at, 1]), _AdditionalLightsColor: four((l) => [...l.colour, 0]), _AdditionalLightsAttenuation: four((l) => [1 / l.reach ** 2, 1, 0, 1]), _AdditionalLightsSpotDir: four(() => [0, 0, 1, 0]),
    _AdditionalLightsLayerMasks: lights.map(() => bits(1)), _AdditionalShadowParams: four((l) => [0.85, l.shades ? 3 : 0, 1, l.shades ? 0 : -1]), _AdditionalShadowFadeParams: [0, 0, 1 / 500, 4.6], _AdditionalShadowmapSize: [1 / 2048, 1 / 2048, 2048, 2048],
    _MainLightShadowParams: shadow.off ? [1, 0, ...shadow.fade] : [1, 3, ...shadow.fade], _MainLightWorldToShadow: shadow.map, _CascadeShadowSplitSpheres0: [...eye, 50], _CascadeShadowSplitSpheres1: [...eye, 0], _CascadeShadowSplitSpheres2: [...eye, 0], _CascadeShadowSplitSpheres3: [...eye, 0],
    _CascadeShadowSplitSphereRadii: [2500, 0, 0, 0], _MainLightShadowmapSize: [wide, wide, shadow.size, shadow.size], _MainLightShadowOffset0: [-wide / 2, -wide / 2, wide / 2, -wide / 2], _MainLightShadowOffset1: [-wide / 2, wide / 2, wide / 2, wide / 2],
    unity_MatrixV: [0, 0, -forward[0], 0, 0, 1, -forward[1], 0, 0, 0, -forward[2], 0, 0, 0, 0, 1],
    _KitIndoorShades: [0.55, 0.3, 0.12, 0.025], _KitIndoorReach: [1.4, 0.85, 0.75, 1.8], _KitHearthGlow: [4.5, 0.6, 1, 0], _KitRoomsLifted: 1.6, _KitRooms: rooms.length, _KitRoomAt: rooms.flatMap((r) => r.at), _KitRoomSize: rooms.flatMap((r) => r.size), _KitRoomDoor: rooms.flatMap((r) => r.door), _KitRoomFire: rooms.flatMap((r) => r.fire),
    _GlossyEnvironmentCubeMap_HDR: [1, 1, 0, 0], _AdditionalLightsWorldToShadow: Array.from({ length: 32 }, (_, i) => faces[i]?.map ?? [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0.5, 0.5, 0.5, 1]).flat(), _KitGroundOn: 1, _KitGroundShore: 1, _PatchOn: 0,
  };
}
