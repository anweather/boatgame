// The page: the keys, the clock and which challenge is on. Every rule is the C#, turned; the page asks, draws and plays.
import { AllFifteen$, Shown$, Wish$, SunPlate$ } from './rules.js';
import { Drawn } from './draw.js';
import { Heard } from './heard.js';
import { All, Round, Kept } from './round.js';

const at = (id) => document.getElementById(id), canvas = at('sea'), heard = new Heard(), keys = new Set(), tapped = new Set(), did = new Set();
const s = (window.two = { which: Kept[0], pair: false, me: 0, seed: 1, drag: [0, 0], stick: null, eyes: [null, null], tilt: [0, 0], rest: 0, held: false, said: [0, 0] });
const Tick = 1 / 60, touches = matchMedia('(pointer: coarse)').matches;
let drawn, shown, left = 0, was = 0;

const down = (...k) => k.some((c) => keys.has(c) || tapped.has(c)), axis = (more, less) => (down(...more) ? 1 : 0) - (down(...less) ? 1 : 0);

function begins(which = s.which) {
  s.which = which;
  s.seed++;
  s.game = AllFifteen$.Begins(which, s.seed);
  s.said = [0, 0];
  s.eyes = [null, null];
  s.tilt = [0, 0];
  for (let i = 0; i < 2; i++) s.game.two[i].pitch = Math.fround(s.game.Restful(i));
  s.rest = 0;
  drawn?.lays(s.game);
  told();
}

function told() {
  const c = All[s.which], role = [c.one, c.two], k = (t) => `<b>${t}</b>`;
  document.querySelector('h1').textContent = c.name;
  at('try').textContent = c.try;
  at('keys').innerHTML = s.pair
    ? `Left${role[0] && `, ${role[0]}`}: ${k('W A S D')} walk and turn, ${k('Q')} and ${k('E')} hands, ${k('Space')} jump. Right${role[1] && `, ${role[1]}`}: ${k('arrows')}, ${k(',')} and ${k('.')} hands, ${k('/')} or ${k('right Shift')} jump. Hands: ${c.hands}.`
    : touches ? `${role[s.me] && `You are ${role[s.me]}. `}Left half walks, right half looks. Hands: ${c.hands}.`
      : `${role[s.me] && `You are ${role[s.me]}. `}${k('W A S D')} walk, drag to look, ${k('Q')} and ${k('E')} your hands, ${k('Space')} jump. Hands: ${c.hands}.`;
  at('many').textContent = s.pair ? 'One plays, with a made friend' : 'Two play at this keyboard';
  at('swap').textContent = 'Change places';
  at('swap').hidden = s.pair;
  at('many').hidden = touches;
  document.body.classList.toggle('pair', s.pair);
  for (const b of document.querySelectorAll('#places button')) {
    const mine = Number(b.dataset.which) === s.which;
    b.toggleAttribute('aria-current', mine);
    b.classList.toggle('did', did.has(Number(b.dataset.which)));
  }
  at('touch').hidden = !touches || s.pair;
}

function wish(who) {
  if (!s.pair && who !== s.me) return s.game.Wants(who);
  const w = Wish$.fresh(), b = s.game.two[who], one = who === 0;
  if (s.pair) {
    w.ahead = one ? axis(['KeyW'], ['KeyS']) : axis(['ArrowUp'], ['ArrowDown']);
    const turn = one ? axis(['KeyD'], ['KeyA']) : axis(['ArrowRight'], ['ArrowLeft']);
    s.tilt[who] += (turn - s.tilt[who]) * 0.22;
    w.turn = Math.fround(s.tilt[who] * 2.3 * Tick);
    w.look = Math.fround((s.game.Restful(who) - b.pitch) * 0.06);
    w.left = one ? down('KeyQ') : down('Comma', 'KeyO');
    w.right = one ? down('KeyE') : down('Period', 'KeyP');
    w.jump = one ? down('Space') : down('Slash', 'ShiftRight', 'Enter');
    return w;
  }
  w.ahead = axis(['KeyW'], ['KeyS']);
  w.aside = axis(['KeyD'], ['KeyA']);
  if (s.stick) {
    w.ahead = Math.fround(Math.max(-1, Math.min(1, -s.stick[1] / 45)));
    w.aside = Math.fround(Math.max(-1, Math.min(1, s.stick[0] / 45)));
  }
  s.tilt[0] += (axis(['ArrowRight'], ['ArrowLeft']) - s.tilt[0]) * 0.22;
  w.turn = Math.fround(s.drag[0] + s.tilt[0] * 2.3 * Tick);
  w.look = Math.fround(s.drag[1] + axis(['ArrowUp'], ['ArrowDown']) * 1.4 * Tick);
  s.drag = [0, 0];
  w.left = down('KeyQ', 'left');
  w.right = down('KeyE', 'right');
  w.jump = down('Space', 'jump');
  return w;
}

function step() {
  const g = s.game;
  g.Steps(wish(0), wish(1));
  tapped.clear();
  heard.sounds(g.sounds);
  g.sounds.length = 0;
  for (let i = 0; i < 2; i++) {
    if (g.saidTimes[i] !== s.said[i] && !s.pair && i !== s.me) heard.says(g.said[i], i);
    s.said[i] = g.saidTimes[i];
  }
  if (g.done && !did.has(s.which)) {
    did.add(s.which);
    told();
  }
}

function view(who, box) {
  const b = s.game.two[who], e = b.Eyes, a = b.Sight, r = b.Aside, was = s.eyes[who], y = was === null || Math.abs(was - e.y) > 1.5 ? e.y : was + (e.y - was) * 0.35;
  s.eyes[who] = y;
  return { who, box, eye: [e.x, y, e.z], ahead: [a.x, a.y, a.z], aside: [r.x, r.y, r.z] };
}

function frame(now) {
  requestAnimationFrame(frame);
  const dt = Math.min(0.1, (now - was) / 1000);
  was = now;
  if (!s.held) {
    left += dt;
    for (let i = 0; left >= Tick && i < 6; i++, left -= Tick) step();
    if (left > Tick) left = 0;
  }
  draws();
}

function draws() {
  const share = Math.min(devicePixelRatio || 1, 2), w = Math.round(canvas.clientWidth * share), h = Math.round(canvas.clientHeight * share), tall = w < h;
  if (!w || !h) return;
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
  document.body.classList.toggle('tall', tall);
  const views = !s.pair ? [view(s.me, [0, 0, w, h])] : tall ? [view(0, [0, h >> 1, w, h >> 1]), view(1, [0, 0, w, h >> 1])] : [view(0, [0, 0, w >> 1, h]), view(1, [w >> 1, 0, w >> 1, h])];
  drawn.frame(s.game, shown, views, SunPlate$.Lid);
}
Object.assign(s, { begins, step, draws, keys, told });

const button = (i) => { const b = document.createElement('button'); b.textContent = All[i].name; b.dataset.which = i; b.onclick = () => (begins(i), history.replaceState(null, '', `#${i + 1}`), canvas.focus({ preventScroll: true })); return b; };
const went = All.map((_, i) => i).filter((i) => !Kept.includes(i));
at('places').append(...Kept.map(button));
if (went.length) {
  const more = document.createElement('details'), name = document.createElement('summary'), row = document.createElement('div');
  name.textContent = `The ${went.length} that went`;
  row.append(...went.map(button));
  more.append(name, row);
  at('places').append(more);
}
at('foot').textContent = Round;
at('many').onclick = () => ((s.pair = !s.pair), begins(), canvas.focus({ preventScroll: true }));
at('swap').onclick = () => ((s.me = 1 - s.me), begins(), canvas.focus({ preventScroll: true }));
at('again').onclick = () => (begins(), canvas.focus({ preventScroll: true }));

const Ours = /^(Key[WASDQEOP]|Arrow\w+|Space|Comma|Period|Slash|ShiftRight)$/;
addEventListener('keydown', (e) => {
  heard.wakes();
  if (e.ctrlKey || e.metaKey || e.altKey) return;
  const on = document.activeElement;
  if (on && on !== document.body && on !== canvas && (e.code === 'Space' || e.code === 'Enter')) return;
  if (Ours.test(e.code)) e.preventDefault();
  if (!e.repeat) tapped.add(e.code);
  keys.add(e.code);
});
addEventListener('keyup', (e) => keys.delete(e.code));
addEventListener('blur', () => keys.clear());
const fingers = new Map();
canvas.addEventListener('pointerdown', (e) => {
  heard.wakes();
  canvas.focus({ preventScroll: true });
  canvas.setPointerCapture(e.pointerId);
  fingers.set(e.pointerId, { from: [e.clientX, e.clientY], at: [e.clientX, e.clientY], walks: e.pointerType === 'touch' && e.offsetX < canvas.clientWidth / 2 });
});
canvas.addEventListener('pointermove', (e) => {
  const f = fingers.get(e.pointerId);
  if (!f) return;
  if (f.walks) s.stick = [e.clientX - f.from[0], e.clientY - f.from[1]];
  else s.drag = [s.drag[0] + (e.clientX - f.at[0]) * 0.0045, s.drag[1] - (e.clientY - f.at[1]) * 0.0045];
  f.at = [e.clientX, e.clientY];
});
for (const t of ['pointerup', 'pointercancel']) canvas.addEventListener(t, (e) => { if (fingers.get(e.pointerId)?.walks) s.stick = null; fingers.delete(e.pointerId); });
for (const b of at('touch').children) {
  b.addEventListener('pointerdown', (e) => { e.preventDefault(); heard.wakes(); b.setPointerCapture(e.pointerId); tapped.add(b.dataset.hand); keys.add(b.dataset.hand); });
  for (const t of ['pointerup', 'pointercancel']) b.addEventListener(t, () => keys.delete(b.dataset.hand));
}

try {
  drawn = new Drawn(canvas);
  shown = Shown$.make();
  const asked = Number(location.hash.match(/^#(\d+)/)?.[1]) - 1;
  begins(All[asked] ? asked : s.which);
  s.ready = true;
  requestAnimationFrame((t) => { was = t; frame(t); });
} catch (e) {
  document.querySelector('h1').textContent = 'The page could not start';
  at('try').textContent = e.message;
}
