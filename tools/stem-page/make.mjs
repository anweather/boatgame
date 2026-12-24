// Makes the page one sails and walks an island on a stem in (brief 420): the game's own pieces of it from core/Experiments/CloudPeak/StemDrawn.cs (stem-page), packed into parts a page can hold, and StemIsle turned into page/rules.js by the walking page's turner. Usage: node tools/stem-page/make.mjs [--seed 420] [--built] [--page], the last for the page's own files alone; into tools/stem-page/out/.
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { root, turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const Asked = ['StemIsle:new1,Rock,Land,Top,Inside,FloorAt,Under,crackWay,crackBearing,stem,reach,peak,hole,Moored,Spot,mouth,way,trail,Bar,seed'], Most = 880000;
const args = process.argv.slice(2), seed = args.includes('--seed') ? args[args.indexOf('--seed') + 1] : '420';

function rules(to) {
  const said = spawnSync('dotnet', [turner(), root, to, ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = readFileSync(to, 'utf8').split('\n').filter((l) => !/^\s*\/\//.test(l)).join('\n');
  writeFileSync(to, `// The island's own rock and ways, made from StemIsle's C# by tools/stem-page/make.mjs and never changed here.\n${text}`);
}

if (!args.includes('--page')) {
  if (!args.includes('--built')) builtCore(project);
  rmSync(out, { recursive: true, force: true });
  mkdirSync(join(out, 'raw'), { recursive: true });
  console.log(execFileSync(dotnet(), [tool, 'stem-page', join(out, 'raw'), seed], { encoding: 'utf8' }).trim());
  const sent = {}, rock = readFileSync(join(out, 'raw/rock.bin')), told = JSON.parse(readFileSync(join(out, 'raw/isle.json'), 'utf8')), finer = Math.min(...told.chunks.filter((c) => c[0] > 0).map((c) => c[4]));
  rmSync(join(out, 'raw/rock.bin'));
  writeFileSync(join(out, 'raw/first.bin'), rock.subarray(0, finer));
  writeFileSync(join(out, 'raw/finer.bin'), rock.subarray(finer));
  writeFileSync(join(out, 'raw/isle.json'), JSON.stringify({ ...told, finer }));
  for (const file of readdirSync(join(out, 'raw')).filter((f) => f.endsWith('.bin'))) {
    const name = file.slice(0, -4), text = gzipSync(readFileSync(join(out, 'raw', file)), { level: 9 }).toString('base64');
    sent[name] = Math.ceil(text.length / Most);
    for (let k = 0; k < sent[name]; k++) writeFileSync(join(out, `${name}-${k}.json`), JSON.stringify(text.slice(k * Most, (k + 1) * Most)));
  }
  writeFileSync(join(out, 'sent.json'), JSON.stringify(sent));
  copyFileSync(join(out, 'raw/isle.json'), join(out, 'isle.json'));
  rmSync(join(out, 'raw'), { recursive: true });
  rules(join(out, 'rules.js'));
}
for (const file of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', file), join(out, file));
const bytes = readdirSync(out).reduce((sum, f) => sum + statSync(join(out, f)).size, 0);
console.log(`out/: ${readdirSync(out).length} files, ${(bytes / 1048576).toFixed(1)} MB`);
