// The one page before the bench (the page `a-day-above-the-clouds`): the day's name, one button, and the choice to have the few words written under the picture. Everything is sent for and made while one still reads, and the day begins with the click, or as soon after as the bench is there.
import { Day } from './day.js';
import { Long } from './dayplan.js';

const DayLong = 86400000, asked = (name) => new RegExp(`[#&]${name}=(\\d+)`).exec(location.hash)?.[1];

export async function fronted({ state, enter, place, $, shown, touch }) {
  const front = $('front'), sit = $('sit-down'), words = $('front-words'), day = new Day({ number: Number(asked('day') ?? Math.floor(Date.now() / DayLong) % 4096), second: Number(asked('at') ?? 0) % Long, words: { said: $('day-said'), on: () => state.words.under > 0 } });
  state.day = Object.assign(day, { waits: true });
  if (localStorageOf('words under') === null) state.words.under = 1;
  words.checked = $('words-under').checked = state.words.under > 0;
  words.addEventListener('change', () => $('words-under').checked !== words.checked && $('words-under').click());
  front.classList.add('on');
  let wants = false;
  const begins = () => {
    if (!wants || !day.whole) return;
    front.classList.add('gone');
    setTimeout(() => front.classList.remove('on'), 2600);
    day.waits = false;
    day.sit();
  };
  sit.addEventListener('click', () => {
    wants = true;
    sit.disabled = true;
    sit.textContent = 'One moment, it is a long way up';
    begins();
  }, { once: true });
  const watch = setInterval(() => {
    const { mountain } = window.walk;
    if (mountain?.heaven && day.waits) mountain.heaven.much = 1;
    day.whole = day.ready && !!mountain.heaven?.stands && state.left < 40;
    if (day.whole) begins();
    if (!day.waits) clearInterval(watch);
  }, 120);
  addEventListener('pointermove', () => {
    document.body.classList.remove('still');
    clearTimeout(state.stillFor);
    state.stillFor = setTimeout(() => day.sits && document.body.classList.add('still'), 2200);
  });
  await enter(place, null, false, 'seat');
  shown('hint', false);
  return touch;
}

function localStorageOf(name) {
  try {
    return localStorage.getItem(name);
  } catch {
    return null;
  }
}
