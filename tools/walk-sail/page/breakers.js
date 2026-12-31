// What a reef shows of itself from low over the water: seas that break over it and stand up white, one after another along the row, and none where the gap is. A strip a shoal, turned to whoever looks, drawn over the water and only while a reef is near.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const vert = `
uniform mat4 seen;
uniform vec3 eye;
uniform vec4 shoals[12];
uniform float beats;
out vec2 on;
out vec3 at;
out float breaks, own, close;
void main() {
  vec4 s = shoals[gl_InstanceID];
  vec2 to = normalize(s.xy - eye.xz), side = vec2(to.y, -to.x), corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));
  own = float(gl_InstanceID) * 2.7;
  breaks = s.z <= 0.0 ? 0.0 : 0.45 + 0.55 * pow(0.5 + 0.5 * sin(beats * 0.9 + own), 2.0);
  on = vec2(corner.x * 2.0 - 1.0, corner.y);
  vec2 p = s.xy + side * on.x * s.z * 1.05 + to * s.z * 0.3 * sin(beats * 0.3 + own);
  at = vec3(p.x, corner.y * 3.6 * breaks - 0.3, p.y);
  close = smoothstep(7.0, 20.0, length(s.xy - eye.xz));
  gl_Position = seen * vec4(at, s.z <= 0.0 ? 0.0 : 1.0);
}`, frag = `${shared.air}${shared.lit}
uniform float beats;
in vec2 on;
in vec3 at;
in float breaks, own, close;
out vec4 colour;
void main() {
  float crest = 0.45 + 0.5 * noise(vec2(on.x * 3.0 + own, beats * 0.7)) + 0.2 * noise(vec2(on.x * 11.0 - own, beats * 1.9)), ends = 1.0 - smoothstep(0.55, 1.0, abs(on.x)), torn = fbm(vec2(on.x * 6.0 + own, on.y * 2.4 - beats * 0.9));
  float much = smoothstep(crest * ends + 0.06, crest * ends - 0.3, on.y) * smoothstep(0.12, 0.4, torn + 0.4 * (1.0 - on.y)) * smoothstep(0.35, 0.6, breaks);
  vec3 foam = vec3(0.88, 0.93, 0.94) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * (0.3 + 0.5 * clamp(sunWay.y, 0.0, 1.0)));
  colour = vec4(toned(hazed(foam, at)).rgb, much * 0.95 * close);
}`;

export const breakers = { vert, frag };

export class Breakers {
  constructor(gl) {
    Object.assign(this, { gl, s: program(gl, breakers), empty: gl.createVertexArray() });
  }

  draw(all, counted, shoals, beats) {
    const { gl } = this;
    if (!this.s.at) this.s = linked(gl, this.s);
    gl.useProgram(this.s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.CULL_FACE);
    gl.depthMask(false);
    told(gl, this.s, { ...all, shoals, beats });
    gl.bindVertexArray(this.empty);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, 12);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += 24;
  }
}
