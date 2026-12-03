// The foam's check (in Play mode): how much of the sea round the view is foam now, as the share of
// the square that is thick (over 0.6), thin (over 0.15) and its mean. Whitecaps cover about 1% of a
// real sea in a fresh breeze, 5% in a gale and a fifth or more in a storm (with their fading patches).
//   unity command eval --result-only --timeout 120 -- "$(cat ../tools/measure/sea/foam.cs)"
var foam = SeaFoam.Instance;
if (foam == null || foam.Texture == null) return "no foam (Play mode?)";
var rt = foam.Texture;
var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGHalf, false, true);
var was = UnityEngine.RenderTexture.active;
UnityEngine.RenderTexture.active = rt;
tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0);
UnityEngine.RenderTexture.active = was;
var px = tex.GetPixelData<ushort>(0);
double mean = 0.0; int thick = 0, thin = 0, texels = px.Length / 2;
for (int i = 0; i < px.Length; i += 2)
{
    float v = UnityEngine.Mathf.HalfToFloat(px[i]);
    mean += v;
    if (v > 0.6f) thick++;
    if (v > 0.15f) thin++;
}
UnityEngine.Object.Destroy(tex);
var w = SeaInScene.Handed.InScene.weather;
return $"wind {w.windStrength:0.0} ({w.WindSpeed:0} m/s), sea {SeaInScene.Handed.InScene.Waves.SignificantHeight:0.0} m, folds under {foam.FoldAt(w.windStrength):0.00}: thick {100.0 * thick / texels:0.0}%, thin or more {100.0 * thin / texels:0.0}%, mean {mean / texels:0.000}";
