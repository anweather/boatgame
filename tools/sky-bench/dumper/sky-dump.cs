// The Editor's eval that dumps what the sky's shaders read from a running game (#1547), in Play mode at the view wanted: every global the compiled passes read (SKY_DUMP_NAMES, from tools/sky-bench/dumper/names.txt) as Shader.GetGlobal* gives it, every texture read back to raw floats with its mips, wrap and filter, and the main camera, written to SKY_DUMP_OUT as inputs.json beside the files, the format tools/sky-bench/bench.mjs draw --inputs reads.
var outDir = "SKY_DUMP_OUT";
var names = "SKY_DUMP_NAMES".Split(';');
System.IO.Directory.CreateDirectory(outDir);
var inv = System.Globalization.CultureInfo.InvariantCulture;
string F(float v) => float.IsFinite(v) ? v.ToString("R", inv) : "0";
var globals = new System.Collections.Generic.List<string>();
var textures = new System.Collections.Generic.List<string>();
var missing = new System.Collections.Generic.List<string>();
var cam = UnityEngine.Camera.main;
void Floats(string name, System.Collections.Generic.IEnumerable<float> v) => globals.Add("    \"" + name + "\": [" + string.Join(", ", System.Linq.Enumerable.Select(v, F)) + "]");
void Write(string name, int dims, int w, int h, int d, int mips, UnityEngine.TextureWrapMode wrap, UnityEngine.FilterMode filter, System.Collections.Generic.List<float> data)
{
    var file = name.TrimStart('_') + ".f32";
    var bytes = new byte[data.Count * 4];
    System.Buffer.BlockCopy(data.ToArray(), 0, bytes, 0, bytes.Length);
    System.IO.File.WriteAllBytes(System.IO.Path.Combine(outDir, file), bytes);
    textures.Add("    \"" + name + "\": { \"dims\": " + dims + ", \"width\": " + w + ", \"height\": " + h + ", \"depth\": " + d + ", \"mips\": " + mips + ", \"channels\": 4, \"wrap\": \"" + (wrap == UnityEngine.TextureWrapMode.Repeat ? "repeat" : "clamp") + "\", \"filter\": \"" + (filter == UnityEngine.FilterMode.Point ? "nearest" : "linear") + "\", \"file\": \"" + file + "\" }");
}
void Add(System.Collections.Generic.List<float> data, UnityEngine.Color[] px)
{
    foreach (var c in px) { data.Add(c.r); data.Add(c.g); data.Add(c.b); data.Add(c.a); }
}
foreach (var line in names)
{
    var part = line.Split(' ');
    if (part.Length < 3) continue;
    string kind = part[0], name = part[1], type = part[2];
    int count = part.Length > 3 ? int.Parse(part[3]) : 1;
    if (kind == "global")
    {
        if (name == "_WorldSpaceCameraPos" && cam != null) { var p = cam.transform.position; Floats(name, new[] { p.x, p.y, p.z }); continue; }
        if (type == "float") Floats(name, new[] { UnityEngine.Shader.GetGlobalFloat(name) });
        else if (type == "mat4") { var m = UnityEngine.Shader.GetGlobalMatrix(name); var v = new float[16]; for (int i = 0; i < 16; i++) v[i] = m[i % 4, i / 4]; Floats(name, v); }
        else if (count > 1)
        {
            var arr = UnityEngine.Shader.GetGlobalVectorArray(name);
            var v = new System.Collections.Generic.List<float>();
            if (arr != null) foreach (var x in arr) { v.Add(x.x); v.Add(x.y); v.Add(x.z); v.Add(x.w); }
            if (arr == null) missing.Add(name);
            Floats(name, v);
        }
        else
        {
            var x = UnityEngine.Shader.GetGlobalVector(name);
            Floats(name, type == "vec2" ? new[] { x.x, x.y } : type == "vec3" ? new[] { x.x, x.y, x.z } : new[] { x.x, x.y, x.z, x.w });
        }
    }
    else if (kind == "texture")
    {
        var t = UnityEngine.Shader.GetGlobalTexture(name);
        if (t == null) { missing.Add(name); continue; }
        var data = new System.Collections.Generic.List<float>();
        if (t is UnityEngine.Texture3D t3)
        {
            for (int m = 0; m < t3.mipmapCount; m++) Add(data, t3.GetPixels(m));
            Write(name, 3, t3.width, t3.height, t3.depth, t3.mipmapCount, t3.wrapMode, t3.filterMode, data);
        }
        else if (t is UnityEngine.Texture2D t2 && t2.isReadable)
        {
            for (int m = 0; m < t2.mipmapCount; m++) Add(data, t2.GetPixels(m));
            Write(name, 2, t2.width, t2.height, 1, t2.mipmapCount, t2.wrapMode, t2.filterMode, data);
        }
        else
        {
            var rt = UnityEngine.RenderTexture.GetTemporary(t.width, t.height, 0, UnityEngine.RenderTextureFormat.ARGBFloat, UnityEngine.RenderTextureReadWrite.Linear);
            UnityEngine.Graphics.Blit(t, rt);
            var was = UnityEngine.RenderTexture.active;
            UnityEngine.RenderTexture.active = rt;
            var read = new UnityEngine.Texture2D(t.width, t.height, UnityEngine.TextureFormat.RGBAFloat, false, true);
            read.ReadPixels(new UnityEngine.Rect(0, 0, t.width, t.height), 0, 0);
            UnityEngine.RenderTexture.active = was;
            UnityEngine.RenderTexture.ReleaseTemporary(rt);
            Add(data, read.GetPixels());
            UnityEngine.Object.DestroyImmediate(read);
            Write(name, 2, t.width, t.height, 1, 1, t.wrapMode, t.filterMode, data);
        }
    }
}
var made = cam == null ? "null" : "{ \"source\": \"dump\", \"x\": " + F(cam.transform.position.x) + ", \"y\": " + F(cam.transform.position.y) + ", \"z\": " + F(cam.transform.position.z)
    + ", \"forward\": [" + F(cam.transform.forward.x) + ", " + F(cam.transform.forward.y) + ", " + F(cam.transform.forward.z) + "], \"fov\": " + F(cam.fieldOfView) + ", \"aspect\": " + F(cam.aspect) + " }";
var json = "{\n  \"made\": " + made + ",\n  \"here\": {},\n  \"missing\": [" + string.Join(", ", System.Linq.Enumerable.Select(missing, m => "\"" + m + "\"")) + "],\n  \"textures\": {\n" + string.Join(",\n", textures) + "\n  },\n  \"globals\": {\n" + string.Join(",\n", globals) + "\n  }\n}\n";
System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "inputs.json"), json);
return "dumped " + globals.Count + " globals and " + textures.Count + " textures to " + outDir + (missing.Count > 0 ? "; not set in the game: " + string.Join(", ", missing) : "");
