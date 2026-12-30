using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The rock where the castle town's island ends over the ocean (#1824): the game's own broken cliffs (LandPlan/BrokenCliffs, #1660) laid on this island by a page of its own, in beds that run on round every corner, with buttresses, clefts, ledges, fallen blocks at the foot and turf at the brow. Which squares of the ground it takes the place of is Holes.
public sealed class CastleRock
{
    public const float Step = 2f, Half = 800f, HoleWest = -580f, HoleSouth = -480f;
    public const int Wide = 801, HolesWide = 150, HolesDeep = 480;
    public const float East = -372f;

    public static readonly LayerPage Page = new()
    {
        name = "the lord's cliff", rock = "sandstone", like = "the Old Man of Hoy's neighbours, in a greyer stone",
        thick = 6.4f, uneven = 0.95f, dip = 0.035f, dipEast = 0.5f, dipNorth = 0.85f, swell = 1.4f,
        softLeast = 0.7f, softMost = 1.5f, softBack = 2.2f, softOneIn = 2.6f, runsOn = 0.6f, brow = 6f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 7.6f, standing = 1f, relief = 4.4f, stubs = 0f, proud = 0.7f,
        cleft = 1.6f, cleftDeep = 5f, geo = 5f, geoDeep = 12f,
        upright = 0.45f, ledge = 1.1f, climbs = 0.1f, nose = 5f, noseWide = 34f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 1.2f,
        lineEvery = 0f, lineWide = 1f, lineDark = 0f, stripes = 0.62f, runs = 0.5f, threads = 0f, birds = 0.7f, plants = 0.6f,
        colour = new Vector3(0.33f, 0.3f, 0.25f), softColour = new Vector3(0.27f, 0.155f, 0.09f), own = 0.85f,
    };

    readonly CastlePlan plan;
    readonly CastleMason m;
    BrokenCliffs rock;

    public CastleRock(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    public BrokenCliffs Rock => rock ??= Broken(plan, Asked(), Wide, Step, Half);

    float Asked(Vector2 p) => plan.ground.High(new Vector2(Mathf.Min(p.x, East), p.y));

    float[] Asked()
    {
        var heights = new float[Wide * Wide];
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) heights[j * Wide + i] = Asked(new Vector2(i * Step - Half, j * Step - Half));
        });
        return heights;
    }

    public static BrokenCliffs Broken(CastlePlan plan, float[] heights, int n, float step, float half) => new(heights, n, step, half, plan.recipe.seed, System.Array.Empty<WallPiece>(), Kept(plan), default, Page, true);

    static List<KeptRound> Kept(CastlePlan plan)
    {
        var kept = new List<KeptRound>();
        foreach (var end in new[] { plan.holdWall.points[0], plan.holdWall.points[^1] })
            for (int k = 0; k < 7; k++)
            {
                Vector2 at = end + CastleMason.Round(k == 0 ? 0f : 4.5f, k * 60f);
                kept.Add(new KeptRound(new Vector3(at.x, plan.ground.High(at), at.y), 3f, 4f));
            }
        foreach (var end in new[] { plan.holdWall.points[0], plan.holdWall.points[^1] })
            for (int k = 0; k < 10; k++)
            {
                Vector2 at = end + CastleMason.Round(8f, k * 36f);
                if (plan.ground.High(at) > plan.recipe.castle.ground - 3f) kept.Add(new KeptRound(new Vector3(at.x, plan.ground.High(at), at.y), 3f, 2.5f));
            }
        foreach (var at in CastleWard.Brow(plan)) kept.Add(new KeptRound(new Vector3(at.x, plan.recipe.castle.ground, at.y), 2.6f, 2.5f));
        return kept;
    }

    public CastleRock Lay()
    {
        m.Set(CastleMason.Flat);
        m.solid = false;
        var isle = new IslandCliffs(Rock);
        Level(isle, CliffKey.Coarsest, CastleSeen.Sky);
        Level(isle, CliffKey.Feet, CastleSeen.Wide);
        m.solid = true;
        return this;
    }

    void Level(IslandCliffs isle, int level, CastleSeen when)
    {
        var keys = isle.Chunks.At(level);
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = isle.Piece(keys[k], out _));
        foreach (var piece in pieces)
        {
            Part(piece.rock, when, false);
            Part(piece.ground, when, true);
        }
    }

    void Part(CliffPiece.Part part, CastleSeen when, bool turf)
    {
        for (int t = 0; t < part.tris.Length; t += 3)
        {
            var a = part.corners[part.tris[t]];
            var b = part.corners[part.tris[t + 1]];
            var c = part.corners[part.tris[t + 2]];
            float top = Mathf.Max(a.at.y, Mathf.Max(b.at.y, c.at.y));
            if (top < (when == CastleSeen.Sky ? 5f : -4f) || a.at.x + b.at.x + c.at.x > 3f * (East - 1f)) continue;
            float open = Mathf.Lerp(0.5f, 1f, (a.look.a + b.look.a + c.look.a) / 765f);
            m.Use(turf ? CastleStuff.Grass : CastleStuff.Rock, turf ? Shaded(118, 126, 74, open) : Look(a.look, open), when);
            m.Three(a.at, b.at, c.at);
        }
    }

    static Color32 Look(Color32 look, float open)
    {
        float tone = open * (0.9f + 0.2f * look.g / 255f);
        return look.b == CliffPiece.Soft ? Shaded(134, 116, 98, tone) : look.b == CliffPiece.Fallen ? Shaded(140, 134, 124, tone) : look.r > 200 ? Shaded(198, 188, 168, tone) : Shaded(160, 152, 138, tone);
    }

    static Color32 Shaded(int r, int g, int b, float by) => new((byte)Mathf.Min(255f, r * by), (byte)Mathf.Min(255f, g * by), (byte)Mathf.Min(255f, b * by), 255);

    public byte[] Holes()
    {
        var made = new byte[HolesWide * HolesDeep];
        for (int j = 0; j < HolesDeep; j++)
            for (int i = 0; i < HolesWide; i++)
                if (HoleWest + (i + 0.5f) * Step < East - 1f && Rock.InHole(HoleWest + (i + 0.5f) * Step, HoleSouth + (j + 0.5f) * Step)) made[j * HolesWide + i] = 255;
        return made;
    }
}
