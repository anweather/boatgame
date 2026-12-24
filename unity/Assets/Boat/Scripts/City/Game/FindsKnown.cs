using System.Collections.Generic;
using UnityEngine;

// What a find tells the crew the moment a hand takes it (Finds, FindSort.Know): the bark the nearest shore their chart lacks, the warning stick the nearest whirlpool, the board the island's own name, the tied sticks the nearest homes; where the first choice has nothing to tell, the nearest shore the chart lacks, so none of them is ever empty. True places all, fixed by the world's seed; only which of them the crew still lacks is the chart's. Places of the world.
public static class FindsKnown
{
    public const float ShoresFrom = 2500f, ShoresTo = 40000f, WhirlsTo = 25000f, HomesTo = 20000f;

    public readonly struct Told
    {
        public readonly bool any, name;
        public readonly Vector2 at;
        public readonly SeenFar what;

        public Told(Vector2 at, SeenFar what, bool name = false)
        {
            any = true;
            this.name = name;
            this.at = at;
            this.what = what;
        }
    }

    public static Told Of(Find find, Vector2 island, IReadOnlyList<Vector2> shores, System.Func<Vector2, bool> lived, IReadOnlyList<Vector2> whirls, System.Func<Vector2, bool> charted, System.Func<Vector2, bool> named)
    {
        var row = Finds.Of(find);
        if (row == null || row.sort != FindSort.Know) return default;
        if (find == Find.NameBoard && !named(island)) return new Told(island, SeenFar.Isle, true);
        if (find == Find.WarningStick)
        {
            var whirl = Nearest(island, whirls, 0f, WhirlsTo, charted);
            if (whirl.HasValue) return new Told(whirl.Value, SeenFar.Whirl);
        }
        if (find == Find.KnottedWay)
        {
            float past = ShoresFrom;
            for (int k = 0; k < shores.Count; k++)
            {
                var next = Nearest(island, shores, past, HomesTo, charted);
                if (!next.HasValue) break;
                if (lived(next.Value)) return new Told(next.Value, SeenFar.Smoke);
                past = World.Distance(island, next.Value) + 0.01f;
            }
        }
        var shore = Nearest(island, shores, ShoresFrom, ShoresTo, charted);
        return shore.HasValue ? new Told(shore.Value, SeenFar.Isle) : default;
    }

    static Vector2? Nearest(Vector2 from, IReadOnlyList<Vector2> places, float past, float within, System.Func<Vector2, bool> charted)
    {
        Vector2? best = null;
        float least = within;
        foreach (var p in places)
        {
            float away = World.Distance(from, p);
            if (away < past || away >= least || charted(p)) continue;
            least = away;
            best = p;
        }
        return best;
    }
}
