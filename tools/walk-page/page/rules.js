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
}let l=((i&&(e>9.999999747378752E-05))?_2r($f($f(g - b.side)/ e),(-2),2):0);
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
Carried(m){let $1,$2,$3;{return _2t($f($f($f($f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*this.fast)*this.fast)*17)*($1=this.steep,($2=$f(0.06199999898672104*$f($1 -(-3))),$f($2 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$1)*0.01745329238474369))))- $2)*_2t(($3=_2t($f($f($1 - 15)/ $f(23 - 15))),$f($f($3*$3)*$f(3 - $f(2*$3))))))))))/ $f($f(2*$f(this.load + 24))*9.8100004196167)));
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
Flies(e,q,r,s,t,u,v,w,x,m){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19;{let y=((t>=2)?1:0.4000000059604645);
(this.steep=$f(this.steep + $f($f(($1=$f(q*((t>=2)?1:0.6000000238418579)),(($1>=0)?($2=_2t($1),$f(10 + $f($f(3.5 - 10)*_2t($2)))):($3=_2t((-$1)),$f(10 + $f($f(26 - 10)*_2t($3))))))- this.steep)*$f(1 - $f(Math.exp($f((-e)/ 0.44999998807907104)))))));
let z=$f($f($f($f($f(0.5*$f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300)))))*this.fast)*this.fast)*17)/ $f(this.load + 24));
let A=$f(z*($4=this.steep,($5=$f(0.06199999898672104*$f($4 -(-3))),$f($5 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$4)*0.01745329238474369))))- $5)*_2t(($6=_2t($f($f($4 - 15)/ $f(23 - 15))),$f($f($6*$6)*$f(3 - $f(2*$6))))))))));
let B=$f(z*($7=this.steep,$10=($8=$f(0.06199999898672104*$f($7 -(-3))),$f($8 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$7)*0.01745329238474369))))- $8)*_2t(($9=_2t($f($f($7 - 15)/ $f(23 - 15))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$11=$f(Math.sin($f($7*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$10)*$10)*($13=$f(($12=$f($f(x + 1.5)+ 0.8999999761581421),((0>$12)?0:$12))/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$13))/ $f(1.0499999523162842 + $f(7.400000095367432*$13))))))))+ $f(($14=_2t($f($f($7 - 15)/ $f(23 - 15))),$f($f($14*$14)*$f(3 - $f(2*$14))))*$f($f($f(1.149999976158142*$11)*$11)+ 0.10000000149011612)))));
let C=_2r($f(0.44999998807907104 + $f(0.054999999701976776*this.fast)),0.44999998807907104,1.2999999523162842);
let D=$f(_2r($f(r + $f(0.11999999731779099*s)),(-1),1)*y);
if((t===1)){(D=$f(D - 0.14000000059604645));
}let E=$f($f($f(0.41999998688697815*D)*C)*$f(1 - $f(0.6000000238418579*($15=_2t($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($15*$15)*$f(3 - $f(2*$15)))))));
let F=_2t($f($f(0.8500000238418579 - Math.abs(this.bank))/ 0.30000001192092896));
if(($f(E*this.bank)>0)){(E=$f(E*F));
}let G=$f(1 - _2t($f(Math.abs(r)/ 0.25)));
let H=($16=$f(0.07500000298023224*_2t($f($f(0.3199999928474426 - Math.abs(this.bank))/ 0.15000000596046448))),$17=$f((-0.3799999952316284)*G),$f($16 + $f($f($17 - $16)*_2t(w))));
(this.bank=_2r($f(this.bank + $f($f($f(E + $f(H*this.bank))+ v)*e)),(-0.8500000238418579),0.8500000238418579));
(this.slip=$f(this.slip + $f($f($f(0.3199999928474426*$f(Math.sin(this.bank)))- this.slip)*$f(1 - $f(Math.exp($f((-e)/ 1.100000023841858)))))));
let I=($18=this.fast,(($18>3)?$18:3));
(this.fast=_2r($f(this.fast - $f($f(B + $f(9.8100004196167*$f(Math.sin(this.climb))))*e)),1,32));
(this.climb=_2r($f(this.climb + $f($f($f($f(A*$f(Math.cos(this.bank)))- $f(9.8100004196167*$f(Math.cos(this.climb))))/ I)*e)),(-1.350000023841858),0.8999999761581421));
(this.heading=$f(this.heading + $f($f($f(A*$f(Math.sin(this.bank)))/ $f(I*($19=$f(Math.cos(this.climb)),((0.30000001192092896>$19)?0.30000001192092896:$19))))*e)));
let J=_3m(_3l(this.Way,this.fast),u);
(this.sinks=(-J.y));
(this.at=_3m(this.at,_3l(J,e)));
}
}
get Flutters(){let $1,$2;{return((this.stage===1)?_2t($f(($1=_2t($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))))+ $f(0.6000000238418579*($2=_2t($f($f(this.fast - 13)/ $f(20 - 13))),$f($f($2*$2)*$f(3 - $f(2*$2))))))):0);
}
}
Meets(e,K,L,M,u){let $1;{if((this.stage===2)){(this.fast=($1=$f(this.fast - $f(3*e)),((0>$1)?0:$1)));
(this.bank=$f(this.bank*$f(Math.exp($f((-e)*3)))));
(this.climb=0);
let N=_3m(_3l(this.Way,this.fast),new _t().$new_Single_Single_Single(u.x,0,u.z));
(this.at=_3m(this.at,_3l(N,e)));
(this.at.y=$f($f(K + 1.5)- 0.11999999731779099));
(this.steps=$f(this.steps + $f($f($f(Math.sqrt($f($f($f(N.x*N.x)+ $f(N.y*N.y))+ $f(N.z*N.z))))*e)/ 0.8999999761581421)));
if((new _s().$new(N.x,N.z).magnitude<4.199999809265137)){this.Ends(2);
}return;
}
if(((this.stage !==1)||($f(this.at.y - 1.5)>K))){return;
}(this.at.y=$f(K + 1.5));
let x=this.OverGround(u);
if(M){this.Ends(4);
}else{if((((this.sinks>1.899999976158142)||(Math.abs(this.bank)>0.5))||(L?(x>13.5):(x>11)))){this.Ends((L?3:4));
}else{if(L){(this.stage=2);
}else{this.Ends(1);
}}}}
}
OverGround(u){{let J=_3m(_3l(this.Way,this.fast),u);
return $f(Math.sqrt($f($f(J.x*J.x)+ $f(J.z*J.z))));
}
}
get RibbonTo(){{return(-this.slip);
}
}
Runs(e,O,g,P,Q,u,m){let $1;{let R=(-$f($f(u.x*$f(Math.sin(this.heading)))+ $f(u.z*$f(Math.cos(this.heading)))));
(this.foot=$f(this.foot + _2r($f($f(O*6.400000095367432)- this.foot),$f((-9)*e),$f(4.199999809265137*e))));
(this.at=_3m(this.at,_3l(new _t().$new_Single_Single_Single($f($f($f(Math.sin(this.heading))*this.foot)+ $f($f(Math.cos(this.heading))*g)),0,$f($f($f(Math.cos(this.heading))*this.foot)- $f($f(Math.sin(this.heading))*g))),e)));
(this.steps=$f(this.steps + $f($f(Math.abs(this.foot)*e)/ 0.800000011920929)));
(this.fast=($1=$f(this.foot + R),((0>$1)?0:$1)));
(this.climb=0);
(this.steep=10);
(this.at.y=$f(P + 1.5));
if(Q){return;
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
Step(S,T,U,V,W,X,Y,Z,aa,ab){let $1;{let ac=_1n(S,T,U,V,Y,ab);
(X=((0>X)?0:X));
if((ac<=1)){if((this.Pace>1)){(this.Stopped=(((V>0)&&(T>=S))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(W !==0))){if(!this.Held){(this.Stopped=W);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(ac - 1)*X)/ 3)),((ac<$1)?ac:$1)));
}}let ad=(Z +(this.Pace*X));
if(((this.Pace>1)&&(ad>=aa))){(ad=aa);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(ad - Z));
return ad;
}
}
}
class _b{
constructor(){this.a=new _t();this.across=new _s();this.at=$made(6,()=>0);this.b=new _t();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _s();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2t($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _2r(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(ae,f,g){{let af=$f(ae.x - this.a.x);
let ag=$f(ae.z - this.a.z);
(f.v=$f($f(af*this.way.x)+ $f(ag*this.way.y)));
(g.v=$f($f(af*this.across.x)+ $f(ag*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let ah=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(ah.x - this.a.x)*this.across.x)+ $f($f(ah.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(ae.y - ah.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,ai){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,ai);
}
}
Place_BridgePose_Single_Single_Single(aj,f,g,ai){let $1;{let ak=_2t($f(f / this.length));
let al=$f(Math.sin($f(3.1415927410125732*ak)));
let am=$f(Math.sin($f(6.2831854820251465*ak)));
let an=$f(Math.sin($f(9.42477798461914*ak)));
let ao=$f($f(aj.swing1*al)+ $f(aj.swing2*am));
let ap=$f($f(aj.twist*al)- $f(0.2199999988079071*ao));
let aq=$f(Math.cos(ap));
let ar=$f(Math.sin(ap));
let l=$f($f($f(g*aq)- $f(ai*ar))+ ao);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_2t(ak))))- $f($f(6.800000190734863*ak)*$f(1 - ak)))+ $f(aj.give1*al))+ $f(aj.give2*am))+ $f(aj.give3*an))+ $f($f(0.18000000715255737*ao)*ao))+ $f(g*ar))+ $f(ai*aq));
return new _t().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _3(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(as_,at,au){let $1;{(this.a=as_);
(this.b=at);
let av=new _s().$new($f(at.x - as_.x),$f(at.z - as_.z));
(this.length=av.magnitude);
(this.way=_3h(av,this.length));
(this.across=new _s().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1g(1,2,3,(au + 141|0))))),$i($round($1))));
}
return this;}
Step(aw,N,ax){{{let ay=0;
for(;(ay<6);(ay=(ay + 1|0))){$put(this.push,ay,0);
}}
let az=$f($lf($ldiv(aw,216000n,true))*0.01666666753590107);
let aA=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(az*0.4099999964237213))))*$f(Math.sin($f($f(az*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*ax)*aA)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(az*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*ax)*$f(Math.sin($f($f(az*1.1299999952316284)+ 2)))));
{let ay=0;
for(;(ay<N.length);(ay=(ay + 1|0))){let aB=$at(N,ay);
let ak=_2t($f(aB.along / this.length));
let al=$f(Math.sin($f(3.1415927410125732*ak)));
let am=$f(Math.sin($f(6.2831854820251465*ak)));
let an=$f(Math.sin($f(9.42477798461914*ak)));
let aC=$f(0.20000000298023224*(aB.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_4a,0)*$at(_4a,0))*aC)*al)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_4a,1)*$at(_4a,1))*aC)*0.4000000059604645)*am)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_4a,2)*$at(_4a,2))*aC)*0.20000000298023224)*an)));
let aD=$f(Math.sin($f($f(3.1415927410125732*aB.along)/ 0.7200000286102295)));
let r=_2r($f(aB.side / 0.41999998688697815),(-1),1);
let aE=$f($f($f($f(1*r)*0.3499999940395355)+ $f(0.5*aB.sideways))+ $f(0.25*aD));
$put(this.push,3,$f($at(this.push,3)+ $f(aE*al)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aE*0.699999988079071)*am)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*r)+ $f(0.25*aD))*al)));
}
}
if((N.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_4a,5))*$at(_4a,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((N.length - 2|0)))*0.699999988079071)));
}{let ay=0;
for(;(ay<6);(ay=(ay + 1|0))){$put(this.going,ay,$f($at(this.going,ay)+ $f($f($f($at(this.push,ay)- $f($f($at(_4a,ay)*$at(_4a,ay))*$at(this.at,ay)))- $f($f($f(2*$at(_4b,ay))*$at(_4a,ay))*$at(this.going,ay)))*0.01666666753590107)));
$put(this.at,ay,_2r($f($at(this.at,ay)+ $f($at(this.going,ay)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2t($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aF,N,ax){{let aw=_1q(aF);
if((((this.tick===(-9223372036854775808n))||($l(aw - this.tick)>240n))||(aw<$l(this.tick - 240n)))){(this.tick=$l(aw - 240n));
}{for(;(this.tick<aw);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,N,ax);
}}
}
}
}
class _c{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(aG){{if(((!aG||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(aH){{{let aI=(this.asked.length - 1|0);
for(;(aI>=0);(aI=(aI - 1|0))){if(($at(this.asked,aI)===aH)){$removeAt(this.asked,aI);
}}}
}
}
KnowsAll(){{for(let aH of this.sat){{if(!this.asked.includes(aH)){this.asked.push(aH);
}}}
}
}
Shows(aJ,aK,az){{(this.Now=aJ);
(this.About=aK);
(this.left=az);
}
}
Sits(aL,ai){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((aL>=0)){this.Shows(3,aL,4);
}else{if(((ai===0)&&(this.Now===2))){(this.left=0);
}else{if((((ai>0)&&(ai !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(aM,aN,aO){{if(((((this.Now===1)&&(aM||!_1r(aO,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((aM||(aN<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aN,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(aP,aM,aO,X){let $1,$2,$3,$4;{(X=((0>X)?0:X));
(this.sinceAsked=$f(this.sinceAsked + X));
let aL=(-1);
let aN=(-1);
let ai=0;
{let aI=(this.sat.length - 1|0);
for(;(aI>=0);(aI=(aI - 1|0))){if(!_1r(aO,$at(this.sat,aI))){if(_1s(aO,$at(this.sat,aI))){(aL=$at(this.sat,aI));
}this.Forgets($at(this.sat,aI));
$removeAt(this.sat,aI);
}
}}
for(let aQ of aO){{if(!aQ.asks){(ai=(ai +(aQ.told?101:100)|0));
continue;
}
if(!this.sat.includes(aQ.id)){this.sat.push(aQ.id);
}if(((aN<0)&&!this.asked.includes(aQ.id))){(aN=aQ.id);
}}
}
if(aP){this.Sits(aL,ai);
}else{this.Stands(aM,aN,aO);
}(this.Told=((!aP&&(this.sat.length>0))&&(aN<0)));
(this.upWas=(aP?ai:0));
(this.left=($1=$f(this.left - X),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(X / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(aR,X){let $1;{(this.holds=(aR?($1=$f(this.holds - X),((0>$1)?0:$1)):0));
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
Seats(S,aS,V,X){{let aT=((S>0)&&(aS>=S));
if((aT&&!this.Everybody)){(this.AtSea=(V>0));
}if(!aT){(this.AtSea=false);
}(this.SatFor=(aT?$f(this.SatFor +((0>X)?0:X)):0));
(this.Everybody=aT);
}
}
$new(){this.$new_Hurry_PassingTime(new _7(),new _a());
{}
return this;}
$new_Hurry_PassingTime(aU,aV){{(this.hurry=aU);
(this.passing=aV);
}
return this;}
StepAshore(S,aS,U,V,W,X,Y,Z,aa){{return this.passing.Step(S,((this.AtSea||(this.hurry.Times>1))?0:aS),U,V,W,X,Y,Z,aa,$f(4 + $f($f(8 - 4)*_2t($f($f(this.SatFor - 15)/ 15)))));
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
Step(aW,aX,aY,aZ,X){let $1,$2,$3;{(X=((0>X)?0:X));
let ba=(this.answered>0);
(this.answered=($1=$f(this.answered - X),((0>$1)?0:$1)));
if(!aW){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let bb=((!this.sat||(($2=_2v(this.yaw,aY),Math.abs($2))>8))||(Math.abs($f(this.pitch - aZ))>8));
if(bb){(this.yaw=aY);
(this.pitch=aZ);
}
(this.sat=true);
if(this.Roused){return false;
}if(ba){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + X));
if((((!bb||aX)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((bb&&!aX)?0:$f(this.Still + X)));
if((this.Still<(aX?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _g{
constructor(){this.before=new _t();this.stand=new $Table();this.stepped=false;this.wished=new _t();}
Given(bc){let $1,$2,$3;{let bd;let be=0;
if(($2=this.stand.read(bc,($1={v:null}),null),(bd=$1.v),$2)){{let aI=0;
for(;(aI<bd.at.length);(aI=(aI + 1|0))){(be=($3=$at(bd.room,aI).given,((be>$3)?be:$3)));
}}
}return be;
}
}
Stand(bc,n,bf){let $1,$2;{let bd;if(((n==null)||(n.length===0))){this.stand.delete(bc);
return;
}
if(!($2=this.stand.read(bc,($1={v:null}),null),(bd=$1.v),$2)){this.stand.set(bc,(bd=new _i()));
}(bd.at=n);
(bd.faces=bf);
if((bd.room.length<n.length)){(bd.room=$sized(bd.room,n.length,()=>new _h(),true));
}}
}
Step(n,aD,e,bg,bh){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return aD;
}let O=new _s().$new(aD.x,aD.z).magnitude;
let bi=((this.stepped&&(O>9.999999747378752E-06))&&(new _s().$new($f(n.x - this.before.x),$f(n.z - this.before.z)).magnitude<$f(0.30000001192092896*new _s().$new(this.wished.x,this.wished.z).magnitude)));
let bj=null;
for(let bd of this.stand.values()){{{let aI=0;
for(;(aI<bd.at.length);(aI=(aI + 1|0))){let bk=$at(bd.room,aI);
if((bk.met&&bi)){(bk.stuck=$f(bk.stuck + e));
if(((bk.stuck>0.10000000149011612)&&!bk.turned)){($1=[true,(-bk.side|0),0],(bk.turned=$1[0]),(bk.side=$1[1]),(bk.stuck=$1[2]));
}else{if((bk.turned&&((bj??(bj=((bh==null)||bh(_3o(aD,O)))))===true))){(bk.given=($2=$f(bk.given + $f(e /((bk.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bk.met){($3=[($4=$f(bk.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bk.turned&&(bk.given>0))],(bk.given=$3[0]),(bk.stuck=$3[1]),(bk.turned=$3[2]));
}}(bk.met=false);
}
}
}}
($5=[n,aD,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let ap=0;
for(;(ap<2);(ap=(ap + 1|0))){for(let bd of this.stand.values()){{{let aI=0;
for(;(aI<bd.at.length);(aI=(aI + 1|0))){let bk=$at(bd.room,aI);
if((Math.abs($f($at(bd.at,aI).y - n.y))>1.399999976158142)){continue;
}if((bd.faces !=null)){let bl=$at(bd.faces,aI);
(aD=_1y(n,aD,bl.at,($6=$f($f(bl.at.y - n.y)- bg),$7=bk.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_2t($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bk));
}
(aD=_1y(n,aD,$at(bd.at,aI),$f(0.46000000834465027*_2t($f(2 - bk.given))),$f(2*e),bk));
}
}
}}
}}
return aD;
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
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _j();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _k{
constructor(){this.canopies=[];this.rooms=[];}
}
class _l{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _l();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(ae){{let z=this.Inside(ae);
return((((Math.abs($at(z,0))<=$at(this.size,0))&&(Math.abs($at(z,2))<=$at(this.size,2)))&&($at(z,1)>=(-0.3)))&&($at(z,1)<=$at(this.size,1)));
}
}
Inside(ae){{let af=($at(ae,0)- $at(this.at,0));
let ag=($at(ae,2)- $at(this.at,2));
return [((af*this.cos)-(ag*this.sin)),($at(ae,1)- $at(this.at,1)),((af*this.sin)+(ag*this.cos))];
}
}
$new(n,bm,bn,bo,bp){{(this.at=n);
(this.size=bm);
(this.sin=bn);
(this.cos=bo);
(this.doors=bp);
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
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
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
$new_Single_Single_Single_Single(bk,bq,at,as_){{(this.r=bk);
(this.g=bq);
(this.b=at);
(this.a=as_);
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
Normalize(){{let br=this.magnitude;
if((br>9.999999747378752E-06)){this.$set(_3h(this.$copy(),br));
}else{this.$set(_3i());
}}
}
$new(af,bs){{(this.x=af);
(this.y=bs);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bt=new _s().$new(this.x,this.y);
bt.Normalize();
return bt;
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
$new_Single_Single_Single(af,bs,ag){{(this.x=af);
(this.y=bs);
(this.z=ag);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _u{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _u();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _v{
constructor(){this.breath=new _s();this.floor=0;this.ground=null;this.sea=0;this.seed=0;this.thick=null;this.top=null;this.wall=new _s();this.wind=new _s();}
At(ae){{let u=this.Blows(ae);
return new _t().$new_Single_Single_Single(u.x,$f(this.SlopeAt(ae,u)+ this.CloudAt(ae)),u.y);
}
}
Blows(ae){let $1,$2;{let bu=($1=$f(_2r($f(ae.y - this.sea),2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
let bv=$f(ae.x - this.wall.x);
let bw=$f(ae.z - this.wall.y);
let bx=$f(1 -($2=_2t($f($f($f(Math.sqrt($f($f(bv*bv)+ $f(bw*bw))))- 90)/ $f(420 - 90))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
return new _s().$new($f($f(this.wind.x*bu)+ $f(this.breath.x*bx)),$f($f(this.wind.y*bu)+ $f(this.breath.y*bx)));
}
}
CloudAt(ae){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let by=this.thick(ae.x,ae.z);
let h=this.top(ae.x,ae.z);
let bz=($1=$f(this.floor - 420),$2=_2t($f($f(ae.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
let x=($3=$f(h - 60),$4=_2t($f($f(ae.y - $3)/ $f($f(h + 60)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))));
let bA=$f($f(1.899999976158142*($5=_2t($f($f(by - 0.5)/ $f(0.8999999761581421 - 0.5))),$f($f($5*$5)*$f(3 - $f(2*$5)))))- $f(0.8999999761581421*$f(1 -($6=_2t($f($f(by - 0.15000000596046448)/ $f(0.5 - 0.15000000596046448))),$f($f($6*$6)*$f(3 - $f(2*$6)))))));
let bB=$f($f(1.5*$f(by - 0.3499999940395355))- 1.100000023841858);
return($10=($7=$f(bA*bz),$f($7 + $f($f(bB - $7)*_2t(($8=this.floor,$9=_2t($f($f(ae.y - $8)/ $f($f(this.floor + 80)- $8))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$f($10 + $f($f((-0.25)- $10)*_2t(x))));
}
}
SlopeAt(ae,u){let $1,$2;{let bC=u.magnitude;
if((bC<0.009999999776482582)){return 0;
}let bD=$f(u.x / bC);
let bE=$f(u.y / bC);
let ai=0;
let bF=0;
for(let bG of _4g){{let bx=$f(1 - $f(bG / 190));
(ai=($1=$f(bx*_2t($f($f($f(this.ground($f(ae.x + $f(bD*bG)),$f(ae.z + $f(bE*bG)))- ae.y)+ 50)/ 100))),((ai>$1)?ai:$1)));
(bF=($2=$f(bx*_2t($f($f($f(this.ground($f(ae.x - $f(bD*bG)),$f(ae.z - $f(bE*bG)))- ae.y)+ 50)/ 100))),((bF>$2)?bF:$2)));
}
}
return $f(bC*$f($f(0.6200000047683716*ai)- $f(0.44999998807907104*bF)));
}
}
Tilts(ae){let $1,$2;{let bB=this.Within(ae);
let bz=$f($f(($1=$f(this.floor - 420),$2=_2t($f($f(ae.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 - bB))*((ae.y<this.floor)?1:0));
let as_=$f($f(this.seed)*0.3700000047683716);
let bH=$f($f($f(0.5*$f(Math.sin($f($f($f(ae.x / 61)+ $f(ae.z / 83))+ as_))))+ $f(0.30000001192092896*$f(Math.sin($f($f($f(ae.z / 29)- $f(ae.y / 23))+ $f(as_*2.0999999046325684))))))+ $f(0.20000000298023224*$f(Math.sin($f($f($f(ae.x / 13)+ $f(ae.y / 17))+ $f(as_*3.700000047683716))))));
return $f(bH*$f($f(0.08500000089406967*bB)+ $f(0.02199999988079071*bz)));
}
}
Within(ae){let $1,$2,$3,$4;{let h=this.top(ae.x,ae.z);
return $f(($1=$f(this.floor - 25),$2=_2t($f($f(ae.y - $1)/ $f($f(this.floor + 30)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 -($3=$f(h - 20),$4=_2t($f($f(ae.y - $3)/ $f($f(h + 25)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))))));
}
}
}
class _w{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _w();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(bI){let $1,$2;{let as_=($1=$f($f(Math.abs($f(this.x - bI.x))- this.w)- bI.w),((0>$1)?0:$1));
let at=($2=$f($f(Math.abs($f(this.y - bI.y))- this.h)- bI.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(as_*as_)+ $f(at*at))));
}
}
In(bJ){{return(($f(Math.abs(this.x)- this.w)<$f(bJ*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(bI){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(bI.x + bI.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(bI.x - bI.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(bI.y + bI.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(bI.y - bI.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _x{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _y{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _y();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _z{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _10{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _10();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _11{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _t();this.hem=0;this.placed=false;this.pos=new _s();this.share=0;this.side=0;this.size=(-1);this.x=new _12();this.xs=[];this.y=new _12();this.ys=[];}
Best(aT,bK,aM){let $1,$2,$3,$4;{$sorts(aT,((as_,at)=>{{return $less(as_[0],at[0]);
}
}));
let bL=Infinity;
{let aI=0;
for(;((aI<aT.length)&&(aI<10));(aI=(aI + 1|0))){let n,at,ay,ar;let bM=$f($at(aT,aI)[0] +((($1=aM)==null?null:$1($at(aT,aI)[1]))??0));
if((bM>=bL)){continue;
}(bL=bM);
($2=$at(aT,aI),(n=$2[1]),(at=$2[2]),(ay=$2[3]),(ar=$2[4]));
($3=[at,ay,ar],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_48(n.x,n.w,bK.x,bK.w),_48(n.y,n.h,bK.y,bK.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(aJ,h,bN,bK,bO,bP,aM){let $1;{let aT=[];
for(let at of _45(aJ,$f($f($f($f(bN.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let ay of _4m){{let bd,bQ;if(((ay<1)&&($f(bP*ay)<0.025974001735448837))){continue;
}($1=this.Sized(at,bP,ay,h,bN.aspect),(bd=$1[0]),(bQ=$1[1]));
this.Weigh(aT,at,bd,bQ,ay,bK,bO,bN.aspect);
}
}
}}
this.Best(aT,bK,aM);
}
}
Hang(bd,bQ,bN,bR,bf,e){let $1,$2,$3,$4,$5,$6,$7;{let bK=bN.Box(bR.at,_4l,bR.size);
if((!this.placed||(this.aspect !==bN.aspect))){let aT=[];
this.Weigh(aT,null,bd,bQ,1,bK,bf,bN.aspect);
if((aT.length===0)){return null;
}this.Best(aT,bK,null);
(this.aspect=bN.aspect);
}
let bS=this.Keep(new _s().$new(($1=this.x,$2=bK.x,$3=bK.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + bd)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bK.y,$6=bK.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bQ)+ $4.gap))):$f($5 + $f($4.gap*$6))))),bd,bQ,bK,bf,bN.aspect);
(this.pos=(this.placed?_3c(this.pos,bS,$f(1 - $f(Math.exp($f((-5)*e))))):bS));
(this.placed=true);
let n=this.Keep(this.pos,bd,bQ,bK,bf,bN.aspect);
return($7=new _w(),($7.x=n.x),($7.y=n.y),($7.w=bd),($7.h=bQ),($7.ahead=bK.ahead),($7.far=bK.far),($7.much=1),$7);
}
}
Keep(bS,bd,bQ,bK,bO,bJ){let $1,$2,$3,$4,$5;{let bT=($1=$f($f($f(bJ*0.5)- 0.03999999910593033)- bd),((0>$1)?0:$1));
let bU=($2=$f(0.46000000834465027 - bQ),((0>$2)?0:$2));
let bx=($3=new _w(),($3.x=_2r(bS.x,(-bT),bT)),($3.y=_2r(bS.y,(-bU),bU)),($3.w=bd),($3.h=bQ),$3);
if((_47(bx,bO)<=0)){return new _s().$new(bx.x,bx.y);
}this.Rooms(bd,bQ,bK,bO,bJ,bx);
let bL=Infinity;
let bV=new _s().$new(bx.x,bx.y);
for(let bW of this.xs){{for(let bX of this.ys){{let bY=_47(($4=new _w(),($4.x=bW),($4.y=bX),($4.w=bd),($4.h=bQ),$4),bO);
let bM=$f($f($f(bY*4000)+((bY>0)?60:0))+ new _s().$new($f(bW - bx.x),$f(bX - bx.y)).magnitude);
if((bM<bL)){($5=[bM,new _s().$new(bW,bX)],(bL=$5[0]),(bV=$5[1]));
}}
}
}}
return bV;
}
}
PlaceLine(aJ,h,bN,bR,bf,bm,e,aM){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let bd,bQ,bZ;(this.head=((this.placed&&(($1=_3n(bR.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_3k(this.head,bR.at,$f(1 - $f(Math.exp($f((-9)*e))))):bR.at));
let bK=bN.Box(this.head,_4l,bR.size);
let bO=bf;
let H=bN.Box(bR.at,_4k,$f(bR.size*1.1200000047683716));
(H.much=3);
if((($f(Math.abs(H.x)- H.w)<$f(bN.aspect*0.5))&&($f(Math.abs(H.y)- H.h)<0.5))){bO.push(H.$copy());
}let bP=($2=$at(_4h,_2s(bm,0,(_4h.length - 1|0))),_2r($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bK.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bN.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bN.aspect))||(this.size !==bm))){this.Choose(aJ,h,bN,bK,bO,bP,aM);
}($5=[bm,bN.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bP,this.share,h,bN.aspect),(bd=$6[0]),(bQ=$6[1]),(bZ=$6[2]));
(this.em=bZ);
let bS=this.Keep(new _s().$new(($7=this.x,$8=bK.x,$9=bK.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + bd)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bK.y,$12=bK.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bQ)+ $10.gap))):$f($11 + $f($10.gap*$12))))),bd,bQ,bK,bO,bN.aspect);
if(!this.placed){(this.pos=bS);
}(this.placed=true);
let ca=((_3g(bS,this.pos).magnitude<0.029999999329447746)?bS:_3c(this.pos,bS,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(ca,bd,bQ,bK,bO,bN.aspect));
return($13=new _w(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=bd),($13.h=bQ),($13.ahead=bK.ahead),($13.far=bK.far),($13.much=1),$13);
}
}
Rooms(bd,bQ,bK,bO,bJ,bu){let $1;{let aQ;const cb=(bt)=>{{this.xs.push(_2r(bt,(-bT),bT));
return;
}
};
const cc=(bt)=>{{this.ys.push(_2r(bt,(-bU),bU));
return;
}
};
const cd=(at)=>{{{let ar=(-1);
for(;(ar<2);(ar=(ar + 2|0))){cb($f(at.x + $f($f(ar)*$f($f(at.w + bd)+ 0.012000000104308128))));
cc($f(at.y + $f($f(ar)*$f($f(at.h + bQ)+ 0.012000000104308128))));
}
}
return;
}
};
let bT=$f($f($f(bJ*0.5)- 0.03999999910593033)- bd);
let bU=$f(0.46000000834465027 - bQ);
(this.xs.length=0);
(this.ys.length=0);
if(((bT<0)||(bU<0))){return;
}cd(bK);
cb(bK.x);
cc($f(bK.y - $f(0.6000000238418579*bK.h)));
cc(bK.y);
cc($f(bK.y + $f(0.5*bK.h)));
for(let at of bO){{cd(at);
}}
if(($1=bu,($1 !=null&&((aQ=$1),true)))){cb(aQ.x);
cc(aQ.y);
}
{let ay=(-2);
for(;(ay<3);(ay=(ay + 1|0))){cb($f($f($f(ay)*0.5)*bT));
cc($f($f($f(ay)*0.5)*bU));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(at,bP,ay,h,bJ){let $1,$2,$3;{let bZ=$f(($3=($1=$f(bP*ay),$2=$f($f($f(bJ - 0.07999999821186066)/ $f(at.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(at.wide*0.5)+ this.hem)*bZ),$f($f($f($f($f(at.lines)*1.2400000095367432)*0.5)+ this.hem)*bZ),bZ];
}
}
Weigh(aT,at,bd,bQ,ay,bK,bO,bJ){let $1,$2,$3;{this.Rooms(bd,bQ,bK,bO,bJ,null);
for(let bW of this.xs){{for(let bX of this.ys){{let n=($1=new _w(),($1.x=bW),($1.y=bX),($1.w=bd),($1.h=bQ),($1.ahead=bK.ahead),($1.far=bK.far),$1);
let bY=_47(n,bO);
let ar=(($f(bW - bd)>=$f(bK.x + bK.w))?1:(($f(bW + bd)<=$f(bK.x - bK.w))?(-1):0));
let bA=($f(bX + bQ)<=$f(bK.y - $f(bK.h*0.5)));
let bx=(bK.far<1.7000000476837158);
let bM=$f($f($f($f($f($f($f($f($f($f($f(bY*4000)+((bY>0)?60:0))+ $f(n.Apart(bK)*7))+ $f(($2=$f($f(2*bd)- $f(bJ*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((at==null)?0:$f($f($f(($3=(at.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(at.uneven*0.30000001192092896))))+ $f($f(1 - ay)*3))+((ar !==0)?$f(Math.abs($f(bX - bK.y))*0.800000011920929):(bA?0.1599999964237213:0.10000000149011612)))+(((bx&&(ar===0))&&!bA)?6:0))+(((bx&&(ar !==0))&&($f(bX - bQ)>bK.y))?2:0))-(((ar !==0)&&(((bK.x>0)?(-1):1)===ar))?0.05000000074505806:0))+ $f(Math.abs(bW)*0.05000000074505806));
aT.push([bM,n,at,ay,ar]);
}
}
}}
}
}
}
class _12{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _12();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(ce,at,cf){{return((this.s !==0)?$f(at + $f($f(this.s)*$f($f(cf + ce)+ this.gap))):$f(at + $f(this.gap*cf)));
}
}
}
class _13{
constructor(){this.ahead=new _t();this.aspect=0;this.eye=new _t();this.right=new _t();this.tall=0;this.up=new _t();}
$copy(){const o=new _13();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(n,ce,bm){let $1,$2,$3,$4,$5;{let bG=_3n(n,this.eye);
let N=_3j(bG,this.ahead);
let af=_3j(bG,this.right);
let bs=_3j(bG,this.up);
let ay=$f(bm / $f($f(2*this.tall)*($1=$f(N - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let at=($2=new _w(),($2.w=$f(ce.x*ay)),($2.h=$f(ce.y*ay)),($2.ahead=N),($2.far=$f(Math.sqrt($f($f($f(bG.x*bG.x)+ $f(bG.y*bG.y))+ $f(bG.z*bG.z))))),($2.much=1),$2);
if((N>0.11999999731779099)){($3=[$f(af / $f($f(N*2)*this.tall)),$f(bs / $f($f(N*2)*this.tall))],(at.x=$3[0]),(at.y=$3[1]));
}else{($4=[((af<0)?(-9):9),_2r($f(bs / $f($f(($5=Math.abs(af),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(at.x=$4[0]),(at.y=$4[1]));
}return at;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cg,ch,ci,ai,cj,bJ){let $1;{($1=[cg,ch,ci,ai,cj,bJ],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _14(m){{return $f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))));
}
}
function _15(ck,x){let $1,$2,$3,$4;{let A=($1=$f(0.06199999898672104*$f(ck -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $1)*_2t(($2=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let ar=$f(Math.sin($f(ck*0.01745329238474369)));
return $f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*A)*A)*($3=$f(((0>x)?0:x)/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$3))/ $f(1.0499999523162842 + $f(7.400000095367432*$3))))))))+ $f(($4=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4))))*$f($f($f(1.149999976158142*ar)*ar)+ 0.10000000149011612)));
}
}
function _16(ck){let $1,$2,$3,$4,$5,$6,$7,$8;{return $f(($1=$f(0.06199999898672104*$f(ck -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $1)*_2t(($2=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))))/($5=($3=$f(0.06199999898672104*$f(ck -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $3)*_2t(($4=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ck*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612)))));
}
}
function _17(ck){let $1,$2;{return($1=$f(0.06199999898672104*$f(ck -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $1)*_2t(($2=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
}
}
function _18(x){{let bQ=$f(((0>x)?0:x)/ 9.199999809265137);
return $f(1 - _2t($f($f(1 - $f(1.3200000524520874*bQ))/ $f(1.0499999523162842 + $f(7.400000095367432*bQ)))));
}
}
function _19(cl,ad,af){{let cm=_2t($f($f(af - cl)/ $f(ad - cl)));
return $f($f(cm*cm)*$f(3 - $f(2*cm)));
}
}
function _1a(ck){let $1;{return($1=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))));
}
}
function _1b(ck,cn,m){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18;{let A=($1=$f(0.06199999898672104*$f(ck -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $1)*_2t(($2=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let B=($5=($3=$f(0.06199999898672104*$f(ck -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $3)*_2t(($4=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ck*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f($f(($11=($9=$f(0.06199999898672104*$f(ck -(-3))),$f($9 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $9)*_2t(($10=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($10*$10)*$f(3 - $f(2*$10)))))))),$18=($14=($12=$f(0.06199999898672104*$f(ck -(-3))),$f($12 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $12)*_2t(($13=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($13*$13)*$f(3 - $f(2*$13)))))))),$15=$f(Math.sin($f(ck*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$14)*$14)*($16=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$16))/ $f(1.0499999523162842 + $f(7.400000095367432*$16))))))))+ $f(($17=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($17*$17)*$f(3 - $f(2*$17))))*$f($f($f(1.149999976158142*$15)*$15)+ 0.10000000149011612)))),$f(Math.sqrt($f($f($f(2*$f(cn + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*17)*$f(Math.sqrt($f($f($11*$11)+ $f($18*$18)))))))))*B)/ $f(Math.sqrt($f($f(A*A)+ $f(B*B)))));
}
}
function _1c(ck,cn,m){let $1,$2,$3,$4,$5,$6,$7,$8;{let A=($1=$f(0.06199999898672104*$f(ck -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $1)*_2t(($2=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let B=($5=($3=$f(0.06199999898672104*$f(ck -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*ck)*0.01745329238474369))))- $3)*_2t(($4=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(ck*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _2t($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_2t($f($f(ck - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f(Math.sqrt($f($f($f(2*$f(cn + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>m)?0:m))/ 9300))))*17)*$f(Math.sqrt($f($f(A*A)+ $f(B*B))))))));
}
}
function _1d(q){let $1,$2;{return((q>=0)?($1=_2t(q),$f(10 + $f($f(3.5 - 10)*_2t($1)))):($2=_2t((-q)),$f(10 + $f($f(26 - 10)*_2t($2)))));
}
}
function _1e(n,co,cp){{let cl=new _s().$new($f(n.x - co.x),$f(n.z - co.z));
let cq=$f(Math.atan2(cl.x,cl.y));
let bL=$f(cl.magnitude + 0.03999999910593033);
{let ay=0;
for(;(ay<2);(ay=(ay + 1|0))){for(let as_ of _49){{let bK=_3d(new _s().$new($f(Math.sin($f(cq + as_))),$f(Math.cos($f(cq + as_)))),((ay===0)?0.44999998807907104:0.30000001192092896));
if((((_3e(cl,bK).magnitude>bL)&&cp($f(n.x + $f(bK.x*0.5)),$f(n.z + $f(bK.y*0.5))))&&cp($f(n.x + bK.x),$f(n.z + bK.y)))){return bK;
}}
}
}}
return null;
}
}
function _1f(n,cr,cs,co){{let ad=new _s().$new($f(co.x - n.x),$f(co.z - n.z));
let ct=ad.magnitude;
if(((((ct>2.3499999046325684)||(Math.abs($f(co.y - n.y))>1.600000023841858))||(_3b(ad,cr)<=0))||(Math.abs($f($f(ad.x*cr.y)- $f(ad.y*cr.x)))>=0.8999999761581421))){return 1;
}return _2t($f($f($f(ct - 1.2000000476837158)- $f(cs*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1g(af,bs,ag,cu){{{let bQ=((((Math.imul((af>>>0),374761393)>>>0)+(Math.imul((bs>>>0),668265263)>>>0)>>>0)+(Math.imul((ag>>>0),2147483647)>>>0)>>>0)+(Math.imul((cu>>>0),2246822519)>>>0)>>>0);
(bQ=(Math.imul(((bQ ^(bQ>>>13))>>>0),1274126177)>>>0));
(bQ=((bQ ^(bQ>>>16))>>>0));
(bQ=(Math.imul(((bQ ^(bQ>>>15))>>>0),2246822519)>>>0));
(bQ=((bQ ^(bQ>>>13))>>>0));
return $f($f(((bQ&16777215)>>>0))/ 16777215);
}
}
}
function _1h(cv,aQ,cw,cx){let $2,$3,$4;{const cy=()=>{let $1;{return $f(aQ.syllable*$f(1 + $f(aQ.spread*$f($f(2*cx(($1=cz,(cz=($1 + 1|0)),$1)))- 1))));
}
};
let cA=[];
let cm=aQ.before;
let cz=0;
{let ay=0;
for(;(ay<$i(aQ.lead));(ay=(ay + 1|0))){let cB=cy();
cA.push(($2=new _9(),($2.at=cm),($2.seconds=cB),($2.pitch=cw),($2.loud=$f(aQ.loud*0.5)),$2));
(cm=$f(cm + cB));
}
}
if((aQ.lead>0)){(cm=$f(cm + aQ.leadGap));
}let cC=_1k(cv);
let cD=0;
{let cE=0;
for(;(cE<cC.length);(cE=(cE + 1|0))){let cF,cG;($3=$at(cC,cE),(cF=$3[0]),(cG=$3[1]));
let cH=0;
for(let bd of cF){{(cH=(cH + _1m(bd)|0));
}}
let n=0;
{let cI=0;
for(;(cI<cF.length);(cI=(cI + 1|0))){let cJ=_1m($at(cF,cI));
let cK=_1l($at(cF,cI));
let cL=((cJ===1)&&_1i($at(cF,cI)));
{let ay=0;
for(;(ay<cJ);(ay=(ay + 1|0)),(n=(n + 1|0))){let cB=cy();
let cM=((aQ.stress==="first")?(ay===0):((aQ.stress==="last")?(ay===(cJ - 1|0)):false));
let cN=((cH - 1|0)- n|0);
let cO=cw;
if((cG&&(cN<2))){(cO=$f(cO + $f($f(aQ.question*$f((2 - cN|0)))/ 2)));
}else{if((!cG&&(cN<3))){(cO=$f(cO + $f($f(aQ.fall*$f((3 - cN|0)))/ 3)));
}}let cP=$f($f(aQ.loud*((cM||(aQ.stress==="even"))?1:0.75))*((Math.imul(n,2)>=cH)?aQ.second:1));
cA.push(($4=new _9(),($4.at=cm),($4.seconds=cB),($4.pitch=cO),($4.loud=cP),($4.stressed=cM),($4.small=cL),($4.ends=(cN===0)),($4.word=cD),($4.sentence=cE),($4.onset=$at(cK,ay)[0]),($4.vowel=$at(cK,ay)[1]),$4));
(cm=$f(cm + cB));
}
}
(cD=(cD + 1|0));
if((cI<(cF.length - 1|0))){(cm=$f(cm + aQ.wordGap));
if(_21($at(cF,cI))){(cm=$f(cm + aQ.afterNumber));
}}
}
}
if((cE<(cC.length - 1|0))){(cm=$f(cm + aQ.sentenceGap));
}}
}
return cA;
}
}
function _1i(cQ){{return Murmur_smallWords.has($trim($lower(cQ),[46,44,63,33,59,58,39]));
}
}
function _1j(cA){let $1;{return((cA.length===0)?0:($1=$at(cA,(cA.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1k(cR){{let aT=[];
let cv=[];
for(let cS of cR.split($char(32))){{if((cS.length===0)){continue;
}if((_1m(cS)>0)){cv.push(cS);
}let cT=$code(cS,(cS.length - 1|0));
if((((cT===46)||(cT===63))||(cT===33))){if((cv.length>0)){aT.push([cv,(cT===63)]);
}(cv=[]);
}
}
}
if((cv.length>0)){aT.push([cv,false]);
}return aT;
}
}
function _1l(cQ){{let aT=[];
for(let cU of $lower(cQ).split($char(45))){{let bS=_1m(cU);
let cl=aT.length;
let cV=32;
let cW=32;
for(let aq of $chars(cU)){{if(!$letter(aq)){continue;
}if(("aeiouy".indexOf($char(aq))<0)){(cV=aq);
}else{if(("aeiouy".indexOf($char(cW))<0)){if(((aT.length - cl|0)<bS)){aT.push([cV,aq]);
}(cV=32);
}
}(cW=aq);
}
}
{while((((aT.length - cl|0)<bS))){aT.push([cV,101]);
}}
}
}
return aT;
}
}
function _1m(cQ){{let cz=0;
for(let cU of $lower(cQ).split($char(45))){{let cX=0;
let cY=0;
let cZ=false;
for(let aq of $chars(cU)){{if(!$letter(aq)){continue;
}(cY=(cY + 1|0));
let bt=("aeiouy".indexOf($char(aq))>=0);
if((bt&&!cZ)){(cX=(cX + 1|0));
}(cZ=bt);
}
}
if((cY===0)){continue;
}let da=$text($chars(cU).filter((v)=>$letter(v)));
if((((cX>1)&&da.endsWith("e"))&&!da.endsWith("le"))){(cX=(cX - 1|0));
}(cz=(cz + Math.max(1,cX)|0));
}
}
return cz;
}
}
function _1n(S,T,U,V,Y,ab){{if((((S<=0)||(T<S))||(V>0))){return 1;
}return((U>=S)?(Number.isNaN(Y)?30:_2r(Y,4,60)):ab);
}
}
function _1o(cG){{return(Number.isNaN(cG)?30:_2r(cG,4,60));
}
}
function _1p(af){{(af=_2t(af));
return $f($f(af*af)*$f(3 - $f(2*af)));
}
}
function _1q(aF){{return $dl(Math.floor((aF*60)));
}
}
function _1r(aO,aH){{for(let aQ of aO){{if((aQ.id===aH)){return aQ.asks;
}}}
return false;
}
}
function _1s(aO,aH){{for(let aQ of aO){{if((aQ.id===aH)){return true;
}}}
return false;
}
}
function _1t(db){{return $f(4 + $f($f(8 - 4)*_2t($f($f(db - 15)/ 15))));
}
}
function _1u(dc){{return((dc&8)!==0);
}
}
function _1v(dd,aP,de,df){{return(((dd|(aP?8:0))|(de?16:0))|(df?32:0));
}
}
function _1w(dc){{return((dc&32)!==0);
}
}
function _1x(dc){{return((dc&16)!==0);
}
}
function _1y(n,aD,dg,dh,di,bk){let $1,$2;{let cl=new _s().$new($f(n.x - dg.x),$f(n.z - dg.z));
let bK=new _s().$new(aD.x,aD.z);
let b=cl.magnitude;
let f=bK.sqrMagnitude;
if((((dh<=0)||(f<1.000000013351432E-10))||(_3b(cl,bK)>=0))){return aD;
}let ak=_2t($f((-_3b(cl,bK))/ f));
let bL=_3e(cl,_3d(bK,ak)).magnitude;
let dj=($1=$f(b + di),((dh<$1)?dh:$1));
if((bL>=$f(dj - 9.999999747378752E-06))){return aD;
}(bk.met=true);
let cq=((b>9.999999747378752E-05)?_3h(cl,b):_3f(bK.normalized));
let g=new _s().$new(cq.y,(-cq.x));
let cs=bK.magnitude;
let dk=_3b(bK,g);
if(((bk.side===0)||(!bk.turned&&(Math.abs(dk)>$f(0.30000001192092896*cs))))){(bk.side=((dk<0)?(-1):1));
}if(($f(dk*$f(bk.side))<$f(0.800000011920929*cs))){(dk=$f($f(0.800000011920929*cs)*$f(bk.side)));
}let ad=_3e(cl,_3d(g,dk));
if((ad.magnitude<dj)){(ad=_3d(ad.normalized,dj));
}let dl=_3g(ad,cl);
let be=($2=((b<dh)?di:0),((cs>$2)?cs:$2));
if((dl.magnitude>be)){(dl=_3d(dl.normalized,be));
}return new _t().$new_Single_Single_Single(dl.x,aD.y,dl.y);
}
}
function _1z(dm){{return $f(0.46000000834465027*_2t($f(2 - dm)));
}
}
function _20(ai,dm){let $1,$2,$3,$4;{let av=$f(Math.sqrt(($1=$f(0.5625 - $f(ai*ai)),((0>$1)?0:$1))));
let dn=$f(0.5600000023841858*($2=$f(av / 0.75),((1<$2)?1:$2)));
return((dm<=1)?($3=$f($f(av + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(dn - $3)*_2t(dm)))):$f(dn*($4=$f(2 - dm),((0>$4)?0:$4))));
}
}
function _21(cQ){{let bd=$lower($trim(cQ,[46,44,63,33,59,58]));
for(let cU of bd.split($char(45))){{if(((cU.length>0)&&((((_4c.indexOf(cU)>0)||(_4d.indexOf(cU)>1))||(cU==="hundred"))||(cU==="thousand")))){return true;
}}}
return false;
}
}
function _22(do_,n){{if((n<=$at($at(do_,0),0))){return $at($at(do_,0),1);
}{let aI=1;
for(;(aI<do_.length);(aI=(aI + 1|0))){let as_=$at(do_,(aI - 1|0));
let at=$at(do_,aI);
if((n<$at(at,0))){return($at(as_,1)+((($at(at,1)- $at(as_,1))*(n - $at(as_,0)))/($at(at,0)- $at(as_,0))));
}}
}
return $at($at(do_,(do_.length - 1|0)),1);
}
}
function _23(ar,aw){let $1;{let as_;let dp=(ar.over?aw.over:1);
if((ar.air==null)){return dp;
}let u=(($1=aw.air,($1 !=null&&((as_=$1),true)))?as_:0.5);
return(dp*Math.max(0,Math.min(1,((u - $at(ar.air,0))/($at(ar.air,1)- $at(ar.air,0))))));
}
}
function _24(dq,dr){let $1,$2,$3;{let bV=(-1);
let bz=0;
{let aI=0;
for(;(aI<dq.canopies.length);(aI=(aI + 1|0))){let aq=$at(dq.canopies,aI);
if(($at(aq,1)<($at(dr,1)+ 1))){continue;
}let dp=Math.max(0,Math.min(1,((1.25 -(($1=($at(aq,0)- $at(dr,0)),$2=($at(aq,2)- $at(dr,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(aq,3)))/ 0.65)));
if((dp>bz)){($3=[aI,dp],(bV=$3[0]),(bz=$3[1]));
}}
}
return [bV,bz];
}
}
function _25(bt){{return Math.max(0,Math.min(1,bt));
}
}
function _26(bk,as_,at,ds,dt){let $1;{let ae=bk.Inside(as_);
let z=bk.Inside(at);
($1=[0,1],(ds.v=$1[0]),(dt.v=$1[1]));
{let aI=0;
for(;(aI<3);(aI=(aI + 1|0))){let du=((aI===1)?(-0.3):(-$at(bk.size,aI)));
let dv=$at(bk.size,aI);
let bG=($at(z,aI)- $at(ae,aI));
if((Math.abs(bG)<1E-06)){if((($at(ae,aI)<du)||($at(ae,aI)>dv))){return false;
}continue;
}
let ar=((du - $at(ae,aI))/ bG);
let cm=((dv - $at(ae,aI))/ bG);
(ds.v=Math.max(ds.v,Math.min(ar,cm)));
(dt.v=Math.min(dt.v,Math.max(ar,cm)));
}
}
return(ds.v<dt.v);
}
}
function _27(dw){{return(16000*Math.pow(0.02812499925494194,dw));
}
}
function _28(bk,ae){{let bV=9;
for(let bG of bk.doors){{(bV=Math.min(bV,_2b(bG,ae)));
}}
return bV;
}
}
function _29(dq,dr,n){let $1,$2,$3;{let dx=0;
for(let bk of dq.rooms){{let ds,dt;if(!($3=_26(bk,dr,n,($1={v:null}),($2={v:null})),(ds=$1.v),(dt=$2.v),$3)){continue;
}for(let cm of [ds,dt]){{if(((cm<=0)||(cm>=1))){continue;
}let dy=_28(bk,[($at(dr,0)+(($at(n,0)- $at(dr,0))*cm)),($at(dr,1)+(($at(n,1)- $at(dr,1))*cm)),($at(dr,2)+(($at(n,2)- $at(dr,2))*cm))]);
if(bk.Holds(dr)){(dy=Math.min(dy,_28(bk,dr)));
}(dx=(dx +(0.35 +(0.65*Math.max(0,Math.min(1,((dy - 0.8)/ 2.6)))))));
}
}
if(((dx*0.75)>=1)){return 1;
}}
}
return(dx*0.75);
}
}
function _2a(bx,ct,bG,ck){{if((bG>=ct)){return 0;
}let dz=Math.max(0,Math.min(1,((bG -(ct*0.6))/(ct*0.4))));
return(((bG<=bx)?1:Math.pow((bx / bG),ck))*(1 -((dz*dz)*(3 -(2*dz)))));
}
}
function _2b(as_,at){{return Math.sqrt((((($at(as_,0)- $at(at,0))*($at(as_,0)- $at(at,0)))+(($at(as_,1)- $at(at,1))*($at(as_,1)- $at(at,1))))+(($at(as_,2)- $at(at,2))*($at(as_,2)- $at(at,2)))));
}
}
function _2c(af,ag){{return Math.sqrt(((af*af)+(ag*ag)));
}
}
function _2d(dw){{return Math.pow(10,(((-12)*dw)/ 20));
}
}
function _2e(dA,dq,dr,aw){let $10,$11,$12,$13,$14;{let dB,bz;const dC=(aI,dE,dF,dp)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let ar=$at(dA.sounds,aI);
let dh=(ar.place==="round");
let dD=(dh||(ar.place==="canopy"));
let n=(dh?_2j(dA,ar,BigInt((Math.imul(aI,97)+ dE|0)),dF,dr,aw):_2i(dA,ar,dE,(dF??new _p()),dr,dB,dq));
if((n==null)){return;
}let cP=(((((ar.level*dp)*((($1=dF)==null?null:$1.loud)??1))*(dD?(dh?1:bz):_2a(ar.near,ar.far,_2b(n,dr),ar.steep)))*(ar.wind?($2=aw.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_23(ar,aw));
if((cP<0.004)){return;
}let dw=(dD?(dG?0.75:0):_29(dq,dr,n));
let dH=(((!dG&&(dB>=0))&&!dD)&&(($3=($at(n,0)- $at($at(dq.canopies,dB),0)),$4=($at(n,2)- $at($at(dq.canopies,dB),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(dq.canopies,dB),3)));
(cP=(cP*(Math.pow(10,(((-12)*dw)/ 20))*(dH?(1 +(0.25*bz)):1))));
if((cP<0.004)){return;
}let dI=(dD?0:(dG?0.12:(0.06 +((dH?0.3:0.1)*bz))));
aT.push(($5=new _q(),($5.sound=aI),($5.spot=dE),($5.k=((($6=dF)==null?null:$6.k)??0n)),($5.stroke=(dF !=null)),($5.clip=ar.clip),($5.at=n),($5.loud=cP),($5.dull=dw),($5.wet=dI),($5.start=((($7=dF)==null?null:$7.start)??0)),($5.pitch=((($8=dF)==null?null:$8.pitch)??1)),($5.take=((($9=dF)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_24(dq,dr),(dB=$10[0]),(bz=$10[1]));
let dG=$list(dq.rooms).some((v)=>((bk)=>{{return bk.Holds(dr);
}
})(v));
let aT=[];
{let aI=0;
for(;(aI<dA.sounds.length);(aI=(aI + 1|0))){let ar=$at(dA.sounds,aI);
if((ar.walks !=null)){continue;
}let dJ=dA.clips.get(ar.clip);
if(!Number.isNaN(ar.when)){let dK;let R=(($11=aw.evening,($11 !=null&&((dK=$11),true)))?(dK - ar.when):(-Infinity));
if(((R>(-0.25))&&(R<$at($at(dJ.takes,0),1)))){dC(aI,0,($12=new _p(),($12.k=BigInt(aw.jumps)),($12.start=(aw.clock - R)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let dL=((ar.high !=null)?_22(ar.high,$at(dr,1)):1);
if((dL<=0)){continue;
}{let dE=0;
for(;(dE<((($13=ar.at)==null?null:$13.length)??((($14=ar.paths)==null?null:$14.length)??1)));(dE=(dE + 1|0))){if((dJ.takes==null)){dC(aI,dE,null,((_2k(ar.hours,aw.hour)*((ar.wet !=null)?($at(ar.wet,0)+(($at(ar.wet,1)- $at(ar.wet,0))*aw.wet)):1))*dL));
continue;
}
let dM=($most($list(dJ.takes),((cm)=>{{return $at(cm,1);
}
}))*1.3);
for(let ay of _2l(dA,aI,dE,(aw.clock - dM),(aw.clock + 0.25),aw,dL)){{if(((ay.start +($at($at(dJ.takes,ay.take),1)/ ay.pitch))>aw.clock)){dC(aI,dE,ay,1);
}}}
}
}
}
}
return $list($list($then($order(aT,((bt)=>{{return bt.loud;
}
}),-1),((bt)=>{{return bt.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _2f(au,as_,at,cu){{{let bQ=(((((((Math.imul((au>>>0),374761393)>>>0)^(Math.imul((as_>>>0),668265263)>>>0))>>>0)^(Math.imul((at>>>0),1274126177)>>>0))>>>0)^(Math.imul((cu>>>0),1103515245)>>>0))>>>0);
(bQ=(Math.imul(((bQ ^(bQ>>>15))>>>0),2246822519)>>>0));
(bQ=(Math.imul(((bQ ^(bQ>>>13))>>>0),3266489917)>>>0));
return(((bQ ^(bQ>>>16))>>>0)/ 4294967296);
}
}
}
function _2g(aJ,ae){let $1;{let bV=$at(aJ,0);
let bL=Infinity;
{let aI=1;
for(;(aI<aJ.length);(aI=(aI + 1|0))){let as_=$at(aJ,(aI - 1|0));
let at=$at(aJ,aI);
let af=($at(at,0)- $at(as_,0));
let bs=($at(at,1)- $at(as_,1));
let ag=($at(at,2)- $at(as_,2));
let dN=((af*af)+(ag*ag));
let cm=Math.max(0,Math.min(1,(((($at(ae,0)- $at(as_,0))*af)+(($at(ae,2)- $at(as_,2))*ag))/((dN===0)?1:dN))));
let z=[($at(as_,0)+(af*cm)),($at(as_,1)+(bs*cm)),($at(as_,2)+(ag*cm))];
let dO=_2b(z,ae);
if((dO<bL)){($1=[z,dO],(bV=$1[0]),(bL=$1[1]));
}}
}
return bV;
}
}
function _2h(aJ,ae){{return _2b(_2g(aJ,ae),ae);
}
}
function _2i(dA,ar,dE,dP,dr,dB,dq){{if((ar.at !=null)){return $at(ar.at,dE);
}if((ar.line !=null)){return _2g(ar.line,dr);
}if((ar.paths !=null)){let as_=$at($at(ar.paths,dE),0);
let at=$at($at(ar.paths,dE),1);
return [($at(as_,0)+(($at(at,0)- $at(as_,0))*dP.along)),($at(as_,1)+(($at(at,1)- $at(as_,1))*dP.along)),($at(as_,2)+(($at(at,2)- $at(as_,2))*dP.along))];
}
if((dB<0)){return null;
}let aq=$at(dq.canopies,dB);
if((ar.place !=="rim")){return [($at(aq,0)+(($at(dr,0)- $at(aq,0))*0.6)),$at(aq,1),($at(aq,2)+(($at(dr,2)- $at(aq,2))*0.6))];
}let cr=(Math.atan2(($at(dr,2)- $at(aq,2)),($at(dr,0)- $at(aq,0)))+(2.4*(_2m(dA.seed,BigInt(dB),dP.k,9)- 0.5)));
return [($at(aq,0)+(Math.cos(cr)*$at(aq,3))),($at(dr,1)- 1.4),($at(aq,2)+(Math.sin(cr)*$at(aq,3)))];
}
}
function _2j(dA,ar,H,dF,dr,aw){let $1;{let ay;if(((ar.scattered>0)&&($1=dF,($1 !=null&&((ay=$1),true))))){let cr=(6.283185307179586*_2m(dA.seed,H,ay.k,9));
let dO=(ar.scattered*(1 +(1.5*_2m(dA.seed,H,ay.k,11))));
return [($at(dr,0)+(Math.sin(cr)*dO)),($at(dr,1)+(dO*((0.9*_2m(dA.seed,H,ay.k,12))- 0.35))),($at(dr,2)+(Math.cos(cr)*dO))];
}
return(((ar.air==null)||(aw.from==null))?dr:[($at(dr,0)+($at(aw.from,0)*2)),($at(dr,1)+($at(aw.from,1)*2)),($at(dr,2)+($at(aw.from,2)*2))]);
}
}
function _2k(dQ,dR){{if((dQ==null)){return 1;
}let bQ=(((dR % 24)+ 24)% 24);
{let aI=0;
for(;(aI<dQ.length);(aI=(aI + 1|0))){let as_=$at(dQ,aI);
let at=$at(dQ,$rem((aI + 1|0),dQ.length));
let dM=((($at(at,0)- $at(as_,0))+ 24)% 24);
let dK=(((bQ - $at(as_,0))+ 24)% 24);
if((dM===0)){(dM=24);
}if((dK<=dM)){return($at(as_,1)+((($at(at,1)- $at(as_,1))*dK)/ dM));
}}
}
return 0;
}
}
function _2l(dA,aI,dE,cl,ad,aw,dL){let $1,$2;{let ar=$at(dA.sounds,aI);
let dS=[];
let H=BigInt((Math.imul(aI,97)+ dE|0));
let dT=(($1=ar.paths)==null?null:$at($1,dE));
let N=((dT !=null)?(_2b($at(dT,0),$at(dT,1))/ ar.pace):((ar.bout !=null)?$at(ar.bout,0):0));
let dh=((N>0)?(N +((ar.rests>=0)?ar.rests:$at(ar.bout,1))):0);
let dp=(((_2k(ar.hours,aw.hour)*((ar.wet !=null)?($at(ar.wet,0)+(($at(ar.wet,1)- $at(ar.wet,0))*aw.wet)):1))*(ar.stirred?aw.stirred:1))*dL);
let ce=(dA.clips.get(ar.clip).takes.length>>1);
let dU=((ar.pitch !=null)?$at(ar.pitch,0):0.95);
let h=((ar.pitch !=null)?$at(ar.pitch,1):1.06);
{let ay=$l($dl(Math.floor((cl / ar.every)))- 1n);
for(;((Number(ay)*ar.every)<=ad);(ay=$l(ay + 1n))){let dV=((Number(ay)+(ar.loose*_2m(dA.seed,H,ay,1)))*ar.every);
if(((dV<cl)||(dV>ad))){continue;
}let f=0;
let dW=_2m(dA.seed,H,ay,2);
if((dh>0)){let dX=(dV +(dh*_2m(dA.seed,H,0n,3)));
let dY=$dl(Math.floor((dX / dh)));
(f=((dX -(Number(dY)*dh))/ N));
if((f>1)){continue;
}if((_2m(dA.seed,H,dY,4)<0.5)){(f=(1 - f));
}(dW=_2m(dA.seed,H,dY,5));
}
if((dW>=dp)){continue;
}dS.push(($2=new _p(),($2.spot=dE),($2.k=ay),($2.start=dV),($2.along=f),($2.take=((ce>0)?(Math.imul(Number(BigInt.asIntN(32,(ay&1n))),ce)+ $i(Math.floor((_2m(dA.seed,H,ay,6)*ce)))|0):0)),($2.pitch=(dU +((h - dU)*_2m(dA.seed,H,ay,7)))),($2.loud=(0.72 +(0.28*_2m(dA.seed,H,ay,8)))),$2));
}
}
return dS;
}
}
function _2m(au,as_,at,cu){{return _2f(au,Number(BigInt.asIntN(32,as_)),Number(BigInt.asIntN(32,at)),cu);
}
}
function _2n(aF){{return((0.62 +(0.24*Math.sin(((aF*0.19)+(1.7*Math.sin((aF*0.037)))))))+(0.14*Math.sin(((aF*0.43)+ 2))));
}
}
function _2o(bl){{return Math.abs(bl);
}
}
function _2p(bs,af){{return $f(Math.atan2(bs,af));
}
}
function _2q(bl){{return $f(Math.ceil(bl));
}
}
function _2r(dZ,ea,eb){{if((dZ<ea)){(dZ=ea);
}else{if((dZ>eb)){(dZ=eb);
}}return dZ;
}
}
function _2s(dZ,ea,eb){{if((dZ<ea)){(dZ=ea);
}else{if((dZ>eb)){(dZ=eb);
}}return dZ;
}
}
function _2t(dZ){{if((dZ<0)){return 0;
}if((dZ>1)){return 1;
}return dZ;
}
}
function _2u(bl){{return $f(Math.cos(bl));
}
}
function _2v(ec,ed){let $1;{let ee=($1=$f(ed - ec),_2r($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((ee>180)){(ee=$f(ee - 360));
}return ee;
}
}
function _2w(ef){{return $f(Math.exp(ef));
}
}
function _2x(bl){{return $f(Math.floor(bl));
}
}
function _2y(bl){{return $i(Math.floor(bl));
}
}
function _2z(dZ){{return((dZ<=0.040449999272823334)?$f(dZ / 12.920000076293945):$f(Math.pow($f($f(dZ + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _30(as_,at,cm){{return $f(as_ + $f($f(at - as_)*_2t(cm)));
}
}
function _31(as_,at){{return((as_>at)?as_:at);
}
}
function _32(as_,at){{return((as_>at)?as_:at);
}
}
function _33(as_,at){{return((as_<at)?as_:at);
}
}
function _34(ec,ed,eg){{return((Math.abs($f(ed - ec))<=eg)?ed:$f(ec + $f((($f(ed - ec)>=0)?1:(-1))*eg)));
}
}
function _35(bl,ae){{return $f(Math.pow(bl,ae));
}
}
function _36(cm,eh){{return _2r($f(cm - $f($f(Math.floor($f(cm / eh)))*eh)),0,eh);
}
}
function _37(bl){{return $i($round(bl));
}
}
function _38(bl){{return((bl>=0)?1:(-1));
}
}
function _39(bl){{return $f(Math.sin(bl));
}
}
function _3a(bl){{return $f(Math.sqrt(bl));
}
}
function _3b(ei,ej){{return $f($f(ei.x*ej.x)+ $f(ei.y*ej.y));
}
}
function _3c(as_,at,cm){{(cm=_2t(cm));
return new _s().$new($f(as_.x + $f($f(at.x - as_.x)*cm)),$f(as_.y + $f($f(at.y - as_.y)*cm)));
}
}
function _3d(as_,bG){{return new _s().$new($f(as_.x*bG),$f(as_.y*bG));
}
}
function _3e(as_,at){{return new _s().$new($f(as_.x + at.x),$f(as_.y + at.y));
}
}
function _3f(as_){{return new _s().$new((-as_.x),(-as_.y));
}
}
function _3g(as_,at){{return new _s().$new($f(as_.x - at.x),$f(as_.y - at.y));
}
}
function _3h(as_,bG){{return new _s().$new($f(as_.x / bG),$f(as_.y / bG));
}
}
function _3i(){{return new _s().$new(0,0);
}
}
function _3j(ei,ej){{return $f($f($f(ei.x*ej.x)+ $f(ei.y*ej.y))+ $f(ei.z*ej.z));
}
}
function _3k(as_,at,cm){{(cm=_2t(cm));
return new _t().$new_Single_Single_Single($f(as_.x + $f($f(at.x - as_.x)*cm)),$f(as_.y + $f($f(at.y - as_.y)*cm)),$f(as_.z + $f($f(at.z - as_.z)*cm)));
}
}
function _3l(as_,bG){{return new _t().$new_Single_Single_Single($f(as_.x*bG),$f(as_.y*bG),$f(as_.z*bG));
}
}
function _3m(as_,at){{return new _t().$new_Single_Single_Single($f(as_.x + at.x),$f(as_.y + at.y),$f(as_.z + at.z));
}
}
function _3n(as_,at){{return new _t().$new_Single_Single_Single($f(as_.x - at.x),$f(as_.y - at.y),$f(as_.z - at.z));
}
}
function _3o(as_,bG){{return new _t().$new_Single_Single_Single($f(as_.x / bG),$f(as_.y / bG),$f(as_.z / bG));
}
}
function _3p(f,ek){{let du=0;
let dv=(f.length - 1|0);
{while((((dv - du|0)>1))){let el=((du + dv|0)/ 2|0);
if(($at(f,el)<=ek)){(du=el);
}else{(dv=el);
}}
}
let cB=$f($at(f,dv)- $at(f,du));
return [du,((cB>9.999999747378752E-06)?$f($f(ek - $at(f,du))/ cB):0)];
}
}
function _3q(dr,cl,em){let $1,$2,$3,$4,$5,$6;{let dU=0;
let h=0;
let dN=0;
for(let en of _4e){{let eo=Math.cos(en);
(dU=(dU +(eo*($1=_3r(dr,_3v(cl,en,0.05999999865889549),45,em),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(eo*($3=_3r(dr,_3v(cl,en,0.5),45,em),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(dN=(dN + eo));
}
}
let dD=(((dU*0.6200000047683716)+(h*0.3799999952316284))/ dN);
let cq=_3r(dr,_3v(cl,3.141592653589793,0.05999999865889549),9,em);
let ep=((Math.sqrt((_3u(dr,cl,1.5707963267948966,em)*_3u(dr,cl,(-1.5707963267948966),em)))*dD)*($5=Math.max(0,Math.min(1,cq)),(($5*$5)*(3 -(2*$5)))));
let cW=_3s(dr,_3v(cl,0,0),em);
let x=cW;
{let ay=1;
for(;(ay<4);(ay=(ay + 1|0))){(x=(x + _3s(dr,_3v(cl,((ay*0.5)*3.141592653589793),0),em)));
}}
return($6=new _u(),($6.open=dD),($6.squeezed=ep),($6.over=(x / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*dD))*(1 +(0.75*ep)))*(1 +((0.3499999940395355*cW)*dD)))*(1 -((0.5*(1 - cq))*dD)))),$6);
}
}
function _3r(dr,cr,be,em){{return(Math.min(be,em(dr,cr,be))/ be);
}
}
function _3s(dr,cr,em){let $1,$2;{if((em(dr,cr,3)<3)){return 0;
}let bj=[($at(dr,0)+($at(cr,0)*3)),($at(dr,1)+($at(cr,1)*3)),($at(dr,2)+($at(cr,2)*3))];
return($1=_3r(bj,[0,(-1),0],40,em),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _3t(bt){{let aq=Math.max(0,Math.min(1,bt));
return((aq*aq)*(3 -(2*aq)));
}
}
function _3u(dr,cl,en,em){let $1;{let eq=0;
for(let dO of _4f){{(eq=(eq +(1 - _3r(dr,_3v(cl,(en + dO),0),24,em))));
}}
return($1=Math.max(0,Math.min(1,((eq / _4f.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _3v(cl,en,ai){{let ar=Math.sin(en);
let aq=Math.cos(en);
let av=Math.cos(ai);
return [((($at(cl,0)*aq)+($at(cl,2)*ar))*av),Math.sin(ai),((($at(cl,2)*aq)-($at(cl,0)*ar))*av)];
}
}
function _3w(x){let $1;{return($1=$f(_2r(x,2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
}
}
function _3x(as_,at){{return $f($f(((as_>at)?as_:at)+ 0.05000000074505806)/ $f(((as_<at)?as_:at)+ 0.05000000074505806));
}
}
function _3y(aJ,er){let $1,$2,$3,$4,$5;{let es=new _x();
let aT=aJ.words;
let et=aJ.wide;
let eu=aJ.space;
let ev=(-eu);
for(let ew of et){{(ev=$f(ev + $f(ew + eu)));
}}
let af=0;
let ex=(-1);
let cQ=0;
let ey=0;
let ez=0;
let eA=0;
{let aI=0;
for(;(aI<aT.length);(aI=(aI + 1|0))){let eB=((aI>0)&&_41($at(aT,(aI - 1|0))));
if(eB){(ey=(ey + 1|0));
}if((((ex<0)||($f($f(af + eu)+ $at(et,aI))>er))||((eB&&(af>$f(er*0.44999998807907104)))&&(ev>$f(er*0.30000001192092896))))){if(((ex>=0)&&eB)){(ez=(ez + 1|0));
}(ex=(ex + 1|0));
es.rows.push(0);
(af=(-eu));
(eA=0);
}
(af=$f(af + eu));
let eC=((_1m($at(aT,aI))>0)?cQ:($1=(cQ - 1|0),((0>$1)?0:$1)));
es.parts.push(($2=new _10(),($2.row=ex),($2.word=eC),($2.from=af),($2.to=$f(af + $at(et,aI))),$2));
if((aJ.advance==null)){(af=$f(af + $at(et,aI)));
}else{for(let aq of $chars($at(aT,aI))){{es.letters.push(($3=new _y(),($3.c=aq),($3.x=af),($3.row=ex),($3.word=eC),($3.part=aI),$3));
(af=$f(af + aJ.advance(aq)));
}
}
}$put(es.rows,ex,af);
(ev=$f(ev - $f($at(et,aI)+ eu)));
(eA=(eA + 1|0));
if((_1m($at(aT,aI))>0)){(cQ=(cQ + 1|0));
}}
}
(es.lines=es.rows.length);
for(let bk of es.rows){{(es.wide=($4=es.wide,(($4>bk)?$4:bk)));
}}
if((es.lines>1)){(es.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(es.rows,1,$at)/ es.wide)),((0>$5)?0:$5))+((eA<2)?0.30000001192092896:0))+(((ey>0)&&(ez===0))?0.25:0)));
}return es;
}
}
function _3z(ek,cj,bm){let $1;{let ay=$at(_4h,_2s(bm,0,(_4h.length - 1|0)));
return _2r($f($f(0.05999999865889549*ay)/ $f($f(2*((ek>0.10000000149011612)?ek:0.10000000149011612))*cj)),($1=$f(0.026000000536441803*ay),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _40(eD,eE){let $1;{return($1=$f($f($f(eD + 0.05000000074505806)/ $at(_4i,_2s(eE,0,(_4i.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _41(cQ){let $1;{return($1=$back(cQ,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _42(cv,az){{return $f($f(az + $f($f(cv.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _43(aq){{return $f($f($f(0.2125999927520752*aq.linear.r)+ $f(0.7152000069618225*aq.linear.g))+ $f(0.0722000002861023*aq.linear.b));
}
}
function _44(cF,eF){let $1;{let ew=($1=new _z(),($1.words=cF.split($char(32)).filter((v)=>v)),($1.space=$f(eF(32)*1.100000023841858)),($1.advance=eF),$1);
(ew.wide=$made(ew.words.length,()=>0));
{let aI=0;
for(;(aI<ew.words.length);(aI=(aI + 1|0))){for(let aq of $chars($at(ew.words,aI))){{$put(ew.wide,aI,$f($at(ew.wide,aI)+ eF(aq)));
}}
}}
return ew;
}
}
function _45(aJ,be){let $1,$2,$3;{const dC=(er)=>{{let at=_3y(aJ,er);
if(((at.wide<=$f(((be>eG)?be:eG)+ 9.999999747378752E-05))&&!aT.some((v)=>((bI)=>{{return((bI.lines===at.lines)&&(Math.abs($f(bI.wide - at.wide))<0.0010000000474974513));
}
})(v)))){aT.push(at);
}return;
}
};
let aT=[];
let eG=0;
let dN=_3y(aJ,1000000).wide;
for(let ew of aJ.wide){{(eG=((eG>ew)?eG:ew));
}}
for(let ac of _4j){{let eH=($1=((ac<be)?ac:be),((eG>$1)?eG:$1));
dC($f(eH + 0.0010000000474974513));
dC($f(($3=($2=$f($f(dN / $f(Math.ceil($f(dN / eH))))*1.1200000047683716),((eH<$2)?eH:$2)),((eG>$3)?eG:$3))+ 0.0010000000474974513));
}
}
return aT;
}
}
function _46(cv,be,eF){{return _45(_44(cv,eF),be);
}
}
function _47(as_,bO){{let ar=0;
for(let at of bO){{if(((Math.abs($f(as_.x - at.x))<$f($f(as_.w + at.w)- 9.999999974752427E-07))&&(Math.abs($f(as_.y - at.y))<$f($f(as_.h + at.h)- 9.999999974752427E-07)))){(ar=$f(ar + $f($f(as_.Over(at)*at.much)+ 9.999999974752427E-07)));
}}}
return ar;
}
}
function _48(as_,bd,at,cf){let $1,$2,$3,$4,$5;{return(($f(as_ - bd)>=$f($f(at + cf)- 9.999999747378752E-06))?($1=new _12(),($1.s=1),($1.gap=($2=$f($f($f(as_ - bd)- at)- cf),((0>$2)?0:$2))),$1):(($f(as_ + bd)<=$f($f(at - cf)+ 9.999999747378752E-06))?($3=new _12(),($3.s=(-1)),($3.gap=($4=$f($f($f(at - cf)- as_)- bd),((0>$4)?0:$4))),$3):($5=new _12(),($5.gap=$f($f(as_ - at)/ cf)),$5)));
}
}
let _49=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _4a=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _4b=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _4c=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _4d=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _4e=[(-0.7),(-0.35),0,0.35,0.7];
let _4f=[(-0.3),0,0.3];
let _4g=[25,60,110,170];
let _4h=[1,1.2000000476837158,1.4500000476837158,1.75];
let _4i=[10.5,13,17];
let _4j=[5,6.5,8,9.5,11,13,15,17.5,20];
let _4k=new _s().$new(0.10000000149011612,0.12999999523162842);
let _4l=new _s().$new(0.12999999523162842,0.17000000178813934);
let _4m=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1m,Beats:_1h,Seconds:_1j};
export const TownHearing$={Most:12,Salted:97,Luck:_2f,ShareAt:_2k,Along:_22,Fall:_2a,Cutoff:_27,CapOver:_24,OffLine:_2h,WindAt:_2n,Strokes:_2l,Heard:_2e};
export const WindByShape$={Lee:45,At:_3q};
export const TownShape_Room$={make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const SittingAsks$={fresh:()=>new _f()};
export const SitTogether$={make:(...a)=>new _e().$new(...a),fresh:()=>new _e()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _a()};
export const SitAsked$={fresh:()=>new _c()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1v,Roused:_1w,Asks:_1u,Told:_1x};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _4h;},get Contrast(){return _4i;},Several_String_Single_FuncOfCharSingle:_46,Several_Line_Single:_45,Lasts:_42,CapitalAt:_3z,LightOf:_43,Against:_3x,Darkest:_40};
export const WordsLaid_Line$={fresh:()=>new _z()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _4k;},get Skull(){return _4l;},fresh:()=>new _11()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _13().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _13()};
export const PersonTurns$={Soft:_1p};
export const FaceNear$={fresh:()=>new _6()};
export const SolidWalk$={FaceKept:_20,fresh:()=>new _g()};
export const WalkedLine$={At:_3p};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1f,GivesTo:_1e};
export const Color$={fresh:()=>new _r()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _t().$new_Single_Single_Single(...a),fresh:()=>new _t()};
export const Vector2$={make:(...a)=>new _s().$new(...a),fresh:()=>new _s()};
export const RopeBridge$={make:(...a)=>new _b().$new(...a),fresh:()=>new _b()};
export const BridgeCrew$={fresh:()=>new _0()};
export const ClothWing$={make:(...a)=>new _5().$new(...a),Stalled:_1a,SteadySpeed:_1c,SteadySink:_1b,Glide:_16,fresh:()=>new _5()};
export const WingAir$={ByHeight:_3w,fresh:()=>new _v()};
export const CityMurmur$={fresh:()=>new _4()};
export const TownNow$={fresh:()=>new _j()};
export const TownShape$={fresh:()=>new _k()};
export const TownSounds$={fresh:()=>new _m()};
export const TownSounds_Clip$={fresh:()=>new _n()};
export const TownSounds_Sound$={fresh:()=>new _o()};
