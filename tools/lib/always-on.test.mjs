// The shaders' words on all the time, read from the game's code, and a recording made before one of them (tools/lib/always-on.mjs), on small stand-ins for the code, two shaders and their lists.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { alwaysOn, asBuilt, listLacks, passesWith, staleOf, staleSaid, truth } from './always-on.mjs';
import { judged } from '../check/guards/forms-fresh.mjs';

const news = 'public static class AllNew { const string Weather = "village-weather"; public static readonly NewPart[] Parts = { new("low-haze", "haze"), new(Weather, "all weathers"), }; public static readonly string[] VillageWeatherTurnsOn = { "town-sound" }; }';
const builder = 'class WindowsBuild { void Build() { LowHaze = SessionState.GetBool(LowHazeAsked, true); Mountain = SessionState.GetBool(MountainAsked, false); var o = new Options { extraScriptingDefines = System.Array.FindAll(new[] { Mountain ? Peaks.Define : null, LowHaze ? global::LowHaze.Define : null }, d => d != null), }; } }';
const haze = {
  file: 'Air/LowHaze.cs',
  text: `// "LOW" comes first
public static class LowHaze
{
    public const string Flag = "-low-haze", Keyword = "LOW_HAZE", Define = "BOAT_LOW_HAZE";
#if BOAT_LOW_HAZE
    public static readonly bool InThisBuild = true;
#else
    public static readonly bool InThisBuild = false;
#endif
    public static bool Asked { get; } = CommandLine.Has(Flag);
}`,
};
const shown = (body, more = '') => ({ file: 'Air/AirShown.cs', text: `public static class AirShown { public static bool Low => LowHaze.Asked && (LowHaze.InThisBuild || Application.isEditor); ${more} public static void Laid() { ${body} } }` });
const on = (...files) => alwaysOn(files, { builder, news }).map((w) => w.keyword);

test('a word turned on by a switch everybody has and a define the plain build is made with is on all the time', () => {
  assert.deepEqual(alwaysOn([haze, shown('if (Low) Shader.EnableKeyword(LowHaze.Keyword); else Shader.DisableKeyword(LowHaze.Keyword);')], { builder, news }), [{ keyword: 'LOW_HAZE', file: 'Air/AirShown.cs' }]);
  assert.deepEqual(on(haze, shown('if (!Low) { Debug.Log("off; (never"); return; } Shader.EnableKeyword("LOW_HAZE");')), ['LOW_HAZE']);
  assert.deepEqual(on(haze, shown('Shader.SetKeyword(word, Low);', 'static readonly GlobalKeyword word = GlobalKeyword.Create(LowHaze.Keyword);')), ['LOW_HAZE']);
});

test('a word only sometimes on is not: by the weather, by the picture\'s detail, by a loop, or turned off again somewhere', () => {
  assert.deepEqual(on(haze, shown('Shader.SetKeyword(wet, Rains(now) && Low);', 'static readonly GlobalKeyword wet = GlobalKeyword.Create("KIT_WET");')), []);
  assert.deepEqual(on(haze, shown('if (Settings.Detail == 0) Shader.EnableKeyword("PLAIN"); else Shader.DisableKeyword("PLAIN");')), []);
  assert.deepEqual(on(haze, shown('foreach (string k in Looks) if (Low) Shader.EnableKeyword("LOOK");')), []);
  assert.deepEqual(on(haze, shown('if (Low) Shader.EnableKeyword("PATCH");', 'static void Off() { Shader.DisableKeyword("PATCH"); }')), []);
  assert.deepEqual(on(haze, shown('if (CommandLine.Has("-single")) Shader.EnableKeyword("SINGLE");')), []);
  assert.deepEqual(on(haze, shown('material.EnableKeyword("ONE_THING");')), []);
});

test('what is not known stays not known, and a part left out of the build is left out', () => {
  const known = (w) => ({ yes: true, no: false })[w] ?? null;
  assert.deepEqual(['yes && maybe', 'no && maybe', 'yes || maybe', '!(no || maybe)', '!no', 'yes ? yes : yes', 'yes == no'].map((w) => truth(w, known)), [null, false, true, null, true, null, null]);
  assert.deepEqual(asBuilt('#if A && !B\none\n#elif B\ntwo\n#else\nthree\n#endif', ['A']).split('\n').filter(Boolean), ['one']);
});

const land = 'Shader "Boat/Land" { SubShader { Pass { Name "ForwardLit"\n Stencil { Pass Replace }\n#pragma multi_compile_fragment _ LOW_HAZE\n#pragma multi_compile _ KIT_WET\n } Pass { Name "ShadowCaster" } } }';
const sky = 'Shader "Boat/Sky" { SubShader { Pass {\n// #pragma multi_compile _ LOW_HAZE\n} } }';
const list = (chapter, words) => ({ chapter, text: `# OSXPlayer-Metal\nBoat/Land | FORWARDLIT | ${words} | kept\nBoat/Land | SHADOWCASTER | - | kept\nBoat/Sky | <UNNAMED PASS 0> | - | kept\n` });
const words = [{ keyword: 'LOW_HAZE', file: 'Air/AirShown.cs' }];

test('the passes that can have a word are found by their names', () => {
  assert.deepEqual(passesWith(land, 'LOW_HAZE'), { name: 'Boat/Land', passes: ['FORWARDLIT'] });
  assert.deepEqual(passesWith(sky, 'LOW_HAZE').passes, []);
});

test('a recording made without the word is old, chapter by chapter, and the line says the word and what to run', () => {
  const stale = staleOf(words, [land, sky], [list('home', '-'), list('walk', 'KIT_WET')]);
  assert.deepEqual(stale, [{ keyword: 'LOW_HAZE', file: 'Air/AirShown.cs', chapters: [{ chapter: 'home', forms: 1 }, { chapter: 'walk', forms: 1 }] }]);
  assert.match(staleSaid('Mac', stale)[0], /^Mac: LOW_HAZE is on .*Air\/AirShown\.cs.*home \(1\), walk \(1\)\. Record again.*forms\.mjs record$/);
  assert.deepEqual(staleOf(words, [land, sky], [list('home', 'LOW_HAZE'), list('city', '-')])[0].chapters.map((c) => c.chapter), ['city']);
  const guard = judged([{ machine: 'Mac', words, chapters: ['home', 'walk'], stale }]);
  assert.deepEqual([guard.pass, guard.value, guard.max], [false, 1, 0]);
});

test('the list a machine without a recording has is said to lack the word, and is not counted', () => {
  const met = (words) => `  m_Shaders:\n  - first: {fileID: 4800000, guid: aa, type: 3}\n    second:\n      variants:\n      - keywords: ${words}\n        passType: 13\n  - first: {fileID: 4800000, guid: bb, type: 3}\n    second:\n      variants:\n      - keywords: \n        passType: 13\n`, of = (guid) => ({ aa: land, bb: sky })[guid];
  assert.deepEqual(listLacks(words, met('KIT_WET'), of), [{ keyword: 'LOW_HAZE', forms: 1 }]);
  assert.deepEqual(listLacks(words, met('KIT_WET\n          LOW_HAZE'), of), []);
  const guard = judged([{ machine: 'Windows', words, chapters: [], stale: [], instead: listLacks(words, met('KIT_WET'), of) }]);
  assert.equal(guard.pass, true);
  assert.match(guard.lines[1], /nothing is old; not counted: .*without LOW_HAZE \(1 forms of shaders/);
});

test('one made with it is not, nor one that lacks a word only sometimes on, nor a machine with none', () => {
  assert.deepEqual(staleOf(words, [land, sky], [list('home', 'KIT_WET LOW_HAZE')]), []);
  assert.deepEqual(staleOf([], [land, sky], [list('home', '-')]), []);
  const guard = judged([{ machine: 'Windows', words, chapters: [], stale: [] }, { machine: 'Mac', words, chapters: ['home'], stale: [] }]);
  assert.equal(guard.pass, true);
  assert.match(guard.lines.join('\n'), /Windows: nothing is recorded, so nothing is old\nMac: recorded with them in home/);
});
