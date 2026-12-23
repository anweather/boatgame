using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands out of doors in the stilt quarter so that it works as a town (docs/design/studies/city-from-ground/quarters/stilt/town/README.md): the rain cups by the ways, the wash stage behind the rain house, the Shell Green (a heaped shell bank with hopping posts, a swing over the water's edge, a slide into the shallows, a hut of the children's own size, stilts to walk on, child canoes, a stake fence against the crocodile and a roofed seat for whoever minds them), the Duck Pool (a pen of stakes to swim in with a jumping stage, a raft and a rolling log), the gardens on their hummock and afloat behind the houses, the kiln on the shell bank, bark and logs come in by water, the marks that say where the town ends and the two sea marks with their beacons, and the benches, the inn's evening and the middle of the market. Turned things are made square in a recipe of their own and set down turned.
public sealed partial class StiltQuarterWorks
{
    const string Grey = StiltParts.GreyPole, Pale = StiltParts.Pale;

    Laid Turned(string type, Vector2 at, float turn, int seed, Action<KitRecipe> build)
    {
        var own = new KitRecipe(StiltQuarterKit.Id, type, BuildingRole.Street, true, 0f, 0f, seed);
        build(own);
        var laid = new Laid(type, at, seed);
        laid.recipe.Place(own, 0f, 0f, turn, 0f);
        var by = Quaternion.Euler(0f, turn, 0f);
        foreach (var g in own.glows) laid.recipe.glows.Add(g.Moved(by, Vector3.zero, -1));
        return laid;
    }

    Func<Vector2, float> Under(Vector2 at, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        return p =>
        {
            var q = by * new Vector3(p.x, 0f, p.y);
            return Mud(at.x + q.x, at.y + q.z) + Datum;
        };
    }

    IEnumerable<Laid> Town()
    {
        foreach (var l in RainCups()) yield return l;
        yield return Wash();
        foreach (var l in ShellGreen()) yield return l;
        foreach (var l in DuckPool()) yield return l;
        foreach (var l in Gardens()) yield return l;
        foreach (var l in FloatingGardens()) yield return l;
        foreach (var l in Marks()) yield return l;
        foreach (var l in ByTheWorks()) yield return l;
        foreach (var l in Seats()) yield return l;
        foreach (var l in MarketMiddle()) yield return l;
    }

    static readonly (Vector2 at, float reach)[] Clear =
    {
        (new(173.4f, 167f), 2.6f), (new(172.2f, 159.8f), 2.2f), (new(176.4f, 148.6f), 5f), (new(302f, 182.8f), 2.8f), (new(262.4f, 274f), 2.6f), (new(287.4f, 231.4f), 4.4f), (new(303.6f, 233.6f), 2.4f), (new(296f, 233.6f), 2.2f), (new(309.3f, 185.4f), 3.4f),
    };

    static bool Kept(Vector2 p) => Clear.Any(c => Vector2.Distance(c.at, p) < c.reach);

    float LevelBy(string way, Vector2 p) => plan.Way(way).At(Along(plan.Way(way), p)).level;

    static void Bench(KitRecipe r, Vector3 at, float turn, float wide, bool back = false)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Plank, Pale);
        r.Add(SolidShape.Box, Pale, at + Vector3.up * 0.44f, new Vector3(wide, 0.08f, 0.4f), by);
        foreach (float s in new[] { -0.36f, 0.36f }) r.Add(SolidShape.Box, Mangrove, at + by * new Vector3(s * wide, 0.2f, 0f), new Vector3(0.14f, 0.4f, 0.34f), by);
        if (!back) return;
        r.Add(SolidShape.Box, Grey, at + by * new Vector3(0f, 0.8f, 0.24f), new Vector3(wide, 0.16f, 0.05f), by);
        foreach (float s in new[] { -0.42f, 0.42f }) StiltParts.Bar(r, Grey, at + by * new Vector3(s * wide, 0f, 0.18f), at + by * new Vector3(s * wide, 0.92f, 0.28f), 0.07f);
    }

    IEnumerable<Laid> RainCups()
    {
        int n = 0;
        foreach (var (name, on, at) in StiltQuarter.RainCups)
        {
            n++;
            var way = plan.Way(on);
            way.Nearest(at, out float s);
            var (foot, _, level) = way.At(s);
            var toward = (foot - at).normalized;
            float turn = Bearing(-toward), y = level + Datum;
            int seed = 1500 + n;
            yield return Turned("rain cup", at, turn, seed, r =>
            {
                float edge = Vector2.Distance(foot, at) - way.half - 0.05f;
                StiltParts.Under(r, -1.7f, -edge, 1.7f, 1.7f, y, Under(at, turn), Datum, seed, 2.2f, 0.2f, false, 0.4f);
                StiltParts.Deck(r, -1.75f, -edge, 1.75f, 1.75f, y, true, seed, 0.3f);
                StiltTownKit.Cistern(r, new Vector3(0f, y, 0.35f), 1.45f, 1.35f, 3, seed, -Mathf.PI * 0.75f);
                StiltTownKit.Cup(r, new Vector3(0f, y + 1.75f, 0.35f), y + 3.75f, 2.7f, 12, seed, 0.24f);
                r.Add(SolidShape.Round, Black, new Vector3(0f, y + 1.55f, 0.35f), new Vector3(0.28f, 0.5f, 0.28f), Quaternion.identity);
                for (int k = 0; k < 4; k++)
                {
                    float a = (90f * k + 45f) * Mathf.Deg2Rad;
                    var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    StiltParts.Bar(r, Mangrove, new Vector3(0f, y, 0.35f) + o * 0.95f, new Vector3(0f, y + 2.75f, 0.35f) + o * 1.75f, 0.13f);
                }
                StiltParts.Jar(r, new Vector3(-0.85f, y, -0.75f), 0.42f, 0.56f, Wax, Black, seed);
                StiltParts.Jar(r, new Vector3(1.25f, y, -0.5f), 0.46f, 0.62f, CityLooks.OldPlank, Black, seed + 1);
                StiltParts.Lamp(r, new Vector3(-1.1f, y + 2.6f, -0.75f), 0.55f, seed);
                Bench(r, new Vector3(1.4f, y, 0.7f), 90f, 1.3f);
            });
        }
    }

    Laid Wash()
    {
        var at = StiltQuarter.WashStage;
        const float turn = 4f, low = 0.3f + Datum;
        float high = StiltQuarter.WalkLevel + Datum;
        return Turned("wash stage", at, turn, 1520, r =>
        {
            StiltParts.Under(r, -3.4f, -0.7f, 3.4f, 1.9f, low, Under(at, turn), Datum, 1521, 2.2f, 0.2f, false, 0.4f);
            StiltParts.Deck(r, -3.45f, -0.7f, 3.45f, 1.95f, low, true, 1521, 0.6f);
            r.Begin(KitPart.Stair, Black);
            for (int k = 1; k < 8; k++) r.Box(StiltParts.BoardLook(1522, k, 0.5f), new Vector3(-1f, Mathf.Lerp(low, high, k / 8f) - 0.09f, Mathf.Lerp(-0.6f, -2.7f, k / 8f) - 0.16f), new Vector3(1f, Mathf.Lerp(low, high, k / 8f), Mathf.Lerp(-0.6f, -2.7f, k / 8f) + 0.17f));
            foreach (float s in new[] { -1.05f, 1.05f }) StiltParts.Slat(r, Mangrove, new Vector3(s, low - 0.05f, -0.5f), new Vector3(s, high - 0.05f, -2.8f), 0.08f, 0.26f, Vector3.right);
            for (int k = 0; k < 4; k++)
            {
                float x = -2.7f + 1.75f * k;
                StiltParts.Slat(r, Pale, new Vector3(x, low + 0.42f, 0.9f), new Vector3(x, low - 0.12f, 2.15f), 0.72f, 0.07f, Vector3.up);
                for (int j = 0; j < 5; j++) StiltParts.Slat(r, Grey, new Vector3(x - 0.33f, low + 0.38f - 0.1f * j, 1.05f + 0.23f * j), new Vector3(x + 0.33f, low + 0.38f - 0.1f * j, 1.05f + 0.23f * j), 0.05f, 0.05f, Vector3.up);
                StiltParts.Basket(r, new Vector3(x + 0.72f, low, 0.5f), 0.52f, 0.34f, k % 2 == 0 ? CityLooks.OldLimewash : Tannin, 1523 + k);
            }
            foreach (float s in new[] { -1f, 1f })
            {
                foreach (float x in new[] { 1.6f, 3.3f }) KitParts.Post(r, Grey, new Vector3(s * x, low - 0.2f, -0.45f), 2.6f, 0.12f);
                StiltParts.Bar(r, Grey, new Vector3(s * 1.4f, low + 2.25f, -0.45f), new Vector3(s * 3.5f, low + 2.25f, -0.45f), 0.08f);
                for (int k = 0; k < 2; k++) StiltParts.Hung(r, new Vector3(s * (1.7f + 0.82f * k), low + 2.24f, -0.45f), new Vector3(s * (2.42f + 0.82f * k), low + 2.24f, -0.45f), 1.15f + 0.3f * k, (k + (s > 0f ? 1 : 0)) % 2 == 0 ? CityLooks.OldLimewash : CityLooks.Madder, 1530 + k + (int)s, 0.02f, 3);
            }
            StiltParts.Lamp(r, new Vector3(-1.6f, low + 2.2f, -0.45f), 0.4f, 1524);
        });
    }

    Laid Minders(Vector2 at, float turn, float level, float back, int seed) => Turned("minders' seat", at, turn, seed, r =>
    {
        float y = level + Datum, hx = 2.9f, z0 = -back, z1 = 1.5f, eaves = y + 2.55f;
        StiltParts.Under(r, -hx, z0, hx, z1, y, Under(at, turn), Datum, seed, 2.3f, 0.22f, false, 0.4f);
        StiltParts.Deck(r, -hx, z0, hx, z1, y, true, seed, 0.35f);
        foreach (float x in new[] { -hx + 0.2f, hx - 0.2f })
            foreach (float z in new[] { -1.1f, z1 - 0.2f }) KitParts.Post(r, Mangrove, new Vector3(x, y, z), 2.55f, 0.15f);
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float z in new[] { -1.1f, z1 - 0.2f }) StiltParts.Bar(r, Mangrove, new Vector3(-hx, eaves, z), new Vector3(hx, eaves, z), 0.13f);
        StiltParts.Gabled(r, new StiltParts.Roof(false, -1.1f, z1 - 0.2f, -hx + 0.2f, hx - 0.2f, eaves, 1.35f, 0.65f, 0.5f, 0.5f, 0.32f, 0.7f, 0.7f), seed, 0.35f);
        Bench(r, new Vector3(-1.45f, y, 0.75f), 180f, 2f, true);
        Bench(r, new Vector3(1.45f, y, 0.75f), 180f, 2f, true);
        StiltParts.Rail(r, new Vector3(-hx + 0.1f, y, z1 - 0.1f), new Vector3(hx - 0.1f, y, z1 - 0.1f), 0.85f, seed);
        r.Add(SolidShape.Dome, Tannin, new Vector3(2.35f, y + 0.17f, -0.5f), new Vector3(0.8f, 0.36f, 0.7f), Quaternion.identity);
        StiltParts.Basket(r, new Vector3(-2.4f, y, -0.5f), 0.55f, 0.36f, CityLooks.Madder, seed);
        StiltParts.Lamp(r, new Vector3(0f, eaves + 0.5f, 0.1f), 0.85f, seed);
    });

    void Stakes(List<Laid> into, Vector2[] line, int seed, float top, bool shells)
    {
        for (int i = 1; i < line.Length; i++)
        {
            Vector2 a = line[i - 1], b = line[i], mid = (a + b) * 0.5f;
            var laid = new Laid("crocodile fence", mid, seed + i);
            int n = Mathf.Max(2, Mathf.RoundToInt(Vector2.Distance(a, b) / 0.42f));
            for (int k = 0; k < n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n) + new Vector2(0.06f * (U(seed + i, k, 7301) - 0.5f), 0.06f * (U(seed + i, k, 7303) - 0.5f));
                if (OnAWay(p, 0.15f) || InABuilding(p, 0.1f)) continue;
                float g = Mud(p.x, p.y), high = top + 0.3f * U(seed + i, k, 7305);
                KitParts.Post(laid.recipe, k % 5 == 0 ? Mangrove : k % 2 == 0 ? Black : Grey, laid.In(p, g - 0.4f), high - g + 0.4f, k % 5 == 0 ? 0.14f : 0.09f);
                if (k % 5 == 0) laid.recipe.Add(SolidShape.Round, Shell, laid.In(p, high + 0.03f), new Vector3(0.2f, 0.1f, 0.2f), Quaternion.identity);
            }
            foreach (float y in new[] { top - 0.25f, top - 0.75f }) StiltParts.Line(laid.recipe, laid.In(a, y), laid.In(b, y), 0.03f, 0.05f, 4);
            if (shells)
                for (int k = 1; k < n; k += 3) laid.recipe.Add(SolidShape.Cone, Shell, laid.In(Vector2.Lerp(a, b, k / (float)n), top - 0.42f), new Vector3(0.13f, 0.2f, 0.13f), Quaternion.identity);
            into.Add(laid);
        }
    }

    IEnumerable<Laid> ShellGreen()
    {
        var made = new List<Laid>();
        float walk = StiltQuarter.WalkLevel;
        made.Add(Minders(new(177.1f, 150.2f), Bearing(new Vector2(0.45f, 0.89f)), StiltQuarter.WalkLevel, 2.75f, 1540));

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

        var leaning = new Laid("walking stilts", new(172.4f, 163.2f), 1590);
        foreach (var (x, z, look) in new[] { (170.62f, 162.6f, CityLooks.Madder), (170.6f, 162.95f, CityLooks.Madder), (170.55f, 163.7f, Shell), (170.5f, 164f, Shell) })
        {
            var p = new Vector2(x + 1.1f, z);
            Vector3 low = leaning.In(p + new Vector2(0.4f, 0f), Mud(p.x + 0.4f, p.y)), high = leaning.In(new Vector2(x, z), walk + 0.95f);
            StiltParts.Bar(leaning.recipe, Pale, low, high, 0.07f);
            leaning.recipe.Add(SolidShape.Box, look, Vector3.Lerp(low, high, 0.3f) + new Vector3(0.1f, 0f, 0f), new Vector3(0.24f, 0.08f, 0.13f), Quaternion.identity);
        }
        made.Add(leaning);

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

        foreach (var (x, z, turn, look) in new[] { (177.4f, 168.8f, 70f, Mangrove), (180.2f, 170.4f, 95f, Black), (187.6f, 151.2f, 20f, Mangrove) })
        {
            var p = new Vector2(x, z);
            if (InABuilding(p, 0.5f)) continue;
            var small = new Laid("child canoe", p, 1595 + (int)x);
            StiltParts.Canoe(small.recipe, small.In(p, plan.Afloat(p, 0.12f)), turn, 2.7f, 1595 + (int)x, true, look, true, 0f, 0.85f);
            made.Add(small);
        }
        Stakes(made, new Vector2[] { new(191.4f, 169.2f), new(192.2f, 164f), new(192f, 158f), new(190.6f, 152f), new(188f, 147.6f) }, 1600, 0.95f, true);
        foreach (var l in made) yield return l;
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
                yield return laid;
            }
        var things = new Laid("garden things", c + new Vector2(0f, -8.2f), 1720);
        {
            var r = things.recipe;
            foreach (var (x, z, look) in new[] { (3.2f, -0.6f, Tannin), (4.1f, -0.2f, StiltParts.Young), (3.6f, 0.4f, CityLooks.Madder) }) StiltParts.Basket(r, things.In(things.at + new Vector2(x, z), Mud(things.at.x + x, things.at.y + z)), 0.62f, 0.4f, look, (int)(x * 10f));
            for (int k = 0; k < 3; k++) StiltParts.Bar(r, k == 1 ? Pale : Mangrove, things.In(things.at + new Vector2(-3f + 0.2f * k, 0.2f), Mud(things.at.x - 3f, things.at.y)), things.In(things.at + new Vector2(-3.3f + 0.3f * k, 1.2f), Mud(things.at.x - 3f, things.at.y) + 1.4f), 0.05f);
        }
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
        yield return gate;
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

    IEnumerable<Laid> Marks()
    {
        int n = 0;
        foreach (var p in StiltQuarter.Marks)
        {
            n++;
            if (OnAWay(p, 1f) || InABuilding(p, 1f)) continue;
            var laid = new Laid("mark", p, 1800 + n);
            var r = laid.recipe;
            float g = Mud(p.x, p.y), top = 3.1f;
            StiltParts.Stilt(r, laid.In(p, g - 0.6f), laid.In(p, top), 0.3f, Datum, 1800 + n, true);
            for (int k = 0; k < 5; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Shell : Tannin, laid.In(p, 0.2f + 0.45f * k), new Vector3(0.38f, 0.17f, 0.38f), Quaternion.identity);
            var way = (p - StiltQuarter.At(new(240f, 150f), 0f, 40f)).normalized;
            var side = new Vector2(-way.y, way.x);
            StiltParts.Bar(r, Mangrove, laid.In(p - side * 0.75f, top - 0.25f), laid.In(p + side * 0.75f, top - 0.2f), 0.1f);
            r.Handled(HandWords.Rattle, () =>
            {
                foreach (float s in new[] { -0.6f, -0.2f, 0.3f, 0.65f })
                {
                    StiltParts.Bar(r, CityLooks.Rope, laid.In(p + side * s, top - 0.24f), laid.In(p + side * s, top - 0.62f), 0.02f);
                    r.Add(SolidShape.Cone, Shell, laid.In(p + side * s, top - 0.7f), new Vector3(0.15f, 0.24f, 0.15f), Quaternion.identity);
                }
            });
            if (n % 3 == 0) StiltParts.Heron(r, laid.In(p, top + 0.02f), 0.85f, Bearing(side), CityLooks.Dulled);
            else r.Add(SolidShape.Cone, Shell, laid.In(p, top + 0.18f), new Vector3(0.34f, 0.4f, 0.34f), Quaternion.identity);
            yield return laid;
        }
        var keeper = new Vector2(152.6f, 201f);
        var round = Canoe(keeper, 40f, 5.2f, 1828);
        float afloat = plan.Afloat(keeper, 0.16f);
        StiltParts.Bar(round.recipe, Mangrove, round.In(keeper + new Vector2(-1.2f, -1.45f), afloat + 0.2f), round.In(keeper + new Vector2(-1.3f, -1.6f), afloat + 1.9f), 0.06f);
        StiltParts.Lamp(round.recipe, round.In(keeper + new Vector2(-1.3f, -1.6f), afloat + 1.9f), 0.35f, 1829);
        yield return round;
        for (int k = 0; k < 2; k++)
        {
            var p = StiltQuarter.SeaMarks[k];
            var laid = new Laid("sea mark", p, 1830 + k);
            var r = laid.recipe;
            const float high = 9.4f;
            for (int j = 0; j < 3; j++)
            {
                float a = 6.283f * j / 3f + 0.5f + k;
                var o = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 foot = p + o * 2.5f;
                StiltParts.Stilt(r, laid.In(foot, Mud(foot.x, foot.y) - 0.7f), laid.In(foot - o * 0.5f, 0.5f), 0.36f, Datum, 1831 + j);
                StiltParts.Bar(r, Mangrove, laid.In(foot - o * 0.5f, 0.5f), laid.In(p + o * 0.12f, high), 0.3f);
                for (int m = 0; m < 6; m++) r.Add(SolidShape.Round, m % 2 == 0 ? Shell : Tannin, Vector3.Lerp(laid.In(foot - o * 0.5f, 0.5f), laid.In(p + o * 0.12f, high), 0.2f + 0.075f * m), new Vector3(0.42f, 0.36f, 0.42f), Quaternion.identity);
                var next = new Vector2(Mathf.Cos(a + 2.094f), Mathf.Sin(a + 2.094f));
                foreach (float t in new[] { 0.14f, 0.52f }) StiltParts.Bar(r, Mangrove, Vector3.Lerp(laid.In(foot - o * 0.5f, 0.5f), laid.In(p + o * 0.12f, high), t), Vector3.Lerp(laid.In(p + next * 2f, 0.5f), laid.In(p + next * 0.12f, high), t), 0.12f);
            }
            StiltParts.Bar(r, Mangrove, laid.In(p, high - 0.6f), laid.In(p, high + 1.4f), 0.2f);
            StiltParts.Heron(r, laid.In(p, high + 1.35f), 2.2f, k == 0 ? 90f : 270f);
            StiltParts.Lamp(r, laid.In(p, high - 1.6f), 1.2f, 1835 + k);
            r.Glow(SolidShape.Round, CityLooks.Glow, laid.In(p, high - 2.6f), new Vector3(0.55f, 0.65f, 0.55f), Quaternion.identity);
            StiltParts.Hat(r, laid.In(p, high - 1.9f), v => (0.95f * (1f - 0.9f * v), 0.8f * v), 8, 0f, 1836, 0.5f, 0.4f, 0.6f, false, 22);
            yield return laid;
        }
    }

    IEnumerable<Laid> ByTheWorks()
    {
        var kiln = new Laid("lime kiln", new(315f, 150.4f), 1850);
        {
            var r = kiln.recipe;
            float g = Mud(kiln.at.x, kiln.at.y);
            r.Begin(KitPart.Footing, Mud1);
            for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Mud1 : CityLooks.Dulled, kiln.In(kiln.at, g + 0.2f + 0.4f * k), new Vector3(3f - 0.32f * k, 0.44f, 3f - 0.32f * k), Quaternion.Euler(0f, 11f * k, 0f));
            r.Add(SolidShape.Round, Black, kiln.In(kiln.at, g + 2.5f), new Vector3(0.9f, 0.1f, 0.9f), Quaternion.identity);
            r.Add(SolidShape.Box, Black, kiln.In(kiln.at + new Vector2(-1.42f, 0.2f), g + 0.35f), new Vector3(0.3f, 0.6f, 0.7f), Quaternion.identity);
            r.Glow(SolidShape.Box, CityLooks.Glow, kiln.In(kiln.at + new Vector2(-1.6f, 0.2f), g + 0.33f), new Vector3(0.02f, 0.45f, 0.5f), Quaternion.identity);
            foreach (var (x, z, wide) in new[] { (-2.4f, 2.4f, 2f), (-0.8f, 3f, 1.4f), (2.6f, 1.2f, 1.6f) })
            {
                var p = kiln.at + new Vector2(x, z);
                r.Add(SolidShape.Dome, Shell, kiln.In(p, Mud(p.x, p.y) + wide * 0.2f), new Vector3(wide, wide * 0.45f, wide * 0.8f), Quaternion.Euler(0f, 40f * x, 0f));
            }
            for (int k = 0; k < 10; k++) r.Add(SolidShape.Round, k % 3 == 0 ? Mangrove : Black, kiln.In(kiln.at + new Vector2(2.2f + 0.16f * (k % 5), -1.4f), g + 0.1f + 0.16f * (k / 5)), new Vector3(0.16f, 1.3f, 0.16f), Quaternion.Euler(90f, 0f, 0f));
        }
        yield return kiln;
        var works = plan.Way(StiltQuarter.WorksWalk);
        foreach (var (s, side, seed) in new[] { (4f, -1, 1860), (24.8f, -1, 1861), (47f, -1, 1862), (52.5f, -1, 1863) })
        {
            var (at, along, level) = works.At(s);
            var p = at + new Vector2(-along.y, along.x) * (side * (works.half - 0.6f));
            if (ByADoor(p) || InABuilding(p, 0.3f)) continue;
            var laid = new Laid("works goods", p, seed);
            float turn = Bearing(along);
            for (int k = 0; k < 6; k++) laid.recipe.Add(SolidShape.Round, seed % 2 == 0 ? Tannin : k % 3 == 0 ? Mangrove : Grey, laid.In(p + new Vector2(-along.y, along.x) * (0.3f * (k % 3) - 0.3f + 0.15f * (k / 3)), level + 0.15f + 0.25f * (k / 3)), new Vector3(0.28f, 1.5f, 0.28f), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(90f, 0f, 0f));
            yield return laid;
        }
        foreach (var (x, z, turn, seed) in new[] { (326.6f, 180.6f, 20f, 1870), (281.6f, 141f, 96f, 1871) })
        {
            var p = new Vector2(x, z);
            if (InABuilding(p, 0.6f)) continue;
            float y = plan.Afloat(p, 0.2f) + Datum;
            yield return Turned("log raft", p, turn, seed, r =>
            {
                for (int k = 0; k < 7; k++) r.Add(SolidShape.Smooth, k % 3 == 1 ? Black : Mangrove, new Vector3(-1.2f + 0.4f * k, y + 0.12f, 0.3f * Mathf.Sin(k * 2f)), new Vector3(0.4f, 6.4f, 0.4f), Quaternion.Euler(90f, 0f, 0f));
                foreach (float z0 in new[] { -2f, 2f }) StiltParts.Bar(r, Pale, new Vector3(-1.4f, y + 0.36f, z0), new Vector3(1.4f, y + 0.36f, z0), 0.12f);
                for (int k = 0; k < 9; k++) r.Add(SolidShape.Round, Tannin, new Vector3(-0.6f + 0.36f * (k % 4) + (k > 3 ? 0.18f : 0f), y + 0.5f + 0.3f * (k / 4), 0.1f), new Vector3(0.33f, 1.5f, 0.33f), Quaternion.Euler(90f, 0f, 0f));
            });
        }
    }

    IEnumerable<Laid> Seats()
    {
        int n = 0;
        foreach (var (way, s, off, turn) in new[] { (StiltQuarter.KettleCross, 1.8f, -2.5f, 180f), (StiltQuarter.KettleCross, 12f, -2.5f, 180f), (StiltQuarter.RainCross, 2.2f, -2.7f, 180f), (StiltQuarter.RainCross, 13.8f, -2.7f, 180f), (StiltQuarter.Quay, 25f, -3.4f, 0f), (StiltQuarter.Quay, 45f, -3.4f, 0f), (StiltQuarter.Quay, 57.4f, -3.4f, 0f), (StiltQuarter.ShellWalk, 53f, 1.1f, 0f) })
        {
            n++;
            var w = plan.Way(way);
            var (at, along, level) = w.At(s);
            var p = at + new Vector2(-along.y, along.x) * off;
            float facing = Bearing(along) - 90f + turn;
            if (InABuilding(p, 0.2f) || ByADoor(p) || OnAWay(p, 0.2f, w) && way != StiltQuarter.Quay) continue;
            yield return Turned("bench", p, facing, 1900 + n, r => Bench(r, new Vector3(0f, level + Datum, 0f), 0f, 2f, n > 4));
        }
        foreach (var (way, s, off) in new[] { (StiltQuarter.KettleCross, 0.9f, 2.9f), (StiltQuarter.KettleCross, 13.2f, 2.9f), (StiltQuarter.RainCross, 0.8f, 3.1f), (StiltQuarter.RainCross, 15.4f, -3.1f) })
        {
            n++;
            var (at, along, level) = plan.Way(way).At(s);
            var o = new Vector2(-along.y, along.x);
            var p = at + o * off;
            if (ByADoor(p) || InABuilding(p, 0.1f)) continue;
            var laid = new Laid("lamp post", p, 1920 + n);
            StiltParts.LampPost(laid.recipe, laid.In(p, level - 0.3f), 3.9f, new Vector3(-o.x, 0f, -o.y) * Mathf.Sign(off), 1920 + n);
            yield return laid;
        }
        var (meet, ducks, low) = plan.Way(StiltQuarter.DuckLane).At(plan.Way(StiltQuarter.DuckLane).Length - 1.6f);
        var lit = meet + new Vector2(-ducks.y, ducks.x) * 1.15f;
        var corner = new Laid("lamp post", lit, 1935);
        StiltParts.LampPost(corner.recipe, corner.In(lit, low - 0.3f), 3.3f, new Vector3(ducks.y, 0f, -ducks.x), 1935);
        yield return corner;
        var quay = plan.Way(StiltQuarter.Quay);
        var (inn, way0, over) = quay.At(12.6f);
        var up = new Vector2(-way0.y, way0.x);
        foreach (var (a, b, seed) in new[] { (-4.3f, 2.4f, 1940), (1.8f, 2.5f, 1941) })
        {
            var p = inn + way0 * a + up * b;
            yield return Turned("inn table", p, Bearing(way0) + 90f, seed, r =>
            {
                float y = over + Datum;
                r.Box(Black, new Vector3(-0.42f, y + 0.6f, -0.8f), new Vector3(0.42f, y + 0.68f, 0.8f));
                foreach (float z in new[] { -0.55f, 0.55f }) r.Box(Mangrove, new Vector3(-0.32f, y, z - 0.06f), new Vector3(0.32f, y + 0.6f, z + 0.06f));
                foreach (float x in new[] { -0.8f, 0.8f }) Bench(r, new Vector3(x, y, 0f), 90f, 1.5f);
                foreach (var (x, z) in new[] { (-0.2f, -0.5f), (0.22f, 0.1f), (-0.18f, 0.45f) }) StiltParts.Jar(r, new Vector3(x, y + 0.68f, z), 0.15f, 0.2f, z > 0.3f ? Wax : CityLooks.OldPlank, Black, seed);
            });
        }
        var hearth = inn + way0 * -1.3f + up * 2.6f;
        yield return Turned("inn fire", hearth, 10f, 1945, r =>
        {
            float y = over + Datum;
            r.Box(Black, new Vector3(-0.6f, y + 0.3f, -0.6f), new Vector3(0.6f, y + 0.62f, 0.6f));
            r.Box(Mud1, new Vector3(-0.52f, y + 0.6f, -0.52f), new Vector3(0.52f, y + 0.66f, 0.52f));
            foreach (float x in new[] { -0.5f, 0.5f })
                foreach (float z in new[] { -0.5f, 0.5f }) r.Box(Mangrove, new Vector3(x - 0.06f, y, z - 0.06f), new Vector3(x + 0.06f, y + 0.3f, z + 0.06f));
            for (int k = 0; k < 6; k++) StiltParts.Bar(r, k % 2 == 0 ? Black : Mangrove, new Vector3(0.32f * Mathf.Cos(k), y + 0.68f, 0.32f * Mathf.Sin(k)), new Vector3(-0.05f * k, y + 0.92f, 0.03f * k), 0.08f);
            r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(0f, y + 0.84f, 0f), new Vector3(0.42f, 0.3f, 0.42f), Quaternion.identity);
        });
    }

    IEnumerable<Laid> MarketMiddle()
    {
        var market = plan.buildings.First(b => b.building.kit == StiltQuarterKit.WaterMarket).building;
        float turn = Bearing(market.front) + 180f, y = StiltQuarter.MarketLevel + Datum;
        foreach (var (x, z, seed) in new[] { (-1.95f, -2.7f, 1960), (2.3f, -1.1f, 1961), (-1.9f, 2.9f, 1962), (2.4f, 3.2f, 1963) })
        {
            var by = Quaternion.Euler(0f, turn, 0f) * new Vector3(x, 0f, z);
            yield return Turned("market bench", market.at + new Vector2(by.x, by.z), turn, seed, r =>
            {
                string[] look = seed % 2 == 0 ? new[] { StiltParts.Young, CityLooks.Madder, Wax } : new[] { CityLooks.Stockfish, Shell, Tannin };
                r.Box(Mat, new Vector3(-0.62f, y, -1.05f), new Vector3(0.62f, y + 0.02f, 1.05f));
                r.Box(Pale, new Vector3(-0.42f, y + 0.36f, -0.95f), new Vector3(0.42f, y + 0.43f, 0.95f));
                foreach (float e in new[] { -0.75f, 0.75f }) r.Box(Black, new Vector3(-0.34f, y, e - 0.05f), new Vector3(0.34f, y + 0.36f, e + 0.05f));
                for (int k = 0; k < 8; k++) StiltParts.Basket(r, new Vector3(-0.2f + 0.4f * (k % 2), y + 0.43f, -0.72f + 0.48f * (k / 2)), 0.36f, 0.15f, look[(k + k / 2) % 3], seed + k);
            });
        }
    }
}
