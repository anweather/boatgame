using UnityEngine;

// A game gone on from a save opens where one was, as plain rules (SavedStart holds the one of this start, Castaway steps it): when it may, whether home is made beside it, and when what is under one's feet or keel is there, so that one is let in. The island one wakes on in a new game is not waited for, nor home, unless one was there.
public sealed class OpensAtTheSave
{
    public const string NewGame = "-new-game", StartedNew = "-started-new";
    public const float DeepEnough = 6f, OverTheSea = 1f, SightFor = 2f, LaidFor = 20f, BoatsBed = 1.5f, HeldFor = 300f;

    static readonly string[] another = { NewGame, StartedNew, "-join-code", "-join-address" };

    public readonly Vector3 at;
    public readonly float yaw;
    public readonly bool aboard, city;
    float unlaid;

    public OpensAtTheSave(Vector3 at, float yaw, bool aboard, bool city = false) => (this.at, this.yaw, this.aboard, this.city) = (at, yaw, aboard, city);

    public Vector2 Flat => new(at.x, at.z);

    public static bool Asked(string[] given, bool wrecked, bool away) => wrecked && !away && !System.Array.Exists(another, flag => System.Array.IndexOf(given, flag) >= 0);

    public bool HomeBeside(Vector2 home, float builtWithin) => World.Distance(Flat, home) < builtWithin;

    public struct Under
    {
        public bool known, solid, laid, cannot;
        public float? land;
    }

    public bool NeedsLand(float? land) => land is { } high && (high > -DeepEnough || !aboard && at.y > OverTheSea);

    public bool There(in Under under, float seconds, float held)
    {
        if (held >= HeldFor) return true;
        if (!under.known) return false;
        if (!NeedsLand(under.land) || under.cannot) return true;
        if (!under.solid) return false;
        if (!under.laid) unlaid += Mathf.Max(seconds, 0f);
        return under.laid || unlaid >= LaidFor;
    }

    public static bool BoatWaits(bool raisedHere, bool solid, float land, bool cannot) => raisedHere && !solid && !cannot && land > -BoatsBed;
}
