// The bodies of what lives at the strange islands' water (#1756, RiverStrange), drawn as the river's other beasts are: a black newt with its orange belly, a rust-red beetle on six legs, a pale shrimp one sees the stones through.
using UnityEngine;

public static partial class RiverLifeShape
{
    static readonly Vector3 ember = new(0.62f, 0.2f, 0.02f), iron = new(0.3f, 0.075f, 0.022f), dried = new(0.13f, 0.035f, 0.015f), ghost = new(0.62f, 0.58f, 0.68f), lilac = new(0.36f, 0.27f, 0.46f);

    public static void Small(RiverPieces.Piece piece, RiverTrout of, in RiverBeast b)
    {
        if (b.gone) return;
        if (of.body == RiverBody.Newt) Newt(piece, b);
        else if (of.body == RiverBody.Beetle) Beetle(piece, b);
        else if (of.body == RiverBody.Shrimp) Shrimp(piece, b);
        else Trout(piece, b);
    }

    static void Newt(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = 0.27f * b.size;
        Frame(b.ahead, out var side, out var up);
        Body(piece, b.at + up * (0.09f * size), b.ahead, size, new RiverRound[] { new(-0.6f, 0f, 0.008f, 0.02f, black, ember), new(-0.35f, 0f, 0.025f, 0.06f, black, ember), new(-0.12f, 0f, 0.06f, 0.06f, black, ember), new(0.1f, 0.005f, 0.085f, 0.07f, slate, ember), new(0.27f, 0.01f, 0.055f, 0.05f, black, ember), new(0.36f, 0.015f, 0.07f, 0.045f, black, ember), new(0.45f, 0.01f, 0.02f, 0.02f, black, ember) }, 0.7f, 0.5f, b.beat);
        for (int hand = -1; hand <= 1; hand += 2)
            for (int leg = 0; leg < 2; leg++)
            {
                float along = leg == 0 ? 0.22f : -0.1f, steps = 0.09f * b.beat * hand * (leg == 0 ? 1f : -1f);
                var hip = b.at + (b.ahead * along + side * (0.06f * hand) + up * 0.08f) * size;
                Stick(piece, hip, b.at + (b.ahead * (along + 0.05f + steps) + side * (0.2f * hand) + up * 0.01f) * size, 0.022f * size, black);
            }
    }

    static void Beetle(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = 0.1f * b.size;
        Frame(b.ahead, out var side, out var up);
        Body(piece, b.at + up * (0.26f * size), b.ahead, size, new RiverRound[] { new(-0.55f, 0f, 0.03f, 0.03f, iron, dried), new(-0.38f, 0.03f, 0.27f, 0.2f, iron, dried), new(-0.05f, 0.05f, 0.34f, 0.25f, iron, dried), new(0.2f, 0.02f, 0.27f, 0.19f, iron, dried), new(0.24f, 0f, 0.2f, 0.14f, dried, dried), new(0.42f, -0.01f, 0.2f, 0.13f, dried, dried), new(0.56f, -0.03f, 0.1f, 0.08f, dried, dried), new(0.62f, -0.03f, 0.01f, 0.01f, dried, dried) }, 0.8f, 0f, 0f);
        for (int hand = -1; hand <= 1; hand += 2)
            for (int leg = 0; leg < 3; leg++)
            {
                float along = 0.3f - 0.3f * leg, steps = 0.13f * b.beat * hand * (leg == 1 ? -1f : 1f);
                var hip = b.at + (b.ahead * along + side * (0.2f * hand) + up * 0.2f) * size;
                var knee = hip + (side * (0.26f * hand) + up * 0.14f + b.ahead * (0.1f * (1 - leg) + steps)) * size;
                Stick(piece, hip, knee, 0.045f * size, dried);
                Stick(piece, knee, knee + (side * (0.16f * hand) - up * 0.33f + b.ahead * (0.12f * (1 - leg))) * size, 0.03f * size, dried);
            }
        for (int hand = -1; hand <= 1; hand += 2) Stick(piece, b.at + (b.ahead * 0.6f + side * (0.06f * hand) + up * 0.26f) * size, b.at + (b.ahead * 1.02f + side * (0.3f * hand) + up * (0.42f + 0.05f * b.beat)) * size, 0.022f * size, dried);
    }

    static void Shrimp(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = 0.17f * b.size;
        Frame(b.ahead, out var side, out var up);
        Body(piece, b.at, b.ahead, size, new RiverRound[] { new(-0.55f, -0.16f, 0.12f, 0.012f, lilac, lilac), new(-0.42f, -0.1f, 0.045f, 0.045f, ghost, ghost), new(-0.2f, 0.02f, 0.07f, 0.09f, ghost, ghost), new(0.05f, 0.05f, 0.085f, 0.11f, ghost, lilac), new(0.28f, 0.02f, 0.07f, 0.085f, ghost, ghost), new(0.42f, 0.02f, 0.025f, 0.03f, ghost, ghost), new(0.55f, 0.05f, 0.004f, 0.006f, lilac, lilac) }, 0.9f, 0f, 0f);
        for (int hand = -1; hand <= 1; hand += 2)
        {
            Stick(piece, b.at + (b.ahead * 0.42f + side * (0.02f * hand)) * size, b.at + (b.ahead * 0.95f + side * (0.32f * hand) + up * (0.12f + 0.05f * b.beat)) * size, 0.008f * size, lilac);
            for (int leg = 0; leg < 3; leg++) Stick(piece, b.at + (b.ahead * (0.25f - 0.15f * leg) + side * (0.03f * hand) - up * 0.06f) * size, b.at + (b.ahead * (0.3f - 0.16f * leg + 0.05f * b.beat) + side * (0.09f * hand) - up * 0.24f) * size, 0.01f * size, ghost);
        }
    }
}
