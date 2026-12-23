// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
const $at=(a,i)=>(i>=0&&i<a.length?a[i]:$throw('ArgumentOutOfRangeException'));
const $put=(a,i,v)=>(i>=0&&i<a.length?(a[i]=v):$throw('ArgumentOutOfRangeException'));
const $made=(n,one)=>{const a=new Array(n);for(let i=0;i<n;i++)a[i]=one();return a;};
const $copy=(o)=>(Array.isArray(o)?o.slice():o?.$copy?o.$copy():o);
const $char=String.fromCharCode;
const $chars=(s)=>{const a=new Array(s.length);for(let i=0;i<s.length;i++)a[i]=s.charCodeAt(i);return a;};
const $text=(a)=>{let s='';for(const c of a)s +=String.fromCharCode(c);return s;};
const $code=(s,i)=>(i>=0&&i<s.length?s.charCodeAt(i):$throw('IndexOutOfRangeException'));
const $letter=(c)=>(c<128?(c>=65&&c<=90)||(c>=97&&c<=122):/\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne=(c)=>{const l=String.fromCharCode(c).toLowerCase();return l.length===1?l.charCodeAt(0):c;};
const $lower=(s)=>(/^[\0-\x7f]*$/.test(s)?s.toLowerCase():$text($chars(s).map($lowerOne)));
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
constructor(){this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.runTimesAsFast=1.75;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0;this.steersInAir=0;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.turnsRoundIn=0;this.walkPace=3.200000047683716;}
}
class _1{
constructor(){this.deckPace=1.5;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.keepsToGround=0;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesByStepsAt=0.8999999761581421;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _m();this.fly=new _m();this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _m();this.leapt=false;this.moving=0;this.offGround=0;this.pace=new _m();this.rise=0;this.stroke=0;this.swimming=false;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.at=new _m();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _4();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _5{
constructor(){}
}
class _6{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _7{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _m();this.laden=false;this.pushed=new _m();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _7();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _8{
constructor(){this.before=new _m();this.stand=new $Table();this.stepped=false;this.wished=new _m();}
Given(c){let $1,$2;{let a;let b=0;
if(($2=this.stand.read(c,($1={v:null}),null),(a=$1.v),$2)){{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){(b=_2g(b,$at(a.room,d).given));
}}
}return b;
}
}
Stand(c,e,f){let $1,$2;{let a;if(((e==null)||(e.length===0))){this.stand.delete(c);
return;
}
if(!($2=this.stand.read(c,($1={v:null}),null),(a=$1.v),$2)){this.stand.set(c,(a=new _a()));
}(a.at=e);
(a.faces=f);
if((a.room.length<e.length)){(a.room=$sized(a.room,e.length,()=>new _9(),true));
}}
}
Step(e,g,l,p,m){let $1,$2,$3;{if((this.stand.size===0)){return g;
}let h=new _l().$new(g.x,g.z).magnitude;
let i=((this.stepped&&(h>9.999999747378752E-06))&&(new _l().$new($f(e.x - this.before.x),$f(e.z - this.before.z)).magnitude<$f(0.30000001192092896*new _l().$new(this.wished.x,this.wished.z).magnitude)));
let j=null;
for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((k.met&&i)){(k.stuck=$f(k.stuck + l));
if(((k.stuck>0.10000000149011612)&&!k.turned)){($1=[true,(-k.side|0),0],(k.turned=$1[0]),(k.side=$1[1]),(k.stuck=$1[2]));
}else{if((k.turned&&((j??(j=((m==null)||m(_31(g,h)))))===true))){(k.given=_2i(2,$f(k.given + $f(l /((k.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!k.met){($2=[_2g(0,$f(k.given - $f(l / 1.2000000476837158))),0,(k.turned&&(k.given>0))],(k.given=$2[0]),(k.stuck=$2[1]),(k.turned=$2[2]));
}}(k.met=false);
}
}
}}
($3=[e,g,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let n=0;
for(;(n<2);(n=(n + 1|0))){for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((_25($f($at(a.at,d).y - e.y))>1.399999976158142)){continue;
}if((a.faces !=null)){let o=$at(a.faces,d);
(g=_1i(e,g,o.at,_1k($f($f(o.at.y - e.y)- p),k.given),$f(2*l),k));
}
(g=_1i(e,g,$at(a.at,d),_1j(k.given),$f(2*l),k));
}
}
}}
}}
return g;
}
}
}
class _9{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _9();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _a{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _9());}
}
class _b{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _b();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _c{
constructor(){this.canopies=[];this.rooms=[];}
}
class _d{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _d();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(r){{let q=this.Inside(r);
return((((Math.abs($at(q,0))<=$at(this.size,0))&&(Math.abs($at(q,2))<=$at(this.size,2)))&&($at(q,1)>=(-0.3)))&&($at(q,1)<=$at(this.size,1)));
}
}
Inside(r){{let s=($at(r,0)- $at(this.at,0));
let t=($at(r,2)- $at(this.at,2));
return [((s*this.cos)-(t*this.sin)),($at(r,1)- $at(this.at,1)),((s*this.sin)+(t*this.cos))];
}
}
$new(e,u,v,w,x){{(this.at=e);
(this.size=u);
(this.sin=v);
(this.cos=w);
(this.doors=x);
}
return this;}
}
class _e{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _f{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _g{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _h{
constructor(){this.At=new _m();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(A,g,l){let $1,$2,$3;{let y,z;(this.Rise=_1g(this.Rise,l,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(A,_2z(g,_2y(_32(),$f(this.Rise*l))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(y=$1.v),(z=$2.v),$3));
if(((this.Rise>0)&&z)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_30(this.At,A).sqrMagnitude<9.999999974752427E-07))?$f(this.still + l):0));
(this.InAir=((this.Rise>0)||(!y&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(A,g,B,C,D,E,l){{(this.Rise=B);
(this.InAir=C);
(this.At=A);
if((C||D)){if(D){(this.Rise=E);
}this.Flies(A,g,l);
}
else{this.Walks(A,g);
}(this.Lift=$f((((C||D)||this.InAir)?this.Lift:_28($f($f(this.Lift + A.y)- this.At.y),(-0.5),0.5))*_2c($f((-l)/ _2g(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(A,g){let $1,$2,$3;{let F=A;
let b=(-1);
let G=_1d(g).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let H of this.lifts){{let I=this.moves(A,g,H,($1={v:null}),($2={v:null}));
let J=_1d(_30(I,A)).magnitude;
if((J>$f(b + 9.999999747378752E-05))){($3=[I,J],(F=$3[0]),(b=$3[1]));
}if((J>=$f(G*this.numbers.slidesByStepsAt))){break;
}}
}
return F;
}
}
$new(K,L){{(this.moves=K);
(this.numbers=(L??new _1()));
}
return this;}
Walks(A,g){let $1,$2,$3;{let y;let M=this.Strode(A,g);
let N=($3=this.moves(M,_2y(_2x(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(y=$1.v),$3);
(this.At=(y?N:M));
(this.InAir=!y);
(this.Rise=0);
}
}
}
class _i{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _i();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _j{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _j();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _k{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _k();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(k,O,P,Q){{(this.r=k);
(this.g=O);
(this.b=P);
(this.a=Q);
}
return this;}
get linear(){{return new _k().$new_Single_Single_Single_Single(_2d(this.r),_2d(this.g),_2d(this.b),this.a);
}
}
}
class _l{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _l();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let R=this.magnitude;
if((R>9.999999747378752E-06)){this.$set(_2s($copy(this),R));
}else{this.$set(_2t());
}}
}
$new(s,S){{(this.x=s);
(this.y=S);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let T=new _l().$new(this.x,this.y);
T.Normalize();
return T;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _m{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _m();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(s,S,t){{(this.x=s);
(this.y=S);
(this.z=t);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _n{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _n();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(U){{let Q=_2g(0,$f($f(_25($f(this.x - U.x))- this.w)- U.w));
let P=_2g(0,$f($f(_25($f(this.y - U.y))- this.h)- U.h));
return _2l($f($f(Q*Q)+ $f(P*P)));
}
}
In(V){{return(($f(_25(this.x)- this.w)<$f(V*0.5))&&($f(_25(this.y)- this.h)<0.5));
}
}
Over(U){{return $f(_2g(0,$f(_2i($f(this.x + this.w),$f(U.x + U.w))- _2g($f(this.x - this.w),$f(U.x - U.w))))*_2g(0,$f(_2i($f(this.y + this.h),$f(U.y + U.h))- _2g($f(this.y - this.h),$f(U.y - U.h)))));
}
}
}
class _o{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _p{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _p();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _q{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _r{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _r();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _s{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _m();this.hem=0;this.placed=false;this.pos=new _l();this.share=0;this.side=0;this.size=(-1);this.x=new _t();this.xs=[];this.y=new _t();this.ys=[];}
Best(W,ac,ab){let $1,$2,$3,$4;{$sorts(W,((Q,P)=>{{return $less(Q[0],P[0]);
}
}));
let X=Infinity;
{let d=0;
for(;((d<W.length)&&(d<10));(d=(d + 1|0))){let e,P,Y,Z;let aa=$f($at(W,d)[0] +((($1=ab)==null?null:$1($at(W,d)[1]))??0));
if((aa>=X)){continue;
}(X=aa);
($2=$at(W,d),(e=$2[1]),(P=$2[2]),(Y=$2[3]),(Z=$2[4]));
($3=[P,Y,Z],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3f(e.x,e.w,ac.x,ac.w),_3f(e.y,e.h,ac.y,ac.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(ad,af,ae,ac,ai,ah,ab){let $1;{let W=[];
for(let P of _3c(ad,$f($f($f($f(ae.aspect - 0.07999999821186066)*af)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let Y of _3o){{let a,ag;if(((Y<1)&&($f(ah*Y)<0.025974001735448837))){continue;
}($1=this.Sized(P,ah,Y,af,ae.aspect),(a=$1[0]),(ag=$1[1]));
this.Weigh(W,P,a,ag,Y,ac,ai,ae.aspect);
}
}
}}
this.Best(W,ac,ab);
}
}
Hang(a,ag,ae,aj,f,l){let $1;{let ac=ae.Box(aj.at,_3n,aj.size);
if((!this.placed||(this.aspect !==ae.aspect))){let W=[];
this.Weigh(W,null,a,ag,1,ac,f,ae.aspect);
if((W.length===0)){return null;
}this.Best(W,ac,null);
(this.aspect=ae.aspect);
}
let ak=this.Keep(new _l().$new(this.x.At(a,ac.x,ac.w),this.y.At(ag,ac.y,ac.h)),a,ag,ac,f,ae.aspect);
(this.pos=(this.placed?_2n(this.pos,ak,$f(1 - _2c($f((-5)*l)))):ak));
(this.placed=true);
let e=this.Keep(this.pos,a,ag,ac,f,ae.aspect);
return($1=new _n(),($1.x=e.x),($1.y=e.y),($1.w=a),($1.h=ag),($1.ahead=ac.ahead),($1.far=ac.far),($1.much=1),$1);
}
}
Keep(ak,a,ag,ac,ai,V){let $1,$2,$3;{let al=_2g(0,$f($f($f(V*0.5)- 0.03999999910593033)- a));
let am=_2g(0,$f(0.46000000834465027 - ag));
let an=($1=new _n(),($1.x=_28(ak.x,(-al),al)),($1.y=_28(ak.y,(-am),am)),($1.w=a),($1.h=ag),$1);
if((_3e(an,ai)<=0)){return new _l().$new(an.x,an.y);
}this.Rooms(a,ag,ac,ai,V,an);
let X=Infinity;
let F=new _l().$new(an.x,an.y);
for(let ao of this.xs){{for(let ap of this.ys){{let aq=_3e(($2=new _n(),($2.x=ao),($2.y=ap),($2.w=a),($2.h=ag),$2),ai);
let aa=$f($f($f(aq*4000)+((aq>0)?60:0))+ new _l().$new($f(ao - an.x),$f(ap - an.y)).magnitude);
if((aa<X)){($3=[aa,new _l().$new(ao,ap)],(X=$3[0]),(F=$3[1]));
}}
}
}}
return F;
}
}
PlaceLine(ad,af,ae,aj,f,u,l,ab){let $1,$2,$3;{let a,ag,ar;(this.head=((this.placed&&(_30(aj.at,this.head).magnitude<1))?_2v(this.head,aj.at,$f(1 - _2c($f((-9)*l)))):aj.at));
let ac=ae.Box(this.head,_3n,aj.size);
let ai=f;
let as_=$copy(ae.Box(aj.at,_3m,$f(aj.size*1.1200000047683716)));
(as_.much=3);
if(as_.In(ae.aspect)){ai.push($copy(as_));
}let ah=_36(ac.far,ae.tall,u);
if((((this.block==null)||(this.aspect !==ae.aspect))||(this.size !==u))){this.Choose(ad,af,ae,ac,ai,ah,ab);
}($1=[u,ae.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,ah,this.share,af,ae.aspect),(a=$2[0]),(ag=$2[1]),(ar=$2[2]));
(this.em=ar);
let ak=this.Keep(new _l().$new(this.x.At(a,ac.x,ac.w),this.y.At(ag,ac.y,ac.h)),a,ag,ac,ai,ae.aspect);
if(!this.placed){(this.pos=ak);
}(this.placed=true);
let at=((_2r(ak,this.pos).magnitude<0.029999999329447746)?ak:_2n(this.pos,ak,$f(1 - _2c($f((-14)*l)))));
(this.pos=this.Keep(at,a,ag,ac,ai,ae.aspect));
return($3=new _n(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=a),($3.h=ag),($3.ahead=ac.ahead),($3.far=ac.far),($3.much=1),$3);
}
}
Rooms(a,ag,ac,ai,V,ay){let $1;{let au;const av=(T)=>{{this.xs.push(_28(T,(-al),al));
return;
}
};
const aw=(T)=>{{this.ys.push(_28(T,(-am),am));
return;
}
};
const ax=(P)=>{{{let Z=(-1);
for(;(Z<2);(Z=(Z + 2|0))){av($f(P.x + $f($f(Z)*$f($f(P.w + a)+ 0.012000000104308128))));
aw($f(P.y + $f($f(Z)*$f($f(P.h + ag)+ 0.012000000104308128))));
}
}
return;
}
};
let al=$f($f($f(V*0.5)- 0.03999999910593033)- a);
let am=$f(0.46000000834465027 - ag);
(this.xs.length=0);
(this.ys.length=0);
if(((al<0)||(am<0))){return;
}ax(ac);
av(ac.x);
aw($f(ac.y - $f(0.6000000238418579*ac.h)));
aw(ac.y);
aw($f(ac.y + $f(0.5*ac.h)));
for(let P of ai){{ax(P);
}}
if(($1=ay,($1 !=null&&((au=$1),true)))){av(au.x);
aw(au.y);
}
{let Y=(-2);
for(;(Y<3);(Y=(Y + 1|0))){av($f($f($f(Y)*0.5)*al));
aw($f($f($f(Y)*0.5)*am));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(P,ah,Y,af,V){{let ar=$f(_2g(_2i($f(ah*Y),$f($f($f(V - 0.07999999821186066)/ $f(P.wide + $f(2*this.hem)))*af)),0.026000000536441803)/ af);
return [$f($f($f(P.wide*0.5)+ this.hem)*ar),$f($f($f(P.High*0.5)+ this.hem)*ar),ar];
}
}
Weigh(W,P,a,ag,Y,ac,ai,V){let $1;{this.Rooms(a,ag,ac,ai,V,null);
for(let ao of this.xs){{for(let ap of this.ys){{let e=($1=new _n(),($1.x=ao),($1.y=ap),($1.w=a),($1.h=ag),($1.ahead=ac.ahead),($1.far=ac.far),$1);
let aq=_3e(e,ai);
let Z=(($f(ao - a)>=$f(ac.x + ac.w))?1:(($f(ao + a)<=$f(ac.x - ac.w))?(-1):0));
let y=($f(ap + ag)<=$f(ac.y - $f(ac.h*0.5)));
let an=(ac.far<1.7000000476837158);
let aa=$f($f($f($f($f($f($f($f($f($f($f(aq*4000)+((aq>0)?60:0))+ $f(e.Apart(ac)*7))+ $f(_2g(0,$f($f(2*a)- $f(V*0.6200000047683716)))*1.5))+((P==null)?0:$f($f($f(_2h(0,(P.lines - 3|0)))*0.11999999731779099)+ $f(P.uneven*0.30000001192092896))))+ $f($f(1 - Y)*3))+((Z !==0)?$f(_25($f(ap - ac.y))*0.800000011920929):(y?0.1599999964237213:0.10000000149011612)))+(((an&&(Z===0))&&!y)?6:0))+(((an&&(Z !==0))&&($f(ap - ag)>ac.y))?2:0))-(((Z !==0)&&(((ac.x>0)?(-1):1)===Z))?0.05000000074505806:0))+ $f(_25(ao)*0.05000000074505806));
W.push([aa,e,P,Y,Z]);
}
}
}}
}
}
}
class _t{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _t();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(aA,P,az){{return((this.s !==0)?$f(P + $f($f(this.s)*$f($f(az + aA)+ this.gap))):$f(P + $f(this.gap*az)));
}
}
}
class _u{
constructor(){this.ahead=new _m();this.aspect=0;this.eye=new _m();this.right=new _m();this.tall=0;this.up=new _m();}
$copy(){const o=new _u();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(e,aA,u){let $1,$2,$3;{let aB=_30(e,this.eye);
let aC=_2u(aB,this.ahead);
let s=_2u(aB,this.right);
let S=_2u(aB,this.up);
let Y=$f(u / $f($f(2*this.tall)*_2g($f(aC - 0.09000000357627869),0.10000000149011612)));
let P=($1=new _n(),($1.w=$f(aA.x*Y)),($1.h=$f(aA.y*Y)),($1.ahead=aC),($1.far=aB.magnitude),($1.much=1),$1);
if((aC>0.11999999731779099)){($2=[$f(s / $f($f(aC*2)*this.tall)),$f(S / $f($f(aC*2)*this.tall))],(P.x=$2[0]),(P.y=$2[1]));
}else{($3=[((s<0)?(-9):9),_28($f(S / $f($f(_2g(_25(s),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(P.x=$3[0]),(P.y=$3[1]));
}return P;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(aD,aE,aF,H,aG,V){let $1;{($1=[aD,aE,aF,H,aG,V],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _v(e,aH,aJ){{let A=new _l().$new($f(e.x - aH.x),$f(e.z - aH.z));
let aI=_26(A.x,A.y);
let X=$f(A.magnitude + 0.03999999910593033);
{let Y=0;
for(;(Y<2);(Y=(Y + 1|0))){for(let Q of _3g){{let ac=_2o(new _l().$new(_2k($f(aI + Q)),_2b($f(aI + Q))),((Y===0)?0.44999998807907104:0.30000001192092896));
if((((_2p(A,ac).magnitude>X)&&aJ($f(e.x + $f(ac.x*0.5)),$f(e.z + $f(ac.y*0.5))))&&aJ($f(e.x + ac.x),$f(e.z + ac.y)))){return ac;
}}
}
}}
return null;
}
}
function _w(e,aL,aM,aH){{let I=new _l().$new($f(aH.x - e.x),$f(aH.z - e.z));
let aK=I.magnitude;
if(((((aK>2.3499999046325684)||(_25($f(aH.y - e.y))>1.600000023841858))||(_2m(I,aL)<=0))||(_25($f($f(I.x*aL.y)- $f(I.y*aL.x)))>=0.8999999761581421))){return 1;
}return _2a($f($f($f(aK - 1.2000000476837158)- $f(aM*0.029999999329447746))/ 0.5499999523162842));
}
}
function _x(aV,au,aT,aO){let $2,$3,$4;{const aN=()=>{let $1;{return $f(au.syllable*$f(1 + $f(au.spread*$f($f(2*aO(($1=aP,(aP=($1 + 1|0)),$1)))- 1))));
}
};
let aQ=[];
let aR=au.before;
let aP=0;
{let Y=0;
for(;(Y<$i(au.lead));(Y=(Y + 1|0))){let aS=aN();
aQ.push(($2=new _6(),($2.at=aR),($2.seconds=aS),($2.pitch=aT),($2.loud=$f(au.loud*0.5)),$2));
(aR=$f(aR + aS));
}
}
if((au.lead>0)){(aR=$f(aR + au.leadGap));
}let aU=_10(aV);
let aW=0;
{let aX=0;
for(;(aX<aU.length);(aX=(aX + 1|0))){let aY,aZ;($3=$at(aU,aX),(aY=$3[0]),(aZ=$3[1]));
let ba=0;
for(let a of aY){{(ba=(ba + _12(a)|0));
}}
let e=0;
{let bb=0;
for(;(bb<aY.length);(bb=(bb + 1|0))){let bc=_12($at(aY,bb));
let bd=_11($at(aY,bb));
let be=((bc===1)&&_y($at(aY,bb)));
{let Y=0;
for(;(Y<bc);(Y=(Y + 1|0)),(e=(e + 1|0))){let aS=aN();
let bf=((au.stress==="first")?(Y===0):((au.stress==="last")?(Y===(bc - 1|0)):false));
let bg=((ba - 1|0)- e|0);
let bh=aT;
if((aZ&&(bg<2))){(bh=$f(bh + $f($f(au.question*$f((2 - bg|0)))/ 2)));
}else{if((!aZ&&(bg<3))){(bh=$f(bh + $f($f(au.fall*$f((3 - bg|0)))/ 3)));
}}let bi=$f($f(au.loud*((bf||(au.stress==="even"))?1:0.75))*((Math.imul(e,2)>=ba)?au.second:1));
aQ.push(($4=new _6(),($4.at=aR),($4.seconds=aS),($4.pitch=bh),($4.loud=bi),($4.stressed=bf),($4.small=be),($4.ends=(bg===0)),($4.word=aW),($4.sentence=aX),($4.onset=$at(bd,Y)[0]),($4.vowel=$at(bd,Y)[1]),$4));
(aR=$f(aR + aS));
}
}
(aW=(aW + 1|0));
if((bb<(aY.length - 1|0))){(aR=$f(aR + au.wordGap));
if(_1l($at(aY,bb))){(aR=$f(aR + au.afterNumber));
}}
}
}
if((aX<(aU.length - 1|0))){(aR=$f(aR + au.sentenceGap));
}}
}
return aQ;
}
}
function _y(bj){{return Murmur_smallWords.has($trim($lower(bj),[46,44,63,33,59,58,39]));
}
}
function _z(aQ){{return((aQ.length===0)?0:$at(aQ,(aQ.length - 1|0)).End);
}
}
function _10(bk){{let W=[];
let aV=[];
for(let bl of bk.split($char(32))){{if((bl.length===0)){continue;
}if((_12(bl)>0)){aV.push(bl);
}let bm=$code(bl,(bl.length - 1|0));
if((((bm===46)||(bm===63))||(bm===33))){if((aV.length>0)){W.push([aV,(bm===63)]);
}(aV=[]);
}
}
}
if((aV.length>0)){W.push([aV,false]);
}return W;
}
}
function _11(bj){{let W=[];
for(let bn of $lower(bj).split($char(45))){{let ak=_12(bn);
let A=W.length;
let bo=32;
let bp=32;
for(let bq of $chars(bn)){{if(!$letter(bq)){continue;
}if(("aeiouy".indexOf($char(bq))<0)){(bo=bq);
}else{if(("aeiouy".indexOf($char(bp))<0)){if(((W.length - A|0)<ak)){W.push([bo,bq]);
}(bo=32);
}
}(bp=bq);
}
}
{while((((W.length - A|0)<ak))){W.push([bo,101]);
}}
}
}
return W;
}
}
function _12(bj){{let aP=0;
for(let bn of $lower(bj).split($char(45))){{let br=0;
let bs=0;
let bt=false;
for(let bq of $chars(bn)){{if(!$letter(bq)){continue;
}(bs=(bs + 1|0));
let T=("aeiouy".indexOf($char(bq))>=0);
if((T&&!bt)){(br=(br + 1|0));
}(bt=T);
}
}
if((bs===0)){continue;
}let bu=$text($chars(bn).filter((v)=>$letter(v)));
if((((br>1)&&bu.endsWith("e"))&&!bu.endsWith("le"))){(br=(br - 1|0));
}(aP=(aP + Math.max(1,br)|0));
}
}
return aP;
}
}
function _13(af,bv){{return $f($f(4*af)/ bv);
}
}
function _14(bw){{let aP=new _1();
if(!bw){return aP;
}let o=new _0();
(aP.walkPace=o.walkPace);
(aP.runTimesAsFast=o.runTimesAsFast);
(aP.startsIn=o.startsIn);
(aP.stopsIn=o.stopsIn);
(aP.turnsRoundIn=o.turnsRoundIn);
(aP.jumpSpeed=_13(o.jumpHigh,o.jumpHangs));
(aP.fallsBy=_15(o.jumpHigh,o.jumpHangs));
(aP.jumpLateBy=o.jumpLateBy);
(aP.jumpEarlyBy=o.jumpEarlyBy);
(aP.steersInAir=o.steersInAir);
(aP.keepsToGround=o.keepsToGround);
(aP.stepUp=o.stepUp);
(aP.slidesByStepsAt=o.slidesByStepsAt);
(aP.stepsEaseIn=o.stepsEaseIn);
(aP.hoistsUp=o.hoistsUp);
(aP.headBobs=o.headBobs);
(aP.headBobsRound=o.headBobsRound);
return aP;
}
}
function _15(af,bv){{return $f($f(8*af)/ $f(bv*bv));
}
}
function _16(aP,Z){{let bx=$f(Z.stroke*2.5999999046325684);
let by=$f(aP.headBobs*_25(_2k(bx)));
return((aP.headBobsRound<=0)?by:_2f(by,$f($f($f(aP.headBobs*Z.moving)*0.5)*$f(1 - _2b($f(2*bx)))),aP.headBobsRound));
}
}
function _17(aP,Z,bz,aZ,bC,l){{(Z.askedJump=(aZ?0:$f(Z.askedJump + l)));
(Z.offGround=(bz?0:$f(Z.offGround + l)));
if(bz){(Z.leapt=false);
}let bA=(bz||(((aP.jumpLateBy>0)&&!Z.leapt)&&(Z.offGround<=aP.jumpLateBy)));
let bB=(aZ||((aP.jumpEarlyBy>0)&&(Z.askedJump<=aP.jumpEarlyBy)));
if(((!bA||!bB)||(bC>=0.5))){return false;
}(Z.leapt=true);
(Z.askedJump=1000);
(Z.jumpedFrom=Z.at);
(Z.jumpTop=Z.at.y);
return true;
}
}
function _18(Z,g,bD,l){{(Z.stroke=_1e(Z.stroke,g,Z.swimming));
(Z.moving=_1h(Z.moving,bD,l));
}
}
function _19(aP,aM,G,l){{let bE=aM.magnitude;
let bF=G.magnitude;
let bG=((bF<$f(bE*0.5))?aP.stopsIn:((bE<0.009999999776482582)?aP.startsIn:_2f(aP.startsIn,aP.turnsRoundIn,$f($f(1 - $f(_2u(aM,G)/ _2g($f(bE*bF),9.999999974752427E-07)))*0.5))));
if((bG<=0)){return G;
}return _2w(aM,G,$f($f($f(aP.walkPace*aP.runTimesAsFast)/ bG)*l));
}
}
function _1a(aP,bH,bI){{return(bH?$f(aP.runTimesAsFast*(bI?aP.runLadenShare:1)):1);
}
}
function _1b(aP,Z,bK,bL,bM,l){{let bJ=_1f(Z.swimming,bK.hauls,bL,bK.strokesHard,bM,bK.wearySlows,bK.weary,aP.walkPace,_1a(aP,bK.runs,bK.laden),bK.going,bK.crouches,aP.wadePace,bK.depth);
let G=_2y(bK.heading,bJ);
if(!Z.inAir){(Z.pace=_19(aP,Z.pace,G,l));
(Z.fly=_2z(Z.pace,bK.pushed));
}
else{if(((aP.steersInAir>0)&&(bK.heading.sqrMagnitude>0.009999999776482582))){(Z.fly=_2w(Z.fly,G,$f(aP.steersInAir*l)));
}(Z.pace=Z.fly);
}
return _2y(Z.fly,l);
}
}
function _1c(s){{(s=_2a(s));
return $f($f(s*s)*$f(3 - $f(2*s)));
}
}
function _1d(T){{return new _m().$new_Single_Single_Single(T.x,0,T.z);
}
}
function _1e(bN,g,bO){{return $f(bN + $f(g.magnitude*(bO?0.8999999761581421:0.75)));
}
}
function _1f(bO,bP,bQ,bR,bM,bS,bT,bU,bV,bW,aM,bX,bC){{return $f(bP*(bO?$f($f(bQ*(bR?bM:1))*$f(1 - $f(bS*bT))):_2f($f($f($f(bU*bV)*bW)*aM),bX,_2e(0.15000000596046448,1.100000023841858,bC))));
}
}
function _1g(B,l,ac,b){{return _2g($f(B - $f(ac*l)),(-b));
}
}
function _1h(bY,bD,l){{return _2f(bY,_2a(bD.magnitude),$f(1 - _2c($f((-l)/ 0.25))));
}
}
function _1i(e,g,bZ,cc,cf,k){{let A=new _l().$new($f(e.x - bZ.x),$f(e.z - bZ.z));
let ac=new _l().$new(g.x,g.z);
let ca=A.magnitude;
let cb=ac.sqrMagnitude;
if((((cc<=0)||(cb<1.000000013351432E-10))||(_2m(A,ac)>=0))){return g;
}let cd=_2a($f((-_2m(A,ac))/ cb));
let X=_2p(A,_2o(ac,cd)).magnitude;
let ce=_2i(cc,$f(ca + cf));
if((X>=$f(ce - 9.999999747378752E-06))){return g;
}(k.met=true);
let aI=((ca>9.999999747378752E-05)?_2s(A,ca):_2q(ac.normalized));
let cg=new _l().$new(aI.y,(-aI.x));
let aM=ac.magnitude;
let ch=_2m(ac,cg);
if(((k.side===0)||(!k.turned&&(_25(ch)>$f(0.30000001192092896*aM))))){(k.side=((ch<0)?(-1):1));
}if(($f(ch*$f(k.side))<$f(0.800000011920929*aM))){(ch=$f($f(0.800000011920929*aM)*$f(k.side)));
}let I=_2p(A,_2o(cg,ch));
if((I.magnitude<ce)){(I=_2o(I.normalized,ce));
}let ci=_2r(I,A);
let b=_2g(aM,((ca<cc)?cf:0));
if((ci.magnitude>b)){(ci=_2o(ci.normalized,b));
}return new _m().$new_Single_Single_Single(ci.x,g.y,ci.y);
}
}
function _1j(cj){{return $f(0.46000000834465027*_2a($f(2 - cj)));
}
}
function _1k(H,cj){{let ck=_2l(_2g(0,$f(0.5625 - $f(H*H))));
let cl=$f(0.5600000023841858*_2i(1,$f(ck / 0.75)));
return((cj<=1)?_2f($f($f(ck + 0.11999999731779099)+ 0.03999999910593033),cl,cj):$f(cl*_2g(0,$f(2 - cj))));
}
}
function _1l(bj){{let a=$lower($trim(bj,[46,44,63,33,59,58]));
for(let bn of a.split($char(45))){{if(((bn.length>0)&&((((_3h.indexOf(bn)>0)||(_3i.indexOf(bn)>1))||(bn==="hundred"))||(bn==="thousand")))){return true;
}}}
return false;
}
}
function _1m(cn,co){let $1;{let F=(-1);
let cm=0;
{let d=0;
for(;(d<cn.canopies.length);(d=(d + 1|0))){let bq=$at(cn.canopies,d);
if(($at(bq,1)<($at(co,1)+ 1))){continue;
}let cp=_1n(((1.25 -(_1u(($at(bq,0)- $at(co,0)),($at(bq,2)- $at(co,2)))/ $at(bq,3)))/ 0.65));
if((cp>cm)){($1=[d,cp],(F=$1[0]),(cm=$1[1]));
}}
}
return [F,cm];
}
}
function _1n(T){{return Math.max(0,Math.min(1,T));
}
}
function _1o(k,Q,P,cq,cr){let $1;{let r=k.Inside(Q);
let q=k.Inside(P);
($1=[0,1],(cq.v=$1[0]),(cr.v=$1[1]));
{let d=0;
for(;(d<3);(d=(d + 1|0))){let cs=((d===1)?(-0.3):(-$at(k.size,d)));
let ct=$at(k.size,d);
let aB=($at(q,d)- $at(r,d));
if((Math.abs(aB)<1E-06)){if((($at(r,d)<cs)||($at(r,d)>ct))){return false;
}continue;
}
let Z=((cs - $at(r,d))/ aB);
let aR=((ct - $at(r,d))/ aB);
(cq.v=Math.max(cq.v,Math.min(Z,aR)));
(cr.v=Math.min(cr.v,Math.max(Z,aR)));
}
}
return(cq.v<cr.v);
}
}
function _1p(cu){{return(16000*Math.pow(0.02812499925494194,cu));
}
}
function _1q(k,r){{let F=9;
for(let aB of k.doors){{(F=Math.min(F,_1t(aB,r)));
}}
return F;
}
}
function _1r(cn,co,e){let $1,$2,$3;{let cv=0;
for(let k of cn.rooms){{let cq,cr;if(!($3=_1o(k,co,e,($1={v:null}),($2={v:null})),(cq=$1.v),(cr=$2.v),$3)){continue;
}for(let aR of [cq,cr]){{if(((aR<=0)||(aR>=1))){continue;
}let cw=_1q(k,[($at(co,0)+(($at(e,0)- $at(co,0))*aR)),($at(co,1)+(($at(e,1)- $at(co,1))*aR)),($at(co,2)+(($at(e,2)- $at(co,2))*aR))]);
if(k.Holds(co)){(cw=Math.min(cw,_1q(k,co)));
}(cv=(cv +(0.35 +(0.65*_1n(((cw - 0.8)/ 2.6))))));
}
}
if(((cv*0.75)>=1)){return 1;
}}
}
return(cv*0.75);
}
}
function _1s(an,aK,aB,cy){{if((aB>=aK)){return 0;
}let cx=_1n(((aB -(aK*0.6))/(aK*0.4)));
return(((aB<=an)?1:Math.pow((an / aB),cy))*(1 -((cx*cx)*(3 -(2*cx)))));
}
}
function _1t(Q,P){{return Math.sqrt((((($at(Q,0)- $at(P,0))*($at(Q,0)- $at(P,0)))+(($at(Q,1)- $at(P,1))*($at(Q,1)- $at(P,1))))+(($at(Q,2)- $at(P,2))*($at(Q,2)- $at(P,2)))));
}
}
function _1u(s,t){{return Math.sqrt(((s*s)+(t*t)));
}
}
function _1v(cu){{return Math.pow(10,(((-12)*cu)/ 20));
}
}
function _1w(cB,cn,co,bE){let $7,$8,$9;{let cz,cm;const cA=(d,cD,cE,cp)=>{let $1,$2,$3,$4,$5,$6;{let Z=$at(cB.sounds,d);
let cc=(Z.place==="round");
let cC=(cc||(Z.place==="canopy"));
let e=(cc?co:_20(cB,Z,cD,(cE??new _i()),co,cz,cn));
if((e==null)){return;
}let bi=((((Z.level*cp)*((($1=cE)==null?null:$1.loud)??1))*(cC?(cc?1:cm):_1s(Z.near,Z.far,_1t(e,co),Z.steep)))*(Z.wind?_24(bE.clock):1));
if((bi<0.004)){return;
}let cu=(cC?(cF?0.75:0):_1r(cn,co,e));
let cG=(((!cF&&(cz>=0))&&!cC)&&(_1u(($at(e,0)- $at($at(cn.canopies,cz),0)),($at(e,2)- $at($at(cn.canopies,cz),2)))<$at($at(cn.canopies,cz),3)));
(bi=(bi*(_1v(cu)*(cG?(1 +(0.25*cm)):1))));
if((bi<0.004)){return;
}let cH=(cC?0:(cF?0.12:(0.06 +((cG?0.3:0.1)*cm))));
W.push(($2=new _j(),($2.sound=d),($2.spot=cD),($2.k=((($3=cE)==null?null:$3.k)??0n)),($2.stroke=(cE !=null)),($2.clip=Z.clip),($2.at=e),($2.loud=bi),($2.dull=cu),($2.wet=cH),($2.start=((($4=cE)==null?null:$4.start)??0)),($2.pitch=((($5=cE)==null?null:$5.pitch)??1)),($2.take=((($6=cE)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_1m(cn,co),(cz=$7[0]),(cm=$7[1]));
let cF=$list(cn.rooms).some((v)=>((k)=>{{return k.Holds(co);
}
})(v));
let W=[];
{let d=0;
for(;(d<cB.sounds.length);(d=(d + 1|0))){let Z=$at(cB.sounds,d);
if((Z.walks !=null)){continue;
}let cI=cB.clips.get(Z.clip);
if(!Number.isNaN(Z.when)){let J;let cJ=(($8=bE.evening,($8 !=null&&((J=$8),true)))?(J - Z.when):(-Infinity));
if(((cJ>(-0.25))&&(cJ<$at($at(cI.takes,0),1)))){cA(d,0,($9=new _i(),($9.k=BigInt(bE.jumps)),($9.start=(bE.clock - cJ)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let cD=0;
for(;(cD<Z.Spots);(cD=(cD + 1|0))){if(cI.Loops){cA(d,cD,null,(_21(Z.hours,bE.hour)*((Z.wet !=null)?($at(Z.wet,0)+(($at(Z.wet,1)- $at(Z.wet,0))*bE.wet)):1)));
continue;
}
let cK=($most($list(cI.takes),((aR)=>{{return $at(aR,1);
}
}))*1.3);
for(let Y of _22(cB,d,cD,(bE.clock - cK),(bE.clock + 0.25),bE)){{if(((Y.start +($at($at(cI.takes,Y.take),1)/ Y.pitch))>bE.clock)){cA(d,cD,Y,1);
}}}
}
}
}
}
return $list($list($then($order(W,((T)=>{{return T.loud;
}
}),-1),((T)=>{{return T.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _1x(cL,Q,P,cM){{{let ag=(((((((Math.imul((cL>>>0),374761393)>>>0)^(Math.imul((Q>>>0),668265263)>>>0))>>>0)^(Math.imul((P>>>0),1274126177)>>>0))>>>0)^(Math.imul((cM>>>0),1103515245)>>>0))>>>0);
(ag=(Math.imul(((ag ^(ag>>>15))>>>0),2246822519)>>>0));
(ag=(Math.imul(((ag ^(ag>>>13))>>>0),3266489917)>>>0));
return(((ag ^(ag>>>16))>>>0)/ 4294967296);
}
}
}
function _1y(ad,r){let $1;{let F=$at(ad,0);
let X=Infinity;
{let d=1;
for(;(d<ad.length);(d=(d + 1|0))){let Q=$at(ad,(d - 1|0));
let P=$at(ad,d);
let s=($at(P,0)- $at(Q,0));
let S=($at(P,1)- $at(Q,1));
let t=($at(P,2)- $at(Q,2));
let cN=((s*s)+(t*t));
let aR=_1n((((($at(r,0)- $at(Q,0))*s)+(($at(r,2)- $at(Q,2))*t))/((cN===0)?1:cN)));
let q=[($at(Q,0)+(s*aR)),($at(Q,1)+(S*aR)),($at(Q,2)+(t*aR))];
let cO=_1t(q,r);
if((cO<X)){($1=[q,cO],(F=$1[0]),(X=$1[1]));
}}
}
return F;
}
}
function _1z(ad,r){{return _1t(_1y(ad,r),r);
}
}
function _20(cB,Z,cD,bN,co,cz,cn){{if((Z.at !=null)){return $at(Z.at,cD);
}if((Z.line !=null)){return _1y(Z.line,co);
}if((Z.paths !=null)){let Q=$at($at(Z.paths,cD),0);
let P=$at($at(Z.paths,cD),1);
return [($at(Q,0)+(($at(P,0)- $at(Q,0))*bN.along)),($at(Q,1)+(($at(P,1)- $at(Q,1))*bN.along)),($at(Q,2)+(($at(P,2)- $at(Q,2))*bN.along))];
}
if((cz<0)){return null;
}let bq=$at(cn.canopies,cz);
if((Z.place !=="rim")){return [($at(bq,0)+(($at(co,0)- $at(bq,0))*0.6)),$at(bq,1),($at(bq,2)+(($at(co,2)- $at(bq,2))*0.6))];
}let aL=(Math.atan2(($at(co,2)- $at(bq,2)),($at(co,0)- $at(bq,0)))+(2.4*(_23(cB.seed,BigInt(cz),bN.k,9)- 0.5)));
return [($at(bq,0)+(Math.cos(aL)*$at(bq,3))),($at(co,1)- 1.4),($at(bq,2)+(Math.sin(aL)*$at(bq,3)))];
}
}
function _21(cP,cQ){{if((cP==null)){return 1;
}let ag=(((cQ % 24)+ 24)% 24);
{let d=0;
for(;(d<cP.length);(d=(d + 1|0))){let Q=$at(cP,d);
let P=$at(cP,$rem((d + 1|0),cP.length));
let cK=((($at(P,0)- $at(Q,0))+ 24)% 24);
let J=(((ag - $at(Q,0))+ 24)% 24);
if((cK===0)){(cK=24);
}if((J<=cK)){return($at(Q,1)+((($at(P,1)- $at(Q,1))*J)/ cK));
}}
}
return 0;
}
}
function _22(cB,d,cD,A,I,bE){let $1,$2;{let Z=$at(cB.sounds,d);
let cR=[];
let as_=BigInt((Math.imul(d,97)+ cD|0));
let cS=(($1=Z.paths)==null?null:$at($1,cD));
let aC=((cS !=null)?(_1t($at(cS,0),$at(cS,1))/ Z.pace):((Z.bout !=null)?$at(Z.bout,0):0));
let cc=((aC>0)?(aC +((Z.rests>=0)?Z.rests:$at(Z.bout,1))):0);
let cp=((_21(Z.hours,bE.hour)*((Z.wet !=null)?($at(Z.wet,0)+(($at(Z.wet,1)- $at(Z.wet,0))*bE.wet)):1))*(Z.stirred?bE.stirred:1));
let aA=(cB.clips.get(Z.clip).takes.length>>1);
let cT=((Z.pitch !=null)?$at(Z.pitch,0):0.95);
let af=((Z.pitch !=null)?$at(Z.pitch,1):1.06);
{let Y=$l($dl(Math.floor((A / Z.every)))- 1n);
for(;((Number(Y)*Z.every)<=I);(Y=$l(Y + 1n))){let cU=((Number(Y)+(Z.loose*_23(cB.seed,as_,Y,1)))*Z.every);
if(((cU<A)||(cU>I))){continue;
}let cb=0;
let cV=_23(cB.seed,as_,Y,2);
if((cc>0)){let cW=(cU +(cc*_23(cB.seed,as_,0n,3)));
let cX=$dl(Math.floor((cW / cc)));
(cb=((cW -(Number(cX)*cc))/ aC));
if((cb>1)){continue;
}if((_23(cB.seed,as_,cX,4)<0.5)){(cb=(1 - cb));
}(cV=_23(cB.seed,as_,cX,5));
}
if((cV>=cp)){continue;
}cR.push(($2=new _i(),($2.spot=cD),($2.k=Y),($2.start=cU),($2.along=cb),($2.take=((aA>0)?(Math.imul(Number(BigInt.asIntN(32,(Y&1n))),aA)+ $i(Math.floor((_23(cB.seed,as_,Y,6)*aA)))|0):0)),($2.pitch=(cT +((af - cT)*_23(cB.seed,as_,Y,7)))),($2.loud=(0.72 +(0.28*_23(cB.seed,as_,Y,8)))),$2));
}
}
return cR;
}
}
function _23(cL,Q,P,cM){{return _1x(cL,Number(BigInt.asIntN(32,Q)),Number(BigInt.asIntN(32,P)),cM);
}
}
function _24(cY){{return((0.62 +(0.24*Math.sin(((cY*0.19)+(1.7*Math.sin((cY*0.037)))))))+(0.14*Math.sin(((cY*0.43)+ 2))));
}
}
function _25(o){{return Math.abs(o);
}
}
function _26(S,s){{return $f(Math.atan2(S,s));
}
}
function _27(o){{return $f(Math.ceil(o));
}
}
function _28(cZ,da,db){{if((cZ<da)){(cZ=da);
}else{if((cZ>db)){(cZ=db);
}}return cZ;
}
}
function _29(cZ,da,db){{if((cZ<da)){(cZ=da);
}else{if((cZ>db)){(cZ=db);
}}return cZ;
}
}
function _2a(cZ){{if((cZ<0)){return 0;
}if((cZ>1)){return 1;
}return cZ;
}
}
function _2b(o){{return $f(Math.cos(o));
}
}
function _2c(dc){{return $f(Math.exp(dc));
}
}
function _2d(cZ){{return((cZ<=0.040449999272823334)?$f(cZ / 12.920000076293945):_2j($f($f(cZ + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _2e(Q,P,cZ){{return((Q !==P)?_2a($f($f(cZ - Q)/ $f(P - Q))):0);
}
}
function _2f(Q,P,aR){{return $f(Q + $f($f(P - Q)*_2a(aR)));
}
}
function _2g(Q,P){{return((Q>P)?Q:P);
}
}
function _2h(Q,P){{return((Q>P)?Q:P);
}
}
function _2i(Q,P){{return((Q<P)?Q:P);
}
}
function _2j(o,r){{return $f(Math.pow(o,r));
}
}
function _2k(o){{return $f(Math.sin(o));
}
}
function _2l(o){{return $f(Math.sqrt(o));
}
}
function _2m(dd,de){{return $f($f(dd.x*de.x)+ $f(dd.y*de.y));
}
}
function _2n(Q,P,aR){{(aR=_2a(aR));
return new _l().$new($f(Q.x + $f($f(P.x - Q.x)*aR)),$f(Q.y + $f($f(P.y - Q.y)*aR)));
}
}
function _2o(Q,aB){{return new _l().$new($f(Q.x*aB),$f(Q.y*aB));
}
}
function _2p(Q,P){{return new _l().$new($f(Q.x + P.x),$f(Q.y + P.y));
}
}
function _2q(Q){{return new _l().$new((-Q.x),(-Q.y));
}
}
function _2r(Q,P){{return new _l().$new($f(Q.x - P.x),$f(Q.y - P.y));
}
}
function _2s(Q,aB){{return new _l().$new($f(Q.x / aB),$f(Q.y / aB));
}
}
function _2t(){{return new _l().$new(0,0);
}
}
function _2u(dd,de){{return $f($f($f(dd.x*de.x)+ $f(dd.y*de.y))+ $f(dd.z*de.z));
}
}
function _2v(Q,P,aR){{(aR=_2a(aR));
return new _m().$new_Single_Single_Single($f(Q.x + $f($f(P.x - Q.x)*aR)),$f(Q.y + $f($f(P.y - Q.y)*aR)),$f(Q.z + $f($f(P.z - Q.z)*aR)));
}
}
function _2w(dg,df,dh){{let s=$f(df.x - dg.x);
let S=$f(df.y - dg.y);
let t=$f(df.z - dg.z);
let aK=$f($f($f(s*s)+ $f(S*S))+ $f(t*t));
if(((aK===0)||((dh>=0)&&(aK<=$f(dh*dh))))){return df;
}let di=$f(Math.sqrt(aK));
return new _m().$new_Single_Single_Single($f(dg.x + $f($f(s / di)*dh)),$f(dg.y + $f($f(S / di)*dh)),$f(dg.z + $f($f(t / di)*dh)));
}
}
function _2x(){{return new _m().$new_Single_Single_Single(0,(-1),0);
}
}
function _2y(Q,aB){{return new _m().$new_Single_Single_Single($f(Q.x*aB),$f(Q.y*aB),$f(Q.z*aB));
}
}
function _2z(Q,P){{return new _m().$new_Single_Single_Single($f(Q.x + P.x),$f(Q.y + P.y),$f(Q.z + P.z));
}
}
function _30(Q,P){{return new _m().$new_Single_Single_Single($f(Q.x - P.x),$f(Q.y - P.y),$f(Q.z - P.z));
}
}
function _31(Q,aB){{return new _m().$new_Single_Single_Single($f(Q.x / aB),$f(Q.y / aB),$f(Q.z / aB));
}
}
function _32(){{return new _m().$new_Single_Single_Single(0,1,0);
}
}
function _33(cb,dk){{let cs=0;
let ct=(cb.length - 1|0);
{while((((ct - cs|0)>1))){let dj=((cs + ct|0)/ 2|0);
if(($at(cb,dj)<=dk)){(cs=dj);
}else{(ct=dj);
}}
}
let aS=$f($at(cb,ct)- $at(cb,cs));
return [cs,((aS>9.999999747378752E-06)?$f($f(dk - $at(cb,cs))/ aS):0)];
}
}
function _34(Q,P){{return $f($f(_2g(Q,P)+ 0.05000000074505806)/ $f(_2i(Q,P)+ 0.05000000074505806));
}
}
function _35(ad,dv){let $1,$2;{let dl=new _o();
let W=ad.words;
let dm=ad.wide;
let dn=ad.space;
let do_=(-dn);
for(let dp of dm){{(do_=$f(do_ + $f(dp + dn)));
}}
let s=0;
let dq=(-1);
let bj=0;
let dr=0;
let ds=0;
let dt=0;
{let d=0;
for(;(d<W.length);(d=(d + 1|0))){let du=((d>0)&&_38($at(W,(d - 1|0))));
if(du){(dr=(dr + 1|0));
}if((((dq<0)||($f($f(s + dn)+ $at(dm,d))>dv))||((du&&(s>$f(dv*0.44999998807907104)))&&(do_>$f(dv*0.30000001192092896))))){if(((dq>=0)&&du)){(ds=(ds + 1|0));
}(dq=(dq + 1|0));
dl.rows.push(0);
(s=(-dn));
(dt=0);
}
(s=$f(s + dn));
let dw=((_12($at(W,d))>0)?bj:_2h(0,(bj - 1|0)));
dl.parts.push(($1=new _r(),($1.row=dq),($1.word=dw),($1.from=s),($1.to=$f(s + $at(dm,d))),$1));
if((ad.advance==null)){(s=$f(s + $at(dm,d)));
}else{for(let bq of $chars($at(W,d))){{dl.letters.push(($2=new _p(),($2.c=bq),($2.x=s),($2.row=dq),($2.word=dw),($2.part=d),$2));
(s=$f(s + ad.advance(bq)));
}
}
}$put(dl.rows,dq,s);
(do_=$f(do_ - $f($at(dm,d)+ dn)));
(dt=(dt + 1|0));
if((_12($at(W,d))>0)){(bj=(bj + 1|0));
}}
}
(dl.lines=dl.rows.length);
for(let k of dl.rows){{(dl.wide=_2g(dl.wide,k));
}}
if((dl.lines>1)){(dl.uneven=$f($f(_2g(0,$f(0.550000011920929 - $f($back(dl.rows,1,$at)/ dl.wide)))+((dt<2)?0.30000001192092896:0))+(((dr>0)&&(ds===0))?0.25:0)));
}return dl;
}
}
function _36(dk,aG,u){{let Y=$at(_3j,_29(u,0,(_3j.length - 1|0)));
return _28($f($f(0.05999999865889549*Y)/ $f($f(2*_2g(dk,0.10000000149011612))*aG)),_2i($f(0.026000000536441803*Y),0.05000000074505806),0.05000000074505806);
}
}
function _37(dx,dy){{return _2g(0.004000000189989805,$f($f($f(dx + 0.05000000074505806)/ $at(_3k,_29(dy,0,(_3k.length - 1|0))))- 0.05000000074505806));
}
}
function _38(bj){let $1;{return($1=$back(bj,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _39(aV,dz){{return $f($f(dz + $f($f(aV.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _3a(bq){{return $f($f($f(0.2125999927520752*bq.linear.r)+ $f(0.7152000069618225*bq.linear.g))+ $f(0.0722000002861023*bq.linear.b));
}
}
function _3b(aY,dA){let $1;{let dp=($1=new _q(),($1.words=aY.split($char(32)).filter((v)=>v)),($1.space=$f(dA(32)*1.100000023841858)),($1.advance=dA),$1);
(dp.wide=$made(dp.words.length,()=>0));
{let d=0;
for(;(d<dp.words.length);(d=(d + 1|0))){for(let bq of $chars($at(dp.words,d))){{$put(dp.wide,d,$f($at(dp.wide,d)+ dA(bq)));
}}
}}
return dp;
}
}
function _3c(ad,b){{const cA=(dv)=>{{let P=_35(ad,dv);
if(((P.wide<=$f(_2g(b,dB)+ 9.999999747378752E-05))&&!W.some((v)=>((U)=>{{return((U.lines===P.lines)&&(_25($f(U.wide - P.wide))<0.0010000000474974513));
}
})(v)))){W.push(P);
}return;
}
};
let W=[];
let dB=0;
let cN=_35(ad,1000000).wide;
for(let dp of ad.wide){{(dB=_2g(dB,dp));
}}
for(let dC of _3l){{let dD=_2g(dB,_2i(dC,b));
cA($f(dD + 0.0010000000474974513));
cA($f(_2g(dB,_2i(dD,$f($f(cN / _27($f(cN / dD)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return W;
}
}
function _3d(aV,b,dA){{return _3c(_3b(aV,dA),b);
}
}
function _3e(Q,ai){{let Z=0;
for(let P of ai){{if(((_25($f(Q.x - P.x))<$f($f(Q.w + P.w)- 9.999999974752427E-07))&&(_25($f(Q.y - P.y))<$f($f(Q.h + P.h)- 9.999999974752427E-07)))){(Z=$f(Z + $f($f(Q.Over(P)*P.much)+ 9.999999974752427E-07)));
}}}
return Z;
}
}
function _3f(Q,a,P,az){let $1,$2,$3;{return(($f(Q - a)>=$f($f(P + az)- 9.999999747378752E-06))?($1=new _t(),($1.s=1),($1.gap=_2g(0,$f($f($f(Q - a)- P)- az))),$1):(($f(Q + a)<=$f($f(P - az)+ 9.999999747378752E-06))?($2=new _t(),($2.s=(-1)),($2.gap=_2g(0,$f($f($f(P - az)- Q)- a))),$2):($3=new _t(),($3.gap=$f($f(Q - P)/ az)),$3)));
}
}
let _3g=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _3h=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3i=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3j=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3k=[10.5,13,17];
let _3l=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3m=new _l().$new(0.10000000149011612,0.12999999523162842);
let _3n=new _l().$new(0.12999999523162842,0.17000000178813934);
let _3o=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_12,Beats:_x,Seconds:_z};
export const TownHearing$={Most:12,Salted:97,Luck:_1x,ShareAt:_21,Fall:_1s,Cutoff:_1p,CapOver:_1m,OffLine:_1z,Strokes:_22,Heard:_1w};
export const TownShape_Room$={make:(...a)=>new _d().$new(...a),fresh:()=>new _d()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3j;},get Contrast(){return _3k;},Several_String_Single_FuncOfCharSingle:_3d,Several_Line_Single:_3c,Lasts:_39,CapitalAt:_36,LightOf:_3a,Against:_34,Darkest:_37};
export const WordsLaid_Line$={fresh:()=>new _q()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3m;},get Skull(){return _3n;},fresh:()=>new _s()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _u().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _u()};
export const PersonTurns$={Soft:_1c};
export const FaceNear$={fresh:()=>new _4()};
export const SolidWalk$={FaceKept:_1k,fresh:()=>new _8()};
export const WalkedLine$={At:_33};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_w,GivesTo:_v};
export const Color$={fresh:()=>new _k()};
export const Vector3$={fresh:()=>new _m()};
export const OneBody$={Numbers:_14};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_1a,Strides:_1b,Moves:_18,Leaps:_17,Bobs:_16};
export const OwnWalk_Seen$={fresh:()=>new _7()};
export const SailorSums$={FallenBy:_1g};
export const TownStride$={Slope:55,make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const Vector2$={fresh:()=>new _l()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _b()};
export const TownShape$={fresh:()=>new _c()};
export const TownSounds$={fresh:()=>new _e()};
export const TownSounds_Clip$={fresh:()=>new _f()};
export const TownSounds_Sound$={fresh:()=>new _g()};
