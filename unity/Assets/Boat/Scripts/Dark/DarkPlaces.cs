// The dark places of the world near the players (-dark-places, off by default; the city in the cave, -hollow, turns it on): each a box of light laid once on a worker (DarkBox), given by whatever made the place, the cave by its rock, the home by its plan, the ship by her hull, with the way from the world into its own frame, so that the box goes where the ship goes; the one nearest the eye is handed to the shaders by DarkPlacesShown. A place that moves has no lamps laid in it, for the way their light comes is kept in the place's frame. The lamps in hands are told here every frame.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DarkPlace
{
    public object key;
    public Task<DarkBox> laying;
    public Func<DarkBox> lay;
    public const double AgainAfter = 10.0;
    double again = double.NaN;
    public Func<Vector3, Vector3> into;
    public SunBeam beam;
    public Func<SunThrown?> thrown;
    public float opensTo = EyeOpens.Most, lampsWeigh = 1f, sunWeighs = 1f, blackness;
    public Func<Vector3, bool> owns;
    public float handShare = DarkPlaces.HandShare;
    public readonly float[] groups = new float[LaidCorner.Groups];

    float[] weights;

    public DarkBox Box => laying.Status == TaskStatus.RanToCompletion ? laying.Result : null;

    public int Changed { get; private set; }

    public Exception LaysAgain(double seconds)
    {
        if (laying is not { IsFaulted: true, Exception: var why }) return null;
        bool says = double.IsNaN(again);
        if (!says && seconds < again) return null;
        if (!says) laying = LowWork.OutOfSight(lay);
        again = seconds + AgainAfter;
        return says ? why : null;
    }

    public void Burns(int group, float much)
    {
        bool weighs = weights == null && Box != null;
        if (weighs) weights = Box.Weights();
        else if (Mathf.Abs(groups[group] - much) < 0.02f && much > 0f == groups[group] > 0f) return;
        groups[group] = much;
        if (weights != null) groups[LaidSum.Everybodys] = DarkBox.Together(weights, groups);
        Changed++;
    }

    public float Away(Vector3 eye)
    {
        if (Box == null || owns != null && !owns(eye)) return float.MaxValue;
        Vector3 p = into(eye) - Box.low, off = new(Mathf.Max(Mathf.Max(-p.x, p.x - Box.size.x), 0f), Mathf.Max(Mathf.Max(-p.y, p.y - Box.size.y), 0f), Mathf.Max(Mathf.Max(-p.z, p.z - Box.size.z), 0f));
        return off.magnitude;
    }
}

public sealed class DarkNow
{
    public float outside = 1f;
    public bool here;
    public int shadowed = -1;
    public Vector4 torch;
}

public static class DarkPlaces
{
    public const string Flag = "-dark-places", HollowFlag = CitySwitches.Hollow, WaysFlag = CitySwitches.HollowWays;
    public const float Within = 25f, KeptWithin = 30f, HandShare = 0.5f;

    public static readonly bool On = CommandLine.Has(Flag) || CommandLine.Has(HollowFlag) || CommandLine.Has(WaysFlag);

    static readonly List<DarkPlace> places = new();
    static readonly List<HandLamps.Lamp> hands = new();

    public static readonly DarkNow Now = new();

    public static IReadOnlyList<DarkPlace> All => places;

    public static DarkPlace Give(object key, Func<DarkBox> lay, Func<Vector3, Vector3> into, SunBeam beam = null)
    {
        if (!On) return null;
        Take(key);
        var place = new DarkPlace { key = key, into = into, beam = beam, lay = lay, laying = LowWork.OutOfSight(lay) };
        Array.Fill(place.groups, 1f);
        places.Add(place);
        return place;
    }

    public static void Take(object key) => places.RemoveAll(p => Equals(p.key, key));

    public static DarkPlace Nearest(Vector3 eye, DarkPlace was)
    {
        DarkPlace best = null;
        float near = Within;
        foreach (var p in places)
        {
            float away = p.Away(eye);
            if (away >= (p == was ? KeptWithin : Within) || best != null && away >= near) continue;
            (best, near) = (p, away);
        }
        return best;
    }

    public static void InHand(int who, Vector3 at, float reach, Vector3 colour)
    {
        if (On) hands.Add(new HandLamps.Lamp { who = who, at = at, reach = reach, colour = colour });
    }

    public static List<HandLamps.Lamp> TakeHands(List<HandLamps.Lamp> into)
    {
        into.Clear();
        into.AddRange(hands);
        hands.Clear();
        return into;
    }
}
