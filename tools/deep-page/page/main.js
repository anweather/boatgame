// The city under the sea's page: fetches the quarter, lets one down to it in a bell, lets one swim in it by keys and mouse or by two thumbs, says who lives where one goes in, and lets the day go by. window.deep holds it all for the tools that take its pictures.
import { Breath } from './breath.js';
import { fetched } from './deep.js';
import { Drawing } from './draw.js';
import { burns, named, passes } from './hours.js';
import { Lives } from './lives.js';
import { Ride } from './ride.js';
import { Heard } from './ear/heard.js';
import { Folk, Person } from './reef.js';
import { Rescue } from './rescue.js';
import { Swimmer } from './swim.js';
import { Voice } from './voice.js';

class Hums extends Voice {
  bed() {}
}

const by = (id) => document.getElementById(id), phone = matchMedia('(pointer: coarse)').matches, debug = location.hash.includes('debug');
const state = { yaw: 2.25, pitch: -0.98, h: -0.1, keys: new Set(), pushed: { ahead: 0, side: 0, up: 0 }, held: null, time: 0, frames: 0 };

function says(text, long = 5) {
  if (by('said').textContent === text && by('said').classList.contains('on')) return;
  by('said').textContent = text;
  by('said').classList.add('on');
  clearTimeout(says.until);
  says.until = setTimeout(() => by('said').classList.remove('on'), long * 1000);
}

const Told = ['You had none left. I had plenty to spare.', 'Next time, look at your bubbles. They know first.', 'We take turns bringing you. Today it was mine.'];

export function led(folk, helper, own, rescue, eye, time, dt) {
  const w = rescue.way, right = [w[2], 0, -w[0]].map((v) => v / (Math.hypot(w[0], w[2]) || 1)), wrist = [0, 1, 2].map((i) => eye[i] + w[i] * 0.76 + right[i] * 0.12 - (i === 1 ? 0.33 : 0)), laid = (p, bone, to, from = null) => {
    Object.assign(p, { yaw: Math.atan2(w[0], w[2]), tilt: -Math.asin(Math.max(-1, Math.min(1, w[1]))) * 0.8, at: p.at });
    p.yaw += from ? 0.34 : 0;
    p.goes(dt);
    const hand = p.place(bone, [0, -0.02, 0]), k = rescue.near;
    const want = from ? from.map((v, i) => v + (to[i] - v) * k) : to;
    p.at = p.at.map((v, i) => v + want[i] - hand[i]);
    p.goes(0);
    p.level = 0;
  };
  helper.does(rescue.near < 0.96 ? 'swimming' : 'leading by the wrist', { eases: 0.4 });
  helper.look = eye;
  laid(helper, 17, wrist.map((v, i) => v - w[i] * 0.04), rescue.from);
  own.does('led by the wrist');
  laid(own, 20, wrist);
  return [helper, own.headless()];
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
    if (state.third?.raises(y * k * 0.7)) return;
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
  const { parts } = await (await fetch('deep.json')).json(), [deep, folk, lines, own] = await Promise.all([fetched('deep', parts, (s) => (by('share').firstChild.style.width = `${s * 100}%`)), Folk.fetched('people/'), fetch('lines.json').then((r) => r.json()), fetch('says.json').then((r) => r.json())]), voice = new Hums(), said = new Map();
  const canvas = by('view'), drawn = new Drawing(canvas, deep, folk, { phone }), lives = new Lives(deep, folk), played = document.documentElement.dataset.begins === 'child', ride = new Ride(deep, played || location.hash.includes('down') ? 99 : 0), body = new Swimmer(deep.solid, ride.seat), breath = new Breath(), helper = new Person(folk, 'gossip-long', { off: 1 }), own_ = new Person(folk, 'ours', { off: 2 }), heard = new Heard(deep, 'ear/');
  for (const k of ['pointerdown', 'keydown']) addEventListener(k, () => (heard.begins(), voice.begun()));
  drawn.hour(state.h);
  drawn.timed = debug;
  by('hour').value = state.h;
  Object.assign(window, { deep: { deep, drawn, lives, body, state, ride, burns, heard, breath, Rescue, led, folk, helper, own: own_ } });
  by('hour').addEventListener('input', (e) => drawn.hour((state.h = Number(e.target.value))));
  if (played) {
    const { ThirdNotePlayed } = await import('./third/begins.js');
    state.third = new ThirdNotePlayed({ deep, folk, lives, body, state, heard, canvas, drawn });
    heard.kept.first = -99;
    heard.kept.at = [0, 0, 0];
    setTimeout(() => says(phone ? 'Tap on the right, then hold: a hand on your breastbone, and you hum. Look up for high, down for low.' : 'Hold the mouse button: a hand on your breastbone, and you hum. Look up for high, down for low.', 16), 1500);
  }
  listens(canvas);
  lives.air = (p) => drawn.airAt(p);
  let was = performance.now(), slow = 16, home = null, line = -1, rescue = null, brought = 0, extra = [];
  const frame = (now) => {
    const dt = Math.max(0, Math.min(0.05, (now - was) / 1000));
    slow += (now - was - slow) * 0.05;
    was = now;
    if (state.stopped) return void requestAnimationFrame(frame);
    state.time += dt;
    if (!state.held) state.h = passes(state.h, dt);
    drawn.hour(state.h, true);
    heard.hour = 12 + 12 * state.h;
    if (state.frames % 40 === 0) {
      by('hour').value = state.h;
      by('named').textContent = named(state.h);
    }
    const sat = !ride.done;
    ride.goes(dt);
    if (sat && ride.done) says('The rope has stopped. Dive, and come out under the rim.', 9);
    let eye = body.at, way;
    extra = [];
    if (state.held) ({ eye, way } = state.held);
    else {
      const wish = wished();
      if (rescue) {
        rescue.step(dt);
        rescue.eye.forEach((v, i) => (body.at[i] = v));
        body.going = [0, 0, 0];
        body.run = { off: 9, line: 0 };
        body.dry = null;
        extra = led(folk, helper, own_, rescue, eye, state.time, dt);
        if (rescue.done) {
          rescue = null;
          body.dry = deep.solid.bell(eye) ?? null;
          breath.left = 0.08;
          says(Told[brought++ % Told.length], 8);
        }
      } else if (ride.done) body.step(dt, wish);
      else {
        ride.seat.forEach((v, i) => (body.at[i] = v));
        body.run = { off: 9, line: 0 };
        body.dry = deep.solid.diving.skin;
      }
      breath.step(dt, { air: Boolean(body.dry) || (!rescue && eye[1] > -0.55), stroke: Math.hypot(wish.ahead, wish.side, wish.up), hurry: wish.hurry, mouth: [eye[0] + Math.sin(state.yaw) * 0.25, eye[1] - 0.12, eye[2] + Math.cos(state.yaw) * 0.25], time: state.time });
      breath.helped = Boolean(rescue?.holds);
      if (breath.gone && !rescue) rescue = new Rescue(deep.solid, eye, state.yaw);
      const c = Math.cos(state.pitch);
      way = [Math.sin(state.yaw) * c, Math.sin(state.pitch), Math.cos(state.yaw) * c];
      const at = deep.solid.within(eye);
      if (at && at !== home) says(at.who[0].toUpperCase() + at.who.slice(1) + '.');
      home = at;
      const on = body.run.off < 1.6 ? body.run.line : -1;
      if (on >= 0 && on !== line && !at) says(`This current is ${deep.solid.lines[on].name}.`);
      if (on >= 0) line = on;
      heard.hour = 12 + 12 * state.h;
      heard.step(eye, state.yaw, state.time, body.dry, breath.last);
      state.third?.step(dt, eye);
      const met = rescue || state.third?.busy(eye) ? null : lives.meets(eye, dt), all = met && (met.says ?? own[met.pose] ?? lines[met.name]?.says);
      if (all) {
        const n = said.get(met.pose + met.name) ?? 0, [feeling, text] = all[n % all.length];
        said.set(met.pose + met.name, n + 1);
        met.mood.feels(feeling);
        says(text, 7);
        voice.hums(met.name === 'grower' ? 'stout' : met.b.voice || 'man', feeling, 0.8).catch(() => {});
      }
    }
    const held = Boolean(state.held), souls = [...lives.people(state.time, dt, eye, phone ? 18 : drawn.eased ? 32 : 46, state.h, way), ...extra];
    const { third } = state;
    if (third) {
      souls.push(...third.seen.people(dt, eye, state.yaw, way));
      third.seen.town(souls);
    }
    drawn.frame({ eye, way, fov: state.held?.fov ?? (innerHeight > innerWidth ? 88 : 74), time: state.held?.time ?? state.time, dt, souls, breath: held ? 1 : breath.sight, pale: held ? 0 : breath.last, feed: burns(state.h), handed: lives.handed(souls), own: third?.seen.things(), foam: (data, eye) => {
        const n = lives.foam(data, eye, state.time, deep.solid.diving, ride.t, breath);
        return third ? third.seen.bubbles(data, n, eye, way, state.time) : n;
      }, fish: lives.fish(state.time), drift: (...a) => lives.drift(...a), held, clear: ride.milky });
    state.frames++;
    if (!state.held && slow > 31 && now > (state.eases ??= now + 5000)) {
      drawn.eases();
      state.eases = now + 3000;
    }
    if (debug) by('debug').textContent = `${slow.toFixed(1)} ms a picture  ${drawn.card ? `${drawn.card.toFixed(1)} ms of it the card  ` : ''}eased ${drawn.eased}  ${Math.round(drawn.counted.triangles).toLocaleString('en')} triangles  ${drawn.counted.draws} draws  shade ${Math.round((drawn.counted.shade ?? 0) / 1000)}k  ${eye.map((v) => v.toFixed(1)).join(' ')}`;
    if (state.frames === 1) by('wait').classList.add('off');
    requestAnimationFrame(frame);
  };
  requestAnimationFrame(frame);
}

begins().catch((e) => {
  by('line').textContent = `That did not work: ${e.message}`;
  console.error(e.stack ?? e.message);
});
