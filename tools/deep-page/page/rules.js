// The game's own rules of a body under the sea, made from its C# (LandPlan/Deep) by tools/deep-page/rules.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $div = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a / b) | 0);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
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
class DeepAir {
  constructor() { this.at = new Vector3(); this.high = 0; this.sits = 0; this.wide = 0; }
  $copy() { const o = new DeepAir(); o.at = $copy(this.at); o.high = this.high; o.sits = this.sits; o.wide = this.wide; return o; }
  $set(o) { this.at = $copy(o.at); this.high = o.high; this.sits = o.sits; this.wide = o.wide; }
}
class DeepBreath {
  constructor() { this.beat = 0; this.firstTime = true; this.helped = false; this.left = 1; this.since = 0; }
  get BubbleWide() { { return $f(0.006000000052154064 + $f(0.024000000208616257 * this.left));
}
}
  get Gone() { { return (this.left <= 0);
}
}
  get Last() { let $1; { return ($1 = Mathf_Clamp01($f($f(this.left - 0.5) / $f(0.05999999865889549 - 0.5))), $f($f($1 * $1) * $f(3 - $f(2 * $1))));
}
}
  get Many() { { return $i($round($f(2 + $f(15 * this.left))));
}
}
  get Sight() { let $1, $2, $3, $4, $5, $6; { return $f($f(1 - $f((this.helped ? 0.30000001192092896 : 0.5) * ($1 = Mathf_Clamp01($f($f(this.left - 0.5) / $f(0.05999999865889549 - 0.5))), $f($f($1 * $1) * $f(3 - $f(2 * $1)))))) - $f($f(0.04500000178813934 * ($3 = ($2 = this.beat, Mathf_Clamp_Single_Single_Single($f($2 - $f($f(Math.floor($f($2 / 1))) * 1)), 0, 1)), $4 = $f($3 - 0.10000000149011612), $5 = $f($3 - 0.36000001430511475), $f($f(Math.exp($f($f((-$4) * $4) / 0.004000000189989805))) + $f(0.6000000238418579 * $f(Math.exp($f($f((-$5) * $5) / 0.004999999888241291))))))) * ($6 = Mathf_Clamp01($f($f(this.left - 0.5) / $f(0.05999999865889549 - 0.5))), $f($f($6 * $6) * $f(3 - $f(2 * $6))))));
}
}
  Step(a, b, c, d) { let $1, $2, $3; { let e = false;
if (b) { if ((this.left < 0.5)) { (this.firstTime = false);
}(this.left = ($1 = $f(this.left + $f(a / 4.5)), ((1 < $1) ? 1 : $1)));
(this.since = 0);
}
 else { (this.left = ($2 = $f(this.left - $f($f(((c > 0.10000000149011612) ? (d ? 1.399999976158142 : 1) : 0.7200000286102295) * a) / $f(105 * (this.firstTime ? 1.25 : 1)))), ((0 > $2) ? 0 : $2)));
(this.since = $f(this.since + a));
(e = (this.since > 5.199999809265137));
if (e) { (this.since = 0);
}}
(this.beat = $f(this.beat + $f(a * $f(0.8999999761581421 + $f(0.949999988079071 * ($3 = Mathf_Clamp01($f($f(this.left - 0.5) / $f(0.05999999865889549 - 0.5))), $f($f($3 * $3) * $f(3 - $f(2 * $3)))))))));
return e;
}
}
  get Thud() { let $1; { let f = ($1 = this.beat, Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1));
let g = $f(f - 0.10000000149011612);
let h = $f(f - 0.36000001430511475);
return $f($f(Math.exp($f($f((-g) * g) / 0.004000000189989805))) + $f(0.6000000238418579 * $f(Math.exp($f($f((-h) * h) / 0.004999999888241291)))));
}
}
}
class DeepRescue {
  constructor() { this.bell = false; this.eye = new Vector3(); this.from = new Vector3(); this.gone = 0; this.path = []; this.time = 0; this.way = new Vector3(); this.whole = 0; }
  At(i) { { let j = ((0 > i) ? 0 : i);
{ let k = 0;
for (; ((k + 1 | 0) < this.path.length); (k = (k + 1 | 0))) { let l = Vector3_Distance($at(this.path, k), $at(this.path, (k + 1 | 0)));
if ((j <= l)) { return Vector3_op_Addition($at(this.path, k), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.path, (k + 1 | 0)), $at(this.path, k)), $f(j / ((l > 9.999999974752427E-07) ? l : 9.999999974752427E-07))));
}(j = $f(j - l));
}
}
return $at(this.path, (this.path.length - 1 | 0));
}
}
  $new(m, n, o) { let $1, $2; { (this.eye = n);
let p = $f(o * 0.01745329238474369);
let q = $f(Math.sin(p));
let r = $f(Math.cos(p));
(this.from = new Vector3().$new_Single_Single_Single($f($f(n.x - $f(q * 2.200000047683716)) + $f(r * 3.4000000953674316)), $f(n.y + 0.699999988079071), $f($f(n.z - $f(r * 2.200000047683716)) - $f(q * 3.4000000953674316))));
(this.way = new Vector3().$new_Single_Single_Single(q, 0, r));
this.path.push(n);
for (let s of ($2 = m.ToAir(n, ($1 = { v: null })), (this.bell = $1.v), $2)) { { this.path.push(s);
}}
{ let k = 1;
for (; (k < this.path.length); (k = (k + 1 | 0))) { (this.whole = $f(this.whole + Vector3_Distance($at(this.path, k), $at(this.path, (k - 1 | 0)))));
}}
}
return this; }
  get Done() { { return (this.gone >= $f(this.whole - 0.05000000074505806));
}
}
  get Holds() { { return (this.time > 1.7999999523162842);
}
}
  get Near() { let $1; { let q = ($1 = $f(this.time / 1.7999999523162842), ((1 < $1) ? 1 : $1));
return $f($f(q * q) * $f(3 - $f(2 * q)));
}
}
  Step(a) { let $1, $2, $3, $4; { (this.time = $f(this.time + a));
let t = $f(this.time - 1.7999999523162842);
if ((t > 0)) { (this.gone = ($1 = this.whole, $4 = $f(this.gone + $f($f($f(a * ($2 = $f(t / 1.2000000476837158), ((1 < $2) ? 1 : $2))) * $f(0.3499999940395355 + $f(0.6499999761581421 * ($3 = $f($f(this.whole - this.gone) / 4), ((1 < $3) ? 1 : $3))))) * 4.599999904632568)), (($1 < $4) ? $1 : $4)));
}let u = this.At(this.gone);
let v = Vector3_op_Subtraction(this.At($f(this.gone + 1.7999999523162842)), u);
let w = ((Vector3_Distance(Vector3_get_zero(), v) > 0.4000000059604645) ? v.normalized : this.way);
(this.way = Vector3_op_Addition(this.way, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(w, this.way), $f(1 - $f(Math.exp($f((-a) * 3)))))).normalized);
(this.eye = u);
}
}
}
class DeepRuns {
  constructor() { this.along = 0; this.flow = new Vector3(); this.line = 0; this.off = 0; }
  $copy() { const o = new DeepRuns(); o.along = this.along; o.flow = $copy(this.flow); o.line = this.line; o.off = this.off; return o; }
  $set(o) { this.along = o.along; this.flow = $copy(o.flow); this.line = o.line; this.off = o.off; }
}
class DeepSolid {
  constructor() { this.airCell = 0; this.airLo = new Vector3(); this.ax = 0; this.ay = 0; this.az = 0; this.bells = null; this.cell = 0; this.edge = null; this.far = null; this.fine = 0; this.hanging = false; this.hangs = new Vector3(); this.homes = null; this.lines = null; this.lo = new Vector3(); this.nx = 0; this.ny = 0; this.nz = 0; this.pace = 0; this.rock = null; this.wide = 0; }
  AirAt(s, b) { { { let k = 0;
for (; (k < this.bells.length); (k = (k + 1 | 0))) { (b.v = $at(this.bells, k));
if ((((s.y > $f(b.v.at.y - 0.019999999552965164)) && (s.y < $f(b.v.at.y + b.v.high))) && (DeepSolid_Level(s, b.v.at) < $f(b.v.wide + ((b.v.sits === 0.6200000047683716) ? 0.30000001192092896 : 0))))) { return true;
}}
}
(b.v = new DeepAir());
return false;
}
}
  Box(x, y, z) { { return Vector3_op_Addition(this.airLo, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f($f(x) + 0.5), $f($f(y) + 0.5), $f($f(z) + 0.5)), this.airCell));
}
}
  BoxOf(A, B) { { return $i($round($f($f($f(A - B) / this.airCell) - 0.5)));
}
}
  Clear(p, f, C) { { let j = Vector3_Distance(p, f);
{ let q = 0;
for (; (q <= j); (q = $f(q + 0.20000000298023224))) { if ((this.Off(Vector3_op_Addition(p, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(f, p), $f(q / ((j > 9.999999974752427E-07) ? j : 9.999999974752427E-07))))) < C)) { return false;
}}}
return true;
}
}
  FarFromAir(x, y, z) { { return (((((((x < 0) || (y < 0)) || (z < 0)) || (x >= this.ax)) || (y >= this.ay)) || (z >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul(z, this.ay) + y | 0), this.ax) + x | 0)));
}
}
  First(s) { { let D = this.Near(s, 3, 0.25);
if (!D.there) { (D = this.Near(s, 3, 0.11999999731779099));
}if (!D.there) { (D = this.Near(s, 5, 0.25));
}if (!D.there) { (D = this.Near(s, 3, 0.019999999552965164));
}if (!D.there) { (D = this.Near(s, 5, 0.019999999552965164));
}return (D.there ? D : this.Near(s, 5, (-9)));
}
}
  IntoTheBell(E, s) { { let F = ((E.length > 0) ? $at(E, (E.length - 1 | 0)) : s);
let G = $at(this.bells, 0);
{ let k = 1;
for (; (k < this.bells.length); (k = (k + 1 | 0))) { if ((Vector3_Distance($at(this.bells, k).at, F) < Vector3_Distance(G.at, F))) { (G = $at(this.bells, k));
}}}
let H = new Vector3().$new_Single_Single_Single(G.at.x, $f(G.at.y - 1.5), G.at.z);
let I = new Vector3().$new_Single_Single_Single(G.at.x, $f(G.at.y + G.sits), G.at.z);
{ while ((((((((E.length > 1) && (DeepSolid_Level($at(E, (E.length - 1 | 0)), G.at) < $f(G.wide + 0.4000000059604645))) && ($at(E, (E.length - 1 | 0)).y > $f(G.at.y - 1.2000000476837158))) && ($at(E, (E.length - 1 | 0)).y < $f(G.at.y + 4))) && (DeepSolid_Level($at(E, (E.length - 2 | 0)), G.at) < 6)) && this.Clear($at(E, (E.length - 2 | 0)), H, 0.20000000298023224)))) { $removeAt(E, (E.length - 1 | 0));
}}
if ((Vector3_Distance(G.at, F) >= 6)) { E.push(new Vector3().$new_Single_Single_Single(F.x, (-0.3499999940395355), F.z));
return false;
}
E.push(H);
E.push(I);
return true;
}
}
  Leads(J) { { let x = $i($round($f($f($f(J.x - this.airLo.x) / this.airCell) - 0.5)));
let y = $i($round($f($f($f(J.y - this.airLo.y) / this.airCell) - 0.5)));
let z = $i($round($f($f($f(J.z - this.airLo.z) / this.airCell) - 0.5)));
return (((((((((x < 0) || (y < 0)) || (z < 0)) || (x >= this.ax)) || (y >= this.ay)) || (z >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul(z, this.ay) + y | 0), this.ax) + x | 0))) < 255) && this.Clear(J, this.Box(x, y, z), 0.15000000596046448));
}
}
  Near(s, K, C) { let $1; { let L = new DeepSolid_At();
let M = 255;
let N = ((K - 1 | 0) / 2 | 0);
{ let r = 0;
for (; (r < Math.imul(Math.imul(K, K), K)); (r = (r + 1 | 0))) { let x = (($i($round($f($f($f(s.x - this.airLo.x) / this.airCell) - 0.5))) + $rem(r, K) | 0) - N | 0);
let y = (($i($round($f($f($f(s.y - this.airLo.y) / this.airCell) - 0.5))) + $rem($div(r, K), K) | 0) - N | 0);
let z = (($i($round($f($f($f(s.z - this.airLo.z) / this.airCell) - 0.5))) + $div($div(r, K), K) | 0) - N | 0);
let O = (((((((x < 0) || (y < 0)) || (z < 0)) || (x >= this.ax)) || (y >= this.ay)) || (z >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul(z, this.ay) + y | 0), this.ax) + x | 0)));
if ((O >= 255)) { continue;
}let P = $f($f(O) + $f(1.2000000476837158 * Vector3_Distance(this.Box(x, y, z), s)));
if (((P >= M) || !this.Clear(s, this.Box(x, y, z), C))) { continue;
}(M = P);
(L = ($1 = new DeepSolid_At(), ($1.x = x), ($1.y = y), ($1.z = z), ($1.there = true), $1));
}
}
return L;
}
}
  Nearer(D, C) { let $1, $2, $3, $4; { let u = new DeepSolid_At();
let M = ($1 = D.x, $2 = D.y, $3 = D.z, ((((((($1 < 0) || ($2 < 0)) || ($3 < 0)) || ($1 >= this.ax)) || ($2 >= this.ay)) || ($3 >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul($3, this.ay) + $2 | 0), this.ax) + $1 | 0))));
{ let r = 0;
for (; (r < 27); (r = (r + 1 | 0))) { let x = ((D.x + (r % 3 | 0) | 0) - 1 | 0);
let y = ((D.y + ((r / 3 | 0) % 3 | 0) | 0) - 1 | 0);
let z = ((D.z + (r / 9 | 0) | 0) - 1 | 0);
let O = (((((((x < 0) || (y < 0)) || (z < 0)) || (x >= this.ax)) || (y >= this.ay)) || (z >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul(z, this.ay) + y | 0), this.ax) + x | 0)));
if (((O >= M) || !this.Clear(this.Box(D.x, D.y, D.z), this.Box(x, y, z), C))) { continue;
}(M = O);
(u = ($4 = new DeepSolid_At(), ($4.x = x), ($4.y = y), ($4.z = z), ($4.there = true), $4));
}
}
return u;
}
}
  Off(s) { let $1, $2; { let x = $f($f(s.x - this.lo.x) / this.cell);
let y = $f($f(s.y - this.lo.y) / this.cell);
let z = $f($f(s.z - this.lo.z) / this.cell);
let l = 3;
if ((y < $f((this.ny - 1 | 0)))) { (l = $f(DeepSolid_Between(this.rock, this.nx, this.ny, Mathf_Clamp_Single_Single_Single(x, 0, $f($f(this.nx) - 1.0099999904632568)), Mathf_Clamp_Single_Single_Single(y, 0, $f($f(this.ny) - 1.0099999904632568)), Mathf_Clamp_Single_Single_Single(z, 0, $f($f(this.nz) - 1.0099999904632568))) / 40));
}{ let k = 0;
for (; (k < this.homes.length); (k = (k + 1 | 0))) { (l = ($1 = this.OffHouse($at(this.homes, k), s), ((l < $1) ? l : $1)));
}}
return (this.hanging ? ($2 = this.OffTheBell(s), ((l < $2) ? l : $2)) : l);
}
}
  OffHouse(Q, s) { { let x = $f(s.x - Q.at.x);
let y = $f(s.y - Q.at.y);
let z = $f(s.z - Q.at.z);
if ((((Math.abs(x) > Q.round) || (Math.abs(z) > Q.round)) || (Math.abs(y) > Q.round))) { return 3;
}let p = $f($f($f($f(x * Q.cos) - $f(z * Q.sin)) - Q.lo.x) / this.fine);
let f = $f($f(y - Q.lo.y) / this.fine);
let r = $f($f($f($f(x * Q.sin) + $f(z * Q.cos)) - Q.lo.z) / this.fine);
if (((((((p < 0) || (f < 0)) || (r < 0)) || (p >= $f((Q.nx - 1 | 0)))) || (f >= $f((Q.ny - 1 | 0)))) || (r >= $f((Q.nz - 1 | 0))))) { return 3;
}return $f(DeepSolid_Between(Q.d, Q.nx, Q.ny, p, f, r) / 100);
}
}
  OffTheBell(s) { let $1, $2, $3, $4; { let x = $f(s.x - this.hangs.x);
let y = $f(s.y - this.hangs.y);
let z = $f(s.z - this.hangs.z);
let R = $f(Math.sqrt($f($f(x * x) + $f(z * z))));
if ((((R > 6) || (y < (-5))) || (y > 8))) { return 3;
}if ((y < 0)) { return $f($f(Math.sqrt($f($f(y * y) + $f($f(R - 1.3600000143051147) * $f(R - 1.3600000143051147))))) - 0.05999999865889549);
}return ($3 = $f(Math.abs(($1 = $f($f($f(R - 1.3600000143051147) + $f(0.17000000178813934 * ((y < 2) ? y : 2))) * 0.9800000190734863), $2 = $f(y - 2.450000047683716), (($1 > $2) ? $1 : $2))) - 0.05999999865889549), $4 = (-y), (($3 > $4) ? $3 : $4));
}
}
  Out(s) { { let S = new Vector3().$new_Single_Single_Single($f(this.Off(new Vector3().$new_Single_Single_Single($f(s.x + 0.11999999731779099), s.y, s.z)) - this.Off(new Vector3().$new_Single_Single_Single($f(s.x - 0.11999999731779099), s.y, s.z))), $f(this.Off(new Vector3().$new_Single_Single_Single(s.x, $f(s.y + 0.11999999731779099), s.z)) - this.Off(new Vector3().$new_Single_Single_Single(s.x, $f(s.y - 0.11999999731779099), s.z))), $f(this.Off(new Vector3().$new_Single_Single_Single(s.x, s.y, $f(s.z + 0.11999999731779099))) - this.Off(new Vector3().$new_Single_Single_Single(s.x, s.y, $f(s.z - 0.11999999731779099)))));
let j = $f(Math.sqrt($f($f($f(S.x * S.x) + $f(S.y * S.y)) + $f(S.z * S.z))));
return ((j > 0) ? Vector3_op_Division(S, j) : S);
}
}
  Runs(s) { let $1, $2, $3; { let T = ($1 = new DeepRuns(), ($1.off = 1000000000), ($1.line = (-1)), $1);
let U = Vector3_get_zero();
{ let V = 0;
for (; (V < this.lines.length); (V = (V + 1 | 0))) { { let k = 0;
for (; ((k + 1 | 0) < $at(this.lines, V).length); (k = (k + 1 | 0))) { let l = Vector3_Distance(s, $at($at(this.lines, V), k));
if ((l >= T.off)) { continue;
}let W = Vector3_op_Subtraction($at($at(this.lines, V), (k + 1 | 0)), $at($at(this.lines, V), k));
(U = Vector3_op_Addition(Vector3_op_Division(W, ($2 = Vector3_Distance(Vector3_get_zero(), W), (($2 > 9.999999974752427E-07) ? $2 : 9.999999974752427E-07))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at($at(this.lines, V), k), s), 0.11999999731779099)));
(T = ($3 = new DeepRuns(), ($3.off = l), ($3.line = V), ($3.along = k), $3));
}
}
}}
(T.flow = Vector3_op_Multiply_Vector3_Single(U, $f(this.pace * Mathf_Clamp01($f(1 - $f($f(T.off - $f(this.wide * 0.5)) / this.wide))))));
return T;
}
}
  Spread(s, X, B, u) { { let x = (((X / 128 | 0) / 128 | 0) - 64 | 0);
let y = (((X / 128 | 0) % 128 | 0) - 64 | 0);
let z = ((X % 128 | 0) - 64 | 0);
{ let r = 0;
for (; (r < 6); (r = (r + 1 | 0))) { let Y = (((r & 1) === 1) ? 1 : (-1));
let k = (x + (((r >> 1) === 0) ? Y : 0) | 0);
let Z = (y + (((r >> 1) === 1) ? Y : 0) | 0);
let aa = (z + (((r >> 1) === 2) ? Y : 0) | 0);
let ab = ((Math.imul(((Math.imul((k + 64 | 0), 128) + Z | 0) + 64 | 0), 128) + aa | 0) + 64 | 0);
if ((((((Math.abs(k) > 50) || (Math.abs(Z) > 50)) || (Math.abs(aa) > 50)) || B.has(ab)) || (this.Off(DeepSolid_Placed(s, ab)) < 0.20000000298023224))) { continue;
}B.set(ab, X);
u.push(ab);
}
}
}
}
  Straightened(ac) { { let ad = [];
{ let k = 0;
for (; (k < (ac.length - 1 | 0)); ) { let aa = (ac.length - 1 | 0);
{ while ((((aa > (k + 1 | 0)) && !this.Clear($at(ac, k), $at(ac, aa), 0.15000000596046448)))) { (aa = (aa - 1 | 0));
}}
ad.push($at(ac, aa));
(k = aa);
}
}
return ((ad.length > 0) ? ad : ac);
}
}
  ToAir(s, G) { let $1, $2, $3; { let E = [];
if (!this.Near(s, 3, 0.25).there) { (E = this.WayOut(s));
}let D = this.First(((E.length > 0) ? $at(E, (E.length - 1 | 0)) : s));
{ let aa = 0;
for (; (D.there && (aa < 200)); (aa = (aa + 1 | 0))) { E.push(this.Box(D.x, D.y, D.z));
if ((($1 = D.x, $2 = D.y, $3 = D.z, ((((((($1 < 0) || ($2 < 0)) || ($3 < 0)) || ($1 >= this.ax)) || ($2 >= this.ay)) || ($3 >= this.az)) ? 255 : $at(this.far, (Math.imul((Math.imul($3, this.ay) + $2 | 0), this.ax) + $1 | 0)))) <= 5)) { break;
}let u = this.Nearer(D, 0.2800000011920929);
if (!u.there) { (u = this.Nearer(D, 0.10000000149011612));
}if (!u.there) { (u = this.Nearer(D, 0.019999999552965164));
}(D = u);
}
}
(G.v = this.IntoTheBell(E, s));
return E;
}
}
  TurnsBack(s) { let $1, $2, $3, $4, $5; { let ae = $at(this.edge, Mathf_Clamp_Int32_Int32_Int32($i($round($f(s.x - this.lo.x))), 0, (this.edge.length - 1 | 0)));
return new Vector3().$new_Single_Single_Single($f(($1 = Mathf_Clamp01($f($f((-104) - s.x) / 9)), $f($f(3.4000000953674316 * $1) * $f(Math.sqrt($1)))) - ($2 = Mathf_Clamp01($f($f(s.x - 108) / 9)), $f($f(3.4000000953674316 * $2) * $f(Math.sqrt($2))))), ($3 = Mathf_Clamp01($f($f((-57) - s.y) / 9)), $f($f(3.4000000953674316 * $3) * $f(Math.sqrt($3)))), $f(($4 = Mathf_Clamp01($f($f((-70) - s.z) / 9)), $f($f(3.4000000953674316 * $4) * $f(Math.sqrt($4)))) - ($5 = Mathf_Clamp01($f($f($f(s.z - ((ae > 30) ? ae : 30)) - 24) / 9)), $f($f(3.4000000953674316 * $5) * $f(Math.sqrt($5))))));
}
}
  WayOut(s) { let $1, $2; { let B = new $Table();
let af = ($1 = [], $1.push(((Math.imul(((Math.imul((0 + 64 | 0), 128) + 0 | 0) + 64 | 0), 128) + 0 | 0) + 64 | 0)), $1);
B.set($at(af, 0), (-1));
let ag = (-1);
{ while ((((af.length > 0) && (ag < 0)))) { let u = [];
{ let k = 0;
for (; ((k < af.length) && (ag < 0)); (k = (k + 1 | 0))) { if (this.Leads(DeepSolid_Placed(s, $at(af, k)))) { (ag = $at(af, k));
} else { this.Spread(s, $at(af, k), B, u);
}}
}
(af = u);
}
}
let ac = [];
{ let X = ag;
for (; (X >= 0); (X = B.get(X))) { ac.splice(0, 0, DeepSolid_Placed(s, X));
}}
return ((ac.length === 0) ? ($2 = [], $2.push(s), $2) : this.Straightened(ac));
}
}
}
class DeepSolid_At {
  constructor() { this.there = false; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new DeepSolid_At(); o.there = this.there; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.there = o.there; this.x = o.x; this.y = o.y; this.z = o.z; }
}
class DeepSolid_House {
  constructor() { this.at = new Vector3(); this.cos = 0; this.d = null; this.high = new Vector3(); this.lo = new Vector3(); this.low = new Vector3(); this.nx = 0; this.ny = 0; this.nz = 0; this.round = 0; this.sin = 0; this.yaw = 0; }
  Settled() { let $1, $2, $3, $4, $5, $6; { (this.cos = $f(Math.cos($f(this.yaw * 0.01745329238474369))));
(this.sin = $f(Math.sin($f(this.yaw * 0.01745329238474369))));
let x = ($1 = Math.abs(this.low.x), $2 = Math.abs(this.high.x), (($1 > $2) ? $1 : $2));
let y = ($3 = Math.abs(this.low.y), $4 = Math.abs(this.high.y), (($3 > $4) ? $3 : $4));
let z = ($5 = Math.abs(this.low.z), $6 = Math.abs(this.high.z), (($5 > $6) ? $5 : $6));
(this.round = $f(Math.sqrt($f($f($f(x * x) + $f(y * y)) + $f(z * z)))));
}
}
}
class DeepSwim {
  constructor() { this.air = new DeepAir(); this.at = new Vector3(); this.dry = false; this.going = new Vector3(); this.run = new DeepRuns(); this.solid = null; }
  $new(m, J) { { (this.solid = m);
(this.at = J.$copy());
}
return this; }
  HeldOff() { { { let aa = 0;
for (; (aa < 3); (aa = (aa + 1 | 0))) { let l = this.solid.Off(this.at.$copy());
if ((l >= 0.30000001192092896)) { return;
}let V = this.solid.Out(this.at.$copy());
(this.at = Vector3_op_Addition(this.at, Vector3_op_Multiply_Vector3_Single(V, $f(0.30000001192092896 - l))));
let ah = $f($f($f(this.going.x * V.x) + $f(this.going.y * V.y)) + $f(this.going.z * V.z));
if ((ah < 0)) { (this.going = Vector3_op_Subtraction(this.going, Vector3_op_Multiply_Vector3_Single(V, ah)));
}}
}
}
}
  Step(a, ai) { let $1, $2, $3, $4, $5; { (this.run = this.solid.Runs(this.at.$copy()));
(this.going = Vector3_op_Addition(this.going, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(Vector3_op_Addition(Vector3_op_Addition(DeepSwim_Wished(ai), this.run.flow), this.solid.TurnsBack(this.at.$copy())), this.going.$copy()), $f(1 - $f(Math.exp($f((-a) * 2.5999999046325684)))))));
let aj = ($2 = ($1 = $f($f(Vector3_Distance(Vector3_get_zero(), this.going.$copy()) * a) / 0.11999999731779099), $i(Math.ceil($1))), ((1 > $2) ? 1 : $2));
{ let q = 0;
for (; (q < aj); (q = (q + 1 | 0))) { (this.at = Vector3_op_Addition(this.at, Vector3_op_Multiply_Vector3_Single(this.going.$copy(), $f(a / $f(aj)))));
this.HeldOff();
}
}
(this.dry = ($4 = this.solid.AirAt(this.at.$copy(), ($3 = { v: null })), (this.air = $3.v), $4));
let ak = (this.dry ? $f(this.air.at.y + this.air.sits) : (-0.3499999940395355));
if ((this.at.y <= ak)) { return;
}(this.at.y = $f(this.at.y + $f($f(ak - this.at.y) * ($5 = $f(a * 5), ((1 < $5) ? 1 : $5)))));
if ((this.going.y > 0)) { (this.going.y = $f(this.going.y * 0.6000000238418579));
}}
}
}
class DeepWish {
  constructor() { this.ahead = 0; this.hurry = false; this.pitch = 0; this.side = 0; this.up = 0; this.yaw = 0; }
  $copy() { const o = new DeepWish(); o.ahead = this.ahead; o.hurry = this.hurry; o.pitch = this.pitch; o.side = this.side; o.up = this.up; o.yaw = this.yaw; return o; }
  $set(o) { this.ahead = o.ahead; this.hurry = o.hurry; this.pitch = o.pitch; this.side = o.side; this.up = o.up; this.yaw = o.yaw; }
}
class Vector3 {
  constructor() { this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(x, y, z) { { (this.x = x);
(this.y = y);
(this.z = z);
}
return this; }
  get normalized() { { return Vector3_Normalize_Vector3(this);
}
}
}
function DeepBreath_Soft(p, f, A) { { let t = Mathf_Clamp01($f($f(A - p) / $f(f - p)));
return $f($f(t * t) * $f(3 - $f(2 * t)));
}
}
function DeepSolid_Between(l, al, am, x, y, z) { { let k = $i(Math.floor(x));
let Z = $i(Math.floor(y));
let aa = $i(Math.floor(z));
let an = Math.imul(al, am);
let J = ((Math.imul(aa, an) + Math.imul(Z, al) | 0) + k | 0);
let ao = $f(x - $f(k));
let A = $f(y - $f(Z));
let ap = $f(z - $f(aa));
let p = $f($f($f($f($at(l, J) * $f(1 - ao)) + $f($at(l, (J + 1 | 0)) * ao)) * $f(1 - A)) + $f($f($f($at(l, (J + al | 0)) * $f(1 - ao)) + $f($at(l, ((J + al | 0) + 1 | 0)) * ao)) * A));
(J = (J + an | 0));
let f = $f($f($f($f($at(l, J) * $f(1 - ao)) + $f($at(l, (J + 1 | 0)) * ao)) * $f(1 - A)) + $f($f($f($at(l, (J + al | 0)) * $f(1 - ao)) + $f($at(l, ((J + al | 0) + 1 | 0)) * ao)) * A));
return $f($f(p * $f(1 - ap)) + $f(f * ap));
}
}
function DeepSolid_Level(p, f) { { return $f(Math.sqrt($f($f($f(p.x - f.x) * $f(p.x - f.x)) + $f($f(p.z - f.z) * $f(p.z - f.z)))));
}
}
function DeepSolid_NameOf(x, y, z) { { return ((Math.imul(((Math.imul((x + 64 | 0), 128) + y | 0) + 64 | 0), 128) + z | 0) + 64 | 0);
}
}
function DeepSolid_Placed(s, ab) { { return Vector3_op_Addition(s, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f((((ab / 128 | 0) / 128 | 0) - 64 | 0)), $f((((ab / 128 | 0) % 128 | 0) - 64 | 0)), $f(((ab % 128 | 0) - 64 | 0))), 0.3199999928474426));
}
}
function DeepSolid_Pushes(aq) { { let t = Mathf_Clamp01($f(aq / 9));
return $f($f(3.4000000953674316 * t) * $f(Math.sqrt(t)));
}
}
function DeepSwim_Wished(ap) { let $1; { let o = $f(ap.yaw * 0.01745329238474369);
let ar = $f(ap.pitch * 0.01745329238474369);
let as_ = $f(Math.cos(ar));
let at = (ap.hurry ? 2.799999952316284 : 1.2000000476837158);
let U = new Vector3().$new_Single_Single_Single($f($f($f($f(Math.sin(o)) * as_) * ap.ahead) + $f($f(Math.cos(o)) * ap.side)), $f($f($f(Math.sin(ar)) * ap.ahead) + ap.up), $f($f($f($f(Math.cos(o)) * as_) * ap.ahead) - $f($f(Math.sin(o)) * ap.side)));
return Vector3_op_Multiply_Vector3_Single(U, $f(at / ($1 = $f(Math.sqrt($f($f($f(U.x * U.x) + $f(U.y * U.y)) + $f(U.z * U.z)))), ((1 > $1) ? 1 : $1))));
}
}
function Mathf_Abs_Single(au) { { return Math.abs(au);
}
}
function Mathf_Abs_Int32(av) { { return Math.abs(av);
}
}
function Mathf_CeilToInt(au) { { return $i(Math.ceil(au));
}
}
function Mathf_Clamp_Single_Single_Single(av, aw, ax) { { if ((av < aw)) { (av = aw);
} else { if ((av > ax)) { (av = ax);
}}return av;
}
}
function Mathf_Clamp_Int32_Int32_Int32(av, aw, ax) { { if ((av < aw)) { (av = aw);
} else { if ((av > ax)) { (av = ax);
}}return av;
}
}
function Mathf_Clamp01(av) { { if ((av < 0)) { return 0;
}if ((av > 1)) { return 1;
}return av;
}
}
function Mathf_Cos(au) { { return $f(Math.cos(au));
}
}
function Mathf_Exp(ay) { { return $f(Math.exp(ay));
}
}
function Mathf_Floor(au) { { return $f(Math.floor(au));
}
}
function Mathf_FloorToInt(au) { { return $i(Math.floor(au));
}
}
function Mathf_Max_Single_Single(p, f) { { return ((p > f) ? p : f);
}
}
function Mathf_Max_Int32_Int32(p, f) { { return ((p > f) ? p : f);
}
}
function Mathf_Min_Single_Single(p, f) { { return ((p < f) ? p : f);
}
}
function Mathf_Repeat(t, az) { { return Mathf_Clamp_Single_Single_Single($f(t - $f($f(Math.floor($f(t / az))) * az)), 0, az);
}
}
function Mathf_RoundToInt(au) { { return $i($round(au));
}
}
function Mathf_Sin(au) { { return $f(Math.sin(au));
}
}
function Mathf_Sqrt(au) { { return $f(Math.sqrt(au));
}
}
function Vector3_Distance(p, f) { { let aA = $f(p.x - f.x);
let aB = $f(p.y - f.y);
let aC = $f(p.z - f.z);
return $f(Math.sqrt($f($f($f(aA * aA) + $f(aB * aB)) + $f(aC * aC))));
}
}
function Vector3_Magnitude(aD) { { return $f(Math.sqrt($f($f($f(aD.x * aD.x) + $f(aD.y * aD.y)) + $f(aD.z * aD.z))));
}
}
function Vector3_Normalize_Vector3(av) { { let aE = Vector3_Magnitude(av);
return ((aE > 9.999999747378752E-06) ? Vector3_op_Division(av, aE) : Vector3_get_zero());
}
}
function Vector3_op_Multiply_Vector3_Single(p, l) { { return new Vector3().$new_Single_Single_Single($f(p.x * l), $f(p.y * l), $f(p.z * l));
}
}
function Vector3_op_Addition(p, f) { { return new Vector3().$new_Single_Single_Single($f(p.x + f.x), $f(p.y + f.y), $f(p.z + f.z));
}
}
function Vector3_op_Subtraction(p, f) { { return new Vector3().$new_Single_Single_Single($f(p.x - f.x), $f(p.y - f.y), $f(p.z - f.z));
}
}
function Vector3_op_Division(p, l) { { return new Vector3().$new_Single_Single_Single($f(p.x / l), $f(p.y / l), $f(p.z / l));
}
}
function Vector3_get_zero() { { return new Vector3().$new_Single_Single_Single(0, 0, 0);
}
}
export const DeepBreath$ = { Lasts: 105, Fills: 4.5, First: 1.25, Puffs: 5.199999809265137, AfterTheHand: 0.07999999821186066, Hurries: 1.399999976158142, Rests: 0.7200000286102295, SignsFrom: 0.5, SignsWhole: 0.05999999865889549, fresh: () => new DeepBreath() };
export const DeepSolid$ = { fresh: () => new DeepSolid() };
export const DeepSolid_House$ = { fresh: () => new DeepSolid_House() };
export const DeepSwim$ = { Wide: 0.30000001192092896, Stroke: 1.2000000476837158, make: (...a) => new DeepSwim().$new(...a), Wished: DeepSwim_Wished, fresh: () => new DeepSwim() };
export const DeepRescue$ = { Comes: 1.7999999523162842, Tows: 4.599999904632568, make: (...a) => new DeepRescue().$new(...a), fresh: () => new DeepRescue() };
export const DeepAir$ = { fresh: () => new DeepAir() };
export const DeepWish$ = { fresh: () => new DeepWish() };
export const DeepRuns$ = { fresh: () => new DeepRuns() };
export const DeepSolid_At$ = { fresh: () => new DeepSolid_At() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), Distance: Vector3_Distance, get zero() { return Vector3_get_zero(); }, Normalize_Vector3: Vector3_Normalize_Vector3, Magnitude: Vector3_Magnitude, fresh: () => new Vector3() };
