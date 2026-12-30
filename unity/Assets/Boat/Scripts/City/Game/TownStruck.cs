using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a town does when something that sounds is struck (-town-hands), as plain rules: how far each carries, who looks up, and what it is for. A keepsake, a rattle or a string of shells turns the heads near it; a house's shell bell brings somebody to the door; a mooring post's brings the ferry; the watch's bell, a square's drum and the storm's gong mean something is coming, so with a storm or a strange sail near everybody takes in what the wind can have. Struck for nothing they are not toys: all who hear stop and look to the sea and then at who struck, and the keeper walks over and asks; struck again within ten minutes the keeper lays a hand on it, and for ten minutes it only knocks. No price, no roll. Every machine works the same answer out of the same strikes with their stamps, in whatever order they come.
public enum TownAnswer { HeadsTurn, ComesToTheDoor, FerryComes, TakesInAndShelters, KeeperAsks, KeeperHoldsIt, OnlyKnocks }

public sealed class TownStruck : IRemembersTime
{
    public const double Forgets = 600.0, Holds = 600.0, Dies = 0.4;
    public const float Knocks = 6f, LooksShare = 0.5f, Big = 0.45f;

    public readonly List<TownSounder> sounds;
    readonly Dictionary<int, SortedDictionary<double, bool>> struck = new();

    public TownStruck(TownHands hands)
    {
        sounds = hands.sounds;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        foreach (var all in struck.Values)
            foreach (double at in all.Keys.Where(at => at > now).ToList()) all.Remove(at);
    }

    public static float Carries(TownSounder s)
    {
        bool big = Mathf.Max(s.size.x, s.size.y) > Big;
        return s.what switch
        {
            HandWords.Gong => 320f,
            HandWords.Horn => big ? 260f : 120f,
            HandWords.Bell => big ? 220f : 60f,
            HandWords.Drum => big ? 200f : 40f,
            HandWords.ShellBell => big ? 160f : 45f,
            HandWords.Rattle => 15f,
            _ => 10f,
        };
    }

    public static bool Warns(TownSounder s) => s.means is TownMeans.Watch or TownMeans.Storm;

    public TownAnswer Strike(int i, double stamp, bool danger)
    {
        if (!struck.TryGetValue(i, out var all)) struck[i] = all = new SortedDictionary<double, bool>();
        all[stamp] = danger;
        return AnswerAt(i, stamp);
    }

    public TownAnswer AnswerAt(int i, double stamp)
    {
        var s = sounds[i];
        if (!Warns(s))
            return s.means switch
            {
                TownMeans.Door => TownAnswer.ComesToTheDoor,
                TownMeans.Ferry => TownAnswer.FerryComes,
                _ => TownAnswer.HeadsTurn,
            };
        double asked = double.NegativeInfinity, held = double.NegativeInfinity;
        var answer = TownAnswer.HeadsTurn;
        foreach (var (at, danger) in struck.TryGetValue(i, out var all) ? all.Select(p => (p.Key, p.Value)) : Enumerable.Empty<(double, bool)>())
        {
            if (at > stamp) break;
            if (danger) (answer, asked, held) = (TownAnswer.TakesInAndShelters, double.NegativeInfinity, double.NegativeInfinity);
            else if (at < held) answer = TownAnswer.OnlyKnocks;
            else if (at - asked < Dies) answer = TownAnswer.KeeperAsks;
            else if (at - asked < Forgets) (answer, held, asked) = (TownAnswer.KeeperHoldsIt, at + Holds, double.NegativeInfinity);
            else (answer, asked) = (TownAnswer.KeeperAsks, at);
        }
        return answer;
    }

    public float HeardTo(int i, TownAnswer answer) => answer is TownAnswer.OnlyKnocks ? Knocks : Carries(sounds[i]);

    public IEnumerable<int> LookUp(int i, TownAnswer answer, IReadOnlyList<Vector3> people)
    {
        float within = HeardTo(i, answer) * (Warns(sounds[i]) ? 1f : LooksShare);
        for (int p = 0; p < people.Count; p++)
            if ((people[p] - sounds[i].at).magnitude <= within) yield return p;
    }

    public int Keeper(int i, IReadOnlyList<Vector3> people)
    {
        int best = -1;
        float least = float.MaxValue;
        for (int p = 0; p < people.Count; p++)
            if ((people[p] - sounds[i].at).sqrMagnitude < least) (best, least) = (p, (people[p] - sounds[i].at).sqrMagnitude);
        return best;
    }
}
