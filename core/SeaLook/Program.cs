using System.Text;

// The storm sea's look without Unity: `sealook stats|compare|export` builds the game's own sea (StormSea over SeaWaves) at a
// wind and the look's knobs, prints what it looks like in numbers (Measure), and writes the wave bank for the look bench
// (tools/sealook/), so a change to the sea's shape is tried and measured here before the Editor is opened.
public static class SeaLookTool
{
    const string Usage = "sealook stats [knobs] [--buoy 0|1] | compare [knobs] | export <file.js> [knobs]\n"
        + "knobs: --wind <0-6, 5.05 a great storm> --swell <m> --swell-length <m> --swell-turn <deg> --seed <n>\n"
        + "       --spread <x, ways narrower over 1> --width <peak width, 0.09> --hs <x> --length <x> --q <x> --q-max <most Q, 4> --sets <x, 0 none>\n"
        + "       --size <m> --step <m> --time <s> --minutes <buoy minutes>";

    public static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] == "--help" || args[0] == "-h")
        {
            System.Console.WriteLine(Usage);
            return args.Length == 0 ? 1 : 0;
        }
        try
        {
            System.Console.Out.Write(Run(args));
            return 0;
        }
        catch (System.ArgumentException e)
        {
            System.Console.Error.WriteLine(e.Message + "\n" + Usage);
            return 1;
        }
    }

    sealed class Options
    {
        public SeaKnobs knobs = SeaKnobs.Default;
        public float size = 512f, step = 1f, minutes = 30f;
        public double time = 1000.0;
        public bool buoy = true;
        public string file;
    }

    public static string Run(string[] args)
    {
        var o = Parse(args);
        switch (args[0])
        {
            case "stats": return Stats(o);
            case "compare": return Compare(o);
            case "export":
                if (o.file == null) throw new System.ArgumentException("export needs a file");
                System.IO.File.WriteAllText(o.file, Export(o.knobs));
                return $"wrote {o.file}\n";
            default: throw new System.ArgumentException($"unknown command {args[0]}");
        }
    }

    static Options Parse(string[] args)
    {
        var o = new Options();
        for (int i = 1; i < args.Length; i++)
        {
            string a = args[i];
            if (!a.StartsWith("--"))
            {
                o.file = a;
                continue;
            }
            if (i + 1 >= args.Length) throw new System.ArgumentException($"{a} needs a value");
            string v = args[++i];
            float f = float.Parse(v, System.Globalization.CultureInfo.InvariantCulture);
            switch (a)
            {
                case "--wind": o.knobs.wind = f; break;
                case "--swell": o.knobs.swellHeight = f; break;
                case "--swell-length": o.knobs.swellLength = f; break;
                case "--swell-turn": o.knobs.swellTurn = f; break;
                case "--seed": o.knobs.seed = (int)f; break;
                case "--spread": o.knobs.spread = f; break;
                case "--width": o.knobs.width = f; break;
                case "--hs": o.knobs.hsScale = f; break;
                case "--length": o.knobs.lengthScale = f; break;
                case "--q": o.knobs.qScale = f; break;
                case "--q-max": o.knobs.qMax = f; break;
                case "--sets": o.knobs.sets = f; break;
                case "--size": o.size = f; break;
                case "--step": o.step = f; break;
                case "--time": o.time = f; break;
                case "--minutes": o.minutes = f; break;
                case "--buoy": o.buoy = f != 0f; break;
                default: throw new System.ArgumentException($"unknown flag {a}");
            }
        }
        return o;
    }

    static string Stats(Options o)
    {
        var sea = StormSea.Build(o.knobs);
        var field = Measure.Field(sea, o.time, o.size, o.step);
        var sb = new StringBuilder();
        sb.AppendLine(o.knobs.IsGame ? "the game's sea" : "the sea with the knobs");
        sb.AppendLine(o.knobs.Line);
        sb.AppendLine($"waves drawn {sea.drawn}, height (significant) {field.hs:0.00} m, peak length {StormSea.PeakLength(o.knobs):0} m, steepness {field.hs / StormSea.PeakLength(o.knobs):0.000}, Q {field.q:0.00}");
        sb.AppendLine($"surface {o.size:0} m square at {o.step:0.##} m, {o.time:0} s: highest {field.highest:0.0} m, lowest {field.lowest:0.0} m");
        sb.AppendLine($"slopes: over 20 deg {field.over20:P1}, over 30 deg {field.over30:P1}, 99th percentile {field.slope99:0.0} deg, steepest {field.slopeMost:0.0} deg");
        sb.AppendLine($"folding (breaking, foam at Jacobian under {Measure.FoldsUnder}) {field.foldShare:P1}");
        sb.AppendLine($"crests run {field.crestRun:0} m across, waves {field.waveLength:0} m long: {field.crestRun / System.Math.Max(field.waveLength, 1f):0.0} wavelengths a crest");
        if (o.buoy)
        {
            var b = Measure.Buoy(sea, o.time, o.minutes);
            sb.AppendLine($"buoys (4 places, {o.minutes:0} min each): {b.waves} waves, highest third {b.third:0.0} m, highest {b.most:0.0} m ({b.mostOverThird:0.00} x), mean period {b.period:0.0} s");
            sb.AppendLine($"  steepest wave H/L {b.steepest:0.000} (breaks near 0.14), over 1.5 x the third {b.bigShare:P1}, high waves come {b.setRun:0.00} in a row");
            sb.AppendLine($"  sets (waves counted past ripples under {Measure.RippleShare:P0} of the height, over their mean {b.mean:0.0} m): {b.setWaves:0.0} waves a set, lulls {b.lullWaves:0.0} waves ({b.lullSeconds:0} s), a set and its lull {b.groupWaves:0.0} waves");
        }
        return sb.ToString();
    }

    static string Compare(Options o)
    {
        var sb = new StringBuilder();
        sb.AppendLine("the game's sea against the knobs: " + o.knobs.Line);
        sb.AppendLine("wind | Hs m       | Q         | >30 deg       | slope 99% | folding       | crest run (wavelengths)");
        foreach (float wind in new[] { 3f, 4f, 5f, 5.05f, 6f })
        {
            var game = SeaKnobs.Default;
            game.wind = wind;
            game.seed = o.knobs.seed;
            game.swellHeight = o.knobs.swellHeight;
            game.swellLength = o.knobs.swellLength;
            game.swellTurn = o.knobs.swellTurn;
            var mine = o.knobs;
            mine.wind = wind;
            var a = Measure.Field(StormSea.Build(game), o.time, o.size, o.step);
            var b = Measure.Field(StormSea.Build(mine), o.time, o.size, o.step);
            sb.AppendLine($"{wind,4:0.00} | {a.hs,4:0.0} {b.hs,4:0.0} | {a.q,4:0.00} {b.q,4:0.00} | {a.over30,5:P1} {b.over30,5:P1} | {a.slope99,4:0} {b.slope99,4:0} | {a.foldShare,5:P1} {b.foldShare,5:P1} | {a.crestRun / a.waveLength,4:0.0} {b.crestRun / b.waveLength,4:0.0}");
        }
        return sb.ToString();
    }

    public static string Export(SeaKnobs knobs)
    {
        var sea = StormSea.Build(knobs);
        var sb = new StringBuilder();
        sb.Append("window.SEA_CORE = {\n");
        sb.Append($"  seed: {knobs.seed},\n");
        sb.Append($"  knobs: {{ wind: {F(knobs.wind)}, swellHeight: {F(knobs.swellHeight)}, swellLength: {F(knobs.swellLength)}, swellTurn: {F(knobs.swellTurn)}, spread: {F(knobs.spread)}, width: {F(knobs.width)}, hsScale: {F(knobs.hsScale)}, lengthScale: {F(knobs.lengthScale)}, qScale: {F(knobs.qScale)}, qMax: {F(knobs.qMax)}, sets: {F(knobs.sets)} }},\n");
        sb.Append($"  tables: {{ hs: [{Join(StormSea.SeaHs)}], length: [{Join(StormSea.SeaLength)}], chop: [{Join(StormSea.SeaChop)}], narrowing: {F(SeaWaves.StormNarrowing)}, hurricaneNarrowing: {F(SeaWaves.HurricaneNarrowing)}, sharpness: {F(SeaWaves.StormSharpness)}, ways: {SeaWaves.Ways}, openBands: {SeaWaves.OpenBands}, setWays: {SeaWaves.SetWays}, setsFrom: {F(SeaWaves.SetsFrom)}, setsTaper: {F(SeaWaves.SetsTaper)}, setsWidth: {F(SeaWaves.SetsWidth)} }},\n");
        sb.Append("  bank: [\n");
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            var w = sea.BankWave(i);
            sb.Append($"    [{F(w.dir.x)}, {F(w.dir.y)}, {F(w.k)}, {F(w.phase0)}],\n");
        }
        sb.Append("  ],\n");
        var swellOnly = SeaKnobs.Default;
        swellOnly.seed = knobs.seed;
        swellOnly.wind = 0f;
        var swellSea = StormSea.Build(swellOnly);
        sb.Append($"  swellPhases: [{F(swellSea.waves[0].phase0)}, {F(swellSea.waves[1].phase0)}, {F(swellSea.waves[2].phase0)}],\n");
        sb.Append("  waves: [\n");
        for (int i = 0; i < sea.drawn; i++)
        {
            var w = sea.waves[i];
            sb.Append($"    [{F(w.dir.x)}, {F(w.dir.y)}, {F(w.k)}, {F(w.a)}, {F(w.q)}, {F(w.omega)}, {F(w.phase0)}],\n");
        }
        sb.Append("  ],\n");
        sb.Append($"  significant: {F(sea.SignificantHeight)},\n");
        sb.Append("};\n");
        return sb.ToString();
    }

    static string F(float v) => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

    static string Join(float[] values) => string.Join(", ", System.Array.ConvertAll(values, F));
}
