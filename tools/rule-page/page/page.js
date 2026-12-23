// Shows one rule of the game and decides nothing: hands its Step where you stand and the time gone by, and draws what comes back, every place in its State as a body on the plan and every number as it stands. A saved file or a turned number is taken up at the next step with the State kept.
const canvas = document.querySelector('canvas'), g = canvas.getContext('2d'), form = document.querySelector('form'), now = document.querySelector('#now'), refused = document.querySelector('#refused');
const card = await (await fetch('/rule')).json(), keys = new Set(), Pace = 1.8, Home = [0, 0, 0], Start = [0, 0, -8];
let game, rule, settings, seen, state, held = null, last = 0, turned = {};
document.title = card.name;
document.querySelector('h1').textContent = card.name;
document.querySelector('#see').textContent = card.see;

const vector = (x, y, z) => { const v = game[`${card.name}_State$`].fresh().at; v.x = x; v.y = y; v.z = z; return v; };

function begin() {
  seen = game[`${card.name}_Seen$`].fresh();
  seen.who = vector(...Start);
  state = rule.Begin(vector(...Home));
}

async function take(version) {
  game = await import(`/game.js?${version}`);
  rule = game[`${card.name}$`];
  const was = { seen, state };
  settings = game[`${card.name}_Settings$`].Usual;
  for (const [name, value] of Object.entries(turned)) if (name in settings) settings[name] = value;
  begin();
  if (was.state) { carry(was.state, state); carry(was.seen, seen); }
  sliders((await (await fetch('/rule')).json()).numbers);
}

const own = (v) => Object.assign(Object.create(Object.getPrototypeOf(v)), v);

function carry(from, to) {
  for (const k of Object.keys(to)) {
    if (!(k in from) || typeof from[k] !== typeof to[k]) continue;
    if (Array.isArray(to[k])) continue;
    if (to[k] && from[k] && typeof to[k] === 'object') carry(from[k], to[k] = own(to[k]));
    else to[k] = from[k];
  }
}

function sliders(numbers) {
  form.replaceChildren(...numbers.map(({ name, value }) => {
    const label = document.createElement('label'), said = document.createElement('output'), keep = document.createElement('button'), slide = document.createElement('input'), top = Math.max(Math.abs(value) * 3, 1);
    Object.assign(slide, { type: 'range', min: value < 0 ? -top : 0, max: top, step: top / 300, value: turned[name] ?? value, name });
    Object.assign(keep, { type: 'button', textContent: 'Keep', disabled: turned[name] === undefined });
    said.textContent = Number(slide.value).toPrecision(3);
    slide.oninput = () => { turned[name] = settings[name] = Math.fround(slide.value); said.textContent = Number(slide.value).toPrecision(3); keep.disabled = false; };
    keep.onclick = async () => { const told = await fetch('/keep', { method: 'POST', headers: { 'x-by-hand': 'yes' }, body: JSON.stringify({ name, value: Number(slide.value) }) }); if (told.ok) { delete turned[name]; keep.disabled = true; } else said.textContent = await told.text(); };
    label.append(name, said, keep, slide);
    return label;
  }));
}

const scale = () => Math.min(innerWidth, innerHeight) / 22, onScreen = (v) => [innerWidth / 2 + v.x * scale(), innerHeight / 2 - v.z * scale() * 0.8 - v.y * scale() * 0.8];

function body(v, colour, name, tall = 1) {
  const [x, y] = onScreen(v), [, ground] = onScreen({ ...v, y: 0 }), s = scale();
  g.fillStyle = '#0002';
  g.beginPath(); g.ellipse(x, ground, s * 0.4, s * 0.28, 0, 0, 7); g.fill();
  g.strokeStyle = '#0003';
  g.beginPath(); g.moveTo(x, ground); g.lineTo(x, y); g.stroke();
  g.fillStyle = colour;
  g.beginPath(); g.roundRect(x - s * 0.25, y - s * tall, s * 0.5, s * tall, s * 0.25); g.fill();
  g.fillStyle = '#23313a';
  g.fillText(name, x + s * 0.4, y - s * tall * 0.5);
}

const isPlace = (v) => v && typeof v === 'object' && 'x' in v && 'y' in v && 'z' in v, colours = ['#d9793b', '#8fa7a1', '#4c86a8', '#a3578c'];

function frame(at) {
  requestAnimationFrame(frame);
  const dt = Math.min((at - last) / 1000, 0.05);
  last = at;
  if (!rule) return;
  let x = (keys.has('ArrowRight') || keys.has('d')) - (keys.has('ArrowLeft') || keys.has('a')), z = (keys.has('ArrowUp') || keys.has('w')) - (keys.has('ArrowDown') || keys.has('s'));
  if (held) { const [hx, hy] = onScreen(seen.who); x = (held[0] - hx) / scale(); z = (hy - held[1]) / scale() / 0.8; }
  const far = Math.hypot(x, z);
  if (far > 0.05) { seen.who = own(seen.who); seen.who.x = Math.fround(seen.who.x + x / Math.max(far, 1) * Pace * dt); seen.who.z = Math.fround(seen.who.z + z / Math.max(far, 1) * Pace * dt); }
  if (dt > 0) state = rule.Step(state, seen, settings, Math.fround(dt));
  const ratio = devicePixelRatio, w = innerWidth * ratio, h = innerHeight * ratio;
  if (canvas.width !== Math.round(w) || canvas.height !== Math.round(h)) { canvas.width = w; canvas.height = h; }
  g.setTransform(ratio, 0, 0, ratio, 0, 0);
  g.clearRect(0, 0, innerWidth, innerHeight);
  g.font = '13px system-ui, sans-serif';
  g.strokeStyle = '#23313a18';
  g.beginPath();
  for (let i = -20; i <= 20; i++) { g.moveTo(...onScreen({ x: i, y: 0, z: -20 })); g.lineTo(...onScreen({ x: i, y: 0, z: 20 })); g.moveTo(...onScreen({ x: -20, y: 0, z: i })); g.lineTo(...onScreen({ x: 20, y: 0, z: i })); }
  g.stroke();
  const places = Object.entries(state).filter(([, v]) => isPlace(v)).map(([k, v], i) => [v, colours[i % colours.length], k, k === 'at' ? 0.7 : 0.12]);
  for (const b of [...places, [seen.who, '#23313a', 'you', 1.6]].sort((p, q) => q[0].z - p[0].z)) body(...b);
  now.textContent = Object.entries(state).map(([k, v]) => `${k}: ${isPlace(v) ? [v.x, v.y, v.z].map((n) => n.toFixed(2)).join(', ') : typeof v === 'number' ? v.toFixed(3) : JSON.stringify(v)}`).join('\n');
  globalThis.shown = { state, seen, settings };
}

addEventListener('keydown', (e) => { if (e.target.tagName !== 'INPUT') { keys.add(e.key.length === 1 ? e.key.toLowerCase() : e.key); if (e.key === 'r') begin(); } });
addEventListener('keyup', (e) => keys.delete(e.key.length === 1 ? e.key.toLowerCase() : e.key));
addEventListener('blur', () => keys.clear());
canvas.onpointerdown = canvas.onpointermove = (e) => { if (e.buttons) held = [e.clientX, e.clientY]; };
canvas.onpointerup = canvas.onpointercancel = () => { held = null; };
new EventSource('/turns').onmessage = (e) => {
  const told = JSON.parse(e.data);
  refused.hidden = !told.refused;
  if (told.refused) refused.textContent = `The page keeps the rule it had. The browser cannot run:\n${told.refused.join('\n')}`;
  else if (told.version) take(told.version);
};
requestAnimationFrame(frame);
