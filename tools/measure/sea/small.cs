// The small waves' check (in Play mode): reads each square back from the graphics card and prints its
// slopes' variance (all three should come to about 1, shared by the octaves each holds), the heights'
// spread, and whether the slopes are the heights' own (the slope along x against the height's change
// from texel to texel: 1 is exact). A wrong FFT shows here before it shows in a picture.
//   unity command eval --result-only --timeout 120 -- "$(cat ../tools/measure/sea/small.cs)"
var small = UnityEngine.Object.FindFirstObjectByType<SmallWaves>();
if (small == null || small.Square(0) == null) return "no small waves (Play mode?)";
var sb = new System.Text.StringBuilder();
double all = 0.0;
for (int i = 0; i < 3; i++)
{
    var rt = small.Square(i);
    var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGBAHalf, false, true);
    var was = UnityEngine.RenderTexture.active;
    UnityEngine.RenderTexture.active = rt;
    tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0);
    UnityEngine.RenderTexture.active = was;
    var px = tex.GetPixels();
    int n = rt.width;
    double slopes = 0.0, heights = 0.0, squeeze = 0.0, both = 0.0, mine = 0.0, theirs = 0.0;
    float step = SmallWaves.Sizes[i] / n;
    for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            var c = px[y * n + x];
            slopes += c.r * c.r + c.g * c.g;
            heights += c.b * c.b;
            squeeze += c.a * c.a;
            float d = (px[y * n + (x + 1) % n].b - px[y * n + (x + n - 1) % n].b) / (2f * step);
            both += d * c.r; mine += c.r * c.r; theirs += d * d;
        }
    slopes /= n * n; heights /= n * n; squeeze /= n * n;
    all += slopes;
    var (low, high) = SmallWaves.Band(i);
    sb.Append($"square {i} ({SmallWaves.Sizes[i]} m, waves {2 * System.Math.PI / high:0.000} to {2 * System.Math.PI / low:0.00} m): slope variance {slopes:0.000}, height rms {System.Math.Sqrt(heights) * 1000:0.0} mm, squeeze rms {System.Math.Sqrt(squeeze):0.00}, slope against height {both / System.Math.Sqrt(mine * theirs):0.000}\n");
    UnityEngine.Object.Destroy(tex);
}
sb.Append($"all: slope variance {all:0.000} (should be about 1)");
return sb.ToString();
