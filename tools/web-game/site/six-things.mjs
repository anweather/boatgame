// Six on one raft, each on an upright phone of their own: one has the oar, one the rope, and the other four are where the page itself set them. Each must have a place no other stands in and a thing to do on the screen, and no button may lie over a face or over another button: it is measured on all six screens and there is a picture of each (they come in on a small screen, which grows when all are aboard, so that six pages that load do not hold one another up); once under sail and once with the mast gone, when two row. Usage: node tools/web-game/site/six-things.mjs <folder for pictures>
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { aboard, quiet } from './asea.mjs';
import { browsed, goes, once, passes, shot, until } from './browsers.mjs';

const began = Date.now(), folder = process.argv[2], Names = ['Mia', 'Joe', 'Ann', 'Bob', 'Cat', 'Dan'], wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} things, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 40, more: 15, worlds: mkdtempSync(join(tmpdir(), 'six-things-')), common: 16, limits: { fromOne: 16 } } }), pages = [];

async function comes(p) {
  const again = setInterval(() => p.evaluate(() => {
    const go = document.getElementById('go');
    return /Couldn't reach/.test(document.getElementById('first-line').textContent) && !go.hidden && !go.disabled && (go.click(), true);
  }).then((is) => is && console.log(`    ${p.name} was asked for one more touch: the server had not answered within nine seconds`), () => {}), 2000);
  await goes(p, p.name);
  clearInterval(again);
}

for (const name of Names) {
  const p = await b.opens('', { name, phone: true, scale: 2, size: [195, 422], share: 0.3 });
  await comes(p);
  await until(p, () => window.walk.voyage?.pose);
  await quiet(p);
  pages.push(p);
}
for (const [i, p] of pages.entries()) {
  await aboard(p, i % 2 ? 0.5 : -0.5);
  await until(p, (n) => window.walk.voyage.mates().length === n, i);
}
for (const p of pages) await p.setViewportSize({ width: 390, height: 844 });
const [mia, joe] = pages, all = (finds) => Promise.all(pages.map((p) => p.evaluate(finds)));
await mia.evaluate(() => {
  const { voyage: v } = window.walk;
  v.uses(true);
  v.casts();
  v.worker.postMessage({ castOff: true, puts: [v.crossing.told[10] + 160, v.crossing.told[11] + 90, 40] });
});
await until(joe, () => window.walk.voyage.crew.oar);
await joe.evaluate(() => window.walk.voyage.uses(true));
await until(joe, () => window.walk.voyage.mine.sheet);

const seen = () => {
  const { voyage: v } = window.walk, { eye } = v.here.drawn.basis, tall = innerHeight / 2 / Math.tan((v.fov * Math.PI) / 360), box = (e) => e.getBoundingClientRect(), on = (e) => e && e.offsetWidth && getComputedStyle(e).visibility !== 'hidden' && Number(getComputedStyle(e).opacity) > 0.1;
  const signs = [['ring', v.morning.ring.ring], ['offer', v.morning.ring.offer]].filter(([, e]) => e.classList.contains('on') && e.at).flatMap(([id, e]) => [{ id, x: e.at[0], y: e.at[1], w: 28, h: 28 }, ...[...e.querySelectorAll(':scope > span')].filter(on).map(box).map((r) => ({ id: `${id}'s word`, x: r.left + r.width / 2, y: r.top + r.height / 2, w: r.width / 2, h: r.height / 2 }))]);
  const others = ['has-left', 'has-right', 'menu'].map((id) => [id, document.getElementById(id)]).filter(([id, e]) => on(e) && (id === 'menu' || e.classList.contains('on'))).map(([id, e]) => [id, box(e)]).map(([id, r]) => ({ id, x: r.left + r.width / 2, y: r.top + r.height / 2, w: r.width / 2, h: r.height / 2 }));
  const faces = v.present().filter((f) => f.figure?.head && f.said.raft === v.raft).map((f) => {
    const [x, y] = v.shownAt(f.figure.head), far = Math.hypot(...f.figure.head.map((a, k) => a - eye[k])), r = (0.13 / far) * tall;
    return { id: f.name || f.said.me, x, y, w: r, h: r };
  }).filter((f) => f.x > 0 && f.x < innerWidth && f.y > 0 && f.y < innerHeight);
  const meets = (a, c) => Math.abs(a.x - c.x) < a.w + c.w - 1 && Math.abs(a.y - c.y) < a.h + c.h - 1, buttons = [...signs, ...others], over = [];
  for (const [i, a] of buttons.entries()) {
    for (const c of buttons.slice(i + 1)) if (a.id.split("'")[0] !== c.id.split("'")[0] && meets(a, c)) over.push(`${a.id} over ${c.id}`);
    for (const f of faces) if (meets(a, f)) over.push(`${a.id} over ${f.id}'s face`);
  }
  return { place: v.morning.rows ? 'oars' : v.mine.oar ? 'oar' : v.mine.sheet ? 'rope' : v.along.place, at: v.local.map((n) => Math.round(n * 100) / 100), does: [v.morning.ring.ring.at && v.morning.ring.mark, v.along.offered !== null && v.along.at ? v.along.offered : null, ...['has-left', 'has-right'].filter((id) => document.getElementById(id).classList.contains('on'))].filter(Boolean), over, faces: faces.length };
}, apart = (rows) => Math.min(...rows.flatMap((a, i) => rows.slice(i + 1).map((c) => Math.hypot(a.at[0] - c.at[0], a.at[2] - c.at[2]))));

async function looks(name, sits) {
  await once(() => all(seen), (rows) => rows.every((r) => r.does.length));
  await Promise.all(pages.map((p) => passes(p, 3)));
  const rows = await once(() => all(seen), (rows) => rows.every((r) => r.does.length && !r.over.length), 60000);
  rows.forEach((r, i) => console.log(`    ${Names[i]} ${JSON.stringify(r)}`));
  holds(`${name}: each of six has a thing to do on the screen`, rows.every((r) => r.does.length));
  holds(`${name}: nobody stands in another`, apart(rows) > 0.4, apart(rows).toFixed(2));
  holds(`${name}: no button over a face or over another button`, rows.every((r) => !r.over.length), rows.flatMap((r, i) => r.over.map((o) => `${Names[i]}: ${o}`)).join(', '));
  if (sits) holds(`${name}: two sit at the bow and two stand by the mast`, `${rows.slice(2).map((r) => r.place).sort()}` === 'bow,bow,look,look');
  for (const [i, p] of pages.entries()) {
    await p.evaluate(() => (window.share_ = 1));
    await shot(p, join(folder, `${name}-${i + 1}-${Names[i]}.png`));
    await p.evaluate(() => (window.share_ = 0.3));
  }
}

await looks('sailing', true);
await all(() => window.walk.voyage.worker.postMessage({ breaks: true }));
await Promise.all(pages.map((p) => until(p, () => window.walk.voyage.morning.mastless)));
await looks('mast-gone', false);
await mia.evaluate(() => window.walk.voyage.morning.takes());
await until(joe, () => window.walk.voyage.rowers.length === 1);
await joe.evaluate(() => window.walk.voyage.morning.takes());
await until(pages[2], () => window.walk.voyage.oarsTaken);
await pages[2].evaluate(() => window.walk.voyage.morning.takes());
await passes(pages[2], 1);
const rows = await all(() => window.walk.voyage.morning.rows);
holds('two row and a third does not', `${rows}` === 'true,true,false,false,false,false', String(rows));
await looks('two-row', false);
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
