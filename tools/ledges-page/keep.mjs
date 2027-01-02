// Works the pass through broken ledges out anew and keeps it in the file the game reads (704, LandPlan/Ledges/LedgesKept.cs): run it after a change of LedgesPass, LedgesRock or LedgesSkin; half a minute. Usage: node tools/ledges-page/keep.mjs
import { execFileSync } from 'node:child_process';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../..');
execFileSync('dotnet', ['run', '--project', join(here, 'Maker'), '-c', 'Release', '--', '--keep', join(root, 'unity/Assets/StreamingAssets/Ledges/pass.bin')], { stdio: 'inherit' });
