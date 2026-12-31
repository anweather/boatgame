// The kit of steps as the page runs it: the game's own C# (Paths/Steps) turned to JavaScript by tools/walk-code. Usage: node tools/ledges-page/kit.mjs writes build/kit.js.
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turned } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build');
const Asked = ['StepsLaid:new5,Height,Under,Beneath,Blend,steps', 'StepsShapes:Of', 'StepsSkin:verts,normals,told,grain,tris', 'WornPath:Along,halfWide', 'UnityEngine.Vector2:x,new2', 'UnityEngine.Color:r'];
const Handled = ['StepsLaid$', 'StepsShapes$', 'WornPath$', 'Vector2$'];

export function kit() {
  mkdirSync(build, { recursive: true });
  const text = turned(Asked, join(build, 'kit-whole.js'), Handled);
  writeFileSync(join(build, 'kit.js'), text);
  return text;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) console.log(`${kit().length} bytes`);
