// How long until one can move, on a phone of 390 by 844 with nothing kept from before, over 10 Mbit a second (40 ms each way) and over 3 (80 ms): from the address to the button, and from a tap made at once to walking (Begin), and for a friend to standing on the raft that is at sea (Join), to seeing the others there as plain figures and then as themselves; beside it what came over the line. A second visit, with all kept, last. Usage: node tools/web-game/site/times.mjs [--of 10,3]
import { helm } from '../../walk-sail/see.mjs';
import { blind, browsed, facts, goes, ready, until } from './browsers.mjs';

const args = process.argv.slice(2), lines = (args[0] === '--of' ? args[1] : '10,3').split(',').map(Number), b = await browsed({ server: { late: 5, more: 5 } }), host = await b.opens('', { name: 'host', size: [320, 200] }), found = [];
await goes(host);
await host.evaluate((h) => {
  const { voyage: v, state } = window.walk, { crossing: { home: { dockHead: [hx, hz] }, told } } = v, k = 600 / Math.hypot(told[10] - hx, told[11] - hz);
  v.morning.stood_();
  Object.assign(state, { wakes: null, rises: null });
  v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
  v.uses();
  v.worker.postMessage({ puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
  const steers = new Function(`return (${h})`)();
  setInterval(() => steers('home'), 50);
}, helm.toString());
await host.waitForTimeout(1500);

for (const mbit of lines) for (const [what, path] of [['Begin', ''], ['Join', host.url().slice(b.at.length)]]) {
  const page = await b.opens('about:blank', { name: what, phone: true, mbit });
  let bytes = 0;
  page.cdp.on('Network.loadingFinished', (e) => (bytes += e.encodedDataLength));
  const from = Date.now(), since = () => (Date.now() - from) / 1000;
  await page.goto(b.at + path, { waitUntil: 'commit' });
  await until(page, (w) => document.getElementById('go')?.textContent === (w === 'Begin' ? 'Play' : w) && !document.getElementById('go').hidden, what);
  const button = since();
  await page.click('#go');
  await blind(page);
  await until(page, (w) => window.walk?.state.walking && document.getElementById('first').classList.contains('gone') && (w === 'Begin' || window.walk.voyage.on), what, 60000);
  const moves = since(), sent = bytes;
  await until(page, () => window.walk.together.friends.size === 0 || [...window.walk.together.friends.values()].some((f) => f.figure), null, 60000);
  const seen = since(), { on } = await facts(page);
  await until(page, () => [...window.walk.together.friends.values()].every((f) => f.figure && !f.figure.folk.plain), null, 60000);
  const whole = since();
  found.push(`${what} at ${mbit} Mbit/s: the button after ${button.toFixed(1)} s, ${what === 'Begin' ? 'one can move' : on === 'raft' ? 'aboard' : `NOT aboard (${on})`} after ${moves.toFixed(1)} s, ${(sent / 1e6).toFixed(2)} MB${what === 'Join' ? `; the others are seen after ${seen.toFixed(1)} s, with their own bodies after ${whole.toFixed(1)} s` : ''}`);
  console.log(found.at(-1));
  if (what === 'Begin' && mbit === lines.at(-1)) {
    await page.goto('about:blank');
    const again = Date.now();
    await page.goto(b.at, { waitUntil: 'commit' });
    await ready(page);
    await page.click('#go');
    await until(page, () => window.walk?.state.walking);
    console.log(`Begin at ${mbit} Mbit/s, a second time: one can move after ${((Date.now() - again) / 1000).toFixed(1)} s`);
  }
  await page.context().close();
}
if (b.said.length) console.log(b.said.slice(0, 5));
await b.close();
process.exit(0);
