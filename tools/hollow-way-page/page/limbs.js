// One's own hands, sleeves and torch: the shapes the test ground made for them (tools/cave-page/shapes.mjs), each laid where the arm asks for it and drawn in the cave's own light, so that they throw their shadow on the rock.
const Kinds = { skin: 0, cloth: 1, wood: 2, ember: 3 }, Offs = { open: [0, 0], hook: [0.022, -0.05], fist: [-0.012, -0.03] };
const sub = (a, b) => a.map((v, i) => v - b[i]), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const unit = (v) => {
  const m = Math.hypot(...v) || 1;
  return v.map((x) => x / m);
};
const bytes = (text) => Uint8Array.from(atob(text), (c) => c.charCodeAt(0));
const laid = (x, y, z, at) => new Float32Array([...x, 0, ...y, 0, ...z, 0, ...at, 1]);

export class Limbs {
  constructor(gl, all) {
    this.gl = gl;
    this.list = [];
    this.shapes = Object.fromEntries(Object.entries(all).map(([name, s]) => {
      const vao = gl.createVertexArray(), ends = bytes(s.tri);
      gl.bindVertexArray(vao);
      [[s.at, gl.SHORT, false, 6], [s.normal, gl.BYTE, true, 3], [s.shade, gl.UNSIGNED_BYTE, true, 3]].forEach(([text, type, small, stride], i) => {
        gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
        gl.bufferData(gl.ARRAY_BUFFER, bytes(text), gl.STATIC_DRAW);
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, 3, type, small, stride, 0);
      });
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, ends, gl.STATIC_DRAW);
      gl.bindVertexArray(null);
      return [name, { vao, count: ends.length / 2, unit: s.unit, kind: Kinds[s.look] }];
    }));
  }

  hand(wrist, way, up, grips, mirrored) {
    const name = grips > 0.97 ? 'fist' : grips > 0.45 ? 'hook' : 'open', f = unit(way), r = unit(cross(up, f)), u = cross(f, r), [on, out] = Offs[name];
    this.list.push([name, laid(r.map((v) => -v * mirrored), f, u, wrist.map((v, i) => v + f[i] * (0.1 + on) + u[i] * out))]);
  }

  sleeve(from, to) {
    const long = Math.hypot(...sub(to, from)), y = unit(sub(to, from)), x = unit(cross(y, Math.abs(y[1]) < 0.9 ? [0, 1, 0] : [1, 0, 0]));
    this.list.push(['sleeve', laid(x, y.map((v) => v * long), cross(x, y), from)]);
  }

  arm(shoulder, wrist, way, up, grips, mirrored) {
    const cuff = wrist.map((v, i) => v - unit(way)[i] * 0.03), middle = shoulder.map((v, i) => (v + cuff[i]) / 2 - (i === 1 ? 0.1 : 0));
    this.sleeve(cuff, middle);
    this.sleeve(middle, shoulder);
    this.hand(wrist, way, up, grips, mirrored);
  }

  torch(foot, way, left) {
    const y = unit(way), x = unit(cross(y, Math.abs(y[1]) < 0.9 ? [0, 1, 0] : [1, 0, 0])), z = cross(x, y), at = foot.map((v, i) => v + y[i] * 0.07);
    for (const name of ['stick', 'head']) this.list.push([name, laid(x, y, z, at)]);
    return foot.map((v, i) => v + y[i] * (0.44 + 0.03 * left));
  }

  draw(program, tell, shadow, count) {
    const gl = this.gl;
    for (const [name, stands] of this.list) {
      const s = this.shapes[name];
      if (shadow && s.kind > 1) continue;
      tell(program, { stands, unit: s.unit, kind: s.kind });
      gl.bindVertexArray(s.vao);
      gl.drawElements(gl.TRIANGLES, s.count, gl.UNSIGNED_SHORT, 0);
      count(s.count);
    }
    gl.bindVertexArray(null);
  }
}
