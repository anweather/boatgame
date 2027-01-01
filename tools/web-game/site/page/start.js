// The web game's site round the walk (walk-page's main.js finds it as window.walkSite): the first screen with its one button, the common world everybody lands in (common.js), the worlds of one's own (worldlist.js) and the way back into one of them (comeback.js), the way in beside whoever sent the link, sending it on, who is here and how to leave, the phone's own ways (a locked screen, a call, sound, no zoom), the question at the end of the crossing, and what is told of a visit to whoever makes the game (told.js, went.js). The picture of the place comes in behind the first screen and waits for the tap.
import './files.js';
import { isDry, Stood } from './stood.js';
import { Edition, ofAnotherPage, besideWhom, cleaned, codeIn, freeWho, KeyOf, lineOf, linkTo, madeCode, membersOf, Places, whereOf, wordFor } from './party.js';
import { isFoul } from './foul.js';
import { asked, leaves as tellsOf, told } from './told.js';
import { stagesIn, Went } from './went.js';
import { clears } from './desk.js';
import { hand } from './screen.js';
import { fast, lacks, Lacks, measures } from './fast.js';
import * as worlds from './worldlist.js';
import { Menu } from './menu.js';
import { Says } from './says.js';
import { hourAt, lineOf as commonLine, roomyIn, sharesMorning, whoOf } from './common.js';

const $ = (id) => document.getElementById(id), root = document.documentElement, base = root.dataset.base, touch = matchMedia('(pointer: coarse)').matches, shown = (id, on) => $(id).classList.toggle('on', on), wait = (ms) => new Promise((r) => setTimeout(r, ms));
globalThis.oarStays = /[?&]oar=stays/.test(location.search);
const Unpeopled = /[?&]minds=0/.test(location.search);
const GrabsFirst = false, Polls = 10000, Lasts = 40000, Joins = 9000, Looks = 2600, Tries = 25000, HerSide = 25, Back = 2 * 3600e3, Leg = 20, AsksAfter = 45, TellsPoint = 6000, MastFor = 150, AtLast = 200, MindsFor = 240, AlikeFor = 15000, Apart = 0.7, Faces = [['Good', 'M10 24Q19 33 28 24'], ['So so', 'M11 26H27'], ['Not good', 'M10 28Q19 19 28 28']];
const one = { stood: new Stood(), code: codeIn(location.pathname), members: [], room: null, me: '', api: null, going: null, inside: false, opened: null, began: 0, village: 0, asked: false, aim: null, left: new Map(), sent: new Set(), asksOut: '', hears: false, went: null, again: null, picked: null, fresh: false, world: null, back: null, keeps: null, open: null, sure: null, common: null, lands: false, straight: false, ahead: 0, unseen: new Set(), waits: !!root.dataset.room && worlds.listed().length > 0 };
const { full, gone, refused: nowhere, shut, out } = Says, Ended = { full, gone, refused: nowhere, shut, out };
const isCommonCode = (code) => !!code && ((one.bound === code && !!window.partyLine?.world?.common) || !!worlds.isKept(code)?.common || !!one.common?.codes?.includes(code)), company = () => one.members.filter((m) => !one.unseen.has(m.peer)), friendOf = () => (one.lands && !one.straight ? null : besideWhom(company()));

function stored(store, name, value) {
  try {
    if (value === undefined) return store.getItem(name);
    if (value === null) store.removeItem(name);
    else store.setItem(name, value);
  } catch {}
  return null;
}

function outOf(code) {
  const all = (stored(localStorage, 'out') ?? '').split(' ').filter(Boolean);
  if (code && !all.includes(code)) stored(localStorage, 'out', [...all, code].slice(-20).join(' '));
  return all;
}

function isOver(why) {
  if (why === 'out' && one.code) worlds.forgets(one.code);
  Object.assign(one, { why, over: true, looked: true, code: null });
  history.replaceState(null, '', base);
}

const ownWord = stored(localStorage, 'word') ?? wordFor([]), named = () => cleaned(stored(localStorage, 'name')) || ownWord, askedName = () => stored(localStorage, 'name') !== null;

function takesName(text) {
  const name = cleaned(text) || (one.members.some((m) => m.name === ownWord) ? wordFor(one.members.map((m) => m.name)) : ownWord);
  stored(localStorage, 'name', name);
  one.room?.presence({ name }).catch(() => {});
}

function plain(line) {
  $('first-line').textContent = line;
  $('go').hidden = true;
  shown('first-name', false);
  shown('first-share', false);
}

function comes(src) {
  return new Promise((yes, no) => document.head.append(Object.assign(document.createElement('script'), { src, onload: yes, onerror: () => no(new Error('the room did not come')) })));
}

async function connects() {
  if (one.room) return true;
  if (!one.code || !root.dataset.room) return false;
  try {
    if (!window.claude?.use) {
      window.partyLine = { party: one.code, socket: `${location.protocol === 'https:' ? 'wss' : 'ws'}://${location.host}${base}room`, make: `${base}party` };
      one.bound = one.code;
      await comes(root.dataset.room);
      window.partyLine?.onState?.(lines);
      window.partyLine?.onDoor?.(() => one.inside && listed());
      window.partyLine?.onWanted?.(() => one.inside && listed());
      window.partyLine?.onUnkept?.(() => one.inside && news(Says.notSaved, 7000));
    }
    if (window.partyLine && window.partyLine.party === null) throw new Error('refused');
    one.room = await window.claude.use('room');
    if (!one.room) return false;
    const own = worlds.isKept(one.code);
    if (own) window.partyLine?.joinsCrew?.(own.key, Joins).then((w) => (worldCame(w), one.inside || aims()));
    one.room.onPeers(({ peers }) => hears(peers), (e) => refused(e));
    if (askedName()) await one.room.presence({ name: named(), v: Edition });
    if (one.api) window.walk.together.start();
    return true;
  } catch (e) {
    refused(e);
    return false;
  }
}

function worldCame(w) {
  one.world = w;
  if (Number.isSafeInteger(w?.now)) one.ahead = w.now - Date.now();
  document.body.classList.toggle('common', !!w?.common);
}

async function landsElsewhere() {
  const found = await worlds.asks(base, { common: true, not: one.code });
  if (found?.common?.codes.includes(one.code) && found.common.code !== one.code) return worlds.takes(found.common.code, null, Date.now(), true), goesElsewhere(found.common.code), true;
  return false;
}

function refused(e) {
  one.room = null;
  const why = Object.hasOwn(Ended, e?.message) ? e.message : null;
  one.full = why === 'full';
  one.looked = true;
  one.members = [];
  if (one.full && !one.inside) return void landsElsewhere().then((fine) => fine || (aims(), draws()));
  if (why === 'out' && one.code) {
    outOf(one.code);
    if (one.inside || one.going) return putAway();
  }
  if (one.inside) {
    if (why && !one.full) one.code = null;
    news(why === 'gone' ? Says.worldOver : Says.friendsLost);
    return draws();
  }
  if (why && !one.full) isOver(why);
  aims();
  draws();
}

function putAway() {
  if (one.isAway) return;
  one.isAway = true;
  tells();
  one.inside = false;
  stored(sessionStorage, 'was', null);
  location.reload();
}

function lines(state) {
  if (one.inside && state === 'away') one.awaySaid = setTimeout(() => news(Says.reconnecting), 2500);
  if (state !== 'in') return;
  clearTimeout(one.awaySaid);
  one.said = null;
}

function hears(peers) {
  const was = one.members;
  one.me = String(peers.find((p) => p.sameTab)?.peer ?? one.me);
  one.members = membersOf(peers, isFoul);
  one.heard ||= one.members.length > 0;
  if (one.inside) {
    for (const m of one.members) if (!was.some((o) => o.peer === m.peer)) {
      if (one.left.has(m.peer)) clearTimeout(one.left.get(m.peer));
      else if (!one.unseen.has(m.peer)) news(Says.joined(m.name));
      one.left.delete(m.peer);
    }
    for (const m of was) if (!one.members.some((o) => o.peer === m.peer)) one.left.set(m.peer, setTimeout(() => (one.left.delete(m.peer), one.sent.has(m.peer) || one.unseen.has(m.peer) || news(Says.left(m.name))), 8000));
  }
  if (!one.inside) aims();
  draws();
}

function draws() {
  counts();
  if (one.inside) return void listed();
  const { members, code } = one, saved = kept();
  if (one.going) return;
  if (one.waits) return void ($('go').hidden = true);
  drawsWorlds();
  if (one.lands) return drawsCommon();
  $('beside').hidden = true;
  if (one.picked) return;
  const joins = members.length > 0, line = one.full ? Ended.full : one.over ? Ended[one.why] : joins ? `${lineOf(members)}.` : !code || saved ? '' : one.heard || one.looked ? Says.noFriends : Says.looking;
  if ($('first-line').textContent !== line) $('first-line').textContent = line;
  $('go').hidden = !one.full && (!!code && !joins && !saved && !one.heard && !one.looked);
  $('go').textContent = one.full ? Says.again : joins ? Says.join : saved ? Says.goOn : Says.play;
  shown('first-name', joins && !askedName());
  $('first-been').hidden = !stored(localStorage, 'been') || $('go').hidden || one.full || !!saved || (joins && besideWhom(members).at !== 'beach');
}

function kept() {
  try {
    const s = JSON.parse(stored(sessionStorage, 'was') ?? 'null');
    return s && Date.now() - s.at < Back && s.code === one.code && Object.values(KeyOf).includes(s.key) ? s : null;
  } catch {
    return null;
  }
}

function drawsCommon() {
  const { common, picked } = one, { there } = common, mine = picked?.told?.mine, who = whoOf(there, isFoul), best = besideWhom(there.filter((t) => t.here?.place).map((t, i) => ({ peer: i, at: whereOf(t.here.place, t.here.on === 1) }))), line = commonLine(common, isFoul);
  if ($('first-line').textContent !== line) $('first-line').textContent = line;
  $('go').hidden = false;
  $('go').textContent = mine ? Says.goOn : Says.play;
  $('beside').hidden = !best || (!mine && best.at === 'beach');
  $('beside').textContent = best ? Says.joins(there.length > 1 ? Says.them : who.said, Places[best.at]) : '';
  $('picked').hidden = !mine;
  $('fresh').hidden = false;
  shown('first-name', !askedName());
  $('first-been').hidden = !stored(localStorage, 'been') || !!mine;
}

function wayOf() {
  if (one.fresh || one.straight) return null;
  const back = one.world && one.back?.wayBack(one.world);
  if (back) return back.on && one.members.some((m) => m.at === 'sea') ? { ...back, key: 'the-cay' } : back;
  const mine = !one.world && one.picked?.told?.mine;
  return mine && one.back?.isPlace(mine.place) ? { key: mine.on ? 'the-cay' : mine.place, on: !!mine.on, spot: null, guess: true } : null;
}

function aims(again = false) {
  if (!one.api || one.going || one.inside || one.waits) return;
  const way = wayOf();
  if (way) return aimsBack(way, again);
  const friend = friendOf(), saved = friend ? null : kept(), sea = friend?.at === 'sea' || saved?.on === true, key = friend ? KeyOf[friend.at] : (saved?.key ?? 'the-cay'), how = `${key} ${sea ? 'joins' : ''}`;
  if (!friend && one.code && !one.heard && !one.looked) return;
  if (one.aim?.how === how && !again) return;
  const spot = friend?.spot ?? saved?.spot;
  if (friend) one.api.chosen(freeWho(one.members, window.walk.state.who));
  aimsAt({ how, key, sea }, !sea && spot && key !== 'the-cay' ? nearTo(spot) : null, sea ? 'joins' : saved?.whole && key === 'the-cay' ? 'joins' : false);
}

function aimsAt(aim, near, skips) {
  one.aim = aim;
  aim.held = new Promise((r) => (aim.lets = r));
  shown('first-share', true);
  aim.done = one.api.enter(aim.key, near, skips, (share) => {
    share(1);
    aim.ready = true;
    shown('first-share', false);
    return aim.held;
  });
}

function aimsBack(way, again) {
  const { key, on, spot, guess } = way, skips = key === 'the-cay' && (on || (guess ? one.picked.told.whole !== false : one.back.isWhole(one.world))) ? 'joins' : false, how = `${key} ${skips} back`;
  if (one.aim?.how === how && !again) return void (one.aim.way = way);
  const near = !on && spot && key !== 'the-cay' ? nearTo(spot) : null, taken = one.world?.mine?.who ?? window.walk.state.who;
  one.api.chosen(freeWho(one.members, taken));
  aimsAt({ how, key, sea: on, way }, near, skips);
}

const nearTo = (spot) => ({ eye: [spot[0], spot[2]], up: spot[1], look: [spot[0] + Math.sin(spot[3]), spot[2] + Math.cos(spot[3])] });

const beside = ([x, y, z, yaw], spots = [[1.3, 0.5], [1.3, -0.5], [1, 1], [1, -1], [2, 0], [-1.6, 0.4], [0, 1.3], [0, -1.3]]) => {
  const { body, state } = window.walk;
  for (const [back, side] of spots) {
    const px = x - Math.sin(yaw) * back + Math.cos(yaw) * side, pz = z - Math.cos(yaw) * back - Math.sin(yaw) * side;
    body.set(px, y + 0.2, pz);
    const [, fy] = body.at;
    if (Math.abs(fy - y) > 0.5 || body.held(px, fy, pz).deep > 0.01) continue;
    Object.assign(state, { high: fy, yaw: Math.atan2(x - px, z - pz), pitch: -0.05, climb: null });
    return true;
  }
  return false;
};

const Rings = [1, 1.7, 2.4, 3.2].flatMap((far, k) => Array.from({ length: 8 }, (_, i) => [Math.sin(((i + k / 2) * Math.PI) / 4) * far, Math.cos(((i + k / 2) * Math.PI) / 4) * far]));

function standsApart(first = false) {
  const { body, state, voyage, key } = window.walk, now = performance.now();
  if (first) one.stands = { at: [...body.at], till: now + AlikeFor };
  const { stands: s } = one;
  if (!s) return;
  if (voyage?.on || now > s.till || Math.hypot(body.at[0] - s.at[0], body.at[2] - s.at[2]) > 0.3) return void (one.stands = null);
  const at = whereOf(key, null), there = one.members.filter((m) => m.at === at && m.spot), meets = (x, z, all = there) => all.some(({ spot }) => Math.hypot(spot[0] - x, spot[2] - z) < Apart), [x, y, z] = body.at;
  if (!meets(x, z, first ? there : there.filter((m) => String(m.peer) < one.me))) return;
  for (const [dx, dz] of Rings) {
    const fy = body.floor(x + dx, z + dz, y + 0.6);
    if (meets(x + dx, z + dz) || Math.abs(fy - y) > 0.4 || fy < body.water + 0.1 || body.held(x + dx, fy, z + dz).deep > 0.01) continue;
    body.set(x + dx, fy, z + dz);
    state.high = body.at[1];
    s.at = [...body.at];
    return;
  }
}

async function asksCommon() {
  const found = await worlds.asks(base, { common: true, not: outOf()[0] ?? '' });
  one.common = found?.common ?? null;
  return !!found;
}

async function asksServer() {
  const { hears, minds, worlds: keepsWorlds } = await asked(base);
  one.hears = hears;
  Object.assign(one, { keepsWorlds: keepsWorlds !== false, waits: false });
  $('first-minds').textContent = minds ? `${Says.ai} ${Says.aiSent}` : Says.computer;
}

async function goes() {
  if (one.going) return;
  if (one.full) return location.reload();
  if (one.asking && !one.code && !one.fresh && !one.common) await holdsOn();
  if (one.lands) one.picked = { ...worlds.takes(one.common.code, null, Date.now(), true), code: one.common.code };
  const { picked } = one;
  if ((picked && one.bound && one.bound !== picked.code) || (one.fresh && one.bound)) return goesElsewhere(picked?.code ?? '');
  if ($('first-name').classList.contains('on')) takesName($('name').value);
  document.activeElement?.blur?.();
  one.going = true;
  document.body.classList.add('going');
  one.again = kept()?.went ?? null;
  if (root.dataset.room) asksServer();
  wakeful();
  $('go').disabled = true;
  $('go').textContent = Says.loading;
  shown('first-share', true);
  if (picked && !(await opens(picked))) return;
  if (!one.code && root.dataset.room) await Promise.race([begins(), wait(1500)]);
  const enlists = one.code && !picked ? owns() : null;
  try {
    await one.main;
    if (picked && one.aim && (!one.aim.way || one.aim.way.guess !== undefined || one.straight)) {
      one.going = null;
      aims();
      one.going = true;
    }
    if (!one.aim) {
      one.looked = true;
      one.going = null;
      aims();
      one.going = true;
    }
    await enlists;
    if (one.world?.common) one.api.chosen(freeWho(one.members, one.world.mine?.who ?? window.walk.state.who));
    const { aim } = one, friend = friendOf(), saved = friend ? null : kept();
    aim.lets();
    if (!(await aim.done)) throw new Error($('trouble-said').textContent || Says.placeNotLoaded);
    one.inside = true;
    one.began = performance.now();
    window.walk.together.start();
    const now = friendOf(), sails = now?.at === 'sea' && aim.key === 'the-cay';
    if (one.world?.common && window.walk.voyage) window.walk.voyage.keptRafts = one.world.rafts.map((r) => r.id);
    one.keeps = one.back && window.partyLine?.keepsWorlds ? new one.back.Comeback(window.partyLine, one.stood) : null;
    if (aim.way && one.world && one.keeps) await comesBack(aim.way);
    else if ((aim.sea && friend) || sails) {
      const found = await Promise.race([window.walk.voyage.joins(), wait(Tries).then(() => null)]);
      one.straightAt = !!found;
      if (!found) news(one.world?.common ? Says.raftFull : Says.raftAway);
      else await wait(250);
    } else if (now && KeyOf[now.at] !== aim.key) return void (await travels(KeyOf[now.at], now), one.keeps?.begins(one.world), enters());
    else if (now?.spot && now.at !== 'beach') beside(now.spot);
    else if (saved) await carriesOn(saved);
    else if (one.short) await shortens(now?.spot);
    else if (!aim.way) standsApart(true);
    one.keeps?.begins(one.world);
    enters();
  } catch (e) {
    one.going = null;
    document.body.classList.remove('going');
    $('go').disabled = false;
    $('go').textContent = Says.again;
    $('first-line').textContent = navigator.onLine === false ? Says.offline : Says.failed;
    one.aim = null;
    console.error(e);
    one.main = loads();
  }
}

async function owns() {
  const { code } = one, own = worlds.takes(code, null, Date.now(), isCommonCode(code));
  if (!own) return void (one.crowded = true);
  const line = window.partyLine;
  if (line?.joinsCrew) worldCame(one.world ?? (await line.joinsCrew(own.key, 2500)));
  if (worlds.listed().length === 1) adopts(code);
}

async function holdsOn() {
  $('go').disabled = true;
  await Promise.race([one.asking, wait(8000)]);
  $('go').disabled = false;
}

function adopts(code) {
  const was = stored(localStorage, 'minds');
  if (was && !stored(localStorage, `minds ${code}`)) stored(localStorage, `minds ${code}`, was);
  stored(localStorage, 'minds', null);
}

async function opens({ code }) {
  one.code = code;
  history.replaceState(null, '', `${base}p/${code}`);
  await Promise.race([connects(), wait(Joins)]);
  const line = window.partyLine;
  for (const end = performance.now() + Joins; line && performance.now() < end && !one.world && !one.over && line.state !== 'in'; ) await wait(50);
  for (const end = performance.now() + 1500; line?.state === 'in' && performance.now() < end && !one.world; ) await wait(50);
  if (line?.state === 'in') await wait(250);
  one.looked = true;
  if (!one.over && worlds.isKept(code)) worlds.takes(code);
  if (!one.over && !one.full && line?.state === 'in') return true;
  if (one.full) return false;
  one.going = null;
  document.body.classList.remove('going');
  $('go').disabled = false;
  if (!one.over && !one.full) $('first-line').textContent = navigator.onLine === false ? Says.offline : Says.worldAway;
  else if (one.over) {
    $('first-line').textContent = Ended[one.why];
    Object.assign(one, { picked: null, world: null, over: false, why: null, lands: false, common: null });
    freshens();
  }
  $('go').textContent = Says.goOn;
  draws();
  return false;
}

function goesElsewhere(code) {
  stored(sessionStorage, 'goes', code || 'new');
  location.assign(code ? `${base}p/${code}` : base);
}

async function standsOn(spot, most = 10) {
  for (let i = 0; i < most; i++, await wait(100)) if (beside(spot, [[0, 0]])) return true;
  return false;
}

async function comesBack(way) {
  const how = await one.keeps.lays(way, one.world, one.members.length > 0), isOut = way.on && window.walk.voyage?.on === 'sea', isFull = isOut || how === 'full', dry = (how === 'late' || isFull) && one.back.isPlace(way.mine.dry?.[0]) ? way.mine.dry : null;
  if (dry) {
    if (dry[0] !== window.walk.key || isOut) await travels(dry[0], null, dry[1]);
    else beside(dry[1], [[0, 0]]);
    news(isFull ? Says.raftFullAshore : Says.ashoreAgain);
  } else if (how === 'full') news(Says.raftFull);
  else if (how === 'late') news(Says.raftAway);
  if (how === 'ashore' && way.spot && !(await standsOn(way.spot))) beside(way.spot);
  if (how === 'ashore' && way.spot) window.walk.state.yaw = way.spot[3];
  const other = !one.world?.common && one.members.find((m) => m.at !== whereOf(window.walk.key, window.walk.voyage?.on));
  if (other) setTimeout(() => news(Says.friendIs(other.name, other.at === 'sea' ? Says.onRaft : Places[other.at]), 7000), 1500);
}

async function shortens(spot) {
  for (let i = 0; i < 40 && !(window.walk.voyage?.morning && window.walk.voyage.pose); i++) await wait(50);
  const { voyage, state, body } = window.walk, { morning } = voyage;
  Object.assign(state, { wakes: null, rises: null, low: 1.6, waves: 0 });
  morning.up = true;
  if (spot && beside(spot)) return;
  morning.stood_();
  voyage.worker.postMessage({ noSquall: true });
  body.set(161.6, undefined, 186.6);
  Object.assign(state, { high: body.at[1], yaw: Math.atan2(voyage.pose.at[0] - 161.6, voyage.pose.at[2] - 186.6), pitch: -0.12 });
}

async function carriesOn(saved) {
  for (let i = 0; i < 40 && !window.walk.voyage?.pose; i++) await wait(50);
  const { voyage, state } = window.walk;
  state.waves = 0;
  if (saved.day > voyage?.day.gone) voyage.day.begins(saved.day);
  if (saved.key !== 'the-cay' || !saved.on) {
    if (saved.key === 'the-cay' && saved.dawn) voyage?.morning?.hears({ me: 0, dawn: [saved.dawn[0], saved.dawn[1], -1] });
    Object.assign(state, { wakes: null, rises: null });
    return void beside(saved.spot);
  }
  if (saved.dawn) voyage.morning.gone = saved.dawn[0];
  voyage.worker.postMessage({ ...([1, 2].includes(saved.leg) ? { leg: saved.leg } : {}), puts: saved.her, castOff: true });
  voyage.boards(voyage.pose.out([0, 0.02, -0.6]), [0, 0.02, -0.6]);
  voyage.climb = null;
}

function enters() {
  shown('bar', true);
  $('first').classList.add('gone');
  setTimeout(() => {
    $('first').hidden = $('picked').hidden = true;
    shown('first-name', false);
  }, 800);
  says();
  setInterval(says, 300);
  setInterval(tellsWorld, 1000);
  setTimeout(() => setInterval(watches, 500), 1000);
  draws();
}

function watches() {
  if (!one.hears || !one.inside) return;
  if (!one.went) {
    one.went = new Went({ phone: touch, kept: one.again });
    const frame = (now) => {
      requestAnimationFrame(frame);
      if (window.walk.state.walking && !document.hidden) one.went.frame(now);
      else one.went.rests();
    };
    requestAnimationFrame(frame);
  }
  if (window.walk.state.walking) one.went.sees(stagesIn(window.walk), one.members.length > 0);
}

function tells() {
  const message = one.went?.tells();
  if (message) tellsOf(message, base);
}

function away() {
  tells();
  keeps();
  tellsWorld(true);
}

async function begins() {
  try {
    one.code = await madeCode(base);
    history.replaceState(null, '', `${base}p/${one.code}`);
    await connects();
  } catch (e) {
    one.code = null;
    console.warn(e.message);
  }
}

function peopled() {
  const { voyage } = window.walk;
  if (one.peopled?.voyage === voyage) return;
  one.peopled?.gone();
  one.peopled = null;
  if (!voyage?.here || Unpeopled) return;
  if (one.Minds) one.peopled = voyage.minds = new one.Minds(voyage);
  else one.mindsCome ??= import('./minds.js').then((m) => (one.Minds = m.Minds)).catch(() => (one.mindsCome = null));
}

function looksDown() {
  const { key, voyage: v, body, state } = window.walk;
  if (!one.inside || !state.walking || !body || state.wakes) return;
  one.stood.sees({ place: key, on: v?.on ?? null, raft: v?.touched ? v.raft : 0, her: v?.row, local: v?.local, spot: !v?.on && isDry(body) ? [...body.at, state.yaw] : null });
}

function warnsOfRaft() {
  const { voyage: v, body } = window.walk, now = performance.now();
  if (!one.inside || !one.world?.common || !v?.frame || v.on || !body || now - (one.warnedAt ?? -1e9) < 45000) return;
  const takes = [...v.others].find(([, { said: s, at }]) => !s.own && s.on === 'raft' && s.works && s.her && (s.her[19] & 2) && now / 1000 - at < 4 && Math.hypot(...v.frame.here(s.her[1] / 1000, s.her[3] / 1000).map((n, i) => n - body.at[i * 2])) < HerSide);
  if (!takes) return;
  one.warnedAt = now;
  news(Says.raftLeaves(one.members.find((m) => m.peer === takes[0])?.name ?? Says.someone), 8000);
}

function says() {
  if (one.inside) peopled(), standsApart();
  looksDown();
  warnsOfRaft();
  if (!one.inside || !window.walk.state.walking || (performance.now() - one.saidAt < 1500 && one.saidOf === whereOf(window.walk.key, window.walk.voyage?.on))) return;
  const { walk } = window, { key, voyage, body, state } = walk, at = whereOf(key, voyage?.on), spot = voyage?.on ? voyage.feet() : body.at, place = [...spot.map((v) => Math.round(v * 100) / 100), Math.round(state.yaw * 100) / 100], told_ = JSON.stringify([at, place, state.who]);
  if (at !== 'beach') stored(localStorage, 'been', '1');
  if (key === 'home-village' && !voyage?.on) one.village ||= performance.now();
  if (told_ !== one.said) one.room?.presence({ name: named(), who: state.who, at, spot: place, v: Edition }).catch(() => {});
  Object.assign(one, { said: told_, saidAt: performance.now(), saidOf: at });
  asks();
  keeps();
}

function tellsWorld(now = false) {
  if (!one.inside) return;
  looksDown();
  one.keeps?.tells(named(), now);
  if (one.keeps && performance.now() - one.began > Lasts) worlds.lasts(one.code);
}

function keeps() {
  const { key, voyage, body, state } = window.walk;
  if (!one.inside || !state.walking || !body) return;
  const row = voyage?.row, is = one.stood.is, on = is?.on === 1, { morning } = voyage ?? {};
  stored(sessionStorage, 'was', JSON.stringify({ at: Date.now(), code: one.code, key: on ? 'the-cay' : (is?.place ?? key), on, spot: on || !is ? [...body.at, state.yaw] : is.spot, went: one.went?.kept() ?? one.again, whole: morning ? morning.whole : true, dawn: morning?.quiet ? morning.tells() : null, day: voyage && !state.hourTurn ? Math.round(voyage.day.gone) : null, her: row ? [row[0], row[2], (Math.atan2(2 * (row[3] * row[5] + row[4] * row[6]), 1 - 2 * (row[3] ** 2 + row[4] ** 2)) * 180) / Math.PI] : null, leg: voyage?.word?.[Leg] ?? 0 }));
}

function opensMore() {
  one.wide = true;
  drawsMore();
}

function drawsMore() {
  $('first-more').hidden = !one.wide;
  $('more').textContent = one.wide ? Says.less : worlds.ownOf().length ? Says.moreWorlds : Says.more;
  $('more').setAttribute('aria-expanded', String(!!one.wide));
}

function counts() {
  const n = one.members.length + 1;
  $('people').hidden = n < 2;
  $('people').setAttribute('aria-label', `${Says.whoIsHere}: ${n}`);
  if (one.menu?.on) one.menu.says();
  $('people').innerHTML = `<svg viewBox="0 0 24 24"><circle cx="12" cy="8" r="4"/><path d="M4 21C4 15 8 14 12 14S20 15 20 21"/></svg><b></b>`;
  $('people').lastChild.textContent = n;
}

function listed() {
  if (one.world?.common) return listedOfAll();
  const { walk } = window, own = { peer: one.me, name: Says.you(named()), who: walk.state.who, at: whereOf(walk.key, walk.voyage?.on) }, list = $('party-list'), marks = one.marks, line = window.partyLine, makes = !!one.room && !!line?.makes, shut = !!one.room && !!line?.shut;
  const away = one.room ? worlds.awayOf(worlds.isKept(one.code), [named(), ...one.members.map((m) => m.name)], isFoul) : '', drawn = JSON.stringify([own, one.members.map(({ peer, name, who, at }) => [peer, name, who, at]), walk.key, walk.voyage?.on, !!one.room, makes, shut, one.asksOut, away]);
  if (drawn === one.drawn) return;
  one.drawn = drawn;
  const world = one.room && worlds.isKept(one.code);
  $('world-name').hidden = $('phone').hidden = !world || !line?.keepsWorlds;
  if (world) $('world-name').textContent = worlds.nameOf(world, isFoul);
  $('door').hidden = !makes;
  $('door').textContent = shut ? Says.linkOn : Says.linkOff;
  $('bring').hidden = shut && !makes;
  list.replaceChildren(...[own, ...one.members].map((m) => {
    const li = document.createElement('li'), dot = document.createElement('i'), said = document.createElement('span'), where = document.createElement('em');
    dot.style.setProperty('--mark', marks[m.who]);
    said.textContent = m.name;
    where.textContent = Places[m.at];
    said.append(where);
    li.append(dot, said);
    if (m !== own && KeyOf[m.at] !== walk.key && !(m.at === 'sea' && walk.voyage?.on)) li.append(Object.assign(document.createElement('button'), { className: 'joins', textContent: Says.joinThem, ariaLabel: `${Says.joinThem} ${m.name}`, onclick: () => follows(m) }));
    if (m !== own && makes) li.append(Object.assign(document.createElement('button'), { className: 'puts-out', textContent: one.asksOut === m.peer ? Says.removes : Says.putOut, onclick: () => putsOut(m) }));
    return li;
  }));
  $('party-line').textContent = !root.dataset.room || !one.room ? Says.alone : one.members.some((m) => m.peer === one.asksOut) ? Says.putOutSure(one.members.find((m) => m.peer === one.asksOut).name) : shut ? Says.linkIsOff : away || (one.members.length ? '' : Says.noFriends);
  const row = $('places-row'), at = walk.key, to = at === 'the-cay' || walk.voyage?.on ? [] : ['home-village', 'near-village'].filter((k) => k !== at);
  row.replaceChildren(...to.map((k) => Object.assign(document.createElement('button'), { textContent: k === 'near-village' ? Says.sailOn : Says.sailHome, onclick: () => travels(k) })));
}

function listedOfAll() {
  const { walk } = window, line = window.partyLine, wanted = new Map((line?.wanted ?? []).map(([p, ...w]) => [p, w])), own = { peer: one.me, name: Says.you(named()), who: walk.state.who, at: whereOf(walk.key, walk.voyage?.on) }, drawn = JSON.stringify([own, one.members.map(({ peer, name, who, at }) => [peer, name, who, at]), walk.key, walk.voyage?.on, !!one.room, one.asksOut, [...one.unseen], [...wanted]]), make = (tag, more) => Object.assign(document.createElement(tag), more);
  if (drawn === one.drawn) return;
  one.drawn = drawn;
  $('world-name').hidden = $('phone').hidden = !one.room;
  $('world-name').textContent = Says.sharedWorld;
  $('door').hidden = true;
  $('bring').hidden = false;
  $('party-list').replaceChildren(...[own, ...one.members].map((m) => {
    const li = make('li', {}), dot = make('i', {}), said = make('span', { textContent: m.name }), hides = one.unseen.has(m.peer), [by = 0, of = 2, mine = 0] = wanted.get(m.peer) ?? [], where = make('em', { textContent: [Places[m.at], hides ? Says.hidden : '', by ? Says.votes(by, of) : ''].filter(Boolean).join(', ') });
    dot.style.setProperty('--mark', one.marks[m.who]);
    said.append(where);
    li.append(dot, said);
    li.classList.toggle('unseen', hides);
    if (m === own) return li;
    if (!hides && KeyOf[m.at] !== walk.key && !(m.at === 'sea' && walk.voyage?.on)) li.append(make('button', { className: 'joins', textContent: Says.joinThem, ariaLabel: `${Says.joinThem} ${m.name}`, onclick: () => follows(m) }));
    li.append(make('button', { className: 'more', textContent: '\u22ef', ariaLabel: Says.playerMenu(m.name), ariaExpanded: String(one.asksOut === m.peer), onclick: () => ((one.asksOut = one.asksOut === m.peer ? '' : m.peer), listed()) }));
    if (one.asksOut !== m.peer) return li;
    li.classList.add('sure');
    li.append(make('button', { textContent: hides ? Says.shows : Says.hides, onclick: () => hidesFrom(m) }), ...(mine ? [] : [make('button', { textContent: Says.voteOut, onclick: () => wantsOut(m) })]), make('p', { textContent: mine ? Says.voted : Says.voteRule(of) }));
    return li;
  }));
  $('party-line').textContent = !one.room ? Says.alone : one.members.length ? '' : Says.noOne;
  const row = $('places-row'), at = walk.key, to = at === 'the-cay' || walk.voyage?.on ? [] : ['home-village', 'near-village'].filter((k) => k !== at);
  row.replaceChildren(...to.map((k) => make('button', { textContent: k === 'near-village' ? Says.sailOn : Says.sailHome, onclick: () => travels(k) })));
}

function hidesFrom(m) {
  if (!one.unseen.delete(m.peer)) one.unseen.add(m.peer);
  window.walk.together.unseen = one.unseen;
  if (one.unseen.has(m.peer)) window.walk.together.friends.delete(m.peer);
  one.asksOut = '';
  listed();
}

function wantsOut(m) {
  one.asksOut = '';
  if (performance.now() - one.began < 120e3) news(Says.voteEarly);
  else news(window.partyLine.wantsOut(m.peer) ? Says.voteSent((window.partyLine.wanted ?? []).find(([p]) => p === m.peer)?.[2] ?? 2) : Says.lostTry);
  listed();
}

function putsOut(m) {
  if (one.asksOut !== m.peer) one.asksOut = m.peer;
  else {
    one.asksOut = '';
    if (!window.partyLine.putsOut(m.peer)) news(Says.lostTry);
    else {
      one.sent.add(m.peer);
      news(Says.putOutDone(m.name));
    }
  }
  listed();
}

async function travels(key, friend = null, stood = null) {
  const { api } = one, { walk } = window, sea = friend?.at === 'sea', spot = friend?.spot ?? stood;
  await one.menu.shuts();
  $('first').hidden = false;
  $('go').hidden = true;
  $('first-line').textContent = friend ? Says.goingTo(friend.name) : stood ? Says.loading : Says.farOff;
  $('first').classList.remove('gone');
  walk.state.walking = false;
  api.leaves();
  api.ends();
  const fine = await api.enter(key, spot && !sea && key !== 'the-cay' ? { eye: [spot[0], spot[2]], up: spot[1], look: [spot[0] + Math.sin(spot[3]), spot[2] + Math.cos(spot[3])] } : null, sea ? 'joins' : false);
  if (fine && sea) await Promise.race([walk.voyage.joins(), wait(Tries)]);
  else if (fine && stood) beside(stood, [[0, 0]]);
  else if (fine && spot) beside(one.members.find((m) => m.peer === friend.peer)?.spot ?? spot);
  if (!fine) return;
  if (one.world?.common && walk.voyage) walk.voyage.keptRafts = one.world.rafts.map((r) => r.id);
  shown('bar', true);
  $('first').classList.add('gone');
  setTimeout(() => ($('first').hidden = true), 800);
  says();
  draws();
}

const follows = (m) => travels(KeyOf[m.at], m);

function comparesPages() {
  const { voyage: v } = window.walk, other = ofAnotherPage(company(), { common: !!one.world?.common, sails: (peer) => v?.on === 'raft' && v.others.get(peer)?.said.on === 'raft' && v.others.get(peer).said.raft === v.raft }), key = other ? `${other.renews} ${other.line}` : '';
  $('page-line').textContent = other?.line ?? '';
  $('renew').hidden = !other?.renews;
  if (!other || one.compared === key || document.getElementById('news').classList.contains('on') || window.walk.voyage?.minds?.meets) return;
  one.compared = key;
  news(`${other.line}${other.renews ? ` ${Says.renewHow}` : ''}`, 12000);
}

function news(text, ms = 4000) {
  $('news').textContent = text;
  shown('news', true);
  clearTimeout(one.newsing);
  one.newsing = setTimeout(() => shown('news', false), ms);
}

async function sends() {
  await one.menu.shuts();
  if (!one.code || !one.room) {
    await begins();
    if (!one.code || !one.room) return news(Says.inviteFailed);
  }
  if (window.partyLine?.shut && window.partyLine.makes) window.partyLine.shuts(false);
  $('naming-name').value = '';
  $('naming-link').textContent = '';
  if (askedName()) return void shares();
  shown('naming', true);
  if (!touch) $('naming-name').focus();
}

async function shares() {
  const url = linkTo(location.origin, base, one.code);
  try {
    if (touch && navigator.share) {
      await navigator.share({ title: Says.title, text: Says.inviteText, url });
      news(Says.inviteSent);
      return void shown('naming', false);
    }
  } catch (e) {
    if (e.name === 'AbortError') return void shown('naming', false);
  }
  try {
    await navigator.clipboard.writeText(url);
    shown('naming', false);
    news(Says.inviteCopied);
  } catch {
    $('naming-link').textContent = url;
    shown('naming', true);
  }
}

function leaves() {
  tellsWorld(true);
  stored(sessionStorage, 'was', null);
  one.inside = false;
  one.api.leaves();
  one.room?.leave?.()?.catch?.(() => {});
  location.assign(base);
}

function asks(now = false) {
  if (!now && (one.asked || !one.village || window.walk.key !== 'home-village' || window.walk.voyage?.on)) return;
  const mast = window.walk.voyage?.mast, since = (performance.now() - one.village) / 1000;
  if (!now && mast && ((since < AtLast ? mast.busy : mast.held) || (!mast.done && since < MastFor))) return;
  if (!now && performance.now() - one.village < AsksAfter * 1000 && !window.walk.voyage?.morning?.done) return;
  if (!now && window.walk.voyage?.minds && (window.walk.voyage.minds.busy || since < MindsFor)) return;
  if (!now && window.walk.voyage?.handsFull) return;
  if (!now && (stored(sessionStorage, 'asked') || one.menu.on || $('naming').classList.contains('on'))) return;
  one.asked = true;
  $('ask-title').textContent = now ? Says.feedback : Says.askTitle;
  $('ask-words').placeholder = now ? Says.feedbackHow : '';
  if (!now) one.went?.reaches('asked');
  stored(sessionStorage, 'asked', '1');
  $('ask-note').textContent = one.hears ? Says.askGoes : Says.askStays;
  $('ask-send').textContent = one.hears ? Says.send : Says.save;
  one.menu.shuts();
  shown('ask', true);
}

function lists() {
  for (const [name, way] of Faces) {
    const b = Object.assign(document.createElement('button'), { type: 'button', innerHTML: `<svg viewBox="0 0 38 38"><circle cx="19" cy="19" r="16"/><path d="M13 14V16M25 14V16"/><path d="${way}"/></svg>` });
    b.dataset.face = name;
    b.setAttribute('aria-label', Says.faces[name]);
    b.setAttribute('aria-pressed', 'false');
    b.addEventListener('click', () => [...$('faces').children].forEach((o) => o.setAttribute('aria-pressed', String(o === b))));
    $('faces').append(b);
  }
  $('ask').addEventListener('submit', async (e) => {
    e.preventDefault();
    const face = [...$('faces').children].find((b) => b.getAttribute('aria-pressed') === 'true')?.dataset.face ?? null, words = $('ask-words').value.trim(), { hears, went } = one;
    if (face || words) {
      $('ask-send').disabled = true;
      const kept = await told({ face, words, where: whereOf(window.walk.key, window.walk.voyage?.on), after: went?.at, minutes: went?.minutes ?? Math.floor((performance.now() - one.began) / 60000), people: one.members.length + 1, phone: touch, version: root.dataset.version }, hears ? base : null);
      $('ask-send').disabled = false;
      if (!kept && hears) return void ($('ask-note').textContent = Says.sendFailed);
      news(hears ? Says.sent : kept ? Says.kept : Says.notKept);
    }
    $('ask-words').value = '';
    for (const b of $('faces').children) b.setAttribute('aria-pressed', 'false');
    document.activeElement?.blur?.();
    shown('ask', false);
  });
  $('ask-later').addEventListener('click', () => shown('ask', false));
  $('say').addEventListener('click', () => asks(true));
}

function lefts(on) {
  hand.left = $('left-hand').checked = on;
  document.body.classList.toggle('lefty', on);
}

function drags(other) {
  $('drag-other').checked = other;
  hand.grabs = other !== GrabsFirst;
}

function teaches() {
  const { walk } = window, { voyage: v, state, together } = walk, now = performance.now();
  if (one.pointTaught || !v?.looks || !state.walking) return;
  if (v.pointed || v.pointsTaught) return void (one.pointTaught = true);
  const near = [...together.friends.values()].some((f) => f.at && (!f.said?.own || v.minds?.hand?.comes)), quiet = !$('hint').classList.contains('on') && !v.climb && !state.wakes && !state.rises && !v.morning?.warned && (!v.morning || v.morning.whole) && !v.minds?.busy && !v.minds?.meets;
  if (!near || !quiet) return void (one.pointFrom = now);
  if (now - (one.pointFrom ??= now) < TellsPoint) return;
  one.pointTaught = true;
  one.api.hints(Says.hints.points(touch), 7);
}

const sounds = [];
function hearsAgain() {
  if (!one.menu?.quiet) for (const s of sounds) if (s.state !== 'running' && s.state !== 'closed' && !document.hidden) s.resume().catch(() => {});
}

function stills() {
  for (const s of sounds) if (s.state === 'running') s.suspend().catch(() => {});
}

async function wakeful() {
  if (document.hidden || !navigator.wakeLock || (one.lock && !one.lock.released)) return;
  one.lock = await navigator.wakeLock.request('screen').catch(() => null);
}

function phoned() {
  for (const name of ['AudioContext', 'webkitAudioContext']) {
    const Real = window[name];
    if (Real) window[name] = class extends Real {
      constructor(...a) {
        super(...a);
        sounds.push(this);
        if (one.menu?.quiet) this.suspend().catch(() => {});
      }

      resume() {
        return one.menu?.quiet ? Promise.resolve() : super.resume();
      }
    };
  }
  for (const e of ['gesturestart', 'gesturechange', 'dblclick']) document.addEventListener(e, (v) => v.preventDefault(), { passive: false });
  document.addEventListener('touchmove', (e) => (e.touches.length > 1 || !e.target.closest('#first-in, #panel, #ask, textarea, input')) && e.cancelable && e.preventDefault(), { passive: false });
  for (const e of ['pointerup', 'touchend', 'keydown']) addEventListener(e, () => {
    hearsAgain();
    if (one.going) wakeful();
  }, true);
  document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
      away();
      stills();
      window.walk?.state.keys.clear();
      return;
    }
    hearsAgain();
    if (one.going) wakeful();
  });
  addEventListener('pagehide', away);
}

async function loads() {
  const { Who } = await import('./friends.js');
  one.back ??= await import('./comeback.js');
  const { Nearby } = await import('./nearby.js');
  one.near ??= new Nearby({ inside: () => one.inside, waves: () => $('wave').click(), sits: () => $('sit').click(), looksAt: (f) => window.walk.voyage?.shownAt?.([f.at[0], (f.figure?.head?.[1] ?? f.at[1] + 1.6) + 0.55, f.at[2]]) });
  one.marks = Who.map((w) => w.mark);
  if (one.api) return void aims(true);
  const ready = new Promise((r) => (one.opened = r));
  await import('./main.js');
  await ready;
}

window.walkSite = {
  roomyIn,
  sharesMorning,
  get isCommon() {
    return !!one.world?.common;
  },
  hour(voyage) {
    const m = voyage?.morning;
    return !one.world?.common || (m?.light && !m.done && !one.straightAt) ? null : hourAt(Date.now() + one.ahead);
  },
  begins(api) {
    one.api = api;
    if (fast) return void one.opened();
    if (one.room) window.walk.together.start();
    aims();
    one.opened();
  },
  company() {
    if (!one.inside) return;
    const { together, marks } = window.walk;
    for (const [peer, f] of together.friends) {
      const m = one.members.find((o) => o.peer === peer), e = marks?.all.get(f);
      f.called = m?.name;
      if (e && m) e.dataset.name = m.name;
      if (m) f.name = m.name;
    }
  },
};

const linesFor = (w) => worlds.linesOf(w, { isFoul });

function toldOf(w) {
  const told = Object.assign(document.createElement('div'), { className: 'told' }), { here, who, when, mine } = linesFor(w), put = (tag, text, name = '') => text && told.append(Object.assign(document.createElement(tag), { textContent: text, className: name }));
  put('strong', worlds.nameOf(w, isFoul));
  if (!w.common) {
    put('span', here, 'now');
    put('span', who);
    put('span', when);
  }
  put('span', mine);
  return told;
}

const signed = (w) => Object.assign(document.createElement('div'), { className: 'sign', innerHTML: worlds.signOf(w) });

function moreOf(w) {
  return Object.assign(document.createElement('button'), { type: 'button', className: 'more', textContent: '\u22ef', ariaLabel: Says.worldMenu(worlds.nameOf(w, isFoul)), ariaExpanded: String(one.open === w.code), onclick: () => {
    Object.assign(one, { open: one.open === w.code ? null : w.code, sure: null });
    drawsWorlds();
  } });
}

function doesOf(w) {
  const does = Object.assign(document.createElement('div'), { className: 'does' }), put = (text, onclick) => does.append(Object.assign(document.createElement('button'), { type: 'button', textContent: text, onclick })), others = (w.told?.crew.length ?? 0) + (w.told?.more ?? 0) > 0;
  if (one.sure === w.code) does.append(Object.assign(document.createElement('p'), { textContent: w.gone ? Says.worldGone : others ? Says.removeSure : Says.deleteSure }));
  if (one.sure !== w.code && !w.gone) {
    put(Says.otherDevice, () => lendsWord(w));
    put(Says.rename, () => {
      one.calls = w;
      $('called-name').value = worlds.nameOf(w, isFoul);
      shown('called', true);
      $('called-name').focus();
      $('called-name').select();
    });
  }
  put(one.sure === w.code ? (others || w.gone ? Says.removes : Says.deletes) : others || w.gone ? Says.removeFromList : Says.deleteWorld, async () => {
    if (one.sure !== w.code) return (one.sure = w.code), drawsWorlds();
    if (w.gone) worlds.forgets(w.code);
    else if (!(await worlds.takesOff(base, w))) return void ($('first-line').textContent = Says.failedSoon);
    Object.assign(one, { sure: null, open: null });
    if (one.picked?.code === w.code) location.assign(base);
    else drawsWorlds();
  });
  if (one.sure === w.code) put(Says.cancel, () => ((one.sure = null), drawsWorlds()));
  return does;
}

const goesOnIn = (last) => one.keepsWorlds && !!last && !last.common && !last.gone;

function withCommon(all) {
  const { common } = one;
  return !common || one.code || one.fresh || all.some((w) => common.codes.includes(w.code)) ? all : [...all, { code: common.code, common: true }];
}

function picks() {
  const all = worlds.listed(), own = one.code && all.find((w) => w.code === one.code);
  one.lands = !!one.common && !one.code && !one.fresh && !!root.dataset.room && !goesOnIn(all[0]);
  if (one.lands) return { all: all.filter((w) => !w.common), picked: all.find((w) => w.code === one.common.code) ?? null };
  if (!root.dataset.room || one.fresh || !one.keepsWorlds || (one.code && !own)) return { all, picked: null };
  const last = goesOnIn(all[0]) && !one.code ? all[0] : null;
  return { all: last ? withCommon(all) : all, picked: own || last || all.find((w) => w.code === one.picked?.code) || all.find((w) => !w.gone) || all[0] || null };
}

function drawsWorlds() {
  const { all, picked } = picks(), rest = picked ? all.filter((w) => w !== picked) : [], key = JSON.stringify([all, one.lands, picked?.code, one.open, one.sure, one.full, one.over, all.map(linesFor)]);
  if (key === one.drawnWorlds) return;
  one.drawnWorlds = key;
  drawsMore();
  const moved = one.picked?.code !== picked?.code;
  one.picked = picked;
  document.body.classList.toggle('kept', !!picked && !one.lands);
  document.body.classList.toggle('lands', one.lands);
  for (const id of ['picked', 'fresh', 'worlds', 'worlds-note']) $(id).hidden = !picked;
  if (!picked && !(one.lands && all.length)) return;
  $('worlds-note').hidden = !!stored(localStorage, 'worlds said') && !one.saysNote;
  if (!$('worlds-note').hidden) (one.saysNote = true), stored(localStorage, 'worlds said', '1');
  if (one.lands && !picked) return void moreThanCommon(all, moved);
  $('picked').replaceChildren(signed(picked), toldOf(picked), ...(picked.common ? [] : [moreOf(picked)]), ...(one.open === picked.code ? [doesOf(picked)] : []));
  drawsRest(rest);
  $('go').hidden = !!picked.gone;
  $('go').textContent = one.full ? Says.again : Says.goOn;
  if ($('first-line').textContent === Says.looking) $('first-line').textContent = '';
  $('first-been').hidden = true;
  shown('first-name', false);
  if (moved) aims();
}

function moreThanCommon(rest, moved) {
  $('worlds').hidden = $('fresh').hidden = false;
  drawsRest(rest);
  if (moved) aims();
}

function drawsRest(rest) {
  $('worlds').replaceChildren(...rest.map((w) => {
    const li = document.createElement('li'), opens = Object.assign(document.createElement('button'), { type: 'button', className: 'opens', disabled: !!w.gone, onclick: () => (Object.assign(one, { picked: w, lands: !!w.common && !worlds.isKept(w.code) }), goes()) });
    opens.append(signed(w), toldOf(w), ...(w.gone ? [] : [Object.assign(document.createElement('em'), { textContent: Says.goOn })]));
    li.append(opens, ...(w.common && !worlds.isKept(w.code) ? [] : [moreOf(w)]), ...(one.open === w.code ? [doesOf(w)] : []));
    return li;
  }));
}

async function freshens() {
  if (!one.keepsWorlds || one.inside || one.going || document.hidden) return;
  const { common } = one, plainly = !one.code && !one.fresh;
  if (plainly ? await asksCommon() : await worlds.asks(base)) draws();
  if (plainly && !one.going && !!common !== !!one.common) aims(true);
}

async function lendsWord(w) {
  const lent = await worlds.lends(base, w);
  await one.menu.shuts();
  one.lent = lent ? `${location.origin}${base}#${lent.word}` : null;
  $('lent-said').textContent = lent ? Says.otherDeviceHow(lent.minutes) : Says.failedSoon;
  $('lent-word').textContent = lent ? worlds.spelt(lent.word) : '';
  $('lent-link').textContent = lent ? `${location.host}${base}#${lent.word}` : '';
  $('lent-send').hidden = $('lent-yours').hidden = !lent;
  shown('lent', true);
}

async function bringsWorld(word) {
  history.replaceState(null, '', base);
  one.code = null;
  const { one: w, why } = await worlds.brings(base, word);
  one.brought = w ? '' : why === 'full' ? Says.tooMany : Says.codeExpired;
  if (w) await worlds.asks(base);
  draws();
  if (one.brought) $('first-line').textContent = one.brought;
  if (why === 'full') opensMore();
}

function begun() {
  const goesTo = stored(sessionStorage, 'goes');
  stored(sessionStorage, 'goes', null);
  if (goesTo === 'new') return startsFresh();
  if (goesTo && goesTo === one.code) goes();
}

function startsFresh() {
  if (worlds.ownOf().length >= worlds.Most) return void (($('first-line').textContent = Says.tooMany), opensMore());
  if (one.bound) return goesElsewhere('');
  Object.assign(one, { fresh: true, lands: false, common: null, picked: null, code: null, world: null });
  for (const k of ['the-cay', 'home-village', 'cap-landing', 'cone-landing', 'salt-quarter']) stored(localStorage, `birds ${k}`, null);
  history.replaceState(null, '', base);
  drawsWorlds();
  aims();
  goes();
}

stored(localStorage, 'word', ownWord);
phoned();
lists();
counts();
$('name').placeholder = $('naming-name').placeholder = ownWord;
$('go').addEventListener('click', goes);
$('beside').addEventListener('click', () => {
  one.straight = true;
  goes();
});
$('name').addEventListener('keydown', (e) => e.key === 'Enter' && goes());
one.menu = new Menu({ touch, now: () => ({ inside: one.inside, others: one.members.length, key: window.walk?.key, atSea: window.walk?.voyage?.on, saved: !!(one.keeps && one.room && worlds.isKept(one.code)) }), quiets: (on) => (on ? stills() : hearsAgain()), opening: () => {
  one.asksOut = '';
  listed();
  if (one.keeps) worlds.asks(base).then(() => one.inside && listed());
} });
$('view').addEventListener('pointerdown', () => shown('naming', false));
$('more').addEventListener('click', () => {
  one.wide = !one.wide;
  drawsMore();
  if (one.wide) $('first-more').scrollIntoView({ block: 'end', behavior: 'smooth' });
});
$('bring').addEventListener('click', sends);
$('naming').addEventListener('submit', (e) => {
  e.preventDefault();
  takesName($('naming-name').value);
  document.activeElement?.blur?.();
  shares();
});
$('naming-shut').addEventListener('click', () => shown('naming', false));
$('leave').addEventListener('click', leaves);
$('fresh').addEventListener('click', startsFresh);
$('phone').addEventListener('click', () => lendsWord(worlds.isKept(one.code)));
$('lent-shut').addEventListener('click', () => shown('lent', false));
$('called-shut').addEventListener('click', () => shown('called', false));
$('lent').addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    if (touch && navigator.share) await navigator.share({ title: Says.otherDeviceTitle, url: one.lent });
    else {
      await navigator.clipboard.writeText(one.lent);
      $('lent-said').textContent = Says.otherDeviceCopied;
    }
  } catch {}
});
$('called').addEventListener('submit', async (e) => {
  e.preventDefault();
  shown('called', false);
  if (!(await worlds.calls(base, one.calls, $('called-name').value))) $('first-line').textContent = Says.failedSoon;
  freshens();
});
$('door').addEventListener('click', () => window.partyLine.shuts(!window.partyLine.shut) || news(Says.lostTry));
setInterval(() => window.walkSite.company(), 500);
setInterval(() => {
  if (!one.inside) return;
  clears();
  teaches();
  if (one.said) comparesPages();
}, 100);
$('renew').addEventListener('click', () => (keeps(), stored(sessionStorage, 'goes', one.code), location.reload()));
lefts(stored(localStorage, 'left hand') === '1');
drags(stored(localStorage, 'drag other') === '1');
$('drag-other').addEventListener('change', (e) => {
  stored(localStorage, 'drag other', e.target.checked ? '1' : '0');
  drags(e.target.checked);
  e.target.blur();
});
$('left-hand').addEventListener('change', (e) => {
  stored(localStorage, 'left hand', e.target.checked ? '1' : '0');
  lefts(e.target.checked);
  e.target.blur();
});
if (one.code && outOf().includes(one.code)) isOver('out');
$('first-been').addEventListener('click', (e) => {
  e.preventDefault();
  one.short = true;
  goes();
});
$('first-fast').addEventListener('click', (e) => {
  e.preventDefault();
  history.replaceState(null, '', `${base}#speed`);
  location.reload();
});
if (lacks()) plain(Lacks);
else if (fast) {
  document.body.classList.add('fast');
  plain(Says.speedRuns);
  loads().then(() => measures(one.api, () => location.assign(base))).catch((e) => {
    console.error(e);
    plain(Says.speedFailed);
  });
  addEventListener('hashchange', () => location.reload());
} else {
  addEventListener('hashchange', () => (location.hash === '#speed' || worlds.wordIn(location.hash)) && location.reload());
  const word = worlds.wordIn(location.hash);
  one.main = loads();
  if (root.dataset.room) one.asking = asksServer().then(() => (draws(), aims(), word ? bringsWorld(word) : freshens())).then(begun);
  setInterval(freshens, Polls);
  one.main.catch((e) => {
    console.error(e);
    plain(Says.notLoaded);
  });
  draws();
  if (one.code) {
    connects().finally(() => aims());
    setTimeout(() => {
      one.looked = true;
      aims();
      draws();
    }, Looks);
  }
}
