// The three films' plans (README.md beside it), written into the folder given: which moment of the world each frame of tools/sea-bench/film.mjs shows, and the skies drawn between which it blends.
import { writeFileSync } from 'node:fs';
const into = process.argv[2] ?? '/tmp/film';
const looks='cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow,moon-silver,fog-drifts';
const base={seed:'1',x:'455.7',z:'372.2',pitch:0,fov:60,looks,more:{boat:'0.7,-1.7,-90,0.2',aboard:'1',torn:'1',glow:'1'},sets:{_SeaBlue:[1]},batch:10};
const band=0.51774, fps=15, W0=2700;
const H0=18-band, slowRate=2*band/64, fastRate=2*band/24;
const keys=[]; for(let h=H0-0.004;h<18.62;h+=0.0125) keys.push({hour:h,world:W0+(h-H0)/slowRate});
let last=keys.at(-1); for(let h=last.hour+0.08;h<20.8;h+=0.16) keys.push({hour:h,world:last.world+(h-last.hour)/fastRate});
const keyOf=(h)=>{let i=0; while(i<keys.length-2&&keys[i+1].hour<=h)i++; return i+(h-keys[i].hour)/(keys[i+1].hour-keys[i].hour);};
const secs=68;
for(const [n,rate] of [['fast',fastRate],['slow',slowRate]]){
 const frames=[]; for(let f=0;f<secs*fps;f++){const t=f/fps; frames.push({world:W0+t,key:keyOf(H0+t*rate)});}
 writeFileSync(`${into}/${n}.json`,JSON.stringify({...base,width:640,height:720,yaw:-90,weather:'humidity=0.44,wind=1.6',month:'0.02',cloudFrames:32,keys,frames}));
}
console.log(keys.length,'keys', keys.at(-1).hour);
{
 const from=5.35, secs=66, keys=[]; for(let h=from-0.004;h<from+secs*slowRate+0.03;h+=0.0125) keys.push({hour:h,world:W0+(h-from)/slowRate});
 const frames=[]; for(let f=0;f<secs*fps;f++) frames.push({world:W0+f/fps,key:(f/fps*slowRate+0.004)/0.0125});
 writeFileSync(`${into}/dawn.json`,JSON.stringify({...base,width:1280,height:720,yaw:90,more:{...base.more,boat:'0.7,-1.7,90,0.2'},weather:'humidity=0.44,wind=1.6',month:'0.02',cloudFrames:32,keys,frames}));
}
{
 const begins=5118, ends=5328, from=begins-60, to=ends+60, keys=[]; const hour=(w)=>((7+w/1200*24)%24);
 for(let w=from; w<=to+6; w+=6) keys.push({world:w,hour:hour(w)});
 const speed=6, secs=(to-from)/speed, frames=[];
 for(let f=0;f<secs*15;f++){const t=f/15; frames.push({world:from+t,key:t*speed/6});}
 writeFileSync(`${into}/shower.json`,JSON.stringify({...base,seed:"31",x:'-7432',z:'4774',width:960,height:540,yaw:115,pitch:5,weather:'',month:'0.02',cloudFrames:28,keys,frames,batch:8,more:{...base.more,boat:'0.7,-1.7,118,0.2'}}));
 writeFileSync(`${into}/stry.json`,JSON.stringify({...base,seed:"31",x:'-7432',z:'4774',width:960,height:540,yaw:115,pitch:5,weather:'',month:'0.02',cloudFrames:24,keys:[24,25,40].map(i=>keys[i]),frames:[{world:from,key:0}],more:{...base.more,boat:'0.7,-1.7,118,0.2'}}));
 console.log(keys.length,frames.length);
}
