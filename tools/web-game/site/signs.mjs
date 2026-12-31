// Every sign that can stand on a phone's screen, each alone in a square, as sheets of eight in an order of their own for each stranger, so that somebody who has never seen the game can say what it does; and one picture of them all with what they mean. The page is made first (make.mjs). Usage: node tools/web-game/site/signs.mjs <folder> [--strangers 4] [--only points,rests] [--all (the one picture)]
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

const args = process.argv.slice(2), folder = args[0], here = fileURLToPath(new URL('.', import.meta.url)), tools = join(here, '..', '..'), after = (k) => (args.includes(k) ? args[args.indexOf(k) + 1] : null);
globalThis.innerWidth = 390;
const { Marks, Rope, Ways, worded } = await import('../../walk-sail/out/ring.js'), { Icons } = await import('./page/beside.js');
const css = [['walk-page/page/page.css'], ['walk-sail/page/sail.css'], ['walk-sail/page/morning.css'], ['web-game/site/page/site.css']].map(([f]) => readFileSync(join(tools, f), 'utf8')).join('\n');
const svg = (inner, half) => `<svg viewBox="${-half} ${-half} ${2 * half} ${2 * half}">${inner}</svg>`, ring = (k) => `<div id="rings"><b id="ring" class="on">${svg(Marks[k], 14)}${worded(k)}</b></div>`, holds = (id, inner) => `<div id="rings"><u id="${id}" class="on">${svg(inner, 32)}</u></div>`, beside = (k, more = '') => `<b id="meets" class="on ${more}">${svg(Icons[k], 14)}</b>`;
const person = '<svg viewBox="0 0 24 24"><circle cx="12" cy="8" r="4"/><path d="M4 21C4 15 8 14 12 14S20 15 20 21"/></svg>', bird = '<svg viewBox="0 0 28 20"><path d="M2 13c4 1 5-1 7-4 2-3 5-5 8-4 1-2 5-2 5 1l3 1-3 1c0 6-4 9-9 9-4 0-8-1-11-4z"/></svg>';

const Means = {
  bow: 'sit at the bow, where one sees the way', look: 'stand at the mast and see further', tends: 'tend the sail while another steers', askrow: 'ask your friend to row', letsgo: 'let go of the oar', hooks: 'haul in what drifts by',
  finger: 'touch here and your hand takes hold of it', puts: 'put down what you carry here', tiller: 'take the steering oar', lowers: 'take the sail down', storms: 'a squall comes: take the sail down now', hoists: 'put the sail up', rests: 'lay the long mast on the crutches', pole: 'take up an end of the long mast', hauls: 'pull the rope down', lamp: 'take a lantern', hangs: 'hang it up here', boards: 'go to the raft', pipe: 'take the pipe that glass is blown with', pumps: 'press the bellows', blows: 'blow the glass over the fire', drops: 'let go of what you carry', stone: 'pick up a stone', saws: 'saw, to and fro, with another', frond: 'take the palm frond', aboard: 'fix the branch to the raft', dips: 'dip it in the tub', throws: 'throw it', oars: 'take the oars and row', rises: 'stand up', steps: 'step ashore or step aboard', hand: 'wave a friend over', fetches: 'row back for a friend', saves: 'help a friend out of the water',
  points: 'a friend points at this: look here', helm: 'push the steering oar from side to side', sheet: 'let the sail out or haul it in', rows: 'row, whichever way you push', looks: 'look around', legs: 'walk: push your thumb', gap: 'something here can be picked up', meets: 'talk to them', away: 'go over to them and talk', gives: 'give them what you hold', own: 'say something in your own words', people: 'who is here, bring a friend', friend: 'a friend is over there', birds: 'how many of five carved birds you have found',
};
const others = {
  points: `<div class="looks on" style="--mark:#e8a13c"><svg viewBox="-15 -15 30 39">${Marks.points}</svg><span>Ann: look!</span></div>`,
  helm: holds('has-left', Marks.helm + Ways.side), sheet: holds('has-right', `${Rope}${Marks.sail}`), rows: holds('has-left', Marks.oars + Ways.side + Ways.up), looks: holds('has-right', Marks.eye + Ways.side),
  legs: `<div id="rings"><s id="legs" class="on thumb"><em>${svg('<circle r="26"/><circle r="9" class="full slides"/>', 32)}</em></s></div>`, gap: `<div id="rings"><i class="on">${svg(Marks.finger, 14)}</i></div>`,
  meets: beside('meets'), away: beside('meets', 'away'), gives: beside('gives'), own: `<div id="offers" class="on"><button class="own">${svg(Icons.own, 14)}</button></div>`,
  people: `<button id="people">${person}<b>1</b></button>`, friend: '<div id="marks"><i style="--mark:#e8a13c;--points:block;--way:0rad;opacity:1"></i></div>', birds: `<div id="birds" class="on">${bird.replace('<svg', '<svg class="found"')}${bird.repeat(4)}</div>`,
};
const only = after('--only')?.split(','), all = Object.keys(Means).filter((k) => (!only || only.includes(k)) && (others[k] || Marks[k])), sign = (k) => others[k] ?? ring(k);

const page = (cells, wide, tall) => `<!DOCTYPE html><meta charset="utf-8"><style>${css}
html, body { position: static !important; height: auto !important; overflow: visible !important; background: #26323a; } main { display: grid; grid-template-columns: repeat(${wide}, 190px); gap: 10px; padding: 10px; }
.cell { height: ${tall}px; background: linear-gradient(#7d98a3, #6f7f78); position: relative; } .cell > span { position: absolute; left: 0; right: 0; top: 0; background: #26323a; color: #fff; font: 17px/24px Arial; padding: 0 4px; z-index: 9; } .cell > .means { top: auto; bottom: 0; font: 13px/16px Arial; min-height: 34px; padding: 2px 5px; }
.cell .box { position: absolute; inset: 24px 0 ${tall > 180 ? 34 : 0}px; display: grid; place-items: center; }
.cell .box #rings, .cell .box #marks { position: static !important; overflow: visible; display: grid; place-items: center; }
.cell .box #rings > *, .cell .box #marks > i, .cell .box > b, .cell .box > button, .cell .box > div { position: relative !important; inset: auto !important; left: auto !important; top: auto !important; bottom: auto !important; margin: 0 !important; transform: none !important; opacity: 1 !important; }
.cell .box #birds, .cell .box > #people, .cell .box #offers { display: flex !important; } *, *::before, *::after { animation-play-state: paused !important; animation-delay: -0.75s !important; transition: none !important; }
</style><main>${cells.map(([label, k, means]) => `<div class="cell"><span>${label}</span><div class="box">${sign(k)}</div>${means ? `<span class="means">${means}</span>` : ''}</div>`).join('')}</main>`;

mkdirSync(folder, { recursive: true });
const { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch(), draws = async (cells, wide, tall, file) => {
  const p = await browser.newPage({ viewport: { width: wide * 200 + 10, height: 400 }, deviceScaleFactor: 1.5 });
  await p.setContent(page(cells, wide, tall));
  await p.screenshot({ path: file, fullPage: true });
  await p.close();
};
if (args.includes('--all')) await draws(all.map((k) => [k, k, Means[k]]), 6, 190, join(folder, 'signs.png'));
else {
  const key = {};
  for (let s = 1; s <= Number(after('--strangers') ?? 4); s++) {
    const order = all.map((k, i) => ({ k, at: (i * 7919 * (s + 1) + s * 104729 + (i * i * 31 * s)) % 997 })).sort((a, b) => a.at - b.at).map(({ k }) => k);
    key[s] = Object.fromEntries(order.map((k, i) => [i + 1, k]));
    for (let i = 0; i < order.length; i += 8) await draws(order.slice(i, i + 8).map((k, j) => [String(i + j + 1), k]), 4, 170, join(folder, `stranger-${s}-${i / 8 + 1}.png`));
  }
  writeFileSync(join(folder, 'key.json'), JSON.stringify({ key, means: Means }, null, 1));
}
await browser.close();
