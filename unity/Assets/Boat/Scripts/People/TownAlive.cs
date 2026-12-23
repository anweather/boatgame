using System.Collections.Generic;
using UnityEngine;

// Any town's people brought alive from what the town already knows of them (#149): each a place, a way they face and a bare word for what they do (standing, going, carrying, sitting, working, playing), as the town in the caps has them at dawn, noon and dusk. Those who stand near each other become a circle that talks; everybody gets the acts that fit the word and the hour; those who go walk their own way. The rest is VillageLife's.
public enum TownDoing { Stand, Go, Carry, Sit, Work, Play }

public struct TownFigure
{
    public Vector3 at;
    public float turn, seat;
    public TownDoing doing;
    public bool child;
    public Vector3[] way;
    public float pace;
}

public static class TownAlive
{
    public const float Talks = 1.9f, Alike = 9f, Hours = 24f * 50f;
    public const int Salt = 14903;

    static readonly string[] stands = { "listening", "a cup in the hand", "hands on the hips", "eating", "pointing the way", "shading the eyes", "drinking" };
    static readonly string[] sits = { "eating", "drinking", "chin in hand", "elbows on the knees", "hands on the knees", "whittling", "clapping" };
    static readonly string[] works = { "hands on the knees", "digging", "filling a gourd", "rubbing the hands" };
    static readonly string[] keeps = { "beckoning", "hands on the hips", "pointing the way", "listening" };
    static readonly string[] plays = { "hopping", "clapping", "cheering", "hands on the hips" };

    public static VillageLife Of(int seed, IReadOnlyList<TownFigure> figures, IReadOnlyList<PersonRow> rows, IReadOnlyDictionary<string, PersonFrame> frames)
    {
        var grown = new List<PersonRow>();
        var children = new List<PersonRow>();
        foreach (var r in rows) (r.Age == PersonAge.Child ? children : grown).Add(r);
        var circle = Circles(figures);
        var people = new List<LivePerson>();
        var left = new Dictionary<bool, List<PersonRow>> { [false] = new(grown), [true] = new(children) };
        for (int i = 0; i < figures.Count; i++)
        {
            var f = figures[i];
            var pool = left[f.child];
            if (pool.Count == 0) pool.AddRange(f.child ? children : grown);
            var row = Unlike(pool, figures, people, i);
            pool.Remove(row);
            var p = new LivePerson { index = i, name = row.name, row = row, frame = frames[row.model] };
            p.stays.Add(f.way != null && f.way.Length > 1 ? Goes(f, seed, i) : new LiveStay { from = 0f, to = Hours, post = Post(f, circle[i], seed, i) });
            people.Add(p);
        }
        return new VillageLife(seed, people);
    }

    static PersonRow Unlike(List<PersonRow> pool, IReadOnlyList<TownFigure> figures, List<LivePerson> placed, int i)
    {
        PersonRow best = pool[0];
        float most = -1f;
        foreach (var row in pool)
        {
            float near = Alike;
            foreach (var p in placed)
                if (p.row.model == row.model) near = Mathf.Min(near, (figures[p.index].at - figures[i].at).magnitude);
            if (near <= most) continue;
            (best, most) = (row, near);
            if (most >= Alike) break;
        }
        return best;
    }

    static string[] Circles(IReadOnlyList<TownFigure> f)
    {
        var of = new int[f.Count];
        for (int i = 0; i < of.Length; i++) of[i] = i;
        int Root(int i) => of[i] == i ? i : of[i] = Root(of[i]);
        for (int a = 0; a < of.Length; a++)
            for (int b = a + 1; b < of.Length; b++)
                if (f[a].way == null && f[b].way == null && (f[a].at - f[b].at).magnitude < Talks) of[Root(a)] = Root(b);
        var names = new string[of.Length];
        for (int i = 0; i < of.Length; i++) names[i] = "circle " + Root(i);
        return names;
    }

    static LivePost Post(TownFigure f, string circle, int seed, int i)
    {
        float a = f.turn * Mathf.Deg2Rad;
        var post = new LivePost { at = f.at, heading = new Vector2(Mathf.Sin(a), Mathf.Cos(a)), place = circle, circle = circle };
        (post.posture, post.acts) = f.doing switch
        {
            TownDoing.Sit => (Posture.Seat, sits),
            TownDoing.Work => (Posture.Squat, works),
            TownDoing.Play => (Posture.Stand, plays),
            _ => (Posture.Stand, Seeded.Unit(seed, i, Salt) < 0.2f ? keeps : stands),
        };
        if (f.doing == TownDoing.Sit)
        {
            post.seat = f.seat;
            post.at.y -= f.seat;
        }
        return post;
    }

    static LiveStay Goes(TownFigure f, int seed, int i)
    {
        var along = new float[f.way.Length];
        for (int k = 1; k < along.Length; k++) along[k] = along[k - 1] + new Vector2(f.way[k].x - f.way[k - 1].x, f.way[k].z - f.way[k - 1].z).magnitude;
        string going = f.child ? f.pace > 1.8f ? "running away" : "walking" : f.doing != TownDoing.Carry ? "walking" : (int)(Seeded.Unit(seed, i, Salt + 1) * 5f) switch { 0 or 1 or 2 => "a jar on the head, going", 3 => "carrying a basket", _ => "carrying a log" };
        return new LiveStay { from = 0f, to = along[along.Length - 1] / Mathf.Max(0.1f, f.pace), path = f.way, along = along, going = going };
    }
}
