// Seeing past the sail (B77), in Play mode aboard: this player's view drawn into a picture with the sail whole
// (SailSeeThrough.On false), see-through, and left out, and with the sail in its old material (URP's Lit). The way
// ahead seen through the sail: of the pixels the sail covers within the view's clear middle, how much of the
// difference the sail made is gone (1 - mean |seen-through - none| / mean |whole - none|), and the middle's
// contrast (the spread of its brightness over its mean) in each. Then from 10 m off and from another camera at the
// eye, how many pixels the see-through changes (none should). FOLDER is replaced by tools/measure/boats/sail.mjs.
var inv = System.Globalization.CultureInfo.InvariantCulture;
var cam = UnityEngine.Camera.main;
var me = Sailor.Mine;
if (cam == null || me == null || !me.Aboard) return "not aboard (Play mode?)";
var cloth = me.boat.transform.Find("Look/Rig/Boom/Sail");
if (cloth == null) return "no sail";
var sailRenderer = cloth.GetComponent<UnityEngine.MeshRenderer>();
string folder = @"FOLDER";
const int W = 1280, H = 720;
var rt = new UnityEngine.RenderTexture(W, H, 24, UnityEngine.RenderTextureFormat.ARGB32);
var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false);
System.Func<UnityEngine.Camera, UnityEngine.Color[]> draw = c =>
{
    var was = c.targetTexture;
    c.targetTexture = rt;
    c.Render();
    c.targetTexture = was;
    var active = UnityEngine.RenderTexture.active;
    UnityEngine.RenderTexture.active = rt;
    tex.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0);
    tex.Apply();
    UnityEngine.RenderTexture.active = active;
    return tex.GetPixels();
};
System.Action<UnityEngine.Color[], string> save = (px, name) =>
{
    if (folder.Length == 0) return;
    tex.SetPixels(px);
    tex.Apply();
    System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, name + ".jpg"), tex.EncodeToJPG(85));
};
System.Func<UnityEngine.Color, float> bright = c => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
System.Func<UnityEngine.Color, UnityEngine.Color, float> apart = (a, b) => (UnityEngine.Mathf.Abs(a.r - b.r) + UnityEngine.Mathf.Abs(a.g - b.g) + UnityEngine.Mathf.Abs(a.b - b.b)) / 3f;
System.Func<UnityEngine.Color[], UnityEngine.Color[], UnityEngine.Color[], UnityEngine.Color[], string> onSail = (a, b, again, gone) =>
{
    int sail = 0, n = 0, floor = 0;
    for (int i = 0; i < a.Length; i++)
    {
        if (apart(a[i], gone[i]) < 0.05f) continue;
        sail++;
        if (apart(a[i], b[i]) > 0.5f / 255f) n++;
        if (apart(a[i], again[i]) > 0.5f / 255f) floor++;
    }
    return string.Format(inv, "{0} of the sail's {1} pixels (drawing it twice whole: {2})", n, sail, floor);
};

bool on = SailSeeThrough.On;
SailSeeThrough.On = false;
var whole = draw(cam);
var wholeAgain = draw(cam);
SailSeeThrough.On = true;
var seen = draw(cam);
sailRenderer.enabled = false;
var none = draw(cam);
sailRenderer.enabled = true;
var mine = sailRenderer.sharedMaterial;
var old = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>("Assets/Boat/Materials/Sail cloth.mat");
SailSeeThrough.On = false;
sailRenderer.sharedMaterial = old;
var lit = draw(cam);
sailRenderer.sharedMaterial = mine;

double made = 0, left = 0; int covered = 0;
double[] sum = new double[3], sq = new double[3]; int middle = 0;
for (int y = 0; y < H; y++)
    for (int x = 0; x < W; x++)
    {
        float r = new UnityEngine.Vector2((x + 0.5f - W * 0.5f) / H, (y + 0.5f - H * 0.5f) / H).magnitude;
        if (r > SailSeeThrough.MiddleClear) continue;
        int i = y * W + x;
        var each = new[] { whole[i], seen[i], none[i] };
        for (int k = 0; k < 3; k++) { double l = bright(each[k]); sum[k] += l; sq[k] += l * l; }
        middle++;
        float d = apart(whole[i], none[i]);
        if (d < 0.05f) continue;
        covered++;
        made += d;
        left += apart(seen[i], none[i]);
    }
System.Func<int, double> contrast = k => { double m = sum[k] / middle; return System.Math.Sqrt(System.Math.Max(0.0, sq[k] / middle - m * m)) / System.Math.Max(m, 1e-6); };
double litApart = 0; foreach (var i in System.Linq.Enumerable.Range(0, whole.Length)) litApart += apart(whole[i], lit[i]);
save(whole, "1-before-sail-whole");
save(seen, "2-after-see-through");
save(none, "3-no-sail");

var eye = cam.transform.position;
var eyeTurn = cam.transform.rotation;
var toSail = sailRenderer.bounds.center - eye;
var away = new UnityEngine.Vector3(toSail.x, 0f, toSail.z).normalized;
var off = sailRenderer.bounds.center - away * 10f;
off.y = eye.y + 1f;
cam.transform.SetPositionAndRotation(off, UnityEngine.Quaternion.LookRotation(sailRenderer.bounds.center - off));
SailSeeThrough.On = false;
var farWhole = draw(cam);
var farAgain = draw(cam);
sailRenderer.enabled = false;
var farNone = draw(cam);
sailRenderer.enabled = true;
SailSeeThrough.On = true;
var farSeen = draw(cam);
cam.transform.SetPositionAndRotation(eye, eyeTurn);
save(farSeen, "4-ten-metres-off");

var other = new UnityEngine.GameObject("B77 other camera").AddComponent<UnityEngine.Camera>();
other.CopyFrom(cam);
other.tag = "Untagged";
other.transform.SetPositionAndRotation(eye, eyeTurn);
SailSeeThrough.On = false;
var otherWhole = draw(other);
var otherAgain = draw(other);
sailRenderer.enabled = false;
var otherNone = draw(other);
sailRenderer.enabled = true;
SailSeeThrough.On = true;
var otherSeen = draw(other);
UnityEngine.Object.Destroy(other.gameObject);
SailSeeThrough.On = on;
rt.Release();

return string.Format(inv,
    "sail {0:0.00} m from the eye; the middle (within {1:0.00} of the view's height of its centre): {2} pixels, {3} covered by the sail\n" +
    "the way ahead seen through the sail: {4:0.0}% (mean difference the sail makes {5:0.000}, left by the see-through {6:0.000})\n" +
    "the middle's contrast: sail whole {7:0.000}, see-through {8:0.000}, no sail {9:0.000}\n" +
    "the sail whole in the new shader vs the old Lit material: mean difference {10:0.00000} a pixel; {11}\n" +
    "10 m off, the see-through changes {12}\n" +
    "another camera at the eye, the see-through changes {13}",
    toSail.magnitude, SailSeeThrough.MiddleClear, middle, covered,
    covered > 0 ? 100.0 * (1.0 - left / made) : double.NaN, covered > 0 ? made / covered : 0.0, covered > 0 ? left / covered : 0.0,
    contrast(0), contrast(1), contrast(2),
    litApart / whole.Length, onSail(whole, lit, wholeAgain, none),
    onSail(farWhole, farSeen, farAgain, farNone),
    onSail(otherWhole, otherSeen, otherAgain, otherNone));
