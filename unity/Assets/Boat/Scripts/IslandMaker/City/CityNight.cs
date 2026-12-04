// A great city's night as it is drawn (C111; the study docs/design/studies/city-kind/, round 5): its look (NightLook, the colours of its night data, CityNights) and its hours, which are its people's day's (CityDay.lit, lightsOut, joined by the catalog, CityKinds.NightOf): its windows and lamps lit from litFrom to litUntil (Dark, LampsLit, LitBy coming on over a given time), its far homes going dark between outEarliest and outLatest (OutAfterDark, hours after dark). Handed to the windows (CityWindows), the lamps and the skyline; a city laid with no day handed is CityNights.Unlit, never dark.
using UnityEngine;

public sealed class CityNight
{
    public readonly NightLook look;
    public readonly float litFrom, litUntil, outEarliest, outLatest;

    public CityNight(NightLook look, float litFrom, float litUntil, float outEarliest, float outLatest)
    {
        this.look = look;
        this.litFrom = litFrom;
        this.litUntil = litUntil;
        this.outEarliest = outEarliest;
        this.outLatest = outLatest;
    }

    public float Since(float hour) => Mathf.Repeat(hour - litFrom, 24f);

    public float Long => Mathf.Repeat(litUntil - litFrom, 24f);

    public bool Dark(float hour) => Since(hour) < Long;

    public bool LampsLit(float hour) => litFrom > litUntil ? hour > litFrom || hour < litUntil : hour > litFrom && hour < litUntil;

    public float LitBy(float hour, float over)
    {
        float into = Mathf.Min(Mathf.Repeat(hour - litFrom, 24f), Mathf.Repeat(litUntil - hour, 24f));
        bool lit = Mathf.Repeat(hour - litFrom, 24f) < Mathf.Repeat(litUntil - litFrom, 24f);
        return lit ? Mathf.Clamp01(into / over) : 0f;
    }

    public float OutAfterDark(float u) => Mathf.Repeat(Mathf.Lerp(outEarliest, outLatest, u) - litFrom, 24f);
}
