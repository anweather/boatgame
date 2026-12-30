// The raft before she is one, drawn: the logs in her frame with their beams and lashings, and the logs and the mast wherever hands have them. The shapes are the game's (begins.json) and the drawing is the raft's own; what is still missing shows as a pale ghost of itself where it goes; a part that lies has a soft shade on the sand under it.
import { again, linked, program, renewed, told } from './gl.js';
import { shared } from './shaders.js';

const Up = 4, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, Up, 0, 1]);
export const under = {
  vert: `
uniform mat4 seen;
uniform vec4 lies;
uniform vec3 foot;
uniform vec2 wide;
layout(location=0) in vec2 place;
out vec2 on;
void main() {
  on = place;
  vec2 p = place * wide;
  gl_Position = seen * vec4(foot.x + lies.x * p.y + lies.z * p.x, foot.y + lies.y * p.y, foot.z + lies.z * p.y - lies.x * p.x, 1.0);
}`,
  frag: `${shared.air}
in vec2 on;
out vec4 colour;
void main() {
  float a = 1.0 - smoothstep(0.1, 1.0, abs(on.x)), b = 1.0 - smoothstep(0.82, 1.0, abs(on.y));
  colour = vec4(0.03, 0.025, 0.03, 0.62 * a * b);
}`,
};

export const pale = {
  vert: `
uniform mat4 seen, body;
uniform vec3 eye;
uniform float sized;
layout(location=0) in vec4 corner;
layout(location=1) in vec3 facing;
out float rim;
void main() {
  vec3 at = (body * vec4(corner.xyz / sized, 1.0)).xyz;
  rim = 1.0 - abs(dot(normalize(mat3(body) * facing), normalize(eye - at)));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `
uniform float glows;
in float rim;
out vec4 colour;
void main() {
  if (rim < 0.8 && mod(floor(gl_FragCoord.x) + floor(gl_FragCoord.y), 2.0) > 0.5) discard;
  colour = vec4(mix(vec3(0.86, 0.7, 0.5), vec3(1.0, 0.96, 0.84), smoothstep(0.5, 0.8, rim)) * glows, 1.0);
}`,
};

export function matrix([x, y, z, a, b, c, d], up = 0) {
  const col = [[1 - 2 * (b * b + c * c), 2 * (a * b + c * d), 2 * (a * c - b * d)], [2 * (a * b - c * d), 1 - 2 * (a * a + c * c), 2 * (b * c + a * d)], [2 * (a * c + b * d), 2 * (b * c - a * d), 1 - 2 * (a * a + b * b)]];
  return new Float32Array([...col[0], 0, ...col[1], 0, ...col[2], 0, x - col[1][0] * up, y - col[1][1] * up, z - col[1][2] * up, 1]);
}

export class BeachSeen {
  constructor(gl, raft, told_, first = true) {
    if (first) again(gl, this);
    Object.assign(this, { gl, raft, told: told_, log: raft.laid(told_.log), beams: raft.laid(told_.beams), lashed: raft.laid(told_.lashed), mast: raft.laid(told_.mast), shade: linked(gl, program(gl, under)), flat: gl.createVertexArray(), things: [], logs: 0, level: 0 });
    gl.bindVertexArray(this.flat);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 1, -1, -1, 1, 1, 1]), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    gl.bindVertexArray(null);
  }

  again() {
    this.pale = null;
    renewed(this, new BeachSeen(this.gl, this.raft, this.told, false));
  }

  ghost(all, at, counted) {
    const { gl, told: t } = this, [sx, sz] = t.site, s = (this.pale ??= linked(gl, program(gl, pale))), put = (part, body) => {
      told(gl, s, { body });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.count);
      counted.draws++;
      counted.triangles += part.count / 3;
    };
    gl.useProgram(s.p);
    told(gl, s, { ...all, sized: t.scale, glows: 0.88 + 0.14 * Math.sin(this.now * 3.2) });
    for (let i = this.logs; i < 6; i++) put(this.log, at(i));
    if (this.logs >= 6) put(this.mast, matrix([sx, this.level + 2.1, sz + t.mastForward, -Math.SQRT1_2, 0, 0, Math.SQRT1_2]));
  }

  draw(all, counted) {
    const { gl, raft: { solid: s }, told: t } = this, looks_ = new Float32Array(48), put = (part, body, own = Whole) => {
      told(gl, s, { body, own });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.count);
      counted.draws++;
      counted.triangles += part.count / 3;
    };
    const flat = this.things.filter((x) => x.state === 0 && x.foot > -0.2);
    if (flat.length) {
      gl.useProgram(this.shade.p);
      told(gl, this.shade, all);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
      gl.disable(gl.CULL_FACE);
      gl.depthMask(false);
      gl.bindVertexArray(this.flat);
      for (const x of flat) {
        told(gl, this.shade, { lies: [x.way[0], x.way[1], x.way[2], 0], foot: [x.at[0], x.foot + 0.03, x.at[2]], wide: x.mast ? [0.3, 2.05] : [0.42, 2.1] });
        gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
        counted.draws++;
      }
      gl.depthMask(true);
      gl.disable(gl.BLEND);
    }
    t.looks.forEach((l, i) => looks_.set(l, i * 3));
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, { ...all, sunHere: [0, 1, 0], cloth: [1, 0, 0, 0], clothSize: [0, 0, 0, 0], looks_, sized: t.scale });
    for (const x of this.things) if (x.state !== 2) put(x.mast ? this.mast : this.log, matrix(x.q, Up));
    const [sx, sz] = t.site, at = (i) => matrix([sx + (i < 0 ? 0 : t.across[i]), this.level, sz, 0, 0, 0, 1]), bare = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
    for (let i = 0; i < this.logs; i++) {
      put(this.log, at(i), bare);
      put(this.lashed, at(i), bare);
    }
    put(this.beams, at(-1), bare);
    if (this.ghosts) this.ghost(all, at, counted);
    gl.bindVertexArray(null);
  }
}
