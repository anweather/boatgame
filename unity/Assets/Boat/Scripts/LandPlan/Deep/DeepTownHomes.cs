// The larger houses of the city under the sea (brief 316): heaps grown together, halls over a whale's ribs, plates on a stalk, pipes of sponge, and the ship that came down on her masts.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeepTown
{
    void Heap(string who, Vector3 at, float yaw, int seed, float size)
    {
        var h = New(DeepKind.Heap, who, at, yaw);
        float s = size;
        h.floor = -0.95f * s;
        Vector3[] c = { new(0f, 0.6f, 0f), new(2.9f, 0.3f, 0.5f), new(-2.7f, 0.2f, -0.3f), new(0.9f, 3.1f, -0.5f), new(-1.7f, 2.7f, 0.2f) };
        Vector3[] r = { new(2.3f, 1.95f, 2.2f), new(1.8f, 1.6f, 1.8f), new(1.7f, 1.45f, 1.7f), new(1.7f, 1.5f, 1.6f), new(1.35f, 1.2f, 1.3f) };
        int n = 4 + (h.U(1) > 0.5f ? 1 : 0);
        for (int i = 0; i < n; i++) h.eggs.Add((c[i] * s, r[i] * s));
        h.stalks.Add((new Vector3(0f, -0.4f, 0f) * s, new Vector3(0f, -2f, 0f) * s, 2f * s, 2.5f * s));
        h.holes.Add(new DeepHome.Hole { at = new Vector3(0.35f, 0.7f, 2.17f) * s, way = new Vector3(0.12f, 0.05f, 1f).normalized, wide = 0.64f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(0.9f, 4.55f, -0.3f) * s, way = new Vector3(0.05f, 1f, 0.15f).normalized, wide = 0.6f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(4.1f, 0.6f, 1.75f) * s, way = new Vector3(0.7f, 0.1f, 0.7f).normalized, wide = 0.55f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-3.6f, 0.5f, 1.05f) * s, way = new Vector3(-0.55f, 0.1f, 0.83f).normalized, wide = 0.34f, rim = true });
        h.bowls.Add((new Vector3(-0.8f, h.floor + 0.05f, -0.8f), 0.5f));
        for (int i = 0; i < 4; i++) h.rods.Add(Rib(new Vector3(-3.4f + 2.1f * i, -1f, 1.6f) * s, new Vector3(-2.7f + 1.9f * i, 3.9f, 3.1f) * s, new Vector3(-1.2f + 0.9f * i, 4.7f, -1.2f) * s, 0.14f, 0.07f));
        Lit(h, new Vector3(0.1f, 1.15f, -0.5f) * s, true, 1f);
        Lit(h, new Vector3(2.9f, 0.9f, 0.2f) * s, false, 0.7f);
        Pane(h, new Vector3(-3.6f, 0.5f, 1.05f) * s, new Vector3(-0.55f, 0.1f, 0.83f), 0.34f, true);
        Pane(h, new Vector3(0.7f, 3.2f, 1.08f) * s, new Vector3(-0.05f, 0.1f, 1f), 0.3f, h.U(13) > 0.3f);
        Beside(h, new Vector3(1.35f, 0.9f, 1.75f) * s, new Vector3(1.4f, 1.75f, 2.95f) * s);
        Doorstep(h, new Vector3(0.38f * s, 0.7f * s - 1.25f, 2.35f * s), 1);
        Hood(h, new Vector3(0.38f * s, 0.7f * s + 1f, 2.1f * s));
        Kitchen(h, new Vector3(-3.2f, 1.2f, -0.45f) * s, new Vector3(-3.4f, 3f, -0.5f) * s);
        Sling(h, new Vector3(0.2f, 2.9f, -1.3f) * s, new Vector3(1.9f, 2.9f, -1.1f) * s, h.second);
        Sling(h, new Vector3(-3.4f, 0.4f, -1f) * s, new Vector3(-2f, 0.4f, -1.3f) * s, h.colour);
        Furnished(h, h.U(2) > 0.5f ? 1 : -1, s * 0.9f);
        h.rooms.Add(new Vector3(0f, 0.6f, 0.3f) * s);
        h.rooms.Add(new Vector3(2.7f, 0.35f, 0.4f) * s);
        h.rooms.Add(new Vector3(0.9f, 3.1f, -0.2f) * s);
    }

    void Heaps()
    {
        Heap("three households and a grandmother", DeepRock.OnWall(-41f, -33.3f, 4f), 8f, 1, 0.95f);
        Heap("the dyers", DeepRock.OnWall(-27f, -33.3f, 3.8f), -12f, 2, 0.9f);
        Heap("the coral planters", DeepRock.OnWall(44f, -43.9f, 3.6f), 5f, 3, 1f);
        Heap("the old herder's sons", DeepRock.OnWall(-6f, -43.9f, 3f), -8f, 4, 1.05f);
        Heap("the bead stringers", new Vector3(-16f, -31.9f, -47f), 128f, 5, 1.05f);
        Heap("the market's cook", new Vector3(37f, -31.9f, -45f), -115f, 6, 1f);
        Heap("the watch over the arch", new Vector3(84.5f, -8.9f, 22f), 25f, 7, 0.85f);
    }

    void Hall(string who, Vector3 at, float yaw, float half, float high, float deep, int work)
    {
        var h = New(DeepKind.RibHall, who, at, yaw);
        h.vault = (half, high, deep);
        h.floor = 0f;
        for (float x = -half + 0.4f; x <= half + 0.1f; x += 1.45f)
            for (int s = -1; s <= 1; s += 2)
            {
                float bow = DeepHome.Bowed(x, half, h.seed), j = 0.14f * (Seeded.Unit(h.seed, 40 + Mathf.RoundToInt(x * 7f), s + 2) - 0.5f);
                h.rods.Add(Rib(new Vector3(x + j, -0.5f, (deep + 0.05f) * s), new Vector3(x + j, high * 1.12f * bow, (deep + 0.55f) * s), new Vector3(x, high * bow + 0.12f, 0.1f * s), 0.17f, 0.12f));
            }
        h.rods.Add(new DeepHome.Rod_ { at = Bow(new Vector3(-half - 0.5f, high * 0.66f, 0f), new Vector3(0f, high * 1.36f, 0f), new Vector3(half + 1.4f, high * 0.6f, 0f)), thick = 0.24f, tip = 0.12f, stuff = DeepStuff.Bone, colour = Pale });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-half + 0.1f, 1.7f, -0.6f), way = Vector3.right, wide = 0.72f, rim = true });
        for (int i = 0; i < 3; i++) Lit(h, new Vector3(-half + 1.8f + i * (half - 1.4f), (high - 1.35f) * (i == 1 ? 1f : 0.78f), 0f), i == 1, 1.1f);
        Curtain(h, new Vector3(-half + 0.5f, high * 0.62f, deep * 0.76f), new Vector3(-half + 3.6f, high * 0.72f, deep * 0.76f), high * 0.5f, 9);
        if (work == 0)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = -1.6f + 2.4f * i;
                h.rods.Add(Rib(new Vector3(x - 0.9f, -0.1f, -1f), new Vector3(x - 0.9f, 1.5f, -1.1f), new Vector3(x - 0.9f, 2.7f, -1.2f), 0.07f, 0.05f));
                h.rods.Add(Rib(new Vector3(x + 0.9f, -0.1f, -1f), new Vector3(x + 0.9f, 1.5f, -1.1f), new Vector3(x + 0.9f, 2.7f, -1.2f), 0.07f, 0.05f));
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(x - 0.85f, 2.55f, -1.15f), b = new Vector3(x + 0.85f, 2.55f, -1.15f), fall = new Vector3(0f, -2f, 0.1f), stuff = DeepStuff.Silk, colour = i == 0 ? Cream : i == 1 ? Teal : Rose, gives = 0.05f });
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(x - 0.6f, high - 0.9f, 1.1f), b = new Vector3(x + 0.7f, high - 0.9f, 1.3f), fall = new Vector3(0f, -1.7f, 0f), stuff = DeepStuff.Silk, colour = Living[(i + 2) % 6], gives = 0.4f });
            }
        }
        else if (work == 1)
            for (int i = 0; i < 12; i++) Lies(h, new Vector3(-half + 1.2f + (i % 6) * 1.5f, 0.02f, -1.6f + 0.9f * (i / 6)), i % 2 == 0 ? "jar" : "jar1", 0.26f + 0.12f * h.U(70 + i), i % 3 == 0 ? Ochre : Cream);
        else
            for (int i = 0; i < 9; i++)
            {
                Lies(h, new Vector3(-half + 1.4f + i * 0.95f, 0.02f, -1.5f + 0.4f * (i % 3)), i % 2 == 0 ? "basket" : "shell", 0.3f, i % 2 == 0 ? Tan : Rose, i * 47f);
                if (i % 3 == 0) Hung(h, new Vector3(-half + 1.6f + i * 0.9f, 0f, 0.4f), 1.7f, "float", 0.2f, Teal);
            }
        h.rooms.Add(new Vector3(0f, 1.6f, 0f));
        h.rooms.Add(new Vector3(half - 1f, 1.6f, 0f));
    }

    void Halls()
    {
        Hall("the loom hall", DeepRock.OnWall(28f, DeepRock.Street + 0.1f, 2.4f), 0f, 5.6f, 4.3f, 3f, 0);
        Hall("where lamps are fed", DeepRock.OnWall(9f, DeepRock.Street + 0.1f, 2.2f), 0f, 4.4f, 3.9f, 2.7f, 1);
        Hall("the hall of the long hum", new Vector3(8f, DeepRock.GrottoFloor + 0.1f, -58.5f), 180f, 6.5f, 6.2f, 3.4f, 2);
        Hall("the coral nursery", DeepRock.OnWall(-39.5f, DeepRock.Street + 0.1f, 2.6f), 0f, 4.2f, 3.8f, 2.6f, 2);
    }

    void Shelf(string who, Vector3 at, float yaw, int levels, float wide)
    {
        var h = New(DeepKind.Shelves, who, at, yaw);
        h.floor = 0.25f;
        h.stalks.Add((new Vector3(0f, -1.8f, -0.6f), new Vector3(0.2f, levels * 2.35f - 2.2f, -0.6f), 1.1f, 0.5f));
        for (int l = 0; l < levels; l++)
        {
            float w = wide * (1f - 0.13f * l), y = l * 2.35f, sx = (l & 1) == 0 ? 0.3f : -0.45f;
            h.plates.Add((new Vector3(sx, y, 0.1f * l), w));
            if (l > 0) h.holes.Add(new DeepHome.Hole { at = new Vector3(sx + 1.4f, y + 0.12f, 0.9f), way = Vector3.up, wide = 0.7f, rim = true });
            if (l == levels - 1) continue;
            for (int i = 0; i < 9; i++)
            {
                float a = (i * 40f + 10f) * Mathf.Deg2Rad, b = (i * 40f + 46f) * Mathf.Deg2Rad, r = w * 0.8f;
                if (i is 1 or 2 || (i == 5 && l == 0)) continue;
                Vector3 pa = new(sx + Mathf.Cos(a) * r, y + 2.32f, Mathf.Sin(a) * r), pb = new(sx + Mathf.Cos(b) * r, y + 2.32f, Mathf.Sin(b) * r);
                Curtain(h, pa, pb, 1.9f, 4, i % 4 == 0 ? DeepStuff.Net : DeepStuff.Kelp);
            }
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 30f) * Mathf.Deg2Rad;
                h.rods.Add(Rib(new Vector3(sx + Mathf.Cos(a) * w * 0.88f, y - 0.1f, Mathf.Sin(a) * w * 0.88f), new Vector3(sx + Mathf.Cos(a) * w * 1.15f, y + 1.2f, Mathf.Sin(a) * w * 1.15f), new Vector3(sx + Mathf.Cos(a) * w * 0.78f, y + 2.5f, Mathf.Sin(a) * w * 0.78f), 0.1f, 0.08f));
            }
            Lit(h, new Vector3(sx - 0.9f, y + 1.45f, 0.9f), l == 0, 0.8f);
            Sling(h, new Vector3(sx - 1.6f, y + 1f, -1.3f), new Vector3(sx - 0.2f, y + 1f, -1.9f), Living[(l + h.seed) % 6]);
            h.rooms.Add(new Vector3(sx + 0.9f, y + 1.2f, 1.2f));
            for (int i = 0; i < 4; i++) Lies(h, new Vector3(sx - 1.4f + 0.7f * i, y + 0.28f, 1.7f - 0.3f * (i & 1)), i % 2 == 0 ? "basket" : "jar", 0.22f, i % 2 == 0 ? Tan : Ochre);
        }
    }

    void Shelves()
    {
        Shelf("the herder of the first pen", new Vector3(22f, -9.2f, -46f), 30f, 2, 3.1f);
        Shelf("the herder's uncle, who counts", new Vector3(70f, -9.3f, -31f), -60f, 2, 2.9f);
        Shelf("those who watch the sand", new Vector3(-40f, -9.2f, -27f), 70f, 2, 3f);
        Shelf("the kelp cutters", DeepRock.OnWall(18f, -44.6f, 3.4f), 0f, 3, 3f);
        Shelf("the changers of shells", new Vector3(-6f, -32.6f, -55f), 155f, 3, 3.2f);
    }

    void Piped(string who, Vector3 at, float yaw, float size)
    {
        var h = New(DeepKind.Pipes, who, at, yaw);
        float s = size;
        h.thick = 0.24f;
        Vector3[] a = { new(0f, -0.9f, 0f), new(2.3f, -0.9f, 0.5f), new(-2.2f, -0.9f, 0.2f), new(0.8f, -0.9f, -2f) };
        float[] tall = { 6.4f, 4.6f, 5.3f, 7.6f }, r = { 1.55f, 1.3f, 1.35f, 1.2f };
        for (int i = 0; i < 4; i++)
        {
            var lean = new Vector3(a[i].x * 0.22f, 0f, a[i].z * 0.2f + 0.2f);
            h.pipes.Add((a[i] * s, (a[i] + Vector3.up * tall[i] + lean) * s, r[i] * s, r[i] * 1.12f * s));
            for (int k = 0; k < 2; k++) h.holes.Add(new DeepHome.Hole { at = new Vector3(a[i].x + (i == 1 ? 1.05f : i == 2 ? -1.1f : 0.2f), 1.5f + 1.7f * k, a[i].z + (i is 1 or 2 ? 0.85f : r[i])) * s, way = new Vector3(i == 1 ? 0.7f : i == 2 ? -0.7f : 0f, 0f, 1f).normalized, wide = k == 0 && i == 0 ? 0.62f : 0.3f, rim = true });
        }
        h.holes.Add(new DeepHome.Hole { at = new Vector3(1.2f, 0.7f, 0.25f) * s, way = new Vector3(0.95f, 0f, 0.2f).normalized, wide = 0.6f, rim = false });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-1.15f, 0.8f, 0.1f) * s, way = new Vector3(0.98f, 0f, -0.1f).normalized, wide = 0.6f, rim = false });
        for (int i = 0; i < 3; i++)
        {
            Lit(h, (a[i] + new Vector3(0.1f, tall[i] * 0.52f, 0f)) * s, i == 0, 0.9f);
            Sling(h, (a[i] + new Vector3(-0.8f, 1.9f, -0.5f)) * s, (a[i] + new Vector3(0.6f, 1.9f, -0.75f)) * s, Living[(i + h.seed) % 6]);
        }
        Hung(h, (a[0] + new Vector3(0.5f, 0.6f, -0.4f)) * s, 0.8f, "star", 0.14f, Brick);
        Lies(h, (a[0] + new Vector3(-0.4f, 0.5f, -0.5f)) * s, "jar", 0.24f, Ochre);
        Lies(h, (a[1] + new Vector3(0f, 0.5f, -0.3f)) * s, "shell", 0.22f, Rose);
        h.rooms.Add((a[0] + new Vector3(0f, 1.7f, 0f)) * s);
        h.rooms.Add((a[1] + new Vector3(0f, 1.7f, 0f)) * s);
        h.rooms.Add((a[2] + new Vector3(0f, 1.7f, 0f)) * s);
    }

    void Pipes()
    {
        Piped("the oldest five", DeepRock.OnWall(53f, -44.2f, 3.2f), 0f, 0.95f);
        Piped("the bell keeper of the deep", DeepRock.OnWall(-16f, -44.2f, 3.6f), -6f, 0.92f);
        Piped("the ones who sleep by day", new Vector3(41f, -32.2f, -29f), -80f, 1.05f);
        Piped("the counters of storms", DeepRock.OnWall(-52f, -34.4f, 1.8f), 10f, 0.8f);
    }

    void Wreck()
    {
        var h = New(DeepKind.Wreck, "eleven families in a ship", DeepRock.OnWall(41f, -28.9f, 5.2f), 5f);
        h.hull = new DeepHull();
        h.floor = 0.2f;
        for (int i = 0; i < 5; i++) Lit(h, new Vector3(-10f + 5f * i, 3.4f + 0.5f * (i & 1), 0f), i is 1 or 3, 1.2f);
        for (int i = 0; i < 7; i++) Sling(h, new Vector3(-11f + 3.2f * i, 3.9f, -1.5f), new Vector3(-9.6f + 3.2f * i, 3.9f, -1.6f), Living[i % 6]);
        for (int i = 0; i < 4; i++) h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-9f + 5f * i, 4.7f, -1.3f), b = new Vector3(-9f + 5f * i, 4.7f, 1.3f), fall = Vector3.down * 2.6f, stuff = DeepStuff.Net, colour = Tan, gives = 0.25f });
        for (int i = 0; i < 4; i++) Curtain(h, new Vector3(-9.2f + 5f * i, 4.6f, -1.6f), new Vector3(-9.2f + 5f * i, 4.6f, 1.7f), 2.4f, 12);
        for (int i = 0; i < 10; i++) Lies(h, new Vector3(-10f + 2.1f * i, 0.3f, -1.7f + 0.8f * (i & 1)), i % 3 == 0 ? "basket" : i % 3 == 1 ? "jar" : "shell", 0.3f, i % 3 == 0 ? Tan : Ochre, i * 50f);
        h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(-3f, 0.6f, 0f), new Vector3(-3.6f, -1.6f, 0.4f) }, thick = 0.26f, tip = 0.22f, stuff = DeepStuff.Oak, colour = new Color(0.3f, 0.24f, 0.18f) });
        h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(-3.4f, -0.7f, 0.6f), new Vector3(-1f, -0.9f, 13f) }, thick = 0.24f, tip = 0.15f, stuff = DeepStuff.Oak, colour = new Color(0.3f, 0.24f, 0.18f) });
        for (int i = 0; i < 6; i++) h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-3f + 0.35f * i, -0.75f, 3f + 1.5f * i), b = new Vector3(-2.7f + 0.35f * i, -0.75f, 4f + 1.5f * i), fall = Vector3.up * 1.6f, stuff = DeepStuff.Silk, colour = Living[i], gives = 1f });
        for (int i = 0; i < 4; i++) Lit(h, new Vector3(-9f + 6f * i, 4.2f, 4.1f), i % 2 == 1, 1f);
        h.rooms.Add(new Vector3(-8f, 2.4f, 0f));
        h.rooms.Add(new Vector3(0.5f, 2.4f, 0f));
        h.rooms.Add(new Vector3(8.6f, 2.4f, 0f));
    }
}
