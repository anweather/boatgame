using System.Collections.Generic;
using UnityEngine;

// What an ask's token shows, as numbers and as building kit parts, with no words (#1554, #1568, the user, 2026-11-26: show before telling): a pale slat on a cord with the thing wanted in a few plain shapes, a notch down its edge for each one asked, filled for each given, the pay as gold, silver and bronze discs, a hand's five to a row, and for an ask with a deadline a cord beside the slat burning up from its foot, as long as the time left, the slat's own length being all of it. An ask that sends a crew to an island shows which (TokenPlace): its shore on a scrap of the chart's cloth, firm where the crew's chart has it, broken where it is only glimpsed, its name beneath if they have learned it; beside the thing to bring from there, or by itself when the shore is what is asked for, a notch then for each quarter of it. An island nobody has seen is a bird flying from home over the same cloth, north up as the chart is, with the sun coming up at its right edge and going down at its left. The slat hangs from the origin with its face to +z; the discs are kept apart from the parts since the kit has no look for metal: each is drawn in its metal's own colour.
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

    const int AQuarter = ChartAsk.Whole / 4;
    const float ClothWide = 0.098f, ClothHigh = 0.084f, SideCloth = 0.054f, ThingShare = 0.62f, Ink = 0.0032f, OnTheCloth = 0.003f;

    static readonly Color[] Metals = { new(0.95f, 0.7f, 0.16f), new(0.84f, 0.87f, 0.91f), new(0.6f, 0.3f, 0.13f) };
    static readonly float[] DiscWide = { 0.021f, 0.018f, 0.015f };

    public readonly string ask, what;
    public readonly AskState state;
    public readonly int asked, given, gold, silver, bronze;
    public readonly bool hasDeadline;
    public readonly float timeLeft;
    public readonly List<BuiltParts.Part> parts = new();
    public readonly List<CoinDisc> discs = new();

    readonly TokenPlace place;

    public AskToken(Ask ask, double now, TokenPlace place = null)
    {
        this.ask = ask.id;
        this.place = place;
        state = ask.state;
        var wanted = ask.steps[ask.steps.Count - 1];
        what = SendsOut.Is(ask) ? ask.archetype : wanted.what;
        if (SendsOut.Is(ask)) wanted = ask.steps[0];
        int each = ask.archetype == ChartAsk.Kind ? AQuarter : 1;
        asked = Mathf.Max(1, wanted.need / each);
        given = wanted.done / each;
        gold = ask.reward.coins / Coins.Gold;
        silver = ask.reward.coins % Coins.Gold / Coins.Silver;
        bronze = ask.reward.coins % Coins.Silver;
        double due = ask.DueBy(now);
        hasDeadline = !double.IsPositiveInfinity(due);
        timeLeft = hasDeadline ? Mathf.Clamp01((float)((due - now) / System.Math.Min(ask.lasts, due - ask.offered))) : 1f;
        Slat();
        if (place == null) Thing();
        else Sent();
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

    void Sent()
    {
        if (what == FindAsk.Kind || what == ChartAsk.Kind)
        {
            var middle = At(PictureRight, PictureUp, Face);
            Scrap(middle, ClothWide, ClothHigh);
            if (place.outline == null) TheWayTheBirdsFly(middle);
            else Shore(middle, place.name == null ? ClothHigh * 0.42f : ClothHigh * 0.33f, ClothHigh * 0.36f, ClothWide);
            return;
        }
        int from = parts.Count;
        Thing();
        var was = At(PictureRight, PictureUp, Face);
        var to = At(PictureRight - ClothWide * 0.27f, PictureUp, Face);
        for (int k = from; k < parts.Count; k++)
        {
            var p = parts[k];
            parts[k] = Made(p.kind, p.look, p.shape, to + (p.at - was) * ThingShare, p.size * ThingShare, p.turn);
        }
        var beside = At(PictureRight + ClothWide * 0.25f, PictureUp, Face);
        Scrap(beside, SideCloth, ClothHigh);
        if (place.outline != null) Shore(beside, SideCloth * 0.42f, ClothHigh * 0.36f, SideCloth);
    }

    void Scrap(Vector3 middle, float wide, float high) => Add(KitLook.Cloth, BuiltParts.Shape.Box, middle, new Vector3(wide, high, 0.003f), Quaternion.identity);

    void Stroke(Vector3 middle, Vector2 from, Vector2 to, float thick, KitLook look = KitLook.Opening)
    {
        var way = to - from;
        if (way.sqrMagnitude < 1e-10f) return;
        var half = (from + to) * 0.5f;
        Add(look, BuiltParts.Shape.Box, middle + At(half.x, half.y, OnTheCloth), new Vector3(way.magnitude + thick * 0.6f, thick, 0.002f), Quaternion.Euler(0f, 0f, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg));
    }

    void Shore(Vector3 middle, float round, float nameDown, float wide)
    {
        foreach (var s in place.outline)
        {
            Vector2 a = s.from * round, b = s.to * round;
            if (s.known >= Charted.Aloft) Stroke(middle, a, b, Ink);
            else Stroke(middle, Vector2.Lerp(a, b, 0.28f), Vector2.Lerp(a, b, 0.72f), Ink * 0.62f);
        }
        if (place.name == null) return;
        float size = Mathf.Min(0.0021f, wide * 0.92f / (place.name.Length * ChartLettering.LetterWide));
        var corner = new Vector2(-(place.name.Length * ChartLettering.LetterWide - 1f) * size * 0.5f, -nameDown - ChartLettering.LetterHigh * size * 0.5f);
        foreach (var (a, b) in ChartLettering.StrokesOf(place.name)) Stroke(middle, corner + a * size, corner + b * size, size * 0.9f);
    }

    void TheWayTheBirdsFly(Vector3 middle)
    {
        const float SunOff = ClothWide * 0.5f - 0.004f, FlownOff = 0.026f;
        var way = new Vector2(Mathf.Sin(place.bearing * Mathf.Deg2Rad), Mathf.Cos(place.bearing * Mathf.Deg2Rad));
        Stroke(middle, new Vector2(-0.006f, -0.004f), new Vector2(0.006f, -0.004f), Ink);
        Stroke(middle, new Vector2(-0.0075f, 0.001f), new Vector2(0f, 0.008f), Ink);
        Stroke(middle, new Vector2(0.0075f, 0.001f), new Vector2(0f, 0.008f), Ink);
        for (int k = 0; k < 2; k++) Stroke(middle, way * (0.012f + 0.005f * k), way * (0.0145f + 0.005f * k), Ink * 0.7f);
        Sun(middle, new Vector2(SunOff, 0f), true);
        Sun(middle, new Vector2(-SunOff, 0f), false);
        var at = way * FlownOff;
        var side = new Vector2(-way.y, way.x);
        foreach (int wing in new[] { -1, 1 })
        {
            Stroke(middle, at + way * 0.003f, at + side * (wing * 0.008f) + way * 0.0045f, Ink);
            Stroke(middle, at + side * (wing * 0.008f) + way * 0.0045f, at + side * (wing * 0.014f) - way * 0.003f, Ink * 0.8f);
        }
        Stroke(middle, at - way * 0.006f, at + way * 0.007f, Ink * 1.1f);
    }

    void Sun(Vector3 middle, Vector2 at, bool comesUp)
    {
        Add(KitLook.Resin, BuiltParts.Shape.Cask, middle + At(at.x, at.y, OnTheCloth), new Vector3(0.014f, 0.014f, 0.002f), Quaternion.identity);
        if (!comesUp)
        {
            foreach (int k in new[] { -1, 0, 1 }) Stroke(middle, at + new Vector2(-0.0085f, k * 0.004f), at + new Vector2(0.0085f, k * 0.004f), Ink * 0.45f);
            return;
        }
        for (int k = -2; k <= 2; k++)
        {
            var ray = new Vector2(-Mathf.Cos(k * 0.6f), Mathf.Sin(k * 0.6f));
            Stroke(middle, at + ray * 0.009f, at + ray * 0.0135f, Ink * 0.55f, KitLook.Resin);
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
