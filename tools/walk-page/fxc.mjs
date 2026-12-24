// How long a page's shaders take a browser on Windows to make ready, told on Linux: each is said in Direct3D's language by the browser's own translator (ANGLE, angle.cpp) and read by Microsoft's own compiler under Wine (fxc.cpp). The user's PC took 0.71 of this bench's seconds (203 for 285, 2026-12-24); the same shader twice differs by a fifth. Usage: node tools/walk-page/fxc.mjs [shader.glsl ...] (all of page/clouds unsaid). It needs apt-get install wine64 mingw-w64 ninja-build libabsl-dev libxxhash-dev, FXC_DLL (d3dcompiler_47.dll for 64 bits: dll/ of github.com/mozilla/fxc2) and ANGLE_SRC (a checkout of github.com/google/angle: src/compiler, src/common, include); the translator is built once, in a minute, into ~/.angle-says
import { execFile, execFileSync, spawn } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { homedir, tmpdir } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), clouds = join(here, 'page/clouds'), Abreast = 3, OnThePC = 0.71;
const Lists = ['angle_translator_sources', 'angle_translator_glsl_base_sources', 'angle_translator_glsl_and_vulkan_base_sources', 'angle_translator_hlsl_sources', 'angle_translator_essl_symbol_table_sources', 'angle_preprocessor_sources'];
const Common = ['base/anglebase/sha1.cc', ...['angleutils', 'debug', 'mathutil', 'string_utils', 'tls', 'utilities', 'angle_version_info', 'WorkerThread', 'Float16ToFloat32', 'uniform_type_info_autogen', 'PoolAlloc', 'PackedEnums', 'PackedGLEnums_autogen', 'PackedEGLEnums_autogen', 'PackedCLEnums_autogen', 'platform_helpers', 'system_utils', 'system_utils_posix', 'system_utils_linux', 'aligned_memory', 'backtrace_utils_noop', 'event_tracer', 'entry_points_enum_autogen', 'RingBufferAllocator', 'CompiledShaderState', 'SimpleMutex', 'matrix_utils', 'MemoryBuffer'].map((n) => `${n}.cpp`)];
const Libraries = ['raw_hash_set', 'hash', 'city', 'low_level_hash', 'hashtablez_sampler', 'raw_logging_internal', 'base', 'strings', 'throw_delegate', 'synchronization', 'time', 'int128', 'bad_optional_access', 'bad_variant_access'].map((n) => `-labsl_${n}`);
const Defines = ['ANGLE_ENABLE_HLSL', 'ANGLE_IS_LINUX', 'ANGLE_IS_64_BIT_CPU', 'ANGLE_PLATFORM_LINUX=1', 'ANGLE_TRANSLATOR_IMPLEMENTATION', 'ANGLE_STATIC=1', 'ANGLE_USE_ABSEIL', 'XXH_INLINE_ALL', 'GL_GLES_PROTOTYPES=0', 'EGL_EGL_PROTOTYPES=0', 'NDEBUG'].map((d) => `-D${d}`);

function translator() {
  const into = join(homedir(), '.angle-says'), program = join(into, 'angle'), from = process.env.ANGLE_SRC;
  if (existsSync(program)) return program;
  if (!from || !existsSync(join(from, 'src/compiler.gni'))) throw new Error('ANGLE_SRC names no checkout of ANGLE');
  const told = readFileSync(join(from, 'src/compiler.gni'), 'utf8'), listed = Lists.flatMap((n) => [...(new RegExp(`${n} = \\[([\\s\\S]*?)\\]`).exec(told)?.[1] ?? '').matchAll(/"(\S+\.(?:cpp|cc))"/g)].map(([, f]) => f));
  const files = [...new Set([...listed, ...Common.map((f) => `src/common/${f}`)])].map((f) => join(from, f)).filter(existsSync).concat(join(here, 'angle.cpp'));
  mkdirSync(join(into, 'made/common'), { recursive: true });
  for (const f of ['angle_commit.h', 'common/angle_commit.h']) writeFileSync(join(into, 'made', f), '#define ANGLE_COMMIT_HASH "x"\n#define ANGLE_COMMIT_HASH_SIZE 12\n#define ANGLE_COMMIT_DATE "x"\n#define ANGLE_COMMIT_POSITION 0\n');
  writeFileSync(join(into, 'made/ANGLEShaderProgramVersion.h'), '#define ANGLE_PROGRAM_VERSION "x"\n#define ANGLE_PROGRAM_VERSION_HASH_SIZE 16\n');
  const seen = ['src', 'include', 'src/common/third_party/base', 'src/common/base'].map((f) => `-I${join(from, f)}`).concat(`-I${join(into, 'made')}`), made = (_, i) => join(into, `${i}.o`);
  writeFileSync(join(into, 'build.ninja'), `rule one\n  command = g++ -std=c++20 -O1 -w -fno-exceptions -fno-rtti ${[...Defines, ...seen].join(' ')} -c $in -o $out\nrule all\n  command = g++ $in -o $out ${Libraries.join(' ')} -lpthread -ldl\n${files.map((f, i) => `build ${made(f, i)}: one ${f}\n`).join('')}build ${program}: all ${files.map(made).join(' ')}\n`);
  execFileSync('ninja', ['-C', into], { stdio: ['ignore', 'ignore', 'inherit'] });
  return program;
}

export function filled(said) {
  const outs = [...said.matchAll(/^static (float\d?) (out_\w+) =/gm)], ins = [...said.matchAll(/^static\s+(float\d?) (_u?in_var_\w+) =/gm)];
  const output = `struct PS_OUTPUT\n{\n${outs.map(([, kind], i) => `${kind} o${i} : SV_TARGET${i};\n`).join('')}};\nPS_OUTPUT generateOutput()\n{\nPS_OUTPUT o;\n${outs.map(([, , name], i) => `o.o${i} = ${name};\n`).join('')}return o;\n}\n`;
  return said.replace('@@ PIXEL OUTPUT @@', output).replace('@@ PIXEL MAIN PARAMETERS @@', ['float4 dx_Position : SV_Position', ...ins.map(([, kind], i) => `${kind} v${i} : TEXCOORD${i}`)].join(', '))
    .replace('@@ MAIN PROLOGUE @@', [...ins.map(([, , name], i) => `${name} = v${i};`), ...(said.includes('gl_FragCoord') ? ['gl_FragCoord = dx_Position;'] : [])].join('\n'));
}

const wine = (prefix) => ({ HOME: homedir(), PATH: process.env.PATH, WINEPREFIX: prefix, WINEDEBUG: '-all' });

function built(work) {
  const dll = process.env.FXC_DLL, prefix = join(homedir(), '.wine-fxc');
  if (!dll || !existsSync(dll)) throw new Error('FXC_DLL names no d3dcompiler_47.dll');
  copyFileSync(dll, join(work, 'd3dcompiler_47_ms.dll'));
  execFileSync('x86_64-w64-mingw32-g++', ['-O1', '-static', join(here, 'fxc.cpp'), '-o', join(work, 'fxc.exe')]);
  mkdirSync(prefix, { recursive: true });
  execFileSync('wine', ['wineboot', '-i'], { env: wine(prefix), stdio: 'ignore' });
  return prefix;
}

const read = (work, prefix, file, strict) => new Promise((done) => {
  const child = spawn('wine', ['fxc.exe', file, ...(strict ? ['strict'] : [])], { cwd: work, env: wine(prefix), stdio: ['ignore', 'pipe', 'ignore'] });
  let said = '';
  child.stdout.on('data', (d) => (said += d));
  child.on('exit', (code) => done({ seconds: Number(said.split(' ')[0]), bytes: Number(said.split(/\s/)[1]), wrong: code ? said : null }));
});

export async function timed(shaders) {
  const says = translator(), work = mkdtempSync(join(tmpdir(), 'fxc-')), left = [...shaders], told = [];
  try {
    const prefix = built(work);
    await Promise.all(Array.from({ length: Abreast }, async (_, k) => {
      for (let shader = left.shift(); shader; shader = left.shift()) {
        const { stdout } = await promisify(execFile)(says, [shader], { maxBuffer: 1 << 28 }), strict = stdout.includes('ANGLE_REQUIRES_IEEE_STRICT_COMPILING');
        writeFileSync(join(work, `${k}.hlsl`), filled(stdout));
        told.push({ name: basename(shader, '.glsl'), strict, ...(await read(work, prefix, `${k}.hlsl`, strict)) });
      }
    }));
  } finally {
    rmSync(work, { recursive: true });
  }
  return told.sort((a, b) => b.seconds - a.seconds);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const asked = process.argv.slice(2);
  for (const { name, seconds, bytes, strict, wrong } of await timed(asked.length ? asked : readdirSync(clouds).filter((f) => f.endsWith('.glsl')).map((f) => join(clouds, f)))) console.log(wrong ? `${name}: ${wrong.slice(0, 600)}` : `${name}: ${seconds.toFixed(1)} s here, about ${(seconds * OnThePC).toFixed(1)} s on the user's PC, ${bytes} bytes${strict ? ', and it asks isnan, which makes the compiler strict and slow' : ''}`);
}
