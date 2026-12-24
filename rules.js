// The island's own rock and ways, made from StemIsle's C# by tools/stem-page/make.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $back = (a, n, reads) => reads(a, a.length - n);
class IslandShape {
  constructor() { }
}
class StemIsle {
  constructor() { this.beds = 0; this.bite = new Vector2(); this.biteBearing = 0; this.biteWide = 0; this.blocks = []; this.brim = 0; this.cap = new Vector2(); this.crackBearing = 0; this.crackWay = new Vector2(); this.gap = 0; this.half = 0; this.handed = 0; this.high = 0; this.hole = new Vector2(); this.holeTop = 0; this.kind = 0; this.lips = []; this.long_ = new Vector2(); this.low = 0; this.mouth = 0; this.peak = 0; this.pillar = 0; this.pitch = 0; this.reach = 0; this.ribWay = new Vector2(); this.scarpHigh = 0; this.second = new Vector2(); this.seed = 0; this.startAngle = 0; this.stem = 0; this.stretch = 0; this.tallest = new Vector2(); this.thick = 0; this.tilt = 0; this.tiltWay = new Vector2(); this.trail = []; this.turns = 0; this.valleys = []; this.way = []; }
  AddLip(k) { let $1; { let from = $f($f($f(this.biteBearing + 180) + $f($f((k - 1 | 0)) * $f(66 + $f($f(88 - 66) * Mathf_Clamp01(Seeded_Plan(this.seed, (30 + k | 0))))))) + $f(24 * $f(Seeded_Plan(this.seed, (40 + k | 0)) - 0.5)));
let out_ = IslandShape_Compass(from);
let off = $f(this.reach + 6);
{ while ((((off > this.stem) && (this.Inside(Vector2_op_Multiply_Vector2_Single(out_, off)) < 1)))) { (off = $f(off - 1));
}}
this.lips.push(($1 = new StemIsle_Lip(), ($1.at = new Vector3().$new_Single_Single_Single($f(out_.x * off), 0, $f(out_.y * off))), ($1.outward = out_), ($1.wide = $f(5 + $f($f(13 - 5) * Mathf_Clamp01(Seeded_Plan(this.seed, (50 + k | 0)))))), $1));
this.valleys.push(Vector2_op_Multiply_Vector2_Single(out_, off));
let l = $at(this.lips, k).$copy();
(l.at.y = this.Top(Vector2_op_Multiply_Vector2_Single(out_, $f(off - 3))));
$put(this.lips, k, l.$copy());
}
}
  get Bar() { { return Vector2_op_Addition(Vector2_op_Multiply_Vector2_Single(this.crackWay, $f(this.stem + 8)), Vector2_op_Multiply_Vector2_Single(new Vector2().$new((-this.crackWay.y), this.crackWay.x), $f(this.handed * 33)));
}
}
  Bedded(q, y, edge, juts) { let $1, $2, $3, $4, $5, $6, $7; { let level = $f($f($f($f(y + this.beds) + $f(0.029999999329447746 * Vector2_Dot(q, this.long_))) + $f(2.200000047683716 * PeakRock_Noise($f($f(q.x / 130) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(q.y / 130) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 312))) / 11);
let k = $f(Math.floor(level));
let up = $f(level - k);
(edge.v = $f(($1 = $f(1 - up), ((up < $1) ? up : $1)) * 11));
let risen = ((up < 0.5) ? $f(0 + $f($f(0.5 - 0) * Mathf_Clamp01(($2 = $f(up / 0.1599999964237213), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4))))))) : $f(0.5 + $f($f(1 - 0.5) * Mathf_Clamp01(($5 = $f($f(up - 0.8399999737739563) / 0.1599999964237213), $6 = Mathf_Clamp01($5), $7 = $f($f($f($f((-2) * $6) * $6) * $6) + $f($f(3 * $6) * $6)), $f($f(1 * $7) + $f(0 * $f(1 - $7))))))));
(juts.v = $f($f(4.199999809265137 * $f(Seeded_Unit_Int32_Int32_Int32(this.seed, ($i($f(k + 77)) + 500 | 0), 316) - 0.5)) + $f(3.4000000953674316 * PeakRock_Noise($f($f(q.x / 47) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(k * 7.300000190734863), $f($f(q.y / 47) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 313))));
let thin = $f(level * 2.5999999046325684);
let own = $f(Math.floor(thin));
(juts.v = $f(juts.v + $f($f(1.5 * PeakRock_Noise($f($f(q.x / 17) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(own * 5.099999904632568), $f($f(q.y / 17) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 314)) - $f(2.200000047683716 * Mathf_Clamp01($f(1 - $f(6 * Math.abs(PeakRock_Noise($f($f(q.x / 26) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(k * 3), $f($f(q.y / 26) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 315)))))))));
return $f(y + $f($f($f(risen - up) * 11) * 0.8999999761581421));
}
}
  EdgeAlong(way) { { let off = $f(this.brim * 2.4000000953674316);
{ while ((((off > this.stem) && (this.Whole(Vector2_op_Multiply_Vector2_Single(way, off)) < 0)))) { (off = $f(off - 4));
}}
return off;
}
}
  Fall() { let $1, $2, $3; { let out_ = IslandShape_Compass(this.biteBearing);
let aside = new Vector2().$new((-out_.y), out_.x);
{ let k = 0;
for (; (k < 24); (k = (k + 1 | 0))) { let big = $f($f(4.5 + $f($f(21 - 4.5) * Mathf_Clamp01($f(Math.pow(Seeded_Plan(this.seed, (100 + k | 0)), 2.200000047683716))))) * ((k < 2) ? 1.600000023841858 : 1));
let far = $f($f(this.stem + 26) + $f($f($f($f(this.bite.magnitude + $f(0.25 * this.biteWide)) - this.stem) - 26) * $f(Math.sqrt(Seeded_Plan(this.seed, (130 + k | 0))))));
let off = $f($f($f(Seeded_Plan(this.seed, (160 + k | 0)) - 0.5) * 1.7000000476837158) * this.biteWide);
let at = Vector2_op_Addition(Vector2_op_Multiply_Vector2_Single(out_, far), Vector2_op_Multiply_Vector2_Single(aside, off));
let turn = Quaternion_Euler_Single_Single_Single($f(28 * $f(Seeded_Plan(this.seed, (190 + k | 0)) - 0.5)), $f(360 * Seeded_Plan(this.seed, (220 + k | 0))), $f(30 * $f(Seeded_Plan(this.seed, (250 + k | 0)) - 0.5)));
let half_ = new Vector3().$new_Single_Single_Single(big, $f(big * $f(0.44999998807907104 + $f($f(0.800000011920929 - 0.44999998807907104) * Mathf_Clamp01(Seeded_Plan(this.seed, (280 + k | 0)))))), $f(big * $f(0.6000000238418579 + $f($f(1 - 0.6000000238418579) * Mathf_Clamp01(Seeded_Plan(this.seed, (310 + k | 0)))))));
this.blocks.push(($1 = new StemIsle_Block(), ($1.at = new Vector3().$new_Single_Single_Single(at.x, ($2 = $f(this.Land(at) + $f(half_.y * 0.699999988079071)), $3 = $f(half_.y * $f((-0.5) + $f($f(0.3499999940395355 - (-0.5)) * Mathf_Clamp01(Seeded_Plan(this.seed, (340 + k | 0)))))), (($2 > $3) ? $2 : $3)), at.y)), ($1.half = half_), ($1.right = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_right())), ($1.up = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_up())), ($1.ahead = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_forward())), ($1.reach = $f($f(Math.sqrt($f($f($f(half_.x * half_.x) + $f(half_.y * half_.y)) + $f(half_.z * half_.z)))) + 4)), $1));
}
}
let along = Vector2_op_Subtraction(this.Bar, Vector2_op_Multiply_Vector2_Single(this.crackWay, $f(this.stem + 8))).normalized;
this.Stone(Vector2_op_Addition(Vector2_op_Addition(this.Bar, Vector2_op_Multiply_Vector2_Single(along, 15)), Vector2_op_Multiply_Vector2_Single(this.crackWay, 4)), 4.599999904632568, 400);
this.Stone(Vector2_op_Addition(Vector2_op_Addition(this.Bar, Vector2_op_Multiply_Vector2_Single(along, 6)), Vector2_op_Multiply_Vector2_Single(this.crackWay, 7)), 0.949999988079071, 404);
}
}
  Fallen(p) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let most = (-40);
for (let b of this.blocks) { { let to = Vector3_op_Subtraction(p, b.at);
if (($f($f($f(to.x * to.x) + $f(to.y * to.y)) + $f(to.z * to.z)) > $f(b.reach * b.reach))) { (most = ($1 = $f($f(b.reach - 4) - $f(Math.sqrt($f($f($f(to.x * to.x) + $f(to.y * to.y)) + $f(to.z * to.z))))), ((most > $1) ? most : $1)));
continue;
}
let x = $f(b.half.x - ($2 = Vector3_Dot(to, b.right), Math.abs($2)));
let y = $f(b.half.y - ($3 = Vector3_Dot(to, b.up), Math.abs($3)));
let z = $f(b.half.z - ($4 = Vector3_Dot(to, b.ahead), Math.abs($4)));
(most = ($13 = $f($f((-($9 = (-(-($5 = (-x), $6 = (-z), $8 = $f(($7 = $f(3 - Math.abs($f($5 - $6))), (($7 > 0) ? $7 : 0)) / 3), $f((($5 > $6) ? $5 : $6) + $f($f($f($8 * $8) * 3) * 0.25))))), $10 = (-y), $12 = $f(($11 = $f(2 - Math.abs($f($9 - $10))), (($11 > 0) ? $11 : 0)) / 2), $f((($9 > $10) ? $9 : $10) + $f($f($f($12 * $12) * 2) * 0.25)))) + $f(0.8999999761581421 * PeakRock_Noise($f($f(p.x / 7) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 4), $f($f(p.z / 7) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 333))) - $f(0.699999988079071 * Mathf_Clamp01($f(1 - $f(5 * Math.abs(PeakRock_Noise($f($f(p.x / 11) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 9), $f($f(p.z / 11) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 334))))))), ((most > $13) ? most : $13)));
}
}
return most;
}
}
  FloorAt(q, from, least) { { let y = from;
{ while ((((y > least) && (this.Rock_Vector3(new Vector3().$new_Single_Single_Single(q.x, y, q.y)) <= 0)))) { (y = $f(y - 0.5));
}}
if ((y <= least)) { return least;
}let lo = y;
let hi = $f(y + 0.5);
{ let k = 0;
for (; (k < 7); (k = (k + 1 | 0))) { let m = $f(0.5 * $f(lo + hi));
if ((this.Rock_Vector3(new Vector3().$new_Single_Single_Single(q.x, m, q.y)) > 0)) { (lo = m);
} else { (hi = m);
}}
}
return lo;
}
}
  Gone(p) { let $1, $2, $3, $4, $5, $6, $7; { let a = Vector2_Dot(new Vector2().$new(p.x, p.z), this.long_);
let b = $f($f(p.x * this.long_.y) - $f(p.z * this.long_.x));
let gone = 0;
let wide = 31;
let deep = 4.599999904632568;
{ let size = 0;
for (; (size < 3); (size = (size + 1 | 0))) { let u = $f($f(a / wide) + $f(0.3499999940395355 * PeakRock_Noise($f($f(b / $f(wide * 2.0999999046325684)) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(size), $f(0 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 345)));
let row = $f(Math.floor(u));
let v = $f($f($f(b / $f(wide * 0.7200000286102295)) + $f(0.5 * Seeded_Unit_Int32_Int32_Int32(this.seed, ($i($f(row + $f(13 * $f(size)))) + 500 | 0), 316))) + $f(0.30000001192092896 * PeakRock_Noise($f($f(a / $f(wide * 1.7000000476837158)) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(size), $f(3 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 346)));
let along = $f(Math.floor(v));
let joint = ($3 = $f(($1 = $f(u - row), $2 = $f($f(1 - u) + row), (($1 < $2) ? $1 : $2)) * wide), $6 = $f($f(($4 = $f(v - along), $5 = $f($f(1 - v) + along), (($4 < $5) ? $4 : $5)) * wide) * 0.7200000286102295), (($3 < $6) ? $3 : $6));
let fell = Seeded_Unit_Int32_Int32_Int32(((this.seed % 9973 | 0) + size | 0), (Math.imul($i(row), 131) + $i(along) | 0), 347);
(gone = $f(gone + $f($f(deep * ((fell > 0.44999998807907104) ? $f($f(fell - 0.44999998807907104) * 1.7999999523162842) : 0)) + $f($f(0.5 * deep) * Mathf_Clamp01($f(1 - $f(joint / 0.8999999761581421)))))));
($7 = [$f(wide * 0.3799999952316284), $f(deep * 0.41999998688697815)], (wide = $7[0]), (deep = $7[1]));
}
}
return gone;
}
}
  Hole(p) { { let q = Vector2_op_Subtraction(new Vector2().$new(p.x, p.z), this.hole);
let r = q.magnitude;
if (((r > 40) || (p.y < 14))) { return (-40);
}let way = ((r > 0.30000001192092896) ? Vector2_op_Division_Vector2_Single(q, r) : Vector2_get_up());
let flares = $f(7 * Mathf_Clamp01($f($f($f(this.holeTop - 3) - p.y) / 40)));
return $f($f($f($f($f(9 + $f(flares * $f(0.75 + $f(0.5 * PeakRock_Noise($f(way.x + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f(way.y - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 330))))) + $f(1.399999976158142 * PeakRock_Noise($f($f(way.x * 2.200000047683716) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 17), $f($f(way.y * 2.200000047683716) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 331))) - $f(0.8999999761581421 * Mathf_Clamp01($f($f($f(p.y - this.holeTop) + 4) / 3)))) + $f(0.800000011920929 * PeakRock_Noise($f($f(way.x * 2) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f($f(Math.floor($f(p.y / 4.099999904632568))) * 2.700000047683716), $f($f(way.y * 2) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 332))) - r);
}
}
  Inside(q) { let $1, $2, $3, $4; { let whole = this.Whole(q);
let off = Vector2_op_Subtraction(q, this.bite).magnitude;
if ((off > $f(this.biteWide * 1.600000023841858))) { return whole;
}let way = ((off > 0.10000000149011612) ? Vector2_op_Division_Vector2_Single(Vector2_op_Subtraction(q, this.bite), off) : Vector2_get_up());
return (-($1 = (-whole), $2 = (-$f(off - $f(this.biteWide * $f($f(1 + $f(0.1599999964237213 * PeakRock_Noise($f($f(way.x * 2.299999952316284) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 5, $f($f(way.y * 2.299999952316284) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 304))) + $f(0.07000000029802322 * PeakRock_Noise($f($f(way.x * 7) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 6, $f($f(way.y * 7) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 305)))))), $4 = $f(($3 = $f(30 - Math.abs($f($1 - $2))), (($3 > 0) ? $3 : 0)) / 30), $f((($1 > $2) ? $1 : $2) + $f($f($f($4 * $4) * 30) * 0.25))));
}
}
  Land(p) { let $1, $2; { let r = p.magnitude;
let bed = $f($f((-6.5) - $f(($1 = $f($f(r - this.stem) - 70), ((0 > $1) ? 0 : $1)) * 0.054999999701976776)) + $f(1.2999999523162842 * PeakRock_Noise($f($f(p.x / 45) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(p.y / 45) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 335)));
(bed = ((bed > (-34)) ? bed : (-34)));
let off = $f(Vector2_op_Subtraction(p, this.Bar).magnitude + $f(3.5 * PeakRock_Noise($f($f(p.x / 14) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 1, $f($f(p.y / 14) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 336)));
return ($2 = $f($f(22 - off) * 0.11999999731779099), ((bed > $2) ? bed : $2));
}
}
  LedgeAt(q, y) { let $1; { let turn = ($1 = $f($f(this.handed * $f($f(Math.atan2(q.y, q.x)) - this.startAngle)) / 6.2831854820251465), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1));
let n = Mathf_Clamp_Single_Single_Single($f(Math.floor($f($f($f(y - 1.2999999523162842) / this.pitch) - turn))), 0, $f(Math.ceil(this.turns)));
return $f(1.2999999523162842 + $f($f(n + turn) * this.pitch));
}
}
  get Moored() { { return new Vector3().$new_Single_Single_Single($f(this.hole.x + $f(this.crackWay.x * 3)), 0, $f(this.hole.y + $f(this.crackWay.y * 3)));
}
}
  N(x, y, z, salt) { { return PeakRock_Noise($f(x + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), y, $f(z - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), salt);
}
}
  Peak() { let $1; { let most = 0;
{ let x = (-this.reach);
for (; (x <= this.reach); (x = $f(x + 12))) { { let z = (-this.reach);
for (; (z <= this.reach); (z = $f(z + 12))) { if ((this.Inside(new Vector2().$new(x, z)) > 0)) { (most = ($1 = this.Top(new Vector2().$new(x, z)), ((most > $1) ? most : $1)));
}}}
}}
return most;
}
}
  Pillar(p) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { let to = Vector2_op_Subtraction(new Vector2().$new(p.x, p.z), this.second);
let r = to.magnitude;
if (((this.pillar <= 0) || (this.kind === 0))) { return (-40);
}if ((r > $f(34 + $f(30 * this.pillar)))) { return $f($f($f(26 * this.pillar) + 4) - r);
}let way = ((r > 0.5) ? Vector2_op_Division_Vector2_Single(to, r) : Vector2_get_up());
let bend = $f(3 * PeakRock_Noise($f($f(p.y / 30) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f(1 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 319));
let waist = $f(this.low * 0.6200000047683716);
let round = $f($f($f($f(this.pillar * $f(6 + $f(5 * Math.abs(PeakRock_Noise($f($f(way.x * 2) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 60), $f($f(way.y * 2) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 320))))) + $f(bend * 0.30000001192092896)) - $f(3 * ($1 = $f($f(p.y - 1.600000023841858) / 3), $f(Math.exp($f((-$1) * $1)))))) + $f(0.8999999761581421 * PeakRock_Noise($f($f(way.x * 3) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f($f(Math.floor($f(p.y / 4))) * 3.0999999046325684), $f($f(way.y * 3) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 321)));
let stands = $f($f(round + $f($f(11 * this.pillar) * ($2 = Mathf_Clamp01($f(1 - $f(p.y / waist))), $f(Math.pow($2, 1.600000023841858))))) - r);
let hangs = ($4 = $f($f($f(round * 0.800000011920929) + $f($f(26 * this.pillar) * ($3 = Mathf_Clamp01($f($f(p.y - waist) / $f(this.low - waist))), $f(Math.pow($3, 1.899999976158142))))) - r), $5 = $f($f(this.low + $f(0.5 * this.thick)) - p.y), (($4 < $5) ? $4 : $5));
return ($10 = (-($6 = (-stands), $7 = (-$f($f($f(waist - this.gap) - p.y) + $f(1.5 * way.x))), $9 = $f(($8 = $f(5 - Math.abs($f($6 - $7))), (($8 > 0) ? $8 : 0)) / 5), $f((($6 > $7) ? $6 : $7) + $f($f($f($9 * $9) * 5) * 0.25)))), $15 = (-($11 = (-hangs), $12 = (-$f($f(p.y - waist) - this.gap)), $14 = $f(($13 = $f(5 - Math.abs($f($11 - $12))), (($13 > 0) ? $13 : 0)) / 5), $f((($11 > $12) ? $11 : $12) + $f($f($f($14 * $14) * 5) * 0.25)))), (($10 > $15) ? $10 : $15));
}
}
  Plain(p, farther) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let edge, juts; let q = new Vector2().$new(p.x, p.z);
let r = q.magnitude;
if (((p.y > $f(this.peak + 12)) && (this.peak > 0))) { return (-$f(p.y - this.peak));
}let way = ((r > 0.5) ? Vector2_op_Division_Vector2_Single(q, r) : Vector2_get_up());
let level = ($3 = this.Bedded(q, p.y, ($1 = { v: null }), ($2 = { v: null })), (edge = $1.v), (juts = $2.v), $3);
if (farther) { ($4 = [p.y, 0], (level = $4[0]), (juts = $4[1]));
}let inside = ((r > $f(this.reach + 30)) ? $f(this.reach - r) : this.Inside(q));
let roof = this.Roof(q, inside);
let spread = this.SpreadTo(way);
let body = $f($f($f(this.Stem(way, p.y) + $f(juts * 0.75)) + ((level >= $f(roof - 0.009999999776482582)) ? 5000 : $f((-spread) * $f(Math.log($f(1 - $f(((level > 0) ? level : 0) / roof))))))) - r);
let over = $f($f(level - $f(roof * $f(1 - $f(Math.exp($f((-($5 = $f(r - this.stem), ((0 > $5) ? 0 : $5))) / spread)))))) + $f(0.4000000059604645 * juts));
if ((((!farther && (r > $f(this.stem + 8))) && (over > (-1))) && (over < 14))) { (over = $f(over - $f(this.Gone(p) * Mathf_Clamp01($f($f($f(r - this.stem) - 8) / 20)))));
}let under = ((((Math.abs(body) < Math.abs(over)) || (p.y < 2)) || (r < this.stem)) ? body : over);
if ((this.kind === 0)) { let from = Vector2_op_Subtraction(q, this.second);
let away = from.magnitude;
let wide = $f(this.SecondStem(((away > 0.5) ? Vector2_op_Division_Vector2_Single(from, away) : Vector2_get_up()), p.y) + $f(0.75 * juts));
let beside = $f($f(wide + ((level >= $f(roof - 0.009999999776482582)) ? 5000 : $f((-30) * $f(Math.log($f(1 - $f(((level > 0) ? level : 0) / roof))))))) - away);
let above = $f($f(level - $f(roof * $f(1 - $f(Math.exp($f((-($6 = $f(away - wide), ((0 > $6) ? 0 : $6))) / 30)))))) + $f(0.4000000059604645 * juts));
(under = ($7 = ((((Math.abs(beside) < Math.abs(above)) || (p.y < 2)) || (away < wide)) ? beside : above), ((under > $7) ? under : $7)));
}
let rim = ((p.y > $f(this.low * 0.30000001192092896)) ? $f($f($f(inside + $f(1.5 * juts)) + 4) - $f(0.1599999964237213 * ($8 = $f($f($f(this.low + this.thick) + this.Tilted(q)) - p.y), ((0 > $8) ? 0 : $8)))) : under);
let top = (((inside > (-30)) || (p.y > this.low)) ? $f($f(this.Top(q) - p.y) * 0.9300000071525574) : 40);
let all = ($9 = ((under < top) ? under : top), $10 = ((rim < 1000) ? rim : 1000), (($9 < $10) ? $9 : $10));
(all = $f(all + $f($f(0.699999988079071 * PeakRock_Noise($f($f(p.x / 6) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 5), $f($f(p.z / 6) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 318)) * Mathf_Clamp01($f(top / 3)))));
let most = $f(3.0999999046325684 + $f(2 * edge));
return (((!farther && (Math.abs(all) > most)) && (Math.abs(all) < 30)) ? $f(((all >= 0) ? 1 : (-1)) * most) : all);
}
}
  Reach() { let $1; { let most = 0;
{ let k = 0;
for (; (k < 180); (k = (k + 1 | 0))) { (most = ($1 = this.EdgeAlong(IslandShape_Compass($f(2 * $f(k)))), ((most > $1) ? most : $1)));
}}
return $f(most + 10);
}
}
  Rock_Vector3(p) { { return this.Rock_Vector3_Boolean(p, false);
}
}
  Rock_Vector3_Boolean(p, farther) { let $1, $2, $3, $4, $5, $6, $7; { let rock = ($3 = ($1 = this.Plain(p, farther), $2 = this.Pillar(p), (($1 > $2) ? $1 : $2)), $4 = this.Fallen(p), (($3 > $4) ? $3 : $4));
return ($7 = (-($5 = this.Shaft(p), $6 = this.Hole(p), (($5 > $6) ? $5 : $6))), ((rock < $7) ? rock : $7));
}
}
  Roof(q, inside) { let $1, $2, $3, $4, $5, $6, $7; { let slab = $f($f(2.4000000953674316 * PeakRock_Noise($f($f(q.x / 120) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(q.y / 120) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 317)) + 0.5);
let whole = $f(Math.floor(slab));
let broken = $f(whole + ($1 = $f($f($f(slab - whole) - 0.41999998688697815) / 0.1599999964237213), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
return ($6 = $f($f(this.low + this.Tilted(q)) + ($4 = $f($f(10 * broken) + $f(9 * Mathf_Clamp01($f(1 - $f(inside / 60))))), $5 = $f($f(this.thick - 17) - this.Valley(q)), (($4 < $5) ? $4 : $5))), $7 = $f(0.41999998688697815 * this.low), (($6 > $7) ? $6 : $7));
}
}
  Round(way) { { return $f(this.brim * $f($f($f(1 + $f(0.20000000298023224 * PeakRock_Noise($f($f(way.x * 1.7000000476837158) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(way.y * 1.7000000476837158) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 301))) + $f(0.12999999523162842 * PeakRock_Noise($f($f(way.x * 4.099999904632568) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 2, $f($f(way.y * 4.099999904632568) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 302))) + $f(0.029999999329447746 * PeakRock_Noise($f($f(way.x * 10) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 3, $f($f(way.y * 10) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 303))));
}
}
  SecondStem(way, y) { let $1; { return $f($f($f(9 * this.pillar) + $f(9 * $f(Math.abs(PeakRock_Noise($f($f(way.x * 2.200000047683716) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(y / 120), $f($f(way.y * 2.200000047683716) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 351)) - 0.30000001192092896))) - $f(6 * ($1 = $f($f(y - 1.600000023841858) / 3.299999952316284), $f(Math.exp($f((-$1) * $1))))));
}
}
  Shaft(p) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23; { let q = new Vector2().$new(p.x, p.z);
let r = q.magnitude;
if (((r > 20.299999237060547) && (Vector2_Dot(q, this.crackWay) < 0))) { return (-40);
}let way = ((r > 0.30000001192092896) ? Vector2_op_Division_Vector2_Single(q, r) : Vector2_get_up());
let air = (-40);
if ((r < 20.299999237060547)) { let along = Vector2_Dot(q, this.crackWay);
let floor = ((along > 1.5) ? (-4.199999809265137) : $f(1.2999999523162842 + $f($f((-4.199999809265137) - 1.2999999523162842) * Mathf_Clamp01((((-3) !== 1.5) ? Mathf_Clamp01($f($f(along - (-3)) / $f(1.5 - (-3)))) : 0)))));
let tube = ($1 = $f(this.ShaftWide(p.y, way) - r), $2 = $f($f(p.y - floor) - $f(0.25 * PeakRock_Noise($f($f(p.x / 2.5) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(p.z / 2.5) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 324))), (($1 < $2) ? $1 : $2));
let outside = $f(12.300000190734863 + $f(0.6000000238418579 * PeakRock_Noise($f($f(way.x * 4) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 9), $f($f(way.y * 4) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 325)));
let head = $f($f(4.599999904632568 + $f(1.2000000476837158 * PeakRock_Noise($f($f(p.x / 5) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(p.z / 5) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 327))) - $f(0.44999998807907104 * ($3 = $f($f(r - 8.600000381469727) - 1.5), ((0 > $3) ? 0 : $3))));
let uneven = $f(0.07000000029802322 * PeakRock_Noise($f($f(p.x / 1.7000000476837158) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(p.z / 1.7000000476837158) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 326));
(air = tube);
let early = $f(this.handed * $f(($4 = $f($f($f(Math.atan2(q.y, q.x)) - this.startAngle) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($4 - $f($f(Math.floor($f($4 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732));
let up_ = $f($f(p.y - 1.2999999523162842) - $f(0.5 * uneven));
(air = ($12 = ($6 = ($5 = $f(outside - r), (($5 < up_) ? $5 : up_)), $11 = ($7 = $f(4.599999904632568 - up_), $10 = $f(($8 = $f(early + 0.41999998688697815), $9 = $f(0.019999999552965164 - early), (($8 < $9) ? $8 : $9)) * r), (($7 < $10) ? $7 : $10)), (($6 < $11) ? $6 : $11)), ((air > $12) ? air : $12)));
{ let above = 0;
for (; (above < 2); (above = (above + 1 | 0))) { let ledge = $f(this.LedgeAt(q, $f(p.y + $f($f(above) * this.pitch))) + uneven);
let over = $f(p.y - ledge);
if ((ledge < $f(this.mouth + 0.5))) { (air = ($16 = ($14 = ($13 = $f(outside - r), (($13 < over) ? $13 : over)), $15 = $f(head - over), (($14 < $15) ? $14 : $15)), ((air > $16) ? air : $16)));
}}
}
}
let down = Vector2_Dot(q, this.crackWay);
let aside = $f($f(q.x * this.crackWay.y) - $f(q.y * this.crackWay.x));
if ((down > 0)) { let bends = $f(1.100000023841858 * PeakRock_Noise($f($f(down / 16) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 26), $f(0 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 328));
let up = Mathf_Clamp01($f($f(p.y - 5) / 29));
let wide = $f($f($f($f(4.099999904632568 + $f(0.029999999329447746 * down)) * $f(1 - $f(Math.pow(up, 1.5)))) - 0.4000000059604645) + $f(0.699999988079071 * Math.abs(PeakRock_Noise($f($f(down / 5) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(p.y / 8), $f(0 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 329))));
let crack = ($17 = $f(wide - Math.abs($f(aside - bends))), $20 = ($18 = $f(p.y - (-4.199999809265137)), $19 = $f(34 - p.y), (($18 < $19) ? $18 : $19)), (($17 < $20) ? $17 : $20));
if ((r < 15.300000190734863)) { (crack = ($23 = ($21 = $f(11.5 - p.y), $22 = $f($f($f(p.y - 1.2999999523162842) - $f(0.5 * this.pitch)) - 1.399999976158142), (($21 > $22) ? $21 : $22)), ((crack < $23) ? crack : $23)));
}(air = ((air > crack) ? air : crack));
}
return air;
}
}
  ShaftWide(y, way) { { return $f($f(8.600000381469727 + $f(0.8999999761581421 * PeakRock_Noise($f($f(way.x * 2) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(y / 14), $f($f(way.y * 2) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 322))) + $f(0.5 * PeakRock_Noise($f($f(way.x * 5) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(y / 5), $f($f(way.y * 5) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 323)));
}
}
  get Spot() { { let way_ = Vector2_op_Subtraction(this.hole, this.Spot2).normalized;
let at = this.Spot2;
{ let k = 0;
for (; (k < 60); (k = (k + 1 | 0))) { let next = Vector2_op_Addition(at, Vector2_op_Multiply_Vector2_Single(way_, 0.25));
if ((this.FloorAt(next, $f(this.holeTop + 3), (-6)) < $f(this.FloorAt(at, $f(this.holeTop + 3), (-6)) - 0.30000001192092896))) { break;
}(at = next);
}
}
return new Vector3().$new_Single_Single_Single(at.x, this.FloorAt(at, $f(this.holeTop + 3), (-6)), at.y);
}
}
  get Spot2() { { return Vector2_op_Addition(this.hole, Vector2_op_Multiply_Vector2_Single(new Vector2().$new((-this.crackWay.y), this.crackWay.x), 19.5));
}
}
  SpreadTo(way) { let $1, $2; { return $f(46 * $f($f(0.949999988079071 + $f(0.75 * PeakRock_Noise($f($f(way.x * 1.350000023841858) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 4, $f($f(way.y * 1.350000023841858) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 342))) + $f(0.75 * ($2 = $f(($1 = Mathf_Clamp_Single_Single_Single(Vector2_Dot(way, this.ribWay), (-1), 1), $f(Math.acos($1))) / 0.3799999952316284), $f(Math.exp($f((-$2) * $2)))))));
}
}
  Stem(way, y) { let $1; { let ribs = Math.abs(PeakRock_Noise($f($f(way.x * 2.5999999046325684) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(y / 170), $f($f(way.y * 2.5999999046325684) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 310));
let flutes = Math.abs(PeakRock_Noise($f($f(way.x * 7.5) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(y / 120), $f($f(way.y * 7.5) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 311));
let notch = $f(8.5 * ($1 = $f($f(y - 1.600000023841858) / 3.299999952316284), $f(Math.exp($f((-$1) * $1)))));
let foot = $f(9 * Mathf_Clamp01($f($f((-1.5) - y) / 4)));
return $f($f($f($f(this.stem + $f($f(15 * $f(ribs - 0.30000001192092896)) * Mathf_Clamp01($f(1.25 - $f(y / 90))))) + $f(6 * $f(flutes - 0.30000001192092896))) - notch) + foot);
}
}
  $new(seed) { let $1, $2, $3, $4, $5; { (this.seed = seed);
(this.kind = ($1 = $i(Math.floor($f(4 * Seeded_Plan(this.seed, 65)))), ((3 < $1) ? 3 : $1)));
(this.stem = $f(52 + $f($f(86 - 52) * Mathf_Clamp01(Seeded_Plan(this.seed, 1)))));
(this.brim = $f(240 + $f($f(400 - 240) * Mathf_Clamp01(Seeded_Plan(this.seed, 2)))));
(this.stretch = $f(1 + $f($f(1.75 - 1) * Mathf_Clamp01($f(Seeded_Plan(this.seed, 3) * Seeded_Plan(this.seed, 3))))));
(this.low = $f(62 + $f($f(108 - 62) * Mathf_Clamp01(Seeded_Plan(this.seed, 4)))));
(this.thick = $f(32 + $f($f(58 - 32) * Mathf_Clamp01(Seeded_Plan(this.seed, 5)))));
(this.high = $f($f(this.low + this.thick) + ((this.kind === 2) ? 14 : ((this.kind === 3) ? $f(120 + $f($f(165 - 120) * Mathf_Clamp01(Seeded_Plan(this.seed, 6)))) : $f(38 + $f($f(82 - 38) * Mathf_Clamp01(Seeded_Plan(this.seed, 6))))))));
(this.beds = $f(Seeded_Plan(this.seed, 7) * 40));
(this.scarpHigh = ((this.kind === 2) ? 0 : ((this.kind === 3) ? 9 : $f(12 + $f($f(27 - 12) * Mathf_Clamp01(Seeded_Plan(this.seed, 22)))))));
(this.pillar = ((this.kind === 0) ? $f(3.4000000953674316 + $f($f(4.599999904632568 - 3.4000000953674316) * Mathf_Clamp01(Seeded_Plan(this.seed, 25)))) : ((this.kind === 2) ? 0 : $f(0.800000011920929 + $f($f(1.5 - 0.800000011920929) * Mathf_Clamp01(Seeded_Plan(this.seed, 25)))))));
(this.gap = ((this.kind === 0) ? (-14) : 2.5999999046325684));
let turned = $f(Seeded_Plan(this.seed, 8) * 360);
let side = ((Seeded_Plan(this.seed, 9) < 0.5) ? (-1) : 1);
(this.long_ = IslandShape_Compass(turned));
(this.crackBearing = ($2 = $f(turned + $f(side * $f(60 + $f($f(110 - 60) * Mathf_Clamp01(Seeded_Plan(this.seed, 10)))))), Mathf_Clamp_Single_Single_Single($f($2 - $f($f(Math.floor($f($2 / 360))) * 360)), 0, 360)));
(this.biteBearing = ($3 = $f(this.crackBearing + $f(side * $f(72 + $f($f(128 - 72) * Mathf_Clamp01(Seeded_Plan(this.seed, 11)))))), Mathf_Clamp_Single_Single_Single($f($3 - $f($f(Math.floor($f($3 / 360))) * 360)), 0, 360)));
(this.crackWay = IslandShape_Compass(this.crackBearing));
(this.cap = Vector2_op_Multiply_Vector2_Single(IslandShape_Compass($f(this.biteBearing + 180)), $f($f(0.20000000298023224 + $f($f(0.41999998688697815 - 0.20000000298023224) * Mathf_Clamp01(Seeded_Plan(this.seed, 12)))) * this.brim)));
(this.biteWide = $f($f(0.30000001192092896 + $f($f(0.5199999809265137 - 0.30000001192092896) * Mathf_Clamp01(Seeded_Plan(this.seed, 13)))) * this.brim));
let biteWay = IslandShape_Compass(this.biteBearing);
(this.bite = Vector2_op_Multiply_Vector2_Single(biteWay, $f(this.EdgeAlong(biteWay) + $f($f((-0.10000000149011612) + $f($f(0.30000001192092896 - (-0.10000000149011612)) * Mathf_Clamp01(Seeded_Plan(this.seed, 14)))) * this.biteWide))));
(this.tilt = ((this.kind === 2) ? $f(0.15000000596046448 + $f($f(0.20000000298023224 - 0.15000000596046448) * Mathf_Clamp01(Seeded_Plan(this.seed, 19)))) : $f(0.029999999329447746 + $f($f(0.08500000089406967 - 0.029999999329447746) * Mathf_Clamp01(Seeded_Plan(this.seed, 19))))));
(this.tiltWay = IslandShape_Compass($f($f(this.biteBearing + 180) + $f(90 * $f(Seeded_Plan(this.seed, 20) - 0.5)))));
(this.ribWay = IslandShape_Compass($f(this.crackBearing + $f(side * $f(150 + $f($f(210 - 150) * Mathf_Clamp01(Seeded_Plan(this.seed, 21))))))));
(this.bite = Vector2_op_Multiply_Vector2_Single(biteWay, ($4 = this.bite.magnitude, $5 = $f($f(this.stem + 62) + this.biteWide), (($4 > $5) ? $4 : $5))));
(this.tallest = Vector2_op_Addition(this.cap, Vector2_op_Multiply_Vector2_Single(IslandShape_Compass($f($f(this.biteBearing + 180) + $f(150 * $f(Seeded_Plan(this.seed, 15) - 0.5)))), $f($f(0.10000000149011612 + $f($f(0.550000011920929 - 0.10000000149011612) * Mathf_Clamp01(Seeded_Plan(this.seed, 27)))) * this.brim))));
(this.second = Vector2_op_Multiply_Vector2_Single(IslandShape_Compass($f(this.crackBearing - $f(side * $f(48 + $f($f(85 - 48) * Mathf_Clamp01(Seeded_Plan(this.seed, 16))))))), $f(this.stem + $f(62 + $f($f(88 - 62) * Mathf_Clamp01(Seeded_Plan(this.seed, 17)))))));
if ((this.kind === 0)) { let over = IslandShape_Compass($f(this.biteBearing + 180));
let off = $f(this.stem + 60);
{ while ((((off < $f(1.600000023841858 * this.brim)) && (this.Inside(Vector2_op_Multiply_Vector2_Single(over, $f(off + 80))) > 0)))) { (off = $f(off + 5));
}}
(this.second = Vector2_op_Multiply_Vector2_Single(over, off));
}
let out1 = $f(this.stem + $f(38 + $f($f(100 - 38) * Mathf_Clamp01($f(Seeded_Plan(this.seed, 18) * Seeded_Plan(this.seed, 18))))));
{ while ((((out1 > $f(this.stem + 38)) && (this.Inside(Vector2_op_Multiply_Vector2_Single(this.crackWay, out1)) < 45)))) { (out1 = $f(out1 - 4));
}}
(this.hole = Vector2_op_Multiply_Vector2_Single(this.crackWay, out1));
(this.handed = side);
(this.reach = this.Reach());
(this.half = $f($f(Math.ceil($f($f(this.reach + 150) / 8))) * 8));
{ let k = 0;
for (; (k < 3); (k = (k + 1 | 0))) { this.AddLip(k);
}}
(this.mouth = $f($f(this.low + this.thick) + 14));
(this.startAngle = $f(Math.atan2((-this.crackWay.y), (-this.crackWay.x))));
(this.turns = $f($f($round($f($f($f(this.mouth - 1.2999999523162842) / 34) * 2))) / 2));
(this.pitch = $f($f(this.mouth - 1.2999999523162842) / this.turns));
(this.holeTop = this.Top(Vector2_op_Addition(this.hole, Vector2_op_Multiply_Vector2_Single(this.crackWay, 21.600000381469727))));
(this.peak = this.Peak());
this.Fall();
this.Ways();
}
return this; }
  Stone(at, big, k) { let $1; { let turn = Quaternion_Euler_Single_Single_Single($f(18 * $f(Seeded_Plan(this.seed, k) - 0.5)), $f(360 * Seeded_Plan(this.seed, (k + 1 | 0))), $f(14 * $f(Seeded_Plan(this.seed, (k + 2 | 0)) - 0.5)));
let half_ = new Vector3().$new_Single_Single_Single(big, $f(big * 0.800000011920929), $f(big * 0.8999999761581421));
this.blocks.push(($1 = new StemIsle_Block(), ($1.at = new Vector3().$new_Single_Single_Single(at.x, $f(this.Land(at) + $f(half_.y * 0.699999988079071)), at.y)), ($1.half = half_), ($1.right = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_right())), ($1.up = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_up())), ($1.ahead = Quaternion_op_Multiply_Quaternion_Vector3(turn, Vector3_get_forward())), ($1.reach = $f($f(Math.sqrt($f($f($f(half_.x * half_.x) + $f(half_.y * half_.y)) + $f(half_.z * half_.z)))) + 4)), $1));
}
}
  Tilted(q) { let $1, $2, $3; { return $f($f(this.tilt * Vector2_Dot(q, this.tiltWay)) * ($1 = $f($f(q.magnitude - 60) / 90), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
  Top(q) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19; { let inside = this.Inside(q);
let t = Mathf_Clamp01($f(inside / $f(0.550000011920929 * this.brim)));
let climbs = $f(1 - $f($f(1 - t) * $f(1 - t)));
let toward = $f(Vector2_op_Subtraction(q, this.tallest).magnitude / $f(0.6200000047683716 * this.brim));
let scarp = $f($f($f(PeakRock_Noise($f($f(q.x / 150) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 7, $f($f(q.y / 150) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 343) + $f(0.3499999940395355 * PeakRock_Noise($f($f(q.x / 38) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 8, $f($f(q.y / 38) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 344))) + $f(1.350000023841858 * $f(1 - toward))) - 0.4000000059604645);
let up = $f($f(($1 = $f(scarp / 0.09000000357627869), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))) * Mathf_Clamp01($f($f(inside - 14) / 20))) * ($4 = $f($f($f(q.magnitude - this.hole.magnitude) - 24) / 26), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))));
let top = $f($f($f($f($f(this.Tilted(q) + $f(this.scarpHigh * up)) + this.low) + this.thick) + $f($f(0.1599999964237213 * $f($f(this.high - this.low) - this.thick)) * climbs)) + $f($f($f($f($f(this.high - this.low) - this.thick) * ($7 = ((this.kind === 3) ? $f(toward * 2.0999999046325684) : toward), $f(Math.exp($f((-$7) * $7))))) * climbs) * 1.0499999523162842));
if ((this.kind === 3)) { (top = $f(top + $f($f($f(26 * ($8 = $f(toward * 1.7000000476837158), $f(Math.exp($f((-$8) * $8))))) * Math.abs(PeakRock_Noise($f($f(q.x / 60) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 11, $f($f(q.y / 60) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 349))) + $f($f(11 * ($9 = $f(toward * 1.7000000476837158), $f(Math.exp($f((-$9) * $9))))) * PeakRock_Noise($f($f(q.x / 19) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 12, $f($f(q.y / 19) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 350)))));
}(top = $f(top + $f($f($f(t * $f($f(13 * PeakRock_Noise($f($f(q.x / 95) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 0, $f($f(q.y / 95) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 306)) + $f(5 * PeakRock_Noise($f($f(q.x / 34) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 1, $f($f(q.y / 34) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 307)))) - $f(5 * $f(1 - Mathf_Clamp01($f(inside / 22))))) + $f(1.100000023841858 * PeakRock_Noise($f($f(q.x / 9) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 2, $f($f(q.y / 9) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 308)))));
(top = $f(top - this.Valley(q)));
let bowl = ($11 = ($10 = $f(q.magnitude / 46), ((0.41999998688697815 !== 1.5) ? Mathf_Clamp01($f($f($10 - 0.41999998688697815) / $f(1.5 - 0.41999998688697815))) : 0)), $12 = Mathf_Clamp01($11), $13 = $f($f($f($f((-2) * $12) * $12) * $12) + $f($f(3 * $12) * $12)), $f($f(1 * $13) + $f(0 * $f(1 - $13))));
if ((bowl < 1)) { (top = ($15 = $f($f($f($f(this.low + this.thick) + 14) + $f(0.05000000074505806 * ($14 = $f(q.magnitude - 14), ((0 > $14) ? 0 : $14)))) + $f($f(0.3499999940395355 * PeakRock_Noise($f($f(q.x / 8) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 2, $f($f(q.y / 8) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 308)) * Mathf_Clamp01($f($f(q.magnitude - 14) / 8)))), $f($15 + $f($f(top - $15) * Mathf_Clamp01(bowl)))));
}let by = Vector2_op_Subtraction(q, this.hole).magnitude;
if (((by < 60) && (this.holeTop > 0))) { (top = ($16 = $f(this.holeTop + $f(0.30000001192092896 * PeakRock_Noise($f($f(q.x / 7) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), 2, $f($f(q.y / 7) - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 308))), $f($16 + $f($f(top - $16) * Mathf_Clamp01(($17 = ((20 !== 60) ? Mathf_Clamp01($f($f(by - 20) / $f(60 - 20))) : 0), $18 = Mathf_Clamp01($17), $19 = $f($f($f($f((-2) * $18) * $18) * $18) + $f($f(3 * $18) * $18)), $f($f(1 * $19) + $f(0 * $f(1 - $19)))))))));
}return top;
}
}
  U(k) { { return Seeded_Plan(this.seed, k);
}
}
  Under(q) { let $1, $2, $3, $4; { let r = q.magnitude;
let inside = this.Inside(q);
let beside = ((this.kind === 0) ? $f(1 - ($2 = $f((-($1 = $f(Vector2_op_Subtraction(q, this.second).magnitude - $f(9 * this.pillar)), ((0 > $1) ? 0 : $1))) / 30), $f(Math.exp($2)))) : 1);
return $f($f(this.Roof(q, inside) * beside) * $f(1 - ($4 = $f((-($3 = $f(r - this.stem), ((0 > $3) ? 0 : $3))) / this.SpreadTo(((r > 0.5) ? Vector2_op_Division_Vector2_Single(q, r) : Vector2_get_up()))), $f(Math.exp($4)))));
}
}
  Unit(k) { { return Seeded_Unit_Int32_Int32_Int32(this.seed, ($i(k) + 500 | 0), 316);
}
}
  Valley(q) { let $1; { let deep = 0;
{ let k = 0;
for (; (k < this.valleys.length); (k = (k + 1 | 0))) { let v = $at(this.valleys, k);
let m = v.magnitude;
let down = Mathf_Clamp_Single_Single_Single($f(Vector2_Dot(q, v) / m), 0, $f(m + 20));
let aside = Math.abs($f($f($f($f(q.x * v.y) - $f(q.y * v.x)) / m) + $f(14 * PeakRock_Noise($f($f(down / 60) + $f($f((this.seed % 977 | 0)) * 3.700000047683716)), $f(k), $f(0 - $f($f((this.seed % 613 | 0)) * 1.899999976158142)), 309))));
let much = Mathf_Clamp01($f($f($f(down / m) - 0.30000001192092896) / 0.4000000059604645));
let wide = $f(40 + $f($f(13 - 40) * Mathf_Clamp01($f(down / m))));
(deep = $f(deep + $f($f(much * $f(6 + $f($f(6 * down) / m))) * ($1 = $f(aside / wide), $f(Math.exp($f((-$1) * $1)))))));
}
}
return deep;
}
}
  Ways() { let $1, $2, $3; { this.way.push(new Vector3().$new_Single_Single_Single($f(this.crackWay.x * $f(this.stem + 6)), 0, $f(this.crackWay.y * $f(this.stem + 6))));
this.way.push(new Vector3().$new_Single_Single_Single($f(this.crackWay.x * 6), 0, $f(this.crackWay.y * 6)));
this.way.push(new Vector3().$new_Single_Single_Single($f((-this.crackWay.x) * 6), 1.2999999523162842, $f((-this.crackWay.y) * 6)));
let steps = $i(Math.ceil($f(this.turns * 40)));
{ let k = 0;
for (; (k <= steps); (k = (k + 1 | 0))) { let t = $f($f(this.turns * $f(k)) / $f(steps));
let a = $f(this.startAngle + $f($f(this.handed * t) * 6.2831854820251465));
let off = 10.635000228881836;
this.way.push(new Vector3().$new_Single_Single_Single($f($f(Math.cos(a)) * off), $f(1.2999999523162842 + $f(t * this.pitch)), $f($f(Math.sin(a)) * off)));
}
}
let from = new Vector2().$new($back(this.way, 1, $at).x, $back(this.way, 1, $at).z);
let outOf = from.normalized;
this.trail.push(from);
this.trail.push(Vector2_op_Multiply_Vector2_Single(outOf, 21.299999237060547));
let spot = this.Spot2;
let a0 = $f(Math.atan2(outOf.y, outOf.x));
let a1 = $f(Math.atan2(spot.y, spot.x));
let by = $f(($1 = $f($f(a1 - a0) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
{ let k = 1;
for (; (k <= 10); (k = (k + 1 | 0))) { let t = $f($f(k) / 10);
let a = $f(a0 + $f(by * t));
let off = ($2 = spot.magnitude, $3 = $f(t * t), $f(21.299999237060547 + $f($f($2 - 21.299999237060547) * Mathf_Clamp01($3))));
this.trail.push(Vector2_op_Multiply_Vector2_Single(new Vector2().$new($f(Math.cos(a)), $f(Math.sin(a))), off));
}
}
}
}
  Whole(q) { { let to = Vector2_op_Subtraction(q, this.cap);
let along = $f(Vector2_Dot(to, this.long_) / this.stretch);
let across = $f($f($f(to.x * this.long_.y) - $f(to.y * this.long_.x)) * $f(Math.sqrt(this.stretch)));
let far = $f(Math.sqrt($f($f(along * along) + $f(across * across))));
if ((far < 1)) { return this.brim;
}return $f($f(this.Round(new Vector2().$new($f(along / far), $f(across / far))) - far) * 0.9200000166893005);
}
}
}
class StemIsle_Block {
  constructor() { this.ahead = new Vector3(); this.at = new Vector3(); this.half = new Vector3(); this.reach = 0; this.right = new Vector3(); this.up = new Vector3(); }
  $copy() { const o = new StemIsle_Block(); o.ahead = $copy(this.ahead); o.at = $copy(this.at); o.half = $copy(this.half); o.reach = this.reach; o.right = $copy(this.right); o.up = $copy(this.up); return o; }
  $set(o) { this.ahead = $copy(o.ahead); this.at = $copy(o.at); this.half = $copy(o.half); this.reach = o.reach; this.right = $copy(o.right); this.up = $copy(o.up); }
}
class StemIsle_Lip {
  constructor() { this.at = new Vector3(); this.outward = new Vector2(); this.wide = 0; }
  $copy() { const o = new StemIsle_Lip(); o.at = $copy(this.at); o.outward = $copy(this.outward); o.wide = this.wide; return o; }
  $set(o) { this.at = $copy(o.at); this.outward = $copy(o.outward); this.wide = o.wide; }
}
class Quaternion {
  constructor() { this.w = 0; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Quaternion(); o.w = this.w; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(x, y, z, w) { { (this.x = x);
(this.y = y);
(this.z = z);
(this.w = w);
}
return this; }
}
class Vector2 {
  constructor() { this.x = 0; this.y = 0; }
  $copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
  $set(o) { this.x = o.x; this.y = o.y; }
  Normalize() { { let mag = this.magnitude;
if ((mag > 9.999999747378752E-06)) { this.$set(Vector2_op_Division_Vector2_Single(this.$copy(), mag));
} else { this.$set(Vector2_get_zero());
}}
}
  $new(x, y) { { (this.x = x);
(this.y = y);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f(this.x * this.x) + $f(this.y * this.y))));
}
}
  get normalized() { { let v = new Vector2().$new(this.x, this.y);
v.Normalize();
return v;
}
}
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
  get magnitude() { { return $f(Math.sqrt($f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z))));
}
}
  get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
function IslandShape_Compass(bearing) { { return new Vector2().$new($f(Math.sin($f(bearing * 0.01745329238474369))), $f(Math.cos($f(bearing * 0.01745329238474369))));
}
}
function PeakRock_Hash(x, y, z, salt) { { { let h = ((((Math.imul(x, 374761393) + Math.imul(y, 668265263) | 0) + Math.imul(z, 1274126177) | 0) + Math.imul(salt, 974634777) | 0) >>> 0);
(h = (Math.imul(((h ^ (h >>> 13)) >>> 0), 1274126177) >>> 0));
(h = (Math.imul(((h ^ (h >>> 16)) >>> 0), 2246822519) >>> 0));
return $f($f($f(((((h ^ (h >>> 15)) >>> 0) & 16777215) >>> 0)) / 8388607.5) - 1);
}
}
}
function PeakRock_Noise(x, y, z, salt) { let $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { const Row = (b, c) => { let $1, $2; { return ($1 = PeakRock_Hash(i, b, c, salt), $2 = PeakRock_Hash((i + 1 | 0), b, c, salt), $f($1 + $f($f($2 - $1) * Mathf_Clamp01(u))));
}
};
let i = $i(Math.floor(x));
let j = $i(Math.floor(y));
let k = $i(Math.floor(z));
let u = ($3 = $f(x - $f(i)), $4 = Mathf_Clamp01($3), $f($f($4 * $4) * $f(3 - $f(2 * $4))));
let v = ($5 = $f(y - $f(j)), $6 = Mathf_Clamp01($5), $f($f($6 * $6) * $f(3 - $f(2 * $6))));
let w = ($7 = $f(z - $f(k)), $8 = Mathf_Clamp01($7), $f($f($8 * $8) * $f(3 - $f(2 * $8))));
return ($11 = ($9 = Row(j, k), $10 = Row((j + 1 | 0), k), $f($9 + $f($f($10 - $9) * Mathf_Clamp01(v)))), $14 = ($12 = Row(j, (k + 1 | 0)), $13 = Row((j + 1 | 0), (k + 1 | 0)), $f($12 + $f($f($13 - $12) * Mathf_Clamp01(v)))), $f($11 + $f($f($14 - $11) * Mathf_Clamp01(w))));
}
}
function PeakRock_Smooth(v) { { (v = Mathf_Clamp01(v));
return $f($f(v * v) * $f(3 - $f(2 * v)));
}
}
function Seeded_Finish(h) { { { (h = ((h ^ (h >>> 15)) >>> 0));
(h = (Math.imul(h, 739982445) >>> 0));
(h = ((h ^ (h >>> 12)) >>> 0));
(h = (Math.imul(h, 695872825) >>> 0));
(h = ((h ^ (h >>> 15)) >>> 0));
return Seeded_Fraction(h);
}
}
}
function Seeded_Fraction(h) { { return $f($f((((h & 16777215) >>> 0) | 0)) / 16777216);
}
}
function Seeded_Light(h) { { { (h = ((h ^ (h >>> 15)) >>> 0));
(h = (Math.imul(h, 2246822519) >>> 0));
(h = ((h ^ (h >>> 13)) >>> 0));
return Seeded_Fraction(h);
}
}
}
function Seeded_Plan(seed, i) { { { return Seeded_Light((((Math.imul((seed >>> 0), 668265263) >>> 0) ^ (Math.imul(((i + 1 | 0) >>> 0), 374761393) >>> 0)) >>> 0));
}
}
}
function Seeded_Unit_Int32_Int32_Int32(seed, i, k) { { { return Seeded_Finish((((((Math.imul((seed >>> 0), 2654435761) >>> 0) ^ (Math.imul(((i + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0) ^ (Math.imul(((k + 1 | 0) >>> 0), 3266489917) >>> 0)) >>> 0));
}
}
}
function StemIsle_Bump(x) { { return $f(Math.exp($f((-x) * x)));
}
}
function StemIsle_Cut(a, b, over) { let $1, $2, $3, $4; { return (-($1 = (-a), $2 = (-b), $4 = $f(($3 = $f(over - Math.abs($f($1 - $2))), (($3 > 0) ? $3 : 0)) / over), $f((($1 > $2) ? $1 : $2) + $f($f($f($4 * $4) * over) * 0.25))));
}
}
function StemIsle_Joined(a, b, over) { let $1; { let t = $f(($1 = $f(over - Math.abs($f(a - b))), (($1 > 0) ? $1 : 0)) / over);
return $f(((a > b) ? a : b) + $f($f($f(t * t) * over) * 0.25));
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
}
}
function Mathf_Acos(f) { { return $f(Math.acos(f));
}
}
function Mathf_Atan2(y, x) { { return $f(Math.atan2(y, x));
}
}
function Mathf_Ceil(f) { { return $f(Math.ceil(f));
}
}
function Mathf_CeilToInt(f) { { return $i(Math.ceil(f));
}
}
function Mathf_Clamp_Single_Single_Single(value, min, max) { { if ((value < min)) { (value = min);
} else { if ((value > max)) { (value = max);
}}return value;
}
}
function Mathf_Clamp01(value) { { if ((value < 0)) { return 0;
}if ((value > 1)) { return 1;
}return value;
}
}
function Mathf_Cos(f) { { return $f(Math.cos(f));
}
}
function Mathf_Exp(power) { { return $f(Math.exp(power));
}
}
function Mathf_Floor(f) { { return $f(Math.floor(f));
}
}
function Mathf_FloorToInt(f) { { return $i(Math.floor(f));
}
}
function Mathf_InverseLerp(a, b, value) { { return ((a !== b) ? Mathf_Clamp01($f($f(value - a) / $f(b - a))) : 0);
}
}
function Mathf_Lerp(a, b, t) { { return $f(a + $f($f(b - a) * Mathf_Clamp01(t)));
}
}
function Mathf_Log_Single(f) { { return $f(Math.log(f));
}
}
function Mathf_Max_Single_Single(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Min_Single_Single(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_Min_Int32_Int32(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_Pow(f, p) { { return $f(Math.pow(f, p));
}
}
function Mathf_Repeat(t, length) { { return Mathf_Clamp_Single_Single_Single($f(t - $f($f(Math.floor($f(t / length))) * length)), 0, length);
}
}
function Mathf_Round(f) { { return $f($round(f));
}
}
function Mathf_Sign(f) { { return ((f >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(f) { { return $f(Math.sin(f));
}
}
function Mathf_SmoothStep(from, to, t) { { (t = Mathf_Clamp01(t));
(t = $f($f($f($f((-2) * t) * t) * t) + $f($f(3 * t) * t)));
return $f($f(to * t) + $f(from * $f(1 - t)));
}
}
function Mathf_Sqrt(f) { { return $f(Math.sqrt(f));
}
}
function Quaternion_Euler_Single_Single_Single(x, y, z) { { let hx = $f($f(x * 0.01745329238474369) * 0.5);
let hy = $f($f(y * 0.01745329238474369) * 0.5);
let hz = $f($f(z * 0.01745329238474369) * 0.5);
let sx = $f(Math.sin(hx));
let cx = $f(Math.cos(hx));
let sy = $f(Math.sin(hy));
let cy = $f(Math.cos(hy));
let sz = $f(Math.sin(hz));
let cz = $f(Math.cos(hz));
return new Quaternion().$new($f($f($f(cy * sx) * cz) + $f($f(sy * cx) * sz)), $f($f($f(sy * cx) * cz) - $f($f(cy * sx) * sz)), $f($f($f(cy * cx) * sz) - $f($f(sy * sx) * cz)), $f($f($f(cy * cx) * cz) + $f($f(sy * sx) * sz)));
}
}
function Quaternion_op_Multiply_Quaternion_Vector3(rotation, point) { { let x = $f(rotation.x * 2);
let y = $f(rotation.y * 2);
let z = $f(rotation.z * 2);
let xx = $f(rotation.x * x);
let yy = $f(rotation.y * y);
let zz = $f(rotation.z * z);
let xy = $f(rotation.x * y);
let xz = $f(rotation.x * z);
let yz = $f(rotation.y * z);
let wx = $f(rotation.w * x);
let wy = $f(rotation.w * y);
let wz = $f(rotation.w * z);
return new Vector3().$new_Single_Single_Single($f($f($f($f(1 - $f(yy + zz)) * point.x) + $f($f(xy - wz) * point.y)) + $f($f(xz + wy) * point.z)), $f($f($f($f(xy + wz) * point.x) + $f($f(1 - $f(xx + zz)) * point.y)) + $f($f(yz - wx) * point.z)), $f($f($f($f(xz - wy) * point.x) + $f($f(yz + wx) * point.y)) + $f($f(1 - $f(xx + yy)) * point.z)));
}
}
function Vector2_Dot(lhs, rhs) { { return $f($f(lhs.x * rhs.x) + $f(lhs.y * rhs.y));
}
}
function Vector2_op_Multiply_Vector2_Single(a, d) { { return new Vector2().$new($f(a.x * d), $f(a.y * d));
}
}
function Vector2_op_Addition(a, b) { { return new Vector2().$new($f(a.x + b.x), $f(a.y + b.y));
}
}
function Vector2_op_Subtraction(a, b) { { return new Vector2().$new($f(a.x - b.x), $f(a.y - b.y));
}
}
function Vector2_op_Division_Vector2_Single(a, d) { { return new Vector2().$new($f(a.x / d), $f(a.y / d));
}
}
function Vector2_get_up() { { return new Vector2().$new(0, 1);
}
}
function Vector2_get_zero() { { return new Vector2().$new(0, 0);
}
}
function Vector3_Dot(lhs, rhs) { { return $f($f($f(lhs.x * rhs.x) + $f(lhs.y * rhs.y)) + $f(lhs.z * rhs.z));
}
}
function Vector3_get_forward() { { return new Vector3().$new_Single_Single_Single(0, 0, 1);
}
}
function Vector3_op_Subtraction(a, b) { { return new Vector3().$new_Single_Single_Single($f(a.x - b.x), $f(a.y - b.y), $f(a.z - b.z));
}
}
function Vector3_get_right() { { return new Vector3().$new_Single_Single_Single(1, 0, 0);
}
}
function Vector3_get_up() { { return new Vector3().$new_Single_Single_Single(0, 1, 0);
}
}
export const StemIsle$ = { make: (...a) => new StemIsle().$new(...a), fresh: () => new StemIsle() };
export const IslandShape$ = { BeachRise: 0.054999999701976776, BeachTop: 0.3499999940395355, LandFloor: 0.25, GapWidth: 28, LakeBelow: 0.6000000238418579, BeachDeep: 34, CliffDeep: 60, ShoreShelf: 70, OpenSlope: 0.15000000596046448, BayDeep: 560, BayDeepOfRadius: 0.3199999928474426, BayAcross: 560, CoveDeep: 90, CoveAcross: 190, ValleyGrain: 3, BeachesReach: 90, LowCliff: 13, LowCliffTimes: 3, LowCliffDeep: 240, MiddleWithin: 80, MiddleSpread: 120, MiddleStep: 2, BeachReadUnder: 3.5999999046325684, BeachReadOver: (-4), SiteShore: 0.009999999776482582, KeepDrop: 400, KeepFade: 40, CutFade: 60, CutBend: 80, CutBendEvery: 160, SeaFlatFrom: 260, SeaFlatDeep: 30, GentlestSlope: 0.029999999329447746, BeachBelow: 2.5999999046325684, BeachFrom: 0.30000001192092896, BankLooksBehind: 60, BankStep: 2, CliffSlope: 0.8999999761581421, SandPerBeach: 3, NoSand: (-1), Compass: IslandShape_Compass, fresh: () => new IslandShape() };
export const StemIsle_Block$ = { fresh: () => new StemIsle_Block() };
export const StemIsle_Lip$ = { fresh: () => new StemIsle_Lip() };
export const Quaternion$ = { Euler_Single_Single_Single: Quaternion_Euler_Single_Single_Single, make: (...a) => new Quaternion().$new(...a), fresh: () => new Quaternion() };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), Dot: Vector2_Dot, get up() { return Vector2_get_up(); }, get zero() { return Vector2_get_zero(); }, fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), Dot: Vector3_Dot, get right() { return Vector3_get_right(); }, get up() { return Vector3_get_up(); }, get forward() { return Vector3_get_forward(); }, fresh: () => new Vector3() };
export const $classes = { IslandShape, StemIsle, StemIsle_Block, StemIsle_Lip, Quaternion, Vector2, Vector3 };
