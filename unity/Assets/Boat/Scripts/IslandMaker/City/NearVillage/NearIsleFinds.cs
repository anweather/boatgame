using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands on the near isle outside its village: the tern on the top; and for one who walks all the way round by the beach (Round, twelve minutes), what only they find: on the windward side the bones of the first raft with one red rope still sound on its mast, and past it a rope of conches between two leaning poles that the wind plays, a shell for everyone lost at sea; on the far shore a giant clam's shell that sweet water drips into, a gourd beside it; on the evening side a hammock no one in the village speaks of. Also the two stakes at the reef's gap and the gleaners' reef raft.
public sealed class NearIsleFinds : VillageLayer
{
    public static readonly float[] Bearings = { RaftBearing, ShellsBearing, ClamBearing, HammockBearing };
    public static readonly Vector2 Middle = new(0f, -134.26f);
    public const float RaftBearing = 279f, ShellsBearing = 296f, ClamBearing = 186f, HammockBearing = 93f;
    public const float GapHalf = 21f, GapAt = 143f;
    public static readonly Vector2 ReefRaft = new(-31f, 141f);

    NearIsleFinds(HomeVillagePlan plan) : base(plan) { }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(HomeVillagePlan plan)
    {
        var f = new NearIsleFinds(plan);
        f.Tern();
        f.FirstRaft();
        f.WindShells();
        f.SweetClam();
        f.LoneHammock();
        f.Gap();
        return f.all;
    }

    public static Vector2 Ashore(HomeVillagePlan plan, float bearing, float high)
    {
        var way = HomeVillageSite.Compass(bearing);
        for (float r = 200f; r > 0f; r -= 0.5f)
        {
            var p = Middle + way * r;
            if (plan.Ground(plan.site.At(p.x, p.y)) >= high) return p;
        }
        return Middle;
    }

    public static Vector2[] Round(HomeVillagePlan plan)
    {
        const int n = 180;
        var line = Enumerable.Range(0, n + 1).Select(i => Ashore(plan, 14f + 360f * i / n, 0.72f)).ToArray();
        return line.Select((_, i) =>
        {
            var sum = Vector2.zero;
            for (int k = -2; k <= 2; k++) sum += line[((i + k) % n + n) % n];
            return plan.site.At(sum.x / 5f, sum.y / 5f);
        }).ToArray();
    }

    (Vector2 at, Vector3 out_, Vector3 along) Spot(float bearing, float high)
    {
        var way = HomeParts.Way(bearing);
        return (Ashore(plan, bearing, high), way, new Vector3(way.z, 0f, -way.x));
    }

    void Tern()
    {
        var r = New("the tern");
        var at = NearVillageMade.Summit;
        float top = H(at.x, at.y);
        var own = new KitRecipe("plain", "the tern", BuildingRole.Street, true, 1f, 1f, 733);
        NearTern.Lay(own, (x, z) => H(at.x + x, at.y + z));
        all.RemoveAt(all.Count - 1);
        var world = site.At(at.x, at.y);
        all.Add((own, new Vector3(world.x, top, world.y), site.Facing));
        _ = r;
    }

    void FirstRaft()
    {
        var r = New("the first raft");
        var (at, out_, along) = Spot(RaftBearing, 0.95f);
        Vector3 P(float a, float o, float up) { var p = new Vector3(at.x, 0f, at.y) + along * a + out_ * o; return G(p.x, p.z, up); }
        r.Begin(KitPart.Plank, CityLooks.HomeGrey);
        for (int k = 0; k < 9; k++)
        {
            float a = -2.2f + 0.55f * k, from = -3.6f - 0.9f * U(k, 8801), to = 2.4f + 1.1f * U(k, 8803);
            if (k is 6) to = -0.6f;
            HomeParts.Bar(r, k % 4 == 1 ? CityLooks.Drift : CityLooks.GreyLog, P(a, from, 0.32f - 0.05f * U(k, 8805)), P(a + 0.12f, to, 0.05f + 0.1f * U(k, 8807)), 0.46f);
        }
        foreach (float o in new[] { -2.6f, -0.4f, 1.6f }) HomeParts.Bar(r, CityLooks.HullBleached, P(-2.6f, o, 0.58f), P(2.6f, o + 0.1f, 0.5f), 0.2f);
        var foot = P(0f, -0.6f, 0.3f);
        var head = foot + new Vector3(0f, 5.6f, 0f) + along * 1.3f - out_ * 0.8f;
        HomeParts.Bar(r, CityLooks.HullBleached, foot, head, 0.22f);
        HomeParts.Bar(r, CityLooks.GreyLog, Vector3.Lerp(foot, head, 0.86f) - along * 1.5f + Vector3.down * 0.5f, Vector3.Lerp(foot, head, 0.86f) + along * 1.1f + Vector3.up * 0.35f, 0.11f);
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Round, CityLooks.FlameDeep, Vector3.Lerp(foot, head, 0.2f + 0.011f * k), new Vector3(0.36f, 0.07f, 0.36f), Quaternion.FromToRotation(Vector3.up, head - foot));
        HomeParts.Bar(r, CityLooks.FlameDeep, Vector3.Lerp(foot, head, 0.2f), P(1.9f, 1.5f, 0.6f), 0.06f);
        var g = new Grown(r);
        g.Leaf(4, 3, (i, j) => Vector3.Lerp(foot, head, 0.84f - 0.13f * j) - along * (0.2f + 0.34f * i * (1f - 0.24f * j)) + Vector3.down * (0.08f * i * i * 0.4f) - out_ * (0.12f * Mathf.Sin(i + j)), CityLooks.OldSail, CityLooks.OldPlait);
        for (int k = 0; k < 7; k++) HomeParts.Fern(r, P(-3.4f + 1.1f * k, -4.2f + 0.5f * (k % 3), -0.02f), 0.6f + 0.3f * U(k, 8809), 810 + k);
        HomeParts.Bush(r, P(1.6f, -3.6f, 0f), new Vector3(1.3f, 1f, 1.2f), CityLooks.FlaxBlue, 818);
        for (int k = 0; k < 12; k++) HomeParts.Stone(r, P(-0.6f + 0.22f * (k % 6), -5.1f - 0.4f * (k / 6), 0.04f), new Vector3(0.13f, 0.1f, 0.11f), 30f * k, 820 + k, k is 4 or 9 ? CityLooks.OldCoral : CityLooks.Coral);
    }

    void WindShells()
    {
        var r = New("the wind's shells");
        var (at, out_, along) = Spot(ShellsBearing, 1.35f);
        Vector3 P(float a, float o, float up) { var p = new Vector3(at.x, 0f, at.y) + along * a + out_ * o; return G(p.x, p.z, up); }
        Vector3 a0 = P(-6f, 0f, 3.7f) + out_ * 0.7f, b0 = P(6f, 0f, 3.9f) + out_ * 0.8f;
        HomeParts.Bar(r, CityLooks.HullBleached, P(-6.4f, -0.9f, -0.5f), a0 + (a0 - P(-6.4f, -0.9f, -0.5f)).normalized * 0.5f, 0.24f);
        HomeParts.Bar(r, CityLooks.HullBleached, P(6.4f, -0.9f, -0.5f), b0 + (b0 - P(6.4f, -0.9f, -0.5f)).normalized * 0.5f, 0.24f);
        StiltParts.Line(r, a0, b0, 0.55f, 0.06f, 14);
        for (int k = 0; k < 15; k++)
        {
            float t = (k + 0.5f) / 15f, l = 0.35f + 0.75f * U(k, 8811);
            var on = Vector3.Lerp(a0, b0, t) + Vector3.down * (0.55f * 4f * t * (1f - t));
            HomeParts.Bar(r, CityLooks.Linen, on, on + Vector3.down * l, 0.022f, SolidShape.Box);
            r.Add(SolidShape.Cone, k == 11 ? CityLooks.FlameDeep : k % 3 == 0 ? CityLooks.Stockfish : CityLooks.Coral, on + Vector3.down * (l + 0.16f), new Vector3(0.27f, 0.4f, 0.23f), Quaternion.Euler(165f, 40f * k, 14f));
        }
    }

    public static void Clam(KitRecipe r, Vector3 at, Quaternion by, float size, string water, int seed)
    {
        var g = new Grown(r);
        const int n = 16, rings = 4;
        for (int half = 0; half < 2; half++)
        {
            bool lid = half == 1;
            Vector3 P(int i, int j)
            {
                float a = Mathf.PI * i / n, t = (float)j / rings, wave = 1f + 0.12f * t * Mathf.Cos(i * 2.4f), reach = size * t * wave;
                var p = new Vector3(-Mathf.Cos(a) * reach * 1.15f, size * 0.42f * t * t, Mathf.Sin(a) * reach * 1.05f - size * 0.45f);
                if (!lid) return at + by * (p + Vector3.up * 0.04f);
                var turned = Quaternion.Euler(-78f, 0f, 0f) * new Vector3(p.x, p.y, p.z + size * 0.45f);
                return at + by * (new Vector3(turned.x, turned.y + 0.1f * size, turned.z - size * 0.45f));
            }
            g.Sheet(n, rings, P, (i, j) => j == rings - 1 ? CityLooks.SaltWhite : i % 2 == 0 ? CityLooks.OldCoral : CityLooks.Coral);
            g.Sheet(n, rings, P, (_, _) => CityLooks.Coral, false, true);
        }
        g.Sheet(n, 1, (i, j) => at + by * new Vector3(-Mathf.Cos(Mathf.PI * i / n) * size * 0.92f * j, size * 0.3f, Mathf.Sin(Mathf.PI * i / n) * size * 0.84f * j - size * 0.42f), (_, _) => water, false, true);
        _ = seed;
    }

    void SweetClam()
    {
        var r = New("the sweet clam");
        var (at, out_, along) = Spot(ClamBearing, 1.5f);
        Vector3 P(float a, float o, float up) { var p = new Vector3(at.x, 0f, at.y) + along * a + out_ * o; return G(p.x, p.z, up); }
        for (int k = 0; k < 13; k++)
        {
            float a = -2.9f + 0.5f * k, back = -2.2f - 0.7f * Mathf.Cos(a * 0.55f), high = 0.55f + 0.95f * Mathf.Cos(a * 0.5f);
            HomeParts.Stone(r, P(a, back, 0.3f * high), new Vector3(0.62f, Mathf.Max(0.25f, high), 0.6f), 47f * k, 840 + k, k % 3 == 0 ? CityLooks.Mossed : CityLooks.Damp);
        }
        Clam(r, P(0f, -0.4f, 0f), Quaternion.LookRotation(out_, Vector3.up), 1.1f, CityLooks.Tidepool, 854);
        var lip = P(0f, -1.7f, 1.55f);
        HomeParts.Bar(r, CityLooks.LeafLight, lip - out_ * 0.5f + Vector3.up * 0.1f, lip + out_ * 0.55f, 0.12f);
        HomeParts.Bar(r, CityLooks.Linen, lip + out_ * 0.55f, P(0f, -1.05f, 0.42f), 0.03f, SolidShape.Box);
        r.Add(SolidShape.Dome, CityLooks.GourdSkin, P(1.5f, 0f, 0.12f), new Vector3(0.3f, 0.2f, 0.3f), Quaternion.Euler(180f, 0f, 0f));
        for (int k = 0; k < 11; k++) HomeParts.Fern(r, P(-3.3f + 0.66f * k, -1.75f + 0.35f * (k % 2) - 0.5f * Mathf.Cos(0.5f * (-3.3f + 0.66f * k)), 0f), 0.55f + 0.4f * U(k, 8821), 856 + k);
        HomeParts.Taro(r, P(-1.9f, -1f, 0f), 1f, 868);
        HomeParts.Taro(r, P(2.2f, -1.2f, 0f), 1.2f, 869);
    }

    void LoneHammock()
    {
        var r = New("the hammock no one speaks of");
        var (at, out_, along) = Spot(HammockBearing, 1.6f);
        Vector3 P(float a, float o, float up) { var p = new Vector3(at.x, 0f, at.y) + along * a + out_ * o; return G(p.x, p.z, up); }
        Vector3 a0 = P(-2.1f, 0f, 1.75f), b0 = P(2.1f, 0f, 1.75f);
        HomeParts.Bar(r, CityLooks.TreeBark, P(-2.3f, -0.1f, -0.4f), a0 + Vector3.up * 0.4f, 0.17f);
        HomeParts.Bar(r, CityLooks.TreeBark, P(2.3f, -0.1f, -0.4f), b0 + Vector3.up * 0.4f, 0.17f);
        Hammock(r, a0, b0, CityLooks.Saffron);
        for (int k = 0; k < 9; k++) if (k == 8) HomeParts.Ball(r, CityLooks.GlassGreen, P(1.6f, 1.5f, 0.14f), Vector3.one * 0.32f); else r.Add(SolidShape.Dome, CityLooks.Coral, P(-1.6f + 0.4f * k, 1.5f, 0.04f), new Vector3(0.2f, 0.14f, 0.17f), Quaternion.Euler(0f, 60f * k, 0f));
        StiltParts.Slat(r, CityLooks.OldRed, P(-3.1f, -1.3f, 0.55f), P(2.5f, -1.4f, 0.72f), 0.72f, 0.07f, (out_ + Vector3.up * 0.25f).normalized);
        StiltParts.Slat(r, CityLooks.Gilding, P(-2.7f, -1.24f, 0.88f), P(0.6f, -1.3f, 0.98f), 0.09f, 0.03f, (out_ + Vector3.up * 0.25f).normalized);
        StiltParts.Lettered(r, P(-0.6f, -1.22f, 0.62f), along, 2.8f, 0.3f, 7, 879);
        for (int k = 0; k < 6; k++) HomeParts.Bush(r, P(-4f + 1.6f * k, -1.9f - 0.4f * (k % 2), 0f), new Vector3(1.2f, 0.9f, 1.1f), k % 2 == 0 ? CityLooks.FlaxBlue : CityLooks.Coral, 880 + k);
    }

    void Gap()
    {
        var r = New("the stakes at the gap");
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 foot = G(s * (GapHalf + 1.8f), GapAt, -0.5f), head = new(s * (GapHalf + 1.5f), 4.6f, GapAt);
            HomeParts.Bar(r, CityLooks.TreeBark, foot, head, 0.24f);
            for (int k = 0; k < 6; k++) NearInsides.Hank(r, head + Vector3.down * (0.32f * k) + HomeParts.Way(80f * k) * 0.14f, 1f, 0.34f, k == 5 ? CityLooks.FlameDeep : CityLooks.Linen, 890 + k);
            HomeParts.Lamp(r, head + new Vector3(-s * 0.35f, 0.1f, 0f), 0.35f, 899 + (int)s, 1.4f);
            for (int k = 0; k < 8; k++) HomeParts.Stone(r, new Vector3(foot.x, foot.y + 0.35f, foot.z) + HomeParts.Way(45f * k) * 0.6f, new Vector3(0.42f, 0.38f, 0.36f), 45f * k, 900 + k, CityLooks.OldCoral);
        }
        r = New("the gleaners' reef raft");
        var at = new Vector3(ReefRaft.x, 0.02f, ReefRaft.y);
        for (int k = 0; k < 7; k++) HomeParts.Bar(r, k % 3 == 1 ? CityLooks.Drift : CityLooks.TreeBark, at + new Vector3(-0.96f + 0.32f * k, 0f, -1.7f - 0.2f * (k % 2)), at + new Vector3(-0.96f + 0.32f * k, 0f, 1.7f + 0.2f * (k % 3)), 0.3f);
        foreach (float z in new[] { -1.1f, 1.1f }) HomeParts.Bar(r, CityLooks.DarkWood, at + new Vector3(-1.2f, 0.2f, z), at + new Vector3(1.2f, 0.2f, z), 0.12f);
        HomeParts.Basket(r, at + new Vector3(-0.4f, 0.16f, 0.5f), 0.52f, 0.36f, CityLooks.Coral, 905);
        HomeParts.Basket(r, at + new Vector3(0.45f, 0.16f, -0.2f), 0.46f, 0.32f, CityLooks.FlameDeep, 906);
        HomeParts.Bar(r, CityLooks.Drift, at + new Vector3(0.8f, 0.25f, -1.8f), at + new Vector3(0.7f, 0.25f, 1.5f), 0.05f);
    }
}
