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
constructor(){this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.ladderDownTimesAsFast=1;this.ladderPullsAtEachRung=0;this.ladderUp=0.8999999761581421;this.ladderUpLaden=0.550000011920929;this.ropeLadderPace=0.699999988079071;this.runTimesAsFast=1.75;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0;this.steersInAir=0;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.turnsRoundIn=0;this.walkPace=3.200000047683716;}
}
class _1{
constructor(){this.deckPace=1.5;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.keepsToGround=0;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesByStepsAt=0.8999999761581421;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _p();this.climbedTo=0;this.fly=new _p();this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _p();this.leapt=false;this.moving=0;this.offGround=0;this.pace=new _p();this.rise=0;this.stroke=0;this.swimming=false;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _p();this.faces=new _p();this.foot=new _p();this.head=new _p();this.past=new _p();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _39(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _p().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _39(this.On(g),_37(this.faces,0.20000000298023224));
}
}
get Length(){{return _39(this.head,this.foot).magnitude;
}
}
On(g){{return _38(this.foot,_37(this.Along,_2f(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _p();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _7{
constructor(){this.At=0;this.Climbing=false;this.On=new _4();this.cameOffTheFloor=false;this.pace=new _6();this.since=0.3499999940395355;}
Climbs(j,l,i,h,m){{if(!this.Climbing){return 0;
}if((h||!_10(i))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_2c(j)>=0.10000000149011612)));
let k=(this.cameOffTheFloor?(-_2c(j)):_11(j,l));
(this.At=$f(this.At + $f($f(k*_12(this.pace,k,(i>0),this.At))*m)));
if(((k>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((k<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_2f(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(n){{(this.Climbing=false);
(this.since=0);
(this.At=_2f(this.At,0,this.On.Length));
return n;
}
}
Onto(n){let $1;{return($1=n,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(o,p,q){{(this.On=o);
(this.At=_2f(p,0,o.Length));
(this.cameOffTheFloor=q);
(this.Climbing=true);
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
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _p();this.laden=false;this.pushed=new _p();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _a();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _b{
constructor(){this.before=new _p();this.stand=new $Table();this.stepped=false;this.wished=new _p();}
Given(t){let $1,$2;{let r;let s=0;
if(($2=this.stand.read(t,($1={v:null}),null),(r=$1.v),$2)){{let u=0;
for(;(u<r.at.length);(u=(u + 1|0))){(s=_2n(s,$at(r.room,u).given));
}}
}return s;
}
}
Stand(t,p,c){let $1,$2;{let r;if(((p==null)||(p.length===0))){this.stand.delete(t);
return;
}
if(!($2=this.stand.read(t,($1={v:null}),null),(r=$1.v),$2)){this.stand.set(t,(r=new _d()));
}(r.at=p);
(r.faces=c);
if((r.room.length<p.length)){(r.room=$sized(r.room,p.length,()=>new _c(),true));
}}
}
Step(p,v,m,D,A){let $1,$2,$3;{if((this.stand.size===0)){return v;
}let w=new _o().$new(v.x,v.z).magnitude;
let x=((this.stepped&&(w>9.999999747378752E-06))&&(new _o().$new($f(p.x - this.before.x),$f(p.z - this.before.z)).magnitude<$f(0.30000001192092896*new _o().$new(this.wished.x,this.wished.z).magnitude)));
let y=null;
for(let r of this.stand.values()){{{let u=0;
for(;(u<r.at.length);(u=(u + 1|0))){let z=$at(r.room,u);
if((z.met&&x)){(z.stuck=$f(z.stuck + m));
if(((z.stuck>0.10000000149011612)&&!z.turned)){($1=[true,(-z.side|0),0],(z.turned=$1[0]),(z.side=$1[1]),(z.stuck=$1[2]));
}else{if((z.turned&&((y??(y=((A==null)||A(_3a(v,w)))))===true))){(z.given=_2p(2,$f(z.given + $f(m /((z.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!z.met){($2=[_2n(0,$f(z.given - $f(m / 1.2000000476837158))),0,(z.turned&&(z.given>0))],(z.given=$2[0]),(z.stuck=$2[1]),(z.turned=$2[2]));
}}(z.met=false);
}
}
}}
($3=[p,v,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let B=0;
for(;(B<2);(B=(B + 1|0))){for(let r of this.stand.values()){{{let u=0;
for(;(u<r.at.length);(u=(u + 1|0))){let z=$at(r.room,u);
if((_2c($f($at(r.at,u).y - p.y))>1.399999976158142)){continue;
}if((r.faces !=null)){let C=$at(r.faces,u);
(v=_1p(p,v,C.at,_1r($f($f(C.at.y - p.y)- D),z.given),$f(2*m),z));
}
(v=_1p(p,v,$at(r.at,u),_1q(z.given),$f(2*m),z));
}
}
}}
}}
return v;
}
}
}
class _c{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _c();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _d{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _c());}
}
class _e{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _e();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _f{
constructor(){this.canopies=[];this.rooms=[];}
}
class _g{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _g();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(F){{let E=this.Inside(F);
return((((Math.abs($at(E,0))<=$at(this.size,0))&&(Math.abs($at(E,2))<=$at(this.size,2)))&&($at(E,1)>=(-0.3)))&&($at(E,1)<=$at(this.size,1)));
}
}
Inside(F){{let G=($at(F,0)- $at(this.at,0));
let H=($at(F,2)- $at(this.at,2));
return [((G*this.cos)-(H*this.sin)),($at(F,1)- $at(this.at,1)),((G*this.sin)+(H*this.cos))];
}
}
$new(p,I,J,K,L){{(this.at=p);
(this.size=I);
(this.sin=J);
(this.cos=K);
(this.doors=L);
}
return this;}
}
class _h{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _i{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _j{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _k{
constructor(){this.At=new _p();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(O,v,m){let $1,$2,$3;{let M,N;(this.Rise=_1n(this.Rise,m,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(O,_38(v,_37(_3b(),$f(this.Rise*m))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(M=$1.v),(N=$2.v),$3));
if(((this.Rise>0)&&N)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_39(this.At,O).sqrMagnitude<9.999999974752427E-07))?$f(this.still + m):0));
(this.InAir=((this.Rise>0)||(!M&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(O,v,P,Q,R,S,m){{(this.Rise=P);
(this.InAir=Q);
(this.At=O);
if((Q||R)){if(R){(this.Rise=S);
}this.Flies(O,v,m);
}
else{this.Walks(O,v);
}(this.Lift=$f((((Q||R)||this.InAir)?this.Lift:_2f($f($f(this.Lift + O.y)- this.At.y),(-0.5),0.5))*_2j($f((-m)/ _2n(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(O,v){let $1,$2,$3;{let T=O;
let s=(-1);
let U=_1k(v).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let V of this.lifts){{let W=this.moves(O,v,V,($1={v:null}),($2={v:null}));
let X=_1k(_39(W,O)).magnitude;
if((X>$f(s + 9.999999747378752E-05))){($3=[W,X],(T=$3[0]),(s=$3[1]));
}if((X>=$f(U*this.numbers.slidesByStepsAt))){break;
}}
}
return T;
}
}
$new(Y,Z){{(this.moves=Y);
(this.numbers=(Z??new _1()));
}
return this;}
Walks(O,v){let $1,$2,$3;{let M;let aa=this.Strode(O,v);
let ab=($3=this.moves(aa,_37(_36(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(M=$1.v),$3);
(this.At=(M?ab:aa));
(this.InAir=!M);
(this.Rise=0);
}
}
}
class _l{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _l();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _m{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _m();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _n{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _n();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(z,ac,ad,ae){{(this.r=z);
(this.g=ac);
(this.b=ad);
(this.a=ae);
}
return this;}
get linear(){{return new _n().$new_Single_Single_Single_Single(_2k(this.r),_2k(this.g),_2k(this.b),this.a);
}
}
}
class _o{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _o();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let af=this.magnitude;
if((af>9.999999747378752E-06)){this.$set(_2z($copy(this),af));
}else{this.$set(_30());
}}
}
$new(G,ag){{(this.x=G);
(this.y=ag);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let ah=new _o().$new(this.x,this.y);
ah.Normalize();
return ah;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _p{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _p();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(G,ag,H){{(this.x=G);
(this.y=ag);
(this.z=H);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _35(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _q{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _q();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(ai){{let ae=_2n(0,$f($f(_2c($f(this.x - ai.x))- this.w)- ai.w));
let ad=_2n(0,$f($f(_2c($f(this.y - ai.y))- this.h)- ai.h));
return _2s($f($f(ae*ae)+ $f(ad*ad)));
}
}
In(aj){{return(($f(_2c(this.x)- this.w)<$f(aj*0.5))&&($f(_2c(this.y)- this.h)<0.5));
}
}
Over(ai){{return $f(_2n(0,$f(_2p($f(this.x + this.w),$f(ai.x + ai.w))- _2n($f(this.x - this.w),$f(ai.x - ai.w))))*_2n(0,$f(_2p($f(this.y + this.h),$f(ai.y + ai.h))- _2n($f(this.y - this.h),$f(ai.y - ai.h)))));
}
}
}
class _r{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _s{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _s();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _t{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _u{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _u();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _v{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _p();this.hem=0;this.placed=false;this.pos=new _o();this.share=0;this.side=0;this.size=(-1);this.x=new _w();this.xs=[];this.y=new _w();this.ys=[];}
Best(ak,aq,ap){let $1,$2,$3,$4;{$sorts(ak,((ae,ad)=>{{return $less(ae[0],ad[0]);
}
}));
let al=Infinity;
{let u=0;
for(;((u<ak.length)&&(u<10));(u=(u + 1|0))){let p,ad,am,an;let ao=$f($at(ak,u)[0] +((($1=ap)==null?null:$1($at(ak,u)[1]))??0));
if((ao>=al)){continue;
}(al=ao);
($2=$at(ak,u),(p=$2[1]),(ad=$2[2]),(am=$2[3]),(an=$2[4]));
($3=[ad,am,an],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3p(p.x,p.w,aq.x,aq.w),_3p(p.y,p.h,aq.y,aq.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(o,as_,ar,aq,av,au,ap){let $1;{let ak=[];
for(let ad of _3m(o,$f($f($f($f(ar.aspect - 0.07999999821186066)*as_)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let am of _3y){{let r,at;if(((am<1)&&($f(au*am)<0.025974001735448837))){continue;
}($1=this.Sized(ad,au,am,as_,ar.aspect),(r=$1[0]),(at=$1[1]));
this.Weigh(ak,ad,r,at,am,aq,av,ar.aspect);
}
}
}}
this.Best(ak,aq,ap);
}
}
Hang(r,at,ar,aw,c,m){let $1;{let aq=ar.Box(aw.at,_3x,aw.size);
if((!this.placed||(this.aspect !==ar.aspect))){let ak=[];
this.Weigh(ak,null,r,at,1,aq,c,ar.aspect);
if((ak.length===0)){return null;
}this.Best(ak,aq,null);
(this.aspect=ar.aspect);
}
let ax=this.Keep(new _o().$new(this.x.At(r,aq.x,aq.w),this.y.At(at,aq.y,aq.h)),r,at,aq,c,ar.aspect);
(this.pos=(this.placed?_2u(this.pos,ax,$f(1 - _2j($f((-5)*m)))):ax));
(this.placed=true);
let p=this.Keep(this.pos,r,at,aq,c,ar.aspect);
return($1=new _q(),($1.x=p.x),($1.y=p.y),($1.w=r),($1.h=at),($1.ahead=aq.ahead),($1.far=aq.far),($1.much=1),$1);
}
}
Keep(ax,r,at,aq,av,aj){let $1,$2,$3;{let ay=_2n(0,$f($f($f(aj*0.5)- 0.03999999910593033)- r));
let az=_2n(0,$f(0.46000000834465027 - at));
let aA=($1=new _q(),($1.x=_2f(ax.x,(-ay),ay)),($1.y=_2f(ax.y,(-az),az)),($1.w=r),($1.h=at),$1);
if((_3o(aA,av)<=0)){return new _o().$new(aA.x,aA.y);
}this.Rooms(r,at,aq,av,aj,aA);
let al=Infinity;
let T=new _o().$new(aA.x,aA.y);
for(let aB of this.xs){{for(let aC of this.ys){{let aD=_3o(($2=new _q(),($2.x=aB),($2.y=aC),($2.w=r),($2.h=at),$2),av);
let ao=$f($f($f(aD*4000)+((aD>0)?60:0))+ new _o().$new($f(aB - aA.x),$f(aC - aA.y)).magnitude);
if((ao<al)){($3=[ao,new _o().$new(aB,aC)],(al=$3[0]),(T=$3[1]));
}}
}
}}
return T;
}
}
PlaceLine(o,as_,ar,aw,c,I,m,ap){let $1,$2,$3;{let r,at,aE;(this.head=((this.placed&&(_39(aw.at,this.head).magnitude<1))?_32(this.head,aw.at,$f(1 - _2j($f((-9)*m)))):aw.at));
let aq=ar.Box(this.head,_3x,aw.size);
let av=c;
let aF=$copy(ar.Box(aw.at,_3w,$f(aw.size*1.1200000047683716)));
(aF.much=3);
if(aF.In(ar.aspect)){av.push($copy(aF));
}let au=_3g(aq.far,ar.tall,I);
if((((this.block==null)||(this.aspect !==ar.aspect))||(this.size !==I))){this.Choose(o,as_,ar,aq,av,au,ap);
}($1=[I,ar.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,au,this.share,as_,ar.aspect),(r=$2[0]),(at=$2[1]),(aE=$2[2]));
(this.em=aE);
let ax=this.Keep(new _o().$new(this.x.At(r,aq.x,aq.w),this.y.At(at,aq.y,aq.h)),r,at,aq,av,ar.aspect);
if(!this.placed){(this.pos=ax);
}(this.placed=true);
let aG=((_2y(ax,this.pos).magnitude<0.029999999329447746)?ax:_2u(this.pos,ax,$f(1 - _2j($f((-14)*m)))));
(this.pos=this.Keep(aG,r,at,aq,av,ar.aspect));
return($3=new _q(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=r),($3.h=at),($3.ahead=aq.ahead),($3.far=aq.far),($3.much=1),$3);
}
}
Rooms(r,at,aq,av,aj,aL){let $1;{let aH;const aI=(ah)=>{{this.xs.push(_2f(ah,(-ay),ay));
return;
}
};
const aJ=(ah)=>{{this.ys.push(_2f(ah,(-az),az));
return;
}
};
const aK=(ad)=>{{{let an=(-1);
for(;(an<2);(an=(an + 2|0))){aI($f(ad.x + $f($f(an)*$f($f(ad.w + r)+ 0.012000000104308128))));
aJ($f(ad.y + $f($f(an)*$f($f(ad.h + at)+ 0.012000000104308128))));
}
}
return;
}
};
let ay=$f($f($f(aj*0.5)- 0.03999999910593033)- r);
let az=$f(0.46000000834465027 - at);
(this.xs.length=0);
(this.ys.length=0);
if(((ay<0)||(az<0))){return;
}aK(aq);
aI(aq.x);
aJ($f(aq.y - $f(0.6000000238418579*aq.h)));
aJ(aq.y);
aJ($f(aq.y + $f(0.5*aq.h)));
for(let ad of av){{aK(ad);
}}
if(($1=aL,($1 !=null&&((aH=$1),true)))){aI(aH.x);
aJ(aH.y);
}
{let am=(-2);
for(;(am<3);(am=(am + 1|0))){aI($f($f($f(am)*0.5)*ay));
aJ($f($f($f(am)*0.5)*az));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(ad,au,am,as_,aj){{let aE=$f(_2n(_2p($f(au*am),$f($f($f(aj - 0.07999999821186066)/ $f(ad.wide + $f(2*this.hem)))*as_)),0.026000000536441803)/ as_);
return [$f($f($f(ad.wide*0.5)+ this.hem)*aE),$f($f($f(ad.High*0.5)+ this.hem)*aE),aE];
}
}
Weigh(ak,ad,r,at,am,aq,av,aj){let $1;{this.Rooms(r,at,aq,av,aj,null);
for(let aB of this.xs){{for(let aC of this.ys){{let p=($1=new _q(),($1.x=aB),($1.y=aC),($1.w=r),($1.h=at),($1.ahead=aq.ahead),($1.far=aq.far),$1);
let aD=_3o(p,av);
let an=(($f(aB - r)>=$f(aq.x + aq.w))?1:(($f(aB + r)<=$f(aq.x - aq.w))?(-1):0));
let M=($f(aC + at)<=$f(aq.y - $f(aq.h*0.5)));
let aA=(aq.far<1.7000000476837158);
let ao=$f($f($f($f($f($f($f($f($f($f($f(aD*4000)+((aD>0)?60:0))+ $f(p.Apart(aq)*7))+ $f(_2n(0,$f($f(2*r)- $f(aj*0.6200000047683716)))*1.5))+((ad==null)?0:$f($f($f(_2o(0,(ad.lines - 3|0)))*0.11999999731779099)+ $f(ad.uneven*0.30000001192092896))))+ $f($f(1 - am)*3))+((an !==0)?$f(_2c($f(aC - aq.y))*0.800000011920929):(M?0.1599999964237213:0.10000000149011612)))+(((aA&&(an===0))&&!M)?6:0))+(((aA&&(an !==0))&&($f(aC - at)>aq.y))?2:0))-(((an !==0)&&(((aq.x>0)?(-1):1)===an))?0.05000000074505806:0))+ $f(_2c(aB)*0.05000000074505806));
ak.push([ao,p,ad,am,an]);
}
}
}}
}
}
}
class _w{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _w();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(aN,ad,aM){{return((this.s !==0)?$f(ad + $f($f(this.s)*$f($f(aM + aN)+ this.gap))):$f(ad + $f(this.gap*aM)));
}
}
}
class _x{
constructor(){this.ahead=new _p();this.aspect=0;this.eye=new _p();this.right=new _p();this.tall=0;this.up=new _p();}
$copy(){const o=new _x();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(p,aN,I){let $1,$2,$3;{let aO=_39(p,this.eye);
let aP=_31(aO,this.ahead);
let G=_31(aO,this.right);
let ag=_31(aO,this.up);
let am=$f(I / $f($f(2*this.tall)*_2n($f(aP - 0.09000000357627869),0.10000000149011612)));
let ad=($1=new _q(),($1.w=$f(aN.x*am)),($1.h=$f(aN.y*am)),($1.ahead=aP),($1.far=aO.magnitude),($1.much=1),$1);
if((aP>0.11999999731779099)){($2=[$f(G / $f($f(aP*2)*this.tall)),$f(ag / $f($f(aP*2)*this.tall))],(ad.x=$2[0]),(ad.y=$2[1]));
}else{($3=[((G<0)?(-9):9),_2f($f(ag / $f($f(_2n(_2c(G),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ad.x=$3[0]),(ad.y=$3[1]));
}return ad;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(aQ,aR,aS,V,aT,aj){let $1;{($1=[aQ,aR,aS,V,aT,aj],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _y(p,aU,aW){{let O=new _o().$new($f(p.x - aU.x),$f(p.z - aU.z));
let aV=_2d(O.x,O.y);
let al=$f(O.magnitude + 0.03999999910593033);
{let am=0;
for(;(am<2);(am=(am + 1|0))){for(let ae of _3q){{let aq=_2v(new _o().$new(_2r($f(aV + ae)),_2i($f(aV + ae))),((am===0)?0.44999998807907104:0.30000001192092896));
if((((_2w(O,aq).magnitude>al)&&aW($f(p.x + $f(aq.x*0.5)),$f(p.z + $f(aq.y*0.5))))&&aW($f(p.x + aq.x),$f(p.z + aq.y)))){return aq;
}}
}
}}
return null;
}
}
function _z(p,aY,aZ,aU){{let W=new _o().$new($f(aU.x - p.x),$f(aU.z - p.z));
let aX=W.magnitude;
if(((((aX>2.3499999046325684)||(_2c($f(aU.y - p.y))>1.600000023841858))||(_2t(W,aY)<=0))||(_2c($f($f(W.x*aY.y)- $f(W.y*aY.x)))>=0.8999999761581421))){return 1;
}return _2h($f($f($f(aX - 1.2000000476837158)- $f(aZ*0.029999999329447746))/ 0.5499999523162842));
}
}
function _10(i){{return(i<2);
}
}
function _11(j,l){{return((_2c(j)<0.10000000149011612)?0:((l>32)?(-j):j));
}
}
function _12(F,k,ba,p){{let aZ=(ba?F.upLaden:F.up);
if((k<0)){(aZ=$f(aZ*F.downTimesAsFast));
}return((F.pullsAtEachRung<=0)?aZ:$f(aZ*$f(1 - $f(F.pullsAtEachRung*_2i($f($f($f(p / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _13(bi,aH,bg,bc){let $2,$3,$4;{const bb=()=>{let $1;{return $f(aH.syllable*$f(1 + $f(aH.spread*$f($f(2*bc(($1=bd,(bd=($1 + 1|0)),$1)))- 1))));
}
};
let be=[];
let g=aH.before;
let bd=0;
{let am=0;
for(;(am<$i(aH.lead));(am=(am + 1|0))){let bf=bb();
be.push(($2=new _9(),($2.at=g),($2.seconds=bf),($2.pitch=bg),($2.loud=$f(aH.loud*0.5)),$2));
(g=$f(g + bf));
}
}
if((aH.lead>0)){(g=$f(g + aH.leadGap));
}let bh=_16(bi);
let bj=0;
{let bk=0;
for(;(bk<bh.length);(bk=(bk + 1|0))){let bl,bm;($3=$at(bh,bk),(bl=$3[0]),(bm=$3[1]));
let bn=0;
for(let r of bl){{(bn=(bn + _18(r)|0));
}}
let p=0;
{let bo=0;
for(;(bo<bl.length);(bo=(bo + 1|0))){let bp=_18($at(bl,bo));
let bq=_17($at(bl,bo));
let br=((bp===1)&&_14($at(bl,bo)));
{let am=0;
for(;(am<bp);(am=(am + 1|0)),(p=(p + 1|0))){let bf=bb();
let bs=((aH.stress==="first")?(am===0):((aH.stress==="last")?(am===(bp - 1|0)):false));
let bt=((bn - 1|0)- p|0);
let l=bg;
if((bm&&(bt<2))){(l=$f(l + $f($f(aH.question*$f((2 - bt|0)))/ 2)));
}else{if((!bm&&(bt<3))){(l=$f(l + $f($f(aH.fall*$f((3 - bt|0)))/ 3)));
}}let bu=$f($f(aH.loud*((bs||(aH.stress==="even"))?1:0.75))*((Math.imul(p,2)>=bn)?aH.second:1));
be.push(($4=new _9(),($4.at=g),($4.seconds=bf),($4.pitch=l),($4.loud=bu),($4.stressed=bs),($4.small=br),($4.ends=(bt===0)),($4.word=bj),($4.sentence=bk),($4.onset=$at(bq,am)[0]),($4.vowel=$at(bq,am)[1]),$4));
(g=$f(g + bf));
}
}
(bj=(bj + 1|0));
if((bo<(bl.length - 1|0))){(g=$f(g + aH.wordGap));
if(_1s($at(bl,bo))){(g=$f(g + aH.afterNumber));
}}
}
}
if((bk<(bh.length - 1|0))){(g=$f(g + aH.sentenceGap));
}}
}
return be;
}
}
function _14(bv){{return Murmur_smallWords.has($trim($lower(bv),[46,44,63,33,59,58,39]));
}
}
function _15(be){{return((be.length===0)?0:$at(be,(be.length - 1|0)).End);
}
}
function _16(bw){{let ak=[];
let bi=[];
for(let bx of bw.split($char(32))){{if((bx.length===0)){continue;
}if((_18(bx)>0)){bi.push(bx);
}let by=$code(bx,(bx.length - 1|0));
if((((by===46)||(by===63))||(by===33))){if((bi.length>0)){ak.push([bi,(by===63)]);
}(bi=[]);
}
}
}
if((bi.length>0)){ak.push([bi,false]);
}return ak;
}
}
function _17(bv){{let ak=[];
for(let bz of $lower(bv).split($char(45))){{let ax=_18(bz);
let O=ak.length;
let bA=32;
let e=32;
for(let bB of $chars(bz)){{if(!$letter(bB)){continue;
}if(("aeiouy".indexOf($char(bB))<0)){(bA=bB);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ak.length - O|0)<ax)){ak.push([bA,bB]);
}(bA=32);
}
}(e=bB);
}
}
{while((((ak.length - O|0)<ax))){ak.push([bA,101]);
}}
}
}
return ak;
}
}
function _18(bv){{let bd=0;
for(let bz of $lower(bv).split($char(45))){{let bC=0;
let bD=0;
let bE=false;
for(let bB of $chars(bz)){{if(!$letter(bB)){continue;
}(bD=(bD + 1|0));
let ah=("aeiouy".indexOf($char(bB))>=0);
if((ah&&!bE)){(bC=(bC + 1|0));
}(bE=ah);
}
}
if((bD===0)){continue;
}let bF=$text($chars(bz).filter((v)=>$letter(v)));
if((((bC>1)&&bF.endsWith("e"))&&!bF.endsWith("le"))){(bC=(bC - 1|0));
}(bd=(bd + Math.max(1,bC)|0));
}
}
return bd;
}
}
function _19(bG){{let F=new _6();
if(!bG){return F;
}let C=new _0();
(F.up=C.ladderUp);
(F.upLaden=C.ladderUpLaden);
(F.downTimesAsFast=C.ladderDownTimesAsFast);
(F.pullsAtEachRung=C.ladderPullsAtEachRung);
return F;
}
}
function _1a(as_,bH){{return $f($f(4*as_)/ bH);
}
}
function _1b(bG){{let bd=new _1();
if(!bG){return bd;
}let C=new _0();
(bd.walkPace=C.walkPace);
(bd.runTimesAsFast=C.runTimesAsFast);
(bd.startsIn=C.startsIn);
(bd.stopsIn=C.stopsIn);
(bd.turnsRoundIn=C.turnsRoundIn);
(bd.jumpSpeed=_1a(C.jumpHigh,C.jumpHangs));
(bd.fallsBy=_1c(C.jumpHigh,C.jumpHangs));
(bd.jumpLateBy=C.jumpLateBy);
(bd.jumpEarlyBy=C.jumpEarlyBy);
(bd.steersInAir=C.steersInAir);
(bd.keepsToGround=C.keepsToGround);
(bd.stepUp=C.stepUp);
(bd.slidesByStepsAt=C.slidesByStepsAt);
(bd.stepsEaseIn=C.stepsEaseIn);
(bd.hoistsUp=C.hoistsUp);
(bd.ropeLadderPace=C.ropeLadderPace);
(bd.headBobs=C.headBobs);
(bd.headBobsRound=C.headBobsRound);
return bd;
}
}
function _1c(as_,bH){{return $f($f(8*as_)/ $f(bH*bH));
}
}
function _1d(bd,an){{let bI=$f(an.stroke*2.5999999046325684);
let bJ=$f(bd.headBobs*_2c(_2r(bI)));
return((bd.headBobsRound<=0)?bJ:_2m(bJ,$f($f($f(bd.headBobs*an.moving)*0.5)*$f(1 - _2i($f(2*bI)))),bd.headBobsRound));
}
}
function _1e(bd,an,bK,bm,bN,m){{(an.askedJump=(bm?0:$f(an.askedJump + m)));
(an.offGround=(bK?0:$f(an.offGround + m)));
if(bK){(an.leapt=false);
}let bL=(bK||(((bd.jumpLateBy>0)&&!an.leapt)&&(an.offGround<=bd.jumpLateBy)));
let bM=(bm||((bd.jumpEarlyBy>0)&&(an.askedJump<=bd.jumpEarlyBy)));
if(((!bL||!bM)||(bN>=0.5))){return false;
}(an.leapt=true);
(an.askedJump=1000);
(an.jumpedFrom=an.at);
(an.jumpTop=an.at.y);
return true;
}
}
function _1f(an,v,bO,m){{(an.stroke=_1l(an.stroke,v,an.swimming));
(an.moving=_1o(an.moving,bO,m));
}
}
function _1g(bd,aZ,U,m){{let bP=aZ.magnitude;
let bQ=U.magnitude;
let bR=((bQ<$f(bP*0.5))?bd.stopsIn:((bP<0.009999999776482582)?bd.startsIn:_2m(bd.startsIn,bd.turnsRoundIn,$f($f(1 - $f(_31(aZ,U)/ _2n($f(bP*bQ),9.999999974752427E-07)))*0.5))));
if((bR<=0)){return U;
}return _34(aZ,U,$f($f($f(bd.walkPace*bd.runTimesAsFast)/ bR)*m));
}
}
function _1h(bd,bS,ba){{return(bS?$f(bd.runTimesAsFast*(ba?bd.runLadenShare:1)):1);
}
}
function _1i(bd,an,bU,bV,bW,m){{let bT=_1m(an.swimming,bU.hauls,bV,bU.strokesHard,bW,bU.wearySlows,bU.weary,bd.walkPace,_1h(bd,bU.runs,bU.laden),bU.going,bU.crouches,bd.wadePace,bU.depth);
let U=_37(bU.heading,bT);
if(!an.inAir){(an.pace=_1g(bd,an.pace,U,m));
(an.fly=_38(an.pace,bU.pushed));
}
else{if(((bd.steersInAir>0)&&(bU.heading.sqrMagnitude>0.009999999776482582))){(an.fly=_34(an.fly,U,$f(bd.steersInAir*m)));
}(an.pace=an.fly);
}
return _37(an.fly,m);
}
}
function _1j(G){{(G=_2h(G));
return $f($f(G*G)*$f(3 - $f(2*G)));
}
}
function _1k(ah){{return new _p().$new_Single_Single_Single(ah.x,0,ah.z);
}
}
function _1l(bX,v,bY){{return $f(bX + $f(v.magnitude*(bY?0.8999999761581421:0.75)));
}
}
function _1m(bY,bZ,ca,cb,bW,cc,cd,ce,cf,cg,aZ,ch,bN){{return $f(bZ*(bY?$f($f(ca*(cb?bW:1))*$f(1 - $f(cc*cd))):_2m($f($f($f(ce*cf)*cg)*aZ),ch,_2l(0.15000000596046448,1.100000023841858,bN))));
}
}
function _1n(P,m,aq,s){{return _2n($f(P - $f(aq*m)),(-s));
}
}
function _1o(ci,bO,m){{return _2m(ci,_2h(bO.magnitude),$f(1 - _2j($f((-m)/ 0.25))));
}
}
function _1p(p,v,cj,cm,cp,z){{let O=new _o().$new($f(p.x - cj.x),$f(p.z - cj.z));
let aq=new _o().$new(v.x,v.z);
let ck=O.magnitude;
let cl=aq.sqrMagnitude;
if((((cm<=0)||(cl<1.000000013351432E-10))||(_2t(O,aq)>=0))){return v;
}let cn=_2h($f((-_2t(O,aq))/ cl));
let al=_2w(O,_2v(aq,cn)).magnitude;
let co=_2p(cm,$f(ck + cp));
if((al>=$f(co - 9.999999747378752E-06))){return v;
}(z.met=true);
let aV=((ck>9.999999747378752E-05)?_2z(O,ck):_2x(aq.normalized));
let cq=new _o().$new(aV.y,(-aV.x));
let aZ=aq.magnitude;
let cr=_2t(aq,cq);
if(((z.side===0)||(!z.turned&&(_2c(cr)>$f(0.30000001192092896*aZ))))){(z.side=((cr<0)?(-1):1));
}if(($f(cr*$f(z.side))<$f(0.800000011920929*aZ))){(cr=$f($f(0.800000011920929*aZ)*$f(z.side)));
}let W=_2w(O,_2v(cq,cr));
if((W.magnitude<co)){(W=_2v(W.normalized,co));
}let cs=_2y(W,O);
let s=_2n(aZ,((ck<cm)?cp:0));
if((cs.magnitude>s)){(cs=_2v(cs.normalized,s));
}return new _p().$new_Single_Single_Single(cs.x,v.y,cs.y);
}
}
function _1q(ct){{return $f(0.46000000834465027*_2h($f(2 - ct)));
}
}
function _1r(V,ct){{let cu=_2s(_2n(0,$f(0.5625 - $f(V*V))));
let cv=$f(0.5600000023841858*_2p(1,$f(cu / 0.75)));
return((ct<=1)?_2m($f($f(cu + 0.11999999731779099)+ 0.03999999910593033),cv,ct):$f(cv*_2n(0,$f(2 - ct))));
}
}
function _1s(bv){{let r=$lower($trim(bv,[46,44,63,33,59,58]));
for(let bz of r.split($char(45))){{if(((bz.length>0)&&((((_3r.indexOf(bz)>0)||(_3s.indexOf(bz)>1))||(bz==="hundred"))||(bz==="thousand")))){return true;
}}}
return false;
}
}
function _1t(cx,cy){let $1;{let T=(-1);
let cw=0;
{let u=0;
for(;(u<cx.canopies.length);(u=(u + 1|0))){let bB=$at(cx.canopies,u);
if(($at(bB,1)<($at(cy,1)+ 1))){continue;
}let cz=_1u(((1.25 -(_21(($at(bB,0)- $at(cy,0)),($at(bB,2)- $at(cy,2)))/ $at(bB,3)))/ 0.65));
if((cz>cw)){($1=[u,cz],(T=$1[0]),(cw=$1[1]));
}}
}
return [T,cw];
}
}
function _1u(ah){{return Math.max(0,Math.min(1,ah));
}
}
function _1v(z,ae,ad,cA,cB){let $1;{let F=z.Inside(ae);
let E=z.Inside(ad);
($1=[0,1],(cA.v=$1[0]),(cB.v=$1[1]));
{let u=0;
for(;(u<3);(u=(u + 1|0))){let cC=((u===1)?(-0.3):(-$at(z.size,u)));
let cD=$at(z.size,u);
let aO=($at(E,u)- $at(F,u));
if((Math.abs(aO)<1E-06)){if((($at(F,u)<cC)||($at(F,u)>cD))){return false;
}continue;
}
let an=((cC - $at(F,u))/ aO);
let g=((cD - $at(F,u))/ aO);
(cA.v=Math.max(cA.v,Math.min(an,g)));
(cB.v=Math.min(cB.v,Math.max(an,g)));
}
}
return(cA.v<cB.v);
}
}
function _1w(cE){{return(16000*Math.pow(0.02812499925494194,cE));
}
}
function _1x(z,F){{let T=9;
for(let aO of z.doors){{(T=Math.min(T,_20(aO,F)));
}}
return T;
}
}
function _1y(cx,cy,p){let $1,$2,$3;{let cF=0;
for(let z of cx.rooms){{let cA,cB;if(!($3=_1v(z,cy,p,($1={v:null}),($2={v:null})),(cA=$1.v),(cB=$2.v),$3)){continue;
}for(let g of [cA,cB]){{if(((g<=0)||(g>=1))){continue;
}let cG=_1x(z,[($at(cy,0)+(($at(p,0)- $at(cy,0))*g)),($at(cy,1)+(($at(p,1)- $at(cy,1))*g)),($at(cy,2)+(($at(p,2)- $at(cy,2))*g))]);
if(z.Holds(cy)){(cG=Math.min(cG,_1x(z,cy)));
}(cF=(cF +(0.35 +(0.65*_1u(((cG - 0.8)/ 2.6))))));
}
}
if(((cF*0.75)>=1)){return 1;
}}
}
return(cF*0.75);
}
}
function _1z(aA,aX,aO,cI){{if((aO>=aX)){return 0;
}let cH=_1u(((aO -(aX*0.6))/(aX*0.4)));
return(((aO<=aA)?1:Math.pow((aA / aO),cI))*(1 -((cH*cH)*(3 -(2*cH)))));
}
}
function _20(ae,ad){{return Math.sqrt((((($at(ae,0)- $at(ad,0))*($at(ae,0)- $at(ad,0)))+(($at(ae,1)- $at(ad,1))*($at(ae,1)- $at(ad,1))))+(($at(ae,2)- $at(ad,2))*($at(ae,2)- $at(ad,2)))));
}
}
function _21(G,H){{return Math.sqrt(((G*G)+(H*H)));
}
}
function _22(cE){{return Math.pow(10,(((-12)*cE)/ 20));
}
}
function _23(cL,cx,cy,bP){let $7,$8,$9;{let cJ,cw;const cK=(u,cN,cO,cz)=>{let $1,$2,$3,$4,$5,$6;{let an=$at(cL.sounds,u);
let cm=(an.place==="round");
let cM=(cm||(an.place==="canopy"));
let p=(cm?cy:_27(cL,an,cN,(cO??new _l()),cy,cJ,cx));
if((p==null)){return;
}let bu=((((an.level*cz)*((($1=cO)==null?null:$1.loud)??1))*(cM?(cm?1:cw):_1z(an.near,an.far,_20(p,cy),an.steep)))*(an.wind?_2b(bP.clock):1));
if((bu<0.004)){return;
}let cE=(cM?(cP?0.75:0):_1y(cx,cy,p));
let cQ=(((!cP&&(cJ>=0))&&!cM)&&(_21(($at(p,0)- $at($at(cx.canopies,cJ),0)),($at(p,2)- $at($at(cx.canopies,cJ),2)))<$at($at(cx.canopies,cJ),3)));
(bu=(bu*(_22(cE)*(cQ?(1 +(0.25*cw)):1))));
if((bu<0.004)){return;
}let cR=(cM?0:(cP?0.12:(0.06 +((cQ?0.3:0.1)*cw))));
ak.push(($2=new _m(),($2.sound=u),($2.spot=cN),($2.k=((($3=cO)==null?null:$3.k)??0n)),($2.stroke=(cO !=null)),($2.clip=an.clip),($2.at=p),($2.loud=bu),($2.dull=cE),($2.wet=cR),($2.start=((($4=cO)==null?null:$4.start)??0)),($2.pitch=((($5=cO)==null?null:$5.pitch)??1)),($2.take=((($6=cO)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_1t(cx,cy),(cJ=$7[0]),(cw=$7[1]));
let cP=$list(cx.rooms).some((v)=>((z)=>{{return z.Holds(cy);
}
})(v));
let ak=[];
{let u=0;
for(;(u<cL.sounds.length);(u=(u + 1|0))){let an=$at(cL.sounds,u);
if((an.walks !=null)){continue;
}let cS=cL.clips.get(an.clip);
if(!Number.isNaN(an.when)){let X;let cT=(($8=bP.evening,($8 !=null&&((X=$8),true)))?(X - an.when):(-Infinity));
if(((cT>(-0.25))&&(cT<$at($at(cS.takes,0),1)))){cK(u,0,($9=new _l(),($9.k=BigInt(bP.jumps)),($9.start=(bP.clock - cT)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let cN=0;
for(;(cN<an.Spots);(cN=(cN + 1|0))){if(cS.Loops){cK(u,cN,null,(_28(an.hours,bP.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*bP.wet)):1)));
continue;
}
let cU=($most($list(cS.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let am of _29(cL,u,cN,(bP.clock - cU),(bP.clock + 0.25),bP)){{if(((am.start +($at($at(cS.takes,am.take),1)/ am.pitch))>bP.clock)){cK(u,cN,am,1);
}}}
}
}
}
}
return $list($list($then($order(ak,((ah)=>{{return ah.loud;
}
}),-1),((ah)=>{{return ah.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _24(cV,ae,ad,cW){{{let at=(((((((Math.imul((cV>>>0),374761393)>>>0)^(Math.imul((ae>>>0),668265263)>>>0))>>>0)^(Math.imul((ad>>>0),1274126177)>>>0))>>>0)^(Math.imul((cW>>>0),1103515245)>>>0))>>>0);
(at=(Math.imul(((at ^(at>>>15))>>>0),2246822519)>>>0));
(at=(Math.imul(((at ^(at>>>13))>>>0),3266489917)>>>0));
return(((at ^(at>>>16))>>>0)/ 4294967296);
}
}
}
function _25(o,F){let $1;{let T=$at(o,0);
let al=Infinity;
{let u=1;
for(;(u<o.length);(u=(u + 1|0))){let ae=$at(o,(u - 1|0));
let ad=$at(o,u);
let G=($at(ad,0)- $at(ae,0));
let ag=($at(ad,1)- $at(ae,1));
let H=($at(ad,2)- $at(ae,2));
let cX=((G*G)+(H*H));
let g=_1u((((($at(F,0)- $at(ae,0))*G)+(($at(F,2)- $at(ae,2))*H))/((cX===0)?1:cX)));
let E=[($at(ae,0)+(G*g)),($at(ae,1)+(ag*g)),($at(ae,2)+(H*g))];
let cY=_20(E,F);
if((cY<al)){($1=[E,cY],(T=$1[0]),(al=$1[1]));
}}
}
return T;
}
}
function _26(o,F){{return _20(_25(o,F),F);
}
}
function _27(cL,an,cN,bX,cy,cJ,cx){{if((an.at !=null)){return $at(an.at,cN);
}if((an.line !=null)){return _25(an.line,cy);
}if((an.paths !=null)){let ae=$at($at(an.paths,cN),0);
let ad=$at($at(an.paths,cN),1);
return [($at(ae,0)+(($at(ad,0)- $at(ae,0))*bX.along)),($at(ae,1)+(($at(ad,1)- $at(ae,1))*bX.along)),($at(ae,2)+(($at(ad,2)- $at(ae,2))*bX.along))];
}
if((cJ<0)){return null;
}let bB=$at(cx.canopies,cJ);
if((an.place !=="rim")){return [($at(bB,0)+(($at(cy,0)- $at(bB,0))*0.6)),$at(bB,1),($at(bB,2)+(($at(cy,2)- $at(bB,2))*0.6))];
}let aY=(Math.atan2(($at(cy,2)- $at(bB,2)),($at(cy,0)- $at(bB,0)))+(2.4*(_2a(cL.seed,BigInt(cJ),bX.k,9)- 0.5)));
return [($at(bB,0)+(Math.cos(aY)*$at(bB,3))),($at(cy,1)- 1.4),($at(bB,2)+(Math.sin(aY)*$at(bB,3)))];
}
}
function _28(cZ,da){{if((cZ==null)){return 1;
}let at=(((da % 24)+ 24)% 24);
{let u=0;
for(;(u<cZ.length);(u=(u + 1|0))){let ae=$at(cZ,u);
let ad=$at(cZ,$rem((u + 1|0),cZ.length));
let cU=((($at(ad,0)- $at(ae,0))+ 24)% 24);
let X=(((at - $at(ae,0))+ 24)% 24);
if((cU===0)){(cU=24);
}if((X<=cU)){return($at(ae,1)+((($at(ad,1)- $at(ae,1))*X)/ cU));
}}
}
return 0;
}
}
function _29(cL,u,cN,O,W,bP){let $1,$2;{let an=$at(cL.sounds,u);
let db=[];
let aF=BigInt((Math.imul(u,97)+ cN|0));
let dc=(($1=an.paths)==null?null:$at($1,cN));
let aP=((dc !=null)?(_20($at(dc,0),$at(dc,1))/ an.pace):((an.bout !=null)?$at(an.bout,0):0));
let cm=((aP>0)?(aP +((an.rests>=0)?an.rests:$at(an.bout,1))):0);
let cz=((_28(an.hours,bP.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*bP.wet)):1))*(an.stirred?bP.stirred:1));
let aN=(cL.clips.get(an.clip).takes.length>>1);
let dd=((an.pitch !=null)?$at(an.pitch,0):0.95);
let as_=((an.pitch !=null)?$at(an.pitch,1):1.06);
{let am=$l($dl(Math.floor((O / an.every)))- 1n);
for(;((Number(am)*an.every)<=W);(am=$l(am + 1n))){let de=((Number(am)+(an.loose*_2a(cL.seed,aF,am,1)))*an.every);
if(((de<O)||(de>W))){continue;
}let cl=0;
let df=_2a(cL.seed,aF,am,2);
if((cm>0)){let dg=(de +(cm*_2a(cL.seed,aF,0n,3)));
let dh=$dl(Math.floor((dg / cm)));
(cl=((dg -(Number(dh)*cm))/ aP));
if((cl>1)){continue;
}if((_2a(cL.seed,aF,dh,4)<0.5)){(cl=(1 - cl));
}(df=_2a(cL.seed,aF,dh,5));
}
if((df>=cz)){continue;
}db.push(($2=new _l(),($2.spot=cN),($2.k=am),($2.start=de),($2.along=cl),($2.take=((aN>0)?(Math.imul(Number(BigInt.asIntN(32,(am&1n))),aN)+ $i(Math.floor((_2a(cL.seed,aF,am,6)*aN)))|0):0)),($2.pitch=(dd +((as_ - dd)*_2a(cL.seed,aF,am,7)))),($2.loud=(0.72 +(0.28*_2a(cL.seed,aF,am,8)))),$2));
}
}
return db;
}
}
function _2a(cV,ae,ad,cW){{return _24(cV,Number(BigInt.asIntN(32,ae)),Number(BigInt.asIntN(32,ad)),cW);
}
}
function _2b(di){{return((0.62 +(0.24*Math.sin(((di*0.19)+(1.7*Math.sin((di*0.037)))))))+(0.14*Math.sin(((di*0.43)+ 2))));
}
}
function _2c(C){{return Math.abs(C);
}
}
function _2d(ag,G){{return $f(Math.atan2(ag,G));
}
}
function _2e(C){{return $f(Math.ceil(C));
}
}
function _2f(dj,dk,dl){{if((dj<dk)){(dj=dk);
}else{if((dj>dl)){(dj=dl);
}}return dj;
}
}
function _2g(dj,dk,dl){{if((dj<dk)){(dj=dk);
}else{if((dj>dl)){(dj=dl);
}}return dj;
}
}
function _2h(dj){{if((dj<0)){return 0;
}if((dj>1)){return 1;
}return dj;
}
}
function _2i(C){{return $f(Math.cos(C));
}
}
function _2j(dm){{return $f(Math.exp(dm));
}
}
function _2k(dj){{return((dj<=0.040449999272823334)?$f(dj / 12.920000076293945):_2q($f($f(dj + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _2l(ae,ad,dj){{return((ae !==ad)?_2h($f($f(dj - ae)/ $f(ad - ae))):0);
}
}
function _2m(ae,ad,g){{return $f(ae + $f($f(ad - ae)*_2h(g)));
}
}
function _2n(ae,ad){{return((ae>ad)?ae:ad);
}
}
function _2o(ae,ad){{return((ae>ad)?ae:ad);
}
}
function _2p(ae,ad){{return((ae<ad)?ae:ad);
}
}
function _2q(C,F){{return $f(Math.pow(C,F));
}
}
function _2r(C){{return $f(Math.sin(C));
}
}
function _2s(C){{return $f(Math.sqrt(C));
}
}
function _2t(dn,do_){{return $f($f(dn.x*do_.x)+ $f(dn.y*do_.y));
}
}
function _2u(ae,ad,g){{(g=_2h(g));
return new _o().$new($f(ae.x + $f($f(ad.x - ae.x)*g)),$f(ae.y + $f($f(ad.y - ae.y)*g)));
}
}
function _2v(ae,aO){{return new _o().$new($f(ae.x*aO),$f(ae.y*aO));
}
}
function _2w(ae,ad){{return new _o().$new($f(ae.x + ad.x),$f(ae.y + ad.y));
}
}
function _2x(ae){{return new _o().$new((-ae.x),(-ae.y));
}
}
function _2y(ae,ad){{return new _o().$new($f(ae.x - ad.x),$f(ae.y - ad.y));
}
}
function _2z(ae,aO){{return new _o().$new($f(ae.x / aO),$f(ae.y / aO));
}
}
function _30(){{return new _o().$new(0,0);
}
}
function _31(dn,do_){{return $f($f($f(dn.x*do_.x)+ $f(dn.y*do_.y))+ $f(dn.z*do_.z));
}
}
function _32(ae,ad,g){{(g=_2h(g));
return new _p().$new_Single_Single_Single($f(ae.x + $f($f(ad.x - ae.x)*g)),$f(ae.y + $f($f(ad.y - ae.y)*g)),$f(ae.z + $f($f(ad.z - ae.z)*g)));
}
}
function _33(dp){{return $f(Math.sqrt($f($f($f(dp.x*dp.x)+ $f(dp.y*dp.y))+ $f(dp.z*dp.z))));
}
}
function _34(dr,dq,ds){{let G=$f(dq.x - dr.x);
let ag=$f(dq.y - dr.y);
let H=$f(dq.z - dr.z);
let aX=$f($f($f(G*G)+ $f(ag*ag))+ $f(H*H));
if(((aX===0)||((ds>=0)&&(aX<=$f(ds*ds))))){return dq;
}let dt=$f(Math.sqrt(aX));
return new _p().$new_Single_Single_Single($f(dr.x + $f($f(G / dt)*ds)),$f(dr.y + $f($f(ag / dt)*ds)),$f(dr.z + $f($f(H / dt)*ds)));
}
}
function _35(dj){{let af=_33(dj);
return((af>9.999999747378752E-06)?_3a(dj,af):_3c());
}
}
function _36(){{return new _p().$new_Single_Single_Single(0,(-1),0);
}
}
function _37(ae,aO){{return new _p().$new_Single_Single_Single($f(ae.x*aO),$f(ae.y*aO),$f(ae.z*aO));
}
}
function _38(ae,ad){{return new _p().$new_Single_Single_Single($f(ae.x + ad.x),$f(ae.y + ad.y),$f(ae.z + ad.z));
}
}
function _39(ae,ad){{return new _p().$new_Single_Single_Single($f(ae.x - ad.x),$f(ae.y - ad.y),$f(ae.z - ad.z));
}
}
function _3a(ae,aO){{return new _p().$new_Single_Single_Single($f(ae.x / aO),$f(ae.y / aO),$f(ae.z / aO));
}
}
function _3b(){{return new _p().$new_Single_Single_Single(0,1,0);
}
}
function _3c(){{return new _p().$new_Single_Single_Single(0,0,0);
}
}
function _3d(cl,dv){{let cC=0;
let cD=(cl.length - 1|0);
{while((((cD - cC|0)>1))){let du=((cC + cD|0)/ 2|0);
if(($at(cl,du)<=dv)){(cC=du);
}else{(cD=du);
}}
}
let bf=$f($at(cl,cD)- $at(cl,cC));
return [cC,((bf>9.999999747378752E-06)?$f($f(dv - $at(cl,cC))/ bf):0)];
}
}
function _3e(ae,ad){{return $f($f(_2n(ae,ad)+ 0.05000000074505806)/ $f(_2p(ae,ad)+ 0.05000000074505806));
}
}
function _3f(o,d){let $1,$2;{let dw=new _r();
let ak=o.words;
let dx=o.wide;
let dy=o.space;
let dz=(-dy);
for(let dA of dx){{(dz=$f(dz + $f(dA + dy)));
}}
let G=0;
let dB=(-1);
let bv=0;
let dC=0;
let dD=0;
let dE=0;
{let u=0;
for(;(u<ak.length);(u=(u + 1|0))){let dF=((u>0)&&_3i($at(ak,(u - 1|0))));
if(dF){(dC=(dC + 1|0));
}if((((dB<0)||($f($f(G + dy)+ $at(dx,u))>d))||((dF&&(G>$f(d*0.44999998807907104)))&&(dz>$f(d*0.30000001192092896))))){if(((dB>=0)&&dF)){(dD=(dD + 1|0));
}(dB=(dB + 1|0));
dw.rows.push(0);
(G=(-dy));
(dE=0);
}
(G=$f(G + dy));
let dG=((_18($at(ak,u))>0)?bv:_2o(0,(bv - 1|0)));
dw.parts.push(($1=new _u(),($1.row=dB),($1.word=dG),($1.from=G),($1.to=$f(G + $at(dx,u))),$1));
if((o.advance==null)){(G=$f(G + $at(dx,u)));
}else{for(let bB of $chars($at(ak,u))){{dw.letters.push(($2=new _s(),($2.c=bB),($2.x=G),($2.row=dB),($2.word=dG),($2.part=u),$2));
(G=$f(G + o.advance(bB)));
}
}
}$put(dw.rows,dB,G);
(dz=$f(dz - $f($at(dx,u)+ dy)));
(dE=(dE + 1|0));
if((_18($at(ak,u))>0)){(bv=(bv + 1|0));
}}
}
(dw.lines=dw.rows.length);
for(let z of dw.rows){{(dw.wide=_2n(dw.wide,z));
}}
if((dw.lines>1)){(dw.uneven=$f($f(_2n(0,$f(0.550000011920929 - $f($back(dw.rows,1,$at)/ dw.wide)))+((dE<2)?0.30000001192092896:0))+(((dC>0)&&(dD===0))?0.25:0)));
}return dw;
}
}
function _3g(dv,aT,I){{let am=$at(_3t,_2g(I,0,(_3t.length - 1|0)));
return _2f($f($f(0.05999999865889549*am)/ $f($f(2*_2n(dv,0.10000000149011612))*aT)),_2p($f(0.026000000536441803*am),0.05000000074505806),0.05000000074505806);
}
}
function _3h(dH,dI){{return _2n(0.004000000189989805,$f($f($f(dH + 0.05000000074505806)/ $at(_3u,_2g(dI,0,(_3u.length - 1|0))))- 0.05000000074505806));
}
}
function _3i(bv){let $1;{return($1=$back(bv,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _3j(bi,dJ){{return $f($f(dJ + $f($f(bi.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _3k(bB){{return $f($f($f(0.2125999927520752*bB.linear.r)+ $f(0.7152000069618225*bB.linear.g))+ $f(0.0722000002861023*bB.linear.b));
}
}
function _3l(bl,dK){let $1;{let dA=($1=new _t(),($1.words=bl.split($char(32)).filter((v)=>v)),($1.space=$f(dK(32)*1.100000023841858)),($1.advance=dK),$1);
(dA.wide=$made(dA.words.length,()=>0));
{let u=0;
for(;(u<dA.words.length);(u=(u + 1|0))){for(let bB of $chars($at(dA.words,u))){{$put(dA.wide,u,$f($at(dA.wide,u)+ dK(bB)));
}}
}}
return dA;
}
}
function _3m(o,s){{const cK=(d)=>{{let ad=_3f(o,d);
if(((ad.wide<=$f(_2n(s,dL)+ 9.999999747378752E-05))&&!ak.some((v)=>((ai)=>{{return((ai.lines===ad.lines)&&(_2c($f(ai.wide - ad.wide))<0.0010000000474974513));
}
})(v)))){ak.push(ad);
}return;
}
};
let ak=[];
let dL=0;
let cX=_3f(o,1000000).wide;
for(let dA of o.wide){{(dL=_2n(dL,dA));
}}
for(let dM of _3v){{let dN=_2n(dL,_2p(dM,s));
cK($f(dN + 0.0010000000474974513));
cK($f(_2n(dL,_2p(dN,$f($f(cX / _2e($f(cX / dN)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return ak;
}
}
function _3n(bi,s,dK){{return _3m(_3l(bi,dK),s);
}
}
function _3o(ae,av){{let an=0;
for(let ad of av){{if(((_2c($f(ae.x - ad.x))<$f($f(ae.w + ad.w)- 9.999999974752427E-07))&&(_2c($f(ae.y - ad.y))<$f($f(ae.h + ad.h)- 9.999999974752427E-07)))){(an=$f(an + $f($f(ae.Over(ad)*ad.much)+ 9.999999974752427E-07)));
}}}
return an;
}
}
function _3p(ae,r,ad,aM){let $1,$2,$3;{return(($f(ae - r)>=$f($f(ad + aM)- 9.999999747378752E-06))?($1=new _w(),($1.s=1),($1.gap=_2n(0,$f($f($f(ae - r)- ad)- aM))),$1):(($f(ae + r)<=$f($f(ad - aM)+ 9.999999747378752E-06))?($2=new _w(),($2.s=(-1)),($2.gap=_2n(0,$f($f($f(ad - aM)- ae)- r))),$2):($3=new _w(),($3.gap=$f($f(ae - ad)/ aM)),$3)));
}
}
let _3q=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _3r=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3s=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3t=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3u=[10.5,13,17];
let _3v=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3w=new _o().$new(0.10000000149011612,0.12999999523162842);
let _3x=new _o().$new(0.12999999523162842,0.17000000178813934);
let _3y=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_18,Beats:_13,Seconds:_15};
export const TownHearing$={Most:12,Salted:97,Luck:_24,ShareAt:_28,Fall:_1z,Cutoff:_1w,CapOver:_1t,OffLine:_26,Strokes:_29,Heard:_23};
export const TownShape_Room$={make:(...a)=>new _g().$new(...a),fresh:()=>new _g()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3t;},get Contrast(){return _3u;},Several_String_Single_FuncOfCharSingle:_3n,Several_Line_Single:_3m,Lasts:_3j,CapitalAt:_3g,LightOf:_3k,Against:_3e,Darkest:_3h};
export const WordsLaid_Line$={fresh:()=>new _t()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3w;},get Skull(){return _3x;},fresh:()=>new _v()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _x().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _x()};
export const PersonTurns$={Soft:_1j};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_1r,fresh:()=>new _b()};
export const WalkedLine$={At:_3d};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_z,GivesTo:_y};
export const Color$={fresh:()=>new _n()};
export const Vector3$={fresh:()=>new _p()};
export const OneBody$={Numbers:_1b,Ladders:_19};
export const LadderWalk$={fresh:()=>new _7()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_1h,Strides:_1i,Moves:_1f,Leaps:_1e,Bobs:_1d};
export const OwnWalk_Seen$={fresh:()=>new _a()};
export const SailorSums$={FallenBy:_1n};
export const TownStride$={Slope:55,make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const Vector2$={fresh:()=>new _o()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _e()};
export const TownShape$={fresh:()=>new _f()};
export const TownSounds$={fresh:()=>new _h()};
export const TownSounds_Clip$={fresh:()=>new _i()};
export const TownSounds_Sound$={fresh:()=>new _j()};
