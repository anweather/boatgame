// The picture of the sand one lands on (Look/LandingSand.cs, brief 635) for the sea bench and the ashore bench: made once by the bench's own dll and kept in build/landing-sand by the text of the code that draws it.
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, renameSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const look = join(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Look');

export function landingSand(run, t, dll, build) {
  const key = ['LandingSand.cs', 'SandWaves.cs'].reduce((h, f) => h.update(readFileSync(join(look, f))), createHash('sha1')).digest('hex').slice(0, 12);
  const folder = join(build, 'landing-sand'), path = join(folder, `${key}.f32`);
  if (!existsSync(path)) {
    mkdirSync(folder, { recursive: true });
    run(t.dotnet, [dll, 'landing-sand', `${path}-${process.pid}`], t.env);
    renameSync(`${path}-${process.pid}`, path);
  }
  return { dims: 4, width: 1024, height: 1024, depth: 6, mips: 11, channels: 4, wrap: 'repeat', filter: 'aniso', path };
}
