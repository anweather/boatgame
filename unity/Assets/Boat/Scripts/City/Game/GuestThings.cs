using System.Collections.Generic;
using UnityEngine;

// What the singers brought, standing in the home village where it is of use (behind -song-in-pieces; HomeGuests has the places), each round its own foot, and older by the days since it came: a nest that has eggs in it from the third morning and six hens about it that scratch and walk and sleep in a row (HenAt); a bell on two posts; seedlings that grow taller in their pots; a keel that gets a rib a day; a hive on a stump; the salt cask with fish laid by it; the reed in a small frame, its cloth longer every day; the fine net on its poles; the pot with its fire. Plain recipes of the building kit (KitRecipe), so the core can draw and count them.
public static class GuestThings
{
    public const int Hens = 6, EggsFrom = 2, MostRibs = 7;
    public const float BellHigh = 1.55f, HenHigh = 0.34f, HensRoam = 2.1f, EggsGone = 13f, FogRingsEvery = 9f;

    static float U(int k, int salt) => Seeded.Unit(1628, k, salt);

    static Quaternion Turned(float y, float x = 0f, float z = 0f) => Quaternion.Euler(x, y, z);

    public static int Eggs(int daysHere, float hour) => daysHere < EggsFrom || hour >= EggsGone ? 0 : 2 + (daysHere + (int)(U(daysHere, 1) * 2f)) % 3;

    public static KitRecipe Of(SingersThing thing, int daysHere, float hour = 8f)
    {
        var r = KitRecipe.Made("plain", "what a guest brought: " + thing, 1f, 1f);
        switch (thing)
        {
            case SingersThing.Hens: Nest(r, Eggs(daysHere, hour)); break;
            case SingersThing.Bell: Bell(r); break;
            case SingersThing.Seedlings: Seedlings(r, daysHere); break;
            case SingersThing.Moulds: Keel(r, daysHere); break;
            case SingersThing.Bees: Hive(r); break;
            case SingersThing.Salt: Salt(r); break;
            case SingersThing.Reed: Reed(r, daysHere); break;
            case SingersThing.Net: Net(r); break;
            default: FirePot(r); break;
        }
        return r;
    }

    static void Nest(KitRecipe r, int eggs)
    {
        r.Add(SolidShape.Round, CityLooks.Plait, new Vector3(0f, 0.12f, 0f), new Vector3(0.56f, 0.24f, 0.56f), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.HomeStraw, new Vector3(0f, 0.225f, 0f), new Vector3(0.47f, 0.05f, 0.47f), Quaternion.identity);
        for (int k = 0; k < eggs; k++) r.Add(SolidShape.Dome, CityLooks.OldBone, new Vector3(0.09f * Mathf.Cos(k * 2.1f), 0.25f, 0.09f * Mathf.Sin(k * 2.1f)), new Vector3(0.05f, 0.05f, 0.062f), Turned(k * 70f));
    }

    static void Bell(KitRecipe r)
    {
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * 0.55f, -0.2f, 0f), new Vector3(s * 0.45f, BellHigh + 0.3f, 0f), 0.1f);
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(-0.65f, BellHigh + 0.22f, 0f), new Vector3(0.65f, BellHigh + 0.22f, 0f), 0.09f);
        r.Add(SolidShape.Dome, CityLooks.Bronze, new Vector3(0f, BellHigh, 0f), new Vector3(0.34f, 0.3f, 0.34f), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.Bronze, new Vector3(0f, BellHigh - 0.17f, 0f), new Vector3(0.42f, 0.07f, 0.42f), Quaternion.identity);
        HomeParts.Bar(r, CityLooks.Rope, new Vector3(0f, BellHigh - 0.18f, 0f), new Vector3(0.05f, 0.75f, 0.03f), 0.025f);
    }

    static void Seedlings(KitRecipe r, int days)
    {
        float grown = Mathf.Clamp01(0.25f + days * 0.13f);
        for (int k = 0; k < 7; k++)
        {
            var at = new Vector3(-0.78f + 0.26f * k, 0f, 0.05f * (U(k, 2) - 0.5f));
            float high = 0.14f + 0.03f * U(k, 3), tall = (0.12f + 0.42f * grown) * (0.75f + 0.5f * U(k, 4));
            r.Add(SolidShape.Round, CityLooks.Clay, at + Vector3.up * high * 0.5f, new Vector3(0.19f, high, 0.19f), Quaternion.identity);
            HomeParts.Bar(r, CityLooks.LeafDeep, at + Vector3.up * high, at + new Vector3(0.03f, high + tall, 0f), 0.02f);
            for (int l = 0; l < 2 + Mathf.RoundToInt(3f * grown); l++) r.Add(SolidShape.Smooth, l % 2 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, at + new Vector3(0f, high + tall * (0.5f + 0.13f * l), 0f) + Turned(l * 137f + k * 40f) * new Vector3(0f, 0f, 0.06f + 0.05f * grown), new Vector3(0.06f, 0.015f, 0.12f + 0.1f * grown), Turned(l * 137f + k * 40f, -18f));
        }
    }

    static void Keel(KitRecipe r, int days)
    {
        for (int k = -1; k <= 1; k++) r.Add(SolidShape.Box, CityLooks.Drift, new Vector3(0f, 0.09f, k * 1.1f), new Vector3(0.7f, 0.18f, 0.18f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.FreshPlank, new Vector3(0f, 0.25f, 0f), new Vector3(0.1f, 0.14f, 3f), Quaternion.identity);
        for (int k = 0; k < Mathf.Min(MostRibs, days); k++)
        {
            float z = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 0.4f, wide = 0.55f * (1f - 0.45f * Mathf.Abs(z) / 1.3f);
            foreach (float s in new[] { -1f, 1f })
            {
                HomeParts.Bar(r, CityLooks.FreshPlank, new Vector3(0f, 0.32f, z), new Vector3(s * wide, 0.46f, z), 0.05f);
                HomeParts.Bar(r, CityLooks.FreshPlank, new Vector3(s * wide, 0.45f, z), new Vector3(s * wide * 1.12f, 0.8f, z), 0.045f);
            }
        }
    }

    static void Hive(KitRecipe r)
    {
        r.Add(SolidShape.Round, CityLooks.OldLog, new Vector3(0f, 0.25f, 0f), new Vector3(0.44f, 0.5f, 0.44f), Quaternion.identity);
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Round, k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.Plait, new Vector3(0f, 0.56f + 0.1f * k, 0f), new Vector3(0.46f - 0.07f * k, 0.12f, 0.46f - 0.07f * k), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.Opening, new Vector3(0f, 0.55f, 0.226f), new Vector3(0.09f, 0.04f, 0.02f), Quaternion.identity);
    }

    static void Salt(KitRecipe r)
    {
        r.Add(SolidShape.Round, CityLooks.OldPlank, new Vector3(0f, 0.36f, 0f), new Vector3(0.5f, 0.72f, 0.5f), Quaternion.identity);
        foreach (float y in new[] { 0.14f, 0.58f }) r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, y, 0f), new Vector3(0.53f, 0.05f, 0.53f), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.SaltWhite, new Vector3(0f, 0.74f, 0f), new Vector3(0.42f, 0.08f, 0.42f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.Mat, new Vector3(0.72f, 0.02f, 0f), new Vector3(0.7f, 0.03f, 0.9f), Turned(8f));
        for (int k = 0; k < 4; k++)
        {
            var fish = new Vector3(0.5f + 0.14f * k, 0.06f, 0.02f * k);
            r.Add(SolidShape.Smooth, CityLooks.Stockfish, fish, new Vector3(0.1f, 0.04f, 0.3f), Turned(4f * k));
            r.Add(SolidShape.Pyramid, CityLooks.Stockfish, fish - Vector3.forward * 0.17f, new Vector3(0.09f, 0.08f, 0.02f), Turned(4f * k, 90f));
        }
    }

    static void Reed(KitRecipe r, int days)
    {
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * 0.45f, 0f, 0f), new Vector3(s * 0.45f, 1.2f, -0.12f), 0.06f);
        foreach (float y in new[] { 0.22f, 1.12f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(-0.52f, y, -0.11f * y), new Vector3(0.52f, y, -0.11f * y), 0.05f);
        float woven = Mathf.Min(0.82f, 0.1f + 0.12f * days);
        r.Add(SolidShape.Box, CityLooks.Woad, new Vector3(0f, 0.24f + woven * 0.5f, -0.1f), new Vector3(0.72f, woven, 0.02f), Turned(0f, -6f));
        r.Add(SolidShape.Box, CityLooks.DarkWood, new Vector3(0f, 0.28f + woven, -0.1f), new Vector3(0.84f, 0.09f, 0.03f), Turned(0f, -6f));
    }

    static void Net(KitRecipe r)
    {
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Pole, new Vector3(s * 0.95f, -0.2f, 0f), new Vector3(s * 0.88f, 1.45f, 0f), 0.06f);
        HomeParts.Bar(r, CityLooks.Pole, new Vector3(-1f, 1.4f, 0f), new Vector3(1f, 1.4f, 0f), 0.05f);
        r.Add(SolidShape.Box, CityLooks.Net, new Vector3(0f, 0.86f, 0.03f), new Vector3(1.6f, 1.04f, 0.02f), Quaternion.identity);
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Smooth, CityLooks.OldLog, new Vector3(-0.7f + 0.35f * k, 0.34f, 0.04f), new Vector3(0.07f, 0.07f, 0.07f), Quaternion.identity);
    }

    static void FirePot(KitRecipe r)
    {
        r.Add(SolidShape.Round, CityLooks.Stone, new Vector3(0f, 0.08f, 0f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Clay, new Vector3(0f, 0.32f, 0f), new Vector3(0.4f, 0.36f, 0.4f), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.Soot, new Vector3(0f, 0.5f, 0f), new Vector3(0.26f, 0.05f, 0.26f), Quaternion.identity);
        r.Add(SolidShape.Cone, CityLooks.HomeFlameLow, new Vector3(0f, 0.6f, 0f), new Vector3(0.13f, 0.18f, 0.13f), Quaternion.identity);
    }

    public static KitRecipe Hen(int k)
    {
        var r = KitRecipe.Made("plain", "a hen", 0.4f, 0.4f);
        string body = (k % 3) switch { 0 => CityLooks.OldOchre, 1 => CityLooks.OldBone, _ => CityLooks.DarkWood };
        r.Add(SolidShape.Smooth, body, new Vector3(0f, 0.19f, -0.02f), new Vector3(0.17f, 0.17f, 0.27f), Turned(0f, -12f));
        r.Add(SolidShape.Smooth, body, new Vector3(0f, 0.26f, -0.15f), new Vector3(0.05f, 0.16f, 0.12f), Turned(0f, -35f));
        r.Add(SolidShape.Smooth, body, new Vector3(0f, 0.31f, 0.11f), new Vector3(0.08f, 0.13f, 0.09f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.Madder, new Vector3(0f, 0.385f, 0.11f), new Vector3(0.015f, 0.04f, 0.06f), Quaternion.identity);
        r.Add(SolidShape.Cone, CityLooks.Saffron, new Vector3(0f, 0.32f, 0.17f), new Vector3(0.025f, 0.05f, 0.025f), Turned(0f, 90f));
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Saffron, new Vector3(s * 0.04f, 0f, 0f), new Vector3(s * 0.04f, 0.13f, 0f), 0.014f);
        return r;
    }

    public static (Vector2 off, float turn, float pecks) HenAt(int k, float t, float hour)
    {
        if (hour < 5.6f || hour > 18.4f) return (new Vector2(-0.6f + 0.2f * k, -0.75f), 180f, 0f);
        const float goes = 11f;
        float shifted = t / goes + U(k, 5);
        int leg = Mathf.FloorToInt(shifted);
        Vector2 Spot(int n)
        {
            float a = U(k * 97 + n, 6) * 2f * Mathf.PI, far = 0.55f + (HensRoam - 0.55f) * Mathf.Sqrt(U(k * 97 + n, 7));
            return new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * far;
        }
        Vector2 from = Spot(leg), to = Spot(leg + 1);
        float into = (shifted - leg) * goes, walks = (to - from).magnitude / 0.45f, u = Mathf.Clamp01(into / Mathf.Max(0.1f, walks));
        float turn = Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg, pecks = into > walks ? Mathf.Clamp01(Mathf.Sin((into - walks) * 5f + k)) : 0f;
        return (Vector2.Lerp(from, to, u), turn, pecks);
    }

    public static bool FogRings(GuestPlace bell, LivePerson founder, DaySky sky, float t, float hour) =>
        sky != null && sky.At(hour) == TalkSign.Fog && founder.StayAt(t) is { Walks: false } s && s.post.place == HomeGuests.PlaceOf(bell);

    public static List<(int hut, HomeAge age)> InTheStorm(IEnumerable<GuestPlace> places)
    {
        var all = new List<(int, HomeAge)>();
        foreach (var g in places) all.Add((g.hut, Singers.Of(g.kind).age switch { AgeBand.Child => HomeAge.Child, AgeBand.Old => HomeAge.Old, _ => HomeAge.Grown }));
        return all;
    }
}
