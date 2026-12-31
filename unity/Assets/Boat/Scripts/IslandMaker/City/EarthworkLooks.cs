using UnityEngine;

// What a city's retaining walls and the cuts in its hill are made of (#1783): each kit names its own (KitCity.earthwork), a kit that names none has Plain; and how a stretch of them has worn (EarthworkWear), the paving's two dials: its age, and how it is kept.
public sealed class EarthworkLooks
{
    public readonly string stone, old, mossed, band, foot, coping, joint, rock, rockOld, rockGrey, mark, nodule, turf;

    public string boarded, face, step, tread, nose, post, roped;
    public bool onEarth, living;

    public EarthworkLooks OnEarth() => new(stone, old, mossed, band, foot, coping, joint, rock, rockOld, rockGrey, mark, nodule, CityLooks.LipTurf) { boarded = boarded, face = face, step = step, tread = tread, nose = nose, post = post, roped = roped, living = living, onEarth = true };

    public EarthworkLooks Living(string cut) => cut == null ? this : new(stone, old, mossed, band, foot, coping, joint, rock, rockOld, rockGrey, mark, nodule, turf) { boarded = boarded, face = cut, step = step ?? stone, tread = tread, nose = nose, post = post, roped = roped, living = true, onEarth = onEarth };

    public EarthworkLooks(string stone, string old, string mossed, string band, string foot, string coping, string joint, string rock, string rockOld, string rockGrey, string mark, string nodule, string turf)
    {
        (this.stone, this.old, this.mossed, this.band, this.foot, this.coping, this.joint) = (stone, old, mossed, band, foot, coping, joint);
        (this.rock, this.rockOld, this.rockGrey, this.mark, this.nodule, this.turf) = (rock, rockOld, rockGrey, mark, nodule, turf);
    }

    public static readonly EarthworkLooks Plain = new(CityLooks.CliffWorn, CityLooks.CliffBare, CityLooks.Mossed, null, CityLooks.CliffBare, CityLooks.CliffWorn, CityLooks.CliffDeep, CityLooks.CliffWorn, CityLooks.CliffBare, CityLooks.CliffDeep, CityLooks.CliffDeep, null, CityLooks.CliffTurf);
}

public readonly struct EarthworkWear
{
    public readonly float age, upkeep;

    public EarthworkWear(float age, float upkeep) => (this.age, this.upkeep) = (Mathf.Clamp01(age), Mathf.Clamp01(upkeep));

    public const float ForsakenUnder = 0.2f;

    public float Green => age * (1f - upkeep);
    public bool Forsaken => upkeep < ForsakenUnder;
}
