// What stands over the picture when one is beside somebody with a mind: the game's round mark on them, three short things to do or say by one's thumb and one's own words under them, and, where the town has no lettering of its own (at sea), their line by their head; and three small dots over whoever is thinking of an answer. Plain buttons, no window, nothing that stays when nobody is near. It is told what to show and says what was pressed.
import { Says } from './says.js';
import { shown, worded } from './signs.js';

export const Icons = {
  meets: '<path d="M-11 -8.5H11V5H1L-5 11V5H-11Z"/><circle cx="-5" cy="-1.7" r="1.3" class="full"/><circle cx="0" cy="-1.7" r="1.3" class="full"/><circle cx="5" cy="-1.7" r="1.3" class="full"/>',
  gives: '<path d="M-14 6H-9L-5 8.5H2Q4.5 8.5 4 6H-2M4 6L9 2.5Q11.5 2 11 4.5L4 11.5H-6L-9 10H-14"/><rect x="-7" y="-6" width="8" height="8" rx="1.5" class="full"/><path class="pushes sways" d="M4 -6H12M9 -9L12 -6L9 -3"/>',
  do: '<path d="M-6 9V-1M-6 -1L-8 -5M-3 -1V-9M0 -1V-10M3 -1V-9M6 1V-6M-6 9H6V1"/>',
  say: '<path d="M-9 -7H9V4H-1L-5 9V4H-9Z"/>',
  leave: '<path d="M-9 0H7M2 -5L7 0L2 5"/>',
  own: '<path d="M-8 8L-6 2L5 -9L9 -5L-2 6Z"/>',
};
const svg = (name) => `<svg viewBox="-14 -14 28 28">${Icons[name]}</svg>`, make = (tag, more = {}) => Object.assign(document.createElement(tag), more);

export class Beside {
  constructor({ touch, chosen, typed, note }) {
    Object.assign(this, { touch, chosen, typed, note, at: null, offers: null });
    this.mark = make('b', { id: 'meets' });
    this.said = make('q', { id: 'said' });
    this.thought = make('i', { id: 'thinks', innerHTML: '<b></b><b></b><b></b>' });
    this.list = make('div', { id: 'offers' });
    this.form = make('form', { id: 'own' });
    this.form.innerHTML = `<input id="own-words" maxlength="200" autocomplete="off" autocapitalize="sentences" enterkeyhint="send" aria-label="${Says.ownWords}" placeholder="${Says.ownWords}"><button type="submit">${Says.send}</button><p></p>`;
    this.form.addEventListener('submit', (e) => {
      e.preventDefault();
      const text = this.words.value.trim();
      this.writes(false);
      if (text) this.typed(text);
    });
    this.words.addEventListener('keydown', (e) => {
      e.stopPropagation();
      if (e.key === 'Escape') this.writes(false), this.redraws();
    });
    this.keys = (e) => {
      if (!this.offers || e.target.closest?.('input, textarea')) return;
      const i = ['Digit1', 'Digit2', 'Digit3', 'Digit4'].indexOf(e.code);
      if (i < 0) return;
      e.preventDefault();
      this.picks(i);
    };
    addEventListener('keydown', this.keys);
    shown.add((this.stands = () => (this.at ? [{ mark: this.kind, at: this.at }] : [])));
    document.body.append(this.mark, this.said, this.thought, this.list, this.form);
  }

  get words() {
    return this.form.querySelector('input');
  }

  marks(at, kind = 'meets', away = false) {
    this.mark.classList.toggle('away', !!away);
    this.at = at;
    const text = svg(kind) + (away ? '' : worded(kind));
    if (this.laid !== text) this.mark.innerHTML = this.laid = text;
    this.kind = kind;
    this.mark.classList.toggle('on', !!at);
    if (at) this.mark.style.transform = `translate(${at[0].toFixed(1)}px, ${at[1].toFixed(1)}px)`;
  }

  thinks(at) {
    this.thought.classList.toggle('on', !!at);
    if (at) this.thought.style.transform = `translate(${Math.max(40, Math.min(innerWidth - 40, at[0])).toFixed(1)}px, ${Math.max(70, at[1]).toFixed(1)}px)`;
  }

  says(at, text) {
    if (text && this.said.textContent !== text) this.said.textContent = text;
    this.said.classList.toggle('on', !!(text && at));
    if (!text || !at) return;
    if (this.measured !== text) Object.assign(this, { measured: text, high: this.said.offsetHeight });
    const box = this.taken(), low = box?.height ? box.top - 8 : innerHeight - 20, top = Math.max(64, Math.min(at[1] - 30, at[1] + 22 - this.high, low - this.high));
    this.said.style.transform = `translate(${Math.max(142, Math.min(innerWidth - 142, at[0])).toFixed(1)}px, ${top.toFixed(1)}px)`;
  }

  shows(offers, name = '') {
    this.offers = offers;
    this.name = name;
    if (offers && !this.touch && document.pointerLockElement) document.exitPointerLock();
    this.redraws();
  }

  taken() {
    return this.offers ? (this.box ??= this.list.getBoundingClientRect()) : null;
  }

  kept() {
    const bar = document.getElementById('bar');
    if (!(performance.now() - this.barAt < 1000)) Object.assign(this, { barAt: performance.now(), bar: bar?.getBoundingClientRect() });
    const mark = this.at && { left: this.at[0] - 30, top: this.at[1] - 30, width: 60, height: 60 };
    return [this.taken(), this.bar, mark].filter((b) => b?.width);
  }

  waits(on) {
    this.list.classList.toggle('waits', on);
  }

  redraws() {
    const { offers } = this;
    document.body.classList.toggle('beside', !!offers);
    this.waits(false);
    this.list.classList.toggle('on', !!offers);
    if (!offers) return void this.writes(false);
    const key = (i) => (this.touch ? '' : `<kbd>${i + 1}</kbd>`), rows = offers.map((o, i) => {
      const b = make('button', { type: 'button', innerHTML: `${svg(o.do === 'leave' ? 'leave' : o.do === 'say' ? 'say' : 'do')}<span></span>${key(i)}` });
      b.querySelector('span').textContent = o.say;
      if (o.do === 'leave') b.classList.add('leave'), b.setAttribute('aria-label', o.say);
      b.classList.toggle('deed', o.do !== 'say' && o.do !== 'leave');
      b.addEventListener('click', () => this.picks(i));
      return b;
    }), own = make('button', { type: 'button', className: 'own', innerHTML: `${svg('own')}<span>${Says.ownWords}</span>${key(offers.length)}` });
    own.setAttribute('aria-label', Says.ownWords);
    own.addEventListener('click', () => this.picks(offers.length));
    this.list.replaceChildren(...(this.name ? [make('p', { textContent: this.name })] : []), ...rows, own);
    this.box = null;
  }

  picks(i) {
    const { offers } = this;
    if (!offers || this.list.classList.contains('waits')) return;
    if (i >= offers.length) return this.writes(true);
    this.waits(true);
    this.chosen(offers[i]);
  }

  writes(on) {
    this.form.classList.toggle('on', on);
    this.list.classList.toggle('on', !on && !!this.offers);
    if (on) {
      this.form.querySelector('p').textContent = this.note();
      this.words.value = '';
      this.words.focus();
    } else this.words.blur();
  }

  get writing() {
    return this.form.classList.contains('on');
  }

  ends() {
    removeEventListener('keydown', this.keys);
    shown.delete(this.stands);
    document.body.classList.remove('beside');
    for (const e of [this.mark, this.said, this.thought, this.list, this.form]) e.remove();
  }
}
