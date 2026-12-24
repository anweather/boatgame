// The game's own sea shader in WebGL2, turned from what Unity's compiler sister (dxc) made of it, drawn over the sky it was drawn over in the sea bench, from the very same numbers, textures and mesh; and how long that takes, whole, and with next to no picture (its corners alone).
const said = document.getElementById('said'), gl = document.getElementById('view').getContext('webgl2', { antialias: false, preserveDrawingBuffer: true });
const Whole = `#version 300 es
out vec2 passed_0;
void main() { vec2 c = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)); gl_Position = vec4(c * 2.0 - 1.0, 0.5, 1.0); passed_0 = c; }`;
const Behind = `#version 300 es
precision highp float;
uniform highp sampler2D behind; in vec2 passed_0; layout(location = 0) out vec4 seen;
void main() { seen = vec4(texture(behind, passed_0).rgb, 1.0); }`;
const Shown = `#version 300 es
precision highp float;
uniform highp sampler2D toned; in vec2 passed_0; layout(location = 0) out vec4 seen;
void main() { vec3 c = clamp(texture(toned, vec2(passed_0.x, 1.0 - passed_0.y)).rgb, 0.0, 1.0); seen = vec4(mix(c * 12.92, 1.055 * pow(c, vec3(1.0 / 2.4)) - 0.055, step(0.0031308, c)), 1.0); }`;

function program(vert, frag) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(p));
  return p;
}

const bytes = async (file) => (await fetch(`sea/${file}`)).arrayBuffer();

async function texture(t) {
  const data = await bytes(t.file), at = gl.createTexture(), n = t.w * t.h;
  gl.bindTexture(gl.TEXTURE_2D, at);
  if (t.half) gl.texImage2D(gl.TEXTURE_2D, 0, gl.RG16F, t.w, t.h, 0, gl.RG, gl.HALF_FLOAT, new Uint16Array(data, 0, n * 2));
  else gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16F, t.w, t.h, 0, gl.RGBA, gl.FLOAT, new Float32Array(data, 0, n * 4));
  if (t.mips) gl.generateMipmap(gl.TEXTURE_2D);
  const wrap = t.slanted ? gl.REPEAT : gl.CLAMP_TO_EDGE, slant = gl.getExtension('EXT_texture_filter_anisotropic');
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, t.mips ? gl.LINEAR_MIPMAP_LINEAR : gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, wrap], [gl.TEXTURE_WRAP_T, wrap]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  if (t.slanted && slant && !new URLSearchParams(location.search).has('unslanted')) gl.texParameterf(gl.TEXTURE_2D, slant.TEXTURE_MAX_ANISOTROPY_EXT, 8);
  return at;
}

function target(w, h, deep) {
  const into = gl.createFramebuffer(), at = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, at);
  gl.texStorage2D(gl.TEXTURE_2D, 1, gl.RGBA16F, w, h);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.LINEAR);
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, at, 0);
  if (deep) {
    const d = gl.createRenderbuffer();
    gl.bindRenderbuffer(gl.RENDERBUFFER, d);
    gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT32F, w, h);
    gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, d);
  }
  return { into, at };
}

function numbers(p, block, data, spot) {
  const b = gl.createBuffer();
  gl.bindBuffer(gl.UNIFORM_BUFFER, b);
  const size = Math.max(data.byteLength, gl.getActiveUniformBlockParameter(p, gl.getUniformBlockIndex(p, block), gl.UNIFORM_BLOCK_DATA_SIZE)), whole = new Uint8Array(size);
  whole.set(new Uint8Array(data));
  gl.bufferData(gl.UNIFORM_BUFFER, whole, gl.STATIC_DRAW);
  gl.uniformBlockBinding(p, gl.getUniformBlockIndex(p, block), spot);
  gl.bindBufferBase(gl.UNIFORM_BUFFER, spot, b);
}

async function start() {
  gl.getExtension('EXT_color_buffer_float');
  gl.getExtension('OES_texture_float_linear');
  const s = await (await fetch('sea/sea.json')).json(), { w, h } = s, t0 = performance.now();
  Object.assign(gl.canvas, { width: w, height: h });
  const sea = program(s.vert, s.frag), compiled = performance.now() - t0, tone = program(Whole, s.tone), behind = program(Whole, Behind), shown = program(Whole, Shown), lit = target(w, h, true), toned = target(w, h, false), textures = {};
  for (const [name, t] of Object.entries(s.textures)) textures[name] = await texture(t);
  numbers(sea, 'Numbers', await bytes('numbers.bin'), 0);
  numbers(tone, 'ToneNumbers', await bytes('tone.bin'), 1);
  const mesh = gl.createVertexArray(), none = gl.createVertexArray(), triangles = await bytes('sea-triangles.bin');
  gl.bindVertexArray(mesh);
  gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ARRAY_BUFFER, await bytes('sea-vertices.bin'), gl.STATIC_DRAW);
  gl.enableVertexAttribArray(0);
  gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 32, 0);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, triangles, gl.STATIC_DRAW);
  gl.useProgram(sea);
  let unit = 0;
  for (let i = 0; i < gl.getProgramParameter(sea, gl.ACTIVE_UNIFORMS); i++) {
    const u = gl.getActiveUniform(sea, i);
    if (u.type !== gl.SAMPLER_2D) continue;
    const name = u.name.replace(/^SPIRV_Cross_Combined/, '').replace(/sampler_\w+$/, '');
    gl.activeTexture(gl.TEXTURE0 + ++unit);
    gl.bindTexture(gl.TEXTURE_2D, textures[name]);
    gl.uniform1i(gl.getUniformLocation(sea, u.name), unit);
  }
  const flat = (p, into, at, wide = w, high = h) => {
    gl.bindFramebuffer(gl.FRAMEBUFFER, into);
    gl.viewport(0, 0, wide, high);
    gl.bindVertexArray(none);
    gl.useProgram(p);
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, at);
    gl.disable(gl.DEPTH_TEST);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
  };
  const seaDrawn = (wide = w, high = h) => {
    gl.bindFramebuffer(gl.FRAMEBUFFER, lit.into);
    gl.viewport(0, 0, wide, high);
    gl.bindVertexArray(mesh);
    gl.useProgram(sea);
    gl.enable(gl.DEPTH_TEST);
    gl.depthFunc(gl.GEQUAL);
    gl.clearDepth(0);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.drawElements(gl.TRIANGLES, triangles.byteLength / 4, gl.UNSIGNED_INT, 0);
  };
  flat(behind, lit.into, textures._CameraOpaqueTexture);
  seaDrawn();
  flat(tone, toned.into, lit.at);
  flat(shown, null, toned.at);
  const one = new Float32Array(4), waits = () => (gl.bindFramebuffer(gl.FRAMEBUFFER, lit.into), gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.FLOAT, one)), timed = (draw) => {
    waits();
    const t = performance.now();
    draw();
    waits();
    return performance.now() - t;
  };
  window.sea = { size: [w, h], compiled, whole: timed(() => seaDrawn()), corners: timed(() => seaDrawn(1, 1)), units: gl.getParameter(gl.MAX_TEXTURE_IMAGE_UNITS), used: unit, triangles: triangles.byteLength / 12, trouble: gl.getError(), cut: s.cut, card: gl.getParameter(gl.getExtension('WEBGL_debug_renderer_info')?.UNMASKED_RENDERER_WEBGL ?? gl.RENDERER) };
  said.textContent = `The game’s own sea shader: ${window.sea.whole.toFixed(0)} ms a frame here, ${window.sea.corners.toFixed(0)} of them for its ${window.sea.triangles.toLocaleString('en')} triangles’ corners.`;
}

start().catch((e) => {
  said.textContent = e.message;
  window.sea = { trouble: e.message };
});
