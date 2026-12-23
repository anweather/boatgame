// The field: takes keys, a pad or thumbs, asks the rules what becomes of it, and draws the answer. It decides nothing itself. When the rules or a card are saved it takes the new ones between two frames, and everything stays where it is.
import { drawer } from './draw.js';

export function carried(old, types, had = new Map()) {
  if (old === null || typeof old !== 'object') return old;
  if (had.has(old)) return had.get(old);
  if (Array.isArray(old)) {
    const many = [];
    had.set(old, many);
    for (const v of old) many.push(carried(v, types, had));
    return many;
  }
  const type = types[old.constructor?.name];
  if (!type) {
    had.set(old, old);
    for (const k of Object.keys(old)) old[k] = carried(old[k], types, had);
    return old;
  }
  const made = new type();
  had.set(old, made);
  for (const k of Object.keys(made)) {
    if (!(k in old)) continue;
    const v = carried(old[k], types, had);
    if (made[k] === null || v === null || typeof v === typeof made[k]) made[k] = v;
  }
  return made;
}

const plainName = (s) => s.toLowerCase().replace(/[^a-z0-9]/g, '');

export function field(rules, types, things, { asked = new URLSearchParams(location.search), wrong = () => {} } = {}) {
  const $ = (id) => document.getElementById(id), canvas = $('field'), cards = $('cards'), { see, begins, ends } = drawer(canvas);
  const held = new Set(), pad = { above: false }, touch = { x: 0, y: 0, jump: false };
  const world = { walker: null, point, seconds: 0, ground, of: (name) => all.get(plainName(name))?.it ?? null };
  let all = new Map(), turned = Number(asked.get('turn') ?? 0), up = Number(asked.get('look') ?? -4), above = asked.has('above'), away = Number(asked.get('above') || 17), only = asked.get('only');

  function safely(name, does) {
    try { return does(); } catch (e) {
      const card = all.get(name);
      if (card) card.broken = true;
      wrong(name, `${name}: ${e.message}`, e);
      return null;
    }
  }

  function ground(at) {
    let high = 0;
    for (const [name, c] of all) if (c.on && !c.broken && c.thing.ground) high = Math.max(high, safely(name, () => c.thing.ground({ rules, it: c.it, built: c.built, world, at })) ?? 0);
    return high;
  }

  const given = (c, more) => ({ rules, it: c.it, built: c.built, world, ...more });

  function takes(newRules, newTypes, newThings) {
    const were = all;
    rules = newRules;
    types = newTypes;
    const comes = !world.walker;
    world.walker = comes ? rules.Walker.Make(point(0, 0, 0)) : carried(world.walker, types);
    all = new Map();
    for (const [name, thing] of Object.entries(newThings)) {
      const was = were.get(plainName(name)), c = { name, thing, on: was?.on ?? (!only || plainName(only) === plainName(name)), broken: false, it: null, built: null };
      all.set(plainName(name), c);
      safely(plainName(name), () => { c.it = was && !was.broken ? carried(was.it, types) : thing.make?.({ rules }) ?? null; });
      safely(plainName(name), () => { c.built = thing.build?.({ rules, it: c.it }) ?? null; });
    }
    if (comes) stands(0, 0);
    lists();
  }

  function stands(x, z) {
    world.walker = rules.Walker.Make(point(x, 0, z));
    world.walker.at.y = ground(point(x, 1000, z));
  }

  function point(x, y, z) { return rules.Vector3.make_Single_Single_Single(x, y, z); }

  function lists() {
    const boxes = new Map([...cards.querySelectorAll('.card')].map((e) => [e.dataset.name, e]));
    for (const [key, c] of all) {
      let box = boxes.get(key);
      boxes.delete(key);
      if (!box) {
        box = document.createElement('section');
        box.dataset.name = key;
        box.innerHTML = '<h2><span></span><label><input type="checkbox"> shown</label></h2><p></p><button class="go">Go there</button> <button class="again">Again</button>';
        box.querySelector('input').onchange = (e) => { all.get(key).on = e.target.checked; box.classList.toggle('off', !e.target.checked); };
        box.querySelector('.go').onclick = () => { goes(all.get(key)); canvas.focus(); };
        box.querySelector('.again').onclick = () => { again(key); canvas.focus(); };
      }
      cards.append(box);
      box.className = `card${c.on ? '' : ' off'}`;
      box.querySelector('input').checked = c.on;
      box.querySelector('h2 span').textContent = c.thing.title;
      box.querySelector('p').textContent = c.thing.says;
      box.querySelector('.go').hidden = !c.thing.place;
      box.querySelector('.again').hidden = !c.thing.make;
    }
    for (const box of boxes.values()) if (box.dataset.name !== '.others') box.remove();
  }

  function goes(c) {
    const p = c.thing.place({ rules }), far = Math.hypot(p.x, p.z), x = far > 0.1 ? p.x / far : 0, z = far > 0.1 ? p.z / far : 1, back = c.thing.from ?? 8;
    stands(p.x - x * back, p.z - z * back);
    turned = Math.atan2(x, z) * 180 / Math.PI;
    up = -4;
  }

  function again(key) {
    const c = all.get(key);
    c.broken = false;
    safely(key, () => { c.it = c.thing.make({ rules }); c.built = c.thing.build?.({ rules, it: c.it }) ?? null; });
  }

  function steps(dt, x, y, jump) {
    const a = turned * Math.PI / 180;
    rules.Walker.Step(world.walker, rules.Vector2.make(x * Math.cos(a) + y * Math.sin(a), y * Math.cos(a) - x * Math.sin(a)), jump, ground, dt);
    world.seconds += dt;
    for (const [name, c] of all) if (c.on && !c.broken && c.thing.step) safely(name, () => c.thing.step(given(c, { dt })));
  }

  function draws() {
    const w = world.walker, eye = w.Eye, a = turned * Math.PI / 180;
    if (above) begins([w.at.x - Math.sin(a) * away * 0.8, w.at.y + away * 0.75, w.at.z - Math.cos(a) * away * 0.8], turned, -41, ground);
    else begins([eye.x, eye.y, eye.z], turned, up, ground);
    if (above) see.body(w.at, turned, { colour: '#2f6f73' });
    for (const [name, c] of all) if (c.on && !c.broken && c.thing.draw) safely(name, () => c.thing.draw(given(c, { see })));
    ends();
  }

  const down = (...keys) => keys.some((k) => held.has(k)) ? 1 : 0;
  addEventListener('keydown', (e) => {
    if (e.target.matches?.('input') && !['Space', 'KeyV'].includes(e.code) && !/^Key[WASD]$/.test(e.code)) return;
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    if (e.code === 'KeyV' && !e.repeat) above = !above;
    if (/^(Space|Arrow)/.test(e.code) && !e.target.matches?.('button, summary')) e.preventDefault();
    held.add(e.code);
  });
  addEventListener('keyup', (e) => held.delete(e.code));
  addEventListener('blur', () => held.clear());
  const looks = (x, y) => { turned += x; up = Math.max(-85, Math.min(85, up - y)); };
  const fingers = new Map(), stick = $('stick'), knob = stick.firstElementChild;
  canvas.addEventListener('pointerdown', (e) => {
    canvas.focus();
    cards.classList.remove('open');
    if (e.pointerType === 'mouse') return void canvas.requestPointerLock?.()?.catch?.(() => {});
    canvas.setPointerCapture(e.pointerId);
    const walks = e.clientX < innerWidth / 2;
    fingers.set(e.pointerId, { walks, x: e.clientX, y: e.clientY });
    if (walks) { stick.hidden = false; stick.style.left = `${e.clientX}px`; stick.style.top = `${e.clientY}px`; knob.style.translate = '0 0'; }
  });
  canvas.addEventListener('pointermove', (e) => {
    if (e.pointerType === 'mouse') return void (Math.hypot(e.movementX, e.movementY) < 300 && (document.pointerLockElement === canvas || e.buttons) ? looks(e.movementX * 0.13, e.movementY * 0.13) : null);
    const f = fingers.get(e.pointerId);
    if (!f) return;
    const x = e.clientX - f.x, y = e.clientY - f.y;
    if (f.walks) {
      const far = Math.max(1, Math.hypot(x, y) / 50);
      touch.x = x / 50 / far;
      touch.y = -y / 50 / far;
      knob.style.translate = `${x / far}px ${y / far}px`;
    } else { looks(x * 0.3, y * 0.3); f.x = e.clientX; f.y = e.clientY; }
  });
  for (const over of ['pointerup', 'pointercancel']) canvas.addEventListener(over, (e) => {
    if (fingers.get(e.pointerId)?.walks) { touch.x = touch.y = 0; stick.hidden = true; }
    fingers.delete(e.pointerId);
  });
  canvas.addEventListener('wheel', (e) => { away = Math.max(5, Math.min(70, away * Math.exp(e.deltaY * 0.001))); }, { passive: true });
  $('jump').onpointerdown = (e) => { touch.jump = true; e.target.setPointerCapture(e.pointerId); };
  $('jump').onpointerup = $('jump').onpointercancel = () => { touch.jump = false; };
  $('above').onclick = () => { above = !above; canvas.focus(); };
  $('shows').onclick = () => $('shows').setAttribute('aria-expanded', cards.classList.toggle('open'));

  function wishes(dt) {
    const p = navigator.getGamepads?.().find((g) => g?.connected && g.mapping === 'standard'), axis = (i) => (p && Math.abs(p.axes[i]) > 0.15 ? p.axes[i] : 0), pressed = (i) => !!p?.buttons[i]?.pressed;
    looks((axis(2) * 170 + (down('ArrowRight') - down('ArrowLeft')) * 120) * dt, axis(3) * 120 * dt);
    if (pressed(3) && !pad.above) above = !above;
    pad.above = pressed(3);
    let x = down('KeyD') - down('KeyA') + axis(0) + touch.x, y = down('KeyW', 'ArrowUp') - down('KeyS', 'ArrowDown') - axis(1) + touch.y;
    const far = Math.max(1, Math.hypot(x, y)) / (down('ShiftLeft', 'ShiftRight') ? 0.3 : 1);
    return [x / far, y / far, !!down('Space') || pressed(0) || touch.jump];
  }

  takes(rules, types, things);
  if (asked.has('at')) stands(...asked.get('at').split(',').map(Number));
  if (asked.has('bare')) document.body.classList.add('bare');
  const [walkX, walkY] = (asked.get('walk') ?? '0,0').split(',').map(Number);
  const until = /^(\w[\w-]*)\.([\w.]+)([<>=])(.+)$/.exec(asked.get('when') ?? ''), is = () => { const v = until[2].split('.').reduce((o, k) => o?.[k], until[1] === 'walker' ? world.walker : world.of(until[1])), to = until[4] === 'true' ? true : until[4] === 'false' ? false : Number(until[4]); return until[3] === '<' ? v < to : until[3] === '>' ? v > to : v === to; };
  if (asked.has('when') && !until) wrong('when', 'when= wants a thing, what it holds and a number: when=moth.fear>0.5');
  for (let i = 0; i < Number(asked.get('after') ?? 0) * 60; i++) steps(1 / 60, walkX, walkY, asked.has('jump'));
  let tries = until ? 7200 : 0;
  while (tries && !is()) { steps(1 / 60, walkX, walkY, asked.has('jump')); if (!--tries) wrong('when', `two minutes went by and ${asked.get('when')} never was`); }
  let last = performance.now(), drawn = () => {};
  const stops = asked.has('still');
  requestAnimationFrame(function each(now) {
    const dt = Math.min(Math.max(now - last, 0) / 1000, 0.05);
    last = now;
    const [x, y, jump] = wishes(dt);
    if (dt > 0 && !stops) steps(dt, x, y, jump);
    draws();
    drawn();
    drawn = () => {};
    requestAnimationFrame(each);
  });
  return { world, get rules() { return rules; }, takes(r, t, th, then) { takes(r, t, th); drawn = then ?? drawn; } };
}
