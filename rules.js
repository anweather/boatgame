// The diving bell's rules, made from the game's C# by tools/bell-page/make.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
class AirBarrel {
  constructor() { this.air = 1.600000023841858; this.by = (-1); this.depth = (-1.899999976158142); this.lets = 0; this.lost = 0; this.pulledAway = 0; this.state = 0; this.tipped = 0; }
  At(a, b) { let $1, $2, $3, $4; { let c = $f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($1 = $f($f(b - 330) / 150), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))))));
let d = Mathf_Clamp01($f(this.depth / 4));
let e = $f(this.depth + a.y);
let f = ((a.y > (-1)) ? 1 : ($4 = Mathf_Clamp01($f(e / 1.100000023841858)), $f(1 + $f($f(0.11999999731779099 - 1) * Mathf_Clamp01($4)))));
return new Vector3().$new_Single_Single_Single($f($f(a.x + $f(0.8999999761581421 * f)) + $f($f($f(d * 0.75) * c) * $f(Math.sin($f(b * 0.8999999761581421))))), (-this.depth), $f($f(a.z + $f(1 * f)) + $f($f($f(d * 0.75) * c) * $f(0.5 + $f(0.5 * $f(Math.sin($f(b * 1.1699999570846558))))))));
}
}
  CanCatch(g, a, b) { let $1; { return ((this.state === 0) && (($1 = Vector3_op_Subtraction(g, this.At(a, b)), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) <= 1.5));
}
}
  Catch(h) { { (this.state = 1);
(this.by = h);
(this.pulledAway = 0);
}
}
  LetGo() { { (this.state = 0);
(this.by = (-1));
(this.tipped = 0);
}
}
  Rush(i, e, a) { let $1, $2; { let j = ($1 = this.air, $2 = $f(1.777777910232544 * i), (($1 < $2) ? $1 : $2));
(this.air = $f(this.air - j));
if (e) { a.Let(j);
(this.lets = $f(j / i));
}
 else { (this.lost = $f(j / i));
}}
}
  Step(i, k, l, m, a) { let $1, $2, $3, $4, $5; { (this.lets = 0);
(this.lost = 0);
let n = ((k > 0) ? $f((-1.0499999523162842) * k) : $f((-1.7000000476837158) * k));
if ((this.state === 1)) { (this.pulledAway = ($1 = $f(this.pulledAway + $f(((n < 0) ? (-n) : (-0.5)) * i)), ((0 > $1) ? 0 : $1)));
if ((this.pulledAway > 0.8999999761581421)) { this.LetGo();
} else { (this.tipped = ($2 = this.tipped, $3 = (l ? 1 : 0), $4 = $f(i / 1.100000023841858), ((Math.abs($f($3 - $2)) <= $4) ? $3 : $f($2 + $f((($f($3 - $2) >= 0) ? 1 : (-1)) * $4)))));
if (((this.tipped >= 0.6000000238418579) && (this.air > 0))) { this.Rush(i, (Math.abs($f(this.depth - m)) < 1.600000023841858), a);
}return;
}
}
(this.depth = Mathf_Clamp_Single_Single_Single($f(this.depth + $f(n * i)), (-1.899999976158142), 38));
if ((this.depth < (-0.800000011920929))) { (this.air = ($5 = $f(this.air + $f(0.6399999856948853 * i)), ((1.600000023841858 < $5) ? 1.600000023841858 : $5)));
}}
}
}
class BellAir {
  constructor() { this.foul = 0; this.held = 2; this.spilt = 0; }
  get Flame() { { return Mathf_Clamp01($f(1 - $f(((this.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f(this.foul / this.held))) / 0.6200000047683716)));
}
}
  get Foul() { { return ((this.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f(this.foul / this.held)));
}
}
  Fresh() { { (this.held = 2);
(this.foul = 0);
(this.spilt = 0);
}
}
  Full(o) { { return $f(2 * Mathf_Clamp01($f(1 - $f(1.899999976158142 * Math.abs(o)))));
}
}
  Let(p) { { (this.held = $f(this.held + p));
}
}
  Room(m) { let $1; { return ($1 = $f(this.held / $f(1 + $f(((0 > m) ? 0 : m) / 10))), ((2 < $1) ? 2 : $1));
}
}
  Step(i, m, o, q) { let $1, $2, $3; { (this.foul = ($1 = this.held, $2 = $f(this.foul + $f($f($f(0.00419999985024333 * $f(q)) + $f(0.00419999985024333 * Mathf_Clamp01($f(1 - $f(((this.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f(this.foul / this.held))) / 0.6200000047683716))))) * i)), (($1 < $2) ? $1 : $2)));
let r = $f($f(2 * Mathf_Clamp01($f(1 - $f(1.899999976158142 * Math.abs(o))))) * $f(1 + $f(((0 > m) ? 0 : m) / 10)));
let s = ($3 = $f(this.held - r), ((0 > $3) ? 0 : $3));
(this.spilt = $f(s / ((i > 9.999999747378752E-05) ? i : 9.999999747378752E-05)));
if ((s <= 0)) { return;
}(this.foul = $f(this.foul - $f($f(this.foul * s) / this.held)));
(this.held = r);
}
}
  WaterUp(m) { let $1; { let t = $f(($1 = $f(this.held / $f(1 + $f(((0 > m) ? 0 : m) / 10))), ((2 < $1) ? 2 : $1)) / 2);
let u = 0.625;
let v = $f($f(u * u) * u);
let w = $f(Math.pow($f(v + $f(t * $f(1 - v))), 0.3333333432674408));
return $f(1.899999976158142 * Mathf_Clamp01($f($f(1 - w) / $f(1 - u))));
}
}
}
class BellCord {
  constructor() { this.from = 0; this.pulls = 0; this.run = $made(3, () => 0); this.since = 99; this.still = $made(3, () => 0); this.word = $made(3, () => 0); this.words = $made(3, () => 0); }
  get Felt() { { return (this.since < 0.44999998807907104);
}
}
  Pull(x) { { (this.from = x);
(this.pulls = (this.pulls + 1 | 0));
(this.since = 0);
$put(this.run, x, ($at(this.run, x) + 1 | 0));
$put(this.still, x, 0);
}
}
  Run(x) { { return $at(this.run, x);
}
}
  Step(i) { { (this.since = $f(this.since + i));
{ let y = 0;
for (; (y < 3); (y = (y + 1 | 0))) { if (($at(this.run, y) === 0)) { continue;
}$put(this.still, y, $f($at(this.still, y) + i));
if (($at(this.still, y) <= 1.7000000476837158)) { continue;
}$put(this.word, y, $at(this.run, y));
$put(this.words, y, ($at(this.words, y) + 1 | 0));
$put(this.run, y, 0);
}
}
}
}
  Word(x) { { return $at(this.word, x);
}
}
  Words(x) { { return $at(this.words, x);
}
}
}
class BellDiver {
  constructor() { this.breath = 1; this.ears = 0; this.ringing = 0; this.waking = 1; }
  get Hurts() { { return Mathf_Clamp01($f($f(this.ears - 1.399999976158142) / 2.1999998092651367));
}
}
  Step(i, z, A, B, C) { let $1, $2, $3, $4, $5, $6, $7; { if (z) { let D = Mathf_Clamp01($f(1.149999976158142 - A));
(this.breath = ((this.breath > D) ? ($1 = this.breath, $2 = $f(i / 24), ((Math.abs($f(D - $1)) <= $2) ? D : $f($1 + $f((($f(D - $1) >= 0) ? 1 : (-1)) * $2)))) : ($3 = this.breath, $4 = $f(i / 3), ((Math.abs($f(D - $3)) <= $4) ? D : $f($3 + $f((($f(D - $3) >= 0) ? 1 : (-1)) * $4))))));
(this.waking = Mathf_Clamp01($f(this.waking + ((A >= 0.6200000047683716) ? $f((-i) / 20) : $f(i / 5)))));
}
 else { (this.breath = ($5 = $f(this.breath - $f($f(i / 24) * $f(1 + $f(1.100000023841858 * Mathf_Clamp01($f(B * 4)))))), ((0 > $5) ? 0 : $5)));
}(this.ears = ($6 = $f(this.ears + $f($f(((0 > C) ? 0 : C) - 0.6000000238418579) * i)), ((0 > $6) ? 0 : $6)));
(this.ringing = ((this.ears >= 3.5999999046325684) ? 1 : ($7 = $f(this.ringing - $f(i / 20)), ((0 > $7) ? 0 : $7))));
}
}
  get Swooned() { { return ((this.breath <= 0) || (this.waking <= 0));
}
}
  Woken() { { (this.breath = 1);
(this.waking = 1);
(this.ears = 0);
(this.ringing = 0);
}
}
}
class BellMan {
  constructor() { this.at = new Vector3(); this.body = new BellDiver(); this.id = 0; this.left = 0; this.place = 0; this.push = 0; this.right = 0; this.up = false; this.woke = 0; }
  Has(E) { { return ((this.left === E) || (this.right === E));
}
}
}
class BellRope {
  constructor() { this.going = 0; this.load = 0; this.paid = 0; this.parted = false; this.wear = $made(94, () => 0); }
  get Place() { { return Mathf_Clamp_Int32_Int32_Int32($i($f(this.paid / 0.5)), 0, (this.wear.length - 1 | 0));
}
}
  Step(i, F, G, H, I, c) { let $1, $2, $3; { if (this.parted) { return;
}let J = this.WantsToGo(F, G, H, I);
(this.going = ($1 = this.going, $2 = $f($f($f((((J === 0) || (Math.abs(J) < Math.abs(this.going))) ? 3 : 1) * 2.200000047683716) * i) * 0.5), ((Math.abs($f(J - $1)) <= $2) ? J : $f($1 + $f((($f(J - $1) >= 0) ? 1 : (-1)) * $2)))));
(this.paid = Mathf_Clamp_Single_Single_Single($f(this.paid + $f(this.going * i)), 0, 46));
if (((this.paid <= 0) && (this.going < 0))) { (this.going = 0);
}(this.load = F);
if ((c >= 0)) { ($3 = Mathf_Clamp_Int32_Int32_Int32($i($f(this.paid / 0.5)), 0, (this.wear.length - 1 | 0)), $put(this.wear, $3, $f($at(this.wear, $3) + $f($f($f(0.0015999999595806003 + $f($f(0.013000000268220901 * c) * c)) * ((0 > F) ? 0 : F)) * i))));
}if (($at(this.wear, Mathf_Clamp_Int32_Int32_Int32($i($f(this.paid / 0.5)), 0, (this.wear.length - 1 | 0))) >= 1)) { (this.parted = true);
}}
}
  WantsToGo(F, G, H, I) { { if (((G > 0) && !I)) { return $f((-0.6000000238418579) * Mathf_Clamp_Single_Single_Single($f(2.200000047683716 * $f(1 - $f(F / $f(1.75 * G)))), 0, 1.7000000476837158));
}if (!I) { return 0;
}let K = $f(0.75 * ((0 > F) ? 0 : F));
if ((G > 0)) { return $f(K * Mathf_Clamp01($f(1 - $f($f(G * 1.75) / ((0.10000000149011612 > F) ? 0.10000000149011612 : F)))));
}return ((H > 0) ? ((K < 0.36000001430511475) ? K : 0.36000001430511475) : K);
}
}
  get Worn() { { return $at(this.wear, Mathf_Clamp_Int32_Int32_Int32($i($f(this.paid / 0.5)), 0, (this.wear.length - 1 | 0)));
}
}
}
class BellRound {
  constructor() { this.air = new BellAir(); this.barrel = new AirBarrel(); this.cord = new BellCord(); this.crew = []; this.ended = false; this.lamp = new ReefLamp(); this.now = 0; this.rim = (-1.2999999523162842); this.rope = new BellRope(); this.side = 4.900000095367432; this.sinking = 0; this.slack = 0; this.strain = 0; this.things = [new BellThing().$new(new Vector3().$new_Single_Single_Single((-1), (-12.350000381469727), 1.2999999523162842), 0.029999999329447746), new BellThing().$new(new Vector3().$new_Single_Single_Single(5.199999809265137, (-21.100000381469727), (-0.4000000059604645)), 0.07000000029802322), new BellThing().$new(new Vector3().$new_Single_Single_Single((-4.599999904632568), (-32.79999923706055), 1), 0.20000000298023224)]; this.tip = 0; this.yard = 4.900000095367432; }
  AtTheRopes(L) { { let M = L.x;
let N = $f(L.z - this.side);
return ((($f($f(M * M) + $f(N * N)) < 1.959999918937683) && ((-L.y) > $f(this.rim - 0.30000001192092896))) && ((-L.y) < $f(this.rim + 1.399999976158142)));
}
}
  Barrels(i, O) { let $1; { let l = false;
if ((this.barrel.by >= 0)) { let P = this.Man(this.barrel.by);
(l = P.up);
if (((P.place === 0) || (($1 = Vector3_op_Subtraction(P.at, this.barrel.At(this.Bell, this.now)), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) > 3))) { this.barrel.LetGo();
}}
this.barrel.Step(i, O, l, this.rim, this.air);
}
}
  get Bell() { { return new Vector3().$new_Single_Single_Single(0, (-this.rim), this.side);
}
}
  Bodies(i) { let $1, $2, $3, $4; { for (let P of this.crew) { { P.body.Step(i, this.InAir(P), ((P.place === 1) ? ($1 = this.air, (($1.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f($1.foul / $1.held)))) : 0), ($2 = this.ThingBy(P.id), (($2 < 0) ? 0 : ($3 = $at(this.things, $2), (($3.with >= 0) ? $f($3.weight * 0.5) : $3.weight)))), ((P.place === 1) ? this.sinking : 0));
if ((!($4 = P.body, (($4.breath <= 0) || ($4.waking <= 0))) && !(this.rope.parted && (P.place === 1)))) { continue;
}this.LetsAllGo(P);
(P.place = 0);
(P.at = new Vector3().$new_Single_Single_Single(3.5, 1.5, 8.199999809265137));
(P.woke = (P.woke + 1 | 0));
P.body.Woken();
}
}
}
}
  Catches(Q) { { let P = this.Man(Q);
if (!this.barrel.CanCatch(((P.place === 1) ? Vector3_op_Addition(this.Bell, new Vector3().$new_Single_Single_Single(0, (-0.20000000298023224), 0.30000001192092896)) : P.at), this.Bell, this.now)) { return false;
}this.barrel.Catch(Q);
return true;
}
}
  Frees(Q) { { if ((this.barrel.by === Q)) { this.barrel.LetGo();
}}
}
  Gone(Q) { { { let R = (this.crew.length - 1 | 0);
for (; (R >= 0); (R = (R - 1 | 0))) { if (($at(this.crew, R).id !== Q)) { continue;
}this.LetsAllGo($at(this.crew, R));
$removeAt(this.crew, R);
}
}
}
}
  Goods() { { let S = 0;
for (let T of this.things) { { if ((T.state === 2)) { (S = $f(S + T.weight));
}}}
return S;
}
}
  Hangs(i) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { let U = this.rim;
let K = $f($f($f(this.rope.paid - 1.2999999523162842) - ($1 = this.now, $f($f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($2 = $f($f($1 - 330) / 150), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4))))))) * $f($f(0.699999988079071 * $f(Math.sin($f($1 * 0.8199999928474426)))) + $f(0.30000001192092896 * $f(Math.sin($f($f($1 * 1.309999942779541) + 1.100000023841858)))))))) - $f($f(($5 = this.now, $f($f(0.1599999964237213 * $f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($6 = $f($f($5 - 330) / 150), $7 = Mathf_Clamp01($6), $8 = $f($f($f($f((-2) * $7) * $7) * $7) + $f($f(3 * $7) * $7)), $f($f(1 * $8) + $f(0 * $f(1 - $8)))))))) * $f(Math.sin($f($f($5 * 0.6700000166893005) + 0.4000000059604645))))) * $f(6.199999809265137 - this.side)) * 0.5));
(this.strain = 0);
if (this.rope.parted) { (K = $f(this.rim + $f(1.2999999523162842 * i)));
(this.rope.paid = $f(K + 1.2999999523162842));
}
let V = K;
if ((V > this.rim)) { { let W = this.rim;
for (; (W < V); (W = $f(W + 0.05000000074505806))) { if ((($f(BellSea_Wall($f(W + 0.05000000074505806)) - $f(this.side - 0.800000011920929)) <= 0.2199999988079071) && (W < 34.900001525878906))) { continue;
}(V = W);
break;
}
}
}
 else { if ((($f(BellSea_Wall($f(V - 1.899999976158142)) - $f(this.side - 0.5)) > 0.2199999988079071) && (this.rim > 1.899999976158142))) { (V = this.rim);
(this.strain = ($9 = $f(this.rim - K), ((0 > $9) ? 0 : $9)));
if ((this.rope.going < 0)) { (this.rope.paid = $f(this.rope.paid - $f(this.rope.going * i)));
(this.rope.going = 0);
}
$put(this.rope.wear, $i($f(this.rope.paid / 0.5)), $f($at(this.rope.wear, $i($f(this.rope.paid / 0.5))) + $f(0.05000000074505806 * i)));
}
}(this.rim = V);
(this.slack = ($10 = $f(K - this.rim), ((0 > $10) ? 0 : $10)));
(this.sinking = $f($f(this.rim - U) / i));
(this.side = $f(this.side + $f($f(this.yard - this.side) * ($11 = $f(0.8999999761581421 * i), ((1 < $11) ? 1 : $11)))));
let r = (-99);
{ let y = 0;
for (; (y <= 4); (y = (y + 1 | 0))) { (r = ($12 = $f(BellSea_Wall($f($f(this.rim - 0.11999999731779099) - $f($f(1.7799999713897705 * $f(y)) / 4))) + $f(0.800000011920929 + $f($f(0.5 - 0.800000011920929) * Mathf_Clamp01($f($f(y) / 4))))), ((r > $12) ? r : $12)));
}}
if ((((this.rim > 0.5) && (this.rim < 34.79999923706055)) && (this.side < $f(r - 0.2199999988079071)))) { (this.side = $f(r - 0.2199999988079071));
}let X = $f(($13 = $f(this.slack * 0.44999998807907104), ((0.550000011920929 < $13) ? 0.550000011920929 : $13)) + ((this.strain > 0) ? 0.18000000715255737 : 0));
(this.tip = ($14 = this.tip, $15 = $f(i * 0.3499999940395355), ((Math.abs($f(X - $14)) <= $15) ? X : $f($14 + $f((($f(X - $14) >= 0) ? 1 : (-1)) * $15)))));
}
}
  InAir(P) { let $1, $2, $3, $4; { return (((P.place === 0) || ((P.place === 1) && (this.air.held > 0.05000000074505806))) || (P.at.y > $f(($1 = this.now, $f($f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($2 = $f($f($1 - 330) / 150), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4))))))) * $f($f(0.699999988079071 * $f(Math.sin($f($1 * 0.8199999928474426)))) + $f(0.30000001192092896 * $f(Math.sin($f($f($1 * 1.309999942779541) + 1.100000023841858))))))) - 0.05000000074505806)));
}
}
  get Inside() { let $1, $2, $3, $4, $5; { return $f(this.rim - ($3 = $f(($2 = $f(this.air.held / $f(1 + $f(($1 = this.rim, ((0 > $1) ? 0 : $1)) / 10))), ((2 < $2) ? 2 : $2)) / 2), $4 = $f($f(0.625 * 0.625) * 0.625), $5 = $f(Math.pow($f($4 + $f($3 * $f(1 - $4))), 0.3333333432674408)), $f(1.899999976158142 * Mathf_Clamp01($f($f(1 - $5) / $f(1 - 0.625))))));
}
}
  Leaves(Q) { let $1; { let R = this.ThingBy(Q);
if ((R < 0)) { return;
}let T = $at(this.things, R);
let P = this.Man(Q);
if ((T.with >= 0)) { (T.by = ((T.by === Q) ? T.with : T.by));
(T.with = (-1));
return;
}
(T.by = (-1));
if (((P.place === 1) || this.AtTheRopes(P.at))) { (T.state = 2);
} else { if (((this.barrel.state === 0) && (($1 = Vector3_op_Subtraction(this.barrel.At(this.Bell, this.now), P.at), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) < 1.5))) { (T.state = 3);
} else { (T.state = 0);
}}}
}
  LetsAllGo(P) { { this.Leaves(P.id);
this.Frees(P.id);
(P.left = 0);
(P.right = 0);
}
}
  Load(Q) { let $1; { let R = this.ThingBy(Q);
return ((R < 0) ? 0 : ($1 = $at(this.things, R), (($1.with >= 0) ? $f($1.weight * 0.5) : $1.weight)));
}
}
  Man(Q) { let $1; { for (let P of this.crew) { { if ((P.id === Q)) { return P;
}}}
let Y = ($1 = new BellMan(), ($1.id = Q), ($1.at = new Vector3().$new_Single_Single_Single(2, 1.5, 8.5)), $1);
this.crew.push(Y);
return Y;
}
}
  OverWall(Z, w) { { return $f(BellSea_Wall(Z) - $f(this.side - w));
}
}
  Pulls(Q) { { let P = this.Man(Q);
if (this.rope.parted) { return false;
}let x = ((P.place === 0) ? 1 : 0);
this.cord.Pull(x);
(this.lamp.heard = $at(this.cord.run, x));
return true;
}
}
  Step(i) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { (this.now = $f(this.now + i));
let aa = 0;
let ab = 0;
let O = 0;
let I = false;
let q = 0;
let H = 0;
for (let P of this.crew) { { if ((P.place === 1)) { (q = (q + 1 | 0));
}if ((P.place !== 0)) { continue;
}if (((P.left === 1) || (P.right === 1))) { (aa = $f(aa + Math.abs(P.push)));
}if (((P.left === 1) || (P.right === 1))) { (H = (H + 1 | 0));
}if (((P.left === 2) || (P.right === 2))) { (I = true);
}if (((P.left === 3) || (P.right === 3))) { (ab = $f(ab + P.push));
}if (((P.left === 4) || (P.right === 4))) { (O = $f(O - P.push));
}}
}
(this.yard = Mathf_Clamp_Single_Single_Single($f(this.yard - $f($f(0.3499999940395355 * ab) * i)), 1.7000000476837158, 4.900000095367432));
let F = ($1 = this.rim, $4 = ($3 = $f(this.air.held / $f(1 + $f(($2 = this.rim, ((0 > $2) ? 0 : $2)) / 10))), ((2 < $3) ? 2 : $3)), $5 = this.Goods(), $6 = Mathf_Clamp01($f($1 / 1.899999976158142)), $f($f($f(2.5999999046325684 + $5) + $f(0.30000001192092896 * $f(1 - $6))) - $f($4 * $6)));
this.rope.Step(i, ((this.slack > 0.30000001192092896) ? 0.05000000074505806 : F), aa, H, I, ((this.rim > 1) ? $f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($7 = $f($f(this.now - 330) / 150), $8 = Mathf_Clamp01($7), $9 = $f($f($f($f((-2) * $8) * $8) * $8) + $f($f(3 * $8) * $8)), $f($f(1 * $9) + $f(0 * $f(1 - $9))))))) : (-1)));
this.Hangs(i);
this.air.Step(i, this.rim, this.tip, q);
if ((this.rim < (-0.30000001192092896))) { this.air.Fresh();
}this.Barrels(i, Mathf_Clamp_Single_Single_Single(O, (-1), 1));
this.Bodies(i);
this.Things(i);
this.cord.Step(i);
let ac = 99;
for (let P of this.crew) { { if ((P.place === 2)) { (ac = ($11 = ($10 = Vector3_op_Subtraction(P.at, this.lamp.at), $f(Math.sqrt($f($f($f($10.x * $10.x) + $f($10.y * $10.y)) + $f($10.z * $10.z))))), ((ac < $11) ? ac : $11)));
}}}
if ((this.lamp.Step(i, this.now, this.Bell, this.rim, $at(this.things, 2).at, ($at(this.things, 2).state !== 0), ac) && !this.rope.parted)) { this.cord.Pull(2);
}}
}
  Takes(Q, ad) { let $1; { let T = $at(this.things, ad);
let P = this.Man(Q);
if (((($1 = Vector3_op_Subtraction(T.at, P.at), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) > 2) || (this.ThingBy(Q) >= 0))) { return false;
}if ((T.state === 0)) { (T.state = 1);
(T.by = Q);
(T.with = (-1));
return true;
}
if (((T.state !== 1) || (T.with >= 0))) { return false;
}(T.with = Q);
return true;
}
}
  ThingBy(Q) { { { let R = 0;
for (; (R < this.things.length); (R = (R + 1 | 0))) { if ((($at(this.things, R).state === 1) && (($at(this.things, R).by === Q) || ($at(this.things, R).with === Q)))) { return R;
}}}
return (-1);
}
}
  ThingNear(L, ae) { let $1; { let af = (-1);
let ag = ae;
{ let R = 0;
for (; (R < this.things.length); (R = (R + 1 | 0))) { if ((($at(this.things, R).state !== 0) && ($at(this.things, R).state !== 1))) { continue;
}let W = ($1 = Vector3_op_Subtraction($at(this.things, R).at, L), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))));
if ((W >= ag)) { continue;
}(ag = W);
(af = R);
}
}
return af;
}
}
  Things(i) { { let S = true;
for (let T of this.things) { { if ((T.state === 1)) { (T.at = Vector3_op_Addition(this.Man(T.by).at, new Vector3().$new_Single_Single_Single(0, (-0.4000000059604645), 0)));
} else { if ((T.state === 2)) { (T.at = this.Bell);
} else { if ((T.state === 3)) { (T.at = this.barrel.At(this.Bell, this.now));
} else { if ((T.state === 0)) { (T.at = BellRound_Falls(T.at, i));
}}}}if (((T.state === 2) && (this.rim < (-0.8999999761581421)))) { (T.state = 4);
}if (((T.state === 3) && (this.barrel.depth < (-1.5)))) { (T.state = 4);
}if (((T.state === 2) && this.rope.parted)) { (T.state = 5);
}(S = !!(S & ((T.state === 4) || (T.state === 5))));
}
}
if ((S || this.rope.parted)) { (this.ended = true);
}}
}
  UnderTheRim(L) { { let M = L.x;
let N = $f(L.z - this.side);
return ((($f($f(M * M) + $f(N * N)) < 0.64000004529953) && ((-L.y) < $f(this.rim + 0.5))) && ((-L.y) > $f($f(this.rim - 1.899999976158142) - 0.20000000298023224)));
}
}
  get Weight() { let $1, $2, $3, $4, $5, $6; { return ($1 = this.rim, $4 = ($3 = $f(this.air.held / $f(1 + $f(($2 = this.rim, ((0 > $2) ? 0 : $2)) / 10))), ((2 < $3) ? 2 : $3)), $5 = this.Goods(), $6 = Mathf_Clamp01($f($1 / 1.899999976158142)), $f($f($f(2.5999999046325684 + $5) + $f(0.30000001192092896 * $f(1 - $6))) - $f($4 * $6)));
}
}
}
class BellThing {
  constructor() { this.at = new Vector3(); this.by = (-1); this.home = new Vector3(); this.state = 0; this.weight = 0; this.with = (-1); }
  $new(ah, F) { { (this.at = ah);
(this.home = ah);
(this.weight = F);
}
return this; }
  get Each() { { return ((this.with >= 0) ? $f(this.weight * 0.5) : this.weight);
}
}
}
class MateAbove {
  constructor() { this.answers = 0; this.asked = false; this.below = false; this.does = 0; this.easedFrom = 0; this.fromBelow = 0; this.hauls = false; this.heard = 0; this.held = false; this.me = null; this.next = 0; this.sent = 0; this.silent = 0; this.since = 0; this.wait = 0; this.warned = false; }
  Hears(ai) { { let aj = MateAbove_Told(ai);
if ((aj === this.heard)) { return;
}(this.heard = aj);
let ak = (($at(ai.cord.words, 0) !== this.fromBelow) ? $at(ai.cord.word, 0) : $at(ai.cord.word, 2));
(this.fromBelow = $at(ai.cord.words, 0));
(this.silent = 0);
(this.asked = false);
this.Say(((ak > 4) ? 3 : ak));
if ((ak === 1)) { this.Turn(0);
} else { if ((ak === 2)) { this.Turn(1);
} else { if ((ak === 4)) { this.Turn(3);
} else { this.Turn(2);
}}}}
}
  Hold(E, aa) { { (this.me.left = E);
(this.me.right = 0);
(this.me.push = aa);
}
}
  $new(al, Q) { { (this.me = al.Man(Q));
(this.me.at = new Vector3().$new_Single_Single_Single((-1.600000023841858), 1.5, 8));
}
return this; }
  Minds(ai) { let $1; { if ((this.does !== 0)) { return;
}if ((($1 = ai.rope, $at($1.wear, Mathf_Clamp_Int32_Int32_Int32($i($f($1.paid / 0.5)), 0, ($1.wear.length - 1 | 0)))) > 0.550000011920929)) { (this.easedFrom = ai.rope.paid);
this.Turn(4);
}
 else { if ((!this.warned && (Mathf_Clamp01($f($f(ai.now - 270) / 60)) >= 0.550000011920929))) { (this.warned = true);
this.Say(3);
}
 else { if ((!this.asked && (this.silent > 80))) { (this.asked = true);
(this.silent = 80);
this.Say(1);
}
 else { if ((this.asked && (this.silent > 94))) { this.Turn(2);
}}}}}
}
  Say(am) { { (this.answers = am);
(this.next = 0.6000000238418579);
}
}
  Sends(ai) { { let an = ai.barrel;
if ((!this.hauls && ((an.air < 0.05000000074505806) || (this.since > 55)))) { (this.hauls = true);
}if (this.hauls) { if ((an.state === 0)) { this.Hold(4, (-1));
}if (((an.depth > (-1.850000023841858)) || (an.air < 1.5800000429153442))) { return;
}(this.sent = (this.sent + 1 | 0));
this.Turn(0);
}
 else { if ((an.depth < $f(ai.rim + 0.699999988079071))) { this.Hold(4, 1);
} else { if ((an.depth > $f(ai.rim + 1.399999976158142))) { this.Hold(4, (-1));
}}}}
}
  Step(ai, i) { { (this.below = false);
for (let P of ai.crew) { { if (((P.id !== this.me.id) && (P.place !== 0))) { (this.below = true);
}}}
if (!this.below) { (this.silent = 0);
(this.asked = false);
(this.answers = 0);
(this.heard = MateAbove_Told(ai));
(this.fromBelow = $at(ai.cord.words, 0));
if ((ai.rope.paid > 0.019999999552965164)) { this.Turn(2);
} else { if ((ai.barrel.depth > (-1.850000023841858))) { this.Turn(3);
} else { this.Turn(0);
}}(this.hauls = true);
}
 else { this.Hears(ai);
}(this.since = $f(this.since + i));
(this.silent = $f(this.silent + i));
(this.next = $f(this.next - i));
if ((((this.answers > 0) && (this.next <= 0)) && ($at(ai.cord.run, 0) === 0))) { ai.Pulls(this.me.id);
(this.answers = (this.answers - 1 | 0));
(this.next = 0.699999988079071);
}
this.Hold(0, 0);
(this.wait = $f(this.wait - i));
if (this.below) { this.Minds(ai);
}if ((((this.does === 0) && (ai.rope.paid <= 0.019999999552965164)) && (ai.barrel.depth > (-1.850000023841858)))) { this.Turn(3);
(this.hauls = true);
}
if ((this.wait > 0)) { return;
}this.Works(ai);
}
}
  Turn(ao) { { if ((this.does === ao)) { return;
}(this.does = ao);
(this.since = 0);
(this.hauls = false);
(this.wait = 1.600000023841858);
}
}
  Works(ai) { { switch (this.does) { 
case 1: { if ((ai.slack > 0.3499999940395355)) { this.Turn(0);
} else { if (((ai.rim > 3.5) && (ai.yard > 3.450000047683716))) { this.Hold(3, 1);
} else { this.Hold(((ai.rope.going < 0.550000011920929) ? 2 : 0), 0);
}}break;
}
case 2: { if ((ai.strain > 0)) { (this.held = true);
}if ((this.held && (ai.yard >= 4.849999904632568))) { (this.held = false);
}if ((this.held || ((ai.rim < 4.5) && (ai.yard < 4.849999904632568)))) { this.Hold(3, (-1));
} else { this.Hold(1, 2);
}if ((ai.rope.paid <= 0.019999999552965164)) { this.Turn(0);
}break;
}
case 4: { this.Hold(1, 2);
if ((($f(this.easedFrom - ai.rope.paid) > 0.699999988079071) || (this.since > 8))) { this.Turn(0);
}break;
}
case 3: { this.Sends(ai);
break;
}
}
}
}
}
class MateBelow {
  constructor() { this.asks = 0; this.called = 99; this.coming = false; this.gaveUp = 0; this.going = false; this.me = null; this.next = 0; this.since = 0; this.thing = 0; this.tried = $made(3, () => 0); this.trips = 0; this.wantsUp = false; }
  $new(al, Q) { { (this.me = al.Man(Q));
(this.me.place = 1);
}
return this; }
  Rides(ai) { let $1, $2, $3, $4, $5; { (this.me.at = Vector3_op_Addition(ai.Bell, new Vector3().$new_Single_Single_Single(0.25, 1.5999999046325684, 0)));
(this.me.up = (ai.barrel.by === this.me.id));
if ((((ai.barrel.by !== this.me.id) && (ai.barrel.air > 0.30000001192092896)) && (ai.barrel.depth > $f(ai.rim - 0.30000001192092896)))) { ai.Catches(this.me.id);
}if (((ai.barrel.by === this.me.id) && (ai.barrel.air < 0.019999999552965164))) { ai.Frees(this.me.id);
}let K = ((this.asks === 0) && (this.called > 5.5));
let ap = (Math.abs(ai.rope.going) < 0.029999999329447746);
if (!K) { return;
}if (((((this.thing >= 3) || (Mathf_Clamp01($f(1 - $f(($1 = ai.air, (($1.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f($1.foul / $1.held)))) / 0.6200000047683716))) < 0.11999999731779099)) || (ai.now > 560)) || (this.wantsUp && ((ai.rim > (-1.100000023841858)) || (ai.now > 500))))) { (this.wantsUp = true);
if ((((ai.rope.going > (-0.029999999329447746)) && (ai.rope.paid > 0.30000001192092896)) && (this.called > 15))) { this.Say(3);
}return;
}
if ((((this.wantsUp && (ai.rim < (-1.100000023841858))) && (this.thing < 3)) && (ai.now < 500))) { (this.wantsUp = false);
}let aq = $f(($2 = $f((-$at(ai.things, this.thing).at.y) - 0.4000000059604645), ((33.79999923706055 < $2) ? 33.79999923706055 : $2)) - ai.rim);
if ((ai.tip > 0.11999999731779099)) { this.Say(3);
} else { if (((!ap && (ai.rope.going > 0)) && ((aq < 0.800000011920929) || (Mathf_Clamp01($f($f(this.me.body.ears - 1.399999976158142) / 2.1999998092651367)) > 0.3499999940395355)))) { this.Say(1);
} else { if (((!ap && (ai.rope.going < 0)) && (aq > 0))) { this.Say(1);
} else { if ((!ap || (this.called < 10))) { return;
} else { if (((Mathf_Clamp01($f(1 - $f(($3 = ai.air, (($3.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f($3.foul / $3.held)))) / 0.6200000047683716))) < 0.36000001430511475) && (ai.barrel.state === 0))) { if ((this.called > 8)) { this.Say(4);
}}
 else { if (((aq > 1.600000023841858) && (Mathf_Clamp01($f($f(this.me.body.ears - 1.399999976158142) / 2.1999998092651367)) <= 0))) { this.Say(2);
} else { if ((aq < (-1.5))) { this.Say(3);
} else { if (((this.me.body.breath > $f(($5 = $f(1.149999976158142 - ($4 = ai.air, (($4.held <= 0.0010000000474974513) ? 1 : Mathf_Clamp01($f($4.foul / $4.held))))), ((1 < $5) ? 1 : $5)) - 0.05999999865889549)) && (aq <= 1.600000023841858))) { (this.me.place = 2);
(this.me.at = Vector3_op_Addition(ai.Bell, new Vector3().$new_Single_Single_Single(0, (-0.4000000059604645), 0)));
(this.coming = false);
(this.trips = (this.trips + 1 | 0));
$put(this.tried, this.thing, ($at(this.tried, this.thing) + 1 | 0));
if (($at(this.tried, this.thing) > 7)) { (this.thing = (this.thing + 1 | 0));
(this.gaveUp = (this.gaveUp + 1 | 0));
}
}
}}}}}}}}
}
  Say(am) { { if ((this.asks > 0)) { return;
}(this.asks = am);
(this.next = 0);
(this.called = 0);
}
}
  Step(ai, i) { { (this.since = $f(this.since + i));
(this.called = $f(this.called + i));
(this.next = $f(this.next - i));
if ((((this.asks > 0) && (this.next <= 0)) && (this.me.place === 1))) { ai.Pulls(this.me.id);
(this.asks = (this.asks - 1 | 0));
(this.next = 0.550000011920929);
}
if ((this.me.place === 0)) { if (((ai.rim > (-1.100000023841858)) || (this.wantsUp && (this.thing >= 3)))) { return;
}(this.me.place = 1);
(this.wantsUp = false);
(this.going = (this.coming = false));
(this.called = 99);
}
{ while (((((this.thing < 3) && ($at(ai.things, this.thing).state !== 0)) && ($at(ai.things, this.thing).state !== 1)))) { (this.thing = (this.thing + 1 | 0));
}}
if ((this.me.place === 1)) { this.Rides(ai);
} else { this.Swims(ai, i);
}}
}
  Swims(ai, i) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { let ar = ai.ThingBy(this.me.id);
let as_ = Vector3_op_Addition(ai.Bell, new Vector3().$new_Single_Single_Single(0, (-0.20000000298023224), 0));
if (((this.thing >= 3) && (ar < 0))) { (this.coming = true);
}let at = ((this.coming || (ar >= 0)) ? as_ : $at(ai.things, this.thing).at);
let au = ($1 = Vector3_op_Subtraction(this.me.at, as_), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))));
let av = $f(0.05000000074505806 + $f($f(au / $f($f(1.25 / $f(1 + $f(9 * ($2 = ai.ThingBy(this.me.id), (($2 < 0) ? 0 : ($3 = $at(ai.things, $2), (($3.with >= 0) ? $f($3.weight * 0.5) : $3.weight))))))) * 24)) * $f(1 + $f(1.100000023841858 * Mathf_Clamp01($f(($4 = ai.ThingBy(this.me.id), (($4 < 0) ? 0 : ($5 = $at(ai.things, $4), (($5.with >= 0) ? $f($5.weight * 0.5) : $5.weight)))) * 4))))));
let aw = $f(0.15000000596046448 + $f(($6 = Vector3_op_Subtraction(this.me.at, as_), $f(Math.sqrt($f($f($f($6.x * $6.x) + $f($6.y * $6.y)) + $f($6.z * $6.z))))) / 30));
if ((((ar >= 0) && (($7 = Vector3_op_Subtraction(this.me.at, as_), $f(Math.sqrt($f($f($f($7.x * $7.x) + $f($7.y * $7.y)) + $f($7.z * $7.z))))) > 0.6000000238418579)) && (this.me.body.breath < av))) { ai.Leaves(this.me.id);
(this.coming = true);
}
if (((this.me.body.breath < aw) && (ar < 0))) { (this.coming = true);
}let ax = Vector3_op_Subtraction(at, this.me.at);
let ay = $f(Math.sqrt($f($f($f(ax.x * ax.x) + $f(ax.y * ax.y)) + $f(ax.z * ax.z))));
let az = $f($f(1.25 / $f(1 + $f(9 * ($8 = ai.ThingBy(this.me.id), (($8 < 0) ? 0 : ($9 = $at(ai.things, $8), (($9.with >= 0) ? $f($9.weight * 0.5) : $9.weight))))))) * i);
(this.me.at = ((ay <= az) ? at : Vector3_op_Addition(this.me.at, Vector3_op_Multiply_Vector3_Single(ax, $f(az / ay)))));
if (((Vector3_op_Inequality(at, as_) && (ay < 0.699999988079071)) && ai.Takes(this.me.id, this.thing))) { return;
}if (((ay < 0.25) && (this.coming || (ar >= 0)))) { ai.Leaves(this.me.id);
(this.me.place = 1);
}
}
}
}
class MateBeside {
  constructor() { this.me = null; }
  $new(al, Q) { { (this.me = al.Man(Q));
(this.me.at = new Vector3().$new_Single_Single_Single((-5.599999904632568), 1.5, 9.600000381469727));
}
return this; }
  Step(ai) { { (this.me.left = 0);
(this.me.push = 0);
let aA = 0;
let aa = 0;
let aB = false;
for (let P of ai.crew) { { if (((P.id !== this.me.id) && ((P.left === 3) || (P.right === 3)))) { (aB = true);
}if ((((P.id === this.me.id) || (P.place !== 0)) || !((P.left === 1) || (P.right === 1)))) { continue;
}(aA = (aA + 1 | 0));
(aa = P.push);
}
}
if (((((aA === 0) && !aB) && (ai.rim < (-0.800000011920929))) && (ai.yard < 4.880000114440918))) { (this.me.left = 3);
(this.me.push = (-1));
}
if (((aA < 1) || (aA > 2))) { return;
}(this.me.left = 1);
(this.me.push = aa);
}
}
}
class ReefLamp {
  constructor() { this.answered = false; this.at = new Vector3().$new_Single_Single_Single(15, (-30), 2); this.deep = 0; this.heard = 3; this.light = 1; this.pulls = 0; this.since = 0; this.state = 0; }
  Go(ao, i) { { let ax = Vector3_op_Subtraction(ao, this.at);
let ay = $f(Math.sqrt($f($f($f(ax.x * ax.x) + $f(ax.y * ax.y)) + $f(ax.z * ax.z))));
(this.at = ((ay <= $f(0.800000011920929 * i)) ? ao : Vector3_op_Addition(this.at, Vector3_op_Multiply_Vector3_Single(ax, $f($f(0.800000011920929 * i) / ay)))));
}
}
  Step(i, b, a, m, ad, aC, ac) { let $1, $2, $3, $4, $5; { (this.since = $f(this.since + i));
(this.deep = ((m > 24) ? $f(this.deep + i) : 0));
(this.light = ($1 = this.light, $2 = ((this.state === 4) ? 0 : 1), $3 = $f(i * 1.5), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
if (((this.state !== 4) && (ac < 1.7000000476837158))) { this.Turn(4);
}switch (this.state) { 
case 0: { this.Go(ReefLamp_Round(b), i);
if (((this.deep > 9) && !this.answered)) { this.Turn(1);
} else { if ((((this.deep > 9) && this.answered) && !aC)) { this.Turn(3);
}}return false;
}
case 1: { let aD = Vector3_op_Addition(a, new Vector3().$new_Single_Single_Single(2.4000000953674316, 0.20000000298023224, 0.4000000059604645));
this.Go(aD, i);
if ((this.deep <= 0)) { this.Turn(0);
} else { if (((($4 = Vector3_op_Subtraction(this.at, aD), $f(Math.sqrt($f($f($f($4.x * $4.x) + $f($4.y * $4.y)) + $f($4.z * $4.z))))) < 0.30000001192092896) && (this.since > 5))) { (this.pulls = Mathf_Clamp_Int32_Int32_Int32(this.heard, 1, 4));
this.Turn(2);
}
}return false;
}
case 2: { if ((this.since < 1.5)) { return false;
}(this.since = 0);
if ((($5 = this.pulls, (this.pulls = ($5 - 1 | 0)), $5) > 0)) { return true;
}(this.answered = true);
this.Turn(3);
return false;
}
case 3: { this.Go(Vector3_op_Addition(ad, new Vector3().$new_Single_Single_Single(0.6000000238418579, 2, 0.8999999761581421)), i);
if ((aC || ((this.deep <= 0) && (this.since > 20)))) { this.Turn(0);
}return false;
}
default: { if ((this.since < 7)) { return false;
}this.Turn(0);
return false;
}
}
}
}
  Turn(ao) { { (this.state = ao);
(this.since = 0);
}
}
}
class Vector3 {
  constructor() { this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(M, aE, N) { { (this.x = M);
(this.y = aE);
(this.z = N);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z))));
}
}
}
function BellAir_Press(Z) { { return $f(1 + $f(((0 > Z) ? 0 : Z) / 10));
}
}
function BellDiver_Pace(B) { { return $f(1.25 / $f(1 + $f(9 * B)));
}
}
function BellRope_Weight(m, p, aF) { { let e = Mathf_Clamp01($f(m / 1.899999976158142));
return $f($f($f(2.5999999046325684 + aF) + $f(0.30000001192092896 * $f(1 - e))) - $f(p * e));
}
}
function BellRound_Falls(L, i) { { let Z = (-L.y);
if (((Z > 34.70000076293945) || (BellSea_Wall($f(Z + 0.3499999940395355)) > L.z))) { return L;
}return new Vector3().$new_Single_Single_Single(L.x, $f(L.y - $f(0.8999999761581421 * i)), L.z);
}
}
function BellSea_Lift(b) { let $1, $2, $3; { return $f($f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($1 = $f($f(b - 330) / 150), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))))) * $f($f(0.699999988079071 * $f(Math.sin($f(b * 0.8199999928474426)))) + $f(0.30000001192092896 * $f(Math.sin($f($f(b * 1.309999942779541) + 1.100000023841858))))));
}
}
function BellSea_Out(Z, aG, ao, aH) { let $1, $2, $3, $4, $5, $6; { return $f(($1 = $f($f(Z - aG) / aH), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))) * ($4 = $f($f(ao - Z) / aH), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))));
}
}
function BellSea_Roll(b) { let $1, $2, $3; { return $f($f(0.1599999964237213 * $f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($1 = $f($f(b - 330) / 150), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))))))) * $f(Math.sin($f($f(b * 0.6700000166893005) + 0.4000000059604645))));
}
}
function BellSea_Swell(b) { let $1, $2, $3; { return $f(0.10000000149011612 + $f($f(0.6200000047683716 - 0.10000000149011612) * Mathf_Clamp01(($1 = $f($f(b - 330) / 150), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))))));
}
}
function BellSea_Told(b) { { return Mathf_Clamp01($f($f(b - 270) / 60));
}
}
function BellSea_Wall(Z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27; { if ((Z < 0)) { return (-8);
}let N = $f($f((-0.4000000059604645) + $f(0.25 * $f(Math.sin($f(Z * 0.8999999761581421))))) - $f(0.019999999552965164 * Z));
(N = $f(N + $f(2.200000047683716 * $f(($1 = $f($f(Z - 12.600000381469727) / 0.30000001192092896), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))) * ($4 = $f($f(15 - Z) / 0.30000001192092896), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))))));
(N = $f(N + $f(2.9000000953674316 * $f(($7 = $f($f(Z - 16.399999618530273) / 0.4000000059604645), $8 = Mathf_Clamp01($7), $9 = $f($f($f($f((-2) * $8) * $8) * $8) + $f($f(3 * $8) * $8)), $f($f(1 * $9) + $f(0 * $f(1 - $9)))) * ($10 = $f($f(18.200000762939453 - Z) / 0.4000000059604645), $11 = Mathf_Clamp01($10), $12 = $f($f($f($f((-2) * $11) * $11) * $11) + $f($f(3 * $11) * $11)), $f($f(1 * $12) + $f(0 * $f(1 - $12))))))));
(N = $f(N - $f(1.600000023841858 * $f(($13 = $f($f(Z - 18.200000762939453) / 0.5), $14 = Mathf_Clamp01($13), $15 = $f($f($f($f((-2) * $14) * $14) * $14) + $f($f(3 * $14) * $14)), $f($f(1 * $15) + $f(0 * $f(1 - $15)))) * ($16 = $f($f(21.399999618530273 - Z) / 0.5), $17 = Mathf_Clamp01($16), $18 = $f($f($f($f((-2) * $17) * $17) * $17) + $f($f(3 * $17) * $17)), $f($f(1 * $18) + $f(0 * $f(1 - $18))))))));
(N = $f(N + $f(2.0999999046325684 * $f(($19 = $f($f(Z - 21.399999618530273) / 0.30000001192092896), $20 = Mathf_Clamp01($19), $21 = $f($f($f($f((-2) * $20) * $20) * $20) + $f($f(3 * $20) * $20)), $f($f(1 * $21) + $f(0 * $f(1 - $21)))) * ($22 = $f($f(23.399999618530273 - Z) / 0.30000001192092896), $23 = Mathf_Clamp01($22), $24 = $f($f($f($f((-2) * $23) * $23) * $23) + $f($f(3 * $23) * $23)), $f($f(1 * $24) + $f(0 * $f(1 - $24))))))));
(N = $f(N + $f(2.4000000953674316 * ($25 = $f($f(Z - 33) / 0.30000001192092896), $26 = Mathf_Clamp01($25), $27 = $f($f($f($f((-2) * $26) * $26) * $26) + $f($f(3 * $26) * $26)), $f($f(1 * $27) + $f(0 * $f(1 - $27)))))));
return ((Z >= 35) ? 30 : N);
}
}
function MateAbove_Told(ai) { { return ($at(ai.cord.words, 0) + $at(ai.cord.words, 2) | 0);
}
}
function ReefLamp_Round(b) { { return new Vector3().$new_Single_Single_Single($f(10 + $f(5 * $f(Math.sin($f(b * 0.061000000685453415))))), $f((-30) + $f(1.2000000476837158 * $f(Math.sin($f(b * 0.12999999523162842))))), $f(2 + $f(Math.sin($f(b * 0.09000000357627869)))));
}
}
function Mathf_Abs_Single(aI) { { return Math.abs(aI);
}
}
function Mathf_Clamp_Single_Single_Single(aJ, aK, aL) { { if ((aJ < aK)) { (aJ = aK);
} else { if ((aJ > aL)) { (aJ = aL);
}}return aJ;
}
}
function Mathf_Clamp_Int32_Int32_Int32(aJ, aK, aL) { { if ((aJ < aK)) { (aJ = aK);
} else { if ((aJ > aL)) { (aJ = aL);
}}return aJ;
}
}
function Mathf_Clamp01(aJ) { { if ((aJ < 0)) { return 0;
}if ((aJ > 1)) { return 1;
}return aJ;
}
}
function Mathf_Lerp(aM, an, T) { { return $f(aM + $f($f(an - aM) * Mathf_Clamp01(T)));
}
}
function Mathf_Max_Single_Single(aM, an) { { return ((aM > an) ? aM : an);
}
}
function Mathf_Min_Single_Single(aM, an) { { return ((aM < an) ? aM : an);
}
}
function Mathf_MoveTowards(aN, aO, aP) { { return ((Math.abs($f(aO - aN)) <= aP) ? aO : $f(aN + $f((($f(aO - aN) >= 0) ? 1 : (-1)) * aP)));
}
}
function Mathf_Pow(aI, L) { { return $f(Math.pow(aI, L));
}
}
function Mathf_Sign(aI) { { return ((aI >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(aI) { { return $f(Math.sin(aI));
}
}
function Mathf_SmoothStep(aG, ao, T) { { (T = Mathf_Clamp01(T));
(T = $f($f($f($f((-2) * T) * T) * T) + $f($f(3 * T) * T)));
return $f($f(ao * T) + $f(aG * $f(1 - T)));
}
}
function Vector3_op_Inequality(aQ, aR) { { return !Vector3_op_Equality(aQ, aR);
}
}
function Vector3_op_Multiply_Vector3_Single(aM, W) { { return new Vector3().$new_Single_Single_Single($f(aM.x * W), $f(aM.y * W), $f(aM.z * W));
}
}
function Vector3_op_Addition(aM, an) { { return new Vector3().$new_Single_Single_Single($f(aM.x + an.x), $f(aM.y + an.y), $f(aM.z + an.z));
}
}
function Vector3_op_Subtraction(aM, an) { { return new Vector3().$new_Single_Single_Single($f(aM.x - an.x), $f(aM.y - an.y), $f(aM.z - an.z));
}
}
function Vector3_op_Equality(aQ, aR) { { let aS = $f(aQ.x - aR.x);
let aT = $f(aQ.y - aR.y);
let aU = $f(aQ.z - aR.z);
return ($f($f($f(aS * aS) + $f(aT * aT)) + $f(aU * aU)) < 9.999999439624929E-11);
}
}
export const BellRound$ = { fresh: () => new BellRound() };
export const MateAbove$ = { make: (...a) => new MateAbove().$new(...a), fresh: () => new MateAbove() };
export const MateBelow$ = { make: (...a) => new MateBelow().$new(...a), fresh: () => new MateBelow() };
export const MateBeside$ = { make: (...a) => new MateBeside().$new(...a), fresh: () => new MateBeside() };
export const BellSea$ = { Swell: BellSea_Swell, Told: BellSea_Told, Lift: BellSea_Lift, Roll: BellSea_Roll, Wall: BellSea_Wall };
export const BellAir$ = { fresh: () => new BellAir() };
export const BellRope$ = { fresh: () => new BellRope() };
export const BellDiver$ = { Pace: BellDiver_Pace, fresh: () => new BellDiver() };
export const BellCord$ = { fresh: () => new BellCord() };
export const AirBarrel$ = { fresh: () => new AirBarrel() };
export const Vector3$ = { make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const BellMan$ = { fresh: () => new BellMan() };
export const BellThing$ = { make: (...a) => new BellThing().$new(...a), fresh: () => new BellThing() };
export const ReefLamp$ = { TooMany: 4, Depth: 30, Heeds: 24, HeedsFor: 9, ComesTo: 2.4000000953674316, GoesAt: 0.800000011920929, Waits: 5, PullEvery: 1.5, Shy: 1.7000000476837158, DarkFor: 7, fresh: () => new ReefLamp() };
