using System.Collections.Generic;
using UnityEngine;

// One night's track (K45): the line the unicorn walked, out of the trees, down to the water, along its edge and away over the high ground, and its prints, laid at a walk one after another from the moment it set out.
public sealed class HoofTrack
{
    public const float Aside = 0.13f, HindBehind = 0.16f, HeadingOver = 0.8f;

    public long night;
    public double begins, layFrom, ends;
    public Trail trail;
    public float drinksAt, leavesWaterAt, climbsTo;
    public bool passesTheDraw;
    public readonly List<HoofPrint> prints = new();

    public Vector2 WalkerAt(double world, float pace) => trail.At((float)(world - begins) * pace);

    public void Lay(LegendGround ground, LegendSettings settings)
    {
        for (int k = 0; k * settings.stride <= trail.length; k++)
        {
            float s = k * settings.stride;
            var way = trail.Heading(s, HeadingOver);
            var right = new Vector2(way.y, -way.x);
            bool left = k % 2 == 0;
            for (int f = 1; f >= 0; f--)
            {
                var at = trail.At(s) + right * (left ? -Aside : Aside) - way * (f == 1 ? 0f : HindBehind);
                if (!Treads(ground, at)) continue;
                prints.Add(new HoofPrint { at = at, forward = way, height = ground.height(at), left = left, fore = f == 1, made = begins + s / settings.trackPace + (f == 1 ? 0.0 : settings.stride / settings.trackPace * 0.5) });
            }
        }
        layFrom = begins + trail.length / settings.trackPace;
        ends = begins + trail.length / settings.trackPace + settings.glowSeconds;
    }

    public static bool Treads(LegendGround ground, Vector2 at) => ground.height(at) >= LegendGround.LowestFoot * 0.5f && !ground.fresh(at) && !ground.InASolid(at);
}
