using System.Linq;
using UnityEngine;
using static BoneTownParts;
using static BoneTownWorks;

// The Old One: one whale's backbone for a street from the quay to his skull, his ribs standing along it, and what hangs overhead between them.
public static class BoneTownBackbone
{
    static readonly string[] old = { BoneLandingWays.Spine, BoneLandingWays.Well, BoneLandingWays.Stair };

    public static void Backbone(BoneLaying l)
    {
        int n = 0;
        foreach (var name in old)
        {
            var way = BoneLandingWays.Of(name);
            bool stair = name == BoneLandingWays.Stair;
            float every = stair ? 0.92f : 1.75f, wide = stair ? 2.1f : way.half * 0.86f;
            int count = Mathf.RoundToInt((way.Length - 0.5f) / every);
            for (int from = 0; from < count; from += 8)
            {
                int a = from, b = Mathf.Min(count, from + 8);
                var origin = way.At(0.4f + every * (a + 0.5f), out _, out float level);
                l.Put(Paving, origin.x, origin.y, 0f, (r, seed) =>
                {
                    for (int k = a; k < b; k++, n++)
                    {
                        var p = way.At(0.4f + every * (k + 0.5f), out var along, out _);
                        float y = l.High(p) - level;
                        if (stair)
                        {
                            float deep = every * 1.12f;
                            BoneSkin.Paver(r, new Vector3(p.x - origin.x, y + 0.02f, p.y - origin.y), Heading(along), deep, wide, way.half - wide * 0.5f - 0.1f, seed + k * 5);
                            BoneParts.Slab(r, BoneSkin.Grey, new Vector3(p.x - origin.x, y - 0.2f, p.y - origin.y), new Vector3(way.half * 2f - 0.3f, 0.4f, every * 0.9f), Quaternion.Euler(0f, Heading(along), 0f), KitPart.Stair);
                        }
                        else BoneSkin.Paver(r, new Vector3(p.x - origin.x, y + 0.005f, p.y - origin.y), Heading(along), every * 0.9f, wide * (0.94f + 0.12f * U(seed, k, 9111)), way.half - wide * 0.5f - 0.12f, seed + k * 5);
                    }
                }, level: level);
            }
        }
        for (int k = 0; k < 11; k++)
        {
            var p = Vector2.Lerp(new Vector2(264.4f, 200.4f), new Vector2(257f, 191.4f), k / 10f) + new Vector2(1.6f * Mathf.Sin(Mathf.PI * k / 10f), 0f);
            var way = new Vector2(-7.4f + 5f * Mathf.Cos(Mathf.PI * k / 10f), -9f);
            l.Put(Paving, p.x, p.y, Heading(way), (r, seed) => BoneSkin.Paver(r, Vector3.zero, 0f, 1.1f, 2.1f, 0.6f, seed), up: 0.005f);
        }
    }

    public static void OldOnesRibs(BoneLaying l)
    {
        void Pair(BoneWay way, float at, float half, float high, float reach, bool near, float thick)
        {
            var p = way.At(at, out var along, out float level);
            var across = Right(along);
            foreach (int side in new[] { -1, 1 })
            {
                float foot = float.NaN;
                Vector2 q = p;
                for (float more = 0f; more < 1.6f && float.IsNaN(foot); more += 0.1f)
                    foreach (float slide in new[] { 0f, 0.6f, -0.6f, 1.2f, -1.2f, 1.8f, -1.8f, 2.4f, -2.4f })
                    {
                        q = p + across * (side * (half + more)) + along * slide;
                        if (BoneLandingWays.All.Any(w => w.Off(q, out _, out _) < w.half + thick * 0.6f) || BoneLanding.Houses.Any(h => h.kit != BoneLandingKit.Skull && BoneLaying.ToHouse(h, q) < thick * 0.4f || h.kit == BoneLandingKit.Skull && BoneLandingWays.SkullFloor.Outside(q) < 0.5f)) continue;
                        if (BoneLanding.Houses.Any(h => Mathf.Abs(Vector2.Dot(q - h.Door, h.Across)) < 0.75f + thick && Vector2.Dot(q - h.Door, h.Front) is > -0.4f and < 1.2f)) continue;
                        foot = Mathf.Abs(Vector2.Dot(q - p, across));
                        break;
                    }
                if (float.IsNaN(foot)) continue;
                l.taken.Add((q, thick + 0.25f));
                bool broken = U((int)(at * 13f) + side, 1, 9121) < 0.13f;
                l.Put("the Old One's ribs", q.x, q.y, Heading(along), (r, seed) =>
                {
                    float own = high * (0.92f + 0.16f * U(seed, 2, 9121));
                    Vector3 P(float x, float y, float z) => new(-side * x, y, z);
                    var line = broken
                        ? new[] { P(0f, -0.6f, 0f), P(-0.45f, own * 0.2f, 0f), P(-0.4f, own * 0.42f, 0.1f), P(0.1f, own * 0.58f, 0.15f) }
                        : new[] { P(0f, -0.6f, 0f), P(-0.5f, own * 0.2f, 0f), P(-0.55f, own * 0.45f, 0.1f), P(0.1f, own * 0.7f, 0.2f), P(foot * 0.5f * reach, own * 0.88f, 0.25f), P(foot * reach, own, 0.3f) };
                    BoneSkin.Rib(r, line, thick, thick * 0.34f, seed, null, 0.18f, 8, broken ? 8 : 14);
                    BoneSkin.Drum(r, new Vector3(0f, -0.25f, 0f), thick * 3f, 0.6f, seed + 1, U(seed, 3, 9121) < 0.5f ? BoneSkin.Moss : BoneSkin.Grey);
                    if (!near && !broken && U(seed, 4, 9121) < 0.7f) BoneSkin.Lamp(r, P(foot * 0.42f * reach, own * 0.85f, 0.2f), own * 0.85f - 3.5f, seed, 1.7f, false, 0.55f);
                }, level: l.High(q));
            }
        }
        var spine = BoneLandingWays.Of(BoneLandingWays.Spine);
        for (int k = 0; k < 8; k++) Pair(spine, 18f + 8.6f * k, spine.half + 0.35f, 7.6f + 0.55f * k, 0.82f, false, 0.34f + 0.012f * k);
        var throat = BoneLandingWays.Of(BoneLandingWays.Well);
        for (int k = 0; k < 7; k++) Pair(throat, 3.5f + 5.2f * k, throat.half + 0.6f, 9.5f + 0.3f * k, 1f, false, 0.42f);
        var stair = BoneLandingWays.Of(BoneLandingWays.Stair);
        for (int k = 0; k < 7; k++) Pair(stair, 1.5f + 3.7f * k, stair.half + 1.9f + 0.9f * Mathf.Sin(Mathf.PI * k / 6f), 10.5f + 4.5f * Mathf.Sin(Mathf.PI * (0.15f + 0.6f * k / 6f)), 1.02f, k % 2 == 1, 0.55f);
    }

    public static void Overhead(BoneLaying l)
    {
        void Over(string name, float from, float to, float every, float share, float high)
        {
            var way = BoneLandingWays.Of(name);
            int n = 0;
            for (float s = from; s < Mathf.Min(to, way.Length - 1f); s += every, n++)
            {
                if (U(n, (int)from, 9131) > share) continue;
                var p = way.At(s, out var along, out float level);
                var across = Right(along);
                float left = Wall(p, -across, way), right = Wall(p, across, way);
                if (left > 5f || right > 5f) continue;
                float long_ = 1.7f + 1.2f * U(n, 3, 9131), h = high + 0.55f * U(n, 4, 9131);
                int own = n + (int)(from * 7f);
                l.Put("a hide overhead", p.x, p.y, Heading(along), (r, seed) =>
                {
                    float a = h + 0.5f * (U(seed, 1, 9133) - 0.5f), b = h + 0.7f * (U(seed, 2, 9133) - 0.5f);
                    string look = Cloths[own % Cloths.Length], patch = Cloths[(own * 5 + 2) % Cloths.Length];
                    BoneSkin.Sail(r, new Vector3(-left, a, -long_ * 0.5f), new Vector3(right, b, -long_ * 0.5f + 0.4f), new Vector3(right, b + 0.3f, long_ * 0.5f), new Vector3(-left, a - 0.2f, long_ * 0.5f - 0.3f), 0.42f, look, look == CityLooks.DarkHide ? look : CityLooks.OldOchre == look ? CityLooks.DarkHide : CityLooks.BoneHide, seed, patch);
                    if (own % 2 == 0) BoneSkin.Lamp(r, new Vector3(0f, (a + b) * 0.5f - 0.35f, long_ * 0.5f + 0.3f), 0.55f, seed, 1.3f, false, 0.55f);
                    BoneParts.Cord(r, new Vector3(-left, a, long_ * 0.5f + 0.3f), new Vector3(right, b, long_ * 0.5f + 0.3f), 0.03f);
                }, level: level);
            }
            for (float s = from + every * 0.5f; s < Mathf.Min(to, way.Length - 1f); s += every * 2f, n++)
            {
                var p = way.At(s, out var along, out float level);
                var across = Right(along);
                float left = Wall(p, -across, way), right = Wall(p, across, way);
                if (left > 5f || right > 5f) continue;
                int kind = n % 3;
                l.Put("a line across the lane", p.x, p.y, Heading(along), (r, seed) =>
                {
                    Vector3 a = new(-left, 3.3f, 0f), b = new(right, 3.5f, 0.2f), mid = (a + b) * 0.5f + Vector3.down * 0.18f;
                    BoneParts.Cord(r, a, mid, 0.025f);
                    BoneParts.Cord(r, mid, b, 0.025f);
                    for (int i = 0; i < 6; i++)
                    {
                        var at = Vector3.Lerp(a, b, (i + 0.7f) / 6.4f) + Vector3.down * 0.13f;
                        if (kind == 0) BoneSkin.Fish(r, at, 0.5f + 0.12f * U(seed, i, 9135), 0f, seed + i);
                        else if (kind == 1) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.NewKelp, at + Vector3.down * 0.3f, new Vector3(0.17f, 0.6f + 0.2f * U(seed, i, 9137), 0.02f), Quaternion.Euler(3f, 12f * i, 0f));
                        else if (i % 2 == 0) foreach (bool back in new[] { false, true }) new Grown(r).Sheet(3, 2, (u, v) => at + new Vector3((u / 3f - 0.5f) * 0.55f, -0.36f * v, 0.05f * Mathf.Sin(u * 2f + v)), (_, _) => i == 2 ? BoneSkin.Ochre : CityLooks.Linen, false, back);
                    }
                }, level: level, near: true);
            }
        }
        Over(BoneLandingWays.Comb, 6f, 62f, 3.4f, 0.8f, 3.9f);
        Over(BoneLandingWays.Needle, 3f, 33f, 3f, 0.85f, 3.4f);
        Over(BoneLandingWays.Spine, 30f, 84f, 6.4f, 0.72f, 5f);
        Over(BoneLandingWays.Pos, 12f, 45f, 5f, 0.7f, 3.9f);
        Over(BoneLandingWays.Newa, 18f, 60f, 6f, 0.5f, 3.1f);
        Over(BoneLandingWays.FishSteps, 3f, 30f, 4f, 0.7f, 3.8f);
    }

    static float Wall(Vector2 p, Vector2 way, BoneWay own)
    {
        for (float s = own.half; s < 5.5f; s += 0.1f)
            foreach (var h in BoneLanding.Houses)
                if (BoneLaying.ToHouse(h, p + way * s) < -0.15f) return s;
        return 9f;
    }
}
