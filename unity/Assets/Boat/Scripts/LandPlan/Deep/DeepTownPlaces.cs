// What lies between the houses of the city under the sea (brief 316): the market and its stalls, the lamps along the deep street, the pens, the whale's skull, the children's green, the chapels, what is hung and planted, the roofs beyond, and the bells of air.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeepTown
{
    void Trades()
    {
        string[] sells = { "shells", "kelp flour", "lamps", "silk", "sponges", "things from above", "beads", "salted light", "babies' floats" };
        for (int i = 0; i < 9; i++)
        {
            float a = (i * 40f + 14f) * Mathf.Deg2Rad, r = 10.5f + 1.6f * (i & 1);
            if (i is 2 or 7) r += 2.5f;
            var at = new Vector3(9f + Mathf.Cos(a) * r * 1.15f, DeepRock.GrottoFloor + 0.05f, -37f + Mathf.Sin(a) * r * 0.86f);
            StallAt(sells[i], at, 90f - a * Mathf.Rad2Deg + 180f, i);
        }
        Around();
    }

    void StallAt(string sells, Vector3 at, float yaw, int i)
    {
            var h = New(DeepKind.Stall, sells, at, yaw);
            h.floor = 0.9f;
            h.stalks.Add((new Vector3(0f, -0.6f, 0f), new Vector3(0f, 0.75f, 0f), 0.6f, 0.34f));
            h.plates.Add((new Vector3(0f, 0.85f, 0f), 1.45f));
            for (int s = -1; s <= 1; s += 2) h.rods.Add(Rib(new Vector3(1.7f * s, -0.3f, -0.9f), new Vector3(2.3f * s, 2.6f, -0.6f), new Vector3(0.25f * s, 3.5f, 0.2f), 0.13f, 0.06f));
            h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-1.7f, 2.1f, -0.75f), b = new Vector3(1.7f, 2.1f, -0.75f), fall = new Vector3(0f, 1.15f, 1.5f), stuff = i % 2 == 0 ? DeepStuff.Net : DeepStuff.Silk, colour = i % 2 == 0 ? Tan : Living[i % 6], gives = 0.75f });
            Lit(h, new Vector3(0.95f, 2.1f, 0.2f), i % 4 == 2, 0.8f);
            for (int g = 0; g < 9; g++)
            {
                float t = g * 0.7f + i, q = 0.35f + 0.1f * g;
                Lies(h, new Vector3(Mathf.Cos(t) * q, 1.02f + 0.3f * q * q * 0.4f, Mathf.Sin(t) * q), i % 3 == 0 ? "shell" : i % 3 == 1 ? "jar" : "star", 0.13f + 0.05f * h.U(g), Living[(g + i) % 6], g * 63f);
            }
            for (int g = i % 2; g < 7; g += 2) Hung(h, new Vector3(-1.5f + 0.5f * g + 0.3f * h.U(70 + g), g % 2 == 0 ? 0f : 1f, 0.9f + 0.3f * (g & 1)), 1.4f + 1.5f * h.U(80 + g), g % 3 == 0 ? "bladder" : "float", 0.15f + 0.12f * h.U(90 + g), Living[(g * 2 + i) % 6]);
            for (int g = 0; g < 3; g++) Lies(h, new Vector3(-1.7f + 1.1f * g, 0.05f, -1.2f), "basket", 0.36f, Tan);
    }

    void Around()
    {
        var sold = new[] { "lamps by the night", "a hot nothing, very popular", "news", "hooks and hairpins" };
        for (int i = 0; i < 4; i++) StallAt(sold[i], DeepRock.OnWall(i == 3 ? -38f : 34f - 17.5f * i, DeepRock.Street + 0.05f, i == 3 ? 10.6f : 9.6f), 180f, i + 9);
        string[] sunk = { "jar", "shell", "basket", "star", "jar", "brain0", "sponge1" };
        for (int i = 0; i < 90; i++)
        {
            int heap = i / 9;
            float b = heap * 0.628f + 0.3f, r = 4.6f + 2.2f * (heap % 3), t = i * 2.4f, q = 0.32f * Mathf.Sqrt(i % 9 + 0.5f);
            var c = new Vector3(8f + r * Mathf.Cos(b) + q * Mathf.Cos(t), DeepRock.GrottoFloor + 0.3f, -37.5f + r * 0.85f * Mathf.Sin(b) + q * Mathf.Sin(t));
            string shape = sunk[heap % sunk.Length];
            if (shape == "jar" && i % 9 % 3 != 0) shape = "jar1";
            goods.Add(new DeepHome.Good { at = c, shape = shape, size = shape == "basket" ? 0.3f : 0.12f + 0.17f * Seeded.Unit(31850, i) * Seeded.Unit(31851, i), colour = Living[(i + heap) % 6], turn = i * 71f });
        }
        Post(new Vector3(-4.5f, DeepRock.GrottoFloor, -34.3f), 2.75f, new Vector3(0.62f, 0f, 0.78f), true);
        for (int i = 0; i < 11; i++)
        {
            float a = i * 32.7f * Mathf.Deg2Rad;
            var foot = new Vector3(10f + Mathf.Cos(a) * 21f, DeepRock.GrottoFloor, -37f + Mathf.Sin(a) * 15.5f);
            if (foot.z > -21f && Mathf.Abs(foot.x - 10f) < 11f) continue;
            Post(foot, 3.1f, new Vector3(-Mathf.Cos(a), 0f, -Mathf.Sin(a)), i % 5 == 0);
        }
    }

    void Post(Vector3 foot, float high, Vector3 way, bool ember)
    {
        var tip = foot + Vector3.up * high + way * 0.95f;
        rods.Add(Rib(foot + Vector3.down * 0.5f, foot + Vector3.up * high * 1.25f - way * 0.3f, tip, 0.13f, 0.05f));
        lamps.Add(new DeepHome.Lamp { at = tip + Vector3.down * 0.42f, ember = ember, strong = 1.15f });
        rods.Add(Cord(tip, tip + Vector3.down * 0.26f));
    }

    void StreetLamps()
    {
        for (int i = 0; i < 13; i++)
        {
            float x = 66f - i * 8.9f;
            float out_ = i % 3 == 1 ? 2f : 10.2f;
            if (x is > -34f and < -22f) out_ = 9.4f;
            Post(new Vector3(x, DeepRock.Street - 0.1f, DeepRock.Edge(x) + out_), 3.4f, new Vector3(0f, 0f, out_ > 5f ? -1f : 1f), i == 4 || i == 10);
        }
        for (int i = 0; i < 26; i++)
        {
            float x = 64f - i * 4.35f, high = DeepRock.Street + 4.2f + 0.5f * (i % 3), out_ = 5f + 1.6f * (i % 2);
            if (x is > -35f and < -21f) continue;
            lamps.Add(new DeepHome.Lamp { at = DeepRock.OnWall(x, high, out_), ember = i % 7 == 3, strong = 0.7f });
            rods.Add(Cord(DeepRock.OnWall(x, high + 0.16f, out_), DeepRock.OnWall(x - 0.3f, high + 0.7f, out_ - 0.2f)));
            rods.Add(Cord(DeepRock.OnWall(x - 0.3f, high + 0.7f, out_ - 0.2f), DeepRock.OnWall(x - 0.6f, DeepRock.Street + 8.4f, 1.2f), 0.4f));
        }
        for (int i = 0; i < 17; i++)
        {
            float x = 37f - i * 3.1f, whole = 1f - 0.028f * Mathf.Abs(i - 7f);
            rods.Add(Rib(DeepRock.OnWall(x + 0.4f, DeepRock.Street + 7.2f * whole, 0.3f), DeepRock.OnWall(x - 0.3f, DeepRock.Street + 9.4f * whole, 11.4f), DeepRock.OnWall(x, DeepRock.Street - 0.6f, 10.4f), 0.24f, 0.2f));
        }
        rods.Add(new DeepHome.Rod_ { at = Bow(DeepRock.OnWall(41f, DeepRock.Street + 7.1f, 0.6f), DeepRock.OnWall(12f, DeepRock.Street + 7.7f, 1f), DeepRock.OnWall(-16f, DeepRock.Street + 6.6f, 0.6f), 40), thick = 0.42f, tip = 0.3f, stuff = DeepStuff.Bone, colour = Pale });
        var fall = currents.lines[0].at;
        for (int i = 34; i + 4 < fall.Length; i += 5)
        {
            bool left = i / 5 % 2 == 0;
            var p = fall[i] + new Vector3(left ? -3f : 2.9f, 0.4f, left ? -0.6f : 0.4f);
            var root = DeepRock.OnWall(p.x, p.y - 0.8f, 0.4f);
            if (p.y > -9f) root = new Vector3(p.x + (left ? -1.1f : 1.1f), DeepRock.Lane - 0.4f, p.z - 0.5f);
            rods.Add(new DeepHome.Rod_ { at = Bow(root, (root + p) * 0.5f + Vector3.up * 1.3f, p + Vector3.up * 0.35f, 12), thick = 0.24f, tip = 0.1f, stuff = DeepStuff.Bone, colour = Pale });
            lamps.Add(new DeepHome.Lamp { at = p, ember = i / 5 % 3 == 0, strong = 1f });
            var way = (fall[i + 3] - fall[i]).normalized;
            cloths.Add(new DeepHome.Cloth { a = p + new Vector3(0f, 0.36f, 0f), b = p + new Vector3(0.12f, 0.75f, 0.1f), fall = way * 3.4f, stuff = DeepStuff.Silk, colour = Living[i / 5 % 6], gives = 0.6f });
        }
        foreach (var (t, side) in new[] { (0.15f, 1f), (0.45f, -1f), (0.75f, 1f) })
        {
            int k = Mathf.FloorToInt(t * (DeepRock.Dark.Length - 1));
            var p = Vector3.Lerp(DeepRock.Dark[k], DeepRock.Dark[k + 1], t * (DeepRock.Dark.Length - 1) - k);
            lamps.Add(new DeepHome.Lamp { at = p + new Vector3(1.5f * side, 1.7f, 0f), ember = false, strong = 1f });
            rods.Add(Cord(p + new Vector3(1.5f * side, 1.85f, 0f), p + new Vector3(1.6f * side, 3.4f, 0f)));
        }
        for (int i = 0; i < 6; i++)
        {
            float x = -47f + i * 5.6f;
            lamps.Add(new DeepHome.Lamp { at = DeepRock.OnWall(x, -23.6f - 1.5f * (i & 1), 5.6f), ember = false, strong = 0.8f });
            rods.Add(Rib(DeepRock.OnWall(x, -24.6f - 1.5f * (i & 1), 0f), DeepRock.OnWall(x, -22.6f - 1.5f * (i & 1), 3f), DeepRock.OnWall(x, -23.2f - 1.5f * (i & 1), 5.6f), 0.12f, 0.04f));
        }
    }

    void Pens()
    {
        foreach (var (x, z, w) in new[] { (49f, -40f, 5.2f), (61f, -43f, 4.4f), (57f, -30.5f, 3.8f) })
        {
            var c = new Vector3(x, DeepRock.Lane, z);
            pens.Add((c, w, 3.4f));
            const int n = 14;
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n;
                Vector3 pa = c + new Vector3(Mathf.Cos(a) * w, 0f, Mathf.Sin(a) * w), pb = c + new Vector3(Mathf.Cos(b) * w, 0f, Mathf.Sin(b) * w), up = Vector3.up * 3.2f;
                if (i % 2 == 0) rods.Add(Rib(pa + Vector3.down * 0.6f, pa + Vector3.up * 1.9f + (pa - c) * 0.13f, pa * 0.93f + c * 0.07f + Vector3.up * 3.7f, 0.12f, 0.05f));
                cloths.Add(new DeepHome.Cloth { a = pa + up, b = pb + up, fall = -up * 1.12f, stuff = DeepStuff.Net, colour = Tan, gives = 0.12f });
                rods.Add(Cord(pa + up, pb + up, 0.12f));
                if (i % 2 == 1) goods.Add(new DeepHome.Good { at = pa + up * 1.03f, shape = "float", size = 0.17f, colour = i % 4 == 1 ? Teal : Gold });
            }
        }
    }

    void Yards()
    {
        string[] lie = { "basket", "jar", "shell", "jar1", "float", "basket", "jar", "star" };
        for (int n = 0; n < homes.Count; n++)
        {
            var h = homes[n];
            bool street = h.at.y < -40f && h.kind is DeepKind.Heap or DeepKind.RibHall or DeepKind.Pipes or DeepKind.Shelves;
            if (!street) continue;
            for (int i = 0; i < 16; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * (1.5f + 0.36f * i) , z = 3.1f + 0.9f * h.U(100 + i);
                var at = h.World(new Vector3(x, 0f, z));
                float floor = at.y < -40f ? DeepRock.Street : at.y < -20f ? DeepRock.GrottoFloor : DeepRock.Lane;
                if (at.y > -20f) continue;
                string shape = lie[(i + n) % lie.Length];
                float size = shape == "basket" ? 0.36f : shape == "jar" ? 0.24f + 0.14f * h.U(130 + i) : 0.2f;
                goods.Add(new DeepHome.Good { at = new Vector3(at.x, floor + 0.12f + (shape == "float" ? 1.6f + h.U(i) : 0f), at.z), shape = shape, size = size, colour = shape == "basket" ? Tan : Living[(i + n) % 6], turn = i * 53f, gives = shape == "float" ? 0.8f : 0f });
                if (shape == "float") rods.Add(Cord(new Vector3(at.x, floor, at.z), new Vector3(at.x, floor + 1.6f + h.U(i), at.z), 0f, 0.8f));
            }
        }
        for (int i = 0; i < 9; i++)
        {
            float x = 58f - i * 12.5f;
            if (x is > -36f and < -20f) continue;
            Vector3 a = new(x, DeepRock.Street - 0.3f, DeepRock.Edge(x) + 9.8f), b = new(x - 4.5f, DeepRock.Street - 0.3f, DeepRock.Edge(x - 4.5f) + 9.6f);
            rods.Add(Rib(a, a + new Vector3(0.2f, 1.5f, 0.5f), a + new Vector3(0f, 2.6f, 0.2f), 0.1f, 0.05f));
            rods.Add(Rib(b, b + new Vector3(-0.2f, 1.5f, 0.5f), b + new Vector3(0f, 2.6f, 0.2f), 0.1f, 0.05f));
            Vector3 ta = a + new Vector3(0f, 2.3f, 0.2f), tb = b + new Vector3(0f, 2.3f, 0.2f);
            rods.Add(Cord(ta, tb, 0.25f));
            if (i % 3 == 0) cloths.Add(new DeepHome.Cloth { a = ta, b = tb, fall = Vector3.down * 1.7f, stuff = DeepStuff.Net, colour = Tan, gives = 0.2f });
            else for (int c = 0; c < 4; c++) cloths.Add(new DeepHome.Cloth { a = Vector3.Lerp(ta, tb, 0.06f + 0.23f * c), b = Vector3.Lerp(ta, tb, 0.22f + 0.23f * c), fall = Vector3.up * (1.1f + 0.3f * (c % 2)), stuff = DeepStuff.Silk, colour = Living[(c + i) % 6], gives = 0.9f });
        }
    }

    void Skull()
    {
        var h = New(DeepKind.Skull, "the whale whose ribs are the street", new Vector3(15f, -14.4f, -41f), -46f);
        h.colour = h.second = Pale;
        h.thick = 0.34f;
        h.floor = -4.4f;
        h.eggs.Add((new Vector3(0f, -2.4f, 0f), new Vector3(2.9f, 2.3f, 2.4f)));
        h.eggs.Add((new Vector3(0f, -4.3f, 0.5f), new Vector3(1.9f, 1.7f, 1.7f)));
        h.stalks.Add((new Vector3(0f, -5.2f, 0.4f), new Vector3(0f, -13.2f, 2.5f), 1.15f, 0.22f));
        h.stalks.Add((new Vector3(1.4f, -4.4f, 0.5f), new Vector3(0.35f, -12.4f, 2.2f), 0.55f, 0.2f));
        h.stalks.Add((new Vector3(-1.4f, -4.4f, 0.5f), new Vector3(-0.35f, -12.4f, 2.2f), 0.55f, 0.2f));
        for (int s = -1; s <= 1; s += 2)
        {
            h.holes.Add(new DeepHome.Hole { at = new Vector3(2.5f * s, -3f, -0.9f), way = new Vector3(0.86f * s, -0.12f, -0.5f).normalized, wide = 0.74f, rim = true });
            h.stalks.Add((new Vector3(2f * s, -1.6f, 0.9f), new Vector3(3.7f * s, -3.1f, 1.1f), 0.75f, 0.45f));
            h.holes.Add(new DeepHome.Hole { at = new Vector3(0.55f * s, -2.2f, 2.3f), way = new Vector3(0.2f * s, 0.25f, 1f).normalized, wide = 0.27f });
            h.rods.Add(Rib(new Vector3(3.5f * s, -2.9f, 1f), new Vector3(8.4f * s, -8.6f, 0.4f), new Vector3(0.4f * s, -15f, 2.6f), 0.5f, 0.34f));
            for (int f = -1; f <= 1; f += 2) h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(1.5f * s, -0.9f, 1.1f * f), new Vector3(1.9f * s, 4.5f, 1.9f * f) }, thick = 0.1f, tip = 0.1f, stuff = DeepStuff.Oak, colour = new Color(0.2f, 0.19f, 0.18f) });
            for (int i = 0; i < 3; i++) Lit(h, new Vector3((3.1f - 0.55f * i) * s, -6.6f - 2.2f * i, 1f + 0.5f * i), i == 1, 1.1f);
        }
        Lit(h, new Vector3(0f, -2.3f, 0f), true, 2.4f);
        h.rooms.Add(new Vector3(0f, -2.9f, 0.3f));
    }

    public static readonly Vector3[] Hoops = { new(14.6f, -6.2f, -27.6f), new(18.4f, -7.3f, -30.6f), new(22.6f, -6.3f, -33.2f), new(27f, -7.2f, -35.4f), new(31f, -7f, -36.4f) };

    void Green()
    {
        for (int i = 0; i < Hoops.Length; i++)
        {
            var c = Hoops[i];
            var way = (Hoops[Mathf.Min(i + 1, Hoops.Length - 1)] - Hoops[Mathf.Max(i - 1, 0)]).normalized;
            var side = Vector3.Cross(Vector3.up, way).normalized;
            const int n = 18;
            var ring = new Vector3[n + 1];
            for (int k = 0; k <= n; k++) ring[k] = c + side * (0.95f * Mathf.Cos(k * 2f * Mathf.PI / n)) + Vector3.up * (0.95f * Mathf.Sin(k * 2f * Mathf.PI / n));
            rods.Add(new DeepHome.Rod_ { at = ring, thick = 0.075f, tip = 0.075f, stuff = DeepStuff.Bone, colour = Living[i % 6] });
            for (int k = 0; k < 7; k++) cloths.Add(new DeepHome.Cloth { a = ring[k + 1], b = ring[k + 2], fall = way * 0.75f + Vector3.up * 0.5f, stuff = DeepStuff.Silk, colour = Living[(i + k) % 6], gives = 0.8f });
            if (i > 0 && i < Hoops.Length - 1) rods.Add(Cord(new Vector3(c.x, DeepRock.Lane - 0.4f, c.z), c + Vector3.down * 0.95f));
        }
        string[] toys = { "shell", "star", "jar", "float", "spoon", "shell", "bladder", "star" };
        for (int i = 0; i < 22; i++)
        {
            float a = i * 2.4f, r = 1.6f + 0.95f * Mathf.Sqrt(i);
            var at = new Vector3(23.5f + r * Mathf.Cos(a), DeepRock.Lane + 0.1f, -31f + 0.8f * r * Mathf.Sin(a));
            string shape = toys[i % toys.Length];
            bool light = shape is "float" or "bladder";
            float up = light ? 1.1f + 1.3f * Seeded.Unit(31870, i) : 0f;
            goods.Add(new DeepHome.Good { at = at + Vector3.up * up, shape = shape, size = light ? 0.24f : 0.2f, colour = Living[i % 6], turn = i * 77f, gives = light ? 0.9f : 0f });
            if (light) rods.Add(Cord(at, at + Vector3.up * up, 0f, 0.9f));
        }
        for (int i = 0; i < 4; i++)
        {
            float x = 19.6f + 2.5f * i, z = -26.9f - 0.5f * (i & 1);
            rods.Add(Rib(new Vector3(x - 0.9f, DeepRock.Lane - 0.5f, z), new Vector3(x, DeepRock.Lane + 4.6f, z - 0.3f), new Vector3(x + 0.9f, DeepRock.Lane - 0.5f, z), 0.1f, 0.1f));
            var seat = new Vector3(x, DeepRock.Lane + 1.05f, z - 0.15f);
            goods.Add(new DeepHome.Good { at = seat, shape = "hammock", size = 1.1f, colour = Living[(i + 2) % 6] });
            rods.Add(Cord(seat + new Vector3(-0.55f, 0f, 0f), new Vector3(x - 0.3f, DeepRock.Lane + 1.95f, z - 0.15f)));
            rods.Add(Cord(seat + new Vector3(0.55f, 0f, 0f), new Vector3(x + 0.3f, DeepRock.Lane + 1.95f, z - 0.15f)));
        }
    }

    public static Vector3 InChapel(int i, float x, float y, float z)
    {
        var (at, _, mouth) = DeepRock.Chapels[i];
        var way = new Vector3(mouth.x - at.x, 0f, mouth.z - at.z).normalized;
        return new Vector3(at.x, DeepRock.GrottoFloor, at.z) + way * z + new Vector3(way.z, 0f, -way.x) * x + Vector3.up * y;
    }

    void Chapels()
    {
        for (int i = 0; i < DeepRock.Chapels.Length; i++)
        {
            var (at, wide, _) = DeepRock.Chapels[i];
            var lamp = at + Vector3.up * (i == 0 ? -0.5f : 1.1f);
            lamps.Add(new DeepHome.Lamp { at = lamp, ember = i is 0 or 3, strong = i == 0 ? 3f : 1.9f });
            rods.Add(Cord(lamp + Vector3.up * 0.16f, at + Vector3.up * (wide.y + 0.3f)));
        }
        for (int i = 0; i < DeepRock.RibFeet.Length; i++)
        {
            var foot = DeepRock.RibFeet[i];
            var middle = new Vector3(10f, 0f, -37f);
            Vector3 low = Vector3.Lerp(new Vector3(foot.x, 0f, foot.y), middle, 0.09f), high = Vector3.Lerp(new Vector3(foot.x, 0f, foot.y), middle, 0.29f);
            low.y = -25.5f + (i & 1);
            high.y = -18.9f;
            foreach (var p in new[] { low, high })
            {
                lamps.Add(new DeepHome.Lamp { at = p, ember = false, strong = 2.5f });
                rods.Add(Cord(p + Vector3.up * 0.16f, p + Vector3.up * 2.8f + (new Vector3(foot.x, p.y, foot.y) - p) * 0.35f));
            }
        }
        for (int i = 0; i < 16; i++) goods.Add(new DeepHome.Good { at = InChapel(2, -2.9f + 0.75f * (i % 8), 0.45f + 0.62f * (i / 8), -2.5f - 0.35f * (i / 8)), shape = "bladder", size = 0.34f, colour = Pale, turn = i * 60f });
        for (int i = 0; i < 9; i++) goods.Add(new DeepHome.Good { at = InChapel(4, -2f + 0.5f * i, 0.45f, -1.9f + 0.5f * (i & 1)), shape = i % 2 == 0 ? "jar" : "shell", size = 0.32f, colour = Living[i % 6], turn = i * 60f });
        for (int i = 0; i < 7; i++) goods.Add(new DeepHome.Good { at = InChapel(3, -1.8f + 0.6f * i, 0.42f, -2.2f), shape = "basket", size = 0.4f, colour = Tan, turn = i * 40f });
        rods.Add(Rib(InChapel(0, 0.02f, 0.1f, -0.88f), InChapel(0, 0.02f, 0.8f, -0.88f), InChapel(0, 0.02f, 1.35f, -0.88f), 0.12f, 0.16f));
        goods.Add(new DeepHome.Good { at = InChapel(0, 0.02f, 1.38f, -0.88f), shape = "anemone", size = 0.5f, colour = new Color(0.95f, 0.1f, 0.06f) });
    }

    void Garlands()
    {
        foreach (var (a, b) in new[]
        {
            (DeepRock.OnWall(34.5f, -10.6f, 5.6f), DeepRock.OnWall(50.5f, -14.2f, 5.8f)), (DeepRock.OnWall(37f, -15.6f, 6.6f), DeepRock.OnWall(54.5f, -21f, 7f)), (DeepRock.OnWall(32f, -22.4f, 7.4f), DeepRock.OnWall(49.5f, -19.6f, 6.4f)),
        })
        {
            var line = Bow(a, (a + b) * 0.5f + Vector3.down * 2.6f, b, 33);
            rods.Add(new DeepHome.Rod_ { at = line, thick = 0.035f, tip = 0.035f, stuff = DeepStuff.Cord, colour = Tan });
            for (int i = 1; i + 1 < line.Length; i++)
            {
                if (i % 5 == 0) lamps.Add(new DeepHome.Lamp { at = line[i] + Vector3.down * 0.35f, ember = i % 10 == 0, strong = 0.8f });
                else cloths.Add(new DeepHome.Cloth { a = Vector3.Lerp(line[i], line[i + 1], 0.1f), b = Vector3.Lerp(line[i], line[i + 1], 0.85f), fall = new Vector3(0f, 0.95f, 0.15f), stuff = DeepStuff.Silk, colour = i % 3 == 0 ? Cream : i % 3 == 1 ? Rose : Gold, gives = 0.9f });
            }
            foreach (var end in new[] { a, b }) rods.Add(Rib(new Vector3(end.x, end.y - 1.4f, DeepRock.Edge(end.x) - 1.5f), new Vector3(end.x, end.y + 1.6f, end.z - 2f), end, 0.16f, 0.07f));
        }
    }

    void Hung()
    {
        foreach (var (at, wide, from) in new[]
        {
            (DeepRock.OnWall(13.2f, -40.2f, 4.4f), 1.75f, new Vector3(0f, 3.2f, -0.6f)), (DeepRock.OnWall(66.5f, -29.5f, 4.6f), 1.75f, new Vector3(0.4f, 2.6f, -5.6f)), (new Vector3(-6.5f, -28.6f, -51.5f), 1.9f, new Vector3(-1.5f, 13f, -5f)),
            (new Vector3(33f, -28.4f, -33.5f), 1.9f, new Vector3(0.6f, 14f, 3f)), (DeepRock.OnWall(-45f, -28.4f, 6.3f), 1.75f, new Vector3(0f, 2.6f, -6.9f)),
        })
        {
            var h = New(DeepKind.Bell, "a bell of air, for whoever needs it", at, 0f);
            h.dome = wide;
            h.floor = 0f;
            hung.Add((at + Vector3.up * 0.12f, wide - 0.4f));
            var top = new Vector3(0f, wide * 0.95f, 0f);
            h.rods.Add(from.z < -2f && from.y < 4f ? new DeepHome.Rod_ { at = Bow(from, from * 0.4f + Vector3.up * 3.2f, top + Vector3.up * 0.5f), thick = 0.26f, tip = 0.12f, stuff = DeepStuff.Bone, colour = Pale } : Cord(top + Vector3.up * 0.3f, from));
            for (int i = 0; i < 3; i++) h.rods.Add(Cord(new Vector3(Mathf.Cos(i * 2.094f) * wide * 0.8f, wide * 0.62f, Mathf.Sin(i * 2.094f) * wide * 0.8f), top + Vector3.up * 0.5f));
            foreach (var (r, y, thick) in new[] { (wide + 0.02f, 0.02f, 0.11f), (wide - 0.24f, 0.34f, 0.045f) })
            {
                var ring = new Vector3[29];
                for (int i = 0; i < ring.Length; i++) ring[i] = new Vector3(Mathf.Cos(i * Mathf.PI / 14f) * r, y, Mathf.Sin(i * Mathf.PI / 14f) * r);
                h.rods.Add(new DeepHome.Rod_ { at = ring, thick = thick, tip = thick, stuff = DeepStuff.Bone, colour = Pale });
            }
            h.lamps.Add(new DeepHome.Lamp { at = new Vector3(0f, wide * 0.62f, 0f), ember = true, strong = 1.1f });
            h.lamps.Add(new DeepHome.Lamp { at = new Vector3(0.3f, -1.5f, 0.2f), ember = false, strong = 1f });
            h.rods.Add(Cord(new Vector3(0.3f, -1.34f, 0.2f), new Vector3(wide - 0.24f, 0.3f, 0.2f)));
            h.rooms.Add(new Vector3(0f, 0.55f, 0f));
        }
    }

    void Beyond()
    {
        int first = homes.Count;
        foreach (var (x, y, out_, side, size) in new[]
        {
            (-60f, -16.2f, 2.4f, 1, 0.95f), (-63f, -37f, 3f, -1, 1.05f), (-71f, -14.6f, 2.6f, -1, 1.1f), (-75.5f, -33.5f, 2.6f, 1, 1f), (-82f, -15.6f, 2.8f, 1, 0.9f), (-84f, -41f, 3f, -1, 1.1f),
            (-91.5f, -33f, 3f, 1, 1.1f), (-94.5f, -14f, 3.4f, -1, 1.15f), (-99.5f, -40f, 3.4f, 1, 1f), (-103.5f, -32.6f, 3.6f, -1, 0.95f), (-106f, -15.4f, 3.6f, 1, 1f),
            (74f, -34.5f, 3f, -1, 1f), (80f, -44f, 3.4f, 1, 1.1f), (96f, -13.8f, 3f, 1, 1.1f), (101f, -24.5f, 3f, -1, 1f), (92f, -33.5f, 3.2f, 1, 0.95f), (109.5f, -17f, 3f, -1, 0.95f), (107f, -36.5f, 3.4f, 1, 1.1f),
        }) Nest("somebody one does not know yet", x, y, out_, side, false, size);
        for (int i = first; i < homes.Count; i++)
        {
            var h = homes[i];
            h.away = true;
            h.rooms.Clear();
            h.goods.Clear();
            for (int c = h.cloths.Count - 1; c >= 0; c--) if (h.cloths[c].stuff != DeepStuff.Silk) h.cloths.RemoveAt(c);
            for (int r = h.rods.Count - 1; r >= 0; r--) if (h.rods[r].thick < 0.05f && h.rods[r].stuff != DeepStuff.Oak) h.rods.RemoveAt(r);
            h.bowls.Clear();
        }
        for (int i = 0; i < 8; i++)
        {
            float x = -57f - 7.4f * i;
            Post(new Vector3(x, DeepRock.Road - 0.3f, DeepRock.Edge(x) + (i % 2 == 0 ? 1.4f : 6.4f)), 3f, new Vector3(0f, 0f, i % 2 == 0 ? 1f : -1f), i % 3 == 1);
        }
    }

    void Planted()
    {
        var c = DeepRock.OnWall(-1f, DeepRock.Street, 4.4f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            var foot = c + new Vector3(2f * Mathf.Cos(a), -0.4f, 1.6f * Mathf.Sin(a));
            rods.Add(Rib(foot, c + new Vector3(2.9f * Mathf.Cos(a), 2.6f, 2.3f * Mathf.Sin(a)), c + new Vector3(0.2f * Mathf.Cos(a), 2.9f, 0.2f * Mathf.Sin(a)), 0.12f, 0.07f));
        }
        for (int i = 0; i < 26; i++)
        {
            float a = i * 2.4f, r = 1.7f + 0.35f * Seeded.Unit(31880, i);
            goods.Add(new DeepHome.Good { at = c + new Vector3(r * Mathf.Cos(a), 0.05f + 0.028f * i, 0.8f * r * Mathf.Sin(a)), shape = i % 3 == 0 ? "lettuce0" : i % 3 == 1 ? "staghorn1" : "brain0", size = 0.3f, colour = Living[i % 6], turn = i * 90f });
        }
    }

    void Bells()
    {
        rods.Add(new DeepHome.Rod_ { at = new[] { DeepRock.OnWall(17f, -43.95f, 4.4f), DeepRock.OnWall(21.6f, -43.95f, 4.5f) }, thick = 0.2f, tip = 0.2f, stuff = DeepStuff.Oak, colour = new Color(0.45f, 0.36f, 0.26f) });
        for (int i = 0; i < 3; i++) rods.Add(Rib(DeepRock.OnWall(17.4f + 1.9f * i, -45.2f, 4.5f), DeepRock.OnWall(17.3f + 1.9f * i, -44.6f, 4.7f), DeepRock.OnWall(17.4f + 1.9f * i, -44f, 4.45f), 0.14f, 0.12f));
        foreach (bool upper in new[] { true, false })
        {
            var c = DeepRock.BellAt(upper);
            float r = DeepRock.BellWide(upper) - 0.55f;
            const int n = 36;
            var lip = new Vector3[49];
            for (int i = 0; i < lip.Length; i++) lip[i] = c + new Vector3(Mathf.Cos(i * Mathf.PI / 24f), 0f, Mathf.Sin(i * Mathf.PI / 24f)) * (DeepRock.BellWide(upper) + 0.12f) + Vector3.down * 0.16f;
            rods.Add(new DeepHome.Rod_ { at = lip, thick = 0.3f, tip = 0.3f, stuff = DeepStuff.Bone, colour = Pale });
            for (int i = 0; i < 40; i++)
            {
                float a = i * 0.157f, w = Seeded.Unit(31890, i);
                goods.Add(new DeepHome.Good { at = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (DeepRock.BellWide(upper) + 0.36f) + Vector3.down * (0.1f + 0.2f * w), shape = i % 3 == 0 ? "shell" : i % 3 == 1 ? "lettuce0" : "brain0", size = 0.16f + 0.16f * w, colour = Living[i % 6], turn = i * 80f });
            }
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n;
                Vector3 pa = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), pb = c + new Vector3(Mathf.Cos(b) * r, 0f, Mathf.Sin(b) * r);
                rods.Add(new DeepHome.Rod_ { at = new[] { pa + Vector3.up * 0.12f, pb + Vector3.up * 0.12f }, thick = 0.2f, tip = 0.2f, stuff = DeepStuff.Oak, colour = new Color(0.45f, 0.36f, 0.26f) });
                if (i % 5 == 0) rods.Add(Rib(pa + (pa - c) * 0.13f + Vector3.up * 0.1f, pa + Vector3.up * 1.1f + (pa - c) * 0.3f, c + (pa - c) * 0.3f + Vector3.up * 2.75f, 0.1f, 0.06f));
            }
            lamps.Add(new DeepHome.Lamp { at = c + new Vector3(0.2f, 1.9f, 0f), ember = true, strong = 1.5f });
            rods.Add(Cord(c + new Vector3(0.2f, 2.06f, 0f), c + new Vector3(0.2f, 2.9f, 0f)));
        }
    }
}
