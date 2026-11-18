#!/usr/bin/env node
// Looking down at one's own body, checked in play (B84): Play mode in the open Editor, the game begun wrecked. Standing, walking and running on the beach, wading, swimming, carrying a log and the mast, aboard the raft and holding its tiller, carrying a torch on the village's dock and a bundle of flax on its island, each looking straight down (and aboard, down and back over each shoulder): tools/own-view.cs's share of the view that sees into the wrap or the inside of a limb or a held thing, and whether the eyes are in a collider, three times a pose; all must be 0% and none. Then another player's body stood in front, whole (its head, hat and wrap drawn). With --pictures <folder>: the view in each pose.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { root } from './lib/machine.mjs';

const usage = `node tools/looking-down.mjs [--pictures <folder>] [--only <pose,...>] [--verbose]
    a line a pose, then "looking down: as meant" or "looking down: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const only = flag('--only', null)?.split(',');
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const measure = readFileSync(path.join(root, 'tools', 'own-view.cs'), 'utf8');

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var things = LooseThings.Instance; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var plan = IslandPlan.Wreck(c.seed);
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
var way = Flat(c.Site - c.Camp).normalized;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash) return b; return null; }
int Part(int kind) { for (int i = 0; i < c.PartCount; i++) if (c.PartKind(i) == kind && c.PartPlace(i).w == 0f) return i; return -1; }
UnityEngine.Vector3? Down() { var f = Flat(cam.forward); if (f.sqrMagnitude < 1e-4f) f = s.transform.forward; return cam.position + f.normalized * 0.2f - up * 10f; }
UnityEngine.Vector3 Sea(float deep) { for (float d = 0f; d < 200f; d += 0.5f) { var p = c.Site + way * d; if (plan.Height(new UnityEngine.Vector2(p.x, p.z)) < -deep) return new UnityEngine.Vector3(p.x, -deep, p.z); } return c.Site + way * 30f; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
async function picture(name) {
  if (!pictures) return;
  await gizmos(false);
  await wait(600);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  await editor.capture(file);
  console.log(`    picture ${file}`);
}

const reset = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';
const poses = [
  { name: 'standing', set: `${reset} s.Strand(c.Camp, Yaw(way)); s.TestLook(Down);` },
  { name: 'walking', set: `${reset} s.Strand(c.Camp - way * 6f, Yaw(way)); s.TestLook(Down); s.TestMove(new UnityEngine.Vector2(0f, 1f));`, settle: 500 },
  { name: 'running', set: `${reset} s.Strand(c.Camp - way * 6f, Yaw(-way)); s.TestLook(Down); s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestRun(true);`, settle: 500 },
  { name: 'carrying-log', take: 1, set: `${reset} s.TestLookAndHold(Down);` },
  { name: 'carrying-mast', take: 2, set: `${reset} s.TestLookAndHold(Down);` },
  { name: 'wading', set: `${reset} if (s.Carrying != 0) s.TestClose(false); var at = Sea(0.7f); s.Strand(at, Yaw(way)); s.TestLook(Down);`, settle: 1500 },
  { name: 'swimming', set: `${reset} var at = Sea(2.5f) + way * 4f; s.Strand(at, Yaw(way)); s.TestLook(Down); s.TestMove(new UnityEngine.Vector2(0f, 1f));`, settle: 2000 },
  { name: 'aboard', raft: true, set: `${reset} var r = Raft(); s.Board(r, r.transform.position); s.TestLook(Down);`, settle: 1500 },
  { name: 'steering', raft: true, set: `${reset} s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero);`, then: 's.TestLookAndHold(Down);', settle: 1500 },
  { name: 'steering-back-left', raft: true, set: 's.TestLookAndHold(() => cam.position - Raft().transform.forward * 10f - Raft().transform.right * 4f);' },
  { name: 'steering-back-right', raft: true, set: 's.TestLookAndHold(() => cam.position - Raft().transform.forward * 10f + Raft().transform.right * 4f);' },
  { name: 'carrying-torch', torch: true },
  { name: 'carrying-flax', flax: true },
];

const rows = [];
async function sample(name) {
  const said = [];
  for (let k = 0; k < 3; k++) {
    said.push(editor.text(await editor.evaluate(measure, { timeoutSeconds: 120 })));
    await wait(350);
  }
  const num = (line, key) => Number((line.match(new RegExp(`${key} (-?[0-9.]+)`)) ?? [0, NaN])[1]);
  const into = Math.max(...said.map((l) => num(l, 'into the wrap')));
  const inside = Math.max(...said.map((l) => num(l, 'inside')));
  const body = said.map((l) => num(l, 'body')).reduce((a, b) => a + b, 0) / said.length;
  const near = Math.min(...said.map((l) => num(l, 'near')).filter((n) => n >= 0));
  const worst = said.map((l) => l.split(' | ').pop()).find((w) => w !== 'clear') ?? 'clear';
  const solid = said.map((l) => (l.match(/in something ([^|]+) \|/) ?? [0, '?'])[1].trim()).find((w) => w !== 'no') ?? 'no';
  rows.push({ name, into, inside, body, near, worst, solid, pitch: num(said[0], 'pitch') });
  if (verbose || !/^into/.test(said[0])) console.log(`    ${said.join('\n    ')}`);
  return { into, inside };
}

const want = (p) => !only || only.includes(p.name);

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null && Sailor.Mine != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.command('console clear');
  await editor.evaluate('Sky.Instance.SetHour(10f); return 1;');
  check(editor.yes(await editor.evaluate('return Sailor.Mine.Robot != null;')), 'one\'s own body is the dressed figure (the robot figure is in Assets/Starter Assets)');
  await wait(1500);

  let rafted = false;
  for (const p of poses) {
    if (!want(p)) continue;
    if (p.take) {
      await ev(`${reset} s.TestLook(() => null); return 1;`);
      await wait(800);
      await ev(`var part = Part(${p.take}); var pp = (UnityEngine.Vector3)c.PartPlace(part); var inland = Flat(c.Camp - pp).normalized; var at = pp + inland * 1.3f; at.y = UnityEngine.Mathf.Max(pp.y, 0f); s.Strand(at, Yaw(-inland)); s.TestLook(() => (UnityEngine.Vector3)c.PartPlace(part)); return 1;`);
      await wait(800);
      await ev('s.TestClose(true); return 1;');
      await wait(800);
      check(Number(await ev('return s.Carrying;')) === p.take, `${p.name}: taken up`);
    }
    if (p.raft && !rafted) {
      await ev(`${reset} if (s.Carrying != 0) s.TestClose(false); c.SkipToRaft(); return 1;`);
      await wait(1500);
      rafted = true;
    }
    if (p.torch) {
      await ev(`${reset} s.TestLook(() => null); return 1;`);
      await editor.evaluate('var v = Village.Instance; var t = Torch.All[0]; var p = t.transform.position; var to = p - v.DockHead; to.y = 0f; to.Normalize(); var feet = p - to * 0.9f; feet.y = v.DockHead.y; Sailor.Mine.Strand(feet, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); Sailor.Mine.TestLook(() => Torch.All[0].transform.position); return 1;');
      await editor.until('return Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the village built' });
      await wait(1200);
      await ev('s.TestHands(true, false); return 1;');
      await wait(900);
      check(/Held/.test(await ev('return Torch.All[0].Thing.State.ToString();')), `${p.name}: the dock's torch taken`);
      await ev('s.TestLookAndHold(Down); return 1;');
    }
    if (p.flax) {
      await ev(`${reset} s.TestHands(false, false); s.TestLook(() => null); c.SkipToFlax(); return 1;`);
      await editor.until(`${pre} return Islands.Instance.Ready && FlaxStand.All.Count > 0 && (s.transform.position - c.FlaxStandAt).magnitude < 200f;`, { seconds: 120, what: 'the flax island built' });
      await wait(1500);
      const nearest = 'FlaxStand st = null; foreach (var x in FlaxStand.All) if (x.Left > 0 && (st == null || (x.transform.position - c.FlaxStandAt).sqrMagnitude < (st.transform.position - c.FlaxStandAt).sqrMagnitude)) st = x; var isle = Flax.FirstIsland(c.seed);';
      await ev(`${nearest} var to = Flat(st.transform.position - s.transform.position).normalized; var at = st.transform.position - to * 1.3f; at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); s.Strand(at, Yaw(to)); s.TestLook(() => st.Look); return 1;`);
      await wait(800);
      await ev('s.TestHands(true, false); return 1;');
      await wait(900);
      check(await ev('return things.InHand(0) != null && s.Laden[0] ? "yes" : "no";') === 'yes', `${p.name}: a bundle pulled`);
      await ev('s.TestLookAndHold(Down); return 1;');
    }
    if (p.set) await ev(`${p.set} return 1;`);
    if (p.then) { await wait(800); await ev(`${p.then} return 1;`); }
    await wait(p.settle ?? 900);
    await sample(p.name);
    await picture(p.name);
    if (p.name === 'standing') {
      const waist = 'var w = s.Robot.transform.GetComponentsInChildren<UnityEngine.MeshRenderer>(true); foreach (var r in w) if (r.name == "Waist") r.enabled = ';
      if (await ev(`${waist} false; return w.Length;`)) {
        await wait(300);
        const open = await sample('standing, the waist hidden');
        rows.pop();
        await ev(`${waist} true; return 1;`);
        check(open.into > 1, `the measure sees into the wrap with the waist hidden: ${open.into.toFixed(2)}% of the view`);
      }
    }
  }

  console.log('\n| pose | pitch | into the wrap | inside | body in view | nearest face | view in something | worst |');
  console.log('|---|---|---|---|---|---|---|---|');
  for (const r of rows) console.log(`| ${r.name} | ${r.pitch} | ${r.into.toFixed(2)}% | ${r.inside.toFixed(2)}% | ${r.body.toFixed(1)}% | ${r.near.toFixed(3)} m | ${r.solid} | ${r.worst} |`);
  console.log('(the most of three frames a pose; "body in view" their mean)\n');
  for (const r of rows) check(r.into === 0 && r.inside === 0 && r.solid === 'no', `${r.name}: nothing seen from inside (into the wrap ${r.into.toFixed(2)}%, inside ${r.inside.toFixed(2)}%, the eyes in something: ${r.solid})`);
  const legs = rows.filter((r) => ['standing', 'walking', 'running', 'aboard'].includes(r.name));
  check(legs.every((r) => r.body > 3), `one's own body still in view looking down: ${legs.map((r) => `${r.name} ${r.body.toFixed(1)}%`).join(', ')}`);

  if (!only) {
    const other = await ev('var o = RobotBody.Make("Crew test", false, 1); var at = cam.position + Flat(cam.forward).normalized * 3f; o.Pose(at, Yaw(-Flat(cam.forward)), 0f, 0f, false, 0f, null, null); s.TestLook(() => at - up * 0.6f); int n = 0; foreach (var r in o.GetComponentsInChildren<UnityEngine.Renderer>()) if (r.enabled && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly) n++; var head = o.GetComponent<UnityEngine.Animator>().GetBoneTransform(UnityEngine.HumanBodyBones.Head); var names = new System.Collections.Generic.List<string>(); foreach (var r in o.GetComponentsInChildren<UnityEngine.MeshRenderer>()) names.Add(r.name); names.Sort(); return string.Format(inv, "{0} drawn, head {1:0.00}, {2}", n, head.localScale.x, string.Join(" ", names));');
    check(/head 1\.00/.test(other) && /Hat/.test(other) && /Wrap/.test(other) && !/Waist/.test(other), `another player's body, whole: ${other}`);
    await wait(900);
    await picture('another-player');
    await ev('UnityEngine.Object.Destroy(UnityEngine.GameObject.Find("Crew test")); return 1;');
  }

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (pictures) await gizmos(true).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'looking down: as meant' : 'looking down: NOT as meant');
process.exit(ok ? 0 : 1);
