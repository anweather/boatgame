// Could a crew see a rip in our surf (#1685)? `e1685 numbers <light> <fresh> <strong>` (each sea's height in metres) prints the surf's own sums over the trial beach, its beds and its gaps; `e1685 land <folder> <plain|strip|bar> <width> <at> <sand|rise|raft> <sea height> <rip 0|1> [<face degrees>]` writes what the sea bench draws of it for one eye (tools/sea-bench --land) and where in the picture the gap lies. pictures.mjs calls it.
using System;
using System.Globalization;

public static class E1685Program
{
    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static string F(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

    public static int Main(string[] args)
    {
        if (args.Length == 4 && args[0] == "numbers")
        {
            Numbers(new[] { Number(args[1]), Number(args[2]), Number(args[3]) });
            return 0;
        }
        if (args.Length >= 8 && args[0] == "land")
        {
            var beach = new RipBeach(Enum.Parse<RipBed>(args[2], true), Number(args[3]), Number(args[4]));
            new BeachDrawn(beach, args[5], Number(args[6]), args[7] == "1", args.Length > 8 ? Number(args[8]) : 0f).Write(args[1]);
            return 0;
        }
        Console.Error.WriteLine("e1685 numbers <light> <fresh> <strong> | land <folder> <plain|strip|bar> <width> <at> <sand|rise|raft> <sea height> <0|1> [<face>]");
        return 2;
    }

    static void Numbers(float[] seas)
    {
        foreach (var bed in new[] { RipBed.Plain, RipBed.Strip, RipBed.Bar })
            foreach (float width in bed == RipBed.Plain ? new[] { 0f } : new[] { 15f, 25f, 40f })
            {
                var read = new SurfRead(new RipBeach(bed, width, 0f));
                foreach (float sea in seas)
                {
                    float off = bed == RipBed.Bar ? RipBeach.BarOut : 0.6f * read.Breaks(sea);
                    Console.WriteLine($"{bed} gap {width:0} sea {F(sea)}: white out from the sand {F(read.WhiteMetres(0f, sea))} m in the middle, {F(read.WhiteMetres(70f, sea))} m 70 m along; {F(off)} m out, dark for {F(read.DarkAcross(off, sea, -30f, 30f))} of the 60 m round the middle, {F(read.DarkAcross(off, sea, 60f, 120f))} of 60 m beside it");
                    Console.WriteLine($"  middle {read.Line(0f, sea)}");
                    Console.WriteLine($"  beside {read.Line(70f, sea)}");
                }
            }
    }
}
