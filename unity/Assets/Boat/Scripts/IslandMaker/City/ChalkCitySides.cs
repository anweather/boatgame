using System.Collections.Generic;
using UnityEngine;
using static ChalkCityParts;

// The long walls of the chalk city's houses (#1785): what people did to a side or a back over the years, laid on the walls a street sees (CityPlot.seen) and on nothing else. By what the house is: a home has small windows, a side door, an opening bricked up in chalk, its winter wood under a straw pentice, a ladder on pegs; a shop or a works has more wood and more stopped openings. Where the ground falls away nothing stands on it. All of it is fine work, left out past the near line.
public static class ChalkCitySides
{
    public const float Slot = 2.7f, Edge = 0.75f, WindowWide = 0.62f, WindowHigh = 0.8f, WallLeast = 1.9f, Proud = 0.02f, Deep = 0.28f, StoreyHigh = 2.8f, Bare = 3.6f;
    const int Salt = 6201;

    enum Thing { Window, Stopped, Wood, Ladder, Door, Nothing }

    static readonly Thing[] Home = { Thing.Window, Thing.Wood, Thing.Window, Thing.Stopped, Thing.Window, Thing.Ladder, Thing.Door };
    static readonly Thing[] Poor = { Thing.Window, Thing.Wood, Thing.Stopped, Thing.Window, Thing.Ladder };
    static readonly Thing[] Work = { Thing.Wood, Thing.Stopped, Thing.Window, Thing.Ladder, Thing.Stopped, Thing.Door };

    readonly struct Side
    {
        public readonly Vector3 from, along, outward;
        public readonly float run, high;

        public Side(Vector3 from, Vector3 along, Vector3 outward, float run, float high) => (this.from, this.along, this.outward, this.run, this.high) = (from, along, outward, run, high);

        public Vector3 At(float a, float y, float over) => from + along * a + Vector3.up * y + outward * over;

        public void Box(KitRecipe r, string look, float a0, float a1, float y0, float y1, float in_, float out_)
        {
            Vector3 p = At(a0, y0, in_), q = At(a1, y1, out_);
            r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
        }
    }

    public static bool Walls(KitRecipe r) => r.role is BuildingRole.House or BuildingRole.PoorHouse or BuildingRole.Shop or BuildingRole.Works or BuildingRole.Store && !r.Walled;

    static IEnumerable<Side> Sides(KitRecipe r, PlotSides seen, bool mirrored)
    {
        if (mirrored) seen = CityBeside.Mirrored(seen);
        foreach (var b in r.block)
        {
            if (b.shape != SolidShape.Box || b.look != Flint) continue;
            b.Bounds(out var lo, out var hi);
            float high = hi.y - r.floor;
            if (high < WallLeast) continue;
            if ((seen & PlotSides.Left) != 0) yield return new Side(new Vector3(lo.x, r.floor, lo.z), Vector3.forward, Vector3.left, hi.z - lo.z, high);
            if ((seen & PlotSides.Right) != 0) yield return new Side(new Vector3(hi.x, r.floor, lo.z), Vector3.forward, Vector3.right, hi.z - lo.z, high);
            if ((seen & PlotSides.Back) != 0) yield return new Side(new Vector3(lo.x, r.floor, hi.z), Vector3.right, Vector3.forward, hi.x - lo.x, high);
        }
    }

    public static void Lay(KitRecipe r, PlotSides seen, bool mirrored, bool steep, int house)
    {
        if (seen == PlotSides.None || !Walls(r)) return;
        var things = r.role == BuildingRole.PoorHouse ? Poor : r.role == BuildingRole.House ? Home : Work;
        bool door = false;
        r.Fine();
        int from = Mathf.FloorToInt(Seeded.Unit(house, Salt) * things.Length), n = 0;
        foreach (var s in new List<Side>(Sides(r, seen, mirrored)))
        {
            int slots = Mathf.Max(1, Mathf.FloorToInt((s.run - Edge * 2f) / Slot + 0.35f));
            float each = (s.run - Edge * 2f) / slots;
            if (each < 1f) continue;
            for (int i = 0; i < slots; i++, n++)
            {
                var thing = things[(from + n) % things.Length];
                if (thing == Thing.Door && (door || steep)) thing = Thing.Window;
                if (thing == Thing.Wood && steep) thing = Thing.Ladder;
                float a = Edge + each * (i + 0.5f) + (Seeded.Unit(house + n * 31, Salt + 1) - 0.5f) * Mathf.Min(0.6f, each - 1.2f);
                if (!Clear(r, s, a, thing == Thing.Door ? 1f : 1.3f)) continue;
                door |= thing == Thing.Door;
                Put(r, s, thing, a, house + n * 57);
                if (s.high > StoreyHigh + 1.9f && Seeded.Unit(house + n * 31, Salt + 2) < 0.45f) Window(r, s, a, StoreyHigh + 0.75f);
            }
        }
        r.FineTo();
    }

    static bool Clear(KitRecipe r, Side s, float a, float wide)
    {
        Vector3 p = s.At(a - wide * 0.5f, 0.5f, 0.02f), q = s.At(a + wide * 0.5f, 1.9f, 0.5f), lo = Vector3.Min(p, q), hi = Vector3.Max(p, q);
        foreach (var k in r.near)
        {
            k.Bounds(out var from, out var to);
            if (from.x < hi.x && to.x > lo.x && from.y < hi.y && to.y > lo.y && from.z < hi.z && to.z > lo.z) return false;
        }
        foreach (var b in r.block)
        {
            b.Bounds(out var from, out var to);
            if (b.shape == SolidShape.Box && from.x < hi.x - 0.05f && to.x > lo.x + 0.05f && from.z < hi.z - 0.05f && to.z > lo.z + 0.05f) return false;
        }
        return true;
    }

    static void Put(KitRecipe r, Side s, Thing thing, float a, int own)
    {
        r.Begin(KitPart.Panel, Oak);
        switch (thing)
        {
            case Thing.Window:
                Window(r, s, a, s.high < 2.5f ? 0.85f : 1.1f);
                break;
            case Thing.Door:
                s.Box(r, CityLooks.AgedOak, a - 0.45f, a + 0.45f, 0f, 1.95f, -0.05f, Proud);
                s.Box(r, CityLooks.RoughOak, a - 0.6f, a + 0.6f, 1.95f, 2.12f, -0.02f, 0.05f);
                foreach (float up in new[] { 0.35f, 1.55f }) s.Box(r, CityLooks.Soot, a - 0.42f, a + 0.3f, up, up + 0.06f, 0f, Proud * 2f);
                break;
            case Thing.Stopped:
                float high = Mathf.Min(1.75f, s.high - 0.55f), low = own % 2 == 0 ? 0.12f : 0.75f;
                s.Box(r, CityLooks.ChalkBlocks, a - 0.48f, a + 0.48f, low, high, -0.05f, Proud);
                s.Box(r, CityLooks.RoughOak, a - 0.66f, a + 0.66f, high, high + 0.16f, -0.05f, Proud * 2f);
                break;
            case Thing.Wood:
                Wood(r, s, a, own);
                break;
            case Thing.Ladder:
                Ladder(r, s, a);
                break;
        }
    }

    static void Window(KitRecipe r, Side s, float a, float sill)
    {
        float top = Mathf.Min(sill + WindowHigh, s.high - 0.35f);
        if (top - sill < 0.5f) return;
        s.Box(r, CityLooks.LeadedPane, a - WindowWide * 0.5f, a + WindowWide * 0.5f, sill, top, -0.05f, Proud * 0.5f);
        s.Box(r, CityLooks.RoughOak, a - WindowWide * 0.5f - 0.12f, a + WindowWide * 0.5f + 0.12f, top, top + 0.14f, -0.05f, 0.05f);
        s.Box(r, CityLooks.ChalkBlocks, a - WindowWide * 0.5f - 0.08f, a + WindowWide * 0.5f + 0.08f, sill - 0.1f, sill, -0.05f, 0.07f);
        Vector3 p = s.At(a - WindowWide * 0.5f, sill, 0f), q = s.At(a + WindowWide * 0.5f, top, Proud);
        r.Window(Vector3.Min(p, q) - Vector3.one * 0.01f, Vector3.Max(p, q) + Vector3.one * 0.01f);
    }

    static void Wood(KitRecipe r, Side s, float a, int own)
    {
        float wide = 0.62f + 0.3f * Seeded.Unit(own, Salt + 3), high = 0.7f + 0.45f * Seeded.Unit(own, Salt + 4);
        s.Box(r, CityLooks.LogEnds, a - wide, a + wide, -0.2f, high, 0f, Deep);
        s.Box(r, CityLooks.LogEnds, a - wide, a + wide * (0.2f + 0.6f * Seeded.Unit(own, Salt + 6)), high, high + 0.2f, 0f, Deep - 0.05f);
        float roof = Mathf.Min(high + 0.5f, s.high - 0.2f);
        r.Begin(KitPart.Panel, CityLooks.Combed);
        Vector3 lo = s.At(a, roof, 0f), hi = s.At(a, roof - 0.24f, 0.46f), way = hi - lo;
        r.Add(SolidShape.Box, CityLooks.Combed, (lo + hi) * 0.5f, new Vector3(wide * 2f + 0.4f, 0.13f, way.magnitude), Quaternion.LookRotation(way.normalized, Vector3.up));
        r.Begin(KitPart.Panel, Oak);
        foreach (int hand in new[] { -1, 1 }) s.Box(r, CityLooks.RoughOak, a + hand * (wide + 0.06f) - 0.04f, a + hand * (wide + 0.06f) + 0.04f, -0.2f, roof - 0.2f, Deep, Deep + 0.08f);
    }

    static void Ladder(KitRecipe r, Side s, float a)
    {
        float half = Mathf.Min(1.25f, a - 0.2f), y = Mathf.Min(1.45f, s.high - 0.75f);
        foreach (float up in new[] { 0f, 0.36f }) s.Box(r, CityLooks.AgedOak, a - half, a + half, y + up, y + up + 0.06f, 0.07f, 0.12f);
        for (float x = -half + 0.25f; x < half; x += 0.5f) s.Box(r, CityLooks.AgedOak, a + x, a + x + 0.045f, y + 0.05f, y + 0.37f, -0.02f, 0.11f);
    }
}
