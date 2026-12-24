// Makes the world's page: the game's own C# compiled to WebAssembly ahead of time (Maker/, .NET's browser-wasm), the grounds thinned (Native/), and both packed beside the page as gzipped base64 in .json files of under 1 MB, so that any host of plain files serves them. Usage: node tools/world-page/make.mjs [--page] (the page's own files only, the engine as it is). Needs .NET 8 with its wasm-tools: dotnet workload install wasm-tools.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), build = join(here, 'build');
const PartMost = 940000, Assembly = 'worldpage';
const Streaming = join(root, 'unity/Assets/StreamingAssets'), Speeds = [join(root, 'docs/research/evenings-to-the-ship/raft-speeds.txt'), join(root, 'docs/research/ship-to-the-door/ship-speeds.txt')];
export const native = join(here, 'Native/bin/Release/net8.0/worldnative.dll'), data = join(build, 'data');

const run = (args) => execFileSync('dotnet', args, { cwd: root, stdio: ['ignore', 'ignore', 'inherit'], maxBuffer: 1e9 });

export function makeData() {
  run(['build', join(here, 'Native'), '-c', 'Release', '-v', 'q', '-nologo']);
  mkdirSync(data, { recursive: true });
  run([native, 'thin', Streaming, data]);
  for (const f of readdirSync(join(Streaming, 'Cliffs'))) if (f.endsWith('.walls')) copyFileSync(join(Streaming, 'Cliffs', f), join(data, f));
  for (const f of Speeds) copyFileSync(f, join(data, f.split('/').pop()));
}

export function pack(framework, to = join(out, 'engine')) {
  rmSync(to, { recursive: true, force: true });
  mkdirSync(to, { recursive: true });
  const list = { assembly: `${Assembly}.dll`, length: 0, files: [] };
  const add = (name, bytes, isData) => {
    const text = gzipSync(bytes, { level: 9 }).toString('base64'), parts = [];
    for (let k = 0; k * PartMost < text.length; k++) {
      const part = `${name.replace(/[^A-Za-z0-9-]+/g, '-')}-${k}.json`;
      writeFileSync(join(to, part), JSON.stringify([text.slice(k * PartMost, (k + 1) * PartMost)]) + '\n');
      parts.push(part);
    }
    list.length += text.length;
    list.files.push({ name, parts, ...(isData ? { data: true } : {}) });
  };
  for (const f of readdirSync(framework).sort()) {
    if (f.endsWith('.js')) copyFileSync(join(framework, f), join(to, f));
    else if (/\.(wasm|json|dat)$/.test(f)) add(f, readFileSync(join(framework, f)));
  }
  for (const f of readdirSync(data).sort()) add(f, readFileSync(join(data, f)), true);
  writeFileSync(join(to, 'engine.json'), JSON.stringify(list, null, 1) + '\n');
}

export function layPage() {
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(out)) if (f !== 'engine') rmSync(join(out, f), { recursive: true });
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
}

export const size = (f) => (statSync(f).isDirectory() ? readdirSync(f).reduce((n, x) => n + size(join(f, x)), 0) : statSync(f).size);

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (!process.argv.includes('--page')) {
    makeData();
    const published = join(build, 'published');
    rmSync(published, { recursive: true, force: true });
    run(['publish', join(here, 'Maker'), '-c', 'Release', '-p:OnThePage=true', '-p:Ahead=true', '-o', published, '-v', 'q', '-nologo']);
    pack(join(published, 'wwwroot/_framework'));
  }
  if (!existsSync(join(out, 'engine/engine.json'))) throw new Error('no engine yet: run make.mjs without --page');
  layPage();
  console.log(`made ${out}: ${(size(out) / 1e6).toFixed(1)} MB`);
}
