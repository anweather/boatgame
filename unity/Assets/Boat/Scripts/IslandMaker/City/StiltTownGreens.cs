using System;
using System.Collections.Generic;
using UnityEngine;

// What grows and is kept on the stilt quarter's mud and water (StiltQuarterWorks): the shell green, the duck pool, the gardens and the gardens afloat.
public sealed partial class StiltQuarterWorks
{
    IEnumerable<Laid> ShellGreen()
    {
        var made = new List<Laid>();
        float walk = StiltQuarter.WalkLevel;
        made.Add(Minders(new(177.1f, 150.2f), Bearing(new Vector2(0.45f, 0.89f)), StiltQuarter.WalkLevel, 2.75f, 1540));

        GreenStair(made, walk);

        HoppingPosts(made, walk);

        RopeSwing(made);

        MudSlide(made);

        ChildrensHut(made);

        WalkingStilts(made, walk);

        ShellRing(made);

        ChildCanoes(made);
        Stakes(made, new Vector2[] { new(191.4f, 169.2f), new(192.2f, 164f), new(192f, 158f), new(190.6f, 152f), new(188f, 147.6f) }, 1600, 0.95f, true);
        foreach (var l in made) yield return l;
    }

    void GreenStair(List<Laid> made, float walk)
    {
        Vector2 head = new(170.6f, 159.8f), foot = new(174.6f, 159.4f);
        var stair = new Laid("green stair", head, 1541);
        {
            var way = (foot - head).normalized;
            var side = new Vector2(-way.y, way.x);
            float g = Mud(foot.x, foot.y), across = Bearing(way);
            int n = Mathf.Max(3, Mathf.RoundToInt((walk - g) / 0.19f));
            for (int k = 1; k <= n; k++) stair.recipe.Add(SolidShape.Box, StiltParts.BoardLook(1541, k, 0.6f), stair.In(Vector2.Lerp(head, foot, (k - 0.5f) / n), Mathf.Lerp(walk, g, k / (n + 1f)) - 0.05f), new Vector3(2f, 0.1f, Vector2.Distance(head, foot) / n + 0.05f), Quaternion.Euler(0f, across, 0f));
            foreach (float s in new[] { -1.05f, 1.05f })
            {
                StiltParts.Slat(stair.recipe, Mangrove, stair.In(head + side * s, walk - 0.1f), stair.In(foot + side * s, g - 0.15f), 0.09f, 0.28f, new Vector3(side.x, 0f, side.y));
                StiltParts.Stilt(stair.recipe, stair.In(foot + side * s, g - 0.4f), stair.In(foot + side * s, g + 0.9f), 0.16f, Datum, 1542);
                StiltParts.Bar(stair.recipe, Grey, stair.In(head + side * s, walk + 0.8f), stair.In(foot + side * s, g + 0.85f), 0.07f);
                StiltParts.Bar(stair.recipe, Grey, stair.In(head + side * s, walk - 0.2f), stair.In(head + side * s, walk + 0.85f), 0.08f);
            }
        }
        made.Add(stair);
    }

    void HoppingPosts(List<Laid> made, float walk)
    {
        Vector2 post = new(170.4f, 152.6f), last = new(176.4f, 154.4f);
        var hopping = new Laid("hopping posts", Vector2.Lerp(post, last, 0.5f), 1543);
        for (int k = 0; k < 10; k++)
        {
            float t = (k + 1f) / 11f;
            var p = Vector2.Lerp(post, last, t) + new Vector2(0.25f, -0.8f) * (0.5f * Mathf.Sin(k * 1.7f));
            float top = Mathf.Lerp(walk - 0.25f, 0.75f, t) + 0.16f * Mathf.Sin(k * 2.3f);
            StiltParts.Stilt(hopping.recipe, hopping.In(p, Mud(p.x, p.y) - 0.5f), hopping.In(p, top), 0.32f, Datum, 1544 + k);
            hopping.recipe.Add(SolidShape.Round, k % 3 == 0 ? Shell : k % 3 == 1 ? Tannin : Pale, hopping.In(p, top + 0.03f), new Vector3(0.44f, 0.09f, 0.44f), Quaternion.identity);
        }
        made.Add(hopping);
    }

    void RopeSwing(List<Laid> made)
    {
        made.Add(Turned("rope swing", new(187.8f, 156.4f), 78f, 1560, r =>
        {
            float g = Mud(187.8f, 156.4f) + Datum, high = Datum + 4.1f;
            foreach (float x in new[] { -2.3f, 2.3f })
            {
                foreach (float z in new[] { -1.15f, 1.15f }) StiltParts.Stilt(r, new Vector3(x * 1.06f, g - 0.5f, z), new Vector3(x, high, z * 0.05f), 0.2f, Datum, 1561);
                StiltParts.Bar(r, Mangrove, new Vector3(x * 1.03f, Datum + 1.7f, -0.68f), new Vector3(x * 1.03f, Datum + 1.7f, 0.68f), 0.1f);
                r.Add(SolidShape.Round, Tannin, new Vector3(x, high - 0.35f, 0f), new Vector3(0.36f, 0.3f, 0.36f), Quaternion.identity);
            }
            StiltParts.Bar(r, Mangrove, new Vector3(-2.8f, high, 0f), new Vector3(2.8f, high + 0.05f, 0f), 0.2f);
            foreach (var (x, lean) in new[] { (-1.1f, 0.75f), (0.95f, -0.12f) })
            {
                var seat = new Vector3(x, Datum + 1.05f + 0.12f * Mathf.Abs(lean), lean);
                foreach (float s in new[] { -0.27f, 0.27f }) StiltParts.Bar(r, CityLooks.Rope, new Vector3(x + s, high, 0f), seat + new Vector3(s, 0f, 0f), 0.045f);
                r.Add(SolidShape.Box, Pale, seat, new Vector3(0.74f, 0.06f, 0.26f), Quaternion.Euler(-lean * 14f, 0f, 0f));
            }
            for (int k = 0; k < 6; k++) r.Add(SolidShape.Cone, k % 2 == 0 ? Shell : Wax, new Vector3(-2f + 0.8f * k, high - 0.24f, 0f), new Vector3(0.16f, 0.24f, 0.16f), Quaternion.identity);
        }));
    }

    void MudSlide(List<Laid> made)
    {
        made.Add(Turned("mud slide", new(183.6f, 149.4f), 12f, 1570, r =>
        {
            float y = StiltQuarter.QuayLevel + Datum, end = Mathf.Max(Mud(184.6f, 154.4f), -0.35f) + Datum + 0.12f;
            StiltParts.Under(r, -0.9f, -3.1f, 0.9f, -1.4f, y, Under(new(183.6f, 149.4f), 12f), Datum, 1571, 1.8f, 0.18f, false, 0.3f);
            StiltParts.Deck(r, -0.95f, -3.1f, 0.95f, -1.4f, y, true, 1571, 0.5f);
            const int parts = 7;
            Vector3 P(float t) => new(0f, Mathf.Lerp(y + 0.05f, end, t * (1.45f - 0.45f * t)), Mathf.Lerp(-1.5f, 3.9f, t));
            for (int k = 0; k < parts; k++)
            {
                Vector3 a = P(k / (float)parts), b = P((k + 1.05f) / parts);
                for (int j = -1; j <= 1; j++) StiltParts.Slat(r, j == 0 ? CityLooks.WornPlank : Pale, a + Vector3.right * (0.27f * j), b + Vector3.right * (0.27f * j), 0.26f, 0.06f, Vector3.up);
                foreach (float s in new[] { -0.47f, 0.47f }) StiltParts.Slat(r, Mangrove, a + new Vector3(s, 0.12f, 0f), b + new Vector3(s, 0.12f, 0f), 0.08f, 0.3f, Vector3.right);
            }
            foreach (float t in new[] { 0.3f, 0.62f })
                foreach (float s in new[] { -0.55f, 0.55f }) StiltParts.Stilt(r, new Vector3(s * 1.15f, Under(new(183.6f, 149.4f), 12f)(new Vector2(s, P(t).z)) - 0.4f, P(t).z), P(t) + new Vector3(s, 0.05f, 0f), 0.15f, Datum, 1572);
        }));
    }

    void ChildrensHut(List<Laid> made)
    {
        made.Add(Turned("children's hut", new(188.6f, 162.6f), 262f, 1580, r =>
        {
            float g = Mud(188.6f, 162.6f) + Datum, y = g + 0.75f, top = y + 1.15f;
            foreach (float x in new[] { -1f, 1f })
                foreach (float z in new[] { -1.15f, 1.15f }) StiltParts.Stilt(r, new Vector3(x * 1.05f, g - 0.4f, z), new Vector3(x, y - 0.05f, z), 0.13f, Datum, 1581);
            StiltParts.Deck(r, -1.15f, -1.4f, 1.15f, 1.3f, y, true, 1582, 0.4f);
            var hole = new StiltParts.Hole(0.2f, y, 0.7f, 1f);
            StiltParts.Daubed(r, true, -0.95f, 0.95f, -0.65f, -1, y, top, CityLooks.OldLimewash, 0f, new[] { hole }, 1583);
            StiltParts.Daubed(r, true, -0.95f, 0.95f, 1.1f, 1, y, top, CityLooks.OldLimewash, 0f, Array.Empty<StiltParts.Hole>(), 1584);
            foreach (float x in new[] { -0.95f, 0.95f }) StiltParts.Daubed(r, false, -0.65f, 1.1f, x, x < 0f ? -1 : 1, y, top, CityLooks.OldLimewash, 0f, new[] { new StiltParts.Hole(0.25f, y + 0.4f, 0.5f, 0.42f) }, 1585);
            var f = new StiltParts.Roof(true, -0.95f, 0.95f, -1.2f, 1.1f, top, 1.35f, 0.32f, 0.2f, 0.25f, 0.34f, 0.5f, 0.3f);
            StiltParts.Gabled(r, f, 1586, 0.2f, true, 0.34f, 0.9f);
            StiltParts.Gable(r, f, -0.65f, top, 1587, false);
            StiltParts.Gable(r, f, 1.12f, top, 1588, false);
            StiltParts.Ladder(r, new Vector3(0.2f, y, -1.42f), new Vector3(0.2f, g - 0.1f, -1.95f), 0.55f, Datum, 1589);
            StiltParts.Slat(r, CityLooks.Madder, new Vector3(-0.1f, y + 1f, -0.76f), new Vector3(-0.12f, y + 0.2f, -0.82f), 0.3f, 0.03f, Vector3.back);
        }));
    }

    void WalkingStilts(List<Laid> made, float walk)
    {
        var leaning = new Laid("walking stilts", new(172.4f, 163.2f), 1590);
        foreach (var (x, z, look) in new[] { (170.62f, 162.6f, CityLooks.Madder), (170.6f, 162.95f, CityLooks.Madder), (170.55f, 163.7f, Shell), (170.5f, 164f, Shell) })
        {
            var p = new Vector2(x + 1.1f, z);
            Vector3 low = leaning.In(p + new Vector2(0.4f, 0f), Mud(p.x + 0.4f, p.y)), high = leaning.In(new Vector2(x, z), walk + 0.95f);
            StiltParts.Bar(leaning.recipe, Pale, low, high, 0.07f);
            leaning.recipe.Add(SolidShape.Box, look, Vector3.Lerp(low, high, 0.3f) + new Vector3(0.1f, 0f, 0f), new Vector3(0.24f, 0.08f, 0.13f), Quaternion.identity);
        }
        made.Add(leaning);
    }

    void ShellRing(List<Laid> made)
    {
        var ring = new Laid("shell ring", new(182.2f, 157.4f), 1591);
        for (int k = 0; k < 26; k++)
        {
            float a = 6.283f * k / 26f, o = k % 2 == 0 ? 2.1f : 2.02f;
            var p = ring.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * o;
            ring.recipe.Add(SolidShape.Dome, k % 4 == 0 ? Tannin : Black, ring.In(p, Mud(p.x, p.y) + 0.05f), new Vector3(0.3f, 0.2f, 0.26f), Quaternion.Euler(0f, 40f * k, 0f));
        }
        foreach (var (x, z, look, wide) in new[] { (0.4f, 0.3f, CityLooks.Madder, 0.32f), (-0.9f, 0.7f, Wax, 0.2f), (-0.5f, -0.8f, Shell, 0.2f) })
            ring.recipe.Add(SolidShape.Round, look, ring.In(ring.at + new Vector2(x, z), Mud(ring.at.x + x, ring.at.y + z) + wide * 0.45f), new Vector3(wide, wide, wide), Quaternion.Euler(20f, 0f, 30f));
        made.Add(ring);
    }

    void ChildCanoes(List<Laid> made)
    {
        foreach (var (x, z, turn, look) in new[] { (177.4f, 168.8f, 70f, Mangrove), (180.2f, 170.4f, 95f, Black), (187.6f, 151.2f, 20f, Mangrove) })
        {
            var p = new Vector2(x, z);
            if (InABuilding(p, 0.5f)) continue;
            var small = new Laid("child canoe", p, 1595 + (int)x);
            StiltParts.Canoe(small.recipe, small.In(p, plan.Afloat(p, 0.12f)), turn, 2.7f, 1595 + (int)x, true, look, true, 0f, 0.85f);
            made.Add(small);
        }
    }

    IEnumerable<Laid> DuckPool()
    {
        var made = new List<Laid>();
        var c = StiltQuarter.DuckPool;
        float turn = StiltQuarter.DuckPoolTurn, rad = turn * Mathf.Deg2Rad;
        Vector2 ax = new(Mathf.Cos(rad), -Mathf.Sin(rad)), az = new(Mathf.Sin(rad), Mathf.Cos(rad)), half = StiltQuarter.DuckPoolHalf;
        Vector2 P(float x, float z) => c + ax * (x * half.x) + az * (z * half.y);
        Stakes(made, new[] { P(-1f, 0.55f), P(-1f, -0.4f), P(-0.7f, -1f), P(0.1f, -1.08f), P(0.8f, -0.95f), P(1f, -0.2f), P(1f, 0.6f), P(0.7f, 1f) }, 1620, 0.8f, true);
        var lane = plan.Way(StiltQuarter.DuckLane);
        lane.Nearest(P(-1.1f, 0.62f), out float s);
        var (at, along, level) = lane.At(s);
        var into = (c - at).normalized;
        made.Add(Minders(at + into * 3.1f, Bearing(into), level, 1.95f, 1630));

        lane.Nearest(P(0.62f, 1.2f), out float t);
        var (from, _, over) = lane.At(t);
        var way = (P(0.45f, 0.1f) - from).normalized;
        made.Add(Turned("jumping stage", from + way * 3.6f, Bearing(way), 1640, r =>
        {
            var below = Under(from + way * 3.6f, Bearing(way));
            float y = over + Datum;
            StiltParts.Under(r, -0.8f, -2.4f, 0.8f, 1.4f, y, below, Datum, 1641, 1.9f, 0.2f, false, 0.3f);
            StiltParts.Deck(r, -0.85f, -2.45f, 0.85f, 1.45f, y, true, 1641, 0.4f);
            foreach (float x in new[] { -0.75f, 0.75f })
                foreach (float z in new[] { -0.55f, 1.3f }) StiltParts.Bar(r, Mangrove, new Vector3(x, y, z), new Vector3(x * 0.9f, y + 2.9f, z), 0.15f);
            StiltParts.Deck(r, -0.85f, -0.65f, 0.85f, 2.1f, y + 1.7f, true, 1642, 0.5f, 0.05f);
            StiltParts.Ladder(r, new Vector3(0f, y + 1.7f, -0.7f), new Vector3(0f, y, -1.35f), 0.6f, Datum, 1643);
            foreach (float x in new[] { -0.75f, 0.75f }) StiltParts.Bar(r, Grey, new Vector3(x, y + 2.55f, -0.55f), new Vector3(x, y + 2.55f, 1.3f), 0.07f);
            StiltParts.Slat(r, Pale, new Vector3(0f, y + 1.76f, 0.6f), new Vector3(0f, y + 1.82f, 3.6f), 0.42f, 0.07f, Vector3.up);
            StiltParts.Bar(r, Mangrove, new Vector3(-0.8f, y + 2.9f, 1.3f), new Vector3(0.8f, y + 2.9f, 1.3f), 0.12f);
            StiltParts.Hung(r, new Vector3(-0.7f, y + 2.88f, 1.32f), new Vector3(0.7f, y + 2.88f, 1.32f), 0.42f, CityLooks.Madder, 1644, 0.05f, 5);
        }));

        var q = P(-0.35f, -0.35f);
        float w = plan.Afloat(q, 0.12f);
        made.Add(Turned("play raft", q, 25f, 1650, r =>
        {
            for (int k = 0; k < 6; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? Mangrove : Black, new Vector3(-0.95f + 0.38f * k, w + Datum + 0.12f, 0f), new Vector3(0.38f, 2.4f + 0.2f * (k % 3), 0.36f), Quaternion.Euler(90f, 0f, 0f));
            foreach (float z in new[] { -0.8f, 0.8f }) StiltParts.Bar(r, Pale, new Vector3(-1.15f, w + Datum + 0.33f, z), new Vector3(1.15f, w + Datum + 0.33f, z), 0.1f);
        }));
        var l0 = P(0.35f, -0.55f);
        float l1 = plan.Afloat(l0, 0.2f);
        made.Add(Turned("rolling log", l0, 110f, 1655, r =>
        {
            r.Add(SolidShape.Smooth, Pale, new Vector3(0f, l1 + Datum + 0.22f, 0f), new Vector3(0.48f, 3.2f, 0.48f), Quaternion.Euler(90f, 0f, 0f));
            foreach (float z in new[] { -1.1f, 0f, 1.1f }) r.Add(SolidShape.Smooth, z == 0f ? Tannin : Shell, new Vector3(0f, l1 + Datum + 0.22f, z), new Vector3(0.51f, 0.22f, 0.51f), Quaternion.Euler(90f, 0f, 0f));
        }));
        foreach (var (x, z, a) in new[] { (0.62f, 0.05f, 60f), (-0.72f, 0.2f, 130f) })
        {
            var p = P(x, z);
            var small = new Laid("child canoe", p, 1660 + (int)a);
            StiltParts.Canoe(small.recipe, small.In(p, plan.Afloat(p, 0.12f)), a, 2.4f, 1660 + (int)a, true, a < 100f ? Mangrove : Pale, true, 0f, 0.9f);
            made.Add(small);
        }
        foreach (var l in made) yield return l;
    }

    static void Plant(KitRecipe r, Vector3 at, int kind, int seed)
    {
        string leaf = StiltParts.Leaf, pale = StiltParts.Young;
        r.Begin(KitPart.Panel, leaf);
        switch (kind)
        {
            case 0:
                for (int k = 0; k < 6; k++)
                {
                    float a = 6.283f * (k + 0.5f * U(seed, k, 7401)) / 6f, high = 0.45f + 0.3f * U(seed, k, 7403);
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    var tip = at + way * 0.24f + Vector3.up * high;
                    StiltParts.Bar(r, pale, at, tip, 0.03f, SolidShape.Box);
                    StiltParts.Slat(r, k % 3 == 0 ? pale : leaf, tip - way * 0.05f + Vector3.up * 0.04f, tip + way * 0.34f - Vector3.up * 0.14f, 0.3f, 0.015f, Vector3.up);
                }
                break;
            case 1:
                StiltParts.Bar(r, Grey, at, at + Vector3.up * 1.9f, 0.045f);
                for (int k = 0; k < 11; k++)
                {
                    float a = 2.4f * k, y = 0.2f + 0.155f * k;
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    StiltParts.Slat(r, k % 4 == 0 ? pale : leaf, at + Vector3.up * y, at + way * 0.26f + Vector3.up * (y - 0.06f), 0.2f, 0.015f, Vector3.up);
                    if (k % 4 == 1) StiltParts.Bar(r, CityLooks.Madder, at + way * 0.14f + Vector3.up * (y - 0.02f), at + way * 0.15f + Vector3.up * (y - 0.24f), 0.03f, SolidShape.Box);
                }
                break;
            case 2:
                for (int k = 0; k < 5; k++)
                {
                    float a = 6.283f * k / 5f;
                    StiltParts.Slat(r, k % 2 == 0 ? leaf : pale, at + Vector3.up * 0.03f, at + new Vector3(Mathf.Cos(a) * 0.2f, 0.17f, Mathf.Sin(a) * 0.2f), 0.2f, 0.02f, Vector3.up);
                }
                break;
            default:
                StiltParts.Bar(r, pale, at, at + Vector3.up * 1.7f, 0.2f);
                for (int k = 0; k < 8; k++)
                {
                    float a = 6.283f * (k + 0.4f * U(seed, k, 7405)) / 8f, lift = 0.6f + 0.7f * U(seed, k, 7407);
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    Vector3 p0 = at + Vector3.up * 1.6f, p1 = p0 + way * 0.75f + Vector3.up * lift, p2 = p1 + way * 0.8f - Vector3.up * 0.15f, p3 = p2 + way * 0.5f - Vector3.up * 0.55f;
                    string l = k % 3 == 0 ? pale : leaf;
                    StiltParts.Slat(r, l, p0, p1, 0.24f, 0.02f, Vector3.up);
                    StiltParts.Slat(r, l, p1, p2, 0.46f, 0.02f, Vector3.up);
                    StiltParts.Slat(r, l, p2, p3, 0.36f, 0.02f, Vector3.up);
                }
                r.Add(SolidShape.Dome, Wax, at + new Vector3(0.24f, 1.5f, 0f), new Vector3(0.3f, 0.5f, 0.3f), Quaternion.Euler(180f, 0f, 0f));
                break;
        }
    }

    IEnumerable<Laid> Gardens()
    {
        var c = StiltQuarter.Gardens;
        int n = 0;
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 2; j++)
            {
                n++;
                var at = c + new Vector2(-9.3f + 6.2f * i + (i >= 2 ? 1.2f : -0.8f), j == 0 ? -4.1f : 4.4f);
                float wide = 4.6f, deep = 5.6f;
                var laid = new Laid("garden bed", at, 1700 + n);
                GardenBed(n, at, wide, deep, laid);
                yield return laid;
            }
        var things = new Laid("garden things", c + new Vector2(0f, -8.2f), 1720);
        GardenThings(things);
        yield return things;
        foreach (var (x, z) in new[] { (-14f, 1f), (-14.2f, 4f), (14.4f, -1f) })
        {
            var at = c + new Vector2(x, z);
            var laid = new Laid("hive log", at, 1730 + (int)z);
            float g = Mud(at.x, at.y);
            foreach (float s in new[] { -0.6f, 0.6f }) KitParts.Post(laid.recipe, Mangrove, laid.In(at + new Vector2(0f, s), g - 0.3f), 2f, 0.13f);
            StiltParts.Bar(laid.recipe, Black, laid.In(at + new Vector2(0f, -0.85f), g + 1.5f), laid.In(at + new Vector2(0f, 0.85f), g + 1.5f), 0.42f);
            foreach (float s in new[] { -0.86f, 0.86f }) laid.recipe.Add(SolidShape.Round, Wax, laid.In(at + new Vector2(0f, s), g + 1.5f), new Vector3(0.3f, 0.05f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
            foreach (float s in new[] { -1f, 1f }) StiltParts.Slat(laid.recipe, StiltParts.GreyNipa, laid.In(at, g + 2.1f), laid.In(at + new Vector2(s * 0.55f, 0f), g + 1.75f), 2f, 0.06f, Vector3.up);
            yield return laid;
        }
        var gate = new Laid("land gate", new(257.4f, 298.6f), 1740);
        LandGate(gate);
        yield return gate;
    }

    void GardenBed(int n, Vector2 at, float wide, float deep, Laid laid)
    {
        var r = laid.recipe;
        float g = Mud(at.x, at.y);
        r.Begin(KitPart.Footing, Mud1);
        r.Add(SolidShape.Box, Mud1, laid.In(at, g + 0.12f), new Vector3(wide, 0.4f, deep), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f })
        {
            StiltParts.Bar(r, n % 2 == 0 ? Mangrove : Black, laid.In(at + new Vector2(s * wide * 0.5f, -deep * 0.5f - 0.1f), g + 0.22f), laid.In(at + new Vector2(s * wide * 0.5f, deep * 0.5f + 0.1f), g + 0.22f), 0.22f);
            StiltParts.Bar(r, n % 2 == 0 ? Black : Mangrove, laid.In(at + new Vector2(-wide * 0.5f - 0.1f, s * deep * 0.5f), g + 0.24f), laid.In(at + new Vector2(wide * 0.5f + 0.1f, s * deep * 0.5f), g + 0.24f), 0.22f);
        }
        int kind = new[] { 0, 1, 2, 0, 1, 2, 0, 3 }[n - 1];
        float every = kind == 0 ? 0.92f : kind == 1 ? 0.95f : kind == 2 ? 0.62f : 2.3f;
        int nx = Mathf.FloorToInt((wide - 0.5f) / every) + 1, nz = Mathf.FloorToInt((deep - 0.5f) / every) + 1;
        for (int a = 0; a < nx; a++)
            for (int b = 0; b < nz; b++)
                Plant(r, laid.In(at + new Vector2((a - (nx - 1) * 0.5f) * every + 0.1f * (U(n, a * 9 + b, 7411) - 0.5f), (b - (nz - 1) * 0.5f) * every), g + 0.31f), kind, n * 100 + a * 9 + b);
    }

    void GardenThings(Laid things)
    {
        var r = things.recipe;
        foreach (var (x, z, look) in new[] { (3.2f, -0.6f, Tannin), (4.1f, -0.2f, StiltParts.Young), (3.6f, 0.4f, CityLooks.Madder) }) StiltParts.Basket(r, things.In(things.at + new Vector2(x, z), Mud(things.at.x + x, things.at.y + z)), 0.62f, 0.4f, look, (int)(x * 10f));
        for (int k = 0; k < 3; k++) StiltParts.Bar(r, k == 1 ? Pale : Mangrove, things.In(things.at + new Vector2(-3f + 0.2f * k, 0.2f), Mud(things.at.x - 3f, things.at.y)), things.In(things.at + new Vector2(-3.3f + 0.3f * k, 1.2f), Mud(things.at.x - 3f, things.at.y) + 1.4f), 0.05f);
    }

    void LandGate(Laid gate)
    {
        float g = Mud(gate.at.x, gate.at.y);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2 p = gate.at + new Vector2(s * 1.7f, 0f);
            StiltParts.Bar(gate.recipe, Mangrove, gate.In(p, g - 0.5f), gate.In(p - new Vector2(s * 0.2f, 0f), g + 4.1f), 0.3f);
            for (int k = 0; k < 4; k++) gate.recipe.Add(SolidShape.Round, k % 2 == 0 ? Shell : Black, gate.In(p - new Vector2(s * 0.08f, 0f), g + 1.5f + 0.24f * k), new Vector3(0.42f, 0.18f, 0.42f), Quaternion.identity);
        }
        StiltParts.Bar(gate.recipe, Mangrove, gate.In(gate.at - new Vector2(2.3f, 0f), g + 3.9f), gate.In(gate.at + new Vector2(2.3f, 0f), g + 4f), 0.22f);
        StiltParts.Lettered(gate.recipe, gate.In(gate.at, g + 3.4f), Vector3.right, 1.9f, 0.5f, 6, 1741);
        StiltParts.Heron(gate.recipe, gate.In(gate.at + new Vector2(0.3f, 0f), g + 4.05f), 1.2f, 90f);
        StiltParts.Lamp(gate.recipe, gate.In(gate.at + new Vector2(-1.2f, 0f), g + 3.85f), 0.5f, 1742);
        for (int k = 0; k < 26; k++)
        {
            var p = gate.at + new Vector2(0.7f * Mathf.Sin(k * 0.24f), 0.7f + 0.62f * k);
            gate.recipe.Add(SolidShape.Round, k % 3 == 0 ? Black : Grey, gate.In(p, Mud(p.x, p.y) + 0.06f), new Vector3(0.17f, 1.5f, 0.17f), Quaternion.Euler(0f, 5f * Mathf.Sin(k * 1.9f), 90f));
        }
    }

    const string Mud1 = StiltParts.Mud;

    IEnumerable<Laid> FloatingGardens()
    {
        int n = 0;
        foreach (var (x, z, turn) in new[] { (181f, 212.6f, 42f), (188.6f, 217.4f, 48f), (256f, 236.4f, 78f), (265.4f, 232.4f, 70f), (268.6f, 199f, 80f), (276f, 193.6f, 60f), (154.6f, 172f, 10f), (222.6f, 190.6f, 84f) })
        {
            n++;
            var p = new Vector2(x, z);
            if (InABuilding(p, 1.3f) || OnAWay(p, 1.4f)) continue;
            float y = plan.Afloat(p, 0.1f) + Datum;
            int own = n;
            yield return Turned("floating garden", p, turn, 1760 + n, r =>
            {
                for (int k = 0; k < 5; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? Mangrove : Black, new Vector3(-0.8f + 0.4f * k, y + 0.06f, 0f), new Vector3(0.38f, 4.2f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
                r.Add(SolidShape.Box, Mud1, new Vector3(0f, y + 0.27f, 0f), new Vector3(1.6f, 0.2f, 3.7f), Quaternion.identity);
                foreach (float s in new[] { -0.84f, 0.84f }) StiltParts.Bar(r, Pale, new Vector3(s, y + 0.31f, -1.95f), new Vector3(s, y + 0.31f, 1.95f), 0.13f);
                int kind = own % 3 == 0 ? 1 : own % 3 == 1 ? 0 : 2;
                for (int a = 0; a < 2; a++)
                    for (int b = 0; b < (kind == 2 ? 6 : 4); b++) Plant(r, new Vector3(-0.38f + 0.76f * a, y + 0.36f, kind == 2 ? -1.5f + 0.6f * b : -1.4f + 0.93f * b), kind, own * 60 + a * 9 + b);
            });
        }
    }
}
