// The marks over the picture: the game's ring on what a hand can take, with what is inside it (a mouse with one button down, a finger that stays, a plus where a thing goes in), the small rings along the empty places of the raft, and the sign of what the hands have hold of with the ways it moves. Lines only, no words. It is told each frame where they are; it decides nothing.
const Marks = {
  mouse: '<path class="stays" d="M-7 13.5H7"/><path class="pushes" d="M-3.5 -20V-13M-6.5 -16L-3.5 -13L-0.5 -16"/><g><rect x="-7" y="-10" width="14" height="20" rx="7"/><path d="M-7 -2H7M0 -10V-2"/><path class="full" d="M-7 -2V-3A7 7 0 0 1 0 -10V-2Z"/></g>',
  finger: '<circle r="4.5" class="full"/><circle class="taps" r="10"/>',
  plus: '<path d="M-7 0H7M0 -7V7"/>',
  puts: '<path d="M0 -11V-5M-3 -8H3"/><circle cy="3" r="4.5" class="full"/><circle cy="3" class="taps" r="8"/>',
  tiller: '<path d="M-8 6L4 -4"/><circle cx="6" cy="-6" r="3" class="full"/>',
  helm: '<g class="swings"><path class="wide" d="M0 24V-8"/><path d="M-4 -8C-7 -15 -3 -19 0 -19C4 -19 7 -15 4 -8Z" class="full"/></g><path class="rail" d="M-24 -4A34 34 0 0 1 24 -4"/>',
  sail: '<path d="M0 9V-9M-7 -8H7M-6 -8V4H6V-8"/>',
  lowers: '<path d="M-3 -11V9M-9 -9H4"/><path class="full" d="M-8 -8V1L3 3V-8Z"/><path class="pushes" d="M9 -7V7M6 4L9 7L12 4"/>',
  hoists: '<path d="M-3 -11V9M-9 5H4M-8 6L3 8"/><path class="pushes" d="M9 7V-7M6 -4L9 -7L12 -4"/>',
  rests: '<path class="wide" d="M-12 -1L12 -1"/><path d="M-10 10L-4 -6M-4 10L-10 -6M4 10L10 -6M10 10L4 -6"/><path class="pushes" d="M0 -13V-5M-3 -8L0 -5L3 -8"/>',
  pole: '<path class="wide" d="M-10 5L10 -5"/><path d="M-9 9V3M9 -1V-9"/>',
  hauls: '<path d="M-11 -10Q0 -3 11 -10"/><path class="pushes" d="M0 -4V10M-4 6L0 10L4 6"/>',
  lamp: '<path d="M-3 -7Q0 -13 3 -7M-4 -7H4M-4 8H4M-4 -7L-5 8M4 -7L5 8"/><circle cy="1.5" r="2.8" class="full"/><path class="pushes" d="M-8 -3L-11 -5M-8.5 2H-12M8 -3L11 -5M8.5 2H12"/>',
  hangs: '<path d="M-12 -10Q0 -6 12 -10"/><path d="M-3 -1Q0 -8 3 -1"/><path d="M-4 -1H4L5 7Q0 11 -5 7Z"/><circle cy="4" r="2" class="full"/><path class="pushes" d="M10 7V-3M7 0L10 -3L13 0"/>',
  boards: '<path class="full" d="M-11 5H11L8 10H-8Z"/><path d="M-1 5V-12M-1 -11L9 2H-1M-1 -7L-8 2H-1"/>',
  pipe: '<path d="M-12 -9L1 2"/><circle cx="5.5" cy="6" r="6"/><path d="M3 4Q4 2 6 2.5"/>',
  pumps: '<path d="M-9 9H5M-9 9L-7 -1H3L5 9M-7 -1H7"/><path class="pushes" d="M-2 -13V-5M-5 -8L-2 -5L1 -8"/>',
  blows: '<path d="M-12 -9L-1 -4"/><circle cx="4.5" cy="-2" r="5.5"/><path class="full" d="M-1 12Q5 5 11 12Z"/>',
  stone: '<path class="full" d="M-7 5L-9 -1L-3 -7L5 -6L9 0L6 6Z"/>',
  saws: '<path class="wide" d="M-10 2H10"/><path d="M-10 6V-4M10 6V-4M-7 4L-5 2L-3 4L-1 2L1 4L3 2L5 4L7 2"/><path class="pushes" d="M-3 -8H-11M-8 -11L-11 -8L-8 -5M3 -8H11M8 -11L11 -8L8 -5"/>',
  frond: '<path d="M-5 11Q-3 0 6 -11M-3 3L-10 0M-2 -1L-8 -6M1 -5L-3 -11M-3 3L5 4M-1 -1L8 -1M2 -5L10 -6"/>',
  aboard: '<circle cx="-7" cy="9" r="3"/><circle cy="9" r="3"/><circle cx="7" cy="9" r="3"/><path d="M4 5Q4 -3 8 -11M5 -1L0 -5M6 -5L2 -9M5 0L10 -2M6 -5L11 -7"/><path class="pushes" d="M-7 -10V1M-10 -2L-7 1L-4 -2"/>',
  dips: '<path d="M-9 1Q-9 11 0 11T9 1M-11 1H11"/><path d="M1 5Q1 -4 5 -11M2 -3L-3 -7M3 -6L8 -5"/><path class="pushes" d="M-7 -12V-4M-10 -7L-7 -4L-4 -7"/>',
  throws: '<path d="M-11 7Q-2 -14 9 1M4 0L9 1L10 -4"/><path d="M-3 10Q0 7 3 10T9 10"/>',
  points: '<path d="M0 -11V4M-6 -2L0 5L6 -2M-7 11H7"/>',
  oars: '<g class="strokes"><path d="M-2 -9L-6 2M2 -9L6 2"/><path class="wide" d="M-6 3L-8 9M6 3L8 9"/></g>',
  rises: '<circle cx="0" cy="-7" r="2.6" class="full"/><path d="M0 -4V4M0 4L-3 11M0 4L3 11M-4 0L0 -2L4 0"/><path class="pushes" d="M9 6V-8M6 -5L9 -8L12 -5"/>',
  steps: '<circle cx="0" cy="-8" r="2.6" class="full"/><path d="M0 -5V2M0 2L-3 8M0 2L3 8M-4 -1L0 -3L4 -1"/><path d="M-10 11H10"/>',
  eye: '<path d="M-10 0Q0 -9 10 0Q0 9 -10 0Z"/><circle r="3" class="full"/>',
  hand: '<path d="M-6 9V-1M-6 -1L-8 -5M-3 -1V-9M0 -1V-10M3 -1V-9M6 1V-6M-6 9H6V1"/>',
};
const Ways = { side: '<path d="M-30 0L-23 -6M-30 0L-23 6M30 0L23 -6M30 0L23 6"/>', up: '<path d="M0 -30L-6 -23M0 -30L6 -23M0 30L-6 23M0 30L6 23"/>' };
const svg = (inner, half) => `<svg viewBox="${-half} ${-half} ${2 * half} ${2 * half}">${inner}</svg>`;

export class Ring {
  constructor() {
    this.over = document.createElement('div');
    this.over.id = 'rings';
    this.over.innerHTML = `<b id="ring"></b><b id="offer"></b>${'<i></i>'.repeat(15)}<u id="has-left"></u><u id="has-right"></u><s id="legs"></s><q id="heard"></q><b id="pointing">${svg(Marks.points, 14)}</b>`;
    document.body.append(this.over);
    this.ring = this.over.querySelector('#ring');
    this.offer = this.over.querySelector('#offer');
    this.pointing = this.over.querySelector('#pointing');
    this.small = [...this.over.querySelectorAll('i')];
    this.has = [this.over.querySelector('#has-left'), this.over.querySelector('#has-right')];
    this.legs = this.over.querySelector('#legs');
    this.words = this.over.querySelector('#heard');
  }

  put(e, at) {
    const on = !!at && at[0] > -40 && at[1] > -40 && at[0] < innerWidth + 40 && at[1] < innerHeight + 40;
    e.classList.toggle('on', on);
    if (on) e.style.transform = `translate(${at[0].toFixed(1)}px, ${at[1].toFixed(1)}px)`;
  }

  on(at, mark = null) {
    if (this.mark !== mark) this.ring.innerHTML = mark ? svg(Marks[mark], 14) : '';
    this.mark = mark;
    this.put(this.ring, at);
  }

  offers(at, mark = null) {
    const says = at ? mark : null;
    if (this.offered !== says && says) this.offer.innerHTML = svg(Marks[says], 14);
    this.offered = says;
    this.put(this.offer, at);
  }

  points(at, mark) {
    if (mark) this.pointing.style.setProperty('--mark', mark);
    this.put(this.pointing, at);
  }

  warns(on) {
    this.over.classList.toggle('warns', on);
  }

  gaps(all) {
    this.small.forEach((e, i) => this.put(e, all[i]));
  }

  holds(left, right) {
    [left, right].forEach((said, i) => {
      const e = this.has[i], key = said ? `${said.mark} ${said.ways} ${said.keys ?? ''}` : '';
      e.classList.toggle('on', !!said);
      e.classList.toggle('asks', !!said?.asks);
      if (!said) return;
      const slides = said.at ?? said.up;
      if (slides !== undefined && slides !== null) {
        e.style.setProperty('--over', `${((said.at ?? 0) * 24).toFixed(1)}px`);
        e.style.setProperty('--turn', `${((said.at ?? 0) * 38).toFixed(1)}deg`);
        e.style.setProperty('--out', `${(-(said.up ?? 0) * 24).toFixed(1)}px`);
      }
      if (e.key === key) return;
      e.key = key;
      e.innerHTML = `${svg(`${slides === undefined || slides === null ? '' : said.mark === 'helm' ? '' : said.ways === 'side' ? '<path class="rail" d="M-24 14H24M0 10V18"/><circle class="full over" cy="14" r="4"/>' : '<path class="rail" d="M16 -24V24"/><circle class="full out" cx="16" r="4"/>'}${Marks[said.mark] ?? ''}${said.ways.split(' ').map((w) => Ways[w]).join('')}`, 32)}${said.keys ? `<span>${said.keys.split('').map((k) => `<kbd>${k}</kbd>`).join('')}</span>` : ''}`;
    });
  }

  walks(keys) {
    const text = !keys ? '' : keys === 'thumb' ? `<em>${svg('<circle r="26"/><circle r="9" class="full slides"/>', 32)}</em>` : keys.split('').map((k) => `<kbd class="k${k}">${k}</kbd>`).join('');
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
