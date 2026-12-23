// The sea's shaders with the trial rip laid in (#1685): a copy of Scripts/Sea/Shaders with Rip.hlsl beside it and two lines more in Sea.shader, in a folder of its own where the other modules' shaders stand as links, so nothing of the game changes. Fails when the sea's shader no longer has the lines it hangs on.
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, symlinkSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
export const scripts = resolve(here, '../../../unity/Assets/Boat/Scripts');

const once = (text, line, more) => {
  if (text.split(line).length !== 2) throw new Error(`Sea.shader does not have this line once: ${line}`);
  return text.replace(line, `${line}\n${more}`);
};

export const ripped = (text) => once(
  once(text, '#include "SeaGlow.hlsl"', '            #include "Rip.hlsl"'),
  'foam = max(foam, shoreLace);',
  '                RipLaid(p.xz, SampleSH(half3(0, 1, 0)) * sqrt(shade) + sun * light.direction.y, holes, color, foam);',
);

export function shadersMade(folder) {
  const into = join(folder, 'Scripts'), sea = join(into, 'Sea/Shaders');
  const text = ripped(readFileSync(join(scripts, 'Sea/Shaders/Sea.shader'), 'utf8')), own = readFileSync(join(here, 'Rip.hlsl'), 'utf8');
  const same = (file, held) => existsSync(file) && readFileSync(file, 'utf8') === held;
  if (same(join(sea, 'Sea.shader'), text) && same(join(sea, 'Rip.hlsl'), own)) return sea;
  rmSync(into, { recursive: true, force: true });
  mkdirSync(join(into, 'Sea'), { recursive: true });
  for (const name of readdirSync(scripts)) if (name !== 'Sea') symlinkSync(join(scripts, name), join(into, name));
  for (const name of readdirSync(join(scripts, 'Sea'))) if (name !== 'Shaders') symlinkSync(join(scripts, 'Sea', name), join(into, 'Sea', name));
  cpSync(join(scripts, 'Sea/Shaders'), sea, { recursive: true });
  writeFileSync(join(sea, 'Sea.shader'), text);
  writeFileSync(join(sea, 'Rip.hlsl'), own);
  return sea;
}
