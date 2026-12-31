import { aboard, quiet, stands, wait } from './asea.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';
const S=process.argv[2], b = await browsed({ server: { late: 40, more: 20 } }), p = await b.opens('', { name: 'ann', phone: true }); p.phone=true;
await goes(p); await quiet(p); await aboard(p, 0.3);
await p.evaluate(() => { const { voyage: v } = window.walk, h=v.crossing.home.dockHead, s=v.crossing.home.seaWay; v.worker.postMessage({ leg: 1, puts: [h[0]+s[0]*3.4,h[1]+s[1]*3.4,80] }); });
await until(p, () => window.walk.key==='home-village' && window.walk.voyage.posts, null, 30000);
await p.evaluate(() => { const { voyage: v, state } = window.walk, [x, z] = v.frame.here(...v.crossing.home.dockHead), { body } = v.here; body.set(x - 3, undefined, z + .5); v.leaves([...body.at]); v.moors(); v.mast.done=true; Object.assign(state,{high:body.at[1]}); });
await until(p, () => window.walk.voyage.ways.seen, null, 15000);
const look=(key)=>p.evaluate((key)=>{const {voyage:v,state}=window.walk,q=v.ways.places.find(p=>p.key===key); state.yaw=Math.atan2(...v.frame.way(Math.sin(q.way),Math.cos(q.way))); state.pitch=0.03;},key);
const is=()=>p.evaluate(()=>{const v=window.walk.voyage,m=v.headOf('cone-landing'); return {key:window.walk.key,on:v.on,works:v.works,tied:v.tied,oar:v.mine?.oar,helm:Math.round(v.row[16]),wish:v.ways.wish.key,goes:v.ways.wish.goes,way:v.thumbs.way,yaw:v.pose.yaw,m:Math.round(Math.hypot(m[0]-v.row[0],m[1]-v.row[2])),off:Math.round(57.3*Math.atan2(...((a)=>[Math.sin(a),Math.cos(a)])(Math.atan2(...v.frame.way(m[0]-v.row[0],m[1]-v.row[2]))-v.pose.yaw))),hint:document.getElementById('hint').classList.contains('on')?document.getElementById('hint').textContent.slice(0,30):''}});
await look('cone-landing'); await wait(2500); console.log(await is());
await aboard(p,0.3); await wait(300); await p.evaluate(()=>window.walk.voyage.uses(true));
const t0=Date.now(); for (let i=0;i<30;i++){ await wait(9000); const r=await is(), at=await p.evaluate(()=>[window.walk.voyage.shoreAt,window.walk.voyage.feet().map(Math.round)]); console.log(Math.round((Date.now()-t0)/1000),r.m,'oar',r.helm,'off',r.off,r.goes,JSON.stringify(at)); if(at[0]){ await shot(p,`${S}/land.png`); await p.touchscreen.tap(...at[0]); await wait(2500); console.log(await is()); await shot(p,`${S}/ashore.png`); break; } }
console.log(b.said.slice(0,5)); await b.close(); process.exit(0);
