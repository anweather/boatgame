using UnityEngine;

// How clear the evening is where the eye is (ClearEvening, -clear-evening), eased as the weather here is (Sky), and its compiled form turned on while the switch is given.
public sealed class ClearEveningShown
{
    public float Now { get; private set; }

    bool known;

    public void Follow(WeatherCells.Local here, float fog, bool eased, float share)
    {
        if (!ClearEvening.On) return;
        float wanted = ClearEvening.Shown(here, fog, true, ClearEvening.Held);
        Now = known && eased ? Mathf.Lerp(Now, wanted, share) : wanted;
        known = true;
    }

    public void Set(string looks, float afterglow)
    {
        bool shows = ClearEvening.Drawn(looks, afterglow);
        if (shows == Shader.IsKeywordEnabled(ClearEvening.Keyword)) return;
        if (shows) Shader.EnableKeyword(ClearEvening.Keyword);
        else Shader.DisableKeyword(ClearEvening.Keyword);
    }
}
