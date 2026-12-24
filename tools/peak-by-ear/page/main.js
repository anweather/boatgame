// The peak by ear, the page: five places to stand and the way up, the hour turned by a finger anywhere on the glass (or the arrow keys, or the slider), so that it works with shut eyes. All sound is the walking page's own (sound.js) through stand.js.
import { brought } from './sound.js';
import { Stander } from './stand.js';
import { Hour, Lasts, heightAt, said } from './way.js';

const $ = (id) => document.getElementById(id), DayLasts = 360, DarkAfter = 9000;
let context = null, stander = null, all = null, hour = 17, place = 'street', wayFrom = null, day = false, quiet = false, touched = 0, last = 0, due = [];

const Sky = [[0, '#07090f', '#141926', '#262c3b', '#0a0c12'], [5, '#141a2b', '#4a4657', '#5b5662', '#1c1e28'], [6.5, '#33456a', '#a8765c', '#8d7468', '#383a48'], [9, '#2f5784', '#6f8ca3', '#7c8a96', '#46525f'], [15, '#2a527f', '#71879a', '#808c95', '#48535f'], [18, '#33405f', '#a06a42', '#94705a', '#3b3842'], [19.5, '#1d2338', '#5b4350', '#584c5c', '#20202c'], [21.5, '#0a0d16', '#1a1f2d', '#2d3342', '#0c0e15'], [24, '#07090f', '#141926', '#262c3b', '#0a0c12']];
const mixed = (a, b, u) => `#${[1, 3, 5].map((i) => Math.round(parseInt(a.slice(i, i + 2), 16) * (1 - u) + parseInt(b.slice(i, i + 2), 16) * u).toString(16).padStart(2, '0')).join('')}`;
const clockOf = (h) => `${Math.floor(h % 24)}:${String(Math.floor(((h % 1) + 1e-6) * 60)).padStart(2, '0')}`;
const partOf = (h) => (h < 4.5 ? 'night' : h < 7.5 ? 'dawn' : h < 11 ? 'morning' : h < 14 ? 'noon' : h < 17 ? 'afternoon' : h < 20 ? 'evening' : 'night');

function shows() {
  const i = Sky.findIndex((s) => s[0] >= hour) || 1, a = Sky[i - 1], b = Sky[i], u = (hour - a[0]) / (b[0] - a[0]), grey = wayFrom === null ? 0 : stander.at[1] < -655 ? 1 : 0;
  ['--high', '--low', '--edge', '--deep'].forEach((n, k) => document.body.style.setProperty(n, mixed(mixed(a[k + 1], b[k + 1], u), '#4a5058', grey * 0.75)));
  $('name').textContent = wayFrom === null ? stander.places.find((p) => p.key === place).name : said(stander.at[1]);
  $('when').textContent = wayFrom === null ? `${clockOf(hour)}, ${partOf(hour)}` : 'On the way up';
  if (document.activeElement !== $('hour') || day) $('hour').value = hour;
  $('hour').setAttribute('aria-valuetext', clockOf(hour));
  for (const b of $('places').children) b.setAttribute('aria-current', String(b.dataset.key === (wayFrom === null ? place : 'way')));
  $('day').setAttribute('aria-pressed', String(day));
}

function walksIn(n = 4, after = 0.35) {
  due = Array.from({ length: n }, (_, i) => context.currentTime + after + 0.62 * i);
}

function goes(key) {
  const now = context.currentTime;
  all.gain.cancelScheduledValues(now);
  all.gain.setTargetAtTime(0, now, 0.12);
  setTimeout(() => {
    day = key === 'way' ? false : day;
    if (key === 'way') {
      wayFrom = context.currentTime;
      hour = Hour;
      stander.stands('lift');
      stander.at[1] = heightAt(0);
      due = [];
    } else {
      wayFrom = null;
      place = key;
      stander.stands(key);
      walksIn();
    }
    shows();
    all.gain.setTargetAtTime(quiet ? 0 : 1, context.currentTime + 0.25, 0.3);
  }, 500);
}

function turns() {
  const now = context.currentTime, took = Math.min(0.3, now - last);
  last = now;
  if (context.state !== 'running') return;
  if (day) hour = (hour + (24 * took) / DayLasts) % 24;
  if (wayFrom !== null) {
    const t = now - wayFrom;
    stander.at[1] = heightAt(t);
    stander.turned = 200 + 40 * Math.sin(t / 19);
    if (t > 271 && !stander.arrived) {
      stander.arrived = true;
      walksIn(3, 0.2);
    }
    if (t > Lasts) {
      wayFrom = null;
      place = 'lift';
      stander.stands('lift');
      stander.arrived = false;
    }
  }
  while (due.length && due[0] <= now + 0.1) {
    due.shift();
    stander.steps(now + 0.02);
  }
  stander.hears(hour, now + 40000);
  shows();
  document.body.classList.toggle('dark', performance.now() - touched > DarkAfter);
}

async function starts(first) {
  for (const b of [$('up'), $('stand')]) b.disabled = true;
  $('trouble').textContent = 'Bringing the sounds.';
  try {
    context ??= new (window.AudioContext ?? window.webkitAudioContext)();
    await context.resume();
    const [sounds, shape] = await Promise.all([brought(context, 'peak'), fetch('shape.json').then((r) => r.json())]);
    if (!sounds) throw new Error('no sounds');
    stander = new Stander(context, sounds, shape);
    all = context.createGain();
    all.gain.value = 0;
    const holds = context.createDynamicsCompressor();
    Object.assign(holds.threshold, { value: -7 }), Object.assign(holds.ratio, { value: 12 }), Object.assign(holds.knee, { value: 5 }), Object.assign(holds.attack, { value: 0.004 }), Object.assign(holds.release, { value: 0.2 });
    stander.ears.all.disconnect();
    stander.ears.all.connect(all).connect(holds).connect(context.destination);
    for (const p of [...shape.places, { key: 'way', name: 'The way up' }]) {
      const b = document.createElement('button');
      b.textContent = p.name;
      b.dataset.key = p.key;
      b.addEventListener('click', () => goes(p.key));
      $('places').append(b);
    }
    $('ask').hidden = true;
    $('there').hidden = false;
    last = context.currentTime;
    touched = performance.now();
    stander.stands(place);
    goes(first);
    setInterval(turns, 100);
    navigator.wakeLock?.request('screen').catch(() => {});
  } catch (e) {
    console.error(e);
    $('trouble').textContent = 'The sounds did not come. Try again.';
    for (const b of [$('up'), $('stand')]) b.disabled = false;
  }
}

const turned = (by) => {
  if (wayFrom !== null) return;
  day = false;
  hour = (((hour + by) % 24) + 24) % 24;
  shows();
};
const next = (by) => {
  const keys = stander.places.map((p) => p.key);
  goes(keys[(keys.indexOf(place) + by + keys.length) % keys.length]);
};

$('up').addEventListener('click', () => starts('way'));
$('stand').addEventListener('click', () => starts('street'));
$('hour').addEventListener('input', () => {
  if (wayFrom !== null) goes(place);
  day = false;
  hour = Number($('hour').value) % 24;
  shows();
});
$('day').addEventListener('click', () => {
  if (wayFrom !== null) goes(place);
  day = !day;
  shows();
});
$('step').addEventListener('click', () => walksIn(1, 0));
$('quiet').addEventListener('click', () => {
  quiet = !quiet;
  $('quiet').setAttribute('aria-pressed', String(quiet));
  all.gain.setTargetAtTime(quiet ? 0 : 1, context.currentTime, 0.1);
});
for (const e of ['pointermove', 'pointerdown', 'keydown']) addEventListener(e, () => (touched = performance.now()), true);
document.addEventListener('visibilitychange', () => context && !document.hidden && context.resume());

let held = null;
$('hand').addEventListener('pointerdown', (e) => {
  held = { x: e.clientX, y: e.clientY, was: e.clientX, way: null };
  $('hand').setPointerCapture(e.pointerId);
});
$('hand').addEventListener('pointermove', (e) => {
  if (!held) return;
  const dx = e.clientX - held.x, dy = e.clientY - held.y;
  if (!held.way && Math.hypot(dx, dy) > 14) held.way = Math.abs(dx) > Math.abs(dy) ? 'hour' : 'place';
  if (held.way === 'hour') turned(((e.clientX - held.was) / Math.min(innerWidth, 760)) * 10);
  if (held.way === 'place' && Math.abs(dy) > 70) {
    next(dy < 0 ? 1 : -1);
    held = null;
    return;
  }
  held.was = e.clientX;
});
for (const e of ['pointerup', 'pointercancel']) $('hand').addEventListener(e, () => {
  if (held && !held.way && e === 'pointerup') walksIn(1, 0);
  held = null;
});
addEventListener('keydown', (e) => {
  if (!stander || e.target.tagName === 'INPUT') return;
  const does = { ArrowRight: () => turned(0.25), ArrowLeft: () => turned(-0.25), ArrowDown: () => next(1), ArrowUp: () => next(-1), a: () => (stander.turned -= 15), d: () => (stander.turned += 15) }[e.key];
  if (!does) return;
  e.preventDefault();
  does();
});
window.peak = { get stander() { return stander; }, get hour() { return hour; }, get context() { return context; }, get way() { return wayFrom === null ? null : context.currentTime - wayFrom; } };
