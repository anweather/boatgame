// The Editor's test runner (tools/check/tests.cs, B460) run outside Unity: its body compiled into a small .NET program whose assembly is named Boat.Tests, with fixtures that count their set-ups and tear-downs; each class's [OneTimeSetUp] and [OneTimeTearDown] run once, [SetUp] and [TearDown] round every test, a failing one too, [TestCase], [TestCaseSource] and [Values] cases each run with their arguments and are counted. Skipped where dotnet is not on the path.
import test from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const dotnet = process.env.DOTNET ?? 'dotnet';
const noDotnet = spawnSync(dotnet, ['--version'], { encoding: 'utf8' }).status === 0 ? false : 'skipped: no dotnet';

const fixtures = `using System.Collections.Generic;
using NUnit.Framework;

public static class Seen { public static List<string> Log = new(); }

public class Counting
{
    [OneTimeSetUp] public void Once() => Seen.Log.Add("once");
    [SetUp] public void Before() => Seen.Log.Add("setup");
    [TearDown] public void After() => Seen.Log.Add("teardown");
    [OneTimeTearDown] public void Last() => Seen.Log.Add("last");
    [Test] public void Passes() => Seen.Log.Add("passes");
    [Test] public void Fails() { Seen.Log.Add("fails"); Assert.Fail("as meant"); }
    [TestCase(1, "a")] [TestCase(2, "b")] public void Cases(int n, string s) => Seen.Log.Add("case " + n + s);
    static IEnumerable<TestCaseData> Source() { yield return new TestCaseData(3); yield return new TestCaseData(4); }
    [TestCaseSource(nameof(Source))] public void FromSource(int n) => Seen.Log.Add("source " + n);
    [TestCaseSource("Nowhere")] public void Lost(int n) { }
}

public class OnlyCases
{
    [TestCase(0.5f)] public void Half(float x) => Assert.AreEqual(0.5f, x);
    [Test] public void Valued([Values(1, 2)] int n) => Assert.Greater(n, 0);
}

public class Program
{
    public static void Main()
    {
        System.Console.WriteLine(Runner.Run());
        System.Console.WriteLine("LOG " + string.Join(",", Seen.Log));
    }
}
`;

test("the Editor's runner calls each class's set-ups and tear-downs and runs its cases (B460)", { skip: noDotnet, timeout: 300000 }, () => {
  const dir = path.join(root, '.cache', 'tests-runner');
  mkdirSync(dir, { recursive: true });
  const body = readFileSync(path.join(root, 'tools', 'check', 'tests.cs'), 'utf8').split('\n').slice(1).join('\n')
    .replace('@@ONLY@@', 'Counting,OnlyCases').replace('@@LONG@@', 'no').replace('@@LIST@@', 'no');
  writeFileSync(path.join(dir, 'Runner.cs'), `public static class Runner\n{\n    public static string Run()\n    {\n${body}\n    }\n}\n`);
  writeFileSync(path.join(dir, 'Fixtures.cs'), fixtures);
  writeFileSync(path.join(dir, 'Boat.Tests.csproj'), `<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><AssemblyName>Boat.Tests</AssemblyName><Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings><NoWarn>CS8321;CS0162</NoWarn></PropertyGroup>
  <ItemGroup><PackageReference Include="NUnit" Version="3.14.0" /></ItemGroup>
</Project>
`);
  const r = spawnSync(dotnet, ['run', '-c', 'Release', '--project', dir], { cwd: dir, encoding: 'utf8', maxBuffer: 1 << 26 });
  const out = (r.stdout ?? '') + (r.stderr ?? '');
  assert.equal(r.status, 0, out);
  const log = (out.match(/^LOG (.*)$/m) ?? [])[1]?.split(',') ?? [];
  const count = (w) => log.filter((x) => x === w).length;
  assert.equal(count('once'), 1, out);
  assert.equal(count('last'), 1, out);
  assert.equal(count('setup'), 6, out);
  assert.equal(count('teardown'), 6, out);
  assert.ok(log.indexOf('fails') < log.lastIndexOf('teardown'), 'the failing test is torn down');
  for (const w of ['case 1a', 'case 2b', 'source 3', 'source 4']) assert.ok(log.includes(w), w);
  assert.match(out, /FAIL Counting\.Fails\(?\)?: as meant/);
  assert.match(out, /FAIL Counting\.Lost: not run, its \[TestCaseSource\("Nowhere"\)\] was not found/);
  assert.match(out, /class Counting: 7 run, 2 failed/);
  assert.match(out, /pass Half\(0\.5\)/);
  assert.match(out, /class OnlyCases: 3 run\n/);
});
