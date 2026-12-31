// The crowd's own shader asked where every corner of a crowd comes to (#607): CrowdPerson.hlsl as it stands, compiled by the sky bench's compiler (tools/sky-bench/README.md) and run on a graphics card's rules in a browser, fed with the very bytes the game hands over for a place (`people-handed` of core/Islands), and held against the C# that the tests hold (CrowdRead). Usage: node tools/people-draws/shader.mjs <folder that people-handed filled>; ends "the shader and the tests agree".
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { createRequire } from 'node:module';

const here = dirname(fileURLToPath(import.meta.url)), shaders = join(here, '../../unity/Assets/Boat/Scripts/City/Game/Shaders');
const wide = 512, near = 1e-3;

function tools() {
  const sdk = process.env.SKY_BENCH_DXC ? dirname(process.env.SKY_BENCH_DXC) : join('/opt/vksdk', readdirSync('/opt/vksdk').sort().at(-1), 'x86_64/bin');
  return { dxc: join(sdk, 'dxc'), cross: join(sdk, 'spirv-cross') };
}

function turned(words, work) {
  const { dxc, cross } = tools(), spv = join(work, `${words}.spv`);
  execFileSync(dxc, ['-HV', '2018', '-spirv', '-fvk-use-gl-layout', '-T', 'ps_6_0', '-E', 'Asked', '-D', `${words}=1`, '-I', shaders, join(here, 'corner.hlsl'), '-Fo', spv], { stdio: ['ignore', 'pipe', 'pipe'] });
  return execFileSync(cross, [spv, '--version', '300', '--es', '--no-420pack-extension'], { encoding: 'utf8' }).replace(/SPIRV_Cross_Combined(_\w+?)SPIRV_Cross_DummySampler/g, '$1').replace(/precision mediump/g, 'precision highp');
}

const page = ({ source, corners, faces, rows, book, high, count, crowdRows, size, wind, wide }) => {
  const bytes = (text, Kind) => new Kind(Uint8Array.from(atob(text), (c) => c.charCodeAt(0)).buffer);
  const gl = document.createElement('canvas').getContext('webgl2');
  if (!gl.getExtension('EXT_color_buffer_float')) throw new Error('no float pictures here');
  const made = (kind, text) => {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    return s;
  };
  const p = gl.createProgram();
  gl.attachShader(p, made(gl.VERTEX_SHADER, '#version 300 es\nvoid main() { gl_Position = vec4(vec2(gl_VertexID & 1, gl_VertexID >> 1) * 4.0 - 1.0, 0.0, 1.0); }'));
  gl.attachShader(p, made(gl.FRAGMENT_SHADER, source));
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(p));
  gl.useProgram(p);
  let unit = 0;
  const bind = (name, kind, fill) => {
    gl.activeTexture(gl.TEXTURE0 + unit);
    gl.bindTexture(kind, gl.createTexture());
    fill();
    for (const side of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(kind, side, gl.NEAREST);
    gl.uniform1i(gl.getUniformLocation(p, name), unit++);
  };
  const flat = (name, w, h, data) => bind(name, gl.TEXTURE_2D, () => gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA32F, w, h, 0, gl.RGBA, gl.FLOAT, data));
  const tall = Math.ceil(count / wide), padded = new Float32Array(wide * 4 * tall * 4);
  padded.set(bytes(corners, Float32Array));
  flat('_Corners', wide * 4, tall, padded);
  if (faces) {
    const from = bytes(faces, Float32Array), to = new Float32Array(padded.length);
    for (let v = 0; v < count; v++) to.set(from.subarray(v * 12, v * 12 + 12), v * 16);
    flat('_Faces', wide * 4, tall, to);
  }
  flat('_CrowdRows', 7, crowdRows, bytes(rows, Float32Array));
  for (const name of ['_CrowdBones', '_CrowdDrape'])
    if (gl.getUniformLocation(p, name)) bind(name, gl.TEXTURE_2D_ARRAY, () => gl.texImage3D(gl.TEXTURE_2D_ARRAY, 0, gl.RGBA16F, size[0], size[1], size[2], 0, gl.RGBA, gl.HALF_FLOAT, bytes(book, Uint16Array)));
  gl.bindTexture(gl.TEXTURE_2D, null);
  const block = gl.getUniformBlockIndex(p, 'type_Globals'), buffer = gl.createBuffer(), kept = new DataView(new ArrayBuffer(gl.getActiveUniformBlockParameter(p, block, gl.UNIFORM_BLOCK_DATA_SIZE)));
  const names = Array.from(gl.getActiveUniformBlockParameter(p, block, gl.UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES)), at = (name) => names.map((i) => [gl.getActiveUniform(p, i).name, gl.getActiveUniforms(p, [i], gl.UNIFORM_OFFSET)[0]]).find(([n]) => n.endsWith(name))?.[1];
  if (at('_CrowdWind') !== undefined) wind.forEach((v, i) => kept.setFloat32(at('_CrowdWind') + i * 4, v, true));
  const target = gl.createTexture();
  gl.activeTexture(gl.TEXTURE0 + unit);
  gl.bindTexture(gl.TEXTURE_2D, target);
  gl.texStorage2D(gl.TEXTURE_2D, 1, gl.RGBA32F, wide, tall);
  gl.bindFramebuffer(gl.FRAMEBUFFER, gl.createFramebuffer());
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, target, 0);
  gl.viewport(0, 0, wide, tall);
  return [0, 1].map((ways) => {
    kept.setInt32(at('_Ways'), ways, true);
    gl.bindBuffer(gl.UNIFORM_BUFFER, buffer);
    gl.bufferData(gl.UNIFORM_BUFFER, kept.buffer, gl.DYNAMIC_DRAW);
    gl.bindBufferBase(gl.UNIFORM_BUFFER, 0, buffer);
    gl.uniformBlockBinding(p, block, 0);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    const out = new Float32Array(wide * tall * 4);
    gl.readPixels(0, 0, wide, tall, gl.RGBA, gl.FLOAT, out);
    if (gl.getError()) throw new Error('the card refused');
    return Array.from(out);
  });
};

const folder = process.argv[2], lines = readFileSync(join(folder, 'list.txt'), 'utf8').trim().split('\n').map((l) => l.split(' ')), work = mkdtempSync(join(tmpdir(), 'crowd-'));
const wind = lines.pop().slice(1).map(Number), { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
let wrong = 0;
for (const [name, words, count, crowdRows, ...size] of lines) {
  const kept = (end) => readFileSync(join(folder, `${name}.${end}`)).toString('base64'), tab = await browser.newPage();
  const [at, way] = await tab.evaluate(page, { source: turned(words, work), corners: kept('corners'), faces: words === 'CROWD_FACE' ? kept('faces') : null, rows: kept('rows'), book: kept('book'), count: Number(count), crowdRows: Number(crowdRows), size: size.map(Number), wind, wide });
  await tab.close();
  const file = readFileSync(join(folder, `${name}.want`)), want = new Float32Array(file.buffer.slice(file.byteOffset, file.byteOffset + file.length));
  let far = 0, turn = 0, many = 0;
  for (let i = 0; i < want.length; i += 8, many++) {
    const v = want[i], off = (a, from, k) => Math.hypot(a[v * 4] - want[i + from], a[v * 4 + 1] - want[i + from + 1], a[v * 4 + 2] - want[i + from + 2]);
    far = Math.max(far, off(at, 1));
    turn = Math.max(turn, off(way, 4));
  }
  const good = many > 0 && far < near && turn < 0.05;
  if (!good) wrong++;
  console.log(`${name}: ${many} corners, at most ${(far * 1000).toFixed(3)} mm apart, their ways ${turn.toFixed(4)}${good ? '' : ' WRONG'}`);
}
await browser.close();
console.log(wrong ? `${wrong} crowds stand otherwise in the shader` : 'the shader and the tests agree');
process.exitCode = wrong ? 1 : 0;
