// The city id rule (C102), tools/work/rules/cityids.mjs: a city's id checked in code outside the catalog and its own kit is found, by a literal or a const naming it; data rows, words and comments are not; and the repository's have none since C103; a kit reached by its type outside the catalog, its kit and the kits' folder is found and held to the known list.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { cityIdFindings, byTypeFindings, knownText, readKinds, ownKit, CatalogFile, KnownFile, Fails } from './cityids.mjs';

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
    [B + 'People/Shapes/PeopleShapes.cs', 'class PeopleShapes { bool B(string t) => t.Contains("bone"); }'],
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
  assert.ok(Fails);
  assert.deepEqual(found.errors, []);
  const byType = byTypeFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')]), readFileSync(root + CatalogFile, 'utf8'), readFileSync(root + KnownFile, 'utf8'));
  assert.deepEqual(byType.errors, []);
  for (const people of ['City/Game/CityIndoors.cs', 'City/Game/CityIndoorsShown.cs', 'City/Game/CityWindowsShown.cs', 'City/Scene/CityPeople.cs'])
    assert.ok(!byType.uses.has(B + people), people);
});

test('a kit reached by its type: a type at the top of its own files or a look in its name, outside the catalog, the kit and the kits\' folder; the known list holds what is left', () => {
  const files = [
    [B + 'IslandMaker/City/BoneRooms.cs', 'public static class BoneRooms {\n public enum Stuff { A }\n}'],
    [B + 'IslandMaker/City/KitBuildings.cs', 'class KitBuildings { object R => BoneRooms.Furnish; string L = "bone.kelp"; }'],
    [B + 'City/Game/CityIndoors.cs', 'class CityIndoors {\n bool F() => BoneRooms.Furnished("x");\n string L = "bone.kelp";\n Stuff s;\n}'],
    [B + 'City/Look/BoneCobbles.cs', 'public static class BoneCobbles { string L = "bone.rib"; object R => BoneRooms.Home; }'],
    [B + 'City/Look/CityGround.cs', '// BoneRooms\nclass CityGround { string L = "salt.crust"; string W = "a bone. kelp"; }'],
  ];
  const found = byTypeFindings(files, catalog, '');
  assert.deepEqual(found.findings.map((f) => `${f.path.slice(B.length)}:${f.line} ${f.what}`), [
    'City/Game/CityIndoors.cs:2 the type BoneRooms',
    'City/Game/CityIndoors.cs:3 the look "bone.kelp"',
  ]);
  assert.equal(found.errors.length, 2);
  const listed = knownText(found.uses);
  assert.deepEqual(byTypeFindings(files, catalog, listed).errors, []);
  assert.equal(byTypeFindings(files, catalog, listed.replace('CityIndoors.cs 2', 'CityIndoors.cs 1')).errors.length, 1);
  assert.deepEqual(byTypeFindings(files, catalog, listed + 'Scripts/City/Look/CityFronts.cs 4\n').fewer, ['Scripts/City/Look/CityFronts.cs 0 (4 listed)']);
});
