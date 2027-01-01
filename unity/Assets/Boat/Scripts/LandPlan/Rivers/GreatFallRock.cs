// The rock round a great fall (634) as one skin: over the river's bed to the lip, down the hard bed's broken face, back under it, down the soft rock's hollow, over the trodden ledge and down into the pool. The hard bed parts in great leaning blocks, the soft one in thin beds a little tilted, and a corner of the skin lies on each side of every parting and every crack, so that a bed's edge is an edge and a block that fell leaves a gap with corners; the ledge is worn smooth where the way goes. Each place of it knows how much of the sky it sees. Told by how far along the rim and how far along its section; plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class GreatFallRock
{
    public const float TopFrom = 9f, HardWide = 2.9f, HardHigh = 1.7f, SoftWide = 2.3f, SoftHigh = 0.85f, Leans = 0.9f, Masters = 8.5f, Parts = 0.012f, FineTo = 0.6f, Brink = 0.3f, BrinkBack = 2.4f;
    static readonly Vector2 Dips = new(0.17f, -0.1f);
    const float TurfShare = 0.4f, Rows = 31f;
    const float Together = 0.4f, Bays = 0.7f;
    const int BedsTogether = 3, UnderTheTurf = 2, Rays = 14, SeenEvery = 4;

    public struct Place
    {
        public Vector3 at;
        public float sky, soft, tread, crack, tone, turf, dry;
        public int bed, block;
    }

    readonly GreatFall of;
    readonly System.Func<Vector2, float> upper;
    readonly int seed;

    public GreatFallRock(GreatFall of, System.Func<Vector2, float> upper) => (this.of, this.upper, seed) = (of, upper, of.seed + 40);

    List<Vector2> Section(float along)
    {
        float nook = of.Nook(along), under = of.rim.Under(along), top = of.Top(along), foot = of.Foot(along), ledge = of.LedgeRuns(along), tall = top - ledge, hard = Mathf.Min(GreatFall.Hard, tall * 0.45f), roof = top - hard, share = under / GreatFallRim.DeepUnder;
        var line = new List<Vector2> { new(-under - TopFrom, top), new(-under - 4f, top), new(-1.4f, top), new(-0.35f, top - 0.03f), new(-0.02f, top - Mathf.Lerp(0.55f, 0.12f, RiverNoise.Ease(of.fall.half, of.fall.half + 1.5f, Mathf.Abs(of.rim.Point(along).x)))), new(-0.12f, top - 0.6f * hard), new(-0.35f * share - 0.05f, roof + 0.25f) };
        line.Add(new Vector2(-0.24f * under - 0.1f, roof - 0.1f * share));
        line.Add(new Vector2(-0.6f * under - 0.1f, roof - 0.9f * share - 0.4f));
        line.Add(new Vector2(-0.9f * under - 0.1f - 0.45f * nook, Mathf.Lerp(ledge, roof, 0.62f)));
        line.Add(new Vector2(-under - 0.1f - 0.95f * nook, Mathf.Lerp(ledge, roof, 0.3f)));
        line.Add(new Vector2(foot - 0.12f, ledge + 0.35f));
        line.Add(new Vector2(foot + 0.12f, of.Floor(along, foot + 0.12f) - of.SunkAt(along, foot + 0.12f)));
        for (float off = foot + 0.6f; off < of.FloorTo(along); off += 0.6f) line.Add(new Vector2(off, of.Floor(along, off) - of.SunkAt(along, off)));
        line.Add(new Vector2(of.FloorTo(along) + 0.9f, of.Floor(along, of.FloorTo(along)) - 1.3f));
        return line;
    }

    static float Long(List<Vector2> line, int k) => (line[k] - line[k - 1]).magnitude * (k <= UnderTheTurf ? TurfShare : 1f);

    static float Length(List<Vector2> line)
    {
        float whole = 0f;
        for (int k = 1; k < line.Count; k++) whole += Long(line, k);
        return whole;
    }

    Vector2[] Evened(List<Vector2> line, int many, float along)
    {
        var to = new Vector2[many];
        float whole = of.Steadily(along) is { } steady ? Length(Section(steady)) : Length(line), on = 0f;
        int at = 1;
        for (int n = 0; n < many; n++)
        {
            float want = whole * n / (many - 1f);
            while (at < line.Count - 1 && on + Long(line, at) < want) on += Long(line, at++);
            to[n] = Vector2.Lerp(line[at - 1], line[at], Mathf.Clamp01((want - on) / Mathf.Max(Long(line, at), 1e-5f)));
        }
        return to;
    }

    static float[] Skies(Vector2[] line)
    {
        var to = new float[line.Length];
        for (int n = 0; n < line.Length; n += SeenEvery)
        {
            Vector2 way = (line[Mathf.Min(n + 1, line.Length - 1)] - line[Mathf.Max(n - 1, 0)]).normalized, normal = new(-way.y, way.x), from = line[n] + normal * 0.12f;
            float sees = 0f, all = 0f;
            for (int r = 0; r < Rays; r++)
            {
                float turn = (r + 0.5f) / Rays * 0.5f;
                var ray = new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn)).normalized;
                float facing = Vector2.Dot(ray, normal);
                if (facing <= 0f) continue;
                all += facing;
                if (!Struck(line, from, ray, n)) sees += facing;
            }
            float open = Mathf.Clamp01(0.5f + 0.5f * normal.y);
            to[n] = all > 0f ? sees / all * Mathf.Lerp(0.75f, 1f, open) : 0f;
        }
        for (int n = 0; n < line.Length; n++)
        {
            int a = n / SeenEvery * SeenEvery, b = Mathf.Min(a + SeenEvery, (line.Length - 1) / SeenEvery * SeenEvery);
            if (n != a) to[n] = Mathf.Lerp(to[a], to[b], (n - a) / (float)SeenEvery);
        }
        return to;
    }

    static bool Struck(Vector2[] line, Vector2 from, Vector2 ray, int own)
    {
        for (int k = 0; k + 2 < line.Length; k += 2)
        {
            if (Mathf.Abs(k - own) < 3) continue;
            Vector2 a = line[k] - from, d = line[k + 2] - line[k];
            float cross = ray.x * d.y - ray.y * d.x;
            if (Mathf.Abs(cross) < 1e-6f) continue;
            float t = (a.x * d.y - a.y * d.x) / cross, u = (a.x * ray.y - a.y * ray.x) / cross;
            if (t > 0.05f && u >= 0f && u <= 1f) return true;
        }
        return false;
    }

    struct Rock
    {
        public float stands, tone;
        public int bed, block;
    }

    const int SoftBeds = 100000;

    int BedAt(float along, float y, float roof, out float h, out float within)
    {
        var at = of.rim.Point(along - of.shifts);
        h = y + Dips.x * at.x + Dips.y * at.y + 0.3f * RiverNoise.Along(seed + 106, along / 7f) + 0.09f * RiverNoise.Along(seed + 107, along / 0.9f);
        bool hard = y > roof + 0.3f * RiverNoise.Along(seed + 108, along / 3.3f);
        float beds = hard ? h / HardHigh + 0.55f * RiverNoise.Along(seed + 109, h / 2.7f + 40f) : h / SoftHigh + 1.3f * RiverNoise.Along(seed + 110, h / 2.6f + 40f);
        int bed = Mathf.FloorToInt(beds);
        within = beds - bed;
        return hard ? bed : bed + SoftBeds;
    }

    int BlockAt(float along, float h, int bed, out float within, out float own)
    {
        bool hard = bed < SoftBeds / 2;
        if (RiverNoise.Hash(seed + 129, bed / BedsTogether, 5) < Together) bed = bed / BedsTogether * BedsTogether;
        own = (hard ? HardWide : SoftWide) * Mathf.Lerp(0.85f, 3.4f, RiverNoise.Hash(seed + 111, bed, 1) * RiverNoise.Hash(seed + 125, bed, 1));
        float slants = (hard ? Leans : 1.3f * Leans) * (RiverNoise.Hash(seed + 112, bed, 2) - 0.35f);
        float joints = (along + slants * h) / own + 7f * RiverNoise.Hash(seed + 113, bed, 3) + 0.1f * RiverNoise.Along(seed + 114, h / 1.1f);
        int joint = Mathf.FloorToInt(joints), master = Mathf.FloorToInt((along + 0.45f * h) / Masters + 0.12f * RiverNoise.Along(seed + 115, h / 1.7f));
        within = joints - joint;
        return joint * 64 + (master & 63);
    }

    Rock At(float along, float y, float roof)
    {
        var rock = new Rock { bed = BedAt(along, y, roof, out float h, out float up) };
        rock.block = BlockAt(along, h, rock.bed, out float across, out float own);
        bool hard = rock.bed < SoftBeds / 2;
        float high = hard ? HardHigh : SoftHigh, middle = along + (0.5f - across) * own, level = y + (0.5f - up) * high;
        float stands = (hard ? 0.6f : 0.5f) * (RiverNoise.Hash(seed + 126, rock.bed, 7) - 0.45f) + (hard ? 0.55f : 0.26f) * (RiverNoise.Hash(seed + 116, rock.block, rock.bed) - 0.45f), goes = RiverNoise.Hash(seed + 117, rock.block, rock.bed);
        if (goes < (hard ? 0.13f : 0.07f)) stands -= hard ? 0.95f : 0.45f;
        stands += 0.75f * RiverNoise.At(seed + 9, middle / 5.7f, level / 4.3f) + 0.35f * (RiverNoise.Hash(seed + 118, rock.block & 63, 4) - 0.5f);
        stands += Bays * RiverNoise.Ease(of.fall.half + 1f, of.fall.half + 6f, Mathf.Abs(of.rim.Point(along - of.shifts).x)) * RiverNoise.At(seed + 130, along / 6.5f, y / 21f);
        stands += own * 0.24f * (RiverNoise.Hash(seed + 119, rock.block, rock.bed) - 0.5f) * (across - 0.5f) + high * 0.26f * (RiverNoise.Hash(seed + 120, rock.block, rock.bed) - 0.6f) * (up - 0.5f);
        stands += 0.07f * RiverNoise.At(seed + 121, along / 0.8f, y / 0.5f);
        (rock.stands, rock.tone) = (stands, RiverNoise.Hash(seed + 122, rock.block, rock.bed));
        return rock;
    }

    static float Met(System.Func<float, bool> past)
    {
        float from = 0f, to = 1f;
        for (int k = 0; k < 9; k++)
        {
            float t = (from + to) * 0.5f;
            if (past(t)) to = t;
            else from = t;
        }
        return (from + to) * 0.5f;
    }

    static float Edge(float own, float other) => own - other < -0.06f ? Mathf.Clamp01(0.5f + (other - own) * 2f) : own - other > 0.06f ? -Mathf.Clamp01((own - other) * 4f) : 0.55f;

    static float Stronger(float a, float b) => a > 0f || b > 0f ? Mathf.Max(a, b) : Mathf.Min(a, b);

    static bool Walls(Vector2 q, float top, float foot, float ledge, Vector2 way) => q.y < top - Brink && q.y > ledge + 0.02f && !(q.x > foot - 0.05f && q.y < ledge + 0.2f && way.x > 0.3f) && q.x < 0.2f;

    void Parted(Vector2[] line, float along, float top, float foot, float ledge, float roof, float[] edge)
    {
        bool moved = false;
        for (int n = 1; n + 1 < line.Length; n++)
        {
            var way = (line[n + 1] - line[n]).normalized;
            bool wall = Walls(line[n], top, foot, ledge, way) && Walls(line[n + 1], top, foot, ledge, way);
            if (!wall || moved)
            {
                moved = false;
                continue;
            }
            Vector2 a = line[n], b = line[n + 1];
            int bed = BedAt(along, a.y, roof, out _, out _);
            if (bed == BedAt(along, b.y, roof, out _, out _)) continue;
            float t = Met(v => BedAt(along, Mathf.Lerp(a.y, b.y, v), roof, out _, out _) != bed), apart = Parts / Mathf.Max((b - a).magnitude, 1e-3f);
            (line[n], line[n + 1]) = (Vector2.LerpUnclamped(a, b, t - apart), Vector2.LerpUnclamped(a, b, t + apart));
            float over = At(along, line[n].y, roof).stands, under = At(along, line[n + 1].y, roof).stands;
            (edge[n], edge[n + 1]) = (Edge(over, under), Edge(under, over));
            moved = true;
        }
    }

    float Beside(float along, float every, float y, float roof, int bed, out float edge)
    {
        edge = 0f;
        for (int side = 1; side >= -1; side -= 2)
        {
            BedAt(along, y, roof, out float h, out _);
            BedAt(along + side * every, y, roof, out float hOther, out _);
            int here = BlockAt(along, h, bed, out _, out _);
            if (BlockAt(along + side * every, hOther, bed, out _, out _) == here) continue;
            float t = Met(v => BlockAt(along + side * every * v, Mathf.Lerp(h, hOther, v), bed, out _, out _) != here), to = along + side * (every * t - Parts), past = along + side * (every * t + Parts);
            edge = Edge(At(to, y, roof).stands, At(past, y, roof).stands);
            return to;
        }
        return along;
    }

    float Under(float across, float down) => Mathf.Lerp(0.5f * Mathf.Sqrt(Mathf.Max(down, 0f)) - 0.3f, 2f, RiverNoise.Ease(of.fall.half + 0.2f, of.fall.half + 1.8f, Mathf.Abs(across)));

    public Place[] Column(float along, int many, float every)
    {
        var section = Section(along);
        var line = Evened(section, many, along);
        var skies = Skies(line);
        float top = of.Top(along), foot = of.Foot(along), ledge = of.LedgeRuns(along), roof = top - Mathf.Min(GreatFall.Hard, (top - ledge) * 0.45f), under = of.rim.Under(along);
        var edges = new float[many];
        bool fine = every < FineTo, ends = along < every || along > of.rim.Long - every;
        if (fine) Parted(line, along + of.shifts, top, foot, ledge, roof, edges);
        float steep = RiverNoise.Ease(0.8f, 1.5f, of.Falls(along));
        var to = new Place[many];
        for (int n = 0; n < many; n++)
        {
            var q = line[n];
            var way = (line[Mathf.Min(n + 1, many - 1)] - line[Mathf.Max(n - 1, 0)]).normalized;
            var normal = new Vector2(-way.y, way.x);
            float over = q.x < 0.1f && q.y > roof ? RiverNoise.Ease(top - Brink - 0.02f, top - 0.12f, q.y) : 0f, goes = along, edge = edges[n];
            bool floor = q.x > foot - 0.05f && q.y < ledge + 0.2f && normal.y > 0.3f, wall = Walls(q, top, foot, ledge, (line[Mathf.Min(n + 1, many - 1)] - q).normalized);
            if (wall && fine && !ends)
            {
                goes = Beside(along + of.shifts, every, q.y, roof, BedAt(along + of.shifts, q.y, roof, out _, out _), out float beside) - of.shifts;
                edge = Stronger(edge, beside);
            }
            Vector2 rim = of.rim.Point(goes), outs = of.rim.Out(goes);
            var rock = At(goes + of.shifts, Mathf.Min(q.y, top - Brink), roof);
            float nook = of.Nook(along), past = q.x - of.LedgeEnds(along), tread = floor ? of.Trodden(along) * RiverNoise.Ease(GreatFall.LedgeWide * 0.62f, GreatFall.LedgeWide * 0.24f, Mathf.Abs(q.x - foot - nook - GreatFall.LedgeWide * 0.5f)) : 0f;
            float off = rock.stands, kept = 1f, y = q.y;
            if (floor)
            {
                edge = 0f;
                off = 0.02f + of.rim.Wet(along) * RiverNoise.Ease(-0.1f, 0.35f, past) * 0.75f * (RiverNoise.Hash(seed + 127, Mathf.FloorToInt(along / 1.05f + 0.35f * past), Mathf.FloorToInt(past / 0.85f + 0.3f * RiverNoise.Along(seed + 128, along))) - 0.35f) + (1f - tread) * RiverNoise.Ease(-0.9f, 0.6f, past) * (0.3f * RiverNoise.At(seed + 12, along / 1.9f, q.x / 1.4f) + 0.13f * RiverNoise.At(seed + 14, along / 0.8f, q.x / 0.7f));
                if (steep > 0f && past > 0f) off += steep * RiverNoise.Ease(0f, 1.6f, past) * 0.75f * rock.stands;
            }
            else
            {
                kept = RiverNoise.Ease(-BrinkBack, -0.5f, q.x);
                off = Mathf.Lerp(off, Mathf.Clamp(off, -0.22f, 0.1f - 0.08f * nook), RiverNoise.Ease(ledge + 3.4f, ledge + 2.3f, q.y)) * RiverNoise.Ease(ledge + 0.1f, ledge + 0.7f, q.y);
                off = Mathf.Min(off, Under(rim.x, top - q.y)) * (q.y > roof ? kept : 1f);
            }
            q += (over > 0f ? Vector2.right : normal) * (normal.y < -0.4f ? 0.6f * off : off);
            var p = of.Out(rim + outs * (q.x - 1.5f * RiverNoise.Ease(1.2f, 0f, Mathf.Min(along, of.rim.Long - along))));
            if (over > 0f) y = Mathf.Lerp(q.y, upper(line[n].x < -0.3f && q.x < -0.1f ? p : of.Out(rim - outs * 0.3f)) + Mathf.Lerp(-0.3f, 0.03f, RiverNoise.Ease(-under - TopFrom + 1.5f, -under - TopFrom + 4f, q.x)) - 0.25f * RiverNoise.Ease(-0.5f, 0.05f, line[n].x), over);
            else y = q.y;
            to[n] = new Place { dry = nook / GreatFall.NookDeep * RiverNoise.Ease(ledge + 3.2f, ledge + 1.8f, q.y) * RiverNoise.Ease(foot + nook + 1.1f, foot + nook + 0.1f, q.x), bed = wall ? rock.bed : -1, block = wall ? rock.block : -1, at = new Vector3(p.x, y, p.y), sky = Mathf.Lerp(skies[n], 1f, over), soft = wall && rock.bed > SoftBeds / 2 || floor ? 1f : 0f, tread = tread, crack = over > 0.5f ? 0f : edge, tone = floor || over > 0.5f ? 0.5f : rock.tone, turf = over * RiverNoise.Ease(-0.9f, -2.2f, line[n].x + 0.7f * RiverNoise.Along(seed + 15, along / 1.7f)) * RiverNoise.Ease(0.8f, 2.6f, Mathf.Abs(rim.x) - of.fall.half) };
            if (floor) to[n].turf = (1f - 0.75f * steep * RiverNoise.Ease(-0.1f, 0.35f, 0.5f * RiverNoise.At(seed + 19, along / 2.7f, q.y / 1.3f) + 0.2f)) * RiverNoise.Ease(0.3f, 2.5f, of.Risen(along)) * RiverNoise.Ease(GreatFall.LedgeWide * 0.8f, GreatFall.LedgeWide + 1f, q.x - foot - nook + 0.6f * RiverNoise.Along(seed + 18, along / 1.3f));
        }
        return to;
    }

    public Place[][] Skin(float every)
    {
        int columns = Mathf.CeilToInt(of.rim.Long / every), many = Mathf.CeilToInt(Rows / every);
        var all = new Place[columns + 1][];
        LowWork.For(0, columns + 1, k => all[k] = Column(of.rim.Long * k / columns, many, of.rim.Long / columns));
        return all;
    }
}
