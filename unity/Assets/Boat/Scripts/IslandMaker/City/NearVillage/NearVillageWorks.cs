using System.Collections.Generic;
using UnityEngine;

// What stands between the near village's houses, as recipes in the village's own frame (VillageLayer): the red fish over the beach; the way up edged with white shells; the web, a shade net knotted between six posts over the fire; the stall that sells salt, flax and rope under the coconut that says what it buys, and the ask board beside it; the well; the salt pans, twenty-nine beds of clay going from sky blue to white as one walks away from the sea, with their dip, their raked cones and the white heaps under little roofs; the flax, in flower in its plot, half of the far field stooked; the rope walk, sixty metres under its own palms from the wheel to the sledge; the children's climbing web; and what lies in each yard.
public sealed class NearVillageWorks : VillageLayer
{
    public static readonly Vector2 Dip = new(-39f, 22f);
    public static readonly float[] PanColumns = { -43f, -38.9f, -34f, -29.9f };
    public static readonly float[] PanRows = { 15.2f, 10.7f, 6.2f, 1.7f, -2.8f, -7.3f, -11.8f };
    public const float PanWide = 3.7f, PanDeep = 3.9f, WebHalf = 6f, WebHigh = 4.3f;
    public static readonly float[] WebPosts = { 32f, 88f, 146f, 208f, 264f, 328f };
    public static readonly Vector2[] Heaps = { new(-42.6f, -17.4f), new(-32f, -17.6f), new(-27.4f, -15.8f) };

    public static readonly PlacePool[] Waters =
    {
        new(CityLooks.PanSky, new Color(0.24f, 0.62f, 0.86f), 0.13f), new(CityLooks.PanPale, new Color(0.52f, 0.8f, 0.92f), 0.13f), new(CityLooks.PanMilk, new Color(0.84f, 0.93f, 0.95f), 0.13f),
    };

    public const string WhitePans = "white pans", HungFlax = "the hung flax";

    KitRecipe hung;

    NearVillageWorks(HomeVillagePlan plan) : base(plan) { }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(HomeVillagePlan plan)
    {
        var w = new NearVillageWorks(plan);
        w.Lay();
        return w.all;
    }

    static float R(int k, int salt) => HomeParts.U(271, k, salt);

    void Lay()
    {
        NearTern.Fish(New("the red fish"), H);
        Landing();
        Web();
        Stall();
        Board();
        Well();
        Pans();
        SaltHeaps();
        Flax();
        RopeWalk();
        Green();
        Yards();
        Shore();
        Things(false);
        Feet();
        Lights();
        all.Add((hung, new Vector3(site.middle.x, 0f, site.middle.y), site.Facing));
    }

    void Landing()
    {
        var r = New("the landing");
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = G(s * 2.9f, 41.2f, -0.5f);
            HomeParts.Bar(r, CityLooks.TreeBark, foot, foot + new Vector3(s * 0.12f, 1.75f, 0f), 0.34f);
            r.Add(SolidShape.Round, CityLooks.FlameDeep, foot + new Vector3(s * 0.1f, 1.4f, 0f), new Vector3(0.42f, 0.16f, 0.42f), Quaternion.identity);
            NearInsides.Coil(r, G(s * 3.7f, 40.4f, 0f), 0.42f, 0.085f, 4, CityLooks.Linen, Quaternion.identity);
        }
        for (int k = 0; k < 5; k++) HomeParts.Bar(r, CityLooks.Drift, G(-7.6f + 0.1f * k, 38.8f - 1.25f * k, 0.09f), G(-4.8f + 0.12f * R(k, 9001), 38.6f - 1.25f * k, 0.09f), 0.24f);
        foreach (var w in plan.ways)
        {
            if (w.kind != HomeWayKind.Landing) continue;
            for (int i = 0; i < w.line.Length; i++)
                foreach (float e in new[] { -1f, 1f })
                {
                    var p = L(w.line[i]) + new Vector2(e * (0.98f + 0.1f * R(i, 9003)), 0.25f * R(i, 9005));
                    if (p.y > 40f || p.y < 7.2f || plan.ways.Exists(o => o != w && o.Distance(site.At(p.x, p.y)) < o.wide * 0.5f + 0.3f)) continue;
                    if (i % 3 == 0) r.Add(SolidShape.Cone, CityLooks.Coral, G(p.x, p.y, 0.09f), new Vector3(0.22f, 0.2f, 0.2f), Quaternion.Euler(8f, 40f * i, 6f));
                    else r.Add(SolidShape.Dome, i % 5 == 1 ? CityLooks.SaltWhite : CityLooks.Coral, G(p.x, p.y, 0.02f), new Vector3(0.26f, 0.15f, 0.21f), Quaternion.Euler(0f, 60f * i, 0f));
                }
        }
    }

    void Web()
    {
        var r = New("the web over the fire");
        float level = H(0f, 0f);
        HomeParts.Fire(r, new Vector3(0f, level, 0f), 1.6f, 3);
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * 1.05f, level - 0.1f, 0.1f), new Vector3(s * 0.95f, level + 1.25f, 0f), 0.08f);
        HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-1.15f, level + 1.22f, 0f), new Vector3(1.15f, level + 1.22f, 0f), 0.07f);
        foreach (var p in plan.pieces)
            if (p.kind == HomePieceKind.Seat) HomeParts.Seat(r, G(L(p.at).x, L(p.at).y), Turn(p.turn), HomeVillageSite.LogHalf, 0.4f, Mathf.RoundToInt(p.turn));
        var tops = new List<Vector3>();
        for (int k = 0; k < WebPosts.Length; k++)
        {
            var way = HomeParts.Way(WebPosts[k]);
            Vector3 foot = way * WebHalf, head = way * (WebHalf + 0.35f) + Vector3.up * (level + WebHigh + 0.35f * R(k, 9011));
            foot = G(foot.x, foot.z, -0.5f);
            HomeParts.Bar(r, CityLooks.TreeBark, foot, head + Vector3.up * 0.4f, 0.24f);
            for (int b = 0; b < 3; b++) r.Add(SolidShape.Round, b == 1 ? CityLooks.FlameDeep : CityLooks.Linen, Vector3.Lerp(foot, head, 0.92f - 0.03f * b), new Vector3(0.32f, 0.11f, 0.32f), Quaternion.identity);
            tops.Add(head);
        }
        const int rings = 6, each = 4;
        int n = tops.Count * each;
        Vector3 P(int i, int ring)
        {
            int post = i / each % tops.Count;
            float t = i % each / (float)each, s = 1f - 0.135f * ring;
            var on = Vector3.Lerp(tops[post], tops[(post + 1) % tops.Count], t);
            float slack = 0.55f * Mathf.Sin(Mathf.PI * t);
            var mid = new Vector3(0f, level + WebHigh + 0.55f, 0f);
            var p = Vector3.Lerp(mid, on, s * (1f - 0.09f * Mathf.Sin(Mathf.PI * t)));
            return p + Vector3.down * (0.35f * slack + 0.5f * Mathf.Sin(Mathf.PI * s));
        }
        for (int i = 0; i < n; i++)
            for (int ring = 0; ring < rings; ring++)
            {
                HomeParts.Bar(r, ring == 2 ? CityLooks.FlameDeep : CityLooks.Linen, P(i, ring), P(i + 1, ring), ring == 0 ? 0.08f : 0.045f, SolidShape.Box);
                if (ring + 1 < rings) HomeParts.Bar(r, CityLooks.Linen, P(i, ring), P(i, ring + 1), i % each == 0 ? 0.07f : 0.04f, SolidShape.Box);
            }
        for (int i = 0; i < n; i++)
            foreach (int ring in new[] { 0, 1, 3 })
                if (R(i * 7 + ring, 9013) < 0.72f) NearInsides.Hank(r, P(i, ring), 0.4f + 0.4f * R(i * 7 + ring, 9015), 0.15f, i % 6 == 3 ? CityLooks.FlaxBlue : i % 2 == 0 ? CityLooks.Linen : CityLooks.WhiteFeather, i * 7 + ring);
        for (int k = 0; k < 6; k++) HomeParts.Lamp(r, P(k * each + 2, 2), 0.5f + 0.2f * R(k, 9017), 40 + k, 1.05f);
        var g = new Grown(r);
        foreach (var (u, v, t, look) in new[] { (-3.6f, 0.7f, 80f, CityLooks.Pandanus), (3.7f, 0.4f, 100f, CityLooks.OldPlait) })
        {
            var at = G(u, v, 0.02f);
            var by = Quaternion.Euler(0f, t, 0f);
            g.Leaf(4, 2, (i, j) => at + by * new Vector3(-1f + 0.5f * i, 0.012f * ((i * j) % 2), -0.5f + 0.5f * j), look);
            g.Leaf(1, 2, (i, j) => at + by * new Vector3(0.7f + 0.1f * i, 0.018f, -0.5f + 0.5f * j), CityLooks.FlaxBlue);
        }
        for (int k = 0; k < 9; k++) HomeParts.Bar(r, CityLooks.TreeBark, G(3f + 0.05f * (k % 4), -4.2f + 0.2f * (k % 5), 0.1f + 0.17f * (k / 5)), G(3.9f + 0.05f * (k % 3), -4f + 0.2f * (k % 5), 0.1f + 0.17f * (k / 5)), 0.15f);
        HomeParts.Basket(r, G(-3.1f, -3.6f), 0.5f, 0.32f, CityLooks.Coral, 42);
    }

    void Stall()
    {
        var r = New("the stall");
        var p = L(plan.Piece(HomePieceKind.Stall).at);
        var at = G(p.x, p.y);
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1.35f, 1.35f }) HomeParts.Bar(r, CityLooks.Drift, at + new Vector3(x, -0.3f, z), at + new Vector3(x, 2.25f, z), 0.14f);
        for (int k = 0; k < 4; k++) StiltParts.Slat(r, CityLooks.Drift, at + new Vector3(-0.95f + 0.2f * k, 0.8f, -1.5f), at + new Vector3(-0.95f + 0.2f * k, 0.8f, 1.5f), 0.19f, 0.06f, Vector3.up);
        HomeParts.Bar(r, CityLooks.Drift, at + new Vector3(-1f, 2.2f, -1.4f), at + new Vector3(-1f, 2.2f, 1.4f), 0.07f);
        LittleRoof(r, at + Vector3.up * 2.3f, 90f, 1.95f, 1.5f, 1.25f, 6, 1.05f);
        for (int k = 0; k < 3; k++)
        {
            var on = at + new Vector3(-0.68f, 0.83f, -1.2f + 0.44f * k);
            r.Add(SolidShape.Cone, CityLooks.SaltWhite, on + Vector3.up * (0.2f + 0.03f * k), new Vector3(0.34f, 0.42f + 0.06f * k, 0.34f), Quaternion.identity);
            r.Add(SolidShape.Smooth, CityLooks.Pandanus, on + Vector3.up * 0.02f, new Vector3(0.44f, 0.05f, 0.44f), Quaternion.identity);
        }
        for (int k = 0; k < 4 && !HomeVillageWorks.Traded; k++) HomeParts.Bar(r, k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.Linen, at + new Vector3(-0.9f, 0.9f + 0.1f * (k / 2), 0.2f + 0.17f * (k % 2)), at + new Vector3(-0.42f, 0.9f + 0.1f * (k / 2), 0.2f + 0.17f * (k % 2)), 0.15f);
        for (int k = 0; k < 2; k++) NearInsides.Coil(r, at + new Vector3(-0.68f, 0.83f, 0.78f + 0.46f * k), 0.19f, 0.05f + 0.012f * k, 4, k == 0 ? CityLooks.Linen : CityLooks.Rope, Quaternion.identity, 10);
        for (int k = 0; k < 5; k++) NearInsides.Hank(r, at + new Vector3(-0.98f, 2.12f, -1.15f + 0.5f * k), 0.5f, 0.17f, k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.Linen, 50 + k);
        HomeParts.Bar(r, CityLooks.DarkWood, at + new Vector3(-1f, 2.18f, 1.35f), at + new Vector3(-1.75f, 2.36f, 1.35f), 0.07f);
        var nut = at + new Vector3(-1.68f, 1.8f, 1.35f);
        var tied = nut + Vector3.up * 0.4f;
        var g = new Grown(r);
        RigShapes.Line(g, nut + Vector3.up * 0.54f, tied, 0f, 0.018f, 1, CloverKnot.Cord);
        CloverKnot.Tie(g, tied, Quaternion.LookRotation(Vector3.right, Vector3.up), 0.085f);
        CloverKnot.ThreeCords(g, tied - Vector3.up * 0.04f, nut + Vector3.up * 0.04f, 0.15f, 0.012f);
        HomeParts.Ball(r, CityLooks.TreeBark, nut, new Vector3(0.3f, 0.34f, 0.3f));
        HomeParts.Basket(r, at + new Vector3(0.45f, 0f, -0.9f), 0.55f, 0.4f, CityLooks.SaltWhite, 57);
        HomeParts.Jar(r, at + new Vector3(0.5f, 0f, 0.9f), 0.5f, 0.7f, CityLooks.OldPlait, 58);
        HomeVillageKit.Chest(r, at + new Vector3(0.55f, 0f, 0f), 90f);
        HomeParts.Lamp(r, at + new Vector3(-0.96f, 2.17f, 0f), 0.38f, 59, 1.1f);
    }

    void Board()
    {
        var r = New("the ask board");
        var p = L(plan.Piece(HomePieceKind.AskBoard).at);
        var at = G(p.x, p.y);
        foreach (float x in new[] { -0.75f, 0.75f }) KitParts.Post(r, CityLooks.DarkWood, at + new Vector3(x, -0.3f, 0f), 2.35f, 0.14f);
        for (int k = 0; k < 4; k++) StiltParts.Slat(r, k == 2 ? CityLooks.HomeGrey : CityLooks.Drift, at + new Vector3(-0.85f, 0.75f + 0.27f * k, 0.05f), at + new Vector3(0.85f, 0.75f + 0.27f * k, 0.05f), 0.25f, 0.05f, Vector3.forward);
        for (int k = 0; k < 5 && !HomeVillageWorks.Traded; k++)
        {
            var on = at + new Vector3(-0.55f + 0.55f * (k % 3), 0.92f + 0.42f * (k / 3), 0.1f);
            r.Add(SolidShape.Box, k == 4 ? CityLooks.FlaxBlue : CityLooks.Pandanus, on, new Vector3(0.36f, 0.3f, 0.015f), Quaternion.Euler(0f, 0f, 6f * (R(k, 9021) - 0.5f)));
            for (int j = 0; j < 3; j++) r.Add(SolidShape.Box, CityLooks.DarkWood, on + new Vector3(0f, 0.08f - 0.07f * j, 0.012f), new Vector3(0.24f - 0.05f * j, 0.022f, 0.008f), Quaternion.identity);
        }
        LittleRoof(r, at + Vector3.up * 1.95f, 0f, 1.2f, 0.55f, 0.62f, 5, 1.05f);
        for (int k = 0; k < 4 && !HomeVillageWorks.Traded; k++) HomeParts.Bar(r, k == 1 ? CityLooks.FlameDeep : CityLooks.Linen, at + new Vector3(0.3f + 0.1f * k, 1.72f, 0.1f), at + new Vector3(0.3f + 0.1f * k, 1.25f - 0.08f * k, 0.12f), 0.025f);
    }

    void Well()
    {
        var r = New("the well");
        var at = G(NearVillageMade.Well.x, NearVillageMade.Well.y);
        for (int row = 0; row < 3; row++)
        {
            int own = row;
            HomeParts.Boulders(r, d => at + HomeParts.Way(d / 0.82f * Mathf.Rad2Deg + 14f * own) * 0.82f + Vector3.up * (0.12f + 0.24f * own), 5.1f, 0.36f, 60 + row, row == 2 ? CityLooks.Coral : null);
        }
        new Grown(r).Sheet(18, 1, (i, j) => at + HomeParts.Way(20f * i) * (0.72f * (1f - j)) + Vector3.up * 0.34f, (_, _) => CityLooks.Tidepool, true, true);
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, at + new Vector3(s * 1.25f, -0.3f, 0f), at + new Vector3(s * 1.1f, 2.25f, 0f), 0.15f);
        HomeParts.Bar(r, CityLooks.DarkWood, at + new Vector3(-1.2f, 1.9f, 0f), at + new Vector3(1.2f, 1.9f, 0f), 0.12f);
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Round, CityLooks.Linen, at + new Vector3(-0.14f + 0.07f * k, 1.9f, 0f), new Vector3(0.24f, 0.065f, 0.24f), Quaternion.Euler(0f, 0f, 90f));
        HomeParts.Bar(r, CityLooks.Linen, at + new Vector3(0.05f, 1.8f, 0.1f), at + new Vector3(0.05f, 1.05f, 0.1f), 0.03f);
        r.Add(SolidShape.Dome, CityLooks.GourdSkin, at + new Vector3(0.05f, 0.98f, 0.1f), new Vector3(0.3f, 0.32f, 0.3f), Quaternion.Euler(180f, 0f, 0f));
        LittleRoof(r, at + Vector3.up * 2.2f, 0f, 1.5f, 1.05f, 0.85f, 63, 1.05f);
        HomeParts.Jar(r, at + new Vector3(1.75f, 0f, 0.7f), 0.46f, 0.62f, CityLooks.OldPlait, 64);
        HomeParts.Jar(r, at + new Vector3(1.6f, 0f, -0.4f), 0.36f, 0.46f, CityLooks.GourdSkin, 65);
        for (int k = 0; k < 6; k++) HomeParts.Fern(r, at + HomeParts.Way(110f + 28f * k) * 1.7f, 0.45f + 0.2f * R(k, 9031), 66 + k);
    }

    void Pan(KitRecipe r, Vector2 mid, float wide, float deep, int state, int seed)
    {
        float high = float.MinValue;
        var corner = new Vector2[4];
        for (int k = 0; k < 4; k++)
        {
            corner[k] = mid + new Vector2((k is 1 or 2 ? 0.5f : -0.5f) * wide + 0.24f * (R(seed * 9 + k, 9041) - 0.5f), (k > 1 ? 0.5f : -0.5f) * deep + 0.24f * (R(seed * 9 + k, 9043) - 0.5f));
            high = Mathf.Max(high, H(corner[k].x, corner[k].y));
        }
        float rim = high + 0.17f, water = high + 0.1f;
        r.Begin(KitPart.Footing, CityLooks.PanClay);
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = corner[k], b = corner[(k + 1) % 4];
            var m = (a + b) * 0.5f + new Vector2(0.12f * (R(seed * 9 + k, 9045) - 0.5f), 0.12f * (R(seed * 9 + k, 9047) - 0.5f));
            Vector3 A(Vector2 p) => new(p.x, rim - 0.17f, p.y);
            HomeParts.Bar(r, CityLooks.PanClay, A(a), A(m), 0.42f, SolidShape.Smooth);
            HomeParts.Bar(r, CityLooks.PanClay, A(m), A(b), 0.42f, SolidShape.Smooth);
            if (state >= 4) HomeParts.Bar(r, CityLooks.SaltWhite, A(Vector2.Lerp(a, mid, 0.07f)) + Vector3.up * 0.1f, A(Vector2.Lerp(b, mid, 0.07f)) + Vector3.up * 0.1f, 0.17f, SolidShape.Smooth);
        }
        Vector3 On(float u, float v, float up)
        {
            var p = Vector2.Lerp(Vector2.Lerp(corner[0], corner[1], u), Vector2.Lerp(corner[3], corner[2], u), v);
            return new Vector3(p.x, water + up, p.y);
        }
        var g = new Grown(r);
        string look = state switch { 0 => CityLooks.PanSky, 1 => CityLooks.PanSky, 2 => CityLooks.PanPale, 3 => CityLooks.PanMilk, 4 => CityLooks.PanMilk, 5 => CityLooks.SaltWhite, _ => CityLooks.SaltWhite };
        g.Sheet(2, 2, (i, j) => On(i / 2f, j / 2f, 0f), (_, _) => look, false, false);
        if (state is 2 or 3)
            for (int k = 0; k < (state == 2 ? 7 : 20); k++) r.Add(SolidShape.Dome, CityLooks.SaltWhite, On(0.12f + 0.76f * R(seed * 40 + k, 9051), 0.12f + 0.76f * R(seed * 40 + k, 9053), -0.01f), new Vector3(0.3f + 0.35f * R(seed * 40 + k, 9055), 0.03f, 0.25f + 0.25f * R(seed * 40 + k, 9057)), Quaternion.Euler(0f, 80f * k, 0f));
        if (state == 4)
            for (int k = 0; k < 16; k++) r.Add(SolidShape.Dome, CityLooks.SaltWhite, On(0.08f + 0.84f * R(seed * 40 + k, 9051), 0.08f + 0.84f * R(seed * 40 + k, 9053), -0.01f), new Vector3(0.6f + 0.6f * R(seed * 40 + k, 9055), 0.035f, 0.5f + 0.4f * R(seed * 40 + k, 9057)), Quaternion.Euler(0f, 80f * k, 0f));
        if (state >= 5)
        {
            for (int k = 0; k < 7; k++) HomeParts.Bar(r, CityLooks.WhiteFeather, On(0.06f, 0.1f + 0.13f * k, 0f), On(0.94f, 0.1f + 0.13f * k, 0f), 0.07f, SolidShape.Box);
            int heaps = state == 5 ? 3 : 6;
            for (int k = 0; k < heaps; k++) r.Add(SolidShape.Cone, CityLooks.SaltWhite, On(0.24f + 0.26f * (k % 3), heaps == 3 ? 0.5f + 0.2f * (k % 2) : 0.28f + 0.42f * (k / 3), 0.2f), new Vector3(0.72f, 0.46f + 0.12f * R(seed * 40 + k, 9059), 0.72f), Quaternion.identity);
        }
    }

    void Pans()
    {
        int n = 0;
        var own = plan.Piece(HomePieceKind.SaltPans);
        var at = L(own.at);
        var r = New("the sea pans");
        foreach (float s in new[] { -1f, 1f }) Pan(r, at + new Vector2(s * 2.35f, 0f), 4.1f, 6.4f, 0, 90 + (int)s);
        for (int row = 0; row < PanRows.Length; row++)
        {
            r = New("a row of pans");
            foreach (float u in PanColumns)
            {
                n++;
                if (row == PanRows.Length - 1 && u > -30f) continue;
                int state = StateOf(row, n);
                Pan(r, new Vector2(u, PanRows[row]), PanWide, PanDeep, state, n);
            }
        }
        r = New("the dip");
        var foot = G(Dip.x, Dip.y);
        foreach (float s in new[] { -0.3f, 0.3f }) HomeParts.Bar(r, CityLooks.TreeBark, foot + new Vector3(s * 2f, -0.4f, 0f), foot + new Vector3(-s * 0.2f, 3.5f, 0f), 0.2f);
        var pivot = foot + Vector3.up * 3.3f;
        var way = new Vector3(0.92f, 0f, 0.38f);
        Vector3 tip = pivot + way * 4.2f + Vector3.up * 1.35f, butt = pivot - way * 2.3f + Vector3.down * 0.74f;
        HomeParts.Bar(r, CityLooks.Drift, butt, tip, 0.15f);
        HomeParts.Stone(r, butt + Vector3.down * 0.42f, new Vector3(0.4f, 0.42f, 0.38f), 30f, 91, CityLooks.OldCoral);
        for (int k = 0; k < 4; k++) HomeParts.Bar(r, CityLooks.Linen, butt, butt + Vector3.down * 0.42f + HomeParts.Way(90f * k + 20f) * 0.4f, 0.05f);
        HomeParts.Bar(r, CityLooks.Linen, tip, new Vector3(tip.x, foot.y + 1.35f, tip.z), 0.035f);
        r.Add(SolidShape.Dome, CityLooks.DarkWood, new Vector3(tip.x, foot.y + 1.2f, tip.z), new Vector3(0.5f, 0.5f, 0.5f), Quaternion.Euler(180f, 0f, 0f));
        HomeParts.Bar(r, CityLooks.LeafLight, G(-38.7f, 18.8f, 0.42f), G(-42.8f, 17.6f, 0.34f), 0.16f);
        foreach (float u in new[] { -39.6f, -42f }) foreach (float s in new[] { -0.15f, 0.15f }) HomeParts.Bar(r, CityLooks.Drift, G(u + s, 18.4f, -0.2f), G(u - s, 18.4f, 0.55f), 0.06f);
        r.Add(SolidShape.Dome, CityLooks.DarkWood, G(-38.7f, 18.9f, 0.4f), new Vector3(0.7f, 0.4f, 0.6f), Quaternion.Euler(180f, 0f, 0f));
        r = New("the salters' tools");
        foreach (var (u, v, t) in new[] { (-41f, -1f, 20f), (-32f, -5f, 80f), (-41f, -9.6f, 130f) })
        {
            Vector3 a = G(u, v, 0.34f), b = a + HomeParts.Way(t) * 1.7f;
            HomeParts.Bar(r, CityLooks.Drift, a, b, 0.05f);
            HomeParts.Bar(r, CityLooks.DarkWood, b - HomeParts.Way(t + 90f) * 0.4f, b + HomeParts.Way(t + 90f) * 0.4f, 0.12f, SolidShape.Box);
        }
        for (int k = 0; k < 4; k++) HomeParts.Basket(r, G(-35.4f + 0.06f * k, 3.95f - 4.5f * k), 0.46f, 0.3f, CityLooks.SaltWhite, 96 + k);
    }

    static int StateOf(int row, int n) => Mathf.Clamp(row + (row > 1 ? 1 : 0) + (R(n, 9061) < 0.25f ? 1 : R(n, 9061) > 0.85f ? -1 : 0), 0, 6);

    public static List<Vector2> White()
    {
        var white = new List<Vector2>();
        int n = 0;
        for (int row = 0; row < PanRows.Length; row++)
            foreach (float u in PanColumns)
            {
                n++;
                if (!(row == PanRows.Length - 1 && u > -30f) && StateOf(row, n) >= 5) white.Add(new Vector2(u, PanRows[row]));
            }
        return white;
    }

    public static (KitRecipe recipe, Vector3 corner, float turn) Covers(HomeVillagePlan plan)
    {
        var w = new NearVillageWorks(plan);
        var r = w.New("the white pans' covers");
        const float over = 0.25f, eaves = 0.24f, ridge = 1.12f;
        int seed = 0;
        foreach (var mid in White())
        {
            float high = float.MinValue;
            foreach (float s in new[] { -0.5f, 0.5f })
                foreach (float d in new[] { -0.5f, 0.5f }) high = Mathf.Max(high, w.H(mid.x + s * PanWide, mid.y + d * PanDeep));
            float half = PanWide * 0.5f + over, deep = PanDeep * 0.5f + over;
            int own = seed++;
            new Grown(r).Sheet(4, 6, (i, j) => new Vector3(mid.x + half * (i * 0.5f - 1f), high + Mathf.Lerp(ridge, eaves, Mathf.Abs(i * 0.5f - 1f)) + 0.03f * Mathf.Sin(i * 2f + j * 3f + own), mid.y + deep * (j / 3f - 1f)), (i, j) => (i + j + own) % 5 == 0 ? CityLooks.Pandanus : CityLooks.OldPlait, false, true);
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(mid.x, high + ridge + 0.02f, mid.y - deep - 0.12f), new Vector3(mid.x, high + ridge + 0.02f, mid.y + deep + 0.12f), 0.08f);
        }
        return w.all[0];
    }

    void SaltHeaps()
    {
        int n = 0;
        foreach (var at in Heaps)
        {
            var r = New("a salt heap under its roof");
            float level = H(at.x, at.y), half = 1.75f;
            r.Begin(KitPart.Post, CityLooks.TreeBark);
            foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, G(at.x + x * half, at.y + z * half * 0.8f, -0.4f), new Vector3(at.x + x * half * 0.94f, level + 2.65f, at.y + z * half * 0.75f), 0.17f);
            LittleRoof(r, new Vector3(at.x, level + 2.65f, at.y), 0f, 2.15f, 1.75f, 1.35f, 100 + n, 1.05f);
            var g = new Grown(r);
            int own = n;
            g.Sheet(14, 5, (i, j) =>
            {
                float t = j / 5f, round = 1.62f * (1f - t * 0.97f) * (1f + 0.07f * Mathf.Sin(i * 2.1f + own));
                return new Vector3(at.x, level + 1.95f * Mathf.Pow(t, 0.9f) - 0.03f, at.y) + HomeParts.Way(360f * i / 14f) * round;
            }, (i, j) => (i + j * 3) % 7 == 0 ? CityLooks.WhiteFeather : CityLooks.SaltWhite, true, true);
            StiltParts.Slat(r, CityLooks.WornPlank, new Vector3(at.x + 0.5f, level + 0.1f, at.y + 1.6f), new Vector3(at.x + 0.35f, level + 1.3f, at.y + 0.55f), 0.26f, 0.05f, Vector3.up);
            HomeParts.Basket(r, G(at.x - 1.1f, at.y + 1.75f), 0.52f, 0.38f, CityLooks.SaltWhite, 105 + n);
            HomeParts.Basket(r, G(at.x - 0.4f, at.y + 1.95f), 0.46f, 0.34f, n % 2 == 0 ? CityLooks.SaltWhite : null, 108 + n);
            n++;
        }
    }

    void Bloom(Vector2 at, float wide, float deep, float share, int seed)
    {
        var r = New("a bed of flax");
        var whole = new Grown(r) { shown = GrownShown.Whole };
        var plain = new Grown(r) { shown = GrownShown.Plain };
        const float every = 0.6f;
        int across = Mathf.RoundToInt(wide / every), along = Mathf.RoundToInt(deep / every);
        const int parts = 3;
        for (int e = 0; e < 2; e++)
        {
            bool turned = e == 1;
            plain.Leaf(parts, 1, (i, j) => turned ? G(at.x + 0.05f, at.y + deep * (i / (float)parts - 0.5f), 0.76f * j) : G(at.x + wide * (i / (float)parts - 0.5f), at.y + 0.05f, 0.76f * j), CityLooks.LeafLight);
        }
        plain.Leaf(parts, parts, (i, j) => G(at.x + wide * (i / (float)parts - 0.5f), at.y + deep * (j / (float)parts - 0.5f), i is 0 or parts || j is 0 or parts ? 0.35f : 0.8f), share > 0.3f ? CityLooks.FlaxBlue : CityLooks.LeafLight);
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                int k = seed * 1000 + i * 40 + j;
                var foot = G(at.x + wide * ((i + 0.5f) / across - 0.5f) + 0.3f * (R(k, 9071) - 0.5f), at.y + deep * ((j + 0.5f) / along - 0.5f) + 0.3f * (R(k, 9073) - 0.5f), -0.02f);
                float high = 0.66f + 0.24f * R(k, 9075), lean = 360f * R(k, 9077);
                var stems = whole.Of(R(k, 9079) < 0.6f ? CityLooks.LeafLight : CityLooks.Leaf);
                for (int c = 0; c < 2; c++)
                {
                    var side = HomeParts.Way(lean + 90f * c) * 0.32f;
                    var bend = HomeParts.Way(lean + 200f * c) * 0.1f;
                    HomeParts.Face(stems, foot - side * 0.45f, foot + side * 0.45f, foot + side + bend + Vector3.up * high, Vector3.up);
                    HomeParts.Face(stems, foot - side * 0.45f, foot + side + bend + Vector3.up * high, foot - side + bend + Vector3.up * (high * 0.92f), Vector3.up);
                }
                for (int c = 0; c < 6; c++)
                {
                    if (R(k * 7 + c, 9081) > share) continue;
                    var on = foot + HomeParts.Way(lean + 62f * c) * (0.1f + 0.22f * R(k * 7 + c, 9083)) + Vector3.up * (high * (0.88f + 0.2f * R(k * 7 + c, 9085)));
                    Vector3 petal = HomeParts.Way(97f * c + lean) * 0.17f, across_ = HomeParts.Way(97f * c + lean + 90f) * 0.15f;
                    HomeParts.Face(whole.Of(CityLooks.FlaxBlue), on - petal, on + petal * 0.7f - across_ + Vector3.up * 0.07f, on + petal * 0.7f + across_ + Vector3.up * 0.05f, (Vector3.up + HomeParts.Way(50f * c) * 0.4f).normalized);
                }
            }
    }

    static void Stook(KitRecipe r, Vector3 foot, float high, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.HomeStraw);
        for (int k = 0; k < 12; k++)
        {
            var way = HomeParts.Way(30f * k + 30f * R(seed, 9091));
            HomeParts.Bar(r, k % 5 == 1 ? CityLooks.LeafLight : k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.DryLeaf, foot + way * (0.36f + 0.12f * R(seed * 7 + k, 9092)), foot - way * 0.09f + Vector3.up * (high * (0.95f + 0.16f * R(seed * 7 + k, 9093))), 0.13f);
        }
        r.Add(SolidShape.Round, CityLooks.FlameDeep, foot + Vector3.up * (high * 0.8f), new Vector3(0.3f, 0.06f, 0.3f), Quaternion.identity);
    }

    void Flax()
    {
        var plot = plan.Piece(HomePieceKind.FlaxPlot);
        var at = L(plot.at);
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++) Bloom(at + new Vector2(-2.9f + 5.8f * i, -2.4f + 4.8f * j), 5.2f, 4.3f, 0.9f, i * 2 + j);
        var fence = New("the plot's fence");
        float x = plot.half.x + 0.35f, z = plot.half.y + 0.35f;
        StickFence(fence, new[] { at + new Vector2(-x + 2.6f, z), at + new Vector2(x, z), at + new Vector2(x, -z), at + new Vector2(-x, -z), at + new Vector2(-x, z - 2.4f) });
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++) Bloom(new Vector2(46.4f + 6.2f * i, 0.8f - 5.6f * j), 5.6f, 5f, j == 0 ? 0.92f : 0.75f, 10 + i * 2 + j);
        var r = New("the stooks");
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 4; j++)
            {
                if (i == 0 && j == 0) continue;
                Stook(r, G(44.4f + 3f * i + 0.7f * (R(i * 9 + j, 9095) - 0.5f), -11.6f - 3.3f * j + 0.7f * (R(i * 9 + j, 9097) - 0.5f)), 1.2f + 0.25f * R(i * 9 + j, 9099), i * 9 + j);
            }
        for (int k = 0; k < 90; k++)
        {
            float u = 43.4f + 14f * R(k, 9101), v = -10.4f - 12.6f * R(k, 9103);
            r.Add(SolidShape.Cone, CityLooks.HomeStraw, G(u, v, 0.06f), new Vector3(0.12f, 0.16f, 0.12f), Quaternion.identity);
        }
        var rack = plan.Piece(HomePieceKind.FlaxRack);
        var foot = G(L(rack.at).x, L(rack.at).y);
        r = New("the flax racks");
        hung = new KitRecipe("plain", HungFlax, BuildingRole.Street, true, 1f, 1f, 4);
        foreach (float off in new[] { 0f, 1.5f })
        {
            var on = foot + new Vector3(off, 0f, 0f);
            foreach (float s in new[] { -1.9f, 0f, 1.9f }) KitParts.Post(r, CityLooks.Drift, on + new Vector3(0f, -0.3f, s), 2.1f, 0.11f);
            HomeParts.Bar(r, CityLooks.Drift, on + new Vector3(0f, 1.72f, -2.1f), on + new Vector3(0f, 1.72f, 2.1f), 0.08f);
            for (int k = 0; k < 11; k++) NearInsides.Hank(hung, on + new Vector3(0f, 1.7f, -1.85f + 0.37f * k), 0.95f + 0.25f * R(k, 9105), 0.24f, k % 4 == 1 ? CityLooks.LeafLight : k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.Linen, 115 + k);
        }
        r.Begin(KitPart.Plank, CityLooks.TreeBark);
        StiltParts.Slat(r, CityLooks.TreeBark, G(19.7f, -4.9f, 0.62f), G(21.6f, -4.5f, 0.62f), 0.3f, 0.09f, Vector3.up);
        foreach (float u in new[] { 20f, 21.3f }) foreach (float s in new[] { -0.16f, 0.16f }) HomeParts.Bar(r, CityLooks.Drift, G(u, -4.75f + s * 1.6f, -0.1f), G(u, -4.75f + s, 0.6f), 0.08f);
        for (int k = 0; k < 16; k++) r.Add(SolidShape.Box, CityLooks.HomeStraw, G(19.6f + 2.4f * R(k, 9107), -5.4f + 1.4f * R(k, 9109), 0.02f), new Vector3(0.22f, 0.02f, 0.04f), Quaternion.Euler(0f, 300f * R(k, 9111), 0f));
    }

    void RopeWalk()
    {
        const float from = NearVillageMade.WalkFrom, to = NearVillageMade.WalkTo, z = NearVillageMade.StrandV;
        var r = New("the rope walk");
        int n = Mathf.RoundToInt((to - from) / 6.1f);
        for (int k = 0; k < n; k++)
        {
            float u = Mathf.Lerp(from + 3f, to - 2.4f, k / (n - 1f));
            var foot = G(u, z, -0.3f);
            HomeParts.Bar(r, CityLooks.TreeBark, foot, foot + Vector3.up * 1.42f, 0.13f);
            HomeParts.Bar(r, CityLooks.DarkWood, foot + new Vector3(0f, 1.36f, -0.55f), foot + new Vector3(0f, 1.36f, 0.4f), 0.1f, SolidShape.Box);
            for (int p = 0; p < 4; p++) HomeParts.Bar(r, CityLooks.DarkWood, foot + new Vector3(0f, 1.4f, -0.5f + 0.28f * p), foot + new Vector3(0f, 1.6f, -0.5f + 0.28f * p), 0.04f, SolidShape.Box);
        }
        Vector3 On(float u, float v) => G(u, z + v, 1.16f + 0.05f * Mathf.Sin(u * 1.03f));
        const float hand = -11.2f;
        for (float u = to - 0.7f; u > hand; u -= 2f)
            for (int s = 0; s < 3; s++) HomeParts.Bar(r, s == 1 ? CityLooks.FlameDeep : CityLooks.Linen, On(u, 0.05f + 0.13f * s), On(Mathf.Max(hand, u - 2f), 0.05f + 0.13f * s), 0.045f, SolidShape.Box);
        HomeParts.Bar(r, CityLooks.Linen, On(hand, 0.18f), G(hand + 0.35f, NearVillageMade.WalkV - 0.78f, 1f), 0.07f);
        for (float u = to - 1.4f; u > from + 1f; u -= 2f)
        {
            float next = Mathf.Max(from + 1f, u - 2f);
            HomeParts.Bar(r, CityLooks.Linen, On(u, -0.42f), On(next, -0.42f), 0.13f);
            HomeParts.Bar(r, CityLooks.FlameDeep, On(u, -0.42f) + new Vector3(0f, 0.05f, 0.045f), On(next, -0.42f) + new Vector3(0f, 0.05f, 0.045f), 0.045f, SolidShape.Box);
        }
        r = New("the rope walk's wheel");
        var hub = G(to, z + 0.1f, 1.35f);
        foreach (float s in new[] { -0.5f, 0.5f }) foreach (float e in new[] { -0.5f, 0.5f }) HomeParts.Bar(r, CityLooks.TreeBark, G(to + s * 0.6f, z + 0.1f + e * 2f, -0.3f), hub + new Vector3(s * 0.6f, 0f, e * 0.5f), 0.15f);
        HomeParts.Bar(r, CityLooks.DarkWood, hub + Vector3.left * 0.75f, hub + Vector3.right * 0.85f, 0.13f);
        const int spokes = 14;
        for (int k = 0; k < spokes; k++)
        {
            Vector3 W(int i) => hub + Quaternion.Euler(360f * i / spokes, 0f, 0f) * Vector3.up * 1.12f;
            HomeParts.Bar(r, CityLooks.DarkWood, W(k), W(k + 1), 0.13f);
            if (k % 2 == 0) HomeParts.Bar(r, CityLooks.Drift, hub, W(k), 0.07f);
        }
        HomeParts.Bar(r, CityLooks.DarkWood, hub + new Vector3(0.85f, 0f, 0f), hub + new Vector3(0.85f, -0.45f, 0.1f), 0.07f);
        HomeParts.Bar(r, CityLooks.DarkWood, hub + new Vector3(0.85f, -0.45f, 0.1f), hub + new Vector3(1.15f, -0.45f, 0.1f), 0.07f);
        for (int s = 0; s < 3; s++) HomeParts.Bar(r, CityLooks.HullTar, hub + new Vector3(-0.6f, 0f, 0f), On(to - 0.75f, 0.05f + 0.13f * s), 0.04f);
        HomeParts.Bar(r, CityLooks.TreeBark, G(to + 1.6f, z - 0.55f, 0.2f), G(to + 1.6f, z + 0.55f, 0.2f), 0.42f, SolidShape.Smooth);
        foreach (float u in new[] { -1.4f, 2.4f }) foreach (float v in new[] { -1.5f, 1.05f }) HomeParts.Bar(r, CityLooks.TreeBark, G(to + u, z + v, -0.4f), G(to + u, z + v, 2.85f), 0.17f);
        LittleRoof(r, G(to + 0.5f, z - 0.2f, 2.85f), 0f, 2.7f, 1.95f, 1.5f, 124, 1.05f);
        HomeParts.Lamp(r, G(to + 1.5f, z + 0.3f, 2.8f), 0.4f, 125, 1.1f);
        r = New("the rope walk's sledge");
        var sledge = G(from + 0.2f, z - 0.3f);
        foreach (float s in new[] { -0.5f, 0.5f }) HomeParts.Bar(r, CityLooks.TreeBark, sledge + new Vector3(-1f, 0.12f, s), sledge + new Vector3(1.1f, 0.16f, s), 0.2f);
        for (int k = 0; k < 3; k++) HomeParts.Stone(r, sledge + new Vector3(-0.55f + 0.5f * k, 0.42f, 0.1f * (k % 2)), new Vector3(0.36f, 0.3f, 0.42f), 50f * k, 126 + k, CityLooks.OldCoral);
        HomeParts.Bar(r, CityLooks.TreeBark, sledge + new Vector3(0.9f, 0f, 0f), sledge + new Vector3(0.9f, 1.3f, 0f), 0.16f);
        r = New("rope to sell");
        foreach (var (u, v, k) in new[] { (-12.6f, -27.2f, 0), (-14f, -27.3f, 1), (-13.2f, -26.2f, 2), (11.4f, -27.1f, 3), (12.7f, -27.4f, 4) })
            NearInsides.Coil(r, G(u, v), 0.42f + 0.05f * (k % 3), 0.1f, 4 + k % 3, k % 2 == 0 ? CityLooks.Linen : CityLooks.Rope, Quaternion.identity);
        foreach (float u in new[] { -19.4f, -22.6f })
        {
            HomeParts.Bar(r, CityLooks.Drift, G(u - 1.2f, -27.4f, -0.3f), G(u - 1.2f, -27.4f, 1.9f), 0.12f);
            HomeParts.Bar(r, CityLooks.Drift, G(u + 1.2f, -27.4f, -0.3f), G(u + 1.2f, -27.4f, 1.9f), 0.12f);
            HomeParts.Bar(r, CityLooks.Drift, G(u - 1.4f, -27.4f, 1.8f), G(u + 1.4f, -27.4f, 1.8f), 0.1f);
            for (int k = 0; k < 6; k++) NearInsides.Hank(r, G(u - 0.95f + 0.38f * k, -27.4f, 1.78f), 0.95f + 0.2f * R(k, 9121), 0.23f, k % 2 == 0 ? CityLooks.Linen : CityLooks.WhiteFeather, 130 + k);
        }
        foreach (float u in new[] { -34f, -18f, -3f, 9.6f }) LampPost(r, G(u, -28.1f), 2.3f, new Vector3(0.2f, 0f, -1f), 140 + (int)u);
    }

    void Green()
    {
        var r = New("the children's climbing web");
        var c = NearVillageMade.Green;
        var top = G(c.x, c.y, 4.1f);
        HomeParts.Bar(r, CityLooks.TreeBark, G(c.x, c.y, -0.5f), top + Vector3.up * 0.4f, 0.26f);
        const int n = 8, rings = 5;
        Vector3 P(int i, int j)
        {
            var way = HomeParts.Way(360f * i / n + 12f);
            float s = 1f - j / (rings + 0.6f);
            var foot = G(c.x + way.x * 2.5f, c.y + way.z * 2.5f, 0.05f);
            return Vector3.Lerp(top, foot, s) + way * (-0.35f * Mathf.Sin(Mathf.PI * s));
        }
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < rings; j++)
            {
                HomeParts.Bar(r, CityLooks.Linen, P(i, j), j + 1 < rings ? P(i, j + 1) : top, 0.055f, SolidShape.Box);
                if (j > 0) HomeParts.Bar(r, j == 2 ? CityLooks.FlameDeep : CityLooks.Linen, P(i, j), P(i + 1, j), 0.05f, SolidShape.Box);
            }
            HomeParts.Bar(r, CityLooks.TreeBark, P(i, 0) + Vector3.down * 0.3f, P(i, 0) + Vector3.up * 0.25f, 0.12f);
        }
        StiltParts.Hung(r, top + new Vector3(0.1f, 0.45f, 0f), top + new Vector3(0.9f, 0.4f, 0f), 0.4f, CityLooks.FlaxBlue, 4, 0.03f, 3);
        for (int k = 0; k < 6; k++) HomeParts.Stone(r, G(c.x - 3.3f + 0.75f * k, c.y - 2.9f - 0.25f * (k % 2), 0.02f), new Vector3(0.24f, 0.18f, 0.22f), 40f * k, 150 + k, CityLooks.Coral);
        HomeParts.Seat(r, G(c.x + 3.1f, c.y + 1.9f), 150f, 0.8f, 0.36f, 5);
    }

    void Yards()
    {
        var r = New("the salters' yard");
        for (int k = 0; k < 4; k++) HomeParts.Basket(r, G(-19.2f + 0.62f * (k % 2), 14.2f + 0.6f * (k / 2)), 0.5f, 0.38f, k == 3 ? null : CityLooks.SaltWhite, 160 + k);
        Vector3 a = G(-24.8f, 3.4f, 2f), b = G(-20.4f, 1.2f, 2f);
        foreach (var p in new[] { a, b }) HomeParts.Bar(r, CityLooks.Drift, p + Vector3.down * 2.3f, p + Vector3.up * 0.1f, 0.1f);
        StiltParts.Line(r, a, b, 0.08f);
        string[] cloths = { CityLooks.Linen, CityLooks.FlaxBlue, CityLooks.SaltWhite, CityLooks.Saffron, CityLooks.Linen, CityLooks.FlaxBlue };
        for (int k = 0; k < cloths.Length; k++) StiltParts.Hung(r, Vector3.Lerp(a, b, 0.05f + 0.155f * k), Vector3.Lerp(a, b, 0.17f + 0.155f * k), 0.7f + 0.4f * R(k, 9131), cloths[k], k, 0.03f, 4);
        r = New("the gleaners' yard");
        var heap = G(21.8f, 11.6f);
        for (int k = 0; k < 46; k++)
        {
            float d = 1.15f * Mathf.Sqrt(R(k, 9133));
            var o = HomeParts.Way(137.5f * k) * d;
            r.Add(k % 3 == 0 ? SolidShape.Cone : SolidShape.Dome, k % 5 == 2 ? CityLooks.Stockfish : k % 4 == 1 ? CityLooks.OldCoral : CityLooks.Coral, heap + o + Vector3.up * (0.62f * (1f - d / 1.2f)), new Vector3(0.24f, 0.16f, 0.2f) * (0.8f + 0.6f * R(k, 9135)), Quaternion.Euler(30f * R(k, 9137), 77f * k, 0f));
        }
        for (int k = 0; k < 3; k++) StiltParts.CrabPot(r, G(22.4f + 0.75f * (k % 2), 14.3f + 0.5f * k, 0.02f + (k == 2 ? 0.02f : 0f)), 0.62f, 40f * k, 170 + k);
        Vector3 c = G(20.8f, 3.2f, 1.9f), e = G(23.8f, 6.2f, 1.9f);
        foreach (var p in new[] { c, e }) HomeParts.Bar(r, CityLooks.Drift, p + Vector3.down * 2.2f, p + Vector3.up * 0.1f, 0.1f);
        StiltParts.Line(r, c, e, 0.06f);
        for (int k = 0; k < 5; k++)
        {
            var on = Vector3.Lerp(c, e, 0.12f + 0.19f * k);
            r.Add(SolidShape.Dome, CityLooks.FlameDeep, on + Vector3.down * 0.16f, new Vector3(0.17f, 0.24f, 0.17f), Quaternion.identity);
            for (int j = 0; j < 5; j++) HomeParts.Bar(r, CityLooks.FlameDeep, on + Vector3.down * 0.2f, on + Vector3.down * (0.62f + 0.1f * (j % 2)) + HomeParts.Way(72f * j) * 0.1f, 0.03f, SolidShape.Box);
        }
        HomeParts.Fire(r, G(12.6f, 10.6f), 0.8f, 175, true, 0.45f);
        r.Add(SolidShape.Dome, CityLooks.Soot, G(12.6f, 10.6f, 0.42f), new Vector3(0.52f, 0.34f, 0.52f), Quaternion.Euler(180f, 0f, 0f));
        r = New("the rope-maker's yard");
        NearInsides.Coil(r, G(-18.6f, -6.6f), 0.55f, 0.13f, 5, CityLooks.Linen, Quaternion.identity);
        NearInsides.Coil(r, G(-19.4f, -8f), 0.4f, 0.08f, 5, CityLooks.Rope, Quaternion.identity);
        r = New("rain jars");
        foreach (var h in plan.huts)
        {
            var p = L(h.World(new Vector2(h.wide * 0.5f + 0.75f, -h.deep * 0.2f)));
            if (plan.ways.Exists(w => w.Distance(site.At(p.x, p.y)) < w.wide * 0.5f + 0.5f)) continue;
            HomeParts.Jar(r, G(p.x, p.y), 0.72f, 0.98f, CityLooks.OldPlait, 180 + h.index);
        }
        r = New("bananas and taro");
        foreach (var (u, v, h) in new[] { (22.2f, -9.6f, 2.9f), (21f, -15.6f, 3.4f), (-20f, -13.8f, 3.1f), (-5.6f, -27f, 2.8f), (4.9f, -26.6f, 2.9f) })
            HomeParts.Banana(r, G(u, v), h, 190 + (int)u);
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 3; j++) HomeParts.Taro(r, G(10.4f + 1.15f * i + 0.25f * R(i * 9 + j, 9141), -19f - 1.2f * j, -0.02f), 0.7f + 0.3f * R(i * 5 + j, 9143), 200 + i * 5 + j);
    }

    void Shore()
    {
        foreach (var s in plan.shore)
        {
            var r = New(s.name);
            var at = L(s.at);
            float turn = Turn(s.turn);
            var way = HomeParts.Way(turn);
            float bow = H(at.x + way.x * s.lng * 0.4f, at.y + way.z * s.lng * 0.4f), stern = H(at.x - way.x * s.lng * 0.4f, at.y - way.z * s.lng * 0.4f);
            var c = new KitRecipe("plain", "canoe", BuildingRole.Street, true, 0f, 0f, 1);
            HomeParts.Canoe(c, Vector3.zero, 0f, s.lng, s.name.Length, s.hut == NearVillage.Gleaners ? CityLooks.Coral : CityLooks.FlaxBlue, false, s.lng > 5.5f);
            Tilted(r, c, new Vector3(at.x, (bow + stern) * 0.5f + 0.1f, at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(Mathf.Atan2(stern - bow, s.lng * 0.8f) * Mathf.Rad2Deg, 0f, 0f));
            for (int k = -1; k <= 1; k += 2)
            {
                var p = new Vector3(at.x, 0f, at.y) + way * (k * s.lng * 0.28f);
                var side = HomeParts.Way(turn + 90f) * 0.75f;
                HomeParts.Bar(r, CityLooks.TreeBark, G(p.x - side.x, p.z - side.z, 0.06f), G(p.x + side.x, p.z + side.z, 0.06f), 0.17f);
            }
        }
    }

    void Feet()
    {
        var r = New("wall feet");
        int n = 0;
        foreach (var t in HomeVillageGround.Tucked(plan))
        {
            var home = plan.huts[t.hut];
            float past = home.Outside(t.at);
            var at = L(past < 0.85f ? t.at + (t.at - home.at).normalized * (0.85f - past) : t.at);
            if (plan.ways.Exists(w => w.Distance(site.At(at.x, at.y)) < w.wide * 0.5f + 0.6f)) continue;
            var foot = G(at.x, at.y, -0.03f);
            n++;
            if (n % 2 == 0) continue;
            if (n % 3 == 0) HomeParts.Bush(r, foot, new Vector3(1f, 0.85f, 1f) * (0.6f + 0.4f * t.size), n % 4 == 1 ? CityLooks.FlaxBlue : CityLooks.Coral, n);
            else if (n % 5 == 1) HomeParts.Taro(r, foot, 0.45f + 0.25f * t.size, n);
            else HomeParts.Fern(r, foot, 0.5f + 0.45f * t.size, n, n % 7 == 0 ? CityLooks.LeafLight : null);
        }
    }

    void Lights()
    {
        var r = New("lamps on the ways");
        foreach (var (u, v, a) in new[] { (2.1f, 30.4f, -1f), (-2f, 23.4f, 1f), (2.2f, 17.9f, -1f), (7.3f, -12.4f, -1f), (-9.7f, -15.6f, 1f), (22.4f, -9.8f, 1f), (-25.4f, 18.4f, -1f), (-35.1f, -14.6f, -1f), (11.9f, 8.3f, -1f) })
            LampPost(r, G(u, v), 2.3f, new Vector3(a, 0f, 0.1f), 220 + (int)u);
        r = New("the hill path's rope");
        var hill = plan.ways.Find(w => w.name == NearVillageMade.HillWay).line;
        const int every = 7;
        Vector2 Beside(int i)
        {
            var way = (L(hill[Mathf.Min(hill.Length - 1, i + 1)]) - L(hill[Mathf.Max(0, i - 1)])).normalized;
            return L(hill[i]) + new Vector2(way.y, -way.x) * 0.95f;
        }
        int from = System.Array.FindIndex(hill, p => L(p).y < -33.5f);
        for (int i = from, k = 0; i + every < hill.Length; i += every, k++)
        {
            Vector2 p = Beside(i), q = Beside(i + every);
            HomeParts.Bar(r, CityLooks.Drift, G(p.x, p.y, -0.3f), G(p.x, p.y, 0.95f), 0.11f);
            HomeParts.Bar(r, CityLooks.Linen, G(p.x, p.y, 0.86f), G(q.x, q.y, 0.86f), 0.05f, SolidShape.Box);
            if (k % 6 != 2) continue;
            var off = p + (p - L(hill[i])) * 0.45f;
            LampPost(r, G(off.x, off.y), 2f, new Vector3(p.x - off.x, 0f, p.y - off.y), 240 + i);
        }
    }

    public static readonly Vector2[] WalkPalms = Planted();

    static Vector2[] Planted()
    {
        var list = new List<Vector2>();
        for (int k = 0; k < 10; k++)
        {
            float u = NearVillageMade.WalkFrom + 3.4f + 6.1f * k;
            list.Add(new Vector2(u, -33.6f + 0.5f * R(k, 9151)));
            if (Mathf.Abs(u + 0.5f) > 6.5f && Mathf.Abs(u - NearVillageMade.PansWay) > 1.6f && Mathf.Abs(u + 8f) > 1.6f) list.Add(new Vector2(u + 1.2f * (R(k, 9153) - 0.5f), -25.3f - 0.4f * R(k, 9155)));
        }
        return list.ToArray();
    }
}
