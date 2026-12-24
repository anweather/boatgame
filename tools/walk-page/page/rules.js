// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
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
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _1{
constructor(){this.at=new _n();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _1();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _2{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _3{
constructor(){}
}
class _4{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _5{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(a,b,c,d,e,f,g,h,i,j){let $1;{let k=_14(a,b,c,d,g,j);
(f=((0>f)?0:f));
if((k<=1)){if((this.Pace>1)){(this.Stopped=(((d>0)&&(b>=a))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(e !==0))){if(!this.Held){(this.Stopped=e);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(k - 1)*f)/ 3)),((k<$1)?k:$1)));
}}let l=(h +(this.Pace*f));
if(((this.Pace>1)&&(l>=i))){(l=i);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(l - h));
return l;
}
}
}
class _6{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(m){{if(((!m||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(n){{{let o=(this.asked.length - 1|0);
for(;(o>=0);(o=(o - 1|0))){if(($at(this.asked,o)===n)){$removeAt(this.asked,o);
}}}
}
}
KnowsAll(){{for(let n of this.sat){{if(!this.asked.includes(n)){this.asked.push(n);
}}}
}
}
Shows(p,q,r){{(this.Now=p);
(this.About=q);
(this.left=r);
}
}
Sits(s,t){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((s>=0)){this.Shows(3,s,4);
}else{if(((t===0)&&(this.Now===2))){(this.left=0);
}else{if((((t>0)&&(t !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(u,v,w){{if(((((this.Now===1)&&(u||!_17(w,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((u||(v<0))||(this.sinceAsked<60))){return;
}this.Shows(1,v,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(x,u,w,f){let $1,$2,$3,$4;{(f=((0>f)?0:f));
(this.sinceAsked=$f(this.sinceAsked + f));
let s=(-1);
let v=(-1);
let t=0;
{let o=(this.sat.length - 1|0);
for(;(o>=0);(o=(o - 1|0))){if(!_17(w,$at(this.sat,o))){if(_18(w,$at(this.sat,o))){(s=$at(this.sat,o));
}this.Forgets($at(this.sat,o));
$removeAt(this.sat,o);
}
}}
for(let y of w){{if(!y.asks){(t=(t +(y.told?101:100)|0));
continue;
}
if(!this.sat.includes(y.id)){this.sat.push(y.id);
}if(((v<0)&&!this.asked.includes(y.id))){(v=y.id);
}}
}
if(x){this.Sits(s,t);
}else{this.Stands(u,v,w);
}(this.Told=((!x&&(this.sat.length>0))&&(v<0)));
(this.upWas=(x?t:0));
(this.left=($1=$f(this.left - f),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(f / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(z,f){let $1;{(this.holds=(z?($1=$f(this.holds - f),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _7{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _7();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _8{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(a,A,d,f){{let B=((a>0)&&(A>=a));
if((B&&!this.Everybody)){(this.AtSea=(d>0));
}if(!B){(this.AtSea=false);
}(this.SatFor=(B?$f(this.SatFor +((0>f)?0:f)):0));
(this.Everybody=B);
}
}
$new(){this.$new_Hurry_PassingTime(new _2(),new _5());
{}
return this;}
$new_Hurry_PassingTime(C,D){{(this.hurry=C);
(this.passing=D);
}
return this;}
StepAshore(a,A,c,d,e,f,g,h,i){{return this.passing.Step(a,((this.AtSea||(this.hurry.Times>1))?0:A),c,d,e,f,g,h,i,$f(4 + $f($f(8 - 4)*_26($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _9{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(E,F,G,H,f){let $1,$2,$3;{(f=((0>f)?0:f));
let I=(this.answered>0);
(this.answered=($1=$f(this.answered - f),((0>$1)?0:$1)));
if(!E){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let J=((!this.sat||(($2=_28(this.yaw,G),Math.abs($2))>8))||(Math.abs($f(this.pitch - H))>8));
if(J){(this.yaw=G);
(this.pitch=H);
}
(this.sat=true);
if(this.Roused){return false;
}if(I){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + f));
if((((!J||F)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((J&&!F)?0:$f(this.Still + f)));
if((this.Still<(F?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _a{
constructor(){this.before=new _n();this.stand=new $Table();this.stepped=false;this.wished=new _n();}
Given(K){let $1,$2,$3;{let L;let M=0;
if(($2=this.stand.read(K,($1={v:null}),null),(L=$1.v),$2)){{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){(M=($3=$at(L.room,o).given,((M>$3)?M:$3)));
}}
}return M;
}
}
Stand(K,N,O){let $1,$2;{let L;if(((N==null)||(N.length===0))){this.stand.delete(K);
return;
}
if(!($2=this.stand.read(K,($1={v:null}),null),(L=$1.v),$2)){this.stand.set(K,(L=new _c()));
}(L.at=N);
(L.faces=O);
if((L.room.length<N.length)){(L.room=$sized(L.room,N.length,()=>new _b(),true));
}}
}
Step(N,P,Q,R,S){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return P;
}let T=new _m().$new(P.x,P.z).magnitude;
let U=((this.stepped&&(T>9.999999747378752E-06))&&(new _m().$new($f(N.x - this.before.x),$f(N.z - this.before.z)).magnitude<$f(0.30000001192092896*new _m().$new(this.wished.x,this.wished.z).magnitude)));
let V=null;
for(let L of this.stand.values()){{{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){let W=$at(L.room,o);
if((W.met&&U)){(W.stuck=$f(W.stuck + Q));
if(((W.stuck>0.10000000149011612)&&!W.turned)){($1=[true,(-W.side|0),0],(W.turned=$1[0]),(W.side=$1[1]),(W.stuck=$1[2]));
}else{if((W.turned&&((V??(V=((S==null)||S(_2x(P,T)))))===true))){(W.given=($2=$f(W.given + $f(Q /((W.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!W.met){($3=[($4=$f(W.given - $f(Q / 1.2000000476837158)),((0>$4)?0:$4)),0,(W.turned&&(W.given>0))],(W.given=$3[0]),(W.stuck=$3[1]),(W.turned=$3[2]));
}}(W.met=false);
}
}
}}
($5=[N,P,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let X=0;
for(;(X<2);(X=(X + 1|0))){for(let L of this.stand.values()){{{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){let W=$at(L.room,o);
if((Math.abs($f($at(L.at,o).y - N.y))>1.399999976158142)){continue;
}if((L.faces !=null)){let Y=$at(L.faces,o);
(P=_1e(N,P,Y.at,($6=$f($f(Y.at.y - N.y)- R),$7=W.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_26($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*Q),W));
}
(P=_1e(N,P,$at(L.at,o),$f(0.46000000834465027*_26($f(2 - W.given))),$f(2*Q),W));
}
}
}}
}}
return P;
}
}
}
class _b{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _b();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _c{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _b());}
}
class _d{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _d();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _e{
constructor(){this.canopies=[];this.rooms=[];}
}
class _f{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _f();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(Z){{let aa=this.Inside(Z);
return((((Math.abs($at(aa,0))<=$at(this.size,0))&&(Math.abs($at(aa,2))<=$at(this.size,2)))&&($at(aa,1)>=(-0.3)))&&($at(aa,1)<=$at(this.size,1)));
}
}
Inside(Z){{let ab=($at(Z,0)- $at(this.at,0));
let ac=($at(Z,2)- $at(this.at,2));
return [((ab*this.cos)-(ac*this.sin)),($at(Z,1)- $at(this.at,1)),((ab*this.sin)+(ac*this.cos))];
}
}
$new(N,ad,ae,af,ag){{(this.at=N);
(this.size=ad);
(this.sin=ae);
(this.cos=af);
(this.doors=ag);
}
return this;}
}
class _g{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _h{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _i{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _j{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _j();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _k{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _k();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _l{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _l();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(W,ah,ai,aj){{(this.r=W);
(this.g=ah);
(this.b=ai);
(this.a=aj);
}
return this;}
get linear(){let $1,$2,$3;{return new _l().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _m{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _m();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let ak=this.magnitude;
if((ak>9.999999747378752E-06)){this.$set(_2s(this.$copy(),ak));
}else{this.$set(_2t());
}}
}
$new(ab,al){{(this.x=ab);
(this.y=al);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let am=new _m().$new(this.x,this.y);
am.Normalize();
return am;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _n{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _n();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ab,al,ac){{(this.x=ab);
(this.y=al);
(this.z=ac);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _o{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _o();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(an){let $1,$2;{let aj=($1=$f($f(Math.abs($f(this.x - an.x))- this.w)- an.w),((0>$1)?0:$1));
let ai=($2=$f($f(Math.abs($f(this.y - an.y))- this.h)- an.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(aj*aj)+ $f(ai*ai))));
}
}
In(ao){{return(($f(Math.abs(this.x)- this.w)<$f(ao*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(an){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(an.x + an.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(an.x - an.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(an.y + an.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(an.y - an.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _p{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _q{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _q();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _r{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _s{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _s();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _t{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _n();this.hem=0;this.placed=false;this.pos=new _m();this.share=0;this.side=0;this.size=(-1);this.x=new _u();this.xs=[];this.y=new _u();this.ys=[];}
Best(B,ap,u){let $1,$2,$3,$4;{$sorts(B,((aj,ai)=>{{return $less(aj[0],ai[0]);
}
}));
let aq=Infinity;
{let o=0;
for(;((o<B.length)&&(o<10));(o=(o + 1|0))){let N,ai,ar,as_;let at=$f($at(B,o)[0] +((($1=u)==null?null:$1($at(B,o)[1]))??0));
if((at>=aq)){continue;
}(aq=at);
($2=$at(B,o),(N=$2[1]),(ai=$2[2]),(ar=$2[3]),(as_=$2[4]));
($3=[ai,ar,as_],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3a(N.x,N.w,ap.x,ap.w),_3a(N.y,N.h,ap.y,ap.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(p,au,av,ap,aw,ax,u){let $1;{let B=[];
for(let ai of _37(p,$f($f($f($f(av.aspect - 0.07999999821186066)*au)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let ar of _3j){{let L,ay;if(((ar<1)&&($f(ax*ar)<0.025974001735448837))){continue;
}($1=this.Sized(ai,ax,ar,au,av.aspect),(L=$1[0]),(ay=$1[1]));
this.Weigh(B,ai,L,ay,ar,ap,aw,av.aspect);
}
}
}}
this.Best(B,ap,u);
}
}
Hang(L,ay,av,az,O,Q){let $1,$2,$3,$4,$5,$6,$7;{let ap=av.Box(az.at,_3i,az.size);
if((!this.placed||(this.aspect !==av.aspect))){let B=[];
this.Weigh(B,null,L,ay,1,ap,O,av.aspect);
if((B.length===0)){return null;
}this.Best(B,ap,null);
(this.aspect=av.aspect);
}
let aA=this.Keep(new _m().$new(($1=this.x,$2=ap.x,$3=ap.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + L)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=ap.y,$6=ap.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + ay)+ $4.gap))):$f($5 + $f($4.gap*$6))))),L,ay,ap,O,av.aspect);
(this.pos=(this.placed?_2n(this.pos,aA,$f(1 - $f(Math.exp($f((-5)*Q))))):aA));
(this.placed=true);
let N=this.Keep(this.pos,L,ay,ap,O,av.aspect);
return($7=new _o(),($7.x=N.x),($7.y=N.y),($7.w=L),($7.h=ay),($7.ahead=ap.ahead),($7.far=ap.far),($7.much=1),$7);
}
}
Keep(aA,L,ay,ap,aw,ao){let $1,$2,$3,$4,$5;{let aB=($1=$f($f($f(ao*0.5)- 0.03999999910593033)- L),((0>$1)?0:$1));
let aC=($2=$f(0.46000000834465027 - ay),((0>$2)?0:$2));
let aD=($3=new _o(),($3.x=_24(aA.x,(-aB),aB)),($3.y=_24(aA.y,(-aC),aC)),($3.w=L),($3.h=ay),$3);
if((_39(aD,aw)<=0)){return new _m().$new(aD.x,aD.y);
}this.Rooms(L,ay,ap,aw,ao,aD);
let aq=Infinity;
let aE=new _m().$new(aD.x,aD.y);
for(let aF of this.xs){{for(let aG of this.ys){{let aH=_39(($4=new _o(),($4.x=aF),($4.y=aG),($4.w=L),($4.h=ay),$4),aw);
let at=$f($f($f(aH*4000)+((aH>0)?60:0))+ new _m().$new($f(aF - aD.x),$f(aG - aD.y)).magnitude);
if((at<aq)){($5=[at,new _m().$new(aF,aG)],(aq=$5[0]),(aE=$5[1]));
}}
}
}}
return aE;
}
}
PlaceLine(p,au,av,az,O,ad,Q,u){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let L,ay,aI;(this.head=((this.placed&&(($1=_2w(az.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_2v(this.head,az.at,$f(1 - $f(Math.exp($f((-9)*Q))))):az.at));
let ap=av.Box(this.head,_3i,az.size);
let aw=O;
let aJ=av.Box(az.at,_3h,$f(az.size*1.1200000047683716));
(aJ.much=3);
if((($f(Math.abs(aJ.x)- aJ.w)<$f(av.aspect*0.5))&&($f(Math.abs(aJ.y)- aJ.h)<0.5))){aw.push(aJ.$copy());
}let ax=($2=$at(_3e,_25(ad,0,(_3e.length - 1|0))),_24($f($f(0.05999999865889549*$2)/ $f($f(2*($3=ap.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*av.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==av.aspect))||(this.size !==ad))){this.Choose(p,au,av,ap,aw,ax,u);
}($5=[ad,av.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,ax,this.share,au,av.aspect),(L=$6[0]),(ay=$6[1]),(aI=$6[2]));
(this.em=aI);
let aA=this.Keep(new _m().$new(($7=this.x,$8=ap.x,$9=ap.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + L)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=ap.y,$12=ap.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + ay)+ $10.gap))):$f($11 + $f($10.gap*$12))))),L,ay,ap,aw,av.aspect);
if(!this.placed){(this.pos=aA);
}(this.placed=true);
let aK=((_2r(aA,this.pos).magnitude<0.029999999329447746)?aA:_2n(this.pos,aA,$f(1 - $f(Math.exp($f((-14)*Q))))));
(this.pos=this.Keep(aK,L,ay,ap,aw,av.aspect));
return($13=new _o(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=L),($13.h=ay),($13.ahead=ap.ahead),($13.far=ap.far),($13.much=1),$13);
}
}
Rooms(L,ay,ap,aw,ao,aL){let $1;{let y;const aM=(am)=>{{this.xs.push(_24(am,(-aB),aB));
return;
}
};
const aN=(am)=>{{this.ys.push(_24(am,(-aC),aC));
return;
}
};
const aO=(ai)=>{{{let as_=(-1);
for(;(as_<2);(as_=(as_ + 2|0))){aM($f(ai.x + $f($f(as_)*$f($f(ai.w + L)+ 0.012000000104308128))));
aN($f(ai.y + $f($f(as_)*$f($f(ai.h + ay)+ 0.012000000104308128))));
}
}
return;
}
};
let aB=$f($f($f(ao*0.5)- 0.03999999910593033)- L);
let aC=$f(0.46000000834465027 - ay);
(this.xs.length=0);
(this.ys.length=0);
if(((aB<0)||(aC<0))){return;
}aO(ap);
aM(ap.x);
aN($f(ap.y - $f(0.6000000238418579*ap.h)));
aN(ap.y);
aN($f(ap.y + $f(0.5*ap.h)));
for(let ai of aw){{aO(ai);
}}
if(($1=aL,($1 !=null&&((y=$1),true)))){aM(y.x);
aN(y.y);
}
{let ar=(-2);
for(;(ar<3);(ar=(ar + 1|0))){aM($f($f($f(ar)*0.5)*aB));
aN($f($f($f(ar)*0.5)*aC));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(ai,ax,ar,au,ao){let $1,$2,$3;{let aI=$f(($3=($1=$f(ax*ar),$2=$f($f($f(ao - 0.07999999821186066)/ $f(ai.wide + $f(2*this.hem)))*au),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ au);
return [$f($f($f(ai.wide*0.5)+ this.hem)*aI),$f($f($f($f($f(ai.lines)*1.2400000095367432)*0.5)+ this.hem)*aI),aI];
}
}
Weigh(B,ai,L,ay,ar,ap,aw,ao){let $1,$2,$3;{this.Rooms(L,ay,ap,aw,ao,null);
for(let aF of this.xs){{for(let aG of this.ys){{let N=($1=new _o(),($1.x=aF),($1.y=aG),($1.w=L),($1.h=ay),($1.ahead=ap.ahead),($1.far=ap.far),$1);
let aH=_39(N,aw);
let as_=(($f(aF - L)>=$f(ap.x + ap.w))?1:(($f(aF + L)<=$f(ap.x - ap.w))?(-1):0));
let aP=($f(aG + ay)<=$f(ap.y - $f(ap.h*0.5)));
let aD=(ap.far<1.7000000476837158);
let at=$f($f($f($f($f($f($f($f($f($f($f(aH*4000)+((aH>0)?60:0))+ $f(N.Apart(ap)*7))+ $f(($2=$f($f(2*L)- $f(ao*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((ai==null)?0:$f($f($f(($3=(ai.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(ai.uneven*0.30000001192092896))))+ $f($f(1 - ar)*3))+((as_ !==0)?$f(Math.abs($f(aG - ap.y))*0.800000011920929):(aP?0.1599999964237213:0.10000000149011612)))+(((aD&&(as_===0))&&!aP)?6:0))+(((aD&&(as_ !==0))&&($f(aG - ay)>ap.y))?2:0))-(((as_ !==0)&&(((ap.x>0)?(-1):1)===as_))?0.05000000074505806:0))+ $f(Math.abs(aF)*0.05000000074505806));
B.push([at,N,ai,ar,as_]);
}
}
}}
}
}
}
class _u{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _u();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(aQ,ai,aR){{return((this.s !==0)?$f(ai + $f($f(this.s)*$f($f(aR + aQ)+ this.gap))):$f(ai + $f(this.gap*aR)));
}
}
}
class _v{
constructor(){this.ahead=new _n();this.aspect=0;this.eye=new _n();this.right=new _n();this.tall=0;this.up=new _n();}
$copy(){const o=new _v();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(N,aQ,ad){let $1,$2,$3,$4,$5;{let aS=_2w(N,this.eye);
let aT=_2u(aS,this.ahead);
let ab=_2u(aS,this.right);
let al=_2u(aS,this.up);
let ar=$f(ad / $f($f(2*this.tall)*($1=$f(aT - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ai=($2=new _o(),($2.w=$f(aQ.x*ar)),($2.h=$f(aQ.y*ar)),($2.ahead=aT),($2.far=$f(Math.sqrt($f($f($f(aS.x*aS.x)+ $f(aS.y*aS.y))+ $f(aS.z*aS.z))))),($2.much=1),$2);
if((aT>0.11999999731779099)){($3=[$f(ab / $f($f(aT*2)*this.tall)),$f(al / $f($f(aT*2)*this.tall))],(ai.x=$3[0]),(ai.y=$3[1]));
}else{($4=[((ab<0)?(-9):9),_24($f(al / $f($f(($5=Math.abs(ab),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ai.x=$4[0]),(ai.y=$4[1]));
}return ai;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(aU,aV,aW,t,aX,ao){let $1;{($1=[aU,aV,aW,t,aX,ao],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _w(N,aY,aZ){{let ba=new _m().$new($f(N.x - aY.x),$f(N.z - aY.z));
let bb=$f(Math.atan2(ba.x,ba.y));
let aq=$f(ba.magnitude + 0.03999999910593033);
{let ar=0;
for(;(ar<2);(ar=(ar + 1|0))){for(let aj of _3b){{let ap=_2o(new _m().$new($f(Math.sin($f(bb + aj))),$f(Math.cos($f(bb + aj)))),((ar===0)?0.44999998807907104:0.30000001192092896));
if((((_2p(ba,ap).magnitude>aq)&&aZ($f(N.x + $f(ap.x*0.5)),$f(N.z + $f(ap.y*0.5))))&&aZ($f(N.x + ap.x),$f(N.z + ap.y)))){return ap;
}}
}
}}
return null;
}
}
function _x(N,bc,bd,aY){{let l=new _m().$new($f(aY.x - N.x),$f(aY.z - N.z));
let be=l.magnitude;
if(((((be>2.3499999046325684)||(Math.abs($f(aY.y - N.y))>1.600000023841858))||(_2m(l,bc)<=0))||(Math.abs($f($f(l.x*bc.y)- $f(l.y*bc.x)))>=0.8999999761581421))){return 1;
}return _26($f($f($f(be - 1.2000000476837158)- $f(bd*0.029999999329447746))/ 0.5499999523162842));
}
}
function _y(bf,y,bg,bh){let $2,$3,$4;{const bi=()=>{let $1;{return $f(y.syllable*$f(1 + $f(y.spread*$f($f(2*bh(($1=bj,(bj=($1 + 1|0)),$1)))- 1))));
}
};
let bk=[];
let bl=y.before;
let bj=0;
{let ar=0;
for(;(ar<$i(y.lead));(ar=(ar + 1|0))){let bm=bi();
bk.push(($2=new _4(),($2.at=bl),($2.seconds=bm),($2.pitch=bg),($2.loud=$f(y.loud*0.5)),$2));
(bl=$f(bl + bm));
}
}
if((y.lead>0)){(bl=$f(bl + y.leadGap));
}let bn=_11(bf);
let bo=0;
{let bp=0;
for(;(bp<bn.length);(bp=(bp + 1|0))){let bq,br;($3=$at(bn,bp),(bq=$3[0]),(br=$3[1]));
let bs=0;
for(let L of bq){{(bs=(bs + _13(L)|0));
}}
let N=0;
{let bt=0;
for(;(bt<bq.length);(bt=(bt + 1|0))){let bu=_13($at(bq,bt));
let bv=_12($at(bq,bt));
let bw=((bu===1)&&_z($at(bq,bt)));
{let ar=0;
for(;(ar<bu);(ar=(ar + 1|0)),(N=(N + 1|0))){let bm=bi();
let bx=((y.stress==="first")?(ar===0):((y.stress==="last")?(ar===(bu - 1|0)):false));
let by=((bs - 1|0)- N|0);
let bz=bg;
if((br&&(by<2))){(bz=$f(bz + $f($f(y.question*$f((2 - by|0)))/ 2)));
}else{if((!br&&(by<3))){(bz=$f(bz + $f($f(y.fall*$f((3 - by|0)))/ 3)));
}}let bA=$f($f(y.loud*((bx||(y.stress==="even"))?1:0.75))*((Math.imul(N,2)>=bs)?y.second:1));
bk.push(($4=new _4(),($4.at=bl),($4.seconds=bm),($4.pitch=bz),($4.loud=bA),($4.stressed=bx),($4.small=bw),($4.ends=(by===0)),($4.word=bo),($4.sentence=bp),($4.onset=$at(bv,ar)[0]),($4.vowel=$at(bv,ar)[1]),$4));
(bl=$f(bl + bm));
}
}
(bo=(bo + 1|0));
if((bt<(bq.length - 1|0))){(bl=$f(bl + y.wordGap));
if(_1h($at(bq,bt))){(bl=$f(bl + y.afterNumber));
}}
}
}
if((bp<(bn.length - 1|0))){(bl=$f(bl + y.sentenceGap));
}}
}
return bk;
}
}
function _z(bB){{return Murmur_smallWords.has($trim($lower(bB),[46,44,63,33,59,58,39]));
}
}
function _10(bk){let $1;{return((bk.length===0)?0:($1=$at(bk,(bk.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _11(bC){{let B=[];
let bf=[];
for(let bD of bC.split($char(32))){{if((bD.length===0)){continue;
}if((_13(bD)>0)){bf.push(bD);
}let bE=$code(bD,(bD.length - 1|0));
if((((bE===46)||(bE===63))||(bE===33))){if((bf.length>0)){B.push([bf,(bE===63)]);
}(bf=[]);
}
}
}
if((bf.length>0)){B.push([bf,false]);
}return B;
}
}
function _12(bB){{let B=[];
for(let bF of $lower(bB).split($char(45))){{let aA=_13(bF);
let ba=B.length;
let bG=32;
let bH=32;
for(let bI of $chars(bF)){{if(!$letter(bI)){continue;
}if(("aeiouy".indexOf($char(bI))<0)){(bG=bI);
}else{if(("aeiouy".indexOf($char(bH))<0)){if(((B.length - ba|0)<aA)){B.push([bG,bI]);
}(bG=32);
}
}(bH=bI);
}
}
{while((((B.length - ba|0)<aA))){B.push([bG,101]);
}}
}
}
return B;
}
}
function _13(bB){{let bj=0;
for(let bF of $lower(bB).split($char(45))){{let bJ=0;
let bK=0;
let bL=false;
for(let bI of $chars(bF)){{if(!$letter(bI)){continue;
}(bK=(bK + 1|0));
let am=("aeiouy".indexOf($char(bI))>=0);
if((am&&!bL)){(bJ=(bJ + 1|0));
}(bL=am);
}
}
if((bK===0)){continue;
}let bM=$text($chars(bF).filter((v)=>$letter(v)));
if((((bJ>1)&&bM.endsWith("e"))&&!bM.endsWith("le"))){(bJ=(bJ - 1|0));
}(bj=(bj + Math.max(1,bJ)|0));
}
}
return bj;
}
}
function _14(a,b,c,d,g,j){{if((((a<=0)||(b<a))||(d>0))){return 1;
}return((c>=a)?(Number.isNaN(g)?30:_24(g,4,60)):j);
}
}
function _15(br){{return(Number.isNaN(br)?30:_24(br,4,60));
}
}
function _16(ab){{(ab=_26(ab));
return $f($f(ab*ab)*$f(3 - $f(2*ab)));
}
}
function _17(w,n){{for(let y of w){{if((y.id===n)){return y.asks;
}}}
return false;
}
}
function _18(w,n){{for(let y of w){{if((y.id===n)){return true;
}}}
return false;
}
}
function _19(bN){{return $f(4 + $f($f(8 - 4)*_26($f($f(bN - 15)/ 15))));
}
}
function _1a(bO){{return((bO&8)!==0);
}
}
function _1b(bP,x,bQ,bR){{return(((bP|(x?8:0))|(bQ?16:0))|(bR?32:0));
}
}
function _1c(bO){{return((bO&32)!==0);
}
}
function _1d(bO){{return((bO&16)!==0);
}
}
function _1e(N,P,bS,bT,bU,W){let $1,$2;{let ba=new _m().$new($f(N.x - bS.x),$f(N.z - bS.z));
let ap=new _m().$new(P.x,P.z);
let bV=ba.magnitude;
let bW=ap.sqrMagnitude;
if((((bT<=0)||(bW<1.000000013351432E-10))||(_2m(ba,ap)>=0))){return P;
}let bX=_26($f((-_2m(ba,ap))/ bW));
let aq=_2p(ba,_2o(ap,bX)).magnitude;
let bY=($1=$f(bV + bU),((bT<$1)?bT:$1));
if((aq>=$f(bY - 9.999999747378752E-06))){return P;
}(W.met=true);
let bb=((bV>9.999999747378752E-05)?_2s(ba,bV):_2q(ap.normalized));
let bZ=new _m().$new(bb.y,(-bb.x));
let bd=ap.magnitude;
let ca=_2m(ap,bZ);
if(((W.side===0)||(!W.turned&&(Math.abs(ca)>$f(0.30000001192092896*bd))))){(W.side=((ca<0)?(-1):1));
}if(($f(ca*$f(W.side))<$f(0.800000011920929*bd))){(ca=$f($f(0.800000011920929*bd)*$f(W.side)));
}let l=_2p(ba,_2o(bZ,ca));
if((l.magnitude<bY)){(l=_2o(l.normalized,bY));
}let cb=_2r(l,ba);
let M=($2=((bV<bT)?bU:0),((bd>$2)?bd:$2));
if((cb.magnitude>M)){(cb=_2o(cb.normalized,M));
}return new _n().$new_Single_Single_Single(cb.x,P.y,cb.y);
}
}
function _1f(cc){{return $f(0.46000000834465027*_26($f(2 - cc)));
}
}
function _1g(t,cc){let $1,$2,$3,$4;{let cd=$f(Math.sqrt(($1=$f(0.5625 - $f(t*t)),((0>$1)?0:$1))));
let ce=$f(0.5600000023841858*($2=$f(cd / 0.75),((1<$2)?1:$2)));
return((cc<=1)?($3=$f($f(cd + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(ce - $3)*_26(cc)))):$f(ce*($4=$f(2 - cc),((0>$4)?0:$4))));
}
}
function _1h(bB){{let L=$lower($trim(bB,[46,44,63,33,59,58]));
for(let bF of L.split($char(45))){{if(((bF.length>0)&&((((_3c.indexOf(bF)>0)||(_3d.indexOf(bF)>1))||(bF==="hundred"))||(bF==="thousand")))){return true;
}}}
return false;
}
}
function _1i(cf,cg){let $1,$2,$3;{let aE=(-1);
let ch=0;
{let o=0;
for(;(o<cf.canopies.length);(o=(o + 1|0))){let bI=$at(cf.canopies,o);
if(($at(bI,1)<($at(cg,1)+ 1))){continue;
}let ci=Math.max(0,Math.min(1,((1.25 -(($1=($at(bI,0)- $at(cg,0)),$2=($at(bI,2)- $at(cg,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(bI,3)))/ 0.65)));
if((ci>ch)){($3=[o,ci],(aE=$3[0]),(ch=$3[1]));
}}
}
return [aE,ch];
}
}
function _1j(am){{return Math.max(0,Math.min(1,am));
}
}
function _1k(W,aj,ai,cj,ck){let $1;{let Z=W.Inside(aj);
let aa=W.Inside(ai);
($1=[0,1],(cj.v=$1[0]),(ck.v=$1[1]));
{let o=0;
for(;(o<3);(o=(o + 1|0))){let cl=((o===1)?(-0.3):(-$at(W.size,o)));
let cm=$at(W.size,o);
let aS=($at(aa,o)- $at(Z,o));
if((Math.abs(aS)<1E-06)){if((($at(Z,o)<cl)||($at(Z,o)>cm))){return false;
}continue;
}
let as_=((cl - $at(Z,o))/ aS);
let bl=((cm - $at(Z,o))/ aS);
(cj.v=Math.max(cj.v,Math.min(as_,bl)));
(ck.v=Math.min(ck.v,Math.max(as_,bl)));
}
}
return(cj.v<ck.v);
}
}
function _1l(cn){{return(16000*Math.pow(0.02812499925494194,cn));
}
}
function _1m(W,Z){{let aE=9;
for(let aS of W.doors){{(aE=Math.min(aE,_1p(aS,Z)));
}}
return aE;
}
}
function _1n(cf,cg,N){let $1,$2,$3;{let co=0;
for(let W of cf.rooms){{let cj,ck;if(!($3=_1k(W,cg,N,($1={v:null}),($2={v:null})),(cj=$1.v),(ck=$2.v),$3)){continue;
}for(let bl of [cj,ck]){{if(((bl<=0)||(bl>=1))){continue;
}let cp=_1m(W,[($at(cg,0)+(($at(N,0)- $at(cg,0))*bl)),($at(cg,1)+(($at(N,1)- $at(cg,1))*bl)),($at(cg,2)+(($at(N,2)- $at(cg,2))*bl))]);
if(W.Holds(cg)){(cp=Math.min(cp,_1m(W,cg)));
}(co=(co +(0.35 +(0.65*Math.max(0,Math.min(1,((cp - 0.8)/ 2.6)))))));
}
}
if(((co*0.75)>=1)){return 1;
}}
}
return(co*0.75);
}
}
function _1o(aD,be,aS,cq){{if((aS>=be)){return 0;
}let cr=Math.max(0,Math.min(1,((aS -(be*0.6))/(be*0.4))));
return(((aS<=aD)?1:Math.pow((aD / aS),cq))*(1 -((cr*cr)*(3 -(2*cr)))));
}
}
function _1p(aj,ai){{return Math.sqrt((((($at(aj,0)- $at(ai,0))*($at(aj,0)- $at(ai,0)))+(($at(aj,1)- $at(ai,1))*($at(aj,1)- $at(ai,1))))+(($at(aj,2)- $at(ai,2))*($at(aj,2)- $at(ai,2)))));
}
}
function _1q(ab,ac){{return Math.sqrt(((ab*ab)+(ac*ac)));
}
}
function _1r(cn){{return Math.pow(10,(((-12)*cn)/ 20));
}
}
function _1s(cs,cf,cg,ct){let $10,$11,$12,$13,$14;{let cu,ch;const cv=(o,cx,cy,ci)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let as_=$at(cs.sounds,o);
let bT=(as_.place==="round");
let cw=(bT||(as_.place==="canopy"));
let N=(bT?cg:_1w(cs,as_,cx,(cy??new _j()),cg,cu,cf));
if((N==null)){return;
}let bA=((((as_.level*ci)*((($1=cy)==null?null:$1.loud)??1))*(cw?(bT?1:ch):_1o(as_.near,as_.far,_1p(N,cg),as_.steep)))*(as_.wind?($2=ct.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((bA<0.004)){return;
}let cn=(cw?(cz?0.75:0):_1n(cf,cg,N));
let cA=(((!cz&&(cu>=0))&&!cw)&&(($3=($at(N,0)- $at($at(cf.canopies,cu),0)),$4=($at(N,2)- $at($at(cf.canopies,cu),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(cf.canopies,cu),3)));
(bA=(bA*(Math.pow(10,(((-12)*cn)/ 20))*(cA?(1 +(0.25*ch)):1))));
if((bA<0.004)){return;
}let cB=(cw?0:(cz?0.12:(0.06 +((cA?0.3:0.1)*ch))));
B.push(($5=new _k(),($5.sound=o),($5.spot=cx),($5.k=((($6=cy)==null?null:$6.k)??0n)),($5.stroke=(cy !=null)),($5.clip=as_.clip),($5.at=N),($5.loud=bA),($5.dull=cn),($5.wet=cB),($5.start=((($7=cy)==null?null:$7.start)??0)),($5.pitch=((($8=cy)==null?null:$8.pitch)??1)),($5.take=((($9=cy)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_1i(cf,cg),(cu=$10[0]),(ch=$10[1]));
let cz=$list(cf.rooms).some((v)=>((W)=>{{return W.Holds(cg);
}
})(v));
let B=[];
{let o=0;
for(;(o<cs.sounds.length);(o=(o + 1|0))){let as_=$at(cs.sounds,o);
if((as_.walks !=null)){continue;
}let cC=cs.clips.get(as_.clip);
if(!Number.isNaN(as_.when)){let cD;let cE=(($11=ct.evening,($11 !=null&&((cD=$11),true)))?(cD - as_.when):(-Infinity));
if(((cE>(-0.25))&&(cE<$at($at(cC.takes,0),1)))){cv(o,0,($12=new _j(),($12.k=BigInt(ct.jumps)),($12.start=(ct.clock - cE)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
{let cx=0;
for(;(cx<((($13=as_.at)==null?null:$13.length)??((($14=as_.paths)==null?null:$14.length)??1)));(cx=(cx + 1|0))){if((cC.takes==null)){cv(o,cx,null,(_1x(as_.hours,ct.hour)*((as_.wet !=null)?($at(as_.wet,0)+(($at(as_.wet,1)- $at(as_.wet,0))*ct.wet)):1)));
continue;
}
let cF=($most($list(cC.takes),((bl)=>{{return $at(bl,1);
}
}))*1.3);
for(let ar of _1y(cs,o,cx,(ct.clock - cF),(ct.clock + 0.25),ct)){{if(((ar.start +($at($at(cC.takes,ar.take),1)/ ar.pitch))>ct.clock)){cv(o,cx,ar,1);
}}}
}
}
}
}
return $list($list($then($order(B,((am)=>{{return am.loud;
}
}),-1),((am)=>{{return am.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _1t(cG,aj,ai,cH){{{let ay=(((((((Math.imul((cG>>>0),374761393)>>>0)^(Math.imul((aj>>>0),668265263)>>>0))>>>0)^(Math.imul((ai>>>0),1274126177)>>>0))>>>0)^(Math.imul((cH>>>0),1103515245)>>>0))>>>0);
(ay=(Math.imul(((ay ^(ay>>>15))>>>0),2246822519)>>>0));
(ay=(Math.imul(((ay ^(ay>>>13))>>>0),3266489917)>>>0));
return(((ay ^(ay>>>16))>>>0)/ 4294967296);
}
}
}
function _1u(p,Z){let $1;{let aE=$at(p,0);
let aq=Infinity;
{let o=1;
for(;(o<p.length);(o=(o + 1|0))){let aj=$at(p,(o - 1|0));
let ai=$at(p,o);
let ab=($at(ai,0)- $at(aj,0));
let al=($at(ai,1)- $at(aj,1));
let ac=($at(ai,2)- $at(aj,2));
let cI=((ab*ab)+(ac*ac));
let bl=Math.max(0,Math.min(1,(((($at(Z,0)- $at(aj,0))*ab)+(($at(Z,2)- $at(aj,2))*ac))/((cI===0)?1:cI))));
let aa=[($at(aj,0)+(ab*bl)),($at(aj,1)+(al*bl)),($at(aj,2)+(ac*bl))];
let cJ=_1p(aa,Z);
if((cJ<aq)){($1=[aa,cJ],(aE=$1[0]),(aq=$1[1]));
}}
}
return aE;
}
}
function _1v(p,Z){{return _1p(_1u(p,Z),Z);
}
}
function _1w(cs,as_,cx,cK,cg,cu,cf){{if((as_.at !=null)){return $at(as_.at,cx);
}if((as_.line !=null)){return _1u(as_.line,cg);
}if((as_.paths !=null)){let aj=$at($at(as_.paths,cx),0);
let ai=$at($at(as_.paths,cx),1);
return [($at(aj,0)+(($at(ai,0)- $at(aj,0))*cK.along)),($at(aj,1)+(($at(ai,1)- $at(aj,1))*cK.along)),($at(aj,2)+(($at(ai,2)- $at(aj,2))*cK.along))];
}
if((cu<0)){return null;
}let bI=$at(cf.canopies,cu);
if((as_.place !=="rim")){return [($at(bI,0)+(($at(cg,0)- $at(bI,0))*0.6)),$at(bI,1),($at(bI,2)+(($at(cg,2)- $at(bI,2))*0.6))];
}let bc=(Math.atan2(($at(cg,2)- $at(bI,2)),($at(cg,0)- $at(bI,0)))+(2.4*(_1z(cs.seed,BigInt(cu),cK.k,9)- 0.5)));
return [($at(bI,0)+(Math.cos(bc)*$at(bI,3))),($at(cg,1)- 1.4),($at(bI,2)+(Math.sin(bc)*$at(bI,3)))];
}
}
function _1x(cL,cM){{if((cL==null)){return 1;
}let ay=(((cM % 24)+ 24)% 24);
{let o=0;
for(;(o<cL.length);(o=(o + 1|0))){let aj=$at(cL,o);
let ai=$at(cL,$rem((o + 1|0),cL.length));
let cF=((($at(ai,0)- $at(aj,0))+ 24)% 24);
let cD=(((ay - $at(aj,0))+ 24)% 24);
if((cF===0)){(cF=24);
}if((cD<=cF)){return($at(aj,1)+((($at(ai,1)- $at(aj,1))*cD)/ cF));
}}
}
return 0;
}
}
function _1y(cs,o,cx,ba,l,ct){let $1,$2;{let as_=$at(cs.sounds,o);
let cN=[];
let aJ=BigInt((Math.imul(o,97)+ cx|0));
let cO=(($1=as_.paths)==null?null:$at($1,cx));
let aT=((cO !=null)?(_1p($at(cO,0),$at(cO,1))/ as_.pace):((as_.bout !=null)?$at(as_.bout,0):0));
let bT=((aT>0)?(aT +((as_.rests>=0)?as_.rests:$at(as_.bout,1))):0);
let ci=((_1x(as_.hours,ct.hour)*((as_.wet !=null)?($at(as_.wet,0)+(($at(as_.wet,1)- $at(as_.wet,0))*ct.wet)):1))*(as_.stirred?ct.stirred:1));
let aQ=(cs.clips.get(as_.clip).takes.length>>1);
let cP=((as_.pitch !=null)?$at(as_.pitch,0):0.95);
let au=((as_.pitch !=null)?$at(as_.pitch,1):1.06);
{let ar=$l($dl(Math.floor((ba / as_.every)))- 1n);
for(;((Number(ar)*as_.every)<=l);(ar=$l(ar + 1n))){let cQ=((Number(ar)+(as_.loose*_1z(cs.seed,aJ,ar,1)))*as_.every);
if(((cQ<ba)||(cQ>l))){continue;
}let bW=0;
let cR=_1z(cs.seed,aJ,ar,2);
if((bT>0)){let cS=(cQ +(bT*_1z(cs.seed,aJ,0n,3)));
let cT=$dl(Math.floor((cS / bT)));
(bW=((cS -(Number(cT)*bT))/ aT));
if((bW>1)){continue;
}if((_1z(cs.seed,aJ,cT,4)<0.5)){(bW=(1 - bW));
}(cR=_1z(cs.seed,aJ,cT,5));
}
if((cR>=ci)){continue;
}cN.push(($2=new _j(),($2.spot=cx),($2.k=ar),($2.start=cQ),($2.along=bW),($2.take=((aQ>0)?(Math.imul(Number(BigInt.asIntN(32,(ar&1n))),aQ)+ $i(Math.floor((_1z(cs.seed,aJ,ar,6)*aQ)))|0):0)),($2.pitch=(cP +((au - cP)*_1z(cs.seed,aJ,ar,7)))),($2.loud=(0.72 +(0.28*_1z(cs.seed,aJ,ar,8)))),$2));
}
}
return cN;
}
}
function _1z(cG,aj,ai,cH){{return _1t(cG,Number(BigInt.asIntN(32,aj)),Number(BigInt.asIntN(32,ai)),cH);
}
}
function _20(cU){{return((0.62 +(0.24*Math.sin(((cU*0.19)+(1.7*Math.sin((cU*0.037)))))))+(0.14*Math.sin(((cU*0.43)+ 2))));
}
}
function _21(Y){{return Math.abs(Y);
}
}
function _22(al,ab){{return $f(Math.atan2(al,ab));
}
}
function _23(Y){{return $f(Math.ceil(Y));
}
}
function _24(cV,cW,cX){{if((cV<cW)){(cV=cW);
}else{if((cV>cX)){(cV=cX);
}}return cV;
}
}
function _25(cV,cW,cX){{if((cV<cW)){(cV=cW);
}else{if((cV>cX)){(cV=cX);
}}return cV;
}
}
function _26(cV){{if((cV<0)){return 0;
}if((cV>1)){return 1;
}return cV;
}
}
function _27(Y){{return $f(Math.cos(Y));
}
}
function _28(cY,cZ){let $1;{let da=($1=$f(cZ - cY),_24($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((da>180)){(da=$f(da - 360));
}return da;
}
}
function _29(db){{return $f(Math.exp(db));
}
}
function _2a(Y){{return $f(Math.floor(Y));
}
}
function _2b(cV){{return((cV<=0.040449999272823334)?$f(cV / 12.920000076293945):$f(Math.pow($f($f(cV + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _2c(aj,ai,bl){{return $f(aj + $f($f(ai - aj)*_26(bl)));
}
}
function _2d(aj,ai){{return((aj>ai)?aj:ai);
}
}
function _2e(aj,ai){{return((aj>ai)?aj:ai);
}
}
function _2f(aj,ai){{return((aj<ai)?aj:ai);
}
}
function _2g(cY,cZ,dc){{return((Math.abs($f(cZ - cY))<=dc)?cZ:$f(cY + $f((($f(cZ - cY)>=0)?1:(-1))*dc)));
}
}
function _2h(Y,Z){{return $f(Math.pow(Y,Z));
}
}
function _2i(bl,dd){{return _24($f(bl - $f($f(Math.floor($f(bl / dd)))*dd)),0,dd);
}
}
function _2j(Y){{return((Y>=0)?1:(-1));
}
}
function _2k(Y){{return $f(Math.sin(Y));
}
}
function _2l(Y){{return $f(Math.sqrt(Y));
}
}
function _2m(de,df){{return $f($f(de.x*df.x)+ $f(de.y*df.y));
}
}
function _2n(aj,ai,bl){{(bl=_26(bl));
return new _m().$new($f(aj.x + $f($f(ai.x - aj.x)*bl)),$f(aj.y + $f($f(ai.y - aj.y)*bl)));
}
}
function _2o(aj,aS){{return new _m().$new($f(aj.x*aS),$f(aj.y*aS));
}
}
function _2p(aj,ai){{return new _m().$new($f(aj.x + ai.x),$f(aj.y + ai.y));
}
}
function _2q(aj){{return new _m().$new((-aj.x),(-aj.y));
}
}
function _2r(aj,ai){{return new _m().$new($f(aj.x - ai.x),$f(aj.y - ai.y));
}
}
function _2s(aj,aS){{return new _m().$new($f(aj.x / aS),$f(aj.y / aS));
}
}
function _2t(){{return new _m().$new(0,0);
}
}
function _2u(de,df){{return $f($f($f(de.x*df.x)+ $f(de.y*df.y))+ $f(de.z*df.z));
}
}
function _2v(aj,ai,bl){{(bl=_26(bl));
return new _n().$new_Single_Single_Single($f(aj.x + $f($f(ai.x - aj.x)*bl)),$f(aj.y + $f($f(ai.y - aj.y)*bl)),$f(aj.z + $f($f(ai.z - aj.z)*bl)));
}
}
function _2w(aj,ai){{return new _n().$new_Single_Single_Single($f(aj.x - ai.x),$f(aj.y - ai.y),$f(aj.z - ai.z));
}
}
function _2x(aj,aS){{return new _n().$new_Single_Single_Single($f(aj.x / aS),$f(aj.y / aS),$f(aj.z / aS));
}
}
function _2y(bW,dg){{let cl=0;
let cm=(bW.length - 1|0);
{while((((cm - cl|0)>1))){let dh=((cl + cm|0)/ 2|0);
if(($at(bW,dh)<=dg)){(cl=dh);
}else{(cm=dh);
}}
}
let bm=$f($at(bW,cm)- $at(bW,cl));
return [cl,((bm>9.999999747378752E-06)?$f($f(dg - $at(bW,cl))/ bm):0)];
}
}
function _2z(aj,ai){{return $f($f(((aj>ai)?aj:ai)+ 0.05000000074505806)/ $f(((aj<ai)?aj:ai)+ 0.05000000074505806));
}
}
function _30(p,di){let $1,$2,$3,$4,$5;{let dj=new _p();
let B=p.words;
let dk=p.wide;
let dl=p.space;
let dm=(-dl);
for(let dn of dk){{(dm=$f(dm + $f(dn + dl)));
}}
let ab=0;
let do_=(-1);
let bB=0;
let dp=0;
let dq=0;
let dr=0;
{let o=0;
for(;(o<B.length);(o=(o + 1|0))){let ds=((o>0)&&_33($at(B,(o - 1|0))));
if(ds){(dp=(dp + 1|0));
}if((((do_<0)||($f($f(ab + dl)+ $at(dk,o))>di))||((ds&&(ab>$f(di*0.44999998807907104)))&&(dm>$f(di*0.30000001192092896))))){if(((do_>=0)&&ds)){(dq=(dq + 1|0));
}(do_=(do_ + 1|0));
dj.rows.push(0);
(ab=(-dl));
(dr=0);
}
(ab=$f(ab + dl));
let dt=((_13($at(B,o))>0)?bB:($1=(bB - 1|0),((0>$1)?0:$1)));
dj.parts.push(($2=new _s(),($2.row=do_),($2.word=dt),($2.from=ab),($2.to=$f(ab + $at(dk,o))),$2));
if((p.advance==null)){(ab=$f(ab + $at(dk,o)));
}else{for(let bI of $chars($at(B,o))){{dj.letters.push(($3=new _q(),($3.c=bI),($3.x=ab),($3.row=do_),($3.word=dt),($3.part=o),$3));
(ab=$f(ab + p.advance(bI)));
}
}
}$put(dj.rows,do_,ab);
(dm=$f(dm - $f($at(dk,o)+ dl)));
(dr=(dr + 1|0));
if((_13($at(B,o))>0)){(bB=(bB + 1|0));
}}
}
(dj.lines=dj.rows.length);
for(let W of dj.rows){{(dj.wide=($4=dj.wide,(($4>W)?$4:W)));
}}
if((dj.lines>1)){(dj.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(dj.rows,1,$at)/ dj.wide)),((0>$5)?0:$5))+((dr<2)?0.30000001192092896:0))+(((dp>0)&&(dq===0))?0.25:0)));
}return dj;
}
}
function _31(dg,aX,ad){let $1;{let ar=$at(_3e,_25(ad,0,(_3e.length - 1|0)));
return _24($f($f(0.05999999865889549*ar)/ $f($f(2*((dg>0.10000000149011612)?dg:0.10000000149011612))*aX)),($1=$f(0.026000000536441803*ar),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _32(du,dv){let $1;{return($1=$f($f($f(du + 0.05000000074505806)/ $at(_3f,_25(dv,0,(_3f.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _33(bB){let $1;{return($1=$back(bB,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _34(bf,r){{return $f($f(r + $f($f(bf.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _35(bI){{return $f($f($f(0.2125999927520752*bI.linear.r)+ $f(0.7152000069618225*bI.linear.g))+ $f(0.0722000002861023*bI.linear.b));
}
}
function _36(bq,dw){let $1;{let dn=($1=new _r(),($1.words=bq.split($char(32)).filter((v)=>v)),($1.space=$f(dw(32)*1.100000023841858)),($1.advance=dw),$1);
(dn.wide=$made(dn.words.length,()=>0));
{let o=0;
for(;(o<dn.words.length);(o=(o + 1|0))){for(let bI of $chars($at(dn.words,o))){{$put(dn.wide,o,$f($at(dn.wide,o)+ dw(bI)));
}}
}}
return dn;
}
}
function _37(p,M){let $1,$2,$3;{const cv=(di)=>{{let ai=_30(p,di);
if(((ai.wide<=$f(((M>dx)?M:dx)+ 9.999999747378752E-05))&&!B.some((v)=>((an)=>{{return((an.lines===ai.lines)&&(Math.abs($f(an.wide - ai.wide))<0.0010000000474974513));
}
})(v)))){B.push(ai);
}return;
}
};
let B=[];
let dx=0;
let cI=_30(p,1000000).wide;
for(let dn of p.wide){{(dx=((dx>dn)?dx:dn));
}}
for(let k of _3g){{let dy=($1=((k<M)?k:M),((dx>$1)?dx:$1));
cv($f(dy + 0.0010000000474974513));
cv($f(($3=($2=$f($f(cI / $f(Math.ceil($f(cI / dy))))*1.1200000047683716),((dy<$2)?dy:$2)),((dx>$3)?dx:$3))+ 0.0010000000474974513));
}
}
return B;
}
}
function _38(bf,M,dw){{return _37(_36(bf,dw),M);
}
}
function _39(aj,aw){{let as_=0;
for(let ai of aw){{if(((Math.abs($f(aj.x - ai.x))<$f($f(aj.w + ai.w)- 9.999999974752427E-07))&&(Math.abs($f(aj.y - ai.y))<$f($f(aj.h + ai.h)- 9.999999974752427E-07)))){(as_=$f(as_ + $f($f(aj.Over(ai)*ai.much)+ 9.999999974752427E-07)));
}}}
return as_;
}
}
function _3a(aj,L,ai,aR){let $1,$2,$3,$4,$5;{return(($f(aj - L)>=$f($f(ai + aR)- 9.999999747378752E-06))?($1=new _u(),($1.s=1),($1.gap=($2=$f($f($f(aj - L)- ai)- aR),((0>$2)?0:$2))),$1):(($f(aj + L)<=$f($f(ai - aR)+ 9.999999747378752E-06))?($3=new _u(),($3.s=(-1)),($3.gap=($4=$f($f($f(ai - aR)- aj)- L),((0>$4)?0:$4))),$3):($5=new _u(),($5.gap=$f($f(aj - ai)/ aR)),$5)));
}
}
let _3b=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _3c=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3d=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3e=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3f=[10.5,13,17];
let _3g=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3h=new _m().$new(0.10000000149011612,0.12999999523162842);
let _3i=new _m().$new(0.12999999523162842,0.17000000178813934);
let _3j=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_13,Beats:_y,Seconds:_10};
export const TownHearing$={Most:12,Salted:97,Luck:_1t,ShareAt:_1x,Fall:_1o,Cutoff:_1l,CapOver:_1i,OffLine:_1v,Strokes:_1y,Heard:_1s};
export const TownShape_Room$={make:(...a)=>new _f().$new(...a),fresh:()=>new _f()};
export const SittingAsks$={fresh:()=>new _9()};
export const SitTogether$={make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _5()};
export const SitAsked$={fresh:()=>new _6()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1b,Roused:_1c,Asks:_1a,Told:_1d};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3e;},get Contrast(){return _3f;},Several_String_Single_FuncOfCharSingle:_38,Several_Line_Single:_37,Lasts:_34,CapitalAt:_31,LightOf:_35,Against:_2z,Darkest:_32};
export const WordsLaid_Line$={fresh:()=>new _r()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3h;},get Skull(){return _3i;},fresh:()=>new _t()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _v().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _v()};
export const PersonTurns$={Soft:_16};
export const FaceNear$={fresh:()=>new _1()};
export const SolidWalk$={FaceKept:_1g,fresh:()=>new _a()};
export const WalkedLine$={At:_2y};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_x,GivesTo:_w};
export const Color$={fresh:()=>new _l()};
export const Vector3$={fresh:()=>new _n()};
export const CityMurmur$={fresh:()=>new _0()};
export const TownNow$={fresh:()=>new _d()};
export const TownShape$={fresh:()=>new _e()};
export const TownSounds$={fresh:()=>new _g()};
export const TownSounds_Clip$={fresh:()=>new _h()};
export const TownSounds_Sound$={fresh:()=>new _i()};
