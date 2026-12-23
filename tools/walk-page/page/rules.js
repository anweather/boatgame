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
constructor(){this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.ladderDownTimesAsFast=1;this.ladderPullsAtEachRung=0;this.ladderUp=0.8999999761581421;this.ladderUpLaden=0.550000011920929;this.ropeLadderPace=0.699999988079071;this.runTimesAsFast=1.75;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0;this.steersInAir=0;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0;this.walkPace=3.200000047683716;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.divesDeepest=25;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.keepsToGround=0;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesByStepsAt=0.8999999761581421;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsFromDeep=1.25;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterSettlesIn=2.5;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _p();this.breath=1;this.climbedTo=0;this.floatAt=0;this.fly=new _p();this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _p();this.leapt=false;this.moving=0;this.offGround=0;this.pace=new _p();this.rise=0;this.settledWater=0;this.stroke=0;this.swimming=false;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _p();this.faces=new _p();this.foot=new _p();this.head=new _p();this.past=new _p();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _3q(this.head,this.foot).normalized;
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
FeetAt(g){{return _3q(this.On(g),_3o(this.faces,0.20000000298023224));
}
}
get Length(){{return _3q(this.head,this.foot).magnitude;
}
}
On(g){{return _3p(this.foot,_3o(this.Along,_2w(g,0,this.Length)));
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
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_2t(j)>=0.10000000149011612)));
let k=(this.cameOffTheFloor?(-_2t(j)):_11(j,l));
(this.At=$f(this.At + $f($f(k*_12(this.pace,k,(i>0),this.At))*m)));
if(((k>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((k<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_2w(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(n){{(this.Climbing=false);
(this.since=0);
(this.At=_2w(this.At,0,this.On.Length));
return n;
}
}
Onto(n){let $1;{return($1=n,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(o,p,q){{(this.On=o);
(this.At=_2w(p,0,o.Length));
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
for(;(u<r.at.length);(u=(u + 1|0))){(s=_34(s,$at(r.room,u).given));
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
}else{if((z.turned&&((y??(y=((A==null)||A(_3r(v,w)))))===true))){(z.given=_36(2,$f(z.given + $f(m /((z.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!z.met){($2=[_34(0,$f(z.given - $f(m / 1.2000000476837158))),0,(z.turned&&(z.given>0))],(z.given=$2[0]),(z.stuck=$2[1]),(z.turned=$2[2]));
}}(z.met=false);
}
}
}}
($3=[p,v,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let B=0;
for(;(B<2);(B=(B + 1|0))){for(let r of this.stand.values()){{{let u=0;
for(;(u<r.at.length);(u=(u + 1|0))){let z=$at(r.room,u);
if((_2t($f($at(r.at,u).y - p.y))>1.399999976158142)){continue;
}if((r.faces !=null)){let C=$at(r.faces,u);
(v=_26(p,v,C.at,_28($f($f(C.at.y - p.y)- D),z.given),$f(2*m),z));
}
(v=_26(p,v,$at(r.at,u),_27(z.given),$f(2*m),z));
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
Flies(O,v,m){let $1,$2,$3;{let M,N;(this.Rise=_1z(this.Rise,m,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(O,_3p(v,_3o(_3s(),$f(this.Rise*m))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(M=$1.v),(N=$2.v),$3));
if(((this.Rise>0)&&N)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_3q(this.At,O).sqrMagnitude<9.999999974752427E-07))?$f(this.still + m):0));
(this.InAir=((this.Rise>0)||(!M&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(P,m){{(this.hauled=(P?$f(this.hauled + m):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(O,v,Q,R,S,T,m){{(this.Rise=Q);
(this.InAir=R);
(this.At=O);
if((R||S)){if(S){(this.Rise=T);
}this.Flies(O,v,m);
}
else{this.Walks(O,v);
}(this.Lift=$f((((R||S)||this.InAir)?this.Lift:_2w($f($f(this.Lift + O.y)- this.At.y),(-0.5),0.5))*_30($f((-m)/ _34(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(O,v){let $1,$2,$3;{let U=O;
let s=(-1);
let V=_1q(v).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let W of this.lifts){{let X=this.moves(O,v,W,($1={v:null}),($2={v:null}));
let Y=_1q(_3q(X,O)).magnitude;
if((Y>$f(s + 9.999999747378752E-05))){($3=[X,Y],(U=$3[0]),(s=$3[1]));
}if((Y>=$f(V*this.numbers.slidesByStepsAt))){break;
}}
}
return U;
}
}
$new(Z,aa){{(this.moves=Z);
(this.numbers=(aa??new _1()));
}
return this;}
Walks(O,v){let $1,$2,$3;{let M;let ab=this.Strode(O,v);
let ac=($3=this.moves(ab,_3o(_3n(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(M=$1.v),$3);
(this.At=(M?ac:ab));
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
$new_Single_Single_Single_Single(z,ad,ae,af){{(this.r=z);
(this.g=ad);
(this.b=ae);
(this.a=af);
}
return this;}
get linear(){{return new _n().$new_Single_Single_Single_Single(_31(this.r),_31(this.g),_31(this.b),this.a);
}
}
}
class _o{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _o();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let ag=this.magnitude;
if((ag>9.999999747378752E-06)){this.$set(_3g($copy(this),ag));
}else{this.$set(_3h());
}}
}
$new(G,ah){{(this.x=G);
(this.y=ah);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let ai=new _o().$new(this.x,this.y);
ai.Normalize();
return ai;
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
$new_Single_Single_Single(G,ah,H){{(this.x=G);
(this.y=ah);
(this.z=H);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _3m(this);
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
Apart(aj){{let af=_34(0,$f($f(_2t($f(this.x - aj.x))- this.w)- aj.w));
let ae=_34(0,$f($f(_2t($f(this.y - aj.y))- this.h)- aj.h));
return _39($f($f(af*af)+ $f(ae*ae)));
}
}
In(ak){{return(($f(_2t(this.x)- this.w)<$f(ak*0.5))&&($f(_2t(this.y)- this.h)<0.5));
}
}
Over(aj){{return $f(_34(0,$f(_36($f(this.x + this.w),$f(aj.x + aj.w))- _34($f(this.x - this.w),$f(aj.x - aj.w))))*_34(0,$f(_36($f(this.y + this.h),$f(aj.y + aj.h))- _34($f(this.y - this.h),$f(aj.y - aj.h)))));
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
Best(al,ar,aq){let $1,$2,$3,$4;{$sorts(al,((af,ae)=>{{return $less(af[0],ae[0]);
}
}));
let am=Infinity;
{let u=0;
for(;((u<al.length)&&(u<10));(u=(u + 1|0))){let p,ae,an,ao;let ap=$f($at(al,u)[0] +((($1=aq)==null?null:$1($at(al,u)[1]))??0));
if((ap>=am)){continue;
}(am=ap);
($2=$at(al,u),(p=$2[1]),(ae=$2[2]),(an=$2[3]),(ao=$2[4]));
($3=[ae,an,ao],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_46(p.x,p.w,ar.x,ar.w),_46(p.y,p.h,ar.y,ar.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(o,at,as_,ar,aw,av,aq){let $1;{let al=[];
for(let ae of _43(o,$f($f($f($f(as_.aspect - 0.07999999821186066)*at)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let an of _4f){{let r,au;if(((an<1)&&($f(av*an)<0.025974001735448837))){continue;
}($1=this.Sized(ae,av,an,at,as_.aspect),(r=$1[0]),(au=$1[1]));
this.Weigh(al,ae,r,au,an,ar,aw,as_.aspect);
}
}
}}
this.Best(al,ar,aq);
}
}
Hang(r,au,as_,ax,c,m){let $1;{let ar=as_.Box(ax.at,_4e,ax.size);
if((!this.placed||(this.aspect !==as_.aspect))){let al=[];
this.Weigh(al,null,r,au,1,ar,c,as_.aspect);
if((al.length===0)){return null;
}this.Best(al,ar,null);
(this.aspect=as_.aspect);
}
let ay=this.Keep(new _o().$new(this.x.At(r,ar.x,ar.w),this.y.At(au,ar.y,ar.h)),r,au,ar,c,as_.aspect);
(this.pos=(this.placed?_3b(this.pos,ay,$f(1 - _30($f((-5)*m)))):ay));
(this.placed=true);
let p=this.Keep(this.pos,r,au,ar,c,as_.aspect);
return($1=new _q(),($1.x=p.x),($1.y=p.y),($1.w=r),($1.h=au),($1.ahead=ar.ahead),($1.far=ar.far),($1.much=1),$1);
}
}
Keep(ay,r,au,ar,aw,ak){let $1,$2,$3;{let az=_34(0,$f($f($f(ak*0.5)- 0.03999999910593033)- r));
let aA=_34(0,$f(0.46000000834465027 - au));
let aB=($1=new _q(),($1.x=_2w(ay.x,(-az),az)),($1.y=_2w(ay.y,(-aA),aA)),($1.w=r),($1.h=au),$1);
if((_45(aB,aw)<=0)){return new _o().$new(aB.x,aB.y);
}this.Rooms(r,au,ar,aw,ak,aB);
let am=Infinity;
let U=new _o().$new(aB.x,aB.y);
for(let aC of this.xs){{for(let aD of this.ys){{let aE=_45(($2=new _q(),($2.x=aC),($2.y=aD),($2.w=r),($2.h=au),$2),aw);
let ap=$f($f($f(aE*4000)+((aE>0)?60:0))+ new _o().$new($f(aC - aB.x),$f(aD - aB.y)).magnitude);
if((ap<am)){($3=[ap,new _o().$new(aC,aD)],(am=$3[0]),(U=$3[1]));
}}
}
}}
return U;
}
}
PlaceLine(o,at,as_,ax,c,I,m,aq){let $1,$2,$3;{let r,au,aF;(this.head=((this.placed&&(_3q(ax.at,this.head).magnitude<1))?_3j(this.head,ax.at,$f(1 - _30($f((-9)*m)))):ax.at));
let ar=as_.Box(this.head,_4e,ax.size);
let aw=c;
let aG=$copy(as_.Box(ax.at,_4d,$f(ax.size*1.1200000047683716)));
(aG.much=3);
if(aG.In(as_.aspect)){aw.push($copy(aG));
}let av=_3x(ar.far,as_.tall,I);
if((((this.block==null)||(this.aspect !==as_.aspect))||(this.size !==I))){this.Choose(o,at,as_,ar,aw,av,aq);
}($1=[I,as_.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,av,this.share,at,as_.aspect),(r=$2[0]),(au=$2[1]),(aF=$2[2]));
(this.em=aF);
let ay=this.Keep(new _o().$new(this.x.At(r,ar.x,ar.w),this.y.At(au,ar.y,ar.h)),r,au,ar,aw,as_.aspect);
if(!this.placed){(this.pos=ay);
}(this.placed=true);
let aH=((_3f(ay,this.pos).magnitude<0.029999999329447746)?ay:_3b(this.pos,ay,$f(1 - _30($f((-14)*m)))));
(this.pos=this.Keep(aH,r,au,ar,aw,as_.aspect));
return($3=new _q(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=r),($3.h=au),($3.ahead=ar.ahead),($3.far=ar.far),($3.much=1),$3);
}
}
Rooms(r,au,ar,aw,ak,aM){let $1;{let aI;const aJ=(ai)=>{{this.xs.push(_2w(ai,(-az),az));
return;
}
};
const aK=(ai)=>{{this.ys.push(_2w(ai,(-aA),aA));
return;
}
};
const aL=(ae)=>{{{let ao=(-1);
for(;(ao<2);(ao=(ao + 2|0))){aJ($f(ae.x + $f($f(ao)*$f($f(ae.w + r)+ 0.012000000104308128))));
aK($f(ae.y + $f($f(ao)*$f($f(ae.h + au)+ 0.012000000104308128))));
}
}
return;
}
};
let az=$f($f($f(ak*0.5)- 0.03999999910593033)- r);
let aA=$f(0.46000000834465027 - au);
(this.xs.length=0);
(this.ys.length=0);
if(((az<0)||(aA<0))){return;
}aL(ar);
aJ(ar.x);
aK($f(ar.y - $f(0.6000000238418579*ar.h)));
aK(ar.y);
aK($f(ar.y + $f(0.5*ar.h)));
for(let ae of aw){{aL(ae);
}}
if(($1=aM,($1 !=null&&((aI=$1),true)))){aJ(aI.x);
aK(aI.y);
}
{let an=(-2);
for(;(an<3);(an=(an + 1|0))){aJ($f($f($f(an)*0.5)*az));
aK($f($f($f(an)*0.5)*aA));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(ae,av,an,at,ak){{let aF=$f(_34(_36($f(av*an),$f($f($f(ak - 0.07999999821186066)/ $f(ae.wide + $f(2*this.hem)))*at)),0.026000000536441803)/ at);
return [$f($f($f(ae.wide*0.5)+ this.hem)*aF),$f($f($f(ae.High*0.5)+ this.hem)*aF),aF];
}
}
Weigh(al,ae,r,au,an,ar,aw,ak){let $1;{this.Rooms(r,au,ar,aw,ak,null);
for(let aC of this.xs){{for(let aD of this.ys){{let p=($1=new _q(),($1.x=aC),($1.y=aD),($1.w=r),($1.h=au),($1.ahead=ar.ahead),($1.far=ar.far),$1);
let aE=_45(p,aw);
let ao=(($f(aC - r)>=$f(ar.x + ar.w))?1:(($f(aC + r)<=$f(ar.x - ar.w))?(-1):0));
let M=($f(aD + au)<=$f(ar.y - $f(ar.h*0.5)));
let aB=(ar.far<1.7000000476837158);
let ap=$f($f($f($f($f($f($f($f($f($f($f(aE*4000)+((aE>0)?60:0))+ $f(p.Apart(ar)*7))+ $f(_34(0,$f($f(2*r)- $f(ak*0.6200000047683716)))*1.5))+((ae==null)?0:$f($f($f(_35(0,(ae.lines - 3|0)))*0.11999999731779099)+ $f(ae.uneven*0.30000001192092896))))+ $f($f(1 - an)*3))+((ao !==0)?$f(_2t($f(aD - ar.y))*0.800000011920929):(M?0.1599999964237213:0.10000000149011612)))+(((aB&&(ao===0))&&!M)?6:0))+(((aB&&(ao !==0))&&($f(aD - au)>ar.y))?2:0))-(((ao !==0)&&(((ar.x>0)?(-1):1)===ao))?0.05000000074505806:0))+ $f(_2t(aC)*0.05000000074505806));
al.push([ap,p,ae,an,ao]);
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
At(aO,ae,aN){{return((this.s !==0)?$f(ae + $f($f(this.s)*$f($f(aN + aO)+ this.gap))):$f(ae + $f(this.gap*aN)));
}
}
}
class _x{
constructor(){this.ahead=new _p();this.aspect=0;this.eye=new _p();this.right=new _p();this.tall=0;this.up=new _p();}
$copy(){const o=new _x();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(p,aO,I){let $1,$2,$3;{let aP=_3q(p,this.eye);
let aQ=_3i(aP,this.ahead);
let G=_3i(aP,this.right);
let ah=_3i(aP,this.up);
let an=$f(I / $f($f(2*this.tall)*_34($f(aQ - 0.09000000357627869),0.10000000149011612)));
let ae=($1=new _q(),($1.w=$f(aO.x*an)),($1.h=$f(aO.y*an)),($1.ahead=aQ),($1.far=aP.magnitude),($1.much=1),$1);
if((aQ>0.11999999731779099)){($2=[$f(G / $f($f(aQ*2)*this.tall)),$f(ah / $f($f(aQ*2)*this.tall))],(ae.x=$2[0]),(ae.y=$2[1]));
}else{($3=[((G<0)?(-9):9),_2w($f(ah / $f($f(_34(_2t(G),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ae.x=$3[0]),(ae.y=$3[1]));
}return ae;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(aR,aS,aT,W,aU,ak){let $1;{($1=[aR,aS,aT,W,aU,ak],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _y(p,aV,aX){{let O=new _o().$new($f(p.x - aV.x),$f(p.z - aV.z));
let aW=_2u(O.x,O.y);
let am=$f(O.magnitude + 0.03999999910593033);
{let an=0;
for(;(an<2);(an=(an + 1|0))){for(let af of _47){{let ar=_3c(new _o().$new(_38($f(aW + af)),_2z($f(aW + af))),((an===0)?0.44999998807907104:0.30000001192092896));
if((((_3d(O,ar).magnitude>am)&&aX($f(p.x + $f(ar.x*0.5)),$f(p.z + $f(ar.y*0.5))))&&aX($f(p.x + ar.x),$f(p.z + ar.y)))){return ar;
}}
}
}}
return null;
}
}
function _z(p,aZ,ba,aV){{let X=new _o().$new($f(aV.x - p.x),$f(aV.z - p.z));
let aY=X.magnitude;
if(((((aY>2.3499999046325684)||(_2t($f(aV.y - p.y))>1.600000023841858))||(_3a(X,aZ)<=0))||(_2t($f($f(X.x*aZ.y)- $f(X.y*aZ.x)))>=0.8999999761581421))){return 1;
}return _2y($f($f($f(aY - 1.2000000476837158)- $f(ba*0.029999999329447746))/ 0.5499999523162842));
}
}
function _10(i){{return(i<2);
}
}
function _11(j,l){{return((_2t(j)<0.10000000149011612)?0:((l>32)?(-j):j));
}
}
function _12(F,k,bb,p){{let ba=(bb?F.upLaden:F.up);
if((k<0)){(ba=$f(ba*F.downTimesAsFast));
}return((F.pullsAtEachRung<=0)?ba:$f(ba*$f(1 - $f(F.pullsAtEachRung*_2z($f($f($f(p / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _13(bj,aI,bh,bd){let $2,$3,$4;{const bc=()=>{let $1;{return $f(aI.syllable*$f(1 + $f(aI.spread*$f($f(2*bd(($1=be,(be=($1 + 1|0)),$1)))- 1))));
}
};
let bf=[];
let g=aI.before;
let be=0;
{let an=0;
for(;(an<$i(aI.lead));(an=(an + 1|0))){let bg=bc();
bf.push(($2=new _9(),($2.at=g),($2.seconds=bg),($2.pitch=bh),($2.loud=$f(aI.loud*0.5)),$2));
(g=$f(g + bg));
}
}
if((aI.lead>0)){(g=$f(g + aI.leadGap));
}let bi=_16(bj);
let bk=0;
{let bl=0;
for(;(bl<bi.length);(bl=(bl + 1|0))){let bm,bn;($3=$at(bi,bl),(bm=$3[0]),(bn=$3[1]));
let bo=0;
for(let r of bm){{(bo=(bo + _18(r)|0));
}}
let p=0;
{let bp=0;
for(;(bp<bm.length);(bp=(bp + 1|0))){let bq=_18($at(bm,bp));
let br=_17($at(bm,bp));
let bs=((bq===1)&&_14($at(bm,bp)));
{let an=0;
for(;(an<bq);(an=(an + 1|0)),(p=(p + 1|0))){let bg=bc();
let bt=((aI.stress==="first")?(an===0):((aI.stress==="last")?(an===(bq - 1|0)):false));
let bu=((bo - 1|0)- p|0);
let l=bh;
if((bn&&(bu<2))){(l=$f(l + $f($f(aI.question*$f((2 - bu|0)))/ 2)));
}else{if((!bn&&(bu<3))){(l=$f(l + $f($f(aI.fall*$f((3 - bu|0)))/ 3)));
}}let bv=$f($f(aI.loud*((bt||(aI.stress==="even"))?1:0.75))*((Math.imul(p,2)>=bo)?aI.second:1));
bf.push(($4=new _9(),($4.at=g),($4.seconds=bg),($4.pitch=l),($4.loud=bv),($4.stressed=bt),($4.small=bs),($4.ends=(bu===0)),($4.word=bk),($4.sentence=bl),($4.onset=$at(br,an)[0]),($4.vowel=$at(br,an)[1]),$4));
(g=$f(g + bg));
}
}
(bk=(bk + 1|0));
if((bp<(bm.length - 1|0))){(g=$f(g + aI.wordGap));
if(_29($at(bm,bp))){(g=$f(g + aI.afterNumber));
}}
}
}
if((bl<(bi.length - 1|0))){(g=$f(g + aI.sentenceGap));
}}
}
return bf;
}
}
function _14(bw){{return Murmur_smallWords.has($trim($lower(bw),[46,44,63,33,59,58,39]));
}
}
function _15(bf){{return((bf.length===0)?0:$at(bf,(bf.length - 1|0)).End);
}
}
function _16(bx){{let al=[];
let bj=[];
for(let by of bx.split($char(32))){{if((by.length===0)){continue;
}if((_18(by)>0)){bj.push(by);
}let bz=$code(by,(by.length - 1|0));
if((((bz===46)||(bz===63))||(bz===33))){if((bj.length>0)){al.push([bj,(bz===63)]);
}(bj=[]);
}
}
}
if((bj.length>0)){al.push([bj,false]);
}return al;
}
}
function _17(bw){{let al=[];
for(let bA of $lower(bw).split($char(45))){{let ay=_18(bA);
let O=al.length;
let bB=32;
let e=32;
for(let bC of $chars(bA)){{if(!$letter(bC)){continue;
}if(("aeiouy".indexOf($char(bC))<0)){(bB=bC);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((al.length - O|0)<ay)){al.push([bB,bC]);
}(bB=32);
}
}(e=bC);
}
}
{while((((al.length - O|0)<ay))){al.push([bB,101]);
}}
}
}
return al;
}
}
function _18(bw){{let be=0;
for(let bA of $lower(bw).split($char(45))){{let bD=0;
let bE=0;
let bF=false;
for(let bC of $chars(bA)){{if(!$letter(bC)){continue;
}(bE=(bE + 1|0));
let ai=("aeiouy".indexOf($char(bC))>=0);
if((ai&&!bF)){(bD=(bD + 1|0));
}(bF=ai);
}
}
if((bE===0)){continue;
}let bG=$text($chars(bA).filter((v)=>$letter(v)));
if((((bD>1)&&bG.endsWith("e"))&&!bG.endsWith("le"))){(bD=(bD - 1|0));
}(be=(be + Math.max(1,bD)|0));
}
}
return be;
}
}
function _19(bH){{let F=new _6();
if(!bH){return F;
}let C=new _0();
(F.up=C.ladderUp);
(F.upLaden=C.ladderUpLaden);
(F.downTimesAsFast=C.ladderDownTimesAsFast);
(F.pullsAtEachRung=C.ladderPullsAtEachRung);
return F;
}
}
function _1a(at,bI){{return $f($f(4*at)/ bI);
}
}
function _1b(bH){{let be=new _1();
if(!bH){return be;
}let C=new _0();
(be.walkPace=C.walkPace);
(be.runTimesAsFast=C.runTimesAsFast);
(be.startsIn=C.startsIn);
(be.stopsIn=C.stopsIn);
(be.turnsRoundIn=C.turnsRoundIn);
(be.jumpSpeed=_1a(C.jumpHigh,C.jumpHangs));
(be.fallsBy=_1c(C.jumpHigh,C.jumpHangs));
(be.jumpLateBy=C.jumpLateBy);
(be.jumpEarlyBy=C.jumpEarlyBy);
(be.steersInAir=C.steersInAir);
(be.keepsToGround=C.keepsToGround);
(be.stepUp=C.stepUp);
(be.slidesByStepsAt=C.slidesByStepsAt);
(be.stepsEaseIn=C.stepsEaseIn);
(be.hoistsUp=C.hoistsUp);
(be.ropeLadderPace=C.ropeLadderPace);
(be.swimPace=C.swimPace);
(be.swimHardTimesAsFast=C.swimHardTimesAsFast);
(be.headAboveWater=C.headAboveWater);
(be.haulsOutAfter=C.haulsOutAfter);
(be.headBobs=C.headBobs);
(be.headBobsRound=C.headBobsRound);
return be;
}
}
function _1c(at,bI){{return $f($f(8*at)/ $f(bI*bI));
}
}
function _1d(ao,bJ,m){{(ao.floatAt=bJ);
(ao.under=0);
(ao.breath=_2y($f(ao.breath + $f(m / 3))));
}
}
function _1e(be,ao,bJ,bM,bN,m){{let bK=ao.swimming;
let bL=_1w(ao.at.y,bM,bJ,be.headAboveWater,be.eyesHigh);
(ao.settledWater=_22(bN,ao.settledWater,bJ,m,be.waterSettlesIn));
(ao.swimming=(_1y($f(bJ - bM),$f(ao.settledWater - bM),bK,be.eyesHigh,be.swimsFromDeep,be.swimMargin)&&(bK||!bL)));
let bO=((ao.swimming&&!bK)&&ao.inAir);
if(bO){(ao.under=_1u(ao.rise));
(ao.floatAt=bJ);
}
if(ao.swimming){(ao.inAir=false);
}return((ao.swimming===bK)?0:(bO?2:(bK?3:1)));
}
}
function _1f(ao,bP){{if((bP<0.4000000059604645)){(ao.under=$f(ao.under + _1r(bP)));
}}
}
function _1g(be,ao,v,l,j,m){{(ao.breath=_1x(ao.breath,ao.under,m,be.breathLasts));
if((ao.under>0)){(ao.at=_3q(ao.at,_1p(v,l,j)));
}(ao.at.y=_1t(ao.floatAt,be.headAboveWater,ao.under,be.eyesHigh));
(ao.stroke=$f(ao.stroke + _23(ao.under,ao.moving,m)));
}
}
function _1h(be,ao,l,j,bJ,bS,bR,bT,m){{(ao.floatAt=_20(ao.floatAt,bJ,m,be.swimCalm,be.headAboveWater));
let bQ=_24(l,j,be.swimPace,ao.under,ao.breath,bR);
let s=_25(be.divesDeepest,bS);
(ao.under=_2w($f(ao.under + $f(bQ*m)),0,s));
if((bT>=0)){(ao.under=_2w(bT,0,s));
(ao.breath=1);
}
return $f($f(ao.floatAt + be.headAboveWater)- ao.under);
}
}
function _1i(be,ao){{let bU=$f(ao.stroke*2.5999999046325684);
let bV=$f(be.headBobs*_2t(_38(bU)));
return((be.headBobsRound<=0)?bV:_33(bV,$f($f($f(be.headBobs*ao.moving)*0.5)*$f(1 - _2z($f(2*bU)))),be.headBobsRound));
}
}
function _1j(be,ao,bW,bn,bS,m){{(ao.askedJump=(bn?0:$f(ao.askedJump + m)));
(ao.offGround=(bW?0:$f(ao.offGround + m)));
if(bW){(ao.leapt=false);
}let bX=(bW||(((be.jumpLateBy>0)&&!ao.leapt)&&(ao.offGround<=be.jumpLateBy)));
let bY=(bn||((be.jumpEarlyBy>0)&&(ao.askedJump<=be.jumpEarlyBy)));
if(((!bX||!bY)||(bS>=0.5))){return false;
}(ao.leapt=true);
(ao.askedJump=1000);
(ao.jumpedFrom=$copy(ao.at));
(ao.jumpTop=ao.at.y);
return true;
}
}
function _1k(ao,v,bZ,m){{(ao.stroke=_1s(ao.stroke,v,ao.swimming));
(ao.moving=_21(ao.moving,bZ,m));
}
}
function _1l(be,ba,V,m){{let ca=ba.magnitude;
let cb=V.magnitude;
let cc=((cb<$f(ca*0.5))?be.stopsIn:((ca<0.009999999776482582)?be.startsIn:_33(be.startsIn,be.turnsRoundIn,$f($f(1 - $f(_3i(ba,V)/ _34($f(ca*cb),9.999999974752427E-07)))*0.5))));
if((cc<=0)){return V;
}return _3l(ba,V,$f($f($f(be.walkPace*be.runTimesAsFast)/ cc)*m));
}
}
function _1m(be,cd,bb){{return(cd?$f(be.runTimesAsFast*(bb?be.runLadenShare:1)):1);
}
}
function _1n(be,ao,cf,m){{let ce=_1v(ao.swimming,cf.hauls,be.swimPace,cf.strokesHard,be.swimHardTimesAsFast,cf.wearySlows,cf.weary,be.walkPace,_1m(be,cf.runs,cf.laden),cf.going,cf.crouches,be.wadePace,cf.depth);
let V=_3o(cf.heading,ce);
if(!ao.inAir){(ao.pace=_1l(be,ao.pace,V,m));
(ao.fly=_3p(ao.pace,cf.pushed));
}
else{if(((be.steersInAir>0)&&(cf.heading.sqrMagnitude>0.009999999776482582))){(ao.fly=_3l(ao.fly,V,$f(be.steersInAir*m)));
}(ao.pace=ao.fly);
}
return _3o(ao.fly,m);
}
}
function _1o(G){{(G=_2y(G));
return $f($f(G*G)*$f(3 - $f(2*G)));
}
}
function _1p(v,l,cg){{return _3o(_3o(v,$f(1 - _2z($f(l*0.01745329238474369)))),_2y(cg));
}
}
function _1q(ai){{return new _p().$new_Single_Single_Single(ai.x,0,ai.z);
}
}
function _1r(ch){{return $f(0.4000000059604645 - ch);
}
}
function _1s(ci,v,cj){{return $f(ci + $f(v.magnitude*(cj?0.8999999761581421:0.75)));
}
}
function _1t(ck,cl,cm,cn){{return $f($f($f(ck + cl)- cm)- cn);
}
}
function _1u(Q){{return _2w($f((-Q)*0.11999999731779099),0,1);
}
}
function _1v(cj,co,cp,cq,cr,cs,ct,cu,cv,cw,ba,cx,bS){{return $f(co*(cj?$f($f(cp*(cq?cr:1))*$f(1 - $f(cs*ct))):_33($f($f($f(cu*cv)*cw)*ba),cx,_32(0.15000000596046448,1.100000023841858,bS))));
}
}
function _1w(ah,bM,bJ,cl,cn){{return(ah>_34($f(bM + 0.029999999329447746),$f($f(bJ + cl)- cn)));
}
}
function _1x(cy,cm,m,cz){{return _2y($f(cy +((cm>0.05000000074505806)?$f((-m)/ cz):$f(m / 3))));
}
}
function _1y(bS,cB,cj,cn,cC,cA){{if((bS>$f(cn + cA))){return true;
}return(cB>$f(cC +(cj?(-cA):cA)));
}
}
function _1z(Q,m,ar,s){{return _34($f(Q - $f(ar*m)),(-s));
}
}
function _20(ck,bJ,m,cD,cl){{(ck=_33(ck,bJ,$f(1 - _30($f((-m)/ _33(0.10000000149011612,1.100000023841858,cD))))));
return _34(ck,$f($f(bJ - cl)+ 0.05000000074505806));
}
}
function _21(cE,bZ,m){{return _33(cE,_2y(bZ.magnitude),$f(1 - _30($f((-m)/ 0.25))));
}
}
function _22(bN,cF,bJ,m,cG){{return(bN?bJ:_33(cF,bJ,$f(1 - _30($f((-m)/ cG)))));
}
}
function _23(cm,cE,m){{return $f($f(((cm>0)?0.5:0.3499999940395355)*$f(1 - cE))*m);
}
}
function _24(l,j,cp,cm,cy,bR){{let bQ=$f($f(_38($f(l*0.01745329238474369))*j)*cp);
if(((cm<=0)&&(l<25))){(bQ=0);
}if((cy<=0)){(bQ=(-1.600000023841858));
}else{if((cm>0)){(bQ=$f(bQ - 0.30000001192092896));
}}if(bR){(bQ=1.2000000476837158);
}return bQ;
}
}
function _25(cH,bS){{return _36(cH,_34(0,$f(bS - 0.699999988079071)));
}
}
function _26(p,v,cI,cK,cN,z){{let O=new _o().$new($f(p.x - cI.x),$f(p.z - cI.z));
let ar=new _o().$new(v.x,v.z);
let bK=O.magnitude;
let cJ=ar.sqrMagnitude;
if((((cK<=0)||(cJ<1.000000013351432E-10))||(_3a(O,ar)>=0))){return v;
}let cL=_2y($f((-_3a(O,ar))/ cJ));
let am=_3d(O,_3c(ar,cL)).magnitude;
let cM=_36(cK,$f(bK + cN));
if((am>=$f(cM - 9.999999747378752E-06))){return v;
}(z.met=true);
let aW=((bK>9.999999747378752E-05)?_3g(O,bK):_3e(ar.normalized));
let cO=new _o().$new(aW.y,(-aW.x));
let ba=ar.magnitude;
let cP=_3a(ar,cO);
if(((z.side===0)||(!z.turned&&(_2t(cP)>$f(0.30000001192092896*ba))))){(z.side=((cP<0)?(-1):1));
}if(($f(cP*$f(z.side))<$f(0.800000011920929*ba))){(cP=$f($f(0.800000011920929*ba)*$f(z.side)));
}let X=_3d(O,_3c(cO,cP));
if((X.magnitude<cM)){(X=_3c(X.normalized,cM));
}let cQ=_3f(X,O);
let s=_34(ba,((bK<cK)?cN:0));
if((cQ.magnitude>s)){(cQ=_3c(cQ.normalized,s));
}return new _p().$new_Single_Single_Single(cQ.x,v.y,cQ.y);
}
}
function _27(cR){{return $f(0.46000000834465027*_2y($f(2 - cR)));
}
}
function _28(W,cR){{let cS=_39(_34(0,$f(0.5625 - $f(W*W))));
let cT=$f(0.5600000023841858*_36(1,$f(cS / 0.75)));
return((cR<=1)?_33($f($f(cS + 0.11999999731779099)+ 0.03999999910593033),cT,cR):$f(cT*_34(0,$f(2 - cR))));
}
}
function _29(bw){{let r=$lower($trim(bw,[46,44,63,33,59,58]));
for(let bA of r.split($char(45))){{if(((bA.length>0)&&((((_48.indexOf(bA)>0)||(_49.indexOf(bA)>1))||(bA==="hundred"))||(bA==="thousand")))){return true;
}}}
return false;
}
}
function _2a(cU,cV){let $1;{let U=(-1);
let cm=0;
{let u=0;
for(;(u<cU.canopies.length);(u=(u + 1|0))){let bC=$at(cU.canopies,u);
if(($at(bC,1)<($at(cV,1)+ 1))){continue;
}let cW=_2b(((1.25 -(_2i(($at(bC,0)- $at(cV,0)),($at(bC,2)- $at(cV,2)))/ $at(bC,3)))/ 0.65));
if((cW>cm)){($1=[u,cW],(U=$1[0]),(cm=$1[1]));
}}
}
return [U,cm];
}
}
function _2b(ai){{return Math.max(0,Math.min(1,ai));
}
}
function _2c(z,af,ae,cX,cY){let $1;{let F=z.Inside(af);
let E=z.Inside(ae);
($1=[0,1],(cX.v=$1[0]),(cY.v=$1[1]));
{let u=0;
for(;(u<3);(u=(u + 1|0))){let cZ=((u===1)?(-0.3):(-$at(z.size,u)));
let da=$at(z.size,u);
let aP=($at(E,u)- $at(F,u));
if((Math.abs(aP)<1E-06)){if((($at(F,u)<cZ)||($at(F,u)>da))){return false;
}continue;
}
let ao=((cZ - $at(F,u))/ aP);
let g=((da - $at(F,u))/ aP);
(cX.v=Math.max(cX.v,Math.min(ao,g)));
(cY.v=Math.min(cY.v,Math.max(ao,g)));
}
}
return(cX.v<cY.v);
}
}
function _2d(db){{return(16000*Math.pow(0.02812499925494194,db));
}
}
function _2e(z,F){{let U=9;
for(let aP of z.doors){{(U=Math.min(U,_2h(aP,F)));
}}
return U;
}
}
function _2f(cU,cV,p){let $1,$2,$3;{let dc=0;
for(let z of cU.rooms){{let cX,cY;if(!($3=_2c(z,cV,p,($1={v:null}),($2={v:null})),(cX=$1.v),(cY=$2.v),$3)){continue;
}for(let g of [cX,cY]){{if(((g<=0)||(g>=1))){continue;
}let dd=_2e(z,[($at(cV,0)+(($at(p,0)- $at(cV,0))*g)),($at(cV,1)+(($at(p,1)- $at(cV,1))*g)),($at(cV,2)+(($at(p,2)- $at(cV,2))*g))]);
if(z.Holds(cV)){(dd=Math.min(dd,_2e(z,cV)));
}(dc=(dc +(0.35 +(0.65*_2b(((dd - 0.8)/ 2.6))))));
}
}
if(((dc*0.75)>=1)){return 1;
}}
}
return(dc*0.75);
}
}
function _2g(aB,aY,aP,df){{if((aP>=aY)){return 0;
}let de=_2b(((aP -(aY*0.6))/(aY*0.4)));
return(((aP<=aB)?1:Math.pow((aB / aP),df))*(1 -((de*de)*(3 -(2*de)))));
}
}
function _2h(af,ae){{return Math.sqrt((((($at(af,0)- $at(ae,0))*($at(af,0)- $at(ae,0)))+(($at(af,1)- $at(ae,1))*($at(af,1)- $at(ae,1))))+(($at(af,2)- $at(ae,2))*($at(af,2)- $at(ae,2)))));
}
}
function _2i(G,H){{return Math.sqrt(((G*G)+(H*H)));
}
}
function _2j(db){{return Math.pow(10,(((-12)*db)/ 20));
}
}
function _2k(di,cU,cV,ca){let $7,$8,$9;{let dg,cm;const dh=(u,dk,dl,cW)=>{let $1,$2,$3,$4,$5,$6;{let ao=$at(di.sounds,u);
let cK=(ao.place==="round");
let dj=(cK||(ao.place==="canopy"));
let p=(cK?cV:_2o(di,ao,dk,(dl??new _l()),cV,dg,cU));
if((p==null)){return;
}let bv=((((ao.level*cW)*((($1=dl)==null?null:$1.loud)??1))*(dj?(cK?1:cm):_2g(ao.near,ao.far,_2h(p,cV),ao.steep)))*(ao.wind?_2s(ca.clock):1));
if((bv<0.004)){return;
}let db=(dj?(dm?0.75:0):_2f(cU,cV,p));
let dn=(((!dm&&(dg>=0))&&!dj)&&(_2i(($at(p,0)- $at($at(cU.canopies,dg),0)),($at(p,2)- $at($at(cU.canopies,dg),2)))<$at($at(cU.canopies,dg),3)));
(bv=(bv*(_2j(db)*(dn?(1 +(0.25*cm)):1))));
if((bv<0.004)){return;
}let do_=(dj?0:(dm?0.12:(0.06 +((dn?0.3:0.1)*cm))));
al.push(($2=new _m(),($2.sound=u),($2.spot=dk),($2.k=((($3=dl)==null?null:$3.k)??0n)),($2.stroke=(dl !=null)),($2.clip=ao.clip),($2.at=p),($2.loud=bv),($2.dull=db),($2.wet=do_),($2.start=((($4=dl)==null?null:$4.start)??0)),($2.pitch=((($5=dl)==null?null:$5.pitch)??1)),($2.take=((($6=dl)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_2a(cU,cV),(dg=$7[0]),(cm=$7[1]));
let dm=$list(cU.rooms).some((v)=>((z)=>{{return z.Holds(cV);
}
})(v));
let al=[];
{let u=0;
for(;(u<di.sounds.length);(u=(u + 1|0))){let ao=$at(di.sounds,u);
if((ao.walks !=null)){continue;
}let dp=di.clips.get(ao.clip);
if(!Number.isNaN(ao.when)){let Y;let dq=(($8=ca.evening,($8 !=null&&((Y=$8),true)))?(Y - ao.when):(-Infinity));
if(((dq>(-0.25))&&(dq<$at($at(dp.takes,0),1)))){dh(u,0,($9=new _l(),($9.k=BigInt(ca.jumps)),($9.start=(ca.clock - dq)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let dk=0;
for(;(dk<ao.Spots);(dk=(dk + 1|0))){if(dp.Loops){dh(u,dk,null,(_2p(ao.hours,ca.hour)*((ao.wet !=null)?($at(ao.wet,0)+(($at(ao.wet,1)- $at(ao.wet,0))*ca.wet)):1)));
continue;
}
let dr=($most($list(dp.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let an of _2q(di,u,dk,(ca.clock - dr),(ca.clock + 0.25),ca)){{if(((an.start +($at($at(dp.takes,an.take),1)/ an.pitch))>ca.clock)){dh(u,dk,an,1);
}}}
}
}
}
}
return $list($list($then($order(al,((ai)=>{{return ai.loud;
}
}),-1),((ai)=>{{return ai.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _2l(ds,af,ae,dt){{{let au=(((((((Math.imul((ds>>>0),374761393)>>>0)^(Math.imul((af>>>0),668265263)>>>0))>>>0)^(Math.imul((ae>>>0),1274126177)>>>0))>>>0)^(Math.imul((dt>>>0),1103515245)>>>0))>>>0);
(au=(Math.imul(((au ^(au>>>15))>>>0),2246822519)>>>0));
(au=(Math.imul(((au ^(au>>>13))>>>0),3266489917)>>>0));
return(((au ^(au>>>16))>>>0)/ 4294967296);
}
}
}
function _2m(o,F){let $1;{let U=$at(o,0);
let am=Infinity;
{let u=1;
for(;(u<o.length);(u=(u + 1|0))){let af=$at(o,(u - 1|0));
let ae=$at(o,u);
let G=($at(ae,0)- $at(af,0));
let ah=($at(ae,1)- $at(af,1));
let H=($at(ae,2)- $at(af,2));
let du=((G*G)+(H*H));
let g=_2b((((($at(F,0)- $at(af,0))*G)+(($at(F,2)- $at(af,2))*H))/((du===0)?1:du)));
let E=[($at(af,0)+(G*g)),($at(af,1)+(ah*g)),($at(af,2)+(H*g))];
let dv=_2h(E,F);
if((dv<am)){($1=[E,dv],(U=$1[0]),(am=$1[1]));
}}
}
return U;
}
}
function _2n(o,F){{return _2h(_2m(o,F),F);
}
}
function _2o(di,ao,dk,ci,cV,dg,cU){{if((ao.at !=null)){return $at(ao.at,dk);
}if((ao.line !=null)){return _2m(ao.line,cV);
}if((ao.paths !=null)){let af=$at($at(ao.paths,dk),0);
let ae=$at($at(ao.paths,dk),1);
return [($at(af,0)+(($at(ae,0)- $at(af,0))*ci.along)),($at(af,1)+(($at(ae,1)- $at(af,1))*ci.along)),($at(af,2)+(($at(ae,2)- $at(af,2))*ci.along))];
}
if((dg<0)){return null;
}let bC=$at(cU.canopies,dg);
if((ao.place !=="rim")){return [($at(bC,0)+(($at(cV,0)- $at(bC,0))*0.6)),$at(bC,1),($at(bC,2)+(($at(cV,2)- $at(bC,2))*0.6))];
}let aZ=(Math.atan2(($at(cV,2)- $at(bC,2)),($at(cV,0)- $at(bC,0)))+(2.4*(_2r(di.seed,BigInt(dg),ci.k,9)- 0.5)));
return [($at(bC,0)+(Math.cos(aZ)*$at(bC,3))),($at(cV,1)- 1.4),($at(bC,2)+(Math.sin(aZ)*$at(bC,3)))];
}
}
function _2p(dw,dx){{if((dw==null)){return 1;
}let au=(((dx % 24)+ 24)% 24);
{let u=0;
for(;(u<dw.length);(u=(u + 1|0))){let af=$at(dw,u);
let ae=$at(dw,$rem((u + 1|0),dw.length));
let dr=((($at(ae,0)- $at(af,0))+ 24)% 24);
let Y=(((au - $at(af,0))+ 24)% 24);
if((dr===0)){(dr=24);
}if((Y<=dr)){return($at(af,1)+((($at(ae,1)- $at(af,1))*Y)/ dr));
}}
}
return 0;
}
}
function _2q(di,u,dk,O,X,ca){let $1,$2;{let ao=$at(di.sounds,u);
let dy=[];
let aG=BigInt((Math.imul(u,97)+ dk|0));
let dz=(($1=ao.paths)==null?null:$at($1,dk));
let aQ=((dz !=null)?(_2h($at(dz,0),$at(dz,1))/ ao.pace):((ao.bout !=null)?$at(ao.bout,0):0));
let cK=((aQ>0)?(aQ +((ao.rests>=0)?ao.rests:$at(ao.bout,1))):0);
let cW=((_2p(ao.hours,ca.hour)*((ao.wet !=null)?($at(ao.wet,0)+(($at(ao.wet,1)- $at(ao.wet,0))*ca.wet)):1))*(ao.stirred?ca.stirred:1));
let aO=(di.clips.get(ao.clip).takes.length>>1);
let dA=((ao.pitch !=null)?$at(ao.pitch,0):0.95);
let at=((ao.pitch !=null)?$at(ao.pitch,1):1.06);
{let an=$l($dl(Math.floor((O / ao.every)))- 1n);
for(;((Number(an)*ao.every)<=X);(an=$l(an + 1n))){let dB=((Number(an)+(ao.loose*_2r(di.seed,aG,an,1)))*ao.every);
if(((dB<O)||(dB>X))){continue;
}let cJ=0;
let dC=_2r(di.seed,aG,an,2);
if((cK>0)){let dD=(dB +(cK*_2r(di.seed,aG,0n,3)));
let dE=$dl(Math.floor((dD / cK)));
(cJ=((dD -(Number(dE)*cK))/ aQ));
if((cJ>1)){continue;
}if((_2r(di.seed,aG,dE,4)<0.5)){(cJ=(1 - cJ));
}(dC=_2r(di.seed,aG,dE,5));
}
if((dC>=cW)){continue;
}dy.push(($2=new _l(),($2.spot=dk),($2.k=an),($2.start=dB),($2.along=cJ),($2.take=((aO>0)?(Math.imul(Number(BigInt.asIntN(32,(an&1n))),aO)+ $i(Math.floor((_2r(di.seed,aG,an,6)*aO)))|0):0)),($2.pitch=(dA +((at - dA)*_2r(di.seed,aG,an,7)))),($2.loud=(0.72 +(0.28*_2r(di.seed,aG,an,8)))),$2));
}
}
return dy;
}
}
function _2r(ds,af,ae,dt){{return _2l(ds,Number(BigInt.asIntN(32,af)),Number(BigInt.asIntN(32,ae)),dt);
}
}
function _2s(dF){{return((0.62 +(0.24*Math.sin(((dF*0.19)+(1.7*Math.sin((dF*0.037)))))))+(0.14*Math.sin(((dF*0.43)+ 2))));
}
}
function _2t(C){{return Math.abs(C);
}
}
function _2u(ah,G){{return $f(Math.atan2(ah,G));
}
}
function _2v(C){{return $f(Math.ceil(C));
}
}
function _2w(dG,dH,dI){{if((dG<dH)){(dG=dH);
}else{if((dG>dI)){(dG=dI);
}}return dG;
}
}
function _2x(dG,dH,dI){{if((dG<dH)){(dG=dH);
}else{if((dG>dI)){(dG=dI);
}}return dG;
}
}
function _2y(dG){{if((dG<0)){return 0;
}if((dG>1)){return 1;
}return dG;
}
}
function _2z(C){{return $f(Math.cos(C));
}
}
function _30(dJ){{return $f(Math.exp(dJ));
}
}
function _31(dG){{return((dG<=0.040449999272823334)?$f(dG / 12.920000076293945):_37($f($f(dG + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _32(af,ae,dG){{return((af !==ae)?_2y($f($f(dG - af)/ $f(ae - af))):0);
}
}
function _33(af,ae,g){{return $f(af + $f($f(ae - af)*_2y(g)));
}
}
function _34(af,ae){{return((af>ae)?af:ae);
}
}
function _35(af,ae){{return((af>ae)?af:ae);
}
}
function _36(af,ae){{return((af<ae)?af:ae);
}
}
function _37(C,F){{return $f(Math.pow(C,F));
}
}
function _38(C){{return $f(Math.sin(C));
}
}
function _39(C){{return $f(Math.sqrt(C));
}
}
function _3a(dK,dL){{return $f($f(dK.x*dL.x)+ $f(dK.y*dL.y));
}
}
function _3b(af,ae,g){{(g=_2y(g));
return new _o().$new($f(af.x + $f($f(ae.x - af.x)*g)),$f(af.y + $f($f(ae.y - af.y)*g)));
}
}
function _3c(af,aP){{return new _o().$new($f(af.x*aP),$f(af.y*aP));
}
}
function _3d(af,ae){{return new _o().$new($f(af.x + ae.x),$f(af.y + ae.y));
}
}
function _3e(af){{return new _o().$new((-af.x),(-af.y));
}
}
function _3f(af,ae){{return new _o().$new($f(af.x - ae.x),$f(af.y - ae.y));
}
}
function _3g(af,aP){{return new _o().$new($f(af.x / aP),$f(af.y / aP));
}
}
function _3h(){{return new _o().$new(0,0);
}
}
function _3i(dK,dL){{return $f($f($f(dK.x*dL.x)+ $f(dK.y*dL.y))+ $f(dK.z*dL.z));
}
}
function _3j(af,ae,g){{(g=_2y(g));
return new _p().$new_Single_Single_Single($f(af.x + $f($f(ae.x - af.x)*g)),$f(af.y + $f($f(ae.y - af.y)*g)),$f(af.z + $f($f(ae.z - af.z)*g)));
}
}
function _3k(dM){{return $f(Math.sqrt($f($f($f(dM.x*dM.x)+ $f(dM.y*dM.y))+ $f(dM.z*dM.z))));
}
}
function _3l(dO,dN,dP){{let G=$f(dN.x - dO.x);
let ah=$f(dN.y - dO.y);
let H=$f(dN.z - dO.z);
let aY=$f($f($f(G*G)+ $f(ah*ah))+ $f(H*H));
if(((aY===0)||((dP>=0)&&(aY<=$f(dP*dP))))){return dN;
}let dQ=$f(Math.sqrt(aY));
return new _p().$new_Single_Single_Single($f(dO.x + $f($f(G / dQ)*dP)),$f(dO.y + $f($f(ah / dQ)*dP)),$f(dO.z + $f($f(H / dQ)*dP)));
}
}
function _3m(dG){{let ag=_3k(dG);
return((ag>9.999999747378752E-06)?_3r(dG,ag):_3t());
}
}
function _3n(){{return new _p().$new_Single_Single_Single(0,(-1),0);
}
}
function _3o(af,aP){{return new _p().$new_Single_Single_Single($f(af.x*aP),$f(af.y*aP),$f(af.z*aP));
}
}
function _3p(af,ae){{return new _p().$new_Single_Single_Single($f(af.x + ae.x),$f(af.y + ae.y),$f(af.z + ae.z));
}
}
function _3q(af,ae){{return new _p().$new_Single_Single_Single($f(af.x - ae.x),$f(af.y - ae.y),$f(af.z - ae.z));
}
}
function _3r(af,aP){{return new _p().$new_Single_Single_Single($f(af.x / aP),$f(af.y / aP),$f(af.z / aP));
}
}
function _3s(){{return new _p().$new_Single_Single_Single(0,1,0);
}
}
function _3t(){{return new _p().$new_Single_Single_Single(0,0,0);
}
}
function _3u(cJ,dS){{let cZ=0;
let da=(cJ.length - 1|0);
{while((((da - cZ|0)>1))){let dR=((cZ + da|0)/ 2|0);
if(($at(cJ,dR)<=dS)){(cZ=dR);
}else{(da=dR);
}}
}
let bg=$f($at(cJ,da)- $at(cJ,cZ));
return [cZ,((bg>9.999999747378752E-06)?$f($f(dS - $at(cJ,cZ))/ bg):0)];
}
}
function _3v(af,ae){{return $f($f(_34(af,ae)+ 0.05000000074505806)/ $f(_36(af,ae)+ 0.05000000074505806));
}
}
function _3w(o,d){let $1,$2;{let dT=new _r();
let al=o.words;
let dU=o.wide;
let dV=o.space;
let dW=(-dV);
for(let dX of dU){{(dW=$f(dW + $f(dX + dV)));
}}
let G=0;
let dY=(-1);
let bw=0;
let dZ=0;
let ea=0;
let eb=0;
{let u=0;
for(;(u<al.length);(u=(u + 1|0))){let ec=((u>0)&&_3z($at(al,(u - 1|0))));
if(ec){(dZ=(dZ + 1|0));
}if((((dY<0)||($f($f(G + dV)+ $at(dU,u))>d))||((ec&&(G>$f(d*0.44999998807907104)))&&(dW>$f(d*0.30000001192092896))))){if(((dY>=0)&&ec)){(ea=(ea + 1|0));
}(dY=(dY + 1|0));
dT.rows.push(0);
(G=(-dV));
(eb=0);
}
(G=$f(G + dV));
let ed=((_18($at(al,u))>0)?bw:_35(0,(bw - 1|0)));
dT.parts.push(($1=new _u(),($1.row=dY),($1.word=ed),($1.from=G),($1.to=$f(G + $at(dU,u))),$1));
if((o.advance==null)){(G=$f(G + $at(dU,u)));
}else{for(let bC of $chars($at(al,u))){{dT.letters.push(($2=new _s(),($2.c=bC),($2.x=G),($2.row=dY),($2.word=ed),($2.part=u),$2));
(G=$f(G + o.advance(bC)));
}
}
}$put(dT.rows,dY,G);
(dW=$f(dW - $f($at(dU,u)+ dV)));
(eb=(eb + 1|0));
if((_18($at(al,u))>0)){(bw=(bw + 1|0));
}}
}
(dT.lines=dT.rows.length);
for(let z of dT.rows){{(dT.wide=_34(dT.wide,z));
}}
if((dT.lines>1)){(dT.uneven=$f($f(_34(0,$f(0.550000011920929 - $f($back(dT.rows,1,$at)/ dT.wide)))+((eb<2)?0.30000001192092896:0))+(((dZ>0)&&(ea===0))?0.25:0)));
}return dT;
}
}
function _3x(dS,aU,I){{let an=$at(_4a,_2x(I,0,(_4a.length - 1|0)));
return _2w($f($f(0.05999999865889549*an)/ $f($f(2*_34(dS,0.10000000149011612))*aU)),_36($f(0.026000000536441803*an),0.05000000074505806),0.05000000074505806);
}
}
function _3y(ee,ef){{return _34(0.004000000189989805,$f($f($f(ee + 0.05000000074505806)/ $at(_4b,_2x(ef,0,(_4b.length - 1|0))))- 0.05000000074505806));
}
}
function _3z(bw){let $1;{return($1=$back(bw,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _40(bj,eg){{return $f($f(eg + $f($f(bj.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _41(bC){{return $f($f($f(0.2125999927520752*bC.linear.r)+ $f(0.7152000069618225*bC.linear.g))+ $f(0.0722000002861023*bC.linear.b));
}
}
function _42(bm,eh){let $1;{let dX=($1=new _t(),($1.words=bm.split($char(32)).filter((v)=>v)),($1.space=$f(eh(32)*1.100000023841858)),($1.advance=eh),$1);
(dX.wide=$made(dX.words.length,()=>0));
{let u=0;
for(;(u<dX.words.length);(u=(u + 1|0))){for(let bC of $chars($at(dX.words,u))){{$put(dX.wide,u,$f($at(dX.wide,u)+ eh(bC)));
}}
}}
return dX;
}
}
function _43(o,s){{const dh=(d)=>{{let ae=_3w(o,d);
if(((ae.wide<=$f(_34(s,ei)+ 9.999999747378752E-05))&&!al.some((v)=>((aj)=>{{return((aj.lines===ae.lines)&&(_2t($f(aj.wide - ae.wide))<0.0010000000474974513));
}
})(v)))){al.push(ae);
}return;
}
};
let al=[];
let ei=0;
let du=_3w(o,1000000).wide;
for(let dX of o.wide){{(ei=_34(ei,dX));
}}
for(let ej of _4c){{let bT=_34(ei,_36(ej,s));
dh($f(bT + 0.0010000000474974513));
dh($f(_34(ei,_36(bT,$f($f(du / _2v($f(du / bT)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return al;
}
}
function _44(bj,s,eh){{return _43(_42(bj,eh),s);
}
}
function _45(af,aw){{let ao=0;
for(let ae of aw){{if(((_2t($f(af.x - ae.x))<$f($f(af.w + ae.w)- 9.999999974752427E-07))&&(_2t($f(af.y - ae.y))<$f($f(af.h + ae.h)- 9.999999974752427E-07)))){(ao=$f(ao + $f($f(af.Over(ae)*ae.much)+ 9.999999974752427E-07)));
}}}
return ao;
}
}
function _46(af,r,ae,aN){let $1,$2,$3;{return(($f(af - r)>=$f($f(ae + aN)- 9.999999747378752E-06))?($1=new _w(),($1.s=1),($1.gap=_34(0,$f($f($f(af - r)- ae)- aN))),$1):(($f(af + r)<=$f($f(ae - aN)+ 9.999999747378752E-06))?($2=new _w(),($2.s=(-1)),($2.gap=_34(0,$f($f($f(ae - aN)- af)- r))),$2):($3=new _w(),($3.gap=$f($f(af - ae)/ aN)),$3)));
}
}
let _47=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _48=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _49=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _4a=[1,1.2000000476837158,1.4500000476837158,1.75];
let _4b=[10.5,13,17];
let _4c=[5,6.5,8,9.5,11,13,15,17.5,20];
let _4d=new _o().$new(0.10000000149011612,0.12999999523162842);
let _4e=new _o().$new(0.12999999523162842,0.17000000178813934);
let _4f=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_18,Beats:_13,Seconds:_15};
export const TownHearing$={Most:12,Salted:97,Luck:_2l,ShareAt:_2p,Fall:_2g,Cutoff:_2d,CapOver:_2a,OffLine:_2n,Strokes:_2q,Heard:_2k};
export const TownShape_Room$={make:(...a)=>new _g().$new(...a),fresh:()=>new _g()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _4a;},get Contrast(){return _4b;},Several_String_Single_FuncOfCharSingle:_44,Several_Line_Single:_43,Lasts:_40,CapitalAt:_3x,LightOf:_41,Against:_3v,Darkest:_3y};
export const WordsLaid_Line$={fresh:()=>new _t()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _4d;},get Skull(){return _4e;},fresh:()=>new _v()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _x().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _x()};
export const PersonTurns$={Soft:_1o};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_28,fresh:()=>new _b()};
export const WalkedLine$={At:_3u};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_z,GivesTo:_y};
export const Color$={fresh:()=>new _n()};
export const Vector3$={fresh:()=>new _p()};
export const OneBody$={Numbers:_1b,Ladders:_19};
export const LadderWalk$={fresh:()=>new _7()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_1m,Strides:_1n,Moves:_1k,Leaps:_1j,Bobs:_1i};
export const OwnWalk_Seen$={fresh:()=>new _a()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_1e,Sinks:_1h,RoofAt:_1f,Settles:_1g,Dry:_1d};
export const SailorSums$={FallenBy:_1z};
export const TownStride$={Slope:55,make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const Vector2$={fresh:()=>new _o()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _e()};
export const TownShape$={fresh:()=>new _f()};
export const TownSounds$={fresh:()=>new _h()};
export const TownSounds_Clip$={fresh:()=>new _i()};
export const TownSounds_Sound$={fresh:()=>new _j()};
