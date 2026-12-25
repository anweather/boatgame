#!/usr/bin/env node
// The rower and the raft's mast (B322): Play mode in the open Editor, the raft laid 70 m off the village's dock; both oars taken at the rowing place, a hand on each (as the body guard takes them), kneeling and then seated, and rowed ahead and astern stroke after stroke for --seconds each; every frame each bone of one's own body (each as thick as its limb, as the body guard has them) against the mast: the least gap at each, and the bone that came nearest. --film <folder> films each from one's own eyes and from beside.
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { evaluator, fresh, film, wait, stop } from '../../lib/guard.mjs';

const usage = `node tools/measure/boats/rower-mast.mjs [--seconds 12] [--film <folder>]
    "kneeling: the least gap from the mast ... m (bone)", the same seated, then "the least gap ... m"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(option('--seconds', 12));
const filmTo = option('--film', null);
const ev = evaluator('var b = s.boat;');

const watch = `var an = s.Robot != null ? s.Robot.GetComponent<UnityEngine.Animator>() : null; if (an == null) return "no robot figure";
var bones = new System.Collections.Generic.List<(UnityEngine.Transform a, UnityEngine.Transform z, float r, string n)>();
void Bone(UnityEngine.HumanBodyBones x, float r, UnityEngine.HumanBodyBones? to = null) { var t = an.GetBoneTransform(x); var u = to.HasValue ? an.GetBoneTransform(to.Value) : null; if (t != null) bones.Add((t, u, r, x.ToString() + (u != null ? "-" + to.Value : ""))); }
Bone(UnityEngine.HumanBodyBones.Hips, 0.1f); Bone(UnityEngine.HumanBodyBones.Spine, 0.12f); Bone(UnityEngine.HumanBodyBones.Chest, 0.12f); Bone(UnityEngine.HumanBodyBones.UpperChest, 0.12f); Bone(UnityEngine.HumanBodyBones.Neck, 0.05f); Bone(UnityEngine.HumanBodyBones.Head, 0.09f);
foreach (var side in new[] { 0, 1 }) { bool l = side == 0;
  Bone(l ? UnityEngine.HumanBodyBones.LeftShoulder : UnityEngine.HumanBodyBones.RightShoulder, 0.06f);
  Bone(l ? UnityEngine.HumanBodyBones.LeftUpperArm : UnityEngine.HumanBodyBones.RightUpperArm, 0.05f, l ? UnityEngine.HumanBodyBones.LeftLowerArm : UnityEngine.HumanBodyBones.RightLowerArm);
  Bone(l ? UnityEngine.HumanBodyBones.LeftLowerArm : UnityEngine.HumanBodyBones.RightLowerArm, 0.04f);
  Bone(l ? UnityEngine.HumanBodyBones.LeftUpperLeg : UnityEngine.HumanBodyBones.RightUpperLeg, 0.07f, l ? UnityEngine.HumanBodyBones.LeftLowerLeg : UnityEngine.HumanBodyBones.RightLowerLeg);
  Bone(l ? UnityEngine.HumanBodyBones.LeftLowerLeg : UnityEngine.HumanBodyBones.RightLowerLeg, 0.05f, l ? UnityEngine.HumanBodyBones.LeftFoot : UnityEngine.HumanBodyBones.RightFoot);
  Bone(l ? UnityEngine.HumanBodyBones.LeftFoot : UnityEngine.HumanBodyBones.RightFoot, 0.04f); }
bones.Add((s.view.transform, null, 0.1f, "the eyes")); var parts = new System.Collections.Generic.List<(UnityEngine.Transform t, bool round, string n)>();
foreach (var mf in b.transform.Find("Look").GetComponentsInChildren<UnityEngine.MeshFilter>(true)) { var n = mf.name; if (mf.sharedMesh == null || !mf.gameObject.activeInHierarchy) continue; if (n != "Mast") continue; parts.Add((mf.transform, mf.sharedMesh.name == "Cylinder", n)); }
float Depth(UnityEngine.Transform t, bool round, UnityEngine.Vector3 w, float r) { var p = t.InverseTransformPoint(w); var sc = t.lossyScale;
  if (round) { float d = new UnityEngine.Vector2(p.x * sc.x, p.z * sc.z).magnitude; return UnityEngine.Mathf.Min(0.5f * sc.x + r - d, sc.y + r - UnityEngine.Mathf.Abs(p.y) * sc.y); }
  return UnityEngine.Mathf.Min(0.5f * sc.x + r - UnityEngine.Mathf.Abs(p.x) * sc.x, UnityEngine.Mathf.Min(0.5f * sc.y + r - UnityEngine.Mathf.Abs(p.y) * sc.y, 0.5f * sc.z + r - UnityEngine.Mathf.Abs(p.z) * sc.z)); }
var worst = new float[] { -9f }; var what = new string[] { "" }; int frame = -1; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying || s == null || s.boat == null || an == null) { UnityEditor.EditorApplication.update -= f; return; } if (UnityEngine.Time.frameCount == frame) return; frame = UnityEngine.Time.frameCount;
  foreach (var bn in bones) foreach (var k in new[] { 0f, 0.5f }) { if (k > 0f && bn.z == null) continue; var w = bn.z != null ? UnityEngine.Vector3.Lerp(bn.a.position, bn.z.position, k) : bn.a.position;
    foreach (var pt in parts) { float d = Depth(pt.t, pt.round, w, bn.r); if (d > worst[0]) { worst[0] = d; what[0] = bn.n + " in the " + pt.n; } } } };
System.AppDomain.CurrentDomain.SetData("guard.body", (worst, what)); System.AppDomain.CurrentDomain.SetData("guard.bodyf", f); UnityEditor.EditorApplication.update += f; return "watching " + bones.Count + " bones against " + parts.Count + " parts";`;

const read = 'var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("guard.bodyf"); UnityEditor.EditorApplication.update -= f; var w = ((float[], string[]))System.AppDomain.CurrentDomain.GetData("guard.body"); return w.Item1[0].ToString("0.000", inv) + "|" + w.Item2[0];';

async function lay() {
  await ev(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), UnityEngine.Vector3.up);
b.Afloat.MakeFast(null, 0f); b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; s.Board(b, b.transform.TransformPoint(UnityEngine.Vector3.zero)); return 1;`);
  await wait(1500);
}

async function row(forSeconds) {
  const end = Date.now() + forSeconds * 1000;
  let sign = 1;
  while (Date.now() < end) {
    await ev(`s.TestMove(new UnityEngine.Vector2(0f, ${sign}f)); return 1;`);
    await wait(2200);
    sign = -sign;
  }
}

let least = 9;
try {
  await fresh();
  await lay();
  console.log(await ev('var m = b.transform.Find("Look").GetComponentsInChildren<UnityEngine.Transform>(true); UnityEngine.Transform mast = null; foreach (var t in m) if (t.name == "Mast") mast = t; var rp = b.Rowing.Place; return string.Format(inv, "the raft: her mast {0:0.00} m forward of her middle, the rowing place {1:0.00} m", mast != null ? b.transform.InverseTransformPoint(mast.position).z : float.NaN, rp != null ? rp.Rest.z : float.NaN);'));
  for (const seated of [false, true]) {
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
    await wait(500);
    const took = await ev('bool ok = s.TestGrab(0, Grip.Oar); ok &= s.TestGrab(1, Grip.Oar); return ok.ToString();');
    if (seated) { await ev('if (!Rest.Seated(s.Pose)) s.TestRest(); return 1;'); await wait(1500); }
    await wait(1200);
    const said = await ev(watch);
    if (!said.startsWith('watching')) throw new Error(said);
    if (filmTo) await film(path.resolve(filmTo), `rower-${seated ? 'seated' : 'kneeling'}-eyes`, { seconds: 6, during: () => row(6) });
    if (filmTo) await film(path.resolve(filmTo), `rower-${seated ? 'seated' : 'kneeling'}-beside`, { seconds: 6, beside: true, during: () => row(6) });
    await row(seconds);
    const [d, what] = (await ev(read)).split('|');
    const feet = await ev('var f = b.transform.InverseTransformPoint(s.transform.position); return string.Format(inv, "{0:0.00}", f.z);');
    const gap = -Number(d);
    least = Math.min(least, gap);
    console.log(`${seated ? 'seated' : 'kneeling'} at the rowing place (took both oars: ${took}; the feet ${feet} m forward of her middle at the end): the least gap from the mast ${gap >= 0 ? gap.toFixed(3) + ' m' : 'INSIDE it by ' + (-gap).toFixed(3) + ' m'} (${what})`);
    if (seated) { await ev('s.TestJump(); return 1;'); await wait(1200); }
  }
  console.log(`the least gap from the mast through the strokes: ${least.toFixed(3)} m`);
} catch (e) { editor.fail(e); }
finally {
  await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;').catch(() => { });
  await stop();
}
process.exit(least < 0 ? 1 : 0);
