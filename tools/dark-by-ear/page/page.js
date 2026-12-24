// The listening page: what one is told before, the dark itself with its three askings answered by a thumb on either half of the screen (or the arrow keys), and after it the answers, the way in drawn to scale from the rock with a step to take at each place, and the same ledge in the hour of the light.
import { Walk } from './walk.js';
import { Dark, answers, brought, struck } from './sounds.js';

const $ = (id) => document.getElementById(id), j = async (f) => (await fetch(f)).json(), Names = { 'sea cave': 'The sea cave', pocket: 'The pocket of air', passage: 'By the stream', crawl: 'The crawl', crack: 'The tall crack', shaft: 'The edge of the hole', 'dead end': 'The dead end', ledge: 'The ledge' };
const kept = { said: [], dark: null, awake: null, timer: 0 };
let context, walk, clips, buffers = {}, rooms = [], ready = false;

const [way, score, told, list, credits] = await Promise.all(['way.json', 'score.json', 'told.json', 'clips.json', 'credits.json'].map(j));
walk = new Walk(way, score, told);
clips = list.clips;
const texts = Object.assign({}, ...(await Promise.all(Array.from({ length: list.parts }, (_, k) => j(`clips-${k}.json`)))));
for (const a of score.asks) $('asked').insertAdjacentHTML('beforeend', `<li>${a.ask}<span>Left: ${a.left}. Right: ${a.right}.</span></li>`);
for (const c of credits) {
  const li = document.createElement('li');
  li.textContent = `${c.title}, ${c.by} (${c.licence})`;
  $('credits').append(li);
}

context = new (window.AudioContext ?? window.webkitAudioContext)();
for (const n of Object.keys(texts)) buffers[n] = await brought(context, texts, n);
for (const [i, p] of told.places.entries()) {
  rooms.push(answers(context, p));
  $('go').textContent = `Listening to the rock, ${i + 1} of ${told.places.length}`;
  await new Promise((r) => setTimeout(r));
}
ready = true;
$('go').disabled = false;
$('go').textContent = 'Shut your eyes';

const shows = (id) => ['before', 'during', 'after'].forEach((s) => ($(s).hidden = s !== id));

async function awake(on) {
  if (!on) return void kept.awake?.release().catch(() => {});
  kept.awake = await navigator.wakeLock?.request('screen').catch(() => null);
}

function runs() {
  clearInterval(kept.timer);
  kept.timer = setInterval(() => {
    const d = kept.dark;
    if (!d) return;
    const t = d.now();
    d.lay(t + 2.5);
    const a = walk.asks().find((q) => t >= q.t && t < q.until), i = a ? score.asks.findIndex((q) => q.ask === a.ask) : -1;
    if (kept.asking !== i) {
      kept.asking = i;
      $('ask').textContent = a?.ask ?? '';
      for (const s of ['left', 'right']) {
        $(s).firstChild.textContent = a?.[s] ?? '';
        $(s).classList.toggle('took', !!a && kept.said[i] === s);
      }
    }
    if (t > walk.long + 1) ends();
  }, 200);
}

async function begins() {
  await context.resume();
  kept.said = [];
  kept.asking = -2;
  shows('during');
  awake(true);
  kept.dark = new Dark(context, walk, clips, buffers, rooms);
  kept.dark.begin(context.currentTime + 0.3);
  runs();
}

function says(side) {
  const i = kept.asking;
  if (!(i >= 0)) return;
  kept.said[i] = side;
  for (const s of ['left', 'right']) $(s).classList.toggle('took', s === side);
}

function ends() {
  clearInterval(kept.timer);
  kept.dark?.stop();
  kept.dark = null;
  awake(false);
  $('told').replaceChildren(...score.asks.map((a, i) => {
    const li = document.createElement('li'), by = document.createElement('span'), said = kept.said[i];
    li.textContent = a.told;
    by.textContent = `${said ? `You said ${a[said]}. ` : ''}${a.by}`;
    li.append(by);
    return li;
  }));
  shows('after');
  draws();
  scrollTo(0, 0);
}

const legsDrawn = () => {
  const skip = new Set(['the wrong way', 'the wrong way, on', 'the wrong way, to its end', 'the dead end', 'back', 'back at the edge']), points = [];
  let along = 0, last = null;
  for (let k = 0; k < told.section.length; k++) {
    const t = k * told.often, l = walk.legAt(t), ear = walk.earAt(t);
    if (skip.has(l.name)) continue;
    if (last) along += Math.hypot(ear[0] - last[0], ear[2] - last[2]);
    last = ear;
    points.push({ t, along, ear, room: told.section[k] });
  }
  return points;
};

let spots = [];
function draws(here = kept.here) {
  const c = $('map'), points = legsDrawn(), end = points.at(-1).along, long = end + 268, high = 260, wide = Math.max($('roll').clientWidth, 560), dpr = devicePixelRatio || 1, scale = (wide - 24) / (long + 22), g = c.getContext('2d'), X = (a) => 12 + (a + 10) * scale, Y = (y) => 118 - y * scale;
  Object.assign(c, { width: wide * dpr, height: high * dpr });
  c.style.width = `${wide}px`;
  g.scale(dpr, dpr);
  g.fillStyle = '#060707';
  g.fillRect(0, 0, wide, high);
  const line = getComputedStyle(document.documentElement), white = line.getPropertyValue('--white'), lamp = line.getPropertyValue('--lamp');
  g.fillStyle = '#39413f';
  for (let i = 1; i < points.length; i++) {
    const p = points[i], q = points[i - 1], floor = p.room?.[0] ?? p.ear[1] - 0.8, roof = p.room ? Math.min(p.room[1], p.ear[1] + 30) : p.ear[1] + 0.8, thick = Math.max(3, (roof - floor) * scale);
    if (p.t < walk.leg('out on the ledge').begins + 2) g.fillRect(X(q.along) - 0.5, Y(floor) - thick, X(p.along) - X(q.along) + 1.2, thick);
  }
  const hole = points.find((p) => p.t >= walk.leg('the third asking').begins);
  g.fillRect(X(hole.along + 1.6), Y(3), Math.max(3, 3.4 * scale), 38 * scale);
  g.beginPath();
  for (let a = 0; a <= 262; a += 2) g.lineTo(X(end + a), Y(-12 + 60 * Math.sqrt(Math.max(0, 1 - ((a - 122) / 152) ** 2))));
  g.lineTo(X(end + 262), Y(-42));
  g.lineTo(X(end + 4), Y(-42));
  g.lineTo(X(end + 3), Y(-12));
  g.lineTo(X(end), Y(-12));
  g.closePath();
  g.fill();
  g.fillStyle = '#16272c';
  g.fillRect(X(end + 4), Y(-42), 100 * scale, Math.max(4, 9 * scale));
  g.fillStyle = lamp;
  for (let k = 0; k < 26; k++) g.fillRect(X(end + 104 + ((k * 37) % 118)), Y(-41 + ((k * 23) % 19) * (k % 3 ? 0.5 : 1)), 1.6, 1.6);
  g.fillStyle = '#23454d';
  g.fillRect(0, Y(0), X(4), 40);
  spots = told.places.map((p, i) => ({ i, name: p.name, p })).filter((s) => Names[s.name]).map((s) => {
    const near = points.reduce((a, b) => (Math.hypot(...b.ear.map((v, n) => v - s.p.ear[n])) < Math.hypot(...a.ear.map((v, n) => v - s.p.ear[n])) ? b : a));
    return { ...s, x: X(s.name === 'dead end' ? hole.along - 7 : near.along), y: Y(s.p.ear[1]) - (s.name === 'dead end' ? 9 : 0) };
  });
  for (const s of spots) {
    g.fillStyle = s.name === here ? lamp : white;
    g.beginPath();
    g.arc(s.x, s.y, s.name === here ? 5 : 3.5, 0, 7);
    g.fill();
  }
  if (here) {
    const s = spots.find((o) => o.name === here);
    g.font = '15px Georgia, serif';
    g.fillStyle = lamp;
    const w = g.measureText(Names[here]).width;
    g.fillText(Names[here], Math.min(wide - w - 8, Math.max(8, s.x - w / 2)), Math.max(18, s.y - 60));
    g.fillRect(s.x - 0.5, Math.max(22, s.y - 55), 1, Math.max(0, s.y - 7 - Math.max(22, s.y - 55)));
  }
  $('places').replaceChildren(...spots.map((s) => {
    const b = document.createElement('button');
    b.type = 'button';
    b.textContent = Names[s.name];
    b.classList.toggle('here', s.name === here);
    b.addEventListener('click', () => steps(s));
    return b;
  }));
}

async function steps(s) {
  kept.here = s.name;
  await context.resume();
  struck(context, clips, buffers, rooms[s.i], context.destination);
  const held = document.activeElement?.textContent;
  draws(s.name);
  [...$('places').children].find((b) => b.textContent === held)?.focus();
}

async function light() {
  if (kept.dark) {
    kept.dark.stop();
    kept.dark = null;
    clearInterval(kept.timer);
    $('light').textContent = 'The ledge, in the hour of the light';
    return;
  }
  await context.resume();
  const lit = JSON.parse(JSON.stringify(score)), l = lit.loops.filter((s) => s.town), at = walk.leg('the ledge').begins;
  for (const s of l) s.level *= 2.4;
  lit.hush.from = 1000;
  lit.hush.to = 1001;
  lit.asks = [];
  lit.strokes = [2, 2.9, 3.8, 9.3, 10.1, 17, 17.9, 18.8, 26, 27].map((t, k) => ({ in: 'the ledge', at: t, kind: 'town', from: 'smithy', clip: 'hammer', take: k, level: 2.4 })).concat([5.2, 12.6, 15, 21.7, 24.1, 29].map((t, k) => ({ in: 'the ledge', at: t, kind: 'town', from: k % 2 ? 'market' : 'quay', clip: 'voices', take: k * 2, level: 1.6 })), [7.4, 23].map((t, k) => ({ in: 'the ledge', at: t, kind: 'town', from: 'boats', clip: 'boat', take: k, level: 1.7 })));
  const there = new Walk(way, lit, told);
  kept.dark = new Dark(context, there, clips, buffers, rooms);
  kept.dark.begin(context.currentTime + 0.2, at);
  $('light').textContent = 'Stop';
  clearInterval(kept.timer);
  kept.timer = setInterval(() => {
    kept.dark?.lay(kept.dark.now() + 2.5);
    if (kept.dark?.now() > there.long + 1) light();
  }, 200);
}

$('go').addEventListener('click', begins);
$('again').addEventListener('click', () => (kept.dark && light(), begins()));
$('leave').addEventListener('click', ends);
$('light').addEventListener('click', light);
$('breathe').addEventListener('click', async () => {
  await context.resume();
  for (const [clip, late, loud] of [['breath-in', 0.05, 0.16], ['breath-out', 1.5, 0.23]]) {
    const s = context.createBufferSource(), g = context.createGain(), [from, long] = clips[clip].takes[0];
    s.buffer = buffers[clip];
    g.gain.value = loud;
    s.connect(g).connect(context.destination);
    s.start(context.currentTime + late, from, long);
  }
});
for (const s of ['left', 'right']) $(s).addEventListener('click', () => says(s));
addEventListener('keydown', (e) => {
  if ($('during').hidden) return;
  if (e.key === 'ArrowLeft') says('left');
  if (e.key === 'ArrowRight') says('right');
  if (e.key === 'Escape') ends();
});
document.addEventListener('visibilitychange', () => {
  if (!document.hidden && kept.dark) {
    context.resume();
    awake(true);
  }
});
$('map').addEventListener('click', (e) => {
  const r = $('map').getBoundingClientRect(), x = e.clientX - r.left, y = e.clientY - r.top;
  steps(spots.reduce((a, b) => (Math.hypot(b.x - x, b.y - y) < Math.hypot(a.x - x, a.y - y) ? b : a)));
});
addEventListener('resize', () => $('after').hidden || draws());
window.dark = { kept, walk, ends, get ready() { return ready; }, draws };
