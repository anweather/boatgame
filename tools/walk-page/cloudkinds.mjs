// The march of the clouds in the few kinds a browser asks for one at a time (which sky, and whether the eye is above, within or under them): what the page never changes is written into the shaders as a fixed number, and what a kind never meets is left out, so Windows' slow compiler reads a tenth of it. Every number comes from page/clouds/light.json and every map it leaves out is empty there: clouds.test.mjs holds both.
import { cpSync, readFileSync, writeFileSync, existsSync, readdirSync } from 'node:fs';
import { join } from 'node:path';

export const Skies = { whole: ['whole'], broken: ['broken'], storm: ['storm'] };
export const Places = ['above', 'within', 'under'];
export const partsOf = ({ sky, place }) => (sky === 'storm' && place !== 'under' ? ['SKY_STORM_ALOFT', 'SKY_FLASH'] : []);
export const kindsOf = () => Object.keys(Skies).flatMap((sky) => Places.map((place) => ({ name: `march-${sky}-${place}`, sky, place })));

const Always = ['_CloudFluff', '_CloudSea', '_CirrusCombed', '_FogDrifts', '_SunDim', '_CloudRegionRect', '_CloudBase', '_CloudTop', '_CloudCoverage', '_CloudDensity', '_CloudLight', '_CirrusCover', '_WorldShape', '_CloudBy', '_CloudRoof'];
const Stormless = ['_CloudLand4', '_StormAfar', '_StormAfarLife', '_StormAfarWay', '_StormTurrets', '_StormAloft'], BySky = { whole: Stormless, broken: Stormless, storm: ['_StormAfar', '_StormAfarLife', '_StormAfarWay', '_StormAloft'] };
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
    [`    [unroll] for (int j = 0; j < 6; j++)\n    {\n        decks[j] = DeckAcross(_WorldSpaceCameraPos.xz + way * (1500.0 * exp2(j)), max(j - DeckFineSamples + 1, 1));\n        thickest = max(thickest, decks[j]);\n    }\n    [branch] if (thickest <= 0.0) return 0.0;\n    [unroll] for (int k`, '    [loop] for (int k'],
    ['float here = decks[k];', 'float here = DeckAcross(_WorldSpaceCameraPos.xz + way * t, max(k - DeckFineSamples + 1, 1));'],
  ].reduce((all, [from, to]) => swap(all, from, to), t),
};

const NoPlain = {
  'PlainHeaps.hlsl': (t) => swap(t, 'static bool PlainHere = false, ', 'static const bool PlainHere = false;\nstatic bool '),
  'ClearAir.hlsl': (t) => swap(swap(t, 'bool known = _CloudRegionRect.w > 0.5, land', 'const bool known = true;\n    bool land'), '    PlainHere = known && roof.g > 0.5 && !land;\n', ''),
  'SkyCommon.hlsl': (t) => t.replace(/^ *PlainHere = (?:true|false);\n/gm, ''),
};
const ThinOnly = (body) => body.replace(/return ([^;]+);/g, 'return ($1) * float4(1.0, 1.0, 0.0, 0.0);');
const NoRainSheet = { 'SkyCommon.hlsl': (t) => ['float4 Region2(float2 xz)', 'float4 Region2Soft(float2 xz, float mip = 0.0)'].reduce((all, head) => bodyOf(all, head, ThinOnly), t) };
const NoStorm = {
  'SkyCommon.hlsl': (t) => {
    const damp = ['float4 Region(float2 xz)', 'float4 RegionAt(float2 xz, float mip)'].reduce((all, head) => bodyOf(all, head, OnlyDamp), t);
    return ['float4 Region2(float2 xz)', 'float4 Region2Soft(float2 xz, float mip = 0.0)'].reduce((all, head) => bodyOf(all, head, () => '    return 0.0;'), damp);
  },
  'PlainHeaps.hlsl': (t) => bodyOf(t, 'bool LandCloudNear(float2 xz)', () => '    return false;'),
};
const Seen = 'return _CloudSea > 0.0 && _WorldSpaceCameraPos.y > _CloudBase;', Floor = 'return saturate(_CloudSea) * smoothstep(_CloudBase, _CloudBase + FloorEyeRise, _WorldSpaceCameraPos.y);';
const March = 'float4 Clouds(float3 d, float3 sun, float2 pixel, float jitter, float3 behind, float deckSeen, float breaks)', Marching = '    [loop] for (int i = 0; i < MarchTurns; i++)\n    {\n', Marched = '\n        t += ds;\n    }\n';
const Met = { light: 'light', rim: 'rimSeen', transmit: 'transmit', far: 'weighted', high: 'high', weight: 'weight', cast: 'castSeen', floor: 'floorKept', storm: 'stormSeen' };
const Gathered = `struct CloudsGathered { float3 light, rim; float transmit, far, high, weight, cast, floor, storm; };\nstatic CloudsGathered GatheredOnRay;\n\n`;
const halved = (made) => ({
  'SkyCommon.hlsl': (t) => bodyOf(swap(t, March, `${Gathered}${March}`), March, (body) => {
    const from = body.search(/^    \[loop\] for \(int i = 0; i < MarchTurns; i/m), till = body.indexOf(Marched, from);
    if (from < 0 || till < 0) throw new Error('the clouds\' march no longer has one loop along the ray');
    return made(body.slice(0, from), body.slice(from, till + Marched.length), body.slice(till + Marched.length));
  }),
});
const Gathers = halved((before, along) => `${before}${along}${Object.entries(Met).map(([part, own]) => `    GatheredOnRay.${part} = ${own};\n`).join('')}    return 0.0;`);
const EndsOnly = halved((before, _, after) => `${before}${Object.entries(Met).map(([part, own]) => `    ${own} = GatheredOnRay.${part};\n`).join('')}${after}`);
const Kept = `    int asked = 0;
    float3 p = 0.0, castSpot = 0.0, toFlash = 0.0;
    float stride = 0.0, reckoned = 0.0, shadeEnough = AnyHeight, local = 0.0, storm = 0.0, dens = 0.0, tr = 1.0, share = 0.0, cast = 0.0, castWay = 0.0, floorHere = 0.0, flashDepth = 0.0, flashAway = 0.0;
    bool farHeap = false, plain = false, dark = false;
    int flashes = 0;
    TowardLight toward = (TowardLight)0;
`;
function inOneLoop(text) {
  const start = text.indexOf(`${March}\n{`), from = text.indexOf(Marching, start), ends = text.indexOf(Marched, from), till = ends + Marched.length, loop = text.slice(from, till);
  const locals = loop.indexOf('        float local = 0.0, storm = 0.0, dens'), look = loop.indexOf('            bool onRay = asked == 0', locals), met = loop.indexOf('            dens = met;', look), lit = loop.indexOf('        [branch] if (!shown) continue;\n', met);
  if ([start, from, ends, locals, look, met, lit].includes(-1)) throw new Error('the clouds\' march is no longer the one that is turned into one loop');
  const strides = [
    [Marching, `${Kept}    [loop] for (int i = 0; i < MarchTurns; i += asked == 0 ? 1 : 0)\n    {\n    [branch] if (asked == 0)\n    {\n`],
    ['        float stride = ', '        stride = '], ['        float3 p = ', '        p = '], ['        bool plain = ', '        plain = '],
  ].reduce((all, [a, b]) => swap(all, a, b), loop.slice(0, locals));
  const asks = [
    ['if (toward.depth * _CloudDensity >= shadeEnough) break;', 'dark = toward.depth * _CloudDensity >= shadeEnough;'],
    ['                continue;\n            }\n', '                asked++;\n                if (!dark && asked <= toward.samples + flashes) continue;\n            }\n            else\n            {\n'],
  ].reduce((all, [a, b]) => swap(all, a, b), loop.slice(look, met));
  const onRay = swap(loop.slice(met, lit).replaceAll('                break;\n', '                continue;\n'), '            shown = true;\n', '').trimEnd().replace(/\}$/, '');
  return `${text.slice(0, from)}${strides}        flashDepth = 0.0;\n        flashes = 0;\n        dark = false;\n    }\n    {\n${asks}${onRay}            asked = 1;\n            continue;\n            }\n    }\n        asked = 0;\n${loop.slice(lit).replace('        [branch] if (!shown) continue;\n', '')}${text.slice(till)}`;
}
const EachStorm = '[loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)', TheOneStorm = '[unroll] for (int k = 0; k < 1; k++)';
const OneStorm = { 'StormAloft.hlsl': (t) => swap(t, EachStorm, TheOneStorm).replaceAll(EachStorm, TheOneStorm) };
const OneLoop = { 'SkyCommon.hlsl': inOneLoop };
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
  const aloft = partsOf({ sky, place }).length > 0, cuts = [Lighter, NoPlain, ...(sky ? [sky === 'storm' && !aloft ? NoRainSheet : NoStorm] : []), ...((sky === 'whole' && place) || aloft ? [NoHeaps] : []), ...(aloft ? [OneStorm] : []), ...(place ? [Standing[place], OneLoop, Gathers] : sky ? [EndsOnly] : [])];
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
