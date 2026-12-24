using System.Collections.Generic;
using UnityEngine;

// The sails the old dog knows of (#99): any boat under sail and coming nearer, from farther off than anybody ashore can make her out until she is in; once she comes he keeps her in mind until she lies there, or has not come nearer for a while.
public sealed class SailsWatched
{
    public const float From = 45f, To = 3600f, Closing = 0.35f, Forgets = 25f, Barks = 170f, Oars = 140f;

    sealed class One
    {
        public float metres, closes, since;
        public bool comes, barked;
    }

    readonly Dictionary<object, One> known = new();

    public bool Coming { get; private set; }

    public bool Bark { get; private set; }

    public bool Landed { get; private set; }

    public void Begin()
    {
        Coming = Bark = Landed = false;
    }

    public void Sees(object boat, float metres, bool sails, float seconds)
    {
        if (!known.TryGetValue(boat, out var b))
        {
            known[boat] = new One { metres = metres };
            return;
        }
        float closing = Mathf.Clamp((b.metres - metres) / Mathf.Max(seconds, 0.05f), -30f, 30f);
        b.metres = metres;
        b.closes = Mathf.Lerp(b.closes, closing, 1f - Mathf.Exp(-seconds / 3f));
        bool nearer = b.closes > Closing && metres < To;
        b.since = nearer ? 0f : b.since + seconds;
        if (b.comes && metres < From) Landed = true;
        if (metres < From || b.since > Forgets) b.comes = b.barked = false;
        else if ((sails || metres < Oars) && nearer) b.comes = true;
        if (!b.comes) return;
        Coming = true;
        if (b.barked || metres > Barks) return;
        b.barked = Bark = true;
    }
}
