using System;
using System.Collections.Generic;
using System.Linq;

// A town's sounds as plain data, read from its file (Resources/TownSound/<town>.json): its clips (a loop, or takes, each where it lies in its file) and what sounds, where, how high, at which hours, how often, how loud and how far; how hard its wind blows by the hour and from where. What is heard of it is TownHearing's.
public sealed class TownSounds
{
    public sealed class Clip
    {
        public string file;
        public double loopFrom, loopLong;
        public double[][] takes;
        public bool Loops => takes == null;
    }

    public sealed class Sound
    {
        public string name, clip, place, walks;
        public double[][] at, line, hours, high;
        public double[][][] paths;
        public double[] bout, pitch, wet, air, grey, lit, close;
        public double scattered, near, far, steep = 1.0, level, every, loose, after, pace, rests = -1.0, when = double.NaN;
        public bool wind, stirred, over, answered;
        public int Spots => at?.Length ?? paths?.Length ?? 1;
    }

    public string town;
    public int seed;
    public double[][] windByDay, windFrom;
    public readonly Dictionary<string, Clip> clips = new();
    public readonly List<Sound> sounds = new();

    static double[] Row(object v) => ((List<object>)v).Select(Convert.ToDouble).ToArray();

    static double[][] Rows(object v) => ((List<object>)v).Select(Row).ToArray();

    public static TownSounds Read(string text)
    {
        var o = (Dictionary<string, object>)PlainJson.Read(text);
        var t = new TownSounds { town = (string)o["town"], seed = Convert.ToInt32(o["seed"]) };
        if (o.TryGetValue("wind", out var blows)) (t.windByDay, t.windFrom) = (Rows(((Dictionary<string, object>)blows)["day"]), Rows(((Dictionary<string, object>)blows)["from"]));
        foreach (var kv in (Dictionary<string, object>)o["clips"])
        {
            var c = (Dictionary<string, object>)kv.Value;
            var clip = new Clip { file = (string)c["file"] };
            if (c.TryGetValue("takes", out var takes)) clip.takes = Rows(takes);
            else (clip.loopFrom, clip.loopLong) = (Row(c["loop"])[0], Row(c["loop"])[1]);
            t.clips[kv.Key] = clip;
        }
        foreach (var item in (List<object>)o["sounds"])
        {
            var s = (Dictionary<string, object>)item;
            double N(string k, double usual) => s.TryGetValue(k, out var v) ? Convert.ToDouble(v) : usual;
            string W(string k) => s.TryGetValue(k, out var v) ? (string)v : null;
            double[] L(string k) => s.TryGetValue(k, out var v) ? Row(v) : null;
            double[][] LL(string k) => s.TryGetValue(k, out var v) ? Rows(v) : null;
            t.sounds.Add(new Sound
            {
                name = W("name"), clip = W("clip"), place = W("place"), walks = W("walks"),
                at = LL("at"), line = LL("line"), hours = LL("hours"), high = LL("high"), paths = s.TryGetValue("paths", out var paths) ? ((List<object>)paths).Select(Rows).ToArray() : null,
                bout = L("bout"), pitch = L("pitch"), wet = L("wet"), air = L("air"), grey = L("grey"), lit = L("lit"), close = L("close"),
                scattered = N("scattered", 0.0), near = N("near", 0.0), far = N("far", 0.0), steep = N("steep", 1.0), level = N("level", 0.0), every = N("every", 0.0), loose = N("loose", 0.0), after = N("after", 0.0), pace = N("pace", 0.0), rests = N("rests", -1.0), when = N("when", double.NaN),
                wind = s.ContainsKey("wind"), stirred = s.ContainsKey("stirred"), over = s.ContainsKey("over"), answered = s.ContainsKey("answered"),
            });
        }
        return t;
    }
}
