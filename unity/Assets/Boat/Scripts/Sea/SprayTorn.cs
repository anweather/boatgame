using UnityEngine;

// Spray near the eye as torn water in place of soft round discs (with -foam-torn, FoamTorn): what a crest or a bow throws is a handful of small bright drops, each a short streak along its flight, and a thin ragged puff that the wind tears apart, gone in about half a second; what a crest farther off throws is the same rags, a little larger, blown down the wind, for a soft streak seen along its flight is a disc. SprayFlecks throws them, Spray sets its particle systems by these numbers and Spray.shader's _TORN draws the puff.
public static class SprayTorn
{
    public const float DropLeast = 0.012f, DropMore = 0.026f, DropBright = 0.8f, DropLives = 0.4f, DropLivesMore = 0.45f;
    public const float PuffLeast = 0.16f, PuffMore = 0.34f, PuffFaintest = 0.26f, PuffFainter = 0.2f, PuffLives = 0.32f, PuffLivesMore = 0.3f, PuffShare = 0.45f;
    public const float PuffFalls = 0.35f, PuffStretch = 0.13f, PuffFrom = 0.6f, PuffTo = 1.7f, PuffClear = 3f, PuffFull = 5f;
    public const float VeilLeast = 0.35f, VeilMore = 0.55f, VeilFaintest = 0.22f, VeilFainter = 0.2f, VeilLives = 0.5f, VeilLivesMore = 0.6f, VeilRises = 0.5f;
    public const int DropsLeast = 2, DropsMore = 5;

    public static void Blown(SprayFlecks flecks, ISprayDrawn drawn, Vector3 at, Vector3 water, Vector3 wind, float torn)
    {
        int veils = 1 + Mathf.RoundToInt(torn * 1.5f * flecks.Next());
        for (int k = 0; k < veils; k++)
            drawn.Emit(SprayFlecks.Mist, at + new Vector3((flecks.Next() - 0.5f) * 3f, flecks.Next() * 0.3f, (flecks.Next() - 0.5f) * 3f),
                water * 0.4f + wind * (0.55f + 0.35f * flecks.Next()) + Vector3.up * (VeilRises + flecks.Next()),
                VeilLives + VeilLivesMore * flecks.Next(), VeilLeast + VeilMore * flecks.Next(), VeilFaintest + VeilFainter * flecks.Next(), 0f);
    }

    public static void Thrown(SprayFlecks flecks, ISprayDrawn drawn, Vector3 at, Vector3 velocity)
    {
        int drops = DropsLeast + Mathf.RoundToInt(DropsMore * flecks.Next());
        for (int k = 0; k < drops; k++)
        {
            var aside = new Vector3(flecks.Next() - 0.5f, flecks.Next() * 0.6f, flecks.Next() - 0.5f);
            drawn.Emit(SprayFlecks.Torn, at + aside * 0.5f, velocity * (0.8f + 0.5f * flecks.Next()) + aside * 1.6f, DropLives + DropLivesMore * flecks.Next(),
                DropLeast + DropMore * flecks.Next() * flecks.Next(), DropBright, 0f);
        }
        if (flecks.Next() < PuffShare)
            drawn.Emit(SprayFlecks.Spray, at, velocity, PuffLives + PuffLivesMore * flecks.Next(), PuffLeast + PuffMore * flecks.Next(), PuffFaintest + PuffFainter * flecks.Next(), 0f);
    }
}
