using System.Collections.Generic;
using UnityEngine;

// What an ask's token shows, as numbers and as building kit parts, with no words (#1554, the user, 2026-11-26: show before telling): a pale slat on a cord with the thing wanted in a few plain shapes, a notch down its edge for each one asked, filled for each given, the pay as gold, silver and bronze discs, a hand's five to a row, and for an ask with a deadline a cord beside the slat burning up from its foot, as long as the time left, the slat's own length being all of it. The slat hangs from the origin with its face to +z; the discs are kept apart from the parts since the kit has no look for metal: each is drawn in its metal's own colour.
public enum CoinMetal
{
    Gold,
    Silver,
    Bronze,
}

public readonly struct CoinDisc
{
    public readonly CoinMetal metal;
    public readonly BuiltParts.Part part;

    public CoinDisc(CoinMetal metal, BuiltParts.Part part)
    {
        this.metal = metal;
        this.part = part;
    }
}

public sealed class AskToken
{
    public const float Wide = 0.14f, High = 0.22f, Thick = 0.008f, Drop = 0.03f, NotchPitch = 0.024f, DiscPitch = 0.022f, Picture = 0.08f;
    public const int DiscsARow = 5, DiscRows = 4;
    const float Face = Thick * 0.5f, PictureUp = -0.082f, PictureRight = -0.012f, DiscsUp = -0.147f, DiscsRight = -0.056f, NotchUp = -0.052f, CordRight = -0.082f;

    static readonly Color[] Metals = { new(0.95f, 0.7f, 0.16f), new(0.84f, 0.87f, 0.91f), new(0.6f, 0.3f, 0.13f) };
    static readonly float[] DiscWide = { 0.021f, 0.018f, 0.015f };

    public readonly string ask, what;
    public readonly AskState state;
    public readonly int asked, given, gold, silver, bronze;
    public readonly bool hasDeadline;
    public readonly float timeLeft;
    public readonly List<BuiltParts.Part> parts = new();
    public readonly List<CoinDisc> discs = new();

    public AskToken(Ask ask, double now)
    {
        this.ask = ask.id;
        state = ask.state;
        var wanted = ask.steps[ask.steps.Count - 1];
        what = wanted.what;
        asked = wanted.need;
        given = wanted.done;
        gold = ask.reward.coins / Coins.Gold;
        silver = ask.reward.coins % Coins.Gold / Coins.Silver;
        bronze = ask.reward.coins % Coins.Silver;
        double due = ask.DueBy(now);
        hasDeadline = !double.IsPositiveInfinity(due);
        timeLeft = hasDeadline ? Mathf.Clamp01((float)((due - now) / System.Math.Min(ask.lasts, due - ask.offered))) : 1f;
        Slat();
        Thing();
        Notches();
        Pay();
        if (hasDeadline) TimeCord();
    }

    public static Color ColourOf(CoinMetal metal) => Metals[(int)metal];

    static Vector3 At(float right, float up, float proud) => new(-right, up, proud);

    BuiltParts.Part Made(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "ask token");

    void Add(KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => parts.Add(Made(BuiltParts.Kind.Collar, look, shape, at, size, turn));

    void Slat()
    {
        Add(KitLook.FreshPlank, BuiltParts.Shape.Box, At(0f, -Drop - High * 0.5f, 0f), new Vector3(Wide, High, Thick), Quaternion.identity);
        Add(KitLook.Rope, BuiltParts.Shape.Torus, At(0f, -Drop * 0.5f, 0f), new Vector3(Drop * 1.3f, Drop * 1.3f, 0.005f), Quaternion.identity);
    }

    void Thing()
    {
        var middle = At(PictureRight, PictureUp, Face);
        switch (what)
        {
            case AskPlaces.CoconutGood:
                Coconut(middle);
                break;
            case AskPlaces.FishGood:
                Fish(middle);
                break;
            case AskPlaces.ResinGood:
                Resin(middle);
                break;
            case AskPlaces.FlaxGood:
                Flax(middle);
                break;
            default:
                Add(KitLook.Cloth, BuiltParts.Shape.Cask, middle + new Vector3(0f, -0.006f, 0.01f), new Vector3(Picture * 0.7f, 0.024f, Picture * 0.7f), Quaternion.Euler(-90f, 0f, 0f));
                Add(KitLook.Rope, BuiltParts.Shape.Round, middle + new Vector3(0f, Picture * 0.36f, 0.01f), new Vector3(Picture * 0.3f, 0.02f, Picture * 0.12f), Quaternion.Euler(-90f, 0f, 0f));
                break;
        }
    }

    void Coconut(Vector3 middle)
    {
        var whole = middle + At(-Picture * 0.2f, Picture * 0.18f, 0.004f);
        Add(KitLook.Log, BuiltParts.Shape.Cask, whole, new Vector3(Picture * 0.64f, Picture * 0.7f, 0.008f), Quaternion.identity);
        foreach (var eye in new[] { new Vector2(-0.13f, 0.12f), new Vector2(0.02f, 0.17f), new Vector2(-0.03f, 0.02f) })
            Add(KitLook.Opening, BuiltParts.Shape.Cask, whole + At(eye.x * Picture, eye.y * Picture, 0.004f), new Vector3(0.0075f, 0.0075f, 0.002f), Quaternion.identity);
        var half = middle + At(Picture * 0.2f, -Picture * 0.18f, 0.008f);
        Add(KitLook.Log, BuiltParts.Shape.Cask, half, new Vector3(Picture * 0.68f, Picture * 0.68f, 0.016f), Quaternion.identity);
        Add(KitLook.Shell, BuiltParts.Shape.Cask, half + At(0f, 0f, 0.008f), new Vector3(Picture * 0.55f, Picture * 0.55f, 0.002f), Quaternion.identity);
        Add(KitLook.Mat, BuiltParts.Shape.Cask, half + At(0f, 0f, 0.0095f), new Vector3(Picture * 0.27f, Picture * 0.27f, 0.001f), Quaternion.identity);
    }

    void Fish(Vector3 middle)
    {
        var along = Quaternion.Euler(0f, 90f, 0f);
        Add(KitLook.Fish, BuiltParts.Shape.Blade, middle + At(-0.008f, 0f, 0.006f), new Vector3(0.014f, Picture * 0.42f, Picture * 0.95f), along);
        foreach (int side in new[] { -1, 1 })
            Add(KitLook.Fish, BuiltParts.Shape.Box, middle + At(Picture * 0.5f, side * 0.011f, 0.005f), new Vector3(0.03f, 0.012f, 0.004f), Quaternion.Euler(0f, 0f, -side * 40f));
        Add(KitLook.Opening, BuiltParts.Shape.Round, middle + At(-Picture * 0.42f, 0.005f, 0.012f), new Vector3(0.007f, 0.007f, 0.004f), Quaternion.identity);
    }

    void Flax(Vector3 middle)
    {
        for (int k = -2; k <= 2; k++)
        {
            var turn = Quaternion.Euler(0f, 0f, k * 13f) * Quaternion.Euler(-90f, 0f, 0f);
            float length = Picture * (1.12f - 0.07f * Mathf.Abs(k));
            var tied = middle + new Vector3(k * 0.0035f, -Picture * 0.2f, 0.005f + 0.001f * Mathf.Abs(k));
            Add(KitLook.Flax, BuiltParts.Shape.Blade, tied + turn * new Vector3(0f, 0f, length * 0.2f), new Vector3(0.012f, 0.006f, length), turn);
        }
        Add(KitLook.Rope, BuiltParts.Shape.Box, middle + new Vector3(0f, -Picture * 0.2f, 0.007f), new Vector3(0.028f, 0.009f, 0.014f), Quaternion.identity);
    }

    void Resin(Vector3 middle)
    {
        var across = Quaternion.Euler(0f, 90f, 0f);
        Add(KitLook.Log, BuiltParts.Shape.Round, middle + At(0f, Picture * 0.4f, 0.004f), new Vector3(0.016f, Picture * 0.24f, Picture * 1.1f), across);
        Add(KitLook.Log, BuiltParts.Shape.Round, middle + At(-Picture * 0.3f, Picture * 0.18f, 0.003f), new Vector3(Picture * 0.13f, 0.01f, Picture * 0.4f), Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, 24f, 0f));
        float drop = -Picture * 0.24f, round = Picture * 0.5f;
        Add(KitLook.Resin, BuiltParts.Shape.Cask, middle + At(Picture * 0.12f, drop, 0.008f), new Vector3(round, round, 0.014f), Quaternion.identity);
        for (int k = 1; k <= 6; k++)
        {
            float up = k / 6f, wide = round * (0.98f - 0.84f * up);
            Add(KitLook.Resin, BuiltParts.Shape.Cask, middle + At(Picture * 0.12f, drop + up * Picture * 0.5f, 0.008f - 0.0004f * k), new Vector3(wide, wide, 0.014f), Quaternion.identity);
        }
        Add(KitLook.Shell, BuiltParts.Shape.Cask, middle + At(Picture * 0.02f, drop + Picture * 0.06f, 0.0155f), new Vector3(Picture * 0.07f, Picture * 0.14f, 0.002f), Quaternion.Euler(0f, 0f, 20f));
    }

    void Notches()
    {
        float pitch = Mathf.Min(NotchPitch, (High - 0.03f) / Mathf.Max(1, asked));
        for (int k = 0; k < asked; k++)
        {
            var at = At(Wide * 0.5f - 0.009f, NotchUp - k * pitch, 0f);
            Add(KitLook.Opening, BuiltParts.Shape.Box, at, new Vector3(0.02f, pitch * 0.58f, Thick + 0.002f), Quaternion.identity);
            if (k < given) Add(KitLook.Shell, BuiltParts.Shape.Box, at, new Vector3(0.026f, pitch * 0.5f, Thick + 0.01f), Quaternion.identity);
        }
    }

    void Pay()
    {
        int noble = gold + silver, rows = (noble + DiscsARow - 1) / DiscsARow + (bronze + DiscsARow - 1) / DiscsARow;
        float squeeze = rows > DiscRows ? DiscRows / (float)rows : 1f;
        int bronzeFrom = (noble + DiscsARow - 1) / DiscsARow * DiscsARow;
        for (int k = 0; k < noble + bronze; k++)
        {
            var metal = k < gold ? CoinMetal.Gold : k < noble ? CoinMetal.Silver : CoinMetal.Bronze;
            int spot = k < noble ? k : bronzeFrom + k - noble;
            float wide = DiscWide[(int)metal] * squeeze;
            var at = At(DiscsRight + spot % DiscsARow * DiscPitch, DiscsUp - spot / DiscsARow * DiscPitch * squeeze, Face + 0.002f);
            discs.Add(new CoinDisc(metal, Made(BuiltParts.Kind.Collar, KitLook.Stone, BuiltParts.Shape.Cask, at, new Vector3(wide, wide, 0.004f), Quaternion.identity)));
        }
    }

    void TimeCord()
    {
        float length = Mathf.Max(0.004f, High * timeLeft);
        Add(KitLook.Rope, BuiltParts.Shape.Round, At(CordRight, -Drop - length * 0.5f, 0f), new Vector3(0.008f, 0.008f, length), Quaternion.Euler(90f, 0f, 0f));
        Add(KitLook.Opening, BuiltParts.Shape.Round, At(CordRight, -Drop - length + 0.004f, 0f), new Vector3(0.0095f, 0.0095f, 0.012f), Quaternion.Euler(90f, 0f, 0f));
        Add(KitLook.Resin, BuiltParts.Shape.Pointed, At(CordRight, -Drop - length - 0.002f, 0f), new Vector3(0.012f, 0.012f, 0.016f), Quaternion.Euler(90f, 0f, 0f));
    }
}
