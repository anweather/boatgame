using System;
using System.Collections.Generic;
using UnityEngine;

// The home village's houses as they are seen from afar (#1766), a couple of hundred faces each from the same hut, rim and roof their whole shapes grow from: the wall, the bell of thatch with its overhang, its thickness, the ring of stones or the posts, floor and steps of a house on stilts, the open houses' posts with the air between them. KitAfar paints what is on them.
public static class HomeAfar
{
    public const int RoundSides = 12;
    const float BaysAFace = 2f;
    const float Lip = 0.18f, Under = 0.13f, Below = -0.06f;
    const float Finial = 1.08f, BoatFinial = 1.55f, Collar = 0.3f, StoneLow = 0.33f;
    static readonly float[] Courses = { 0f, 0.2f, 0.46f, 0.76f, 1f };

    public static CityAfar Together(IReadOnlyList<(SettlementBuilding house, KitRecipe recipe)> houses, HomeVillagePlan plan, string folder)
    {
        var shapes = new AfarShape[houses.Count];
        long print = houses.Count;
        for (int i = 0; i < shapes.Length; i++)
        {
            var b = houses[i].house;
            shapes[i] = Of(b, plan, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            print = KitPrint.With(print, KitPrint.Of(houses[i].recipe));
            foreach (var face in shapes[i].faces)
                foreach (var p in face.at) print = KitPrint.With(print, p);
        }
        var village = new CityAfar(print, shapes.Length);
        if (folder != null && CityAfarKept.Read(folder, village)) return village;
        Painted(village, houses, shapes);
        if (folder != null) CityAfarKept.Write(folder, village);
        return village;
    }

    static void Painted(CityAfar village, IReadOnlyList<(SettlementBuilding house, KitRecipe recipe)> houses, AfarShape[] shapes)
    {
        var skins = new KitMesh.Skin[shapes.Length];
        var sheets = new AfarSheet[shapes.Length];
        LowWork.For(0, shapes.Length, i => skins[i] = KitAfar.Pictured(new AfarWhole(KitMesh.Of(houses[i].recipe)), shapes[i], sheets[i] = new AfarSheet()));
        village.made.Clear();
        for (int i = 0; i < skins.Length; i++)
        {
            village.madeOf[i] = i;
            village.made.Add(new CityAfar.Made { skin = skins[i] });
            village.sheet.Take(sheets[i]);
        }
        village.sheet.Pack();
    }

    public static AfarShape Of(SettlementBuilding b, HomeVillagePlan plan, Func<Vector2, float> below)
    {
        float Ground(Vector2 p) => below?.Invoke(new Vector2(b.wide * 0.5f - p.x, b.deep * 0.5f - p.y)) ?? 0f;
        var s = new AfarShape();
        if (b.kit == HomeVillageKit.Sails) SailHouse(s);
        else if (plan.huts[b.seed] is var h && h.form == HomeForm.Shed) Shed(s, h, Ground);
        else House(s, h, Ground);
        return s.Moved(Quaternion.Euler(0f, 180f, 0f), new Vector3(b.wide * 0.5f, 0f, b.deep * 0.5f));
    }

    static float[] Runs(HomeRim rim)
    {
        var runs = new List<float>();
        if (rim.lx < 0.3f && rim.lz < 0.3f)
        {
            for (int i = 0; i < RoundSides; i++) runs.Add(rim.length * i / RoundSides);
            return runs.ToArray();
        }
        float turn = Mathf.PI * 0.5f * rim.r, at = rim.lx;
        foreach (float side in new[] { rim.lz, rim.lx, rim.lz, rim.lx })
        {
            foreach (float t in side < 0.3f ? new[] { 0f, 0.5f } : new[] { 0f, 0.5f, 1f }) runs.Add(at + turn * t);
            at += turn + side * 2f;
        }
        return runs.ToArray();
    }

    static void Roof(AfarShape s, HomeRoof roof, float finial)
    {
        var runs = Runs(roof.rim);
        int n = runs.Length;
        s.Round(n, 1, (i, j) => roof.At(runs[i], 0f, j == 0 ? Below : Under), s.Soft());
        s.Round(n, Courses.Length - 1, (i, j) => roof.At(runs[i], Courses[j], Mathf.Lerp(Under, Lip, Mathf.Clamp01(Courses[j] * 2f)) * (1f - Courses[j] * 0.35f)), s.Soft());
        if (roof.rim.lx < 0.3f)
        {
            float top = roof.At(0f, 1f).y;
            Tuft(s, new Vector3(0f, top - 0.25f, 0f), new Vector3(0f, top + 0.58f, 0f), 0.34f);
            return;
        }
        Ridge(s, roof, finial);
    }

    static void Tuft(AfarShape s, Vector3 foot, Vector3 tip, float round)
    {
        int soft = s.Soft();
        for (int i = 0; i < 4; i++) s.Add(soft, foot + HomeParts.Way(90f * i) * round, foot + HomeParts.Way(90f * (i + 1)) * round, tip);
    }

    static void Ridge(AfarShape s, HomeRoof roof, float finial)
    {
        const int n = 4;
        const float thick = 0.24f;
        float half = roof.rim.lx * 0.82f + 0.25f;
        Vector3 At(int i)
        {
            float t = 2f * i / n - 1f, x = t * half;
            return new Vector3(x, roof.eaves + roof.rise + roof.arch * (1f - Mathf.Pow(Mathf.Abs(x) / (roof.rim.lx + roof.rim.r), 2f)) + 0.1f + 0.2f * Mathf.Pow(Mathf.Abs(t), 6f), 0f);
        }
        int soft = s.Soft();
        for (int i = 0; i < n; i++)
            foreach (float side in new[] { -1f, 1f })
                s.Facing(soft, new Vector3(0f, 0.5f, side), At(i) + new Vector3(0f, -0.14f, side * thick), At(i + 1) + new Vector3(0f, -0.14f, side * thick), At(i + 1) + Vector3.up * thick, At(i) + Vector3.up * thick);
        float x = roof.rim.lx * 0.82f + 0.2f, y = roof.eaves + roof.rise;
        foreach (float side in new[] { -1f, 1f })
        {
            var foot = new Vector3(side * x, y, 0f);
            foreach (float face in new[] { -1f, 1f })
                s.Facing(AfarShape.Hard, Vector3.forward * face, foot + Vector3.left * 0.05f, foot + Vector3.right * 0.05f, foot + new Vector3(side * 0.34f + 0.12f, finial, 0f), foot + new Vector3(side * 0.34f - 0.12f, finial, 0f));
        }
    }

    static void House(AfarShape s, HomeHut h, Func<Vector2, float> under)
    {
        var rim = HomeVillageKit.RimOf(h);
        float top = HomeVillageKit.WallTop(h);
        Walls(s, h, rim, top);
        Roof(s, HomeVillageKit.RoofOf(h), h.household.trade == HomeTrade.Boatwright ? BoatFinial : Finial);
        if (h.raise == HomeRaise.Stilts) Stilts(s, h, under);
        else Stones(s, rim, under);
    }

    static void Walls(AfarShape s, HomeHut h, HomeRim rim, float top)
    {
        float left = rim.length - HomeVillageKit.DoorWide, half = HomeVillageKit.DoorWide * 0.5f;
        int n = Mathf.Max(4, Mathf.RoundToInt(left / 1.2f));
        float each = left / n;
        var bays = HomeVillageKit.BaysOf(h);
        var open = new List<int>();
        for (int k = 0; k < n; k++)
            if (bays(k, n) == HomeBay.Open) open.Add(k);
        Vector3 P(float run, float y) => rim.At(run, y, 0.03f);
        if (open.Count == 0)
        {
            var runs = Runs(rim);
            s.Round(runs.Length, 1, (i, j) => P(runs[i], j == 0 ? -0.05f : top), s.Soft());
            return;
        }
        int soft = s.Soft();
        void Stretch(float from, float to, float high)
        {
            int m = Mathf.Max(1, Mathf.RoundToInt((to - from) / (BaysAFace * each)));
            s.Along(m, 1, (i, j) => P(Mathf.Lerp(from, to, (float)i / m), j == 0 ? -0.05f : high), soft);
        }
        float at = -half;
        for (int k = 0; k <= n; k++)
        {
            bool holed = k < n && open.Contains(k), was = k > 0 && open.Contains(k - 1);
            if (holed == was && k < n) continue;
            float here = half + k * each;
            Stretch(at, here, was ? HomeWall.LowKnee : top);
            at = here;
        }
        foreach (int k in open)
            foreach (float run in open.Contains(k + 1) ? new[] { half + k * each } : new[] { half + k * each, half + (k + 1) * each }) s.Post(rim.At(run, 0f), rim.At(run, top), 0.15f);
    }

    static void Stones(AfarShape s, HomeRim rim, Func<Vector2, float> under)
    {
        var runs = Runs(rim);
        s.Round(runs.Length, 2, (i, j) =>
        {
            var p = rim.At(runs[i], -0.02f, j == 0 ? 0.6f : j == 1 ? 0.52f : 0f);
            return j > 0 ? p : new Vector3(p.x, Mathf.Min(0f, under(new Vector2(p.x, p.z))) - StoneLow, p.z);
        }, s.Soft());
    }

    static void Stilts(AfarShape s, HomeHut h, Func<Vector2, float> under)
    {
        float w = h.wide * 0.5f + 0.34f, front = h.deep * 0.5f + 0.45f, back = -h.deep * 0.5f - 0.4f;
        foreach (var post in h.posts)
        {
            var p = h.Local(post);
            s.Post(new Vector3(p.x, under(p) - 0.3f, p.y), new Vector3(p.x, -0.25f, p.y), Collar);
        }
        Slab(s, new Vector3(-w, -0.3f, back), new Vector3(w, -0.01f, front));
        var foot = h.Local(h.stepFoot);
        float low = under(foot), out_ = Mathf.Max(foot.y + 0.25f, front + 0.4f);
        Vector3 a = new(-0.62f, -0.03f, front), b = new(0.62f, -0.03f, front), c = new(0.62f, low, out_), d = new(-0.62f, low, out_);
        s.Facing(AfarShape.Hard, new Vector3(0f, 1f, 1f), a, b, c, d);
        s.Facing(AfarShape.Hard, new Vector3(0f, -1f, -1f), a, b, c, d);
    }

    static void Slab(AfarShape s, Vector3 lo, Vector3 hi)
    {
        var corners = new[] { new Vector2(lo.x, hi.z), new Vector2(hi.x, hi.z), new Vector2(hi.x, lo.z), new Vector2(lo.x, lo.z) };
        for (int i = 0; i < 4; i++)
        {
            Vector2 p = corners[i], q = corners[(i + 1) % 4];
            s.Add(AfarShape.Hard, new Vector3(p.x, lo.y, p.y), new Vector3(q.x, lo.y, q.y), new Vector3(q.x, hi.y, q.y), new Vector3(p.x, hi.y, p.y));
        }
        s.Facing(AfarShape.Hard, Vector3.up, Array.ConvertAll(corners, c => new Vector3(c.x, hi.y, c.y)));
        s.Facing(AfarShape.Hard, Vector3.down, Array.ConvertAll(corners, c => new Vector3(c.x, lo.y, c.y)));
    }

    static void Shed(AfarShape s, HomeHut h, Func<Vector2, float> under)
    {
        var roof = HomeVillageKit.ShedRoof(h);
        float top = HomeVillageKit.ShedTop(h);
        var own = new AfarShape();
        Roof(own, roof, BoatFinial);
        s.Take(own.Moved(Quaternion.Euler(0f, 90f, 0f), Vector3.zero));
        foreach (var post in h.posts)
        {
            var p = h.Local(post);
            s.Post(new Vector3(p.x, under(p) - 0.3f, p.y), new Vector3(p.x, top, p.y), 0.22f);
        }
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        for (int k = 0; k < 5; k++)
        {
            float z = Mathf.Lerp(-d + 0.8f, d - 0.5f, k / 4f), y = under(new Vector2(0f, z)) + 0.05f;
            foreach (float face in new[] { -1f, 1f }) s.Facing(AfarShape.Hard, Vector3.forward * face, new Vector3(-w * 0.62f, y - 0.08f, z), new Vector3(w * 0.62f, y - 0.08f, z), new Vector3(w * 0.62f, y + 0.08f, z), new Vector3(-w * 0.62f, y + 0.08f, z));
        }
        foreach (float side in new[] { -1f, 1f })
            foreach (float face in new[] { -1f, 1f })
                s.Facing(AfarShape.Hard, Vector3.right * face, new Vector3(side * (w - 0.1f), top - 0.78f, -d + 0.4f), new Vector3(side * (w - 0.1f), top - 0.78f, d - 2.2f), new Vector3(side * (w - 0.1f), top - 0.28f, d - 1.4f), new Vector3(side * (w - 0.1f), top - 0.28f, -d + 0.4f));
    }

    static void SailHouse(AfarShape s)
    {
        var rim = HomeVillageKit.SailsRim;
        const float top = HomeVillageKit.SailsTop;
        Roof(s, HomeVillageKit.SailsRoof(), Finial);
        for (int k = 0; k < HomeVillageKit.SailsPosts; k++)
        {
            var foot = rim.At(rim.length * (k + HomeVillageKit.PostsFrom) / HomeVillageKit.SailsPosts, 0f);
            s.Post(new Vector3(foot.x, -HomeVillageKit.SailsFloor - 0.1f, foot.z), new Vector3(foot.x, top, foot.z), 0.24f);
        }
        float w = HomeVillageKit.SailsWide * 0.5f + 0.4f, d = HomeVillageKit.SailsDeep * 0.5f + 0.4f;
        Stones(s, rim, _ => -HomeVillageKit.SailsFloor);
        s.Facing(AfarShape.Hard, Vector3.up, new Vector3(-w * 0.7f, 0f, -d), new Vector3(w * 0.7f, 0f, -d), new Vector3(w, 0f, -d * 0.4f), new Vector3(w, 0f, d * 0.4f), new Vector3(w * 0.7f, 0f, d), new Vector3(-w * 0.7f, 0f, d), new Vector3(-w, 0f, d * 0.4f), new Vector3(-w, 0f, -d * 0.4f));
    }
}
