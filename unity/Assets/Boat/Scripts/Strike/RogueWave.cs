using System;

// A rogue wave cast (X23; the user, 2026-11-30: "a charm for a big wave ... like a rogue wave"): its focus is where the caster aimed, or the rules' reach along the line to it; its group (WaveGroup.Rogue) rises on an arc beyond the focus on the side away from the caster and runs in to peak there, then out past it toward the caster's side. Nothing is resolved against the world but whether the focus is on the sea (the host's, every peer working it out alike): the wave is sums of the cast alone, so every peer that has the cast has the same wave.
public static class RogueWave
{
    public static (double x, double z, bool isShort) Focus(MeteorCast cast, StrikeRules rules)
    {
        double dx = cast.AimX - cast.FromX, dz = cast.AimZ - cast.FromZ;
        double far = Math.Sqrt(dx * dx + dz * dz);
        if (far <= rules.RogueReach) return (cast.AimX, cast.AimZ, false);
        return (cast.FromX + dx * rules.RogueReach / far, cast.FromZ + dz * rules.RogueReach / far, true);
    }

    public static WaveGroup Of(MeteorCast cast, StrikeRules rules, int ticksPerSecond)
    {
        var (x, z, _) = Focus(cast, rules);
        var focusing = new WaveGroup.Focusing(x - cast.FromX, z - cast.FromZ, rules.RogueSectorDegrees, rules.RogueTaperDegrees, rules.RogueFocusRadius, rules.RogueRiseSeconds, rules.RogueBreaksOver, rules.RogueFrontShare, rules.RogueBendRadius, rules.RogueWaistWidth);
        return WaveGroup.Rogue(x, z, cast.Tick, ticksPerSecond, rules.RogueHeight, rules.RogueLength, rules.RogueStartRadius, rules.RogueRingLengths, rules.RogueFadeSeconds, rules.RogueEndsBelow, focusing);
    }
}
