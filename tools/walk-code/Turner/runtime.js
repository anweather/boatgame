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
const $addAll = (a, b) => { const n = b.length; for (let i = 0; i < n; i++) a.push(b[i]); };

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
