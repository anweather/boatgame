using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps' people at one of its hours brought alive (#149): where its day puts them (CapTown.Folk) gathered into company (CapCompany), those on the move walking their ways as the town's own do (CapStroll), each handed to TownAlive with a bare word for what they do.
public static class CapsAlive
{
    public const float Every = 0.35f;

    public static VillageLife Of(CapHour hour, IReadOnlyList<PersonRow> rows, IReadOnlyDictionary<string, PersonFrame> frames, float seconds, int seed = 1)
    {
        var settlement = TestGroundVillages.Plan(CapLanding.Key);
        var folk = CapCompany.Gathered(new CapTown(CapLanding.Plan, settlement).Folk(hour, settlement), CapLanding.Plan);
        return TownAlive.Of(seed, Figures(folk, seconds), rows, frames);
    }

    public static List<TownFigure> Figures(IEnumerable<CapFolk> folk, float seconds) => folk.Select(f =>
    {
        var stroll = CapStroll.Of(f, CapLanding.Plan);
        var figure = new TownFigure
        {
            at = f.at, turn = f.turn, child = f.child, seat = f.at.y - CapLanding.HeightAt(f.at.x, f.at.z),
            doing = f.pose switch { CapPose.Walk => stroll == null ? TownDoing.Stand : TownDoing.Go, CapPose.Carry => TownDoing.Carry, CapPose.Sit => TownDoing.Sit, CapPose.Work => TownDoing.Work, CapPose.Play => TownDoing.Play, _ => TownDoing.Stand },
        };
        if (stroll == null) return figure;
        figure.pace = stroll.pace;
        figure.way = Enumerable.Range(0, Mathf.CeilToInt(seconds / Every) + 1).Select(k => stroll.At(k * Every).at).ToArray();
        return figure;
    }).ToList();
}
