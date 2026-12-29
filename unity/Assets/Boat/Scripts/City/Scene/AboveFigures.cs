using System.Collections.Generic;
using UnityEngine;

// The people of a city's second level (#1794, AboveFolk) as figures drawn with its others (CityPeople): each at its own height on the boards, of a size, a skin and a cloth of its own by its number alone, so that every player sees the same person; only those within reach of the eye, the nearest a crowd of its own that takes no place from the street's.
public sealed class AboveFigures
{
    public const int First = 1000000, Salt = 1861;

    readonly AboveFolk folk;
    readonly List<AbovePerson> now = new();

    AboveFigures(CityAbove above) => folk = new AboveFolk(above);

    public static AboveFigures Of(CityPlan plan) => plan?.above == null ? null : new AboveFigures(plan.above);

    public void Into(List<CityFigure> figures, Vector3 eye, float reach, float hour, double seconds)
    {
        now.Clear();
        folk.At(hour, seconds, now);
        foreach (var p in now)
        {
            if ((p.at - eye).sqrMagnitude > reach * reach) continue;
            float u = Seeded.Unit(Salt, p.who, 20);
            figures.Add(new CityFigure
            {
                who = First + p.who, at = new Vector2(p.at.x, p.at.z), up = p.at.y, heading = p.heading, pace = p.pace, tall = Mathf.Lerp(1.55f, 1.84f, u), broad = Mathf.Lerp(0.94f, 1.08f, Seeded.Unit(Salt, p.who, 22)), phase = u,
                pose = p.pace <= 0f ? CityPose.Standing : p.carries ? CityPose.Carrying : CityPose.Walking, age = CityAge.Grown, thing = !p.carries ? null : hour is < 6f or > 18.5f ? "lamp" : "basket", skin = Seeded.Unit(Salt, p.who, 23) < 0.5f ? 0 : 1, cloth = (int)(Seeded.Unit(Salt, p.who, 21) * 64f),
            });
        }
    }
}
