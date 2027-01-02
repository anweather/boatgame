// Rar on an errand, played by unseen phones on the real room server, the clock of the server turned on where a wait would be long: `body` (sent from one page, seen by another at the same spot, his feet on the ground; the page that sent him closed and opened while he is out, the server begun again). Usage: node tools/web-game/site/try-errands.mjs <folder for pictures> --part body
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { aboard, quiet, stands } from './asea.mjs';
import { browsed, goes, once, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], began = Date.now(), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'try-errands-')) } });

let ahead = 0;
const turned = () => void (b.roomNow().time = () => Date.now() + ahead), hurries = (seconds) => void (ahead += seconds * 1000);
turned();

const ashore = async (p) => {
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now && window.partyLine.errand);
  await stands(p, 1318, 868, 1322, 873);
  await p.evaluate(() => (window.walk.voyage.minds.cameOver = true));
}, his = (p) => p.evaluate(() => {
  const m = window.walk.voyage.minds, e = m.errands, f = m.hand.friend?.figure, is = e.is && e.at();
  return { out: e.isOut, mine: e.isMine, tool: is?.tool ?? null, with: is?.with ?? null, clock: is?.at ?? null, at: f?.at ? [...f.at] : null, floor: f?.at ? window.walk.voyage.here.body.floor(f.at[0], f.at[2], f.at[1] + 0.4) : null, kept: m.hand.mine, line: document.getElementById('errand').textContent, shown: document.getElementById('errand').classList.contains('on') };
}), far = (a, b) => Math.hypot(a[0] - b[0], a.at(-1) - b.at(-1)), beside = ({ at, clock }, by = 1) => !!at && !!clock && far(at, clock) < by;

async function body() {
  const ann = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4 });
  await ashore(ann);
  const ben = await b.opens(ann.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.4 });
  await ashore(ben);
  await ann.evaluate(() => window.walk.voyage.minds.errands.sends({ goal: { does: 'see', thing: 'far' } }));
  holds('he sets out', await until(ann, () => window.walk.voyage.minds.errands.is?.steps[0]?.tool === 'go'));
  await passes(ann, 6);
  const [a, c] = await Promise.all([ann, ben].map(his));
  holds('both pages show him where the clock says, and no page keeps him', [a, c].every((s) => beside(s) && !s.kept && s.out), JSON.stringify([a, c]));
  holds('his feet are on the ground', [a, c].every((s) => Math.abs(s.at[1] - s.floor) < 0.2), `${a.at[1]} ${a.floor}`);
  holds('one line for whoever sent him, none for the other', a.shown && /off to the far end/.test(a.line) && !c.shown, a.line);
  await ann.evaluate(() => {
    const { state, body } = window.walk, at = window.walk.voyage.minds.hand.spot;
    state.yaw = Math.atan2(at[0] - body.at[0], at[2] - body.at[2]);
  });
  await shot(ann, join(folder, 'body-off.png'));
  const url = ann.url(), keys = await ann.evaluate(() => Object.fromEntries(Object.entries(localStorage)));
  await once(() => [...b.roomNow().parties.all.values()][0]?.world.errand?.steps.length, Boolean);
  await ann.close();
  await b.again();
  turned();
  const more = await b.opens(url.slice(b.at.length), { name: 'ann again', phone: true, scale: 2, share: 0.4, before: `for (const [k, v] of Object.entries(${JSON.stringify(keys)})) localStorage.getItem(k) ?? localStorage.setItem(k, v);` });
  await goes(more);
  await until(more, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.friend?.figure && window.partyLine.errand);
  await passes(more, 2);
  const d = await his(more), e = await his(ben);
  holds('the page closed, the server begun again: he is further on, by the clock, on both', (d.out ? beside(d) && d.mine : true) && (e.out ? beside(e) : true) && (d.out || d.at), JSON.stringify([d, e]));
  for (let i = 0; i < 12 && (await his(more)).out; i++) hurries(i < 8 ? 15 : 2), await passes(more, 0.7);
  const end = await once(() => his(more), (s) => !s.out);
  holds('and he comes home', !end.out && far(end.at ?? [0, 0], [1320.9, 871.6]) < 12, JSON.stringify(end));
  await passes(more, 2);
  const kept = await Promise.all([more, ben].map(his));
  holds('then one page keeps him again', kept.filter((s) => s.kept).length === 1, JSON.stringify(kept.map((s) => s.kept)));
}

try {
  await { body }[part]();
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
