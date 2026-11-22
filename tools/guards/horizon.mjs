// Guard (B239): the horizon the same with and without a near thing in front of it. The clock held, the view from a raft's height 300 m off the village looking out to sea, another player's figure standing 4 m ahead across the horizon, at noon and at sunset (a palm is not yet framed: the palm found by name is not where its trunk is drawn; the golden views' palm-noon and palm-sunset watch the palms' horizon by eye): a picture without it, with it and without it again; the number is how much the sky and sea round its outline differ with it from without it, less what differs between the two without it, at worst (tools/guards/horizon.py; 0 to 255).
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

function ring(a, b, c, heat) {
  const r = spawnSync(here.python, [path.join(path.dirname(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1')), 'horizon.py'), a, b, c, '0.5', '0.07', heat], { encoding: 'utf8' });
  if (r.status !== 0) throw new Error(`horizon.py: ${(r.stderr || r.stdout).trim().split('\n').pop()}`);
  return JSON.parse(r.stdout);
}

const figure = `var body = UnityEngine.GameObject.Find("Guard figure"); RobotBody rb = body != null ? body.GetComponent<RobotBody>() : RobotBody.Make("Guard figure", false, 2); if (rb == null) return "no robot figure";
var at = cam.transform.position + way * 4f; at.y = cam.transform.position.y - 0.1f; rb.Pose(at, UnityEngine.Mathf.Atan2(-way.x, -way.z) * UnityEngine.Mathf.Rad2Deg + 25f, 0f, 0f, false, 0f, null, null); return "figure";`;
const palm = `UnityEngine.Transform best = null; float bd = float.MaxValue; foreach (var lg in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.LODGroup>()) { var t = lg.transform; if (t.name != "Palm" || !t.gameObject.scene.IsValid()) continue; var p = t.position; float d = (p - Village.Instance.DockHead).magnitude; if (d < bd && d > 30f) { bd = d; best = t; } }
if (best == null) return "none"; var b = best.position; var at = b - way * 7f; at.y = home.Height(new UnityEngine.Vector2(at.x, at.z)) + 1.7f; var toPalm = b - at; toPalm.y = 0f; cam.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(toPalm.normalized, up)); System.AppDomain.CurrentDomain.SetData("guard.palm", best.gameObject); return "Palm";`;
const seen = (what, on) => (what === 'figure'
  ? `var body = UnityEngine.GameObject.Find("Guard figure"); foreach (var r in body.GetComponentsInChildren<UnityEngine.Renderer>(true)) r.enabled = ${on}; return 1;`
  : `var g = (UnityEngine.GameObject)System.AppDomain.CurrentDomain.GetData("guard.palm"); foreach (var r in g.GetComponentsInChildren<UnityEngine.Renderer>(true)) r.enabled = ${on}; return 1;`);

export default {
  name: 'horizon',
  task: 'B239',
  what: 'the horizon the same with and without a player in front of it, at noon and at sunset',
  unit: 'of 255',
  editor: true,
  order: 50,
  async run(ctx) {
    await fresh();
    await ev('var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; Sky.Instance.driveSea = false; GameClock.Source = () => 2400.0; return 1;');
    const rows = [];
    let worst = 0;
    for (const [hour, label] of [[12, 'noon'], [17.9, 'sunset']]) {
      for (const what of ['figure']) {
        await ev(`Sky.Instance.SetHour(${hour}f); cam.transform.SetPositionAndRotation(Village.Instance.DockHead + way * 300f + up * 1.7f, UnityEngine.Quaternion.LookRotation(way, up)); cam.fieldOfView = 60f; return 1;`);
        const said = await ev(what === 'figure' ? figure : palm);
        if (said === 'none' || said.startsWith('no ')) { rows.push(`${what} at ${label}: ${said}`); continue; }
        const a = path.join(ctx.folder, `${what}-${label}-with.png`), b = path.join(ctx.folder, `${what}-${label}-without.png`), c = path.join(ctx.folder, `${what}-${label}-without-again.png`);
        await ev(seen(what, false));
        await shot(b);
        await ev(seen(what, true));
        await shot(a);
        await ev(seen(what, false));
        await shot(c);
        await ev(seen(what, true));
        const r = ring(a, b, c, path.join(ctx.folder, `${what}-${label}-heat.png`));
        if (r.ring === null) { rows.push(`${what} at ${label}: not seen across the horizon`); continue; }
        worst = Math.max(worst, r.ring);
        rows.push(`${what === 'figure' ? 'a player' : `a palm (${said})`} at ${label}: round its outline the horizon differs by ${r.ring.toFixed(2)} on average over the band's own ${r.baseline.toFixed(2)} far from it, ${r.worst} at most, over ${r.pixels} pixels`);
      }
    }
    await ev('GameClock.Source = null; Sky.Instance.driveSea = true; var body = UnityEngine.GameObject.Find("Guard figure"); if (body != null) UnityEngine.Object.Destroy(body); return 1;');
    return { value: worst, max: 1.0, lines: rows, film: ctx.folder };
  },
};
