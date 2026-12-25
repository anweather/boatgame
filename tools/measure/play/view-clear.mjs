#!/usr/bin/env node
// The view kept out of the raft and every hull, checked in play (B41, B34): Play mode in the open Editor. In fair weather and in the storm, the player swims at the raft's sides and ends pressing into it, treads water under its deck's edge looking up, hangs on to each side, and climbs aboard; then goes over the side in the storm 3 m off the beam and swims back (B34's case). For each, the share of frames with the view in something as the scripted run measures it (Measure/Probe, a 0.12 m ball at the eyes a frame late), the share with the eyes within 0.12 m of a boat's hull as it is drawn, and the share with the camera's near plane inside a hull as drawn; all must be 0%. With --pictures <folder>: the view in each case.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/view-clear.mjs [--seconds 20] [--only <word>] [--pictures <folder>] [--verbose]
    a table, a line a case: the scripted run's "view in something", the eyes against a hull as drawn, the near
    plane inside a hull, and when it was so (swimming, hanging on, climbing, aboard); then "view clear: as meant"
    or "view clear: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(flag('--seconds', 20));
const only = flag('--only', null);
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var up = UnityEngine.Vector3.up; var inv = System.Globalization.CultureInfo.InvariantCulture;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
var raft = Raft();`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

const watch = `var key = "view-clear watch";
if (System.AppDomain.CurrentDomain.GetData(key) is UnityEngine.Events.UnityAction was) UnityEngine.Application.onBeforeRender -= was;
var n = new int[9];
System.AppDomain.CurrentDomain.SetData("view-clear counts", n);
var least = new float[] { 9f };
System.AppDomain.CurrentDomain.SetData("view-clear least", least);
UnityEngine.Events.UnityAction act = () =>
{
    var cam = UnityEngine.Camera.main; var me = Sailor.Mine;
    if (cam == null || me == null || !UnityEngine.Application.isPlaying) return;
    n[0]++;
    var eye = cam.transform.position;
    float t = UnityEngine.Mathf.Tan(cam.fieldOfView * 0.5f * UnityEngine.Mathf.Deg2Rad);
    float corner = cam.nearClipPlane * UnityEngine.Mathf.Sqrt(1f + t * t * (1f + cam.aspect * cam.aspect));
    float nearest = 9f;
    foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None))
    {
        if (b.Body == null) continue;
        var drawn = UnityEngine.Matrix4x4.TRS(b.transform.position, b.transform.rotation, UnityEngine.Vector3.one);
        var held = UnityEngine.Matrix4x4.TRS(b.Body.position, b.Body.rotation, UnityEngine.Vector3.one);
        var q = (held * drawn.inverse).MultiplyPoint3x4(eye);
        foreach (var col in b.GetComponentsInChildren<UnityEngine.Collider>())
        {
            if (!col.enabled || col.isTrigger || col.attachedRigidbody != b.Body) continue;
            if (col is UnityEngine.MeshCollider mc && !mc.convex) continue;
            nearest = UnityEngine.Mathf.Min(nearest, (q - col.ClosestPoint(q)).magnitude);
        }
    }
    least[0] = UnityEngine.Mathf.Min(least[0], nearest);
    if (me.Swimming) n[8]++;
    if (nearest < 0.12f)
    {
        n[1]++;
        if (me.Aboard) n[4]++; else if (me.Climb > 0f) n[6]++; else if (me.HangingOn != null) n[5]++; else if (me.Swimming) n[3]++; else n[7]++;
    }
    if (nearest < corner) n[2]++;
};
System.AppDomain.CurrentDomain.SetData(key, act);
UnityEngine.Application.onBeforeRender += act;
return 1;`;
const unwatch = 'var key = "view-clear watch"; if (System.AppDomain.CurrentDomain.GetData(key) is UnityEngine.Events.UnityAction was) UnityEngine.Application.onBeforeRender -= was; System.AppDomain.CurrentDomain.SetData(key, null); return 1;';
const counts = 'var n = (int[])System.AppDomain.CurrentDomain.GetData("view-clear counts"); return string.Join(" ", n) + " " + ((float[])System.AppDomain.CurrentDomain.GetData("view-clear least"))[0].ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);';

const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); if (raft != null) { raft.row = 0f; raft.steer = 0f; }';
const skip = (storm) => `c.${storm ? 'SkipToStorm' : 'SkipToSea'}(); raft = Raft(); raft.Sail.set = 0f;`;
const side = (x, z, out) => `var half = HullShape.HalfWidth(raft.design, 0f); var len = raft.design.length * 0.5f; var tr = raft.transform; var at = tr.position + tr.right * (${x} * (half + ${out}f)) + tr.forward * (${z} * (len + ${out}f)) - up * 1.5f;`;
const swim = (x, z) => `${side(x, z, 0.3)} var to = tr.position - at; s.Strand(at, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => Raft().transform.position + up * 0.2f); s.TestMove(new UnityEngine.Vector2(0f, 1f));`;
const underEdge = (x) => `var half = HullShape.HalfWidth(raft.design, 0f); var tr = raft.transform; var at = tr.position + tr.right * (${x} * (half - 0.25f)) - up * 1.5f; s.Strand(at, tr.eulerAngles.y); s.TestLook(() => Raft().transform.position + Raft().transform.right * (${x} * half) + up * 0.4f);`;
const hang = (x, haul) => `${side(x, 0, 0.3)} var to = tr.position - at; s.Strand(at, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => Raft().transform.position + up * 0.4f); s.TestHang(${haul});`;

const cases = [];
for (const storm of [false, true]) {
  const w = storm ? 'storm' : 'fair';
  for (const [name, x, z] of [['starboard side', 1, 0], ['port side', -1, 0], ['bow', 0, 1], ['stern', 0, -1]])
    cases.push({ name: `${w}: swimming at the ${name}`, setup: swim(x, z) });
  cases.push({ name: `${w}: under the deck's edge, starboard`, setup: underEdge(1) });
  cases.push({ name: `${w}: under the deck's edge, port`, setup: underEdge(-1) });
  cases.push({ name: `${w}: hanging on, starboard`, setup: hang(1, false) });
  cases.push({ name: `${w}: hanging on, port`, setup: hang(-1, false) });
  cases.push({ name: `${w}: climbing aboard, starboard`, setup: hang(1, true), until: 's.Aboard' });
  cases.push({ name: `${w}: climbing aboard, port`, setup: hang(-1, true), until: 's.Aboard' });
}
cases.push({ name: 'storm: over the side 3 m off the beam, back aboard (B34)', overboard: true });
cases.push({ name: 'fair: swimming at and under the raft, then aboard (the scripted run\'s scene 8)', setup: 'var tr = raft.transform; s.Strand(tr.position + tr.right * 3f - up * 1.5f, 0f); s.TestLook(() => Raft().transform.position - up * 0.6f); s.TestHaul();' });
cases.push({ name: 'storm: aboard with empty hands (the scripted run\'s scene 7)', setup: '' });

let ok = true;
const rows = [];
async function run(k) {
  await ev(`${skip(k.overboard || k.name.startsWith('storm'))} ${still} return 1;`);
  await wait(1500);
  await ev(still + ' return 1;');
  await ev(watch);
  if (k.overboard) await ev('Probe.Instance.Overboard(true, false, 3f); return 1;');
  else await ev(`${k.setup} Probe.Instance.Begin("${k.name}", UnityEngine.Vector3.zero); Probe.Instance.Hurry(1f, ${seconds}f); return 1;`);
  if (k.overboard) await editor.until('return Probe.Instance.Report().Contains("overboard");', { seconds: 60 });
  const end = Date.now() + (seconds * 6 + 240) * 1000;
  const began = Date.now();
  let shot = !pictures;
  for (;;) {
    await wait(1000);
    if (!shot && Date.now() - began > 5000) {
      await editor.capture(path.resolve(pictures, `${k.name.replace(/[^a-z0-9]+/gi, '-').toLowerCase()}.png`));
      shot = true;
    }
    if (editor.yes(await editor.tryEvaluate('return Probe.Instance.Finished;'))) break;
    if (k.until && editor.yes(await editor.tryEvaluate(`${pre} return ${k.until};`))) { await wait(1500); break; }
    if (Date.now() > end) break;
  }
  const line = await ev('return Probe.Instance.Report();');
  const n = (await ev(counts)).split(' ').map(Number);
  await ev(unwatch);
  const m = /view in something ([0-9.]+)% of frames( \(([^)]*)\))?/.exec(line);
  const probe = m ? Number(m[1]) : NaN;
  const pc = (i) => (n[0] > 0 ? (n[i] * 100) / n[0] : 0);
  const when = [['swimming', 3], ['aboard', 4], ['hanging on', 5], ['climbing', 6], ['other', 7]].filter(([, i]) => n[i] > 0).map(([w, i]) => `${w} ${n[i]}`).join(', ');
  const back = /aboard in (\d+) s|never[^|]*/.exec(line);
  rows.push({ name: k.name, probe, what: m?.[3] ?? '', drawn: pc(1), plane: pc(2), frames: n[0], when, back: back ? back[0] : '', least: n[9], swam: pc(8) });
  if (verbose) console.log('    ' + line);
}

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null' });
  await editor.command('console clear');
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await wait(1500);
  for (const k of cases) {
    if (only && !k.name.includes(only)) continue;
    await run(k);
    const r = rows[rows.length - 1];
    console.log(`${r.name}: in something ${r.probe.toFixed(1)}%${r.what ? ` (${r.what})` : ''} | against a hull as drawn ${r.drawn.toFixed(1)}%${r.when ? ` (${r.when})` : ''} | near plane in a hull ${r.plane.toFixed(1)}% | nearest ${r.least.toFixed(2)} m, swimming ${r.swam.toFixed(0)}% | ${r.frames} frames${r.back ? ` | ${r.back}` : ''}`);
  }
  const all = rows.reduce((a, r) => a + r.frames, 0);
  const mean = (k) => (all > 0 ? rows.reduce((a, r) => a + r[k] * r.frames, 0) / all : 0);
  console.log(`all: in something ${mean('probe').toFixed(2)}% | against a hull as drawn ${mean('drawn').toFixed(2)}% | near plane in a hull ${mean('plane').toFixed(2)}% | ${all} frames`);
  for (const r of rows) ok = ok && r.probe === 0 && r.drawn === 0 && r.plane === 0;
  const climbs = rows.filter((r) => r.name.includes('climbing') || r.name.includes('B34'));
  for (const r of climbs) if (!/aboard in/.test(r.back) && r.name.includes('B34')) { console.log(`NOT  ${r.name}: never aboard`); ok = false; }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  if (errs.length) { console.log(`NOT  errors in the console: ${errs.length} (${String(errs[0]).slice(0, 160)})`); ok = false; }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.tryEvaluate(unwatch);
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'view clear: as meant' : 'view clear: NOT as meant');
process.exit(ok ? 0 : 1);
