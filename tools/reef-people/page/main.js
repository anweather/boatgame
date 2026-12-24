// The page of the people of the reef: eight of them in blue water, the meeting under a bell of air, and the four ideas they were picked from. One goes up to somebody by touching them, turns round them by dragging, asks a feeling of their skin, hears their hum and what they say in our letters; and can try to read them with no words.
import { ByFeeling } from './moves.js';
import { Person } from './reef.js';
import { Feelings } from './skin.js';
import { Stage } from './stage.js';
import { Voice } from './voice.js';

const $ = (id) => document.getElementById(id), canvas = $('sea'), voice = new Voice(), Named = { calm: 'calm', glad: 'glad', afraid: 'afraid', angry: 'angry', joke: 'a joke' };
const small = Math.min(screen.width, screen.height) < 700, Moves = ['greeting', 'swimming', 'turning', 'darting', 'upside down, not noticing', 'carrying a load', 'sitting in a current', 'sleeping, tied to a kelp', 'walking', 'hailing, standing', 'pointing the way, standing', 'shrugging, standing'];
const near = (a, b) => ((((b - a + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI;

const Scenes = {
  people: {
    from: [0.1, 1.35, 6.6], to: [0.1, 0.85, -0.6], deepness: 0.12, floor: -0.95, fov: 46,
    who: [
      { name: 'gossip-round', at: [-0.95, 0.02, 0.45], yaw: 0.65, act: 'speaking', with: 1 }, { name: 'gossip-long', at: [0.05, 0.05, 0.1], yaw: -0.75, act: 'listening', with: 0 },
      { name: 'herder', at: [2.0, 0.22, -0.5], yaw: -0.3 }, { name: 'child', at: [-1.95, 0.80, 0.75], yaw: 0.3, act: 'upside down, not noticing', with: 4 },
      { name: 'elder', at: [-3.1, 0.14, -0.5], yaw: 0.85, with: 3 }, { name: 'deepling', at: [3.35, -0.30, -1.5], yaw: -0.5 },
      { name: 'grower', at: [1.2, 0.0, -2.5], yaw: -0.2 }, { name: 'father', at: [-1.35, 0.25, -2.0], yaw: 0.2, act: 'holding a child', holds: 'small' },
    ],
    things: [{ name: 'ledge', at: [-3.5, -0.30, -1.5] }, { name: 'kelp', at: [-4.4, -0.95, -2.6] }, { name: 'kelp', at: [-5.0, -0.95, -1.5], size: 0.9, yaw: 1 }, { name: 'kelp', at: [4.6, -0.95, -3.6], yaw: 2 }, { name: 'kelp', at: [5.2, -0.95, -2.9], size: 1.1, yaw: 3 }, { name: 'kelp', at: [2.9, -0.95, -5.0], size: 1.05, yaw: 4 }],
    herd: true,
  },
  bell: {
    from: [0.55, 1.35, 4.9], to: [0.0, 1.42, 0], deepness: 0.78, floor: -0.95, fov: 42, warmth: 1,
    who: [
      { name: 'ours', at: [0.42, 0, -0.05], yaw: -1.25, act: 'holding up a fire' }, { name: 'keeper', at: [-0.38, -0.14, 0.42], yaw: 1.5, act: 'treading, head in the air', feeling: 'glad' },
      { name: 'deepling', at: [-0.02, -0.16, -0.74], yaw: 0.25, act: 'treading, head in the air', feeling: 'calm' }, { name: 'child', at: [-1.95, 0.42, 0.75], yaw: 1.4, act: 'hanging still', feeling: 'afraid', holds: false }, { name: 'elder', at: [2.05, -0.10, 0.35], yaw: -1.35, act: 'hanging still' },
    ],
    things: [{ name: 'bellFrame', at: [0, 0, 0], yaw: 0.36 }, { name: 'bellSkin', at: [0, 0, 0] }, { name: 'bellWater', at: [0, 0, 0] }, { name: 'ledge', at: [0.42, 0.02, -0.05], size: 0.8 }, { name: 'kelp', at: [-3.4, -0.95, -2.4] }, { name: 'kelp', at: [3.8, -0.95, -2.9], yaw: 2 }],
  },
  ideas: {
    from: [0, 1.25, 6.0], to: [0, 0.85, 0], deepness: 0.1, floor: -0.95, fov: 42,
    who: [['idea-a', 2.1], ['idea-b', 1.05], ['ours', 0], ['idea-c', -1.05], ['idea-d', -2.1]].map(([name, x]) => ({ name, at: [x, name === 'ours' ? 0 : 0.05, 0], yaw: 0, act: name === 'ours' ? 'standing easy' : 'hanging still' })),
    things: [{ name: 'ledge', at: [0, 0.02, 0] }],
  },
};

let stage, lines, scene, people = [], focus = -1, orbit = [0, 0.02, 3], eye = [0, 1.3, 7], to = [0, 1, 0], fov = 46, move = 0, said = null, quiz = null, last = 0;
const line = new Map(), held = new Map();

function set(name) {
  scene = { key: name, ...Scenes[name] };
  people = scene.who.map((w, i) => {
    const p = new Person(stage.folk, w.name, { off: i * 1.7 + 0.4 });
    Object.assign(p, { at: [...w.at], home: [...w.at], yaw: w.yaw, faces: w.yaw, own: w, rests: w.act ?? 'hanging still', holds: w.holds !== false });
    if (p.b.ours) p.level = 0;
    p.act = p.rests;
    p.mood.feels(w.feeling ?? 'calm');
    p.usual = w.feeling ?? 'calm';
    return p;
  });
  scene.who.forEach((w, i) => w.holds && typeof w.holds === 'string' && (() => {
    const c = new Person(stage.folk, w.holds, { off: 3 });
    Object.assign(c, { act: 'held, as a child', rests: 'held, as a child', carried: people[i], own: { name: w.holds }, home: [0, 0, 0], faces: 0, usual: 'calm' });
    people.push(c);
  })());
  Object.assign(stage, { deepness: scene.deepness, floorAt: scene.floor, warmth: scene.warmth ?? 0 });
  stage.props.list = scene.things.map((t) => ({ ...t }));
  stage.props.flame = scene.warmth ? 1.5 : 0;
  document.querySelectorAll('#scenes button').forEach((b) => b.classList.toggle('on', b.dataset.scene === name));
  goes(-1);
  [eye, to, fov] = [[...scene.from], [...scene.to], scene.fov];
}

function goes(i) {
  hush();
  quizzed(null);
  const was = people[focus];
  if (was) settles(was);
  focus = i;
  const p = people[i];
  $('before').hidden = $('after').hidden = false;
  $('feelings').hidden = $('say').hidden = $('move').hidden = $('read').hidden = !p || !!p.b.ours;
  if (!p) return ($('who').textContent = { people: 'Touch somebody to go up to them.', bell: 'They bring you air. You bring them fire, which they have only heard of.', ideas: 'What they might have been: nearly us, legs and a crest, nearer a fish, truly strange.' }[scene.key]);
  orbit = [0, 0.02, innerHeight > innerWidth ? 3.6 : 3.0];
  $('who').textContent = p.b.ours ? 'One of ours.' : lines[p.name] ? `${p.b.called} ${lines[p.name].who}.` : p.b.called;
  marks(p);
  if (!p.b.ours && !p.own.sits && !p.carried && !(p.own.with < 2) && scene.key === 'people' && p.rests !== 'holding a child') {
    p.does('greeting', { eases: 0.6 });
    p.mood.feels('glad');
    p.until = 3.4;
  }
  if (lines[p.name]) setTimeout(() => people[focus] === p && !said && !quiz && speaks(p), 1500);
}

function settles(p) {
  p.does(p.rests);
  p.mood.feels(p.usual);
  p.until = 0;
  p.moved = null;
}

const marks = (p) => document.querySelectorAll('#feelings button').forEach((b) => b.classList.toggle('on', !quiz && b.dataset.feeling === p?.mood.feeling));
const throat = (p) => (p.name === 'grower' ? 'stout' : p.b.voice || 'man');

function hum(p, feeling) {
  const d = p.head_ ?? p.at, x = d[0] - stage.eye[0], z = d[2] - stage.eye[2], far = Math.hypot(x, z), r = stage.seen?.r ?? [1, 0, 0];
  p.hums = 2.6;
  voice.hums(throat(p), feeling, Math.min(1, 2.6 / (1 + far * 0.5)) * 0.8, (x * r[0] + z * r[2]) / (far || 1)).then((s) => s && (p.hums = Math.max(0.5, s - 0.5))).catch(() => {});
}

function speaks(p) {
  const all = lines[p.name]?.says;
  if (!all) return hum(p, p.mood.feeling);
  const k = line.get(p.name) ?? 0, [feeling, text] = all[k % all.length];
  line.set(p.name, k + 1);
  p.mood.feels(feeling);
  p.until = 0;
  if (!p.own.sits && !p.carried && p.rests !== 'holding a child' && p.act !== p.rests) p.does(p.rests);
  marks(p);
  hum(p, feeling);
  const box = $('words');
  box.replaceChildren(...text.split(' ').flatMap((w) => [Object.assign(document.createElement('span'), { textContent: w }), ' ']));
  said = { p, t: 0, words: [...box.children], lasts: text.split(' ').length * 0.30 + 4.2 };
}

function hush() {
  said = null;
  $('words').replaceChildren();
}

function quizzed(on) {
  quiz = on;
  $('asked').hidden = !on;
  $('read').textContent = on ? 'Enough' : 'Can you read them?';
}

function asks() {
  const p = people[focus], were = quiz?.is, all = Feelings.filter((f) => f !== were);
  quizzed({ is: all[Math.floor(Math.random() * all.length)], right: quiz?.right ?? 0, asked: quiz?.asked ?? 0 });
  p.mood.feels(quiz.is);
  p.does(p.own.sits || p.carried || p.rests === 'holding a child' ? p.rests : 'hanging still');
  hum(p, quiz.is);
  $('question').textContent = `What does ${p.b.called} feel?${quiz.asked ? ` You have read ${quiz.right} of ${quiz.asked}.` : ''}`;
  marks(null);
}

function felt(feeling) {
  const p = people[focus];
  if (!p) return;
  if (quiz) {
    if (quiz.told) return;
    const right = feeling === quiz.is;
    quiz.asked++;
    quiz.right += right ? 1 : 0;
    quiz.told = true;
    $('question').textContent = right ? 'Yes.' : `No: ${Named[quiz.is]}.`;
    if (!p.own.sits && !p.carried && p.rests !== 'holding a child') p.does(ByFeeling[quiz.is]);
    const mine = quiz;
    setTimeout(() => quiz === mine && asks(), 2600);
    return;
  }
  hush();
  p.until = 0;
  p.mood.feels(feeling);
  if (!p.own.sits && !p.carried && p.rests !== 'holding a child' && scene.key !== 'bell') p.does(feeling === 'calm' ? p.rests : ByFeeling[feeling]);
  hum(p, feeling);
  marks(p);
}

function moves(p) {
  hush();
  p.until = 0;
  p.mood.feels('calm');
  const act = Moves[move++ % Moves.length];
  p.moved = act;
  p.does(act, { eases: 0.9 });
  $('who').textContent = `${p.b.called}, ${act.replace(', standing', '')}.`;
  marks(p);
}

function step(p, dt, i) {
  const own = p.own, on = i === focus;
  if (p.until > 0 && (p.until -= dt) <= 0) settles(p);
  if (p.carried) {
    const c = p.carried, h = c.body.child;
    if (h) {
      const s = Math.sin(c.yaw), k = Math.cos(c.yaw);
      p.at = [h.at[0] * k + h.at[2] * s, h.at[1] - 0.42 + c.body.hips[1], -h.at[0] * s + h.at[2] * k].map((v, n) => v + c.at[n]);
      p.yaw = c.yaw + h.yaw;
    }
  } else {
    let want = own.yaw, at = p.home;
    if (on && !own.sits && scene.key === 'people') want = Math.atan2(stage.eye[0] - p.at[0], stage.eye[2] - p.at[2]) * (orbit[3] ? 0 : 1) + (orbit[3] ? p.faces : 0);
    if (on && !orbit[3]) p.faces = want;
    const swims = p.moved && ['swimming', 'turning', 'darting'].includes(p.moved);
    if (swims) {
      p.round = (p.round ?? 0) + dt * { swimming: 0.55, turning: 1.1, darting: 1.7 }[p.moved];
      const r = p.moved === 'turning' ? 0.7 : 1.5;
      at = [p.home[0] + Math.sin(p.round) * r, p.home[1] + 0.9 + 0.12 * Math.sin(p.round * 2), p.home[2] + (Math.cos(p.round) - 1) * r];
      want = p.round + Math.PI / 2;
    }
    p.yaw += near(p.yaw, want) * (1 - Math.exp(-dt * (swims ? 6 : 2.2)));
    const was = p.at;
    p.at = p.at.map((v, k) => v + (at[k] - v) * (1 - Math.exp(-dt * (swims ? 5 : 1.6))));
    p.flow = p.flow.map((v, k) => v + ((k === 0 ? 0.10 * Math.sin(stage.clock * 0.35) : 0) - Math.max(-1.6, Math.min(1.6, (p.at[k] - was[k]) / Math.max(dt, 1e-3))) * 0.55 - v) * (1 - Math.exp(-dt * 4)));
  }
  const other = own.with !== undefined && !on ? people[own.with] : null;
  p.look = on || (!other && Math.sin(stage.clock * 0.31 + p.off * 2) > -0.2) ? stage.eye : other?.head_ ?? null;
  if (scene.key === 'bell' && !on) p.look = i === 0 ? people[1].head_ ?? null : stage.fireAt;
  p.hums = Math.max(0, (p.hums ?? 0) - dt);
  p.mouth += ((p.hums > 0 ? 0.10 + 0.26 * Math.abs(Math.sin(p.clock * 7.1) * Math.sin(p.clock * 3.3)) : 0) - p.mouth) * (1 - Math.exp(-dt * 16));
  p.goes(dt);
  p.head_ = p.place(22, [0, 0.08, 0.06]);
}

function herd(t) {
  return Array.from({ length: 16 }, (_, i) => {
    const a = t * (0.34 + 0.02 * Math.sin(i)) + i * 0.37 + 0.5 * Math.sin(i * 7), r = 1.7 + 0.55 * Math.sin(i * 3.1) + 0.2 * Math.sin(t * 0.5 + i);
    return { name: 'fish', at: [2.6 + Math.sin(a) * r, 1.95 + 0.5 * Math.sin(i * 2.3) + 0.12 * Math.sin(t * 0.8 + i), -2.6 + Math.cos(a) * r], yaw: a + Math.PI / 2, size: 0.6 + 0.35 * Math.abs(Math.sin(i * 5.7)) };
  });
}

function camera(dt) {
  const p = people[focus], k = 1 - Math.exp(-dt * 3.2);
  let wantEye = scene.from, wantTo = scene.to, wantFov = scene.fov * (innerHeight > innerWidth ? 1.32 : 1);
  if (p) {
    const mid = p.place(12), h = p.head_ ?? p.at, tall = p.b.height, c = [mid[0], (p.at[1] + tall * 0.56 + mid[1]) / 2, mid[2]], u = Math.min(1, Math.max(0, (2.0 - orbit[2]) / 1.2)), aim = c.map((v, i) => v + (h[i] - v) * u);
    if (!orbit[3]) orbit[4] = Math.atan2(scene.from[0] - p.home[0], scene.from[2] - p.home[2]);
    const a = orbit[4] + orbit[0];
    wantTo = aim;
    wantEye = [aim[0] + Math.sin(a) * Math.cos(orbit[1]) * orbit[2], Math.max(scene.floor + 0.25, aim[1] + Math.sin(orbit[1]) * orbit[2]), aim[2] + Math.cos(a) * Math.cos(orbit[1]) * orbit[2]];
    wantFov = 42;
  } else {
    const s = Math.sin(stage.clock * 0.13) * 0.35 + orbit[0], off = innerHeight > innerWidth ? 1.45 : 1, dx = (scene.from[0] - scene.to[0]) * off, dz = (scene.from[2] - scene.to[2]) * off;
    wantEye = [scene.to[0] + dx * Math.cos(s) + dz * Math.sin(s), Math.max(scene.floor + 0.3, scene.from[1] + orbit[1] * 5), scene.to[2] - dx * Math.sin(s) + dz * Math.cos(s)];
  }
  eye = eye.map((v, i) => v + (wantEye[i] - v) * k);
  to = to.map((v, i) => v + (wantTo[i] - v) * k);
  fov += (wantFov - fov) * k;
  stage.looksAt(eye, to, fov);
}

function letters(dt) {
  if (!said) return;
  said.t += dt;
  said.words.forEach((w, i) => w.classList.toggle('on', said.t > 0.25 + i * 0.21));
  const box = $('words'), h = said.p.head_, v = stage.seen.seen, turned = h[1] < said.p.place(1)[1] - 0.1, up = h[1] + (turned ? -0.24 : 0.26), w = v[3] * h[0] + v[7] * up + v[11] * h[2] + v[15];
  if (said.t > said.lasts) return hush();
  const x = ((v[0] * h[0] + v[4] * up + v[8] * h[2] + v[12]) / w * 0.5 + 0.5) * innerWidth, y = (0.5 - (v[1] * h[0] + v[5] * up + v[9] * h[2] + v[13]) / w * 0.5) * innerHeight, r = box.getBoundingClientRect();
  const place = [Math.max(10, Math.min(innerWidth - r.width - 10, x - r.width / 2)), Math.max(96, Math.min(innerHeight - r.height - 130, turned ? y : y - r.height))];
  said.at = said.at ? said.at.map((a, i) => a + (place[i] - a) * (1 - Math.exp(-dt * 6))) : place;
  box.style.transform = `translate(${said.at[0]}px, ${said.at[1]}px)`;
  box.style.opacity = Math.min(1, (said.lasts - said.t) / 0.5);
}

function clears(p) {
  const f = people[focus];
  if (!f || p === f || p.carried === f) return true;
  const way = to.map((v, i) => v - eye[i]), far = Math.hypot(...way);
  return ![12, 1, 3].some((b) => {
    const d = p.place(b).map((v, i) => v - eye[i]), along = (d[0] * way[0] + d[1] * way[1] + d[2] * way[2]) / far;
    return along > -0.5 && along < far - 0.5 && Math.hypot(...d.map((v, i) => v - (way[i] * along) / far)) < 0.42 + 0.12 * along;
  });
}

export function frame(now, given, draws = true) {
  const dt = given ?? Math.min(0.05, (now - last) / 1000 || 0.016), scale = Math.min(window.devicePixelRatio || 1, small ? 1.5 : 2) * (stage.eased ?? 1), wide = Math.round(innerWidth * scale), high = Math.round(innerHeight * scale);
  last = now;
  if (canvas.width !== wide || canvas.height !== high) [canvas.width, canvas.height] = [wide, high];
  stage.clock += dt;
  people.forEach((p, i) => step(p, dt, i));
  if (scene.warmth) {
    const a = people[0], hand = a.place(20, [0.10, 0, 0]), t = stage.clock;
    stage.fireAt = [hand[0], hand[1] + 0.22, hand[2]];
    stage.warmth = 0.92 + 0.08 * Math.sin(t * 9) * Math.sin(t * 5.3);
    stage.props.list = [...scene.things, { name: 'torch', at: [hand[0], hand[1] + 0.12, hand[2]] }];
  } else {
    stage.props.list = [...scene.things, ...(scene.herd ? herd(stage.clock) : [])];
    const p = people[focus];
    if (p?.moved === 'sleeping, tied to a kelp') stage.props.list.push({ name: 'kelp', at: [p.home[0], scene.floor, p.home[2] - 0.20] });
    if (p?.moved === 'sitting in a current' && !p.own.sits) stage.props.list.push({ name: 'ledge', at: [p.at[0], p.at[1] + 0.05, p.at[2]], size: 0.9 });
    if (p?.body.prop === 'load') stage.props.list.push({ name: 'load', at: p.place(17).map((v, i) => (v + p.place(20)[i]) / 2 + (i === 1 ? 0.10 : 0)), yaw: p.yaw });
  }
  camera(dt);
  if (draws) stage.draw(people.filter(clears));
  letters(dt);
}

function begins() {
  let slow = 0, frames = 0;
  const run = (now) => {
    const was = last;
    frame(now);
    if (was && ++frames > 20) {
      slow = slow * 0.95 + (now - was) * 0.05;
      if (slow > 30 && (stage.eased ?? 1) > 0.55) [stage.eased, frames, slow] = [(stage.eased ?? 1) * 0.85, 0, 0];
    }
    requestAnimationFrame(run);
  };
  requestAnimationFrame(run);
}

function touched(x, y) {
  let best = -1, least = 70 + innerHeight * 0.03;
  people.forEach((p, i) => {
    const v = stage.seen.seen;
    for (const at of [p.head_, p.place(12), p.place(1)]) {
      const w = v[3] * at[0] + v[7] * at[1] + v[11] * at[2] + v[15], d = Math.hypot(((v[0] * at[0] + v[4] * at[1] + v[8] * at[2] + v[12]) / w * 0.5 + 0.5) * innerWidth - x, (0.5 - (v[1] * at[0] + v[5] * at[1] + v[9] * at[2] + v[13]) / w * 0.5) * innerHeight - y);
      if (w > 0 && d + w * 4 < least) [best, least] = [i, d + w * 4];
    }
  });
  return best;
}

function hands() {
  let moved = 0, apart = 0;
  canvas.addEventListener('pointerdown', (e) => {
    voice.begun();
    canvas.setPointerCapture(e.pointerId);
    held.set(e.pointerId, [e.clientX, e.clientY]);
    moved = 0;
  });
  canvas.addEventListener('pointermove', (e) => {
    const was = held.get(e.pointerId);
    if (!was) return;
    held.set(e.pointerId, [e.clientX, e.clientY]);
    if (held.size === 2) {
      const [a, b] = [...held.values()], d = Math.hypot(a[0] - b[0], a[1] - b[1]);
      if (apart) orbit[2] = Math.max(0.85, Math.min(6, (orbit[2] * apart) / d));
      apart = d;
      moved = 99;
      return;
    }
    const dx = e.clientX - was[0], dy = e.clientY - was[1];
    moved += Math.abs(dx) + Math.abs(dy);
    if (moved < 6) return;
    orbit[3] = focus >= 0;
    orbit[0] = orbit[0] - (dx / innerWidth) * 4.2;
    orbit[1] = Math.max(-0.5, Math.min(1.1, orbit[1] + (dy / innerHeight) * 2.2));
  });
  const ends = (e) => {
    if (held.delete(e.pointerId) && moved < 6 && e.type === 'pointerup') {
      const i = touched(e.clientX, e.clientY);
      if (i >= 0 && i !== focus) goes(i);
      else if (i === focus && i >= 0 && !quiz) speaks(people[i]);
      else if (i < 0 && focus >= 0) {
        orbit = [0, 0, 3];
        goes(-1);
      }
    }
    apart = 0;
  };
  canvas.addEventListener('pointerup', ends);
  canvas.addEventListener('pointercancel', ends);
  canvas.addEventListener('wheel', (e) => {
    e.preventDefault();
    orbit[2] = Math.max(0.85, Math.min(6, orbit[2] * Math.exp(e.deltaY * 0.001)));
  }, { passive: false });
  $('feelings').replaceChildren(...Feelings.map((f) => Object.assign(document.createElement('button'), { textContent: Named[f], onclick: () => (voice.begun(), felt(f)) })));
  Feelings.forEach((f, i) => ($('feelings').children[i].dataset.feeling = f));
  document.querySelectorAll('#scenes button').forEach((b) => (b.onclick = async () => {
    voice.begun();
    if (b.dataset.scene === 'ideas' && stage.folk.of['idea-a'] === undefined) await stage.folk.joined('people/', 'ideas');
    set(b.dataset.scene);
  }));
  const by = (d) => () => (voice.begun(), goes(focus < 0 ? (d > 0 ? 0 : people.length - 1) : (focus + d + people.length) % people.length));
  $('before').onclick = by(-1);
  $('after').onclick = by(1);
  $('say').onclick = () => (voice.begun(), quizzed(null), focus >= 0 && speaks(people[focus]));
  $('move').onclick = () => (voice.begun(), quizzed(null), focus >= 0 && moves(people[focus]));
  $('read').onclick = () => {
    voice.begun();
    hush();
    if (quiz) {
      quizzed(null);
      settles(people[focus]);
    } else asks();
  };
}

async function main() {
  const [made, told, face] = await Promise.all([Stage.made(canvas), fetch('lines.json').then((r) => r.json()), fetch('letters.json').then((r) => r.json())]);
  [stage, lines] = [made, told];
  document.fonts.add(await new FontFace(face.name, Uint8Array.from(atob(face.font), (c) => c.charCodeAt(0)).buffer).load());
  hands();
  set('people');
  window.reef = { stage, frame, set, goes, felt, moves, asks, get people() { return people; }, get focus() { return focus; }, get orbit() { return orbit; } };
  if (!location.hash.includes('still')) begins();
}

main().catch((e) => {
  $('trouble').hidden = false;
  $('trouble').textContent = `The water stayed dark: ${e.message}`;
});
