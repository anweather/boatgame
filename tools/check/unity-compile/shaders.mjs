// The shader half of unity-compile --shaders: every pass of every shader and compute shader of the game, in each keyword set the game can turn on, compiled for D3D11 and through SPIR-V for Metal against URP's and Unity's own libraries, each with the seconds it took. The older compiler Unity itself uses (older.mjs) is asked too, with Windows' words and with the Mac's, for it stands before Metal as well: on Windows each time, elsewhere when asked for; it can take minutes where the newer one takes seconds, and refuses what the newer one lets by.
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, utimesSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { partOf } from './editor.mjs';
import { opened } from './host.mjs';
import { olderCompiler, olderUnderWine } from './older.mjs';

const slashed = (f) => f.split(path.sep).join('/');
const hashOf = (...parts) => { const h = createHash('sha1'); for (const p of parts) h.update(p).update('\0'); return h.digest('hex'); };
const wordsOnlyHere = ['char'];
const asUnity = ['-HV', '2016', '-Gec', '-Od', '-Wno-everything'];
const stages = { vertex: ['vs', 'SHADER_STAGE_VERTEX'], fragment: ['ps', 'SHADER_STAGE_FRAGMENT'], geometry: ['gs', 'SHADER_STAGE_GEOMETRY'], hull: ['hs', 'SHADER_STAGE_HULL'], domain: ['ds', 'SHADER_STAGE_DOMAIN'] };
export const machines = [
  { id: 'D3D11', defines: ['SHADER_API_D3D11=1', 'UNITY_COMPILER_HLSL=1', 'UNITY_REVERSED_Z=1', 'UNITY_UV_STARTS_AT_TOP=1'], options: [], macros: ['SHADER_API_D3D11'] },
  { id: 'Metal', defines: ['SHADER_API_METAL=1', 'UNITY_COMPILER_HLSL=1', 'UNITY_COMPILER_HLSLCC=1', 'UNITY_PLATFORM_OSX=1', 'UNITY_REVERSED_Z=1', 'UNITY_UV_STARTS_AT_TOP=1'], options: ['-spirv', '-fspv-target-env=vulkan1.1', '-Vd'], macros: ['SHADER_API_METAL', 'UNITY_PLATFORM_OSX'] },
];

export const slowest = 77, givenUp = 600;
export const olderMachines = machines.map((m) => ({ ...m, id: `${m.id}, Unity's older compiler`, older: true }));
export const machinesAsked = (older, olderOnly) => [...(olderOnly ? [] : machines), ...(older ? olderMachines : [])];

export const olderModel = (profile, target) => `${profile.slice(0, 2)}_${target >= 45 ? '5_0' : '4_0'}`;

export function blanked(text) {
  return text.replace(/\/\/[^\n]*|\/\*[\s\S]*?\*\/|"[^"\n]*"/g, (m) => (m[0] === '"' ? m : m.replace(/[^\n]/g, ' ')));
}

export function programsOf(text) {
  const plain = blanked(text), programs = [], shared = [[]], lineAt = (at) => text.slice(0, at).split('\n').length;
  let name = null;
  const tokens = /\b(HLSLPROGRAM|CGPROGRAM|HLSLINCLUDE|CGINCLUDE)\b([\s\S]*?)\b(ENDHLSL|ENDCG)\b|"[^"\n]*"|[{}]|\bName\s+"([^"]*)"|\bPass\b(?=\s*\{)/g;
  for (const m of plain.matchAll(tokens)) {
    if (m[0] === '{') shared.push([]);
    else if (m[0] === '}') { if (shared.length === 1) throw new Error(`:${lineAt(m.index)}: a } with no {`); shared.pop(); }
    else if (m[0] === 'Pass') name = null;
    else if (m[4]) name = m[4];
    else if (m[1]) {
      const from = m.index + m[1].length, block = { text: text.slice(from, from + m[2].length), line: lineAt(from) };
      if (m[1].endsWith('INCLUDE')) shared.at(-1).push(block);
      else programs.push({ pass: name ?? `pass ${programs.length + 1}`, blocks: [...shared.flat(), block], line: block.line, cg: m[1] === 'CGPROGRAM' });
    }
  }
  if (shared.length !== 1) throw new Error(`:${text.split('\n').length}: a { with no }`);
  return programs;
}

function holds(expression, macros) {
  const js = expression.replace(/\/\/.*|\/\*.*?\*\//g, '').replace(/defined\s*\(\s*(\w+)\s*\)|defined\s+(\w+)/g, (_, a, b) => (macros.has(a ?? b) ? '1' : '0'))
    .replace(/[A-Za-z_]\w*/g, (w) => { let v = w; for (let i = 0; i < 8 && macros.has(v); i++) v = macros.get(v).replace(/[()\s]/g, '') || '0'; return /^\d+$/.test(v) ? v : '0'; });
  if (!/^[\d\s()&|!<>=+\-*/%]*$/.test(js)) return false;
  try { return Boolean(Function(`return (${js});`)()); } catch { return false; }
}

export function pragmasOf(text, line, file, place, macros = new Map(), seen = new Set(), inside = false) {
  const found = [], open = [];
  text.split('\n').forEach((raw, i) => {
    const m = /^\s*#\s*(\w+)\s*(.*?)\s*$/.exec(raw.replace(/\/\/.*/, ''));
    if (!m) return;
    const [, what, rest] = m, live = open.every((o) => o.on);
    if (what === 'if' || what === 'ifdef' || what === 'ifndef') {
      const on = live && (what === 'if' ? holds(rest, macros) : macros.has(rest.split(/\s/)[0]) === (what === 'ifdef'));
      open.push({ on, done: on, dead: !live });
    } else if (what === 'elif' && open.length) { const o = open.at(-1); o.on = !o.dead && !o.done && holds(rest, macros); o.done ||= o.on; }
    else if (what === 'else' && open.length) { const o = open.at(-1); o.on = !o.dead && !o.done; }
    else if (what === 'endif') open.pop();
    else if (!live) return;
    else if (what === 'define') { const d = /^(\w+)(?:\s+(.*))?$/.exec(rest); if (d) macros.set(d[1], d[2] ?? '1'); }
    else if (what === 'pragma') found.push({ words: rest.split(/\s+/), file, line: line + i });
    else if (what === 'include_with_pragmas' || (what === 'include' && inside)) {
      const to = place(rest.replace(/^["<]|[">]$/g, ''), file);
      if (!to || seen.has(to)) return;
      const theirs = pragmasOf(readFileSync(to, 'utf8'), 1, to, place, macros, new Set([...seen, to]), true);
      if (what === 'include_with_pragmas') found.push(...theirs);
    }
  });
  return found;
}

export function rowsOf(pragmas) {
  const rows = [];
  for (const { words: [what, ...given] } of pragmas) {
    const words = given.filter((w) => !w.startsWith('//'));
    const m = /^(multi_compile|shader_feature|dynamic_branch)(_local)?(?:_(vertex|fragment|hull|domain|geometry|raytracing))?(_local)?$/.exec(what);
    if (m) rows.push({ kind: m[1], stage: m[3] ?? null, words: m[1] === 'shader_feature' && words.length === 1 ? ['_', ...words] : words });
    else if (what === 'multi_compile_instancing') rows.push({ kind: 'multi_compile', stage: null, words: ['_', 'INSTANCING_ON', ...(pragmas.some((p) => p.words[0] === 'instancing_options' && p.words.some((w) => w.startsWith('procedural:'))) ? ['PROCEDURAL_INSTANCING_ON'] : [])] });
    else if (what === 'multi_compile_fog') rows.push({ kind: 'multi_compile', stage: null, words: ['_', 'FOG_LINEAR', 'FOG_EXP', 'FOG_EXP2'] });
  }
  return rows;
}

const number = (text, key, otherwise = 0) => Number(new RegExp(`^  ${key}: (-?\\d+)`, 'm').exec(text)?.[1] ?? otherwise);

export function pipelineKeywords(asset, renderers, { lightmaps, fogModes }) {
  const flag = (key) => number(asset, key), feature = (guid) => renderers.some((r) => r.includes(guid));
  const both = (word, on) => [word, { off: true, on }], mode = (word, key) => [word, { off: flag(key) !== 2, on: flag(key) !== 0 }];
  const shadows = flag('m_PrefilteringModeMainLightShadows'), lights = flag('m_PrefilteringModeAdditionalLight');
  const list = [
    ['_MAIN_LIGHT_SHADOWS', { off: shadows === 0 || shadows === 2 || shadows === 4, on: shadows > 0 }],
    ['_MAIN_LIGHT_SHADOWS_CASCADE', { off: true, on: shadows >= 3 }],
    both('_MAIN_LIGHT_SHADOWS_SCREEN', feature('ScreenSpaceShadows')),
    ['_ADDITIONAL_LIGHTS_VERTEX', { off: ![1, 3].includes(lights), on: [1, 2, 5].includes(lights) }],
    ['_ADDITIONAL_LIGHTS', { off: ![1, 3].includes(lights), on: [3, 4, 5].includes(lights) }],
    mode('_ADDITIONAL_LIGHT_SHADOWS', 'm_PrefilteringModeAdditionalLightShadows'),
    mode('_CLUSTER_LIGHT_LOOP', 'm_PrefilteringModeForwardPlus'),
    mode('_SCREEN_SPACE_OCCLUSION', 'm_PrefilteringModeScreenSpaceOcclusion'),
    both('_CASTING_PUNCTUAL_LIGHT_SHADOW', flag('m_AdditionalLightShadowsSupported')),
    ...['Low', 'Medium', 'High'].map((q) => both(`_SHADOWS_SOFT_${q.toUpperCase()}`, !flag(`m_PrefilterSoftShadowsQuality${q}`))),
    both('_SHADOWS_SOFT', !flag('m_PrefilterSoftShadows')),
    ...[1, 2, 3].map((n) => both(`_DBUFFER_MRT${n}`, !flag(`m_PrefilterDBufferMRT${n}`))),
    ['_REFLECTION_PROBE_BLENDING', { off: !flag('m_ReflectionProbeBlending'), on: !flag('m_PrefilterReflectionProbeBlending') }],
    ['_REFLECTION_PROBE_BOX_PROJECTION', { off: !flag('m_ReflectionProbeBoxProjection'), on: !flag('m_PrefilterReflectionProbeBoxProjection') }],
    ['_REFLECTION_PROBE_ATLAS', { off: !flag('m_ReflectionProbeAtlas'), on: !flag('m_PrefilterReflectionProbeAtlas') }],
    both('REFLECTION_PROBE_ROTATION', !flag('m_PrefilterReflectionProbeRotation')),
    both('_SCREEN_SPACE_IRRADIANCE', !flag('m_PrefilterScreenSpaceIrradiance')),
    both('_WRITE_RENDERING_LAYERS', !flag('m_PrefilterWriteRenderingLayers')),
    both('_RENDER_PASS_ENABLED', !flag('m_PrefilterNativeRenderPass')),
    both('DEBUG_DISPLAY', !flag('m_PrefilterDebugKeywords')),
    both('_GBUFFER_NORMALS_OCT', flag('m_PrefilteringModeDeferredRendering')),
    ['_LIGHT_LAYERS', { off: !flag('m_SupportsLightLayers'), on: flag('m_SupportsLightLayers') }],
    both('_LIGHT_COOKIES', flag('m_SupportsLightCookies')),
    both('LOD_FADE_CROSSFADE', flag('m_EnableLODCrossFade')),
    both('EVALUATE_SH_VERTEX', flag('m_ShEvalMode') === 1),
    both('EVALUATE_SH_MIXED', flag('m_ShEvalMode') === 2),
    both('PROBE_VOLUMES_L1', flag('m_LightProbeSystem') === 1),
    both('PROBE_VOLUMES_L2', flag('m_LightProbeSystem') === 1),
    both('DOTS_INSTANCING_ON', flag('m_GPUResidentDrawerMode') > 0),
    both('LIGHTMAP_BICUBIC_SAMPLING', lightmaps && !flag('m_PrefilterBicubicLightmapSampling')),
    ...['LIGHTMAP_ON', 'DYNAMICLIGHTMAP_ON', 'DIRLIGHTMAP_COMBINED', 'SHADOWS_SHADOWMASK', 'LIGHTMAP_SHADOW_MIXING', 'USE_LEGACY_LIGHTMAPS'].map((w) => both(w, lightmaps)),
    both('EDITOR_VISUALIZATION', false),
    both('INSTANCING_ON', true),
    both('PROCEDURAL_INSTANCING_ON', true),
    ...[['FOG_LINEAR', 1], ['FOG_EXP', 2], ['FOG_EXP2', 3]].map(([w, n]) => [w, { off: true, on: fogModes.has(n) }]),
  ];
  return new Map(list.map(([w, { off, on }]) => [w, { off: Boolean(off), on: Boolean(on) }]));
}

export function unheardByVertex(text) {
  const found = [];
  for (const { pass, blocks } of programsOf(text)) {
    const plain = blanked(blocks.map((b) => b.text).join('\n')), rows = rowsOf([...plain.matchAll(/^\s*#pragma\s+(.*)$/gm)].map((m) => ({ words: m[1].trim().split(/\s+/) })));
    const heard = new Set(rows.filter((r) => r.stage !== 'fragment').flatMap((r) => r.words)), alone = rows.filter((r) => r.stage === 'fragment').flatMap((r) => r.words).filter((w) => !/^_+$/.test(w) && !heard.has(w));
    const halves = [...plain.matchAll(/^([ \t]*)struct\s+\w*(?:Varyings|V2F|v2f)\w*\s*\{[\s\S]*?^\1\};|^([ \t]*)\w*(?:Varyings|V2F|v2f)\w*\s+\w+\s*\([^)]*\)\s*\{[\s\S]*?^\2\}/gm)].map((m) => m[0]).join('\n');
    for (const w of new Set(alone)) if (new RegExp(`\\b${w}\\b`).test(halves)) found.push(`${pass}: ${w}`);
  }
  return found;
}

export function choicesOf(row, pipeline, named) {
  const words = row.words.map((w) => (/^_+$/.test(w) ? null : w));
  const on = words.filter((w) => w && (pipeline.get(w)?.on ?? named.has(w)));
  const mayBeOff = words.includes(null) ? words.every((w) => !w || (pipeline.get(w)?.off ?? true) || !on.includes(w)) : on.length === 0;
  const left = [...(mayBeOff || !on.length ? [words.includes(null) ? null : words[0]] : []), ...on];
  return [...new Set(left)];
}

export function setsOf(rows, most = 512) {
  const total = rows.reduce((n, r) => n * r.length, 1);
  if (total <= most || rows.length < 3) return { whole: true, sets: rows.reduce((sets, r) => sets.flatMap((s) => r.map((w) => [...s, w])), [[]]) };
  const missing = new Set(), key = (i, a, j, b) => `${i},${a},${j},${b}`, sets = [];
  for (let i = 0; i < rows.length; i++) for (let j = i + 1; j < rows.length; j++) for (let a = 0; a < rows[i].length; a++) for (let b = 0; b < rows[j].length; b++) missing.add(key(i, a, j, b));
  while (missing.size) {
    const [i, a, j, b] = missing.values().next().value.split(',').map(Number), set = rows.map(() => null);
    set[i] = a;
    set[j] = b;
    for (let k = 0; k < rows.length; k++) {
      if (set[k] !== null) continue;
      const gain = (c) => set.reduce((n, d, l) => (d === null ? n : n + missing.has(k < l ? key(k, c, l, d) : key(l, d, k, c))), 0);
      set[k] = rows[k].map((_, c) => c).reduce((best, c) => (gain(c) > gain(best) ? c : best), 0);
    }
    for (let k = 0; k < rows.length; k++) for (let l = k + 1; l < rows.length; l++) missing.delete(key(k, set[k], l, set[l]));
    sets.push(set.map((c, k) => rows[k][c]));
  }
  return { whole: false, sets };
}

export function namedKeywords(texts) {
  const named = new Set();
  for (const { file, text } of texts) {
    if (file.endsWith('.cs')) for (const m of text.matchAll(/(DisableKeyword\s*\(\s*)?"([A-Z_][A-Z0-9_]*[A-Z][A-Z0-9_]*)"/g)) { if (!m[1]) named.add(m[2]); }
    else for (const m of text.matchAll(/m_ValidKeywords:\n((?:\s+- \w+\n)+)/g)) for (const w of m[1].matchAll(/- (\w+)/g)) named.add(w[1]);
  }
  return named;
}

export function placer(unity, packages, root, ownIncludes = null) {
  const inProject = (name) => {
    const m = /^Packages\/([^/]+)\/(.+)$/.exec(name);
    if (m) return packages.has(m[1]) ? path.join(packages.get(m[1]), m[2]) : null;
    return path.join(unity, name);
  };
  const kept = new Map();
  return (name, from) => {
    const key = `${path.dirname(from)}|${name}`;
    if (!kept.has(key)) kept.set(key, [name.startsWith('Packages/') ? null : path.resolve(root, path.dirname(from), name), inProject(name), ownIncludes && path.join(ownIncludes, path.basename(name))].find((f) => f && existsSync(f)) ?? null);
    return kept.get(key);
  };
}

function reached(blocks, file, place, reads) {
  const all = new Set(), look = (text, from) => {
    for (const m of blanked(text).matchAll(/^[ \t]*#[ \t]*include(?:_with_pragmas)?[ \t]+["<]([^">\n]+)[">]/gm)) {
      const to = place(m[1], from);
      if (!to || all.has(to)) continue;
      all.add(to);
      if (!reads.has(to)) reads.set(to, readFileSync(to, 'utf8'));
      look(reads.get(to), to);
    }
  };
  for (const b of blocks) look(b.text, file);
  return [...all].sort();
}

const targetOf = (pragmas, on) => Math.max(on.has('INSTANCING_ON') || on.has('PROCEDURAL_INSTANCING_ON') ? 35 : 25, ...pragmas.filter((p) => p.words[0] === 'target' && p.words.slice(2).every((w) => on.has(w))).map((p) => Math.round(Number(p.words[1]) * 10)));

export function worldOf(unity, files) {
  const text = (f) => readFileSync(path.join(unity, f), 'utf8'), assets = files.filter((f) => /\.(mat|unity|prefab)$/.test(f)), scripts = files.filter((f) => f.endsWith('.cs') && !/\/Tests\//.test(f));
  const texts = [...assets, ...scripts].map((f) => ({ file: f, text: text(f) })), fogModes = new Set();
  for (const t of texts) {
    for (const m of t.text.matchAll(/^ {2}m_Fog: 1\n(?:.*\n)?? {2}m_FogMode: (\d)/gm)) fogModes.add(Number(m[1]));
    for (const m of t.text.matchAll(/\bFogMode\.(Linear|ExponentialSquared|Exponential)\b/g)) fogModes.add({ Linear: 1, Exponential: 2, ExponentialSquared: 3 }[m[1]]);
  }
  const quality = text('ProjectSettings/QualitySettings.asset'), guids = [...quality.split(/^ {2}- serializedVersion/m)].filter((l) => !/excludedTargetPlatforms:\n(?: {4}- .*\n)*? {4}- Standalone\n/.test(l)).flatMap((l) => /customRenderPipeline: \{fileID: \d+, guid: (\w+)/.exec(l)?.[1] ?? []);
  const byGuid = new Map(files.filter((f) => f.endsWith('.asset.meta')).map((f) => [/^guid: (\w+)/m.exec(text(f))?.[1], f.slice(0, -5)]));
  const pipelines = guids.map((g) => byGuid.get(g)).filter(Boolean).map((f) => {
    const asset = text(f), renderers = [...(/m_RendererDataList:\n((?: {2}- .*\n)*)/.exec(asset)?.[1] ?? '').matchAll(/guid: (\w+)/g)].map((m) => byGuid.get(m[1])).filter(Boolean).map(text);
    return pipelineKeywords(asset, renderers, { lightmaps: files.some((f) => /LightingData\.asset$/.test(f)), fogModes });
  });
  if (!pipelines.length) throw new Error('no render pipeline asset for a computer in QualitySettings.asset');
  const joined = new Map();
  for (const p of pipelines) for (const [w, { off, on }] of p) joined.set(w, { off: off || joined.get(w)?.off || false, on: on || joined.get(w)?.on || false });
  return { named: namedKeywords(texts), pipeline: joined };
}

export function variantsOf(file, text, { place, world, most, macros = [] }) {
  const compute = file.endsWith('.compute');
  const programs = compute ? [{ pass: 'compute', blocks: [{ text, line: 1 }], line: 1 }] : programsOf(text);
  const variants = [];
  for (const program of programs) {
    const pragmas = program.blocks.flatMap((b) => pragmasOf(b.text, b.line, file, place, new Map(macros.map((m) => [m, '1'])), new Set([file])));
    const rows = rowsOf(pragmas), dynamic = rows.filter((r) => r.kind === 'dynamic_branch').flatMap((r) => r.words).filter((w) => !/^_+$/.test(w));
    const kinds = rows.filter((r) => r.kind !== 'dynamic_branch').map((r) => ({ stage: r.stage, choices: choicesOf(r, world.pipeline, world.named) }));
    const declared = [...new Set(rows.flatMap((r) => r.words).filter((w) => !/^_+$/.test(w)))];
    const entries = compute ? pragmas.filter((p) => p.words[0] === 'kernel').map((p) => ({ entry: p.words[1], stage: 'compute', line: p.line, defines: p.words.slice(2) })) : pragmas.filter((p) => stages[p.words[0]]).map((p) => ({ entry: p.words[1], stage: p.words[0], line: p.line, defines: [] }));
    for (const e of entries) {
      const rowsHere = kinds.filter((k) => !k.stage || k.stage === e.stage).map((k) => k.choices).filter((c) => c.length > 1 || c[0]);
      const { sets, whole } = setsOf(rowsHere, most);
      const stage = compute ? ['cs', 'SHADER_STAGE_COMPUTE'] : stages[e.stage];
      for (const set of sets) {
        const on = [...new Set(set.filter(Boolean))].sort(), target = compute ? 50 : targetOf(pragmas, new Set(on));
        variants.push({ seenByOlder: seenByOlder(pragmas, macros), program, declared, target, pass: program.pass, entry: e.entry, line: e.line, on, whole, dynamic, profile: `${stage[0]}_6_0`, defines: [`${stage[1]}=1`, `SHADER_TARGET=${target}`, ...(target >= 45 ? ['SHADER_AVAILABLE_RANDOMWRITE=1', 'SHADER_AVAILABLE_COMPUTE=1', 'SHADER_AVAILABLE_INTEGERS=1', 'SHADER_AVAILABLE_CUBEARRAY=1'] : []), ...e.defines, ...on.map((w) => `${w}=1`), ...declared.map((w) => `${w}_KEYWORD_DECLARED=1`)] });
      }
    }
    if (!entries.length) throw new Error(`:${program.line}: ${program.pass} has no #pragma vertex, fragment or kernel`);
  }
  return { programs, variants };
}

export function textOf(program, file, dynamic, declared) {
  const given = dynamic.length ? `cbuffer UnityDynamicKeywords { ${dynamic.map((w) => `bool ${w};`).join(' ')} };\n` : '', off = declared.filter((w) => !dynamic.includes(w)).map((w) => `#ifndef ${w}\nstatic const bool ${w} = false;\n#endif\n`).join('');
  return given + off + '#define BOAT_JOINED_(a, b) a##b\n#define BOAT_JOINED(a, b) BOAT_JOINED_(a, b)\n' + program.blocks.map((b) => `#line ${b.line} "${file}"\n${b.text.replace(/^([ \t]*#[ \t]*)include_with_pragmas\b/gm, '$1include')}\n`).join('');
}

export function errorOf(said, root, variant, file) {
  const m = /^(.*?):(\d+):\d+: (?:fatal )?error: (.*)$/.exec(said.trim());
  if (!m || m[1] === 'expanded.hlsl') return `${file}:${variant.line}: ${said.replace(/^.*?error: /, '').trim()}`;
  const inPackage = m[1].lastIndexOf('Packages/com.');
  return `${inPackage < 0 ? slashed(path.relative(root, path.resolve(root, m[1]))) : m[1].slice(inPackage)}:${m[2]}: ${m[3]}`;
}

export function slowestOf(times, most = 10) {
  return [...times].sort((a, b) => b.seconds - a.seconds || a.what.localeCompare(b.what)).slice(0, most).map((t) => `${t.seconds.toFixed(1).padStart(7)} s  ${t.what}`);
}

export const seenByOlder = (pragmas, macros) => !pragmas.some(({ words: [what, ...on] }) => what === 'use_dxc' && (!on.length || on.some((w) => macros.includes(`SHADER_API_${w.toUpperCase()}`))));

export function slowestOfEach(times, limit) {
  const worst = new Map();
  for (const t of times) if (t.seconds > limit && t.seconds > (worst.get(t.group)?.seconds ?? 0)) worst.set(t.group, t);
  return [...worst.values()];
}

export function narrowed(variants, { entry = null, words = null }) {
  return variants.filter((v) => (!entry || v.entry === entry) && (words === null || [...words].sort().join(' ') === v.on.join(' ')));
}

export async function compileShaders({ unity, root, data, cache, packages, version, files, only = null, most, olderOnly = false, entry = null, words = null }) {
  const compiler = partOf(data, { win32: 'dxcompiler.dll', darwin: 'libdxcompiler.dylib' }[process.platform] ?? 'libdxcompiler.so');
  if (!compiler) throw new Error(`no shader compiler of Microsoft's under ${data}`);
  const list = path.join(cache, 'packages.json'), folder = path.join(cache, 'shaders'), byName = new Map(packages.map((p) => [p.name, p.folder]));
  mkdirSync(path.join(folder, 'whole'), { recursive: true });
  const ownIncludes = ['Resources/CGIncludes', 'CGIncludes'].map((f) => path.join(data, f)).find((f) => existsSync(f)) ?? null;
  writeFileSync(list, JSON.stringify(Object.fromEntries([...packages.map((p) => [p.name, slashed(p.folder)]), ...(ownIncludes ? [['CGIncludes', slashed(ownIncludes)]] : [])])));
  const byWine = olderOnly ? olderUnderWine(cache) : null, older = byWine?.dll ?? olderCompiler(data), asked = machinesAsked(older, olderOnly);
  if (olderOnly && !older) throw new Error('no older compiler of Microsoft\'s here');
  const place = placer(unity, byName, root, ownIncludes), world = worldOf(unity, files), reads = new Map();
  const shaders = files.filter((f) => /\.(shader|compute)$/.test(f) && f.startsWith('Assets/')).map((f) => `unity/${f}`).filter((f) => !only || only.some((o) => f.includes(o)));
  const tool = hashOf(readFileSync(import.meta.filename), readFileSync(path.join(import.meta.dirname, 'Shaders.cs')), version), unityNumber = version.replace(/[a-z].*/, '').split('.').map(Number);
  const faults = new Map(), counted = { shaders: shaders.length, passes: 0, variants: 0, compiled: 0, taken: 0, partly: new Set(), times: [], older: Boolean(older) }, waiting = [];
  const say = (error, where) => { if (!faults.has(error)) faults.set(error, new Set()); faults.get(error).add(where); };
  const heard = (file, machine, variant, errors, seconds) => {
    const where = `${variant.pass}, ${variant.entry}, ${machine.id}${variant.on.length ? `, ${variant.on.join(' ')}` : ''}`;
    errors.forEach((e) => say(errorOf(e, root, variant, file), where));
    counted.times.push({ seconds, what: `${path.basename(file)}: ${where}` });
    if (seconds > (byWine && seconds < givenUp ? givenUp : slowest)) say(`${file}:${variant.line}: ${variant.entry} takes over ${slowest} s to compile`, `${where}, ${seconds >= givenUp ? `given up after ${givenUp}` : seconds} s`);
  };
  for (const file of shaders) for (const machine of asked) {
    let read;
    try { read = variantsOf(file, readFileSync(path.join(root, file), 'utf8'), { place, world, most: words ? Infinity : most, macros: machine.macros }); } catch (e) { say(`${file}${e.message}`, 'every variant'); break; }
    read.variants = narrowed(read.variants, { entry, words }).filter((v) => !machine.older || v.seenByOlder);
    if (machine === asked[0]) counted.passes += read.programs.filter((p) => read.variants.some((v) => v.program === p)).length;
    for (const program of read.programs) {
      const mine = read.variants.filter((v) => v.program === program);
      if (!mine.length) continue;
      const inputs = reached(program.blocks, file, place, reads);
      const key = hashOf(tool, machine.id, file, JSON.stringify(mine.map((v) => [v.entry, v.profile, v.defines, v.declared, v.dynamic])), ...program.blocks.map((b) => `${b.line} ${b.text}`), ...inputs.flatMap((f) => [f, reads.get(f)]));
      const kept = path.join(folder, 'whole', key);
      counted.variants += mine.length;
      if (mine.some((v) => !v.whole)) counted.partly.add(path.basename(file));
      if (existsSync(kept)) {
        const now = new Date();
        utimesSync(kept, now, now);
        counted.taken += mine.length;
        JSON.parse(readFileSync(kept, 'utf8')).forEach(([i, errors, seconds]) => heard(file, machine, mine[i], errors, seconds));
      } else waiting.push({ file, machine, program, mine, key, kept, weight: inputs.reduce((n, f) => n + (f.startsWith(unity) ? reads.get(f).length : 0), 0) });
    }
  }
  if (waiting.length) {
    const host = opened('Shaders', data, cache, [compiler, list, slashed(unity), folder, hashOf(readFileSync(path.join(import.meta.dirname, 'Shaders.cs')), version), older ? slashed(older) : '', String(givenUp), ...(byWine ? [byWine.wine, byWine.asker, byWine.prefix] : [])]);
    waiting.sort((a, b) => b.weight - a.weight);
    const done = [];
    await Promise.all(waiting.map(async ({ file, machine, program, mine, key, kept }) => {
      const source = textOf(program, file, mine[0].dynamic, mine[0].declared);
      const answers = await Promise.all(mine.map(async (v, i) => {
        const call = `${key} ${i}`, given = [...machine.defines, `UNITY_VERSION=${unityNumber[0] * 10000 + unityNumber[1] * 100 + unityNumber[2]}`, ...wordsOnlyHere.map((w) => `${w}=${w}_named`), ...v.defines];
        const asked = { call, file, text: source, entry: v.entry, profile: v.profile, defines: given, options: [...asUnity, ...machine.options], older: machine.older ? olderModel(v.profile, v.target) : null }, a = await host.ask(call, JSON.stringify(asked));
        counted.compiled = Math.max(counted.compiled, a.compiled);
        return { i, asked, group: key, errors: a.errors, seconds: a.seconds };
      }));
      done.push({ file, machine, mine, key, kept, answers });
    }));
    const alone = new Map();
    if (!byWine) for (const { group, asked } of slowestOfEach(done.flatMap((d) => d.answers), slowest)) alone.set(group, (await host.ask(asked.call, JSON.stringify({ ...asked, alone: true }))).seconds);
    for (const { file, machine, mine, key, kept, answers } of done) {
      const told = answers.map(({ i, errors, seconds }) => [i, errors, Math.min(seconds, alone.get(key) ?? Infinity)]);
      told.forEach(([i, errors, seconds]) => heard(file, machine, mine[i], errors, seconds));
      if (!told.some(([, errors]) => errors.some((e) => e.includes('the shader compiler stopped')))) writeFileSync(kept, JSON.stringify(told));
    }
    await host.close();
  }
  return { faults, counted };
}
