using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The things in the hulk landing's rooms (docs/design/studies/city-from-ground/quarters/hulks/insides.md), made of what comes off a ship: bunks built into the side with a curtain, cots and hammocks slung from the beams, a cradle that is a small boat; brick galley stoves and iron ones, a sandbox hearth; tables hung on ropes, laid over a capstan, a hatch cover or two casks; shelves with a lip against the swell, pegs, chests; and each trade's own bench and wares. Every piece is drawn with its back on a wall: right along the wall, up, and out into the room.
public sealed class HulkFurniture
{
    const string Plank = HulkShapes.Plank, OldPlank = HulkShapes.OldPlank, Fresh = HulkShapes.Fresh, Brown = HulkShapes.Brown, OldTar = HulkShapes.OldTar, Bleached = HulkShapes.Bleached, Iron = HulkShapes.Iron, Gilt = HulkShapes.Gilt, Lamp = HulkShapes.Lamp, Canvas = HulkShapes.Sail, OldSail = HulkShapes.OldSail, TanSail = HulkShapes.TanSail, Linen = CityLooks.Linen, Woad = CityLooks.Woad, Cloth = CityLooks.Cloth, Cob = CityLooks.Cob, Smoked = CityLooks.Smoked;
    static readonly string[] bedding = { Woad, Cloth, TanSail, Linen, CityLooks.Madder, OldSail };
    static readonly string[] pots = { Cob, Smoked, Brown, CityLooks.Slate };
    readonly KitRecipe r;
    readonly Grown g;
    Vector3 at;
    Quaternion turn = Quaternion.identity;

    public HulkFurniture(KitRecipe r, Grown g) => (this.r, this.g) = (r, g);

    public static readonly string[] Trades =
    {
        "inn", "reeve", "lamps", "oars", "sails", "finds", "chandler", "ferry", "carver", "pumps", "lashings", "nets", "cooper", "bells", "pilot", "salvage", "blocks", "crew", "ropes", "knots", "broker", "captain", "fish", "lanterns", "hatches",
        "boys", "widow", "eels", "twins", "rags", "oldpump", "oakum", "crabs",
    };

    public void Set(Vector3 at, float yaw)
    {
        this.at = at;
        turn = Quaternion.Euler(0f, yaw, 0f);
        g.at = at;
        g.turn = turn;
    }

    public void Off()
    {
        g.at = Vector3.zero;
        g.turn = Quaternion.identity;
    }

    static float U(int n, int k) => HulkShapes.U(n, k, 9911);
    static Vector3 V(float x, float y, float z) => new(x, y, z);
    static Quaternion Q(float x, float y, float z) => Quaternion.Euler(x, y, z);
    void Bit(string look, float x, float y, float z, float w, float h, float d, float yaw = 0f, float pitch = 0f, float roll = 0f) => HulkShapes.Slab(g, look, V(x, y, z), V(w, h, d), Q(pitch, yaw, roll));
    void Pole(string look, Vector3 a, Vector3 b, float thick, float to = -1f, int sides = 6) => HulkShapes.Spar(g, a, b, thick, to < 0f ? thick * 0.85f : to, look, sides);
    void Tied(Vector3 a, Vector3 b, float thick = 0.025f, float sag = 0f) => HulkShapes.Line(g, a, b, sag, thick, sag > 0f ? 5 : 1);
    void Pot(float x, float y, float z, float high, string look) => HulkLandingKit.Crock(g, V(x, y, z), high, look);
    void Cask(float x, float y, float z, float high, float round, string look, string filled = null) => HulkShapes.Cask(g, V(x, y, z), high, round, false, 0f, look, filled);
    void Coil(float x, float y, float z, float round, int turns, float thick = 0.05f) => HulkShapes.Coil(g, V(x, y, z), round, turns, thick);

    void Round(string look, float x, float y, float z, float round, float thick, int sides = 12) => g.Tube(new[] { V(x, y, z), V(x, y + thick, z) }, _ => round, sides, (_, _) => look);

    void Wheel(string look, float x, float y, float z, float round, float thick) =>
        g.Tube(Enumerable.Range(0, 17).Select(i => V(x + round * Mathf.Cos(HulkShapes.Round * i / 16f), y + round * Mathf.Sin(HulkShapes.Round * i / 16f), z)).ToArray(), _ => thick, 5, (_, _) => look, null, false);

    void Cushion(string look, float x, float y, float z, float w, float h, float d, int n = 1) =>
        g.Sheet(8, 6, (i, j) =>
        {
            float u = 2f * i / 8f - 1f, v = 2f * j / 6f - 1f, high = Mathf.Pow((1f - Mathf.Pow(Mathf.Abs(u), 6f)) * (1f - Mathf.Pow(Mathf.Abs(v), 6f)), 0.4f);
            return V(x + u * w * 0.5f, y + h * high * (0.9f + 0.1f * Mathf.Sin(3f * u + n) * Mathf.Cos(2f * v + n)), z + v * d * 0.5f);
        }, (_, _) => look, false, false);

    public void Hang(float drop, float size, float glow)
    {
        var head = at;
        Off();
        HulkShapes.Lantern(r, g, head, drop, size);
        g.shown = GrownShown.Whole;
        if (glow > 0f) r.Glow(SolidShape.Dome, Lamp, head - Vector3.up * (drop + size), Vector3.one * glow, Quaternion.identity);
    }

    void Glow(float x, float y, float z, float size) => r.Glow(SolidShape.Dome, CityLooks.Ember, at + turn * V(x, y, z), Vector3.one * size, Quaternion.identity);

    void Candle(float x, float y, float z)
    {
        Round(Iron, x, y, z, 0.06f, 0.015f, 8);
        Pole(Linen, V(x, y + 0.01f, z), V(x, y + 0.12f, z), 0.045f);
        g.Tube(new[] { V(x, y + 0.12f, z), V(x, y + 0.15f, z), V(x, y + 0.19f, z) }, t => 0.014f * (1f - t), 5, (_, _) => Lamp);
    }

    public void Shelf(float x, float y, float wide, int rows, int n, string look = OldPlank)
    {
        for (int k = 0; k < rows; k++)
        {
            float up = y + 0.38f * k;
            Bit(look, x, up, 0.13f, wide, 0.03f, 0.24f);
            Pole(Plank, V(x - wide * 0.5f, up + 0.09f, 0.24f), V(x + wide * 0.5f, up + 0.09f, 0.24f), 0.025f);
            for (float at = -wide * 0.5f + 0.13f; at < wide * 0.5f - 0.1f;)
            {
                n++;
                float u = U(n, k), step = 0.17f + 0.1f * U(n, k + 9);
                if (u < 0.5f) Pot(x + at, up + 0.015f, 0.12f, 0.13f + 0.13f * U(n, 3), pots[n % 4]);
                else if (u < 0.65f) for (int b = 0; b < 4; b++) Bit(b % 2 == 0 ? Brown : CityLooks.Madder, x + at + 0.042f * b, up + 0.115f, 0.12f, 0.036f, 0.2f - 0.02f * (b % 3), 0.15f, 0f, 0f, b == 3 ? -9f : 0f);
                else if (u < 0.82f) for (int b = 0; b < 3; b++) Round(b % 2 == 0 ? Bleached : Fresh, x + at + 0.05f, up + 0.02f + 0.035f * b, 0.12f, 0.085f - 0.008f * b, 0.028f, 9);
                at += step;
            }
        }
        foreach (float s in new[] { -0.5f, 0.5f }) Bit(look, x + s * wide, y + 0.19f * (rows - 1) + 0.08f, 0.13f, 0.035f, 0.38f * (rows - 1) + 0.3f, 0.24f);
    }

    public void Pegs(float x, float y, float wide, int count, int n)
    {
        Bit(OldPlank, x, y, 0.02f, wide, 0.1f, 0.04f);
        for (int k = 0; k < count; k++)
        {
            float p = x - wide * 0.5f + wide * (k + 0.5f) / count;
            Pole(Fresh, V(p, y, 0.03f), V(p, y + 0.03f, 0.12f), 0.03f);
            if (U(n + k, 1) < 0.75f)
            {
                string look = bedding[(n + k) % bedding.Length];
                float long_ = 0.55f + 0.5f * U(n + k, 2);
                g.Tube(new[] { V(p, y, 0.09f), V(p, y - 0.12f, 0.1f), V(p, y - long_ * 0.6f, 0.11f), V(p, y - long_, 0.12f) }, t => 0.05f + 0.13f * Mathf.Sqrt(t), 7, (_, _) => look, (a, _) => 0.75f + 0.25f * Mathf.Abs(Mathf.Cos(2f * a)));
            }
            else Coil(p, y - 0.3f, 0.12f, 0.1f, 2, 0.03f);
        }
    }

    public void Chest(float x, float z, int n)
    {
        string look = (n % 3) switch { 0 => CityLooks.Slate, 1 => Brown, _ => OldPlank };
        Bit(look, x, 0.21f, z, 0.88f, 0.4f, 0.46f);
        Bit(OldPlank, x, 0.44f, z, 0.94f, 0.06f, 0.52f);
        foreach (float s in new[] { -0.3f, 0.3f }) Bit(Iron, x + s, 0.24f, z, 0.05f, 0.44f, 0.49f);
        foreach (float s in new[] { -0.47f, 0.47f }) HulkShapes.Line(g, V(x + s, 0.3f, z - 0.1f), V(x + s, 0.3f, z + 0.1f), 0.1f, 0.03f, 4);
    }

    public void Stool(float x, float z, int n)
    {
        if (n % 3 == 0) Cask(x, 0f, z, 0.42f, 0.18f, Brown);
        else
        {
            Round(n % 3 == 1 ? Plank : Fresh, x, 0.41f, z, 0.19f, 0.04f, 10);
            for (int k = 0; k < 3; k++) Pole(OldPlank, V(x + 0.09f * Mathf.Cos(2.1f * k), 0.42f, z + 0.09f * Mathf.Sin(2.1f * k)), V(x + 0.17f * Mathf.Cos(2.1f * k), 0f, z + 0.17f * Mathf.Sin(2.1f * k)), 0.045f, 0.035f, 5);
        }
    }

    public void Bench(float x, float z, float wide, float yaw = 0f)
    {
        var q = Q(0f, yaw, 0f);
        HulkShapes.Slab(g, Plank, V(x, 0.43f, z), V(wide, 0.05f, 0.3f), q);
        foreach (float s in new[] { -0.4f, 0.4f }) HulkShapes.Slab(g, OldPlank, V(x, 0.2f, z) + q * V(s * wide, 0f, 0f), V(0.06f, 0.42f, 0.26f), q);
    }

    void Laid(float x, float y, float z, float wide, float deep, int n)
    {
        Candle(x, y, z);
        for (int k = 0; k < 3; k++)
        {
            float a = 2.2f * k + n;
            float px = x + wide * 0.32f * Mathf.Cos(a), pz = z + deep * 0.3f * Mathf.Sin(a);
            if (U(n, k) < 0.6f) Round(k % 2 == 0 ? Fresh : Smoked, px, y, pz, 0.1f, 0.035f, 10);
            else Pot(px, y, pz, 0.12f, pots[(n + k) % 4]);
        }
        if (n % 2 == 0) Pot(x + wide * 0.16f, y, z - 0.08f, 0.26f, Cob);
        else g.Tube(new[] { V(x - 0.24f, y + 0.05f, z + 0.1f), V(x - 0.12f, y + 0.07f, z + 0.11f), V(x + 0.02f, y + 0.05f, z + 0.1f) }, t => 0.035f + 0.05f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => Cob);
    }

    public void Table(string kind, int n, float ceiling)
    {
        switch (kind)
        {
            case "hung":
                Bit(Plank, 0f, 0.74f, 0.62f, 1.5f, 0.05f, 0.74f);
                foreach (float z in new[] { 0.27f, 0.97f }) Bit(OldPlank, 0f, 0.78f, z, 1.54f, 0.07f, 0.035f);
                foreach (float x in new[] { -0.68f, 0.68f }) foreach (float z in new[] { 0.32f, 0.92f }) Tied(V(x, 0.76f, z), V(x * 0.94f, ceiling - 0.05f, 0.62f + (z - 0.62f) * 0.7f), 0.04f);
                Laid(0f, 0.77f, 0.62f, 1.4f, 0.7f, n);
                Bench(0f, 0.17f, 1.5f);
                Stool(-0.45f, 1.18f, n);
                Stool(0.5f, 1.22f, n + 1);
                break;
            case "capstan":
                g.Tube(new[] { V(0f, 0f, 0.75f), V(0f, 0.1f, 0.75f), V(0f, 0.4f, 0.75f), V(0f, 0.7f, 0.75f) }, t => 0.3f - 0.1f * Mathf.Sin(Mathf.PI * t), 12, (i, _) => i % 2 == 0 ? OldPlank : Brown);
                Round(Plank, 0f, 0.71f, 0.75f, 0.62f, 0.05f, 16);
                Laid(0f, 0.76f, 0.75f, 1f, 1f, n);
                for (int k = 0; k < 4; k++) Stool(0.86f * Mathf.Cos(0.6f + 1.57f * k), 0.75f + 0.62f * Mathf.Sin(0.6f + 1.57f * k), n + k);
                break;
            case "hatch":
                foreach (float x in new[] { -0.48f, 0.48f }) Cask(x, 0f, 0.6f, 0.66f, 0.26f, Brown);
                for (int k = 0; k < 6; k++) Bit(k == n % 6 ? Fresh : OldPlank, -0.68f + 0.27f * k, 0.69f, 0.6f, 0.262f, 0.05f, 0.82f);
                Laid(0f, 0.72f, 0.6f, 1.5f, 0.7f, n);
                Stool(-0.5f, 1.2f, n);
                Stool(0.35f, 1.24f, n + 2);
                Stool(1.08f, 0.6f, n + 1);
                break;
            case "flap":
                Bit(Fresh, 0f, 0.74f, 0.34f, 1f, 0.04f, 0.6f);
                foreach (float x in new[] { -0.4f, 0.4f }) Pole(OldPlank, V(x, 0.3f, 0.03f), V(x, 0.72f, 0.5f), 0.05f);
                Laid(0f, 0.77f, 0.34f, 0.9f, 0.5f, n);
                Stool(-0.35f, 0.9f, n);
                Stool(0.72f, 0.45f, n + 1);
                break;
            case "cask":
                Cask(0f, 0f, 0.42f, 0.62f, 0.27f, Brown);
                Round(Plank, 0f, 0.63f, 0.42f, 0.36f, 0.04f);
                Laid(0f, 0.67f, 0.42f, 0.55f, 0.5f, n);
                Stool(-0.62f, 0.45f, n);
                break;
            default:
                Bit(Plank, 0f, 0.74f, 0.85f, 2.3f, 0.06f, 0.7f);
                foreach (float x in new[] { -0.9f, 0.9f }) foreach (float s in new[] { -0.24f, 0.24f }) Pole(OldPlank, V(x, 0f, 0.85f + s), V(x, 0.72f, 0.85f - s), 0.07f);
                Laid(-0.55f, 0.77f, 0.85f, 1f, 0.6f, n);
                Laid(0.6f, 0.77f, 0.85f, 1f, 0.6f, n + 1);
                Bench(0f, 0.3f, 2.2f);
                Bench(0f, 1.4f, 2.2f);
                break;
        }
    }

    public void Bed(string kind, int n, float ceiling)
    {
        string blanket = bedding[n % 5], other = bedding[(n + 2) % 5];
        void Laid(float x, float y, float z, float long_, float deep)
        {
            Cushion(Linen, x, y, z, long_, 0.12f, deep, n);
            Cushion(blanket, x + long_ * 0.14f, y + 0.05f, z, long_ * 0.72f, 0.13f, deep + 0.03f, n + 1);
            Cushion(OldSail, x - long_ * 0.38f, y + 0.09f, z, 0.34f, 0.13f, deep * 0.7f, n + 2);
        }
        switch (kind)
        {
            case "box":
                Bit(OldPlank, 0f, 0.2f, 0.45f, 2.1f, 0.4f, 0.88f);
                foreach (float x in new[] { -0.5f, 0.5f })
                {
                    Bit(Plank, x, 0.2f, 0.9f, 0.86f, 0.28f, 0.03f);
                    Bit(Iron, x, 0.22f, 0.92f, 0.14f, 0.025f, 0.03f);
                }
                Laid(0f, 0.41f, 0.44f, 1.96f, 0.78f);
                foreach (float x in new[] { -1.03f, 1.03f }) Bit(Plank, x, ceiling * 0.45f, 0.45f, 0.05f, ceiling * 0.9f, 0.9f);
                Bit(OldPlank, 0f, ceiling * 0.86f, 0.88f, 2.1f, 0.26f, 0.05f);
                Bit(Plank, 0f, 0.5f, 0.89f, 2.02f, 0.14f, 0.04f);
                for (int k = 0; k < 6; k++) g.Tube(new[] { V(0.98f - 0.09f * k, 0.56f, 0.93f), V(0.98f - 0.1f * k, 1.2f, 0.92f), V(0.98f - 0.1f * k, ceiling * 0.86f, 0.9f) }, t => 0.07f - 0.02f * t, 6, (_, _) => other);
                break;
            case "two":
                foreach (float y in new[] { 0.3f, 1.25f })
                {
                    Bit(OldPlank, 0f, y, 0.42f, 2f, 0.08f, 0.8f);
                    Bit(Plank, 0f, y + 0.12f, 0.82f, 2f, 0.2f, 0.04f);
                    Laid(0f, y + 0.04f, 0.42f, 1.9f, 0.7f);
                    (blanket, other) = (other, blanket);
                }
                foreach (float x in new[] { -1.02f, 1.02f }) foreach (float z in new[] { 0.06f, 0.82f }) Bit(OldPlank, x, 0.9f, z, 0.08f, 1.8f, 0.08f);
                for (int k = 0; k < 4; k++) Pole(Fresh, V(0.62f, 0.3f + 0.27f * k, 0.88f), V(0.98f, 0.3f + 0.27f * k, 0.88f), 0.04f);
                break;
            case "grand":
                Bit(Brown, 0f, 0.24f, 0.75f, 2.1f, 0.44f, 1.42f);
                Laid(0f, 0.46f, 0.75f, 2f, 1.3f);
                foreach (float x in new[] { -1.04f, 1.04f }) foreach (float z in new[] { 0.06f, 1.44f }) Pole(Fresh, V(x, 0f, z), V(x, ceiling - 0.1f, z), 0.1f, 0.07f, 8);
                foreach (float x in new[] { -1f, 0.78f })
                    for (int k = 0; k < 3; k++) g.Tube(new[] { V(x + 0.1f * k, 0.25f, 1.46f), V(x + 0.1f * k, 1.1f, 1.47f), V(x + 0.09f * k, ceiling - 0.16f, 1.45f) }, t => 0.075f - 0.025f * t, 6, (_, _) => blanket);
                foreach (float z in new[] { 0.06f, 1.45f }) Bit(Fresh, 0f, ceiling - 0.14f, z, 2.2f, 0.1f, 0.06f);
                break;
            case "cot":
                foreach (float x in new[] { -0.85f, 0.85f })
                {
                    Pole(OldPlank, V(x, 0f, 0.1f), V(x, 0.62f, 0.72f), 0.06f);
                    Pole(OldPlank, V(x, 0f, 0.72f), V(x, 0.62f, 0.1f), 0.06f);
                }
                foreach (float z in new[] { 0.12f, 0.7f }) Pole(Plank, V(-0.95f, 0.5f, z), V(0.95f, 0.5f, z), 0.06f);
                Laid(0f, 0.42f, 0.41f, 1.75f, 0.56f);
                break;
            case "floor":
                Cushion(OldSail, 0f, 0.01f, 0.48f, 1.95f, 0.17f, 0.86f, n);
                Laid(0f, 0.1f, 0.48f, 1.8f, 0.74f);
                break;
            default:
                Hammocks(int.Parse(kind), n, ceiling);
                break;
        }
    }

    public void Hammocks(int count, int n, float ceiling)
    {
        for (int k = 0; k < count; k++)
        {
            float z = 0.45f + 0.72f * k, up = Mathf.Min(1.75f, ceiling - 0.25f), low = 0.75f + 0.12f * (k % 2);
            string look = k % 2 == 0 ? OldSail : TanSail;
            Vector3 P(int i, int j)
            {
                float u = i / 10f, v = 2f * j / 4f - 1f, sag = 4f * u * (1f - u);
                return V(Mathf.Lerp(-0.95f, 0.95f, u), Mathf.Lerp(up - 0.25f, low, Mathf.Pow(sag, 0.8f)) + 0.3f * v * v * sag, z + 0.36f * v * Mathf.Sqrt(sag));
            }
            HulkShapes.Spread(g, 10, 4, P, look, Vector3.up);
            if (U(n, k) < 0.7f) Cushion(bedding[(n + k) % 5], 0.12f, low + 0.03f, z, 0.95f, 0.14f, 0.42f, n + k);
            foreach (float s in new[] { -1f, 1f }) Tied(V(0.95f * s, up - 0.25f, z), V(1.15f * s, up + 0.12f, z), 0.03f);
        }
        foreach (float s in new[] { -1.15f, 1.15f }) Pole(OldPlank, V(s, 0f, 0.1f + 0.36f * count), V(s, ceiling, 0.1f + 0.36f * count), 0.11f, 0.1f);
        if (count > 1) foreach (float s in new[] { -1.15f, 1.15f }) Pole(OldPlank, V(s, Mathf.Min(1.87f, ceiling - 0.13f), 0.3f), V(s, Mathf.Min(1.87f, ceiling - 0.13f), 0.72f * count), 0.09f);
    }

    public void Cradle(float x, float z)
    {
        var boat = new HullForm { length = 0.95f, beam = 0.44f, side = 0.26f, draw = 0.09f, bowRise = 0.14f, sternRise = 0.08f, rake = 0.12f, bluff = 0.4f, stem = at + turn * V(x + 0.47f, 0.55f, z), fore = turn * Vector3.right, abeam = turn * Vector3.forward, number = 5 };
        HulkShapes.Strakes(g, boat, 0f, 0.95f, _ => -0.09f, boat.Rail, 3, (j, _) => j == 2 ? Bleached : CityLooks.OchreBoard, null, 0.16f, false);
        HulkShapes.Strakes(g, boat, 0f, 0.95f, _ => -0.05f, boat.Rail, 1, (_, _) => Fresh, null, 0.16f, false, 0.02f);
        Cushion(Linen, x, 0.62f, z, 0.72f, 0.14f, 0.32f);
        Cushion(Woad, x - 0.08f, 0.66f, z, 0.46f, 0.13f, 0.34f, 3);
        foreach (float s in new[] { -0.4f, 0.4f }) foreach (float a in new[] { -0.14f, 0.14f }) Tied(V(x + s, 0.8f, z + a), V(x + s * 0.8f, 2.15f, z), 0.025f);
    }

    public void Hearth(string kind, int n, float ceiling)
    {
        switch (kind)
        {
            case "brick":
                for (int k = 0; k < 4; k++)
                    for (int j = 0; j < 5; j++)
                        if (!(k < 3 && j is 1 or 2 && k > 0)) Bit(U(n + k, j) < 0.4f ? Smoked : CityLooks.Rubble, -0.52f + 0.26f * j, 0.1f + 0.2f * k, 0.42f, 0.25f, 0.19f, 0.74f);
                Bit(Smoked, 0f, 0.4f, 0.24f, 1.3f, 0.78f, 0.36f);
                Bit(Iron, 0f, 0.83f, 0.42f, 1.36f, 0.06f, 0.8f);
                g.Tube(new[] { V(-0.14f, 0.24f, 0.55f), V(-0.13f, 0.34f, 0.56f), V(-0.12f, 0.46f, 0.55f) }, t => 0.17f * (1f - 0.7f * t), 7, (_, _) => CityLooks.Ember);
                Pole(OldPlank, V(-0.34f, 0.24f, 0.62f), V(0.04f, 0.27f, 0.7f), 0.07f);
                Pole(Iron, V(0.4f, 0.84f, 0.3f), V(0.4f, ceiling + 0.02f, 0.3f), 0.17f, 0.16f, 8);
                g.Tube(new[] { V(-0.25f, 0.86f, 0.42f), V(-0.25f, 0.95f, 0.42f), V(-0.25f, 1.12f, 0.42f) }, t => 0.2f + 0.05f * Mathf.Sin(Mathf.PI * t), 10, (_, _) => Iron);
                Round(Smoked, 0.12f, 0.86f, 0.55f, 0.12f, 0.05f);
                Pole(Iron, V(-0.64f, 1.35f, 0.05f), V(0.64f, 1.35f, 0.05f), 0.03f);
                for (int k = 0; k < 4; k++) Pole(k % 2 == 0 ? Iron : Fresh, V(-0.5f + 0.2f * k, 1.35f, 0.08f), V(-0.5f + 0.2f * k, 1.08f, 0.08f), 0.02f, 0.07f, 5);
                Glow(-0.12f, 0.5f, 1f, 0.26f);
                break;
            case "iron":
                Bit(CityLooks.Rubble, 0f, 0.04f, 0.5f, 1.05f, 0.08f, 0.9f);
                g.Tube(new[] { V(0f, 0.2f, 0.45f), V(0f, 0.3f, 0.45f), V(0f, 0.62f, 0.45f), V(0f, 0.9f, 0.45f), V(0f, 0.96f, 0.45f) }, t => 0.27f + 0.05f * Mathf.Sin(Mathf.PI * t), 12, (_, _) => Iron);
                for (int k = 0; k < 3; k++) Pole(Iron, V(0.2f * Mathf.Cos(2.1f * k), 0.24f, 0.45f + 0.2f * Mathf.Sin(2.1f * k)), V(0.28f * Mathf.Cos(2.1f * k), 0.06f, 0.45f + 0.28f * Mathf.Sin(2.1f * k)), 0.06f);
                for (int k = 0; k < 3; k++) Bit(CityLooks.Ember, 0f, 0.42f + 0.09f * k, 0.765f, 0.26f, 0.045f, 0.02f);
                g.Tube(new[] { V(0f, 0.95f, 0.4f), V(0f, 1.5f, 0.4f), V(0f, 1.75f, 0.25f), V(0f, ceiling + 0.02f, 0.25f) }, _ => 0.085f, 8, (_, _) => Iron);
                g.Tube(new[] { V(0.02f, 0.97f, 0.5f), V(0.02f, 1.1f, 0.5f), V(0.02f, 1.17f, 0.5f) }, t => 0.13f - 0.06f * t, 9, (_, _) => Smoked);
                for (int k = 0; k < 7; k++) Pole(k % 3 == 0 ? Fresh : OldPlank, V(0.75f + 0.12f * (k % 4) - 0.05f * (k / 4), 0.07f + 0.12f * (k / 4), 0.1f), V(0.75f + 0.12f * (k % 4) - 0.05f * (k / 4), 0.07f + 0.12f * (k / 4), 0.62f), 0.11f);
                Glow(0f, 0.55f, 1.05f, 0.24f);
                break;
            default:
                Bit(OldTar, 0f, 0.14f, 0.45f, 1.05f, 0.28f, 0.82f);
                Bit(CityLooks.EarthFloor, 0f, 0.285f, 0.45f, 0.95f, 0.02f, 0.72f);
                for (int k = 0; k < 7; k++) Bit(CityLooks.Rubble, 0.27f * Mathf.Cos(0.9f * k), 0.33f, 0.45f + 0.22f * Mathf.Sin(0.9f * k), 0.17f, 0.1f, 0.13f, 40f * k);
                g.Tube(new[] { V(0f, 0.3f, 0.45f), V(0.02f, 0.4f, 0.45f), V(0f, 0.55f, 0.45f) }, t => 0.14f * (1f - 0.8f * t), 7, (_, _) => CityLooks.Ember);
                foreach (float x in new[] { -0.45f, 0.45f }) Pole(OldPlank, V(x, 0.2f, 0.45f), V(x * 0.9f, 1.3f, 0.45f), 0.05f);
                Pole(Iron, V(-0.48f, 1.28f, 0.45f), V(0.48f, 1.28f, 0.45f), 0.04f);
                Tied(V(0f, 1.28f, 0.45f), V(0f, 0.86f, 0.45f));
                g.Tube(new[] { V(0f, 0.6f, 0.45f), V(0f, 0.68f, 0.45f), V(0f, 0.86f, 0.45f) }, t => 0.13f + 0.05f * Mathf.Sin(Mathf.PI * t), 9, (_, _) => Iron);
                Glow(0f, 0.6f, 0.95f, 0.24f);
                break;
        }
    }

    public void Rug(float x, float z, float wide, float deep, int n)
    {
        int rows = 7;
        for (int k = 0; k < rows; k++) Bit(k % 2 == 0 ? OldSail : bedding[(n + k / 2) % 5], x, 0.012f, z - deep * 0.5f + deep * (k + 0.5f) / rows, wide, 0.012f, deep / rows);
    }

    void WorkTop(float wide, string look = Plank, float deep = 0.62f)
    {
        Bit(look, 0f, 0.82f, deep * 0.5f + 0.04f, wide, 0.07f, deep);
        foreach (float x in new[] { -wide * 0.45f, wide * 0.45f }) foreach (float z in new[] { 0.12f, deep }) Bit(OldPlank, x, 0.4f, z, 0.09f, 0.8f, 0.09f);
        Bit(OldPlank, 0f, 0.22f, deep * 0.5f, wide * 0.9f, 0.04f, deep * 0.8f);
    }

    void Tools(float x, float y, float wide, int count)
    {
        Bit(OldPlank, x, y, 0.02f, wide, 0.09f, 0.04f);
        for (int k = 0; k < count; k++)
        {
            float p = x - wide * 0.5f + wide * (k + 0.5f) / count, long_ = 0.22f + 0.12f * U(k, count);
            Pole(Fresh, V(p, y + 0.04f, 0.07f), V(p, y - long_ * 0.6f, 0.07f), 0.035f);
            if (k % 3 == 0) Bit(Iron, p, y - long_ * 0.75f, 0.07f, 0.13f, 0.07f, 0.04f);
            else if (k % 3 == 1) Bit(Iron, p, y - long_ * 0.85f, 0.07f, 0.05f, 0.17f, 0.012f);
            else Pole(Iron, V(p, y - long_ * 0.5f, 0.07f), V(p, y - long_, 0.07f), 0.02f, 0.01f);
        }
    }

    void Chips(float x, float z, int n)
    {
        for (int k = 0; k < 14; k++) Bit(k % 3 == 0 ? Plank : Fresh, x + 1.1f * (U(n, k) - 0.5f), 0.02f, z + 0.6f * (U(n, k + 20) - 0.5f), 0.1f, 0.012f, 0.035f, 180f * U(n, k + 40));
    }

    public void Bell(float x, float y, float z, float size) =>
        g.Tube(new[] { V(x, y, z), V(x, y - size * 0.25f, z), V(x, y - size * 0.75f, z), V(x, y - size, z) }, t => size * (t < 0.1f ? 0.12f : 0.3f + 0.28f * t * t), 12, (_, _) => Gilt);

    void Oar(Vector3 a, Vector3 b, string look)
    {
        Pole(look, a, b, 0.06f, 0.05f);
        HulkShapes.Slab(g, look, b + (b - a).normalized * 0.28f, V(0.15f, 0.6f, 0.025f), Quaternion.LookRotation(Vector3.forward, (b - a).normalized));
    }

    void Chart(float x, float y, float z, float wide, float deep, bool wall)
    {
        void Mark(string look, float u, float v, float w, float d, float yaw = 0f)
        {
            if (wall) Bit(look, x + u * wide, y + v * deep, z + 0.012f, w, d, 0.006f, 0f, 0f, yaw);
            else Bit(look, x + u * wide, y + 0.012f, z + v * deep, w, 0.006f, d, yaw);
        }
        if (wall) Bit(Linen, x, y, z, wide, deep, 0.014f);
        else Bit(Linen, x, y, z, wide, 0.014f, deep);
        for (int k = 0; k < 9; k++) Mark(k % 3 == 0 ? Brown : CityLooks.Slate, -0.32f + 0.21f * (k % 4) + 0.04f * (k / 4), -0.28f + 0.26f * (k / 4), 0.07f + 0.05f * U(3, k), 0.05f + 0.04f * U(4, k), 30f * k);
        Mark(HulkShapes.Red, 0.1f, 0.06f, 0.07f, 0.1f);
        for (int k = 0; k < 3; k++) Mark(Brown, 0f, -0.36f + 0.36f * k, wide * 0.9f, 0.008f);
    }

    public void Counter(float wide)
    {
        Bit(Plank, 0f, 0.95f, 0.95f, wide, 0.06f, 0.52f);
        for (int k = 0; k < (int)(wide / 0.28f); k++) Bit(k % 4 == 1 ? Fresh : OldPlank, -wide * 0.5f + 0.14f + 0.28f * k, 0.46f, 1.12f, 0.27f, 0.92f, 0.05f);
        Bit(Iron, wide * 0.3f, 1.12f, 0.95f, 0.03f, 0.28f, 0.03f);
        Bit(Gilt, wide * 0.3f, 1.25f, 0.95f, 0.42f, 0.025f, 0.03f);
        foreach (float s in new[] { -0.19f, 0.19f }) Round(Gilt, wide * 0.3f + s, 1.05f, 0.95f, 0.09f, 0.02f, 9);
        Candle(-wide * 0.35f, 0.98f, 0.95f);
    }

    public void HighSeat()
    {
        Bit(Brown, 0f, 0.12f, 0.45f, 1.5f, 0.2f, 0.9f);
        Bit(Brown, 0f, 0.56f, 0.4f, 0.9f, 0.09f, 0.6f);
        Bit(Brown, 0f, 1.05f, 0.08f, 0.94f, 1.5f, 0.07f);
        Bit(Gilt, 0f, 1.82f, 0.08f, 1.02f, 0.06f, 0.1f);
        foreach (float s in new[] { -0.45f, 0.45f })
        {
            Bit(Brown, s, 0.62f, 0.4f, 0.08f, 0.62f, 0.62f);
            Pole(Gilt, V(s, 1.8f, 0.08f), V(s, 1.98f, 0.08f), 0.08f, 0.03f);
        }
        Cushion(HulkShapes.Red, 0f, 0.6f, 0.42f, 0.78f, 0.12f, 0.52f);
        g.Tube(Enumerable.Range(0, 33).Select(i => HulkShapes.Round * i / 32f).Select(a => V(0.3f * Mathf.Sin(a), 1.4f + 0.16f * Mathf.Sin(2f * a), 0.13f + 0.02f * Mathf.Cos(3f * a))).ToArray(), _ => 0.03f, 6, (_, _) => HulkShapes.Rope, null, false);
    }

    public void Tar()
    {
        for (int k = 0; k < 9; k++) Cask(-1f + 0.5f * (k % 5) + (k > 4 ? 0.25f : 0f), k > 4 ? 0.62f : 0f, 0.38f, 0.62f, 0.24f, k % 3 == 0 ? OldTar : Brown, k > 4 ? HulkShapes.Tar : null);
        Bit(OldPlank, 0f, 1.75f, 0.02f, 1.8f, 0.09f, 0.04f);
        for (int k = 0; k < 5; k++)
        {
            Pole(Fresh, V(-0.75f + 0.38f * k, 1.78f, 0.08f), V(-0.75f + 0.38f * k, 1.42f, 0.09f), 0.035f);
            Round(Iron, -0.75f + 0.38f * k, 1.34f, 0.1f, 0.075f, 0.08f, 8);
        }
        foreach (float x in new[] { 1.45f }) Pot(x, 0f, 0.5f, 0.5f, HulkShapes.Tar);
    }

    public void Trade(string trade, int n)
    {
        switch (trade)
        {
            case "inn":
                Counter(2.4f);
                foreach (float x in new[] { -0.75f, 0f, 0.75f })
                {
                    HulkShapes.Cask(g, V(x, 0.35f, 0.38f), 0.7f, 0.32f, true, 90f, Brown);
                    Pole(Fresh, V(x, 0.55f, 0.72f), V(x, 0.55f, 0.82f), 0.04f);
                }
                Bit(OldPlank, 0f, 0.3f, 0.35f, 2.3f, 0.1f, 0.6f);
                Shelf(0f, 1.35f, 2.2f, 2, n);
                for (int k = 0; k < 4; k++) Pot(-0.6f + 0.18f * k, 0.98f, 0.9f, 0.15f, Smoked);
                break;
            case "reeve":
                WorkTop(1.7f);
                Chart(0f, 0.87f, 0.4f, 0.8f, 0.5f, false);
                Bit(OldPlank, 0f, 1.6f, 0.03f, 1.9f, 0.85f, 0.03f);
                for (int k = 0; k < 28; k++) Bit(k == 11 ? HulkShapes.Red : k % 4 == 0 ? Fresh : Brown, -0.8f + 0.25f * (k % 7), 1.32f + 0.19f * (k / 7), 0.06f, 0.07f, 0.15f, 0.03f);
                for (int k = 0; k < 8; k++) Pole(Fresh, V(0.65f + 0.03f * (k % 3), 0.86f + 0.025f * (k / 3), 0.2f), V(0.6f + 0.03f * (k % 3), 0.86f + 0.025f * (k / 3), 0.6f), 0.02f);
                Candle(-0.6f, 0.86f, 0.3f);
                break;
            case "lamps":
                WorkTop(1.9f);
                for (int k = 0; k < 4; k++)
                {
                    float x = -0.72f + 0.42f * k;
                    g.Tube(new[] { V(x, 0.87f, 0.34f), V(x, 0.99f, 0.34f), V(x, 1.15f, 0.34f) }, t => 0.09f + 0.02f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => k == 2 ? Linen : Lamp);
                    foreach (float y in new[] { 0.86f, 1.15f }) Round(Iron, x, y, 0.34f, 0.11f, 0.025f, 8);
                }
                Pole(OldPlank, V(-0.95f, 1.75f, 0.15f), V(0.95f, 1.75f, 0.15f), 0.05f);
                for (int k = 0; k < 5; k++)
                {
                    float x = -0.8f + 0.4f * k;
                    Tied(V(x, 1.75f, 0.15f), V(x, 1.6f, 0.15f));
                    g.Tube(new[] { V(x, 1.6f, 0.15f), V(x, 1.57f, 0.15f), V(x, 1.34f, 0.15f), V(x, 1.32f, 0.15f) }, t => t < 0.1f ? 0.03f : 0.085f, 8, (_, j) => j == 1 && k % 2 == 0 ? OldSail : Iron);
                }
                for (int k = 0; k < 3; k++) Pot(-0.6f + 0.45f * k, 0.24f, 0.32f, 0.42f, k == 1 ? Brown : Cob);
                break;
            case "oars":
                foreach (float x in new[] { -0.7f, 0.7f })
                {
                    foreach (float z in new[] { 0.35f, 0.75f }) Pole(OldPlank, V(x, 0f, z), V(x, 0.72f, 0.55f), 0.07f);
                    Bit(OldPlank, x, 0.72f, 0.55f, 0.09f, 0.08f, 0.4f);
                }
                Oar(V(-1.25f, 0.8f, 0.55f), V(0.75f, 0.8f, 0.55f), Fresh);
                for (int k = 0; k < 6; k++) Oar(V(-1.05f + 0.21f * k, 0.02f, 0.3f), V(-1.02f + 0.21f * k, 1.45f, 0.08f), k % 3 == 0 ? Fresh : k % 3 == 1 ? Plank : Bleached);
                Tools(0.75f, 1.6f, 0.8f, 5);
                Chips(0f, 0.8f, n);
                break;
            case "sails":
                WorkTop(1.9f, Fresh, 0.7f);
                for (int k = 0; k < 9; k++)
                {
                    int j = k;
                    HulkShapes.Spread(g, 3, 5, (a, b) => V(-0.85f + 0.19f * j + 0.063f * a, b < 3 ? 0.875f + 0.012f * Mathf.Sin(j + 2f * a) : 0.87f - 0.27f * (b - 2.7f), b < 3 ? 0.1f + 0.33f * b : 0.79f + 0.03f * Mathf.Sin(j)), j % 3 == 0 ? TanSail : j % 3 == 1 ? Canvas : OldSail, Vector3.up);
                }
                for (int k = 0; k < 5; k++) HulkShapes.Cask(g, V(-0.7f + 0.34f * (k % 4), 0.25f + 0.2f * (k / 4), 0.36f), 0.6f, 0.1f, true, 90f, k % 2 == 0 ? Canvas : TanSail);
                Tools(0.3f, 1.55f, 0.9f, 6);
                Coil(-0.72f, 0.87f, 0.25f, 0.1f, 2, 0.02f);
                break;
            case "finds":
                Wheel(OldPlank, -0.55f, 1.35f, 0.08f, 0.36f, 0.04f);
                for (int k = 0; k < 8; k++) Pole(Fresh, V(-0.55f, 1.35f, 0.08f), V(-0.55f + 0.5f * Mathf.Cos(0.785f * k), 1.35f + 0.5f * Mathf.Sin(0.785f * k), 0.08f), 0.04f, 0.03f);
                Shelf(0.6f, 1.05f, 1f, 2, n);
                Bell(0.1f, 1.95f, 0.2f, 0.26f);
                Chest(0.6f, 0.4f, n);
                Bit(Gilt, 0.6f, 0.52f, 0.4f, 0.3f, 0.09f, 0.2f, 15f);
                HulkLandingKit.Figurehead(g, V(-0.5f, 0.45f, 0.35f), V(0.2f, 0f, 1f).normalized, 0.4f, n, Woad, Bleached);
                Bit(OldPlank, -0.5f, 0.2f, 0.35f, 0.5f, 0.4f, 0.4f);
                break;
            case "chandler":
                Counter(2.2f);
                Shelf(0f, 0.95f, 2.2f, 3, n);
                for (int k = 0; k < 5; k++) Coil(-0.85f + 0.42f * k, 0.02f, 0.4f, 0.18f, 5, 0.045f);
                for (int k = 0; k < 6; k++)
                {
                    float x = -1f + 0.4f * k;
                    Tied(V(x, 2.1f, 0.75f), V(x, 1.9f, 0.75f));
                    if (k % 3 == 0) HulkShapes.Fender(g, V(x, 1.78f, 0.75f), Vector3.forward, 0.11f, 0.03f, k);
                    else if (k % 3 == 1) Pot(x, 1.62f, 0.75f, 0.28f, Iron);
                    else Bit(OldPlank, x, 1.8f, 0.75f, 0.14f, 0.2f, 0.1f);
                }
                break;
            case "ferry":
                for (int k = 0; k < 4; k++) Oar(V(-1f + 0.17f * k, 0.02f, 0.3f), V(-0.97f + 0.17f * k, 1.45f, 0.08f), k % 2 == 0 ? Bleached : Fresh);
                WorkTop(1.1f);
                Bit(Brown, 0.05f, 0.95f, 0.35f, 0.34f, 0.2f, 0.24f);
                for (int k = 0; k < 6; k++) Round(Gilt, 0.32f + 0.06f * (k % 3), 0.86f + 0.012f * (k / 3), 0.3f, 0.024f, 0.01f, 7);
                Pegs(0.3f, 1.65f, 1.3f, 4, n);
                for (int k = 0; k < 3; k++) HulkShapes.Fender(g, V(0.85f, 0.2f, 0.3f + 0.12f * k), V(0f, 0.1f, 1f).normalized, 0.16f, 0.045f, k);
                break;
            case "carver":
                Bit(OldPlank, -0.35f, 0.22f, 0.6f, 0.7f, 0.44f, 0.6f);
                HulkLandingKit.Figurehead(g, V(-0.35f, 0.46f, 0.6f), V(0.3f, 0f, 1f).normalized, 0.78f, 11, Fresh, Fresh);
                Tools(0.75f, 1.6f, 0.9f, 7);
                WorkTop(0.7f);
                for (int k = 0; k < 3; k++) HulkLandingKit.Figurehead(g, V(0.7f + 0.3f * k, 0.86f, 0.3f), Vector3.forward, 0.2f, k, k == 1 ? Woad : Fresh, Fresh);
                Chips(-0.3f, 1.05f, n);
                break;
            case "pumps":
                foreach (float x in new[] { -0.8f, -0.25f }) HulkLandingKit.Pump(g, V(x, 0f, 0.55f), 90f * (x < -0.5f ? 0f : 1f));
                WorkTop(1f);
                for (int k = 0; k < 4; k++) Round(k % 2 == 0 ? Brown : Iron, 0.05f + 0.22f * k, 0.86f, 0.35f, 0.09f, 0.05f, 10);
                Tools(0.6f, 1.6f, 1f, 6);
                for (int k = 0; k < 4; k++) Pole(Fresh, V(0.8f + 0.09f * k, 0.02f, 0.45f), V(0.82f + 0.09f * k, 1.4f, 0.08f), 0.08f);
                break;
            case "lashings":
                Bit(OldPlank, 0f, 1.7f, 0.02f, 2.2f, 0.1f, 0.04f);
                for (int k = 0; k < 7; k++)
                {
                    float x = -0.95f + 0.32f * k;
                    for (int j = 0; j < 3; j++) g.Tube(Enumerable.Range(0, 11).Select(i => V(x + 0.09f * Mathf.Sin(0.628f * i) + 0.02f * j, 1.4f + 0.3f * Mathf.Cos(0.628f * i), 0.08f + 0.03f * j)).ToArray(), _ => 0.018f, 5, (_, _) => (k + j) % 3 == 0 ? CityLooks.OldRope : HulkShapes.Rope, null, false);
                }
                foreach (var (x, z, c) in new[] { (-0.75f, 0.5f, 6), (0.05f, 0.45f, 4), (0.8f, 0.5f, 7) }) Coil(x, 0.02f, z, 0.32f, c, 0.075f);
                for (int k = 0; k < 3; k++)
                {
                    Pole(Fresh, V(-0.35f + 0.13f * k, 0.03f, 0.75f), V(-0.28f + 0.13f * k, 0.65f, 0.1f), 0.05f);
                    Bit(OldPlank, -0.28f + 0.13f * k, 0.66f, 0.1f, 0.1f, 0.12f, 0.2f);
                }
                break;
            case "nets":
                Pole(OldPlank, V(-1.1f, 1.95f, 0.25f), V(1.1f, 1.95f, 0.25f), 0.07f);
                HulkShapes.Net(g, V(-1.05f, 1.92f, 0.25f), V(0.95f, 1.92f, 0.25f), V(0.8f, 0.5f, 0.45f), V(-0.8f, 0.4f, 0.5f), 0.16f, 0.17f);
                HulkShapes.NetHeap(g, V(-0.3f, 0.02f, 0.75f), 0.7f, 0.42f, 0.4f, n, CityLooks.Net);
                Stool(0.85f, 0.8f, 1);
                for (int k = 0; k < 6; k++) Pole(Fresh, V(0.7f + 0.03f * k, 0.46f, 0.7f), V(0.72f + 0.03f * k, 0.47f, 0.92f), 0.02f);
                break;
            case "cooper":
                Cask(-0.75f, 0f, 0.5f, 0.85f, 0.34f, Fresh);
                for (int k = 0; k < 9; k++) Bit(k % 3 == 0 ? Plank : Fresh, 0.05f + 0.28f * Mathf.Cos(0.62f * k), 0.42f, 0.55f + 0.28f * Mathf.Sin(0.62f * k), 0.14f, 0.84f, 0.03f, 90f - 35.5f * k);
                foreach (var (x, y, w) in new[] { (-0.7f, 1.55f, 0.3f), (-0.1f, 1.6f, 0.26f), (0.42f, 1.56f, 0.2f) })
                    for (int k = 0; k < 2; k++) Wheel(k == 0 ? Iron : Fresh, x, y, 0.06f + 0.03f * k, w - 0.04f * k, 0.016f);
                for (int k = 0; k < 8; k++) Bit(k % 2 == 0 ? Fresh : Plank, 0.75f + 0.05f * k, 0.5f, 0.12f + 0.02f * (k % 3), 0.035f, 0.98f, 0.12f, 0f, -8f);
                Tools(0.9f, 1.72f, 0.7f, 5);
                Chips(0.1f, 0.95f, n);
                break;
            case "bells":
                Bit(OldPlank, 0f, 1.92f, 0.3f, 2.2f, 0.1f, 0.1f);
                for (int k = 0; k < 6; k++)
                {
                    float size = 0.44f - 0.055f * k, x = -0.85f + 0.37f * k;
                    Tied(V(x, 1.88f, 0.3f), V(x, 1.78f, 0.3f), 0.035f);
                    Bell(x, 1.78f, 0.3f, size);
                    Tied(V(x, 1.78f - size, 0.3f), V(x, 1.05f, 0.34f), 0.02f);
                }
                Bench(0f, 0.55f, 1.6f);
                Bit(Fresh, 0.5f, 0.47f, 0.55f, 0.3f, 0.02f, 0.2f, 12f);
                break;
            case "pilot":
                WorkTop(1.8f, Fresh, 0.75f);
                Chart(0f, 0.87f, 0.42f, 1.1f, 0.6f, false);
                Chart(-0.3f, 1.55f, 0.03f, 1.05f, 0.7f, true);
                Pole(Gilt, V(0.55f, 0.89f, 0.5f), V(0.85f, 0.9f, 0.3f), 0.05f, 0.08f, 8);
                Round(Brown, -0.68f, 0.86f, 0.45f, 0.13f, 0.07f, 12);
                Round(Linen, -0.68f, 0.93f, 0.45f, 0.11f, 0.008f, 12);
                Bit(HulkShapes.Red, -0.68f, 0.945f, 0.45f, 0.02f, 0.008f, 0.17f, 25f);
                for (int k = 0; k < 6; k++) Pole(k % 2 == 0 ? Linen : OldSail, V(0.62f + 0.09f * (k % 3), 0.29f + 0.08f * (k / 3), 0.15f), V(0.62f + 0.09f * (k % 3), 0.29f + 0.08f * (k / 3), 0.7f), 0.07f);
                Candle(0.35f, 0.86f, 0.2f);
                Stool(0f, 1.05f, 1);
                break;
            case "salvage":
                Counter(2f);
                HulkLandingKit.Anchor(g, V(-0.85f, 0.1f, 0.35f), Q(0f, 0f, 12f), 1.4f);
                for (int k = 0; k < 12; k++) Bit(k % 4 == 0 ? Gilt : Iron, 0.15f + 0.7f * U(n, k), 0.06f + 0.03f * k, 0.4f + 0.3f * (U(n, k + 30) - 0.5f), 0.3f, 0.06f, 0.1f, 180f * U(n, k + 60), 20f * U(n, k + 7));
                Shelf(0.4f, 1.3f, 1.2f, 2, n);
                Bell(-0.25f, 2.1f, 0.35f, 0.32f);
                break;
            case "blocks":
                WorkTop(1.8f);
                for (int k = 0; k < 9; k++)
                {
                    float x = -0.8f + 0.2f * k, size = 0.7f + 0.5f * U(n, k), y = k % 2 == 0 ? 0.855f + 0.09f * size : 1.45f + 0.09f * size, z = k % 2 == 0 ? 0.35f : 0.13f;
                    g.Tube(new[] { V(x, y - 0.09f * size, z), V(x, y, z), V(x, y + 0.09f * size, z) }, t => size * (0.05f + 0.03f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => k % 3 == 0 ? Fresh : k % 3 == 1 ? Brown : Plank);
                    Wheel(HulkShapes.Rope, x, y, z, 0.09f * size, 0.012f);
                }
                Bit(OldPlank, 0f, 1.42f, 0.13f, 1.8f, 0.03f, 0.22f);
                Tools(0f, 1.95f, 1.2f, 7);
                Chips(0f, 0.9f, n);
                break;
            case "crew":
                Pegs(0f, 1.7f, 2f, 7, n);
                Bench(0f, 0.3f, 2f);
                for (int k = 0; k < 4; k++) g.Tube(new[] { V(-0.7f + 0.4f * k, 0.01f, 0.62f), V(-0.7f + 0.4f * k, 0.2f, 0.6f), V(-0.7f + 0.4f * k, 0.36f, 0.6f) }, t => 0.085f - 0.015f * t, 7, (_, _) => k % 2 == 0 ? OldTar : Brown);
                Bit(Fresh, 0f, 2.05f, 0.03f, 1.5f, 0.22f, 0.03f);
                for (int k = 0; k < 12; k++) Bit(k % 3 == 2 ? HulkShapes.Red : Brown, -0.65f + 0.115f * k, 2.05f, 0.05f, 0.02f, 0.14f, 0.01f, 0f, 0f, k % 5 == 4 ? 50f : 0f);
                break;
            case "ropes":
                Counter(2.2f);
                for (int k = 0; k < 10; k++)
                {
                    float x = -0.9f + 0.45f * (k % 5), y = 0.55f + 0.62f * (k / 5);
                    HulkShapes.Cask(g, V(x, y, 0.3f), 0.42f, 0.07f, true, 90f, Fresh);
                    for (int j = 0; j < 4; j++) HulkShapes.Fender(g, V(x, y + 0.07f, 0.16f + 0.09f * j), Vector3.forward, 0.14f + 0.02f * (k % 3), 0.04f, k + j);
                }
                foreach (float y in new[] { 0.5f, 1.12f }) Bit(OldPlank, 0f, y - 0.03f, 0.3f, 2.3f, 0.05f, 0.5f);
                break;
            case "knots":
                Bit(Brown, 0f, 1.45f, 0.03f, 2f, 1.05f, 0.04f);
                for (int k = 0; k < 15; k++)
                {
                    float x = -0.8f + 0.4f * (k % 5), y = 1.12f + 0.33f * (k / 5);
                    int loops = 2 + k % 3;
                    g.Tube(Enumerable.Range(0, 25).Select(i => HulkShapes.Round * i / 24f).Select(a => V(x + 0.11f * Mathf.Sin(a) * Mathf.Cos(loops * a * 0.5f), y + 0.1f * Mathf.Cos(a) * (0.6f + 0.4f * Mathf.Sin(loops * a)), 0.075f + 0.02f * Mathf.Sin(3f * a))).ToArray(), _ => 0.017f, 5, (_, _) => k % 4 == 0 ? Linen : k % 4 == 1 ? CityLooks.OldRope : HulkShapes.Rope, null, false);
                }
                Bit(Brown, 0f, 0.4f, 0.5f, 0.6f, 0.1f, 0.55f);
                Bit(Brown, 0f, 0.62f, 0.24f, 0.62f, 1.1f, 0.06f);
                foreach (float s in new[] { -0.3f, 0.3f })
                {
                    Bit(Brown, s, 0.63f, 0.5f, 0.07f, 0.06f, 0.55f);
                    foreach (float z in new[] { 0.28f, 0.74f }) Bit(Brown, s, 0.32f, z, 0.07f, 0.62f, 0.07f);
                }
                Cushion(CityLooks.Madder, 0f, 0.45f, 0.5f, 0.52f, 0.1f, 0.48f);
                break;
            case "broker":
                WorkTop(1.6f, Brown, 0.75f);
                for (int k = 0; k < 7; k++) Bit(k % 3 == 0 ? CityLooks.Madder : k % 3 == 1 ? Brown : Woad, -0.6f + 0.02f * (k % 2), 0.89f + 0.055f * k, 0.35f, 0.34f, 0.05f, 0.25f, 6f * (k % 3));
                Bit(Linen, 0.05f, 0.87f, 0.45f, 0.42f, 0.02f, 0.3f, 5f);
                for (int k = 0; k < 9; k++) Round(Gilt, 0.48f + 0.07f * (k % 3), 0.86f + 0.014f * (k / 3), 0.42f, 0.03f, 0.012f, 8);
                Bit(Iron, 0.95f, 0.35f, 0.4f, 0.5f, 0.7f, 0.5f);
                foreach (float y in new[] { 0.15f, 0.55f }) Bit(Gilt, 0.95f, y, 0.4f, 0.52f, 0.04f, 0.52f);
                Shelf(-0.1f, 1.45f, 1.6f, 1, n, Brown);
                Candle(0.65f, 0.86f, 0.2f);
                Stool(0f, 1.1f, 2);
                break;
            case "captain":
                WorkTop(1.3f, Brown);
                var ship = new HullForm { length = 0.8f, beam = 0.21f, side = 0.13f, draw = 0.05f, bowRise = 0.05f, sternRise = 0.05f, rake = 0.08f, bluff = 0.4f, stem = at + turn * V(0.4f, 0.98f, 0.35f), fore = turn * Vector3.right, abeam = turn * Vector3.forward, number = 9 };
                HulkShapes.Strakes(g, ship, 0f, 0.8f, _ => -0.05f, ship.Rail, 3, (j, _) => j == 1 ? Bleached : Brown, null, 0.13f, false);
                foreach (float x in new[] { -0.3f, 0f, 0.24f })
                {
                    Pole(Fresh, V(x, 1f, 0.35f), V(x, 1.62f - 0.1f * Mathf.Abs(x), 0.35f), 0.018f, 0.01f, 5);
                    for (int k = 0; k < 3; k++) HulkShapes.Spread(g, 3, 2, (i, j) => V(x + 0.05f * Mathf.Sin(1.57f * j) + 0.01f, 1.55f - 0.16f * k - 0.065f * j - 0.1f * Mathf.Abs(x), 0.35f + (0.1f + 0.02f * k) * (i / 1.5f - 1f)), Linen, Vector3.up + Vector3.right);
                }
                foreach (float x in new[] { -0.25f, 0.25f }) Bit(Brown, x, 0.9f, 0.35f, 0.04f, 0.1f, 0.2f);
                Chart(0f, 1.85f, 0.03f, 0.8f, 0.28f, true);
                Bit(Brown, 1f, 0.42f, 0.5f, 0.62f, 0.12f, 0.6f);
                Bit(Brown, 1f, 0.75f, 0.2f, 0.62f, 0.9f, 0.08f, 0f, -8f);
                foreach (float s in new[] { -0.3f, 0.3f }) Bit(Brown, 1f + s, 0.5f, 0.5f, 0.07f, 0.5f, 0.6f);
                Cushion(Woad, 1f, 0.47f, 0.52f, 0.5f, 0.13f, 0.5f);
                break;
            case "fish":
                Counter(2f);
                HulkLandingKit.FishRack(g, V(-1f, 0f, 0.35f), V(1f, 0f, 0.35f), 1.85f, n);
                foreach (float x in new[] { -0.65f, 0.65f }) Cask(x, 0f, 0.4f, 0.55f, 0.34f, OldPlank, Linen);
                for (int k = 0; k < 4; k++) g.Tube(new[] { V(-0.6f + 0.24f * k, 1f, 0.78f), V(-0.58f + 0.24f * k, 1.02f, 0.92f), V(-0.56f + 0.24f * k, 1f, 1.12f) }, t => 0.05f * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * t)), 7, (_, _) => k % 2 == 0 ? CityLooks.Slate : Linen);
                break;
            case "lanterns":
                WorkTop(1.8f);
                for (int k = 0; k < 3; k++)
                {
                    Bit(Fresh, -0.6f + 0.6f * k, 1.6f, 0.06f, 0.5f, 0.6f, 0.03f);
                    Bit(k == 1 ? Lamp : Canvas, -0.6f + 0.6f * k, 1.6f, 0.085f, 0.4f, 0.5f, 0.02f);
                }
                foreach (float x in new[] { -0.55f, 0f })
                {
                    foreach (float y in new[] { 0.87f, 1.15f }) Round(Iron, x, y, 0.35f, 0.13f, 0.02f, 8);
                    for (int k = 0; k < 4; k++) Pole(Iron, V(x + 0.11f * Mathf.Cos(1.57f * k), 0.87f, 0.35f + 0.11f * Mathf.Sin(1.57f * k)), V(x + 0.11f * Mathf.Cos(1.57f * k), 1.16f, 0.35f + 0.11f * Mathf.Sin(1.57f * k)), 0.018f);
                }
                Pot(0.5f, 0.86f, 0.35f, 0.22f, Smoked);
                for (int k = 0; k < 4; k++) Bit(Linen, 0.75f, 0.87f + 0.012f * k, 0.35f, 0.3f, 0.01f, 0.34f, 4f * k);
                break;
            case "hatches":
                for (int k = 0; k < 5; k++) Bit(k % 2 == 0 ? OldPlank : Fresh, -0.6f + 0.02f * k, 0.62f, 0.12f + 0.1f * k, 1f, 1.2f, 0.06f, 0f, -7f);
                foreach (float s in new[] { 0.35f, 0.7f }) Pole(Plank, V(s, 0f, 0.55f), V(s, 2f, 0.1f), 0.06f);
                for (int k = 0; k < 7; k++) Pole(Plank, V(0.33f, 0.25f + 0.26f * k, 0.49f - 0.058f * k), V(0.72f, 0.25f + 0.26f * k, 0.49f - 0.058f * k), 0.045f);
                Bit(Brown, 1.05f, 1.5f, 0.03f, 0.5f, 0.6f, 0.04f);
                for (int k = 0; k < 9; k++)
                {
                    float x = 0.9f + 0.15f * (k % 3), y = 1.68f - 0.18f * (k / 3);
                    Wheel(Iron, x, y, 0.07f, 0.025f, 0.007f);
                    Pole(Iron, V(x, y - 0.025f, 0.07f), V(x, y - 0.11f, 0.07f), 0.013f);
                }
                break;
            case "boys":
                for (int k = 0; k < 5; k++) Oar(V(-0.8f + 0.16f * k, 0.02f, 0.45f), V(-0.72f + 0.16f * k, 0.95f, 0.1f), k % 2 == 0 ? Fresh : Bleached);
                Coil(0.4f, 0.02f, 0.4f, 0.22f, 4, 0.05f);
                for (int k = 0; k < 3; k++) Bit(Fresh, 0.75f, 0.03f, 0.35f + 0.18f * k, 0.14f, 0.05f, 0.07f, 30f * k);
                break;
            case "widow":
                Chest(-0.5f, 0.38f, 1);
                Round(OldPlank, 0.5f, 0.34f, 0.45f, 0.16f, 0.05f, 9);
                Wheel(Fresh, 0.42f, 0.7f, 0.45f, 0.3f, 0.02f);
                for (int k = 0; k < 6; k++) Pole(Fresh, V(0.42f, 0.7f, 0.45f), V(0.42f + 0.3f * Mathf.Cos(1.05f * k), 0.7f + 0.3f * Mathf.Sin(1.05f * k), 0.45f), 0.016f);
                for (int k = 0; k < 3; k++) Pole(OldPlank, V(0.5f, 0.36f, 0.45f), V(0.5f + 0.2f * Mathf.Cos(2.1f * k), 0f, 0.45f + 0.2f * Mathf.Sin(2.1f * k)), 0.04f);
                Cushion(Linen, -0.5f, 0.48f, 0.38f, 0.4f, 0.16f, 0.3f);
                break;
            case "eels":
                for (int k = 0; k < 4; k++) g.Tube(new[] { V(-0.8f + 0.02f * k, 0.12f + 0.2f * k, 0.3f), V(-0.4f, 0.13f + 0.2f * k, 0.34f), V(0.05f + 0.05f * k, 0.12f + 0.2f * k, 0.3f) }, t => 0.11f - 0.05f * t, 8, (i, _) => i % 2 == 0 ? CityLooks.OldThatch : Fresh);
                Cask(0.6f, 0f, 0.45f, 0.5f, 0.3f, OldPlank, OldTar);
                for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 6).Select(i => V(0.45f + 0.07f * k + 0.05f * Mathf.Sin(1.3f * i + k), 0.53f, 0.3f + 0.06f * i)).ToArray(), t => 0.02f * (1f - 0.7f * t), 5, (_, _) => OldTar);
                break;
            case "twins":
                foreach (float s in new[] { -0.6f, 0.6f })
                {
                    Chest(s, 0.38f, s < 0f ? 0 : 1);
                    Pot(s, 0.47f, 0.38f, 0.2f, s < 0f ? Cob : Smoked);
                }
                break;
            case "rags":
                foreach (var (x, w, look) in new[] { (-0.75f, 0.42f, Woad), (-0.05f, 0.5f, Linen), (0.65f, 0.4f, CityLooks.Madder) })
                    for (int k = 0; k < 5; k++) Cushion(k % 2 == 0 ? look : k == 1 ? OldSail : Cloth, x + 0.09f * Mathf.Sin(2f * k + x), 0.09f * k, 0.45f + 0.05f * Mathf.Cos(3f * k), w * (1.5f - 0.2f * k), 0.18f, w * (1.4f - 0.2f * k), k);
                break;
            case "oldpump":
                HulkLandingKit.Pump(g, V(-0.4f, 0f, 0.45f), 90f);
                Stool(0.4f, 0.6f, 1);
                for (int k = 0; k < 4; k++) Pole(Fresh, V(0.7f + 0.1f * k, 0.02f, 0.4f), V(0.7f + 0.1f * k, 1f, 0.12f), 0.05f);
                break;
            case "oakum":
                Bench(-0.2f, 0.5f, 1.4f);
                foreach (var (x, z, s) in new[] { (-0.75f, 0.95f, 0.34f), (0.75f, 0.5f, 0.45f) })
                    g.Sheet(12, 5, (i, j) => V(x + s * (1f - j / 5f) * Mathf.Cos(0.5236f * i) * (1f + 0.15f * Mathf.Sin(3f * i)), 0.02f + s * 0.9f * Mathf.Sqrt(j / 5f), z + s * (1f - j / 5f) * Mathf.Sin(0.5236f * i)), (i, _) => i % 3 == 0 ? CityLooks.OldRope : HulkShapes.Rope, true);
                for (int k = 0; k < 4; k++) Coil(-0.6f + 0.3f * k, 0.46f, 0.5f, 0.09f, 2, 0.03f);
                break;
            case "crabs":
                for (int k = 0; k < 5; k++) HulkLandingWorks.Pot(g, V(-0.65f + 0.62f * (k % 3), k < 3 ? 0f : 0.42f, 0.42f), 0.9f, 15f * k);
                Cask(0.95f, 0f, 0.4f, 0.45f, 0.24f, OldPlank, OldTar);
                break;
            default: throw new ArgumentException($"no trade {trade} in the hulk landing's rooms: one of {string.Join(", ", Trades)}");
        }
    }
}
