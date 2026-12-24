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
}let l=((i&&(e>9.999999747378752E-05))?_2n($f($f(g - b.side)/ e),(-2),2):0);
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
constructor(){this.at=new _t();this.bank=0;this.climb=0;this.end=0;this.fast=0;this.foot=0;this.heading=0;this.lent=false;this.load=0;this.sinks=0;this.slip=0;this.stage=0;this.steep=0;this.steps=0;}
Carried(m){let $1,$2,$3;{return _2p($f($f($f($f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*this.fast)*this.fast)*17)*($1=this.steep,($2=$f(0.06199999898672104*$f($1 -(-3))),$f($2 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$1)*0.01745329238474369))))- $2)*_2p(($3=_2p($f($f($1 - 15)/ $f(23 - 15))),$f($f($3*$3)*$f(3 - $f(2*$3))))))))))/ $f($f(2*$f(this.load + 24))*9.8100004196167)));
}
}
$new(n,o){{(this.at=n.$copy());
(this.heading=o);
(this.steep=10);
(this.load=74);
(this.lent=true);
}
return this;}
get DropsRun(){{return $f($f(this.slip*3.4000000953674316)/ 9.8100004196167);
}
}
Ends(p){{(this.stage=3);
(this.end=p);
(this.fast=0);
(this.lent=(p===1));
}
}
Flies(e,q,r,s,t,u,v,w,m){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17;{let x=((t>=2)?1:0.4000000059604645);
(this.steep=$f(this.steep + $f($f(($1=$f(q*((t>=2)?1:0.6000000238418579)),(($1>=0)?($2=_2p($1),$f(10 + $f($f(3.5 - 10)*_2p($2)))):($3=_2p((-$1)),$f(10 + $f($f(26 - 10)*_2p($3))))))- this.steep)*$f(1 - $f(Math.exp($f((-e)/ 0.44999998807907104)))))));
let y=$f($f($f($f($f(0.5*$f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300)))))*this.fast)*this.fast)*17)/ $f(this.load + 24));
let z=$f(y*($4=this.steep,($5=$f(0.06199999898672104*$f($4 -(-3))),$f($5 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$4)*0.01745329238474369))))- $5)*_2p(($6=_2p($f($f($4 - 15)/ $f(23 - 15))),$f($f($6*$6)*$f(3 - $f(2*$6))))))))));
let A=$f(y*($7=this.steep,$10=($8=$f(0.06199999898672104*$f($7 -(-3))),$f($8 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$7)*0.01745329238474369))))- $8)*_2p(($9=_2p($f($f($7 - 15)/ $f(23 - 15))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$11=$f(Math.sin($f($7*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$10)*$10)*($13=$f(($12=$f($f(w + 1.5)+ 0.8999999761581421),((0>$12)?0:$12))/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$13))/ $f(1.0499999523162842 + $f(7.400000095367432*$13))))))))+ $f(($14=_2p($f($f($7 - 15)/ $f(23 - 15))),$f($f($14*$14)*$f(3 - $f(2*$14))))*$f($f($f(1.149999976158142*$11)*$11)+ 0.10000000149011612)))));
let B=_2n($f(0.44999998807907104 + $f(0.054999999701976776*this.fast)),0.44999998807907104,1.2999999523162842);
let C=$f(_2n($f(r + $f(0.11999999731779099*s)),(-1),1)*x);
if((t===1)){(C=$f(C - 0.14000000059604645));
}let D=$f($f($f(0.41999998688697815*C)*B)*$f(1 - $f(0.6000000238418579*($15=_2p($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($15*$15)*$f(3 - $f(2*$15)))))));
let E=_2p($f($f(1.0499999523162842 - Math.abs(this.bank))/ 0.30000001192092896));
if(($f(D*this.bank)>0)){(D=$f(D*E));
}(this.bank=_2n($f(this.bank + $f($f($f(D + $f($f(0.07500000298023224*this.bank)*_2p($f($f(0.3199999928474426 - Math.abs(this.bank))/ 0.15000000596046448))))+ v)*e)),(-1.0499999523162842),1.0499999523162842));
(this.slip=$f(this.slip + $f($f($f(0.30000001192092896*$f(Math.sin(this.bank)))- this.slip)*$f(1 - $f(Math.exp($f((-e)/ 1.600000023841858)))))));
let F=($16=this.fast,(($16>3)?$16:3));
(this.fast=_2n($f(this.fast - $f($f(A + $f(9.8100004196167*$f(Math.sin(this.climb))))*e)),1,32));
(this.climb=_2n($f(this.climb + $f($f($f($f(z*$f(Math.cos(this.bank)))- $f(9.8100004196167*$f(Math.cos(this.climb))))/ F)*e)),(-1.350000023841858),0.8999999761581421));
(this.heading=$f(this.heading + $f($f($f(z*$f(Math.sin(this.bank)))/ $f(F*($17=$f(Math.cos(this.climb)),((0.30000001192092896>$17)?0.30000001192092896:$17))))*e)));
let G=_3i(_3h(this.Way,this.fast),u);
(this.sinks=(-G.y));
(this.at=_3i(this.at,_3h(G,e)));
}
}
get Flutters(){let $1,$2;{return((this.stage===1)?_2p($f(($1=_2p($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))))+ $f(0.6000000238418579*($2=_2p($f($f(this.fast - 13)/ $f(20 - 13))),$f($f($2*$2)*$f(3 - $f(2*$2))))))):0);
}
}
Meets(e,H,I,J,u){let $1;{if((this.stage===2)){(this.fast=($1=$f(this.fast - $f(3*e)),((0>$1)?0:$1)));
(this.bank=$f(this.bank*$f(Math.exp($f((-e)*3)))));
(this.climb=0);
let K=_3i(_3h(this.Way,this.fast),new _t().$new_Single_Single_Single(u.x,0,u.z));
(this.at=_3i(this.at,_3h(K,e)));
(this.at.y=$f($f(H + 1.5)- 0.11999999731779099));
(this.steps=$f(this.steps + $f($f($f(Math.sqrt($f($f($f(K.x*K.x)+ $f(K.y*K.y))+ $f(K.z*K.z))))*e)/ 0.8999999761581421)));
if((new _s().$new(K.x,K.z).magnitude<4.199999809265137)){this.Ends(2);
}return;
}
if(((this.stage !==1)||($f(this.at.y - 1.5)>H))){return;
}(this.at.y=$f(H + 1.5));
let w=this.OverGround(u);
if(J){this.Ends(4);
}else{if((((this.sinks>1.899999976158142)||(Math.abs(this.bank)>0.5))||(I?(w>13.5):(w>11)))){this.Ends((I?3:4));
}else{if(I){(this.stage=2);
}else{this.Ends(1);
}}}}
}
OverGround(u){{let G=_3i(_3h(this.Way,this.fast),u);
return $f(Math.sqrt($f($f(G.x*G.x)+ $f(G.z*G.z))));
}
}
get RibbonTo(){{return(-this.slip);
}
}
Runs(e,L,g,M,N,u,m){let $1;{let O=(-$f($f(u.x*$f(Math.sin(this.heading)))+ $f(u.z*$f(Math.cos(this.heading)))));
(this.foot=$f(this.foot + _2n($f($f(L*6.400000095367432)- this.foot),$f((-9)*e),$f(4.199999809265137*e))));
(this.at=_3i(this.at,_3h(new _t().$new_Single_Single_Single($f($f($f(Math.sin(this.heading))*this.foot)+ $f($f(Math.cos(this.heading))*g)),0,$f($f($f(Math.cos(this.heading))*this.foot)- $f($f(Math.sin(this.heading))*g))),e)));
(this.steps=$f(this.steps + $f($f(Math.abs(this.foot)*e)/ 0.800000011920929)));
(this.fast=($1=$f(this.foot + O),((0>$1)?0:$1)));
(this.climb=0);
(this.steep=10);
(this.at.y=$f(M + 1.5));
if(N){return;
}(this.stage=1);
}
}
get Way(){{return new _t().$new_Single_Single_Single($f($f(Math.sin(this.heading))*$f(Math.cos(this.climb))),$f(Math.sin(this.climb)),$f($f(Math.cos(this.heading))*$f(Math.cos(this.climb))));
}
}
}
class _6{
constructor(){this.at=new _t();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _6();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _7{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _8{
constructor(){}
}
class _9{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _a{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(P,Q,R,S,T,U,V,W,X,Y){let $1;{let Z=_1m(P,Q,R,S,V,Y);
(U=((0>U)?0:U));
if((Z<=1)){if((this.Pace>1)){(this.Stopped=(((S>0)&&(Q>=P))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(T !==0))){if(!this.Held){(this.Stopped=T);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(Z - 1)*U)/ 3)),((Z<$1)?Z:$1)));
}}let aa=(W +(this.Pace*U));
if(((this.Pace>1)&&(aa>=X))){(aa=X);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(aa - W));
return aa;
}
}
}
class _b{
constructor(){this.a=new _t();this.across=new _s();this.at=$made(6,()=>0);this.b=new _t();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _s();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2p($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _2n(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(ab,f,g){{let ac=$f(ab.x - this.a.x);
let ad=$f(ab.z - this.a.z);
(f.v=$f($f(ac*this.way.x)+ $f(ad*this.way.y)));
(g.v=$f($f(ac*this.across.x)+ $f(ad*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let ae=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(ae.x - this.a.x)*this.across.x)+ $f($f(ae.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(ab.y - ae.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,af){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,af);
}
}
Place_BridgePose_Single_Single_Single(ag,f,g,af){let $1;{let ah=_2p($f(f / this.length));
let ai=$f(Math.sin($f(3.1415927410125732*ah)));
let aj=$f(Math.sin($f(6.2831854820251465*ah)));
let ak=$f(Math.sin($f(9.42477798461914*ah)));
let al=$f($f(ag.swing1*ai)+ $f(ag.swing2*aj));
let am=$f($f(ag.twist*ai)- $f(0.2199999988079071*al));
let an=$f(Math.cos(am));
let ao=$f(Math.sin(am));
let l=$f($f($f(g*an)- $f(af*ao))+ al);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_2p(ah))))- $f($f(6.800000190734863*ah)*$f(1 - ah)))+ $f(ag.give1*ai))+ $f(ag.give2*aj))+ $f(ag.give3*ak))+ $f($f(0.18000000715255737*al)*al))+ $f(g*ao))+ $f(af*an));
return new _t().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _3(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(ap,aq,ar){let $1;{(this.a=ap);
(this.b=aq);
let as_=new _s().$new($f(aq.x - ap.x),$f(aq.z - ap.z));
(this.length=as_.magnitude);
(this.way=_3d(as_,this.length));
(this.across=new _s().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1f(1,2,3,(ar + 141|0))))),$i($round($1))));
}
return this;}
Step(at,K,au){{{let av=0;
for(;(av<6);(av=(av + 1|0))){$put(this.push,av,0);
}}
let aw=$f($lf($ldiv(at,216000n,true))*0.01666666753590107);
let ax=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(aw*0.4099999964237213))))*$f(Math.sin($f($f(aw*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*au)*ax)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(aw*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*au)*$f(Math.sin($f($f(aw*1.1299999952316284)+ 2)))));
{let av=0;
for(;(av<K.length);(av=(av + 1|0))){let ay=$at(K,av);
let ah=_2p($f(ay.along / this.length));
let ai=$f(Math.sin($f(3.1415927410125732*ah)));
let aj=$f(Math.sin($f(6.2831854820251465*ah)));
let ak=$f(Math.sin($f(9.42477798461914*ah)));
let az=$f(0.20000000298023224*(ay.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_40,0)*$at(_40,0))*az)*ai)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_40,1)*$at(_40,1))*az)*0.4000000059604645)*aj)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_40,2)*$at(_40,2))*az)*0.20000000298023224)*ak)));
let aA=$f(Math.sin($f($f(3.1415927410125732*ay.along)/ 0.7200000286102295)));
let r=_2n($f(ay.side / 0.41999998688697815),(-1),1);
let aB=$f($f($f($f(1*r)*0.3499999940395355)+ $f(0.5*ay.sideways))+ $f(0.25*aA));
$put(this.push,3,$f($at(this.push,3)+ $f(aB*ai)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aB*0.699999988079071)*aj)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*r)+ $f(0.25*aA))*ai)));
}
}
if((K.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_40,5))*$at(_40,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((K.length - 2|0)))*0.699999988079071)));
}{let av=0;
for(;(av<6);(av=(av + 1|0))){$put(this.going,av,$f($at(this.going,av)+ $f($f($f($at(this.push,av)- $f($f($at(_40,av)*$at(_40,av))*$at(this.at,av)))- $f($f($f(2*$at(_41,av))*$at(_40,av))*$at(this.going,av)))*0.01666666753590107)));
$put(this.at,av,_2n($f($at(this.at,av)+ $f($at(this.going,av)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2p($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aC,K,au){{let at=_1p(aC);
if((((this.tick===(-9223372036854775808n))||($l(at - this.tick)>240n))||(at<$l(this.tick - 240n)))){(this.tick=$l(at - 240n));
}{for(;(this.tick<at);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,K,au);
}}
}
}
}
class _c{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(aD){{if(((!aD||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(aE){{{let aF=(this.asked.length - 1|0);
for(;(aF>=0);(aF=(aF - 1|0))){if(($at(this.asked,aF)===aE)){$removeAt(this.asked,aF);
}}}
}
}
KnowsAll(){{for(let aE of this.sat){{if(!this.asked.includes(aE)){this.asked.push(aE);
}}}
}
}
Shows(aG,aH,aw){{(this.Now=aG);
(this.About=aH);
(this.left=aw);
}
}
Sits(aI,af){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((aI>=0)){this.Shows(3,aI,4);
}else{if(((af===0)&&(this.Now===2))){(this.left=0);
}else{if((((af>0)&&(af !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(aJ,aK,aL){{if(((((this.Now===1)&&(aJ||!_1q(aL,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((aJ||(aK<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aK,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(aM,aJ,aL,U){let $1,$2,$3,$4;{(U=((0>U)?0:U));
(this.sinceAsked=$f(this.sinceAsked + U));
let aI=(-1);
let aK=(-1);
let af=0;
{let aF=(this.sat.length - 1|0);
for(;(aF>=0);(aF=(aF - 1|0))){if(!_1q(aL,$at(this.sat,aF))){if(_1r(aL,$at(this.sat,aF))){(aI=$at(this.sat,aF));
}this.Forgets($at(this.sat,aF));
$removeAt(this.sat,aF);
}
}}
for(let aN of aL){{if(!aN.asks){(af=(af +(aN.told?101:100)|0));
continue;
}
if(!this.sat.includes(aN.id)){this.sat.push(aN.id);
}if(((aK<0)&&!this.asked.includes(aN.id))){(aK=aN.id);
}}
}
if(aM){this.Sits(aI,af);
}else{this.Stands(aJ,aK,aL);
}(this.Told=((!aM&&(this.sat.length>0))&&(aK<0)));
(this.upWas=(aM?af:0));
(this.left=($1=$f(this.left - U),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(U / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(aO,U){let $1;{(this.holds=(aO?($1=$f(this.holds - U),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _d{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _d();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _e{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(P,aP,S,U){{let aQ=((P>0)&&(aP>=P));
if((aQ&&!this.Everybody)){(this.AtSea=(S>0));
}if(!aQ){(this.AtSea=false);
}(this.SatFor=(aQ?$f(this.SatFor +((0>U)?0:U)):0));
(this.Everybody=aQ);
}
}
$new(){this.$new_Hurry_PassingTime(new _7(),new _a());
{}
return this;}
$new_Hurry_PassingTime(aR,aS){{(this.hurry=aR);
(this.passing=aS);
}
return this;}
StepAshore(P,aP,R,S,T,U,V,W,X){{return this.passing.Step(P,((this.AtSea||(this.hurry.Times>1))?0:aP),R,S,T,U,V,W,X,$f(4 + $f($f(8 - 4)*_2p($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _f{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(aT,aU,aV,aW,U){let $1,$2,$3;{(U=((0>U)?0:U));
let aX=(this.answered>0);
(this.answered=($1=$f(this.answered - U),((0>$1)?0:$1)));
if(!aT){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let aY=((!this.sat||(($2=_2r(this.yaw,aV),Math.abs($2))>8))||(Math.abs($f(this.pitch - aW))>8));
if(aY){(this.yaw=aV);
(this.pitch=aW);
}
(this.sat=true);
if(this.Roused){return false;
}if(aX){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + U));
if((((!aY||aU)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((aY&&!aU)?0:$f(this.Still + U)));
if((this.Still<(aU?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _g{
constructor(){this.before=new _t();this.stand=new $Table();this.stepped=false;this.wished=new _t();}
Given(aZ){let $1,$2,$3;{let ba;let bb=0;
if(($2=this.stand.read(aZ,($1={v:null}),null),(ba=$1.v),$2)){{let aF=0;
for(;(aF<ba.at.length);(aF=(aF + 1|0))){(bb=($3=$at(ba.room,aF).given,((bb>$3)?bb:$3)));
}}
}return bb;
}
}
Stand(aZ,n,bc){let $1,$2;{let ba;if(((n==null)||(n.length===0))){this.stand.delete(aZ);
return;
}
if(!($2=this.stand.read(aZ,($1={v:null}),null),(ba=$1.v),$2)){this.stand.set(aZ,(ba=new _i()));
}(ba.at=n);
(ba.faces=bc);
if((ba.room.length<n.length)){(ba.room=$sized(ba.room,n.length,()=>new _h(),true));
}}
}
Step(n,aA,e,bd,be){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return aA;
}let L=new _s().$new(aA.x,aA.z).magnitude;
let bf=((this.stepped&&(L>9.999999747378752E-06))&&(new _s().$new($f(n.x - this.before.x),$f(n.z - this.before.z)).magnitude<$f(0.30000001192092896*new _s().$new(this.wished.x,this.wished.z).magnitude)));
let bg=null;
for(let ba of this.stand.values()){{{let aF=0;
for(;(aF<ba.at.length);(aF=(aF + 1|0))){let bh=$at(ba.room,aF);
if((bh.met&&bf)){(bh.stuck=$f(bh.stuck + e));
if(((bh.stuck>0.10000000149011612)&&!bh.turned)){($1=[true,(-bh.side|0),0],(bh.turned=$1[0]),(bh.side=$1[1]),(bh.stuck=$1[2]));
}else{if((bh.turned&&((bg??(bg=((be==null)||be(_3k(aA,L)))))===true))){(bh.given=($2=$f(bh.given + $f(e /((bh.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bh.met){($3=[($4=$f(bh.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bh.turned&&(bh.given>0))],(bh.given=$3[0]),(bh.stuck=$3[1]),(bh.turned=$3[2]));
}}(bh.met=false);
}
}
}}
($5=[n,aA,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let am=0;
for(;(am<2);(am=(am + 1|0))){for(let ba of this.stand.values()){{{let aF=0;
for(;(aF<ba.at.length);(aF=(aF + 1|0))){let bh=$at(ba.room,aF);
if((Math.abs($f($at(ba.at,aF).y - n.y))>1.399999976158142)){continue;
}if((ba.faces !=null)){let bi=$at(ba.faces,aF);
(aA=_1x(n,aA,bi.at,($6=$f($f(bi.at.y - n.y)- bd),$7=bh.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_2p($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bh));
}
(aA=_1x(n,aA,$at(ba.at,aF),$f(0.46000000834465027*_2p($f(2 - bh.given))),$f(2*e),bh));
}
}
}}
}}
return aA;
}
}
}
class _h{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _h();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _i{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _h());}
}
class _j{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _j();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _k{
constructor(){this.canopies=[];this.rooms=[];}
}
class _l{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _l();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(ab){{let y=this.Inside(ab);
return((((Math.abs($at(y,0))<=$at(this.size,0))&&(Math.abs($at(y,2))<=$at(this.size,2)))&&($at(y,1)>=(-0.3)))&&($at(y,1)<=$at(this.size,1)));
}
}
Inside(ab){{let ac=($at(ab,0)- $at(this.at,0));
let ad=($at(ab,2)- $at(this.at,2));
return [((ac*this.cos)-(ad*this.sin)),($at(ab,1)- $at(this.at,1)),((ac*this.sin)+(ad*this.cos))];
}
}
$new(n,bj,bk,bl,bm){{(this.at=n);
(this.size=bj);
(this.sin=bk);
(this.cos=bl);
(this.doors=bm);
}
return this;}
}
class _m{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _n{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _o{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _p{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _p();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _q{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _q();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _r{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _r();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(bh,bn,aq,ap){{(this.r=bh);
(this.g=bn);
(this.b=aq);
(this.a=ap);
}
return this;}
get linear(){let $1,$2,$3;{return new _r().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _s{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _s();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bo=this.magnitude;
if((bo>9.999999747378752E-06)){this.$set(_3d(this.$copy(),bo));
}else{this.$set(_3e());
}}
}
$new(ac,bp){{(this.x=ac);
(this.y=bp);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bq=new _s().$new(this.x,this.y);
bq.Normalize();
return bq;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _t{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _t();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ac,bp,ad){{(this.x=ac);
(this.y=bp);
(this.z=ad);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _u{
constructor(){this.breath=new _s();this.floor=0;this.ground=null;this.sea=0;this.seed=0;this.thick=null;this.top=null;this.wall=new _s();this.wind=new _s();}
At(ab){{let u=this.Blows(ab);
return new _t().$new_Single_Single_Single(u.x,$f(this.SlopeAt(ab,u)+ this.CloudAt(ab)),u.y);
}
}
Blows(ab){let $1,$2;{let br=($1=$f(_2n($f(ab.y - this.sea),2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
let bs=$f(ab.x - this.wall.x);
let bt=$f(ab.z - this.wall.y);
let bu=$f(1 -($2=_2p($f($f($f(Math.sqrt($f($f(bs*bs)+ $f(bt*bt))))- 90)/ $f(420 - 90))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
return new _s().$new($f($f(this.wind.x*br)+ $f(this.breath.x*bu)),$f($f(this.wind.y*br)+ $f(this.breath.y*bu)));
}
}
CloudAt(ab){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let bv=this.thick(ab.x,ab.z);
let h=this.top(ab.x,ab.z);
let bw=($1=$f(this.floor - 420),$2=_2p($f($f(ab.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
let w=($3=$f(h - 60),$4=_2p($f($f(ab.y - $3)/ $f($f(h + 60)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))));
let bx=$f($f(1.899999976158142*($5=_2p($f($f(bv - 0.5)/ $f(0.8999999761581421 - 0.5))),$f($f($5*$5)*$f(3 - $f(2*$5)))))- $f(0.8999999761581421*$f(1 -($6=_2p($f($f(bv - 0.15000000596046448)/ $f(0.5 - 0.15000000596046448))),$f($f($6*$6)*$f(3 - $f(2*$6)))))));
let by=$f($f(1.5*$f(bv - 0.3499999940395355))- 1.100000023841858);
return($10=($7=$f(bx*bw),$f($7 + $f($f(by - $7)*_2p(($8=this.floor,$9=_2p($f($f(ab.y - $8)/ $f($f(this.floor + 80)- $8))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$f($10 + $f($f((-0.25)- $10)*_2p(w))));
}
}
SlopeAt(ab,u){let $1,$2;{let bz=u.magnitude;
if((bz<0.009999999776482582)){return 0;
}let bA=$f(u.x / bz);
let bB=$f(u.y / bz);
let af=0;
let bC=0;
for(let bD of _44){{let bu=$f(1 - $f(bD / 190));
(af=($1=$f(bu*_2p($f($f($f(this.ground($f(ab.x + $f(bA*bD)),$f(ab.z + $f(bB*bD)))- ab.y)+ 50)/ 100))),((af>$1)?af:$1)));
(bC=($2=$f(bu*_2p($f($f($f(this.ground($f(ab.x - $f(bA*bD)),$f(ab.z - $f(bB*bD)))- ab.y)+ 50)/ 100))),((bC>$2)?bC:$2)));
}
}
return $f(bz*$f($f(0.6200000047683716*af)- $f(0.44999998807907104*bC)));
}
}
Tilts(ab){let $1,$2;{let by=this.Within(ab);
let bw=$f($f(($1=$f(this.floor - 420),$2=_2p($f($f(ab.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 - by))*((ab.y<this.floor)?1:0));
let ap=$f($f(this.seed)*0.3700000047683716);
let bE=$f($f($f(0.5*$f(Math.sin($f($f($f(ab.x / 61)+ $f(ab.z / 83))+ ap))))+ $f(0.30000001192092896*$f(Math.sin($f($f($f(ab.z / 29)- $f(ab.y / 23))+ $f(ap*2.0999999046325684))))))+ $f(0.20000000298023224*$f(Math.sin($f($f($f(ab.x / 13)+ $f(ab.y / 17))+ $f(ap*3.700000047683716))))));
return $f(bE*$f($f(0.08500000089406967*by)+ $f(0.02199999988079071*bw)));
}
}
Within(ab){let $1,$2,$3,$4;{let h=this.top(ab.x,ab.z);
return $f(($1=$f(this.floor - 25),$2=_2p($f($f(ab.y - $1)/ $f($f(this.floor + 30)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 -($3=$f(h - 20),$4=_2p($f($f(ab.y - $3)/ $f($f(h + 25)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))))));
}
}
}
class _v{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _v();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(bF){let $1,$2;{let ap=($1=$f($f(Math.abs($f(this.x - bF.x))- this.w)- bF.w),((0>$1)?0:$1));
let aq=($2=$f($f(Math.abs($f(this.y - bF.y))- this.h)- bF.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(ap*ap)+ $f(aq*aq))));
}
}
In(bG){{return(($f(Math.abs(this.x)- this.w)<$f(bG*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(bF){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(bF.x + bF.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(bF.x - bF.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(bF.y + bF.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(bF.y - bF.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _w{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _x{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _x();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _y{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _z{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _z();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _10{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _t();this.hem=0;this.placed=false;this.pos=new _s();this.share=0;this.side=0;this.size=(-1);this.x=new _11();this.xs=[];this.y=new _11();this.ys=[];}
Best(aQ,bH,aJ){let $1,$2,$3,$4;{$sorts(aQ,((ap,aq)=>{{return $less(ap[0],aq[0]);
}
}));
let bI=Infinity;
{let aF=0;
for(;((aF<aQ.length)&&(aF<10));(aF=(aF + 1|0))){let n,aq,av,ao;let bJ=$f($at(aQ,aF)[0] +((($1=aJ)==null?null:$1($at(aQ,aF)[1]))??0));
if((bJ>=bI)){continue;
}(bI=bJ);
($2=$at(aQ,aF),(n=$2[1]),(aq=$2[2]),(av=$2[3]),(ao=$2[4]));
($3=[aq,av,ao],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3y(n.x,n.w,bH.x,bH.w),_3y(n.y,n.h,bH.y,bH.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(aG,h,bK,bH,bL,bM,aJ){let $1;{let aQ=[];
for(let aq of _3v(aG,$f($f($f($f(bK.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let av of _4a){{let ba,bN;if(((av<1)&&($f(bM*av)<0.025974001735448837))){continue;
}($1=this.Sized(aq,bM,av,h,bK.aspect),(ba=$1[0]),(bN=$1[1]));
this.Weigh(aQ,aq,ba,bN,av,bH,bL,bK.aspect);
}
}
}}
this.Best(aQ,bH,aJ);
}
}
Hang(ba,bN,bK,bO,bc,e){let $1,$2,$3,$4,$5,$6,$7;{let bH=bK.Box(bO.at,_49,bO.size);
if((!this.placed||(this.aspect !==bK.aspect))){let aQ=[];
this.Weigh(aQ,null,ba,bN,1,bH,bc,bK.aspect);
if((aQ.length===0)){return null;
}this.Best(aQ,bH,null);
(this.aspect=bK.aspect);
}
let bP=this.Keep(new _s().$new(($1=this.x,$2=bH.x,$3=bH.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + ba)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bH.y,$6=bH.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bN)+ $4.gap))):$f($5 + $f($4.gap*$6))))),ba,bN,bH,bc,bK.aspect);
(this.pos=(this.placed?_38(this.pos,bP,$f(1 - $f(Math.exp($f((-5)*e))))):bP));
(this.placed=true);
let n=this.Keep(this.pos,ba,bN,bH,bc,bK.aspect);
return($7=new _v(),($7.x=n.x),($7.y=n.y),($7.w=ba),($7.h=bN),($7.ahead=bH.ahead),($7.far=bH.far),($7.much=1),$7);
}
}
Keep(bP,ba,bN,bH,bL,bG){let $1,$2,$3,$4,$5;{let bQ=($1=$f($f($f(bG*0.5)- 0.03999999910593033)- ba),((0>$1)?0:$1));
let bR=($2=$f(0.46000000834465027 - bN),((0>$2)?0:$2));
let bu=($3=new _v(),($3.x=_2n(bP.x,(-bQ),bQ)),($3.y=_2n(bP.y,(-bR),bR)),($3.w=ba),($3.h=bN),$3);
if((_3x(bu,bL)<=0)){return new _s().$new(bu.x,bu.y);
}this.Rooms(ba,bN,bH,bL,bG,bu);
let bI=Infinity;
let bS=new _s().$new(bu.x,bu.y);
for(let bT of this.xs){{for(let bU of this.ys){{let bV=_3x(($4=new _v(),($4.x=bT),($4.y=bU),($4.w=ba),($4.h=bN),$4),bL);
let bJ=$f($f($f(bV*4000)+((bV>0)?60:0))+ new _s().$new($f(bT - bu.x),$f(bU - bu.y)).magnitude);
if((bJ<bI)){($5=[bJ,new _s().$new(bT,bU)],(bI=$5[0]),(bS=$5[1]));
}}
}
}}
return bS;
}
}
PlaceLine(aG,h,bK,bO,bc,bj,e,aJ){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let ba,bN,bW;(this.head=((this.placed&&(($1=_3j(bO.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_3g(this.head,bO.at,$f(1 - $f(Math.exp($f((-9)*e))))):bO.at));
let bH=bK.Box(this.head,_49,bO.size);
let bL=bc;
let bX=bK.Box(bO.at,_48,$f(bO.size*1.1200000047683716));
(bX.much=3);
if((($f(Math.abs(bX.x)- bX.w)<$f(bK.aspect*0.5))&&($f(Math.abs(bX.y)- bX.h)<0.5))){bL.push(bX.$copy());
}let bM=($2=$at(_45,_2o(bj,0,(_45.length - 1|0))),_2n($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bH.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bK.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bK.aspect))||(this.size !==bj))){this.Choose(aG,h,bK,bH,bL,bM,aJ);
}($5=[bj,bK.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bM,this.share,h,bK.aspect),(ba=$6[0]),(bN=$6[1]),(bW=$6[2]));
(this.em=bW);
let bP=this.Keep(new _s().$new(($7=this.x,$8=bH.x,$9=bH.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + ba)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bH.y,$12=bH.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bN)+ $10.gap))):$f($11 + $f($10.gap*$12))))),ba,bN,bH,bL,bK.aspect);
if(!this.placed){(this.pos=bP);
}(this.placed=true);
let bY=((_3c(bP,this.pos).magnitude<0.029999999329447746)?bP:_38(this.pos,bP,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bY,ba,bN,bH,bL,bK.aspect));
return($13=new _v(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=ba),($13.h=bN),($13.ahead=bH.ahead),($13.far=bH.far),($13.much=1),$13);
}
}
Rooms(ba,bN,bH,bL,bG,br){let $1;{let aN;const bZ=(bq)=>{{this.xs.push(_2n(bq,(-bQ),bQ));
return;
}
};
const ca=(bq)=>{{this.ys.push(_2n(bq,(-bR),bR));
return;
}
};
const cb=(aq)=>{{{let ao=(-1);
for(;(ao<2);(ao=(ao + 2|0))){bZ($f(aq.x + $f($f(ao)*$f($f(aq.w + ba)+ 0.012000000104308128))));
ca($f(aq.y + $f($f(ao)*$f($f(aq.h + bN)+ 0.012000000104308128))));
}
}
return;
}
};
let bQ=$f($f($f(bG*0.5)- 0.03999999910593033)- ba);
let bR=$f(0.46000000834465027 - bN);
(this.xs.length=0);
(this.ys.length=0);
if(((bQ<0)||(bR<0))){return;
}cb(bH);
bZ(bH.x);
ca($f(bH.y - $f(0.6000000238418579*bH.h)));
ca(bH.y);
ca($f(bH.y + $f(0.5*bH.h)));
for(let aq of bL){{cb(aq);
}}
if(($1=br,($1 !=null&&((aN=$1),true)))){bZ(aN.x);
ca(aN.y);
}
{let av=(-2);
for(;(av<3);(av=(av + 1|0))){bZ($f($f($f(av)*0.5)*bQ));
ca($f($f($f(av)*0.5)*bR));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aq,bM,av,h,bG){let $1,$2,$3;{let bW=$f(($3=($1=$f(bM*av),$2=$f($f($f(bG - 0.07999999821186066)/ $f(aq.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(aq.wide*0.5)+ this.hem)*bW),$f($f($f($f($f(aq.lines)*1.2400000095367432)*0.5)+ this.hem)*bW),bW];
}
}
Weigh(aQ,aq,ba,bN,av,bH,bL,bG){let $1,$2,$3;{this.Rooms(ba,bN,bH,bL,bG,null);
for(let bT of this.xs){{for(let bU of this.ys){{let n=($1=new _v(),($1.x=bT),($1.y=bU),($1.w=ba),($1.h=bN),($1.ahead=bH.ahead),($1.far=bH.far),$1);
let bV=_3x(n,bL);
let ao=(($f(bT - ba)>=$f(bH.x + bH.w))?1:(($f(bT + ba)<=$f(bH.x - bH.w))?(-1):0));
let bx=($f(bU + bN)<=$f(bH.y - $f(bH.h*0.5)));
let bu=(bH.far<1.7000000476837158);
let bJ=$f($f($f($f($f($f($f($f($f($f($f(bV*4000)+((bV>0)?60:0))+ $f(n.Apart(bH)*7))+ $f(($2=$f($f(2*ba)- $f(bG*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((aq==null)?0:$f($f($f(($3=(aq.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(aq.uneven*0.30000001192092896))))+ $f($f(1 - av)*3))+((ao !==0)?$f(Math.abs($f(bU - bH.y))*0.800000011920929):(bx?0.1599999964237213:0.10000000149011612)))+(((bu&&(ao===0))&&!bx)?6:0))+(((bu&&(ao !==0))&&($f(bU - bN)>bH.y))?2:0))-(((ao !==0)&&(((bH.x>0)?(-1):1)===ao))?0.05000000074505806:0))+ $f(Math.abs(bT)*0.05000000074505806));
aQ.push([bJ,n,aq,av,ao]);
}
}
}}
}
}
}
class _11{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _11();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cc,aq,cd){{return((this.s !==0)?$f(aq + $f($f(this.s)*$f($f(cd + cc)+ this.gap))):$f(aq + $f(this.gap*cd)));
}
}
}
class _12{
constructor(){this.ahead=new _t();this.aspect=0;this.eye=new _t();this.right=new _t();this.tall=0;this.up=new _t();}
$copy(){const o=new _12();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(n,cc,bj){let $1,$2,$3,$4,$5;{let bD=_3j(n,this.eye);
let K=_3f(bD,this.ahead);
let ac=_3f(bD,this.right);
let bp=_3f(bD,this.up);
let av=$f(bj / $f($f(2*this.tall)*($1=$f(K - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let aq=($2=new _v(),($2.w=$f(cc.x*av)),($2.h=$f(cc.y*av)),($2.ahead=K),($2.far=$f(Math.sqrt($f($f($f(bD.x*bD.x)+ $f(bD.y*bD.y))+ $f(bD.z*bD.z))))),($2.much=1),$2);
if((K>0.11999999731779099)){($3=[$f(ac / $f($f(K*2)*this.tall)),$f(bp / $f($f(K*2)*this.tall))],(aq.x=$3[0]),(aq.y=$3[1]));
}else{($4=[((ac<0)?(-9):9),_2n($f(bp / $f($f(($5=Math.abs(ac),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aq.x=$4[0]),(aq.y=$4[1]));
}return aq;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(ce,cf,cg,af,ch,bG){let $1;{($1=[ce,cf,cg,af,ch,bG],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _13(m){{return $f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))));
}
}
function _14(ci,w){let $1,$2,$3,$4;{let z=($1=$f(0.06199999898672104*$f(ci -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $1)*_2p(($2=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let ao=$f(Math.sin($f(ci*0.01745329238474369)));
return $f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*z)*z)*($3=$f(((0>w)?0:w)/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$3))/ $f(1.0499999523162842 + $f(7.400000095367432*$3))))))))+ $f(($4=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4))))*$f($f($f(1.149999976158142*ao)*ao)+ 0.10000000149011612)));
}
}
function _15(ci){let $1,$2,$3,$4,$5,$6,$7,$8;{return $f(($1=$f(0.06199999898672104*$f(ci -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $1)*_2p(($2=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))))/($5=($3=$f(0.06199999898672104*$f(ci -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $3)*_2p(($4=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ci*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612)))));
}
}
function _16(ci){let $1,$2;{return($1=$f(0.06199999898672104*$f(ci -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $1)*_2p(($2=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
}
}
function _17(w){{let bN=$f(((0>w)?0:w)/ 9.199999809265137);
return $f(1 - _2p($f($f(1 - $f(1.3200000524520874*bN))/ $f(1.0499999523162842 + $f(7.400000095367432*bN)))));
}
}
function _18(cj,aa,ac){{let ck=_2p($f($f(ac - cj)/ $f(aa - cj)));
return $f($f(ck*ck)*$f(3 - $f(2*ck)));
}
}
function _19(ci){let $1;{return($1=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))));
}
}
function _1a(ci,cl,m){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18;{let z=($1=$f(0.06199999898672104*$f(ci -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $1)*_2p(($2=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let A=($5=($3=$f(0.06199999898672104*$f(ci -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $3)*_2p(($4=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ci*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f($f(($11=($9=$f(0.06199999898672104*$f(ci -(-3))),$f($9 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $9)*_2p(($10=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($10*$10)*$f(3 - $f(2*$10)))))))),$18=($14=($12=$f(0.06199999898672104*$f(ci -(-3))),$f($12 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $12)*_2p(($13=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($13*$13)*$f(3 - $f(2*$13)))))))),$15=$f(Math.sin($f(ci*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$14)*$14)*($16=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$16))/ $f(1.0499999523162842 + $f(7.400000095367432*$16))))))))+ $f(($17=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($17*$17)*$f(3 - $f(2*$17))))*$f($f($f(1.149999976158142*$15)*$15)+ 0.10000000149011612)))),$f(Math.sqrt($f($f($f(2*$f(cl + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*17)*$f(Math.sqrt($f($f($11*$11)+ $f($18*$18)))))))))*A)/ $f(Math.sqrt($f($f(z*z)+ $f(A*A)))));
}
}
function _1b(ci,cl,m){let $1,$2,$3,$4,$5,$6,$7,$8;{let z=($1=$f(0.06199999898672104*$f(ci -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $1)*_2p(($2=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let A=($5=($3=$f(0.06199999898672104*$f(ci -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ci)*0.01745329238474369))))- $3)*_2p(($4=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ci*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2p($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2p($f($f(ci - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f(Math.sqrt($f($f($f(2*$f(cl + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*17)*$f(Math.sqrt($f($f(z*z)+ $f(A*A))))))));
}
}
function _1c(q){let $1,$2;{return((q>=0)?($1=_2p(q),$f(10 + $f($f(3.5 - 10)*_2p($1)))):($2=_2p((-q)),$f(10 + $f($f(26 - 10)*_2p($2)))));
}
}
function _1d(n,cm,cn){{let cj=new _s().$new($f(n.x - cm.x),$f(n.z - cm.z));
let co=$f(Math.atan2(cj.x,cj.y));
let bI=$f(cj.magnitude + 0.03999999910593033);
{let av=0;
for(;(av<2);(av=(av + 1|0))){for(let ap of _3z){{let bH=_39(new _s().$new($f(Math.sin($f(co + ap))),$f(Math.cos($f(co + ap)))),((av===0)?0.44999998807907104:0.30000001192092896));
if((((_3a(cj,bH).magnitude>bI)&&cn($f(n.x + $f(bH.x*0.5)),$f(n.z + $f(bH.y*0.5))))&&cn($f(n.x + bH.x),$f(n.z + bH.y)))){return bH;
}}
}
}}
return null;
}
}
function _1e(n,cp,cq,cm){{let aa=new _s().$new($f(cm.x - n.x),$f(cm.z - n.z));
let cr=aa.magnitude;
if(((((cr>2.3499999046325684)||(Math.abs($f(cm.y - n.y))>1.600000023841858))||(_37(aa,cp)<=0))||(Math.abs($f($f(aa.x*cp.y)- $f(aa.y*cp.x)))>=0.8999999761581421))){return 1;
}return _2p($f($f($f(cr - 1.2000000476837158)- $f(cq*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1f(ac,bp,ad,cs){{{let bN=((((Math.imul((ac>>>0),374761393)>>>0)+(Math.imul((bp>>>0),668265263)>>>0)>>>0)+(Math.imul((ad>>>0),2147483647)>>>0)>>>0)+(Math.imul((cs>>>0),2246822519)>>>0)>>>0);
(bN=(Math.imul(((bN ^(bN>>>13))>>>0),1274126177)>>>0));
(bN=((bN ^(bN>>>16))>>>0));
(bN=(Math.imul(((bN ^(bN>>>15))>>>0),2246822519)>>>0));
(bN=((bN ^(bN>>>13))>>>0));
return $f($f(((bN&16777215)>>>0))/ 16777215);
}
}
}
function _1g(ct,aN,cu,cv){let $2,$3,$4;{const cw=()=>{let $1;{return $f(aN.syllable*$f(1 + $f(aN.spread*$f($f(2*cv(($1=cx,(cx=($1 + 1|0)),$1)))- 1))));
}
};
let cy=[];
let ck=aN.before;
let cx=0;
{let av=0;
for(;(av<$i(aN.lead));(av=(av + 1|0))){let cz=cw();
cy.push(($2=new _9(),($2.at=ck),($2.seconds=cz),($2.pitch=cu),($2.loud=$f(aN.loud*0.5)),$2));
(ck=$f(ck + cz));
}
}
if((aN.lead>0)){(ck=$f(ck + aN.leadGap));
}let cA=_1j(ct);
let cB=0;
{let cC=0;
for(;(cC<cA.length);(cC=(cC + 1|0))){let cD,cE;($3=$at(cA,cC),(cD=$3[0]),(cE=$3[1]));
let cF=0;
for(let ba of cD){{(cF=(cF + _1l(ba)|0));
}}
let n=0;
{let cG=0;
for(;(cG<cD.length);(cG=(cG + 1|0))){let cH=_1l($at(cD,cG));
let cI=_1k($at(cD,cG));
let cJ=((cH===1)&&_1h($at(cD,cG)));
{let av=0;
for(;(av<cH);(av=(av + 1|0)),(n=(n + 1|0))){let cz=cw();
let cK=((aN.stress==="first")?(av===0):((aN.stress==="last")?(av===(cH - 1|0)):false));
let cL=((cF - 1|0)- n|0);
let cM=cu;
if((cE&&(cL<2))){(cM=$f(cM + $f($f(aN.question*$f((2 - cL|0)))/ 2)));
}else{if((!cE&&(cL<3))){(cM=$f(cM + $f($f(aN.fall*$f((3 - cL|0)))/ 3)));
}}let cN=$f($f(aN.loud*((cK||(aN.stress==="even"))?1:0.75))*((Math.imul(n,2)>=cF)?aN.second:1));
cy.push(($4=new _9(),($4.at=ck),($4.seconds=cz),($4.pitch=cM),($4.loud=cN),($4.stressed=cK),($4.small=cJ),($4.ends=(cL===0)),($4.word=cB),($4.sentence=cC),($4.onset=$at(cI,av)[0]),($4.vowel=$at(cI,av)[1]),$4));
(ck=$f(ck + cz));
}
}
(cB=(cB + 1|0));
if((cG<(cD.length - 1|0))){(ck=$f(ck + aN.wordGap));
if(_20($at(cD,cG))){(ck=$f(ck + aN.afterNumber));
}}
}
}
if((cC<(cA.length - 1|0))){(ck=$f(ck + aN.sentenceGap));
}}
}
return cy;
}
}
function _1h(cO){{return Murmur_smallWords.has($trim($lower(cO),[46,44,63,33,59,58,39]));
}
}
function _1i(cy){let $1;{return((cy.length===0)?0:($1=$at(cy,(cy.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1j(cP){{let aQ=[];
let ct=[];
for(let cQ of cP.split($char(32))){{if((cQ.length===0)){continue;
}if((_1l(cQ)>0)){ct.push(cQ);
}let cR=$code(cQ,(cQ.length - 1|0));
if((((cR===46)||(cR===63))||(cR===33))){if((ct.length>0)){aQ.push([ct,(cR===63)]);
}(ct=[]);
}
}
}
if((ct.length>0)){aQ.push([ct,false]);
}return aQ;
}
}
function _1k(cO){{let aQ=[];
for(let cS of $lower(cO).split($char(45))){{let bP=_1l(cS);
let cj=aQ.length;
let cT=32;
let cU=32;
for(let an of $chars(cS)){{if(!$letter(an)){continue;
}if(("aeiouy".indexOf($char(an))<0)){(cT=an);
}else{if(("aeiouy".indexOf($char(cU))<0)){if(((aQ.length - cj|0)<bP)){aQ.push([cT,an]);
}(cT=32);
}
}(cU=an);
}
}
{while((((aQ.length - cj|0)<bP))){aQ.push([cT,101]);
}}
}
}
return aQ;
}
}
function _1l(cO){{let cx=0;
for(let cS of $lower(cO).split($char(45))){{let cV=0;
let cW=0;
let cX=false;
for(let an of $chars(cS)){{if(!$letter(an)){continue;
}(cW=(cW + 1|0));
let bq=("aeiouy".indexOf($char(an))>=0);
if((bq&&!cX)){(cV=(cV + 1|0));
}(cX=bq);
}
}
if((cW===0)){continue;
}let cY=$text($chars(cS).filter((v)=>$letter(v)));
if((((cV>1)&&cY.endsWith("e"))&&!cY.endsWith("le"))){(cV=(cV - 1|0));
}(cx=(cx + Math.max(1,cV)|0));
}
}
return cx;
}
}
function _1m(P,Q,R,S,V,Y){{if((((P<=0)||(Q<P))||(S>0))){return 1;
}return((R>=P)?(Number.isNaN(V)?30:_2n(V,4,60)):Y);
}
}
function _1n(cE){{return(Number.isNaN(cE)?30:_2n(cE,4,60));
}
}
function _1o(ac){{(ac=_2p(ac));
return $f($f(ac*ac)*$f(3 - $f(2*ac)));
}
}
function _1p(aC){{return $dl(Math.floor((aC*60)));
}
}
function _1q(aL,aE){{for(let aN of aL){{if((aN.id===aE)){return aN.asks;
}}}
return false;
}
}
function _1r(aL,aE){{for(let aN of aL){{if((aN.id===aE)){return true;
}}}
return false;
}
}
function _1s(cZ){{return $f(4 + $f($f(8 - 4)*_2p($f($f(cZ - 15)/ 15))));
}
}
function _1t(da){{return((da&8)!==0);
}
}
function _1u(db,aM,dc,dd){{return(((db|(aM?8:0))|(dc?16:0))|(dd?32:0));
}
}
function _1v(da){{return((da&32)!==0);
}
}
function _1w(da){{return((da&16)!==0);
}
}
function _1x(n,aA,de,df,dg,bh){let $1,$2;{let cj=new _s().$new($f(n.x - de.x),$f(n.z - de.z));
let bH=new _s().$new(aA.x,aA.z);
let b=cj.magnitude;
let f=bH.sqrMagnitude;
if((((df<=0)||(f<1.000000013351432E-10))||(_37(cj,bH)>=0))){return aA;
}let ah=_2p($f((-_37(cj,bH))/ f));
let bI=_3a(cj,_39(bH,ah)).magnitude;
let dh=($1=$f(b + dg),((df<$1)?df:$1));
if((bI>=$f(dh - 9.999999747378752E-06))){return aA;
}(bh.met=true);
let co=((b>9.999999747378752E-05)?_3d(cj,b):_3b(bH.normalized));
let g=new _s().$new(co.y,(-co.x));
let cq=bH.magnitude;
let di=_37(bH,g);
if(((bh.side===0)||(!bh.turned&&(Math.abs(di)>$f(0.30000001192092896*cq))))){(bh.side=((di<0)?(-1):1));
}if(($f(di*$f(bh.side))<$f(0.800000011920929*cq))){(di=$f($f(0.800000011920929*cq)*$f(bh.side)));
}let aa=_3a(cj,_39(g,di));
if((aa.magnitude<dh)){(aa=_39(aa.normalized,dh));
}let dj=_3c(aa,cj);
let bb=($2=((b<df)?dg:0),((cq>$2)?cq:$2));
if((dj.magnitude>bb)){(dj=_39(dj.normalized,bb));
}return new _t().$new_Single_Single_Single(dj.x,aA.y,dj.y);
}
}
function _1y(dk){{return $f(0.46000000834465027*_2p($f(2 - dk)));
}
}
function _1z(af,dk){let $1,$2,$3,$4;{let as_=$f(Math.sqrt(($1=$f(0.5625 - $f(af*af)),((0>$1)?0:$1))));
let dl=$f(0.5600000023841858*($2=$f(as_ / 0.75),((1<$2)?1:$2)));
return((dk<=1)?($3=$f($f(as_ + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(dl - $3)*_2p(dk)))):$f(dl*($4=$f(2 - dk),((0>$4)?0:$4))));
}
}
function _20(cO){{let ba=$lower($trim(cO,[46,44,63,33,59,58]));
for(let cS of ba.split($char(45))){{if(((cS.length>0)&&((((_42.indexOf(cS)>0)||(_43.indexOf(cS)>1))||(cS==="hundred"))||(cS==="thousand")))){return true;
}}}
return false;
}
}
function _21(dm,dn){let $1,$2,$3;{let bS=(-1);
let bw=0;
{let aF=0;
for(;(aF<dm.canopies.length);(aF=(aF + 1|0))){let an=$at(dm.canopies,aF);
if(($at(an,1)<($at(dn,1)+ 1))){continue;
}let do_=Math.max(0,Math.min(1,((1.25 -(($1=($at(an,0)- $at(dn,0)),$2=($at(an,2)- $at(dn,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(an,3)))/ 0.65)));
if((do_>bw)){($3=[aF,do_],(bS=$3[0]),(bw=$3[1]));
}}
}
return [bS,bw];
}
}
function _22(bq){{return Math.max(0,Math.min(1,bq));
}
}
function _23(bh,ap,aq,dp,dq){let $1;{let ab=bh.Inside(ap);
let y=bh.Inside(aq);
($1=[0,1],(dp.v=$1[0]),(dq.v=$1[1]));
{let aF=0;
for(;(aF<3);(aF=(aF + 1|0))){let dr=((aF===1)?(-0.3):(-$at(bh.size,aF)));
let ds=$at(bh.size,aF);
let bD=($at(y,aF)- $at(ab,aF));
if((Math.abs(bD)<1E-06)){if((($at(ab,aF)<dr)||($at(ab,aF)>ds))){return false;
}continue;
}
let ao=((dr - $at(ab,aF))/ bD);
let ck=((ds - $at(ab,aF))/ bD);
(dp.v=Math.max(dp.v,Math.min(ao,ck)));
(dq.v=Math.min(dq.v,Math.max(ao,ck)));
}
}
return(dp.v<dq.v);
}
}
function _24(dt){{return(16000*Math.pow(0.02812499925494194,dt));
}
}
function _25(bh,ab){{let bS=9;
for(let bD of bh.doors){{(bS=Math.min(bS,_28(bD,ab)));
}}
return bS;
}
}
function _26(dm,dn,n){let $1,$2,$3;{let du=0;
for(let bh of dm.rooms){{let dp,dq;if(!($3=_23(bh,dn,n,($1={v:null}),($2={v:null})),(dp=$1.v),(dq=$2.v),$3)){continue;
}for(let ck of [dp,dq]){{if(((ck<=0)||(ck>=1))){continue;
}let dv=_25(bh,[($at(dn,0)+(($at(n,0)- $at(dn,0))*ck)),($at(dn,1)+(($at(n,1)- $at(dn,1))*ck)),($at(dn,2)+(($at(n,2)- $at(dn,2))*ck))]);
if(bh.Holds(dn)){(dv=Math.min(dv,_25(bh,dn)));
}(du=(du +(0.35 +(0.65*Math.max(0,Math.min(1,((dv - 0.8)/ 2.6)))))));
}
}
if(((du*0.75)>=1)){return 1;
}}
}
return(du*0.75);
}
}
function _27(bu,cr,bD,ci){{if((bD>=cr)){return 0;
}let dw=Math.max(0,Math.min(1,((bD -(cr*0.6))/(cr*0.4))));
return(((bD<=bu)?1:Math.pow((bu / bD),ci))*(1 -((dw*dw)*(3 -(2*dw)))));
}
}
function _28(ap,aq){{return Math.sqrt((((($at(ap,0)- $at(aq,0))*($at(ap,0)- $at(aq,0)))+(($at(ap,1)- $at(aq,1))*($at(ap,1)- $at(aq,1))))+(($at(ap,2)- $at(aq,2))*($at(ap,2)- $at(aq,2)))));
}
}
function _29(ac,ad){{return Math.sqrt(((ac*ac)+(ad*ad)));
}
}
function _2a(dt){{return Math.pow(10,(((-12)*dt)/ 20));
}
}
function _2b(dx,dm,dn,at){let $10,$11,$12,$13,$14;{let dy,bw;const dz=(aF,dB,dC,do_)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let ao=$at(dx.sounds,aF);
let df=(ao.place==="round");
let dA=(df||(ao.place==="canopy"));
let n=(df?dn:_2f(dx,ao,dB,(dC??new _p()),dn,dy,dm));
if((n==null)){return;
}let cN=((((ao.level*do_)*((($1=dC)==null?null:$1.loud)??1))*(dA?(df?1:bw):_27(ao.near,ao.far,_28(n,dn),ao.steep)))*(ao.wind?($2=at.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((cN<0.004)){return;
}let dt=(dA?(dD?0.75:0):_26(dm,dn,n));
let dE=(((!dD&&(dy>=0))&&!dA)&&(($3=($at(n,0)- $at($at(dm.canopies,dy),0)),$4=($at(n,2)- $at($at(dm.canopies,dy),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(dm.canopies,dy),3)));
(cN=(cN*(Math.pow(10,(((-12)*dt)/ 20))*(dE?(1 +(0.25*bw)):1))));
if((cN<0.004)){return;
}let dF=(dA?0:(dD?0.12:(0.06 +((dE?0.3:0.1)*bw))));
aQ.push(($5=new _q(),($5.sound=aF),($5.spot=dB),($5.k=((($6=dC)==null?null:$6.k)??0n)),($5.stroke=(dC !=null)),($5.clip=ao.clip),($5.at=n),($5.loud=cN),($5.dull=dt),($5.wet=dF),($5.start=((($7=dC)==null?null:$7.start)??0)),($5.pitch=((($8=dC)==null?null:$8.pitch)??1)),($5.take=((($9=dC)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_21(dm,dn),(dy=$10[0]),(bw=$10[1]));
let dD=$list(dm.rooms).some((v)=>((bh)=>{{return bh.Holds(dn);
}
})(v));
let aQ=[];
{let aF=0;
for(;(aF<dx.sounds.length);(aF=(aF + 1|0))){let ao=$at(dx.sounds,aF);
if((ao.walks !=null)){continue;
}let dG=dx.clips.get(ao.clip);
if(!Number.isNaN(ao.when)){let dH;let O=(($11=at.evening,($11 !=null&&((dH=$11),true)))?(dH - ao.when):(-Infinity));
if(((O>(-0.25))&&(O<$at($at(dG.takes,0),1)))){dz(aF,0,($12=new _p(),($12.k=BigInt(at.jumps)),($12.start=(at.clock - O)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
{let dB=0;
for(;(dB<((($13=ao.at)==null?null:$13.length)??((($14=ao.paths)==null?null:$14.length)??1)));(dB=(dB + 1|0))){if((dG.takes==null)){dz(aF,dB,null,(_2g(ao.hours,at.hour)*((ao.wet !=null)?($at(ao.wet,0)+(($at(ao.wet,1)- $at(ao.wet,0))*at.wet)):1)));
continue;
}
let dI=($most($list(dG.takes),((ck)=>{{return $at(ck,1);
}
}))*1.3);
for(let av of _2h(dx,aF,dB,(at.clock - dI),(at.clock + 0.25),at)){{if(((av.start +($at($at(dG.takes,av.take),1)/ av.pitch))>at.clock)){dz(aF,dB,av,1);
}}}
}
}
}
}
return $list($list($then($order(aQ,((bq)=>{{return bq.loud;
}
}),-1),((bq)=>{{return bq.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _2c(ar,ap,aq,cs){{{let bN=(((((((Math.imul((ar>>>0),374761393)>>>0)^(Math.imul((ap>>>0),668265263)>>>0))>>>0)^(Math.imul((aq>>>0),1274126177)>>>0))>>>0)^(Math.imul((cs>>>0),1103515245)>>>0))>>>0);
(bN=(Math.imul(((bN ^(bN>>>15))>>>0),2246822519)>>>0));
(bN=(Math.imul(((bN ^(bN>>>13))>>>0),3266489917)>>>0));
return(((bN ^(bN>>>16))>>>0)/ 4294967296);
}
}
}
function _2d(aG,ab){let $1;{let bS=$at(aG,0);
let bI=Infinity;
{let aF=1;
for(;(aF<aG.length);(aF=(aF + 1|0))){let ap=$at(aG,(aF - 1|0));
let aq=$at(aG,aF);
let ac=($at(aq,0)- $at(ap,0));
let bp=($at(aq,1)- $at(ap,1));
let ad=($at(aq,2)- $at(ap,2));
let dJ=((ac*ac)+(ad*ad));
let ck=Math.max(0,Math.min(1,(((($at(ab,0)- $at(ap,0))*ac)+(($at(ab,2)- $at(ap,2))*ad))/((dJ===0)?1:dJ))));
let y=[($at(ap,0)+(ac*ck)),($at(ap,1)+(bp*ck)),($at(ap,2)+(ad*ck))];
let dK=_28(y,ab);
if((dK<bI)){($1=[y,dK],(bS=$1[0]),(bI=$1[1]));
}}
}
return bS;
}
}
function _2e(aG,ab){{return _28(_2d(aG,ab),ab);
}
}
function _2f(dx,ao,dB,dL,dn,dy,dm){{if((ao.at !=null)){return $at(ao.at,dB);
}if((ao.line !=null)){return _2d(ao.line,dn);
}if((ao.paths !=null)){let ap=$at($at(ao.paths,dB),0);
let aq=$at($at(ao.paths,dB),1);
return [($at(ap,0)+(($at(aq,0)- $at(ap,0))*dL.along)),($at(ap,1)+(($at(aq,1)- $at(ap,1))*dL.along)),($at(ap,2)+(($at(aq,2)- $at(ap,2))*dL.along))];
}
if((dy<0)){return null;
}let an=$at(dm.canopies,dy);
if((ao.place !=="rim")){return [($at(an,0)+(($at(dn,0)- $at(an,0))*0.6)),$at(an,1),($at(an,2)+(($at(dn,2)- $at(an,2))*0.6))];
}let cp=(Math.atan2(($at(dn,2)- $at(an,2)),($at(dn,0)- $at(an,0)))+(2.4*(_2i(dx.seed,BigInt(dy),dL.k,9)- 0.5)));
return [($at(an,0)+(Math.cos(cp)*$at(an,3))),($at(dn,1)- 1.4),($at(an,2)+(Math.sin(cp)*$at(an,3)))];
}
}
function _2g(dM,dN){{if((dM==null)){return 1;
}let bN=(((dN % 24)+ 24)% 24);
{let aF=0;
for(;(aF<dM.length);(aF=(aF + 1|0))){let ap=$at(dM,aF);
let aq=$at(dM,$rem((aF + 1|0),dM.length));
let dI=((($at(aq,0)- $at(ap,0))+ 24)% 24);
let dH=(((bN - $at(ap,0))+ 24)% 24);
if((dI===0)){(dI=24);
}if((dH<=dI)){return($at(ap,1)+((($at(aq,1)- $at(ap,1))*dH)/ dI));
}}
}
return 0;
}
}
function _2h(dx,aF,dB,cj,aa,at){let $1,$2;{let ao=$at(dx.sounds,aF);
let dO=[];
let bX=BigInt((Math.imul(aF,97)+ dB|0));
let dP=(($1=ao.paths)==null?null:$at($1,dB));
let K=((dP !=null)?(_28($at(dP,0),$at(dP,1))/ ao.pace):((ao.bout !=null)?$at(ao.bout,0):0));
let df=((K>0)?(K +((ao.rests>=0)?ao.rests:$at(ao.bout,1))):0);
let do_=((_2g(ao.hours,at.hour)*((ao.wet !=null)?($at(ao.wet,0)+(($at(ao.wet,1)- $at(ao.wet,0))*at.wet)):1))*(ao.stirred?at.stirred:1));
let cc=(dx.clips.get(ao.clip).takes.length>>1);
let dQ=((ao.pitch !=null)?$at(ao.pitch,0):0.95);
let h=((ao.pitch !=null)?$at(ao.pitch,1):1.06);
{let av=$l($dl(Math.floor((cj / ao.every)))- 1n);
for(;((Number(av)*ao.every)<=aa);(av=$l(av + 1n))){let dR=((Number(av)+(ao.loose*_2i(dx.seed,bX,av,1)))*ao.every);
if(((dR<cj)||(dR>aa))){continue;
}let f=0;
let dS=_2i(dx.seed,bX,av,2);
if((df>0)){let dT=(dR +(df*_2i(dx.seed,bX,0n,3)));
let dU=$dl(Math.floor((dT / df)));
(f=((dT -(Number(dU)*df))/ K));
if((f>1)){continue;
}if((_2i(dx.seed,bX,dU,4)<0.5)){(f=(1 - f));
}(dS=_2i(dx.seed,bX,dU,5));
}
if((dS>=do_)){continue;
}dO.push(($2=new _p(),($2.spot=dB),($2.k=av),($2.start=dR),($2.along=f),($2.take=((cc>0)?(Math.imul(Number(BigInt.asIntN(32,(av&1n))),cc)+ $i(Math.floor((_2i(dx.seed,bX,av,6)*cc)))|0):0)),($2.pitch=(dQ +((h - dQ)*_2i(dx.seed,bX,av,7)))),($2.loud=(0.72 +(0.28*_2i(dx.seed,bX,av,8)))),$2));
}
}
return dO;
}
}
function _2i(ar,ap,aq,cs){{return _2c(ar,Number(BigInt.asIntN(32,ap)),Number(BigInt.asIntN(32,aq)),cs);
}
}
function _2j(aC){{return((0.62 +(0.24*Math.sin(((aC*0.19)+(1.7*Math.sin((aC*0.037)))))))+(0.14*Math.sin(((aC*0.43)+ 2))));
}
}
function _2k(bi){{return Math.abs(bi);
}
}
function _2l(bp,ac){{return $f(Math.atan2(bp,ac));
}
}
function _2m(bi){{return $f(Math.ceil(bi));
}
}
function _2n(dV,dW,dX){{if((dV<dW)){(dV=dW);
}else{if((dV>dX)){(dV=dX);
}}return dV;
}
}
function _2o(dV,dW,dX){{if((dV<dW)){(dV=dW);
}else{if((dV>dX)){(dV=dX);
}}return dV;
}
}
function _2p(dV){{if((dV<0)){return 0;
}if((dV>1)){return 1;
}return dV;
}
}
function _2q(bi){{return $f(Math.cos(bi));
}
}
function _2r(dY,dZ){let $1;{let ea=($1=$f(dZ - dY),_2n($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((ea>180)){(ea=$f(ea - 360));
}return ea;
}
}
function _2s(eb){{return $f(Math.exp(eb));
}
}
function _2t(bi){{return $f(Math.floor(bi));
}
}
function _2u(bi){{return $i(Math.floor(bi));
}
}
function _2v(dV){{return((dV<=0.040449999272823334)?$f(dV / 12.920000076293945):$f(Math.pow($f($f(dV + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _2w(ap,aq,ck){{return $f(ap + $f($f(aq - ap)*_2p(ck)));
}
}
function _2x(ap,aq){{return((ap>aq)?ap:aq);
}
}
function _2y(ap,aq){{return((ap>aq)?ap:aq);
}
}
function _2z(ap,aq){{return((ap<aq)?ap:aq);
}
}
function _30(dY,dZ,ec){{return((Math.abs($f(dZ - dY))<=ec)?dZ:$f(dY + $f((($f(dZ - dY)>=0)?1:(-1))*ec)));
}
}
function _31(bi,ab){{return $f(Math.pow(bi,ab));
}
}
function _32(ck,ed){{return _2n($f(ck - $f($f(Math.floor($f(ck / ed)))*ed)),0,ed);
}
}
function _33(bi){{return $i($round(bi));
}
}
function _34(bi){{return((bi>=0)?1:(-1));
}
}
function _35(bi){{return $f(Math.sin(bi));
}
}
function _36(bi){{return $f(Math.sqrt(bi));
}
}
function _37(ee,ef){{return $f($f(ee.x*ef.x)+ $f(ee.y*ef.y));
}
}
function _38(ap,aq,ck){{(ck=_2p(ck));
return new _s().$new($f(ap.x + $f($f(aq.x - ap.x)*ck)),$f(ap.y + $f($f(aq.y - ap.y)*ck)));
}
}
function _39(ap,bD){{return new _s().$new($f(ap.x*bD),$f(ap.y*bD));
}
}
function _3a(ap,aq){{return new _s().$new($f(ap.x + aq.x),$f(ap.y + aq.y));
}
}
function _3b(ap){{return new _s().$new((-ap.x),(-ap.y));
}
}
function _3c(ap,aq){{return new _s().$new($f(ap.x - aq.x),$f(ap.y - aq.y));
}
}
function _3d(ap,bD){{return new _s().$new($f(ap.x / bD),$f(ap.y / bD));
}
}
function _3e(){{return new _s().$new(0,0);
}
}
function _3f(ee,ef){{return $f($f($f(ee.x*ef.x)+ $f(ee.y*ef.y))+ $f(ee.z*ef.z));
}
}
function _3g(ap,aq,ck){{(ck=_2p(ck));
return new _t().$new_Single_Single_Single($f(ap.x + $f($f(aq.x - ap.x)*ck)),$f(ap.y + $f($f(aq.y - ap.y)*ck)),$f(ap.z + $f($f(aq.z - ap.z)*ck)));
}
}
function _3h(ap,bD){{return new _t().$new_Single_Single_Single($f(ap.x*bD),$f(ap.y*bD),$f(ap.z*bD));
}
}
function _3i(ap,aq){{return new _t().$new_Single_Single_Single($f(ap.x + aq.x),$f(ap.y + aq.y),$f(ap.z + aq.z));
}
}
function _3j(ap,aq){{return new _t().$new_Single_Single_Single($f(ap.x - aq.x),$f(ap.y - aq.y),$f(ap.z - aq.z));
}
}
function _3k(ap,bD){{return new _t().$new_Single_Single_Single($f(ap.x / bD),$f(ap.y / bD),$f(ap.z / bD));
}
}
function _3l(f,eg){{let dr=0;
let ds=(f.length - 1|0);
{while((((ds - dr|0)>1))){let eh=((dr + ds|0)/ 2|0);
if(($at(f,eh)<=eg)){(dr=eh);
}else{(ds=eh);
}}
}
let cz=$f($at(f,ds)- $at(f,dr));
return [dr,((cz>9.999999747378752E-06)?$f($f(eg - $at(f,dr))/ cz):0)];
}
}
function _3m(w){let $1;{return($1=$f(_2n(w,2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
}
}
function _3n(ap,aq){{return $f($f(((ap>aq)?ap:aq)+ 0.05000000074505806)/ $f(((ap<aq)?ap:aq)+ 0.05000000074505806));
}
}
function _3o(aG,ei){let $1,$2,$3,$4,$5;{let ej=new _w();
let aQ=aG.words;
let ek=aG.wide;
let el=aG.space;
let em=(-el);
for(let en of ek){{(em=$f(em + $f(en + el)));
}}
let ac=0;
let eo=(-1);
let cO=0;
let ep=0;
let eq=0;
let er=0;
{let aF=0;
for(;(aF<aQ.length);(aF=(aF + 1|0))){let es=((aF>0)&&_3r($at(aQ,(aF - 1|0))));
if(es){(ep=(ep + 1|0));
}if((((eo<0)||($f($f(ac + el)+ $at(ek,aF))>ei))||((es&&(ac>$f(ei*0.44999998807907104)))&&(em>$f(ei*0.30000001192092896))))){if(((eo>=0)&&es)){(eq=(eq + 1|0));
}(eo=(eo + 1|0));
ej.rows.push(0);
(ac=(-el));
(er=0);
}
(ac=$f(ac + el));
let et=((_1l($at(aQ,aF))>0)?cO:($1=(cO - 1|0),((0>$1)?0:$1)));
ej.parts.push(($2=new _z(),($2.row=eo),($2.word=et),($2.from=ac),($2.to=$f(ac + $at(ek,aF))),$2));
if((aG.advance==null)){(ac=$f(ac + $at(ek,aF)));
}else{for(let an of $chars($at(aQ,aF))){{ej.letters.push(($3=new _x(),($3.c=an),($3.x=ac),($3.row=eo),($3.word=et),($3.part=aF),$3));
(ac=$f(ac + aG.advance(an)));
}
}
}$put(ej.rows,eo,ac);
(em=$f(em - $f($at(ek,aF)+ el)));
(er=(er + 1|0));
if((_1l($at(aQ,aF))>0)){(cO=(cO + 1|0));
}}
}
(ej.lines=ej.rows.length);
for(let bh of ej.rows){{(ej.wide=($4=ej.wide,(($4>bh)?$4:bh)));
}}
if((ej.lines>1)){(ej.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(ej.rows,1,$at)/ ej.wide)),((0>$5)?0:$5))+((er<2)?0.30000001192092896:0))+(((ep>0)&&(eq===0))?0.25:0)));
}return ej;
}
}
function _3p(eg,ch,bj){let $1;{let av=$at(_45,_2o(bj,0,(_45.length - 1|0)));
return _2n($f($f(0.05999999865889549*av)/ $f($f(2*((eg>0.10000000149011612)?eg:0.10000000149011612))*ch)),($1=$f(0.026000000536441803*av),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _3q(eu,ev){let $1;{return($1=$f($f($f(eu + 0.05000000074505806)/ $at(_46,_2o(ev,0,(_46.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _3r(cO){let $1;{return($1=$back(cO,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _3s(ct,aw){{return $f($f(aw + $f($f(ct.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _3t(an){{return $f($f($f(0.2125999927520752*an.linear.r)+ $f(0.7152000069618225*an.linear.g))+ $f(0.0722000002861023*an.linear.b));
}
}
function _3u(cD,ew){let $1;{let en=($1=new _y(),($1.words=cD.split($char(32)).filter((v)=>v)),($1.space=$f(ew(32)*1.100000023841858)),($1.advance=ew),$1);
(en.wide=$made(en.words.length,()=>0));
{let aF=0;
for(;(aF<en.words.length);(aF=(aF + 1|0))){for(let an of $chars($at(en.words,aF))){{$put(en.wide,aF,$f($at(en.wide,aF)+ ew(an)));
}}
}}
return en;
}
}
function _3v(aG,bb){let $1,$2,$3;{const dz=(ei)=>{{let aq=_3o(aG,ei);
if(((aq.wide<=$f(((bb>ex)?bb:ex)+ 9.999999747378752E-05))&&!aQ.some((v)=>((bF)=>{{return((bF.lines===aq.lines)&&(Math.abs($f(bF.wide - aq.wide))<0.0010000000474974513));
}
})(v)))){aQ.push(aq);
}return;
}
};
let aQ=[];
let ex=0;
let dJ=_3o(aG,1000000).wide;
for(let en of aG.wide){{(ex=((ex>en)?ex:en));
}}
for(let Z of _47){{let ey=($1=((Z<bb)?Z:bb),((ex>$1)?ex:$1));
dz($f(ey + 0.0010000000474974513));
dz($f(($3=($2=$f($f(dJ / $f(Math.ceil($f(dJ / ey))))*1.1200000047683716),((ey<$2)?ey:$2)),((ex>$3)?ex:$3))+ 0.0010000000474974513));
}
}
return aQ;
}
}
function _3w(ct,bb,ew){{return _3v(_3u(ct,ew),bb);
}
}
function _3x(ap,bL){{let ao=0;
for(let aq of bL){{if(((Math.abs($f(ap.x - aq.x))<$f($f(ap.w + aq.w)- 9.999999974752427E-07))&&(Math.abs($f(ap.y - aq.y))<$f($f(ap.h + aq.h)- 9.999999974752427E-07)))){(ao=$f(ao + $f($f(ap.Over(aq)*aq.much)+ 9.999999974752427E-07)));
}}}
return ao;
}
}
function _3y(ap,ba,aq,cd){let $1,$2,$3,$4,$5;{return(($f(ap - ba)>=$f($f(aq + cd)- 9.999999747378752E-06))?($1=new _11(),($1.s=1),($1.gap=($2=$f($f($f(ap - ba)- aq)- cd),((0>$2)?0:$2))),$1):(($f(ap + ba)<=$f($f(aq - cd)+ 9.999999747378752E-06))?($3=new _11(),($3.s=(-1)),($3.gap=($4=$f($f($f(aq - cd)- ap)- ba),((0>$4)?0:$4))),$3):($5=new _11(),($5.gap=$f($f(ap - aq)/ cd)),$5)));
}
}
let _3z=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _40=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _41=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _42=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _43=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _44=[25,60,110,170];
let _45=[1,1.2000000476837158,1.4500000476837158,1.75];
let _46=[10.5,13,17];
let _47=[5,6.5,8,9.5,11,13,15,17.5,20];
let _48=new _s().$new(0.10000000149011612,0.12999999523162842);
let _49=new _s().$new(0.12999999523162842,0.17000000178813934);
let _4a=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1l,Beats:_1g,Seconds:_1i};
export const TownHearing$={Most:12,Salted:97,Luck:_2c,ShareAt:_2g,Fall:_27,Cutoff:_24,CapOver:_21,OffLine:_2e,Strokes:_2h,Heard:_2b};
export const TownShape_Room$={make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const SittingAsks$={fresh:()=>new _f()};
export const SitTogether$={make:(...a)=>new _e().$new(...a),fresh:()=>new _e()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _a()};
export const SitAsked$={fresh:()=>new _c()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1u,Roused:_1v,Asks:_1t,Told:_1w};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _45;},get Contrast(){return _46;},Several_String_Single_FuncOfCharSingle:_3w,Several_Line_Single:_3v,Lasts:_3s,CapitalAt:_3p,LightOf:_3t,Against:_3n,Darkest:_3q};
export const WordsLaid_Line$={fresh:()=>new _y()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _48;},get Skull(){return _49;},fresh:()=>new _10()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _12().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _12()};
export const PersonTurns$={Soft:_1o};
export const FaceNear$={fresh:()=>new _6()};
export const SolidWalk$={FaceKept:_1z,fresh:()=>new _g()};
export const WalkedLine$={At:_3l};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1e,GivesTo:_1d};
export const Color$={fresh:()=>new _r()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _t().$new_Single_Single_Single(...a),fresh:()=>new _t()};
export const Vector2$={make:(...a)=>new _s().$new(...a),fresh:()=>new _s()};
export const RopeBridge$={make:(...a)=>new _b().$new(...a),fresh:()=>new _b()};
export const BridgeCrew$={fresh:()=>new _0()};
export const ClothWing$={make:(...a)=>new _5().$new(...a),Stalled:_19,SteadySpeed:_1b,SteadySink:_1a,Glide:_15,fresh:()=>new _5()};
export const WingAir$={ByHeight:_3m,fresh:()=>new _u()};
export const CityMurmur$={fresh:()=>new _4()};
export const TownNow$={fresh:()=>new _j()};
export const TownShape$={fresh:()=>new _k()};
export const TownSounds$={fresh:()=>new _m()};
export const TownSounds_Clip$={fresh:()=>new _n()};
export const TownSounds_Sound$={fresh:()=>new _o()};
