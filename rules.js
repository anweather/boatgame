// The lidded lamp's rules, made from the game's C# by tools/lamp-page/make.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
class Air {
  constructor() { this.clear = 0; this.colour = new Color(); this.depth = 0; this.fog = 0; this.look = 0; this.murk = 0; this.nearClear = 0; this.reach = 0; this.under = false; this.underDensity = 0; this.underFades = 0; this.weather = 0; }
  $copy() { const o = new Air(); o.clear = this.clear; o.colour = $copy(this.colour); o.depth = this.depth; o.fog = this.fog; o.look = this.look; o.murk = this.murk; o.nearClear = this.nearClear; o.reach = this.reach; o.under = this.under; o.underDensity = this.underDensity; o.underFades = this.underFades; o.weather = this.weather; return o; }
  $set(o) { this.clear = o.clear; this.colour = $copy(o.colour); this.depth = o.depth; this.fog = o.fog; this.look = o.look; this.murk = o.murk; this.nearClear = o.nearClear; this.reach = o.reach; this.under = o.under; this.underDensity = o.underDensity; this.underFades = o.underFades; this.weather = o.weather; }
  get Extra() { { return Air_Beyond(this.Felt, this.clear);
}
}
  get Felt() { { return Mathf_Max_Single_Single(this.weather, this.fog);
}
}
  get Gaussian() { { return (this.under ? this.underDensity : this.Extra);
}
}
  get Linear() { { return (this.under ? this.underFades : $f(1 / this.reach));
}
}
  Seen(dist) { { let thick = $f(Mathf_Max_Single_Single($f(dist - (this.under ? 0 : this.nearClear)), 0) * this.Gaussian);
return $f(Mathf_Exp($f((-dist) * this.Linear)) * Mathf_Exp($f((-thick) * thick)));
}
}
}
class LampLid_State {
  constructor() { this.held = false; this.open = 0; this.rests = false; this.since = 0; this.up = false; }
  $copy() { const o = new LampLid_State(); o.held = this.held; o.open = this.open; o.rests = this.rests; o.since = this.since; o.up = this.up; return o; }
  $set(o) { this.held = o.held; this.open = o.open; this.rests = o.rests; this.since = o.since; this.up = o.up; }
  get Shows() { { return (this.open > 0.5);
}
}
}
class PartsMesh_Piece {
  constructor() { this.normals = []; this.triangles = []; this.uvs = []; this.vertices = []; }
  Quad(a, b, c, d, na, nb, nc, nd, width, height) { { let i = this.vertices.length;
this.vertices.push(a);
this.vertices.push(b);
this.vertices.push(c);
this.vertices.push(d);
this.normals.push(na);
this.normals.push(nb);
this.normals.push(nc);
this.normals.push(nd);
this.uvs.push(new Vector2().$new(0, 0));
this.uvs.push(new Vector2().$new(width, 0));
this.uvs.push(new Vector2().$new(width, height));
this.uvs.push(new Vector2().$new(0, height));
this.Triangle(i, (i + 1 | 0), (i + 2 | 0), Vector3_op_Addition(Vector3_op_Addition(na, nb), nc));
this.Triangle(i, (i + 2 | 0), (i + 3 | 0), Vector3_op_Addition(Vector3_op_Addition(na, nc), nd));
}
}
  Triangle(a, b, c, facing) { { let turned = (Vector3_Dot(Vector3_Cross(Vector3_op_Subtraction($at(this.vertices, b), $at(this.vertices, a)), Vector3_op_Subtraction($at(this.vertices, c), $at(this.vertices, a))), facing) < 0);
this.triangles.push(a);
this.triangles.push((turned ? c : b));
this.triangles.push((turned ? b : c));
}
}
}
class Color {
  constructor() { this.a = 0; this.b = 0; this.g = 0; this.r = 0; }
  $copy() { const o = new Color(); o.a = this.a; o.b = this.b; o.g = this.g; o.r = this.r; return o; }
  $set(o) { this.a = o.a; this.b = o.b; this.g = o.g; this.r = o.r; }
  $new_Single_Single_Single(r, g, b) { { (this.r = r);
(this.g = g);
(this.b = b);
(this.a = 1);
}
return this; }
  $new_Single_Single_Single_Single(r, g, b, a) { { (this.r = r);
(this.g = g);
(this.b = b);
(this.a = a);
}
return this; }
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
if ((mag > 9.999999747378752E-06)) { this.$set(Vector2_op_Division_Vector2_Single($copy(this), mag));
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
  get normalized() { { return Vector3_Normalize_Vector3(this);
}
}
  get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
class WinkAnswer_State {
  constructor() { this.answers = 0; this.saw = false; this.since = 0; this.spoilt = false; this.usual = false; this.winks = 0; }
  $copy() { const o = new WinkAnswer_State(); o.answers = this.answers; o.saw = this.saw; o.since = this.since; o.spoilt = this.spoilt; o.usual = this.usual; o.winks = this.winks; return o; }
  $set(o) { this.answers = o.answers; this.saw = o.saw; this.since = o.since; this.spoilt = o.spoilt; this.usual = o.usual; this.winks = o.winks; }
}
class WinkLine {
  constructor() { this.Behind = 0.25; this.Open = false; this.coming = []; this.last = (-Infinity); this.looked = NaN; this.turns = []; }
  Hear(at, open, now) { { if ((at < this.last)) { return;
}let late = (now - at);
if ((late > this.Behind)) { (this.Behind = ((late < 2) ? late : 2));
}(this.last = at);
this.coming.push(at);
this.turns.push(open);
}
}
  Quieted(now) { { return ((this.coming.length === 0) && ((now - this.last) > (2 + this.Behind)));
}
}
  Rests(open, now) { { if (this.Quieted(now)) { (this.Open = open);
}}
}
  Shown(now) { { { while ((((this.coming.length > 0) && (($at(this.coming, 0) + this.Behind) <= now)))) { (this.Open = $at(this.turns, 0));
$removeAt(this.coming, 0);
$removeAt(this.turns, 0);
}
}
if (((((this.coming.length === 0) && ((now - this.last) > 2)) && (this.Behind > 0.25)) && !Number.isNaN(this.looked))) { let back = (this.Behind - ((now - this.looked) * 0.5));
(this.Behind = ((back > 0.25) ? back : 0.25));
}
(this.looked = now);
return this.Open;
}
}
  $new(open) { { (this.Open = open);
}
return this; }
}
function Air_Beyond(thick, clear) { { return Mathf_Sqrt(Mathf_Max_Single_Single(0, $f($f(thick * thick) - $f(clear * clear))));
}
}
function Air_Grey(c) { { let l = $f($f($f(0.2125999927520752 * c.r) + $f(0.7152000069618225 * c.g)) + $f(0.0722000002861023 * c.b));
return new Color().$new_Single_Single_Single($f(l * 0.9800000190734863), l, $f(l * 1.0199999809265137));
}
}
function Air_Of(clear, dark, rainSheet, humidity, fog, look, depth, murk, colour) { let $1; { return ($1 = new Air(), ($1.clear = clear), ($1.weather = Air_Thickened(clear, dark, rainSheet)), ($1.fog = fog), ($1.look = look), ($1.depth = depth), ($1.reach = Air_ReachIn(humidity)), ($1.murk = murk), ($1.colour = Color_Lerp(colour, Air_Grey(colour), look)), $1);
}
}
function Air_ReachIn(humidity) { { return Mathf_Lerp(60000, 18000, Mathf_SmoothStep(0, 1, Mathf_InverseLerp(0.20000000298023224, 0.8999999761581421, humidity)));
}
}
function Air_Thickened(clear, dark, rainSheet) { { let t = Air_Thickening(dark, rainSheet);
return $f(clear * Mathf_Sqrt($f(1 + $f($f($f(t * t) - 1) / 4))));
}
}
function Air_Thickening(dark, rainSheet) { { return Mathf_Lerp(1, 4, Mathf_Max_Single_Single(dark, $f(rainSheet * 0.699999988079071)));
}
}
function LampLid_Begin(open) { let $1; { return ($1 = new LampLid_State(), ($1.open = (open ? 1 : 0)), ($1.rests = open), ($1.up = open), ($1.since = 0.10000000149011612), $1);
}
}
function LampLid_LooksAt(eye, look, lamp) { { return (Vector3_Angle(look, Vector3_op_Subtraction(lamp, eye)) < 32);
}
}
function LampLid_Step(was, hand, looksAtIt, dt) { { let next = $copy(was);
(next.since = $f(was.since + dt));
if ((hand && !was.held)) { (next.held = true);
(next.up = !was.rests);
(next.since = 0);
if (looksAtIt) { (next.rests = next.up);
}}
 else { if (((!hand && was.held) && (next.since >= 0.10000000149011612))) { (next.held = false);
(next.up = next.rests);
}
}(next.open = Mathf_MoveTowards(was.open, (next.up ? 1 : 0), $f(dt / 0.05999999865889549)));
return next;
}
}
function LampSeen_Bright(reaches, needs) { { return Mathf_Lerp(0.699999988079071, 1, LampSeen_Over(reaches, needs));
}
}
function LampSeen_Clear(eyeHigh, lampHigh, metres, worldRadius, crest) { { return (LampSeen_LowestLine(eyeHigh, lampHigh, metres, worldRadius) > crest);
}
}
function LampSeen_HowFar(candles, air, needs) { { let near = 1;
let far = 6000;
if ((LampSeen_Reaches(candles, far, air) >= needs)) { return far;
}{ let i = 0;
for (; (i < 40); (i = (i + 1 | 0))) { let middle = $f($f(near + far) * 0.5);
if ((LampSeen_Reaches(candles, middle, air) >= needs)) { (near = middle);
} else { (far = middle);
}}
}
return near;
}
}
function LampSeen_LowestLine(eyeHigh, lampHigh, metres, worldRadius) { { if ((metres <= 0)) { return Mathf_Min_Single_Single(eyeHigh, lampHigh);
}let bend = $f($f(metres * metres) / $f(2 * worldRadius));
if ((bend <= 0)) { return Mathf_Min_Single_Single(eyeHigh, lampHigh);
}let t = Mathf_Clamp01($f(0.5 - $f($f(lampHigh - eyeHigh) / $f(2 * bend))));
return $f($f(eyeHigh + $f($f(lampHigh - eyeHigh) * t)) - $f($f(bend * t) * $f(1 - t)));
}
}
function LampSeen_Needs(daylight, moon, ownLampOpen) { { let dark = $f($f(2.0000000233721948E-07 * Mathf_Lerp(1, 3, Mathf_Clamp01(moon))) * (ownLampOpen ? 4 : 1));
return $f(dark * Mathf_Pow(5000, Mathf_Clamp01(daylight)));
}
}
function LampSeen_Over(reaches, needs) { { return Mathf_Clamp01($f(Mathf_Log10(Mathf_Max_Single_Single($f(reaches / Mathf_Max_Single_Single(needs, 9.999999960041972E-13)), 1)) / Mathf_Log10(1000)));
}
}
function LampSeen_Pixels(reaches, needs) { { return Mathf_Lerp(1.600000023841858, 2.799999952316284, LampSeen_Over(reaches, needs));
}
}
function LampSeen_Reaches(candles, metres, air) { { let d = Mathf_Max_Single_Single(metres, 1);
return $f($f(candles * air.Seen(d)) / $f(d * d));
}
}
function LampSeen_Sees(was, reaches, needs) { { return (reaches >= $f(needs * (was ? 0.800000011920929 : 1)));
}
}
function LidLampShape_At(way, point) { { return new Vector3().$new_Single_Single_Single($f(way.x * point.x), point.y, $f(way.z * point.x));
}
}
function LidLampShape_Clay() { { let p = new PartsMesh_Piece();
LidLampShape_Turned(p, LidLampShape_Foot, false);
LidLampShape_Turned(p, LidLampShape_Cap, false);
{ let i = 0;
for (; (i < 4); (i = (i + 1 | 0))) { let a = $f(3.1415927410125732 * $f(0.25 + $f(0.5 * $f(i))));
let way = new Vector3().$new_Single_Single_Single(Mathf_Cos(a), 0, Mathf_Sin(a));
LidLampShape_Rod(p, Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(way, 0.07100000232458115), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), (-0.07500000298023224))), Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(way, 0.07100000232458115), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.054999999701976776)), 0.004999999888241291);
}
}
{ let i = 0;
for (; (i < 10); (i = (i + 1 | 0))) { LidLampShape_Rod(p, LidLampShape_RingPoint(i, 10), LidLampShape_RingPoint((i + 1 | 0), 10), 0.004999999888241291);
}}
return p;
}
}
function LidLampShape_Hood() { { let p = new PartsMesh_Piece();
LidLampShape_Turned(p, LidLampShape_Lid, true);
LidLampShape_Rod(p, new Vector3().$new_Single_Single_Single((-0.012000000104308128), 0.07000000029802322, 0.07900000363588333), new Vector3().$new_Single_Single_Single((-0.012000000104308128), 0.07800000160932541, 0.10900000482797623), 0.006000000052154064);
LidLampShape_Rod(p, new Vector3().$new_Single_Single_Single(0.012000000104308128, 0.07000000029802322, 0.07900000363588333), new Vector3().$new_Single_Single_Single(0.012000000104308128, 0.07800000160932541, 0.10900000482797623), 0.006000000052154064);
LidLampShape_Rod(p, new Vector3().$new_Single_Single_Single((-0.014000000432133675), 0.07800000160932541, 0.10900000482797623), new Vector3().$new_Single_Single_Single(0.014000000432133675, 0.07800000160932541, 0.10900000482797623), 0.007000000216066837);
return p;
}
}
function LidLampShape_LidAt(open) { { return Vector3_op_Subtraction(LidLampShape_Pin, Quaternion_op_Multiply_Quaternion_Vector3(LidLampShape_LidTurn(open), LidLampShape_Pin));
}
}
function LidLampShape_LidTurn(open) { { return Quaternion_Euler_Single_Single_Single($f((-118) * Mathf_Clamp01(open)), 0, 0);
}
}
function LidLampShape_Pane() { { let p = new PartsMesh_Piece();
LidLampShape_Turned(p, LidLampShape_Horn, false);
return p;
}
}
function LidLampShape_RingPoint(i, of_) { { let a = $f($f($f($f(i) * 2) * 3.1415927410125732) / $f(of_));
return new Vector3().$new_Single_Single_Single($f(Mathf_Sin(a) * 0.029999999329447746), $f(0.1550000011920929 + $f(Mathf_Cos(a) * 0.029999999329447746)), 0);
}
}
function LidLampShape_Rod(p, from, to, round) { { let along = Vector3_op_Subtraction(to, from).normalized;
let side = Vector3_Cross(along, ((Mathf_Abs_Single(along.y) > 0.8999999761581421) ? Vector3_get_right() : Vector3_get_up())).normalized;
let up = Vector3_Cross(side, along);
{ let i = 0;
for (; (i < 4); (i = (i + 1 | 0))) { let a = $f($f($f(i) * 0.5) * 3.1415927410125732);
let b = $f(a + 1.5707963705062866);
let na = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(side, Mathf_Cos(a)), Vector3_op_Multiply_Vector3_Single(up, Mathf_Sin(a)));
let nb = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(side, Mathf_Cos(b)), Vector3_op_Multiply_Vector3_Single(up, Mathf_Sin(b)));
p.Quad(Vector3_op_Addition(from, Vector3_op_Multiply_Vector3_Single(na, round)), Vector3_op_Addition(from, Vector3_op_Multiply_Vector3_Single(nb, round)), Vector3_op_Addition(to, Vector3_op_Multiply_Vector3_Single(nb, round)), Vector3_op_Addition(to, Vector3_op_Multiply_Vector3_Single(na, round)), na, nb, nb, na, $f(round * 1.5), Vector3_op_Subtraction(to, from).magnitude);
}
}
}
}
function LidLampShape_Turned(p, line, bothSides) { { { let k = 0;
for (; ((k + 1 | 0) < line.length); (k = (k + 1 | 0))) { { let i = 0;
for (; (i < 14); (i = (i + 1 | 0))) { let a = LidLampShape_Way(i);
let b = LidLampShape_Way((i + 1 | 0));
let low = $at(line, k);
let top = $at(line, (k + 1 | 0));
let along = Vector2_op_Subtraction(top, low);
let slope = new Vector2().$new(along.y, (-along.x)).normalized;
let na = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(a, slope.x), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), slope.y));
let nb = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(b, slope.x), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), slope.y));
let wide = $f($f($f(Mathf_Max_Single_Single(low.x, top.x) * 2) * 3.1415927410125732) / 14);
let high = along.magnitude;
p.Quad(LidLampShape_At(a, low), LidLampShape_At(b, low), LidLampShape_At(b, top), LidLampShape_At(a, top), na, nb, nb, na, wide, high);
if (bothSides) { p.Quad(Vector3_op_Subtraction(LidLampShape_At(a, low), Vector3_op_Multiply_Vector3_Single(na, 0.004000000189989805)), Vector3_op_Subtraction(LidLampShape_At(b, low), Vector3_op_Multiply_Vector3_Single(nb, 0.004000000189989805)), Vector3_op_Subtraction(LidLampShape_At(b, top), Vector3_op_Multiply_Vector3_Single(nb, 0.004000000189989805)), Vector3_op_Subtraction(LidLampShape_At(a, top), Vector3_op_Multiply_Vector3_Single(na, 0.004000000189989805)), Vector3_op_UnaryNegation(na), Vector3_op_UnaryNegation(nb), Vector3_op_UnaryNegation(nb), Vector3_op_UnaryNegation(na), wide, high);
}}
}
}}
}
}
function LidLampShape_Way(i) { { let a = $f($f($f($f(i) * 2) * 3.1415927410125732) / 14);
return new Vector3().$new_Single_Single_Single(Mathf_Cos(a), 0, Mathf_Sin(a));
}
}
function Color_Lerp(a, b, t) { { (t = Mathf_Clamp01(t));
return new Color().$new_Single_Single_Single_Single($f(a.r + $f($f(b.r - a.r) * t)), $f(a.g + $f($f(b.g - a.g) * t)), $f(a.b + $f($f(b.b - a.b) * t)), $f(a.a + $f($f(b.a - a.a) * t)));
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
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
function Mathf_InverseLerp(a, b, value) { { return ((a !== b) ? Mathf_Clamp01($f($f(value - a) / $f(b - a))) : 0);
}
}
function Mathf_Lerp(a, b, t) { { return $f(a + $f($f(b - a) * Mathf_Clamp01(t)));
}
}
function Mathf_Log10(f) { { return $f(Math.log10(f));
}
}
function Mathf_Max_Single_Single(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Min_Single_Single(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_MoveTowards(current, target, maxDelta) { { return ((Mathf_Abs_Single($f(target - current)) <= maxDelta) ? target : $f(current + $f(Mathf_Sign($f(target - current)) * maxDelta)));
}
}
function Mathf_Pow(f, p) { { return $f(Math.pow(f, p));
}
}
function Mathf_Repeat(t, length) { { return Mathf_Clamp_Single_Single_Single($f(t - $f(Mathf_Floor($f(t / length)) * length)), 0, length);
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
let sx = Mathf_Sin(hx);
let cx = Mathf_Cos(hx);
let sy = Mathf_Sin(hy);
let cy = Mathf_Cos(hy);
let sz = Mathf_Sin(hz);
let cz = Mathf_Cos(hz);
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
function Vector2_op_Subtraction(a, b) { { return new Vector2().$new($f(a.x - b.x), $f(a.y - b.y));
}
}
function Vector2_op_Division_Vector2_Single(a, d) { { return new Vector2().$new($f(a.x / d), $f(a.y / d));
}
}
function Vector2_get_zero() { { return new Vector2().$new(0, 0);
}
}
function Vector3_Angle(from, to) { { let denominator = $f(Math.sqrt($f(from.sqrMagnitude * to.sqrMagnitude)));
if ((denominator < 1.0000000036274937E-15)) { return 0;
}let dot = Mathf_Clamp_Single_Single_Single($f(Vector3_Dot(from, to) / denominator), (-1), 1);
return $f($f(Math.acos(dot)) * 57.295780181884766);
}
}
function Vector3_Cross(lhs, rhs) { { return new Vector3().$new_Single_Single_Single($f($f(lhs.y * rhs.z) - $f(lhs.z * rhs.y)), $f($f(lhs.z * rhs.x) - $f(lhs.x * rhs.z)), $f($f(lhs.x * rhs.y) - $f(lhs.y * rhs.x)));
}
}
function Vector3_Dot(lhs, rhs) { { return $f($f($f(lhs.x * rhs.x) + $f(lhs.y * rhs.y)) + $f(lhs.z * rhs.z));
}
}
function Vector3_Magnitude(vector) { { return $f(Math.sqrt($f($f($f(vector.x * vector.x) + $f(vector.y * vector.y)) + $f(vector.z * vector.z))));
}
}
function Vector3_Normalize_Vector3(value) { { let mag = Vector3_Magnitude(value);
return ((mag > 9.999999747378752E-06) ? Vector3_op_Division(value, mag) : Vector3_get_zero());
}
}
function Vector3_op_Multiply_Vector3_Single(a, d) { { return new Vector3().$new_Single_Single_Single($f(a.x * d), $f(a.y * d), $f(a.z * d));
}
}
function Vector3_op_Addition(a, b) { { return new Vector3().$new_Single_Single_Single($f(a.x + b.x), $f(a.y + b.y), $f(a.z + b.z));
}
}
function Vector3_op_UnaryNegation(a) { { return new Vector3().$new_Single_Single_Single((-a.x), (-a.y), (-a.z));
}
}
function Vector3_op_Subtraction(a, b) { { return new Vector3().$new_Single_Single_Single($f(a.x - b.x), $f(a.y - b.y), $f(a.z - b.z));
}
}
function Vector3_op_Division(a, d) { { return new Vector3().$new_Single_Single_Single($f(a.x / d), $f(a.y / d), $f(a.z / d));
}
}
function Vector3_get_right() { { return new Vector3().$new_Single_Single_Single(1, 0, 0);
}
}
function Vector3_get_up() { { return new Vector3().$new_Single_Single_Single(0, 1, 0);
}
}
function Vector3_get_zero() { { return new Vector3().$new_Single_Single_Single(0, 0, 0);
}
}
function WinkAnswer_get_Begin() { let $1; { return ($1 = new WinkAnswer_State(), ($1.answers = (-1)), ($1.since = 1.600000023841858), $1);
}
}
function WinkAnswer_LidUp(now) { { let t = $f(now.answers - 0.699999988079071);
return (((now.answers >= 0) && (t >= 0)) && (Mathf_Repeat(t, 0.75) < 0.3499999940395355));
}
}
function WinkAnswer_Step(was, seesALight, dt) { { let next = $copy(was);
(next.since = $f(was.since + dt));
if ((was.answers >= 0)) { (next.answers = $f(was.answers + dt));
(next.saw = (next.usual = seesALight));
(next.since = 0);
if ((next.answers >= 2.950000047683716)) { (next.answers = (-1));
}return next;
}
if ((seesALight !== was.saw)) { if ((seesALight === was.usual)) { if ((was.since < 1)) { (next.winks = (was.winks + 1 | 0));
} else { (next.spoilt = true);
}}
(next.saw = seesALight);
(next.since = 0);
return next;
}
if ((next.since < 1.600000023841858)) { return next;
}if ((((was.winks === 3) && !was.spoilt) && (seesALight === was.usual))) { (next.answers = 0);
}(next.usual = seesALight);
(next.winks = 0);
(next.spoilt = false);
return next;
}
}
let LidLampShape_Pin = new Vector3().$new_Single_Single_Single(0, 0.06199999898672104, (-0.07199999690055847));
let LidLampShape_LidHeld = new Vector3().$new_Single_Single_Single(0, 0.07500000298023224, 0.0820000022649765);
let LidLampShape_Foot = [new Vector2().$new(0, (-0.15000000596046448)), new Vector2().$new(0.07800000160932541, (-0.15000000596046448)), new Vector2().$new(0.0820000022649765, (-0.13500000536441803)), new Vector2().$new(0.07000000029802322, (-0.10999999940395355)), new Vector2().$new(0.07400000095367432, (-0.09000000357627869)), new Vector2().$new(0.06599999964237213, (-0.07500000298023224)), new Vector2().$new(0, (-0.07500000298023224))];
let LidLampShape_Horn = [new Vector2().$new(0.06199999898672104, (-0.07500000298023224)), new Vector2().$new(0.06800000369548798, (-0.03999999910593033)), new Vector2().$new(0.06800000369548798, 0.019999999552965164), new Vector2().$new(0.061000000685453415, 0.054999999701976776)];
let LidLampShape_Cap = [new Vector2().$new(0, 0.054999999701976776), new Vector2().$new(0.07599999755620956, 0.054999999701976776), new Vector2().$new(0.07999999821186066, 0.06400000303983688), new Vector2().$new(0.05000000074505806, 0.0949999988079071), new Vector2().$new(0.02199999988079071, 0.1120000034570694), new Vector2().$new(0.017999999225139618, 0.12999999523162842), new Vector2().$new(0, 0.12999999523162842)];
let LidLampShape_Lid = [new Vector2().$new(0.07900000363588333, (-0.0820000022649765)), new Vector2().$new(0.08300000429153442, (-0.029999999329447746)), new Vector2().$new(0.08300000429153442, 0.03999999910593033), new Vector2().$new(0.08000000566244125, 0.06199999898672104)];
export const LampLid$ = { Begin: LampLid_Begin, Step: LampLid_Step, LooksAt: LampLid_LooksAt };
export const LampLid_State$ = { fresh: () => new LampLid_State() };
export const LampSeen$ = { Reaches: LampSeen_Reaches, Needs: LampSeen_Needs, Sees: LampSeen_Sees, HowFar: LampSeen_HowFar, Clear: LampSeen_Clear, Bright: LampSeen_Bright, Pixels: LampSeen_Pixels };
export const WinkLine$ = { make: (...a) => new WinkLine().$new(...a), fresh: () => new WinkLine() };
export const WinkAnswer$ = { Step: WinkAnswer_Step, LidUp: WinkAnswer_LidUp, get Begin() { return WinkAnswer_get_Begin(); } };
export const WinkAnswer_State$ = { fresh: () => new WinkAnswer_State() };
export const LidLampShape$ = { get LidHeld() { return LidLampShape_LidHeld; }, get Pin() { return LidLampShape_Pin; }, Clay: LidLampShape_Clay, Pane: LidLampShape_Pane, Hood: LidLampShape_Hood, LidTurn: LidLampShape_LidTurn, LidAt: LidLampShape_LidAt };
export const Air$ = { Of: Air_Of, fresh: () => new Air() };
export const Color$ = { make_Single_Single_Single: (...a) => new Color().$new_Single_Single_Single(...a), fresh: () => new Color() };
export const Vector3$ = { make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const Quaternion$ = { fresh: () => new Quaternion() };
export const PartsMesh_Piece$ = { fresh: () => new PartsMesh_Piece() };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), get zero() { return Vector2_get_zero(); }, fresh: () => new Vector2() };
export const $classes = { Air, LampLid_State, PartsMesh_Piece, Color, Quaternion, Vector2, Vector3, WinkAnswer_State, WinkLine };
