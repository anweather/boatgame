// Experiment #1130's let-go hulls with one part of the hull's water taken away at a time, in the scripted run's swell under a level 2 wind sea with the sea's drift on, to name the part that makes a free hull run down the waves.
using UnityEngine;

public static partial class Program
{
    static void AblatePart()
    {
        var parts = new (string name, System.Action<CoreBoat> change)[]
        {
            ("as is", null),
            ("no breaking crests", b => b.sea.strength = -1f),
            ("no slamming", b => { b.water.slamMost = 0f; foreach (var l in b.lashed) l.water.slamMost = 0f; }),
            ("no eddies", b => { b.water.eddy = 0f; foreach (var l in b.lashed) l.water.eddy = 0f; }),
            ("suction as pressure", b => { Same(b.water); foreach (var l in b.lashed) Same(l.water); }),
            ("no wave-making drag", b => { b.water.waveDragAtHullSpeed = 0f; foreach (var l in b.lashed) l.water.waveDragAtHullSpeed = 0f; }),
            ("half the time step", null),
            ("yaw held", b => b.body.freezeYaw = true),
        };
        Say("## Let go, one part taken away");
        Say("");
        Say("The scripted run's swell under a level 2 wind sea the same way, the drift on, bow down the waves, 5 minutes: m a minute down the waves and along her mean keel.");
        Say("");
        Say("| boat | part | down-wave | along keel |");
        Say("|---|---|---|---|");
        var seas = Seas();
        int[] boats = { 0, 1, 3 };
        var got = new (float down, float keel)[boats.Length * parts.Length];
        System.Threading.Tasks.Parallel.For(0, got.Length, j =>
        {
            int boat = boats[j / parts.Length];
            var (name, change) = parts[j % parts.Length];
            var r = name == "half the time step" ? LetHalf(boat, seas[1]) : Let(boat, seas[1], true, 0f, 300f, change);
            got[j] = (r.down, r.keel);
        });
        for (int j = 0; j < got.Length; j++) Say(string.Format(Inv, "| {0} | {1} | {2:0.0} | {3:0.0} |", QuickRun.SeaBoats[boats[j / parts.Length]], parts[j % parts.Length].name, got[j].down, got[j].keel));
        Say("");
    }

    static void Same(HullWater w)
    {
        w.suctionLinear = w.pressureLinear;
        w.suctionQuadratic = w.pressureQuadratic;
        w.suctionFalloff = w.pressureFalloff;
    }

    static (float down, float across, float keel) LetHalf(int boat, SeaCase c)
    {
        var sea = SeaOf(c, true);
        var way = Way(sea.waves);
        var b = Afloat(boat, sea, way, 0f);
        float dt = Dt * 0.5f;
        for (int s = 0; s < Mathf.RoundToInt(20f / dt); s++) b.Tick(dt);
        var from = b.body.position;
        Vector3 keel = Vector3.zero;
        for (int s = 0; s < Mathf.RoundToInt(300f / dt); s++)
        {
            b.Tick(dt);
            keel += Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
        }
        var went = b.body.position - from;
        return (Vector3.Dot(went, new Vector3(way.x, 0f, way.y)) / 5f, 0f, Vector3.Dot(went, keel.normalized) / 5f);
    }
}
