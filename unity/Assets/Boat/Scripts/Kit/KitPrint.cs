using UnityEngine;

// A recipe told from every other by one number that is the same in every run (#477): what it is, its size and variety, every solid of it and how much is grown on it.
public static class KitPrint
{
    const float Fine = 8192f;

    public static long With(long all, long next) => unchecked((all ^ next) * 1099511628211L + (all >> 29));

    static long With(long all, float next) => With(all, (long)Mathf.RoundToInt(next * Fine));

    public static long With(long all, Vector3 v) => With(With(With(all, v.x), v.y), v.z);

    static long With(long all, string text)
    {
        foreach (char c in text) all = With(all, c);
        return With(all, text.Length);
    }

    public static long Of(KitRecipe r)
    {
        long all = With(With(With(With(1469598103934665603L, r.city), r.type), r.frontage), r.depth);
        all = With(all, ((r.variant.tall * 8 + r.variant.door) * 8 + r.variant.extra) * 8 + r.variant.age);
        foreach (var solids in new[] { r.near, r.plain, r.within })
            foreach (var s in solids) all = With(With(With(With(With(With(all, s.at), s.size), new Vector3(s.turn.x, s.turn.y, s.turn.z)), s.turn.w), s.look), (int)s.shape);
        foreach (var g in r.grown)
        {
            all = With(With(all, g.look), g.vertices.Count);
            foreach (var v in g.vertices) all = With(all, v);
        }
        return With(all, r.block.Count);
    }
}
