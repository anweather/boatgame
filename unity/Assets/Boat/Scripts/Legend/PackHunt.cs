using System.Collections.Generic;
using UnityEngine;

// The hunt as the machine that masters the place runs it (K44, D19): of the crew ashore the nearest the pack may go for is its prey until it is lost or knocked down; the hunt is stepped in even steps of its own, whatever the frames, and what the others need to draw it is told a few times a second and at every turn it takes. Who masters it is the lowest number of those near, as the sea's domains have it, so the host when it is there; a new master goes on from the last telling.
public sealed class PackHunt : IRemembersTime
{
    public const float Step = 0.05f, NearIsland = 260f;

    public struct Mate
    {
        public int who;
        public SailorNear near;
    }

    readonly PackRush rush;
    readonly DinosaurIsle isle;
    double stepped = double.MinValue, told = double.MinValue;
    int prey = -1;

    public PackHunt(DinosaurIsle isle)
    {
        this.isle = isle;
        rush = new PackRush(isle.pack, isle.range.narrow, isle.range.settings);
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now) => stepped = told = double.MinValue;

    public PackDoing Doing => rush.Doing;

    public static int Master(IReadOnlyList<Mate> near)
    {
        int least = -1;
        foreach (var m in near)
            if (least < 0 || m.who < least) least = m.who;
        return least;
    }

    public void GoOn(in PackTold last, double world)
    {
        if (last.doing == PackDoing.Hunting || world - last.clock > 4.0) return;
        rush.From(last);
        prey = last.prey;
        stepped = world;
    }

    bool Barred(in SailorNear s) => s.torch || s.aboard || s.depth > isle.range.settings.deepWater || isle.pack.Camp(s.at);

    int Nearest(IReadOnlyList<Mate> mates)
    {
        int best = -1;
        float least = float.MaxValue;
        for (int k = 0; k < mates.Count; k++)
        {
            float d = rush.Nearest(mates[k].near.at);
            if (Barred(mates[k].near) || d >= least) continue;
            least = d;
            best = k;
        }
        return best;
    }

    public void Go(double world, float storm, IReadOnlyList<Mate> mates, List<PackTold> tell)
    {
        if (world - stepped > 1.0 || world < stepped) stepped = world - Step;
        while (stepped + Step <= world)
        {
            stepped += Step;
            int at = -1;
            if (rush.Doing == PackDoing.Hunting)
            {
                at = Nearest(mates);
                prey = at >= 0 ? mates[at].who : -1;
            }
            else
                for (int k = 0; k < mates.Count; k++)
                    if (mates[k].who == prey) at = k;
            var before = rush.Doing;
            var knock = rush.Step(stepped, Step, storm, at >= 0 ? mates[at].near : new SailorNear { aboard = true }, out int clicked);
            if (before == PackDoing.Hunting && rush.Doing == PackDoing.Hunting) continue;
            if (!knock.HasValue && clicked < 0 && rush.Doing == before && stepped - told < PackWatch.Every - 1e-6) continue;
            told = stepped;
            var t = PackTold.Of(rush, stepped, clicked, prey);
            if (knock.HasValue) t.knocks = knock.Value.raptor;
            tell.Add(t);
        }
    }
}
