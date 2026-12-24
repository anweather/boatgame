using UnityEngine;
using static ChalkOutdoors;

// The chalk quarter's harbour: the quay's stone face, its steps, crane, bollards and boats, and the shipyard with its timber, saw pit, steam box and quote board.
public static class ChalkHarbour
{
    static void Boat(ChalkLaid l, Vector2 at, float turn, float length, bool mast, int seed, string band)
    {
        l.Piece("boat", new Vector3(at.x, -0.22f, at.y), turn, r =>
        {
            float half = length * 0.17f, deep = length * 0.13f + 0.12f;
            var g = new Grown(r);
            Vector3 P(int i, int j, float shrink)
            {
                float s = j / 8f * 2f - 1f, h = half * shrink * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(s), 2.4f))) * (s < 0f ? 1f - 0.2f * s * s : 1f), a = (i / 4f - 1f) * Mathf.PI * 0.5f;
                float top = deep * (0.72f + 0.42f * s * s);
                return new Vector3(Mathf.Sin(a) * h, top - (top + deep * 0.3f * (1f - s * s)) * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.7f), s * length * 0.5f);
            }
            g.Sheet(8, 8, (i, j) => P(i, j, 1f), (i, _) => i is 0 or 7 ? band : i is 1 or 6 ? Oak : Iron, false, true);
            g.Sheet(8, 8, (i, j) => P(i, j, 0.93f) + Vector3.up * 0.03f, (_, _) => Dark);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, Ash, new Vector3(0f, deep * 0.42f, length * (-0.22f + 0.2f * k)), new Vector3(half * 1.8f, 0.06f, 0.26f), Quaternion.identity);
            if (!mast)
            {
                foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Ash, new Vector3(s * half * 0.4f, deep * 0.56f, -length * 0.36f), new Vector3(s * half * 0.5f, deep * 0.6f, length * 0.3f), 0.06f, SolidShape.Box);
                ChalkThings.Pot(r, new Vector3(0f, deep * 0.1f, length * 0.3f), 0.55f);
                return;
            }
            float high = length * 0.95f;
            ChalkParts.Bar(r, Ash, new Vector3(0f, 0f, length * 0.08f), new Vector3(0f, high, length * 0.05f), 0.13f);
            ChalkParts.Bar(r, Ash, new Vector3(0f, deep + 0.75f, length * 0.05f), new Vector3(0.2f, deep + 0.9f, -length * 0.44f), 0.09f);
            for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Linen : Wool, new Vector3(0.05f, deep + 0.9f, -length * (0.02f + 0.1f * k)), new Vector3(0.3f, length * 0.11f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
            foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Rope, new Vector3(0f, high * 0.94f, length * 0.05f), new Vector3(s * half * 0.9f, deep * 0.8f, 0f), 0.03f, SolidShape.Box);
            ChalkParts.Bar(r, Rope, new Vector3(0f, high * 0.94f, length * 0.05f), new Vector3(0f, deep * 1.1f, length * 0.49f), 0.03f, SolidShape.Box);
            ChalkParts.Cloth(r, seed % 2 == 0 ? Blue : Gold, new Vector3(0f, high, length * 0.05f), new Vector3(0.5f, high - 0.1f, -length * 0.14f), 0.3f, seed, 0.2f);
            ChalkParts.Sack(r, new Vector3(0f, deep * 0.15f, -length * 0.3f), 0.8f, 0.7f, 0.7f, Wool, 10f, seed);
        });
    }

    public static void Harbour(ChalkLaid l)
    {
        QuayAndGear(l);
        TablesAndBoats(l);
    }

    static void QuayAndGear(ChalkLaid l)
    {
        const float top = 1.72f;
        for (int k = 0; k < 12; k++)
        {
            float x0 = 266.6f + k * 5.95f, x1 = x0 + 5.95f;
            int salt = k;
            l.Piece("quay wall", new Vector3(x0, 0f, 213.4f), 0f, r =>
            {
                r.Box(White, new Vector3(0f, -4.4f, 0f), new Vector3(5.95f, top - 0.24f, 0.9f));
                r.Box(Sarsen, new Vector3(0f, top - 0.24f, -0.12f), new Vector3(2.96f, top + 0.04f, 1.1f));
                r.Box(ChalkParts.OldLime, new Vector3(2.99f, top - 0.24f, -0.12f), new Vector3(5.95f, top + 0.04f, 1.1f));
                for (int j = 0; j < 4; j++) for (int i = 0; i < 7; i++) if ((i + j) % 2 == 0) ChalkParts.Quad(r, j == 0 ? ChalkParts.Hedge : Flint, new Vector3(i * 0.85f, -0.3f + j * 0.44f, -0.012f), new Vector3(i * 0.85f + 0.82f, -0.3f + j * 0.44f, -0.012f), new Vector3(i * 0.85f + 0.82f, 0.1f + j * 0.44f, -0.012f), new Vector3(i * 0.85f, 0.1f + j * 0.44f, -0.012f), Vector3.back);
                r.Add(SolidShape.Round, Dark, new Vector3(1.4f, top + 0.4f, 0.4f), new Vector3(0.34f, 0.8f, 0.34f), Quaternion.identity);
                r.Add(SolidShape.Round, Iron, new Vector3(1.4f, top + 0.84f, 0.4f), new Vector3(0.44f, 0.16f, 0.44f), Quaternion.identity);
                r.Add(SolidShape.Round, Rope, new Vector3(1.4f, top + 0.3f, 0.4f), new Vector3(0.46f, 0.2f, 0.46f), Quaternion.identity);
                if (salt % 3 == 1) for (int j = 0; j < 9; j++) r.Box(Iron, new Vector3(4f, -0.8f + 0.28f * j, -0.16f), new Vector3(4.5f, -0.75f + 0.28f * j, -0.08f));
            });
        }
        l.Piece("landing stair", new Vector3(297f, 0f, 211f), 0f, r =>
        {
            for (int k = 0; k < 6; k++) r.Box(k % 2 == 0 ? Sarsen : ChalkParts.OldLime, new Vector3(0f, -4.4f, 0.4f * k), new Vector3(4.6f, 0.62f + 0.185f * k, 2.42f));
        });
        l.Piece("landing stage", new Vector3(296.4f, 0f, 200f), 0f, r =>
        {
            for (int k = 0; k < 24; k++) r.Box(k % 3 == 0 ? Oak : k % 3 == 1 ? Grey : ChalkParts.Worn, new Vector3(1.4f, 0.5f, 0.46f * k), new Vector3(4.6f + 0.1f * U(k, 9051), 0.62f, 0.46f * k + 0.43f));
            foreach (float x in new[] { 1.5f, 4.5f })
            {
                r.Box(Dark, new Vector3(x - 0.12f, 0.24f, 0f), new Vector3(x + 0.12f, 0.5f, 11.04f));
                for (int k = 0; k < 5; k++)
                {
                    r.Add(SolidShape.Round, Dark, new Vector3(x + (x < 3f ? -0.2f : 0.2f), -1.4f, 0.3f + 3.2f * k), new Vector3(0.32f, 5.6f + (k == 0 ? 1.2f : 0f), 0.32f), Quaternion.identity);
                    r.Add(SolidShape.Cone, White, new Vector3(x + (x < 3f ? -0.2f : 0.2f), 1.5f + (k == 0 ? 0.6f : 0f), 0.3f + 3.2f * k), new Vector3(0.36f, 0.2f, 0.36f), Quaternion.identity);
                }
            }
            ChalkParts.Lamp(r, new Vector3(1.3f, 3.05f, 0.75f), 0.3f, 1.3f);
            ChalkParts.Bar(r, Dark, new Vector3(1.3f, 1.8f, 0.3f), new Vector3(1.3f, 3.1f, 0.3f), 0.14f, SolidShape.Box);
            ChalkParts.Bar(r, Dark, new Vector3(1.3f, 3.05f, 0.3f), new Vector3(1.3f, 3.05f, 0.8f), 0.1f, SolidShape.Box);
        });
        l.Piece("quay crane", l.On(new Vector2(312.5f, 215.6f)), 0f, r =>
        {
            r.Add(SolidShape.Round, Sarsen, new Vector3(0f, 0.15f, 0f), new Vector3(2f, 0.4f, 2f), Quaternion.identity);
            ChalkParts.Bar(r, Dark, Vector3.zero, new Vector3(0f, 5.4f, 0f), 0.42f);
            ChalkParts.Slat(r, Oak, new Vector3(0f, 1.6f, 0f), new Vector3(-0.6f, 7.2f, -4.6f), 0.34f, 0.3f, Vector3.right);
            ChalkParts.Slat(r, Oak, new Vector3(0f, 5.3f, 0.6f), new Vector3(-0.55f, 6.9f, -4.3f), 0.22f, 0.22f, Vector3.right);
            r.Add(SolidShape.Round, Oak, new Vector3(0f, 1.9f, 1.2f), new Vector3(2.6f, 0.5f, 2.6f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Round, Dark, new Vector3(0f, 1.9f, 1.2f), new Vector3(2.1f, 0.56f, 2.1f), Quaternion.Euler(0f, 0f, 90f));
            ChalkParts.Bar(r, Rope, new Vector3(-0.6f, 7.1f, -4.55f), new Vector3(-0.6f, 2.5f, -4.55f), 0.06f);
            ChalkParts.Sack(r, new Vector3(-0.6f, 1.3f, -4.55f), 1f, 1.2f, 0.9f, Wool, 20f, 3);
            ChalkParts.Bar(r, Rope, new Vector3(-0.6f, 7.1f, -4.55f), new Vector3(0f, 2.6f, 0.9f), 0.05f);
        });
        l.Stand(ChalkThings.Bales(3, 3, 2, 2), new Vector2(323.6f, 216.4f), 0f);
        l.Stand(ChalkThings.Bales(4, 2, 1, 2), new Vector2(327.6f, 216.2f), 12f);
        l.Stand(ChalkThings.Heap(5, "sacks"), new Vector2(317.4f, 216f), 0f);
        l.Stand(ChalkThings.Casks(6, 3), new Vector2(309.2f, 222.4f), 160f);
        l.Stand(ChalkThings.Heap(7, "crab pots"), new Vector2(273.4f, 215.4f), 0f);
        l.Stand(ChalkThings.Heap(8, "crab pots"), new Vector2(274.8f, 215.7f), 30f);
        l.Stand(ChalkThings.Heap(9, "rope"), new Vector2(289.4f, 215.5f), 0f);
        l.Stand(Bench(), new Vector2(293.2f, 222.7f), 0f);
    }

    static void TablesAndBoats(ChalkLaid l)
    {
        for (int k = 0; k < 2; k++)
        {
            float x = 279.6f + 4.6f * k;
            l.Stand(ChalkThings.Table(20 + k, 1.7f, 0.75f), new Vector2(x, 221.2f), 0f);
            foreach (int s in new[] { -1, 1 }) l.Stand(ChalkThings.Form(1, 1.5f), new Vector2(x, 221.2f + s * 0.66f), 0f);
        }
        Boat(l, new(291.2f, 211.2f), 88f, 7.5f, true, 2, Blue);
        Boat(l, new(305.6f, 203.4f), 176f, 9.5f, true, 3, Gold);
        Boat(l, new(293.6f, 202.6f), 6f, 5f, false, 4, Wool);
        Boat(l, new(276.6f, 211.4f), 94f, 5.4f, false, 5, Blue);
        Boat(l, new(330.6f, 210.6f), 91f, 8.4f, true, 6, White);
        Boat(l, new(284f, 186f), 215f, 6.6f, true, 7, Gold);
        foreach (var (x, z, turn) in new[] { (259.6f, 206.4f, 62f), (257.4f, 200.4f, 74f), (259f, 211.6f, 48f) })
        {
            var g = l.On(new Vector2(x, z));
            Boat(l, new Vector2(x, z), turn, 5.2f, false, 8, z > 205f ? Pale : Wool);
            var last = l.all[^1];
            l.all[^1] = (last.recipe, new Vector3(x, g.y + 0.22f, z), turn);
        }
        l.Piece("drying nets", l.On(new Vector2(256.6f, 217.6f)), 20f, r =>
        {
            for (int k = 0; k < 4; k++) ChalkParts.Bar(r, Ash, new Vector3(1.9f * k, -0.3f, 0f), new Vector3(1.9f * k, 2.1f, 0f), 0.1f);
            ChalkParts.Bar(r, Ash, new Vector3(-0.2f, 2.05f, 0f), new Vector3(5.9f, 2.05f, 0f), 0.08f);
            for (int k = 0; k < 3; k++) ChalkParts.Cloth(r, CityLooks.Net, new Vector3(0.1f + 1.9f * k, 2f, 0f), new Vector3(1.8f + 1.9f * k, 2f, 0f), 1.3f + 0.3f * U(k, 9052), k, 0.3f);
        });
        l.Piece("the city's sign", l.On(new Vector2(293.8f, 215.4f)), 0f, r =>
        {
            foreach (float x in new[] { -1.5f, 1.5f }) ChalkParts.Bar(r, Dark, new Vector3(x, -0.3f, 0f), new Vector3(x, 4.2f, 0f), 0.22f, SolidShape.Box);
            r.Box(Flint, new Vector3(-1.6f, 2.5f, -0.07f), new Vector3(1.6f, 4f, 0.07f));
            ChalkThings.HorseMark(r, new Vector3(0f, 3.22f, -0.09f), 0.0215f, Vector3.right, White);
            ChalkThings.HorseMark(r, new Vector3(0f, 3.22f, 0.09f), 0.0215f, Vector3.right, White);
            r.Add(SolidShape.Prism, Straw, new Vector3(0f, 4.42f, 0f), new Vector3(0.9f, 0.6f, 3.9f), Quaternion.Euler(0f, 90f, 0f));
        });
        l.Piece("harbour mark", new Vector3(282f, -0.3f, 160f), 0f, r =>
        {
            for (int k = 0; k < 4; k++) ChalkParts.Bar(r, Dark, new Vector3(Mathf.Cos(k * 1.571f) * 1.3f, -3f, Mathf.Sin(k * 1.571f) * 1.3f), new Vector3(0f, 4.6f, 0f), 0.24f);
            r.Add(SolidShape.Round, White, new Vector3(0f, 3.4f, 0f), new Vector3(1.4f, 1.1f, 1.4f), Quaternion.identity);
            ChalkParts.Lamp(r, new Vector3(0f, 5.4f, 0f), 0.3f, 2f);
        });
    }

    public static void Yard(ChalkLaid l)
    {
        var up = ChalkQuarterGround.SlipUp;
        float turn = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg;
        Vector2 S(float u, float v) => ChalkQuarterGround.OnSlip(u, v);
        var stern = S(ChalkShip.Foot, 0f);
        foreach (var r in ChalkShip.Of(l.state)) l.all.Add((r, new Vector3(stern.x, ChalkQuarterGround.SlipLevel(ChalkShip.Foot), stern.y), turn));
        void At(KitRecipe piece, float u, float v, float by, float raised = 0f) => l.Stand(piece, S(u, v), turn + by, ChalkQuarterGround.SlipLevel(u) + raised);
        KitRecipe Stack(int seed, float length, int across, int high, string look) => ChalkThings.Piece("timber stack", length, across * 0.44f, seed, r =>
        {
            foreach (float x in new[] { 0.6f, length * 0.5f, length - 0.6f }) r.Box(Dark, new Vector3(x - 0.12f, -0.1f, 0f), new Vector3(x + 0.12f, 0.2f, across * 0.44f));
            for (int j = 0; j < high; j++)
                for (int k = 0; k < across - (j % 2); k++) r.Box((k + j) % 3 == 0 ? Dark : look, new Vector3(0.4f * ChalkParts.U(seed, j * 9 + k, 9061), 0.2f + 0.36f * j, 0.02f + 0.44f * (k + (j % 2) * 0.5f)), new Vector3(length - 0.5f * ChalkParts.U(seed, j * 7 + k, 9062), 0.54f + 0.36f * j, 0.42f + 0.44f * (k + (j % 2) * 0.5f)));
        });
        At(Stack(3, 8.5f, 5, 4, Oak), 55f, 14.6f, 90f);
        At(Stack(4, 7f, 4, 3, CityLooks.FreshPlank), 32.5f, 13.2f, 90f);
        At(Stack(5, 6f, 4, 2, Oak), 27.4f, 30f, 10f);
        At(Stack(6, 7.5f, 5, 3, CityLooks.FreshPlank), 63.6f, 26f, 5f);
        At(ChalkThings.Piece("crooked oaks", 5f, 3f, 7, r =>
        {
            CrookedOaks(r);
        }), 9f, 26.5f, 60f);
        At(ChalkThings.Piece("saw pit", 6f, 2.6f, 8, r =>
        {
            foreach (float x in new[] { 0.3f, 5.5f }) foreach (float z in new[] { 0.5f, 2f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0f, z + (z < 1f ? -0.35f : 0.35f)), new Vector3(x, 1.75f, z), 0.2f, SolidShape.Box);
            foreach (float x in new[] { 0.3f, 5.5f }) r.Box(Dark, new Vector3(x - 0.12f, 1.7f, 0.2f), new Vector3(x + 0.12f, 1.92f, 2.4f));
            r.Box(Oak, new Vector3(-0.4f, 1.92f, 0.9f), new Vector3(6.4f, 2.42f, 1.42f));
            r.Box(Iron, new Vector3(3.1f, 0.7f, 1.12f), new Vector3(3.36f, 3.2f, 1.15f));
            foreach (float y in new[] { 0.7f, 3.2f }) ChalkParts.Bar(r, Ash, new Vector3(3.2f, y, 0.8f), new Vector3(3.2f, y, 1.5f), 0.07f);
            r.Add(SolidShape.Dome, Gold, new Vector3(3.2f, 0.12f, 1.1f), new Vector3(1.7f, 0.34f, 1.3f), Quaternion.identity);
            r.Box(Oak, new Vector3(0.6f, 1.92f, 1.6f), new Vector3(5.3f, 2f, 2.3f));
        }), 13.2f, 31.5f, 100f);
        At(ChalkThings.Piece("steam box", 7f, 2.2f, 9, r =>
        {
            foreach (float x in new[] { 2.4f, 4.4f, 6.4f }) foreach (float z in new[] { 0.7f, 1.5f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0f, z), new Vector3(x, 1.1f, z), 0.16f, SolidShape.Box);
            r.Box(Oak, new Vector3(1.6f, 1.1f, 0.65f), new Vector3(7f, 1.75f, 1.55f));
            foreach (float x in new[] { 2.2f, 3.7f, 5.2f, 6.7f }) r.Box(Iron, new Vector3(x, 1.07f, 0.61f), new Vector3(x + 0.1f, 1.79f, 1.59f));
            r.Box(Flint, new Vector3(0f, 0f, 0.3f), new Vector3(1.5f, 1f, 1.9f));
            r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(0.75f, 1.35f, 1.1f), new Vector3(1.3f, 0.7f, 1.3f), Quaternion.identity);
            ChalkThings.Fire(r, new Vector3(0.75f, 0.05f, 0.05f), 9, 1.2f);
            ChalkParts.Stack(r, new Vector3(0.1f, 0f, 1.95f), 0.7f, 0.6f, 3.4f, 9);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, Linen, new Vector3(7.3f + 0.3f * k, 1.8f + 0.5f * k, 1.1f), Vector3.one * (0.5f + 0.25f * k), Quaternion.identity);
        }), 29.8f, 21.4f, 90f);
        At(ChalkThings.Piece("the yard's board", 2.4f, 0.4f, 10, r =>
        {
            YardBoard(l, r);
        }), 60.5f, 12.4f, -58f);
        for (int k = 0; k < 4; k++) At(ChalkThings.Piece("tar barrel", 0.7f, 0.7f, k, r => ChalkParts.Barrel(r, new Vector3(0.35f, 0f, 0.35f), 0.68f, 0.95f, Iron)), 14.6f + 0.8f * (k % 2), 14f + 0.8f * (k / 2), 0f);
        if (l.state == 2)
        {
            At(ChalkThings.Piece("a rib on the ground", 7f, 5.4f, 12, r =>
            {
                RibOnTheGround(r);
            }), 47f, 13.4f, 90f);
        }
        if (l.state >= 4)
            for (int k = 0; k < 2; k++) At(ChalkThings.Piece("a spar on trestles", 11f, 1f, 13 + k, r =>
            {
                foreach (float x in new[] { 1.5f, 5.5f, 9.5f }) { ChalkParts.Bar(r, Dark, new Vector3(x, 0f, 0.1f), new Vector3(x, 0.8f, 0.5f), 0.14f, SolidShape.Box); ChalkParts.Bar(r, Dark, new Vector3(x, 0f, 0.9f), new Vector3(x, 0.8f, 0.5f), 0.14f, SolidShape.Box); }
                ChalkParts.Bar(r, CityLooks.FreshPlank, new Vector3(0f, 1f, 0.5f), new Vector3(11f, 1f, 0.5f), 0.4f);
            }), 46f, 12.6f + 1.4f * k, 90f);
    }

    static void CrookedOaks(KitRecipe r)
    {
        for (int k = 0; k < 7; k++)
        {
            Vector3 last = Vector3.zero;
            for (int j = 0; j <= 4; j++)
            {
                float a = 0.3f + 0.42f * j;
                var p = new Vector3(0.4f + 0.24f * k + 2.6f * (1f - Mathf.Cos(a)), 0.2f + 0.15f * (k % 3), 0.1f + 0.1f * k + 2.4f * Mathf.Sin(a));
                if (j > 0) ChalkParts.Slat(r, k % 2 == 0 ? Oak : Dark, last, p, 0.26f, 0.24f, Vector3.up);
                last = p;
            }
        }
    }

    static void RibOnTheGround(KitRecipe r)
    {
        Vector3 last = Vector3.zero;
        for (int k = 0; k <= 12; k++)
        {
            float t = k / 6f - 1f;
            var p = new Vector3(3.5f + Mathf.Sign(t) * 3.3f * Mathf.Pow(1f - Mathf.Pow(1f - Mathf.Abs(t), 2.7f), 1f / 2.7f), 0.24f, 0.3f + 4.9f * Mathf.Abs(t));
            if (k > 0) ChalkParts.Slat(r, k % 3 == 0 ? CityLooks.FreshPlank : Oak, last, p, 0.3f, 0.24f, Vector3.up);
            last = p;
        }
        ChalkParts.Slat(r, Ash, new Vector3(0.3f, 0.4f, 4.6f), new Vector3(6.7f, 0.4f, 4.6f), 0.16f, 0.1f, Vector3.up);
    }

    static void YardBoard(ChalkLaid l, KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.1f }) ChalkParts.Bar(r, Dark, new Vector3(x + 0.1f, -0.2f, 0.2f), new Vector3(x + 0.1f, 2.7f, 0.2f), 0.18f, SolidShape.Box);
        r.Box(White, new Vector3(0.1f, 1.05f, 0.12f), new Vector3(2.3f, 2.3f, 0.26f));
        for (int k = 0; k < 5; k++)
        {
            float x = 0.36f + 0.42f * k;
            r.Box(k < l.state ? Red : Flint, new Vector3(x - 0.13f, 1.9f, 0.08f), new Vector3(x + 0.13f, 2.16f, 0.13f));
            for (int j = 0; j < 3; j++) r.Box(Dark, new Vector3(x - 0.12f, 1.2f + 0.2f * j, 0.09f), new Vector3(x + (j < 2 ? 0.12f : 0.02f), 1.26f + 0.2f * j, 0.13f));
        }
        r.Add(SolidShape.Prism, Straw, new Vector3(1.2f, 2.86f, 0.2f), new Vector3(0.9f, 0.5f, 2.8f), Quaternion.Euler(0f, 90f, 0f));
        ChalkParts.Lamp(r, new Vector3(1.2f, 2.62f, -0.1f), 0.15f, 0.9f);
    }
}
