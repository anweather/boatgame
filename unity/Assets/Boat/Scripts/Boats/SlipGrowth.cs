using System;
using System.Collections.Generic;
using UnityEngine;

// How the crew's ship grows on her slip between one paid piece and the next (-ship-on-the-slip, #1655): each piece is put up in Steps days' works in the order a wooden ship is built (the midship frame first and then both ways, the planks from the keel up, beams before boards, the after mast first, the goose last), and one plank more at a time while somebody stands and watches. Eyes says when a day's work may be shown (nobody near enough to see it, or nobody there) and when one plank goes on under their eyes; Greyed says how silver her oak has gone when nobody has paid for a long while. Plain sums, the same on every machine from the same clock.
public static class SlipGrowth
{
    public const int Steps = 8, Furnished = 5, GreySteps = 3;
    public const float WayInAt = 2.5f, WayInHalf = 0.6f, WayInFrom = -1.35f, SeenWithin = 500f, AlwaysWithin = 45f, SeenHalf = 60f;
    public const double WatchedEvery = 90.0, UnseenFor = 15.0, GreysAfter = 3600.0, GreysEvery = 3600.0;
    public static readonly float[] WayInEdges = { WayInAt - WayInHalf, WayInAt + WayInHalf };

    public const float FrameStep = 0.72f, FrameTo = 12.9f;

    public static readonly float[] Frames = FramesInOrder();

    static float[] FramesInOrder()
    {
        var all = new List<float>();
        for (float z = ShipPlan.Stern + 0.1f; z < FrameTo; z += FrameStep) all.Add(z);
        all.Sort((a, b) => Mathf.Abs(a - 0.4f).CompareTo(Mathf.Abs(b - 0.4f)));
        return all.ToArray();
    }

    public static int FramesUp(ShipDress d) => d.stage >= ShipStage.Ribs ? Frames.Length : Mathf.Min(Frames.Length, Frames.Length * d.done / Steps + d.more);

    public static bool InTheWay(float z, float side) => side < 0f && Mathf.Abs(z - WayInAt) < FrameStep * 0.5f;

    public readonly struct Plank
    {
        public readonly int strake, piece;
        public readonly float side, from, to;

        public Plank(int strake, float side, int piece, float from, float to)
        {
            this.strake = strake;
            this.side = side;
            this.piece = piece;
            this.from = from;
            this.to = to;
        }

        public Vector3 Middle => ShipMadeHull.Skin((from + to) * 0.5f, (strake + 0.5f) / ShipMadeHull.Strakes, side);
    }

    static readonly Dictionary<(int, int), int> numbers = new();

    public static readonly Plank[] Planks = PlanksInOrder();

    static Plank[] PlanksInOrder()
    {
        var all = new List<Plank>();
        const float to = ShipMadeHull.EndZ + 0.4f;
        for (int k = 0; k < ShipMadeHull.Strakes; k++)
            foreach (float side in new[] { -1f, 1f })
            {
                float from = ShipPlan.Stern;
                int now = ShipMadeHull.PieceAt(k, from + 0.01f);
                for (float z = from; z < to; z += 0.05f)
                {
                    int piece = ShipMadeHull.PieceAt(k, z + 0.06f);
                    if (piece == now && z + 0.05f < to) continue;
                    int number = now + (side > 0f ? 50 : 0);
                    numbers[(k, number)] = all.Count;
                    all.Add(new Plank(k, side, number, from, z + 0.05f));
                    from = z + 0.05f;
                    now = piece;
                }
            }
        return all.ToArray();
    }

    public static int PlanksOn(ShipDress d) => d.stage >= ShipStage.Planks ? Planks.Length : d.stage < ShipStage.Ribs ? 0 : Mathf.Min(Planks.Length, Planks.Length * d.done / Steps + d.more);

    public static bool Planked(ShipDress d, int k, float side, int piece, float z)
    {
        if (!numbers.TryGetValue((k, piece), out int n)) n = Planks.Length - 1;
        if (d.only >= 0) return n == d.only;
        if (n >= PlanksOn(d)) return false;
        bool open = !d.Built(ShipStage.DeckAndMasts) && side < 0f && Mathf.Abs(z - WayInAt) < WayInHalf;
        return !open || ShipMadeHull.Skin(WayInAt, (k + 0.5f) / ShipMadeHull.Strakes, side).y < WayInFrom;
    }

    public static bool Painted(ShipDress d, int strake) => d.stage >= ShipStage.SailsAndName || d.stage == ShipStage.DeckAndMasts && strake < ShipMadeHull.Strakes * (d.done - 3) / 4;

    public static string Tone(ShipDress d, int k, int piece)
    {
        float u = ShipWright.U(k * 97 + piece, 5);
        if (k <= ShipMadeHull.WaterStrake && d.stage >= ShipStage.Planks) return CityLooks.ShipTar;
        if (!Painted(d, k)) return u < 0.38f ? CityLooks.ShipOakPale : u > 0.9f ? CityLooks.ShipOakDark : CityLooks.ShipOak;
        if (k == ShipMadeHull.PortStrake || k == ShipMadeHull.PortStrake + 1) return CityLooks.ShipCream;
        if (k == ShipMadeHull.PortStrake - 1 || k == ShipMadeHull.PortStrake + 2) return CityLooks.ShipTar;
        return k >= ShipMadeHull.Strakes - 1 ? CityLooks.ShipGreyDark : u < 0.3f ? CityLooks.ShipOakPale : CityLooks.ShipOak;
    }

    public static readonly int[] MastOrder = { 2, 0, 1 };

    public static int MastsUp(ShipDress d) => d.stage >= ShipStage.SailsAndName ? 3 : d.stage < ShipStage.DeckAndMasts ? 0 : Mathf.Min(3, d.done);

    public static bool Up(ShipDress d, int mast) => Array.IndexOf(MastOrder, mast) < MastsUp(d);

    public static int Greyed(double sinceLastWork, bool whole) => whole ? 0 : (int)Math.Clamp(Math.Floor((sinceLastWork - GreysAfter) / GreysEvery) + 1.0, 0.0, GreySteps);

    public static bool Sees(Vector3 eye, Vector3 look, Vector3 her)
    {
        var to = her - eye;
        float far = to.magnitude;
        return far < AlwaysWithin || far < SeenWithin && Vector3.Angle(look, to) < SeenHalf;
    }

    public static ShipStage StageOf(int standing) => (ShipStage)Mathf.Clamp(standing - 1, 0, ShipStory.PiecesInAll - 1);

    public static bool AtWork(float hour) => hour >= SlipFolk.From && hour < SlipFolk.WrightTo - 1f;

    public static bool MayLaunch(ShipStory story, bool whole, float hour) => whole && !story.Launched && AtWork(hour);

    public static ShipDress Dress(ShipStory story, SlipSeen seen) => new()
    {
        onSlip = true, played = true, age = ShipAge.New, name = story.Name, keepsakes = Array.Empty<string>(), sailsSet = false, oarsDrawn = false,
        stage = seen.stage, done = seen.done, more = seen.more, unlaid = seen.unlaid, greyed = seen.greyed,
    };

    public static int DoneAt(float rising) => Mathf.Clamp(Mathf.FloorToInt(rising * Steps), 0, Steps - 1);
}

public struct SlipSeen
{
    public ShipStage stage;
    public int done, more, greyed;
    public bool standing, unlaid;
    public double unseenSince, lastPlank;

    public bool Look(ShipStage stage, int done, bool anyoneSees, double now, bool building, bool unlaid = false, int greyed = 0)
    {
        if (anyoneSees || !standing) unseenSince = now;
        if (!standing || now - unseenSince >= SlipGrowth.UnseenFor)
        {
            bool moved = !standing || this.stage != stage || this.done != done || more != 0 || this.unlaid != unlaid || this.greyed != greyed;
            standing = true;
            this.stage = stage;
            this.done = done;
            this.unlaid = unlaid;
            this.greyed = greyed;
            more = 0;
            lastPlank = now;
            return moved;
        }
        if (!building || this.unlaid || !OneAtATime(this.stage) || more >= MostMore || now - lastPlank < SlipGrowth.WatchedEvery) return false;
        lastPlank = now;
        more++;
        return true;
    }

    public const int MostMore = 12;

    public static bool OneAtATime(ShipStage stage) => stage is ShipStage.Keel or ShipStage.Ribs;
}
