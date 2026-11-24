// The weather's tables without the Editor (T08): what tools/measure/weather/weather.mjs asks the open Editor for, worked out by the same code (WeatherTables) in the .NET build, at the default pace and the scene's sky, for `weather.mjs ... --core`.
public static class Program
{
    const string Usage = "weather ahead <place> <hours> | count <place> <days> <list 0|1> <waves 0|1> | home <place> <days> <step> <sea 0|1> | calm <place> <days> <list 0|1> | fog <place> <days> <list 0|1> | waves <count> | swell <crossing|place> <minutes> <step minutes> | script\n"
        + "and the pace's flags as tools/measure/weather/weather.mjs takes them, --from <s>, --reach <wind level>, --storm-in <s>";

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

    public static string Run(string[] args) =>
        WeatherTables.Answer(args, Sky.DefaultSeed, PaceSettings.Default, "the default pace", Sky.DefaultLatitude, Sky.DefaultCloudBase, Sky.DefaultCloudTop, 0f, 0.0, null);
}
