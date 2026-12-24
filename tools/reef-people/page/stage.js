// One stage in the blue water: a canvas, an eye, and whoever stands before it. The page (main.js) and the pictures (../picture.mjs) both draw through it.
import { eyeMatrix } from './gl.js';
import { Props } from './props.js';
import { Drawn, Folk } from './reef.js';
import { Water, light } from './water.js';

export class Stage {
  static async made(canvas, from = 'people/') {
    const gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' });
    if (!gl) throw new Error('this browser has no WebGL2');
    return new Stage(gl, canvas, await Folk.fetched(from));
  }

  constructor(gl, canvas, folk) {
    Object.assign(this, { gl, canvas, folk, drawn: new Drawn(gl, folk, light), water: new Water(gl), props: new Props(gl), clock: 0, eye: [0, 1.3, 3.2], way: [0, 0, -1], fov: 40, deepness: 0, warmth: 0, fireAt: [0, 1, 1], floorAt: -0.9, sunWay: [0.35, 0.90, 0.26], counted: { triangles: 0, draws: 0 } });
    gl.enable(gl.DEPTH_TEST);
    gl.clearColor(0.02, 0.1, 0.16, 1);
  }

  get all() {
    const aspect = this.canvas.width / this.canvas.height, m = eyeMatrix(this.eye, this.way, this.fov, aspect, 0.08, 90);
    return { m, aspect, all: { seen: m.seen, eye: this.eye, waterClock: this.clock, deepness: this.deepness, warmth: this.warmth, fireAt: this.fireAt, sunWay: this.sunWay, floorAt: this.floorAt, dots: this.canvas.height / 300, dusk: 0.4 + 0.6 * this.deepness } };
  }

  draw(people) {
    const { gl } = this, { m, aspect, all } = this.all;
    this.counted.triangles = this.counted.draws = 0;
    this.seen = m;
    gl.viewport(0, 0, this.canvas.width, this.canvas.height);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    this.water.lay(m, aspect, all);
    this.drawn.draw(people, all, this.counted);
    this.props.draw(all, m, this.counted);
    this.water.motes(all);
  }

  looksAt(from, to, fov = this.fov) {
    this.eye = from;
    this.way = to.map((v, i) => v - from[i]);
    this.fov = fov;
  }
}
