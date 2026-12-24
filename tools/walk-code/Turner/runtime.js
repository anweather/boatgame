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
const $letter = (c) => (c < 128 ? (c >= 65 && c <= 90) || (c >= 97 && c <= 122) : /\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne = (c) => { const l = String.fromCharCode(c).toLowerCase(); return l.length === 1 ? l.charCodeAt(0) : c; };
const $lower = (s) => (/^[\0-\x7f]*$/.test(s) ? s.toLowerCase() : $text($chars(s).map($lowerOne)));
const $sub = (s, from, many = s.length - from) => (from < 0 || many < 0 || from + many > s.length ? $throw('ArgumentOutOfRangeException') : s.substr(from, many));
const $getOrAdd = (d, k, make) => { if (!d.has(k)) d.add(k, make(k)); return d.get(k); };
const $based = (s, by) => { const digits = by === 16 ? /^(0x)?[0-9a-f]+$/i : by === 10 ? /^[+-]?[0-9]+$/ : by === 8 ? /^[0-7]+$/ : /^[01]+$/; return digits.test(s) ? parseInt(s, by) | 0 : $throw('FormatException'); };
const $removeAll = (a, gone) => { let k = 0; for (let i = 0; i < a.length; i++) if (!gone(a[i])) a[k++] = a[i]; const n = a.length - k; a.length = k; return n; };
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
const $remove = (a, v) => { const i = a.indexOf(v); if (i >= 0) a.splice(i, 1); return i >= 0; };
const $addAll = (a, b) => { const n = b.length; for (let i = 0; i < n; i++) a.push(b[i]); };

const $sin = (v) => $f(Math.sin(v));
const $cos = (v) => $f(Math.cos(v));
const $sinCos = (v) => [$f(Math.sin(v)), $f(Math.cos(v))];
const $said = (v) => {
  if (v !== v || Math.abs(v) === Infinity) return v !== v ? 'NaN' : v > 0 ? 'Infinity' : '-Infinity';
  if (v === 0) return Object.is(v, -0) ? '-0' : '0';
  for (let n = 0; n < 9; n++) {
    const [digits, power] = v.toExponential(n).split('e'), at = Number(power);
    if ($f(Number(`${digits}e${power}`)) === v) return at >= -5 && at < 15 ? Number(`${digits}e${power}`).toFixed(Math.max(0, n - at)) : `${digits}E${at < 0 ? '-' : '+'}${String(Math.abs(at)).padStart(2, '0')}`;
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
const $trim = (s, all) => {
  const out = (c) => (all?.length ? all.includes(c) : (c >= 9 && c <= 13) || c === 32 || c === 133 || c === 160 || c === 5760 || (c >= 8192 && c <= 8202) || c === 8232 || c === 8233 || c === 8239 || c === 8287 || c === 12288);
  let from = 0, to = s.length;
  while (from < to && out(s.charCodeAt(from))) from++;
  while (to > from && out(s.charCodeAt(to - 1))) to--;
  return s.slice(from, to);
};
const $find = (a, is, none) => { for (const v of a) if (is(v)) return v; return none(); };
const $u = (v) => (v > -1 && v < 4294967296 ? Math.trunc(v) >>> 0 : $throw('a number too large for a uint'));
const $h64 = { h: 0, l: 0 };
const $high = (a, b) => {
  const c = a & 65535, d = a >>> 16, e = b & 65535, f = b >>> 16, low = Math.imul(c, e) >>> 0, one = d * e + (low >>> 16), two = c * f + (one & 65535);
  return (d * f + Math.floor(one / 65536) + Math.floor(two / 65536)) | 0;
};
const $folds = (n, h, l) => {
  if (!Number.isSafeInteger(n)) $throw('a place in the hash too far for a page');
  const a = n | 0, b = Math.floor(n / 4294967296) | 0;
  $h64.l ^= Math.imul(a, l);
  $h64.h ^= ($high(a >>> 0, l) + Math.imul(a, h) + Math.imul(b, l)) | 0;
};
const $stirs = (h, l) => {
  const a = $h64.l ^ ($h64.h >>> 1), b = $h64.h;
  $h64.l = Math.imul(a, l);
  $h64.h = ($high(a >>> 0, l) + Math.imul(a, h) + Math.imul(b, l)) | 0;
};
const $wide = () => { $stirs(4283543511, 3981806797); $stirs(3301882366, 444984403); return (($h64.l ^ ($h64.h >>> 1)) & 16777215) / 16777216; };
const $storm = (seed, i, j, g, salt) => { $h64.h = $h64.l = 0; $folds(seed, 2654435769, 2135587861); $folds(Number(i), 3266489917, 668265295); $folds(Number(j), 374761393, 2654435833); $folds(Number(g), 3605593784, 1717173651); $folds((salt + 1) | 0, 668265263, 374761413); return $wide(); };
const $calm = (seed, i, j, g, salt) => { $h64.h = $h64.l = 0; $folds(seed, 2692095332, 2025677871); $folds(Number(i), 3875765969, 2696161499); $folds(Number(j), 2394712816, 2626209507); $folds(Number(g), 1486448076, 1966558403); $folds((salt + 1) | 0, 495865383, 3296531023); return $wide(); };
const $fog = (seed, i, j, g, n, salt) => { $h64.h = $h64.l = 0; $folds(seed, 2654435769, 2135587861); $folds(Number(i), 3266489917, 668265295); $folds(Number(j), 374761393, 2654435833); $folds(Number(g), 668265263, 374761413); $folds(Number(n), 3605593784, 1717173651); $folds((salt + 1) | 0, 4283543511, 3981806797); return $wide(); };
const $longMax = (a, b) => (a > b ? a : b);
const $longMin = (a, b) => (a < b ? a : b);
const $clamped = (v, lo, hi) => (lo > hi ? $throw('ArgumentException') : v < lo ? lo : v > hi ? hi : v);
const $lazy = (makes) => ({ value() { if (makes) { this.kept = makes(); makes = null; } return this.kept; } });
const $orAdds = (t, k, makes) => { if (!t.has(k)) t.set(k, makes(k)); return t.get(k); };
const $removeAll = (a, is) => { const n = a.length, left = a.filter((v) => !is(v)); a.length = 0; for (const v of left) a.push(v); return n - left.length; };
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $lay = (a, i, v) => (a[i] !== null && a[i]?.$set ? a[i].$set(v) : (a[i] = v));
const $clear = (a, none, from = 0, n = a.length) => { $within(a, from, n); for (let i = from; i < from + n; i++) $lay(a, i, none()); };
const $copies = (a, i, b, j, n, shares) => { $within(a, i, n), $within(b, j, n); const v = a.slice(i, i + n); if (shares) for (let k = 0; k < n; k++) v[k] = $copy(v[k]); for (let k = 0; k < n; k++) $lay(b, j + k, v[k]); };
const $sized = (a, n, none, shares) => $made(n, none).map((v, i) => (a && i < a.length ? (shares ? $copy(a[i]) : a[i]) : v));
const $cut = (a, from, n) => { $within(a, from, n); a.splice(from, n); };
const $less = (a, b) => (a < b ? -1 : a > b ? 1 : a === b ? 0 : a !== a ? (b !== b ? 0 : -1) : 1);
const $list = (a) => a.$sorted?.() ?? a;
const $most = (a, by) => { if (!a.length) $throw('InvalidOperationException'); let most = by(a[0]); for (let i = 1; i < a.length; i++) { const v = by(a[i]); if ($less(v, most) > 0) most = v; } return most; };
const $order = (from, by, way) => ({ from, by: [[by, way]], $sorted() { return $list(this.from).map((v) => [v, ...this.by.map(([k]) => k(v))]).sort((a, b) => { for (let i = 0; i < this.by.length; i++) { const l = $less(a[i + 1], b[i + 1]); if (l) return l * this.by[i][1]; } return 0; }).map((v) => v[0]); } });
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
    if (was !== undefined) return void (this.kept[was] = { Key: k, Value });
    const i = this.free.length ? this.free.pop() : this.kept.length;
    this.where.set(k, i);
    this.kept[i] = { Key: k, Value };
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
  *[Symbol.iterator]() { for (const e of this.kept) if (e) yield e; }
  *values() { for (const e of this.kept) if (e) yield e.Value; }
  *keys() { for (const e of this.kept) if (e) yield e.Key; }
}

class $Sorted extends $Table {
  $all() { return this.kept.filter((e) => e).sort((a, b) => (a.Key < b.Key ? -1 : a.Key > b.Key ? 1 : 0)); }
  *[Symbol.iterator]() { yield* this.$all(); }
  *values() { for (const e of this.$all()) yield e.Value; }
  *keys() { for (const e of this.$all()) yield e.Key; }
}
