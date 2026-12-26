// What every kit's table shares: the wooden table fitted to the screen, the card that comes up, the rules at the edge, a word that fades, and text copied to send.
export const el = (id) => document.getElementById(id);
export const safe = (text) => String(text).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
export const svg = (box, inside, kind = '') => `<svg class="${kind}" viewBox="${box}" aria-hidden="true">${inside}</svg>`;

let wordTimer = 0, finger = null;
export const tell = (text) => { el('word').textContent = text; el('word').classList.add('on'); clearTimeout(wordTimer); wordTimer = setTimeout(() => el('word').classList.remove('on'), 2600); };
export const closeCard = () => { el('cards').hidden = true; el('cards').innerHTML = ''; };
export const ok = (word = 'Back to the table') => `<button class="tab" data-close data-first>${word}</button>`;
export const show = (card) => {
  const cards = el('cards');
  cards.hidden = false;
  cards.classList.toggle('dim', !card.aside);
  cards.innerHTML = `<section class="card paper" role="dialog" tabindex="-1">${card.html}</section>`;
  card.wire?.(cards.firstElementChild);
  cards.querySelectorAll('[data-close]').forEach((b) => { b.onclick = closeCard; });
  (cards.querySelector('[data-first]') ?? cards.firstElementChild).focus({ preventScroll: true });
};
export const copyText = async (text, box) => {
  box.value = text;
  box.hidden = false;
  try { await navigator.clipboard.writeText(text); tell('Copied. Paste it into a message.'); return; } catch { box.focus(); box.select(); }
  tell(document.execCommand('copy') ? 'Copied. Paste it into a message.' : 'Select the text below and copy it yourself.');
};
export const turnRules = (sections, note) => {
  const rules = el('rules');
  if (!rules.hidden) { rules.hidden = true; return; }
  rules.innerHTML = `<nav><button class="tab" id="shut">Shut the rules</button>${sections.map(([name], i) => `<button class="tab" data-rule="${i}">${name}</button>`).join('')}</nav><p>${note}</p>${sections.map(([name, words], i) => `<h2 id="rule-${i}">${name}</h2>${words}`).join('')}`;
  rules.hidden = false;
  rules.style.zIndex = el('cards').hidden ? 40 : 55;
  el('shut').onclick = () => { rules.hidden = true; };
  rules.querySelectorAll('[data-rule]').forEach((b) => { b.onclick = () => { rules.scrollTop = el(`rule-${b.dataset.rule}`).offsetTop - rules.querySelector('nav').offsetHeight; }; });
};
export const undoKey = (e) => { const is = (e.ctrlKey || e.metaKey) && e.key === 'z' && !/INPUT|TEXTAREA/.test(e.target.tagName); if (is) e.preventDefault(); return is; };

const wood = () => {
  const c = document.createElement('canvas'), w = (c.width = 960), h = (c.height = 485), g = c.getContext('2d'), image = g.createImageData(w, h);
  const grain = (x, y, n) => Math.sin(y * .9 + 5 * Math.sin(x * .004 + n) + 1.4 * Math.sin(x * .017 + y * .08 + n * 3)) * .5 + Math.sin(y * 3.7 + 2 * Math.sin(x * .009 + n * 5)) * .25;
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const board = Math.floor(y / 81), edge = y % 81 < 1 ? -34 : 0, k = grain(x, y * .42, board * 2.3) * 9 + ((board * 37) % 17) - 8 + edge;
    image.data.set([126 + k, 86 + k * .85, 52 + k * .65, 255], 4 * (y * w + x));
  }
  g.putImageData(image, 0, 0);
  return `url(${c.toDataURL('image/jpeg', .85)})`;
};
export const setRoom = (wide, high) => {
  const fitted = { scale: 1 }, room = el('room');
  const fit = () => {
    const whole = Math.min(innerWidth / wide, innerHeight / high);
    fitted.scale = Math.max(.42, whole);
    room.style.width = `${wide * fitted.scale}px`;
    room.style.height = `${high * fitted.scale}px`;
    el('table').style.transform = `scale(${fitted.scale})`;
    document.documentElement.style.setProperty('--read', `${Math.max(17, Math.min(30, 25 * whole))}px`);
  };
  room.style.backgroundImage = wood();
  fit();
  addEventListener('resize', fit);
  addEventListener('touchstart', (e) => { const t = e.touches[0], button = e.target.closest?.('button'); finger = button && e.touches.length === 1 ? { button, x: t.clientX, y: t.clientY } : null; }, { passive: true });
  addEventListener('touchend', (e) => {
    const t = e.changedTouches[0], down = finger;
    finger = null;
    if (!down || !down.button.isConnected || down.button.disabled || Math.hypot(t.clientX - down.x, t.clientY - down.y) > 12) return;
    e.preventDefault();
    down.button.click();
  }, { passive: false });
  return fitted;
};
