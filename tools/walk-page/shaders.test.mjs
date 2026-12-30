// Every shader of the pages drawn by hand (the walking page with the gorge, the crossing, the lamp's page) is whole: each word it names and each function it calls is there (tools/lib/glsl-names.mjs, on any machine), and a browser's own compiler takes it (left out, saying so, where there is no browser), each that can stand under water in its form for that too (but the gorge's, where nobody dives). It needs no made page: the page's files are laid side by side in a folder of their own, as make.mjs lays them. And the reader of the game's shaders (hlsl.mjs) follows what they include, by name, and reads a cast as Unity does.
import assert from 'node:assert/strict';
import { cpSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { after, test } from 'node:test';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { unknown } from '../lib/glsl-names.mjs';
import { brought, glsl, uncast } from './hlsl.mjs';

const tools = join(dirname(fileURLToPath(import.meta.url)), '..'), work = mkdtempSync(join(tmpdir(), 'page-shaders-'));
after(() => rmSync(work, { recursive: true }));
writeFileSync(join(work, 'package.json'), '{ "type": "module" }');

const Pages = { walk: ['walk-page/page', 'walk-sail/page'], lamp: ['lamp-page/page'] }, Head = '#version 300 es\nprecision highp float;\nprecision highp int;\n';
const programs = [], bare = [];
for (const [page, folders] of Object.entries(Pages)) {
  const laid = join(work, page);
  for (const f of folders) cpSync(join(tools, f), laid, { recursive: true });
  if (page === 'lamp') writeFileSync(join(laid, 'rules.js'), 'export const LidLampShape$ = {};\n');
  for (const file of readdirSync(laid).filter((f) => f.endsWith('.js'))) {
    const text = readFileSync(join(laid, file), 'utf8'), ends = text.match(/gl_Position\s*=/g)?.length ?? 0;
    if (!ends) continue;
    const own = await import(pathToFileURL(join(laid, file))), found = [...Object.entries(own), ...(own.shadersOf ? [false, true].flatMap((small) => Object.entries(own.shadersOf(small)).map(([n, s]) => [`${n}, ${small ? 'a phone' : 'a computer'}`, s])) : [])].filter(([, s]) => typeof s?.vert === 'string' && typeof s.frag === 'string');
    if (found.length < ends) bare.push(`${page}/${file} ends ${ends} shaders in gl_Position and hands out ${found.length}`);
    for (const [name, s] of found) for (const half of ['vert', 'frag']) programs.push({ name: `${page}/${file} ${name} ${half}`, page: `${page}/${file} ${name}`, half, text: s[half].startsWith('#version') ? s[half] : Head + s[half] });
  }
}

const turned = join(work, 'walk/clouds'), { turnedWith } = await import(pathToFileURL(join(work, 'walk/cloudlayer.js')));
for (const f of readdirSync(turned).filter((f) => f.endsWith('.glsl'))) for (const [half, text] of Object.entries(turnedWith(readFileSync(join(turned, f), 'utf8')))) programs.push({ name: `walk/clouds/${f} ${half}`, page: `walk/clouds/${f}`, half, text, turned: true });

const { beneath } = await import(pathToFileURL(join(work, 'walk/under.js'))), dry = new Map();
for (const p of programs.filter((p) => p.page.startsWith('walk/') && !p.page.startsWith('walk/gorge.js') && p.text.startsWith(Head))) dry.set(p.page, { ...dry.get(p.page), [p.half]: p.text.slice(Head.length) });
for (const [page, s] of dry) for (const [half, text] of Object.entries((s.frag.includes('hazedInAir') ? null : beneath(s)) ?? {})) programs.push({ name: `${page} under water ${half}`, page: `${page} under water`, half, text: Head + text });

test('every shader of a page is handed out to be looked at', () => {
  assert.deepEqual(bare, []);
  assert.ok(programs.length > 80, `${programs.length}`);
});

test('every word a shader written here names and every function it calls is there', () => {
  assert.deepEqual(programs.filter((p) => !p.turned).flatMap((p) => unknown(p.text).map((w) => `${p.name}: ${w}`)), []);
});

async function browser() {
  try {
    return await createRequire(import.meta.url)('playwright').chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  } catch {
    return null;
  }
}

test('a browser compiles and links every one', async (t) => {
  const opened = await browser();
  if (!opened) return void t.skip('skipped: no browser on this machine (npx playwright install chromium)');
  try {
    const page = await opened.newPage(), pairs = [...new Set(programs.map((p) => p.page))].map((name) => ({ name, ...Object.fromEntries(programs.filter((p) => p.page === name).map((p) => [p.half, p.text])) }));
    const said = await page.evaluate((pairs) => {
      const gl = document.createElement('canvas').getContext('webgl2');
      if (!gl) return null;
      return pairs.flatMap(({ name, vert, frag }) => {
        const p = gl.createProgram(), both = [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]].map(([kind, text]) => {
          const s = gl.createShader(kind);
          gl.shaderSource(s, text);
          gl.compileShader(s);
          gl.attachShader(p, s);
          return s;
        });
        gl.linkProgram(p);
        return gl.getProgramParameter(p, gl.LINK_STATUS) ? [] : [`${name}: ${both.map((s) => gl.getShaderInfoLog(s)).join('')}${gl.getProgramInfoLog(p)}`];
      });
    }, pairs);
    if (!said) return void t.skip('skipped: this browser has no WebGL2');
    assert.deepEqual(said, []);
  } finally {
    await opened.close();
  }
});

test('a missing function, one called with too few, a missing kind and a missing word are each told', () => {
  const whole = 'float halved(float a) { return a * 0.5; }\nout vec4 seen;\nvoid main() { seen = vec4(halved(1.0)); }';
  assert.deepEqual(unknown(whole), []);
  assert.deepEqual(unknown(whole.replace('halved(1.0)', 'MiddleCut(1.0, 2.0)')), ['nobody has made MiddleCut(), called with 2']);
  assert.deepEqual(unknown(whole.replace('halved(1.0)', 'halved(1.0, 2.0)')), ['halved() is called with 2 and takes 1']);
  assert.deepEqual(unknown(whole.replace('void main() {', 'void main() { RockMiddle middle;')), ['nobody has made the kind RockMiddle', 'nobody has made middle']);
  assert.deepEqual(unknown(whole.replace('halved(1.0)', '_GorgeOld.x')), ['nobody has made _GorgeOld']);
});

const files = { 'a.hlsl': '#ifdef DEEP\n#include "deep.hlsl"\n#elif defined(WIDE) && !defined(DEEP)\n#include "wide.hlsl"\n#else\nfloat plain;\n#endif\n#include "Look/Handed.hlsl"\n', 'wide.hlsl': '#include "a.hlsl"\n#ifndef LATER\nfloat wide;\n#endif\n', 'b.hlsl': '// #include "never.hlsl"\n#include "gone.hlsl"\n' }, reads = (name) => {
  if (!(name in files)) throw new Error('no such file');
  return files[name];
};

test('a function under another name is asked for as the one it stands for', () => {
  const named = (call) => `#define atan2 atan\nout vec4 seen;\nvoid main() { seen = vec4(${call}); }`;
  assert.deepEqual(unknown(named('atan2(1.0, 2.0)')), []);
  assert.deepEqual(unknown(named('atan2(1.0, 2.0, 3.0)')), ['atan() is called with 3 and takes 1 or 2']);
});

test('what a shader includes is brought by name, where its words ask for it, once', () => {
  const text = brought('a.hlsl', { has: ['WIDE'], hasNot: ['DEEP'], handed: ['Handed.hlsl'], reads });
  assert.equal(text.match(/float wide;/g).length, 1);
  assert.ok(text.includes('#ifndef LATER') && !text.includes('include'));
  assert.ok(brought('a.hlsl', { hasNot: ['WIDE', 'DEEP'], handed: ['Handed.hlsl'], reads }).includes('float plain;'));
});

test('a file that cannot be read stops it, by name', () => {
  assert.throws(() => brought('a.hlsl', { has: ['DEEP'], handed: ['Handed.hlsl'], reads }), /a\.hlsl includes deep\.hlsl/);
  assert.throws(() => brought('b.hlsl', { reads }), /b\.hlsl includes gone\.hlsl/);
});

test('a cast is read as Unity reads it, before a call, a word, a sum in brackets and an empty struct', () => {
  assert.equal(glsl('c = AiredBy((half3)PeakClouded(c, i.world), far);'), 'c = AiredBy(vec3(PeakClouded(c, i.world)), far);');
  assert.equal(uncast('a = (vec3)b.xyz * 2.0 + (int)floor(v)[1] - (float)(p + q);'), 'a = vec3(b.xyz) * 2.0 + int(floor(v)[1]) - float((p + q));');
  assert.equal(uncast('struct M { vec3 bump; float a, b; }; M m = (M)0;').split('= ')[1], 'M(vec3(0.0), float(0), float(0));');
  assert.equal(uncast('float f(float) { return sin(float(x)); }'), 'float f(float) { return sin(float(x)); }');
});
