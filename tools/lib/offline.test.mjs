// The tests of tools/lib/offline.mjs: files go to the nearest assembly above them, a new assembly is compiled too, and one that names what it does not reference is caught by the call itself.
import test from 'node:test';
import assert from 'node:assert/strict';
import { assembliesOf, callFor, likestOf, needsOf, scriptingOf, wantedOf } from './offline.mjs';

const texts = {
  'Boat/Scripts/Boat.Play.asmdef': '﻿{"name":"Boat.Play","references":["Boat.Land","Unity.InputSystem"]}',
  'Boat/Scripts/Land/Boat.Land.asmdef': '{"name":"Boat.Land","references":["Boat.World","Boat.Analyzers"]}',
  'Boat/Scripts/Land/Tests/Boat.Land.Tests.asmdef': '{"name":"Boat.Land.Tests","references":["Boat.Land"]}',
  'Boat/Scripts/World/Boat.World.asmdef': '{"name":"Boat.World"}',
  'Boat/Scripts/Parts/Boat.Parts.asmdef': '{"name":"Boat.Parts","references":["Boat.Land"],"includePlatforms":["Editor"]}',
  'Boat/Scripts/Land/Editor/Boat.Parts.asmref': '{"reference":"Boat.Parts"}',
};
const files = [...Object.keys(texts), 'Boat/Scripts/Helm.cs', 'Boat/Scripts/Net/Deep/Run.cs', 'Boat/Scripts/Land/Loose.cs', 'Boat/Scripts/Land/Raising/Step.cs', 'Boat/Scripts/Land/Tests/LooseTests.cs',
  'Boat/Scripts/Land/Editor/LandPart.cs', 'Boat/Scripts/World/World.cs', 'Boat/Scripts/World/Old~/Gone.cs'];
const all = assembliesOf(files, (f) => texts[f]);

test('a file belongs to the nearest assembly above it, and a reference file lends its folder to another', () => {
  assert.deepEqual(all.get('Boat.Play').sources, ['Boat/Scripts/Helm.cs', 'Boat/Scripts/Net/Deep/Run.cs']);
  assert.deepEqual(all.get('Boat.Land').sources, ['Boat/Scripts/Land/Loose.cs', 'Boat/Scripts/Land/Raising/Step.cs']);
  assert.deepEqual(all.get('Boat.Parts').sources, ['Boat/Scripts/Land/Editor/LandPart.cs']);
  assert.deepEqual(all.get('Boat.World').sources, ['Boat/Scripts/World/World.cs'], 'a folder Unity passes over is passed over');
});

test('what is compiled: everything but the tests, or the ones asked for with all they stand on', () => {
  assert.deepEqual(wantedOf(all).sort(), ['Boat.Land', 'Boat.Parts', 'Boat.Play', 'Boat.World']);
  assert.ok(wantedOf(all, { tests: true }).includes('Boat.Land.Tests'));
  assert.deepEqual(wantedOf(all, { built: true }).sort(), ['Boat.Land', 'Boat.Play', 'Boat.World'], 'the built game has no Editor halves');
  assert.deepEqual(wantedOf(all, { only: ['Boat.Land.Tests'] }).sort(), ['Boat.Land', 'Boat.Land.Tests', 'Boat.World']);
});

test('the call keeps what Unity asked for and hands over only the assemblies its own file names', () => {
  const unitys = ['-target:library', '-out:"Library/Bee/artifacts/1E.dag/Boat.Land.dll"', '-refout:"Library/Bee/artifacts/1E.dag/Boat.Land.ref.dll"', '-define:UNITY_EDITOR',
    '-r:"/U/Resources/Scripting/NetStandard/2.1.0/netstandard.dll"', '-r:"Library/Bee/artifacts/1E.dag/Boat.World.ref.dll"', '-r:"Library/Bee/artifacts/1E.dag/Boat.Play.ref.dll"', '"Assets/Boat/Scripts/Land/Gone.cs"'];
  const call = callFor(all.get('Boat.Land'), unitys, all, { out: '/o', sources: '/t/unity/Assets' });
  assert.deepEqual(needsOf(all.get('Boat.Land'), all), ['Boat.World']);
  assert.ok(call.includes('-define:UNITY_EDITOR') && call.includes('-r:"/U/Resources/Scripting/NetStandard/2.1.0/netstandard.dll"'));
  assert.ok(call.includes('-r:"/o/Boat.World.ref.dll"') && !call.some((l) => /Boat\.Play/.test(l)), 'an assembly it does not name is not handed over, so its use fails');
  assert.ok(call.includes('-out:"/o/Boat.Land.dll"') && !call.some((l) => /Library\/Bee/.test(l) || /Gone\.cs/.test(l)));
  assert.ok(call.includes('"/t/unity/Assets/Boat/Scripts/Land/Raising/Step.cs"'));
  assert.equal(scriptingOf(unitys), '/U/Resources/Scripting');
  assert.equal(scriptingOf(['-target:library']), null);
});

test('an assembly Unity has not compiled yet borrows the call of the one most like it: every package it names, and as few more as can be', () => {
  const known = ['Boat.World', 'Boat.Land', 'Boat.Play', 'Boat.Parts'], fresh = (...references) => ({ name: 'Boat.New', references, editorOnly: false, sources: [] });
  assert.equal(likestOf(fresh('Boat.World', 'Unity.InputSystem'), all, known), 'Boat.Play');
  assert.equal(likestOf(fresh('Boat.World'), all, known), 'Boat.World');
  assert.equal(likestOf({ ...fresh('Boat.Land'), editorOnly: true }, all, known), 'Boat.Parts', "an Editor's one borrows from an Editor's");
  assert.equal(likestOf(fresh('Boat.World'), all, []), undefined);
});
