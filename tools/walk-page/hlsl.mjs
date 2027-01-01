// Turns the worn gorge's shaders as the game has them (Land/Shaders: BrokenCliff, GorgeWater, GorgeFalls, FallsMist, GorgeThings) into the page's own language and writes page/gorgeshaders.js: the fragment's sums word for word, with the page's sun, sky, shadow and air handed in where Unity's stood; the corners' half is page/gorge.js's own. Every file they include is followed by name (`brought`), but for those whose part the page itself takes (`Handed`, defined in gorge.js); one it cannot read stops it, by name. Run it after a change to one of those files; gorge.test.mjs says when the two are not the same, shaders.test.mjs when they do not compile. Usage: node tools/walk-page/hlsl.mjs
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), folder = join(here, '../../unity/Assets/Boat/Scripts/Land/Shaders'), kept = join(here, 'page/gorgeshaders.js');
const read = (name) => readFileSync(join(folder, name), 'utf8');
const Words = [['float2', 'vec2'], ['float3', 'vec3'], ['float4', 'vec4'], ['half2', 'vec2'], ['half3', 'vec3'], ['half4', 'vec4'], ['half', 'float'], ['frac', 'fract'], ['ddx', 'dFdx'], ['ddy', 'dFdy'], ['static const', 'const'], ['nointerpolation ', '']];

function without(text, from) {
  const at = text.search(from);
  if (at < 0) return text;
  let k = text.indexOf('{', at), deep = 0;
  do {
    if (text[k] === '{') deep++;
    if (text[k] === '}') deep--;
    k++;
  } while (deep);
  if (text[k] === ';') k++;
  return text.slice(0, at) + text.slice(k);
}

export function brought(name, { has = [], hasNot = [], handed = [], reads = read } = {}) {
  const seen = new Set(), known = (word) => (has.includes(word) ? true : hasNot.includes(word) ? false : null);
  const asked = (kind, rest) => {
    if (kind !== 'if' && kind !== 'elif') return known(rest) === null ? null : known(rest) === (kind === 'ifdef');
    const said = rest.replace(/\bdefined\s*(?:\(\s*(\w+)\s*\)|(\w+))/g, (all, a, b) => known(a ?? b) ?? all);
    return /^(?:true|false|[\s()!&|])+$/.test(said) ? Function(`return ${said}`)() : null;
  };
  function followed(text, from) {
    const deep = [], out = [], shown = () => deep.every((d) => d.open || d.on);
    for (const line of text.replace(/\/\/[^\n]*/g, '').split('\n')) {
      const [, word, rest = ''] = line.match(/^\s*#\s*(\w+)\s*(.*?)\s*$/) ?? [], top = deep.at(-1);
      if (/^if/.test(word ?? '')) {
        const answer = shown() ? asked(word, rest) : false;
        deep.push(answer === null ? { open: true } : { on: answer, met: answer });
        if (answer !== null) continue;
      } else if (word === 'elif' && !top.open) {
        const answer = !top.met && asked(word, rest);
        if (answer === null) throw new Error(`${from}: "${line.trim()}" asks for a word the page has not said it has or has not`);
        Object.assign(top, { on: answer, met: top.met || answer });
        continue;
      } else if (word === 'else' && !top.open) {
        top.on = !top.met;
        continue;
      } else if (word === 'endif') {
        const closed = deep.pop();
        if (!closed.open) continue;
      }
      if (!shown()) continue;
      const named = word === 'include' ? rest.match(/^"([^"]+)"/)?.[1] : null, file = named && !named.startsWith('Packages/') ? join(dirname(from), named).replaceAll('\\', '/') : named;
      if (!file) out.push(line);
      else if (!handed.some((h) => h === file.split('/').at(-1)) && !seen.has(file)) {
        seen.add(file);
        let more;
        try {
          more = reads(file);
        } catch {
          throw new Error(`${from} includes ${file}, which is not there to read and which the page does not hand over itself`);
        }
        out.push(followed(more, file));
      }
    }
    return out.join('\n');
  }
  return followed(typeof name === 'string' ? reads(name) : name.text, typeof name === 'string' ? name : name.from);
}

const Vectors = ['vec2', 'vec3', 'vec4'];
const Widened = {
  lerp: ['float lerp(float a, float b, float t) { return mix(a, b, t); }', ...Vectors.flatMap((v) => [`${v} lerp(${v} a, ${v} b, float t) { return mix(a, b, t); }`, `${v} lerp(${v} a, ${v} b, ${v} t) { return mix(a, b, t); }`, `${v} lerp(float a, float b, ${v} t) { return mix(${v}(a), ${v}(b), t); }`, `${v} lerp(float a, ${v} b, float t) { return mix(${v}(a), b, t); }`, `${v} lerp(${v} a, float b, float t) { return mix(a, ${v}(b), t); }`])],
  step: ['float step_(float a, float b) { return step(a, b); }', ...Vectors.flatMap((v) => [`${v} step_(${v} a, ${v} b) { return step(a, b); }`, `${v} step_(float a, ${v} b) { return step(a, b); }`, `${v} step_(${v} a, float b) { return step(a, ${v}(b)); }`])],
  dot: Vectors.flatMap((v) => [`float dot_(${v} a, ${v} b) { return dot(a, b); }`, `float dot_(${v} a, float b) { return dot(a, ${v}(b)); }`, `float dot_(float a, ${v} b) { return dot(${v}(a), b); }`]),
};

const Kinds = 'float|int|uint|bool|[biu]?vec[234]|mat[234]';

function past(t, k) {
  let deep = 0;
  do {
    if (/[([]/.test(t[k])) deep++;
    if (/[)\]]/.test(t[k])) deep--;
    k++;
  } while (deep && k < t.length);
  return k;
}

function operandEnd(t, from) {
  let k = from;
  while (/[\s+\-!~]/.test(t[k])) k++;
  if (t[k] === '(') k = past(t, k);
  else k += t.slice(k).match(/^(?:\d*\.?\d+(?:e[+-]?\d+)?[fu]?|\w+)\.?/i)?.[0].replace(/(\D)\.$/, '$1').length ?? 0;
  for (let more; (more = t.slice(k).match(/^(?:\.\w+|[([])/)); ) k = more[0].length > 1 ? k + more[0].length : past(t, k);
  return k;
}

export function uncast(text) {
  const structs = Object.fromEntries([...text.matchAll(/\bstruct\s+(\w+)\s*\{([^}]*)\}/g)].map(([, name, body]) => [name, body.split(';').map((l) => l.trim()).filter(Boolean).flatMap((l) => {
    const [, kind, names] = l.match(/^(\w+)\s+(.*)$/s) ?? [];
    return kind ? names.split(',').map(() => kind) : [];
  })])), empty = (kind) => (structs[kind] ? `${kind}(${structs[kind].map(empty).join(', ')})` : /^(float|int|uint|bool)$/.test(kind) ? `${kind}(0)` : `${kind}(0.0)`);
  const cast = new RegExp(`(?<!\\w\\s*)\\(\\s*(${[Kinds, ...Object.keys(structs)].join('|')})\\s*\\)\\s*(?=[\\w.(+\\-!~])`);
  let t = text;
  for (let m; (m = t.match(cast)); ) {
    const from = m.index + m[0].length, to = operandEnd(t, from), of = t.slice(from, to);
    if (structs[m[1]] && of !== '0') throw new Error(`${m[0]}${of}: a cast to ${m[1]} the page cannot read`);
    t = `${t.slice(0, m.index)}${structs[m[1]] ? empty(m[1]) : `${m[1]}(${of})`}${t.slice(to)}`;
  }
  return t;
}

export function glsl(hlsl) {
  let t = hlsl.replace(/\/\/[^\n]*/g, '').replace(/^\s*#(include|pragma)[^\n]*$/gm, '').replace(/\[(branch|unroll|loop|flatten)\]/g, '').replace(/ : (SV_\w+|[A-Z]+\d*)(?=[;,)\s{])/g, '');
  for (const [a, b] of Words) t = t.replace(new RegExp(`(?<![\\w.])${a}${/\w$/.test(a) ? '(?!\\w)' : ''}`, 'g'), b);
  t = uncast(t);
  const widened = Object.entries(Widened).filter(([name]) => new RegExp(`\\b${name}\\(`).test(t));
  t = t.replace(/\b(step|dot)\(/g, '$1_(').replace(/\b(patch|input|output|sample|filter|active|common|partition|flat|smooth)\b/g, '$1_').replace(/vec3 (\w+) = (dot_\([^;]*\)|-?[\d.]+);/g, 'vec3 $1 = vec3($2);');
  return [...widened.flatMap(([, own]) => own), ...t.split('\n').map((l) => l.trim()).filter(Boolean)].join('\n');
}

const Handed = ['Core.hlsl', 'Lighting.hlsl', 'CloudShadow.hlsl', 'LowSun.hlsl', 'Underwater.hlsl', 'Air.hlsl', 'FireLight.hlsl', 'StandIn.hlsl', 'GroundShade.hlsl', 'UnderClear.hlsl'];
const Rock = { handed: Handed, has: ['_ROCK_GORGE'], hasNot: ['_ROCK_COLUMNS', '_ROCK_LAYERS', '_ROCK_GORGE_LAYERS'] };
const between = (file, from, to, n = 0) => ({ from: file, text: read(file).split(from)[n + 1].split(to)[0] });
const passOf = (file, asks) => without(without(brought(between(file, 'HLSLPROGRAM', 'ENDHLSL'), asks), /struct Attributes/), /Varyings Vert\(/);

export function made() {
  const shared = brought(between('BrokenCliff.shader', 'HLSLINCLUDE', 'ENDHLSL'), Rock).replace(/CBUFFER_START[^]*?CBUFFER_END/, '').replace(/float _SeaLevel, _SeaUnder;\s*TEXTURE2D\(_SeaSmall0\); SAMPLER\(sampler_SeaSmall0\);/, '');
  const rock = `${without(without(shared, /float3 WayOf\(/), /float3 PlaceOf\(/)}\n${without(passOf('BrokenCliff.shader', Rock), /if \(drowned && _UnderClear\.x > 0\.0\)/)}`;
  return { rock: glsl(rock), ...Object.fromEntries(Object.entries({ water: 'GorgeWater', falls: 'GorgeFalls', mist: 'FallsMist', things: 'GorgeThings' }).map(([k, f]) => [k, glsl(passOf(`${f}.shader`, { handed: Handed }))])) };
}

export const written = () => `// The worn gorge's shaders as the game has them, turned by tools/walk-page/hlsl.mjs and never changed here.\n${Object.entries(made()).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = written();
  writeFileSync(kept, text);
  console.log(`tools/walk-page/page/gorgeshaders.js: ${text.length} bytes`);
}
