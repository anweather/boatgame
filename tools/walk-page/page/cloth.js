// A line on a piece of the speaker's own cloth, unrolled as a hand would and moved a little by the wind: for the moments moments.js names and no others. Its ground, border and fringe are that people's own; its letters are the ones they speak in, as light against it as the rest of their words. It finds its place by the same sums (words.js) and is laid over the finished picture, so that nothing stands before it and it covers no face.
import { linked, program, told } from './gl.js';
import { Least, Most, Skull, chosen, faceOf, held, inPicture, kept, soft, viewOf, wanted } from './words.js';

export const Weaves = { home: { ground: '#1f2c49', thread: '#2b3b5e', bands: ['#a84030', '#c08a2e', '#d8cbae', '#5f6e3c'], letters: '#fbf3df', sung: '#ffffff' } };
const Hem = 1.5, Fringe = 0.5, Rows = 1.42, Turns = 700;

const Woven = {
  vert: `layout(location=0) in vec2 at; uniform vec4 box; uniform float half_, seconds, open; out vec2 uv; out float slope;
void main() {
  uv = at;
  float wave = at.x * 7.0 + seconds * 1.6, much = 0.0045 * (0.35 + 0.65 * at.y) * min(1.0, open * 2.0);
  vec2 p = box.xy + (at * 2.0 - 1.0) * box.zw * vec2(1.0, -1.0);
  p += vec2(0.25 * cos(wave * 0.6 + at.y * 3.0), sin(wave) + 0.4 * sin(wave * 2.3 + 1.0)) * much;
  slope = cos(wave) + 0.6 * cos(wave * 2.3 + 1.0);
  gl_Position = vec4(p.x / half_, p.y * 2.0, 0.0, 1.0);
}`,
  frag: `in vec2 uv; in float slope; uniform sampler2D cloth; uniform float open, shows, roll; out vec4 seen_;
void main() {
  float end = open * (1.0 + roll);
  if (uv.x > end) discard;
  float k = clamp((uv.x - (end - roll)) / roll, 0.0, 1.0);
  bool rolled = open < 0.999 && k > 0.0;
  vec4 c = texture(cloth, rolled ? vec2(0.012 + 0.02 * k, uv.y) : uv);
  float light = rolled ? 0.45 + 0.75 * sqrt(max(0.0, 1.0 - pow(k * 2.0 - 1.0, 2.0))) : 1.0 + 0.09 * slope;
  float near = open < 0.999 ? 1.0 - 0.35 * smoothstep(end - roll * 2.2, end - roll, uv.x) * (rolled ? 0.0 : 1.0) : 1.0;
  seen_ = vec4(min(c.rgb * light * near, vec3(c.a)), c.a) * shows;
}`,
};

export const unrolled = (t) => 0.42 * soft(t / 0.7) + 0.4 * soft((t - 0.85) / 0.75) + 0.18 * soft((t - 1.65) / 0.5);

export class Cloth {
  constructor(drawn, letters, people) {
    const gl = drawn.gl, at = [], n = [44, 10];
    Object.assign(this, { drawn, gl, letters, weave: Weaves[people], canvas: document.createElement('canvas'), shown: null });
    this.program = linked(gl, program(gl, Woven));
    for (let j = 0; j < n[1]; j++) for (let i = 0; i < n[0]; i++) for (const [a, b] of [[0, 0], [1, 0], [0, 1], [0, 1], [1, 0], [1, 1]]) at.push((i + a) / n[0], (j + b) / n[1]);
    this.many = at.length / 2;
    this.vao = gl.createVertexArray();
    gl.bindVertexArray(this.vao);
    this.buffer = gl.createBuffer();
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    gl.bindVertexArray(null);
    this.sheet = gl.createTexture();
  }

  gone() {
    this.gl.deleteTexture(this.sheet);
    this.gl.deleteVertexArray(this.vao);
    this.gl.deleteBuffer(this.buffer);
  }

  laid(lines, most) {
    const c = this.canvas.getContext('2d'), { face } = this.letters;
    c.font = `100px ${face.name}, Georgia, serif`;
    const wide = (s) => c.measureText(s).width / 100, rows = [];
    lines.forEach((text, line) => {
      const words = text.split(' '), whole = wide(text), parts = Math.ceil(whole / Math.max(most, 1));
      let row = null;
      words.forEach((w, i) => {
        if (!row || wide(`${row.text} ${w}`) > Math.max(whole / parts * 1.18, wide(w))) rows.push((row = { line, from: i, text: w }));
        else row.text += ` ${w}`;
      });
    });
    return { rows, wide: Math.max(...rows.map((r) => wide(r.text))) + Hem * 2, high: rows.length * Rows + Hem * 2 + Fringe - 0.3 };
  }

  woven(laid, words, on) {
    const small = this.drawn.small, em = small ? 38 : 58, { weave: w, canvas } = this, wide = Math.round(laid.wide * em), high = Math.round(laid.high * em), c = canvas.getContext('2d'), body = high - Fringe * em;
    if (canvas.width !== wide || canvas.height !== high) Object.assign(canvas, { width: wide, height: high });
    c.clearRect(0, 0, wide, high);
    if (!this.bare || this.bare.width !== wide || this.bare.height !== high) {
      this.bare = Object.assign(document.createElement('canvas'), { width: wide, height: high });
      const b = this.bare.getContext('2d');
      b.fillStyle = w.ground;
      b.fillRect(0, 0, wide, body);
      b.strokeStyle = w.thread;
      for (let x = 1; x < wide; x += 4) for (let y = (x >> 2) % 2 ? 0 : 4; y < body; y += 8) b.fillStyle = w.thread, b.globalAlpha = 0.35 + 0.35 * Math.abs(Math.sin(x * 12.9 + y * 78.2)), b.fillRect(x, y, 2, 5);
      b.globalAlpha = 1;
      const [madder, ochre, cream, leaf] = w.bands, band = (y, h, colour) => ((b.fillStyle = colour), b.fillRect(0, y * em, wide, h * em));
      for (const [y, s] of [[0, 1], [body / em, -1]]) {
        const at = (k, h) => (s > 0 ? y + k : y - k - h);
        band(at(0, 0.14), 0.14, madder);
        band(at(0.18, 0.05), 0.05, ochre);
        band(at(0.74, 0.05), 0.05, ochre);
        const step = 0.52 * em, many = Math.round(wide / step);
        for (let i = 0; i < many; i++) {
          const x = ((i + 0.5) * wide) / many, m = at(0.27, 0.44) * em + 0.22 * em, h = 0.21 * em, half = (wide / many) * 0.46;
          b.fillStyle = i % 2 ? cream : madder;
          b.beginPath();
          b.moveTo(x - half, m), b.lineTo(x, m - h), b.lineTo(x + half, m), b.lineTo(x, m + h);
          b.fill();
          b.fillStyle = i % 2 ? leaf : w.ground;
          b.beginPath();
          b.moveTo(x - half * 0.45, m), b.lineTo(x, m - h * 0.45), b.lineTo(x + half * 0.45, m), b.lineTo(x, m + h * 0.45);
          b.fill();
        }
      }
      for (const x of [0, wide - 0.12 * em]) (b.fillStyle = madder), b.fillRect(x, 0, 0.12 * em, body);
      for (let x = 2; x < wide - 3; x += Math.round(em * 0.16)) {
        b.fillStyle = [madder, cream, ochre][Math.floor(x / (em * 0.8)) % 3];
        b.fillRect(x, body, Math.max(2, em * 0.055), Fringe * em * (0.72 + 0.28 * Math.abs(Math.sin(x * 3.7))));
      }
    }
    c.drawImage(this.bare, 0, 0);
    Object.assign(c, { textBaseline: 'alphabetic', textAlign: 'left' });
    laid.rows.forEach((r, j) => {
      const base = (Hem + j * Rows + 1) * em, font = (k) => (c.font = `${em * k}px ${this.letters.face.name}, Georgia, serif`);
      font(1);
      let x = (wide - c.measureText(r.text).width) / 2;
      r.text.split(' ').forEach((text, k) => {
        const s = words(r.line, r.from + k), long = c.measureText(text).width, space = c.measureText(' ').width;
        if (s) {
          c.fillStyle = s === 2 ? w.sung : w.letters;
          if (s === 2) font(1.07);
          c.fillText(text, x - (c.measureText(text).width - long) / 2, base);
          font(1);
        }
        x += long + space;
      });
    });
    const { gl } = this;
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, this.sheet);
    gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, true);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, canvas);
    gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, false);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    this.on = on;
  }

  begins(v, lines) {
    this.shown = { v, lines, t: 0, over: null };
    this.on = null;
  }

  ends() {
    if (this.shown && this.shown.over === null) this.shown.over = this.shown.t;
  }

  draw({ fov }, dt, words, on) {
    const l = this.shown, { gl, drawn, letters } = this;
    this.box = null;
    if (!l || !letters.face.ready || !l.v.figure.head) return;
    l.t += Math.min(dt, 0.1);
    const gone = l.over === null ? 0 : (l.t - l.over) / 1.6;
    if (gone >= 1) return void (this.shown = null);
    const { width, height } = drawn.canvas, tall = Math.tan((fov * Math.PI) / 360), aspect = width / height, view = viewOf(drawn.basis, tall, aspect), { eye } = drawn.basis, { high: capital } = letters.face, step = [1, 1.12, 1.25, 1.4][letters.size] ?? 1;
    if (!l.laid || l.aspect !== aspect) {
      const most = (aspect - 0.08) / ((Least * 1.06) / capital) - Hem * 2;
      Object.assign(l, { aspect, laid: this.laid(l.lines, most), keeps: null });
      this.on = null;
    }
    const em = Math.max((Least * 1.04) / capital, Math.min((0.031 * step) / capital, Most / capital, (aspect - 0.08) / l.laid.wide, 0.62 / l.laid.high)), size = { w: (l.laid.wide * em) / 2, h: (l.laid.high * em) / 2, rows: 3, share: 1 };
    const at = faceOf(l.v.figure), head = view.box(at, Skull, l.v.figure.size), taken = letters.faces(null, view, eye).filter((b) => inPicture(b, aspect));
    if (!l.keeps) {
      const best = chosen({ sizes: [size], head, taken, aspect, far: head.far });
      if (!best) return;
      l.keeps = held(best, head);
    }
    const to = kept({ want: wanted(l.keeps, size, head), size, head, taken, aspect }), ease = 1 - Math.exp(-dt * 5);
    l.pos = l.pos ? { x: l.pos.x + (to.x - l.pos.x) * ease, y: l.pos.y + (to.y - l.pos.y) * ease } : { x: to.x, y: to.y };
    const box = (this.box = kept({ want: { ...l.pos, w: size.w, h: size.h }, size, head, taken, aspect }));
    if (this.on !== on) this.woven(l.laid, words, on);
    const culls = gl.isEnabled(gl.CULL_FACE);
    gl.useProgram(this.program.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.DEPTH_TEST);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    told(gl, this.program, { box: [box.x, box.y, box.w, box.h], half_: aspect / 2, seconds: l.t % Turns, open: Math.min(unrolled(l.t), 1 - soft(gone)), shows: 1, roll: 0.05, cloth: this.sheet });
    gl.drawArrays(gl.TRIANGLES, 0, this.many);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    if (culls) gl.enable(gl.CULL_FACE);
  }
}
