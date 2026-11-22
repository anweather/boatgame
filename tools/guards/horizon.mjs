// Guard (B239): the horizon the same with and without a near thing in front of it. The clock held and, for each set of pictures, the game's time stopped (so the sea's foam and the clouds hold still); another player's figure standing 4 m ahead across the horizon, seen from a raft's height 300 m off the village looking out to sea, and the palm nearest the dock (by where its trunk is drawn) seen from 7 m inland looking out, each at noon and at sunset: a picture without it, with it and without it again, and the thing alone on magenta for its outline; the number is how much the sky and sea round its outline differ with it from without it, less what differs between the two without it, at worst (tools/guards/horizon.py; 0 to 255).
import { spawnSync } from 'node:child_process';
import { existsSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { here } from '../lib/machine.mjs';
import { evaluator, fresh } from '../lib/guard.mjs';

const ev = evaluator(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var cam = UnityEngine.Camera.main;`);

async function shot(file) {
  await editor.frames(45);
  if (!(await editor.capture(file))) throw new Error(`no picture taken: ${file}`);
  for (let n = 0; n < 50 && !(existsSync(file) && statSync(file).size > 0); n++) await editor.tryEvaluate('return 1;');
}

function ring(a, b, c, heat, mask) {
  const r = spawnSync(here.python, [path.join(path.dirname(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1')), 'horizon.py'), a, b, c, '0.5', '0.07', heat, mask], { encoding: 'utf8' });
  if (r.status !== 0) throw new Error(`horizon.py: ${(r.stderr || r.stdout).trim().split('\n').pop()}`);
  return JSON.parse(r.stdout);
}

const thing = (what) => (what === 'figure'
  ? 'UnityEngine.GameObject.Find("Guard figure")'
  : '(UnityEngine.GameObject)System.AppDomain.CurrentDomain.GetData("guard.palm")');
const figure = `var body = UnityEngine.GameObject.Find("Guard figure"); RobotBody rb = body != null ? body.GetComponent<RobotBody>() : RobotBody.Make("Guard figure", false, 2); if (rb == null) return "no robot figure";
var at = cam.transform.position + way * 4f; at.y = cam.transform.position.y - 0.1f; rb.Pose(at, UnityEngine.Mathf.Atan2(-way.x, -way.z) * UnityEngine.Mathf.Rad2Deg + 25f, 0f, 0f, false, 0f, null, null); return "figure";`;
const palm = `UnityEngine.LODGroup best = null; float bd = float.MaxValue; UnityEngine.Bounds bb = default; foreach (var lg in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.LODGroup>()) { if (lg.transform.name != "Palm" || !lg.gameObject.scene.IsValid()) continue; var lods = lg.GetLODs(); if (lods.Length == 0 || lods[0].renderers.Length == 0 || lods[0].renderers[0] == null) continue; var bo = lods[0].renderers[0].bounds; foreach (var r in lods[0].renderers) if (r != null) bo.Encapsulate(r.bounds); float d = (bo.center - Village.Instance.DockHead).magnitude; if (d < bd && d > 30f) { bd = d; best = lg; bb = bo; } }
if (best == null) return "none"; var foot = new UnityEngine.Vector3(bb.center.x, 0f, bb.center.z); var at = foot - way * 7f; at.y = home.Height(new UnityEngine.Vector2(at.x, at.z)) + 1.7f; var toPalm = foot - at; toPalm.y = 0f; cam.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(toPalm.normalized, up)); System.AppDomain.CurrentDomain.SetData("guard.palm", best.gameObject); return string.Format(inv, "Palm at ({0:F0}, {1:F0})", bb.center.x, bb.center.z);`;
const seen = (what, on) => `var g = ${thing(what)}; foreach (var r in g.GetComponentsInChildren<UnityEngine.Renderer>(true)) r.enabled = ${on}; return 1;`;
const outline = (what, file) => `var g = ${thing(what)}; var kept = new System.Collections.Generic.List<System.Tuple<UnityEngine.GameObject, int>>(); foreach (var t in g.GetComponentsInChildren<UnityEngine.Transform>(true)) { kept.Add(System.Tuple.Create(t.gameObject, t.gameObject.layer)); t.gameObject.layer = 31; }
var c = new UnityEngine.GameObject("Guard outline camera").AddComponent<UnityEngine.Camera>(); c.CopyFrom(cam); c.enabled = false; c.cullingMask = 1 << 31; c.clearFlags = UnityEngine.CameraClearFlags.SolidColor; c.backgroundColor = UnityEngine.Color.magenta;
var rt = new UnityEngine.RenderTexture(cam.pixelWidth, cam.pixelHeight, 24); c.targetTexture = rt; c.Render();
UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null;
System.IO.File.WriteAllBytes(${JSON.stringify(file)}, UnityEngine.ImageConversion.EncodeToPNG(tex));
foreach (var k in kept) k.Item1.layer = k.Item2; c.targetTexture = null; UnityEngine.Object.Destroy(c.gameObject); UnityEngine.Object.Destroy(tex); rt.Release(); return 1;`;

export default {
  name: 'horizon',
  task: 'B239',
  what: 'the horizon the same with and without a player or a palm in front of it, at noon and at sunset',
  unit: 'of 255',
  editor: true,
  order: 50,
  async run(ctx) {
    await fresh();
    await ev('var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; Sky.Instance.driveSea = false; GameClock.Source = () => 2400.0; return 1;');
    const rows = [];
    let worst = 0;
    try {
      for (const [hour, label] of [[12, 'noon'], [17.9, 'sunset']]) {
        for (const what of ['figure', 'palm']) {
          await ev(`Sky.Instance.SetHour(${hour}f); cam.transform.SetPositionAndRotation(Village.Instance.DockHead + way * 300f + up * 1.7f, UnityEngine.Quaternion.LookRotation(way, up)); cam.fieldOfView = 60f; return 1;`);
          const said = await ev(what === 'figure' ? figure : palm);
          if (said === 'none' || said.startsWith('no ')) { rows.push(`${what} at ${label}: ${said}`); continue; }
          const file = (k) => path.join(ctx.folder, `${what}-${label}-${k}.png`);
          await editor.frames(90);
          await ev('UnityEngine.Time.timeScale = 0f; return 1;');
          await ev(seen(what, false));
          await shot(file('without'));
          await ev(seen(what, true));
          await shot(file('with'));
          await ev(seen(what, false));
          await shot(file('without-again'));
          await ev(seen(what, true));
          await ev(outline(what, file('outline')));
          await ev('UnityEngine.Time.timeScale = 1f; return 1;');
          const r = ring(file('with'), file('without'), file('without-again'), file('heat'), file('outline'));
          if (r.ring === null) { rows.push(`${what} at ${label}: not seen across the horizon`); continue; }
          worst = Math.max(worst, r.ring);
          rows.push(`${what === 'figure' ? 'a player' : `a palm (${said})`} at ${label}: round its outline the horizon differs by ${r.ring.toFixed(2)} on average over the band's own ${r.baseline.toFixed(2)} far from it, ${r.worst} at most, ${r.seen} of ${r.pixels} pixels by more than 8`);
        }
      }
    } finally {
      await ev('UnityEngine.Time.timeScale = 1f; GameClock.Source = null; Sky.Instance.driveSea = true; var body = UnityEngine.GameObject.Find("Guard figure"); if (body != null) UnityEngine.Object.Destroy(body); return 1;');
    }
    return { value: worst, max: 1.0, lines: rows, film: ctx.folder };
  },
};
