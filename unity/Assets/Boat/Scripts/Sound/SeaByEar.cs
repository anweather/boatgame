using UnityEngine;

// The sea one lives on, by ear (-ears): what the boat, its sail and the sea feel in one moment, turned into the loops' loudness and the sounds that fall due, each at its place. Plain sums from the game's own water, wind and strain, the same in the game (SeaByEarSound) and in the core's renderer (core/SoundRender/SeaScenes); nothing by chance (D2).
public enum EarLoop { Breeze, Fresh, Gale, Storm, Coming, Ears, Rigging, Tops, Chuckle, Wash, Hiss, Below, Flutter }

public struct SeaFelt
{
    public Vector3 ear, wind, crestVelocity;
    public float gustAtEar, gustAtRig, gustFar, strength, hs, over, ahead, below, walled, lee, still, ashore, flying;
}

public struct EarVoice
{
    public float loud, pitch;
    public Vector3 at;
}

public sealed class SeaByEar
{
    public static readonly int LoopCount = System.Enum.GetValues(typeof(EarLoop)).Length;

    public const float Played = 0.7f, Loudest = 5f;
    public const float EarsLead = 1.5f, RigLead = 0.4f, TopsOff = 45f, WindOff = 5f;
    public const float ChuckleFrom = 0.25f, HissFrom = 2f, HissFull = 5.5f, ThroughPlanks = 0.28f, DullerThroughPlanks = 0.78f, FramesOnDeck = 0.3f;

    public readonly EarShots shots = new();
    public readonly EarVoice[] loops = new EarVoice[LoopCount];
    public readonly HullHeard hull = new();
    readonly TimbersHeard timbers = new();
    readonly SailHeard sail = new();
    readonly CrestsHeard crests = new();
    readonly float[] corners = new float[4];

    public static Vector3 GustAsked(Vector3 ear, Vector2 drift, float seconds) => new(ear.x - drift.x * seconds, ear.y, ear.z - drift.y * seconds);

    public static Vector3 FarGustAsked(Vector3 ear, Vector3 wind) => ear - wind.normalized * TopsOff;

    public void Step(BoatFelt b, SeaFelt s, CrestsHeard.BreakingAsked breakingMany, double now, float dt)
    {
        float outside = s.below * (1f - s.walled), open = 1f - outside, exposed = OpenSeaHeard.Exposed(s.over, s.hs);
        Sea(s, open);
        Wind(b, s, open, exposed);
        if (b.here) Boat(b, now, dt);
        else
        {
            hull.Forget();
            foreach (var loop in new[] { EarLoop.Chuckle, EarLoop.Wash, EarLoop.Hiss, EarLoop.Below, EarLoop.Flutter }) loops[(int)loop].loud = 0f;
        }
        loops[(int)EarLoop.Below].loud *= s.below * Mathf.Lerp(0.8f, 2.2f, Mathf.InverseLerp(1.5f, 5.5f, s.strength));
        foreach (var loop in new[] { EarLoop.Chuckle, EarLoop.Wash, EarLoop.Hiss, EarLoop.Flutter }) loops[(int)loop].loud *= Mathf.Lerp(1f, ThroughPlanks, s.below);
        crests.Step(s.ear, s.crestVelocity, s.hs, breakingMany, now, shots);
        shots.Take(now);
        for (int i = 0; i < shots.due.Count; i++)
        {
            var shot = shots.due[i];
            bool frame = shot.sound == EarSound.Frame;
            float planks = shot.sound == EarSound.Crest ? outside : s.below;
            shot.loud *= frame ? Mathf.Lerp(FramesOnDeck, 1f, s.below) : Mathf.Lerp(1f, ThroughPlanks, planks);
            if (!frame) shot.pitch *= Mathf.Lerp(1f, DullerThroughPlanks, planks);
            shots.due[i] = shot;
        }
    }

    void Set(EarLoop loop, float loud, float pitch, Vector3 at)
    {
        loops[(int)loop] = new EarVoice { loud = Mathf.Clamp(loud, 0f, Loudest), pitch = pitch, at = at };
    }

    void Sea(SeaFelt s, float open)
    {
        float heard = Mathf.Lerp(0.18f, 1f, open);
        for (int i = 0; i < OpenSeaHeard.Seas; i++) Set((EarLoop)i, OpenSeaHeard.Loud(i, s.strength, s.hs) * heard * s.ashore, 1f, s.ear);
        var from = s.crestVelocity.sqrMagnitude > 0.01f ? s.crestVelocity.normalized : Vector3.forward;
        Set(EarLoop.Coming, OpenSeaHeard.Coming(s.over, s.ahead, s.hs) * heard * s.ashore, 0.72f, s.ear - from * 14f);
    }

    void Wind(BoatFelt b, SeaFelt s, float open, float exposed)
    {
        float wind = s.wind.magnitude, near = wind * s.gustAtEar * exposed * s.lee, rig = wind * s.gustAtRig * exposed;
        var upwind = wind > 0.05f ? -s.wind.normalized : Vector3.forward;
        if (s.flying >= 0f)
        {
            Set(EarLoop.Ears, s.flying * open, 0.85f + s.flying, s.ear + upwind * WindOff);
            loops[(int)EarLoop.Tops].loud = loops[(int)EarLoop.Rigging].loud = 0f;
            return;
        }
        Set(EarLoop.Ears, OpenSeaHeard.InTheEars(near) * open * s.still, OpenSeaHeard.EarsPitch(near), s.ear + upwind * WindOff);
        Set(EarLoop.Tops, OpenSeaHeard.OverTheTops(wind * s.gustFar) * open * s.ashore, 0.9f + 0.12f * (s.gustFar - 1f), s.ear + upwind * 12f);
        var mast = b.here ? b.world.MultiplyPoint3x4(new Vector3(0f, 3.5f, b.mastForward)) : s.ear;
        Set(EarLoop.Rigging, b.here && b.rigged ? OpenSeaHeard.InTheRigging(rig) * Mathf.Lerp(0.35f, 1f, open) : 0f, OpenSeaHeard.RiggingPitch(rig), mast);
    }

    void Boat(BoatFelt b, double now, float dt)
    {
        hull.Step(b.depth, b.flow, b.places, b.placesNow, b.logs, now, dt, shots);
        for (int i = 0; i < 2; i++)
        {
            corners[i] = hull.Over(i);
            corners[i + 2] = hull.Over(i + 4);
        }
        float twist = hull.Climbing(0) - hull.Climbing(1) - hull.Climbing(4) + hull.Climbing(5) + hull.Climbing(2) - hull.Climbing(3);
        timbers.Step(new TimberLoads
        {
            roll = b.roll, pitch = b.pitch, twistRate = twist, mast = b.mastStrain, mastSign = b.mastSign,
            boom = b.boom, sheet = b.sheetLoad, rudder = b.rudder, sternFlow = b.flow[HullHeard.Stern].x, corners = corners, working = hull.Moving,
        }, b.world, b.length, b.beam, b.mastForward, b.logs, now, dt, shots);
        sail.Step(b.air, b.angle, b.set, b.rigged, b.world.MultiplyPoint3x4(new Vector3(0f, b.logs ? 2.2f : 9f, b.mastForward)), now, dt, shots);
        Set(EarLoop.Flutter, sail.Flutter, sail.FlutterPitch, b.world.MultiplyPoint3x4(new Vector3(0f, b.logs ? 2f : 8f, b.mastForward)));

        float ahead = Mathf.Abs(b.through.z), way = new Vector2(b.through.x, b.through.z).magnitude;
        var bow = b.world.MultiplyPoint3x4(b.places[b.through.z >= 0f ? HullHeard.Bow : HullHeard.Stern]);
        float dips = Mathf.Clamp01(1f + 0.8f * hull.Climbing(b.through.z >= 0f ? HullHeard.Bow : HullHeard.Stern));
        float chuckle = Mathf.Clamp01((ahead - ChuckleFrom) / 2.2f);
        Set(EarLoop.Chuckle, 0.34f * Mathf.Pow(chuckle, 0.8f) * dips, 0.85f + 0.12f * Mathf.Min(ahead, 4f), bow);
        float moving = Mathf.Clamp01(hull.Moving / 1.1f);
        Set(EarLoop.Wash, (b.logs ? 0.5f : 0.3f) * Mathf.Pow(moving, 1.1f) + 0.06f * Mathf.Clamp01(way), 0.9f + 0.2f * moving, b.world.MultiplyPoint3x4(new Vector3(0f, b.places[0].y, -0.1f * b.length)));
        float runs = Mathf.InverseLerp(HissFrom, HissFull, way);
        Set(EarLoop.Hiss, 0.5f * Mathf.Pow(runs, 1.2f) * Mathf.Clamp(dips, 0.5f, 1f), 0.92f + 0.2f * runs, b.world.MultiplyPoint3x4(new Vector3(0f, b.places[0].y, -0.45f * b.length)));
        Set(EarLoop.Below, 0.07f + 0.22f * moving + 0.14f * chuckle, 0.92f + 0.12f * moving, b.world.MultiplyPoint3x4(new Vector3(0f, -1.5f, 0f)));
    }
}

public static class SeaByEarGroups
{
    static readonly string[] loops = { "Sea", "Sea", "Sea", "Sea", "Sea", "Wind", "Wind", "Wind", "Hull", "Hull", "Hull", "Hull", "Sail" };
    static readonly string[] shots = { "Hull", "Hull", "Hull", "Hull", "Hull", "Creak", "Creak", "Creak", "Creak", "Creak", "Creak", "Creak", "Sail", "Sail", "Sea" };

    public static string Of(EarLoop loop) => loops[(int)loop];

    public static string Of(EarSound sound) => shots[(int)sound];
}
