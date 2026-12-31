// The one menu of the web game, behind the three lines at the top right: one sheet with a first page of six rows at the most, a page of who is here and a page of settings. It opens and shuts itself (the lines, a touch beside it, Esc, the phone's way back), says only what can be done just now, and keeps the sound on or off. What a row does is start.js's and main.js's, who are handed to it; it knows nothing of the game.
import { Says } from './says.js';

const $ = (id) => document.getElementById(id), Pages = ['menu-first', 'party', 'settings'], Asks = ['ask', 'naming', 'lent', 'called'], Dockless = { 'the-cay': 'beach', 'home-hill': 'start' };

export const backFor = (key) => Says.backTo[Dockless[key] ?? 'dock'];

export class Menu {
  constructor({ now, opening, quiets, touch }) {
    Object.assign(this, { now, opening, quiets, touch, quiet: false });
    this.sheet = $('panel');
    $('menu').addEventListener('click', () => (this.on ? this.shuts() : this.opens()));
    $('people').addEventListener('click', () => (this.on && !$('party').hidden ? this.shuts() : this.opens('party')));
    for (const [id, page] of [['menu-who', 'party'], ['menu-settings', 'settings']]) $(id).addEventListener('click', () => this.turns(page));
    for (const b of this.sheet.querySelectorAll('.turns-back')) b.addEventListener('click', () => this.turns('menu-first'));
    for (const id of ['menu-keep', 'back']) $(id).addEventListener('click', () => this.shuts());
    $('view').addEventListener('pointerdown', () => this.shuts());
    this.sheet.addEventListener('keydown', (e) => e.code !== 'Escape' && e.stopPropagation());
    addEventListener('keydown', (e) => e.code === 'Escape' && this.escapes(e), true);
    addEventListener('popstate', () => this.hides());
    $('sound').addEventListener('change', (e) => this.sounds(e.target.checked));
    this.sounds(this.kept() !== 'off');
  }

  get on() {
    return this.sheet.classList.contains('on');
  }

  kept(value) {
    try {
      if (value) localStorage.setItem('sound', value);
      return localStorage.getItem('sound');
    } catch {
      return null;
    }
  }

  sounds(on) {
    this.quiet = !on;
    $('sound').checked = on;
    this.kept(on ? 'on' : 'off');
    this.quiets(!on);
  }

  escapes(e) {
    if (e.target.id === 'own-words' || !this.now().inside) return;
    const asked = Asks.find((id) => $(id).classList.contains('on'));
    if (asked) $(asked).classList.remove('on');
    else if (this.on) this.shuts();
    else this.opens();
  }

  turns(page) {
    for (const id of Pages) $(id).hidden = id !== page;
    this.sheet.scrollTop = 0;
    this.says();
    if (!this.touch) $(page).querySelector('button:not([hidden]), input')?.focus({ preventScroll: true });
  }

  says() {
    const { others, key, saved, atSea } = this.now();
    $('menu-who').hidden = !others;
    $('menu-who').querySelector('b').textContent = others + 1;
    $('back').querySelector('span').textContent = backFor(atSea ? 'the-dock' : key);
    $('leave').querySelector('span').textContent = saved ? Says.leave : Says.leaveUnsaved;
    $('leave').querySelector('small').hidden = !saved;
    $('same-row').hidden = !others;
  }

  opens(page = 'menu-first') {
    if (document.pointerLockElement) document.exitPointerLock();
    this.opening();
    for (const id of Asks) $(id).classList.remove('on');
    if (!this.on) history.pushState({ menu: true }, '');
    this.sheet.classList.add('on');
    document.body.classList.add('at-menu');
    $('menu').setAttribute('aria-expanded', 'true');
    this.turns(page);
  }

  hides() {
    this.sheet.classList.remove('on');
    document.body.classList.remove('at-menu');
    $('menu').setAttribute('aria-expanded', 'false');
    if (this.sheet.contains(document.activeElement)) document.activeElement.blur();
  }

  async shuts() {
    if (!this.on) return;
    this.hides();
    if (!history.state?.menu) return;
    const back = new Promise((r) => addEventListener('popstate', r, { once: true }));
    history.back();
    await Promise.race([back, new Promise((r) => setTimeout(r, 400))]);
  }
}
