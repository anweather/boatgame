#!/usr/bin/env node
// How many forms of each of the game's shaders a player's build compiles, counted with no Unity: every pass and stage by its keyword lines, less what the pipeline's settings, the scenes' fog, the saved materials and the project's own sieve (Editor/FormsBuilt.cs, FormsNeverMet.cs) leave out; and how many of them one line changed in an include costs again.
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';
import { versionOf } from '../lib/reopen.mjs';
import { drawn } from '../lib/forms-never-met.mjs';
import { walk } from '../check/unity-compile/assemblies.mjs';
import { editorData, lockedPackages, packageFolders } from '../check/unity-compile/editor.mjs';
import { blanked, choicesOf, machines, placer, pragmasOf, programsOf, rowsOf, worldOf } from '../check/unity-compile/shaders.mjs';

const usage = `node tools/measure/shader-forms.mjs [<shader name,...>] [--include Air.hlsl] [--unity <folder>] [--mac] [--played] [--words]
    a table, worst first: each shader's forms in a player's build (a form is one keyword set of one stage of one pass), those
      that reach the include (Air.hlsl), and the forms with every keyword line that could be on taken at its word
    --words: under each pass the words that multiply it, and how many of its forms each leaves if it goes
    --unity: another clone's or worktree's unity folder; --mac: as the Mac's build counts them (the PC's otherwise, which has no SKY_MIXED); --played: a build for the start files of a play build alone (tools/make/build.mjs --played)`;

const passesLeftOut = new Set(['UniversalGBuffer', 'Meta', 'Universal2D', 'XRMotionVectors']);
const singleLooks = new Set(['SKY_FLUFF', 'SKY_LOW_SUN', 'SKY_SEA', 'SKY_COMBED', 'SKY_GLOW', 'SKY_HEAPS', 'SEA_BLUE', 'SEA_TORN', 'SEA_GLOW', 'SEA_SILVER']);
const instanced = new Set(['INSTANCING_ON', 'PROCEDURAL_INSTANCING_ON']);
const lightModeOf = (text) => [...text.matchAll(/"LightMode"\s*=\s*"([^"]+)"/g)].at(-1)?.[1] ?? null;

export function met(on, declared, casting, mixed = true) {
  if (!mixed && on.has('SKY_MIXED')) return false;
  if ([...on].some((w) => singleLooks.has(w))) return false;
  return !on.has('_SAND_OVERLAY') || ((!declared.has('_SAND_PATCH') || on.has('_SAND_PATCH')) && !on.has('LOD_FADE_CROSSFADE') && !casting);
}

export function materialsOf(files, read) {
  const byShader = new Map();
  for (const f of files.filter((f) => f.endsWith('.mat'))) {
    const text = read(f), guid = /m_Shader: \{fileID: -?\d+, guid: (\w+)/.exec(text)?.[1];
    if (!guid) continue;
    const words = [...(/m_ValidKeywords:\n((?:\s+- \w+\n)*)/.exec(text)?.[1] ?? '').matchAll(/- (\w+)/g)].map((m) => m[1]);
    if (!byShader.has(guid)) byShader.set(guid, []);
    byShader.get(guid).push({ words, instanced: /m_EnableInstancingVariants: 1/.test(text) });
  }
  return byShader;
}

const spread = (rows) => rows.reduce((sets, r) => sets.flatMap((s) => r.map((w) => (w ? [...s, w] : s))), [[]]);
const together = (sets) => new Set(sets.map((s) => [...new Set(s)].sort().join(' ')));

export function formsOf(rows, stage, { pipeline, named, materials, casting = false, without = null, shader = null, played = false, mixed = true }) {
  const here = rows.filter((r) => r.kind !== 'dynamic_branch' && (!r.stage || r.stage === stage)).map((r) => ({ ...r, words: r.words.filter((w) => w !== without) })).filter((r) => r.words.some((w) => !/^_+$/.test(w)));
  const declared = new Set(here.flatMap((r) => r.words));
  const instancing = here.filter((r) => r.words.some((w) => instanced.has(w))), features = new Set(here.filter((r) => r.kind === 'shader_feature').flatMap((r) => r.words));
  const looks = [[], ...materials.flatMap((m) => { const words = m.words.filter((w) => features.has(w)); return m.instanced && instancing.length ? [words, [...words, 'INSTANCING_ON']] : [words]; })];
  const others = here.filter((r) => r.kind === 'multi_compile' && !instancing.includes(r)).map((r) => choicesOf(r, pipeline, named));
  const kept = [...together(looks.flatMap((l) => spread(others).map((s) => [...s, ...l])))].filter((s) => met(new Set(s.split(' ')), declared, casting, mixed));
  return drawn(kept, shader, played);
}

export function counted(file, text, { place, world, materials, macros, played = false, mixed = true }) {
  const shader = /^\s*Shader\s+"([^"]+)"/m.exec(text)?.[1] ?? null;
  const passes = [];
  for (const program of file.endsWith('.compute') ? [{ pass: 'compute', blocks: [{ text, line: 1 }], line: 1 }] : programsOf(text)) {
    const lightMode = lightModeOf(blanked(text).split('\n').slice(0, program.line).join('\n'));
    if (passesLeftOut.has(lightMode)) continue;
    const pragmas = program.blocks.flatMap((b) => pragmasOf(b.text, b.line, file, place, new Map(macros.map((m) => [m, '1'])), new Set([file]))), rows = rowsOf(pragmas);
    const how = { ...world, materials, casting: lightMode === 'ShadowCaster', shader, played, mixed }, tell = (stage) => {
      const forms = formsOf(rows, stage, how), words = new Set(forms.flatMap((f) => f.split(' ')).filter(Boolean));
      return { pass: program.pass, stage, blocks: program.blocks, forms, by: [...words].map((w) => ({ word: w, on: forms.filter((f) => f.split(' ').includes(w)).length })).filter((w) => w.on < forms.length).map((w) => ({ ...w, left: formsOf(rows, stage, { ...how, without: w.word }).length })) };
    };
    for (const { words: [, kernel] } of pragmas.filter((p) => p.words[0] === 'kernel')) passes.push({ ...tell('compute'), pass: kernel });
    for (const stage of ['vertex', 'fragment'].filter((s) => pragmas.some((p) => p.words[0] === s))) passes.push(tell(stage));
  }
  return passes;
}

export function reaches(blocks, file, place, name, read) {
  const seen = new Set(), look = (text, from) => [...blanked(text).matchAll(/^[ \t]*#[ \t]*include(?:_with_pragmas)?[ \t]+["<]([^">\n]+)[">]/gm)].some((m) => {
    if (path.posix.basename(m[1]) === name) return true;
    const to = m[1].startsWith('Packages/') ? null : place(m[1], from);
    if (!to || seen.has(to)) return false;
    seen.add(to);
    return look(read(to), to);
  });
  return blocks.some((b) => look(b.text, file));
}

async function main(args) {
  const after = (flag) => (args.includes(flag) ? args[args.indexOf(flag) + 1] : null);
  const unity = path.resolve(after('--unity') ?? path.join(root, 'unity')), include = after('--include') ?? 'Air.hlsl', only = args[0] && !args[0].startsWith('--') ? args[0].split(',') : null;
  const cache = path.join(root, '.cache', 'unity-compile'), version = versionOf(unity), builtIn = lockedPackages(unity).filter((p) => p.source === 'builtin').map((p) => p.name);
  const { data } = await editorData(version, cache, builtIn, console.log), packages = await packageFolders(unity, cache, data, console.log);
  const files = [...walk(path.join(unity, 'Assets')).map((f) => `Assets/${f}`), 'ProjectSettings/QualitySettings.asset'], read = (f) => readFileSync(f, 'utf8'), ours = (f) => read(path.join(unity, f));
  const place = placer(unity, new Map(packages.map((p) => [p.name, p.folder])), path.dirname(unity)), world = worldOf(unity, files), materials = materialsOf(files, ours);
  const macros = machines[args.includes('--mac') ? 1 : 0].macros, rows = [];
  for (const f of files.filter((f) => /\.(shader|compute)$/.test(f) && !/\/(Tests|Editor)\//.test(f) && (!only || only.some((o) => f.includes(o))))) {
    const at = path.join(unity, f), meta = existsSync(`${at}.meta`) ? /^guid: (\w+)/m.exec(read(`${at}.meta`))?.[1] : null;
    const passes = counted(at, read(at), { place, world, materials: materials.get(meta) ?? [], macros, played: args.includes('--played'), mixed: args.includes('--mac') }).map((p) => ({ ...p, reaches: reaches(p.blocks, at, place, include, read) }));
    rows.push({ name: path.basename(f).replace('.shader', ''), passes, all: passes.reduce((n, p) => n + p.forms.length, 0), again: passes.filter((p) => p.reaches).reduce((n, p) => n + p.forms.length, 0) });
  }
  rows.sort((a, b) => b.all - a.all || a.name.localeCompare(b.name));
  console.log(`| shader | forms | again when ${include} changes | dearest pass |\n|---|---|---|---|`);
  for (const r of rows) {
    const worst = [...r.passes].sort((a, b) => b.forms.length - a.forms.length)[0];
    console.log(`| ${r.name} | ${r.all} | ${r.again} | ${worst ? `${worst.pass}, ${worst.stage}, ${worst.forms.length}` : ''} |`);
    if (args.includes('--words')) for (const p of r.passes.filter((p) => p.by.length)) console.log(`    ${p.pass}, ${p.stage}, ${p.forms.length}: ${p.by.sort((a, b) => a.left - b.left || a.word.localeCompare(b.word)).map((w) => `${w.word} ${w.left}`).join(', ')}`);
  }
  console.log(`${rows.reduce((n, r) => n + r.all, 0)} forms in ${rows.length} shaders; ${rows.reduce((n, r) => n + r.again, 0)} of them again when ${include} changes`);
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  if (process.argv.includes('--help')) console.log(usage);
  else await main(process.argv.slice(2));
}
