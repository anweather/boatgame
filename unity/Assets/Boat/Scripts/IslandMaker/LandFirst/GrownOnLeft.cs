using System.Collections.Generic;
using UnityEngine;

// What grows on an island that had its life before its city, where the water's dirt stays too (#1807 with #1819): the GrownLand's own answer, and with it what WaterLeft says lies there, so the planting thins the flowers on gravel, thickens the grass on mud, sets thorns along a gravelly bed and leaves bare what a stream or the sea keeps bare.
public sealed class GrownOnLeft : ILivingGround
{
    public const float BedsideReach = 5f, BedsideBare = 0.4f;

    readonly GrownLand grown;
    readonly WaterLeft left;

    public GrownOnLeft(GrownLand grown, WaterLeft left) => (this.grown, this.left) = (grown, left);

    public List<LivingStood> Stood => grown.Stood;

    public bool Washed => true;

    public LivingHere At(Vector2 p)
    {
        var here = grown.At(p);
        var lies = left.At(p);
        (here.stony, here.muddy, here.bare) = (lies.Stony, lies.Muddy, left.Wet(p) > WaterLeft.InIt ? 1f : here.grows == Grows.Reed ? 0f : left.Bare(p));
        here.bedside = Bedside(p, here.bare);
        return here;
    }

    float Bedside(Vector2 p, float bare)
    {
        if (bare > BedsideBare) return 0f;
        float beside = 0f;
        for (int k = 0; k < 8; k++)
        {
            var q = p + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * BedsideReach;
            beside = Mathf.Max(beside, left.Bare(q) * PlantFields.Step(0.02f, 0.1f, left.At(q).Stony));
        }
        return beside;
    }
}
