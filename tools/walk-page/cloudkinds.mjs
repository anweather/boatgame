// The march of the clouds in the few kinds a browser asks for one at a time (which sky, and whether the eye is above, within or under them): what the page never changes is written into the shaders as a fixed number, and what a kind never meets is left out, so Windows' slow compiler reads a tenth of it. Every number comes from page/clouds/light.json and every map it leaves out is empty there: clouds.test.mjs holds both.
import { cpSync, readFileSync, writeFileSync, existsSync, readdirSync } from 'node:fs';
import { join } from 'node:path';

export const Skies = { whole: ['whole'], broken: ['broken'], storm: ['storm'] };
export const Places = ['above', 'within', 'under'];
export const kindsOf = () => Object.keys(Skies).flatMap((sky) => Places.map((place) => ({ name: `march-${sky}-${place}`, sky, place })));

const Always = ['_CloudFluff', '_CloudSea', '_CirrusCombed', '_FogDrifts', '_SunDim', '_CloudRegionRect', '_CloudBase', '_CloudTop', '_CloudCoverage', '_CloudDensity', '_CloudLight', '_CirrusCover', '_WorldShape', '_CloudBy', '_CloudRoof'];
const Stormless = ['_CloudLand4', '_StormAfar', '_StormAfarLife', '_StormAfarWay'], BySky = { whole: Stormless, broken: Stormless, storm: ['_StormAfarLife', '_StormAfarWay'] };
export const NeverTold = ['_StormMurk', '_RaysFaded', '_GreenFlash', '_SeaLevel', '_Air', '_AirAloft', '_FogLook', '_FlashPlace'];
export const Named = [...Always, ...new Set(Object.values(BySky).flat())];

export function heldIn(light, sky) {
  const weathers = sky ? Skies[sky] : Object.keys(light.weathers), names = [...Always, ...(sky ? BySky[sky] : [])], each = weathers.flatMap((w) => Object.values(light.weathers[w].moons));
  const held = Object.fromEntries(names.map((n) => {
    const [first, ...rest] = each.map((m) => m.still[n]);
    if (!first || rest.some((v) => !v || v.some((x, i) => x !== first[i]))) throw new Error(`${n} is not one number in ${weathers}`);
    return [n, first];
  }));
  return { ...held, ...Object.fromEntries(NeverTold.map((n) => [n, null])) };
}

const number = (v) => (Number.isInteger(v) ? `${v}.0` : String(v));

function written(kind, name, many, value) {
  const wide = Number(kind.slice(5) || 1), one = (at) => (value ? (wide === 1 ? number(value[at]) : `float${wide}(${Array.from({ length: wide }, (_, i) => number(value[at + i] ?? 0)).join(', ')})`) : `(${kind})0.0`);
  return `static const ${kind} ${name}${many ? `[${many}]` : ''} = ${many ? `{ ${Array.from({ length: many }, (_, k) => one(k * wide)).join(', ')} }` : one(0)};`;
}

export function holding(text, held, found = new Set()) {
  return text.replace(/^(float[234]?) (_\w+(?:\[\d+\])?(?:, *_\w+(?:\[\d+\])?)*);$/gm, (whole, kind, list) => {
    const names = list.split(',').map((n) => /(\w+)(?:\[(\d+)\])?/.exec(n)), still = names.filter(([, n]) => n in held), told = names.filter(([, n]) => !(n in held));
    if (!still.length) return whole;
    still.forEach(([, n]) => found.add(n));
    return [...(told.length ? [`${kind} ${told.map(([n]) => n).join(', ')};`] : []), ...still.map(([, n, many]) => written(kind, n, Number(many ?? 0), held[n]))].join('\n');
  });
}

const swap = (text, from, to) => {
  if (!text.includes(from)) throw new Error(`the sky's shaders no longer say: ${from}`);
  return text.replace(from, () => to);
};
const bodyOf = (text, head, made) => {
  const at = text.indexOf(`${head}\n{`), end = text.indexOf('\n}', at);
  if (at < 0) throw new Error(`the sky's shaders no longer have ${head}`);
  return `${text.slice(0, at)}${head}\n{\n${made(text.slice(at + head.length + 3, end))}${text.slice(end)}`;
};
const OnlyDamp = (body) => {
  const at = body.lastIndexOf('return '), end = body.lastIndexOf(';');
  return `${body.slice(0, at)}return (${body.slice(at + 7, end)}) * float4(1.0, 0.0, 0.0, 1.0);`;
};

export const Lighter = {
  'SkyTufts.hlsl': (t) => swap(swap(t, '    [unroll] for (int r = -1; r <= 1; r++)\n    {\n', '    [loop] for (int near = 0; near < 9; near++)\n    {\n        int r = near / 3 - 1, c = near % 3 - 1;\n'), '        [unroll] for (int c = -1; c <= 1; c++)\n', ''),
  'SkyCommon.hlsl': (t) => [
    [', decks[6];', ';'],
    ['    [unroll] for (int j = 0; j < 6; j++) decks[j] = DeckAcross(_WorldSpaceCameraPos.xz + way * (1500.0 * exp2(j)), max(j - DeckFineSamples + 1, 1));\n    [unroll] for (int k', '    [loop] for (int k'],
    ['float here = decks[k];', 'float here = DeckAcross(_WorldSpaceCameraPos.xz + way * t, max(k - DeckFineSamples + 1, 1));'],
  ].reduce((all, [from, to]) => swap(all, from, to), t),
};

const NoPlain = {
  'PlainHeaps.hlsl': (t) => swap(t, 'static bool PlainHere = false, ', 'static const bool PlainHere = false;\nstatic bool '),
  'ClearAir.hlsl': (t) => swap(swap(t, 'bool known = _CloudRegionRect.w > 0.5, land', 'const bool known = true;\n    bool land'), '    PlainHere = known && roof.g > 0.5 && !land;\n', ''),
  'SkyCommon.hlsl': (t) => t.replace(/^ *PlainHere = (?:true|false);\n/gm, ''),
};
const NoStorm = {
  'SkyCommon.hlsl': (t) => {
    const damp = ['float4 Region(float2 xz)', 'float4 RegionAt(float2 xz, float mip)'].reduce((all, head) => bodyOf(all, head, OnlyDamp), t);
    return ['float4 Region2(float2 xz)', 'float4 Region2Soft(float2 xz)'].reduce((all, head) => bodyOf(all, head, () => '    return 0.0;'), damp);
  },
  'PlainHeaps.hlsl': (t) => bodyOf(t, 'bool LandCloudNear(float2 xz)', () => '    return false;'),
};
const Seen = 'return _CloudSea > 0.0 && _WorldSpaceCameraPos.y > _CloudBase;', Floor = 'return saturate(_CloudSea) * smoothstep(_CloudBase, _CloudBase + FloorEyeRise, _WorldSpaceCameraPos.y);';
const Gathers = {
  'SkyCommon.hlsl': (t) => swap(swap(t, 'float4 Clouds(float3 d, float3 sun, float2 pixel', 'static CloudsGathered GatheredOnRay;\n\nfloat4 Clouds(float3 d, float3 sun, float2 pixel'), '    return CloudsEnded(g, r, start, deckSeen);', '    GatheredOnRay = g;\n    return 0.0;'),
};
export const CastWhole = 0.27;
const NoHeaps = {
  'BrokenOvercast.hlsl': (t) => bodyOf(t, 'float CastShare(float2 xz, out float whole)', () => '    RoundIs(RoundOf(RegionAt(xz, RoundMip)));\n    whole = smoothstep(CastFull, CastWhole, RegionAt(xz, CastMip).a);\n    return 1.0;'),
  'SkyCommon.hlsl': (t) => swap(swap(t, 'float whole = CastWholeNow, cast = CastShareNow;', 'float whole = CastWholeNow;\n    const float cast = 1.0;'), 'if (_CloudFluff > 0.0 && !CastKnown) cast = CastShare(p.xz, whole);', 'if (!CastKnown) CastShare(p.xz, whole);'),
};
const Standing = {
  above: { 'SkyCommon.hlsl': (t) => swap(t, Seen, 'return true;'), 'OvercastFloor.hlsl': (t) => swap(t, Floor, 'return 1.0;') },
  within: { 'SkyCommon.hlsl': (t) => swap(t, Seen, 'return true;') },
  under: { 'SkyCommon.hlsl': (t) => swap(t, Seen, 'return false;'), 'OvercastFloor.hlsl': (t) => swap(t, Floor, 'return 0.0;') },
};

export function kindWritten(scripts, into, light, { sky, place } = {}) {
  const held = heldIn(light, sky), found = new Set(), folders = ['Sky/Shaders', 'Air/Shaders', 'World/Shaders'].filter((f) => existsSync(join(scripts, f)));
  const cuts = [Lighter, NoPlain, ...(sky && sky !== 'storm' ? [NoStorm] : []), ...(sky === 'whole' && place ? [NoHeaps] : []), ...(place ? [Standing[place], Gathers] : [])];
  for (const folder of folders) {
    cpSync(join(scripts, folder), join(into, folder), { recursive: true, filter: (f) => !f.endsWith('.meta') });
    for (const f of readdirSync(join(into, folder)).filter((n) => /\.(hlsl|shader)$/.test(n))) {
      const at = join(into, folder, f);
      writeFileSync(at, holding(cuts.reduce((text, cut) => cut[f]?.(text) ?? text, readFileSync(at, 'utf8')), held, found));
    }
  }
  const lost = Object.keys(held).filter((n) => !found.has(n));
  if (lost.length) throw new Error(`no shader declares ${lost}`);
  return join(into, 'Sky/Shaders');
}
