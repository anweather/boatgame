// How a talk feels, by an unseen phone on the real room server with a door that answers as slowly as it is told: `slow` (a typed sentence, the large mind taking 1, 4 and 9 seconds: what one sees at each tenth of a second till the first word: he turns and thinks with his hands at once, says a word of his own after two seconds, then his line comes sentence by sentence and nothing of it is taken back; after the limit it is the small mind's), `ahead` (the answer to the one thing to say by the thumb is thought out before it is tapped; tapped while it is still being thought it is not asked twice; something else typed throws it away), `greets` (somebody's first greeting is thought out while one still walks up to them, and thrown away when one turns off) `friend` (somebody beside them reads the line as it comes) and `knock` (a knock-knock to its end, tapped, then typed, then one the player tells). Writes the tenths of a second to <folder>/slow.json. Usage: node tools/web-game/site/try-talk.mjs <folder> --part slow|ahead|greets|friend|knock
import { mkdirSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { Minds } from '../server/minds.mjs';
import { Purse } from '../server/purse.mjs';
import { aboard, quiet } from './asea.mjs';
import { browsed, goes, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], isSlow = Number(process.env.WEB_GAME_SLOW ?? 1) > 1, began = Date.now(), wrong = [], wait = (ms) => new Promise((r) => setTimeout(r, ms)), holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const asked = [], Large = 'claude-opus-5-5', line = (say, first = 'Is that so?', then = '') => ({ say, deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: first }, { do: 'sit', with: '', say: '' }, { do: 'leave', with: '', say: 'See you later.' }], then });
let answers = () => ({ ms: 20, a: line('Well, there you are.') });
const door = async (a) => {
  const { ms, a: said, slowly = 20 } = answers(a), text = JSON.stringify(said), ends = new Promise((_, no) => a.signal.addEventListener('abort', () => no(a.signal.reason)));
  ends.catch(() => {});
  asked.push(a);
  await Promise.race([wait(ms), ends]);
  for (let i = 6; i < text.length + 6; i += 6) {
    await Promise.race([wait(slowly), ends]);
    a.hears?.(text.slice(0, i));
  }
  return { text, used: { fresh: 900, read: 3000, kept: 0, out: 300 } };
}, purse = new Purse(), b = await browsed({ server: { late: 30, more: 15, worlds: mkdtempSync(join(tmpdir(), 'try-talk-')), minds: new Minds({ door, purse }) } });

async function beside() {
  const p = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4 });
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now && window.partyLine.minds);
  await p.evaluate(() => {
    const { voyage: v, state } = window.walk, { body } = v.here, [x, z, tx, tz] = [1322.4, 872.3, 1320.9, 871.6];
    v.stops();
    body.set(x, undefined, z);
    if (v.on) v.leaves([...body.at]), v.moors();
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch: 0.02, climb: null });
    v.minds.begins('rar');
  });
  await free(p);
  return p;
}

const free = (p) => until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking && !document.getElementById('offers').classList.contains('waits')), types = async (p, words) => {
  await free(p);
  await p.evaluate(() => [...document.querySelectorAll('#offers button')].at(-1).click());
  await p.fill('#own-words', words);
  await p.keyboard.press('Enter');
}, taps = async (p, words) => {
  await free(p);
  return p.evaluate((w) => [...document.querySelectorAll('#offers button')].find((e) => e.textContent.trim() === w)?.click() ?? true, words);
}, last = (p) => p.evaluate(() => window.walk.voyage.minds.log.filter((l) => l[0] === 'rar').at(-1)), under = (p) => p.evaluate(() => window.walk.voyage.minds.beside.offers?.map((o) => o.say) ?? []);

const watches = (p) => p.evaluate(() => {
  const m = window.walk.voyage.minds, out = (window.tenths_ = []), from = { act: m.hand.act[0], told: m.log.length };
  let began = 0, frames = 0, next = 0;
  const looks = () => {
    if (!began && m.log.length > from.told) began = performance.now();
    if (began && frames++ >= 0 && performance.now() - began >= next) {
      const f = m.hand.friend.figure, words = window.townTalk.now?.words.all.filter((l) => l.v === m.hand.friend && l.over === null).at(-1);
      out.push({ ms: Math.round(performance.now() - began), frames, hands: m.hand.act[0] > from.act ? f.folk.acts[f.over]?.name ?? '' : '', turned: !!m.hand.looks, air: words ? words.words.filter((w) => w.at <= words.t).map((w) => w.text).join(' ') : '', asking: !!m.asking, told: !!m.asking?.told, dots: !!document.getElementById('thinks') });
      next = (Math.floor((performance.now() - began) / 100) + 1) * 100;
    }
    if (!window.watched_) requestAnimationFrame(looks);
  };
  window.watched_ = false;
  looks();
}), seen = (p) => p.evaluate(() => ((window.watched_ = true), window.tenths_));

async function slow() {
  const p = await beside(), all = {}, Says = { 1000: ['She lost her mast and kept you. I have known better boats do it the other way round.', 'this raft is garbage'], 4000: ['My arms are two oars, and neither asks the other. Most days we arrive.', 'how do you even row that thing'], 9000: ['You will never hear this one. It came too late.', 'why is the water so loud'] }, Small = 'It is loud because nobody has asked it to stop.';
  for (const [ms, [say, words]] of Object.entries(Says).map(([k, v]) => [Number(k), v])) {
    answers = ({ model }) => (model === Large ? { ms, a: line(say) } : { ms: 700, a: line(Small) });
    await free(p);
    await passes(p, 1);
    await watches(p);
    await types(p, words);
    if (ms === 4000) {
      await until(p, () => window.walk.voyage.minds.log.at(-1)?.[0] === 'waits');
      await passes(p, 0.5);
      await shot(p, join(folder, 'slow-he-thinks.png'));
    }
    await until(p, () => window.walk.voyage.minds.log.at(-1)?.[2] === 'words');
    await free(p);
    const a = (await last(p))[6];
    await until(p, (t) => window.tenths_.at(-1)?.air === t, a, 20000);
    const rows = await seen(p), waits = await p.evaluate(() => window.walk.person?.lines?.waits ?? window.walk.voyage.minds.hand.person.lines.waits), own = ms > 7000 ? Small : say, isOwn = (t) => t && own.startsWith(t), word = rows.find((r) => isOwn(r.air)), hands = rows.find((r) => r.hands), filler = rows.find((r) => r.air && waits.some((w) => w.startsWith(r.air)));
    all[ms] = rows.filter((r) => r.ms <= (word?.ms ?? 1e9) + 3000);
    holds(`${ms / 1000} s: he turns and thinks with his hands at once`, hands && rows.find((r) => r.turned) && (hands.ms <= 300 || (isSlow && hands.frames <= 4)), `${hands?.ms} ms, ${hands?.hands}`);
    holds(`${ms / 1000} s: ${ms > 2500 ? 'after two seconds he says a word of his own' : 'he needs no word in between'}`, ms > 2500 ? filler && filler.ms >= 1900 && filler.ms < (isSlow ? 6000 : 3000) : !filler, filler ? `${filler.ms} ms, "${filler.air}"` : '');
    holds(`${ms / 1000} s: ${ms > 7000 ? 'at the limit the small mind\'s line is said' : 'his line comes when it is made'}`, a === own && word && word.ms >= Math.min(ms, 7000) - 300 && word.ms < Math.min(ms, 7000) + (isSlow ? 6000 : 1600), `first word after ${word?.ms} ms, "${a}"`);
    const lines = rows.filter((r) => isOwn(r.air)).map((r) => r.air);
    holds(`${ms / 1000} s: what was said stays said, to the last word`, lines.every((t, i) => !i || t.startsWith(lines[i - 1])) && lines.at(-1) === own, lines.at(-1));
    holds(`${ms / 1000} s: no dots, and the first words stand there while the rest is made`, rows.every((r) => !r.dots) && (ms > 7000 || rows.some((r) => (isSlow ? r.told : r.asking && isOwn(r.air)))));
    if (ms === 1000) {
      holds('a word comes each eighth of a second', isSlow || lines.length < 2 || rows.find((r) => r.air === own).ms - word.ms < own.split(' ').length * 125 + 900, `${rows.find((r) => r.air === own)?.ms - word?.ms} ms for ${own.split(' ').length} words`);
      await p.evaluate(() => window.walk.voyage.minds.speaks('rar', window.walk.voyage.minds.hand, 'One two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen.', true));
      await until(p, () => window.townTalk.now.words.all.some((l) => l.over === null && l.words.at(-1)?.text === 'sixteen.'));
      const tapped = await p.evaluate(() => {
        const at = () => window.townTalk.now.words.all.filter((l) => l.over === null).at(-1), before = at().words.some((w) => w.at > at().t);
        return [before, window.walk.voyage.minds.pressed({ x: 195, y: 300 }), at().words.every((w) => w.at <= at().t), window.walk.voyage.minds.pressed({ x: 195, y: 300 })];
      });
      holds('a tap shows the whole line at once', tapped[1] && tapped[2] && !tapped[3], tapped.join());
      await shot(p, join(folder, 'slow-says.png'));
    }
  }
  writeFileSync(join(folder, 'slow.json'), JSON.stringify(all));
  const how = purse.says()['how long, the last ten of each kind'];
  holds('the owner sees how long it took', how.typed?.of === 3 && how.typed['ms to the first word'].worst >= 6000, JSON.stringify(how));
}

async function ahead() {
  const p = await beside(), isOut = () => until(p, () => window.walk.voyage.minds.ahead?.over);
  const Asks = /The player says: "Is that so\?"/, asksIt = (list) => list.filter(({ now }) => Asks.test(now.split('Just now:')[1])).length, Own = ['I have rowed it in my sleep.', 'Twice, and once on purpose.', 'They would not let me in singing.', 'At the end of the dock, as ever.'], Back = ['It is. I asked the basket.', 'It is. Ask my knees.', 'It is. Nearly.'];
  let own = 0, back = 0;
  await isOut();
  answers = ({ now }) => (Asks.test(now.split('Just now:')[1]) ? { ms: 1500, a: line(Back[back++ % 3], 'And then what?') } : { ms: 30, a: line(Own[own++ % 4]) });
  await types(p, 'have you been to the caps');
  await free(p);
  holds('as soon as it stands by the thumb its answer is asked for', await until(p, () => window.walk.voyage.minds.ahead?.say === 'Is that so?'), (await under(p)).join(' | '));
  await isOut();
  own = 1;
  const before = asked.length;
  await watches(p);
  await taps(p, 'Is that so?');
  await until(p, () => window.walk.voyage.minds.log.at(-1)?.[6] === 'It is. I asked the basket.');
  await until(p, () => window.tenths_.at(-1)?.air === 'It is. I asked the basket.', null, 30000);
  const rows = await seen(p), word = rows.find((r) => 'It is. I asked the basket.'.startsWith(r.air || '-'));
  holds('a tap finds it ready', word && (word.ms <= 400 || (isSlow && word.ms < 3000)), `first word after ${word?.ms} ms`);
  holds('and nobody was asked again for it', !asksIt(asked.slice(before)), `${asked.length - before} since, for the next one`);
  const many = asked.length;
  await types(p, 'have you been to the mountain');
  await until(p, () => window.walk.voyage.minds.ahead?.say === 'Is that so?' && !window.walk.voyage.minds.ahead.over);
  await taps(p, 'Is that so?');
  await until(p, () => window.walk.voyage.minds.log.at(-1)?.[2] === 'said' && window.walk.voyage.minds.log.at(-1)[6] === 'It is. Ask my knees.');
  holds('tapped while it is still thought about, that very thought is waited for', asksIt(asked.slice(many)) === 1);
  await types(p, 'have you been to the salt city');
  await until(p, () => window.walk.voyage.minds.ahead && !window.walk.voyage.minds.ahead.over);
  await types(p, 'never mind, where is Zer');
  await until(p, () => window.walk.voyage.minds.log.at(-1)?.[2] === 'words' && !window.walk.voyage.minds.asking);
  holds('something else typed throws it away', (await last(p))[6] === Own[3], JSON.stringify(purse.says()['thought ahead']));
  holds('the owner sees how often it was of use', purse.says()['thought ahead'].taken >= 1 && purse.says()['thought ahead'].asked >= 3);
}

async function greets() {
  const p = await beside(), stands = (x, z, tx, tz) => p.evaluate(([x, z, tx, tz]) => {
    const { voyage: v, state } = window.walk, { body } = v.here;
    body.set(x, undefined, z);
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch: 0 });
  }, [x, z, tx, tz]), of = () => p.evaluate(() => (({ id, why, over }) => ({ id, why, over }))(window.walk.voyage.minds.ahead ?? {})), Zer = [1340.1, 872.9], Niloth = [1331.4, 875.2], Greets = 'You walk like somebody who was carried most of the way.', greetings = (who) => asked.filter(({ now, stays }) => /comes up to you/.test(now) && stays[1].startsWith(`Your person\n${who}`)).length;
  answers = ({ now }) => ({ ms: 1200, a: line(/comes up to you/.test(now) ? Greets : 'Mm.') });
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await stands(1330, 873.6, ...Zer);
  await until(p, () => window.walk.voyage.minds.farther()?.id === 'zer');
  await passes(p, 0.5);
  await stands(1332, 873.5, ...Zer);
  holds('two metres nearer to Zer, and her greeting is asked for', await until(p, () => window.walk.voyage.minds.ahead?.why === 'spoken' && window.walk.voyage.minds.ahead.id === 'zer', null, 20000), JSON.stringify(await of()));
  await until(p, () => window.walk.voyage.minds.ahead?.over);
  await stands(1337.8, 873.2, ...Zer);
  await passes(p, 0.3);
  const from = await p.evaluate(() => (window.walk.voyage.minds.begins('zer'), performance.now()));
  await until(p, (t) => window.walk.voyage.minds.log.at(-1)?.[6] === t, Greets);
  const took = await p.evaluate((t) => performance.now() - t, from);
  holds('when one stands before her it is ready', took < (isSlow ? 3000 : 400) && greetings('Zer') === 1, `${Math.round(took)} ms, asked ${greetings('Zer')} times`);
  await p.evaluate(() => window.walk.voyage.minds.ends());
  await stands(1322.5, 873.4, ...Niloth);
  await until(p, () => window.walk.voyage.minds.farther()?.id === 'niloth');
  await passes(p, 0.5);
  await stands(1324.5, 873.8, ...Niloth);
  await until(p, () => window.walk.voyage.minds.ahead?.id === 'niloth', null, 20000);
  await stands(1324.5, 873.8, 1310, 872);
  holds('whoever turns off from Niloth takes it along no further', await until(p, () => !window.walk.voyage.minds.ahead, null, 20000) && greetings('Niloth') <= 1, JSON.stringify(await of()));
}

async function friend() {
  const p = await beside(), q = await b.opens(p.url().slice(b.at.length), { name: 'ben', phone: true, share: 0.3 }), First = 'She lost her mast and kept you.', Whole = `${First} I have known better boats do it the other way round.`;
  await goes(q, 'Ben');
  await quiet(q);
  await until(q, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage?.minds?.hand?.heard && window.townTalk?.now);
  await q.evaluate(() => {
    const { voyage: v, state } = window.walk, { body } = v.here;
    v.stops();
    body.set(1322.6, undefined, 869);
    if (v.on) v.leaves([...body.at]), v.moors();
    Object.assign(state, { high: body.at[1], yaw: Math.atan2(1320.9 - 1322.6, 871.6 - 869), pitch: 0, climb: null });
  });
  await passes(q, 2);
  await p.evaluate(() => window.walk.voyage.minds.meets || window.walk.voyage.minds.begins('rar'));
  await free(p);
  await p.evaluate(() => (window.walk.voyage.minds.meets.still = window.walk.voyage.minds.clock));
  answers = () => ({ ms: 300, a: line(Whole), slowly: 90 });
  await q.evaluate(() => {
    const m = window.walk.voyage.minds;
    window.heard_ = [];
    window.hearing = setInterval(() => {
      const l = window.townTalk.now?.words.all.filter((o) => o.v === m.hand.friend && o.over === null).at(-1), text = l?.words.filter((w) => w.at <= l.t).map((w) => w.text).join(' ') ?? '';
      if (text !== window.heard_.at(-1)) window.heard_.push(text);
    }, 50);
  });
  await types(p, 'this raft is garbage');
  await until(q, (t) => window.heard_.at(-1)?.endsWith(t), Whole, 60000);
  const heard = (await q.evaluate(() => window.heard_)).filter((t) => /She/.test(t));
  holds('a friend beside them reads the line as it comes, and nothing of it twice', heard.length > (isSlow ? 1 : 4) && heard.at(-1).endsWith(Whole) && heard.every((t, i) => !i || t.startsWith(heard[i - 1])), `${heard.length} steps, ${heard[0]} ... ${heard.at(-1)}`);
}

async function knock() {
  const p = await beside(), Made = { tapped: ['Mast', 'Mast you always come home without one?'], typed: ['Oar', 'Oar you coming in, or is the sea still better company?'] }, standsIn = () => p.evaluate(() => {
    const m = window.walk.voyage.minds, f = m.hand.friend.figure, at = window.townTalk.now.words.boxes?.find((o) => o.l.v === m.hand.friend && o.l.over === null), up = window.walk.voyage.shownAt([f.head[0], f.head[1] + 0.15, f.head[2]]);
    return at && { text: at.l.words.map((w) => w.text).join(' '), low: innerHeight / 2 - (at.y - at.h) * innerHeight, high: innerHeight / 2 - (at.y + at.h) * innerHeight, left: innerWidth / 2 + (at.x - at.w) * innerHeight, right: innerWidth / 2 + (at.x + at.w) * innerHeight, head: up[1], wide: innerWidth };
  });
  let [Name, End] = Made.tapped;
  answers = ({ now }) => ({ ms: 300, a: /"say" is the name alone/.test(now) ? line(`${Name}.`, 'x', End) : /told you a knock-knock to its end/.test(now) ? line('Lettuce in! Niloth, come and hear this, it is wet and it is about me.') : line('I like you better dry.') });
  for (const how of ['tapped', 'typed']) {
    [Name, End] = Made[how];
    const before = asked.length, says = how === 'tapped' ? taps : types;
    await types(p, 'tell me a knock knock joke');
    await until(p, () => /knock, knock/i.test(window.walk.voyage.minds.log.at(-1)?.[6] ?? ''));
    await free(p);
    holds(`${how}: he knocks at once`, (await last(p))[1] === 'at once' && (await under(p))[0] === "Who's there?", `${(await last(p))[6]} ${(await under(p)).join(' | ')}`);
    if (how === 'tapped') await until(p, () => window.walk.voyage.minds.ahead?.over);
    await says(p, how === 'tapped' ? "Who's there?" : 'whos there');
    await until(p, (n) => window.walk.voyage.minds.log.at(-1)?.[6] === `${n}.`, Name);
    await free(p);
    holds(`${how}: the name, and the next button asks for the rest`, (await under(p))[0] === `${Name} who?`, (await under(p)).join(' | '));
    if (how === 'tapped') await passes(p, 1), await shot(p, join(folder, 'knock-name.png'));
    await says(p, how === 'tapped' ? 'Mast who?' : 'who');
    holds(`${how}: and the end`, await until(p, (e) => window.walk.voyage.minds.log.at(-1)?.[6] === e, End), (await last(p))[6]);
    holds(`${how}: one thought made both, the name and its end`, asked.slice(before).filter(({ now }) => /"say" is the name alone/.test(now)).length === 1 && !asked.slice(before).some(({ now }) => /Now comes the end/.test(now)));
    await until(p, (e) => window.townTalk.now.words.boxes?.some((o) => o.l.over === null && o.l.words.map((w) => w.text).join(' ') === e), End);
    await passes(p, 2);
    const at = await standsIn();
    holds(`${how}: it stands over his head, all in the picture`, at?.text === End && at.low <= at.head + 4 && at.high >= 0 && at.left >= 0 && at.right <= at.wide, JSON.stringify(at));
    if (how === 'tapped') await shot(p, join(folder, 'knock-end.png'));
  }
  await types(p, 'knock knock');
  holds('the player knocks, and he asks who is there', await until(p, () => /who's there/i.test(window.walk.voyage.minds.log.at(-1)?.[6] ?? '')), (await last(p))[6]);
  await types(p, 'lettuce');
  holds('then the name back', await until(p, () => window.walk.voyage.minds.log.at(-1)?.[6] === 'Lettuce who?'));
  await types(p, 'lettuce in, it is raining');
  holds('and he hears its end for what it is', await until(p, () => /^Lettuce in! Niloth/.test(window.walk.voyage.minds.log.at(-1)?.[6] ?? '')), (await last(p))[6]);
  holds('he remembers that he was told one', await p.evaluate(() => window.walk.voyage.minds.today.rows.some((r) => r[0] === 'told joke' && r[1] === 'rar') && window.walk.voyage.minds.today.rows.some((r) => r[0] === 'heard joke')));
}

try {
  await { slow, ahead, greets, friend, knock }[part]();
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
