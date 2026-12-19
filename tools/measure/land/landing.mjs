#!/usr/bin/env node
// The first landing checked in play (B39): a game begun at the start, the raft laid on the first crossing's line short of the village, sailed at the dock in the starting wind until the gust takes its mast. save saves between the mast breaking and landing, goes to the open sea's skip point and loads; own and moored (B184, B215, B255: the berth's rafts) one's own raft saved and loaded, tied (B226) one tied up when saved; ship (B257) the ship saved at sea and at the dock; sign takes pictures of the warning sign coming from astern. Both drive Play mode in the open Editor.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/landing.mjs save [--from 150]
    the raft laid so many metres from the dock's head on the first crossing's line and sailed at it until the gust
    breaks its mast; saved; jumped to the open sea (the mast whole, no starting wind); the save loaded: whether the
    mast is broken, the gust due again, the starting wind blowing (the save folder is put back after)
node tools/measure/land/landing.mjs own
    aboard one's own raft (B184): the debug panel's "a raft of my own" asked off the village, sailed 20 s, saved; the
    raft laid 100 m away and the player put ashore; the save loaded: whether the player is aboard their own raft,
    where, and how far it is from where it was saved (the save folder is put back after)
node tools/measure/land/landing.mjs moored [<folder>]
    the berth at the village dock (B215, B255): the bell struck brings a raft, where it lies, tied to which post,
    resting; a picture of the dock (with a folder); the player put on the dock boards it, casts it off and rows it
    astern 20 s: whose it is now; it is taken 35 m out, the bell struck again brings a second to the berth; saved; both rafts laid 100 m away
    and the player put ashore; the save loaded: aboard the first, how far each is from where it was saved, and the
    second at the berth (the save folder is put back after)
node tools/measure/land/landing.mjs tied
    a raft tied up when saved loads tied (B226): the bell struck, the player boards the raft at the berth, casts it off (it is theirs),
    makes it fast again to its post and steps ashore; saved; the raft laid 100 m away, untied; the save loaded: tied to
    which post, where against where it was saved; then for a minute, as often as the Editor answers (about every 0.4 s on the PC), whether it is still tied and how
    far its bow's cleat is from the post against the rope's length, "over the minute: ..." (T51; --cut casts it off
    after the load, to see the reach fail; the save folder is put back after)
node tools/measure/land/landing.mjs ship [--times <n>] [--aboard]
    the ship saved and loaded (B257): laid 400 m off the village with the player aboard, its sails set 1, 0.5 and 0
    (middle, fore, aft), saved; stowed and the player put ashore; loaded: laid, where against where it was saved, its
    sails, the player aboard. Then laid off the dock's head and made fast to the nearest post, the player ashore,
    saved; laid 100 m away untied; loaded: tied to which post, where against where it was saved; "ship: as meant" or
    "ship: NOT as meant" (the save folder is put back after). At the dock (B282): she is laid at her mooring (a pile in
    deep water off the dock's head) and tied to it, and the water under her keel along her is read when laid, after
    each load and a minute later (0.5 m at least); --times loads her that many times (each within 0.5 m of where she
    was saved); --aboard then swims from the dock's head to her side and climbs aboard
node tools/measure/land/landing.mjs shippost
    boats tied to the ship's pier post come back tied in a fresh game (B432): the ship laid at her mooring, an own
    raft (the bell) and the raft laid beside her pier and made fast to her post, saved (each record's post -2, the
    ship's post by name); play stopped and begun again, the save loaded: each tied to her post, and still a minute later
    ("shippost: as meant" or "shippost: NOT as meant"; the save folder is put back after)
node tools/measure/land/landing.mjs canoe-tied
    the village canoe keeps her line and her water through a load (B433): launched, laid off the dock and made fast
    to its nearest post, 0.1 m3 of water put in her, saved; play stopped and begun again, the save loaded: tied to
    the same post, the water in her, and still tied a minute later ("canoe-tied: as meant" or "canoe-tied: NOT as
    meant"; the save folder is put back after)
node tools/measure/land/landing.mjs sign <folder> [--from 135] [--every 1]
    the same sail at the dock, the view looking astern from the raft: a picture every so many seconds of game time
    from the warning sign's start until the gust has passed (the folder gets them, and sheet.png if python is there)`;

const args = process.argv.slice(2);
const mode = args[0];
if (!mode || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(mode ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;';
const way = 'var way = new UnityEngine.Vector3(SkyInScene.Handed.InScene.breezeToward.x, 0f, SkyInScene.Handed.InScene.breezeToward.y).normalized; var head = Village.Instance.DockHead;';

async function begin(from) {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`${raft} ${way} var c = Castaway.Instance; c.SkipToRaft();
var at = head - way * ${from}f; at.y = SeaInScene.Handed.InScene.HeightAt(at) + 0.15f;
c.Place(at, UnityEngine.Quaternion.LookRotation(way, UnityEngine.Vector3.up));
raft.Sail.set = 1f; raft.Step.Orders.Set(1f); Sailor.Mine.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;`);
}

async function stop() {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}

async function save() {
  clearEditorSaves();
  try {
    await begin(flag('--from', 150));
    await editor.evaluate('GameClock.SetMultiplier(2f); return 1;');
    await editor.until(`${raft} return raft.Rig.MastBroken;`, { seconds: 240, what: 'the mast broken by the gust' });
    await editor.evaluate('GameClock.SetMultiplier(1f); return 1;');
    const state = `${raft} var c = Castaway.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture;
var d = (new UnityEngine.Vector2(raft.transform.position.x, raft.transform.position.z) - IslandPlan.Home(1).DockHead).magnitude;
return string.Format(inv, "the mast {0}, the gust {1} (it struck at {2:0.0} s; the world's clock {3:0.0} s), the starting wind {4}, the raft {5:0} m from the dock's head, a spare spar {6}",
raft.Rig.MastBroken ? "broken" : "whole", c.GustDue ? "still due" : "not due", c.GustStrikes, GameClock.World, c.Breezing ? "blowing" : "not blowing", d, raft.Gear.HasSpare ? "aboard" : "not aboard");`;
    console.log(`before the save: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await editor.evaluate('Castaway.Instance.SkipToSea(); return 1;');
    await wait(1500);
    console.log(`jumped to the open sea: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(4000);
    console.log(`the save loaded: ${editor.text(await editor.evaluate(state))}`);
    await editor.seconds(20);
    console.log(`20 s later: ${editor.text(await editor.evaluate(state))}`);
    const said = (await editor.allLogs()).filter((l) => /^(GUST|MAST|BREEZE let go|SAVE)/.test(l));
    for (const l of said) console.log(`  log: ${l.split('\n')[0].slice(0, 200)}`);
  } finally {
    await stop();
    clearEditorSaves();
  }
}

async function own() {
  clearEditorSaves();
  const state = `var s = Sailor.Mine; var b = s.boat; var inv = System.Globalization.CultureInfo.InvariantCulture;
var r = OwnRafts.Instance.rafts[0];
return string.Format(inv, "aboard {0}, own raft 1 at ({1:0.00}, {2:0.00}){3}, the player at ({4:0.00}, {5:0.00}), feet on its deck ({6:0.00}, {7:0.00}, {8:0.00})",
b == null ? "nothing" : b.name, r.transform.position.x, r.transform.position.z, r.Stowed ? " stowed" : "", s.transform.position.x, s.transform.position.z,
b != null ? s.Feet.x : 0f, b != null ? s.Feet.y : 0f, b != null ? s.Feet.z : 0f);`;
  const where = 'var r = OwnRafts.Instance.rafts[0]; return r.transform.position.x + "," + r.transform.position.z;';
  try {
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null' });
    await editor.evaluate('OwnRafts.Instance.Ask(); return 1;');
    await editor.until('return Sailor.Mine.boat != null && Sailor.Mine.boat.ownRaft;', { seconds: 30, what: 'aboard their own raft' });
    await editor.seconds(20);
    console.log(`before the save: ${editor.text(await editor.evaluate(state))}`);
    const saved = editor.text(await editor.evaluate(where)).split(',').map(Number);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await editor.evaluate(`var r = OwnRafts.Instance.rafts[0]; OwnRafts.Instance.Lay(r, r.transform.position + new UnityEngine.Vector3(100f, 0f, 0f), r.transform.rotation);
Sailor.Mine.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 2f, 0f); return 1;`);
    await wait(1500);
    console.log(`moved away: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(4000);
    console.log(`the save loaded: ${editor.text(await editor.evaluate(state))}`);
    const back = editor.text(await editor.evaluate(where)).split(',').map(Number);
    console.log(`own raft 1 is ${Math.hypot(back[0] - saved[0], back[1] - saved[1]).toFixed(2)} m from where it was saved`);
    await editor.seconds(10);
    console.log(`10 s later: ${editor.text(await editor.evaluate(state))}`);
  } finally {
    await stop();
    clearEditorSaves();
  }
}

async function moored(folder) {
  clearEditorSaves();
  const state = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var s = Sailor.Mine; var t = "aboard " + (s.boat == null ? "nothing" : s.boat.name);
for (int i = 0; i < o.rafts.Length; i++) { var r = o.rafts[i]; t += string.Format(inv, " | {0}{1} at ({2:0.0}, {3:0.0}){4}{5}, owner {6}", r.name, r.Stowed ? " stowed" : "", r.transform.position.x, r.transform.position.z,
r.Afloat.TiedTo != null ? " tied to post " + r.Afloat.TiedTo.Index : "", r.Afloat.Resting ? " resting" : "", o.Book.OwnerOf(i) ?? "none"); }
return t;`;
  try {
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
    await editor.until('return DockBell.Instance != null && Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
    await editor.evaluate('var r = OwnRafts.Instance.Strike(); return r != null ? r.name : "none";');
    await editor.until('return OwnRafts.Instance.rafts[0].Afloat.Resting;', { seconds: 30, what: 'a raft brought to the berth' });
    console.log(`at the start: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate(`var r = OwnRafts.Instance.rafts[0]; var p = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(p.villageWay.x, 0f, p.villageWay.y).normalized;
var at = new UnityEngine.Vector3(p.dockFrom.x, 1.1f, p.dockFrom.y) + way * (p.dockLength * 0.45f);
Sailor.Mine.Strand(at, UnityEngine.Quaternion.LookRotation(way).eulerAngles.y);
Sailor.Mine.TestLook(() => OwnRafts.Instance.rafts[0].transform.position); return 1;`);
    await editor.seconds(3);
    if (folder) {
      mkdirSync(path.resolve(folder), { recursive: true });
      await editor.capture(path.join(path.resolve(folder), 'dock-moored.png'));
      console.log(`picture: ${path.join(folder, 'dock-moored.png')}`);
    }
    console.log(`the player on the dock 3 s: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('Sailor.Mine.TestLook(null); var r = OwnRafts.Instance.rafts[0]; Sailor.Mine.Board(r); return 1;');
    await editor.seconds(2);
    console.log(`boarded, still tied: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; r.Afloat.MakeFast(null, 0f); r.Oars.port = -1f; r.Oars.starboard = -1f; return 1;');
    await editor.seconds(20);
    await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; r.Oars.port = 0f; r.Oars.starboard = 0f; return 1;');
    console.log(`cast off and rowed astern 20 s: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; var p = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(p.villageWay.x, 0f, p.villageWay.y).normalized; OwnRafts.Instance.Lay(r, Village.Instance.DockHead + way * 35f, r.transform.rotation); Sailor.Mine.Board(r); return 1;');
    await editor.seconds(2);
    console.log(`taken 35 m out: ${editor.text(await editor.evaluate(state))}`);
    console.log(`the bell struck again: ${editor.text(await editor.evaluate('var r = OwnRafts.Instance.Strike(); return r != null ? r.name + " brought" : "nothing brought";'))}`);
    await editor.seconds(3);
    const berthWhere = 'var r = OwnRafts.Instance.rafts[1]; return r.transform.position.x + "," + r.transform.position.z;';
    const berthSaved = editor.text(await editor.evaluate(berthWhere)).split(',').map(Number);
    const where = 'var r = OwnRafts.Instance.rafts[0]; return r.transform.position.x + "," + r.transform.position.z;';
    const saved = editor.text(await editor.evaluate(where)).split(',').map(Number);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await editor.evaluate(`var r = OwnRafts.Instance.rafts[0]; OwnRafts.Instance.Lay(r, r.transform.position + new UnityEngine.Vector3(100f, 0f, 0f), r.transform.rotation);
var q = OwnRafts.Instance.rafts[1]; OwnRafts.Instance.Lay(q, q.transform.position + new UnityEngine.Vector3(0f, 0f, 100f), q.transform.rotation);
Sailor.Mine.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 2f, 0f); return 1;`);
    await wait(1500);
    console.log(`moved away: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(4000);
    console.log(`the save loaded: ${editor.text(await editor.evaluate(state))}`);
    const back = editor.text(await editor.evaluate(where)).split(',').map(Number);
    console.log(`the raft taken is ${Math.hypot(back[0] - saved[0], back[1] - saved[1]).toFixed(2)} m from where it was saved`);
    const berthBack = editor.text(await editor.evaluate(berthWhere)).split(',').map(Number);
    console.log(`the raft at the berth is ${Math.hypot(berthBack[0] - berthSaved[0], berthBack[1] - berthSaved[1]).toFixed(2)} m from where it was saved; ${editor.text(await editor.evaluate('var b = OwnRafts.Instance.AtBerth(); return b != null ? b.name + " at the berth" : "none at the berth";'))}`);
  } finally {
    await stop();
    clearEditorSaves();
  }
}

async function tied() {
  clearEditorSaves();
  const state = `var inv = System.Globalization.CultureInfo.InvariantCulture; var r = OwnRafts.Instance.rafts[0];
return string.Format(inv, "{0} at ({1:0.00}, {2:0.00}){3}{4}, owner {5}", r.name, r.transform.position.x, r.transform.position.z,
r.Afloat.TiedTo != null ? string.Format(inv, " tied to post {0} on {1:0.00} m", r.Afloat.TiedTo.Index, r.Afloat.TieLength) : " untied", r.Afloat.Resting ? " resting" : "", OwnRafts.Instance.Book.OwnerOf(0) ?? "none");`;
  const where = 'var r = OwnRafts.Instance.rafts[0]; return r.transform.position.x + "," + r.transform.position.z;';
  const apart = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]).toFixed(2);
  try {
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
    await editor.until('return DockBell.Instance != null && Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
    await editor.evaluate('var r = OwnRafts.Instance.Strike(); return r != null ? r.name : "none";');
    await editor.until('return OwnRafts.Instance.rafts[0].Afloat.Resting;', { seconds: 30, what: 'a raft brought to the berth' });
    console.log(`at the start: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; Sailor.Mine.Board(r); return 1;');
    await editor.seconds(2);
    const post = Number(await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; int i = r.Afloat.TiedTo.Index; float l = r.Afloat.TieLength; r.Afloat.MakeFast(null, 0f); return i * 100f + l;'));
    await editor.seconds(3);
    console.log(`cast off: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate(`var r = OwnRafts.Instance.rafts[0]; r.Afloat.MakeFast(Bollard.At(${Math.floor(post / 100)}), ${(post % 100).toFixed(3)}f);
Sailor.Mine.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 2f, 0f); return 1;`);
    await editor.seconds(20);
    console.log(`made fast again, the player ashore 20 s: ${editor.text(await editor.evaluate(state))}`);
    const saved = editor.text(await editor.evaluate(where)).split(',').map(Number);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await editor.evaluate('var r = OwnRafts.Instance.rafts[0]; OwnRafts.Instance.Lay(r, r.transform.position + new UnityEngine.Vector3(100f, 0f, 0f), r.transform.rotation); return 1;');
    await wait(1500);
    console.log(`moved away: ${editor.text(await editor.evaluate(state))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(4000);
    console.log(`the save loaded: ${editor.text(await editor.evaluate(state))}`);
    console.log(`  ${apart(editor.text(await editor.evaluate(where)).split(',').map(Number), saved)} m from where it was saved`);
    if (args.includes('--cut')) { await editor.evaluate('OwnRafts.Instance.rafts[0].MakeFast(null, 0f); return 1;'); console.log('cut loose on purpose (--cut)'); }
    const reach = `var inv = System.Globalization.CultureInfo.InvariantCulture; var r = OwnRafts.Instance.rafts[0];
var cleat = r.transform.TransformPoint(r.Gear.PainterCleat); var post = Bollard.At(${Math.floor(post / 100)});
return string.Format(inv, "{0:0.000}|{1}|{2:0.000}|{3:0.000}", GameClock.Time, r.Afloat.TiedTo != null ? r.Afloat.TiedTo.Index : -1, (post.Top - cleat).magnitude, r.Afloat.TieLength);`;
    const samples = [];
    const from = Number(editor.text(await editor.evaluate('return GameClock.Time;')));
    for (;;) {
      const [t, tiedTo, off, length] = editor.text(await editor.evaluate(reach)).split('|').map(Number);
      samples.push({ t, tiedTo, off, length });
      if (t - from >= 60) break;
    }
    const tiedAll = samples.filter((x) => x.tiedTo === Math.floor(post / 100)).length;
    const most = samples.reduce((m, x) => (x.off > m.off ? x : m), samples[0]);
    const rope = post % 100;
    console.log(`a minute later: ${editor.text(await editor.evaluate(state))}`);
    console.log(`  ${apart(editor.text(await editor.evaluate(where)).split(',').map(Number), saved)} m from where it was saved`);
    console.log(`over the minute: tied to post ${Math.floor(post / 100)} in ${tiedAll} of ${samples.length} samples, the cleat at most ${most.off.toFixed(2)} m from the post (at ${(most.t - from).toFixed(1)} s) on a ${rope.toFixed(2)} m rope, least ${Math.min(...samples.map((x) => x.off)).toFixed(2)} m`);
  } finally {
    await stop();
    clearEditorSaves();
  }
}

async function ship() {
  clearEditorSaves();
  const ev = async (code) => editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var s = Sailor.Mine; ${code}`));
  const state = 'string sets = ""; for (int m = 0; m < sh.MastCount; m++) sets += (m > 0 ? "/" : "") + sh.SailOf(m).set.ToString("0.00", inv); return string.Format(inv, "{0}|{1:0.00}|{2:0.00}|{3}|{4}|{5}", sh.Stowed ? "stowed" : "laid", sh.transform.position.x, sh.transform.position.z, sets, sh.Afloat.TiedTo != null ? sh.Afloat.TiedTo.Index : -1, s.boat == sh ? "aboard" : "not aboard");';
  const read = async () => { const [laid, x, z, sets, post, aboard] = (await ev(state)).split('|'); return { laid, at: [Number(x), Number(z)], sets, post: Number(post), aboard }; };
  const apart = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
  let ok = true;
  const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
  try {
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && OwnRafts.Instance.ship != null && Village.Instance != null' });
    await editor.until('return Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
    await ev('var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; o.Lay(sh, Village.Instance.DockHead + way * 400f, UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x))); sh.SailOf(0).set = 1f; sh.SailOf(1).set = 0.5f; sh.SailOf(2).set = 0f; s.Board(sh); return 1;');
    await editor.seconds(5);
    const atSea = await read();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    console.log(`saved at sea: ${JSON.stringify(atSea)}`);
    await ev('s.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 2f, 0f); sh.Stow(true); return 1;');
    await wait(1500);
    console.log(`stowed: ${JSON.stringify(await read())}`);
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await editor.until('return !OwnRafts.Instance.ship.Stowed;', { seconds: 30, every: 50, what: 'the ship laid by the load' });
    const loaded = await read();
    await wait(3000);
    loaded.aboard = (await read()).aboard;
    check(loaded.laid === 'laid' && apart(loaded.at, atSea.at) < 3, `at sea: the ship ${loaded.laid} ${apart(loaded.at, atSea.at).toFixed(2)} m from where it was saved`);
    check(loaded.sets === atSea.sets, `its sails ${loaded.sets} (saved ${atSea.sets})`);
    check(loaded.aboard === 'aboard', `the player ${loaded.aboard}`);

    await ev('s.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 2f, 0f); o.LayShip(); Bollard best = null; float bd = float.MaxValue; foreach (var b in Bollard.All) { float d = (b.transform.position - sh.transform.position).sqrMagnitude; if (d < bd) { bd = d; best = b; } } sh.Afloat.MakeFast(best, (best.Top - sh.transform.TransformPoint(sh.Gear.PainterCleat)).magnitude + 1f); return 1;');
    await editor.seconds(15);
    const keel = 'float least = float.MaxValue; string where = ""; var d = sh.design; for (float z = -d.length * 0.5f + 0.5f; z <= d.length * 0.5f - 0.5f; z += 1f) foreach (float x in new[] { -0.5f, 0f, 0.5f }) { var p = sh.transform.TransformPoint(new UnityEngine.Vector3(x * HullPlan.HalfWidthAt(d, z, HullPlan.BottomAt(d, z) + 0.3f), HullPlan.BottomAt(d, z) - d.keelDepth, z)); float under = p.y - o.GroundAt(new UnityEngine.Vector2(p.x, p.z)); if (under < least) { least = under; where = z.ToString("0.0", inv); } } return least.ToString("0.00", inv) + "|" + where;';
    const underKeel = async () => { const [m, z] = (await ev(keel)).split('|'); return { m: Number(m), z: Number(z) }; };
    const atDock = await read();
    const laidUnder = await underKeel();
    check(laidUnder.m >= 0.5, `at her mooring: the water under her keel ${laidUnder.m.toFixed(2)} m at its least (${laidUnder.z} m along her)`);
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    console.log(`saved at the dock: ${JSON.stringify(atDock)}`);
    const times = Number(flag('--times', 1));
    let worst = 0, worstUnder = Infinity;
    for (let n = 1; n <= times; n++) {
      await ev('o.Lay(sh, sh.transform.position + new UnityEngine.Vector3(100f, 0f, 0f), sh.transform.rotation); return 1;');
      await wait(1500);
      if (n === 1) console.log(`moved away: ${JSON.stringify(await read())}`);
      await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
      await editor.until(`return (new UnityEngine.Vector2(OwnRafts.Instance.ship.transform.position.x, OwnRafts.Instance.ship.transform.position.z) - new UnityEngine.Vector2(${atDock.at[0]}f, ${atDock.at[1]}f)).magnitude < 20f;`, { seconds: 30, every: 50, what: 'the ship laid by the load' });
      const back = await read();
      await wait(4000);
      const after = await read();
      const under = await underKeel();
      worst = Math.max(worst, apart(back.at, atDock.at));
      worstUnder = Math.min(worstUnder, under.m);
      check(back.laid === 'laid' && apart(back.at, atDock.at) < 0.5, `at the dock, load ${n} of ${times}: the ship laid ${apart(back.at, atDock.at).toFixed(2)} m from where it was saved (${apart(after.at, atDock.at).toFixed(2)} m 4 s on, swinging on her rope), ${under.m.toFixed(2)} m of water under her keel at its least`);
      check(atDock.post >= 0 && back.post === atDock.post, `tied to post ${back.post} (saved tied to ${atDock.post})`);
    }
    if (times > 1) console.log(`over ${times} loads: at most ${worst.toFixed(2)} m from where she was saved, at least ${worstUnder.toFixed(2)} m under her keel`);
    await editor.seconds(60);
    const later = await read();
    const laterUnder = await underKeel();
    check(later.post === atDock.post && apart(later.at, atDock.at) < 5, `a minute later: tied to ${later.post}, ${apart(later.at, atDock.at).toFixed(2)} m from where it was saved`);
    check(laterUnder.m >= 0.5, `a minute later: the water under her keel ${laterUnder.m.toFixed(2)} m at its least (${laterUnder.z} m along her)`);
    if (args.includes('--aboard')) {
      await ev('sh.Afloat.MakeFast(null, 0f); var head = Village.Instance.DockHead; var to = sh.transform.position - head; s.Strand(head + UnityEngine.Vector3.up * 1.2f, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); return 1;');
      await editor.seconds(2);
      await ev('s.TestLook(() => sh.transform.position + UnityEngine.Vector3.up * 0.5f); s.TestJump(); return 1;');
      await editor.seconds(2);
      await ev('s.TestLook(() => sh.transform.position - sh.transform.right * 3f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestRun(true); return 1;');
      const swim = 'var mid = sh.transform.position; var off = s.transform.position - mid; off.y = 0f; return off.magnitude.ToString("0.0", inv) + "|" + (s.Swimming ? "swimming" : s.boat == sh ? "aboard" : s.boat != null ? "on another boat" : "on foot");';
      let reached = null;
      for (let t = 0; t < 240; t += 2) {
        const [d, how] = (await ev(swim)).split('|');
        if (t % 20 === 0) console.log(`  the swim, ${t} s: ${d} m from her middle, ${how}`);
        if (Number(d) < 6) { reached = { t, d, how }; break; }
        await editor.seconds(2);
      }
      check(!!reached, reached ? `swum from the dock's head to her side in ${reached.t} s` : 'never reached her side in 4 minutes');
      if (reached) {
        await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => sh.transform.position + UnityEngine.Vector3.up * 0.4f); s.TestHang(true); return 1;');
        await editor.until('return Sailor.Mine.boat == OwnRafts.Instance.ship;', { seconds: 60, every: 200, what: 'aboard her' }).catch(() => { });
        const on = await ev('return (s.boat == sh ? "aboard" : "not aboard") + "|" + (s.boat == sh ? s.transform.localPosition.y.ToString("0.00", inv) : "");');
        const [was, y] = on.split('|');
        check(was === 'aboard', `climbed her side: ${was}${y ? `, feet ${y} m in her frame (the main deck ${(-0.6).toFixed(2)})` : ''}`);
      }
    }
  } finally {
    await stop();
    clearEditorSaves();
  }
  console.log(ok ? 'ship: as meant' : 'ship: NOT as meant');
  if (!ok) process.exitCode = 1;
}

async function shippost() {
  clearEditorSaves();
  const ev = async (code) => editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; ${raft} ${code}`));
  const tied = 'var own = o.Laid(0) ?? o.Laid(1) ?? o.Laid(2); var post = o.ShipMooring; return string.Format(inv, "{0}|{1}|{2}|{3}", own == null ? "no own raft" : own.Afloat.TiedTo == null ? "untied" : own.Afloat.TiedTo == post ? "her post" : "post " + own.Afloat.TiedTo.Index, raft == null || raft.Stowed ? "no raft" : raft.Afloat.TiedTo == null ? "untied" : raft.Afloat.TiedTo == post ? "her post" : "post " + raft.Afloat.TiedTo.Index, post == null ? "no post" : "her post built", o.ship.Stowed ? "stowed" : "laid");';
  const read = async () => { const [own, theRaft, post, ship] = (await ev(tied)).split('|'); return { own, raft: theRaft, post, ship }; };
  const begin = async () => {
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && OwnRafts.Instance.ship != null && Village.Instance != null' });
    await editor.until('return Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
  };
  let ok = true;
  const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
  try {
    await editor.ready();
    await begin();
    await ev('o.LayShip(); return 1;');
    await editor.seconds(8);
    const brought = await ev('var r = o.Strike(); return r == null ? "none" : "raft " + (o.IndexOf(r) + 1);');
    await editor.seconds(3);
    await ev(`var post = o.ShipMooring; var off = UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, (post.Top - o.ship.transform.position).normalized); off.y = 0f;
      var own = o.Laid(0) ?? o.Laid(1) ?? o.Laid(2); int n = 0;
      foreach (var b in new[] { own, raft }) { if (b == null) continue; n++; var at = post.Top + off * (5f + 5f * n); at.y = 0.2f; o.Lay(b, at, UnityEngine.Quaternion.LookRotation(-off)); b.Afloat.ShowTie(post, (post.Top - at).magnitude + 1.5f); }
      return n;`);
    await editor.seconds(5);
    const before = await read();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    const posts = await ev('var g = SaveGame.Read(PauseMenu.Store, PauseMenu.SaveName, PauseMenu.Format, out _); if (g == null) return "no save"; string own = ""; foreach (var r in g.ownRafts) own += (own.Length > 0 ? "," : "") + r.tiedTo; return "the raft " + g.tiedTo + ", own rafts " + own;');
    console.log(`the bell brought ${brought}; tied before the save: ${JSON.stringify(before)}; the save's posts: ${posts}`);
    check(posts.includes('the raft -2') && posts.includes('-2'), `the save names her post -2 (${posts})`);
    await begin();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await editor.until('return !OwnRafts.Instance.ship.Stowed;', { seconds: 30, every: 50, what: 'the ship laid by the load' });
    await editor.seconds(3);
    const loaded = await read();
    check(loaded.own === 'her post', `after the load in a fresh game, the own raft: ${loaded.own}`);
    check(loaded.raft === 'her post', `after the load, the raft: ${loaded.raft}`);
    await editor.seconds(60);
    const later = await read();
    check(later.own === 'her post' && later.raft === 'her post', `a minute later: the own raft ${later.own}, the raft ${later.raft}`);
  } finally {
    await stop();
    clearEditorSaves();
  }
  console.log(ok ? 'shippost: as meant' : 'shippost: NOT as meant');
  if (!ok) process.exitCode = 1;
}

async function canoeTied() {
  clearEditorSaves();
  const ev = async (code) => editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; Boat canoe = null; foreach (var b in Every<Boat>.All) if (b != null && b.name == CanoeYard.CanoeName) canoe = b; ${code}`));
  const state = 'return canoe == null || canoe.Stowed ? "not laid|-|0" : string.Format(inv, "{0}|{1}|{2:0.000}", "laid", canoe.Afloat.TiedTo == null ? "untied" : "post " + canoe.Afloat.TiedTo.Index, canoe.Bilge != null ? canoe.Bilge.Water : 0f);';
  const read = async () => { const [laid, post, water] = (await ev(state)).split('|'); return { laid, post, water: Number(water) }; };
  const begin = async () => {
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && CanoeYard.Instance != null && OwnRafts.Instance != null && Village.Instance != null' });
    await editor.until('return Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
  };
  let ok = true;
  const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
  try {
    await editor.ready();
    await begin();
    await ev('CanoeYard.Instance.LaunchNow(); return 1;');
    await editor.seconds(3);
    const made = await ev(`if (canoe == null) return "no canoe"; var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
      var at = Village.Instance.DockHead + way * 8f; at.y = 0.2f; OwnRafts.Instance.Lay(canoe.Root, at, UnityEngine.Quaternion.LookRotation(way));
      Bollard best = null; float bd = float.MaxValue; foreach (var b in Bollard.All) { if (b == OwnRafts.Instance.ShipMooring) continue; float d = (b.Top - at).sqrMagnitude; if (d < bd) { bd = d; best = b; } }
      canoe.Afloat.ShowTie(best, UnityEngine.Mathf.Sqrt(bd) + 1f); canoe.Afloat.Flood(0.1f); return "post " + best.Index;`);
    await editor.seconds(5);
    const before = await read();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    console.log(`made fast to ${made}; before the save: ${JSON.stringify(before)}`);
    await begin();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await editor.until(`${'Boat c = null; foreach (var b in Every<Boat>.All) if (b != null && b.name == CanoeYard.CanoeName) c = b;'} return c != null && !c.Stowed;`, { seconds: 30, every: 50, what: 'the canoe laid by the load' });
    await editor.seconds(3);
    const loaded = await read();
    check(loaded.post === before.post, `after the load in a fresh game: ${loaded.post} (saved ${before.post})`);
    check(Math.abs(loaded.water - before.water) < 0.03, `the water in her ${loaded.water.toFixed(3)} m3 (saved ${before.water.toFixed(3)})`);
    await editor.seconds(60);
    const later = await read();
    check(later.post === before.post, `a minute later: ${later.post}`);
  } finally {
    await stop();
    clearEditorSaves();
  }
  console.log(ok ? 'canoe-tied: as meant' : 'canoe-tied: NOT as meant');
  if (!ok) process.exitCode = 1;
}

async function sign(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  const every = flag('--every', 1);
  try {
    await begin(flag('--from', 135));
    await editor.evaluate(`${raft} Sailor.Mine.TestTake(null, UnityEngine.Vector2.zero); Sailor.Mine.TestLook(() => raft.transform.position - raft.transform.forward * 60f - UnityEngine.Vector3.up * 3f); return 1;`);
    await editor.until('return !double.IsNaN(Castaway.Instance.GustStrikes);', { seconds: 240, every: 100, what: 'the warning sign begun' });
    const strikes = Number(await editor.evaluate('return Castaway.Instance.GustStrikes;'));
    let n = 0;
    for (let t = strikes - 8 + 0.5; t <= strikes + 4.5; t += every) {
      await editor.until(`return GameClock.World >= ${t};`, { seconds: 120, every: 50 });
      const name = path.join(out, `sign-${String(++n).padStart(2, '0')}.png`);
      await editor.capture(name);
      const at = Number(await editor.evaluate('return GameClock.World - Castaway.Instance.GustStrikes;'));
      console.log(`${path.basename(name)}: ${at.toFixed(1)} s ${at < 0 ? 'before the gust strikes' : 'after it struck'}`);
    }
  } finally {
    await stop();
  }
}

try {
  await take(`landing.mjs ${mode}`);
  if (mode === 'save') await save();
  else if (mode === 'own') await own();
  else if (mode === 'moored') await moored(args[1]);
  else if (mode === 'tied') await tied();
  else if (mode === 'ship') await ship();
  else if (mode === 'shippost') await shippost();
  else if (mode === 'canoe-tied') await canoeTied();
  else if (mode === 'sign') await sign(args[1] ?? 'sign');
  else { console.log(usage); process.exit(1); }
} catch (e) {
  editor.fail(e);
}
