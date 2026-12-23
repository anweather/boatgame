using System;
using System.Collections.Generic;
using UnityEngine;

// What stands, lies and hangs in the white salt city's rooms, and where (docs/design/studies/city-from-ground/quarters/salt/kinds.md): its people live on the floor of cool rooms, on mats and cushions, sleep on string, keep food in salt and light the night through gypsum. A thing is made with its back to a wall and its face into the room; SaltRoom sets each in the first place along the walls its household wants it, never in a doorway, a leaf's swing or a stair's foot, and never where it would cut off the way to another. No blue but where sweet water is.
public sealed class SaltRoom
{
    const float Cell = 0.1f, Body = 0.2f;

    readonly KitRecipe r;
    readonly string home;
    public readonly float x0, z0, x1, z1, floor;
    readonly List<(float x0, float z0, float x1, float z1)> full = new(), clear = new();
    readonly List<Vector2> wanted = new();
    readonly Vector2 door;
    public readonly List<string> leftOut = new();

    public SaltRoom(KitRecipe r, string home, float x0, float z0, float x1, float z1, float floor, Vector2 door)
    {
        this.r = r;
        this.home = home;
        this.x0 = x0;
        this.z0 = z0;
        this.x1 = x1;
        this.z1 = z1;
        this.floor = floor;
        this.door = door;
    }

    public SaltRoom Keep(float ax, float az, float bx, float bz)
    {
        clear.Add((Mathf.Min(ax, bx), Mathf.Min(az, bz), Mathf.Max(ax, bx), Mathf.Max(az, bz)));
        return this;
    }

    public SaltRoom Filled(float ax, float az, float bx, float bz)
    {
        full.Add((Mathf.Min(ax, bx), Mathf.Min(az, bz), Mathf.Max(ax, bx), Mathf.Max(az, bz)));
        return this;
    }

    static bool Meet((float x0, float z0, float x1, float z1) a, (float x0, float z0, float x1, float z1) b) => a.x0 < b.x1 - 0.01f && b.x0 < a.x1 - 0.01f && a.z0 < b.z1 - 0.01f && b.z0 < a.z1 - 0.01f;

    bool Walked((float x0, float z0, float x1, float z1) more, Vector2 front)
    {
        int nx = Mathf.CeilToInt((x1 - x0) / Cell), nz = Mathf.CeilToInt((z1 - z0) / Cell);
        bool Free(int i, int j)
        {
            float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell;
            bool Hit((float x0, float z0, float x1, float z1) f) => x > f.x0 - Body && x < f.x1 + Body && z > f.z0 - Body && z < f.z1 + Body;
            if (Hit(more)) return false;
            foreach (var f in full)
                if (Hit(f)) return false;
            return true;
        }
        var seen = new bool[nx, nz];
        var todo = new Queue<(int, int)>();
        void Go(int i, int j)
        {
            if (i < 0 || j < 0 || i >= nx || j >= nz || seen[i, j] || !Free(i, j)) return;
            seen[i, j] = true;
            todo.Enqueue((i, j));
        }
        int di = Mathf.Clamp(Mathf.FloorToInt((door.x - x0) / Cell), 0, nx - 1), dj = Mathf.Clamp(Mathf.FloorToInt((door.y - z0) / Cell), 0, nz - 1);
        for (int a = -3; a <= 3; a++)
            for (int b = -3; b <= 3; b++) Go(di + a, dj + b);
        while (todo.Count > 0)
        {
            var (i, j) = todo.Dequeue();
            Go(i + 1, j);
            Go(i - 1, j);
            Go(i, j + 1);
            Go(i, j - 1);
        }
        bool Near(Vector2 p)
        {
            int pi = Mathf.FloorToInt((p.x - x0) / Cell), pj = Mathf.FloorToInt((p.y - z0) / Cell);
            for (int a = -3; a <= 3; a++)
                for (int b = -3; b <= 3; b++)
                    if (pi + a >= 0 && pj + b >= 0 && pi + a < nx && pj + b < nz && seen[pi + a, pj + b]) return true;
            return false;
        }
        if (!Near(front)) return false;
        foreach (var w in wanted)
            if (!Near(w)) return false;
        return true;
    }

    bool Try(string name, float wide, float deep, float x, float z, float turn, Action<KitRecipe> make, bool low)
    {
        bool across = Mathf.Abs(turn) % 180f < 1f;
        float hx = (across ? wide : deep) * 0.5f, hz = (across ? deep : wide) * 0.5f;
        var into = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
        Vector2 middle = new(x + into.x * deep * 0.5f, z + into.z * deep * 0.5f), front = new(x + into.x * (deep + 0.3f), z + into.z * (deep + 0.3f));
        var box = (middle.x - hx, middle.y - hz, middle.x + hx, middle.y + hz);
        if (box.Item1 < x0 - 0.02f || box.Item2 < z0 - 0.02f || box.Item3 > x1 + 0.02f || box.Item4 > z1 + 0.02f) return false;
        foreach (var f in full)
            if (Meet(f, box)) return false;
        foreach (var f in clear)
            if (Meet(f, box)) return false;
        if (!low && !Walked(box, front)) return false;
        if (!low)
        {
            full.Add(box);
            wanted.Add(front);
        }
        else clear.Add(box);
        SaltThings.Put(r, name, x, floor, z, turn, make);
        return true;
    }

    public SaltRoom Against(int wall, string name, float wide, float deep, Action<KitRecipe> make, float from = 0.5f, bool low = false)
    {
        for (int w = 0; w < 4; w++)
        {
            int side = (wall + w) % 4;
            bool across = side < 2;
            float lo = (across ? x0 : z0) + wide * 0.5f + 0.02f, hi = (across ? x1 : z1) - wide * 0.5f - 0.02f;
            if (hi < lo) continue;
            float start = Mathf.Lerp(lo, hi, from);
            for (float off = 0f; off <= hi - lo + 0.1f; off += 0.12f)
                foreach (float s in new[] { 1f, -1f })
                {
                    float u = start + s * off;
                    if (u < lo - 0.001f || u > hi + 0.001f) continue;
                    var (x, z, turn) = side switch { 0 => (u, z0, 0f), 1 => (u, z1, 180f), 2 => (x0, u, 90f), _ => (x1, u, -90f) };
                    if (Try(name, wide, deep, x, z, turn, make, low)) return this;
                }
        }
        leftOut.Add(name);
        if (!low) r.placed.Add("left out: " + name);
        return this;
    }

    public SaltRoom Middle(string name, float wide, float deep, Action<KitRecipe> make, float u = 0.5f, float v = 0.5f, float turn = 0f, bool low = false)
    {
        for (float off = 0f; off < 2.4f; off += 0.15f)
            for (int k = 0; k < 8; k++)
            {
                float a = k * 0.785398f, x = Mathf.Lerp(x0, x1, u) + Mathf.Cos(a) * off, z = Mathf.Lerp(z0, z1, v) + Mathf.Sin(a) * off - deep * 0.5f;
                if (Try(name, wide, deep, x, z, turn, make, low)) return this;
            }
        leftOut.Add(name);
        if (!low) r.placed.Add("left out: " + name);
        return this;
    }

    public SaltRoom Hung(int wall, string name, float along, float high, Action<KitRecipe> make)
    {
        var (x, z, turn) = wall switch { 0 => (Mathf.Lerp(x0, x1, along), z0, 0f), 1 => (Mathf.Lerp(x0, x1, along), z1, 180f), 2 => (x0, Mathf.Lerp(z0, z1, along), 90f), _ => (x1, Mathf.Lerp(z0, z1, along), -90f) };
        SaltThings.Put(r, name, x, floor + high, z, turn, make);
        return this;
    }

    public SaltRoom Lamp(float u, float v, float under)
    {
        SaltThings.Put(r, "hanging lantern", Mathf.Lerp(x0, x1, u), floor + under, Mathf.Lerp(z0, z1, v), 0f, k =>
        {
            SaltParts.Bar(k, CityLooks.Rope, new Vector3(0f, -0.62f, 0f), Vector3.zero, 0.02f);
            SaltParts.Lantern(k, new Vector3(0f, -0.88f, 0f), 0.3f, false);
        });
        return this;
    }
}

public static class SaltThings
{
    const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Old = SaltParts.Old, Rose = SaltParts.Rose, Glass = SaltParts.Glass;
    const string Linen = CityLooks.Linen;

    static Quaternion Id => Quaternion.identity;

    static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    public static void Put(KitRecipe r, string name, float x, float y, float z, float turn, Action<KitRecipe> make)
    {
        var k = new KitRecipe(SaltParts.Id, name, BuildingRole.Street, true, 0f, 0f, r.seed + r.placed.Count * 7);
        make(k);
        bool was = r.Within;
        r.Within = true;
        r.Place(k, x, z, turn, Mathf.Max(0f, y));
        r.Within = was;
    }

    static void Box(KitRecipe k, string look, float x0, float y0, float z0, float x1, float y1, float z1) => k.Box(look, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));

    public const float BedWide = 1.95f, BedDeep = 0.92f;

    public static Action<KitRecipe> StringBed(string cover, int sleeps = 1) => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        float deep = sleeps > 1 ? 1.35f : 0.88f;
        foreach (float x in new[] { -0.9f, 0.9f })
            foreach (float z in new[] { 0.08f, deep }) SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, 0.44f, z), 0.085f);
        foreach (float z in new[] { 0.08f, deep }) SaltParts.Bar(k, Palm, new Vector3(-0.95f, 0.38f, z), new Vector3(0.95f, 0.38f, z), 0.07f);
        foreach (float x in new[] { -0.9f, 0.9f }) SaltParts.Bar(k, Palm, new Vector3(x, 0.38f, 0.05f), new Vector3(x, 0.38f, deep + 0.03f), 0.07f);
        for (int i = 0; i < 7; i++) Box(k, CityLooks.Rope, -0.84f + i * 0.27f, 0.37f, 0.1f, -0.79f + i * 0.27f, 0.39f, deep);
        for (int i = 0; i < 4; i++) Box(k, CityLooks.Rope, -0.88f, 0.375f, 0.18f + i * 0.2f * deep, 0.88f, 0.395f, 0.22f + i * 0.2f * deep);
        Box(k, Linen, -0.35f, 0.4f, 0.1f, 0.88f, 0.45f, deep - 0.02f);
        Box(k, cover, -0.05f, 0.44f, 0.06f, 0.9f, 0.485f, deep + 0.02f);
        Box(k, cover == Deep ? Pink : Deep, 0.02f, 0.482f, 0.06f, 0.12f, 0.492f, deep + 0.02f);
        k.Add(SolidShape.Round, Linen, new Vector3(-0.68f, 0.47f, (deep + 0.08f) * 0.5f), new Vector3(0.2f, deep * 0.72f, 0.16f), Quaternion.Euler(90f, 0f, 0f));
        k.Rest(new Vector3(0f, 0.47f, deep * 0.5f), 90f, true, sleeps);
    };

    public static Action<KitRecipe> RolledBed(string cover) => k =>
    {
        k.Begin(KitPart.Panel, Bush);
        Box(k, Bush, -0.92f, 0f, 0.05f, 0.92f, 0.025f, 0.8f);
        Box(k, cover, -0.1f, 0.025f, 0.08f, 0.9f, 0.075f, 0.78f);
        k.Add(SolidShape.Round, Linen, new Vector3(-0.7f, 0.09f, 0.42f), new Vector3(0.17f, 0.5f, 0.14f), Quaternion.Euler(90f, 0f, 0f));
        k.Rest(new Vector3(0f, 0.09f, 0.42f), 90f, true);
    };

    public static Action<KitRecipe> Cradle() => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        foreach (float x in new[] { -0.5f, 0.5f })
        {
            SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.08f), new Vector3(x, 1f, 0.32f), 0.05f);
            SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.56f), new Vector3(x, 1f, 0.32f), 0.05f);
        }
        SaltParts.Bar(k, Palm, new Vector3(-0.56f, 0.98f, 0.32f), new Vector3(0.56f, 0.98f, 0.32f), 0.05f);
        foreach (float x in new[] { -0.36f, 0.36f }) SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, 0.98f, 0.32f), new Vector3(x * 0.95f, 0.5f, 0.32f), 0.02f);
        k.Add(SolidShape.Smooth, CityLooks.Plait, new Vector3(0f, 0.42f, 0.32f), new Vector3(0.36f, 0.82f, 0.26f), Quaternion.Euler(0f, 0f, 90f));
        Box(k, Pink, -0.3f, 0.5f, 0.2f, 0.22f, 0.57f, 0.44f);
    };

    public static Action<KitRecipe> Cushions(string a, string b, bool rug = true) => k =>
    {
        k.Begin(KitPart.Panel, Bush);
        if (rug)
        {
            Box(k, Bush, -1f, 0f, 0.02f, 1f, 0.02f, 0.98f);
            foreach (float z in new[] { 0.12f, 0.84f }) Box(k, Rose, -1f, 0.018f, z, 1f, 0.026f, z + 0.05f);
        }
        foreach (float x in new[] { -0.5f, 0.5f })
        {
            k.Add(SolidShape.Smooth, x < 0f ? a : b, new Vector3(x, 0.09f, 0.55f), new Vector3(0.66f, 0.13f, 0.58f), Id);
            k.Add(SolidShape.Smooth, x < 0f ? b : a, new Vector3(x * 0.96f, 0.3f, 0.16f), new Vector3(0.36f, 0.56f, 0.15f), Quaternion.Euler(-14f, 0f, 90f));
        }
        k.Rest(new Vector3(0f, 0.15f, 0.55f), 0f, RestPose.Floor, 2);
    };

    public static Action<KitRecipe> Tray(string bowl, int seed) => k =>
    {
        k.Begin(KitPart.Tub, Palm);
        foreach (float s in new[] { -1f, 1f }) SaltParts.Bar(k, Palm, new Vector3(-0.3f * s, 0f, 0.27f), new Vector3(0.3f * s, 0.27f, 0.72f), 0.04f);
        foreach (float s in new[] { -1f, 1f }) SaltParts.Bar(k, Palm, new Vector3(-0.3f * s, 0f, 0.72f), new Vector3(0.3f * s, 0.27f, 0.27f), 0.04f);
        k.Add(SolidShape.Smooth, CityLooks.Plait, new Vector3(0f, 0.29f, 0.5f), new Vector3(0.94f, 0.035f, 0.94f), Id);
        k.Add(SolidShape.Smooth, Palm, new Vector3(0f, 0.285f, 0.5f), new Vector3(1f, 0.05f, 1f), Id);
        k.Add(SolidShape.Smooth, bowl, new Vector3(0.04f, 0.345f, 0.5f), new Vector3(0.36f, 0.07f, 0.36f), Id);
        k.Add(SolidShape.Dome, CityLooks.Saffron, new Vector3(0.04f, 0.4f, 0.5f), new Vector3(0.3f, 0.05f, 0.3f), Id);
        for (int i = 0; i < 4; i++)
        {
            float a = 1.57f * i + 0.6f + U(seed, i, 8301);
            k.Add(SolidShape.Round, i % 2 == 0 ? Pillar : Glass, new Vector3(0.36f * Mathf.Cos(a), 0.35f, 0.5f + 0.36f * Mathf.Sin(a)), new Vector3(0.09f, i % 2 == 0 ? 0.05f : 0.11f, 0.09f), Id);
        }
        k.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(-0.22f, 0.34f, 0.72f), new Vector3(0.24f, 0.07f, 0.24f), Id);
    };

    public static Action<KitRecipe> Oven(int seed) => k =>
    {
        k.Begin(KitPart.Tub, Old);
        Box(k, Block, -0.62f, 0f, 0.02f, 0.62f, 0.26f, 1.05f);
        var g = new Grown(k) { shown = GrownShown.Whole };
        float[] y = { 0.26f, 0.45f, 0.9f, 1.25f, 1.4f }, w = { 0.44f, 0.48f, 0.42f, 0.28f, 0.25f };
        g.Sheet(14, 4, (i, j) => new Vector3(Mathf.Cos(0.44879895f * i) * w[j], y[j], 0.52f + Mathf.Sin(0.44879895f * i) * w[j]), (i, j) => j == 3 ? CityLooks.Soot : i % 5 == 2 ? Old : Rose, true);
        k.Add(SolidShape.Smooth, CityLooks.Opening, new Vector3(0f, 1.395f, 0.52f), new Vector3(0.46f, 0.02f, 0.46f), Id);
        Box(k, CityLooks.Opening, -0.15f, 0.27f, 0.95f, 0.15f, 0.55f, 1.0f);
        k.Add(SolidShape.Dome, CityLooks.Ember, new Vector3(0f, 0.32f, 1f), new Vector3(0.24f, 0.09f, 0.1f), Id);
        k.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, new Vector3(0f, 0.42f, 1.14f), new Vector3(0.2f, 0.2f, 0.2f), Id);
        Box(k, Palm, 0.4f, 0.26f, 0.66f, 0.6f, 0.3f, 1.02f);
        for (int i = 0; i < 3; i++) k.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(0.5f, 0.32f + 0.05f * i, 0.84f), new Vector3(0.25f, 0.05f, 0.25f), Id);
        for (int i = 0; i < 5; i++) SaltParts.Bar(k, Grey, new Vector3(-0.56f + 0.05f * i, 0.29f, 0.62f), new Vector3(-0.55f + 0.045f * i, 0.31f, 1.03f), 0.045f);
    };

    public static Action<KitRecipe> Crocks(int n, int seed) => k =>
    {
        k.Begin(KitPart.Tub, Pillar);
        for (int i = 0; i < n; i++)
        {
            float x = (i - (n - 1) * 0.5f) * 0.5f, high = 0.62f + 0.25f * U(seed, i, 8303), wide = 0.42f + 0.05f * U(seed, i, 8305);
            k.Add(SolidShape.Smooth, i % 3 == 1 ? Old : Pillar, new Vector3(x, high * 0.5f, 0.26f), new Vector3(wide, high, wide), Id);
            k.Add(SolidShape.Cone, Pillar, new Vector3(x, high + 0.07f, 0.26f), new Vector3(wide * 0.96f, 0.15f, wide * 0.96f), Id);
        }
    };

    public static Action<KitRecipe> WaterJar(int seed) => k =>
    {
        k.Begin(KitPart.Post, Palm);
        foreach (float x in new[] { -0.24f, 0.24f })
            foreach (float z in new[] { 0.06f, 0.5f }) SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, 0.42f, z), 0.05f);
        Box(k, Palm, -0.29f, 0.36f, 0.02f, 0.29f, 0.4f, 0.54f);
        SaltParts.Jar(k, new Vector3(0f, 0.4f, 0.28f), 0.56f, 0.72f, Rose, 12, SaltParts.Blue, true);
        k.Add(SolidShape.Round, Glass, new Vector3(0.2f, 0.46f, 0.46f), new Vector3(0.09f, 0.12f, 0.09f), Id);
        k.Add(SolidShape.Round, Pillar, new Vector3(0f, 0.05f, 0.28f), new Vector3(0.3f, 0.1f, 0.3f), Id);
    };

    public static Action<KitRecipe> Shelf(int seed, params string[] goods) => k =>
    {
        k.Begin(KitPart.Plank, Palm);
        for (int row = 0; row < 2; row++)
        {
            float y = row * 0.42f;
            Box(k, Palm, -0.6f, y, 0f, 0.6f, y + 0.035f, 0.24f);
            foreach (float x in new[] { -0.46f, 0.46f }) SaltParts.Bar(k, Grey, new Vector3(x, y - 0.18f, 0.02f), new Vector3(x, y, 0.2f), 0.035f);
            for (int i = 0; i < 5; i++)
            {
                if (U(seed, row * 7 + i, 8307) < 0.18f) continue;
                float x = -0.46f + 0.23f * i, high = 0.09f + 0.17f * U(seed, row * 7 + i, 8309), wide = 0.09f + 0.07f * U(seed, row * 7 + i, 8311);
                k.Add(i % 3 == 0 ? SolidShape.Smooth : SolidShape.Round, goods[(row * 2 + i) % goods.Length], new Vector3(x, y + 0.035f + high * 0.5f, 0.12f), new Vector3(wide, high, wide), Id);
            }
        }
    };

    public static Action<KitRecipe> Hanging(string ground, string mark, int seed, float wide = 1.1f, float high = 1.3f) => k =>
    {
        k.Begin(KitPart.Panel, ground);
        SaltParts.Bar(k, Palm, new Vector3(-wide * 0.56f, 0f, 0.05f), new Vector3(wide * 0.56f, 0f, 0.05f), 0.045f);
        Box(k, ground, -wide * 0.5f, -high, 0.02f, wide * 0.5f, 0f, 0.035f);
        int kind = (int)(U(seed, 1, 8313) * 3.99f);
        for (int i = 0; i < 4; i++)
        {
            float y = -high * (0.14f + 0.24f * i);
            if (kind == 0) Box(k, mark, -wide * 0.5f, y - 0.04f, 0.034f, wide * 0.5f, y + 0.04f, 0.042f);
            else if (kind == 1)
                for (int j = 0; j < 3; j++) k.Add(SolidShape.Box, mark, new Vector3((j - 1) * wide * 0.3f, y, 0.036f), new Vector3(0.14f, 0.14f, 0.012f), Quaternion.Euler(0f, 0f, 45f));
            else if (kind == 2) Box(k, mark, -wide * (0.42f - 0.1f * i), y - 0.05f, 0.034f, wide * (0.42f - 0.1f * i), y + 0.05f, 0.042f);
            else k.Add(SolidShape.Prism, mark, new Vector3(0f, y, 0.036f), new Vector3(wide * (0.3f + 0.16f * i), 0.16f, 0.012f), Id);
        }
    };

    public static Action<KitRecipe> Clothes(int seed, params string[] cloths) => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        SaltParts.Bar(k, Palm, new Vector3(-0.55f, 0f, 0.06f), new Vector3(0.55f, 0f, 0.06f), 0.05f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.4f + 0.27f * i, high = 0.7f + 0.4f * U(seed, i, 8315);
            if (i == 3)
            {
                k.Add(SolidShape.Cone, Frond, new Vector3(x, -0.12f, 0.1f), new Vector3(0.46f, 0.14f, 0.46f), Quaternion.Euler(80f, 0f, 0f));
                continue;
            }
            Box(k, cloths[i % cloths.Length], x - 0.11f, -high, 0.04f, x + 0.11f, 0.02f, 0.1f);
            Box(k, cloths[i % cloths.Length], x - 0.07f, -high - 0.02f, 0.07f, x + 0.03f, 0f, 0.13f);
        }
    };

    public static Action<KitRecipe> Chest(string look, string over) => k =>
    {
        k.Begin(KitPart.Tub, look);
        Box(k, look, -0.5f, 0.05f, 0.04f, 0.5f, 0.46f, 0.52f);
        Box(k, Grey, -0.53f, 0.46f, 0.02f, 0.53f, 0.52f, 0.55f);
        foreach (float x in new[] { -0.36f, 0.32f }) Box(k, CityLooks.Tarred, x, 0.04f, 0.515f, x + 0.05f, 0.525f, 0.545f);
        if (over != null) Box(k, over, -0.3f, 0.52f, 0.06f, 0.24f, 0.62f, 0.44f);
    };

    public static Action<KitRecipe> Rug(string ground, string edge, float wide, float deep) => k =>
    {
        k.Begin(KitPart.Panel, ground);
        Box(k, ground, -wide * 0.5f, 0f, 0f, wide * 0.5f, 0.014f, deep);
        foreach (float x in new[] { -wide * 0.5f + 0.1f, wide * 0.5f - 0.18f }) Box(k, edge, x, 0.013f, 0.1f, x + 0.08f, 0.019f, deep - 0.1f);
        foreach (float z in new[] { 0.1f, deep - 0.18f }) Box(k, edge, -wide * 0.5f + 0.1f, 0.013f, z, wide * 0.5f - 0.1f, 0.019f, z + 0.08f);
        for (int i = 0; i < 3; i++) k.Add(SolidShape.Box, edge, new Vector3((i - 1) * wide * 0.24f, 0.015f, deep * 0.5f), new Vector3(0.24f, 0.01f, 0.24f), Quaternion.Euler(0f, 45f, 0f));
    };

    public static Action<KitRecipe> Bench(float wide, string goods, int seed) => k =>
    {
        k.Begin(KitPart.Plank, Palm);
        foreach (float x in new[] { -wide * 0.42f, wide * 0.42f }) Box(k, Block, x - 0.1f, 0f, 0.1f, x + 0.1f, 0.74f, 0.52f);
        Box(k, Palm, -wide * 0.5f, 0.74f, 0.02f, wide * 0.5f, 0.8f, 0.62f);
        for (int i = 0; i < Mathf.RoundToInt(wide * 3f); i++)
        {
            float x = -wide * 0.42f + 0.32f * i, high = 0.06f + 0.16f * U(seed, i, 8317);
            if (x > wide * 0.42f) break;
            k.Add(i % 2 == 0 ? SolidShape.Round : SolidShape.Box, U(seed, i, 8319) < 0.6f ? goods : Grey, new Vector3(x, 0.8f + high * 0.5f, 0.2f + 0.24f * U(seed, i, 8321)), new Vector3(0.12f + 0.08f * U(seed, i, 8323), high, 0.12f), Quaternion.Euler(0f, 50f * U(seed, i, 8325), 0f));
        }
    };

    public static Action<KitRecipe> Trade(string trade, int seed) => k =>
    {
        void Upright(float x, float z, float high, float thick = 0.07f) => SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, high, z), thick);
        k.Begin(KitPart.Beam, Palm);
        switch (trade)
        {
            case "scales":
                Upright(0f, 0.42f, 1.85f, 0.1f);
                Box(k, Block, -0.24f, 0f, 0.2f, 0.24f, 0.18f, 0.64f);
                SaltParts.Bar(k, Palm, new Vector3(-0.78f, 1.72f, 0.42f), new Vector3(0.78f, 1.84f, 0.42f), 0.06f);
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = s * 0.72f, y = 1.78f + s * 0.055f;
                    foreach (float o in new[] { -0.15f, 0.15f }) SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, y, 0.42f), new Vector3(x + o, y - 0.85f, 0.42f), 0.015f);
                    k.Add(SolidShape.Smooth, CityLooks.OchreBoard, new Vector3(x, y - 0.88f, 0.42f), new Vector3(0.44f, 0.05f, 0.44f), Id);
                    if (s < 0f) SaltParts.Cone(k, new Vector3(x, y - 0.86f, 0.42f), 0.36f, 0.22f);
                    else for (int i = 0; i < 3; i++) Box(k, i == 1 ? Old : Pillar, x - 0.16f + 0.1f * i, y - 0.86f, 0.34f, x - 0.08f + 0.1f * i, y - 0.72f + 0.03f * i, 0.5f);
                }
                break;
            case "weights":
                for (int i = 0; i < 7; i++)
                {
                    float s = 0.12f + 0.055f * i, x = -0.95f + i * (0.13f + 0.026f * i);
                    Box(k, i % 2 == 0 ? Pillar : Old, x, 0f, 0.1f, x + s, s, 0.1f + s);
                    Box(k, Deep, x + s * 0.3f, s * 0.35f, 0.1f + s, x + s * 0.7f, s * 0.65f, 0.105f + s);
                }
                break;
            case "loom":
                foreach (float x in new[] { -0.75f, 0.75f })
                {
                    Upright(x, 0.1f, 1.75f, 0.09f);
                    Upright(x, 0.8f, 0.7f, 0.08f);
                    SaltParts.Bar(k, Palm, new Vector3(x, 0.62f, 0.05f), new Vector3(x, 0.62f, 0.85f), 0.07f);
                }
                foreach (var (y, z) in new[] { (1.65f, 0.12f), (0.64f, 0.8f) }) SaltParts.Bar(k, Grey, new Vector3(-0.82f, y, z), new Vector3(0.82f, y, z), 0.09f);
                for (int i = 0; i < 12; i++) SaltParts.Slat(k, i % 4 == 0 ? Rose : Linen, new Vector3(-0.6f + 0.109f * i, 1.62f, 0.13f), new Vector3(-0.6f + 0.109f * i, 0.67f, 0.78f), 0.05f, 0.012f, Vector3.back);
                SaltParts.Slat(k, Deep, new Vector3(0f, 1.0f, 0.565f), new Vector3(0f, 0.67f, 0.79f), 1.28f, 0.02f, Vector3.back);
                SaltParts.Slat(k, Pink, new Vector3(0f, 1.05f, 0.53f), new Vector3(0f, 0.96f, 0.6f), 1.28f, 0.03f, Vector3.back);
                SaltParts.Bar(k, Palm, new Vector3(-0.7f, 1.22f, 0.42f), new Vector3(0.7f, 1.22f, 0.42f), 0.045f);
                break;
            case "ropes":
                for (int i = 0; i < 5; i++)
                    for (int c = 0; c < 2 + i % 2; c++) k.Add(SolidShape.Smooth, c % 2 == 0 ? CityLooks.Rope : Frond, new Vector3(-0.8f + 0.4f * i, 0.07f + 0.13f * c, 0.34f), new Vector3(0.42f - 0.05f * c, 0.12f, 0.42f - 0.05f * c), Id);
                Upright(-0.95f, 0.1f, 1.5f);
                Upright(0.95f, 0.1f, 1.5f);
                for (int i = 0; i < 3; i++) SaltParts.Bar(k, CityLooks.Rope, new Vector3(-0.95f, 0.8f + 0.3f * i, 0.12f), new Vector3(0.95f, 0.86f + 0.27f * i, 0.12f), 0.035f);
                break;
            case "panes":
                for (int i = 0; i < 7; i++) k.Add(SolidShape.Box, i % 3 == 0 ? Glass : SaltParts.Gypsum, new Vector3(-0.75f + 0.12f * i, 0.42f, 0.16f + 0.03f * i), new Vector3(0.025f, 0.8f, 0.52f), Quaternion.Euler(0f, 0f, -8f));
                for (int i = 0; i < 3; i++) SaltParts.Lantern(k, new Vector3(0.3f + 0.3f * i, 0.2f, 0.4f - 0.1f * i), 0.32f, false);
                break;
            case "feathers":
                Upright(-0.7f, 0.1f, 1.3f);
                Upright(0.7f, 0.1f, 1.3f);
                SaltParts.Bar(k, Grey, new Vector3(-0.75f, 1.25f, 0.1f), new Vector3(0.75f, 1.25f, 0.1f), 0.05f);
                for (int i = 0; i < 11; i++) SaltParts.Slat(k, i % 3 == 0 ? Deep : Pink, new Vector3(-0.62f + 0.124f * i, 1.22f, 0.12f), new Vector3(-0.62f + 0.124f * i + 0.03f, 0.62f + 0.12f * U(seed, i, 8327), 0.16f), 0.07f, 0.01f, Vector3.back);
                SaltParts.Basket(k, new Vector3(0f, 0f, 0.42f), 0.6f, 0.36f, Pink, seed);
                break;
            case "crystals":
                for (int i = 0; i < 5; i++)
                {
                    float x = -0.8f + 0.4f * i, high = 0.4f + 0.12f * (i % 3);
                    k.Add(SolidShape.Smooth, Glass, new Vector3(x, high * 0.5f, 0.3f), new Vector3(0.32f, high, 0.32f), Id);
                    SaltParts.Bar(k, Palm, new Vector3(x - 0.2f, high + 0.02f, 0.3f), new Vector3(x + 0.2f, high + 0.02f, 0.3f), 0.03f);
                    SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, high + 0.45f, 0.3f), new Vector3(x, high, 0.3f), 0.012f);
                    for (int c = 0; c < 4; c++) k.Add(SolidShape.Box, c % 2 == 0 ? Pillar : Pink, new Vector3(x + 0.03f * (c - 1.5f), high + 0.14f + 0.08f * c, 0.3f + 0.02f * c), Vector3.one * (0.13f - 0.02f * c), Quaternion.Euler(35f * c, 45f + 30f * c, 20f));
                }
                break;
            case "yokes":
                for (int i = 0; i < 4; i++) SaltParts.Jar(k, new Vector3(-0.75f + 0.5f * i, 0f, 0.3f), 0.44f, 0.6f, i % 2 == 0 ? Rose : Old, 10, SaltParts.Blue);
                foreach (float x in new[] { -0.5f, 0.4f }) SaltParts.Bar(k, Palm, new Vector3(x, 0.05f, 0.62f), new Vector3(x + 0.2f, 1.6f, 0.06f), 0.06f);
                break;
            case "carvings":
                Box(k, Palm, -0.85f, 0.62f, 0.05f, 0.85f, 0.67f, 0.6f);
                foreach (float x in new[] { -0.7f, 0.7f }) Box(k, Block, x - 0.12f, 0f, 0.12f, x + 0.12f, 0.62f, 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.62f + 0.4f * i;
                    k.Add(SolidShape.Dome, Pillar, new Vector3(x, 0.77f, 0.32f), new Vector3(0.26f, 0.2f, 0.17f), Id);
                    SaltParts.Bar(k, Pillar, new Vector3(x + 0.09f, 0.8f, 0.32f), new Vector3(x + 0.16f, 0.98f, 0.32f), 0.05f);
                    k.Add(SolidShape.Round, i == 2 ? Pink : Pillar, new Vector3(x + 0.18f, 0.99f, 0.32f), new Vector3(0.09f, 0.08f, 0.08f), Id);
                }
                Box(k, Old, -0.3f, 0f, 0.1f, 0.25f, 0.5f, 0.5f);
                for (int i = 0; i < 9; i++) Box(k, Pillar, -0.8f + 0.19f * i, 0f, 0.65f + 0.06f * (i % 3), -0.74f + 0.19f * i, 0.04f, 0.7f + 0.06f * (i % 3));
                break;
            case "pan map":
                Box(k, Palm, -0.8f, 0.5f, 0.02f, 0.8f, 0.56f, 0.98f);
                foreach (float x in new[] { -0.65f, 0.65f }) Box(k, Block, x - 0.12f, 0f, 0.2f, x + 0.12f, 0.5f, 0.8f);
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        float x = -0.74f + 0.3f * i, z = 0.07f + 0.3f * j;
                        Box(k, SaltParts.Pans[(i * 2 + j) % 4], x, 0.56f, z, x + 0.26f, 0.575f, z + 0.26f);
                        Box(k, Pillar, x + 0.26f, 0.56f, z - 0.02f, x + 0.3f, 0.6f, z + 0.28f);
                    }
                Box(k, Pillar, -0.1f, 0.57f, 0.4f, 0.02f, 0.72f, 0.52f);
                break;
            case "brine clock":
                foreach (float x in new[] { -0.4f, 0.4f }) Upright(x, 0.2f, 1.35f);
                for (int i = 0; i < 3; i++)
                {
                    float y = 1.2f - 0.42f * i, z = 0.2f + 0.16f * i;
                    Box(k, Pillar, -0.34f, y, z - 0.17f, 0.34f, y + 0.1f, z + 0.17f);
                    Box(k, SaltParts.Pans[1 + i], -0.29f, y + 0.09f, z - 0.12f, 0.29f, y + 0.103f, z + 0.12f);
                    SaltParts.Bar(k, Palm, new Vector3(-0.44f, y - 0.03f, z), new Vector3(0.44f, y - 0.03f, z), 0.05f);
                }
                k.Add(SolidShape.Box, SaltParts.Gypsum, new Vector3(0.56f, 0.8f, 0.2f), new Vector3(0.2f, 0.95f, 0.03f), Id);
                for (int i = 0; i < 7; i++) Box(k, Deep, 0.5f, 0.42f + 0.12f * i, 0.18f, 0.62f, 0.435f + 0.12f * i, 0.222f);
                break;
            case "dates":
                for (int i = 0; i < 3; i++) SaltParts.Basket(k, new Vector3(-0.65f + 0.65f * i, 0f, 0.36f), 0.58f, 0.34f + 0.06f * i, CityLooks.DarkWood, seed + i);
                Upright(-0.95f, 0.08f, 1.9f);
                Upright(0.95f, 0.08f, 1.9f);
                SaltParts.Bar(k, Grey, new Vector3(-1f, 1.85f, 0.1f), new Vector3(1f, 1.85f, 0.1f), 0.06f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.7f + 0.46f * i;
                    SaltParts.Bar(k, CityLooks.OchreBoard, new Vector3(x, 1.84f, 0.14f), new Vector3(x + 0.04f, 1.45f, 0.18f), 0.03f);
                    k.Add(SolidShape.Cone, CityLooks.DarkWood, new Vector3(x + 0.04f, 1.34f, 0.18f), new Vector3(0.24f, 0.5f, 0.2f), Quaternion.Euler(180f, 0f, 0f));
                }
                break;
            case "barge":
                Box(k, Palm, -0.7f, 0.66f, 0.05f, 0.7f, 0.72f, 0.5f);
                foreach (float x in new[] { -0.55f, 0.55f }) Box(k, Block, x - 0.1f, 0f, 0.12f, x + 0.1f, 0.66f, 0.45f);
                for (int i = 0; i < 5; i++) Box(k, i == 2 ? Pink : Palm, -0.42f + 0.02f * i, 0.76f + 0.035f * i, 0.27f - 0.05f - 0.016f * i, 0.42f + 0.02f * i, 0.795f + 0.035f * i, 0.27f + 0.05f + 0.016f * i);
                SaltParts.Bar(k, Palm, new Vector3(0f, 0.8f, 0.27f), new Vector3(0.05f, 1.55f, 0.27f), 0.025f);
                k.Add(SolidShape.Prism, Linen, new Vector3(-0.12f, 1.24f, 0.27f), new Vector3(0.6f, 0.62f, 0.015f), Quaternion.Euler(0f, 0f, -14f));
                break;
            case "drums":
                foreach (var (x, w, h) in new[] { (-0.62f, 0.5f, 0.62f), (0.02f, 0.4f, 0.44f), (0.55f, 0.34f, 0.8f) })
                {
                    k.Add(SolidShape.Smooth, Palm, new Vector3(x, h * 0.5f, 0.32f), new Vector3(w, h, w), Id);
                    k.Add(SolidShape.Smooth, Linen, new Vector3(x, h + 0.01f, 0.32f), new Vector3(w * 0.96f, 0.03f, w * 0.96f), Id);
                    k.Add(SolidShape.Smooth, Deep, new Vector3(x, h * 0.72f, 0.32f), new Vector3(w * 1.03f, 0.07f, w * 1.03f), Id);
                }
                break;
            case "loaves":
                Box(k, Palm, -0.9f, 0.7f, 0.05f, 0.9f, 0.76f, 0.65f);
                foreach (float x in new[] { -0.7f, 0.7f }) Box(k, Block, x - 0.12f, 0f, 0.12f, x + 0.12f, 0.7f, 0.55f);
                for (int i = 0; i < 9; i++) SmallThings.Loaf(new Grown(k) { shown = GrownShown.Whole, within = k.Within }, new Vector3(-0.72f + 0.29f * (i % 5) + (i > 4 ? 0.14f : 0f), 0.76f + (i > 4 ? 0.09f : 0f), 0.2f + 0.26f * (i % 2)), new Vector3(0.27f, 0.12f, 0.24f), CityLooks.OchreBoard, 25f * i);
                SaltParts.Jar(k, new Vector3(-0.25f, 0f, 0.35f), 0.5f, 0.6f, Pillar);
                break;
            case "tiles":
                for (int i = 0; i < 6; i++)
                    for (int j = 0; j < 3; j++) Box(k, (i + j) % 3 == 0 ? Pillar : Rose, -0.78f + 0.27f * i, 0.01f, 0.1f + 0.27f * j, -0.55f + 0.27f * i, 0.04f, 0.33f + 0.27f * j);
                for (int i = 0; i < 5; i++) Box(k, Rose, 0.5f, 0.04f + 0.05f * i, 0.62f, 0.74f, 0.08f + 0.05f * i, 0.86f);
                break;
            case "rakes":
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.6f + 0.4f * i;
                    SaltParts.Bar(k, Grey, new Vector3(x, 0.05f, 0.42f), new Vector3(x + 0.08f, 2f, 0.05f), 0.045f);
                    Box(k, i % 2 == 0 ? Palm : Pillar, x - 0.2f, 0f, 0.38f, x + 0.2f, 0.13f, 0.44f);
                }
                break;
            case "shrimp":
                Upright(-0.8f, 0.1f, 1.25f);
                Upright(0.8f, 0.1f, 1.25f);
                for (int row = 0; row < 3; row++)
                {
                    float y = 0.4f + 0.38f * row;
                    Box(k, CityLooks.Plait, -0.84f, y, 0.02f, 0.84f, y + 0.025f, 0.52f);
                    Box(k, row == 1 ? Deep : Pink, -0.7f, y + 0.024f, 0.08f, 0.68f, y + 0.05f, 0.46f);
                }
                break;
            case "nets":
                Upright(-0.85f, 0.1f, 1.7f);
                Upright(0.85f, 0.1f, 1.7f);
                SaltParts.Bar(k, Grey, new Vector3(-0.9f, 1.65f, 0.1f), new Vector3(0.9f, 1.65f, 0.1f), 0.06f);
                for (int i = 0; i < 9; i++) SaltParts.Bar(k, CityLooks.Net, new Vector3(-0.8f + 0.2f * i, 1.63f, 0.12f), new Vector3(-0.72f + 0.18f * i, 0.5f + 0.2f * (i % 2), 0.2f), 0.02f);
                for (int i = 0; i < 4; i++) SaltParts.Bar(k, CityLooks.Net, new Vector3(-0.8f, 0.7f + 0.25f * i, 0.16f), new Vector3(0.8f, 0.78f + 0.23f * i, 0.16f), 0.018f);
                SaltParts.Basket(k, new Vector3(0.3f, 0f, 0.42f), 0.55f, 0.35f, CityLooks.Net, seed);
                break;
            case "stilts":
                foreach (float x in new[] { -0.4f, -0.16f, 0.2f, 0.4f })
                {
                    SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.4f), new Vector3(x, 1.7f, 0.06f), 0.05f);
                    Box(k, Deep, x - 0.05f, 0.42f, 0.28f, x + 0.05f, 0.5f, 0.5f);
                }
                break;
            case "vats":
                foreach (var (x, full) in new[] { (-0.62f, Deep), (0.02f, Pink), (0.64f, Rose) })
                {
                    k.Add(SolidShape.Smooth, Old, new Vector3(x, 0.3f, 0.36f), new Vector3(0.58f, 0.6f, 0.58f), Id);
                    k.Add(SolidShape.Smooth, full, new Vector3(x, 0.602f, 0.36f), new Vector3(0.48f, 0.02f, 0.48f), Id);
                }
                SaltParts.Bar(k, Palm, new Vector3(-0.5f, 0.5f, 0.3f), new Vector3(-0.2f, 1.4f, 0.12f), 0.05f);
                break;
            default: throw new ArgumentException($"no such trade: {trade}");
        }
    };
}
