// The drawer beside the walking page, on this machine only (serve.mjs puts it there): the numbers of the game's rules that run, file by file, each with a slider about its value. Turning one is felt at the next step; Keep writes it into the game's file, Back puts it as it was.
import { $turn } from './rules.js';

const made = (tag, more = {}, ...inside) => {
  const e = Object.assign(document.createElement(tag), more);
  e.append(...inside);
  return e;
};
const words = (name) => name.replace(/([a-z\d])([A-Z])/g, '$1 $2').toLowerCase(), short = (v) => String(Number(v.toPrecision(4)));
const said = made('p', { id: 'drawer-said' }), list = made('div', { id: 'drawer-list' }), finds = made('input', { type: 'search', placeholder: 'find a number' }), all = made('input', { type: 'checkbox' });
const drawer = made('aside', { id: 'drawer' }, made('h2', { textContent: 'The rules\' numbers' }), finds, made('label', {}, all, ' the ones nothing here asks for too'), said, list), knob = made('button', { id: 'drawer-knob', textContent: 'Numbers', title: 'The rules\' numbers' });
const falls = made('button', { textContent: 'Knock me over', title: 'Three seconds down, as a blow does it in the game' }), today = made('input', { type: 'checkbox' });
list.before(made('label', {}, today, ' one\'s body by the game\'s numbers of today (BodyNumbers), not by the felt ones (BodyFelt)'), falls);
falls.addEventListener('click', () => window.walk.body?.knock(3, [2, 0]));
today.addEventListener('change', () => window.walk.body && (window.walk.body.constructor.felt = !today.checked));
const First = ['BodyFelt.cs', 'BodyNumbers.cs'], order = (f) => (First.indexOf(f.name) + 1 || First.length + 1);
const rows = new Map(), waits = new Map();
let busy = false;

for (const e of ['keydown', 'keyup', 'pointerdown', 'pointermove', 'wheel', 'click', 'touchstart', 'touchmove']) for (const at of [drawer, knob]) at.addEventListener(e, (v) => v.stopPropagation());
knob.addEventListener('click', () => {
  document.exitPointerLock?.();
  document.body.classList.toggle('drawn');
});

async function asks(what, body) {
  const r = await fetch(`/numbers/${what}`, { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify(body) }), told = await r.json();
  said.textContent = told.said ?? '';
  said.classList.toggle('bad', !r.ok);
  if (told.files) lays(told.files);
}

async function turns() {
  if (busy) return;
  busy = true;
  while (waits.size) {
    const [id, value] = waits.entries().next().value;
    waits.delete(id);
    await asks('turn', { id, value }).catch((e) => (said.textContent = e.message));
  }
  busy = false;
}

function row(n) {
  const slides = made('input', { type: 'range', disabled: !n.turns }), types = made('input', { type: 'number', step: 'any', disabled: !n.turns }), keep = made('button', { textContent: 'Keep' }), back = made('button', { textContent: 'Back' }), name = made('span', { className: 'name', textContent: words(n.name), title: `${n.type}.${n.name}` });
  const one = { e: made('div', { className: 'number' }, name, types, slides, keep, back) }, tells = (v) => {
    if (!Number.isFinite(v)) return;
    waits.set(n.id, v);
    turns();
  };
  const [from, to] = n.first > 0 ? [0, n.first * 2] : n.first < 0 ? [n.first * 2, 0] : [-1, 1];
  Object.assign(slides, { min: from, max: to, step: 10 ** Math.floor(Math.log10((to - from) / 100)) });
  slides.addEventListener('input', () => {
    types.value = short(Number(slides.value));
    tells(Number(types.value));
  });
  types.addEventListener('change', () => types.value !== '' && tells(Number(types.value)));
  keep.addEventListener('click', () => asks('keep', { id: n.id }));
  back.addEventListener('click', () => {
    waits.delete(n.id);
    asks('back', { id: n.id });
  });
  one.shows = (now) => {
    if (document.activeElement !== types && !waits.has(n.id)) types.value = short(now.value);
    if (!waits.has(n.id)) slides.value = now.value;
    keep.disabled = now.value === now.kept;
    back.disabled = now.value === now.first && now.kept === now.first;
    one.e.classList.toggle('turned', !back.disabled);
    one.e.classList.toggle('kept', now.kept !== now.first);
    one.e.classList.toggle('idle', !now.asked);
  };
  rows.set(n.id, one);
  return one;
}

function lays(told) {
  const files = [...told].sort((a, b) => order(a) - order(b));
  const wanted = files.flatMap((f) => f.numbers.map((n) => n.id));
  if (wanted.join() !== [...rows.keys()].join()) {
    rows.clear();
    list.replaceChildren(...files.map((f) => {
      const settings = f.numbers.some((n) => n.setting && n.type === 'CityMurmur');
      return made('details', { open: f.name === First[0] || f.numbers.some((n) => n.asked && n.turns && !n.setting) }, made('summary', { textContent: f.name }), made('p', { className: 'says', textContent: f.name === First[1] ? `${f.says} A number that is in BodyFelt too counts only with the box above ticked.` : f.says }), ...(settings ? [made('p', { className: 'says', textContent: 'The first of these are what a town has that says nothing of its own; every town of the page says its own, in its voice.json.' })] : []), ...f.numbers.map((n) => row(n).e));
    }));
  }
  for (const n of files.flatMap((f) => f.numbers)) rows.get(n.id).shows(n);
  sifts();
}

function sifts() {
  const seek = finds.value.trim().toLowerCase();
  for (const d of list.children) {
    let any = false;
    for (const e of d.querySelectorAll('.number')) {
      const name = e.querySelector('.name'), on = (all.checked || !e.classList.contains('idle')) && (!seek || `${name.textContent} ${name.title} ${d.firstChild.textContent}`.toLowerCase().includes(seek));
      e.hidden = !on;
      any ||= on;
    }
    d.hidden = !any;
  }
}

finds.addEventListener('input', sifts);
all.addEventListener('change', sifts);
document.head.append(made('link', { rel: 'stylesheet', href: 'drawer.css' }));
document.body.append(drawer, knob);
const hears = new EventSource('/numbers/told');
hears.addEventListener('message', async (m) => {
  const { version, files, said: tells } = JSON.parse(m.data);
  if (version) $turn(await import(`/turned/${version}.js`), version);
  if (files) lays(files);
  if (tells !== undefined) said.textContent = tells;
});
window.drawer = { rows };
