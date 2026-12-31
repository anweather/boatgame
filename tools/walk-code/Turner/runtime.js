const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $div = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a / b) | 0);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
const $divu = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a / b) >>> 0);
const $remu = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) >>> 0);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $val = (v) => (v === null || v === undefined ? $throw('InvalidOperationException') : v);
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $char = String.fromCharCode;
const $chars = (s) => { const a = new Array(s.length); for (let i = 0; i < s.length; i++) a[i] = s.charCodeAt(i); return a; };
const $text = (a) => { let s = ''; for (const c of a) s += String.fromCharCode(c); return s; };
const $code = (s, i) => (i >= 0 && i < s.length ? s.charCodeAt(i) : $throw('IndexOutOfRangeException'));
const $bitsAs = new DataView(new ArrayBuffer(4));
const $bitsOf = (v) => ($bitsAs.setFloat32(0, v), $bitsAs.getInt32(0));
const $ofBits = (n) => ($bitsAs.setInt32(0, n), $bitsAs.getFloat32(0));
const $letter = (c) => (c < 128 ? (c >= 65 && c <= 90) || (c >= 97 && c <= 122) : /\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne = (c) => { const l = String.fromCharCode(c).toLowerCase(); return l.length === 1 ? l.charCodeAt(0) : c; };
const $lower = (s) => (/^[\0-\x7f]*$/.test(s) ? s.toLowerCase() : $text($chars(s).map($lowerOne)));
const $sub = (s, from, many = s.length - from) => (from < 0 || many < 0 || from + many > s.length ? $throw('ArgumentOutOfRangeException') : s.substr(from, many));
const $getOrAdd = (d, k, make) => { if (!d.has(k)) d.add(k, make(k)); return d.get(k); };
const $based = (s, by) => { const digits = by === 16 ? /^(0x)?[0-9a-f]+$/i : by === 10 ? /^[+-]?[0-9]+$/ : by === 8 ? /^[0-7]+$/ : /^[01]+$/; return digits.test(s) ? parseInt(s, by) | 0 : $throw('FormatException'); };
const $removeAll = (a, gone) => { let k = 0; for (let i = 0; i < a.length; i++) if (!gone(a[i])) a[k++] = a[i]; const n = a.length - k; a.length = k; return n; };
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
const $addAll = (a, b) => { const n = b.length; for (let i = 0; i < n; i++) a.push(b[i]); };

const $sin = (v) => $f(Math.sin(v));
const $cos = (v) => $f(Math.cos(v));
const $sinCos = (v) => [$f(Math.sin(v)), $f(Math.cos(v))];
const $said = (v) => {
  if (v !== v || Math.abs(v) === Infinity) return v !== v ? 'NaN' : v > 0 ? 'Infinity' : '-Infinity';
  if (v === 0) return Object.is(v, -0) ? '-0' : '0';
  for (let n = 0; n < 9; n++) {
    const [digits, power] = v.toExponential(n).split('e'), at = Number(power);
    if ($f(Number(`${digits}e${power}`)) === v) return at >= -4 && at < 9 ? Number(`${digits}e${power}`).toFixed(Math.max(0, n - at)) : `${digits}E${at < 0 ? '-' : '+'}${String(Math.abs(at)).padStart(2, '0')}`;
  }
};
const $span = (a, from = 0, length = a.length - from) => (from < 0 || length < 0 || from + length > a.length ? $throw('ArgumentOutOfRangeException') : { a, from, length });
const $seen = (s, i) => (i >= 0 && i < s.length ? s.a[s.from + i] : $throw('IndexOutOfRangeException'));

const $wavesMade = await (async () => {
  try {
    const { instance } = await WebAssembly.instantiate(Uint8Array.from(atob($wavesCode), (c) => c.charCodeAt(0)), { sure: { sin: Math.sin, cos: Math.cos } }), e = instance.exports, m = e.memory.buffer;
    return { sample: e.sample, breaking: e.breaking, waves: new Float32Array(m, e.waves(), 2560), places: new Float32Array(m, e.places(), 3084).fill(1, 2056), out: new Float32Array(m, e.out(), 4112) };
  } catch {
    return null;
  }
})();
const $sampleSideBySide = (() => {
  const Most = 256, k = new Float64Array(Most), dirX = new Float64Array(Most), dirZ = new Float64Array(Most), sideX = new Float64Array(Most), sideZ = new Float64Array(Most), up = new Float64Array(Most), flowX = new Float64Array(Most), flowZ = new Float64Array(Most), down = new Float64Array(Most), ph = new Float64Array(Most), f = Math.fround;
  const Turns = 6.36619772367581382433e-01, A = 1.57079632673412561417, B = 6.07710050630396597660e-11, C = 2.02226624871116645580e-21, Doubt = 2.8421709430404007e-14, Rounder = 6755399441055744;
  const S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03, S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06, S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
  const C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03, C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07, C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;
  const sine = (x) => {
    if (!(Math.abs(x) <= 100000) || x === 0) return f(Math.sin(x));
    const n = x * Turns + Rounder - Rounder, q = n | 0, r = x - n * A - n * B - n * C, z = r * r, h = 0.5 * z, w = 1 - h;
    const v = q & 1 ? w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6))))))) : r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6)))));
    const s = q & 2 ? -v : v, doubt = Math.abs(s) * Doubt, sure = f(s - doubt);
    return sure === f(s + doubt) ? sure : f(Math.sin(x));
  };
  const quick = $wavesMade;
  return (sea, places, n, height, velocity, level, sampled, bare) => {
    const { count, flat, atX } = sea;
    if (n === 0 || n > 1024 || sea.bend !== null || sea.storms !== null || count > Most) return;
    const seam = sea.SeamShare(atX + places[0].x);
    for (let p = 0; p < n; p++) {
      const { x, z } = places[p], here = sea.SeamShare(atX + x);
      if ((here > 0 && here < 1) || here !== seam || !(Math.abs(x) + Math.abs(z) < 20000)) return;
    }
    const phase = seam <= 0 ? sea.phaseHere : sea.phaseAcross;
    if (quick) {
      const { waves: w, places: at, out, sample } = quick;
      for (let i = 0; i < count; i++) {
        const o = flat[i];
        if (bare) sea.Flatten(o, i, sea.floatA[i]);
        w[i] = o.k, w[256 + i] = o.dirX, w[512 + i] = o.dirZ, w[768 + i] = o.sideX, w[1024 + i] = o.sideZ, w[1280 + i] = o.up, w[1536 + i] = o.flowX, w[1792 + i] = o.flowZ, w[2048 + i] = o.flowDown, w[2304 + i] = phase[i];
      }
      for (let p = 0; p < n; p++) (at[p] = places[p].x), (at[1028 + p] = places[p].z);
      for (let p = n; p & 3; p++) (at[p] = at[n - 1]), (at[1028 + p] = at[1027 + n]);
      sample(count, n, level, sea.drifts ? 1 : 0);
      for (let p = 0; p < n; p++) {
        const v = velocity[p];
        height[p] = out[p];
        (v.x = out[1028 + p]), (v.y = out[2056 + p]), (v.z = out[3084 + p]);
      }
      sampled.v = true;
      return;
    }
    for (let i = 0; i < count; i++) {
      const w = flat[i];
      k[i] = w.k, dirX[i] = w.dirX, dirZ[i] = w.dirZ, sideX[i] = w.sideX, sideZ[i] = w.sideZ, up[i] = w.up, flowX[i] = w.flowX, flowZ[i] = w.flowZ, down[i] = w.flowDown, ph[i] = phase[i];
    }
    for (let p = 0; p < n; p++) {
      const px = f(places[p].x), pz = f(places[p].z);
      let x0 = px, z0 = pz;
      for (let step = 0; step < 4; step++) {
        let sx = f(0), sz = f(0);
        for (let i = 0; i < count; i++) {
          const x = f(f(k[i] * f(f(dirX[i] * x0) + f(dirZ[i] * z0))) - ph[i]);
          let c = 0;
          if (Math.abs(x) <= 100000) {
            const m = x * Turns + Rounder - Rounder, q = m | 0, r = x - m * A - m * B - m * C, z = r * r, h = 0.5 * z, w = 1 - h;
            const v = q & 1 ? r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6))))) : w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6)))))));
            const s = (q + 1) & 2 ? -v : v, doubt = Math.abs(s) * Doubt;
            c = f(s - doubt);
            if (c !== f(s + doubt)) c = f(Math.cos(x));
          } else c = f(Math.cos(x));
          sx = f(sx + f(sideX[i] * c));
          sz = f(sz + f(sideZ[i] * c));
        }
        x0 = f(px - sx);
        z0 = f(pz - sz);
      }
      let high = f(0), vx = f(0), vy = f(0), vz = f(0);
      for (let i = 0; i < count; i++) {
        const x = f(f(k[i] * f(f(dirX[i] * x0) + f(dirZ[i] * z0))) - ph[i]);
        let s = 0, c = 1;
        if (Math.abs(x) <= 100000 && x !== 0) {
          const m = x * Turns + Rounder - Rounder, q = m | 0, r = x - m * A - m * B - m * C, z = r * r, h = 0.5 * z, w = 1 - h;
          const a = r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6))))), b = w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6))))))), odd = q & 1;
          const sv = odd ? b : a, cv = odd ? a : b, st = q & 2 ? -sv : sv, ct = (q + 1) & 2 ? -cv : cv, sd = Math.abs(st) * Doubt, cd = Math.abs(ct) * Doubt;
          s = f(st - sd);
          if (s !== f(st + sd)) s = f(Math.sin(x));
          c = f(ct - cd);
          if (c !== f(ct + cd)) c = f(Math.cos(x));
        } else (s = f(Math.sin(x))), (c = f(Math.cos(x)));
        high = f(high + f(up[i] * s));
        vx = f(vx + f(flowX[i] * s));
        vz = f(vz + f(flowZ[i] * s));
        vy = f(vy - f(down[i] * c));
      }
      if (sea.drifts) {
        vx = vz = f(0);
        for (let i = 0; i < count; i++) {
          const s = f(sine(f(f(k[i] * f(f(dirX[i] * px) + f(dirZ[i] * pz))) - ph[i])) + f(f(0.5 * up[i]) * k[i]));
          vx = f(vx + f(flowX[i] * s));
          vz = f(vz + f(flowZ[i] * s));
        }
      }
      height[p] = f(level + high);
      const v = velocity[p];
      (v.x = vx), (v.y = vy), (v.z = vz);
    }
    sampled.v = true;
  };
})();

const $sampleOne = (sea, xz, iterations, rough, Vector) => {
  if (!$wavesMade || iterations !== 4 || sea.drifts) return;
  const v = new Vector(), high = [0], done = { v: false }, shares = $wavesMade.places.subarray(2056, 2060).fill(rough);
  $sampleSideBySide(sea, [{ x: xz.x, z: xz.y }], 1, high, [v], 0, done, true);
  shares.fill(1);
  return done.v ? [high[0], v] : undefined;
};
const $breakingMany = (sea, at, n, into, foldAt) => {
  if (!$wavesMade || !sea.Breaks || n > 1024) return;
  const { waves: w, places, out, breaking } = $wavesMade, { drawn, drawnWaves, phaseHere } = sea.waves, fold = foldAt(sea.strength);
  if (!(fold > 0)) return;
  for (let i = 0; i < drawn; i++) {
    const o = drawnWaves[i];
    w[i] = o.k, w[256 + i] = o.dir.x, w[512 + i] = o.dir.y, w[768 + i] = $f(o.q * o.a), w[2304 + i] = phaseHere[i];
  }
  for (let p = 0; p < n; p++) if (!(Math.abs(places[p] = at[p].x) + Math.abs(places[1028 + p] = at[p].z) < 20000)) return;
  for (let p = n; p & 3; p++) (places[p] = places[n - 1]), (places[1028 + p] = places[1027 + n]);
  breaking(drawn, n, fold);
  for (let p = 0; p < n; p++) into[p] = out[p] < 0 ? 0 : out[p] > 1 ? 1 : out[p];
  return null;
};

const $r = new Float64Array(4);
const $l = (v) => BigInt.asIntN(64, v);
const $lu = (v) => BigInt.asUintN(64, v);
const $dl = (v) => (v >= -9223372036854775808 && v < 9223372036854775808 ? BigInt(Math.trunc(v)) : -9223372036854775808n);
const $lf = (v) => $f(Number(v > -9007199254740992n && v < 9007199254740992n ? v : ((v >> 11n) | (v & 2047n ? 1n : 0n)) << 11n));
const $ldiv = (a, b, rest) => (b === 0n ? $throw('DivideByZeroException') : b === -1n && a === -9223372036854775808n ? $throw('OverflowException') : rest ? a % b : a / b);
const $ldivu = (a, b, rest) => (b === 0n ? $throw('DivideByZeroException') : rest ? a % b : a / b);
const $back = (a, n, reads) => reads(a, a.length - n);
const $lends = (a, i, field) => (field || (i >= 0 && i < a.length) ? { get v() { return a[i]; }, set v(q) { a[i] = q; } } : $throw('IndexOutOfRangeException'));
const $blank = (c) => (c >= 9 && c <= 13) || c === 32 || c === 133 || c === 160 || c === 5760 || (c >= 8192 && c <= 8202) || c === 8232 || c === 8233 || c === 8239 || c === 8287 || c === 12288;
const $trim = (s, all, before = true, after = true) => {
  const out = (c) => (all?.length ? all.includes(c) : $blank(c));
  let from = 0, to = s.length;
  while (before && from < to && out(s.charCodeAt(from))) from++;
  while (after && to > from && out(s.charCodeAt(to - 1))) to--;
  return s.slice(from, to);
};
const $h64 = { h: 0, l: 0 };
const $high = (a, b) => {
  const c = a & 65535, d = a >>> 16, e = b & 65535, f = b >>> 16, low = Math.imul(c, e) >>> 0, one = d * e + (low >>> 16), two = c * f + (one & 65535);
  return (d * f + Math.floor(one / 65536) + Math.floor(two / 65536)) | 0;
};
const $mixes = (n, h, l) => {
  const v = Number(n), near = Number.isSafeInteger(v), a = near ? v | 0 : Number(BigInt.asIntN(32, n)), b = near ? Math.floor(v / 4294967296) | 0 : Number(BigInt.asIntN(32, n >> 32n));
  $h64.l ^= Math.imul(a, l);
  $h64.h ^= ($high(a >>> 0, l) + Math.imul(a, h) + Math.imul(b, l)) | 0;
};
const $stirs = (h, l) => {
  const a = $h64.l ^ ($h64.h >>> 1), b = $h64.h;
  $h64.l = Math.imul(a, l);
  $h64.h = ($high(a >>> 0, l) + Math.imul(a, h) + Math.imul(b, l)) | 0;
};
const $wide = () => { $stirs(4283543511, 3981806797); $stirs(3301882366, 444984403); return (($h64.l ^ ($h64.h >>> 1)) & 16777215) / 16777216; };
const $storm = (seed, i, j, g, salt) => { $h64.h = $h64.l = 0; $mixes(seed, 2654435769, 2135587861); $mixes(i, 3266489917, 668265295); $mixes(j, 374761393, 2654435833); $mixes(g, 3605593784, 1717173651); $mixes((salt + 1) | 0, 668265263, 374761413); return $wide(); };
const $calm = (seed, i, j, g, salt) => { $h64.h = $h64.l = 0; $mixes(seed, 2692095332, 2025677871); $mixes(i, 3875765969, 2696161499); $mixes(j, 2394712816, 2626209507); $mixes(g, 1486448076, 1966558403); $mixes((salt + 1) | 0, 495865383, 3296531023); return $wide(); };
const $fog = (seed, i, j, g, n, salt) => { $h64.h = $h64.l = 0; $mixes(seed, 2654435769, 2135587861); $mixes(i, 3266489917, 668265295); $mixes(j, 374761393, 2654435833); $mixes(g, 668265263, 374761413); $mixes(n, 3605593784, 1717173651); $mixes((salt + 1) | 0, 4283543511, 3981806797); return $wide(); };
const $find = (a, is, none) => { for (const v of a) if (is(v)) return v; return none(); };
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $lay = (a, i, v) => (a[i] !== null && a[i]?.$set ? a[i].$set(v) : (a[i] = v));
const $clear = (a, none, from = 0, n = a.length) => { $within(a, from, n); for (let i = from; i < from + n; i++) $lay(a, i, none()); };
const $copies = (a, i, b, j, n, shares) => { $within(a, i, n), $within(b, j, n); const v = a.slice(i, i + n); if (shares) for (let k = 0; k < n; k++) v[k] = $copy(v[k]); for (let k = 0; k < n; k++) $lay(b, j + k, v[k]); };
const $sized = (a, n, none, shares) => $made(n, none).map((v, i) => (a && i < a.length ? (shares ? $copy(a[i]) : a[i]) : v));
const $cut = (a, from, n) => { $within(a, from, n); a.splice(from, n); };
const $less = (a, b) => (a < b ? -1 : a > b ? 1 : a === b ? 0 : a !== a ? (b !== b ? 0 : -1) : 1);
const $tryAdd = (t, k, v) => !t.has(k) && (t.set(k, v), true);
const $orElse = (t, k, none) => (t.has(k) ? t.get(k) : none);
const $orAdds = (t, k, v) => (t.has(k) ? t.get(k) : (t.set(k, v), v));
const $dropped = (a, is) => { const n = a.all.length; a.all = a.all.filter((v) => !is(v)); return n - a.all.length; };
class $Weak {
  constructor() { this.held = new WeakMap(); }
  has(k) { return this.held.has(k ?? $throw('ArgumentNullException')); }
  read(k, box, none) { const has = this.has(k); box.v = has ? this.held.get(k) : none; return has; }
  makes(k, make) { if (!this.has(k)) this.held.set(k, make(k)); return this.held.get(k); }
  add(k, v) { if (this.has(k)) $throw('ArgumentException'); this.held.set(k, v); }
  delete(k) { return this.held.delete(k ?? $throw('ArgumentNullException')); }
}
const $target = (weak, box) => (box.v = weak.deref() ?? null) !== null;
const $ordinal = (a, b) => (a === b || (a == null && b == null) ? 0 : a == null ? -1 : b == null ? 1 : a < b ? -1 : 1);
const $list = (a) => (Array.isArray(a) ? a : a.$sorted ? a.$sorted() : [...$each(a)]);
const $most = (a, by, way = 1) => { if (!a.length) $throw('InvalidOperationException'); let most = by(a[0]); for (let i = 1; i < a.length; i++) { const v = by(a[i]); if ($less(v, most) * way > 0) most = v; } return most; };
const $order = (from, by, way) => ({ *[Symbol.iterator]() { yield* this.$sorted(); }, from, by: [[by, way]], $sorted() { return $list(this.from).map((v) => [v, ...this.by.map(([k]) => k(v))]).sort((a, b) => { for (let i = 0; i < this.by.length; i++) { const l = $less(a[i + 1], b[i + 1]); if (l) return l * this.by[i][1]; } return 0; }).map((v) => v[0]); } });
const $then = (o, by, way) => ({ ...o, by: [...o.by, [by, way]] });
const $sorts = (a, less, items = null, from = 0, n = a.length) => {
  $within(a, from, n);
  const swap = (i, j) => { const v = a[i]; a[i] = a[j]; a[j] = v; if (items) { const w = items[i]; items[i] = items[j]; items[j] = w; } }, tidy = (i, j) => { if (less(a[i], a[j]) > 0) swap(i, j); };
  const down = (i, many, lo) => {
    const v = a[lo + i - 1], w = items?.[lo + i - 1];
    while (i <= many >> 1) {
      let c = 2 * i;
      if (c < many && less(a[lo + c - 1], a[lo + c]) < 0) c++;
      if (!(less(v, a[lo + c - 1]) < 0)) break;
      a[lo + i - 1] = a[lo + c - 1];
      if (items) items[lo + i - 1] = items[lo + c - 1];
      i = c;
    }
    a[lo + i - 1] = v;
    if (items) items[lo + i - 1] = w;
  };
  const sort = (lo, many, deep) => {
    while (many > 1) {
      if (many === 2) return tidy(lo, lo + 1);
      if (many === 3) return tidy(lo, lo + 1), tidy(lo, lo + 2), tidy(lo + 1, lo + 2);
      if (many <= 16) {
        for (let i = lo; i < lo + many - 1; i++) {
          const v = a[i + 1], w = items?.[i + 1];
          let j = i;
          for (; j >= lo && less(v, a[j]) < 0; j--) { a[j + 1] = a[j]; if (items) items[j + 1] = items[j]; }
          a[j + 1] = v;
          if (items) items[j + 1] = w;
        }
        return;
      }
      if (deep-- === 0) {
        for (let i = many >> 1; i >= 1; i--) down(i, many, lo);
        for (let i = many; i > 1; i--) { swap(lo, lo + i - 1); down(1, i - 1, lo); }
        return;
      }
      const hi = lo + many - 1, mid = lo + ((many - 1) >> 1);
      tidy(lo, mid), tidy(lo, hi), tidy(mid, hi);
      const pivot = a[mid];
      swap(mid, hi - 1);
      let l = lo, r = hi - 1;
      while (l < r) {
        while (less(a[++l], pivot) < 0);
        while (less(pivot, a[--r]) < 0);
        if (l >= r) break;
        swap(l, r);
      }
      if (l !== hi - 1) swap(l, hi - 1);
      sort(l + 1, hi - l, deep);
      many = l - lo;
    }
  };
  let at = from;
  if (less === $less) for (let i = from; i < from + n; i++) if (a[i] !== a[i]) swap(at++, i);
  n -= at - from;
  if (n > 1) sort(at, n, 2 * (32 - Math.clz32(n)));
};

const $turns = (from, to, does) => { let wrong = null; for (let i = from; i < to; i++) try { does(i); } catch (e) { wrong ??= e; } if (wrong) $throw(`AggregateException: ${wrong.message}`); };
const $ran = (does) => { try { return { done: true, wrong: false, value: does() }; } catch (e) { return { done: true, wrong: true, value: e }; } };
const $result = (t) => ($val(t).wrong ? $throw(`AggregateException: ${t.value.message}`) : t.value);

class $Keyed {
  constructor(by) { this.by = by; this.of = new Map(); }
  get size() { return this.of.size; }
  has(k) { return this.of.has(this.by(k)); }
  get(k) { return this.of.get(this.by(k)); }
  set(k, v) { this.of.set(this.by(k), v); }
  delete(k) { return this.of.delete(this.by(k)); }
  clear() { this.of.clear(); }
}

class $Table {
  constructor(by) { this.where = by ? new $Keyed(by) : new Map(); this.kept = []; this.free = []; }
  get size() { return this.where.size; }
  has(k) { return this.where.has(k ?? $throw('ArgumentNullException')); }
  get(k) { const i = this.where.get(k ?? $throw('ArgumentNullException')); return i === undefined ? $throw('KeyNotFoundException') : this.kept[i].Value; }
  read(k, box, none) { const i = this.where.get(k ?? $throw('ArgumentNullException')); box.v = i === undefined ? none : this.kept[i].Value; return i !== undefined; }
  set(k, Value) {
    const was = this.where.get(k ?? $throw('ArgumentNullException'));
    if (was !== undefined) return (this.kept[was] = { Key: k, Value }).Value;
    const i = this.free.length ? this.free.pop() : this.kept.length;
    this.where.set(k, i);
    return (this.kept[i] = { Key: k, Value }).Value;
  }
  add(k, v) { if (this.has(k)) $throw('ArgumentException'); this.set(k, v); }
  joins(k) { if (this.has(k)) return false; this.set(k, true); return true; }
  delete(k) {
    const i = this.where.get(k ?? $throw('ArgumentNullException'));
    if (i === undefined) return false;
    this.where.delete(k);
    this.kept[i] = null;
    this.free.push(i);
    return true;
  }
  clear() { this.where.clear(); this.kept = []; this.free = []; }
  *$pairs() { for (const e of this.kept) if (e) yield e; }
  [Symbol.iterator]() { return this.$pairs(); }
  values() { return new $Side(this, 'Value'); }
  keys() { return new $Side(this, 'Key'); }
}

class $Side {
  constructor(of, side) { this.of = of; this.side = side; }
  get size() { return this.of.size; }
  *[Symbol.iterator]() { for (const e of this.of.$pairs()) yield e[this.side]; }
}

class $Set extends $Table {
  [Symbol.iterator]() { return this.keys()[Symbol.iterator](); }
}

const $ranks = (a, b) => {
  if (!Array.isArray(a)) return typeof a === 'string' || typeof b === 'string' ? $ordinal(a, b) : $less(a, b);
  for (let i = 0; i < a.length; i++) { const l = $ranks(a[i], b[i]); if (l) return l; }
  return 0;
};
class $Ranked {
  constructor() { this.all = []; }
  get size() { return this.all.length; }
  $place(v) { let from = 0, to = this.all.length; while (from < to) { const k = (from + to) >> 1; if ($ranks(this.all[k], v) < 0) from = k + 1; else to = k; } return from; }
  has(v) { const at = this.$place(v); return at < this.all.length && $ranks(this.all[at], v) === 0; }
  joins(v) { const at = this.$place(v); if (at < this.all.length && $ranks(this.all[at], v) === 0) return false; this.all.splice(at, 0, v); return true; }
  delete(v) { const at = this.$place(v); if (!(at < this.all.length && $ranks(this.all[at], v) === 0)) return false; this.all.splice(at, 1); return true; }
  first(none) { return this.all.length ? this.all[0] : none(); }
  last(none) { return this.all.length ? this.all[this.all.length - 1] : none(); }
  clear() { this.all = []; }
  [Symbol.iterator]() { return this.all[Symbol.iterator](); }
}

class $Sorted extends $Table {
  *$pairs() { yield* this.kept.filter((e) => e).sort((a, b) => (a.Key < b.Key ? -1 : a.Key > b.Key ? 1 : 0)); }
}

class $Queue {
  constructor() { this.all = []; this.at = 0; }
  get size() { return this.all.length - this.at; }
  push(v) { this.all.push(v); }
  next() { return this.size ? this.all[this.at] : $throw('InvalidOperationException'); }
  take() {
    const v = this.next();
    this.all[this.at++] = null;
    if (this.at > 64 && this.at * 2 > this.all.length) { this.all = this.all.slice(this.at); this.at = 0; }
    return v;
  }
  sees(box, none) { const has = this.size > 0; box.v = has ? this.next() : none; return has; }
  gives(box, none) { const has = this.size > 0; box.v = has ? this.take() : none; return has; }
  clear() { this.all = []; this.at = 0; }
  *[Symbol.iterator]() { for (let i = this.at; i < this.all.length; i++) yield this.all[i]; }
}

class $Stack {
  constructor() { this.all = []; }
  get size() { return this.all.length; }
  push(v) { this.all.push(v); }
  next() { return this.size ? this.all[this.all.length - 1] : $throw('InvalidOperationException'); }
  take() { const v = this.next(); this.all.pop(); return v; }
  sees(box, none) { const has = this.size > 0; box.v = has ? this.next() : none; return has; }
  gives(box, none) { const has = this.size > 0; box.v = has ? this.take() : none; return has; }
  clear() { this.all = []; }
  *[Symbol.iterator]() { for (let i = this.all.length - 1; i >= 0; i--) yield this.all[i]; }
}

class $Lazy {
  constructor(make) { this.make = make; this.done = false; this.wrong = null; }
  get value() {
    if (this.done) return this.made;
    if (this.wrong) throw this.wrong;
    const make = this.make ?? $throw('InvalidOperationException');
    this.make = null;
    try { this.made = make(); this.done = true; } catch (e) { this.wrong = e; throw e; }
    return this.made;
  }
}

class $Builder {
  constructor(said = '') { this.said = said ?? ''; }
  adds(s) { this.said += s ?? ''; return this; }
  clears() { this.said = ''; return this; }
}

class $Grid {
  constructor(sizes, all) { this.sizes = sizes; this.all = all; }
  get length() { return this.all.length; }
  $twin(copy) { return new $Grid(this.sizes, copy ? this.all.map(copy) : this.all.slice()); }
}
const $grid = (sizes, one) => new $Grid(sizes, $made(sizes.reduce((n, v) => n * v, 1), one));
const $gridPlace = (g, at) => { let i = 0; for (let k = 0; k < at.length; k++) { if (!(at[k] >= 0 && at[k] < g.sizes[k])) $throw('IndexOutOfRangeException'); i = i * g.sizes[k] + at[k]; } return i; };
const $gridAt = (g, i, j, ...more) => (more.length ? g.all[$gridPlace(g, [i, j, ...more])] : i >= 0 && i < g.sizes[0] && j >= 0 && j < g.sizes[1] ? g.all[i * g.sizes[1] + j] : $throw('IndexOutOfRangeException'));
const $gridPut = (g, ...at) => { const v = at.pop(); return (g.all[$gridPlace(g, at)] = v); };
const $gridLends = (g, ...at) => $lends(g.all, $gridPlace(g, at));

const $each = (a) => (typeof a === 'string' ? $chars(a) : a);
const $seq = (walk) => ({ [Symbol.iterator]: walk });
const $select = (a, by) => $seq(function* () { let i = 0; for (const v of $each(a)) yield by(v, i++); });
const $where = (a, is) => $seq(function* () { let i = 0; for (const v of $each(a)) if (is(v, i++)) yield v; });
const $through = (a, by) => $seq(function* () { let i = 0; for (const v of $each(a)) yield* $each(by(v, i++)); });
const $chained = (a, b) => $seq(function* () { yield* $each(a); yield* $each(b); });
const $backward = (a) => $seq(function* () { yield* $list(a).slice().reverse(); });
const $distinct = (a, set) => $seq(function* () { const had = set(); for (const v of $each(a)) if (had.joins(v)) yield v; });
const $part = (a, from, n = Infinity) => $seq(function* () { let i = 0; if (n > 0) for (const v of $each(a)) { if (i++ >= from) yield v; if (i >= Math.max(from, 0) + n) return; } });
const $range = (from, n) => (n < 0 ? $throw('ArgumentOutOfRangeException') : $seq(function* () { for (let i = 0; i < n; i++) yield from + i; }));
const $repeat = (v, n) => (n < 0 ? $throw('ArgumentOutOfRangeException') : $seq(function* () { for (let i = 0; i < n; i++) yield v; }));
const $any = (a, is) => { for (const v of $each(a)) if (is(v)) return true; return false; };
const $first = (a, is, none) => { for (const v of $each(a)) if (is(v)) return v; return none ? none() : $throw('InvalidOperationException'); };
const $sum = (a, by) => { let all = 0; for (const v of $each(a)) all += by(v); return all; };
const $whole = (v) => (v === (v | 0) ? v : $throw('OverflowException'));
const $alikeOne = (a, b) => a === b || (a !== a && b !== b);
const $alike = (a, b) => a.length === b.length && a.every((v, i) => v === b[i]);
const $joined = (set, a) => { for (const v of $each(a)) set.joins(v); return set; };
const $tabled = (table, a, key, value) => { for (const v of $each(a)) table.add(key(v), value(v)); return table; };
const $ids = { of: new WeakMap(), next: 0 };
const $together = (k) => (typeof k === 'number' && !Number.isFinite(k) ? (k !== k ? $throw('a key that is no number') : `${k}`) : Array.isArray(k) ? `(${k.map($together).join()})` : k !== null && typeof k === 'object' ? `#${$ids.of.get(k) ?? ($ids.of.set(k, ++$ids.next), $ids.next)}` : typeof k === 'bigint' ? `${k}n` : JSON.stringify(k ?? null));

const $slice = (a, from, to) => (from < 0 || to < from || to > a.length ? $throw('ArgumentOutOfRangeException') : a.slice(from, to));
const $larger = (a, b) => (a > b ? a : b);
const $smaller = (a, b) => (a < b ? a : b);
const $clamp = (v, least, most) => (least > most ? $throw('ArgumentException') : v < least ? least : v > most ? most : v);
const $digit = (c) => (c < 128 ? c >= 48 && c <= 57 : /\p{Nd}/u.test(String.fromCharCode(c)));
const $upperOne = (c) => { if (c >= 0x1f80 && c < 0x1fb0) return c | 8; if (c === 0x1fb3 || c === 0x1fc3 || c === 0x1ff3) return c + 9; const u = String.fromCharCode(c).toUpperCase(); return u.length === 1 && !(c > 127 && u.charCodeAt(0) < 128) ? u.charCodeAt(0) : c; };
const $called = (names, v) => names.find((n) => n[1] === v)?.[0] ?? String(v);
const $calls = (names, s) => s.split(',').reduce((all, one) => { one = one.trim(); const at = names.find((n) => n[0] === one); return all | (at ? at[1] : /^[+-]?\d+$/.test(one) ? Number(one) : $throw('ArgumentException')); }, 0);
const $sign = (v) => (v < 0 || Object.is(v, -0) ? '-' : '');
const $written = (v, sure, whole, least, most) => {
  if (!Number.isFinite(v)) return String(v);
  const [digits, ten] = Math.abs(v).toExponential(sure - 1).split('e'), all = digits.replace('.', ''), keep = Number(ten) + 1 + most;
  const n = keep < 0 ? 0n : BigInt(all.slice(0, keep).padEnd(keep, '0') || '0') + (all[keep] >= '5' ? 1n : 0n), said = String(n).padStart(most + 1, '0');
  const rest = said.slice(said.length - most, said.length), after = most ? rest.slice(0, Math.max(least, rest.replace(/0+$/, '').length)) : '';
  return `${$sign(v)}${said.slice(0, said.length - most).padStart(whole, '0')}${after ? `.${after}` : ''}`;
};
const $fixed = (v, most) => {
  if (!Number.isFinite(v)) return String(v);
  const all = Math.abs(v).toFixed(100), end = all.length - 100 + most, even = /^50*$/.test(all.slice(end)) && Number(all[end - 1] === '.' ? all[end - 2] : all[end - 1]) % 2 === 0;
  return $sign(v) + (even ? all.slice(0, most ? end : end - 1) : Math.abs(v).toFixed(most));
};
const $reads = (s, kind, thousands) => {
  if (s == null) return null;
  s = $trim(s, null);
  if (kind === 'int') return /^[+-]?\d+$/.test(s) && Number(s) === (Number(s) | 0) ? Number(s) | 0 : null;
  if (thousands && /^[+-]?\d[\d,]*(\.|[eE]|$)/.test(s)) s = s.replaceAll(',', '');
  if (!/^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?$/.test(s)) { const said = /^([+-]?)(nan|infinity)$/i.exec(s); if (!said) return null; return said[2].length === 3 ? NaN : said[1] === '-' ? -Infinity : Infinity; }
  return kind === 'float' ? $f(Number(s)) : Number(s);
};
const $removes = (a, v) => { const i = a.indexOf(v); if (i >= 0) a.splice(i, 1); return i >= 0; };
const $ranged = (a, from, n) => { $within(a, from, n); return a.slice(from, from + n); };
const $indexFrom = (s, c, from) => (from < 0 || from > s.length ? $throw('ArgumentOutOfRangeException') : s.indexOf(c, from));
const $mean = (a, by) => { const all = $list(a); return all.length ? $sum(all, by) / all.length : $throw('InvalidOperationException'); };
const $folds = (a, from, by, own = false) => { const all = $list(a); if (own && !all.length) $throw('InvalidOperationException'); let so = own ? all[0] : from; for (let i = own ? 1 : 0; i < all.length; i++) so = by(so, all[i]); return so; };
const $after = (a, is) => $seq(function* () { let begun = false; for (const v of $each(a)) if ((begun ||= !is(v))) yield v; });
const $until = (a, is) => $seq(function* () { for (const v of $each(a)) { if (!is(v)) return; yield v; } });
const $butLast = (a, n) => $seq(function* () { const all = $list(a); yield* all.slice(0, all.length - Math.max(0, n)); });
const $zipped = (a, b, by) => $seq(function* () { const other = $each(b)[Symbol.iterator](); for (const v of $each(a)) { const w = other.next(); if (w.done) return; yield by(v, w.value); } });
