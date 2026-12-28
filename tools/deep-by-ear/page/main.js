// The listening page of the deep: the way down with the light off, and after it the wall drawn to scale with places to stand at any hour and what the people there say, each to be heard where one stands.
import { Sink } from './sink.js';
import { Under, brought } from './under.js';

const $ = (id) => document.getElementById(id), j = async (f) => (await fetch(f)).json(), kept = { sounds: null, timer: 0, stand: null, hums: [], family: 0 };
const Stands = [
  { name: 'The boat', y: 0, left: 58, place: { depth: 0, dry: 'open' } },
  { name: 'Under the skin of the water, in rain', y: 2, left: 6, place: { depth: 2, rain: 0.8, hull: 0.7 } },
  { name: 'The reef’s top, by the pens', y: 8, left: 6, place: { depth: 8, pens: { metres: 6, side: 0.5 } } },
  { name: 'Over the edge', y: 19, left: 52, place: { depth: 19, reef: 10, pens: { metres: 24, side: -0.4 } } },
  { name: 'In the current', y: 26, left: 52, place: { depth: 26, reef: 16, run: 0.95 } },
  { name: 'The great grotto', y: 32.5, left: 6, place: { depth: 32.5, reef: 30, grotto: 1 } },
  { name: 'The wall', y: 34, left: 58, place: { depth: 34, reef: 24 } },
  { name: 'The bell of air', y: 43, left: 6, place: { depth: 43, reef: 24, dry: 'lower' } },
  { name: 'The deep street', y: 45, left: 54, place: { depth: 45, reef: 24 } },
];
const Said = [
  ['A greeting', () => `hum-greeting-${kept.family++ % 10}`, 'Two notes, and a place for the third. Touch it again for another family.', 5],
  ['Only the half of it', () => 'hum-alone', 'Two notes, and nobody has answered yet.', 6],
  ['Two short hums', () => 'hum-asks', 'Stand in the great grotto for these. It hums on.', 4],
  ['A warning', () => 'hum-warning', 'Two notes that rub, short, three and three.', 5],
  ['Sorrow', () => 'hum-sorrow', 'The place stays empty twice. Then the neighbours fill it.', 5],
  ['Joy', () => 'hum-joy', 'Everybody at once, and nobody waits for the place.', 5],
  ['A lullaby', () => 'hum-lullaby', 'Slower each time round. The last notes are left out: she sleeps.', 4],
  ['At the net', () => 'hum-net', 'One calls, all pull.', 7],
  ['The hour the lamps are fed', () => 'hum-town', 'Family after family. One of them lacks a note, and the town goes quiet for it.', 6],
];

const [score, spec] = await Promise.all(['score.json', 'credits.json'].map(j)), walk = new Sink(score);
for (const c of spec) {
  const li = document.createElement('li');
  li.textContent = `${c.title}, ${c.by} (${c.licence})`;
  $('credits').append(li);
}
const context = new (window.AudioContext ?? window.webkitAudioContext)(), all = await brought(context);
$('go').disabled = false;
$('go').textContent = 'Put out the light';

const shows = (id) => ['before', 'during', 'after'].forEach((s) => ($(s).hidden = s !== id));
async function awake(on) {
  if (!on) return void kept.awake?.release().catch(() => {});
  kept.awake = await navigator.wakeLock?.request('screen').catch(() => null);
}

function hush() {
  clearInterval(kept.timer);
  kept.sounds?.stop();
  Object.assign(kept, { sounds: null, stand: null, hums: [] });
}

async function begins() {
  hush();
  await context.resume();
  shows('during');
  awake(true);
  const sounds = (kept.sounds = new Under(context, all)), zero = context.currentTime + 0.3;
  walk.begin(sounds, zero);
  let leg = null;
  const runs = () => {
    const t = context.currentTime - zero;
    walk.lay(t + 1.6);
    const l = walk.legAt(t);
    if (l !== leg) {
      leg = l;
      if (l.says) $('where').textContent = l.says;
      $('where').classList.toggle('on', Boolean(l.says));
      clearTimeout(kept.fades);
      kept.fades = setTimeout(() => $('where').classList.remove('on'), 5500);
    }
    if (t > walk.long - 2.5 && !kept.ending) {
      kept.ending = true;
      sounds.all.gain.setTargetAtTime(0, context.currentTime, 0.7);
    }
    if (t > walk.long + 0.5) ends();
  };
  kept.ending = false;
  runs();
  kept.timer = setInterval(runs, 200);
}

function ends() {
  hush();
  awake(false);
  shows('after');
  draws();
  scrollTo(0, 0);
}

function stands(s) {
  const same = kept.stand === s, sounds = kept.sounds;
  if (same) hush();
  else {
    kept.stand = s;
    if (!sounds) {
      kept.sounds = new Under(context, all);
      let laid = context.currentTime;
      const runs = () => {
        for (; laid < context.currentTime + 0.5; laid += 0.1) {
          kept.hums = kept.hums.filter((h) => laid < h.t + h.long);
          kept.sounds.step(laid, { ...kept.stand.place, hour: Number($('hour').value), hums: kept.hums.filter((h) => laid >= h.t) });
        }
      };
      runs();
      kept.timer = setInterval(runs, 100);
    }
  }
  $('here').textContent = kept.stand ? `${s.name}${s.y ? `, ${Math.round(s.y)} metres down` : ''}. Touch it again for silence.` : 'Touch a depth. Listen there until you touch it again.';
  for (const b of $('stands').children) {
    b.classList.toggle('on', b.stand === kept.stand);
    b.setAttribute('aria-pressed', String(b.stand === kept.stand));
  }
}

function draws() {
  const c = $('water'), r = c.getBoundingClientRect(), k = devicePixelRatio || 1, g = c.getContext('2d'), Y = (y) => 46 + (y / 50) * (r.height - 60), X = (x) => (x / 100) * r.width;
  Object.assign(c, { width: r.width * k, height: r.height * k });
  g.scale(k, k);
  const sea = g.createLinearGradient(0, Y(0), 0, r.height);
  for (const [at, colour] of [[0, '#2f8a8c'], [0.16, '#1c6a78'], [0.45, '#0e3f55'], [0.8, '#072233'], [1, '#04141f']]) sea.addColorStop(at, colour);
  g.fillStyle = '#c98f5c';
  g.fillRect(0, 0, r.width, Y(0));
  g.fillStyle = sea;
  g.fillRect(0, Y(0), r.width, r.height);
  g.fillStyle = '#061118';
  g.beginPath();
  g.moveTo(0, Y(9.5));
  for (const [x, y] of [[12, 9.2], [26, 9.8], [38, 9.4], [45, 11], [47, 15], [44, 19], [48, 23], [46, 29], [43, 33], [48, 38], [45, 41], [50, 46], [70, 47], [100, 48]]) g.lineTo(X(x), Y(y));
  g.lineTo(X(100), r.height);
  g.lineTo(0, r.height);
  g.fill();
  g.fillStyle = '#0d3445';
  g.beginPath();
  g.ellipse(X(20), Y(27.5), X(17), Y(7) - Y(0), 0, 0, 7);
  g.fill();
  g.fillStyle = '#2c2a22';
  g.beginPath();
  g.ellipse(X(36), Y(43), X(9), Y(3) - Y(0), 0, Math.PI, 0);
  g.fill();
  g.fillStyle = '#e9a25a';
  for (const [x, y] of [[47, 17], [49, 24], [47, 31], [49, 39], [55, 45], [64, 45.6], [73, 46], [83, 46.4], [14, 31], [24, 32], [35, 42]]) {
    g.beginPath();
    g.arc(X(x), Y(y), 2, 0, 7);
    g.fill();
  }
  g.fillStyle = '#2a1c14';
  g.beginPath();
  g.moveTo(X(34), Y(0) - 8);
  g.quadraticCurveTo(X(43), Y(0) + 14, X(53), Y(0) - 9);
  g.fill();
  for (const b of $('stands').children) Object.assign(b.style, { left: `${b.stand.left}%`, top: `${Math.min(r.height - 48, Math.max(2, Y(b.stand.y) - (b.stand.y ? 6 : 44)))}px` });
}

for (const s of Stands) {
  const b = document.createElement('button');
  Object.assign(b, { type: 'button', textContent: s.name, stand: s });
  b.setAttribute('aria-pressed', 'false');
  b.addEventListener('click', async () => (await context.resume(), stands(s)));
  $('stands').append(b);
}
for (const [name, clip, told, metres] of Said) {
  const b = document.createElement('button');
  Object.assign(b, { type: 'button', textContent: name });
  b.addEventListener('click', async () => {
    await context.resume();
    if (!kept.sounds) stands(Stands.at(-1));
    const now = context.currentTime, c = clip();
    for (const h of kept.sounds.hums.values()) h.g.setTargetAtTime(0, now, 0.2), h.send.gain.setTargetAtTime(0, now, 0.2);
    kept.hums = [{ key: `${c}@${now}`, clip: c, t: now + 0.5, long: all.clips[c].takes[0][1], metres, reach: 8, side: 0.2, loud: c === 'hum-town' ? 2.1 : 1 }];
    $('told').textContent = told;
  });
  $('says').append(b);
}
$('go').addEventListener('click', begins);
$('again').addEventListener('click', begins);
$('leave').addEventListener('click', ends);
$('level').addEventListener('click', async () => {
  await context.resume();
  const sounds = new Under(context, all), now = context.currentTime;
  for (let t = 0; t < 5; t += 0.1) sounds.step(now + t, { depth: 0, dry: 'open' });
  setTimeout(() => sounds.stop(), 4500);
});
addEventListener('keydown', (e) => e.key === 'Escape' && !$('during').hidden && ends());
addEventListener('resize', () => $('after').hidden || draws());
document.addEventListener('visibilitychange', () => {
  if (document.hidden || !kept.sounds) return;
  context.resume();
  if (!$('during').hidden) awake(true);
});
window.deepByEar = { kept, walk, ends, begins, context };
