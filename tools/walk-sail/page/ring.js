// The marks over the picture: the game's ring on what a hand can take, with what is inside it (a mouse with one button down, a finger that stays, a plus where a thing goes in), the small rings along the empty places of the raft, and the sign of what the hands have hold of with the ways it moves. The word under a sign is signs.js's, which also says how long it stays. It is told each frame where they are; it decides nothing.
import { Says } from './says.js';
import { edges } from './screen.js';
import { learnt, shown, worded } from './signs.js';

const Rim = 47, Grabs = 'M-6 9V-1M-6 -1L-8 -5M-3 -1V-9M0 -1V-10M3 -1V-9M6 1V-6M-6 9H6V1', takes = `<g class="takes"><circle cx="8.5" cy="8" r="7.5" class="under"/><path transform="translate(8.6 8) scale(0.56)" d="${Grabs}"/></g>`, Flame = 'M8 12Q2 10 5 4Q6 6 7 5Q6 1 9 -1Q9 3 11.5 5.5Q14 10 8 12Z';
export const Marks = {
  mouse: '<path class="stays" d="M-7 13.5H7"/><path class="pushes" d="M-3.5 -20V-13M-6.5 -16L-3.5 -13L-0.5 -16"/><g><rect x="-7" y="-10" width="14" height="20" rx="7"/><path d="M-7 -2H7M0 -10V-2"/><path class="full" d="M-7 -2V-3A7 7 0 0 1 0 -10V-2Z"/></g>',
  finger: `<path d="${Grabs}"/>`,
  plus: '<path d="M-7 0H7M0 -7V7"/>',
  puts: '<path class="wide full" d="M-9 -9.5H9"/><path class="pushes" d="M0 -5V4M-4 0.5L0 4.5L4 0.5"/><path stroke-dasharray="2.6 2.6" d="M-12 7.5H12V12.5H-12Z"/>',
  tiller: '<circle r="7.8"/><path d="M3.0 0.0L12.0 0.0M2.1 2.1L8.5 8.5M0.0 3.0L0.0 12.0M-2.1 2.1L-8.5 8.5M-3.0 0.0L-12.0 0.0M-2.1 -2.1L-8.5 -8.5M-0.0 -3.0L-0.0 -12.0M2.1 -2.1L8.5 -8.5"/><circle r="2.8" class="full"/>',
  helm: '<g class="turns"><circle r="12"/><path d="M0 -4V-19M0 4V19M-4 0H-19M4 0H19M-3 -3L-13 -13M3 3L13 13M3 -3L13 -13M-3 3L-13 13"/><circle r="3.6" class="full"/></g>',
  sail: '<path d="M-5 -13V11M-6 -11H9"/><path class="full" d="M-3 -10H8L6 1L-3 -1Z"/><path class="pushes sways" d="M-1 8H12M2 5L-1 8L2 11M9 5L12 8L9 11"/>',
  lowers: '<path d="M-3 -11V9M-9 -9H4"/><path class="full" d="M-8 -8V1L3 3V-8Z"/><path class="pushes" d="M9 -7V7M6 4L9 7L12 4"/>',
  hoists: '<path d="M-3 -11V9M-9 -9H4"/><path class="full" d="M-8 -8V1L3 3V-8Z"/><path class="pushes" d="M9 7V-7M6 -4L9 -7L12 -4"/>',
  rests: '<path class="wide" d="M-12 -1L12 -1"/><path d="M-10 10L-4 -6M-4 10L-10 -6M4 10L10 -6M10 10L4 -6"/><path class="pushes" d="M0 -13V-5M-3 -8L0 -5L3 -8"/>',
  pole: '<path class="wide full" d="M-12 -3H12"/><circle cx="-8" cy="-8.5" r="2.4"/><path d="M-8 -1V5M-8 5L-10.5 11M-8 5L-5.5 11"/><g opacity="0.6"><circle cx="8" cy="-8.5" r="2.4"/><path d="M8 -1V5M8 5L10.5 11M8 5L5.5 11"/></g>',
  hauls: '<circle cx="5" cy="-10" r="2.6"/><path d="M7.6 -10V4M2.4 -10L-3 -1"/><circle cx="-7" cy="-5.5" r="2.6" class="full"/><path d="M-7 -2.5L-8 4M-7 -1.5L-3 -1M-8 4L-10.5 11M-8 4L-4 10.5"/><path class="pushes" d="M1.5 1V10M-1.5 7L1.5 10L4.5 7"/>',
  lamp: `<g transform="translate(-3.5 -2)"><path d="M-3 -7Q0 -13 3 -7M-4 -7H4M-4 8H4M-4 -7L-5 8M4 -7L5 8"/><circle cy="1.5" r="2.8" class="full"/></g>${takes}`,
  hangs: '<path d="M-12 -10Q0 -6 12 -10"/><path d="M-3 -1Q0 -8 3 -1"/><path d="M-4 -1H4L5 7Q0 11 -5 7Z"/><circle cy="4" r="2" class="full"/><path class="pushes" d="M10 7V-3M7 0L10 -3L13 0"/>',
  boards: '<path class="full" d="M-11 5H11L8 10H-8Z"/><path d="M-1 5V-12M-1 -11L9 2H-1M-1 -7L-8 2H-1"/>',
  pipe: `<path d="M-12 -11L0 0"/><circle cx="3" cy="3" r="4.8" transform="translate(-1 -1)" class="flame"/>${takes}`,
  pumps: `<path class="full" d="M1 1C-1 -3 -5 -5 -8 -3.5L-8 5.5C-5 7 -1 5 1 1Z"/><path d="M-8 -3.5L-12 -5.5M-8 5.5L-12 7.5M1 1H4.5"/><path class="flame" d="${Flame}"/><path class="pushes" d="M-6 -13V-7.5M-9 -10L-6 -7L-3 -10"/>`,
  blows: `<circle cx="-9" cy="-8" r="2.8"/><path d="M-9 -5V3M-9 3L-12 11M-9 3L-6 11M-9 -2L-3 -5"/><path d="M-6 -8L3 -3"/><circle cx="7" cy="-1" r="4.6" class="full"/><path class="flame" transform="translate(-0.5 6) scale(0.62)" d="${Flame}"/>`,
  stone: '<path class="full" d="M-7 5L-9 -1L-3 -7L5 -6L9 0L6 6Z"/>',
  saws: '<path class="full" d="M-7 -8L12 -5V-1.5L10 0.5L8.2 -1.7L6.2 0.5L4.4 -1.7L2.4 0.5L0.6 -1.7L-1.4 0.5L-3.2 -1.7L-5.2 0.5L-7 -1.5Z"/><path d="M-7 -8.5C-14 -9.5 -14 1 -7 0.5Z"/><path d="M-3 4V12H9V4"/><path class="pushes sways" d="M-1 8H-11M-8 5L-11 8L-8 11M7 8H13M10.5 5L13.5 8L10.5 11"/>',
  frond: '<path d="M-5 11Q-3 0 6 -11M-3 3L-10 0M-2 -1L-8 -6M1 -5L-3 -11M-3 3L5 4M-1 -1L8 -1M2 -5L10 -6"/>',
  aboard: '<path class="full" d="M-12 5H12L9 10H-9Z"/><path d="M-13 13Q-10 11 -7 13T-1 13T5 13T11 13"/><path d="M-7 1Q-5 -6 1 -13M-6 -3L-12 -5M-4 -7L-9 -11M-6 -3L0 -3.5M-3 -8L3 -8"/><path class="pushes" d="M8 -9V1M5 -2L8 1.5L11 -2"/>',
  dips: '<path d="M-9 1Q-9 11 0 11T9 1M-11 1H11"/><path d="M1 5Q1 -4 5 -11M2 -3L-3 -7M3 -6L8 -5"/><path class="pushes" d="M-7 -12V-4M-10 -7L-7 -4L-4 -7"/>',
  throws: '<circle cx="-7" cy="-4" r="2.8"/><path d="M-7 -1V5M-7 5L-10 12M-7 5L-3.5 11.5M-7 0.5L-2 -4.5M-7 0.5L-11 3"/><circle cx="1.5" cy="-8" r="2.6" class="full"/><path class="flies" stroke-dasharray="2 2.6" d="M5 -9Q11 -8 12 3"/><path class="flies" d="M9 1L12 4L14 0.5"/>',
  points: '<path class="pin" d="M0 21L-7 11.5A13 13 0 1 1 7 11.5Z"/><path d="M-8.5 0Q0 -8.5 8.5 0Q0 8.5 -8.5 0Z"/><circle r="2.9" class="dot"/>',
  oars: '<g class="strokes"><path d="M-2 -9L-6 2M2 -9L6 2"/><path class="wide" d="M-6 3L-8 9M6 3L8 9"/></g>',
  rises: '<circle cx="0" cy="-7" r="2.6" class="full"/><path d="M0 -4V4M0 4L-3 11M0 4L3 11M-4 0L0 -2L4 0"/><path class="pushes" d="M9 6V-8M6 -5L9 -8L12 -5"/>',
  steps: '<circle cx="0" cy="-8" r="2.6" class="full"/><path d="M0 -5V2M0 2L-3 8M0 2L3 8M-4 -1L0 -3L4 -1"/><path d="M-10 11H10"/>',
  eye: '<path d="M-10 0Q0 -9 10 0Q0 9 -10 0Z"/><circle r="3" class="full"/>',
  hand: '<circle cx="-2" cy="-10" r="2.6" class="full"/><path d="M-2 -7V-1M-2 -1L-4.5 5M-2 -1L0.5 5M-2 -5.5L-6 -2M-2 -5.5L2.5 -9L4 -13"/><path class="pushes sways" d="M7 -13Q9.5 -10.5 8.5 -7M11 -14Q14 -10 12 -5"/><path class="full" d="M-11 6H9L6 11H-8Z"/>',
  storms: '<path class="full" d="M-11 -5A4 4 0 0 1 -9 -12A5 5 0 0 1 0 -12A3.6 3.6 0 0 1 1 -5Z"/><path class="flame" d="M-5 -4L-8 2H-5L-7 8L-1 0H-4L-2 -4Z"/><path d="M5 -4V10M2 -3H11"/><path class="full" d="M4 -3H11V4L4 3Z"/><path class="pushes" d="M-5 9V12"/>',
  fetches: '<circle cx="-8" cy="-2" r="2.6" class="full"/><path d="M-8 1V6M-8 6L-10.5 12M-8 6L-5.5 12M-8 2.5L-12 -1M-8 2.5L-4 -1"/><path class="pushes sways" d="M11 10V-5A5 5 0 0 0 1 -5V2M-2.5 -1L1 3L4.5 -1"/>',
  saves: '<circle cx="-4" cy="-5" r="2.8" class="full"/><path d="M-4 -2V4M-4 0L-9 -4M-4 0L1 -4"/><path d="M-13 6Q-10 3 -7 6T-1 6T5 6M-11 11Q-8 8 -5 11T1 11T7 11"/><path class="pushes" d="M9.5 3V-10M6 -6.5L9.5 -10L13 -6.5"/>',
  hooks: `<g transform="translate(0 -3) scale(0.82)"><path d="${Grabs}"/></g><path d="M-13 9Q-10 6 -7 9T-1 9T5 9T11 9M-10 13Q-7 10 -4 13T2 13T8 13"/>`,
  wave: '<circle cx="-2" cy="-7" r="2.8" class="full"/><path d="M-2 -4V3M-2 3L-5 11M-2 3L1 11M-2 -2L-6 2M-2 -2L3 -6L4.5 -11"/><path class="pushes sways" d="M8 -12Q10.5 -9.5 9.5 -6M12 -13.5Q15 -9 13 -4"/>',
  sit: '<circle cx="-3" cy="-8" r="2.8" class="full"/><path d="M-3 -5V3H4V11M-3 -2L3 0"/><path class="wide" d="M-8 6H0M-7 6V12"/><path class="pushes" d="M9 -10V0M6 -3L9 0L12 -3"/>',
  getson: '<circle cx="-7" cy="-9" r="2.6" class="full"/><path d="M-7 -6V1M-7 1L-10 7M-7 1L-4 7M-7 -4L-3 -2"/><path class="full" d="M-1 8H13L10 12H1Z"/><path class="pushes sways" d="M-1 -5Q6 -9 7.5 2M4 -1L7.5 3L11 -1"/>',
  letsgo: '<circle cx="-3" cy="3" r="6"/><path d="M-3 0V-7M-3 6V13M-6 3H-13M0 3H7M-5 1L-10 -4M-1 5L4 10M-5 5L-10 10"/><circle cx="-3" cy="3" r="2.2" class="full"/><path class="pushes" d="M5 -5L12 -12M7 -12H12V-7"/>',
  bow: '<path d="M-13 13Q-10 11 -7 13T-1 13T5 13T11 13"/><path class="full" d="M-12 6H7L13 3L8 10H-9Z"/><circle cx="3" cy="-8" r="2.6"/><path d="M3 -5V1H9V5M3 -3L8 -4"/><path class="pushes sways" d="M9 -12L14 -9.5L9 -7"/>',
  look: '<path class="wide" d="M-7 -14V13"/><circle cx="1" cy="-8" r="2.6" class="full"/><path d="M1 -5V3M1 3L-2 11M1 3L4 11M1 -3L-6 -4M1 -4L5 -9"/><path class="pushes sways" d="M9 -11L14 -8.5L9 -6"/>',
  tends: '<path d="M-3 -12V9M-9 -10H5"/><path class="full" d="M-8 -9V0L4 3V-9Z"/><path d="M4 3L11 9"/><path class="pushes" d="M12 -7V5M9 -4L12 -7L15 -4M9 2L12 5L15 2"/>',
  shows: '<path d="M-13 3Q-4 -6 5 3Q-4 12 -13 3Z"/><circle cx="-4" cy="3" r="2.8" class="full"/><path class="pushes sways" d="M3 -9H13M9 -13L13 -9L9 -5"/>',
  askrow: '<circle cx="-7" cy="-5" r="2.8" class="full"/><path d="M-7 -2V6M-7 6L-10 12M-7 6L-4 12M-7 0L-1 -3"/><path d="M2 -12H14V-3H8L5 0V-3H2Z"/><path class="wide" d="M4 10L13 3"/>',
  drops: `<path d="${Grabs}"/><path class="pushes" d="M11 -4V8M8 5L11 8L14 5"/>`,
};
export const Ways = { side: '<path d="M-30 0L-23 -6M-30 0L-23 6M30 0L23 -6M30 0L23 6"/>', up: '<path d="M0 -30L-6 -23M0 -30L6 -23M0 30L-6 23M0 30L6 23"/>' };
export const Rope = `<path class="rail" d="M16 -24V24"/><path class="best" d="M16 -7V7"/><circle class="full out" cx="16" r="4"/><text x="-5" y="-14">${Says.ropeOut}</text><text x="-5" y="22">${Says.ropeIn}</text>`;
const svg = (inner, half) => `<svg viewBox="${-half} ${-half} ${2 * half} ${2 * half}">${inner}</svg>`;

export class Ring {
  static all = new Set();

  static near(x, y, far = 50) {
    return [...Ring.all].some((r) => [r.ring, r.offer].some((e) => e.at && Math.hypot(e.at[0] - x, e.at[1] - y) < far));
  }

  constructor() {
    Ring.all.add(this);
    this.over = document.createElement('div');
    this.over.id = 'rings';
    this.over.innerHTML = `<b id="ring"></b><b id="offer"></b>${`<i>${svg(Marks.finger, 14)}</i>`.repeat(2)}<u id="has-left"></u><u id="has-right"></u><s id="legs"></s><q id="heard"></q>`;
    document.body.append(this.over);
    this.ring = this.over.querySelector('#ring');
    this.offer = this.over.querySelector('#offer');
    this.small = [...this.over.querySelectorAll('i')];
    this.has = [this.over.querySelector('#has-left'), this.over.querySelector('#has-right')];
    this.legs = this.over.querySelector('#legs');
    this.words = this.over.querySelector('#heard');
    shown.add(() => this.stand());
  }

  stand() {
    const round = [[this.ring, this.mark], [this.offer, this.offered]].filter(([e, mark]) => mark && e.at).map(([e, mark]) => ({ mark, at: e.at }));
    return [...round, ...this.has.filter((e) => e.classList.contains('on')).map((e) => {
      const b = e.getBoundingClientRect();
      return { mark: e.mark, at: [b.left + b.width / 2, b.top + 39], held: true };
    })];
  }

  put(e, at) {
    const on = !!at && at[0] > -40 && at[1] > -40 && at[0] < innerWidth + 40 && at[1] < innerHeight + 40;
    e.classList.toggle('on', on);
    e.at = on ? at : null;
    if (!on) return;
    e.style.transform = `translate(${at[0].toFixed(1)}px, ${at[1].toFixed(1)}px)`;
    e.classList.toggle('low', at[1] > innerHeight - 74);
    const word = e.querySelector(':scope > span'), half = word ? (e.half ??= word.offsetWidth / 2 + 6) : 0, safe = edges();
    if (e === this.ring || e === this.offer) for (const [k, is] of [['to-left', at[0] <= safe.left + Rim], ['to-right', at[0] >= innerWidth - safe.right - Rim]]) e.classList.toggle(k, is);
    if (word) word.style.translate = `${Math.max(safe.left + half - at[0], Math.min(0, innerWidth - safe.right - half - at[0])).toFixed(0)}px 0`;
  }

  lays(e, mark) {
    const text = mark ? svg(Marks[mark], 14) + worded(mark) : '';
    if (e.laid === text) return;
    e.innerHTML = e.laid = text;
    e.half = null;
  }

  on(at, mark = null) {
    this.lays(this.ring, mark);
    this.mark = mark;
    this.put(this.ring, at);
  }

  offers(at, mark = null) {
    const says = at ? mark : null;
    if (says) this.lays(this.offer, says);
    this.offered = says;
    this.put(this.offer, at);
  }

  warns(on) {
    this.over.classList.toggle('warns', on);
  }

  gaps(all) {
    this.small.forEach((e, i) => this.put(e, all[i]));
  }

  holds(left, right) {
    [left, right].forEach((said, i) => {
      const e = this.has[i], word = said ? worded(said.mark) : '', key = said ? `${said.mark} ${said.ways} ${said.keys ?? ''} ${word}` : '';
      if (!said && e.classList.contains('on')) learnt.used(e.mark);
      e.classList.toggle('on', !!said);
      e.classList.toggle('asks', !!said?.asks);
      e.classList.toggle('two', said?.best !== undefined);
      e.classList.toggle('well', !!said?.well);
      if (said?.best !== undefined) e.style.setProperty('--best', `${(-said.best * 24).toFixed(1)}px`);
      if (!said) return;
      const slides = said.at ?? said.up;
      if (slides !== undefined && slides !== null) {
        e.style.setProperty('--over', `${((said.at ?? 0) * 24).toFixed(1)}px`);
        e.style.setProperty('--turn', `${((said.at ?? 0) * 38).toFixed(1)}deg`);
        e.style.setProperty('--out', `${(-(said.up ?? 0) * 24).toFixed(1)}px`);
      }
      if (e.key === key) return;
      e.key = key;
      e.innerHTML = `${svg(`${slides === undefined || slides === null ? '' : said.mark === 'helm' ? '' : said.ways === 'side' ? '<path class="rail" d="M-24 14H24M0 10V18"/><circle class="full over" cy="14" r="4"/>' : Rope}${Marks[said.mark] ?? ''}${said.ways.split(' ').map((w) => Ways[w]).join('')}`, 32)}${said.keys ? `<span>${said.keys.split('').map((k) => `<kbd>${k}</kbd>`).join('')}</span>` : ''}${word.replace(/span>/g, 'em>')}`;
      e.mark = said.mark;
    });
  }

  walks(keys) {
    const text = !keys ? '' : keys === 'thumb' ? `<em>${svg('<circle r="26"/><circle r="9" class="full slides"/>', 32)}</em>${worded('walk')}` : keys.split('').map((k) => `<kbd class="k${k}">${k}</kbd>`).join('');
    if (this.walked === text) return;
    this.walked = text;
    this.legs.innerHTML = text;
    this.legs.className = !keys ? '' : keys === 'thumb' ? 'on thumb' : 'on';
  }

  says(at, words) {
    if (words && this.words.textContent !== words) this.words.textContent = words;
    this.put(this.words, words && at ? [Math.max(142, Math.min(innerWidth - 142, at[0])), Math.max(110, at[1])] : null);
  }
}
