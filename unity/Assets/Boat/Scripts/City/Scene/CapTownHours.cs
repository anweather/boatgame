using UnityEngine;

// How the town in the caps' lights burn by the hour, the kit bench's own numbers (tools/measure/city/cap-walk.mjs): its lamps rise as the sun goes down, from about five in the afternoon to all alight half an hour after sunset, and sink again at dawn; and which of its people are out.
public readonly struct CapTownHours
{
    public readonly float lamps, fire, lamp, windows, small, bounce, dark;

    CapTownHours(float lamps, float fire, float lamp, float windows, float small, float bounce, float dark)
    {
        this.lamps = lamps;
        this.fire = fire;
        this.lamp = lamp;
        this.windows = windows;
        this.small = small;
        this.bounce = bounce;
        this.dark = dark;
    }

    static readonly (float hour, float[] burns)[] Evening =
    {
        (15.5f, new[] { 0.25f, 0.4f, 0.3f, 1f, 0.25f, 0.06f, 0f }),
        (16.5f, new[] { 0.4f, 0.5f, 0.5f, 0.9f, 0.3f, 0.05f, 0.1f }),
        (17.25f, new[] { 0.6f, 0.55f, 0.55f, 0.9f, 0.33f, 0.05f, 0.35f }),
        (17.9f, new[] { 1f, 0.7f, 0.7f, 0.8f, 0.36f, 0.045f, 0.65f }),
        (18.5f, new[] { 1.5f, 0.9f, 0.9f, 0.4f, 0.42f, 0.03f, 1f }),
        (19.5f, new[] { 1.5f, 0.9f, 0.9f, 0.1f, 0.42f, 0.025f, 1f }),
    };

    public static CapTownHours At(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        if (hour < 12f) hour = Mathf.Min(24f, 24f - hour);
        int i = 0;
        while (i < Evening.Length - 2 && Evening[i + 1].hour <= hour) i++;
        float t = Mathf.Clamp01((hour - Evening[i].hour) / (Evening[i + 1].hour - Evening[i].hour));
        float K(int k) => Mathf.Lerp(Evening[i].burns[k], Evening[i + 1].burns[k], t);
        return new CapTownHours(K(0), K(1), K(2), K(3), K(4), K(5), K(6));
    }

    public static CapHour FolkAt(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return hour >= 4f && hour < 8f ? CapHour.Dawn : hour >= 8f && hour < 15.5f ? CapHour.Noon : CapHour.Dusk;
    }
}
