// Guard (B240): a jump off the raft's side sends you overboard (a dive, or swimming) only into water at least 1.5 m deep; in the shallows it is a hop down onto your feet. The raft is laid off the village at two fixed spots the seed's ground gives (T49): one where a jump toward the shore comes down in water 0.3 to 0.9 m deep (the raft anchored where it is laid on 1.5 m of line and laid again, up to five times, until the water 0.5 to 3.5 m off the side one stands at is so), one where a jump out to sea comes down in water over 2.5 m deep anywhere up to 8 m off, and alongside the dock's head (out to sea), and the player jumps off that side; the number is the shallowest water a jump sent you overboard into (the deep water's when only it did), and a jump in deep water must still go overboard.
import * as editor from '../../lib/editor.mjs';
import { evaluator, fresh, film, wait } from '../../lib/guard.mjs';

const ev = evaluator(`var c = Castaway.Instance; var v = Village.Instance; var plan = IslandPlan.Home(v.seed); float sea = SeaInScene.Handed.InScene != null ? SeaInScene.Handed.InScene.level : 0f;
var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x);
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>();
float Depth(UnityEngine.Vector3 p) => sea - plan.Height(new UnityEngine.Vector2(p.x, p.z));`);

async function spots() {
  const said = await ev(`var sb = new System.Text.StringBuilder(); foreach (bool deep in new[] { false, true }) { var found = UnityEngine.Vector3.zero; bool got = false;
  bool Shallow(UnityEngine.Vector3 p) { for (float k = -2f; k <= 1.5f; k += 0.5f) if (Depth(p - way * k) < 0.7f) return false; for (float k = 2f; k <= 6f; k += 0.5f) { float d = Depth(p - way * k); if (d < 0.3f || d > 0.9f) return false; } return true; }
  bool Deep(UnityEngine.Vector3 p) { for (float k = 0f; k <= 8f; k += 0.5f) if (Depth(p + way * k) < 2.5f) return false; return true; }
  foreach (float off in new[] { 30f, -30f, 45f, -45f, 60f, -60f, 80f, -80f, 15f, -15f }) { for (float d = 0f; d < 400f && !got; d += 0.5f) { var p = v.DockHead - way * 60f + way * d + side * off; if (deep ? Deep(p) : Shallow(p)) { found = p; got = true; } } if (got) break; }
  sb.Append(got ? string.Format(inv, "{0:0.00},{1:0.00};", found.x, found.z) : "none;"); } return sb.ToString();`);
  return said.split(';').filter(Boolean);
}

const band = 'float lo = 99f, hi = -99f; for (float k = 0.5f; k <= 3.5f; k += 0.25f) { float d = Depth(s.transform.position - way * k); lo = UnityEngine.Mathf.Min(lo, d); hi = UnityEngine.Mathf.Max(hi, d); }';

async function boardAt(placeCode, toward) {
  await ev(`s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); ${placeCode} return 1;`);
  await wait(2000);
  await ev(`var go = ${toward}; var outward = raft.transform.InverseTransformDirection(go); outward.y = 0f; s.Board(raft, raft.transform.TransformPoint(outward.normalized * 5f)); var look = raft.transform.position + go * 8f + up * 0.6f; s.TestLook(() => look); return 1;`);
  await wait(1500);
}

async function boardShallow(x, z) {
  let at = [Number(x), Number(z)];
  let said = '';
  for (let i = 0; i < 5; i++) {
    await boardAt(`${place(at[0].toFixed(2), at[1].toFixed(2))} raft.Anchor.Restore(new UnityEngine.Vector3(at.x, plan.Height(new UnityEngine.Vector2(at.x, at.z)), at.z), 1.5f, true);`, '-way');
    said = await ev(`${band} var off = raft.transform.position - new UnityEngine.Vector3(${at[0]}f, 0f, ${at[1]}f); return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.00}", lo, hi, off.x, off.z);`);
    const [lo, hi, ox, oz] = said.split(' ').map(Number);
    if (lo >= 0.3 && hi <= 0.9) return { lo, hi, tries: i + 1 };
    at = [at[0] - ox, at[1] - oz];
  }
  const [lo, hi] = said.split(' ').map(Number);
  return { lo, hi, tries: 5, missed: true };
}

async function jumpAt(placeCode, label, toward = 'way') {
  if (placeCode) await boardAt(placeCode, toward);
  const aboard = await ev('return s.Aboard ? "1" : "0";');
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestJump(); return 1;');
  await wait(150);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  let over = false;
  const end = Date.now() + 3000;
  while (Date.now() < end) {
    if ((await ev('return s.Diving || s.Swimming ? "1" : "0";')) === '1') over = true;
    await wait(100);
  }
  const [depth, on] = (await ev('return Depth(s.transform.position).ToString("0.00", inv) + "|" + (s.Aboard ? "aboard" : s.Swimming ? "swimming" : "on its feet");')).split('|');
  await ev('s.TestLook(() => null); return 1;');
  return { label, depth: Number(depth), over, on, aboard: aboard === '1' };
}

const place = (x, z) => `var at = new UnityEngine.Vector3(${x}f, 0.2f, ${z}f); c.Place(at, UnityEngine.Quaternion.LookRotation(side, up)); raft.Afloat.ShowTie(null, 0f);`;
const dock = 'var face = v.DockHead + way * 1.3f; float half = HullShape.HalfWidth(raft.design, 0f); var at = face + way * (half + 0.35f); at.y = 0.2f; c.Place(at, UnityEngine.Quaternion.LookRotation(side, up)); raft.Afloat.ShowTie(null, 0f);';

export default {
  name: 'jump',
  task: 'B240',
  what: 'a jump off the raft goes overboard only into water 1.5 m deep or more',
  unit: 'm deep',
  editor: true,
  order: 30,
  async run(ctx) {
    await fresh({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Castaway.Instance != null && Village.Instance != null && Islands.Instance != null' });
    await ev('c.Begin(); return 1;');
    await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready' });
    await ev('c.SkipToVillage(); return 1;');
    await editor.until('return Islands.Instance.Ready && Sailor.Mine.Aboard;', { seconds: 120, what: 'aboard at the village' });
    await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
    const [shallow, deep] = await spots();
    const tries = [];
    let shore = null;
    if (shallow === 'none') tries.push({ label: 'shallow', missing: true });
    else { shore = await boardShallow(...shallow.split(',')); tries.push({ ...(await jumpAt(null, 'shallow', '-way')), shore }); }
    if (deep === 'none') tries.push({ label: 'deep water', missing: true });
    else tries.push(await jumpAt(place(...deep.split(',')), 'deep water', 'way'));
    tries.push(await jumpAt(dock, "alongside the dock's head"));
    const overboard = tries.filter((t) => t.over);
    const shallowest = overboard.length ? Math.min(...overboard.map((t) => t.depth)) : 0;
    const deepTry = tries.find((t) => t.label === 'deep water');
    ctx.worst = overboard.filter((t) => t.depth < 1.5).sort((a, b) => a.depth - b.depth)[0] ?? null;
    ctx.spots = { shallow };
    return {
      value: shallowest,
      min: 1.5,
      pass: !!deepTry?.over && !!shore && !shore.missed,
      lines: tries.map((t) => (t.missing ? `${t.label}: no such water found` : `${t.label}${t.shore ? ` (the water 0.5 to 3.5 m off the raft's side ${t.shore.lo.toFixed(2)} to ${t.shore.hi.toFixed(2)} m deep${t.shore.missed ? ', NOT found in 5 tries' : t.shore.tries > 1 ? `, after ${t.shore.tries} tries` : ''})` : ''}: landed in ${t.depth.toFixed(2)} m of water, ${t.over ? 'went overboard' : 'did not go overboard'}, ${t.on}${t.aboard ? '' : ' (was not aboard before the jump)'}`)),
    };
  },
  async film(ctx) {
    const s = ctx.worst?.label === "alongside the dock's head" ? null : ctx.spots.shallow;
    const code = s && s !== 'none' ? place(...s.split(',')) : dock;
    await ev(`s.TestLetGo(); ${code} return 1;`);
    await wait(2000);
    await ev(`var go = ${s ? '-way' : 'way'}; var outward = raft.transform.InverseTransformDirection(go); outward.y = 0f; s.Board(raft, raft.transform.TransformPoint(outward.normalized * 5f)); var look = raft.transform.position + go * 8f + up * 0.6f; s.TestLook(() => look); return 1;`);
    await wait(1500);
    return film(ctx.folder, 'jump-shallow-beside', { seconds: 5, beside: true, follow: 's.transform', during: async () => { await wait(800); await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestJump(); return 1;'); await wait(200); await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;'); } });
  },
};
