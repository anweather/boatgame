// Guard (B241): one's own body never inside the raft (its logs and beams), its mast or its yard, holding and working each hold (the tiller, both oars, the sheet, the halyard, the anchor's line, the horn) kneeling, and the tiller and the oars seated; the number is how deep the body went into any of them at worst, each part of it taken as thick as it is (the chest 0.12 m round its bone, an arm 0.05).
import * as editor from '../../lib/editor.mjs';
import { evaluator, fresh, film } from '../../lib/guard.mjs';

const holds = [['Tiller'], ['Oar', 'Oar'], ['Sheet'], ['Halyard'], ['Anchor'], ['Horn']];
const seatedHolds = [['Tiller'], ['Oar', 'Oar']];
const work = { Sheet: -1, Halyard: 1, Anchor: 1, Horn: 0 };
const push = (h, sign) => (h[0] === 'Tiller' ? `${sign}f, 0f` : `0f, ${sign * (work[h[0]] ?? 1)}f`);
const name = (h) => h.map((g) => g.toLowerCase()).join('+');
const ev = evaluator('var b = s.boat;');
const clock = async () => Number(await ev('return GameClock.Time.ToString("0.000", inv);'));
const play = async (seconds) => { const t = await clock(); await editor.until(`return GameClock.Time >= ${(t + seconds).toFixed(3)}f;`, { seconds: seconds * 30 + 60, every: 100, what: `${seconds} s of play` }); };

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
var parts = new System.Collections.Generic.List<(UnityEngine.Transform t, bool round, string n)>();
foreach (var mf in b.transform.Find("Look").GetComponentsInChildren<UnityEngine.MeshFilter>(true)) { var n = mf.name; if (mf.sharedMesh == null || !mf.gameObject.activeInHierarchy) continue; if (n.StartsWith("Logs ") || !(n.StartsWith("Log") || n == "Cross beam" || n == "Mast" || n == "Yard")) continue; parts.Add((mf.transform, mf.sharedMesh.name == "Cylinder", n)); }
var kit = new System.Collections.Generic.List<(UnityEngine.Transform t, BuiltParts.Part p, string n)>(); var drawnLogs = b.transform.Find("Look")?.Find("Logs");
if (drawnLogs != null) foreach (var p in RaftParts.Hull(new RaftParts.Raft(b.design.length, b.design.beam, b.design.depth))) if (p.kind == BuiltParts.Kind.Keel || p.kind == BuiltParts.Kind.Beam) kit.Add((drawnLogs, p, p.kind == BuiltParts.Kind.Keel ? "Logs log" : "Logs beam"));
float KitDepth(UnityEngine.Transform t, BuiltParts.Part pt, UnityEngine.Vector3 w, float r) { var q = UnityEngine.Quaternion.Inverse(pt.turn) * (t.InverseTransformPoint(w) - pt.at); var h = pt.size * 0.5f;
  if (pt.shape == BuiltParts.Shape.Box) return UnityEngine.Mathf.Min(h.x + r - UnityEngine.Mathf.Abs(q.x), UnityEngine.Mathf.Min(h.y + r - UnityEngine.Mathf.Abs(q.y), h.z + r - UnityEngine.Mathf.Abs(q.z)));
  return UnityEngine.Mathf.Min(h.x + r - new UnityEngine.Vector2(q.x, q.y).magnitude, h.z + r - UnityEngine.Mathf.Abs(q.z)); }
float Depth(UnityEngine.Transform t, bool round, UnityEngine.Vector3 w, float r) { var p = t.InverseTransformPoint(w); var sc = t.lossyScale;
  if (round) { float d = new UnityEngine.Vector2(p.x * sc.x, p.z * sc.z).magnitude; return UnityEngine.Mathf.Min(0.5f * sc.x + r - d, sc.y + r - UnityEngine.Mathf.Abs(p.y) * sc.y); }
  return UnityEngine.Mathf.Min(0.5f * sc.x + r - UnityEngine.Mathf.Abs(p.x) * sc.x, UnityEngine.Mathf.Min(0.5f * sc.y + r - UnityEngine.Mathf.Abs(p.y) * sc.y, 0.5f * sc.z + r - UnityEngine.Mathf.Abs(p.z) * sc.z)); }
var worst = new float[] { -9f }; var what = new string[] { "" }; int frame = -1; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying || s == null || s.boat == null || an == null) { UnityEditor.EditorApplication.update -= f; return; } if (UnityEngine.Time.frameCount == frame) return; frame = UnityEngine.Time.frameCount;
  foreach (var bn in bones) foreach (var k in new[] { 0f, 0.5f }) { if (k > 0f && bn.z == null) continue; var w = bn.z != null ? UnityEngine.Vector3.Lerp(bn.a.position, bn.z.position, k) : bn.a.position;
    foreach (var pt in parts) { float d = Depth(pt.t, pt.round, w, bn.r); if (d > worst[0]) { worst[0] = d; what[0] = bn.n + " in the " + pt.n; } }
    foreach (var kp in kit) { float d = KitDepth(kp.t, kp.p, w, bn.r); if (d > worst[0]) { worst[0] = d; what[0] = bn.n + " in the " + kp.n; } } } };
System.AppDomain.CurrentDomain.SetData("guard.body", (worst, what)); System.AppDomain.CurrentDomain.SetData("guard.bodyf", f); UnityEditor.EditorApplication.update += f; return "watching " + bones.Count + " bones against " + (parts.Count + kit.Count) + " parts";`;

const read = 'var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("guard.bodyf"); UnityEditor.EditorApplication.update -= f; var w = ((float[], string[]))System.AppDomain.CurrentDomain.GetData("guard.body"); return w.Item1[0].ToString("0.000", inv) + "|" + w.Item2[0];';

async function lay() {
  await ev(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), UnityEngine.Vector3.up);
b.Afloat.MakeFast(null, 0f); b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; s.Board(b, b.transform.TransformPoint(UnityEngine.Vector3.zero)); return 1;`);
  await play(1.5);
}

async function take(h) {
  await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  if (h[0] === 'Halyard') await ev('if (b.Sail != null) b.Sail.set = 0.2f; return 1;');
  if (h[0] === 'Anchor') await ev('if (b.Anchor != null) b.Anchor.Stow(); return 1;');
  await play(0.5);
  return editor.yes(await ev(`bool ok = true; ${h.map((g, i) => `ok &= s.TestGrab(${i}, Grip.${g});`).join(' ')} s.TestMove(new UnityEngine.Vector2(${push(h, 1)})); return ok;`));
}

async function worked(h, seconds) {
  const end = (await clock()) + seconds;
  let sign = 1;
  while ((await clock()) < end) {
    await play(Math.min(1.2, Math.max(0.05, end - (await clock()))));
    if (h[0] !== 'Halyard' && h[0] !== 'Anchor') { sign = -sign; await ev(`s.TestMove(new UnityEngine.Vector2(${push(h, sign)})); return 1;`); }
  }
}

async function measure(h, seated) {
  if (!(await take(h))) return { hold: `${name(h)}${seated ? ' seated' : ''}`, depth: NaN, what: 'not taken' };
  if (seated) { await ev('if (!Rest.Seated(s.Pose)) s.TestRest(); return 1;'); await play(1.5); }
  await play(1.5);
  const said = await ev(watch);
  if (!said.startsWith('watching')) throw new Error(said);
  await worked(h, 5);
  const [d, what] = (await ev(read)).split('|');
  if (seated) { await ev('s.TestJump(); return 1;'); await play(1.2); }
  return { hold: `${name(h)}${seated ? ' seated' : ''}`, depth: Number(d), what };
}

export default {
  name: 'body',
  task: 'B241',
  what: "one's own body clear of the raft, its mast and its yard at every hold, worked",
  unit: 'm',
  editor: true,
  order: 10,
  async run(ctx) {
    await fresh();
    await lay();
    const rows = [];
    for (const h of holds) rows.push(await measure(h, false));
    for (const h of seatedHolds) rows.push(await measure(h, true));
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
    const taken = rows.filter((r) => !Number.isNaN(r.depth));
    const worst = taken.reduce((a, r) => (r.depth > a.depth ? r : a), { depth: -9 });
    ctx.worst = worst;
    return {
      value: Math.max(0, worst.depth),
      max: 0.03,
      pass: taken.length === rows.length,
      lines: rows.map((r) => `${r.hold}: ${Number.isNaN(r.depth) ? r.what : r.depth > 0 ? `${r.depth.toFixed(3)} m deep (${r.what})` : `clear by ${(-r.depth).toFixed(3)} m`}`),
    };
  },
  async film(ctx) {
    const hold = ctx.worst?.hold ?? 'halyard';
    const h = [...holds, ...seatedHolds].find((x) => hold.startsWith(name(x))) ?? ['Halyard'];
    await take(h);
    if (hold.endsWith('seated')) { await ev('if (!Rest.Seated(s.Pose)) s.TestRest(); return 1;'); await play(1.5); }
    await play(1.5);
    return film(ctx.folder, `body-${hold.replace(/\W+/g, '-')}-beside`, { seconds: 6, beside: true, during: () => worked(h, 6) });
  },
};
