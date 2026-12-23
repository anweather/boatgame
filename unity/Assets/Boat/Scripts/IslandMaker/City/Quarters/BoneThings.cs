using System;
using System.Collections.Generic;
using UnityEngine;

// The small things the bone town's people make, mend, sell and leave lying, each laid into a building kit recipe at its own middle: whale boats of bought plank with bone stems, drying racks, stacked ribs, heaps of vertebrae, rows of baleen, pots, baskets, nets, planks, bales, a midden, a pot of rye, a censer, a rack of harpoons, the fish landing on its piers.
public static class BoneThings
{
    static float U(int seed, int k, int salt) => BoneParts.U(seed, k, salt);

    public static void Censer(KitRecipe r, int seed)
    {
        for (int i = 0; i < 3; i++)
        {
            float a = 2.094f * i;
            BoneParts.Bowed(r, BoneParts.Oiled, new Vector3(Mathf.Cos(a) * 0.65f, -0.05f, Mathf.Sin(a) * 0.65f), new Vector3(-Mathf.Cos(a) * 0.18f, 2.35f, -Mathf.Sin(a) * 0.18f), new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f, 0.06f, 0.025f, 4);
        }
        BoneParts.Cord(r, new Vector3(0f, 2.05f, 0f), new Vector3(0f, 1.2f, 0f), 0.02f);
        BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0f, 1f, 0f), 0.44f, 0.22f);
        r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(0f, 1.27f, 0f), new Vector3(0.18f, 0.14f, 0.18f), Quaternion.identity);
        for (int i = 0; i < 3; i++) BoneParts.Slab(r, BoneParts.Dyed, new Vector3(0.12f * (i - 1), 1.72f, 0.02f * i), new Vector3(0.1f, 0.5f, 0.02f), Quaternion.Euler(0f, 0f, 6f * (i - 1)));
    }

    public static void HarpoonRack(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -0.9f, 0.9f })
        {
            BoneParts.Drum(r, BoneParts.OldBone, new Vector3(x, -0.1f, 0f), 0.5f, 0.45f, 0f, true);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, 0.2f, 0f), new Vector3(x * 0.94f, 1.45f, 0f), Vector3.right * x * 0.08f, 0.07f, 0.04f, 3);
        }
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-1.05f, 1.25f, 0f), new Vector3(1.05f, 1.28f, 0f), Vector3.zero, 0.06f, 0.05f, 2, KitPart.Beam);
        for (int i = 0; i < 5; i++)
        {
            float x = -0.68f + 0.34f * i;
            BoneParts.Bowed(r, CityLooks.OldLog, new Vector3(x, 0f, 0.42f), new Vector3(x + 0.03f, 2.5f + 0.2f * U(seed, i, 7581), -0.32f), Vector3.zero, 0.028f, 0.022f, 1);
            r.Add(SolidShape.Pyramid, BoneParts.Rib, new Vector3(x + 0.03f, 2.64f + 0.2f * U(seed, i, 7581), -0.37f), new Vector3(0.1f, 0.34f, 0.04f), Quaternion.Euler(-16f, 0f, 0f));
        }
    }

    public static void Boat(KitRecipe r, int seed, float length, bool oars, bool cargo)
    {
        const int stations = 9;
        float beam = length * 0.12f, deep = 0.72f;
        Vector3 At(int i, float up)
        {
            float t = i / (stations - 1f) * 2f - 1f, full = Mathf.Pow(Mathf.Max(0f, 1f - t * t), 0.62f), sheer = 0.52f * t * t * Mathf.Abs(t), keel = 0.36f * Mathf.Pow(Mathf.Abs(t), 3.2f);
            return new Vector3(beam * full * Mathf.Pow(up, 0.55f), Mathf.Lerp(keel, deep + sheer, up), t * length * 0.5f);
        }
        string plank = U(seed, 1, 7591) < 0.5f ? CityLooks.Tarred : CityLooks.OldPlank;
        const int strakes = 5;
        r.Begin(KitPart.Plank, plank);
        for (int side = -1; side <= 1; side += 2)
            for (int i = 1; i < stations; i++)
                for (int k = 0; k < strakes; k++)
                {
                    Vector3 M(int s, float u)
                    {
                        var p = At(s, u);
                        return new Vector3(p.x * side, p.y, p.z);
                    }
                    Vector3 a = M(i - 1, k / (float)strakes), b = M(i, k / (float)strakes), c = M(i, (k + 1f) / strakes), d = M(i - 1, (k + 1f) / strakes);
                    Vector3 along = ((b + c) - (a + d)) * 0.5f, up = ((c + d) - (a + b)) * 0.5f, mid = (a + b + c + d) * 0.25f;
                    if (up.magnitude < 0.01f) continue;
                    r.Add(SolidShape.Box, k == strakes - 1 ? BoneParts.Dyed : k == 0 ? CityLooks.OldPlank : plank, mid + Vector3.Cross(along, up).normalized * side * (0.012f * k), new Vector3(0.035f, up.magnitude + 0.05f, along.magnitude + 0.04f), Quaternion.LookRotation(along.normalized, up.normalized));
                }
        for (int i = 1; i < stations; i++)
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 a = At(i - 1, 1f), b = At(i, 1f);
                a.x *= side;
                b.x *= side;
                BoneParts.Bowed(r, BoneParts.Rib, a + Vector3.up * 0.03f, b + Vector3.up * 0.03f, Vector3.zero, 0.05f, 0.048f, 1, KitPart.Beam);
                if (i < stations - 1) BoneParts.Along(r, BoneParts.OldRib, new[] { new Vector3(0f, At(i, 0f).y + 0.06f, b.z), new Vector3(At(i, 0.4f).x * side * 0.9f, At(i, 0.4f).y + 0.03f, b.z), new Vector3(b.x * 0.94f, b.y, b.z) }, 0.04f, 0.03f);
            }
        foreach (int end in new[] { -1, 1 })
        {
            float z = end * length * 0.5f;
            BoneParts.Along(r, BoneParts.Rib, new[] { new Vector3(0f, 0.12f, z * 0.8f), new Vector3(0f, 0.42f, z * 0.97f), new Vector3(0f, 1.25f, z * 1.03f), new Vector3(0f, end > 0 ? 2.05f : 1.6f, z * 1.02f), new Vector3(0f, end > 0 ? 2.5f : 1.8f, z * 0.94f) }, 0.11f, 0.045f);
        }
        for (int i = 2; i < stations - 2; i++)
        {
            var p = At(i, 0.66f);
            BoneParts.Slab(r, CityLooks.OldPlank, new Vector3(0f, p.y, p.z + 0.2f), new Vector3(p.x * 2f, 0.05f, 0.3f), Quaternion.identity, KitPart.Plank);
        }
        if (oars) for (int i = 0; i < 4; i++) BoneParts.Bowed(r, CityLooks.OldLog, new Vector3(-0.35f + 0.2f * i, 0.8f + 0.03f * i, -length * 0.34f + 0.2f * i), new Vector3(-0.2f + 0.12f * i, 0.86f + 0.03f * i, length * 0.3f), Vector3.zero, 0.035f, 0.03f, 1);
        if (!cargo) return;
        BoneParts.Pot(r, new Vector3(0.2f, 0.4f, -0.6f), 0.5f, 0.55f, seed, true);
        BoneParts.Pot(r, new Vector3(-0.28f, 0.4f, -1.1f), 0.46f, 0.5f, seed + 1, true);
        BoneParts.Slab(r, BoneParts.Rye, new Vector3(0f, 0.65f, 1.2f), new Vector3(0.9f, 0.42f, 0.9f), Quaternion.Euler(0f, 12f, 0f));
    }

    public static void Rack(KitRecipe r, int seed, float length, float high, bool fish)
    {
        int bays = Mathf.Max(1, Mathf.RoundToInt(length / 2.7f));
        var h = new BoneHump(1.05f, high);
        for (int i = 0; i <= bays; i++) BoneParts.Pair(r, 0f, length * i / bays, h, 0.085f, 0.5f, seed + i, i % 2 == 0 ? BoneParts.Rib : BoneParts.OldRib, BoneParts.OldBone, 0.24f, 5);
        foreach (float y in fish ? new[] { high * 0.5f, high * 0.78f } : new[] { high * 0.72f, high + 0.02f })
            foreach (float s in y > high ? new[] { 0f } : new[] { -1f, 1f })
            {
                float x = s * (h.HalfAt(Mathf.Min(y, high)) + 0.05f);
                BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(x, y, -0.25f), new Vector3(x, y, length + 0.25f), Vector3.zero, 0.04f, 0.035f, bays, KitPart.Beam);
                if (!fish) BoneParts.Fronds(r, new Vector3(x + s * 0.04f, y, 0f), new Vector3(x + s * 0.04f, y, length), y > high ? 1.3f : 1.05f, seed + (int)(s * 3f + y * 7f), Standing.Middle, 0.84f);
                else
                    for (int i = 0; i < length / 0.3f; i++)
                        if (U(seed, i + (int)(s * 50f + y * 90f), 7601) < 0.82f) BoneParts.Split(r, new Vector3(x, y - 0.03f, 0.15f + 0.3f * i), 0.55f + 0.2f * U(seed, i, 7603), 90f, seed + i);
            }
    }

    public static void RibStack(KitRecipe r, int seed)
    {
        for (int k = 0; k < 3; k++) BoneParts.Drum(r, BoneParts.OldBone, new Vector3(0f, -0.05f, -2f + 2f * k), 0.5f, 0.28f, 40f * k, true);
        for (int layer = 0; layer < 3; layer++)
            for (int i = 0; i < 5 - layer; i++)
            {
                float x = (i - (4 - layer) * 0.5f) * 0.36f;
                BoneParts.Bowed(r, U(seed, layer * 5 + i, 7611) < 0.3f ? BoneParts.OldRib : BoneParts.Rib, new Vector3(x, 0.36f + 0.24f * layer, -2.6f + 0.3f * U(seed, layer * 5 + i, 7613)), new Vector3(x + 0.05f, 0.36f + 0.24f * layer, 2.4f + 0.5f * U(seed, layer * 5 + i, 7615)), Vector3.up * 0.16f, 0.14f, 0.07f, 4);
            }
    }

    public static void BoneHeap(KitRecipe r, int seed)
    {
        for (int i = 0; i < 11; i++)
        {
            float a = 2.4f * i, off = 0.36f * Mathf.Sqrt(i), size = 0.5f + 0.25f * U(seed, i, 7621), up = 0.55f * Mathf.Max(0f, 1f - off);
            BoneParts.EndOn(r, U(seed, i, 7623) < 0.35f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(Mathf.Cos(a) * off, size * 0.34f + up, Mathf.Sin(a) * off), size, size * 0.8f, Quaternion.Euler(70f * U(seed, i, 7625), 80f * i, 0f));
        }
    }

    public static void BaleenRow(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -1.5f, 1.5f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, -0.2f, 0.1f), new Vector3(x, 1.5f, 0f), Vector3.zero, 0.07f, 0.05f, 1);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-1.7f, 1.3f, 0f), new Vector3(1.7f, 1.33f, 0f), Vector3.zero, 0.055f, 0.045f, 2, KitPart.Beam);
        for (int i = 0; i < 12; i++)
        {
            if (U(seed, i, 7631) < 0.12f) continue;
            float high = 1.8f + 0.7f * U(seed, i, 7633);
            BoneParts.Slab(r, U(seed, i, 7635) < 0.3f ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(-1.4f + 0.255f * i, high * 0.49f, -0.16f), new Vector3(0.21f, high, 0.03f), Quaternion.Euler(9f, 0f, 3f * KitNoise.Hash(seed, i, 7637)));
        }
    }

    public static void Pots(KitRecipe r, int seed, int n)
    {
        for (int i = 0; i < n; i++)
        {
            float a = 2.4f * i + seed, off = 0.42f * Mathf.Sqrt(i);
            BoneParts.Pot(r, new Vector3(Mathf.Cos(a) * off, -0.03f, Mathf.Sin(a) * off), 0.42f + 0.18f * U(seed, i, 7643), 0.45f + 0.35f * U(seed, i, 7645), seed + i, U(seed, i, 7647) < 0.5f);
        }
    }

    public static void Baskets(KitRecipe r, int seed)
    {
        for (int i = 0; i < 3; i++) BoneParts.Basket(r, new Vector3(0.62f * i - 0.6f, 0f, 0.35f * (i % 2)), 0.5f + 0.12f * U(seed, i, 7651), 0.32f + 0.12f * U(seed, i, 7653), seed + i, i == 0 ? BoneParts.SplitFish : i == 1 ? BoneParts.NewKelp : null);
    }

    public static void Nets(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.Net);
        for (int i = 0; i < 4; i++) r.Add(SolidShape.Dome, CityLooks.Net, new Vector3(0.24f * Mathf.Cos(i * 2.2f), 0.09f + 0.05f * i, 0.2f * Mathf.Sin(i * 2.2f)), new Vector3(1.0f - 0.18f * i, 0.2f, 0.8f - 0.13f * i), Quaternion.Euler(0f, 40f * i, 5f));
        for (int i = 0; i < 16; i++)
        {
            float a = 23f * i, reach = 0.3f + 0.24f * U(seed, i, 7655);
            Vector3 Lie(float turn, float up) => new(Mathf.Cos(turn * Mathf.Deg2Rad) * reach, up, Mathf.Sin(turn * Mathf.Deg2Rad) * reach * 0.8f);
            BoneParts.Cord(r, Lie(a, 0.13f + 0.1f * U(seed, i, 7657)), Lie(a + 95f + 50f * U(seed, i, 7659), 0.14f + 0.12f * U(seed, i, 7661)), 0.032f);
        }
        for (int i = 0; i < 5; i++) BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0.56f * Mathf.Cos(i * 1.4f), 0f, 0.5f * Mathf.Sin(i * 1.4f)), 0.17f, 0.12f);
    }

    public static void Planks(KitRecipe r, int seed)
    {
        foreach (float z in new[] { -1.1f, 1.1f }) BoneParts.Drum(r, BoneParts.OldBone, new Vector3(0f, -0.05f, z), 0.44f, 0.25f, 0f, true);
        for (int layer = 0; layer < 4; layer++)
            for (int i = 0; i < 4; i++) BoneParts.Slab(r, (layer + i) % 3 == 0 ? CityLooks.OldPlank : CityLooks.WornPlank, new Vector3((i - 1.5f) * 0.27f, 0.25f + 0.075f * layer, 0.12f * KitNoise.Hash(seed, layer * 4 + i, 7661)), new Vector3(0.25f, 0.06f, 3.9f), Quaternion.Euler(0f, 0.8f * KitNoise.Hash(seed, layer, 7663), 0f), KitPart.Plank);
    }

    public static void Bales(KitRecipe r, int seed)
    {
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(i < 3 ? 0.78f * (i - 1) : 0.1f, i < 3 ? 0.27f : 0.76f, 0.08f * i);
            BoneParts.Slab(r, i == 1 ? BoneParts.Baleen : i == 3 ? BoneParts.OldRye : BoneParts.Rye, at, new Vector3(0.7f, 0.5f, 0.95f), Quaternion.Euler(0f, 9f * KitNoise.Hash(seed, i, 7671), 0f));
            foreach (float z in new[] { -0.25f, 0.25f }) BoneParts.Slab(r, CityLooks.Rope, at + Vector3.forward * z, new Vector3(0.73f, 0.53f, 0.04f), Quaternion.Euler(0f, 9f * KitNoise.Hash(seed, i, 7671), 0f));
        }
    }

    public static void Midden(KitRecipe r, int seed)
    {
        r.Add(SolidShape.Dome, BoneParts.Shingle, new Vector3(0f, 0.2f, 0f), new Vector3(3f, 0.6f, 2.2f), Quaternion.identity);
        for (int i = 0; i < 7; i++) BoneParts.EndOn(r, BoneParts.OldBone, new Vector3(1.0f * Mathf.Cos(i * 1.9f), 0.32f, 0.75f * Mathf.Sin(i * 1.9f)), 0.3f + 0.2f * U(seed, i, 7681), 0.26f, Quaternion.Euler(40f * U(seed, i, 7683), 70f * i, 0f));
        for (int i = 0; i < 3; i++) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(-0.9f + 0.4f * i, 0.4f, -0.8f), new Vector3(0.5f + 0.3f * i, 0.55f, 0.8f), Vector3.up * 0.25f, 0.07f, 0.03f, 3);
    }

    public static void RyePot(KitRecipe r, int seed)
    {
        BoneParts.Drum(r, U(seed, 1, 7691) < 0.4f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(0f, -0.05f, 0f), 0.5f + 0.12f * U(seed, 2, 7693), 0.42f, 60f * U(seed, 3, 7695), true);
        r.Begin(KitPart.Panel, BoneParts.Rye);
        for (int i = 0; i < 11; i++)
        {
            float a = 2.4f * i, high = 0.45f + 0.4f * U(seed, i, 7697);
            r.Add(SolidShape.Pyramid, i % 3 == 0 ? BoneParts.OldRye : BoneParts.Rye, new Vector3(0.1f * Mathf.Cos(a), 0.35f + high * 0.5f, 0.1f * Mathf.Sin(a)), new Vector3(0.05f, high, 0.02f), Quaternion.Euler(20f * Mathf.Sin(a), 57f * i, -20f * Mathf.Cos(a)));
        }
    }

    public static void Plant(KitRecipe r, int seed, bool kale)
    {
        r.Begin(KitPart.Panel, BoneParts.Kelp);
        int n = kale ? 6 : 7;
        for (int i = 0; i < n; i++)
        {
            float a = 360f * i / n + 40f * U(seed, i, 7741), high = kale ? 0.34f : 0.55f + 0.3f * U(seed, i, 7743);
            var by = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(kale ? 48f : 14f, 0f, 0f);
            r.Add(SolidShape.Pyramid, kale ? CityLooks.Turf : i % 3 == 0 ? BoneParts.OldRye : BoneParts.Rye, by * new Vector3(0f, high * 0.5f, 0.02f), new Vector3(kale ? 0.22f : 0.05f, high, 0.025f), by);
        }
    }

    public static void FishLanding(KitRecipe r, int seed, float length, Func<Vector2, float> below)
    {
        for (float z = 0.6f; z < length; z += 3.3f)
            foreach (float s in new[] { -1.4f, 1.4f })
            {
                float foot = below(new Vector2(s, z));
                for (float y = foot - 0.3f; y < -0.35f; y += 0.42f) BoneParts.Drum(r, U(seed, (int)(z * 7f + y * 3f + s), 7511) < 0.4f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(s, Mathf.Min(y, -0.62f), z), 0.7f, 0.44f, 40f * y, true);
                if (s > 0f) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-2f, -0.2f, z), new Vector3(2f, -0.2f, z), Vector3.zero, 0.13f, 0.11f, 2, KitPart.Beam);
            }
        foreach (float s in new[] { -1.4f, 0f, 1.4f }) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(s, -0.13f, -0.2f), new Vector3(s, -0.13f, length), Vector3.zero, 0.09f, 0.08f, 5, KitPart.Beam);
        for (int i = 0; i < 74; i++)
        {
            float z = length * i / 74f, more = 0.18f * U(seed, i, 7513);
            BoneParts.Slab(r, U(seed, i, 7515) < 0.4f ? BoneParts.OldRib : BoneParts.Rib, new Vector3(0.1f * KitNoise.Hash(seed, i, 7517), -0.03f, z + 0.12f), new Vector3(3.7f + more, 0.09f, 0.235f), Quaternion.Euler(0f, 1.6f * KitNoise.Hash(seed, i, 7519), 0f), KitPart.Decking);
        }
        for (int i = 0; i < 5; i++) BoneParts.Slab(r, BoneParts.OldBone, new Vector3(0f, -0.14f - 0.16f * i, -0.2f - 0.36f * i), new Vector3(2.8f, 0.24f, 0.44f), Quaternion.identity, KitPart.Stair);
        foreach (float z in new[] { 12.5f, 15.2f, 17.9f })
        {
            var h = new BoneHump(1.6f, 2.7f);
            BoneParts.Pair(r, 0f, z, h, 0.09f, 0.45f, seed + (int)z, BoneParts.Rib, footHigh: 0f, steps: 5);
        }
        foreach (float y in new[] { 1.75f, 2.25f })
            foreach (float s in new[] { -1f, 1f })
            {
                float at = s * (new BoneHump(1.6f, 2.7f).HalfAt(y) - 0.12f);
                BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(at, y, 12.3f), new Vector3(at, y, 18.1f), Vector3.zero, 0.035f, 0.03f, 2, KitPart.Beam);
                if (y > 2f || s < 0f) for (int i = 0; i < 15; i++) if (U(seed, i + (int)(y * 9f + s * 40f), 7521) < 0.8f) BoneParts.Split(r, new Vector3(at, y - 0.03f, 12.6f + 0.36f * i), 0.62f + 0.16f * U(seed, i, 7523), 90f, seed + i);
            }
        BoneLandingKit.Counter(r, new Vector3(-1f, 0f, 8.2f), 90f, 2.2f, seed);
        for (int i = 0; i < 6; i++) BoneParts.Slab(r, BoneParts.SplitFish, new Vector3(-1f, 0.88f + 0.02f * i, 7.4f + 0.3f * i), new Vector3(0.5f, 0.06f, 0.14f), Quaternion.Euler(0f, 24f * KitNoise.Hash(seed, i, 7525), 0f));
        BoneParts.Basket(r, new Vector3(-1.1f, 0f, 10.1f), 0.62f, 0.42f, seed, BoneParts.SplitFish);
        BoneParts.Basket(r, new Vector3(1.35f, 0f, 6.8f), 0.55f, 0.4f, seed + 1);
        BoneParts.Pot(r, new Vector3(1.4f, 0f, 9f), 0.6f, 0.62f, seed + 2);
        foreach (float z in new[] { length - 0.4f, 11f }) BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(1.6f, 0f, z), 0.46f, 0.62f, 20f, true);
    }
}
