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
constructor(){this.headBobs=0.019999999552965164;this.headBobsRound=0;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.runTimesAsFast=1.75;this.startsIn=0;this.steersInAir=0;this.stopsIn=0;this.turnsRoundIn=0;this.walkPace=3.200000047683716;}
}
class _1{
constructor(){this.deckPace=1.5;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.keepsToGround=0;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.startsIn=0;this.steersInAir=0;this.stopsIn=0;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _l();this.fly=new _l();this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _l();this.leapt=false;this.moving=0;this.offGround=0;this.pace=new _l();this.rise=0;this.stroke=0;this.swimming=false;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.at=new _l();this.size=0;this.turn=0;this.who=0;}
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
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _l();this.laden=false;this.pushed=new _l();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _7();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _8{
constructor(){this.before=new _l();this.stand=new $Table();this.stepped=false;this.wished=new _l();}
Given(c){let $1,$2;{let a;let b=0;
if(($2=this.stand.read(c,($1={v:null}),null),(a=$1.v),$2)){{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){(b=_2e(b,$at(a.room,d).given));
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
}let h=new _k().$new(g.x,g.z).magnitude;
let i=((this.stepped&&(h>9.999999747378752E-06))&&(new _k().$new($f(e.x - this.before.x),$f(e.z - this.before.z)).magnitude<$f(0.30000001192092896*new _k().$new(this.wished.x,this.wished.z).magnitude)));
let j=null;
for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((k.met&&i)){(k.stuck=$f(k.stuck + l));
if(((k.stuck>0.10000000149011612)&&!k.turned)){($1=[true,(-k.side|0),0],(k.turned=$1[0]),(k.side=$1[1]),(k.stuck=$1[2]));
}else{if((k.turned&&((j??(j=((m==null)||m(_2y(g,h)))))===true))){(k.given=_2g(2,$f(k.given + $f(l /((k.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!k.met){($2=[_2e(0,$f(k.given - $f(l / 1.2000000476837158))),0,(k.turned&&(k.given>0))],(k.given=$2[0]),(k.stuck=$2[1]),(k.turned=$2[2]));
}}(k.met=false);
}
}
}}
($3=[e,g,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let n=0;
for(;(n<2);(n=(n + 1|0))){for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((_23($f($at(a.at,d).y - e.y))>1.399999976158142)){continue;
}if((a.faces !=null)){let o=$at(a.faces,d);
(g=_1g(e,g,o.at,_1i($f($f(o.at.y - e.y)- p),k.given),$f(2*l),k));
}
(g=_1g(e,g,$at(a.at,d),_1h(k.given),$f(2*l),k));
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
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _h();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _i{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _i();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _j{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _j();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(k,y,z,A){{(this.r=k);
(this.g=y);
(this.b=z);
(this.a=A);
}
return this;}
get linear(){{return new _j().$new_Single_Single_Single_Single(_2b(this.r),_2b(this.g),_2b(this.b),this.a);
}
}
}
class _k{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _k();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let B=this.magnitude;
if((B>9.999999747378752E-06)){this.$set(_2q($copy(this),B));
}else{this.$set(_2r());
}}
}
$new(s,C){{(this.x=s);
(this.y=C);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let D=new _k().$new(this.x,this.y);
D.Normalize();
return D;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _l{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _l();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(s,C,t){{(this.x=s);
(this.y=C);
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
class _m{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _m();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(E){{let A=_2e(0,$f($f(_23($f(this.x - E.x))- this.w)- E.w));
let z=_2e(0,$f($f(_23($f(this.y - E.y))- this.h)- E.h));
return _2j($f($f(A*A)+ $f(z*z)));
}
}
In(F){{return(($f(_23(this.x)- this.w)<$f(F*0.5))&&($f(_23(this.y)- this.h)<0.5));
}
}
Over(E){{return $f(_2e(0,$f(_2g($f(this.x + this.w),$f(E.x + E.w))- _2e($f(this.x - this.w),$f(E.x - E.w))))*_2e(0,$f(_2g($f(this.y + this.h),$f(E.y + E.h))- _2e($f(this.y - this.h),$f(E.y - E.h)))));
}
}
}
class _n{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _o{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _o();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _p{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _q{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _q();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _r{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _l();this.hem=0;this.placed=false;this.pos=new _k();this.share=0;this.side=0;this.size=(-1);this.x=new _s();this.xs=[];this.y=new _s();this.ys=[];}
Best(G,M,L){let $1,$2,$3,$4;{$sorts(G,((A,z)=>{{return $less(A[0],z[0]);
}
}));
let H=Infinity;
{let d=0;
for(;((d<G.length)&&(d<10));(d=(d + 1|0))){let e,z,I,J;let K=$f($at(G,d)[0] +((($1=L)==null?null:$1($at(G,d)[1]))??0));
if((K>=H)){continue;
}(H=K);
($2=$at(G,d),(e=$2[1]),(z=$2[2]),(I=$2[3]),(J=$2[4]));
($3=[z,I,J],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3b(e.x,e.w,M.x,M.w),_3b(e.y,e.h,M.y,M.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(N,P,O,M,S,R,L){let $1;{let G=[];
for(let z of _38(N,$f($f($f($f(O.aspect - 0.07999999821186066)*P)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let I of _3k){{let a,Q;if(((I<1)&&($f(R*I)<0.025974001735448837))){continue;
}($1=this.Sized(z,R,I,P,O.aspect),(a=$1[0]),(Q=$1[1]));
this.Weigh(G,z,a,Q,I,M,S,O.aspect);
}
}
}}
this.Best(G,M,L);
}
}
Hang(a,Q,O,T,f,l){let $1;{let M=O.Box(T.at,_3j,T.size);
if((!this.placed||(this.aspect !==O.aspect))){let G=[];
this.Weigh(G,null,a,Q,1,M,f,O.aspect);
if((G.length===0)){return null;
}this.Best(G,M,null);
(this.aspect=O.aspect);
}
let U=this.Keep(new _k().$new(this.x.At(a,M.x,M.w),this.y.At(Q,M.y,M.h)),a,Q,M,f,O.aspect);
(this.pos=(this.placed?_2l(this.pos,U,$f(1 - _2a($f((-5)*l)))):U));
(this.placed=true);
let e=this.Keep(this.pos,a,Q,M,f,O.aspect);
return($1=new _m(),($1.x=e.x),($1.y=e.y),($1.w=a),($1.h=Q),($1.ahead=M.ahead),($1.far=M.far),($1.much=1),$1);
}
}
Keep(U,a,Q,M,S,F){let $1,$2,$3;{let V=_2e(0,$f($f($f(F*0.5)- 0.03999999910593033)- a));
let W=_2e(0,$f(0.46000000834465027 - Q));
let X=($1=new _m(),($1.x=_26(U.x,(-V),V)),($1.y=_26(U.y,(-W),W)),($1.w=a),($1.h=Q),$1);
if((_3a(X,S)<=0)){return new _k().$new(X.x,X.y);
}this.Rooms(a,Q,M,S,F,X);
let H=Infinity;
let Y=new _k().$new(X.x,X.y);
for(let Z of this.xs){{for(let aa of this.ys){{let ab=_3a(($2=new _m(),($2.x=Z),($2.y=aa),($2.w=a),($2.h=Q),$2),S);
let K=$f($f($f(ab*4000)+((ab>0)?60:0))+ new _k().$new($f(Z - X.x),$f(aa - X.y)).magnitude);
if((K<H)){($3=[K,new _k().$new(Z,aa)],(H=$3[0]),(Y=$3[1]));
}}
}
}}
return Y;
}
}
PlaceLine(N,P,O,T,f,u,l,L){let $1,$2,$3;{let a,Q,ac;(this.head=((this.placed&&(_2x(T.at,this.head).magnitude<1))?_2t(this.head,T.at,$f(1 - _2a($f((-9)*l)))):T.at));
let M=O.Box(this.head,_3j,T.size);
let S=f;
let ad=$copy(O.Box(T.at,_3i,$f(T.size*1.1200000047683716)));
(ad.much=3);
if(ad.In(O.aspect)){S.push($copy(ad));
}let R=_32(M.far,O.tall,u);
if((((this.block==null)||(this.aspect !==O.aspect))||(this.size !==u))){this.Choose(N,P,O,M,S,R,L);
}($1=[u,O.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,R,this.share,P,O.aspect),(a=$2[0]),(Q=$2[1]),(ac=$2[2]));
(this.em=ac);
let U=this.Keep(new _k().$new(this.x.At(a,M.x,M.w),this.y.At(Q,M.y,M.h)),a,Q,M,S,O.aspect);
if(!this.placed){(this.pos=U);
}(this.placed=true);
let ae=((_2p(U,this.pos).magnitude<0.029999999329447746)?U:_2l(this.pos,U,$f(1 - _2a($f((-14)*l)))));
(this.pos=this.Keep(ae,a,Q,M,S,O.aspect));
return($3=new _m(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=a),($3.h=Q),($3.ahead=M.ahead),($3.far=M.far),($3.much=1),$3);
}
}
Rooms(a,Q,M,S,F,aj){let $1;{let af;const ag=(D)=>{{this.xs.push(_26(D,(-V),V));
return;
}
};
const ah=(D)=>{{this.ys.push(_26(D,(-W),W));
return;
}
};
const ai=(z)=>{{{let J=(-1);
for(;(J<2);(J=(J + 2|0))){ag($f(z.x + $f($f(J)*$f($f(z.w + a)+ 0.012000000104308128))));
ah($f(z.y + $f($f(J)*$f($f(z.h + Q)+ 0.012000000104308128))));
}
}
return;
}
};
let V=$f($f($f(F*0.5)- 0.03999999910593033)- a);
let W=$f(0.46000000834465027 - Q);
(this.xs.length=0);
(this.ys.length=0);
if(((V<0)||(W<0))){return;
}ai(M);
ag(M.x);
ah($f(M.y - $f(0.6000000238418579*M.h)));
ah(M.y);
ah($f(M.y + $f(0.5*M.h)));
for(let z of S){{ai(z);
}}
if(($1=aj,($1 !=null&&((af=$1),true)))){ag(af.x);
ah(af.y);
}
{let I=(-2);
for(;(I<3);(I=(I + 1|0))){ag($f($f($f(I)*0.5)*V));
ah($f($f($f(I)*0.5)*W));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(z,R,I,P,F){{let ac=$f(_2e(_2g($f(R*I),$f($f($f(F - 0.07999999821186066)/ $f(z.wide + $f(2*this.hem)))*P)),0.026000000536441803)/ P);
return [$f($f($f(z.wide*0.5)+ this.hem)*ac),$f($f($f(z.High*0.5)+ this.hem)*ac),ac];
}
}
Weigh(G,z,a,Q,I,M,S,F){let $1;{this.Rooms(a,Q,M,S,F,null);
for(let Z of this.xs){{for(let aa of this.ys){{let e=($1=new _m(),($1.x=Z),($1.y=aa),($1.w=a),($1.h=Q),($1.ahead=M.ahead),($1.far=M.far),$1);
let ab=_3a(e,S);
let J=(($f(Z - a)>=$f(M.x + M.w))?1:(($f(Z + a)<=$f(M.x - M.w))?(-1):0));
let ak=($f(aa + Q)<=$f(M.y - $f(M.h*0.5)));
let X=(M.far<1.7000000476837158);
let K=$f($f($f($f($f($f($f($f($f($f($f(ab*4000)+((ab>0)?60:0))+ $f(e.Apart(M)*7))+ $f(_2e(0,$f($f(2*a)- $f(F*0.6200000047683716)))*1.5))+((z==null)?0:$f($f($f(_2f(0,(z.lines - 3|0)))*0.11999999731779099)+ $f(z.uneven*0.30000001192092896))))+ $f($f(1 - I)*3))+((J !==0)?$f(_23($f(aa - M.y))*0.800000011920929):(ak?0.1599999964237213:0.10000000149011612)))+(((X&&(J===0))&&!ak)?6:0))+(((X&&(J !==0))&&($f(aa - Q)>M.y))?2:0))-(((J !==0)&&(((M.x>0)?(-1):1)===J))?0.05000000074505806:0))+ $f(_23(Z)*0.05000000074505806));
G.push([K,e,z,I,J]);
}
}
}}
}
}
}
class _s{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _s();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(am,z,al){{return((this.s !==0)?$f(z + $f($f(this.s)*$f($f(al + am)+ this.gap))):$f(z + $f(this.gap*al)));
}
}
}
class _t{
constructor(){this.ahead=new _l();this.aspect=0;this.eye=new _l();this.right=new _l();this.tall=0;this.up=new _l();}
$copy(){const o=new _t();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(e,am,u){let $1,$2,$3;{let an=_2x(e,this.eye);
let ao=_2s(an,this.ahead);
let s=_2s(an,this.right);
let C=_2s(an,this.up);
let I=$f(u / $f($f(2*this.tall)*_2e($f(ao - 0.09000000357627869),0.10000000149011612)));
let z=($1=new _m(),($1.w=$f(am.x*I)),($1.h=$f(am.y*I)),($1.ahead=ao),($1.far=an.magnitude),($1.much=1),$1);
if((ao>0.11999999731779099)){($2=[$f(s / $f($f(ao*2)*this.tall)),$f(C / $f($f(ao*2)*this.tall))],(z.x=$2[0]),(z.y=$2[1]));
}else{($3=[((s<0)?(-9):9),_26($f(C / $f($f(_2e(_23(s),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(z.x=$3[0]),(z.y=$3[1]));
}return z;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(ap,aq,ar,as_,at,F){let $1;{($1=[ap,aq,ar,as_,at,F],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _u(e,av,ax){{let au=new _k().$new($f(e.x - av.x),$f(e.z - av.z));
let aw=_24(au.x,au.y);
let H=$f(au.magnitude + 0.03999999910593033);
{let I=0;
for(;(I<2);(I=(I + 1|0))){for(let A of _3c){{let M=_2m(new _k().$new(_2i($f(aw + A)),_29($f(aw + A))),((I===0)?0.44999998807907104:0.30000001192092896));
if((((_2n(au,M).magnitude>H)&&ax($f(e.x + $f(M.x*0.5)),$f(e.z + $f(M.y*0.5))))&&ax($f(e.x + M.x),$f(e.z + M.y)))){return M;
}}
}
}}
return null;
}
}
function _v(e,aA,aB,av){{let ay=new _k().$new($f(av.x - e.x),$f(av.z - e.z));
let az=ay.magnitude;
if(((((az>2.3499999046325684)||(_23($f(av.y - e.y))>1.600000023841858))||(_2k(ay,aA)<=0))||(_23($f($f(ay.x*aA.y)- $f(ay.y*aA.x)))>=0.8999999761581421))){return 1;
}return _28($f($f($f(az - 1.2000000476837158)- $f(aB*0.029999999329447746))/ 0.5499999523162842));
}
}
function _w(aK,af,aI,aD){let $2,$3,$4;{const aC=()=>{let $1;{return $f(af.syllable*$f(1 + $f(af.spread*$f($f(2*aD(($1=aE,(aE=($1 + 1|0)),$1)))- 1))));
}
};
let aF=[];
let aG=af.before;
let aE=0;
{let I=0;
for(;(I<$i(af.lead));(I=(I + 1|0))){let aH=aC();
aF.push(($2=new _6(),($2.at=aG),($2.seconds=aH),($2.pitch=aI),($2.loud=$f(af.loud*0.5)),$2));
(aG=$f(aG + aH));
}
}
if((af.lead>0)){(aG=$f(aG + af.leadGap));
}let aJ=_z(aK);
let aL=0;
{let aM=0;
for(;(aM<aJ.length);(aM=(aM + 1|0))){let aN,aO;($3=$at(aJ,aM),(aN=$3[0]),(aO=$3[1]));
let aP=0;
for(let a of aN){{(aP=(aP + _11(a)|0));
}}
let e=0;
{let aQ=0;
for(;(aQ<aN.length);(aQ=(aQ + 1|0))){let aR=_11($at(aN,aQ));
let aS=_10($at(aN,aQ));
let aT=((aR===1)&&_x($at(aN,aQ)));
{let I=0;
for(;(I<aR);(I=(I + 1|0)),(e=(e + 1|0))){let aH=aC();
let aU=((af.stress==="first")?(I===0):((af.stress==="last")?(I===(aR - 1|0)):false));
let aV=((aP - 1|0)- e|0);
let aW=aI;
if((aO&&(aV<2))){(aW=$f(aW + $f($f(af.question*$f((2 - aV|0)))/ 2)));
}else{if((!aO&&(aV<3))){(aW=$f(aW + $f($f(af.fall*$f((3 - aV|0)))/ 3)));
}}let aX=$f($f(af.loud*((aU||(af.stress==="even"))?1:0.75))*((Math.imul(e,2)>=aP)?af.second:1));
aF.push(($4=new _6(),($4.at=aG),($4.seconds=aH),($4.pitch=aW),($4.loud=aX),($4.stressed=aU),($4.small=aT),($4.ends=(aV===0)),($4.word=aL),($4.sentence=aM),($4.onset=$at(aS,I)[0]),($4.vowel=$at(aS,I)[1]),$4));
(aG=$f(aG + aH));
}
}
(aL=(aL + 1|0));
if((aQ<(aN.length - 1|0))){(aG=$f(aG + af.wordGap));
if(_1j($at(aN,aQ))){(aG=$f(aG + af.afterNumber));
}}
}
}
if((aM<(aJ.length - 1|0))){(aG=$f(aG + af.sentenceGap));
}}
}
return aF;
}
}
function _x(aY){{return Murmur_smallWords.has($trim($lower(aY),[46,44,63,33,59,58,39]));
}
}
function _y(aF){{return((aF.length===0)?0:$at(aF,(aF.length - 1|0)).End);
}
}
function _z(aZ){{let G=[];
let aK=[];
for(let ba of aZ.split($char(32))){{if((ba.length===0)){continue;
}if((_11(ba)>0)){aK.push(ba);
}let bb=$code(ba,(ba.length - 1|0));
if((((bb===46)||(bb===63))||(bb===33))){if((aK.length>0)){G.push([aK,(bb===63)]);
}(aK=[]);
}
}
}
if((aK.length>0)){G.push([aK,false]);
}return G;
}
}
function _10(aY){{let G=[];
for(let bc of $lower(aY).split($char(45))){{let U=_11(bc);
let au=G.length;
let bd=32;
let be=32;
for(let bf of $chars(bc)){{if(!$letter(bf)){continue;
}if(("aeiouy".indexOf($char(bf))<0)){(bd=bf);
}else{if(("aeiouy".indexOf($char(be))<0)){if(((G.length - au|0)<U)){G.push([bd,bf]);
}(bd=32);
}
}(be=bf);
}
}
{while((((G.length - au|0)<U))){G.push([bd,101]);
}}
}
}
return G;
}
}
function _11(aY){{let aE=0;
for(let bc of $lower(aY).split($char(45))){{let bg=0;
let bh=0;
let bi=false;
for(let bf of $chars(bc)){{if(!$letter(bf)){continue;
}(bh=(bh + 1|0));
let D=("aeiouy".indexOf($char(bf))>=0);
if((D&&!bi)){(bg=(bg + 1|0));
}(bi=D);
}
}
if((bh===0)){continue;
}let bj=$text($chars(bc).filter((v)=>$letter(v)));
if((((bg>1)&&bj.endsWith("e"))&&!bj.endsWith("le"))){(bg=(bg - 1|0));
}(aE=(aE + Math.max(1,bg)|0));
}
}
return aE;
}
}
function _12(P,bk){{return $f($f(4*P)/ bk);
}
}
function _13(bl){{let aE=new _1();
if(!bl){return aE;
}let o=new _0();
(aE.walkPace=o.walkPace);
(aE.runTimesAsFast=o.runTimesAsFast);
(aE.startsIn=o.startsIn);
(aE.stopsIn=o.stopsIn);
(aE.turnsRoundIn=o.turnsRoundIn);
(aE.jumpSpeed=_12(o.jumpHigh,o.jumpHangs));
(aE.fallsBy=_14(o.jumpHigh,o.jumpHangs));
(aE.jumpLateBy=o.jumpLateBy);
(aE.jumpEarlyBy=o.jumpEarlyBy);
(aE.steersInAir=o.steersInAir);
(aE.keepsToGround=o.keepsToGround);
(aE.headBobs=o.headBobs);
(aE.headBobsRound=o.headBobsRound);
return aE;
}
}
function _14(P,bk){{return $f($f(8*P)/ $f(bk*bk));
}
}
function _15(aE,J){{let bm=$f(J.stroke*2.5999999046325684);
let bn=$f(aE.headBobs*_23(_2i(bm)));
return((aE.headBobsRound<=0)?bn:_2d(bn,$f($f($f(aE.headBobs*J.moving)*0.5)*$f(1 - _29($f(2*bm)))),aE.headBobsRound));
}
}
function _16(aE,J,bo,aO,br,l){{(J.askedJump=(aO?0:$f(J.askedJump + l)));
(J.offGround=(bo?0:$f(J.offGround + l)));
if(bo){(J.leapt=false);
}let bp=(bo||(((aE.jumpLateBy>0)&&!J.leapt)&&(J.offGround<=aE.jumpLateBy)));
let bq=(aO||((aE.jumpEarlyBy>0)&&(J.askedJump<=aE.jumpEarlyBy)));
if(((!bp||!bq)||(br>=0.5))){return false;
}(J.leapt=true);
(J.askedJump=1000);
(J.jumpedFrom=J.at);
(J.jumpTop=J.at.y);
return true;
}
}
function _17(J,g,bs,l){{(J.stroke=_1c(J.stroke,g,J.swimming));
(J.moving=_1f(J.moving,bs,l));
}
}
function _18(aE,aB,bv,l){{let bt=aB.magnitude;
let bu=bv.magnitude;
let bw=((bu<$f(bt*0.5))?aE.stopsIn:((bt<0.009999999776482582)?aE.startsIn:_2d(aE.startsIn,aE.turnsRoundIn,$f($f(1 - $f(_2s(aB,bv)/ _2e($f(bt*bu),9.999999974752427E-07)))*0.5))));
if((bw<=0)){return bv;
}return _2u(aB,bv,$f($f($f(aE.walkPace*aE.runTimesAsFast)/ bw)*l));
}
}
function _19(aE,bx,by){{return(bx?$f(aE.runTimesAsFast*(by?aE.runLadenShare:1)):1);
}
}
function _1a(aE,J,bA,bB,bC,l){{let bz=_1d(J.swimming,bA.hauls,bB,bA.strokesHard,bC,bA.wearySlows,bA.weary,aE.walkPace,_19(aE,bA.runs,bA.laden),bA.going,bA.crouches,aE.wadePace,bA.depth);
let bv=_2v(bA.heading,bz);
if(!J.inAir){(J.pace=_18(aE,J.pace,bv,l));
(J.fly=_2w(J.pace,bA.pushed));
}
else{if(((aE.steersInAir>0)&&(bA.heading.sqrMagnitude>0.009999999776482582))){(J.fly=_2u(J.fly,bv,$f(aE.steersInAir*l)));
}(J.pace=J.fly);
}
return _2v(J.fly,l);
}
}
function _1b(s){{(s=_28(s));
return $f($f(s*s)*$f(3 - $f(2*s)));
}
}
function _1c(bD,g,bE){{return $f(bD + $f(g.magnitude*(bE?0.8999999761581421:0.75)));
}
}
function _1d(bE,bF,bG,bH,bC,bI,bJ,bK,bL,bM,aB,bN,br){{return $f(bF*(bE?$f($f(bG*(bH?bC:1))*$f(1 - $f(bI*bJ))):_2d($f($f($f(bK*bL)*bM)*aB),bN,_2c(0.15000000596046448,1.100000023841858,br))));
}
}
function _1e(bO,l,M,b){{return _2e($f(bO - $f(M*l)),(-b));
}
}
function _1f(bP,bs,l){{return _2d(bP,_28(bs.magnitude),$f(1 - _2a($f((-l)/ 0.25))));
}
}
function _1g(e,g,bQ,bT,bW,k){{let au=new _k().$new($f(e.x - bQ.x),$f(e.z - bQ.z));
let M=new _k().$new(g.x,g.z);
let bR=au.magnitude;
let bS=M.sqrMagnitude;
if((((bT<=0)||(bS<1.000000013351432E-10))||(_2k(au,M)>=0))){return g;
}let bU=_28($f((-_2k(au,M))/ bS));
let H=_2n(au,_2m(M,bU)).magnitude;
let bV=_2g(bT,$f(bR + bW));
if((H>=$f(bV - 9.999999747378752E-06))){return g;
}(k.met=true);
let aw=((bR>9.999999747378752E-05)?_2q(au,bR):_2o(M.normalized));
let bX=new _k().$new(aw.y,(-aw.x));
let aB=M.magnitude;
let bY=_2k(M,bX);
if(((k.side===0)||(!k.turned&&(_23(bY)>$f(0.30000001192092896*aB))))){(k.side=((bY<0)?(-1):1));
}if(($f(bY*$f(k.side))<$f(0.800000011920929*aB))){(bY=$f($f(0.800000011920929*aB)*$f(k.side)));
}let ay=_2n(au,_2m(bX,bY));
if((ay.magnitude<bV)){(ay=_2m(ay.normalized,bV));
}let bZ=_2p(ay,au);
let b=_2e(aB,((bR<bT)?bW:0));
if((bZ.magnitude>b)){(bZ=_2m(bZ.normalized,b));
}return new _l().$new_Single_Single_Single(bZ.x,g.y,bZ.y);
}
}
function _1h(ca){{return $f(0.46000000834465027*_28($f(2 - ca)));
}
}
function _1i(as_,ca){{let cb=_2j(_2e(0,$f(0.5625 - $f(as_*as_))));
let cc=$f(0.5600000023841858*_2g(1,$f(cb / 0.75)));
return((ca<=1)?_2d($f($f(cb + 0.11999999731779099)+ 0.03999999910593033),cc,ca):$f(cc*_2e(0,$f(2 - ca))));
}
}
function _1j(aY){{let a=$lower($trim(aY,[46,44,63,33,59,58]));
for(let bc of a.split($char(45))){{if(((bc.length>0)&&((((_3d.indexOf(bc)>0)||(_3e.indexOf(bc)>1))||(bc==="hundred"))||(bc==="thousand")))){return true;
}}}
return false;
}
}
function _1k(ce,cf){let $1;{let Y=(-1);
let cd=0;
{let d=0;
for(;(d<ce.canopies.length);(d=(d + 1|0))){let bf=$at(ce.canopies,d);
if(($at(bf,1)<($at(cf,1)+ 1))){continue;
}let cg=_1l(((1.25 -(_1s(($at(bf,0)- $at(cf,0)),($at(bf,2)- $at(cf,2)))/ $at(bf,3)))/ 0.65));
if((cg>cd)){($1=[d,cg],(Y=$1[0]),(cd=$1[1]));
}}
}
return [Y,cd];
}
}
function _1l(D){{return Math.max(0,Math.min(1,D));
}
}
function _1m(k,A,z,ch,ci){let $1;{let r=k.Inside(A);
let q=k.Inside(z);
($1=[0,1],(ch.v=$1[0]),(ci.v=$1[1]));
{let d=0;
for(;(d<3);(d=(d + 1|0))){let cj=((d===1)?(-0.3):(-$at(k.size,d)));
let ck=$at(k.size,d);
let an=($at(q,d)- $at(r,d));
if((Math.abs(an)<1E-06)){if((($at(r,d)<cj)||($at(r,d)>ck))){return false;
}continue;
}
let J=((cj - $at(r,d))/ an);
let aG=((ck - $at(r,d))/ an);
(ch.v=Math.max(ch.v,Math.min(J,aG)));
(ci.v=Math.min(ci.v,Math.max(J,aG)));
}
}
return(ch.v<ci.v);
}
}
function _1n(cl){{return(16000*Math.pow(0.02812499925494194,cl));
}
}
function _1o(k,r){{let Y=9;
for(let an of k.doors){{(Y=Math.min(Y,_1r(an,r)));
}}
return Y;
}
}
function _1p(ce,cf,e){let $1,$2,$3;{let cm=0;
for(let k of ce.rooms){{let ch,ci;if(!($3=_1m(k,cf,e,($1={v:null}),($2={v:null})),(ch=$1.v),(ci=$2.v),$3)){continue;
}for(let aG of [ch,ci]){{if(((aG<=0)||(aG>=1))){continue;
}let cn=_1o(k,[($at(cf,0)+(($at(e,0)- $at(cf,0))*aG)),($at(cf,1)+(($at(e,1)- $at(cf,1))*aG)),($at(cf,2)+(($at(e,2)- $at(cf,2))*aG))]);
if(k.Holds(cf)){(cn=Math.min(cn,_1o(k,cf)));
}(cm=(cm +(0.35 +(0.65*_1l(((cn - 0.8)/ 2.6))))));
}
}
if(((cm*0.75)>=1)){return 1;
}}
}
return(cm*0.75);
}
}
function _1q(X,az,an,cp){{if((an>=az)){return 0;
}let co=_1l(((an -(az*0.6))/(az*0.4)));
return(((an<=X)?1:Math.pow((X / an),cp))*(1 -((co*co)*(3 -(2*co)))));
}
}
function _1r(A,z){{return Math.sqrt((((($at(A,0)- $at(z,0))*($at(A,0)- $at(z,0)))+(($at(A,1)- $at(z,1))*($at(A,1)- $at(z,1))))+(($at(A,2)- $at(z,2))*($at(A,2)- $at(z,2)))));
}
}
function _1s(s,t){{return Math.sqrt(((s*s)+(t*t)));
}
}
function _1t(cl){{return Math.pow(10,(((-12)*cl)/ 20));
}
}
function _1u(cs,ce,cf,bt){let $7,$8,$9;{let cq,cd;const cr=(d,cu,cv,cg)=>{let $1,$2,$3,$4,$5,$6;{let J=$at(cs.sounds,d);
let bT=(J.place==="round");
let ct=(bT||(J.place==="canopy"));
let e=(bT?cf:_1y(cs,J,cu,(cv??new _h()),cf,cq,ce));
if((e==null)){return;
}let aX=((((J.level*cg)*((($1=cv)==null?null:$1.loud)??1))*(ct?(bT?1:cd):_1q(J.near,J.far,_1r(e,cf),J.steep)))*(J.wind?_22(bt.clock):1));
if((aX<0.004)){return;
}let cl=(ct?(cw?0.75:0):_1p(ce,cf,e));
let cx=(((!cw&&(cq>=0))&&!ct)&&(_1s(($at(e,0)- $at($at(ce.canopies,cq),0)),($at(e,2)- $at($at(ce.canopies,cq),2)))<$at($at(ce.canopies,cq),3)));
(aX=(aX*(_1t(cl)*(cx?(1 +(0.25*cd)):1))));
if((aX<0.004)){return;
}let cy=(ct?0:(cw?0.12:(0.06 +((cx?0.3:0.1)*cd))));
G.push(($2=new _i(),($2.sound=d),($2.spot=cu),($2.k=((($3=cv)==null?null:$3.k)??0n)),($2.stroke=(cv !=null)),($2.clip=J.clip),($2.at=e),($2.loud=aX),($2.dull=cl),($2.wet=cy),($2.start=((($4=cv)==null?null:$4.start)??0)),($2.pitch=((($5=cv)==null?null:$5.pitch)??1)),($2.take=((($6=cv)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_1k(ce,cf),(cq=$7[0]),(cd=$7[1]));
let cw=$list(ce.rooms).some((v)=>((k)=>{{return k.Holds(cf);
}
})(v));
let G=[];
{let d=0;
for(;(d<cs.sounds.length);(d=(d + 1|0))){let J=$at(cs.sounds,d);
if((J.walks !=null)){continue;
}let cz=cs.clips.get(J.clip);
if(!Number.isNaN(J.when)){let cA;let cB=(($8=bt.evening,($8 !=null&&((cA=$8),true)))?(cA - J.when):(-Infinity));
if(((cB>(-0.25))&&(cB<$at($at(cz.takes,0),1)))){cr(d,0,($9=new _h(),($9.k=BigInt(bt.jumps)),($9.start=(bt.clock - cB)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let cu=0;
for(;(cu<J.Spots);(cu=(cu + 1|0))){if(cz.Loops){cr(d,cu,null,(_1z(J.hours,bt.hour)*((J.wet !=null)?($at(J.wet,0)+(($at(J.wet,1)- $at(J.wet,0))*bt.wet)):1)));
continue;
}
let cC=($most($list(cz.takes),((aG)=>{{return $at(aG,1);
}
}))*1.3);
for(let I of _20(cs,d,cu,(bt.clock - cC),(bt.clock + 0.25),bt)){{if(((I.start +($at($at(cz.takes,I.take),1)/ I.pitch))>bt.clock)){cr(d,cu,I,1);
}}}
}
}
}
}
return $list($list($then($order(G,((D)=>{{return D.loud;
}
}),-1),((D)=>{{return D.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _1v(cD,A,z,cE){{{let Q=(((((((Math.imul((cD>>>0),374761393)>>>0)^(Math.imul((A>>>0),668265263)>>>0))>>>0)^(Math.imul((z>>>0),1274126177)>>>0))>>>0)^(Math.imul((cE>>>0),1103515245)>>>0))>>>0);
(Q=(Math.imul(((Q ^(Q>>>15))>>>0),2246822519)>>>0));
(Q=(Math.imul(((Q ^(Q>>>13))>>>0),3266489917)>>>0));
return(((Q ^(Q>>>16))>>>0)/ 4294967296);
}
}
}
function _1w(N,r){let $1;{let Y=$at(N,0);
let H=Infinity;
{let d=1;
for(;(d<N.length);(d=(d + 1|0))){let A=$at(N,(d - 1|0));
let z=$at(N,d);
let s=($at(z,0)- $at(A,0));
let C=($at(z,1)- $at(A,1));
let t=($at(z,2)- $at(A,2));
let cF=((s*s)+(t*t));
let aG=_1l((((($at(r,0)- $at(A,0))*s)+(($at(r,2)- $at(A,2))*t))/((cF===0)?1:cF)));
let q=[($at(A,0)+(s*aG)),($at(A,1)+(C*aG)),($at(A,2)+(t*aG))];
let cG=_1r(q,r);
if((cG<H)){($1=[q,cG],(Y=$1[0]),(H=$1[1]));
}}
}
return Y;
}
}
function _1x(N,r){{return _1r(_1w(N,r),r);
}
}
function _1y(cs,J,cu,bD,cf,cq,ce){{if((J.at !=null)){return $at(J.at,cu);
}if((J.line !=null)){return _1w(J.line,cf);
}if((J.paths !=null)){let A=$at($at(J.paths,cu),0);
let z=$at($at(J.paths,cu),1);
return [($at(A,0)+(($at(z,0)- $at(A,0))*bD.along)),($at(A,1)+(($at(z,1)- $at(A,1))*bD.along)),($at(A,2)+(($at(z,2)- $at(A,2))*bD.along))];
}
if((cq<0)){return null;
}let bf=$at(ce.canopies,cq);
if((J.place !=="rim")){return [($at(bf,0)+(($at(cf,0)- $at(bf,0))*0.6)),$at(bf,1),($at(bf,2)+(($at(cf,2)- $at(bf,2))*0.6))];
}let aA=(Math.atan2(($at(cf,2)- $at(bf,2)),($at(cf,0)- $at(bf,0)))+(2.4*(_21(cs.seed,BigInt(cq),bD.k,9)- 0.5)));
return [($at(bf,0)+(Math.cos(aA)*$at(bf,3))),($at(cf,1)- 1.4),($at(bf,2)+(Math.sin(aA)*$at(bf,3)))];
}
}
function _1z(cH,cI){{if((cH==null)){return 1;
}let Q=(((cI % 24)+ 24)% 24);
{let d=0;
for(;(d<cH.length);(d=(d + 1|0))){let A=$at(cH,d);
let z=$at(cH,$rem((d + 1|0),cH.length));
let cC=((($at(z,0)- $at(A,0))+ 24)% 24);
let cA=(((Q - $at(A,0))+ 24)% 24);
if((cC===0)){(cC=24);
}if((cA<=cC)){return($at(A,1)+((($at(z,1)- $at(A,1))*cA)/ cC));
}}
}
return 0;
}
}
function _20(cs,d,cu,au,ay,bt){let $1,$2;{let J=$at(cs.sounds,d);
let cJ=[];
let ad=BigInt((Math.imul(d,97)+ cu|0));
let cK=(($1=J.paths)==null?null:$at($1,cu));
let ao=((cK !=null)?(_1r($at(cK,0),$at(cK,1))/ J.pace):((J.bout !=null)?$at(J.bout,0):0));
let bT=((ao>0)?(ao +((J.rests>=0)?J.rests:$at(J.bout,1))):0);
let cg=((_1z(J.hours,bt.hour)*((J.wet !=null)?($at(J.wet,0)+(($at(J.wet,1)- $at(J.wet,0))*bt.wet)):1))*(J.stirred?bt.stirred:1));
let am=(cs.clips.get(J.clip).takes.length>>1);
let cL=((J.pitch !=null)?$at(J.pitch,0):0.95);
let P=((J.pitch !=null)?$at(J.pitch,1):1.06);
{let I=$l($dl(Math.floor((au / J.every)))- 1n);
for(;((Number(I)*J.every)<=ay);(I=$l(I + 1n))){let cM=((Number(I)+(J.loose*_21(cs.seed,ad,I,1)))*J.every);
if(((cM<au)||(cM>ay))){continue;
}let bS=0;
let cN=_21(cs.seed,ad,I,2);
if((bT>0)){let cO=(cM +(bT*_21(cs.seed,ad,0n,3)));
let cP=$dl(Math.floor((cO / bT)));
(bS=((cO -(Number(cP)*bT))/ ao));
if((bS>1)){continue;
}if((_21(cs.seed,ad,cP,4)<0.5)){(bS=(1 - bS));
}(cN=_21(cs.seed,ad,cP,5));
}
if((cN>=cg)){continue;
}cJ.push(($2=new _h(),($2.spot=cu),($2.k=I),($2.start=cM),($2.along=bS),($2.take=((am>0)?(Math.imul(Number(BigInt.asIntN(32,(I&1n))),am)+ $i(Math.floor((_21(cs.seed,ad,I,6)*am)))|0):0)),($2.pitch=(cL +((P - cL)*_21(cs.seed,ad,I,7)))),($2.loud=(0.72 +(0.28*_21(cs.seed,ad,I,8)))),$2));
}
}
return cJ;
}
}
function _21(cD,A,z,cE){{return _1v(cD,Number(BigInt.asIntN(32,A)),Number(BigInt.asIntN(32,z)),cE);
}
}
function _22(cQ){{return((0.62 +(0.24*Math.sin(((cQ*0.19)+(1.7*Math.sin((cQ*0.037)))))))+(0.14*Math.sin(((cQ*0.43)+ 2))));
}
}
function _23(o){{return Math.abs(o);
}
}
function _24(C,s){{return $f(Math.atan2(C,s));
}
}
function _25(o){{return $f(Math.ceil(o));
}
}
function _26(cR,cS,cT){{if((cR<cS)){(cR=cS);
}else{if((cR>cT)){(cR=cT);
}}return cR;
}
}
function _27(cR,cS,cT){{if((cR<cS)){(cR=cS);
}else{if((cR>cT)){(cR=cT);
}}return cR;
}
}
function _28(cR){{if((cR<0)){return 0;
}if((cR>1)){return 1;
}return cR;
}
}
function _29(o){{return $f(Math.cos(o));
}
}
function _2a(cU){{return $f(Math.exp(cU));
}
}
function _2b(cR){{return((cR<=0.040449999272823334)?$f(cR / 12.920000076293945):_2h($f($f(cR + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _2c(A,z,cR){{return((A !==z)?_28($f($f(cR - A)/ $f(z - A))):0);
}
}
function _2d(A,z,aG){{return $f(A + $f($f(z - A)*_28(aG)));
}
}
function _2e(A,z){{return((A>z)?A:z);
}
}
function _2f(A,z){{return((A>z)?A:z);
}
}
function _2g(A,z){{return((A<z)?A:z);
}
}
function _2h(o,r){{return $f(Math.pow(o,r));
}
}
function _2i(o){{return $f(Math.sin(o));
}
}
function _2j(o){{return $f(Math.sqrt(o));
}
}
function _2k(cV,cW){{return $f($f(cV.x*cW.x)+ $f(cV.y*cW.y));
}
}
function _2l(A,z,aG){{(aG=_28(aG));
return new _k().$new($f(A.x + $f($f(z.x - A.x)*aG)),$f(A.y + $f($f(z.y - A.y)*aG)));
}
}
function _2m(A,an){{return new _k().$new($f(A.x*an),$f(A.y*an));
}
}
function _2n(A,z){{return new _k().$new($f(A.x + z.x),$f(A.y + z.y));
}
}
function _2o(A){{return new _k().$new((-A.x),(-A.y));
}
}
function _2p(A,z){{return new _k().$new($f(A.x - z.x),$f(A.y - z.y));
}
}
function _2q(A,an){{return new _k().$new($f(A.x / an),$f(A.y / an));
}
}
function _2r(){{return new _k().$new(0,0);
}
}
function _2s(cV,cW){{return $f($f($f(cV.x*cW.x)+ $f(cV.y*cW.y))+ $f(cV.z*cW.z));
}
}
function _2t(A,z,aG){{(aG=_28(aG));
return new _l().$new_Single_Single_Single($f(A.x + $f($f(z.x - A.x)*aG)),$f(A.y + $f($f(z.y - A.y)*aG)),$f(A.z + $f($f(z.z - A.z)*aG)));
}
}
function _2u(cY,cX,cZ){{let s=$f(cX.x - cY.x);
let C=$f(cX.y - cY.y);
let t=$f(cX.z - cY.z);
let az=$f($f($f(s*s)+ $f(C*C))+ $f(t*t));
if(((az===0)||((cZ>=0)&&(az<=$f(cZ*cZ))))){return cX;
}let da=$f(Math.sqrt(az));
return new _l().$new_Single_Single_Single($f(cY.x + $f($f(s / da)*cZ)),$f(cY.y + $f($f(C / da)*cZ)),$f(cY.z + $f($f(t / da)*cZ)));
}
}
function _2v(A,an){{return new _l().$new_Single_Single_Single($f(A.x*an),$f(A.y*an),$f(A.z*an));
}
}
function _2w(A,z){{return new _l().$new_Single_Single_Single($f(A.x + z.x),$f(A.y + z.y),$f(A.z + z.z));
}
}
function _2x(A,z){{return new _l().$new_Single_Single_Single($f(A.x - z.x),$f(A.y - z.y),$f(A.z - z.z));
}
}
function _2y(A,an){{return new _l().$new_Single_Single_Single($f(A.x / an),$f(A.y / an),$f(A.z / an));
}
}
function _2z(bS,dc){{let cj=0;
let ck=(bS.length - 1|0);
{while((((ck - cj|0)>1))){let db=((cj + ck|0)/ 2|0);
if(($at(bS,db)<=dc)){(cj=db);
}else{(ck=db);
}}
}
let aH=$f($at(bS,ck)- $at(bS,cj));
return [cj,((aH>9.999999747378752E-06)?$f($f(dc - $at(bS,cj))/ aH):0)];
}
}
function _30(A,z){{return $f($f(_2e(A,z)+ 0.05000000074505806)/ $f(_2g(A,z)+ 0.05000000074505806));
}
}
function _31(N,dn){let $1,$2;{let dd=new _n();
let G=N.words;
let de=N.wide;
let df=N.space;
let dg=(-df);
for(let dh of de){{(dg=$f(dg + $f(dh + df)));
}}
let s=0;
let di=(-1);
let aY=0;
let dj=0;
let dk=0;
let dl=0;
{let d=0;
for(;(d<G.length);(d=(d + 1|0))){let dm=((d>0)&&_34($at(G,(d - 1|0))));
if(dm){(dj=(dj + 1|0));
}if((((di<0)||($f($f(s + df)+ $at(de,d))>dn))||((dm&&(s>$f(dn*0.44999998807907104)))&&(dg>$f(dn*0.30000001192092896))))){if(((di>=0)&&dm)){(dk=(dk + 1|0));
}(di=(di + 1|0));
dd.rows.push(0);
(s=(-df));
(dl=0);
}
(s=$f(s + df));
let do_=((_11($at(G,d))>0)?aY:_2f(0,(aY - 1|0)));
dd.parts.push(($1=new _q(),($1.row=di),($1.word=do_),($1.from=s),($1.to=$f(s + $at(de,d))),$1));
if((N.advance==null)){(s=$f(s + $at(de,d)));
}else{for(let bf of $chars($at(G,d))){{dd.letters.push(($2=new _o(),($2.c=bf),($2.x=s),($2.row=di),($2.word=do_),($2.part=d),$2));
(s=$f(s + N.advance(bf)));
}
}
}$put(dd.rows,di,s);
(dg=$f(dg - $f($at(de,d)+ df)));
(dl=(dl + 1|0));
if((_11($at(G,d))>0)){(aY=(aY + 1|0));
}}
}
(dd.lines=dd.rows.length);
for(let k of dd.rows){{(dd.wide=_2e(dd.wide,k));
}}
if((dd.lines>1)){(dd.uneven=$f($f(_2e(0,$f(0.550000011920929 - $f($back(dd.rows,1,$at)/ dd.wide)))+((dl<2)?0.30000001192092896:0))+(((dj>0)&&(dk===0))?0.25:0)));
}return dd;
}
}
function _32(dc,at,u){{let I=$at(_3f,_27(u,0,(_3f.length - 1|0)));
return _26($f($f(0.05999999865889549*I)/ $f($f(2*_2e(dc,0.10000000149011612))*at)),_2g($f(0.026000000536441803*I),0.05000000074505806),0.05000000074505806);
}
}
function _33(dp,dq){{return _2e(0.004000000189989805,$f($f($f(dp + 0.05000000074505806)/ $at(_3g,_27(dq,0,(_3g.length - 1|0))))- 0.05000000074505806));
}
}
function _34(aY){let $1;{return($1=$back(aY,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _35(aK,dr){{return $f($f(dr + $f($f(aK.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _36(bf){{return $f($f($f(0.2125999927520752*bf.linear.r)+ $f(0.7152000069618225*bf.linear.g))+ $f(0.0722000002861023*bf.linear.b));
}
}
function _37(aN,ds){let $1;{let dh=($1=new _p(),($1.words=aN.split($char(32)).filter((v)=>v)),($1.space=$f(ds(32)*1.100000023841858)),($1.advance=ds),$1);
(dh.wide=$made(dh.words.length,()=>0));
{let d=0;
for(;(d<dh.words.length);(d=(d + 1|0))){for(let bf of $chars($at(dh.words,d))){{$put(dh.wide,d,$f($at(dh.wide,d)+ ds(bf)));
}}
}}
return dh;
}
}
function _38(N,b){{const cr=(dn)=>{{let z=_31(N,dn);
if(((z.wide<=$f(_2e(b,dt)+ 9.999999747378752E-05))&&!G.some((v)=>((E)=>{{return((E.lines===z.lines)&&(_23($f(E.wide - z.wide))<0.0010000000474974513));
}
})(v)))){G.push(z);
}return;
}
};
let G=[];
let dt=0;
let cF=_31(N,1000000).wide;
for(let dh of N.wide){{(dt=_2e(dt,dh));
}}
for(let du of _3h){{let dv=_2e(dt,_2g(du,b));
cr($f(dv + 0.0010000000474974513));
cr($f(_2e(dt,_2g(dv,$f($f(cF / _25($f(cF / dv)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return G;
}
}
function _39(aK,b,ds){{return _38(_37(aK,ds),b);
}
}
function _3a(A,S){{let J=0;
for(let z of S){{if(((_23($f(A.x - z.x))<$f($f(A.w + z.w)- 9.999999974752427E-07))&&(_23($f(A.y - z.y))<$f($f(A.h + z.h)- 9.999999974752427E-07)))){(J=$f(J + $f($f(A.Over(z)*z.much)+ 9.999999974752427E-07)));
}}}
return J;
}
}
function _3b(A,a,z,al){let $1,$2,$3;{return(($f(A - a)>=$f($f(z + al)- 9.999999747378752E-06))?($1=new _s(),($1.s=1),($1.gap=_2e(0,$f($f($f(A - a)- z)- al))),$1):(($f(A + a)<=$f($f(z - al)+ 9.999999747378752E-06))?($2=new _s(),($2.s=(-1)),($2.gap=_2e(0,$f($f($f(z - al)- A)- a))),$2):($3=new _s(),($3.gap=$f($f(A - z)/ al)),$3)));
}
}
let _3c=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _3d=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3e=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3f=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3g=[10.5,13,17];
let _3h=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3i=new _k().$new(0.10000000149011612,0.12999999523162842);
let _3j=new _k().$new(0.12999999523162842,0.17000000178813934);
let _3k=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_11,Beats:_w,Seconds:_y};
export const TownHearing$={Most:12,Salted:97,Luck:_1v,ShareAt:_1z,Fall:_1q,Cutoff:_1n,CapOver:_1k,OffLine:_1x,Strokes:_20,Heard:_1u};
export const TownShape_Room$={make:(...a)=>new _d().$new(...a),fresh:()=>new _d()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3f;},get Contrast(){return _3g;},Several_String_Single_FuncOfCharSingle:_39,Several_Line_Single:_38,Lasts:_35,CapitalAt:_32,LightOf:_36,Against:_30,Darkest:_33};
export const WordsLaid_Line$={fresh:()=>new _p()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3i;},get Skull(){return _3j;},fresh:()=>new _r()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _t().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _t()};
export const PersonTurns$={Soft:_1b};
export const FaceNear$={fresh:()=>new _4()};
export const SolidWalk$={FaceKept:_1i,fresh:()=>new _8()};
export const WalkedLine$={At:_2z};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_v,GivesTo:_u};
export const Color$={fresh:()=>new _j()};
export const Vector3$={fresh:()=>new _l()};
export const OneBody$={Numbers:_13};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_19,Strides:_1a,Moves:_17,Leaps:_16,Bobs:_15};
export const OwnWalk_Seen$={fresh:()=>new _7()};
export const SailorSums$={FallenBy:_1e};
export const Vector2$={fresh:()=>new _k()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _b()};
export const TownShape$={fresh:()=>new _c()};
export const TownSounds$={fresh:()=>new _e()};
export const TownSounds_Clip$={fresh:()=>new _f()};
export const TownSounds_Sound$={fresh:()=>new _g()};
