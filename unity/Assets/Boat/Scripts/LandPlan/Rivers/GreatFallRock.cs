// The rock round a great fall (634) as one skin: over the river's bed to the lip, down the hard bed's broken face, back under it, down the soft rock's hollow, over the trodden ledge and down into the pool. The hard bed parts in great leaning blocks, the soft one in thin beds a little tilted; the ledge is worn smooth where the way goes. Each place of it knows how much of the sky it sees. Told by how far along the rim and how far along its section; plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class GreatFallRock
{
    public const float TopFrom = 9f, HardWide = 3.4f, HardHigh = 1.9f, SoftHigh = 0.85f, Tilts = 0.11f, Leans = 0.8f;
    const int Rays = 14, SeenEvery = 4;

    public struct Place
    {
        public Vector3 at;
        public float sky, soft, tread, crack, tone, turf;
    }

    readonly GreatFall of;
    readonly System.Func<Vector2, float> upper;
    readonly int seed;

    public GreatFallRock(GreatFall of, System.Func<Vector2, float> upper) => (this.of, this.upper, seed) = (of, upper, of.seed + 40);

    List<Vector2> Section(float along)
    {
        float under = of.rim.Under(along), top = of.Top(along), foot = of.Foot(along), ledge = of.LedgeAt(along), tall = top - ledge, hard = Mathf.Min(GreatFall.Hard, tall * 0.45f), roof = top - hard, share = under / GreatFallRim.DeepUnder;
        var line = new List<Vector2> { new(-under - TopFrom, top), new(-under - 4f, top), new(-1.4f, top), new(-0.35f, top - 0.06f), new(0f, top - 0.55f), new(-0.12f, top - 0.6f * hard), new(-0.35f * share - 0.05f, roof + 0.25f) };
        line.Add(new Vector2(-0.24f * under - 0.1f, roof - 0.1f * share));
        line.Add(new Vector2(-0.6f * under - 0.1f, roof - 0.9f * share - 0.4f));
        line.Add(new Vector2(-0.9f * under - 0.1f, Mathf.Lerp(ledge, roof, 0.62f)));
        line.Add(new Vector2(-under - 0.1f, Mathf.Lerp(ledge, roof, 0.3f)));
        line.Add(new Vector2(foot - 0.12f, ledge + 0.35f));
        line.Add(new Vector2(foot + 0.12f, ledge));
        for (float off = foot + 0.6f; off < of.FloorTo(along); off += 0.6f) line.Add(new Vector2(off, of.Floor(along, off)));
        line.Add(new Vector2(of.FloorTo(along) + 0.9f, of.Floor(along, of.FloorTo(along)) - 1.3f));
        return line;
    }

    static Vector2[] Evened(List<Vector2> line, int many)
    {
        var to = new Vector2[many];
        float whole = 0f, on = 0f;
        for (int k = 1; k < line.Count; k++) whole += (line[k] - line[k - 1]).magnitude;
        int at = 1;
        for (int n = 0; n < many; n++)
        {
            float want = whole * n / (many - 1f);
            while (at < line.Count - 1 && on + (line[at] - line[at - 1]).magnitude < want) on += (line[at] - line[at++ - 1]).magnitude;
            to[n] = Vector2.Lerp(line[at - 1], line[at], Mathf.Clamp01((want - on) / Mathf.Max((line[at] - line[at - 1]).magnitude, 1e-5f)));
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

    static float Steps(float v, float sharp, out int cell)
    {
        cell = Mathf.FloorToInt(v);
        return RiverNoise.Ease(1f - sharp, 1f, v - cell);
    }

    float Bed(int bed, float along, float high, float wide, float lean, float slack, int salt, out float crack, out float tone)
    {
        float own = wide * Mathf.Lerp(0.5f, 1.8f, RiverNoise.Hash(seed + salt, bed, 1)), slants = lean * (RiverNoise.Hash(seed + salt + 1, bed / 2, 2) - 0.3f);
        float joints = (along + slants * high) / own + 7f * RiverNoise.Hash(seed + salt + 2, bed, 3) + 0.2f * RiverNoise.Along(seed + salt + 3, high / 1.3f), sharp = Mathf.Min(slack / own, 0.8f), t = Steps(joints, sharp, out int joint);
        crack = slack > 1f ? 0f : RiverNoise.Ease(0.5f, 0.1f, Mathf.Abs(t - 0.5f)) * (t > 0f ? 1f : 0f);
        tone = RiverNoise.Hash(seed + salt + 4, joint, bed);
        return Mathf.Lerp(RiverNoise.Hash(seed + salt + 5, joint, bed), RiverNoise.Hash(seed + salt + 5, joint + 1, bed), t) - 0.45f;
    }

    float Beds(float along, float high, float bedHigh, float wide, float lean, float stands, float slack, int salt, out float crack, out float tone)
    {
        float h = high + Tilts * along + 0.3f * RiverNoise.Along(seed + salt + 6, along / 7f), beds = h / bedHigh + (slack > 1f ? 1.5f : 0.38f) * RiverNoise.Along(seed + salt + 7, h / (slack > 1f ? 2.6f : 3.1f) + 40f);
        float t = Steps(beds, Mathf.Min(0.34f / bedHigh, 0.6f), out int bed);
        float here = Bed(bed, along, high, wide, lean, slack, salt, out crack, out tone);
        if (t <= 0f) return stands * here;
        float next = Bed(bed + 1, along, high, wide, lean, slack, salt, out float other, out _);
        crack = Mathf.Max(Mathf.Lerp(crack, other, t), RiverNoise.Ease(0.5f, 0.1f, Mathf.Abs(t - 0.4f)));
        return stands * Mathf.Lerp(here, next, t);
    }

    float Broken(float along, float high, float soft, out float crack, out float tone)
    {
        (crack, tone) = (0f, 0.5f);
        float masses = Mathf.Lerp(0.95f, 0.9f, soft) * RiverNoise.At(seed + 9, along / 5.7f, high / 4.3f) + 0.3f * soft * RiverNoise.At(seed + 17, along / 2.1f + 0.4f * high, high / 1.9f) + 0.09f * RiverNoise.At(seed + 10, along / 0.9f, high / 0.7f), hard = 0f, weak = 0f;
        if (soft < 1f) hard = Beds(along, high, HardHigh, HardWide, Leans, 1.35f, 0.42f, 100, out crack, out tone);
        if (soft > 0f) weak = Beds(along, high, SoftHigh, 3.4f, Leans * 1.4f, 0.4f + 0.55f * Mathf.Clamp01(0.5f + RiverNoise.At(seed + 16, along / 6.3f, high / 3.7f)), 1.05f, 200, out crack, out tone);
        return masses + Mathf.Lerp(hard, weak, soft) - 0.1f * crack;
    }

    public Place[] Column(float along, int many)
    {
        var section = Section(along);
        var line = Evened(section, many);
        var skies = Skies(line);
        Vector2 rim = of.rim.Point(along), outs = of.rim.Out(along);
        float under = of.rim.Under(along), top = of.Top(along), foot = of.Foot(along), ledge = of.LedgeAt(along), roof = top - Mathf.Min(GreatFall.Hard, (top - ledge) * 0.45f);
        float steep = RiverNoise.Ease(0.8f, 1.5f, of.Falls(along));
        var to = new Place[many];
        for (int n = 0; n < many; n++)
        {
            var q = line[n];
            var way = (line[Mathf.Min(n + 1, many - 1)] - line[Mathf.Max(n - 1, 0)]).normalized;
            var normal = new Vector2(-way.y, way.x);
            float over = q.x < 0.1f && q.y > roof ? RiverNoise.Ease(top - 1.7f, top - 0.35f, q.y) : 0f;
            bool floor = q.x > foot - 0.05f && q.y < ledge + 0.2f && normal.y > 0.3f;
            float soft = RiverNoise.Ease(roof + 0.35f, roof - 0.5f, q.y), crack = 0f, tone = 0.5f, tread = floor ? of.Trodden(along) * RiverNoise.Ease(GreatFall.LedgeWide * 0.62f, GreatFall.LedgeWide * 0.3f, Mathf.Abs(q.x - foot - GreatFall.LedgeWide * 0.52f)) : 0f;
            float off = over >= 1f ? 0f : (1f - over) * (1f - over) * Broken(along + of.shifts, q.y, soft, out crack, out tone);
            if (floor) (off, crack) = (0.02f + (1f - tread) * RiverNoise.Ease(GreatFall.LedgeWide * 0.5f, GreatFall.LedgeWide + 1f, q.x - foot) * (0.3f * RiverNoise.At(seed + 12, along / 1.9f, q.x / 1.4f) + 0.13f * RiverNoise.At(seed + 14, along / 0.8f, q.x / 0.7f)), 0f);
            if (floor && steep > 0f && q.x > foot + GreatFall.LedgeWide) off += steep * RiverNoise.Ease(foot + GreatFall.LedgeWide, foot + GreatFall.LedgeWide + 1.6f, q.x) * 0.75f * Broken(along + of.shifts, q.y, 0.35f, out crack, out tone);
            else if (over <= 0f) off = Mathf.Lerp(off, Mathf.Min(off, 0.1f), RiverNoise.Ease(ledge + 3.4f, ledge + 2.3f, q.y));
            q += (over > 0f ? Vector2.right : normal) * (normal.y < -0.4f ? 0.6f * off : off);
            var p = of.Out(rim + outs * (q.x - 1.5f * RiverNoise.Ease(1.2f, 0f, Mathf.Min(along, of.rim.Long - along))));
            float y = q.y;
            if (over > 0f) y = Mathf.Lerp(q.y, upper(q.x < -0.3f ? p : of.Out(rim - outs * 0.3f)) + Mathf.Lerp(-0.3f, 0.03f, RiverNoise.Ease(-under - TopFrom + 1.5f, -under - TopFrom + 4f, q.x)) - 0.5f * RiverNoise.Ease(-0.5f, 0.05f, q.x), over);
            to[n] = new Place { at = new Vector3(p.x, y, p.y), sky = Mathf.Lerp(skies[n] * (1f - 0.4f * crack), 1f, over), soft = soft * (1f - over), tread = tread, crack = crack * (1f - over), tone = tone, turf = over * RiverNoise.Ease(-0.9f, -2.6f, q.x + 0.7f * RiverNoise.Along(seed + 15, along / 1.7f)) * RiverNoise.Ease(0.8f, 2.6f, Mathf.Abs(rim.x) - of.fall.half) };
            if (floor) to[n].turf = (1f - 0.75f * steep * RiverNoise.Ease(-0.1f, 0.35f, 0.5f * RiverNoise.At(seed + 19, along / 2.7f, q.y / 1.3f) + 0.2f)) * RiverNoise.Ease(0.3f, 2.5f, of.Climbed(along)) * RiverNoise.Ease(GreatFall.LedgeWide * 0.8f, GreatFall.LedgeWide + 1f, q.x - foot + 0.6f * RiverNoise.Along(seed + 18, along / 1.3f));
        }
        return to;
    }

    public Place[][] Skin(float every)
    {
        int columns = Mathf.CeilToInt(of.rim.Long / every), many = Mathf.CeilToInt(36f / every);
        var all = new Place[columns + 1][];
        LowWork.For(0, columns + 1, k => all[k] = Column(of.rim.Long * k / columns, many));
        return all;
    }
}
