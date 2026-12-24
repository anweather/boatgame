using UnityEngine;

// Lightning on the mast (D23, B290): in a storm with lightning (Storms' sites and the fronts' storm cells, their flash), a boat's masts gather a charge, the higher and the nearer the storm's heart the more (Charge: 1 at the ship's main mast where a great storm flashes half its most, up to 2); over GlowFrom, St Elmo's fire glows on the mastheads in the spells of the clock the seed lights (about GlowsShare of them), and the glow is the sign of a chance moment (ChanceBook, about 1 in 6 a minute of glow at a charge of 1, up to 1 in 3); the glow gone, it passes. While it glows a mast with its sail taken in is struck less often, FurledOdds (a half) of the odds furled, rising to the whole set (TakenIn; the user, 2026-11-24: "taking sail in lowers the odds"), the glow dimmer with it. Struck, the tallest whole mast splits and its sail comes down (Sail.SplitMast) until mended at the village, the boat sailing on the others, and anyone on it higher than AloftFrom over the deck is thrown down; given the boat's patches' fire (PatchFire, X14), the bolt heats them where it lands, the struck mast's head; a charm's bolt (X24, Hit) runs down the mast's patches too (PatchFire.Bolt): dry wood burns at the head, wet wood bursts. Plain C#, built in the core.
public sealed class MastLightning
{
    public const float GlowFrom = 0.25f;
    public const float GlowsShare = 0.6f;
    public const double Spell = 20.0;
    public const float FlashFull = 0.5f;
    public const float AloftFrom = 2f;
    public const float FrontCellSize = 0.75f;
    public const float FurledOdds = 0.5f;

    public readonly long place;
    public float Glow { get; private set; }
    public int Struck { get; private set; } = -1;
    public int Strikes { get; private set; }

    long lookedTo = long.MinValue;
    bool spent;

    public MastLightning(long place) => this.place = place;

    public static float ShipTop => ShipPlan.MainMast.Height;

    public static float Top(BoatDesign d, int mast)
    {
        if (ShipWalk.Walks(d) && d.masts == ShipPlan.Masts.Length) return ShipPlan.Masts[mast].Height;
        if (d.sailArea <= 0f) return 0f;
        float sail = Mathf.Sqrt(d.sailArea / Mathf.Max(1, d.masts)) * (d.squareSail ? 1f : 1.25f);
        return Mathf.Max(0.4f, d.sailHeight - sail * 0.5f) + sail + 0.4f;
    }

    public static float FlashOver(int seed, double weather, PaceSettings pace, Vector2 inScene, WeatherCells.Systems s, float within, float hourShift)
    {
        var at = World.Of(inScene);
        WeatherCells.Now(seed, weather, pace, at, s, within, hourShift);
        return FlashNear(s, at);
    }

    public static float FlashNear(WeatherCells.Systems s, Vector2 at)
    {
        float most = 0f;
        for (int i = 0; s.sites != null && i < Storms.Count(s); i++)
        {
            var site = s.sites[i];
            most = Mathf.Max(most, FlashOf(site.Own, at), FlashOf(site.other, at));
        }
        for (int i = 0; i < s.cellCount; i++)
        {
            var cell = s.cells[i];
            if (cell.storm > 0.35f) most = Mathf.Max(most, Storms.Flash(FrontCellSize, cell.storm, 0f) * Near(cell.at, cell.radius, at));
        }
        return most;
    }

    static float FlashOf(in Storms.Disc disc, Vector2 at) => disc.flash > 0f ? disc.flash * Near(disc.at, Storms.Radius(disc.size) * Storms.TopsWide, at) : 0f;

    static float Near(Vector2 middle, float radius, Vector2 at)
    {
        float r = (middle - at).magnitude / Mathf.Max(radius, 1f);
        return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1f, r));
    }

    public static float Charge(float flashNear, float top) => Mathf.Min(ChanceRule.Lightning.most, flashNear / FlashFull * top / ShipTop);

    public static bool GlowsIn(int seed, long place, long spell) => Seeded.Chance(seed, (int)ChanceKind.Lightning, place, spell, 3) < GlowsShare;

    public static long SpellOf(double time) => (long)System.Math.Floor(time / Spell);

    public bool Waiting(ChanceBook book) => book.IsWaiting && book.Waiting.Kind == ChanceKind.Lightning && book.Waiting.place == place;

    public static int Tallest(BoatDesign d, Sail[] sails, out float top)
    {
        int best = -1;
        top = 0f;
        for (int m = 0; m < sails.Length; m++)
        {
            float t = Top(d, m);
            if (sails[m].Split || t <= top) continue;
            top = t;
            best = m;
        }
        return best;
    }

    public static Vector3 Head(BoatDesign d, int mast)
    {
        if (ShipWalk.Walks(d) && d.masts == ShipPlan.Masts.Length) return new Vector3(0f, ShipPlan.Masts[mast].truck, ShipPlan.Masts[mast].z);
        return new Vector3(0f, Top(d, mast), d.mastForward);
    }

    public float Sign(int seed, double time, float flashNear, BoatDesign d, Sail[] sails)
    {
        int m = Tallest(d, sails, out float top);
        if (m < 0) return 0f;
        float charge = Charge(flashNear, top);
        return charge >= GlowFrom && (HeldGlow.On || GlowsIn(seed, place, SpellOf(time))) ? charge * TakenIn(sails[m].set) : 0f;
    }

    public ChanceEnd Step(ChanceBook book, double now, float flashNear, BoatDesign d, Sail[] sails, PatchFire fire = null)
    {
        Glow = 0f;
        if (Waiting(book)) return Spent(Settle(book, book.Step(now, Sign(book.Seed, now, flashNear, d, sails)), d, sails, now, flashNear, fire));
        long last = ChanceBook.TickOf(now);
        long from = System.Math.Max(lookedTo == long.MinValue ? last : lookedTo + 1, ChanceBook.StillSeenFrom(now));
        lookedTo = last;
        for (long k = from; k <= last; k++)
        {
            double began = k * ChanceBook.Tick;
            float sign = Sign(book.Seed, began, flashNear, d, sails);
            if (sign <= 0f) spent = false;
            if (sign <= 0f || spent || !book.Begin(ChanceKind.Lightning, place, began, sign)) continue;
            return Spent(Settle(book, book.Step(now, Sign(book.Seed, now, flashNear, d, sails)), d, sails, now, flashNear, fire));
        }
        return ChanceEnd.None;
    }

    ChanceEnd Spent(ChanceEnd end)
    {
        if (HeldGlow.On && end is ChanceEnd.Happened or ChanceEnd.Passed) spent = true;
        return end;
    }

    ChanceEnd Settle(ChanceBook book, ChanceEnd end, BoatDesign d, Sail[] sails, double now, float flashNear, PatchFire fire)
    {
        if (end == ChanceEnd.Waiting) Glow = Sign(book.Seed, now, flashNear, d, sails);
        if (end != ChanceEnd.Happened) return end;
        int m = Tallest(d, sails, out _);
        if (m < 0) return end;
        sails[m].SplitMast();
        Struck = m;
        Strikes++;
        fire?.Strike(Head(d, m));
        return end;
    }

    public static Patches.Skin MastSkin(Patches set, int mast)
    {
        foreach (var skin in set.Skins)
        {
            var (part, m) = BoatPatches.RoleOf(skin);
            if (part == BoatPatches.Part.Mast && m == mast) return skin;
        }
        return null;
    }

    public static float DeckOf(BoatDesign d) => ShipWalk.Walks(d) ? ShipPlan.MainDeck : d.depth;

    public static PatchFire.BoltMark Hit(PatchFire fire, BoatDesign d, int mast, Vector3 toward)
    {
        var skin = MastSkin(fire.set, mast);
        var head = Head(d, mast);
        return skin != null ? fire.Bolt(skin, head, toward, DeckOf(d)) : new PatchFire.BoltMark(0, 0, 0, fire.Strike(head), false);
    }

    public static float TakenIn(float set) => Mathf.Lerp(HeldGlow.On ? HeldGlow.Furled : FurledOdds, 1f, set);

    public static bool ThrowsDown(float overDeck) => overDeck > AloftFrom;
}
