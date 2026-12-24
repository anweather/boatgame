// The town at the end of the way in, another worker's page (pages/hollow) laid into town/ as it was published: opened beside the cave on the same canvas while one is still by the sea, drawn behind the last bend's rock as soon as it can be seen, and walked in by its own body once one stands on its ledge.
const Diagonal = Math.SQRT1_2, Names = ['says', 'bar', 'go', 'more', 'places', 'hour', 'light', 'sound'];
export const Edge = 310.5, Sees = 296;

export const intoHall = ([x, y, z]) => [-108 + (x - 309.5 - (z - 50)) * Diagonal, y, -58 + (x - 309.5 + (z - 50)) * Diagonal];
export const outOfHall = ([x, y, z]) => [309.5 + ((x + 108) + (z + 58)) * Diagonal, y, 50 + ((z + 58) - (x + 108)) * Diagonal];

export class Town {
  static async opened() {
    if (!(await fetch('town/sent.json')).ok) return null;
    const lies = document.createElement('div');
    lies.id = 'theirs';
    for (const name of Names) lies.append(Object.assign(document.createElement(name === 'hour' ? 'input' : ['go', 'light', 'sound'].includes(name) ? 'button' : 'div'), { id: `town-${name}` }));
    lies.querySelector('#town-hour').type = 'range';
    document.body.append(lies);
    document.body.classList.add('still');
    await import('./town/main.js');
    for (let i = 0; i < 1200 && !window.town; i++) await new Promise((go) => setTimeout(go, 100));
    if (!window.town) throw new Error(document.getElementById('town-says').textContent || 'the town did not come');
    return new Town(window.town);
  }

  constructor(all) {
    Object.assign(this, { all, inside: false, seen: false });
  }

  behind(dt, { eye, yaw, pitch, fov, scale }) {
    const { state, hall, frame } = this.all, cp = Math.cos(pitch), turned = yaw - Math.PI / 4, ahead = Math.sin(yaw) * cp;
    hall.near = Math.max(0.07, (Edge - eye[0]) * Math.max(ahead, 0) * 0.8 - 0.6);
    state.held = { eye: intoHall(eye), way: [Math.sin(turned) * cp, Math.sin(pitch), Math.cos(turned) * cp], fov };
    state.scale = scale;
    state.share = this.seen ? 1 - Math.exp(-dt * 0.7) : 1;
    frame(dt, !this.seen);
    this.seen = true;
  }

  enter({ at, yaw, pitch }) {
    const { state, goes, body, hall } = this.all, turned = yaw - Math.PI / 4, cp = Math.cos(pitch);
    state.held = null;
    hall.near = 0.07;
    goes(intoHall(at), [Math.sin(turned) * cp, Math.sin(pitch), Math.cos(turned) * cp]);
    document.getElementById('town-go').onclick();
    state.began = performance.now() - 60000;
    state.keys.delete('leap');
    this.inside = true;
    document.body.classList.add('in-town');
    return body;
  }

  goesOn(dt, scale) {
    const { state, frame, body } = this.all;
    state.scale = scale;
    frame(dt);
    const at = outOfHall(body.at);
    if (at[0] > Edge - 1.6 || Math.abs(at[1] - 30) > 1.5 || Math.abs(at[2] - 50) > 5) return null;
    state.walking = this.inside = false;
    document.body.classList.remove('in-town');
    return { at, yaw: state.yaw + Math.PI / 4, pitch: state.pitch };
  }
}
