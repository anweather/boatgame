// A great city's island exported for the paper map (C131): `node tools/city/plan-export.mjs [seed] [city] [folder]` runs the island tool's `planexport` (core/Islands/PlanExport.cs) and writes world/cities/<city>/plan/: the island's heights (heights.png, 16-bit grey, and their scale in island.json), its ground colours (ground.png), the quay and landings, today's plan (plan.json) and the rules a layout is checked by (rules.json). Bone (Mawas, seed 13) by default.
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { build, dotnet } from '../lib/core.mjs';
import { root } from '../lib/machine.mjs';

export const islandsProject = path.join(root, 'core', 'Islands', 'Islands.csproj');
export const islandsDll = path.join(root, 'core', 'Islands', 'bin', 'Release', 'net8.0', 'islands.dll');

export function parse(argv) {
  if (argv.includes('--help') || argv.includes('-h')) return { help: true };
  const [seed = '13', city = 'bone', folder] = argv;
  if (!/^\d+$/.test(seed)) throw new Error(`the seed is a whole number, not "${seed}"`);
  return { seed: Number(seed), city, folder: folder ?? path.join('world', 'cities', city, 'plan') };
}

export const usage = 'node tools/city/plan-export.mjs [seed 13] [city bone] [folder world/cities/<city>/plan]: the island, its ground, today\'s plan and the rules for the paper map';

function main() {
  const a = parse(process.argv.slice(2));
  if (a.help) {
    console.log(usage);
    return;
  }
  build(islandsProject);
  process.stdout.write(execFileSync(dotnet(), [islandsDll, 'planexport', String(a.seed), a.city, path.resolve(root, a.folder)], { encoding: 'utf8', maxBuffer: 1 << 26 }));
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
