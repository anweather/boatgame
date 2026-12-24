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
const $code=(s,i)=>(i>=0&&i<s.length?s.charCodeAt(i):$throw('IndexOutOfRangeException'));
const $getOrAdd=(d,k,make)=>{if(!d.has(k))d.add(k,make(k));return d.get(k);};
const $removeAll=(a,gone)=>{let k=0;for(let i=0;i<a.length;i++)if(!gone(a[i]))a[k++]=a[i];const n=a.length - k;a.length=k;return n;};
const $l=(v)=>BigInt.asIntN(64,v);
const $dl=(v)=>(v>=-9223372036854775808&&v<9223372036854775808?BigInt(Math.trunc(v)):-9223372036854775808n);
const $lf=(v)=>$f(Number(v>-9007199254740992n&&v<9007199254740992n?v:((v>>11n)|(v&2047n?1n:0n))<<11n));
const $ldiv=(a,b,rest)=>(b===0n?$throw('DivideByZeroException'):b===-1n&&a===-9223372036854775808n?$throw('OverflowException'):rest?a % b:a / b);
const $u=(v)=>(v>-1&&v<4294967296?Math.trunc(v)>>>0:$throw('a number too large for a uint'));
const $h64={h:0,l:0};
const $high=(a,b)=>{
const c=a&65535,d=a>>>16,e=b&65535,f=b>>>16,low=Math.imul(c,e)>>>0,one=d*e +(low>>>16),two=c*f +(one&65535);
return(d*f + Math.floor(one / 65536)+ Math.floor(two / 65536))|0;
};
const $folds=(n,h,l)=>{
if(!Number.isSafeInteger(n))$throw('a place in the hash too far for a page');
const a=n|0,b=Math.floor(n / 4294967296)|0;
$h64.l ^=Math.imul(a,l);
$h64.h ^=($high(a>>>0,l)+ Math.imul(a,h)+ Math.imul(b,l))|0;
};
const $stirs=(h,l)=>{
const a=$h64.l ^($h64.h>>>1),b=$h64.h;
$h64.l=Math.imul(a,l);
$h64.h=($high(a>>>0,l)+ Math.imul(a,h)+ Math.imul(b,l))|0;
};
const $wide=()=>{$stirs(4283543511,3981806797);$stirs(3301882366,444984403);return(($h64.l ^($h64.h>>>1))&16777215)/ 16777216;};
const $storm=(seed,i,j,g,salt)=>{$h64.h=$h64.l=0;$folds(seed,2654435769,2135587861);$folds(Number(i),3266489917,668265295);$folds(Number(j),374761393,2654435833);$folds(Number(g),3605593784,1717173651);$folds((salt + 1)|0,668265263,374761413);return $wide();};
const $calm=(seed,i,j,g,salt)=>{$h64.h=$h64.l=0;$folds(seed,2692095332,2025677871);$folds(Number(i),3875765969,2696161499);$folds(Number(j),2394712816,2626209507);$folds(Number(g),1486448076,1966558403);$folds((salt + 1)|0,495865383,3296531023);return $wide();};
const $fog=(seed,i,j,g,n,salt)=>{$h64.h=$h64.l=0;$folds(seed,2654435769,2135587861);$folds(Number(i),3266489917,668265295);$folds(Number(j),374761393,2654435833);$folds(Number(g),668265263,374761413);$folds(Number(n),3605593784,1717173651);$folds((salt + 1)|0,4283543511,3981806797);return $wide();};
const $longMax=(a,b)=>(a>b?a:b);
const $longMin=(a,b)=>(a<b?a:b);
const $clamped=(v,lo,hi)=>(lo>hi?$throw('ArgumentException'):v<lo?lo:v>hi?hi:v);
const $lazy=(makes)=>({value(){if(makes){this.kept=makes();makes=null;}return this.kept;}});
const $within=(a,from,n)=>(from<0||n<0||from + n>a.length?$throw('ArgumentException'):null);
const $lay=(a,i,v)=>(a[i] !==null&&a[i]?.$set?a[i].$set(v):(a[i]=v));
const $copies=(a,i,b,j,n,shares)=>{$within(a,i,n),$within(b,j,n);const v=a.slice(i,i + n);if(shares)for(let k=0;k<n;k++)v[k]=$copy(v[k]);for(let k=0;k<n;k++)$lay(b,j + k,v[k]);};
const $sized=(a,n,none,shares)=>$made(n,none).map((v,i)=>(a&&i<a.length?(shares?$copy(a[i]):a[i]):v));
const $less=(a,b)=>(a<b?-1:a>b?1:a===b?0:a !==a?(b !==b?0:-1):1);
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
const $turns=(from,to,does)=>{let wrong=null;for(let i=from;i<to;i++)try{does(i);}catch(e){wrong??=e;}if(wrong)$throw(`AggregateException:${wrong.message}`);};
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
this.kept[i]={Key:k,Value};
return Value;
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
constructor(){this.any=false;this.at=new _1h();this.heat=0;}
$copy(){const o=new _0();o.any=this.any;o.at=$copy(this.at);o.heat=this.heat;return o;}
$set(o){this.any=o.any;this.at=$copy(o.at);this.heat=o.heat;}
}
class _1{
constructor(){this.g=0n;this.hourShift=0;this.i=0n;this.j=0n;this.pace=new _o();this.seed=0;}
$copy(){const o=new _1();o.g=this.g;o.hourShift=this.hourShift;o.i=this.i;o.j=this.j;o.pace=$copy(this.pace);o.seed=this.seed;return o;}
$set(o){this.g=o.g;this.hourShift=o.hourShift;this.i=o.i;this.j=o.j;this.pace=$copy(o.pace);this.seed=o.seed;}
$new(a,b,c,d,e,f){{(this.seed=a);
(this.hourShift=f);
(this.i=b);
(this.j=c);
(this.g=d);
(this.pace=_5i(e));
}
return this;}
}
class _2{
constructor(){this.lasts=0;this.start=0;}
$copy(){const o=new _2();o.lasts=this.lasts;o.start=this.start;return o;}
$set(o){this.lasts=o.lasts;this.start=o.start;}
}
class _3{
constructor(){}
}
class _4 extends _3{
constructor(){super();}
get Name(){{return "calm";
}
}
get Order(){{return 50;
}
}
get Settings(){{return [_c7,_c8,_c9,_ca,_cb];
}
}
}
class _5 extends _3{
constructor(){super();}
get Name(){{return "fair-start";
}
}
get Order(){{return 90;
}
}
get Settings(){{return [_cn];
}
}
}
class _6{
constructor(){this.deep=0;this.ease=0;this.fog=0;this.haze=0;this.why=0;}
$copy(){const o=new _6();o.deep=this.deep;o.ease=this.ease;o.fog=this.fog;o.haze=this.haze;o.why=this.why;return o;}
$set(o){this.deep=o.deep;this.ease=o.ease;this.fog=o.fog;this.haze=o.haze;this.why=o.why;}
}
class _7{
constructor(){this.a=new _6();this.arrives=0;this.hides=0;this.inside=false;}
$copy(){const o=new _7();o.a=$copy(this.a);o.arrives=this.arrives;o.hides=this.hides;o.inside=this.inside;return o;}
$set(o){this.a=$copy(o.a);this.arrives=o.arrives;this.hides=o.hides;this.inside=o.inside;}
}
class _8 extends _3{
constructor(){super();}
get Name(){{return "fog";
}
}
get Order(){{return 60;
}
}
get Settings(){{return [_co,_cp,_cq,_cr,_cs,_ct];
}
}
}
class _9{
constructor(){this.g=0n;this.hourShift=0;this.i=0n;this.j=0n;this.pace=new _o();this.seed=0;this.x=0n;this.z=0n;}
$copy(){const o=new _9();o.g=this.g;o.hourShift=this.hourShift;o.i=this.i;o.j=this.j;o.pace=$copy(this.pace);o.seed=this.seed;o.x=this.x;o.z=this.z;return o;}
$set(o){this.g=o.g;this.hourShift=o.hourShift;this.i=o.i;this.j=o.j;this.pace=$copy(o.pace);this.seed=o.seed;this.x=o.x;this.z=o.z;}
$new(a,b,c,d,g,h,e,f){e=$copy(e);{(this.seed=a);
(this.i=b);
(this.j=c);
(this.g=d);
(this.x=g);
(this.z=h);
(this.hourShift=f);
(e.weatherStart=0);
e.set_Item(_c7,0);
(e=_5i(e.$copy()).$copy());
e.set_Item(_e0,0);
(this.pace=e.$copy());
}
return this;}
}
class _a{
constructor(){this.g=0n;this.hourShift=0;this.i=0n;this.j=0n;this.pace=new _o();this.seed=0;}
$copy(){const o=new _a();o.g=this.g;o.hourShift=this.hourShift;o.i=this.i;o.j=this.j;o.pace=$copy(this.pace);o.seed=this.seed;return o;}
$set(o){this.g=o.g;this.hourShift=o.hourShift;this.i=o.i;this.j=o.j;this.pace=$copy(o.pace);this.seed=o.seed;}
$new(a,b,c,d,e,f){e=$copy(e);{(this.seed=a);
(this.i=b);
(this.j=c);
(this.g=d);
(this.hourShift=f);
(e.weatherStart=0);
e.set_Item(_c7,0);
(e=_5i(e.$copy()).$copy());
e.set_Item(_e0,0);
(this.pace=e.$copy());
}
return this;}
}
class _b{
constructor(){this.drift=new _1h();this.lasts=0;this.start=0;this.why=0;}
$copy(){const o=new _b();o.drift=$copy(this.drift);o.lasts=this.lasts;o.start=this.start;o.why=this.why;return o;}
$set(o){this.drift=$copy(o.drift);this.lasts=o.lasts;this.start=o.start;this.why=o.why;}
}
class _c{
constructor(){this.own=new _1h();this.rain=0;this.storm=0;}
$copy(){const o=new _c();o.own=$copy(this.own);o.rain=this.rain;o.storm=this.storm;return o;}
$set(o){this.own=$copy(o.own);this.rain=o.rain;this.storm=o.storm;}
$new(i,j,k){{(this.own=i);
(this.rain=j);
(this.storm=k);
}
return this;}
}
class _d{
constructor(){this.g=0n;this.i=0n;this.j=0n;this.key=new _a();this.site=new _1h();}
$copy(){const o=new _d();o.g=this.g;o.i=this.i;o.j=this.j;o.key=$copy(this.key);o.site=$copy(this.site);return o;}
$set(o){this.g=o.g;this.i=o.i;this.j=o.j;this.key=$copy(o.key);this.site=$copy(o.site);}
$new(l,b,c,d,m){{(this.key=l);
(this.i=b);
(this.j=c);
(this.g=d);
(this.site=m);
}
return this;}
}
class _e extends _3{
constructor(){super();}
get Name(){{return "front-squalls";
}
}
get Order(){{return 80;
}
}
get Settings(){{return [_d8];
}
}
}
class _f{
constructor(){this.back=0;this.up=0;}
$copy(){const o=new _f();o.back=this.back;o.up=this.up;return o;}
$set(o){this.back=o.back;this.up=o.up;}
Or(n){let $1,$2,$3,$4,$5;{return($1=new _f(),($1.up=($2=this.up,$3=n.up,(($2>$3)?$2:$3))),($1.back=($4=this.back,$5=n.back,(($4>$5)?$4:$5))),$1);
}
}
Times(o){let $1;{return($1=new _f(),($1.up=$f(this.up*o)),($1.back=$f(this.back*o)),$1);
}
}
}
class _g{
constructor(){this.at=new _1h();this.gale=0;this.lead=0;this.moves=0;this.radius=0;this.ran=0;this.size=0;this.way=new _1h();}
$copy(){const o=new _g();o.at=$copy(this.at);o.gale=this.gale;o.lead=this.lead;o.moves=this.moves;o.radius=this.radius;o.ran=this.ran;o.size=this.size;o.way=$copy(this.way);return o;}
$set(o){this.at=$copy(o.at);this.gale=o.gale;this.lead=o.lead;this.moves=o.moves;this.radius=o.radius;this.ran=o.ran;this.size=o.size;this.way=$copy(o.way);}
}
class _h{
constructor(){this.centre=new _1h();this.peak=0;this.radius=0;this.reefAt=0;this.rough=0;this.stretch=0;this.turn=0;}
$copy(){const o=new _h();o.centre=$copy(this.centre);o.peak=this.peak;o.radius=this.radius;o.reefAt=this.reefAt;o.rough=this.rough;o.stretch=this.stretch;o.turn=this.turn;return o;}
$set(o){this.centre=$copy(o.centre);this.peak=o.peak;this.radius=o.radius;this.reefAt=o.reefAt;this.rough=o.rough;this.stretch=o.stretch;this.turn=o.turn;}
$new(p,q,r,s,t,u,v){{(this.centre=p);
(this.radius=q);
(this.stretch=r);
(this.turn=s);
(this.rough=t);
(this.reefAt=u);
(this.peak=v);
}
return this;}
get LandReach(){{return $f($f(this.radius*this.stretch)*$f(1 + this.rough));
}
}
Local(w){{let x=_9o(w,this.centre);
let y=$f(Math.cos(this.turn));
let z=$f(Math.sin(this.turn));
return new _1h().$new($f($f($f(x.x*y)+ $f(x.y*z))/ this.stretch),$f($f((-x.x)*z)+ $f(x.y*y)));
}
}
get ShoreRadius(){{return((this.radius>0)?this.radius:this.reefAt);
}
}
}
class _i{
constructor(){this.plan=null;}
$copy(){const o=new _i();o.plan=this.plan;return o;}
$set(o){this.plan=o.plan;}
get Extent(){{return _49().Extent(this);
}
}
$new(A){{(this.plan=A);
}
return this;}
get Village(){{return _49().Village(this);
}
}
get VillageWay(){{return _49().VillageWay(this);
}
}
get centre(){{return _49().Centre(this);
}
}
get kind(){{return _49().KindOf(this);
}
}
get peak(){{return _49().Peak(this);
}
}
}
class _j extends _3{
constructor(){super();}
get Name(){{return "breezes";
}
}
get Order(){{return 40;
}
}
get Settings(){{return [_db,_dc,_dd,_de,_df,_dg,_dh,_di,_dj];
}
}
}
class _k{
constructor(){this.breeze=new _1h();this.fromShore=0;this.island=new _i();this.land=0;this.sea=0;this.share=0;}
$copy(){const o=new _k();o.breeze=$copy(this.breeze);o.fromShore=this.fromShore;o.island=$copy(this.island);o.land=this.land;o.sea=this.sea;o.share=this.share;return o;}
$set(o){this.breeze=$copy(o.breeze);this.fromShore=o.fromShore;this.island=$copy(o.island);this.land=o.land;this.sea=o.sea;this.share=o.share;}
}
class _l{
constructor(){this.any=false;this.city=new _1h();this.home=new _1h();}
$copy(){const o=new _l();o.any=this.any;o.city=$copy(this.city);o.home=$copy(this.home);return o;}
$set(o){this.any=o.any;this.city=$copy(o.city);this.home=$copy(o.home);}
get Across(){{return new _1h().$new((-this.Way.y),this.Way.x);
}
}
Beyond(B){let $1;{return(this.any?new _l().$new_Vector2_Vector2_Boolean(_9m(this.home,_9k(this.Way,($1=_9o(this.city,this.home).magnitude,((B<$1)?B:$1)))),this.city,true):this);
}
}
$new_Vector2_Vector2_Boolean(C,D,E){{(this.home=C);
(this.city=(E?_bv(D,C):C));
(this.any=E);
}
return this;}
$new_Boolean_Vector2_Vector2(E,C,D){{(this.home=C);
(this.city=D);
(this.any=E);
}
return this;}
Nearest(F){{(F=_bv(F,this.home));
let G=_9o(this.city,this.home);
let H=((G.sqrMagnitude>1)?_90($f(_9i(_9o(F,this.home),G)/ G.sqrMagnitude)):0);
return _9m(this.home,_9k(G,H));
}
}
Off(F){{return(this.any?_9o(_bv(F,this.home),this.Nearest(F)).magnitude:Infinity);
}
}
get Way(){{return((this.any&&(_9o(this.city,this.home).sqrMagnitude>1))?_9o(this.city,this.home).normalized:_9r());
}
}
}
class _m extends _3{
constructor(){super();}
get Name(){{return "moon";
}
}
get Order(){{return 96;
}
}
get Settings(){{return [_dl];
}
}
}
class _n{
constructor(){this.flag=null;this.what=null;}
$copy(){const o=new _n();o.flag=this.flag;o.what=this.what;return o;}
$set(o){this.flag=o.flag;this.what=o.what;}
$new(I,J){{(this.flag=("-" +(I??'')));
(this.what=J);
}
return this;}
}
class _o{
constructor(){this.dayMinutes=0;this.dials=new _1q();this.startHour=0;this.weatherPace=0;this.weatherStart=0;}
$copy(){const o=new _o();o.dayMinutes=this.dayMinutes;o.dials=$copy(this.dials);o.startHour=this.startHour;o.weatherPace=this.weatherPace;o.weatherStart=this.weatherStart;return o;}
$set(o){this.dayMinutes=o.dayMinutes;this.dials=$copy(o.dials);this.startHour=o.startHour;this.weatherPace=o.weatherPace;this.weatherStart=o.weatherStart;}
ClockDays(K,f){{return((K / this.DaySeconds)+($f(this.startHour + f)/ 24));
}
}
get DaySeconds(){{return(this.dayMinutes*60);
}
}
Days(K,f){let $1,$2,$3,$4,$5,$6,$7,$8;{return($1=this.Sun,$2=this.ClockDays(K,f),((($1.slow>0)&&(($1.slow<1)||($1.longer>0)))?($3=((Math.floor((($2*24)/ 12))*12)+ 6),$4=((($2 - Math.floor($2))<0.5)?(-$1.longer):$1.longer),$5=((($2*24)- $3)-(false?0:$4)),$6=Math.abs($5),$7=(((($2 - Math.floor($2))<0.5)===($5<0))?$1.quickNight:$1.quick),$8=(false?$1.Clock($6,$7):$1.Sky($6,$7)),((($3 +(false?$4:0))+(($5<0)?(-$8):$8))/ 24)):$2));
}
}
DaysAt(K,f,L){let $1,$2,$3,$4,$5,$6,$7,$8;{return($1=this.Sun,$2=(this.ClockDays(K,f)+($round(($f($f(24*_by(_eu.x,L.x))/ 240000)*3600))/ 86400)),((($1.slow>0)&&(($1.slow<1)||($1.longer>0)))?($3=((Math.floor((($2*24)/ 12))*12)+ 6),$4=((($2 - Math.floor($2))<0.5)?(-$1.longer):$1.longer),$5=((($2*24)- $3)-(false?0:$4)),$6=Math.abs($5),$7=(((($2 - Math.floor($2))<0.5)===($5<0))?$1.quickNight:$1.quick),$8=(false?$1.Clock($6,$7):$1.Sky($6,$7)),((($3 +(false?$4:0))+(($5<0)?(-$8):$8))/ 24)):$2));
}
}
HourAt_Double_Single(K,f){{return $f(((this.Days(K,f)% 1)*24));
}
}
HourAt_Double_Single_Vector2(K,f,L){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18;{let M=this.Sun;
return($1=this.HourAt_Double_Single(K,f),$2=$f($f(24*_by(_eu.x,L.x))/ 240000),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($17=$f((($10=(((($3=($1 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($4=((Math.floor((($3*24)/ 12))*12)+ 6),$5=((($3 - Math.floor($3))<0.5)?(-M.longer):M.longer),$6=((($3*24)- $4)-(true?0:$5)),$7=Math.abs($6),$8=(((($3 - Math.floor($3))<0.5)===($6<0))?M.quickNight:M.quick),$9=(true?M.Clock($7,$8):M.Sky($7,$8)),((($4 +(true?$5:0))+(($6<0)?(-$9):$9))/ 24)):$3))*24)+ $2)/ 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($11=((Math.floor((($10*24)/ 12))*12)+ 6),$12=((($10 - Math.floor($10))<0.5)?(-M.longer):M.longer),$13=((($10*24)- $11)-(false?0:$12)),$14=Math.abs($13),$15=(((($10 - Math.floor($10))<0.5)===($13<0))?M.quickNight:M.quick),$16=(false?M.Clock($14,$15):M.Sky($14,$15)),((($11 +(false?$12:0))+(($13<0)?(-$16):$16))/ 24)):$10))*24)),_8z($f($17 - $f($f(Math.floor($f($17 / 24)))*24)),0,24)):($18=$f($1 + $2),_8z($f($18 - $f($f(Math.floor($f($18 / 24)))*24)),0,24))));
}
}
get Sun(){{return new _w().$new(this.get_Item(_es),0,this.get_Item(_et));
}
}
Weather(K){{return((K*this.weatherPace)+ this.weatherStart);
}
}
WorldAt(N){{return((N - this.weatherStart)/ this.weatherPace);
}
}
WorldOf(O,f,L){let $1,$2,$3,$4,$5,$6;{let M=this.Sun;
return((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?(((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($1=((Math.floor(((O*24)/ 12))*12)+ 6),$2=(((O - Math.floor(O))<0.5)?(-M.longer):M.longer),$3=(((O*24)- $1)-(true?0:$2)),$4=Math.abs($3),$5=((((O - Math.floor(O))<0.5)===($3<0))?M.quickNight:M.quick),$6=(true?M.Clock($4,$5):M.Sky($4,$5)),((($1 +(true?$2:0))+(($3<0)?(-$6):$6))/ 24)):O)- this.ClockDays(0,f))-($round(($f($f(24*_by(_eu.x,L.x))/ 240000)*3600))/ 86400)):(O - this.DaysAt(0,f,L)))*this.DaySeconds);
}
}
get_Item(P){{return this.dials.get_Item(P.Slot);
}
}
set_Item(P,Q){{this.dials.set_Item(P.Slot,Q);
}
}
}
class _p{
constructor(){this.blow=0;this.holds=0;this.open=0;this.part=0;this.rain=0;this.roar=0;this.since=0;this.way=new _1h();}
$copy(){const o=new _p();o.blow=this.blow;o.holds=this.holds;o.open=this.open;o.part=this.part;o.rain=this.rain;o.roar=this.roar;o.since=this.since;o.way=$copy(this.way);return o;}
$set(o){this.blow=o.blow;this.holds=o.holds;this.open=o.open;this.part=o.part;this.rain=o.rain;this.roar=o.roar;this.since=o.since;this.way=$copy(o.way);}
}
class _q extends _3{
constructor(){super();}
get Name(){{return "ruining-storm";
}
}
get Order(){{return 80;
}
}
get Settings(){{return [_dn,_do,_dp,_dq,_dr,_ds,_dt,_du,_dv,_dw,_dx];
}
}
}
class _r{
constructor(){this.disc=new _10();this.on=false;this.shape=new _z();this.since=0;this.way=new _1h();}
$copy(){const o=new _r();o.disc=$copy(this.disc);o.on=this.on;o.shape=$copy(this.shape);o.since=this.since;o.way=$copy(this.way);return o;}
$set(o){this.disc=$copy(o.disc);this.on=o.on;this.shape=$copy(o.shape);this.since=o.since;this.way=$copy(o.way);}
}
class _s{
constructor(){this.gusts=0;this.seaBelow=0;this.still=0;this.swellHeight=0;this.swellLength=0;this.swellToward=new _1h();this.windStrength=0;this.windToward=new _1h();}
$copy(){const o=new _s();o.gusts=this.gusts;o.seaBelow=this.seaBelow;o.still=this.still;o.swellHeight=this.swellHeight;o.swellLength=this.swellLength;o.swellToward=$copy(this.swellToward);o.windStrength=this.windStrength;o.windToward=$copy(this.windToward);return o;}
$set(o){this.gusts=o.gusts;this.seaBelow=o.seaBelow;this.still=o.still;this.swellHeight=o.swellHeight;this.swellLength=o.swellLength;this.swellToward=$copy(o.swellToward);this.windStrength=o.windStrength;this.windToward=$copy(o.windToward);}
get FeltSpeed(){let $1,$2,$3,$4;{return((this.windStrength>=1)?_5k(_dz,this.windStrength):($1=$f($at(_dz,0)*$f(1 - _90(this.still))),$2=$at(_dz,1),$4=($3=this.windStrength,((0>$3)?0:$3)),$f($1 + $f($f($2 - $1)*_90($4)))));
}
}
get WindSpeed(){{return _5k(_dz,this.windStrength);
}
}
}
class _t extends _3{
constructor(){super();}
get Name(){{return "showers";
}
}
get Order(){{return 45;
}
}
get Settings(){{return [_e0,_e1];
}
}
}
class _u{
constructor(){this.at=new _1h();this.begins=0;this.ends=0;this.grown=0;this.radius=0;this.rain=0;}
$copy(){const o=new _u();o.at=$copy(this.at);o.begins=this.begins;o.ends=this.ends;o.grown=this.grown;o.radius=this.radius;o.rain=this.rain;return o;}
$set(o){this.at=$copy(o.at);this.begins=o.begins;this.ends=o.ends;this.grown=o.grown;this.radius=o.radius;this.rain=o.rain;}
}
class _v{
constructor(){}
}
class _w{
constructor(){this.behind=0;this.holds=0;this.longer=0;this.quick=0;this.quickNight=0;this.slow=0;}
$copy(){const o=new _w();o.behind=this.behind;o.holds=this.holds;o.longer=this.longer;o.quick=this.quick;o.quickNight=this.quickNight;o.slow=this.slow;return o;}
$set(o){this.behind=o.behind;this.holds=o.holds;this.longer=o.longer;this.quick=o.quick;this.quickNight=o.quickNight;this.slow=o.slow;}
Clock(R,S){let $1;{if((R<=_e5)){return(R / this.slow);
}let T=this.Sky((this.holds + 0.5),S);
if((R>=T)){return((this.holds + 0.5)+((R - T)/ S));
}let F=(this.holds +((0.5*(R - _e5))/(T - _e5)));
{let o=0;
for(;(o<40);(o=(o + 1|0))){let U=((this.Sky(F,S)- R)/($1=$clamped(((F - this.holds)/ 0.5),0,1),(this.slow +((((S - this.slow)*$1)*$1)*(3 -(2*$1))))));
(F=$clamped((F - U),this.holds,(this.holds + 0.5)));
if((Math.abs(U)<1E-13)){break;
}}
}
return F;
}
}
ClockDays(V){let $1,$2,$3,$4,$5,$6;{return(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($1=((Math.floor(((V*24)/ 12))*12)+ 6),$2=(((V - Math.floor(V))<0.5)?(-this.longer):this.longer),$3=(((V*24)- $1)-(true?0:$2)),$4=Math.abs($3),$5=((((V - Math.floor(V))<0.5)===($3<0))?this.quickNight:this.quick),$6=(true?this.Clock($4,$5):this.Sky($4,$5)),((($1 +(true?$2:0))+(($3<0)?(-$6):$6))/ 24)):V);
}
}
ClockHour(W){let $1,$2,$3,$4,$5,$6,$7,$8;{return(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($8=$f((($1=(W / 24),(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($2=((Math.floor((($1*24)/ 12))*12)+ 6),$3=((($1 - Math.floor($1))<0.5)?(-this.longer):this.longer),$4=((($1*24)- $2)-(true?0:$3)),$5=Math.abs($4),$6=(((($1 - Math.floor($1))<0.5)===($4<0))?this.quickNight:this.quick),$7=(true?this.Clock($5,$6):this.Sky($5,$6)),((($2 +(true?$3:0))+(($4<0)?(-$7):$7))/ 24)):$1))*24)),_8z($f($8 - $f($f(Math.floor($f($8 / 24)))*24)),0,24)):W);
}
}
ClockHoursBetween(X,Y){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14;{return(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?$f(((($1=(Y / 24),(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($2=((Math.floor((($1*24)/ 12))*12)+ 6),$3=((($1 - Math.floor($1))<0.5)?(-this.longer):this.longer),$4=((($1*24)- $2)-(true?0:$3)),$5=Math.abs($4),$6=(((($1 - Math.floor($1))<0.5)===($4<0))?this.quickNight:this.quick),$7=(true?this.Clock($5,$6):this.Sky($5,$6)),((($2 +(true?$3:0))+(($4<0)?(-$7):$7))/ 24)):$1))-($8=(X / 24),(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($9=((Math.floor((($8*24)/ 12))*12)+ 6),$10=((($8 - Math.floor($8))<0.5)?(-this.longer):this.longer),$11=((($8*24)- $9)-(true?0:$10)),$12=Math.abs($11),$13=(((($8 - Math.floor($8))<0.5)===($11<0))?this.quickNight:this.quick),$14=(true?this.Clock($12,$13):this.Sky($12,$13)),((($9 +(true?$10:0))+(($11<0)?(-$14):$14))/ 24)):$8)))*24)):$f(Y - X));
}
}
Later(O){{return(((O - Math.floor(O))<0.5)?(-this.longer):this.longer);
}
}
LocalHour(Z,aa){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16;{return(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($15=$f((($8=(((($1=(Z / 24),(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($2=((Math.floor((($1*24)/ 12))*12)+ 6),$3=((($1 - Math.floor($1))<0.5)?(-this.longer):this.longer),$4=((($1*24)- $2)-(true?0:$3)),$5=Math.abs($4),$6=(((($1 - Math.floor($1))<0.5)===($4<0))?this.quickNight:this.quick),$7=(true?this.Clock($5,$6):this.Sky($5,$6)),((($2 +(true?$3:0))+(($4<0)?(-$7):$7))/ 24)):$1))*24)+ aa)/ 24),(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($9=((Math.floor((($8*24)/ 12))*12)+ 6),$10=((($8 - Math.floor($8))<0.5)?(-this.longer):this.longer),$11=((($8*24)- $9)-(false?0:$10)),$12=Math.abs($11),$13=(((($8 - Math.floor($8))<0.5)===($11<0))?this.quickNight:this.quick),$14=(false?this.Clock($12,$13):this.Sky($12,$13)),((($9 +(false?$10:0))+(($11<0)?(-$14):$14))/ 24)):$8))*24)),_8z($f($15 - $f($f(Math.floor($f($15 / 24)))*24)),0,24)):($16=$f(Z + aa),_8z($f($16 - $f($f(Math.floor($f($16 / 24)))*24)),0,24)));
}
}
Moved(O,ab){{let G=((Math.floor(((O*24)/ 12))*12)+ 6);
let ac=(((O - Math.floor(O))<0.5)?(-this.longer):this.longer);
let R=(((O*24)- G)-(ab?0:ac));
let ad=Math.abs(R);
let S=((((O - Math.floor(O))<0.5)===(R<0))?this.quickNight:this.quick);
let ae=(ab?this.Clock(ad,S):this.Sky(ad,S));
return(((G +(ab?ac:0))+((R<0)?(-ae):ae))/ 24);
}
}
get On(){{return((this.slow>0)&&((this.slow<1)||(this.longer>0)));
}
}
PaceAt(R,S){{let H=$clamped(((R - this.holds)/ 0.5),0,1);
return(this.slow +((((S - this.slow)*H)*H)*(3 -(2*H))));
}
}
Quick(O,R){{return((((O - Math.floor(O))<0.5)===(R<0))?this.quickNight:this.quick);
}
}
_v(R,S){{if((R<=this.holds)){return(R*this.slow);
}let H=Math.min(((R - this.holds)/ 0.5),1);
let af=(_e5 +(0.5*((this.slow*H)+(((((S - this.slow)*H)*H)*H)*(1 -(0.5*H))))));
return((R<=(this.holds + 0.5))?af:(af +(((R - this.holds)- 0.5)*S)));
}
}
SkyDays(ag){let $1,$2,$3,$4,$5,$6;{return(((this.slow>0)&&((this.slow<1)||(this.longer>0)))?($1=((Math.floor(((ag*24)/ 12))*12)+ 6),$2=(((ag - Math.floor(ag))<0.5)?(-this.longer):this.longer),$3=(((ag*24)- $1)-(false?0:$2)),$4=Math.abs($3),$5=((((ag - Math.floor(ag))<0.5)===($3<0))?this.quickNight:this.quick),$6=(false?this.Clock($4,$5):this.Sky($4,$5)),((($1 +(false?$2:0))+(($3<0)?(-$6):$6))/ 24)):ag);
}
}
$new(ah,ai,aj){{(this.behind=ai);
(this.slow=((ah>1)?(1 /((ah<4)?ah:4)):1));
(this.holds=(_e5 / this.slow));
let ak=((6 - this.holds)- 0.25);
let al=((6 - _e5)-(0.25*this.slow));
let am=((aj>1)?((aj<3)?aj:3):1);
(this.longer=((ak*(am - 1))/(am + 1)));
(this.quick=(al /(ak + this.longer)));
(this.quickNight=(al /(ak - this.longer)));
}
return this;}
}
class _x{
constructor(){this.across=new _1h();this.along=new _1h();this.bend=0;this.count=0;this.depth=0;this.first=0;this.from=new _1h();this.wobble=0;}
$copy(){const o=new _x();o.across=$copy(this.across);o.along=$copy(this.along);o.bend=this.bend;o.count=this.count;o.depth=this.depth;o.first=this.first;o.from=$copy(this.from);o.wobble=this.wobble;return o;}
$set(o){this.across=$copy(o.across);this.along=$copy(o.along);this.bend=o.bend;this.count=o.count;this.depth=o.depth;this.first=o.first;this.from=$copy(o.from);this.wobble=o.wobble;}
}
class _y{
constructor(){this.alongAt=$made(384,()=>0);this.bandCount=0;this.bands=$made(64,()=>new _x());this.count=0;this.discs=$made(384,()=>new _10());this.keys=$made(384,()=>0);this.leftOut=0;}
Clear(){{(this.bandCount=(this.count=(this.leftOut=0)));
}
}
CopyFrom(an){{$copies(an.bands,0,this.bands,0,an.bandCount,true);
$copies(an.discs,0,this.discs,0,an.count,true);
$copies(an.alongAt,0,this.alongAt,0,an.count,false);
$copies(an.keys,0,this.keys,0,an.count,false);
(this.bandCount=an.bandCount);
(this.count=an.count);
(this.leftOut=an.leftOut);
}
}
}
class _z{
constructor(){this.eye=0;this.height=0;this.lull=0;this.pushes=0;this.pushesAfter=0;this.rise=0;this.second=0;this.tail=0;this.wall=0;}
$copy(){const o=new _z();o.eye=this.eye;o.height=this.height;o.lull=this.lull;o.pushes=this.pushes;o.pushesAfter=this.pushesAfter;o.rise=this.rise;o.second=this.second;o.tail=this.tail;o.wall=this.wall;return o;}
$set(o){this.eye=o.eye;this.height=o.height;this.lull=o.lull;this.pushes=o.pushes;this.pushesAfter=o.pushesAfter;this.rise=o.rise;this.second=o.second;this.tail=o.tail;this.wall=o.wall;}
Blow(ao){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14;{if((ao<$f($f(this.rise + this.height)+ $f(this.eye*0.5)))){return $f($f(($2=_90($f($f(ao -(-25))/($1=$f(25 -(-25)),(($1>0.0010000000474974513)?$1:0.0010000000474974513)))),$f($f($2*$2)*$f(3 - $f(2*$2))))*((ao<this.rise)?($3=this.wall,$f($3 + $f($f(1 - $3)*_90(($5=_90($f($f(ao - 0)/($4=$f(this.rise - 0),(($4>0.0010000000474974513)?$4:0.0010000000474974513)))),$f($f($5*$5)*$f(3 - $f(2*$5)))))))):this.Pushing($f(ao - this.rise),$f(this.height - 50),this.pushes)))*$f(1 -($6=$f($f(this.rise + this.height)- 50),$8=_90($f($f(ao - $6)/($7=$f($f(this.rise + this.height)- $6),(($7>0.0010000000474974513)?$7:0.0010000000474974513)))),$f($f($8*$8)*$f(3 - $f(2*$8))))));
}let ap=($9=$f($f(this.rise + this.height)+ this.eye),$11=_90($f($f(ao - $9)/($10=$f($f($f($f(this.rise + this.height)+ this.eye)+ 50)- $9),(($10>0.0010000000474974513)?$10:0.0010000000474974513)))),$f($f($11*$11)*$f(3 - $f(2*$11))));
if((ao<$f($f($f(this.rise + this.height)+ this.eye)+ this.second))){return $f(ap*this.Pushing($f(ao - $f($f(this.rise + this.height)+ this.eye)),this.second,this.pushesAfter));
}return $f(ap*$f(1 -($12=$f($f($f(this.rise + this.height)+ this.eye)+ this.second),$14=_90($f($f(ao - $12)/($13=$f($f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ $f(this.tail*0.75))- $12),(($13>0.0010000000474974513)?$13:0.0010000000474974513)))),$f($f($14*$14)*$f(3 - $f(2*$14))))));
}
}
get EyeFrom(){{return $f(this.rise + this.height);
}
}
get EyeTo(){{return $f($f(this.rise + this.height)+ this.eye);
}
}
Holds(ao){let $1,$2,$3,$4,$5;{return $f(($2=_90($f($f(ao -(-25))/($1=$f(25 -(-25)),(($1>0.0010000000474974513)?$1:0.0010000000474974513)))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 -($3=$f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ $f(this.tail*0.5)),$5=_90($f($f(ao - $3)/($4=$f($f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ this.tail)- $3),(($4>0.0010000000474974513)?$4:0.0010000000474974513)))),$f($f($5*$5)*$f(3 - $f(2*$5))))));
}
}
get Middle(){{return $f($f(this.rise + this.height)+ $f(this.eye*0.5));
}
}
Open(ao){let $1,$2,$3,$4,$5,$6;{return $f(($1=$f($f(this.rise + this.height)- 80),$3=_90($f($f(ao - $1)/($2=$f($f($f(this.rise + this.height)+ 30)- $1),(($2>0.0010000000474974513)?$2:0.0010000000474974513)))),$f($f($3*$3)*$f(3 - $f(2*$3))))*$f(1 -($4=$f($f($f(this.rise + this.height)+ this.eye)- 30),$6=_90($f($f(ao - $4)/($5=$f($f($f($f(this.rise + this.height)+ this.eye)+ 80)- $4),(($5>0.0010000000474974513)?$5:0.0010000000474974513)))),$f($f($6*$6)*$f(3 - $f(2*$6))))));
}
}
get Over(){{return $f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ this.tail);
}
}
PartAt(ao){{return((ao<0)?0:((ao<this.rise)?1:((ao<$f(this.rise + this.height))?2:((ao<$f($f(this.rise + this.height)+ this.eye))?3:((ao<$f($f($f(this.rise + this.height)+ this.eye)+ this.second))?4:((ao<$f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ this.tail))?5:6))))));
}
}
Pushing(aq,T,ar){let $1,$2,$3,$4,$5,$6,$7;{if(((ar<2)||(T<=0))){return 1;
}let as_=$f(T / $f((Math.imul(2,ar)- 1|0)));
let s=$f(as_*0.4000000059604645);
let at=0;
{let o=0;
for(;(o<(ar - 1|0));(o=(o + 1|0))){let an=$f($f((Math.imul(2,o)+ 1|0))*as_);
(at=($7=$f(($1=$f(an - $f(s*0.5)),$3=_90($f($f(aq - $1)/($2=$f($f(an + $f(s*0.5))- $1),(($2>0.0010000000474974513)?$2:0.0010000000474974513)))),$f($f($3*$3)*$f(3 - $f(2*$3))))*$f(1 -($4=$f($f(an + as_)- $f(s*0.5)),$6=_90($f($f(aq - $4)/($5=$f($f($f(an + as_)+ $f(s*0.5))- $4),(($5>0.0010000000474974513)?$5:0.0010000000474974513)))),$f($f($6*$6)*$f(3 - $f(2*$6)))))),((at>$7)?at:$7)));
}
}
return $f(1 - $f($f(1 - this.lull)*at));
}
}
Rain(ao){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11;{if((ao<$f($f(this.rise + this.height)+ $f(this.eye*0.5)))){return $f(($2=_90($f($f(ao -(-25))/($1=$f(25 -(-25)),(($1>0.0010000000474974513)?$1:0.0010000000474974513)))),$f($f($2*$2)*$f(3 - $f(2*$2))))*$f(1 -($3=$f($f(this.rise + this.height)- 50),$5=_90($f($f(ao - $3)/($4=$f($f(this.rise + this.height)- $3),(($4>0.0010000000474974513)?$4:0.0010000000474974513)))),$f($f($5*$5)*$f(3 - $f(2*$5))))));
}return $f(($6=$f($f(this.rise + this.height)+ this.eye),$8=_90($f($f(ao - $6)/($7=$f($f($f($f(this.rise + this.height)+ this.eye)+ 50)- $6),(($7>0.0010000000474974513)?$7:0.0010000000474974513)))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f(1 -($9=$f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ $f(this.tail*0.44999998807907104)),$11=_90($f($f(ao - $9)/($10=$f($f($f($f($f(this.rise + this.height)+ this.eye)+ this.second)+ this.tail)- $9),(($10>0.0010000000474974513)?$10:0.0010000000474974513)))),$f($f($11*$11)*$f(3 - $f(2*$11))))));
}
}
Risen(ao){let $1,$2,$3;{return((ao<this.rise)?($1=this.wall,$f($1 + $f($f(1 - $1)*_90(($3=_90($f($f(ao - 0)/($2=$f(this.rise - 0),(($2>0.0010000000474974513)?$2:0.0010000000474974513)))),$f($f($3*$3)*$f(3 - $f(2*$3)))))))):this.Pushing($f(ao - this.rise),$f(this.height - 50),this.pushes));
}
}
Roar(ao){let $1;{let au=this.Blow(ao);
{let av=5;
for(;(av<75);(av=$f(av + 5))){(au=($1=$f(this.Blow($f(ao + av))*$f(1 - $f(Math.pow($f(av / 75),1.5)))),((au>$1)?au:$1)));
}}
return au;
}
}
get SecondTo(){{return $f($f($f(this.rise + this.height)+ this.eye)+ this.second);
}
}
}
class _10{
constructor(){this.at=new _1h();this.cirrus=0;this.flash=0;this.from=new _1h();this.high=0;this.key=0;this.mid=0;this.size=0;this.storm=0;this.to=new _1h();this.towers=0;}
$copy(){const o=new _10();o.at=$copy(this.at);o.cirrus=this.cirrus;o.flash=this.flash;o.from=$copy(this.from);o.high=this.high;o.key=this.key;o.mid=this.mid;o.size=this.size;o.storm=this.storm;o.to=$copy(this.to);o.towers=this.towers;return o;}
$set(o){this.at=$copy(o.at);this.cirrus=o.cirrus;this.flash=o.flash;this.from=$copy(o.from);this.high=o.high;this.key=o.key;this.mid=o.mid;this.size=o.size;this.storm=o.storm;this.to=$copy(o.to);this.towers=o.towers;}
get Rank(){let $1,$2,$3,$4;{return((this.storm>0)?$f(2 + this.storm):((this.towers>0)?$f(1 + this.towers):$f(0.9990000128746033*($1=this.cirrus,$4=($2=this.high,$3=this.mid,(($2>$3)?$2:$3)),(($1>$4)?$1:$4)))));
}
}
}
class _11 extends _3{
constructor(){super();}
get Name(){{return "home-lane";
}
}
get Order(){{return 70;
}
}
get Settings(){{return [_en,_eo,_ep];
}
}
}
class _12 extends _3{
constructor(){super();}
get Name(){{return "home-waters";
}
}
get Order(){{return 30;
}
}
get Settings(){{return [_ej,_ek,_el,_em];
}
}
}
class _13{
constructor(){this.ends=new _l();this.fadeKm=0;this.guard=0;this.km=0;this.share=0;}
$copy(){const o=new _13();o.ends=$copy(this.ends);o.fadeKm=this.fadeKm;o.guard=this.guard;o.km=this.km;o.share=this.share;return o;}
$set(o){this.ends=$copy(o.ends);this.fadeKm=o.fadeKm;this.guard=o.guard;this.km=o.km;this.share=o.share;}
get Any(){{return(this.ends.any&&(this.share<1));
}
}
Keep(aw,F,ax){let $1,$2;{if(!(this.ends.any&&(this.share<1))){return F;
}let ay=this.ends.Off(aw);
if((ay>=this.guard)){return F;
}let x=this.ends.Off(F);
if((x>=ay)){return F;
}(ax.v=$f(ax.v*($1=$f(ay - 3000),$2=_90($f($f(x - $1)/ $f(ay - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))));
let az=_bv(F,this.ends.home);
let aA=this.ends.Nearest(az);
let R=_9o(az,aA);
if((R.sqrMagnitude<1)){let aB=_9o(_bv(aw,this.ends.home),this.ends.Nearest(aw));
(R=((aB.sqrMagnitude>1)?aB:this.ends.Across));
}
return _9m(_9m(aA,_9k(R.normalized,ay)),_9o(F,az));
}
}
Kept(aw){let $1,$2;{return($1=this.share,$2=this.Of(aw),$f(1 + $f($f($1 - 1)*_90($2))));
}
}
$new(aC,aD,aE,aF){{(this.ends=aC);
(this.km=aD);
(this.fadeKm=aE);
(this.share=aF);
(this.guard=$f($f($f(aD + aE)*1000)+ 12000));
}
return this;}
Of(F){let $1,$2,$3,$4,$5;{return((this.ends.any&&(this.share<1))?($2=$f($f(this.km*1000)+($1=$f(this.fadeKm*1000),(($1>1)?$1:1))),$3=$f(this.km*1000),$4=this.ends.Off(F),$5=_90($f($f($4 - $2)/ $f($3 - $2))),$f($f($5*$5)*$f(3 - $f(2*$5)))):0);
}
}
}
class _14{
constructor(){this.greatShare=0;this.gustFront=0;this.homeFadeKm=0;this.homeKm=0;this.homeShare=0;this.homeSightKm=0;this.laneFadeKm=0;this.laneKm=0;this.laneShare=0;this.period=0;this.seasGreat=0;this.seasShare=0;this.seasWideKm=0;this.signMinutes=0;this.stormDial=0;this.stormMinutes=0;}
$copy(){const o=new _14();o.greatShare=this.greatShare;o.gustFront=this.gustFront;o.homeFadeKm=this.homeFadeKm;o.homeKm=this.homeKm;o.homeShare=this.homeShare;o.homeSightKm=this.homeSightKm;o.laneFadeKm=this.laneFadeKm;o.laneKm=this.laneKm;o.laneShare=this.laneShare;o.period=this.period;o.seasGreat=this.seasGreat;o.seasShare=this.seasShare;o.seasWideKm=this.seasWideKm;o.signMinutes=this.signMinutes;o.stormDial=this.stormDial;o.stormMinutes=this.stormMinutes;return o;}
$set(o){this.greatShare=o.greatShare;this.gustFront=o.gustFront;this.homeFadeKm=o.homeFadeKm;this.homeKm=o.homeKm;this.homeShare=o.homeShare;this.homeSightKm=o.homeSightKm;this.laneFadeKm=o.laneFadeKm;this.laneKm=o.laneKm;this.laneShare=o.laneShare;this.period=o.period;this.seasGreat=o.seasGreat;this.seasShare=o.seasShare;this.seasWideKm=o.seasWideKm;this.signMinutes=o.signMinutes;this.stormDial=o.stormDial;this.stormMinutes=o.stormMinutes;}
$new(e){{(this.stormMinutes=e.get_Item(_e9));
(this.signMinutes=e.get_Item(_ea));
(this.greatShare=e.get_Item(_ec));
(this.seasGreat=e.get_Item(_ei));
(this.stormDial=e.get_Item(_ed));
(this.seasShare=e.get_Item(_eh));
(this.seasWideKm=e.get_Item(_eg));
(this.homeKm=e.get_Item(_ej));
(this.homeFadeKm=e.get_Item(_ek));
(this.homeShare=e.get_Item(_el));
(this.homeSightKm=e.get_Item(_em));
(this.laneKm=e.get_Item(_en));
(this.laneFadeKm=e.get_Item(_eo));
(this.laneShare=e.get_Item(_ep));
(this.gustFront=e.get_Item(_d9));
(this.period=_7c(e));
}
return this;}
}
class _15 extends _3{
constructor(){super();}
get Name(){{return "storms";
}
}
get Order(){{return 10;
}
}
get Settings(){{return [_e8,_e9,_ea,_eb,_ec,_ed,_ee,_fc,_c1,_d9];
}
}
}
class _16{
constructor(){this.at=new _1h();this.cirrus=0;this.flash=0;this.from=new _1h();this.ground=new _1h();this.high=0;this.key=0;this.mid=0;this.other=new _10();this.overheadAt=0;this.size=0;this.storm=0;this.to=new _1h();this.towers=0;}
$copy(){const o=new _16();o.at=$copy(this.at);o.cirrus=this.cirrus;o.flash=this.flash;o.from=$copy(this.from);o.ground=$copy(this.ground);o.high=this.high;o.key=this.key;o.mid=this.mid;o.other=$copy(this.other);o.overheadAt=this.overheadAt;o.size=this.size;o.storm=this.storm;o.to=$copy(this.to);o.towers=this.towers;return o;}
$set(o){this.at=$copy(o.at);this.cirrus=o.cirrus;this.flash=o.flash;this.from=$copy(o.from);this.ground=$copy(o.ground);this.high=o.high;this.key=o.key;this.mid=o.mid;this.other=$copy(o.other);this.overheadAt=o.overheadAt;this.size=o.size;this.storm=o.storm;this.to=$copy(o.to);this.towers=o.towers;}
get Own(){let $1;{return($1=new _10(),($1.at=this.at.$copy()),($1.from=this.from.$copy()),($1.to=this.to.$copy()),($1.size=this.size),($1.storm=this.storm),($1.towers=this.towers),($1.cirrus=this.cirrus),($1.high=this.high),($1.mid=this.mid),($1.flash=this.flash),($1.key=this.key),$1);
}
}
set Own(Q){{(this.at=Q.at);
(this.from=Q.from);
(this.to=Q.to);
(this.size=Q.size);
(this.storm=Q.storm);
(this.towers=Q.towers);
(this.cirrus=Q.cirrus);
(this.high=Q.high);
(this.mid=Q.mid);
(this.flash=Q.flash);
(this.key=Q.key);
}
}
}
class _17 extends _3{
constructor(){super();}
get Name(){{return "stormy-seas";
}
}
get Order(){{return 20;
}
}
get Settings(){{return [_ef,_eg,_eh,_ei];
}
}
}
class _18{
constructor(){this.gap=0;this.ground=new _1h();this.kept=0;this.over=0;this.period=0;this.phase=0;this.seas=0;this.together=false;}
$copy(){const o=new _18();o.gap=this.gap;o.ground=$copy(this.ground);o.kept=this.kept;o.over=this.over;o.period=this.period;o.phase=this.phase;o.seas=this.seas;o.together=this.together;return o;}
$set(o){this.gap=o.gap;this.ground=$copy(o.ground);this.kept=o.kept;this.over=o.over;this.period=o.period;this.phase=o.phase;this.seas=o.seas;this.together=o.together;}
}
class _19{
constructor(){this.cold=false;this.crosses=0;this.depth=0;this.key=0;this.overheadAt=0;this.size=0;}
$copy(){const o=new _19();o.cold=this.cold;o.crosses=this.crosses;o.depth=this.depth;o.key=this.key;o.overheadAt=this.overheadAt;o.size=this.size;return o;}
$set(o){this.cold=o.cold;this.crosses=o.crosses;this.depth=o.depth;this.key=o.key;this.overheadAt=o.overheadAt;this.size=o.size;}
get Leaves(){let $1;{return(this.overheadAt + $f($f(2*($1=this.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1))))))/ 13));
}
}
get Over(){let $1;{return $f($f(2*($1=this.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1))))))/ 13);
}
}
}
class _1a{
constructor(){this.day=0;this.fair=0;this.hour=0;this.nights=0;this.pace=0;this.seed=0;this.start=0;this.sun=0;}
$copy(){const o=new _1a();o.day=this.day;o.fair=this.fair;o.hour=this.hour;o.nights=this.nights;o.pace=this.pace;o.seed=this.seed;o.start=this.start;o.sun=this.sun;return o;}
$set(o){this.day=o.day;this.fair=o.fair;this.hour=o.hour;this.nights=o.nights;this.pace=o.pace;this.seed=o.seed;this.start=o.start;this.sun=o.sun;}
$new(a,aG){let $1;{($1=[a,aG.dayMinutes,aG.startHour,aG.weatherPace,aG.get_Item(_es),aG.get_Item(_et),aG.get_Item(_cn),aG.weatherStart],(this.seed=$1[0]),(this.day=$1[1]),(this.hour=$1[2]),(this.pace=$1[3]),(this.sun=$1[4]),(this.nights=$1[5]),(this.fair=$1[6]),(this.start=$1[7]));
}
return this;}
}
class _1b extends _3{
constructor(){super();}
get Name(){{return "storms-at-home";
}
}
get Order(){{return 96;
}
}
get Settings(){{return [_eq];
}
}
}
class _1c{
constructor(){this.crossings=[];this.fronts=[];this.knownTo=(-Infinity);this.next=new $Table();this.readTo=0;this.systems=new _1p();this.was=new $Table();}
}
class _1d{
constructor(){this.disc=new _10();this.front=new _19();this.on=false;this.since=0;}
$copy(){const o=new _1d();o.disc=$copy(this.disc);o.front=$copy(this.front);o.on=this.on;o.since=this.since;return o;}
$set(o){this.disc=$copy(o.disc);this.front=$copy(o.front);this.on=o.on;this.since=o.since;}
}
class _1e extends _3{
constructor(){super();}
get Name(){{return "slow-sun";
}
}
get Order(){{return 95;
}
}
get Settings(){{return [_es];
}
}
}
class _1f extends _3{
constructor(){super();}
get Name(){{return "short-nights";
}
}
get Order(){{return 97;
}
}
get Settings(){{return [_et];
}
}
}
class _1g{
constructor(){this.gusts=0;this.rain=0;this.speed=0;this.storm=0;this.toward=new _1h();}
$copy(){const o=new _1g();o.gusts=this.gusts;o.rain=this.rain;o.speed=this.speed;o.storm=this.storm;o.toward=$copy(this.toward);return o;}
$set(o){this.gusts=o.gusts;this.rain=o.rain;this.speed=o.speed;this.storm=o.storm;this.toward=$copy(o.toward);}
}
class _1h{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _1h();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let aH=this.magnitude;
if((aH>9.999999747378752E-06)){this.$set(_9p(this.$copy(),aH));
}else{this.$set(_9s());
}}
}
$new(g,aI){{(this.x=g);
(this.y=aI);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let aJ=new _1h().$new(this.x,this.y);
aJ.Normalize();
return aJ;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _1i{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _1i();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(g,aI,h){{(this.x=g);
(this.y=aI);
(this.z=h);
}
return this;}
get normalized(){{return _9u(this);
}
}
}
class _1j{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _1j();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(g,aI,h,aK){{(this.x=g);
(this.y=aI);
(this.z=h);
(this.w=aK);
}
return this;}
}
class _1k{
constructor(){this.breeze=new _k();this.calm=0;this.fog=0;this.hour=0;this.local=new _1n();this.own=new _1h();this.ownStrength=0;this.seaStrength=0;this.see=0;this.still=0;this.storm=0;this.strength=0;this.sunHeight=0;this.weather=0;this.wind=new _1h();this.world=0;}
$copy(){const o=new _1k();o.breeze=$copy(this.breeze);o.calm=this.calm;o.fog=this.fog;o.hour=this.hour;o.local=$copy(this.local);o.own=$copy(this.own);o.ownStrength=this.ownStrength;o.seaStrength=this.seaStrength;o.see=this.see;o.still=this.still;o.storm=this.storm;o.strength=this.strength;o.sunHeight=this.sunHeight;o.weather=this.weather;o.wind=$copy(this.wind);o.world=this.world;return o;}
$set(o){this.breeze=$copy(o.breeze);this.calm=o.calm;this.fog=o.fog;this.hour=o.hour;this.local=$copy(o.local);this.own=$copy(o.own);this.ownStrength=o.ownStrength;this.seaStrength=o.seaStrength;this.see=o.see;this.still=o.still;this.storm=o.storm;this.strength=o.strength;this.sunHeight=o.sunHeight;this.weather=o.weather;this.wind=$copy(o.wind);this.world=o.world;}
}
class _1l{
constructor(){this.age=0;this.at=new _1h();this.fate=false;this.intensity=0;this.key=0;this.radius=0;this.storm=0;}
$copy(){const o=new _1l();o.age=this.age;o.at=$copy(this.at);o.fate=this.fate;o.intensity=this.intensity;o.key=this.key;o.radius=this.radius;o.storm=this.storm;return o;}
$set(o){this.age=o.age;this.at=$copy(o.at);this.fate=o.fate;this.intensity=o.intensity;this.key=o.key;this.radius=o.radius;this.storm=o.storm;}
}
class _1m{
constructor(){this.at=new _1h();this.radius=0;this.strength=0;}
$copy(){const o=new _1m();o.at=$copy(this.at);o.radius=this.radius;o.strength=this.strength;return o;}
$set(o){this.at=$copy(o.at);this.radius=o.radius;this.strength=o.strength;}
}
class _1n{
constructor(){this.blow=0;this.blowSize=0;this.blowToward=new _1h();this.cirrus=0;this.gusty=0;this.high=0;this.humidity=0;this.mid=0;this.overcast=0;this.rainSheet=0;this.shower=0;this.size=0;this.spreadAnvil=0;this.spreadDeck=0;this.spreadRain=0;this.storm=0;this.stratus=0;this.tops=0;}
$copy(){const o=new _1n();o.blow=this.blow;o.blowSize=this.blowSize;o.blowToward=$copy(this.blowToward);o.cirrus=this.cirrus;o.gusty=this.gusty;o.high=this.high;o.humidity=this.humidity;o.mid=this.mid;o.overcast=this.overcast;o.rainSheet=this.rainSheet;o.shower=this.shower;o.size=this.size;o.spreadAnvil=this.spreadAnvil;o.spreadDeck=this.spreadDeck;o.spreadRain=this.spreadRain;o.storm=this.storm;o.stratus=this.stratus;o.tops=this.tops;return o;}
$set(o){this.blow=o.blow;this.blowSize=o.blowSize;this.blowToward=$copy(o.blowToward);this.cirrus=o.cirrus;this.gusty=o.gusty;this.high=o.high;this.humidity=o.humidity;this.mid=o.mid;this.overcast=o.overcast;this.rainSheet=o.rainSheet;this.shower=o.shower;this.size=o.size;this.spreadAnvil=o.spreadAnvil;this.spreadDeck=o.spreadDeck;this.spreadRain=o.spreadRain;this.storm=o.storm;this.stratus=o.stratus;this.tops=o.tops;}
get Rain(){{return $f(_90($f($f(this.storm - 0.3499999940395355)*2.5))*$f(0.5 + $f($f(1 - 0.5)*_90(this.size))));
}
}
}
class _1o{
constructor(){this.at=new _1h();this.bendCold=0;this.bendWarm=0;this.depth=0;this.wobbleCold=0;this.wobbleWarm=0;}
$copy(){const o=new _1o();o.at=$copy(this.at);o.bendCold=this.bendCold;o.bendWarm=this.bendWarm;o.depth=this.depth;o.wobbleCold=this.wobbleCold;o.wobbleWarm=this.wobbleWarm;return o;}
$set(o){this.at=$copy(o.at);this.bendCold=o.bendCold;this.bendWarm=o.bendWarm;this.depth=o.depth;this.wobbleCold=o.wobbleCold;this.wobbleWarm=o.wobbleWarm;}
}
class _1p{
constructor(){this.ahead=new _1h();this.around=new _1h();this.background=null;this.blowCount=0;this.blows=null;this.cellCount=0;this.cells=$made(160,()=>new _1l());this.highCount=0;this.highs=$made(48,()=>new _1m());this.home=new _1d();this.homeAt=new _1h();this.hourShift=0;this.leftOut=0;this.line=null;this.lowCount=0;this.lows=$made(48,()=>new _1o());this.pace=new _o();this.radius=0;this.right=new _1h();this.ruin=new _r();this.showerCount=0;this.showers=null;this.siteI0=0n;this.siteJ0=0n;this.siteNi=0;this.siteNj=0;this.sites=null;this.weatherTime=NaN;}
CopyFrom(an){{$copies(an.lows,0,this.lows,0,an.lowCount,true);
$copies(an.highs,0,this.highs,0,an.highCount,true);
$copies(an.cells,0,this.cells,0,an.cellCount,true);
(this.lowCount=an.lowCount);
(this.highCount=an.highCount);
(this.cellCount=an.cellCount);
(this.leftOut=an.leftOut);
(this.around=an.around);
(this.ahead=an.ahead);
(this.right=an.right);
(this.radius=an.radius);
if((an.sites==null)){(this.sites=null);
}else{if(((this.sites==null)||(this.sites.length !==an.sites.length))){(this.sites=$made(an.sites.length,()=>new _16()));
}$copies(an.sites,0,this.sites,0,this.sites.length,true);
}
if((an.blowCount>0)){if(((this.blows==null)||(this.blows.length<an.blowCount))){(this.blows=$made(an.blows.length,()=>new _g()));
}$copies(an.blows,0,this.blows,0,an.blowCount,true);
}
(this.blowCount=an.blowCount);
if((an.showerCount>0)){if(((this.showers==null)||(this.showers.length<an.showerCount))){(this.showers=$made(an.showers.length,()=>new _u()));
}$copies(an.showers,0,this.showers,0,an.showerCount,true);
}
(this.showerCount=an.showerCount);
(this.siteI0=an.siteI0);
(this.siteJ0=an.siteJ0);
(this.siteNi=an.siteNi);
(this.siteNj=an.siteNj);
(this.pace=an.pace);
(this.homeAt=an.homeAt);
(this.background=an.background);
(this.weatherTime=an.weatherTime);
(this.hourShift=an.hourShift);
(this.ruin=an.ruin);
(this.home=an.home);
if((an.line==null)){(this.line=null);
}else{(this.line??(this.line=new _y())).CopyFrom(an.line);
}}
}
}
class _1q{
constructor(){this.q0=new _1r();this.q1=new _1r();this.q10=new _1r();this.q11=new _1r();this.q12=new _1r();this.q13=new _1r();this.q14=new _1r();this.q15=new _1r();this.q16=new _1r();this.q17=new _1r();this.q2=new _1r();this.q3=new _1r();this.q4=new _1r();this.q5=new _1r();this.q6=new _1r();this.q7=new _1r();this.q8=new _1r();this.q9=new _1r();}
$copy(){const o=new _1q();o.q0=$copy(this.q0);o.q1=$copy(this.q1);o.q10=$copy(this.q10);o.q11=$copy(this.q11);o.q12=$copy(this.q12);o.q13=$copy(this.q13);o.q14=$copy(this.q14);o.q15=$copy(this.q15);o.q16=$copy(this.q16);o.q17=$copy(this.q17);o.q2=$copy(this.q2);o.q3=$copy(this.q3);o.q4=$copy(this.q4);o.q5=$copy(this.q5);o.q6=$copy(this.q6);o.q7=$copy(this.q7);o.q8=$copy(this.q8);o.q9=$copy(this.q9);return o;}
$set(o){this.q0=$copy(o.q0);this.q1=$copy(o.q1);this.q10=$copy(o.q10);this.q11=$copy(o.q11);this.q12=$copy(o.q12);this.q13=$copy(o.q13);this.q14=$copy(o.q14);this.q15=$copy(o.q15);this.q16=$copy(o.q16);this.q17=$copy(o.q17);this.q2=$copy(o.q2);this.q3=$copy(o.q3);this.q4=$copy(o.q4);this.q5=$copy(o.q5);this.q6=$copy(o.q6);this.q7=$copy(o.q7);this.q8=$copy(o.q8);this.q9=$copy(o.q9);}
get_Item(b){{if(((b>>>0)>=72)){$throw("IndexOutOfRangeException");
}switch((b>>2)){
case 0:{return this.q0.get_Item((b&3));
}
case 1:{return this.q1.get_Item((b&3));
}
case 2:{return this.q2.get_Item((b&3));
}
case 3:{return this.q3.get_Item((b&3));
}
case 4:{return this.q4.get_Item((b&3));
}
case 5:{return this.q5.get_Item((b&3));
}
case 6:{return this.q6.get_Item((b&3));
}
case 7:{return this.q7.get_Item((b&3));
}
case 8:{return this.q8.get_Item((b&3));
}
case 9:{return this.q9.get_Item((b&3));
}
case 10:{return this.q10.get_Item((b&3));
}
case 11:{return this.q11.get_Item((b&3));
}
case 12:{return this.q12.get_Item((b&3));
}
case 13:{return this.q13.get_Item((b&3));
}
case 14:{return this.q14.get_Item((b&3));
}
case 15:{return this.q15.get_Item((b&3));
}
case 16:{return this.q16.get_Item((b&3));
}
default:{return this.q17.get_Item((b&3));
}
}
}
}
set_Item(b,Q){{if(((b>>>0)>=72)){$throw("IndexOutOfRangeException");
}switch((b>>2)){
case 0:{this.q0.set_Item((b&3),Q);
break;
}
case 1:{this.q1.set_Item((b&3),Q);
break;
}
case 2:{this.q2.set_Item((b&3),Q);
break;
}
case 3:{this.q3.set_Item((b&3),Q);
break;
}
case 4:{this.q4.set_Item((b&3),Q);
break;
}
case 5:{this.q5.set_Item((b&3),Q);
break;
}
case 6:{this.q6.set_Item((b&3),Q);
break;
}
case 7:{this.q7.set_Item((b&3),Q);
break;
}
case 8:{this.q8.set_Item((b&3),Q);
break;
}
case 9:{this.q9.set_Item((b&3),Q);
break;
}
case 10:{this.q10.set_Item((b&3),Q);
break;
}
case 11:{this.q11.set_Item((b&3),Q);
break;
}
case 12:{this.q12.set_Item((b&3),Q);
break;
}
case 13:{this.q13.set_Item((b&3),Q);
break;
}
case 14:{this.q14.set_Item((b&3),Q);
break;
}
case 15:{this.q15.set_Item((b&3),Q);
break;
}
case 16:{this.q16.set_Item((b&3),Q);
break;
}
default:{this.q17.set_Item((b&3),Q);
break;
}
}
}
}
}
class _1r{
constructor(){this.a=0;this.b=0;this.c=0;this.d=0;}
$copy(){const o=new _1r();o.a=this.a;o.b=this.b;o.c=this.c;o.d=this.d;return o;}
$set(o){this.a=o.a;this.b=o.b;this.c=o.c;this.d=o.d;}
get_Item(b){{switch(b){
case 0:{return this.a;
}
case 1:{return this.b;
}
case 2:{return this.c;
}
default:{return this.d;
}
}
}
}
set_Item(b,Q){{switch(b){
case 0:{(this.a=Q);
break;
}
case 1:{(this.b=Q);
break;
}
case 2:{(this.c=Q);
break;
}
default:{(this.d=Q);
break;
}
}
}
}
}
class _1s{
constructor(){this.bare=0;this.byDefault=0;this.hour=false;this.least=0;this.most=0;this.name=null;this.shown=null;this.slot=(-1);this.step=0;this.steps=null;this.what=null;}
get Slot(){{if((this.slot<0)){_bf();
}return((this.slot>=0)?this.slot:$throw("InvalidOperationException"));
}
}
$new_String_Single_Single_Single_String_String_Single_Singles_Single(I,aL,aM,au,J,aN,aO,aP,aQ){{(this.name=I);
(this.byDefault=aL);
(this.least=aM);
(this.most=au);
(this.what=J);
(this.shown=aN);
(this.step=aO);
(this.steps=aP);
(this.bare=aQ);
}
return this;}
$new_String_Single_String(I,aL,J){this.$new_String_Single_Single_Single_String_String_Single_Singles_Single(I,aL,0,24,J,null,0,null,NaN);
{(this.hour=true);
}
return this;}
}
class _1t{
constructor(){this.offset=0;this.phase=0;this.returnLevel=0;this.seed=0;this.share=0;this.tradeLevel=0;this.waves=0;this.width=0;}
Across(F){{return $f($f($f(F.y - this.offset)- $f(3000*$f(Math.sin($f($f($f($f($f(F.x / 240000)*3.1415927410125732)*2)*$f(this.waves))+ this.phase)))))/ this.width);
}
}
Band(F){let $1;{return($1=this.Across(F),$i(Math.floor($1)));
}
}
BeltLevel(F){let $1,$2,$3,$4,$5,$6;{let aR=(this.Trade(F)?this.tradeLevel:this.returnLevel);
let aS=$f(1 -($1=$f(this.FromEdge(F)/ 1500),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))));
return $f($f(aR + $f($f(((0.6000000238418579<aR)?0.6000000238418579:aR)- aR)*_90(aS)))*($4=$f(this.FromEdge(F)/ 375),$5=_90($4),$6=$f($f($f($f((-2)*$5)*$5)*$5)+ $f($f(3*$5)*$5)),$f($f(1*$6)+ $f(0*$f(1 - $6)))));
}
}
BeltWind(F){{return _9k(_bn((this.Trade(F)?70:250)),_4r(this.BeltLevel(F)));
}
}
Blown(i,F,k,aT,aU){let $1;{return((this.share<=0)?i:_9j(i,this.Wind_Vector2_Single(F,aT),$f($f(this.share*$f(1 -($1=_90($f($f(k - 0.10000000149011612)/ $f(0.5 - 0.10000000149011612))),$f($f($1*$1)*$f(3 - $f(2*$1))))))*$f(1 - _90(aU)))));
}
}
Edge(g){{return $f(3000*$f(Math.sin($f($f($f($f($f(g / 240000)*3.1415927410125732)*2)*$f(this.waves))+ this.phase))));
}
}
Fits(e){{return((((this.tradeLevel===e.get_Item(_f6))&&(this.returnLevel===e.get_Item(_f7)))&&(this.width===_bp(this.seed,e)))&&(this.share===(((this.tradeLevel>0)||(this.returnLevel>0))?e.get_Item(_f8):0)));
}
}
FromEdge(F){let $1;{let aV=$f(this.Across(F)- $f(this.Band(F)));
return $f(($1=$f(1 - aV),((aV<$1)?aV:$1))*this.width);
}
}
SlackShare(F){let $1,$2,$3;{return $f($f(1 -($1=$f(this.FromEdge(F)/ 1500),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))))*$f(1 - _bj(F)));
}
}
Trade(F){{return((this.Band(F)&1)===0);
}
}
get TradeWindLevel(){{return $f(this.tradeLevel*1.149999976158142);
}
}
Wind_Vector2_Single(F,aT){let $1;{let aW=_bo(F);
let aX=_bm(F);
let aY=this.BeltWind(F);
if((aW>0)){(aY=_9j(aY,_9k(_bn(45),_4r($f(this.tradeLevel*1.149999976158142))),aW));
}if((aX>0)){(aY=_9j(aY,_9k(_bn(0),_4r(($1=$f(0.5*$f(1 - _a0(aT))),$f(1.399999976158142 + $f($f(3.200000047683716 - 1.399999976158142)*_90($1)))))),aX));
}return aY;
}
}
$new_Int32_PaceSettings(a,e){let $1,$2,$3,$4,$5;{(this.seed=a);
let aZ=$f(($1=e.get_Item(_f9),(($1>8)?$1:8))*1000);
(this.width=($2=$f(aZ - 3000),$3=$f(aZ + 3000),$4=_5l(a,14,0,901),$f($2 + $f($f($3 - $2)*_90($4)))));
(this.offset=$f(_5l(a,14,1,901)*this.width));
(this.phase=$f($f(_5l(a,14,2,901)*3.1415927410125732)*2));
(this.waves=(2 +($5=$f(_5l(a,14,3,901)*2.999000072479248),$i(Math.floor($5)))|0));
(this.tradeLevel=e.get_Item(_f6));
(this.returnLevel=e.get_Item(_f7));
(this.share=(((this.tradeLevel>0)||(this.returnLevel>0))?e.get_Item(_f8):0));
}
return this;}
}
class _1u extends _3{
constructor(){super();}
get Name(){{return "belts";
}
}
get Order(){{return 35;
}
}
get Settings(){{return [_f6,_f7,_f8,_f9];
}
}
}
function _1v(ba){let $1,$2,$3,$4,$5,$6,$7;{return $f(($1=$f($f(56100 - ba.y)/ 1000),$f(0.5*$f(_9y(_ex,$1)+ _9y(_ey,$1))))+($2=ba.y,$3=$f($f(56100 - $2)/ 1000),$4=$f(0.5*$f(_9y(_ex,$3)- _9y(_ey,$3))),$7=$f($f(Math.sin($f($f(90 - Math.abs($f(($5=$f($f(56100 - $2)/ 1000),(($5<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($5 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($5 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))/ $f(Math.sin($f($f(90 - Math.abs($f(($6=$f($f(56100 - $2)/ 1000),(($6<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($6 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($6 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))),$f($f($f($4*$7)*$f(1 - $f(0.5*_90(0))))*((1===1)?2:((1===2)?2.200000047683716:1)))));
}
}
function _1w(bb){{return((bb===0)||(bb===4));
}
}
function _1x(a,bc,c,bd,be,bf){{return((Number(bd)>=bf)&&($storm(a,bc,c,$l(2048n + bd),21)<be));
}
}
function _1y(a,bc,c){let $1,$2;{let bg=new _0();
let bh=new _1h().$new($f(((Number(bc)+(Number(c)*0.5))*8000)),$f($f($lf(c)*8000)*0.8660253882408142));
if(((_1z(bh)<=0)&&(_1z(_9m(bh,new _1h().$new(0,(-8000))))<=0))){return bg;
}(_c4??(_c4=[]));
_4c(a,bh,8000,_c4);
let bi=(-1);
for(let A of _c4){{if((!($1=_49().KindOf(A),(($1===0)||($1===4)))||!_7b(bc,c,A.centre))){continue;
}let bj=_1z(A.centre);
if(((bj<=0)||($f(bj + $f(_49().Peak(A)*9.999999747378752E-05))<=bi))){continue;
}(bi=$f(bj + $f(_49().Peak(A)*9.999999747378752E-05)));
(bg=($2=new _0(),($2.any=true),($2.at=A.centre),($2.heat=bj),$2));
}
}
return bg;
}
}
function _1z(ba){let $1,$2;{return($1=_1v(ba),$2=_90($f($f($1 - 34)/ $f(39 - 34))),$f($f($2*$2)*$f(3 - $f(2*$2))));
}
}
function _20(bk,e,f,g){let $1,$2,$3,$4,$5,$6,$7,$8;{return($1=e.Sun,$2=((((bk - _6n(e.Weather(0),e))/ e.DaySeconds)+($f(e.startHour + f)/ 24))+($round(($f($f(24*_by(_eu.x,g))/ 240000)*3600))/ 86400)),((($1.slow>0)&&(($1.slow<1)||($1.longer>0)))?($3=((Math.floor((($2*24)/ 12))*12)+ 6),$4=((($2 - Math.floor($2))<0.5)?(-$1.longer):$1.longer),$5=((($2*24)- $3)-(false?0:$4)),$6=Math.abs($5),$7=(((($2 - Math.floor($2))<0.5)===($5<0))?$1.quickNight:$1.quick),$8=(false?$1.Clock($6,$7):$1.Sky($6,$7)),((($3 +(false?$4:0))+(($5<0)?(-$8):$8))/ 24)):$2));
}
}
function _21(a,bc,c){let $1,$2;{let bg;if(((_c2==null)||(_c3 !==a))){(_c2=new $Table());
(_c3=a);
}
let o=$l($l(bc*4096n)+ c);
if(($2=_c2.read(o,($1={v:null}),new _0()),(bg=$1.v),$2)){return bg;
}(bg=_1y(a,bc,c));
_c2.set(o,bg);
return bg;
}
}
function _22(a,b,bc,c,bk,e,f,bl,bm,m,aq){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35,$36,$37,$38,$39,$40,$41,$42,$43,$44,$45,$46,$47,$48,$49,$50,$51,$52,$53,$54,$55,$56,$57,$58,$59,$60,$61,$62,$63,$64,$65,$66,$67,$68,$69;{let aF=e.get_Item(_c1);
if((((bl<=0)||(bm<=0))||(aF<=0))){return;
}let bg=_21(a,bc,c);
if(!bg.any){return;
}let O=_20(bk,e,f,bg.at.x);
let bd=$dl(Math.floor(O));
let bn=$f(((O - Number(bd))*24));
if(((bn<10)||(bn>18.5))){return;
}let bf=((3 +($f(e.startHour + f)/ 24))+($round(($f($f(24*_by(_eu.x,bg.at.x))/ 240000)*3600))/ 86400));
if(!_1x(a,bc,c,bd,$f($f(bg.heat*aF)*bl),Math.ceil(bf))){return;
}let bo=_24(a,bc,c,bd,bm);
let k=$f(($1=_90($f($f(bn - 13.5)/ $f(14 - 13.5))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(bn - 17.5)/ $f(17 - 17.5))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
let bp=$f(($3=_90($f($f(bn - 10)/ $f(13.5 - 10))),$f($f($3*$3)*$f(3 - $f(2*$3))))*($4=_90($f($f(bn - 18.5)/ $f(17.5 - 18.5))),$f($f($4*$4)*$f(3 - $f(2*$4)))));
let M=e.Sun;
let bq=$f($f((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?$f(((($5=(17 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($6=((Math.floor((($5*24)/ 12))*12)+ 6),$7=((($5 - Math.floor($5))<0.5)?(-M.longer):M.longer),$8=((($5*24)- $6)-(true?0:$7)),$9=Math.abs($8),$10=(((($5 - Math.floor($5))<0.5)===($8<0))?M.quickNight:M.quick),$11=(true?M.Clock($9,$10):M.Sky($9,$10)),((($6 +(true?$7:0))+(($8<0)?(-$11):$11))/ 24)):$5))-($12=(14 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($13=((Math.floor((($12*24)/ 12))*12)+ 6),$14=((($12 - Math.floor($12))<0.5)?(-M.longer):M.longer),$15=((($12*24)- $13)-(true?0:$14)),$16=Math.abs($15),$17=(((($12 - Math.floor($12))<0.5)===($15<0))?M.quickNight:M.quick),$18=(true?M.Clock($16,$17):M.Sky($16,$17)),((($13 +(true?$14:0))+(($15<0)?(-$18):$18))/ 24)):$12)))*24)):$f(17 - 14))/ 24)*$f(e.DaySeconds));
let br=$f($f((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?$f(((($19=(bn / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($20=((Math.floor((($19*24)/ 12))*12)+ 6),$21=((($19 - Math.floor($19))<0.5)?(-M.longer):M.longer),$22=((($19*24)- $20)-(true?0:$21)),$23=Math.abs($22),$24=(((($19 - Math.floor($19))<0.5)===($22<0))?M.quickNight:M.quick),$25=(true?M.Clock($23,$24):M.Sky($23,$24)),((($20 +(true?$21:0))+(($22<0)?(-$25):$25))/ 24)):$19))-($26=(14 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($27=((Math.floor((($26*24)/ 12))*12)+ 6),$28=((($26 - Math.floor($26))<0.5)?(-M.longer):M.longer),$29=((($26*24)- $27)-(true?0:$28)),$30=Math.abs($29),$31=(((($26 - Math.floor($26))<0.5)===($29<0))?M.quickNight:M.quick),$32=(true?M.Clock($30,$31):M.Sky($30,$31)),((($27 +(true?$28:0))+(($29<0)?(-$32):$32))/ 24)):$26)))*24)):$f(bn - 14))/ 24)*$f(e.DaySeconds));
let bs=(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?$f(((($33=(14 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($34=((Math.floor((($33*24)/ 12))*12)+ 6),$35=((($33 - Math.floor($33))<0.5)?(-M.longer):M.longer),$36=((($33*24)- $34)-(true?0:$35)),$37=Math.abs($36),$38=(((($33 - Math.floor($33))<0.5)===($36<0))?M.quickNight:M.quick),$39=(true?M.Clock($37,$38):M.Sky($37,$38)),((($34 +(true?$35:0))+(($36<0)?(-$39):$39))/ 24)):$33))-($40=(13.5 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($41=((Math.floor((($40*24)/ 12))*12)+ 6),$42=((($40 - Math.floor($40))<0.5)?(-M.longer):M.longer),$43=((($40*24)- $41)-(true?0:$42)),$44=Math.abs($43),$45=(((($40 - Math.floor($40))<0.5)===($43<0))?M.quickNight:M.quick),$46=(true?M.Clock($44,$45):M.Sky($44,$45)),((($41 +(true?$42:0))+(($43<0)?(-$46):$46))/ 24)):$40)))*24)):$f(14 - 13.5)):0.5);
if((aq !=null)){_44(aq,_9m(bg.at,new _1h().$new($f($lf($l(b - bc))*8000),0)),_9s(),bo,($47=_90($f($f(bn - 17.5)/ $f(17 - 17.5))),$f($f($47*$47)*$f(3 - $f(2*$47)))),$f(br +($48=e.get_Item(_d9),$49=$f($f(bs / 24)*$f(e.DaySeconds)),$f($f($f(0.6000000238418579*$49)+ $f($48 /((bo<0.3333333432674408)?6:((bo<0.75)?5:4))))+ 60))));
}let F=_9m(bg.at,new _1h().$new($f($lf($l(b - bc))*8000),0));
let bt=($50=new _10(),($50.at=F),($50.from=F),($50.to=F),($50.size=bo),($50.storm=k),($50.towers=bp),($50.flash=$f(((bo<0.3333333432674408)?$f(0.02500000037252903*((0.20000000298023224 !==0.3333333432674408)?_90($f($f(bo - 0.20000000298023224)/ $f(0.3333333432674408 - 0.20000000298023224))):0)):((bo<0.75)?$f(0.02500000037252903 + $f($f(0.25 - 0.02500000037252903)*_90(((0.3333333432674408 !==0.75)?_90($f($f(bo - 0.3333333432674408)/ $f(0.75 - 0.3333333432674408))):0)))):$f(0.5 + $f($f(1 - 0.5)*_90(((0.75 !==1)?_90($f($f(bo - 0.75)/ $f(1 - 0.75))):0))))))*($53=$f(k*($52=($51=$f(3.1415927410125732*_90($f(br /((bq>1)?bq:1)))),$f(Math.sin($51))),$f(0.5 + $f($f(1 - 0.5)*_90($52))))),$55=$f($f(0.30000001192092896*bp)*($54=_90($f($f(bo - 0.550000011920929)/ $f(1 - 0.550000011920929))),$f($f($54*$54)*$f(3 - $f(2*$54))))),(($53>$55)?$53:$55)))),($50.key=_75(a,bc,c,$l(2048n + bd))),$50);
let bu=((bt.storm>0)?$f(2 + bt.storm):((bt.towers>0)?$f(1 + bt.towers):$f(0.9990000128746033*($56=bt.cirrus,$59=($57=bt.high,$58=bt.mid,(($57>$58)?$57:$58)),(($56>$59)?$56:$59)))));
if((bu<=($60=m.other,(($60.storm>0)?$f(2 + $60.storm):(($60.towers>0)?$f(1 + $60.towers):$f(0.9990000128746033*($61=$60.cirrus,$64=($62=$60.high,$63=$60.mid,(($62>$63)?$62:$63)),(($61>$64)?$61:$64)))))))){return;
}if((bu<=($65=m.Own,(($65.storm>0)?$f(2 + $65.storm):(($65.towers>0)?$f(1 + $65.towers):$f(0.9990000128746033*($66=$65.cirrus,$69=($67=$65.high,$68=$65.mid,(($67>$68)?$67:$68)),(($66>$69)?$66:$69)))))))){(m.other=bt);
return;
}
(m.other=m.Own);
(m.Own=bt);
(m.overheadAt=(bk - br));
}
}
function _23(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _24(a,bc,c,bd,bm){{return _90($f($f(0.3499999940395355 + $f($f(0.699999988079071 - 0.3499999940395355)*_90($storm(a,bc,c,$l(2048n + bd),22))))*bm));
}
}
function _25(I){{return(I.startsWith("-")?I:("-" +(I??'')));
}
}
function _26(bx){{if(!_29(bx,"-all-new")){return _2a(bx,bx);
}let ak=_27(bx);
let by=bx.slice();
for(let aG of _c5){{if((!_29(bx,aG.flag)&&!ak.includes(aG.flag))){by.push(aG.flag);
}}}
return _2a(by.slice(),bx);
}
}
function _27(bz){{let bA=[];
{let b=0;
for(;(b<bz.length);(b=(b + 1|0))){if(($at(bz,b)==="-not")){{let o=(b + 1|0);
for(;(((o<bz.length)&&($at(bz,o).length>0))&&($code($at(bz,o),0)!==45));(o=(o + 1|0))){bA.push(_25($at(bz,o)));
}}
}}}
return bA;
}
}
function _28(bx,bB){{let bC=_29(bx,"-nothing-new");
let by=_29(bx,"-all-new");
if((bC?!by:(by||!bB))){return _26(bx);
}let bD=[];
for(let aK of bx){{if((aK !=="-all-new")){bD.push(aK);
}}}
if(!bC){bD.push("-all-new");
}return _26(bD.slice());
}
}
function _29(bz,bE){{return(bz.indexOf(bE)>=0);
}
}
function _2a(bF,bx){{if(!_29(bF,_25("village-weather"))){return bF;
}let ak=_27(bx);
let by=bF.slice();
for(let I of _c6){{if((!_29(bF,_25(I))&&!ak.includes(_25(I)))){by.push(_25(I));
}}}
return by.slice();
}
}
function _2b(bG,bH,bI,m,e,f){let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let bJ=($round(($f($f(24*_by(_eu.x,m.x))/ 240000)*3600))/ 86400);
let bd=e.DaySeconds;
let an=_6n(e.Weather(0),e);
let bK=($f(e.startHour + f)/ 24);
let bL=($1=e.Sun,((($1.slow>0)&&(($1.slow<1)||($1.longer>0)))?($9=$f((($2=(13 / 24),((($1.slow>0)&&(($1.slow<1)||($1.longer>0)))?($3=((Math.floor((($2*24)/ 12))*12)+ 6),$4=((($2 - Math.floor($2))<0.5)?(-$1.longer):$1.longer),$5=((($2*24)- $3)-(true?0:$4)),$6=Math.abs($5),$7=(((($2 - Math.floor($2))<0.5)===($5<0))?$1.quickNight:$1.quick),$8=(true?$1.Clock($6,$7):$1.Sky($6,$7)),((($3 +(true?$4:0))+(($5<0)?(-$8):$8))/ 24)):$2))*24)),_8z($f($9 - $f($f(Math.floor($f($9 / 24)))*24)),0,24)):13));
let bM=(an +(((($round((((((bG - an)/ bd)+ bK)+ bJ)-(bL / 24)))+(bL / 24))- bK)- bJ)*bd));
{let o=0;
for(;((o<3)&&(bM<bH));(o=(o + 1|0))){(bM=(bM + bd));
}}
return(((bM>=bH)&&(bM<=bI))?bM:bG);
}
}
function _2c(b,c,bN){let $1;{return _br(b,(Number(c)*0.5),bN,($1=$i($round($f(240000 / bN))),((1>$1)?1:$1)));
}
}
function _2d(a,w,N,e,f,bO,i){let $1,$2,$3;{let aV=_2k(a,w,N,e,f);
if((aV===1)){return 1;
}let bP=$f($f(1 -($1=_2q(a,w,N,e,bO,f),$2=_90($f($f($1 - 0)/ $f(0.699999988079071 - 0))),$f($f($2*$2)*$f(3 - $f(2*$2)))))*$f(1 -($3=_90($f($f(i - 10)/ $f(16 - 10))),$f($f($3*$3)*$f(3 - $f(2*$3))))));
return $f(1 - $f($f(1 - aV)*bP));
}
}
function _2e(a,b,c,d,m,e,f){let $4,$5,$6,$7,$8;{const bQ=(bK)=>{{let bv=$i(Math.floor(((((bK - bR)- 30)- an)/ 30)));
if(((bv<0)||$at(_ch,Math.min(bv,(bS - 1|0))))){return 0;
}{let o=(bv + 1|0);
for(;(o<bS);(o=(o + 1|0))){if($at(_ch,o)){return $f((((an + $f($f((o - 1|0))*30))- bK)- 120));
}}}
return 3.4028234663852886E+38;
}
};
const bT=(bK)=>{let $1,$2,$3;{let bU=($1=bQ(bK),$2=$f(((bV - 120)- bK)),(($1<$2)?$1:$2));
return((bU>=bW)?($3=new _2(),($3.start=bK),($3.lasts=((bX<bU)?bX:bU)),$3):bY);
}
};
let bY=($4=new _2(),($4.start=NaN),$4);
let bZ=_2i(e);
let ca=(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3);
let cb=((Number(d)+ ca)*bZ);
let bV=(cb + bZ);
let aM=($5=e.get_Item(_c8),$6=e.get_Item(_c9),(($5<$6)?$5:$6));
let au=($7=e.get_Item(_c8),$8=e.get_Item(_c9),(($7>$8)?$7:$8));
if(($calm(a,b,c,d,13)>_2g(m))){return bY;
}let bX=$f($f($f(aM + $f($f(au - aM)*_90($calm(a,b,c,d,11))))*60)*$f(1 + $f(0.5*_2o(a,m,e))));
let bR=$f(e.get_Item(_ca)*60);
let bH=(cb + bR);
let bI=((bV - bX)- 120);
if((bI<=bH)){return bY;
}let bG=(bH +($calm(a,b,c,d,12)*(bI - bH)));
if((_2f(m)>=0.5)){(bG=_2b(bG,bH,bI,m,e,f));
}let bW=$f(aM*60);
let bS=($i(Math.ceil((bZ / 30)))+ 3|0);
if(((_ch==null)||(_ch.length<bS))){(_ch=$made(bS,()=>false));
}let an=(cb - 30);
let cc=(_cj??(_cj=new _1p()));
let cd=e.$copy();
cd.set_Item(_e0,0);
{let o=0;
for(;(o<bS);(o=(o + 1|0))){let N=((an + $f($f(o)*30))*e.weatherPace);
$put(_ch,o,(_2q(a,m,N,e,null,f)>0.10000000149011612));
if(($at(_ch,o)||(((o&1)===1)&&!$at(_ch,(o - 1|0))))){continue;
}_as(a,N,_5i(cd.$copy()),m,cc,1000,f);
(cc.weatherTime=NaN);
$put(_ch,o,(_b2(a,m,cc).magnitude>8));
}
}
let aP=($i(Math.ceil(((bV - cb)/ 30)))+ 1|0);
{let ce=0;
for(;(ce<=aP);(ce=(ce + 1|0))){let ac=(bG + $f($f(ce)*30));
let cf=(bG - $f($f(ce)*30));
if((((ac<=((bV - bW)- 120))&&(ac>=bH))&&!Number.isNaN(bT(ac).start))){return bT(ac);
}if(((((ce>0)&&(cf>=bH))&&(cf<=((bV - bW)- 120)))&&!Number.isNaN(bT(cf).start))){return bT(cf);
}}
}
return bY;
}
}
function _2f(m){let $1,$2,$3,$4;{return _90($f($f(($1=$f($f(56100 - m.y)/ 1000),$f(0.5*$f(_9y(_ex,$1)+ _9y(_ey,$1))))-($2=$f($f(56100 - _eu.y)/ 1000),$f(0.5*$f(_9y(_ex,$2)+ _9y(_ey,$2)))))/ $f(($3=$f($f(56100 - $f(56100 - 120000))/ 1000),$f(0.5*$f(_9y(_ex,$3)+ _9y(_ey,$3))))-($4=$f($f(56100 - _eu.y)/ 1000),$f(0.5*$f(_9y(_ex,$4)+ _9y(_ey,$4)))))));
}
}
function _2g(m){let $1,$2,$3,$4,$5;{return($5=_90($f($f(($1=$f($f(56100 - m.y)/ 1000),$f(0.5*$f(_9y(_ex,$1)+ _9y(_ey,$1))))-($2=$f($f(56100 - 56100)/ 1000),$f(0.5*$f(_9y(_ex,$2)+ _9y(_ey,$2)))))/ $f(($3=$f($f(56100 - _eu.y)/ 1000),$f(0.5*$f(_9y(_ex,$3)+ _9y(_ey,$3))))-($4=$f($f(56100 - 56100)/ 1000),$f(0.5*$f(_9y(_ex,$4)+ _9y(_ey,$4))))))),$f(0.5 + $f($f(1 - 0.5)*_90($5))));
}
}
function _2h(cg){{return _90($f(1 - cg));
}
}
function _2i(e){{return(e.get_Item(_c7)*e.DaySeconds);
}
}
function _2j(a,b,c,d,m,e,f){let $1,$2;{let ch;let l=new _1().$new(a,b,c,d,e,f);
if(($2=_cd.read(l,($1={v:null}),new _2()),(ch=$1.v),$2)){return ch;
}let ci=$getOrAdd(_ce,l,((ck)=>{{return $lazy((()=>{let $5,$6;{let cj;if(($6=_cd.read(l,($5={v:null}),new _2()),(cj=$5.v),$6)){return cj;
}(_cf=(_cf + 1|0));
return _2e(a,b,c,d,m,e,f);
}
}));
}
}));
{(ch=ci.value());
}if(((_cf - _cg|0)>8192)){_cd.clear();
(_cg=_cf);
}
_cd.set(l,ch);
_ce.delete(l);
return ch;
}
}
function _2k(a,w,N,e,f){let $1,$2;{if(((Number.isNaN(N)||(e.get_Item(_c7)<=0))||(e.weatherPace<=0))){return 1;
}(w=_bz(w));
let bk=_6n(N,e);
let bZ=_2i(e);
let bN=_2p(e);
let cl=$f(bN*0.8660253882408142);
let cm=$f(w.y / cl);
let cn=$dl($round(cm));
let co=$dl($round($f($f(w.x / bN)- $f(cm*0.5))));
let i=0;
let cp=3.4028234663852886E+38;
let cq=3.4028234663852886E+38;
let x=(_ck??(_ck=$made(9,()=>0)));
let F=(_cl??(_cl=$made(9,()=>new _1h())));
{let o=0;
for(;(o<9);(o=(o + 1|0))){$put(F,o,_2r(a,$l($l(co - 1n)+ BigInt((o % 3|0))),$l($l(cn - 1n)+ BigInt((o / 3|0))),bN));
$put(x,o,_9o($at(F,o),w).magnitude);
if(($at(x,o)<cp)){(cq=cp);
(cp=$at(x,o));
(i=o);
}
else{if(($at(x,o)<cq)){(cq=$at(x,o));
}}}
}
let aV=1;
{let o=0;
for(;(o<9);(o=(o + 1|0))){let aK=((o===i)?($1=_90($f($f($f(cq - cp)-(-2000))/ $f(2000 -(-2000)))),$f($f($1*$1)*$f(3 - $f(2*$1)))):($2=_90($f($f($f(cp - $at(x,o))-(-2000))/ $f(2000 -(-2000)))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
if((aK<=0)){continue;
}let c=$l($l(cn - 1n)+ BigInt((o / 3|0)));
let b=_2c($l($l(co - 1n)+ BigInt((o % 3|0))),c,bN);
let ca=(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3);
let cr=$dl(Math.floor(((bk / bZ)- ca)));
let cs=_2j(a,b,c,cr,_2r(a,b,c,bN),e,f);
if(Number.isNaN(cs.start)){continue;
}let m=_2m($f((bk - cs.start)),cs.lasts,$f(e.get_Item(_ca)*60));
if((m !==1)){(aV=$f(aV*$f(1 - $f(aK*$f(1 - m)))));
}}
}
return aV;
}
}
function _2l(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _2m(br,bX,bR){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{if(((br<(-bR))||(br>$f(bX + 120)))){return 1;
}if((br<0)){return $f($f($f($f(1 - $f($at(_cc,0)*($1=(-bR),$2=_90($f($f(br - $1)/ $f($f((-bR)+ 20)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))))- $f($at(_cc,1)*($3=$f($f((-2)*bR)/ 3),$4=_90($f($f(br - $3)/ $f($f($f($f((-2)*bR)/ 3)+ 20)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4))))))- $f($at(_cc,2)*($5=$f((-bR)/ 3),$6=_90($f($f(br - $5)/ $f($f($f((-bR)/ 3)+ 20)- $5))),$f($f($6*$6)*$f(3 - $f(2*$6))))))- $f($at(_cc,3)*($7=_90($f($f(br -(-20))/ $f(0 -(-20)))),$f($f($7*$7)*$f(3 - $f(2*$7))))));
}if((br<=bX)){return 0;
}return $f(($8=_90($f($f(br - bX)/ $f($f(bX + 50)- bX))),$f($f($8*$8)*$f(3 - $f(2*$8))))*$f(1 + $f(0.5*$f(1 -($9=$f(bX + 50),$10=_90($f($f(br - $9)/ $f($f(bX + 120)- $9))),$f($f($10*$10)*$f(3 - $f(2*$10))))))));
}
}
function _2n(w,bO){let $1,$2,$3,$4,$5,$6;{let ct=new _1n();
let cu=0;
let cv=0;
_6f(w,bO,ct,{get v(){return cu;},set v($q){(cu=$q);}},{get v(){return cv;},set v($q){(cv=$q);}});
return($3=($1=ct.storm,$2=ct.cirrus,(($1>$2)?$1:$2)),$6=($4=ct.high,$5=ct.mid,(($4>$5)?$4:$5)),(($3>$6)?$3:$6));
}
}
function _2o(a,m,e){let $1,$2,$3;{return $f(($1=_2f(m),$2=((e.get_Item(_f8)>0)?_bk(a,e).SlackShare(m):0),(($1>$2)?$1:$2))*($3=_90($f($f(Math.abs($f(m.y - _eu.y))- 6000)/ $f(12000 - 6000))),$f($f($3*$3)*$f(3 - $f(2*$3)))));
}
}
function _2p(e){let $1,$2,$3;{return($2=$f(($1=e.get_Item(_cb),(($1>0.5)?$1:0.5))*1000),$f(240000 / $f(($3=$i($round($f(240000 / $2))),((1>$3)?1:$3)))));
}
}
function _2q(a,w,N,e,bO,f){{if(((((((bO==null)||bO.ruin.on)||(bO.siteNi<=0))||Number.isNaN(bO.weatherTime))||(bO.weatherTime !==N))||(bO.hourShift !==f))){(bO=(_ci??(_ci=new _1p())));
(bO.hourShift=f);
_6v(a,N,e,w,0,bO,f);
}
return _2n(w,bO);
}
}
function _2r(a,b,c,bN){{let bc=_2c(b,c,bN);
return new _1h().$new($f($f(((Number(b)+(Number(c)*0.5))*bN))+ $f($f($f($calm(a,bc,c,0n,1)- 0.5)*0.30000001192092896)*bN)),$f($f(($f($lf(c)*bN)*0.8660254))+ $f($f($f($calm(a,bc,c,0n,2)- 0.5)*0.30000001192092896)*bN)));
}
}
function _2s(){{return(_cm??(_cm=_28(['boat'],false)));
}
}
function _2t(I){{return(_2s().indexOf(I)>=0);
}
}
function _2u(cw,aF){let $1;{return($1=_8z(cw,0.4000000059604645,0.47999998927116394),$f(cw + $f($f($1 - cw)*_90(aF))));
}
}
function _2v(cx,aF){{return $f(cx + $f($f(((cx<0.07999999821186066)?cx:0.07999999821186066)- cx)*_90(aF)));
}
}
function _2w(e){{return((e.get_Item(_cn)>0)&&(e.weatherPace>0));
}
}
function _2x(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _2y(e){{return(_2w(e)?(e.get_Item(_cn)*60):0);
}
}
function _2z(w,N,e){let $1,$2,$3;{if(((Number.isNaN(N)||(N<0))||!_2w(e))){return 0;
}let cy=(_6n(N,e)- _2y(e));
if((cy>=900)){return 0;
}return $f(($1=_90($f($f($f(cy)- 900)/ $f(0 - 900))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_bt(w,_eu),$3=_90($f($f($2 - 45000)/ $f(25000 - 45000))),$f($f($3*$3)*$f(3 - $f(2*$3)))));
}
}
function _30(cz,av,N,cA,cB,cC,e){{if(!_2w(e)){return false;
}let an=Math.max(0,cA);
let cD=Math.min((_2y(e)*e.weatherPace),cB);
if((an>=cD)){return false;
}let cE=(0.5*(an + cD));
let cF=_9o(_bv(_9m(cz,_9k(av,$f(((cE - N)*20)))),_eu),_eu);
let cG=$f(((0.5*(cD - an))*20));
let cH=_8z(_9i(cF,av),(-cG),cG);
(cC=$f(cC + 6000));
return(_9o(cF,_9k(av,cH)).sqrMagnitude<$f(cC*cC));
}
}
function _31(a,N,e,av,cI,F,cJ){{(F.v=new _1h());
(cJ.v=0);
if((!_2w(e)||(N<0))){return false;
}let bk=_6n(N,e);
let bX=(_2y(e)*1.2000000476837158);
if((bk>=bX)){return false;
}(cJ.v=$f(0.2800000011920929 + $f($f(1 - 0.2800000011920929)*_90($f((bk / bX))))));
let aB=new _1h().$new(av.y,(-av.x));
if((_9i(aB,_61().ToTheVillage(a))<0)){(aB=_9n(aB));
}(F.v=_bv(_9m(_9m(_eu,_9k(aB,22000)),_9k(av,$f(((bk -(0.5*bX))*6)))),cI));
return true;
}
}
function _32(a){{return _9k(_61().ToTheVillage(a),6.400000095367432);
}
}
function _33(a,b,c,d,cK){let $1;{let cL=$dl(Math.floor($f(cK.x / 600)));
let cM=$dl(Math.floor($f(cK.y / 600)));
let bi=3.4028234663852886E+38;
{let bv=$l(cL - 1n);
for(;(bv<=$l(cL + 1n));(bv=$l(bv + 1n))){{let bw=$l(cM - 1n);
for(;(bw<=$l(cM + 1n));(bw=$l(bw + 1n))){let bS=$l($l(bv*7919n)+ $l(bw*104729n));
let F=new _1h().$new($f($f($f($lf(bv)+ 0.5)+ $f($f($fog(a,b,c,d,bS,21)- 0.5)*0.6000000238418579))*600),$f($f($f($lf(bw)+ 0.5)+ $f($f($fog(a,b,c,d,bS,22)- 0.5)*0.6000000238418579))*600));
(bi=($1=$f($f($fog(a,b,c,d,bS,23)*10)+ $f(_9o(cK,F).magnitude / 12)),((bi<$1)?bi:$1)));
}
}
}}
return bi;
}
}
function _34(a,w,N,e,f){{let bv=_3d(a,w,N,e,f);
if(((((bv.fog<=0)&&(bv.haze<=0))&&(bv.ease<=0))||!_4y(e))){return bv;
}let ak=$f(1 - _52(w,_4x(a,N,e,w)));
(bv.fog=$f(bv.fog*ak));
(bv.haze=$f(bv.haze*ak));
(bv.ease=$f(bv.ease*ak));
return bv;
}
}
function _35(b,c,bN){let $1;{return _br(b,(Number(c)*0.5),bN,($1=$i($round($f(240000 / bN))),((1>$1)?1:$1)));
}
}
function _36(aI){let $1,$2;{return $f(($1=$f($f(56100 - $f(aI - 15000))/ 1000),$f(0.5*$f(_9y(_ex,$1)+ _9y(_ey,$1))))-($2=_9y(_ez,$f($f(56100 - aI)/ 1000)),(((-1.7999999523162842)>$2)?(-1.7999999523162842):$2)));
}
}
function _37(m){let $1,$2,$3,$4,$5,$6,$7,$8,$9;{return($7=_8z($f(($1=m.y,$f(($2=$f($f(56100 - $f($1 - 15000))/ 1000),$f(0.5*$f(_9y(_ex,$2)+ _9y(_ey,$2))))-($3=_9y(_ez,$f($f(56100 - $1)/ 1000)),(((-1.7999999523162842)>$3)?(-1.7999999523162842):$3))))/($4=_eu.y,$f(($5=$f($f(56100 - $f($4 - 15000))/ 1000),$f(0.5*$f(_9y(_ex,$5)+ _9y(_ey,$5))))-($6=_9y(_ez,$f($f(56100 - $4)/ 1000)),(((-1.7999999523162842)>$6)?(-1.7999999523162842):$6))))),1,3),$9=($8=_90($f($f(Math.abs($f(m.y - _eu.y))- 6000)/ $f(12000 - 6000))),$f($f($8*$8)*$f(3 - $f(2*$8)))),$f(1 + $f($f($7 - 1)*_90($9))));
}
}
function _38(a,w,N,e,f){{if(((Number.isNaN(N)||(e.get_Item(_co)<=0))||(e.weatherPace<=0))){return 1;
}return $f(1 - $f(0.6000000238418579*_34(a,w,N,e,f).ease));
}
}
function _39(a,b,c,d,m,e,f){let $17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30;{const cN=(H)=>{{return $i(Math.floor(((H - an)/ 30)));
}
};
const bT=(bK)=>{{if((((bK<cb)||(bK>=bV))||((bK - cO)<cP))){return false;
}let bv=cN((bK - cO));
let bw=(cN((bK + cQ))+ 1|0);
let ce=cN(bK);
if(((bv<0)||(bw>=bS))){return false;
}{let o=bv;
for(;(o<=bw);(o=(o + 1|0))){if(($at(_d0,o)||((o>=ce)&&$at(_d1,o)))){return false;
}}}
return true;
}
};
const cR=(bK,cS)=>{let $1;{return($1=new _b(),($1.start=bK),($1.lasts=bX),($1.drift=_9k($at(_d2,cN(bK)),0.4000000059604645)),($1.why=cS),$1);
}
};
const cT=(cU)=>{let $2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16;{return($2=$f(6 + cU),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?$f(((($3=($2 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($4=((Math.floor((($3*24)/ 12))*12)+ 6),$5=((($3 - Math.floor($3))<0.5)?(-M.longer):M.longer),$6=((($3*24)- $4)-(true?0:$5)),$7=Math.abs($6),$8=(((($3 - Math.floor($3))<0.5)===($6<0))?M.quickNight:M.quick),$9=(true?M.Clock($7,$8):M.Sky($7,$8)),((($4 +(true?$5:0))+(($6<0)?(-$9):$9))/ 24)):$3))-($10=(6 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($11=((Math.floor((($10*24)/ 12))*12)+ 6),$12=((($10 - Math.floor($10))<0.5)?(-M.longer):M.longer),$13=((($10*24)- $11)-(true?0:$12)),$14=Math.abs($13),$15=(((($10 - Math.floor($10))<0.5)===($13<0))?M.quickNight:M.quick),$16=(true?M.Clock($14,$15):M.Sky($14,$15)),((($11 +(true?$12:0))+(($13<0)?(-$16):$16))/ 24)):$10)))*24)):$f($2 - 6)));
}
};
let bY=($17=new _b(),($17.start=NaN),$17);
if(_3l(a,m,d,e)){return bY;
}let bZ=_3f(e);
let ca=(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3);
let bn=(e.DaySeconds / 24);
let cb=((Number(d)+ ca)*bZ);
let bV=(cb + bZ);
let aM=($18=e.get_Item(_cp),$19=e.get_Item(_cq),(($18<$19)?$18:$19));
let au=($20=e.get_Item(_cp),$21=e.get_Item(_cq),(($20>$21)?$20:$21));
let bX=$f($f($f(aM + $f($f(au - aM)*_90($fog(a,b,c,d,0n,11))))*60)*_37(m));
let cO=$f(e.get_Item(_cs)*60);
let cQ=$f($f(47.5 + bX)+ 60);
let cP=Math.max(_7d(e),_2y(e));
let an=(((cb - bn)- cO)- 30);
let bS=($i(Math.ceil(((((bV + cQ)+ 30)- an)/ 30)))+ 2|0);
if(((_d0==null)||(_d0.length<bS))){(_d0=$made(bS,()=>false));
(_d1=$made(bS,()=>false));
(_d2=$made(bS,()=>new _1h()));
}
let P=(_d3??(_d3=new _1p()));
let cV=new _a().$new(a,b,c,0n,e,f);
{let o=0;
for(;(o<bS);(o=(o + 1|0))){let cW=_3n(cV,(an + $f($f(o)*30)),a,m,e,P,f);
$put(_d2,o,cW.own);
$put(_d0,o,(cW.own.magnitude>7));
$put(_d1,o,((cW.rain>0.20000000298023224)||(cW.storm>0.10000000149011612)));
}
}
{let o=1;
for(;(o<bS);(o=(o + 1|0))){if((!$at(_d1,(o - 1|0))||$at(_d1,o))){continue;
}let bK=((an + $f($f(o)*30))+($f($fog(a,b,c,d,BigInt(o),13)*0.30000001192092896)*bn));
if(bT(bK)){return cR(bK,2);
}}
}
let M=e.Sun;
let cX=(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?cT((-1)):(-1));
let cY=(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?cT((-0.30000001192092896)):(-0.30000001192092896));
let bJ=($round(($f($f(24*_by(_eu.x,m.x))/ 240000)*3600))/ 86400);
let cZ=($f(e.startHour + f)/ 24);
let da=((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($29=$f((($22=(6 / 24),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($23=((Math.floor((($22*24)/ 12))*12)+ 6),$24=((($22 - Math.floor($22))<0.5)?(-M.longer):M.longer),$25=((($22*24)- $23)-(true?0:$24)),$26=Math.abs($25),$27=(((($22 - Math.floor($22))<0.5)===($25<0))?M.quickNight:M.quick),$28=(true?M.Clock($26,$27):M.Sky($26,$27)),((($23 +(true?$24:0))+(($25<0)?(-$28):$28))/ 24)):$22))*24)),_8z($f($29 - $f($f(Math.floor($f($29 / 24)))*24)),0,24)):6)/ 24);
let db=((((Math.ceil((((((cb / e.DaySeconds)+ cZ)+ bJ)- da)-(cX / 24)))+ da)- cZ)- bJ)*e.DaySeconds);
let dc=($30=$i(Math.ceil((((bV - db)-(cX*bn))/ e.DaySeconds))),((0>$30)?0:$30));
let bH=$i($f($fog(a,b,c,d,0n,15)*$f(dc)));
let dd=db;
{let x=0;
for(;(x<dc);(x=(x + 1|0))){(db=(dd +($rem(((bH - x|0)+ dc|0),dc)*e.DaySeconds)));
let de=$f((-1)+ $f(0.699999988079071*$fog(a,b,c,d,$dl($round(db)),14)));
let bK=(db +((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?cT(de):de)*bn));
{let ce=0;
for(;(ce<=4);(ce=(ce + 1|0))){for(let aB of [1,(-1)]){{let F=(bK +($f($f(Math.imul(aB,ce))*30)*0.5));
if((((((ce>0)||(aB>0))&&(F>=(db +(cX*bn))))&&(F<=(db +(cY*bn))))&&bT(F))){return cR(F,1);
}}
}
}}
}
}
let bG=(cb +($fog(a,b,c,d,0n,12)*(bV - cb)));
let aP=($i(Math.ceil(((bV - cb)/ 30)))+ 1|0);
{let ce=0;
for(;(ce<=aP);(ce=(ce + 1|0))){if(bT((bG + $f($f(ce)*30)))){return cR((bG + $f($f(ce)*30)),0);
}if(((ce>0)&&bT((bG - $f($f(ce)*30))))){return cR((bG - $f($f(ce)*30)),0);
}}
}
return bY;
}
}
function _3a(a,b,c,d,A,w,e,f){let $1;{let df=$f(w.x / 500);
let dg=$f(w.y / 500);
let g=$dl(Math.floor(df));
let h=$dl(Math.floor(dg));
let dh=$f(df - $lf(g));
let di=$f(dg - $lf(h));
let bv=_3e(a,b,c,d,A,g,h,e,f);
let bw=_3e(a,b,c,d,A,$l(g + 1n),h,e,f);
let bc=_3e(a,b,c,d,A,g,$l(h + 1n),e,f);
let x=_3e(a,b,c,d,A,$l(g + 1n),$l(h + 1n),e,f);
return($1=$f(bv + $f($f(bw - bv)*_90(dh))),$f($1 + $f($f($f(bc + $f($f(x - bc)*_90(dh)))- $1)*_90(di))));
}
}
function _3b(a,w,bk,e,f){let $1,$2,$3,$4,$5,$6,$7,$8;{let k,i;let P=(_cv??(_cv=new _1p()));
let j=($3=_3k(a,w,(bk*e.weatherPace),e,P,($1={v:null}),($2={v:null}),f),(k=$1.v),(i=$2.v),$3);
(k=($4=_43(w,P,3),((k>$4)?k:$4)));
return $f($f($f(1 -($5=i.magnitude,$6=_90($f($f($5 - 7)/ $f(10 - 7))),$f($f($6*$6)*$f(3 - $f(2*$6)))))*$f(1 -($7=_90($f($f(k - 0.10000000149011612)/ $f(0.30000001192092896 - 0.10000000149011612))),$f($f($7*$7)*$f(3 - $f(2*$7))))))*$f(1 -($8=_90($f($f(j - 0.20000000298023224)/ $f(0.4000000059604645 - 0.20000000298023224))),$f($f($8*$8)*$f(3 - $f(2*$8))))));
}
}
function _3c(l,ci){{let ch=ci.value();
if(((_cz=(_cz + 1|0))>8192)){_cy.clear();
(_cz=0);
}
_cy.set(l,ch);
_d7.delete(l);
return ch;
}
}
function _3d(a,w,N,e,f){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29;{let bY=new _6();
if(((Number.isNaN(N)||(e.get_Item(_co)<=0))||(e.weatherPace<=0))){return bY;
}_3i(a,w,N,e,0,f);
(w=_bz(w));
let bk=_6n(N,e);
let bZ=_3f(e);
let bN=_3q(e);
let cl=$f(bN*0.8660253882408142);
let cC=$f(0.6000000238418579*bN);
let cO=$f(e.get_Item(_cs)*60);
let cm=$f(w.y / cl);
let cn=$dl($round(cm));
let co=$dl($round($f($f(w.x / bN)- $f(cm*0.5))));
let dj=$f($f(($1=e.get_Item(_cp),$2=e.get_Item(_cq),(($1>$2)?$1:$2))*60)*3);
let dk=(_cu??(_cu=$made(36,()=>new _7())));
let dl=0;
{let o=0;
for(;(o<9);(o=(o + 1|0))){let c=$l($l(cn - 1n)+ BigInt((o / 3|0)));
let b=_35($l($l(co - 1n)+ BigInt((o % 3|0))),c,bN);
let m=_3r(a,$l($l(co - 1n)+ BigInt((o % 3|0))),c,bN);
if((_9o(m,w).sqrMagnitude>$f($f(cC + 6000)*$f(cC + 6000)))){continue;
}let ca=(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3);
let cr=$dl(Math.floor(((bk / bZ)- ca)));
{let d=$l(cr - 2n);
for(;(d<=$l(cr + 1n));(d=$l(d + 1n))){let A=_3g(a,b,c,d,_3r(a,b,c,bN),e,f);
if(Number.isNaN(A.start)){continue;
}let br=$f((bk - A.start));
if(((br<$f((-cO)- 60))||(br>$f(1067.5 + dj)))){continue;
}let cK=_9o(w,_9m(m,_9k(A.drift,br)));
let cF=_9o(w,_9m(m,_9k(A.drift,23.75)));
let dm=$f(cK.magnitude - cC);
let dn=(cF.magnitude<cC);
if(((dm>=1800)&&!dn)){continue;
}let do_=_3a(a,b,c,d,A,w,e,f);
if((do_<=0)){continue;
}let bw=($3=new _7(),($3.arrives=(A.start + _33(a,b,c,d,cF))),($3.inside=(dn&&(do_>=0.5))),($3.hides=$f(($4=$f(cC - 600),$5=cF.magnitude,$6=_90($f($f($5 - cC)/ $f($4 - cC))),$f($f($6*$6)*$f(3 - $f(2*$6))))*($7=_90($f($f(do_ - 0.20000000298023224)/ $f(0.800000011920929 - 0.20000000298023224))),$f($f($7*$7)*$f(3 - $f(2*$7)))))),$3);
if((dm<1800)){let dp=$f(br - _33(a,b,c,d,cK));
let dq=$f(1 -($8=A.lasts,$9=_90($f($f(dp - $8)/ $f($f(A.lasts + 60)- $8))),$f($f($9*$9)*$f(3 - $f(2*$9)))));
(bw.a.fog=$f($f($f(do_*($10=_90($f($f(dm - 0)/ $f((-300)- 0))),$f($f($10*$10)*$f(3 - $f(2*$10)))))*($11=_90($f($f(dp - 0)/ $f(20 - 0))),$f($f($11*$11)*$f(3 - $f(2*$11)))))*dq));
(bw.a.haze=$f($f($f(do_*($12=_90($f($f(dm - 1200)/ $f(600 - 1200))),$f($f($12*$12)*$f(3 - $f(2*$12)))))*($13=$f($f((-2)*cO)/ 3),$14=_90($f($f(dp - $13)/ $f(0 - $13))),$f($f($14*$14)*$f(3 - $f(2*$14)))))*dq));
(bw.a.ease=$f($f($f(do_*($15=_90($f($f(dm - 1800)/ $f(1200 - 1800))),$f($f($15*$15)*$f(3 - $f(2*$15)))))*($16=(-cO),$17=_90($f($f(dp - $16)/ $f($f((-cO)+ 60)- $16))),$f($f($17*$17)*$f(3 - $f(2*$17)))))*$f(1 -($18=A.lasts,$19=_90($f($f(dp - $18)/ $f($f(A.lasts + 60)- $18))),$f($f($19*$19)*$f(3 - $f(2*$19)))))));
(bw.a.why=A.why);
(bw.a.deep=_37(m));
}
$put(dk,($20=dl,(dl=($20 + 1|0)),$20),bw.$copy());
}
}
}
}
let ch=bY.$copy();
{let o=0;
for(;(o<dl);(o=(o + 1|0))){let dr=false;
let ds=0;
{let n=0;
for(;(n<dl);(n=(n + 1|0))){if((n===o)){continue;
}(dr=!!(dr|(($at(dk,n).inside&&(($at(dk,n).arrives<$at(dk,o).arrives)||(($at(dk,n).arrives===$at(dk,o).arrives)&&(n<o))))&&(($at(dk,o).arrives - $at(dk,n).arrives)<900))));
let ac=$f(($at(dk,o).arrives - $at(dk,n).arrives));
if(((ac>0)&&(ac<900))){(ds=($23=$f($f($at(dk,n).hides*($21=_90($f($f(ac - 0)/ $f(30 - 0))),$f($f($21*$21)*$f(3 - $f(2*$21)))))*($22=_90($f($f(ac - 900)/ $f(870 - 900))),$f($f($22*$22)*$f(3 - $f(2*$22))))),((ds>$23)?ds:$23)));
}}
}
(ch.ease=($24=ch.ease,$25=$f($at(dk,o).a.ease*$f(1 - ds)),(($24>$25)?$24:$25)));
if(dr){continue;
}if(($at(dk,o).a.fog>ch.fog)){(ch.why=$at(dk,o).a.why);
(ch.deep=$at(dk,o).a.deep);
}
(ch.fog=($26=ch.fog,$27=$at(dk,o).a.fog,(($26>$27)?$26:$27)));
(ch.haze=($28=ch.haze,$29=$at(dk,o).a.haze,(($28>$29)?$28:$29)));
}
}
return ch;
}
}
function _3e(a,b,c,d,A,g,h,e,f){let $1,$2;{let ch;let l=new _9().$new(a,b,c,d,g,h,e,f);
if(($2=_cw.read(l,($1={v:null}),0),(ch=$1.v),$2)){return ch;
}if(((_cx=(_cx + 1|0))>65536)){_cw.clear();
(_cx=0);
}
let F=new _1h().$new($f($lf(g)*500),$f($lf(h)*500));
(ch=1);
{let o=0;
for(;(($f(o)<=4)&&(ch>0));(o=(o + 1|0))){if((_3b(a,F,(A.start + $f($f($f(o)*$f(47.5 + A.lasts))/ 4)),e,f)<0.5)){(ch=0);
}}}
_cw.set(l,ch);
return ch;
}
}
function _3f(e){{return(e.get_Item(_co)*e.DaySeconds);
}
}
function _3g(a,b,c,d,m,e,f){let $1,$2;{let ch;let l=new _a().$new(a,b,c,d,e,f);
if(($2=_cy.read(l,($1={v:null}),new _b()),(ch=$1.v),$2)){return ch;
}(_d4=(_d4 + 1|0));
{return _3c(l,_3j(a,l,b,c,d,m,e,f));
}}
}
function _3h(a,dt,e,f){{(_d4=(_d4 + dt.length|0));
let ci=dt.map((v)=>((aK)=>{{return _3j(a,aK.key,aK.i,aK.j,aK.g,aK.site,e,f);
}
})(v));
{$turns(0,ci.length,((o)=>{{_3c($at(dt,o).key,$at(ci,o));
return;
}
}));
}}
}
function _3i(a,w,N,e,du,f){{if(((Number.isNaN(N)||(e.get_Item(_co)<=0))||(e.weatherPace<=0))){return;
}let dt=_3p(a,w,N,e,du,f);
$removeAll(dt,((aK)=>{{return _cy.has(aK.key);
}
}));
if((dt.length>=2)){_3h(a,dt,e,f);
}}
}
function _3j(a,l,b,c,d,m,e,f){{return $getOrAdd(_d7,l,((ck)=>{{return $lazy((()=>{{return _39(a,b,c,d,m,e,f);
}
}));
}
}));
}
}
function _3k(a,w,N,e,P,k,i,f){e=$copy(e);let $1,$2;{e.set_Item(_e0,0);
_as(a,N,_5i(e.$copy()),w,P,1000,f);
(P.weatherTime=NaN);
(i.v=_b2(a,w,P));
let dv=_9k(_ay(a),8);
let ct=_ae(a,w,new _1h().$new($f((dv.x*N)),$f((dv.y*N))),P);
(k.v=ct.storm);
return($1=$f(_90($f($f(ct.storm - 0.3499999940395355)*2.5))*$f(0.5 + $f($f(1 - 0.5)*_90(ct.size)))),$2=ct.rainSheet,(($1>$2)?$1:$2));
}
}
function _3l(a,m,d,e){{return(((d&1n)!==0n)&&(_bt(m,_eu)<$f($f(e.get_Item(_ej)+ $f(0.5*e.get_Item(_ek)))*1000)));
}
}
function _3m(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _3n(cV,bk,a,m,e,P,f){let $1,$2,$3,$4,$5;{let bl,k,i;if(($2=_d5.read([cV,bk],($1={v:null}),new _c()),(bl=$1.v),$2)){return bl;
}let j=($5=_3k(a,m,(bk*e.weatherPace),e,P,($3={v:null}),($4={v:null}),f),(k=$3.v),(i=$4.v),$5);
let cW=new _c().$new(i,j,k);
if(((_d6=(_d6 + 1|0))>262144)){_d5.clear();
(_d6=0);
}
_d5.set([cV,bk],cW);
return cW;
}
}
function _3o(bv,e){let $1,$2,$3,$4;{let dw=_8z($f(e.get_Item(_cr)/($1=bv.deep,(($1>1)?$1:1))),1,30000);
let o=$f(Math.log($f(30000 / dw)));
let aF=($2=bv.fog,$3=$f($f(bv.haze*$f(Math.log(10)))/ o),(($2>$3)?$2:$3));
return $f(30000*($4=$f((-o)*_90(aF)),$f(Math.exp($4))));
}
}
function _3p(a,w,N,e,du,f){{let dx=[];
(w=_bz(w));
let bk=_6n(N,e);
let bZ=_3f(e);
let bN=_3q(e);
let cl=$f(bN*0.8660253882408142);
let cC=$f(0.6000000238418579*bN);
let cm=$f(w.y / cl);
let cn=$dl($round(cm));
let co=$dl($round($f($f(w.x / bN)- $f(cm*0.5))));
{let o=0;
for(;(o<9);(o=(o + 1|0))){let c=$l($l(cn - 1n)+ BigInt((o / 3|0)));
let b=_35($l($l(co - 1n)+ BigInt((o % 3|0))),c,bN);
let m=_3r(a,$l($l(co - 1n)+ BigInt((o % 3|0))),c,bN);
if((_9o(m,w).sqrMagnitude>$f($f($f(cC + du)+ 6000)*$f($f(cC + du)+ 6000)))){continue;
}let ca=(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3);
let cr=$dl(Math.floor(((bk / bZ)- ca)));
{let d=$l(cr - 2n);
for(;(d<=$l(cr + 1n));(d=$l(d + 1n))){dx.push(new _d().$new(new _a().$new(a,b,c,d,e,f),b,c,d,_3r(a,b,c,bN)));
}}
}
}
return dx;
}
}
function _3q(e){let $1,$2,$3;{return($2=$f(($1=e.get_Item(_ct),(($1>0.5)?$1:0.5))*1000),$f(240000 / $f(($3=$i($round($f(240000 / $2))),((1>$3)?1:$3)))));
}
}
function _3r(a,b,c,bN){{let bc=_35(b,c,bN);
return new _1h().$new($f($f(((Number(b)+(Number(c)*0.5))*bN))+ $f($f($f($fog(a,bc,c,0n,0n,1)- 0.5)*0.30000001192092896)*bN)),$f($f(($f($lf(c)*bN)*0.8660254))+ $f($f($f($fog(a,bc,c,0n,0n,2)- 0.5)*0.30000001192092896)*bN)));
}
}
function _3s(aU,dy){let $1,$2,$3,$4,$5,$6;{let T=$f(($1=_90($f($f(aU - 0.05000000074505806)/ $f(0.15000000596046448 - 0.05000000074505806))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(dy - 0)/ $f(1.600000023841858 - 0))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
return($3=new _f(),($3.up=$f($f(T*0.5)*$f(($4=_90($f($f(dy - 8.199999809265137)/ $f($f(8.199999809265137 - 0.699999988079071)- 8.199999809265137))),$f($f($4*$4)*$f(3 - $f(2*$4))))+($5=_90($f($f(dy - 6.900000095367432)/ $f($f(6.900000095367432 - 0.699999988079071)- 6.900000095367432))),$f($f($5*$5)*$f(3 - $f(2*$5))))))),($3.back=$f(T*($6=_90($f($f(dy - 6)/ $f($f(6 - 0.699999988079071)- 6))),$f($f($6*$6)*$f(3 - $f(2*$6)))))),$3);
}
}
function _3t(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _3u(dy){let $1,$2;{return $f(($1=_90($f($f(dy - 2.5)/ $f(0.800000011920929 - 2.5))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(dy -(-2))/ $f((-0.30000001192092896)-(-2)))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
}
}
function _3v(dz,dy){let $1;{return($1=_90($f($f(dy - dz)/ $f($f(dz - 0.699999988079071)- dz))),$f($f($1*$1)*$f(3 - $f(2*$1))));
}
}
function _3w(aY,dA,dB,dC,dD,dE){let $1,$2;{if(((dB.up<=0)||(dC<=0))){return aY;
}let dF=_9o(aY,dA).magnitude;
let dG=aY.magnitude;
let dH=_b0(dF);
let au=$f(2.9000000953674316 + $f($f(3.299999952316284 - 2.9000000953674316)*_90(((0.699999988079071 !==1)?_90($f($f(dD - 0.699999988079071)/ $f(1 - 0.699999988079071))):0))));
let cD=($1=$f(dH + $f(dC*dB.up)),$2=((dH>au)?dH:au),(($1<$2)?$1:$2));
let dI=$f($f($f(dF + _5k(_dz,cD))- _5k(_dz,dH))- dG);
if((dI>0)){let dJ=((dG>=1)?aY:_9m(aY,_9k(dE,$f(1 - dG))));
(aY=_9m(aY,_9k(((dJ.sqrMagnitude>9.99999993922529E-09)?dJ.normalized:dE),dI)));
}
let dK=$f($f(dB.back*55)*0.01745329238474369);
return((dK>0)?new _1h().$new($f($f(aY.x*$f(Math.cos(dK)))- $f(aY.y*$f(Math.sin(dK)))),$f($f(aY.x*$f(Math.sin(dK)))+ $f(aY.y*$f(Math.cos(dK))))):aY);
}
}
function _3x(dL,dM,dN){let $1,$2,$3;{return $f($f($f(dL*($1=_90($f($f(dM -(-10))/ $f(0 -(-10)))),$f($f($1*$1)*$f(3 - $f(2*$1)))))*($2=_90($f($f(dM - 85)/ $f(65 - 85))),$f($f($2*$2)*$f(3 - $f(2*$2)))))*($3=_90($f($f(dN - 0.5)/ $f((-0.5)- 0.5))),$f($f($3*$3)*$f(3 - $f(2*$3)))));
}
}
function _3y(dL,dM,dN){let $1,$2,$3,$4,$5;{return($5=_90($f($f($f($f($f($f(dL*($1=_90($f($f(dM -(-10))/ $f(0 -(-10)))),$f($f($1*$1)*$f(3 - $f(2*$1)))))*($2=_90($f($f(dM - 85)/ $f(65 - 85))),$f($f($2*$2)*$f(3 - $f(2*$2)))))*($3=_90($f($f(dN - 0.5)/ $f((-0.5)- 0.5))),$f($f($3*$3)*$f(3 - $f(2*$3)))))*($4=_90($f($f(dN -(-36))/ $f((-30)-(-36)))),$f($f($4*$4)*$f(3 - $f(2*$4)))))- 0.20000000298023224)/ $f(0.550000011920929 - 0.20000000298023224))),$f($f($5*$5)*$f(3 - $f(2*$5))));
}
}
function _3z(dO,dy){let $1;{return $f($f(0.30000001192092896*dO)*((dy>=0)?_90($f(1 - $f(dy / 30))):($1=_90($f($f(dy -(-3))/ $f(0 -(-3)))),$f($f($1*$1)*$f(3 - $f(2*$1))))));
}
}
function _40(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _41(dL,dO,dP,dQ,dR,dM,dN,dS){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let dF=$f($f(dO*($1=_90($f($f(dR - 9)/ $f(6 - 9))),$f($f($1*$1)*$f(3 - $f(2*$1)))))*($2=_90($f($f(dR -(-3))/ $f((-0.5)-(-3)))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
let dT=$f($f($f($f(dL*($3=_90($f($f(dS - 80)/ $f(60 - 80))),$f($f($3*$3)*$f(3 - $f(2*$3)))))*($4=_90($f($f(dR - 0.5)/ $f((-0.5)- 0.5))),$f($f($4*$4)*$f(3 - $f(2*$4)))))*($5=_90($f($f(dN -(-0.5))/ $f(0.5 -(-0.5)))),$f($f($5*$5)*$f(3 - $f(2*$5)))))*($6=_90($f($f(dQ -(-5))/ $f(5 -(-5)))),$f($f($6*$6)*$f(3 - $f(2*$6)))));
let dU=$f(($8=$f(dP*($7=_90($f($f(dN - 6)/ $f(3 - 6))),$f($f($7*$7)*$f(3 - $f(2*$7))))),$12=$f($f($f(dL*($9=_90($f($f(dM -(-10))/ $f(0 -(-10)))),$f($f($9*$9)*$f(3 - $f(2*$9)))))*($10=_90($f($f(dM - 85)/ $f(65 - 85))),$f($f($10*$10)*$f(3 - $f(2*$10)))))*($11=_90($f($f(dN - 0.5)/ $f((-0.5)- 0.5))),$f($f($11*$11)*$f(3 - $f(2*$11))))),(($8>$12)?$8:$12))*($13=_90($f($f(dN -(-36))/ $f((-30)-(-36)))),$f($f($13*$13)*$f(3 - $f(2*$13)))));
return($15=_90($f($f(($14=((dF>dT)?dF:dT),(($14>dU)?$14:dU))- 0.20000000298023224)/ $f(0.550000011920929 - 0.20000000298023224))),$f($f($15*$15)*$f(3 - $f(2*$15))));
}
}
function _42(w,P,ct){let $1,$2,$3,$4;{let dV=0;
let cv=0;
let dJ=_9s();
{let b=0;
for(;(b<P.blowCount);(b=(b + 1|0))){let dW;let bw=$at(P.blows,b);
let cC=$f(bw.radius + bw.lead);
if((_9o(w,bw.at.$copy()).sqrMagnitude>=$f(cC*cC))){continue;
}let aF=($3=_47(bw,w,($1={v:null}),($2={v:null})),(dW=$1.v),$3);
if((aF<=0)){continue;
}(ct.blow=($4=ct.blow,(($4>aF)?$4:aF)));
(dV=$f(dV + aF));
(cv=$f(cv + $f(aF*bw.size)));
(dJ=_9m(dJ,_9k(dW,aF)));
}
}
if((dV<=0)){return;
}(ct.blowSize=$f(cv / dV));
(ct.blowToward=((dJ.sqrMagnitude>9.99999993922529E-09)?dJ.normalized:_9s()));
}
}
function _43(w,P,dX){let $1,$2,$3;{let au=0;
{let b=0;
for(;(b<P.blowCount);(b=(b + 1|0))){if((_b6(_f1,$at(P.blows,b).size)>=dX)){(au=($3=_47($at(P.blows,b),w,($1={v:null}),($2={v:null})),((au>$3)?au:$3)));
}}}
return au;
}
}
function _44(aq,F,dY,bo,dZ,ea){let $1,$2,$3,$4;{let cO=aq.pace.get_Item(_d9);
if((((cO<=0)||(dZ<=0))||(ea<=0))){return;
}if(((aq.blows==null)||(aq.blowCount===aq.blows.length))){(aq.blows=$sized(aq.blows,($1=Math.imul(2,aq.blowCount),((32>$1)?32:$1)),()=>new _g(),true));
}let eb=dY.magnitude;
$at(aq.blows,($4=aq.blowCount,(aq.blowCount=($4 + 1|0)),$4)).$set(($2=new _g(),($2.at=F),($2.way=((eb>1)?_9p(dY,eb):_9s())),($2.moves=($3=_90($f($f(eb - 0)/ $f(1500 - 0))),$f($f($3*$3)*$f(3 - $f(2*$3))))),($2.radius=$f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo))))),($2.lead=cO),($2.size=bo),($2.gale=dZ),($2.ran=ea),$2));
}
}
function _45(bo,cO,ec){{return $f($f($f(0.6000000238418579*ec)+ $f(cO /((bo<0.3333333432674408)?6:((bo<0.75)?5:4))))+ 60);
}
}
function _46(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _47(bw,aG,dW,ed){let $1,$2,$3,$4,$5,$6,$7;{let R=_9o(aG,bw.at.$copy());
let x=R.magnitude;
let ee=((x>1)?_9p(R,x):bw.way.$copy());
let ef=$f(bw.radius + $f(bw.lead*($3=($1=_9i(ee,bw.way.$copy()),$2=_90($f($f($1 -(-0.20000000298023224))/ $f(0.5 -(-0.20000000298023224)))),$f($f($2*$2)*$f(3 - $f(2*$2)))),$4=bw.moves,$f(1 + $f($f($3 - 1)*_90($4))))));
(ed.v=$f(ef - x));
(dW.v=_9m(_9k(ee,($5=_90($f($f(x - 0)/ $f($f(0.5*bw.radius)- 0))),$f($f($5*$5)*$f(3 - $f(2*$5))))),_9k(bw.way.$copy(),$f(0.6000000238418579*bw.moves))));
if((ed.v<=0)){return 0;
}return $f($f(($6=_90($f($f(ed.v - 0)/ $f(100 - 0))),$f($f($6*$6)*$f(3 - $f(2*$6))))*($7=_90($f($f($f(bw.ran - $f($f(60*x)/ ef))- 0)/ $f(26 - 0))),$f($f($7*$7)*$f(3 - $f(2*$7)))))*bw.gale);
}
}
function _48(aY,eg){let $1;{if(((eg.blow<=0)||(eg.blowToward.sqrMagnitude<0.5))){return aY;
}let dG=aY.magnitude;
let dJ=_9m(_9k(((dG>9.999999747378752E-05)?_9p(aY,dG):_9s()),$f(1 - eg.blow)),_9k(eg.blowToward,eg.blow));
return((dJ.sqrMagnitude>9.99999993922529E-09)?_9k(dJ.normalized,($1=eg.blow,((dG>$1)?dG:$1))):aY);
}
}
function _49(){{return _4d();
}
}
function _4a(A){{(_da=(A??$throw("ArgumentNullException")));
}
}
function _4b(eh){{return _4d().Home(eh);
}
}
function _4c(eh,w,ei,aq){{_4d().NearInWorld(eh,w,ei,aq);
}
}
function _4d(){{return(_da??$throw("InvalidOperationException"));
}
}
function _4e(a,w,bn,aG,ej){let $1,$2,$3,$4,$5;{let ek=($1=new _k(),($1.fromShore=3.4028234663852886E+38),$1);
let bj=_4h(w,ej);
let el=$f($f(_4r(aG.get_Item(_db))*_4o(bn,aG))*bj);
let em=$f($f(_4r(aG.get_Item(_dc))*_4j(bn,aG))*bj);
(ek.sea=$f(_4o(bn,aG)*((bj<1)?bj:1)));
(ek.land=$f(_4j(bn,aG)*((bj<1)?bj:1)));
if((((el<=0)&&(em<=0))||(aG.get_Item(_dd)<=0))){return ek;
}(_dk??(_dk=[]));
_4c(a,w,$f(aG.get_Item(_dd)*1000),_dk);
let bi=3.4028234663852886E+38;
for(let A of _dk){{if((_4p(_49().KindOf(A))>0)){(bi=($2=_4g(A,w),((bi<$2)?bi:$2)));
}}}
let en=_9s();
let eo=0;
let dV=0;
for(let A of _dk){{let aF=_4p(_49().KindOf(A));
if((aF<=0)){continue;
}let x=_4g(A,w);
let aK=$f(Math.exp($f((-$f(x - bi))/ 250)));
let cC=$f(aF*_4m(x,aG));
let dJ=_4l(A,w);
let ep=($3=$f(0.5*_4q(A)),$4=_4k(A,w).magnitude,$5=_90($f($f($4 - 0)/ $f($3 - 0))),$f($f($5*$5)*$f(3 - $f(2*$5))));
(en=_9m(en,_9l($f($f($f(aK*cC)*ep)*$f(em - el)),dJ)));
(dV=$f(dV + $f(aK*cC)));
(eo=$f(eo + aK));
if((x<ek.fromShore)){(ek.fromShore=x);
(ek.island=A);
}
}
}
if((eo<=0)){return ek;
}(ek.breeze=en);
(ek.share=((dV<1)?dV:1));
return ek;
}
}
function _4f(N,k,ek,eq){let $1,$2,$3,$4,$5;{let o=$f($f(($1=_b0(N.magnitude),$f(1 -($2=_90($f($f($1 - 2)/ $f(4 - 2))),$f($f($2*$2)*$f(3 - $f(2*$2))))))*$f(1 -($3=_90($f($f(k - 0.10000000149011612)/ $f(0.5 - 0.10000000149011612))),$f($f($3*$3)*$f(3 - $f(2*$3))))))*$f(1 - eq));
if(((o<=0)||(ek.share<=0))){return N;
}let er=($4=ek.sea,$5=ek.land,(($4>$5)?$4:$5));
return _9m(_9k(N,$f(1 - $f($f($f(0.5*ek.share)*er)*o))),_9k(ek.breeze,o));
}
}
function _4g(A,w){{return $f(_4k(A,w).magnitude - _4q(A));
}
}
function _4h(w,ej){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21;{let es=($1=w.y,$2=$f($f(56100 - $1)/ 1000),$3=$f(0.5*$f(_9y(_ex,$2)- _9y(_ey,$2))),$6=$f($f(Math.sin($f($f(90 - Math.abs($f(($4=$f($f(56100 - $1)/ 1000),(($4<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($4 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($4 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))/ $f(Math.sin($f($f(90 - Math.abs($f(($5=$f($f(56100 - $1)/ 1000),(($5<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($5 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($5 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))),$f($f($f($3*$6)*$f(1 - $f(0.5*_90(0))))*((1===1)?2:((1===2)?2.200000047683716:1))));
let et=$f(_8z($f(es /($7=_eu.y,$8=$f($f(56100 - $7)/ 1000),$9=$f(0.5*$f(_9y(_ex,$8)- _9y(_ey,$8))),$12=$f($f(Math.sin($f($f(90 - Math.abs($f(($10=$f($f(56100 - $7)/ 1000),(($10<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($10 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($10 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))/ $f(Math.sin($f($f(90 - Math.abs($f(($11=$f($f(56100 - $7)/ 1000),(($11<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($11 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($11 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))),$f($f($f($9*$12)*$f(1 - $f(0.5*_90(0))))*((1===1)?2:((1===2)?2.200000047683716:1))))),0,1.5)*($14=_90($f($f(($13=$f($f(56100 - w.y)/ 1000),$f(0.5*$f(_9y(_ex,$13)+ _9y(_ey,$13))))- 5)/ $f(15 - 5))),$f($f($14*$14)*$f(3 - $f(2*$14)))));
let eu=((es>0)?$f(($15=w.y,$16=$f($f(56100 - $15)/ 1000),$17=$f(0.5*$f(_9y(_ex,$16)- _9y(_ey,$16))),$20=$f($f(Math.sin($f($f(90 - Math.abs($f(($18=$f($f(56100 - $15)/ 1000),(($18<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($18 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($18 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))/ $f(Math.sin($f($f(90 - Math.abs($f(($19=$f($f(56100 - $15)/ 1000),(($19<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($19 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($19 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369)))),$f($f($f($17*$20)*$f(1 - $f(0.5*_90(ej))))*((1===1)?2:((1===2)?2.200000047683716:1))))/ es):1);
return $f(1 + $f($f($f(et*eu)- 1)*_90(($21=_90($f($f(Math.abs($f(w.y - _eu.y))- 6000)/ $f(12000 - 6000))),$f($f($21*$21)*$f(3 - $f(2*$21)))))));
}
}
function _4i(bn,an,au,cD){let $1,$2,$3,$4,$5;{let ev=($1=$f(cD - an),_8z($f($1 - $f($f(Math.floor($f($1 / 24)))*24)),0,24));
let v=($2=$f(au - an),_8z($f($2 - $f($f(Math.floor($f($2 / 24)))*24)),0,24));
let g=($3=$f(bn - an),_8z($f($3 - $f($f(Math.floor($f($3 / 24)))*24)),0,24));
if(((ev<=0)||(g>=ev))){return 0;
}(v=_8z(v,0.009999999776482582,$f(ev - 0.009999999776482582)));
let P=((g<v)?($4=_90($f($f(g - 0)/ $f(v - 0))),$f($f($4*$4)*$f(3 - $f(2*$4)))):($5=_90($f($f(g - ev)/ $f(v - ev))),$f($f($5*$5)*$f(3 - $f(2*$5)))));
return $f(Math.sqrt($f(Math.sqrt(P))));
}
}
function _4j(bn,aG){{return _4i(bn,aG.get_Item(_dh),aG.get_Item(_di),aG.get_Item(_dj));
}
}
function _4k(A,w){{return A.Extent.Local(w);
}
}
function _4l(A,w){{let dm=A.Extent;
let x=_9o(w,dm.centre);
if((x.sqrMagnitude<9.999999974752427E-07)){return _9s();
}if((dm.stretch===1)){return x.normalized;
}let cH=new _1h().$new($f(Math.cos(dm.turn)),$f(Math.sin(dm.turn)));
let ew=new _1h().$new((-cH.y),cH.x);
let ex=_9m(_9l($f(_9i(x,cH)/ $f(dm.stretch*dm.stretch)),cH),_9l(_9i(x,ew),ew));
return ex.normalized;
}
}
function _4m(ey,aG){let $1,$2,$3,$4;{return((aG.get_Item(_dd)<=0)?0:$f(1 -($1=$f($f(0.25*aG.get_Item(_dd))*1000),$2=$f(aG.get_Item(_dd)*1000),$3=((ey>0)?ey:0),$4=_90($f($f($3 - $1)/ $f($2 - $1))),$f($f($4*$4)*$f(3 - $f(2*$4))))));
}
}
function _4n(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _4o(bn,aG){{return _4i(bn,aG.get_Item(_de),aG.get_Item(_df),aG.get_Item(_dg));
}
}
function _4p(bb){let $1;{return($1=bb,$1===0?1:$1===1?0.5:$1===2?0.5:true?0:$throw('SwitchExpressionException'));
}
}
function _4q(A){let $1;{return($1=A.Extent,(($1.radius>0)?$1.radius:$1.reefAt));
}
}
function _4r(dH){let $1,$2,$3;{let F=_dz;
if((dH<=0)){return 0;
}let b=($1=$i(dH),$2=(F.length - 2|0),(($1<$2)?$1:$2));
let du=$f(dH - $f(b));
return((b===0)?$f($at(F,1)*du):($3=$at(F,b),$f($3 + $f($f($at(F,(b + 1|0))- $3)*_90(du)))));
}
}
function _4s(k){let $1;{return $f(1 -($1=_90($f($f(k - 0.10000000149011612)/ $f(0.5 - 0.10000000149011612))),$f($f($1*$1)*$f(3 - $f(2*$1)))));
}
}
function _4t(ez){let $1;{return $f(1 -($1=_90($f($f(ez - 2)/ $f(4 - 2))),$f($f($1*$1)*$f(3 - $f(2*$1)))));
}
}
function _4u(C,D,E){{return new _l().$new_Boolean_Vector2_Vector2(E,C,D);
}
}
function _4v(){let $1;{let aG=($1=new _o(),($1.dayMinutes=20),($1.startHour=7),($1.weatherPace=1),($1.weatherStart=0),$1);
for(let P of _bh()){{aG.set_Item(P,P.byDefault);
}}
return aG;
}
}
function _4w(w,eA,ct,cu,cv){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31;{let ek=_51(w,eA);
let R=_9o(w,eA.disc.at);
let av=_9i(R,eA.way);
let q=$f(1660 + $f($f(5700 - 1660)*_90($f(1*1))));
let aU=($1=(-q),$2=_90($f($f(av - $1)/ $f(q - $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
let eB=_9m(eA.disc.at,_9k(R,$f(q / $f(10*($5=$f(($3=eA.shape,$f($f($f($f($3.rise + $3.height)+ $3.eye)+ $3.second)+ $3.tail))-($4=eA.shape,$f($f($4.rise + $4.height)+ $f($4.eye*0.5)))),$f($5 + $f($f(($6=eA.shape,$f($f($6.rise + $6.height)+ $f($6.eye*0.5)))- $5)*_90(aU))))))));
let eC=new _1n();
let cd=eA.disc.$copy();
(cd.storm=0);
let bY=0;
let eD=0;
let eE=$f(1 - ek.open);
_7q(eB,eA.disc,eC);
_6g(eB,cd,eC,{get v(){return bY;},set v($q){(bY=$q);}},{get v(){return eD;},set v($q){(eD=$q);}});
let k=_5f(ek);
let eF=($7=$f(ek.rain*0.8500000238418579),((k>$7)?k:$7));
(ct.humidity=$f(ct.humidity*$f(1 - $f(ek.open*eA.disc.storm))));
(ct.overcast=$f(ct.overcast*$f(1 - $f(ek.open*eA.disc.storm))));
(ct.tops=$f(ct.tops*$f(1 - $f(ek.open*eA.disc.storm))));
(ct.rainSheet=$f(ct.rainSheet*$f(1 - $f(ek.open*eA.disc.storm))));
(ct.storm=($8=ct.storm,(($8>k)?$8:k)));
(cu.v=$f(cu.v + k));
(cv.v=$f(cv.v + $f(k*_ba(_b0($f(ek.blow*_5k(_dz,_b6(_f1,1))))))));
(ct.cirrus=($9=ct.cirrus,$10=$f(eC.cirrus*eE),(($9>$10)?$9:$10)));
(ct.high=($11=ct.high,$12=$f(eC.high*eE),(($11>$12)?$11:$12)));
(ct.mid=($13=ct.mid,$14=$f(eC.mid*eE),(($13>$14)?$13:$14)));
(ct.tops=($15=ct.tops,$16=$f(eC.tops*eE),(($15>$16)?$15:$16)));
(ct.overcast=($17=ct.overcast,$20=($18=$f(k*0.699999988079071),$19=$f(ek.rain*0.8500000238418579),(($18>$19)?$18:$19)),(($17>$20)?$17:$20)));
(ct.humidity=($21=ct.humidity,$23=($22=$f(eC.humidity*eE),(($22>eF)?$22:eF)),(($21>$23)?$21:$23)));
(ct.rainSheet=($24=ct.rainSheet,$25=$f(ek.rain*0.8500000238418579),(($24>$25)?$24:$25)));
(ct.spreadDeck=($26=ct.spreadDeck,$27=$f(eC.spreadDeck*eE),(($26>$27)?$26:$27)));
(ct.spreadRain=($28=ct.spreadRain,$29=$f($f(eC.spreadRain*eE)*ek.rain),(($28>$29)?$28:$29)));
(ct.spreadAnvil=($30=ct.spreadAnvil,$31=$f(eC.spreadAnvil*eE),(($30>$31)?$30:$31)));
}
}
function _4x(a,N,e,cI){let $1,$2,$3,$4;{let eA=new _r();
if(!_4y(e)){return eA;
}let K=e.WorldAt(N);
let br=_5b(e,K);
let eG=_58(e);
if(((br<(-_5a(e)))||(br>$f($f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail)+ 150)))){return eA;
}(eA.on=true);
(eA.shape=eG);
(eA.since=br);
(eA.way=_5h(a));
let eH=_bv(_5g(a),cI);
let cG=$f($f($f(eG.rise + eG.height)+ $f(eG.eye*0.5))*10);
let eI=_59(1,e,K);
(eA.disc=($1=new _10(),($1.at=_9m(eH,_9k(eA.way.$copy(),$f($f(10*br)- cG)))),($1.from=_9o(eH,_9k(eA.way.$copy(),cG))),($1.to=_9m(eH,_9k(eA.way.$copy(),cG))),($1.size=1),($1.storm=$f(($2=_90($f($f(br -(-600))/ $f((-300)-(-600)))),$f($f($2*$2)*$f(3 - $f(2*$2))))*($3=$f($f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail)+ 150),$4=_90($f($f(br - $3)/ $f($f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail)- $3))),$f($f($4*$4)*$f(3 - $f(2*$4)))))),($1.cirrus=eI),($1.high=eI),($1.mid=_59(5,e,K)),($1.towers=_59(3,e,K)),$1));
return eA;
}
}
function _4y(e){{return(e.get_Item(_dn)>0);
}
}
function _4z(e){{return(_4y(e)?(e.get_Item(_dn)*e.DaySeconds):Infinity);
}
}
function _50(aY,w,eA){{if(!eA.on){return aY;
}let ek=_51(w,eA);
return _9j(aY,_9k(ek.way,$f(35*ek.blow)),ek.holds);
}
}
function _51(w,eA){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25;{const eJ=(dK,eK)=>{{return $f(dK + $f($f(eK - dK)*_90(aU)));
}
};
let ek=($1=new _p(),($1.part=0),($1.way=eA.way),$1);
if(!eA.on){return ek.$copy();
}let eG=eA.shape;
let R=_9o(w,eA.disc.at);
let av=_9i(R,eA.way);
let ew=_9i(R,new _1h().$new(eA.way.y,(-eA.way.x)));
let an=$f(R.magnitude / 10);
let eL=_8z($f(av /($2=$f($f(eG.eye*0.5)*10),((1>$2)?1:$2))),(-1),1);
let aU=$f(0.5 + $f(0.5*eL));
let bH=$f($f($f(eG.rise + eG.height)+ $f(eG.eye*0.5))- an);
let eM=$f($f($f(eG.rise + eG.height)+ $f(eG.eye*0.5))+ an);
(ek.since=((av>=0)?bH:eM));
(ek.part=($3=ek.since,(($3<0)?0:(($3<eG.rise)?1:(($3<$f(eG.rise + eG.height))?2:(($3<$f($f(eG.rise + eG.height)+ eG.eye))?3:(($3<$f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second))?4:(($3<$f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail))?5:6))))))));
(ek.way=_9m(_9k(eA.way,eL),_9k(new _1h().$new(eA.way.y,(-eA.way.x)),$f($f(Math.sqrt($f(1 - $f(eL*eL))))*((ew<0)?(-1):1)))));
(ek.blow=$f(eJ(eG.Blow(eM),eG.Blow(bH))*eA.disc.storm));
(ek.rain=$f(eJ(eG.Rain(eM),eG.Rain(bH))*eA.disc.storm));
(ek.open=eJ($f(($4=$f($f(eG.rise + eG.height)- 80),$6=_90($f($f(eM - $4)/($5=$f($f($f(eG.rise + eG.height)+ 30)- $4),(($5>0.0010000000474974513)?$5:0.0010000000474974513)))),$f($f($6*$6)*$f(3 - $f(2*$6))))*$f(1 -($7=$f($f($f(eG.rise + eG.height)+ eG.eye)- 30),$9=_90($f($f(eM - $7)/($8=$f($f($f($f(eG.rise + eG.height)+ eG.eye)+ 80)- $7),(($8>0.0010000000474974513)?$8:0.0010000000474974513)))),$f($f($9*$9)*$f(3 - $f(2*$9)))))),$f(($10=$f($f(eG.rise + eG.height)- 80),$12=_90($f($f(bH - $10)/($11=$f($f($f(eG.rise + eG.height)+ 30)- $10),(($11>0.0010000000474974513)?$11:0.0010000000474974513)))),$f($f($12*$12)*$f(3 - $f(2*$12))))*$f(1 -($13=$f($f($f(eG.rise + eG.height)+ eG.eye)- 30),$15=_90($f($f(bH - $13)/($14=$f($f($f($f(eG.rise + eG.height)+ eG.eye)+ 80)- $13),(($14>0.0010000000474974513)?$14:0.0010000000474974513)))),$f($f($15*$15)*$f(3 - $f(2*$15))))))));
(ek.roar=$f(eJ(eG.Roar(eM),eG.Roar(bH))*eA.disc.storm));
(ek.holds=$f(eJ($f(($17=_90($f($f(eM -(-25))/($16=$f(25 -(-25)),(($16>0.0010000000474974513)?$16:0.0010000000474974513)))),$f($f($17*$17)*$f(3 - $f(2*$17))))*$f(1 -($18=$f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ $f(eG.tail*0.5)),$20=_90($f($f(eM - $18)/($19=$f($f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail)- $18),(($19>0.0010000000474974513)?$19:0.0010000000474974513)))),$f($f($20*$20)*$f(3 - $f(2*$20)))))),$f(($22=_90($f($f(bH -(-25))/($21=$f(25 -(-25)),(($21>0.0010000000474974513)?$21:0.0010000000474974513)))),$f($f($22*$22)*$f(3 - $f(2*$22))))*$f(1 -($23=$f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ $f(eG.tail*0.5)),$25=_90($f($f(bH - $23)/($24=$f($f($f($f($f(eG.rise + eG.height)+ eG.eye)+ eG.second)+ eG.tail)- $23),(($24>0.0010000000474974513)?$24:0.0010000000474974513)))),$f($f($25*$25)*$f(3 - $f(2*$25)))))))*eA.disc.storm));
return ek.$copy();
}
}
function _52(w,eA){{return(eA.on?_51(w,eA).holds:0);
}
}
function _53(k,w,eA){let $1;{return(eA.on?($1=_52(w,eA),((k>$1)?k:$1)):k);
}
}
function _54(dB,eN){let $1;{return((dB===5)?($1=$f($at(_dm,dB)*eN),((740<$1)?740:$1)):$f($at(_dm,dB)*eN));
}
}
function _55(e){let $1;{return($1=_58(e),$f($f($f($f($1.rise + $1.height)+ $1.eye)+ $1.second)+ $1.tail));
}
}
function _56(e){{return(_4z(e)+ _5a(e));
}
}
function _57(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _58(e){let $1,$2,$3;{return($1=new _z(),($1.rise=$f(e.get_Item(_dp)*60)),($1.height=$f(e.get_Item(_dq)*60)),($1.eye=$f(e.get_Item(_dr)*60)),($1.second=$f(e.get_Item(_ds)*60)),($1.tail=$f(e.get_Item(_dt)*60)),($1.pushes=($2=e.get_Item(_du),$i($round($2)))),($1.pushesAfter=($3=e.get_Item(_dv),$i($round($3)))),($1.wall=e.get_Item(_dw)),($1.lull=e.get_Item(_dx)),$1);
}
}
function _59(dB,e,K){let $1,$2,$3,$4,$5,$6,$7,$8;{if(!_4y(e)){return 0;
}let br=_5b(e,K);
let by=_5a(e);
let cO=((dB===5)?($1=$f($at(_dm,dB)*by),((740<$1)?740:$1)):$f($at(_dm,dB)*by));
let bq=_55(e);
let bI=((dB===5)?0:($2=(dB + 1|0),(($2===5)?($3=$f($at(_dm,$2)*by),((740<$3)?740:$3)):$f($at(_dm,$2)*by))));
let eO=((dB===2)?$f(1*$f(e.DaySeconds)):((dB===0)?1200:150));
let eP=((dB===0)?($4=$f(cO - bI),((600<$4)?600:$4)):$f(cO - bI));
return $f(($5=(-cO),$6=_90($f($f(br - $5)/ $f($f((-cO)+((eP>1)?eP:1))- $5))),$f($f($6*$6)*$f(3 - $f(2*$6))))*($7=$f(bq + eO),$8=_90($f($f(br - $7)/ $f(bq - $7))),$f($f($8*$8)*$f(3 - $f(2*$8)))));
}
}
function _5a(e){{return $f((e.get_Item(_do)*e.DaySeconds));
}
}
function _5b(e,K){{return $f((K - _56(e)));
}
}
function _5c(eQ){{return _ba(_b0($f(eQ*_5k(_dz,_b6(_f1,1)))));
}
}
function _5d(eD,w,eA){let $1,$2;{if(!eA.on){return eD;
}let ek=_51(w,eA);
return($1=$f(ek.open*$f(1 - _90($f(ek.blow*4)))),$2=ek.holds,$f(eD + $f($f($1 - eD)*_90($2))));
}
}
function _5e(w,eA){{return(eA.on?_5f(_51(w,eA)):0);
}
}
function _5f(ek){let $1;{return $f(ek.rain*($1=_90($f($f(ek.blow - 0)/ $f(0.699999988079071 - 0))),$f($f($1*$1)*$f(3 - $f(2*$1)))));
}
}
function _5g(a){{return _4b(a).Village;
}
}
function _5h(a){{return _9n(_4b(a).VillageWay);
}
}
function _5i(e){e=$copy(e);{e.set_Item(_dn,0);
e.set_Item(_do,_do.byDefault);
for(let P of _dy){{e.set_Item(P,P.byDefault);
}}
return e.$copy();
}
}
function _5j(){let $1;{return($1=new _s(),($1.windStrength=2),($1.gusts=0.15000000596046448),($1.windToward=new _1h().$new(0.800000011920929,0.6000000238418579)),($1.swellHeight=0.6000000238418579),($1.swellLength=90),($1.swellToward=new _1h().$new(1,(-0.20000000298023224))),$1);
}
}
function _5k(eR,eS){let $1,$2,$3;{let P=_8z(eS,0,$f((eR.length - 1|0)));
let cb=($1=$i(Math.floor(P)),$2=(eR.length - 2|0),(($1<$2)?$1:$2));
return($3=$at(eR,cb),$f($3 + $f($f($at(eR,(cb + 1|0))- $3)*_90($f(P - $f(cb))))));
}
}
function _5l(a,eT,eU,eV){{{return _5p((((((((Math.imul((a>>>0),668265263)>>>0)^(Math.imul(((eT + 1|0)>>>0),374761393)>>>0))>>>0)^(Math.imul(((eU + 7|0)>>>0),2654435761)>>>0))>>>0)^(Math.imul(((eV + 1|0)>>>0),2246822519)>>>0))>>>0));
}
}
}
function _5m(eg){{{(eg=((eg ^(eg>>>15))>>>0));
(eg=(Math.imul(eg,739982445)>>>0));
(eg=((eg ^(eg>>>12))>>>0));
(eg=(Math.imul(eg,695872825)>>>0));
(eg=((eg ^(eg>>>15))>>>0));
return _5n(eg);
}
}
}
function _5n(eg){{return $f($f((((eg&16777215)>>>0)|0))/ 16777216);
}
}
function _5o(a,b){{{return _5m((((Math.imul((a>>>0),2654435761)>>>0)^(Math.imul(((b + 1|0)>>>0),2246822519)>>>0))>>>0));
}
}
}
function _5p(eg){{{(eg=((eg ^(eg>>>15))>>>0));
(eg=(Math.imul(eg,2246822519)>>>0));
(eg=((eg ^(eg>>>13))>>>0));
(eg=(Math.imul(eg,3266489917)>>>0));
(eg=((eg ^(eg>>>16))>>>0));
return _5n(eg);
}
}
}
function _5q(w,P,ct){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{if((P.showerCount===0)){return;
}let eW=0;
let j=0;
{let o=0;
for(;(o<P.showerCount);(o=(o + 1|0))){let bc=$at(P.showers,o);
let eX=_9o(w,bc.at).sqrMagnitude;
if((eX>=$f($f(bc.radius + 650)*$f(bc.radius + 650)))){continue;
}let eY=$f(Math.sqrt(eX));
let du=($1=$f(bc.radius + 650),$2=_90($f($f(eY - $1)/ $f($f(bc.radius - 650)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
(eW=($3=$f(bc.grown*du),((eW>$3)?eW:$3)));
(j=($4=$f(bc.rain*du),((j>$4)?j:$4)));
}
}
if(((eW<=0)&&(j<=0))){return;
}let eZ=_5s(ct.$copy());
if((eZ<=0)){return;
}(ct.shower=$f(j*eZ));
(ct.tops=($5=ct.tops,$6=$f($f(0.550000011920929*eW)*eZ),(($5>$6)?$5:$6)));
(ct.humidity=($7=ct.humidity,$f($7 + $f($f(($8=ct.humidity,(($8>0.6200000047683716)?$8:0.6200000047683716))- $7)*_90($f(eW*eZ))))));
(ct.rainSheet=($9=ct.rainSheet,$10=$f(1*ct.shower),(($9>$10)?$9:$10)));
}
}
function _5r(a,N,e,cI,q,aq,f){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34;{(aq.showerCount=0);
let aF=e.get_Item(_e0);
if((((aF<=0)||(e.weatherPace<=0))||Number.isNaN(N))){return;
}let bk=_6n(N,e);
if((bk<1680)){return;
}let bN=_5x(e);
let cl=$f(bN*0.8660253882408142);
let cC=$f($f($f(((q<30000)?q:30000)+ 1500)+ 4080)+ $f(0.5*bN));
let cZ=(($f(e.startHour + f)/ 24)-(_6n(e.Weather(0),e)/ e.DaySeconds));
let M=e.Sun;
let dY=_9k(_ay(a),8);
let fa=$dl(Math.floor($f($f(cI.y - cC)/ cl)));
let fb=$dl(Math.ceil($f($f(cI.y + cC)/ cl)));
{let c=fa;
for(;(c<=fb);(c=$l(c + 1n))){let fc=$dl(Math.floor(($f($f(cI.x - cC)/ bN)-(Number(c)*0.5))));
let fd=$dl(Math.ceil(($f($f(cI.x + cC)/ bN)-(Number(c)*0.5))));
{let b=fc;
for(;(b<=fd);(b=$l(b + 1n))){let bc=_br(b,(Number(c)*0.5),bN,($1=$i($round($f(240000 / bN))),((1>$1)?1:$1)));
let g=((Number(bc)+(Number(c)*0.5))*bN);
let bJ=($round(($f($f(24*_by(_eu.x,$f(g)))/ 240000)*3600))/ 86400);
let fe=new _1h().$new($f($lf($l(b - bc))*bN),0);
let bd=$dl(Math.floor(($2=(((((bk - 300)- 90)/ e.DaySeconds)+ cZ)+ bJ),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($3=((Math.floor((($2*24)/ 12))*12)+ 6),$4=((($2 - Math.floor($2))<0.5)?(-M.longer):M.longer),$5=((($2*24)- $3)-(false?0:$4)),$6=Math.abs($5),$7=(((($2 - Math.floor($2))<0.5)===($5<0))?M.quickNight:M.quick),$8=(false?M.Clock($6,$7):M.Sky($6,$7)),((($3 +(false?$4:0))+(($5<0)?(-$8):$8))/ 24)):$2))));
{let x=bd;
for(;(x<=$l(bd + 1n));(x=$l(x + 1n))){let bM=(Number(x)+ 0.5208333333333334);
if(((((((((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($9=((Math.floor(((bM*24)/ 12))*12)+ 6),$10=(((bM - Math.floor(bM))<0.5)?(-M.longer):M.longer),$11=(((bM*24)- $9)-(true?0:$10)),$12=Math.abs($11),$13=((((bM - Math.floor(bM))<0.5)===($11<0))?M.quickNight:M.quick),$14=(true?M.Clock($12,$13):M.Sky($12,$13)),((($9 +(true?$10:0))+(($11<0)?(-$14):$14))/ 24)):bM)- cZ)- bJ)*e.DaySeconds)- 120)>bk)){break;
}if(((((((($15=(Number(x)+ 0.7291666666666666),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($16=((Math.floor((($15*24)/ 12))*12)+ 6),$17=((($15 - Math.floor($15))<0.5)?(-M.longer):M.longer),$18=((($15*24)- $16)-(true?0:$17)),$19=Math.abs($18),$20=(((($15 - Math.floor($15))<0.5)===($18<0))?M.quickNight:M.quick),$21=(true?M.Clock($19,$20):M.Sky($19,$20)),((($16 +(true?$17:0))+(($18<0)?(-$21):$21))/ 24)):$15))- cZ)- bJ)*e.DaySeconds)+ 300)+ 90)<bk)){continue;
}if((!_5w(a,x)||($storm(a,bc,c,$l(16384n + x),31)>=aF))){continue;
}let bn=$f(12.5 + $f($f(17.5 - 12.5)*_90($storm(a,bc,c,$l(16384n + x),34))));
let ff=(((($22=(Number(x)+(bn / 24)),(((M.slow>0)&&((M.slow<1)||(M.longer>0)))?($23=((Math.floor((($22*24)/ 12))*12)+ 6),$24=((($22 - Math.floor($22))<0.5)?(-M.longer):M.longer),$25=((($22*24)- $23)-(true?0:$24)),$26=Math.abs($25),$27=(((($22 - Math.floor($22))<0.5)===($25<0))?M.quickNight:M.quick),$28=(true?M.Clock($26,$27):M.Sky($26,$27)),((($23 +(true?$24:0))+(($25<0)?(-$28):$28))/ 24)):$22))- cZ)- bJ)*e.DaySeconds);
let bX=$f(120 + $f($f(300 - 120)*_90($storm(a,bc,c,$l(16384n + x),36))));
let br=$f((bk - ff));
if((((br<=(-120))||(br>=$f(bX + 90)))||(ff<1800))){continue;
}let cA=new _1h().$new($f($f(g)+ $f($f($f($storm(a,bc,c,$l(16384n + x),32)- 0.5)*0.699999988079071)*bN)),$f($f($lf(c)*cl)+ $f($f($f($storm(a,bc,c,$l(16384n + x),33)- 0.5)*0.699999988079071)*cl)));
let F=_9m(_9m(cA,fe),_9k(dY,$f(br*e.weatherPace)));
let fg=$f(900 + $f($f(1500 - 900)*_90($storm(a,bc,c,$l(16384n + x),35))));
if(((_9o(F,cI).sqrMagnitude>$f($f($f(q + fg)+ 650)*$f($f(q + fg)+ 650)))||_5u(a,cA))){continue;
}_5t(aq,($29=new _u(),($29.at=F),($29.radius=fg),($29.begins=ff),($29.ends=(ff + bX)),($29.grown=$f(($30=_90($f($f(br -(-120))/ $f((-48)-(-120)))),$f($f($30*$30)*$f(3 - $f(2*$30))))*($31=$f(bX + 90),$32=_90($f($f(br - $31)/ $f(bX - $31))),$f($f($32*$32)*$f(3 - $f(2*$32)))))),($29.rain=$f(($33=_90($f($f(br - 0)/ $f(80 - 0))),$f($f($33*$33)*$f(3 - $f(2*$33))))*($34=_90($f($f(br - bX)/ $f($f(bX - 80)- bX))),$f($f($34*$34)*$f(3 - $f(2*$34)))))),$29));
}
}
}
}
}
}
}
}
function _5s(ct){let $1,$2,$3,$4,$5,$6,$7,$8,$9;{return $f($f(($1=_90($f($f(ct.humidity - 0.30000001192092896)/ $f(0.3799999952316284 - 0.30000001192092896))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(ct.humidity - 0.8999999761581421)/ $f(0.800000011920929 - 0.8999999761581421))),$f($f($2*$2)*$f(3 - $f(2*$2)))))*($9=_90($f($f(($3=ct.overcast,$8=($4=ct.stratus,$7=($5=ct.mid,$6=ct.rainSheet,(($5>$6)?$5:$6)),(($4>$7)?$4:$7)),(($3>$8)?$3:$8))- 0.550000011920929)/ $f(0.3499999940395355 - 0.550000011920929))),$f($f($9*$9)*$f(3 - $f(2*$9)))));
}
}
function _5t(aq,fh){let $1;{(aq.showers??(aq.showers=$made(32,()=>new _u())));
if((aq.showerCount===aq.showers.length)){(aq.showers=$sized(aq.showers,Math.imul(aq.showers.length,2),()=>new _u(),true));
}$put(aq.showers,($1=aq.showerCount,(aq.showerCount=($1 + 1|0)),$1),fh);
}
}
function _5u(a,cA){let $1,$2,$3,$4;{let bq;(_e2??(_e2=new $Table(JSON.stringify)));
let l=[a,$i($round(cA.x)),$i($round(cA.y))];
if(($2=_e2.read(l,($1={v:null}),false),(bq=$1.v),$2)){return bq;
}if((_e2.size>8192)){_e2.clear();
}(_e3??(_e3=[]));
_4c(a,cA,7000,_e3);
for(let bg of _e3){{let fi=bg.Extent;
(bq=!!(bq|(_bt(fi.centre,cA)<$f(($3=$f($f(fi.radius*fi.stretch)*$f(1 + fi.rough)),$4=((fi.radius>0)?fi.radius:fi.reefAt),(($3>$4)?$3:$4))+ 500))));
}
}
return _e2.set(l,bq);
}
}
function _5v(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _5w(a,bd){{return($storm(a,0n,0n,$l(16384n + bd),30)>=0.20000000298023224);
}
}
function _5x(e){let $1,$2,$3,$4;{return($3=$f(($1=e.get_Item(_e1),$2=_e1.least,(($1>$2)?$1:$2))*1000),$f(240000 / $f(($4=$i($round($f(240000 / $3))),((1>$4)?1:$4)))));
}
}
function _5y(bn,fj){{let eg=$f($f($f(bn - 12)*15)*0.01745329238474369);
let fk=$f(fj*0.01745329238474369);
return new _1i().$new_Single_Single_Single((-$f(Math.sin(eg))),$f($f(Math.cos(fk))*$f(Math.cos(eg))),$f((-$f(Math.sin(fk)))*$f(Math.cos(eg)))).normalized;
}
}
function _5z(bn,fj,fl){{let eg=$f($f($f(bn - 12)*15)*0.01745329238474369);
let fk=$f(fj*0.01745329238474369);
let fm=$f(fl*0.01745329238474369);
return new _1i().$new_Single_Single_Single($f((-$f(Math.cos(fm)))*$f(Math.sin(eg))),$f($f($f(Math.sin(fk))*$f(Math.sin(fm)))+ $f($f($f(Math.cos(fk))*$f(Math.cos(fm)))*$f(Math.cos(eg)))),$f($f($f(Math.cos(fk))*$f(Math.sin(fm)))- $f($f($f(Math.sin(fk))*$f(Math.cos(fm)))*$f(Math.cos(eg))))).normalized;
}
}
function _60(A){{(_e4=(A??$throw("ArgumentNullException")));
}
}
function _61(){{return(_e4??$throw("InvalidOperationException"));
}
}
function _62(O){{return((O - Math.floor(O))<0.5);
}
}
function _63(O){{return((Math.floor(((O*24)/ 12))*12)+ 6);
}
}
function _64(fn,w,cH){let $1,$2,$3;{let cK=_9o(w,fn.from);
(cH.v=_9i(cK,fn.along));
let br=$f(($1=cH.v,(($1>0)?$1:0))/ 70000);
return $f($f(_9i(cK,fn.across)+ $f($f(fn.bend*br)*br))+($2=fn.wobble,(($2===0)?0:$f(($3=$f(br*4),(($3<1)?$3:1))*$f($f(1400*$f(Math.sin($f($f(br*17)+ $2))))+ $f(800*$f(Math.sin($f($f(br*41)+ $f($2*1.7000000476837158))))))))));
}
}
function _65(w,P,ct,cu,cv){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17;{let G=P.line;
{let bw=0;
for(;(bw<G.bandCount);(bw=(bw + 1|0))){let fo;let fn=$at(G.bands,bw).$copy();
let fp=($2=_64(fn,w,($1={v:null})),(fo=$1.v),$2);
let dP=$f($f(fn.depth*($3=$f(fo*0.0010000000474974513),$f(($4=_90($f($f($3 -(-10))/ $f(0 -(-10)))),$f($f($4*$4)*$f(3 - $f(2*$4))))*($5=_90($f($f($3 - 70)/ $f(50 - 70))),$f($f($5*$5)*$f(3 - $f(2*$5)))))))*($6=$f(fp*0.0010000000474974513),$f(($7=_90($f($f($6 - 5)/ $f(2 - 5))),$f($f($7*$7)*$f(3 - $f(2*$7))))*($8=_90($f($f($6 -(-2))/ $f((-0.5)-(-2)))),$f($f($8*$8)*$f(3 - $f(2*$8)))))));
if((dP<=0)){continue;
}let az=0;
{let b=fn.first;
for(;(b<(fn.first + fn.count|0));(b=(b + 1|0))){(az=($13=$f($at(G.discs,b).towers*($10=$f(($9=$at(G.discs,b).size,$f(1660 + $f($f(5700 - 1660)*_90($f($9*$9)))))+ 4000),$12=_90($f($f(Math.abs($f(fo - $at(G.alongAt,b)))- $10)/ $f(($11=$at(G.discs,b).size,$f(1660 + $f($f(5700 - 1660)*_90($f($11*$11)))))- $10))),$f($f($12*$12)*$f(3 - $f(2*$12))))),((az>$13)?az:$13)));
}}
let aV=((fn.count===0)?1:$f(0.30000001192092896 + $f($f(1 - 0.30000001192092896)*_90(az))));
(ct.humidity=($14=ct.humidity,$15=$f($f(dP*aV)*0.9200000166893005),(($14>$15)?$14:$15)));
(ct.tops=($16=ct.tops,$17=$f($f(dP*aV)*0.30000001192092896),(($16>$17)?$16:$17)));
}
}
{let b=0;
for(;(b<G.count);(b=(b + 1|0))){_7q(w,$at(G.discs,b),ct);
_6g(w,$at(G.discs,b),ct,cu,cv);
}
}
}
}
function _66(a,eT,d,o){let $1;{return($1=_5l(a,eT,d,(100 + Math.imul(4,o)|0)),$f(10000 + $f($f(20000 - 10000)*_90($1))));
}
}
function _67(a,eT,d,o){{return(((536870912|$u($f(_5l(a,eT,d,((100 + Math.imul(4,o)|0)+ 3|0))*268435456)))>>>0)|0);
}
}
function _68(a,cz,eT,d,fq,fr,aq){{_69(a,eT,d,cz.at,fq,fr,cz.depth,cz.bendCold,cz.wobbleCold,aq);
}
}
function _69(a,eT,d,an,cH,ew,dL,fs,ft,aq){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let G=aq.line;
if((G.bandCount>=64)){(G.leftOut=(G.leftOut + 1|0));
return;
}
let bw=($1=G.bandCount,(G.bandCount=($1 + 1|0)),$1);
$put(G.bands,bw,($2=new _x(),($2.from=an),($2.along=cH),($2.across=ew),($2.depth=dL),($2.bend=fs),($2.wobble=ft),($2.first=G.count),($2.count=0),$2));
let k=($3=_90($f($f(dL - 0.20000000298023224)/ $f(0.44999998807907104 - 0.20000000298023224))),$f($f($3*$3)*$f(3 - $f(2*$3))));
let bp=($4=_90($f($f(dL - 0.10000000149011612)/ $f(0.30000001192092896 - 0.10000000149011612))),$f($f($4*$4)*$f(3 - $f(2*$4))));
if((bp<=0)){return;
}let P=$f(4000 + $f(($5=_5l(a,eT,d,(100 + Math.imul(4,0)|0)),$f(10000 + $f($f(20000 - 10000)*_90($5))))*0.5));
{let o=0;
for(;((o<8)&&(P<60000));(o=(o + 1|0)),(P=$f(P +($6=_5l(a,eT,d,(100 + Math.imul(4,(o + 1|0))|0)),$f(10000 + $f($f(20000 - 10000)*_90($6))))))){if((_5l(a,eT,d,((100 + Math.imul(4,o)|0)+ 1|0))<0.20000000298023224)){continue;
}let br=$f(P / 70000);
let F=_9m(_9m(an,_9k(cH,P)),_9k(ew,$f($f(1500 - $f($f(fs*br)*br))-((ft===0)?0:$f(($7=$f(br*4),(($7<1)?$7:1))*$f($f(1400*$f(Math.sin($f($f(br*17)+ ft))))+ $f(800*$f(Math.sin($f($f(br*41)+ $f(ft*1.7000000476837158)))))))))));
if((_9o(F,aq.around).sqrMagnitude>($8=$f(aq.radius + 30000),$f($8*$8)))){continue;
}if((G.count>=384)){(G.leftOut=(G.leftOut + 1|0));
continue;
}
let bo=_90($f($f(dL*($9=_5l(a,eT,d,((100 + Math.imul(4,o)|0)+ 2|0)),$f(0.6000000238418579 + $f($f(1.100000023841858 - 0.6000000238418579)*_90($9)))))*$f(1 + $f($f(0.6000000238418579 - 1)*_90(br)))));
$put(G.discs,G.count,($10=new _10(),($10.at=F),($10.from=F),($10.to=_9m(F,_9k(aq.ahead,1000))),($10.size=bo),($10.storm=k),($10.towers=bp),$10));
$put(G.alongAt,G.count,P);
$put(G.keys,G.count,(((536870912|$u($f(_5l(a,eT,d,((100 + Math.imul(4,o)|0)+ 3|0))*268435456)))>>>0)|0));
(G.count=(G.count + 1|0));
($at(G.bands,bw).count=($at(G.bands,bw).count + 1|0));
}
}
}
}
function _6a(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _6b(a,P){{let G=P.line;
let fu=_77(a,P.pace);
{let b=0;
for(;(b<G.count);(b=(b + 1|0))){let F=$at(G.discs,b).at.$copy();
($at(G.discs,b).storm=$f($at(G.discs,b).storm*$f($f(1 - _6j(F,P))*fu.Kept(F))));
}
}
}
}
function _6c(aJ){{return $f(aJ*aJ);
}
}
function _6d(w,P){let $1,$2,$3,$4,$5,$6;{let G=P.line;
let k=0;
{let b=0;
for(;(b<G.count);(b=(b + 1|0))){let x=$at(G.discs,b).$copy();
if((x.storm>0)){(k=($6=$f(($1=_9o(x.at,w).magnitude,$2=x.size,$3=$f(1660 + $f($f(5700 - 1660)*_90($f($2*$2)))),($4=$f($3 + 250),$5=_90($f($f($1 - $4)/ $f($f($3 - 250)- $4))),$f($f($5*$5)*$f(3 - $f(2*$5)))))*x.storm),((k>$6)?k:$6)));
}}
}
return k;
}
}
function _6e(bv,bw,g){let $1;{let H=_90($f($f(g - bv)/($1=$f(bw - bv),(($1>0.0010000000474974513)?$1:0.0010000000474974513))));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _6f(w,P,ct,cu,cv){let $1,$2,$3;{let co,cn;if((P.line !=null)){_65(w,P,ct,cu,cv);
}if(P.ruin.on){_4w(w,P.ruin,ct,cu,cv);
}if(P.home.on){_6g(w,P.home.disc,ct,cu,cv);
}if(!($3=_6l(w,P,($1={v:null}),($2={v:null})),(co=$1.v),(cn=$2.v),$3)){return;
}_7r(w,P,co,cn,ct);
let cM=$longMax($l(cn - 3n),0n);
let fv=$longMin($l(cn + 3n),BigInt((P.siteNj - 1|0)));
let cL=$longMax($l(co - 3n),0n);
let fw=$longMin($l(co + 3n),BigInt((P.siteNi - 1|0)));
{let bw=cM;
for(;(bw<=fv);(bw=$l(bw + 1n))){{let bv=cL;
for(;(bv<=fw);(bv=$l(bv + 1n))){let m=$at(P.sites,$l($l(bw*BigInt(P.siteNi))+ bv));
_6g(w,m.Own,ct,cu,cv);
_6g(w,m.other,ct,cu,cv);
}
}
}}
}
}
function _6g(w,bt,ct,cu,cv){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24;{if(((((bt.cirrus<=0)&&(bt.towers<=0))&&(bt.high<=0))&&(bt.mid<=0))){return;
}let x=_9o(bt.at.$copy(),w).magnitude;
let eY=($1=bt.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1)))));
let i=_7j(w,bt);
let aK=($3=($2=bt.size,$f(1660 + $f($f(5700 - 1660)*_90($f($2*$2))))),($4=$f($3 + 250),$5=_90($f($f(x - $4)/ $f($f($3 - 250)- $4))),$f($f($5*$5)*$f(3 - $f(2*$5)))));
if(((i<=0)&&(x>$f($f(eY*1.5)+ 1500)))){return;
}(ct.storm=($6=ct.storm,$7=$f(aK*bt.storm),(($6>$7)?$6:$7)));
(cu.v=$f(cu.v + $f(aK*bt.storm)));
(cv.v=$f(cv.v + $f($f(aK*bt.storm)*bt.size)));
(ct.cirrus=($8=ct.cirrus,$9=$f(i*bt.cirrus),(($8>$9)?$8:$9)));
(ct.high=($10=ct.high,$11=$f(i*bt.high),(($10>$11)?$10:$11)));
(ct.mid=($12=ct.mid,$13=$f(i*bt.mid),(($12>$13)?$12:$13)));
(ct.overcast=($14=ct.overcast,$15=$f($f(aK*bt.storm)*0.699999988079071),(($14>$15)?$14:$15)));
(ct.humidity=($16=ct.humidity,$17=$f(aK*bt.storm),(($16>$17)?$16:$17)));
if((bt.towers<=0)){return;
}(ct.humidity=($18=ct.humidity,$20=_90($f(ct.humidity + $f(bt.towers*($19=$f(x / $f($f(eY*1.5)+ 1500)),(($19>=1)?0:$f($f(1 - $f($19*$19))*$f(1 - $f($19*$19)))))))),(($18>$20)?$18:$20)));
(ct.tops=($21=ct.tops,$24=$f($f($f(bt.towers*$f(0.6000000238418579 + $f($f(1 - 0.6000000238418579)*_90(bt.size))))*$f(0.30000001192092896 + $f($f(1 - 0.30000001192092896)*_90(($22=_90($f($f(bt.size - 0.27000001072883606)/ $f(0.30000001192092896 - 0.27000001072883606))),$f($f($22*$22)*$f(3 - $f(2*$22))))))))*($23=$f(x / $f(eY*1.5)),(($23>=1)?0:$f($f(1 - $f($23*$23))*$f(1 - $f($23*$23)))))),(($21>$24)?$21:$24)));
}
}
function _6h(bk,H){{return $dl(Math.floor(((bk /(4*H.period))-(H.phase / 4))));
}
}
function _6i(eY){{return((eY>=1)?0:$f($f(1 - $f(eY*eY))*$f(1 - $f(eY*eY))));
}
}
function _6j(F,P){{return $f(_6z(F,P.homeAt,P.pace)*$f(1 - P.pace.get_Item(_el)));
}
}
function _6k(aY,F,P){{let aJ=aY.magnitude;
if((aJ<=13)){return aY;
}let eq=_6j(F,P);
if((eq<=0)){return aY;
}let g=$f($f(aJ - 13)/ 5);
let af=$f(13 + $f(5*$f(1 - $f(2 / $f(1 + $f(Math.exp($f(2*g))))))));
return _9k(aY,$f($f(aJ + $f($f(af - aJ)*_90(eq)))/ aJ));
}
}
function _6l(w,P,co,cn){{let cm=$f(w.y / 6928.203125);
let fx=$f($f(w.x / 8000)- $f(cm*0.5));
(co.v=$l($dl($round(fx))- P.siteI0));
(cn.v=$l($dl($round(cm))- P.siteJ0));
return(((((P.siteNi>0)&&(co.v>=0n))&&(cn.v>=0n))&&(co.v<BigInt(P.siteNi)))&&(cn.v<BigInt(P.siteNj)));
}
}
function _6m(fy,C,bo,bS){{if((bS.homeShare>0)){return fy;
}let az=_bv(C,fy);
let R=_9o(fy,az);
let x=R.magnitude;
let cQ=_71(bo,bS);
return((x>=cQ)?fy:_9m(az,_9k(((x>1)?_9p(R,x):_9q()),cQ)));
}
}
function _6n(N,e){{return(N / e.weatherPace);
}
}
function _6o(b,c){{return _br(b,(Number(c)*0.5),8000,30);
}
}
function _6p(a,b,c,d,H,fz,cP,fA){{let bw=_6t(d,4n);
let o=Number(BigInt.asIntN(32,$l(d - $l(bw*4n))));
let fB=Math.max((4*(H.period - H.gap)),0);
let ae=(H.together?((0.07999999821186066*($storm(a,b,c,d,3)- 0.5))*H.period):0);
(fA.v=(((((Number($l(bw*4n))+ H.phase)*H.period)+(o*H.gap))+(fB*$at(fz,o)))+ ae));
if(((fA.v - 90)<cP)){return false;
}return((H.kept>=1)||($storm(a,b,c,d,6)<H.kept));
}
}
function _6q(bo){{return $f($f(2*$f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo)))))/((bo<0.3333333432674408)?6:((bo<0.75)?5:4)));
}
}
function _6r(bo,k,bp){let $1,$2;{return $f(((bo<0.3333333432674408)?$f(0.02500000037252903*((0.20000000298023224 !==0.3333333432674408)?_90($f($f(bo - 0.20000000298023224)/ $f(0.3333333432674408 - 0.20000000298023224))):0)):((bo<0.75)?$f(0.02500000037252903 + $f($f(0.25 - 0.02500000037252903)*_90(((0.3333333432674408 !==0.75)?_90($f($f(bo - 0.3333333432674408)/ $f(0.75 - 0.3333333432674408))):0)))):$f(0.5 + $f($f(1 - 0.5)*_90(((0.75 !==1)?_90($f($f(bo - 0.75)/ $f(1 - 0.75))):0))))))*($2=$f($f(0.30000001192092896*bp)*($1=_90($f($f(bo - 0.550000011920929)/ $f(1 - 0.550000011920929))),$f($f($1*$1)*$f(3 - $f(2*$1))))),((k>$2)?k:$2)));
}
}
function _6s(bo){{return((bo<0.3333333432674408)?$f(0.02500000037252903*((0.20000000298023224 !==0.3333333432674408)?_90($f($f(bo - 0.20000000298023224)/ $f(0.3333333432674408 - 0.20000000298023224))):0)):((bo<0.75)?$f(0.02500000037252903 + $f($f(0.25 - 0.02500000037252903)*_90(((0.3333333432674408 !==0.75)?_90($f($f(bo - 0.3333333432674408)/ $f(0.75 - 0.3333333432674408))):0)))):$f(0.5 + $f($f(1 - 0.5)*_90(((0.75 !==1)?_90($f($f(bo - 0.75)/ $f(1 - 0.75))):0))))));
}
}
function _6t(bv,bw){{return((bv>=0n)?$ldiv(bv,bw,false):$l(-$ldiv($l($l($l(-bv)+ bw)- 1n),bw,false)));
}
}
function _6u(bq,bZ,fC){{let eX=$f(bq + 180);
return Math.min(Math.max(eX,Math.min((eX +(fC*60)),(0.45*bZ))),bZ);
}
}
function _6v(a,N,e,cI,q,aq,f){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35,$36,$37,$38,$39,$40,$41,$42,$43,$44,$45,$46,$47,$48,$49,$50,$51,$52,$53,$54,$55,$56;{let bk=_6n(N,e);
let ev=$f(q + 24000);
let fa=$dl(Math.floor($f($f(cI.y - ev)/ 6928.203125)));
let fb=$l($dl(Math.floor($f($f(cI.y + ev)/ 6928.203125)))+ 1n);
let fc=$dl(Math.floor(($f($f(cI.x - ev)/ 8000)-(Number(fb)*0.5))));
let fd=$l($dl(Math.floor(($f($f(cI.x + ev)/ 8000)-(Number(fa)*0.5))))+ 1n);
let fD=Number(BigInt.asIntN(32,$l($l(fd - fc)+ 1n)));
let fE=Number(BigInt.asIntN(32,$l($l(fb - fa)+ 1n)));
if(((aq.sites==null)||(aq.sites.length<Math.imul(fD,fE)))){(aq.sites=$made(Math.imul(fD,fE),()=>new _16()));
}(aq.siteI0=fc);
(aq.siteJ0=fa);
(aq.siteNi=fD);
(aq.siteNj=fE);
(aq.blowCount=0);
let cP=_7d(e);
let bS=new _14().$new(e);
let dd=_79(1,bS);
let fF=_7i(a,e);
let fG=_eu;
let fu=_78(a,bS);
(aq.pace=e);
(aq.homeAt=fG);
let fH=_ay(a);
let fI=_6x(bS);
let fz=$made(5,()=>0);
{let bw=0;
for(;(bw<fE);(bw=(bw + 1|0))){{let bv=0;
for(;(bv<fD);(bv=(bv + 1|0))){let b=$l(fc + BigInt(bv));
let c=$l(fa + BigInt(bw));
let bc=_6o(b,c);
let H=_7t(a,bc,c,bS,fF,fG,fu);
let aw=((bc===b)?H.ground:_83(a,b,c));
let m=($1=new _16(),($1.at=aw),($1.ground=aw),($1.from=aw),($1.to=aw),$1);
let dj=($2=H.over,($4=($3=$f($f(2*$f(1660 + $f($f(5700 - 1660)*_90($f(1*1)))))/((1<0.3333333432674408)?6:((1<0.75)?5:4))),(($2>$3)?$2:$3)),$f($4 + $f($f($2 - $4)*_90(H.seas)))));
let cM=_6h((((bk - dj)- 240)-(0.07999999821186066*H.period)),H);
let fv=_6h((((bk + dd)+ 160)+(0.07999999821186066*H.period)),H);
if(_e6){(fv=$l(cM - 1n));
}{let d=$l(cM*4n);
for(;(d<$l($l(fv + 1n)*4n));(d=$l(d + 1n))){let fA,ax;if(($ldiv(d,4n,true)===0n)){_7m(a,bc,c,_6t(d,4n),H,fz);
}if(!($6=_6p(a,bc,c,d,H,fz,cP,($5={v:null})),(fA=$5.v),$6)){continue;
}let br=$f((bk - fA));
if(((br<(-$f(dd + 160)))||(br>$f(dj + 240)))){continue;
}let bo=_7l(a,bc,c,d,H,bS,fG);
let cO=_79(bo,bS);
let bq=($7=H.over,($9=($8=$f($f(2*$f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo)))))/((bo<0.3333333432674408)?6:((bo<0.75)?5:4))),(($7>$8)?$7:$8)),$f($9 + $f($f($7 - $9)*_90(H.seas)))));
if(((br<(-$f(cO + 160)))||(br>$f(bq + 240)))){continue;
}let fJ=(H.together?1099511627776n:bc);
let fK=(H.together?1099511627776n:c);
let dG=$f(((bo<0.3333333432674408)?6:((bo<0.75)?5:4))*$f(1 - H.seas));
let fy=_6m((H.together?aw:_7o(a,bc,c,d,aw,H.seas,fG,_72(bS,fI))),fG,bo,bS);
let F=($11=_7z(a,fJ,fK,d,fy,fH,$f(dG*$f(br - $f(0.5*bq))),fG,fI,bS.homeShare,fu,($10={v:null})),(ax=$10.v),$11);
let k=$f($f(ax*($12=_90($f($f(br -(-90))/ $f(0 -(-90)))),$f($f($12*$12)*$f(3 - $f(2*$12)))))*($13=$f(bq + 90),$14=_90($f($f(br - $13)/ $f(bq - $13))),$f($f($14*$14)*$f(3 - $f(2*$14)))));
let bp=$f($f(ax*($15=$f($f((-0.3499999940395355)*cO)- 100),$16=_90($f($f(br - $15)/ $f(0 - $15))),$f($f($16*$16)*$f(3 - $f(2*$16)))))*($17=$f(bq + 180),$18=_90($f($f(br - $17)/ $f(bq - $17))),$f($f($18*$18)*$f(3 - $f(2*$18)))));
let fL=$f($f(ax*($19=$f((-cO)- 160),$20=_90($f($f(br - $19)/ $f($f((-cO)+ 10)- $19))),$f($f($20*$20)*$f(3 - $f(2*$20)))))*($21=$f(bq + 240),$22=_90($f($f(br - $21)/ $f($f(bq + 60)- $21))),$f($f($22*$22)*$f(3 - $f(2*$22)))));
let ea=$f(br + $f($f($f(0.6000000238418579*90)+ $f(bS.gustFront /((bo<0.3333333432674408)?6:((bo<0.75)?5:4))))+ 60));
if(((ea>0)&&(br<$f(bq + 90)))){_44(aq,F,_9o(_7z(a,fJ,fK,d,fy,fH,$f($f(dG*0.5)*bq),fG,fI,bS.homeShare,fu,($23={v:null})),_7z(a,fJ,fK,d,fy,fH,$f($f(dG*(-0.5))*bq),fG,fI,bS.homeShare,fu,($24={v:null}))),bo,$f(ax*($25=$f(bq + 90),$26=_90($f($f(br - $25)/ $f(bq - $25))),$f($f($26*$26)*$f(3 - $f(2*$26))))),ea);
}let bt=($27=new _10(),($27.at=F),($27.size=bo),($27.storm=k),($27.towers=bp),($27.cirrus=fL),($27.high=$f($f(ax*($28=$f($f((-0.800000011920929)*cO)- 100),$29=_90($f($f(br - $28)/ $f($f((-0.800000011920929)*cO)- $28))),$f($f($29*$29)*$f(3 - $f(2*$29)))))*($30=$f(bq + 150),$31=_90($f($f(br - $30)/ $f(bq - $30))),$f($f($31*$31)*$f(3 - $f(2*$31)))))),($27.mid=$f($f(ax*($32=$f($f((-0.550000011920929)*cO)- 100),$33=_90($f($f(br - $32)/ $f($f((-0.550000011920929)*cO)- $32))),$f($f($33*$33)*$f(3 - $f(2*$33)))))*($34=$f(bq + 150),$35=_90($f($f(br - $34)/ $f(bq - $34))),$f($f($35*$35)*$f(3 - $f(2*$35)))))),($27.flash=$f(((bo<0.3333333432674408)?$f(0.02500000037252903*((0.20000000298023224 !==0.3333333432674408)?_90($f($f(bo - 0.20000000298023224)/ $f(0.3333333432674408 - 0.20000000298023224))):0)):((bo<0.75)?$f(0.02500000037252903 + $f($f(0.25 - 0.02500000037252903)*_90(((0.3333333432674408 !==0.75)?_90($f($f(bo - 0.3333333432674408)/ $f(0.75 - 0.3333333432674408))):0)))):$f(0.5 + $f($f(1 - 0.5)*_90(((0.75 !==1)?_90($f($f(bo - 0.75)/ $f(1 - 0.75))):0))))))*($38=$f(k*($37=($36=$f(3.1415927410125732*_90($f(br /((bq>1)?bq:1)))),$f(Math.sin($36))),$f(0.5 + $f($f(1 - 0.5)*_90($37))))),$40=$f($f(0.30000001192092896*bp)*($39=_90($f($f(bo - 0.550000011920929)/ $f(1 - 0.550000011920929))),$f($f($39*$39)*$f(3 - $f(2*$39))))),(($38>$40)?$38:$40)))),$27);
let bu=((bt.storm>0)?$f(2 + bt.storm):((bt.towers>0)?$f(1 + bt.towers):$f(0.9990000128746033*($41=bt.cirrus,$44=($42=bt.high,$43=bt.mid,(($42>$43)?$42:$43)),(($41>$44)?$41:$44)))));
if((bu<=($45=m.other,(($45.storm>0)?$f(2 + $45.storm):(($45.towers>0)?$f(1 + $45.towers):$f(0.9990000128746033*($46=$45.cirrus,$49=($47=$45.high,$48=$45.mid,(($47>$48)?$47:$48)),(($46>$49)?$46:$49)))))))){continue;
}(bt.key=_74(a,bc,c,d));
(bt.from=_7z(a,fJ,fK,d,fy,fH,$f($f(dG*(-0.5))*bq),fG,fI,bS.homeShare,fu,($50={v:null})));
(bt.to=_7z(a,fJ,fK,d,fy,fH,$f($f(dG*0.5)*bq),fG,fI,bS.homeShare,fu,($51={v:null})));
if((bu<=($52=m.Own,(($52.storm>0)?$f(2 + $52.storm):(($52.towers>0)?$f(1 + $52.towers):$f(0.9990000128746033*($53=$52.cirrus,$56=($54=$52.high,$55=$52.mid,(($54>$55)?$54:$55)),(($53>$56)?$53:$56)))))))){(m.other=bt.$copy());
continue;
}
(m.other=m.Own);
(m.Own=bt.$copy());
(m.overheadAt=fA);
}
}
if(!_e6){_22(a,b,bc,c,bk,e,f,(H.together?0:$f(H.kept*$f(1 - H.seas))),bS.stormDial,m,aq);
}$put(aq.sites,(Math.imul(bw,fD)+ bv|0),m.$copy());
}
}
}}
}
}
function _6w(bo){let $1;{return($1=_90($f($f(bo - 0.7200000286102295)/ $f(0.8199999928474426 - 0.7200000286102295))),$f($f($1*$1)*$f(3 - $f(2*$1))));
}
}
function _6x(bS){{return $f($f($f(bS.homeKm + bS.homeFadeKm)*1000)+ 12000);
}
}
function _6y(br,bq){let $1,$2;{return($2=($1=$f(3.1415927410125732*_90($f(br /((bq>1)?bq:1)))),$f(Math.sin($1))),$f(0.5 + $f($f(1 - 0.5)*_90($2))));
}
}
function _6z(F,cE,e){{return _70(F,cE,new _14().$new(e));
}
}
function _70(F,cE,bS){let $1,$2,$3,$4;{if((bS.homeShare>=1)){return 0;
}let eY=$f(bS.homeKm*1000);
return($2=$f(eY +($1=$f(bS.homeFadeKm*1000),(($1>1)?$1:1))),$3=_bt(F,cE),$4=_90($f($f($3 - $2)/ $f(eY - $2))),$f($f($4*$4)*$f(3 - $f(2*$4))));
}
}
function _71(bo,bS){{return $f($f($f($f(bS.homeKm*1000)+ $f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo)))))+ 250)+ bS.gustFront);
}
}
function _72(bS,fI){{return((bS.homeShare<1)?$f(fI + 8000):0);
}
}
function _73(C,bS){{return $f(1 + $f($f(bS.homeShare - 1)*_90(C)));
}
}
function _74(a,b,c,d){{{let g=((((Number(BigInt.asUintN(32,(b&511n)))|((Number(BigInt.asUintN(32,(c&511n)))<<9)>>>0))>>>0)|((Number(BigInt.asUintN(32,(d&4095n)))<<18)>>>0))>>>0);
(g=((((g ^(($u($f($storm(a,0n,0n,0n,9)*16777216))<<6)>>>0))>>>0)&1073741823)>>>0));
(g=(((Math.imul(g,739982445)>>>0)&1073741823)>>>0));
(g=((g ^(g>>>15))>>>0));
(g=(((Math.imul(g,695872825)>>>0)&1073741823)>>>0));
(g=((g ^(g>>>13))>>>0));
return(((g|1073741824)>>>0)|0);
}
}
}
function _75(a,b,c,d){{return _74(a,b,c,d);
}
}
function _76(aC,bS){{return new _13().$new(aC.Beyond($f($f(bS.homeKm + bS.homeFadeKm)*1000)),bS.laneKm,bS.laneFadeKm,bS.laneShare);
}
}
function _77(a,e){{return _78(a,new _14().$new(e));
}
}
function _78(a,bS){{return _76(_61().Lane(a),bS);
}
}
function _79(bo,bS){{return $f($f(bS.signMinutes*60)*$f(1 + $f($f(1.5 - 1)*_90(bo))));
}
}
function _7a(bo,bq,fM){let $1,$2;{return($2=($1=$f($f(2*$f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo)))))/((bo<0.3333333432674408)?6:((bo<0.75)?5:4))),((bq>$1)?bq:$1)),$f($2 + $f($f(bq - $2)*_90(fM))));
}
}
function _7b(bc,c,aG){{let fN=$dl($round($f(aG.y / 6928.203125)));
let fO=$dl($round(($f(aG.x / 8000)-(Number(fN)*0.5))));
return((fN===c)&&(_6o(fO,fN)===bc));
}
}
function _7c(e){{return(e.get_Item(_e8)*e.DaySeconds);
}
}
function _7d(e){{return(e.get_Item(_eb)*e.DaySeconds);
}
}
function _7e(bo){{return $f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo))));
}
}
function _7f(x,bo){let $1,$2;{let eY=$f(1660 + $f($f(5700 - 1660)*_90($f(bo*bo))));
return($1=$f(eY + 250),$2=_90($f($f(x - $1)/ $f($f(eY - 250)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))));
}
}
function _7g(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _7h(F,cE,bS){let $1,$2,$3;{if(((bS.seasShare<=0)||(bS.seasWideKm<=0))){return 0;
}let eY=$f(bS.seasWideKm*500);
return($1=$f(eY + 4000),$2=_bt(F,cE),$3=_90($f($f($2 - $1)/ $f(eY - $1))),$f($f($3*$3)*$f(3 - $f(2*$3))));
}
}
function _7i(a,e){{let bv=$f($f($storm(a,0n,0n,0n,77)*3.1415927410125732)*2);
return _9m(_eu,_9k(new _1h().$new($f(Math.cos(bv)),$f(Math.sin(bv))),$f(e.get_Item(_ef)*1000)));
}
}
function _7j(aG,bt){let $1,$2,$3,$4;{let eY=($1=bt.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1)))));
return($2=$f(eY + 1500),$3=_7w(aG,bt.from.$copy(),bt.to.$copy()),$4=_90($f($f($3 - $2)/ $f(eY - $2))),$f($f($4*$4)*$f(3 - $f(2*$4))));
}
}
function _7k(a,b,c,d,bS,fM){let $1,$2;{let fP=($1=bS.greatShare,$f($1 + $f($f(bS.seasGreat - $1)*_90(fM))));
let fQ=$f(fP /($2=$f(fP + $f($f(1 - fP)*$f(12 + $f($f(1 - 12)*_90(fM))))),(($2>9.999999974752427E-07)?$2:9.999999974752427E-07)));
let fR=(($storm(a,b,c,d,4)<fQ)?$f(0.800000011920929 + $f(0.20000000298023224*$storm(a,b,c,d,5))):$f($f(0.6499999761581421*$storm(a,b,c,d,5))*$storm(a,b,c,d,5)));
return _90($f(fR*bS.stormDial));
}
}
function _7l(a,b,c,d,H,bS,fG){let $1,$2;{if(!H.together){return _7k(a,b,c,d,bS,H.seas);
}if(_80(a,b,c,d,fG,bS)){return($1=_7k(a,1099511627776n,1099511627776n,d,bS,H.seas),(($1>0.4000000059604645)?$1:0.4000000059604645));
}return($2=_7k(a,b,c,d,bS,H.seas),(($2<0.27000001072883606)?$2:0.27000001072883606));
}
}
function _7m(a,b,c,bw,H,aq){{let fJ=(H.together?1099511627776n:b);
let fK=(H.together?1099511627776n:c);
let en=0;
{let ce=0;
for(;(ce<=4);(ce=(ce + 1|0))){(en=(en +(-Math.log((1 - $storm(a,fJ,fK,$l($l(bw*5n)+ BigInt(ce)),3))))));
$put(aq,ce,en);
}
}
{let ce=0;
for(;(ce<=4);(ce=(ce + 1|0))){$put(aq,ce,((en>0)?($at(aq,ce)/ en):((ce + 1)/ 5)));
}}
}
}
function _7n(bo){{return((bo<0.3333333432674408)?6:((bo<0.75)?5:4));
}
}
function _7o(a,bc,c,d,aw,fM,C,fS){{let R=_9l($f(1 - fM),new _1h().$new($f($f($storm(a,bc,c,d,12)- 0.5)*8000),$f($f($storm(a,bc,c,d,13)- 0.5)*6928.203125)));
let an=_bt(aw,C);
return(((an<fS)&&(_bt(_9m(aw,R),C)<an))?_9o(aw,R):_9m(aw,R));
}
}
function _7p(x,eP,aC){let $1;{return $f(1 -($1=_90($f($f(x - eP)/ $f(aC - eP))),$f($f($1*$1)*$f(3 - $f(2*$1)))));
}
}
function _7q(w,bt,ct){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{if(((bt.storm<=0)||(bt.size<0.7200000286102295))){return;
}let x=_9o(bt.at.$copy(),w).magnitude;
if((x>=29700)){return;
}let eY=($1=bt.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1)))));
let fQ=$f(($2=_90($f($f(bt.size - 0.7200000286102295)/ $f(0.8199999928474426 - 0.7200000286102295))),$f($f($2*$2)*$f(3 - $f(2*$2))))*bt.storm);
(ct.spreadDeck=($3=ct.spreadDeck,$5=$f(fQ*$f(1 -($4=_90($f($f(x - eY)/ $f($f(eY + 1200)- eY))),$f($f($4*$4)*$f(3 - $f(2*$4)))))),(($3>$5)?$3:$5)));
(ct.spreadRain=($6=ct.spreadRain,$9=$f(fQ*$f(1 -($7=$f(eY - 250),$8=_90($f($f(x - $7)/ $f($f(eY + 250)- $7))),$f($f($8*$8)*$f(3 - $f(2*$8)))))),(($6>$9)?$6:$9)));
let dY=_9o(bt.to.$copy(),bt.from.$copy());
let fT=_9m(bt.at.$copy(),((dY.sqrMagnitude>1)?_9k(dY.normalized,10000):_9s()));
(ct.spreadAnvil=($10=ct.spreadAnvil,$15=$f(fQ*($11=_9o(fT,w).magnitude,$12=$f(eY + 1500),$13=$f(eY + 14000),$f(1 -($14=_90($f($f($11 - $12)/ $f($13 - $12))),$f($f($14*$14)*$f(3 - $f(2*$14))))))),(($10>$15)?$10:$15)));
}
}
function _7r(w,P,co,cn,ct){{let cM=$longMax($l(cn - 4n),0n);
let fv=$longMin($l(cn + 4n),BigInt((P.siteNj - 1|0)));
let cL=$longMax($l(co - 4n),0n);
let fw=$longMin($l(co + 4n),BigInt((P.siteNi - 1|0)));
{let bw=cM;
for(;(bw<=fv);(bw=$l(bw + 1n))){{let bv=cL;
for(;(bv<=fw);(bv=$l(bv + 1n))){let m=$at(P.sites,$l($l(bw*BigInt(P.siteNi))+ bv));
_7q(w,m.Own,ct);
_7q(w,m.other,ct);
}
}
}}
}
}
function _7s(w,P){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22;{let co,cn;let k=((P.line !=null)?_6d(w,P):0);
if(P.ruin.on){(k=($1=_5e(w,P.ruin),((k>$1)?k:$1)));
}if(P.home.on){(k=($7=$f(($2=_9o(P.home.disc.at.$copy(),w).magnitude,$3=P.home.disc.size,$4=$f(1660 + $f($f(5700 - 1660)*_90($f($3*$3)))),($5=$f($4 + 250),$6=_90($f($f($2 - $5)/ $f($f($4 - 250)- $5))),$f($f($6*$6)*$f(3 - $f(2*$6)))))*P.home.disc.storm),((k>$7)?k:$7)));
}if(!($10=_6l(w,P,($8={v:null}),($9={v:null})),(co=$8.v),(cn=$9.v),$10)){return k;
}let cM=$longMax($l(cn - 3n),0n);
let fv=$longMin($l(cn + 3n),BigInt((P.siteNj - 1|0)));
let cL=$longMax($l(co - 3n),0n);
let fw=$longMin($l(co + 3n),BigInt((P.siteNi - 1|0)));
{let bw=cM;
for(;(bw<=fv);(bw=$l(bw + 1n))){{let bv=cL;
for(;(bv<=fw);(bv=$l(bv + 1n))){let m=$at(P.sites,$l($l(bw*BigInt(P.siteNi))+ bv));
if((m.storm>0)){(k=($16=$f(($11=_9o(m.at,w).magnitude,$12=m.size,$13=$f(1660 + $f($f(5700 - 1660)*_90($f($12*$12)))),($14=$f($13 + 250),$15=_90($f($f($11 - $14)/ $f($f($13 - 250)- $14))),$f($f($15*$15)*$f(3 - $f(2*$15)))))*m.storm),((k>$16)?k:$16)));
}if((m.other.storm>0)){(k=($22=$f(($17=_9o(m.other.at,w).magnitude,$18=m.other.size,$19=$f(1660 + $f($f(5700 - 1660)*_90($f($18*$18)))),($20=$f($19 + 250),$21=_90($f($f($17 - $20)/ $f($f($19 - 250)- $20))),$f($f($21*$21)*$f(3 - $f(2*$21)))))*m.other.storm),((k>$22)?k:$22)));
}}
}
}}
return k;
}
}
function _7t(a,b,c,bS,fF,fG,fu){let $1,$2,$3,$4,$5;{let aw=_83(a,b,c);
let fM=_7h(aw,fF,bS);
let bq=($1=$f(bS.stormMinutes*60),$f($1 + $f($f(960 - $1)*_90(fM))));
let bZ=((fM<=0)?bS.period:($2=$f(bS.period),$f($2 + $f($f($f(1040 /($3=bS.seasShare,(($3>0.05000000074505806)?$3:0.05000000074505806)))- $2)*_90(fM)))));
let fU=_7u(aw,fG,fM,bS);
return($4=new _18(),($4.ground=aw),($4.seas=fM),($4.kept=$f(_73(_70(aw,fG,bS),bS)*fu.Kept(aw))),($4.over=bq),($4.period=bZ),($4.together=fU),($4.gap=($5=$f(bq + 180),Math.min(Math.max($5,Math.min(($5 +(bS.signMinutes*60)),(0.45*bZ))),bZ))),($4.phase=(fU?0:(Number($ldiv($l($ldiv($l(b - c),3n,true)+ 3n),3n,true))/ 3))),$4);
}
}
function _7u(m,C,fM,bS){{return(((bS.homeShare<1)&&(fM<=0))&&(_bt(m,C)<$f(bS.homeSightKm*1000)));
}
}
function _7v(bo){{return(bo>=0.30000001192092896);
}
}
function _7w(aG,an,cD){{let G=_9o(cD,an);
let H=((G.sqrMagnitude>1)?_90($f(_9i(_9o(aG,an),G)/ G.sqrMagnitude)):0);
return _9o(aG,_9m(an,_9k(G,H))).magnitude;
}
}
function _7x(dJ,aw,dq,C,fI,fV,fu,ax){let $1,$2;{let F=($2=_7y(dJ,aw,dq,C,fI,fV,($1={v:null})),(ax.v=$1.v),$2);
return((dq===0)?F:fu.Keep(aw,F,{get v(){return ax.v;},set v($q){(ax.v=$q);}}));
}
}
function _7y(dJ,aw,dq,C,fI,fV,ax){let $1,$2;{(ax.v=1);
if((dq===0)){return aw;
}let F=_9m(aw,_9k(dJ,dq));
if((fV>=1)){return F;
}(C=_bv(C,aw));
let fW=_9o(aw,C).magnitude;
if((fW>=fI)){return F;
}let R=_9o(F,C);
let eY=R.magnitude;
if((eY>=fW)){return F;
}(ax.v=($1=$f(fW - 3000),$2=_90($f($f(eY - $1)/ $f(fW - $1))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
return _9m(C,_9k(((eY>1)?_9p(R,eY):new _1h().$new((-dJ.y),dJ.x)),fW));
}
}
function _7z(a,b,c,d,aw,fH,dq,C,fI,fV,fu,ax){let $1,$2;{(ax.v=1);
if((dq===0)){return aw;
}return($2=_7x(_82(a,b,c,d,fH),aw,dq,C,fI,fV,fu,($1={v:null})),(ax.v=$1.v),$2);
}
}
function _80(a,bc,c,d,fG,bS){{return _7b(bc,c,_81(a,d,fG,bS));
}
}
function _81(a,d,fG,bS){let $1;{let bv=$f(6.2831854820251465*$storm(a,1099511627776n,1099511627776n,d,10));
let aM=$f($f($f(bS.homeKm + bS.homeFadeKm)*1000)+ 8000);
let au=($1=$f($f(bS.homeSightKm*1000)- 8000),((aM>$1)?aM:$1));
let eY=$f(aM + $f($f(au - aM)*_90($storm(a,1099511627776n,1099511627776n,d,11))));
return _9m(fG,_9k(new _1h().$new($f(Math.sin(bv)),$f(Math.cos(bv))),eY));
}
}
function _82(a,b,c,d,fH){{let bv=$f($f($f($storm(a,b,c,d,8)- 0.5)*2)*0.4363323152065277);
let bc=$f(Math.cos(bv));
let P=$f(Math.sin(bv));
return new _1h().$new($f($f(fH.x*bc)- $f(fH.y*P)),$f($f(fH.x*P)+ $f(fH.y*bc)));
}
}
function _83(a,b,c){{let bc=_6o(b,c);
return new _1h().$new($f($f(((Number(b)+(Number(c)*0.5))*8000))+ $f($f($f($storm(a,bc,c,0n,1)- 0.5)*2)*1200)),$f($f($lf(c)*6928.203125)+ $f($f($f($storm(a,bc,c,0n,2)- 0.5)*2)*1200)));
}
}
function _84(k,fX){{return _9o(new _1h().$new(k.x,k.y),fX).sqrMagnitude;
}
}
function _85(bt,fX,er,aq,cJ,fY,ch,fZ,aF){let $1,$2,$3,$4,$5,$6,$7,$8;{let q=$f($f(($1=bt.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1)))))*1.1200000047683716)*fZ);
let ga=_9o(bt.at,fX).magnitude;
let gb=_8b(bt);
let gc=$f((((ga>=76000)||(gb<=0.15000000596046448))?0:$f($f($f(gb*q)/((ga>q)?ga:q))*($2=((76000 !==60800)?_90($f($f(ga - 76000)/ $f(60800 - 76000))):0),$3=_90($2),$4=$f($f($f($f((-2)*$3)*$3)*$3)+ $f($f(3*$3)*$3)),$f($f(1*$4)+ $f(0*$f(1 - $4))))))*aF);
if((gc<=0)){return;
}let F=ch.v;
{while((((F>0)&&($at(fY,(F - 1|0))<gc)))){(F=(F - 1|0));
}}
if((F>=4)){return;
}(ch.v=($5=(ch.v + 1|0),(($5<4)?$5:4)));
{let o=(ch.v - 1|0);
for(;(o>F);(o=(o - 1|0))){$put(fY,o,$at(fY,(o - 1|0)));
$put(aq,o,$at(aq,(o - 1|0)));
$put(cJ,o,$at(cJ,(o - 1|0)));
}
}
$put(fY,F,gc);
let T=$f(($6=((0.15000000596046448 !==0.6000000238418579)?_90($f($f(gb - 0.15000000596046448)/ $f(0.6000000238418579 - 0.15000000596046448))):0),$7=_90($6),$8=$f($f($f($f((-2)*$7)*$7)*$7)+ $f($f(3*$7)*$7)),$f($f(1*$8)+ $f(0*$f(1 - $8))))*aF);
$put(aq,F,new _1j().$new($f(bt.at.x - er.x),$f(bt.at.y - er.y),q,T));
$put(cJ,F,_87(bt));
}
}
function _86(gd,fX,er,aq,cJ,ge){let $1,$2,$3,$4,$5,$6;{let fY=$made(4,()=>0);
let ch=0;
if((gd.sites !=null)){{let b=0;
for(;(b<($1=Math.imul(gd.siteNi,gd.siteNj),$2=gd.sites.length,(($1<$2)?$1:$2)));(b=(b + 1|0))){_85($at(gd.sites,b).Own,fX,er,aq,cJ,fY,{get v(){return ch;},set v($q){(ch=$q);}},1,1);
_85($at(gd.sites,b).other,fX,er,aq,cJ,fY,{get v(){return ch;},set v($q){(ch=$q);}},1,1);
}
}
}if((ge&&gd.ruin.on)){_85(gd.ruin.disc,fX,er,aq,cJ,fY,{get v(){return ch;},set v($q){(ch=$q);}},1.350000023841858,($3=_9o(gd.ruin.disc.at,fX).magnitude,($4=((13000 !==19000)?_90($f($f($3 - 13000)/ $f(19000 - 13000))):0),$5=_90($4),$6=$f($f($f($f((-2)*$5)*$5)*$5)+ $f($f(3*$5)*$5)),$f($f(1*$6)+ $f(0*$f(1 - $6))))));
}{let o=ch;
for(;(o<4);(o=(o + 1|0))){$put(aq,o,$put(cJ,o,_9x()));
}}
_89(_9o(fX,er),aq,cJ,ch);
return ch;
}
}
function _87(bt){let $1,$2,$3,$4;{return new _1j().$new(($1=bt.towers,$2=bt.storm,(($1>$2)?$1:$2)),bt.storm,_90(($3=$f(2*bt.storm),$4=$f($f(2*bt.towers)- 1),(($3>$4)?$3:$4))),0);
}
}
function _88(k,q,ga){let $1,$2,$3;{return(((ga>=76000)||(k<=0.15000000596046448))?0:$f($f($f(k*q)/((ga>q)?ga:q))*($1=((76000 !==60800)?_90($f($f(ga - 76000)/ $f(60800 - 76000))):0),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))))));
}
}
function _89(fX,bO,cJ,dl){let $1;{{let o=1;
for(;(o<dl);(o=(o + 1|0))){{let c=o;
for(;((c>0)&&(_84($at(bO,c),fX)<_84($at(bO,(c - 1|0)),fX)));(c=(c - 1|0))){($1=[$at(bO,(c - 1|0)),$at(bO,c),$at(cJ,(c - 1|0)),$at(cJ,c)],$put(bO,c,$1[0]),$put(bO,(c - 1|0),$1[1]),$put(cJ,c,$1[2]),$put(cJ,(c - 1|0),$1[3]));
}}
}}
}
}
function _8a(ga){let $1,$2,$3;{return($1=((13000 !==19000)?_90($f($f(ga - 13000)/ $f(19000 - 13000))):0),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))));
}
}
function _8b(bt){let $1,$2;{return($1=bt.storm,$2=((bt.size>=0.30000001192092896)?bt.towers:0),(($1>$2)?$1:$2));
}
}
function _8c(a,N,e,cI){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26;{let aV;let eA=new _1d();
let bk=_6n(N,e);
if(!($2=_8j(a,e,bk,1320,750,($1={v:null})),(aV=$1.v),$2)){return eA;
}(eA.on=true);
(eA.front=aV);
(eA.since=$f((bk - aV.overheadAt)));
let br=eA.since;
let bq=$f($f(2*($3=aV.size,$f(1660 + $f($f(5700 - 1660)*_90($f($3*$3))))))/ 13);
let dJ=_ay(a);
let eH=_bv(_8o(a),cI);
(eA.disc=($4=new _10(),($4.at=_9m(eH,_9k(dJ,$f(13*$f(br - $f(0.5*bq)))))),($4.from=_9o(eH,_9k(dJ,14000))),($4.to=_9m(eH,_9k(dJ,14000))),($4.size=aV.size),($4.key=aV.key),($4.storm=$f(($5=_90($f($f(br -(-660))/ $f((-396.0000305175781)-(-660)))),$f($f($5*$5)*$f(3 - $f(2*$5))))*($6=$f(bq + 660),$7=_90($f($f(br - $6)/ $f($f(bq + 396.0000305175781)- $6))),$f($f($7*$7)*$f(3 - $f(2*$7)))))),($4.cirrus=$f(($8=$f((-1200)- 120),$9=_90($f($f(br - $8)/ $f((-1200)- $8))),$f($f($9*$9)*$f(3 - $f(2*$9))))*($10=$f(bq + 150),$11=_90($f($f(br - $10)/ $f(bq - $10))),$f($f($11*$11)*$f(3 - $f(2*$11)))))),($4.high=$f(($12=$f((-1050)- 120),$13=_90($f($f(br - $12)/ $f((-1050)- $12))),$f($f($13*$13)*$f(3 - $f(2*$13))))*($14=$f(bq + 150),$15=_90($f($f(br - $14)/ $f(bq - $14))),$f($f($15*$15)*$f(3 - $f(2*$15)))))),($4.mid=$f(($16=$f((-600)- 120),$17=_90($f($f(br - $16)/ $f((-600)- $16))),$f($f($17*$17)*$f(3 - $f(2*$17))))*($18=$f(bq + 150),$19=_90($f($f(br - $18)/ $f(bq - $18))),$f($f($19*$19)*$f(3 - $f(2*$19)))))),($4.towers=$f(($20=_90($f($f(br -(-780))/ $f((-420)-(-780)))),$f($f($20*$20)*$f(3 - $f(2*$20))))*($21=$f(bq + 660),$22=_90($f($f(br - $21)/ $f($f(bq + 396.0000305175781)- $21))),$f($f($22*$22)*$f(3 - $f(2*$22)))))),$4));
(eA.disc.flash=($23=aV.size,$f((($23<0.3333333432674408)?$f(0.02500000037252903*((0.20000000298023224 !==0.3333333432674408)?_90($f($f($23 - 0.20000000298023224)/ $f(0.3333333432674408 - 0.20000000298023224))):0)):(($23<0.75)?$f(0.02500000037252903 + $f($f(0.25 - 0.02500000037252903)*_90(((0.3333333432674408 !==0.75)?_90($f($f($23 - 0.3333333432674408)/ $f(0.75 - 0.3333333432674408))):0)))):$f(0.5 + $f($f(1 - 0.5)*_90(((0.75 !==1)?_90($f($f($23 - 0.75)/ $f(1 - 0.75))):0))))))*($24=eA.disc.storm,$26=$f($f(0.30000001192092896*eA.disc.towers)*($25=_90($f($f($23 - 0.550000011920929)/ $f(1 - 0.550000011920929))),$f($f($25*$25)*$f(3 - $f(2*$25))))),(($24>$26)?$24:$26)))));
return eA;
}
}
function _8d(gf,cD){let $1;{let gg=gf.slice().map($copy);
$sorts(gg,((bv,bw)=>{{return((bv[0].crosses !==bw[0].crosses)?$less(bv[0].crosses,bw[0].crosses):$less(bv[0].key,bw[0].key));
}
}));
let gh=[];
let bI=(-15300);
{let b=0;
for(;(b<gg.length);(b=(b + 1|0))){let aV,cz;($1=$at(gg,b),(aV=$1[0]),(cz=$1[1]));
if(((aV.overheadAt<(bI + 19800))||(aV.overheadAt<4500))){continue;
}if((!aV.cold&&gg.some((v)=>((n)=>{{return((((n[1]===cz)&&n[0].cold)&&(n[0].crosses>=aV.crosses))&&(n[0].crosses<(aV.crosses + 4500)));
}
})(v)))){continue;
}if((aV.overheadAt<=cD)){gh.push(aV);
}(bI=aV.overheadAt);
}
}
return gh.slice().map($copy);
}
}
function _8e(e){{return(e.get_Item(_eq)>0);
}
}
function _8f(a,e,bk){{const gi=(F)=>{{return e.WorldAt((F*e.weatherPace));
}
};
let eH=_8o(a);
let O=e.DaysAt(gi(bk),0,eH);
let T=Math.floor(O);
let bi=NaN;
{let o=(-1);
for(;(o<=1);(o=(o + 1|0))){let az=Math.max(((T + o)+ 0.7291666666666666),Math.min(((T + o)+ 0.8958333333333334),O));
if((Number.isNaN(bi)||(Math.abs((az - O))<Math.abs((bi - O))))){(bi=az);
}}
}
return _6n(e.Weather(e.WorldOf(bi,0,eH)),e);
}
}
function _8g(aV,e){let $1;{return(!_4y(e)||((aV.overheadAt + $f($f(2*($1=aV.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1))))))/ 13))<=_6n(e.Weather(_4z(e)),e)));
}
}
function _8h(br,cO,bq,eO){let $1,$2,$3,$4;{return $f(($1=$f((-cO)- 120),$2=_90($f($f(br - $1)/ $f((-cO)- $1))),$f($f($2*$2)*$f(3 - $f(2*$2))))*($3=$f(bq + eO),$4=_90($f($f(br - $3)/ $f(bq - $3))),$f($f($4*$4)*$f(3 - $f(2*$4)))));
}
}
function _8i(gj,a,e,gk,cz,cH,R,dP){let $1,$2,$3;{let dF;gj.next.set(gk,R);
if(((((((R>0)||!($2=gj.was.read(gk,($1={v:null}),0),(dF=$1.v),$2))||(dF<=0))||(cz.depth<0.4000000059604645))||(cH<(-5000)))||(cH>75000))){return;
}let gl=(gj.readTo - $f(240*$f(R / $f(R - dF))));
let aU=($3=new _19(),($3.crosses=gl),($3.depth=cz.depth),($3.cold=dP),($3.size=$f(0.4000000059604645 + $f($f(0.6000000238418579 - 0.4000000059604645)*_90(((0.4000000059604645 !==1)?_90($f($f(cz.depth - 0.4000000059604645)/ $f(1 - 0.4000000059604645))):0))))),($3.key=(939524096|(gk&134217727))),$3);
(aU.overheadAt=_8f(a,e,gl));
gj.crossings.push([aU.$copy(),(gk>>1)]);
}
}
function _8j(a,e,bk,dF,dr,ch){let $1;{(ch.v=new _19());
if(!_8e(e)){return false;
}for(let aV of _8n(a,e,(bk + dF))){{if((((aV.overheadAt>(bk + dF))||((aV.overheadAt + $f($f(2*($1=aV.size,$f(1660 + $f($f(5700 - 1660)*_90($f($1*$1))))))/ 13))<(bk - dr)))||!_8g(aV,e))){continue;
}(ch.v=aV);
return true;
}
}
return false;
}
}
function _8k(a,e){let $1,$2;{let l=new _1a().$new(a,e);
_er;
{let gj;if(($2=_er.read(l,($1={v:null}),null),(gj=$1.v),$2)){return gj;
}if((_er.size>=64)){_er.clear();
}return _er.set(l,new _1c());
}
}
}
function _8l(gj,a,e,cD){let $1,$2,$3,$4,$5;{let eH=_8o(a);
let P=gj.systems;
{for(;(gj.readTo<=cD);(gj.readTo=(gj.readTo + 240))){_au(a,(gj.readTo*e.weatherPace),e,eH,P,1000);
gj.next.clear();
{let b=0;
for(;(b<P.lowCount);(b=(b + 1|0))){let dQ,gm,dM,gn;let cz=$at(P.lows,b);
if(((cz.wobbleWarm===0)&&(cz.wobbleCold===0))){continue;
}let gk=$i($f(cz.wobbleWarm*1000000));
(_ar(cz,_9o(eH,cz.at),P.ahead,P.right,($1={v:null}),($2={v:null}),($3={v:null}),($4={v:null})),(dQ=$1.v),(gm=$2.v),(dM=$3.v),(gn=$4.v));
_8i(gj,a,e,Math.imul(gk,2),cz,dQ,gm,false);
_8i(gj,a,e,(Math.imul(gk,2)+ 1|0),cz,dM,gn,true);
}
}
($5=[gj.next,gj.was],(gj.was=$5[0]),(gj.next=$5[1]));
}
}
}
}
function _8m(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _8n(a,e,bk){{let gj=_8k(a,e);
gj;
{if((bk>gj.knownTo)){let cD=((Math.floor((bk / 3600))+ 1)*3600);
_8l(gj,a,e,((cD + 4500)+ e.DaySeconds));
(gj.fronts=_8d(gj.crossings,cD));
(gj.knownTo=cD);
}
return gj.fronts;
}
}
}
function _8o(a){{return _4b(a).Village;
}
}
function _8p(a,N){let $1,$2,$3,$4,$5;{let go=(N / 3600);
let fH=_ay(a);
let gp=$f($f($f($f($f(Math.atan2(fH.y,fH.x))*57.295780181884766)+($1=_5o(a,5000),$f((-40)+ $f($f(40 -(-40))*_90($1)))))+ $f(18*($2=_5o(a,5001),$f(Math.sin((6.283185307179586*((go / 10)+ $2)))))))+ $f(4*($3=_5o(a,5002),$f(Math.sin((6.283185307179586*((go / 2.700000047683716)+ $3)))))));
let eY=$f(gp*0.01745329238474369);
let gq=$f(1.2000000476837158 + $f(0.10000000149011612*($4=_5o(a,5003),$f(Math.sin((6.283185307179586*((go / 6.5)+ $4)))))));
let gr=$f(100 + $f(10*($5=_5o(a,5004),$f(Math.sin((6.283185307179586*((go / 7.300000190734863)+ $5)))))));
return [new _1h().$new($f(Math.cos(eY)),$f(Math.sin(eY))),gq,gr];
}
}
function _8q(a,N,eS){{let ad=_8p(a,N).slice();
if((eS !==1)){(ad[1]=$f(ad[1]*eS));
}return ad;
}
}
function _8r(go,bZ,bK){{return $f(Math.sin((6.283185307179586*((go / bZ)+ bK))));
}
}
function _8s(aK,a,N,eS){aK=$copy(aK);let $1;{let dW,gq,gr;($1=_8q(a,N,eS),(dW=$1[0]),(gq=$1[1]),(gr=$1[2]));
(aK.swellToward=dW);
(aK.swellHeight=gq);
(aK.swellLength=gr);
return aK.$copy();
}
}
function _8t(a,L,K,e,gd){let $1,$2,$3,$4,$5,$6;{let ce=_aa(a,L,K,e,0,15,gd);
let aK=_b7(_5j(),ce.wind,ce.local,ce.still,a,ce.weather,e);
return($1=new _1g(),($1.toward=aK.windToward.normalized),($1.speed=((aK.windStrength>=1)?_5k(_dz,aK.windStrength):($2=$f($at(_dz,0)*$f(1 - _90(aK.still))),$3=$at(_dz,1),$5=($4=aK.windStrength,((0>$4)?0:$4)),$f($2 + $f($f($3 - $2)*_90($5)))))),($1.gusts=aK.gusts),($1.storm=ce.storm),($1.rain=($6=ce.local,$f(_90($f($f($6.storm - 0.3499999940395355)*2.5))*$f(0.5 + $f($f(1 - 0.5)*_90($6.size)))))),$1);
}
}
function _8u(dG){let $1,$2,$3,$4;{let dI=$f((-84)+ $f($f(56 -(-84))*_90(($1=((2.200000047683716 !==6.5)?_90($f($f(dG - 2.200000047683716)/ $f(6.5 - 2.200000047683716))):0),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))))));
return((dG<=16)?dI:($4=$f(dI - $f($f(dG - 16)*0.75)),((24>$4)?24:$4)));
}
}
function _8v(a,L,K,e,gd,aq,cJ){{let N=e.Weather(K);
_au(a,N,e,L,gd,90000);
_6v(a,N,e,L,90000,gd,0);
return _86(gd,L,_9s(),aq,cJ,false);
}
}
function _8w(a,L,K,e,gd){{return _8t(a,L,(K +(1*e.DaySeconds)),e,gd);
}
}
function _8x(aV){{return Math.abs(aV);
}
}
function _8y(aI,g){{return $f(Math.atan2(aI,g));
}
}
function _8z(Q,gs,gt){{if((Q<gs)){(Q=gs);
}else{if((Q>gt)){(Q=gt);
}}return Q;
}
}
function _90(Q){{if((Q<0)){return 0;
}if((Q>1)){return 1;
}return Q;
}
}
function _91(aV){{return $f(Math.cos(aV));
}
}
function _92(gu){{return $f(Math.exp(gu));
}
}
function _93(aV){{return $f(Math.floor(aV));
}
}
function _94(aV){{return $i(Math.floor(aV));
}
}
function _95(bv,bw,Q){{return((bv !==bw)?_90($f($f(Q - bv)/ $f(bw - bv))):0);
}
}
function _96(bv,bw,H){{return $f(bv + $f($f(bw - bv)*_90(H)));
}
}
function _97(aV){{return $f(Math.log(aV));
}
}
function _98(bv,bw){{return((bv>bw)?bv:bw);
}
}
function _99(bv,bw){{return((bv>bw)?bv:bw);
}
}
function _9a(bv,bw){{return((bv<bw)?bv:bw);
}
}
function _9b(bv,bw){{return((bv<bw)?bv:bw);
}
}
function _9c(aV,aG){{return $f(Math.pow(aV,aG));
}
}
function _9d(H,gr){{return _8z($f(H - $f($f(Math.floor($f(H / gr)))*gr)),0,gr);
}
}
function _9e(aV){{return $i($round(aV));
}
}
function _9f(aV){{return $f(Math.sin(aV));
}
}
function _9g(an,cD,H){{(H=_90(H));
(H=$f($f($f($f((-2)*H)*H)*H)+ $f($f(3*H)*H)));
return $f($f(cD*H)+ $f(an*$f(1 - H)));
}
}
function _9h(aV){{return $f(Math.sqrt(aV));
}
}
function _9i(gv,gw){{return $f($f(gv.x*gw.x)+ $f(gv.y*gw.y));
}
}
function _9j(bv,bw,H){{(H=_90(H));
return new _1h().$new($f(bv.x + $f($f(bw.x - bv.x)*H)),$f(bv.y + $f($f(bw.y - bv.y)*H)));
}
}
function _9k(bv,x){{return new _1h().$new($f(bv.x*x),$f(bv.y*x));
}
}
function _9l(x,bv){{return new _1h().$new($f(bv.x*x),$f(bv.y*x));
}
}
function _9m(bv,bw){{return new _1h().$new($f(bv.x + bw.x),$f(bv.y + bw.y));
}
}
function _9n(bv){{return new _1h().$new((-bv.x),(-bv.y));
}
}
function _9o(bv,bw){{return new _1h().$new($f(bv.x - bw.x),$f(bv.y - bw.y));
}
}
function _9p(bv,x){{return new _1h().$new($f(bv.x / x),$f(bv.y / x));
}
}
function _9q(){{return new _1h().$new(1,0);
}
}
function _9r(){{return new _1h().$new(0,1);
}
}
function _9s(){{return new _1h().$new(0,0);
}
}
function _9t(gx){{return $f(Math.sqrt($f($f($f(gx.x*gx.x)+ $f(gx.y*gx.y))+ $f(gx.z*gx.z))));
}
}
function _9u(Q){{let aH=_9t(Q);
return((aH>9.999999747378752E-06)?_9v(Q,aH):_9w());
}
}
function _9v(bv,x){{return new _1i().$new_Single_Single_Single($f(bv.x / x),$f(bv.y / x),$f(bv.z / x));
}
}
function _9w(){{return new _1i().$new_Single_Single_Single(0,0,0);
}
}
function _9x(){{return new _1j().$new(0,0,0,0);
}
}
function _9y(gy,gz){let $1;{if((gz<=$at(_ew,0))){return $at(gy,0);
}{let b=1;
for(;(b<_ew.length);(b=(b + 1|0))){if((gz<=$at(_ew,b))){return($1=$at(gy,(b - 1|0)),$f($1 + $f($f($at(gy,b)- $1)*_90($f($f(gz - $at(_ew,(b - 1|0)))/ $f($at(_ew,b)- $at(_ew,(b - 1|0))))))));
}}}
return $at(gy,(_ew.length - 1|0));
}
}
function _9z(aI){{let x=$f($f(56100 - aI)/ 1000);
return $f(0.5*$f(_9y(_ex,x)+ _9y(_ey,x)));
}
}
function _a0(aT){let $1;{let eg=_8z($f(aT - $f($f(Math.floor($f(aT / 24)))*24)),0,24);
if(((eg>=5)&&(eg<=14))){return(-$f(Math.cos($f($f(3.1415927410125732*$f(eg - 5))/ 9))));
}let gA=15;
return $f(Math.cos($f($f(3.1415927410125732*($1=$f(eg - 14),_8z($f($1 - $f($f(Math.floor($f($1 / 24)))*24)),0,24)))/ gA)));
}
}
function _a1(aI,aw,ej,fl){let $1,$2;{let x=$f($f(56100 - aI)/ 1000);
let es=$f(0.5*$f(_9y(_ex,x)- _9y(_ey,x)));
let M=$f($f(Math.sin($f($f(90 - Math.abs($f(($1=$f($f(56100 - aI)/ 1000),(($1<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($1 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($1 - _ev)/ $f(120 - _ev)))))))- fl)))*0.01745329238474369)))/ $f(Math.sin($f($f(90 - Math.abs($f(($2=$f($f(56100 - aI)/ 1000),(($2<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($2 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($2 - _ev)/ $f(120 - _ev)))))))- 0)))*0.01745329238474369))));
return $f($f($f(es*M)*$f(1 - $f(0.5*_90(ej))))*((aw===1)?2:((aw===2)?2.200000047683716:1)));
}
}
function _a2(g){{return($round(($f($f(24*_by(_eu.x,g))/ 240000)*3600))/ 86400);
}
}
function _a3(aI){{return $f($f(56100 - aI)/ 1000);
}
}
function _a4(aw){{return((aw===1)?2:((aw===2)?2.200000047683716:1));
}
}
function _a5(g){{return $f($f(24*_by(_eu.x,g))/ 240000);
}
}
function _a6(aI){{let x=$f($f(56100 - aI)/ 1000);
return((x<=_ev)?$f(60 + $f($f(15 - 60)*_90($f(x / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f(x - _ev)/ $f(120 - _ev))))));
}
}
function _a7(aI){let $1;{return($1=_9y(_ez,$f($f(56100 - aI)/ 1000)),(((-1.7999999523162842)>$1)?(-1.7999999523162842):$1));
}
}
function _a8(aI,fl){let $1;{return $f(90 - Math.abs($f(($1=$f($f(56100 - aI)/ 1000),(($1<=_ev)?$f(60 + $f($f(15 - 60)*_90($f($1 / _ev)))):$f(15 + $f($f(0 - 15)*_90($f($f($1 - _ev)/ $f(120 - _ev)))))))- fl)));
}
}
function _a9(){{return 56100;
}
}
function _aa(a,L,K,e,f,fj,P){let $1,$2,$3,$4;{let eD,eq;let N=e.Weather(K);
_as(a,N,e,L,P,1000,f);
let dv=_9k(_ay(a),8);
let ct=_ae(a,L,new _1h().$new($f((dv.x*N)),$f((dv.y*N))),P);
let i=($3=_b4(a,L,P,($1={v:null}),($2={v:null})),(eD=$1.v),(eq=$2.v),$3);
let bn=e.HourAt_Double_Single_Vector2(K,f,L);
let gB=_4e(a,L,bn,e,ct.overcast);
let aY=_4f(i,_53(ct.storm,L,P.ruin),gB,eD);
let gC=_34(a,L,N,e,f);
return($4=new _1k(),($4.world=K),($4.weather=N),($4.hour=bn),($4.sunHeight=_5y(bn,fj).y),($4.strength=_b8(aY,ct,eD)),($4.seaStrength=_b9(aY,ct,eD)),($4.storm=ct.storm),($4.wind=aY),($4.own=i),($4.ownStrength=_b8(i,ct,eD)),($4.breeze=gB),($4.calm=eq),($4.still=eD),($4.fog=gC.fog),($4.see=_3o(gC,e)),($4.local=ct),$4);
}
}
function _ab(bd,e){{return((bd -(e.startHour / 24))*e.DaySeconds);
}
}
function _ac(a,aq,cz,gD,eT,d,gE){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((cz.depth<=0.0010000000474974513)||(_9o(cz.at,aq.around).sqrMagnitude>($1=$f(aq.radius + 95000),$f($1*$1))))){return;
}if((aq.lowCount>=aq.lows.length)){(aq.leftOut=(aq.leftOut + 1|0));
return;
}
$put(aq.lows,($2=aq.lowCount,(aq.lowCount=($2 + 1|0)),$2),cz);
let av=aq.ahead;
let gF=aq.right;
let bc=2.181661605834961;
let fq=_9m(_9k(av,$f(Math.cos(bc))),_9k(gF,$f(Math.sin(bc))));
let fr=_9o(_9k(av,$f(Math.sin(bc))),_9k(gF,$f(Math.cos(bc))));
{let o=0;
for(;(o<3);(o=(o + 1|0))){let gG=((Math.imul(eT,3)+ o|0)+ 1000|0);
let bZ=($3=_5l(a,((o<2)?(Math.imul(eT,3)+ 1000|0):gG),0,30),$f(1800 + $f($f(2400 - 1800)*_90($3))));
let gH=((o===1)?$f(_5l(a,(Math.imul(eT,3)+ 1000|0),0,31)+ 0.5):_5l(a,gG,0,31));
let H=(gD + $f(gH*bZ));
let gI=$dl(Math.floor((H / bZ)));
let cJ=$f($f((H - $f($lf(gI)*bZ)))/ bZ);
let gJ=(Number(BigInt.asIntN(32,(gI&2147483647n)))^ Math.imul(d,131));
let F=new _1h();
let gK=false;
if((o<2)){let P=$f(((o===0)?0.30000001192092896:0.6200000047683716)+ $f($f(_5l(a,gG,gJ,32)- 0.5)*0.1599999964237213));
(F=_9m(_9m(cz.at,_9k(fq,$f(P*70000))),_9k(fr,2500)));
(F=_9o(F,_9k(fr,$f($f(cz.bendCold*P)*P))));
let gL=(gD -(H - $f($lf(gI)*bZ)));
let cP=(((eT>=0)&&(gL<gE))&&((gL + bZ)>0));
(gK=(!cP&&(_5l(a,gG,gJ,33)<0)));
}
else{let bv=$f(($4=_5l(a,gG,gJ,32),$f(70 + $f($f(110 - 70)*_90($4))))*0.01745329238474369);
let eY=$f(($5=_5l(a,gG,gJ,34),$f(0.3499999940395355 + $f($f(0.6000000238418579 - 0.3499999940395355)*_90($5))))*70000);
(gK=false);
(F=_9m(cz.at,_9k(_9m(_9k(av,$f(Math.cos(bv))),_9k(gF,$f(Math.sin(bv)))),eY)));
if((eT<0)){let aK=0.9599310755729675;
(F=_9m(_9m(cz.at,_9k(_9m(_9k(av,$f(Math.cos(aK))),_9k(gF,$f(Math.sin(aK)))),45000)),_9k(_9o(_9k(av,$f(Math.sin(aK))),_9k(gF,$f(Math.cos(aK)))),16000)));
(gK=true);
(cJ=$f($f((gD / bZ))+ 0.2199999988079071));
if((cJ>=1)){continue;
}}
}
if((aq.cellCount<aq.cells.length)){let gM=_aq(F,($6=_5l(a,gG,gJ,35),$f(8000 + $f($f(12000 - 8000)*_90($6)))),cJ,gK,($7=_5l(a,gG,gJ,36),$f(0.44999998807907104 + $f($f(0.6499999761581421 - 0.44999998807907104)*_90($7)))));
(gM.intensity=$f(gM.intensity*cz.depth));
(gM.key=(268435456|((Math.imul(gG,92821)^ Math.imul(gJ,68917))&268435455)));
(gM.storm=$f(gM.storm*_90($f(cz.depth*1.5))));
$put(aq.cells,($8=aq.cellCount,(aq.cellCount=($8 + 1|0)),$8),gM.$copy());
}
else{(aq.leftOut=(aq.leftOut + 1|0));
}}
}
if((aq.line !=null)){_68(a,cz,eT,d,fq,fr,aq);
}}
}
function _ad(a,aq,gD,e,cP,eT,bv,bc,gN,gO,gP,gQ,gR,br,aJ,gS,C,gT,gU){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35;{let bZ=$f(9000*($1=_5l(a,eT,0,1),$f(0.8500000238418579 + $f($f(1.149999976158142 - 0.8500000238418579)*_90($1)))));
let H=(gD + $f(_5l(a,eT,0,2)*bZ));
let eU=$dl(Math.floor((H / bZ)));
let cJ=$f($f((H - $f($lf(eU)*bZ)))/ bZ);
let d=Number(BigInt.asIntN(32,(eU&2147483647n)));
let gV=(((bv + 0.5)+(((_5l(a,eT,d,3)- 0.5)*2)*gP))*gN);
let gW=(((bc + 0.5)+(((_5l(a,eT,d,4)- 0.5)*2)*0.5))*gO);
let F=_9m(_9m(_9k(br,$f((gV - gQ))),_9k(aJ,$f((gW - gR)))),gS);
let bl=($2=F.x,(C?$f(1 -($3=$f($f(Math.abs($f($2 - gT))- 100000)/ 20000),$4=_90($3),$5=$f($f($f($f((-2)*$4)*$4)*$4)+ $f($f(3*$4)*$4)),$f($f(1*$5)+ $f(0*$f(1 - $5))))):$f(1 -($7=($6=_by(gT,$2),Math.abs($6)),$f(1 -($8=$f($f($7 - 100000)/ 20000),$9=_90($8),$10=$f($f($f($f((-2)*$9)*$9)*$9)+ $f($f(3*$9)*$9)),$f($f(1*$10)+ $f(0*$f(1 - $10)))))))));
let cA=(gD -(H -(Number(eU)*bZ)));
if((((bl>0)&&(_5l(a,eT,d,5)>=0.20000000298023224))&&!_30(_9m(F,gU),aq.ahead,gD,cA,(cA + bZ),95000,e))){let dL=$f($f($f(($11=$f(cJ / 0.25),$12=_90($11),$13=$f($f($f($f((-2)*$12)*$12)*$12)+ $f($f(3*$12)*$12)),$f($f(1*$13)+ $f(0*$f(1 - $13))))*$f(1 -($14=$f($f(cJ - 0.75)/ 0.25),$15=_90($14),$16=$f($f($f($f((-2)*$15)*$15)*$15)+ $f($f(3*$15)*$15)),$f($f(1*$16)+ $f(0*$f(1 - $16))))))*($17=_5l(a,eT,d,6),$f(0.6499999761581421 + $f($f(1 - 0.6499999761581421)*_90($17)))))*bl);
_ac(a,aq,($18=new _1o(),($18.at=_9m(F,gU)),($18.depth=dL),($18.wobbleWarm=$f(_5l(a,eT,d,9)*100)),($18.wobbleCold=$f(_5l(a,eT,d,10)*100)),($18.bendWarm=($19=_5l(a,eT,d,7),$f(2000 + $f($f(9000 - 2000)*_90($19))))),($18.bendCold=($20=_5l(a,eT,d,8),$f(2000 + $f($f(9000 - 2000)*_90($20))))),$18),gD,eT,d,cP);
}
let gX=$f(9000*($21=_5l(a,eT,0,20),$f(1.2000000476837158 + $f($f(1.600000023841858 - 1.2000000476837158)*_90($21)))));
let gY=(gD + $f(_5l(a,eT,0,21)*gX));
let gZ=$dl(Math.floor((gY / gX)));
let ha=$f($f((gY - $f($lf(gZ)*gX)))/ gX);
let hb=Number(BigInt.asIntN(32,(gZ&2147483647n)));
let hc=(((bv + 0.25)+((_5l(a,eT,hb,22)- 0.5)*0.3))*gN);
let hd=(((bc + 1)+((_5l(a,eT,hb,23)- 0.5)*0.3))*gO);
let he=_9m(_9m(_9k(br,$f((hc - gQ))),_9k(aJ,$f((hd - gR)))),gS);
let hf=($22=he.x,(C?$f(1 -($23=$f($f(Math.abs($f($22 - gT))- 100000)/ 20000),$24=_90($23),$25=$f($f($f($f((-2)*$24)*$24)*$24)+ $f($f(3*$24)*$24)),$f($f(1*$25)+ $f(0*$f(1 - $25))))):$f(1 -($27=($26=_by(gT,$22),Math.abs($26)),$f(1 -($28=$f($f($27 - 100000)/ 20000),$29=_90($28),$30=$f($f($f($f((-2)*$29)*$29)*$29)+ $f($f(3*$29)*$29)),$f($f(1*$30)+ $f(0*$f(1 - $30)))))))));
if((hf<=0)){return;
}let eS=$f($f($f(Math.sin($f(ha*3.1415927410125732)))*($31=_5l(a,eT,hb,24),$f(0.6000000238418579 + $f($f(1 - 0.6000000238418579)*_90($31)))))*hf);
let q=($32=_5l(a,eT,hb,25),$f(50000 + $f($f(70000 - 50000)*_90($32))));
let eI=($33=new _1m(),($33.at=_9m(he,gU)),($33.strength=eS),($33.radius=q),$33);
if((_9o(eI.at,aq.around).sqrMagnitude>=($34=$f(aq.radius + $f(2*eI.radius)),$f($34*$34)))){return;
}if((aq.highCount<aq.highs.length)){$put(aq.highs,($35=aq.highCount,(aq.highCount=($35 + 1|0)),$35),eI);
}else{(aq.leftOut=(aq.leftOut + 1|0));
}}
}
function _ae(a,w,dY,P){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35,$36,$37,$38,$39,$40,$41,$42,$43,$44,$45,$46,$47,$48,$49,$50,$51,$52,$53,$54,$55,$56,$57,$58,$59,$60,$61,$62,$63,$64,$65,$66,$67,$68,$69,$70,$71,$72,$73,$74,$75,$76,$77,$78,$79,$80,$81,$82,$83,$84,$85,$86,$87,$88,$89,$90,$91,$92,$93,$94,$95,$96,$97,$98,$99;{let hg;if(($1=P.background,($1 !=null&&((hg=$1),true)))){return _am(hg,w,P);
}let aG=_9p(_9o(w,dY),120000);
let hh=$f($f(0.6499999761581421*_ap(aG.x,aG.y,4,a))+ $f(0.3499999940395355*_ap(aG.x,aG.y,8,(a + 1|0))));
let cw=_90($f($f(hh - 0.05000000074505806)*1.600000023841858));
let cx=$f(_90($f($f(hh - 0.44999998807907104)*3))*0.6000000238418579);
{let b=0;
for(;(b<P.highCount);(b=(b + 1|0))){let eg=$at(P.highs,b);
let hi=_9o(w,eg.at).sqrMagnitude;
if((hi>=$f(eg.radius*eg.radius))){continue;
}let eY=$f($f(Math.sqrt(hi))/ eg.radius);
let hj=$f(eg.strength*($2=$f(eY / 0.699999988079071),(($2>=1)?0:$f($f(1 - $f($2*$2))*$f(1 - $f($2*$2))))));
(cw=$f(cw*$f(1 - $f(0.550000011920929*hj))));
(cx=$f(cx*$f(1 - hj)));
let hk=$f($f(eg.strength*($3=_90($f($f(eY - 0.44999998807907104)/ $f(0.75 - 0.44999998807907104))),$f($f($3*$3)*$f(3 - $f(2*$3)))))*($4=_90($f($f(eY - 1)/ $f(0.800000011920929 - 1))),$f($f($4*$4)*$f(3 - $f(2*$4)))));
(cx=($6=$f($f(hk*0.550000011920929)*($5=_90($f($f(cw - 0.3499999940395355)/ $f(0.6000000238418579 - 0.3499999940395355))),$f($f($5*$5)*$f(3 - $f(2*$5))))),((cx>$6)?cx:$6)));
}
}
let hl=_2z(w,P.weatherTime,P.pace);
if((hl>0)){(cw=($7=_8z(cw,0.4000000059604645,0.47999998927116394),$f(cw + $f($f($7 - cw)*_90(hl)))));
(cx=$f(cx + $f($f(((cx<0.07999999821186066)?cx:0.07999999821186066)- cx)*_90(hl))));
}
let ct=new _1n();
let hm=1;
let hn=((P.pace.get_Item(_d8)>0)?1:0);
let av=P.ahead;
let gF=P.right;
{let b=0;
for(;(b<P.lowCount);(b=(b + 1|0))){let ho,hp,fo,fp;let cz=$at(P.lows,b);
let cK=_9o(w,cz.at);
let hi=cK.sqrMagnitude;
if((hi>9025000448)){continue;
}let eY=$f($f(Math.sqrt(hi))*0.0010000000474974513);
(_al(cz,cK,av,gF,($8={v:null}),($9={v:null}),($10={v:null}),($11={v:null})),(ho=$8.v),(hp=$9.v),(fo=$10.v),(fp=$11.v));
let dL=cz.depth;
let g=$f(hp*0.0010000000474974513);
let aI=$f(fp*0.0010000000474974513);
let br=$f(ho*0.0010000000474974513);
let aJ=$f(fo*0.0010000000474974513);
let hq=(((br>(-15))&&(br<70))?$f($f(dL*($12=_90($f($f(br -(-15))/ $f(0 -(-15)))),$f($f($12*$12)*$f(3 - $f(2*$12)))))*($13=_90($f($f(br - 70)/ $f(50 - 70))),$f($f($13*$13)*$f(3 - $f(2*$13))))):0);
let hr=(((aJ>(-10))&&(aJ<70))?$f($f(dL*($14=_90($f($f(aJ -(-10))/ $f(0 -(-10)))),$f($f($14*$14)*$f(3 - $f(2*$14)))))*($15=_90($f($f(aJ - 70)/ $f(50 - 70))),$f($f($15*$15)*$f(3 - $f(2*$15))))):0);
if((((hq>0)&&(g<28))&&(g>(-2)))){(ct.cirrus=($16=ct.cirrus,$19=$f(hq*$f(($17=_90($f($f(g - 22)/ $f(16 - 22))),$f($f($17*$17)*$f(3 - $f(2*$17))))*($18=_90($f($f(g - 0)/ $f(4 - 0))),$f($f($18*$18)*$f(3 - $f(2*$18)))))),(($16>$19)?$16:$19)));
(ct.high=($20=ct.high,$23=$f(hq*$f(($21=_90($f($f(g - 14)/ $f(10 - 14))),$f($f($21*$21)*$f(3 - $f(2*$21))))*($22=_90($f($f(g -(-2))/ $f(0.5 -(-2)))),$f($f($22*$22)*$f(3 - $f(2*$22)))))),(($20>$23)?$20:$23)));
if((g<9)){(ct.mid=($24=ct.mid,$27=$f(hq*$f(($25=_90($f($f(g - 9)/ $f(6 - 9))),$f($f($25*$25)*$f(3 - $f(2*$25))))*($26=_90($f($f(g -(-2))/ $f((-0.5)-(-2)))),$f($f($26*$26)*$f(3 - $f(2*$26)))))),(($24>$27)?$24:$27)));
(ct.rainSheet=($28=ct.rainSheet,$31=$f(hq*$f(($29=_90($f($f(g - 3.5)/ $f(1.5 - 3.5))),$f($f($29*$29)*$f(3 - $f(2*$29))))*($30=_90($f($f(g -(-2))/ $f((-0.5)-(-2)))),$f($f($30*$30)*$f(3 - $f(2*$30)))))),(($28>$31)?$28:$31)));
}
(ct.humidity=($32=ct.humidity,$35=$f($f(hq*$f(($33=_90($f($f(g - 10)/ $f(3 - 10))),$f($f($33*$33)*$f(3 - $f(2*$33))))*($34=_90($f($f(g -(-2))/ $f((-0.5)-(-2)))),$f($f($34*$34)*$f(3 - $f(2*$34))))))*0.75),(($32>$35)?$32:$35)));
if((g>5)){(hm=($38=$f(1 - $f($f(hq*$f(($36=_90($f($f(g - 28)/ $f(20 - 28))),$f($f($36*$36)*$f(3 - $f(2*$36))))*($37=_90($f($f(g - 5)/ $f(10 - 5))),$f($f($37*$37)*$f(3 - $f(2*$37))))))*0.550000011920929)),((hm<$38)?hm:$38)));
}}
if(((((g<0)&&(aI>0))&&(br>(-5)))&&(eY<80))){let hs=$f($f($f($f(dL*($39=_90($f($f(eY - 80)/ $f(60 - 80))),$f($f($39*$39)*$f(3 - $f(2*$39)))))*($40=_90($f($f(g - 0)/ $f((-1.5)- 0))),$f($f($40*$40)*$f(3 - $f(2*$40)))))*($41=_90($f($f(aI - 0)/ $f(1.5 - 0))),$f($f($41*$41)*$f(3 - $f(2*$41)))))*($42=_90($f($f(br -(-5))/ $f(5 -(-5)))),$f($f($42*$42)*$f(3 - $f(2*$42)))));
(ct.humidity=($43=ct.humidity,$44=$f(hs*0.8799999952316284),(($43>$44)?$43:$44)));
(ct.overcast=($45=ct.overcast,$46=$f(hs*0.6000000238418579),(($45>$46)?$45:$46)));
(ct.stratus=($47=ct.stratus,$49=$f($f(hs*0.699999988079071)*($48=_90($f($f(aI - 1)/ $f(6 - 1))),$f($f($48*$48)*$f(3 - $f(2*$48))))),(($47>$49)?$47:$49)));
}
(ct.gusty=($50=ct.gusty,$58=($51=$f(_3s(hr,aI).up*hn),$57=($56=_90($f($f($f($f($f($f(dL*($52=_90($f($f(aJ -(-10))/ $f(0 -(-10)))),$f($f($52*$52)*$f(3 - $f(2*$52)))))*($53=_90($f($f(aJ - 85)/ $f(65 - 85))),$f($f($53*$53)*$f(3 - $f(2*$53)))))*($54=_90($f($f(aI - 0.5)/ $f((-0.5)- 0.5))),$f($f($54*$54)*$f(3 - $f(2*$54)))))*($55=_90($f($f(aI -(-36))/ $f((-30)-(-36)))),$f($f($55*$55)*$f(3 - $f(2*$55)))))- 0.20000000298023224)/ $f(0.550000011920929 - 0.20000000298023224))),$f($f($56*$56)*$f(3 - $f(2*$56)))),(($51>$57)?$51:$57)),(($50>$58)?$50:$58)));
let dU=0;
if((((hr>0)&&(aI<5))&&(aI>(-40)))){let fn=$f(hr*$f(($59=_90($f($f(aI - 5)/ $f(2 - 5))),$f($f($59*$59)*$f(3 - $f(2*$59))))*($60=_90($f($f(aI -(-2))/ $f((-0.5)-(-2)))),$f($f($60*$60)*$f(3 - $f(2*$60))))));
if((P.line==null)){(ct.humidity=($61=ct.humidity,$62=$f(fn*0.9200000166893005),(($61>$62)?$61:$62)));
(ct.tops=($63=ct.tops,$64=$f(fn*0.30000001192092896),(($63>$64)?$63:$64)));
}
(dU=$f(hr*$f(($65=_90($f($f(aI -(-1))/ $f((-3)-(-1)))),$f($f($65*$65)*$f(3 - $f(2*$65))))*($66=_90($f($f(aI -(-40))/ $f((-25)-(-40)))),$f($f($66*$66)*$f(3 - $f(2*$66)))))));
(hm=($67=$f(1 - $f(dU*0.8500000238418579)),((hm<$67)?hm:$67)));
}
if((eY<40)){let ht=$f(dL*$f(1 - dU));
(ct.humidity=($68=ct.humidity,$70=$f($f(ht*($69=_90($f($f(eY - 40)/ $f(15 - 40))),$f($f($69*$69)*$f(3 - $f(2*$69)))))*0.8199999928474426),(($68>$70)?$68:$70)));
(ct.overcast=($71=ct.overcast,$73=$f($f(ht*($72=_90($f($f(eY - 30)/ $f(12 - 30))),$f($f($72*$72)*$f(3 - $f(2*$72)))))*0.5),(($71>$73)?$71:$73)));
if((eY<16)){(ct.rainSheet=($74=ct.rainSheet,$76=$f($f(ht*($75=_90($f($f(eY - 7)/ $f(4 - 7))),$f($f($75*$75)*$f(3 - $f(2*$75)))))*0.8500000238418579),(($74>$76)?$74:$76)));
(ct.mid=($77=ct.mid,$79=$f($f(ht*($78=_90($f($f(eY - 12)/ $f(6 - 12))),$f($f($78*$78)*$f(3 - $f(2*$78)))))*0.8999999761581421),(($77>$79)?$77:$79)));
(ct.high=($80=ct.high,$82=$f($f(ht*($81=_90($f($f(eY - 16)/ $f(8 - 16))),$f($f($81*$81)*$f(3 - $f(2*$81)))))*0.800000011920929),(($80>$82)?$80:$82)));
}
}
}
}
(ct.humidity=($84=($83=$f(0.30000001192092896 + $f(0.699999988079071*hm)),((cw<$83)?cw:$83)),$85=ct.humidity,(($84>$85)?$84:$85)));
(ct.overcast=($86=$f(cx*hm),$87=ct.overcast,(($86>$87)?$86:$87)));
_5q(w,P,ct);
let cu=0;
let cv=0;
{let b=0;
for(;(b<P.cellCount);(b=(b + 1|0))){let bc=$at(P.cells,b);
if((bc.intensity<=0)){continue;
}let hu=_9o(w,bc.at).sqrMagnitude;
if((hu>=($88=$f(1.2999999523162842*bc.radius),$f($88*$88)))){continue;
}let eY=$f($f(Math.sqrt(hu))/ bc.radius);
let aV=((eY>=1)?0:$f($f(1 - $f(eY*eY))*$f(1 - $f(eY*eY))));
let hj=($89=$f(eY / 0.800000011920929),(($89>=1)?0:$f($f(1 - $f($89*$89))*$f(1 - $f($89*$89)))));
(ct.humidity=($90=ct.humidity,$91=_90($f(ct.humidity + $f(bc.intensity*aV))),(($90>$91)?$90:$91)));
(ct.tops=($92=ct.tops,$94=$f($f(bc.intensity*0.8999999761581421)*($93=$f(eY / 0.44999998807907104),(($93>=1)?0:$f($f(1 - $f($93*$93))*$f(1 - $f($93*$93)))))),(($92>$94)?$92:$94)));
(ct.storm=($95=ct.storm,$96=$f($f(bc.storm*bc.intensity)*hj),(($95>$96)?$95:$96)));
(cu=$f(cu + $f($f(bc.storm*bc.intensity)*hj)));
(cv=$f(cv + $f($f($f(bc.storm*bc.intensity)*hj)*0.75)));
(ct.overcast=($97=ct.overcast,$99=$f($f($f(bc.storm*bc.intensity)*($98=$f(eY / 1.2999999523162842),(($98>=1)?0:$f($f(1 - $f($98*$98))*$f(1 - $f($98*$98))))))*0.699999988079071),(($97>$99)?$97:$99)));
}
}
_6f(w,P,ct,{get v(){return cu;},set v($q){(cu=$q);}},{get v(){return cv;},set v($q){(cv=$q);}});
_42(w,P,ct);
(ct.size=((cu>9.999999747378752E-05)?_90($f(cv / cu)):0));
(ct.cirrus=_90(ct.cirrus));
(ct.humidity=_90(ct.humidity));
(ct.overcast=_90(ct.overcast));
(ct.tops=_90(ct.tops));
return ct;
}
}
function _af(g,hv,hw,hx,hy){let $1,$2;{return $f(($1=_90($f($f(g - hv)/ $f(hw - hv))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(g - hy)/ $f(hx - hy))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
}
}
function _ag(a,P,hz){{(hz.v=((P.background !=null)?null:_bk(a,P.pace)));
return((hz.v !=null)&&(hz.v.share>0));
}
}
function _ah(eY){{return((eY>=1)?0:$f($f(1 - $f(eY*eY))*$f(1 - $f(eY*eY))));
}
}
function _ai(gG,gJ){{return(268435456|((Math.imul(gG,92821)^ Math.imul(gJ,68917))&268435455));
}
}
function _aj(hA){let $1,$2;{return $f(($1=_90($f($f(hA -(-10))/ $f(0 -(-10)))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(hA - 70)/ $f(50 - 70))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
}
}
function _ak(hB){let $1,$2;{return $f(($1=_90($f($f(hB - 5)/ $f(2 - 5))),$f($f($1*$1)*$f(3 - $f(2*$1))))*($2=_90($f($f(hB -(-2))/ $f((-0.5)-(-2)))),$f($f($2*$2)*$f(3 - $f(2*$2)))));
}
}
function _al(cz,cK,av,gF,ho,hp,fo,fp){let $1,$2,$3,$4,$5,$6;{let bv=_9i(cK,av);
let bc=_9i(cK,gF);
(ho.v=$f($f(bv*0.5735763907432556)+ $f(bc*0.8191519975662231)));
(hp.v=$f($f(bv*0.8191519975662231)- $f(bc*0.5735763907432556)));
(fo.v=$f($f(bv*(-0.5735763907432556))+ $f(bc*0.8191519975662231)));
(fp.v=$f($f(bv*0.8191519975662231)- $f(bc*(-0.5735763907432556))));
let hC=$f(($1=ho.v,(($1>0)?$1:0))/ 70000);
let hD=$f(($2=fo.v,(($2>0)?$2:0))/ 70000);
(hp.v=$f(hp.v + $f($f($f(cz.bendWarm*hC)*hC)+($3=cz.wobbleWarm,(($3===0)?0:$f(($4=$f(hC*4),(($4<1)?$4:1))*$f($f(1400*$f(Math.sin($f($f(hC*17)+ $3))))+ $f(800*$f(Math.sin($f($f(hC*41)+ $f($3*1.7000000476837158))))))))))));
(fp.v=$f(fp.v + $f($f($f(cz.bendCold*hD)*hD)+($5=cz.wobbleCold,(($5===0)?0:$f(($6=$f(hD*4),(($6<1)?$6:1))*$f($f(1400*$f(Math.sin($f($f(hD*17)+ $5))))+ $f(800*$f(Math.sin($f($f(hD*41)+ $f($5*1.7000000476837158))))))))))));
}
}
function _am(hg,w,P){{let ct=hg.$copy();
let cu=0;
let cv=0;
_6f(w,P,ct,{get v(){return cu;},set v($q){(cu=$q);}},{get v(){return cv;},set v($q){(cv=$q);}});
_42(w,P,ct);
(ct.size=((cu>9.999999747378752E-05)?_90($f(cv / cu)):hg.size));
(ct.cirrus=_90(ct.cirrus));
(ct.humidity=_90(ct.humidity));
(ct.overcast=_90(ct.overcast));
(ct.tops=_90(ct.tops));
return ct;
}
}
function _an(eX){let $1,$2,$3;{return $f(1 -($1=$f($f(eX - 100000)/ 20000),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))));
}
}
function _ao(g,gT,C){let $1,$2,$3,$4,$5,$6,$7,$8;{return(C?$f(1 -($1=$f($f(Math.abs($f(g - gT))- 100000)/ 20000),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))))):$f(1 -($5=($4=_by(gT,g),Math.abs($4)),$f(1 -($6=$f($f($5 - 100000)/ 20000),$7=_90($6),$8=$f($f($f($f((-2)*$7)*$7)*$7)+ $f($f(3*$7)*$7)),$f($f(1*$8)+ $f(0*$f(1 - $8))))))));
}
}
function _ap(br,aJ,bS,a){let $1,$2,$3,$4,$5,$6;{const hE=(bv,bw)=>{{return _5l(a,$rem(($rem(bv,bS)+ bS|0),bS),$rem(($rem(bw,bS)+ bS|0),bS),(40 + bS|0));
}
};
let g=$f(_8z($f(br - $f($f(Math.floor($f(br / 1)))*1)),0,1)*$f(bS));
let aI=$f(_8z($f(aJ - $f($f(Math.floor($f(aJ / 1)))*1)),0,1)*$f(bS));
let hF=$i(Math.floor(g));
let hG=$i(Math.floor(aI));
let df=$f(g - $f(hF));
let hH=$f(aI - $f(hG));
(df=$f($f(df*df)*$f(3 - $f(2*df))));
(hH=$f($f(hH*hH)*$f(3 - $f(2*hH))));
return($3=($1=hE(hF,hG),$2=hE((hF + 1|0),hG),$f($1 + $f($f($2 - $1)*_90(df)))),$6=($4=hE(hF,(hG + 1|0)),$5=hE((hF + 1|0),(hG + 1|0)),$f($4 + $f($f($5 - $4)*_90(df)))),$f($3 + $f($f($6 - $3)*_90(hH))));
}
}
function _aq(F,q,cJ,gK,hI){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let bc=($1=new _1l(),($1.at=F),($1.radius=q),($1.age=cJ),($1.fate=gK),$1);
let hJ=($2=$f(cJ / 0.4000000059604645),$3=_90($2),$4=$f($f($f($f((-2)*$3)*$3)*$3)+ $f($f(3*$3)*$3)),$f($f(1*$4)+ $f(0*$f(1 - $4))));
let ax=$f(1 -($5=$f($f(cJ - 0.75)/ 0.25),$6=_90($5),$7=$f($f($f($f((-2)*$6)*$6)*$6)+ $f($f(3*$6)*$6)),$f($f(1*$7)+ $f(0*$f(1 - $7)))));
(bc.intensity=$f($f(hJ*ax)*(gK?1:hI)));
(bc.storm=(gK?$f(($8=$f($f(cJ - 0.3799999952316284)/ 0.15000000596046448),$9=_90($8),$10=$f($f($f($f((-2)*$9)*$9)*$9)+ $f($f(3*$9)*$9)),$f($f(1*$10)+ $f(0*$f(1 - $10))))*ax):0));
return bc;
}
}
function _ar(cz,cK,av,gF,dQ,gm,dM,gn){let $1,$2,$3,$4;{(_al(cz,cK,av,gF,($1={v:null}),($2={v:null}),($3={v:null}),($4={v:null})),(dQ.v=$1.v),(gm.v=$2.v),(dM.v=$3.v),(gn.v=$4.v));
}
}
function _as(a,gD,e,cI,aq,q,f){{(aq.hourShift=f);
_au(a,gD,e,cI,aq,q);
_6v(a,gD,e,cI,q,aq,f);
(aq.ruin=_4x(a,gD,e,cI));
(aq.home=_8c(a,gD,e,cI));
_5r(a,gD,e,cI,q,aq,f);
if((aq.line !=null)){_6b(a,aq);
}}
}
function _at(w,P){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12;{let aG=0;
{let b=0;
for(;(b<P.highCount);(b=(b + 1|0))){let eg=$at(P.highs,b);
let hK=$f(eg.radius*0.800000011920929);
(aG=$f(aG + $f($f($f(3*hK)*eg.strength)*($1=$f((-_9o(w,eg.at).sqrMagnitude)/ $f(hK*hK)),$f(Math.exp($1))))));
}
}
{let b=0;
for(;(b<P.lowCount);(b=(b + 1|0))){let ho,hp,fo,fp;let cz=$at(P.lows,b);
let cK=_9o(w,cz.at);
if((cK.sqrMagnitude>$f(125000*125000))){continue;
}(aG=$f(aG - $f($f(280000*cz.depth)*($2=$f((-cK.sqrMagnitude)/ 1600000000),$f(Math.exp($2))))));
(_al(cz,cK,P.ahead,P.right,($3={v:null}),($4={v:null}),($5={v:null}),($6={v:null})),(ho=$3.v),(hp=$4.v),(fo=$5.v),(fp=$6.v));
let hq=$f($f(cz.depth*($7=_90($f($f(ho -(-15000))/ $f(0 -(-15000)))),$f($f($7*$7)*$f(3 - $f(2*$7)))))*($8=_90($f($f(ho - 70000)/ $f(50000 - 70000))),$f($f($8*$8)*$f(3 - $f(2*$8)))));
let hr=$f($f(cz.depth*($9=_90($f($f(fo -(-10000))/ $f(0 -(-10000)))),$f($f($9*$9)*$f(3 - $f(2*$9)))))*($10=_90($f($f(fo - 70000)/ $f(50000 - 70000))),$f($f($10*$10)*$f(3 - $f(2*$10)))));
(aG=$f(aG + $f($f($f(5*hq)*($11=$f($f(Math.sqrt($f($f(hp*hp)+ 250000)))- 500),$f((-12000)*$f(Math.exp($f((-$11)/ 12000))))))+ $f($f(8*hr)*($12=$f($f(Math.sqrt($f($f(fp*fp)+ 250000)))- 500),$f((-12000)*$f(Math.exp($f((-$12)/ 12000)))))))));
}
}
return aG;
}
}
function _au(a,gD,e,cI,aq,q){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{let hL,hM;let cP=(_7d(e)*e.weatherPace);
(aq.lowCount=(aq.highCount=(aq.cellCount=(aq.leftOut=0))));
(aq.background=null);
(aq.line=(_e7?(aq.line??new _y()):null));
(($1=aq.line)==null?null:$1.Clear());
(aq.weatherTime=gD);
(aq.around=cI);
(aq.radius=q);
let av=_ay(a);
let gF=new _1h().$new(av.y,(-av.x));
(aq.ahead=av);
(aq.right=gF);
let ae=(gD*20);
let hN=(cI.x -(av.x*ae));
let hO=(cI.y -(av.y*ae));
let ev=$f(q + 95000);
let gT=_eu.x;
let bJ=new _1h().$new(1,0);
let hP=new _1h().$new(0,1);
let fa=$dl(Math.floor(((hO - ev)/ 100000)));
let fb=$dl(Math.floor(((hO + ev)/ 100000)));
{let c=fa;
for(;(c<=fb);(c=$l(c + 1n))){let er=(((c&1n)===0n)?0:0.5);
let fc=$dl(Math.floor((((hN - ev)/ 120000)- er)));
let fd=$dl(Math.floor((((hN + ev)/ 120000)- er)));
{let b=fc;
for(;(b<=fd);(b=$l(b + 1n))){_ad(a,aq,gD,e,cP,_aw(_bs(b,2),c),(Number(b)+ er),Number(c),120000,100000,0.5,hN,hO,bJ,hP,cI,false,gT,_9s());
}}
}
}
let az=new _1h().$new(_bw(cI.x,gT),cI.y);
{let bS=(-1);
for(;(bS<=1);(bS=(bS + 1|0))){let hQ=_9o(az,new _1h().$new($f($f(bS)*240000),0));
let gU=new _1h().$new($f(cI.x - hQ.x),0);
let gQ=(((hQ.x*av.x)+(hQ.y*av.y))- ae);
let gR=((hQ.x*gF.x)+(hQ.y*gF.y));
let hR=$dl(Math.floor(((gR - ev)/ 120000)));
let hS=$dl(Math.floor(((gR + ev)/ 120000)));
{let c=hR;
for(;(c<=hS);(c=$l(c + 1n))){let er=(((c&1n)===0n)?0:0.5);
let fc=$dl(Math.floor((((gQ - ev)/ 100000)- er)));
let fd=$dl(Math.floor((((gQ + ev)/ 100000)- er)));
{let b=fc;
for(;(b<=fd);(b=$l(b + 1n))){_ad(a,aq,gD,e,cP,_aw(b,c),(Number(b)+ er),Number(c),100000,120000,0.11999999731779099,gQ,gR,av,gF,hQ,true,gT,gU);
}}
}
}
}
}
if(((($4=_31(a,gD,e,av,cI,($2={v:null}),($3={v:null})),(hL=$2.v),(hM=$3.v),$4)&&(_9o(hL,cI).sqrMagnitude<($5=$f(q + 18000),$f($5*$5))))&&(aq.cellCount<aq.cells.length))){let ad=_aq(hL,9000,hM,true,1);
(ad.key=(268435456|((Math.imul(999,92821)^ Math.imul(0,68917))&268435455)));
$put(aq.cells,($6=aq.cellCount,(aq.cellCount=($6 + 1|0)),$6),ad.$copy());
}
if(((!_2w(e)&&(gD>=0))&&(gD<3600))){let P=27000;
let x=12800;
let aK=0.9599310755729675;
let hT=_9m(_9k(av,$f(Math.cos(aK))),_9k(gF,$f(Math.sin(aK))));
let hU=_9o(_9k(av,$f(Math.sin(aK))),_9k(gF,$f(Math.cos(aK))));
let F=_bv(_9m(_9n(_9m(_9k(hT,P),_9k(hU,x))),_9k(av,$f(((gD - 60)*20)))),cI);
let dL=$f(1 -($7=$f($f((gD - 2400))/ 1200),$8=_90($7),$9=$f($f($f($f((-2)*$8)*$8)*$8)+ $f($f(3*$8)*$8)),$f($f(1*$9)+ $f(0*$f(1 - $9)))));
_ac(a,aq,($10=new _1o(),($10.at=F),($10.depth=dL),($10.wobbleWarm=0),($10.wobbleCold=0),($10.bendWarm=0),($10.bendCold=0),$10),gD,(-1),0,cP);
}
}
}
function _av(bv,bw,g){{let H=_90($f($f(g - bv)/ $f(bw - bv)));
return $f($f(H*H)*$f(3 - $f(2*H)));
}
}
function _aw(b,c){{{return(Number(BigInt.asIntN(32,($l(b*73856093n)^ $l(c*19349663n))))&1073741823);
}
}
}
function _ax(aJ){{return $f(aJ*aJ);
}
}
function _ay(a){{return _61().Steering(a);
}
}
function _az(w,P){let $1,$2,$3,$4;{let k=0;
{let b=0;
for(;(b<P.cellCount);(b=(b + 1|0))){let bc=$at(P.cells,b);
if(((bc.intensity<=0)||(bc.storm<=0))){continue;
}let hu=_9o(w,bc.at).sqrMagnitude;
if((hu>=($1=$f(1.2999999523162842*bc.radius),$f($1*$1)))){continue;
}(k=($3=$f($f(bc.storm*bc.intensity)*($2=$f($f($f(Math.sqrt(hu))/ bc.radius)/ 0.800000011920929),(($2>=1)?0:$f($f(1 - $f($2*$2))*$f(1 - $f($2*$2)))))),((k>$3)?k:$3)));
}
}
return($4=_7s(w,P),((k>$4)?k:$4));
}
}
function _b0(dG){{let F=_dz;
if((dG<=$at(F,0))){return 0;
}{let b=1;
for(;(b<F.length);(b=(b + 1|0))){if((dG<=$at(F,b))){return $f($f((b - 1|0))+ $f($f(dG - $at(F,(b - 1|0)))/ $f($at(F,b)- $at(F,(b - 1|0)))));
}}}
return 6;
}
}
function _b1(x){{let hV=$f($f(Math.sqrt($f($f(x*x)+ 250000)))- 500);
return $f((-12000)*$f(Math.exp($f((-hV)/ 12000))));
}
}
function _b2(a,w,P){let $1,$2;{return _b3(a,w,P,false,($1={v:null}),($2={v:null}));
}
}
function _b3(a,w,P,hW,eD,eq){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19,$20,$21,$22,$23,$24,$25,$26,$27,$28,$29,$30,$31,$32,$33,$34,$35,$36,$37,$38,$39,$40,$41,$42,$43,$44,$45,$46,$47,$48,$49,$50,$51,$52,$53,$54;{let hz;let hX=$f(_at(_9m(w,new _1h().$new(400,0)),P)- _at(_9o(w,new _1h().$new(400,0)),P));
let hY=$f(_at(_9m(w,new _1h().$new(0,400)),P)- _at(_9o(w,new _1h().$new(0,400)),P));
let d=_9p(new _1h().$new(hX,hY),800);
let aY=_9o(new _1h().$new((-d.y),d.x),_9l(0.3499999940395355,d));
let bv=$f($f(Math.atan2(P.ahead.y,P.ahead.x))- 0.5);
(aY=_9m(aY,_9k(new _1h().$new($f(Math.cos(bv)),$f(Math.sin(bv))),3)));
let hZ=aY;
let ia=_9s();
let dB=new _f();
let ib=0;
let aU=0;
let ic=0;
let C=_6j(w,P);
let bc=2.181661605834961;
let fr=_9o(_9k(P.ahead,$f(Math.sin(bc))),_9k(P.right,$f(Math.cos(bc))));
{let b=0;
for(;(b<P.lowCount);(b=(b + 1|0))){let ho,hp,fo,fp;let cz=$at(P.lows,b);
let cK=_9o(w,cz.at);
if((cK.sqrMagnitude>9025000448)){continue;
}(_al(cz,cK,P.ahead,P.right,($1={v:null}),($2={v:null}),($3={v:null}),($4={v:null})),(ho=$1.v),(hp=$2.v),(fo=$3.v),(fp=$4.v));
let hq=$f($f(cz.depth*($5=_90($f($f(ho -(-15000))/ $f(0 -(-15000)))),$f($f($5*$5)*$f(3 - $f(2*$5)))))*($6=_90($f($f(ho - 70000)/ $f(50000 - 70000))),$f($f($6*$6)*$f(3 - $f(2*$6)))));
if((C>0)){(ib=($10=$f($f(C*hq)*($7=$f(hp*0.0010000000474974513),$f(($8=_90($f($f($7 - 6)/ $f(2 - 6))),$f($f($8*$8)*$f(3 - $f(2*$8))))*($9=_90($f($f($7 -(-2))/ $f((-0.5)-(-2)))),$f($f($9*$9)*$f(3 - $f(2*$9))))))),((ib>$10)?ib:$10)));
}if((C<1)){(ic=($13=$f($f(1 - C)*($11=$f(hp*0.0010000000474974513),$f($f(0.30000001192092896*hq)*(($11>=0)?_90($f(1 - $f($11 / 30))):($12=_90($f($f($11 -(-3))/ $f(0 -(-3)))),$f($f($12*$12)*$f(3 - $f(2*$12)))))))),((ic>$13)?ic:$13)));
}let hr=$f($f(cz.depth*($14=_90($f($f(fo -(-10000))/ $f(0 -(-10000)))),$f($f($14*$14)*$f(3 - $f(2*$14)))))*($15=_90($f($f(fo - 70000)/ $f(50000 - 70000))),$f($f($15*$15)*$f(3 - $f(2*$15)))));
let dA=$f(hr*($16=$f(fp*0.0010000000474974513),$f(($17=_90($f($f($16 - 2.5)/ $f(0.800000011920929 - 2.5))),$f($f($17*$17)*$f(3 - $f(2*$17))))*($18=_90($f($f($16 -(-2))/ $f((-0.30000001192092896)-(-2)))),$f($f($18*$18)*$f(3 - $f(2*$18)))))));
(dB=dB.Or(_3s(hr,$f(fp*0.0010000000474974513))));
let id=($22=$f(hq*($19=$f(hp*0.0010000000474974513),$f(($20=_90($f($f($19 - 9)/ $f(6 - 9))),$f($f($20*$20)*$f(3 - $f(2*$20))))*($21=_90($f($f($19 -(-3))/ $f((-0.5)-(-3)))),$f($f($21*$21)*$f(3 - $f(2*$21))))))),$26=$f(hr*($23=$f(fp*0.0010000000474974513),$f(($24=_90($f($f($23 - 6)/ $f(3 - 6))),$f($f($24*$24)*$f(3 - $f(2*$24))))*($25=_90($f($f($23 -(-6))/ $f((-3)-(-6)))),$f($f($25*$25)*$f(3 - $f(2*$25))))))),(($22>$26)?$22:$26));
(aU=($52=((C<1)?($51=($27=cz.depth,$28=$f(ho*0.0010000000474974513),$29=$f(hp*0.0010000000474974513),$30=$f(fo*0.0010000000474974513),$31=$f(fp*0.0010000000474974513),$32=$f(cK.magnitude*0.0010000000474974513),$35=$f($f(hq*($33=_90($f($f($29 - 9)/ $f(6 - 9))),$f($f($33*$33)*$f(3 - $f(2*$33)))))*($34=_90($f($f($29 -(-3))/ $f((-0.5)-(-3)))),$f($f($34*$34)*$f(3 - $f(2*$34))))),$40=$f($f($f($f($27*($36=_90($f($f($32 - 80)/ $f(60 - 80))),$f($f($36*$36)*$f(3 - $f(2*$36)))))*($37=_90($f($f($29 - 0.5)/ $f((-0.5)- 0.5))),$f($f($37*$37)*$f(3 - $f(2*$37)))))*($38=_90($f($f($31 -(-0.5))/ $f(0.5 -(-0.5)))),$f($f($38*$38)*$f(3 - $f(2*$38)))))*($39=_90($f($f($28 -(-5))/ $f(5 -(-5)))),$f($f($39*$39)*$f(3 - $f(2*$39))))),$48=$f(($42=$f(hr*($41=_90($f($f($31 - 6)/ $f(3 - 6))),$f($f($41*$41)*$f(3 - $f(2*$41))))),$46=$f($f($f($27*($43=_90($f($f($30 -(-10))/ $f(0 -(-10)))),$f($f($43*$43)*$f(3 - $f(2*$43)))))*($44=_90($f($f($30 - 85)/ $f(65 - 85))),$f($f($44*$44)*$f(3 - $f(2*$44)))))*($45=_90($f($f($31 - 0.5)/ $f((-0.5)- 0.5))),$f($f($45*$45)*$f(3 - $f(2*$45))))),(($42>$46)?$42:$46))*($47=_90($f($f($31 -(-36))/ $f((-30)-(-36)))),$f($f($47*$47)*$f(3 - $f(2*$47))))),($50=_90($f($f(($49=(($35>$40)?$35:$40),(($49>$48)?$49:$48))- 0.20000000298023224)/ $f(0.550000011920929 - 0.20000000298023224))),$f($f($50*$50)*$f(3 - $f(2*$50))))),$f($51 + $f($f(id - $51)*_90(C)))):id),((aU>$52)?aU:$52)));
(aY=_9m(aY,_9k(fr,$f(9*dA))));
(ia=_9m(ia,_9k(fr,$f(9*dA))));
}
}
(aY=_9k(aY,$f(1 + $f(0.699999988079071*ib))));
let ie=_2d(a,w,P.weatherTime,P.pace,P.hourShift,P,aY.magnitude);
let dD=_38(a,w,P.weatherTime,P.pace,P.hourShift);
let hl=_2z(w,P.weatherTime,P.pace);
(ie=$f(ie + $f($f(1 - ie)*_90(hl))));
(eq.v=_90($f(1 - ie)));
(eD.v=_5d(_90($f(1 - $f(ie*dD))),w,P.ruin));
if((hW&&($54=_ag(a,P,($53={v:null})),(hz=$53.v),$54))){(aY=_9k(_9m(hz.Blown(hZ,w,_az(w,P),P.pace.HourAt_Double_Single_Vector2(P.pace.WorldAt(P.weatherTime),P.hourShift,w),aU),ia),$f(1 + $f(0.699999988079071*ib))));
}(aY=_9k(aY,$f(ie*dD)));
if((hW&&(P.background==null))){(aY=_3w(_9k(aY,$f(1 + ic)),_9k(ia,$f($f($f($f(1 + $f(0.699999988079071*ib))*$f(1 + ic))*ie)*dD)),dB.Times(((ie<1)?ie:1)),P.pace.get_Item(_d8),dD,fr));
}if((hW&&(hl>0))){(aY=_9j(aY,_32(a),hl));
}return _50(_6k(aY,w,P),w,P.ruin);
}
}
function _b4(a,w,P,eD,eq){let $1,$2,$3;{return($3=_b3(a,w,P,true,($1={v:null}),($2={v:null})),(eD.v=$1.v),(eq.v=$2.v),$3);
}
}
function _b5(br,ca){let $1;{return((ca===0)?0:$f(($1=$f(br*4),(($1<1)?$1:1))*$f($f(1400*$f(Math.sin($f($f(br*17)+ ca))))+ $f(800*$f(Math.sin($f($f(br*41)+ $f(ca*1.7000000476837158))))))));
}
}
function _b6(if_,bo){let $1;{(bo=_90(bo));
{let b=1;
for(;(b<_f0.length);(b=(b + 1|0))){if((bo<=$at(_f0,b))){return($1=$at(if_,(b - 1|0)),$f($1 + $f($f($at(if_,b)- $1)*_90($f($f(bo - $at(_f0,(b - 1|0)))/ $f($at(_f0,b)- $at(_f0,(b - 1|0))))))));
}}}
return $at(if_,(if_.length - 1|0));
}
}
function _b7(aK,aY,eg,eq,a,N,e){aK=$copy(aK);let $1,$2;{(aK=_8s(aK.$copy(),a,N,e.get_Item(_ee)).$copy());
(aK.windStrength=_b8(aY,eg,eq));
(aK.seaBelow=$f(aK.windStrength - _b9(aY,eg,eq)));
(aK.still=eq);
(aK.gusts=_90($f($f($f(0.15000000596046448 + $f(0.550000011920929*($1=eg.storm,$2=eg.blow,(($1>$2)?$1:$2))))+ $f(0.25*eg.rainSheet))+ $f(0.20000000298023224*eg.gusty))));
(aY=_48(aY,eg));
if((aY.sqrMagnitude>0.009999999776482582)){(aK.windToward=aY.normalized);
}return aK.$copy();
}
}
function _b8(aY,eg,eq){{return _bd(aY,eg,eq,_b6(_f1,eg.size),_b6(_f1,eg.blowSize));
}
}
function _b9(aY,eg,eq){{return _bd(aY,eg,eq,_b6(_f2,eg.size),_b6(_f2,eg.blowSize));
}
}
function _ba(eS){let $1;{if((eS<=$at(_f1,0))){return 0;
}{let b=1;
for(;(b<_f1.length);(b=(b + 1|0))){if((eS<=$at(_f1,b))){return($1=$at(_f0,(b - 1|0)),$f($1 + $f($f($at(_f0,b)- $1)*_90($f($f(eS - $at(_f1,(b - 1|0)))/ $f($at(_f1,b)- $at(_f1,(b - 1|0))))))));
}}}
return 1;
}
}
function _bb(bo){{return _b6(_f2,bo);
}
}
function _bc(bo){{return _b6(_f1,bo);
}
}
function _bd(aY,eg,eq,k,aU){let $1,$2,$3;{let i=_b0(aY.magnitude);
(i=$f(i + $f($f(((i>k)?i:k)- i)*_90(($1=$f(eg.storm / 0.75),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))))))));
return _8z($f(i + $f($f(((i>aU)?i:aU)- i)*_90(eg.blow))),$f(0.5*$f(1 - eq)),6);
}
}
function _be(ig){let $1;{$sorts(ig,((bv,bw)=>{{return((bv.Order !==bw.Order)?$less(bv.Order,bw.Order):$less(bv.Name??'',bw.Name??''));
}
}));
let ih=[];
let bA=($1=new $Table(),$1.joins("dayMinutes"),$1.joins("startHour"),$1.joins("weatherPace"),$1.joins("weatherStart"),$1);
let ii=new $Table();
for(let o of ig){{if(!ii.joins(o.Name)){$throw("InvalidOperationException");
}for(let P of o.Settings){{if(!bA.joins(P.name)){$throw("InvalidOperationException");
}ih.push(P);
}
}
}
}
if((ih.length>72)){$throw("InvalidOperationException");
}{let b=0;
for(;(b<ih.length);(b=(b + 1|0))){($at(ih,b).slot=b);
}}
(_f5=ih.slice());
(_f4=ig.slice());
}
}
function _bf(){{let ig=_f4;
if((ig !=null)){return [ig,_f5];
}_f3;
{if((_f4==null)){_be(_bg());
}return [_f4,_f5];
}
}
}
function _bg(){return [new _4(),new _5(),new _8(),new _e(),new _j(),new _m(),new _q(),new _t(),new _11(),new _12(),new _15(),new _17(),new _1b(),new _1e(),new _1f(),new _1u()];}
function _bh(){{return _bf()[1];
}
}
function _bi(I,aL,J){{return new _1s().$new_String_Single_String(I,aL,J);
}
}
function _bj(F){let $1,$2;{return($1=_bo(F),$2=_bm(F),(($1>$2)?$1:$2));
}
}
function _bk(a,e){{let bw=_fa;
if((((bw !=null)&&(bw.seed===a))&&bw.Fits(e))){return bw;
}return(_fa=new _1t().$new_Int32_PaceSettings(a,e));
}
}
function _bl(aT){let $1;{return($1=$f(0.5*$f(1 - _a0(aT))),$f(1.399999976158142 + $f($f(3.200000047683716 - 1.399999976158142)*_90($1))));
}
}
function _bm(F){let $1,$2,$3;{return $f(1 -($1=((3 !==18)?_90($f($f($f($f(56100 - F.y)/ 1000)- 3)/ $f(18 - 3))):0),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))));
}
}
function _bn(ij){{let bv=$f($f(ij + 180)*0.01745329238474369);
return new _1h().$new($f(Math.sin(bv)),$f(Math.cos(bv)));
}
}
function _bo(F){let $1,$2,$3;{return($1=((74 !==94)?_90($f($f($f($f(56100 - F.y)/ 1000)- 74)/ $f(94 - 74))):0),$2=_90($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))));
}
}
function _bp(a,e){let $1,$2,$3,$4;{let aZ=$f(($1=e.get_Item(_f9),(($1>8)?$1:8))*1000);
return($2=$f(aZ - 3000),$3=$f(aZ + 3000),$4=_5l(a,14,0,901),$f($2 + $f($f($3 - $2)*_90($4))));
}
}
function _bq(bo){let $1;{return($1=$i($round($f(240000 / bo))),((1>$1)?1:$1));
}
}
function _br(b,gH,bo,cI){{let bH=((-123000)/ bo);
let ik=$dl(Math.floor((((Number(b)+ gH)- bH)/ cI)));
return $l(b - $l(ik*BigInt(cI)));
}
}
function _bs(b,cI){{return $ldiv($l($ldiv(b,BigInt(cI),true)+ BigInt(cI)),BigInt(cI),true);
}
}
function _bt(bv,bw){{return _bx(bv,bw).magnitude;
}
}
function _bu(bo){let $1;{return $f(240000 / $f(($1=$i($round($f(240000 / bo))),((1>$1)?1:$1))));
}
}
function _bv(F,cD){{return new _1h().$new(_bw(F.x,cD.x),F.y);
}
}
function _bw(g,cD){{let x=$f(g - cD);
if(((x>=(-120000))&&(x<120000))){return g;
}return $f(g - $f(240000*$f(Math.floor($f($f(x + 120000)/ 240000)))));
}
}
function _bx(an,cD){{return new _1h().$new(_by(an.x,cD.x),$f(cD.y - an.y));
}
}
function _by(an,cD){{let x=$f(cD - an);
if(((x>=(-120000))&&(x<120000))){return x;
}return $f(x - $f(240000*$f(Math.floor($f($f(x + 120000)/ 240000)))));
}
}
function _bz(F){{return new _1h().$new(_c0(F.x),F.y);
}
}
function _c0(g){{if(((g>=(-123000))&&(g<117000))){return g;
}(g=$f(g - $f(240000*$f(Math.floor($f($f(g -(-123000))/ 240000))))));
return((g>=117000)?$f(g - 240000):((g<(-123000))?$f(g + 240000):g));
}
}
let _c1=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("afternoonShare",0.5,0,1,"the share of the hottest high islands\u0027 afternoons with a thunderstorm (0 takes them away)","afternoons {0:0.##}",0.10000000149011612,null,NaN);
let _c2=null;
let _c3=0;
let _c4=null;
let _c5=[new _n().$new("slow-sun","the slow sun at dusk and dawn"),new _n().$new("beach","the beach and the shallows"),new _n().$new("cay-made","the island one wakes on, with the camp somebody left"),new _n().$new("raft-made","the raft made a home"),new _n().$new("pulled-up","a raft heaved up the sand stays, and one left half in the water is found further round the shore"),new _n().$new("left-safe","a raft lost off an island washes up on it"),new _n().$new("sit-together","time runs by when everybody sits, wherever each one is"),new _n().$new("ship-made","the crew\u0027s ship as a home"),new _n().$new("ship-on-the-slip","the crew\u0027s ship growing on the city\u0027s slip, and her launch"),new _n().$new("home-village-made","the home village as made"),new _n().$new("trodden-ground","the ground trodden at each well, fire, door and landing"),new _n().$new("home-planted","home\u0027s hill and woods planted as six places"),new _n().$new("people","the people"),new _n().$new("talk","the village speaks when a hand is raised"),new _n().$new("wind-shadow","the lee of a high island"),new _n().$new("hand-first","somebody at the dock raises a hand first and holds it until you raise yours"),new _n().$new("hand-shown","a log is carried where one sees it and goes in from two steps farther, and the raft\u0027s empty places stay marked"),new _n().$new("helm-shown","the steering oar\u0027s mark shows how far over it lies, and the oars are shown when the mast is gone"),new _n().$new("sail-tucked","the raft\u0027s sail tucked up at the middle of its foot, so that one sees ahead under it"),new _n().$new("first-squall-warns","the first squall told by a small gust before it, the light, the hanging sail and a ribbon on the mast"),new _n().$new("oars-where-to","a gamepad\u0027s left stick says where to row, and the hands do the rest"),new _n().$new("trade","the ask board, the stall and the coins"),new _n().$new("made-islands","the made islands"),new _n().$new("broken-cliffs","the islands\u0027 cliffs in broken rock"),new _n().$new("evening-door-rock","the Evening Door in broken rock"),new _n().$new("worn-gorges","the gorges worn, with their pools, cave, way and rope bridge"),new _n().$new("new-home","the new home rising inside the Evening Door"),new _n().$new("near-isle","the near isle, its village and its twelve people"),new _n().$new("island-plants","the ordinary islands planted as places of their own"),new _n().$new("far-sights","smoke over far villages and cones, birds over far bird mountains"),new _n().$new("song","the old song and the great storm\u0027s sounds, which nothing in play asks for yet"),new _n().$new("island-homes","the farmsteads, hamlets and small villages of the ordinary islands lived in"),new _n().$new("trails-to-views","trails that lead to a seat with a view, and the view gives away where to go next"),new _n().$new("animals-ashore","twelve kinds of animal on the planted islands"),new _n().$new("whales","a whale met half way across"),new _n().$new("village-weather","the villages in all weathers: rain, fog, before a storm, by ear, and nobody through anybody"),new _n().$new("village-animals","the animals of the home village and of the nine peoples\u0027 farms"),new _n().$new("town-nights","each great city\u0027s own night from the sea"),new _n().$new("everybody-aboard","the village\u0027s people carried over the sea in the ship"),new _n().$new("storm-over-home","the great storm over home and the village after it"),new _n().$new("somebody-knows","somebody always knows a shore not walked, and something lies half way"),new _n().$new("storms-at-home","an ordinary storm over home every few evenings"),new _n().$new("town-hands","what hands can do in a town (a town is asked for with -town)"),new _n().$new("deck-voice","a call heard along the deck of one\u0027s own boat"),new _n().$new("legends","the giant bird\u0027s shadow and the tracks that glow"),new _n().$new("dinosaurs","the island of dinosaurs"),new _n().$new("ears","the new sound: the sea, wind, rain and fire from real recordings, each thing as loud as it truly is, and nothing round twice, dulled by walls and woods, with the boat, the towns and the hands heard"),new _n().$new("storm-on-the-sea","the sea before and under a storm: slate water, the wind\u0027s dark line, the grey-green light under a great one"),new _n().$new("many-stars","the night\u0027s stars as unlike as real ones, and the evening star"),new _n().$new("no-arrow-at-sea","no arrow on the chart out of sight of the land it knows"),new _n().$new("keeps-itself","the game kept every few minutes by itself, and a start after a crash that says so"),new _n().$new("song-in-pieces","the old song, kept by people in five cities, and the fire that falls silent")];
let _c6=["people-make-way","towns-in-the-rain","town-sound","trodden-ground"];
let _c7=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("calmDays",2,0,100,"days between calms over a place (0 takes them away)","calm every {0:0.##} d",0.5,null,NaN);
let _c8=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("calmLeast",4,0.5,60,"the shortest a calm\u0027s dead wind lasts, in minutes","calm {0:0.#} min",1,null,NaN);
let _c9=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("calmMost",8,0.5,60,"the longest a calm\u0027s dead wind lasts, in minutes","to {0:0.#} min",1,null,NaN);
let _ca=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("calmSignMinutes",4,1,30,"how long the wind eases, step by step, before a calm, in minutes","eases {0:0.#} min",0.5,null,NaN);
let _cb=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("calmKm",9,2,50,"how far apart the calms\u0027 regions\u0027 middles are, in km (each region about so wide)",null,0,null,NaN);
let _cc=[0.30000001192092896,0.25,0.25,0.20000000298023224];
let _cd=new $Table(($k)=>"" + $k.seed + "," + $k.i + "," + $k.j + "," + $k.g + "," + $k.hourShift + "," + $k.pace.dayMinutes + "," + $k.pace.startHour + "," + $k.pace.weatherPace + "," + $k.pace.weatherStart + "," + $k.pace.dials.q0.a + "," + $k.pace.dials.q0.b + "," + $k.pace.dials.q0.c + "," + $k.pace.dials.q0.d + "," + $k.pace.dials.q1.a + "," + $k.pace.dials.q1.b + "," + $k.pace.dials.q1.c + "," + $k.pace.dials.q1.d + "," + $k.pace.dials.q2.a + "," + $k.pace.dials.q2.b + "," + $k.pace.dials.q2.c + "," + $k.pace.dials.q2.d + "," + $k.pace.dials.q3.a + "," + $k.pace.dials.q3.b + "," + $k.pace.dials.q3.c + "," + $k.pace.dials.q3.d + "," + $k.pace.dials.q4.a + "," + $k.pace.dials.q4.b + "," + $k.pace.dials.q4.c + "," + $k.pace.dials.q4.d + "," + $k.pace.dials.q5.a + "," + $k.pace.dials.q5.b + "," + $k.pace.dials.q5.c + "," + $k.pace.dials.q5.d + "," + $k.pace.dials.q6.a + "," + $k.pace.dials.q6.b + "," + $k.pace.dials.q6.c + "," + $k.pace.dials.q6.d + "," + $k.pace.dials.q7.a + "," + $k.pace.dials.q7.b + "," + $k.pace.dials.q7.c + "," + $k.pace.dials.q7.d + "," + $k.pace.dials.q8.a + "," + $k.pace.dials.q8.b + "," + $k.pace.dials.q8.c + "," + $k.pace.dials.q8.d + "," + $k.pace.dials.q9.a + "," + $k.pace.dials.q9.b + "," + $k.pace.dials.q9.c + "," + $k.pace.dials.q9.d + "," + $k.pace.dials.q10.a + "," + $k.pace.dials.q10.b + "," + $k.pace.dials.q10.c + "," + $k.pace.dials.q10.d + "," + $k.pace.dials.q11.a + "," + $k.pace.dials.q11.b + "," + $k.pace.dials.q11.c + "," + $k.pace.dials.q11.d + "," + $k.pace.dials.q12.a + "," + $k.pace.dials.q12.b + "," + $k.pace.dials.q12.c + "," + $k.pace.dials.q12.d + "," + $k.pace.dials.q13.a + "," + $k.pace.dials.q13.b + "," + $k.pace.dials.q13.c + "," + $k.pace.dials.q13.d + "," + $k.pace.dials.q14.a + "," + $k.pace.dials.q14.b + "," + $k.pace.dials.q14.c + "," + $k.pace.dials.q14.d + "," + $k.pace.dials.q15.a + "," + $k.pace.dials.q15.b + "," + $k.pace.dials.q15.c + "," + $k.pace.dials.q15.d + "," + $k.pace.dials.q16.a + "," + $k.pace.dials.q16.b + "," + $k.pace.dials.q16.c + "," + $k.pace.dials.q16.d + "," + $k.pace.dials.q17.a + "," + $k.pace.dials.q17.b + "," + $k.pace.dials.q17.c + "," + $k.pace.dials.q17.d);
let _ce=new $Table(($k)=>"" + $k.seed + "," + $k.i + "," + $k.j + "," + $k.g + "," + $k.hourShift + "," + $k.pace.dayMinutes + "," + $k.pace.startHour + "," + $k.pace.weatherPace + "," + $k.pace.weatherStart + "," + $k.pace.dials.q0.a + "," + $k.pace.dials.q0.b + "," + $k.pace.dials.q0.c + "," + $k.pace.dials.q0.d + "," + $k.pace.dials.q1.a + "," + $k.pace.dials.q1.b + "," + $k.pace.dials.q1.c + "," + $k.pace.dials.q1.d + "," + $k.pace.dials.q2.a + "," + $k.pace.dials.q2.b + "," + $k.pace.dials.q2.c + "," + $k.pace.dials.q2.d + "," + $k.pace.dials.q3.a + "," + $k.pace.dials.q3.b + "," + $k.pace.dials.q3.c + "," + $k.pace.dials.q3.d + "," + $k.pace.dials.q4.a + "," + $k.pace.dials.q4.b + "," + $k.pace.dials.q4.c + "," + $k.pace.dials.q4.d + "," + $k.pace.dials.q5.a + "," + $k.pace.dials.q5.b + "," + $k.pace.dials.q5.c + "," + $k.pace.dials.q5.d + "," + $k.pace.dials.q6.a + "," + $k.pace.dials.q6.b + "," + $k.pace.dials.q6.c + "," + $k.pace.dials.q6.d + "," + $k.pace.dials.q7.a + "," + $k.pace.dials.q7.b + "," + $k.pace.dials.q7.c + "," + $k.pace.dials.q7.d + "," + $k.pace.dials.q8.a + "," + $k.pace.dials.q8.b + "," + $k.pace.dials.q8.c + "," + $k.pace.dials.q8.d + "," + $k.pace.dials.q9.a + "," + $k.pace.dials.q9.b + "," + $k.pace.dials.q9.c + "," + $k.pace.dials.q9.d + "," + $k.pace.dials.q10.a + "," + $k.pace.dials.q10.b + "," + $k.pace.dials.q10.c + "," + $k.pace.dials.q10.d + "," + $k.pace.dials.q11.a + "," + $k.pace.dials.q11.b + "," + $k.pace.dials.q11.c + "," + $k.pace.dials.q11.d + "," + $k.pace.dials.q12.a + "," + $k.pace.dials.q12.b + "," + $k.pace.dials.q12.c + "," + $k.pace.dials.q12.d + "," + $k.pace.dials.q13.a + "," + $k.pace.dials.q13.b + "," + $k.pace.dials.q13.c + "," + $k.pace.dials.q13.d + "," + $k.pace.dials.q14.a + "," + $k.pace.dials.q14.b + "," + $k.pace.dials.q14.c + "," + $k.pace.dials.q14.d + "," + $k.pace.dials.q15.a + "," + $k.pace.dials.q15.b + "," + $k.pace.dials.q15.c + "," + $k.pace.dials.q15.d + "," + $k.pace.dials.q16.a + "," + $k.pace.dials.q16.b + "," + $k.pace.dials.q16.c + "," + $k.pace.dials.q16.d + "," + $k.pace.dials.q17.a + "," + $k.pace.dials.q17.b + "," + $k.pace.dials.q17.c + "," + $k.pace.dials.q17.d);
let _cf=0;
let _cg=0;
let _ch=null;
let _ci=null;
let _cj=null;
let _ck=null;
let _cl=null;
let _cm=null;
let _cn=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fairMinutes",30,0,60,"how long a new world begins fair, in minutes: heaped clouds, a steady wind to the village and one storm far off (0: the start\u0027s own low, its rain and its grey)","fair {0:0} min",5,null,NaN);
let _co=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogDays",3,0,100,"days between fogs over a place (0 takes them away)","fog every {0:0.##} d",0.5,null,NaN);
let _cp=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogLeast",3,0.5,60,"the shortest a fog lasts at a place, in minutes","fog {0:0.#} min",1,null,NaN);
let _cq=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogMost",10,0.5,60,"the longest a fog lasts at a place, in minutes","to {0:0.#} min",1,null,NaN);
let _cr=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogSee",40,5,1000,"how far you can see at a fog\u0027s thickest, in metres","see {0:0} m",10,null,NaN);
let _cs=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogSignMinutes",4,1,30,"how long before a fog the wind falls light, in minutes (a haze from two thirds of it)",null,0,null,NaN);
let _ct=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("fogKm",6,2,50,"how far apart the fog banks\u0027 middles are, in km (each bank 1.2 times as wide)",null,0,null,NaN);
let _cu=null;
let _cv=null;
let _cw=new $Table(($k)=>"" + $k.seed + "," + $k.i + "," + $k.j + "," + $k.g + "," + $k.x + "," + $k.z + "," + $k.hourShift + "," + $k.pace.dayMinutes + "," + $k.pace.startHour + "," + $k.pace.weatherPace + "," + $k.pace.weatherStart + "," + $k.pace.dials.q0.a + "," + $k.pace.dials.q0.b + "," + $k.pace.dials.q0.c + "," + $k.pace.dials.q0.d + "," + $k.pace.dials.q1.a + "," + $k.pace.dials.q1.b + "," + $k.pace.dials.q1.c + "," + $k.pace.dials.q1.d + "," + $k.pace.dials.q2.a + "," + $k.pace.dials.q2.b + "," + $k.pace.dials.q2.c + "," + $k.pace.dials.q2.d + "," + $k.pace.dials.q3.a + "," + $k.pace.dials.q3.b + "," + $k.pace.dials.q3.c + "," + $k.pace.dials.q3.d + "," + $k.pace.dials.q4.a + "," + $k.pace.dials.q4.b + "," + $k.pace.dials.q4.c + "," + $k.pace.dials.q4.d + "," + $k.pace.dials.q5.a + "," + $k.pace.dials.q5.b + "," + $k.pace.dials.q5.c + "," + $k.pace.dials.q5.d + "," + $k.pace.dials.q6.a + "," + $k.pace.dials.q6.b + "," + $k.pace.dials.q6.c + "," + $k.pace.dials.q6.d + "," + $k.pace.dials.q7.a + "," + $k.pace.dials.q7.b + "," + $k.pace.dials.q7.c + "," + $k.pace.dials.q7.d + "," + $k.pace.dials.q8.a + "," + $k.pace.dials.q8.b + "," + $k.pace.dials.q8.c + "," + $k.pace.dials.q8.d + "," + $k.pace.dials.q9.a + "," + $k.pace.dials.q9.b + "," + $k.pace.dials.q9.c + "," + $k.pace.dials.q9.d + "," + $k.pace.dials.q10.a + "," + $k.pace.dials.q10.b + "," + $k.pace.dials.q10.c + "," + $k.pace.dials.q10.d + "," + $k.pace.dials.q11.a + "," + $k.pace.dials.q11.b + "," + $k.pace.dials.q11.c + "," + $k.pace.dials.q11.d + "," + $k.pace.dials.q12.a + "," + $k.pace.dials.q12.b + "," + $k.pace.dials.q12.c + "," + $k.pace.dials.q12.d + "," + $k.pace.dials.q13.a + "," + $k.pace.dials.q13.b + "," + $k.pace.dials.q13.c + "," + $k.pace.dials.q13.d + "," + $k.pace.dials.q14.a + "," + $k.pace.dials.q14.b + "," + $k.pace.dials.q14.c + "," + $k.pace.dials.q14.d + "," + $k.pace.dials.q15.a + "," + $k.pace.dials.q15.b + "," + $k.pace.dials.q15.c + "," + $k.pace.dials.q15.d + "," + $k.pace.dials.q16.a + "," + $k.pace.dials.q16.b + "," + $k.pace.dials.q16.c + "," + $k.pace.dials.q16.d + "," + $k.pace.dials.q17.a + "," + $k.pace.dials.q17.b + "," + $k.pace.dials.q17.c + "," + $k.pace.dials.q17.d);
let _cx=0;
let _cy=new $Table(($k)=>"" + $k.seed + "," + $k.i + "," + $k.j + "," + $k.g + "," + $k.hourShift + "," + $k.pace.dayMinutes + "," + $k.pace.startHour + "," + $k.pace.weatherPace + "," + $k.pace.weatherStart + "," + $k.pace.dials.q0.a + "," + $k.pace.dials.q0.b + "," + $k.pace.dials.q0.c + "," + $k.pace.dials.q0.d + "," + $k.pace.dials.q1.a + "," + $k.pace.dials.q1.b + "," + $k.pace.dials.q1.c + "," + $k.pace.dials.q1.d + "," + $k.pace.dials.q2.a + "," + $k.pace.dials.q2.b + "," + $k.pace.dials.q2.c + "," + $k.pace.dials.q2.d + "," + $k.pace.dials.q3.a + "," + $k.pace.dials.q3.b + "," + $k.pace.dials.q3.c + "," + $k.pace.dials.q3.d + "," + $k.pace.dials.q4.a + "," + $k.pace.dials.q4.b + "," + $k.pace.dials.q4.c + "," + $k.pace.dials.q4.d + "," + $k.pace.dials.q5.a + "," + $k.pace.dials.q5.b + "," + $k.pace.dials.q5.c + "," + $k.pace.dials.q5.d + "," + $k.pace.dials.q6.a + "," + $k.pace.dials.q6.b + "," + $k.pace.dials.q6.c + "," + $k.pace.dials.q6.d + "," + $k.pace.dials.q7.a + "," + $k.pace.dials.q7.b + "," + $k.pace.dials.q7.c + "," + $k.pace.dials.q7.d + "," + $k.pace.dials.q8.a + "," + $k.pace.dials.q8.b + "," + $k.pace.dials.q8.c + "," + $k.pace.dials.q8.d + "," + $k.pace.dials.q9.a + "," + $k.pace.dials.q9.b + "," + $k.pace.dials.q9.c + "," + $k.pace.dials.q9.d + "," + $k.pace.dials.q10.a + "," + $k.pace.dials.q10.b + "," + $k.pace.dials.q10.c + "," + $k.pace.dials.q10.d + "," + $k.pace.dials.q11.a + "," + $k.pace.dials.q11.b + "," + $k.pace.dials.q11.c + "," + $k.pace.dials.q11.d + "," + $k.pace.dials.q12.a + "," + $k.pace.dials.q12.b + "," + $k.pace.dials.q12.c + "," + $k.pace.dials.q12.d + "," + $k.pace.dials.q13.a + "," + $k.pace.dials.q13.b + "," + $k.pace.dials.q13.c + "," + $k.pace.dials.q13.d + "," + $k.pace.dials.q14.a + "," + $k.pace.dials.q14.b + "," + $k.pace.dials.q14.c + "," + $k.pace.dials.q14.d + "," + $k.pace.dials.q15.a + "," + $k.pace.dials.q15.b + "," + $k.pace.dials.q15.c + "," + $k.pace.dials.q15.d + "," + $k.pace.dials.q16.a + "," + $k.pace.dials.q16.b + "," + $k.pace.dials.q16.c + "," + $k.pace.dials.q16.d + "," + $k.pace.dials.q17.a + "," + $k.pace.dials.q17.b + "," + $k.pace.dials.q17.c + "," + $k.pace.dials.q17.d);
let _cz=0;
let _d0=null;
let _d1=null;
let _d2=null;
let _d3=null;
let _d4=0;
let _d5=new $Table(($k)=>"" + $k[0].seed + "," + $k[0].i + "," + $k[0].j + "," + $k[0].g + "," + $k[0].hourShift + "," + $k[0].pace.dayMinutes + "," + $k[0].pace.startHour + "," + $k[0].pace.weatherPace + "," + $k[0].pace.weatherStart + "," + $k[0].pace.dials.q0.a + "," + $k[0].pace.dials.q0.b + "," + $k[0].pace.dials.q0.c + "," + $k[0].pace.dials.q0.d + "," + $k[0].pace.dials.q1.a + "," + $k[0].pace.dials.q1.b + "," + $k[0].pace.dials.q1.c + "," + $k[0].pace.dials.q1.d + "," + $k[0].pace.dials.q2.a + "," + $k[0].pace.dials.q2.b + "," + $k[0].pace.dials.q2.c + "," + $k[0].pace.dials.q2.d + "," + $k[0].pace.dials.q3.a + "," + $k[0].pace.dials.q3.b + "," + $k[0].pace.dials.q3.c + "," + $k[0].pace.dials.q3.d + "," + $k[0].pace.dials.q4.a + "," + $k[0].pace.dials.q4.b + "," + $k[0].pace.dials.q4.c + "," + $k[0].pace.dials.q4.d + "," + $k[0].pace.dials.q5.a + "," + $k[0].pace.dials.q5.b + "," + $k[0].pace.dials.q5.c + "," + $k[0].pace.dials.q5.d + "," + $k[0].pace.dials.q6.a + "," + $k[0].pace.dials.q6.b + "," + $k[0].pace.dials.q6.c + "," + $k[0].pace.dials.q6.d + "," + $k[0].pace.dials.q7.a + "," + $k[0].pace.dials.q7.b + "," + $k[0].pace.dials.q7.c + "," + $k[0].pace.dials.q7.d + "," + $k[0].pace.dials.q8.a + "," + $k[0].pace.dials.q8.b + "," + $k[0].pace.dials.q8.c + "," + $k[0].pace.dials.q8.d + "," + $k[0].pace.dials.q9.a + "," + $k[0].pace.dials.q9.b + "," + $k[0].pace.dials.q9.c + "," + $k[0].pace.dials.q9.d + "," + $k[0].pace.dials.q10.a + "," + $k[0].pace.dials.q10.b + "," + $k[0].pace.dials.q10.c + "," + $k[0].pace.dials.q10.d + "," + $k[0].pace.dials.q11.a + "," + $k[0].pace.dials.q11.b + "," + $k[0].pace.dials.q11.c + "," + $k[0].pace.dials.q11.d + "," + $k[0].pace.dials.q12.a + "," + $k[0].pace.dials.q12.b + "," + $k[0].pace.dials.q12.c + "," + $k[0].pace.dials.q12.d + "," + $k[0].pace.dials.q13.a + "," + $k[0].pace.dials.q13.b + "," + $k[0].pace.dials.q13.c + "," + $k[0].pace.dials.q13.d + "," + $k[0].pace.dials.q14.a + "," + $k[0].pace.dials.q14.b + "," + $k[0].pace.dials.q14.c + "," + $k[0].pace.dials.q14.d + "," + $k[0].pace.dials.q15.a + "," + $k[0].pace.dials.q15.b + "," + $k[0].pace.dials.q15.c + "," + $k[0].pace.dials.q15.d + "," + $k[0].pace.dials.q16.a + "," + $k[0].pace.dials.q16.b + "," + $k[0].pace.dials.q16.c + "," + $k[0].pace.dials.q16.d + "," + $k[0].pace.dials.q17.a + "," + $k[0].pace.dials.q17.b + "," + $k[0].pace.dials.q17.c + "," + $k[0].pace.dials.q17.d + "," + $k[1]);
let _d6=0;
let _d7=new $Table(($k)=>"" + $k.seed + "," + $k.i + "," + $k.j + "," + $k.g + "," + $k.hourShift + "," + $k.pace.dayMinutes + "," + $k.pace.startHour + "," + $k.pace.weatherPace + "," + $k.pace.weatherStart + "," + $k.pace.dials.q0.a + "," + $k.pace.dials.q0.b + "," + $k.pace.dials.q0.c + "," + $k.pace.dials.q0.d + "," + $k.pace.dials.q1.a + "," + $k.pace.dials.q1.b + "," + $k.pace.dials.q1.c + "," + $k.pace.dials.q1.d + "," + $k.pace.dials.q2.a + "," + $k.pace.dials.q2.b + "," + $k.pace.dials.q2.c + "," + $k.pace.dials.q2.d + "," + $k.pace.dials.q3.a + "," + $k.pace.dials.q3.b + "," + $k.pace.dials.q3.c + "," + $k.pace.dials.q3.d + "," + $k.pace.dials.q4.a + "," + $k.pace.dials.q4.b + "," + $k.pace.dials.q4.c + "," + $k.pace.dials.q4.d + "," + $k.pace.dials.q5.a + "," + $k.pace.dials.q5.b + "," + $k.pace.dials.q5.c + "," + $k.pace.dials.q5.d + "," + $k.pace.dials.q6.a + "," + $k.pace.dials.q6.b + "," + $k.pace.dials.q6.c + "," + $k.pace.dials.q6.d + "," + $k.pace.dials.q7.a + "," + $k.pace.dials.q7.b + "," + $k.pace.dials.q7.c + "," + $k.pace.dials.q7.d + "," + $k.pace.dials.q8.a + "," + $k.pace.dials.q8.b + "," + $k.pace.dials.q8.c + "," + $k.pace.dials.q8.d + "," + $k.pace.dials.q9.a + "," + $k.pace.dials.q9.b + "," + $k.pace.dials.q9.c + "," + $k.pace.dials.q9.d + "," + $k.pace.dials.q10.a + "," + $k.pace.dials.q10.b + "," + $k.pace.dials.q10.c + "," + $k.pace.dials.q10.d + "," + $k.pace.dials.q11.a + "," + $k.pace.dials.q11.b + "," + $k.pace.dials.q11.c + "," + $k.pace.dials.q11.d + "," + $k.pace.dials.q12.a + "," + $k.pace.dials.q12.b + "," + $k.pace.dials.q12.c + "," + $k.pace.dials.q12.d + "," + $k.pace.dials.q13.a + "," + $k.pace.dials.q13.b + "," + $k.pace.dials.q13.c + "," + $k.pace.dials.q13.d + "," + $k.pace.dials.q14.a + "," + $k.pace.dials.q14.b + "," + $k.pace.dials.q14.c + "," + $k.pace.dials.q14.d + "," + $k.pace.dials.q15.a + "," + $k.pace.dials.q15.b + "," + $k.pace.dials.q15.c + "," + $k.pace.dials.q15.d + "," + $k.pace.dials.q16.a + "," + $k.pace.dials.q16.b + "," + $k.pace.dials.q16.c + "," + $k.pace.dials.q16.d + "," + $k.pace.dials.q17.a + "," + $k.pace.dials.q17.b + "," + $k.pace.dials.q17.c + "," + $k.pace.dials.q17.d);
let _d8=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("frontGetsUp",1.600000023841858,0,3,"how many wind levels the wind gets up by in the minutes before a cold front\u0027s squall, its warning in the dark and in fog (0 takes the warning away)","front warns {0:0.#}",0.20000000298023224,null,NaN);
let _d9=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("gustFront",600,0,1500,"how far ahead of its rain a storm\u0027s wind runs out, in metres (0: the wind comes with the rain)","gust front {0:0} m",100,null,NaN);
let _da=null;
let _db=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("seaBreeze",2,0,4,"the sea breeze\u0027s strength at most, in wind levels (0 takes it away)","sea breeze {0:0.#}",0.5,null,NaN);
let _dc=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("landBreeze",3,0,4,"the land breeze\u0027s strength at most, in wind levels (0 takes it away)","land breeze {0:0.#}",0.5,null,NaN);
let _dd=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("breezeKm",6,0,50,"how far out from the shore the breezes reach, in km: whole for the first quarter, gone at it","out {0:0.#} km",0.5,null,NaN);
let _de=_bi("seaBreezeFrom",11,"the hour the sea breeze begins");
let _df=_bi("seaBreezeMost",15,"the hour the sea breeze is strongest");
let _dg=_bi("seaBreezeTo",20,"the hour the sea breeze ends");
let _dh=_bi("landBreezeFrom",21,"the hour the land breeze begins");
let _di=_bi("landBreezeMost",5.5,"the hour the land breeze is strongest");
let _dj=_bi("landBreezeTo",11,"the hour the land breeze ends");
let _dk=null;
let _dl=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("moonStart",6.5,0,8,"days into the moon\u0027s month of eight at the world\u0027s first midnight (0 a full moon, 4 none)","moon {0:0.#}",0.5,null,NaN);
let _dm=[1,0.800000011920929,0.6000000238418579,0.5,0.4000000059604645,0.20000000298023224];
let _dn=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinDay",0,0,100000,"the day of the world\u0027s clock the storm that ruins the village begins its signs (0 never)",null,0,null,NaN);
let _do=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinSignDays",3,0.25,30,"how many days the signs of the storm that ruins the village last",null,0,null,NaN);
let _dp=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinRise",3,0,15,"how many minutes the storm that ruins the village rises from its wall to its height",null,0,null,NaN);
let _dq=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinHeight",5,1,30,"how many minutes its height lasts before the eye",null,0,null,NaN);
let _dr=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinEye",3,1,15,"how many minutes its eye is still",null,0,null,NaN);
let _ds=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinSecond",4,1,30,"how many minutes its second height lasts, the wind from the other side",null,0,null,NaN);
let _dt=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinTail",7,0.5,30,"how many minutes its tail takes to die away to rain",null,0,null,NaN);
let _du=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinPushes",3,1,9,"how many great pushes its height has",null,0,null,NaN);
let _dv=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinPushesAfter",2,1,9,"how many great pushes its second height has",null,0,null,NaN);
let _dw=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinWall",0.800000011920929,0.30000001192092896,1,"its wind at the wall, as a share of its height\u0027s",null,0,null,NaN);
let _dx=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("ruinLull",0.6499999761581421,0.20000000298023224,1,"its wind in the lull between two pushes, as a share of a push\u0027s",null,0,null,NaN);
let _dy=[_dp,_dq,_dr,_ds,_dt,_du,_dv,_dw,_dx];
let _dz=[1,4,8,13,20,28,37];
let _e0=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("showers",0.800000011920929,0,1,"the share of the sea\u0027s places with a shower on a showery afternoon (0 takes them away)","showers {0:0.##}",0.05000000074505806,null,NaN);
let _e1=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("showerKm",3.5,2,20,"how far apart the places are that may have one, in km","{0:0.#} km apart",1,null,NaN);
let _e2=null;
let _e3=null;
let _e4=null;
let _e5=((Math.asin((Math.sin(0.1308996938995747)/ Math.cos(0.2617993877991494)))*12)/ 3.141592653589793);
let _e6=_2t("-storm-line-only");
let _e7=(_e6||_2t("-storm-line"));
let _e8=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("stormDays",2.25,0.05000000074505806,100,"days between storms over a place","storm every {0:0.##} d",[0.5,0.75,1,1.5,2,2.25,3,5,10],0,NaN);
let _e9=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("stormMinutes",4,0.5,60,"how long one is overhead, in minutes","lasts {0:0.#} min",1,null,NaN);
let _ea=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("signMinutes",15,1,60,"how long its warning signs come before it, in minutes","signs {0:0.#} min",1,null,NaN);
let _eb=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("quietDays",1,0,100,"the quiet start: days of the seed\u0027s weather before the first","quiet {0:0.#} d",0.5,null,NaN);
let _ec=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("greatShare",0.20000000298023224,0,1,"the share of storms that are great","great {0:0.##}",0.05000000074505806,null,NaN);
let _ed=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("stormDial",1,0,2,"scales every storm\u0027s size (0.5 makes the great ones middling, 0 leaves only rain)","dial x{0:0.##}",0.25,null,NaN);
let _ee=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("swellStrength",1,0,2,"scales the swell\u0027s height, its length kept (1 the swell as made, 0 none: the sea only as the wind makes it)","swell x{0:0.##}",0.25,null,NaN);
let _ef=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("seasKm",56,0,500,"how far the stormy seas\u0027 middle is from the home island\u0027s, in km",null,0,null,NaN);
let _eg=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("seasWideKm",12,0,200,"how wide the stormy seas are, in km",null,0,null,NaN);
let _eh=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("seasShare",0.800000011920929,0,0.949999988079071,"how much of the time a storm is overhead in the stormy seas (0 takes them away)","seas {0:0.##}",0.10000000149011612,null,NaN);
let _ei=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("seasGreat",0.699999988079071,0,1,"the share of great storms in the stormy seas",null,0,null,NaN);
let _ej=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("homeKm",6,0,200,"how far from the home island\u0027s middle no storm comes overhead, in km","home {0:0.#} km",1,null,NaN);
let _ek=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("homeFadeKm",4,0,100,"how far past that the calm fades out, in km","fades {0:0.#} km",1,null,NaN);
let _el=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("homeShare",0,0,1,"how stormy the home waters are against anywhere else (1 makes them like anywhere else)","stormy {0:0.##}",0.25,null,NaN);
let _em=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("homeSightKm",44,0,200,"how far from the home island\u0027s middle the storms come at one time together, so its horizon is clear between them, in km (0 lets each come at its own)",null,0,null,NaN);
let _en=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("laneKm",4,0,50,"how far either side of the line from home to the nearest great city no storm comes overhead, in km","lane {0:0.#} km",1,null,NaN);
let _eo=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("laneFadeKm",4,0,50,"how far past that the lane\u0027s calm fades out, in km","fades {0:0.#} km",1,null,NaN);
let _ep=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("laneShare",0,0,1,"how stormy the home lane is against anywhere else (1 makes it like anywhere else)","stormy {0:0.##}",0.25,null,NaN);
let _eq=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("stormsAtHome",0,0,1,"ordinary storms come over the home waters every few evenings, with the fronts (0 none; 1 when no number is given)","at home {0:0}",1,1,null);
let _er=new $Table(($k)=>"" + $k.seed + "," + $k.day + "," + $k.hour + "," + $k.pace + "," + $k.sun + "," + $k.nights + "," + $k.fair + "," + $k.start);
let _es=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("slowSun",1,1,4,"how many times slower the sun goes within 7.5 degrees of the horizon, the day as long as before (1: not at all; 3 when no number is given)","slow sun {0:0.#}",1,3,null);
let _et=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("shortNights",1,1,3,"how many times as fast the deep night goes as the deep day, the whole day as long as before (1: just as fast; 1.6 when no number is given)","short nights {0:0.#}",0.20000000298023224,1.600000023841858,null);
let _eu=new _1h().$new(0,300);
let _ev=$f($f(56100 - _eu.y)/ 1000);
let _ew=[0,12,30,_ev,86,120];
let _ex=[(-4),3,15,29,34,36];
let _ey=[(-12),(-3),8,23,25,26];
let _ez=[(-1.5),0,10,26,28,29];
let _f0=[0,0.3333333432674408,0.550000011920929,0.75,0.800000011920929,1];
let _f1=[2.5999999046325684,3,3.799999952316284,5.050000190734863,5.5,5.900000095367432];
let _f2=[2.5999999046325684,3,3.799999952316284,5.050000190734863,5.050000190734863,5.829999923706055];
let _f3={};
let _f4=null;
let _f5=null;
let _f6=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("beltTrade",2.200000047683716,0,4,"the trade belts\u0027 wind, in wind levels (with beltReturn 0, or beltShare 0, no belts)","trade belt {0:0.#}",0.20000000298023224,null,NaN);
let _f7=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("beltReturn",1.7999999523162842,0,4,"the return belts\u0027 wind, in wind levels","return belt {0:0.#}",0.20000000298023224,null,NaN);
let _f8=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("beltShare",0.6499999761581421,0,1,"how much of the weather\u0027s own wind\u0027s place the belt takes outside storms (0 takes the belts away)","belt takes {0:0.##}",0.05000000074505806,null,NaN);
let _f9=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("beltKm",19,8,40,"how wide a belt is, in km, each world\u0027s 3 km either way by its seed","belts {0:0.#} km",1,null,NaN);
let _fa=null;
let _fb=[0,0.5,1,2,5,10,20,38,60,100,200,300,600,1000,2000,4000,6371,20000];
let _fc=new _1s().$new_String_Single_Single_Single_String_String_Single_Singles_Single("worldRadiusKm",2000,0,20000,"the world\u0027s radius in the drawing, in km: how fast the sea falls away and how far the horizon is (0 flat); the boats and the waves stay flat","world {0:#,0.#\u0027 km\u0027;;\u0027flat\u0027}",_fb,0,NaN);
export const TomorrowsKite$={Latitude:15,Now:_8t,Tomorrow:_8w,StormsSeen:_8v,Rise:_8u};
export const StormsAfar$={Most:4};
export const WeatherCells_Systems$={MostLows:48,MostHighs:48,MostCells:160,fresh:()=>new _1p()};
export const PaceSettings$={get Default(){return _4v();},fresh:()=>new _o()};
export const Vector2$={make:(...a)=>new _1h().$new(...a),fresh:()=>new _1h()};
export const Vector4$={fresh:()=>new _1j()};
export const Sky$={SunDirection_Single_Single:_5y,SunDirection_Single_Single_Single:_5z,fresh:()=>new _v()};
export const SkyFaces$={FillPlan:_60};
export const IslandsSeen$={Fill:_4a};
export const LaneEnds$={AsFound:_4u,fresh:()=>new _l()};
export const IslandBounds$={make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const IslandSeen$={make:(...a)=>new _i().$new(...a),fresh:()=>new _i()};
export const WeatherAhead$={DayBegins:_ab};
