// Does a boat float on the water that's drawn (D3, D12)? In Play mode, for each wind level: 400
// points of the sea's mesh are moved exactly as the shader moves them (every drawn wave), and the CPU
// is asked for the water's height at each place they land (Sea.Sample, what boats float on). The two
// must agree.
//   unity command eval --timeout 300 -- "$(cat ../tools/measure/sea/float.cs)"
var sea = SeaInScene.Handed.InScene;
if (sea == null || !UnityEngine.Application.isPlaying) return "start Play mode first";
var r = new System.Text.StringBuilder();
if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = false;
sea.past = null;
var surface = sea.transform.Find("Sea surface");
if (surface == null) return "no sea surface";
var keep = sea.weather;
double t = GameClock.Now;
GameClock.AskSource("float.cs", GameClock.Rank.Measurer, () => t);
foreach (float strength in new[] { 1f, 2f, 3f, 4f })
{
    var weather = keep;
    weather.windStrength = strength;
    sea.weather = weather;
    // A long step of the clock, so the sea set by hand is taken at once.
    t += 5.0;
    var w = sea.Waves;
    float worst = 0f, sumSq = 0f;
    int n = 0;
    for (int j = 0; j < 20; j++)
        for (int i = 0; i < 20; i++, n++)
        {
            // A point of the mesh at rest (from the mesh's place), and where the drawn waves put it.
            var x0 = new UnityEngine.Vector2(i * 2.3f - 23f, j * 1.9f - 19f);
            float ox = 0f, oz = 0f, height = 0f;
            for (int k = 0; k < w.drawn; k++)
            {
                var wave = w.waves[k];
                float f = wave.k * (wave.dir.x * x0.x + wave.dir.y * x0.y) - w.phase[k];
                float c = UnityEngine.Mathf.Cos(f), s = UnityEngine.Mathf.Sin(f);
                ox += wave.q * wave.a * wave.dir.x * c;
                oz += wave.q * wave.a * wave.dir.y * c;
                height += wave.a * s;
            }
            var at = new UnityEngine.Vector3(surface.position.x + x0.x + ox, 0f, surface.position.z + x0.y + oz);
            float off = UnityEngine.Mathf.Abs(sea.HeightAt(at) - sea.level - height);
            worst = UnityEngine.Mathf.Max(worst, off);
            sumSq += off * off;
        }
    r.Append($"strength {strength:0}: sea {w.SignificantHeight:0.00} m, floated on {w.count} of {w.drawn} waves; off by {UnityEngine.Mathf.Sqrt(sumSq / n) * 100f:0.0} cm as a rule, {worst * 100f:0.0} cm at worst\n");
}
sea.weather = keep;
GameClock.GiveUpSource("float.cs");
return r.ToString();
