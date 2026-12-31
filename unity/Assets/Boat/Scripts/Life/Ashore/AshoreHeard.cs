using System.Collections.Generic;
using UnityEngine;

// When the animals of an island are heard (what one hears; #246), from the same sums that move them, so on every machine at the same second: a frog calls in time with its own throat for as long as it sings, and stops as somebody comes near, so the bank falls silent round whoever walks there; a seal ashore breathes and now and then moans, and holds its breath once it is wary. Worked out where the animals are stepped, a worker's, and played by whoever draws them.
public static class AshoreHeard
{
    public const float Sings = 0.35f, WaryFrom = 0.3f, MostStep = 0.5f;
    public const float BreathEvery = 6.5f, MoanEvery = 31f;

    public static void Hear(AshoreLife life, Vector3 ear, double from, in AshoreNow now, List<HeardThing> heard)
    {
        if (from >= now.clock || now.clock - from > MostStep) return;
        for (int h = 0; h < life.herds.Count; h++)
        {
            var herd = life.herds[h];
            float reach = herd.kind == AshoreKind.Frog ? HeardHere.Of(HeardHere.Frog).far : herd.kind == AshoreKind.Seal ? HeardHere.Of(HeardHere.SealMoan).far : herd.kind == AshoreKind.SeaLion ? HeardHere.Of(HeardHere.SeaLionBark).far : 0f;
            if (reach <= 0f || (new Vector2(ear.x, ear.z) - herd.home).magnitude > reach + herd.round) continue;
            for (int k = 0; k < herd.count; k++)
                if (herd is FrogBank frogs) Frog(frogs, k, from, now, heard);
                else if (herd is SeaLionRocks lions) Lion(lions, k, from, now, heard);
                else Seal(herd, k, from, now, heard);
        }
    }

    static void Frog(FrogBank frogs, int k, double from, in AshoreNow now, List<HeardThing> heard)
    {
        if (!frogs.Calls(k, from, now, out long nth) || frogs.Voice(k, now, 0f) < Sings) return;
        float small = frogs.Small(k);
        int own = frogs.seed + k;
        heard.Add(new HeardThing { name = HeardHere.Frog, at = frogs.Place(k, now.clock, now, 0f), loud = 0.55f + 0.45f * Uneven.Of(own, nth, 1), pitch = Mathf.Lerp(0.82f, 1.24f, small) * (0.98f + 0.04f * Uneven.Of(own, nth, 2)) });
    }

    static void Lion(SeaLionRocks lions, int k, double from, in AshoreNow now, List<HeardThing> heard)
    {
        if (!lions.Barked(k, from, now, lions.Alert(k, now.clock)) || lions.Gone(k, now.clock) > 0.05f) return;
        heard.Add(new HeardThing { name = HeardHere.SeaLionBark, at = lions.Place(k, now.clock, now, 0f) + Vector3.up, loud = k == 0 ? 0.8f : 0.5f, pitch = k == 0 ? 1f : 1.35f + 0.05f * k });
    }

    static void Seal(AshoreHerd herd, int k, double from, in AshoreNow now, List<HeardThing> heard)
    {
        if (herd.Alert(k, now.clock) > WaryFrom || herd.Gone(k, now.clock) > 0.05f) return;
        int own = herd.seed + k;
        bool moans = Uneven.Between(own + 977, from, now.clock, MoanEvery, 0.9f, out long m), breathes = Uneven.Between(own, from, now.clock, BreathEvery, 0.6f, out long n);
        if (!moans && !breathes) return;
        var at = herd.Place(k, now.clock, now, 0f) + Vector3.up * 0.4f;
        if (breathes) heard.Add(new HeardThing { name = HeardHere.SealBreath, at = at, loud = 0.7f + 0.3f * Uneven.Of(own, n, 1), pitch = 0.9f + 0.2f * Uneven.Of(own, n, 2) });
        if (moans && herd.Voice(k, now, 0f) + Uneven.Of(own, m, 3) > 0.35f) heard.Add(new HeardThing { name = HeardHere.SealMoan, at = at, loud = 0.7f + 0.3f * Uneven.Of(own, m, 1), pitch = 0.88f + 0.24f * Uneven.Of(own, m, 2) });
    }
}
