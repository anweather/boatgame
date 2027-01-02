// The parts of unity-compile that need no Unity: the archive's blocks, versions and defines, what an assembly stands on, the shaders' passes and keyword sets, the .meta files, and the errors' wording.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { aloneStream, blocksOf, parseBlocks, tarReader, varint, writeBlocks } from './unity-compile/archive.mjs';
import { compareVersions, constraintsHold, definesFor, inRange, isManaged, planFor, pluginOf, targets, versionDefinesOfUnity, wholeOf } from './unity-compile/assemblies.mjs';
import { installedEditors, partOf, wantedOfEditor } from './unity-compile/editor.mjs';
import { metaFaults } from './unity-compile/metas.mjs';
import { olderCompiler, olderUnderWine } from './unity-compile/older.mjs';
import { askedDefines, errorsIn, gathered } from './unity-compile/scripts.mjs';
import { choicesOf, errorOf, machines, machinesAsked, namedKeywords, narrowed, olderModel, pipelineKeywords, pragmasOf, programsOf, rowsOf, seenByOlder, setsOf, slowestOf, slowestOfEach, unheardByVertex, variantsOf } from './unity-compile/shaders.mjs';

function folder(files, use) {
  const at = mkdtempSync(path.join(tmpdir(), 'unity-compile-'));
  try {
    for (const [name, text] of Object.entries(files)) { mkdirSync(path.dirname(path.join(at, name)), { recursive: true }); writeFileSync(path.join(at, name), text); }
    return use(at);
  } finally { rmSync(at, { recursive: true, force: true }); }
}

function tarEntry(name, body) {
  const head = Buffer.alloc(512);
  head.write(name, 0);
  head.write('0000644\0', 100);
  head.write(`${body.length.toString(8).padStart(11, '0')}\0`, 124);
  head.write('        ', 148);
  head.write('0', 156);
  head.write('ustar\x0000', 257, 'latin1');
  head.write(`${head.reduce((a, b) => a + b, 0).toString(8).padStart(6, '0')}\0 `, 148);
  return Buffer.concat([head, Buffer.from(body), Buffer.alloc((512 - (body.length % 512)) % 512)]);
}

const xz = spawnSync('xz', ['--version']).status === 0;

test('a block taken out of an .xz unpacks alone', { skip: xz ? false : 'no xz here' }, () => {
  const plain = Buffer.from(Array.from({ length: 300000 }, (_, i) => (i * 7919) % 251)), packed = spawnSync('xz', ['-zc', '-T2', '--block-size=100000'], { input: plain, maxBuffer: 1e8 }).stdout;
  const foot = packed.subarray(-12), size = (foot.readUInt32LE(4) + 1) * 4, blocks = blocksOf(packed.subarray(-12 - size, -12));
  assert.deepEqual(blocks.map((b) => b.opened), [0, 100000, 200000]);
  const one = blocks[1], bytes = packed.subarray(one.from, one.from + Math.ceil(one.packed / 4) * 4);
  const out = spawnSync('xz', ['-dc'], { input: aloneStream(packed.subarray(0, 12), foot.subarray(8, 10), one, bytes), maxBuffer: 1e8 });
  assert.equal(out.status, 0, String(out.stderr));
  assert.deepEqual(out.stdout, plain.subarray(100000, 200000));
});

test('the numbers of an .xz index and the lists of blocks go there and back', () => {
  assert.deepEqual(varint(300), [172, 2]);
  assert.equal(writeBlocks(new Set([5, 3, 4, 9])), '3-5,9');
  assert.deepEqual(parseBlocks('3-5,9'), [3, 4, 5, 9]);
});

test('a tar is read in pieces, and picked up again after a gap', () => {
  const all = Buffer.concat([tarEntry('a/one.cs', 'x'.repeat(700)), tarEntry('a/two.png', 'y'.repeat(2000)), tarEntry('a/three.cs', 'three')]);
  const read = (pieces) => { const got = []; const eat = tarReader((n) => n.endsWith('.cs'), (n, b) => got.push([n, b.length])); for (const [from, to] of pieces) eat(all.subarray(from, to), from); return got; };
  assert.deepEqual(read([[0, 900], [900, 2100], [2100, all.length]]), [['a/one.cs', 700], ['a/three.cs', 5]]);
  assert.deepEqual(read([[2048, all.length]]), [['a/three.cs', 5]]);
});

test('only what is read is taken from the Editor', () => {
  const wanted = wantedOfEditor(['com.unity.ugui']), data = 'Editor/Data/';
  for (const f of ['Managed/UnityEngine/UnityEngine.CoreModule.dll', 'DotNetSdkRoslyn/csc.dll', 'Tools/libdxcompiler.so', 'Resources/PackageManager/BuiltInPackages/com.unity.ugui/Runtime/A.cs']) assert.ok(wanted(data + f), f);
  for (const f of ['Tools/libRL.so', 'DotNetSdkRoslyn/de/a.dll', 'Resources/PackageManager/BuiltInPackages/com.unity.ugui/Documentation~/A.cs', 'Resources/PackageManager/BuiltInPackages/com.unity.other/A.cs']) assert.ok(!wanted(data + f), f);
});

test('the Editor is looked for where the Hub puts it, and its parts where each system keeps them', () => {
  assert.match(installedEditors('6000.3.27f1', 'win32', {})[0].replaceAll('\\', '/'), /\/Unity\/Hub\/Editor\/6000\.3\.27f1\/Editor\/Data$/);
  assert.deepEqual(installedEditors('6000.3.27f1', 'darwin', { UNITY_EDITOR: '/x' }), ['/x', '/Applications/Unity/Hub/Editor/6000.3.27f1/Unity.app/Contents']);
  folder({ 'Resources/Scripting/NetStandard/a': '', 'Frameworks/libdxcompiler.dylib': '' }, (at) => {
    assert.equal(partOf(at, 'NetStandard'), path.join(at, 'Resources', 'Scripting', 'NetStandard'));
    assert.equal(partOf(at, 'libdxcompiler.dylib'), path.join(at, 'Frameworks', 'libdxcompiler.dylib'));
    assert.equal(partOf(at, 'nothing'), null);
  });
});

test('versions and their ranges as an .asmdef means them', () => {
  assert.ok(compareVersions('2.13.3', '2.9') > 0);
  assert.ok(compareVersions('1.0.0-pre.7', '1.0.0') < 0);
  assert.ok(compareVersions('6000.3.27f1', '6000.3.0a6') > 0);
  for (const [version, range, holds] of [['1.0.0', '', true], ['1.0.0', '1.0.0', true], ['0.9', '1.0.0', false], ['2.0.0', '[1.0,2.0)', false], ['1.5.0', '[1.0,2.0)', true], ['2.0.0', '(1.0,2.0]', true], ['1.0.0', '[1.0.0]', true]]) assert.equal(inRange(version, range), holds, `${version} in ${range}`);
});

test('the defines tell the Editor, Windows and the Mac apart', () => {
  const settings = { defines: ['OURS'], input: 1, il2cpp: false }, of = (id) => definesFor(targets.find((t) => t.id === id), '6000.3.27f1', settings);
  assert.ok(of('editor').has('UNITY_EDITOR') && of('editor').has('UNITY_STANDALONE_WIN') && of('editor').has('OURS'));
  assert.ok(!of('windows').has('UNITY_EDITOR') && of('windows').has('UNITY_STANDALONE_WIN') && !of('windows').has('ENABLE_LEGACY_INPUT_MANAGER'));
  assert.ok(of('mac').has('UNITY_STANDALONE_OSX') && !of('mac').has('UNITY_STANDALONE_WIN'));
  const versions = versionDefinesOfUnity('6000.3.27f1');
  assert.ok(versions.includes('UNITY_6000_3_OR_NEWER') && versions.includes('UNITY_2022_3_OR_NEWER') && !versions.includes('UNITY_6000_4_OR_NEWER'));
  assert.ok(constraintsHold(['A || B', '!C'], new Set(['B'])) && !constraintsHold(['A'], new Set()));
});

test('a plugin is for the platforms its .meta names', () => {
  const editorOnly = pluginOf('PluginImporter:\n  defineConstraints:\n  - UNITY_INCLUDE_TESTS\n  isExplicitlyReferenced: 1\n  platformData:\n  - first:\n      Any: \n    second:\n      enabled: 0\n  - first:\n      Editor: Editor\n    second:\n      enabled: 1\n');
  assert.ok(editorOnly.enabled('Editor') && !editorOnly.enabled('Win64') && editorOnly.explicit);
  assert.deepEqual(editorOnly.constraints, ['UNITY_INCLUDE_TESTS']);
  assert.ok(pluginOf('labels:\n- RoslynAnalyzer\nPluginImporter:\n').analyzer);
  assert.ok(!isManaged(Buffer.from('not a library')));
});

test('an assembly is compiled where it belongs, on what it names', () => {
  const file = (d) => JSON.stringify(d);
  folder({
    'Low/Low.asmdef': file({ name: 'Low' }), 'Low/A.cs': '#if UNITY_EDITOR\n#endif', 'High/High.asmdef': file({ name: 'High', references: ['Low', 'Gone'] }), 'High/B.cs': '',
    'High/Editor/Tools.asmdef': file({ name: 'Tools', references: ['High'], includePlatforms: ['Editor'] }), 'High/Editor/C.cs': '', 'Low/Editor/Tools.asmref': file({ reference: 'Tools' }), 'Low/Editor/D.cs': '', 'Loose.cs': '', 'Hidden~/E.cs': '',
  }, (at) => {
    const whole = wholeOf([{ folder: at, ours: true, id: 'here', shown: (f) => f }]), plan = (id) => planFor(targets.find((t) => t.id === id), whole, { version: '6000.3.27f1', settings: { defines: [], netStandard: true, editorNetStandard: false, input: 1 }, packages: [] });
    assert.deepEqual(whole.faults, ['Loose.cs:1: in no assembly: no .asmdef in its folder or above it', 'High/High.asmdef:1: references Gone, which is no assembly here']);
    assert.deepEqual([...plan('editor').keys()].sort(), ['High', 'Low', 'Tools']);
    assert.deepEqual([...plan('mac').keys()].sort(), ['High', 'Low']);
    assert.deepEqual(plan('editor').get('Tools').files.map((f) => path.basename(f)), ['C.cs', 'D.cs']);
    assert.ok(!plan('editor').get('Tools').standard && plan('editor').get('Low').standard);
  });
});

test('the words a source asks about, and the errors as path:line', () => {
  assert.deepEqual([...askedDefines('#if A && !B // C\n  #elif D\n[Conditional("E")]\nF')], ['A', 'B', 'D', 'E']);
  const root = path.resolve('/repo'), errors = errorsIn([`${path.join(root, 'unity', 'A.cs')}(4,7): error CS0246: no such type`, 'error CS0006: no file'], root);
  assert.deepEqual(errors, ['unity/A.cs:4: CS0246: no such type', 'CS0006: no file']);
  const lines = gathered([{ assembly: 'X', target: 'windows', errors: ['e'] }, { assembly: 'X', target: 'mac', errors: ['e'] }, ...targets.map((t) => ({ assembly: 'Y', target: t.id, errors: ['f'] }))], targets);
  assert.deepEqual(lines, ['e [X, the Windows player and the Mac player only]', 'f [Y]']);
});

const shader = `Shader "A"
{
    SubShader
    {
        HLSLINCLUDE
        float shared;
        ENDHLSL
        Pass // { not this
        {
            Name "Lit"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ OURS NEVER
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma shader_feature_local _BUMP
            #pragma multi_compile_instancing
            #include_with_pragmas "more.hlsl"
            ENDHLSL
        }
    }
}`;

test('what a stencil does as it passes is no new pass, and the pass keeps its name', () => {
  assert.deepEqual(programsOf(shader.replace('Name "Lit"', 'Name "Lit"\n Stencil { Comp Always\n Pass Replace\n }')).map((p) => p.pass), ['Lit']);
});

test('a shader is read by its passes, with the lines they stand on', () => {
  const [program, ...rest] = programsOf(shader);
  assert.equal(rest.length, 0);
  assert.equal(program.pass, 'Lit');
  assert.deepEqual(program.blocks.map((b) => b.line), [5, 11]);
  assert.throws(() => programsOf(`${shader}\n}`), /:23: a } with no {/);
  assert.throws(() => programsOf(shader.slice(0, -1)), /a { with no }/);
});

test('the pragmas of an include count, by its own #if', () => folder({ 'more.hlsl': '#if defined(SHADER_API_METAL)\n#pragma dynamic_branch _ MAC\n#else\n#pragma multi_compile _ PC\n#endif' }, (at) => {
  const of = (macros) => rowsOf(pragmasOf('#include_with_pragmas "more.hlsl"', 1, 'a.shader', (f) => path.join(at, f), new Map(macros), new Set(['a.shader'])));
  assert.deepEqual(of([]), [{ kind: 'multi_compile', stage: null, words: ['_', 'PC'] }]);
  assert.deepEqual(of([['SHADER_API_METAL', '1']]), [{ kind: 'dynamic_branch', stage: null, words: ['_', 'MAC'] }]);
  assert.deepEqual(pragmasOf('#include "more.hlsl"', 1, 'a.shader', (f) => path.join(at, f), new Map(), new Set(['a.shader'])), []);
}));

test('no keyword told to the fragment half alone changes what the vertex half hands it: Metal draws nothing then', () => {
  const wrong = shader.replace('#pragma multi_compile_instancing', '#pragma multi_compile_instancing\n            #pragma multi_compile_local_fragment _ GRIT\n            struct Varyings\n            {\n                float4 at : SV_POSITION;\n                #ifdef GRIT\n                float inward : TEXCOORD1;\n                #endif\n            };');
  assert.deepEqual(unheardByVertex(wrong), ['Lit: GRIT']);
  assert.deepEqual(unheardByVertex(wrong.replace('local_fragment _ GRIT', 'local _ GRIT')), []);
  const files = spawnSync('git', ['ls-files', 'unity/Assets/Boat/*.shader'], { encoding: 'utf8' }).stdout.trim().split('\n');
  assert.ok(files.length > 50);
  assert.deepEqual(files.flatMap((f) => unheardByVertex(readFileSync(f, 'utf8')).map((l) => `${f}, ${l}`)), []);
});

test('a keyword is on when the pipeline, a material or the code turns it on', () => {
  const named = namedKeywords([{ file: 'A.cs', text: 'Shader.EnableKeyword("OURS"); m.DisableKeyword("NEVER");' }, { file: 'a.mat', text: '  m_ValidKeywords:\n  - _BUMP\n  m_InvalidKeywords: []\n' }]);
  assert.deepEqual([...named], ['OURS', '_BUMP']);
  const pipeline = pipelineKeywords('  m_PrefilteringModeScreenSpaceOcclusion: 2\n  m_PrefilteringModeMainLightShadows: 3\n', [], { lightmaps: false, fogModes: new Set([3]) });
  const choices = (...words) => choicesOf({ words }, pipeline, named);
  assert.deepEqual(choices('_', 'OURS', 'NEVER'), [null, 'OURS']);
  assert.deepEqual(choices('_', '_SCREEN_SPACE_OCCLUSION'), ['_SCREEN_SPACE_OCCLUSION']);
  assert.deepEqual(choices('_', '_MAIN_LIGHT_SHADOWS', '_MAIN_LIGHT_SHADOWS_CASCADE'), ['_MAIN_LIGHT_SHADOWS', '_MAIN_LIGHT_SHADOWS_CASCADE']);
  assert.deepEqual(choices('_', 'LIGHTMAP_ON'), [null]);
  assert.deepEqual(choices('_', 'FOG_LINEAR', 'FOG_EXP', 'FOG_EXP2'), [null, 'FOG_EXP2']);
  const { variants } = variantsOf('a.shader', shader, { place: () => null, world: { pipeline, named }, most: 64 });
  assert.equal(variants.filter((v) => v.entry === 'Vert').length, 8);
  assert.ok(variants.filter((v) => v.entry === 'Frag').every((v) => v.on.includes('_SCREEN_SPACE_OCCLUSION')));
  for (const v of variants) assert.ok(v.defines.includes(`SHADER_TARGET=${v.on.includes('INSTANCING_ON') ? 35 : 25}`));
});

test('too many keyword sets are cut to few that hold every pair', () => {
  const rows = [['a', 'b', 'c'], ['d', 'e'], ['f', 'g'], ['h', 'i'], ['j', 'k', 'l']], { sets, whole } = setsOf(rows, 10);
  assert.ok(!whole && sets.length < 20);
  rows.forEach((r, i) => rows.slice(i + 1).forEach((s, j) => r.forEach((x) => s.forEach((y) => assert.ok(sets.some((set) => set[i] === x && set[i + 1 + j] === y), `${x} with ${y}`)))));
  assert.equal(setsOf(rows, 1000).sets.length, 72);
  assert.deepEqual(setsOf([], 10).sets, [[]]);
});

test("a shader's error is given where it stands, or at its pragma", () => {
  const root = path.resolve('/repo');
  assert.equal(errorOf('unity/A/../B.hlsl:7:3: error: no such name', root, { line: 2 }, 'unity/A.shader'), 'unity/B.hlsl:7: no such name');
  assert.equal(errorOf('unity/A/Packages/com.unity.x/C.hlsl:9:1: error: bad', root, { line: 2 }, 'unity/A.shader'), 'Packages/com.unity.x/C.hlsl:9: bad');
  assert.equal(errorOf('error: missing entry point definition', root, { line: 2 }, 'unity/A.shader'), 'unity/A.shader:2: missing entry point definition');
});

test('a .meta missing, left over or copied', () => {
  const id = (n) => `fileFormatVersion: 2\nguid: ${String(n).repeat(32)}\n`;
  folder({ 'A.cs': '', 'A.cs.meta': id(1), 'B.cs': '', 'C.cs': '', 'C.cs.meta': id(1), 'D.cs.meta': id(2), 'Docs~/x.md': '', '.keep': '' }, (at) => {
    assert.deepEqual(metaFaults(at, (f) => f).map((m) => m.error), ['B.cs:1: no B.cs.meta beside it', 'C.cs.meta:2: the same guid as A.cs.meta', 'D.cs.meta:1: a .meta whose file or folder is not there']);
  });
});

test('the slowest variants are said first, with their seconds, ten at most', () => {
  const times = Array.from({ length: 12 }, (_, i) => ({ seconds: i, what: `Sky.shader: ${i}` }));
  const said = slowestOf(times);
  assert.equal(said.length, 10);
  assert.equal(said[0], '   11.0 s  Sky.shader: 11');
  assert.deepEqual(slowestOf([{ seconds: 61.24, what: 'b' }, { seconds: 61.24, what: 'a' }]), ['   61.2 s  a', '   61.2 s  b']);
});

test("Unity's older compiler is asked with both machines' words, and alone when that is asked for", () => {
  const words = (asked) => asked.map((m) => `${m.macros[0]}${m.older ? ' older' : ''}`);
  assert.deepEqual(words(machinesAsked(null, false)), machines.map((m) => m.macros[0]));
  assert.deepEqual(words(machinesAsked('a.dll', false)), ['SHADER_API_D3D11', 'SHADER_API_METAL', 'SHADER_API_D3D11 older', 'SHADER_API_METAL older']);
  assert.deepEqual(words(machinesAsked('a.dll', true)), ['SHADER_API_D3D11 older', 'SHADER_API_METAL older']);
});

test('one entry and one set of keywords can be asked alone', () => {
  const all = [{ entry: 'Line', on: [] }, { entry: 'Trace', on: [] }, { entry: 'Trace', on: ['A', 'B'] }];
  assert.deepEqual(narrowed(all, {}), all);
  assert.deepEqual(narrowed(all, { entry: 'Trace' }), all.slice(1));
  assert.deepEqual(narrowed(all, { entry: 'Trace', words: ['B', 'A'] }), all.slice(2));
  assert.deepEqual(narrowed(all, { words: [] }), all.slice(0, 2));
});

test('on Linux it needs Wine and a builder, and says how to get them', () => {
  assert.equal(olderUnderWine('/nowhere', 'darwin'), null);
  assert.throws(() => olderUnderWine('/nowhere', 'linux', () => false), /no Wine.*apt-get/);
  assert.throws(() => olderUnderWine('/nowhere', 'linux', (f) => f.includes('wine')), /no builder.*apt-get/);
});

test("without being asked for it runs on Windows alone, by the shader model Unity gives the target", () => {
  assert.equal(olderCompiler('/nowhere', 'linux', {}), null);
  assert.equal(olderCompiler('/nowhere', 'darwin', {}), null);
  folder({ 'System32/d3dcompiler_47.dll': '' }, (at) => assert.equal(olderCompiler('/nowhere', 'win32', { SystemRoot: at }), path.join(at, 'System32', 'd3dcompiler_47.dll')));
  assert.equal(olderModel('ps_6_0', 35), 'ps_4_0');
  assert.equal(olderModel('cs_6_0', 50), 'cs_5_0');
});

test('the older compiler is not asked for the words a shader hands to the newer one', () => {
  const said = (line) => pragmasOf(line, 1, 'a.shader', () => null);
  assert.equal(seenByOlder(said('#pragma use_dxc metal'), ['SHADER_API_METAL']), false);
  assert.equal(seenByOlder(said('#pragma use_dxc metal'), ['SHADER_API_D3D11']), true);
  assert.equal(seenByOlder(said('#pragma use_dxc'), ['SHADER_API_D3D11']), false);
  assert.equal(seenByOlder(said('#pragma target 3.5'), ['SHADER_API_METAL']), true);
});

test('of each group of forms over the limit, the slowest is the one timed again alone', () => {
  const times = [['a', 70], ['a', 90], ['a', 20], ['b', 59], ['c', 61]].map(([group, seconds]) => ({ group, seconds }));
  assert.deepEqual(slowestOfEach(times, 60).map((t) => [t.group, t.seconds]), [['a', 90], ['c', 61]]);
});
