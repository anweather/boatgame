// The listening game: a black night, three rounds of ten goes, a compass after each answer, and one screen at the end; the goes and the words are night.js's, what each ear gets is ears.js's.
(function () {
  const { Goes, plan: planned, turned, sums, said, told } = window.Night;
  const { heard, windy, twice, played } = window.Ears;
  const words = document.getElementById('words'), sea = document.getElementById('sea'), ink = sea.getContext('2d');
  const Rounds = [
    { ask: 'Turn until you face the wind.', how: 'Drag, or use the arrow keys. Press when it blows in your face.', done: 'I face it' },
    { ask: 'Is the reef ahead or behind?', how: 'Keep still and listen.' },
    { ask: 'Turn until you face the bell.', how: 'Drag, or use the arrow keys. Press when it is dead ahead.', done: 'I face it' },
  ];
  const SurfWave = 9, SurfBefore = 1.4, SlowTurn = 25, FastTurn = 130, TurnGrows = 170, Kept = 'by-ear-nights';
  let ctx, out, sounds, night, round = 0, go = 0, heading = 0, bearing = 0, playing = null, phase = 'start', began = 0, answers = [], shown = null, hands = 'keys';
  const held = new Set();
  let turning = 0, last = 0;

  function nightInAddress() {
    const n = Number(/night=(\d+)/.exec(location.hash + location.search)?.[1]);
    return n >= 1 && n <= 999999 ? n : 0;
  }

  function begin(n) {
    night = planned(n);
    answers = [];
    round = go = 0;
    location.hash = `night=${n}`;
  }

  function decoded(text) {
    const raw = atob(text), bytes = new Uint8Array(raw.length);
    for (let i = 0; i < raw.length; i++) bytes[i] = raw.charCodeAt(i);
    return new Promise((good, bad) => ctx.decodeAudioData(bytes.buffer, good, bad));
  }

  async function wake() {
    if (!ctx) {
      if (navigator.audioSession) navigator.audioSession.type = 'playback';
      ctx = new (window.AudioContext || window.webkitAudioContext)({ latencyHint: 'interactive' });
      out = ctx.createGain();
      out.gain.value = 0.9;
      out.connect(ctx.destination);
      heard(ctx, 'measured', 'bell');
      const s = window.Sounds;
      sounds = (async () => {
        const [wind, surf, plain, bright] = await Promise.all([s.wind, s.surf, s.bell, s.brightBell].map(decoded));
        return { wind: twice(ctx, wind, s.gusts, s.gustsPerSecond), surf, plain, bright };
      })();
    }
    await ctx.resume();
    return sounds;
  }

  function put(...parts) {
    words.replaceChildren(...parts);
    words.querySelector('.main')?.focus({ preventScroll: true });
  }

  function made(tag, text, kind) {
    const e = document.createElement(tag);
    if (text) e.textContent = text;
    if (kind) e.className = kind;
    return e;
  }

  function button(text, press, kind) {
    const b = made('button', text, kind);
    b.type = 'button';
    b.addEventListener('click', press);
    return b;
  }

  function block(...inside) {
    const d = made('div');
    d.append(...inside);
    return d;
  }

  function row(kind, ...inside) {
    const d = block(...inside);
    d.className = `row ${kind}`;
    return d;
  }

  function hush() {
    playing?.stop();
    playing = null;
  }

  async function oneEar(ear) {
    const s = await wake();
    const source = ctx.createBufferSource(), sides = ctx.createChannelMerger(2);
    source.buffer = s.plain;
    source.connect(sides, 0, ear);
    sides.connect(out);
    source.start();
  }

  function start() {
    phase = 'start';
    shown = null;
    put(block(made('h1', 'By ear'), made('p', 'A black night at sea. Find your way with your ears.')),
      block(made('p', 'Headphones on, the right way round:', 'quiet'), row('', button('Left ear', () => oneEar(0), 'small'), button('Right ear', () => oneEar(1), 'small'))),
      block(button('Listen', () => intro(), 'main'), made('p', `Night ${night.night}. A few minutes.`, 'quiet')));
  }

  async function intro() {
    phase = 'intro';
    shown = null;
    hush();
    const r = Rounds[round];
    put(block(made('p', `Round ${round + 1} of 3`, 'quiet'), made('h2', r.ask)), made('p', r.how), block(button('Listen', next, 'main')));
    await wake();
  }

  async function next() {
    phase = 'waiting';
    const s = await wake(), g = night.rounds[round][go], r = Rounds[round];
    hush();
    shown = null;
    bearing = turned(heading + g.from);
    const top = block(made('p', `${go + 1} of ${Goes}`, 'quiet'), made('h2', r.ask));
    if (g.kind === 'reef') put(top, row('sides', button('Ahead', () => side(false)), button('Behind', () => side(true))));
    else put(top, block(button(r.done, face, 'main')));
    if (g.kind === 'wind') playing = played(ctx, windy(ctx, g.apart, night.louder), s.wind, g.from, (go * 11) % s.wind.duration, out);
    else if (g.kind === 'reef') playing = played(ctx, heard(ctx, g.way, 'surf'), s.surf, g.from, (go % 4) * SurfWave + SurfBefore, out);
    else playing = played(ctx, heard(ctx, g.way, 'bell'), night.bellKind === 'bright' ? s.bright : s.plain, g.from, 0, out);
    began = ctx.currentTime;
    phase = 'listening';
  }

  function face() {
    if (phase !== 'listening') return;
    const off = Math.abs(turned(bearing - heading));
    answer({ off }, off > 90 ? 'It was behind you.' : off < 5 ? 'Dead ahead.' : `${Math.round(off)} degrees off.`);
  }

  function side(astern) {
    if (phase !== 'listening') return;
    const right = astern === night.rounds[1][go].astern;
    answer({ right }, `${right ? 'Yes' : 'No'}, it is ${night.rounds[1][go].astern ? 'behind' : 'ahead'}.`);
  }

  function answer(result, text) {
    phase = 'answered';
    held.clear();
    answers.push({ ...night.rounds[round][go], ...result, seconds: ctx.currentTime - began });
    shown = { bearing };
    const onward = () => {
      if (phase !== 'answered') return;
      go++;
      if (go < Goes) return next();
      go = 0;
      round++;
      return round < Rounds.length ? intro() : outside();
    };
    put(block(made('p', `${go + 1} of ${Goes}`, 'quiet'), made('p', text, 'found')), block(button('Next', onward, 'main')));
  }

  function outside() {
    phase = 'asked';
    shown = null;
    hush();
    const s = wake();
    const pick = (way) => () => { night.outside = way; hush(); end(); };
    const names = ['First', 'Second', 'Third'];
    const listen = async (way) => {
      const b = await s;
      hush();
      heading = 0;
      bearing = 40;
      playing = played(ctx, heard(ctx, way, 'bell'), night.bellKind === 'bright' ? b.bright : b.plain, 40, 0, out);
    };
    put(block(made('h2', 'Which bell is out on the water, not inside your head?'), row('', ...night.order.map((way, i) => button(`Hear the ${names[i].toLowerCase()}`, () => listen(way), 'small')))),
      block(row('', ...night.order.map((way, i) => button(names[i], pick(way)))), row('', button('None of them', pick('none')))));
  }

  function remembered() {
    let nights = {};
    try {
      nights = JSON.parse(localStorage.getItem(Kept)) || {};
      if (!nights[night.night]) nights[night.night] = answers.map(({ kind, way, apart, off, right, seconds }) => ({ kind, way, apart, off, right, seconds }));
      localStorage.setItem(Kept, JSON.stringify(nights));
    } catch { return []; }
    return Object.values(nights);
  }

  function end() {
    phase = 'end';
    shown = null;
    const line = told(answers, night, hands), nights = remembered(), list = made('ul');
    for (const text of said(answers, night)) list.append(made('li', text));
    if (nights.length > 1) {
      const all = sums(nights.flat()), reef = Object.fromEntries(all.reef.map((w) => [w.is, w]));
      const share = (w) => `${w.wrong} in ${w.goes}`;
      list.append(made('li', `Over your ${nights.length} nights the reef fooled you ${share(reef.now)} as the game is now, ${share(reef.made)} with made ears, ${share(reef.measured)} with measured ones.`));
    }
    const box = made('div', '', 'told'), field = made('input');
    field.readOnly = true;
    field.value = line;
    field.setAttribute('aria-label', 'Your answers, for the maker');
    const copy = button('Copy for the maker', async () => {
      field.select();
      try { await navigator.clipboard.writeText(line); } catch { document.execCommand('copy'); }
      copy.textContent = 'Copied';
    }, 'small');
    box.append(made('h2', 'What your ears did'), list);
    put(box, block(field, row('', copy)), row('', button('Another night', () => { begin(night.night + 1); start(); }, 'main'), button('Same night again', () => { begin(night.night); start(); })));
    scrollTo(0, 0);
  }

  const degreesPerPixel = () => 180 / Math.min(Math.max(innerWidth, 360), 720);

  function turnBy(deg) {
    if (phase === 'listening' && night.rounds[round][0].kind === 'reef') return;
    if (phase !== 'listening' && phase !== 'answered') return;
    heading = turned(heading + deg);
    playing?.face(turned(bearing - heading));
  }

  let from = null;
  sea.addEventListener('pointerdown', (e) => { from = e.clientX; hands = e.pointerType === 'touch' ? 'touch' : 'mouse'; sea.setPointerCapture(e.pointerId); });
  sea.addEventListener('pointermove', (e) => { if (from !== null) { turnBy((from - e.clientX) * degreesPerPixel()); from = e.clientX; } });
  for (const over of ['pointerup', 'pointercancel']) sea.addEventListener(over, () => { from = null; });
  const ways = { ArrowLeft: -1, ArrowRight: 1 };
  addEventListener('keydown', (e) => {
    if (phase === 'listening' && round === 1 && (e.key === 'ArrowUp' || e.key === 'ArrowDown')) { e.preventDefault(); if (!e.repeat) side(e.key === 'ArrowDown'); return; }
    if (!ways[e.key] || e.target === document.querySelector('input')) return;
    e.preventDefault();
    held.add(e.key);
  });
  addEventListener('keyup', (e) => held.delete(e.key));
  addEventListener('blur', () => held.clear());
  document.addEventListener('visibilitychange', () => { if (ctx) document.hidden ? ctx.suspend() : ctx.resume(); });
  addEventListener('hashchange', () => { const n = nightInAddress(); if (n && n !== night.night) { hush(); begin(n); start(); } });

  function line(w, h) {
    const y = h * 0.46, bright = ink.createLinearGradient(0, 0, w, 0);
    for (const [at, a] of [[0, 0], [0.25, 0.22], [0.5, 0.26], [0.75, 0.22], [1, 0]]) bright.addColorStop(at, `rgba(140,165,190,${a})`);
    ink.strokeStyle = bright;
    ink.lineWidth = 1;
    ink.beginPath();
    for (let x = 0; x <= w; x += 3) {
      const a = ((heading + (x - w / 2) * degreesPerPixel()) * Math.PI) / 180;
      const up = Math.sin(23 * a) + 0.7 * Math.sin(41 * a + 1) + 0.5 * Math.sin(67 * a + 2);
      ink.lineTo(x, y - 0.8 * up);
    }
    ink.stroke();
  }

  function compass(w, h) {
    const r = Math.min(w * 0.3, h * 0.19, 150), x = w / 2, y = h * 0.47;
    const at = (deg, far) => { const a = ((deg - heading) * Math.PI) / 180; return [x + Math.sin(a) * far, y - Math.cos(a) * far]; };
    ink.fillStyle = '#04060b';
    ink.beginPath(); ink.arc(x, y, r + 34, 0, 7); ink.fill();
    ink.strokeStyle = '#3a4858';
    ink.lineWidth = 1.5;
    ink.beginPath(); ink.arc(x, y, r, 0, 7); ink.stroke();
    ink.textAlign = 'center';
    ink.textBaseline = 'middle';
    ink.font = '16px Georgia, serif';
    ink.fillStyle = '#8493a3';
    for (let d = 0; d < 360; d += 15) {
      const [ax, ay] = at(d, r), [bx, by] = at(d, r - (d % 90 ? 6 : 12));
      ink.beginPath(); ink.moveTo(ax, ay); ink.lineTo(bx, by); ink.stroke();
      if (d % 90 === 0) ink.fillText('NESW'[d / 90], ...at(d, r + 18));
    }
    ink.fillStyle = '#c9d3dc';
    ink.beginPath(); ink.moveTo(x, y - r * 0.34); ink.lineTo(x + r * 0.13, y + r * 0.2); ink.lineTo(x - r * 0.13, y + r * 0.2); ink.fill();
    const [tx, ty] = at(shown.bearing, r);
    const [sx, sy] = at(shown.bearing, r * 0.5);
    ink.strokeStyle = '#eab464';
    ink.lineWidth = 2;
    ink.beginPath(); ink.moveTo(sx, sy); ink.lineTo(tx, ty); ink.stroke();
    ink.fillStyle = '#eab464';
    ink.beginPath(); ink.arc(tx, ty, 8, 0, 7); ink.fill();
  }

  function frame(now) {
    const dt = Math.min(0.05, (now - last) / 1000);
    last = now;
    const way = [...held].reduce((s, k) => s + ways[k], 0);
    turning = way ? Math.min(FastTurn, Math.max(SlowTurn, turning + TurnGrows * dt)) : 0;
    if (way) { hands = 'keys'; turnBy(way * turning * dt); }
    const w = innerWidth, h = innerHeight, k = devicePixelRatio || 1;
    if (sea.width !== Math.round(w * k) || sea.height !== Math.round(h * k)) { sea.width = Math.round(w * k); sea.height = Math.round(h * k); }
    ink.setTransform(k, 0, 0, k, 0, 0);
    ink.clearRect(0, 0, w, h);
    if (phase === 'listening' || phase === 'answered') line(w, h);
    if (shown) compass(w, h);
    requestAnimationFrame(frame);
  }

  window.Game = { degreesPerPixel, where: () => ({ phase, round, go, off: turned(bearing - heading) }) };
  begin(nightInAddress() || 1 + Math.floor(Math.random() * 999));
  start();
  requestAnimationFrame(frame);
})();
