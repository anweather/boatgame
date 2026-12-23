using System;
using UnityEngine;

// The eye under the water or at the line, for the sea bench (depth=<metres under the surface where the eye is, below nothing over it>): the eye's height by the sea there, and what Underwater.cs and Waterline.cs hand the shaders, their few sums that sit in scripts of Unity's said again.
public static class UnderWater
{
    const float LightFalls = 10f, SeeFor = 22f, GlowFalls = 2.5f, SceneAmbient = 0.259f;
    const float FineStep = 0.5f;
    static readonly Color Water = new(0.012f, 0.13f, 0.32f);
    static readonly Vector3 FallsByColour = new(0.45f, 1.2f, 3f);

    public sealed class Laid
    {
        public float eye, here, depth, sinceUp, clear, teal;
        public Vector2 at, slope, fromOrigin;
        public SeaWaves waves;
        public UnderwaterClear.Water water;
        public Func<Vector2, float> high;
        public SurfBed bed;

        public void Write(Action<string, float[]> global, Vector3 sun, float yaw, float pitch, float fov, float aspect)
        {
            UnderTeal.Strength = teal;
            global("_UnderTeal", new[] { teal });
            Old(global, sun);
            if (clear > 0f) Clear(global, sun, yaw, pitch, fov, aspect);
        }

        void Clear(Action<string, float[]> global, Vector3 sun, float yaw, float pitch, float fov, float aspect)
        {
            Vector3 forward = new(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch)), right = new(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
            var line = UnderwaterClear.Seen(water, forward, right, Vector3.Cross(forward, right), Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), aspect);
            var round = UnderwaterClear.Bed(off => bed.present ? -bed.At(new Unity.Mathematics.float2(at.x + off.x, at.y + off.y)).x : UnderwaterClear.OpenBed);
            global("_SeaUnder", new[] { (float)(line.side == UnderwaterClear.Over ? 0 : line.side == UnderwaterClear.Under ? 1 : 2) });
            global("_UnderClear", new[] { line.side == UnderwaterClear.Over ? 0f : clear, Mathf.Max(depth, 0f), UnderwaterClear.SunThrough(1f, sun.y), 0f });
            if (line.side == UnderwaterClear.Over && sinceUp < WaterlinePlan.DropsFor) global("_UnderClear", new[] { clear, 0f, UnderwaterClear.SunThrough(1f, sun.y), 0f });
            Color sky = UnderwaterClear.Level(Color.white, Color.black, sun.y, 1f, Mathf.Max(depth, 0f), round.x), sunlit = UnderwaterClear.Level(Color.black, Color.white, sun.y, 1f, Mathf.Max(depth, 0f), round.x);
            global("_BenchLevel", new[] { sky.r, sky.g, sky.b, sunlit.r, sunlit.g, sunlit.b });
            global("_BenchHaze", new[] { UnderwaterClear.Thickens, UnderwaterClear.Fades });
            global("_UnderBed", new[] { round.x, round.y, round.z, 0f });
            global("_UnderLine", new[] { water.here, water.slope.x, water.slope.y, UnderwaterClear.Lens });
            global("_UnderLineBend", new[] { water.bend.x, water.bend.y, water.bend.z, UnderwaterClear.BendWider });
            global("_UnderLineLook", new[] { WaterlinePlan.Drops(sinceUp), UnderwaterClear.Larger(line.overShare), sinceUp, aspect });
            global("_WaterlineLook", new[] { 0f, sinceUp, 1f, line.side == UnderwaterClear.Cut || line.side == UnderwaterClear.Over && sinceUp < WaterlinePlan.DropsFor ? 1f : 0f });
            Vector4[] ways = new Vector4[SeaWaves.MaxDrawn], phases = new Vector4[SeaWaves.MaxDrawn], seams = new Vector4[SeaWaves.MaxDrawn], surge = new Vector4[UnderSurge.Kept];
            SeaPublished.Waves(waves, ways, phases, seams);
            UnderSurge.Pick(ways, phases, waves.drawn, fromOrigin, round.x, surge);
            global("_UnderSurge", Array.ConvertAll(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }, i => (i % 4) switch { 0 => surge[i / 4].x, 1 => surge[i / 4].y, 2 => surge[i / 4].z, _ => surge[i / 4].w }));
        }

        void Old(Action<string, float[]> global, Vector3 sun)
        {
            bool under = depth > 0.05f;
            float day = Mathf.Clamp(SceneAmbient * 2.2f, 0.06f, 1f), down = Mathf.Max(depth, 0f);
            var water = UnderTeal.Tinted(Water);
            float Left(float byColour, int channel) => Mathf.Exp(-down / (LightFalls * UnderTeal.Falls(byColour, channel)));
            global("_SeaUnder", new[] { under ? 1f : 0f });
            global("_UnderColor", new[] { water.r * Left(FallsByColour.x, 0) * day, water.g * Left(FallsByColour.y, 1) * day, water.b * Left(FallsByColour.z, 2) * day, down });
            global("_UnderSun", new[] { sun.x, sun.y, sun.z, Mathf.Clamp01(sun.y * 3f) * Mathf.Exp(-down / (LightFalls * 1.6f)) });
            global("_UnderGlow", new[] { Mathf.Exp(-down / (LightFalls * GlowFalls)) });
            global("_BenchHaze", new[] { 1.2f / SeeFor });
            global("_Waterline", new[] { here, slope.x, slope.y, under ? 1f : 0f });
            global("_WaterlineLook", new[] { WaterlinePlan.Drops(sinceUp), sinceUp, 1f, WaterlinePlan.Shown(depth, sinceUp) ? 1f : 0f });
        }
    }

    public static Laid At(SeaWaves waves, Vector2 at, double ox, double oz, float depth, float sinceUp, float clear, float teal, SurfBed bed, (string name, float[] v)[] surfs)
    {
        float[] periods = surfs[0].v, phases = surfs[1].v;
        var surf = new SurfSea { hs = waves.SignificantHeight, periodA = periods[0], periodB = periods[1], blend = periods[2], phaseA = phases[0], phaseB = phases[1], on = true, toward = new Unity.Mathematics.float2(phases[2], phases[3]) };
        float High(Vector2 there)
        {
            float x = (float)(there.x - ox), z = (float)(there.y - oz);
            float open = waves.Sample(new Vector2(x, z)).height - (clear > 0f ? SeaPublished.Undrawn(waves, FineStep, x, z) : 0f);
            if (!bed.present) return open;
            var world = new Unity.Mathematics.float2(there.x, there.y);
            float high = Surf.Height0(surf.hs, 1f);
            return Surf.Lift(bed.At(world), world, Surf.Height0Here(bed, world, high, surf.toward), surf, open * Surf.OpenSeaHere(bed, world, 0f, high, surf.toward), 0f);
        }
        float here = High(at);
        return new Laid
        {
            at = at, here = here, depth = depth, eye = here - depth, sinceUp = sinceUp, clear = clear, teal = teal, waves = waves, bed = bed, high = High, fromOrigin = new Vector2((float)(at.x - ox), (float)(at.y - oz)),
            water = UnderwaterClear.Round(off => High(at + off), here - depth),
            slope = WaterlinePlan.Slope(here, High(at + Vector2.right * WaterlinePlan.Step), High(at + Vector2.up * WaterlinePlan.Step)),
        };
    }
}
