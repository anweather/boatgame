// The game's own C# (unity/Assets/Boat/Scripts/LandPlan/Erosion) turned by tools/erosion-page/make.mjs, never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $div = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a / b) | 0);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $less = (a, b) => (a < b ? -1 : a > b ? 1 : a === b ? 0 : a !== a ? (b !== b ? 0 : -1) : 1);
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
class AgesAsked {
  constructor() { this.cell = 0; this.creep = 5200; this.ground = null; this.holds = null; this.levels = 4; this.rain = null; this.seed = 0; this.slack = 200; this.soft = 60000; this.soil = 150000; this.uneven = 230; this.wanders = 3000; this.wide = 0; this.years = 25000; }
  Grain(a, b) { { return $i($f(Seeded_Grain(this.seed, (a + 700 | 0), (b + 900 | 0)) * 256));
}
}
  Patch(c, d) { { let e = 28160;
let a = $div(c, e);
let b = $div(d, e);
let f = Math.floor((((c - Math.imul(a, e) | 0) * 256) / e));
let g = Math.floor((((d - Math.imul(b, e) | 0) * 256) / e));
let h = (($i($f(Seeded_Grain(this.seed, (a + 700 | 0), (b + 900 | 0)) * 256)) * (256 - f)) + ($i($f(Seeded_Grain(this.seed, ((a + 1 | 0) + 700 | 0), (b + 900 | 0)) * 256)) * f));
let i = (($i($f(Seeded_Grain(this.seed, (a + 700 | 0), ((b + 1 | 0) + 900 | 0)) * 256)) * (256 - f)) + ($i($f(Seeded_Grain(this.seed, ((a + 1 | 0) + 700 | 0), ((b + 1 | 0) + 900 | 0)) * 256)) * f));
return (Math.floor((((h * (256 - g)) + (i * g)) / 65536)) / 256);
}
}
  RainFrom(c, d) { { (this.rain = $made(Math.imul(this.wide, this.wide), () => 0));
let j = (this.wide / 2 | 0);
let k = Math.floor(Math.sqrt(((c * c) + (d * d))));
{ let l = 0;
for (; (l < this.rain.length); (l = (l + 1 | 0))) { let m = Math.floor(((((($rem(l, this.wide) - j) * c) + (($div(l, this.wide) - j) * d)) * 430) / (j * k)));
$put(this.rain, l, (256 + $i(Math.max((-180), Math.min(180, m))) | 0));
}
}
}
}
  SoftnessAt(n, c, d, o) { let $1, $2, $3, $4, $5, $6; { let p = (((n + ((c * 9) * ($i($f(Seeded_Unit_Int32_Int32_Int32(this.seed, 1, 1771) * 9)) - 4 | 0))) + ((d * 9) * ($i($f(Seeded_Unit_Int32_Int32_Int32(this.seed, 2, 1771) * 9)) - 4 | 0))) + 262144000);
let q = $i(Math.floor((p / 983040)));
let r = (Seeded_Unit_Int32_Int32_Int32(this.seed, q, 1770) < 0.3400000035762787);
(o.v = (r ? 370 : 235));
let s = Math.floor(((this.soft * ((256 - this.uneven) + ((2 * this.uneven) * ($1 = $div(c, 28160), $2 = $div(d, 28160), $3 = Math.floor((((c - Math.imul($1, 28160) | 0) * 256) / 28160)), $4 = Math.floor((((d - Math.imul($2, 28160) | 0) * 256) / 28160)), $5 = (($i($f(Seeded_Grain(this.seed, ($1 + 700 | 0), ($2 + 900 | 0)) * 256)) * (256 - $3)) + ($i($f(Seeded_Grain(this.seed, (($1 + 1 | 0) + 700 | 0), ($2 + 900 | 0)) * 256)) * $3)), $6 = (($i($f(Seeded_Grain(this.seed, ($1 + 700 | 0), (($2 + 1 | 0) + 900 | 0)) * 256)) * (256 - $3)) + ($i($f(Seeded_Grain(this.seed, (($1 + 1 | 0) + 700 | 0), (($2 + 1 | 0) + 900 | 0)) * 256)) * $3)), (Math.floor(((($5 * (256 - $4)) + ($6 * $4)) / 65536)) / 256))))) / 256));
return (r ? Math.floor((s * 0.35)) : s);
}
}
  StepsOf(t) { { return $at(AgesAsked_Steps, Math.min(((t + 4 | 0) - this.levels | 0), 3));
}
}
  get TiltEast() { { return ($i($f(Seeded_Unit_Int32_Int32_Int32(this.seed, 1, 1771) * 9)) - 4 | 0);
}
}
  get TiltNorth() { { return ($i($f(Seeded_Unit_Int32_Int32_Int32(this.seed, 2, 1771) * 9)) - 4 | 0);
}
}
  YearsBefore(t) { { let u = 0;
{ let v = 0;
for (; (v < t); (v = (v + 1 | 0))) { (u = (u + ((v === (this.levels - 1 | 0)) ? (this.years - this.YearsBefore(v) | 0) : (Math.imul(this.years, $at(AgesAsked_Share, Math.min(((v + 4 | 0) - this.levels | 0), 3))) / 100 | 0)) | 0));
}}
return u;
}
}
  YearsOf(t) { { return ((t === (this.levels - 1 | 0)) ? (this.years - this.YearsBefore(t) | 0) : (Math.imul(this.years, $at(AgesAsked_Share, Math.min(((t + 4 | 0) - this.levels | 0), 3))) / 100 | 0));
}
}
}
class BankKept {
  constructor() { this.from = 0; this.kept = 0; this.seed = 0; this.to = 0; }
  $new(w, x, y, z) { let $1; { ($1 = [w, x, y, z], (this.from = $1[0]), (this.to = $1[1]), (this.kept = $1[2]), (this.seed = $1[3]));
}
return this; }
  Bears(A, B, j) { { let C = $f(Seeded_Unit_Int32_Int32_Int32(this.seed, (Math.imul(A, 2) + j | 0), (B ? 1 : 2)) * 150);
let D = ((Math.abs((((Math.imul(A, 2) + j | 0) - this.from | 0) - this.to | 0)) * 90) / Math.max(1, (this.to - this.from | 0)));
return ((20 + $i(Math.floor(C)) | 0) + $i(Math.floor((D * 0.7))) | 0);
}
}
  Holds(A, E, F) { let $1, $2, $3, $4; { if (((A < (this.from - 1 | 0)) || (A > (this.to + 1 | 0)))) { return 0;
}let B = (E > 0);
let G = 0;
let H = (Math.imul(A, 2) + $i(Math.floor(((F / 256) + 0.5))) | 0);
{ let I = (H - 1 | 0);
for (; (I <= (H + 1 | 0)); (I = (I + 1 | 0))) { if (($1 = (I >> 1), (((($1 >= this.from) && ($1 <= this.to)) && (this.kept > 0)) && (this.kept >= ($2 = (I & 1), $3 = $f(Seeded_Unit_Int32_Int32_Int32(this.seed, (Math.imul($1, 2) + $2 | 0), (B ? 1 : 2)) * 150), $4 = ((Math.abs((((Math.imul($1, 2) + $2 | 0) - this.from | 0) - this.to | 0)) * 90) / Math.max(1, (this.to - this.from | 0))), ((20 + $i(Math.floor($3)) | 0) + $i(Math.floor(($4 * 0.7))) | 0)))))) { (G = Math.max(G, ((I === H) ? 256 : 190)));
}}}
return G;
}
}
  KindOf(A, B) { { return ((((A - this.from | 0) / 12 | 0) + (B ? 0 : 1) | 0) % 3 | 0);
}
}
  Stands(A, B, j) { let $1, $2; { return ((((A >= this.from) && (A <= this.to)) && (this.kept > 0)) && (this.kept >= ($1 = $f(Seeded_Unit_Int32_Int32_Int32(this.seed, (Math.imul(A, 2) + j | 0), (B ? 1 : 2)) * 150), $2 = ((Math.abs((((Math.imul(A, 2) + j | 0) - this.from | 0) - this.to | 0)) * 90) / Math.max(1, (this.to - this.from | 0))), ((20 + $i(Math.floor($1)) | 0) + $i(Math.floor(($2 * 0.7))) | 0))));
}
}
}
class LongAges {
  constructor() { this.asideX = null; this.asideY = null; this.asked = null; this.cell = 0; this.done = null; this.flow = null; this.ground = null; this.holds = null; this.leans = null; this.level = null; this.link = null; this.load = null; this.open = null; this.order = null; this.pooled = null; this.rain = null; this.reach = 0; this.softness = null; this.soil = null; this.start = null; this.steepest = null; this.water = null; this.wide = 0; }
  Between(w, J, l) { { let a = $rem(l, this.wide);
let b = $div(l, this.wide);
let h = (Math.imul(Math.min((b / 2 | 0), (J - 1 | 0)), J) + Math.min((a / 2 | 0), (J - 1 | 0)) | 0);
let K = ((((a & 1) === 1) && ((a / 2 | 0) < (J - 1 | 0))) ? 1 : 0);
let L = ((((b & 1) === 1) && ((b / 2 | 0) < (J - 1 | 0))) ? J : 0);
return $i(Math.floor((((($at(w, h) + $at(w, (h + K | 0))) + $at(w, (h + L | 0))) + $at(w, ((h + K | 0) + L | 0))) / 4)));
}
}
  Crept(M) { { let N = Math.min(40, Math.floor(((((this.asked.creep * M) * 256) / ((this.cell * this.cell) / 65536)) / 1048576)));
if ((N <= 0)) { return;
}{ let O = 0;
for (; (O < this.reach); (O = (O + 1 | 0))) { let l = $at(this.order, O);
let a = $rem(l, this.wide);
let b = $div(l, this.wide);
if ((($at(this.flow, l) < 0) || ($at(this.holds, l) === 0))) { continue;
}let P = 0;
let Q = 0;
{ let I = 0;
for (; (I < 4); (I = (I + 1 | 0))) { let R = ((Math.imul((b + $at(LongAges_StepY, I) | 0), this.wide) + a | 0) + $at(LongAges_StepX, I) | 0);
if (($at(this.ground, R) <= 0)) { continue;
}(P = (P + $at(this.ground, R)));
(Q = (Q + 1 | 0));
}
}
$put(this.level, l, ((Q < 4) ? 0 : Math.floor(((((P - (4 * $at(this.ground, l))) * N) * $at(this.holds, l)) / 65536))));
}
}
{ let O = 0;
for (; (O < this.reach); (O = (O + 1 | 0))) { let l = $at(this.order, O);
if ((($at(this.flow, l) < 0) || ($at(this.holds, l) === 0))) { continue;
}$put(this.ground, l, ($at(this.ground, l) + $i($at(this.level, l)) | 0));
$put(this.soil, l, $i(Math.max(0, ($at(this.soil, l) + $at(this.level, l)))));
}
}
}
}
  CutDown(M) { { let S = (this.cell * this.cell);
{ let O = 0;
for (; (O < this.reach); (O = (O + 1 | 0))) { let l = $at(this.order, O);
let R = (($at(this.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(this.flow, l)), this.wide) | 0) + $at(LongAges_StepX, $at(this.flow, l)) | 0));
$put(this.load, l, 0);
if ((R < 0)) { continue;
}let T = $at(this.ground, l);
let U = Math.max($at(this.ground, R), 0);
if (((T <= U) || $at(this.pooled, l))) { continue;
}let V = Math.floor((Math.floor(Math.sqrt(($at(this.water, l) * S))) / 256));
let W = $at(this.link, (Math.imul(l, 8) + $at(this.flow, l) | 0));
let X = (U + Math.floor((((T - U) * 1048576) / (1048576 + Math.floor((((Math.floor(((this.asked.soil * $at(this.holds, l)) / 256)) * M) * V) / (64 * W)))))));
let Y = (T - X);
let Z = X;
if ((Y > $at(this.soil, l))) { let B = Math.floor(((M * (Y - $at(this.soil, l))) / Y));
let aa = Math.max((T - $at(this.soil, l)), U);
(Z = (U + Math.floor((((aa - U) * 1048576) / (1048576 + Math.floor(((($at(this.softness, l) * B) * V) / (64 * W))))))));
}
let ab = ($at(this.ground, R) + Math.floor((W * $at(this.steepest, l))));
if ((($at(this.holds, l) > 0) && (Z > ab))) { (Z = (Z - Math.floor((((Z - ab) * $at(this.holds, l)) / 256))));
}$put(this.load, l, (T - Z));
$put(this.soil, l, $i(Math.max(0, ($at(this.soil, l) - $at(this.load, l)))));
$put(this.ground, l, $i(Z));
}
}
}
}
  Drained() { let $1; { let ac = Math.imul(this.wide, this.wide);
this.open.Clear();
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { let a = $rem(l, this.wide);
let b = $div(l, this.wide);
let ad = ((((($at(this.ground, l) <= 0) || (a === 0)) || (b === 0)) || (a === (this.wide - 1 | 0))) || (b === (this.wide - 1 | 0)));
$put(this.done, l, ad);
$put(this.flow, l, (-1));
if (!ad) { continue;
}$put(this.level, l, $at(this.ground, l));
if (this.Shore(a, b)) { this.open.Push($at(this.ground, l), l);
}}
}
let ae = 0;
{ while (((this.open.Count > 0))) { let l = this.open.Pop();
$put(this.order, ($1 = ae, (ae = ($1 + 1 | 0)), $1), l);
let a = $rem(l, this.wide);
let b = $div(l, this.wide);
let H = $at(this.level, l);
{ let I = 0;
for (; (I < 8); (I = (I + 1 | 0))) { let af = (a + $at(LongAges_StepX, I) | 0);
let ag = (b + $at(LongAges_StepY, I) | 0);
if (((((af < 0) || (ag < 0)) || (af >= this.wide)) || (ag >= this.wide))) { continue;
}let R = (Math.imul(ag, this.wide) + af | 0);
if ($at(this.done, R)) { continue;
}$put(this.done, R, true);
$put(this.flow, R, 0);
$put(this.level, R, Math.max($at(this.ground, R), (H + 1)));
this.open.Push($at(this.level, R), R);
}
}
}
}
(this.reach = ae);
{ let O = 0;
for (; (O < ae); (O = (O + 1 | 0))) { let l = $at(this.order, O);
$put(this.pooled, l, ($at(this.level, l) > $at(this.ground, l)));
this.Steepest(l);
}
}
}
}
  Gathered() { { { let O = 0;
for (; (O < this.reach); (O = (O + 1 | 0))) { $put(this.water, $at(this.order, O), 0);
}}
{ let O = (this.reach - 1 | 0);
for (; (O >= 0); (O = (O - 1 | 0))) { let l = $at(this.order, O);
let R = (($at(this.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(this.flow, l)), this.wide) | 0) + $at(LongAges_StepX, $at(this.flow, l)) | 0));
if ((R < 0)) { continue;
}$put(this.water, l, ($at(this.water, l) + $at(this.rain, l)));
$put(this.water, R, ($at(this.water, R) + $at(this.water, l)));
}
}
}
}
  Hardness() { let $1, $2; { { let O = 0;
for (; (O < this.reach); (O = (O + 1 | 0))) { let o; let l = $at(this.order, O);
$put(this.softness, l, Math.floor(((($2 = this.asked.SoftnessAt(($at(this.ground, l) - $at(this.soil, l) | 0), Math.imul($rem(l, this.wide), this.cell), Math.imul($div(l, this.wide), this.cell), ($1 = { v: null })), (o = $1.v), $2) * $at(this.holds, l)) / 256)));
$put(this.steepest, l, o);
}
}
}
}
  Into(l) { { return (($at(this.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(this.flow, l)), this.wide) | 0) + $at(LongAges_StepX, $at(this.flow, l)) | 0));
}
}
  LaidDown(M) { { { let O = (this.reach - 1 | 0);
for (; (O >= 0); (O = (O - 1 | 0))) { let l = $at(this.order, O);
let R = (($at(this.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(this.flow, l)), this.wide) | 0) + $at(LongAges_StepX, $at(this.flow, l)) | 0));
if ((R < 0)) { continue;
}let ah = $at(this.load, l);
let ai = 0;
if ($at(this.pooled, l)) { (ai = Math.min(ah, ($at(this.level, l) - $at(this.ground, l))));
} else { (ai = Math.min(Math.floor(((ah * this.asked.slack) / (256 * Math.max(Math.floor(($at(this.water, l) / 256)), 1)))), Math.floor((ah * 0.5))));
let aj = (Math.floor(($at(this.link, (Math.imul(l, 8) + $at(this.flow, l) | 0)) * 16)) - ($at(this.ground, l) - Math.max($at(this.ground, R), 0) | 0));
(ai = Math.max(0, Math.min(ai, Math.floor((aj / 2)))));
}
(ai = Math.floor(((ai * $at(this.holds, l)) / 256)));
$put(this.ground, l, ($at(this.ground, l) + $i(ai) | 0));
$put(this.soil, l, ($at(this.soil, l) + $i(ai) | 0));
$put(this.load, R, ($at(this.load, R) + (ah - ai)));
}
}
}
}
  Lay(v) { { let ac = Math.imul(this.wide, this.wide);
(this.asideX = $made(ac, () => 0));
(this.asideY = $made(ac, () => 0));
(this.link = $made(Math.imul(ac, 8), () => 0));
(this.leans = $made(Math.imul(ac, 8), () => 0));
(this.flow = $made(ac, () => 0));
(this.order = $made(ac, () => 0));
(this.water = $made(ac, () => 0));
(this.load = $made(ac, () => 0));
(this.level = $made(ac, () => 0));
(this.done = $made(ac, () => false));
(this.pooled = $made(ac, () => false));
(this.softness = $made(ac, () => 0));
(this.steepest = $made(ac, () => 0));
(this.open = new LowestFirst().$new(ac));
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { $put(this.asideX, l, $i($f($f($f(Seeded_Grain(this.asked.seed, l, (11 + v | 0)) * 2) - 1) * 90)));
$put(this.asideY, l, $i($f($f($f(Seeded_Grain(this.asked.seed, l, (31 + v | 0)) * 2) - 1) * 90)));
}
}
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { { let I = 0;
for (; (I < 8); (I = (I + 1 | 0))) { let a = ($rem(l, this.wide) + $at(LongAges_StepX, I) | 0);
let b = ($div(l, this.wide) + $at(LongAges_StepY, I) | 0);
if (((((a < 0) || (b < 0)) || (a >= this.wide)) || (b >= this.wide))) { continue;
}let R = (Math.imul(b, this.wide) + a | 0);
$put(this.leans, (Math.imul(l, 8) + I | 0), (4096 - $i($f(Seeded_Grain(((this.asked.seed + 51 | 0) + v | 0), l, I) * $f(this.asked.wanders))) | 0));
let ak = ((Math.imul($at(LongAges_StepX, I), 256) + $at(this.asideX, R) | 0) - $at(this.asideX, l) | 0);
let al = ((Math.imul($at(LongAges_StepY, I), 256) + $at(this.asideY, R) | 0) - $at(this.asideY, l) | 0);
$put(this.link, (Math.imul(l, 8) + I | 0), $i(Math.floor(((Math.floor(Math.sqrt((((ak * ak) + (al * al)) * 65536))) * this.cell) / 65536))));
}
}
}}
}
}
  Level(v, am) { let $1; { let J = this.wide;
let an = null;
let ao = this.soil;
if ((v > 0)) { (an = this.ground);
{ let l = 0;
for (; (l < an.length); (l = (l + 1 | 0))) { $put(an, l, ($at(an, l) - $at(this.start, l) | 0));
}}
}
(this.wide = ($div((this.asked.wide - 1 | 0), am) + 1 | 0));
(this.cell = Math.imul(this.asked.cell, am));
let ac = Math.imul(this.wide, this.wide);
(this.start = this.Taken(this.asked.ground, am));
(this.holds = this.Taken(this.asked.holds, am));
(this.rain = this.Taken(this.asked.rain, am));
(this.ground = this.start.slice());
(this.soil = $made(ac, () => 0));
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { if ((v === 0)) { $put(this.soil, l, (($at(this.start, l) > 0) ? 65536 : 0));
continue;
}
$put(this.ground, l, ($at(this.ground, l) + $i(Math.floor(((this.Between(an, J, l) * $at(this.holds, l)) / 256))) | 0));
if (($at(this.start, l) > 0)) { $put(this.ground, l, Math.max($at(this.ground, l), Math.min($at(this.start, l), 32768)));
}$put(this.soil, l, this.Between(ao, J, l));
}
}
this.Lay(v);
let ap = $at(AgesAsked_Steps, Math.min(((v + 4 | 0) - this.asked.levels | 0), 3));
let M = ($1 = this.asked, ((v === ($1.levels - 1 | 0)) ? ($1.years - $1.YearsBefore(v) | 0) : (Math.imul($1.years, $at(AgesAsked_Share, Math.min(((v + 4 | 0) - $1.levels | 0), 3))) / 100 | 0)));
{ let aq = 0;
for (; (aq < ap); (aq = (aq + 1 | 0))) { this.Step($div(M, ap));
}}
this.Gathered();
}
}
  $new(ar) { { (this.asked = ar);
let am = (1 << (ar.levels - 1 | 0));
{ let v = 0;
for (; (v < ar.levels); (v = (v + 1 | 0)), (am = (am / 2 | 0))) { this.Level(v, am);
}}
}
return this; }
  Shore(a, b) { { { let I = 0;
for (; (I < 8); (I = (I + 1 | 0))) { let af = (a + $at(LongAges_StepX, I) | 0);
let ag = (b + $at(LongAges_StepY, I) | 0);
if ((((((af >= 0) && (ag >= 0)) && (af < this.wide)) && (ag < this.wide)) && ($at(this.ground, (Math.imul(ag, this.wide) + af | 0)) > 0))) { return true;
}}
}
return false;
}
}
  Steepest(l) { { if (($at(this.flow, l) < 0)) { return;
}let a = $rem(l, this.wide);
let b = $div(l, this.wide);
let as_ = (-1);
let G = 0;
{ let I = 0;
for (; (I < 8); (I = (I + 1 | 0))) { let R = ((Math.imul((b + $at(LongAges_StepY, I) | 0), this.wide) + a | 0) + $at(LongAges_StepX, I) | 0);
let at = ($at(this.level, l) - $at(this.level, R));
if ((at <= 0)) { continue;
}let au = Math.floor(((at * $at(this.leans, (Math.imul(l, 8) + I | 0))) / $at(this.link, (Math.imul(l, 8) + I | 0))));
if (((au < G) || ((au === G) && (as_ >= 0)))) { continue;
}(G = au);
(as_ = I);
}
}
$put(this.flow, l, as_);
}
}
  Step(M) { { this.Drained();
this.Gathered();
this.Hardness();
this.CutDown(M);
this.LaidDown(M);
this.Crept(M);
}
}
  Taken(w, av) { { let x = $made(Math.imul(this.wide, this.wide), () => 0);
{ let b = 0;
for (; (b < this.wide); (b = (b + 1 | 0))) { { let a = 0;
for (; (a < this.wide); (a = (a + 1 | 0))) { $put(x, (Math.imul(b, this.wide) + a | 0), $at(w, (Math.imul(Math.imul(b, av), this.asked.wide) + Math.imul(a, av) | 0)));
}}
}}
return x;
}
}
}
class LowestFirst {
  constructor() { this.Count = 0; this.held = null; }
  Clear() { { (this.Count = 0);
}
}
  $new(G) { { (this.held = $made((G + 1 | 0), () => 0));
}
return this; }
  Pop() { { let aw = $at(this.held, 0);
let ax = $at(this.held, (this.Count = (this.Count - 1 | 0)));
let I = 0;
{ while ((true)) { let v = (Math.imul(I, 2) + 1 | 0);
if ((v >= this.Count)) { break;
}if ((((v + 1 | 0) < this.Count) && ($at(this.held, (v + 1 | 0)) < $at(this.held, v)))) { (v = (v + 1 | 0));
}if (($at(this.held, v) >= ax)) { break;
}$put(this.held, I, $at(this.held, v));
(I = v);
}
}
$put(this.held, I, ax);
return $i((aw - (Math.floor((aw / 2097152)) * 2097152)));
}
}
  Push(n, ay) { let $1; { let az = ((n * 2097152) + ay);
let I = ($1 = this.Count, (this.Count = ($1 + 1 | 0)), $1);
{ while (((I > 0))) { let aA = ((I - 1 | 0) >> 1);
if (($at(this.held, aA) <= az)) { break;
}$put(this.held, I, $at(this.held, aA));
(I = aA);
}
}
$put(this.held, I, az);
}
}
}
class StormGround {
  constructor() { this.along = null; this.bank = null; this.bare = null; this.bed = null; this.beds = null; this.bend = null; this.beside = null; this.block = null; this.cellX = null; this.cellY = null; this.cutAll = 0; this.first = 0; this.ground = null; this.half = null; this.held = null; this.kept = null; this.laidAll = 0; this.least = null; this.left = 0; this.listed = null; this.load = null; this.low = 0; this.many = 0; this.mouth = 0; this.off = null; this.root = null; this.seaAll = 0; this.settled = null; this.share = null; this.sill = null; this.slope = null; this.start = null; this.starts = null; this.station = null; this.stationX = null; this.stationY = null; this.stations = 0; this.steps = 0; this.surface = null; this.tall = 0; this.undermined = null; this.where = null; this.wide = 0; }
  At(a, b) { { return (((((a < 0) || (b < 0)) || (a >= this.wide)) || (b >= this.tall)) ? (-1) : $at(this.where, (Math.imul(b, this.wide) + a | 0)));
}
}
  Bar(aB) { let $1, $2; { let aC = 0;
{ let aD = 0;
for (; (aD < 2); (aD = (aD + 1 | 0))) { { let ac = $at(this.starts, (this.mouth + 1 | 0));
for (; (ac < $at(this.starts, this.stations)); (ac = (ac + 1 | 0))) { let G; let af = $at(this.listed, ac);
let aE = ($2 = this.BarAt(af, ($1 = { v: null })), (G = $1.v), $2);
if (((aE <= 0) || ($at(this.ground, af) >= G))) { continue;
}if ((aD === 0)) { (aC = (aC + aE));
} else { $put(this.ground, af, ($at(this.ground, af) + $i(Math.min(Math.floor(((aB * aE) / Math.max(aC, 1))), (Math.floor(((G - $at(this.ground, af)) / 5)) + 1))) | 0));
}}
}
}}
}
}
  BarAt(af, G) { { let aF = ((($at(this.station, af) - this.mouth | 0) * 2) + ($at(this.along, af) / 256));
let aG = (Math.abs(($at(this.off, af) + 500)) / 256);
let aH = Math.abs(((aF - 13) + ((aG * aG) / 26)));
let aI = (15 - Math.min(15, aG));
(G.v = Math.floor((65536 * ((0.34 - ((aH * aH) * 0.02)) - (Math.max(0, (2.6 - Math.abs((($at(this.off, af) / 256) - 3)))) * 0.2)))));
return ((aH > 7) ? 0 : Math.floor(((7 - aH) * aI)));
}
}
  Beach(aJ, L, aK, a, b) { let $1; { let aL = (40632.32 + Math.floor(((($1 = this.beds, $1.On($1.ages.ground, (a + 700), (b - 300))) - aJ) / 16)));
let aM = Math.abs(((this.mouth - 3) - (L / 256)));
let at = ((L > ((this.mouth - 3) * 256)) ? 14 : 70);
let aI = Math.max(0, (Math.abs(aK) - 1100));
let aN = Math.floor(((aL - (((aM * aM) * 65536) / at)) - (aI * 16)));
return Math.max(aJ, aN);
}
}
  Carry(aO) { { let aB = 0;
{ let I = 0;
for (; (I <= this.mouth); (I = (I + 1 | 0))) { (aB = (aB + $at(this.load, I)));
$put(this.load, I, 0);
let aP = Math.floor(((($at(this.root, I) * $at(this.slope, I)) * (aO + 20)) * 6));
if ((aB <= aP)) { continue;
}let ai = Math.floor(((aB - aP) / 6));
(aB = (aB - this.Lay(I, ai)));
}
}
(this.seaAll = (this.seaAll + aB));
this.Bar(aB);
}
}
  Cells(aQ, aR, aS) { let $1, $2, $3, $4, $5, $6, $7; { { let l = 0;
for (; (l < aQ.length); (l = (l + 1 | 0))) { let af = $at(this.where, l);
if ((af < 0)) { continue;
}let I = $at(aQ, l);
let h = Math.max(0, (I - 1 | 0));
let i = Math.min((this.stations - 1 | 0), (I + 1 | 0));
let a = (this.left + Math.imul($rem(l, this.wide), 128) | 0);
let b = (this.low + Math.imul($div(l, this.wide), 128) | 0);
let ak = ($at(this.stationX, i) - $at(this.stationX, h) | 0);
let al = ($at(this.stationY, i) - $at(this.stationY, h) | 0);
let W = Math.max(1, Math.floor(Math.sqrt(((ak * ak) + (al * al)))));
$put(this.cellX, af, $rem(l, this.wide));
$put(this.cellY, af, $div(l, this.wide));
$put(this.station, af, I);
$put(this.along, af, $i(Math.floor(((((a - $at(this.stationX, I)) * ak) + ((b - $at(this.stationY, I)) * al)) / W))));
$put(this.off, af, $i(Math.floor(((((b - $at(this.stationY, I)) * ak) - ((a - $at(this.stationX, I)) * al)) / W))));
let aJ = ($1 = this.beds, $1.On($1.ages.ground, a, b));
let aT = this.beds.Bedded(a, b, aJ);
let aU = this.beds.On(aS, a, b);
let ad = Math.max(0, Math.min(256, Math.floor(((((I <= (this.mouth - 16 | 0)) ? 3584 : ((I >= this.mouth) ? 8704 : (3584 + (Math.imul(5120, ((I - this.mouth | 0) + 16 | 0)) / 16 | 0) | 0))) - Math.floor(Math.sqrt($at(aR, l)))) / 2))));
let L = ((I * 256) + Math.max((-256), Math.min(256, Math.floor(($at(this.along, af) / 2)))));
let aV = Math.max(0, Math.min(256, Math.floor(((L - ((this.mouth - 11 | 0) * 256)) / 5))));
(aT = Math.floor((((aT * (256 - aV)) + (($3 = (40632.32 + Math.floor(((($2 = this.beds, $2.On($2.ages.ground, (a + 700), (b - 300))) - aJ) / 16))), $4 = Math.abs(((this.mouth - 3) - (L / 256))), $5 = ((L > ((this.mouth - 3) * 256)) ? 14 : 70), $6 = Math.max(0, (Math.abs($at(this.off, af)) - 1100)), $7 = Math.floor((($3 - ((($4 * $4) * 65536) / $5)) - ($6 * 16))), Math.max(aJ, $7)) * aV)) / 256)));
$put(this.start, af, $i(Math.floor((((aT * ad) + (aU * (256 - ad))) / 256))));
$put(this.beside, af, Math.max(0, Math.min((this.stations - 1 | 0), (($at(this.along, af) < 0) ? (I - 1 | 0) : (I + 1 | 0)))));
$put(this.share, af, $i(Math.min(256, Math.floor((Math.abs($at(this.along, af)) / 2)))));
let aW = Math.abs($at(this.off, af));
$put(this.block, af, $i(Math.floor((Seeded_Unit_Int32_Int32_Int32((this.bed.many + 1770 | 0), ((Math.imul(I, 2) + $i(Math.floor((($at(this.along, af) / 256) + 0.5))) | 0) / 3 | 0), (($at(this.off, af) > 0) ? 1 : 2)) * 256))));
$put(this.held, af, (((((this.kept == null) || (aW < ($at(this.half, I) - 200))) || (aW > ($at(this.half, I) + 1100))) || (I > this.mouth)) ? 0 : this.kept.Holds((I + this.first | 0), $at(this.off, af), $at(this.along, af))));
$put(this.bare, af, (((((this.kept != null) && ($at(this.held, af) < 200)) && ((I + this.first | 0) >= this.kept.from)) && ((I + this.first | 0) <= this.kept.to)) ? (256 + Math.imul((256 - this.kept.kept | 0), 2) | 0) : 256));
let aX = ((aW <= $at(this.half, I)) ? 65536 : (((aW <= ($at(this.half, I) + (((640 * (0.35 + ($at(this.block, af) / 400))) * $at(this.bare, af)) / 400))) && (I <= this.mouth)) ? 85196.8 : 6553));
if ((I > (this.mouth - 11 | 0))) { (aX = Math.max(aX, (78643.2 * Math.max(0, Math.min(1, ((($at(this.half, I) + 1900) - aW) / 1100))))));
}$put(this.least, af, $i(Math.floor(($at(this.start, af) - ((aX * ad) / 256)))));
}
}
}
}
  Claim(I, aQ, aR) { { let P = ((I <= (this.mouth - 16 | 0)) ? 3584 : ((I >= this.mouth) ? 8704 : (3584 + (Math.imul(5120, ((I - this.mouth | 0) + 16 | 0)) / 16 | 0) | 0)));
let af = (($at(this.stationX, I) - this.left | 0) / 128 | 0);
let ag = (($at(this.stationY, I) - this.low | 0) / 128 | 0);
let aY = (P / 128 | 0);
{ let b = Math.max(0, (ag - aY | 0));
for (; (b <= Math.min((this.tall - 1 | 0), (ag + aY | 0))); (b = (b + 1 | 0))) { { let a = Math.max(0, (af - aY | 0));
for (; (a <= Math.min((this.wide - 1 | 0), (af + aY | 0))); (a = (a + 1 | 0))) { let ak = ((this.left + Math.imul(a, 128) | 0) - $at(this.stationX, I) | 0);
let al = ((this.low + Math.imul(b, 128) | 0) - $at(this.stationY, I) | 0);
let aZ = ((ak * ak) + (al * al));
let l = (Math.imul(b, this.wide) + a | 0);
if (((aZ > (P * P)) || (($at(aQ, l) >= 0) && (aZ >= $at(aR, l))))) { continue;
}$put(aQ, l, I);
$put(aR, l, aZ);
}
}
}}
}
}
  Day() { { { let af = 0;
for (; (af < this.many); (af = (af + 1 | 0))) { let I = $at(this.station, af);
let aM = ($at(this.start, af) - $at(this.ground, af));
if (((I > ((this.mouth - 11 | 0) - 1 | 0)) && ($at(this.start, af) < 131072))) { $put(this.ground, af, ($at(this.ground, af) + $i(Math.floor((aM * ((I > this.mouth) ? 0.18 : 0.34)))) | 0));
} else { if (((Math.abs($at(this.off, af)) < $at(this.half, I)) && (aM > 0))) { $put(this.ground, af, ($at(this.ground, af) + $i(Math.floor((aM * 0.04))) | 0));
}}}
}
this.Runs(0);
}
}
  Dig() { let $1, $2; { { let af = 0;
for (; (af < this.many); (af = (af + 1 | 0))) { let I = $at(this.station, af);
let t = Math.floor(($at(this.surface, $at(this.station, af)) + ((($at(this.surface, $at(this.beside, af)) - $at(this.surface, $at(this.station, af))) * $at(this.share, af)) / 256)));
let ba = (t - $at(this.ground, af));
if (((ba <= 0) || (I > (this.mouth + 3 | 0)))) { continue;
}let bb = Math.min(384, Math.floor(((ba * 256) / Math.max($at(this.bank, I), 4096))));
let bc = Math.max((-256), Math.min(256, Math.floor((($at(this.off, af) * $at(this.bend, I)) / $at(this.half, I)))));
let bd = ((I > (this.mouth - 11 | 0)) ? 3 : 1);
let be = (Math.max(0, (Math.floor(((($at(this.root, I) * Math.min($at(this.slope, I), 700)) * Math.floor(((bb * (256 + (bc * 0.8))) / 256))) / 4096)) - Math.floor(($at(this.settled, I) * ((bd > 1) ? 0.3 : ((bc < 70) ? 1.04 : (($at(this.bare, af) > 256) ? (225 / $at(this.bare, af)) : 0.92))))))) * 1);
let bf = Math.min(Math.floor((((be * 1500) * bd) / $at(this.settled, I))), (1300 * bd));
let Y = Math.min(Math.floor(((bf * (256 - $at(this.held, af))) / 256)), Math.max(0, ($at(this.ground, af) - $at(this.least, af))));
$put(this.ground, af, ($at(this.ground, af) - $i(Y) | 0));
$put(this.load, I, ($at(this.load, I) + Y));
(this.cutAll = (this.cutAll + Y));
if ((($at(this.held, af) >= 200) || (bc < (-60)))) { continue;
}{ let aZ = 0;
for (; (aZ < 4); (aZ = (aZ + 1 | 0))) { let R = ($1 = ($at(this.cellX, af) + $at(StormGround_StepX, aZ) | 0), $2 = ($at(this.cellY, af) + $at(StormGround_StepY, aZ) | 0), ((((($1 < 0) || ($2 < 0)) || ($1 >= this.wide)) || ($2 >= this.tall)) ? (-1) : $at(this.where, (Math.imul($2, this.wide) + $1 | 0))));
if (((((R < 0) || ($at(this.ground, R) <= (t - 2000))) || (($at(this.ground, R) - $at(this.ground, af) | 0) < 13107)) || ($at(this.held, R) >= 200))) { continue;
}$put(this.undermined, R, ($at(this.undermined, R) + $i(Math.floor(((((((Math.min(bf, 900) * (200 + (bc * 1.8))) / 256) * (256 - $at(this.held, R))) / 256) * $at(this.bare, R)) / 256))) | 0));
}
}
}
}
}
}
  Drop(w, x, at) { let $1; { let ai = Math.floor((at * 0.45));
$put(this.ground, w, ($at(this.ground, w) - $i(at) | 0));
$put(this.ground, x, ($at(this.ground, x) + $i(ai) | 0));
($1 = $at(this.station, x), $put(this.load, $1, ($at(this.load, $1) + (at - ai))));
(this.cutAll = (this.cutAll + (at - ai)));
}
}
  Fall() { { { let af = 0;
for (; (af < this.many); (af = (af + 1 | 0))) { if (($at(this.undermined, af) > (900 + Math.imul($at(this.block, af), 14) | 0))) { $put(this.undermined, af, 0);
let bg = this.Lowest(af);
if ((bg < 0)) { continue;
}let at = Math.min(($at(this.ground, af) - $at(this.least, af)), Math.floor((($at(this.ground, af) - $at(this.ground, bg)) * 0.8)));
if ((at > 0)) { this.Drop(af, bg, at);
}}
let U = this.Lowest(af);
if ((U < 0)) { continue;
}let o = ((($at(this.held, af) >= 200) ? 1.4 : (0.42 + ($at(this.block, af) * 0.0012))) * 65536);
let be = (($at(this.ground, af) - $at(this.ground, U)) - o);
if ((be <= 0)) { continue;
}this.Drop(af, U, Math.min(Math.floor((be * 0.6)), Math.max(0, ($at(this.ground, af) - $at(this.least, af)))));
}
}
}
}
  Lay(I, ai) { { let aC = 0;
let bh = 0;
{ let aD = 0;
for (; (aD < 2); (aD = (aD + 1 | 0))) { { let ac = $at(this.starts, I);
for (; (ac < $at(this.starts, (I + 1 | 0))); (ac = (ac + 1 | 0))) { let af = $at(this.listed, ac);
let ba = (Math.floor(($at(this.surface, $at(this.station, af)) + ((($at(this.surface, $at(this.beside, af)) - $at(this.surface, $at(this.station, af))) * $at(this.share, af)) / 256))) - $at(this.ground, af));
let bi = (90 - Math.max((-256), Math.min(256, Math.floor((($at(this.off, af) * $at(this.bend, I)) / $at(this.half, I))))));
if ((((ba < 5000) || (bi <= 0)) || (Math.abs($at(this.off, af)) > ($at(this.half, I) + 256 | 0)))) { continue;
}let aE = Math.floor(((bi * Math.min(ba, 40000)) / 4096));
if ((aD === 0)) { (aC = (aC + aE));
} else { let s = Math.min(Math.min(Math.floor(((ai * aE) / Math.max(aC, 1))), Math.floor((ba / 3))), 2600);
$put(this.ground, af, ($at(this.ground, af) + $i(s) | 0));
(bh = (bh + s));
}
}
}
}}
(this.laidAll = (this.laidAll + bh));
return bh;
}
}
  Level(af) { { return Math.floor(($at(this.surface, $at(this.station, af)) + ((($at(this.surface, $at(this.beside, af)) - $at(this.surface, $at(this.station, af))) * $at(this.share, af)) / 256)));
}
}
  List() { let $1, $2, $3; { { let af = 0;
for (; (af < this.many); (af = (af + 1 | 0))) { ($1 = ($at(this.station, af) + 1 | 0), $put(this.starts, $1, ($at(this.starts, $1) + 1 | 0)));
}}
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { $put(this.starts, (I + 1 | 0), ($at(this.starts, (I + 1 | 0)) + $at(this.starts, I) | 0));
}}
let bj = this.starts.slice();
{ let af = 0;
for (; (af < this.many); (af = (af + 1 | 0))) { $put(this.listed, ($2 = $at(this.station, af), ($3 = $at(bj, $2), $put(bj, $2, ($3 + 1 | 0)), $3)), af);
}}
}
}
  Lowest(af) { let $1, $2; { let as_ = (-1);
{ let aZ = 0;
for (; (aZ < 4); (aZ = (aZ + 1 | 0))) { let R = ($1 = ($at(this.cellX, af) + $at(StormGround_StepX, aZ) | 0), $2 = ($at(this.cellY, af) + $at(StormGround_StepY, aZ) | 0), ((((($1 < 0) || ($2 < 0)) || ($1 >= this.wide)) || ($2 >= this.tall)) ? (-1) : $at(this.where, (Math.imul($2, this.wide) + $1 | 0))));
if ((((R >= 0) && ($at(this.ground, R) < $at(this.ground, af))) && ((as_ < 0) || ($at(this.ground, R) < $at(this.ground, as_))))) { (as_ = R);
}}
}
return as_;
}
}
  Nearest(aR, bk) { let $1; { let aQ = $made(Math.imul(this.wide, this.tall), () => 0);
(aR.v = $made(Math.imul(this.wide, this.tall), () => 0));
{ let l = 0;
for (; (l < aQ.length); (l = (l + 1 | 0))) { $put(aQ, l, (-1));
}}
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { this.Claim(I, aQ, aR.v);
}}
(bk.v = 0);
{ let l = 0;
for (; (l < aQ.length); (l = (l + 1 | 0))) { $put(this.where, l, (($at(aQ, l) < 0) ? (-1) : ($1 = bk.v, (bk.v = ($1 + 1 | 0)), $1)));
}}
return aQ;
}
}
  Outside(af, I) { { return Math.max((-256), Math.min(256, Math.floor((($at(this.off, af) * $at(this.bend, I)) / $at(this.half, I)))));
}
}
  Roots(af, bc, bd) { { return ((bd > 1) ? 0.3 : ((bc < 70) ? 1.04 : (($at(this.bare, af) > 256) ? (225 / $at(this.bare, af)) : 0.92)));
}
}
  RoundOf(I) { { return ((I <= (this.mouth - 16 | 0)) ? 3584 : ((I >= this.mouth) ? 8704 : (3584 + (Math.imul(5120, ((I - this.mouth | 0) + 16 | 0)) / 16 | 0) | 0)));
}
}
  Runs(aO) { { { let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { let bl = 2147483647;
{ let ac = $at(this.starts, I);
for (; (ac < $at(this.starts, (I + 1 | 0))); (ac = (ac + 1 | 0))) { let af = $at(this.listed, ac);
if (((Math.abs($at(this.off, af)) <= $at(this.half, I)) && ($at(this.ground, af) < bl))) { (bl = $at(this.ground, af));
}}
}
$put(this.sill, I, ((bl === 2147483647) ? ((I > 0) ? $at(this.sill, (I - 1 | 0)) : 0) : bl));
}
}
let aL = 0;
{ let I = Math.max(0, (this.mouth - 11 | 0));
for (; (I <= this.mouth); (I = (I + 1 | 0))) { (aL = Math.max(aL, $at(this.sill, I)));
}}
let aV = ((aO === 0) && (aL > 27525.12));
let U = ((aO > 0) ? 7864.32 : 0);
{ let I = (this.stations - 1 | 0);
for (; (I >= 0); (I = (I - 1 | 0))) { let ba = Math.floor((($at(this.bank, I) * (34 + (aO * 0.76))) / 256));
if ((I > this.mouth)) { (ba = 0);
}if ((aV && (I > (this.mouth - 11 | 0)))) { (ba = (-4587.52));
} else { (U = Math.max((U + 1), ($at(this.sill, I) + ba)));
}$put(this.surface, I, $i(U));
}
}
{ let aD = 0;
for (; (aD < 6); (aD = (aD + 1 | 0))) { { let I = 1;
for (; (I < this.mouth); (I = (I + 1 | 0))) { $put(this.surface, I, $i(Math.floor(((($at(this.surface, (I - 1 | 0)) + (2 * $at(this.surface, I))) + $at(this.surface, (I + 1 | 0))) / 4))));
}}
}}
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { let h = Math.max(0, (I - 3 | 0));
let i = Math.min((this.stations - 1 | 0), (I + 3 | 0));
$put(this.slope, I, $i(Math.max(((I > this.mouth) ? 0 : 6), Math.floor(((($at(this.surface, h) - $at(this.surface, i)) * 4096) / (((i - h | 0) * 2) * 65536))))));
}
}
}
}
  Stations() { { let aM = Math.max(0, (this.bed.many - 7 | 0));
let ax = (this.bed.many - 1 | 0);
let ak = ($at(this.bed.x, ax) - $at(this.bed.x, aM) | 0);
let al = ($at(this.bed.y, ax) - $at(this.bed.y, aM) | 0);
let W = Math.max(1, Math.floor(Math.sqrt(((ak * ak) + (al * al)))));
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { let i = Math.min((this.first + I | 0), ax);
let bm = Math.max(0, ((this.first + I | 0) - ax | 0));
$put(this.stationX, I, ($at(this.bed.x, i) + $i(Math.floor((((ak * bm) * 512) / W))) | 0));
$put(this.stationY, I, ($at(this.bed.y, i) + $i(Math.floor((((al * bm) * 512) / W))) | 0));
$put(this.half, I, ($at(this.bed.half, i) + Math.imul(bm, 90) | 0));
$put(this.bend, I, ((bm > 0) ? 0 : $at(this.bed.bend, i)));
$put(this.bank, I, $at(this.bed.bank, i));
$put(this.root, I, $i(Math.floor(Math.sqrt($at(this.bed.water, i)))));
}
}
}
}
  Step(aO) { { this.Runs(aO);
this.Dig();
this.Fall();
this.Carry(aO);
(this.steps = (this.steps + 1 | 0));
}
}
  $new(bn, aS, bo, bp, y) { let $1, $2, $3; { let aR; (this.beds = bn);
(this.kept = y);
(this.bed = $at(bn.all, bo));
(this.first = Math.max(0, (this.bed.many - bp | 0)));
(this.mouth = ((this.bed.many - 1 | 0) - this.first | 0));
(this.stations = ((this.mouth + 1 | 0) + 24 | 0));
(this.stationX = $made(this.stations, () => 0));
(this.stationY = $made(this.stations, () => 0));
(this.half = $made(this.stations, () => 0));
(this.bend = $made(this.stations, () => 0));
(this.bank = $made(this.stations, () => 0));
(this.root = $made(this.stations, () => 0));
(this.surface = $made(this.stations, () => 0));
(this.sill = $made(this.stations, () => 0));
(this.slope = $made(this.stations, () => 0));
(this.settled = $made(this.stations, () => 0));
(this.load = $made(this.stations, () => 0));
this.Stations();
let K = (-2147483648);
let aO = (-2147483648);
(this.left = 2147483647);
(this.low = 2147483647);
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { (this.left = Math.min(this.left, ($at(this.stationX, I) - 8704 | 0)));
(this.low = Math.min(this.low, ($at(this.stationY, I) - 8704 | 0)));
(K = Math.max(K, ($at(this.stationX, I) + 8704 | 0)));
(aO = Math.max(aO, ($at(this.stationY, I) + 8704 | 0)));
}
}
(this.left = Math.imul((this.left / 128 | 0), 128));
(this.low = Math.imul((this.low / 128 | 0), 128));
(this.wide = (((K - this.left | 0) / 128 | 0) + 1 | 0));
(this.tall = (((aO - this.low | 0) / 128 | 0) + 1 | 0));
(this.where = $made(Math.imul(this.wide, this.tall), () => 0));
let aQ = ($3 = this.Nearest(($1 = { v: null }), ($2 = { v: null })), (aR = $1.v), (this.many = $2.v), $3);
(this.cellX = $made(this.many, () => 0));
(this.cellY = $made(this.many, () => 0));
(this.station = $made(this.many, () => 0));
(this.beside = $made(this.many, () => 0));
(this.share = $made(this.many, () => 0));
(this.bare = $made(this.many, () => 0));
(this.off = $made(this.many, () => 0));
(this.along = $made(this.many, () => 0));
(this.start = $made(this.many, () => 0));
(this.least = $made(this.many, () => 0));
(this.held = $made(this.many, () => 0));
(this.block = $made(this.many, () => 0));
(this.undermined = $made(this.many, () => 0));
this.Cells(aQ, aR, aS);
(this.ground = this.start.slice());
(this.starts = $made((this.stations + 1 | 0), () => 0));
(this.listed = $made(this.many, () => 0));
this.List();
this.Runs(256);
{ let I = 0;
for (; (I < this.stations); (I = (I + 1 | 0))) { $put(this.settled, I, $i(Math.max(60, Math.floor(((($at(this.root, I) * Math.min($at(this.slope, I), 700)) * 256) / 4096)))));
}}
this.Runs(0);
}
return this; }
}
class StreamBed {
  constructor() { this.bank = null; this.bed = null; this.bend = null; this.floor = null; this.half = null; this.into = (-1); this.many = 0; this.slope = null; this.water = null; this.x = null; this.y = null; }
}
class StreamBeds {
  constructor() { this.ages = null; this.all = []; this.buckets = 0; this.near = null; }
  Bedded(a, b, n) { let $1, $2, $3, $4; { let I; let bo = ($2 = this.Nearest_Double_Double_Int32(a, b, ($1 = { v: null })), (I = $1.v), $2);
if (((bo < 0) || (n <= (-65536)))) { return n;
}let bq = this.InBed(bo, I, a, b, n);
let br = bq;
if ((($at(this.all, bo).into >= 0) && (I > ($at(this.all, bo).many - 12 | 0)))) { let H; let bs = ($4 = this.Nearest_Double_Double_Int32_Int32(a, b, $at(this.all, bo).into, ($3 = { v: null })), (H = $3.v), $4);
if ((bs >= 0)) { (br = Math.min(bq, this.InBed(bs, H, a, b, n)));
}}
return br;
}
}
  Bucketed(g) { { return $i(Math.max(0, Math.min((this.buckets - 1), Math.floor((g / 8192)))));
}
}
  Falls(a, b, I, be) { { let h = Math.max(0, (I - be | 0));
let i = Math.min((a.length - 1 | 0), (I + be | 0));
let at = Math.max(0, (this.On(this.ages.ground, $at(a, h), $at(b, h)) - this.On(this.ages.ground, $at(a, i), $at(b, i))));
return $i(Math.floor(((at * 256) / (((i - h | 0) * 2) * 65536))));
}
}
  GroundAt(a, b) { { return this.On(this.ages.ground, a, b);
}
}
  InBed(bo, I, a, b, n) { let $1, $2; { let F; let aq = $at(this.all, bo);
let E = ($2 = this.Off(aq, I, a, b, ($1 = { v: null })), (F = $1.v), $2);
let N = Math.min(256, Math.floor(((Math.abs(F) * 256) / 512)));
let R = Math.max(0, Math.min((aq.many - 1 | 0), ((F < 0) ? (I - 1 | 0) : (I + 1 | 0))));
if ((((I === 0) && (F < 0)) || ((I === (aq.many - 1 | 0)) && (F > 0)))) { (E = (Math.abs(E) + Math.abs(F)));
}let q = StreamBeds_Between(aq.bed, I, R, N);
let bt = StreamBeds_Between(aq.bank, I, R, N);
let j = StreamBeds_Between(aq.half, I, R, N);
let bu = StreamBeds_Between(aq.floor, I, R, N);
let bv = StreamBeds_Between(aq.bend, I, R, N);
let aW = Math.abs(E);
let bw = (((E * bv) >= 0) ? Math.abs(bv) : (-Math.abs(bv)));
let t = (q + bt);
if ((aW <= j)) { let bx = (Math.floor(((E * 256) / j)) - Math.floor((bv * 0.45)));
let by = Math.floor(((((bt * 0.42) * bx) * bx) / 65536));
return Math.min(n, (q + Math.min(by, Math.floor((bt * 0.6)))));
}
let bz = (150 + Math.floor(((256 - bw) * 1.7)));
let ad = (Math.floor(((E < 0) ? (-256) : 256)) - Math.floor((bv * 0.45)));
let bA = (q + Math.min(Math.floor(((((bt * 0.42) * ad) * ad) / 65536)), Math.floor((bt * 0.6))));
let bm = (aW - j);
let aA = ((bm >= bz) ? t : (bA + Math.floor((((t - bA) * bm) / bz))));
if ((bm > bz)) { (aA = (aA + Math.floor(((bm - bz) * 6))));
}if (((aW <= bu) || (bm < bz))) { return aA;
}let bB = (aW - Math.max(bu, (j + bz)));
return ((n > aA) ? Math.min(n, (aA + Math.floor((bB * 230)))) : Math.max(n, (aA - Math.floor((bB * 110)))));
}
}
  Laid(a, b, bC, bD, bE) { let $1; { let ac = a.length;
let aq = ($1 = new StreamBed(), ($1.many = ac), ($1.into = bD), ($1.x = $made(ac, () => 0)), ($1.y = $made(ac, () => 0)), ($1.bed = $made(ac, () => 0)), ($1.bank = $made(ac, () => 0)), ($1.half = $made(ac, () => 0)), ($1.floor = $made(ac, () => 0)), ($1.bend = $made(ac, () => 0)), ($1.slope = $made(ac, () => 0)), ($1.water = bC.slice()), $1);
let aO = $made(ac, () => 0);
{ let I = 0;
for (; (I < ac); (I = (I + 1 | 0))) { $put(aq.x, I, $i($at(a, I)));
$put(aq.y, I, $i($at(b, I)));
$put(aq.half, I, $i((200 + Math.floor((Math.floor(Math.sqrt($at(bC, I))) * 1.75)))));
$put(aO, I, this.On(this.ages.ground, $at(a, I), $at(b, I)));
}
}
{ let I = 1;
for (; (I < ac); (I = (I + 1 | 0))) { $put(aO, I, Math.min($at(aO, I), $at(aO, (I - 1 | 0))));
}}
{ let aD = 0;
for (; (aD < 20); (aD = (aD + 1 | 0))) { { let I = 1;
for (; (I < (ac - 1 | 0)); (I = (I + 1 | 0))) { $put(aO, I, Math.floor(((($at(aO, (I - 1 | 0)) + (2 * $at(aO, I))) + $at(aO, (I + 1 | 0))) / 4)));
}}
}}
let ax = 1.7976931348623157E+308;
{ let I = 0;
for (; (I < ac); (I = (I + 1 | 0))) { let bF = Math.max(0, (I - 6 | 0));
let bG = Math.min((ac - 1 | 0), (I + 6 | 0));
$put(aq.slope, I, $i(Math.max(1, Math.floor(((($at(aO, bF) - $at(aO, bG)) * 256) / (((bG - bF | 0) * 2) * 65536))))));
let aB = Math.min(256, ((I * 256) / 12));
let o = Math.floor((((26000 + ($at(aq.half, I) * 80)) * aB) / 256));
let q = Math.min(ax, ($at(aO, I) - Math.floor((o * 0.75))));
let bH = ((bD >= 0) ? bE : (-16384));
(q = Math.max(q, bH));
(ax = q);
$put(aq.bed, I, $i(q));
$put(aq.bank, I, $i(o));
let bI = ($at(a, I) - $at(a, Math.max(0, (I - 4 | 0))));
let bJ = ($at(b, I) - $at(b, Math.max(0, (I - 4 | 0))));
let bK = ($at(a, Math.min((ac - 1 | 0), (I + 4 | 0))) - $at(a, I));
let bL = ($at(b, Math.min((ac - 1 | 0), (I + 4 | 0))) - $at(b, I));
let bM = Math.max(1, (Math.floor(Math.sqrt(((bI * bI) + (bJ * bJ)))) * Math.floor(Math.sqrt(((bK * bK) + (bL * bL))))));
$put(aq.bend, I, $i(Math.max((-256), Math.min(256, Math.floor((((-((bI * bL) - (bJ * bK))) * 420) / bM))))));
let bN = Math.max(0, Math.min(256, Math.imul((36 - $at(aq.slope, I) | 0), 9)));
$put(aq.floor, I, ($at(aq.half, I) + $i(Math.floor(((((($at(aq.half, I) * 2.6) + 700) * bN) * aB) / 65536))) | 0));
}
}
return aq;
}
}
  Lead(bA, bO, S, bP) { let $1, $2, $3; { let aA = [];
{ let l = bA;
for (; ((l >= 0) && (($at(this.ages.water, l) * S) >= bP)); (l = $at(bO, l))) { aA.push(l);
}}
if ((aA.length < 6)) { return;
}aA.reverse();
let bQ = ($1 = this.ages, (($at($1.flow, bA) < 0) ? (-1) : ((bA + Math.imul($at(LongAges_StepY, $at($1.flow, bA)), $1.wide) | 0) + $at(LongAges_StepX, $at($1.flow, bA)) | 0)));
aA.push(bQ);
let a = [];
let b = [];
let bC = [];
for (let l of aA) { { a.push(($rem(l, this.ages.wide) * this.ages.cell));
b.push(($div(l, this.ages.wide) * this.ages.cell));
bC.push(Math.floor(($at(this.ages.water, l) * S)));
}
}
$put(bC, (bC.length - 1 | 0), $at(bC, (bC.length - 2 | 0)));
let bR = ($at(this.ages.ground, bQ) <= 0);
let bD = (-1);
let H = (-1);
if (!bR) { (bD = ($3 = this.Nearest_Double_Double_Int32($at(a, (a.length - 1 | 0)), $at(b, (b.length - 1 | 0)), ($2 = { v: null })), (H = $2.v), $3));
if ((bD < 0)) { return;
}$put(a, (a.length - 1 | 0), $at($at(this.all, bD).x, H));
$put(b, (b.length - 1 | 0), $at($at(this.all, bD).y, H));
}
{ let I = 0;
for (; (I < 4); (I = (I + 1 | 0))) { StreamBeds_Ease(a, b);
}}
StreamBeds_Evenly({ get v() { return a; }, set v($q) { (a = $q); } }, { get v() { return b; }, set v($q) { (b = $q); } }, { get v() { return bC; }, set v($q) { (bC = $q); } });
if ((a.length < 12)) { return;
}this.Swing(a, b, bC, bR);
{ let I = 0;
for (; (I < 6); (I = (I + 1 | 0))) { StreamBeds_Ease(a, b);
}}
StreamBeds_Evenly({ get v() { return a; }, set v($q) { (a = $q); } }, { get v() { return b; }, set v($q) { (b = $q); } }, { get v() { return bC; }, set v($q) { (bC = $q); } });
this.all.push(this.Laid(a, b, bC, bD, ((bD < 0) ? 0 : $at($at(this.all, bD).bed, H))));
this.Note((this.all.length - 1 | 0));
}
}
  Nearer(s, a, b, bS, bT, br) { { if ((s == null)) { return bT;
}for (let az of s) { { let aq = $at(this.all, (az >> 16));
let ak = ($at(aq.x, (az & 65535)) - a);
let al = ($at(aq.y, (az & 65535)) - b);
let E = ((ak * ak) + (al * al));
if (((E >= br.v) || ((bS >= 0) && ((az >> 16) !== bS)))) { continue;
}(br.v = E);
(bT = az);
}
}
return bT;
}
}
  Nearest_Double_Double_Int32_Int32(a, b, bS, A) { { let bT = (-1);
let bK = $i(Math.max(0, Math.min((this.buckets - 1), Math.floor((a / 8192)))));
let bL = $i(Math.max(0, Math.min((this.buckets - 1), Math.floor((b / 8192)))));
let br = 104857600;
{ let i = 0;
for (; (i < 9); (i = (i + 1 | 0))) { let af = ((bK + (i % 3 | 0) | 0) - 1 | 0);
let ag = ((bL + (i / 3 | 0) | 0) - 1 | 0);
if (((((af >= 0) && (ag >= 0)) && (af < this.buckets)) && (ag < this.buckets))) { (bT = this.Nearer($at(this.near, (Math.imul(ag, this.buckets) + af | 0)), a, b, bS, bT, { get v() { return br; }, set v($q) { (br = $q); } }));
}}
}
(A.v = ((bT < 0) ? (-1) : (bT & 65535)));
return ((bT < 0) ? (-1) : (bT >> 16));
}
}
  Nearest_Double_Double_Int32(a, b, A) { let $1, $2; { return ($2 = this.Nearest_Double_Double_Int32_Int32(a, b, (-1), ($1 = { v: null })), (A.v = $1.v), $2);
}
}
  Note(bo) { { let aq = $at(this.all, bo);
{ let I = 0;
for (; (I < aq.many); (I = (I + 1 | 0))) { let i = (Math.imul($i(Math.max(0, Math.min((this.buckets - 1), Math.floor(($at(aq.y, I) / 8192))))), this.buckets) + $i(Math.max(0, Math.min((this.buckets - 1), Math.floor(($at(aq.x, I) / 8192))))) | 0);
$put(this.near, i, ($at(this.near, i) ?? []));
$at(this.near, i).push((Math.imul(bo, 65536) + I | 0));
}
}
}
}
  Off(aq, I, a, b, F) { { let h = Math.max(0, (I - 1 | 0));
let i = Math.min((aq.many - 1 | 0), (I + 1 | 0));
let ak = ($at(aq.x, i) - $at(aq.x, h) | 0);
let al = ($at(aq.y, i) - $at(aq.y, h) | 0);
let W = Math.max(1, Math.floor(Math.sqrt(((ak * ak) + (al * al)))));
(F.v = Math.floor(((((a - $at(aq.x, I)) * ak) + ((b - $at(aq.y, I)) * al)) / W)));
return Math.floor(((((b - $at(aq.y, I)) * ak) - ((a - $at(aq.x, I)) * al)) / W));
}
}
  On(bU, a, b) { { let aG = this.ages.cell;
let aW = (((this.ages.wide - 1) * aG) - 1);
let f = Math.max(0, Math.min(aW, a));
let g = Math.max(0, Math.min(aW, b));
let af = $i(Math.floor((f / aG)));
let ag = $i(Math.floor((g / aG)));
let l = (Math.imul(ag, this.ages.wide) + af | 0);
(f = Math.floor((f - (af * aG))));
(g = Math.floor((g - (ag * aG))));
if (((f + g) <= aG)) { return Math.floor(($at(bU, l) + (((($at(bU, (l + 1 | 0)) - $at(bU, l)) * f) + (($at(bU, (l + this.ages.wide | 0)) - $at(bU, l)) * g)) / aG)));
}let ax = $at(bU, ((l + this.ages.wide | 0) + 1 | 0));
return Math.floor((ax + (((($at(bU, (l + this.ages.wide | 0)) - ax) * (aG - f)) + (($at(bU, (l + 1 | 0)) - ax) * (aG - g))) / aG)));
}
}
  $new(bV, bP) { { (this.ages = bV);
(this.buckets = ((Math.imul(bV.wide, bV.cell) / 8192 | 0) + 2 | 0));
(this.near = $made(Math.imul(this.buckets, this.buckets), () => null));
let S = (((bV.cell * bV.cell) / 65536) / 256);
let ac = Math.imul(bV.wide, bV.wide);
let bO = $made(ac, () => 0);
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { $put(bO, l, (-1));
}}
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { let R = (($at(bV.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(bV.flow, l)), bV.wide) | 0) + $at(LongAges_StepX, $at(bV.flow, l)) | 0));
if ((((R >= 0) && ($at(bV.ground, l) > 0)) && (($at(bO, R) < 0) || ($at(bV.water, l) > $at(bV.water, $at(bO, R)))))) { $put(bO, R, l);
}}
}
let bW = [];
{ let l = 0;
for (; (l < ac); (l = (l + 1 | 0))) { let R = (($at(bV.flow, l) < 0) ? (-1) : ((l + Math.imul($at(LongAges_StepY, $at(bV.flow, l)), bV.wide) | 0) + $at(LongAges_StepX, $at(bV.flow, l)) | 0));
if ((((R < 0) || ($at(bV.ground, l) <= 0)) || (($at(bV.water, l) * S) < bP))) { continue;
}if ((($at(bV.ground, R) <= 0) || ($at(bO, R) !== l))) { bW.push(l);
}}
}
$sorts(bW, ((h, i) => { { return (($at(bV.water, h) !== $at(bV.water, i)) ? (($at(bV.water, h) > $at(bV.water, i)) ? (-1) : 1) : (h - i | 0));
}
}));
for (let bA of bW) { { this.Lead(bA, bO, S, bP);
}}
}
return this; }
  Swing(a, b, bC, bR) { let $1; { let bX = a.length;
let bY = $made(bX, () => 0);
let bZ = $made(bX, () => 0);
let ca = 0;
{ let I = 1;
for (; (I < (bX - 1 | 0)); (I = (I + 1 | 0))) { let j = (200 + Math.floor((Math.floor(Math.sqrt($at(bC, I))) * 1.75)));
let bN = ($1 = this.Falls(a, b, I, 8), Math.max(0, Math.min(256, Math.imul((36 - $1 | 0), 9))));
(ca = (ca + Math.floor((33554432 / (j * 22)))));
let cb = (ca - (Math.floor((ca / 65536)) * 65536));
let aG = ((cb < 32768) ? 1 : (-1));
let cc = ((cb < 32768) ? cb : (cb - 32768));
let cd = (Math.floor((((4 * cc) * (32768 - cc)) / 4194304)) * aG);
let bQ = Math.min(256, (Math.min(I, (bR ? Math.max(0, ((bX - 9 | 0) - I | 0)) : ((bX - 1 | 0) - I | 0))) * 18));
let aW = Math.floor((((((((j * 3.2) * cd) / 256) * bN) / 256) * bQ) / 256));
let ak = ($at(a, (I + 1 | 0)) - $at(a, (I - 1 | 0)));
let al = ($at(b, (I + 1 | 0)) - $at(b, (I - 1 | 0)));
let ce = Math.max(1, Math.floor(Math.sqrt(((ak * ak) + (al * al)))));
{ let cf = 0;
for (; ((cf < 3) && ((this.On(this.ages.ground, ($at(a, I) - ((al * aW) / ce)), ($at(b, I) + ((ak * aW) / ce))) - this.On(this.ages.ground, $at(a, I), $at(b, I))) > 196608)); (cf = (cf + 1 | 0))) { (aW = Math.floor((aW / 2)));
}}
$put(bY, I, ($at(a, I) - Math.floor(((al * aW) / ce))));
$put(bZ, I, ($at(b, I) + Math.floor(((ak * aW) / ce))));
}
}
{ let I = 1;
for (; (I < (bX - 1 | 0)); (I = (I + 1 | 0))) { $put(a, I, $at(bY, I));
$put(b, I, $at(bZ, I));
}
}
}
}
  Whole() { { let x = $made(this.ages.ground.length, () => 0);
{ let l = 0;
for (; (l < x.length); (l = (l + 1 | 0))) { $put(x, l, ((($at(this.ages.holds, l) === 0) && ($at(this.ages.ground, l) > 196608)) ? $at(this.ages.ground, l) : $i(this.Bedded(($rem(l, this.ages.wide) * this.ages.cell), ($div(l, this.ages.wide) * this.ages.cell), $at(this.ages.ground, l)))));
}}
return x;
}
}
}
function Seeded_Finish(T) { { { (T = ((T ^ (T >>> 15)) >>> 0));
(T = (Math.imul(T, 739982445) >>> 0));
(T = ((T ^ (T >>> 12)) >>> 0));
(T = (Math.imul(T, 695872825) >>> 0));
(T = ((T ^ (T >>> 15)) >>> 0));
return Seeded_Fraction(T);
}
}
}
function Seeded_Fraction(T) { { return $f($f((((T & 16777215) >>> 0) | 0)) / 16777216);
}
}
function Seeded_Grain(z, af, ag) { { { let T = (((Math.imul((z >>> 0), 374761393) >>> 0) + (Math.imul((af >>> 0), 668265263) >>> 0) >>> 0) + (Math.imul((ag >>> 0), 2246822519) >>> 0) >>> 0);
(T = (Math.imul(((T ^ (T >>> 13)) >>> 0), 1274126177) >>> 0));
return $f($f(((((T ^ (T >>> 16)) >>> 0) & 16777215) >>> 0)) / 16777215);
}
}
}
function Seeded_Unit_Int32_Int32_Int32(z, af, I) { { { return Seeded_Finish((((((Math.imul((z >>> 0), 2654435761) >>> 0) ^ (Math.imul(((af + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0) ^ (Math.imul(((I + 1 | 0) >>> 0), 3266489917) >>> 0)) >>> 0));
}
}
}
function StormGround_Flood(cg, ch) { { let H = ((cg + 0.5) / ch);
let by = ((H < 0.3) ? (H / 0.3) : ((1 - H) / 0.7));
return $i(Math.floor(((294.4 * by) * (2 - by))));
}
}
function StormGround_Town(q, y, z) { { let as_ = Math.max(0, (q.many - 60 | 0));
let ce = 26;
let G = (-1.7976931348623157E+308);
{ let h = Math.max(0, (q.many - 120 | 0));
for (; ((h + ce | 0) < (q.many - 16 | 0)); (h = (h + 1 | 0))) { let ci = 0;
{ let I = h;
for (; (I < (h + ce | 0)); (I = (I + 1 | 0))) { (ci = (ci + ((Math.abs($at(q.bend, I)) * 0.5) + Math.max(0, Math.min(256, Math.imul((36 - $at(q.slope, I) | 0), 9))))));
}}
if ((ci <= G)) { continue;
}(G = ci);
(as_ = h);
}
}
return new BankKept().$new(as_, Math.min((q.many - 1 | 0), (as_ + ce | 0)), y, z);
}
}
function StreamBeds_Between(g, I, R, N) { { return Math.floor(($at(g, I) + ((($at(g, R) - $at(g, I)) * N) / 256)));
}
}
function StreamBeds_Ease(a, b) { { let bI = $at(a, 0);
let bJ = $at(b, 0);
{ let I = 1;
for (; (I < (a.length - 1 | 0)); (I = (I + 1 | 0))) { let bK = $at(a, I);
let bL = $at(b, I);
$put(a, I, Math.floor((((bI + (2 * bK)) + $at(a, (I + 1 | 0))) / 4)));
$put(b, I, Math.floor((((bJ + (2 * bL)) + $at(b, (I + 1 | 0))) / 4)));
(bI = bK);
(bJ = bL);
}
}
}
}
function StreamBeds_Evenly(a, b, bC) { let $1, $2, $3; { let h = ($1 = [], $1.push($at(a.v, 0)), $1);
let i = ($2 = [], $2.push($at(b.v, 0)), $2);
let l = ($3 = [], $3.push($at(bC.v, 0)), $3);
let B = 512;
{ let I = 1;
for (; (I < a.v.length); (I = (I + 1 | 0))) { let ak = ($at(a.v, I) - $at(a.v, (I - 1 | 0)));
let al = ($at(b.v, I) - $at(b.v, (I - 1 | 0)));
let W = Math.floor(Math.sqrt(((ak * ak) + (al * al))));
let cj = 0;
{ while (((((W - cj) >= B) && (W > 0)))) { (cj = (cj + B));
h.push(($at(a.v, (I - 1 | 0)) + Math.floor(((ak * cj) / W))));
i.push(($at(b.v, (I - 1 | 0)) + Math.floor(((al * cj) / W))));
l.push($at(bC.v, I));
(B = 512);
}
}
(B = (B - (W - cj)));
}
}
if ((B < 256)) { h.push($at(a.v, (a.v.length - 1 | 0)));
i.push($at(b.v, (b.v.length - 1 | 0)));
l.push($at(bC.v, (bC.v.length - 1 | 0)));
}
(a.v = h);
(b.v = i);
(bC.v = l);
}
}
function StreamBeds_Flat(au) { { return Math.max(0, Math.min(256, Math.imul((36 - au | 0), 9)));
}
}
function StreamBeds_Half(ck) { { return (200 + Math.floor((Math.floor(Math.sqrt(ck)) * 1.75)));
}
}
function WaterCuts_Bites(cl, cm, au, N, cn) { { return (Math.max(0, (Math.floor((((cm * au) * N) / 4096)) - cn)) * cl);
}
}
function WaterCuts_Cut(n, U, co) { { return (U + Math.floor((((n - U) * 1048576) / (1048576 + co))));
}
}
function WaterCuts_Force(cl, M, cm, cp) { { return Math.floor((((cl * M) * cm) / (64 * cp)));
}
}
function WaterCuts_Lies(cq, cr, cs) { { return Math.min(Math.floor(((cq * cs) / (256 * Math.max(cr, 1)))), Math.floor((cq * 0.5)));
}
}
function WaterCuts_Root(ct) { { return Math.floor(Math.sqrt(ct));
}
}
function WaterCuts_Stands(U, cp, cu) { { return (U + Math.floor((cp * cu)));
}
}
let AgesAsked_Steps = [24, 14, 9, 6];
let AgesAsked_Share = [48, 26, 18, 8];
let LongAges_StepX = [1, 0, (-1), 0, 1, (-1), (-1), 1];
let LongAges_StepY = [0, 1, 0, (-1), 1, 1, (-1), (-1)];
let StormGround_StepX = [1, 0, (-1), 0];
let StormGround_StepY = [0, 1, 0, (-1)];
export const AgesAsked$ = { fresh: () => new AgesAsked() };
export const LongAges$ = { make: (...a) => new LongAges().$new(...a), fresh: () => new LongAges() };
export const StreamBeds$ = { make: (...a) => new StreamBeds().$new(...a), fresh: () => new StreamBeds() };
export const StreamBed$ = { fresh: () => new StreamBed() };
export const StormGround$ = { make: (...a) => new StormGround().$new(...a), Flood: StormGround_Flood, Town: StormGround_Town, fresh: () => new StormGround() };
export const BankKept$ = { make: (...a) => new BankKept().$new(...a), fresh: () => new BankKept() };
export const LowestFirst$ = { make: (...a) => new LowestFirst().$new(...a), fresh: () => new LowestFirst() };
