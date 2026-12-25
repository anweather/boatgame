using System.Collections.Generic;

// Echo for the drums (G15, GLOSSARY: drum, echo): the first player to strike after 4 s of quiet leads; their phrase, up to 8 strokes, ends with 1.5 s of silence; each other player in, in ribbon order, plays it back and is judged by the host on the same tones and each gap within 15% of the leader's or 80 ms, whichever is wider (gaps between stamps, so lag costs nothing); a wrong echo, or none begun within 6 s, puts that player out; the lead passes round in ribbon order, and the last one in wins. Strokes from anyone but the player whose turn it is are ignored. A tone is the drum and where on its face, 0 to 3.
public enum EchoStage { Waiting, Leading, Echoing, Ended }

public enum EchoHeard { None, Phrase, Passed, Out, Won }

public sealed class DrumEcho
{
    public const double QuietToLead = 4.0, PhraseEnds = 1.5, LagAllowed = 0.3, BeginWithin = 6.0;
    public const double GapShare = 0.15, GapLeast = 0.08;
    public const int MostStrokes = 8;

    public struct Beat
    {
        public int tone;
        public double stamp;
    }

    readonly GameRound round;
    readonly List<int> inPlay;
    readonly List<Beat> phrase = new(), echo = new();
    double quietSince, turnFrom;
    int turn = -1;

    public DrumEcho(GameRound round)
    {
        this.round = round;
        inPlay = new List<int>(round.Players);
        quietSince = round.StartedAt;
    }

    public EchoStage Stage { get; private set; } = EchoStage.Waiting;
    public int Leader { get; private set; } = -1;
    public int Turn => turn;
    public IReadOnlyList<int> In => inPlay;
    public IReadOnlyList<Beat> Phrase => phrase;
    public bool Playing(int player) => inPlay.Contains(player);

    public static double GapAllowed(double leaders) => System.Math.Max(leaders * GapShare, GapLeast);

    public static bool Echoes(IReadOnlyList<Beat> phrase, IReadOnlyList<Beat> echo)
    {
        if (phrase.Count != echo.Count) return false;
        for (int i = 0; i < phrase.Count; i++)
        {
            if (phrase[i].tone != echo[i].tone) return false;
            if (i == 0) continue;
            double led = phrase[i].stamp - phrase[i - 1].stamp, played = echo[i].stamp - echo[i - 1].stamp;
            if (System.Math.Abs(played - led) > GapAllowed(led) + 1e-9) return false;
        }
        return true;
    }

    public bool Strike(int player, int tone, double stamp)
    {
        if (round.Phase != RoundPhase.Playing || Stage == EchoStage.Ended || !Playing(player) || stamp < round.StartedAt) return false;
        Close(stamp);
        if (Stage == EchoStage.Waiting)
        {
            if (Leader < 0)
            {
                if (stamp - quietSince < QuietToLead - 1e-9)
                {
                    quietSince = System.Math.Max(quietSince, stamp);
                    return false;
                }
                Leader = player;
            }
            if (player != Leader || stamp < turnFrom) return false;
            Stage = EchoStage.Leading;
            phrase.Add(new Beat { tone = tone, stamp = stamp });
            return true;
        }
        if (Stage == EchoStage.Leading)
        {
            if (player != Leader || phrase.Count >= MostStrokes) return false;
            phrase.Add(new Beat { tone = tone, stamp = stamp });
            return true;
        }
        if (Stage == EchoStage.Echoing)
        {
            if (player != inPlay[turn] || stamp < turnFrom || echo.Count > MostStrokes) return false;
            echo.Add(new Beat { tone = tone, stamp = stamp });
            return true;
        }
        return false;
    }

    public EchoHeard Step(double now)
    {
        if (Stage == EchoStage.Ended) return EchoHeard.None;
        if (round.Phase != RoundPhase.Playing)
        {
            Stage = EchoStage.Ended;
            return EchoHeard.None;
        }
        var heard = DropLeavers(now);
        if (Stage == EchoStage.Ended) return EchoHeard.Won;
        var closed = Close(now - LagAllowed);
        return closed != EchoHeard.None ? closed : heard;
    }

    EchoHeard Close(double by)
    {
        var heard = EchoHeard.None;
        for (int guard = 0; guard <= 2 * inPlay.Count + 2 && Stage != EchoStage.Ended; guard++)
        {
            if (Stage == EchoStage.Leading && by >= Last(phrase) + PhraseEnds)
            {
                turnFrom = Last(phrase) + PhraseEnds;
                heard = Next(inPlay.IndexOf(Leader), by, EchoHeard.Phrase);
                continue;
            }
            if (Stage != EchoStage.Echoing) break;
            bool late = echo.Count == 0 && by >= turnFrom + BeginWithin;
            if (!late && (echo.Count == 0 || by < Last(echo) + PhraseEnds)) break;
            bool good = !late && Echoes(phrase, echo);
            turnFrom = late ? turnFrom + BeginWithin : Last(echo) + PhraseEnds;
            echo.Clear();
            if (good)
            {
                heard = Next(turn, by, EchoHeard.Passed);
                continue;
            }
            inPlay.RemoveAt(turn);
            heard = Next(turn - 1, by, EchoHeard.Out);
        }
        return heard;
    }

    static double Last(List<Beat> beats) => beats.Count > 0 ? beats[beats.Count - 1].stamp : double.PositiveInfinity;

    EchoHeard Next(int from, double now, EchoHeard heard)
    {
        if (inPlay.Count <= 1)
        {
            Win(now);
            return EchoHeard.Won;
        }
        int leaderAt = inPlay.IndexOf(Leader);
        int next = (from + 1 + inPlay.Count) % inPlay.Count;
        if (next != leaderAt)
        {
            turn = next;
            Stage = EchoStage.Echoing;
            return heard;
        }
        Leader = inPlay[(leaderAt + 1) % inPlay.Count];
        phrase.Clear();
        echo.Clear();
        turn = -1;
        Stage = EchoStage.Waiting;
        return heard;
    }

    EchoHeard DropLeavers(double now)
    {
        var heard = EchoHeard.None;
        for (int i = inPlay.Count - 1; i >= 0 && Stage != EchoStage.Ended; i--)
        {
            int gone = inPlay[i];
            if (round.In(gone)) continue;
            bool leading = gone == Leader, echoing = Stage == EchoStage.Echoing && i == turn;
            inPlay.RemoveAt(i);
            if (inPlay.Count <= 1)
            {
                Win(now);
                return EchoHeard.Won;
            }
            if (leading)
            {
                Leader = Leader < 0 ? -1 : inPlay[i % inPlay.Count];
                if (Stage != EchoStage.Waiting || phrase.Count > 0) turnFrom = now;
                phrase.Clear();
                echo.Clear();
                turn = -1;
                Stage = EchoStage.Waiting;
                heard = EchoHeard.Out;
                continue;
            }
            if (echoing)
            {
                echo.Clear();
                turnFrom = now;
                heard = Next(i - 1, now, EchoHeard.Out);
                continue;
            }
            if (Stage == EchoStage.Echoing && i < turn) turn--;
        }
        return heard;
    }

    void Win(double now)
    {
        Stage = EchoStage.Ended;
        round.Win(new List<int>(inPlay), now);
    }
}
