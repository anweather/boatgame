// The air over ground too hot to stand on: it shakes. What has been drawn so far is taken as a picture, and low sheets of air standing on the hot spots draw it again a little moved, rising all the while; near one's feet and far off nothing is seen of it.
import { linked, program, told, within } from './gl.js';
import * as shaders from './shaders.js';

export class Heat {
  constructor(gl, spots) {
    Object.assign(this, { gl, spots, s: linked(gl, program(gl, shaders.heat)), vao: gl.createVertexArray(), buffers: [gl.createBuffer()], picture: gl.createTexture(), wide: 0, deep: 0 });
    this.data = new Float32Array(spots.length * 4);
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, this.data.byteLength, gl.DYNAMIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(0, 1);
    gl.bindVertexArray(null);
  }

  near(eye, far) {
    return this.spots.filter(([x, y, z]) => Math.hypot(x - eye[0], y - eye[1], z - eye[2]) < far);
  }

  draw(all, eye, seen, screen, counted) {
    const { gl, s } = this, list = this.near(eye, 75).filter(([x, y, z, w]) => within(seen, [x - w, y - 1, z - w], [x + w, y + w, z + w])).map((p) => [Math.hypot(p[0] - eye[0], p[2] - eye[2]), p]).sort((a, b) => a[0] - b[0]).slice(0, 26).reverse();
    if (!list.length) return;
    list.forEach(([, p], i) => this.data.set(p, i * 4));
    gl.activeTexture(gl.TEXTURE0 + s.at.behind.unit);
    gl.bindTexture(gl.TEXTURE_2D, this.picture);
    if (this.wide !== screen[0] || this.deep !== screen[1]) {
      [this.wide, this.deep] = screen;
      for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
      gl.copyTexImage2D(gl.TEXTURE_2D, 0, gl.RGB8, 0, 0, ...screen, 0);
    } else gl.copyTexSubImage2D(gl.TEXTURE_2D, 0, 0, 0, 0, 0, ...screen);
    gl.useProgram(s.p);
    told(gl, s, { ...all, screen, behind: this.picture });
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.data.subarray(0, list.length * 4));
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.bindVertexArray(this.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, list.length);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += list.length * 2;
  }
}
