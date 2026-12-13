using System.Collections.Generic;
using UnityEngine;

// The log raft's look as building-kit parts (C175, the user: "the steering post and rowing oars on the raft are floating"), in her own frame (+z forward, +x to starboard, her logs' crowns at y = 0): her logs of a few lengths, the middle ones longest and their bows drawn in, each cross beam lashed to every log it lies on, the chocks and thole pins her oars and steering oar work between, the mast's partner and collar, and the oars, steering oar and tiller in their own pivots' frames, every part touching what holds it. ShipMesh draws them; RaftPartsTests hold that nothing hangs in the air.
public static class RaftParts
{
    public const float Lash = 0.025f, LashBand = 0.08f, LogBand = 0.06f;
    public const float ChockHigh = 0.085f, PinThick = 0.04f, PinHigh = 0.28f, PinApart = 0.07f;
    public const float OarDrop = 18f, OarThick = 0.055f, OarInboard = 0.45f, OarBladeLong = 0.6f, OarBladeWide = 0.17f, OarBladeThick = 0.035f;
    public const float LoomThick = 0.07f, SteerBladeLong = 0.8f, SteerBladeHigh = 0.42f, SteerBladeThick = 0.045f, TillerThick = 0.05f;

    public readonly struct Raft
    {
        public readonly float length, beam, depth;
        public readonly int logs;

        public Raft(float length, float beam, float depth)
        {
            this.length = length;
            this.beam = beam;
            this.depth = depth;
            logs = Mathf.Max(1, Mathf.RoundToInt(beam / Mathf.Max(depth, 0.1f)));
        }

        public float Log => beam / logs;

        public float LogX(int i) => -beam * 0.5f + Log * (i + 0.5f);

        public float LogThick(int i) => Log * (0.95f + 0.05f * Mathf.Sin(i * 1.7f + 0.4f));

        public float LogLong(int i)
        {
            float mid = (logs - 1) * 0.5f, t = mid > 0f ? Mathf.Abs(i - mid) / mid : 0f;
            return length * (1f - 0.07f * t * t - 0.015f * (1f + Mathf.Sin(i * 2.3f)));
        }

        public float LogMiddle(int i) => -length * 0.5f + Mathf.Min(0.02f * (1f + Mathf.Sin(i * 3.1f)), length - LogLong(i)) + LogLong(i) * 0.5f;

        public float Stern(int i) => LogMiddle(i) - LogLong(i) * 0.5f;

        public float BeamThick => logs > 1 ? Log * 0.5f : 0f;

        public float BeamY => Log * 0.12f;

        public float RestAt(float x, float round)
        {
            float best = float.NegativeInfinity;
            for (int i = 0; i < logs; i++)
            {
                float r = LogThick(i) * 0.5f, reach = r + round, dx = x - LogX(i);
                if (Mathf.Abs(dx) < reach) best = Mathf.Max(best, -r + Mathf.Sqrt(reach * reach - dx * dx) - round);
            }
            return best;
        }

        public float Top(float x, float half)
        {
            float best = float.NegativeInfinity;
            for (int i = 0; i < logs; i++)
            {
                float r = LogThick(i) * 0.5f, dx = Mathf.Max(0f, Mathf.Abs(x - LogX(i)) - half);
                if (dx < r) best = Mathf.Max(best, -r + Mathf.Sqrt(r * r - dx * dx));
            }
            return best;
        }
    }

    static ShipParts.Part P(ShipParts.Kind kind, KitLook look, ShipParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "the raft");

    static readonly Quaternion AlongX = Quaternion.Euler(0f, 90f, 0f), Upright = Quaternion.Euler(-90f, 0f, 0f);

    public static List<ShipParts.Part> Hull(Raft r)
    {
        var list = new List<ShipParts.Part>();
        for (int i = 0; i < r.logs; i++)
        {
            float d = r.LogThick(i);
            list.Add(P(ShipParts.Kind.Keel, KitLook.Log, ShipParts.Shape.Pointed, new Vector3(r.LogX(i), -d * 0.5f, r.LogMiddle(i)), new Vector3(d, d, r.LogLong(i)), Quaternion.identity));
        }
        if (r.logs < 2) return list;
        for (int b = 0; b < 2; b++)
        {
            float z = RaftCrossBeams.Middle(b, r.length), t = r.BeamThick;
            list.Add(P(ShipParts.Kind.Beam, KitLook.Log, ShipParts.Shape.Tapered, new Vector3(0f, r.BeamY, z), new Vector3(t, t, r.beam * 1.04f), AlongX));
            for (int i = 0; i < r.logs; i++)
            {
                float x = r.LogX(i), d = r.LogThick(i);
                list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, new Vector3(x, r.BeamY, z), new Vector3(t + 2f * Lash, t + 2f * Lash, LashBand), AlongX));
                foreach (float side in new[] { -1f, 1f })
                    list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, new Vector3(x, -d * 0.5f, z + side * (t * 0.5f + LogBand)), new Vector3(d + 2f * Lash, d + 2f * Lash, LogBand), Quaternion.identity));
            }
        }
        return list;
    }

    public static Vector3 OarPivot(Raft r, int side, float halfWidth) => new Vector3(side * halfWidth, 0.05f, 0f);

    public static List<ShipParts.Part> OarRest(Raft r, int side, float halfWidth)
    {
        var pivot = OarPivot(r, side, halfWidth);
        float inner = side * (r.beam * 0.5f - r.Log * 1.6f), outer = pivot.x + side * 0.08f;
        float top = pivot.y - OarThick * 0.5f, bottom = -0.06f;
        var list = new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Tread, KitLook.Log, ShipParts.Shape.Box, new Vector3((inner + outer) * 0.5f, (top + bottom) * 0.5f, 0f), new Vector3(Mathf.Abs(outer - inner), top - bottom, 0.16f), Quaternion.identity),
        };
        foreach (float z in new[] { -PinApart, PinApart })
            list.Add(P(ShipParts.Kind.Post, KitLook.Pole, ShipParts.Shape.Round, new Vector3(pivot.x, bottom + PinHigh * 0.5f, z), new Vector3(PinThick, PinThick, PinHigh), Upright));
        list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, new Vector3(pivot.x, pivot.y + OarThick * 0.5f + 0.06f, 0f), new Vector3(PinApart * 2f + PinThick + 2f * Lash, PinApart * 2f + PinThick + 2f * Lash, 0.03f), Upright));
        float chockX = (inner + outer) * 0.5f, chockWide = Mathf.Abs(outer - inner);
        foreach (float k in new[] { -0.32f, 0.32f })
            list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Band, new Vector3(chockX + k * chockWide, (top + bottom) * 0.5f, 0f), new Vector3(0.16f + 2f * Lash, top - bottom + 2f * Lash, 0.05f), AlongX));
        return list;
    }

    public static Vector3 OarAlong(int side) => new Vector3(side * Mathf.Cos(OarDrop * Mathf.Deg2Rad), -Mathf.Sin(OarDrop * Mathf.Deg2Rad), 0f);

    public static List<ShipParts.Part> Oar(int side, float outboard)
    {
        var along = OarAlong(side);
        var turn = Quaternion.LookRotation(along, Vector3.Cross(along, Vector3.forward) * side);
        float shaft = OarInboard + outboard - OarBladeLong * 0.6f;
        return new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Oar, KitLook.Pole, ShipParts.Shape.Tapered, along * (-OarInboard + shaft * 0.5f), new Vector3(OarThick, OarThick, shaft), turn),
            P(ShipParts.Kind.Blade, KitLook.FreshPlank, ShipParts.Shape.Box, along * (outboard - OarBladeLong * 0.5f), new Vector3(OarBladeWide, OarBladeThick, OarBladeLong), turn * Quaternion.Euler(0f, 0f, 90f)),
        };
    }

    public static Vector3 OarHandle(int side) => OarAlong(side) * -OarInboard * 0.8f;

    public static Vector3 SteerPivot(Raft r) => new Vector3(0f, 0.05f, -r.length * 0.5f + 0.05f);

    public static List<ShipParts.Part> SteerRest(Raft r)
    {
        var pivot = SteerPivot(r);
        float top = pivot.y - LoomThick * 0.5f, bottom = -0.06f;
        float aft = Mathf.Max(StartOfStern(r), pivot.z - 0.06f);
        var list = new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Tread, KitLook.Log, ShipParts.Shape.Box, new Vector3(0f, (top + bottom) * 0.5f, aft + 0.09f), new Vector3(r.Log * 2.4f, top - bottom, 0.18f), Quaternion.identity),
        };
        foreach (float x in new[] { -PinApart, PinApart })
            list.Add(P(ShipParts.Kind.Post, KitLook.Pole, ShipParts.Shape.Round, new Vector3(x, bottom + PinHigh * 0.5f, pivot.z), new Vector3(PinThick, PinThick, PinHigh), Upright));
        list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, new Vector3(0f, pivot.y + LoomThick * 0.5f + 0.06f, pivot.z), new Vector3(PinApart * 2f + PinThick + 2f * Lash, PinApart * 2f + PinThick + 2f * Lash, 0.03f), Upright));
        foreach (float k in new[] { -0.36f, 0.36f })
            list.Add(P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Band, new Vector3(k * r.Log * 2.4f, (top + bottom) * 0.5f, aft + 0.09f), new Vector3(0.18f + 2f * Lash, top - bottom + 2f * Lash, 0.05f), AlongX));
        return list;
    }

    static float StartOfStern(Raft r)
    {
        float most = float.NegativeInfinity;
        for (int i = 0; i < r.logs; i++)
            if (Mathf.Abs(r.LogX(i)) < r.Log * 1.2f) most = Mathf.Max(most, r.Stern(i));
        return most;
    }

    public static List<ShipParts.Part> SteeringOar(float loom, float slope)
    {
        var aft = Quaternion.Euler(slope, 180f, 0f);
        var along = aft * Vector3.forward;
        return new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Oar, KitLook.Pole, ShipParts.Shape.Tapered, along * ((loom - 0.25f) * 0.5f), new Vector3(LoomThick, LoomThick, loom + 0.25f), aft),
            P(ShipParts.Kind.Blade, KitLook.FreshPlank, ShipParts.Shape.Box, along * (loom - SteerBladeLong * 0.5f + 0.1f), new Vector3(SteerBladeThick, SteerBladeHigh, SteerBladeLong), aft),
            P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, along * (loom - SteerBladeLong + 0.18f), new Vector3(LoomThick + 2f * Lash, LoomThick + 2f * Lash, 0.06f), aft),
        };
    }

    public static List<ShipParts.Part> Tiller(float reach)
    {
        return new List<ShipParts.Part>
        {
            P(ShipParts.Kind.HandRail, KitLook.Pole, ShipParts.Shape.Tapered, new Vector3(0f, LoomThick * 0.5f + TillerThick * 0.5f - 0.01f, reach * 0.5f - 0.05f), new Vector3(TillerThick, TillerThick, reach + 0.1f), Quaternion.identity),
            P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Band, new Vector3(0f, LoomThick * 0.25f, 0.06f), new Vector3(Mathf.Max(LoomThick, TillerThick) + 2f * Lash, LoomThick + TillerThick + 2f * Lash, 0.05f), Quaternion.identity),
        };
    }

    public static List<ShipParts.Part> MastPartner(Raft r, float mastForward, float mastThick)
    {
        float high = 0.07f, wide = r.Log * 2.6f;
        return new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Tread, KitLook.Log, ShipParts.Shape.Box, new Vector3(0f, high * 0.5f - 0.04f, mastForward), new Vector3(wide, high, 0.3f), Quaternion.identity),
            P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Ring, new Vector3(0f, high - 0.04f + 0.04f, mastForward), new Vector3(mastThick + 2f * Lash, mastThick + 2f * Lash, 0.08f), Upright),
            P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Band, new Vector3(-wide * 0.36f, high * 0.5f - 0.04f, mastForward), new Vector3(0.3f + 2f * Lash, high + 2f * Lash, 0.05f), AlongX),
            P(ShipParts.Kind.Collar, KitLook.Rope, ShipParts.Shape.Band, new Vector3(wide * 0.36f, high * 0.5f - 0.04f, mastForward), new Vector3(0.3f + 2f * Lash, high + 2f * Lash, 0.05f), AlongX),
        };
    }

    public static List<ShipParts.Part> Seat(Vector3 at)
    {
        return new List<ShipParts.Part>
        {
            P(ShipParts.Kind.Board, KitLook.WornPlank, ShipParts.Shape.Box, at + new Vector3(0f, 0.035f, 0f), new Vector3(0.5f, 0.05f, 0.26f), Quaternion.identity),
            P(ShipParts.Kind.Tread, KitLook.Pole, ShipParts.Shape.Round, at + new Vector3(-0.17f, -0.005f, 0f), new Vector3(0.06f, 0.06f, 0.3f), Quaternion.identity),
            P(ShipParts.Kind.Tread, KitLook.Pole, ShipParts.Shape.Round, at + new Vector3(0.17f, -0.005f, 0f), new Vector3(0.06f, 0.06f, 0.3f), Quaternion.identity),
        };
    }
}
