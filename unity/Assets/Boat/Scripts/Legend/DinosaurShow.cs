using System.Collections.Generic;
using UnityEngine;

// What an eye sees of the island of dinosaurs at a moment (K44): every long-neck and calf, the pack, the boughs they pull, the prints and the dung near it, each at the shape its distance wants, written as rows of bones into kept lists the drawing hands the shader whole. A worker's, once a frame; nothing it makes is thrown away. What is heard at that moment (Heard) and how hard the ground shakes under a place come out of the same sums.
public sealed class DinosaurShow
{
    public const float NearTo = 34f, MiddleTo = 150f, BodyRound = 21f, RaptorNearTo = 16f, RaptorMiddleTo = 48f, RaptorSeenTo = 420f, PrintsTo = 55f, DungTo = 60f, BoughNearTo = 45f, BoughTo = 260f, ReadsPrintsEvery = 20f, RaptorSize = 0.93f, HideScale = 11f, CoatScale = 75f;

    public sealed class Drawn
    {
        public Matrix4x4[] rows = new Matrix4x4[64];
        public int count;
    }

    public struct Seen
    {
        public int bodies, triangles, draws;
        public float shake;
    }

    readonly DinosaurIsle isle;
    public readonly DinosaurSigns signs;
    public readonly Drawn[] drawn = new Drawn[BeastLooks.Count];
    readonly LongNeckActs[][] acts;
    readonly LongNeckActs[] young;
    readonly RaptorActs[] pack = new RaptorActs[RaptorPack.Count];
    readonly LongNeckActs.GroundUnderfoot ground;
    readonly Matrix4x4 same = Matrix4x4.identity;
    List<DinosaurSigns.Sign> prints = new();
    double readAt = double.MinValue;

    public DinosaurShow(DinosaurIsle isle)
    {
        this.isle = isle;
        signs = new DinosaurSigns(isle);
        ground = p => isle.height(p);
        for (int k = 0; k < drawn.Length; k++) drawn[k] = new Drawn();
        acts = new LongNeckActs[isle.herds.Herds][];
        young = new LongNeckActs[acts.Length];
        for (int h = 0; h < acts.Length; h++)
        {
            acts[h] = new LongNeckActs[isle.herds.Count(h)];
            for (int m = 0; m < acts[h].Length; m++) acts[h][m] = new LongNeckActs(false);
            young[h] = new LongNeckActs(true);
        }
        for (int k = 0; k < pack.Length; k++) pack[k] = new RaptorActs();
    }

    public DinosaurIsle Isle => isle;

    public float Own(int herd, int member) => Seeded.Unit(isle.range.Mix(500), isle.key, herd * 16 + member);

    int Room(BeastLook look)
    {
        var d = drawn[(int)look];
        int rows = BeastLooks.Rows(look), from = d.count++ * rows;
        if (from + rows > d.rows.Length) System.Array.Resize(ref d.rows, Mathf.Max(d.rows.Length * 2, from + rows));
        return from;
    }

    void Row(BeastLook look, int from, Color tint, float last) => drawn[(int)look].rows[from] = new Matrix4x4 { m00 = tint.r, m01 = tint.g, m02 = tint.b, m03 = last };

    public LongNeckActs Actor(int herd, int member) => member < 0 ? young[herd] : acts[herd][member];

    public Seen Frame(double world, float storm, Vector3 eye, Vector3 looks, float cos, PackWatch hunting, Vector3? alarm = null)
    {
        foreach (var d in drawn) d.count = 0;
        var seen = new Seen();
        var s = isle.range.settings;
        var foot = new Vector2(eye.x, eye.z);
        for (int h = 0; h < acts.Length; h++)
        {
            for (int m = isle.herds.HasCalf(h) ? -1 : 0; m < acts[h].Length; m++)
            {
                bool calf = m < 0;
                var a = calf ? isle.herds.Calf(h, world, storm) : isle.herds.At(h, m, world, storm);
                float round = calf ? BodyRound * LongNeckBody.CalfSize : BodyRound, away = (new Vector3(a.at.x, isle.height(a.at) + round * 0.5f, a.at.y) - eye).magnitude;
                if (!InSight(new Vector3(a.at.x, isle.height(a.at) + round * 0.5f, a.at.y), round, eye, looks, cos)) continue;
                float size = calf ? LongNeckBody.CalfSize : 0.93f + 0.11f * Own(h, m), near = away - round * 0.55f;
                var level = near < (calf ? NearTo * 0.6f : NearTo) ? 0 : near < (calf ? MiddleTo * 0.6f : MiddleTo) ? 1 : 2;
                var look = (calf ? BeastLook.CalfNear : BeastLook.LongNeckNear) + level;
                var act = Actor(h, m);
                int herd = h, member = m;
                act.Act(a, world, s.longNeckPace, calf ? LongNeckGaits.Calf : Gait.LongNeck, LongNecks.TurnOver * (calf ? 0.4f : 1f), Own(h, m), size, ground, t => calf ? isle.herds.Calf(herd, t, storm).heading : isle.herds.At(herd, member, t, storm).heading, Alarmed(alarm, a.at, calf));
                int from = Room(look);
                float shade = 0.88f + 0.24f * Own(h, m + 8), warm = 0.95f + 0.1f * Own(h, m + 11);
                Row(look, from, new Color(shade * warm, shade, shade / warm), calf ? HideScale / LongNeckBody.CalfSize * 0.8f : HideScale);
                act.pose.Write(drawn[(int)look].rows, from + 1);
                seen.bodies++;
                if (!calf && a.doing == LongNeckDoing.Browsing && away < BoughTo) Bough(h, a.at, act, away);
            }
        }
        seen.shake = isle.herds.Shake(foot, world);
        Pack(world, storm, eye, looks, cos, hunting, ref seen);
        Signs(world, eye, looks, cos, seen.shake);
        for (int k = 0; k < drawn.Length; k++)
        {
            if (drawn[k].count == 0) continue;
            seen.draws++;
            seen.triangles += drawn[k].count * BeastLooks.Shape((BeastLook)k).Tris;
        }
        return seen;
    }

    public Vector3? PoolBy(Vector2 at, float within)
    {
        Vector3? best = null;
        float least = within * within;
        foreach (var p in prints)
        {
            float off = (new Vector2(p.at.x, p.at.z) - at).sqrMagnitude;
            if (p.wet <= 0f || off >= least) continue;
            least = off;
            best = p.at;
        }
        for (int h = 0; h < isle.herds.Herds; h++)
        {
            var ways = isle.herds.Ways(h);
            if (ways.stream) continue;
            var wallow = ways.places[0].at;
            float edge = Mathf.Max(0f, (wallow - at).magnitude - DinosaurIsle.WallowRound * 0.8f);
            if (edge * edge >= least) continue;
            least = edge * edge;
            best = signs.On(wallow + (at - wallow).normalized * Mathf.Min((at - wallow).magnitude, DinosaurIsle.WallowRound * 0.8f));
        }
        return best;
    }

    static Vector3? Alarmed(Vector3? alarm, Vector2 at, bool calf)
    {
        if (!alarm.HasValue) return null;
        float d = (new Vector2(alarm.Value.x, alarm.Value.z) - at).magnitude, heard = alarm.Value.y * (1f - BeastPaint.S(30f, 70f, d)) * (calf ? 1f : 0.85f);
        return heard <= 0f ? null : new Vector3(alarm.Value.x, heard, alarm.Value.z);
    }

    static bool InSight(Vector3 at, float round, Vector3 eye, Vector3 looks, float cos)
    {
        var to = at - eye;
        float d = to.magnitude;
        if (d < round + 45f) return true;
        float across = Mathf.Sqrt(Mathf.Max(0f, 1f - cos * cos)), along = Vector3.Dot(to, looks), off = Mathf.Sqrt(Mathf.Max(0f, d * d - along * along));
        return off * cos - along * across < round;
    }

    void Bough(int herd, Vector2 at, LongNeckActs act, float away)
    {
        Vector2? tree = null;
        foreach (var place in isle.herds.Ways(herd).places)
            foreach (var spot in place.spots)
                if (spot.tree.HasValue && (spot.at - at).sqrMagnitude < 4f) tree = spot.tree;
        if (!tree.HasValue) return;
        var look = away < BoughNearTo ? BeastLook.BoughNear : BeastLook.BoughFar;
        var mouth = act.pose.Mouth;
        var toward = new Vector3(at.x - tree.Value.x, 0f, at.y - tree.Value.y).normalized;
        var side = new Vector3(toward.z, 0f, -toward.x);
        var root = new Vector3(tree.Value.x, isle.height(at) + 23.6f, tree.Value.y) + toward * 1.1f - side * act.boughTurn;
        var idle = root + toward * 4.6f + Vector3.up * 0.9f - side * (act.boughTurn * 3.4f);
        float springs = act.sinceLet < 9f ? Mathf.Exp(-act.sinceLet / 1.6f) * Mathf.Cos(act.sinceLet * 4.6f) : 0f;
        var tip = Vector3.Lerp(idle + (toward * 1.4f - Vector3.up * 2.3f) * springs, mouth + act.pose.stands.z * 0.35f, act.grip);
        int from = Room(look);
        Row(look, from, Color.white, 1f);
        var span = tip - root;
        var sag = Vector3.up * (0.75f * Mathf.Clamp01(1.2f - span.magnitude / 7f)) + Vector3.up * 0.35f;
        var was = root;
        float each = BeastProps.BoughLong / BeastProps.BoughBones;
        for (int k = 0; k < BeastProps.BoughBones; k++)
        {
            float t = (k + 1f) / BeastProps.BoughBones;
            var on = root + span * t + sag * (4f * t * (1f - t));
            var bone = BeastBones.Bone.Of(was, on - was, Vector3.up).Scaled(1f, 1f, (on - was).magnitude / each);
            var back = bone.at - bone.z * (each * k);
            drawn[(int)look].rows[from + 1 + k] = Placed(back, bone.x, bone.y, bone.z);
            was = on;
        }
    }

    static Matrix4x4 Placed(Vector3 at, Vector3 x, Vector3 y, Vector3 z) => new() { m00 = x.x, m10 = x.y, m20 = x.z, m01 = y.x, m11 = y.y, m21 = y.z, m02 = z.x, m12 = z.y, m22 = z.z, m03 = at.x, m13 = at.y, m23 = at.z, m33 = 1f };

    void Pack(double world, float storm, Vector3 eye, Vector3 looks, float cos, PackWatch hunting, ref Seen seen)
    {
        for (int k = 0; k < pack.Length; k++)
        {
            var now = hunting != null && hunting.Has(world) ? hunting.Of(k, world) : Lone(k, world);
            var at = new Vector3(now.at.x, isle.height(now.at) + 0.9f, now.at.y);
            float away = (at - eye).magnitude;
            if (away > RaptorSeenTo || !InSight(at, 2f, eye, looks, cos) && away > 60f) continue;
            var look = away < RaptorNearTo ? BeastLook.RaptorNear : away < RaptorMiddleTo ? BeastLook.RaptorMiddle : BeastLook.RaptorFar;
            pack[k].Act(now, world, 31 + k * 7, now.rush > 0.5f ? Gait.RaptorRush : Gait.RaptorTrot, RaptorPack.TurnOver, RaptorSize * (0.96f + 0.04f * k), ground);
            int from = Room(look);
            float shade = 0.9f + 0.12f * k;
            Row(look, from, new Color(shade, shade * (1f - 0.03f * k), shade * (1f - 0.05f * k)), CoatScale);
            pack[k].pose.Write(drawn[(int)look].rows, from + 1);
            seen.bodies++;
        }
    }

    public RaptorActs.Now Lone(int k, double world)
    {
        var a = isle.pack.At(k, world);
        return new RaptorActs.Now { at = a.at, heading = a.heading, gone = a.gone, trail = a.trail, walking = a.doing == RaptorDoing.Trotting, lying = a.lying, sinceClick = 9f };
    }

    void Signs(double world, Vector3 eye, Vector3 looks, float cos, float shake)
    {
        if (world - readAt > ReadsPrintsEvery || world < readAt)
        {
            readAt = world;
            prints = signs.Prints(world);
        }
        foreach (var p in prints) Sign(p, eye, looks, cos, p.look == BeastLook.PackPrint ? 22f : PrintsTo, shake);
        foreach (var d in signs.dung)
        {
            if (!Sign(d, eye, looks, cos, DungTo, shake)) continue;
            var rows = drawn[(int)BeastLook.Dung];
            int from = (rows.count - 1) * BeastLooks.Rows(BeastLook.Dung) + 1;
            for (int b = 1; b < BeastProps.DungBones; b++)
            {
                float own = Seeded.Unit(d.nth, b, 71), pace = b < 4 ? 0.05f : 0.09f;
                double round = world * pace / (0.6 + own * 0.6) + own * 9.0;
                float a = (float)(round % (System.Math.PI * 2.0)), off = b < 4 ? 1.1f + 0.7f * own : 0.55f + 0.5f * Mathf.Abs(Mathf.Sin(a * 0.5f + own * 6f));
                var at = new Vector2(d.at.x, d.at.z) + new Vector2(Mathf.Sin(a + own * 6f), Mathf.Cos(a + own * 6f)) * (off * d.size);
                var way = new Vector3(Mathf.Cos(a + own * 6f), 0f, -Mathf.Sin(a + own * 6f)) * (b < 4 ? -1f : 1f);
                var bone = BeastBones.Bone.Of(signs.On(at), way, signs.Up(at));
                rows.rows[from + b] = Placed(bone.at, bone.x, bone.y, bone.z);
            }
        }
    }

    bool Sign(DinosaurSigns.Sign p, Vector3 eye, Vector3 looks, float cos, float to, float shake)
    {
        float away = (p.at - eye).magnitude;
        if (away > to || !InSight(p.at, 1.5f, eye, looks, cos) && away > 4f) return false;
        int from = Room(p.look);
        Row(p.look, from, Color.white, shake);
        var bone = BeastBones.Bone.Of(p.at, new Vector3(Mathf.Sin(p.turn), 0f, Mathf.Cos(p.turn)), p.up).Scaled(p.size, p.size, p.size);
        var z = Vector3.Cross(bone.x, p.up).normalized * p.size;
        drawn[(int)p.look].rows[from + 1] = Placed(bone.at, bone.x, p.up * p.size, z);
        for (int b = 2; b < BeastLooks.Rows(p.look); b++) drawn[(int)p.look].rows[from + b] = same;
        return true;
    }
}
