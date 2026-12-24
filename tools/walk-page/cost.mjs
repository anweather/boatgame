// What a pixel of each of the page's own programs asks of a graphics card, with no card here: Mesa's compiler for AMD's cards (tools/sky-bench/cost.c) reads the very GLSL the page hands the browser. Cycles are its estimate for one group of pixels from first to last, reads the texture reads as written, not as run through loops. Needs mesa-vulkan-drivers, libvulkan-dev and glslang-tools (apt). Usage: node tools/walk-page/cost.mjs [<another page's folder> to stand beside this one].
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build/cost'), host = join(build, 'cost'), source = join(here, '../sky-bench/cost.c'), icd = '/usr/share/vulkan/icd.d/radeon_icd.json', card = process.env.RADV_FORCE_FAMILY ?? 'navi21', run = promisify(execFile);

export function standsAlone(frag) {
  const given = [];
  let place = 0;
  const text = frag.replace(/^#version.*\n/, '').replace(/^precision .*;\n/gm, '').replace(/^((?:flat )?)in ((?:highp )?)(\w+) ([\w, ]+);/gm, (_, flat, precise, type, names) => names.split(',').map((n) => {
    given.push([flat, type, n.trim(), place]);
    return `layout(location = ${place++}) ${flat}in ${type} ${n.trim()};`;
  }).join('\n'));
  const vert = `#version 450\n${given.map(([flat, type, n, k]) => `layout(location = ${k}) ${flat}out ${type} ${n};`).join('\n')}\nvoid main() {\n  float k = float(gl_VertexIndex);\n${given.map(([, type, n]) => `  ${n} = ${type}(k);`).join('\n')}\n  gl_Position = vec4(k, k * 0.5, 0.5, 1.0);\n}\n`;
  return { vert, frag: `#version 450\n${text}` };
}

export async function costOf(name, shader) {
  const folder = join(build, name.replace(/\W+/g, '-'));
  mkdirSync(folder, { recursive: true });
  const own = standsAlone(shader.frag), says = {};
  for (const [stage, text] of Object.entries(own)) {
    writeFileSync(join(folder, `p.${stage}`), text);
    says[stage] = (await run('glslangValidator', ['-V', '-R', '--aml', '--amb', '-q', '-o', join(folder, `${stage}.spv`), join(folder, `p.${stage}`)], { maxBuffer: 1 << 27 }).catch((e) => {
      throw new Error(`${name}: ${e.stdout.slice(0, 900)}`);
    })).stdout;
  }
  const bound = new Map();
  for (const l of says.frag.split('\n')) {
    const [, at, binding] = /^(.+?): offset .*binding (\d+)/.exec(l) ?? [];
    if (at) bound.set(binding, /gl_DefaultUniformBlock/.test(at) ? 'u' : 'c');
  }
  const { stdout } = await run(host, [join(folder, 'vert.spv'), join(folder, 'frag.spv'), String((own.frag.match(/^(layout\([^)]*\) )?out /gm) ?? [1]).length), '0', ...[...bound].map(([b, k]) => `${b}:${k}`)], { env: { ...process.env, VK_ICD_FILENAMES: icd, VK_DRIVER_FILES: icd, RADV_FORCE_FAMILY: card }, maxBuffer: 1 << 24 });
  const said = JSON.parse(stdout);
  return { instructions: said.Instructions, reads: (own.frag.match(/\btext?ure\w*\(|texelFetch\(/g) ?? []).length, cycles: said.Latency, busy: said['Inverse Throughput'], registers: said.VGPRs, spills: said['Spilled VGPRs'] };
}

export function hosted() {
  mkdirSync(build, { recursive: true });
  if (!existsSync(host) || statSync(host).mtimeMs < statSync(source).mtimeMs) execFileSync('cc', ['-O1', '-o', host, source, '-lvulkan']);
}

export async function programsOf(folder) {
  const load = (f) => import(pathToFileURL(join(folder, f)).href), shaders = await load('shaders.js'), gorge = await load('gorge.js'), peak = await load('peak.js'), all = {};
  for (const n of ['town', 'room', 'ground', 'grass', 'person', 'halo', 'sky', 'water', 'smoke']) if (shaders[n]?.frag) all[n] = shaders[n];
  if (gorge.rockShader) all["the peak's rock"] = gorge.rockShader(false, true), all["the gorge's rock"] = gorge.rockShader(false, false);
  if (peak.net) Object.assign(all, { nets: peak.net, runnels: peak.strip });
  return all;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  hosted();
  const folders = [join(here, 'page'), ...process.argv.slice(2).map((f) => resolve(f))], told = await Promise.all(folders.map(async (f) => Object.fromEntries(await Promise.all(Object.entries(await programsOf(f)).map(async ([n, s]) => [n, await costOf(`${n} ${folders.indexOf(f)}`, s)])))));
  console.log(`| a pixel of | ${folders.map((_, i) => `${i ? 'there: ' : ''}instructions | reads | cycles | busy`).join(' | ')} |\n|${'---|'.repeat(1 + 4 * folders.length)}`);
  for (const n of Object.keys(told[0])) console.log(`| ${n} | ${told.map((t) => (t[n] ? [t[n].instructions, t[n].reads, t[n].cycles, t[n].busy].join(' | ') : '- | - | - | -')).join(' | ')} |`);
}
