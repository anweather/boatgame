// The city under the sea's page: fetches the quarter, lets one swim in it by keys and mouse or by two thumbs, says who lives where one goes in, and turns the hour. window.deep holds it all for the tools that take its pictures.
import { fetched } from './deep.js';
import { Drawing } from './draw.js';
import { Lives } from './lives.js';
import { Heard } from './ear/heard.js';
import { Folk } from './reef.js';
import { Swimmer } from './swim.js';
import { Voice } from './voice.js';

class Hums extends Voice {
  bed() {}
}

const by = (id) => document.getElementById(id), phone = matchMedia('(pointer: coarse)').matches, debug = location.hash.includes('debug');
const state = { yaw: 2.2, pitch: -0.42, keys: new Set(), pushed: { ahead: 0, side: 0, up: 0 }, held: null, time: 0, frames: 0 };

function says(text, long = 5) {
  if (by('said').textContent === text && by('said').classList.contains('on')) return;
  by('said').textContent = text;
  by('said').classList.add('on');
  clearTimeout(says.until);
  says.until = setTimeout(() => by('said').classList.remove('on'), long * 1000);
}

function listens(canvas) {
  addEventListener('keydown', (e) => {
    state.keys.add(e.code);
    if (e.code === 'Space') e.preventDefault();
  });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => state.keys.clear());
  const looks = (x, y, k) => {
    state.yaw += x * k;
    state.pitch = Math.max(-1.5, Math.min(1.5, state.pitch - y * k));
  };
  canvas.addEventListener('click', () => !phone && canvas.requestPointerLock?.()?.catch?.(() => {}));
  addEventListener('mousemove', (e) => (document.pointerLockElement === canvas || (e.buttons & 1 && e.target === canvas)) && looks(e.movementX, e.movementY, 0.0024));
  const thumbs = new Map();
  canvas.addEventListener('pointerdown', (e) => e.pointerType === 'touch' && thumbs.set(e.pointerId, { x: e.clientX, y: e.clientY, from: [e.clientX, e.clientY], moves: e.clientX < innerWidth * 0.45 }));
  canvas.addEventListener('pointermove', (e) => {
    const t = thumbs.get(e.pointerId);
    if (!t) return;
    if (t.moves) Object.assign(state.pushed, { side: Math.max(-1, Math.min(1, (e.clientX - t.from[0]) / 55)), ahead: Math.max(-1, Math.min(1, (t.from[1] - e.clientY) / 55)) });
    else looks(e.clientX - t.x, e.clientY - t.y, 0.0052);
    Object.assign(t, { x: e.clientX, y: e.clientY });
  });
  for (const k of ['pointerup', 'pointercancel']) canvas.addEventListener(k, (e) => {
    if (thumbs.get(e.pointerId)?.moves) Object.assign(state.pushed, { side: 0, ahead: 0 });
    thumbs.delete(e.pointerId);
  });
}

const wished = () => {
  const k = (...n) => (n.some((c) => state.keys.has(c)) ? 1 : 0);
  return { ahead: k('KeyW', 'ArrowUp') - k('KeyS', 'ArrowDown') + state.pushed.ahead, side: k('KeyD', 'ArrowRight') - k('KeyA', 'ArrowLeft') + state.pushed.side, up: k('Space'), hurry: phone || k('ShiftLeft', 'ShiftRight') > 0, yaw: state.yaw, pitch: state.pitch };
};

async function begins() {
  const { parts } = await (await fetch('deep.json')).json(), [deep, folk, lines] = await Promise.all([fetched('deep', parts, (s) => (by('share').firstChild.style.width = `${s * 100}%`)), Folk.fetched('people/'), fetch('lines.json').then((r) => r.json())]), voice = new Hums(), said = new Map();
  const canvas = by('view'), drawn = new Drawing(canvas, deep, folk, { phone }), lives = new Lives(deep, folk), body = new Swimmer(deep.solid, [30, -4.2, deep.facts.edge[134] + 14]), heard = new Heard(deep, 'ear/');
  for (const k of ['pointerdown', 'keydown']) addEventListener(k, () => (heard.begins(), voice.begun()));
  drawn.hour(0);
  Object.assign(window, { deep: { deep, drawn, lives, body, state, heard } });
  by('hour').addEventListener('input', (e) => (drawn.hour(Number(e.target.value)), (heard.hour = 12 + 9 * Number(e.target.value))));
  listens(canvas);
  let was = performance.now(), slow = 16, home = null, line = -1;
  const frame = (now) => {
    const dt = Math.min(0.05, (now - was) / 1000);
    slow += (now - was - slow) * 0.05;
    was = now;
    if (state.stopped) return void requestAnimationFrame(frame);
    state.time += dt;
    let eye = body.at, way;
    if (state.held) ({ eye, way } = state.held);
    else {
      body.step(dt, wished());
      const c = Math.cos(state.pitch);
      way = [Math.sin(state.yaw) * c, Math.sin(state.pitch), Math.cos(state.yaw) * c];
      const at = deep.solid.within(eye);
      if (at && at !== home) says(at.who[0].toUpperCase() + at.who.slice(1) + '.');
      home = at;
      const on = body.run.off < 1.6 ? body.run.line : -1;
      if (on >= 0 && on !== line && !at) says(`This current is ${deep.solid.lines[on].name}.`);
      if (on >= 0) line = on;
      heard.step(eye, state.yaw, state.time, body.dry);
      const met = lives.meets(eye, dt), all = met && lines[met.name]?.says;
      if (all) {
        const n = said.get(met.name) ?? 0, [feeling, text] = all[n % all.length];
        said.set(met.name, n + 1);
        met.mood.feels(feeling);
        says(text, 7);
        voice.hums(met.name === 'grower' ? 'stout' : met.b.voice || 'man', feeling, 0.8).catch(() => {});
      }
    }
    drawn.frame({ eye, way, fov: state.held?.fov ?? (innerHeight > innerWidth ? 88 : 74), time: state.held?.time ?? state.time, dt, souls: lives.people(state.time, dt, eye, phone ? 18 : 60), fish: lives.fish(state.time), drift: (...a) => lives.drift(...a), held: Boolean(state.held) });
    state.frames++;
    if (!state.held && !phone && slow > 30 && drawn.share > 0.7 && state.frames % 90 === 0) drawn.share *= 0.85;
    if (debug) by('debug').textContent = `${slow.toFixed(1)} ms  ${Math.round(drawn.counted.triangles).toLocaleString('en')} triangles  ${drawn.counted.draws} draws  ${eye.map((v) => v.toFixed(1)).join(' ')}`;
    if (state.frames === 1) by('wait').classList.add('off');
    requestAnimationFrame(frame);
  };
  requestAnimationFrame(frame);
}

begins().catch((e) => {
  by('line').textContent = `That did not work: ${e.message}`;
  console.error(e.stack ?? e.message);
});
