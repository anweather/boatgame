using System.Collections.Generic;

// Lightning on the mast in play (B511, D23): every crewed boat's MastLightning, kept by her name and placed as the freak wave's (FreakWaves.PlaceOf, so every peer finds the same boat from the shared moment's place); the keeper steps them on the game's one book once a second with each boat's flash near her, design, sails and patches' fire, and hears which boat was struck and at which mast; a moment waiting for a boat no longer crewed passes. Every peer asks which boat's tallest whole masthead glows (Glowing, from the shared moment) and how bright (Bright: the sign, never under Faint while it waits). Plain C#, built in the core.
public sealed class MastLightnings
{
    public const float Faint = 0.25f;

    public readonly struct Rigged
    {
        public readonly string name;
        public readonly BoatDesign design;
        public readonly Sail[] sails;
        public readonly float flashNear;
        public readonly PatchFire fire;

        public Rigged(string name, BoatDesign design, Sail[] sails, float flashNear, PatchFire fire = null)
        {
            this.name = name;
            this.design = design;
            this.sails = sails;
            this.flashNear = flashNear;
            this.fire = fire;
        }
    }

    public readonly struct Strike
    {
        public readonly int boat;
        public readonly int mast;

        public Strike(int boat, int mast)
        {
            this.boat = boat;
            this.mast = mast;
        }

        public bool Struck => boat >= 0;

        public static readonly Strike None = new(-1, -1);
    }

    readonly Dictionary<string, MastLightning> each = new();

    public static long PlaceOf(string boat) => FreakWaves.PlaceOf(boat);

    public MastLightning Of(string boat)
    {
        if (!each.TryGetValue(boat, out var m)) each[boat] = m = new MastLightning(PlaceOf(boat));
        return m;
    }

    public static bool WaitingOn(ChanceBook book, out long place)
    {
        place = book.IsWaiting && book.Waiting.Kind == ChanceKind.Lightning ? book.Waiting.place : 0L;
        return book.IsWaiting && book.Waiting.Kind == ChanceKind.Lightning;
    }

    public static int Glowing(ChanceBook book, IReadOnlyList<string> boats)
    {
        if (book == null || !WaitingOn(book, out long place)) return -1;
        for (int i = 0; i < boats.Count; i++) if (PlaceOf(boats[i]) == place) return i;
        return -1;
    }

    public float Bright(ChanceBook book, double now, in Rigged boat)
    {
        var mast = Of(boat.name);
        if (!mast.Waiting(book)) return 0f;
        return System.Math.Max(Faint, mast.Sign(book.Seed, now, boat.flashNear, boat.design, boat.sails));
    }

    public Strike Step(ChanceBook book, double now, IReadOnlyList<Rigged> boats)
    {
        if (WaitingOn(book, out long place) && !Aboard(place, boats)) book.Step(now, 0f);
        if (book.Follows) return Strike.None;
        for (int i = 0; i < boats.Count; i++)
        {
            var b = boats[i];
            var mast = Of(b.name);
            if (mast.Step(book, now, b.flashNear, b.design, b.sails, b.fire) == ChanceEnd.Happened) return new Strike(i, mast.Struck);
        }
        return Strike.None;
    }

    static bool Aboard(long place, IReadOnlyList<Rigged> boats)
    {
        foreach (var b in boats) if (PlaceOf(b.name) == place) return true;
        return false;
    }

    public static int TallestWhole(BoatDesign d, Sail[] sails) => MastLightning.Tallest(d, sails, out _);
}
