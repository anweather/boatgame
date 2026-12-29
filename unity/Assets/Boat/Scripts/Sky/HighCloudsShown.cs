using UnityEngine;

// Hands the high cloud's kinds (HighClouds, -high-clouds) to the shaders: which stand here, eased as the weather here is (Sky), and their tile (CirrusSmoke), which the game carries ready made (Resources/Sky/Cirrus smoke.bytes): its sums took every core for seconds of each start.
public sealed class HighCloudsShown
{
    static readonly int SmokeId = Shader.PropertyToID("_CirrusSmoke"), FrontId = Shader.PropertyToID("_HighFront"), StormId = Shader.PropertyToID("_HighStorm"), SharesId = Shader.PropertyToID("_HighShares");
    const string Name = "Cirrus smoke";
    Texture2D smoke;
    HighClouds.Told wanted, now;
    bool known;

    public void Weather(int seed, Vector2 at, WeatherCells.Local here, WeatherCells.Systems systems, bool bySystems)
    {
        if (!HighClouds.On) return;
        wanted = HighClouds.Held != HighClouds.Kind.None ? HighClouds.Still(HighClouds.Held, seed, at) : bySystems ? HighClouds.At(seed, at, here, systems) : HighClouds.ByLook(seed, at, here);
    }

    public void Follow(bool eased, float seconds)
    {
        if (!HighClouds.On) return;
        now = known && eased ? now.Toward(wanted, seconds) : wanted;
        known = true;
        Shader.SetGlobalVector(FrontId, now.ForFront);
        Shader.SetGlobalVector(StormId, now.ForStorm(World.By));
        Shader.SetGlobalVector(SharesId, now.ForShares);
    }

    public void Set(string looks)
    {
        if (!HighClouds.On) return;
        if (smoke == null) Draw();
        bool shows = smoke != null && HighClouds.Drawn(looks);
        if (shows == Shader.IsKeywordEnabled(HighClouds.Keyword)) return;
        if (shows) Shader.EnableKeyword(HighClouds.Keyword);
        else Shader.DisableKeyword(HighClouds.Keyword);
    }

    void Draw()
    {
        if (Shader.GetGlobalTexture(SmokeId) is Texture2D before && before.name == Name) smoke = before;
        if (smoke != null) return;
        var kept = Resources.Load<TextAsset>(CirrusSmoke.Kept);
        smoke = new Texture2D(CirrusSmoke.Side, CirrusSmoke.Side, TextureFormat.RGBA32, true, true)
        {
            name = Name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        smoke.SetPixelData(kept.GetData<byte>(), 0);
        smoke.Apply(true, true);
        Resources.UnloadAsset(kept);
        Shader.SetGlobalTexture(SmokeId, smoke);
    }
}
