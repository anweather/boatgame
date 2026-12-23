// The sky experiments' pictures from the game's own sky shader (#1178, #1347, #1289, #1290): takes the scenes a program wrote (SkyLit.Write), lays each over the bench's inputs with the veil held over the whole map and the cumulus away (or the weather map the scene names), draws them with tools/sky-bench (branch chore/1547-sky-without-unity, a checkout of its own that this changes and puts back), a trial's shader laid over the game's where the scene names one. Usage: node draw.mjs <the bench's checkout> <folder of scenes> <folder for pictures> [name part] [WxH].
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const [bench, scenes, out, part = '', size = '640x360'] = process.argv.slice(2);
const shaders = join(bench, 'unity/Assets/Boat/Scripts/Sky/Shaders');
const common = join(shaders, 'SkyCommon.hlsl'), sky = join(shaders, 'Sky.shader');
const base = join(bench, 'tools/sky-bench/build/base');
const script = join(bench, 'tools/sky-bench/bench.mjs');
const kept = { [common]: readFileSync(common, 'utf8'), [sky]: readFileSync(sky, 'utf8') };

if (!existsSync(join(base, 'inputs.json'))) {
  const dll = join(bench, 'tools/sky-bench/build/skyinputs/skyinputs.dll');
  if (!existsSync(dll)) execFileSync('dotnet', ['build', join(bench, 'tools/sky-bench/Inputs'), '-c', 'Release', '-o', dirname(dll)]);
  execFileSync('dotnet', [dll, base, '1', '2400', '12', '0', '0', '1.7']);
}

function body(text, head) {
  const from = text.indexOf(head);
  if (from < 0) throw new Error(`no ${head}`);
  let depth = 0;
  for (let i = text.indexOf('{', from); i < text.length; i++) {
    if (text[i] === '{') depth++;
    if (text[i] === '}' && --depth === 0) return [from, i + 1];
  }
  throw new Error(`${head} has no end`);
}

function laid(text, head, own) {
  const [from, to] = body(text, head);
  return text.slice(0, from) + own + text.slice(to);
}

function trial(name) {
  writeFileSync(common, kept[common]);
  writeFileSync(sky, kept[sky]);
  if (name.startsWith('halo')) {
    const defines = (name.includes('dogs') || name.includes('arc') ? '#define HALO_DOGS\n' : '') + (name.includes('arc') ? '#define HALO_ARC\n' : '') + (name.includes('here') ? '#define HALO_HERE\n' : '');
    writeFileSync(common, laid(kept[common], 'float3 Veils(float3 d, float3 sun, float3 sky)', defines + readFileSync(join(here, 'halo-trial.hlsl'), 'utf8')));
  }
  if (name === 'moon') writeFileSync(sky, laid(kept[sky], 'float4 Body(float3 d, float3 m, float r, float3 sun, float mottle)', readFileSync(join(here, 'moon-trial.hlsl'), 'utf8')));
}

function held(folder, inputs, high, mid) {
  for (const [name, each] of [['_CloudRegion', [0, 0, 0, 0]], ['_CloudRegion2', [high, mid, 0, 0]]]) {
    const file = join(folder, inputs.textures[name].file);
    const count = readFileSync(join(base, inputs.textures[name].file)).length / 16;
    const all = new Float32Array(count * 4);
    for (let i = 0; i < count; i++) all.set(each, i * 4);
    writeFileSync(file, Buffer.from(all.buffer));
  }
}

mkdirSync(out, { recursive: true });
try {
  for (const file of readdirSync(scenes).filter((f) => f.endsWith('.json') && f.includes(part)).sort()) {
    const scene = JSON.parse(readFileSync(join(scenes, file), 'utf8'));
    const inputs = JSON.parse(readFileSync(join(base, 'inputs.json'), 'utf8'));
    const folder = join(bench, 'tools/sky-bench/build/scene');
    mkdirSync(folder, { recursive: true });
    for (const t of Object.values(inputs.textures)) if (!existsSync(join(folder, t.file))) copyFileSync(join(base, t.file), join(folder, t.file));
    Object.assign(inputs.globals, scene.globals);
    if (scene.map) {
      for (const name of ['_CloudRegion', '_CloudRegion2']) copyFileSync(join(scenes, scene.map + name + '.f32'), join(folder, inputs.textures[name].file));
      inputs.globals._CloudRegionRect = [-60000, -60000, 1 / 120000, 1];
    } else {
      held(folder, inputs, scene.high, scene.mid);
      inputs.globals._CloudDensity = [0];
    }
    writeFileSync(join(folder, 'inputs.json'), JSON.stringify(inputs));
    trial(scene.trial);
    const picture = resolve(out, file.replace('.json', '.png'));
    const said = execFileSync('node', [script, 'draw', '--direct', '--inputs', folder, '--out', picture, '--yaw', String(scene.yaw), '--pitch', String(scene.pitch), '--fov', String(scene.fov), '--size', scene.size || size], { encoding: 'utf8' });
    console.log(said.split('\n')[0]);
  }
} finally {
  for (const [path, text] of Object.entries(kept)) writeFileSync(path, text);
}
