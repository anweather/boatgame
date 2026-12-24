// The page of the test ground: takes the mouse and the keys, steps the game's own rules (rules.js) sixty times a second, and lays hands, torch, friends, breath and view by what they say. An address ending in #debug shows what the body does and what a frame costs.
import { CaveBodyNumbers$, CaveTorch$ } from './rules.js';
import { Drawing } from './draw.js';
import { held, posed } from './figure.js';
import { Friend } from './friend.js';
import { A, Place, V, unpacked } from './hall.js';
import { add, along, bent, clamp, cross, dot, facing, laid, lerp, long, mix, soft, sub, unit } from './math.js';
import { Heard } from './sound.js';

const $ = (id) => document.getElementById(id), read = async (f) => (await fetch(f)).json(), Dt = 1 / 60, Warm = [1, 0.6, 0.3];
const Wrists = { hook: [0, -0.165, 0.045], fist: [0, -0.13, 0.028], open: [0, -0.145, 0] };
const to = (m, v) => [0, 1, 2].map((k) => m[k] * v[0] + m[4 + k] * v[1] + m[8 + k] * v[2] + m[12 + k]);

class Page {
  constructor(hall, shapes) {
    this.place = new Place(hall);
    this.drawing = new Drawing($('view'), hall, shapes);
    this.friends = this.place.told.friends.map((f, i) => new Friend(f, this.place, i));
    this.roots = this.place.told.roots.map((r, i) => ({ look: 'root', tube: this.drawing.tube(20 + i, r, (k) => 0.03 - 0.0014 * k) }));
    this.keys = new Set();
    this.input = { left: false, right: false, look: unit(this.place.told.start.look), wish: [0, 0, 0], runs: false, leaps: false };
    this.numbers = CaveBodyNumbers$.fresh();
    this.begins();
    for (let i = 0; i < 90; i++) for (const r of this.place.ropes) r.Step(Math.fround(Dt), this.place.skin);
  }

  begins(at) {
    Object.assign(this, { me: this.place.one(0, this.numbers, at), clock: 0, stride: 0, dim: 1, dark: 0, knocked: 0, rings: [], hands: [null, null], ease: [0, 0], closed: [false, false] });
    this.me.hands.torchHand = 1;
    this.others = (this.place.told.torches ?? []).map((t, i) => {
      const torch = CaveTorch$.fresh();
      torch.seed = 11 + i;
      torch.at = V(add(t.at, [0, 0.42, 0]));
      return torch;
    });
  }

  frame() {
    const f = unit([this.input.look[0], 0, this.input.look[2]]), r = [-f[2], 0, f[0]];
    return { f, r, look: this.input.look, side: r, over: unit(cross(r, this.input.look)) };
  }

  step(dt) {
    const { me, place, input } = this, was = [me.hands.left.closed, me.hands.right.closed];
    this.clock += dt;
    for (const r of place.ropes) r.Step(Math.fround(dt), place.skin);
    for (const f of this.friends) f.step(dt, me, this.clock);
    place.steps(me, dt, this.knocked > 0 ? { look: input.look } : input);
    input.leaps = false;
    const { body, hands, felt, torch } = me, went = long([body.went, 0, 0]);
    this.stride += went / (body.tall > 1.15 ? 1.35 : 0.75) + (hands.climbs ? dt * 0.55 * (hands.left.reaching || hands.right.reaching ? 1 : 0) : 0);
    this.moves = mix(this.moves ?? 0, clamp(went / dt / 1.1), 1 - Math.exp(-dt * 8));
    felt.Step(Math.fround(dt), body, V(input.look), !torch.lit, hands.Trembling);
    this.holdsTorch(dt);
    for (const t of this.others) t.Step(Math.fround(dt), t.at, V(place.airAt(A(t.at))), false);
    this.lands = body.fell;
    if (body.fell > 3.4) this.knocked = body.fell > 6 ? 3.2 : 2.2;
    if (this.knocked > 0) this.knocked -= dt;
    this.dim = mix(this.dim, this.knocked > 0 ? 0 : 1, 1 - Math.exp(-dt * (this.knocked > 0 ? 14 : 1.2)));
    if (body.Wet && (went > 0.002 || this.clock % 1 < dt) && (this.lastRing ?? -1) < this.clock - 0.34) {
      this.lastRing = this.clock;
      this.rings = [[body.at.x, body.at.z, this.clock, went > 0.002 ? 1 : 0.3], ...this.rings].slice(0, 4);
    }
    this.took = !was[0] && hands.left.closed || !was[1] && hands.right.closed;
    this.heard?.hear(dt, { felt, body, torch, closed: this.took, lands: this.lands, stroke: this.stride });
  }

  holdsTorch(dt) {
    const { me, place } = this, { f, r, look, over } = this.frame(), { body, torch, hands } = me, eye = A(body.Eyes), low = 1 - soft(0.5, 1.35, body.tall), sway = Math.sin(this.stride * Math.PI * 2) * 0.018 * this.moves;
    const level = unit([look[0], look[1] * 0.55, look[2]]);
    if (low > 0.3) {
      let best = 0, where = 0.3;
      for (const a of [0.3, 0.17, 0.05, -0.1, -0.24]) {
        const w = sub(add(add([0, -0.02, 0], r, a), level, 0.68), [0, 0, 0]), l = long(w), open = place.skin.Free(V(eye), V(w.map((v) => v / l)), Math.fround(l + 0.14)) / (l + 0.14) + a * 0.25;
        if (open > best + 0.04) [best, where] = [open, a];
      }
      this.aside = mix(this.aside ?? 0.3, where, 1 - Math.exp(-dt * 5));
    }
    let at = hands.teeth ? add(add(add(eye, r, 0.34), look, 0.1), over, -0.12) : add(add(add(eye, r, mix(0.4, this.aside ?? 0.3, low)), level, mix(0.66, 0.68, low)), over, mix(-0.06, -0.02, low) + sway);
    const d = sub(at, eye), far = long(d), free = place.skin.Free(V(eye), V(d.map((v) => v / far)), Math.fround(far + 0.14)) - 0.14;
    this.pull = mix(this.pull ?? 1, clamp(free / far, 0.12, 1), 1 - Math.exp(-dt * (free < far ? 14 : 4)));
    at = add(eye, d, Math.min(this.pull, clamp(free / far, 0.12, 1)));
    const over_ = place.skin.Free(V(at), V([0, 1, 0]), Math.fround(0.34)), under = place.skin.Free(V(at), V([0, -1, 0]), Math.fround(0.4));
    this.sinks = mix(this.sinks ?? 0, Math.min(0.34 - over_, Math.max(0, under - 0.07)), 1 - Math.exp(-dt * 12));
    at = add(at, [0, -this.sinks, 0]);
    torch.Step(Math.fround(dt), V(at), V(add(place.airAt(eye), [0, 0, 0])), at[1] < body.water);
    for (const o of [...this.others, ...this.friends.map((x) => x.torch).filter(Boolean)]) if (!torch.lit && o.lit && long(sub(A(o.at), at)) < 0.75) {
      torch.left = Math.max(torch.left, 330);
      torch.lit = true;
    }
    this.torchAt = at;
    this.rise = clamp(place.skin.Free(V(at), V([0, 1, 0]), 0.3) - 0.09, 0, 0.1);
    const tilt = hands.teeth ? unit(add(r, [0, 0.25, 0])) : unit(add(add([0, mix(1, 0.32, low), 0], r, mix(0.24, -0.3, low)), f, mix(0.2, 0.9, low)));
    this.torchUp = tilt;
  }

  handOf(h, side) {
    const { f, r, look, over } = this.frame(), { body, hands, torch } = this.me, eye = A(body.Eyes), s = side ? 1 : -1, low = 1 - soft(0.5, 1.2, body.tall);
    const tremble = hands.Trembling * 0.004, shaken = h.closed ? [Math.sin(this.clock * 61 + side) * tremble, Math.sin(this.clock * 53) * tremble, 0] : [0, 0, 0];
    if (h.closed && h.at) {
      const at = add(A(h.at), shaken);
      if (h.reaching && h.grip === null && h.rope === null) return null;
      const g = h.grip, kind = g ? g.kind : 9, out = g && Math.abs(g.side.x) + Math.abs(g.side.z) > 0.1 ? unit([g.side.x, 0.12, g.side.z]) : unit(sub([eye[0], at[1], eye[2]], at));
      if (h.reaching) return { shape: 'open', laid: held(at, unit(add([0, 1, 0], out, -0.25)), out, side) };
      const arm = unit(sub(at, add(add(add(eye, r, 0.23 * s), [0, -0.45, 0]), out, 0.1))), up = unit(add([0, 1, 0], add(arm, out, -dot(arm, out)), 0.8));
      if (kind === 0) return { shape: 'hook', laid: held(at, up, out, side) };
      if (kind === 1) return { shape: 'fist', laid: held(at, [0, 1, 0], out, side) };
      const bar = kind === 2 ? unit(sub(A(g.b), A(g.a))) : [0, 1, 0], y = unit(sub(arm, bar.map((v) => v * dot(arm, bar)))), back = side ? cross(y, bar) : cross(bar, y);
      return { shape: 'fist', laid: held(at, y, back, side) };
    }
    if (side === 1 && !hands.teeth) {
      const at = add(this.torchAt, this.torchUp, mix(-0.24, -0.34, low)), arm = sub(at, add(add(add(eye, r, 0.27), [0, -0.34, 0]), f, -0.1)), y = unit(sub(arm, this.torchUp.map((v) => v * dot(arm, this.torchUp))));
      return { shape: 'fist', laid: held(at, y, cross(y, this.torchUp), 1) };
    }
    if (hands.climbs) return { shape: 'open', laid: held(add(add(add(eye, r, 0.26 * s), f, 0.24), [0, -0.42, 0]), unit(add([0, 0.6, 0], f)), unit(add([0, 1, 0], r, s)), side) };
    if (low > 0.25 && !body.swims) {
      const beat = (this.stride + side * 0.5) % 1, lift = beat < 0.35 ? Math.sin((beat / 0.35) * Math.PI) : 0, ahead = beat < 0.35 ? mix(0.22, 0.52, beat / 0.35) : mix(0.52, 0.22, (beat - 0.35) / 0.65), at = add(add([body.at.x, body.at.y + 0.6, body.at.z], r, 0.19 * s), f, ahead);
      const y = body.at.y + body.tall * 0.8, down = this.place.skin.Free(V([at[0], y, at[2]]), V([0, -1, 0]), 1);
      return { shape: 'open', laid: held([at[0], y - down + 0.02 + lift * 0.06, at[2]], unit(add(f, r, -0.2 * s)), [0, 1, 0], side) };
    }
    if (body.turned > 0.25 || this.near > 0) {
      const w = add(f, r, 0.35 * s), o = add(eye, [0, -0.28, 0]), free = this.place.skin.Free(V(o), V(unit(w)), 0.8);
      if (free < 0.62) return { shape: 'open', laid: held(add(o, unit(w), free - 0.025), unit(add([0, 1, 0], r, -0.35 * s)), w.map((v) => -v), side) };
    }
    const swing = Math.sin((this.stride + side * 0.5) * Math.PI * 2) * 0.13 * this.moves;
    return { shape: 'open', laid: held(add(add(add(eye, r, 0.3 * s), f, 0.2 + swing), [0, -0.72, 0]), unit(add([0, -1, 0], f, 0.5)), unit(add(r.map((v) => v * s), f, 0.3)), side) };
  }

  mine(items) {
    const { body, hands } = this.me, { f, r } = this.frame(), eye = A(body.Eyes);
    const now = [hands.left, hands.right].map((h, i) => {
      const n = this.handOf(h, i) ?? this.hands[i], was = this.hands[i];
      if (!was || !this.drawn) return n;
      const quick = h.closed && !h.reaching || n.shape === 'fist' ? 0.65 : 0.3, m = new Float32Array(16);
      for (let k = 0; k < 16; k++) m[k] = mix(was.laid[k], n.laid[k], long(sub([...n.laid.slice(12, 15)], [...was.laid.slice(12, 15)])) > 1.4 ? 1 : quick);
      for (const c of [0, 4, 8]) m.set(unit([...m.slice(c, c + 3)]), c);
      return { shape: n.shape, laid: m };
    });
    this.hands = now;
    now.forEach((h, i) => {
      const s = i ? 1 : -1, wrist = to(h.laid, Wrists[h.shape]), shoulder = add(add(add(eye, [0, body.tall > 1 ? -0.24 : -0.1, 0]), r, 0.23 * s), f, body.tall > 1 ? -0.1 : -0.18), elbow = bent(shoulder, wrist, 0.3, 0.27, h.laid[13] > eye[1] - 0.05 ? add([0, -1, 0], r, 0.45 * s) : add([0, -1, 0], r, 1.5 * s)), covers = long(sub(lerp(elbow, shoulder, 0.4), eye)) < 0.34 && h.laid[13] > eye[1] - 0.2;
      items.push({ shape: h.shape, at: h.laid }, { shape: 'sleeve', at: along(wrist, elbow, f, 0.76), tint: [0.13, 0.115, 0.095] }, { shape: 'sleeve', at: along(elbow, shoulder, f), tint: [0.13, 0.115, 0.095], unseen: covers });
    });
    const { limbs } = posed({ at: add(A(body.at), f, body.tall > 1.15 ? -0.13 : 0), way: f, tall: body.tall, stride: this.stride, moves: this.moves, climbs: hands.climbs, turned: body.turned, look: this.input.look });
    for (const [shape, at] of limbs) {
      if (['sleeve', 'open', 'hook', 'fist'].includes(shape)) continue;
      items.push({ shape, at, unseen: !['leg', 'shin', 'boot', 'skirt'].includes(shape) || body.tall < 1, tint: shape === 'leg' ? [0.12, 0.09, 0.07] : shape === 'skirt' ? [0.13, 0.115, 0.095] : undefined });
    }
  }

  friend(fr, items) {
    const { told } = fr, hands = [null, null];
    if (fr.palm) {
      hands[1] = { shape: fr.offers > 0.5 && (this.me.hands.left.grip === fr.palm || this.me.hands.right.grip === fr.palm) ? 'fist' : 'open', laid: held(fr.reach, unit([told.side[0], -1.1, told.side[2]]), unit([-told.side[2] - 0.2, 0.3, told.side[0]]), 1) };
      hands[0] = { shape: 'fist', laid: held(fr.hand, [0.2, 0, 1], [0.9, 0, -0.2], 0) };
      this.stick(items, A(fr.torch.at), [0, 1, 0]);
    } else {
      const rope = this.place.ropes[told.rope], a = A(rope.tied), d = unit(sub(A(rope.over), a));
      [0.02, 0.3].forEach((s, i) => {
        const back = unit(add([i ? -0.8 : 0.8, 0.5, 0], d, -0.2)), y = i ? cross(d, back) : cross(back, d);
        hands[i] = { shape: 'fist', laid: held(add(a, d, s - 0.1), y, back, i) };
      });
    }
    hands.forEach((h) => (h.wrist = to(h.laid, Wrists[h.shape])));
    const breath = 0.004 * Math.sin(fr.clock * 1.6), { limbs } = posed({ at: add(fr.at, [0, breath, 0]), way: fr.way, tall: fr.tall, hands, look: fr.look }), green = fr.palm ? [0.13, 0.2, 0.17] : [0.33, 0.15, 0.08];
    for (const [shape, at] of limbs) items.push({ shape, at, tint: shape === 'chest' || shape === 'sleeve' ? green : shape === 'skirt' ? green.map((v) => v * 0.75) : shape === 'hair' && !fr.palm ? [0.3, 0.27, 0.24] : shape === 'leg' ? [0.16, 0.12, 0.09] : undefined });
  }

  stick(items, head, up) {
    items.push({ shape: 'stick', at: facing(add(head, up, -0.4), up, [0.3, 0.1, 1]), unshadowed: true }, { shape: 'head', at: facing(add(head, up, -0.4), up, [0.3, 0.1, 1]), unshadowed: true });
  }

  draw() {
    const { me, place, drawing } = this, { body, torch, felt } = me, eye = A(body.Eyes), items = [], flames = [], fires = [], tubes = [...this.roots];
    this.mine(items);
    const bob = body.stands && body.tall > 1.15 ? Math.abs(Math.sin(this.stride * Math.PI * 2)) * 0.022 * this.moves : Math.sin(this.stride * Math.PI * 4) * 0.012 * this.moves;
    eye[1] += Math.min(bob, 0.03) - 0.01 + felt.Breathes * 0.006 * (0.4 + felt.loud);
    this.stick(items, this.torchAt, this.torchUp);
    const burns = (t, at, own) => {
      if (!t.lit) return;
      const rise = own ? this.rise : 0.1, flame = add(add(at, [0, rise, 0]), A(t.lean), rise * 0.9);
      fires.push({ at: flame, reach: t.reach, glow: Warm.map((v) => v * 2.3 * t.bright), order: long(sub(flame, eye)) - 100 });
      flames.push({ at: add(at, [0, 0.03, 0]), lean: A(t.lean), tall: 0.27 * (0.75 + 0.25 * t.bright), bright: (own ? 0.8 : 1) * (0.55 + 0.45 * t.bright), seed: t.seed });
    };
    burns(torch, this.torchAt, true);
    for (const f of this.friends) {
      this.friend(f, items);
      if (f.torch) burns(f.torch, A(f.torch.at));
    }
    for (const t of this.others) {
      this.stick(items, A(t.at), [0, 1, 0]);
      burns(t, A(t.at));
    }
    place.told.lamps.forEach((l, i) => {
      items.push({ shape: 'lamp', at: facing(add(l, [0, 0.01, 0]), [0, 1, 0], [Math.sin(i * 2.4), 0, Math.cos(i * 2.4)]) });
      const at = add(l, [Math.cos(i * 2.4) * 0.085, 0.07, -Math.sin(i * 2.4) * 0.085]), b = 0.92 + 0.08 * Math.sin(this.clock * 7 + i * 5);
      if (long(sub(at, eye)) > 14) return;
      fires.push({ at: add(at, [0, 0.1, 0]), reach: 2.3, glow: Warm.map((v) => v * 0.3 * b), order: long(sub(at, eye)) });
      flames.push({ at, lean: A(V(place.airAt(l))).map((v) => v * 0.6), tall: 0.075, bright: 0.8 * b, seed: i });
    });
    const known = place.told.rungs.map((r) => ({ shape: 'log', at: along(r.slice(0, 3), r.slice(3), [0, 1, 0]) }));
    known.push({ shape: 'stone', at: laid(add(A(place.ropes[0].tied), [0.1, -0.34, 0]), [1, 0, 0], [0, 1, 0], [0, 0, 1]) });
    items.push(...known.filter((k) => Math.hypot(k.at[12] - eye[0], k.at[14] - eye[2]) < 12));
    place.ropes.forEach((r, i) => {
      const knots = r.knotted, points = [], far = r.length, n = Math.ceil(far / (knots ? 0.07 : 0.12));
      for (let k = 0; k <= n; k++) points.push(A(r.At(Math.fround((k / n) * far))));
      if (r.holder >= 0) points.unshift(add(points[0], [0.05, -0.25, -0.1]), add(points[0], [0, 0, 0]));
      tubes.push({ look: 'rope', tube: drawing.tube(i, points, knots ? (k) => (k % 5 === 0 ? 0.027 : 0.0135) : 0.0145) });
    });
    fires.sort((a, b) => a.order - b.order);
    const rings = new Float32Array(16).fill(99);
    this.rings.forEach((v, i) => rings.set([v[0], v[1], this.clock - v[2], v[3]], i * 4));
    const shake = me.hands.Trembling * 0.0022;
    drawing.draw({ eye, look: add(this.input.look, [Math.sin(this.clock * 47) * shake, Math.sin(this.clock * 39) * shake, 0]), roll: (felt.roll * Math.PI) / 180, high: ((74 - felt.draws) * Math.PI) / 180, fires, items, tubes, flames, pools: place.told.water, rings, clock: this.clock, close: felt.close, dim: this.dim, sharp: this.sharp ?? 1 });
    this.drawn = true;
  }

  wishes() {
    const { f, r } = this.frame(), k = this.keys, on = (a, b) => (k.has(a) || k.has(b) ? 1 : 0), y = on('KeyW', 'ArrowUp') - on('KeyS', 'ArrowDown'), x = on('KeyD', 'ArrowRight') - on('KeyA', 'ArrowLeft'), l = Math.hypot(x, y) || 1;
    Object.assign(this.input, { wish: add(f.map((v) => (v * y) / l), r, x / l), runs: k.has('ShiftLeft') || k.has('ShiftRight') });
    if (!this.buttons) this.buttons = [false, false];
    this.input.left = this.buttons[0] || k.has('KeyQ');
    this.input.right = this.buttons[1] || k.has('KeyE');
  }

  turns(x, y) {
    const l = this.input.look, slow = 1 - 0.35 * this.me.felt.close, yaw = Math.atan2(l[0], l[2]) - x * 0.0022 * slow, pitch = clamp(Math.asin(clamp(l[1], -1, 1)) - y * 0.0022 * slow, -1.5, 1.5);
    this.input.look = [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
  }

  listens() {
    const view = $('view');
    addEventListener('keydown', (e) => {
      if (e.code === 'Space' && !e.repeat) this.input.leaps = true;
      if (['Space', 'ArrowUp', 'ArrowDown'].includes(e.code)) e.preventDefault();
      this.keys.add(e.code);
    });
    addEventListener('keyup', (e) => this.keys.delete(e.code));
    addEventListener('blur', () => {
      this.keys.clear();
      this.buttons = [false, false];
    });
    const buttons = (e) => (this.buttons = [(e.buttons & 1) > 0, (e.buttons & 2) > 0]);
    addEventListener('contextmenu', (e) => e.preventDefault());
    addEventListener('mousemove', (e) => {
      if (document.pointerLockElement === view || (e.buttons === 4 && this.runs)) this.turns(e.movementX, e.movementY);
    });
    view.addEventListener('mousedown', (e) => {
      if (document.pointerLockElement !== view) return view.requestPointerLock?.();
      buttons(e);
    });
    addEventListener('mouseup', buttons);
    document.addEventListener('pointerlockchange', () => {
      if (document.pointerLockElement !== view) this.buttons = [false, false];
    });
  }

  goes() {
    this.runs = true;
    let last = performance.now(), left = 0, slow = 0, shown = 0;
    const turn = (now) => {
      requestAnimationFrame(turn);
      const gone = Math.min(0.1, (now - last) / 1000), t0 = performance.now();
      last = now;
      left += gone;
      this.wishes();
      for (let i = 0; i < 4 && left >= Dt; i++, left -= Dt) this.step(Dt);
      if (left > Dt) left = 0;
      const t1 = performance.now();
      this.draw();
      slow = mix(slow, gone, 0.05);
      this.sharp = clamp((this.sharp ?? 1) + (slow > 0.024 ? -0.004 : slow < 0.0175 ? 0.002 : 0), 0.5, 1);
      if (location.hash === '#debug' && now - shown > 250) {
        shown = now;
        const b = this.me.body;
        $('debug').textContent = `${(1 / slow).toFixed(0)} a second, rules ${(t1 - t0).toFixed(1)} ms, ${Math.round(this.drawing.drawn / 1000)} thousand triangles, sharp ${this.sharp.toFixed(2)}\n${A(b.at).map((v) => v.toFixed(2))} tall ${b.tall.toFixed(2)} free ${b.free.toFixed(2)} turned ${b.turned.toFixed(2)} close ${this.me.felt.close.toFixed(2)} breaths ${this.me.felt.breaths.toFixed(0)} tired ${this.me.hands.tired.toFixed(2)}`;
      }
    };
    requestAnimationFrame(turn);
  }
}

const b64 = (t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)).buffer;
async function begins() {
  const told = await read('place.json'), [packed, ...parts] = await Promise.all([read('shapes.json'), ...Array.from({ length: told.cuts }, (_, i) => read(`hall-${i}.json`))]);
  const shapes = await new Response(new Blob([b64(packed)]).stream().pipeThrough(new DecompressionStream('gzip'))).json();
  for (const s of Object.values(shapes)) for (const k of ['at', 'normal', 'shade', 'tri']) s[k] = b64(s[k]);
  const page = new Page(await unpacked(told, parts), shapes);
  page.step(Dt);
  page.draw();
  window.cave = page;
  page.listens();
  Object.assign($('go'), { disabled: false, textContent: 'Go in' });
  $('go').onclick = () => {
    page.numbers.tires = document.querySelector('[name=tires]:checked').value === 'yes';
    $('door').classList.add('away');
    $('view').requestPointerLock?.();
    try {
      page.heard ??= new Heard();
    } catch {
      page.heard = null;
    }
    if (!page.runs) page.goes();
  };
}
begins().catch((e) => {
  $('go').textContent = 'That did not work';
  $('said').textContent = e.message;
  console.error(e);
});
