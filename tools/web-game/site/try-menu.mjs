// The one menu played, by one on a phone and one on a computer in the world everybody lands in: it opens by its button, by the count beside it and by Esc, shuts by a touch beside it, Esc and the phone's way back (and the page stays), has six rows at the most and none that does nothing; the sound goes off and stays off; and the signs in the world: a word until used three times, then the picture, said again by a long press that does nothing else; wave and sit down stand in the world. The site is made first (make.mjs). Usage: node tools/web-game/site/try-menu.mjs <folder> [--part menu]
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { atMenu, blind, browsed, goes, shot, shutsMenu, until } from './browsers.mjs';

const folder = process.argv[2], wrong = [], wait = (ms) => new Promise((r) => setTimeout(r, ms)), holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} menu: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'menu-')), common: 16 } }), open = (p) => p.evaluate(() => document.getElementById('panel').classList.contains('on')), stands = (p) => p.evaluate(() => {
  const { state, voyage: v } = window.walk;
  Object.assign(state, { wakes: null, rises: null, low: 1.6 });
  v.morning.up = true;
  v.morning.stood_();
}), rows = (p) => p.evaluate(() => [...document.querySelectorAll('#menu-first > button')].filter((e) => e.offsetHeight).map((e) => e.innerText.replace(/\s+/g, ' ').trim()));

async function menu() {
  const joe = await b.opens('', { name: 'joe', phone: true, scale: 2 });
  holds('one is in', await goes(joe, 'Joe'));
  await stands(joe);
  await wait(800);
  const url = joe.url();
  holds('alone there is one button and no count', await joe.evaluate(() => document.getElementById('people').hidden && [...document.querySelectorAll('#bar button')].filter((e) => e.offsetHeight).length === 1));
  await atMenu(joe);
  const alone = await rows(joe);
  holds('alone nobody is listed, and the rows are few', alone.length === 5 && !alone.some((r) => /Who/.test(r)), alone.join(' | '));
  holds('every row is big enough for a thumb', await joe.evaluate(() => [...document.querySelectorAll('#menu-first button')].filter((e) => e.offsetHeight).every((e) => e.offsetHeight >= 44)));
  await joe.goBack({ waitUntil: 'commit' }).catch(() => {});
  await wait(400);
  holds('the phone\'s way back shuts the menu, and the game stays', !(await open(joe)) && joe.url() === url && await joe.evaluate(() => window.walk.state.walking));
  await atMenu(joe);
  await joe.touchscreen.tap(195, 120);
  await wait(400);
  holds('a touch beside it shuts it', !(await open(joe)) && joe.url() === url);
  await atMenu(joe, 'settings');
  await joe.click('#sound');
  await wait(500);
  holds('the sound is off', await joe.evaluate(() => window.townSound.context?.state === 'suspended'), await joe.evaluate(() => window.townSound.context?.state));
  await joe.touchscreen.tap(195, 120);
  await wait(500);
  holds('and a touch does not bring it back', await joe.evaluate(() => window.townSound.context?.state === 'suspended' && localStorage.getItem('sound') === 'off'));
  await atMenu(joe, 'settings');
  await joe.click('#sound');
  await wait(500);
  holds('on again it is heard', await joe.evaluate(() => window.townSound.context?.state === 'running'));
  await joe.evaluate(() => {
    const e = document.getElementById('words-size');
    e.value = 3;
    e.dispatchEvent(new Event('input'));
  });
  holds('the text grows', await joe.evaluate(() => window.walk.state.words.size === 3));
  await shutsMenu(joe);

  const mia = await b.opens('', { name: 'mia', size: [800, 450] });
  await goes(mia, 'Mia');
  await stands(mia);
  await until(mia, () => !document.getElementById('people').hidden, null, 9000);
  await mia.click('#people');
  const two = await rows(mia);
  holds('with a friend the count opens the same menu, with six rows', two.length === 6 && /Who's here 2/.test(two.join()), two.join(' | '));
  await mia.keyboard.press('Escape');
  await wait(400);
  holds('Esc shuts it', !(await open(mia)));
  await mia.keyboard.press('Escape');
  await wait(300);
  holds('and opens it', await open(mia));
  const at = await mia.evaluate(() => [...window.walk.body.at]);
  await mia.keyboard.press('Space');
  await wait(300);
  holds('the space bar in the menu presses its row and does not jump', !(await open(mia)) && await mia.evaluate((y) => Math.abs(window.walk.body.at[1] - y) < 0.4, at[1]));
  await atMenu(mia);
  await mia.click('#bring');
  await wait(300);
  await mia.evaluate(() => document.getElementById('naming').classList.contains('on') && document.getElementById('naming-go').click());
  await until(mia, () => /copied/.test(document.getElementById('news').textContent), null, 6000);
  holds('an invite is one touch', await mia.evaluate(async () => (await navigator.clipboard.readText()) === location.href));

  await Promise.all([joe, mia].map((p, i) => p.evaluate((k) => {
    const { body, state, voyage: v } = window.walk, [x, , z] = v.pose.at;
    window.walk.state.keys.clear();
    body.set(159.4 - k * 3, undefined, 184);
    Object.assign(state, { high: body.at[1], yaw: k ? Math.PI / 2 : -Math.PI / 2, pitch: 0 });
    return [x, z];
  }, i)));
  await mia.evaluate(() => void (window.walk.voyage.boardsAtWas = window.walk.voyage.morning.boardsAt, window.walk.voyage.morning.boardsAt = () => null));
  holds('over a friend near by stands "wave"', await until(mia, () => /wave/.test(document.querySelector('#sign-wave.on')?.textContent ?? ''), null, 9000));
  await blind(mia, false);
  await wait(400);
  await shot(mia, join(folder, 'menu-wave.png'));
  const waves = await mia.evaluate(() => window.walk.state.waves);
  await mia.click('#sign-wave');
  await wait(300);
  holds('a touch waves, and the sign goes', await mia.evaluate((n) => window.walk.state.waves === n + 1 && !document.querySelector('#sign-wave.on'), waves));
  holds('who stands still is shown how to sit', await until(mia, () => /sit down/.test(document.querySelector('#sign-sit.on')?.textContent ?? ''), null, 12000));
  await mia.click('#sign-sit');
  holds('and sits', await until(mia, () => window.walk.seated, null, 4000));
  await wait(400);
  holds('and the sign is gone', !(await mia.evaluate(() => document.querySelector('#sign-sit.on'))));

  const cdp = await joe.context().newCDPSession(joe), touches = (type, x, y) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ id: 1, x, y }] });
  await joe.evaluate(() => {
    const { voyage: v } = window.walk;
    v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    Object.assign(v, { climb: null, local: [0.3, 0.02, -1.0] });
    window.walk.state.yaw = v.pose.yaw + Math.PI;
    window.walk.state.pitch = -0.35;
  });
  const sign = () => joe.evaluate(() => {
    const e = document.getElementById('ring'), m = /translate\(([\d.-]+)px, ([\d.-]+)px\)/.exec(e.style.transform);
    return e.classList.contains('on') ? { at: [Number(m[1]), Number(m[2])], word: e.querySelector('span')?.textContent ?? '' } : null;
  });
  const steers = await until(joe, () => document.getElementById('ring').classList.contains('on') && document.querySelector('#ring span')?.textContent === 'steer', null, 6000), first = await sign();
  holds('aboard the oar\'s sign says "steer"', steers, JSON.stringify(first));
  await blind(joe, false);
  await wait(300);
  await shot(joe, join(folder, 'menu-steer.png'));
  for (let i = 0; i < 3; i++) {
    const s = await sign();
    await touches('touchStart', ...s.at);
    await wait(60);
    await touches('touchEnd');
    if (!(await until(joe, () => window.walk.voyage.works, null, 4000))) holds(`touch ${i + 1} takes the oar`, false);
    if (!i) {
      await wait(500);
      await shot(joe, join(folder, 'menu-hands.png'));
    }
    await joe.evaluate(() => window.walk.voyage.uses());
    await until(joe, () => !window.walk.voyage.works && document.getElementById('ring').classList.contains('on'), null, 6000);
    await wait(500);
  }
  const bare = await sign();
  holds('used three times it is the picture alone', !!bare && bare.word === '', JSON.stringify(bare));
  await touches('touchStart', ...bare.at);
  await wait(750);
  const asked = await sign();
  await touches('touchEnd');
  await wait(200);
  holds('a long press says it again, and does nothing else', asked?.word === 'steer' && !(await joe.evaluate(() => window.walk.voyage.works)), JSON.stringify(asked));
  await wait(3600);
  holds('and for a moment only', (await sign())?.word === '');
  const last = await sign();
  await touches('touchStart', ...last.at);
  await wait(60);
  await touches('touchEnd');
  holds('a short touch on a sign with no word still takes the oar', await until(joe, () => window.walk.voyage.works, null, 4000));

  await joe.evaluate(() => window.walk.voyage.uses());
  await wait(500);
  await atMenu(joe);
  await joe.click('#leave');
  await until(joe, () => document.getElementById('go')?.textContent === 'Continue', null, 15000);
  holds('one leaves, and the first screen says Continue', await joe.evaluate(() => document.getElementById('go').textContent === 'Continue' && !document.getElementById('first').classList.contains('gone')));
}

try {
  await menu();
} catch (e) {
  wrong.push(e.message);
  console.error(`NO  menu: ${e.stack}`);
}
const said = b.said.filter((s) => !/ERR_|Failed to load/.test(s));
holds('nothing is wrong in either page', !said.length, said.slice(0, 3).join(' / '));
await b.close();
process.exit(wrong.length ? 1 : 0);
