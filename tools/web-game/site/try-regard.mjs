// What one is to the people, seen and heard, by an unseen phone on the real room server with a made door: `rar` and `loth` (the same greeting and the same three questions by five players: a stranger, a kind one with gifts, a rude one, a rude one who has made up for it, one who finds nothing; what they do with their body, and the moment put to the mind, kept in <folder>/<who>.json) and `back` (somebody talks, goes, and comes back on another browser with the same key: the same standing and day, and the last talk before the mind) and `mends` (three who were wronged, and the deed of each that makes it good). Usage: node tools/web-game/site/try-regard.mjs <folder> --part rar|loth|back|mends [--player kind (that one alone)]
import { mkdirSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { Minds } from '../server/minds.mjs';
import { Purse } from '../server/purse.mjs';
import { aboard, quiet } from './asea.mjs';
import { browsed, goes, once, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], part = args[args.indexOf('--part') + 1], began = Date.now(), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${part}, ${Math.round((Date.now() - began) / 1000)} s: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const asked = [], Hour = 3600e3, Note = 'They promised to bring a straight piece of driftwood.', door = async (a) => {
  asked.push(a);
  if (a.shape.properties.note) return { text: JSON.stringify({ note: Note }), used: { fresh: 400, out: 30 } };
  const say = /They wronged you/.test(a.now) ? ['Mind the plank.', 'It is over there.', 'No.', 'I have work.'] : ['There you are.', 'The tide is good today.', 'Take that end, then.', 'Best is a large word for a Saturday.'];
  return { text: JSON.stringify({ say: say[asked.length % 4], deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Is that so?' }], then: '', uses: '', tone: 'plain' }), used: { fresh: 900, read: 3000, out: 80 } };
}, b = await browsed({ server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'try-regard-')), minds: new Minds({ door, purse: new Purse({ limits: { party: 9, address: 9, day: 9, hour: 9 } }) }) } });
const ashore = async (p) => {
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.hand?.here && window.townTalk?.now && window.partyLine.minds);
}, stands = (p, x, z, tx, tz) => p.evaluate(([x, z, tx, tz]) => {
  const { voyage: v, state } = window.walk, { body } = v.here;
  v.stops();
  body.set(x, undefined, z);
  if (v.on) v.leaves([...body.at]), v.moors();
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(tx - x, tz - z), pitch: 0, climb: null });
}, [x, z, tx, tz]), crewOf = (p) => p.evaluate(() => window.partyLine.party).then((code) => [...b.room.parties.all.get(code).seats.values()].find((s) => s.crew)?.crew), free = (p) => until(p, () => window.walk.voyage.minds.beside.offers && !window.walk.voyage.minds.asking && !document.getElementById('offers').classList.contains('waits')), types = async (p, words) => {
  await free(p);
  await p.evaluate(() => [...document.querySelectorAll('#offers button')].at(-1).click());
  await p.fill('#own-words', words);
  await p.keyboard.press('Enter');
  await until(p, (w) => window.walk.voyage.minds.meets?.talk.some(([who, t]) => !who && t === w), words);
  await free(p);
};

const Players = {
  stranger: () => ({ rows: [] }),
  kind: (who) => ({ rows: [['met', '', 50], ['gave', who === 'rar' ? 'coconut' : 'driftwood', 30], ['pulled', 'sea', 29], ['carried', 'mast', 26], ['hung', 'lantern', 5]], regard: { tone: [1, 0.5, Date.now() - 5 * Hour] } }),
  rude: () => ({ rows: [['met', '', 50], ['rude', '', 3]] }),
  mended: () => ({ rows: [['met', '', 50], ['rude', '', 28], ['mended', '', 1]] }),
  stuck: () => ({ rows: [['met', '', 50]], played: 7 * 60e3 }),
}, Asks = ['how is it going today', 'can you help me with something?', 'what should I do?'], Spots = { loth: { far: [1322.1, 878.6], near: [1317.4, 878.6] }, rar: { far: [1328.2, 872.4], near: [1322.9, 872.1] } };

const seen = (p, who) => p.evaluate((who) => {
  const m = window.walk.voyage.minds, one = m.who(who), at = one.at ?? one.spot, f = one.friend.figure, me = m.player, to = Math.atan2(me[0] - at[0], me[2] - at[2]), off = Math.abs(Math.atan2(Math.sin(f.yaw - to), Math.cos(f.yaw - to))), still = one.v?.p?.a ?? null;
  return { stage: m.stageOf(who), far: Math.round(one.far(me) * 10) / 10, off: Math.round((off * 180) / Math.PI), does: f.folk.acts[f.now]?.name ?? '', works: still?.join() ?? '', job: one.job?.does ?? '' };
}, who);

const own = args.includes('--player') ? [args[args.indexOf('--player') + 1]] : Object.keys(Players);

async function five(who) {
  const p = await b.opens('', { name: 'ann', phone: true, scale: 2, share: 0.4 }), all = {};
  await ashore(p);
  await until(p, (w) => window.walk.voyage.minds.who(w)?.friend?.figure, who);
  const crew = await once(() => crewOf(p), Boolean);
  if (!crew) console.log('no crew', await p.evaluate(() => [window.partyLine.state, !!window.partyLine.world, window.partyLine.keepsWorlds, Object.keys(localStorage)].join(' | ')), JSON.stringify([...b.room.parties.all.values()].map((o) => [o.code, [...o.seats.values()].map((s) => [!!s.line, !!s.crew, s.silent]), o.world.crew.length])));
  const home = await p.evaluate((w) => {
    const one = window.walk.voyage.minds.who(w), at = one.at ?? one.spot;
    return [at[0], at[2]];
  }, who);
  for (const [name, of] of Object.entries(Players).filter(([k]) => own.includes(k))) {
    const { rows, regard = {}, played = 60e3 } = of(who), laid = rows.map(([what, thing, hours]) => [0, who, what, thing, Date.now() - hours * Hour]), { far, near } = Spots[who];
    await p.evaluate(() => window.walk.voyage.minds.ends());
    await stands(p, 1338, 868, 1345, 860);
    Object.assign(crew, { rows: structuredClone(laid), worn: {}, regard: { [who]: regard }, played, marks: {}, notes: {}, stats: {}, day: null });
    await p.evaluate(([who, laid, regard]) => {
      const m = window.walk.voyage.minds, rows = laid.map((r) => [window.walk.state.who, ...r.slice(1)]);
      for (const mem of [m.own, m.all]) Object.assign(mem, { rows: [...rows], worn: {} });
      Object.assign(m, { sent: rows.map((r) => r.slice(1, 4).join()), queue: [], regard: { [who]: regard }, cameOver: true });
      m.today.rows = [];
      m.log = m.log.filter((l) => l[0] !== 'comes to meet');
      m.lately.clear();
      m.greeted.clear();
      m.weighs();
      m.hold.triesAt = m.raftAt = 1e9;
      const one = m.who(who);
      if (one.v) Object.assign(one, { noticed: 0, hasCome: -1e9 });
      else one.lets(), Object.assign(one, { sits: false, hasCome: false });
    }, [who, laid, regard]);
    await until(p, ([w, x, z]) => ((at) => Math.hypot(at[0] - x, at[2] - z) < 0.9)((({ at, spot }) => at ?? spot)(window.walk.voyage.minds.who(w))) && !window.walk.voyage.minds.who(w).job, [who, ...home], 40000);
    const from = asked.length;
    await stands(p, ...far, ...home);
    await passes(p, 4.5);
    const afar = await seen(p, who), came = await p.evaluate((w) => ((m) => (m.who(w).job?.does === 'greets' || m.log.some((l) => l[0] === 'comes to meet')) && m.who(w).far(m.player))(window.walk.voyage.minds), who);
    const spot = await p.evaluate(([w, far]) => {
      const one = window.walk.voyage.minds.who(w), at = one.at ?? one.spot, way = [far[0] - at[0], far[1] - at[2]], l = Math.hypot(...way) || 1;
      return [[at[0] + (way[0] / l) * 2.3, at[2] + (way[1] / l) * 2.3], [at[0], at[2]]];
    }, [who, far]), walked = Math.hypot(spot[1][0] - home[0], spot[1][1] - home[1]);
    if (came === false || (await seen(p, who)).far > 2.6) await stands(p, ...(came === false ? near : spot[0]), ...(came === false ? home : spot[1]));
    await p.evaluate((w) => window.walk.voyage.minds.begins(w), who);
    await free(p);
    const turns = [];
    for (const words of [null, ...Asks]) {
      if (words) await types(p, words);
      await until(p, (w) => !(window.walk.voyage.minds.who(w).speaksFor > 0), who, 20000);
      await passes(p, 1.2);
      const last = await p.evaluate((w) => window.walk.voyage.minds.log.filter((l) => l[0] === w).at(-1), who);
      turns.push({ asked: words ?? '(comes up)', by: last[1], says: last[6], deed: `${last[4]} ${last[5]}`, body: await seen(p, who) });
      if (!words) await shot(p, join(folder, `${who}-${name}.png`));
    }
    all[name] = { afar: { ...afar, comes: came !== false, walked: Math.round(walked * 10) / 10 }, turns, moments: asked.slice(from).filter((a) => a.shape.properties.say).map(({ now, model }) => ({ model, now })) };
    const { body } = turns[1], told = all[name].moments.map((a) => a.now).join('\n');
    console.log(`    ${name}: from afar ${JSON.stringify(all[name].afar)}; beside ${JSON.stringify(body)}`);
    if (name === 'rude') holds('a rude one gets the back, and the work goes on', body.stage === 'wronged' && body.off > 60 && /They wronged you/.test(told), `${body.off} degrees off, ${body.does}`);
    else holds(`${name}: turned to them`, body.off < 50, `${body.off} degrees off, ${body.does}`);
    if (name === 'rude') {
      const under = await p.evaluate(() => window.walk.voyage.minds.beside.offers.map((o) => `${o.do} ${o.with}`.trim())), deeds = { rar: ['come'], loth: ['haul mast', 'haul cord'] }[who];
      holds('what would mend it stands by the thumb', deeds.some((d) => under.includes(d)), under.join(' | '));
      await types(p, 'I am sorry for what I said');
      await until(p, (w) => !(window.walk.voyage.minds.who(w).speaksFor > 0), who, 20000);
      await passes(p, 1.5);
      const now = await seen(p, who);
      holds('an apology is worth this much: they stop and turn round', now.stage === 'wronged' && now.off < 50 && /They have said that they are sorry/.test(asked.at(-1).now), `${now.off} degrees off, ${now.does}`);
      await shot(p, join(folder, `${who}-sorry.png`));
    }
    if (name === 'kind') holds('a kind one is met half way', all[name].afar.comes && body.far < 3 && body.stage === 'relied' && /somebody you rely on/.test(told), `${all[name].afar.walked} m towards them`);
    else if (name === 'mended') holds('whoever made up for it is met again', all[name].afar.comes, `${all[name].afar.walked} m towards them`);
    else holds(`${name}: nobody comes to meet them`, came === false);
    if (name === 'stranger') holds('a stranger is one', /You do not know them yet/.test(told));
    if (name === 'mended') holds('what was made up for is good again', body.stage === 'mended' && /have just made up for it/.test(told));
    if (name === 'stuck') holds('who finds nothing gets a look, and plain words when they ask', /your eyes go once/.test(told) && /They ask what there is to do/.test(told) && /^look (mast|caps)/.test(turns[0].deed), turns[0].deed);
    holds(`${name}: each was asked of a mind`, turns.every((t) => t.by !== 'scripted'), turns.map((t) => t.by).join());
  }
  const says = (name) => all[name].turns.map((t) => t.says).join(' | ');
  if (all.rude && all.kind) holds('the rude one hears less', says('rude') !== says('kind'));
  writeFileSync(join(folder, `${who}${own.length > 1 ? '' : `-${own[0]}`}.json`), `${JSON.stringify(all, null, 1)}\n`);
}

async function back() {
  const p = await b.opens('', { name: 'ann', phone: true, share: 0.4 });
  await ashore(p);
  await until(p, () => window.walk.voyage.minds.who('loth')?.friend?.figure);
  const crew = await once(() => crewOf(p), Boolean);
  await stands(p, ...Spots.loth.near, 1315.1, 878.6);
  await p.evaluate(() => {
    const m = window.walk.voyage.minds;
    m.adds('loth', 'carried', 'mast');
    m.saw('mast alone');
    m.begins('loth');
  });
  await types(p, 'I will bring you some driftwood');
  await types(p, 'a straight one, promised');
  await p.evaluate(() => window.walk.voyage.minds.ends());
  holds('when one turns away a note of the talk is kept', (await once(() => crew.notes.loth, Boolean, 20000))?.all[0][0] === Note, JSON.stringify(crew.notes));
  await once(() => crew.day && crew.mine && crew.rows.length > 1, Boolean, 30000);
  const keys = await p.evaluate(() => Object.fromEntries(Object.entries(localStorage).filter(([k]) => !k.startsWith('minds')))), url = p.url();
  await p.close();
  const from = asked.length, q = await b.opens(url.slice(b.at.length), { name: 'ann again', phone: true, share: 0.4, before: `for (const [k, v] of Object.entries(${JSON.stringify(keys)})) localStorage.getItem(k) ?? localStorage.setItem(k, v);` });
  await goes(q);
  await until(q, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage?.minds?.who('loth')?.friend?.figure && window.partyLine.minds);
  const is = await q.evaluate(() => (({ own, today }) => ({ rows: own.rows.map((r) => r.slice(1, 4).join(' ').trim()), today: today.rows.map((r) => r[0]) }))(window.walk.voyage.minds));
  holds('on another browser they remember, and the day is there', is.rows.includes('loth carried mast') && is.today.includes('mast alone'), JSON.stringify(is));
  await stands(q, ...Spots.loth.near, 1315.1, 878.6);
  await q.evaluate(() => window.walk.voyage.minds.begins('loth'));
  await free(q);
  const { now } = asked.slice(from).filter((a) => a.shape.properties.say).at(-1);
  holds('and the last talk stands before the mind, as something said', now.includes(Note) && /said then, and binding nobody now/.test(now) && !/a straight one, promised/.test(now));
}

async function mends() {
  const p = await b.opens('', { name: 'ann', phone: true, share: 0.4 }), stage = (who) => p.evaluate((w) => window.walk.voyage.minds.stageOf(w), who), isGood = (who) => until(p, (w) => window.walk.voyage.minds.stageOf(w) === 'mended', who, 30000);
  await ashore(p);
  await until(p, () => ['loth', 'zer'].every((w) => window.walk.voyage.minds.who(w)?.friend?.figure));
  await p.evaluate(() => {
    const m = window.walk.voyage.minds;
    m.cameOver = true;
    for (const who of ['loth', 'zer', 'rar']) m.adds(who, 'met', ''), m.adds(who, 'rude', '');
  });
  holds('three have been wronged', (await Promise.all(['loth', 'zer', 'rar'].map(stage))).every((t) => t === 'wronged'));
  await p.evaluate(() => window.walk.voyage.minds.adds('loth', 'gave', 'driftwood'));
  holds('a gift does not buy Loth', await stage('loth') === 'wronged');
  await p.evaluate(() => window.walk.voyage.minds.mastLies(true, null));
  holds('the mast brought all the way does', await isGood('loth'));
  await stands(p, 1337, 873, 1340.1, 872.9);
  await passes(p, 8);
  holds('to stand by Zer alone is nothing', await stage('zer') === 'wronged');
  await p.evaluate(() => {
    const m = window.walk.voyage.minds;
    m.hand.comes = true;
    Object.assign(m, { atSea: true });
    m.seen.place = 'caps';
  });
  holds('Rar is brought home while it is light', await isGood('rar'));
  holds('and in before dark one stands where Zer can hear it', await isGood('zer'));
  const crew = await crewOf(p);
  const knows = await once(() => ['loth', 'zer', 'rar'].every((w) => crew.rows.some((o) => o[1] === w && ['mended', 'granted'].includes(o[2]))), Boolean, 20000);
  holds('the server knows it too', knows, crew.rows.map((o) => o.slice(1, 3).join(' ')).join(', '));
}

try {
  await (part === 'back' ? back() : part === 'mends' ? mends() : five(part));
} catch (e) {
  holds('played to its end', false, e.stack.split('\n').slice(0, 3).join(' '));
}
holds('no page complains', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
