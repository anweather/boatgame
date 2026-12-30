using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// What hands did with the animals of the islands (AshoreHeld), kept by the island whether or not its animals stand on this machine: the eggs taken and the ones laid back, and of every crab and goat the last time it was taken and let go. An island whose animals are made again, or first stand here an hour after, is told all of it in its order and so has the same nests as everybody's. A friend who joins gets the host's whole and nothing of their own world's. In no save, so opening one begins with every nest full.
public sealed class AshoreKept
{
    public const double LongOver = 600.0;
    const char Next = ';';
    static readonly Vector2 FarFromTheNest = new(1e5f, 0f);

    readonly SortedDictionary<long, List<AshoreTold>> told = new();

    public IReadOnlyList<AshoreTold> Of(long island) => told.TryGetValue(island, out var its) ? its : System.Array.Empty<AshoreTold>();

    static bool Same(in AshoreTold a, in AshoreTold b) => a.herd == b.herd && a.which == b.which;

    public bool Hears(AshoreTold one)
    {
        if (one.deed is AshoreDeed.None or AshoreDeed.Nipped) return false;
        if (!told.TryGetValue(one.island, out var its)) told[one.island] = its = new List<AshoreTold>();
        if (its.Exists(t => Same(t, one) && (t.who, t.take, t.deed, t.clock) == (one.who, one.take, one.deed, one.clock))) return false;
        bool again = one.take && its.FindLastIndex(t => Same(t, one)) is >= 0 and var last && !its[last].take;
        foreach (var over in its.FindAll(t => t.deed != AshoreDeed.Egg && !t.take && (again && Same(t, one) || one.clock - t.clock > LongOver)))
            its.RemoveAll(t => t.deed != AshoreDeed.Egg && Same(t, over) && t.clock <= over.clock);
        its.Add(one);
        return true;
    }

    public void Becomes(int was, int now)
    {
        foreach (var its in told.Values)
        {
            foreach (var t in its.FindAll(t => t.who != was && StillHeld(its, t))) LetGo(its, t);
            for (int i = 0; i < its.Count; i++) its[i] = Named(its[i], was, now);
        }
    }

    static bool StillHeld(List<AshoreTold> its, AshoreTold taken) => taken.take && !its.Exists(l => Same(l, taken) && !l.take && l.who == taken.who && l.clock >= taken.clock);

    static void LetGo(List<AshoreTold> its, AshoreTold taken)
    {
        int at = its.IndexOf(taken);
        if (taken.deed != AshoreDeed.Egg)
        {
            its.RemoveAt(at);
            return;
        }
        (taken.take, taken.at) = (false, FarFromTheNest);
        its.Insert(at + 1, taken);
    }

    static AshoreTold Named(AshoreTold t, int was, int now)
    {
        if (t.who == was) t.who = now;
        return t;
    }

    public void Clear() => told.Clear();

    static string F(double v) => v.ToString("R", CultureInfo.InvariantCulture);

    public string Text
    {
        get
        {
            var text = new StringBuilder();
            foreach (var its in told.Values)
                foreach (var t in its)
                    text.Append(text.Length > 0 ? Next.ToString() : "").Append(t.island).Append(' ').Append(t.herd).Append(' ').Append(t.which).Append(' ').Append(t.who).Append(' ').Append((int)t.deed).Append(' ').Append(t.take ? 1 : 0).Append(' ').Append(F(t.at.x)).Append(' ').Append(F(t.at.y)).Append(' ').Append(F(t.clock));
            return text.ToString();
        }
    }

    public void Takes(string text)
    {
        told.Clear();
        if (string.IsNullOrEmpty(text)) return;
        foreach (string line in text.Split(Next))
        {
            var w = line.Split(' ');
            if (w.Length < 9) continue;
            float Of(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            Hears(new AshoreTold { island = long.Parse(w[0], CultureInfo.InvariantCulture), herd = int.Parse(w[1]), which = int.Parse(w[2]), who = int.Parse(w[3]), deed = (AshoreDeed)int.Parse(w[4]), take = w[5] == "1", at = new Vector2(Of(w[6]), Of(w[7])), clock = double.Parse(w[8], CultureInfo.InvariantCulture) });
        }
    }
}
