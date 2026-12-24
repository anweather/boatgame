// Every shader of every place of the made page draws by the way Windows draws (Direct3D 11 and Microsoft's compiler, windows.mjs), and that way does say no: home's gravel as it once was killed the browser's graphics on a real card (brief 392), and no other renderer here minds it. Not run where that compiler cannot be had, or the page is not made. ONLY=key,key for some places, PAGE=folder for a page made elsewhere.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { asked, shadersOf, Sound, windows } from './windows.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = resolve(process.env.PAGE ?? join(here, 'out')), only = (process.env.ONLY || undefined)?.split(','), there = windows();
const keys = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.map((p) => p.key).filter((k) => !only || only.includes(k)), notRun = there.missing ? `not run: ${there.missing}` : false;
const left = (inside) => `#version 300 es
precision highp float;
in float edge;
out vec4 colour;
vec3 toned(vec3 c) {
  c = dot(c, c) < 1e9 ? max(c, 0.0) : vec3(0.5);
  return c;
}
vec4 gravel(float e) {
  if (e < 0.0) discard;
  return vec4(e);
}
void main() {
  ${inside}
}
`, vert = '#version 300 es\nout float edge;\nvoid main() {\n  edge = float(gl_VertexID);\n  gl_Position = vec4(0.0);\n}\n';

test('what leaves a pixel out stands in a line of its own before its colour is toned', { skip: notRun }, async () => {
  const folder = mkdtempSync(join(tmpdir(), 'walk-gravel-')), texts = { sound: Sound, handed: { vert, frag: left('colour = vec4(toned(gravel(edge).rgb), 1.0);') }, alone: { vert, frag: left('vec4 c = gravel(edge);\n  colour = vec4(toned(c.rgb), 1.0);') } };
  for (const [n, t] of Object.entries(texts)) for (const kind of ['vert', 'frag']) writeFileSync(join(folder, `${n}.${kind}`), t[kind]);
  const answers = await asked(there, Object.keys(texts), folder, { remembers: false });
  rmSync(folder, { recursive: true });
  assert.deepEqual([...answers].filter(([, a]) => a.drawn).map(([n]) => n).sort(), ['alone', 'sound']);
  assert.match(answers.get('handed').said, /Error compiling dynamic pixel executable/);
});

test('every shader of every place draws on Windows', { skip: notRun || (existsSync(join(out, 'index.html')) ? false : 'not run: the page is not made') }, async () => {
  const folder = mkdtempSync(join(tmpdir(), 'walk-texts-')), { programs, wrong } = await shadersOf(out, keys, folder), answers = await asked(there, programs.map((p) => p.id), folder);
  assert.deepEqual(wrong, []);
  assert.ok(programs.length >= 20, `only ${programs.length} programs were made`);
  assert.ok(programs.some((p) => !p.screens.has('phone')), 'nothing was made for a computer alone: it was not asked as one');
  assert.ok(programs.some((p) => p.screens.has('phone')), 'nothing was made for a phone');
  assert.deepEqual(programs.filter((p) => !answers.get(p.id).drawn).map((p) => `${[...p.places].join(', ')}: ${p.id} in ${folder}: ${answers.get(p.id).said}`), []);
  rmSync(folder, { recursive: true });
});
