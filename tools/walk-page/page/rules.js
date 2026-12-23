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
constructor(){this.at=new _h();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _1();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _2{
constructor(){}
}
class _3{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _4{
constructor(){this.before=new _h();this.stand=new $Table();this.stepped=false;this.wished=new _h();}
Given(a){let $1,$2,$3;{let b;let c=0;
if(($2=this.stand.read(a,($1={v:null}),null),(b=$1.v),$2)){{let d=0;
for(;(d<b.at.length);(d=(d + 1|0))){(c=($3=$at(b.room,d).given,((c>$3)?c:$3)));
}}
}return c;
}
}
Stand(a,e,f){let $1,$2;{let b;if(((e==null)||(e.length===0))){this.stand.delete(a);
return;
}
if(!($2=this.stand.read(a,($1={v:null}),null),(b=$1.v),$2)){this.stand.set(a,(b=new _6()));
}(b.at=e);
(b.faces=f);
if((b.room.length<e.length)){(b.room=$sized(b.room,e.length,()=>new _5(),true));
}}
}
Step(e,g,h,i,j){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return g;
}let k=new _g().$new(g.x,g.z).magnitude;
let l=((this.stepped&&(k>9.999999747378752E-06))&&(new _g().$new($f(e.x - this.before.x),$f(e.z - this.before.z)).magnitude<$f(0.30000001192092896*new _g().$new(this.wished.x,this.wished.z).magnitude)));
let m=null;
for(let b of this.stand.values()){{{let d=0;
for(;(d<b.at.length);(d=(d + 1|0))){let n=$at(b.room,d);
if((n.met&&l)){(n.stuck=$f(n.stuck + h));
if(((n.stuck>0.10000000149011612)&&!n.turned)){($1=[true,(-n.side|0),0],(n.turned=$1[0]),(n.side=$1[1]),(n.stuck=$1[2]));
}else{if((n.turned&&((m??(m=((j==null)||j(_2d(g,k)))))===true))){(n.given=($2=$f(n.given + $f(h /((n.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!n.met){($3=[($4=$f(n.given - $f(h / 1.2000000476837158)),((0>$4)?0:$4)),0,(n.turned&&(n.given>0))],(n.given=$3[0]),(n.stuck=$3[1]),(n.turned=$3[2]));
}}(n.met=false);
}
}
}}
($5=[e,g,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let o=0;
for(;(o<2);(o=(o + 1|0))){for(let b of this.stand.values()){{{let d=0;
for(;(d<b.at.length);(d=(d + 1|0))){let n=$at(b.room,d);
if((Math.abs($f($at(b.at,d).y - e.y))>1.399999976158142)){continue;
}if((b.faces !=null)){let p=$at(b.faces,d);
(g=_z(e,g,p.at,($6=$f($f(p.at.y - e.y)- i),$7=n.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_1r($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*h),n));
}
(g=_z(e,g,$at(b.at,d),$f(0.46000000834465027*_1r($f(2 - n.given))),$f(2*h),n));
}
}
}}
}}
return g;
}
}
}
class _5{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _5();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _6{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _5());}
}
class _7{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _7();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _8{
constructor(){this.canopies=[];this.rooms=[];}
}
class _9{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _9();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(q){{let r=this.Inside(q);
return((((Math.abs($at(r,0))<=$at(this.size,0))&&(Math.abs($at(r,2))<=$at(this.size,2)))&&($at(r,1)>=(-0.3)))&&($at(r,1)<=$at(this.size,1)));
}
}
Inside(q){{let s=($at(q,0)- $at(this.at,0));
let t=($at(q,2)- $at(this.at,2));
return [((s*this.cos)-(t*this.sin)),($at(q,1)- $at(this.at,1)),((s*this.sin)+(t*this.cos))];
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
class _a{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _b{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _c{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _d{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _d();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _e{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _e();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _f{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _f();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(n,y,z,A){{(this.r=n);
(this.g=y);
(this.b=z);
(this.a=A);
}
return this;}
get linear(){let $1,$2,$3;{return new _f().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _g{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _g();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let B=this.magnitude;
if((B>9.999999747378752E-06)){this.$set(_28(this.$copy(),B));
}else{this.$set(_29());
}}
}
$new(s,C){{(this.x=s);
(this.y=C);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let D=new _g().$new(this.x,this.y);
D.Normalize();
return D;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _h{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _h();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(s,C,t){{(this.x=s);
(this.y=C);
(this.z=t);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _i{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _i();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(E){let $1,$2;{let A=($1=$f($f(Math.abs($f(this.x - E.x))- this.w)- E.w),((0>$1)?0:$1));
let z=($2=$f($f(Math.abs($f(this.y - E.y))- this.h)- E.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(A*A)+ $f(z*z))));
}
}
In(F){{return(($f(Math.abs(this.x)- this.w)<$f(F*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(E){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(E.x + E.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(E.x - E.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(E.y + E.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(E.y - E.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _j{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _k{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _k();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _l{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _m{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _m();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _n{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _h();this.hem=0;this.placed=false;this.pos=new _g();this.share=0;this.side=0;this.size=(-1);this.x=new _o();this.xs=[];this.y=new _o();this.ys=[];}
Best(G,H,I){let $1,$2,$3,$4;{$sorts(G,((A,z)=>{{return $less(A[0],z[0]);
}
}));
let J=Infinity;
{let d=0;
for(;((d<G.length)&&(d<10));(d=(d + 1|0))){let e,z,K,L;let M=$f($at(G,d)[0] +((($1=I)==null?null:$1($at(G,d)[1]))??0));
if((M>=J)){continue;
}(J=M);
($2=$at(G,d),(e=$2[1]),(z=$2[2]),(K=$2[3]),(L=$2[4]));
($3=[z,K,L],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_2q(e.x,e.w,H.x,H.w),_2q(e.y,e.h,H.y,H.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(N,O,P,H,Q,R,I){let $1;{let G=[];
for(let z of _2n(N,$f($f($f($f(P.aspect - 0.07999999821186066)*O)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let K of _2z){{let b,S;if(((K<1)&&($f(R*K)<0.025974001735448837))){continue;
}($1=this.Sized(z,R,K,O,P.aspect),(b=$1[0]),(S=$1[1]));
this.Weigh(G,z,b,S,K,H,Q,P.aspect);
}
}
}}
this.Best(G,H,I);
}
}
Hang(b,S,P,T,f,h){let $1,$2,$3,$4,$5,$6,$7;{let H=P.Box(T.at,_2y,T.size);
if((!this.placed||(this.aspect !==P.aspect))){let G=[];
this.Weigh(G,null,b,S,1,H,f,P.aspect);
if((G.length===0)){return null;
}this.Best(G,H,null);
(this.aspect=P.aspect);
}
let U=this.Keep(new _g().$new(($1=this.x,$2=H.x,$3=H.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + b)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=H.y,$6=H.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + S)+ $4.gap))):$f($5 + $f($4.gap*$6))))),b,S,H,f,P.aspect);
(this.pos=(this.placed?_23(this.pos,U,$f(1 - $f(Math.exp($f((-5)*h))))):U));
(this.placed=true);
let e=this.Keep(this.pos,b,S,H,f,P.aspect);
return($7=new _i(),($7.x=e.x),($7.y=e.y),($7.w=b),($7.h=S),($7.ahead=H.ahead),($7.far=H.far),($7.much=1),$7);
}
}
Keep(U,b,S,H,Q,F){let $1,$2,$3,$4,$5;{let V=($1=$f($f($f(F*0.5)- 0.03999999910593033)- b),((0>$1)?0:$1));
let W=($2=$f(0.46000000834465027 - S),((0>$2)?0:$2));
let X=($3=new _i(),($3.x=_1p(U.x,(-V),V)),($3.y=_1p(U.y,(-W),W)),($3.w=b),($3.h=S),$3);
if((_2p(X,Q)<=0)){return new _g().$new(X.x,X.y);
}this.Rooms(b,S,H,Q,F,X);
let J=Infinity;
let Y=new _g().$new(X.x,X.y);
for(let Z of this.xs){{for(let aa of this.ys){{let ab=_2p(($4=new _i(),($4.x=Z),($4.y=aa),($4.w=b),($4.h=S),$4),Q);
let M=$f($f($f(ab*4000)+((ab>0)?60:0))+ new _g().$new($f(Z - X.x),$f(aa - X.y)).magnitude);
if((M<J)){($5=[M,new _g().$new(Z,aa)],(J=$5[0]),(Y=$5[1]));
}}
}
}}
return Y;
}
}
PlaceLine(N,O,P,T,f,u,h,I){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let b,S,ac;(this.head=((this.placed&&(($1=_2c(T.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_2b(this.head,T.at,$f(1 - $f(Math.exp($f((-9)*h))))):T.at));
let H=P.Box(this.head,_2y,T.size);
let Q=f;
let ad=P.Box(T.at,_2x,$f(T.size*1.1200000047683716));
(ad.much=3);
if((($f(Math.abs(ad.x)- ad.w)<$f(P.aspect*0.5))&&($f(Math.abs(ad.y)- ad.h)<0.5))){Q.push(ad.$copy());
}let R=($2=$at(_2u,_1q(u,0,(_2u.length - 1|0))),_1p($f($f(0.05999999865889549*$2)/ $f($f(2*($3=H.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*P.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==P.aspect))||(this.size !==u))){this.Choose(N,O,P,H,Q,R,I);
}($5=[u,P.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,R,this.share,O,P.aspect),(b=$6[0]),(S=$6[1]),(ac=$6[2]));
(this.em=ac);
let U=this.Keep(new _g().$new(($7=this.x,$8=H.x,$9=H.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + b)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=H.y,$12=H.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + S)+ $10.gap))):$f($11 + $f($10.gap*$12))))),b,S,H,Q,P.aspect);
if(!this.placed){(this.pos=U);
}(this.placed=true);
let ae=((_27(U,this.pos).magnitude<0.029999999329447746)?U:_23(this.pos,U,$f(1 - $f(Math.exp($f((-14)*h))))));
(this.pos=this.Keep(ae,b,S,H,Q,P.aspect));
return($13=new _i(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=b),($13.h=S),($13.ahead=H.ahead),($13.far=H.far),($13.much=1),$13);
}
}
Rooms(b,S,H,Q,F,af){let $1;{let ag;const ah=(D)=>{{this.xs.push(_1p(D,(-V),V));
return;
}
};
const ai=(D)=>{{this.ys.push(_1p(D,(-W),W));
return;
}
};
const aj=(z)=>{{{let L=(-1);
for(;(L<2);(L=(L + 2|0))){ah($f(z.x + $f($f(L)*$f($f(z.w + b)+ 0.012000000104308128))));
ai($f(z.y + $f($f(L)*$f($f(z.h + S)+ 0.012000000104308128))));
}
}
return;
}
};
let V=$f($f($f(F*0.5)- 0.03999999910593033)- b);
let W=$f(0.46000000834465027 - S);
(this.xs.length=0);
(this.ys.length=0);
if(((V<0)||(W<0))){return;
}aj(H);
ah(H.x);
ai($f(H.y - $f(0.6000000238418579*H.h)));
ai(H.y);
ai($f(H.y + $f(0.5*H.h)));
for(let z of Q){{aj(z);
}}
if(($1=af,($1 !=null&&((ag=$1),true)))){ah(ag.x);
ai(ag.y);
}
{let K=(-2);
for(;(K<3);(K=(K + 1|0))){ah($f($f($f(K)*0.5)*V));
ai($f($f($f(K)*0.5)*W));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(z,R,K,O,F){let $1,$2,$3;{let ac=$f(($3=($1=$f(R*K),$2=$f($f($f(F - 0.07999999821186066)/ $f(z.wide + $f(2*this.hem)))*O),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ O);
return [$f($f($f(z.wide*0.5)+ this.hem)*ac),$f($f($f($f($f(z.lines)*1.2400000095367432)*0.5)+ this.hem)*ac),ac];
}
}
Weigh(G,z,b,S,K,H,Q,F){let $1,$2,$3;{this.Rooms(b,S,H,Q,F,null);
for(let Z of this.xs){{for(let aa of this.ys){{let e=($1=new _i(),($1.x=Z),($1.y=aa),($1.w=b),($1.h=S),($1.ahead=H.ahead),($1.far=H.far),$1);
let ab=_2p(e,Q);
let L=(($f(Z - b)>=$f(H.x + H.w))?1:(($f(Z + b)<=$f(H.x - H.w))?(-1):0));
let ak=($f(aa + S)<=$f(H.y - $f(H.h*0.5)));
let X=(H.far<1.7000000476837158);
let M=$f($f($f($f($f($f($f($f($f($f($f(ab*4000)+((ab>0)?60:0))+ $f(e.Apart(H)*7))+ $f(($2=$f($f(2*b)- $f(F*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((z==null)?0:$f($f($f(($3=(z.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(z.uneven*0.30000001192092896))))+ $f($f(1 - K)*3))+((L !==0)?$f(Math.abs($f(aa - H.y))*0.800000011920929):(ak?0.1599999964237213:0.10000000149011612)))+(((X&&(L===0))&&!ak)?6:0))+(((X&&(L !==0))&&($f(aa - S)>H.y))?2:0))-(((L !==0)&&(((H.x>0)?(-1):1)===L))?0.05000000074505806:0))+ $f(Math.abs(Z)*0.05000000074505806));
G.push([M,e,z,K,L]);
}
}
}}
}
}
}
class _o{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _o();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(al,z,am){{return((this.s !==0)?$f(z + $f($f(this.s)*$f($f(am + al)+ this.gap))):$f(z + $f(this.gap*am)));
}
}
}
class _p{
constructor(){this.ahead=new _h();this.aspect=0;this.eye=new _h();this.right=new _h();this.tall=0;this.up=new _h();}
$copy(){const o=new _p();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(e,al,u){let $1,$2,$3,$4,$5;{let an=_2c(e,this.eye);
let ao=_2a(an,this.ahead);
let s=_2a(an,this.right);
let C=_2a(an,this.up);
let K=$f(u / $f($f(2*this.tall)*($1=$f(ao - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let z=($2=new _i(),($2.w=$f(al.x*K)),($2.h=$f(al.y*K)),($2.ahead=ao),($2.far=$f(Math.sqrt($f($f($f(an.x*an.x)+ $f(an.y*an.y))+ $f(an.z*an.z))))),($2.much=1),$2);
if((ao>0.11999999731779099)){($3=[$f(s / $f($f(ao*2)*this.tall)),$f(C / $f($f(ao*2)*this.tall))],(z.x=$3[0]),(z.y=$3[1]));
}else{($4=[((s<0)?(-9):9),_1p($f(C / $f($f(($5=Math.abs(s),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(z.x=$4[0]),(z.y=$4[1]));
}return z;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(ap,aq,ar,as_,at,F){let $1;{($1=[ap,aq,ar,as_,at,F],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _q(e,au,av){{let aw=new _g().$new($f(e.x - au.x),$f(e.z - au.z));
let ax=$f(Math.atan2(aw.x,aw.y));
let J=$f(aw.magnitude + 0.03999999910593033);
{let K=0;
for(;(K<2);(K=(K + 1|0))){for(let A of _2r){{let H=_24(new _g().$new($f(Math.sin($f(ax + A))),$f(Math.cos($f(ax + A)))),((K===0)?0.44999998807907104:0.30000001192092896));
if((((_25(aw,H).magnitude>J)&&av($f(e.x + $f(H.x*0.5)),$f(e.z + $f(H.y*0.5))))&&av($f(e.x + H.x),$f(e.z + H.y)))){return H;
}}
}
}}
return null;
}
}
function _r(e,ay,az,au){{let aA=new _g().$new($f(au.x - e.x),$f(au.z - e.z));
let aB=aA.magnitude;
if(((((aB>2.3499999046325684)||(Math.abs($f(au.y - e.y))>1.600000023841858))||(_22(aA,ay)<=0))||(Math.abs($f($f(aA.x*ay.y)- $f(aA.y*ay.x)))>=0.8999999761581421))){return 1;
}return _1r($f($f($f(aB - 1.2000000476837158)- $f(az*0.029999999329447746))/ 0.5499999523162842));
}
}
function _s(aC,ag,aD,aE){let $2,$3,$4;{const aF=()=>{let $1;{return $f(ag.syllable*$f(1 + $f(ag.spread*$f($f(2*aE(($1=aG,(aG=($1 + 1|0)),$1)))- 1))));
}
};
let aH=[];
let aI=ag.before;
let aG=0;
{let K=0;
for(;(K<$i(ag.lead));(K=(K + 1|0))){let aJ=aF();
aH.push(($2=new _3(),($2.at=aI),($2.seconds=aJ),($2.pitch=aD),($2.loud=$f(ag.loud*0.5)),$2));
(aI=$f(aI + aJ));
}
}
if((ag.lead>0)){(aI=$f(aI + ag.leadGap));
}let aK=_v(aC);
let aL=0;
{let aM=0;
for(;(aM<aK.length);(aM=(aM + 1|0))){let aN,aO;($3=$at(aK,aM),(aN=$3[0]),(aO=$3[1]));
let aP=0;
for(let b of aN){{(aP=(aP + _x(b)|0));
}}
let e=0;
{let aQ=0;
for(;(aQ<aN.length);(aQ=(aQ + 1|0))){let aR=_x($at(aN,aQ));
let aS=_w($at(aN,aQ));
let aT=((aR===1)&&_t($at(aN,aQ)));
{let K=0;
for(;(K<aR);(K=(K + 1|0)),(e=(e + 1|0))){let aJ=aF();
let aU=((ag.stress==="first")?(K===0):((ag.stress==="last")?(K===(aR - 1|0)):false));
let aV=((aP - 1|0)- e|0);
let aW=aD;
if((aO&&(aV<2))){(aW=$f(aW + $f($f(ag.question*$f((2 - aV|0)))/ 2)));
}else{if((!aO&&(aV<3))){(aW=$f(aW + $f($f(ag.fall*$f((3 - aV|0)))/ 3)));
}}let aX=$f($f(ag.loud*((aU||(ag.stress==="even"))?1:0.75))*((Math.imul(e,2)>=aP)?ag.second:1));
aH.push(($4=new _3(),($4.at=aI),($4.seconds=aJ),($4.pitch=aW),($4.loud=aX),($4.stressed=aU),($4.small=aT),($4.ends=(aV===0)),($4.word=aL),($4.sentence=aM),($4.onset=$at(aS,K)[0]),($4.vowel=$at(aS,K)[1]),$4));
(aI=$f(aI + aJ));
}
}
(aL=(aL + 1|0));
if((aQ<(aN.length - 1|0))){(aI=$f(aI + ag.wordGap));
if(_12($at(aN,aQ))){(aI=$f(aI + ag.afterNumber));
}}
}
}
if((aM<(aK.length - 1|0))){(aI=$f(aI + ag.sentenceGap));
}}
}
return aH;
}
}
function _t(aY){{return Murmur_smallWords.has($trim($lower(aY),[46,44,63,33,59,58,39]));
}
}
function _u(aH){let $1;{return((aH.length===0)?0:($1=$at(aH,(aH.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _v(aZ){{let G=[];
let aC=[];
for(let ba of aZ.split($char(32))){{if((ba.length===0)){continue;
}if((_x(ba)>0)){aC.push(ba);
}let bb=$code(ba,(ba.length - 1|0));
if((((bb===46)||(bb===63))||(bb===33))){if((aC.length>0)){G.push([aC,(bb===63)]);
}(aC=[]);
}
}
}
if((aC.length>0)){G.push([aC,false]);
}return G;
}
}
function _w(aY){{let G=[];
for(let bc of $lower(aY).split($char(45))){{let U=_x(bc);
let aw=G.length;
let bd=32;
let be=32;
for(let bf of $chars(bc)){{if(!$letter(bf)){continue;
}if(("aeiouy".indexOf($char(bf))<0)){(bd=bf);
}else{if(("aeiouy".indexOf($char(be))<0)){if(((G.length - aw|0)<U)){G.push([bd,bf]);
}(bd=32);
}
}(be=bf);
}
}
{while((((G.length - aw|0)<U))){G.push([bd,101]);
}}
}
}
return G;
}
}
function _x(aY){{let aG=0;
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
}(aG=(aG + Math.max(1,bg)|0));
}
}
return aG;
}
}
function _y(s){{(s=_1r(s));
return $f($f(s*s)*$f(3 - $f(2*s)));
}
}
function _z(e,g,bk,bl,bm,n){let $1,$2;{let aw=new _g().$new($f(e.x - bk.x),$f(e.z - bk.z));
let H=new _g().$new(g.x,g.z);
let bn=aw.magnitude;
let bo=H.sqrMagnitude;
if((((bl<=0)||(bo<1.000000013351432E-10))||(_22(aw,H)>=0))){return g;
}let bp=_1r($f((-_22(aw,H))/ bo));
let J=_25(aw,_24(H,bp)).magnitude;
let bq=($1=$f(bn + bm),((bl<$1)?bl:$1));
if((J>=$f(bq - 9.999999747378752E-06))){return g;
}(n.met=true);
let ax=((bn>9.999999747378752E-05)?_28(aw,bn):_26(H.normalized));
let br=new _g().$new(ax.y,(-ax.x));
let az=H.magnitude;
let bs=_22(H,br);
if(((n.side===0)||(!n.turned&&(Math.abs(bs)>$f(0.30000001192092896*az))))){(n.side=((bs<0)?(-1):1));
}if(($f(bs*$f(n.side))<$f(0.800000011920929*az))){(bs=$f($f(0.800000011920929*az)*$f(n.side)));
}let aA=_25(aw,_24(br,bs));
if((aA.magnitude<bq)){(aA=_24(aA.normalized,bq));
}let bt=_27(aA,aw);
let c=($2=((bn<bl)?bm:0),((az>$2)?az:$2));
if((bt.magnitude>c)){(bt=_24(bt.normalized,c));
}return new _h().$new_Single_Single_Single(bt.x,g.y,bt.y);
}
}
function _10(bu){{return $f(0.46000000834465027*_1r($f(2 - bu)));
}
}
function _11(as_,bu){let $1,$2,$3,$4;{let bv=$f(Math.sqrt(($1=$f(0.5625 - $f(as_*as_)),((0>$1)?0:$1))));
let bw=$f(0.5600000023841858*($2=$f(bv / 0.75),((1<$2)?1:$2)));
return((bu<=1)?($3=$f($f(bv + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(bw - $3)*_1r(bu)))):$f(bw*($4=$f(2 - bu),((0>$4)?0:$4))));
}
}
function _12(aY){{let b=$lower($trim(aY,[46,44,63,33,59,58]));
for(let bc of b.split($char(45))){{if(((bc.length>0)&&((((_2s.indexOf(bc)>0)||(_2t.indexOf(bc)>1))||(bc==="hundred"))||(bc==="thousand")))){return true;
}}}
return false;
}
}
function _13(bx,by){let $1,$2,$3;{let Y=(-1);
let bz=0;
{let d=0;
for(;(d<bx.canopies.length);(d=(d + 1|0))){let bf=$at(bx.canopies,d);
if(($at(bf,1)<($at(by,1)+ 1))){continue;
}let bA=Math.max(0,Math.min(1,((1.25 -(($1=($at(bf,0)- $at(by,0)),$2=($at(bf,2)- $at(by,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(bf,3)))/ 0.65)));
if((bA>bz)){($3=[d,bA],(Y=$3[0]),(bz=$3[1]));
}}
}
return [Y,bz];
}
}
function _14(D){{return Math.max(0,Math.min(1,D));
}
}
function _15(n,A,z,bB,bC){let $1;{let q=n.Inside(A);
let r=n.Inside(z);
($1=[0,1],(bB.v=$1[0]),(bC.v=$1[1]));
{let d=0;
for(;(d<3);(d=(d + 1|0))){let bD=((d===1)?(-0.3):(-$at(n.size,d)));
let bE=$at(n.size,d);
let an=($at(r,d)- $at(q,d));
if((Math.abs(an)<1E-06)){if((($at(q,d)<bD)||($at(q,d)>bE))){return false;
}continue;
}
let L=((bD - $at(q,d))/ an);
let aI=((bE - $at(q,d))/ an);
(bB.v=Math.max(bB.v,Math.min(L,aI)));
(bC.v=Math.min(bC.v,Math.max(L,aI)));
}
}
return(bB.v<bC.v);
}
}
function _16(bF){{return(16000*Math.pow(0.02812499925494194,bF));
}
}
function _17(n,q){{let Y=9;
for(let an of n.doors){{(Y=Math.min(Y,_1a(an,q)));
}}
return Y;
}
}
function _18(bx,by,e){let $1,$2,$3;{let bG=0;
for(let n of bx.rooms){{let bB,bC;if(!($3=_15(n,by,e,($1={v:null}),($2={v:null})),(bB=$1.v),(bC=$2.v),$3)){continue;
}for(let aI of [bB,bC]){{if(((aI<=0)||(aI>=1))){continue;
}let bH=_17(n,[($at(by,0)+(($at(e,0)- $at(by,0))*aI)),($at(by,1)+(($at(e,1)- $at(by,1))*aI)),($at(by,2)+(($at(e,2)- $at(by,2))*aI))]);
if(n.Holds(by)){(bH=Math.min(bH,_17(n,by)));
}(bG=(bG +(0.35 +(0.65*Math.max(0,Math.min(1,((bH - 0.8)/ 2.6)))))));
}
}
if(((bG*0.75)>=1)){return 1;
}}
}
return(bG*0.75);
}
}
function _19(X,aB,an,bI){{if((an>=aB)){return 0;
}let bJ=Math.max(0,Math.min(1,((an -(aB*0.6))/(aB*0.4))));
return(((an<=X)?1:Math.pow((X / an),bI))*(1 -((bJ*bJ)*(3 -(2*bJ)))));
}
}
function _1a(A,z){{return Math.sqrt((((($at(A,0)- $at(z,0))*($at(A,0)- $at(z,0)))+(($at(A,1)- $at(z,1))*($at(A,1)- $at(z,1))))+(($at(A,2)- $at(z,2))*($at(A,2)- $at(z,2)))));
}
}
function _1b(s,t){{return Math.sqrt(((s*s)+(t*t)));
}
}
function _1c(bF){{return Math.pow(10,(((-12)*bF)/ 20));
}
}
function _1d(bK,bx,by,bL){let $10,$11,$12,$13,$14;{let bM,bz;const bN=(d,bP,bQ,bA)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let L=$at(bK.sounds,d);
let bl=(L.place==="round");
let bO=(bl||(L.place==="canopy"));
let e=(bl?by:_1h(bK,L,bP,(bQ??new _d()),by,bM,bx));
if((e==null)){return;
}let aX=((((L.level*bA)*((($1=bQ)==null?null:$1.loud)??1))*(bO?(bl?1:bz):_19(L.near,L.far,_1a(e,by),L.steep)))*(L.wind?($2=bL.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((aX<0.004)){return;
}let bF=(bO?(bR?0.75:0):_18(bx,by,e));
let bS=(((!bR&&(bM>=0))&&!bO)&&(($3=($at(e,0)- $at($at(bx.canopies,bM),0)),$4=($at(e,2)- $at($at(bx.canopies,bM),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(bx.canopies,bM),3)));
(aX=(aX*(Math.pow(10,(((-12)*bF)/ 20))*(bS?(1 +(0.25*bz)):1))));
if((aX<0.004)){return;
}let bT=(bO?0:(bR?0.12:(0.06 +((bS?0.3:0.1)*bz))));
G.push(($5=new _e(),($5.sound=d),($5.spot=bP),($5.k=((($6=bQ)==null?null:$6.k)??0n)),($5.stroke=(bQ !=null)),($5.clip=L.clip),($5.at=e),($5.loud=aX),($5.dull=bF),($5.wet=bT),($5.start=((($7=bQ)==null?null:$7.start)??0)),($5.pitch=((($8=bQ)==null?null:$8.pitch)??1)),($5.take=((($9=bQ)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_13(bx,by),(bM=$10[0]),(bz=$10[1]));
let bR=$list(bx.rooms).some((v)=>((n)=>{{return n.Holds(by);
}
})(v));
let G=[];
{let d=0;
for(;(d<bK.sounds.length);(d=(d + 1|0))){let L=$at(bK.sounds,d);
if((L.walks !=null)){continue;
}let bU=bK.clips.get(L.clip);
if(!Number.isNaN(L.when)){let bV;let bW=(($11=bL.evening,($11 !=null&&((bV=$11),true)))?(bV - L.when):(-Infinity));
if(((bW>(-0.25))&&(bW<$at($at(bU.takes,0),1)))){bN(d,0,($12=new _d(),($12.k=BigInt(bL.jumps)),($12.start=(bL.clock - bW)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
{let bP=0;
for(;(bP<((($13=L.at)==null?null:$13.length)??((($14=L.paths)==null?null:$14.length)??1)));(bP=(bP + 1|0))){if((bU.takes==null)){bN(d,bP,null,(_1i(L.hours,bL.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*bL.wet)):1)));
continue;
}
let bX=($most($list(bU.takes),((aI)=>{{return $at(aI,1);
}
}))*1.3);
for(let K of _1j(bK,d,bP,(bL.clock - bX),(bL.clock + 0.25),bL)){{if(((K.start +($at($at(bU.takes,K.take),1)/ K.pitch))>bL.clock)){bN(d,bP,K,1);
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
function _1e(bY,A,z,bZ){{{let S=(((((((Math.imul((bY>>>0),374761393)>>>0)^(Math.imul((A>>>0),668265263)>>>0))>>>0)^(Math.imul((z>>>0),1274126177)>>>0))>>>0)^(Math.imul((bZ>>>0),1103515245)>>>0))>>>0);
(S=(Math.imul(((S ^(S>>>15))>>>0),2246822519)>>>0));
(S=(Math.imul(((S ^(S>>>13))>>>0),3266489917)>>>0));
return(((S ^(S>>>16))>>>0)/ 4294967296);
}
}
}
function _1f(N,q){let $1;{let Y=$at(N,0);
let J=Infinity;
{let d=1;
for(;(d<N.length);(d=(d + 1|0))){let A=$at(N,(d - 1|0));
let z=$at(N,d);
let s=($at(z,0)- $at(A,0));
let C=($at(z,1)- $at(A,1));
let t=($at(z,2)- $at(A,2));
let ca=((s*s)+(t*t));
let aI=Math.max(0,Math.min(1,(((($at(q,0)- $at(A,0))*s)+(($at(q,2)- $at(A,2))*t))/((ca===0)?1:ca))));
let r=[($at(A,0)+(s*aI)),($at(A,1)+(C*aI)),($at(A,2)+(t*aI))];
let cb=_1a(r,q);
if((cb<J)){($1=[r,cb],(Y=$1[0]),(J=$1[1]));
}}
}
return Y;
}
}
function _1g(N,q){{return _1a(_1f(N,q),q);
}
}
function _1h(bK,L,bP,cc,by,bM,bx){{if((L.at !=null)){return $at(L.at,bP);
}if((L.line !=null)){return _1f(L.line,by);
}if((L.paths !=null)){let A=$at($at(L.paths,bP),0);
let z=$at($at(L.paths,bP),1);
return [($at(A,0)+(($at(z,0)- $at(A,0))*cc.along)),($at(A,1)+(($at(z,1)- $at(A,1))*cc.along)),($at(A,2)+(($at(z,2)- $at(A,2))*cc.along))];
}
if((bM<0)){return null;
}let bf=$at(bx.canopies,bM);
if((L.place !=="rim")){return [($at(bf,0)+(($at(by,0)- $at(bf,0))*0.6)),$at(bf,1),($at(bf,2)+(($at(by,2)- $at(bf,2))*0.6))];
}let ay=(Math.atan2(($at(by,2)- $at(bf,2)),($at(by,0)- $at(bf,0)))+(2.4*(_1k(bK.seed,BigInt(bM),cc.k,9)- 0.5)));
return [($at(bf,0)+(Math.cos(ay)*$at(bf,3))),($at(by,1)- 1.4),($at(bf,2)+(Math.sin(ay)*$at(bf,3)))];
}
}
function _1i(cd,ce){{if((cd==null)){return 1;
}let S=(((ce % 24)+ 24)% 24);
{let d=0;
for(;(d<cd.length);(d=(d + 1|0))){let A=$at(cd,d);
let z=$at(cd,$rem((d + 1|0),cd.length));
let bX=((($at(z,0)- $at(A,0))+ 24)% 24);
let bV=(((S - $at(A,0))+ 24)% 24);
if((bX===0)){(bX=24);
}if((bV<=bX)){return($at(A,1)+((($at(z,1)- $at(A,1))*bV)/ bX));
}}
}
return 0;
}
}
function _1j(bK,d,bP,aw,aA,bL){let $1,$2;{let L=$at(bK.sounds,d);
let cf=[];
let ad=BigInt((Math.imul(d,97)+ bP|0));
let cg=(($1=L.paths)==null?null:$at($1,bP));
let ao=((cg !=null)?(_1a($at(cg,0),$at(cg,1))/ L.pace):((L.bout !=null)?$at(L.bout,0):0));
let bl=((ao>0)?(ao +((L.rests>=0)?L.rests:$at(L.bout,1))):0);
let bA=((_1i(L.hours,bL.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*bL.wet)):1))*(L.stirred?bL.stirred:1));
let al=(bK.clips.get(L.clip).takes.length>>1);
let ch=((L.pitch !=null)?$at(L.pitch,0):0.95);
let O=((L.pitch !=null)?$at(L.pitch,1):1.06);
{let K=$l($dl(Math.floor((aw / L.every)))- 1n);
for(;((Number(K)*L.every)<=aA);(K=$l(K + 1n))){let ci=((Number(K)+(L.loose*_1k(bK.seed,ad,K,1)))*L.every);
if(((ci<aw)||(ci>aA))){continue;
}let bo=0;
let cj=_1k(bK.seed,ad,K,2);
if((bl>0)){let ck=(ci +(bl*_1k(bK.seed,ad,0n,3)));
let cl=$dl(Math.floor((ck / bl)));
(bo=((ck -(Number(cl)*bl))/ ao));
if((bo>1)){continue;
}if((_1k(bK.seed,ad,cl,4)<0.5)){(bo=(1 - bo));
}(cj=_1k(bK.seed,ad,cl,5));
}
if((cj>=bA)){continue;
}cf.push(($2=new _d(),($2.spot=bP),($2.k=K),($2.start=ci),($2.along=bo),($2.take=((al>0)?(Math.imul(Number(BigInt.asIntN(32,(K&1n))),al)+ $i(Math.floor((_1k(bK.seed,ad,K,6)*al)))|0):0)),($2.pitch=(ch +((O - ch)*_1k(bK.seed,ad,K,7)))),($2.loud=(0.72 +(0.28*_1k(bK.seed,ad,K,8)))),$2));
}
}
return cf;
}
}
function _1k(bY,A,z,bZ){{return _1e(bY,Number(BigInt.asIntN(32,A)),Number(BigInt.asIntN(32,z)),bZ);
}
}
function _1l(cm){{return((0.62 +(0.24*Math.sin(((cm*0.19)+(1.7*Math.sin((cm*0.037)))))))+(0.14*Math.sin(((cm*0.43)+ 2))));
}
}
function _1m(p){{return Math.abs(p);
}
}
function _1n(C,s){{return $f(Math.atan2(C,s));
}
}
function _1o(p){{return $f(Math.ceil(p));
}
}
function _1p(cn,co,cp){{if((cn<co)){(cn=co);
}else{if((cn>cp)){(cn=cp);
}}return cn;
}
}
function _1q(cn,co,cp){{if((cn<co)){(cn=co);
}else{if((cn>cp)){(cn=cp);
}}return cn;
}
}
function _1r(cn){{if((cn<0)){return 0;
}if((cn>1)){return 1;
}return cn;
}
}
function _1s(p){{return $f(Math.cos(p));
}
}
function _1t(cq){{return $f(Math.exp(cq));
}
}
function _1u(cn){{return((cn<=0.040449999272823334)?$f(cn / 12.920000076293945):$f(Math.pow($f($f(cn + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _1v(A,z,aI){{return $f(A + $f($f(z - A)*_1r(aI)));
}
}
function _1w(A,z){{return((A>z)?A:z);
}
}
function _1x(A,z){{return((A>z)?A:z);
}
}
function _1y(A,z){{return((A<z)?A:z);
}
}
function _1z(p,q){{return $f(Math.pow(p,q));
}
}
function _20(p){{return $f(Math.sin(p));
}
}
function _21(p){{return $f(Math.sqrt(p));
}
}
function _22(cr,cs){{return $f($f(cr.x*cs.x)+ $f(cr.y*cs.y));
}
}
function _23(A,z,aI){{(aI=_1r(aI));
return new _g().$new($f(A.x + $f($f(z.x - A.x)*aI)),$f(A.y + $f($f(z.y - A.y)*aI)));
}
}
function _24(A,an){{return new _g().$new($f(A.x*an),$f(A.y*an));
}
}
function _25(A,z){{return new _g().$new($f(A.x + z.x),$f(A.y + z.y));
}
}
function _26(A){{return new _g().$new((-A.x),(-A.y));
}
}
function _27(A,z){{return new _g().$new($f(A.x - z.x),$f(A.y - z.y));
}
}
function _28(A,an){{return new _g().$new($f(A.x / an),$f(A.y / an));
}
}
function _29(){{return new _g().$new(0,0);
}
}
function _2a(cr,cs){{return $f($f($f(cr.x*cs.x)+ $f(cr.y*cs.y))+ $f(cr.z*cs.z));
}
}
function _2b(A,z,aI){{(aI=_1r(aI));
return new _h().$new_Single_Single_Single($f(A.x + $f($f(z.x - A.x)*aI)),$f(A.y + $f($f(z.y - A.y)*aI)),$f(A.z + $f($f(z.z - A.z)*aI)));
}
}
function _2c(A,z){{return new _h().$new_Single_Single_Single($f(A.x - z.x),$f(A.y - z.y),$f(A.z - z.z));
}
}
function _2d(A,an){{return new _h().$new_Single_Single_Single($f(A.x / an),$f(A.y / an),$f(A.z / an));
}
}
function _2e(bo,ct){{let bD=0;
let bE=(bo.length - 1|0);
{while((((bE - bD|0)>1))){let cu=((bD + bE|0)/ 2|0);
if(($at(bo,cu)<=ct)){(bD=cu);
}else{(bE=cu);
}}
}
let aJ=$f($at(bo,bE)- $at(bo,bD));
return [bD,((aJ>9.999999747378752E-06)?$f($f(ct - $at(bo,bD))/ aJ):0)];
}
}
function _2f(A,z){{return $f($f(((A>z)?A:z)+ 0.05000000074505806)/ $f(((A<z)?A:z)+ 0.05000000074505806));
}
}
function _2g(N,cv){let $1,$2,$3,$4,$5;{let cw=new _j();
let G=N.words;
let cx=N.wide;
let cy=N.space;
let cz=(-cy);
for(let cA of cx){{(cz=$f(cz + $f(cA + cy)));
}}
let s=0;
let cB=(-1);
let aY=0;
let cC=0;
let cD=0;
let cE=0;
{let d=0;
for(;(d<G.length);(d=(d + 1|0))){let cF=((d>0)&&_2j($at(G,(d - 1|0))));
if(cF){(cC=(cC + 1|0));
}if((((cB<0)||($f($f(s + cy)+ $at(cx,d))>cv))||((cF&&(s>$f(cv*0.44999998807907104)))&&(cz>$f(cv*0.30000001192092896))))){if(((cB>=0)&&cF)){(cD=(cD + 1|0));
}(cB=(cB + 1|0));
cw.rows.push(0);
(s=(-cy));
(cE=0);
}
(s=$f(s + cy));
let cG=((_x($at(G,d))>0)?aY:($1=(aY - 1|0),((0>$1)?0:$1)));
cw.parts.push(($2=new _m(),($2.row=cB),($2.word=cG),($2.from=s),($2.to=$f(s + $at(cx,d))),$2));
if((N.advance==null)){(s=$f(s + $at(cx,d)));
}else{for(let bf of $chars($at(G,d))){{cw.letters.push(($3=new _k(),($3.c=bf),($3.x=s),($3.row=cB),($3.word=cG),($3.part=d),$3));
(s=$f(s + N.advance(bf)));
}
}
}$put(cw.rows,cB,s);
(cz=$f(cz - $f($at(cx,d)+ cy)));
(cE=(cE + 1|0));
if((_x($at(G,d))>0)){(aY=(aY + 1|0));
}}
}
(cw.lines=cw.rows.length);
for(let n of cw.rows){{(cw.wide=($4=cw.wide,(($4>n)?$4:n)));
}}
if((cw.lines>1)){(cw.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(cw.rows,1,$at)/ cw.wide)),((0>$5)?0:$5))+((cE<2)?0.30000001192092896:0))+(((cC>0)&&(cD===0))?0.25:0)));
}return cw;
}
}
function _2h(ct,at,u){let $1;{let K=$at(_2u,_1q(u,0,(_2u.length - 1|0)));
return _1p($f($f(0.05999999865889549*K)/ $f($f(2*((ct>0.10000000149011612)?ct:0.10000000149011612))*at)),($1=$f(0.026000000536441803*K),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _2i(cH,cI){let $1;{return($1=$f($f($f(cH + 0.05000000074505806)/ $at(_2v,_1q(cI,0,(_2v.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _2j(aY){let $1;{return($1=$back(aY,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _2k(aC,cJ){{return $f($f(cJ + $f($f(aC.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _2l(bf){{return $f($f($f(0.2125999927520752*bf.linear.r)+ $f(0.7152000069618225*bf.linear.g))+ $f(0.0722000002861023*bf.linear.b));
}
}
function _2m(aN,cK){let $1;{let cA=($1=new _l(),($1.words=aN.split($char(32)).filter((v)=>v)),($1.space=$f(cK(32)*1.100000023841858)),($1.advance=cK),$1);
(cA.wide=$made(cA.words.length,()=>0));
{let d=0;
for(;(d<cA.words.length);(d=(d + 1|0))){for(let bf of $chars($at(cA.words,d))){{$put(cA.wide,d,$f($at(cA.wide,d)+ cK(bf)));
}}
}}
return cA;
}
}
function _2n(N,c){let $1,$2,$3;{const bN=(cv)=>{{let z=_2g(N,cv);
if(((z.wide<=$f(((c>cL)?c:cL)+ 9.999999747378752E-05))&&!G.some((v)=>((E)=>{{return((E.lines===z.lines)&&(Math.abs($f(E.wide - z.wide))<0.0010000000474974513));
}
})(v)))){G.push(z);
}return;
}
};
let G=[];
let cL=0;
let ca=_2g(N,1000000).wide;
for(let cA of N.wide){{(cL=((cL>cA)?cL:cA));
}}
for(let cM of _2w){{let cN=($1=((cM<c)?cM:c),((cL>$1)?cL:$1));
bN($f(cN + 0.0010000000474974513));
bN($f(($3=($2=$f($f(ca / $f(Math.ceil($f(ca / cN))))*1.1200000047683716),((cN<$2)?cN:$2)),((cL>$3)?cL:$3))+ 0.0010000000474974513));
}
}
return G;
}
}
function _2o(aC,c,cK){{return _2n(_2m(aC,cK),c);
}
}
function _2p(A,Q){{let L=0;
for(let z of Q){{if(((Math.abs($f(A.x - z.x))<$f($f(A.w + z.w)- 9.999999974752427E-07))&&(Math.abs($f(A.y - z.y))<$f($f(A.h + z.h)- 9.999999974752427E-07)))){(L=$f(L + $f($f(A.Over(z)*z.much)+ 9.999999974752427E-07)));
}}}
return L;
}
}
function _2q(A,b,z,am){let $1,$2,$3,$4,$5;{return(($f(A - b)>=$f($f(z + am)- 9.999999747378752E-06))?($1=new _o(),($1.s=1),($1.gap=($2=$f($f($f(A - b)- z)- am),((0>$2)?0:$2))),$1):(($f(A + b)<=$f($f(z - am)+ 9.999999747378752E-06))?($3=new _o(),($3.s=(-1)),($3.gap=($4=$f($f($f(z - am)- A)- b),((0>$4)?0:$4))),$3):($5=new _o(),($5.gap=$f($f(A - z)/ am)),$5)));
}
}
let _2r=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _2s=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _2t=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _2u=[1,1.2000000476837158,1.4500000476837158,1.75];
let _2v=[10.5,13,17];
let _2w=[5,6.5,8,9.5,11,13,15,17.5,20];
let _2x=new _g().$new(0.10000000149011612,0.12999999523162842);
let _2y=new _g().$new(0.12999999523162842,0.17000000178813934);
let _2z=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_x,Beats:_s,Seconds:_u};
export const TownHearing$={Most:12,Salted:97,Luck:_1e,ShareAt:_1i,Fall:_19,Cutoff:_16,CapOver:_13,OffLine:_1g,Strokes:_1j,Heard:_1d};
export const TownShape_Room$={make:(...a)=>new _9().$new(...a),fresh:()=>new _9()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _2u;},get Contrast(){return _2v;},Several_String_Single_FuncOfCharSingle:_2o,Several_Line_Single:_2n,Lasts:_2k,CapitalAt:_2h,LightOf:_2l,Against:_2f,Darkest:_2i};
export const WordsLaid_Line$={fresh:()=>new _l()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _2x;},get Skull(){return _2y;},fresh:()=>new _n()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _p().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _p()};
export const PersonTurns$={Soft:_y};
export const FaceNear$={fresh:()=>new _1()};
export const SolidWalk$={FaceKept:_11,fresh:()=>new _4()};
export const WalkedLine$={At:_2e};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_r,GivesTo:_q};
export const Color$={fresh:()=>new _f()};
export const Vector3$={fresh:()=>new _h()};
export const CityMurmur$={fresh:()=>new _0()};
export const TownNow$={fresh:()=>new _7()};
export const TownShape$={fresh:()=>new _8()};
export const TownSounds$={fresh:()=>new _a()};
export const TownSounds_Clip$={fresh:()=>new _b()};
export const TownSounds_Sound$={fresh:()=>new _c()};
