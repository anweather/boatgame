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
const $blank = (c) => (c >= 9 && c <= 13) || c === 32 || c === 133 || c === 160 || c === 5760 || (c >= 8192 && c <= 8202) || c === 8232 || c === 8233 || c === 8239 || c === 8287 || c === 12288;
const $trim = (s, all, before = true, after = true) => {
  const out = (c) => (all?.length ? all.includes(c) : $blank(c));
  let from = 0, to = s.length;
  while (before && from < to && out(s.charCodeAt(from))) from++;
  while (after && to > from && out(s.charCodeAt(to - 1))) to--;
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
const $together = (k) => (Array.isArray(k) ? `(${k.map($together).join()})` : k !== null && typeof k === 'object' ? `#${$ids.of.get(k) ?? ($ids.of.set(k, ++$ids.next), $ids.next)}` : typeof k === 'bigint' ? `${k}n` : JSON.stringify(k ?? null));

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
