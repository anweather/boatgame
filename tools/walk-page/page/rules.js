// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
const $round=(v)=>{const r=Math.round(v);return Math.abs(v % 1)===0.5&&r % 2 !==0?r - 1:r;};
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
const $removeAt=(a,i)=>{if(!(i>=0&&i<a.length))$throw('ArgumentOutOfRangeException');a.splice(i,1);};
const $l=(v)=>BigInt.asIntN(64,v);
const $dl=(v)=>(v>=-9223372036854775808&&v<9223372036854775808?BigInt(Math.trunc(v)):-9223372036854775808n);
const $lf=(v)=>$f(Number(v>-9007199254740992n&&v<9007199254740992n?v:((v>>11n)|(v&2047n?1n:0n))<<11n));
const $ldiv=(a,b,rest)=>(b===0n?$throw('DivideByZeroException'):b===-1n&&a===-9223372036854775808n?$throw('OverflowException'):rest?a % b:a / b);
const $back=(a,n,reads)=>reads(a,a.length - n);
const $lends=(a,i,field)=>(field||(i>=0&&i<a.length)?{get v(){return a[i];},set v(q){a[i]=q;}}:$throw('IndexOutOfRangeException'));
const $blank=(c)=>(c>=9&&c<=13)||c===32||c===133||c===160||c===5760||(c>=8192&&c<=8202)||c===8232||c===8233||c===8239||c===8287||c===12288;
const $trim=(s,all,before=true,after=true)=>{
const out=(c)=>(all?.length?all.includes(c):$blank(c));
let from=0,to=s.length;
while(before&&from<to&&out(s.charCodeAt(from)))from++;
while(after&&to>from&&out(s.charCodeAt(to - 1)))to--;
return s.slice(from,to);
};
const $within=(a,from,n)=>(from<0||n<0||from + n>a.length?$throw('ArgumentException'):null);
const $sized=(a,n,none,shares)=>$made(n,none).map((v,i)=>(a&&i<a.length?(shares?$copy(a[i]):a[i]):v));
const $less=(a,b)=>(a<b?-1:a>b?1:a===b?0:a !==a?(b !==b?0:-1):1);
const $list=(a)=>(Array.isArray(a)?a:a.$sorted?a.$sorted():[...$each(a)]);
const $most=(a,by,way=1)=>{if(!a.length)$throw('InvalidOperationException');let most=by(a[0]);for(let i=1;i<a.length;i++){const v=by(a[i]);if($less(v,most)*way>0)most=v;}return most;};
const $order=(from,by,way)=>({*[Symbol.iterator](){yield*this.$sorted();},from,by:[[by,way]],$sorted(){return $list(this.from).map((v)=>[v,...this.by.map(([k])=>k(v))]).sort((a,b)=>{for(let i=0;i<this.by.length;i++){const l=$less(a[i + 1],b[i + 1]);if(l)return l*this.by[i][1];}return 0;}).map((v)=>v[0]);}});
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
if(was !==undefined)return(this.kept[was]={Key:k,Value}).Value;
const i=this.free.length?this.free.pop():this.kept.length;
this.where.set(k,i);
return(this.kept[i]={Key:k,Value}).Value;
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
*$pairs(){for(const e of this.kept)if(e)yield e;}
[Symbol.iterator](){return this.$pairs();}
values(){return new $Side(this,'Value');}
keys(){return new $Side(this,'Key');}
}
class $Side{
constructor(of,side){this.of=of;this.side=side;}
get size(){return this.of.size;}
*[Symbol.iterator](){for(const e of this.of.$pairs())yield e[this.side];}
}
class $Set extends $Table{
[Symbol.iterator](){return this.keys()[Symbol.iterator]();}
}
const $each=(a)=>(typeof a==='string'?$chars(a):a);
const $seq=(walk)=>({[Symbol.iterator]:walk});
const $part=(a,from,n=Infinity)=>$seq(function*(){let i=0;if(n>0)for(const v of $each(a)){if(i++>=from)yield v;if(i>=Math.max(from,0)+ n)return;}});
const $any=(a,is)=>{for(const v of $each(a))if(is(v))return true;return false;};
class _0{
constructor(){this.diveKeepsLook=1;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.floatsUpBy=0.699999988079071;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.02500000037252903;this.headBobsRound=1;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0.15000000596046448;this.jumpHangs=0.7799999713897705;this.jumpHigh=0.949999988079071;this.jumpLateBy=0.15000000596046448;this.keepsToGround=0.20000000298023224;this.ladderDownTimesAsFast=1.25;this.ladderPullsAtEachRung=0.3499999940395355;this.ladderUp=1.100000023841858;this.ladderUpLaden=0.6000000238418579;this.landingDips=0.4000000059604645;this.liesBackIn=0.20000000298023224;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.800000011920929;this.runTimesAsFast=2.0999999046325684;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0.30000001192092896;this.steersInAir=4;this.stepLong=0.550000011920929;this.stepLongerByPace=0.25;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.11999999731779099;this.stopsIn=0.20000000298023224;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0.30000001192092896;this.walkPace=2.5999999046325684;this.waterEasesIn=0.18000000715255737;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveKeepsLook=0;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.floatsUpBy=0.30000001192092896;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.landingDips=0;this.liesBackIn=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepLong=0;this.stepLongerByPace=0;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stepsOver=0.41999998688697815;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsDownAgainst=0.30000001192092896;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterEasesIn=0;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _16();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _16();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _16();this.floatAt=0;this.fly=new _16();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _16();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _16();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _16();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
}
class _3{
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
let i=($5=this.before.read(a,($4={v:null}),new _4()),(b=$4.v),$5);
let j=(((i&&(b.high>0.44999998807907104))&&(h<=0.3499999940395355))?0.10000000149011612:(i?($6=$f(b.landed - e),((0>$6)?0:$6)):0));
let k=((h>0.3499999940395355)?($7=(i?b.high:0),((h>$7)?h:$7)):h);
this.now.set(a,($8=new _4(),($8.side=g),($8.high=k),($8.landed=j),$8));
if(((h>0.3499999940395355)||(h<(-0.3499999940395355)))){return;
}let l=((i&&(e>9.999999747378752E-05))?_5l($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _5(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
}
class _4{
constructor(){this.high=0;this.landed=0;this.side=0;}
$copy(){const o=new _4();o.high=this.high;o.landed=this.landed;o.side=this.side;return o;}
$set(o){this.high=o.high;this.landed=o.landed;this.side=o.side;}
}
class _5{
constructor(){this.along=0;this.lands=false;this.side=0;this.sideways=0;}
$copy(){const o=new _5();o.along=this.along;o.lands=this.lands;o.side=this.side;o.sideways=this.sideways;return o;}
$set(o){this.along=o.along;this.lands=o.lands;this.side=o.side;this.sideways=o.sideways;}
}
class _6{
constructor(){this.give1=0;this.give2=0;this.give3=0;this.swing1=0;this.swing2=0;this.twist=0;}
$copy(){const o=new _6();o.give1=this.give1;o.give2=this.give2;o.give3=this.give3;o.swing1=this.swing1;o.swing2=this.swing2;o.twist=this.twist;return o;}
$set(o){this.give1=o.give1;this.give2=o.give2;this.give3=o.give3;this.swing1=o.swing1;this.swing2=o.swing2;this.twist=o.twist;}
}
class _7{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _8{
constructor(){this.before=new _16();this.faces=new _16();this.foot=new _16();this.head=new _16();this.over=false;this.past=new _16();this.sags=0;this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.over=this.over;o.past=$copy(this.past);o.sags=this.sags;o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.over=o.over;this.past=$copy(o.past);this.sags=o.sags;this.wide=o.wide;}
get Along(){{return _6p(this.head,this.foot).normalized;
}
}
$new_Vector3_Vector3_Vector3_Single_Vector3_Vector3(m,n,o,p,q,r){{(this.foot=m);
(this.head=n);
(this.faces=new _16().$new_Single_Single_Single(o.x,0,o.z).normalized);
(this.wide=p);
(this.before=q);
(this.past=r);
(this.sags=0);
(this.over=false);
}
return this;}
get EndsOnItsRungs(){{return _6r(this.past,this.head);
}
}
FeetAt(s){{return(this.over?_6o(this.On(s),_6n(_6l(),2.049999952316284)):_6p(this.On(s),_6n(this.faces,0.20000000298023224)));
}
}
get Length(){let $1;{return($1=_6p(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1,$2,$3,$4;{let t=_5l(s,0,($1=_6p(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))));
return _6o(_6o(this.foot,_6n(this.Along,t)),_6n(_6l(),(this.over?$f($f($f($f(4*this.sags)*t)*$f(($2=_6p(this.head,this.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z)))))- t))/($4=($3=_6p(this.head,this.foot),$f(Math.sqrt($f($f($f($3.x*$3.x)+ $f($3.y*$3.y))+ $f($3.z*$3.z))))),(($4>0.05000000074505806)?$4:0.05000000074505806))):0)));
}
}
}
class _9{
constructor(){this.at=new _16();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _9();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _a{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _b{
constructor(){this.asked=0;this.why="";}
}
class _c{
constructor(){this.ComesTo=8;this.Down=false;this.DownFor=0;this.Helped=0;}
Knock(){{return this.Knock_Single(8);
}
}
Knock_Single(u){{if(this.Down){(this.ComesTo=Math.max(this.ComesTo,$f(this.DownFor + u)));
return false;
}
(this.Down=true);
(this.DownFor=(this.Helped=0));
(this.ComesTo=u);
return true;
}
}
Next(v,w,x,y,z,A,B){let $1;{return($1=_3i(v,w,x,y,z,A,B),(this.Down?3:$1));
}
}
Pose(C){{return(this.Down?3:C);
}
}
Step_Single_Boolean_Boolean(e,D,E){{return this.Step_Single_Boolean_Boolean_Boolean(e,D,E,false);
}
}
Step_Single_Boolean_Boolean_Boolean(e,D,E,F){{if(!this.Down){return 0;
}if((E&&!F)){return this.Up(4);
}(this.DownFor=$f(this.DownFor + e));
(this.Helped=((D&&!E)?$f(this.Helped + e):0));
if((this.Helped>=1.999899983406067)){return this.Up(2);
}if((this.DownFor>=$f(this.ComesTo - 9.999999747378752E-05))){return this.Up(3);
}return 1;
}
}
Up(G){{(this.Down=false);
return G;
}
}
}
class _d{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _e{
constructor(){this.At=0;this.Climbing=false;this.On=new _8();this.cameOffTheFloor=false;this.pace=new _d();this.setOutFromHead=false;this.since=0.3499999940395355;}
Climbs(H,I,J,K,e){let $1,$2,$3,$4,$5,$6,$7;{if(!this.Climbing){return 0;
}if(((K||!(J<2))||(this.On.over&&(J>0)))){return this.Off(3);
}if(this.On.over){return this.GoesOver(H,e);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(Math.abs(H)>=0.10000000149011612)));
let L=(this.cameOffTheFloor?(-Math.abs(H)):((Math.abs(H)<0.10000000149011612)?0:((I>32)?(-H):H)));
(this.At=$f(this.At + $f($f(L*_1w(this.pace,L,(J>0),this.At))*e)));
if((((L>0)&&(this.At>=($1=this.On,($2=_6p($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))&&!($3=this.On,_6r($3.past,$3.head)))){return this.Off(1);
}if(((L<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($4=this.On,($5=_6p($4.head,$4.foot),$f(Math.sqrt($f($f($f($5.x*$5.x)+ $f($5.y*$5.y))+ $f($5.z*$5.z))))))*0.5)))))){return this.Off(2);
}(this.At=_5l(this.At,0,($6=this.On,($7=_6p($6.head,$6.foot),$f(Math.sqrt($f($f($f($7.x*$7.x)+ $f($7.y*$7.y))+ $f($7.z*$7.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
GoesOver(H,e){let $1,$2,$3,$4;{let L=((Math.abs(H)<0.10000000149011612)?0:(this.setOutFromHead?(-H):H));
(this.At=$f(this.At + $f($f($f(L*0.6200000047683716)*_1w(this.pace,1,false,this.At))*e)));
if(((L>0)&&(this.At>=($1=this.On,($2=_6p($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((L<0)&&(this.At<=0))){return this.Off(2);
}(this.At=_5l(this.At,0,($3=this.On,($4=_6p($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))));
return 0;
}
}
Off(G){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_5l(this.At,0,($1=this.On,($2=_6p($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return G;
}
}
Onto(G){let $1;{return($1=G,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(M,N,O){let $1;{(this.On=M);
(this.At=_5l(N,0,($1=_6p(M.head,M.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
(this.cameOffTheFloor=O);
(this.Climbing=true);
}
}
}
class _f{
constructor(){}
}
class _g{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _h{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _16();this.laden=false;this.pushed=new _16();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _h();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _i{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(P,Q,R,S,T,U,V,W,X,Y){let $1;{let Z=_39(P,Q,R,S,V,Y);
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
if((R>=P)){_1t("a night slept");
}(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(aa - W));
return aa;
}
}
}
class _j{
constructor(){this.front=3.4028234663852886E+38;this.many=0;}
At(f){{if(!(this.front<47)){return 0;
}let r=$f(this.front - f);
return $f(_5n($f(r / 7))*_5n($f($f(40 - r)/ 18)));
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
class _k{
constructor(){this.a=new _16();this.across=new _15();this.at=$made(6,()=>0);this.b=new _16();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _15();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5n($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _5l(g,(-0.41999998688697815),0.41999998688697815);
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
Place_BridgePose_Single_Single_Single(ag,f,g,af){let $1;{let ah=_5n($f(f / this.length));
let ai=$f(Math.sin($f(3.1415927410125732*ah)));
let aj=$f(Math.sin($f(6.2831854820251465*ah)));
let ak=$f(Math.sin($f(9.42477798461914*ah)));
let al=$f($f(ag.swing1*ai)+ $f(ag.swing2*aj));
let am=$f($f(ag.twist*ai)- $f(0.2199999988079071*al));
let an=$f(Math.cos(am));
let t=$f(Math.sin(am));
let l=$f($f($f(g*an)- $f(af*t))+ al);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_5n(ah))))- $f($f(6.800000190734863*ah)*$f(1 - ah)))+ $f(ag.give1*ai))+ $f(ag.give2*aj))+ $f(ag.give3*ak))+ $f($f(0.18000000715255737*al)*al))+ $f(g*t))+ $f(af*an));
return new _16().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _6(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(ao,ap,aq){let $1;{(this.a=ao);
(this.b=ap);
let ar=new _15().$new($f(ap.x - ao.x),$f(ap.z - ao.z));
(this.length=ar.magnitude);
(this.way=_6e(ar,this.length));
(this.across=new _15().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1l(1,2,3,(aq + 141|0))))),$i($round($1))));
}
return this;}
Step(v,as_,at){{{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.push,au,0);
}}
let u=$f($lf($ldiv(v,216000n,true))*0.01666666753590107);
let av=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(u*0.4099999964237213))))*$f(Math.sin($f($f(u*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*at)*av)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(u*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*at)*$f(Math.sin($f($f(u*1.1299999952316284)+ 2)))));
{let au=0;
for(;(au<as_.length);(au=(au + 1|0))){let aw=$at(as_,au);
let ah=_5n($f(aw.along / this.length));
let ai=$f(Math.sin($f(3.1415927410125732*ah)));
let aj=$f(Math.sin($f(6.2831854820251465*ah)));
let ak=$f(Math.sin($f(9.42477798461914*ah)));
let ax=$f(0.20000000298023224*(aw.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_7g,0)*$at(_7g,0))*ax)*ai)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_7g,1)*$at(_7g,1))*ax)*0.4000000059604645)*aj)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_7g,2)*$at(_7g,2))*ax)*0.20000000298023224)*ak)));
let ay=$f(Math.sin($f($f(3.1415927410125732*aw.along)/ 0.7200000286102295)));
let az=_5l($f(aw.side / 0.41999998688697815),(-1),1);
let aA=$f($f($f($f(1*az)*0.3499999940395355)+ $f(0.5*aw.sideways))+ $f(0.25*ay));
$put(this.push,3,$f($at(this.push,3)+ $f(aA*ai)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aA*0.699999988079071)*aj)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*az)+ $f(0.25*ay))*ai)));
}
}
if((as_.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_7g,5))*$at(_7g,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((as_.length - 2|0)))*0.699999988079071)));
}{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.going,au,$f($at(this.going,au)+ $f($f($f($at(this.push,au)- $f($f($at(_7g,au)*$at(_7g,au))*$at(this.at,au)))- $f($f($f(2*$at(_7h,au))*$at(_7g,au))*$at(this.going,au)))*0.01666666753590107)));
$put(this.at,au,_5l($f($at(this.at,au)+ $f($at(this.going,au)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5n($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aB,as_,at){{let v=_3l(aB);
if((((this.tick===(-9223372036854775808n))||($l(v - this.tick)>240n))||(v<$l(this.tick - 240n)))){(this.tick=$l(v - 240n));
}{for(;(this.tick<v);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,as_,at);
}}
}
}
}
class _l{
constructor(){this.aside=0;this.back=1.399999976158142;this.heat=0;this.id=0;this.leans=false;this.left=false;this.opened=0;this.overHand=false;this.pull=0;this.ran=0;this.right=false;this.sits=false;this.slides=0;this.wasBoth=false;this.wasOne=false;}
get Burnt(){{return _5n($f(this.heat / 200));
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
Footing(at){{let aC=(this.back<0.6200000047683716);
let aD=(this.sits?(aC?900:380):(this.leans?(aC?620:355):160));
return $f(aD - $f(50*at));
}
}
get Grip(){{return((((this.left?1:0)+(this.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5n($f(this.heat / 200))))):((((this.left?1:0)+(this.right?1:0)|0)===1)?100:0));
}
}
Slides(e,at){let $1,$2,$3,$4,$5;{let aE=$f(this.pull -($1=(this.back<0.6200000047683716),$2=(this.sits?($1?900:380):(this.leans?($1?620:355):160)),$f($2 - $f(50*at))));
(this.slides=((aE>0)?($3=$f(this.slides + $f($f(aE / 70)*e)),((1.5<$3)?1.5:$3)):($4=this.slides,$5=$f(5*e),((Math.abs($f(0 - $4))<=$5)?0:$f($4 + $f((($f(0 - $4)>=0)?1:(-1))*$5))))));
if((this.back<=0.41999998688697815)){if(((this.slides>0)&&!this.leans)){(this.sits=true);
}(this.slides=0);
}
}
}
}
class _m{
constructor(){this.alone=0;this.asideWas=0;this.asks=0;this.backWas=0;this.blown=0;this.burst=false;this.creaks=0;this.crouches=false;this.drop=0;this.dropped=0;this.falling=0;this.friends=0;this.go=0;this.gust=new _j();this.handsOn=false;this.hauling=0;this.held=false;this.holders=[];this.hung=0;this.inHands=0;this.lean=0;this.lies=false;this.lift=0;this.lifts=0;this.load=0;this.low=0;this.nextPull=0;this.now=0;this.outBy=(-0.8999999761581421);this.outer=(-1);this.paid=2.5999999046325684;this.pathWas=(-1);this.pulling=0;this.runs=0;this.shaken=0;this.since=0;this.slips=0;this.stage=0;this.still=0;this.tested=0;this.tries=0;this.tugs=0;this.water=0;this.word=0;this.wound=0;}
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
Climbs(e){let $1,$2,$3,$4,$5;{let aF=$f(0.5 + $f(0.5*$f(Math.sin($f(this.since*2.4000000953674316)))));
let aG=$f(0.6000000238418579*aF);
if((((this.Closed()===0)&&(this.since>0.4000000059604645))&&(this.drop>0.800000011920929))){(this.falling=0);
this.Turns(5);
(this.since=1.5);
return;
}
let af=((this.outer>=0)?($1=this.go,$2=(this.handsOn?0.8999999761581421:0),(($1>$2)?$1:$2)):1);
(this.drop=($3=$f(this.drop - $f($f($f(af*(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.3499999940395355)?0.4000000059604645:0.20000000298023224))*$f(1.2999999523162842 - aF))*e)),((0>$3)?0:$3)));
(this.paid=($4=this.paid,$5=$f(this.Path - $f($f($f(aG*60)*9.8100004196167)/ 6000)),(($4>$5)?$4:$5)));
if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.11999999731779099)){(this.paid=$f(this.Path - $f($f($f(aG*60)*9.8100004196167)/ 6000)));
}if((this.drop>0)){return;
}(this.falling=0);
this.Turns(8);
}
}
Closed(){let $1;{let aH=0;
for(let aI of this.holders){{(aH=($1=((aI.left?1:0)+(aI.right?1:0)|0),((aH>$1)?aH:$1)));
}}
return aH;
}
}
Does(e,at){let $1,$2,$3,$4,$5,$6;{if((this.blown>0)){(this.blown=$f(this.blown - e));
}if(this.Shakes(e)){return;
}let aJ=((this.outer>=0)?this.crouches:($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28))));
(this.low=($2=this.low,$3=((((this.stage>=3)&&(this.stage<=10))&&(aJ||(this.blown>0)))?1:0),$4=$f(e*2.5999999046325684),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((((((this.stage>=3)&&(this.stage<=10))&&(this.drop<=0))&&(at>0.75))&&(this.blown<=0))&&((this.outer>=0)?(this.low<0.5):((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>1.7000000476837158)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<9))||(this.load>240))))){(this.blown=3);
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
default:{this.Ends(e);
break;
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
Easing(){{for(let aI of this.holders){{if(((((aI.left?1:0)+(aI.right?1:0)|0)===1)&&(aI.opened>0.23999999463558197))){return true;
}}}
return false;
}
}
Ends(e){let $1,$2,$3,$4,$5;{switch(this.stage){
case 11:{if((this.since>9)){this.Turns(12);
}break;
}
case 13:{if((this.since>4.5)){this.Turns(14);
}break;
}
case 14:{(this.drop=($1=this.drop,$2=$f(0.5*e),((Math.abs($f(0 - $1))<=$2)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*$2)))));
(this.lean=($3=this.lean,((Math.abs($f(0 - $3))<=e)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*e)))));
if((this.drop<=0)){(this.outBy=($4=this.outBy,$5=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $4))<=$5)?(-0.8999999761581421):$f($4 + $f((($f((-0.8999999761581421)- $4)>=0)?1:(-1))*$5)))));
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
get First(){{for(let aI of this.holders){{if((((aI.left?1:0)+(aI.right?1:0)|0)>0)){return aI;
}}}
return((this.holders.length>0)?$at(this.holders,0):null);
}
}
Goes(e){let $1,$2,$3,$4,$5,$6,$7,$8;{(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
if(((this.outBy>1.2999999523162842)&&(this.gust.many===0))){this.gust.Begin();
}if((this.outer>=0)){if(((this.gust.many===0)&&(this.since<4))){return;
}let aK=((this.blown>0)?0:$f(this.go*((this.low>0.5)?0.2800000011920929:0.6200000047683716)));
if(((aK>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))){(aK=0);
}(this.outBy=_5l($f(this.outBy + $f(aK*e)),(-0.8999999761581421),4.25));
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
}let aL=$f($f(this.outBy -(-0.8999999761581421))% 1.4500000476837158);
let aM=((aL<0.11999999731779099)?0.05999999865889549:0.36000001430511475);
(this.outBy=($6=$f(4.25 - $f(0.4000000059604645*$f(($5=(2 - this.lifts|0),((0>$5)?0:$5))))),$7=$f(this.outBy + $f(aM*e)),(($6<$7)?$6:$7)));
if(((this.outBy>=$f(4.25 - $f(0.4000000059604645*$f(($8=(2 - this.lifts|0),((0>$8)?0:$8))))))&&(this.since>2))){this.Turns(4);
}}
}
GoesOut(aN){{if(((((this.outer>=0)||!((this.stage===2)||((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0))))||(this.holders.length===0))||((this.Holder(aN)!=null)&&(this.holders.length<2)))){return false;
}this.Leaves(aN);
(this.outer=aN);
(this.outBy=(-0.8999999761581421));
this.Turns(3);
return true;
}
}
Grip(){{let aO=0;
if(!this.lies){for(let aI of this.holders){{(aO=$f(aO +((((aI.left?1:0)+(aI.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5n($f(aI.heat / 200))))):((((aI.left?1:0)+(aI.right?1:0)|0)===1)?100:0))));
}}
}return aO;
}
}
Hangs(e){{this.Drops(e);
if((this.stage !==6)){return;
}(this.held=(this.since>1));
if(((this.outer>=0)?(((this.go>0)||this.handsOn)&&(this.since>1.399999976158142)):(this.since>3.4000000953674316))){this.Turns(7);
}}
}
Hears(s){let $1,$2,$3,$4;{(this.stage=$i($at(s,0)));
($1=[$at(s,1),$at(s,2),$at(s,3),$at(s,4),$at(s,5),$at(s,6)],(this.since=$1[0]),(this.outBy=$1[1]),(this.drop=$1[2]),(this.falling=$1[3]),(this.lean=$1[4]),(this.paid=$1[5]));
($2=[$at(s,7),$at(s,8),$at(s,9),$at(s,10),$at(s,11),$at(s,12)],(this.load=$2[0]),(this.inHands=$2[1]),(this.runs=$2[2]),(this.wound=$2[3]),(this.lift=$2[4]),(this.hung=$2[5]));
($3=[$at(s,13),$at(s,14),$at(s,15),$at(s,16)],(this.water=$3[0]),(this.low=$3[1]),(this.blown=$3[2]),(this.gust.front=$3[3]));
($4=[$i($at(s,17)),$i($at(s,18)),$i($at(s,19)),$i($at(s,20)),$i($at(s,21)),$i($at(s,22))],(this.lifts=$4[0]),(this.slips=$4[1]),(this.tugs=$4[2]),(this.word=$4[3]),(this.creaks=$4[4]),(this.outer=$4[5]));
(this.lies=($at(s,23)>0.5));
(this.held=($at(s,24)>0.5));
(this.gust.many=$i($at(s,25)));
(this.now=$at(s,26));
(this.shaken=$at(s,27));
}
}
HersAgain(){let $1;{let aP=(this.stage>=13);
let aQ=($1=this.stage,($1===9||$1===10));
(this.outBy=(-0.8999999761581421));
(this.drop=(this.falling=(this.lean=(this.lift=(this.low=(this.blown=(this.hauling=0)))))));
(this.paid=2.5999999046325684);
(this.pathWas=(-1));
(this.lies=false);
this.Turns((aP?15:(aQ?11:((this.holders.length>0)?2:1))));
}
}
Holder(aN){{for(let aI of this.holders){{if((aI.id===aN)){return aI;
}}}
return null;
}
}
Leans(e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{if(((this.lifts===1)&&(this.gust.many===1))){this.gust.Begin();
}let aR=((this.outer>=0)?((this.handsOn&&(this.go>=0))&&(this.low<0.5)):(this.since>1.600000023841858));
if(((this.outer<0)&&(($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28)))||(this.blown>0)))){if((($2=this.gust,((($2.front<47)&&($2.front>(-13)))&&($2.front<28)))&&(this.tries !==this.gust.many))){(this.tries=this.gust.many);
this.Pulls(1);
}
(this.lean=($3=this.lean,$4=$f(e*0.800000011920929),((Math.abs($f(0 - $3))<=$4)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*$4)))));
(this.lift=($5=$f(this.lift - $f(0.10000000149011612*e)),((0>$5)?0:$5)));
(this.since=($6=this.since,(($6<1)?$6:1)));
return;
}
if(((this.outer>=0)&&!aR)){(this.lean=($7=this.lean,$8=$f(e*0.800000011920929),((Math.abs($f(0 - $7))<=$8)?0:$f($7 + $f((($f(0 - $7)>=0)?1:(-1))*$8)))));
if((this.go<0)){this.Turns(3);
}return;
}
if(!aR){return;
}if((((((this.outer<0)&&(this.lift<=0))&&(this.load<1))&&!this.lies)&&this.StepsUp(e))){return;
}let aD=$f(6000*($9=$f(this.Path - this.paid),((0>$9)?0:$9)));
(this.lean=$f(this.lean + $f(_5l($f($f(190 - aD)*0.012000000104308128),(-0.3499999940395355),0.41999998688697815)*e)));
if((this.lean>=0.75)){(this.paid=($10=$f(this.Path - 0.10000000149011612),$11=$f(this.paid - 0.550000011920929),(($10>$11)?$10:$11)));
(this.lean=0);
this.Pulls(1);
this.Turns(4);
return;
}
if((aD<104.5)){return;
}(this.lift=$f(this.lift + $f(e / 5.5)));
(this.hung=($12=this.hung,$14=($13=$f($f($f(this.lifts)+ this.lift)*0.3100000023841858),((0.9200000166893005<$13)?0.9200000166893005:$13)),(($12>$14)?$12:$14)));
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
(this.lean=($15=this.lean,(($15<0.10000000149011612)?$15:0.10000000149011612)));
this.Turns(4);
}
}
Leaves(aN){{{let aS=(this.holders.length - 1|0);
for(;(aS>=0);(aS=(aS - 1|0))){if(($at(this.holders,aS).id===aN)){$removeAt(this.holders,aS);
}}}
if((this.outer !==aN)){return;
}(this.outer=(-1));
(this.go=0);
(this.crouches=(this.handsOn=false));
if(((((this.stage>=3)&&(this.stage<=14))&&(this.stage !==11))&&(this.stage !==12))){this.HersAgain();
}}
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
let at=this.gust.At(0);
this.Pulling(e);
this.Winds();
this.Does(e,at);
this.Rope(e,at);
for(let aI of this.holders){{aI.Slides(e,at);
}}
if(((this.stage>=9)&&!(this.stage>=13))){(this.water=$f(this.water + $f(2.0999999046325684*e)));
}}
}
get Path(){{let aI=this.First;
return((aI==null)?0:_1q(aI.back,aI.aside,$f(this.outBy + this.lean),this.drop,this.wound));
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
Pulls(aT){{if((this.pulling>0)){return;
}(this.pulling=aT);
(this.word=aT);
(this.nextPull=0);
}
}
get Reached(){let $1;{return $f(4.25 - $f(0.4000000059604645*$f(($1=(2 - this.lifts|0),((0>$1)?0:$1)))));
}
}
Returns(e){let $1,$2;{if((this.outer>=0)){(this.outBy=_5l($f(this.outBy + $f($f($f(this.go*0.6200000047683716)*e)*(((this.go>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))?0:1))),(-0.8999999761581421),4.25));
}else{if((this.gust.At(0)<0.5)){(this.outBy=($1=this.outBy,$2=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $1))<=$2)?(-0.8999999761581421):$f($1 + $f((($f((-0.8999999761581421)- $1)>=0)?1:(-1))*$2)))));
}}if((this.outBy<=((this.outer>=0)?0.15000000596046448:(-0.8799999952316284)))){this.Turns(11);
}}
}
Rope(e,at){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14;{let aU=this.Path;
(this.runs=0);
(this.load=(this.inHands=0));
for(let aI of this.holders){{(aI.pull=0);
}}
if((((this.holders.length===0)&&(this.stage>=3))&&(this.stage<=8))){(this.lies=true);
}if(((this.holders.length===0)||((!((this.stage>=3)&&(this.stage<=10))&&(this.stage !==2))&&(this.stage !==13)))){return;
}let aV=this.Closed();
if(((aV===0)&&!this.lies)){(this.still=$f(this.still + e));
(this.paid=($2=$f(($1=this.paid,(($1>aU)?$1:aU))+ $f(2.4000000953674316*e)),((15<$2)?15:$2)));
if((this.still>0.5)){(this.lies=true);
if(((this.stage===3)||(this.stage===4))){(this.dropped=(this.dropped + 1|0));
}(this.shaken=2.5999999046325684);
}
}
else{if((aV>0)){(this.still=0);
if(this.lies){(this.lies=false);
(this.paid=($5=($3=this.paid,$4=$f(aU + 0.800000011920929),(($3<$4)?$3:$4)),((aU>$5)?aU:$5)));
}
}
}if(this.lies){(this.paid=15);
(this.pathWas=aU);
return;
}
if((this.hauling>0)){let aW=($6=this.hauling,$7=$f(1.5*e),(($6<$7)?$6:$7));
(this.hauling=$f(this.hauling - aW));
(this.paid=($12=($8=$f(this.paid - aW),$11=($9=this.paid,$10=$f(aU - 0.029999999329447746),(($9<$10)?$9:$10)),(($8>$11)?$8:$11)),((0.699999988079071>$12)?0.699999988079071:$12)));
}
let aX=$f(aU - this.paid);
let aY=((this.pathWas<0)?0:$f($f(aU - this.pathWas)/ e));
(this.pathWas=aU);
if((aX>0)){(this.load=($13=$f($f(6000*aX)+ $f(420*_5l(aY,(-6),9))),((0>$13)?0:$13)));
}(this.inHands=$f($f(this.load*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_5n($f(this.drop / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(this.wound))))));
let aZ=this.Grip();
let ba=this.Easing();
if(((ba&&(aX<0.019999999552965164))&&($f(this.paid - aU)<2.5999999046325684))){(this.paid=$f(this.paid + $f(0.8500000238418579*e)));
}if((this.inHands>aZ)){(this.runs=$f($f(this.inHands - aZ)/ 150));
(this.paid=($14=$f(this.paid + $f(this.runs*e)),((15<$14)?15:$14)));
(this.inHands=aZ);
}
if((aZ<=0)){return;
}this.Shares(aZ,e);
(this.burst=(this.paid>=15));
}
}
Shakes(e){let $1,$2;{if(((this.outer>=0)||(((this.stage !==3)&&(this.stage !==4))&&(this.stage !==8)))){return false;
}if(this.lies){(this.shaken=2.5999999046325684);
(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
this.Asked(e);
(this.alone=$f(this.alone + e));
}
else{(this.alone=0);
}if((this.shaken<=0)){return false;
}(this.shaken=$f(this.shaken - e));
if(((this.dropped<=2)&&(this.alone<45))){return true;
}(this.slips=($2=this.slips,((1>$2)?1:$2)));
this.Turns(14);
return true;
}
}
Shares(aZ,e){let $1;{for(let aI of this.holders){{let aG=$f(((((aI.left?1:0)+(aI.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5n($f(aI.heat / 200))))):((((aI.left?1:0)+(aI.right?1:0)|0)===1)?100:0))/ aZ);
(aI.pull=$f(this.inHands*aG));
(aI.ran=this.runs);
(aI.heat=$f(aI.heat + $f($f($f($f(aI.pull*this.runs)*0.5)/ $f(($1=((aI.left?1:0)+(aI.right?1:0)|0),((1>$1)?1:$1))))*e)));
}
}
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
Step(e){let $1;{for(let aI of this.holders){{aI.Counts(e);
if(((((aI.overHand&&!this.lies)&&(this.outer>=0))&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.4000000059604645))&&(this.drop<=0))){(this.tugs=(this.tugs + 1|0));
}if(((aI.overHand&&!this.lies)&&(this.inHands<288))){(this.hauling=($1=$f(this.hauling + 0.41999998688697815),(($1<1)?$1:1)));
}}
}
let bb=_5m($i($round($f(e / 0.008333333767950535))),1,24);
{let aS=0;
for(;(aS<bb);(aS=(aS + 1|0))){this.Part($f(e / $f(bb)));
}}
}
}
StepsUp(e){let $1,$2,$3,$4;{if((this.outBy<$f(4.25 - $f(0.4000000059604645*$f(($1=(2 - this.lifts|0),((0>$1)?0:$1))))))){if(!this.Waits(e,0.25)){(this.outBy=($3=$f(4.25 - $f(0.4000000059604645*$f(($2=(2 - this.lifts|0),((0>$2)?0:$2))))),$4=$f(this.outBy + $f(0.30000001192092896*e)),(($3<$4)?$3:$4)));
}return true;
}
if((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<=0.44999998807907104)||(this.lean>0))){return false;
}(this.paid=$f(this.paid - $f(0.699999988079071*e)));
return true;
}
}
get StillOnTheBoards(){{return((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0));
}
}
Takes(aN){let $1;{let aI=this.Holder(aN);
if(((aI !=null)||(aN===this.outer))){return aI;
}if(((this.stage===0)||((this.stage>=13)&&(this.stage !==13)))){return null;
}(aI=($1=new _l(),($1.id=aN),$1));
this.holders.push(aI);
return aI;
}
}
Told(){{return [$f(this.stage),this.since,this.outBy,this.drop,this.falling,this.lean,this.paid,this.load,this.inHands,this.runs,this.wound,this.lift,this.hung,this.water,this.low,this.blown,this.gust.front,$f(this.lifts),$f(this.slips),$f(this.tugs),$f(this.word),$f(this.creaks),$f(this.outer),(this.lies?1:0),(this.held?1:0),$f(this.gust.many),this.now,this.shaken];
}
}
Turns(aa){{(this.stage=aa);
(this.since=0);
(this.asks=0);
}
}
Waits(e,bc){{if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>bc)){(this.asks=0);
return false;
}
(this.asks=$f(this.asks + e));
if(((this.asks>1.2999999523162842)&&(this.outer<0))){this.Pulls(2);
(this.asks=(-4.199999809265137));
}
return true;
}
}
Winds(){let $1;{let aI=this.First;
if((aI==null)){(this.wound=0);
return;
}
if(((this.backWas !==0)&&!this.lies)){(this.wound=_1s(this.wound,this.backWas,this.asideWas,aI.back,aI.aside,$f(this.outBy + this.lean)));
}if(this.lies){(this.wound=0);
}($1=[aI.back,aI.aside],(this.backWas=$1[0]),(this.asideWas=$1[1]));
}
}
}
class _n{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(w){{if(((!w||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(aN){{{let aS=(this.asked.length - 1|0);
for(;(aS>=0);(aS=(aS - 1|0))){if(($at(this.asked,aS)===aN)){$removeAt(this.asked,aS);
}}}
}
}
KnowsAll(){{for(let aN of this.sat){{if(!this.asked.includes(aN)){this.asked.push(aN);
}}}
}
}
Shows(M,bd,u){{(this.Now=M);
(this.About=bd);
(this.left=u);
}
}
Sits(be,af){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((be>=0)){this.Shows(3,be,4);
}else{if(((af===0)&&(this.Now===2))){(this.left=0);
}else{if((((af>0)&&(af !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(bf,bg,bh){{if(((((this.Now===1)&&(bf||!_4h(bh,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((bf||(bg<0))||(this.sinceAsked<60))){return;
}this.Shows(1,bg,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(bi,bf,bh,U){let $1,$2,$3,$4;{(U=((0>U)?0:U));
(this.sinceAsked=$f(this.sinceAsked + U));
let be=(-1);
let bg=(-1);
let af=0;
{let aS=(this.sat.length - 1|0);
for(;(aS>=0);(aS=(aS - 1|0))){if(!_4h(bh,$at(this.sat,aS))){if(_4i(bh,$at(this.sat,aS))){(be=$at(this.sat,aS));
}this.Forgets($at(this.sat,aS));
$removeAt(this.sat,aS);
}
}}
{let au=0;
for(;(au<bh.length);(au=(au + 1|0))){let bj=$at(bh,au);
if(!bj.asks){(af=(af +(bj.told?101:100)|0));
continue;
}
if(!this.sat.includes(bj.id)){this.sat.push(bj.id);
}if(((bg<0)&&!this.asked.includes(bj.id))){(bg=bj.id);
}}
}
if(bi){this.Sits(be,af);
}else{this.Stands(bf,bg,bh);
}(this.Told=((!bi&&(this.sat.length>0))&&(bg<0)));
(this.upWas=(bi?af:0));
(this.left=($1=$f(this.left - U),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(U / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(bk,U){let $1;{(this.holds=(bk?($1=$f(this.holds - U),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _o{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _o();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _p{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(P,bl,S,U){{let aO=((P>0)&&(bl>=P));
if((aO&&!this.Everybody)){(this.AtSea=(S>0));
}if(!aO){(this.AtSea=false);
}(this.SatFor=(aO?$f(this.SatFor +((0>U)?0:U)):0));
(this.Everybody=aO);
}
}
$new(){this.$new_Hurry_PassingTime(new _a(),new _i());
{}
return this;}
$new_Hurry_PassingTime(bm,bn){{(this.hurry=bm);
(this.passing=bn);
}
return this;}
StepAshore(P,bl,R,S,T,U,V,W,X){{return this.passing.Step(P,((this.AtSea||(this.hurry.Times>1))?0:bl),R,S,T,U,V,W,X,$f(4 + $f($f(8 - 4)*_5n($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _q{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sailWas=NaN;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(bo,bp,bq,br,U){let $1,$2,$3;{(U=((0>U)?0:U));
let bs=(this.answered>0);
(this.answered=($1=$f(this.answered - U),((0>$1)?0:$1)));
if(!bo){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
(this.sailWas=NaN);
return false;
}
let bt=((!this.sat||(($2=_5p(this.yaw,bq),Math.abs($2))>8))||(Math.abs($f(this.pitch - br))>8));
if(bt){(this.yaw=bq);
(this.pitch=br);
}
(this.sat=true);
if(this.Roused){return false;
}if(bs){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + U));
if((((!bt||bp)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((bt&&!bp)?0:$f(this.Still + U)));
if((this.Still<(bp?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _r{
constructor(){this.before=new _16();this.stand=new $Table();this.stepped=false;this.wished=new _16();}
Given(bu){let $1,$2,$3;{let bv;let aH=0;
if(($2=this.stand.read(bu,($1={v:null}),null),(bv=$1.v),$2)){{let aS=0;
for(;(aS<bv.at.length);(aS=(aS + 1|0))){(aH=($3=$at(bv.room,aS).given,((aH>$3)?aH:$3)));
}}
}return aH;
}
}
Stand(bu,N,o=null){let $1,$2;{let bv;if(((N==null)||(N.length===0))){this.stand.delete(bu);
return;
}
if(!($2=this.stand.read(bu,($1={v:null}),null),(bv=$1.v),$2)){this.stand.set(bu,(bv=new _t()));
}(bv.at=N);
(bv.faces=o);
if((bv.room.length<N.length)){(bv.room=$sized(bv.room,N.length,()=>new _s(),true));
}}
}
Step(N,ay,e=0.01666666753590107,bw=1.600000023841858,bx=null){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return ay;
}let by=new _15().$new(ay.x,ay.z).magnitude;
let bz=((this.stepped&&(by>9.999999747378752E-06))&&(new _15().$new($f(N.x - this.before.x),$f(N.z - this.before.z)).magnitude<$f(0.30000001192092896*new _15().$new(this.wished.x,this.wished.z).magnitude)));
let bA=null;
for(let bv of this.stand.values()){{{let aS=0;
for(;(aS<bv.at.length);(aS=(aS + 1|0))){let bB=$at(bv.room,aS);
if((bB.met&&bz)){(bB.stuck=$f(bB.stuck + e));
if(((bB.stuck>0.10000000149011612)&&!bB.turned)){($1=[true,(-bB.side|0),0],(bB.turned=$1[0]),(bB.side=$1[1]),(bB.stuck=$1[2]));
}else{if((bB.turned&&((bA??(bA=((bx==null)||bx(_6q(ay,by)))))===true))){(bB.given=($2=$f(bB.given + $f(e /((bB.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bB.met){($3=[($4=$f(bB.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bB.turned&&(bB.given>0))],(bB.given=$3[0]),(bB.stuck=$3[1]),(bB.turned=$3[2]));
}}(bB.met=false);
}
}
}}
($5=[N,ay,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let am=0;
for(;(am<2);(am=(am + 1|0))){for(let bv of this.stand.values()){{{let aS=0;
for(;(aS<bv.at.length);(aS=(aS + 1|0))){let bB=$at(bv.room,aS);
if((Math.abs($f($at(bv.at,aS).y - N.y))>1.399999976158142)){continue;
}if((bv.faces !=null)){let bC=$at(bv.faces,aS);
(ay=_4o(N,ay,bC.at,($6=$f($f(bC.at.y - N.y)- bw),$7=bB.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_5n($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bB));
}
(ay=_4o(N,ay,$at(bv.at,aS),$f(0.46000000834465027*_5n($f(2 - bB.given))),$f(2*e),bB));
}
}
}}
}}
return ay;
}
}
}
class _s{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _s();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _t{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _s());}
}
class _u{
constructor(){this.air=null;this.clock=0;this.close=0;this.comes=null;this.evening=null;this.from=null;this.grey=0;this.hour=0;this.jumps=0;this.light=null;this.lit=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _u();o.air=this.air;o.clock=this.clock;o.close=this.close;o.comes=this.comes;o.evening=this.evening;o.from=this.from;o.grey=this.grey;o.hour=this.hour;o.jumps=this.jumps;o.light=this.light;o.lit=this.lit;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.close=o.close;this.comes=o.comes;this.evening=o.evening;this.from=o.from;this.grey=o.grey;this.hour=o.hour;this.jumps=o.jumps;this.light=o.light;this.lit=o.lit;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _v{
constructor(){this.canopies=[];this.rooms=[];}
}
class _w{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _w();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(ab){{let bD=this.Inside(ab);
return((((Math.abs($at(bD,0))<=$at(this.size,0))&&(Math.abs($at(bD,2))<=$at(this.size,2)))&&($at(bD,1)>=(-0.3)))&&($at(bD,1)<=$at(this.size,1)));
}
}
Inside(ab){{let ac=($at(ab,0)- $at(this.at,0));
let ad=($at(ab,2)- $at(this.at,2));
return [((ac*this.cos)-(ad*this.sin)),($at(ab,1)- $at(this.at,1)),((ac*this.sin)+(ad*this.cos))];
}
}
$new(N,bE,bF,bG,bH){{(this.at=N);
(this.size=bE);
(this.sin=bF);
(this.cos=bG);
(this.doors=bH);
}
return this;}
}
class _x{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _y{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _z{
constructor(){this.after=0;this.air=null;this.at=null;this.bout=null;this.clip=null;this.close=null;this.every=0;this.far=0;this.grey=null;this.high=null;this.hours=null;this.level=0;this.line=null;this.lit=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _10{
constructor(){this.At=new _16();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(bI,ay,e){let $1,$2,$3,$4,$5,$6;{let bJ,bK;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*e)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(bI,_6o(ay,_6n(_6s(),$f(this.Rise*e))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(bJ=$3.v),(bK=$4.v),$5));
if(((this.Rise>0)&&bK)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_6p(this.At,bI),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + e):0));
(this.InAir=((this.Rise>0)||(!bJ&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(bL,e){{(this.hauled=(bL?$f(this.hauled + e):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(bI,ay,bM,bN,bO,bP,e){let $1;{(this.Rise=bM);
(this.InAir=bN);
(this.At=bI);
if((bN||bO)){if(bO){(this.Rise=bP);
}this.Flies(bI,ay,e);
}
else{this.Walks(bI,ay);
}(this.Lift=$f((((bN||bO)||this.InAir)?this.Lift:_5l($f($f(this.Lift + bI.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-e)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(bI,ay){let $1,$2,$3,$4,$5;{let bQ=bI;
let aH=(-1);
let bR=($1=_3p(ay),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let af of this.lifts){{let aa=this.moves(bI,ay,af,($2={v:null}),($3={v:null}));
let bS=($4=_3p(_6p(aa,bI)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
if((bS>$f(aH + 9.999999747378752E-05))){($5=[aa,bS],(bQ=$5[0]),(aH=$5[1]));
}if((bS>=$f(bR*this.numbers.slidesByStepsAt))){break;
}}
}
return bQ;
}
}
$new(bT,bU=null){{(this.moves=bT);
(this.numbers=(bU??new _1()));
}
return this;}
Walks(bI,ay){let $1,$2,$3;{let bJ;let bV=this.Strode(bI,ay);
let bW=($3=this.moves(bV,_6n(_6l(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(bJ=$1.v),$3);
(this.At=(bJ?bW:bV));
(this.InAir=!bJ);
(this.Rise=0);
}
}
}
class _11{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _11();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _12{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _12();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _13{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _13();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(bB,bX,ap,ao){{(this.r=bB);
(this.g=bX);
(this.b=ap);
(this.a=ao);
}
return this;}
get linear(){let $1,$2,$3;{return new _13().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _14{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _14();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ac,bY,ad,bv){{(this.x=ac);
(this.y=bY);
(this.z=ad);
(this.w=bv);
}
return this;}
}
class _15{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _15();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bZ=this.magnitude;
if((bZ>9.999999747378752E-06)){this.$set(_6e(this.$copy(),bZ));
}else{this.$set(_6f());
}}
}
$new(ac,bY){{(this.x=ac);
(this.y=bY);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let ca=new _15().$new(this.x,this.y);
ca.Normalize();
return ca;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _16{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _16();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ac,bY,ad){{(this.x=ac);
(this.y=bY);
(this.z=ad);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _6k(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _17{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _17();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _18{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _18();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(cb){let $1,$2;{let ao=($1=$f($f(Math.abs($f(this.x - cb.x))- this.w)- cb.w),((0>$1)?0:$1));
let ap=($2=$f($f(Math.abs($f(this.y - cb.y))- this.h)- cb.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(ao*ao)+ $f(ap*ap))));
}
}
In(cc){{return(($f(Math.abs(this.x)- this.w)<$f(cc*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(cb){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(cb.x + cb.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(cb.x - cb.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(cb.y + cb.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(cb.y - cb.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _19{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _1a{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _1a();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _1b{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _1c{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _1c();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _1d{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _16();this.hem=0;this.placed=false;this.pos=new _15();this.share=0;this.side=0;this.size=(-1);this.x=new _1e();this.xs=[];this.y=new _1e();this.ys=[];}
Best(aO,aK,bf){let $1,$2,$3,$4;{$sorts(aO,((ao,ap)=>{{return $less(ao[0],ap[0]);
}
}));
let cd=Infinity;
{let aS=0;
for(;((aS<aO.length)&&(aS<10));(aS=(aS + 1|0))){let N,ap,au,t;let ce=$f($at(aO,aS)[0] +((($1=bf)==null?null:$1($at(aO,aS)[1]))??0));
if((ce>=cd)){continue;
}(cd=ce);
($2=$at(aO,aS),(N=$2[1]),(ap=$2[2]),(au=$2[3]),(t=$2[4]));
($3=[ap,au,t],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_7d(N.x,N.w,aK.x,aK.w),_7d(N.y,N.h,aK.y,aK.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(M,h,cf,aK,cg,ch,bf){let $1;{let aO=[];
for(let ap of _79(M,$f($f($f($f(cf.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let au of _7r){{let bv,aI;if(((au<1)&&($f(ch*au)<0.025974001735448837))){continue;
}($1=this.Sized(ap,ch,au,h,cf.aspect),(bv=$1[0]),(aI=$1[1]));
this.Weigh(aO,ap,bv,aI,au,aK,cg,cf.aspect);
}
}
}}
this.Best(aO,aK,bf);
}
}
Hang(bv,aI,cf,ci,o,e){let $1,$2,$3,$4,$5,$6,$7;{let aK=cf.Box(ci.at,_7q,ci.size);
if((!this.placed||(this.aspect !==cf.aspect))){let aO=[];
this.Weigh(aO,null,bv,aI,1,aK,o,cf.aspect);
if((aO.length===0)){return null;
}this.Best(aO,aK,null);
(this.aspect=cf.aspect);
}
let cj=this.Keep(new _15().$new(($1=this.x,$2=aK.x,$3=aK.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + bv)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=aK.y,$6=aK.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + aI)+ $4.gap))):$f($5 + $f($4.gap*$6))))),bv,aI,aK,o,cf.aspect);
(this.pos=(this.placed?_69(this.pos,cj,$f(1 - $f(Math.exp($f((-5)*e))))):cj));
(this.placed=true);
let N=this.Keep(this.pos,bv,aI,aK,o,cf.aspect);
return($7=new _18(),($7.x=N.x),($7.y=N.y),($7.w=bv),($7.h=aI),($7.ahead=aK.ahead),($7.far=aK.far),($7.much=1),$7);
}
}
Keep(cj,bv,aI,aK,cg,cc){let $1,$2,$3,$4,$5;{let ck=($1=$f($f($f(cc*0.5)- 0.03999999910593033)- bv),((0>$1)?0:$1));
let cl=($2=$f(0.46000000834465027 - aI),((0>$2)?0:$2));
let cm=($3=new _18(),($3.x=_5l(cj.x,(-ck),ck)),($3.y=_5l(cj.y,(-cl),cl)),($3.w=bv),($3.h=aI),$3);
if((_7c(cm,cg)<=0)){return new _15().$new(cm.x,cm.y);
}this.Rooms(bv,aI,aK,cg,cc,cm);
let cd=Infinity;
let bQ=new _15().$new(cm.x,cm.y);
for(let cn of this.xs){{for(let co of this.ys){{let cp=_7c(($4=new _18(),($4.x=cn),($4.y=co),($4.w=bv),($4.h=aI),$4),cg);
let ce=$f($f($f(cp*4000)+((cp>0)?60:0))+ new _15().$new($f(cn - cm.x),$f(co - cm.y)).magnitude);
if((ce<cd)){($5=[ce,new _15().$new(cn,co)],(cd=$5[0]),(bQ=$5[1]));
}}
}
}}
return bQ;
}
}
PlaceLine(M,h,cf,ci,o,bE,e,bf){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let bv,aI,cq;(this.head=((this.placed&&(($1=_6p(ci.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_6h(this.head,ci.at,$f(1 - $f(Math.exp($f((-9)*e))))):ci.at));
let aK=cf.Box(this.head,_7q,ci.size);
let cg=o;
let cr=cf.Box(ci.at,_7p,$f(ci.size*1.1200000047683716));
(cr.much=3);
if((($f(Math.abs(cr.x)- cr.w)<$f(cf.aspect*0.5))&&($f(Math.abs(cr.y)- cr.h)<0.5))){cg.push(cr.$copy());
}let ch=($2=$at(_7m,_5m(bE,0,(_7m.length - 1|0))),_5l($f($f(0.05999999865889549*$2)/ $f($f(2*($3=aK.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*cf.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==cf.aspect))||(this.size !==bE))){this.Choose(M,h,cf,aK,cg,ch,bf);
}($5=[bE,cf.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,ch,this.share,h,cf.aspect),(bv=$6[0]),(aI=$6[1]),(cq=$6[2]));
(this.em=cq);
let cj=this.Keep(new _15().$new(($7=this.x,$8=aK.x,$9=aK.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + bv)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=aK.y,$12=aK.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + aI)+ $10.gap))):$f($11 + $f($10.gap*$12))))),bv,aI,aK,cg,cf.aspect);
if(!this.placed){(this.pos=cj);
}(this.placed=true);
let cs=((_6d(cj,this.pos).magnitude<0.029999999329447746)?cj:_69(this.pos,cj,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(cs,bv,aI,aK,cg,cf.aspect));
return($13=new _18(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=bv),($13.h=aI),($13.ahead=aK.ahead),($13.far=aK.far),($13.much=1),$13);
}
}
Rooms(bv,aI,aK,cg,cc,ct){let $1;{let bj;const cu=(ca)=>{{this.xs.push(_5l(ca,(-ck),ck));
return;
}
};
const cv=(ca)=>{{this.ys.push(_5l(ca,(-cl),cl));
return;
}
};
const cw=(ap)=>{{{let t=(-1);
for(;(t<2);(t=(t + 2|0))){cu($f(ap.x + $f($f(t)*$f($f(ap.w + bv)+ 0.012000000104308128))));
cv($f(ap.y + $f($f(t)*$f($f(ap.h + aI)+ 0.012000000104308128))));
}
}
return;
}
};
let ck=$f($f($f(cc*0.5)- 0.03999999910593033)- bv);
let cl=$f(0.46000000834465027 - aI);
(this.xs.length=0);
(this.ys.length=0);
if(((ck<0)||(cl<0))){return;
}cw(aK);
cu(aK.x);
cv($f(aK.y - $f(0.6000000238418579*aK.h)));
cv(aK.y);
cv($f(aK.y + $f(0.5*aK.h)));
for(let ap of cg){{cw(ap);
}}
if(($1=ct,($1 !=null&&((bj=$1),true)))){cu(bj.x);
cv(bj.y);
}
{let au=(-2);
for(;(au<3);(au=(au + 1|0))){cu($f($f($f(au)*0.5)*ck));
cv($f($f($f(au)*0.5)*cl));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(ap,ch,au,h,cc){let $1,$2,$3;{let cq=$f(($3=($1=$f(ch*au),$2=$f($f($f(cc - 0.07999999821186066)/ $f(ap.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(ap.wide*0.5)+ this.hem)*cq),$f($f($f($f($f(ap.lines)*1.2400000095367432)*0.5)+ this.hem)*cq),cq];
}
}
Weigh(aO,ap,bv,aI,au,aK,cg,cc){let $1,$2,$3;{this.Rooms(bv,aI,aK,cg,cc,null);
for(let cn of this.xs){{for(let co of this.ys){{let N=($1=new _18(),($1.x=cn),($1.y=co),($1.w=bv),($1.h=aI),($1.ahead=aK.ahead),($1.far=aK.far),$1);
let cp=_7c(N,cg);
let t=(($f(cn - bv)>=$f(aK.x + aK.w))?1:(($f(cn + bv)<=$f(aK.x - aK.w))?(-1):0));
let bJ=($f(co + aI)<=$f(aK.y - $f(aK.h*0.5)));
let cm=(aK.far<1.7000000476837158);
let ce=$f($f($f($f($f($f($f($f($f($f($f(cp*4000)+((cp>0)?60:0))+ $f(N.Apart(aK)*7))+ $f(($2=$f($f(2*bv)- $f(cc*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((ap==null)?0:$f($f($f(($3=(ap.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(ap.uneven*0.30000001192092896))))+ $f($f(1 - au)*3))+((t !==0)?$f(Math.abs($f(co - aK.y))*0.800000011920929):(bJ?0.1599999964237213:0.10000000149011612)))+(((cm&&(t===0))&&!bJ)?6:0))+(((cm&&(t !==0))&&($f(co - aI)>aK.y))?2:0))-(((t !==0)&&(((aK.x>0)?(-1):1)===t))?0.05000000074505806:0))+ $f(Math.abs(cn)*0.05000000074505806));
aO.push([ce,N,ap,au,t]);
}
}
}}
}
}
}
class _1e{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _1e();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cx,ap,cy){{return((this.s !==0)?$f(ap + $f($f(this.s)*$f($f(cy + cx)+ this.gap))):$f(ap + $f(this.gap*cy)));
}
}
}
class _1f{
constructor(){this.ahead=new _16();this.aspect=0;this.eye=new _16();this.right=new _16();this.tall=0;this.up=new _16();}
$copy(){const o=new _1f();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(N,cx,bE){let $1,$2,$3,$4,$5;{let cz=_6p(N,this.eye);
let as_=_6g(cz,this.ahead);
let ac=_6g(cz,this.right);
let bY=_6g(cz,this.up);
let au=$f(bE / $f($f(2*this.tall)*($1=$f(as_ - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ap=($2=new _18(),($2.w=$f(cx.x*au)),($2.h=$f(cx.y*au)),($2.ahead=as_),($2.far=$f(Math.sqrt($f($f($f(cz.x*cz.x)+ $f(cz.y*cz.y))+ $f(cz.z*cz.z))))),($2.much=1),$2);
if((as_>0.11999999731779099)){($3=[$f(ac / $f($f(as_*2)*this.tall)),$f(bY / $f($f(as_*2)*this.tall))],(ap.x=$3[0]),(ap.y=$3[1]));
}else{($4=[((ac<0)?(-9):9),_5l($f(bY / $f($f(($5=Math.abs(ac),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ap.x=$4[0]),(ap.y=$4[1]));
}return ap;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cA,cB,cC,af,cD,cc){let $1;{($1=[cA,cB,cC,af,cD,cc],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _1g(ac,cx){{return _5l(ac,(-cx),cx);
}
}
function _1h(cE,cF,cG){{return(cE?cF:cG);
}
}
function _1i(cH,cI,e){{(cI.v=$f(cI.v + $f($f($f((-cH.v)*180)- $f(cI.v*16))*e)));
(cH.v=$f(cH.v + $f(cI.v*e)));
}
}
function _1j(N,cJ,z){{let bI=new _15().$new($f(N.x - cJ.x),$f(N.z - cJ.z));
let cK=$f(Math.atan2(bI.x,bI.y));
let cd=$f(bI.magnitude + 0.03999999910593033);
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let ao of _7e){{let aK=_6a(new _15().$new($f(Math.sin($f(cK + ao))),$f(Math.cos($f(cK + ao)))),((au===0)?0.44999998807907104:0.30000001192092896));
if((((_6b(bI,aK).magnitude>cd)&&z($f(N.x + $f(aK.x*0.5)),$f(N.z + $f(aK.y*0.5))))&&z($f(N.x + aK.x),$f(N.z + aK.y)))){return aK;
}}
}
}}
return null;
}
}
function _1k(N,cL,aM,cJ){{let aa=new _15().$new($f(cJ.x - N.x),$f(cJ.z - N.z));
let cM=aa.magnitude;
if(((((cM>2.3499999046325684)||(Math.abs($f(cJ.y - N.y))>1.600000023841858))||(_68(aa,cL)<=0))||(Math.abs($f($f(aa.x*cL.y)- $f(aa.y*cL.x)))>=0.8999999761581421))){return 1;
}return _5n($f($f($f(cM - 1.2000000476837158)- $f(aM*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1l(ac,bY,ad,cN){{{let aI=((((Math.imul((ac>>>0),374761393)>>>0)+(Math.imul((bY>>>0),668265263)>>>0)>>>0)+(Math.imul((ad>>>0),2147483647)>>>0)>>>0)+(Math.imul((cN>>>0),2246822519)>>>0)>>>0);
(aI=(Math.imul(((aI ^(aI>>>13))>>>0),1274126177)>>>0));
(aI=((aI ^(aI>>>16))>>>0));
(aI=(Math.imul(((aI ^(aI>>>15))>>>0),2246822519)>>>0));
(aI=((aI ^(aI>>>13))>>>0));
return $f($f(((aI&16777215)>>>0))/ 16777215);
}
}
}
function _1m(cO,cP,cQ){{let cR=1;
let cS=$f(1.2999999523162842 + cQ);
let cT=$f(cP - 1);
let cU=$f(cO - 1.2999999523162842);
return $f(Math.atan2($f($f(cR*cU)- $f(cS*cT)),$f($f(cR*cT)+ $f(cS*cU))));
}
}
function _1n(cO,cP,cQ){{return $f(Math.sqrt($f($f(cP*cP)+ $f($f(cO + cQ)*$f(cO + cQ)))));
}
}
function _1o(cV,cW,cX){{return $f($f(cV*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_5n($f(cW / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(cX)))));
}
}
function _1p(am){{return $f(Math.exp($f((-0.4000000059604645)*Math.abs(am))));
}
}
function _1q(cO,cP,cQ,cW,cX){let $1,$2;{let ar=$f(Math.sqrt($f($f(cP*cP)+ $f($f(cO + cQ)*$f(cO + cQ)))));
if((cX !==0)){(ar=$f($f($f(Math.sqrt($f($f(1*1)+ $f($f(1.2999999523162842 + cQ)*$f(1.2999999523162842 + cQ)))))+($1=$f(cO - 1.2999999523162842),$2=$f(cP - 1),$f(Math.sqrt($f($f($2*$2)+ $f($f($1 + 0)*$f($1 + 0)))))))+ $f(0.09000000357627869*Math.abs(cX))));
}return $f(ar +((0>cW)?0:cW));
}
}
function _1r(cW){{return $f(1.5707963705062866*_5n($f(cW / 0.800000011920929)));
}
}
function _1s(b,cY,cZ,cO,cP,cQ){let $1,$2,$3,$4,$5,$6;{let da=($1=$f(1.2999999523162842 + cQ),$2=$f(cP - 1),$3=$f(cO - 1.2999999523162842),$f(Math.atan2($f($f(1*$3)- $f($1*$2)),$f($f(1*$2)+ $f($1*$3)))));
let q=($4=$f(1.2999999523162842 + cQ),$5=$f(cZ - 1),$6=$f(cY - 1.2999999523162842),$f(Math.atan2($f($f(1*$6)- $f($4*$5)),$f($f(1*$5)+ $f($4*$6)))));
if((b===0)){let bA=(($f(cO - 1.2999999523162842)>0.05000000074505806)&&($f(cY - 1.2999999523162842)>0.05000000074505806));
return(((bA&&($f(q*da)<0))&&(Math.abs($f(q - da))<1.5))?da:0);
}
let db=$f(da - q);
if((db>3.1415927410125732)){(db=$f(db - 6.2831854820251465));
}if((db<(-3.1415927410125732))){(db=$f(db + 6.2831854820251465));
}let v=$f(b + db);
return(($f(v*b)<=0)?0:_5l(v,(-19),19));
}
}
function _1t(dc){{(_7f.why=dc);
(_7f.asked=(_7f.asked + 1|0));
}
}
function _1u(J){{return(J<2);
}
}
function _1v(H,I){{return((Math.abs(H)<0.10000000149011612)?0:((I>32)?(-H):H));
}
}
function _1w(ab,L,dd,N){{let aM=(dd?ab.upLaden:ab.up);
if((L<0)){(aM=$f(aM*ab.downTimesAsFast));
}return((ab.pullsAtEachRung<=0)?aM:$f(aM*$f(1 - $f(ab.pullsAtEachRung*$f(Math.cos($f($f($f(N / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1x(de,bj,df,dg){let $2,$3,$4;{const dh=()=>{let $1;{return $f(bj.syllable*$f(1 + $f(bj.spread*$f($f(2*dg(($1=di,(di=($1 + 1|0)),$1)))- 1))));
}
};
let dj=[];
let s=bj.before;
let di=0;
{let au=0;
for(;(au<$i(bj.lead));(au=(au + 1|0))){let dk=dh();
dj.push(($2=new _g(),($2.at=s),($2.seconds=dk),($2.pitch=df),($2.loud=$f(bj.loud*0.5)),$2));
(s=$f(s + dk));
}
}
if((bj.lead>0)){(s=$f(s + bj.leadGap));
}let dl=_20(de);
let dm=0;
{let dn=0;
for(;(dn<dl.length);(dn=(dn + 1|0))){let do_,dp;($3=$at(dl,dn),(do_=$3[0]),(dp=$3[1]));
let dq=0;
for(let bv of do_){{(dq=(dq + _22(bv)|0));
}}
let N=0;
{let dr=0;
for(;(dr<do_.length);(dr=(dr + 1|0))){let ds=_22($at(do_,dr));
let dt=_21($at(do_,dr));
let du=((ds===1)&&_1y($at(do_,dr)));
{let au=0;
for(;(au<ds);(au=(au + 1|0)),(N=(N + 1|0))){let dk=dh();
let dv=((bj.stress==="first")?(au===0):((bj.stress==="last")?(au===(ds - 1|0)):false));
let dw=((dq - 1|0)- N|0);
let I=df;
if((dp&&(dw<2))){(I=$f(I + $f($f(bj.question*$f((2 - dw|0)))/ 2)));
}else{if((!dp&&(dw<3))){(I=$f(I + $f($f(bj.fall*$f((3 - dw|0)))/ 3)));
}}let dx=$f($f(bj.loud*((dv||(bj.stress==="even"))?1:0.75))*((Math.imul(N,2)>=dq)?bj.second:1));
dj.push(($4=new _g(),($4.at=s),($4.seconds=dk),($4.pitch=I),($4.loud=dx),($4.stressed=dv),($4.small=du),($4.ends=(dw===0)),($4.word=dm),($4.sentence=dn),($4.onset=$at(dt,au)[0]),($4.vowel=$at(dt,au)[1]),$4));
(s=$f(s + dk));
}
}
(dm=(dm + 1|0));
if((dr<(do_.length - 1|0))){(s=$f(s + bj.wordGap));
if(_4r($at(do_,dr))){(s=$f(s + bj.afterNumber));
}}
}
}
if((dn<(dl.length - 1|0))){(s=$f(s + bj.sentenceGap));
}}
}
return dj;
}
}
function _1y(dy){{return Murmur_smallWords.has($trim($lower(dy),[46,44,63,33,59,58,39]));
}
}
function _1z(dj){let $1;{return((dj.length===0)?0:($1=$at(dj,(dj.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _20(dz){{let aO=[];
let de=[];
for(let dA of dz.split($char(32))){{if((dA.length===0)){continue;
}if((_22(dA)>0)){de.push(dA);
}let dB=$code(dA,(dA.length - 1|0));
if((((dB===46)||(dB===63))||(dB===33))){if((de.length>0)){aO.push([de,(dB===63)]);
}(de=[]);
}
}
}
if((de.length>0)){aO.push([de,false]);
}return aO;
}
}
function _21(dy){{let aO=[];
for(let dC of $lower(dy).split($char(45))){{let cj=_22(dC);
let bI=aO.length;
let dD=32;
let q=32;
for(let an of $chars(dC)){{if(!$letter(an)){continue;
}if(("aeiouy".indexOf($char(an))<0)){(dD=an);
}else{if(("aeiouy".indexOf($char(q))<0)){if(((aO.length - bI|0)<cj)){aO.push([dD,an]);
}(dD=32);
}
}(q=an);
}
}
{while((((aO.length - bI|0)<cj))){aO.push([dD,101]);
}}
}
}
return aO;
}
}
function _22(dy){{let di=0;
for(let dC of $lower(dy).split($char(45))){{let dE=0;
let dF=0;
let dG=false;
for(let an of $chars(dC)){{if(!$letter(an)){continue;
}(dF=(dF + 1|0));
let ca=("aeiouy".indexOf($char(an))>=0);
if((ca&&!dG)){(dE=(dE + 1|0));
}(dG=ca);
}
}
if((dF===0)){continue;
}let dH=$text($chars(dC).filter((v)=>$letter(v)));
if((((dE>1)&&dH.endsWith("e"))&&!dH.endsWith("le"))){(dE=(dE - 1|0));
}(di=(di + Math.max(1,dE)|0));
}
}
return di;
}
}
function _23(dI){{let ab=new _d();
if(!dI){return ab;
}let bC=new _0();
(ab.up=bC.ladderUp);
(ab.upLaden=bC.ladderUpLaden);
(ab.downTimesAsFast=bC.ladderDownTimesAsFast);
(ab.pullsAtEachRung=bC.ladderPullsAtEachRung);
return ab;
}
}
function _24(h,dJ){{return $f($f(4*h)/ dJ);
}
}
function _25(dI){let $1;{let di=new _1();
if(!dI){return di;
}let bC=new _0();
(di.walkPace=bC.walkPace);
(di.runTimesAsFast=bC.runTimesAsFast);
(di.startsIn=bC.startsIn);
(di.stopsIn=bC.stopsIn);
(di.turnsRoundIn=bC.turnsRoundIn);
(di.jumpSpeed=$f($f(4*bC.jumpHigh)/ bC.jumpHangs));
(di.fallsBy=($1=bC.jumpHangs,$f($f(8*bC.jumpHigh)/ $f($1*$1))));
(di.jumpLateBy=bC.jumpLateBy);
(di.jumpEarlyBy=bC.jumpEarlyBy);
(di.steersInAir=bC.steersInAir);
(di.keepsToGround=bC.keepsToGround);
(di.stepUp=bC.stepUp);
(di.slidesByStepsAt=bC.slidesByStepsAt);
(di.stepsEaseIn=bC.stepsEaseIn);
(di.hoistsUp=bC.hoistsUp);
(di.ropeLadderPace=bC.ropeLadderPace);
(di.swimPace=bC.swimPace);
(di.swimHardTimesAsFast=bC.swimHardTimesAsFast);
(di.floatsUpBy=bC.floatsUpBy);
(di.headAboveWater=bC.headAboveWater);
(di.haulsOutAfter=bC.haulsOutAfter);
(di.diveOut=bC.diveOut);
(di.diveUp=bC.diveUp);
(di.waterStops=bC.waterStops);
(di.divesLookingDown=bC.divesLookingDown);
(di.diveKeepsLook=bC.diveKeepsLook);
(di.haulsOntoRaftIn=bC.haulsOntoRaftIn);
(di.haulsOntoHullIn=bC.haulsOntoHullIn);
(di.posesIn=bC.posesIn);
(di.liesBackIn=bC.liesBackIn);
(di.headBobs=bC.headBobs);
(di.headBobsRound=bC.headBobsRound);
(di.stepLong=bC.stepLong);
(di.stepLongerByPace=bC.stepLongerByPace);
(di.landingDips=bC.landingDips);
(di.waterEasesIn=bC.waterEasesIn);
return di;
}
}
function _26(h,dJ){{return $f($f(8*h)/ $f(dJ*dJ));
}
}
function _27(t,cx,dK,dL){{(t.feet.z=_5l(t.feet.z,$f((-dK)*0.41999998688697815),$f(dK*0.41999998688697815)));
(t.feet.x=_5l(t.feet.x,(-cx),cx));
(t.feet.y=dL);
}
}
function _28(di,t,aJ,cx,dK,cE,e){{let dM=_3p(aJ);
let dN=$f(Math.sqrt($f($f($f(dM.x*dM.x)+ $f(dM.y*dM.y))+ $f(dM.z*dM.z))));
let dO=_29(di,cE);
if((dN<=dO)){return 0;
}(t.feet=_4b(t.feet.$copy(),dM,dN,dO,di.slidesBy,di.slidesAtMost,e));
return(_4c(t.feet.$copy(),cx,dK,dN,dO,cE,di.tippedOffFrom)?2:1);
}
}
function _29(di,cE){{return(cE?di.slipsOnRaft:di.slipsInHull);
}
}
function _2a(di,t,dP,dQ,dd,dR,e){{let aM=$f($f(di.deckPace*_37(di,dQ,dd))*dR);
if((((di.startsIn<=0)&&(di.stopsIn<=0))&&(di.turnsRoundIn<=0))){return _4g(t.yaw,dP,$f(aM*e));
}(t.pace=_36(di,t.pace,_4g(t.yaw,dP,aM),e));
return _6n(t.pace,e);
}
}
function _2b(di,t,dS,dT){{(t.diving=true);
(t.diveWet=false);
(t.rise=0);
(t.diveLook=t.pitch);
(t.diveSpeed=_46(dS,dT,di.diveOut,di.diveUp));
}
}
function _2c(dU){{{let cz=1;
for(;(cz<=3.009999990463257);(cz=$f(cz + 0.5))){if((dU(cz)<1.5)){return false;
}}}
return true;
}
}
function _2d(di,t,aQ,e){{let dV=false;
if(!t.diveWet){(t.diveSpeed=_6o(t.diveSpeed,_6n(_6l(),$f(di.fallsBy*e))));
(dV=(t.diveWet=($f(t.at.y + di.eyesHigh)<=aQ)));
}
else{(t.diveSpeed=_6n(t.diveSpeed,$f(Math.exp($f((-e)*di.waterStops)))));
}(t.at=_6o(t.at,_6n(t.diveSpeed.$copy(),e)));
return dV;
}
}
function _2e(di,t,aQ,dW,e){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!t.diveWet&&(dW>aQ))&&(t.at.y<=dW))){(t.diving=(t.swimming=(t.inAir=false)));
(t.at.y=dW);
(t.rise=0);
(t.fly=_6t());
return 1;
}
if((t.at.y<$f($f($f(dW + 0.20000000298023224)- di.eyesHigh)+ 0.8999999761581421))){(t.at.y=$f($f(dW + 1.100000023841858)- di.eyesHigh));
(t.diveSpeed.y=($1=t.diveSpeed.y,(($1>0)?$1:0)));
}
let dX=$f(($2=(-t.diveSpeed.y),$3=new _15().$new(t.diveSpeed.x,t.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(t.pitch=($4=t.pitch,$5=_5l(dX,_2f(di,t),80),$6=$f(160*e),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(t.swimming=true);
(t.floatAt=aQ);
(t.under=($7=$f($f(aQ + di.headAboveWater)- $f(t.at.y + di.eyesHigh)),((0>$7)?0:$7)));
if((!t.diveWet||(($8=t.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(t.diving=false);
return 2;
}
}
function _2f(di,t){let $1,$2;{return(((di.diveKeepsLook<=0)||t.diveWet)?(-30):($1=_5l(t.diveLook,(-30),80),$2=di.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_5n($2)))));
}
}
function _2g(di,I,L){{return(((di.divesLookingDown>0)&&L)&&(I>=di.divesLookingDown));
}
}
function _2h(di,t){{(t.bodyYaw=t.yaw);
_2l(di,t);
(t.pose=3);
(t.onEdge=false);
(t.restingAt=(-1));
}
}
function _2i(t,dS,v){dS=$copy(dS);{(dS.y=0);
(t.stagger=_6o(t.stagger,dS));
(t.staggeredAt=v);
}
}
function _2j(t,v,e){{if(((v - t.staggeredAt)>1.5)){(t.stagger=_6t());
}let aK=t.stagger;
(t.stagger=_3c(t.stagger,e));
return aK;
}
}
function _2k(di,t,aZ,dY,cE,aQ,at,dZ,cC,H,e){let $1,$2,$3;{if((!dZ&&!cC)){(t.haul=0);
return 1;
}
let ea=((dZ&&cC)&&(H>0.30000001192092896));
(t.haul=($1=t.haul,(ea?$f($1 + $f(e / $f((cE?di.haulsOntoRaftIn:di.haulsOntoHullIn)*$f(1 + $f(0.25*at))))):($2=$f($1 - $f(e*0.6000000238418579)),((0>$2)?0:$2)))));
if((t.haul>=1)){(t.haul=0);
return 2;
}
(t.at=_3q(aZ,_3s(aZ,dY),aQ,di.headAboveWater,di.eyesHigh,t.haul));
(t.swimming=true);
(t.under=0);
(t.floatAt=aQ);
(t.moving=($3=t.moving,$f($3 + $f($f((ea?1:0)- $3)*_5n($f(1 - $f(Math.exp($f((-e)/ 0.25)))))))));
return 0;
}
}
function _2l(di,t){let $1;{let aa=($1=t.pitch,(($1<(-40))?$1:(-40)));
if((di.liesBackIn>0)){(t.tilts=$f(aa - t.pitch));
}else{(t.pitch=aa);
}}
}
function _2m(t,eb){let $1;{(t.yaw=$f(t.yaw + eb.x));
if(((t.pose===3)||t.onEdge)){(t.yaw=($1=t.bodyYaw,$f($1 + _5l(_5p($1,t.yaw),(-120),120))));
}else{(t.bodyYaw=t.yaw);
}(t.pitch=_5l($f(t.pitch - eb.y),(-80),((t.pose===3)?40:85)));
}
}
function _2n(di,t,af,ec,az,e,ed=1){let $1,$2;{let aG=$f(1 - $f(Math.exp($f($f((-e)*ed)/ di.posesIn))));
(t.restLowered=$f(af - _3g(t.pose,ec,af)));
(t.lowered=($1=t.lowered,$f($1 + $f($f($f(t.restLowered + az)- $1)*_5n(aG)))));
(t.backBy=($2=t.backBy,$f($2 + $f($f(((t.pose===3)?0.36000001430511475:0)- $2)*_5n(aG)))));
if(((t.tilts===0)||(di.liesBackIn<=0))){return;
}let aK=((Math.abs(t.tilts)<0.05000000074505806)?t.tilts:$f(t.tilts*$f(1 - $f(Math.exp($f((-e)/ di.liesBackIn))))));
(t.pitch=$f(t.pitch + aK));
(t.tilts=$f(t.tilts - aK));
}
}
function _2o(di,t,K){{if((!K||(t.pose===0))){return K;
}let bo=(t.pose>=2);
_2q(di,t);
return !bo;
}
}
function _2p(di,t,ee,w,x,y,z,A,ef,eg){let $1;{let B=((t.pose===3)||((w&&(t.pose===2))&&eg()));
let cs=($1=_3i(t.pose,w,x,y,z,A,B),(ee.Down?3:$1));
if((cs===t.pose)){return false;
}if(((cs===2)&&!(t.pose>=2))){(t.bodyYaw=t.yaw);
(t.onEdge=ef());
}
if((cs===3)){_2l(di,t);
}if((cs>=2)){(t.pose=cs);
}else{_2q(di,t);
}(t.pose=cs);
return true;
}
}
function _2q(di,t){let $1;{if(((di.liesBackIn>0)&&(t.pose===3))){(t.tilts=($1=$f((-5)- t.pitch),((0>$1)?0:$1)));
}(t.pose=0);
(t.onEdge=false);
(t.restingAt=(-1));
}
}
function _2r(di,t,eh,ag,ei,ej){{(t.bodyYaw=(t.yaw=eh));
(t.pose=ag);
(t.onEdge=ei);
(t.restingAt=ej);
if((ag===3)){_2l(di,t);
}}
}
function _2s(t,aQ,e){{(t.floatAt=aQ);
(t.under=0);
(t.breath=_5n($f(t.breath + $f(e / 3))));
}
}
function _2t(di,t,ek,e){{if((di.waterEasesIn>0)){if(ek){(t.eyesOff=$f(t.eyesOff + $f(t.eyeWas - t.at.y)));
}(t.eyesOff=$f(t.eyesOff*$f(Math.exp($f((-e)/ di.waterEasesIn)))));
}
(t.eyeWas=t.at.y);
}
}
function _2u(di,t,aQ,dW,el,e){let $1,$2,$3;{let b=t.swimming;
let em=(t.at.y>($1=$f(dW + 0.029999999329447746),$2=$f($f(aQ + di.headAboveWater)- di.eyesHigh),(($1>$2)?$1:$2)));
(t.settledWater=(el?aQ:($3=t.settledWater,$f($3 + $f($f(aQ - $3)*_5n($f(1 - $f(Math.exp($f((-e)/ di.waterSettlesIn))))))))));
(t.swimming=(_45($f(aQ - dW),$f(t.settledWater - dW),b,di.eyesHigh,di.swimsFromDeep,di.swimMargin)&&(b||!em)));
let en=((t.swimming&&!b)&&t.inAir);
if(en){(t.under=_5l($f((-t.rise)*0.11999999731779099),0,1));
(t.floatAt=aQ);
}
if(t.swimming){(t.inAir=false);
}return((t.swimming===b)?0:(en?2:(b?3:1)));
}
}
function _2v(t,aE){{if((aE<0.4000000059604645)){(t.under=$f(t.under + $f(0.4000000059604645 - aE)));
}}
}
function _2w(di,t,ay,I,H,e){{(t.breath=_5n($f(t.breath +((t.under>0.05000000074505806)?$f((-e)/ di.breathLasts):$f(e / 3)))));
if((t.under>0)){(t.at=_6p(t.at,_3o(ay,I,H)));
}(t.at.y=$f($f($f(t.floatAt + di.headAboveWater)- t.under)- di.eyesHigh));
(t.stroke=$f(t.stroke + $f($f(((t.under>0)?0.5:0.3499999940395355)*$f(1 - t.moving))*e)));
}
}
function _2x(di,t,I,H,aQ,eo,ep,eq,e){let $1,$2,$3,$4,$5,$6;{(t.floatAt=($1=t.floatAt,$2=$f($1 + $f($f(aQ - $1)*_5n($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5n(di.swimCalm)))))))))),($3=$f($f(aQ - di.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let aJ=_4e(I,H,di.swimPace,t.under,t.breath,ep,di.floatsUpBy,di.swimsDownAgainst);
let aH=($4=di.divesDeepest,$6=($5=$f(eo - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(t.under=_5l($f(t.under + $f(aJ*e)),0,aH));
if((eq>=0)){(t.under=_5l(eq,0,aH));
(t.breath=1);
}
return $f($f(t.floatAt + di.headAboveWater)- t.under);
}
}
function _2y(di,t){{if((di.stepLong>0)){return $f($f($f(di.headBobs*t.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*t.footfall)))));
}let aF=$f(t.stroke*2.5999999046325684);
let er=$f(di.headBobs*Math.abs($f(Math.sin(aF))));
return((di.headBobsRound<=0)?er:$f(er + $f($f($f($f($f(di.headBobs*t.moving)*0.5)*$f(1 - $f(Math.cos($f(2*aF)))))- er)*_5n(di.headBobsRound))));
}
}
function _2z(di,t){{return((di.landingDips>0)?$f(_2y(di,t)+ _5l(t.dip,(-0.3499999940395355),0.10000000149011612)):_2y(di,t));
}
}
function _30(di,t,dW,K,eo,e){let $1,$2,$3,$4;{let es=((t.at.y<=$f(dW + 0.029999999329447746))||((!t.inAir&&(t.rise<=0))&&(t.at.y<=$f(dW + di.keepsToGround))));
let bO=_34(di,t,es,K,eo,e);
if(bO){(t.rise=di.jumpSpeed);
}else{if(((es&&(di.keepsToGround>0))&&(t.at.y>dW))){(t.at.y=dW);
}}if((!es||(t.rise>0))){(t.rise=($1=$f(t.rise - $f(di.fallsBy*e)),$2=(-di.fallsAtMost),(($1>$2)?$1:$2)));
(t.at.y=$f(t.at.y + $f(t.rise*e)));
}
if((t.at.y<=dW)){if(t.inAir){_33(di,t,(-t.rise));
}(t.at.y=dW);
(t.rise=0);
}
(t.inAir=(t.at.y>$f(dW + 0.029999999329447746)));
(t.jumpTop=($3=t.jumpTop,$4=t.at.y,(($3>$4)?$3:$4)));
return bO;
}
}
function _31(di,t,e){{if((di.landingDips>0)){_1i($lends(t,'dip',true),$lends(t,'dipSpeed',true),e);
}}
}
function _32(di,t,ay,cs,dW,et,eu,dP,e,ev=false){{if((!eu&&(ev||_3w(t.swimming,t.inAir,dW,et,ay,t.at.y,di.scrambleUp)))){(t.at=cs.$copy());
}else{(et=dW);
}_35(di,t,ay,dP,e);
return et;
}
}
function _33(di,t,ew){{(t.dipSpeed=$f(t.dipSpeed - $f(_5l(ew,0,9)*di.landingDips)));
}
}
function _34(di,t,es,dp,eo,e){{(t.askedJump=(dp?0:$f(t.askedJump + e)));
(t.offGround=(es?0:$f(t.offGround + e)));
if(es){(t.leapt=false);
}let ex=(es||(((di.jumpLateBy>0)&&!t.leapt)&&(t.offGround<=di.jumpLateBy)));
let ey=(dp||((di.jumpEarlyBy>0)&&(t.askedJump<=di.jumpEarlyBy)));
if(((!ex||!ey)||(eo>=0.5))){return false;
}(t.leapt=true);
(t.askedJump=1000);
(t.jumpedFrom=t.at.$copy());
(t.jumpTop=t.at.y);
return true;
}
}
function _35(di,t,ay,dP,e){let $1;{if((((di.stepLong>0)&&(e>0))&&!t.inAir)){(t.footfall=($1=$f(t.footfall + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))/ $f(di.stepLong + $f($f(di.stepLongerByPace*$f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z)))))/ e)))),_5l($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(t.stroke=_3x(t.stroke,ay,t.swimming));
(t.moving=_49(t.moving,dP,e));
}
}
function _36(di,aM,bR,e){let $1,$2,$3,$4;{let v=$f(Math.sqrt($f($f($f(aM.x*aM.x)+ $f(aM.y*aM.y))+ $f(aM.z*aM.z))));
let ez=$f(Math.sqrt($f($f($f(bR.x*bR.x)+ $f(bR.y*bR.y))+ $f(bR.z*bR.z))));
let eA=((ez<$f(v*0.5))?di.stopsIn:((v<0.009999999776482582)?di.startsIn:($1=di.startsIn,$2=di.turnsRoundIn,$4=$f($f(1 - $f(_6g(aM,bR)/($3=$f(v*ez),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_5n($4))))));
if((eA<=0)){return bR;
}return _6j(aM,bR,$f($f($f(di.walkPace*di.runTimesAsFast)/ eA)*e));
}
}
function _37(di,dQ,dd){{return(dQ?$f(di.runTimesAsFast*(dd?di.runLadenShare:1)):1);
}
}
function _38(di,t,eB,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let eC=($1=t.swimming,$2=eB.hauls,$3=di.swimPace,$4=eB.strokesHard,$5=di.swimHardTimesAsFast,$6=eB.wearySlows,$7=eB.weary,$8=di.walkPace,$9=_37(di,eB.runs,eB.laden),$10=eB.going,$11=eB.crouches,$12=di.wadePace,$13=eB.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_5n(((0.15000000596046448 !==1.100000023841858)?_5n($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let bR=_6n(eB.heading,eC);
if(!t.inAir){(t.pace=_36(di,t.pace,bR,e));
(t.fly=_6o(t.pace,eB.pushed));
}
else{if(((di.steersInAir>0)&&(($15=eB.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(t.fly=_6j(t.fly,bR,$f(di.steersInAir*e)));
}(t.pace=t.fly);
}
return _6n(t.fly,e);
}
}
function _39(P,Q,R,S,V,Y){{if((((P<=0)||(Q<P))||(S>0))){return 1;
}return((R>=P)?(Number.isNaN(V)?30:_5l(V,4,60)):Y);
}
}
function _3a(dp){{return(Number.isNaN(dp)?30:_5l(dp,4,60));
}
}
function _3b(ac){{(ac=_5n(ac));
return $f($f(ac*ac)*$f(3 - $f(2*ac)));
}
}
function _3c(eD,e){{let dZ=_6n(eD,$f(Math.exp($f((-e)/ 0.30000001192092896))));
return(($f($f($f(dZ.x*dZ.x)+ $f(dZ.y*dZ.y))+ $f(dZ.z*dZ.z))<9.999999974752427E-07)?_6t():dZ);
}
}
function _3d(ab){{return((ab===3)?0.36000001430511475:0);
}
}
function _3e(eE,n){{return(Math.abs($f(n - eE))<0.3499999940395355);
}
}
function _3f(eF,eG,eE){{(eE.v=0);
{let cz=0.05000000074505806;
for(;(cz<=0.8001000285148621);(cz=$f(cz + 0.05000000074505806))){let aI=eG(cz);
if(($f(eF - aI)>0.4000000059604645)){(eE.v=$f(cz - 0.11999999731779099));
return true;
}
if((Math.abs($f(aI - eF))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _3g(ab,ec,af){let $1;{return($1=ab,$1===1?(ec?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?af:$throw('SwitchExpressionException'));
}
}
function _3h(eH,eI){{return $f(eI + _5l(_5p(eI,eH),(-120),120));
}
}
function _3i(v,w,x,y,z,A,B){{if(!z){return 0;
}if(((v>=2)&&x)){return 0;
}if(((v===1)&&y)){return 0;
}if(((v===3)&&!B)){return 2;
}if(!w){return v;
}switch(v){
case 0:{return(((x||y)||!A)?(y?0:1):2);
}
case 1:{return((x||!A)?0:2);
}
case 2:{return(B?3:2);
}
default:{return 2;
}
}
}
}
function _3j(ab){{return((ab===1)?0.5:1);
}
}
function _3k(ab){{return(ab>=2);
}
}
function _3l(aB){{return $dl(Math.floor((aB*60)));
}
}
function _3m(cE,eJ,eK,at){{return $f((cE?eJ:eK)*$f(1 + $f(0.25*at)));
}
}
function _3n(eL,ea,e,eM){let $1;{return(ea?$f(eL + $f(e / eM)):($1=$f(eL - $f(e*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _3o(ay,I,eN){{return _6n(_6n(ay,$f(1 - $f(Math.cos($f(I*0.01745329238474369))))),_5n(eN));
}
}
function _3p(ca){{return new _16().$new_Single_Single_Single(ca.x,0,ca.z);
}
}
function _3q(aZ,dT,aQ,eO,eP,eL){let $1,$2;{let cA=$f(($1=$f(aQ + eO),$2=$f(aZ.y - 0.25),(($1>$2)?$1:$2))+ $f(eL*0.75));
return _6o(new _16().$new_Single_Single_Single(aZ.x,$f(cA - eP),aZ.z),_6n(dT,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_5n(eL)))));
}
}
function _3r(eQ,eR,e){{return $f(eQ + $f($f(eR - eQ)*_5n($f(1 - $f(Math.exp($f((-e)/ 0.25)))))));
}
}
function _3s(aZ,dY){{let dT=_6p(aZ,dY);
(dT.y=0);
return(($f($f($f(dT.x*dT.x)+ $f(dT.y*dT.y))+ $f(dT.z*dT.z))>9.999999747378752E-05)?dT.normalized:_6m());
}
}
function _3t(I,eS,eT){{return _5l($f(I - eS),(-80),(eT?40:85));
}
}
function _3u(eU){{return $f(0.4000000059604645 - eU);
}
}
function _3v(v,eV){{return((v - eV)>1.5);
}
}
function _3w(eW,bN,dW,et,ay,bY,eX){let $1;{return((eW||($f(et - dW)<($1=$f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((bY>=$f(et - eX))&&bN));
}
}
function _3x(eY,ay,eW){{return $f(eY + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*(eW?0.8999999761581421:0.75)));
}
}
function _3y(eZ,eO,fa,eP){{return $f($f($f(eZ + eO)- fa)- eP);
}
}
function _3z(bM){{return _5l($f((-bM)*0.11999999731779099),0,1);
}
}
function _40(fb,eY){{return $f($f(0.03500000014901161*$f(Math.sin($f(eY*2.200000047683716))))*(fb?0.30000001192092896:1));
}
}
function _41(eW,fc,fd,fe,ff,fg,fh,fi,fj,dX,aM,fk,eo){let $1;{return $f(fc*(eW?$f($f(fd*(fe?ff:1))*$f(1 - $f(fg*fh))):($1=$f($f($f(fi*fj)*dX)*aM),$f($1 + $f($f(fk - $1)*_5n(((0.15000000596046448 !==1.100000023841858)?_5n($f($f(eo - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _42(bY,dW,aQ,eO,eP){let $1,$2;{return(bY>($1=$f(dW + 0.029999999329447746),$2=$f($f(aQ + eO)- eP),(($1>$2)?$1:$2)));
}
}
function _43(ad,dK){{return _5l(ad,$f((-dK)*0.41999998688697815),$f(dK*0.41999998688697815));
}
}
function _44(fl,fa,e,fm){{return _5n($f(fl +((fa>0.05000000074505806)?$f((-e)/ fm):$f(e / 3))));
}
}
function _45(eo,fn,eW,eP,fo,fp){{if((eo>$f(eP + fp))){return true;
}return(fn>$f(fo +(eW?(-fp):fp)));
}
}
function _46(dS,dT,fq,fr){{return _6o(_6o(new _16().$new_Single_Single_Single(dS.x,0,dS.z),_6n(dT.normalized,fq)),_6n(_6s(),fr));
}
}
function _47(bM,e,aK,aH){let $1,$2;{return($1=$f(bM - $f(aK*e)),$2=(-aH),(($1>$2)?$1:$2));
}
}
function _48(eZ,aQ,e,fs,eO){let $1;{(eZ=$f(eZ + $f($f(aQ - eZ)*_5n($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5n(fs)))))))))));
return($1=$f($f(aQ - eO)+ 0.05000000074505806),((eZ>$1)?eZ:$1));
}
}
function _49(eQ,dP,e){let $1,$2;{return($1=_5n(dP.magnitude),$2=$f(1 - $f(Math.exp($f((-e)/ 0.25)))),$f(eQ + $f($f($1 - eQ)*_5n($2))));
}
}
function _4a(el,ft,aQ,e,fu){{return(el?aQ:$f(ft + $f($f(aQ - ft)*_5n($f(1 - $f(Math.exp($f((-e)/ fu))))))));
}
}
function _4b(d,dM,dN,dO,aK,aH,e){let $1;{return _6o(d,_6n(_6q(dM,dN),$f(($1=$f($f(dN - dO)*aK),(($1<aH)?$1:aH))*e)));
}
}
function _4c(d,cx,dK,dN,dO,cE,fv){let $1;{let r=((Math.abs(d.x)>cx)||(Math.abs(d.z)>$f(dK*0.41999998688697815)));
return(r&&(dN>($1=$f(dO +(cE?0:0.14000000059604645)),(($1>fv)?$1:fv))));
}
}
function _4d(fa,eQ,e){{return $f($f(((fa>0)?0.5:0.3499999940395355)*$f(1 - eQ))*e);
}
}
function _4e(I,H,fd,fa,fl,ep,fw,fx){{let aJ=$f($f($f(Math.sin($f(I*0.01745329238474369)))*H)*fd);
if(((fa<=0)&&(I<25))){(aJ=0);
}if((fl<=0)){(aJ=(-1.600000023841858));
}else{if((fa>0)){(aJ=$f(aJ -((aJ>0)?fx:fw)));
}}if(ep){(aJ=1.2000000476837158);
}return aJ;
}
}
function _4f(fy,eo){let $1,$2;{return($2=($1=$f(eo - 0.699999988079071),((0>$1)?0:$1)),((fy<$2)?fy:$2));
}
}
function _4g(eH,dP,eC){{return _6n(_67(_66(0,eH,0),new _16().$new_Single_Single_Single(dP.x,0,dP.y)),eC);
}
}
function _4h(bh,aN){{{let au=0;
for(;(au<bh.length);(au=(au + 1|0))){if(($at(bh,au).id===aN)){return $at(bh,au).asks;
}}}
return false;
}
}
function _4i(bh,aN){{for(let bj of bh){{if((bj.id===aN)){return true;
}}}
return false;
}
}
function _4j(fz){{return $f(4 + $f($f(8 - 4)*_5n($f($f(fz - 15)/ 15))));
}
}
function _4k(fA){{return((fA&8)!==0);
}
}
function _4l(fB,bi,fC,fD=false){{return(((fB|(bi?8:0))|(fC?16:0))|(fD?32:0));
}
}
function _4m(fA){{return((fA&32)!==0);
}
}
function _4n(fA){{return((fA&16)!==0);
}
}
function _4o(N,ay,fE,fF,fG,bB){let $1,$2;{let bI=new _15().$new($f(N.x - fE.x),$f(N.z - fE.z));
let aK=new _15().$new(ay.x,ay.z);
let b=bI.magnitude;
let f=aK.sqrMagnitude;
if((((fF<=0)||(f<1.000000013351432E-10))||(_68(bI,aK)>=0))){return ay;
}let ah=_5n($f((-_68(bI,aK))/ f));
let cd=_6b(bI,_6a(aK,ah)).magnitude;
let fH=($1=$f(b + fG),((fF<$1)?fF:$1));
if((cd>=$f(fH - 9.999999747378752E-06))){return ay;
}(bB.met=true);
let cK=((b>9.999999747378752E-05)?_6e(bI,b):_6c(aK.normalized));
let g=new _15().$new(cK.y,(-cK.x));
let aM=aK.magnitude;
let fI=_68(aK,g);
if(((bB.side===0)||(!bB.turned&&(Math.abs(fI)>$f(0.30000001192092896*aM))))){(bB.side=((fI<0)?(-1):1));
}if(($f(fI*$f(bB.side))<$f(0.800000011920929*aM))){(fI=$f($f(0.800000011920929*aM)*$f(bB.side)));
}let aa=_6b(bI,_6a(g,fI));
if((aa.magnitude<fH)){(aa=_6a(aa.normalized,fH));
}let fJ=_6d(aa,bI);
let aH=($2=((b<fF)?fG:0),((aM>$2)?aM:$2));
if((fJ.magnitude>aH)){(fJ=_6a(fJ.normalized,aH));
}return new _16().$new_Single_Single_Single(fJ.x,ay.y,fJ.y);
}
}
function _4p(fK){{return $f(0.46000000834465027*_5n($f(2 - fK)));
}
}
function _4q(af,fK){let $1,$2,$3,$4;{let ar=$f(Math.sqrt(($1=$f(0.5625 - $f(af*af)),((0>$1)?0:$1))));
let fL=$f(0.5600000023841858*($2=$f(ar / 0.75),((1<$2)?1:$2)));
return((fK<=1)?($3=$f($f(ar + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(fL - $3)*_5n(fK)))):$f(fL*($4=$f(2 - fK),((0>$4)?0:$4))));
}
}
function _4r(dy){{let bv=$lower($trim(dy,[46,44,63,33,59,58]));
for(let dC of bv.split($char(45))){{if(((dC.length>0)&&((((_7i.indexOf(dC)>0)||(_7j.indexOf(dC)>1))||(dC==="hundred"))||(dC==="thousand")))){return true;
}}}
return false;
}
}
function _4s(fM,N){{if((N<=$at($at(fM,0),0))){return $at($at(fM,0),1);
}{let aS=1;
for(;(aS<fM.length);(aS=(aS + 1|0))){let ao=$at(fM,(aS - 1|0));
let ap=$at(fM,aS);
if((N<$at(ap,0))){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*(N - $at(ao,0)))/($at(ap,0)- $at(ao,0))));
}}
}
return $at($at(fM,(fM.length - 1|0)),1);
}
}
function _4t(fN,N){{return((fN==null)?1:($at(fN,0)+(($at(fN,1)- $at(fN,0))*Math.max(0,Math.min(1,N)))));
}
}
function _4u(t,v){let $1;{let ao;let aG=(t.over?v.over:1);
if((t.air==null)){return aG;
}(aG=(aG*(1 -(0.55*Math.max(0,Math.min(1,v.grey))))));
let fO=(($1=v.air,($1 !=null&&((ao=$1),true)))?ao:0.5);
return(aG*Math.max(0,Math.min(1,((fO - $at(t.air,0))/($at(t.air,1)- $at(t.air,0))))));
}
}
function _4v(fP,fQ){let $1,$2,$3;{let bQ=(-1);
let fa=0;
{let aS=0;
for(;(aS<fP.canopies.length);(aS=(aS + 1|0))){let an=$at(fP.canopies,aS);
if(($at(an,1)<($at(fQ,1)+ 1))){continue;
}let aG=Math.max(0,Math.min(1,((1.25 -(($1=($at(an,0)- $at(fQ,0)),$2=($at(an,2)- $at(fQ,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(an,3)))/ 0.65)));
if((aG>fa)){($3=[aS,aG],(bQ=$3[0]),(fa=$3[1]));
}}
}
return [bQ,fa];
}
}
function _4w(ca){{return Math.max(0,Math.min(1,ca));
}
}
function _4x(t,v){{return(((_4t(t.wet,v.wet)*_4t(t.grey,v.grey))*_4t(t.lit,v.lit))*_4t(t.close,v.close));
}
}
function _4y(bB,ao,ap,fR,fS){let $1;{let ab=bB.Inside(ao);
let bD=bB.Inside(ap);
($1=[0,1],(fR.v=$1[0]),(fS.v=$1[1]));
{let aS=0;
for(;(aS<3);(aS=(aS + 1|0))){let fT=((aS===1)?(-0.3):(-$at(bB.size,aS)));
let fU=$at(bB.size,aS);
let cz=($at(bD,aS)- $at(ab,aS));
if((Math.abs(cz)<1E-06)){if((($at(ab,aS)<fT)||($at(ab,aS)>fU))){return false;
}continue;
}
let t=((fT - $at(ab,aS))/ cz);
let s=((fU - $at(ab,aS))/ cz);
(fR.v=Math.max(fR.v,Math.min(t,s)));
(fS.v=Math.min(fS.v,Math.max(t,s)));
}
}
return(fR.v<fS.v);
}
}
function _4z(fV){{return(16000*Math.pow(0.02812499925494194,fV));
}
}
function _50(bB,ab){{let bQ=9;
for(let cz of bB.doors){{(bQ=Math.min(bQ,_54(cz,ab)));
}}
return bQ;
}
}
function _51(fP,fQ,N){let $1,$2,$3;{let fW=0;
for(let bB of fP.rooms){{let fR,fS;if(!($3=_4y(bB,fQ,N,($1={v:null}),($2={v:null})),(fR=$1.v),(fS=$2.v),$3)){continue;
}for(let s of [fR,fS]){{if(((s<=0)||(s>=1))){continue;
}let fX=_50(bB,[($at(fQ,0)+(($at(N,0)- $at(fQ,0))*s)),($at(fQ,1)+(($at(N,1)- $at(fQ,1))*s)),($at(fQ,2)+(($at(N,2)- $at(fQ,2))*s))]);
if(bB.Holds(fQ)){(fX=Math.min(fX,_50(bB,fQ)));
}(fW=(fW +(0.35 +(0.65*Math.max(0,Math.min(1,((fX - 0.8)/ 2.6)))))));
}
}
if(((fW*0.75)>=1)){return 1;
}}
}
return(fW*0.75);
}
}
function _52(ca){{let an=Math.max(0,Math.min(1,ca));
return((an*an)*(3 -(2*an)));
}
}
function _53(cm,cM,cz,dN){{if((cz>=cM)){return 0;
}let ei=Math.max(0,Math.min(1,((cz -(cM*0.6))/(cM*0.4))));
return(((cz<=cm)?1:Math.pow((cm / cz),dN))*(1 -((ei*ei)*(3 -(2*ei)))));
}
}
function _54(ao,ap){{return Math.sqrt((((($at(ao,0)- $at(ap,0))*($at(ao,0)- $at(ap,0)))+(($at(ao,1)- $at(ap,1))*($at(ao,1)- $at(ap,1))))+(($at(ao,2)- $at(ap,2))*($at(ao,2)- $at(ap,2)))));
}
}
function _55(ac,ad){{return Math.sqrt(((ac*ac)+(ad*ad)));
}
}
function _56(fV){{return Math.pow(10,(((-12)*fV)/ 20));
}
}
function _57(fY,fP,fQ,v){let $11,$12,$13,$14,$15;{let fZ,fa;const ga=(aS,gc,gd,aG)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let t=$at(fY.sounds,aS);
let fF=(t.place==="round");
let gb=(fF||(t.place==="canopy"));
let N=(fF?_5d(fY,t,BigInt((Math.imul(aS,97)+ gc|0)),gd,fQ,v):_5c(fY,t,gc,(gd??new _11()),fQ,fZ,fP,v.light));
if((N==null)){return;
}let ge=(!gb&&(v.comes !=null));
let gf=(ge?v.comes(N):null);
if((ge&&(gf==null))){return;
}let gg=(ge?$at(gf,0):_54(N,fQ));
let dx=(((((t.level*aG)*((($1=gd)==null?null:$1.loud)??1))*(gb?(fF?1:fa):(_53(t.near,t.far,gg,t.steep)*(1 -(Math.max(0,Math.min(1,v.grey))*($2=Math.max(0,Math.min(1,((gg - 12)/ 26))),(($2*$2)*(3 -(2*$2)))))))))*(t.wind?($3=v.clock,((0.62 +(0.24*Math.sin((($3*0.19)+(1.7*Math.sin(($3*0.037)))))))+(0.14*Math.sin((($3*0.43)+ 2))))):1))*_4u(t,v));
if(ge){(dx=(dx*$at(gf,2)));
(N=[$at(gf,3),$at(gf,4),$at(gf,5)]);
}
if((dx<0.004)){return;
}let fV=(ge?$at(gf,1):(gb?(gh?0.75:0):_51(fP,fQ,N)));
let gi=(((!gh&&(fZ>=0))&&!gb)&&(($4=($at(N,0)- $at($at(fP.canopies,fZ),0)),$5=($at(N,2)- $at($at(fP.canopies,fZ),2)),Math.sqrt((($4*$4)+($5*$5))))<$at($at(fP.canopies,fZ),3)));
(dx=(dx*(Math.pow(10,(((-12)*fV)/ 20))*(gi?(1 +(0.25*fa)):1))));
if((dx<0.004)){return;
}let gj=(gb?0:(gh?0.12:(0.06 +((gi?0.3:0.1)*fa))));
aO.push(($6=new _12(),($6.sound=aS),($6.spot=gc),($6.k=((($7=gd)==null?null:$7.k)??0n)),($6.stroke=(gd !=null)),($6.clip=t.clip),($6.at=N),($6.loud=dx),($6.dull=fV),($6.wet=gj),($6.start=((($8=gd)==null?null:$8.start)??0)),($6.pitch=((($9=gd)==null?null:$9.pitch)??1)),($6.take=((($10=gd)==null?null:$10.take)??0)),$6));
return;
}
};
($11=_4v(fP,fQ),(fZ=$11[0]),(fa=$11[1]));
let gh=$any(fP.rooms,((bB)=>{{return bB.Holds(fQ);
}
}));
let aO=[];
{let aS=0;
for(;(aS<fY.sounds.length);(aS=(aS + 1|0))){let t=$at(fY.sounds,aS);
if((t.walks !=null)){continue;
}let gk=fY.clips.get(t.clip);
if(!Number.isNaN(t.when)){let bS;let gl=(($12=v.evening,($12 !=null&&((bS=$12),true)))?(bS - t.when):(-Infinity));
if(((gl>(-0.25))&&(gl<$at($at(gk.takes,0),1)))){ga(aS,0,($13=new _11(),($13.k=BigInt(v.jumps)),($13.start=(v.clock - gl)),($13.pitch=1),($13.loud=1),$13),_4x(t,v));
}continue;
}
let gm=((t.high !=null)?_4s(t.high,$at(fQ,1)):1);
if((gm<=0)){continue;
}{let gc=0;
for(;(gc<((($14=t.at)==null?null:$14.length)??((($15=t.paths)==null?null:$15.length)??1)));(gc=(gc + 1|0))){if((gk.takes==null)){ga(aS,gc,null,(((_5e(t.hours,v.hour)*_4x(t,v))*(t.stirred?v.stirred:1))*gm));
continue;
}
let gn=($most($list(gk.takes),((s)=>{{return $at(s,1);
}
}))*1.3);
for(let au of _5f(fY,aS,gc,(v.clock - gn),(v.clock + 0.25),v,gm)){{if(((au.start +($at($at(gk.takes,au.take),1)/ au.pitch))>v.clock)){ga(aS,gc,au,1);
}}}
}
}
}
}
return $list($part($then($order(aO,((ca)=>{{return ca.loud;
}
}),-1),((ca)=>{{return ca.Key;
}
}),1),0,12)).slice().map($copy);
}
}
function _58(go,cz){let $1;{return(1 -(Math.max(0,Math.min(1,go))*($1=Math.max(0,Math.min(1,((cz - 12)/ 26))),(($1*$1)*(3 -(2*$1))))));
}
}
function _59(aq,ao,ap,cN){{{let aI=(((((((Math.imul((aq>>>0),374761393)>>>0)^(Math.imul((ao>>>0),668265263)>>>0))>>>0)^(Math.imul((ap>>>0),1274126177)>>>0))>>>0)^(Math.imul((cN>>>0),1103515245)>>>0))>>>0);
(aI=(Math.imul(((aI ^(aI>>>15))>>>0),2246822519)>>>0));
(aI=(Math.imul(((aI ^(aI>>>13))>>>0),3266489917)>>>0));
return(((aI ^(aI>>>16))>>>0)/ 4294967296);
}
}
}
function _5a(M,ab){let $1;{let bQ=$at(M,0);
let cd=Infinity;
{let aS=1;
for(;(aS<M.length);(aS=(aS + 1|0))){let ao=$at(M,(aS - 1|0));
let ap=$at(M,aS);
let ac=($at(ap,0)- $at(ao,0));
let bY=($at(ap,1)- $at(ao,1));
let ad=($at(ap,2)- $at(ao,2));
let gp=((ac*ac)+(ad*ad));
let s=Math.max(0,Math.min(1,(((($at(ab,0)- $at(ao,0))*ac)+(($at(ab,2)- $at(ao,2))*ad))/((gp===0)?1:gp))));
let bD=[($at(ao,0)+(ac*s)),($at(ao,1)+(bY*s)),($at(ao,2)+(ad*s))];
let gg=_54(bD,ab);
if((gg<cd)){($1=[bD,gg],(bQ=$1[0]),(cd=$1[1]));
}}
}
return bQ;
}
}
function _5b(M,ab){{return _54(_5a(M,ab),ab);
}
}
function _5c(fY,t,gc,eY,fQ,fZ,fP,gq){{if((t.place==="light")){return gq;
}if((t.at !=null)){return $at(t.at,gc);
}if((t.line !=null)){return _5a(t.line,fQ);
}if((t.paths !=null)){let ao=$at($at(t.paths,gc),0);
let ap=$at($at(t.paths,gc),1);
return [($at(ao,0)+(($at(ap,0)- $at(ao,0))*eY.along)),($at(ao,1)+(($at(ap,1)- $at(ao,1))*eY.along)),($at(ao,2)+(($at(ap,2)- $at(ao,2))*eY.along))];
}
if((fZ<0)){return null;
}let an=$at(fP.canopies,fZ);
if((t.place !=="rim")){return [($at(an,0)+(($at(fQ,0)- $at(an,0))*0.6)),$at(an,1),($at(an,2)+(($at(fQ,2)- $at(an,2))*0.6))];
}let cL=(Math.atan2(($at(fQ,2)- $at(an,2)),($at(fQ,0)- $at(an,0)))+(2.4*(_5g(fY.seed,BigInt(fZ),eY.k,9)- 0.5)));
return [($at(an,0)+(Math.cos(cL)*$at(an,3))),($at(fQ,1)- 1.4),($at(an,2)+(Math.sin(cL)*$at(an,3)))];
}
}
function _5d(fY,t,cr,gd,fQ,v){let $1;{let au;if(((t.scattered>0)&&($1=gd,($1 !=null&&((au=$1),true))))){let cL=(6.283185307179586*_5g(fY.seed,cr,au.k,9));
let gg=(t.scattered*(1 +(1.5*_5g(fY.seed,cr,au.k,11))));
return [($at(fQ,0)+(Math.sin(cL)*gg)),($at(fQ,1)+(gg*((0.9*_5g(fY.seed,cr,au.k,12))- 0.35))),($at(fQ,2)+(Math.cos(cL)*gg))];
}
return(((t.air==null)||(v.from==null))?fQ:[($at(fQ,0)+($at(v.from,0)*2)),($at(fQ,1)+($at(v.from,1)*2)),($at(fQ,2)+($at(v.from,2)*2))]);
}
}
function _5e(gr,gs){{if((gr==null)){return 1;
}let aI=(((gs % 24)+ 24)% 24);
{let aS=0;
for(;(aS<gr.length);(aS=(aS + 1|0))){let ao=$at(gr,aS);
let ap=$at(gr,$rem((aS + 1|0),gr.length));
let gn=((($at(ap,0)- $at(ao,0))+ 24)% 24);
let bS=(((aI - $at(ao,0))+ 24)% 24);
if((gn===0)){(gn=24);
}if((bS<=gn)){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*bS)/ gn));
}}
}
return 0;
}
}
function _5f(fY,aS,gc,bI,aa,v,gm=1){let $1,$2;{let t=$at(fY.sounds,aS);
let gt=[];
let cr=BigInt((Math.imul(aS,97)+ gc|0));
let aU=(($1=t.paths)==null?null:$at($1,gc));
let as_=((aU !=null)?(_54($at(aU,0),$at(aU,1))/ t.pace):((t.bout !=null)?$at(t.bout,0):0));
let fF=((as_>0)?(as_ +((t.rests>=0)?t.rests:$at(t.bout,1))):0);
let aG=(((_5e(t.hours,v.hour)*_4x(t,v))*(t.stirred?v.stirred:1))*gm);
let cx=(fY.clips.get(t.clip).takes.length>>1);
let gu=((t.pitch !=null)?$at(t.pitch,0):0.95);
let h=((t.pitch !=null)?$at(t.pitch,1):1.06);
{let au=$l($dl(Math.floor((bI / t.every)))- 1n);
for(;((Number(au)*t.every)<=aa);(au=$l(au + 1n))){let gv=(((Number(au)+(t.loose*_5g(fY.seed,cr,au,1)))*t.every)+ t.after);
if(((gv<bI)||(gv>aa))){continue;
}let f=0;
let gw=_5g(fY.seed,cr,au,2);
if((fF>0)){let gx=(gv +(fF*_5g(fY.seed,cr,0n,3)));
let gy=$dl(Math.floor((gx / fF)));
(f=((gx -(Number(gy)*fF))/ as_));
if((f>1)){continue;
}if((_5g(fY.seed,cr,gy,4)<0.5)){(f=(1 - f));
}(gw=_5g(fY.seed,cr,gy,5));
}
if((gw>=aG)){continue;
}gt.push(($2=new _11(),($2.spot=gc),($2.k=au),($2.start=gv),($2.along=f),($2.take=((cx>0)?(Math.imul(Number(BigInt.asIntN(32,(au&1n))),cx)+ $i(Math.floor((_5g(fY.seed,cr,au,6)*cx)))|0):0)),($2.pitch=(gu +((h - gu)*_5g(fY.seed,cr,au,7)))),($2.loud=(0.72 +(0.28*_5g(fY.seed,cr,au,8)))),$2));
}
}
return gt;
}
}
function _5g(aq,ao,ap,cN){{return _59(aq,Number(BigInt.asIntN(32,ao)),Number(BigInt.asIntN(32,ap)),cN);
}
}
function _5h(aB){{return((0.62 +(0.24*Math.sin(((aB*0.19)+(1.7*Math.sin((aB*0.037)))))))+(0.14*Math.sin(((aB*0.43)+ 2))));
}
}
function _5i(bC){{return Math.abs(bC);
}
}
function _5j(bY,ac){{return $f(Math.atan2(bY,ac));
}
}
function _5k(bC){{return $f(Math.ceil(bC));
}
}
function _5l(gz,gA,gB){{if((gz<gA)){(gz=gA);
}else{if((gz>gB)){(gz=gB);
}}return gz;
}
}
function _5m(gz,gA,gB){{if((gz<gA)){(gz=gA);
}else{if((gz>gB)){(gz=gB);
}}return gz;
}
}
function _5n(gz){{if((gz<0)){return 0;
}if((gz>1)){return 1;
}return gz;
}
}
function _5o(bC){{return $f(Math.cos(bC));
}
}
function _5p(gC,gD){let $1;{let gE=($1=$f(gD - gC),_5l($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((gE>180)){(gE=$f(gE - 360));
}return gE;
}
}
function _5q(gF){{return $f(Math.exp(gF));
}
}
function _5r(bC){{return $f(Math.floor(bC));
}
}
function _5s(bC){{return $i(Math.floor(bC));
}
}
function _5t(gz){{return((gz<=0.040449999272823334)?$f(gz / 12.920000076293945):$f(Math.pow($f($f(gz + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _5u(ao,ap,gz){{return((ao !==ap)?_5n($f($f(gz - ao)/ $f(ap - ao))):0);
}
}
function _5v(ao,ap,s){{return $f(ao + $f($f(ap - ao)*_5n(s)));
}
}
function _5w(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5x(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5y(ao,ap){{return((ao<ap)?ao:ap);
}
}
function _5z(gC,gD,gG){{return((Math.abs($f(gD - gC))<=gG)?gD:$f(gC + $f((($f(gD - gC)>=0)?1:(-1))*gG)));
}
}
function _60(bC,ab){{return $f(Math.pow(bC,ab));
}
}
function _61(s,dK){{return _5l($f(s - $f($f(Math.floor($f(s / dK)))*dK)),0,dK);
}
}
function _62(bC){{return $i($round(bC));
}
}
function _63(bC){{return((bC>=0)?1:(-1));
}
}
function _64(bC){{return $f(Math.sin(bC));
}
}
function _65(bC){{return $f(Math.sqrt(bC));
}
}
function _66(ac,bY,ad){{let gH=$f($f(ac*0.01745329238474369)*0.5);
let gI=$f($f(bY*0.01745329238474369)*0.5);
let gJ=$f($f(ad*0.01745329238474369)*0.5);
let gK=$f(Math.sin(gH));
let gL=$f(Math.cos(gH));
let gM=$f(Math.sin(gI));
let gN=$f(Math.cos(gI));
let gO=$f(Math.sin(gJ));
let gP=$f(Math.cos(gJ));
return new _14().$new($f($f($f(gN*gK)*gP)+ $f($f(gM*gL)*gO)),$f($f($f(gM*gL)*gP)- $f($f(gN*gK)*gO)),$f($f($f(gN*gL)*gO)- $f($f(gM*gK)*gP)),$f($f($f(gN*gL)*gP)+ $f($f(gM*gK)*gO)));
}
}
function _67(gQ,gR){{let ac=$f(gQ.x*2);
let bY=$f(gQ.y*2);
let ad=$f(gQ.z*2);
let gS=$f(gQ.x*ac);
let gT=$f(gQ.y*bY);
let gU=$f(gQ.z*ad);
let gV=$f(gQ.x*bY);
let gW=$f(gQ.x*ad);
let gX=$f(gQ.y*ad);
let gY=$f(gQ.w*ac);
let gZ=$f(gQ.w*bY);
let ha=$f(gQ.w*ad);
return new _16().$new_Single_Single_Single($f($f($f($f(1 - $f(gT + gU))*gR.x)+ $f($f(gV - ha)*gR.y))+ $f($f(gW + gZ)*gR.z)),$f($f($f($f(gV + ha)*gR.x)+ $f($f(1 - $f(gS + gU))*gR.y))+ $f($f(gX - gY)*gR.z)),$f($f($f($f(gW - gZ)*gR.x)+ $f($f(gX + gY)*gR.y))+ $f($f(1 - $f(gS + gT))*gR.z)));
}
}
function _68(hb,hc){{return $f($f(hb.x*hc.x)+ $f(hb.y*hc.y));
}
}
function _69(ao,ap,s){{(s=_5n(s));
return new _15().$new($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)));
}
}
function _6a(ao,cz){{return new _15().$new($f(ao.x*cz),$f(ao.y*cz));
}
}
function _6b(ao,ap){{return new _15().$new($f(ao.x + ap.x),$f(ao.y + ap.y));
}
}
function _6c(ao){{return new _15().$new((-ao.x),(-ao.y));
}
}
function _6d(ao,ap){{return new _15().$new($f(ao.x - ap.x),$f(ao.y - ap.y));
}
}
function _6e(ao,cz){{return new _15().$new($f(ao.x / cz),$f(ao.y / cz));
}
}
function _6f(){{return new _15().$new(0,0);
}
}
function _6g(hb,hc){{return $f($f($f(hb.x*hc.x)+ $f(hb.y*hc.y))+ $f(hb.z*hc.z));
}
}
function _6h(ao,ap,s){{(s=_5n(s));
return new _16().$new_Single_Single_Single($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)),$f(ao.z + $f($f(ap.z - ao.z)*s)));
}
}
function _6i(hd){{return $f(Math.sqrt($f($f($f(hd.x*hd.x)+ $f(hd.y*hd.y))+ $f(hd.z*hd.z))));
}
}
function _6j(gC,gD,he){{let ac=$f(gD.x - gC.x);
let bY=$f(gD.y - gC.y);
let ad=$f(gD.z - gC.z);
let cM=$f($f($f(ac*ac)+ $f(bY*bY))+ $f(ad*ad));
if(((cM===0)||((he>=0)&&(cM<=$f(he*he))))){return gD;
}let hf=$f(Math.sqrt(cM));
return new _16().$new_Single_Single_Single($f(gC.x + $f($f(ac / hf)*he)),$f(gC.y + $f($f(bY / hf)*he)),$f(gC.z + $f($f(ad / hf)*he)));
}
}
function _6k(gz){{let bZ=_6i(gz);
return((bZ>9.999999747378752E-06)?_6q(gz,bZ):_6t());
}
}
function _6l(){{return new _16().$new_Single_Single_Single(0,(-1),0);
}
}
function _6m(){{return new _16().$new_Single_Single_Single(0,0,1);
}
}
function _6n(ao,cz){{return new _16().$new_Single_Single_Single($f(ao.x*cz),$f(ao.y*cz),$f(ao.z*cz));
}
}
function _6o(ao,ap){{return new _16().$new_Single_Single_Single($f(ao.x + ap.x),$f(ao.y + ap.y),$f(ao.z + ap.z));
}
}
function _6p(ao,ap){{return new _16().$new_Single_Single_Single($f(ao.x - ap.x),$f(ao.y - ap.y),$f(ao.z - ap.z));
}
}
function _6q(ao,cz){{return new _16().$new_Single_Single_Single($f(ao.x / cz),$f(ao.y / cz),$f(ao.z / cz));
}
}
function _6r(hb,hc){{let hg=$f(hb.x - hc.x);
let hh=$f(hb.y - hc.y);
let hi=$f(hb.z - hc.z);
return($f($f($f(hg*hg)+ $f(hh*hh))+ $f(hi*hi))<9.999999439624929E-11);
}
}
function _6s(){{return new _16().$new_Single_Single_Single(0,1,0);
}
}
function _6t(){{return new _16().$new_Single_Single_Single(0,0,0);
}
}
function _6u(f,hj){{let fT=0;
let fU=(f.length - 1|0);
{while((((fU - fT|0)>1))){let hk=((fT + fU|0)/ 2|0);
if(($at(f,hk)<=hj)){(fT=hk);
}else{(fU=hk);
}}
}
let dk=$f($at(f,fU)- $at(f,fT));
return [fT,((dk>9.999999747378752E-06)?$f($f(hj - $at(f,fT))/ dk):0)];
}
}
function _6v(fQ,bI,hl){let $1,$2,$3,$4,$5,$6;{let gu=0;
let h=0;
let gp=0;
for(let hm of _7k){{let hn=Math.cos(hm);
(gu=(gu +(hn*($1=_6w(fQ,_70(bI,hm,0.05999999865889549),45,hl),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(hn*($3=_6w(fQ,_70(bI,hm,0.5),45,hl),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(gp=(gp + hn));
}
}
let gb=(((gu*0.6200000047683716)+(h*0.3799999952316284))/ gp);
let cK=_6w(fQ,_70(bI,3.141592653589793,0.05999999865889549),9,hl);
let ho=((Math.sqrt((_6z(fQ,bI,1.5707963267948966,hl)*_6z(fQ,bI,(-1.5707963267948966),hl)))*gb)*($5=Math.max(0,Math.min(1,cK)),(($5*$5)*(3 -(2*$5)))));
let q=_6x(fQ,_70(bI,0,0),hl);
let aE=q;
{let au=1;
for(;(au<4);(au=(au + 1|0))){(aE=(aE + _6x(fQ,_70(bI,((au*0.5)*3.141592653589793),0),hl)));
}}
return($6=new _17(),($6.open=gb),($6.squeezed=ho),($6.over=(aE / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*gb))*(1 +(0.75*ho)))*(1 +((0.3499999940395355*q)*gb)))*(1 -((0.5*(1 - cK))*gb)))),$6);
}
}
function _6w(fQ,cL,aH,hl){{return(Math.min(aH,hl(fQ,cL,aH))/ aH);
}
}
function _6x(fQ,cL,hl){let $1,$2;{if((hl(fQ,cL,3)<3)){return 0;
}let bA=[($at(fQ,0)+($at(cL,0)*3)),($at(fQ,1)+($at(cL,1)*3)),($at(fQ,2)+($at(cL,2)*3))];
return($1=_6w(bA,[0,(-1),0],40,hl),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _6y(ca){{let an=Math.max(0,Math.min(1,ca));
return((an*an)*(3 -(2*an)));
}
}
function _6z(fQ,bI,hm,hl){let $1;{let hp=0;
for(let gg of _7l){{(hp=(hp +(1 - _6w(fQ,_70(bI,(hm + gg),0),24,hl))));
}}
return($1=Math.max(0,Math.min(1,((hp / _7l.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _70(bI,hm,af){{let t=Math.sin(hm);
let an=Math.cos(hm);
let ar=Math.cos(af);
return [((($at(bI,0)*an)+($at(bI,2)*t))*ar),Math.sin(af),((($at(bI,2)*an)-($at(bI,0)*t))*ar)];
}
}
function _71(ao,ap){{return $f($f(((ao>ap)?ao:ap)+ 0.05000000074505806)/ $f(((ao<ap)?ao:ap)+ 0.05000000074505806));
}
}
function _72(M,p){let $1,$2,$3,$4,$5;{let hq=new _19();
let aO=M.words;
let hr=M.wide;
let hs=M.space;
let dZ=(-hs);
for(let ht of hr){{(dZ=$f(dZ + $f(ht + hs)));
}}
let ac=0;
let hu=(-1);
let dy=0;
let fN=0;
let hv=0;
let hw=0;
{let aS=0;
for(;(aS<aO.length);(aS=(aS + 1|0))){let hx=((aS>0)&&_75($at(aO,(aS - 1|0))));
if(hx){(fN=(fN + 1|0));
}if((((hu<0)||($f($f(ac + hs)+ $at(hr,aS))>p))||((hx&&(ac>$f(p*0.44999998807907104)))&&(dZ>$f(p*0.30000001192092896))))){if(((hu>=0)&&hx)){(hv=(hv + 1|0));
}(hu=(hu + 1|0));
hq.rows.push(0);
(ac=(-hs));
(hw=0);
}
(ac=$f(ac + hs));
let hy=((_22($at(aO,aS))>0)?dy:($1=(dy - 1|0),((0>$1)?0:$1)));
hq.parts.push(($2=new _1c(),($2.row=hu),($2.word=hy),($2.from=ac),($2.to=$f(ac + $at(hr,aS))),$2));
if((M.advance==null)){(ac=$f(ac + $at(hr,aS)));
}else{for(let an of $chars($at(aO,aS))){{hq.letters.push(($3=new _1a(),($3.c=an),($3.x=ac),($3.row=hu),($3.word=hy),($3.part=aS),$3));
(ac=$f(ac + M.advance(an)));
}
}
}$put(hq.rows,hu,ac);
(dZ=$f(dZ - $f($at(hr,aS)+ hs)));
(hw=(hw + 1|0));
if((_22($at(aO,aS))>0)){(dy=(dy + 1|0));
}}
}
(hq.lines=hq.rows.length);
for(let bB of hq.rows){{(hq.wide=($4=hq.wide,(($4>bB)?$4:bB)));
}}
if((hq.lines>1)){(hq.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(hq.rows,1,$at)/ hq.wide)),((0>$5)?0:$5))+((hw<2)?0.30000001192092896:0))+(((fN>0)&&(hv===0))?0.25:0)));
}return hq;
}
}
function _73(hj,cD,bE){let $1;{let au=$at(_7m,_5m(bE,0,(_7m.length - 1|0)));
return _5l($f($f(0.05999999865889549*au)/ $f($f(2*((hj>0.10000000149011612)?hj:0.10000000149011612))*cD)),($1=$f(0.026000000536441803*au),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _74(hz,hA){let $1;{return($1=$f($f($f(hz + 0.05000000074505806)/ $at(_7n,_5m(hA,0,(_7n.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _75(dy){let $1;{return($1=$back(dy,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _76(de,u){{return $f($f(u + $f($f(_7b(de))*0.3333333432674408))+ 1);
}
}
function _77(an){{return $f($f($f(0.2125999927520752*an.linear.r)+ $f(0.7152000069618225*an.linear.g))+ $f(0.0722000002861023*an.linear.b));
}
}
function _78(do_,hB){let $1;{let ht=($1=new _1b(),($1.words=do_.split($char(32)).filter((v)=>v)),($1.space=$f(hB(32)*1.100000023841858)),($1.advance=hB),$1);
(ht.wide=$made(ht.words.length,()=>0));
{let aS=0;
for(;(aS<ht.words.length);(aS=(aS + 1|0))){for(let an of $chars($at(ht.words,aS))){{$put(ht.wide,aS,$f($at(ht.wide,aS)+ hB(an)));
}}
}}
return ht;
}
}
function _79(M,aH){let $1,$2,$3;{const ga=(p)=>{{let ap=_72(M,p);
if(((ap.wide<=$f(((aH>hC)?aH:hC)+ 9.999999747378752E-05))&&!aO.some((v)=>((cb)=>{{return((cb.lines===ap.lines)&&(Math.abs($f(cb.wide - ap.wide))<0.0010000000474974513));
}
})(v)))){aO.push(ap);
}return;
}
};
let aO=[];
let hC=0;
let gp=_72(M,1000000).wide;
for(let ht of M.wide){{(hC=((hC>ht)?hC:ht));
}}
for(let Z of _7o){{let eq=($1=((Z<aH)?Z:aH),((hC>$1)?hC:$1));
ga($f(eq + 0.0010000000474974513));
ga($f(($3=($2=$f($f(gp / $f(Math.ceil($f(gp / eq))))*1.1200000047683716),((eq<$2)?eq:$2)),((hC>$3)?hC:$3))+ 0.0010000000474974513));
}
}
return aO;
}
}
function _7a(de,aH,hB){{return _79(_78(de,hB),aH);
}
}
function _7b(de){{let di=0;
{let aS=0;
for(;(aS<de.length);(aS=(aS + 1|0))){if((($code(de,aS)!==32)&&((aS===0)||($code(de,(aS - 1|0))===32)))){(di=(di + 1|0));
}}}
return di;
}
}
function _7c(ao,cg){{let t=0;
for(let ap of cg){{if(((Math.abs($f(ao.x - ap.x))<$f($f(ao.w + ap.w)- 9.999999974752427E-07))&&(Math.abs($f(ao.y - ap.y))<$f($f(ao.h + ap.h)- 9.999999974752427E-07)))){(t=$f(t + $f($f(ao.Over(ap)*ap.much)+ 9.999999974752427E-07)));
}}}
return t;
}
}
function _7d(ao,bv,ap,cy){let $1,$2,$3,$4,$5;{return(($f(ao - bv)>=$f($f(ap + cy)- 9.999999747378752E-06))?($1=new _1e(),($1.s=1),($1.gap=($2=$f($f($f(ao - bv)- ap)- cy),((0>$2)?0:$2))),$1):(($f(ao + bv)<=$f($f(ap - cy)+ 9.999999747378752E-06))?($3=new _1e(),($3.s=(-1)),($3.gap=($4=$f($f($f(ap - cy)- ao)- bv),((0>$4)?0:$4))),$3):($5=new _1e(),($5.gap=$f($f(ao - ap)/ cy)),$5)));
}
}
let _7e=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let _7f=new _b();
let $1;let Murmur_smallWords=($1=new $Set(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _7g=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _7h=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _7i=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _7j=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _7k=[(-0.7),(-0.35),0,0.35,0.7];
let _7l=[(-0.3),0,0.3];
let _7m=[1,1.2000000476837158,1.4500000476837158,1.75];
let _7n=[10.5,13,17];
let _7o=[5,6.5,8,9.5,11,13,15,17.5,20];
let _7p=new _15().$new(0.10000000149011612,0.12999999523162842);
let _7q=new _15().$new(0.12999999523162842,0.17000000178813934);
let _7r=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_22,Beats:_1x,Seconds:_1z};
export const TownHearing$={Most:12,Salted:97,GreyFrom:12,GreyTo:38,Luck:_59,ShareAt:_5e,Along:_4s,InTheGrey:_58,Fall:_53,Cutoff:_4z,CapOver:_4v,OffLine:_5b,WindAt:_5h,Strokes:_5f,Heard:_57};
export const WindByShape$={Lee:45,At:_6v};
export const TownShape_Room$={make:(...a)=>new _w().$new(...a),fresh:()=>new _w()};
export const SittingAsks$={fresh:()=>new _q()};
export const SitTogether$={make:(...a)=>new _p().$new(...a),fresh:()=>new _p()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _i()};
export const SitAsked$={fresh:()=>new _n()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_4l,Roused:_4m,Asks:_4k,Told:_4n};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _7m;},get Contrast(){return _7n;},Several_String_Single_FuncOfCharSingle:_7a,Several_Line_Single:_79,Lasts:_76,CapitalAt:_73,LightOf:_77,Against:_71,Darkest:_74};
export const WordsLaid_Line$={fresh:()=>new _1b()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _7p;},get Skull(){return _7q;},fresh:()=>new _1d()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _1f().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _1f()};
export const PersonTurns$={Soft:_3b};
export const FaceNear$={fresh:()=>new _9()};
export const SolidWalk$={FaceKept:_4q,fresh:()=>new _r()};
export const WalkedLine$={At:_6u};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1k,GivesTo:_1j};
export const Color$={fresh:()=>new _13()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _16().$new_Single_Single_Single(...a),fresh:()=>new _16()};
export const RopeRound$={fresh:()=>new _m()};
export const RopeHolder$={fresh:()=>new _l()};
export const RidgeGust$={fresh:()=>new _j()};
export const RopeBridge$={make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const BridgeCrew$={fresh:()=>new _3()};
export const OneBody$={Numbers:_25,Ladders:_23};
export const LadderWalk$={fresh:()=>new _e()};
export const ClimbLine$={FeetOut:0.20000000298023224,make_Vector3_Vector3_Vector3_Single_Vector3_Vector3:(...a)=>new _8().$new_Vector3_Vector3_Vector3_Single_Vector3_Vector3(...a),fresh:()=>new _8()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_38,Goes:_32,Moves:_35,Leaps:_34,Falls:_30,Lands:_33,Gives:_31,Eyes:_2z};
export const OwnWalk_Seen$={fresh:()=>new _h()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2u,Sinks:_2x,RoofAt:_2v,Settles:_2w,Eases:_2t,Dry:_2s};
export const OwnFall$={Pushed:_2i,Staggers:_2j,Lies:_2h};
export const KnockedDown$={fresh:()=>new _c()};
export const OwnRest$={StandsUp:_2q,Rises:_2o,Looks:_2m,Settles:_2p,Takes:_2r,Lowers:_2n};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_3k,Pace:_3j,EdgeAt:_3f,CanLie:_3e};
export const SailorSums$={Afloat:_40};
export const OwnHang$={Step:_2k};
export const OwnDeck$={Walks:_2a,Slides:_28,Keeps:_27};
export const OwnDive$={DeepEnough:_2c,OffLand:_2g,Begins:_2b,Falls:_2d,Glides:_2e};
export const TownStride$={Slope:55,make:(...a)=>new _10().$new(...a),fresh:()=>new _10()};
export const Vector2$={fresh:()=>new _15()};
export const CityMurmur$={fresh:()=>new _7()};
export const TownNow$={fresh:()=>new _u()};
export const TownShape$={fresh:()=>new _v()};
export const TownSounds$={fresh:()=>new _x()};
export const TownSounds_Clip$={fresh:()=>new _y()};
export const TownSounds_Sound$={fresh:()=>new _z()};
