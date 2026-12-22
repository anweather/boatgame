// Experiment #1130's hulls: each boat held in place (free to heave, roll and pitch, never to move along or turn) with each kind of the water's push on her summed down the waves over whole periods, and each let go with no sail, oars or wind for five minutes.
using UnityEngine;

public static partial class Program
{
    const float Dt = CoreBody.PhysicsStep;
    static readonly string[] Kinds = { "buoyancy", "skin", "pressure", "suction", "eddies", "slamming", "wave-making" };

    public static CoreBoat Afloat(int boat, OpenSea sea, Vector2 way, float off)
    {
        float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg + off;
        sea.waves.Advance(0.0);
        var b = QuickRun.SeaBoat(boat, sea, yaw);
        b.wind = Vector3.zero;
        b.step.Sail.set = 0f;
        return b;
    }

    static float[] HeldMeans(int boat, SeaCase c, bool drifts, bool breaks, float off, float seconds, out float total, out float mass)
    {
        var sea = SeaOf(c, drifts);
        if (!breaks) sea.strength = -1f;
        var way = Way(sea.waves);
        var b = Afloat(boat, sea, way, off);
        b.body.freezeYaw = true;
        var at = b.body.position;
        var means = new double[Kinds.Length];
        double sum = 0;
        int n = 0;
        int settle = Mathf.RoundToInt(20f / Dt), steps = Mathf.RoundToInt(seconds / Dt);
        var w3 = new Vector3(way.x, 0f, way.y);
        for (int s = 0; s < settle + steps; s++)
        {
            b.Tick(Dt);
            b.body.position.x = at.x;
            b.body.position.z = at.z;
            b.body.velocity.x = 0f;
            b.body.velocity.z = 0f;
            if (s < settle) continue;
            for (int k = 0; k < Kinds.Length; k++)
            {
                float f = Vector3.Dot(b.water.ForceByKind[k], w3);
                foreach (var l in b.lashed) f += Vector3.Dot(l.water.ForceByKind[k], w3);
                means[k] += f;
                sum += f;
            }
            n++;
        }
        var r = new float[Kinds.Length];
        for (int k = 0; k < r.Length; k++) r[k] = (float)(means[k] / n);
        total = (float)(sum / n);
        mass = b.body.mass;
        return r;
    }

    const float Held = 300f;

    static (int boat, int sea, float off, bool drifts)[] Jobs()
    {
        var r = new System.Collections.Generic.List<(int, int, float, bool)>();
        foreach (int boat in new[] { 0, 1, 2, 3 })
            foreach (int si in new[] { 0, 1 })
                foreach (float off in new[] { 0f, 90f })
                    foreach (bool drifts in new[] { false, true })
                        r.Add((boat, si, off, drifts));
        return r.ToArray();
    }

    static void HeldPart()
    {
        Say("## Each hull held in place");
        Say("");
        Say("Held from moving along or turning, free to heave, roll and pitch, 5 minutes after 20 s settling; the mean push of each kind down the waves' way, N (+ down-wave). Breaking crests on where the sea has wind.");
        Say("");
        Say("| boat | sea | heading off the waves | drift | " + string.Join(" | ", Kinds) + " | all | all per tonne |");
        Say("|---|---|---|---|" + string.Concat(System.Linq.Enumerable.Repeat("---|", Kinds.Length + 2)));
        var seas = Seas();
        var jobs = Jobs();
        var got = new (float[] m, float all, float mass)[jobs.Length];
        System.Threading.Tasks.Parallel.For(0, jobs.Length, j =>
        {
            var (boat, si, off, drifts) = jobs[j];
            var m = HeldMeans(boat, seas[si], drifts, true, off, Held, out float all, out float mass);
            got[j] = (m, all, mass);
        });
        for (int j = 0; j < jobs.Length; j++)
                    {
                        var (boat, si, off, drifts) = jobs[j];
                        var (m, all, mass) = got[j];
                        Say(string.Format(Inv, "| {0} | {1} | {2:0} | {3} | {4} | {5:0} | {6:0.0} |", QuickRun.SeaBoats[boat], si == 0 ? "swell" : "swell + level 2", off, drifts ? "on" : "off",
                            string.Join(" | ", System.Array.ConvertAll(m, v => v.ToString("0", Inv))), all, all / mass * 1000f));
                    }
        Say("");
        Say("Without the breaking crests' surge (the level 2 sea):");
        Say("");
        Say("| boat | heading | drift | all, N | all per tonne |");
        Say("|---|---|---|---|---|");
        var plain = System.Array.FindAll(jobs, x => x.sea == 1);
        var gotPlain = new (float all, float mass)[plain.Length];
        System.Threading.Tasks.Parallel.For(0, plain.Length, j =>
        {
            HeldMeans(plain[j].boat, seas[1], plain[j].drifts, false, plain[j].off, Held, out float all, out float mass);
            gotPlain[j] = (all, mass);
        });
        for (int j = 0; j < plain.Length; j++)
                {
                    var (boat, _, off, drifts) = plain[j];
                    var (all, mass) = gotPlain[j];
                    Say(string.Format(Inv, "| {0} | {1:0} | {2} | {3:0} | {4:0.0} |", QuickRun.SeaBoats[boat], off, drifts ? "on" : "off", all, all / mass * 1000f));
                }
        Say("");
    }

    static (float down, float across, float keel) Let(int boat, SeaCase c, bool drifts, float off, float seconds, System.Action<CoreBoat> change = null)
    {
        var sea = SeaOf(c, drifts);
        var way = Way(sea.waves);
        var b = Afloat(boat, sea, way, off);
        change?.Invoke(b);
        for (int s = 0; s < Mathf.RoundToInt(20f / Dt); s++) b.Tick(Dt);
        var from = b.body.position;
        Vector3 keel = Vector3.zero;
        int steps = Mathf.RoundToInt(seconds / Dt);
        for (int s = 0; s < steps; s++)
        {
            b.Tick(Dt);
            keel += Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
        }
        var went = b.body.position - from;
        var w3 = new Vector3(way.x, 0f, way.y);
        var side = new Vector3(-way.y, 0f, way.x);
        float perMin = 60f / seconds;
        return (Vector3.Dot(went, w3) * perMin, Vector3.Dot(went, side) * perMin, Vector3.Dot(went, keel.normalized) * perMin);
    }

    static void FreePart()
    {
        Say("## Each hull let go with no drive");
        Say("");
        Say("No sail, oars or wind, free in every way, 5 minutes after 20 s settling: m a minute down the waves' way, across it, and along her mean keel; then the speck's drift for the same sea (m a minute) beside it.");
        Say("");
        Say("| boat | sea | heading off the waves | drift | down-wave | across | along keel | speck |");
        Say("|---|---|---|---|---|---|---|---|");
        var seas = Seas();
        var jobs = Jobs();
        var got = new (float, float, float)[jobs.Length];
        System.Threading.Tasks.Parallel.For(0, jobs.Length, j => got[j] = Let(jobs[j].boat, seas[jobs[j].sea], jobs[j].drifts, jobs[j].off, 300f));
        var specks = new float[2, 2];
        for (int si = 0; si < 2; si++)
            for (int d = 0; d < 2; d++)
            {
                var sea = SeaOf(seas[si], d == 1);
                specks[si, d] = SpeckDrift(sea.waves, Way(sea.waves)) * 60f;
            }
        for (int j = 0; j < jobs.Length; j++)
                    {
                        var (boat, si, off, drifts) = jobs[j];
                        var (down, across, keel) = got[j];
                        Say(string.Format(Inv, "| {0} | {1} | {2:0} | {3} | {4:0.0} | {5:0.0} | {6:0.0} | {7:0.0} |", QuickRun.SeaBoats[boat], si == 0 ? "swell" : "swell + level 2", off, drifts ? "on" : "off", down, across, keel,
                            specks[si, drifts ? 1 : 0]));
                    }
        Say("");
    }
}
