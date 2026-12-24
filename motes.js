// What hangs in a place's air round the eye: spores sinking under the caps, fireflies in a wood, dust over bone. A few hundred specks in a box of air that goes with the eye while the specks stay where they are, all in one draw.
import { linked, program, told } from './gl.js';
import * as shaders from './shaders.js';

export class Motes {
  constructor(gl, said) {
    Object.assign(this, { gl, said, s: linked(gl, program(gl, shaders.motes)), vao: gl.createVertexArray(), buffers: [] });
  }

  draw(all, cam, lit, counted) {
    const { gl, s, said } = this, much = said.day + (said.night - said.day) * Math.max(0, Math.min(1, (lit - 0.5) / 1.4));
    if (much < 0.02) return;
    gl.useProgram(s.p);
    told(gl, s, { ...all, across: cam.r, upward: cam.u, box: [said.wide, said.high, said.wide], tint: said.tint, much, falls: said.fall, size: said.size, blinks: said.blinks ?? 0, floor_: said.floor ?? -1e4 });
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    gl.bindVertexArray(this.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, said.many);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += said.many * 2;
  }
}
