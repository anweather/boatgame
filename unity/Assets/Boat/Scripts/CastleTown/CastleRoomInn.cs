using UnityEngine;

// The inn (#1824): a low dark room round a fire one can sit inside of, barrels on their rack behind a counter that is served from one side and leaned on from the other, benches worn pale, hops and hams on beams black with smoke. A gap at the back is its yard door.
public static class CastleRoomInn
{
    static readonly Color32 Smoked = new(58, 44, 34, 255), Worn = new(146, 108, 70, 255);

    public static void Lay(CastleFit f, float yard)
    {
        float u = f.U, v = f.V, mid = u * 0.5f;
        f.gaps.Add(new CastleGap(2, mid, 1.1f, 2.15f));
        if (yard > 0f) f.gaps.Add(new CastleGap(0, yard, 1f, 2.05f));
        if (yard > 0f) f.Way(0, yard);
        f.Way(2, mid);
        f.gaps.Add(new CastleGap(0, 6.2f, 3.6f, f.H));
        foreach (float x in new[] { -5f, -2.7f, 2.7f, 5f }) f.Pane(2, mid + x, 1.15f, 1f, 1.2f);
        var lime = new Color32(196, 172, 132, 255);
        f.Finish(0f, 2.4f, CastleStuff.Plaster, lime, 0, 1, 2, 3);
        f.Finish(2.4f, f.H, CastleStuff.Plaster, new Color32(134, 110, 80, 255), 0, 1, 2, 3);
        for (int w = 0; w < 4; w++) f.Panels(w, 0.98f, new Color32(92, 62, 42, 255), 1, 0.34f);
        f.Joists(f.H, false, 0.72f, 0.36f, Smoked, new Color32(82, 62, 46, 255));
        f.Soft(() =>
        {
            f.Use(CastleStuff.Flags, new Color32(142, 126, 102, 255));
            f.Toward(Vector3.up, CastleFit.P(0f, 0.015f, 0f), CastleFit.P(u, 0.015f, 0f), CastleFit.P(u, 0.015f, v), CastleFit.P(0f, 0.015f, v));
        });
        Fire(f, 6.2f);
        Bar(f, u - 4.3f, v);
        Tables(f, u, v);
        Hung(f, u, v);
        Guests(f, u, v);
    }

    static void Fire(CastleFit f, float x)
    {
        f.In(x, 0f, 0f, 0f, () =>
        {
            f.Use(CastleStuff.Setts, CastleFit.Brick);
            foreach (float s in new[] { -1f, 1f }) f.m.Box(s < 0f ? -1.85f : 1.4f, s < 0f ? -1.4f : 1.85f, 0f, 1.75f, 0f, 1.5f, CastleMason.Side.Under | CastleMason.Side.Back);
            f.Use(CastleStuff.Rubble, new Color32(44, 36, 30, 255));
            f.Sheet(-1.4f, 1.4f, 0f, 1.8f, 0.03f);
            f.Use(CastleStuff.Setts, new Color32(116, 74, 56, 255));
            f.m.Box(-1.4f, 1.4f, 0f, 0.1f, 0f, 1.6f, CastleMason.Side.Under | CastleMason.Side.Back);
            f.Use(CastleStuff.Timber, Smoked);
            f.m.Box(-2f, 2f, 1.7f, 2.05f, 1.12f, 1.58f);
            f.Use(CastleStuff.Plaster, new Color32(150, 126, 94, 255));
            f.m.Eight(k => CastleFit.P(((k & 1) == 0 ? -1f : 1f) * ((k & 2) == 0 ? 1.85f : 1.3f), (k & 2) == 0 ? 2.05f : f.H, (k & 4) == 0 ? 0f : (k & 2) == 0 ? 1.5f : 0.7f), CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Back);
            f.Fire(0f, 0.1f, 0.45f, 0.5f, 9f);
            f.Soft(() =>
            {
                f.Use(CastleStuff.Iron, CastleFit.Black);
                f.m.Beam(CastleFit.P(-1.3f, 1.35f, 0.3f), CastleFit.P(0.1f, 1.35f, 0.5f), 0.04f, 0.04f);
                f.m.Beam(CastleFit.P(0f, 1.35f, 0.48f), CastleFit.P(0f, 1.05f, 0.48f), 0.02f, 0.02f);
            });
            f.Turned(0f, 0.72f, 0.48f, CastleStuff.Iron, new Color32(56, 52, 50, 255), 11, (0.1f, 0f), (0.22f, 0.1f), (0.24f, 0.22f), (0.19f, 0.33f), (0.21f, 0.36f));
            foreach (float s in new[] { -1f, 1f }) f.In(s * 1.15f, 0f, 0.8f, -s * 90f, () => f.Bench(0f, 0f, 1.1f, 0f, Smoked));
            foreach (float s in new[] { -1.4f, -0.9f, 0.8f, 1.5f }) f.Jug(s, 2.05f, 1.36f, s < 0f ? CastleFit.Pewter : CastleFit.Clay, 0.8f);
            f.Candle(0.1f, 2.05f, 1.36f, 0.2f);
            foreach (float s in new[] { -1f, 1f }) Settle(f, s * 2.15f, 2.6f, -s * 90f);
        });
    }

    static void Settle(CastleFit f, float x, float z, float turn) => f.In(x, 0f, z, turn, () =>
    {
        f.Wood(new Color32(104, 72, 46, 255));
        f.m.Box(-0.95f, 0.95f, 0f, 0.44f, -0.02f, 0.42f, CastleMason.Side.Under);
        f.m.Box(-0.95f, 0.95f, 0f, 1.65f, -0.08f, -0.02f, CastleMason.Side.Under);
        foreach (float s in new[] { -0.98f, 0.98f }) f.m.Box(s - 0.035f, s + 0.035f, 0f, 1.5f, -0.08f, 0.36f, CastleMason.Side.Under);
        f.m.Box(-1.02f, 1.02f, 1.6f, 1.68f, -0.1f, 0.2f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, CastleFit.Green);
            f.m.Box(-0.88f, 0.88f, 0.44f, 0.51f, 0.02f, 0.4f, CastleMason.Side.Under);
        });
    });

    static void Bar(CastleFit f, float from, float v)
    {
        float u = f.U, along = Mathf.Min(3f, v - 4.2f);
        f.Wood(new Color32(104, 70, 44, 255));
        f.m.Box(from, from + 0.5f, 0f, 1.02f, 0.9f, along, CastleMason.Side.Under);
        f.m.Box(from, u - 0.95f, 0f, 1.02f, along, along + 0.5f, CastleMason.Side.Under);
        f.Wood(Worn);
        f.m.Box(from - 0.12f, from + 0.6f, 1.02f, 1.1f, 0.9f, along + 0.62f);
        f.m.Box(from + 0.6f, u - 0.9f, 1.02f, 1.1f, along - 0.1f, along + 0.62f);
        f.Wood(new Color32(126, 86, 54, 255));
        for (float x = from + 0.25f; x < u - 1.3f; x += 0.72f) f.m.Box(x, x + 0.52f, 0.14f, 0.9f, along + 0.5f, along + 0.53f, CastleMason.Side.Back);
        for (float z = 1f; z < along - 0.3f; z += 0.72f) f.m.Box(from - 0.03f, from, 0.14f, 0.9f, z, z + 0.52f, CastleMason.Side.Right);
        for (int k = 0; k < 5; k++)
        {
            f.Cup(from + 0.8f + 0.52f * k, 1.1f, along + 0.4f, k % 2 == 0 ? CastleFit.Pewter : new Color32(146, 108, 66, 255));
            if (k % 2 == 0) f.Jug(from + 1f + 0.52f * k, 1.1f, along + 0.1f, CastleFit.Clay, 1.05f);
        }
        f.Bowl(from + 0.25f, 1.1f, 1.7f, new Color32(150, 112, 70, 255), 0.18f);
        f.Loaf(from + 0.25f, 1.1f, 1.15f, 0.14f);
        f.Candle(u - 1.2f, 1.1f, along + 0.3f, 0.24f);
        f.Before(0, _ =>
        {
            f.Wood(Smoked);
            foreach (float y in new[] { 0.12f, 0.98f }) f.m.Box(u - 3.4f, u - 0.1f, y, y + 0.12f, 0.1f, 0.95f);
        });
        for (int k = 0; k < 4; k++)
            for (int r = 0; r < 2; r++) f.Lying(u - 3f + 0.8f * k, 0.24f + 0.86f * r, 0.54f, 0.35f, 0.9f, 0f, true);
        f.Before(0, _ => f.In(u - 1.75f, 0f, 0.02f, 0f, () => f.Shelves(3.3f, 1.98f, 2.85f, 0.3f, 2, (y, _, r) =>
        {
            for (int k = 0; k < 11; k++)
                if (k % 3 == 0) f.Jug(-1.5f + 0.3f * k, y, 0.16f, k % 2 == 0 ? CastleFit.Clay : new Color32(96, 112, 88, 255), 0.85f);
                else f.Cup(-1.5f + 0.3f * k, y, 0.16f);
        }, Smoked)));
        foreach (float z in new[] { 1.5f, 2.2f }) f.Stool(from - 0.55f, z, 0.62f, Worn);
        f.Lantern(u - 2.4f, 2.05f, along + 0.3f, f.H - 0.15f);
    }

    static void Tables(CastleFit f, float u, float v)
    {
        void One(float x, float z, float wide, int seed)
        {
            f.Table(x, z, wide, 0.85f, 0.74f, Worn, true);
            foreach (float s in new[] { -0.72f, 0.72f }) f.Bench(x, z + s, wide - 0.2f, 0f, Worn);
            f.Laid(x, 0.745f, z, wide - 0.5f, seed);
        }
        One(2.2f, v - 1.35f, 2.4f, 3);
        One(u - 2.6f, v - 1.35f, 2.6f, 7);
        One(1.7f, v - 4.2f, 2.2f, 5);
        if (v > 8.5f) One(9f, v - 3.6f, 2.2f, 11);
        f.Barrel(5.1f, v - 0.75f, 0.36f, 0.95f);
        f.Candle(5.1f, 0.95f, v - 0.75f, 0.2f);
        foreach (float x in new[] { 4.4f, 5.75f }) f.Stool(x, v - 1.1f, 0.46f, Worn);
        f.Sack(0.45f, 0.5f);
        f.Barrel(1.25f, 0.5f, 0.34f, 0.9f);
        f.Hound(5.75f, 2.55f, 100f, new Color32(116, 88, 62, 255));
    }

    static void Hung(CastleFit f, float u, float v)
    {
        for (int k = 0; k < 13; k++) f.HungFrom(1f + (u - 2f) * k / 12f, f.H - 0.18f, 2.1f + (k % 3) * 0.35f, k * 3 % 5, 0.75f);
        f.Soft(() =>
        {
            for (int k = 0; k < 150; k++)
            {
                float t = k / 149f, x = 0.6f + (u - 1.2f) * t, y = f.H - 0.24f - 0.13f * Mathf.Abs(Mathf.Sin(t * 12f));
                f.Use(CastleStuff.Leaf, CastleFit.Shade(new Color32(126, 134, 76, 255), 0.7f + 0.5f * f.Dice(k, 4)));
                f.m.Beam(CastleFit.P(x, y, v - 2.5f), CastleFit.P(x + 0.09f, y - 0.16f * f.Dice(k, 6), v - 2.5f + 0.24f * (f.Dice(k, 5) - 0.5f)), 0.075f, 0.03f);
            }
        });
        f.Before(3, _ =>
        {
            f.Woven(v * 0.5f - 0.6f, 1.15f, 0.075f, CastlePictures.Ship, CastlePictures.Dyed);
            f.Sconce(v * 0.5f + 1f, 1.9f);
            f.Antlers(v * 0.5f - 2.4f, 2.2f);
        });
        f.Before(1, _ =>
        {
            f.Woven(v - 2.4f, 1.15f, 0.07f, CastlePictures.Stag, CastlePictures.Dyed);
            f.Sconce(v - 3.8f, 1.9f);
        });
        f.Lantern(2.2f, 1.95f, v - 1.35f, f.H - 0.15f);
        f.Lantern(1.7f, 1.95f, v - 4.2f, f.H - 0.15f);
    }

    static void Guests(CastleFit f, float u, float v)
    {
        void Sits(float x, float z, int side, CastleRole role, string act, float from, float to) => f.Is(x, z + side * 0.72f, side > 0 ? 180f : 0f, role, act + ", on a seat", from, to);
        f.Is(u - 2.2f, 2f, 0f, CastleRole.Smith, "hands on the hips, standing", 6f, 23.4f);
        f.Is(7.25f, 1.95f, 215f, CastleRole.Woman, "stirring a pot", 6f, 22.8f);
        Sits(1.6f, v - 1.35f, 1, CastleRole.Man, "talking", 11f, 22.8f);
        Sits(1.8f, v - 1.35f, -1, CastleRole.Man, "drinking", 11.2f, 22.8f);
        Sits(2.8f, v - 1.35f, -1, CastleRole.Man, "nodding", 15f, 23f);
        Sits(u - 2.5f, v - 1.35f, -1, CastleRole.Man, "eating", 12f, 22.8f);
        Sits(u - 3.1f, v - 1.35f, 1, CastleRole.Woman, "talking", 12f, 22.8f);
        Sits(u - 2f, v - 1.35f, 1, CastleRole.Man, "clapping", 17.2f, 23.2f);
        Sits(1.9f, v - 4.2f, 1, CastleRole.Man, "drinking", 15f, 23.3f);
        Sits(1.3f, v - 4.2f, -1, CastleRole.Man, "hands on the knees", 17f, 22.9f);
        f.Is(4.2f, 2.6f, 90f, CastleRole.Old, "hands on the knees, on a seat", 9f, 22.8f);
        f.Is(u - 5.3f, 3.1f, 60f, CastleRole.Man, "listening, standing", 13f, 23f);
    }
}
