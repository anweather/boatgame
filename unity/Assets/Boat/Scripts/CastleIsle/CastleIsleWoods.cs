using System.Collections.Generic;
using UnityEngine;

// What grows on the castle island and why there (#1823). Before people: black pines behind the beaches, the first against salt and blown sand; dark glossy trees low down and in the gorges; red pine on the thin ground of the ridges; lighter woods between; and the wild cherry by itself among them all, oftener where it is sunny. After people: the ways, fields, village and castle cleared, and the slopes under the castle's walls kept open so that nobody comes up unseen; above the village the woods cut by turns, some plots just cut and some half grown; and round the wild cherries of the pilgrims' two ways the other trees cleared and cherries planted, in flower at the foot, at their height half way, in bud at the top.
public sealed class CastleIsleWoods
{
    public readonly struct Stand
    {
        public readonly CastleIsleTree tree;
        public readonly int shape, when;
        public readonly Vector3 at;
        public readonly float turn, size, tone;

        public Stand(CastleIsleTree tree, int shape, Vector3 at, float turn, float size, float tone, int when) => (this.tree, this.shape, this.at, this.turn, this.size, this.tone, this.when) = (tree, shape, at, turn, size, tone, when);
    }

    public const int Before = -1, Always = 0, After = 1;
    public const float Foot = 27f, Middle = 54f, Apart = 5.7f;
    public readonly List<Stand> all = new();
    readonly CastleIsleRaised land;
    readonly CastleIslePlan plan;
    readonly System.Func<Vector2, float, bool> taken;
    int turn;

    public CastleIsleWoods(CastleIsleRaised land, System.Func<Vector2, float, bool> taken)
    {
        (this.land, plan, this.taken) = (land, land.plan, taken);
        Wild();
        Groves();
        Bamboo();
        Clipped();
        Scrub();
        foreach (var p in land.fields.seedlings) all.Add(new Stand(CastleIsleTree.Reed, 0, p, U(0f, 6.283f), U(0.16f, 0.22f), 0.9f, After));
        foreach (var (at, size) in land.waters.stones) all.Add(new Stand(CastleIsleTree.Stone, all.Count % 3, at, U(0f, 6.283f), size, U(-0.5f, 0.6f), After));
        CastleFieldEdges.Dress(land.fields, (tree, at, turned, size, form) => all.Add(new Stand(tree, form, at, turned, size, U(-0.5f, 0.6f), After)));
    }

    float U() => Seeded.Unit(CastleIsleRock.Seed, 9, turn++);

    float U(float a, float b) => Mathf.Lerp(a, b, U());

    static float Read(float[] g, Vector2 p) => CastleIsleRaised.Read(g, p);

    public static float Sunny(float[] g, Vector2 p)
    {
        float north = (Read(g, p + new Vector2(0f, 6f)) - Read(g, p - new Vector2(0f, 6f))) / 12f, east = (Read(g, p + new Vector2(6f, 0f)) - Read(g, p - new Vector2(6f, 0f))) / 12f;
        return Mathf.Clamp(north * 1.6f - east * 0.35f, -1f, 1f);
    }

    static float Steep(float[] g, Vector2 p, float r = 2.5f)
    {
        float x = Read(g, p + new Vector2(r, 0f)) - Read(g, p - new Vector2(r, 0f)), y = Read(g, p + new Vector2(0f, r)) - Read(g, p - new Vector2(0f, r));
        return Mathf.Sqrt(x * x + y * y) / (2f * r);
    }

    static float Hollow(float[] g, Vector2 p)
    {
        float sum = 0f;
        for (int k = 0; k < 8; k++) sum += Read(g, p + 22f * new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)));
        return sum / 8f - Read(g, p);
    }

    void Put(CastleIsleTree tree, Vector2 p, float size, float tone, int when, float turned = -1f, int form = -1)
    {
        float y = when == Before ? Read(land.before, p) : when == After ? land.Height(p) : Mathf.Min(land.Height(p), Read(land.before, p));
        all.Add(new Stand(tree, form >= 0 ? form : Mathf.Min((int)(Seeded.Unit(CastleIsleRock.Seed, all.Count, 11) * CastlePlants.Forms(tree)), CastlePlants.Forms(tree) - 1), new Vector3(p.x, y - 0.12f, p.y), turned >= 0f ? turned : U(0f, 6.283f), size, tone, when));
    }

    void Wild()
    {
        int n = (int)(2f * CastleIsleRock.Half / Apart) - 4;
        for (int k = 0; k < n * n; k++)
        {
            int i = k % n + 2, j = k / n + 2;
            var p = new Vector2((i + (j % 2) * 0.5f + U(-0.36f, 0.36f)) * Apart - CastleIsleRock.Half, (j + U(-0.36f, 0.36f)) * Apart - CastleIsleRock.Half);
            float c = U(), d = U(), size = U(0.78f, 1.16f), tone = U(-0.7f, 0.9f), leans = U(-0.6f, 0.6f), steep = Steep(land.before, p);
            if (Grows(p, c, d, steep) is not { } tree) continue;
            if (steep > 0.74f) size *= 0.66f;
            if (tree == CastleIsleTree.RedPine && Read(land.before, p) > 84f) size *= 0.72f;
            Rooted(tree, p, size, tone, tree == CastleIsleTree.BlackPine ? Mathf.Atan2(-p.y, -p.x) + leans : -1f, c);
        }
    }

    CastleIsleTree? Grows(Vector2 p, float c, float d, float steep)
    {
        float h = Read(land.before, p), inland = CastleIsleRock.Inland(p), hollow = Hollow(land.before, p), lies = h + CastleIsleRock.Noise(p, 60f, 61) * 9f, stand = CastleIsleRock.Noise(p, 26f, 65);
        if (h < 2.3f || inland < 7f || steep > 1.12f || steep > 0.8f && d > 0.78f) return null;
        if (inland < 22f + 12f * stand + 6f * d && h < 26f) return c > (steep < 0.2f ? 0.6f : 0.78f) + 0.3f * stand ? steep > 0.3f && d > 0.8f ? CastleIsleTree.Glossy : null : CastleIsleTree.BlackPine;
        if (lies > 104f && c < 0.34f) return null;
        if (lies > 88f || hollow < -4.6f && h > 34f) return c < 0.62f ? CastleIsleTree.RedPine : c < 0.76f ? CastleIsleTree.BlackPine : CastleIsleTree.Oak;
        if (d < Mathf.Lerp(0.012f, 0.085f, Mathf.Clamp01(Sunny(land.before, p) * 1.4f + 0.25f)) && h > 12f) return CastleIsleTree.WildCherry;
        if (hollow > 1.6f || lies < 44f) return c < 0.5f - 0.2f * stand ? CastleIsleTree.Glossy : c < 0.9f ? CastleIsleTree.Camphor : CastleIsleTree.Oak;
        return c < 0.4f ? CastleIsleTree.Oak : c < 0.58f ? CastleIsleTree.RedPine : c < 0.8f ? CastleIsleTree.Glossy : CastleIsleTree.Camphor;
    }

    int Bent(Vector2 p, float c)
    {
        float inland = CastleIsleRock.Inland(p), steep = Steep(land.before, p);
        if (steep > 0.55f || inland < 13f && steep > 0.3f) return c < 0.4f ? 5 : 1;
        int k = (int)(Seeded.Unit(CastleIsleRock.Seed, Mathf.RoundToInt(p.x * 7f + p.y * 131f), 13) * 6f);
        return k == 5 ? 6 : k;
    }

    void Scrub()
    {
        const float Between = 4.1f;
        int n = (int)(2f * CastleIsleRock.Half / Between) - 6;
        for (int k = 0; k < n * n; k++)
        {
            var p = new Vector2((k % n + 3 + U(-0.45f, 0.45f)) * Between - CastleIsleRock.Half, (k / n + 3 + U(-0.45f, 0.45f)) * Between - CastleIsleRock.Half);
            float h = Read(land.before, p), c = U(), size = U(0.6f, 1.35f), inland = CastleIsleRock.Inland(p), wanted = CastleIsleRock.Noise(p, 13f, 211);
            if (h < 2.6f || inland < 8f) continue;
            float steep = Steep(land.before, p), shore = inland < 46f ? 0.42f : 0f, bare = h > 82f ? 0.5f : 0f, edge = steep > 0.5f ? 0.35f : 0f;
            if (c > Mathf.Max(shore, Mathf.Max(bare, edge)) + 0.45f * wanted || steep > 1.7f) continue;
            bool court = p.x > CastleIslePlan.CourtMin.x - 3f && p.x < CastleIslePlan.CourtMax.x + 3f && p.y > CastleIslePlan.CourtMin.y - 3f && p.y < CastleIslePlan.CourtMax.y + 3f, gone = court || taken(p, 1f) || land.fields.Holds(p, 2f);
            Put(CastleIsleTree.Scrub, p, size, U(-0.8f, 0.8f), gone ? Before : Always, -1f, h > 82f ? 0 : -1);
        }
    }

    void Rooted(CastleIsleTree tree, Vector2 p, float size, float tone, float turned, float c)
    {
        bool cherry = tree == CastleIsleTree.WildCherry, gone = taken(p, 2.6f) || Watched(p) || !cherry && Grove(p, 0f);
        float plot = cherry || tree == CastleIsleTree.BlackPine ? -1f : Coppiced(p, Read(land.before, p));
        Put(tree, p, size, tone, gone || plot >= 0f ? Before : Always, turned, tree == CastleIsleTree.BlackPine ? Bent(p, c) : -1);
        if (!gone && plot > 0.05f) Put(c < 0.8f ? CastleIsleTree.Oak : CastleIsleTree.RedPine, p, size * plot, tone, After);
    }

    public static bool Watched(Vector2 p)
    {
        var d = new Vector2(Mathf.Max(0f, Mathf.Max(CastleIslePlan.CourtMin.x - p.x, p.x - CastleIslePlan.CourtMax.x)), Mathf.Max(0f, Mathf.Max(CastleIslePlan.CourtMin.y - p.y, p.y - CastleIslePlan.CourtMax.y)));
        float to = p.y < CastleIslePlan.CourtMin.y ? 46f : p.x < CastleIslePlan.CourtMin.x ? 15f : 24f;
        return d.magnitude < to + 7f * CastleIsleRock.Noise(p, 21f, 281);
    }

    public static float Coppiced(Vector2 p, float h)
    {
        bool above = p.x > -6f && p.x < 34f && p.y > -178f && p.y < -78f && h > 10f, west = p.x > -200f && p.x < -164f && p.y > -150f && p.y < -56f && h > 9f;
        if (!above && !west) return -1f;
        float which = Seeded.Grain(77, Mathf.FloorToInt((p.x + p.y * 0.35f) / 27f) + 900, Mathf.FloorToInt((p.y - p.x * 0.3f) / 31f) + 900);
        return which < 0.3f ? 0f : which < 0.6f ? 0.42f : 0.74f;
    }

    public bool Grove(Vector2 p, float more)
    {
        var low = plan.Way("the low way");
        float off = low.Off(p, out float s);
        if (off < 5.5f + more && s > 24f) return true;
        off = plan.Way("the cherry way").Off(p, out s);
        if (off < 15f + 5f * CastleIsleRock.Noise(p, 24f, 71) + more) return true;
        float pond = CastlePond.Off(p);
        return pond < 9f + more;
    }

    void Cherry(Vector2 p, float size)
    {
        float h = land.Height(p) + 3f * CastleIsleRock.Noise(p, 19f, 81);
        Put(h < Foot ? CastleIsleTree.Cherry : h < Middle ? CastleIsleTree.CherryTall : CastleIsleTree.CherryBud, p, size, U(-0.5f, 0.5f), After);
    }

    bool Room(Vector2 p, float apart, List<Vector2> had)
    {
        foreach (var q in had) if ((q - p).sqrMagnitude < apart * apart) return false;
        return true;
    }

    void Groves()
    {
        var had = new List<Vector2>();
        void Try(Vector2 p, float apart, float size)
        {
            if (!Room(p, apart, had) || taken(p, 0.9f) || Steep(land.high, p, 1.5f) > 0.95f || land.Height(p) < 2f) return;
            had.Add(p);
            Cherry(p, size);
        }
        var low = plan.Way("the low way");
        for (int k = 26; k < low.at.Length - 3; k += 4)
            foreach (float s in new[] { 1f, -1f }) Try(low.Beside(k + (s > 0f ? 0 : 2), s * (low.half + U(1.3f, 2f))), 6.4f, U(0.9f, 1.12f));
        var up = plan.Way("the cherry way");
        for (int k = 4; k < up.at.Length - 5; k += 3)
            foreach (float s in new[] { 1f, -1f })
                foreach (float row in new[] { up.half + 1.5f, 7.6f, 13.2f }) Try(up.Beside(k, s * (row + U(-0.6f, 0.9f))), row < 4f ? 5.6f : 6f, U(0.82f, 1.1f));
        for (int k = 0; k < 40; k++)
        {
            float a = k * 2f * Mathf.PI / 40f;
            var p = CastlePond.At + new Vector2(Mathf.Cos(a) * 26f, Mathf.Sin(a) * 22f);
            Try(p, 8.5f, U(0.86f, 1.05f));
        }
        Put(CastleIsleTree.OldCherry, CastlePond.At + new Vector2(1.5f, 1.4f), 1f, 0.2f, After);
        foreach (var (x, y) in new[] { (55f, -62f), (84f, -58f), (40f, -10f), (86f, -12f) }) Try(new Vector2(x, y), 5f, 0.95f);
    }

    void Bamboo()
    {
        var ways = new[] { plan.Way("the low way"), plan.Way("the high way"), plan.Way("the channel path") };
        for (int k = 0; k < 1500; k++)
        {
            var p = new Vector2(U(-190f, -44f), U(-60f, 52f));
            float grove = CastleIsleRock.Noise(p, 34f, 91);
            if (grove < (p.x > -132f && p.y > -14f ? -0.35f : 0.12f) || taken(p, 1.4f) || Grove(p, 2f) || Steep(land.high, p) > 0.8f || land.Height(p) < 14f) continue;
            if (Mathf.Min(ways[1].Off(p, out _), ways[2].Off(p, out float along)) > 26f) continue;
            int near = Mathf.Clamp(Mathf.RoundToInt(along), 0, ways[2].at.Length - 1);
            if (ways[2].Off(p, out _) < 30f && Vector2.Dot(p - ways[2].at[near], ways[2].Left(near)) < 0f) continue;
            Put(CastleIsleTree.Bamboo, p, U(0.8f, 1.12f), U(-0.4f, 0.6f), After);
        }
    }

    void Clipped()
    {
        for (int k = 0; k < 46; k++)
        {
            float a = k * 2f * Mathf.PI / 46f + U(-0.05f, 0.05f), r = 15f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            while (CastlePond.Off(CastlePond.At + way * r) < 1.5f) r += 0.25f;
            var p = CastlePond.At + way * (r + U(0f, 1.4f));
            if (k % 3 == 2 || taken(p, 0.7f)) continue;
            Put(CastleIsleTree.Azalea, p, U(0.7f, 1.3f), U(-0.5f, 0.5f), After);
        }
        foreach (string name in new[] { "the shrine", "the temple", "the tea room" })
        {
            var q = plan.Of(name);
            for (int k = 0; k < 22; k++)
            {
                float a = k * 2f * Mathf.PI / 22f;
                var p = q.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (q.radius + U(-0.6f, 0.8f));
                if (!taken(p, 0.6f) && k % 4 != 1) Put(CastleIsleTree.Azalea, p, U(0.7f, 1.2f), U(-0.5f, 0.5f), After);
            }
        }
    }
}
