using System.Collections.Generic;
using UnityEngine;

// What a city answers to the life that was there before it (#1807): each place of it that lies where it does because of a tree, a meadow, a track, a cap or a whale, in words one could say while pointing. Only what the planner truly asked is told. Set beside the city the same planner lays on the same island with no life (without), it says too how far off that place lay there (moved), so that what would lie there anyway is known for what it is; and it finds what no plan says of itself, the old trees that would have been built over.
public sealed class LivingAnswer
{
    public string place, because;
    public Vector2 at;
    public float moved;

    public bool Moved => moved >= LivingAnswers.Counts;

    public string Said => $"{place} at {Mathf.RoundToInt(at.x)},{Mathf.RoundToInt(at.y)}: {because}";
}

public static class LivingAnswers
{
    public const float WorksShare = 0.15f, Counts = 8f, New = 999f;

    public static List<LivingAnswer> Of(FreshCity city, FreshCity without = null)
    {
        var all = new List<LivingAnswer>();
        var asked = city.read.living;
        if (!asked.Any) return all;
        var (living, life, d) = (asked.living, asked.living.life, city.districts);
        void Add(string place, Vector2 at, string because, float moved) => all.Add(new LivingAnswer { place = place, at = at, because = because, moved = without == null ? 0f : moved });
        foreach (var w in city.ways.all)
            if (w.beaten && Beaten(asked, w, without, out var where, out float off)) Add(w.name, where, "it goes " + life.Beaten.Substring(2), off);
        if (city.ways.under is { } old) Add("the square at " + life.OldName, old.at, old.why, New);
        if (city.level.Recipe.things.field > 0f && living.At(d.fields) == Grows.Meadow) Add("the fields", d.fields, "they lie on " + life.MeadowIs, Off(without?.districts.fields, d.fields));
        if (city.read.town is { sought: true })
            foreach (var w in city.level.ways)
                if (w.outward && w.Within(d.fields, 6f)) Add(w.name, d.fields, "it goes " + life.SoughtFor, Off(without?.districts.fields, d.fields));
        if (city.read.town == null && life.WorksBecause != null && asked.WorksWorth(d.works) > life.WorksWant * WorksShare) Add("the works", d.works, "they stand " + life.WorksBecause, Off(without?.districts.works, d.works));
        if (life.KeepsRound > 0f)
            foreach (var b in living.beasts.places)
                if (b.haunt == life.KeepsClear && without != null && Built(without, b.at, life.KeepsRound * 0.7f)) Add("a gap in the rows", b.at, life.KeepsBecause, New);
        foreach (var t in living.trees)
            if (t != city.ways.under && without != null && Built(without, t.at, LivingAsked.Roots - 0.6f)) Add("the place left open round " + life.OldName, t.at, t.why, New);
        return all;
    }

    static float Off(Vector2? was, Vector2 now) => was is { } at ? (at - now).magnitude : 0f;

    static bool Built(FreshCity city, Vector2 p, float within)
    {
        foreach (var w in city.level.ways)
            if (w.Within(p, within + w.half)) return true;
        foreach (var h in city.plots.all)
            if ((h.at - p).sqrMagnitude < 2500f && new SquareOblong(h.at, h.front, h.wide, h.deep).Off(p) < within) return true;
        return false;
    }

    static bool Beaten(LivingAsked asked, FreshWay way, FreshCity without, out Vector2 where, out float off)
    {
        (where, off) = (way.Flat(way.line.Count / 2), -1f);
        for (int k = 0; k < way.line.Count; k++)
        {
            var p = way.Flat(k);
            if (!asked.Trod(asked.living.Land.CellOf(p))) continue;
            float least = without == null ? 0f : New;
            if (without != null)
                foreach (var w in without.level.ways) least = Mathf.Min(least, w.Nearest(p, out _));
            if (least > off) (off, where) = (least, p);
        }
        return off >= 0f;
    }
}
