// A pair of hands at a screen for a made page, on a machine with no graphics card: serves a folder, opens it at 1600 by 900 and does what it is told by POST on its port, one order after another between semicolons (goto; real 12; quick; click 800 450; hold w 10; look 300 0; drag 300 0; taps 2; wait 10; shot). After `quick` the page runs at its own pace and draws only for a picture, one every ten of its seconds; a sky that is drawn over many frames wants `frames 26`, or `real 40` before a picture is believed. node tools/strangers/hand.mjs <name> <port> <folder of the page> <folder for the pictures and the log>
import { createRequire } from 'node:module';
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';

const { chromium } = createRequire(import.meta.url)('playwright');
const [name,port,root,out]=[process.argv[2],+process.argv[3],process.argv[4],process.argv[5]];
fs.mkdirSync(out,{recursive:true});
const T={'.html':'text/html','.js':'text/javascript','.css':'text/css','.json':'application/json','.jpg':'image/jpeg','.png':'image/png'};
http.createServer((q,r)=>{let f=path.join(root,decodeURIComponent(q.url.split('?')[0]));if(f.endsWith('/'))f+='index.html';
 fs.readFile(f,(e,b)=>{if(e){r.writeHead(404);return r.end()}r.writeHead(200,{'content-type':T[path.extname(f)]||'application/octet-stream'});r.end(b)})}).listen(port+1000);
(async()=>{
 const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--autoplay-policy=no-user-gesture-required']});
 const p=await b.newPage({viewport:{width:1600,height:900},deviceScaleFactor:1});setInterval(()=>{},1e6);
 const t0=Date.now(),log=[];let fb=0,mx=800,my=450,n=fs.readdirSync(out).filter(f=>f.endsWith('.jpg')).length;
 const seen={};const say=s=>{if(/console|PAGEERROR/.test(s)){const k=s.replace(/0x\w+/,'').slice(0,90);seen[k]=(seen[k]||0)+1;if(seen[k]>1&&seen[k]%200)return;s='x'+seen[k]+' '+s}const l=((Date.now()-t0)/1000).toFixed(0)+'s '+s;log.push(l);fs.appendFileSync(out+'/log.txt',l+'\n')};
 p.on('console',m=>{if((m.type()=='error'||m.type()=='warning')&&!m.text().includes('ReadPixels')&&!(m.text().includes('Feedback loop')&&(fb++>1)))say('console '+m.type()+' '+m.text().slice(0,200))});
 p.on('pageerror',e=>say('PAGEERROR '+e.message));p.on('response',r=>{if(r.status()>=400)say('HTTP '+r.status()+' '+r.url())});
 await p.addInitScript(()=>{
  const real=performance.now.bind(performance),raf=window.requestAnimationFrame.bind(window);
  const h=window.__hand={t:real(),n:0,drawn:0,still:false,draw:true,frames:0};let last=real(),q=new Map(),id=1;
  h.asks=0;performance.now=()=>{if(++h.asks>200)h.t+=0.05;return h.t};
  window.requestAnimationFrame=f=>{q.set(id,f);return id++};window.cancelAnimationFrame=i=>{q.delete(i)};
  const go=()=>{raf(go);const r=real();if(h.still){last=r;return}if(!h.draw&&r-last<32)return;
   h.t+=Math.min(r-last,50);last=r;h.frames++;h.asks=0;const c=[...q.values()];q.clear();const d=h.draw;if(!d&&h.frames%8==0)for(const g of h.gls)g.finish();for(const f of c)try{f(h.t)}catch(e){setTimeout(()=>{throw e})}
   if(d&&c.length&&h.want>0&&--h.want===0)h.still=true;if(h.stop&&h.t>=h.stop){h.stop=0;h.still=true}};for(const k of ['pointermove','mousemove'])window.addEventListener(k,e=>{if(e.isTrusted&&!e.clientX&&!e.clientY)e.stopImmediatePropagation()},true);raf(go);h.m=[0,0];const calm=v=>Math.abs(v)>250?0:v;h.gls=[];const gc=HTMLCanvasElement.prototype.getContext;HTMLCanvasElement.prototype.getContext=function(k,...a){const g=gc.call(this,k,...a);if(g&&/webgl/.test(k)&&!h.gls.includes(g))h.gls.push(g);return g};const gx=Object.getOwnPropertyDescriptor(MouseEvent.prototype,'movementX').get,gy=Object.getOwnPropertyDescriptor(MouseEvent.prototype,'movementY').get;
  Object.defineProperty(MouseEvent.prototype,'movementX',{get(){return document.pointerLockElement?h.m[0]:calm(gx.call(this))}});Object.defineProperty(MouseEvent.prototype,'movementY',{get(){return document.pointerLockElement?h.m[1]:calm(gy.call(this))}});
  for(const C of [window.WebGL2RenderingContext,window.WebGLRenderingContext])if(C)for(const m of ['drawArrays','drawElements','drawArraysInstanced','drawElementsInstanced','drawRangeElements','clear','blitFramebuffer','clearBufferfv','clearBufferfi','generateMipmap','invalidateFramebuffer']){const o=C.prototype[m];if(o)C.prototype[m]=function(...a){if(h.draw)return o.apply(this,a)}}
 });
 const T0=()=>p.evaluate(()=>window.__hand.t/1000).catch(()=>0);let quick=false;
 const shot=async t=>{const f=String(n++).padStart(3,'0')+(t?'-'+t:'')+'.jpg';try{
  await p.evaluate(k=>{const h=window.__hand;h.draw=true;h.want=k;h.stop=0;h.still=false},frames);
  await p.waitForFunction(()=>window.__hand.still,null,{polling:50,timeout:90000}).catch(()=>say('no frame came'));
  await p.screenshot({path:out+'/'+f,type:'jpeg',quality:80,timeout:60000});
  const w=await p.evaluate(q=>{const h=window.__hand;h.draw=!q;h.still=q;h.want=0;return [(h.t/1000).toFixed(0),document.body.innerText.replace(/\s+/g,' ').slice(0,260)]},quick);
  say('shot '+f+' game='+w[0]+'s: '+w[1])}catch(e){say('SHOT FAILED '+e.message.slice(0,80))}};
 let frames=2;
 const wait=async s=>{let left=s;while(left>0){const d=Math.min(left,10);await p.evaluate(d=>{const h=window.__hand;h.stop=h.t+d*1000;h.still=false},d);await p.waitForFunction(()=>window.__hand.still,null,{polling:50,timeout:120000}).catch(()=>say('slow'));if(!quick)await p.evaluate(()=>{window.__hand.still=false});left-=d;if(d>=9)await shot()}};
 const does=async c=>{const [w,...a]=c.trim().split(/\s+/);
  if(w=='wait')await wait(+a[0]);
  else if(w=='shot')await shot(a[0]);
  else if(w=='click'){mx=+a[0];my=+a[1];await p.mouse.move(mx,my);await p.waitForTimeout(300);await p.mouse.click(mx,my,{delay:120})}
  else if(w=='btn'){const e=p.locator(a.join(' ')).first();const r=await e.boundingBox({timeout:15000});mx=r.x+r.width/2;my=r.y+r.height/2;await p.mouse.click(mx,my,{delay:120})}
  else if(w=='hold'){const ks=a[0].split('+');for(const k of ks)await p.keyboard.down(k);await wait(+a[1]);for(const k of ks)await p.keyboard.up(k)}
  else if(w=='press')await p.keyboard.press(a[0],{delay:150});
  else if(w=='look'){const k=4,locked=await p.evaluate(()=>!!document.pointerLockElement);if(!locked){mx=800;my=450;await p.mouse.move(mx,my)}
   for(let i=0;i<k;i++){const dx=a[0]/k,dy=a[1]/k;if(locked){await p.evaluate(m=>{const h=window.__hand,e=document.pointerLockElement||document.body;h.m=m;const o={bubbles:true,cancelable:true,composed:true,clientX:800,clientY:450,movementX:m[0],movementY:m[1],pointerType:'mouse',isPrimary:true,pointerId:1};e.dispatchEvent(new PointerEvent('pointermove',o));e.dispatchEvent(new MouseEvent('mousemove',o));h.m=[0,0]},[dx,dy]);await p.waitForTimeout(40)}else{mx+=dx;my+=dy;await p.mouse.move(mx,my);await p.waitForTimeout(40)}}}
  else if(w=='drag'){mx=800;my=450;await p.mouse.move(mx,my);await p.mouse.down();for(let i=0;i<4;i++){mx+=a[0]/4;my+=a[1]/4;await p.mouse.move(mx,my);await p.waitForTimeout(40)}await p.mouse.up()}
  else if(w=='down')await p.mouse.down({button:a[0]||'left'});else if(w=='up')await p.mouse.up({button:a[0]||'left'});
  else if(w=='taps')await p.evaluate(async([k,b])=>{window.__hand.still=false;const e=document.pointerLockElement||document.body;for(let i=0;i<k;i++)for(const t of ['down','up']){const o={bubbles:true,cancelable:true,composed:true,button:b,buttons:t=='down'?(b?2:1):0,clientX:800,clientY:450,pointerType:'mouse',isPrimary:true,pointerId:1};e.dispatchEvent(new PointerEvent('pointer'+t,o));e.dispatchEvent(new MouseEvent('mouse'+t,o));await new Promise(r=>setTimeout(r,200))}window.__hand.still=true},[+a[0],a[1]=='right'?2:0]);
  else if(w=='scroll'){await p.locator(a.join(' ')).first().scrollIntoViewIfNeeded()}
  else if(w=='slide')await p.$eval(a[0],(e,v)=>{e.value=v;e.dispatchEvent(new Event('input',{bubbles:true}));e.dispatchEvent(new Event('change',{bubbles:true}))},a[1]);
  else if(w=='quick'){quick=a[0]!='off';await p.evaluate(q=>{window.__hand.draw=!q;window.__hand.still=q},quick)}else if(w=='real'){await p.evaluate(()=>{window.__hand.draw=true;window.__hand.still=false});await p.waitForTimeout(a[0]*1000);await p.evaluate(q=>{window.__hand.draw=!q;window.__hand.still=q},quick)}
  else if(w=='quit');else if(w=='frames')frames=+a[0];
  else if(w=='goto'){await p.goto('http://localhost:'+(port+1000)+'/'+(a[0]||''),{timeout:60000})}
  else say('unknown '+w)};
 http.createServer((q,r)=>{let s='';q.on('data',d=>s+=d);q.on('end',async()=>{const at=log.length;for(const c of s.split(/[;\n]/).filter(x=>x.trim())){say('> '+c.trim());try{await does(c)}catch(e){say('FAILED '+e.message.split('\n')[0])}}
  await p.evaluate(()=>{if(window.__hand)window.__hand.still=true}).catch(()=>0);r.end(log.slice(at).join('\n')+'\n');if(s.includes('quit')){await b.close();process.exit()}})}).listen(port);
 console.log('ready '+name);
})();
