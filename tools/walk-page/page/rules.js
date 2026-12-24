// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
const $round=(v)=>{const r=Math.round(v);return Math.abs(v % 1)===0.5&&r % 2 !==0?r - 1:r;};
const $at=(a,i)=>(i>=0&&i<a.length?a[i]:$throw('ArgumentOutOfRangeException'));
const $put=(a,i,v)=>(i>=0&&i<a.length?(a[i]=v):$throw('ArgumentOutOfRangeException'));
const $made=(n,one)=>{const a=new Array(n);for(let i=0;i<n;i++)a[i]=one();return a;};
const $copy=(o)=>(Array.isArray(o)?o.slice():o===null?null:o.$copy());
const $char=String.fromCharCode;
const $chars=(s)=>{const a=new Array(s.length);for(let i=0;i<s.length;i++)a[i]=s.charCodeAt(i);return a;};
const $text=(a)=>{let s='';for(const c of a)s +=String.fromCharCode(c);return s;};
const $code=(s,i)=>(i>=0&&i<s.length?s.charCodeAt(i):$throw('IndexOutOfRangeException'));
const $letter=(c)=>(c<128?(c>=65&&c<=90)||(c>=97&&c<=122):/\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne=(c)=>{const l=String.fromCharCode(c).toLowerCase();return l.length===1?l.charCodeAt(0):c;};
const $lower=(s)=>(/^[\0-\x7f]*$/.test(s)?s.toLowerCase():$text($chars(s).map($lowerOne)));
const $removeAt=(a,i)=>{if(!(i>=0&&i<a.length))$throw('ArgumentOutOfRangeException');a.splice(i,1);};
const $l=(v)=>BigInt.asIntN(64,v);
const $dl=(v)=>(v>=-9223372036854775808&&v<9223372036854775808?BigInt(Math.trunc(v)):-9223372036854775808n);
const $lf=(v)=>$f(Number(v>-9007199254740992n&&v<9007199254740992n?v:((v>>11n)|(v&2047n?1n:0n))<<11n));
const $ldiv=(a,b,rest)=>(b===0n?$throw('DivideByZeroException'):b===-1n&&a===-9223372036854775808n?$throw('OverflowException'):rest?a % b:a / b);
const $back=(a,n,reads)=>reads(a,a.length - n);
const $trim=(s,all)=>{
const out=(c)=>(all?.length?all.includes(c):(c>=9&&c<=13)||c===32||c===133||c===160||c===5760||(c>=8192&&c<=8202)||c===8232||c===8233||c===8239||c===8287||c===12288);
let from=0,to=s.length;
while(from<to&&out(s.charCodeAt(from)))from++;
while(to>from&&out(s.charCodeAt(to - 1)))to--;
return s.slice(from,to);
};
const $within=(a,from,n)=>(from<0||n<0||from + n>a.length?$throw('ArgumentException'):null);
const $sized=(a,n,none,shares)=>$made(n,none).map((v,i)=>(a&&i<a.length?(shares?$copy(a[i]):a[i]):v));
const $less=(a,b)=>(a<b?-1:a>b?1:a===b?0:a !==a?(b !==b?0:-1):1);
const $list=(a)=>a.$sorted?.()??a;
const $most=(a,by)=>{if(!a.length)$throw('InvalidOperationException');let most=by(a[0]);for(let i=1;i<a.length;i++){const v=by(a[i]);if($less(v,most)>0)most=v;}return most;};
const $order=(from,by,way)=>({from,by:[[by,way]],$sorted(){return $list(this.from).map((v)=>[v,...this.by.map(([k])=>k(v))]).sort((a,b)=>{for(let i=0;i<this.by.length;i++){const l=$less(a[i + 1],b[i + 1]);if(l)return l*this.by[i][1];}return 0;}).map((v)=>v[0]);}});
const $then=(o,by,way)=>({...o,by:[...o.by,[by,way]]});
const $sorts=(a,less,items=null,from=0,n=a.length)=>{
$within(a,from,n);
const swap=(i,j)=>{const v=a[i];a[i]=a[j];a[j]=v;if(items){const w=items[i];items[i]=items[j];items[j]=w;}},tidy=(i,j)=>{if(less(a[i],a[j])>0)swap(i,j);};
const down=(i,many,lo)=>{
const v=a[lo + i - 1],w=items?.[lo + i - 1];
while(i<=many>>1){
let c=2*i;
if(c<many&&less(a[lo + c - 1],a[lo + c])<0)c++;
if(!(less(v,a[lo + c - 1])<0))break;
a[lo + i - 1]=a[lo + c - 1];
if(items)items[lo + i - 1]=items[lo + c - 1];
i=c;
}
a[lo + i - 1]=v;
if(items)items[lo + i - 1]=w;
};
const sort=(lo,many,deep)=>{
while(many>1){
if(many===2)return tidy(lo,lo + 1);
if(many===3)return tidy(lo,lo + 1),tidy(lo,lo + 2),tidy(lo + 1,lo + 2);
if(many<=16){
for(let i=lo;i<lo + many - 1;i++){
const v=a[i + 1],w=items?.[i + 1];
let j=i;
for(;j>=lo&&less(v,a[j])<0;j--){a[j + 1]=a[j];if(items)items[j + 1]=items[j];}
a[j + 1]=v;
if(items)items[j + 1]=w;
}
return;
}
if(deep--===0){
for(let i=many>>1;i>=1;i--)down(i,many,lo);
for(let i=many;i>1;i--){swap(lo,lo + i - 1);down(1,i - 1,lo);}
return;
}
const hi=lo + many - 1,mid=lo +((many - 1)>>1);
tidy(lo,mid),tidy(lo,hi),tidy(mid,hi);
const pivot=a[mid];
swap(mid,hi - 1);
let l=lo,r=hi - 1;
while(l<r){
while(less(a[++l],pivot)<0);
while(less(pivot,a[--r])<0);
if(l>=r)break;
swap(l,r);
}
if(l !==hi - 1)swap(l,hi - 1);
sort(l + 1,hi - l,deep);
many=l - lo;
}
};
let at=from;
if(less===$less)for(let i=from;i<from + n;i++)if(a[i] !==a[i])swap(at++,i);
n -=at - from;
if(n>1)sort(at,n,2*(32 - Math.clz32(n)));
};
class $Keyed{
constructor(by){this.by=by;this.of=new Map();}
get size(){return this.of.size;}
has(k){return this.of.has(this.by(k));}
get(k){return this.of.get(this.by(k));}
set(k,v){this.of.set(this.by(k),v);}
delete(k){return this.of.delete(this.by(k));}
clear(){this.of.clear();}
}
class $Table{
constructor(by){this.where=by?new $Keyed(by):new Map();this.kept=[];this.free=[];}
get size(){return this.where.size;}
has(k){return this.where.has(k??$throw('ArgumentNullException'));}
get(k){const i=this.where.get(k??$throw('ArgumentNullException'));return i===undefined?$throw('KeyNotFoundException'):this.kept[i].Value;}
read(k,box,none){const i=this.where.get(k??$throw('ArgumentNullException'));box.v=i===undefined?none:this.kept[i].Value;return i !==undefined;}
set(k,Value){
const was=this.where.get(k??$throw('ArgumentNullException'));
if(was !==undefined)return void(this.kept[was]={Key:k,Value});
const i=this.free.length?this.free.pop():this.kept.length;
this.where.set(k,i);
this.kept[i]={Key:k,Value};
}
add(k,v){if(this.has(k))$throw('ArgumentException');this.set(k,v);}
joins(k){if(this.has(k))return false;this.set(k,true);return true;}
delete(k){
const i=this.where.get(k??$throw('ArgumentNullException'));
if(i===undefined)return false;
this.where.delete(k);
this.kept[i]=null;
this.free.push(i);
return true;
}
clear(){this.where.clear();this.kept=[];this.free=[];}
*[Symbol.iterator](){for(const e of this.kept)if(e)yield e;}
*values(){for(const e of this.kept)if(e)yield e.Value;}
*keys(){for(const e of this.kept)if(e)yield e.Key;}
}
class _0{
constructor(){this.before=new $Table();this.loads=[];this.now=new $Table();}
Begin(){{(this.loads.length=0);
this.now.clear();
}
}
End(){let $1;{this.before.clear();
for(let $it of this.now){let a,b;$1=$it;(a=$1.Key);(b=$1.Value);{this.before.set(a,b);
}}
}
}
Take(c,a,d,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let f,g,b;if(!($3=c.Over(d,($1={v:null}),($2={v:null})),(f=$1.v),(g=$2.v),$3)){return;
}let h=$f(d.y - c.Place_Single_Single_Single(f,g,0).y);
let i=($5=this.before.read(a,($4={v:null}),new _1()),(b=$4.v),$5);
let j=(((i&&(b.high>0.44999998807907104))&&(h<=0.3499999940395355))?0.10000000149011612:(i?($6=$f(b.landed - e),((0>$6)?0:$6)):0));
let k=((h>0.3499999940395355)?($7=(i?b.high:0),((h>$7)?h:$7)):h);
this.now.set(a,($8=new _1(),($8.side=g),($8.high=k),($8.landed=j),$8));
if(((h>0.3499999940395355)||(h<(-0.3499999940395355)))){return;
}let l=((i&&(e>9.999999747378752E-05))?_2p($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _2(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
}
class _1{
constructor(){this.high=0;this.landed=0;this.side=0;}
$copy(){const o=new _1();o.high=this.high;o.landed=this.landed;o.side=this.side;return o;}
$set(o){this.high=o.high;this.landed=o.landed;this.side=o.side;}
}
class _2{
constructor(){this.along=0;this.lands=false;this.side=0;this.sideways=0;}
$copy(){const o=new _2();o.along=this.along;o.lands=this.lands;o.side=this.side;o.sideways=this.sideways;return o;}
$set(o){this.along=o.along;this.lands=o.lands;this.side=o.side;this.sideways=o.sideways;}
}
class _3{
constructor(){this.give1=0;this.give2=0;this.give3=0;this.swing1=0;this.swing2=0;this.twist=0;}
$copy(){const o=new _3();o.give1=this.give1;o.give2=this.give2;o.give3=this.give3;o.swing1=this.swing1;o.swing2=this.swing2;o.twist=this.twist;return o;}
$set(o){this.give1=o.give1;this.give2=o.give2;this.give3=o.give3;this.swing1=o.swing1;this.swing2=o.swing2;this.twist=o.twist;}
}
class _4{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _5{
constructor(){this.at=new _v();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _7{
constructor(){}
}
class _8{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _9{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(m,n,o,p,q,r,s,t,u,v){let $1;{let w=_1l(m,n,o,p,s,v);
(r=((0>r)?0:r));
if((w<=1)){if((this.Pace>1)){(this.Stopped=(((p>0)&&(n>=m))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(q !==0))){if(!this.Held){(this.Stopped=q);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(w - 1)*r)/ 3)),((w<$1)?w:$1)));
}}let x=(t +(this.Pace*r));
if(((this.Pace>1)&&(x>=u))){(x=u);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(x - t));
return x;
}
}
}
class _a{
constructor(){this.front=3.4028234663852886E+38;this.many=0;}
At(f){{if(!(this.front<47)){return 0;
}let y=$f(this.front - f);
return $f(_2r($f(y / 7))*_2r($f($f(40 - y)/ 18)));
}
}
Begin(){{if((this.front<47)){return;
}(this.front=(-66));
(this.many=(this.many + 1|0));
}
}
get Blows(){{return(this.front<47);
}
}
get Coming(){{return(((this.front<47)&&(this.front>(-13)))&&(this.front<28));
}
}
get Here(){{return this.At(0);
}
}
Step(e){{if((this.front<47)){(this.front=$f(this.front + $f(9.5*e)));
}}
}
}
class _b{
constructor(){this.a=new _v();this.across=new _u();this.at=$made(6,()=>0);this.b=new _v();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _u();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2r($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _2p(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(z,f,g){{let A=$f(z.x - this.a.x);
let B=$f(z.z - this.a.z);
(f.v=$f($f(A*this.way.x)+ $f(B*this.way.y)));
(g.v=$f($f(A*this.across.x)+ $f(B*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let C=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(C.x - this.a.x)*this.across.x)+ $f($f(C.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(z.y - C.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,D){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,D);
}
}
Place_BridgePose_Single_Single_Single(E,f,g,D){let $1;{let F=_2r($f(f / this.length));
let G=$f(Math.sin($f(3.1415927410125732*F)));
let H=$f(Math.sin($f(6.2831854820251465*F)));
let I=$f(Math.sin($f(9.42477798461914*F)));
let J=$f($f(E.swing1*G)+ $f(E.swing2*H));
let K=$f($f(E.twist*G)- $f(0.2199999988079071*J));
let L=$f(Math.cos(K));
let M=$f(Math.sin(K));
let l=$f($f($f(g*L)- $f(D*M))+ J);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_2r(F))))- $f($f(6.800000190734863*F)*$f(1 - F)))+ $f(E.give1*G))+ $f(E.give2*H))+ $f(E.give3*I))+ $f($f(0.18000000715255737*J)*J))+ $f(g*M))+ $f(D*L));
return new _v().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _3(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(N,O,P){let $1;{(this.a=N);
(this.b=O);
let Q=new _u().$new($f(O.x - N.x),$f(O.z - N.z));
(this.length=Q.magnitude);
(this.way=_3f(Q,this.length));
(this.across=new _u().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_17(1,2,3,(P + 141|0))))),$i($round($1))));
}
return this;}
Step(R,S,T){{{let U=0;
for(;(U<6);(U=(U + 1|0))){$put(this.push,U,0);
}}
let V=$f($lf($ldiv(R,216000n,true))*0.01666666753590107);
let W=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(V*0.4099999964237213))))*$f(Math.sin($f($f(V*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*T)*W)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(V*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*T)*$f(Math.sin($f($f(V*1.1299999952316284)+ 2)))));
{let U=0;
for(;(U<S.length);(U=(U + 1|0))){let X=$at(S,U);
let F=_2r($f(X.along / this.length));
let G=$f(Math.sin($f(3.1415927410125732*F)));
let H=$f(Math.sin($f(6.2831854820251465*F)));
let I=$f(Math.sin($f(9.42477798461914*F)));
let Y=$f(0.20000000298023224*(X.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_45,0)*$at(_45,0))*Y)*G)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_45,1)*$at(_45,1))*Y)*0.4000000059604645)*H)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_45,2)*$at(_45,2))*Y)*0.20000000298023224)*I)));
let Z=$f(Math.sin($f($f(3.1415927410125732*X.along)/ 0.7200000286102295)));
let aa=_2p($f(X.side / 0.41999998688697815),(-1),1);
let ab=$f($f($f($f(1*aa)*0.3499999940395355)+ $f(0.5*X.sideways))+ $f(0.25*Z));
$put(this.push,3,$f($at(this.push,3)+ $f(ab*G)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(ab*0.699999988079071)*H)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*aa)+ $f(0.25*Z))*G)));
}
}
if((S.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_45,5))*$at(_45,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((S.length - 2|0)))*0.699999988079071)));
}{let U=0;
for(;(U<6);(U=(U + 1|0))){$put(this.going,U,$f($at(this.going,U)+ $f($f($f($at(this.push,U)- $f($f($at(_45,U)*$at(_45,U))*$at(this.at,U)))- $f($f($f(2*$at(_46,U))*$at(_45,U))*$at(this.going,U)))*0.01666666753590107)));
$put(this.at,U,_2p($f($at(this.at,U)+ $f($at(this.going,U)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2r($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(ac,S,T){{let R=_1o(ac);
if((((this.tick===(-9223372036854775808n))||($l(R - this.tick)>240n))||(R<$l(this.tick - 240n)))){(this.tick=$l(R - 240n));
}{for(;(this.tick<R);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,S,T);
}}
}
}
}
class _c{
constructor(){this.aside=0;this.back=1.399999976158142;this.heat=0;this.id=0;this.leans=false;this.left=false;this.opened=0;this.overHand=false;this.pull=0;this.ran=0;this.right=false;this.sits=false;this.slides=0;this.wasBoth=false;this.wasOne=false;}
get Burnt(){{return _2r($f(this.heat / 200));
}
}
get Closed(){{return((this.left?1:0)+(this.right?1:0)|0);
}
}
Counts(e){let $1;{(this.overHand=false);
if((((this.left?1:0)+(this.right?1:0)|0)===1)){if(this.wasBoth){(this.opened=0);
}(this.opened=$f(this.opened + e));
}
else{if((((((this.left?1:0)+(this.right?1:0)|0)===2)&&this.wasOne)&&(this.opened<0.6000000238418579))){(this.overHand=true);
}}(this.wasBoth=(((this.left?1:0)+(this.right?1:0)|0)===2));
(this.wasOne=(((this.left?1:0)+(this.right?1:0)|0)===1));
(this.heat=($1=$f(this.heat - $f(6*e)),((0>$1)?0:$1)));
}
}
Footing(T){{let ad=(this.back<0.6200000047683716);
let ae=(this.sits?(ad?900:380):(this.leans?(ad?620:355):160));
return $f(ae - $f(50*T));
}
}
get Grip(){{return((((this.left?1:0)+(this.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_2r($f(this.heat / 200))))):((((this.left?1:0)+(this.right?1:0)|0)===1)?100:0));
}
}
Slides(e,T){let $1,$2,$3,$4,$5;{let af=$f(this.pull -($1=(this.back<0.6200000047683716),$2=(this.sits?($1?900:380):(this.leans?($1?620:355):160)),$f($2 - $f(50*T))));
(this.slides=((af>0)?($3=$f(this.slides + $f($f(af / 70)*e)),((1.5<$3)?1.5:$3)):($4=this.slides,$5=$f(5*e),((Math.abs($f(0 - $4))<=$5)?0:$f($4 + $f((($f(0 - $4)>=0)?1:(-1))*$5))))));
if((this.back<=0.41999998688697815)){if(((this.slides>0)&&!this.leans)){(this.sits=true);
}(this.slides=0);
}
}
}
}
class _d{
constructor(){this.asideWas=0;this.asks=0;this.backWas=0;this.blown=0;this.burst=false;this.creaks=0;this.crouches=false;this.drop=0;this.dropped=0;this.falling=0;this.friends=0;this.go=0;this.gust=new _a();this.handsOn=false;this.hauling=0;this.held=false;this.holders=[];this.hung=0;this.inHands=0;this.lean=0;this.lies=false;this.lift=0;this.lifts=0;this.load=0;this.low=0;this.nextPull=0;this.now=0;this.outBy=(-0.8999999761581421);this.outer=(-1);this.paid=2.5999999046325684;this.pathWas=(-1);this.pulling=0;this.runs=0;this.shaken=0;this.since=0;this.slips=0;this.stage=0;this.still=0;this.tested=0;this.tries=0;this.tugs=0;this.water=0;this.word=0;this.wound=0;}
Asked(e){{(this.asks=$f(this.asks + e));
if((this.asks<2.5)){return;
}this.Pulls(1);
(this.asks=(-3));
}
}
Asks(){{if((this.stage !==17)){return false;
}this.Turns(18);
return true;
}
}
Climbs(e){let $1,$2,$3,$4,$5;{let ag=$f(0.5 + $f(0.5*$f(Math.sin($f(this.since*2.4000000953674316)))));
let ah=$f(0.6000000238418579*ag);
if((((this.Closed()===0)&&(this.since>0.4000000059604645))&&(this.drop>0.800000011920929))){(this.falling=0);
this.Turns(5);
(this.since=1.5);
return;
}
let D=((this.outer>=0)?($1=this.go,$2=(this.handsOn?0.8999999761581421:0),(($1>$2)?$1:$2)):1);
(this.drop=($3=$f(this.drop - $f($f($f(D*(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.3499999940395355)?0.4000000059604645:0.20000000298023224))*$f(1.2999999523162842 - ag))*e)),((0>$3)?0:$3)));
(this.paid=($4=this.paid,$5=$f(this.Path - $f($f($f(ah*60)*9.8100004196167)/ 6000)),(($4>$5)?$4:$5)));
if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.11999999731779099)){(this.paid=$f(this.Path - $f($f($f(ah*60)*9.8100004196167)/ 6000)));
}if((this.drop>0)){return;
}(this.falling=0);
this.Turns(8);
}
}
Closed(){let $1;{let ai=0;
for(let aj of this.holders){{(ai=($1=((aj.left?1:0)+(aj.right?1:0)|0),((ai>$1)?ai:$1)));
}}
return ai;
}
}
Does(e,T){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11;{if((this.blown>0)){(this.blown=$f(this.blown - e));
}if(this.Shakes(e)){return;
}let ak=((this.outer>=0)?this.crouches:($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28))));
(this.low=($2=this.low,$3=((((this.stage>=3)&&(this.stage<=10))&&(ak||(this.blown>0)))?1:0),$4=$f(e*2.5999999046325684),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((((((this.stage>=3)&&(this.stage<=10))&&(this.drop<=0))&&(T>0.75))&&(this.blown<=0))&&((this.outer>=0)?(this.low<0.5):((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>1.7000000476837158)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<9))||(this.load>240))))){(this.blown=3);
}switch(this.stage){
case 0:{if((this.since>8)){this.Turns(1);
}break;
}
case 1:{if((this.Closed()>0)){this.Turns(2);
}break;
}
case 2:{this.Looks(e);
break;
}
case 3:{this.Goes(e);
break;
}
case 4:{this.Leans(e);
break;
}
case 5:{this.Slips(e);
break;
}
case 6:{this.Hangs(e);
break;
}
case 7:{this.Climbs(e);
break;
}
case 8:{if((this.since>6)){this.Pulls(1);
this.Turns(4);
}
break;
}
case 9:{(this.lean=($5=this.lean,$6=$f(e*0.6000000238418579),((Math.abs($f(0 - $5))<=$6)?0:$f($5 + $f((($f(0 - $5)>=0)?1:(-1))*$6)))));
if((this.since>((this.outer>=0)?1.5:6.5))){this.Turns(10);
}break;
}
case 10:{this.Returns(e);
break;
}
case 11:{if((this.since>9)){this.Turns(12);
}break;
}
case 13:{if((this.since>4.5)){this.Turns(14);
}break;
}
case 14:{(this.drop=($7=this.drop,$8=$f(0.5*e),((Math.abs($f(0 - $7))<=$8)?0:$f($7 + $f((($f(0 - $7)>=0)?1:(-1))*$8)))));
(this.lean=($9=this.lean,((Math.abs($f(0 - $9))<=e)?0:$f($9 + $f((($f(0 - $9)>=0)?1:(-1))*e)))));
if((this.drop<=0)){(this.outBy=($10=this.outBy,$11=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $10))<=$11)?(-0.8999999761581421):$f($10 + $f((($f((-0.8999999761581421)- $10)>=0)?1:(-1))*$11)))));
}if((this.outBy<=(-0.8999999761581421))){this.Turns(15);
}break;
}
case 15:{if((this.since>7)){this.Turns(16);
}break;
}
case 16:{if((this.since>9)){this.Turns(17);
}break;
}
}
}
}
Drops(e){let $1;{(this.falling=$f(this.falling + $f($f(9.8100004196167 - $f(this.load / 60))*e)));
(this.drop=($1=$f(this.drop + $f(this.falling*e)),((0.009999999776482582>$1)?0.009999999776482582:$1)));
if((this.drop<4.699999809265137)){return;
}(this.drop=4.699999809265137);
(this.falling=0);
this.Turns(13);
}
}
Easing(){{for(let aj of this.holders){{if(((((aj.left?1:0)+(aj.right?1:0)|0)===1)&&(aj.opened>0.23999999463558197))){return true;
}}}
return false;
}
}
get First(){{for(let aj of this.holders){{if((((aj.left?1:0)+(aj.right?1:0)|0)>0)){return aj;
}}}
return((this.holders.length>0)?$at(this.holders,0):null);
}
}
Goes(e){let $1,$2,$3,$4,$5,$6,$7,$8;{(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
if(((this.outBy>1.2999999523162842)&&(this.gust.many===0))){this.gust.Begin();
}if((this.outer>=0)){if(((this.gust.many===0)&&(this.since<4))){return;
}let al=((this.blown>0)?0:$f(this.go*((this.low>0.5)?0.2800000011920929:0.6200000047683716)));
if(((al>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))){(al=0);
}(this.outBy=_2p($f(this.outBy + $f(al*e)),(-0.8999999761581421),4.25));
if(((((this.outBy>=3.9000000953674316)&&this.handsOn)&&(this.go>=0))&&(this.low<0.5))){(this.outBy=($2=this.outBy,((Math.abs($f(4.25 - $2))<=e)?4.25:$f($2 + $f((($f(4.25 - $2)>=0)?1:(-1))*e)))));
if((this.outBy>=4.25)){this.Turns(4);
}}
return;
}
if((($3=this.gust,((($3.front<47)&&($3.front>(-13)))&&($3.front<28)))||(this.blown>0))){if((($4=this.gust,((($4.front<47)&&($4.front>(-13)))&&($4.front<28)))&&(this.tries !==this.gust.many))){(this.tries=this.gust.many);
this.Pulls(1);
}
return;
}
if(this.Waits(e,0.25)){return;
}let am=$f($f(this.outBy -(-0.8999999761581421))% 1.4500000476837158);
let an=((am<0.11999999731779099)?0.05999999865889549:0.36000001430511475);
(this.outBy=($6=$f(4.25 - $f(0.4000000059604645*$f(($5=(2 - this.lifts|0),((0>$5)?0:$5))))),$7=$f(this.outBy + $f(an*e)),(($6<$7)?$6:$7)));
if(((this.outBy>=$f(4.25 - $f(0.4000000059604645*$f(($8=(2 - this.lifts|0),((0>$8)?0:$8))))))&&(this.since>2))){this.Turns(4);
}}
}
GoesOut(ao){{if(((((this.outer>=0)||!((this.stage===2)||((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0))))||(this.holders.length===0))||((this.Holder(ao)!=null)&&(this.holders.length<2)))){return false;
}this.Leaves(ao);
(this.outer=ao);
(this.outBy=(-0.8999999761581421));
this.Turns(3);
return true;
}
}
Grip(){{let ap=0;
if(!this.lies){for(let aj of this.holders){{(ap=$f(ap +((((aj.left?1:0)+(aj.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_2r($f(aj.heat / 200))))):((((aj.left?1:0)+(aj.right?1:0)|0)===1)?100:0))));
}}
}return ap;
}
}
Hangs(e){{this.Drops(e);
if((this.stage !==6)){return;
}(this.held=(this.since>1));
if(((this.outer>=0)?(((this.go>0)||this.handsOn)&&(this.since>1.399999976158142)):(this.since>3.4000000953674316))){this.Turns(7);
}}
}
Hears(aq){let $1,$2,$3,$4;{(this.stage=$i($at(aq,0)));
($1=[$at(aq,1),$at(aq,2),$at(aq,3),$at(aq,4),$at(aq,5),$at(aq,6)],(this.since=$1[0]),(this.outBy=$1[1]),(this.drop=$1[2]),(this.falling=$1[3]),(this.lean=$1[4]),(this.paid=$1[5]));
($2=[$at(aq,7),$at(aq,8),$at(aq,9),$at(aq,10),$at(aq,11),$at(aq,12)],(this.load=$2[0]),(this.inHands=$2[1]),(this.runs=$2[2]),(this.wound=$2[3]),(this.lift=$2[4]),(this.hung=$2[5]));
($3=[$at(aq,13),$at(aq,14),$at(aq,15),$at(aq,16)],(this.water=$3[0]),(this.low=$3[1]),(this.blown=$3[2]),(this.gust.front=$3[3]));
($4=[$i($at(aq,17)),$i($at(aq,18)),$i($at(aq,19)),$i($at(aq,20)),$i($at(aq,21)),$i($at(aq,22))],(this.lifts=$4[0]),(this.slips=$4[1]),(this.tugs=$4[2]),(this.word=$4[3]),(this.creaks=$4[4]),(this.outer=$4[5]));
(this.lies=($at(aq,23)>0.5));
(this.held=($at(aq,24)>0.5));
(this.gust.many=$i($at(aq,25)));
(this.now=$at(aq,26));
(this.shaken=$at(aq,27));
}
}
Holder(ao){{for(let aj of this.holders){{if((aj.id===ao)){return aj;
}}}
return null;
}
}
Leans(e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19;{if(((this.lifts===1)&&(this.gust.many===1))){this.gust.Begin();
}let ar=((this.outer>=0)?((this.handsOn&&(this.go>=0))&&(this.low<0.5)):(this.since>1.600000023841858));
if(((this.outer<0)&&(($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28)))||(this.blown>0)))){if((($2=this.gust,((($2.front<47)&&($2.front>(-13)))&&($2.front<28)))&&(this.tries !==this.gust.many))){(this.tries=this.gust.many);
this.Pulls(1);
}
(this.lean=($3=this.lean,$4=$f(e*0.800000011920929),((Math.abs($f(0 - $3))<=$4)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*$4)))));
(this.lift=($5=$f(this.lift - $f(0.10000000149011612*e)),((0>$5)?0:$5)));
(this.since=($6=this.since,(($6<1)?$6:1)));
return;
}
if(((this.outer>=0)&&!ar)){(this.lean=($7=this.lean,$8=$f(e*0.800000011920929),((Math.abs($f(0 - $7))<=$8)?0:$f($7 + $f((($f(0 - $7)>=0)?1:(-1))*$8)))));
if((this.go<0)){this.Turns(3);
}return;
}
if(!ar){return;
}if(((((this.outer<0)&&(this.lift<=0))&&(this.load<1))&&!this.lies)){if((this.outBy<$f(4.25 - $f(0.4000000059604645*$f(($9=(2 - this.lifts|0),((0>$9)?0:$9))))))){if(!this.Waits(e,0.25)){(this.outBy=($11=$f(4.25 - $f(0.4000000059604645*$f(($10=(2 - this.lifts|0),((0>$10)?0:$10))))),$12=$f(this.outBy + $f(0.30000001192092896*e)),(($11<$12)?$11:$12)));
}return;
}
if((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>0.44999998807907104)&&(this.lean<=0))){(this.paid=$f(this.paid - $f(0.699999988079071*e)));
return;
}
}
let ae=$f(6000*($13=$f(this.Path - this.paid),((0>$13)?0:$13)));
(this.lean=$f(this.lean + $f(_2p($f($f(190 - ae)*0.012000000104308128),(-0.3499999940395355),0.41999998688697815)*e)));
if((this.lean>=0.75)){(this.paid=($14=$f(this.Path - 0.10000000149011612),$15=$f(this.paid - 0.550000011920929),(($14>$15)?$14:$15)));
(this.lean=0);
this.Pulls(1);
this.Turns(4);
return;
}
if((ae<104.5)){return;
}(this.lift=$f(this.lift + $f(e / 5.5)));
(this.hung=($16=this.hung,$18=($17=$f($f($f(this.lifts)+ this.lift)*0.3100000023841858),((0.9200000166893005<$17)?0.9200000166893005:$17)),(($16>$18)?$16:$18)));
if((((this.slips===0)&&(this.lifts===2))&&(this.lift>0.550000011920929))){(this.creaks=(this.creaks + 1|0));
this.Turns(5);
return;
}
if((this.lift<1)){return;
}(this.lift=0);
(this.lifts=(this.lifts + 1|0));
if((this.slips>0)){(this.hung=1);
this.Turns(9);
return;
}
(this.lean=($19=this.lean,(($19<0.10000000149011612)?$19:0.10000000149011612)));
this.Turns(4);
}
}
Leaves(ao){{{let as_=(this.holders.length - 1|0);
for(;(as_>=0);(as_=(as_ - 1|0))){if(($at(this.holders,as_).id===ao)){$removeAt(this.holders,as_);
}}}
if((this.outer !==ao)){return;
}(this.outer=(-1));
(this.go=0);
(this.crouches=(this.handsOn=false));
}
}
Looks(e){{if(((this.Closed()===0)&&(this.since>1))){(this.asks=$f(this.asks + e));
if((this.asks>4)){this.Turns(1);
}return;
}
(this.asks=0);
if(((this.since>4.599999904632568)&&(this.tested===0))){(this.tested=1);
this.Pulls(1);
}
if((this.since>(((this.friends>0)&&(this.holders.length<2))?13:6.400000095367432))){this.Turns(3);
}}
}
get Lost(){{return(this.stage>=13);
}
}
get Out(){{return((this.stage>=3)&&(this.stage<=10));
}
}
Part(e){{(this.now=$f(this.now + e));
(this.since=$f(this.since + e));
this.gust.Step(e);
let T=this.gust.At(0);
this.Pulling(e);
this.Winds();
this.Does(e,T);
this.Rope(e,T);
for(let aj of this.holders){{aj.Slides(e,T);
}}
if(((this.stage>=9)&&!(this.stage>=13))){(this.water=$f(this.water + $f(2.0999999046325684*e)));
}}
}
get Path(){{let aj=this.First;
return((aj==null)?0:_1c(aj.back,aj.aside,$f(this.outBy + this.lean),this.drop,this.wound));
}
}
Pulling(e){{if((this.pulling===0)){return;
}(this.nextPull=$f(this.nextPull - e));
if((this.nextPull>0)){return;
}(this.pulling=(this.pulling - 1|0));
(this.tugs=(this.tugs + 1|0));
(this.nextPull=0.3799999952316284);
}
}
Pulls(at){{if((this.pulling>0)){return;
}(this.pulling=at);
(this.word=at);
(this.nextPull=0);
}
}
get Reached(){let $1;{return $f(4.25 - $f(0.4000000059604645*$f(($1=(2 - this.lifts|0),((0>$1)?0:$1)))));
}
}
Returns(e){let $1,$2;{if((this.outer>=0)){(this.outBy=_2p($f(this.outBy + $f($f($f(this.go*0.6200000047683716)*e)*(((this.go>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))?0:1))),(-0.8999999761581421),4.25));
}else{if((this.gust.At(0)<0.5)){(this.outBy=($1=this.outBy,$2=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $1))<=$2)?(-0.8999999761581421):$f($1 + $f((($f((-0.8999999761581421)- $1)>=0)?1:(-1))*$2)))));
}}if((this.outBy<=((this.outer>=0)?0.15000000596046448:(-0.8799999952316284)))){this.Turns(11);
}}
}
Rope(e,T){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let au=this.Path;
(this.runs=0);
(this.load=(this.inHands=0));
for(let aj of this.holders){{(aj.pull=0);
}}
if(((this.holders.length===0)||((!((this.stage>=3)&&(this.stage<=10))&&(this.stage !==2))&&(this.stage !==13)))){return;
}let av=this.Closed();
if(((av===0)&&!this.lies)){(this.still=$f(this.still + e));
(this.paid=($2=$f(($1=this.paid,(($1>au)?$1:au))+ $f(2.4000000953674316*e)),((15<$2)?15:$2)));
if((this.still>0.5)){(this.lies=true);
if(((this.stage===3)||(this.stage===4))){(this.dropped=(this.dropped + 1|0));
}(this.shaken=2.5999999046325684);
}
}
else{if((av>0)){(this.still=0);
if(this.lies){(this.lies=false);
(this.paid=($5=($3=this.paid,$4=$f(au + 0.800000011920929),(($3<$4)?$3:$4)),((au>$5)?au:$5)));
}
}
}if(this.lies){(this.paid=15);
(this.pathWas=au);
return;
}
if((this.hauling>0)){let aw=($6=this.hauling,$7=$f(1.5*e),(($6<$7)?$6:$7));
(this.hauling=$f(this.hauling - aw));
(this.paid=($12=($8=$f(this.paid - aw),$11=($9=this.paid,$10=$f(au - 0.029999999329447746),(($9<$10)?$9:$10)),(($8>$11)?$8:$11)),((0.699999988079071>$12)?0.699999988079071:$12)));
}
let ax=$f(au - this.paid);
let ay=((this.pathWas<0)?0:$f($f(au - this.pathWas)/ e));
(this.pathWas=au);
if((ax>0)){(this.load=($13=$f($f(6000*ax)+ $f(420*_2p(ay,(-6),9))),((0>$13)?0:$13)));
}(this.inHands=$f($f(this.load*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_2r($f(this.drop / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(this.wound))))));
let az=this.Grip();
let aA=this.Easing();
if(((aA&&(ax<0.019999999552965164))&&($f(this.paid - au)<2.5999999046325684))){(this.paid=$f(this.paid + $f(0.8500000238418579*e)));
}if((this.inHands>az)){(this.runs=$f($f(this.inHands - az)/ 150));
(this.paid=($14=$f(this.paid + $f(this.runs*e)),((15<$14)?15:$14)));
(this.inHands=az);
}
if((az<=0)){return;
}for(let aj of this.holders){{let ah=$f(((((aj.left?1:0)+(aj.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_2r($f(aj.heat / 200))))):((((aj.left?1:0)+(aj.right?1:0)|0)===1)?100:0))/ az);
(aj.pull=$f(this.inHands*ah));
(aj.ran=this.runs);
(aj.heat=$f(aj.heat + $f($f($f($f(aj.pull*this.runs)*0.5)/ $f(($15=((aj.left?1:0)+(aj.right?1:0)|0),((1>$15)?1:$15))))*e)));
}
}
(this.burst=(this.paid>=15));
}
}
Shakes(e){let $1,$2;{if(((this.outer>=0)||(((this.stage !==3)&&(this.stage !==4))&&(this.stage !==8)))){return false;
}if(this.lies){(this.shaken=2.5999999046325684);
(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
this.Asked(e);
}
if((this.shaken<=0)){return false;
}(this.shaken=$f(this.shaken - e));
if((this.dropped<=2)){return true;
}(this.slips=($2=this.slips,((1>$2)?1:$2)));
this.Turns(14);
return true;
}
}
get Slack(){{return(((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path));
}
}
Slips(e){let $1,$2,$3,$4;{if((this.since<1.5)){return;
}if((this.slips===0)){(this.slips=1);
(this.lift=0);
(this.lifts=2);
(this.falling=0.4000000059604645);
}
(this.hung=($1=this.hung,$2=$f(e*1.600000023841858),((Math.abs($f(0.20000000298023224 - $1))<=$2)?0.20000000298023224:$f($1 + $f((($f(0.20000000298023224 - $1)>=0)?1:(-1))*$2)))));
(this.lean=($3=this.lean,$4=$f(e*2),((Math.abs($f(0 - $3))<=$4)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*$4)))));
this.Drops(e);
if(((Math.abs(this.falling)<0.1599999964237213)&&(this.load>200))){(this.asks=$f(this.asks + e));
}else{(this.asks=0);
}if((this.asks>0.5)){this.Turns(6);
}}
}
Step(e){let $1;{for(let aj of this.holders){{aj.Counts(e);
if(((((aj.overHand&&!this.lies)&&(this.outer>=0))&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.4000000059604645))&&(this.drop<=0))){(this.tugs=(this.tugs + 1|0));
}if(((aj.overHand&&!this.lies)&&(this.inHands<288))){(this.hauling=($1=$f(this.hauling + 0.41999998688697815),(($1<1)?$1:1)));
}}
}
let aB=_2q($i($round($f(e / 0.008333333767950535))),1,24);
{let as_=0;
for(;(as_<aB);(as_=(as_ + 1|0))){this.Part($f(e / $f(aB)));
}}
}
}
get StillOnTheBoards(){{return((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0));
}
}
Takes(ao){let $1;{let aj=this.Holder(ao);
if(((aj !=null)||(ao===this.outer))){return aj;
}if(((this.stage===0)||((this.stage>=13)&&(this.stage !==13)))){return null;
}(aj=($1=new _c(),($1.id=ao),$1));
this.holders.push(aj);
return aj;
}
}
Told(){{return [$f(this.stage),this.since,this.outBy,this.drop,this.falling,this.lean,this.paid,this.load,this.inHands,this.runs,this.wound,this.lift,this.hung,this.water,this.low,this.blown,this.gust.front,$f(this.lifts),$f(this.slips),$f(this.tugs),$f(this.word),$f(this.creaks),$f(this.outer),(this.lies?1:0),(this.held?1:0),$f(this.gust.many),this.now,this.shaken];
}
}
Turns(x){{(this.stage=x);
(this.since=0);
(this.asks=0);
}
}
Waits(e,aC){{if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>aC)){(this.asks=0);
return false;
}
(this.asks=$f(this.asks + e));
if(((this.asks>1.2999999523162842)&&(this.outer<0))){this.Pulls(2);
(this.asks=(-4.199999809265137));
}
return true;
}
}
Winds(){let $1;{let aj=this.First;
if((aj==null)){(this.wound=0);
return;
}
if(((this.backWas !==0)&&!this.lies)){(this.wound=_1e(this.wound,this.backWas,this.asideWas,aj.back,aj.aside,$f(this.outBy + this.lean)));
}if(this.lies){(this.wound=0);
}($1=[aj.back,aj.aside],(this.backWas=$1[0]),(this.asideWas=$1[1]));
}
}
}
class _e{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(aD){{if(((!aD||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(ao){{{let as_=(this.asked.length - 1|0);
for(;(as_>=0);(as_=(as_ - 1|0))){if(($at(this.asked,as_)===ao)){$removeAt(this.asked,as_);
}}}
}
}
KnowsAll(){{for(let ao of this.sat){{if(!this.asked.includes(ao)){this.asked.push(ao);
}}}
}
}
Shows(aE,aF,V){{(this.Now=aE);
(this.About=aF);
(this.left=V);
}
}
Sits(aG,D){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((aG>=0)){this.Shows(3,aG,4);
}else{if(((D===0)&&(this.Now===2))){(this.left=0);
}else{if((((D>0)&&(D !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(aH,aI,aJ){{if(((((this.Now===1)&&(aH||!_1p(aJ,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((aH||(aI<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aI,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(aK,aH,aJ,r){let $1,$2,$3,$4;{(r=((0>r)?0:r));
(this.sinceAsked=$f(this.sinceAsked + r));
let aG=(-1);
let aI=(-1);
let D=0;
{let as_=(this.sat.length - 1|0);
for(;(as_>=0);(as_=(as_ - 1|0))){if(!_1p(aJ,$at(this.sat,as_))){if(_1q(aJ,$at(this.sat,as_))){(aG=$at(this.sat,as_));
}this.Forgets($at(this.sat,as_));
$removeAt(this.sat,as_);
}
}}
for(let aL of aJ){{if(!aL.asks){(D=(D +(aL.told?101:100)|0));
continue;
}
if(!this.sat.includes(aL.id)){this.sat.push(aL.id);
}if(((aI<0)&&!this.asked.includes(aL.id))){(aI=aL.id);
}}
}
if(aK){this.Sits(aG,D);
}else{this.Stands(aH,aI,aJ);
}(this.Told=((!aK&&(this.sat.length>0))&&(aI<0)));
(this.upWas=(aK?D:0));
(this.left=($1=$f(this.left - r),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(r / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(aM,r){let $1;{(this.holds=(aM?($1=$f(this.holds - r),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _f{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _f();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _g{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(m,aN,p,r){{let ap=((m>0)&&(aN>=m));
if((ap&&!this.Everybody)){(this.AtSea=(p>0));
}if(!ap){(this.AtSea=false);
}(this.SatFor=(ap?$f(this.SatFor +((0>r)?0:r)):0));
(this.Everybody=ap);
}
}
$new(){this.$new_Hurry_PassingTime(new _6(),new _9());
{}
return this;}
$new_Hurry_PassingTime(aO,aP){{(this.hurry=aO);
(this.passing=aP);
}
return this;}
StepAshore(m,aN,o,p,q,r,s,t,u){{return this.passing.Step(m,((this.AtSea||(this.hurry.Times>1))?0:aN),o,p,q,r,s,t,u,$f(4 + $f($f(8 - 4)*_2r($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _h{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(aQ,aR,aS,aT,r){let $1,$2,$3;{(r=((0>r)?0:r));
let aU=(this.answered>0);
(this.answered=($1=$f(this.answered - r),((0>$1)?0:$1)));
if(!aQ){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let aV=((!this.sat||(($2=_2t(this.yaw,aS),Math.abs($2))>8))||(Math.abs($f(this.pitch - aT))>8));
if(aV){(this.yaw=aS);
(this.pitch=aT);
}
(this.sat=true);
if(this.Roused){return false;
}if(aU){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + r));
if((((!aV||aR)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((aV&&!aR)?0:$f(this.Still + r)));
if((this.Still<(aR?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _i{
constructor(){this.before=new _v();this.stand=new $Table();this.stepped=false;this.wished=new _v();}
Given(aW){let $1,$2,$3;{let aX;let ai=0;
if(($2=this.stand.read(aW,($1={v:null}),null),(aX=$1.v),$2)){{let as_=0;
for(;(as_<aX.at.length);(as_=(as_ + 1|0))){(ai=($3=$at(aX.room,as_).given,((ai>$3)?ai:$3)));
}}
}return ai;
}
}
Stand(aW,aY,aZ){let $1,$2;{let aX;if(((aY==null)||(aY.length===0))){this.stand.delete(aW);
return;
}
if(!($2=this.stand.read(aW,($1={v:null}),null),(aX=$1.v),$2)){this.stand.set(aW,(aX=new _k()));
}(aX.at=aY);
(aX.faces=aZ);
if((aX.room.length<aY.length)){(aX.room=$sized(aX.room,aY.length,()=>new _j(),true));
}}
}
Step(aY,Z,e,ba,bb){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return Z;
}let bc=new _u().$new(Z.x,Z.z).magnitude;
let bd=((this.stepped&&(bc>9.999999747378752E-06))&&(new _u().$new($f(aY.x - this.before.x),$f(aY.z - this.before.z)).magnitude<$f(0.30000001192092896*new _u().$new(this.wished.x,this.wished.z).magnitude)));
let be=null;
for(let aX of this.stand.values()){{{let as_=0;
for(;(as_<aX.at.length);(as_=(as_ + 1|0))){let bf=$at(aX.room,as_);
if((bf.met&&bd)){(bf.stuck=$f(bf.stuck + e));
if(((bf.stuck>0.10000000149011612)&&!bf.turned)){($1=[true,(-bf.side|0),0],(bf.turned=$1[0]),(bf.side=$1[1]),(bf.stuck=$1[2]));
}else{if((bf.turned&&((be??(be=((bb==null)||bb(_3k(Z,bc)))))===true))){(bf.given=($2=$f(bf.given + $f(e /((bf.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bf.met){($3=[($4=$f(bf.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bf.turned&&(bf.given>0))],(bf.given=$3[0]),(bf.stuck=$3[1]),(bf.turned=$3[2]));
}}(bf.met=false);
}
}
}}
($5=[aY,Z,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let K=0;
for(;(K<2);(K=(K + 1|0))){for(let aX of this.stand.values()){{{let as_=0;
for(;(as_<aX.at.length);(as_=(as_ + 1|0))){let bf=$at(aX.room,as_);
if((Math.abs($f($at(aX.at,as_).y - aY.y))>1.399999976158142)){continue;
}if((aX.faces !=null)){let bg=$at(aX.faces,as_);
(Z=_1w(aY,Z,bg.at,($6=$f($f(bg.at.y - aY.y)- ba),$7=bf.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_2r($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bf));
}
(Z=_1w(aY,Z,$at(aX.at,as_),$f(0.46000000834465027*_2r($f(2 - bf.given))),$f(2*e),bf));
}
}
}}
}}
return Z;
}
}
}
class _j{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _j();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _k{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _j());}
}
class _l{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _l();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _m{
constructor(){this.canopies=[];this.rooms=[];}
}
class _n{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _n();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(z){{let bh=this.Inside(z);
return((((Math.abs($at(bh,0))<=$at(this.size,0))&&(Math.abs($at(bh,2))<=$at(this.size,2)))&&($at(bh,1)>=(-0.3)))&&($at(bh,1)<=$at(this.size,1)));
}
}
Inside(z){{let A=($at(z,0)- $at(this.at,0));
let B=($at(z,2)- $at(this.at,2));
return [((A*this.cos)-(B*this.sin)),($at(z,1)- $at(this.at,1)),((A*this.sin)+(B*this.cos))];
}
}
$new(aY,bi,bj,bk,bl){{(this.at=aY);
(this.size=bi);
(this.sin=bj);
(this.cos=bk);
(this.doors=bl);
}
return this;}
}
class _o{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _p{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _q{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _r{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _r();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _s{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _s();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _t{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _t();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(bf,bm,O,N){{(this.r=bf);
(this.g=bm);
(this.b=O);
(this.a=N);
}
return this;}
get linear(){let $1,$2,$3;{return new _t().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _u{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _u();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bn=this.magnitude;
if((bn>9.999999747378752E-06)){this.$set(_3f(this.$copy(),bn));
}else{this.$set(_3g());
}}
}
$new(A,bo){{(this.x=A);
(this.y=bo);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bp=new _u().$new(this.x,this.y);
bp.Normalize();
return bp;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _v{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _v();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(A,bo,B){{(this.x=A);
(this.y=bo);
(this.z=B);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _w{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _w();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _x{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _x();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(bq){let $1,$2;{let N=($1=$f($f(Math.abs($f(this.x - bq.x))- this.w)- bq.w),((0>$1)?0:$1));
let O=($2=$f($f(Math.abs($f(this.y - bq.y))- this.h)- bq.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(N*N)+ $f(O*O))));
}
}
In(br){{return(($f(Math.abs(this.x)- this.w)<$f(br*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(bq){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(bq.x + bq.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(bq.x - bq.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(bq.y + bq.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(bq.y - bq.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _y{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _z{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _z();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _10{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _11{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _11();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _12{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _v();this.hem=0;this.placed=false;this.pos=new _u();this.share=0;this.side=0;this.size=(-1);this.x=new _13();this.xs=[];this.y=new _13();this.ys=[];}
Best(ap,al,aH){let $1,$2,$3,$4;{$sorts(ap,((N,O)=>{{return $less(N[0],O[0]);
}
}));
let bs=Infinity;
{let as_=0;
for(;((as_<ap.length)&&(as_<10));(as_=(as_ + 1|0))){let aY,O,U,M;let bt=$f($at(ap,as_)[0] +((($1=aH)==null?null:$1($at(ap,as_)[1]))??0));
if((bt>=bs)){continue;
}(bs=bt);
($2=$at(ap,as_),(aY=$2[1]),(O=$2[2]),(U=$2[3]),(M=$2[4]));
($3=[O,U,M],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_43(aY.x,aY.w,al.x,al.w),_43(aY.y,aY.h,al.y,al.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(aE,h,bu,al,bv,bw,aH){let $1;{let ap=[];
for(let O of _40(aE,$f($f($f($f(bu.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let U of _4g){{let aX,aj;if(((U<1)&&($f(bw*U)<0.025974001735448837))){continue;
}($1=this.Sized(O,bw,U,h,bu.aspect),(aX=$1[0]),(aj=$1[1]));
this.Weigh(ap,O,aX,aj,U,al,bv,bu.aspect);
}
}
}}
this.Best(ap,al,aH);
}
}
Hang(aX,aj,bu,bx,aZ,e){let $1,$2,$3,$4,$5,$6,$7;{let al=bu.Box(bx.at,_4f,bx.size);
if((!this.placed||(this.aspect !==bu.aspect))){let ap=[];
this.Weigh(ap,null,aX,aj,1,al,aZ,bu.aspect);
if((ap.length===0)){return null;
}this.Best(ap,al,null);
(this.aspect=bu.aspect);
}
let by=this.Keep(new _u().$new(($1=this.x,$2=al.x,$3=al.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + aX)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=al.y,$6=al.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + aj)+ $4.gap))):$f($5 + $f($4.gap*$6))))),aX,aj,al,aZ,bu.aspect);
(this.pos=(this.placed?_3a(this.pos,by,$f(1 - $f(Math.exp($f((-5)*e))))):by));
(this.placed=true);
let aY=this.Keep(this.pos,aX,aj,al,aZ,bu.aspect);
return($7=new _x(),($7.x=aY.x),($7.y=aY.y),($7.w=aX),($7.h=aj),($7.ahead=al.ahead),($7.far=al.far),($7.much=1),$7);
}
}
Keep(by,aX,aj,al,bv,br){let $1,$2,$3,$4,$5;{let bz=($1=$f($f($f(br*0.5)- 0.03999999910593033)- aX),((0>$1)?0:$1));
let bA=($2=$f(0.46000000834465027 - aj),((0>$2)?0:$2));
let bB=($3=new _x(),($3.x=_2p(by.x,(-bz),bz)),($3.y=_2p(by.y,(-bA),bA)),($3.w=aX),($3.h=aj),$3);
if((_42(bB,bv)<=0)){return new _u().$new(bB.x,bB.y);
}this.Rooms(aX,aj,al,bv,br,bB);
let bs=Infinity;
let bC=new _u().$new(bB.x,bB.y);
for(let bD of this.xs){{for(let bE of this.ys){{let bF=_42(($4=new _x(),($4.x=bD),($4.y=bE),($4.w=aX),($4.h=aj),$4),bv);
let bt=$f($f($f(bF*4000)+((bF>0)?60:0))+ new _u().$new($f(bD - bB.x),$f(bE - bB.y)).magnitude);
if((bt<bs)){($5=[bt,new _u().$new(bD,bE)],(bs=$5[0]),(bC=$5[1]));
}}
}
}}
return bC;
}
}
PlaceLine(aE,h,bu,bx,aZ,bi,e,aH){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let aX,aj,bG;(this.head=((this.placed&&(($1=_3j(bx.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_3i(this.head,bx.at,$f(1 - $f(Math.exp($f((-9)*e))))):bx.at));
let al=bu.Box(this.head,_4f,bx.size);
let bv=aZ;
let bH=bu.Box(bx.at,_4e,$f(bx.size*1.1200000047683716));
(bH.much=3);
if((($f(Math.abs(bH.x)- bH.w)<$f(bu.aspect*0.5))&&($f(Math.abs(bH.y)- bH.h)<0.5))){bv.push(bH.$copy());
}let bw=($2=$at(_4b,_2q(bi,0,(_4b.length - 1|0))),_2p($f($f(0.05999999865889549*$2)/ $f($f(2*($3=al.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bu.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bu.aspect))||(this.size !==bi))){this.Choose(aE,h,bu,al,bv,bw,aH);
}($5=[bi,bu.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bw,this.share,h,bu.aspect),(aX=$6[0]),(aj=$6[1]),(bG=$6[2]));
(this.em=bG);
let by=this.Keep(new _u().$new(($7=this.x,$8=al.x,$9=al.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + aX)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=al.y,$12=al.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + aj)+ $10.gap))):$f($11 + $f($10.gap*$12))))),aX,aj,al,bv,bu.aspect);
if(!this.placed){(this.pos=by);
}(this.placed=true);
let bI=((_3e(by,this.pos).magnitude<0.029999999329447746)?by:_3a(this.pos,by,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bI,aX,aj,al,bv,bu.aspect));
return($13=new _x(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=aX),($13.h=aj),($13.ahead=al.ahead),($13.far=al.far),($13.much=1),$13);
}
}
Rooms(aX,aj,al,bv,br,bJ){let $1;{let aL;const bK=(bp)=>{{this.xs.push(_2p(bp,(-bz),bz));
return;
}
};
const bL=(bp)=>{{this.ys.push(_2p(bp,(-bA),bA));
return;
}
};
const bM=(O)=>{{{let M=(-1);
for(;(M<2);(M=(M + 2|0))){bK($f(O.x + $f($f(M)*$f($f(O.w + aX)+ 0.012000000104308128))));
bL($f(O.y + $f($f(M)*$f($f(O.h + aj)+ 0.012000000104308128))));
}
}
return;
}
};
let bz=$f($f($f(br*0.5)- 0.03999999910593033)- aX);
let bA=$f(0.46000000834465027 - aj);
(this.xs.length=0);
(this.ys.length=0);
if(((bz<0)||(bA<0))){return;
}bM(al);
bK(al.x);
bL($f(al.y - $f(0.6000000238418579*al.h)));
bL(al.y);
bL($f(al.y + $f(0.5*al.h)));
for(let O of bv){{bM(O);
}}
if(($1=bJ,($1 !=null&&((aL=$1),true)))){bK(aL.x);
bL(aL.y);
}
{let U=(-2);
for(;(U<3);(U=(U + 1|0))){bK($f($f($f(U)*0.5)*bz));
bL($f($f($f(U)*0.5)*bA));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(O,bw,U,h,br){let $1,$2,$3;{let bG=$f(($3=($1=$f(bw*U),$2=$f($f($f(br - 0.07999999821186066)/ $f(O.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(O.wide*0.5)+ this.hem)*bG),$f($f($f($f($f(O.lines)*1.2400000095367432)*0.5)+ this.hem)*bG),bG];
}
}
Weigh(ap,O,aX,aj,U,al,bv,br){let $1,$2,$3;{this.Rooms(aX,aj,al,bv,br,null);
for(let bD of this.xs){{for(let bE of this.ys){{let aY=($1=new _x(),($1.x=bD),($1.y=bE),($1.w=aX),($1.h=aj),($1.ahead=al.ahead),($1.far=al.far),$1);
let bF=_42(aY,bv);
let M=(($f(bD - aX)>=$f(al.x + al.w))?1:(($f(bD + aX)<=$f(al.x - al.w))?(-1):0));
let bN=($f(bE + aj)<=$f(al.y - $f(al.h*0.5)));
let bB=(al.far<1.7000000476837158);
let bt=$f($f($f($f($f($f($f($f($f($f($f(bF*4000)+((bF>0)?60:0))+ $f(aY.Apart(al)*7))+ $f(($2=$f($f(2*aX)- $f(br*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((O==null)?0:$f($f($f(($3=(O.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(O.uneven*0.30000001192092896))))+ $f($f(1 - U)*3))+((M !==0)?$f(Math.abs($f(bE - al.y))*0.800000011920929):(bN?0.1599999964237213:0.10000000149011612)))+(((bB&&(M===0))&&!bN)?6:0))+(((bB&&(M !==0))&&($f(bE - aj)>al.y))?2:0))-(((M !==0)&&(((al.x>0)?(-1):1)===M))?0.05000000074505806:0))+ $f(Math.abs(bD)*0.05000000074505806));
ap.push([bt,aY,O,U,M]);
}
}
}}
}
}
}
class _13{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _13();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(bO,O,bP){{return((this.s !==0)?$f(O + $f($f(this.s)*$f($f(bP + bO)+ this.gap))):$f(O + $f(this.gap*bP)));
}
}
}
class _14{
constructor(){this.ahead=new _v();this.aspect=0;this.eye=new _v();this.right=new _v();this.tall=0;this.up=new _v();}
$copy(){const o=new _14();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(aY,bO,bi){let $1,$2,$3,$4,$5;{let bQ=_3j(aY,this.eye);
let S=_3h(bQ,this.ahead);
let A=_3h(bQ,this.right);
let bo=_3h(bQ,this.up);
let U=$f(bi / $f($f(2*this.tall)*($1=$f(S - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let O=($2=new _x(),($2.w=$f(bO.x*U)),($2.h=$f(bO.y*U)),($2.ahead=S),($2.far=$f(Math.sqrt($f($f($f(bQ.x*bQ.x)+ $f(bQ.y*bQ.y))+ $f(bQ.z*bQ.z))))),($2.much=1),$2);
if((S>0.11999999731779099)){($3=[$f(A / $f($f(S*2)*this.tall)),$f(bo / $f($f(S*2)*this.tall))],(O.x=$3[0]),(O.y=$3[1]));
}else{($4=[((A<0)?(-9):9),_2p($f(bo / $f($f(($5=Math.abs(A),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(O.x=$4[0]),(O.y=$4[1]));
}return O;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bR,bS,bT,D,bU,br){let $1;{($1=[bR,bS,bT,D,bU,br],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _15(aY,bV,bW){{let bX=new _u().$new($f(aY.x - bV.x),$f(aY.z - bV.z));
let bY=$f(Math.atan2(bX.x,bX.y));
let bs=$f(bX.magnitude + 0.03999999910593033);
{let U=0;
for(;(U<2);(U=(U + 1|0))){for(let N of _44){{let al=_3b(new _u().$new($f(Math.sin($f(bY + N))),$f(Math.cos($f(bY + N)))),((U===0)?0.44999998807907104:0.30000001192092896));
if((((_3c(bX,al).magnitude>bs)&&bW($f(aY.x + $f(al.x*0.5)),$f(aY.z + $f(al.y*0.5))))&&bW($f(aY.x + al.x),$f(aY.z + al.y)))){return al;
}}
}
}}
return null;
}
}
function _16(aY,bZ,an,bV){{let x=new _u().$new($f(bV.x - aY.x),$f(bV.z - aY.z));
let ca=x.magnitude;
if(((((ca>2.3499999046325684)||(Math.abs($f(bV.y - aY.y))>1.600000023841858))||(_39(x,bZ)<=0))||(Math.abs($f($f(x.x*bZ.y)- $f(x.y*bZ.x)))>=0.8999999761581421))){return 1;
}return _2r($f($f($f(ca - 1.2000000476837158)- $f(an*0.029999999329447746))/ 0.5499999523162842));
}
}
function _17(A,bo,B,cb){{{let aj=((((Math.imul((A>>>0),374761393)>>>0)+(Math.imul((bo>>>0),668265263)>>>0)>>>0)+(Math.imul((B>>>0),2147483647)>>>0)>>>0)+(Math.imul((cb>>>0),2246822519)>>>0)>>>0);
(aj=(Math.imul(((aj ^(aj>>>13))>>>0),1274126177)>>>0));
(aj=((aj ^(aj>>>16))>>>0));
(aj=(Math.imul(((aj ^(aj>>>15))>>>0),2246822519)>>>0));
(aj=((aj ^(aj>>>13))>>>0));
return $f($f(((aj&16777215)>>>0))/ 16777215);
}
}
}
function _18(cc,cd,ce){{let cf=1;
let cg=$f(1.2999999523162842 + ce);
let ch=$f(cd - 1);
let ci=$f(cc - 1.2999999523162842);
return $f(Math.atan2($f($f(cf*ci)- $f(cg*ch)),$f($f(cf*ch)+ $f(cg*ci))));
}
}
function _19(cc,cd,ce){{return $f(Math.sqrt($f($f(cd*cd)+ $f($f(cc + ce)*$f(cc + ce)))));
}
}
function _1a(cj,ck,cl){{return $f($f(cj*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_2r($f(ck / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(cl)))));
}
}
function _1b(K){{return $f(Math.exp($f((-0.4000000059604645)*Math.abs(K))));
}
}
function _1c(cc,cd,ce,ck,cl){let $1,$2;{let Q=$f(Math.sqrt($f($f(cd*cd)+ $f($f(cc + ce)*$f(cc + ce)))));
if((cl !==0)){(Q=$f($f($f(Math.sqrt($f($f(1*1)+ $f($f(1.2999999523162842 + ce)*$f(1.2999999523162842 + ce)))))+($1=$f(cc - 1.2999999523162842),$2=$f(cd - 1),$f(Math.sqrt($f($f($2*$2)+ $f($f($1 + 0)*$f($1 + 0)))))))+ $f(0.09000000357627869*Math.abs(cl))));
}return $f(Q +((0>ck)?0:ck));
}
}
function _1d(ck){{return $f(1.5707963705062866*_2r($f(ck / 0.800000011920929)));
}
}
function _1e(b,cm,cn,cc,cd,ce){let $1,$2,$3,$4,$5,$6;{let co=($1=$f(1.2999999523162842 + ce),$2=$f(cd - 1),$3=$f(cc - 1.2999999523162842),$f(Math.atan2($f($f(1*$3)- $f($1*$2)),$f($f(1*$2)+ $f($1*$3)))));
let cp=($4=$f(1.2999999523162842 + ce),$5=$f(cn - 1),$6=$f(cm - 1.2999999523162842),$f(Math.atan2($f($f(1*$6)- $f($4*$5)),$f($f(1*$5)+ $f($4*$6)))));
if((b===0)){let be=(($f(cc - 1.2999999523162842)>0.05000000074505806)&&($f(cm - 1.2999999523162842)>0.05000000074505806));
return(((be&&($f(cp*co)<0))&&(Math.abs($f(cp - co))<1.5))?co:0);
}
let cq=$f(co - cp);
if((cq>3.1415927410125732)){(cq=$f(cq - 6.2831854820251465));
}if((cq<(-3.1415927410125732))){(cq=$f(cq + 6.2831854820251465));
}let R=$f(b + cq);
return(($f(R*b)<=0)?0:_2p(R,(-19),19));
}
}
function _1f(cr,aL,cs,ct){let $2,$3,$4;{const cu=()=>{let $1;{return $f(aL.syllable*$f(1 + $f(aL.spread*$f($f(2*ct(($1=cv,(cv=($1 + 1|0)),$1)))- 1))));
}
};
let cw=[];
let aq=aL.before;
let cv=0;
{let U=0;
for(;(U<$i(aL.lead));(U=(U + 1|0))){let cx=cu();
cw.push(($2=new _8(),($2.at=aq),($2.seconds=cx),($2.pitch=cs),($2.loud=$f(aL.loud*0.5)),$2));
(aq=$f(aq + cx));
}
}
if((aL.lead>0)){(aq=$f(aq + aL.leadGap));
}let cy=_1i(cr);
let cz=0;
{let cA=0;
for(;(cA<cy.length);(cA=(cA + 1|0))){let cB,cC;($3=$at(cy,cA),(cB=$3[0]),(cC=$3[1]));
let cD=0;
for(let aX of cB){{(cD=(cD + _1k(aX)|0));
}}
let aY=0;
{let cE=0;
for(;(cE<cB.length);(cE=(cE + 1|0))){let cF=_1k($at(cB,cE));
let cG=_1j($at(cB,cE));
let cH=((cF===1)&&_1g($at(cB,cE)));
{let U=0;
for(;(U<cF);(U=(U + 1|0)),(aY=(aY + 1|0))){let cx=cu();
let cI=((aL.stress==="first")?(U===0):((aL.stress==="last")?(U===(cF - 1|0)):false));
let cJ=((cD - 1|0)- aY|0);
let cK=cs;
if((cC&&(cJ<2))){(cK=$f(cK + $f($f(aL.question*$f((2 - cJ|0)))/ 2)));
}else{if((!cC&&(cJ<3))){(cK=$f(cK + $f($f(aL.fall*$f((3 - cJ|0)))/ 3)));
}}let cL=$f($f(aL.loud*((cI||(aL.stress==="even"))?1:0.75))*((Math.imul(aY,2)>=cD)?aL.second:1));
cw.push(($4=new _8(),($4.at=aq),($4.seconds=cx),($4.pitch=cK),($4.loud=cL),($4.stressed=cI),($4.small=cH),($4.ends=(cJ===0)),($4.word=cz),($4.sentence=cA),($4.onset=$at(cG,U)[0]),($4.vowel=$at(cG,U)[1]),$4));
(aq=$f(aq + cx));
}
}
(cz=(cz + 1|0));
if((cE<(cB.length - 1|0))){(aq=$f(aq + aL.wordGap));
if(_1z($at(cB,cE))){(aq=$f(aq + aL.afterNumber));
}}
}
}
if((cA<(cy.length - 1|0))){(aq=$f(aq + aL.sentenceGap));
}}
}
return cw;
}
}
function _1g(cM){{return Murmur_smallWords.has($trim($lower(cM),[46,44,63,33,59,58,39]));
}
}
function _1h(cw){let $1;{return((cw.length===0)?0:($1=$at(cw,(cw.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1i(cN){{let ap=[];
let cr=[];
for(let cO of cN.split($char(32))){{if((cO.length===0)){continue;
}if((_1k(cO)>0)){cr.push(cO);
}let cP=$code(cO,(cO.length - 1|0));
if((((cP===46)||(cP===63))||(cP===33))){if((cr.length>0)){ap.push([cr,(cP===63)]);
}(cr=[]);
}
}
}
if((cr.length>0)){ap.push([cr,false]);
}return ap;
}
}
function _1j(cM){{let ap=[];
for(let cQ of $lower(cM).split($char(45))){{let by=_1k(cQ);
let bX=ap.length;
let cR=32;
let cp=32;
for(let L of $chars(cQ)){{if(!$letter(L)){continue;
}if(("aeiouy".indexOf($char(L))<0)){(cR=L);
}else{if(("aeiouy".indexOf($char(cp))<0)){if(((ap.length - bX|0)<by)){ap.push([cR,L]);
}(cR=32);
}
}(cp=L);
}
}
{while((((ap.length - bX|0)<by))){ap.push([cR,101]);
}}
}
}
return ap;
}
}
function _1k(cM){{let cv=0;
for(let cQ of $lower(cM).split($char(45))){{let cS=0;
let cT=0;
let cU=false;
for(let L of $chars(cQ)){{if(!$letter(L)){continue;
}(cT=(cT + 1|0));
let bp=("aeiouy".indexOf($char(L))>=0);
if((bp&&!cU)){(cS=(cS + 1|0));
}(cU=bp);
}
}
if((cT===0)){continue;
}let cV=$text($chars(cQ).filter((v)=>$letter(v)));
if((((cS>1)&&cV.endsWith("e"))&&!cV.endsWith("le"))){(cS=(cS - 1|0));
}(cv=(cv + Math.max(1,cS)|0));
}
}
return cv;
}
}
function _1l(m,n,o,p,s,v){{if((((m<=0)||(n<m))||(p>0))){return 1;
}return((o>=m)?(Number.isNaN(s)?30:_2p(s,4,60)):v);
}
}
function _1m(cC){{return(Number.isNaN(cC)?30:_2p(cC,4,60));
}
}
function _1n(A){{(A=_2r(A));
return $f($f(A*A)*$f(3 - $f(2*A)));
}
}
function _1o(ac){{return $dl(Math.floor((ac*60)));
}
}
function _1p(aJ,ao){{for(let aL of aJ){{if((aL.id===ao)){return aL.asks;
}}}
return false;
}
}
function _1q(aJ,ao){{for(let aL of aJ){{if((aL.id===ao)){return true;
}}}
return false;
}
}
function _1r(cW){{return $f(4 + $f($f(8 - 4)*_2r($f($f(cW - 15)/ 15))));
}
}
function _1s(cX){{return((cX&8)!==0);
}
}
function _1t(cY,aK,cZ,da){{return(((cY|(aK?8:0))|(cZ?16:0))|(da?32:0));
}
}
function _1u(cX){{return((cX&32)!==0);
}
}
function _1v(cX){{return((cX&16)!==0);
}
}
function _1w(aY,Z,db,dc,dd,bf){let $1,$2;{let bX=new _u().$new($f(aY.x - db.x),$f(aY.z - db.z));
let al=new _u().$new(Z.x,Z.z);
let b=bX.magnitude;
let f=al.sqrMagnitude;
if((((dc<=0)||(f<1.000000013351432E-10))||(_39(bX,al)>=0))){return Z;
}let F=_2r($f((-_39(bX,al))/ f));
let bs=_3c(bX,_3b(al,F)).magnitude;
let de=($1=$f(b + dd),((dc<$1)?dc:$1));
if((bs>=$f(de - 9.999999747378752E-06))){return Z;
}(bf.met=true);
let bY=((b>9.999999747378752E-05)?_3f(bX,b):_3d(al.normalized));
let g=new _u().$new(bY.y,(-bY.x));
let an=al.magnitude;
let df=_39(al,g);
if(((bf.side===0)||(!bf.turned&&(Math.abs(df)>$f(0.30000001192092896*an))))){(bf.side=((df<0)?(-1):1));
}if(($f(df*$f(bf.side))<$f(0.800000011920929*an))){(df=$f($f(0.800000011920929*an)*$f(bf.side)));
}let x=_3c(bX,_3b(g,df));
if((x.magnitude<de)){(x=_3b(x.normalized,de));
}let dg=_3e(x,bX);
let ai=($2=((b<dc)?dd:0),((an>$2)?an:$2));
if((dg.magnitude>ai)){(dg=_3b(dg.normalized,ai));
}return new _v().$new_Single_Single_Single(dg.x,Z.y,dg.y);
}
}
function _1x(dh){{return $f(0.46000000834465027*_2r($f(2 - dh)));
}
}
function _1y(D,dh){let $1,$2,$3,$4;{let Q=$f(Math.sqrt(($1=$f(0.5625 - $f(D*D)),((0>$1)?0:$1))));
let di=$f(0.5600000023841858*($2=$f(Q / 0.75),((1<$2)?1:$2)));
return((dh<=1)?($3=$f($f(Q + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(di - $3)*_2r(dh)))):$f(di*($4=$f(2 - dh),((0>$4)?0:$4))));
}
}
function _1z(cM){{let aX=$lower($trim(cM,[46,44,63,33,59,58]));
for(let cQ of aX.split($char(45))){{if(((cQ.length>0)&&((((_47.indexOf(cQ)>0)||(_48.indexOf(cQ)>1))||(cQ==="hundred"))||(cQ==="thousand")))){return true;
}}}
return false;
}
}
function _20(dj,aY){{if((aY<=$at($at(dj,0),0))){return $at($at(dj,0),1);
}{let as_=1;
for(;(as_<dj.length);(as_=(as_ + 1|0))){let N=$at(dj,(as_ - 1|0));
let O=$at(dj,as_);
if((aY<$at(O,0))){return($at(N,1)+((($at(O,1)- $at(N,1))*(aY - $at(N,0)))/($at(O,0)- $at(N,0))));
}}
}
return $at($at(dj,(dj.length - 1|0)),1);
}
}
function _21(M,R){let $1;{let N;let ah=(M.over?R.over:1);
if((M.air==null)){return ah;
}let dk=(($1=R.air,($1 !=null&&((N=$1),true)))?N:0.5);
return(ah*Math.max(0,Math.min(1,((dk - $at(M.air,0))/($at(M.air,1)- $at(M.air,0))))));
}
}
function _22(dl,dm){let $1,$2,$3;{let bC=(-1);
let dn=0;
{let as_=0;
for(;(as_<dl.canopies.length);(as_=(as_ + 1|0))){let L=$at(dl.canopies,as_);
if(($at(L,1)<($at(dm,1)+ 1))){continue;
}let ah=Math.max(0,Math.min(1,((1.25 -(($1=($at(L,0)- $at(dm,0)),$2=($at(L,2)- $at(dm,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(L,3)))/ 0.65)));
if((ah>dn)){($3=[as_,ah],(bC=$3[0]),(dn=$3[1]));
}}
}
return [bC,dn];
}
}
function _23(bp){{return Math.max(0,Math.min(1,bp));
}
}
function _24(bf,N,O,do_,dp){let $1;{let z=bf.Inside(N);
let bh=bf.Inside(O);
($1=[0,1],(do_.v=$1[0]),(dp.v=$1[1]));
{let as_=0;
for(;(as_<3);(as_=(as_ + 1|0))){let dq=((as_===1)?(-0.3):(-$at(bf.size,as_)));
let dr=$at(bf.size,as_);
let bQ=($at(bh,as_)- $at(z,as_));
if((Math.abs(bQ)<1E-06)){if((($at(z,as_)<dq)||($at(z,as_)>dr))){return false;
}continue;
}
let M=((dq - $at(z,as_))/ bQ);
let aq=((dr - $at(z,as_))/ bQ);
(do_.v=Math.max(do_.v,Math.min(M,aq)));
(dp.v=Math.min(dp.v,Math.max(M,aq)));
}
}
return(do_.v<dp.v);
}
}
function _25(ds){{return(16000*Math.pow(0.02812499925494194,ds));
}
}
function _26(bf,z){{let bC=9;
for(let bQ of bf.doors){{(bC=Math.min(bC,_29(bQ,z)));
}}
return bC;
}
}
function _27(dl,dm,aY){let $1,$2,$3;{let dt=0;
for(let bf of dl.rooms){{let do_,dp;if(!($3=_24(bf,dm,aY,($1={v:null}),($2={v:null})),(do_=$1.v),(dp=$2.v),$3)){continue;
}for(let aq of [do_,dp]){{if(((aq<=0)||(aq>=1))){continue;
}let du=_26(bf,[($at(dm,0)+(($at(aY,0)- $at(dm,0))*aq)),($at(dm,1)+(($at(aY,1)- $at(dm,1))*aq)),($at(dm,2)+(($at(aY,2)- $at(dm,2))*aq))]);
if(bf.Holds(dm)){(du=Math.min(du,_26(bf,dm)));
}(dt=(dt +(0.35 +(0.65*Math.max(0,Math.min(1,((du - 0.8)/ 2.6)))))));
}
}
if(((dt*0.75)>=1)){return 1;
}}
}
return(dt*0.75);
}
}
function _28(bB,ca,bQ,dv){{if((bQ>=ca)){return 0;
}let dw=Math.max(0,Math.min(1,((bQ -(ca*0.6))/(ca*0.4))));
return(((bQ<=bB)?1:Math.pow((bB / bQ),dv))*(1 -((dw*dw)*(3 -(2*dw)))));
}
}
function _29(N,O){{return Math.sqrt((((($at(N,0)- $at(O,0))*($at(N,0)- $at(O,0)))+(($at(N,1)- $at(O,1))*($at(N,1)- $at(O,1))))+(($at(N,2)- $at(O,2))*($at(N,2)- $at(O,2)))));
}
}
function _2a(A,B){{return Math.sqrt(((A*A)+(B*B)));
}
}
function _2b(ds){{return Math.pow(10,(((-12)*ds)/ 20));
}
}
function _2c(dx,dl,dm,R){let $10,$11,$12,$13,$14;{let dy,dn;const dz=(as_,dB,dC,ah)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let M=$at(dx.sounds,as_);
let dc=(M.place==="round");
let dA=(dc||(M.place==="canopy"));
let aY=(dc?_2h(dx,M,BigInt((Math.imul(as_,97)+ dB|0)),dC,dm,R):_2g(dx,M,dB,(dC??new _r()),dm,dy,dl));
if((aY==null)){return;
}let cL=(((((M.level*ah)*((($1=dC)==null?null:$1.loud)??1))*(dA?(dc?1:dn):_28(M.near,M.far,_29(aY,dm),M.steep)))*(M.wind?($2=R.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_21(M,R));
if((cL<0.004)){return;
}let ds=(dA?(dD?0.75:0):_27(dl,dm,aY));
let dE=(((!dD&&(dy>=0))&&!dA)&&(($3=($at(aY,0)- $at($at(dl.canopies,dy),0)),$4=($at(aY,2)- $at($at(dl.canopies,dy),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(dl.canopies,dy),3)));
(cL=(cL*(Math.pow(10,(((-12)*ds)/ 20))*(dE?(1 +(0.25*dn)):1))));
if((cL<0.004)){return;
}let dF=(dA?0:(dD?0.12:(0.06 +((dE?0.3:0.1)*dn))));
ap.push(($5=new _s(),($5.sound=as_),($5.spot=dB),($5.k=((($6=dC)==null?null:$6.k)??0n)),($5.stroke=(dC !=null)),($5.clip=M.clip),($5.at=aY),($5.loud=cL),($5.dull=ds),($5.wet=dF),($5.start=((($7=dC)==null?null:$7.start)??0)),($5.pitch=((($8=dC)==null?null:$8.pitch)??1)),($5.take=((($9=dC)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_22(dl,dm),(dy=$10[0]),(dn=$10[1]));
let dD=$list(dl.rooms).some((v)=>((bf)=>{{return bf.Holds(dm);
}
})(v));
let ap=[];
{let as_=0;
for(;(as_<dx.sounds.length);(as_=(as_ + 1|0))){let M=$at(dx.sounds,as_);
if((M.walks !=null)){continue;
}let dG=dx.clips.get(M.clip);
if(!Number.isNaN(M.when)){let dH;let dI=(($11=R.evening,($11 !=null&&((dH=$11),true)))?(dH - M.when):(-Infinity));
if(((dI>(-0.25))&&(dI<$at($at(dG.takes,0),1)))){dz(as_,0,($12=new _r(),($12.k=BigInt(R.jumps)),($12.start=(R.clock - dI)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let dJ=((M.high !=null)?_20(M.high,$at(dm,1)):1);
if((dJ<=0)){continue;
}{let dB=0;
for(;(dB<((($13=M.at)==null?null:$13.length)??((($14=M.paths)==null?null:$14.length)??1)));(dB=(dB + 1|0))){if((dG.takes==null)){dz(as_,dB,null,((_2i(M.hours,R.hour)*((M.wet !=null)?($at(M.wet,0)+(($at(M.wet,1)- $at(M.wet,0))*R.wet)):1))*dJ));
continue;
}
let dK=($most($list(dG.takes),((aq)=>{{return $at(aq,1);
}
}))*1.3);
for(let U of _2j(dx,as_,dB,(R.clock - dK),(R.clock + 0.25),R,dJ)){{if(((U.start +($at($at(dG.takes,U.take),1)/ U.pitch))>R.clock)){dz(as_,dB,U,1);
}}}
}
}
}
}
return $list($list($then($order(ap,((bp)=>{{return bp.loud;
}
}),-1),((bp)=>{{return bp.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _2d(P,N,O,cb){{{let aj=(((((((Math.imul((P>>>0),374761393)>>>0)^(Math.imul((N>>>0),668265263)>>>0))>>>0)^(Math.imul((O>>>0),1274126177)>>>0))>>>0)^(Math.imul((cb>>>0),1103515245)>>>0))>>>0);
(aj=(Math.imul(((aj ^(aj>>>15))>>>0),2246822519)>>>0));
(aj=(Math.imul(((aj ^(aj>>>13))>>>0),3266489917)>>>0));
return(((aj ^(aj>>>16))>>>0)/ 4294967296);
}
}
}
function _2e(aE,z){let $1;{let bC=$at(aE,0);
let bs=Infinity;
{let as_=1;
for(;(as_<aE.length);(as_=(as_ + 1|0))){let N=$at(aE,(as_ - 1|0));
let O=$at(aE,as_);
let A=($at(O,0)- $at(N,0));
let bo=($at(O,1)- $at(N,1));
let B=($at(O,2)- $at(N,2));
let dL=((A*A)+(B*B));
let aq=Math.max(0,Math.min(1,(((($at(z,0)- $at(N,0))*A)+(($at(z,2)- $at(N,2))*B))/((dL===0)?1:dL))));
let bh=[($at(N,0)+(A*aq)),($at(N,1)+(bo*aq)),($at(N,2)+(B*aq))];
let dM=_29(bh,z);
if((dM<bs)){($1=[bh,dM],(bC=$1[0]),(bs=$1[1]));
}}
}
return bC;
}
}
function _2f(aE,z){{return _29(_2e(aE,z),z);
}
}
function _2g(dx,M,dB,dN,dm,dy,dl){{if((M.at !=null)){return $at(M.at,dB);
}if((M.line !=null)){return _2e(M.line,dm);
}if((M.paths !=null)){let N=$at($at(M.paths,dB),0);
let O=$at($at(M.paths,dB),1);
return [($at(N,0)+(($at(O,0)- $at(N,0))*dN.along)),($at(N,1)+(($at(O,1)- $at(N,1))*dN.along)),($at(N,2)+(($at(O,2)- $at(N,2))*dN.along))];
}
if((dy<0)){return null;
}let L=$at(dl.canopies,dy);
if((M.place !=="rim")){return [($at(L,0)+(($at(dm,0)- $at(L,0))*0.6)),$at(L,1),($at(L,2)+(($at(dm,2)- $at(L,2))*0.6))];
}let bZ=(Math.atan2(($at(dm,2)- $at(L,2)),($at(dm,0)- $at(L,0)))+(2.4*(_2k(dx.seed,BigInt(dy),dN.k,9)- 0.5)));
return [($at(L,0)+(Math.cos(bZ)*$at(L,3))),($at(dm,1)- 1.4),($at(L,2)+(Math.sin(bZ)*$at(L,3)))];
}
}
function _2h(dx,M,bH,dC,dm,R){let $1;{let U;if(((M.scattered>0)&&($1=dC,($1 !=null&&((U=$1),true))))){let bZ=(6.283185307179586*_2k(dx.seed,bH,U.k,9));
let dM=(M.scattered*(1 +(1.5*_2k(dx.seed,bH,U.k,11))));
return [($at(dm,0)+(Math.sin(bZ)*dM)),($at(dm,1)+(dM*((0.9*_2k(dx.seed,bH,U.k,12))- 0.35))),($at(dm,2)+(Math.cos(bZ)*dM))];
}
return(((M.air==null)||(R.from==null))?dm:[($at(dm,0)+($at(R.from,0)*2)),($at(dm,1)+($at(R.from,1)*2)),($at(dm,2)+($at(R.from,2)*2))]);
}
}
function _2i(dO,dP){{if((dO==null)){return 1;
}let aj=(((dP % 24)+ 24)% 24);
{let as_=0;
for(;(as_<dO.length);(as_=(as_ + 1|0))){let N=$at(dO,as_);
let O=$at(dO,$rem((as_ + 1|0),dO.length));
let dK=((($at(O,0)- $at(N,0))+ 24)% 24);
let dH=(((aj - $at(N,0))+ 24)% 24);
if((dK===0)){(dK=24);
}if((dH<=dK)){return($at(N,1)+((($at(O,1)- $at(N,1))*dH)/ dK));
}}
}
return 0;
}
}
function _2j(dx,as_,dB,bX,x,R,dJ){let $1,$2;{let M=$at(dx.sounds,as_);
let dQ=[];
let bH=BigInt((Math.imul(as_,97)+ dB|0));
let au=(($1=M.paths)==null?null:$at($1,dB));
let S=((au !=null)?(_29($at(au,0),$at(au,1))/ M.pace):((M.bout !=null)?$at(M.bout,0):0));
let dc=((S>0)?(S +((M.rests>=0)?M.rests:$at(M.bout,1))):0);
let ah=(((_2i(M.hours,R.hour)*((M.wet !=null)?($at(M.wet,0)+(($at(M.wet,1)- $at(M.wet,0))*R.wet)):1))*(M.stirred?R.stirred:1))*dJ);
let bO=(dx.clips.get(M.clip).takes.length>>1);
let dR=((M.pitch !=null)?$at(M.pitch,0):0.95);
let h=((M.pitch !=null)?$at(M.pitch,1):1.06);
{let U=$l($dl(Math.floor((bX / M.every)))- 1n);
for(;((Number(U)*M.every)<=x);(U=$l(U + 1n))){let dS=((Number(U)+(M.loose*_2k(dx.seed,bH,U,1)))*M.every);
if(((dS<bX)||(dS>x))){continue;
}let f=0;
let dT=_2k(dx.seed,bH,U,2);
if((dc>0)){let dU=(dS +(dc*_2k(dx.seed,bH,0n,3)));
let dV=$dl(Math.floor((dU / dc)));
(f=((dU -(Number(dV)*dc))/ S));
if((f>1)){continue;
}if((_2k(dx.seed,bH,dV,4)<0.5)){(f=(1 - f));
}(dT=_2k(dx.seed,bH,dV,5));
}
if((dT>=ah)){continue;
}dQ.push(($2=new _r(),($2.spot=dB),($2.k=U),($2.start=dS),($2.along=f),($2.take=((bO>0)?(Math.imul(Number(BigInt.asIntN(32,(U&1n))),bO)+ $i(Math.floor((_2k(dx.seed,bH,U,6)*bO)))|0):0)),($2.pitch=(dR +((h - dR)*_2k(dx.seed,bH,U,7)))),($2.loud=(0.72 +(0.28*_2k(dx.seed,bH,U,8)))),$2));
}
}
return dQ;
}
}
function _2k(P,N,O,cb){{return _2d(P,Number(BigInt.asIntN(32,N)),Number(BigInt.asIntN(32,O)),cb);
}
}
function _2l(ac){{return((0.62 +(0.24*Math.sin(((ac*0.19)+(1.7*Math.sin((ac*0.037)))))))+(0.14*Math.sin(((ac*0.43)+ 2))));
}
}
function _2m(bg){{return Math.abs(bg);
}
}
function _2n(bo,A){{return $f(Math.atan2(bo,A));
}
}
function _2o(bg){{return $f(Math.ceil(bg));
}
}
function _2p(dW,dX,dY){{if((dW<dX)){(dW=dX);
}else{if((dW>dY)){(dW=dY);
}}return dW;
}
}
function _2q(dW,dX,dY){{if((dW<dX)){(dW=dX);
}else{if((dW>dY)){(dW=dY);
}}return dW;
}
}
function _2r(dW){{if((dW<0)){return 0;
}if((dW>1)){return 1;
}return dW;
}
}
function _2s(bg){{return $f(Math.cos(bg));
}
}
function _2t(dZ,ea){let $1;{let eb=($1=$f(ea - dZ),_2p($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((eb>180)){(eb=$f(eb - 360));
}return eb;
}
}
function _2u(ec){{return $f(Math.exp(ec));
}
}
function _2v(bg){{return $f(Math.floor(bg));
}
}
function _2w(bg){{return $i(Math.floor(bg));
}
}
function _2x(dW){{return((dW<=0.040449999272823334)?$f(dW / 12.920000076293945):$f(Math.pow($f($f(dW + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _2y(N,O,aq){{return $f(N + $f($f(O - N)*_2r(aq)));
}
}
function _2z(N,O){{return((N>O)?N:O);
}
}
function _30(N,O){{return((N>O)?N:O);
}
}
function _31(N,O){{return((N<O)?N:O);
}
}
function _32(dZ,ea,ed){{return((Math.abs($f(ea - dZ))<=ed)?ea:$f(dZ + $f((($f(ea - dZ)>=0)?1:(-1))*ed)));
}
}
function _33(bg,z){{return $f(Math.pow(bg,z));
}
}
function _34(aq,ee){{return _2p($f(aq - $f($f(Math.floor($f(aq / ee)))*ee)),0,ee);
}
}
function _35(bg){{return $i($round(bg));
}
}
function _36(bg){{return((bg>=0)?1:(-1));
}
}
function _37(bg){{return $f(Math.sin(bg));
}
}
function _38(bg){{return $f(Math.sqrt(bg));
}
}
function _39(ef,eg){{return $f($f(ef.x*eg.x)+ $f(ef.y*eg.y));
}
}
function _3a(N,O,aq){{(aq=_2r(aq));
return new _u().$new($f(N.x + $f($f(O.x - N.x)*aq)),$f(N.y + $f($f(O.y - N.y)*aq)));
}
}
function _3b(N,bQ){{return new _u().$new($f(N.x*bQ),$f(N.y*bQ));
}
}
function _3c(N,O){{return new _u().$new($f(N.x + O.x),$f(N.y + O.y));
}
}
function _3d(N){{return new _u().$new((-N.x),(-N.y));
}
}
function _3e(N,O){{return new _u().$new($f(N.x - O.x),$f(N.y - O.y));
}
}
function _3f(N,bQ){{return new _u().$new($f(N.x / bQ),$f(N.y / bQ));
}
}
function _3g(){{return new _u().$new(0,0);
}
}
function _3h(ef,eg){{return $f($f($f(ef.x*eg.x)+ $f(ef.y*eg.y))+ $f(ef.z*eg.z));
}
}
function _3i(N,O,aq){{(aq=_2r(aq));
return new _v().$new_Single_Single_Single($f(N.x + $f($f(O.x - N.x)*aq)),$f(N.y + $f($f(O.y - N.y)*aq)),$f(N.z + $f($f(O.z - N.z)*aq)));
}
}
function _3j(N,O){{return new _v().$new_Single_Single_Single($f(N.x - O.x),$f(N.y - O.y),$f(N.z - O.z));
}
}
function _3k(N,bQ){{return new _v().$new_Single_Single_Single($f(N.x / bQ),$f(N.y / bQ),$f(N.z / bQ));
}
}
function _3l(f,eh){{let dq=0;
let dr=(f.length - 1|0);
{while((((dr - dq|0)>1))){let ei=((dq + dr|0)/ 2|0);
if(($at(f,ei)<=eh)){(dq=ei);
}else{(dr=ei);
}}
}
let cx=$f($at(f,dr)- $at(f,dq));
return [dq,((cx>9.999999747378752E-06)?$f($f(eh - $at(f,dq))/ cx):0)];
}
}
function _3m(dm,bX,ej){let $1,$2,$3,$4,$5,$6;{let dR=0;
let h=0;
let dL=0;
for(let ek of _49){{let el=Math.cos(ek);
(dR=(dR +(el*($1=_3n(dm,_3r(bX,ek,0.05999999865889549),45,ej),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(el*($3=_3n(dm,_3r(bX,ek,0.5),45,ej),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(dL=(dL + el));
}
}
let dA=(((dR*0.6200000047683716)+(h*0.3799999952316284))/ dL);
let bY=_3n(dm,_3r(bX,3.141592653589793,0.05999999865889549),9,ej);
let em=((Math.sqrt((_3q(dm,bX,1.5707963267948966,ej)*_3q(dm,bX,(-1.5707963267948966),ej)))*dA)*($5=Math.max(0,Math.min(1,bY)),(($5*$5)*(3 -(2*$5)))));
let cp=_3o(dm,_3r(bX,0,0),ej);
let af=cp;
{let U=1;
for(;(U<4);(U=(U + 1|0))){(af=(af + _3o(dm,_3r(bX,((U*0.5)*3.141592653589793),0),ej)));
}}
return($6=new _w(),($6.open=dA),($6.squeezed=em),($6.over=(af / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*dA))*(1 +(0.75*em)))*(1 +((0.3499999940395355*cp)*dA)))*(1 -((0.5*(1 - bY))*dA)))),$6);
}
}
function _3n(dm,bZ,ai,ej){{return(Math.min(ai,ej(dm,bZ,ai))/ ai);
}
}
function _3o(dm,bZ,ej){let $1,$2;{if((ej(dm,bZ,3)<3)){return 0;
}let be=[($at(dm,0)+($at(bZ,0)*3)),($at(dm,1)+($at(bZ,1)*3)),($at(dm,2)+($at(bZ,2)*3))];
return($1=_3n(be,[0,(-1),0],40,ej),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _3p(bp){{let L=Math.max(0,Math.min(1,bp));
return((L*L)*(3 -(2*L)));
}
}
function _3q(dm,bX,ek,ej){let $1;{let en=0;
for(let dM of _4a){{(en=(en +(1 - _3n(dm,_3r(bX,(ek + dM),0),24,ej))));
}}
return($1=Math.max(0,Math.min(1,((en / _4a.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _3r(bX,ek,D){{let M=Math.sin(ek);
let L=Math.cos(ek);
let Q=Math.cos(D);
return [((($at(bX,0)*L)+($at(bX,2)*M))*Q),Math.sin(D),((($at(bX,2)*L)-($at(bX,0)*M))*Q)];
}
}
function _3s(N,O){{return $f($f(((N>O)?N:O)+ 0.05000000074505806)/ $f(((N<O)?N:O)+ 0.05000000074505806));
}
}
function _3t(aE,eo){let $1,$2,$3,$4,$5;{let ep=new _y();
let ap=aE.words;
let eq=aE.wide;
let er=aE.space;
let es=(-er);
for(let et of eq){{(es=$f(es + $f(et + er)));
}}
let A=0;
let eu=(-1);
let cM=0;
let ev=0;
let ew=0;
let ex=0;
{let as_=0;
for(;(as_<ap.length);(as_=(as_ + 1|0))){let ey=((as_>0)&&_3w($at(ap,(as_ - 1|0))));
if(ey){(ev=(ev + 1|0));
}if((((eu<0)||($f($f(A + er)+ $at(eq,as_))>eo))||((ey&&(A>$f(eo*0.44999998807907104)))&&(es>$f(eo*0.30000001192092896))))){if(((eu>=0)&&ey)){(ew=(ew + 1|0));
}(eu=(eu + 1|0));
ep.rows.push(0);
(A=(-er));
(ex=0);
}
(A=$f(A + er));
let ez=((_1k($at(ap,as_))>0)?cM:($1=(cM - 1|0),((0>$1)?0:$1)));
ep.parts.push(($2=new _11(),($2.row=eu),($2.word=ez),($2.from=A),($2.to=$f(A + $at(eq,as_))),$2));
if((aE.advance==null)){(A=$f(A + $at(eq,as_)));
}else{for(let L of $chars($at(ap,as_))){{ep.letters.push(($3=new _z(),($3.c=L),($3.x=A),($3.row=eu),($3.word=ez),($3.part=as_),$3));
(A=$f(A + aE.advance(L)));
}
}
}$put(ep.rows,eu,A);
(es=$f(es - $f($at(eq,as_)+ er)));
(ex=(ex + 1|0));
if((_1k($at(ap,as_))>0)){(cM=(cM + 1|0));
}}
}
(ep.lines=ep.rows.length);
for(let bf of ep.rows){{(ep.wide=($4=ep.wide,(($4>bf)?$4:bf)));
}}
if((ep.lines>1)){(ep.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(ep.rows,1,$at)/ ep.wide)),((0>$5)?0:$5))+((ex<2)?0.30000001192092896:0))+(((ev>0)&&(ew===0))?0.25:0)));
}return ep;
}
}
function _3u(eh,bU,bi){let $1;{let U=$at(_4b,_2q(bi,0,(_4b.length - 1|0)));
return _2p($f($f(0.05999999865889549*U)/ $f($f(2*((eh>0.10000000149011612)?eh:0.10000000149011612))*bU)),($1=$f(0.026000000536441803*U),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _3v(eA,eB){let $1;{return($1=$f($f($f(eA + 0.05000000074505806)/ $at(_4c,_2q(eB,0,(_4c.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _3w(cM){let $1;{return($1=$back(cM,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _3x(cr,V){{return $f($f(V + $f($f(cr.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _3y(L){{return $f($f($f(0.2125999927520752*L.linear.r)+ $f(0.7152000069618225*L.linear.g))+ $f(0.0722000002861023*L.linear.b));
}
}
function _3z(cB,eC){let $1;{let et=($1=new _10(),($1.words=cB.split($char(32)).filter((v)=>v)),($1.space=$f(eC(32)*1.100000023841858)),($1.advance=eC),$1);
(et.wide=$made(et.words.length,()=>0));
{let as_=0;
for(;(as_<et.words.length);(as_=(as_ + 1|0))){for(let L of $chars($at(et.words,as_))){{$put(et.wide,as_,$f($at(et.wide,as_)+ eC(L)));
}}
}}
return et;
}
}
function _40(aE,ai){let $1,$2,$3;{const dz=(eo)=>{{let O=_3t(aE,eo);
if(((O.wide<=$f(((ai>eD)?ai:eD)+ 9.999999747378752E-05))&&!ap.some((v)=>((bq)=>{{return((bq.lines===O.lines)&&(Math.abs($f(bq.wide - O.wide))<0.0010000000474974513));
}
})(v)))){ap.push(O);
}return;
}
};
let ap=[];
let eD=0;
let dL=_3t(aE,1000000).wide;
for(let et of aE.wide){{(eD=((eD>et)?eD:et));
}}
for(let w of _4d){{let eE=($1=((w<ai)?w:ai),((eD>$1)?eD:$1));
dz($f(eE + 0.0010000000474974513));
dz($f(($3=($2=$f($f(dL / $f(Math.ceil($f(dL / eE))))*1.1200000047683716),((eE<$2)?eE:$2)),((eD>$3)?eD:$3))+ 0.0010000000474974513));
}
}
return ap;
}
}
function _41(cr,ai,eC){{return _40(_3z(cr,eC),ai);
}
}
function _42(N,bv){{let M=0;
for(let O of bv){{if(((Math.abs($f(N.x - O.x))<$f($f(N.w + O.w)- 9.999999974752427E-07))&&(Math.abs($f(N.y - O.y))<$f($f(N.h + O.h)- 9.999999974752427E-07)))){(M=$f(M + $f($f(N.Over(O)*O.much)+ 9.999999974752427E-07)));
}}}
return M;
}
}
function _43(N,aX,O,bP){let $1,$2,$3,$4,$5;{return(($f(N - aX)>=$f($f(O + bP)- 9.999999747378752E-06))?($1=new _13(),($1.s=1),($1.gap=($2=$f($f($f(N - aX)- O)- bP),((0>$2)?0:$2))),$1):(($f(N + aX)<=$f($f(O - bP)+ 9.999999747378752E-06))?($3=new _13(),($3.s=(-1)),($3.gap=($4=$f($f($f(O - bP)- N)- aX),((0>$4)?0:$4))),$3):($5=new _13(),($5.gap=$f($f(N - O)/ bP)),$5)));
}
}
let _44=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _45=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _46=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _47=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _48=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _49=[(-0.7),(-0.35),0,0.35,0.7];
let _4a=[(-0.3),0,0.3];
let _4b=[1,1.2000000476837158,1.4500000476837158,1.75];
let _4c=[10.5,13,17];
let _4d=[5,6.5,8,9.5,11,13,15,17.5,20];
let _4e=new _u().$new(0.10000000149011612,0.12999999523162842);
let _4f=new _u().$new(0.12999999523162842,0.17000000178813934);
let _4g=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1k,Beats:_1f,Seconds:_1h};
export const TownHearing$={Most:12,Salted:97,Luck:_2d,ShareAt:_2i,Along:_20,Fall:_28,Cutoff:_25,CapOver:_22,OffLine:_2f,WindAt:_2l,Strokes:_2j,Heard:_2c};
export const WindByShape$={Lee:45,At:_3m};
export const TownShape_Room$={make:(...a)=>new _n().$new(...a),fresh:()=>new _n()};
export const SittingAsks$={fresh:()=>new _h()};
export const SitTogether$={make:(...a)=>new _g().$new(...a),fresh:()=>new _g()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _9()};
export const SitAsked$={fresh:()=>new _e()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1t,Roused:_1u,Asks:_1s,Told:_1v};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _4b;},get Contrast(){return _4c;},Several_String_Single_FuncOfCharSingle:_41,Several_Line_Single:_40,Lasts:_3x,CapitalAt:_3u,LightOf:_3y,Against:_3s,Darkest:_3v};
export const WordsLaid_Line$={fresh:()=>new _10()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _4e;},get Skull(){return _4f;},fresh:()=>new _12()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _14().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _14()};
export const PersonTurns$={Soft:_1n};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_1y,fresh:()=>new _i()};
export const WalkedLine$={At:_3l};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_16,GivesTo:_15};
export const Color$={fresh:()=>new _t()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _v().$new_Single_Single_Single(...a),fresh:()=>new _v()};
export const RopeRound$={fresh:()=>new _d()};
export const RopeHolder$={fresh:()=>new _c()};
export const RidgeGust$={fresh:()=>new _a()};
export const RopeBridge$={make:(...a)=>new _b().$new(...a),fresh:()=>new _b()};
export const BridgeCrew$={fresh:()=>new _0()};
export const CityMurmur$={fresh:()=>new _4()};
export const TownNow$={fresh:()=>new _l()};
export const TownShape$={fresh:()=>new _m()};
export const TownSounds$={fresh:()=>new _o()};
export const TownSounds_Clip$={fresh:()=>new _p()};
export const TownSounds_Sound$={fresh:()=>new _q()};
