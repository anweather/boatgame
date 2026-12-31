// The squall as one sees it from far off: a dark curtain of rain hanging over the dark line on the water, that grows as it runs up and is gone by the time it is upon her. One upright sheet across the wind, drawn over the sea.
import { again, linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const Wide = 300, High = 80, Gone = 45, Whole = 130;
export const curtain = {
  vert: `
uniform mat4 seen;
uniform vec3 middle_, along_;
uniform vec2 size_;
out vec3 at;
out vec2 on;
void main() {
  on = vec2(float(gl_VertexID & 1) * 2.0 - 1.0, float(gl_VertexID >> 1));
  at = middle_ + along_ * (on.x * size_.x) + vec3(0.0, on.y * size_.y - 1.0, 0.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
uniform float much_;
uniform vec2 size_;
in vec3 at;
in vec2 on;
out vec4 colour;
void main() {
  float streaks = noise(vec2(on.x * size_.x * 0.11 + on.y * 3.0, on.y * 2.2 - clock * 0.6)), torn = fbm(vec2(on.x * size_.x * 0.035 + 7.0, clock * 0.03));
  float a = smoothstep(1.0, 0.55, abs(on.x)) * smoothstep(0.45 + 0.55 * torn, 0.1 + 0.35 * torn, on.y) * (0.72 + 0.28 * streaks);
  colour = toned(hazed(low * 0.05 + vec3(0.03, 0.045, 0.062) * (0.4 + 0.6 * dot(high, vec3(0.4))), at));
  colour.a = a * much_;
}`,
};

export class Veil {
  constructor(gl) {
    this.gl = gl;
    this.again();
    again(gl, this);
  }

  again() {
    const { gl } = this;
    Object.assign(this, { p: program(gl, curtain), s: null, vao: gl.createVertexArray() });
  }

  takes(squall, since, frame) {
    this.now = null;
    if (!squall || since > 0 || since < -40) return;
    const [x, z, back, shown] = squall.at, [wx, wz] = squall.way, [a, b] = frame.here(x - wx * back, z - wz * back), [sx, sz] = frame.way(-wz, wx);
    this.now = { middle_: [a, 0, b], along_: [sx, 0, sz], much_: Math.min(1, Math.max(0, (back - Gone) / (Whole - Gone))) * shown, size_: [Wide, High] };
  }

  draw(all, counted) {
    if (!this.now || this.now.much_ <= 0) return;
    const { gl } = this, s = (this.s ??= linked(gl, this.p));
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.CULL_FACE);
    gl.depthMask(false);
    told(gl, s, { ...all, ...this.now });
    gl.bindVertexArray(this.vao);
    gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += 2;
  }
}
