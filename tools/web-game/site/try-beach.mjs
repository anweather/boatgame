// What a player meets on the beach and on the first screen, by unseen phones on the real room server: `stones` (one stands still by the carved post while the phone grows slower and quicker again: no small thing near by goes, and the shadow is laid anew when what is drawn changes), `comes` (six come into one world one after the other and two of them at once: nobody lies on anybody) and `last` (the first screen offers to go on in the world one was in last, one's own or the shared one, and the other stands below). Usage: node tools/web-game/site/try-beach.mjs <folder for pictures> --part stones|comes|last
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { aboard, quiet } from './asea.mjs';
import { begins, blind, browsed, goes, isKept, moreOf, once, passes, ready, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], common = ['comes', 'last'].includes(part), began = Date.now(), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 30, more: 15, ...(common ? { common: 16, limits: { fromOne: 16 } } : {}), worlds: mkdtempSync(join(tmpdir(), 'try-beach-')) } }), picture = (p, name) => shot(p, join(folder, `${part}-${name}.png`));

async function atTheVillage(p) {
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now);
}

const standsBy = (p, x, z, tx, tz, pitch = 0.02) => p.evaluate(([x, z, tx, tz, pitch]) => {
  const { voyage: v, state } = window.walk, { body } = v.here;
  v.stops();
  body.set(x, undefined, z);
  if (v.on) v.leaves([...body.at]), v.moors();
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch, climb: null });
}, [x, z, tx, tz, pitch]);

async function stones() {
  const p = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4 });
  await goes(p);
  await atTheVillage(p);
  for (const [i, [x, z, tx, tz]] of [[1317.5, 874.5, 1314.6, 869.5], [1322.5, 872, 1317.5, 870.8], [1323.5, 866, 1320.5, 863.3]].entries()) {
    await standsBy(p, x, z, tx, tz, -0.2);
    const rows = [], came = Date.now();
    holds(`place ${i + 1}: what lies near by has come`, await until(p, () => {
      const { drawn: d } = window.walk, { eye } = d.basis;
      return d.pickedAt && Math.hypot(...d.pickedAt.map((v, k) => v - eye[k])) < 1.5 && d.town.cells.every((c) => c.hour || c.moves || !c.close || c.made?.[3]);
    }), `${Math.round((Date.now() - came) / 1000)} s`);
    for (const load of [4, 1, 2, 0, 3]) {
      await p.evaluate((load) => window.walk.drawn.measure.holds({ side: 1.5, load, slower: 0 }), load);
      const at = await p.evaluate(async () => {
        const { drawn: d } = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r)), gone = new Set(), near = new Set(), away = (c, eye) => Math.hypot(...[0, 1, 2].map((k) => Math.max(c.lo[k] - eye[k], 0, eye[k] - c.hi[k])));
        let shadow = 0;
        for (let n = 0; n < 24; n++) {
          await turn();
          const { eye } = d.basis;
          for (const c of d.town.cells) {
            if (c.hour || c.moves || c.wood || !c.parts || away(c, eye) > 12) continue;
            const shown = d.shownIn(c), whole = shown.includes(c.made?.[0]) || (!!c.made?.[3] && shown.includes(c.made[3]));
            for (const k of d.slightOf(c)) near.add(k), whole || gone.add(k);
          }
          if (d.nearWas && !d.nearWas.endsWith(`${d.looksNear(eye)}${d.flora?.share ?? ''}`)) shadow++;
        }
        return { near: near.size, gone: gone.size, shadow };
      });
      rows.push(at);
      if (i < 2 && [4, 1].includes(load)) await p.evaluate(() => (window.share_ = 1)), await passes(p, 0.4), await picture(p, `${i + 1}-${load}-of-4`), await p.evaluate(() => (window.share_ = 0.4));
    }
    holds(`place ${i + 1}: no small thing near by goes, slower or quicker`, rows.every((r) => r.near > 0 && !r.gone), JSON.stringify(rows));
    holds(`place ${i + 1}: the shadow is that of what is drawn`, rows.every((r) => r.shadow <= 2));
  }
}

async function comes() {
  const pages = [], opens = async (name) => {
    const p = await b.opens('', { name, size: [320, 240], share: 0.3 });
    await goes(p, name);
    pages.push(p);
  };
  for (const name of ['Mia', 'Joe', 'Ann', 'Bob']) await opens(name);
  await Promise.all(['Cat', 'Dan'].map(opens));
  const lie = () => Promise.all(pages.map((p) => p.evaluate(() => [...window.walk.body.at]))), least = (all) => Math.min(...all.flatMap((a, i) => all.slice(i + 1).map((c) => Math.hypot(a[0] - c[0], a[2] - c[2]))));
  await once(() => pages[0].evaluate(() => window.walk.together.friends.size), (n) => n >= 5);
  const all = await once(lie, (at) => least(at) > 0.6, 60000);
  holds('six in one world, and nobody lies on anybody', least(all) > 0.6, `${least(all).toFixed(2)} m, ${all.map((a) => `${a[0].toFixed(1)},${a[2].toFixed(1)}`).join(' ')}`);
  await pages[4].setViewportSize({ width: 800, height: 450 });
  await pages[4].evaluate(() => (window.share_ = 1));
  await picture(pages[4], 'fifth');
}

const first = (p) => p.evaluate(() => ({ go: document.getElementById('go').textContent, picked: document.getElementById('picked').hidden ? '' : document.getElementById('picked').innerText, line: document.getElementById('first-line').textContent, below: [...document.querySelectorAll('#worlds > li')].map((e) => e.innerText) })), codeOf = (p) => p.evaluate(() => location.pathname.split('/').at(-1));

async function comesAgain(p) {
  await until(p, () => window.walk.voyage?.pose);
  await quiet(p);
  await isKept(p, () => true);
  await passes(p, 2);
  await p.close({ runBeforeUnload: false });
  const back = await b.opens('', { name: 'mia', as: p });
  await back.setViewportSize({ width: 390, height: 844 });
  await ready(back);
  await until(back, () => document.getElementById('go').textContent === 'Continue' && document.querySelectorAll('#worlds > li').length === 1);
  return back;
}

async function lastWorld() {
  let p = await b.opens('', { name: 'mia', phone: true, scale: 2, share: 0.3 });
  await ready(p);
  await until(p, () => !document.getElementById('fresh').hidden);
  holds('whoever is new is offered to play', (await first(p)).go === 'Play');
  await moreOf(p);
  await p.click('#fresh');
  await blind(p);
  await begins(p);
  const own = await codeOf(p);
  p = await comesAgain(p);
  const seen = await first(p);
  holds('after a world of one\'s own the first screen goes on there, by its name', seen.go === 'Continue' && /^The /.test(seen.picked) && !/hared/.test(seen.picked), JSON.stringify(seen));
  holds('and the shared one stands below', seen.below.length === 1 && /hared/.test(seen.below[0]), seen.below.join());
  await picture(p, 'own');
  holds('one touch and one is there', await goes(p) && (await codeOf(p)) === own);
  p = await comesAgain(p);
  await moreOf(p);
  await p.click('#worlds > li .opens');
  await blind(p);
  holds('the shared one opens from below', await begins(p) && (await codeOf(p)) !== own);
  p = await comesAgain(p);
  const now = await first(p);
  holds('after the shared one it is the one that goes on, and one\'s own stands below', /hared/.test(now.picked) && /^The /.test(now.below[0]), JSON.stringify(now));
}

try {
  await { stones, comes, last: lastWorld }[part]();
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
