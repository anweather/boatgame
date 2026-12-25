using System.Collections.Generic;
using UnityEngine;

// A fishing line trailed from the stern (D23, B293): its float twitches where fish are (the schools and packs whose middle is within Reach, life's, D14), about twice as often where birds are fishing over it, and each twitch is a chance moment (ChanceBook) drawn once after 6 s, about 1 in 3 a fish on the hook, else the bait taken; hauled in it brings the fish or a bare hook, and a bare hook twitches no more until baited. When a twitch begins is fixed by the seed, the line and the world's clock. Plain C#, built in the core.
public enum LineHaul { Nothing, Fish, BareHook }

public sealed class FishingLine
{
    public const float Reach = 30f;
    public const float BirdsFishing = 2f;
    public const float TwitchEvery = 120f;

    public readonly long place;
    public bool Baited { get; private set; } = true;
    public bool Hooked { get; private set; }
    public int Twitches { get; private set; }

    long lookedTo = long.MinValue;
    readonly List<Shoal> shoals = new();
    readonly List<Colony> colonies = new();
    readonly List<IslandPlan> islands = new();

    public FishingLine(long place) => this.place = place;

    public bool Waiting(ChanceBook book) => book.IsWaiting && book.Waiting.Kind == ChanceKind.Bite && book.Waiting.place == place;

    public static float TwitchOdds(float water) => water <= 0f ? 0f : 1f - Mathf.Exp(-water * (float)ChanceBook.Tick / TwitchEvery);

    public float Water(int worldSeed, Vector2 at, float hour, double clock, float storm)
    {
        return Schools(worldSeed, at, clock) + (BirdsOver(worldSeed, at, hour, clock, storm) > 0 ? BirdsFishing : 0f);
    }

    public int Schools(int worldSeed, Vector2 at, double clock)
    {
        Shoal.Near(worldSeed, at, Reach, shoals, islands);
        int near = 0;
        foreach (var s in shoals)
        {
            var middle = s.kind.hunter ? s.PackMiddle(clock, shoals) : s.Middle(clock);
            if ((new Vector2(middle.x, middle.z) - at).magnitude <= Reach) near++;
        }
        return near;
    }

    public int BirdsOver(int worldSeed, Vector2 at, float hour, double clock, float storm)
    {
        Colony.Near(worldSeed, at, 0f, colonies, islands);
        int over = 0;
        foreach (var c in colonies)
        {
            if (c.kind.pirate || c.kind.hunter) continue;
            var shared = c.Now(hour, clock, storm);
            for (int i = 0; i < c.count; i++)
            {
                var b = c.At(i, hour, clock, storm, shared);
                if (b.doing == BirdDoing.Fishing && (new Vector2(b.at.x, b.at.z) - at).magnitude <= c.kind.wheel) over++;
            }
        }
        return over;
    }

    public ChanceEnd Step(ChanceBook book, double now, float water)
    {
        if (!Baited) return ChanceEnd.None;
        if (Waiting(book)) return Settle(book.Step(now, 1f));
        long last = ChanceBook.TickOf(now);
        long from = System.Math.Max(lookedTo == long.MinValue ? last : lookedTo + 1, ChanceBook.StillSeenFrom(now));
        lookedTo = last;
        float odds = TwitchOdds(water);
        if (odds <= 0f) return ChanceEnd.None;
        for (long k = from; k <= last; k++)
        {
            double began = k * ChanceBook.Tick;
            if (!book.CanBegin(began) || Seeded.Chance(book.Seed, (int)ChanceKind.Bite, place, k, 2) >= odds) continue;
            if (!book.Begin(ChanceKind.Bite, place, began, 1f)) continue;
            Twitches++;
            return Settle(book.Step(now, 1f));
        }
        return ChanceEnd.None;
    }

    public void Hook() => Settle(ChanceEnd.Happened);

    ChanceEnd Settle(ChanceEnd end)
    {
        if (end == ChanceEnd.Happened) Hooked = true;
        if (end is ChanceEnd.Happened or ChanceEnd.Passed) Baited = false;
        return end;
    }

    public LineHaul HaulIn(ChanceBook book, double now)
    {
        if (Waiting(book)) Settle(book.Step(now, 0f));
        lookedTo = long.MinValue;
        if (Hooked)
        {
            Hooked = false;
            return LineHaul.Fish;
        }
        return Baited ? LineHaul.Nothing : LineHaul.BareHook;
    }

    public void Bait()
    {
        if (!Hooked) Baited = true;
    }
}
