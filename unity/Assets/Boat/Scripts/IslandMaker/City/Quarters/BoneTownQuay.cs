using System.Linq;
using UnityEngine;
using static BoneTownParts;

// The bone town's water side: the quay, the jaws one sails in between, its boats, the cargo on it, those who listen to the sea, and its birds.
public static class BoneTownQuay
{
    public static void Quay(BoneLaying l)
    {
        float west = BoneLandingGround.QuayWest - 1f, east = BoneLandingGround.QuayEast + 1f, face = BoneLandingGround.QuayFace, top = BoneLandingWays.Quay.height;
        for (float x = west; x < east - 0.1f; x += 8f)
        {
            float wide = Mathf.Min(8f, east - x);
            l.Put("the quay's face", x, face + 0.2f, 0f, (r, seed) =>
            {
                BoneSkin.Wall(r, new Vector3(wide, 0f, 0f), new Vector3(0f, 0f, 0f), BoneLandingGround.Dredged - top, 0.08f, seed, 0.82f, 1f);
                for (float k = 0.5f; k < wide; k += 1.05f)
                    if (U(seed, (int)(k * 9f), 9101) > 0.16f) BoneSkin.Drum(r, new Vector3(k, -0.05f, -0.2f), 0.7f, 0.34f + 0.1f * U(seed, (int)(k * 9f), 9103), seed + (int)(k * 9f));
            }, level: top);
        }
        l.Put("quay steps", 219f, face + 0.7f, 0f, (r, seed) =>
        {
            for (int i = 0; i < 9; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneSkin.Grey : BoneSkin.Moss, new Vector3(0f, -0.2f * (i + 1f) - 0.6f, 0.35f + 0.32f * i), new Vector3(2.2f, 1.25f, 0.36f), Quaternion.identity, KitPart.Stair);
        }, level: top);
        foreach (float x in new[] { 205f, 213f, 225.5f, 234f, 242f, 250f, 258f })
        {
            l.taken.Add((new Vector2(x, face - 1.1f), 0.5f));
            l.Put("bone bollard", x, face - 1.1f, 40f * x, (r, seed) =>
            {
                BoneSkin.Rib(r, new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0.05f, 0.85f, 0f) }, 0.17f, 0.13f, seed, BoneSkin.Grey);
                BoneSkin.Drum(r, new Vector3(0.05f, 0.78f, 0f), 0.56f, 0.28f, seed);
                BoneSkin.Drum(r, new Vector3(0.03f, 0.3f, 0f), 0.42f, 0.24f, seed, CityLooks.Rope);
            }, near: true);
        }
        l.taken.Add((new Vector2(170f, 279f), 2.4f));
        l.taken.Add((new Vector2(170f, 285f), 2.4f));
        l.Put("the fish landing", 170f, 274.5f, 0f, (r, seed) => BoneThings.FishLanding(r, seed, 21f, p => l.High(new Vector2(170f + p.x, 274.5f + p.y)) - 1.95f), level: 1.95f);
        foreach (var (x, z, turn, what) in new[] { (209f, 277.5f, 95f, 0), (237.6f, 278f, 20f, 0), (252f, 278.6f, 70f, 1), (246f, 275.4f, 10f, 2), (217f, 279.5f, 0f, 1), (241f, 281f, 60f, 3), (205.6f, 270.4f, 0f, 1), (256f, 272f, 15f, 0), (233.6f, 279.6f, 0f, 1), (222.6f, 280.6f, 70f, 3), (260f, 278.6f, 90f, 2), (201.4f, 275f, 84f, 2) })
            l.Loose("the quay's goods", x, z, turn, what is 2 ? 1.5f : 1f, (r, seed) => Small(r, seed, what switch { 0 => "bales", 1 => "pots", 2 => "planks", _ => "nets" }));
    }

    public const float SeaGateX = 209f, SeaGateZ = 322f, SeaGateHalf = 14.5f, SeaGateHigh = 29f;

    public static void SeaGate(BoneLaying l) => l.Put("the sea gate", SeaGateX, SeaGateZ, 0f, (r, seed) =>
    {
        foreach (int s in new[] { -1, 1 })
        {
            float half = SeaGateHalf;
            BoneSkin.Rib(r, new[] { new Vector3(s * (half - 0.6f), -7f, 0f), new Vector3(s * (half + 0.8f), 0f, 0f), new Vector3(s * (half + 2.4f), 7f, 0.1f), new Vector3(s * (half + 1.8f), 14.5f, 0.2f * s), new Vector3(s * (half - 2.6f), 21.6f, 0.4f * s), new Vector3(s * 5.4f, 26.8f, 0.5f * s), new Vector3(-s * 0.8f, SeaGateHigh, 0.6f * s), new Vector3(-s * 5f, SeaGateHigh + 3.6f, 0.6f * s) }, 1.7f, 0.42f, seed + s, BoneSkin.Ivory, 0.2f, 10, 24);
            for (int k = 0; k < 5; k++) BoneSkin.Drum(r, new Vector3(s * (half + 0.6f) + 2.1f * Mathf.Cos(k * 1.26f), -1.6f + 0.25f * (k % 2), 2.1f * Mathf.Sin(k * 1.26f)), 2.4f, 2f, seed + k, k % 2 == 0 ? BoneSkin.Moss : BoneSkin.Grey);
            BoneSkin.Lamp(r, new Vector3(s * (half - 1.4f), 9.2f, 0f), 2.2f, seed, 3.6f, false, 0.5f);
            BoneSkin.Rib(r, new[] { new Vector3(s * (half + 1.6f), 9.4f, 0f), new Vector3(s * (half - 1.4f), 9.3f, 0f) }, 0.2f, 0.12f, seed);
            foreach (bool back in new[] { false, true })
                new Grown(r).Sheet(2, 5, (i, j) => new Vector3(s * (half - 0.4f - 1.1f * i), 8.9f - 1.05f * j, 0.15f * Mathf.Sin(i * 1.7f + j)), (_, j) => j == 3 ? BoneSkin.Ivory : BoneSkin.Ochre, false, back);
        }
        BoneParts.Gull(r, new Vector3(-4.8f, SeaGateHigh + 3.4f, 0f), 160f, seed);
        BoneParts.Gull(r, new Vector3(4.8f, SeaGateHigh + 3.4f, 0f), 60f, seed + 1);
    }, level: 0f);

    public static void Boats(BoneLaying l)
    {
        foreach (var (x, z, turn, length, cargo) in new[] { (212f, 286.8f, 88f, 8.6f, true), (229.5f, 287f, 93f, 9f, false), (229f, 290f, 86f, 8.4f, true), (246.5f, 286.9f, 91f, 8.8f, false), (175.4f, 291f, 12f, 8f, false), (256f, 300f, 40f, 8.6f, false), (219f, 341f, 170f, 9f, true) })
            l.Put("whale boat, afloat", x, z, turn, (r, seed) => BoneThings.Boat(r, seed, length, true, cargo), level: -0.32f);
        foreach (var (x, z, turn, length) in new[] { (184f, 280.6f, 8f, 8.4f), (190.5f, 281f, -6f, 8f), (122f, 289f, 22f, 8f), (276f, 279.6f, 14f, 7.6f), (313f, 281f, -12f, 8f) })
        {
            l.taken.Add((new Vector2(x, z), 3f));
            l.Put("whale boat, drawn up", x, z, turn, (r, seed) =>
            {
                BoneThings.Boat(r, seed, length, U(seed, 3, 9151) < 0.5f, false);
                foreach (float s in new[] { -1f, 1f }) foreach (float at in new[] { -1.8f, 1.6f }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(s * 1.5f, -0.45f, at), new Vector3(s * 0.85f, 0.5f, at), 0.06f);
            }, up: 0.12f);
        }
    }

    public static void Listening(BoneLaying l)
    {
        var hall = BoneLanding.Houses.First(h => h.kit is BoneLandingKit.RibHall);
        for (int i = 0; i < 11; i++)
        {
            float a = (i - 5f) * 0.29f, reach = 13.5f + 1.2f * (i % 2);
            var p = hall.at - hall.Front * (hall.deep * 0.5f - 8f + reach * Mathf.Cos(a)) + hall.Across * (reach * 1.1f * Mathf.Sin(a));
            l.Loose("a listener's rib", p.x, p.y, Heading(hall.Front) + a * Mathf.Rad2Deg, 0.7f, (r, seed) =>
            {
                float high = 3.4f + 1.9f * U(seed, 1, 9411);
                BoneSkin.Drum(r, new Vector3(0f, -0.3f, 0f), 0.95f, 0.6f, seed, i % 3 == 0 ? BoneSkin.Moss : null);
                BoneSkin.Rib(r, new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, high * 0.4f, -0.35f), new Vector3(0f, high * 0.8f, -0.05f), new Vector3(0f, high, 0.55f) }, 0.17f, 0.06f, seed, null, 0.2f);
                foreach (bool back in new[] { false, true }) new Grown(r).Sheet(2, 4, (u, v) => new Vector3((u / 2f - 0.5f) * 0.42f, high * 0.84f - 0.42f * v, 0.12f + 0.05f * Mathf.Sin(u + v * 1.3f)), (_, v) => v == 1 ? CityLooks.Linen : BoneSkin.Ochre, false, back);
                if (i % 2 == 0) BoneSkin.Lamp(r, new Vector3(0.62f, 0.32f, 0.3f), 0f, seed, 1f, false, 0.35f);
            }, false);
        }
    }

    public static void Cargo(BoneLaying l)
    {
        int n = 0;
        foreach (var (x, z, what) in new[] { (233.6f, 272.4f, "bales"), (235f, 270.8f, "few pots"), (222.6f, 273.4f, "nets"), (221.4f, 270.9f, "baskets"), (237.8f, 273.6f, "ribs"), (239.8f, 267.6f, "baskets"), (185.4f, 267.4f, "bales"), (158f, 268.6f, "baleen"), (176f, 268.4f, "few pots"), (173.6f, 276f, "nets"), (166f, 267.8f, "planks"), (164.6f, 276.4f, "heap") })
        {
            int turn = 47 * n++;
            l.Loose(what, x, z, turn, what is "ribs" ? 1.9f : 0.95f, (r, seed) => Small(r, seed, what));
        }
    }

    public static void Birds(BoneLaying l)
    {
        foreach (var (x, z, up, turn) in new[] { (212f, 283.9f, 0.4f, 20f), (228.8f, 283.9f, 0.4f, 190f), (251f, 283.9f, 0.4f, 80f), (208.4f, 280.2f, 0f, 130f), (168.6f, 293f, 0.05f, 40f), (171f, 290.5f, 0.04f, 200f) })
            l.Put("a gull", x, z, turn, (r, seed) => BoneParts.Gull(r, Vector3.zero, 0f, seed), up: up, level: z > 288f ? 1.95f : 1.6f, near: true);
    }
}
