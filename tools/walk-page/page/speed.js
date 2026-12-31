// The speed test anybody can run: an address that ends in #speed walks and sails by itself through the four places (the cay, the sea with the village coming in, the dock, the fire at dusk), fifteen seconds each, and then shows one short line to copy: frames a second at each, the size drawn, the card's name, what was sent. Nothing leaves the page. The counting tools of tools/web-game/phone stand in the very same places.
const Settles = 3, Lasts = 12, Fire = [1286.3, 866.8], Off = 130, Deck = [0.3, 0.02, -1.3];
export const Places = ['cay', 'sea', 'dock', 'fire'], Shown = { cay: 'On the beach', sea: 'At sea', dock: 'On the dock', fire: 'By the fire' };
const wait = (s) => new Promise((r) => setTimeout(r, s * 1000)), around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

async function until(test, seconds) {
  for (let left = seconds; left > 0; left -= 0.1) {
    if (test()) return true;
    await wait(0.1);
  }
  return false;
}

export function helm(v) {
  if (!v?.row || (!v.mine.oar && !v.mine.sheet)) return;
  const { row: d, crossing, keys } = v, home = crossing.home.dockHead, [sx, sz] = crossing.home.seaWay, mark = [home[0] + sx * 14, home[1] + sz * 14], q = d.subarray(3, 7), going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1]));
  const off = (around(Math.atan2(mark[0] - d[0], mark[1] - d[2]) - going) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45)), { oar, sheet } = v.mine;
  for (const [k, on] of [['KeyD', oar && wants - d[16] > 3], ['KeyA', oar && wants - d[16] < -3], ['KeyW', sheet && d[29] - d[17] > 4], ['KeyS', sheet && d[29] - d[17] < -4]]) on ? keys.add(k) : keys.delete(k);
}

export class Through {
  constructor(walk) {
    this.walk = walk;
    this.now = null;
  }

  get voyage() {
    return this.walk.voyage;
  }

  turns(x, z, by) {
    const { state, body } = this.walk, want = around(Math.atan2(x - body.at[0], z - body.at[2]) - state.yaw);
    state.yaw += Math.max(-by, Math.min(by, want));
  }

  stands(x, z, [lx, lz], t) {
    const { body, state } = this.walk;
    body.set(x, undefined, z);
    Object.assign(state, { high: body.at[1], climb: null, wakes: null, rises: null, sat: null, t, want: t, yaw: Math.atan2(lx - x, lz - z), pitch: -0.02 });
    state.keys.clear();
  }

  async goes(name) {
    this.now = null;
    await this[name]();
    this.now = name;
  }

  async cay() {
    this.stands(160, 181.9, [158, 300], 0.5);
  }

  async sea() {
    const { voyage: v } = this, { crossing: c } = v, [cx, cz] = c.told.slice(10, 12), [hx, hz] = c.home.dockHead, far = Math.hypot(cx - hx, cz - hz), x = hx + ((cx - hx) / far) * Off, z = hz + ((cz - hz) / far) * Off;
    this.walk.state.keys.clear();
    this.walk.state.t = this.walk.state.want = 0.5;
    await v.brings();
    v.worker.postMessage({ castOff: true, puts: [x, z, (Math.atan2(hx - x, hz - z) * 180) / Math.PI] });
    await until(() => Math.hypot(v.row[0] - x, v.row[2] - z) < 40, 5);
    v.boards(v.pose.out(Deck), Deck);
    Object.assign(v, { local: [...Deck], climb: null });
    if (!v.works) v.uses();
    await until(() => v.key === 'home-village', 5);
    this.walk.state.yaw = v.pose.yaw;
    this.walk.state.pitch = 0.02;
  }

  async dock() {
    if (this.voyage.key !== 'home-village') await this.sea();
    const { voyage: v } = this, f = v.frames['home-village'], from = f.here(...v.crossing.home.dockHead);
    if (v.on) {
      const at = v.pose.out(v.local);
      v.here.body.set(from[0], undefined, from[1]);
      v.leaves(at);
      v.moors();
    }
    this.stands(...from, Fire, 0.5);
    await until(() => this.walk.life, 20);
  }

  async fire() {
    if (this.voyage.key !== 'home-village' || this.voyage.on) await this.dock();
    this.stands(Fire[0] + 4.5, Fire[1] + 2, Fire, 1);
  }

  step() {
    const { state } = this.walk, { keys } = state;
    if (this.now === 'cay') {
      keys.add('KeyW');
      state.yaw += 0.012;
    } else if (this.now === 'sea') helm(this.voyage);
    else if (this.now === 'dock') {
      keys.add('KeyW');
      this.turns(...Fire, 0.02);
    } else if (this.now === 'fire') state.yaw += 0.006;
  }
}

const Cover = /,? or similar$/i;

export const named = (card) => card.replace(Cover, '').replace(/^ANGLE \((.*)\)$/, '$1').replace(/\(0x[^)]*\)?|Direct3D.*|OpenGL ES.*|,? ?Unspecified Version/g, '').replace(/[^\w .()+-]/g, '').replace(/\s+/g, ' ').trim().slice(0, 48).trim() + (Cover.test(card) ? ' or similar' : '');

const Browsers = [[/Edg(?:A|iOS)?\/(\d+)/, 'Edge'], [/OPR\/(\d+)/, 'Opera'], [/SamsungBrowser\/(\d+)/, 'Samsung'], [/(?:Firefox|FxiOS)\/(\d+)/, 'Firefox'], [/(?:Chrome|CriOS)\/(\d+)/, 'Chrome'], [/Version\/(\d+(?:\.\d+)?).*Safari/, 'Safari']];

export function browserOf(agent) {
  for (const [like, name] of Browsers) {
    const is = like.exec(agent);
    if (is) return `${name} ${is[1]}`;
  }
  return 'another browser';
}

export function lineOf({ rates, size, card, sent, screen, measure = '', browser }) {
  return `Boat speed: ${Places.map((p) => `${p} ${rates[p].map((v) => Math.round(v)).join('/')}`).join(', ')}; ${size.join('x')} of ${screen.join('x')}${measure ? ` (${measure})` : ''}; ${named(card)}; ${browser}; ${(sent / 1e6).toFixed(1)} MB`;
}

export function rateOf(took) {
  const all = took.reduce((a, b) => a + b, 0), sorted = [...took].sort((a, b) => b - a), slow = sorted.slice(0, Math.max(1, Math.round(took.length / 20)));
  return [(took.length * 1000) / all, (slow.length * 1000) / slow.reduce((a, b) => a + b, 0)];
}

export const cardOf = (gl) => {
  const more = gl.getExtension('WEBGL_debug_renderer_info');
  return String(gl.getParameter(more ? more.UNMASKED_RENDERER_WEBGL : gl.RENDERER));
};

const asked = globalThis.window?.walkSite ? '' : (globalThis.location?.hash ?? '');
if (asked.endsWith('#speed') && !asked.includes(',')) history.replaceState(null, '', '#the-cay,crossing,speed');
if (asked.endsWith('speed')) addEventListener('load', () => runs().catch(console.error));

const css = 'position:fixed;left:5%;right:5%;top:18%;z-index:99;background:#f4ead6;color:#2b241b;font:16px/1.4 system-ui,sans-serif;padding:16px;border-radius:10px;';

function shows(line) {
  const box = document.body.appendChild(document.createElement('section')), said = document.createElement('p'), copy = document.createElement('button');
  box.id = 'speed';
  box.style.cssText = css;
  said.textContent = line;
  said.style.cssText = 'margin:0 0 12px;user-select:all;-webkit-user-select:all;overflow-wrap:anywhere';
  copy.textContent = 'Copy this line';
  copy.style.cssText = 'font:inherit;padding:10px 16px;background:#2b241b;color:#f4ead6;border:0;border-radius:8px';
  copy.addEventListener('click', () => navigator.clipboard?.writeText(line).then(() => (copy.textContent = 'Copied'), () => getSelection().selectAllChildren(said)));
  box.append(said, copy);
  return box;
}

function tells(place, k) {
  const said = document.getElementById('speed-at') ?? document.body.appendChild(Object.assign(document.createElement('p'), { id: 'speed-at' }));
  said.style.cssText = 'position:fixed;left:0;right:0;top:calc(14px + env(safe-area-inset-top));z-index:98;margin:0;text-align:center;color:#fff;text-shadow:0 1px 4px #000c;font:17px/1.4 Georgia,serif;pointer-events:none';
  said.textContent = `${Shown[place]}: ${k + 1} of ${Places.length}. It goes by itself.`;
}

export async function runs(seconds = Lasts, settles = Settles) {
  await until(() => window.walk?.state.walking && window.walk.voyage?.row && window.walk.life !== undefined, 120);
  const { walk } = window, through = new Through(walk), rates = {}, took = [];
  let last = 0, on = true;
  const each = (now) => {
    const { drawn: at } = walk.drawn.measure;
    if (at !== last) {
      if (last && at > last) took.push(at - last);
      last = at;
    }
    through.step();
    if (on) requestAnimationFrame(each);
  };
  requestAnimationFrame(each);
  for (const [k, p] of Places.entries()) {
    tells(p, k);
    await through.goes(p);
    await wait(settles);
    took.length = 0;
    await wait(seconds);
    rates[p] = rateOf(took);
  }
  on = false;
  document.getElementById('speed-at').remove();
  walk.state.keys.clear();
  const { drawn } = walk, sent = performance.getEntriesByType('resource').reduce((n, r) => n + (r.encodedBodySize || r.decodedBodySize || 0), 0), line = lineOf({ rates, size: [drawn.canvas.width, drawn.canvas.height], screen: [innerWidth, innerHeight].map((v) => Math.round(v * devicePixelRatio)), card: cardOf(drawn.gl), sent, measure: drawn.measure?.says(), browser: browserOf(navigator.userAgent) });
  return { line, box: shows(line) };
}
