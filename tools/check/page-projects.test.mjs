// Every page's own C# project still compiles (tools/*-page/*/*.csproj and the benches they borrow from): one names the files it takes from the bench or the game one by one, so a new file there that an old one asks for stops the page being made, and nobody hears of it until the page is made next. All in one run, so the core they share is built once; nothing of a page is made. A project that is handed the checkout it reads (Reef, Hill, Isle and the others of walk-page) belongs to the branch its place comes from and is left out. Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet, root } from '../walk-code/make.mjs';

const tools = join(root, 'tools'), folders = (at) => readdirSync(at, { withFileTypes: true }).filter((d) => d.isDirectory() && !['bin', 'obj', 'node_modules', 'out', 'build'].includes(d.name)).map((d) => join(at, d.name));

export const projects = () => folders(tools).filter((d) => /(-page|-bench|-by-ear|walk-sail)$/.test(d)).flatMap(folders).flatMap((d) => readdirSync(d).filter((f) => f.endsWith('.csproj')).map((f) => join(d, f)));

const elsewhere = (p) => readFileSync(p, 'utf8').includes('<ProjectReference Include="$(');

test('every page\'s project compiles', { skip: hasNet() ? false : 'no .NET 8 on this machine: the pages\' projects are not compiled' }, () => {
  const all = projects().filter((p) => !elsewhere(p)), folder = mkdtempSync(join(tmpdir(), 'pages-')), file = join(folder, 'all.proj');
  assert.ok(all.length >= 10, `${all.length} projects found`);
  writeFileSync(file, `<Project DefaultTargets="Build">\n  <ItemGroup>\n${all.map((p) => `    <Page Include="${p}" />`).join('\n')}\n  </ItemGroup>\n  <Target Name="Restore"><MSBuild Projects="@(Page)" Targets="Restore" Properties="Configuration=Release" /></Target>\n  <Target Name="Build"><MSBuild Projects="@(Page)" Targets="Build" Properties="Configuration=Release" BuildInParallel="true" ContinueOnError="true" /></Target>\n</Project>\n`);
  const said = spawnSync('dotnet', ['build', file, '-m', '-v', 'q', '--nologo'], { encoding: 'utf8', maxBuffer: 1e8 });
  rmSync(folder, { recursive: true });
  const wrong = [...new Set((said.stdout ?? '').split('\n').filter((l) => /: error /.test(l)).map((l) => l.trim()))];
  assert.deepEqual(wrong.slice(0, 20), []);
  assert.equal(said.status, 0, said.stdout?.slice(-2000));
});
