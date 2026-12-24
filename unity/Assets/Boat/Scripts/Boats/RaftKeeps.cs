using System.Collections.Generic;
using UnityEngine;

// What everything put on the raft must leave free (#1656), read from the raft's own sums and nothing of its own: the places of her handles, the oars' looms through a stroke, the tiller from side to side, both sheets and her sail at every trim, who rows and who steers, the logs' bay, and the helm's sight ahead.
public static class RaftKeeps
{
    public readonly struct Line
    {
        public readonly string what;
        public readonly Vector3 a, b;
        public readonly float round;

        public Line(string what, Vector3 a, Vector3 b, float round)
        {
            this.what = what;
            this.a = a;
            this.b = b;
            this.round = round;
        }

        public float Off(Vector3 p)
        {
            var along = b - a;
            float t = along.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(p - a, along) / along.sqrMagnitude) : 0f;
            return (a + along * t - p).magnitude - round;
        }
    }

    public const float MastWidth = 0.08f, SailFoot = 0.4f, YardRound = 0.06f, OarSweep = 22f, OarLift = 0.2f, HelmEye = 1f, HandRoom = 0.07f;
    public static readonly float Tall = Mathf.Sqrt(BoatDesign.Raft.sailArea), Wide = BoatDesign.Raft.sailArea / Mathf.Sqrt(BoatDesign.Raft.sailArea);
    public static readonly float[] Booms = { -88f, -80f, -70f, -60f, -53f, 53f, 60f, 70f, 80f, 88f };

    public static BoatDesign Design => BoatDesign.Raft;

    public static RaftParts.Raft Hull => new(Design.length, Design.beam, Design.depth);

    public static Vector3 HelmsEye(float side = 1f) => new(side * 0.36f, HelmEye, -1.42f);

    public static readonly Vector3 RowersEye = new(0f, HelmEye, -0.4f);

    public static List<(string what, Vector3 at)> Handles()
    {
        float half = Design.length * 0.5f, beam = Design.beam * 0.5f, size = Mathf.Clamp(Design.length / 6f, 0.7f, 1.6f);
        return new()
        {
            ("the peg", new Vector3(-0.55f, 0.12f, -half + 0.5f * size)),
            ("the sheet's cleat", new Vector3(beam * 0.5f, 0.02f, -half + 1f)),
            ("the halyard", new Vector3(0.12f, 0.75f, Design.mastForward)),
            ("the anchor's line", new Vector3(0f, 0.35f, Design.AnchorPostForward)),
            ("the painter", new Vector3(-0.4f, 0.03f, Design.AnchorPostForward - 0.17f)),
            ("the horn", new Vector3(-beam * 0.35f, 0.04f, 0.5f)),
            ("the bailer", new Vector3(0.75f, 0.1f, 1.35f)),
            ("the spare spar", new Vector3(beam * 0.35f, 0.045f, -0.2f)),
            ("the rowing place", new Vector3(0f, 0.15f, 0f)),
        };
    }

    public static Vector3[] Sail(float boom, float fill, bool aback = false)
    {
        var points = new Vector3[SailShape.Points];
        float way = boom < 0f ? -1f : 1f, clear = way * (MastWidth * 0.5f + YardRound + SailShape.ClothGap);
        SailShape.Shape(points, true, (aback ? -way : way) * fill, 0f, 0f, 0f, new SailShape.Hang().Even(Wide, Tall, SailFoot, clear, 0f, SailShape.ClothGap * 0.5f + YardRound * 0.5f), aback, 0f);
        var turn = SailTurn(boom);
        for (int i = 0; i < points.Length; i++) points[i] = turn * points[i] + new Vector3(0f, 0f, Design.mastForward);
        return points;
    }

    public static Quaternion SailTurn(float boom) => Quaternion.Euler(0f, -SailShape.Braced(boom, true), 0f);

    public static (Vector3 port, Vector3 starboard) Clews(Vector3[] sail)
    {
        Vector3 a = sail[0], b = sail[SailShape.Across];
        return a.x < b.x ? (a, b) : (b, a);
    }

    public static Vector3 Cleat(int side) => new(side * 0.6f, 0.02f, -1f);

    public static List<Line> Lines()
    {
        var list = new List<Line>();
        foreach (var (what, at) in Handles()) list.Add(new Line(what, at, at, HandRoom));
        float beam = Design.beam * 0.5f;
        var spar = new Vector3(beam * 0.35f, 0.045f, -0.2f);
        list.Add(new Line("the spare spar", spar - Vector3.forward * 1.2f, spar + Vector3.forward * 1.2f, 0.045f));
        foreach (int side in new[] { -1, 1 })
            for (float sweep = -OarSweep; sweep <= OarSweep; sweep += OarSweep * 0.5f)
                foreach (float lift in new[] { 0f, OarLift })
                {
                    var pivot = RaftParts.OarPivot(Hull, side, beam);
                    var along = Quaternion.Euler(0f, sweep, 0f) * (RaftParts.OarAlong(side) + Vector3.up * lift).normalized;
                    list.Add(new Line(side < 0 ? "the port oar" : "the starboard oar", pivot - along * 0.56f, pivot + along * 2.7f, 0.04f));
                }
        for (float a = -Rudder.Most; a <= Rudder.Most; a += 7f)
        {
            var pivot = RaftParts.SteerPivot(Hull);
            var fore = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            list.Add(new Line("the tiller", pivot + Vector3.up * 0.05f, pivot + fore * 0.9f + Vector3.up * 0.05f, HandRoom));
        }
        foreach (float boom in Booms)
        {
            var (port, starboard) = Clews(Sail(boom, 0.8f));
            list.Add(new Line("the port sheet", Cleat(-1), port, 0.01f));
            list.Add(new Line("the starboard sheet", Cleat(1), starboard, 0.01f));
        }
        list.Add(new Line("the mast", new Vector3(0f, 0f, Design.mastForward), new Vector3(0f, SailFoot + Tall + 0.4f, Design.mastForward), MastWidth * 0.5f));
        return list;
    }

    public static readonly RaftRoom Rower = new(new Vector3(-0.42f, 0.06f, -0.8f), new Vector3(0.42f, 1.15f, 0.3f));
    public static readonly RaftRoom Helmsman = new(new Vector3(-0.62f, 0.2f, -1.75f), new Vector3(0.62f, 1.12f, -1.1f));
    public static readonly RaftRoom WayAft = new(new Vector3(-0.48f, 0.42f, -1.7f), new Vector3(0.48f, 1.12f, 1.15f));

    public static RaftRoom LogsBay
    {
        get
        {
            var bay = Stowage.Of(Design)[0];
            return new RaftRoom(new Vector3(-bay.Room.x * 0.5f, 0.06f, bay.At.z - bay.Room.z * 0.5f), new Vector3(bay.Room.x * 0.5f, bay.Room.y, bay.At.z + bay.Room.z * 0.5f));
        }
    }
}
