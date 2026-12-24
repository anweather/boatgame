using UnityEngine;

// What the great storm does to somebody out in it (S10, D24), plain: under a breeze's strength nothing; then it leans on them and hurries them along with it; in a push past what feet can hold it throws them down, and they may get up in a few seconds and go on, bent, to anywhere it is less; thrown down a third time out in it, or with the sea over their knees, it takes them, and they wake under the hill, bruised and whole. Nothing is rolled: it is the wind where they stand (StormOverHome.Felt) and how long they have stood in it. Its signs come first: the push grows before it throws.
public sealed class StormOnFoot
{
    public const float LeansFrom = 13f, Throws = 27f, HeldFor = 1.1f, DownFor = 4f, Forgets = 45f, PushMost = 2.6f, TakenAfter = 3, SeaOverKnees = 0.55f, GraceAfter = 2f;

    public enum Does { Nothing, Throws, Takes }

    float over, since = float.PositiveInfinity, grace;

    public int Thrown { get; private set; }

    public static Vector3 Push(float felt, Vector2 way)
    {
        float share = Mathf.Clamp01((felt - LeansFrom) / (Throws - LeansFrom));
        return new Vector3(way.x, 0f, way.y) * (PushMost * share * share);
    }

    public Does Step(float dt, float felt, float seaOver, bool down, bool shelteredByABoat)
    {
        since += dt;
        grace = Mathf.Max(0f, grace - dt);
        if (since > Forgets) Thrown = 0;
        if (shelteredByABoat) return Does.Nothing;
        if (seaOver > SeaOverKnees) return Taken();
        if (down)
        {
            over = 0f;
            grace = GraceAfter;
            return Does.Nothing;
        }
        over = felt >= Throws && grace <= 0f ? over + dt : Mathf.Max(0f, over - dt);
        if (over < HeldFor) return Does.Nothing;
        over = 0f;
        since = 0f;
        return ++Thrown >= TakenAfter ? Taken() : Does.Throws;
    }

    Does Taken()
    {
        over = 0f;
        Thrown = 0;
        grace = GraceAfter * 5f;
        return Does.Takes;
    }
}
