// A house of the hollow, from its site: low walls of rubble with the cave's white round door and lamp, a room or two, and on top no roof but the best room of the house, its bed and table under the open dark, with a cloth where neighbours look down and a slate where the hall drips.
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowHouse
{
    const float Up = 0.16f, Thick = 0.3f, High = 2.45f;

    readonly HollowShapes s;
    readonly HollowSite site;
    readonly float w, d, door;
    readonly string wall;

    HollowHouse(HollowShapes s, HollowSite site)
    {
        this.s = s;
        this.site = site;
        w = site.wide * 0.5f;
        d = site.deep;
        door = s.Pick(-0.24f, 0.22f, 0f) * site.wide;
        wall = s.Pick("rubble", "rubble", "rubble", "white", "sooted", "ochre");
    }

    public static void Build(HollowShapes s, HollowSite site, int number, System.Func<Vector3, float> roof)
    {
        s.salt = 7000 + number * 37;
        var frame = HollowFrame.Turned(site.at, site.faces + 180f);
        s.In(frame, () =>
        {
            var h = new HollowHouse(s, site);
            switch (site.kind)
            {
                case "hung": h.Hung(roof); break;
                case "on stilts": h.Stilt(); break;
                case "smithy": h.Smithy(); break;
                case "school": h.School(); break;
                case "inn": h.Inn(); break;
                case "loom": h.Loom(); break;
                case "store": h.Store(); break;
                case "tall": h.Tall(); break;
                case "dark": h.Home(true, true); break;
                case "cut": h.Cut(number); break;
                case "shop": h.Shop(); break;
                case "work": h.Work(); break;
                default: h.Home(number % 3 != 0, false); break;
            }
        });
    }

    readonly struct Gap
    {
        public readonly float from, to, low, high;

        public Gap(float middle, float wide, float low, float high)
        {
            from = middle - wide * 0.5f;
            to = middle + wide * 0.5f;
            this.low = low;
            this.high = high;
        }
    }

    void Wall(Vector3 a, Vector3 b, float high, string look, float thick, params Gap[] gaps)
    {
        var line = b - a;
        float long_ = line.magnitude, turn = Mathf.Atan2(line.x, line.z) * Mathf.Rad2Deg - 90f;
        s.In(s.f.In(a.x, a.y, a.z, turn), () =>
        {
            float t = thick * 0.5f, at = 0f;
            void Run(float x0, float x1)
            {
                for (float x = x0; x < x1 - 0.01f;)
                {
                    float next = x1 - x < 1.7f ? x1 : x + s.Any(0.8f, 1.25f), top = high + (look == "rubble" ? s.Any(-0.05f, 0.06f) : 0f);
                    s.Box(look, x, 0f, -t, next, top, t, 0f, 0.16f);
                    x = next;
                }
            }
            foreach (var g in gaps)
            {
                Run(at, g.from);
                if (g.low > 0.02f) s.Box(look, g.from, 0f, -t, g.to, g.low, t, 0f, 0.16f);
                if (g.high < high - 0.02f)
                {
                    s.Box(look, g.from, g.high + 0.12f, -t, g.to, high, t, 0f, 0.16f);
                    s.Box("dark plank", g.from - 0.16f, g.high, -t - 0.012f, g.to + 0.16f, g.high + 0.12f, t + 0.012f);
                }
                at = g.to;
            }
            Run(at, long_);
        });
    }

    void Shell(float y, float high, bool windows, float doorWide = 1.05f, bool back = false)
    {
        float t = Thick * 0.5f;
        float other = door > 0.1f ? -w * 0.52f : door < -0.1f ? w * 0.52f : w * 0.62f;
        var front = new List<Gap> { new(w + door, doorWide, 0f, 2.05f) };
        if (windows && Mathf.Abs(other - door) > 1.2f) front.Add(new(w + other, 0.85f, 0.95f, 1.85f));
        if (windows && door == 0f) front.Add(new(w - w * 0.62f, 0.8f, 0.95f, 1.85f));
        front.Sort((p, q) => p.from.CompareTo(q.from));
        Wall(new Vector3(-w, y, t), new Vector3(w, y, t), high, wall, Thick, front.ToArray());
        Wall(new Vector3(-w + t, y, Thick), new Vector3(-w + t, y, d - Thick), high, wall, Thick, windows ? new[] { new Gap(d * 0.42f, 0.8f, 0.95f, 1.8f) } : new Gap[0]);
        Wall(new Vector3(w - t, y, Thick), new Vector3(w - t, y, d - Thick), high, wall, Thick, windows && s.Chance(0.7f) ? new[] { new Gap(d * 0.4f, 0.8f, 0.95f, 1.8f) } : new Gap[0]);
        Wall(new Vector3(-w, y, d - t), new Vector3(w, y, d - t), high, wall, Thick, back ? new[] { new Gap(w, 1f, 0.95f, 1.85f) } : new Gap[0]);
    }

    void Base()
    {
        s.Box("rubble", -w - 0.08f, -0.9f, -0.08f, w + 0.08f, 0.05f, d + 0.08f, 0f, 0.1f);
        s.Box("paving", -w + 0.05f, 0.04f, 0.05f, w - 0.05f, Up, d - 0.05f, 0f, 0.1f);
        s.Box("slate", door - 0.62f, 0f, -0.42f, door + 0.62f, 0.1f, 0.02f);
        if (wall != "white")
        {
            float a = s.Any(0.24f, 0.4f);
            s.Box("white", door - 0.53f - a, Up - 0.1f, -0.022f, door - 0.53f, 2.16f + a, 0.05f, 0.4f, 0.1f);
            s.Box("white", door + 0.53f, Up - 0.1f, -0.022f, door + 0.53f + a, 2.16f + a, 0.05f, 0.4f, 0.1f);
        }
    }

    void Door(float y, bool cloth)
    {
        if (cloth)
        {
            s.Pole("pole", new Vector3(door - 0.7f, y + 2.02f, 0.42f), new Vector3(door + 0.7f, y + 2.02f, 0.42f), 0.018f, 0.018f, 5);
            s.Hung(HollowThings.Dye(s), new Vector3(door - 0.68f, y + 2f, 0.42f), new Vector3(door - 0.3f, y + 2f, 0.42f), 1.9f, 0.06f, 0f);
            return;
        }
        string look = s.Pick("blue plank", "red plank", "plank", "grey plank");
        s.In(s.f.In(door - 0.5f, y, 0.3f, -s.Any(74f, 96f)), () =>
        {
            for (int i = 0; i < 4; i++) s.Box(look, i * 0.245f, 0.02f, -0.022f, i * 0.245f + 0.238f, 1.98f, 0.022f);
            s.Box("dark plank", 0.02f, 0.4f, -0.05f, 0.94f, 0.52f, -0.02f);
            s.Box("dark plank", 0.02f, 1.45f, -0.05f, 0.94f, 1.57f, -0.02f);
            s.Turned("iron", new Vector3(0.88f, 1f, -0.06f), 6, (0.001f, -0.03f), (0.03f, 0f), (0.001f, 0.03f));
        });
    }

    void Sides()
    {
        foreach (float q in new[] { -1f, 1f })
        {
            float x = q * (w + 0.09f), kind = s.Any(), z = d * 0.5f;
            if (kind < 0.3f)
            {
                s.Pole("pole", new Vector3(x + q * 0.16f, 2.2f, 0.7f), new Vector3(x + q * 0.16f, 2.2f, d - 0.6f), 0.022f, 0.022f, 5);
                for (float at = 0.9f; at < d - 1.4f; at += s.Any(0.7f, 1.3f)) s.Hung(HollowThings.Dye(s), new Vector3(x + q * 0.16f, 2.19f, at), new Vector3(x + q * 0.16f, 2.19f, at + s.Any(0.45f, 0.8f)), s.Any(0.6f, 1.3f), 0.03f, 0f);
            }
            else if (kind < 0.55f)
            {
                for (int i = 0; i < 4; i++) s.Pole(s.Pick("pole", "plank", "grey plank"), new Vector3(x + q * 0.42f, 0f, z - 0.9f + i * 0.2f), new Vector3(x + q * 0.03f, s.Any(1.9f, 2.7f), z - 0.8f + i * 0.24f), 0.03f, 0.025f, 5);
                HollowThings.Net(s, new Vector3(x + q * 0.07f, 2.1f, z + 0.3f), new Vector3(x + q * 0.07f, 2.1f, d - 0.5f), 1.2f);
            }
            else if (kind < 0.8f)
            {
                s.Box("plank", x - 0.01f, 1.25f, z - 0.8f, x + q * 0.26f, 1.29f, z + 0.8f);
                for (int i = 0; i < 6; i++) HollowThings.Jar(s, x + q * 0.13f, 1.29f, z - 0.66f + i * 0.26f, s.Any(0.14f, 0.3f));
                for (int i = 0; i < 9; i++) s.Turned(s.Pick("brown cap", "mushroom"), new Vector3(x + q * 0.1f, 1.95f - 0.1f * (i % 3), z - 0.6f + i * 0.15f), 6, (0.05f, 0f), (0.04f, 0.04f), (0.001f, 0.05f));
            }
            else
            {
                for (int r = 0; r < 4; r++)
                    for (int i = 0; i < 9; i++) s.Pole("grey plank", new Vector3(x, 0.09f + r * 0.15f, z - 0.7f + i * 0.17f), new Vector3(x + q * s.Any(0.4f, 0.5f), 0.09f + r * 0.15f, z - 0.7f + i * 0.17f), 0.07f, 0.065f, 5);
                s.Block("white", s.f.P(x, 1.55f, z), s.f.x * 0.02f, s.f.y * s.Any(0.4f, 0.6f), s.f.z * s.Any(0.8f, 1.3f), s.f.x);
            }
        }
    }

    void ByTheDoor(bool lit = true)
    {
        if (site.OnRock && site.kind != "school") Sides();
        float side = door > 0f ? -1f : 1f, x = door + side * 0.95f;
        if (lit)
        {
            s.Beam("iron", new Vector3(x, 2.22f, 0f), new Vector3(x, 2.3f, -0.42f), 0.03f, 0.03f);
            HollowThings.Hanging(s, x, 1.92f, -0.4f, 2.3f, 2.1f, 0.14f);
        }
        for (int i = 0; i < 5; i++)
        {
            float at = s.Any(-w + 0.3f, w - 0.3f);
            if (Mathf.Abs(at - door) < 0.95f) continue;
            float kind = s.Any();
            if (kind < 0.4f) HollowThings.Jar(s, at, 0f, -0.32f, s.Any(0.35f, 0.75f));
            else if (kind < 0.55f) HollowThings.Barrel(s, at, 0f, -0.36f, 0.25f, 0.65f, s.Chance(0.5f) ? "mushroom" : null);
            else if (kind < 0.7f) HollowThings.Crate(s, at, 0f, -0.36f, s.Any(-8f, 8f), 0.5f, s.Pick("mushroom", "brown cap", null));
            else if (kind < 0.85f) HollowThings.Basket(s, at, 0f, -0.33f, 0.2f, s.Pick("mushroom", "bread", null));
            else HollowThings.Sack(s, at, 0f, -0.33f, 0.5f);
        }
        float bench = side * w * 0.55f;
        if (w > 3f && Mathf.Abs(bench - door) > 1.5f && s.Chance(0.6f))
        {
            HollowThings.Bench(s, bench, 0f, -0.55f, 1.4f, 0f, "grey plank", s.Chance(0.4f));
            s.Stand("sits", bench, 0f, -0.55f, 180f, 0.44f);
        }
    }

    void Deck(float y, float stairFrom, float stairLong, float thick = 0.09f)
    {
        float in_ = 0.05f, back = d - Thick - 0.95f;
        for (float x = -w - 0.32f; x < w; x += 0.86f) s.Pole("pole", new Vector3(Mathf.Clamp(x + 0.5f, -w + 0.2f, w - 0.2f), y - thick - 0.075f, -0.28f), new Vector3(Mathf.Clamp(x + 0.5f, -w + 0.2f, w - 0.2f), y - thick - 0.075f, stairLong > 0f ? back - 0.02f : d - 0.1f), 0.075f, 0.07f, 6);
        int n = Mathf.RoundToInt((d - 2f * in_) / 0.27f);
        for (int i = 0; i < n; i++)
        {
            float a = in_ + (d - 2f * in_) * i / n, b = a + (d - 2f * in_) / n - 0.01f;
            if (stairLong <= 0f || b < back)
            {
                s.Box("plank", -w + in_, y - thick, a, w - in_, y, b, 0f, 0.6f);
                continue;
            }
            if (stairFrom > -w + in_ + 0.1f) s.Box("plank", -w + in_, y - thick, a, stairFrom, y, b, 0f, 0.6f);
            if (stairFrom + stairLong < w - in_ - 0.1f) s.Box("plank", stairFrom + stairLong, y - thick, a, w - in_, y, b, 0f, 0.6f);
        }
    }

    float StairInto(float y, float high)
    {
        int n = Mathf.CeilToInt(high / 0.205f);
        float tread = 0.25f, long_ = n * tread, from = w - Thick - long_ - 0.05f, z = d - Thick - 0.47f;
        if (from < -w + Thick + 0.7f) from = -w + Thick + 0.7f;
        s.In(s.f.In(from, y, z, 90f), () => HollowThings.Steps(s, Vector3.zero, new Vector3(0f, high, long_), 0.86f, "plank", 0.205f, false));
        return from;
    }

    void Edge(float y, float high, float stairFrom, float stairLong, bool low)
    {
        float t = 0.11f;
        if (low)
        {
            Wall(new Vector3(-w, y, t), new Vector3(w, y, t), high, wall, 0.2f);
            Wall(new Vector3(-w + t, y, 0.2f), new Vector3(-w + t, y, d - 0.2f), high, wall, 0.2f);
            Wall(new Vector3(w - t, y, 0.2f), new Vector3(w - t, y, d - 0.2f), high, wall, 0.2f);
            Wall(new Vector3(-w, y, d - t), new Vector3(w, y, d - t), high, wall, 0.2f);
        }
        else
        {
            HollowThings.Rail(s, new Vector3(-w + t, y, t), new Vector3(w - t, y, t), 0.95f);
            HollowThings.Rail(s, new Vector3(-w + t, y, t), new Vector3(-w + t, y, d - t), 0.95f);
            HollowThings.Rail(s, new Vector3(w - t, y, t), new Vector3(w - t, y, d - t), 0.95f);
            HollowThings.Rail(s, new Vector3(-w + t, y, d - t), new Vector3(w - t, y, d - t), 0.95f);
        }
        if (stairLong > 0f) HollowThings.Rail(s, new Vector3(stairFrom + 0.95f, y, d - Thick - 1f), new Vector3(stairFrom + stairLong - 0.7f, y, d - Thick - 1f), 0.8f, false);
    }

    void Best(float y, bool bed, float zMost)
    {
        float left = -w + 0.45f, right = w - 0.45f;
        if (bed)
        {
            bool wide = s.Chance(0.55f);
            HollowThings.Bed(s, left + (wide ? 0.55f : 0.3f), y, 1.45f, 180f, wide);
            s.Stand("sleeps", left + (wide ? 0.55f : 0.3f), y + 0.47f, 1.45f, 180f, 0.47f);
            HollowThings.Rug(s, left + 2.1f, y, 1.4f, 1.2f, 1.7f);
            HollowThings.Lamp(s, left + (wide ? 1.55f : 1.1f), y + 0.62f, 0.62f, 0.8f, 0.09f);
            HollowThings.Stool(s, left + (wide ? 1.55f : 1.1f), y, 0.62f, 0.48f);
        }
        float tx = right - 1.15f, tz = Mathf.Min(1.55f, zMost - 1.2f);
        HollowThings.Table(s, tx, y, tz, 1.25f, 0.8f);
        HollowThings.Stool(s, tx - 0.95f, y, tz + 0.1f);
        HollowThings.Stool(s, tx + 0.15f, y, tz + 0.75f);
        HollowThings.Stool(s, tx, y, tz - 0.75f);
        s.Stand("sits", tx - 0.95f, y, tz + 0.1f, 90f);
        s.Stand("eats", tx, y, tz - 0.75f, 0f);
        HollowThings.Bowl(s, tx - 0.3f, y + 0.72f, tz, 0.1f, null, s.Pick("mushroom", "bread", "cress"));
        HollowThings.Bowl(s, tx + 0.28f, y + 0.72f, tz + 0.18f, 0.08f);
        HollowThings.Jar(s, tx + 0.3f, y + 0.72f, tz - 0.2f, 0.22f);
        HollowThings.Lamp(s, tx, y + 0.86f, tz + 0.05f, 1.5f, 0.11f);
        float kind = s.Any();
        if (kind < 0.4f)
        {
            Vector3 a = new(-w + 0.15f, y, 0.15f), b = new(-w + 0.15f, y, 2.7f), c = new(-w + 2.6f, y, 0.15f), e = new(-w + 2.6f, y, 2.7f);
            foreach (var p in new[] { a, b, c, e }) s.Pole("pole", p, p + Vector3.up * (p.x < -w + 1f ? 2.3f : 2.05f), 0.03f, 0.026f, 5);
            s.Lid(HollowThings.Dye(s), a + Vector3.up * 2.28f, c + Vector3.up * 2.04f, e + Vector3.up * 2.04f, b + Vector3.up * 2.28f, 0.17f);
            if (s.Chance(0.6f)) s.Hung(HollowThings.Dye(s), b + Vector3.up * 2.2f, e + Vector3.up * 1.98f, 1.5f, 0.05f, 0.04f);
        }
        else if (kind < 0.65f) HollowThings.Drip(s, right - 1.3f, y, Mathf.Min(zMost - 0.4f, 3f), s.Any(-30f, 30f));
        else if (kind < 0.85f) HollowThings.Rack(s, right - 1.65f, y, Mathf.Min(zMost - 0.5f, 3f), 0f, 1.7f, s.Pick("mushroom", "fish"));
        if (s.Chance(0.75f))
        {
            Vector3 a = new(-w + 0.2f, y, zMost - 0.15f), b = new(w - 1.15f, y, zMost - 0.15f);
            s.Pole("pole", a, a + Vector3.up * 2.15f, 0.03f, 0.025f, 5);
            s.Pole("pole", b, b + Vector3.up * 2.15f, 0.03f, 0.025f, 5);
            HollowThings.Washing(s, a + Vector3.up * 2.08f, b + Vector3.up * 2.08f, 0.14f, 0.75f);
        }
        for (int i = 0; i < 3; i++) HollowThings.Jar(s, s.Any(-0.5f, 0.6f), y, s.Any(0.35f, 0.6f), s.Any(0.25f, 0.5f));
    }

    void Living(float y, bool stair, bool bed, bool dark = false)
    {
        float left = -w + Thick, right = w - Thick, back = d - Thick - (stair ? 1.05f : 0f);
        bool turned = door > 0f, shallow = stair && d < 5.1f;
        float far = turned ? left : right, sign = turned ? 1f : -1f;
        if (s.Chance(0.6f)) HollowThings.Hearth(s, far + sign * 0.85f, y, 1.05f, 1.4f);
        else HollowThings.Oven(s, far + sign * 0.62f, y, 1.15f, turned ? 270f : 90f, 0.75f);
        s.Stand("cooks", far + sign * 1.6f, y, 1.05f, turned ? 270f : 90f);
        float tx = (left + right) * 0.5f + sign * 0.35f, tz = Mathf.Min(2.7f, back - 1f);
        if (bed)
        {
            HollowThings.Bed(s, far + sign * 0.62f, y, back - 1.1f, 0f, true);
            s.Stand("sleeps", far + sign * 0.62f, y + 0.47f, back - 1.1f, 0f, 0.47f);
            tx += sign * 0.7f;
        }
        else HollowThings.Chest(s, far + sign * 0.6f, y, back - 0.4f, 0f);
        HollowThings.Rug(s, tx, y, tz, 1.9f, 1.5f);
        if (!shallow)
        {
            HollowThings.Table(s, tx, y, tz, 1.15f, 0.75f, s.Chance(0.3f) ? 0.4f : 0.7f);
            HollowThings.Bowl(s, tx - 0.2f, y + 0.7f, tz, 0.1f, null, s.Pick("bread", "mushroom"));
            HollowThings.Stool(s, tx + 0.85f, y, tz);
            HollowThings.Stool(s, tx - 0.85f, y, tz + 0.1f);
        }
        HollowThings.Hanging(s, tx, y + 1.62f, tz, y + High, dark ? 0.35f : 1.7f, 0.13f, true);
        HollowThings.Shelf(s, stair ? right - 0.95f : (left + right) * 0.5f - sign * 0.6f, y + 1.15f, back - 0.01f, 1.7f, 180f, 2);
        float near = turned ? right : left;
        HollowThings.Shelf(s, near, y + 1.05f, d * 0.72f - 0.4f, 1.1f, turned ? 270f : 90f, 2);
        if (s.Chance(0.5f) || shallow) HollowThings.Barrel(s, near - (turned ? 0.35f : -0.35f), y, d * 0.7f - 0.5f);
        else HollowThings.Loom(s, near - (turned ? 1f : -0.8f), y, back - (stair ? 1.35f : 0.9f), 180f, HollowThings.Dye(s));
        for (int i = 0; i < 3; i++) s.Hung(s.Pick("rust", "undyed", "ink"), new Vector3(near - (turned ? 0.06f : -0.06f), y + 1.72f, 0.7f + i * 0.28f), new Vector3(near - (turned ? 0.06f : -0.06f), y + 1.72f, 0.9f + i * 0.28f), s.Any(0.6f, 0.95f), 0.03f, 0f);
    }

    void Home(bool deck, bool dark)
    {
        Base();
        if (!deck)
        {
            Shell(Up, 2.15f, true);
            Door(Up, s.Chance(0.5f));
            Living(Up, false, true, dark);
            s.Lid(HollowThings.Dye(s), new Vector3(-w + 0.1f, 2.36f, d * 0.52f), new Vector3(w - 0.1f, 2.36f, d * 0.52f), new Vector3(w - 0.1f, 2.4f, d - 0.1f), new Vector3(-w + 0.1f, 2.4f, d - 0.1f), 0.24f);
            ByTheDoor(!dark);
            return;
        }
        Shell(Up, High, true);
        Door(Up, s.Chance(0.4f));
        float top = Up + High + 0.24f, from = StairInto(Up, top - Up), long_ = Mathf.CeilToInt((top - Up) / 0.205f) * 0.25f;
        Living(Up, true, dark, dark);
        Deck(top, from, long_);
        Edge(top, 0.5f, from, long_, s.Chance(0.6f));
        if (dark) DarkTop(top);
        else Best(top, true, d - 1.45f);
        ByTheDoor(!dark);
    }

    void Cut(int number)
    {
        Base();
        float t = Thick * 0.5f, high = s.Any(2.2f, 3.1f), other = door > 0f ? -w * 0.5f : w * 0.5f;
        var front = new List<Gap> { new(w + door, 1.05f, 0f, 2.05f), new(w + other, 0.9f, 0.9f, 1.85f) };
        front.Sort((p, q) => p.from.CompareTo(q.from));
        if (front[0].to > front[1].from - 0.1f) front.RemoveAt(front[0].low > 0f ? 0 : 1);
        Wall(new Vector3(-w, Up, t), new Vector3(w, Up, t), high, wall, Thick, front.ToArray());
        foreach (float q in new[] { -1f, 1f }) Wall(new Vector3(q * (w - t), Up, Thick), new Vector3(q * (w - t), Up, d), high, wall, Thick);
        Door(Up, number % 2 == 0);
        float far = door > 0f ? -w + Thick : w - Thick, sign = door > 0f ? 1f : -1f;
        HollowThings.Bed(s, far + sign * 0.6f, Up, d - 1.15f, 0f, false);
        HollowThings.Table(s, far + sign * 0.7f, Up, 1.1f, 0.9f, 0.7f, 0.7f);
        HollowThings.Stool(s, far + sign * 1.5f, Up, 1.15f);
        if (number % 3 == 0) s.Stand("sits", far + sign * 1.5f, Up, 1.15f, sign > 0f ? 270f : 90f);
        HollowThings.Lamp(s, far + sign * 0.6f, Up + 0.86f, 1.1f, 2f, 0.13f, true);
        HollowThings.Shelf(s, 0f, Up + 1.2f, d - 0.05f, 1.4f, 180f, 1);
        HollowThings.Rug(s, 0f, Up, d * 0.45f, 1.3f, 1.5f);
        s.Lid(HollowThings.Dye(s), new Vector3(-w + 0.1f, Up + high + 0.05f, d * 0.35f), new Vector3(w - 0.1f, Up + high + 0.05f, d * 0.35f), new Vector3(w - 0.1f, Up + high + 0.1f, d), new Vector3(-w + 0.1f, Up + high + 0.1f, d), 0.2f);
        ByTheDoor();
        if (number % 3 == 1) HollowThings.Washing(s, new Vector3(-w, Up + high + 0.7f, 0.1f), new Vector3(w, Up + high + 0.7f, 0.1f), 0.15f);
        if (number % 3 == 1) foreach (float q in new[] { -w, w }) s.Pole("pole", new Vector3(q, Up + high - 0.2f, 0.1f), new Vector3(q, Up + high + 0.8f, 0.1f), 0.03f, 0.03f, 5);
    }

    void DarkTop(float y)
    {
        HollowThings.Bed(s, -w + 1f, y, 1.5f, 180f, true);
        s.Stand("sleeps", -w + 1f, y + 0.47f, 1.5f, 180f, 0.47f);
        HollowThings.Rack(s, w - 1.5f, y, 1.6f, 0f, 1.8f, "mushroom");
    }

    void Tall()
    {
        Base();
        Shell(Up, High, true);
        Door(Up, false);
        float mid = Up + High + 0.24f, top = mid + 2.35f, from = StairInto(Up, mid - Up), long_ = Mathf.CeilToInt((mid - Up) / 0.205f) * 0.25f;
        Living(Up, true, false);
        Deck(mid, from, long_);
        string below = wall;
        float t = 0.12f;
        string upper = s.Pick("grey plank", "blue plank", "white", "red plank", "white");
        Wall(new Vector3(-w, mid, t), new Vector3(w, mid, t), 2f, upper, 0.18f, new Gap(w * 0.55f, 0.9f, 0.7f, 1.65f), new Gap(w * 1.45f, 0.9f, 0.7f, 1.65f));
        Wall(new Vector3(-w + t, mid, 0.2f), new Vector3(-w + t, mid, d - 0.2f), 2f, upper, 0.18f, new Gap(d * 0.4f, 0.8f, 0.7f, 1.65f));
        Wall(new Vector3(w - t, mid, 0.2f), new Vector3(w - t, mid, d - 0.2f), 2f, upper, 0.18f, new Gap(d * 0.4f, 0.8f, 0.7f, 1.65f));
        Wall(new Vector3(-w, mid, d - t), new Vector3(w, mid, d - t), 2f, upper, 0.18f);
        HollowThings.Rail(s, new Vector3(from + 0.95f, mid, d - Thick - 1f), new Vector3(from + long_ - 0.7f, mid, d - Thick - 1f), 0.8f, false);
        foreach (float a in new[] { -0.45f, 0.45f })
        {
            s.Box("dark plank", a * w * 2f * 0.5f - 0.5f, mid + 0.62f, -0.12f, a * w * 2f * 0.5f + 0.5f, mid + 0.7f, 0.04f);
            if (s.Chance(0.6f)) s.Hung(HollowThings.Dye(s), new Vector3(a * w - 0.42f, mid + 0.69f, -0.13f), new Vector3(a * w + 0.36f, mid + 0.69f, -0.13f), s.Any(0.5f, 0.9f), 0.02f, 0f);
        }
        Best(mid, true, d - 1.45f);
        ByTheDoor();
        s.Lid(HollowThings.Dye(s), new Vector3(-w, mid + 2.02f, 0.05f), new Vector3(w * 0.15f, mid + 2.02f, 0.05f), new Vector3(w * 0.15f, mid + 2.02f, d - 1.6f), new Vector3(-w, mid + 2.02f, d - 1.6f), 0.22f);
    }

    void Shop()
    {
        Base();
        Shell(Up, High, false, 1.9f);
        float top = Up + High + 0.24f, from = StairInto(Up, top - Up), long_ = Mathf.CeilToInt((top - Up) / 0.205f) * 0.25f;
        string sells = site.name.Contains("bread") ? "bread" : site.name.Contains("lid") || site.name.Contains("oil") ? "lamps" : null;
        float side = door > 0f ? -1f : 1f;
        s.Box("dark plank", door + side * 1.05f, 0f, -0.75f, door + side * 2.75f, 0.06f, -0.15f);
        HollowThings.Table(s, door + side * 1.9f, 0f, -0.5f, 1.6f, 0.6f, 0.8f);
        for (int i = 0; i < 5; i++)
            if (sells == "bread") s.Turned("bread", new Vector3(door + side * 1.9f - 0.6f + i * 0.3f, 0.8f, -0.5f), 8, (0.08f, 0f), (0.13f, 0.05f), (0.09f, 0.12f), (0.001f, 0.14f));
            else if (sells == "lamps") HollowThings.Unlit(s, door + side * 1.9f - 0.6f + i * 0.3f, 0.8f, -0.5f);
            else HollowThings.Bowl(s, door + side * 1.9f - 0.6f + i * 0.3f, 0.8f, -0.5f, 0.12f, null, s.Pick("mushroom", "fish", "brown cap"));
        s.Lid(s.Pick("rust", "saffron", "ink"), new Vector3(-w + 0.1f, 2.5f, 0f), new Vector3(w - 0.1f, 2.5f, 0f), new Vector3(w - 0.1f, 2.15f, -1.3f), new Vector3(-w + 0.1f, 2.15f, -1.3f), 0.07f);
        foreach (float a in new[] { -w + 0.12f, w - 0.12f }) s.Pole("pole", new Vector3(a, -0.1f, -1.28f), new Vector3(a, 2.17f, -1.28f), 0.035f, 0.03f, 5);
        HollowThings.Hanging(s, door + side * 1.9f, 1.72f, -0.7f, 2.25f, 2.2f, 0.14f);
        float left = -w + Thick, right = w - Thick;
        HollowThings.Shelf(s, left, Up + 0.75f, d * 0.4f, d * 0.5f, 90f, 3, sells);
        HollowThings.Shelf(s, right, Up + 0.75f, d * 0.4f, d * 0.5f, 270f, 3, sells);
        if (sells == "bread")
        {
            HollowThings.Oven(s, side * 0.7f, Up, d - 1.95f, 0f, 1f, true);
            s.Stand("cooks", side * 0.7f, Up, d - 3.3f, 0f);
        }
        else
        {
            HollowThings.Table(s, side * 0.7f, Up, d * 0.45f, 1.7f, 0.7f, 0.85f);
            HollowThings.Lamp(s, side * 0.2f, Up + 1f, d * 0.45f, 1.1f, 0.11f, true);
            for (int i = 0; i < 4; i++)
                if (sells == "lamps") HollowThings.Unlit(s, side * 0.7f - 0.6f + i * 0.33f, Up + 0.85f, d * 0.45f + 0.15f);
                else HollowThings.Jar(s, side * 0.7f - 0.6f + i * 0.33f, Up + 0.85f, d * 0.45f + 0.15f, s.Any(0.15f, 0.3f));
            s.Stand("stands", side * 0.7f, Up, d * 0.45f + 0.8f, 180f);
        }
        HollowThings.Hanging(s, 0f, Up + 1.75f, d * 0.4f, Up + High, 1.7f, 0.13f, true);
        Deck(top, from, long_);
        Edge(top, 0.5f, from, long_, true);
        Best(top, true, d - 1.45f);
        s.Stand("sells", door + side * 1.9f, 0f, 0.0f - 0.95f, 0f);
    }

    void Work()
    {
        Base();
        Shell(Up, 2.2f, true, 1.9f);
        HollowThings.Hanging(s, 0f, Up + 1.7f, d * 0.45f, Up + 2.45f, 2.2f, 0.15f, true);
        s.Pole("pole", new Vector3(0f, Up + 2.45f, 0.1f), new Vector3(0f, Up + 2.45f, d - 0.1f), 0.06f, 0.06f, 6);
        ByTheDoor();
        float left = -w + Thick, right = w - Thick;
        if (site.name.Contains("net"))
        {
            for (int i = 0; i < 3; i++) HollowThings.Net(s, new Vector3(left + 0.4f, 2.3f, 1f + i * 1.4f), new Vector3(right - 0.3f, 2.3f, 1.2f + i * 1.4f), 1.1f);
            for (int i = 0; i < 4; i++) HollowThings.Basket(s, left + 0.5f + i * 0.55f, Up, d - 0.8f, 0.24f);
            HollowThings.Stool(s, 0.7f, Up, 1.6f);
            s.Stand("mends", 0.7f, Up, 1.6f, 200f);
        }
        else if (site.name.Contains("dyer"))
        {
            foreach (var (x, dye) in new[] { (-1.8f, "rust"), (-0.4f, "saffron"), (1f, "ink") })
            {
                s.Turned("clay", new Vector3(x, Up, d - 1.5f), 13, (0.4f, 0f), (0.56f, 0.3f), (0.6f, 0.75f), (0.5f, 0.76f), (0.48f, 0.62f));
                s.Turned(dye, new Vector3(x, Up, d - 1.5f), 13, (0.49f, 0.64f), (0.001f, 0.65f));
            }
            for (int i = 0; i < 4; i++) HollowThings.Washing(s, new Vector3(left + 0.1f, 2.36f, 0.9f + i * 0.8f), new Vector3(right - 0.1f, 2.36f, 0.9f + i * 0.8f), 0.05f, 0.7f);
            s.Stand("stirs", -0.4f, Up, d - 2.4f, 0f);
        }
        else if (site.name.Contains("crystal"))
        {
            HollowThings.Table(s, -0.6f, Up, d * 0.5f, 2.6f, 0.9f);
            for (int i = 0; i < 22; i++) s.Drip("crystal", new Vector3(-0.6f + s.Any(-1.2f, 1.2f), Up + 0.7f, d * 0.5f + s.Any(-0.36f, 0.36f)), s.Any(0.025f, 0.06f), s.Any(0.07f, 0.26f), false, 5);
            HollowThings.Lamp(s, -0.4f, Up + 0.9f, d * 0.5f, 1.4f, 0.12f, true);
            HollowThings.Bench(s, -0.6f, Up, d * 0.5f + 0.85f, 2f);
            s.Stand("sits", -0.2f, Up, d * 0.5f + 0.85f, 180f);
            for (int i = 0; i < 3; i++) HollowThings.Crate(s, right - 0.5f, Up, 1f + i * 0.8f, 4f * i, 0.6f, "crystal");
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                s.Turned("pale clay", new Vector3(-1.6f + i * 1.2f, Up, d - 1.3f), 12, (0.34f, 0f), (0.48f, 0.3f), (0.5f, 0.6f), (0.43f, 0.6f), (0.42f, 0.5f));
                s.Turned("white", new Vector3(-1.6f + i * 1.2f, Up, d - 1.3f), 12, (0.42f, 0.52f), (0.2f, 0.58f), (0.001f, 0.6f));
            }
            for (int i = 0; i < 4; i++) HollowThings.Sack(s, right - 0.5f, Up, 0.9f + i * 0.6f, 0.55f);
            s.Stand("stirs", -0.4f, Up, d - 2.2f, 0f);
        }
    }

    void Store()
    {
        Base();
        Shell(Up, 2.8f, false, 2.3f);
        HollowThings.Hanging(s, 0f, Up + 1.9f, d * 0.45f, Up + 2.9f, 1.9f, 0.15f, true);
        for (float x = -w + 0.6f; x < w; x += 1.4f) s.Pole("pole", new Vector3(x, Up + 2.88f, -0.3f), new Vector3(x, Up + 2.88f, d + 0.1f), 0.08f, 0.08f, 6);
        for (int i = 0; i < 14; i++) HollowThings.Sack(s, -w + 0.7f + (i % 5) * 0.55f, Up + (i / 5) * 0.42f, d - 0.8f, 0.6f);
        for (int i = 0; i < 6; i++) HollowThings.Barrel(s, w - 0.75f - (i % 2) * 0.65f, Up, 1f + (i / 2) * 0.7f, 0.3f, 0.85f, i % 3 == 0 ? "crystal" : null);
        for (int i = 0; i < 5; i++) HollowThings.Crate(s, w - 1f - i * 0.72f, Up, d - 0.75f, 0f, 0.62f, "crystal");
        ByTheDoor();
    }

    void Loom()
    {
        Base();
        Shell(Up, 2.3f, true, 1.7f);
        for (int i = 0; i < 4; i++) HollowThings.Loom(s, -w + 1.6f + i * 2.1f, Up, d * 0.62f, 180f, s.Pick("rust", "saffron", "ink", "linen"));
        for (int i = 0; i < 4; i += 2) s.Stand("weaves", -w + 1.6f + i * 2.1f, Up, d * 0.62f - 1.05f, 0f);
        for (float x = -w + 0.8f; x < w; x += 2.6f) HollowThings.Hanging(s, x + 0.4f, Up + 1.75f, d * 0.5f, Up + 2.42f, 1.7f, 0.13f, true);
        for (float x = -w + 0.5f; x < w; x += 1.5f) s.Pole("pole", new Vector3(x, Up + 2.42f, 0.05f), new Vector3(x, Up + 2.42f, d - 0.05f), 0.06f, 0.055f, 6);
        for (int i = 0; i < 6; i++) HollowThings.Folded(s, -w + 0.9f + i * 0.5f, Up, d - 0.6f, 0.42f, 0.45f, 3 + i % 4);
        ByTheDoor();
        for (int i = 0; i < 3; i++) s.Hung(s.Pick("saffron", "rust", "linen"), new Vector3(-w + 1f + i * 1.3f, 2.5f, -0.24f), new Vector3(-w + 1.9f + i * 1.3f, 2.5f, -0.24f), 1.5f, 0.02f, 0f);
    }

    void Inn()
    {
        Base();
        Shell(Up, High, true, 1.6f);
        float top = Up + High + 0.24f, from = StairInto(Up, top - Up), long_ = Mathf.CeilToInt((top - Up) / 0.205f) * 0.25f;
        float left = -w + Thick, right = w - Thick;
        HollowThings.Table(s, -1.1f, Up, 2.7f, 5.6f, 0.95f, 0.72f, "dark plank");
        HollowThings.Bench(s, -1.1f, Up, 1.95f, 5.2f, 0f, "plank");
        HollowThings.Bench(s, -1.1f, Up, 3.45f, 5.2f, 0f, "plank");
        for (int i = 0; i < 9; i++)
        {
            HollowThings.Bowl(s, -3.5f + i * 0.6f, Up + 0.72f, 2.7f + s.Any(-0.3f, 0.3f), 0.1f, null, i % 2 == 0 ? s.Pick("bread", "mushroom", "cress") : null);
            if (i % 3 == 1) HollowThings.Jar(s, -3.2f + i * 0.6f, Up + 0.72f, 2.7f, 0.26f);
        }
        for (int i = 0; i < 3; i++)
        {
            HollowThings.Hanging(s, -3f + i * 1.9f, Up + 1.6f, 2.7f, Up + High, 1.6f, 0.14f, true);
            s.Stand(i == 1 ? "talks" : "eats", -3f + i * 1.9f, Up, 1.95f, 0f, 0.44f);
            s.Stand(i == 1 ? "eats" : "talks", -2.2f + i * 1.7f, Up, 3.45f, 180f, 0.44f);
        }
        HollowThings.Oven(s, right - 0.75f, Up, 1.6f, 90f, 1.05f, true);
        s.Stand("cooks", right - 2.1f, Up, 1.6f, 90f);
        for (int i = 0; i < 4; i++) HollowThings.Barrel(s, left + 0.4f, Up, 1f + i * 0.68f, 0.3f, 0.85f);
        HollowThings.Shelf(s, 0.5f, Up + 1.2f, d - Thick - 1.06f, 3f, 180f, 2);
        Deck(top, from, long_);
        Edge(top, 0.55f, from, long_, false);
        for (int i = 0; i < 3; i++)
        {
            float x = -w + 1.6f + i * 3f;
            HollowThings.Table(s, x, top, 1.6f, 1.3f, 0.8f);
            HollowThings.Stool(s, x - 0.95f, top, 1.6f);
            HollowThings.Stool(s, x + 0.95f, top, 1.6f);
            HollowThings.Bowl(s, x - 0.2f, top + 0.72f, 1.6f, 0.1f, null, "bread");
            HollowThings.Lamp(s, x + 0.2f, top + 0.85f, 1.6f, 1.5f, 0.11f);
            if (i != 1) s.Stand("talks", x - 0.95f, top, 1.6f, 90f);
            if (i != 2) s.Stand("sits", x + 0.95f, top, 1.6f, 270f);
        }
        for (int i = 0; i < 2; i++) HollowThings.Bed(s, -w + 1f + i * 1.7f, top, d - 2.6f, 0f);
        s.Hung("rust", new Vector3(-w + 0.2f, top + 2f, d - 3.8f), new Vector3(-w + 3.6f, top + 2f, d - 3.8f), 1.8f);
        foreach (float a in new[] { -w + 0.2f, -w + 3.6f }) s.Pole("pole", new Vector3(a, top, d - 3.8f), new Vector3(a, top + 2.1f, d - 3.8f), 0.03f, 0.03f, 5);
        foreach (float a in new[] { -w * 0.62f, w * 0.62f })
        {
            HollowThings.Bench(s, a, 0f, -0.75f, 2.2f, 0f, "plank");
            s.Stand("drinks", a - 0.5f, 0f, -0.75f, 180f, 0.44f);
            s.Stand("talks", a + 0.5f, 0f, -0.75f, 200f, 0.44f);
            HollowThings.Hanging(s, a, 2.2f, -0.55f, 2.75f, 2.4f, 0.17f);
            s.Beam("pole", new Vector3(a, 2.75f, 0.1f), new Vector3(a, 2.78f, -0.75f), 0.07f, 0.07f);
        }
        Door(Up, true);
        s.Block("dark plank", s.f.P(door + 1.5f, 2.6f, -0.55f), s.f.z * 0.4f, s.f.y * 0.17f, s.f.x * 0.025f, s.f.z);
    }

    void School()
    {
        Base();
        Shell(Up, 1.15f, false, 2.4f);
        foreach (float x in new[] { -w + 0.2f, -w * 0.33f, w * 0.33f, w - 0.2f })
            foreach (float z in new[] { 0.2f, d - 0.2f }) s.Pole("pole", new Vector3(x, Up, z), new Vector3(x, Up + 2.9f, z), 0.075f, 0.065f, 7);
        s.Lid("linen", new Vector3(-w + 0.2f, Up + 2.85f, 0.2f), new Vector3(w - 0.2f, Up + 2.85f, 0.2f), new Vector3(w - 0.2f, Up + 2.85f, d - 0.2f), new Vector3(-w + 0.2f, Up + 2.85f, d - 0.2f), 0.5f);
        s.Box("char", -1.7f, Up + 0.75f, d - 0.42f, 1.7f, Up + 1.95f, d - 0.36f);
        for (int i = 0; i < 5; i++) s.Box("linen", -1.4f + i * 0.6f, Up + 1.1f + 0.1f * (i % 2), d - 0.44f, -1f + i * 0.6f, Up + 1.13f + 0.1f * (i % 2), d - 0.42f);
        for (int r = 0; r < 3; r++)
            for (int k = -1; k <= 1; k++)
            {
                HollowThings.Bench(s, k * 3.4f, Up, 1.6f + r * 1.45f, 2.5f, 0f, "plank");
                HollowThings.Table(s, k * 3.4f, Up, 2.2f + r * 1.45f, 2.4f, 0.45f, 0.62f);
                for (int i = 0; i < 3; i++) s.Box("slate", k * 3.4f - 0.95f + i * 0.75f, Up + 0.62f, 2.05f + r * 1.45f, k * 3.4f - 0.6f + i * 0.75f, Up + 0.635f, 2.3f + r * 1.45f);
                if (r < 2 || k != 0) s.Stand("learns", k * 3.4f + s.Any(-0.8f, 0.8f), Up, 1.6f + r * 1.45f, 0f, 0.42f);
                if (r != 1) s.Stand("learns", k * 3.4f - s.Any(-0.1f, 0.95f), Up, 1.6f + r * 1.45f, 0f, 0.42f);
            }
        s.Stand("teaches", 0.4f, Up, d - 1.1f, 180f);
        for (int k = -1; k <= 1; k++) HollowThings.Hanging(s, k * 3.4f, Up + 2f, d * 0.5f, Up + 2.5f, 2.2f, 0.16f);
        for (int k = 0; k < 3; k++) HollowThings.Shelf(s, -w + 1.6f + k * 0.01f, Up + 0.5f + k * 0.0f, d - 0.31f, 1.6f, 180f, 1);
    }

    void Smithy()
    {
        s.Box("rubble", -w, -1.1f, 0f, w, 0.05f, d, 0f, 0.1f);
        s.Box("paving", -w + 0.05f, 0.04f, 0.05f, w - 0.05f, 0.12f, d - 0.05f);
        Wall(new Vector3(-w, 0.1f, d - 0.2f), new Vector3(w, 0.1f, d - 0.2f), 2f, "sooted", 0.35f);
        Wall(new Vector3(-w + 0.2f, 0.1f, d * 0.4f), new Vector3(-w + 0.2f, 0.1f, d - 0.3f), 1.7f, "sooted", 0.35f);
        Wall(new Vector3(w - 0.2f, 0.1f, d * 0.5f), new Vector3(w - 0.2f, 0.1f, d - 0.3f), 1.3f, "sooted", 0.35f);
        s.Box("rubble", -1.5f, 0.1f, d - 2f, 1.1f, 0.85f, d - 0.5f);
        s.Box("char", -1.35f, 0.83f, d - 1.85f, 0.95f, 0.9f, d - 0.65f);
        for (int i = 0; i < 26; i++) s.Stone(i % 3 == 0 ? "char" : "ember", new Vector3(s.Any(-0.8f, 0.4f), 0.93f, d - 1.25f + s.Any(-0.35f, 0.35f)), new Vector3(0.08f, 0.06f, 0.08f), i * 31f, 0f, 0.3f, 2);
        var fire = s.Light(-0.2f, 1.25f, d - 1.35f, 12f, 0.05f);
        (fire.r, fire.g, fire.b) = (1f, 0.36f, 0.09f);
        fire.always = true;
        foreach (float x in new[] { -1.5f, 1.1f }) s.Box("rubble", x - 0.12f, 0.85f, d - 1.9f, x + 0.12f, 2.2f, d - 0.5f);
        s.Block("sooted", s.f.P(-0.2f, 2.45f, d - 1.2f), s.f.x * 1.45f, s.f.y * 0.26f, s.f.z * 0.72f, s.f.x);
        s.Block("sooted", s.f.P(-0.2f, 3.2f, d - 0.95f), s.f.x * 0.55f, s.f.y * 0.6f, s.f.z * 0.42f, s.f.x);
        s.Box("char", 0.95f, 0.1f, 2.45f, 1.45f, 0.62f, 2.95f);
        s.Box("iron", 0.9f, 0.62f, 2.58f, 1.6f, 0.84f, 2.82f);
        s.Pole("iron", new Vector3(0.95f, 0.76f, 2.7f), new Vector3(0.6f, 0.78f, 2.7f), 0.08f, 0.02f, 7);
        s.Box("ember", 1.05f, 0.845f, 2.66f, 1.5f, 0.87f, 2.72f);
        s.Stand("hammers", 1.2f, 0.12f, 2f, 0f);
        s.Stone("rust", new Vector3(-2.3f, 1f, d - 1.3f), new Vector3(0.65f, 0.4f, 0.38f), 0f, 0f, 0.12f, 5);
        s.Pole("pole", new Vector3(-2.9f, 1.2f, d - 1.3f), new Vector3(-3.3f, 1.75f, d - 2.1f), 0.03f, 0.03f, 5);
        s.Stand("pumps", -3.1f, 0.12f, d - 2.4f, 20f);
        HollowThings.Barrel(s, 2.2f, 0.12f, d - 1.1f, 0.33f, 0.75f);
        for (int i = 0; i < 9; i++) s.Pole("iron", new Vector3(w - 0.55f - i * 0.12f, 0.1f, d - 0.6f), new Vector3(w - 0.6f - i * 0.12f, s.Any(1.1f, 1.7f), d - 0.42f), 0.012f, 0.012f, 4);
        HollowThings.Table(s, w - 1.1f, 0.12f, 2.2f, 0.8f, 1.7f, 0.8f, "dark plank");
        for (int i = 0; i < 6; i++) HollowThings.Unlit(s, w - 1.3f + 0.2f * (i % 3), 0.92f, 1.6f + 0.2f * i);
        HollowThings.Post(s, -w + 0.6f, 0f, 0.4f, 2f);
        for (int i = 0; i < 4; i++) HollowThings.Sack(s, -w + 0.9f, 0.12f, d * 0.45f + i * 0.5f, 0.55f);
    }

    void Stilt()
    {
        for (float x = -w + 0.2f; x < w; x += (2f * w - 0.4f) / 3f)
            for (float z = 0.2f; z < d + 0.1f; z += (d - 0.4f) / 2f) s.Pole("dark plank", new Vector3(x + s.Any(-0.1f, 0.1f), -9.5f, z), new Vector3(x, 0f, z), 0.13f, 0.11f, 7);
        foreach (float z in new[] { 0.2f, d * 0.5f, d - 0.2f }) s.Beam("dark plank", new Vector3(-w - 0.3f, -0.1f, z), new Vector3(w + 0.3f, -0.1f, z), 0.16f, 0.18f);
        for (float z = -0.2f; z < d + 1.2f; z += 0.25f) s.Box("grey plank", -w - 0.35f, -0.02f, z, w + 0.35f, 0.04f, z + 0.238f);
        foreach (float z in new[] { d + 1.1f }) s.Pole("dark plank", new Vector3(-w, -9.5f, z), new Vector3(-w, 0f, z), 0.12f, 0.1f, 6);
        s.Pole("dark plank", new Vector3(w, -9.5f, d + 1.1f), new Vector3(w, 0f, d + 1.1f), 0.12f, 0.1f, 6);
        string look = s.Pick("grey plank", "blue plank", "plank");
        float t = 0.08f;
        float other = door > 0f ? w * 0.45f : w * 1.55f;
        var gaps = new List<Gap> { new(w + door, 1.05f, 0f, 1.98f), new(other, 0.8f, 0.85f, 1.65f) };
        gaps.Sort((p, q) => p.from.CompareTo(q.from));
        if (gaps[0].to > gaps[1].from) gaps.RemoveAt(gaps[0].low > 0f ? 0 : 1);
        Wall(new Vector3(-w, 0.04f, t), new Vector3(w, 0.04f, t), 2.1f, look, 0.09f, gaps.ToArray());
        Wall(new Vector3(-w + t, 0.04f, 0.12f), new Vector3(-w + t, 0.04f, d - 0.12f), 2.1f, look, 0.09f, new Gap(d * 0.5f, 1f, 0.8f, 1.7f));
        Wall(new Vector3(w - t, 0.04f, 0.12f), new Vector3(w - t, 0.04f, d - 0.12f), 2.1f, look, 0.09f, new Gap(d * 0.5f, 1f, 0.8f, 1.7f));
        Wall(new Vector3(-w, 0.04f, d - t), new Vector3(w, 0.04f, d - t), 2.1f, look, 0.09f, new Gap(w * 0.7f, 1.1f, 0f, 1.98f));
        foreach (float x in new[] { -w, w })
            foreach (float z in new[] { 0f, d }) s.Pole("pole", new Vector3(x, 0f, z), new Vector3(x, 2.75f, z), 0.07f, 0.06f, 6);
        s.Pole("pole", new Vector3(-w, 2.7f, 0f), new Vector3(w, 2.7f, 0f), 0.045f, 0.045f, 5);
        s.Pole("pole", new Vector3(-w, 2.7f, d), new Vector3(w, 2.7f, d), 0.045f, 0.045f, 5);
        s.Lid(HollowThings.Dye(s), new Vector3(-w, 2.68f, d * 0.45f), new Vector3(w, 2.68f, d * 0.45f), new Vector3(w, 2.68f, d), new Vector3(-w, 2.68f, d), 0.3f);
        Door(0.04f, true);
        bool turned = door > 0f;
        float far = turned ? -w + 0.15f : w - 0.15f, sign = turned ? 1f : -1f;
        HollowThings.Bed(s, far + sign * 0.75f, 0.04f, d - 1.3f, 0f, true);
        s.Stand("sleeps", far + sign * 0.75f, 0.51f, d - 1.3f, 0f, 0.47f);
        HollowThings.Table(s, far + sign * 0.8f, 0.04f, 1.2f, 1f, 0.8f, 0.7f);
        HollowThings.Stool(s, far + sign * 1.6f, 0.04f, 1.25f);
        s.Stand("sits", far + sign * 1.6f, 0.04f, 1.25f, turned ? 270f : 90f);
        HollowThings.Lamp(s, far + sign * 0.75f, 0.88f, 1.2f, 1.6f, 0.12f, true);
        HollowThings.Shelf(s, -far, 1.05f, d * 0.4f, 1.5f, turned ? 270f : 90f, 2);
        HollowThings.Rug(s, 0f, 0.04f, d * 0.5f, 1.4f, 2f);
        HollowThings.Rack(s, 0.4f, 0.04f, d + 0.55f, 0f, w * 1.1f, "fish");
        s.Pole("pole", new Vector3(-w - 0.2f, 0f, -0.1f), new Vector3(-w - 0.2f, 2.4f, -0.1f), 0.04f, 0.035f, 5);
        HollowThings.Hanging(s, -w - 0.2f, 2f, -0.32f, 2.4f, 2f, 0.14f);
        s.Beam("pole", new Vector3(-w - 0.2f, 2.4f, 0f), new Vector3(-w - 0.2f, 2.42f, -0.42f), 0.04f, 0.04f);
        HollowThings.Washing(s, new Vector3(w + 0.2f, 2.2f, 0.1f), new Vector3(w + 0.2f, 2.2f, d + 1f), 0.1f, 0.8f);
        s.Pole("pole", new Vector3(w + 0.2f, 0f, 0.1f), new Vector3(w + 0.2f, 2.3f, 0.1f), 0.035f, 0.03f, 5);
        s.Pole("pole", new Vector3(w + 0.2f, 0f, d + 1f), new Vector3(w + 0.2f, 2.3f, d + 1f), 0.035f, 0.03f, 5);
    }

    void Hung(System.Func<Vector3, float> roof)
    {
        for (float z = -1.15f; z < d; z += 0.25f) s.Box("grey plank", -w, -0.08f, z, w, 0f, z + 0.238f);
        foreach (float x in new[] { -w + 0.15f, 0f, w - 0.15f }) s.Beam("dark plank", new Vector3(x, -0.17f, -1.2f), new Vector3(x, -0.17f, d + 0.1f), 0.14f, 0.18f);
        foreach (float x in new[] { -w + 0.05f, w - 0.05f })
            foreach (float z in new[] { -1.05f, d - 0.05f })
            {
                float up = roof(s.f.P(x * 0.8f, 0f, z * 0.8f)) - site.at.y;
                s.Pole("rope", new Vector3(x, -0.3f, z), new Vector3(x * 0.8f, up + 0.7f, z * 0.8f), 0.075f, 0.075f, 7);
            }
        string look = s.Pick("straw", "plank", "grey plank");
        float t = 0.05f;
        Wall(new Vector3(-w + 0.1f, 0f, t), new Vector3(w - 0.1f, 0f, t), 1.95f, look, 0.06f, new Gap(w - 0.1f + door * 0.6f, 1f, 0f, 1.9f));
        Wall(new Vector3(-w + 0.1f, 0f, 0.1f), new Vector3(-w + 0.1f, 0f, d - 0.1f), 1.2f, look, 0.06f);
        Wall(new Vector3(w - 0.1f, 0f, 0.1f), new Vector3(w - 0.1f, 0f, d - 0.1f), 1.95f, look, 0.06f, new Gap(d * 0.5f, 1.1f, 0.8f, 1.6f));
        Wall(new Vector3(-w + 0.1f, 0f, d - 0.1f), new Vector3(w - 0.1f, 0f, d - 0.1f), 1.2f, look, 0.06f);
        HollowThings.Bed(s, -w + 0.8f, 0f, d - 1.25f, 0f, true);
        s.Stand("sleeps", -w + 0.8f, 0.47f, d - 1.25f, 0f, 0.47f);
        HollowThings.Table(s, w - 0.8f, 0f, d - 1f, 0.9f, 0.7f, 0.6f);
        HollowThings.Stool(s, w - 1.6f, 0f, d - 1f);
        s.Stand("sits", w - 1.6f, 0f, d - 1f, 90f);
        HollowThings.Lamp(s, w - 0.8f, 0.76f, d - 1f, 1.7f, 0.12f, true);
        HollowThings.Rug(s, 0f, 0f, d * 0.42f, 1.6f, 1.2f);
        HollowThings.Shelf(s, w - 0.14f, 1.1f, 1f, 0.9f, 270f, 2);
        s.Hung(HollowThings.Dye(s), new Vector3(-w + 0.15f, 1.98f, d * 0.5f), new Vector3(-0.1f, 1.98f, d * 0.5f), 1.7f);
        s.Pole("pole", new Vector3(-w + 0.1f, 2f, d * 0.5f), new Vector3(w - 0.1f, 2f, d * 0.5f), 0.025f, 0.025f, 5);
        HollowThings.Hanging(s, w - 0.35f, 2.2f, -0.75f, 2.8f, 2.4f, 0.14f);
        HollowThings.Hanging(s, 0f, -1.1f, d * 0.4f, -0.1f, 2.6f, 0.2f);
        s.Beam("pole", new Vector3(w - 0.35f, 2.8f, 0.05f), new Vector3(w - 0.35f, 2.82f, -0.8f), 0.04f, 0.05f);
        s.Pole("pole", new Vector3(w - 0.35f, 0f, 0.05f), new Vector3(w - 0.35f, 2.85f, 0.05f), 0.035f, 0.03f, 5);
    }
}
