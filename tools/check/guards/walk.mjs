// Guard (B245): walking not slowed by grass, and at most 5% up the hill (the user, 2026-11-22, in place of 15%), and the path clear of grass. The player walks the flat path leaving the village (the pace to keep), then straight up the hill through the grass to the shrine, then up the path itself; the number is the walking pace the footing gives on either climb (Sailor.Going, a sample every quarter second while moving; the slowest tenth left out as steps and edges), against the flat path's. Also how much of the path's worn width the grass is drawn over (GrassPlan.Clear under 0.95), which must be none.
import { evaluator, fresh, film, wait } from '../../lib/guard.mjs';

const ev = evaluator(`var plan = IslandPlan.Home(Islands.Instance.seed); var path = plan.path;
UnityEngine.Vector3 On(UnityEngine.Vector2 xz) => new UnityEngine.Vector3(xz.x, plan.Height(xz) + 0.05f, xz.y);
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;`);

const where = async () => (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000}", GameClock.Time, p.x, p.z, s.Going);')).split(' ').map(Number);

async function flat() {
  await ev('var at = On(path.Start); var to = path.points[6] - path.points[0]; to.y = 0f; s.Strand(at, Yaw(to)); var ahead = at + to.normalized * 60f + up * 1.6f; s.TestLook(() => ahead); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(600);
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(400);
  const a = await where();
  await wait(1500);
  const b = await where();
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  return Math.hypot(b[1] - a[1], b[2] - a[2]) / (b[0] - a[0]);
}

async function climb(byPath, seconds = 120) {
  await ev(`${byPath ? 'var at = path.points[0]; at.y = plan.Height(path.Start) + 0.05f;' : 'int mid = path.points.Count / 2; var m = path.points[mid]; var aside = path.Side(mid); var at = On(new UnityEngine.Vector2(m.x, m.z) + aside * 12f);'} var to = path.top - at; to.y = 0f; s.Strand(at, Yaw(to)); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;`);
  await wait(800);
  await ev(`${byPath ? 'int along = 0; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f);' : 'var top = path.top + up * 1.4f; s.TestLook(() => top);'} s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  const top = (await ev('return string.Format(inv, "{0:0.000} {1:0.000}", path.top.x, path.top.z);')).split(' ').map(Number);
  const trail = [];
  let sidesteps = 0, aside = 0;
  const end = Date.now() + seconds * 1000;
  while (Date.now() < end) {
    await wait(250);
    const p = await where();
    const back = trail.findLast((q) => p[0] - q[0] >= 1.5);
    trail.push(p);
    if (Math.hypot(p[1] - top[0], p[2] - top[1]) < 6) break;
    if (back && Math.hypot(p[1] - back[1], p[2] - back[2]) < 0.4 && p[0] >= aside) {
      if (++sidesteps > 12) break;
      aside = p[0] + 2.5;
      await ev(`s.TestMove(new UnityEngine.Vector2(${sidesteps % 2 ? 1 : -1}f, 0.2f)); return 1;`);
      await wait(1000);
      await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
    }
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => null); return 1;');
  const moving = trail.filter((p, i) => i > 0 && Math.hypot(p[1] - trail[i - 1][1], p[2] - trail[i - 1][2]) / Math.max(1e-3, p[0] - trail[i - 1][0]) > 0.1);
  const paces = moving.map((p) => p[3]).sort((a, b) => a - b);
  return { going: paces.length ? paces[Math.floor(paces.length * 0.1)] : NaN, sidesteps, reached: trail.length > 0 && Math.hypot(trail.at(-1)[1] - top[0], trail.at(-1)[2] - top[1]) < 6 };
}

export default {
  name: 'walk',
  task: 'B245',
  what: 'walking up the hill and through the grass at least 95% of the flat path\'s pace; no grass on the path',
  unit: 'of the path',
  editor: true,
  order: 20,
  async run(ctx) {
    await fresh();
    if ((await ev('return path == null ? "none" : "path";')) !== 'path') throw new Error('no hill path on the home island');
    await ev('s.Strand(On(path.Start), 0f); return 1;');
    await wait(3000);
    const grass = (await ev(`int n = 0, on = 0; for (int i = 0; i + 1 < path.points.Count; i++) { var a = new UnityEngine.Vector2(path.points[i].x, path.points[i].z); var b2 = new UnityEngine.Vector2(path.points[i + 1].x, path.points[i + 1].z); var d = b2 - a; var across = new UnityEngine.Vector2(-d.y, d.x).normalized;
  for (float t = 0f; t < 1f; t += 0.25f) for (float k = -1f; k <= 1f; k += 0.5f) { var p = a + d * t + across * k * HillPath.Worn * 0.9f; n++; if (GrassPlan.Clear(plan, p) > 0.05f) on++; } } return n + " " + on;`)).split(' ').map(Number);
    const pace = await flat();
    const pathGoing = Number(await ev('return s.Going.ToString(inv);'));
    const straight = await climb(false);
    const byPath = await climb(true);
    const share = Math.min(straight.going, byPath.going) / pathGoing;
    const grassShare = grass[1] / grass[0];
    ctx.which = straight.going <= byPath.going ? 'straight' : 'path';
    return {
      value: share,
      min: 0.95,
      pass: grassShare === 0,
      lines: [
        `the flat path: ${pace.toFixed(2)} m/s, its footing ${pathGoing.toFixed(2)} of the walking pace`,
        `straight up the grassy hillside: the pace at its slowest but a tenth ${straight.going.toFixed(2)} (${(straight.going / pathGoing).toFixed(2)} of the path's)${straight.reached ? '' : ', did not reach the top'}, ${straight.sidesteps} sidesteps round things`,
        `up the path: the pace at its slowest but a tenth ${byPath.going.toFixed(2)} (${(byPath.going / pathGoing).toFixed(2)} of the flat path's)${byPath.reached ? '' : ', did not reach the top'}`,
        `grass drawn on the path's worn width: ${(grassShare * 100).toFixed(1)}% of ${grass[0]} points (none allowed)`,
      ],
    };
  },
  async film(ctx) {
    await ev('var at = path.points[0]; at.y = plan.Height(path.Start) + 0.05f; s.Strand(at, 0f); s.TestMove(UnityEngine.Vector2.zero); return 1;');
    await wait(800);
    await ev(`${ctx.which === 'path' ? 'int along = 0; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f);' : 'var top = path.top + up * 1.4f; s.TestLook(() => top);'} s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
    await wait(8000);
    const f = await film(ctx.folder, `walk-${ctx.which}-eyes`, { seconds: 8 });
    await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
    return f;
  },
};
