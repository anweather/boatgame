using UnityEngine;

// How the last boat's old man shows what he has and has not (-last-boat; LastBoat): his small light, his voice, his paddle (PaddleStroke, a stroke's dip heard as the blade goes in) and how his canoe answers it, as plain sums of what he does and since when, so that it can be read from the beach while it is undecided and is the same on every machine. While he paddles his light stands on its pole in the bow, else he has it in the hand (OnTheBow). Lost, his light wanders and dips and he calls long into the dark; with one lamp he holds it up and waits, and lets it sink, and asks; while two draw together it swings less and less; with the line it is high and still, the paddle even and the call short and glad; where it breaks he waves it fast; where a line leads onto the reef he shakes it slowly and says no; inside he only comes nearer.
public enum BoatCall { None, Where, Again, Nearly, Yes, No, Home, There }

public static class LastBoatSigns
{
    public const float Low = 0.55f, High = 1.25f, Wanders = 0.9f, SwingEvery = 3.4f, Dips = 7f, HoldsFor = 4f, SinksFor = 3f, WaveEvery = 0.9f, ShakeEvery = 2.2f, SettlesOver = 28f, Eases = 0.8f, Rocks = 0.8f, RocksEvery = 4f, Dabs = 0.3f;

    static float Up(BoatDoes does, float into, float clock) => does switch
    {
        BoatDoes.Lost => Low + 0.35f * Mathf.Max(0f, Mathf.Sin(clock * 2f * Mathf.PI / Dips)),
        BoatDoes.One => into % (HoldsFor + SinksFor) < HoldsFor ? High : Low,
        BoatDoes.Seeks => 0.95f,
        BoatDoes.Comes or BoatDoes.Inside => High,
        BoatDoes.Breaks => High,
        BoatDoes.Refuses => 1f,
        _ => Low,
    };

    public static float Swing(LastBoatSaid said, double clock)
    {
        float t = (float)(clock % 1000.0), into = (float)(clock - said.doing);
        float wave = Mathf.Sin(t * 2f * Mathf.PI / SwingEvery);
        return said.does switch
        {
            BoatDoes.Lost => Wanders * wave,
            BoatDoes.One => 0.12f * wave,
            BoatDoes.Seeks => Wanders * wave * Mathf.Clamp01((said.to - said.At(clock)).magnitude / SettlesOver),
            BoatDoes.Breaks => 1.2f * Mathf.Sin(into * 2f * Mathf.PI / WaveEvery),
            BoatDoes.Refuses => 0.7f * Mathf.Sin(into * 2f * Mathf.PI / ShakeEvery),
            BoatDoes.Backs => 0.4f * wave,
            _ => 0.03f * wave,
        };
    }

    public static float Lifted(LastBoatSaid said, double clock)
    {
        float into = (float)(clock - said.doing), now = Up(said.does, into, (float)(clock % 1000.0));
        return Mathf.Lerp(0.8f, now, Mathf.Clamp01(into / Eases));
    }

    public static float Bright(LastBoatSaid said, double clock)
    {
        if (said.does == BoatDoes.One) return (float)(clock - said.doing) % (HoldsFor + SinksFor) < HoldsFor ? 1f : 0.45f;
        if (said.does != BoatDoes.Lost) return 1f;
        float s = Mathf.Sin((float)(clock % 1000.0) * 2f * Mathf.PI / Dips);
        return s < -0.55f ? 0.25f : 1f;
    }

    public static float StrokeEvery(LastBoatSaid said, double clock) => said.does switch
    {
        BoatDoes.Comes => 1.5f,
        BoatDoes.Inside => said.Arrived(clock) ? 0f : 1.5f,
        BoatDoes.Seeks => said.Arrived(clock) ? 0f : 1.7f,
        BoatDoes.Backs => 2.1f,
        BoatDoes.Lost => clock % 9.0 < 4.5 ? 1.5f : 0f,
        _ => 0f,
    };

    const double DabsEvery = 9.0;

    public static float StrokeTime(LastBoatSaid said, double clock)
    {
        float every = StrokeEvery(said, clock);
        if (every <= 0f) return float.NaN;
        if (said.does == BoatDoes.Lost) return (float)(clock % DabsEvery) / every * PaddleStroke.Seconds + (float)(System.Math.Floor(clock / DabsEvery) % 2.0) * PaddleStroke.Loop * 0.5f;
        float strokes = (float)((clock - said.doing) / every);
        return (said.does == BoatDoes.Backs ? -strokes : strokes) * PaddleStroke.Seconds;
    }

    static double Since(LastBoatSaid said, double clock)
    {
        if (said.does == BoatDoes.Lost) return clock % (DabsEvery * 0.5);
        double landed = said.pace > 0f ? said.leg + (said.to - said.from).magnitude / said.pace : said.leg;
        return clock - (said.does is BoatDoes.Seeks or BoatDoes.Inside && clock > landed ? System.Math.Max(landed, said.doing) : said.doing);
    }

    public static float OnTheBow(LastBoatSaid said, double clock)
    {
        float eased = PersonTurns.Soft((float)Since(said, clock) / Eases);
        return float.IsNaN(StrokeTime(said, clock)) ? 1f - eased : eased;
    }

    public static bool Strokes(LastBoatSaid said, double was, double now)
    {
        if (!said.Out) return false;
        float before = StrokeTime(said, was), after = StrokeTime(said, now);
        if (float.IsNaN(after)) return false;
        return float.IsNaN(before) || was < said.doing && said.does != BoatDoes.Lost ? said.does != BoatDoes.Backs : PaddleStroke.Dips(before, after);
    }

    public static PaddleStroke.Answer Answers(LastBoatSaid said, double clock)
    {
        float t = StrokeTime(said, clock), roll = Rocks * Mathf.Sin((float)(clock % 1000.0) * 2f * Mathf.PI / RocksEvery);
        if (float.IsNaN(t)) return new PaddleStroke.Answer { roll = roll };
        var a = PaddleStroke.Answers(t, said.does == BoatDoes.Lost ? Dabs : said.pace);
        a.roll += roll;
        return a;
    }

    static float Every(BoatDoes does) => does switch
    {
        BoatDoes.Lost => 11f,
        BoatDoes.One => HoldsFor + SinksFor,
        BoatDoes.Seeks => 7f,
        BoatDoes.Comes => 10f,
        BoatDoes.Breaks => 1.8f,
        BoatDoes.Refuses => 9f,
        BoatDoes.Inside => 9f,
        _ => 0f,
    };

    static BoatCall Kind(BoatDoes does) => does switch
    {
        BoatDoes.Lost => BoatCall.Where,
        BoatDoes.One => BoatCall.Again,
        BoatDoes.Seeks => BoatCall.Nearly,
        BoatDoes.Comes => BoatCall.Yes,
        BoatDoes.Breaks or BoatDoes.Refuses => BoatCall.No,
        BoatDoes.Inside => BoatCall.Home,
        BoatDoes.Ashore => BoatCall.There,
        _ => BoatCall.None,
    };

    public const float CallsAfter = 0.6f;

    public static BoatCall Calls(LastBoatSaid said, double was, double now)
    {
        if (said.evening is not (LastEvening.Out or LastEvening.In)) return BoatCall.None;
        double from = said.doing + CallsAfter;
        if (now < from) return BoatCall.None;
        float every = Every(said.does);
        bool first = was < from;
        return first || every > 0f && System.Math.Floor((was - from) / every) != System.Math.Floor((now - from) / every) ? Kind(said.does) : BoatCall.None;
    }
}
