// The ropes in people's hands, drawn anew each frame because hands move: each a ribbon turned to the eye, hanging a little between its two ends. People say theirs (Figure's hands, life.js); here they are only laid and drawn.
import { linked, program, told } from './gl.js';
import * as shaders from './shaders.js';

const Parts = 10, Most = 40, Wide = 0.013;

export function ropeLine(a, b, sag) {
  return Array.from({ length: Parts + 1 }, (_, i) => {
    const u = i / Parts;
    return [0, 1, 2].map((k) => a[k] + (b[k] - a[k]) * u - (k === 1 ? sag * 4 * u * (1 - u) : 0));
  });
}

export class Ropes {
  constructor(gl) {
    Object.assign(this, { gl, s: linked(gl, program(gl, shaders.rope)), vao: gl.createVertexArray(), buffer: gl.createBuffer(), data: new Float32Array(Most * Parts * 6 * 4) });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, this.data.byteLength, gl.DYNAMIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 16, 0);
    gl.bindVertexArray(null);
  }

  draw(all, eye, ropes, counted) {
    const { gl, s, data } = this;
    let n = 0;
    for (const { from, to, sag = 0.1, wide = Wide } of ropes.slice(0, Most)) {
      const line = ropeLine(from, to, sag), rows = line.map((p, i) => {
        const q = line[Math.min(Parts, i + 1)], o = line[Math.max(0, i - 1)], d = q.map((v, k) => v - o[k]), e = p.map((v, k) => eye[k] - v), c = [d[1] * e[2] - d[2] * e[1], d[2] * e[0] - d[0] * e[2], d[0] * e[1] - d[1] * e[0]], l = Math.hypot(...c) || 1, w = Math.max(wide, Math.hypot(...e) * 0.0009);
        return [-1, 1].map((k) => [...p.map((v, j) => v + (c[j] / l) * w * k), k]);
      });
      for (let i = 0; i < Parts; i++) for (const v of [rows[i][0], rows[i + 1][0], rows[i + 1][1], rows[i][0], rows[i + 1][1], rows[i][1]]) {
        data.set(v, n * 4);
        n++;
      }
    }
    if (!n) return;
    gl.useProgram(s.p);
    told(gl, s, all);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, data.subarray(0, n * 4));
    gl.drawArrays(gl.TRIANGLES, 0, n);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += n / 3;
  }
}
