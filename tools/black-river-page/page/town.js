// The town over its lake, seen from the raft: its shapes with their light in them, drawn as they were sent (town.json, town-*.json), and a star of light at each lamp.
export class Town {
  constructor(river, said, bytes) {
    const gl = river.gl;
    let o = 0;
    Object.assign(this, { said });
    this.chunks = said.chunks.map(([x, y, z, n, ends]) => {
      const vao = gl.createVertexArray();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ARRAY_BUFFER, bytes.subarray(o, o + n * 12), gl.STATIC_DRAW);
      gl.enableVertexAttribArray(0);
      gl.vertexAttribIPointer(0, 3, gl.UNSIGNED_SHORT, 12, 0);
      gl.enableVertexAttribArray(1);
      gl.vertexAttribPointer(1, 4, gl.UNSIGNED_BYTE, true, 12, 6);
      o += n * 12;
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, bytes.subarray(o, o + ends * 2), gl.STATIC_DRAW);
      o = Math.ceil((o + ends * 2) / 4) * 4;
      gl.bindVertexArray(null);
      return { vao, lo: [x, y, z], hi: [x + said.size + 8, y + said.size + 8, z + said.size + 8], count: ends };
    });
    this.lamps = gl.createVertexArray();
    gl.bindVertexArray(this.lamps);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(said.lamps.flat()), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(0, 1);
    gl.bindVertexArray(null);
  }

  draw(river, view, all, under) {
    const gl = river.gl, s = river.use('town', { ...all, seen: view.seen, eye: view.eye, grain: this.said.grain, under });
    for (const c of this.chunks) {
      if (!river.inView(view.seen, c.lo, c.hi)) continue;
      river.told(s, { lo: c.lo });
      gl.bindVertexArray(c.vao);
      gl.drawElements(gl.TRIANGLES, c.count, gl.UNSIGNED_SHORT, 0);
      river.count(c.count);
    }
  }

  lights(river, view, all) {
    const gl = river.gl;
    river.use('lamps', { ...all, seen: view.seen, tall: view.aspect });
    gl.bindVertexArray(this.lamps);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.said.lamps.length);
    river.count(6, this.said.lamps.length);
  }
}
