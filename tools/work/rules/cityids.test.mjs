// The city id rule (C102), tools/work/rules/cityids.mjs: a city's id checked in code outside the catalog and its own kit is found, by a literal or a const naming it; data rows, words and comments are not; and the repository's are counted as warnings until C103.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { cityIdFindings, readKinds, ownKit, CatalogFile, Fails } from './cityids.mjs';

const B = 'unity/Assets/Boat/Scripts/';
const catalog = `public static class CityKinds {
    public static readonly CityKind[] All = {
        new CityKind("bone", "the bone city", "whalefall", plan: "SpineAndRibs", kit: "bone", ground: Level, hinterland: "bone", people: "bone", night: WarmWindows, voice: "bone"),
        new CityKind("caps", "the town in the caps", "fungus", plan: "CapsAndBridges", kit: "cap", ground: AsItLies, hinterland: "caps", people: "cap", night: WarmWindows, voice: "cap"),
    };
}`;

test('the catalog is read: each kind and its parts\' ids', () => {
  assert.deepEqual(readKinds(catalog), [
    { id: 'bone', kit: 'bone', hinterland: 'bone', people: 'bone', voice: 'bone' },
    { id: 'caps', kit: 'cap', hinterland: 'caps', people: 'cap', voice: 'cap' },
  ]);
});

test('a check by a city\'s id is found, by its literal or a const naming it', () => {
  const found = cityIdFindings([
    [B + 'City/Look/CityFronts.cs', 'class CityFronts {\n void F(string city) { if (city == "bone") G(); var x = city switch { "cap" => 1, _ => 0 }; var y = uses["caps"]; Find("bone"); }\n}'],
    [B + 'IslandMaker/CityThemes.cs', 'public static class CityThemes {\n public const string Bone = "bone", Pontoon = "floating pontoon";\n bool B(CityTheme t) => t.id != Bone;\n}'],
    [B + 'IslandMaker/CityPlaces.cs', 'class CityPlaces {\n bool G(CityTheme t) => t.id == CityThemes.Bone;\n}'],
  ], catalog);
  assert.deepEqual(found.findings.map((f) => `${f.path.slice(B.length)}:${f.line} ${f.id} ${f.how}`), [
    'City/Look/CityFronts.cs:2 bone compared',
    'City/Look/CityFronts.cs:2 cap a switch arm',
    'City/Look/CityFronts.cs:2 caps a key',
    'City/Look/CityFronts.cs:2 bone a lone argument',
    'IslandMaker/CityPlaces.cs:2 bone compared as CityThemes.Bone',
    'IslandMaker/CityThemes.cs:2 bone named Bone',
    'IslandMaker/CityThemes.cs:3 bone compared as CityThemes.Bone',
  ]);
  assert.equal(found.warnings.length, Fails ? 0 : 7);
});

test('the catalog, the city\'s own kit, data rows, words, comments, tests and another kit\'s name are not checks', () => {
  const found = cityIdFindings([
    [B + 'CityKinds/CityKinds.cs', 'class CityKinds { bool B(string s) => s == "bone"; }'],
    [B + 'IslandMaker/City/BoneWall.cs', 'class BoneWall { bool B(string s) => s == "bone"; }'],
    [B + 'IslandMaker/City/CapKit.cs', 'class CapKit { bool B(string s) => s == "cap" || s == "caps"; }'],
    [B + 'IslandMaker/City/CityLooks.cs', 'class CityLooks { static L[] All = { L("bone", "rib", "whalefall") }; }'],
    [B + 'World/PeopleShapes.cs', 'class PeopleShapes { bool B(string t) => t.Contains("bone"); }'],
    [B + 'Talk/Folk.cs', '// if (s == "bone")\nclass Folk { string s = "say \\"bone\\" here"; }'],
    [B + 'IslandMaker/Tests/CityTests.cs', 'class CityTests { bool B(string s) => s == "bone"; }'],
    [B + 'IslandMaker/WorldSites.cs', 'class WorldSites { public const string GiantBiome = "giant"; }'],
    [B + 'IslandMaker/HouseForms.cs', 'class HouseForms { static F[] Bone; bool B(F[] f) => f == Bone; }'],
  ], catalog);
  assert.deepEqual(found.findings, []);
  assert.ok(ownKit(B + 'IslandMaker/City/HulkKit.cs', 'hulks'));
  assert.ok(ownKit(B + 'CityKits/Bone/Walls.cs', 'bone'));
  assert.ok(!ownKit(B + 'IslandMaker/City/ConeKit.cs', 'bone'));
});

test('the repository: the nine kinds read, and every check by a city\'s id counted', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['-C', root, 'ls-files', '--cached', '--others', '--exclude-standard', 'unity/Assets/Boat/Scripts'], { encoding: 'utf8' }).split('\n').filter((p) => p.endsWith('.cs'));
  const found = cityIdFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')]), readFileSync(root + CatalogFile, 'utf8'));
  assert.equal(found.kinds, 9);
  assert.ok(found.findings.some((f) => f.path.endsWith('City/Look/CityFronts.cs')));
  if (Fails) assert.deepEqual(found.errors, []);
});
