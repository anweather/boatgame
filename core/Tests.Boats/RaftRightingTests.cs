// The log raft's righting lever (experiment #1329): held in still water at each heel from upright to upside down, at the height where the water carries her and her crew, the water's turning push about their joined weight's middle over that weight is her lever (GZ); with no crew, one or two kneeling on her middle, two on the high side, and wider rafts (3 and 3.5 m, the logs' mass added). Where it is greatest, where it vanishes, and whether she is as steady upside down.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class RaftRightingTests
{
    public struct Point
    {
        public float heel, lever;
    }

    static BoatDesign Wide(float beam)
    {
        var d = BoatDesign.Raft;
        d.mass *= beam / d.beam;
        d.beam = beam;
        return d;
    }

    public static List<Point> Curve(BoatDesign d, float[] crewAcross, float step = 5f)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero);
        float mass = boat.body.mass;
        var middle = boat.body.centerOfMass * mass;
        foreach (float x in crewAcross)
        {
            mass += BoatWeight.CrewMass;
            middle += BoatWeight.CrewAt(BoatWeight.OnDeck(d, new Vector3(x, 0f, 0f))) * BoatWeight.CrewMass;
        }
        middle /= mass;
        var curve = new List<Point>();
        for (float heel = 0f; heel <= 180f + 1e-3f; heel += step)
        {
            var turn = Quaternion.AngleAxis(-heel, Vector3.forward);
            float low = -4f, high = 4f;
            PlainBody probe = null;
            for (int i = 0; i < 60; i++)
            {
                float mid = (low + high) * 0.5f;
                probe = new PlainBody { mass = mass, position = new Vector3(0f, mid, 0f), rotation = turn, centre = middle };
                boat.water.Step(probe, boat.sea, true, CoreBody.PhysicsStep);
                if (probe.Force.y > mass * 9.81f) low = mid;
                else high = mid;
            }
            curve.Add(new Point { heel = heel, lever = boat.water.TorqueByKind[0].z / (mass * 9.81f) });
        }
        return curve;
    }

    public static string Say(string name, List<Point> c)
    {
        float most = 0f, mostAt = 0f, vanishes = float.NaN;
        for (int i = 0; i < c.Count; i++)
        {
            if (c[i].lever > most)
            {
                most = c[i].lever;
                mostAt = c[i].heel;
            }
            if (float.IsNaN(vanishes) && i > 0 && c[i - 1].lever > 0f && c[i].lever <= 0f) vanishes = Mathf.Lerp(c[i - 1].heel, c[i].heel, c[i - 1].lever / (c[i - 1].lever - c[i].lever));
        }
        var s = new StringBuilder();
        s.Append(string.Format(CultureInfo.InvariantCulture, "{0}: greatest {1:0.000} m at {2:0} deg, vanishes at {3:0} deg, at 170 deg {4:0.000} m |", name, most, mostAt, vanishes, c[^3].lever));
        foreach (var p in c) s.Append(string.Format(CultureInfo.InvariantCulture, " {0:0}:{1:0.000}", p.heel, p.lever));
        return s.ToString();
    }

    [Test]
    public void HerLeverFromUprightToUpsideDown()
    {
        float half = BoatDesign.Raft.beam * 0.5f - 0.2f;
        var runs = new (string name, BoatDesign d, float[] crew)[]
        {
            ("no crew", BoatDesign.Raft, new float[0]),
            ("one on her middle", BoatDesign.Raft, new[] { 0f }),
            ("two on her middle", BoatDesign.Raft, new[] { 0f, 0f }),
            ("two on the high side", BoatDesign.Raft, new[] { -half, -half }),
            ("3 m beam, two on her middle", Wide(3f), new[] { 0f, 0f }),
            ("3.5 m beam, two on her middle", Wide(3.5f), new[] { 0f, 0f }),
        };
        foreach (var r in runs)
        {
            var c = Curve(r.d, r.crew);
            TestContext.Out?.WriteLine(Say(r.name, c));
            Assert.Greater(c[2].lever, 0f, $"{r.name}: she comes back from 10 degrees");
            if (r.crew.Length == 0 || r.crew[0] == 0f) Assert.AreEqual(0f, c[0].lever, 0.01f, $"{r.name}: upright, no lever");
            Assert.Less(c[^3].lever, 0f, $"{r.name}: at 170 degrees she goes on over, steady upside down");
        }
    }
}
