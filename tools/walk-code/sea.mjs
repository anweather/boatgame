// Takes one of the game's own shaders to the page: the sea as the sea bench drew it (`node tools/sea-bench/bench.mjs draw ... --keep`), its two compiled halves turned from SPIR-V to GLSL ES 3.00 by spirv-cross and laid beside the numbers, textures and mesh they were drawn with, in out/sea. A texture nothing filled is taken out, as a phone's shader may read sixteen and the sea reads seventeen. Usage: node tools/walk-code/sea.mjs <the kept run's sea folder>
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { out } from './make.mjs';

const Cross = () => process.env.SKY_BENCH_SPIRV_CROSS ?? readdirSync('/opt/vksdk').map((v) => join('/opt/vksdk', v, 'x86_64/bin/spirv-cross')).find(existsSync) ?? 'spirv-cross';

export function without(text, name) {
  let all = text.replace(new RegExp(`^uniform highp sampler2D ${name};\\n`, 'm'), ''), at;
  const calls = new RegExp(`\\btexture(Lod|Grad)?\\(${name}\\b|\\btexelFetch\\(${name}\\b`);
  while ((at = all.search(calls)) >= 0) {
    let end = all.indexOf('(', at) + 1;
    for (let deep = 1; deep; end++) deep += all[end] === '(' ? 1 : all[end] === ')' ? -1 : 0;
    all = `${all.slice(0, at)}vec4(0.0)${all.slice(end)}`;
  }
  return all;
}

export const plainName = (name) => name.replace(/^SPIRV_Cross_Combined/, '').replace(/sampler_\w+$/, '');

export function turned(run, stage, black) {
  let text = execFileSync(Cross(), [join(run, stage), '--version', '300', '--es'], { encoding: 'utf8', maxBuffer: 1e8 }).replace('precision mediump float', 'precision highp float');
  for (const [, name] of [...text.matchAll(/^uniform highp sampler2D (\w+);/gm)]) if (black.has(plainName(name))) text = without(text, name);
  return text.replace(/\b(in|out)_var_TEXCOORD/g, 'passed_').replace(/\btype_Globals\b/g, stage.includes('vert') || stage.startsWith('sea') ? 'Numbers' : 'ToneNumbers');
}

function laid(run) {
  const lines = readFileSync(join(run, 'manifest.txt'), 'utf8').trim().split('\n').map((l) => l.split(' ')), at = lines.findLastIndex((l) => l[0] === 'pass' && l[2] === 'sea.frag.spv'), into = join(out, 'sea');
  mkdirSync(into, { recursive: true });
  const textures = {}, black = new Set(), said = JSON.parse(execFileSync(Cross(), [join(run, 'sea.frag.spv'), '--reflect'], { encoding: 'utf8', maxBuffer: 1e8 })), named = Object.fromEntries(said.separate_images.map((i) => [i.binding, i.name]));
  for (const [kind, binding, from] of lines.slice(at + 1).slice(0, lines.slice(at + 1).findIndex((l) => l[0] === 'into'))) {
    if (kind !== 'image') continue;
    if (from === 'black') {
      black.add(named[binding]);
      continue;
    }
    const line = lines.find((l) => ['tex', 'storage'].includes(l[0]) && l[1] === from), saved = lines.find((l) => l[0] === 'save' && l[1] === from), file = saved?.[2] ?? line.find((w) => /\.f32$/.test(w)), sizes = line.filter((w) => /^\d+$/.test(w)).map(Number), [w, h] = line[0] === 'storage' ? sizes : sizes.slice(1);
    copyFileSync(join(run, file), join(into, file.replace(/\.\w+$/, '.bin')));
    textures[named[binding]] = { file: file.replace(/\.\w+$/, '.bin'), w, h, half: file.endsWith('.f16'), slanted: /Detail|Lace|Small/.test(named[binding]), mips: /Detail|Lace|Small|CloudRegion/.test(named[binding]) };
  }
  for (const f of ['sea-vertices.bin', 'sea-triangles.bin']) copyFileSync(join(run, f), join(into, f));
  copyFileSync(join(run, lines[at][4]), join(into, 'numbers.bin'));
  copyFileSync(join(run, lines.findLast((l) => l[2] === 'tone.frag.spv')[4]), join(into, 'tone.bin'));
  const [, , w, h] = lines.find((l) => l[0] === 'target' && l[1] === 'toned');
  writeFileSync(join(into, 'sea.json'), JSON.stringify({ w: +w, h: +h, cut: [...black], textures, vert: turned(run, 'sea.vert.spv', black), frag: turned(run, 'sea.frag.spv', black), tone: turned(run, 'tone.frag.spv', black) }));
  copyFileSync(join(out, '../page/sea.html'), join(out, 'sea.html'));
  copyFileSync(join(out, '../page/sea.js'), join(out, 'sea.js'));
  console.log(`cut: ${[...black].join(', ')}; kept ${Object.keys(textures).length} textures`);
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) laid(resolve(process.argv[2]));
