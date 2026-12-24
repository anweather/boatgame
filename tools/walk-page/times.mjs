// Where a frame's time goes in a made place, part by part, at any eye and hours, drawn by a processor with no card: good for one eye by day beside the same by night, and for work left out; not for arithmetic against texture reads, which a card does many times cheaper (cost.mjs for those). A window under 600 high would be a phone's, so the screen is said to be a computer's. Two hours at two eyes take 40 s; run nothing beside it. Usage: node tools/walk-page/times.mjs <made page's folder> 640x360 <out.json> "whole:64.6,27.7,77.6:112,11,92:0,2" [<more eyes: name:eye:looks at:hours>] (KEY names another place than peak-hanging, N the frames).
import { writeFileSync } from 'node:fs';
import { opened } from './look.mjs';

const [folder, size, out, ...views] = process.argv.slice(2), [w, h] = size.split('x').map(Number), N = Number(process.env.N ?? 2);
const { page, said, close } = await opened(folder, process.env.KEY ?? 'peak-hanging', { size: [w, h], screen: { width: 1600, height: 900 } });
await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
await page.evaluate(() => {
  window.still = 3398.28; Date.now = () => window.still * 1000;
  window.places = async ([eye, at, t]) => {
    const w = window.walk, d = w.drawn, e = eye.split(',').map(Number), to = at.split(',').map((v, i) => Number(v) - e[i]), far = Math.hypot(...to), turn = () => new Promise((r) => requestAnimationFrame(r));
    Object.assign(w.state, { held: { eye: e, way: to.map((v) => v / far), fov: 64, down: 0 }, t, want: t, share: 0.12 });
    if (w.life) { const n = t > 0.7 ? 'dusk' : 'noon'; Object.assign(w.life, { now: n, settled: n, all: [...w.life.by[n]] }); }
    if (d.heaven) { await d.heaven.begun; await d.heaven.clouds.marching(e[1] + d.heaven.lift); d.heaven.clouds.forced = 0; d.heaven.clouds.come = 1; }
    for (let i = 0; i < 400; i++) { await turn(); if (i > 20 && !w.state.left && !d.opening && (!d.heaven || d.heaven.stands)) break; }
    w.state.share = 1; await turn(); await turn();
  };
  window.takes = async (N, parts) => {
    const d = window.walk.drawn, gl = d.gl, px = new Uint8Array(4), sync = () => gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, px), spent = {}, kept = [];
    const wrap = (o, k, name) => { if (!o?.[k]) return; const was = o[k], own = Object.prototype.hasOwnProperty.call(o, k); kept.push(() => (own ? (o[k] = was) : delete o[k])); o[k] = function (...a) { sync(); const b = performance.now(), r = was.apply(this, a); sync(); spent[name] = (spent[name] ?? 0) + performance.now() - b; return r; }; };
    if (parts) for (const [o, k, n] of [[d, 'shades', 'sun shadows'], [d, 'folkShades', 'folk shadows'], [d, 'stood', 'houses'], [d.gorge, 'draw', 'rock'], [d, 'roomed', 'rooms'], [d, 'grounded', 'ground'], [d.heaven, 'makes', 'clouds made'], [d.heaven, 'behind', 'clouds laid'], [d.heaven, 'veils', 'clouds veil'], [d.peak, 'runs', 'water nets kites'], [d, 'smoked', 'smoke'], [d.crowd, 'draw', 'people']]) wrap(o, k, n);
    const all = [];
    for (let i = 0; i < N; i++) await new Promise((r) => { const orig = d.frame; d.frame = function (...a) { sync(); const b = performance.now(), x = orig.apply(this, a); sync(); all.push(performance.now() - b); delete d.frame; r(); return x; }; });
    kept.forEach((k) => k());
    const o = { whole: all.reduce((a, b) => a + b, 0) / N }; for (const [k, v] of Object.entries(spent)) o[k] = v / N;
    if (parts) o['the rest (halos)'] = o.whole - Object.values(spent).reduce((a, b) => a + b, 0) / N;
    return { o, stands: d.heaven?.stands, tris: d.counted.triangles, draws: d.counted.draws };
  };
});
const res = {}, began = Date.now(), tells = (what) => console.log(`${((Date.now() - began) / 1000).toFixed(1)} s ${what}`);
tells(`opened after ${process.uptime().toFixed(1)} s`);
for (const v of views) { const [name, eye, at, hours] = v.split(':'); for (const hour of hours.split(',')) { await page.evaluate((a) => window.places(a), [eye, at, Number(hour)]); tells(`settled ${name} ${hour}`); res[`${name} ${hour}`] = await page.evaluate((n) => window.takes(n, true), N); writeFileSync(out, JSON.stringify(res)); tells('taken'); await page.evaluate(() => (window.walk.state.share = 0.1)); } }
if (said.length) console.log(said.join('\n').slice(0, 1500));
writeFileSync(out, JSON.stringify(res));
const keys = [...new Set(Object.values(res).flatMap((r) => Object.keys(r.o)))];
console.log(['part'.padEnd(18), ...Object.keys(res).map((k) => k.padStart(13))].join(''));
for (const k of keys) console.log([k.padEnd(18), ...Object.values(res).map((r) => (r.o[k] ?? 0).toFixed(0).padStart(13))].join(''));
console.log(Object.values(res).every((r) => r.stands) ? 'the clouds stand in all' : 'NOT all stand');
await close();
