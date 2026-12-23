using System;
using UnityEngine;

// The heart of the stilt city's tide temple (docs/design/cities/stilt/architecture.md, "The tide temple"; the study, docs/design/studies/city-from-ground/quarters/stilt/inside/): a round well in the middle of its deck where the water moves under the floor, the flood post standing in it out of the mud with every great flood's mark cut, shelled and named on it (the oldest lowest, the worst over one's head), a kerb worn by hands with candles on it, a stair of black planks that winds once round the well from the deck to the mark keepers' lookout, strings of shell hung in the well's light, blinds let down between the outer posts but on the four quarters, the first canoe slung under the roof, seats and mats in rings that all face the well, and the keepers' corner. In the temple's own frame, degrees round it from its front.
public static class StiltHeart
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat, Grey = StiltParts.GreyPole;
    public const float Well = 1.5f, StairIn = 1.95f, StairOut = 3.05f, StairFrom = 60f, StairRound = 330f, Bay = 30f, WindowsOut = 9.6f, Ledge = 3.16f, Edge = 3.62f, Head = 2f;
    public const int Treads = 44;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    public static float StairAt(float y, float up) => StairFrom + StairRound * y / up;

    public static float HoleFrom(float up) => StairAt(up - Head - 0.25f, up);

    static bool OverTheStair(float degrees, float up) => Mathf.Repeat(degrees - HoleFrom(up), 360f) < StairFrom + StairRound - HoleFrom(up);

    public static void Lay(KitRecipe r, Func<float, float, float, Vector3> on, Vector3 c, float up, float reach, float eaves, float sea, float bed, int seed)
    {
        Post(r, c, sea, bed, up, seed);
        Kerb(r, on, seed);
        Stair(r, on, up, seed);
        Lookout(r, on, up, seed);
        r.Within = true;
        Hung(r, on, c, up, reach, eaves, seed);
        r.Within = false;
        r.Inside = true;
        Rings(r, on, c, seed);
        r.Inside = false;
        float half = reach + 0.2f;
        var lit = new KitStorey { lo = new Vector3(c.x - half, 0f, c.z - half), hi = new Vector3(c.x + half, up, c.z + half), faces = true, doors = { on(0f, WindowsOut - 1f, 1.4f) }, fire = c + Vector3.up * 1.25f, fireMost = 1f };
        for (int k = 0; k < 4; k++)
        {
            var p = k == 0 ? c + Vector3.up * 0.7f : on(90f * k, WindowsOut, 1.4f);
            lit.Open((new Vector3(p.x, p.y, p.z), k == 0 ? 2.4f : 3f));
        }
        var hearth = StiltThings.Hearth(seed + 5, true, null);
        r.Inside = true;
        var at = on(180f, 5.6f, 0f);
        r.Place(hearth, at.x, at.z, 180f, 0f);
        r.Inside = false;
        lit.lamp = StiltRoom.FireOf(hearth, at, 180f) + Vector3.up * 0.12f;
        lit.flame = lit.lamp;
        r.storeys.Add(lit);
    }

    static void Post(KitRecipe r, Vector3 c, float sea, float bed, float up, int seed)
    {
        r.Begin(KitPart.Post, Black);
        float foot = bed - 0.5f, top = up + 0.95f;
        StiltParts.Slat(r, Black, c + Vector3.up * foot, c + Vector3.up * top, 0.46f, 0.46f, Vector3.forward, SolidShape.Smooth);
        StiltParts.Slat(r, Shell, c + Vector3.up * top, c + Vector3.up * (top + 0.14f), 0.54f, 0.54f, Vector3.forward, SolidShape.Smooth);
        float[] floods = { sea + 0.35f, sea + 0.62f, sea + 1.02f, sea + 1.2f, sea + 1.75f, sea + 2.15f, sea + 2.7f, 0.34f, 2.25f };
        for (int k = 0; k < floods.Length; k++)
        {
            var at = c + Vector3.up * floods[k];
            bool worst = k == floods.Length - 1;
            r.Add(SolidShape.Smooth, worst ? Wax : Shell, at, new Vector3(0.52f, worst ? 0.1f : 0.055f, 0.52f), Quaternion.identity);
            for (int j = 0; j < 6; j++) StiltThings.Slab(r, Shell, at + new Vector3(0.235f * Mathf.Cos(j * 1.047f), 0.09f, 0.235f * Mathf.Sin(j * 1.047f)), new Vector3(0.03f, 0.05f + 0.05f * U(seed, k * 6 + j, 7401), 0.03f), -60f * j);
            for (int j = 0; j < (worst ? 6 : 3); j++)
            {
                float a = 2.1f * j + 1.3f * k, l = worst ? 0.62f : 0.26f + 0.16f * U(seed, k * 5 + j, 7403);
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                StiltParts.Slat(r, worst || j == 0 ? Tannin : CityLooks.Madder, at + way * 0.25f, at + way * 0.3f + Vector3.down * l, 0.085f, 0.014f, way);
            }
            if (floods[k] < 0f) continue;
            var face = at + new Vector3(0f, worst ? -0.26f : 0.2f, -0.3f);
            StiltParts.Lettered(r, face, Vector3.right, 0.62f, 0.18f, 4, seed + k);
        }
        for (float y = sea + 0.2f; y < 2.1f; y += 0.105f)
            StiltThings.Slab(r, Grey, c + new Vector3(0f, y, -0.235f), new Vector3(Mathf.RoundToInt(y / 0.105f) % 5 == 0 ? 0.2f : 0.1f, 0.016f, 0.012f));
    }

    static void Kerb(KitRecipe r, Func<float, float, float, Vector3> on, int seed)
    {
        r.Begin(KitPart.Wall, Black);
        const int sides = 20;
        float wide = 2f * (Well + 0.27f) * Mathf.Tan(Mathf.PI / sides);
        for (int k = 0; k < sides; k++)
        {
            float a = 360f * k / sides;
            var turn = Quaternion.Euler(0f, -a, 0f);
            r.Add(SolidShape.Box, k % 3 == 0 ? Mangrove : Black, on(a, Well + 0.12f, 0.14f), new Vector3(wide * 0.94f, 0.62f, 0.2f), turn);
            r.Add(SolidShape.Box, StiltParts.Pale, on(a, Well + 0.13f, 0.48f), new Vector3(wide * 1.0f, 0.06f, 0.3f), turn * Quaternion.Euler(0f, 0f, 1.6f * (U(seed, k, 7405) - 0.5f)));
            if (k % 2 == 0) r.Add(SolidShape.Box, Shell, on(a, Well + 0.225f, 0.26f), new Vector3(0.12f, 0.12f, 0.02f), turn * Quaternion.Euler(0f, 0f, 45f));
        }
        for (int k = 0; k < 15; k++)
        {
            float a = 24f * k + 12f + 8f * (U(seed, k, 7407) - 0.5f), high = 0.07f + 0.13f * U(seed, k, 7409);
            var p = on(a, Well + 0.13f, 0.51f);
            StiltThings.Disc(r, Shell, p, 0.17f, 0.03f);
            r.Add(SolidShape.Smooth, Wax, p + Vector3.up * (0.03f + high * 0.5f), new Vector3(0.07f, high, 0.07f), Quaternion.identity);
            r.Glow(SolidShape.Round, CityLooks.Glow, p + Vector3.up * (0.07f + high), new Vector3(0.05f, 0.1f, 0.05f), Quaternion.identity);
        }
    }

    static void Stair(KitRecipe r, Func<float, float, float, Vector3> on, float up, int seed)
    {
        r.Begin(KitPart.Stair, Black);
        float each = StairRound / Treads, mid = (StairIn + StairOut) * 0.5f, deep = 2f * StairOut * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad) + 0.05f;
        for (int k = 1; k < Treads; k++)
        {
            float a = StairFrom + each * k, y = up * k / Treads;
            r.Add(SolidShape.Box, StiltParts.BoardLook(seed, k + 60, 0.55f), on(a, mid, y - 0.035f), new Vector3(deep, 0.07f, StairOut - StairIn), Quaternion.Euler(0f, -a, 0f));
            foreach (float out_ in new[] { StairIn, StairOut })
            {
                float b = a + each;
                StiltParts.Slat(r, Mangrove, on(a - 0.4f, out_, y - 0.1f), on(b, out_, y + up / Treads - 0.1f), 0.07f, 0.22f, on(a, 1f, 0f) - on(a, 0f, 0f));
                StiltParts.Bar(r, Grey, on(a, out_, y + 0.95f), on(b, out_, y + up / Treads + 0.95f), out_ > mid ? 0.075f : 0.055f);
                if (k % 3 == 1) StiltParts.Bar(r, Grey, on(a, out_, y - 0.1f), on(a, out_, y + 0.97f), 0.055f);
            }
        }
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 8; k++)
        {
            float a = 45f * k + 22.5f, turned = Mathf.Repeat(a - StairFrom, 360f), y = up * turned / StairRound - 0.18f;
            if (y < 0.6f || y > up - 0.5f) continue;
            float post = Mathf.Lerp(4.4f, 3.05f, y / (up + 2.95f));
            StiltParts.Bar(r, Mangrove, on(a, post, y - 0.35f), on(a, StairOut - 0.02f, y), 0.13f);
            StiltParts.Bar(r, Mangrove, on(a, post, y), on(a, StairIn, y), 0.12f);
        }
    }

    static void Lookout(KitRecipe r, Func<float, float, float, Vector3> on, float up, int seed)
    {
        r.Begin(KitPart.Decking, Black);
        const int boards = 60;
        float each = 360f / boards;
        for (int k = 0; k < boards; k++)
        {
            float a = each * (k + 0.5f), from = OverTheStair(a, up) ? Ledge : Well + 0.05f, wide = 2f * Edge * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad);
            r.Add(SolidShape.Box, StiltParts.BoardLook(seed, k + 90, 0.35f), on(a, (from + Edge) * 0.5f, up - StiltParts.Board * 0.5f - 0.004f * (k % 3)), new Vector3(wide, StiltParts.Board, Edge - from), Quaternion.Euler(0f, -a, 0f));
        }
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 12; k++)
        {
            float a = 30f * k + 7.5f;
            StiltParts.Bar(r, Mangrove, on(a, OverTheStair(a, up) ? Ledge : Well, up - 0.27f), on(a, Edge, up - 0.27f), 0.16f);
        }
        const int rails = 24;
        for (int k = 0; k < rails; k++)
        {
            float a = 360f * k / rails, b = a + 360f / rails;
            foreach (float y in new[] { 0.5f, 0.98f }) StiltParts.Bar(r, Grey, on(a, Well + 0.1f, up + y), on(b, Well + 0.1f, up + y), y > 0.6f ? 0.08f : 0.05f);
            if (k % 2 == 0) StiltParts.Bar(r, Grey, on(a, Well + 0.1f, up - 0.1f), on(a, Well + 0.1f, up + 1f), 0.07f);
            if (!OverTheStair(a, up) || !OverTheStair(b, up)) continue;
            foreach (float y in new[] { 0.5f, 0.98f }) StiltParts.Bar(r, Grey, on(a, Ledge + 0.04f, up + y), on(b, Ledge + 0.04f, up + y), y > 0.6f ? 0.07f : 0.05f);
            StiltParts.Bar(r, Grey, on(a, Ledge + 0.04f, up - 0.1f), on(a, Ledge + 0.04f, up + 1f), 0.06f);
        }
        float back = HoleFrom(up) - 1f;
        foreach (float y in new[] { 0.5f, 0.98f }) StiltParts.Bar(r, Grey, on(back, Well + 0.1f, up + y), on(back, Ledge + 0.04f, up + y), 0.06f);
    }

    static void Hung(KitRecipe r, Func<float, float, float, Vector3> on, Vector3 c, float up, float reach, float eaves, int seed)
    {
        for (int k = 0; k < 18; k++)
        {
            float a = 20f * k + 5f, l = 0.9f + 1.9f * U(seed, k, 7411), out_ = k % 2 == 0 ? 0.62f : 1.15f;
            var top = on(a, out_, up + 0.1f);
            StiltParts.Bar(r, CityLooks.Rope, on(a, Well + 0.1f, up + 0.08f), top, 0.018f);
            StiltParts.Bar(r, CityLooks.Rope, top, top + Vector3.down * l, 0.01f);
            int shells = Mathf.RoundToInt(l / 0.24f);
            for (int j = 1; j <= shells; j++) r.Add(SolidShape.Dome, (j + k) % 5 == 0 ? Wax : Shell, top + Vector3.down * (l * j / shells), new Vector3(0.1f, 0.05f, 0.08f), Quaternion.Euler(30f * (U(seed, j + k * 9, 7413) - 0.5f), 50f * j, 70f));
        }
        for (int k = 1; k < 12; k++)
        {
            float a = Bay * k;
            if (k % 3 == 0) continue;
            float foot = 0.75f + 0.85f * U(seed, k, 7415);
            const int strips = 5;
            for (int s = 0; s < strips; s++)
            {
                float b = a + (s - 2f) * 5.15f;
                var top = on(b, reach - 0.62f, eaves - 0.1f);
                var low = on(b, reach - 0.6f, foot + 0.03f * (s % 2));
                StiltParts.Slat(r, s % 2 == 0 ? Mat : CityLooks.Plait, top, low, 0.86f, 0.03f, on(b, 1f, 0f) - on(b, 0f, 0f));
            }
            StiltParts.Bar(r, Grey, on(a - 12.6f, reach - 0.6f, foot), on(a + 12.6f, reach - 0.6f, foot), 0.07f);
        }
        var canoe = on(270f, 6.1f, 3.35f);
        StiltParts.Canoe(r, canoe, 8f, 4.6f, seed + 3, true, Black, true);
        foreach (float s in new[] { -1.4f, 1.4f }) foreach (float x in new[] { -0.34f, 0.34f }) StiltParts.Bar(r, CityLooks.Rope, canoe + new Vector3(x + 0.14f * s, 0.05f, s), canoe + new Vector3(x + 1.1f, 1.75f, s * 0.9f), 0.03f);
        for (int k = 0; k < 7; k++)
        {
            float a = 78f + 9f * k;
            var p = on(a, 5.9f, 4.35f - 0.1f * (k % 2));
            StiltParts.Bar(r, CityLooks.Rope, p + Vector3.up * 0.8f, p, 0.02f);
            StiltParts.Slat(r, k % 3 == 1 ? CityLooks.Linen : k % 3 == 0 ? Tannin : CityLooks.Madder, p, p + Vector3.down * (1.2f + 0.35f * U(seed, k, 7417)), 0.5f, 0.02f, on(a, 1f, 0f) - on(a, 0f, 0f));
        }
    }

    static void Rings(KitRecipe r, Func<float, float, float, Vector3> on, Vector3 c, int seed)
    {
        foreach (var (out_, step, stools) in new[] { (5.35f, 10f, false), (6.7f, 12f, true) })
            for (float a = 26f; a < 335f; a += step)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 21f || Mathf.Abs(Mathf.DeltaAngle(a, 90f)) < 9f || Mathf.Abs(Mathf.DeltaAngle(a, 270f)) < 9f || U(seed, (int)(a * 3f + out_), 7419) < 0.12f) continue;
                if (stools && a is > 212f and < 252f) continue;
                var p = on(a + 4f * (U(seed, (int)a, 7421) - 0.5f), out_ + 0.25f * (U(seed, (int)a, 7423) - 0.5f), 0f);
                var piece = stools ? StiltThings.Stool(seed + (int)a) : StiltThings.SeatMat(seed + (int)a);
                r.Place(piece, p.x, p.z, -a, 0f);
            }
        for (int k = 0; k < 36; k++)
        {
            float a = 10f * k + 5f;
            if (Mathf.Repeat(a - StairFrom + 6f, 360f) < 26f) continue;
            r.Add(SolidShape.Box, k % 2 == 0 ? Mat : CityLooks.Plait, on(a, 2.62f, 0.008f + 0.003f * (k % 2)), new Vector3(0.62f, 0.016f, 1.45f), Quaternion.Euler(0f, -a, 0f));
        }
        for (int k = 0; k < 7; k++)
        {
            var p = on(0f, 3.75f + 0.5f * k, 0.007f);
            r.Add(SolidShape.Box, k % 2 == 0 ? Tannin : CityLooks.Madder, p, new Vector3(1.15f, 0.014f, 0.495f), Quaternion.identity);
            foreach (float s in new[] { -0.45f, 0.45f }) StiltThings.Slab(r, Shell, p + new Vector3(s, 0.008f, 0f), new Vector3(0.11f, 0.01f, 0.11f), 45f);
        }
        var desk = on(232f, 8.1f, 0f);
        r.Place(StiltTrades.Work("mark keeper", seed + 7), desk.x, desk.z, 180f - 232f, 0f);
        var seat = on(232f, 7.2f, 0f);
        r.Place(StiltThings.SeatMat(seed + 8), seat.x, seat.z, 180f - 232f, 0f);
        for (int k = 0; k < 5; k++)
        {
            var p = on(StairFrom + 20f + 9f * k, 2.35f + 0.25f * (k % 2), 0f);
            if (k % 2 == 0) StiltThings.Pot(r, p, 0.34f, 0.3f + 0.06f * k, k == 2 ? Wax : CityLooks.Cob, seed + k);
            else StiltParts.Basket(r, p, 0.36f, 0.2f, k == 1 ? Wax : Shell, seed + k);
        }
        for (int k = 0; k < 6; k++)
        {
            var p = on(-40f + 16f * k, Well + 0.52f, 0f);
            StiltThings.Bowl(r, p, 0.17f + 0.05f * U(seed, k, 7425), k % 2 == 0 ? Black : Shell, new[] { Wax, Shell, CityLooks.Stockfish }[k % 3]);
        }
    }
}
