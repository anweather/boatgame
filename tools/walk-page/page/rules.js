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
constructor(){this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.ladderDownTimesAsFast=1;this.ladderPullsAtEachRung=0;this.ladderUp=0.8999999761581421;this.ladderUpLaden=0.550000011920929;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runTimesAsFast=1.75;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0;this.steersInAir=0;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0;this.walkPace=3.200000047683716;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _r();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.diveSpeed=new _r();this.diveWet=false;this.diving=false;this.feet=new _r();this.floatAt=0;this.fly=new _r();this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _r();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _r();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _r();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _r();this.faces=new _r();this.foot=new _r();this.head=new _r();this.past=new _r();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _57(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _r().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _57(this.On(g),_55(this.faces,0.20000000298023224));
}
}
get Length(){{return _57(this.head,this.foot).magnitude;
}
}
On(g){{return _56(this.foot,_55(this.Along,_45(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _r();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
constructor(){this.ComesTo=30;this.Down=false;this.DownFor=0;this.Helped=0;}
Knock(){{return this.Knock_Single(30);
}
}
Knock_Single(h){{if(this.Down){(this.ComesTo=Math.max(this.ComesTo,$f(this.DownFor + h)));
return false;
}
(this.Down=true);
(this.DownFor=(this.Helped=0));
(this.ComesTo=h);
return true;
}
}
Next(i,j,k,l,m,n,o){{return this.Pose(_2i(i,j,k,l,m,n,o));
}
}
Pose(p){{return(this.Down?3:p);
}
}
Step_Single_Boolean_Boolean(q,r,s){{return this.Step_Single_Boolean_Boolean_Boolean(q,r,s,false);
}
}
Step_Single_Boolean_Boolean_Boolean(q,r,s,t){{if(!this.Down){return 0;
}if((s&&!t)){return this.Up(4);
}(this.DownFor=$f(this.DownFor + q));
(this.Helped=((r&&!s)?$f(this.Helped + q):0));
if((this.Helped>=1.999899983406067)){return this.Up(2);
}if((this.DownFor>=$f(this.ComesTo - 9.999999747378752E-05))){return this.Up(3);
}return 1;
}
}
Up(u){{(this.Down=false);
return u;
}
}
}
class _7{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _8{
constructor(){this.At=0;this.Climbing=false;this.On=new _4();this.cameOffTheFloor=false;this.pace=new _7();this.since=0.3499999940395355;}
Climbs(x,z,w,v,q){{if(!this.Climbing){return 0;
}if((v||!_14(w))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_42(x)>=0.10000000149011612)));
let y=(this.cameOffTheFloor?(-_42(x)):_15(x,z));
(this.At=$f(this.At + $f($f(y*_16(this.pace,y,(w>0),this.At))*q)));
if(((y>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((y<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_45(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(u){{(this.Climbing=false);
(this.since=0);
(this.At=_45(this.At,0,this.On.Length));
return u;
}
}
Onto(u){let $1;{return($1=u,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){{(this.On=A);
(this.At=_45(B,0,A.Length));
(this.cameOffTheFloor=C);
(this.Climbing=true);
}
}
}
class _9{
constructor(){}
}
class _a{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _b{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _r();this.laden=false;this.pushed=new _r();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _b();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _c{
constructor(){this.before=new _r();this.stand=new $Table();this.stepped=false;this.wished=new _r();}
Given(F){let $1,$2;{let D;let E=0;
if(($2=this.stand.read(F,($1={v:null}),null),(D=$1.v),$2)){{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){(E=_4f(E,$at(D.room,G).given));
}}
}return E;
}
}
Stand(F,B,c){let $1,$2;{let D;if(((B==null)||(B.length===0))){this.stand.delete(F);
return;
}
if(!($2=this.stand.read(F,($1={v:null}),null),(D=$1.v),$2)){this.stand.set(F,(D=new _e()));
}(D.at=B);
(D.faces=c);
if((D.room.length<B.length)){(D.room=$sized(D.room,B.length,()=>new _d(),true));
}}
}
Step(B,H,q,P,M){let $1,$2,$3;{if((this.stand.size===0)){return H;
}let I=new _q().$new(H.x,H.z).magnitude;
let J=((this.stepped&&(I>9.999999747378752E-06))&&(new _q().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _q().$new(this.wished.x,this.wished.z).magnitude)));
let K=null;
for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((L.met&&J)){(L.stuck=$f(L.stuck + q));
if(((L.stuck>0.10000000149011612)&&!L.turned)){($1=[true,(-L.side|0),0],(L.turned=$1[0]),(L.side=$1[1]),(L.stuck=$1[2]));
}else{if((L.turned&&((K??(K=((M==null)||M(_58(H,I)))))===true))){(L.given=_4h(2,$f(L.given + $f(q /((L.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!L.met){($2=[_4f(0,$f(L.given - $f(q / 1.2000000476837158))),0,(L.turned&&(L.given>0))],(L.given=$2[0]),(L.stuck=$2[1]),(L.turned=$2[2]));
}}(L.met=false);
}
}
}}
($3=[B,H,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let N=0;
for(;(N<2);(N=(N + 1|0))){for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((_42($f($at(D.at,G).y - B.y))>1.399999976158142)){continue;
}if((D.faces !=null)){let O=$at(D.faces,G);
(H=_3f(B,H,O.at,_3h($f($f(O.at.y - B.y)- P),L.given),$f(2*q),L));
}
(H=_3f(B,H,$at(D.at,G),_3g(L.given),$f(2*q),L));
}
}
}}
}}
return H;
}
}
}
class _d{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _d();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _e{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _d());}
}
class _f{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _f();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _g{
constructor(){this.canopies=[];this.rooms=[];}
}
class _h{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _h();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(R){{let Q=this.Inside(R);
return((((Math.abs($at(Q,0))<=$at(this.size,0))&&(Math.abs($at(Q,2))<=$at(this.size,2)))&&($at(Q,1)>=(-0.3)))&&($at(Q,1)<=$at(this.size,1)));
}
}
Inside(R){{let S=($at(R,0)- $at(this.at,0));
let T=($at(R,2)- $at(this.at,2));
return [((S*this.cos)-(T*this.sin)),($at(R,1)- $at(this.at,1)),((S*this.sin)+(T*this.cos))];
}
}
$new(B,U,V,W,X){{(this.at=B);
(this.size=U);
(this.sin=V);
(this.cos=W);
(this.doors=X);
}
return this;}
}
class _i{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _j{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _k{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _l{
constructor(){this.At=new _r();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aa,H,q){let $1,$2,$3;{let Y,Z;(this.Rise=_35(this.Rise,q,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(aa,_56(H,_55(_59(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(Y=$1.v),(Z=$2.v),$3));
if(((this.Rise>0)&&Z)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_57(this.At,aa).sqrMagnitude<9.999999974752427E-07))?$f(this.still + q):0));
(this.InAir=((this.Rise>0)||(!Y&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(ab,q){{(this.hauled=(ab?$f(this.hauled + q):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(aa,H,ac,ad,ae,af,q){{(this.Rise=ac);
(this.InAir=ad);
(this.At=aa);
if((ad||ae)){if(ae){(this.Rise=af);
}this.Flies(aa,H,q);
}
else{this.Walks(aa,H);
}(this.Lift=$f((((ad||ae)||this.InAir)?this.Lift:_45($f($f(this.Lift + aa.y)- this.At.y),(-0.5),0.5))*_4a($f((-q)/ _4f(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(aa,H){let $1,$2,$3;{let ag=aa;
let E=(-1);
let ah=_2o(H).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let ai of this.lifts){{let aj=this.moves(aa,H,ai,($1={v:null}),($2={v:null}));
let ak=_2o(_57(aj,aa)).magnitude;
if((ak>$f(E + 9.999999747378752E-05))){($3=[aj,ak],(ag=$3[0]),(E=$3[1]));
}if((ak>=$f(ah*this.numbers.slidesByStepsAt))){break;
}}
}
return ag;
}
}
$new(al,am){{(this.moves=al);
(this.numbers=(am??new _1()));
}
return this;}
Walks(aa,H){let $1,$2,$3;{let Y;let an=this.Strode(aa,H);
let ao=($3=this.moves(an,_55(_53(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(Y=$1.v),$3);
(this.At=(Y?ao:an));
(this.InAir=!Y);
(this.Rise=0);
}
}
}
class _m{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _m();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _n{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _n();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _o{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _o();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(L,ap,aq,ar){{(this.r=L);
(this.g=ap);
(this.b=aq);
(this.a=ar);
}
return this;}
get linear(){{return new _o().$new_Single_Single_Single_Single(_4c(this.r),_4c(this.g),_4c(this.b),this.a);
}
}
}
class _p{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _p();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(S,as_,T,D){{(this.x=S);
(this.y=as_);
(this.z=T);
(this.w=D);
}
return this;}
}
class _q{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _q();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let at=this.magnitude;
if((at>9.999999747378752E-06)){this.$set(_4w($copy(this),at));
}else{this.$set(_4x());
}}
}
$new(S,as_){{(this.x=S);
(this.y=as_);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let au=new _q().$new(this.x,this.y);
au.Normalize();
return au;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _r{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _r();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(S,as_,T){{(this.x=S);
(this.y=as_);
(this.z=T);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _52(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _s{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _s();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(av){{let ar=_4f(0,$f($f(_42($f(this.x - av.x))- this.w)- av.w));
let aq=_4f(0,$f($f(_42($f(this.y - av.y))- this.h)- av.h));
return _4n($f($f(ar*ar)+ $f(aq*aq)));
}
}
In(aw){{return(($f(_42(this.x)- this.w)<$f(aw*0.5))&&($f(_42(this.y)- this.h)<0.5));
}
}
Over(av){{return $f(_4f(0,$f(_4h($f(this.x + this.w),$f(av.x + av.w))- _4f($f(this.x - this.w),$f(av.x - av.w))))*_4f(0,$f(_4h($f(this.y + this.h),$f(av.y + av.h))- _4f($f(this.y - this.h),$f(av.y - av.h)))));
}
}
}
class _t{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _u{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _u();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _v{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _w{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _w();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _x{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _r();this.hem=0;this.placed=false;this.pos=new _q();this.share=0;this.side=0;this.size=(-1);this.x=new _y();this.xs=[];this.y=new _y();this.ys=[];}
Best(ax,aD,aC){let $1,$2,$3,$4;{$sorts(ax,((ar,aq)=>{{return $less(ar[0],aq[0]);
}
}));
let ay=Infinity;
{let G=0;
for(;((G<ax.length)&&(G<10));(G=(G + 1|0))){let B,aq,az,aA;let aB=$f($at(ax,G)[0] +((($1=aC)==null?null:$1($at(ax,G)[1]))??0));
if((aB>=ay)){continue;
}(ay=aB);
($2=$at(ax,G),(B=$2[1]),(aq=$2[2]),(az=$2[3]),(aA=$2[4]));
($3=[aq,az,aA],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_5n(B.x,B.w,aD.x,aD.w),_5n(B.y,B.h,aD.y,aD.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,aF,aE,aD,aI,aH,aC){let $1;{let ax=[];
for(let aq of _5k(A,$f($f($f($f(aE.aspect - 0.07999999821186066)*aF)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let az of _5w){{let D,aG;if(((az<1)&&($f(aH*az)<0.025974001735448837))){continue;
}($1=this.Sized(aq,aH,az,aF,aE.aspect),(D=$1[0]),(aG=$1[1]));
this.Weigh(ax,aq,D,aG,az,aD,aI,aE.aspect);
}
}
}}
this.Best(ax,aD,aC);
}
}
Hang(D,aG,aE,aJ,c,q){let $1;{let aD=aE.Box(aJ.at,_5v,aJ.size);
if((!this.placed||(this.aspect !==aE.aspect))){let ax=[];
this.Weigh(ax,null,D,aG,1,aD,c,aE.aspect);
if((ax.length===0)){return null;
}this.Best(ax,aD,null);
(this.aspect=aE.aspect);
}
let aK=this.Keep(new _q().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,c,aE.aspect);
(this.pos=(this.placed?_4r(this.pos,aK,$f(1 - _4a($f((-5)*q)))):aK));
(this.placed=true);
let B=this.Keep(this.pos,D,aG,aD,c,aE.aspect);
return($1=new _s(),($1.x=B.x),($1.y=B.y),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),($1.much=1),$1);
}
}
Keep(aK,D,aG,aD,aI,aw){let $1,$2,$3;{let aL=_4f(0,$f($f($f(aw*0.5)- 0.03999999910593033)- D));
let aM=_4f(0,$f(0.46000000834465027 - aG));
let aN=($1=new _s(),($1.x=_45(aK.x,(-aL),aL)),($1.y=_45(aK.y,(-aM),aM)),($1.w=D),($1.h=aG),$1);
if((_5m(aN,aI)<=0)){return new _q().$new(aN.x,aN.y);
}this.Rooms(D,aG,aD,aI,aw,aN);
let ay=Infinity;
let ag=new _q().$new(aN.x,aN.y);
for(let aO of this.xs){{for(let aP of this.ys){{let aQ=_5m(($2=new _s(),($2.x=aO),($2.y=aP),($2.w=D),($2.h=aG),$2),aI);
let aB=$f($f($f(aQ*4000)+((aQ>0)?60:0))+ new _q().$new($f(aO - aN.x),$f(aP - aN.y)).magnitude);
if((aB<ay)){($3=[aB,new _q().$new(aO,aP)],(ay=$3[0]),(ag=$3[1]));
}}
}
}}
return ag;
}
}
PlaceLine(A,aF,aE,aJ,c,U,q,aC){let $1,$2,$3;{let D,aG,aR;(this.head=((this.placed&&(_57(aJ.at,this.head).magnitude<1))?_4z(this.head,aJ.at,$f(1 - _4a($f((-9)*q)))):aJ.at));
let aD=aE.Box(this.head,_5v,aJ.size);
let aI=c;
let aS=$copy(aE.Box(aJ.at,_5u,$f(aJ.size*1.1200000047683716)));
(aS.much=3);
if(aS.In(aE.aspect)){aI.push($copy(aS));
}let aH=_5e(aD.far,aE.tall,U);
if((((this.block==null)||(this.aspect !==aE.aspect))||(this.size !==U))){this.Choose(A,aF,aE,aD,aI,aH,aC);
}($1=[U,aE.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,aH,this.share,aF,aE.aspect),(D=$2[0]),(aG=$2[1]),(aR=$2[2]));
(this.em=aR);
let aK=this.Keep(new _q().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,aI,aE.aspect);
if(!this.placed){(this.pos=aK);
}(this.placed=true);
let aT=((_4v(aK,this.pos).magnitude<0.029999999329447746)?aK:_4r(this.pos,aK,$f(1 - _4a($f((-14)*q)))));
(this.pos=this.Keep(aT,D,aG,aD,aI,aE.aspect));
return($3=new _s(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=D),($3.h=aG),($3.ahead=aD.ahead),($3.far=aD.far),($3.much=1),$3);
}
}
Rooms(D,aG,aD,aI,aw,aY){let $1;{let aU;const aV=(au)=>{{this.xs.push(_45(au,(-aL),aL));
return;
}
};
const aW=(au)=>{{this.ys.push(_45(au,(-aM),aM));
return;
}
};
const aX=(aq)=>{{{let aA=(-1);
for(;(aA<2);(aA=(aA + 2|0))){aV($f(aq.x + $f($f(aA)*$f($f(aq.w + D)+ 0.012000000104308128))));
aW($f(aq.y + $f($f(aA)*$f($f(aq.h + aG)+ 0.012000000104308128))));
}
}
return;
}
};
let aL=$f($f($f(aw*0.5)- 0.03999999910593033)- D);
let aM=$f(0.46000000834465027 - aG);
(this.xs.length=0);
(this.ys.length=0);
if(((aL<0)||(aM<0))){return;
}aX(aD);
aV(aD.x);
aW($f(aD.y - $f(0.6000000238418579*aD.h)));
aW(aD.y);
aW($f(aD.y + $f(0.5*aD.h)));
for(let aq of aI){{aX(aq);
}}
if(($1=aY,($1 !=null&&((aU=$1),true)))){aV(aU.x);
aW(aU.y);
}
{let az=(-2);
for(;(az<3);(az=(az + 1|0))){aV($f($f($f(az)*0.5)*aL));
aW($f($f($f(az)*0.5)*aM));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aq,aH,az,aF,aw){{let aR=$f(_4f(_4h($f(aH*az),$f($f($f(aw - 0.07999999821186066)/ $f(aq.wide + $f(2*this.hem)))*aF)),0.026000000536441803)/ aF);
return [$f($f($f(aq.wide*0.5)+ this.hem)*aR),$f($f($f(aq.High*0.5)+ this.hem)*aR),aR];
}
}
Weigh(ax,aq,D,aG,az,aD,aI,aw){let $1;{this.Rooms(D,aG,aD,aI,aw,null);
for(let aO of this.xs){{for(let aP of this.ys){{let B=($1=new _s(),($1.x=aO),($1.y=aP),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),$1);
let aQ=_5m(B,aI);
let aA=(($f(aO - D)>=$f(aD.x + aD.w))?1:(($f(aO + D)<=$f(aD.x - aD.w))?(-1):0));
let Y=($f(aP + aG)<=$f(aD.y - $f(aD.h*0.5)));
let aN=(aD.far<1.7000000476837158);
let aB=$f($f($f($f($f($f($f($f($f($f($f(aQ*4000)+((aQ>0)?60:0))+ $f(B.Apart(aD)*7))+ $f(_4f(0,$f($f(2*D)- $f(aw*0.6200000047683716)))*1.5))+((aq==null)?0:$f($f($f(_4g(0,(aq.lines - 3|0)))*0.11999999731779099)+ $f(aq.uneven*0.30000001192092896))))+ $f($f(1 - az)*3))+((aA !==0)?$f(_42($f(aP - aD.y))*0.800000011920929):(Y?0.1599999964237213:0.10000000149011612)))+(((aN&&(aA===0))&&!Y)?6:0))+(((aN&&(aA !==0))&&($f(aP - aG)>aD.y))?2:0))-(((aA !==0)&&(((aD.x>0)?(-1):1)===aA))?0.05000000074505806:0))+ $f(_42(aO)*0.05000000074505806));
ax.push([aB,B,aq,az,aA]);
}
}
}}
}
}
}
class _y{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _y();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(ba,aq,aZ){{return((this.s !==0)?$f(aq + $f($f(this.s)*$f($f(aZ + ba)+ this.gap))):$f(aq + $f(this.gap*aZ)));
}
}
}
class _z{
constructor(){this.ahead=new _r();this.aspect=0;this.eye=new _r();this.right=new _r();this.tall=0;this.up=new _r();}
$copy(){const o=new _z();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,ba,U){let $1,$2,$3;{let bb=_57(B,this.eye);
let bc=_4y(bb,this.ahead);
let S=_4y(bb,this.right);
let as_=_4y(bb,this.up);
let az=$f(U / $f($f(2*this.tall)*_4f($f(bc - 0.09000000357627869),0.10000000149011612)));
let aq=($1=new _s(),($1.w=$f(ba.x*az)),($1.h=$f(ba.y*az)),($1.ahead=bc),($1.far=bb.magnitude),($1.much=1),$1);
if((bc>0.11999999731779099)){($2=[$f(S / $f($f(bc*2)*this.tall)),$f(as_ / $f($f(bc*2)*this.tall))],(aq.x=$2[0]),(aq.y=$2[1]));
}else{($3=[((S<0)?(-9):9),_45($f(as_ / $f($f(_4f(_42(S),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aq.x=$3[0]),(aq.y=$3[1]));
}return aq;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bd,be,bf,ai,bg,aw){let $1;{($1=[bd,be,bf,ai,bg,aw],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _10(S,ba){{return _45(S,(-ba),ba);
}
}
function _11(bh,bi,bj){{return(bh?bi:bj);
}
}
function _12(B,bk,m){{let aa=new _q().$new($f(B.x - bk.x),$f(B.z - bk.z));
let bl=_43(aa.x,aa.y);
let ay=$f(aa.magnitude + 0.03999999910593033);
{let az=0;
for(;(az<2);(az=(az + 1|0))){for(let ar of _5o){{let aD=_4s(new _q().$new(_4m($f(bl + ar)),_48($f(bl + ar))),((az===0)?0.44999998807907104:0.30000001192092896));
if((((_4t(aa,aD).magnitude>ay)&&m($f(B.x + $f(aD.x*0.5)),$f(B.z + $f(aD.y*0.5))))&&m($f(B.x + aD.x),$f(B.z + aD.y)))){return aD;
}}
}
}}
return null;
}
}
function _13(B,bn,bo,bk){{let aj=new _q().$new($f(bk.x - B.x),$f(bk.z - B.z));
let bm=aj.magnitude;
if(((((bm>2.3499999046325684)||(_42($f(bk.y - B.y))>1.600000023841858))||(_4q(aj,bn)<=0))||(_42($f($f(aj.x*bn.y)- $f(aj.y*bn.x)))>=0.8999999761581421))){return 1;
}return _47($f($f($f(bm - 1.2000000476837158)- $f(bo*0.029999999329447746))/ 0.5499999523162842));
}
}
function _14(w){{return(w<2);
}
}
function _15(x,z){{return((_42(x)<0.10000000149011612)?0:((z>32)?(-x):x));
}
}
function _16(R,y,bp,B){{let bo=(bp?R.upLaden:R.up);
if((y<0)){(bo=$f(bo*R.downTimesAsFast));
}return((R.pullsAtEachRung<=0)?bo:$f(bo*$f(1 - $f(R.pullsAtEachRung*_48($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _17(bx,aU,bv,br){let $2,$3,$4;{const bq=()=>{let $1;{return $f(aU.syllable*$f(1 + $f(aU.spread*$f($f(2*br(($1=bs,(bs=($1 + 1|0)),$1)))- 1))));
}
};
let bt=[];
let g=aU.before;
let bs=0;
{let az=0;
for(;(az<$i(aU.lead));(az=(az + 1|0))){let bu=bq();
bt.push(($2=new _a(),($2.at=g),($2.seconds=bu),($2.pitch=bv),($2.loud=$f(aU.loud*0.5)),$2));
(g=$f(g + bu));
}
}
if((aU.lead>0)){(g=$f(g + aU.leadGap));
}let bw=_1a(bx);
let by=0;
{let bz=0;
for(;(bz<bw.length);(bz=(bz + 1|0))){let bA,bB;($3=$at(bw,bz),(bA=$3[0]),(bB=$3[1]));
let bC=0;
for(let D of bA){{(bC=(bC + _1c(D)|0));
}}
let B=0;
{let bD=0;
for(;(bD<bA.length);(bD=(bD + 1|0))){let bE=_1c($at(bA,bD));
let bF=_1b($at(bA,bD));
let bG=((bE===1)&&_18($at(bA,bD)));
{let az=0;
for(;(az<bE);(az=(az + 1|0)),(B=(B + 1|0))){let bu=bq();
let bH=((aU.stress==="first")?(az===0):((aU.stress==="last")?(az===(bE - 1|0)):false));
let bI=((bC - 1|0)- B|0);
let z=bv;
if((bB&&(bI<2))){(z=$f(z + $f($f(aU.question*$f((2 - bI|0)))/ 2)));
}else{if((!bB&&(bI<3))){(z=$f(z + $f($f(aU.fall*$f((3 - bI|0)))/ 3)));
}}let bJ=$f($f(aU.loud*((bH||(aU.stress==="even"))?1:0.75))*((Math.imul(B,2)>=bC)?aU.second:1));
bt.push(($4=new _a(),($4.at=g),($4.seconds=bu),($4.pitch=z),($4.loud=bJ),($4.stressed=bH),($4.small=bG),($4.ends=(bI===0)),($4.word=by),($4.sentence=bz),($4.onset=$at(bF,az)[0]),($4.vowel=$at(bF,az)[1]),$4));
(g=$f(g + bu));
}
}
(by=(by + 1|0));
if((bD<(bA.length - 1|0))){(g=$f(g + aU.wordGap));
if(_3i($at(bA,bD))){(g=$f(g + aU.afterNumber));
}}
}
}
if((bz<(bw.length - 1|0))){(g=$f(g + aU.sentenceGap));
}}
}
return bt;
}
}
function _18(bK){{return Murmur_smallWords.has($trim($lower(bK),[46,44,63,33,59,58,39]));
}
}
function _19(bt){{return((bt.length===0)?0:$at(bt,(bt.length - 1|0)).End);
}
}
function _1a(bL){{let ax=[];
let bx=[];
for(let bM of bL.split($char(32))){{if((bM.length===0)){continue;
}if((_1c(bM)>0)){bx.push(bM);
}let bN=$code(bM,(bM.length - 1|0));
if((((bN===46)||(bN===63))||(bN===33))){if((bx.length>0)){ax.push([bx,(bN===63)]);
}(bx=[]);
}
}
}
if((bx.length>0)){ax.push([bx,false]);
}return ax;
}
}
function _1b(bK){{let ax=[];
for(let bO of $lower(bK).split($char(45))){{let aK=_1c(bO);
let aa=ax.length;
let bP=32;
let e=32;
for(let bQ of $chars(bO)){{if(!$letter(bQ)){continue;
}if(("aeiouy".indexOf($char(bQ))<0)){(bP=bQ);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ax.length - aa|0)<aK)){ax.push([bP,bQ]);
}(bP=32);
}
}(e=bQ);
}
}
{while((((ax.length - aa|0)<aK))){ax.push([bP,101]);
}}
}
}
return ax;
}
}
function _1c(bK){{let bs=0;
for(let bO of $lower(bK).split($char(45))){{let bR=0;
let bS=0;
let bT=false;
for(let bQ of $chars(bO)){{if(!$letter(bQ)){continue;
}(bS=(bS + 1|0));
let au=("aeiouy".indexOf($char(bQ))>=0);
if((au&&!bT)){(bR=(bR + 1|0));
}(bT=au);
}
}
if((bS===0)){continue;
}let bU=$text($chars(bO).filter((v)=>$letter(v)));
if((((bR>1)&&bU.endsWith("e"))&&!bU.endsWith("le"))){(bR=(bR - 1|0));
}(bs=(bs + Math.max(1,bR)|0));
}
}
return bs;
}
}
function _1d(bV){{let R=new _7();
if(!bV){return R;
}let O=new _0();
(R.up=O.ladderUp);
(R.upLaden=O.ladderUpLaden);
(R.downTimesAsFast=O.ladderDownTimesAsFast);
(R.pullsAtEachRung=O.ladderPullsAtEachRung);
return R;
}
}
function _1e(aF,bW){{return $f($f(4*aF)/ bW);
}
}
function _1f(bV){{let bs=new _1();
if(!bV){return bs;
}let O=new _0();
(bs.walkPace=O.walkPace);
(bs.runTimesAsFast=O.runTimesAsFast);
(bs.startsIn=O.startsIn);
(bs.stopsIn=O.stopsIn);
(bs.turnsRoundIn=O.turnsRoundIn);
(bs.jumpSpeed=_1e(O.jumpHigh,O.jumpHangs));
(bs.fallsBy=_1g(O.jumpHigh,O.jumpHangs));
(bs.jumpLateBy=O.jumpLateBy);
(bs.jumpEarlyBy=O.jumpEarlyBy);
(bs.steersInAir=O.steersInAir);
(bs.keepsToGround=O.keepsToGround);
(bs.stepUp=O.stepUp);
(bs.slidesByStepsAt=O.slidesByStepsAt);
(bs.stepsEaseIn=O.stepsEaseIn);
(bs.hoistsUp=O.hoistsUp);
(bs.ropeLadderPace=O.ropeLadderPace);
(bs.swimPace=O.swimPace);
(bs.swimHardTimesAsFast=O.swimHardTimesAsFast);
(bs.headAboveWater=O.headAboveWater);
(bs.haulsOutAfter=O.haulsOutAfter);
(bs.diveOut=O.diveOut);
(bs.diveUp=O.diveUp);
(bs.waterStops=O.waterStops);
(bs.divesLookingDown=O.divesLookingDown);
(bs.haulsOntoRaftIn=O.haulsOntoRaftIn);
(bs.haulsOntoHullIn=O.haulsOntoHullIn);
(bs.posesIn=O.posesIn);
(bs.headBobs=O.headBobs);
(bs.headBobsRound=O.headBobsRound);
return bs;
}
}
function _1g(aF,bW){{return $f($f(8*aF)/ $f(bW*bW));
}
}
function _1h(aA,ba,bX,bY){{(aA.feet.z=_31(aA.feet.z,bX));
(aA.feet.x=_10(aA.feet.x,ba));
(aA.feet.y=bY);
}
}
function _1i(bs,aA,ca,ba,bX,bh,q){{let bZ=_2o(ca);
let cb=bZ.magnitude;
let cc=_1j(bs,bh);
if((cb<=cc)){return 0;
}(aA.feet=$copy(_39($copy(aA.feet),bZ,cb,cc,bs.slidesBy,bs.slidesAtMost,q)));
return(_3a($copy(aA.feet),ba,bX,cb,cc,bh,bs.tippedOffFrom)?2:1);
}
}
function _1j(bs,bh){{return _11(bh,bs.slipsOnRaft,bs.slipsInHull);
}
}
function _1k(bs,aA,cf,cd,bp,ce,q){{let bo=$f($f(bs.deckPace*_29(bs,cd,bp))*ce);
if((((bs.startsIn<=0)&&(bs.stopsIn<=0))&&(bs.turnsRoundIn<=0))){return _3e(aA.yaw,cf,$f(bo*q));
}(aA.pace=_28(bs,aA.pace,_3e(aA.yaw,cf,bo),q));
return _55(aA.pace,q);
}
}
function _1l(bs,aA,cg,ch){{(aA.diving=true);
(aA.diveWet=false);
(aA.rise=0);
(aA.diveSpeed=$copy(_34(cg,ch,bs.diveOut,bs.diveUp)));
}
}
function _1m(ci){{{let bb=1;
for(;(bb<=3.009999990463257);(bb=$f(bb + 0.5))){if((ci(bb)<1.5)){return false;
}}}
return true;
}
}
function _1n(bs,aA,ck,q){{let cj=false;
if(!aA.diveWet){(aA.diveSpeed=_56(aA.diveSpeed,_55(_53(),$f(bs.fallsBy*q))));
(cj=(aA.diveWet=($f(aA.at.y + bs.eyesHigh)<=ck)));
}
else{(aA.diveSpeed=_55(aA.diveSpeed,_4a($f((-q)*bs.waterStops))));
}(aA.at=_56(aA.at,_55($copy(aA.diveSpeed),q)));
return cj;
}
}
function _1o(bs,aA,ck,cl,q){{if(((!aA.diveWet&&(cl>ck))&&(aA.at.y<=cl))){(aA.diving=(aA.swimming=(aA.inAir=false)));
(aA.at.y=cl);
(aA.rise=0);
(aA.fly=_5a());
return 1;
}
if((aA.at.y<$f($f($f(cl + 0.20000000298023224)- bs.eyesHigh)+ 0.8999999761581421))){(aA.at.y=$f($f(cl + 1.100000023841858)- bs.eyesHigh));
(aA.diveSpeed.y=_4f(aA.diveSpeed.y,0));
}
let cm=$f(_43((-aA.diveSpeed.y),new _q().$new(aA.diveSpeed.x,aA.diveSpeed.z).magnitude)*57.295780181884766);
(aA.pitch=_4i(aA.pitch,_45(cm,(-30),80),$f(160*q)));
(aA.swimming=true);
(aA.floatAt=ck);
(aA.under=_4f(0,$f($f(ck + bs.headAboveWater)- $f(aA.at.y + bs.eyesHigh))));
if((!aA.diveWet||(aA.diveSpeed.magnitude>=0.8999999761581421))){return 0;
}(aA.diving=false);
return 2;
}
}
function _1p(bs,z,y){{return(((bs.divesLookingDown>0)&&y)&&(z>=bs.divesLookingDown));
}
}
function _1q(aA){{(aA.bodyYaw=aA.yaw);
(aA.pitch=_4h(aA.pitch,(-40)));
(aA.pose=3);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _1r(aA,cg,i){cg=$copy(cg);{(cg.y=0);
(aA.stagger=_56(aA.stagger,cg));
(aA.staggeredAt=i);
}
}
function _1s(aA,i,q){{if(_2u(i,aA.staggeredAt)){(aA.stagger=_5a());
}let aD=aA.stagger;
(aA.stagger=_2c(aA.stagger,q));
return aD;
}
}
function _1t(bs,aA,cq,cr,bh,ck,cp,cn,bf,x,q){{if((!cn&&!bf)){(aA.haul=0);
return 1;
}
let co=((cn&&bf)&&(x>0.30000001192092896));
(aA.haul=_2m(aA.haul,co,q,_2l(bh,bs.haulsOntoRaftIn,bs.haulsOntoHullIn,cp)));
if((aA.haul>=1)){(aA.haul=0);
return 2;
}
(aA.at=$copy(_2p(cq,_2r(cq,cr),ck,bs.headAboveWater,bs.eyesHigh,aA.haul)));
(aA.swimming=true);
(aA.under=0);
(aA.floatAt=ck);
(aA.moving=_2q(aA.moving,(co?1:0),q));
return 0;
}
}
function _1u(aA,cs){{(aA.yaw=$f(aA.yaw + cs.x));
if(((aA.pose===3)||aA.onEdge)){(aA.yaw=_2h(aA.yaw,aA.bodyYaw));
}else{(aA.bodyYaw=aA.yaw);
}(aA.pitch=_2s(aA.pitch,cs.y,(aA.pose===3)));
}
}
function _1v(bs,aA,ai,cu,cv,q){{let ct=$f(1 - _4a($f((-q)/ bs.posesIn)));
(aA.restLowered=$f(ai - _2g(aA.pose,cu,ai)));
(aA.lowered=_4e(aA.lowered,$f(aA.restLowered + cv),ct));
(aA.backBy=_4e(aA.backBy,_2d(aA.pose),ct));
}
}
function _1w(aA,v){{if((!v||(aA.pose===0))){return v;
}let cw=_2k(aA.pose);
_1y(aA);
return !cw;
}
}
function _1x(aA,cy,j,k,l,m,n,cz,cx){{let o=((aA.pose===3)||((j&&(aA.pose===2))&&cx()));
let aT=cy.Next(aA.pose,j,k,l,m,n,o);
if((aT===aA.pose)){return false;
}if(((aT===2)&&!_2k(aA.pose))){(aA.bodyYaw=aA.yaw);
(aA.onEdge=cz());
}
if((aT===3)){(aA.pitch=_4h(aA.pitch,(-40)));
}(aA.pose=aT);
if(!_2k(aT)){(aA.onEdge=false);
(aA.restingAt=(-1));
}
return true;
}
}
function _1y(aA){{(aA.pose=0);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _1z(aA,cA,cB,cC,cD){{(aA.bodyYaw=(aA.yaw=cA));
(aA.pose=cB);
(aA.onEdge=cC);
(aA.restingAt=cD);
if((cB===3)){(aA.pitch=_4h(aA.pitch,(-40)));
}}
}
function _20(aA,ck,q){{(aA.floatAt=ck);
(aA.under=0);
(aA.breath=_47($f(aA.breath + $f(q / 3))));
}
}
function _21(bs,aA,ck,cl,cG,q){{let cE=aA.swimming;
let cF=_30(aA.at.y,cl,ck,bs.headAboveWater,bs.eyesHigh);
(aA.settledWater=_38(cG,aA.settledWater,ck,q,bs.waterSettlesIn));
(aA.swimming=(_33($f(ck - cl),$f(aA.settledWater - cl),cE,bs.eyesHigh,bs.swimsFromDeep,bs.swimMargin)&&(cE||!cF)));
let cH=((aA.swimming&&!cE)&&aA.inAir);
if(cH){(aA.under=_2x(aA.rise));
(aA.floatAt=ck);
}
if(aA.swimming){(aA.inAir=false);
}return((aA.swimming===cE)?0:(cH?2:(cE?3:1)));
}
}
function _22(aA,cI){{if((cI<0.4000000059604645)){(aA.under=$f(aA.under + _2t(cI)));
}}
}
function _23(bs,aA,H,z,x,q){{(aA.breath=_32(aA.breath,aA.under,q,bs.breathLasts));
if((aA.under>0)){(aA.at=_57(aA.at,_2n(H,z,x)));
}(aA.at.y=_2w(aA.floatAt,bs.headAboveWater,aA.under,bs.eyesHigh));
(aA.stroke=$f(aA.stroke + _3b(aA.under,aA.moving,q)));
}
}
function _24(bs,aA,z,x,ck,cK,cJ,cL,q){{(aA.floatAt=_36(aA.floatAt,ck,q,bs.swimCalm,bs.headAboveWater));
let ca=_3c(z,x,bs.swimPace,aA.under,aA.breath,cJ);
let E=_3d(bs.divesDeepest,cK);
(aA.under=_45($f(aA.under + $f(ca*q)),0,E));
if((cL>=0)){(aA.under=_45(cL,0,E));
(aA.breath=1);
}
return $f($f(aA.floatAt + bs.headAboveWater)- aA.under);
}
}
function _25(bs,aA){{let cM=$f(aA.stroke*2.5999999046325684);
let cN=$f(bs.headBobs*_42(_4m(cM)));
return((bs.headBobsRound<=0)?cN:_4e(cN,$f($f($f(bs.headBobs*aA.moving)*0.5)*$f(1 - _48($f(2*cM)))),bs.headBobsRound));
}
}
function _26(bs,aA,cO,bB,cK,q){{(aA.askedJump=(bB?0:$f(aA.askedJump + q)));
(aA.offGround=(cO?0:$f(aA.offGround + q)));
if(cO){(aA.leapt=false);
}let cP=(cO||(((bs.jumpLateBy>0)&&!aA.leapt)&&(aA.offGround<=bs.jumpLateBy)));
let cQ=(bB||((bs.jumpEarlyBy>0)&&(aA.askedJump<=bs.jumpEarlyBy)));
if(((!cP||!cQ)||(cK>=0.5))){return false;
}(aA.leapt=true);
(aA.askedJump=1000);
(aA.jumpedFrom=$copy(aA.at));
(aA.jumpTop=aA.at.y);
return true;
}
}
function _27(aA,H,cf,q){{(aA.stroke=_2v(aA.stroke,H,aA.swimming));
(aA.moving=_37(aA.moving,cf,q));
}
}
function _28(bs,bo,ah,q){{let i=bo.magnitude;
let cR=ah.magnitude;
let cS=((cR<$f(i*0.5))?bs.stopsIn:((i<0.009999999776482582)?bs.startsIn:_4e(bs.startsIn,bs.turnsRoundIn,$f($f(1 - $f(_4y(bo,ah)/ _4f($f(i*cR),9.999999974752427E-07)))*0.5))));
if((cS<=0)){return ah;
}return _51(bo,ah,$f($f($f(bs.walkPace*bs.runTimesAsFast)/ cS)*q));
}
}
function _29(bs,cd,bp){{return(cd?$f(bs.runTimesAsFast*(bp?bs.runLadenShare:1)):1);
}
}
function _2a(bs,aA,cU,q){{let cT=_2z(aA.swimming,cU.hauls,bs.swimPace,cU.strokesHard,bs.swimHardTimesAsFast,cU.wearySlows,cU.weary,bs.walkPace,_29(bs,cU.runs,cU.laden),cU.going,cU.crouches,bs.wadePace,cU.depth);
let ah=_55(cU.heading,cT);
if(!aA.inAir){(aA.pace=_28(bs,aA.pace,ah,q));
(aA.fly=_56(aA.pace,cU.pushed));
}
else{if(((bs.steersInAir>0)&&(cU.heading.sqrMagnitude>0.009999999776482582))){(aA.fly=_51(aA.fly,ah,$f(bs.steersInAir*q)));
}(aA.pace=aA.fly);
}
return _55(aA.fly,q);
}
}
function _2b(S){{(S=_47(S));
return $f($f(S*S)*$f(3 - $f(2*S)));
}
}
function _2c(cV,q){{let cn=_55(cV,_4a($f((-q)/ 0.30000001192092896)));
return((cn.sqrMagnitude<9.999999974752427E-07)?_5a():cn);
}
}
function _2d(R){{return((R===3)?0.36000001430511475:0);
}
}
function _2e(cW,b){{return(_42($f(b - cW))<0.3499999940395355);
}
}
function _2f(cY,cX,cW){{(cW.v=0);
{let bb=0.05000000074505806;
for(;(bb<=0.8001000285148621);(bb=$f(bb + 0.05000000074505806))){let aG=cX(bb);
if(($f(cY - aG)>0.4000000059604645)){(cW.v=$f(bb - 0.11999999731779099));
return true;
}
if((_42($f(aG - cY))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _2g(R,cu,ai){let $1;{return($1=R,$1===1?(cu?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ai:$throw('SwitchExpressionException'));
}
}
function _2h(da,cZ){{return $f(cZ + _45(_49(cZ,da),(-120),120));
}
}
function _2i(i,j,k,l,m,n,o){{if(!m){return 0;
}if(((i>=2)&&k)){return 0;
}if(((i===1)&&l)){return 0;
}if(((i===3)&&!o)){return 2;
}if(!j){return i;
}switch(i){
case 0:{return(((k||l)||!n)?(l?0:1):2);
}
case 1:{return((k||!n)?0:2);
}
case 2:{return(o?3:2);
}
default:{return 2;
}
}
}
}
function _2j(R){{return((R===1)?0.5:1);
}
}
function _2k(R){{return(R>=2);
}
}
function _2l(bh,db,dc,cp){{return $f((bh?db:dc)*$f(1 + $f(0.25*cp)));
}
}
function _2m(dd,co,q,de){{return(co?$f(dd + $f(q / de)):_4f(0,$f(dd - $f(q*0.6000000238418579))));
}
}
function _2n(H,z,df){{return _55(_55(H,$f(1 - _48($f(z*0.01745329238474369)))),_47(df));
}
}
function _2o(au){{return new _r().$new_Single_Single_Single(au.x,0,au.z);
}
}
function _2p(cq,ch,ck,dg,dh,dd){{let bd=$f(_4f($f(ck + dg),$f(cq.y - 0.25))+ $f(dd*0.75));
return _56(new _r().$new_Single_Single_Single(cq.x,$f(bd - dh),cq.z),_55(ch,_4e(0.4000000059604645,0.10000000149011612,dd)));
}
}
function _2q(di,dj,q){{return _4e(di,dj,$f(1 - _4a($f((-q)/ 0.25))));
}
}
function _2r(cq,cr){{let ch=$copy(_57(cq,cr));
(ch.y=0);
return((ch.sqrMagnitude>9.999999747378752E-05)?ch.normalized:_54());
}
}
function _2s(z,dk,dl){{return _45($f(z - dk),(-80),(dl?40:85));
}
}
function _2t(dm){{return $f(0.4000000059604645 - dm);
}
}
function _2u(i,dn){{return((i - dn)>1.5);
}
}
function _2v(do_,H,dp){{return $f(do_ + $f(H.magnitude*(dp?0.8999999761581421:0.75)));
}
}
function _2w(dq,dg,dr,dh){{return $f($f($f(dq + dg)- dr)- dh);
}
}
function _2x(ac){{return _45($f((-ac)*0.11999999731779099),0,1);
}
}
function _2y(ds,do_){{return $f($f(0.03500000014901161*_4m($f(do_*2.200000047683716)))*(ds?0.30000001192092896:1));
}
}
function _2z(dp,dt,du,dv,dw,dx,dy,dz,dA,cm,bo,dB,cK){{return $f(dt*(dp?$f($f(du*(dv?dw:1))*$f(1 - $f(dx*dy))):_4e($f($f($f(dz*dA)*cm)*bo),dB,_4d(0.15000000596046448,1.100000023841858,cK))));
}
}
function _30(as_,cl,ck,dg,dh){{return(as_>_4f($f(cl + 0.029999999329447746),$f($f(ck + dg)- dh)));
}
}
function _31(T,bX){{return _45(T,$f((-bX)*0.41999998688697815),$f(bX*0.41999998688697815));
}
}
function _32(dC,dr,q,dD){{return _47($f(dC +((dr>0.05000000074505806)?$f((-q)/ dD):$f(q / 3))));
}
}
function _33(cK,dF,dp,dh,dG,dE){{if((cK>$f(dh + dE))){return true;
}return(dF>$f(dG +(dp?(-dE):dE)));
}
}
function _34(cg,ch,dH,dI){{return _56(_56(new _r().$new_Single_Single_Single(cg.x,0,cg.z),_55(ch.normalized,dH)),_55(_59(),dI));
}
}
function _35(ac,q,aD,E){{return _4f($f(ac - $f(aD*q)),(-E));
}
}
function _36(dq,ck,q,dJ,dg){{(dq=_4e(dq,ck,$f(1 - _4a($f((-q)/ _4e(0.10000000149011612,1.100000023841858,dJ))))));
return _4f(dq,$f($f(ck - dg)+ 0.05000000074505806));
}
}
function _37(di,cf,q){{return _4e(di,_47(cf.magnitude),$f(1 - _4a($f((-q)/ 0.25))));
}
}
function _38(cG,dK,ck,q,dL){{return(cG?ck:_4e(dK,ck,$f(1 - _4a($f((-q)/ dL)))));
}
}
function _39(dM,bZ,cb,cc,aD,E,q){{return _56(dM,_55(_58(bZ,cb),$f(_4h($f($f(cb - cc)*aD),E)*q)));
}
}
function _3a(dM,ba,bX,cb,cc,bh,dN){{let f=((_42(dM.x)>ba)||(_42(dM.z)>$f(bX*0.41999998688697815)));
return(f&&(cb>_4f($f(cc +(bh?0:0.14000000059604645)),dN)));
}
}
function _3b(dr,di,q){{return $f($f(((dr>0)?0.5:0.3499999940395355)*$f(1 - di))*q);
}
}
function _3c(z,x,du,dr,dC,cJ){{let ca=$f($f(_4m($f(z*0.01745329238474369))*x)*du);
if(((dr<=0)&&(z<25))){(ca=0);
}if((dC<=0)){(ca=(-1.600000023841858));
}else{if((dr>0)){(ca=$f(ca - 0.30000001192092896));
}}if(cJ){(ca=1.2000000476837158);
}return ca;
}
}
function _3d(dO,cK){{return _4h(dO,_4f(0,$f(cK - 0.699999988079071)));
}
}
function _3e(da,cf,cT){{return _55(_4p(_4o(0,da,0),new _r().$new_Single_Single_Single(cf.x,0,cf.y)),cT);
}
}
function _3f(B,H,dP,dR,dU,L){{let aa=new _q().$new($f(B.x - dP.x),$f(B.z - dP.z));
let aD=new _q().$new(H.x,H.z);
let cE=aa.magnitude;
let dQ=aD.sqrMagnitude;
if((((dR<=0)||(dQ<1.000000013351432E-10))||(_4q(aa,aD)>=0))){return H;
}let dS=_47($f((-_4q(aa,aD))/ dQ));
let ay=_4t(aa,_4s(aD,dS)).magnitude;
let dT=_4h(dR,$f(cE + dU));
if((ay>=$f(dT - 9.999999747378752E-06))){return H;
}(L.met=true);
let bl=((cE>9.999999747378752E-05)?_4w(aa,cE):_4u(aD.normalized));
let dV=new _q().$new(bl.y,(-bl.x));
let bo=aD.magnitude;
let dW=_4q(aD,dV);
if(((L.side===0)||(!L.turned&&(_42(dW)>$f(0.30000001192092896*bo))))){(L.side=((dW<0)?(-1):1));
}if(($f(dW*$f(L.side))<$f(0.800000011920929*bo))){(dW=$f($f(0.800000011920929*bo)*$f(L.side)));
}let aj=_4t(aa,_4s(dV,dW));
if((aj.magnitude<dT)){(aj=_4s(aj.normalized,dT));
}let dX=_4v(aj,aa);
let E=_4f(bo,((cE<dR)?dU:0));
if((dX.magnitude>E)){(dX=_4s(dX.normalized,E));
}return new _r().$new_Single_Single_Single(dX.x,H.y,dX.y);
}
}
function _3g(dY){{return $f(0.46000000834465027*_47($f(2 - dY)));
}
}
function _3h(ai,dY){{let dZ=_4n(_4f(0,$f(0.5625 - $f(ai*ai))));
let ea=$f(0.5600000023841858*_4h(1,$f(dZ / 0.75)));
return((dY<=1)?_4e($f($f(dZ + 0.11999999731779099)+ 0.03999999910593033),ea,dY):$f(ea*_4f(0,$f(2 - dY))));
}
}
function _3i(bK){{let D=$lower($trim(bK,[46,44,63,33,59,58]));
for(let bO of D.split($char(45))){{if(((bO.length>0)&&((((_5p.indexOf(bO)>0)||(_5q.indexOf(bO)>1))||(bO==="hundred"))||(bO==="thousand")))){return true;
}}}
return false;
}
}
function _3j(eb,ec){let $1;{let ag=(-1);
let dr=0;
{let G=0;
for(;(G<eb.canopies.length);(G=(G + 1|0))){let bQ=$at(eb.canopies,G);
if(($at(bQ,1)<($at(ec,1)+ 1))){continue;
}let ct=_3k(((1.25 -(_3r(($at(bQ,0)- $at(ec,0)),($at(bQ,2)- $at(ec,2)))/ $at(bQ,3)))/ 0.65));
if((ct>dr)){($1=[G,ct],(ag=$1[0]),(dr=$1[1]));
}}
}
return [ag,dr];
}
}
function _3k(au){{return Math.max(0,Math.min(1,au));
}
}
function _3l(L,ar,aq,ed,ee){let $1;{let R=L.Inside(ar);
let Q=L.Inside(aq);
($1=[0,1],(ed.v=$1[0]),(ee.v=$1[1]));
{let G=0;
for(;(G<3);(G=(G + 1|0))){let ef=((G===1)?(-0.3):(-$at(L.size,G)));
let eg=$at(L.size,G);
let bb=($at(Q,G)- $at(R,G));
if((Math.abs(bb)<1E-06)){if((($at(R,G)<ef)||($at(R,G)>eg))){return false;
}continue;
}
let aA=((ef - $at(R,G))/ bb);
let g=((eg - $at(R,G))/ bb);
(ed.v=Math.max(ed.v,Math.min(aA,g)));
(ee.v=Math.min(ee.v,Math.max(aA,g)));
}
}
return(ed.v<ee.v);
}
}
function _3m(eh){{return(16000*Math.pow(0.02812499925494194,eh));
}
}
function _3n(L,R){{let ag=9;
for(let bb of L.doors){{(ag=Math.min(ag,_3q(bb,R)));
}}
return ag;
}
}
function _3o(eb,ec,B){let $1,$2,$3;{let ei=0;
for(let L of eb.rooms){{let ed,ee;if(!($3=_3l(L,ec,B,($1={v:null}),($2={v:null})),(ed=$1.v),(ee=$2.v),$3)){continue;
}for(let g of [ed,ee]){{if(((g<=0)||(g>=1))){continue;
}let ej=_3n(L,[($at(ec,0)+(($at(B,0)- $at(ec,0))*g)),($at(ec,1)+(($at(B,1)- $at(ec,1))*g)),($at(ec,2)+(($at(B,2)- $at(ec,2))*g))]);
if(L.Holds(ec)){(ej=Math.min(ej,_3n(L,ec)));
}(ei=(ei +(0.35 +(0.65*_3k(((ej - 0.8)/ 2.6))))));
}
}
if(((ei*0.75)>=1)){return 1;
}}
}
return(ei*0.75);
}
}
function _3p(aN,bm,bb,cb){{if((bb>=bm)){return 0;
}let cC=_3k(((bb -(bm*0.6))/(bm*0.4)));
return(((bb<=aN)?1:Math.pow((aN / bb),cb))*(1 -((cC*cC)*(3 -(2*cC)))));
}
}
function _3q(ar,aq){{return Math.sqrt((((($at(ar,0)- $at(aq,0))*($at(ar,0)- $at(aq,0)))+(($at(ar,1)- $at(aq,1))*($at(ar,1)- $at(aq,1))))+(($at(ar,2)- $at(aq,2))*($at(ar,2)- $at(aq,2)))));
}
}
function _3r(S,T){{return Math.sqrt(((S*S)+(T*T)));
}
}
function _3s(eh){{return Math.pow(10,(((-12)*eh)/ 20));
}
}
function _3t(em,eb,ec,i){let $7,$8,$9;{let ek,dr;const el=(G,eo,ep,ct)=>{let $1,$2,$3,$4,$5,$6;{let aA=$at(em.sounds,G);
let dR=(aA.place==="round");
let en=(dR||(aA.place==="canopy"));
let B=(dR?ec:_3x(em,aA,eo,(ep??new _m()),ec,ek,eb));
if((B==null)){return;
}let bJ=((((aA.level*ct)*((($1=ep)==null?null:$1.loud)??1))*(en?(dR?1:dr):_3p(aA.near,aA.far,_3q(B,ec),aA.steep)))*(aA.wind?_41(i.clock):1));
if((bJ<0.004)){return;
}let eh=(en?(eq?0.75:0):_3o(eb,ec,B));
let er=(((!eq&&(ek>=0))&&!en)&&(_3r(($at(B,0)- $at($at(eb.canopies,ek),0)),($at(B,2)- $at($at(eb.canopies,ek),2)))<$at($at(eb.canopies,ek),3)));
(bJ=(bJ*(_3s(eh)*(er?(1 +(0.25*dr)):1))));
if((bJ<0.004)){return;
}let es=(en?0:(eq?0.12:(0.06 +((er?0.3:0.1)*dr))));
ax.push(($2=new _n(),($2.sound=G),($2.spot=eo),($2.k=((($3=ep)==null?null:$3.k)??0n)),($2.stroke=(ep !=null)),($2.clip=aA.clip),($2.at=B),($2.loud=bJ),($2.dull=eh),($2.wet=es),($2.start=((($4=ep)==null?null:$4.start)??0)),($2.pitch=((($5=ep)==null?null:$5.pitch)??1)),($2.take=((($6=ep)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_3j(eb,ec),(ek=$7[0]),(dr=$7[1]));
let eq=$list(eb.rooms).some((v)=>((L)=>{{return L.Holds(ec);
}
})(v));
let ax=[];
{let G=0;
for(;(G<em.sounds.length);(G=(G + 1|0))){let aA=$at(em.sounds,G);
if((aA.walks !=null)){continue;
}let et=em.clips.get(aA.clip);
if(!Number.isNaN(aA.when)){let ak;let eu=(($8=i.evening,($8 !=null&&((ak=$8),true)))?(ak - aA.when):(-Infinity));
if(((eu>(-0.25))&&(eu<$at($at(et.takes,0),1)))){el(G,0,($9=new _m(),($9.k=BigInt(i.jumps)),($9.start=(i.clock - eu)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let eo=0;
for(;(eo<aA.Spots);(eo=(eo + 1|0))){if(et.Loops){el(G,eo,null,(_3y(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1)));
continue;
}
let ev=($most($list(et.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let az of _3z(em,G,eo,(i.clock - ev),(i.clock + 0.25),i)){{if(((az.start +($at($at(et.takes,az.take),1)/ az.pitch))>i.clock)){el(G,eo,az,1);
}}}
}
}
}
}
return $list($list($then($order(ax,((au)=>{{return au.loud;
}
}),-1),((au)=>{{return au.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _3u(ew,ar,aq,ex){{{let aG=(((((((Math.imul((ew>>>0),374761393)>>>0)^(Math.imul((ar>>>0),668265263)>>>0))>>>0)^(Math.imul((aq>>>0),1274126177)>>>0))>>>0)^(Math.imul((ex>>>0),1103515245)>>>0))>>>0);
(aG=(Math.imul(((aG ^(aG>>>15))>>>0),2246822519)>>>0));
(aG=(Math.imul(((aG ^(aG>>>13))>>>0),3266489917)>>>0));
return(((aG ^(aG>>>16))>>>0)/ 4294967296);
}
}
}
function _3v(A,R){let $1;{let ag=$at(A,0);
let ay=Infinity;
{let G=1;
for(;(G<A.length);(G=(G + 1|0))){let ar=$at(A,(G - 1|0));
let aq=$at(A,G);
let S=($at(aq,0)- $at(ar,0));
let as_=($at(aq,1)- $at(ar,1));
let T=($at(aq,2)- $at(ar,2));
let ey=((S*S)+(T*T));
let g=_3k((((($at(R,0)- $at(ar,0))*S)+(($at(R,2)- $at(ar,2))*T))/((ey===0)?1:ey)));
let Q=[($at(ar,0)+(S*g)),($at(ar,1)+(as_*g)),($at(ar,2)+(T*g))];
let ez=_3q(Q,R);
if((ez<ay)){($1=[Q,ez],(ag=$1[0]),(ay=$1[1]));
}}
}
return ag;
}
}
function _3w(A,R){{return _3q(_3v(A,R),R);
}
}
function _3x(em,aA,eo,do_,ec,ek,eb){{if((aA.at !=null)){return $at(aA.at,eo);
}if((aA.line !=null)){return _3v(aA.line,ec);
}if((aA.paths !=null)){let ar=$at($at(aA.paths,eo),0);
let aq=$at($at(aA.paths,eo),1);
return [($at(ar,0)+(($at(aq,0)- $at(ar,0))*do_.along)),($at(ar,1)+(($at(aq,1)- $at(ar,1))*do_.along)),($at(ar,2)+(($at(aq,2)- $at(ar,2))*do_.along))];
}
if((ek<0)){return null;
}let bQ=$at(eb.canopies,ek);
if((aA.place !=="rim")){return [($at(bQ,0)+(($at(ec,0)- $at(bQ,0))*0.6)),$at(bQ,1),($at(bQ,2)+(($at(ec,2)- $at(bQ,2))*0.6))];
}let bn=(Math.atan2(($at(ec,2)- $at(bQ,2)),($at(ec,0)- $at(bQ,0)))+(2.4*(_40(em.seed,BigInt(ek),do_.k,9)- 0.5)));
return [($at(bQ,0)+(Math.cos(bn)*$at(bQ,3))),($at(ec,1)- 1.4),($at(bQ,2)+(Math.sin(bn)*$at(bQ,3)))];
}
}
function _3y(eA,eB){{if((eA==null)){return 1;
}let aG=(((eB % 24)+ 24)% 24);
{let G=0;
for(;(G<eA.length);(G=(G + 1|0))){let ar=$at(eA,G);
let aq=$at(eA,$rem((G + 1|0),eA.length));
let ev=((($at(aq,0)- $at(ar,0))+ 24)% 24);
let ak=(((aG - $at(ar,0))+ 24)% 24);
if((ev===0)){(ev=24);
}if((ak<=ev)){return($at(ar,1)+((($at(aq,1)- $at(ar,1))*ak)/ ev));
}}
}
return 0;
}
}
function _3z(em,G,eo,aa,aj,i){let $1,$2;{let aA=$at(em.sounds,G);
let eC=[];
let aS=BigInt((Math.imul(G,97)+ eo|0));
let eD=(($1=aA.paths)==null?null:$at($1,eo));
let bc=((eD !=null)?(_3q($at(eD,0),$at(eD,1))/ aA.pace):((aA.bout !=null)?$at(aA.bout,0):0));
let dR=((bc>0)?(bc +((aA.rests>=0)?aA.rests:$at(aA.bout,1))):0);
let ct=((_3y(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1))*(aA.stirred?i.stirred:1));
let ba=(em.clips.get(aA.clip).takes.length>>1);
let eE=((aA.pitch !=null)?$at(aA.pitch,0):0.95);
let aF=((aA.pitch !=null)?$at(aA.pitch,1):1.06);
{let az=$l($dl(Math.floor((aa / aA.every)))- 1n);
for(;((Number(az)*aA.every)<=aj);(az=$l(az + 1n))){let eF=((Number(az)+(aA.loose*_40(em.seed,aS,az,1)))*aA.every);
if(((eF<aa)||(eF>aj))){continue;
}let dQ=0;
let eG=_40(em.seed,aS,az,2);
if((dR>0)){let eH=(eF +(dR*_40(em.seed,aS,0n,3)));
let eI=$dl(Math.floor((eH / dR)));
(dQ=((eH -(Number(eI)*dR))/ bc));
if((dQ>1)){continue;
}if((_40(em.seed,aS,eI,4)<0.5)){(dQ=(1 - dQ));
}(eG=_40(em.seed,aS,eI,5));
}
if((eG>=ct)){continue;
}eC.push(($2=new _m(),($2.spot=eo),($2.k=az),($2.start=eF),($2.along=dQ),($2.take=((ba>0)?(Math.imul(Number(BigInt.asIntN(32,(az&1n))),ba)+ $i(Math.floor((_40(em.seed,aS,az,6)*ba)))|0):0)),($2.pitch=(eE +((aF - eE)*_40(em.seed,aS,az,7)))),($2.loud=(0.72 +(0.28*_40(em.seed,aS,az,8)))),$2));
}
}
return eC;
}
}
function _40(ew,ar,aq,ex){{return _3u(ew,Number(BigInt.asIntN(32,ar)),Number(BigInt.asIntN(32,aq)),ex);
}
}
function _41(eJ){{return((0.62 +(0.24*Math.sin(((eJ*0.19)+(1.7*Math.sin((eJ*0.037)))))))+(0.14*Math.sin(((eJ*0.43)+ 2))));
}
}
function _42(O){{return Math.abs(O);
}
}
function _43(as_,S){{return $f(Math.atan2(as_,S));
}
}
function _44(O){{return $f(Math.ceil(O));
}
}
function _45(eK,eL,eM){{if((eK<eL)){(eK=eL);
}else{if((eK>eM)){(eK=eM);
}}return eK;
}
}
function _46(eK,eL,eM){{if((eK<eL)){(eK=eL);
}else{if((eK>eM)){(eK=eM);
}}return eK;
}
}
function _47(eK){{if((eK<0)){return 0;
}if((eK>1)){return 1;
}return eK;
}
}
function _48(O){{return $f(Math.cos(O));
}
}
function _49(eP,eO){{let eN=_4k($f(eO - eP),360);
if((eN>180)){(eN=$f(eN - 360));
}return eN;
}
}
function _4a(eQ){{return $f(Math.exp(eQ));
}
}
function _4b(O){{return $f(Math.floor(O));
}
}
function _4c(eK){{return((eK<=0.040449999272823334)?$f(eK / 12.920000076293945):_4j($f($f(eK + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _4d(ar,aq,eK){{return((ar !==aq)?_47($f($f(eK - ar)/ $f(aq - ar))):0);
}
}
function _4e(ar,aq,g){{return $f(ar + $f($f(aq - ar)*_47(g)));
}
}
function _4f(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _4g(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _4h(ar,aq){{return((ar<aq)?ar:aq);
}
}
function _4i(eP,eO,eR){{return((_42($f(eO - eP))<=eR)?eO:$f(eP + $f(_4l($f(eO - eP))*eR)));
}
}
function _4j(O,R){{return $f(Math.pow(O,R));
}
}
function _4k(g,bX){{return _45($f(g - $f(_4b($f(g / bX))*bX)),0,bX);
}
}
function _4l(O){{return((O>=0)?1:(-1));
}
}
function _4m(O){{return $f(Math.sin(O));
}
}
function _4n(O){{return $f(Math.sqrt(O));
}
}
function _4o(S,as_,T){{let eS=$f($f(S*0.01745329238474369)*0.5);
let eT=$f($f(as_*0.01745329238474369)*0.5);
let eU=$f($f(T*0.01745329238474369)*0.5);
let eV=_4m(eS);
let eW=_48(eS);
let eX=_4m(eT);
let eY=_48(eT);
let eZ=_4m(eU);
let fa=_48(eU);
return new _p().$new($f($f($f(eY*eV)*fa)+ $f($f(eX*eW)*eZ)),$f($f($f(eX*eW)*fa)- $f($f(eY*eV)*eZ)),$f($f($f(eY*eW)*eZ)- $f($f(eX*eV)*fa)),$f($f($f(eY*eW)*fa)+ $f($f(eX*eV)*eZ)));
}
}
function _4p(fb,fl){{let S=$f(fb.x*2);
let as_=$f(fb.y*2);
let T=$f(fb.z*2);
let fc=$f(fb.x*S);
let fd=$f(fb.y*as_);
let fe=$f(fb.z*T);
let ff=$f(fb.x*as_);
let fg=$f(fb.x*T);
let fh=$f(fb.y*T);
let fi=$f(fb.w*S);
let fj=$f(fb.w*as_);
let fk=$f(fb.w*T);
return new _r().$new_Single_Single_Single($f($f($f($f(1 - $f(fd + fe))*fl.x)+ $f($f(ff - fk)*fl.y))+ $f($f(fg + fj)*fl.z)),$f($f($f($f(ff + fk)*fl.x)+ $f($f(1 - $f(fc + fe))*fl.y))+ $f($f(fh - fi)*fl.z)),$f($f($f($f(fg - fj)*fl.x)+ $f($f(fh + fi)*fl.y))+ $f($f(1 - $f(fc + fd))*fl.z)));
}
}
function _4q(fm,fn){{return $f($f(fm.x*fn.x)+ $f(fm.y*fn.y));
}
}
function _4r(ar,aq,g){{(g=_47(g));
return new _q().$new($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)));
}
}
function _4s(ar,bb){{return new _q().$new($f(ar.x*bb),$f(ar.y*bb));
}
}
function _4t(ar,aq){{return new _q().$new($f(ar.x + aq.x),$f(ar.y + aq.y));
}
}
function _4u(ar){{return new _q().$new((-ar.x),(-ar.y));
}
}
function _4v(ar,aq){{return new _q().$new($f(ar.x - aq.x),$f(ar.y - aq.y));
}
}
function _4w(ar,bb){{return new _q().$new($f(ar.x / bb),$f(ar.y / bb));
}
}
function _4x(){{return new _q().$new(0,0);
}
}
function _4y(fm,fn){{return $f($f($f(fm.x*fn.x)+ $f(fm.y*fn.y))+ $f(fm.z*fn.z));
}
}
function _4z(ar,aq,g){{(g=_47(g));
return new _r().$new_Single_Single_Single($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)),$f(ar.z + $f($f(aq.z - ar.z)*g)));
}
}
function _50(fo){{return $f(Math.sqrt($f($f($f(fo.x*fo.x)+ $f(fo.y*fo.y))+ $f(fo.z*fo.z))));
}
}
function _51(eP,eO,fp){{let S=$f(eO.x - eP.x);
let as_=$f(eO.y - eP.y);
let T=$f(eO.z - eP.z);
let bm=$f($f($f(S*S)+ $f(as_*as_))+ $f(T*T));
if(((bm===0)||((fp>=0)&&(bm<=$f(fp*fp))))){return eO;
}let fq=$f(Math.sqrt(bm));
return new _r().$new_Single_Single_Single($f(eP.x + $f($f(S / fq)*fp)),$f(eP.y + $f($f(as_ / fq)*fp)),$f(eP.z + $f($f(T / fq)*fp)));
}
}
function _52(eK){{let at=_50(eK);
return((at>9.999999747378752E-06)?_58(eK,at):_5a());
}
}
function _53(){{return new _r().$new_Single_Single_Single(0,(-1),0);
}
}
function _54(){{return new _r().$new_Single_Single_Single(0,0,1);
}
}
function _55(ar,bb){{return new _r().$new_Single_Single_Single($f(ar.x*bb),$f(ar.y*bb),$f(ar.z*bb));
}
}
function _56(ar,aq){{return new _r().$new_Single_Single_Single($f(ar.x + aq.x),$f(ar.y + aq.y),$f(ar.z + aq.z));
}
}
function _57(ar,aq){{return new _r().$new_Single_Single_Single($f(ar.x - aq.x),$f(ar.y - aq.y),$f(ar.z - aq.z));
}
}
function _58(ar,bb){{return new _r().$new_Single_Single_Single($f(ar.x / bb),$f(ar.y / bb),$f(ar.z / bb));
}
}
function _59(){{return new _r().$new_Single_Single_Single(0,1,0);
}
}
function _5a(){{return new _r().$new_Single_Single_Single(0,0,0);
}
}
function _5b(dQ,fs){{let ef=0;
let eg=(dQ.length - 1|0);
{while((((eg - ef|0)>1))){let fr=((ef + eg|0)/ 2|0);
if(($at(dQ,fr)<=fs)){(ef=fr);
}else{(eg=fr);
}}
}
let bu=$f($at(dQ,eg)- $at(dQ,ef));
return [ef,((bu>9.999999747378752E-06)?$f($f(fs - $at(dQ,ef))/ bu):0)];
}
}
function _5c(ar,aq){{return $f($f(_4f(ar,aq)+ 0.05000000074505806)/ $f(_4h(ar,aq)+ 0.05000000074505806));
}
}
function _5d(A,d){let $1,$2;{let ft=new _t();
let ax=A.words;
let fu=A.wide;
let fv=A.space;
let cn=(-fv);
for(let fw of fu){{(cn=$f(cn + $f(fw + fv)));
}}
let S=0;
let fx=(-1);
let bK=0;
let fy=0;
let fz=0;
let fA=0;
{let G=0;
for(;(G<ax.length);(G=(G + 1|0))){let fB=((G>0)&&_5g($at(ax,(G - 1|0))));
if(fB){(fy=(fy + 1|0));
}if((((fx<0)||($f($f(S + fv)+ $at(fu,G))>d))||((fB&&(S>$f(d*0.44999998807907104)))&&(cn>$f(d*0.30000001192092896))))){if(((fx>=0)&&fB)){(fz=(fz + 1|0));
}(fx=(fx + 1|0));
ft.rows.push(0);
(S=(-fv));
(fA=0);
}
(S=$f(S + fv));
let fC=((_1c($at(ax,G))>0)?bK:_4g(0,(bK - 1|0)));
ft.parts.push(($1=new _w(),($1.row=fx),($1.word=fC),($1.from=S),($1.to=$f(S + $at(fu,G))),$1));
if((A.advance==null)){(S=$f(S + $at(fu,G)));
}else{for(let bQ of $chars($at(ax,G))){{ft.letters.push(($2=new _u(),($2.c=bQ),($2.x=S),($2.row=fx),($2.word=fC),($2.part=G),$2));
(S=$f(S + A.advance(bQ)));
}
}
}$put(ft.rows,fx,S);
(cn=$f(cn - $f($at(fu,G)+ fv)));
(fA=(fA + 1|0));
if((_1c($at(ax,G))>0)){(bK=(bK + 1|0));
}}
}
(ft.lines=ft.rows.length);
for(let L of ft.rows){{(ft.wide=_4f(ft.wide,L));
}}
if((ft.lines>1)){(ft.uneven=$f($f(_4f(0,$f(0.550000011920929 - $f($back(ft.rows,1,$at)/ ft.wide)))+((fA<2)?0.30000001192092896:0))+(((fy>0)&&(fz===0))?0.25:0)));
}return ft;
}
}
function _5e(fs,bg,U){{let az=$at(_5r,_46(U,0,(_5r.length - 1|0)));
return _45($f($f(0.05999999865889549*az)/ $f($f(2*_4f(fs,0.10000000149011612))*bg)),_4h($f(0.026000000536441803*az),0.05000000074505806),0.05000000074505806);
}
}
function _5f(fD,fE){{return _4f(0.004000000189989805,$f($f($f(fD + 0.05000000074505806)/ $at(_5s,_46(fE,0,(_5s.length - 1|0))))- 0.05000000074505806));
}
}
function _5g(bK){let $1;{return($1=$back(bK,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _5h(bx,h){{return $f($f(h + $f($f(bx.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _5i(bQ){{return $f($f($f(0.2125999927520752*bQ.linear.r)+ $f(0.7152000069618225*bQ.linear.g))+ $f(0.0722000002861023*bQ.linear.b));
}
}
function _5j(bA,fF){let $1;{let fw=($1=new _v(),($1.words=bA.split($char(32)).filter((v)=>v)),($1.space=$f(fF(32)*1.100000023841858)),($1.advance=fF),$1);
(fw.wide=$made(fw.words.length,()=>0));
{let G=0;
for(;(G<fw.words.length);(G=(G + 1|0))){for(let bQ of $chars($at(fw.words,G))){{$put(fw.wide,G,$f($at(fw.wide,G)+ fF(bQ)));
}}
}}
return fw;
}
}
function _5k(A,E){{const el=(d)=>{{let aq=_5d(A,d);
if(((aq.wide<=$f(_4f(E,fG)+ 9.999999747378752E-05))&&!ax.some((v)=>((av)=>{{return((av.lines===aq.lines)&&(_42($f(av.wide - aq.wide))<0.0010000000474974513));
}
})(v)))){ax.push(aq);
}return;
}
};
let ax=[];
let fG=0;
let ey=_5d(A,1000000).wide;
for(let fw of A.wide){{(fG=_4f(fG,fw));
}}
for(let fH of _5t){{let cL=_4f(fG,_4h(fH,E));
el($f(cL + 0.0010000000474974513));
el($f(_4f(fG,_4h(cL,$f($f(ey / _44($f(ey / cL)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return ax;
}
}
function _5l(bx,E,fF){{return _5k(_5j(bx,fF),E);
}
}
function _5m(ar,aI){{let aA=0;
for(let aq of aI){{if(((_42($f(ar.x - aq.x))<$f($f(ar.w + aq.w)- 9.999999974752427E-07))&&(_42($f(ar.y - aq.y))<$f($f(ar.h + aq.h)- 9.999999974752427E-07)))){(aA=$f(aA + $f($f(ar.Over(aq)*aq.much)+ 9.999999974752427E-07)));
}}}
return aA;
}
}
function _5n(ar,D,aq,aZ){let $1,$2,$3;{return(($f(ar - D)>=$f($f(aq + aZ)- 9.999999747378752E-06))?($1=new _y(),($1.s=1),($1.gap=_4f(0,$f($f($f(ar - D)- aq)- aZ))),$1):(($f(ar + D)<=$f($f(aq - aZ)+ 9.999999747378752E-06))?($2=new _y(),($2.s=(-1)),($2.gap=_4f(0,$f($f($f(aq - aZ)- ar)- D))),$2):($3=new _y(),($3.gap=$f($f(ar - aq)/ aZ)),$3)));
}
}
let _5o=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _5p=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _5q=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _5r=[1,1.2000000476837158,1.4500000476837158,1.75];
let _5s=[10.5,13,17];
let _5t=[5,6.5,8,9.5,11,13,15,17.5,20];
let _5u=new _q().$new(0.10000000149011612,0.12999999523162842);
let _5v=new _q().$new(0.12999999523162842,0.17000000178813934);
let _5w=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1c,Beats:_17,Seconds:_19};
export const TownHearing$={Most:12,Salted:97,Luck:_3u,ShareAt:_3y,Fall:_3p,Cutoff:_3m,CapOver:_3j,OffLine:_3w,Strokes:_3z,Heard:_3t};
export const TownShape_Room$={make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _5r;},get Contrast(){return _5s;},Several_String_Single_FuncOfCharSingle:_5l,Several_Line_Single:_5k,Lasts:_5h,CapitalAt:_5e,LightOf:_5i,Against:_5c,Darkest:_5f};
export const WordsLaid_Line$={fresh:()=>new _v()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _5u;},get Skull(){return _5v;},fresh:()=>new _x()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _z().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _z()};
export const PersonTurns$={Soft:_2b};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_3h,fresh:()=>new _c()};
export const WalkedLine$={At:_5b};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_13,GivesTo:_12};
export const Color$={fresh:()=>new _o()};
export const Vector3$={fresh:()=>new _r()};
export const OneBody$={Numbers:_1f,Ladders:_1d};
export const LadderWalk$={fresh:()=>new _8()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_29,Strides:_2a,Moves:_27,Leaps:_26,Bobs:_25};
export const OwnWalk_Seen$={fresh:()=>new _b()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_21,Sinks:_24,RoofAt:_22,Settles:_23,Dry:_20};
export const OwnFall$={Pushed:_1r,Staggers:_1s,Lies:_1q};
export const KnockedDown$={fresh:()=>new _6()};
export const OwnRest$={StandsUp:_1y,Rises:_1w,Looks:_1u,Settles:_1x,Takes:_1z,Lowers:_1v};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_2k,Pace:_2j,EdgeAt:_2f,CanLie:_2e};
export const SailorSums$={Afloat:_2y};
export const OwnHang$={Step:_1t};
export const OwnDeck$={Walks:_1k,Slides:_1i,Keeps:_1h};
export const OwnDive$={DeepEnough:_1m,OffLand:_1p,Begins:_1l,Falls:_1n,Glides:_1o};
export const TownStride$={Slope:55,make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const Vector2$={fresh:()=>new _q()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _f()};
export const TownShape$={fresh:()=>new _g()};
export const TownSounds$={fresh:()=>new _i()};
export const TownSounds_Clip$={fresh:()=>new _j()};
export const TownSounds_Sound$={fresh:()=>new _k()};
