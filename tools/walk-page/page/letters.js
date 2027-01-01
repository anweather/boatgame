// The drawing of words in the air (words.js has the sums): each people's own letters (letters-<people>.json, open fonts), a line written word by word into one sheet with its glow, as deep as its words need (and in smaller letters when it is a long one in an upright picture, so that it finds room), and laid over the finished picture, so that nothing in the world can stand before it. The glow is worked out against what is really behind it: that piece of the picture is copied first, and only as much of its light is taken away as the letters need. Nothing is drawn, copied or asked while nobody speaks to whoever looks.
import { again, linked, program, told } from './gl.js';
import { WordsLaid$ } from './rules.js';
import { Faces, darkest, faceIn, faceOf, lightOf, placed, soft, viewOf } from './words.js';

const Colours = { cap: '#e4ffe9', bone: '#fbf3df', chalk: '#ffffff', cone: '#ffecd2', fjord: '#ffefdf', giant: '#e6f4ff', hollow: '#ffe9c4', home: '#fff6e0', hulks: '#fff0d6', peak: '#f2f7ff', rookery: '#ffffff', salt: '#fff0f2', stilt: '#fff3cf' };
const Said = 0.955, Pad = 0.85, Fades = 0.45, Comes = 0.16, Larger = 0.09, Far = 8, LongFrom = 90, LongSize = 0.72;
const rgb = (hex) => [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16) / 255);

export function rowsOf(boxes, wide) {
  let x = 0, row = 0;
  return boxes.map((box) => {
    if (x && x + box > wide) [x, row] = [0, row + 1];
    const at = [x, row];
    x += box;
    return at;
  });
}

export const Laid = {
  vert: `layout(location=0) in vec4 at; layout(location=1) in vec2 how; uniform vec2 wide; out vec2 uv; out vec2 is;
void main() { uv = at.zw; is = how; gl_Position = vec4(at.x / wide.x, at.y / wide.y, 0.0, 1.0); }`,
  frag: `in vec2 uv; in vec2 is; uniform sampler2D letters, behind; uniform vec4 from; uniform vec3 colour; uniform float glows, most; out vec4 seen_;
float light(vec3 c) { return dot(pow(c, vec3(2.2)), vec3(0.2126, 0.7152, 0.0722)); }
void main() {
  vec4 s = texture(letters, uv);
  if (glows < 0.5) {
    seen_ = vec4(mix(colour * ${Said}, vec3(1.0), is.y), 1.0) * s.r * is.x;
    return;
  }
  vec2 p = (gl_FragCoord.xy - from.xy) / from.zw;
  float b = max(light(textureLod(behind, p, 0.0).rgb), max(light(textureLod(behind, p, 2.0).rgb), light(textureLod(behind, p, 4.0).rgb)));
  float need = b <= most ? 0.0 : 1.0 - pow(most / b, 1.0 / 2.2);
  float much = max(need, 0.12) * pow(smoothstep(0.0, 1.0, s.g), mix(2.0, 0.75, need));
  seen_ = vec4(vec3(0.03, 0.025, 0.045) * much * 0.6, much) * is.x;
}`,
};

export class Letters {
  constructor() {
    this.all = new Map();
  }

  of(people) {
    if (!this.all.has(people)) this.all.set(people, { ready: false, name: 'Georgia, serif', high: 0.69, colour: Colours[people] ?? Colours.home });
    const face = this.all.get(people);
    face.comes ??= fetch(`letters-${people}.json`).then((r) => r.json()).then(async (said) => {
      const bytes = Uint8Array.from(atob(said.font), (c) => c.charCodeAt(0)), font = await new FontFace(said.name, bytes.buffer).load();
      document.fonts.add(font);
      Object.assign(face, { ready: true, name: `"${said.name}"`, high: said.high });
    }).catch(() => (face.ready = true));
    return face;
  }
}

export class Lettering {
  constructor(drawn, people) {
    const gl = drawn.gl, em = drawn.small ? 44 : 72;
    Object.assign(this, { drawn, gl, all: [], sheets: [], em, wide: em * 26, deep: em * 14, face: new Letters().of(people), size: 0, glow: 0, spare: new Float32Array(6 * 6 * 160) });
    this.again();
    again(gl, this);
    this.canvas = document.createElement('canvas');
    Object.assign(this.canvas, { width: this.wide, height: this.deep });
    this.colour = rgb(this.face.colour);
    this.light = lightOf(...this.colour.map((c) => c * Said));
  }

  again() {
    const { gl } = this;
    Object.assign(this, { all: [], sheets: [], behind: null, program: linked(gl, program(gl, Laid)) });
    this.vao = gl.createVertexArray();
    this.buffer = gl.createBuffer();
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 24, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 2, gl.FLOAT, false, 24, 16);
    gl.bindVertexArray(null);
  }

  *written(words) {
    while (!this.face.ready) yield;
    const c = (this.pen ??= this.canvas.getContext('2d', { willReadFrequently: true })), { gl, em: Em, wide: Wide } = this, tall = Em * (0.98 + 0.36 + Pad * 2), font = `${Em}px ${this.face.name}, Georgia, serif`;
    c.font = font;
    const at = rowsOf(words.map((w) => c.measureText(w.text).width + Pad * 2 * Em), Wide), Deep = Math.max(this.deep, Math.ceil(((at.at(-1)?.[1] ?? 0) + 1) * tall));
    if (this.canvas.height !== Deep) this.canvas.height = Deep;
    c.globalCompositeOperation = 'source-over';
    c.fillStyle = '#000';
    c.fillRect(0, 0, Wide, Deep);
    Object.assign(c, { font, textBaseline: 'alphabetic', lineJoin: 'round', lineCap: 'round', globalCompositeOperation: 'lighten' });
    const space = (c.measureText(' ').width * 1.1) / Em, out = [];
    for (const [i, w] of words.entries()) {
      const wide = c.measureText(w.text).width, box = wide + Pad * 2 * Em, x = at[i][0], y = at[i][1] * tall, left = x + Pad * Em, base = y + (Pad + 0.98) * Em;
      for (let k = 0; k <= 12; k++) {
        const u = k / 12;
        Object.assign(c, { strokeStyle: `rgb(0,${Math.round(255 * u)},0)`, lineWidth: 2 * Em * (Pad * 0.94 + (0.31 - Pad * 0.94) * u) });
        c.strokeText(w.text, left, base);
      }
      c.fillStyle = 'rgb(255,255,0)';
      c.fillText(w.text, left, base);
      out.push({ at: w.at, text: w.text, wide: wide / Em, uv: [x / Wide, y / Deep, (x + box) / Wide, (y + tall) / Deep] });
      yield;
    }
    yield 'whole';
    const sheet = this.sheets.pop() ?? gl.createTexture();
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, sheet);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGB8, gl.RGB, gl.UNSIGNED_BYTE, this.canvas);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    return { sheet, words: out, space };
  }

  says(v, made, lasts) {
    this.ends(v);
    this.all.push({ v, ...made, t: 0, lasts, over: null, shows: 1, isLong: made.words.reduce((n, w) => n + w.text.length + 1, -1) > LongFrom });
  }

  ends(v) {
    for (const l of this.all) if (l.v === v && l.over === null) l.over = l.t;
  }

  clear() {
    for (const l of this.all) this.sheets.push(l.sheet);
    this.all = [];
    if (this.behind) this.gl.deleteTexture(this.behind);
    this.behind = null;
  }

  faces(but, view, eye) {
    const w = window.walk, out = [];
    for (const v of [...w.life.all, ...w.together.friends.values()]) {
      const f = v.figure;
      if (v === but || !f.head || f.headless || Math.hypot(f.head[0] - eye[0], f.head[2] - eye[2]) > Faces) continue;
      const b = faceIn(view, f);
      if (b.ahead > 0.1 && b.In(view.aspect)) out.push(b);
    }
    return out;
  }

  walled(eye, head, right) {
    const s = window.walk.solid, seen = (a, b) => !s.between(eye, [head[0] + right[0] * a, head[1] + b, head[2] + right[2] * a]);
    return !(seen(0, 0) || seen(0.16, 0) || seen(-0.16, 0) || seen(0, 0.18) || seen(0, -0.35));
  }

  busy(b, view, eye) {
    const { f, r, u } = this.drawn.basis, s = window.walk.solid, far = Math.max(0.6, b.ahead);
    let n = 0;
    for (const [a, c] of [[0, 0], [-0.9, 0], [0.9, 0], [0, 0.9], [0, -0.9]]) {
      const x = (b.x + a * b.w) * 2 * view.tall, y = (b.y + c * b.h) * 2 * view.tall;
      if (s.between(eye, eye.map((e, i) => e + (f[i] + r[i] * x + u[i] * y) * far))) n++;
    }
    return n * 0.09;
  }

  draw({ shared, fov }, dt) {
    if (!this.all.length) return;
    ({ size: this.size, glow: this.glow } = window.walk.state.words);
    const { gl, drawn } = this, { width, height } = drawn.canvas, tall = Math.tan((fov * Math.PI) / 360), aspect = width / height, view = viewOf(drawn.basis, tall, aspect), { eye } = drawn.basis;
    this.all = this.all.filter((l) => {
      l.t += dt;
      if (l.over === null && l.t > l.lasts) l.over = l.t;
      if (l.over === null || l.t - l.over < Fades) return true;
      this.sheets.push(l.sheet);
      return false;
    });
    const others = this.more ? [this.more] : [], now = performance.now(), kept = window.walk.voyage?.minds?.beside.kept() ?? [];
    const plates = [...kept, ...['people', 'hint', 'news', 'ring', 'offer', 'meets'].map((id) => document.getElementById(id)).filter((e) => e && !e.classList.contains('waits') && (e.id === 'people' || e.classList.contains('on')) && (e.textContent || e.firstElementChild)).map((e) => e.getBoundingClientRect())].filter((box) => box?.width);
    let hold = plates.length > 0;
    this.boxes = [];
    for (const l of this.all) {
      if (!l.v.figure.head) continue;
      if (!(now - l.asked < 120)) Object.assign(l, { asked: now, behind: this.walled(eye, drawn.heave.moves(faceOf(l.v.figure), shared), drawn.basis.r) });
      const hidden = l.behind ? 0 : 1;
      l.shows += Math.max(-dt / 0.12, Math.min(dt / 0.12, hidden - l.shows));
      this.facesNow = this.faces(l.v, view, eye);
      if (hold) for (const p of plates) others.push(Object.assign(faceIn(view, l.v.figure), { x: (p.left + p.width / 2 - innerWidth / 2) / innerHeight, y: (innerHeight / 2 - p.top - p.height / 2) / innerHeight, w: p.width / 2 / innerHeight, h: p.height / 2 / innerHeight, much: 3 }));
      hold = false;
      const at = placed(l, { view, figure: l.v.figure, faces: this.facesNow, others: others.filter((o) => o.v !== l.v), high: this.face.high / (l.isLong && view.aspect < 1 ? LongSize : 1), step: this.size, busy: (b) => this.busy(b, view, eye), above: !!window.walk.voyage?.minds }, dt);
      if (!at) continue;
      others.push(Object.assign(at, { v: l.v }));
      this.boxes.push({ ...at, l });
      const shows = l.shows * (l.over === null ? 1 : 1 - soft((l.t - l.over) / Fades));
      if (shows > 0.003) this.laid(l, at, shows, aspect, width, height);
    }
  }

  laid(l, at, shows, aspect, width, height) {
    const { gl } = this, c = this.spare, { em } = at, top = at.y + at.h;
    let o = 0;
    const { block, side } = l.room, lefts = block.rows.map((wide) => (side > 0 ? at.x - at.w : side < 0 ? at.x + at.w - wide * em : at.x - (wide * em) / 2));
    for (const [i, { row, from: x }] of block.parts.entries()) {
      const left = lefts[row], base = top - (row * WordsLaid$.LineHigh + 0.93) * em, w = l.words[i], came = soft((l.t - w.at) / Comes), next = l.words[i + 1]?.at ?? l.lastSaid ?? w.at + 0.5, now = l.over === null ? came * (1 - soft((l.t - Math.max(next, w.at + 0.22)) / 0.2)) : 0;
      if (came <= 0 || o + 36 > c.length) continue;
      const middle = left + (x + w.wide / 2) * em, half = (w.wide / 2 + Pad) * em * (1 + Larger * now), mid = base + 0.33 * em, up = (0.98 + Pad - 0.33) * em * (1 + Larger * now), down = (0.36 + Pad + 0.33) * em * (1 + Larger * now), [u0, v0, u1, v1] = w.uv;
      for (const [a, b, u, v] of [[-half, up, u0, v0], [half, up, u1, v0], [-half, -down, u0, v1], [-half, -down, u0, v1], [half, up, u1, v0], [half, -down, u1, v1]]) {
        c.set([middle + a, mid + b, u, v, came * shows, now], o);
        o += 6;
      }
    }
    if (!o) return;
    const by = Pad * em, x0 = Math.max(0, Math.floor((0.5 + (at.x - at.w - by) / aspect) * width)), y0 = Math.max(0, Math.floor((0.5 + at.y - at.h - by) * height)), x1 = Math.min(width, Math.ceil((0.5 + (at.x + at.w + by) / aspect) * width)), y1 = Math.min(height, Math.ceil((0.5 + at.y + at.h + by) * height));
    if (x1 - x0 < 2 || y1 - y0 < 2) return;
    this.behind ??= gl.createTexture();
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, this.behind);
    gl.copyTexImage2D(gl.TEXTURE_2D, 0, gl.RGB8, x0, y0, x1 - x0, y1 - y0, 0);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    const culls = gl.isEnabled(gl.CULL_FACE);
    gl.useProgram(this.program.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.DEPTH_TEST);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, c.subarray(0, o), gl.DYNAMIC_DRAW);
    told(gl, this.program, { wide: [aspect / 2, 0.5], letters: l.sheet, behind: this.behind, from: [x0, y0, x1 - x0, y1 - y0], colour: this.colour, most: darkest(this.light, this.glow) });
    for (const glows of [1, 0]) {
      told(gl, this.program, { glows });
      gl.drawArrays(gl.TRIANGLES, 0, o / 6);
    }
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    if (culls) gl.enable(gl.CULL_FACE);
  }
}
