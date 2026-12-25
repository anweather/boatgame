#!/usr/bin/env node
// Washing up checked in play (B11): Play mode in the open Editor, the game begun and the raft jumped to the open sea, the whole game 8 times as fast; a swimmer kept 20 m from the raft for five minutes, one hanging on to its side, one standing in the village's shallows and one swimming in its lagoon, the raft far off, for two minutes each: none should be lost; then one put 300 m from the raft: when it was lost, where it came to, and the hour. With "things" (B57): lost holding nothing, a log, the mast, and one, two and three things of each kind (bundles, torches, moulds, rolled sails, the new mast) with a bundle on the raft's deck: how many were lost, and where each kept one lies (from where the player came to, above the sea, the ground under it, on sand, inside nothing); two of the cases again, to give the same; then saved, moved and loaded. --pictures <folder>: the beach with the strewn things.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/land/washup.mjs [--times 8] [--near 300] [--each 120]
    each case's most seconds adrift and whether it washed up, in game seconds; then the swimmer 300 m off
node tools/measure/land/washup.mjs things [--times 8] [--pictures <folder>]
    lost holding things: what is lost and where the rest lie (B57)`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const times = flag('--times', 8);
const mode = args[0] === 'things' ? 'things' : 'cases';
const pictures = (() => { const i = args.indexOf('--pictures'); return i >= 0 ? args[i + 1] : null; })();
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b; var up = UnityEngine.Vector3.up; var s = Sailor.Mine; var w = WashUp.Instance;';
const state = `${raft} var p = s.transform.position; var d = raft.transform.position - p; d.y = 0f;
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0}|{1:0.0}|{2}|{3}|{4:0.0}|{5}", GameClock.Time, w.Adrift, w.Times, w.Washing ? 1 : 0, d.magnitude, s.Aboard ? "aboard" : s.HangingOn != null ? "hanging on" : s.Swimming ? "swimming" : "standing");`;

async function read() {
  const [t, adrift, washed, washing, apart, how] = editor.text(await editor.evaluate(state)).split('|');
  return { t: Number(t), adrift: Number(adrift), washed: Number(washed), washing: washing === '1', apart: Number(apart), how };
}

async function hold(name, setUp, seconds, keep = '') {
  await editor.evaluate('Castaway.Instance.SkipToSea(); return 1;');
  await editor.evaluate(`${raft} raft.row = raft.steer = 0f; s.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await wait(800);
  await editor.evaluate(`${raft} ${setUp} return 1;`);
  const first = await read();
  let most = 0;
  let last = first;
  const hows = new Set();
  while (last.t - first.t < seconds) {
    await wait(700);
    if (keep) await editor.evaluate(`${raft} ${keep} return 1;`);
    last = await read();
    most = Math.max(most, last.adrift);
    hows.add(last.how);
  }
  const washed = last.washed > first.washed || last.washing;
  console.log(`${name}: ${Math.round(last.t - first.t)} s; most adrift ${most.toFixed(1)} s; ${washed ? 'WASHED UP' : 'not washed up'}; ${[...hows].join(', ')}; ${last.apart.toFixed(0)} m from the raft at the end`);
  return !washed;
}

async function far() {
  await editor.evaluate('Castaway.Instance.SkipToSea(); return 1;');
  await editor.evaluate(`${raft} raft.row = raft.steer = 0f; s.TestTake(null, UnityEngine.Vector2.zero); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await wait(800);
  await editor.evaluate(`${raft} s.Strand(raft.transform.position + raft.transform.right * 300f - up * 1.5f, s.Yaw); return 1;`);
  const first = await read();
  let last = first;
  while (last.washed === first.washed && last.t - first.t < 240) { await wait(700); last = await read(); }
  while (last.washing) { await wait(500); last = await read(); }
  await editor.evaluate('return 1;');
  const said = editor.text(await editor.evaluate(`${raft} var lost = w.LostAt - w.CameTo; lost.y = 0f; var feet = s.transform.position; var hit = UnityEngine.Physics.Raycast(feet + up * 3f, UnityEngine.Vector3.down, out var g, 10f);
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "lost {0:0.0} s after going over; came to at ({1:0.0}, {2:0.0}), {3:0} m from where lost, on the {4} island ({5}); the feet {6:0.00} m above the sea, {7}; the ground under them {8}; the hour {9}; the raft still {10:0} m from where the swimmer was lost",
w.LostAtTime - ${first.t}f, w.CameTo.x, w.CameTo.z, lost.magnitude, w.CameOn != null ? w.CameOn.kind.ToString() : "no", w.CameOn == IslandPlan.Home(1) ? "the village's" : "another", feet.y - SeaInScene.Handed.InScene.HeightAt(feet), s.Swimming ? "swimming" : "standing", hit ? string.Format("{0:0.00} m below the feet", feet.y - g.point.y) : "none", w.HourMoved ? "moved on" : "not moved", (new UnityEngine.Vector2(raft.transform.position.x, raft.transform.position.z) - new UnityEngine.Vector2(w.LostAt.x, w.LostAt.z)).magnitude);`));
  const washed = last.washed > first.washed;
  console.log(`300 m from the raft: ${washed ? said : `never washed up in ${Math.round(last.t - first.t)} s (adrift ${last.adrift} s)`}`);
  return washed;
}

const pre = `${raft} var inv = System.Globalization.CultureInfo.InvariantCulture; var things = LooseThings.Instance; var c = Castaway.Instance; var m = VillageMast.Instance;
string Where(string id, string kind, UnityEngine.Vector3 p, string state, UnityEngine.Collider own) {
  var d = p - w.CameTo; d.y = 0f;
  float sea = SeaInScene.Handed.InScene.HeightAt(p);
  float best = 99f; UnityEngine.RaycastHit g = default; bool any = false;
  foreach (var h in UnityEngine.Physics.RaycastAll(p + up * 3f, -up, 8f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) {
    if (h.collider == own || h.collider.GetComponentInParent<Loose>() != null || h.collider.GetComponentInParent<VillageMast>() != null || h.collider.GetComponentInParent<Sailor>() != null) continue;
    if (h.distance < best) { best = h.distance; g = h; any = true; } }
  string under = !any ? "nothing" : Islands.Instance.IsRock(g.collider) ? "rock" : Islands.Instance.IsGround(g.collider) ? "ground" : g.collider.name;
  float sand = -1f;
  if (any && Islands.Instance.IsGround(g.collider)) { var local = g.collider.transform.InverseTransformPoint(g.point); sand = LandLook.SandAt(new UnityEngine.Vector2(local.x, local.z), g.point.y, g.normal.y); }
  int inside = 0;
  foreach (var o in UnityEngine.Physics.OverlapSphere(p, 0.03f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) if (o != own && o.GetComponentInParent<Loose>() == null && o.GetComponentInParent<VillageMast>() == null && o.GetComponentInParent<Sailor>() == null) inside++;
  return string.Format(inv, "{0}|{1}|{2}|{3:0.0}|{4:0.00}|{5}|{6:0.00}|{7:0.00}|{8}|{9:0.0}|{10:0.0}", id, kind, state, d.magnitude, p.y - sea, under, any ? p.y - g.point.y : 0f, sand, inside, p.x, p.z); }
string Say(int id) {
  if (id == LooseThings.TheNewMast) return Where("mast", "new mast", m.transform.position, m.State == 0 ? "Free" : "held", m.GetComponent<UnityEngine.Collider>());
  var x = things.Find(id);
  return x == null ? id + "|?|lost" : Where(id.ToString(), x.Kind.ToString(), x.transform.position, x.State.ToString(), x.Solid); }`;

const evp = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const at = { sea: 'new UnityEngine.Vector3(2900f, -1.5f, -2600f)' };
const wreckOff = 'var wr = IslandPlan.Wreck(1); var way = (wr.centre - IslandPlan.Home(1).centre).normalized; var q = wr.centre; for (float far = wr.radius; far < 3000f; far += 25f) { q = wr.centre + way * far; if (!WashUp.ShallowsNear(1, q)) { q = wr.centre + way * (far + 60f); break; } } var off = new UnityEngine.Vector3(q.x, -1.5f, q.y);';

async function lostHolding(name, give, { wreck = false, deck = false } = {}) {
  if (!wreck) {
    await evp('c.SkipToSea(); return 1;');
    await wait(800);
  }
  await evp(`${wreck ? '' : `raft.row = raft.steer = 0f;`} s.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); ${wreck ? `${wreckOff} s.Strand(off, 0f);` : `s.Strand(${at.sea}, 0f);`} s.TestHands(true, true); return 1;`);
  await wait(600);
  const ids = (await evp(`var ids = new System.Collections.Generic.List<int>(); ${give} ${deck ? 'var bun = things.MakeBundle(990, raft.transform.position, raft.transform.rotation); things.PutAboard(bun, raft, new UnityEngine.Vector3(0.3f, Sailor.Floor(raft.design) + 0.06f, -0.8f), UnityEngine.Quaternion.identity);' : ''} return string.Join(",", ids);`)).split(',').filter((v) => v !== '').map(Number);
  const before = Number(await evp('return w.Times;'));
  const from = Date.now();
  while (Number(await evp('return w.Times;')) === before && Date.now() - from < 90000) await wait(700);
  while (await evp('return w.Washing ? 1 : 0;') === '1') await wait(400);
  await wait(500);
  const where = await evp('return string.Format(inv, "{0:0.0}|{1:0.0}|{2}", w.CameTo.x, w.CameTo.z, w.CameOn != null ? w.CameOn.kind.ToString() : "-");');
  const [cx, cz, island] = where.split('|');
  const rows = [];
  for (const id of ids) rows.push((await evp(`return Say(${id});`)).split('|'));
  const lost = rows.filter((r) => r[2] === 'lost').length;
  const want = Math.floor(ids.length / 2);
  const kept = rows.filter((r) => r[2] !== 'lost');
  const good = (r) => r[2] === 'Free' && Number(r[3]) >= 4.9 && Number(r[3]) <= 40.1 && Number(r[4]) > 0.3 && r[5] === 'ground' && Number(r[6]) < 0.5 && Number(r[7]) >= 0.5 && r[8] === '0';
  const apart = kept.every((a, i) => kept.every((b, j) => j <= i || Math.hypot(a[9] - b[9], a[10] - b[10]) >= 2.9));
  const deckOk = !deck || (await evp('var bun = things.Find(990); return bun != null && bun.State == LooseState.Aboard ? "aboard" : bun == null ? "gone" : bun.State.ToString();')) === 'aboard';
  const hands = await evp('return (things.InHand(0) == null && things.InHand(1) == null && !m.HeldHere && s.Carrying == 0) ? "empty" : "NOT empty";');
  const pass = ids.length === 0 ? kept.length === 0 : lost === want && kept.every(good) && apart && deckOk && hands === 'empty';
  console.log(`${pass ? 'ok  ' : 'NOT '} ${name}: held ${ids.length}, lost ${lost} (want ${want}), came to at (${cx}, ${cz}) on the ${island} island; hands ${hands}${deck ? `; the bundle on the raft's deck ${deckOk ? 'still aboard' : 'NOT aboard'}` : ''}${apart ? '' : '; NOT apart'}`);
  for (const r of rows) console.log(r[2] === 'lost' ? `       ${r[0]} lost` : `       ${r[0]} ${r[1]}: ${r[2]}, ${r[3]} m from where come to, ${r[4]} m above the sea, on ${r[5]} (${r[6]} m under its middle), sand ${r[7]}, inside ${r[8]}, at (${r[9]}, ${r[10]})`);
  ok = ok && pass;
  return rows.map((r) => [0, 1, 2, 3, 5, 7, 8, 9, 10].map((k) => r[k]).join('|')).join(';');
}

const bundle = (id, h) => `{ var x = things.MakeBundle(${id}, s.transform.position, UnityEngine.Quaternion.identity); things.TakeBy(${id}, 0, ${h}); things.TakeLocally(x, ${h}); ids.Add(${id}); }`;
const take = (id, h) => `{ var x = things.Find(${id}); things.TakeBy(${id}, 0, ${h}); things.TakeLocally(x, ${h}); ids.Add(${id}); }`;
const sail = (h) => `{ var x = things.MakeRolledSail(SailCloth.Own, s.transform.position, UnityEngine.Quaternion.identity); things.TakeBy(x.Id, 0, ${h}); things.TakeLocally(x, ${h}); ids.Add(x.Id); }`;
const newMast = '{ m.Take(); ids.Add(LooseThings.TheNewMast); }';
const forget = (...ids) => evp(`foreach (var id in new[] { ${ids.join(', ')} }) things.Remove(things.Find(id)); return 1;`);

async function strewn() {
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
  console.log(await evp(`${wreckOff} var nb = WashUp.NearestBoat(off); var sh = WashUp.ShallowsNear(1, q); return string.Format(inv, "off the starting island at ({0:0}, {1:0}): the nearest boat {2:0} m, shallows near {3}", q.x, q.y, nb, sh);`));
  await lostHolding('a log', take(0, -1), { wreck: true });
  await lostHolding('the mast', take(4, -1), { wreck: true });
  await lostHolding('nothing', '');
  await lostHolding('a bundle', bundle(900, 0));
  await lostHolding('two bundles, one on the raft\'s deck too', `${bundle(901, 0)} ${bundle(902, 1)}`, { deck: true });
  await forget(990);
  await lostHolding('a torch', take(52, 0));
  await lostHolding('two torches', `${take(52, 0)} ${take(53, 1)}`);
  await lostHolding('a mould', take(60, 0));
  await lostHolding('two moulds', `${take(60, 0)} ${take(61, 1)}`);
  await lostHolding('a rolled sail', sail(0));
  await lostHolding('two rolled sails', `${sail(0)} ${sail(1)}`);
  await lostHolding('a bundle and a torch', `${bundle(903, 0)} ${take(54, 1)}`);
  await lostHolding('the new mast', newMast);
  await forget(900, 901, 902, 903);
  const first = await lostHolding('three: two bundles and the new mast', `${bundle(910, 0)} ${bundle(911, 1)} ${newMast}`);
  await forget(910, 911);
  const again = await lostHolding('the same again', `${bundle(910, 0)} ${bundle(911, 1)} ${newMast}`);
  const same = first === again;
  console.log(`${same ? 'ok  ' : 'NOT '} the same loss twice gives the same: ${same ? 'the same things lost, the rest in the same places' : `\n       ${first}\n       ${again}`}`);
  ok = ok && same;
  if (pictures) {
    mkdirSync(path.resolve(pictures), { recursive: true });
    await evp('SkyInScene.Handed.InScene.ShiftHour(((13f - SkyInScene.Handed.InScene.hour) % 24f + 24f) % 24f); return 1;');
    const mid = 'var near = new System.Collections.Generic.List<UnityEngine.Vector3>(); foreach (var x in things.All) if (x != null && x.State == LooseState.Free && (x.transform.position - w.CameTo).magnitude < 45f) near.Add(x.transform.position); near.Add(m.transform.position); var mid = UnityEngine.Vector3.zero; foreach (var p in near) mid += p; mid /= near.Count; UnityEngine.Vector3 Ground(UnityEngine.Vector3 v) { v.y = w.CameOn.Height(new UnityEngine.Vector2(v.x, v.z)); return v; }';
    for (const [name, stand] of [['strewn-from-where-come-to', 'Ground(w.CameTo)'], ['strewn-near', 'Ground(mid + (w.CameTo - mid).normalized * 7f)']]) {
      await evp(`${mid} var back = ${stand}; var look = mid; s.Strand(back, UnityEngine.Mathf.Atan2(look.x - back.x, look.z - back.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => look); return 1;`);
      await wait(4000);
      const file = path.join(path.resolve(pictures), `${name}.png`);
      await editor.capture(file);
      console.log(`    picture ${file}`);
    }
  }
  const list = 'var all = new System.Collections.Generic.List<string>(); foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Free && (x.transform.position - w.CameTo).magnitude < 45f) all.Add(string.Format(inv, "{0} ({1:0.0}, {2:0.0}, {3:0.0})", x.Kind, x.transform.position.x, x.transform.position.y, x.transform.position.z)); all.Add(string.Format(inv, "mast ({0:0.0}, {1:0.0}, {2:0.0})", m.transform.position.x, m.transform.position.y, m.transform.position.z)); all.Sort(); return string.Join("; ", all);';
  clearEditorSaves();
  try {
    const before = await evp(list);
    await evp('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await wait(1000);
    await evp(`var bun = things.Find(910) ?? things.Find(911); if (bun != null) things.DropAt(bun, bun.transform.position + up * 20f, bun.transform.rotation, UnityEngine.Vector3.zero); m.DropAt(m.transform.position + up * 10f, m.transform.rotation); c.SkipToSea(); return 1;`);
    await wait(1500);
    await evp('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(4000);
    const loaded = await evp(list);
    const same = before === loaded;
    console.log(`${same ? 'ok  ' : 'NOT '} saved after washing up, moved and loaded: the strewn things where they lay\n       before ${before}\n       after  ${loaded}`);
    ok = ok && same;
  } finally {
    clearEditorSaves();
  }
}

let ok = true;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && WashUp.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  if (mode === 'things') await strewn();
  else {
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
  const shallows = `var home = IslandPlan.Home(1); var way = home.villageWay; var at = home.dockFrom; for (float r = 0f; r < 300f; r += 0.5f) { var q = home.dockFrom + way * r + new UnityEngine.Vector2(way.y, -way.x) * 30f; float h = home.Height(q); if (h < -0.6f && h > -1.0f) { at = q; break; } }`;
  ok = await hold('20 m from the raft', 's.Strand(raft.transform.position + raft.transform.right * 20f - up * 1.5f, s.Yaw);', flag('--near', 300),
    'var off = s.transform.position - raft.transform.position; off.y = 0f; if (off.magnitude > 22f) s.Strand(raft.transform.position + off.normalized * 20f - up * 1.5f, s.Yaw);') && ok;
  ok = await hold('hanging on to the raft', 's.Strand(raft.transform.position + raft.transform.right * 2.5f - up * 1.5f, s.Yaw); s.TestHang(false);', flag('--each', 120)) && ok;
  ok = await hold('standing in the village\'s shallows, the raft far off', `${shallows} s.Strand(new UnityEngine.Vector3(at.x, home.Height(at), at.y), s.Yaw);`, flag('--each', 120)) && ok;
  ok = await hold('swimming in the village\'s lagoon, the raft far off', 'var home = IslandPlan.Home(1); var q = home.DockHead + home.villageWay * 25f; s.Strand(new UnityEngine.Vector3(q.x, -1.5f, q.y), s.Yaw);', flag('--each', 120)) && ok;
  ok = await far() && ok;
  }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'washing up: as meant' : 'washing up: NOT as meant');
process.exit(ok ? 0 : 1);
