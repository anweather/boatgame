// Counts what a phone is asked to do at a town's eyes: triangles and draws a frame (by part), and the graphics memory held, at 390 x 844 as the page itself chooses for a small screen; the eyes are the study's own (views.json) where they are out of doors, eight of them, at the page's own light; where an evening goes to its end, by its fire while all sit there too. Usage: node tools/walk-page/count.mjs <key> [--wide (a computer's screen instead)].
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), key = process.argv[2], wide = process.argv.includes('--wide'), place = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.find((p) => p.key === key);
const own = place.eyes?.filter((e) => e.eye).map((e) => ({ ...e, own: true })), views = own?.length ? own : JSON.parse(readFileSync(join(here, '../..', place.views), 'utf8')).views.filter((v) => !v.in && v.eye && (v.key ?? key) === key && (!place.eyes || place.eyes.includes(v.name))).slice(0, 8), { page, said, close } = await opened(process.argv.includes('--out') ? process.argv[process.argv.indexOf('--out') + 1] : join(here, 'out'), key, { size: wide ? [1280, 720] : [390, 844], phone: !wide });
const out = await page.evaluate(async (views) => {
  const w = window.walk, d = w.drawn, town = d.town, gl = d.gl, list = [], parts = ['stood', 'roomed', 'grounded', 'grassed'];
  w.state.walking = false;
  gl.drawElements = gl.drawArrays = gl.drawElementsInstanced = gl.drawArraysInstanced = () => {};
  const by = {};
  for (const p of parts) {
    const own = d[p].bind(d);
    d[p] = (...a) => {
      const was = { ...d.counted };
      own(...a);
      const name = a[0].under > -1e3 ? `mirror ${p}` : p;
      by[name] = [(by[name]?.[0] ?? 0) + d.counted.triangles - was.triangles, (by[name]?.[1] ?? 0) + d.counted.draws - was.draws];
    };
  }
  const start = [town.facts.eye[0], 1.6, town.facts.eye[2]], fire = town.facts.sets?.hearth, all = [{ name: 'start', eye: [start[0], null, start[2]], at: town.facts.look }, ...views, ...(fire ? [[4.4, 4.6], [-8, 3], [16, 6]].map(([x, z], i) => ({ name: `the song ${i + 1}`, eye: [fire[0] + x, fire[1] + 0.3, fire[2] + z], at: [fire[0], fire[1] - 0.6, fire[2]], own: true, gone: 870 })) : [])];
  for (const v of all) {
    const up = (p, usual) => v.own ? p : [p[0], Math.max(town.heightAt(p[0], p[2]), town.facts.water) + (p[1] ?? usual), p[2]], eye = v.eye[1] === null ? [w.body.at[0], w.body.at[1] + 1.6, w.body.at[2]] : up(v.eye, 1.6), to = v.name === 'start' ? v.at : up(v.at, 1.6), way = to.map((c, i) => c - eye[i]), l = Math.hypot(...way);
    for (let k = 0; k < 900 && d.fill(eye, 100, w.solid); k++);
    const late = v.gone ?? null;
    if (w.life && late !== null) Object.assign(w.life, { gone: late, now: 'dusk', settled: 'dusk', all: [...w.life.by.dusk] });
    const figures = w.life ? w.life.step(0.03, 9000, eye, [], d.can.folkTo) : [], hour = { t: late === null ? 0.5 : 2, gone: late };
    for (let i = 0; i < 10; i++) {
      for (let k = 0; k < 900 && d.fill(eye, 100, w.solid); k++);
      if (i === 8) for (const n of Object.keys(by)) delete by[n];
      d.frame({ eye, way: way.map((c) => c / l), fov: innerHeight > innerWidth ? 76 : 64, ...hour, clock: 5, still: true, figures });
    }
    for (const n of Object.keys(by)) by[n] = by[n].map((x) => x / 2);
    list.push({ name: v.name, triangles: Math.round(d.counted.triangles), draws: d.counted.draws, shade: Math.round(d.shadowed.triangles), memory: (d.held?.() ?? 0) / 1e6, by: Object.entries(by).map(([n, x]) => `${n} ${Math.round(x[0] / 1000)}k/${x[1]}`).join(', ') });
  }
  return list;
}, views);
for (const o of out) console.log(`${key} ${o.name}: ${o.triangles.toLocaleString('en')} triangles, ${o.draws} draws, shade ${o.shade.toLocaleString('en')}, ${o.memory.toFixed(0)} MB (${o.by})`);
if (said.length) console.log(said.join('\n').slice(0, 1500));
await close();
