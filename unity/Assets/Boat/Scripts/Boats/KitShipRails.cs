using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;
using static ShipParts;

// The ship's rails in kit parts (ShipParts lays them in order): caps, turned posts and rails along her sides with the gangways' ports left open, across the decks' edges with the stairs left open, round the hatch; and each as a wall a walker meets.
public static class KitShipRails
{
    const float PostEvery = 0.3f, CapWide = 0.14f;

    public static void RailRun(KitShipLaid laid, string name, IList<Vector3> feet, IList<float> tops, float floor, bool posts = true, float skipNearX = -1f, bool endPosts = true)
    {
        for (int i = 0; i + 1 < feet.Count; i++)
        {
            var a = feet[i];
            var b = feet[i + 1];
            var ta = new Vector3(a.x, tops[i], a.z);
            var tb = new Vector3(b.x, tops[i + 1], b.z);
            var ext = (tb - ta).normalized * 0.03f;
            laid.Between(Kind.Rail, KitLook.Sealed, Shape.Box, ta - ext, tb + ext, RailThick, RailThick * 0.8f, name, Vector3.up, i % 2 == 1);
            laid.walls.Add(new Wall(name, new Vector2(a.x, a.z), new Vector2(b.x, b.z), floor, Mathf.Min(tops[i], tops[i + 1]), true));
            if (!posts) continue;
            float len = new Vector2(b.x - a.x, b.z - a.z).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / PostEvery));
            for (int k = i == 0 ? 0 : 1; k <= n; k++)
            {
                float u = k / (float)n;
                var foot = Vector3.Lerp(a, b, u);
                if (skipNearX >= 0f && Mathf.Abs(foot.x) < skipNearX) continue;
                if (!endPosts && ((i == 0 && k == 0) || (i + 2 == feet.Count && k == n))) continue;
                float top = Mathf.Lerp(tops[i], tops[i + 1], u) - RailThick * 0.4f;
                if (top - foot.y < 0.05f) continue;
                laid.Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, foot, new Vector3(foot.x, top, foot.z), PostThick, PostThick, name, Vector3.forward);
            }
        }
    }

    public static void Lay(KitShipLaid laid)
    {
        float end = ShipPlan.Bow - 0.45f;
        foreach (float side in new[] { -1f, 1f })
        {
            string name = side < 0f ? "the port rail" : "the starboard rail";
            SideRun(laid, name, side, ShipPlan.Stern + 0.06f, ShipPlan.Break, ShipPlan.WheelDeck, CastleTop);
            SideRun(laid, name, side, ShipPlan.Break, ShipPlan.Forecastle, ShipPlan.MainDeck, Sheer);
            SideRun(laid, name, side, ShipPlan.Forecastle, end, ShipPlan.ForeDeck, CastleTop);
        }

        float sternHalf = Half(ShipPlan.Stern) - 0.05f, sternZ = ShipPlan.Stern + 0.06f, sternTop = CastleTop(ShipPlan.Stern);
        laid.Add(Kind.Cap, KitLook.Sealed, Shape.Box, new Vector3(0f, sternTop + CapThick * 0.5f, sternZ - 0.06f), new Vector3(sternHalf * 2f + 0.1f, CapThick, CapWide), Quaternion.identity, "the stern rail");
        RailRun(laid, "the stern rail", new[] { new Vector3(-sternHalf, sternTop + CapThick, sternZ), new Vector3(sternHalf, sternTop + CapThick, sternZ) }, new[] { sternTop + PostHigh, sternTop + PostHigh }, ShipPlan.WheelDeck, endPosts: false);

        Across(laid, "the wheel deck's rail", ShipPlan.Break, ShipPlan.WheelDeck, ShipPlan.WheelStairs());
        Across(laid, "the fore deck's rail", ShipPlan.Forecastle, ShipPlan.ForeDeck, ShipPlan.ForeStairs());
        float frontHalf = Half(ShipPlan.ForeDeckEnd) - 0.05f;
        RailRun(laid, "the fore deck's front rail", new[] { new Vector3(-frontHalf, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd), new Vector3(frontHalf, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd) },
            new[] { ShipPlan.ForeDeck + ShipPlan.Rail, ShipPlan.ForeDeck + ShipPlan.Rail }, ShipPlan.ForeDeck, true, ShipPlan.BowspritDiameter * 0.5f + 0.1f);

        float y = ShipPlan.MainDeck + CoamingHigh, top = ShipPlan.MainDeck + ShipPlan.Rail, hh = ShipPlan.HatchHalf + CoamingThick * 0.5f;
        RailRun(laid, "the hatch's rail", new[] { new Vector3(-hh, y, ShipPlan.HatchAft), new Vector3(-hh, y, ShipPlan.HatchFore + CoamingThick * 0.5f), new Vector3(hh, y, ShipPlan.HatchFore + CoamingThick * 0.5f), new Vector3(hh, y, ShipPlan.HatchAft) },
            new[] { top, top, top, top }, ShipPlan.MainDeck);
    }

    static void SideRun(KitShipLaid laid, string name, float side, float from, float to, float floor, System.Func<float, float> top)
    {
        var feet = new List<Vector3>();
        var tops = new List<float>();
        foreach (var (z0, _) in KitShipLaid.Steps(from, to, 0.5f)) { feet.Add(new Vector3(side * (Half(z0) - 0.05f), top(z0) + CapThick, z0)); tops.Add(top(z0) + PostHigh); }
        feet.Add(new Vector3(side * (Half(to) - 0.05f), top(to) + CapThick, to));
        tops.Add(top(to) + PostHigh);
        for (int i = 0; i + 1 < feet.Count; i++)
        {
            var a = feet[i] - Vector3.up * (CapThick * 0.5f);
            var b = feet[i + 1] - Vector3.up * (CapThick * 0.5f);
            laid.Between(Kind.Cap, KitLook.Sealed, Shape.Box, a, b + (b - a).normalized * 0.02f, CapWide, CapThick, name, Vector3.up, i % 2 == 1);
        }
        if (floor != ShipPlan.MainDeck) { RailRun(laid, name, feet, tops, floor); return; }
        int k = 0;
        var runFeet = new List<Vector3>();
        var runTops = new List<float>();
        for (; k < feet.Count; k++)
        {
            bool inPort = Mathf.Abs(feet[k].z - ShipPlan.GangwayPort) < ShipPlan.GangwayPortHalf;
            if (!inPort) { runFeet.Add(feet[k]); runTops.Add(tops[k]); continue; }
            if (runFeet.Count >= 2) RailRun(laid, name, runFeet, runTops, floor);
            runFeet.Clear();
            runTops.Clear();
        }
        if (runFeet.Count >= 2) RailRun(laid, name, runFeet, runTops, floor);
        laid.openings.Add(new Opening(side < 0f ? "the port gangway's port" : "the starboard gangway's port", OpeningKind.Gangway, new Vector3(side * Half(ShipPlan.GangwayPort), top(ShipPlan.GangwayPort), ShipPlan.GangwayPort), 0.3f, ShipPlan.GangwayPortHalf * 2f));
    }

    static void Across(KitShipLaid laid, string name, float z, float floor, IEnumerable<ShipPlan.Stair> gaps)
    {
        float half = Half(z) - 0.05f, top = floor + ShipPlan.Rail;
        var cuts = new List<(float from, float to)>();
        foreach (var s in gaps) cuts.Add((s.head.x - s.width * 0.5f - StringerThick, s.head.x + s.width * 0.5f + StringerThick));
        cuts.Sort((p, q) => p.from.CompareTo(q.from));
        float at = -half;
        foreach (var (from, to) in cuts)
        {
            RailRun(laid, name, new[] { new Vector3(at, floor, z), new Vector3(from, floor, z) }, new[] { top, top }, floor);
            at = to;
        }
        RailRun(laid, name, new[] { new Vector3(at, floor, z), new Vector3(half, floor, z) }, new[] { top, top }, floor);
    }
}
