// The page at home: takes the rules and the cards as they were last saved, takes them again at every save, says what the turner refused, and lays each rule's numbers under its card as sliders.
import { field } from './play.js';

const wrongs = new Map(), strip = document.getElementById('wrong');
function wrong(from, text, error) {
  if (error) console.error(error);
  if (text) wrongs.set(from, text);
  else wrongs.delete(from);
  strip.textContent = [...wrongs.values()].join('\n');
  strip.hidden = !wrongs.size;
}

const loads = async (v) => { const [r, t] = await Promise.all([import(`./made/rules.js?v=${v}`), import(`./made/things.js?v=${v}`)]); return [r.rules, r.types, t.default]; };
const asks = async (what, body) => (await fetch(what, body ? { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify(body) } : {})).json();
const plain = (s) => s.toLowerCase().replace(/[^a-z0-9]/g, '');
let sending = null, next = null;

async function sends(what, number, value) {
  next = { what, number, value };
  if (sending) return;
  while (next) {
    const { what: how, number: n, value: v } = next;
    next = null;
    sending = asks(how, { file: n.file, name: n.name, value: v });
    numbers(await sending);
  }
  sending = null;
}

function numbers(all) {
  const files = Map.groupBy(all, (n) => n.file);
  for (const [file, these] of files) {
    const own = document.querySelector(`.card[data-name="${plain(file.replace(/.*\/|\.cs$/g, ''))}"]`) ?? others();
    let box = own.querySelector(`details[data-file="${file}"]`);
    if (!box) {
      box = document.createElement('details');
      box.dataset.file = file;
      box.innerHTML = '<summary></summary>';
      box.firstChild.textContent = `Numbers of ${file}`;
      own.append(box);
    }
    const names = these.map((n) => n.name).join();
    if (box.dataset.names !== names) {
      box.dataset.names = names;
      box.querySelectorAll('.number').forEach((e) => e.remove());
      for (const n of these) box.append(slider(n));
    }
    for (const n of these) {
      const e = box.querySelector(`[data-number="${n.name}"]`), input = e.querySelector('input');
      e.now = n;
      e.classList.toggle('turned', n.turned);
      e.classList.toggle('kept', n.kept);
      Object.assign(input, { min: n.least, max: n.most, step: n.step });
      if (document.activeElement !== input || !next && !n.turned) input.value = n.value;
      e.querySelector('output').textContent = Number(n.value.toPrecision(4));
    }
  }
  for (const box of document.querySelectorAll('details[data-file]')) if (!files.has(box.dataset.file)) box.remove();
  const rest = document.querySelector('[data-name=".others"]');
  if (rest && !rest.querySelector('details')) rest.remove();
}

function others() {
  let box = document.querySelector('[data-name=".others"]');
  if (!box) {
    box = document.createElement('section');
    box.className = 'card';
    box.dataset.name = '.others';
    box.innerHTML = '<h2>Other rules</h2>';
  }
  document.getElementById('cards').append(box);
  return box;
}

function slider(n) {
  const e = document.createElement('div');
  e.className = 'number';
  e.dataset.number = n.name;
  e.innerHTML = '<label></label><output></output><input type="range"><span class="may"><button class="keep">Keep</button><button class="back">Back</button></span>';
  const input = e.querySelector('input');
  input.id = `${n.file}-${n.name}`;
  Object.assign(e.querySelector('label'), { textContent: n.name.replace(/(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])/g, ' ').replace(/ [A-Z]/g, (s) => s.toLowerCase()), htmlFor: input.id });
  input.oninput = () => { e.querySelector('output').textContent = input.value; sends('/number', e.now, Number(input.value)); };
  e.querySelector('.keep').onclick = () => sends('/keep', e.now);
  e.querySelector('.back').onclick = () => { input.blur(); sends('/back', e.now); };
  return e;
}

let game = null;
async function takes(version, seen) {
  try {
    const now = await loads(version);
    wrongs.clear();
    wrong('refused', '');
    if (game) game.takes(...now, () => seen && fetch(`/seen?${version}`));
    else game = window.game = field(...now, { wrong });
    if (!sending) numbers(await asks('/numbers'));
  } catch (error) { wrong('page', `the page kept what it had: ${error.message}`, error); }
}

new EventSource('/saves').addEventListener('saved', async (e) => {
  const { version, refused, seen, any } = JSON.parse(e.data);
  if (any && (!refused || !game)) await takes(version, seen);
  if (refused) wrong('refused', refused);
});
