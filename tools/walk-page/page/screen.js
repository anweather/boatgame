// Where on the screen things may stand and which half a thumb has: signs keep clear of the notch, of the words at the top and of what the thumbs hold at the bottom; the hand that walks and steers is the left one, or the right for whoever has said so. It measures, and decides nothing else.
const Sign = 31, Side = 46, Top = 84, Bottom = 60, OverTheThumbs = 176, Every = 160, Words = ['hint', 'news', 'house', 'sits', 'under'];

export const hand = { left: false, grabs: false };
export const follows = () => (hand.grabs ? -1 : 1);

const $ = (id) => globalThis.document?.getElementById(id), stands = (e) => !!e && (e.classList.contains('on') || Number(e.style.opacity) > 0.05) && e.textContent.trim() !== '';
const seen = { at: -1e9, top: 0, right: 0, bottom: 0, left: 0, words: 0, thumbs: false };

function probed() {
  const p = $('edges') ?? document.body.appendChild(Object.assign(document.createElement('div'), { id: 'edges' }));
  Object.assign(p.style, { position: 'fixed', visibility: 'hidden', pointerEvents: 'none', padding: 'env(safe-area-inset-top) env(safe-area-inset-right) env(safe-area-inset-bottom) env(safe-area-inset-left)' });
  return getComputedStyle(p);
}

export function edges() {
  const now = performance.now();
  if (now - seen.at < Every || !globalThis.document?.body) return seen;
  const p = probed();
  for (const k of ['Top', 'Right', 'Bottom', 'Left']) seen[k.toLowerCase()] = parseFloat(p[`padding${k}`]) || 0;
  seen.words = Math.max(0, ...Words.map($).filter(stands).map((e) => e.getBoundingClientRect().bottom));
  seen.thumbs = ['has-left', 'has-right'].some((id) => $(id)?.classList.contains('on'));
  return Object.assign(seen, { at: now });
}

export function kept([x, y], low = 0) {
  const e = edges(), top = Math.max(e.top + Top, e.words + Sign + 10), bottom = innerHeight - e.bottom - Math.max(low, e.thumbs ? OverTheThumbs : Bottom);
  return [Math.max(e.left + Side, Math.min(innerWidth - e.right - Side, x)), Math.max(top, Math.min(Math.max(top, bottom), y))];
}

const SignHalf = 30, UnderASign = 62;

export function clearOfFaces([x, y], faces, top = Top) {
  let at = y;
  for (const f of [...faces].sort((a, b) => b.y - a.y)) {
    if (Math.abs(f.x - x) >= f.r + SignHalf || at + UnderASign <= f.y - f.r || at - SignHalf >= f.y + f.r) continue;
    at = f.y - f.r - UnderASign;
  }
  if (at >= top) return [x, at];
  at = y;
  for (const f of [...faces].sort((a, b) => a.y - b.y)) if (Math.abs(f.x - x) < f.r + SignHalf && at + UnderASign > f.y - f.r && at - SignHalf < f.y + f.r) at = f.y + f.r + SignHalf;
  return [x, at];
}

export const rimmed = (right, y) => kept([right ? innerWidth : 0, y]);

export const walkingSide = (x) => (hand.left ? x >= innerWidth / 2 : x < innerWidth / 2);

export const thumbs = (words) => (hand.left ? words.replace(/\b(left|right) thumb/gi, (all, side) => all.replace(side, { left: 'right', right: 'left', Left: 'Right', Right: 'Left' }[side])) : words);
