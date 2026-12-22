// Experiment #1130's hulls towed through still water at a steady speed along the keel: the water's drag on each and the body's own damping, to set beside the mean push the waves give a hull held in place.
using UnityEngine;

public static partial class Program
{
    static void TowedPart()
    {
        Say("## Towed through still water");
        Say("");
        Say("Each hull held at a steady speed along her keel on flat water for 30 s: the water's mean drag along the keel and the body's own damping (mass times linearDamping times speed), N.");
        Say("");
        Say("| boat | speed m/s | water's drag | damping | together |");
        Say("|---|---|---|---|---|");
        foreach (int boat in new[] { 0, 1, 2, 3 })
            foreach (float v in new[] { 0.25f, 0.5f, 1f })
            {
                var sea = new OpenSea(new SeaWaves());
                var b = QuickRun.SeaBoat(boat, sea, 0f);
                b.wind = Vector3.zero;
                b.step.Sail.set = 0f;
                b.body.freezeYaw = true;
                double sum = 0;
                int n = 0;
                for (int s = 0; s < Mathf.RoundToInt(30f / Dt); s++)
                {
                    var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
                    b.body.velocity = new Vector3(fwd.x * v, b.body.velocity.y, fwd.z * v);
                    b.Tick(Dt);
                    if (s < Mathf.RoundToInt(10f / Dt)) continue;
                    var f = b.water.Force + b.water.ForceByKind[(int)HullWater.Kind.WaveDrag];
                    foreach (var l in b.lashed) f += l.water.Force + l.water.ForceByKind[(int)HullWater.Kind.WaveDrag];
                    sum += -Vector3.Dot(f, fwd);
                    n++;
                }
                float drag = (float)(sum / n), damping = b.body.mass * b.body.linearDamping * v;
                Say(string.Format(Inv, "| {0} | {1:0.00} | {2:0} | {3:0} | {4:0} |", QuickRun.SeaBoats[boat], v, drag, damping, drag + damping));
            }
        Say("");
    }
}
