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
constructor(){this.diveKeepsLook=1;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.floatsUpBy=0.699999988079071;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.02500000037252903;this.headBobsRound=1;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0.15000000596046448;this.jumpHangs=0.7799999713897705;this.jumpHigh=0.949999988079071;this.jumpLateBy=0.15000000596046448;this.keepsToGround=0.20000000298023224;this.ladderDownTimesAsFast=1.25;this.ladderPullsAtEachRung=0.3499999940395355;this.ladderUp=1.100000023841858;this.ladderUpLaden=0.6000000238418579;this.landingDips=0.4000000059604645;this.liesBackIn=0.20000000298023224;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.800000011920929;this.runTimesAsFast=2.0999999046325684;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0.30000001192092896;this.steersInAir=4;this.stepLong=0.550000011920929;this.stepLongerByPace=0.25;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.11999999731779099;this.stopsIn=0.20000000298023224;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0.30000001192092896;this.walkPace=2.5999999046325684;this.waterEasesIn=0.18000000715255737;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveKeepsLook=0;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.floatsUpBy=0.30000001192092896;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.landingDips=0;this.liesBackIn=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepLong=0;this.stepLongerByPace=0;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsDownAgainst=0.30000001192092896;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterEasesIn=0;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _13();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _13();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _13();this.floatAt=0;this.fly=new _13();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _13();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _13();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _13();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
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
}let l=((i&&(e>9.999999747378752E-05))?_5h($f($f(g - b.side)/ e),(-2),2):0);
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
constructor(){this.before=new _13();this.faces=new _13();this.foot=new _13();this.head=new _13();this.past=new _13();this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _6l(this.head,this.foot).normalized;
}
}
$new(m,n,o,p,q,r){{(this.foot=m);
(this.head=n);
(this.faces=new _13().$new_Single_Single_Single(o.x,0,o.z).normalized);
(this.wide=p);
(this.before=q);
(this.past=r);
}
return this;}
FeetAt(s){{return _6l(this.On(s),_6j(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_6l(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1;{return _6k(this.foot,_6j(this.Along,_5h(s,0,($1=_6l(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
}
}
}
class _9{
constructor(){this.at=new _13();this.bank=0;this.climb=0;this.end=0;this.fast=0;this.foot=0;this.heading=0;this.lent=false;this.load=0;this.sinks=0;this.slip=0;this.stage=0;this.steep=0;this.steps=0;}
Carried(t){let $1,$2,$3;{return _5j($f($f($f($f($f($f(1.225000023841858*$f(Math.exp($f((-((0>t)?0:t))/ 9300))))*this.fast)*this.fast)*17)*($1=this.steep,($2=$f(0.06199999898672104*$f($1 -(-3))),$f($2 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$1)*0.01745329238474369))))- $2)*_5j(($3=_5j($f($f($1 - 15)/ $f(23 - 15))),$f($f($3*$3)*$f(3 - $f(2*$3))))))))))/ $f($f(2*$f(this.load + 24))*9.8100004196167)));
}
}
$new(u,v){{(this.at=u.$copy());
(this.heading=v);
(this.steep=10);
(this.load=74);
(this.lent=true);
}
return this;}
get DropsRun(){{return $f($f(this.slip*3.4000000953674316)/ 9.8100004196167);
}
}
Ends(w){{(this.stage=3);
(this.end=w);
(this.fast=0);
(this.lent=(w===1));
}
}
Flies(e,x,y,z,A,B,C,D,E,t){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19;{let F=((A>=2)?1:0.4000000059604645);
(this.steep=$f(this.steep + $f($f(($1=$f(x*((A>=2)?1:0.6000000238418579)),(($1>=0)?($2=_5j($1),$f(10 + $f($f(3.5 - 10)*_5j($2)))):($3=_5j((-$1)),$f(10 + $f($f(26 - 10)*_5j($3))))))- this.steep)*$f(1 - $f(Math.exp($f((-e)/ 0.44999998807907104)))))));
let G=$f($f($f($f($f(0.5*$f(1.225000023841858*$f(Math.exp($f((-((0>t)?0:t))/ 9300)))))*this.fast)*this.fast)*17)/ $f(this.load + 24));
let H=$f(G*($4=this.steep,($5=$f(0.06199999898672104*$f($4 -(-3))),$f($5 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$4)*0.01745329238474369))))- $5)*_5j(($6=_5j($f($f($4 - 15)/ $f(23 - 15))),$f($f($6*$6)*$f(3 - $f(2*$6))))))))));
let I=$f(G*($7=this.steep,$10=($8=$f(0.06199999898672104*$f($7 -(-3))),$f($8 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*$7)*0.01745329238474369))))- $8)*_5j(($9=_5j($f($f($7 - 15)/ $f(23 - 15))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$11=$f(Math.sin($f($7*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$10)*$10)*($13=$f(($12=$f($f(E + 1.5)+ 0.8999999761581421),((0>$12)?0:$12))/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$13))/ $f(1.0499999523162842 + $f(7.400000095367432*$13))))))))+ $f(($14=_5j($f($f($7 - 15)/ $f(23 - 15))),$f($f($14*$14)*$f(3 - $f(2*$14))))*$f($f($f(1.149999976158142*$11)*$11)+ 0.10000000149011612)))));
let J=_5h($f(0.44999998807907104 + $f(0.054999999701976776*this.fast)),0.44999998807907104,1.2999999523162842);
let K=$f(_5h($f(y + $f(0.11999999731779099*z)),(-1),1)*F);
if((A===1)){(K=$f(K - 0.14000000059604645));
}let L=$f($f($f(0.41999998688697815*K)*J)*$f(1 - $f(0.6000000238418579*($15=_5j($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($15*$15)*$f(3 - $f(2*$15)))))));
let M=_5j($f($f(0.8500000238418579 - Math.abs(this.bank))/ 0.30000001192092896));
if(($f(L*this.bank)>0)){(L=$f(L*M));
}let N=$f(1 - _5j($f(Math.abs(y)/ 0.25)));
let O=($16=$f(0.07500000298023224*_5j($f($f(0.3199999928474426 - Math.abs(this.bank))/ 0.15000000596046448))),$17=$f((-0.550000011920929)*N),$f($16 + $f($f($17 - $16)*_5j(D))));
(this.bank=_5h($f(this.bank + $f($f($f(L + $f(O*this.bank))+ C)*e)),(-0.8500000238418579),0.8500000238418579));
(this.slip=$f(this.slip + $f($f($f(0.3199999928474426*$f(Math.sin(this.bank)))- this.slip)*$f(1 - $f(Math.exp($f((-e)/ 1.100000023841858)))))));
let P=($18=this.fast,(($18>3)?$18:3));
(this.fast=_5h($f(this.fast - $f($f(I + $f(9.8100004196167*$f(Math.sin(this.climb))))*e)),1,32));
(this.climb=_5h($f(this.climb + $f($f($f($f(H*$f(Math.cos(this.bank)))- $f(9.8100004196167*$f(Math.cos(this.climb))))/ P)*e)),(-1.350000023841858),0.8999999761581421));
(this.heading=$f(this.heading + $f($f($f(H*$f(Math.sin(this.bank)))/ $f(P*($19=$f(Math.cos(this.climb)),((0.30000001192092896>$19)?0.30000001192092896:$19))))*e)));
let Q=_6k(_6j(this.Way,this.fast),B);
(this.sinks=(-Q.y));
(this.at=_6k(this.at,_6j(Q,e)));
}
}
get Flutters(){let $1,$2;{return((this.stage===1)?_5j($f(($1=_5j($f($f(this.steep - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))))+ $f(0.6000000238418579*($2=_5j($f($f(this.fast - 13)/ $f(20 - 13))),$f($f($2*$2)*$f(3 - $f(2*$2))))))):0);
}
}
Meets(e,R,S,T,B){let $1;{if((this.stage===2)){(this.fast=($1=$f(this.fast - $f(3*e)),((0>$1)?0:$1)));
(this.bank=$f(this.bank*$f(Math.exp($f((-e)*3)))));
(this.climb=0);
let U=_6k(_6j(this.Way,this.fast),new _13().$new_Single_Single_Single(B.x,0,B.z));
(this.at=_6k(this.at,_6j(U,e)));
(this.at.y=$f($f(R + 1.5)- 0.11999999731779099));
(this.steps=$f(this.steps + $f($f($f(Math.sqrt($f($f($f(U.x*U.x)+ $f(U.y*U.y))+ $f(U.z*U.z))))*e)/ 0.8999999761581421)));
if((new _12().$new(U.x,U.z).magnitude<4.199999809265137)){this.Ends(2);
}return;
}
if(((this.stage !==1)||($f(this.at.y - 1.5)>R))){return;
}(this.at.y=$f(R + 1.5));
let E=this.OverGround(B);
if(T){this.Ends(4);
}else{if((((this.sinks>1.899999976158142)||(Math.abs(this.bank)>0.5))||(S?(E>13.5):(E>11)))){this.Ends((S?3:4));
}else{if(S){(this.stage=2);
}else{this.Ends(1);
}}}}
}
OverGround(B){{let Q=_6k(_6j(this.Way,this.fast),B);
return $f(Math.sqrt($f($f(Q.x*Q.x)+ $f(Q.z*Q.z))));
}
}
get RibbonTo(){{return(-this.slip);
}
}
Runs(e,V,g,W,X,B,t){let $1;{let Y=(-$f($f(B.x*$f(Math.sin(this.heading)))+ $f(B.z*$f(Math.cos(this.heading)))));
(this.foot=$f(this.foot + _5h($f($f(V*6.400000095367432)- this.foot),$f((-9)*e),$f(4.199999809265137*e))));
(this.at=_6k(this.at,_6j(new _13().$new_Single_Single_Single($f($f($f(Math.sin(this.heading))*this.foot)+ $f($f(Math.cos(this.heading))*g)),0,$f($f($f(Math.cos(this.heading))*this.foot)- $f($f(Math.sin(this.heading))*g))),e)));
(this.steps=$f(this.steps + $f($f(Math.abs(this.foot)*e)/ 0.800000011920929)));
(this.fast=($1=$f(this.foot + Y),((0>$1)?0:$1)));
(this.climb=0);
(this.steep=10);
(this.at.y=$f(W + 1.5));
if(X){return;
}(this.stage=1);
}
}
get Way(){{return new _13().$new_Single_Single_Single($f($f(Math.sin(this.heading))*$f(Math.cos(this.climb))),$f(Math.sin(this.climb)),$f($f(Math.cos(this.heading))*$f(Math.cos(this.climb))));
}
}
}
class _a{
constructor(){this.at=new _13();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _a();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _b{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _c{
constructor(){this.ComesTo=30;this.Down=false;this.DownFor=0;this.Helped=0;}
Knock(){{return this.Knock_Single(30);
}
}
Knock_Single(Z){{if(this.Down){(this.ComesTo=Math.max(this.ComesTo,$f(this.DownFor + Z)));
return false;
}
(this.Down=true);
(this.DownFor=(this.Helped=0));
(this.ComesTo=Z);
return true;
}
}
Next(aa,ab,ac,ad,ae,af,ag){let $1;{return($1=_3i(aa,ab,ac,ad,ae,af,ag),(this.Down?3:$1));
}
}
Pose(ah){{return(this.Down?3:ah);
}
}
Step_Single_Boolean_Boolean(e,ai,aj){{return this.Step_Single_Boolean_Boolean_Boolean(e,ai,aj,false);
}
}
Step_Single_Boolean_Boolean_Boolean(e,ai,aj,ak){{if(!this.Down){return 0;
}if((aj&&!ak)){return this.Up(4);
}(this.DownFor=$f(this.DownFor + e));
(this.Helped=((ai&&!aj)?$f(this.Helped + e):0));
if((this.Helped>=1.999899983406067)){return this.Up(2);
}if((this.DownFor>=$f(this.ComesTo - 9.999999747378752E-05))){return this.Up(3);
}return 1;
}
}
Up(w){{(this.Down=false);
return w;
}
}
}
class _d{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _e{
constructor(){this.At=0;this.Climbing=false;this.On=new _8();this.cameOffTheFloor=false;this.pace=new _d();this.since=0.3499999940395355;}
Climbs(al,am,an,ao,e){let $1,$2,$3,$4,$5,$6;{if(!this.Climbing){return 0;
}if((ao||!(an<2))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(Math.abs(al)>=0.10000000149011612)));
let Q=(this.cameOffTheFloor?(-Math.abs(al)):((Math.abs(al)<0.10000000149011612)?0:((am>32)?(-al):al)));
(this.At=$f(this.At + $f($f(Q*_1w(this.pace,Q,(an>0),this.At))*e)));
if(((Q>0)&&(this.At>=($1=this.On,($2=_6l($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((Q<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($3=this.On,($4=_6l($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))*0.5)))))){return this.Off(2);
}(this.At=_5h(this.At,0,($5=this.On,($6=_6l($5.head,$5.foot),$f(Math.sqrt($f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(w){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_5h(this.At,0,($1=this.On,($2=_6l($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return w;
}
}
Onto(w){let $1;{return($1=w,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(ap,u,aq){let $1;{(this.On=ap);
(this.At=_5h(u,0,($1=_6l(ap.head,ap.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
(this.cameOffTheFloor=aq);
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
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _13();this.laden=false;this.pushed=new _13();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _h();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _i{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(ar,as_,at,au,av,aw,ax,ay,az,aA){let $1;{let aB=_39(ar,as_,at,au,ax,aA);
(aw=((0>aw)?0:aw));
if((aB<=1)){if((this.Pace>1)){(this.Stopped=(((au>0)&&(as_>=ar))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(av !==0))){if(!this.Held){(this.Stopped=av);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(aB - 1)*aw)/ 3)),((aB<$1)?aB:$1)));
}}let aC=(ay +(this.Pace*aw));
if(((this.Pace>1)&&(aC>=az))){(aC=az);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(aC - ay));
return aC;
}
}
}
class _j{
constructor(){this.a=new _13();this.across=new _12();this.at=$made(6,()=>0);this.b=new _13();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _12();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5j($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _5h(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(aD,f,g){{let aE=$f(aD.x - this.a.x);
let aF=$f(aD.z - this.a.z);
(f.v=$f($f(aE*this.way.x)+ $f(aF*this.way.y)));
(g.v=$f($f(aE*this.across.x)+ $f(aF*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let aG=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(aG.x - this.a.x)*this.across.x)+ $f($f(aG.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(aD.y - aG.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,aH){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,aH);
}
}
Place_BridgePose_Single_Single_Single(aI,f,g,aH){let $1;{let aJ=_5j($f(f / this.length));
let aK=$f(Math.sin($f(3.1415927410125732*aJ)));
let aL=$f(Math.sin($f(6.2831854820251465*aJ)));
let aM=$f(Math.sin($f(9.42477798461914*aJ)));
let aN=$f($f(aI.swing1*aK)+ $f(aI.swing2*aL));
let aO=$f($f(aI.twist*aK)- $f(0.2199999988079071*aN));
let aP=$f(Math.cos(aO));
let aQ=$f(Math.sin(aO));
let l=$f($f($f(g*aP)- $f(aH*aQ))+ aN);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_5j(aJ))))- $f($f(6.800000190734863*aJ)*$f(1 - aJ)))+ $f(aI.give1*aK))+ $f(aI.give2*aL))+ $f(aI.give3*aM))+ $f($f(0.18000000715255737*aN)*aN))+ $f(g*aQ))+ $f(aH*aP));
return new _13().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _6(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(aR,aS,aT){let $1;{(this.a=aR);
(this.b=aS);
let aU=new _12().$new($f(aS.x - aR.x),$f(aS.z - aR.z));
(this.length=aU.magnitude);
(this.way=_6a(aU,this.length));
(this.across=new _12().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1t(1,2,3,(aT + 141|0))))),$i($round($1))));
}
return this;}
Step(aa,U,aV){{{let aW=0;
for(;(aW<6);(aW=(aW + 1|0))){$put(this.push,aW,0);
}}
let Z=$f($lf($ldiv(aa,216000n,true))*0.01666666753590107);
let aX=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(Z*0.4099999964237213))))*$f(Math.sin($f($f(Z*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*aV)*aX)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(Z*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*aV)*$f(Math.sin($f($f(Z*1.1299999952316284)+ 2)))));
{let aW=0;
for(;(aW<U.length);(aW=(aW + 1|0))){let aY=$at(U,aW);
let aJ=_5j($f(aY.along / this.length));
let aK=$f(Math.sin($f(3.1415927410125732*aJ)));
let aL=$f(Math.sin($f(6.2831854820251465*aJ)));
let aM=$f(Math.sin($f(9.42477798461914*aJ)));
let aZ=$f(0.20000000298023224*(aY.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_7a,0)*$at(_7a,0))*aZ)*aK)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_7a,1)*$at(_7a,1))*aZ)*0.4000000059604645)*aL)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_7a,2)*$at(_7a,2))*aZ)*0.20000000298023224)*aM)));
let ba=$f(Math.sin($f($f(3.1415927410125732*aY.along)/ 0.7200000286102295)));
let y=_5h($f(aY.side / 0.41999998688697815),(-1),1);
let bb=$f($f($f($f(1*y)*0.3499999940395355)+ $f(0.5*aY.sideways))+ $f(0.25*ba));
$put(this.push,3,$f($at(this.push,3)+ $f(bb*aK)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(bb*0.699999988079071)*aL)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*y)+ $f(0.25*ba))*aK)));
}
}
if((U.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_7a,5))*$at(_7a,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((U.length - 2|0)))*0.699999988079071)));
}{let aW=0;
for(;(aW<6);(aW=(aW + 1|0))){$put(this.going,aW,$f($at(this.going,aW)+ $f($f($f($at(this.push,aW)- $f($f($at(_7a,aW)*$at(_7a,aW))*$at(this.at,aW)))- $f($f($f(2*$at(_7b,aW))*$at(_7a,aW))*$at(this.going,aW)))*0.01666666753590107)));
$put(this.at,aW,_5h($f($at(this.at,aW)+ $f($at(this.going,aW)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5j($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(bc,U,aV){{let aa=_3l(bc);
if((((this.tick===(-9223372036854775808n))||($l(aa - this.tick)>240n))||(aa<$l(this.tick - 240n)))){(this.tick=$l(aa - 240n));
}{for(;(this.tick<aa);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,U,aV);
}}
}
}
}
class _k{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(ab){{if(((!ab||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(bd){{{let be=(this.asked.length - 1|0);
for(;(be>=0);(be=(be - 1|0))){if(($at(this.asked,be)===bd)){$removeAt(this.asked,be);
}}}
}
}
KnowsAll(){{for(let bd of this.sat){{if(!this.asked.includes(bd)){this.asked.push(bd);
}}}
}
}
Shows(ap,bf,Z){{(this.Now=ap);
(this.About=bf);
(this.left=Z);
}
}
Sits(bg,aH){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((bg>=0)){this.Shows(3,bg,4);
}else{if(((aH===0)&&(this.Now===2))){(this.left=0);
}else{if((((aH>0)&&(aH !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(bh,bi,bj){{if(((((this.Now===1)&&(bh||!_4h(bj,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((bh||(bi<0))||(this.sinceAsked<60))){return;
}this.Shows(1,bi,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(bk,bh,bj,aw){let $1,$2,$3,$4;{(aw=((0>aw)?0:aw));
(this.sinceAsked=$f(this.sinceAsked + aw));
let bg=(-1);
let bi=(-1);
let aH=0;
{let be=(this.sat.length - 1|0);
for(;(be>=0);(be=(be - 1|0))){if(!_4h(bj,$at(this.sat,be))){if(_4i(bj,$at(this.sat,be))){(bg=$at(this.sat,be));
}this.Forgets($at(this.sat,be));
$removeAt(this.sat,be);
}
}}
for(let bl of bj){{if(!bl.asks){(aH=(aH +(bl.told?101:100)|0));
continue;
}
if(!this.sat.includes(bl.id)){this.sat.push(bl.id);
}if(((bi<0)&&!this.asked.includes(bl.id))){(bi=bl.id);
}}
}
if(bk){this.Sits(bg,aH);
}else{this.Stands(bh,bi,bj);
}(this.Told=((!bk&&(this.sat.length>0))&&(bi<0)));
(this.upWas=(bk?aH:0));
(this.left=($1=$f(this.left - aw),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(aw / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(bm,aw){let $1;{(this.holds=(bm?($1=$f(this.holds - aw),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _l{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _l();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _m{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(ar,bn,au,aw){{let bo=((ar>0)&&(bn>=ar));
if((bo&&!this.Everybody)){(this.AtSea=(au>0));
}if(!bo){(this.AtSea=false);
}(this.SatFor=(bo?$f(this.SatFor +((0>aw)?0:aw)):0));
(this.Everybody=bo);
}
}
$new(){this.$new_Hurry_PassingTime(new _b(),new _i());
{}
return this;}
$new_Hurry_PassingTime(bp,bq){{(this.hurry=bp);
(this.passing=bq);
}
return this;}
StepAshore(ar,bn,at,au,av,aw,ax,ay,az){{return this.passing.Step(ar,((this.AtSea||(this.hurry.Times>1))?0:bn),at,au,av,aw,ax,ay,az,$f(4 + $f($f(8 - 4)*_5j($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _n{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(br,bs,bt,bu,aw){let $1,$2,$3;{(aw=((0>aw)?0:aw));
let bv=(this.answered>0);
(this.answered=($1=$f(this.answered - aw),((0>$1)?0:$1)));
if(!br){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let bw=((!this.sat||(($2=_5l(this.yaw,bt),Math.abs($2))>8))||(Math.abs($f(this.pitch - bu))>8));
if(bw){(this.yaw=bt);
(this.pitch=bu);
}
(this.sat=true);
if(this.Roused){return false;
}if(bv){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + aw));
if((((!bw||bs)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((bw&&!bs)?0:$f(this.Still + aw)));
if((this.Still<(bs?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _o{
constructor(){this.before=new _13();this.stand=new $Table();this.stepped=false;this.wished=new _13();}
Given(bx){let $1,$2,$3;{let by;let bz=0;
if(($2=this.stand.read(bx,($1={v:null}),null),(by=$1.v),$2)){{let be=0;
for(;(be<by.at.length);(be=(be + 1|0))){(bz=($3=$at(by.room,be).given,((bz>$3)?bz:$3)));
}}
}return bz;
}
}
Stand(bx,u,o){let $1,$2;{let by;if(((u==null)||(u.length===0))){this.stand.delete(bx);
return;
}
if(!($2=this.stand.read(bx,($1={v:null}),null),(by=$1.v),$2)){this.stand.set(bx,(by=new _q()));
}(by.at=u);
(by.faces=o);
if((by.room.length<u.length)){(by.room=$sized(by.room,u.length,()=>new _p(),true));
}}
}
Step(u,ba,e,bA,bB){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return ba;
}let V=new _12().$new(ba.x,ba.z).magnitude;
let bC=((this.stepped&&(V>9.999999747378752E-06))&&(new _12().$new($f(u.x - this.before.x),$f(u.z - this.before.z)).magnitude<$f(0.30000001192092896*new _12().$new(this.wished.x,this.wished.z).magnitude)));
let bD=null;
for(let by of this.stand.values()){{{let be=0;
for(;(be<by.at.length);(be=(be + 1|0))){let bE=$at(by.room,be);
if((bE.met&&bC)){(bE.stuck=$f(bE.stuck + e));
if(((bE.stuck>0.10000000149011612)&&!bE.turned)){($1=[true,(-bE.side|0),0],(bE.turned=$1[0]),(bE.side=$1[1]),(bE.stuck=$1[2]));
}else{if((bE.turned&&((bD??(bD=((bB==null)||bB(_6m(ba,V)))))===true))){(bE.given=($2=$f(bE.given + $f(e /((bE.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bE.met){($3=[($4=$f(bE.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bE.turned&&(bE.given>0))],(bE.given=$3[0]),(bE.stuck=$3[1]),(bE.turned=$3[2]));
}}(bE.met=false);
}
}
}}
($5=[u,ba,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let aO=0;
for(;(aO<2);(aO=(aO + 1|0))){for(let by of this.stand.values()){{{let be=0;
for(;(be<by.at.length);(be=(be + 1|0))){let bE=$at(by.room,be);
if((Math.abs($f($at(by.at,be).y - u.y))>1.399999976158142)){continue;
}if((by.faces !=null)){let bF=$at(by.faces,be);
(ba=_4o(u,ba,bF.at,($6=$f($f(bF.at.y - u.y)- bA),$7=bE.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_5j($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bE));
}
(ba=_4o(u,ba,$at(by.at,be),$f(0.46000000834465027*_5j($f(2 - bE.given))),$f(2*e),bE));
}
}
}}
}}
return ba;
}
}
}
class _p{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _p();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _q{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _p());}
}
class _r{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _r();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _s{
constructor(){this.canopies=[];this.rooms=[];}
}
class _t{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _t();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(aD){{let G=this.Inside(aD);
return((((Math.abs($at(G,0))<=$at(this.size,0))&&(Math.abs($at(G,2))<=$at(this.size,2)))&&($at(G,1)>=(-0.3)))&&($at(G,1)<=$at(this.size,1)));
}
}
Inside(aD){{let aE=($at(aD,0)- $at(this.at,0));
let aF=($at(aD,2)- $at(this.at,2));
return [((aE*this.cos)-(aF*this.sin)),($at(aD,1)- $at(this.at,1)),((aE*this.sin)+(aF*this.cos))];
}
}
$new(u,bG,bH,bI,bJ){{(this.at=u);
(this.size=bG);
(this.sin=bH);
(this.cos=bI);
(this.doors=bJ);
}
return this;}
}
class _u{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _v{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _w{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _x{
constructor(){this.At=new _13();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(bK,ba,e){let $1,$2,$3,$4,$5,$6;{let bL,bM;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*e)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(bK,_6k(ba,_6j(_6n(),$f(this.Rise*e))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(bL=$3.v),(bM=$4.v),$5));
if(((this.Rise>0)&&bM)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_6l(this.At,bK),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + e):0));
(this.InAir=((this.Rise>0)||(!bL&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(bN,e){{(this.hauled=(bN?$f(this.hauled + e):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(bK,ba,bO,bP,bQ,bR,e){let $1;{(this.Rise=bO);
(this.InAir=bP);
(this.At=bK);
if((bP||bQ)){if(bQ){(this.Rise=bR);
}this.Flies(bK,ba,e);
}
else{this.Walks(bK,ba);
}(this.Lift=$f((((bP||bQ)||this.InAir)?this.Lift:_5h($f($f(this.Lift + bK.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-e)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(bK,ba){let $1,$2,$3,$4,$5;{let bS=bK;
let bz=(-1);
let bT=($1=_3p(ba),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let aH of this.lifts){{let aC=this.moves(bK,ba,aH,($2={v:null}),($3={v:null}));
let bU=($4=_3p(_6l(aC,bK)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
if((bU>$f(bz + 9.999999747378752E-05))){($5=[aC,bU],(bS=$5[0]),(bz=$5[1]));
}if((bU>=$f(bT*this.numbers.slidesByStepsAt))){break;
}}
}
return bS;
}
}
$new(bV,bW){{(this.moves=bV);
(this.numbers=(bW??new _1()));
}
return this;}
Walks(bK,ba){let $1,$2,$3;{let bL;let bX=this.Strode(bK,ba);
let bY=($3=this.moves(bX,_6j(_6h(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(bL=$1.v),$3);
(this.At=(bL?bY:bX));
(this.InAir=!bL);
(this.Rise=0);
}
}
}
class _y{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _y();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _z{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _z();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _10{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _10();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(bE,bZ,aS,aR){{(this.r=bE);
(this.g=bZ);
(this.b=aS);
(this.a=aR);
}
return this;}
get linear(){let $1,$2,$3;{return new _10().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _11{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _11();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(aE,ca,aF,by){{(this.x=aE);
(this.y=ca);
(this.z=aF);
(this.w=by);
}
return this;}
}
class _12{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _12();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let cb=this.magnitude;
if((cb>9.999999747378752E-06)){this.$set(_6a(this.$copy(),cb));
}else{this.$set(_6b());
}}
}
$new(aE,ca){{(this.x=aE);
(this.y=ca);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let cc=new _12().$new(this.x,this.y);
cc.Normalize();
return cc;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _13{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _13();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(aE,ca,aF){{(this.x=aE);
(this.y=ca);
(this.z=aF);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _6g(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _14{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _14();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _15{
constructor(){this.breath=new _12();this.floor=0;this.ground=null;this.sea=0;this.seed=0;this.thick=null;this.top=null;this.wall=new _12();this.wind=new _12();}
At(aD){{let B=this.Blows(aD);
return new _13().$new_Single_Single_Single(B.x,$f(this.SlopeAt(aD,B)+ this.CloudAt(aD)),B.y);
}
}
Blows(aD){let $1,$2;{let cd=($1=$f(_5h($f(aD.y - this.sea),2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
let ce=$f(aD.x - this.wall.x);
let cf=$f(aD.z - this.wall.y);
let cg=$f(1 -($2=_5j($f($f($f(Math.sqrt($f($f(ce*ce)+ $f(cf*cf))))- 90)/ $f(420 - 90))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
return new _12().$new($f($f(this.wind.x*cd)+ $f(this.breath.x*cg)),$f($f(this.wind.y*cd)+ $f(this.breath.y*cg)));
}
}
CloudAt(aD){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let ch=this.thick(aD.x,aD.z);
let h=this.top(aD.x,aD.z);
let ci=($1=$f(this.floor - 420),$2=_5j($f($f(aD.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
let E=($3=$f(h - 60),$4=_5j($f($f(aD.y - $3)/ $f($f(h + 60)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))));
let bL=$f($f(1.899999976158142*($5=_5j($f($f(ch - 0.5)/ $f(0.8999999761581421 - 0.5))),$f($f($5*$5)*$f(3 - $f(2*$5)))))- $f(0.8999999761581421*$f(1 -($6=_5j($f($f(ch - 0.15000000596046448)/ $f(0.5 - 0.15000000596046448))),$f($f($6*$6)*$f(3 - $f(2*$6)))))));
let cj=$f($f(1.5*$f(ch - 0.3499999940395355))- 2.0999999046325684);
return($10=($7=$f(bL*ci),$f($7 + $f($f(cj - $7)*_5j(($8=this.floor,$9=_5j($f($f(aD.y - $8)/ $f($f(this.floor + 80)- $8))),$f($f($9*$9)*$f(3 - $f(2*$9)))))))),$f($10 + $f($f((-0.25)- $10)*_5j(E))));
}
}
SlopeAt(aD,B){let $1,$2;{let ck=B.magnitude;
if((ck<0.009999999776482582)){return 0;
}let cl=$f(B.x / ck);
let cm=$f(B.y / ck);
let aH=0;
let cn=0;
for(let co of _7g){{let cg=$f(1 - $f(co / 190));
(aH=($1=$f(cg*_5j($f($f($f(this.ground($f(aD.x + $f(cl*co)),$f(aD.z + $f(cm*co)))- aD.y)+ 50)/ 100))),((aH>$1)?aH:$1)));
(cn=($2=$f(cg*_5j($f($f($f(this.ground($f(aD.x - $f(cl*co)),$f(aD.z - $f(cm*co)))- aD.y)+ 50)/ 100))),((cn>$2)?cn:$2)));
}
}
return $f(ck*$f($f(0.6200000047683716*aH)- $f(0.44999998807907104*cn)));
}
}
Tilts(aD){let $1,$2;{let cj=this.Within(aD);
let ci=$f($f(($1=$f(this.floor - 420),$2=_5j($f($f(aD.y - $1)/ $f(this.floor - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 - cj))*((aD.y<this.floor)?1:0));
let aR=$f($f(this.seed)*0.3700000047683716);
let cp=$f($f($f(0.5*$f(Math.sin($f($f($f(aD.x / 61)+ $f(aD.z / 83))+ aR))))+ $f(0.30000001192092896*$f(Math.sin($f($f($f(aD.z / 29)- $f(aD.y / 23))+ $f(aR*2.0999999046325684))))))+ $f(0.20000000298023224*$f(Math.sin($f($f($f(aD.x / 13)+ $f(aD.y / 17))+ $f(aR*3.700000047683716))))));
return $f(cp*$f($f(0.08500000089406967*cj)+ $f(0.02199999988079071*ci)));
}
}
Within(aD){let $1,$2,$3,$4;{let h=this.top(aD.x,aD.z);
return $f(($1=$f(this.floor - 25),$2=_5j($f($f(aD.y - $1)/ $f($f(this.floor + 30)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 -($3=$f(h - 20),$4=_5j($f($f(aD.y - $3)/ $f($f(h + 25)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))))));
}
}
}
class _16{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _16();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(cq){let $1,$2;{let aR=($1=$f($f(Math.abs($f(this.x - cq.x))- this.w)- cq.w),((0>$1)?0:$1));
let aS=($2=$f($f(Math.abs($f(this.y - cq.y))- this.h)- cq.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(aR*aR)+ $f(aS*aS))));
}
}
In(cr){{return(($f(Math.abs(this.x)- this.w)<$f(cr*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(cq){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(cq.x + cq.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(cq.x - cq.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(cq.y + cq.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(cq.y - cq.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _17{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _18{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _18();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _19{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _1a{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _1a();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _1b{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _13();this.hem=0;this.placed=false;this.pos=new _12();this.share=0;this.side=0;this.size=(-1);this.x=new _1c();this.xs=[];this.y=new _1c();this.ys=[];}
Best(bo,cs,bh){let $1,$2,$3,$4;{$sorts(bo,((aR,aS)=>{{return $less(aR[0],aS[0]);
}
}));
let ct=Infinity;
{let be=0;
for(;((be<bo.length)&&(be<10));(be=(be + 1|0))){let u,aS,aW,aQ;let cu=$f($at(bo,be)[0] +((($1=bh)==null?null:$1($at(bo,be)[1]))??0));
if((cu>=ct)){continue;
}(ct=cu);
($2=$at(bo,be),(u=$2[1]),(aS=$2[2]),(aW=$2[3]),(aQ=$2[4]));
($3=[aS,aW,aQ],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_78(u.x,u.w,cs.x,cs.w),_78(u.y,u.h,cs.y,cs.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(ap,h,cv,cs,cw,cx,bh){let $1;{let bo=[];
for(let aS of _75(ap,$f($f($f($f(cv.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let aW of _7m){{let by,cy;if(((aW<1)&&($f(cx*aW)<0.025974001735448837))){continue;
}($1=this.Sized(aS,cx,aW,h,cv.aspect),(by=$1[0]),(cy=$1[1]));
this.Weigh(bo,aS,by,cy,aW,cs,cw,cv.aspect);
}
}
}}
this.Best(bo,cs,bh);
}
}
Hang(by,cy,cv,cz,o,e){let $1,$2,$3,$4,$5,$6,$7;{let cs=cv.Box(cz.at,_7l,cz.size);
if((!this.placed||(this.aspect !==cv.aspect))){let bo=[];
this.Weigh(bo,null,by,cy,1,cs,o,cv.aspect);
if((bo.length===0)){return null;
}this.Best(bo,cs,null);
(this.aspect=cv.aspect);
}
let cA=this.Keep(new _12().$new(($1=this.x,$2=cs.x,$3=cs.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + by)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=cs.y,$6=cs.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + cy)+ $4.gap))):$f($5 + $f($4.gap*$6))))),by,cy,cs,o,cv.aspect);
(this.pos=(this.placed?_65(this.pos,cA,$f(1 - $f(Math.exp($f((-5)*e))))):cA));
(this.placed=true);
let u=this.Keep(this.pos,by,cy,cs,o,cv.aspect);
return($7=new _16(),($7.x=u.x),($7.y=u.y),($7.w=by),($7.h=cy),($7.ahead=cs.ahead),($7.far=cs.far),($7.much=1),$7);
}
}
Keep(cA,by,cy,cs,cw,cr){let $1,$2,$3,$4,$5;{let cB=($1=$f($f($f(cr*0.5)- 0.03999999910593033)- by),((0>$1)?0:$1));
let cC=($2=$f(0.46000000834465027 - cy),((0>$2)?0:$2));
let cg=($3=new _16(),($3.x=_5h(cA.x,(-cB),cB)),($3.y=_5h(cA.y,(-cC),cC)),($3.w=by),($3.h=cy),$3);
if((_77(cg,cw)<=0)){return new _12().$new(cg.x,cg.y);
}this.Rooms(by,cy,cs,cw,cr,cg);
let ct=Infinity;
let bS=new _12().$new(cg.x,cg.y);
for(let cD of this.xs){{for(let cE of this.ys){{let cF=_77(($4=new _16(),($4.x=cD),($4.y=cE),($4.w=by),($4.h=cy),$4),cw);
let cu=$f($f($f(cF*4000)+((cF>0)?60:0))+ new _12().$new($f(cD - cg.x),$f(cE - cg.y)).magnitude);
if((cu<ct)){($5=[cu,new _12().$new(cD,cE)],(ct=$5[0]),(bS=$5[1]));
}}
}
}}
return bS;
}
}
PlaceLine(ap,h,cv,cz,o,bG,e,bh){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let by,cy,cG;(this.head=((this.placed&&(($1=_6l(cz.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_6d(this.head,cz.at,$f(1 - $f(Math.exp($f((-9)*e))))):cz.at));
let cs=cv.Box(this.head,_7l,cz.size);
let cw=o;
let O=cv.Box(cz.at,_7k,$f(cz.size*1.1200000047683716));
(O.much=3);
if((($f(Math.abs(O.x)- O.w)<$f(cv.aspect*0.5))&&($f(Math.abs(O.y)- O.h)<0.5))){cw.push(O.$copy());
}let cx=($2=$at(_7h,_5i(bG,0,(_7h.length - 1|0))),_5h($f($f(0.05999999865889549*$2)/ $f($f(2*($3=cs.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*cv.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==cv.aspect))||(this.size !==bG))){this.Choose(ap,h,cv,cs,cw,cx,bh);
}($5=[bG,cv.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,cx,this.share,h,cv.aspect),(by=$6[0]),(cy=$6[1]),(cG=$6[2]));
(this.em=cG);
let cA=this.Keep(new _12().$new(($7=this.x,$8=cs.x,$9=cs.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + by)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=cs.y,$12=cs.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + cy)+ $10.gap))):$f($11 + $f($10.gap*$12))))),by,cy,cs,cw,cv.aspect);
if(!this.placed){(this.pos=cA);
}(this.placed=true);
let cH=((_69(cA,this.pos).magnitude<0.029999999329447746)?cA:_65(this.pos,cA,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(cH,by,cy,cs,cw,cv.aspect));
return($13=new _16(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=by),($13.h=cy),($13.ahead=cs.ahead),($13.far=cs.far),($13.much=1),$13);
}
}
Rooms(by,cy,cs,cw,cr,cd){let $1;{let bl;const cI=(cc)=>{{this.xs.push(_5h(cc,(-cB),cB));
return;
}
};
const cJ=(cc)=>{{this.ys.push(_5h(cc,(-cC),cC));
return;
}
};
const cK=(aS)=>{{{let aQ=(-1);
for(;(aQ<2);(aQ=(aQ + 2|0))){cI($f(aS.x + $f($f(aQ)*$f($f(aS.w + by)+ 0.012000000104308128))));
cJ($f(aS.y + $f($f(aQ)*$f($f(aS.h + cy)+ 0.012000000104308128))));
}
}
return;
}
};
let cB=$f($f($f(cr*0.5)- 0.03999999910593033)- by);
let cC=$f(0.46000000834465027 - cy);
(this.xs.length=0);
(this.ys.length=0);
if(((cB<0)||(cC<0))){return;
}cK(cs);
cI(cs.x);
cJ($f(cs.y - $f(0.6000000238418579*cs.h)));
cJ(cs.y);
cJ($f(cs.y + $f(0.5*cs.h)));
for(let aS of cw){{cK(aS);
}}
if(($1=cd,($1 !=null&&((bl=$1),true)))){cI(bl.x);
cJ(bl.y);
}
{let aW=(-2);
for(;(aW<3);(aW=(aW + 1|0))){cI($f($f($f(aW)*0.5)*cB));
cJ($f($f($f(aW)*0.5)*cC));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aS,cx,aW,h,cr){let $1,$2,$3;{let cG=$f(($3=($1=$f(cx*aW),$2=$f($f($f(cr - 0.07999999821186066)/ $f(aS.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(aS.wide*0.5)+ this.hem)*cG),$f($f($f($f($f(aS.lines)*1.2400000095367432)*0.5)+ this.hem)*cG),cG];
}
}
Weigh(bo,aS,by,cy,aW,cs,cw,cr){let $1,$2,$3;{this.Rooms(by,cy,cs,cw,cr,null);
for(let cD of this.xs){{for(let cE of this.ys){{let u=($1=new _16(),($1.x=cD),($1.y=cE),($1.w=by),($1.h=cy),($1.ahead=cs.ahead),($1.far=cs.far),$1);
let cF=_77(u,cw);
let aQ=(($f(cD - by)>=$f(cs.x + cs.w))?1:(($f(cD + by)<=$f(cs.x - cs.w))?(-1):0));
let bL=($f(cE + cy)<=$f(cs.y - $f(cs.h*0.5)));
let cg=(cs.far<1.7000000476837158);
let cu=$f($f($f($f($f($f($f($f($f($f($f(cF*4000)+((cF>0)?60:0))+ $f(u.Apart(cs)*7))+ $f(($2=$f($f(2*by)- $f(cr*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((aS==null)?0:$f($f($f(($3=(aS.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(aS.uneven*0.30000001192092896))))+ $f($f(1 - aW)*3))+((aQ !==0)?$f(Math.abs($f(cE - cs.y))*0.800000011920929):(bL?0.1599999964237213:0.10000000149011612)))+(((cg&&(aQ===0))&&!bL)?6:0))+(((cg&&(aQ !==0))&&($f(cE - cy)>cs.y))?2:0))-(((aQ !==0)&&(((cs.x>0)?(-1):1)===aQ))?0.05000000074505806:0))+ $f(Math.abs(cD)*0.05000000074505806));
bo.push([cu,u,aS,aW,aQ]);
}
}
}}
}
}
}
class _1c{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _1c();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cL,aS,cM){{return((this.s !==0)?$f(aS + $f($f(this.s)*$f($f(cM + cL)+ this.gap))):$f(aS + $f(this.gap*cM)));
}
}
}
class _1d{
constructor(){this.ahead=new _13();this.aspect=0;this.eye=new _13();this.right=new _13();this.tall=0;this.up=new _13();}
$copy(){const o=new _1d();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(u,cL,bG){let $1,$2,$3,$4,$5;{let co=_6l(u,this.eye);
let U=_6c(co,this.ahead);
let aE=_6c(co,this.right);
let ca=_6c(co,this.up);
let aW=$f(bG / $f($f(2*this.tall)*($1=$f(U - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let aS=($2=new _16(),($2.w=$f(cL.x*aW)),($2.h=$f(cL.y*aW)),($2.ahead=U),($2.far=$f(Math.sqrt($f($f($f(co.x*co.x)+ $f(co.y*co.y))+ $f(co.z*co.z))))),($2.much=1),$2);
if((U>0.11999999731779099)){($3=[$f(aE / $f($f(U*2)*this.tall)),$f(ca / $f($f(U*2)*this.tall))],(aS.x=$3[0]),(aS.y=$3[1]));
}else{($4=[((aE<0)?(-9):9),_5h($f(ca / $f($f(($5=Math.abs(aE),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aS.x=$4[0]),(aS.y=$4[1]));
}return aS;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cN,cO,cP,aH,cQ,cr){let $1;{($1=[cN,cO,cP,aH,cQ,cr],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _1e(aE,cL){{return _5h(aE,(-cL),cL);
}
}
function _1f(cR,cS,cT){{return(cR?cS:cT);
}
}
function _1g(cU,cV,e){{(cV.v=$f(cV.v + $f($f($f((-cU.v)*180)- $f(cV.v*16))*e)));
(cU.v=$f(cU.v + $f(cV.v*e)));
}
}
function _1h(t){{return $f(1.225000023841858*$f(Math.exp($f((-((0>t)?0:t))/ 9300))));
}
}
function _1i(cW,E){let $1,$2,$3,$4;{let H=($1=$f(0.06199999898672104*$f(cW -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $1)*_5j(($2=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let aQ=$f(Math.sin($f(cW*0.01745329238474369)));
return $f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*H)*H)*($3=$f(((0>E)?0:E)/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$3))/ $f(1.0499999523162842 + $f(7.400000095367432*$3))))))))+ $f(($4=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4))))*$f($f($f(1.149999976158142*aQ)*aQ)+ 0.10000000149011612)));
}
}
function _1j(cW){let $1,$2,$3,$4,$5,$6,$7,$8;{return $f(($1=$f(0.06199999898672104*$f(cW -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $1)*_5j(($2=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))))/($5=($3=$f(0.06199999898672104*$f(cW -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $3)*_5j(($4=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(cW*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612)))));
}
}
function _1k(cW){let $1,$2;{return($1=$f(0.06199999898672104*$f(cW -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $1)*_5j(($2=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
}
}
function _1l(E){{let cy=$f(((0>E)?0:E)/ 9.199999809265137);
return $f(1 - _5j($f($f(1 - $f(1.3200000524520874*cy))/ $f(1.0499999523162842 + $f(7.400000095367432*cy)))));
}
}
function _1m(bK,aC,aE){{let s=_5j($f($f(aE - bK)/ $f(aC - bK)));
return $f($f(s*s)*$f(3 - $f(2*s)));
}
}
function _1n(cW){let $1;{return($1=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($1*$1)*$f(3 - $f(2*$1))));
}
}
function _1o(cW,cX,t){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18;{let H=($1=$f(0.06199999898672104*$f(cW -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $1)*_5j(($2=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let I=($5=($3=$f(0.06199999898672104*$f(cW -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $3)*_5j(($4=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(cW*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f($f(($11=($9=$f(0.06199999898672104*$f(cW -(-3))),$f($9 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $9)*_5j(($10=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($10*$10)*$f(3 - $f(2*$10)))))))),$18=($14=($12=$f(0.06199999898672104*$f(cW -(-3))),$f($12 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $12)*_5j(($13=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($13*$13)*$f(3 - $f(2*$13)))))))),$15=$f(Math.sin($f(cW*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$14)*$14)*($16=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$16))/ $f(1.0499999523162842 + $f(7.400000095367432*$16))))))))+ $f(($17=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($17*$17)*$f(3 - $f(2*$17))))*$f($f($f(1.149999976158142*$15)*$15)+ 0.10000000149011612)))),$f(Math.sqrt($f($f($f(2*$f(cX + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>t)?0:t))/ 9300))))*17)*$f(Math.sqrt($f($f($11*$11)+ $f($18*$18)))))))))*I)/ $f(Math.sqrt($f($f(H*H)+ $f(I*I)))));
}
}
function _1p(cW,cX,t){let $1,$2,$3,$4,$5,$6,$7,$8;{let H=($1=$f(0.06199999898672104*$f(cW -(-3))),$f($1 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $1)*_5j(($2=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($2*$2)*$f(3 - $f(2*$2))))))));
let I=($5=($3=$f(0.06199999898672104*$f(cW -(-3))),$f($3 + $f($f($f(0.949999988079071*$f(Math.sin($f($f(2*cW)*0.01745329238474369))))- $3)*_5j(($4=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($4*$4)*$f(3 - $f(2*$4)))))))),$6=$f(Math.sin($f(cW*0.01745329238474369))),$f($f(0.11500000208616257 + $f($f($f(0.08799999952316284*$5)*$5)*($7=$f(((0>1000)?0:1000)/ 9.199999809265137),$f(1 - _5j($f($f(1 - $f(1.3200000524520874*$7))/ $f(1.0499999523162842 + $f(7.400000095367432*$7))))))))+ $f(($8=_5j($f($f(cW - 15)/ $f(23 - 15))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f($f($f(1.149999976158142*$6)*$6)+ 0.10000000149011612))));
return $f(Math.sqrt($f($f($f(2*$f(cX + 24))*9.8100004196167)/ $f($f($f(1.225000023841858*$f(Math.exp($f((-((0>t)?0:t))/ 9300))))*17)*$f(Math.sqrt($f($f(H*H)+ $f(I*I))))))));
}
}
function _1q(x){let $1,$2;{return((x>=0)?($1=_5j(x),$f(10 + $f($f(3.5 - 10)*_5j($1)))):($2=_5j((-x)),$f(10 + $f($f(26 - 10)*_5j($2)))));
}
}
function _1r(u,cY,ae){{let bK=new _12().$new($f(u.x - cY.x),$f(u.z - cY.z));
let cZ=$f(Math.atan2(bK.x,bK.y));
let ct=$f(bK.magnitude + 0.03999999910593033);
{let aW=0;
for(;(aW<2);(aW=(aW + 1|0))){for(let aR of _79){{let cs=_66(new _12().$new($f(Math.sin($f(cZ + aR))),$f(Math.cos($f(cZ + aR)))),((aW===0)?0.44999998807907104:0.30000001192092896));
if((((_67(bK,cs).magnitude>ct)&&ae($f(u.x + $f(cs.x*0.5)),$f(u.z + $f(cs.y*0.5))))&&ae($f(u.x + cs.x),$f(u.z + cs.y)))){return cs;
}}
}
}}
return null;
}
}
function _1s(u,da,db,cY){{let aC=new _12().$new($f(cY.x - u.x),$f(cY.z - u.z));
let dc=aC.magnitude;
if(((((dc>2.3499999046325684)||(Math.abs($f(cY.y - u.y))>1.600000023841858))||(_64(aC,da)<=0))||(Math.abs($f($f(aC.x*da.y)- $f(aC.y*da.x)))>=0.8999999761581421))){return 1;
}return _5j($f($f($f(dc - 1.2000000476837158)- $f(db*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1t(aE,ca,aF,dd){{{let cy=((((Math.imul((aE>>>0),374761393)>>>0)+(Math.imul((ca>>>0),668265263)>>>0)>>>0)+(Math.imul((aF>>>0),2147483647)>>>0)>>>0)+(Math.imul((dd>>>0),2246822519)>>>0)>>>0);
(cy=(Math.imul(((cy ^(cy>>>13))>>>0),1274126177)>>>0));
(cy=((cy ^(cy>>>16))>>>0));
(cy=(Math.imul(((cy ^(cy>>>15))>>>0),2246822519)>>>0));
(cy=((cy ^(cy>>>13))>>>0));
return $f($f(((cy&16777215)>>>0))/ 16777215);
}
}
}
function _1u(an){{return(an<2);
}
}
function _1v(al,am){{return((Math.abs(al)<0.10000000149011612)?0:((am>32)?(-al):al));
}
}
function _1w(aD,Q,de,u){{let db=(de?aD.upLaden:aD.up);
if((Q<0)){(db=$f(db*aD.downTimesAsFast));
}return((aD.pullsAtEachRung<=0)?db:$f(db*$f(1 - $f(aD.pullsAtEachRung*$f(Math.cos($f($f($f(u / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1x(df,bl,dg,dh){let $2,$3,$4;{const di=()=>{let $1;{return $f(bl.syllable*$f(1 + $f(bl.spread*$f($f(2*dh(($1=dj,(dj=($1 + 1|0)),$1)))- 1))));
}
};
let dk=[];
let s=bl.before;
let dj=0;
{let aW=0;
for(;(aW<$i(bl.lead));(aW=(aW + 1|0))){let dl=di();
dk.push(($2=new _g(),($2.at=s),($2.seconds=dl),($2.pitch=dg),($2.loud=$f(bl.loud*0.5)),$2));
(s=$f(s + dl));
}
}
if((bl.lead>0)){(s=$f(s + bl.leadGap));
}let dm=_20(df);
let dn=0;
{let do_=0;
for(;(do_<dm.length);(do_=(do_ + 1|0))){let dp,dq;($3=$at(dm,do_),(dp=$3[0]),(dq=$3[1]));
let dr=0;
for(let by of dp){{(dr=(dr + _22(by)|0));
}}
let u=0;
{let ds=0;
for(;(ds<dp.length);(ds=(ds + 1|0))){let dt=_22($at(dp,ds));
let du=_21($at(dp,ds));
let dv=((dt===1)&&_1y($at(dp,ds)));
{let aW=0;
for(;(aW<dt);(aW=(aW + 1|0)),(u=(u + 1|0))){let dl=di();
let dw=((bl.stress==="first")?(aW===0):((bl.stress==="last")?(aW===(dt - 1|0)):false));
let dx=((dr - 1|0)- u|0);
let am=dg;
if((dq&&(dx<2))){(am=$f(am + $f($f(bl.question*$f((2 - dx|0)))/ 2)));
}else{if((!dq&&(dx<3))){(am=$f(am + $f($f(bl.fall*$f((3 - dx|0)))/ 3)));
}}let dy=$f($f(bl.loud*((dw||(bl.stress==="even"))?1:0.75))*((Math.imul(u,2)>=dr)?bl.second:1));
dk.push(($4=new _g(),($4.at=s),($4.seconds=dl),($4.pitch=am),($4.loud=dy),($4.stressed=dw),($4.small=dv),($4.ends=(dx===0)),($4.word=dn),($4.sentence=do_),($4.onset=$at(du,aW)[0]),($4.vowel=$at(du,aW)[1]),$4));
(s=$f(s + dl));
}
}
(dn=(dn + 1|0));
if((ds<(dp.length - 1|0))){(s=$f(s + bl.wordGap));
if(_4r($at(dp,ds))){(s=$f(s + bl.afterNumber));
}}
}
}
if((do_<(dm.length - 1|0))){(s=$f(s + bl.sentenceGap));
}}
}
return dk;
}
}
function _1y(dz){{return Murmur_smallWords.has($trim($lower(dz),[46,44,63,33,59,58,39]));
}
}
function _1z(dk){let $1;{return((dk.length===0)?0:($1=$at(dk,(dk.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _20(dA){{let bo=[];
let df=[];
for(let dB of dA.split($char(32))){{if((dB.length===0)){continue;
}if((_22(dB)>0)){df.push(dB);
}let dC=$code(dB,(dB.length - 1|0));
if((((dC===46)||(dC===63))||(dC===33))){if((df.length>0)){bo.push([df,(dC===63)]);
}(df=[]);
}
}
}
if((df.length>0)){bo.push([df,false]);
}return bo;
}
}
function _21(dz){{let bo=[];
for(let dD of $lower(dz).split($char(45))){{let cA=_22(dD);
let bK=bo.length;
let dE=32;
let q=32;
for(let aP of $chars(dD)){{if(!$letter(aP)){continue;
}if(("aeiouy".indexOf($char(aP))<0)){(dE=aP);
}else{if(("aeiouy".indexOf($char(q))<0)){if(((bo.length - bK|0)<cA)){bo.push([dE,aP]);
}(dE=32);
}
}(q=aP);
}
}
{while((((bo.length - bK|0)<cA))){bo.push([dE,101]);
}}
}
}
return bo;
}
}
function _22(dz){{let dj=0;
for(let dD of $lower(dz).split($char(45))){{let dF=0;
let dG=0;
let dH=false;
for(let aP of $chars(dD)){{if(!$letter(aP)){continue;
}(dG=(dG + 1|0));
let cc=("aeiouy".indexOf($char(aP))>=0);
if((cc&&!dH)){(dF=(dF + 1|0));
}(dH=cc);
}
}
if((dG===0)){continue;
}let dI=$text($chars(dD).filter((v)=>$letter(v)));
if((((dF>1)&&dI.endsWith("e"))&&!dI.endsWith("le"))){(dF=(dF - 1|0));
}(dj=(dj + Math.max(1,dF)|0));
}
}
return dj;
}
}
function _23(dJ){{let aD=new _d();
if(!dJ){return aD;
}let bF=new _0();
(aD.up=bF.ladderUp);
(aD.upLaden=bF.ladderUpLaden);
(aD.downTimesAsFast=bF.ladderDownTimesAsFast);
(aD.pullsAtEachRung=bF.ladderPullsAtEachRung);
return aD;
}
}
function _24(h,dK){{return $f($f(4*h)/ dK);
}
}
function _25(dJ){let $1;{let dj=new _1();
if(!dJ){return dj;
}let bF=new _0();
(dj.walkPace=bF.walkPace);
(dj.runTimesAsFast=bF.runTimesAsFast);
(dj.startsIn=bF.startsIn);
(dj.stopsIn=bF.stopsIn);
(dj.turnsRoundIn=bF.turnsRoundIn);
(dj.jumpSpeed=$f($f(4*bF.jumpHigh)/ bF.jumpHangs));
(dj.fallsBy=($1=bF.jumpHangs,$f($f(8*bF.jumpHigh)/ $f($1*$1))));
(dj.jumpLateBy=bF.jumpLateBy);
(dj.jumpEarlyBy=bF.jumpEarlyBy);
(dj.steersInAir=bF.steersInAir);
(dj.keepsToGround=bF.keepsToGround);
(dj.stepUp=bF.stepUp);
(dj.slidesByStepsAt=bF.slidesByStepsAt);
(dj.stepsEaseIn=bF.stepsEaseIn);
(dj.hoistsUp=bF.hoistsUp);
(dj.ropeLadderPace=bF.ropeLadderPace);
(dj.swimPace=bF.swimPace);
(dj.swimHardTimesAsFast=bF.swimHardTimesAsFast);
(dj.floatsUpBy=bF.floatsUpBy);
(dj.headAboveWater=bF.headAboveWater);
(dj.haulsOutAfter=bF.haulsOutAfter);
(dj.diveOut=bF.diveOut);
(dj.diveUp=bF.diveUp);
(dj.waterStops=bF.waterStops);
(dj.divesLookingDown=bF.divesLookingDown);
(dj.diveKeepsLook=bF.diveKeepsLook);
(dj.haulsOntoRaftIn=bF.haulsOntoRaftIn);
(dj.haulsOntoHullIn=bF.haulsOntoHullIn);
(dj.posesIn=bF.posesIn);
(dj.liesBackIn=bF.liesBackIn);
(dj.headBobs=bF.headBobs);
(dj.headBobsRound=bF.headBobsRound);
(dj.stepLong=bF.stepLong);
(dj.stepLongerByPace=bF.stepLongerByPace);
(dj.landingDips=bF.landingDips);
(dj.waterEasesIn=bF.waterEasesIn);
return dj;
}
}
function _26(h,dK){{return $f($f(8*h)/ $f(dK*dK));
}
}
function _27(aQ,cL,dL,W){{(aQ.feet.z=_5h(aQ.feet.z,$f((-dL)*0.41999998688697815),$f(dL*0.41999998688697815)));
(aQ.feet.x=_5h(aQ.feet.x,(-cL),cL));
(aQ.feet.y=W);
}
}
function _28(dj,aQ,cn,cL,dL,cR,e){{let dM=_3p(cn);
let cW=$f(Math.sqrt($f($f($f(dM.x*dM.x)+ $f(dM.y*dM.y))+ $f(dM.z*dM.z))));
let dN=_29(dj,cR);
if((cW<=dN)){return 0;
}(aQ.feet=_4b(aQ.feet.$copy(),dM,cW,dN,dj.slidesBy,dj.slidesAtMost,e));
return(_4c(aQ.feet.$copy(),cL,dL,cW,dN,cR,dj.tippedOffFrom)?2:1);
}
}
function _29(dj,cR){{return(cR?dj.slipsOnRaft:dj.slipsInHull);
}
}
function _2a(dj,aQ,dO,dP,de,dQ,e){{let db=$f($f(dj.deckPace*_37(dj,dP,de))*dQ);
if((((dj.startsIn<=0)&&(dj.stopsIn<=0))&&(dj.turnsRoundIn<=0))){return _4g(aQ.yaw,dO,$f(db*e));
}(aQ.pace=_36(dj,aQ.pace,_4g(aQ.yaw,dO,db),e));
return _6j(aQ.pace,e);
}
}
function _2b(dj,aQ,dR,dS){{(aQ.diving=true);
(aQ.diveWet=false);
(aQ.rise=0);
(aQ.diveLook=aQ.pitch);
(aQ.diveSpeed=_46(dR,dS,dj.diveOut,dj.diveUp));
}
}
function _2c(dT){{{let co=1;
for(;(co<=3.009999990463257);(co=$f(co + 0.5))){if((dT(co)<1.5)){return false;
}}}
return true;
}
}
function _2d(dj,aQ,S,e){{let dU=false;
if(!aQ.diveWet){(aQ.diveSpeed=_6k(aQ.diveSpeed,_6j(_6h(),$f(dj.fallsBy*e))));
(dU=(aQ.diveWet=($f(aQ.at.y + dj.eyesHigh)<=S)));
}
else{(aQ.diveSpeed=_6j(aQ.diveSpeed,$f(Math.exp($f((-e)*dj.waterStops)))));
}(aQ.at=_6k(aQ.at,_6j(aQ.diveSpeed.$copy(),e)));
return dU;
}
}
function _2e(dj,aQ,S,dV,e){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!aQ.diveWet&&(dV>S))&&(aQ.at.y<=dV))){(aQ.diving=(aQ.swimming=(aQ.inAir=false)));
(aQ.at.y=dV);
(aQ.rise=0);
(aQ.fly=_6o());
return 1;
}
if((aQ.at.y<$f($f($f(dV + 0.20000000298023224)- dj.eyesHigh)+ 0.8999999761581421))){(aQ.at.y=$f($f(dV + 1.100000023841858)- dj.eyesHigh));
(aQ.diveSpeed.y=($1=aQ.diveSpeed.y,(($1>0)?$1:0)));
}
let dW=$f(($2=(-aQ.diveSpeed.y),$3=new _12().$new(aQ.diveSpeed.x,aQ.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(aQ.pitch=($4=aQ.pitch,$5=_5h(dW,_2f(dj,aQ),80),$6=$f(160*e),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(aQ.swimming=true);
(aQ.floatAt=S);
(aQ.under=($7=$f($f(S + dj.headAboveWater)- $f(aQ.at.y + dj.eyesHigh)),((0>$7)?0:$7)));
if((!aQ.diveWet||(($8=aQ.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(aQ.diving=false);
return 2;
}
}
function _2f(dj,aQ){let $1,$2;{return(((dj.diveKeepsLook<=0)||aQ.diveWet)?(-30):($1=_5h(aQ.diveLook,(-30),80),$2=dj.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_5j($2)))));
}
}
function _2g(dj,am,Q){{return(((dj.divesLookingDown>0)&&Q)&&(am>=dj.divesLookingDown));
}
}
function _2h(dj,aQ){{(aQ.bodyYaw=aQ.yaw);
_2l(dj,aQ);
(aQ.pose=3);
(aQ.onEdge=false);
(aQ.restingAt=(-1));
}
}
function _2i(aQ,dR,aa){dR=$copy(dR);{(dR.y=0);
(aQ.stagger=_6k(aQ.stagger,dR));
(aQ.staggeredAt=aa);
}
}
function _2j(aQ,aa,e){{if(((aa - aQ.staggeredAt)>1.5)){(aQ.stagger=_6o());
}let cs=aQ.stagger;
(aQ.stagger=_3c(aQ.stagger,e));
return cs;
}
}
function _2k(dj,aQ,dX,dY,cR,S,aV,dZ,cP,al,e){let $1,$2,$3;{if((!dZ&&!cP)){(aQ.haul=0);
return 1;
}
let ea=((dZ&&cP)&&(al>0.30000001192092896));
(aQ.haul=($1=aQ.haul,(ea?$f($1 + $f(e / $f((cR?dj.haulsOntoRaftIn:dj.haulsOntoHullIn)*$f(1 + $f(0.25*aV))))):($2=$f($1 - $f(e*0.6000000238418579)),((0>$2)?0:$2)))));
if((aQ.haul>=1)){(aQ.haul=0);
return 2;
}
(aQ.at=_3q(dX,_3s(dX,dY),S,dj.headAboveWater,dj.eyesHigh,aQ.haul));
(aQ.swimming=true);
(aQ.under=0);
(aQ.floatAt=S);
(aQ.moving=($3=aQ.moving,$f($3 + $f($f((ea?1:0)- $3)*_5j($f(1 - $f(Math.exp($f((-e)/ 0.25)))))))));
return 0;
}
}
function _2l(dj,aQ){let $1;{let aC=($1=aQ.pitch,(($1<(-40))?$1:(-40)));
if((dj.liesBackIn>0)){(aQ.tilts=$f(aC - aQ.pitch));
}else{(aQ.pitch=aC);
}}
}
function _2m(aQ,z){let $1;{(aQ.yaw=$f(aQ.yaw + z.x));
if(((aQ.pose===3)||aQ.onEdge)){(aQ.yaw=($1=aQ.bodyYaw,$f($1 + _5h(_5l($1,aQ.yaw),(-120),120))));
}else{(aQ.bodyYaw=aQ.yaw);
}(aQ.pitch=_5h($f(aQ.pitch - z.y),(-80),((aQ.pose===3)?40:85)));
}
}
function _2n(dj,aQ,aH,eb,y,e){let $1,$2;{let ec=$f(1 - $f(Math.exp($f((-e)/ dj.posesIn))));
(aQ.restLowered=$f(aH - _3g(aQ.pose,eb,aH)));
(aQ.lowered=($1=aQ.lowered,$f($1 + $f($f($f(aQ.restLowered + y)- $1)*_5j(ec)))));
(aQ.backBy=($2=aQ.backBy,$f($2 + $f($f(((aQ.pose===3)?0.36000001430511475:0)- $2)*_5j(ec)))));
if(((aQ.tilts===0)||(dj.liesBackIn<=0))){return;
}let cs=((Math.abs(aQ.tilts)<0.05000000074505806)?aQ.tilts:$f(aQ.tilts*$f(1 - $f(Math.exp($f((-e)/ dj.liesBackIn))))));
(aQ.pitch=$f(aQ.pitch + cs));
(aQ.tilts=$f(aQ.tilts - cs));
}
}
function _2o(dj,aQ,ao){{if((!ao||(aQ.pose===0))){return ao;
}let br=(aQ.pose>=2);
_2q(dj,aQ);
return !br;
}
}
function _2p(dj,aQ,ed,ab,ac,ad,ae,af,ee,ef){let $1;{let ag=((aQ.pose===3)||((ab&&(aQ.pose===2))&&ef()));
let cH=($1=_3i(aQ.pose,ab,ac,ad,ae,af,ag),(ed.Down?3:$1));
if((cH===aQ.pose)){return false;
}if(((cH===2)&&!(aQ.pose>=2))){(aQ.bodyYaw=aQ.yaw);
(aQ.onEdge=ee());
}
if((cH===3)){_2l(dj,aQ);
}if((cH>=2)){(aQ.pose=cH);
}else{_2q(dj,aQ);
}(aQ.pose=cH);
return true;
}
}
function _2q(dj,aQ){let $1;{if(((dj.liesBackIn>0)&&(aQ.pose===3))){(aQ.tilts=($1=$f((-5)- aQ.pitch),((0>$1)?0:$1)));
}(aQ.pose=0);
(aQ.onEdge=false);
(aQ.restingAt=(-1));
}
}
function _2r(dj,aQ,eg,aI,eh,ei){{(aQ.bodyYaw=(aQ.yaw=eg));
(aQ.pose=aI);
(aQ.onEdge=eh);
(aQ.restingAt=ei);
if((aI===3)){_2l(dj,aQ);
}}
}
function _2s(aQ,S,e){{(aQ.floatAt=S);
(aQ.under=0);
(aQ.breath=_5j($f(aQ.breath + $f(e / 3))));
}
}
function _2t(dj,aQ,ej,e){{if((dj.waterEasesIn>0)){if(ej){(aQ.eyesOff=$f(aQ.eyesOff + $f(aQ.eyeWas - aQ.at.y)));
}(aQ.eyesOff=$f(aQ.eyesOff*$f(Math.exp($f((-e)/ dj.waterEasesIn)))));
}
(aQ.eyeWas=aQ.at.y);
}
}
function _2u(dj,aQ,S,dV,ek,e){let $1,$2,$3;{let b=aQ.swimming;
let el=(aQ.at.y>($1=$f(dV + 0.029999999329447746),$2=$f($f(S + dj.headAboveWater)- dj.eyesHigh),(($1>$2)?$1:$2)));
(aQ.settledWater=(ek?S:($3=aQ.settledWater,$f($3 + $f($f(S - $3)*_5j($f(1 - $f(Math.exp($f((-e)/ dj.waterSettlesIn))))))))));
(aQ.swimming=(_45($f(S - dV),$f(aQ.settledWater - dV),b,dj.eyesHigh,dj.swimsFromDeep,dj.swimMargin)&&(b||!el)));
let em=((aQ.swimming&&!b)&&aQ.inAir);
if(em){(aQ.under=_5h($f((-aQ.rise)*0.11999999731779099),0,1));
(aQ.floatAt=S);
}
if(aQ.swimming){(aQ.inAir=false);
}return((aQ.swimming===b)?0:(em?2:(b?3:1)));
}
}
function _2v(aQ,E){{if((E<0.4000000059604645)){(aQ.under=$f(aQ.under + $f(0.4000000059604645 - E)));
}}
}
function _2w(dj,aQ,ba,am,al,e){{(aQ.breath=_5j($f(aQ.breath +((aQ.under>0.05000000074505806)?$f((-e)/ dj.breathLasts):$f(e / 3)))));
if((aQ.under>0)){(aQ.at=_6l(aQ.at,_3o(ba,am,al)));
}(aQ.at.y=$f($f($f(aQ.floatAt + dj.headAboveWater)- aQ.under)- dj.eyesHigh));
(aQ.stroke=$f(aQ.stroke + $f($f(((aQ.under>0)?0.5:0.3499999940395355)*$f(1 - aQ.moving))*e)));
}
}
function _2x(dj,aQ,am,al,S,en,eo,ep,e){let $1,$2,$3,$4,$5,$6;{(aQ.floatAt=($1=aQ.floatAt,$2=$f($1 + $f($f(S - $1)*_5j($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5j(dj.swimCalm)))))))))),($3=$f($f(S - dj.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let cn=_4e(am,al,dj.swimPace,aQ.under,aQ.breath,eo,dj.floatsUpBy,dj.swimsDownAgainst);
let bz=($4=dj.divesDeepest,$6=($5=$f(en - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(aQ.under=_5h($f(aQ.under + $f(cn*e)),0,bz));
if((ep>=0)){(aQ.under=_5h(ep,0,bz));
(aQ.breath=1);
}
return $f($f(aQ.floatAt + dj.headAboveWater)- aQ.under);
}
}
function _2y(dj,aQ){{if((dj.stepLong>0)){return $f($f($f(dj.headBobs*aQ.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*aQ.footfall)))));
}let eq=$f(aQ.stroke*2.5999999046325684);
let er=$f(dj.headBobs*Math.abs($f(Math.sin(eq))));
return((dj.headBobsRound<=0)?er:$f(er + $f($f($f($f($f(dj.headBobs*aQ.moving)*0.5)*$f(1 - $f(Math.cos($f(2*eq)))))- er)*_5j(dj.headBobsRound))));
}
}
function _2z(dj,aQ){{return((dj.landingDips>0)?$f(_2y(dj,aQ)+ _5h(aQ.dip,(-0.3499999940395355),0.10000000149011612)):_2y(dj,aQ));
}
}
function _30(dj,aQ,dV,ao,en,e){let $1,$2,$3,$4;{let es=((aQ.at.y<=$f(dV + 0.029999999329447746))||((!aQ.inAir&&(aQ.rise<=0))&&(aQ.at.y<=$f(dV + dj.keepsToGround))));
let bQ=_34(dj,aQ,es,ao,en,e);
if(bQ){(aQ.rise=dj.jumpSpeed);
}else{if(((es&&(dj.keepsToGround>0))&&(aQ.at.y>dV))){(aQ.at.y=dV);
}}if((!es||(aQ.rise>0))){(aQ.rise=($1=$f(aQ.rise - $f(dj.fallsBy*e)),$2=(-dj.fallsAtMost),(($1>$2)?$1:$2)));
(aQ.at.y=$f(aQ.at.y + $f(aQ.rise*e)));
}
if((aQ.at.y<=dV)){if(aQ.inAir){_33(dj,aQ,(-aQ.rise));
}(aQ.at.y=dV);
(aQ.rise=0);
}
(aQ.inAir=(aQ.at.y>$f(dV + 0.029999999329447746)));
(aQ.jumpTop=($3=aQ.jumpTop,$4=aQ.at.y,(($3>$4)?$3:$4)));
return bQ;
}
}
function _31(dj,aQ,e){{if((dj.landingDips>0)){_1g($lends(aQ,'dip',true),$lends(aQ,'dipSpeed',true),e);
}}
}
function _32(dj,aQ,ba,cH,dV,et,eu,dO,e){{if((!eu&&_3w(aQ.swimming,aQ.inAir,dV,et,ba,aQ.at.y,dj.scrambleUp))){(aQ.at=cH.$copy());
}else{(et=dV);
}_35(dj,aQ,ba,dO,e);
return et;
}
}
function _33(dj,aQ,ev){{(aQ.dipSpeed=$f(aQ.dipSpeed - $f(_5h(ev,0,9)*dj.landingDips)));
}
}
function _34(dj,aQ,es,dq,en,e){{(aQ.askedJump=(dq?0:$f(aQ.askedJump + e)));
(aQ.offGround=(es?0:$f(aQ.offGround + e)));
if(es){(aQ.leapt=false);
}let ew=(es||(((dj.jumpLateBy>0)&&!aQ.leapt)&&(aQ.offGround<=dj.jumpLateBy)));
let K=(dq||((dj.jumpEarlyBy>0)&&(aQ.askedJump<=dj.jumpEarlyBy)));
if(((!ew||!K)||(en>=0.5))){return false;
}(aQ.leapt=true);
(aQ.askedJump=1000);
(aQ.jumpedFrom=aQ.at.$copy());
(aQ.jumpTop=aQ.at.y);
return true;
}
}
function _35(dj,aQ,ba,dO,e){let $1;{if((((dj.stepLong>0)&&(e>0))&&!aQ.inAir)){(aQ.footfall=($1=$f(aQ.footfall + $f($f(Math.sqrt($f($f($f(ba.x*ba.x)+ $f(ba.y*ba.y))+ $f(ba.z*ba.z))))/ $f(dj.stepLong + $f($f(dj.stepLongerByPace*$f(Math.sqrt($f($f($f(ba.x*ba.x)+ $f(ba.y*ba.y))+ $f(ba.z*ba.z)))))/ e)))),_5h($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(aQ.stroke=_3x(aQ.stroke,ba,aQ.swimming));
(aQ.moving=_49(aQ.moving,dO,e));
}
}
function _36(dj,db,bT,e){let $1,$2,$3,$4;{let aa=$f(Math.sqrt($f($f($f(db.x*db.x)+ $f(db.y*db.y))+ $f(db.z*db.z))));
let ex=$f(Math.sqrt($f($f($f(bT.x*bT.x)+ $f(bT.y*bT.y))+ $f(bT.z*bT.z))));
let ey=((ex<$f(aa*0.5))?dj.stopsIn:((aa<0.009999999776482582)?dj.startsIn:($1=dj.startsIn,$2=dj.turnsRoundIn,$4=$f($f(1 - $f(_6c(db,bT)/($3=$f(aa*ex),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_5j($4))))));
if((ey<=0)){return bT;
}return _6f(db,bT,$f($f($f(dj.walkPace*dj.runTimesAsFast)/ ey)*e));
}
}
function _37(dj,dP,de){{return(dP?$f(dj.runTimesAsFast*(de?dj.runLadenShare:1)):1);
}
}
function _38(dj,aQ,ez,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let P=($1=aQ.swimming,$2=ez.hauls,$3=dj.swimPace,$4=ez.strokesHard,$5=dj.swimHardTimesAsFast,$6=ez.wearySlows,$7=ez.weary,$8=dj.walkPace,$9=_37(dj,ez.runs,ez.laden),$10=ez.going,$11=ez.crouches,$12=dj.wadePace,$13=ez.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_5j(((0.15000000596046448 !==1.100000023841858)?_5j($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let bT=_6j(ez.heading,P);
if(!aQ.inAir){(aQ.pace=_36(dj,aQ.pace,bT,e));
(aQ.fly=_6k(aQ.pace,ez.pushed));
}
else{if(((dj.steersInAir>0)&&(($15=ez.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(aQ.fly=_6f(aQ.fly,bT,$f(dj.steersInAir*e)));
}(aQ.pace=aQ.fly);
}
return _6j(aQ.fly,e);
}
}
function _39(ar,as_,at,au,ax,aA){{if((((ar<=0)||(as_<ar))||(au>0))){return 1;
}return((at>=ar)?(Number.isNaN(ax)?30:_5h(ax,4,60)):aA);
}
}
function _3a(dq){{return(Number.isNaN(dq)?30:_5h(dq,4,60));
}
}
function _3b(aE){{(aE=_5j(aE));
return $f($f(aE*aE)*$f(3 - $f(2*aE)));
}
}
function _3c(eA,e){{let dZ=_6j(eA,$f(Math.exp($f((-e)/ 0.30000001192092896))));
return(($f($f($f(dZ.x*dZ.x)+ $f(dZ.y*dZ.y))+ $f(dZ.z*dZ.z))<9.999999974752427E-07)?_6o():dZ);
}
}
function _3d(aD){{return((aD===3)?0.36000001430511475:0);
}
}
function _3e(eB,n){{return(Math.abs($f(n - eB))<0.3499999940395355);
}
}
function _3f(eC,eD,eB){{(eB.v=0);
{let co=0.05000000074505806;
for(;(co<=0.8001000285148621);(co=$f(co + 0.05000000074505806))){let cy=eD(co);
if(($f(eC - cy)>0.4000000059604645)){(eB.v=$f(co - 0.11999999731779099));
return true;
}
if((Math.abs($f(cy - eC))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _3g(aD,eb,aH){let $1;{return($1=aD,$1===1?(eb?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?aH:$throw('SwitchExpressionException'));
}
}
function _3h(eE,eF){{return $f(eF + _5h(_5l(eF,eE),(-120),120));
}
}
function _3i(aa,ab,ac,ad,ae,af,ag){{if(!ae){return 0;
}if(((aa>=2)&&ac)){return 0;
}if(((aa===1)&&ad)){return 0;
}if(((aa===3)&&!ag)){return 2;
}if(!ab){return aa;
}switch(aa){
case 0:{return(((ac||ad)||!af)?(ad?0:1):2);
}
case 1:{return((ac||!af)?0:2);
}
case 2:{return(ag?3:2);
}
default:{return 2;
}
}
}
}
function _3j(aD){{return((aD===1)?0.5:1);
}
}
function _3k(aD){{return(aD>=2);
}
}
function _3l(bc){{return $dl(Math.floor((bc*60)));
}
}
function _3m(cR,eG,eH,aV){{return $f((cR?eG:eH)*$f(1 + $f(0.25*aV)));
}
}
function _3n(eI,ea,e,eJ){let $1;{return(ea?$f(eI + $f(e / eJ)):($1=$f(eI - $f(e*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _3o(ba,am,eK){{return _6j(_6j(ba,$f(1 - $f(Math.cos($f(am*0.01745329238474369))))),_5j(eK));
}
}
function _3p(cc){{return new _13().$new_Single_Single_Single(cc.x,0,cc.z);
}
}
function _3q(dX,dS,S,eL,eM,eI){let $1,$2;{let cN=$f(($1=$f(S + eL),$2=$f(dX.y - 0.25),(($1>$2)?$1:$2))+ $f(eI*0.75));
return _6k(new _13().$new_Single_Single_Single(dX.x,$f(cN - eM),dX.z),_6j(dS,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_5j(eI)))));
}
}
function _3r(eN,eO,e){{return $f(eN + $f($f(eO - eN)*_5j($f(1 - $f(Math.exp($f((-e)/ 0.25)))))));
}
}
function _3s(dX,dY){{let dS=_6l(dX,dY);
(dS.y=0);
return(($f($f($f(dS.x*dS.x)+ $f(dS.y*dS.y))+ $f(dS.z*dS.z))>9.999999747378752E-05)?dS.normalized:_6i());
}
}
function _3t(am,eP,eQ){{return _5h($f(am - eP),(-80),(eQ?40:85));
}
}
function _3u(eR){{return $f(0.4000000059604645 - eR);
}
}
function _3v(aa,eS){{return((aa - eS)>1.5);
}
}
function _3w(eT,bP,dV,et,ba,ca,eU){let $1;{return((eT||($f(et - dV)<($1=$f($f(Math.sqrt($f($f($f(ba.x*ba.x)+ $f(ba.y*ba.y))+ $f(ba.z*ba.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((ca>=$f(et - eU))&&bP));
}
}
function _3x(eV,ba,eT){{return $f(eV + $f($f(Math.sqrt($f($f($f(ba.x*ba.x)+ $f(ba.y*ba.y))+ $f(ba.z*ba.z))))*(eT?0.8999999761581421:0.75)));
}
}
function _3y(eW,eL,ci,eM){{return $f($f($f(eW + eL)- ci)- eM);
}
}
function _3z(bO){{return _5h($f((-bO)*0.11999999731779099),0,1);
}
}
function _40(eX,eV){{return $f($f(0.03500000014901161*$f(Math.sin($f(eV*2.200000047683716))))*(eX?0.30000001192092896:1));
}
}
function _41(eT,eY,eZ,fa,fb,fc,fd,fe,ff,dW,db,fg,en){let $1;{return $f(eY*(eT?$f($f(eZ*(fa?fb:1))*$f(1 - $f(fc*fd))):($1=$f($f($f(fe*ff)*dW)*db),$f($1 + $f($f(fg - $1)*_5j(((0.15000000596046448 !==1.100000023841858)?_5j($f($f(en - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _42(ca,dV,S,eL,eM){let $1,$2;{return(ca>($1=$f(dV + 0.029999999329447746),$2=$f($f(S + eL)- eM),(($1>$2)?$1:$2)));
}
}
function _43(aF,dL){{return _5h(aF,$f((-dL)*0.41999998688697815),$f(dL*0.41999998688697815));
}
}
function _44(fh,ci,e,fi){{return _5j($f(fh +((ci>0.05000000074505806)?$f((-e)/ fi):$f(e / 3))));
}
}
function _45(en,fj,eT,eM,fk,fl){{if((en>$f(eM + fl))){return true;
}return(fj>$f(fk +(eT?(-fl):fl)));
}
}
function _46(dR,dS,fm,fn){{return _6k(_6k(new _13().$new_Single_Single_Single(dR.x,0,dR.z),_6j(dS.normalized,fm)),_6j(_6n(),fn));
}
}
function _47(bO,e,cs,bz){let $1,$2;{return($1=$f(bO - $f(cs*e)),$2=(-bz),(($1>$2)?$1:$2));
}
}
function _48(eW,S,e,fo,eL){let $1;{(eW=$f(eW + $f($f(S - eW)*_5j($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5j(fo)))))))))));
return($1=$f($f(S - eL)+ 0.05000000074505806),((eW>$1)?eW:$1));
}
}
function _49(eN,dO,e){let $1,$2;{return($1=_5j(dO.magnitude),$2=$f(1 - $f(Math.exp($f((-e)/ 0.25)))),$f(eN + $f($f($1 - eN)*_5j($2))));
}
}
function _4a(ek,fp,S,e,fq){{return(ek?S:$f(fp + $f($f(S - fp)*_5j($f(1 - $f(Math.exp($f((-e)/ fq))))))));
}
}
function _4b(d,dM,cW,dN,cs,bz,e){let $1;{return _6k(d,_6j(_6m(dM,cW),$f(($1=$f($f(cW - dN)*cs),(($1<bz)?$1:bz))*e)));
}
}
function _4c(d,cL,dL,cW,dN,cR,fr){let $1;{let r=((Math.abs(d.x)>cL)||(Math.abs(d.z)>$f(dL*0.41999998688697815)));
return(r&&(cW>($1=$f(dN +(cR?0:0.14000000059604645)),(($1>fr)?$1:fr))));
}
}
function _4d(ci,eN,e){{return $f($f(((ci>0)?0.5:0.3499999940395355)*$f(1 - eN))*e);
}
}
function _4e(am,al,eZ,ci,fh,eo,fs,ft){{let cn=$f($f($f(Math.sin($f(am*0.01745329238474369)))*al)*eZ);
if(((ci<=0)&&(am<25))){(cn=0);
}if((fh<=0)){(cn=(-1.600000023841858));
}else{if((ci>0)){(cn=$f(cn -((cn>0)?ft:fs)));
}}if(eo){(cn=1.2000000476837158);
}return cn;
}
}
function _4f(fu,en){let $1,$2;{return($2=($1=$f(en - 0.699999988079071),((0>$1)?0:$1)),((fu<$2)?fu:$2));
}
}
function _4g(eE,dO,P){{return _6j(_63(_62(0,eE,0),new _13().$new_Single_Single_Single(dO.x,0,dO.y)),P);
}
}
function _4h(bj,bd){{for(let bl of bj){{if((bl.id===bd)){return bl.asks;
}}}
return false;
}
}
function _4i(bj,bd){{for(let bl of bj){{if((bl.id===bd)){return true;
}}}
return false;
}
}
function _4j(fv){{return $f(4 + $f($f(8 - 4)*_5j($f($f(fv - 15)/ 15))));
}
}
function _4k(fw){{return((fw&8)!==0);
}
}
function _4l(fx,bk,fy,fz){{return(((fx|(bk?8:0))|(fy?16:0))|(fz?32:0));
}
}
function _4m(fw){{return((fw&32)!==0);
}
}
function _4n(fw){{return((fw&16)!==0);
}
}
function _4o(u,ba,fA,fB,fC,bE){let $1,$2;{let bK=new _12().$new($f(u.x - fA.x),$f(u.z - fA.z));
let cs=new _12().$new(ba.x,ba.z);
let b=bK.magnitude;
let f=cs.sqrMagnitude;
if((((fB<=0)||(f<1.000000013351432E-10))||(_64(bK,cs)>=0))){return ba;
}let aJ=_5j($f((-_64(bK,cs))/ f));
let ct=_67(bK,_66(cs,aJ)).magnitude;
let fD=($1=$f(b + fC),((fB<$1)?fB:$1));
if((ct>=$f(fD - 9.999999747378752E-06))){return ba;
}(bE.met=true);
let cZ=((b>9.999999747378752E-05)?_6a(bK,b):_68(cs.normalized));
let g=new _12().$new(cZ.y,(-cZ.x));
let db=cs.magnitude;
let fE=_64(cs,g);
if(((bE.side===0)||(!bE.turned&&(Math.abs(fE)>$f(0.30000001192092896*db))))){(bE.side=((fE<0)?(-1):1));
}if(($f(fE*$f(bE.side))<$f(0.800000011920929*db))){(fE=$f($f(0.800000011920929*db)*$f(bE.side)));
}let aC=_67(bK,_66(g,fE));
if((aC.magnitude<fD)){(aC=_66(aC.normalized,fD));
}let fF=_69(aC,bK);
let bz=($2=((b<fB)?fC:0),((db>$2)?db:$2));
if((fF.magnitude>bz)){(fF=_66(fF.normalized,bz));
}return new _13().$new_Single_Single_Single(fF.x,ba.y,fF.y);
}
}
function _4p(fG){{return $f(0.46000000834465027*_5j($f(2 - fG)));
}
}
function _4q(aH,fG){let $1,$2,$3,$4;{let aU=$f(Math.sqrt(($1=$f(0.5625 - $f(aH*aH)),((0>$1)?0:$1))));
let fH=$f(0.5600000023841858*($2=$f(aU / 0.75),((1<$2)?1:$2)));
return((fG<=1)?($3=$f($f(aU + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(fH - $3)*_5j(fG)))):$f(fH*($4=$f(2 - fG),((0>$4)?0:$4))));
}
}
function _4r(dz){{let by=$lower($trim(dz,[46,44,63,33,59,58]));
for(let dD of by.split($char(45))){{if(((dD.length>0)&&((((_7c.indexOf(dD)>0)||(_7d.indexOf(dD)>1))||(dD==="hundred"))||(dD==="thousand")))){return true;
}}}
return false;
}
}
function _4s(fI,u){{if((u<=$at($at(fI,0),0))){return $at($at(fI,0),1);
}{let be=1;
for(;(be<fI.length);(be=(be + 1|0))){let aR=$at(fI,(be - 1|0));
let aS=$at(fI,be);
if((u<$at(aS,0))){return($at(aR,1)+((($at(aS,1)- $at(aR,1))*(u - $at(aR,0)))/($at(aS,0)- $at(aR,0))));
}}
}
return $at($at(fI,(fI.length - 1|0)),1);
}
}
function _4t(aQ,aa){let $1;{let aR;let ec=(aQ.over?aa.over:1);
if((aQ.air==null)){return ec;
}let B=(($1=aa.air,($1 !=null&&((aR=$1),true)))?aR:0.5);
return(ec*Math.max(0,Math.min(1,((B - $at(aQ.air,0))/($at(aQ.air,1)- $at(aQ.air,0))))));
}
}
function _4u(fJ,fK){let $1,$2,$3;{let bS=(-1);
let ci=0;
{let be=0;
for(;(be<fJ.canopies.length);(be=(be + 1|0))){let aP=$at(fJ.canopies,be);
if(($at(aP,1)<($at(fK,1)+ 1))){continue;
}let ec=Math.max(0,Math.min(1,((1.25 -(($1=($at(aP,0)- $at(fK,0)),$2=($at(aP,2)- $at(fK,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(aP,3)))/ 0.65)));
if((ec>ci)){($3=[be,ec],(bS=$3[0]),(ci=$3[1]));
}}
}
return [bS,ci];
}
}
function _4v(cc){{return Math.max(0,Math.min(1,cc));
}
}
function _4w(bE,aR,aS,fL,fM){let $1;{let aD=bE.Inside(aR);
let G=bE.Inside(aS);
($1=[0,1],(fL.v=$1[0]),(fM.v=$1[1]));
{let be=0;
for(;(be<3);(be=(be + 1|0))){let fN=((be===1)?(-0.3):(-$at(bE.size,be)));
let fO=$at(bE.size,be);
let co=($at(G,be)- $at(aD,be));
if((Math.abs(co)<1E-06)){if((($at(aD,be)<fN)||($at(aD,be)>fO))){return false;
}continue;
}
let aQ=((fN - $at(aD,be))/ co);
let s=((fO - $at(aD,be))/ co);
(fL.v=Math.max(fL.v,Math.min(aQ,s)));
(fM.v=Math.min(fM.v,Math.max(aQ,s)));
}
}
return(fL.v<fM.v);
}
}
function _4x(fP){{return(16000*Math.pow(0.02812499925494194,fP));
}
}
function _4y(bE,aD){{let bS=9;
for(let co of bE.doors){{(bS=Math.min(bS,_51(co,aD)));
}}
return bS;
}
}
function _4z(fJ,fK,u){let $1,$2,$3;{let fQ=0;
for(let bE of fJ.rooms){{let fL,fM;if(!($3=_4w(bE,fK,u,($1={v:null}),($2={v:null})),(fL=$1.v),(fM=$2.v),$3)){continue;
}for(let s of [fL,fM]){{if(((s<=0)||(s>=1))){continue;
}let fR=_4y(bE,[($at(fK,0)+(($at(u,0)- $at(fK,0))*s)),($at(fK,1)+(($at(u,1)- $at(fK,1))*s)),($at(fK,2)+(($at(u,2)- $at(fK,2))*s))]);
if(bE.Holds(fK)){(fR=Math.min(fR,_4y(bE,fK)));
}(fQ=(fQ +(0.35 +(0.65*Math.max(0,Math.min(1,((fR - 0.8)/ 2.6)))))));
}
}
if(((fQ*0.75)>=1)){return 1;
}}
}
return(fQ*0.75);
}
}
function _50(cg,dc,co,cW){{if((co>=dc)){return 0;
}let eh=Math.max(0,Math.min(1,((co -(dc*0.6))/(dc*0.4))));
return(((co<=cg)?1:Math.pow((cg / co),cW))*(1 -((eh*eh)*(3 -(2*eh)))));
}
}
function _51(aR,aS){{return Math.sqrt((((($at(aR,0)- $at(aS,0))*($at(aR,0)- $at(aS,0)))+(($at(aR,1)- $at(aS,1))*($at(aR,1)- $at(aS,1))))+(($at(aR,2)- $at(aS,2))*($at(aR,2)- $at(aS,2)))));
}
}
function _52(aE,aF){{return Math.sqrt(((aE*aE)+(aF*aF)));
}
}
function _53(fP){{return Math.pow(10,(((-12)*fP)/ 20));
}
}
function _54(fS,fJ,fK,aa){let $10,$11,$12,$13,$14;{let fT,ci;const fU=(be,fW,fX,ec)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let aQ=$at(fS.sounds,be);
let fB=(aQ.place==="round");
let fV=(fB||(aQ.place==="canopy"));
let u=(fB?_59(fS,aQ,BigInt((Math.imul(be,97)+ fW|0)),fX,fK,aa):_58(fS,aQ,fW,(fX??new _y()),fK,fT,fJ));
if((u==null)){return;
}let dy=(((((aQ.level*ec)*((($1=fX)==null?null:$1.loud)??1))*(fV?(fB?1:ci):_50(aQ.near,aQ.far,_51(u,fK),aQ.steep)))*(aQ.wind?($2=aa.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_4t(aQ,aa));
if((dy<0.004)){return;
}let fP=(fV?(fY?0.75:0):_4z(fJ,fK,u));
let fZ=(((!fY&&(fT>=0))&&!fV)&&(($3=($at(u,0)- $at($at(fJ.canopies,fT),0)),$4=($at(u,2)- $at($at(fJ.canopies,fT),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(fJ.canopies,fT),3)));
(dy=(dy*(Math.pow(10,(((-12)*fP)/ 20))*(fZ?(1 +(0.25*ci)):1))));
if((dy<0.004)){return;
}let ga=(fV?0:(fY?0.12:(0.06 +((fZ?0.3:0.1)*ci))));
bo.push(($5=new _z(),($5.sound=be),($5.spot=fW),($5.k=((($6=fX)==null?null:$6.k)??0n)),($5.stroke=(fX !=null)),($5.clip=aQ.clip),($5.at=u),($5.loud=dy),($5.dull=fP),($5.wet=ga),($5.start=((($7=fX)==null?null:$7.start)??0)),($5.pitch=((($8=fX)==null?null:$8.pitch)??1)),($5.take=((($9=fX)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_4u(fJ,fK),(fT=$10[0]),(ci=$10[1]));
let fY=$list(fJ.rooms).some((v)=>((bE)=>{{return bE.Holds(fK);
}
})(v));
let bo=[];
{let be=0;
for(;(be<fS.sounds.length);(be=(be + 1|0))){let aQ=$at(fS.sounds,be);
if((aQ.walks !=null)){continue;
}let gb=fS.clips.get(aQ.clip);
if(!Number.isNaN(aQ.when)){let bU;let Y=(($11=aa.evening,($11 !=null&&((bU=$11),true)))?(bU - aQ.when):(-Infinity));
if(((Y>(-0.25))&&(Y<$at($at(gb.takes,0),1)))){fU(be,0,($12=new _y(),($12.k=BigInt(aa.jumps)),($12.start=(aa.clock - Y)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let gc=((aQ.high !=null)?_4s(aQ.high,$at(fK,1)):1);
if((gc<=0)){continue;
}{let fW=0;
for(;(fW<((($13=aQ.at)==null?null:$13.length)??((($14=aQ.paths)==null?null:$14.length)??1)));(fW=(fW + 1|0))){if((gb.takes==null)){fU(be,fW,null,((_5a(aQ.hours,aa.hour)*((aQ.wet !=null)?($at(aQ.wet,0)+(($at(aQ.wet,1)- $at(aQ.wet,0))*aa.wet)):1))*gc));
continue;
}
let gd=($most($list(gb.takes),((s)=>{{return $at(s,1);
}
}))*1.3);
for(let aW of _5b(fS,be,fW,(aa.clock - gd),(aa.clock + 0.25),aa,gc)){{if(((aW.start +($at($at(gb.takes,aW.take),1)/ aW.pitch))>aa.clock)){fU(be,fW,aW,1);
}}}
}
}
}
}
return $list($list($then($order(bo,((cc)=>{{return cc.loud;
}
}),-1),((cc)=>{{return cc.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _55(aT,aR,aS,dd){{{let cy=(((((((Math.imul((aT>>>0),374761393)>>>0)^(Math.imul((aR>>>0),668265263)>>>0))>>>0)^(Math.imul((aS>>>0),1274126177)>>>0))>>>0)^(Math.imul((dd>>>0),1103515245)>>>0))>>>0);
(cy=(Math.imul(((cy ^(cy>>>15))>>>0),2246822519)>>>0));
(cy=(Math.imul(((cy ^(cy>>>13))>>>0),3266489917)>>>0));
return(((cy ^(cy>>>16))>>>0)/ 4294967296);
}
}
}
function _56(ap,aD){let $1;{let bS=$at(ap,0);
let ct=Infinity;
{let be=1;
for(;(be<ap.length);(be=(be + 1|0))){let aR=$at(ap,(be - 1|0));
let aS=$at(ap,be);
let aE=($at(aS,0)- $at(aR,0));
let ca=($at(aS,1)- $at(aR,1));
let aF=($at(aS,2)- $at(aR,2));
let ge=((aE*aE)+(aF*aF));
let s=Math.max(0,Math.min(1,(((($at(aD,0)- $at(aR,0))*aE)+(($at(aD,2)- $at(aR,2))*aF))/((ge===0)?1:ge))));
let G=[($at(aR,0)+(aE*s)),($at(aR,1)+(ca*s)),($at(aR,2)+(aF*s))];
let gf=_51(G,aD);
if((gf<ct)){($1=[G,gf],(bS=$1[0]),(ct=$1[1]));
}}
}
return bS;
}
}
function _57(ap,aD){{return _51(_56(ap,aD),aD);
}
}
function _58(fS,aQ,fW,eV,fK,fT,fJ){{if((aQ.at !=null)){return $at(aQ.at,fW);
}if((aQ.line !=null)){return _56(aQ.line,fK);
}if((aQ.paths !=null)){let aR=$at($at(aQ.paths,fW),0);
let aS=$at($at(aQ.paths,fW),1);
return [($at(aR,0)+(($at(aS,0)- $at(aR,0))*eV.along)),($at(aR,1)+(($at(aS,1)- $at(aR,1))*eV.along)),($at(aR,2)+(($at(aS,2)- $at(aR,2))*eV.along))];
}
if((fT<0)){return null;
}let aP=$at(fJ.canopies,fT);
if((aQ.place !=="rim")){return [($at(aP,0)+(($at(fK,0)- $at(aP,0))*0.6)),$at(aP,1),($at(aP,2)+(($at(fK,2)- $at(aP,2))*0.6))];
}let da=(Math.atan2(($at(fK,2)- $at(aP,2)),($at(fK,0)- $at(aP,0)))+(2.4*(_5c(fS.seed,BigInt(fT),eV.k,9)- 0.5)));
return [($at(aP,0)+(Math.cos(da)*$at(aP,3))),($at(fK,1)- 1.4),($at(aP,2)+(Math.sin(da)*$at(aP,3)))];
}
}
function _59(fS,aQ,O,fX,fK,aa){let $1;{let aW;if(((aQ.scattered>0)&&($1=fX,($1 !=null&&((aW=$1),true))))){let da=(6.283185307179586*_5c(fS.seed,O,aW.k,9));
let gf=(aQ.scattered*(1 +(1.5*_5c(fS.seed,O,aW.k,11))));
return [($at(fK,0)+(Math.sin(da)*gf)),($at(fK,1)+(gf*((0.9*_5c(fS.seed,O,aW.k,12))- 0.35))),($at(fK,2)+(Math.cos(da)*gf))];
}
return(((aQ.air==null)||(aa.from==null))?fK:[($at(fK,0)+($at(aa.from,0)*2)),($at(fK,1)+($at(aa.from,1)*2)),($at(fK,2)+($at(aa.from,2)*2))]);
}
}
function _5a(gg,gh){{if((gg==null)){return 1;
}let cy=(((gh % 24)+ 24)% 24);
{let be=0;
for(;(be<gg.length);(be=(be + 1|0))){let aR=$at(gg,be);
let aS=$at(gg,$rem((be + 1|0),gg.length));
let gd=((($at(aS,0)- $at(aR,0))+ 24)% 24);
let bU=(((cy - $at(aR,0))+ 24)% 24);
if((gd===0)){(gd=24);
}if((bU<=gd)){return($at(aR,1)+((($at(aS,1)- $at(aR,1))*bU)/ gd));
}}
}
return 0;
}
}
function _5b(fS,be,fW,bK,aC,aa,gc){let $1,$2;{let aQ=$at(fS.sounds,be);
let gi=[];
let O=BigInt((Math.imul(be,97)+ fW|0));
let gj=(($1=aQ.paths)==null?null:$at($1,fW));
let U=((gj !=null)?(_51($at(gj,0),$at(gj,1))/ aQ.pace):((aQ.bout !=null)?$at(aQ.bout,0):0));
let fB=((U>0)?(U +((aQ.rests>=0)?aQ.rests:$at(aQ.bout,1))):0);
let ec=(((_5a(aQ.hours,aa.hour)*((aQ.wet !=null)?($at(aQ.wet,0)+(($at(aQ.wet,1)- $at(aQ.wet,0))*aa.wet)):1))*(aQ.stirred?aa.stirred:1))*gc);
let cL=(fS.clips.get(aQ.clip).takes.length>>1);
let gk=((aQ.pitch !=null)?$at(aQ.pitch,0):0.95);
let h=((aQ.pitch !=null)?$at(aQ.pitch,1):1.06);
{let aW=$l($dl(Math.floor((bK / aQ.every)))- 1n);
for(;((Number(aW)*aQ.every)<=aC);(aW=$l(aW + 1n))){let gl=((Number(aW)+(aQ.loose*_5c(fS.seed,O,aW,1)))*aQ.every);
if(((gl<bK)||(gl>aC))){continue;
}let f=0;
let gm=_5c(fS.seed,O,aW,2);
if((fB>0)){let gn=(gl +(fB*_5c(fS.seed,O,0n,3)));
let go=$dl(Math.floor((gn / fB)));
(f=((gn -(Number(go)*fB))/ U));
if((f>1)){continue;
}if((_5c(fS.seed,O,go,4)<0.5)){(f=(1 - f));
}(gm=_5c(fS.seed,O,go,5));
}
if((gm>=ec)){continue;
}gi.push(($2=new _y(),($2.spot=fW),($2.k=aW),($2.start=gl),($2.along=f),($2.take=((cL>0)?(Math.imul(Number(BigInt.asIntN(32,(aW&1n))),cL)+ $i(Math.floor((_5c(fS.seed,O,aW,6)*cL)))|0):0)),($2.pitch=(gk +((h - gk)*_5c(fS.seed,O,aW,7)))),($2.loud=(0.72 +(0.28*_5c(fS.seed,O,aW,8)))),$2));
}
}
return gi;
}
}
function _5c(aT,aR,aS,dd){{return _55(aT,Number(BigInt.asIntN(32,aR)),Number(BigInt.asIntN(32,aS)),dd);
}
}
function _5d(bc){{return((0.62 +(0.24*Math.sin(((bc*0.19)+(1.7*Math.sin((bc*0.037)))))))+(0.14*Math.sin(((bc*0.43)+ 2))));
}
}
function _5e(bF){{return Math.abs(bF);
}
}
function _5f(ca,aE){{return $f(Math.atan2(ca,aE));
}
}
function _5g(bF){{return $f(Math.ceil(bF));
}
}
function _5h(gp,gq,gr){{if((gp<gq)){(gp=gq);
}else{if((gp>gr)){(gp=gr);
}}return gp;
}
}
function _5i(gp,gq,gr){{if((gp<gq)){(gp=gq);
}else{if((gp>gr)){(gp=gr);
}}return gp;
}
}
function _5j(gp){{if((gp<0)){return 0;
}if((gp>1)){return 1;
}return gp;
}
}
function _5k(bF){{return $f(Math.cos(bF));
}
}
function _5l(gs,gt){let $1;{let gu=($1=$f(gt - gs),_5h($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((gu>180)){(gu=$f(gu - 360));
}return gu;
}
}
function _5m(gv){{return $f(Math.exp(gv));
}
}
function _5n(bF){{return $f(Math.floor(bF));
}
}
function _5o(bF){{return $i(Math.floor(bF));
}
}
function _5p(gp){{return((gp<=0.040449999272823334)?$f(gp / 12.920000076293945):$f(Math.pow($f($f(gp + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _5q(aR,aS,gp){{return((aR !==aS)?_5j($f($f(gp - aR)/ $f(aS - aR))):0);
}
}
function _5r(aR,aS,s){{return $f(aR + $f($f(aS - aR)*_5j(s)));
}
}
function _5s(aR,aS){{return((aR>aS)?aR:aS);
}
}
function _5t(aR,aS){{return((aR>aS)?aR:aS);
}
}
function _5u(aR,aS){{return((aR<aS)?aR:aS);
}
}
function _5v(gs,gt,gw){{return((Math.abs($f(gt - gs))<=gw)?gt:$f(gs + $f((($f(gt - gs)>=0)?1:(-1))*gw)));
}
}
function _5w(bF,aD){{return $f(Math.pow(bF,aD));
}
}
function _5x(s,dL){{return _5h($f(s - $f($f(Math.floor($f(s / dL)))*dL)),0,dL);
}
}
function _5y(bF){{return $i($round(bF));
}
}
function _5z(bF){{return((bF>=0)?1:(-1));
}
}
function _60(bF){{return $f(Math.sin(bF));
}
}
function _61(bF){{return $f(Math.sqrt(bF));
}
}
function _62(aE,ca,aF){{let gx=$f($f(aE*0.01745329238474369)*0.5);
let gy=$f($f(ca*0.01745329238474369)*0.5);
let gz=$f($f(aF*0.01745329238474369)*0.5);
let gA=$f(Math.sin(gx));
let gB=$f(Math.cos(gx));
let gC=$f(Math.sin(gy));
let gD=$f(Math.cos(gy));
let gE=$f(Math.sin(gz));
let gF=$f(Math.cos(gz));
return new _11().$new($f($f($f(gD*gA)*gF)+ $f($f(gC*gB)*gE)),$f($f($f(gC*gB)*gF)- $f($f(gD*gA)*gE)),$f($f($f(gD*gB)*gE)- $f($f(gC*gA)*gF)),$f($f($f(gD*gB)*gF)+ $f($f(gC*gA)*gE)));
}
}
function _63(gG,gH){{let aE=$f(gG.x*2);
let ca=$f(gG.y*2);
let aF=$f(gG.z*2);
let gI=$f(gG.x*aE);
let gJ=$f(gG.y*ca);
let gK=$f(gG.z*aF);
let gL=$f(gG.x*ca);
let gM=$f(gG.x*aF);
let gN=$f(gG.y*aF);
let cl=$f(gG.w*aE);
let gO=$f(gG.w*ca);
let cm=$f(gG.w*aF);
return new _13().$new_Single_Single_Single($f($f($f($f(1 - $f(gJ + gK))*gH.x)+ $f($f(gL - cm)*gH.y))+ $f($f(gM + gO)*gH.z)),$f($f($f($f(gL + cm)*gH.x)+ $f($f(1 - $f(gI + gK))*gH.y))+ $f($f(gN - cl)*gH.z)),$f($f($f($f(gM - gO)*gH.x)+ $f($f(gN + cl)*gH.y))+ $f($f(1 - $f(gI + gJ))*gH.z)));
}
}
function _64(gP,gQ){{return $f($f(gP.x*gQ.x)+ $f(gP.y*gQ.y));
}
}
function _65(aR,aS,s){{(s=_5j(s));
return new _12().$new($f(aR.x + $f($f(aS.x - aR.x)*s)),$f(aR.y + $f($f(aS.y - aR.y)*s)));
}
}
function _66(aR,co){{return new _12().$new($f(aR.x*co),$f(aR.y*co));
}
}
function _67(aR,aS){{return new _12().$new($f(aR.x + aS.x),$f(aR.y + aS.y));
}
}
function _68(aR){{return new _12().$new((-aR.x),(-aR.y));
}
}
function _69(aR,aS){{return new _12().$new($f(aR.x - aS.x),$f(aR.y - aS.y));
}
}
function _6a(aR,co){{return new _12().$new($f(aR.x / co),$f(aR.y / co));
}
}
function _6b(){{return new _12().$new(0,0);
}
}
function _6c(gP,gQ){{return $f($f($f(gP.x*gQ.x)+ $f(gP.y*gQ.y))+ $f(gP.z*gQ.z));
}
}
function _6d(aR,aS,s){{(s=_5j(s));
return new _13().$new_Single_Single_Single($f(aR.x + $f($f(aS.x - aR.x)*s)),$f(aR.y + $f($f(aS.y - aR.y)*s)),$f(aR.z + $f($f(aS.z - aR.z)*s)));
}
}
function _6e(gR){{return $f(Math.sqrt($f($f($f(gR.x*gR.x)+ $f(gR.y*gR.y))+ $f(gR.z*gR.z))));
}
}
function _6f(gs,gt,gS){{let aE=$f(gt.x - gs.x);
let ca=$f(gt.y - gs.y);
let aF=$f(gt.z - gs.z);
let dc=$f($f($f(aE*aE)+ $f(ca*ca))+ $f(aF*aF));
if(((dc===0)||((gS>=0)&&(dc<=$f(gS*gS))))){return gt;
}let gT=$f(Math.sqrt(dc));
return new _13().$new_Single_Single_Single($f(gs.x + $f($f(aE / gT)*gS)),$f(gs.y + $f($f(ca / gT)*gS)),$f(gs.z + $f($f(aF / gT)*gS)));
}
}
function _6g(gp){{let cb=_6e(gp);
return((cb>9.999999747378752E-06)?_6m(gp,cb):_6o());
}
}
function _6h(){{return new _13().$new_Single_Single_Single(0,(-1),0);
}
}
function _6i(){{return new _13().$new_Single_Single_Single(0,0,1);
}
}
function _6j(aR,co){{return new _13().$new_Single_Single_Single($f(aR.x*co),$f(aR.y*co),$f(aR.z*co));
}
}
function _6k(aR,aS){{return new _13().$new_Single_Single_Single($f(aR.x + aS.x),$f(aR.y + aS.y),$f(aR.z + aS.z));
}
}
function _6l(aR,aS){{return new _13().$new_Single_Single_Single($f(aR.x - aS.x),$f(aR.y - aS.y),$f(aR.z - aS.z));
}
}
function _6m(aR,co){{return new _13().$new_Single_Single_Single($f(aR.x / co),$f(aR.y / co),$f(aR.z / co));
}
}
function _6n(){{return new _13().$new_Single_Single_Single(0,1,0);
}
}
function _6o(){{return new _13().$new_Single_Single_Single(0,0,0);
}
}
function _6p(f,gU){{let fN=0;
let fO=(f.length - 1|0);
{while((((fO - fN|0)>1))){let gV=((fN + fO|0)/ 2|0);
if(($at(f,gV)<=gU)){(fN=gV);
}else{(fO=gV);
}}
}
let dl=$f($at(f,fO)- $at(f,fN));
return [fN,((dl>9.999999747378752E-06)?$f($f(gU - $at(f,fN))/ dl):0)];
}
}
function _6q(fK,bK,gW){let $1,$2,$3,$4,$5,$6;{let gk=0;
let h=0;
let ge=0;
for(let gX of _7e){{let gY=Math.cos(gX);
(gk=(gk +(gY*($1=_6r(fK,_6v(bK,gX,0.05999999865889549),45,gW),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(gY*($3=_6r(fK,_6v(bK,gX,0.5),45,gW),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(ge=(ge + gY));
}
}
let fV=(((gk*0.6200000047683716)+(h*0.3799999952316284))/ ge);
let cZ=_6r(fK,_6v(bK,3.141592653589793,0.05999999865889549),9,gW);
let gZ=((Math.sqrt((_6u(fK,bK,1.5707963267948966,gW)*_6u(fK,bK,(-1.5707963267948966),gW)))*fV)*($5=Math.max(0,Math.min(1,cZ)),(($5*$5)*(3 -(2*$5)))));
let q=_6s(fK,_6v(bK,0,0),gW);
let E=q;
{let aW=1;
for(;(aW<4);(aW=(aW + 1|0))){(E=(E + _6s(fK,_6v(bK,((aW*0.5)*3.141592653589793),0),gW)));
}}
return($6=new _14(),($6.open=fV),($6.squeezed=gZ),($6.over=(E / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*fV))*(1 +(0.75*gZ)))*(1 +((0.3499999940395355*q)*fV)))*(1 -((0.5*(1 - cZ))*fV)))),$6);
}
}
function _6r(fK,da,bz,gW){{return(Math.min(bz,gW(fK,da,bz))/ bz);
}
}
function _6s(fK,da,gW){let $1,$2;{if((gW(fK,da,3)<3)){return 0;
}let bD=[($at(fK,0)+($at(da,0)*3)),($at(fK,1)+($at(da,1)*3)),($at(fK,2)+($at(da,2)*3))];
return($1=_6r(bD,[0,(-1),0],40,gW),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _6t(cc){{let aP=Math.max(0,Math.min(1,cc));
return((aP*aP)*(3 -(2*aP)));
}
}
function _6u(fK,bK,gX,gW){let $1;{let ha=0;
for(let gf of _7f){{(ha=(ha +(1 - _6r(fK,_6v(bK,(gX + gf),0),24,gW))));
}}
return($1=Math.max(0,Math.min(1,((ha / _7f.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _6v(bK,gX,aH){{let aQ=Math.sin(gX);
let aP=Math.cos(gX);
let aU=Math.cos(aH);
return [((($at(bK,0)*aP)+($at(bK,2)*aQ))*aU),Math.sin(aH),((($at(bK,2)*aP)-($at(bK,0)*aQ))*aU)];
}
}
function _6w(E){let $1;{return($1=$f(_5h(E,2,600)/ 10),$f(Math.pow($1,0.14300000667572021)));
}
}
function _6x(aR,aS){{return $f($f(((aR>aS)?aR:aS)+ 0.05000000074505806)/ $f(((aR<aS)?aR:aS)+ 0.05000000074505806));
}
}
function _6y(ap,p){let $1,$2,$3,$4,$5;{let hb=new _17();
let bo=ap.words;
let hc=ap.wide;
let hd=ap.space;
let dZ=(-hd);
for(let he of hc){{(dZ=$f(dZ + $f(he + hd)));
}}
let aE=0;
let hf=(-1);
let dz=0;
let hg=0;
let hh=0;
let hi=0;
{let be=0;
for(;(be<bo.length);(be=(be + 1|0))){let hj=((be>0)&&_71($at(bo,(be - 1|0))));
if(hj){(hg=(hg + 1|0));
}if((((hf<0)||($f($f(aE + hd)+ $at(hc,be))>p))||((hj&&(aE>$f(p*0.44999998807907104)))&&(dZ>$f(p*0.30000001192092896))))){if(((hf>=0)&&hj)){(hh=(hh + 1|0));
}(hf=(hf + 1|0));
hb.rows.push(0);
(aE=(-hd));
(hi=0);
}
(aE=$f(aE + hd));
let hk=((_22($at(bo,be))>0)?dz:($1=(dz - 1|0),((0>$1)?0:$1)));
hb.parts.push(($2=new _1a(),($2.row=hf),($2.word=hk),($2.from=aE),($2.to=$f(aE + $at(hc,be))),$2));
if((ap.advance==null)){(aE=$f(aE + $at(hc,be)));
}else{for(let aP of $chars($at(bo,be))){{hb.letters.push(($3=new _18(),($3.c=aP),($3.x=aE),($3.row=hf),($3.word=hk),($3.part=be),$3));
(aE=$f(aE + ap.advance(aP)));
}
}
}$put(hb.rows,hf,aE);
(dZ=$f(dZ - $f($at(hc,be)+ hd)));
(hi=(hi + 1|0));
if((_22($at(bo,be))>0)){(dz=(dz + 1|0));
}}
}
(hb.lines=hb.rows.length);
for(let bE of hb.rows){{(hb.wide=($4=hb.wide,(($4>bE)?$4:bE)));
}}
if((hb.lines>1)){(hb.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(hb.rows,1,$at)/ hb.wide)),((0>$5)?0:$5))+((hi<2)?0.30000001192092896:0))+(((hg>0)&&(hh===0))?0.25:0)));
}return hb;
}
}
function _6z(gU,cQ,bG){let $1;{let aW=$at(_7h,_5i(bG,0,(_7h.length - 1|0)));
return _5h($f($f(0.05999999865889549*aW)/ $f($f(2*((gU>0.10000000149011612)?gU:0.10000000149011612))*cQ)),($1=$f(0.026000000536441803*aW),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _70(hl,hm){let $1;{return($1=$f($f($f(hl + 0.05000000074505806)/ $at(_7i,_5i(hm,0,(_7i.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _71(dz){let $1;{return($1=$back(dz,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _72(df,Z){{return $f($f(Z + $f($f(df.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _73(aP){{return $f($f($f(0.2125999927520752*aP.linear.r)+ $f(0.7152000069618225*aP.linear.g))+ $f(0.0722000002861023*aP.linear.b));
}
}
function _74(dp,hn){let $1;{let he=($1=new _19(),($1.words=dp.split($char(32)).filter((v)=>v)),($1.space=$f(hn(32)*1.100000023841858)),($1.advance=hn),$1);
(he.wide=$made(he.words.length,()=>0));
{let be=0;
for(;(be<he.words.length);(be=(be + 1|0))){for(let aP of $chars($at(he.words,be))){{$put(he.wide,be,$f($at(he.wide,be)+ hn(aP)));
}}
}}
return he;
}
}
function _75(ap,bz){let $1,$2,$3;{const fU=(p)=>{{let aS=_6y(ap,p);
if(((aS.wide<=$f(((bz>ho)?bz:ho)+ 9.999999747378752E-05))&&!bo.some((v)=>((cq)=>{{return((cq.lines===aS.lines)&&(Math.abs($f(cq.wide - aS.wide))<0.0010000000474974513));
}
})(v)))){bo.push(aS);
}return;
}
};
let bo=[];
let ho=0;
let ge=_6y(ap,1000000).wide;
for(let he of ap.wide){{(ho=((ho>he)?ho:he));
}}
for(let aB of _7j){{let ep=($1=((aB<bz)?aB:bz),((ho>$1)?ho:$1));
fU($f(ep + 0.0010000000474974513));
fU($f(($3=($2=$f($f(ge / $f(Math.ceil($f(ge / ep))))*1.1200000047683716),((ep<$2)?ep:$2)),((ho>$3)?ho:$3))+ 0.0010000000474974513));
}
}
return bo;
}
}
function _76(df,bz,hn){{return _75(_74(df,hn),bz);
}
}
function _77(aR,cw){{let aQ=0;
for(let aS of cw){{if(((Math.abs($f(aR.x - aS.x))<$f($f(aR.w + aS.w)- 9.999999974752427E-07))&&(Math.abs($f(aR.y - aS.y))<$f($f(aR.h + aS.h)- 9.999999974752427E-07)))){(aQ=$f(aQ + $f($f(aR.Over(aS)*aS.much)+ 9.999999974752427E-07)));
}}}
return aQ;
}
}
function _78(aR,by,aS,cM){let $1,$2,$3,$4,$5;{return(($f(aR - by)>=$f($f(aS + cM)- 9.999999747378752E-06))?($1=new _1c(),($1.s=1),($1.gap=($2=$f($f($f(aR - by)- aS)- cM),((0>$2)?0:$2))),$1):(($f(aR + by)<=$f($f(aS - cM)+ 9.999999747378752E-06))?($3=new _1c(),($3.s=(-1)),($3.gap=($4=$f($f($f(aS - cM)- aR)- by),((0>$4)?0:$4))),$3):($5=new _1c(),($5.gap=$f($f(aR - aS)/ cM)),$5)));
}
}
let _79=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _7a=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _7b=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _7c=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _7d=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _7e=[(-0.7),(-0.35),0,0.35,0.7];
let _7f=[(-0.3),0,0.3];
let _7g=[25,60,110,170];
let _7h=[1,1.2000000476837158,1.4500000476837158,1.75];
let _7i=[10.5,13,17];
let _7j=[5,6.5,8,9.5,11,13,15,17.5,20];
let _7k=new _12().$new(0.10000000149011612,0.12999999523162842);
let _7l=new _12().$new(0.12999999523162842,0.17000000178813934);
let _7m=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_22,Beats:_1x,Seconds:_1z};
export const TownHearing$={Most:12,Salted:97,Luck:_55,ShareAt:_5a,Along:_4s,Fall:_50,Cutoff:_4x,CapOver:_4u,OffLine:_57,WindAt:_5d,Strokes:_5b,Heard:_54};
export const WindByShape$={Lee:45,At:_6q};
export const TownShape_Room$={make:(...a)=>new _t().$new(...a),fresh:()=>new _t()};
export const SittingAsks$={fresh:()=>new _n()};
export const SitTogether$={make:(...a)=>new _m().$new(...a),fresh:()=>new _m()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _i()};
export const SitAsked$={fresh:()=>new _k()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_4l,Roused:_4m,Asks:_4k,Told:_4n};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _7h;},get Contrast(){return _7i;},Several_String_Single_FuncOfCharSingle:_76,Several_Line_Single:_75,Lasts:_72,CapitalAt:_6z,LightOf:_73,Against:_6x,Darkest:_70};
export const WordsLaid_Line$={fresh:()=>new _19()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _7k;},get Skull(){return _7l;},fresh:()=>new _1b()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _1d().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _1d()};
export const PersonTurns$={Soft:_3b};
export const FaceNear$={fresh:()=>new _a()};
export const SolidWalk$={FaceKept:_4q,fresh:()=>new _o()};
export const WalkedLine$={At:_6p};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1s,GivesTo:_1r};
export const Color$={fresh:()=>new _10()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _13().$new_Single_Single_Single(...a),fresh:()=>new _13()};
export const OneBody$={Numbers:_25,Ladders:_23};
export const LadderWalk$={fresh:()=>new _e()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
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
export const TownStride$={Slope:55,make:(...a)=>new _x().$new(...a),fresh:()=>new _x()};
export const Vector2$={make:(...a)=>new _12().$new(...a),fresh:()=>new _12()};
export const RopeBridge$={make:(...a)=>new _j().$new(...a),fresh:()=>new _j()};
export const BridgeCrew$={fresh:()=>new _3()};
export const ClothWing$={make:(...a)=>new _9().$new(...a),Stalled:_1n,SteadySpeed:_1p,SteadySink:_1o,Glide:_1j,fresh:()=>new _9()};
export const WingAir$={ByHeight:_6w,fresh:()=>new _15()};
export const CityMurmur$={fresh:()=>new _7()};
export const TownNow$={fresh:()=>new _r()};
export const TownShape$={fresh:()=>new _s()};
export const TownSounds$={fresh:()=>new _u()};
export const TownSounds_Clip$={fresh:()=>new _v()};
export const TownSounds_Sound$={fresh:()=>new _w()};
