// With no mountain in the clouds nothing is paid (brief 346): node tools/peak-bench/off.mjs <the root of a checkout from before> compiles every pass of the sky's and the clouds' shaders both ways, in each mix a player's build draws and without SKY_MOUNTAIN, and says whether the machine code is the same byte for byte.
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { availableParallelism } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { asUnityReads, tools } from '../sky-bench/bench.mjs';
import { passProgram } from '../sky-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), where = 'unity/Assets/Boat/Scripts/Sky/Shaders', build = join(here, 'build');
const looks = ['', 'SKY_ALL', 'SKY_MIXED'];

export function mixes(program) {
  return [...program.matchAll(/#pragma multi_compile(?:_fragment)? (.+)/g)].map((m) => m[1].trim().split(/\s+/).map((k) => (k === '_' ? '' : k)))
    .filter((words) => !words.includes('SKY_MOUNTAIN')).map((words) => (words.includes('SKY_MIXED') ? words.filter((w) => looks.includes(w)) : words))
    .reduce((all, words) => all.flatMap((mix) => words.map((w) => [...mix, w].filter(Boolean))), [[]]);
}

export function jobsOf(file, text) {
  return [...text.matchAll(/HLSLPROGRAM([\s\S]*?)ENDHLSL/g)].flatMap((m, index) => mixes(m[1]).map((mix) => ({ file, index, mix })));
}

async function main(before) {
  const t = tools(), roots = [before, join(here, '../..')].map((r) => resolve(r)), work = (mkdirSync(build, { recursive: true }), mkdtempSync(join(build, 'off-')));
  const compiled = (root, side, { file, index, mix }) => new Promise((done, failed) => {
    const p = passProgram(readFileSync(join(root, where, file), 'utf8'), index), name = join(work, `${side}-${file}-${index}-${mix.join('_')}`);
    writeFileSync(`${name}.hlsl`, p.text);
    const child = spawn(t.dxc, [...asUnityReads, '-spirv', '-T', 'ps_6_0', '-E', p.fragment, ...mix.flatMap((k) => ['-D', `${k}=1`]), '-I', join(here, '../sky-bench/include'), '-I', join(root, where), `${name}.hlsl`, '-Fo', `${name}.spv`], { env: t.env });
    let said = '';
    child.stderr.on('data', (d) => (said += d));
    child.on('exit', (code) => (code ? failed(new Error(`${file} pass ${index} ${mix}: ${said.slice(0, 500)}`)) : done(readFileSync(`${name}.spv`))));
  });
  try {
    const jobs = ['Sky.shader', 'CloudPass.shader', 'PeakCap.shader', 'SkyTable.shader'].flatMap((file) => jobsOf(file, readFileSync(join(roots[1], where, file), 'utf8'))), told = [];
    const left = [...jobs];
    await Promise.all(Array.from({ length: Math.max(1, availableParallelism() >> 1) }, async () => {
      for (let job = left.shift(); job; job = left.shift()) {
        const [was, is] = await Promise.all(roots.map((root, side) => compiled(root, side, job)));
        if (!was.equals(is)) told.push(`${job.file} pass ${job.index} ${job.mix.join(' ')}: ${was.length} bytes before, ${is.length} now`);
      }
    }));
    console.log(told.length ? told.join('\n') : `off is the same: ${jobs.length} programs, byte for byte`);
    return told.length ? 1 : 0;
  } finally {
    rmSync(work, { recursive: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) process.exit(await main(process.argv[2]));
