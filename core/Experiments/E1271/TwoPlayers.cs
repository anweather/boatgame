// Do two players see the same birds? One alarm flown on three machines at once from the same seed and clock: a steady 60 frames a second, an uneven 30 to 144, and a 60 whose view came near only 3 s into the stoop; how far the same bird, the flock's middle and its heading are from the first machine's.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class TwoPlayers
{
    public const int Stoops = 16;
    public const float From = 4.5f, To = 16f, Late = 3f;

    public static void Say(Action<string> say)
    {
        var roost = Roost.Of(Program.Terns(), 40);
        say($"the same alarm on two machines, 40 birds, {Stoops} stoops, {From} to {To} s into each; plan is where the birds should be, the rest where their bodies are");
        foreach (var (name, make) in Table.Ways(false))
        {
            if (name == "one way round") continue;
            say($"{name}: {Against(roost, make, true)}; {Against(roost, make, false)}");
        }
    }

    static string Against(Colony c, Func<Colony, Roost> make, bool uneven)
    {
        float bird = 0f, middle = 0f, way = 0f, plan = 0f, worst = 0f;
        int looks = 0;
        for (int q = 0; q < Stoops; q++)
        {
            double stoop = Program.Stoop(c, 100 + q);
            var a = make(c);
            var b = make(c);
            a.catches = b.catches = false;
            float at = uneven ? -1f : Late, frame = 0f;
            int n = 0;
            for (int k = 0; k <= (int)((To + 1f) / Program.Dt); k++)
            {
                float s = k * Program.Dt - 1f;
                a.Step(stoop + s, Program.Dt);
                while (at <= s + 1e-4f)
                {
                    b.Step(stoop + at, uneven ? frame : Program.Dt);
                    frame = Mathf.Lerp(1f / 144f, 1f / 30f, Seeded.Unit(q, n++, 1271));
                    at += uneven ? frame : Program.Dt;
                }
                if (s < From || k % 30 != 0) continue;
                b.Share(stoop + s);
                b.Plan(stoop + s);
                var am = Vector3.zero;
                var bm = Vector3.zero;
                var aw = Vector3.zero;
                var bw = Vector3.zero;
                float each = 0f, planned = 0f;
                for (int i = 0; i < c.count; i++)
                {
                    each += (a.at[i] - b.at[i]).magnitude / c.count;
                    planned = Mathf.Max(planned, (a.plan[i].at - b.plan[i].at).magnitude);
                    am += a.at[i] / c.count;
                    bm += b.at[i] / c.count;
                    aw += a.going[i];
                    bw += b.going[i];
                }
                bird += each;
                worst = Mathf.Max(worst, each);
                plan = Mathf.Max(plan, planned);
                middle += (am - bm).magnitude;
                way += Vector3.Angle(aw, bw);
                looks++;
            }
        }
        return $"{(uneven ? "uneven frames" : "come near at 3 s")}: a bird {bird / looks:0.0} m from itself (at worst {worst:0.0}), the flock's middle {middle / looks:0.0} m, its heading {way / looks:0} degrees, the plan {plan:0.00} m";
    }
}
