// The trial's shark that comes up (E1322): its depth from the seed and the clock alone, at the surface for a stretch of each lurk while its prey is shallow and on every run in to a strike, down at its home's depth otherwise; and its home moved beside the bait it hunts, since today's never has any in reach.
using System.Collections.Generic;
using UnityEngine;

public static class FinTrial
{
    public const float Axis = 0.45f, Shallow = 3.5f, StretchFrom = 0.35f, StretchTo = 0.65f, Beside = 25f;

    public static Shoal MovedBeside(Shoal shark, Shoal prey, Vector2 centre)
    {
        var way = (new Vector2(prey.home.x, prey.home.z) - centre).normalized;
        return new Shoal { seed = shark.seed, kind = shark.kind, home = new Vector3(prey.home.x + way.x * Beside, shark.home.y, prey.home.z + way.y * Beside), range = shark.range, bed = shark.bed, every = shark.every, strikeFor = shark.strikeFor };
    }

    public static bool Up(Shoal shark, Shoal prey, List<Shoal> near, double clock)
    {
        if (shark.Striking(clock, near, out float through, out _)) return through < 0.5f;
        double part = (clock + Seeded.Shoal(shark.seed, 9) * shark.every) % shark.every / shark.every;
        return part > StretchFrom && part < StretchTo && -prey.Middle(clock).y < Shallow;
    }
}
