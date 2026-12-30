// Laid in the page before anything of its own (count.mjs, pace.mjs): keeps the books of everything the page asks of WebGL2. What lies on the card, by kind; what is sent each frame; each program's draws, corners and triangles; and, when asked, how many times each dot is worked out, by letting every shader write what it has worked out (sums.mjs) instead of its colour and adding them up.
(() => {
  const g = WebGL2RenderingContext.prototype, books = (window.books = { held: new Map(), sent: 0, calls: 0, draws: new Map(), names: new Map(), counting: null, bare: false, blind: false }), bound = {}, dots = { 0x8058: 4, 0x8c43: 4, 0x8229: 1, 0x822e: 4, 0x822f: 4, 0x8814: 16, 0x881a: 8, 0x81a5: 2, 0x81a6: 4, 0x8051: 4, 0x1908: 4, 0x88f0: 4, 0x8cac: 4 };
  const wraps = (name, by) => {
    const real = g[name];
    g[name] = function (...a) {
      books.calls++;
      return by.call(this, real, a);
    };
  };
  const context = HTMLCanvasElement.prototype.getContext;
  HTMLCanvasElement.prototype.getContext = function (kind, asked) {
    return context.call(this, kind, books.bare && asked ? { ...asked, antialias: false } : asked);
  };
  for (const [name, many] of [['bindTexture', 'texture'], ['bindBuffer', 'buffer'], ['bindRenderbuffer', 'renderbuffer']]) wraps(name, function (real, a) {
    if (name !== 'bindBuffer' || a[0] !== 34963) bound[a[0]] = a[1];
    else bound.order = a[1];
    if (a[1]) a[1].kind = many;
    return real.apply(this, a);
  });
  const holds = (it, bytes, what) => it && books.held.set(it, { bytes, what });
  wraps('texImage2D', function (real, a) {
    const wide = a.length > 6 ? a[3] : a[5].width, deep = a.length > 6 ? a[4] : a[5].height, bytes = wide * deep * (dots[a[2]] ?? 4);
    holds(bound[a[0]], bytes, `picture ${wide} x ${deep}`);
    books.sent += a.length > 6 && !a[8] ? 0 : bytes;
    return real.apply(this, a);
  });
  wraps('texImage3D', function (real, a) {
    const bytes = a[3] * a[4] * a[5] * (dots[a[2]] ?? 4);
    holds(bound[a[0]], bytes, `box ${a[3]} x ${a[4]} x ${a[5]}`);
    books.sent += bytes;
    return real.apply(this, a);
  });
  wraps('generateMipmap', function (real, a) {
    const it = books.held.get(bound[a[0]]);
    if (it) it.bytes *= 4 / 3;
    return real.apply(this, a);
  });
  wraps('texSubImage2D', function (real, a) {
    books.sent += a[4] * a[5] * (a[7] === 5126 ? 16 : 4);
    return real.apply(this, a);
  });
  wraps('texSubImage3D', function (real, a) {
    books.sent += a[5] * a[6] * a[7] * 4;
    return real.apply(this, a);
  });
  wraps('bufferData', function (real, a) {
    const bytes = typeof a[1] === 'number' ? a[1] : (a[1]?.byteLength ?? 0);
    holds(a[0] === 34963 ? bound.order : bound[a[0]], bytes, a[0] === 34963 ? 'order' : 'corners');
    books.sent += typeof a[1] === 'number' ? 0 : bytes;
    return real.apply(this, a);
  });
  wraps('bufferSubData', function (real, a) {
    books.sent += a[2]?.byteLength ?? 0;
    return real.apply(this, a);
  });
  const stored = (it, wide, deep, kind, samples = 1) => holds(it, wide * deep * (dots[kind] ?? 4) * samples, `target ${wide} x ${deep}`);
  wraps('renderbufferStorage', function (real, a) {
    stored(bound[a[0]], a[2], a[3], a[1]);
    return real.apply(this, a);
  });
  wraps('renderbufferStorageMultisample', function (real, a) {
    stored(bound[a[0]], a[3], a[4], a[2], a[1]);
    return real.apply(this, a);
  });
  for (const name of ['deleteTexture', 'deleteBuffer', 'deleteRenderbuffer']) wraps(name, function (real, a) {
    books.held.delete(a[0]);
    return real.apply(this, a);
  });
  for (const name of Object.getOwnPropertyNames(g)) if (/^uniform/.test(name) && typeof g[name] === 'function') wraps(name, function (real, a) {
    const v = a.at(-1);
    books.sent += v?.length ? v.length * 4 : (a.length - 1) * 4;
    return real.apply(this, a);
  });
  wraps('shaderSource', function (real, [shader, text]) {
    shader.text = text;
    if (books.bare) text = window.countingShaders?.[text] ?? text;
    return real.call(this, shader, text);
  });
  wraps('attachShader', function (real, [p, s]) {
    (p.texts ??= []).push(s.text);
    return real.call(this, p, s);
  });
  let program = null, target = null;
  wraps('useProgram', function (real, [p]) {
    program = p;
    return real.call(this, p);
  });
  wraps('bindFramebuffer', function (real, a) {
    target = a[1];
    return real.apply(this, a);
  });
  const nameOf = (p) => books.names.get(p?.texts?.join('\n')) ?? 'other';
  for (const [name, many] of [['drawArrays', (a) => [a[2], 1]], ['drawElements', (a) => [a[1], 1]], ['drawArraysInstanced', (a) => [a[2], a[3]]], ['drawElementsInstanced', (a) => [a[1], a[4]]]]) wraps(name, function (real, a) {
    const [n, times] = many(a), what = `${nameOf(program)}${target ? (target.asPicture ??= ' (aside)') : ''}`, at = books.draws.get(what) ?? { draws: 0, corners: 0, triangles: 0 };
    at.draws++;
    at.corners += n * times;
    at.triangles += (a[0] === this.TRIANGLES ? n / 3 : n - 2) * times;
    books.draws.set(what, at);
    if (books.blind || books.hidden?.has(what)) return undefined;
    if (!books.counting || target) return real.apply(this, a);
    const where = (program.countsAt ??= { at: this.getUniformLocation(program, 'counts_') }).at, blends = this.isEnabled(this.BLEND), ways = [this.BLEND_SRC_RGB, this.BLEND_DST_RGB, this.BLEND_SRC_ALPHA, this.BLEND_DST_ALPHA].map((k) => this.getParameter(k)), own = books.counting(nameOf(program)) || null;
    if (!own) {
      this.colorMask(false, false, false, false);
      real.apply(this, a);
      return void this.colorMask(true, true, true, true);
    }
    uniform4f.call(this, where, ...(own === true ? [0, 0, 0, 0] : [...own, 1]));
    this.enable(this.BLEND);
    this.blendFunc(this.ONE, this.ONE);
    real.apply(this, a);
    uniform4f.call(this, where, 0, 0, 0, 0);
    this.blendFuncSeparate(...ways);
    if (!blends) this.disable(this.BLEND);
    return undefined;
  });
  const uniform4f = g.uniform4f;
})();
