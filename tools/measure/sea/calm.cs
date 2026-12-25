// The calm sea's check (B65, in Play mode): the calm where the view is, how glassy the water is there and upwind, the small waves' significant height (4 times the rms of their heights, read back from SmallWaves' squares, at the steepness the sea's shader gives them here), the foam round the view (as tools/measure/sea/foam.cs), the swell's significant height and the whole sea's.
//   unity command eval --result-only --timeout 120 -- "$(cat ../tools/measure/sea/calm.cs)"
var sea = SeaInScene.Handed.InScene;
var small = UnityEngine.Object.FindFirstObjectByType<SmallWaves>();
var foam = SeaFoam.Instance;
var sky = SkyInScene.Handed.InScene;
if (sea == null || small == null || small.Square(0) == null || foam == null || foam.Texture == null || sky == null) return "no sea (Play mode?)";
var inv = System.Globalization.CultureInfo.InvariantCulture;
double heights = 0.0;
for (int i = 0; i < 3; i++)
{
    var rt = small.Square(i);
    var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGBAHalf, false, true);
    var was = UnityEngine.RenderTexture.active;
    UnityEngine.RenderTexture.active = rt;
    tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0);
    UnityEngine.RenderTexture.active = was;
    var px = tex.GetPixels();
    double h = 0.0;
    foreach (var c in px) h += c.b * c.b;
    heights += h / px.Length;
    UnityEngine.Object.Destroy(tex);
}
var eye = UnityEngine.Camera.main.transform.position;
float glass = CalmWater.GlassHere;
float ripple = sea.material != null && sea.material.HasProperty("_Ripple") ? sea.material.GetFloat("_Ripple") : 1f;
float wind = sea.weather.WindSpeed * sea.Gust(eye);
float whole = ripple * ripple * CalmWater.SlopeVariance(wind, 0f, glass);
double smallHs = 4.0 * System.Math.Sqrt(heights) * System.Math.Sqrt(0.85 * whole);
var ft = foam.Texture;
var ftex = new UnityEngine.Texture2D(ft.width, ft.height, UnityEngine.TextureFormat.RGHalf, false, true);
var fwas = UnityEngine.RenderTexture.active;
UnityEngine.RenderTexture.active = ft;
ftex.ReadPixels(new UnityEngine.Rect(0, 0, ft.width, ft.height), 0, 0);
UnityEngine.RenderTexture.active = fwas;
var fpx = ftex.GetPixelData<ushort>(0);
int thin = 0;
for (int i = 0; i < fpx.Length; i += 2) if (UnityEngine.Mathf.HalfToFloat(fpx[i]) > 0.15f) thin++;
UnityEngine.Object.Destroy(ftex);
var w = sea.Waves;
double swell = 0.0;
int swells = sea.weather.swellHeight > 0.01f ? 3 : 0;
for (int i = 0; i < swells; i++) swell += w.waves[i].a * w.waves[i].a;
double swellHs = 4.0 * System.Math.Sqrt(swell / 2.0);
return string.Format(inv, "{0:0.0} s: calm {1:0.000}, glass {2:0.000} (500 m upwind {3:0.000}, 1000 m {4:0.000}), the waves' wind {5:0.00} m/s, small waves {6:0.0} mm, foam {7:0.00}%, swell {8:0.000} m, sea {9:0.000} m",
    GameClock.World, sky.CalmHere, glass, CalmWater.GlassAhead(500f), CalmWater.GlassAhead(1000f), sea.weather.WindSpeed, smallHs * 1000.0, 200.0 * thin / fpx.Length, swellHs, w.SignificantHeight);
