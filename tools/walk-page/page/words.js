// The plain sums of words in the air (D50): how large a capital is at a distance, how a line is broken into rows, how long it stays, where it finds room beside whoever says it so that it covers no face, leaves no part outside the picture and lies on no other line, how it keeps that place, and how dark the glow behind it must be. All of a picture is measured in its own height, from its middle, x to the right and y up. Nothing here needs a browser; letters.js draws by it, cloth.js too.
export const Least = 0.026, Most = 0.05, Edge = 0.04, Capital = 0.06, Near = 1.7, Row = 1.24, Gap = 0.012, Contrast = [10.5, 13, 17], Steps = [1, 1.2, 1.45, 1.75], Faces = 12;
export const Face = [0.1, 0.13], Skull = [0.13, 0.17];
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v));
export const soft = (u) => ((u = clamp(u)), u * u * (3 - 2 * u));

export const lastsFor = (words, seconds) => Math.max(seconds, words.at(-1)?.at ?? 0) + words.length / 3 + 1;

export function capitalAt(far, tall, step = 0) {
  const k = Steps[step] ?? 1;
  return clamp((Capital * k) / (2 * Math.max(far, 0.1) * tall), Least * k > Most ? Most : Least * k, Most);
}

export function rowsOf(words, wide, space, aim) {
  const rows = [], rest = (i) => wide.slice(i).reduce((s, w) => s + w + space, -space);
  let row = null;
  words.forEach((w, i) => {
    const ends = i > 0 && /[.?!]$/.test(words[i - 1].text ?? words[i - 1]);
    if (!row || row.wide + space + wide[i] > aim || (ends && row.wide > aim * 0.45 && rest(i) > aim * 0.3)) rows.push((row = { wide: -space, words: [] }));
    row.words.push({ i, x: row.wide + space });
    row.wide += space + wide[i];
  });
  const most = Math.max(0, ...rows.map((r) => r.wide)), last = rows.at(-1), breaks = rows.slice(1).filter((r) => /[.?!]$/.test(words[r.words[0].i - 1].text ?? words[r.words[0].i - 1])).length, ends = words.slice(0, -1).filter((w) => /[.?!]$/.test(w.text ?? w)).length;
  return { rows, wide: most, high: rows.length * Row, uneven: rows.length < 2 ? 0 : Math.max(0, 0.55 - last.wide / most) + (last.words.length < 2 ? 0.3 : 0) + (ends && !breaks ? 0.25 : 0) };
}

export function layouts(words, wide, space, most) {
  const longest = Math.max(...wide), whole = wide.reduce((s, w) => s + w + space, -space), found = new Map();
  for (const aim of [5, 6.5, 8, 9.5, 11, 13, 15, 17.5, 20]) {
    const held = Math.max(longest, Math.min(aim, most));
    for (const even of [held, Math.max(longest, Math.min(held, (whole / Math.ceil(whole / held)) * 1.12))]) {
      const l = rowsOf(words, wide, space, even), key = l.rows.map((r) => r.words.length).join();
      if (!found.has(key)) found.set(key, l);
    }
  }
  return [...found.values()].filter((l) => l.wide <= Math.max(most, longest) + 1e-6);
}

export function faceOf(f) {
  const a = f.yaw + f.headYaw;
  return [f.head[0] + Math.sin(a) * 0.07 * f.size, f.head[1] - 0.06, f.head[2] + Math.cos(a) * 0.07 * f.size];
}

export function viewOf({ eye, f, r, u }, tall, aspect) {
  const on = (d, a) => d[0] * a[0] + d[1] * a[1] + d[2] * a[2];
  return {
    aspect, tall,
    of(p) {
      const d = [p[0] - eye[0], p[1] - eye[1], p[2] - eye[2]], ahead = on(d, f), x = on(d, r), y = on(d, u), far = Math.hypot(...d);
      if (ahead > 0.12) return { x: x / (ahead * 2 * tall), y: y / (ahead * 2 * tall), ahead, far };
      return { x: (x < 0 ? -1 : 1) * 9, y: clamp(y / (Math.max(Math.abs(x), 0.3) * 2 * tall), -0.4, 0.4), ahead, far };
    },
    box(head, [w, h], size = 1) {
      const at = this.of(head), k = size / (2 * tall * Math.max(at.ahead - 0.09, 0.1));
      return { x: at.x, y: at.y, w: w * k, h: h * k, ahead: at.ahead, far: at.far };
    },
  };
}

export const inPicture = (b, aspect) => Math.abs(b.x) - b.w < aspect / 2 && Math.abs(b.y) - b.h < 0.5;
export const lies = (a, b, by = 0) => Math.max(0, Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x - a.w, b.x - b.w) + by) * Math.max(0, Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y - a.h, b.y - b.h) + by);
const over = (a, all) => {
  let s = 0;
  for (const b of all) if (Math.abs(a.x - b.x) < a.w + b.w - 1e-9 && Math.abs(a.y - b.y) < a.h + b.h - 1e-9) s += lies(a, b) * (b.much ?? 1) + 1e-6;
  return s;
};
const apart = (a, b) => Math.hypot(Math.max(0, Math.abs(a.x - b.x) - a.w - b.w), Math.max(0, Math.abs(a.y - b.y) - a.h - b.h));

function rooms(size, head, taken, aspect, more = []) {
  const { w, h } = size, mostX = aspect / 2 - Edge - w, mostY = 0.5 - Edge - h, out = [], xs = new Set(), ys = new Set();
  if (mostX < 0 || mostY < 0) return out;
  const put = (set, v, most) => set.add(clamp(v, -most, most));
  for (const b of [head, ...taken]) {
    for (const s of [-1, 1]) {
      put(xs, b.x + s * (b.w + w + Gap), mostX);
      put(ys, b.y + s * (b.h + h + Gap), mostY);
    }
    if (b !== head) continue;
    put(xs, b.x, mostX);
    for (const k of [-0.6, 0, 0.5]) put(ys, b.y + k * b.h, mostY);
  }
  for (const m of more) {
    put(xs, m.x, mostX);
    put(ys, m.y, mostY);
  }
  for (const k of [-1, -0.5, 0, 0.5, 1]) xs.add(k * mostX), ys.add(k * mostY);
  for (const x of xs) for (const y of ys) out.push({ x, y, w, h });
  return out;
}

export function chosen({ sizes, head, taken, aspect, far, busy = () => 0 }) {
  let best = null;
  const all = [];
  for (const size of sizes) for (const at of rooms(size, head, taken, aspect)) {
    const hides = over(at, taken), side = at.x - at.w >= head.x + head.w ? 1 : at.x + at.w <= head.x - head.w ? -1 : 0, below = at.y + at.h <= head.y - head.h * 0.5;
    const cost = hides * 4000 + (hides ? 60 : 0) + apart(at, head) * 7 + Math.max(0, at.w * 2 - aspect * 0.62) * 1.5 + Math.max(0, size.rows - 3) * 0.12 + (1 - size.share) * 3 + (size.o?.uneven ?? 0) * 0.3 + (side ? Math.abs(at.y - head.y) * 0.8 : below ? 0.16 : 0.1) + (far < Near && !side && !below ? 6 : 0) + (far < Near && side && at.y - at.h > head.y ? 2 : 0) - (side && Math.sign(head.x) === -side ? 0.05 : 0) + Math.abs(at.x) * 0.05;
    all.push({ ...at, size, side, below, cost, hides });
  }
  all.sort((a, b) => a.cost - b.cost);
  for (const a of all.slice(0, 10)) {
    const cost = a.cost + busy(a);
    if (!best || cost < best.cost) best = { ...a, cost };
  }
  return best;
}

export function held(at, head) {
  const part = (a, w, b, hw) => (a - w >= b + hw ? { s: 1, gap: a - w - b - hw } : a + w <= b - hw ? { s: -1, gap: b - hw - a - w } : { s: 0, gap: (a - b) / hw });
  return { x: part(at.x, at.w, head.x, head.w), y: part(at.y, at.h, head.y, head.h) };
}

export function wanted(keeps, { w, h }, head) {
  const part = ({ s, gap }, half, b, hw) => (s ? b + s * (hw + half + gap) : b + gap * hw);
  return { x: part(keeps.x, w, head.x, head.w), y: part(keeps.y, h, head.y, head.h), w, h };
}

export function kept({ want, size, head, taken, aspect }) {
  const mostX = aspect / 2 - Edge - size.w, mostY = 0.5 - Edge - size.h, near = { x: clamp(want.x, -Math.max(0, mostX), Math.max(0, mostX)), y: clamp(want.y, -Math.max(0, mostY), Math.max(0, mostY)), w: size.w, h: size.h };
  if (!over(near, taken)) return near;
  let best = null;
  for (const at of rooms(size, head, taken, aspect, [near])) {
    const cost = over(at, taken) * 4000 + (over(at, taken) ? 60 : 0) + Math.hypot(at.x - near.x, at.y - near.y);
    if (!best || cost < best.cost) best = { ...at, cost };
  }
  return best ?? near;
}

export function placed(l, { view, figure, faces, others, high, step, busy = () => 0 }, dt) {
  const at = faceOf(figure), slow = 1 - Math.exp(-dt * 9), { aspect } = view, fits = (wide) => (aspect - Edge * 2) / wide;
  l.head = l.head && Math.hypot(...at.map((x, i) => x - l.head[i])) < 1 ? l.head.map((x, i) => x + (at[i] - x) * slow) : at;
  const head = view.box(l.head, Skull, figure.size), taken = [...faces, { ...view.box(at, Face, figure.size * 1.12), much: 3 }, ...others].filter((b) => inPicture(b, aspect));
  const share = capitalAt(head.far, view.tall, step), sized = (o, k) => {
    const em = Math.max(Math.min((share * k) / high, fits(o.wide)), Least / high);
    return { w: (o.wide * em) / 2, h: (o.high * em) / 2, em, o, rows: o.rows.length, share: k };
  };
  if (!l.keeps || l.aspect !== aspect || l.step !== step) {
    const all = layouts(l.words, l.words.map((w) => w.wide), l.space, fits(Least / high)), sizes = all.flatMap((o) => [1, 0.85, 0.7].filter((k) => k === 1 || share * k >= Least * 0.999).map((k) => sized(o, k)));
    const best = chosen({ sizes, head, taken, aspect, far: head.far, busy: (b) => busy(b, head) });
    if (!best) return null;
    Object.assign(l, { keeps: held(best, head), aspect, step, o: best.size.o, k: best.size.share, side: best.side, pos: null });
  }
  const size = sized(l.o, l.k), to = kept({ want: wanted(l.keeps, size, head), size, head, taken, aspect });
  l.pos ??= { x: to.x, y: to.y };
  const ease = 1 - Math.exp(-dt * 14), next = Math.hypot(to.x - l.pos.x, to.y - l.pos.y) < 0.03 ? to : { x: l.pos.x + (to.x - l.pos.x) * ease, y: l.pos.y + (to.y - l.pos.y) * ease }, clear = kept({ want: { x: next.x, y: next.y, w: size.w, h: size.h }, size, head, taken, aspect });
  l.pos = { x: clear.x, y: clear.y };
  return { ...clear, em: size.em };
}

export const lightOf = (r, g, b) => [r, g, b].map((c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4)).reduce((s, c, i) => s + c * [0.2126, 0.7152, 0.0722][i], 0);
export const against = (a, b) => (Math.max(a, b) + 0.05) / (Math.min(a, b) + 0.05);
export const darkest = (letter, contrast) => Math.max(0.004, (letter + 0.05) / contrast - 0.05);
export const needs = (behind, letter, contrast) => (behind <= darkest(letter, contrast) ? 0 : 1 - (darkest(letter, contrast) / behind) ** (1 / 2.2));

const Known = { girl: 'A girl', boy: 'A boy' };
export function nameOf(v, who) {
  if (who?.name) return who.name;
  const bare = (v.figure?.frame?.name ?? '').replace(/^(bone|cap|chalk|cone|fjord|giant|home|hulks|rookery|salt|stilt)-/, '').replace(/-/g, ' ');
  if (v.child || /child/.test(bare)) return Known[bare] ?? 'A child';
  return !bare ? 'Somebody' : `${/^[aeiou]/.test(bare) ? 'An' : 'A'} ${bare}`;
}
